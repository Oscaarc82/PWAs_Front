using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using LumiSoft.Net.Mail;
using LumiSoft.Net.MIME;
using LumiSoft.Net.POP3.Client;

/// <summary>
/// Summary description for ComplementoPagoCorreo
/// </summary>
public class ComplementoPagoCorreo
{
    public ComplementoPagoCorreo()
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
    public string sEstatusConfirmacionGuardado { set; get; }
    public bool bReporteL { set; get; }
    public string siTipoCarga { get; set; }



    private POP3_ClientMessageCollection messages { get; set; }
    private static string sAlertaComplementoPagoCorreo = "Alerta complemento de pago por correo";

    /// <summary>
    /// Método para consultar las direcciones de correo configuradas de las oficinas 
    /// <param name="objComplementoPagoCorreo"></param>
    /// </summary>
    /// 

    public void fn_ObtenerDireccionCorreoOficina(ComplementoPagoCorreo objComplementoPagoCorreo, List<ComplementoPagoCorreo> lstComplementoPagoCorreo)
    {
        try
        {
            //se obtiene los correos de las oficinas a consultar 
            objComplementoPagoCorreo.fn_ObtenerDireccionCorreoOficina(lstComplementoPagoCorreo);
            

            if (lstComplementoPagoCorreo.Count >= 0)
            {
                //inicia clase para enviar correos de alerta
                Email objEmail = new Email("Registro CP - Factura - NC por Correo");
                //instancia clase para mover archivos a direccion ftp
                ServicioFtp objServicioFtp = new ServicioFtp("transferenciaArchivo");
                objServicioFtp.fn_ObtenerServidorFtp(objServicioFtp);

                foreach (ComplementoPagoCorreo objComplementoPago in lstComplementoPagoCorreo)
                {
                    //Método que inicia la conexion con una dirección de correo
                    objComplementoPago.fn_ConsultarComplementosCorreo(objComplementoPago, objEmail, objServicioFtp);
                }
            }
            else
            {
                //no existen correos de oficinas configurados
                objComplementoPagoCorreo.bError = true;
                objComplementoPagoCorreo.sMensaje = "No existen direcciones configuradas para consultar sus correos.";
            }
        }
        catch (Exception ex)
        {
            //excepsion al obtener las direcciones de correo 
            objComplementoPagoCorreo.bError = true;
            objComplementoPagoCorreo.sMensaje = "Excepción al obtener las direcciones de correo: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para obtener la lista de correos a consultar
    /// </summary>
    /// <param name="lstComplementoPagoCorreo"></param>
    /// <returns></returns>
    private List<ComplementoPagoCorreo> fn_ObtenerDireccionCorreoOficina(List<ComplementoPagoCorreo> lstComplementoPagoCorreo)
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
            objConexion.ejecutaRecuperaObjetoLista<ComplementoPagoCorreo>(sQuery, sArr, lstComplementoPagoCorreo);

            //retorna lista de correos configurados
            return lstComplementoPagoCorreo;
        }
        catch (Exception ex)
        {
            lstComplementoPagoCorreo = new List<ComplementoPagoCorreo>();
            return lstComplementoPagoCorreo;
        }
    }

    /// <summary>
    /// Método que obtiene la configuración del correo
    /// </summary>
    /// <param name="objComplementoPagoCorreo"></param>
    /// <param name="pop3"></param>
    private void fn_ConsultarCorreos(ComplementoPagoCorreo objComplementoPagoCorreo, POP3_Client pop3)
    {
        try
        {
            //Conectándose al servidor de correo
            pop3.Connect(objComplementoPagoCorreo.sHostname, objComplementoPagoCorreo.iPuerto, objComplementoPagoCorreo.bEnableSSL);
            //Autenticando al usuario
            pop3.Authenticate(objComplementoPagoCorreo.sUsername, objComplementoPagoCorreo.sPassword, objComplementoPagoCorreo.bEnableSSL);
            //Crea una colección para guardar los correos
            objComplementoPagoCorreo.messages = pop3.Messages;
            objComplementoPagoCorreo.iContadorCorreos = messages.Count;
            objComplementoPagoCorreo.bError = false;
            objComplementoPagoCorreo.sMensaje = "Correo consultado correctamente.";
        }
        catch (Exception ex)
        {
            //Se marca el mensaje para eliminación
            objComplementoPagoCorreo.bError = true;
            objComplementoPagoCorreo.sMensaje = "Error al descargar correos: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método que inicia la conexion con una dirección de correo
    /// </summary>
    /// <param name="objComplementoPagoCorreo"></param>
    /// <param name="objEmail"></param>
    /// <param name="objServicioFtp"></param>
    private void fn_ConsultarComplementosCorreo(ComplementoPagoCorreo objComplementoPagoCorreo, Email objEmail, ServicioFtp objServicioFtp)
    {
        //correos en lista de distribucion
        string sListaDistribucion = "";
        string sListaDistribucionpropios = "";
        try
        {
            //inicia conexion
            Conexion oConexion = new Conexion();
            //inicia query
            string sQuery = "(select 'errordeenvionadsi@nadglobal.com') UNION" +
                            " select tu.correoElectronico from tListaDistribucionUsuario tld" +
                            " join tUsuarios tu on tld.idUsuario = tu.idUsuario" +
                            " join cListaDistribucion cld on tld.idListaDistribucion = cld.idListaDistribucion" +
                            " where cld.nombreLista = '" + sAlertaComplementoPagoCorreo + "'";

            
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
            sQuery = "(select 'errordeenvionadsipropios@nadglobal.com') UNION" +
                       " select tu.correoElectronico from tListaDistribucionUsuario tld" +
                       " join tUsuarios tu on tld.idUsuario = tu.idUsuario" +
                       " join cListaDistribucion cld on tld.idListaDistribucion = cld.idListaDistribucion" +
                       " where cld.nombreLista = '" + sAlertaComplementoPagoCorreo + "'";
           
            List<string> lListaDistribucionproios = oConexion.ejecutarConsultaRegistroMultiples(sQuery);
            //valida consulta correcta
            if (lListaDistribucionproios[0] == "1")
            {
                //recorre los correos consultados
                for (int i = 0; i < lListaDistribucionproios.Count(); i++)
                {
                    //omite el primer registro
                    if (i > 0)
                    {
                        sListaDistribucionpropios += lListaDistribucionproios[i].ToString() + ";";
                    }
                }
            }
            //valida que se consultaran correos
            if (sListaDistribucionpropios.Length > 0)
            {
                //quita el último ";"
                sListaDistribucionpropios = sListaDistribucionpropios.Substring(0, sListaDistribucionpropios.Length - 1);
            }

            //instancia clase que permite hacer coneccion con una dirección de correo
            POP3_Client pop3 = new POP3_Client();
            //método para establecer conexion con la dirección de correo
            objComplementoPagoCorreo.fn_ConsultarCorreos(objComplementoPagoCorreo, pop3);
            //Se asigna po defecto el valor
            objComplementoPagoCorreo.bReporteL = false;
            //si se consulto correctamnete el correo
            if (!objComplementoPagoCorreo.bError)
            {
                if (objComplementoPagoCorreo.iContadorCorreos > 0)
                {
                    //lee cada uno de los correos nuevos
                    for (int cntMsg = 0; cntMsg < objComplementoPagoCorreo.iContadorCorreos; cntMsg++)
                    {
                        //Metodo para consultar y descargar adjuntos de los correos nuevo
                        objComplementoPagoCorreo.fn_ConsultaCorreoNuevo(objComplementoPagoCorreo, objServicioFtp, pop3, cntMsg);
                        //string res = "";
                        string asunto = objEmail.sAsunto;

                        //Si el correo era de terminal no se manda correo
                        if (!objComplementoPagoCorreo.bReporteL)
                        {
                            //El estatus cargado por el momento no se manda correo
                            if (objComplementoPagoCorreo.sEstatusConfirmacionGuardado == "cargado")
                            {
                                #region Datos antiguos
                                //objEmail.sAsunto = "Confirmación de carga de complementos de pago";
                                //objEmail.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.Normal);

                                //objComplementoPagoCorreo.sSender = "notificacionescargacomplementos@nadglobal.com";
                                ////agrega destino
                                //objEmail._AddTo(objComplementoPagoCorreo.sSender);
                                ////Agrega en copia a la lista de distribución
                                ////objEmail._AddCC(sListaDistribucion);
                                ////agraga mensaje
                                //objEmail._AddBody(objComplementoPagoCorreo.sMensaje);
                                ////envia correo
                                //objEmail.sendMail();
                                //objEmail.sAsunto = asunto;
                                //objComplementoPagoCorreo.sEstatusConfirmacionGuardado = "";
                                #endregion

                            }
                            else if (objComplementoPagoCorreo.sEstatusConfirmacionGuardado == "Error")
                            {
                                #region Datos antiguos
                                //objEmail.sAsunto = "Error en el envío de carga de complementos de pago";
                                //objEmail.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.Normal);

                                ////agrega destino
                                ////sobjComplementoPagoCorreo.sSender = "errordeenvionadsi@nadglobal.com";
                                ////objEmail._AddTo(objComplementoPagoCorreo.sSender);
                                //objEmail._AddTo(sListaDistribucion);
                                ////Agrega en copia a la lista de distribución
                                ////objEmail._AddCC(sListaDistribucion);
                                ////agraga mensaje
                                //objEmail._AddBody(objComplementoPagoCorreo.sMensaje);
                                ////envia correo
                                //objEmail.sendMail();
                                //objEmail.sAsunto = asunto;
                                //objComplementoPagoCorreo.sEstatusConfirmacionGuardado = "";
                                #endregion
                                //Se guarda en base de datos solo los datos no cargados


                            }
                            else
                            {
                                #region Datos antiguos
                                //objEmail.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.Normal);

                                ////agrega destino
                                ////objEmail._AddTo(objComplementoPagoCorreo.sSender);
                                //objEmail._AddTo(sListaDistribucion);
                                ////Agrega en copia a la lista de distribución
                                ////objEmail._AddCC(sListaDistribucion);
                                ////agraga mensaje
                                //objEmail._AddBody(objComplementoPagoCorreo.sMensaje);
                                ////envia correo
                                //objEmail.sendMail();
                                #endregion
                            }
                        }

                    }

                    


                    objComplementoPagoCorreo.bError = false;
                    objComplementoPagoCorreo.sMensaje = "Correo: " + objComplementoPagoCorreo.sUsername + ", consultado con éxito";
                }
                else
                {
                    //error no hay correos que leer
                    objComplementoPagoCorreo.bError = true;
                    objComplementoPagoCorreo.sMensaje = "No hay mensajes de correo que consultar";

                }
            }
            else
            {

                //inicia la configuración, asigna destinos, cuerpo y envia correo
                objEmail.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.Normal);
                //agrega destinos
                objEmail._AddTo(sListaDistribucion);
                //agrega mensaje
                objEmail._AddBody(objComplementoPagoCorreo.sMensaje);
                //envia correo
                objEmail.sendMail();

            }
            //Una vez terminada la lectura de los correos, verifica si se hace el envio de las 
            //notificaciones programadas cada 30 min
            //----------------------------------------------------------------------------------------- //--------- descomentar
            if (fn_ValidarEnvioNotificacion())
            {
                //Si aplica se manda correo
                fn_EnviarCorreoNotificacion(sListaDistribucion, sListaDistribucionpropios);
            }
            // ------------------------------------------------------------------------------
            // cometra solo pruebas                                                        //--
            //fn_EnviarCorreoNotificacion(sListaDistribucion, sListaDistribucionpropios);    //--
            // -----------------------------------------------------------------------------
            //De no ser asi no se envia y se espera a la siguientes lecturas de correos
            //cierra la conexión con la dirección de correo
            objComplementoPagoCorreo.fn_CerrarCorreo(pop3);
        }
        catch (Exception ex)
        {
            //atrapa excepcion al consultar correo
            objComplementoPagoCorreo.bError = true;
            objComplementoPagoCorreo.sMensaje = "Excepción al consultar correos configurados: " + ex.Message.ToString();

            //inicia la configuración, asigna destinos, cuerpo y envia correo
            objEmail.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.Normal);
            //agrega destinos
            objEmail._AddTo(sListaDistribucion);
            //agrega mensaje
            objEmail._AddBody(objComplementoPagoCorreo.sMensaje);
            //envia correo
            objEmail.sendMail();

        }
    }


    /// <summary>
    /// Metodo para consultar y descargar adjuntos de los correos nuevos
    /// </summary>
    /// <param name="objComplementoPagoCorreo"></param>
    /// <param name="objServicioFtp"></param>
    /// <param name="pop3"></param>
    /// <param name="cntMsg"></param>
    private void fn_ConsultaCorreoNuevo(ComplementoPagoCorreo objComplementoPagoCorreo, ServicioFtp objServicioFtp, POP3_Client pop3, int cntMsg)
    {
        try
        {
            string tablaCP = "", tablaF = "", alertEncabezado = "style='color: #31708f; background-color: #d9edf7; border-color: #bce8f1;'";
            ;
            string tablaUnica = "";
            string sTablaErrores = "";
            string encabezadoCP = "<table>";
            string encabezadoF = "<table>";
            //string encabezadoCP = "<table><tr><th " + alertEncabezado + ">Datos Complemento de Pago</th>" +
            //                               "<th " + alertEncabezado + ">Cliente</th>" +
            //                               "<th " + alertEncabezado + ">Proveedor</th>" +
            //                               "<th " + alertEncabezado + ">Estatus</th>" +
            //                               "</tr>";
            //string encabezadoF = "<table><tr><th " + alertEncabezado + ">Datos Factura</th>" +
            //                               "<th " + alertEncabezado + ">Cliente</th>" +
            //                               "<th " + alertEncabezado + ">Proveedor</th>" +
            //                               "<th " + alertEncabezado + ">Estatus</th>" +
            //                               "</tr>";
            string alertEncabezadoError = "style='color: #8d6e09; background-color: #f4ce59; border-color: #bce8f1;'";
            string alertCuerpoError = "style='color: #a57f0b; background-color: #f7dc8a; border-color: #bce8f1;'";
            string sFolio = "", sUuid = "", sEstatus = "";
            //se crea una carpeta con un numer aleatorio para trabajar los archivos
            Random objRandom = new Random(); int numRan = objRandom.Next(999);
            //se obtiene la direccion en la que se guardará el complemento
            DirectoryInfo dir = new DirectoryInfo(HttpContext.Current.Server.MapPath
            ("~\\Documentos\\DocumentoPorCorreo\\") + "DocumentoPorCorreo" + numRan + "");
            //crea una carpeta para descargar los adjuntos de los mensajes de correo
            if (dir.Exists) dir.Delete(true);
            if (!dir.Exists) dir.Create();
            //descarga los adjuntos del correo actual
            objComplementoPagoCorreo.fn_DescargaArchivoCorreo(objComplementoPagoCorreo, pop3, cntMsg, numRan);
            //damos todos los permisos a los archivos descargados
            ArchivoZip objZip = new ArchivoZip();
            ArchivoXML objArchivoXML = new ArchivoXML();
            ComplementoPago objComplementoPago;
            FacturaXML objFacturaXML;
            objZip.fn_AsignarPermisosCarpeta(dir.FullName);
            //valida que se decargaran adjuntos
            if (!objComplementoPagoCorreo.bError)
            {
                if (!objComplementoPagoCorreo.bReporteL)
                {
                    //obtiene todos los archivos descargados, incluso si estan dentro de carpetas o zip
                    List<ArchivoFactura> lstArchivos = new List<ArchivoFactura>();
                    List<ArchivoFactura> lstArchivoErrores = new List<ArchivoFactura>();
                    List<ArchivoFactura> lstArchivoCorrectos = new List<ArchivoFactura>();

                    string sRes = objZip.fn_ObtenerListaArchivos(lstArchivos, dir.FullName);

                    if (sRes == "1")
                    {
                        //se recorre lista para verificar que contengan su pdf y xml
                        for (int c = 0; c < lstArchivos.Count; c++)
                        {
                            //se verifica que contengan los dos archivos pdf y xml
                            if (lstArchivos[c].sNomArchivoPdf == null || lstArchivos[c].sNomArchivoXml == null)
                            {
                                //se agrega a lista de errores
                                lstArchivoErrores.Add(lstArchivos[c]);
                            }
                            else
                            {
                                //se agrega a lista de correctos 
                                lstArchivoCorrectos.Add(lstArchivos[c]);
                            }
                        }

                        //se limpia lista original 
                        lstArchivos.Clear();

                        //se llena con los datos correctos 
                        lstArchivos.AddRange(lstArchivoCorrectos);
                        int p = 0, i = 0, e = 0;

                        foreach (ArchivoFactura objArchivo in lstArchivos)
                        {
                            objArchivoXML.fn_LeerEncabezado(objArchivo);
                            switch (objArchivo.sTipo)
                            {
                                case "P":
                                    p++;
                                    break;
                                case "I":
                                    i++;
                                    break;
                                case "E":
                                    e++;
                                    break;
                            }
                        }


                        foreach (ArchivoFactura objArchivo in lstArchivos)
                        {
                            sTablaErrores = "";
                            objArchivoXML.fn_LeerEncabezado(objArchivo);
                            switch (objArchivo.sTipo)
                            {
                                // 
                                // C O M P L E M E N T O  P A G O
                                //
                                case "P":
                                    objComplementoPago = new ComplementoPago();
                                    //Se asigna el email del remitente
                                    objArchivo.sRemitente = sSender;
                                    string fecha = System.DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss");
                                    // para guardar en S3
                                    ServicioS3 servicioS3_CP = new ServicioS3();
                                    servicioS3_CP.fn_BuscarRutasMover(servicioS3_CP, "ComplementoPago");
                                    servicioS3_CP.sRutaDestinoBucketS3 += (objArchivo.sCarpeta + "_" + fecha + "/");
                                    objArchivo.sRutaS3 = servicioS3_CP.sRutaDestinoBucketS3+ System.IO.Path.GetFileNameWithoutExtension(objArchivo.sNomArchivoPdf);
                                    // se agrega carpeta de RUTA EN FTP
                                    //objArchivo.sCarpeta = "ComplementoDePago\\" + objArchivo.sCarpeta + "_" + fecha;
                                    objArchivo.sCarpeta = "";
                                    objArchivo.sCarpetaCont = "ComplementoDePago\\" + objArchivo.sCarpetaCont;
                                    
                                    //Método para guardar el complemento en base de datos
                                    objComplementoPago.fn_GuardarComplementoPago(objComplementoPago, objArchivo, 1, 0, objComplementoPagoCorreo.sUsername);
                                    sFolio = objComplementoPago.sNoComplementoPago;
                                    sUuid = objComplementoPago.sUuid;
                                    if (objComplementoPago.iType != 0)
                                    {
                                        objComplementoPagoCorreo.siTipoCarga = objComplementoPago.iType.ToString();
                                    }
                                    //Método para obtener los mensajes a mostrar al usuario
                                    objComplementoPago.fn_ObtenerMensajes(objComplementoPago);
                                    //valida el cliente y proveedor de los complementos
                                    tablaUnica = objComplementoPago.fn_ValidarComplementoCorreo(objComplementoPago);
                                    //Se valida si en la asignacion solo son errores
                                    if(tablaUnica.Contains("No Cargado"))
                                    {
                                        //Se llena la lista con el dato
                                        sTablaErrores += tablaUnica;
                                    }
                                    tablaCP += tablaUnica;
                                    if (objComplementoPago.iResultadoArchivo == 0 || objComplementoPago.iResultadoComplementoPago == 0
                                        || objComplementoPago.iResultadoFacturas == 0 || objComplementoPago.iResultadoProveedor == 0
                                        || objComplementoPago.iResultadoCliente == 0)
                                    {
                                        sEstatus = "No Cargada";
                                        sEstatusConfirmacionGuardado = "Error";
                                    }
                                    else
                                    {
                                        sEstatus = "Cargada";
                                        sEstatusConfirmacionGuardado = "cargado";
                                    }
                                    //transfiere archivo al servidor ftp
                                    //objServicioFtp.fn_MoverArchivoAFtp(objServicioFtp, objArchivo, objArchivo.sRutaProyecto);
                                    // mover archivos al S3
                                    servicioS3_CP.sRutaArchivoLocal = objArchivo.sRutaProyecto + "\\" + objArchivo.sNomArchivoPdf;
                                    servicioS3_CP.sNombreArchivo = objArchivo.sNomArchivoPdf;
                                    servicioS3_CP.fn_ServiciosS3(servicioS3_CP, "Mover");
                                    servicioS3_CP.sRutaArchivoLocal = objArchivo.sRutaXml;
                                    servicioS3_CP.sNombreArchivo = objArchivo.sNomArchivoXml;
                                    servicioS3_CP.fn_ServiciosS3(servicioS3_CP, "Mover");
                                    p--;
                                    //Entra al último registro
                                    if (p == 0)
                                    {
                                        //se valida que existan elementos en lista de errores 
                                        if (lstArchivoErrores.Count != 0)
                                        {
                                            tablaCP += "<tr><th " + alertEncabezadoError + ">  </th>" +
                                                           "<th " + alertEncabezadoError + ">Nombre Archivo PDF</th>" +
                                                           "<th " + alertEncabezadoError + ">Nombre Archivo XML</th>" +
                                                           "<th " + alertEncabezadoError + ">Estatus</th>" +
                                                           "</tr>";

                                            //se recorre lista de errores para agregar archivos faltantes 
                                            foreach (ArchivoFactura objArchivosComplementoErrores in lstArchivoErrores)
                                            {
                                                string pdf = "";
                                                string xml = "";

                                                //se valida cual archivo falta 
                                                if (objArchivosComplementoErrores.sNomArchivoPdf == null)
                                                {
                                                    pdf = " Archivo no cargado ";
                                                }
                                                else
                                                {
                                                    pdf = objArchivosComplementoErrores.sNomArchivoPdf;
                                                }
                                                if (objArchivosComplementoErrores.sNomArchivoXml == null)
                                                {
                                                    xml = " Archivo no cargado ";
                                                }
                                                else
                                                {
                                                    xml = objArchivosComplementoErrores.sNomArchivoXml;
                                                }

                                                //se agrega renglon con nombre de archivos faltantes 
                                                tablaCP += "<tr><th " + alertCuerpoError + "> Alerta </th>" +
                                               "<th " + alertCuerpoError + ">" + pdf + " </th>" +
                                                "<th " + alertCuerpoError + ">" + xml + "</th>" +
                                               "<th " + alertCuerpoError + "> No Cargado </th>" +
                                               "</tr>";
                                            }
                                        }
                                        tablaCP += "</table>";
                                        tablaCP = encabezadoCP + tablaCP;
                                    }
                                    tablaUnica = encabezadoCP + tablaUnica + "</table>";
                                    break;
                                // 
                                // F A C T U R A 
                                //
                                case "I":
                                    objFacturaXML = new FacturaXML();
                                    //Se declara la variable para el idSubReferencia
                                    int iIdSubReferenia = 0;

                                    //Se declara una variable para identificar si la refOpertaiva se encontro en el body o Subject del correo
                                    bool bRefEncontrada = false;

                                    //Si  la erfOperativa se encontro en el Subjet o Body
                                    if (objComplementoPagoCorreo.sSubReferencia != null)
                                    {
                                        //Se obtiene el idReferencia correspondiente y se le asigna
                                        iIdSubReferenia = objFacturaXML.fn_ObtenerIdSubReferencia(objComplementoPagoCorreo.sSubReferencia);
                                        bRefEncontrada = true;
                                    }

                                    //obtiene información de la subreferencias
                                    Referencia objReferenciaPrincipal = new Referencia();
                                    objReferenciaPrincipal.iIdSubReferencia = iIdSubReferenia;
                                    objReferenciaPrincipal.fn_ObtenerDatosReferencia(objReferenciaPrincipal);

                                    //Se verifca si ninguno de los archivos tiene en el nombre la referencia

                                    int iContRefNombre = 0;

                                    // Se toma el nombre del archivo y se le quita la extencion
                                    string[] sCadenas = objArchivo.sNomArchivoXml.Split('.');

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



                                    // Si por lo menos algun archivo tiene en su nombre la refOperativa se asina cada uno independiente
                                    if (iContRefNombre != 0)
                                    {
                                        //Se verifica si la subReferencia se encontro en el nombre del archivo zip
                                        if (iIdSubReferenia == 0 && bRefEncontrada == false)
                                        {
                                            //Se toma el nombre del archivo y se le quita la extencion
                                            sCadenas = objArchivo.sNomArchivoXml.Split('.');

                                            //Si se encuentra un _ de corta la cadena
                                            //Patron de comparación
                                            pattern = @"[_]";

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
                                            string[] sResNombreZip = fn_ValidarTextoReferencia(objArchivo.sCarpetaCont);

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
                                    objArchivo.sRemitente = sSender;
                                    //Se valida el eststus de la referencia
                                    if (!objFacturaXML.fn_ValidarEstatusReferencia(iIdSubReferenia))
                                    {
                                        //Si retorna false no se asigna la referencia
                                        iIdSubReferenia = 0;
                                    }

                                    // Validar nombre del archivo para asegurar que no esta cargado un archivo con el mismo nombre y evitar que se remplace el archivo.
                                    objFacturaXML.fn_ValidarNombreArchivoPdf(objArchivo, objArchivo.sRutaProyecto);
                                    objFacturaXML.fn_ValidarNombreArchivoXML(objArchivo, objArchivo.sRutaProyecto);

                                    //Objeto S3 Para su envio 
                                    ServicioS3 servicioS3 = new ServicioS3();
                                    servicioS3.fn_BuscarRutasMover(servicioS3, "Factura");
                                    servicioS3.sRutaDestinoBucketS3 +=( (System.IO.Path.GetFileNameWithoutExtension(objArchivo.sNomArchivoPdf)) + "/");
                                    objArchivo.sCarpeta_S3 = servicioS3.sRutaDestinoBucketS3;

                                    // se agrega carpeta de RUTA EN FTP
                                    //objArchivo.sCarpeta = "Facturas_SubReferencias\\" + objArchivo.sCarpeta;
                                    objArchivo.sCarpeta = "Facturas_SubReferencias\\" + (System.IO.Path.GetFileNameWithoutExtension(objArchivo.sNomArchivoPdf));
                                    objArchivo.sCarpetaCont = "Facturas_SubReferencias\\" + objArchivo.sCarpetaCont;
                                    //Método para guardar la factura en base de datos
                                    objFacturaXML.fn_GuardarFactura(objFacturaXML, objArchivo, iIdSubReferenia, 1, 1, objComplementoPagoCorreo.sUsername);
                                    sFolio = objFacturaXML.sNoFactura;
                                    sUuid = objFacturaXML.sUuid;
                                    //Método para obtener los mensajes a mostrar al usuario
                                    objFacturaXML.fn_ObtenerMensajes(objFacturaXML);
                                    //valida el cliente y proveedor de las facturas
                                    tablaUnica = objFacturaXML.fn_ValidarFacturaCorreo(objFacturaXML);
                                    //Se valida si es un error
                                    if(tablaUnica.Contains("No Cargado"))
                                    {
                                        //Se agrega a la lista
                                        sTablaErrores = tablaUnica;
                                    }
                                    tablaF += tablaUnica;
                                    if (objFacturaXML.iResultadoArchivo == 0 || objFacturaXML.iResultadoFactura == 0 ||
                                        objFacturaXML.iResultadoProveedor == 0 || objFacturaXML.iResultadoCliente == 0)
                                    {
                                        sEstatus = "No Cargada";
                                        //sEstatusConfirmacionGuardado = false;
                                    }
                                    else
                                    {
                                        sEstatus = "Cargada";
                                        //sEstatusConfirmacionGuardado = true;
                                    }
                                    // se checa si se guardo bien 
                                    if (objFacturaXML.iResultado == 1)
                                    {
                                        // mover archivos al s3
                                        servicioS3.sRutaArchivoLocal = objArchivo.sRutaProyecto+"\\"+ objArchivo.sNomArchivoPdf;
                                        servicioS3.sNombreArchivo = objArchivo.sNomArchivoPdf;
                                        servicioS3.fn_ServiciosS3(servicioS3, "Mover");
                                        servicioS3.sRutaArchivoLocal = objArchivo.sRutaXml;
                                        servicioS3.sNombreArchivo = objArchivo.sNomArchivoXml;
                                        servicioS3.fn_ServiciosS3(servicioS3, "Mover");
                                    }
                                    //Regresamos idSubReferencia a 0
                                    if (bRefEncontrada == false && iContRefNombre != 0)
                                    {
                                        iIdSubReferenia = 0;
                                    }

                                    i--;
                                    //cierra tabla
                                    if (i == 0)
                                    {
                                        //se valida que existan elementos en lista de errores 
                                        if (lstArchivoErrores.Count != 0)
                                        {
                                            //se agrega encabezado de errores
                                            tablaF += "<tr><th " + alertEncabezadoError + ">  </th>" +
                                                           "<th " + alertEncabezadoError + ">Nombre Archivo PDF</th>" +
                                                           "<th " + alertEncabezadoError + ">Nombre Archivo XML</th>" +
                                                           "<th " + alertEncabezadoError + ">Estatus</th>" +
                                                           "</tr>";

                                            //se recorre lista de errores para agregar archivos faltantes 
                                            foreach (ArchivoFactura objArchivosFacErrores in lstArchivoErrores)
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
                                                tablaF += "<tr><th " + alertCuerpoError + "> Alerta </th>" +
                                               "<th " + alertCuerpoError + ">" + pdf + " </th>" +
                                                "<th " + alertCuerpoError + ">" + xml + "</th>" +
                                               "<th " + alertCuerpoError + "> No Cargado </th>" +
                                               "</tr>";
                                            }
                                        }
                                        tablaF += "</table>";
                                        tablaF = encabezadoF + tablaF;
                                    }
                                    tablaUnica = encabezadoF + tablaUnica + "</table>";
                                    break;
                                //
                                // N O T A S  D E  C R É D I T O
                                //
                                case "E":

                                    break;
                                default:

                                    break;
                            }
                            objComplementoPagoCorreo.fn_InsertarLogWS(objArchivo.sTipo, sSender, sTablaErrores, sFolio, sUuid, sEstatus, objComplementoPagoCorreo.siTipoCarga);
                        }
                        objComplementoPagoCorreo.bError = false;
                        objComplementoPagoCorreo.sMensaje = tablaCP + tablaF;
                    }
                    else
                    {
                        //ocurrió un error al listar los complementos
                        objComplementoPagoCorreo.bError = true;
                        objComplementoPagoCorreo.sMensaje = "Ocurrio un error al listar los archivos de complemento de pago: " + sRes;
                    }
                }
                else//REPORTE LATELEC
                {
                    //Se llama al metodo para procesar la informacion de TERMINAL
                    fn_GuardarDatosTerminal(dir.FullName);
                    objComplementoPagoCorreo.bError = false;
                    objComplementoPagoCorreo.sMensaje = "No Aplica";
                }
            }
            //se elimina la carpeta creada para trabajar con los complementos descargados
            Directory.Delete(dir.ToString(), true);
            objComplementoPagoCorreo.sSubReferencia = null;
        }
        catch (Exception ex)
        {
            //Excepcion no controlada al consultar mensajes de correo
            objComplementoPagoCorreo.bError = true;
            objComplementoPagoCorreo.sMensaje = "Excepción no controlada al consultar mensajes de correo: " + ex.Message.ToString();
        }

    }

    /// <summary>
    /// Método que descarga el archivos a una dirección de la aplicación
    /// </summary>
    /// <param name="entity"></param>
    /// <param name="numRan"></param>
    /// <returns></returns>
    private bool fn_DescargarAdjunto(MIME_Entity entity, int numRan,bool iAplica)
    {
        try
        {
            //se obtiene el nombre del archivo
            string fileName = "";
            if (iAplica)
            {
                fileName = Regex.Replace(entity.ContentType.Parameters["name"].ToLower(), @"[^0-9A-Za-z.]", "", RegexOptions.None);
            }
            else
            {
                fileName = Regex.Replace(entity.ContentDisposition.Param_FileName.ToLower(), @"[^0-9A-Za-z.]", "", RegexOptions.None);
            }
            
            string path = System.String.Empty;
            string carpeta = System.String.Empty;

            //verifica que no este vacio el nombre del archivo
            if (!string.IsNullOrEmpty(fileName))
            {
                //obtiene nombre de carpeta
                carpeta = System.IO.Path.GetFileNameWithoutExtension(fileName);
                string rutaProyecto = HttpContext.Current.Server.MapPath("~\\Documentos\\DocumentoPorCorreo\\DocumentoPorCorreo" + numRan + "\\");
                //se obtiene la direccion en la que se guardará el complemento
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
    /// Método que consulta los correos nuevos de un dominio
    /// </summary>
    /// <param name="objComplementoPagoCorreo"></param>
    /// <param name="pop3"></param>
    /// <param name="numCorreo"></param>
    /// <param name="numRan"></param>
    private void fn_DescargaArchivoCorreo(ComplementoPagoCorreo objComplementoPagoCorreo, POP3_Client pop3, int numCorreo, int numRan)
    {
        try
        {
            //Se obtiene un correo.
            POP3_ClientMessage message = objComplementoPagoCorreo.messages[numCorreo];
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
                        objComplementoPagoCorreo.sSubReferencia = sResBody[1].ToString();
                    }
                    else
                    {
                        //Se descarta el valor ocmo una referencia
                        sSubReferenciaBody = "";
                        objComplementoPagoCorreo.sSubReferencia = null;
                    }
                }

                //Si se encuentra informacion en el asunto y la la subReferencia a un no se ha asignado
                if (mime_message.Subject != "" && objComplementoPagoCorreo.sSubReferencia == null)
                {
                    //Se valida si el asunto tiene lo sig para saber que es un reporte para LATELEC
                    if (mime_message.Subject == "REPORTE TERMINAL NADSI")
                    {
                        objComplementoPagoCorreo.bReporteL = true;
                    }
                    else
                    {
                        
                        //Se obtiene el texto del asunto y se envia para ser leida cada alabra y verificada si es una referencía
                        string sSubReferenciaSubjet = fn_LeerPalabras(mime_message.Subject);

                        //Se valida que corrsponda a una referencia
                        if (sSubReferenciaSubjet != "")
                        {
                            //Se asigna el valor
                            objComplementoPagoCorreo.sSubReferencia = sSubReferenciaSubjet;
                        }
                        else
                        {
                            //Se descarta el valor como una referencia
                            sSubReferenciaSubjet = "";
                            objComplementoPagoCorreo.sSubReferencia = null;
                        }
                        objComplementoPagoCorreo.bReporteL = false;
                    }
                }
                // para complemnto de pago si es Propios se envia con el valor de 2
                if (mime_message.Subject.ToUpper().Contains("PROPIOS"))
                {
                    objComplementoPagoCorreo.siTipoCarga = "2";
                }
                //si es Terceros se envia con el valor de 1
                else if (mime_message.Subject.ToUpper().Contains("TERCEROS"))
                {
                    objComplementoPagoCorreo.siTipoCarga = "1";
                }
                //para nigun caso se envia 0
                else
                {
                    objComplementoPagoCorreo.siTipoCarga = "0";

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
                //Variable temporal para errores de este correo como tal
                //De lograrse identificar lo sucedido favor de comentar
                bool iAplica = false;
                //Se valida quien envio el correo
                if (sSender == "notificaciones.sir@nadglobal.com")
                {
                    iAplica = true;
                }

                //Se obtienen los elementos adjuntos
                MIME_Entity[] attachments = mime_message.Attachments;

                //Se verifica que existan adjuntos
                if (attachments.Length <= 0)
                {
                    //Se marca para eliminación
                    pop3.Messages[numCorreo].MarkForDeletion();
                    objComplementoPagoCorreo.bError = true;
                    objComplementoPagoCorreo.sMensaje = "El correo con asunto: " + mime_message.Subject + " no tiene elementos adjuntos.";
                }
                else
                {
                    //Se lee cada uno de los mensajes adjuntos
                    foreach (MIME_Entity entity in attachments)
                    {
                        //Se valida que se pueda leer el adjunto
                        if (entity.ContentDisposition != null)
                        {
                            if (entity.ContentDisposition.Param_FileName != null|| iAplica==true)
                            {
                                string sNombre = "";
                                //Validacion por el correo que envia el correo
                                if (iAplica)
                                {
                                    //Se toma el nombre del Type y no el del content
                                    sNombre = Regex.Replace(entity.ContentType.Parameters["name"].ToLower(), @"[^0-9A-Za-z.]", "", RegexOptions.None);
                                }
                                else
                                {
                                    sNombre = Regex.Replace(entity.ContentDisposition.Param_FileName.ToLower(), @"[^0-9A-Za-z.]", "", RegexOptions.None);
                                }
                                    
                                //si el archivo es xml
                                if (System.IO.Path.GetExtension(sNombre) == ".zip" ||
                                    System.IO.Path.GetExtension(sNombre) == ".rar" ||
                                    System.IO.Path.GetExtension(sNombre) == ".xml" ||
                                    System.IO.Path.GetExtension(sNombre) == ".pdf")
                                {
                                    //se descarga el archivo
                                    fn_DescargarAdjunto(entity, numRan,iAplica);
                                }
                                else if (objComplementoPagoCorreo.bReporteL && System.IO.Path.GetExtension(sNombre) == ".xlsx")
                                {
                                    //se descarga el archivo
                                    fn_DescargarAdjunto(entity, numRan,false);
                                }
                            }
                            
                        }
                    }
                    //Se marca el mensaje para eliminación
                    pop3.Messages[numCorreo].MarkForDeletion();
                    objComplementoPagoCorreo.bError = false;
                    objComplementoPagoCorreo.sMensaje = "Correos con asunto: " + mime_message.Subject + " se consultado con éxito.";
                }
            }
            else
            {
                //Se marca para eliminación
                pop3.Messages[numCorreo].MarkForDeletion();
                objComplementoPagoCorreo.bError = true;
                objComplementoPagoCorreo.sMensaje = "El mensaje de correo se encuentra vacío.";
            }
        }
        catch (Exception ex)
        {
            objComplementoPagoCorreo.bError = true;
            objComplementoPagoCorreo.sMensaje = "Excepción no controlada al descargar adjuntos: " + ex.Message.ToString();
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
    /// Método para obtener la subReferencia del cuerpo del correo
    /// </summary>
    /// <param name="sCuerpoCorreo"></param>
    /// <returns></returns>
    private string fn_ObtenerSubReferencia(string sCuerpoCorreo)
    {
        try
        {
            sCuerpoCorreo = sCuerpoCorreo.Substring(0, sCuerpoCorreo.IndexOf('\r'));//IS NULL
            sCuerpoCorreo = sCuerpoCorreo.Replace(" ", "").Trim();
            sCuerpoCorreo = fn_InvertirCadena(sCuerpoCorreo);
            sCuerpoCorreo = sCuerpoCorreo.Substring(0, sCuerpoCorreo.IndexOf(":"));
            sCuerpoCorreo = fn_InvertirCadena(sCuerpoCorreo);
            sCuerpoCorreo = sCuerpoCorreo.Replace("[[", "[").Replace("[", "/");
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

    public void fn_InsertarLogWS(string sTipo, string remitente, string html, string noFactura, string uuid, string estatus, string iTipodeCarga)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_GuardarLogWS", 0);
            string sResOut = "";
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@sTipo", SqlDbType.VarChar, sTipo);
                    objConexion.agregarParametroSP("@sRemitente", SqlDbType.VarChar, remitente);
                    objConexion.agregarParametroSP("@sHtml", SqlDbType.VarChar, html);
                    objConexion.agregarParametroSP("@sNoFactura", SqlDbType.VarChar, noFactura);
                    objConexion.agregarParametroSP("@sUuid", SqlDbType.VarChar, uuid);
                    objConexion.agregarParametroSP("@sEstatus", SqlDbType.VarChar, estatus);
                    objConexion.agregarParametroSP("@sTipodeCarga", SqlDbType.Int, iTipodeCarga);
                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProc();
                }
                catch (Exception ex)
                {

                }
            }
        }
        catch (Exception ex)
        {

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
    /// Método para guardar el archivo que envia Terminal
    /// </summary>
    /// <param name="sRutaArchivo">Ruta donde se guarda el archivo que se envia por correo y se lee via WS</param>
    private void fn_GuardarDatosTerminal(string sRutaArchivo)
    {
        //Se instancia la clase
        Tools objCarga = new Tools();
        //Se instancia la clase
        Email objCorreo = new Email("Registro Reporte");
        //Se manda un correo para saber que ocurrio con la carga final y se pasa el archivo
        objCorreo.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.Normal);
        //Se agrega el destino
        objCorreo._AddTo("juan.covarrubias@nadglobal.com");
        objCorreo._AddCC("jesus.guerrero@nadglobal.com;yessica.torres@nadglobal.com");
        //objCorreo._AddTo("jesus.guerrero@nadglobal.com");
        //objCorreo._AddTo("yessica.torres@nadglobal.com");
        

        try
        {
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
                string[] files = Directory.GetFiles(sRutaArchivo + "//" + dir.Name);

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
                    objCarga.fn_CargarArchivoProv(sNombreArchivo, 1, 2, objCarga);
                }
                else
                {
                    //Se asigna error
                    objResultado.iResultado = 0;
                    objResultado.sMensaje = "Ocurrio un error al mover el archivo o al obtenerlo: " + sNombreArchivo;
                }

                //Se agrega el mensaje
                objCorreo._AddBody(objCarga.sMensaje + "\n"+ objCarga.sHTMLError);
                try
                {
                    //Se adjunta el archivo
                    objCorreo._AddAttachment(sRutaArchivo + "//" + dir.Name + "//" + sNombreArchivo);
                }
                catch { }//Si no hay archivo no se adjunta
            }

            //Se manda correo
            objCorreo.sendMail();
        }
        

        catch (Exception ex)
        {
            
            string sPestanaErorr = objCarga.lstErrores[0];
            //Se agrega el mensaje
            objCorreo._AddBody("Ocurrio un error innesperado al cargar los archivos de terminal, en el documento de Excel no se encuentra una ó varias facturas, " +
                               "favor de revisarlo con el administrador. <br><br>"+
                               "< div class='container-fluid fondo-gris-2'>"+ 
                                "<div class='row'>" +
                                    "<div class='col-lg-2 col-md-2 col-sm-2 col-xs-2'>" +
                                        "<tr><th><strong>Pestaña</strong></th></tr>" +
                                    "</div>" +
                                "<div class='col-lg-10 col-md-10 col-sm-10 col-xs-10'>" +
                                    "<tr><th><strong>Observacion</strong></th></tr>" +
                                    "</div>" + sPestanaErorr +
                                "</div></div>" 
                                );
            //Se manda correo
            objCorreo.sendMail();
        }
    }
    /// <summary>
    /// Metoo para validar si ya corresponde un envio
    /// </summary>
    /// <returns></returns>
    private bool fn_ValidarEnvioNotificacion()
    {
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        //Se crea la consulta donde determina si el primer dato registrado fue hace mas de 25 min
        string sQuery = @"select case when DATEDIFF(minute,(select top 1 cast(fecha as time) 
							from tLogCargaWS 
							where iEnvio=0
							order by idLogCargaWS),cast(GETDATE() as time))
							>25 then 1 else 0 end";
        //Se ejecuta la consulta
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se valida si se realizo la consulta de forma exitosa
        if (sRes[0] == "1")
        {
            //Se valida si se hara el envio
            if (sRes[1]=="1")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        else{
            return false;
        }
    }
    
    /// <summary>
    /// Método para permitir enviar cada 30 min las facturas o CP con error
    /// </summary>
    /// <param name="sListaDistribucion"></param>
    private void fn_EnviarCorreoNotificacion(string sListaDistribucion, string sListaDistribucionpropios)
    {
        //inicia clase para enviar correos de alerta
        Email objEmail = new Email("Registro CP - Factura - NC por Correo");
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        //Variables
        string sContenidoFactura = "";
        string sContenidoCP = "";
        string sContenidoCPpropio = "";
        string iIDs = "";
        string dtbCPFinal = "";
        string dtbFacturaFinal = "";
        string dtbCPFinalpropio = "";
        //Se crea la consulta para obtener los datos
        string sQuery = @"select html,idLogCargaWS from tLogCargaWS where iEnvio=0
                            and tipo = 'FACTURA' and estatus='No Cargada'";
        //Se crea tabla para guardar los datos
        DataTable dtbFacturas = new DataTable();
        DataTable dtbCP = new DataTable();
        DataTable dtbCPpropios = new DataTable();
        //Se llena la tabla
        dtbFacturas = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        //Se recorre la tabla y se va generando el correo
        foreach(DataRow drFila in dtbFacturas.Rows)
        {
            sContenidoFactura += drFila[0].ToString();
            //Se van agregando los identificadores
            iIDs += drFila[1].ToString() + ",";
        }

        //Ahora se obtienen los complementos con error
        sQuery = @"select html,idLogCargaWS from tLogCargaWS where iEnvio=0
                            and tipo = 'COMPLEMENTO DE PAGO' and estatus='No Cargada' and (iTipo=1 or iTipo is null);";
        //Se llena la tabla
        dtbCP = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        //Se recorre la tabla y se va generando el correo
        foreach (DataRow drFila in dtbCP.Rows)
        {
            sContenidoCP += drFila[0].ToString();
            //Se van agregando los identificadores
            iIDs += drFila[1].ToString() + ",";
        }

        //para complemento de propios 
        //Ahora se obtienen los complementos con error
        sQuery = @"select html,idLogCargaWS,SUBSTRING(html,CHARINDEX('RFC:',html)+5,12) AS NUMERO from tLogCargaWS where iEnvio=0
                            and tipo = 'COMPLEMENTO DE PAGO' and estatus='No Cargada' and (iTipo=2 or iTipo is null) ORDER BY NUMERO;";
        dtbCPpropios = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        //Se recorre la tabla y se va generando el correo
        foreach (DataRow drFila in dtbCPpropios.Rows)
        {
            sContenidoCPpropio += drFila[0].ToString();
            //Se van agregando los identificadores
            iIDs += drFila[1].ToString() + ",";
        }

        //Se quita la ultima coma
        if (iIDs != "")
        {
            iIDs = iIDs.Substring(0, iIDs.Length - 1);
        }
        string alertEncabezado = "style='color: #31708f; background-color: #d9edf7; border-color: #bce8f1;'";
        //Se valida si habia facturas
        if (dtbCP.Rows.Count > 0)
        {
            dtbCPFinal = "Complemento de Pago con error:\n <table><tr><th " + alertEncabezado + ">Datos Complemento de Pago</th>" +
                                       "<th " + alertEncabezado + ">Cliente</th>" +
                                       "<th " + alertEncabezado + ">Proveedor</th>" +
                                       "<th " + alertEncabezado + ">Estatus</th>" +
                                       "</tr>" + sContenidoCP + "</table>";
        }
        if (dtbCPpropios.Rows.Count > 0)
        {
            dtbCPFinalpropio = "Complemento de Pago Propios con error:\n <table><tr>"+
                                       "<th " + alertEncabezado + ">Datos Complemento de Pago</th>" +
                                       "<th " + alertEncabezado + ">Comitente</th>" +
                                       "<th " + alertEncabezado + ">Proveedor</th>" +
                                       "<th " + alertEncabezado + ">Estatus</th>" +
                                       "</tr>" + sContenidoCPpropio + "</table>";
        }
        if (dtbFacturas.Rows.Count > 0)
        {
            dtbFacturaFinal = "Facturas con error:\n <table><tr><th " + alertEncabezado + ">Datos Factura</th>" +
                                       "<th " + alertEncabezado + ">Cliente</th>" +
                                       "<th " + alertEncabezado + ">Proveedor</th>" +
                                       "<th " + alertEncabezado + ">Estatus</th>" +
                                       "</tr>" + sContenidoFactura + "</table>";
        }

        //Se crea la estructura final al enviar
        string sEstructuraFinal = "" + dtbFacturaFinal +
            "\n\n" + dtbCPFinal;

        try
        {
            if (dtbCP.Rows.Count > 0 || dtbFacturas.Rows.Count > 0)
            {
                objEmail.sAsunto = "Error en el envío por correo de, Complementos de Pago - Facturas";
                objEmail.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.Normal);

                //agrega destino
                objEmail._AddTo(sListaDistribucion);
                //agraga mensaje
                objEmail._AddBody(sEstructuraFinal);
                //envia correo
                objEmail.sendMail();
            }
            if (dtbCPpropios.Rows.Count > 0)
            {

                sEstructuraFinal = "" + dtbCPFinalpropio;
                objEmail.sAsunto = "Error en el envío por correo de, Complementos de Pago - Facturas";
                objEmail.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.Normal);

                //agrega destino
                objEmail._AddTo(sListaDistribucionpropios);
                //agraga mensaje
                objEmail._AddBody(sEstructuraFinal);
                //envia correo
                objEmail.sendMail();
            }

            //Se cambia el estatus una vez que paso todo bien
            sQuery = "update tLogCargaWS set iEnvio=1 where idLogCargaWS in("+iIDs+")";
            objConexion.ejecutarComando(sQuery);
        }
        catch
        {
            //Si ocurre error en el envio no se cambia el estatus
        }
    }

}