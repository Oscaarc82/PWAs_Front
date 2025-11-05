using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml.Linq;

/// <summary>
/// Descripción breve de WSFactura
/// </summary>
public class WSFactura
{

    public string sNoFactura { get; set; }
    public string sUUID { get; set; }
    public string sFecha { get; set; }
    public string sMonto { get; set; }
    public string sPais { get; set; }
    public string sTipoPago { get; set; }
    public string sRFCProveedor { get; set; }
    public string sMoneda { get; set; }
    public string sRFCCliente { get; set; }
    public string sTipoFactura { get; set; }
    public string sSolicitudTrans { get; set; }
    public string sPDF { get; set; }
    public string sXML { get; set; }
    public string arrServicios { get; set; }
    public List<string> lsErrores { get; set; }
    private int iIdSubReferencia { get; set; }
    private int iIdSolicitudTrans { get; set; }
    private string sNumFact { get; set; }

    public WSFactura()
    {
        lsErrores = new List<string>();
        sNoFactura = "";
        sUUID = "";
        sFecha = "";
        sMonto = "";
        sPais = "";
        sTipoPago = "";
        sRFCProveedor = "";
        sMoneda = "";
        sRFCCliente = "";
        sTipoFactura = "";
        sSolicitudTrans = "";
        sPDF = "";
        sXML = "";
        arrServicios = "";
        iIdSubReferencia = 0;
        iIdSolicitudTrans = 0;
        sNumFact = "";
    }

    #region fn_DescomponerArreglo
    /// <sumary>
    /// Método para obtener facturas
    /// </sumary>
    /// <param name="sUsuario">Usuario para consumir WS</param>
    /// <param name="sContrasenia">Contraseña para consumir WS</param>
    /// <param name="sPDF">PDF de la factura</param>
    /// <param name="sXML">XML de la factura</param>
    /// <returns>Retorna respuesta dependiendo si se ejecutó con éxito el procedimiento</returns>
    public void fn_DescomponerArreglo(Respuesta.RespuestaFactura objRespuesta, string sIdReferencia, string sReferenciaAdministrativa, string sReferenciaOperativa, List<WSFactura> lstWSFactura)
    {
        //Se inician los contadores
        objRespuesta.iTotalCorrectas = 0;
        objRespuesta.iTotalIncorrectas = 0;
        //Se obtiene total de referencias
        objRespuesta.iTotalRecibidas = lstWSFactura.Count;
        // variable para el id de la referencia
        int iIdSubReferencia = 0;

        //Se instancian las clases
        //ServicioFtp objServicioFTP = new ServicioFtp("transferenciaArchivo");
        //Se obtiene la configuracion del FTP
        //objServicioFTP.fn_ObtenerServidorFtp(objServicioFTP);

        FacturaXML objFacturaXML = new FacturaXML();
        //Referencia objReferencia = new Referencia();
        //Se recorre el arreglo para validar campos
        foreach (WSFactura oFactura in lstWSFactura)
        {
            //Se remplaza el noFactura para suprimir todos los simbolos
            oFactura.sNoFactura = Regex.Replace(oFactura.sNoFactura, @"[^0-9A-Za-z.]", "", RegexOptions.None);
            oFactura.sNumFact = oFactura.sNoFactura;
            // checa que el nombre de factura no este ya registrado en BD
            //instancia al objeto
            Factura objFactura = new Factura();
            //asigna datos
            objFactura.sNomArchivoPdf = oFactura.sNoFactura;
            //Método para consultar el nombre del la factura
            objFactura.fn_ValidarArchivoPdf(objFactura);
            //se asigna el nombre correcto
            oFactura.sNoFactura = objFactura.sNomArchivoPdf;

            //Se obtiene el id de la subreferencia
            iIdSubReferencia = fn_ObtenerIdSubReferencia(sIdReferencia, sReferenciaAdministrativa, sReferenciaOperativa);
            //Se checa la referencia
            if (iIdSubReferencia != 0)
            {
                oFactura.iIdSubReferencia = iIdSubReferencia;
                //Se validan datos 
                if (fn_ValidarDatosFactura(oFactura))
                {
                    string sResCli = fn_ValidaCliente(oFactura);
                    //se verifica que el cliente y proveedor sean correctos
                    if (sResCli == "1")
                    {
                        string sResProv = fn_ValidaProveedor(oFactura);
                        //Se valida el proveedor
                        if (sResProv == "1")
                        {
                            //Método para crear log de carga
                            //objFacturaXML.fn_CrearLogCarga(objFacturaXML,2,"WebService"); ///Revisar mandar el usuario correspondiente segun el metodo de envio
                            //Se verifica si es factura extrangera
                            if (oFactura.sTipoFactura == "1")
                            {
                                //Se guardan los archivos
                                fn_GuardarArchivoPDF(oFactura, oFactura.sPDF, oFactura.sNoFactura, sReferenciaAdministrativa);
                                fn_GuardarArchivoXML(oFactura, oFactura.sXML, oFactura.sNoFactura, sIdReferencia, sReferenciaAdministrativa, sReferenciaOperativa);

                                //Se envian los archivos a otro servidor
                                //objServicioFTP.fn_MoverArchivoAFtp(objServicioFTP, objArchivoXml, HttpContext.Current.Server.MapPath("../Documentos/Factura/" + oFactura.sNoFactura));
                                //Se verifican los errores de mover el archivo
                                //if (objServicioFTP.bError)
                                //objWSFactura.lsErrores.Add(objServicioFTP.sMensaje);

                                //Se guarda la facura 
                                fn_ObtenerDatosFactura(oFactura, oFactura.sNoFactura + ".pdf", oFactura.sNoFactura + ".xml", oFactura.iIdSubReferencia);
                                //Guardar datos de la factura
                                if (oFactura.lsErrores.Count == 0)
                                {
                                    //Se aumenta contador correctas
                                    objRespuesta.iTotalCorrectas++;
                                }
                                else
                                {
                                    //incrementa incorrectas
                                    objRespuesta.iTotalIncorrectas++;
                                }
                            }
                            else if (oFactura.sTipoFactura == "2")
                            {
                                //Se guardan las facturas
                                fn_GuardarDatos(oFactura, objFacturaXML);
                                if (oFactura.lsErrores.Count == 0)
                                {
                                    //Se aumenta contador correctas
                                    objRespuesta.iTotalCorrectas++;
                                }
                                else
                                {
                                    //incrementa incorrectas
                                    objRespuesta.iTotalIncorrectas++;
                                }
                            }
                            else if (oFactura.sTipoFactura == "3")
                            {
                                //proceso para la solicitud de transferencia
                                //Se obtiene el id de la solicitud de transferencia
                                fn_ObtenerIdSolicitudTransferencia(oFactura);
                                // se verifica que exista la solicitud
                                if (oFactura.iIdSolicitudTrans != 0)
                                {
                                    /**
                                     * Aqui va el proceso para guardar la factura (puede ser como el 1 o el 2)
                                     * **/
                                    //Se guardan los archivos
                                    fn_GuardarArchivoPDF(oFactura, oFactura.sPDF, oFactura.sNoFactura, sReferenciaAdministrativa);
                                    fn_GuardarArchivoXML(oFactura, oFactura.sXML, oFactura.sNoFactura, sIdReferencia, sReferenciaAdministrativa, sReferenciaOperativa);

                                    //Se envian los archivos a otro servidor
                                    //objServicioFTP.fn_MoverArchivoAFtp(objServicioFTP, objArchivoXml, HttpContext.Current.Server.MapPath("../Documentos/Factura/" + oFactura.sNoFactura));
                                    //Se verifican los errores de mover el archivo
                                    //if (objServicioFTP.bError)
                                    //objWSFactura.lsErrores.Add(objServicioFTP.sMensaje);

                                    //Se guarda la facura 
                                    fn_ObtenerDatosFactura(oFactura, oFactura.sNoFactura + ".pdf", oFactura.sNoFactura + ".xml", oFactura.iIdSubReferencia);

                                    //Si todo salio bien al Guardar datos de la factura
                                    if (oFactura.lsErrores.Count == 0)
                                    {
                                        // se guarda la relacion con la solicitud de transferencia 
                                        fn_GuardarSolicitudFactura(oFactura);
                                        if (oFactura.lsErrores.Count == 0)
                                        {
                                            //Se aumenta contador correctas
                                            objRespuesta.iTotalCorrectas++;
                                        }
                                        else
                                        {
                                            //incrementa incorrectas
                                            objRespuesta.iTotalIncorrectas++;
                                        }
                                    }
                                    else
                                    {
                                        //incrementa incorrectas
                                        objRespuesta.iTotalIncorrectas++;
                                    }
                                }
                                else
                                {
                                    //incrementa incorrectas
                                    objRespuesta.iTotalIncorrectas++;
                                    oFactura.lsErrores.Add("La solicitud de transferencia no existe en sistema");
                                    //guardamos en el log error por no poder leer el archivo
                                    objFacturaXML.fn_CargarTablaLog(objFacturaXML);
                                    fn_GuardarFacturaLog(oFactura, String.Join("|", oFactura.lsErrores.ToArray()), sReferenciaAdministrativa, sReferenciaOperativa, sIdReferencia, objFacturaXML);
                                }
                            }
                        }
                        else
                        {
                            //incrementa incorrectas
                            objRespuesta.iTotalIncorrectas++;
                            oFactura.lsErrores.Add(sResProv);
                            //guardamos en el log error por no poder leer el archivo
                            objFacturaXML.fn_CargarTablaLog(objFacturaXML);
                            fn_GuardarFacturaLog(oFactura, String.Join("|", oFactura.lsErrores.ToArray()), sReferenciaAdministrativa, sReferenciaOperativa, sIdReferencia, objFacturaXML);
                        }
                    }
                    else
                    {
                        //incrementa incorrectas
                        objRespuesta.iTotalIncorrectas++;
                        oFactura.lsErrores.Add(sResCli);
                        //guardamos en el log error por no poder leer el archivo
                        objFacturaXML.fn_CargarTablaLog(objFacturaXML);
                        fn_GuardarFacturaLog(oFactura, String.Join("|", oFactura.lsErrores.ToArray()), sReferenciaAdministrativa, sReferenciaOperativa, sIdReferencia, objFacturaXML);
                    }

                }
                else
                {
                    //incrementa incorrectas
                    objRespuesta.iTotalIncorrectas++;
                    //guardamos en el log error por no poder leer el archivo
                    objFacturaXML.fn_CargarTablaLog(objFacturaXML);
                    fn_GuardarFacturaLog(oFactura, String.Join("|", oFactura.lsErrores.ToArray()), sReferenciaAdministrativa, sReferenciaOperativa, sIdReferencia, objFacturaXML);
                }


            }
            else
            {
                //incrementa incorrectas
                objRespuesta.iTotalIncorrectas++;
                oFactura.lsErrores.Add("La referencia no existe en sistema");
                //guardamos en el log error por no poder leer el archivo
                objFacturaXML.fn_CargarTablaLog(objFacturaXML);
                fn_GuardarFacturaLog(oFactura, String.Join("|", oFactura.lsErrores.ToArray()), sReferenciaAdministrativa, sReferenciaOperativa, sIdReferencia, objFacturaXML);
            }
        }
    }
    #endregion

    #region fn_ValidaReferenciaExiste
    /// <sumary>
    /// Método para validar si la referencia existe
    /// </sumary>
    /// <returns>Retorna true o false dependiendo si el usuario y la contraseña son correctos</returns>
    private bool fn_ValidaReferenciaExiste(string sIdReferencia, string sReferenciaAdministrativa, string sReferenciaOperativa)
    {
        // se reemplazan los corchetes
        sReferenciaOperativa = sReferenciaOperativa.Replace("[", "/");
        string sQuery = "";
        // se checa si tiene ref Logistica
        sQuery = sIdReferencia != "" ? "SELECT COUNT(*) FROM tSubReferencia tsubr WHERE tsubr.idReferencia in (SELECT tr.idReferencia FROM tReferencia tr WHERE idRefLogistica=" + sIdReferencia + ") and tsubr.refAdministrativa='" + sReferenciaAdministrativa + "' and tsubr.refOperativa='" + sReferenciaOperativa + "'" :
                                             "SELECT COUNT(*) FROM tSubReferencia tsubr WHERE tsubr.refAdministrativa='" + sReferenciaAdministrativa + "' and tsubr.refOperativa='" + sReferenciaOperativa + "'";
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[1] != "0")
            return true;
        else
            return false;
    }
    #endregion

    #region fn_ValidarDatosFactura
    /// <sumary>
    /// Método para validar datos de la factura
    /// </sumary>
    /// <returns>Retorna falso o verdadero</returns>
    private bool fn_ValidarDatosFactura(WSFactura oFactura)
    {
        //Expresión regular para validar números
        Regex regexNumeros = new Regex("[^0-9]");
        //Expresión regular para validar números
        Regex regexNumerosFloat = new Regex(@"/^\d*\.?\d*$/");
        //Expresión regular para validar letras
        Regex regexLetras = new Regex(@"/^[0-9a-zA-Z-_/]+$/");
        //Se crea variable para almacenar resultado
        bool bResultado = true;
        //Se valida número de la factura
        if (oFactura.sNoFactura == "")
        {
            oFactura.lsErrores.Add("Factura : " + oFactura.sNoFactura + "- El número de la factura no puede estar vacío. |");
            bResultado = false;
        }

        //Se valida la fecha de la factura
        if (oFactura.sFecha != "" && !fn_isDate(oFactura.sFecha))
        {
            oFactura.lsErrores.Add("Factura : " + oFactura.sNoFactura + " La fecha no tiene el formato correcto. |");
            bResultado = false;
        }

        //Se valida el monto de la factura       
        if (oFactura.sMonto == "")
        {
            oFactura.lsErrores.Add("Factura : " + oFactura.sNoFactura + " El monto no puede estar vacío. |");
            bResultado = false;
        }

        //Se valida el formato del monto de la factura  
        if (oFactura.sMonto != "" && regexNumerosFloat.IsMatch(oFactura.sMonto))
        {
            oFactura.lsErrores.Add("Factura : " + oFactura.sNoFactura + " El monto no tiene el formato correcto. |");
            bResultado = false;
        }

        //Se valida el país de la factura
        if (oFactura.sPais != "" && regexLetras.IsMatch(oFactura.sPais))
        {
            oFactura.lsErrores.Add("Factura : " + oFactura.sNoFactura + " El país no tiene el formato correcto. |");
            bResultado = false;
        }

        //Se valida el tipo de pago
        if (oFactura.sTipoPago != "" && regexNumeros.IsMatch(oFactura.sTipoPago))
        {
            oFactura.lsErrores.Add("Factura : " + oFactura.sNoFactura + " El tipo de pago no tiene el formato correcto. |");
            bResultado = false;
        }

        //Se valida que exista el tipo de pago
        if (oFactura.sTipoPago != "" && !fn_ValidaTipoPago(oFactura.sTipoPago))
        {
            oFactura.lsErrores.Add("Factura : " + oFactura.sNoFactura + " El tipo de pago no existe en el catálogo actual. |");
            bResultado = false;
        }

        //Se valida el proveedor
        if (oFactura.sRFCProveedor != "" && regexLetras.IsMatch(oFactura.sRFCProveedor))
        {
            oFactura.lsErrores.Add("Factura : " + oFactura.sNoFactura + " El RFC del proveedor no tiene el formato correcto. |");
            bResultado = false;
        }

        //Se valida que exista el proveedor
        if (oFactura.sRFCProveedor != "" && !fn_ValidaRFCProveedor(oFactura.sRFCProveedor))
        {
            oFactura.lsErrores.Add("Factura : " + oFactura.sNoFactura + " El proveedor no existe en el catálogo actual. |");
            bResultado = false;
        }

        //Se valida que no este vacío el proveedor
        if (oFactura.sRFCProveedor == "")
        {
            oFactura.lsErrores.Add("Factura : " + oFactura.sNoFactura + " El RFC proveedor no debe estar vacío. |");
            bResultado = false;
        }

        //Se valida la moneda de la factura
        if (oFactura.sMoneda != "" && regexLetras.IsMatch(oFactura.sMoneda))
        {
            oFactura.lsErrores.Add("Factura : " + oFactura.sNoFactura + " La moneda no tiene el formato correcto. |");
            bResultado = false;
        }

        //Se valida el cliente
        if (oFactura.sRFCCliente != "" && regexLetras.IsMatch(oFactura.sRFCCliente))
        {
            oFactura.lsErrores.Add("Factura : " + oFactura.sNoFactura + " El RFC del cliente no tiene el formato correcto. |");
            bResultado = false;
        }

        //Se valida que exista el cliente
        if (oFactura.sRFCCliente != "" && !fn_ValidaRFCCliente(oFactura.sRFCCliente))
        {
            oFactura.lsErrores.Add("Factura : " + oFactura.sNoFactura + " El cliente no existe en el catálogo actual. |");
            bResultado = false;
        }

        //Se valida que el cliente no este vacío
        if (oFactura.sRFCCliente == "")
        {
            oFactura.lsErrores.Add("Factura : " + oFactura.sNoFactura + " El RFC del cliente no debe estar vacío. |");
            bResultado = false;
        }

        //Se valida el tipo de factura
        if (oFactura.sTipoFactura != "" && regexNumeros.IsMatch(oFactura.sTipoFactura))
        {
            oFactura.lsErrores.Add("Factura : " + oFactura.sNoFactura + " El tipo de factura no tiene el formato correcto. |");
            bResultado = false;
        }

        //Se valida que exista el tipo de factura
        if (oFactura.sTipoFactura != "" && !fn_ValidaTipoFactura(oFactura.sTipoFactura))
        {
            oFactura.lsErrores.Add("Factura : " + oFactura.sNoFactura + " El tipo de factura no existe en el catálogo actual. |");
            bResultado = false;
        }

        //Se valida que no este vacío el tipo de factura
        if (oFactura.sTipoFactura != "" && !fn_ValidaTipoFactura(oFactura.sTipoFactura))
        {
            oFactura.lsErrores.Add("Factura : " + oFactura.sNoFactura + " El tipo de factura no debe estar vacío. |");
            bResultado = false;
        }

        //Se valida el PDF de la factura
        if (oFactura.sPDF == "")
        {
            oFactura.lsErrores.Add("Factura : " + oFactura.sNoFactura + " El PDF no puede estar vacío. |");
            bResultado = false;
        }

        //Se valida el PDF de la factura
        if (oFactura.sXML == "" && oFactura.sTipoFactura == "1")
        {
            oFactura.lsErrores.Add("Factura : " + oFactura.sNoFactura + " El XML no puede estar vacío. |");
            bResultado = false;
        }

        //Se valida el arreglo de servicios
        if (oFactura.arrServicios.Length == 0)
        {
            oFactura.lsErrores.Add("Factura : " + oFactura.sNoFactura + " La factura debe contener servicios. |");
            bResultado = false;
        }

        //Se verifica si la solcitud de transferencia esta vacia
        if (oFactura.sSolicitudTrans != "")
        {
            //Se valida la solcitud de transferencia exista
            if (!fn_ValidaSolicitudTrans(oFactura.sSolicitudTrans, oFactura.iIdSubReferencia) && (oFactura.sTipoFactura.Equals("3")))
            {
                oFactura.lsErrores.Add("Factura : " + oFactura.sNumFact + " El número de solicitud de transferencia no es valido.");
                bResultado = false;
            }
        }

        //Se retorna el resultado
        return bResultado;
    }
    #endregion

    #region fn_isDate
    ///<sumary>
    ///Método para validar si es fecha string
    ///</sumary>
    ///<param name="fecha"></param>
    private static bool fn_isDate(string sFecha)
    {
        try
        {
            DateTime.Parse(sFecha);
            return true;
        }
        catch
        {
            return false;
        }
    }
    #endregion

    #region fn_ValidaTipoPago
    ///<sumary>
    ///Método para validar si existe el tipo de pago
    ///</sumary>
    ///<param name="tipoPago"></param>
    private static bool fn_ValidaTipoPago(string sTipoPago)
    {
        //Se crea el query
        string sQuery = "SELECT  COUNT(*) FROM cTipoPago ctp WHERE ctp.cveTipoPago like '%" + sTipoPago + "%'";
        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[1] == "0")
            return false;
        else
            return true;
    }
    #endregion

    #region fn_ValidaRFCProveedor
    ///<sumary>
    ///Método para validar si existe el proveedor
    ///</sumary>
    ///<param name="RFCPRoveedor"></param>
    private static bool fn_ValidaRFCProveedor(string sRFCProveedor)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM tProveedor tp WHERE tp.rfc='" + sRFCProveedor + "'";
        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[1] == "0")
            return false;
        else
            return true;
    }
    #endregion

    #region fn_ValidaRFCCliente
    ///<sumary>
    ///Método para validar si existe el cliente
    ///</sumary>
    ///<param name="RFCCliente"></param>
    private static bool fn_ValidaRFCCliente(string sRFCCliente)
    {

        //se valida si el rfc del cliente es general o específico 
        if (sRFCCliente == "XEXX010101000" || sRFCCliente == "EXTR920901TS4" || sRFCCliente == "XAXX010101000")
        { //rfc general 
            return true;
        }
        else
        { //rfc específico

            //Se crea el query
            string sQuery = "SELECT COUNT(*) FROM tCliente tc WHERE (tc.idEstatus = 1) and (tc.rfcHomologado='" + sRFCCliente.Trim() + "' OR tc.rfc='" + sRFCCliente.Trim() + "')";

            //Se instancia la clase conexión
            Conexion obj_conexion = new Conexion();
            //Se ejecuta el método
            string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
            if (sRes[1] == "0")
                return false;
            else
                return true;

        }
    }
    #endregion

    #region fn_ValidaTipoFactura
    ///<sumary>
    ///Método para validar si existe el tipo de factura
    ///</sumary>
    ///<param name="tipoPago"></param>
    private static bool fn_ValidaTipoFactura(string sTipoFactura)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM cTipoFactura ctf WHERE ctf.idTipoFactura='" + sTipoFactura + "'";
        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[1] == "0")
            return false;
        else
            return true;
    }
    #endregion

    #region fn_ObtenerIdSubReferencia
    /// <sumary>
    /// Método obtener id subreferencia
    /// </sumary>
    /// <returns>Retorna id subreferencia</returns>
    private int fn_ObtenerIdSubReferencia(string sIdReferencia, string sRefAdministrativa, string sRefOperativa)
    {
        int iIdSubReferenia = 0;
        try
        {
            // se reemplazan los corchetes
            sRefOperativa = sRefOperativa.Replace("[", "/");
            Conexion objConexion = new Conexion();
            string sQuery = "";
            // se verifica la ref Logisitica y se crea la consulta
            //sQuery = sIdReferencia != "" ? "SELECT tsubr.idSubReferencia FROM tSubReferencia tsubr WHERE tsubr.idReferencia in (SELECT tr.idReferencia FROM tReferencia tr WHERE idRefLogistica=" + sIdReferencia + ") and tsubr.refAdministrativa='" + sRefAdministrativa + "' and tsubr.refOperativa='" + sRefOperativa + "'" :
            //                                      "SELECT tsubr.idSubReferencia FROM tSubReferencia tsubr WHERE tsubr.refAdministrativa='" + sRefAdministrativa + "' and tsubr.refOperativa='" + sRefOperativa + "'";
            // Query checando ref administrativa y operativa
            sQuery = "SELECT top 1 tsubr.idSubReferencia FROM tSubReferencia tsubr WHERE tsubr.refAdministrativa='" + sRefAdministrativa + "' and tsubr.refOperativa='" + sRefOperativa + "'";
            string[] sRespuesta = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // consulta exitosa
            if (sRespuesta[0] == "1")
            {
                // checa si trae datos
                if (sRespuesta[1] != "")
                {
                    // se pone id de la subreferencia
                    iIdSubReferenia = int.Parse(sRespuesta[1]);
                }
                else
                {
                    // query solo por la referencia administrativa
                    sQuery = "SELECT top 1 tsubr.idSubReferencia FROM tSubReferencia tsubr WHERE tsubr.refAdministrativa='" + sRefAdministrativa + "'";
                    sRespuesta = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                    // checa si trae datos
                    if (sRespuesta[1] != "")
                    {
                        // se pone id de la subreferencia
                        iIdSubReferenia = int.Parse(sRespuesta[1]);
                    }
                }

            }

        }
        catch (Exception ex)
        {
            iIdSubReferenia = 0;
        }
        return iIdSubReferenia;
    }
    #endregion

    #region fn_ValidaCliente
    ///<sumary>
    ///Método para validar si existe el cliente
    ///</sumary>
    ///<param name="RFCCliente"></param>
    private string fn_ValidaCliente(WSFactura objWSFactura)
    {
        //se valida si el rfc del cliente es general o específico 
        if (sRFCCliente == "XEXX010101000" || sRFCCliente == "EXTR920901TS4" || sRFCCliente == "XAXX010101000")
        { //rfc general 

            return "1";
        }
        else
        { //rfc específico

            //Se crea el query
            string sQuery = "SELECT COUNT(*) FROM tCliente tc WHERE (tc.idEstatus = 1) and (tc.rfcHomologado='" + objWSFactura.sRFCCliente + "' OR tc.rfc='" + objWSFactura.sRFCCliente + "')";
            //Se instancia la clase conexión
            Conexion obj_conexion = new Conexion();
            //Se ejecuta el método
            string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
            if (sRes[1] == "0")
            {
                //Se incrementea contador 
                return "El cliente no existe en sistema";
            }
            else
            {
                //sQuery = "SELECT CASE WHEN (SELECT tsubr.idClienteOperativo FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia=" + objWSFactura.iIdSubReferencia + ") = (SELECT tc.idCliente FROM tCliente tc WHERE tc.rfcHomologado='" + objWSFactura.sRFCCliente + "' OR tc.rfc='"+objWSFactura.sRFCCliente+"') THEN 1 ELSE 0 END";
                //sQuery = "SELECT CASE WHEN " +
                //        "(SELECT tsubr.idClienteOperativo " +
                //        "FROM tSubReferencia tsubr " +
                //        "WHERE tsubr.idSubReferencia = " + objWSFactura.iIdSubReferencia + ") = (SELECT tc.idCliente FROM tCliente tc " +
                //        "WHERE tc.rfcHomologado = '" + objWSFactura.sRFCCliente + "' OR tc.rfc = '" + objWSFactura.sRFCCliente + "')OR " +
                //        "(SELECT tsubr.idClienteOperativo FROM tSubReferencia tsubr " +
                //        "WHERE tsubr.idSubReferencia = " + objWSFactura.iIdSubReferencia + ") = (SELECT tcc.idCliente FROM tClienteComitente tcc " +
                //        "INNER JOIN tComitente tcom ON tcc.idComitente = tcom.idComitente " +
                //        "INNER JOIN tCliente tcli ON tcc.idCliente = tcli.idCliente " +
                //        "WHERE tcom.rfc = '" + objWSFactura.sRFCCliente + "' AND tcc.idCliente = (SELECT tsubr.idClienteContable " +
                //        "FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia = " + objWSFactura.iIdSubReferencia + ")) " +
                //        "  OR " +
                //        " (SELECT tsubr.idClienteContable " +
                //        " FROM tSubReferencia tsubr  " +
                //        " WHERE tsubr.idSubReferencia = " + objWSFactura.iIdSubReferencia + ") = (SELECT tc.idCliente FROM tCliente tc  " +
                //        " WHERE tc.rfcHomologado = '" + objWSFactura.sRFCCliente + "' OR tc.rfc = '" + objWSFactura.sRFCCliente + "')" +
                //       "THEN 1 ELSE 0 END";
                //Consulta Nueva en caso de error revisar
                sQuery = @"SELECT CASE WHEN 
	                        (SELECT tsubr.idClienteContable FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia = " + objWSFactura.iIdSubReferencia + @") = 
                            (SELECT tc.idCliente FROM tCliente tc WHERE tc.rfcHomologado = '" + objWSFactura.sRFCCliente + "' OR tc.rfc = '" + objWSFactura.sRFCCliente + @"')
                        OR
	                        (select isnull(tc.Costo,0) from tSubReferencia tsubr 
	                        inner join tCliente tc on tc.idCliente=tsubr.idClienteContable
	                        WHERE tsubr.idSubReferencia = " + objWSFactura.iIdSubReferencia + @")
	                        =
	                        (case when (select rfc from tCliente tc where tc.rfcHomologado = '" + objWSFactura.sRFCCliente + "' OR tc.rfc = '" + objWSFactura.sRFCCliente + @"') in
                            (select rfc from tComitente) then 1 else 0 end)
                        OR
	                        (SELECT tsubr.idClienteOperativo FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia = " + objWSFactura.iIdSubReferencia + @") = 
	                        (SELECT tc.idCliente FROM tCliente tc WHERE tc.rfcHomologado = '" + objWSFactura.sRFCCliente + "' OR tc.rfc = '" + objWSFactura.sRFCCliente + @"')
                        THEN 1 ELSE 0 END";
                //Se ejecuta el método
                sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
                if (sRes[1] == "0")
                {
                    //Se incrementea contador 
                    return "El cliente de la factura no coincide con el cliente de la referencia";
                }
                else
                {
                    return "1";
                }
            }

        }

    }
    #endregion

    #region fn_ValidaProveedor
    ///<sumary>
    ///Método para validar si existe el cliente
    ///</sumary>
    ///<param name="RFCProveedor"></param>
    private string fn_ValidaProveedor(WSFactura objWSFactura)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM tProveedor tp WHERE tp.rfc='" + objWSFactura.sRFCProveedor + "'";
        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[1] == "0")
        {
            //Se incrementea contador 
            return "El Proveedor de la factura no existe en el catálogo actual.";
        }
        else
        {
            return "1";
        }
    }
    #endregion

    #region fn_GuardarArchivoPDF
    /// <sumary>
    /// Método crear archivo en base a byte[]
    /// </sumary>
    /// <returns>Retorna archivo</returns>
    private bool fn_GuardarArchivoPDF(WSFactura objWSFactura, string sPDF, string sNombreArchivo, string sRefAdministrativa)
    {
        try
        {
            //Se verifica si existe la carpeta
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("~/Documentos/Factura/" + sNombreArchivo + "/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("~/Documentos/Factura/" + sNombreArchivo + "/"));
            //Se crea la ruta
            string sRuta = HttpContext.Current.Server.MapPath("~/Documentos/Factura/" + sNombreArchivo + "/" + sNombreArchivo + ".pdf");
            //Se verifica si existe el archivo
            if (File.Exists(sRuta))
                //Se elimina el archivo
                File.Delete(sRuta);
            //Se crea el archivo PDF vacío
            using (MemoryStream myMemoryStream = new MemoryStream())
            {
                Document myDocument = new Document();
                PdfWriter myPDFWriter = PdfWriter.GetInstance(myDocument, myMemoryStream);
                myDocument.Open();
                myDocument.Add(new Paragraph("Hello World!"));
                myDocument.Close();
                byte[] content = myMemoryStream.ToArray();
                // Write out PDF from memory stream. 
                using (FileStream fs = File.Create(sRuta))
                {
                    fs.Write(content, 0, (int)content.Length);
                }
            }
            //Se crea variable para almacenar arreglo byte
            byte[] arrbPDF = Convert.FromBase64String(sPDF);
            //Se guarda el archivo
            System.IO.File.WriteAllBytes(sRuta, arrbPDF);
            //Se retorna correcto
            return true;
        }
        catch (Exception e)
        {
            objWSFactura.lsErrores.Add("Error al guardar el archivo PDF: " + sNombreArchivo + ". " + e.Message);
            //Se retorna error
            return false;
        }
    }
    #endregion

    #region fn_GuardarArchivoXML
    /// <sumary>
    /// Método crear archivo en base a byte[]
    /// </sumary>
    /// <returns>Retorna archivo</returns>
    private bool fn_GuardarArchivoXML(WSFactura objWSFactura, string sXML, string sNombreArchivo, string sIdReferencia, string sRefAdministrativa, string sRefOperativa)
    {
        try
        {
            //Se verifica si existe la carpeta
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("~/Documentos/Factura/" + sNombreArchivo + "/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("~/Documentos/Factura/" + sNombreArchivo + "/"));
            //Se crea la ruta
            string sRuta = HttpContext.Current.Server.MapPath("~/Documentos/Factura/" + sNombreArchivo + "/" + sNombreArchivo + ".xml");
            //Se verifica si existe el archivo
            if (File.Exists(sRuta))
                //Se elimina el archivo
                File.Delete(sRuta);
            //Se crea el archivo XML vacío
            XDocument doc = new XDocument(new XDeclaration("1.0", "utf-16", "yes"), new XElement("RootNode", new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"), new XAttribute(XNamespace.Xmlns + "xsd", "http://www.w3.org/2001/XMLSchema"), new XAttribute("Name", "X_SoftwareUpdate"), new XAttribute("LocaleId", "1033")));
            doc.Save(sRuta);
            //Se crea variable para almacenar arreglo byte
            byte[] arrbXML = Convert.FromBase64String(sXML);
            //Se guarda el archivo
            System.IO.File.WriteAllBytes(sRuta, arrbXML);
            //Se retorna true
            return true;
        }
        catch (Exception e)
        {
            objWSFactura.lsErrores.Add("Error al guardar el archivo XML: " + sNombreArchivo + ". " + e.Message);
            //Se retorna error
            return false;
        }
    }
    #endregion

    #region fn_ObtenerFactura
    /// <sumary>
    /// Método para obtener facturas
    /// </sumary>
    /// <param name="objWSFactura">Objeto de la factura</param>
    /// <returns>Retorna respuesta dependiendo si se ejecutó con éxito el procedimiento</returns>
    private FacturaXML fn_ObtenerDatosFactura(WSFactura objWSFactura, string sNombrePdf, string sNombreXml, int iIdSubReferencia)
    {
        //obtiene nombre de carpeta
        string carpeta = System.IO.Path.GetFileNameWithoutExtension(sNombrePdf);
        //obtiene la ruta del proyecto (REVISAR RUTA )
        //string rutaProyecto = HttpContext.Current.Server.MapPath("~//Vista//Documentos//Factura//");
        //Ruta que corresponde con los metodos de fn_GuardarArchivo PDF, XML
        string rutaProyecto = HttpContext.Current.Server.MapPath("~//Documentos//Factura//");
        //se crea la ruta del archivo
        string pathXml = Path.Combine(rutaProyecto, carpeta + "//", sNombreXml);
        //se crea la ruta del archivo
        string pathPdf = Path.Combine(rutaProyecto, carpeta + "//", sNombrePdf);

        //Objeto S3 Parasu envio 
        ServicioS3 servicioS3 = new ServicioS3();
        servicioS3.fn_BuscarRutasMover(servicioS3,"Factura");
        servicioS3.sRutaDestinoBucketS3 +=(carpeta+"/");
        
        //Instancia para manjar archivo pdf
        ArchivoFactura objArchivoFactura = new ArchivoFactura();

        objArchivoFactura.sRutaProyecto = rutaProyecto;
        objArchivoFactura.sCarpeta = "Facturas_SubReferencias//" + carpeta;
        objArchivoFactura.sRutaXml = pathXml;
        objArchivoFactura.sNomArchivoXml = sNombreXml;
        objArchivoFactura.sNomArchivoPdf = sNombrePdf;
        objArchivoFactura.sCarpeta_S3 = servicioS3.sRutaDestinoBucketS3;

        //tipo de carga ws
        int iType = 2;
        //objeto para obtener información del xml
        FacturaXML objFacturaXML = new FacturaXML();
        //Se valida el eststus de la referencia
        if (!objFacturaXML.fn_ValidarEstatusReferencia(iIdSubReferencia))
        {
            //Si retorna false no se asigna la referencia
            iIdSubReferencia = 0;
        }

        objFacturaXML.sEnvioFactura = "Web Service";
        //método para guardar la factura 
        objFacturaXML.fn_GuardarFactura(objFacturaXML, objArchivoFactura, iIdSubReferencia, 2, iType, "Web Service");
        //Método para obtener los mensajes a mostrar al usuario
        objFacturaXML.fn_ObtenerMensajes(objFacturaXML);
        //valida si existe algun error
        if (objFacturaXML.iResultado == 0)
        {
            //Se guarda el mensaje de error
            objWSFactura.lsErrores.Add(objFacturaXML.sMensaje);
        }

        // mover archivos al s3
        servicioS3.sRutaArchivoLocal = pathPdf;
        servicioS3.sNombreArchivo = objArchivoFactura.sNomArchivoPdf;
        servicioS3.fn_ServiciosS3(servicioS3, "Mover");
        servicioS3.sRutaArchivoLocal = pathXml;
        servicioS3.sNombreArchivo = objArchivoFactura.sNomArchivoXml;
        servicioS3.fn_ServiciosS3(servicioS3, "Mover");


        //se elimina la carpeta de facturas del servidor aplicativo
        if (System.IO.Directory.Exists(rutaProyecto + carpeta))
            System.IO.Directory.Delete(rutaProyecto + carpeta, true);
        //retorna el objeto
        return objFacturaXML;
    }
    #endregion

    #region fn_GuardarDatos
    /// <sumary>
    /// Método para obtener facturas
    /// </sumary>
    /// <param name="objWSFactura">Objeto de la factura</param>
    /// <returns>Retorna respuesta dependiendo si se ejecutó con éxito el procedimiento</returns>
    private bool fn_GuardarDatos(WSFactura objWSFactura, FacturaXML objFacturaXML)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarDatosFacturaWS", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            //Se validan los nulos
            if (objWSFactura.sFecha == "")
                objWSFactura.sFecha = "1900-01-01";
            if (objWSFactura.sMonto == "")
                objWSFactura.sMonto = "0";
            if (objWSFactura.sTipoPago == "")
                objWSFactura.sTipoPago = "0";
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@sNoFactura", SqlDbType.VarChar, objWSFactura.sNoFactura);
                objConexion.agregarParametroSP("@sUUID", SqlDbType.VarChar, objWSFactura.sUUID);
                objConexion.agregarParametroSP("@dFecha", SqlDbType.DateTime, objWSFactura.sFecha);
                objConexion.agregarParametroSP("@fMonto", SqlDbType.Float, objWSFactura.sMonto);
                objConexion.agregarParametroSP("@sPais", SqlDbType.VarChar, objWSFactura.sPais);
                objConexion.agregarParametroSP("@iTipoPago", SqlDbType.Int, objWSFactura.sTipoPago);
                objConexion.agregarParametroSP("@sRFCProveedor", SqlDbType.VarChar, objWSFactura.sRFCProveedor);
                objConexion.agregarParametroSP("@sMoneda", SqlDbType.VarChar, objWSFactura.sMoneda);
                objConexion.agregarParametroSP("@sRFCCliente", SqlDbType.VarChar, objWSFactura.sRFCCliente);
                objConexion.agregarParametroSP("@iTipoFactura", SqlDbType.Int, objWSFactura.sTipoFactura);
                objConexion.agregarParametroSP("@iIdLogCarga", SqlDbType.Int, objFacturaXML.iIdCarga.ToString());
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objWSFactura.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@sCadenaXML64", SqlDbType.VarChar, objWSFactura.sXML);
                objConexion.agregarParametroSP("@sCadenaPDF64", SqlDbType.VarChar, objWSFactura.sPDF);

                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@sResOut");
                if (sResOut[0] == "1")
                {
                    //Se obtiene el id de la factura
                    objFacturaXML.iIdFactura = int.Parse(sResOut[1]);
                    //Se retorna el resultado
                    return true;
                }
                else
                {
                    //Se incrementea contador 
                    //Se guarda el error
                    objWSFactura.lsErrores.Add("Error al guardar la factura: " + sNoFactura + ". " + sResOut[0]);
                    //Se retorna el resultado
                    return false;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objWSFactura.lsErrores.Add("Error al guardar la factura: " + sNoFactura + ". " + ex.Message);
                //Se retorna el resultado
                return false;
            }
        }
        else
        {
            //Se guarda el error
            objWSFactura.lsErrores.Add("Error al guardar la factura: " + sNoFactura + ". " + sRes);
            //Se retorna el resultado
            return false;
        }
    }
    #endregion

    #region fn_ValidaExistenciaSolicitudTransferencia
    ///<sumary>
    ///Método para validar si existe la solicitud de transferencia
    ///</sumary>
    ///<param name="tipoPago"></param>
    private static bool fn_ValidaSolicitudTrans(string sSolicitudTrans, int iIdSubReferencia)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM tSolicitudTransferencia tst WHERE tst.noSolicitudTransferencia ='" + sSolicitudTrans + "' AND idSubreferencia =" + iIdSubReferencia;
        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[1] == "0")
            return false;
        else
            return true;
    }
    #endregion

    #region fn_ObtenerIdSolicitudTransferencia
    /// <sumary>
    /// Método obtener id Solicitud Transferencia
    /// </sumary>
    /// <returns></returns>
    private void fn_ObtenerIdSolicitudTransferencia(WSFactura objFactura)
    {
        try
        {
            Conexion objConexion = new Conexion();
            string sQuery = "select idSolicitudTransferencia from tSolicitudTransferencia  where noSolicitudTransferencia = '" + objFactura.sSolicitudTrans + "'";
            string[] sRespuesta = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (sRespuesta[0] == "1" && sRespuesta[1] != "")
            {
                objFactura.iIdSolicitudTrans = int.Parse(sRespuesta[1]);
            }
        }
        catch (Exception ex)
        {
            objFactura.iIdSolicitudTrans = 0;
        }
    }
    #endregion
    #region fn_GuardarDatos
    /// <sumary>
    /// Método para Guardar relacion Solicitud Factura
    /// </sumary>
    /// <param name="objWSFactura">Objeto de la factura</param>
    /// <returns>Retorna respuesta dependiendo si se ejecutó con éxito el procedimiento</returns>
    private bool fn_GuardarSolicitudFactura(WSFactura objWSFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_AgregarSolicitudFacturaWS", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@sNoFactura", SqlDbType.VarChar, objWSFactura.sNumFact);
                objConexion.agregarParametroSP("@iIdSolicitud", SqlDbType.Int, objWSFactura.iIdSolicitudTrans.ToString());

                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@sResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el resultado
                    return true;
                }
                else
                {
                    //Se incrementea contador 
                    //Se guarda el error
                    objWSFactura.lsErrores.Add("Error al guardar la factura: " + sNoFactura + ". " + sResOut[0]);
                    //Se retorna el resultado
                    return false;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objWSFactura.lsErrores.Add("Error al guardar la factura: " + sNoFactura + ". " + ex.Message);
                //Se retorna el resultado
                return false;
            }
        }
        else
        {
            //Se guarda el error
            objWSFactura.lsErrores.Add("Error al guardar la factura: " + sNoFactura + ". " + sRes);
            //Se retorna el resultado
            return false;
        }
    }
    #endregion


    #region fn_GuardarFacturaLog
    /// <summary>
    /// Método para guardar en un log cuando la factura no se guarda correctamente
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <param name="sMensajeError"></param>
    public void fn_GuardarFacturaLog(WSFactura objFactura, string sMensajeError, string sRefAdministrativa, string sRefOperativa, string sIdReferencia, FacturaXML objFacturaXML)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();


        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarFacturaLog", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                objFacturaXML.sEnvioFactura = "Web Service";
                //Se pasan los parametros del SP
                objConexion.agregarParametroSPTabla("@tArchivosFactura", objFacturaXML.dt_ArchivosFactura);
                objConexion.agregarParametroSP("@sMensajeError", SqlDbType.VarChar, sMensajeError.ToString());
                objConexion.agregarParametroSP("@sEnvioFactura", SqlDbType.VarChar, objFacturaXML.sEnvioFactura.ToString());
                objConexion.agregarParametroSP("@idReferencia", SqlDbType.VarChar, sIdReferencia);
                objConexion.agregarParametroSP("@sReferenciaAdministrativa", SqlDbType.VarChar, sRefAdministrativa);
                objConexion.agregarParametroSP("@sReferenciaOperativa", SqlDbType.VarChar, sRefOperativa);
                objConexion.agregarParametroSP("@sNoFactura", SqlDbType.VarChar, objFactura.sNoFactura.ToString());
                objConexion.agregarParametroSP("@sUuid", SqlDbType.VarChar, objFactura.sUUID.ToString());
                objConexion.agregarParametroSP("@sFechaFactura", SqlDbType.VarChar, objFactura.sFecha.ToString());
                objConexion.agregarParametroSP("@sMonto", SqlDbType.VarChar, objFactura.sMonto.ToString());
                objConexion.agregarParametroSP("@sPais", SqlDbType.VarChar, objFactura.sPais.ToString());
                objConexion.agregarParametroSP("@sTipoPago", SqlDbType.VarChar, objFactura.sTipoPago.ToString());
                objConexion.agregarParametroSP("@sMetodoPago", SqlDbType.VarChar, "");
                objConexion.agregarParametroSP("@sRfcProveedor", SqlDbType.VarChar, objFactura.sRFCProveedor.ToString());
                objConexion.agregarParametroSP("@sMoneda", SqlDbType.VarChar, objFactura.sMoneda.ToString());
                objConexion.agregarParametroSP("@sRfcCliente", SqlDbType.VarChar, objFactura.sRFCCliente.ToString());
                objConexion.agregarParametroSP("@sTipoFactura", SqlDbType.VarChar, objFactura.sTipoFactura.ToString());
                objConexion.agregarParametroSP("@sSolicitudTrans", SqlDbType.VarChar, objFactura.sSolicitudTrans);
                objConexion.agregarParametroSP("@sCadenaPDF", SqlDbType.VarChar, objFactura.sPDF);
                objConexion.agregarParametroSP("@sCadenaXML", SqlDbType.VarChar, objFactura.sXML);
                objConexion.agregarParametroSP("@sServicios", SqlDbType.VarChar, objFactura.arrServicios.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objFacturaXML.iResultado = 1;
                    objFacturaXML.sMensaje = "Log factura guardada con éxito";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objFacturaXML.iResultado = 0;
                    objFacturaXML.sMensaje = "Error al guardar log factura: " + sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objFacturaXML.iResultado = 0;
                objFacturaXML.sMensaje = "Excepción al guardar log: " + ex.Message.ToString();
            }
        }
    }

    #endregion
}