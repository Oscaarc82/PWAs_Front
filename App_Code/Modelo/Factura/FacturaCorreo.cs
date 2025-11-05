using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using LumiSoft.Net.Mail;
using LumiSoft.Net.MIME;
using LumiSoft.Net.POP3.Client;

public class FacturaCorreo
{
    /// <summary>
    /// Constructor
    /// </summary>
    public FacturaCorreo()
    {

    }

    public bool bError { get; set; }
    public string sMensaje { get; set; }
    public int iContadorCorreos { get; set; }
    public string sUsername { get; set; }
    public string sPassword { get; set; }
    public string sHostname { get; set; }
    public int iPuerto { get; set; }
    public string sSubReferencia { get; set; }
    public string sSender { get; set; }
    public bool bEnableSSL { set; get; }
    public bool bReporteL { set; get; }
    private POP3_ClientMessageCollection messages { get; set; }
    private static string sAlertaFacturaCorreo = "Alerta factura por correo";

    /// <summary>
    /// Método para consultar las direcciones de correo configuradas de las oficinas 
    /// </summary>
    /// <param name="objFacturaCorreo"></param>
    public void fn_ObtenerDireccionCorreoOficina(FacturaCorreo objFacturaCorreo, List<FacturaCorreo> lstFacturaCorreo)
    {
        try
        {
            //se obtiene los correos de las oficinas a consultar 
            objFacturaCorreo.fn_ObtenerDireccionCorreoOficina(lstFacturaCorreo);
            if (lstFacturaCorreo.Count >= 0)
            {
                //inicia clase para enviar correos de alerta
                Email objEmail = new Email("Registro Factura por Correo");
                //instancia clase para mover archivos a direccion ftp
                ServicioFtp objServicioFtp = new ServicioFtp("transferenciaArchivo");
                objServicioFtp.fn_ObtenerServidorFtp(objServicioFtp);

                foreach (FacturaCorreo objFactura in lstFacturaCorreo)
                {
                    //Método que inicia la conexion con una dirección de correo
                    objFacturaCorreo.fn_ConsultarFacturasCorreo(objFactura, objEmail, objServicioFtp);
                }
            }
            else
            {
                //no existen correos de oficinas configurados
                objFacturaCorreo.bError = true;
                objFacturaCorreo.sMensaje = "No existen direcciones configuradas para consultar sus correos.";
            }
        }
        catch (Exception ex)
        {
            //excepsion al obtener las direcciones de correo 
            objFacturaCorreo.bError = true;
            objFacturaCorreo.sMensaje = "Excepsion al obtener las direcciones de correo: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método que inicia la conexion con una dirección de correo
    /// </summary>
    /// <param name="objFacturaCorreo"></param>
    /// <param name="objEmail"></param>
    /// <param name="objServicioFtp"></param>
    private void fn_ConsultarFacturasCorreo(FacturaCorreo objFacturaCorreo, Email objEmail, ServicioFtp objServicioFtp)
    {
        //correos en lista de distribucion
        string sListaDistribucion = "";
        try
        {
            //inicia conexion
            Conexion oConexion = new Conexion();
            //inicia query
            string sQuery = "(select tu.correoElectronico from tListaDistribucionUsuario tld" +
                            " join tUsuarios tu on tld.idUsuario = tu.idUsuario" +
                            " join cListaDistribucion cld on tld.idListaDistribucion = cld.idListaDistribucion" +
                            " where cld.nombreLista = '" + sAlertaFacturaCorreo + "')";
            //consulta lista de distribucion
            List<string> lListaDistribucion = oConexion.ejecutarConsultaRegistroMultiples(sQuery);
            //valida consulta correcta
            if (lListaDistribucion[0] == "1")
            {
                //recorre los correos consultados
                for (int i = 0; i < lListaDistribucion.Count(); i++)
                {
                    //omite el primer registro
                    if (i > 0)
                    {
                        sListaDistribucion += lListaDistribucion[i].ToString() + ";";
                    }
                }
            }

            //valida que se consultaran correos
            if (sListaDistribucion.Length > 0)
            {
                //quita el último ";"
                sListaDistribucion = sListaDistribucion.Substring(0, sListaDistribucion.Length - 1);
            }

            //instancia clase que permite hacer coneccion con una dirección de correo
            POP3_Client pop3 = new POP3_Client();
            //método para establecer conexion con la dirección de correo
            objFacturaCorreo.fn_ConsultarCorreos(objFacturaCorreo, pop3);
            //Se asigna po defecto el valor
            objFacturaCorreo.bReporteL = false;
            //si se consulto correctamnete el correo
            if (!objFacturaCorreo.bError)
            {
                if (objFacturaCorreo.iContadorCorreos > 0)
                {
                    //lee cada uno de los correos nuevos objFacturaCorreo.iContadorCorreos
                    for (int cntMsg = 0; cntMsg < objFacturaCorreo.iContadorCorreos; cntMsg++)
                    {
                        //Metodo para consultar y descargar adjuntos de los correos nuevo
                        objFacturaCorreo.fn_ConsultaCorreoNuevo(objFacturaCorreo, objServicioFtp, pop3, cntMsg);

                        if (!objFacturaCorreo.bReporteL)//SI NO ES REPORTE SE MANDA CORREO
                        {
                            string sListaDistribucionResultadoSistema = "";
                            //sListaDistribucionResultadoSistema = sListaDistribucion;
                            //if (!String.IsNullOrEmpty(objFacturaCorreo.sSender) && !String.IsNullOrWhiteSpace(objFacturaCorreo.sSender))
                            //{
                            //    sListaDistribucionResultadoSistema += ";" + objFacturaCorreo.sSender;
                            //}

                            ////inicia la configuración, asigna destinos, cuerpo y envia correo
                            //objEmail.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.Normal);
                            ////agrega destino
                            //objEmail._AddTo(sListaDistribucionResultadoSistema);
                            ////agraga mensaje
                            //objEmail._AddBody(objFacturaCorreo.sMensaje);
                            ////envia correo
                            //objEmail.sendMail();
                        }

                    }
                    objFacturaCorreo.bError = false;
                    objFacturaCorreo.sMensaje = "Correo: " + objFacturaCorreo.sUsername + ", consultado con éxito";
                }
                else
                {
                    //error no hay correos que leer
                    objFacturaCorreo.bError = true;
                    objFacturaCorreo.sMensaje = "No hay mensajes de correo que consultar";

                    if (!objFacturaCorreo.bReporteL)//SI NO ES REPORTE SE MANDA CORREO
                    {
                        //inicia la configuración, asigna destinos, cuerpo y envia correo
                        // objEmail.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.Normal);
                        //agrega destinos
                        // objEmail._AddTo(sListaDistribucion);
                        //agrega mensaje
                        // objEmail._AddBody(objFacturaCorreo.sMensaje);
                        //envia correo
                        //  objEmail.sendMail();
                    }
                }
            }
            else
            {
                if (!objFacturaCorreo.bReporteL)//SI NO ES REPORTE SE MANDA CORREO
                {
                    ////inicia la configuración, asigna destinos, cuerpo y envia correo
                    //objEmail.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.Normal);
                    ////agrega destinos
                    //objEmail._AddTo(sListaDistribucion);
                    ////agrega mensaje
                    //objEmail._AddBody(objFacturaCorreo.sMensaje);
                    ////envia correo
                    //objEmail.sendMail();
                }
            }
            //cierra la conexión con la dirección de correo
            objFacturaCorreo.fn_CerrarCorreo(pop3);
        }
        catch (Exception ex)
        {
            //atrapa excepcion al consultar correo
            objFacturaCorreo.bError = true;
            objFacturaCorreo.sMensaje = "Excepción al consultar correos configurados: " + ex.Message.ToString();

            ////inicia la configuración, asigna destinos, cuerpo y envia correo
            //objEmail.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.Normal);
            ////agrega destinos
            //objEmail._AddTo(sListaDistribucion);
            ////agrega mensaje
            //objEmail._AddBody(objFacturaCorreo.sMensaje);
            ////envia correo
            //objEmail.sendMail();

        }
    }

    /// <summary>
    /// Método que obtiene la configuración del correo
    /// </summary>
    /// <param name="objFacturaCorreo"></param>
    /// <param name="pop3"></param>
    private void fn_ConsultarCorreos(FacturaCorreo objFacturaCorreo, POP3_Client pop3)
    {
        try
        {
            //Conectándose al servidor de correo
            pop3.Connect(objFacturaCorreo.sHostname, objFacturaCorreo.iPuerto, objFacturaCorreo.bEnableSSL);
            //Autenticando al usuario
            pop3.Authenticate(objFacturaCorreo.sUsername, objFacturaCorreo.sPassword, objFacturaCorreo.bEnableSSL);
            //Crea una colección para guardar los correos
            objFacturaCorreo.messages = pop3.Messages;
            objFacturaCorreo.iContadorCorreos = messages.Count;
            objFacturaCorreo.bError = false;
            objFacturaCorreo.sMensaje = "Correo consultado correctamente.";
        }
        catch (Exception ex)
        {
            //Se marca el mensaje para eliminación
            objFacturaCorreo.bError = true;
            objFacturaCorreo.sMensaje = "Error al descargar correos: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Metodo para consultar y descargar adjuntos de los correos nuevos
    /// </summary>
    /// <param name="objFacturaCorreo"></param>
    /// <param name="objServicioFtp"></param>
    /// <param name="pop3"></param>
    /// <param name="cntMsg"></param>
    private void fn_ConsultaCorreoNuevo(FacturaCorreo objFacturaCorreo, ServicioFtp objServicioFtp, POP3_Client pop3, int cntMsg)
    {
        try
        {
            //se crea una carpeta con un numer aleatorio para trabajar los archivos
            Random objRandom = new Random(); int numRan = objRandom.Next(999);
            //se obtiene la direccion en la que se guardará la factura
            DirectoryInfo dir = new DirectoryInfo(HttpContext.Current.Server.MapPath
            ("~\\Documentos\\Factura\\") + "Factura" + numRan + "");
            //crea una carpeta para descargar los adjuntos de los mensajes de correo
            if (dir.Exists) dir.Delete(true);
            if (!dir.Exists) dir.Create();
            //descarga los adjuntos del correo actual
            objFacturaCorreo.fn_DescargaArchivoCorreo(objFacturaCorreo, pop3, cntMsg, numRan);
            //damos todos los permisos a los archivos descargados
            ArchivoZip objZip = new ArchivoZip();
            objZip.fn_AsignarPermisosCarpeta(dir.FullName);

            //valida que se decargaran adjuntos
            if (!objFacturaCorreo.bError)
            {
                if (!objFacturaCorreo.bReporteL)
                {
                    //Objeto para leer los archivos xml
                    FacturaXML objFacturaXML = new FacturaXML();

                    //Se declara la variable para el idSubReferencia
                    int iIdSubReferenia = 0;

                    //Se declara una variable para identificar si la refOpertaiva se encontro en el body o Subject del correo
                    bool bRefEncontrada = false;

                    //Si  la erfOperativa se encontro en el Subjet o Body
                    if (objFacturaCorreo.sSubReferencia != null)
                    {
                        //Se obtiene el idReferencia correspondiente y se le asigna
                        iIdSubReferenia = objFacturaXML.fn_ObtenerIdSubReferencia(objFacturaCorreo.sSubReferencia);
                        bRefEncontrada = true;
                    }

                    //obtiene información de la subreferencias
                    Referencia objReferenciaPrincipal = new Referencia();
                    objReferenciaPrincipal.iIdSubReferencia = iIdSubReferenia;
                    objReferenciaPrincipal.fn_ObtenerDatosReferencia(objReferenciaPrincipal);

                    //obtiene todos los archivos descargados, incluso si estan dentro de carpetas o zip
                    List<ArchivoFactura> lstArchivoFactura = new List<ArchivoFactura>();
                    List<ArchivoFactura> lstArchivoFacturaErrores = new List<ArchivoFactura>();
                    List<ArchivoFactura> lstArchivoFacturaCorrectos = new List<ArchivoFactura>();
                    string sRes = objFacturaXML.fn_ObtenerListaArchivos(lstArchivoFactura, iIdSubReferenia, dir.FullName);

                    //valida que se listaran correctamente las facturas
                    if (sRes == "1")
                    {

                        //se recorre lista para verificar que contengan su pdf y xml
                        for (int i = 0; i < lstArchivoFactura.Count; i++)
                        {
                            //se verifica que contengan los dos archivos pdf y xml
                            if (lstArchivoFactura[i].sNomArchivoPdf == null || lstArchivoFactura[i].sNomArchivoXml == null)
                            {
                                //se agrega a lista de errores
                                lstArchivoFacturaErrores.Add(lstArchivoFactura[i]);
                            }
                            else
                            {
                                //se agrega a lista de correctos 
                                lstArchivoFacturaCorrectos.Add(lstArchivoFactura[i]);
                            }
                        }

                        //se limpia lista original 
                        lstArchivoFactura.Clear();

                        //se llena con los datos correctos 
                        lstArchivoFactura.AddRange(lstArchivoFacturaCorrectos);

                        string alertEncabezado = "style='color: #31708f; background-color: #d9edf7; border-color: #bce8f1;'";
                        string tabla = "<table><tr><th " + alertEncabezado + ">Datos Factura</th>" +
                                       "<th " + alertEncabezado + ">Cliente</th>" +
                                       "<th " + alertEncabezado + ">Proveedor</th>" +
                                       "<th " + alertEncabezado + ">Estatus</th>" +
                                       "</tr>";

                        //Se verifca si ninguno de los archivos tiene en el nombre la referencia

                        int iContRefNombre = 0;

                        //Se busca en cada archivo si su nombre corresponde a una referencia
                        foreach (ArchivoFactura objArchivoFac in lstArchivoFactura)
                        {
                            // Se toma el nombre del archivo y se le quita la extencion
                            string[] sCadenas = objArchivoFac.sNomArchivoXml.Split('.');

                            //Si se encuentra un _ de corta la cadena
                            //Patron de comparación
                            string pattern = @"[_]";

                            //Se verifica si la cadena tiene _
                            if (Regex.IsMatch(sCadenas[0].ToString(), pattern))
                            {
                                string[] subStrings = sCadenas[0].ToString().Split('_');

                                foreach (string subString in subStrings)
                                {
                                    //Se declara la variable para obtener el resultado
                                    string[] sResNombreFile = fn_ValidarTextoReferencia(subString.ToString().ToUpper());

                                    //Se verifica el resultado
                                    if (sResNombreFile[0].Equals("1"))
                                    {
                                        iContRefNombre++;
                                    }
                                }
                            }

                        }

                        //recorremos cada uno de los archivos para leer sus facturas xml
                        foreach (ArchivoFactura objArchivoFactura in lstArchivoFactura)
                        {

                            // Si por lo menos algun archivo tiene en su nombre la refOperativa se asina cada uno independiente
                            if (iContRefNombre != 0)
                            {
                                //Se verifica si la subReferencia se encontro en el nombre del archivo zip
                                if (iIdSubReferenia == 0 && bRefEncontrada == false)
                                {
                                    //Se toma el nombre del archivo y se le quita la extencion
                                    string[] sCadenas = objArchivoFactura.sNomArchivoXml.Split('.');

                                    //Si se encuentra un _ de corta la cadena
                                    //Patron de comparación
                                    string pattern = @"[_]";

                                    //Se verifica si la cadena tiene _
                                    if (Regex.IsMatch(sCadenas[0].ToString(), pattern))
                                    {
                                        string[] subStrings = sCadenas[0].ToString().Split('_');

                                        foreach (string subString in subStrings)
                                        {
                                            //Se declara la variable para obtener el resultado
                                            string[] sResNombreFile = fn_ValidarTextoReferencia(subString.ToString().ToUpper());

                                            //Se verifica el resultado
                                            if (sResNombreFile[0].Equals("1"))
                                            {
                                                //Se encontro la referencia y ahora se obtiene el id de la subReferencia
                                                iIdSubReferenia = objFacturaXML.fn_ObtenerIdSubReferencia(sResNombreFile[1].ToString());
                                            }
                                            //else
                                            //{
                                            //    iIdSubReferenia = 0;

                                            //}
                                        }
                                    }
                                    else
                                    {
                                        // Se declara la variable para obtener el resultado
                                        string[] sResNombreFile = fn_ValidarTextoReferencia(sCadenas[0].ToString().ToUpper());

                                        //Se verifica el resultado
                                        if (sResNombreFile[0].Equals("1"))
                                        {
                                            //Se encontro la referencia y ahora se obtiene el id de la subReferencia
                                            iIdSubReferenia = objFacturaXML.fn_ObtenerIdSubReferencia(sResNombreFile[1].ToString());
                                        }
                                        //else
                                        //{
                                        //    iIdSubReferenia = 0;

                                        //}
                                    }
                                }
                            }
                            else
                            {
                                //Se verifica si la subReferencia se encontro en el cuerpo o asunto del correo
                                if (iIdSubReferenia == 0 && bRefEncontrada == false)
                                {
                                    //Si aun no se encuentra se verifica en el nombre de la carpeta que es el mismo que el nombre de archivo zip

                                    //Se declara la variable para obtener el resultado
                                    string[] sResNombreZip = fn_ValidarTextoReferencia(objArchivoFactura.sCarpetaCont);

                                    //Se verifica el resultado
                                    if (sResNombreZip[0].Equals("1"))
                                    {
                                        //Se encontro la referencia y ahora se obtiene el id de la subReferencia
                                        iIdSubReferenia = objFacturaXML.fn_ObtenerIdSubReferencia(sResNombreZip[1].ToString());
                                    }
                                    //else
                                    //{
                                    //    iIdSubReferenia = 0;

                                    //}
                                }
                            }

                            //Se asigna el email del remitente
                            objArchivoFactura.sRemitente = sSender;
                            //Se valida el eststus de la referencia
                            if (!objFacturaXML.fn_ValidarEstatusReferencia(iIdSubReferenia))
                            {
                                //Si retorna false no se asigna la referencia
                                iIdSubReferenia = 0;
                            }

                            // Validar nombre del archivo para asegurar que no esta cargado un archivo con el mismo nombre y evitar que se remplace el archivo.
                            objFacturaXML.fn_ValidarNombreArchivoPdf(objArchivoFactura, objArchivoFactura.sRutaProyecto);
                            objFacturaXML.fn_ValidarNombreArchivoXML(objArchivoFactura, objArchivoFactura.sRutaProyecto);

                            // se agrega carpeta de RUTA EN FTP
                            objArchivoFactura.sCarpeta = "Facturas_SubReferencias\\" + objArchivoFactura.sCarpeta;
                            objArchivoFactura.sCarpetaCont = "Facturas_SubReferencias\\" + objArchivoFactura.sCarpetaCont;
                            objFacturaXML.sEnvioFactura = "Correo";

                            //Método para guardar la factura en base de datos
                            objFacturaXML.fn_GuardarFactura(objFacturaXML, objArchivoFactura, iIdSubReferenia, 1, 1, objFacturaCorreo.sUsername);
                            //Método para obtener los mensajes a mostrar al usuario
                            objFacturaXML.fn_ObtenerMensajes(objFacturaXML);
                            //valida el cliente y proveedor de las facturas
                            tabla += objFacturaXML.fn_ValidarFacturaCorreo(objFacturaXML);
                            if (objFacturaXML.iResultado == 1)
                            {
                                //transfiere archivo al servidor ftp
                                objServicioFtp.fn_MoverArchivoAFtp(objServicioFtp, objArchivoFactura, objArchivoFactura.sRutaProyecto);
                            }
                            //Regresamos idSubReferencia a 0
                            if (bRefEncontrada == false && iContRefNombre != 0)
                            {
                                iIdSubReferenia = 0;
                            }
                        }

                        //se valida que existan elementos en lista de errores 
                        if (lstArchivoFacturaErrores.Count != 0)
                        {
                            //se agrega encabezado de errores
                            string alertEncabezadoError = "style='color: #8d6e09; background-color: #f4ce59; border-color: #bce8f1;'";
                            string alertCuerpoError = "style='color: #a57f0b; background-color: #f7dc8a; border-color: #bce8f1;'";
                            tabla += "<tr><th " + alertEncabezadoError + ">  </th>" +
                                           "<th " + alertEncabezadoError + ">Nombre Archivo PDF</th>" +
                                           "<th " + alertEncabezadoError + ">Nombre Archivo XML</th>" +
                                           "<th " + alertEncabezadoError + ">Estatus</th>" +
                                           "</tr>";

                            //se recorre lista de errores para agregar archivos faltantes 
                            foreach (ArchivoFactura objArchivosFacErrores in lstArchivoFacturaErrores)
                            {
                                string pdf = "";
                                string xml = "";

                                //se valida cual archivo falta 
                                if (objArchivosFacErrores.sNomArchivoPdf == null)
                                {
                                    pdf = " Archivo no cargado ";
                                }
                                else
                                {
                                    pdf = objArchivosFacErrores.sNomArchivoPdf;
                                }
                                if (objArchivosFacErrores.sNomArchivoXml == null)
                                {
                                    xml = " Archivo no cargado ";
                                }
                                else
                                {
                                    xml = objArchivosFacErrores.sNomArchivoXml;
                                }

                                //se agrega renglon con nombre de archivos faltantes 
                                tabla += "<tr><th " + alertCuerpoError + "> Alerta </th>" +
                                           "<th " + alertCuerpoError + ">" + pdf + " </th>" +
                                            "<th " + alertCuerpoError + ">" + xml + "</th>" +
                                           "<th " + alertCuerpoError + "> No Cargado </th>" +
                                           "</tr>";
                            }
                        }

                        //cierra tabla
                        tabla += "</table>";

                        objFacturaCorreo.bError = false;
                        objFacturaCorreo.sMensaje = tabla;
                    }
                    else
                    {
                        //ocurrió un error al lista las facturas
                        objFacturaCorreo.bError = true;
                        objFacturaCorreo.sMensaje = "Ocurrio un error al listar los archivos de factura: " + sRes;
                    }
                }
                else//REPORTE LATELEC
                {
                    //Se llama al metodo para procesar la informacion de TERMINAL
                    fn_GuardarDatosTerminal(dir.FullName);
                    objFacturaCorreo.bError = false;
                    objFacturaCorreo.sMensaje = "No Aplica";
                }
            }

            //se elimina la carpeta creada para trabajar con las facturas descargadas
            if (!dir.Exists)
            {
                dir.Delete(true);
            }
            objFacturaCorreo.sSubReferencia = null;
        }
        catch (Exception ex)
        {
            //Excepcion no controlada al consultar mensajes de correo
            objFacturaCorreo.bError = true;
            objFacturaCorreo.sMensaje = "Excepción no controlada al consultar mensajes de correo: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método que consulta los correos nuevos de un dominio
    /// </summary>
    /// <param name="objFacturaCorreo"></param>
    /// <param name="pop3"></param>
    /// <param name="numCorreo"></param>
    /// <param name="numRan"></param>
    private void fn_DescargaArchivoCorreo(FacturaCorreo objFacturaCorreo, POP3_Client pop3, int numCorreo, int numRan)
    {
        try
        {
            //Se obtiene un correo.
            POP3_ClientMessage message = objFacturaCorreo.messages[numCorreo];
            //Se verifica que no este vacío.
            if (message != null)
            {
                //Se obtiene el mensaje en byte
                byte[] messageBytes = message.MessageToByte();
                //Se desifra el mensaje en obtenido en byte
                Mail_Message mime_message = Mail_Message.ParseFromByte(messageBytes);

                //busca si en el cuerpo del correo viene la subreferencia
                string sSubReferenciaBody = fn_ObtenerSubReferencia(mime_message.BodyText);

                //Si se encuentra informacion en el cuerpo se verifica
                if (sSubReferenciaBody != "" && sSubReferenciaBody != null)
                {
                    //La cadena obtenida se valida que sea una referencia
                    string[] sResBody = fn_ValidarTextoReferencia(sSubReferenciaBody);

                    //Se verifica el resultado obtenido
                    if (sResBody[0].Equals("1"))
                    {
                        //SI fue correcto, se asigna el valor 
                        objFacturaCorreo.sSubReferencia = sResBody[1].ToString();
                    }
                    else
                    {
                        //Se descarta el valor ocmo una referencia
                        sSubReferenciaBody = "";
                        objFacturaCorreo.sSubReferencia = null;
                    }
                }

                //Si se encuentra informacion en el asunto y la la subReferencia a un no se ha asignado
                if (mime_message.Subject != "" && objFacturaCorreo.sSubReferencia == null)
                {
                    //Se valida si el asunto tiene lo sig para saber que es un reporte para LATELEC
                    if (mime_message.Subject == "REPORTE TERMINAL NADSI")
                    {
                        objFacturaCorreo.bReporteL = true;
                    }
                    else
                    {
                        //Se obtiene el texto del asunto y se envia para ser leida cada alabra y verificada si es una referencía
                        string sSubReferenciaSubjet = fn_LeerPalabras(mime_message.Subject);

                        //Se valida que corrsponda a una referencia
                        if (sSubReferenciaSubjet != "")
                        {
                            //Se asigna el valor
                            objFacturaCorreo.sSubReferencia = sSubReferenciaSubjet;
                        }
                        else
                        {
                            //Se descarta el valor como una referencia
                            sSubReferenciaSubjet = "";
                            objFacturaCorreo.sSubReferencia = null;
                        }
                        objFacturaCorreo.bReporteL = false;
                    }
                }

                //Se obtiene la dirección del remitente
                try
                {
                    sSender = mime_message.ReturnPath.Address.ToString();
                }
                catch (Exception)
                {
                    sSender = mime_message.From.ToArray()[0].Address.ToString(); // --.m_pList[0].Address.ToString();
                }

                //Se obtienen los elementos adjuntos
                MIME_Entity[] attachments = mime_message.Attachments;

                //Se verifica que existan adjuntos
                if (attachments.Length <= 0)
                {
                    //Se marca para eliminación
                    pop3.Messages[numCorreo].MarkForDeletion();
                    objFacturaCorreo.bError = true;
                    objFacturaCorreo.sMensaje = "El correo con asunto: " + mime_message.Subject + " no tiene elementos adjuntos.";
                }
                else
                {
                    //Se lee cada uno de los mensajes adjuntos
                    foreach (MIME_Entity entity in attachments)
                    {
                        //Se valida que se pueda leer el adjunto
                        if (entity.ContentDisposition != null)
                        {
                            if (entity.ContentDisposition.Param_FileName != null)
                            {
                                string sNombre = Regex.Replace(entity.ContentDisposition.Param_FileName.ToLower(), @"[^0-9A-Za-z.]", "", RegexOptions.None);
                                //si el archivo es xml
                                if (System.IO.Path.GetExtension(sNombre) == ".zip" ||
                                    System.IO.Path.GetExtension(sNombre) == ".rar" ||
                                    System.IO.Path.GetExtension(sNombre) == ".xml" ||
                                    System.IO.Path.GetExtension(sNombre) == ".pdf")
                                {
                                    //se descarga el archivo
                                    fn_DescargarAdjunto(entity, numRan);
                                }
                                else if(objFacturaCorreo.bReporteL && System.IO.Path.GetExtension(sNombre) == ".xlsx")
                                {
                                    //se descarga el archivo
                                    fn_DescargarAdjunto(entity, numRan);
                                }
                                
                            }
                        }
                    }
                    //Se marca el mensaje para eliminación
                    pop3.Messages[numCorreo].MarkForDeletion();
                    objFacturaCorreo.bError = false;
                    objFacturaCorreo.sMensaje = "Correos con asunto: " + mime_message.Subject + " se consultado con éxito.";
                }
            }
            else
            {
                //Se marca para eliminación
                pop3.Messages[numCorreo].MarkForDeletion();
                objFacturaCorreo.bError = true;
                objFacturaCorreo.sMensaje = "El mensaje de correo se encuentra vacío.";
            }
        }
        catch (Exception ex)
        {
            objFacturaCorreo.bError = true;
            objFacturaCorreo.sMensaje = "Excepción no controlada al descargar adjuntos: " + ex.Message.ToString();
        }
    }


    /// <summary>
    /// Método para cerrar la conexión con el correo
    /// </summary>
    /// <param name="pop3"></param>
    private void fn_CerrarCorreo(POP3_Client pop3)
    {
        try
        {
            //Desconecta del servidor de correo
            pop3.Dispose();
        }
        catch (Exception ex)
        {

        }
    }

    /// <summary>
    /// Método para obtener la subReferencia del cuerpo del correo
    /// </summary>
    /// <param name="sCuerpoCorreo"></param>
    /// <returns></returns>
    private string fn_ObtenerSubReferencia(string sCuerpoCorreo)
    {
        try
        {
            if (sCuerpoCorreo != null && sCuerpoCorreo != "")
            {
                sCuerpoCorreo = sCuerpoCorreo.Substring(0, sCuerpoCorreo.IndexOf('\r'));
                sCuerpoCorreo = sCuerpoCorreo.Replace(" ", "").Trim();
                sCuerpoCorreo = fn_InvertirCadena(sCuerpoCorreo);
                sCuerpoCorreo = sCuerpoCorreo.Substring(0, sCuerpoCorreo.IndexOf(":"));
                sCuerpoCorreo = fn_InvertirCadena(sCuerpoCorreo);
                sCuerpoCorreo = sCuerpoCorreo.Replace("[[", "[").Replace("[", "/");
            }
        }
        catch (Exception ex)
        {
            sCuerpoCorreo = "";
        }
        return sCuerpoCorreo;
    }

    /// <summary>
    /// Método para invertir una cadena de texto
    /// </summary>
    /// <param name="s"></param>
    /// <returns></returns>
    private static string fn_InvertirCadena(string s)
    {
        char[] charArray = s.ToCharArray();
        Array.Reverse(charArray);
        return new string(charArray);
    }

    /// <summary>
    /// Método que descarga el archivos a una dirección de la aplicación
    /// </summary>
    /// <param name="entity"></param>
    /// <param name="numRan"></param>
    /// <returns></returns>
    private bool fn_DescargarAdjunto(MIME_Entity entity, int numRan)
    {
        try
        {
            //se obtiene el nombre del archivo
            string fileName = Regex.Replace(entity.ContentDisposition.Param_FileName.ToLower(), @"[^0-9A-Za-z.]", "", RegexOptions.None);
            string path = System.String.Empty;
            string carpeta = System.String.Empty;

            //verifica que no este vacio el nombre del archivo
            if (!string.IsNullOrEmpty(fileName))
            {
                //obtiene nombre de carpeta
                carpeta = System.IO.Path.GetFileNameWithoutExtension(fileName);
                //obtiene la ruta del proyecto
                string rutaProyecto = HttpContext.Current.Server.MapPath("~\\Documentos\\Factura\\Factura" + numRan + "\\");
                //se obtiene la direccion en la que se guardará la factura
                DirectoryInfo dir = new DirectoryInfo(@"" + rutaProyecto + carpeta + "\\");
                //se crea la ruta si no existe
                if (!dir.Exists) dir.Create();
                //se crea la ruta del archivo
                path = Path.Combine(dir.FullName, fileName);
                //se crea un objeto para manejar el archivo
                MIME_b_SinglepartBase byteObj = (MIME_b_SinglepartBase)entity.Body;
                Stream decodedDataStream = byteObj.GetDataStream();
                //Se crea un stream para guardar el archivo
                using (FileStream fs = new FileStream(path, FileMode.Create))
                {
                    //se guarda el archivo
                    LumiSoft.Net.Net_Utils.StreamCopy(decodedDataStream, fs, 4000);
                    //se cierra el stream
                    fs.Close();
                }
            }
            return true;
        }
        catch (Exception e)
        {
            return false;
        }
    }

    /// <summary>
    /// Método para obtener la lista de correos a consultar
    /// </summary>
    /// <param name="lstFacturaCorreo"></param>
    /// <returns></returns>
    private List<FacturaCorreo> fn_ObtenerDireccionCorreoOficina(List<FacturaCorreo> lstFacturaCorreo)
    {
        try
        {
            //instancia clase de conexion
            Conexion objConexion = new Conexion();
            //consulta para obtener los correos
            string sQuery = "select usuario sUsername,dbo.fn_DecodeB64(contrasenia) sPassword," +
                            " servidorEntrada sHostname,puertoEntrada iPuerto, enableSsl bEnableSSL" +
                            " from dbo.tCorreoPerfil" +
                            " where idPerfilCorreo in (8)";//7
            //Arreglo de los atributos a consulatar 
            string[] sArr = new string[] { "sUsername", "sPassword", "sHostname", "iPuerto", "bEnableSSL" };

            //consulta los correos configurados
            objConexion.ejecutaRecuperaObjetoLista<FacturaCorreo>(sQuery, sArr, lstFacturaCorreo);

            //retorna lista de correos configurados
            return lstFacturaCorreo;
        }
        catch (Exception ex)
        {
            lstFacturaCorreo = new List<FacturaCorreo>();
            return lstFacturaCorreo;
        }
    }

    /// <summary>
    /// Metodo que verifica cada palabra contenida en un texto para comprobar si es una referencia
    /// </summary>
    /// <param name="sTexto"></param>
    /// <returns></returns>
    public string fn_LeerPalabras(string sTexto)
    {
        //Se declara la variable
        string sRefObtenida = "";

        //Se declara un arreglo y se corta el texto por cada palabra tomando como delimitador el espacio entre ellas
        String[] sPalabras = sTexto.Split(' ');
        //Se recorre el arreglo
        foreach (var sPalabra in sPalabras)
        {
            //Se declara una variable para recbir los resultados
            string[] sRes = fn_ValidarTextoReferencia(sPalabra);

            //Se verifica si la palabra corresponde a una referencia
            if (sRes[0].Equals("1"))
            {
                //Si es una referencia se asigna a la variable
                sRefObtenida = sRes[1].ToString();
            }
        }

        //Se retorna la variable
        return sRefObtenida;
    }

    /// <summary>
    /// Metodo que verifica si el texto obtenido es una referencia
    /// </summary>
    /// <param name="sCadena"></param>
    /// <returns></returns>
    public string[] fn_ValidarTextoReferencia(string sCadena)
    {
        //Se declara una variable
        string sCadenaTemp = "";

        //Patron de comparación
        string pattern = @"[\[]";

        //Se declara el arreglo de respuesta [0] para (0: no es referencia, 1: es referencia) [1] para retronar la referencia
        string[] sResultado = new string[2];

        //Se verifica si la cadena tiene [
        if (Regex.IsMatch(sCadena, pattern))
        {
            //Si la cadena contiene [ se remplazan por un /
            sCadenaTemp = sCadena.Replace("[[", "[").Replace("[", "/");
        }
        else
        {
            //En caso contrario se asigna la variable sin modificaciones
            sCadenaTemp = sCadena;
        }

        //Se instanacía la clase COnexion
        Conexion objConexion = new Conexion();
        //Se crea la consulta
        string sQuery = "SELECT " +
                        "CASE " +
                            "WHEN(SELECT COUNT(tsr.refOperativa) FROM tSubReferencia tsr WHERE tsr.refOperativa = '" + sCadenaTemp + "') > 0 THEN 1 " +
                            "ELSE 0 " +
                        "END";
        //EL resultado se almacena en un arreglo
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

        //Se busca en el indice 1 el resultado de la consulta
        if (sRes[1].Equals("1"))
        {
            //Si corresponde a  una referencia se retorna true
            sResultado[0] = "1";
            sResultado[1] = sCadenaTemp;
        }
        else
        {
            //Caso contrario se retorna false
            sResultado[0] = "0";
            sResultado[1] = "";
        }

        return sResultado;
    }

    /// <summary>
    /// Método para guardar el archivo que envia Terminal
    /// </summary>
    /// <param name="sRutaArchivo">Ruta donde se guarda el archivo que se envia por correo y se lee via WS</param>
    private void fn_GuardarDatosTerminal(string sRutaArchivo)
    {
        //Se instancia la clase
        Email objCorreo = new Email("Registro Reporte");
        //Se manda un correo para saber que ocurrio con la carga final y se pasa el archivo
        objCorreo.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.Normal);
        //Se agrega el destino
        objCorreo._AddTo("jesus.guerrero@nadglobal.com");
        try
        {
            //Se instancia la clase
            Tools objCarga = new Tools();
            Resultado objResultado = new Resultado();
            //Se obtienen las subcarpetas
            string[] arrSubCarpetas = Directory.GetDirectories(sRutaArchivo);
            //variable nombre
            string sNombreArchivo = "";
            string sNuevaRuta = HttpContext.Current.Server.MapPath("../Documentos/Tools/");
            string sRutaFinal = "";
            
            //Se recorren las subcarpetas en caso de haber mas de un reporte
            foreach (string carpeta in arrSubCarpetas)
            {
                //Se obtiene el directorio
                DirectoryInfo dir = new DirectoryInfo(carpeta);
                //Se obtiene el archivo y se mueve
                string[] files = Directory.GetFiles(sRutaArchivo + "//"+dir.Name);

                //Se recorre la lista de archivos y se pasa el nombre
                foreach (var sArch in files)
                {
                    sNombreArchivo = Path.GetFileName(sArch);
                    //Se crea una carpeta
                    if (!Directory.Exists(sNuevaRuta + sNombreArchivo.Split('.')[0]))
                    {
                        //Se crea la carpeta
                        Directory.CreateDirectory(sNuevaRuta + sNombreArchivo.Split('.')[0]);
                    }
                    sRutaFinal = Path.Combine(sNuevaRuta, sNombreArchivo.Split('.')[0], sNombreArchivo);
                    //Se copia el archivo a la carpeta de Tools
                    File.Copy(sArch, sRutaFinal, true);
                }
                //Se valida que si haya archivos
                if (sNombreArchivo != "")
                {
                    //Se llama al metodo
                    objCarga.fn_CargarArchivoProv(sNombreArchivo, 1,2,objCarga);
                }
                else
                {
                    //Se asigna error
                    objResultado.iResultado = 0;
                    objResultado.sMensaje = "Ocurrio un error al mover el archivo o al obtenerlo: "+sNombreArchivo;
                }
                //Se agrega el mensaje
                objCorreo._AddBody(objResultado.sMensaje);
                try
                {
                    //Se adjunta el archivo
                    objCorreo._AddAttachment(sRutaArchivo + "//" + dir.Name + "//" + sNombreArchivo);
                }
                catch { }//Si no hay archivo no se adjunta
            }
            
            //Se manda correo
            objCorreo.sendMail();
        }catch(Exception ex)
        {
            //Se agrega el mensaje
            objCorreo._AddBody("Ocurrio un error innesperado al cargar los archivos de Terminal, favor de revisarlo con el administrador");
            //Se manda correo
            objCorreo.sendMail();
        }
    }

}
