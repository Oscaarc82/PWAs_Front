using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using System.Net;
using System.Globalization;

/// <summary>
/// Summary description for ComplementoPago
/// </summary>
public class ComplementoPago
{

    public ComplementoPago()
    {
        this.sNomArchivoPdf = "";
        this.sNomArchivoXml = "";
        this.iType = 0;
        this.iResultado = 0;
        this.sIdUsuario = "";
        this.sMensaje = "";
        this.sCarpeta = "";
        this.sCarpetaCont = "";
        this.fTasa = 0.0;
        //Nuevo
        this.sMensajeFacturas = "";
    }

    //Atributos
    public string sNomArchivoPdf { get; set; }
    public string sNomArchivoXml { get; set; }
    public int iIdSubReferencia { get; set; }
    public int iType { get; set; }
    public int iResultadoInsertComplementoPago { get; set; }
    public int iResultado { get; set; }
    public int iComitente { get; private set; }
    public int iResultadoArchivo { get; set; }
    public string sIdUsuario { get; set; }
    public string sMensaje { get; set; }
    public string sCarpetaCont { get; set; }
    public string sCarpeta { get; set; }
    public string sCadenaXml { get; set; }
    public string sFechaComplementoPago { get; set; }
    public object sFechaTimbrado { get; set; }
    public float fDescuento { get; set; }
    public string sMoneda { get; set; }
    public string sUuid { get; set; }
    public float fSubtotal { get; set; }
    public string sNomBancoOrdExt { get; set; }
    public int iNumOperacion { get; set; }
    public float fMonto { get; set; }
    public string sMetodoDePago { get; set; }
    public string sNoComplementoPago { get; set; }
    public Proveedor cProveedor { get; set; }
    public Cliente cCliente { get; set; }
    public Pago cPago { get; set; }
    public List<Concepto> lstConcepto { get; set; }
    public string sNoReferencia { get; set; }
    public string sIdComplementoPago { get; set; }
    public int iResultadoComplementoPago { get; set; }
    //Nuevo
    public int iResultadoFacturas { get; set; }
    public int iResultadoProveedor { get; set; }
    public string sMensajeProveedor { get; set; }
    public int iIdCarga { get; set; }
    public DataTable dt_ComplementoXml { get; set; }
    public DataTable dt_ConceptoXml { get; set; }
    public DataTable dt_ArchivosComplemento { get; set; }
    public DataTable dt_FacturaXml { get; set; }
    public string datosComplementoPago { get; set; }
    public string datosArchivo { get; set; }
    public object sMensajeComplementoPago { get; set; }
    public string sMensajeArchivo { get; set; }
    public float fIva { get; set; }
    public float fRetencion { get; set; }
    public int iResultadoCliente { get; set; }
    public string sMensajeCliente { get; set; }
    public string sMensajeClienteHtml { get; set; }
    public string sMensajeProveedorHtml { get; set; }
    public string sMensajeArchivoHtml { get; set; }
    public string sMensajeComplementoPagoHtml { get; set; }
    public Factura cFactura { get; set; }
    public object fTasa { get; set; }
    public string datosConcepto { get; set; }
    public string datosFactura { get; set; }
    //REALIZADO POR SAÚL
    public string sRutaXML { get; set; }
    public string sRuta { get; set; }
    public string sRutaPDF { get; set; }
    //REALIZADO POR JESUS
    public int iIdComplementoPago { get; set; }
    public string sUUID { get; set; }
    public string sNoComplemento { get; set; }
    public string sNomCliente { get; set; }
    public string sNomProveedor { get; set; }
    public string sFormaPago { get; set; }
    public string sFechaPago { get; set; }
    public string sMonto { get; set; }
    public string sFechaEntrada { get; set; }
    public string sFechaEmision { get; set; }
    public string sversion { get; set; }

    //Nuevo
    public string sMensajeFacturas { get; set; }
    public string sMensajeFacturasHtml { get; set; }
    //nuevo
    public string sTablaValidacion { get; set; }
    public int iResultadoDialog { get; set; }
    List<string> lstColumnasExcel = new List<string>();
    // POR ALS
    public int sEstatus { get; set; }
    public string sObservaciones { get; set; }
    public string sContenido { get; set; }
    public string sSerie { get; set; }
    public string sFechaCarga { get; set; }
    public string sNoFacturaRep { get; set; }
    public string sReferenciaOperativa { get; set; }
    public string sAduana { get; set; }
    public string sFechaInicio { get; set; }
    public string sFechaFin { get; set; }
    public List<DocumentoRelacionado> lstDocumento { get; set; }
    public string sRutaS3 { get; set; }






    public void fn_LeerXML(ArchivoXML objArchivoXML, ComplementoPago objComplementoPago)
    {
        // SE COMENTA ESTA LINEA PARA HACER PRUEBAS EN LA VERCION 2.0

        //objArchivoXML.fn_LeerXML<ComplementoPago>(2, objArchivoXML, objComplementoPago);
        //Conexion objConexion = new Conexion();

        objArchivoXML.fn_LeerVercion(objArchivoXML);
        if (objArchivoXML.iResultado == 1)
        {
            objArchivoXML.fn_LeerXML<ComplementoPago>(2, objArchivoXML, objComplementoPago);
            objComplementoPago.sversion = objArchivoXML.sVercion;
        }
        else
        {
            objComplementoPago.iResultado = 0;
            objComplementoPago.sMensaje = objArchivoXML.sMensaje;

        }
    }

    public void fn_ObtenerMensajes(ComplementoPago objComplementoPago)
    {
        //valida el mensaje del cliente
        if (objComplementoPago.iResultadoCliente == 1)
        {
            //mensaje de éxito
            objComplementoPago.sMensajeClienteHtml = "<div class=\"alerta alerta-exito\">" + objComplementoPago.sMensajeCliente + "</div>";
        }
        else
        {
            if (sMensajeCliente != null)
            {
                //mensaje de error
                objComplementoPago.sMensajeClienteHtml = "<div class=\"alerta alerta-warning\">" + objComplementoPago.sMensajeCliente + "</div>";
            }
        }
        //valida el mensaje de las facturas en el sistema
        if (objComplementoPago.iResultadoFacturas == 1)
        {
            //mensaje de éxito
            objComplementoPago.sMensajeFacturasHtml = "<div class=\"alerta alerta-exito\">" + objComplementoPago.sMensajeFacturas + "</div>";
        }
        else
        {
            if (sMensajeFacturas != null && sMensajeFacturas != "" )
            {
                //mensaje de error
                objComplementoPago.sMensajeFacturasHtml = "<div class=\"alerta alerta-warning\">" + objComplementoPago.sMensajeFacturas + "</div>";
            }
        }
        //valida el mensaje del proveedor
        if (objComplementoPago.iResultadoProveedor == 1)
            //if (objComplementoPago.iResultadoProveedor != 0)
            {
            //mensaje de éxito
            objComplementoPago.sMensajeProveedorHtml = "<div class=\"alerta alerta-exito\">" + objComplementoPago.sMensajeProveedor + "</div>";
        }
        else
        {
            if (sMensajeProveedor != null)
            {
                //mensaje de error
                objComplementoPago.sMensajeProveedorHtml = "<div class=\"alerta alerta-warning\">" + objComplementoPago.sMensajeProveedor + "</div>";
            }
        }
        //valida el mensaje del archivo
        if (objComplementoPago.iResultadoArchivo == 0)
        {
            //mensaje de error
            objComplementoPago.sMensajeArchivoHtml = "<div class=\"alerta alerta-warning\">" + objComplementoPago.sMensajeArchivo + "</div>";
        }
        //valida el mensaje del factura existente
        if (objComplementoPago.iResultadoComplementoPago == 0)
        {
            //mensaje de error
            objComplementoPago.sMensajeComplementoPagoHtml = "<div class=\"alerta alerta-warning\">" + objComplementoPago.sMensajeComplementoPago + "</div>";
        }
    }

    /// <summary>
    /// Método para guardar la informaciónd del complemento de pago en base de datos
    /// </summary>
    /// <param name="objComplementoPago"></param>
    /// <param name="objArchivoFactura"></param>
    /// <param name="idSubReferencia"></param>
    /// <param name="iIdUsuario"></param>
    /// <param name="iType"></param>
    public void fn_GuardarComplementoPago(ComplementoPago objComplementoPago, ArchivoFactura objArchivoFactura, int iIdUsuario, int iType, string sCorreo)
    {
        objComplementoPago.sCarpetaCont = objArchivoFactura.sCarpetaCont;
        objComplementoPago.sCarpeta = objArchivoFactura.sCarpeta;
        objComplementoPago.sNomArchivoXml = objArchivoFactura.sNomArchivoXml;
        objComplementoPago.sNomArchivoPdf = objArchivoFactura.sNomArchivoPdf;
        objComplementoPago.iType = iType;
        objComplementoPago.sRutaS3 = objArchivoFactura.sRutaS3;

        ArchivoXML objArchivoXML = new ArchivoXML();
        objArchivoXML.sRutaXml = objArchivoFactura.sRutaXml;
        //valida que el complemento de pago tenga xml y pdf
        objComplementoPago.fn_ValidaNombreArchivo(objComplementoPago);
        objComplementoPago.iResultadoArchivo = objComplementoPago.iResultado;
        //si el complemento de pago tiene xml y pdf
        if (objComplementoPago.iResultado == 1)
        {

            //lee el archivo xml
            objComplementoPago.fn_LeerXML(objArchivoXML, objComplementoPago);

            //valida que la lectura del archivo xml ser realice correctamente
            if (objComplementoPago.iResultado == 1)
            {
                //Validaciones Complemento Pago
                if (objComplementoPago.iType == 0)
                {
                    objComplementoPago.fn_ElegirModuloCarga(objComplementoPago);
                }

                //Se valida que Tipo de Complemento Pago es Propios, Terceros
                if (objComplementoPago.iType == 1)
                { //Terceros

                    if (objComplementoPago.iResultado == 1)
                    {
                        //valida que el complemento de pago no este guardada en base de datos
                        objComplementoPago.fn_ValidaComplemento(objComplementoPago);
                    }
                    objComplementoPago.iResultadoComplementoPago = objComplementoPago.iResultado;
                    objComplementoPago.sMensajeComplementoPago = objComplementoPago.sMensaje;

                    //si el complemento de pago ya esta guardada no se vuelve a guardar
                    if (objComplementoPago.iResultado == 1)
                    {
                        // Valida que las facturas relacionadas al complemento se encuentren cargadas en el sistema
                        objComplementoPago.fn_ValidaFacturasCargadas(objComplementoPago);
                        objComplementoPago.iResultadoFacturas = objComplementoPago.iResultado;
                        objComplementoPago.sMensajeFacturas = objComplementoPago.sMensaje;
                        if (objComplementoPago.iResultado == 1)
                        {
                            //valida que el cliente se encuentre en sistema
                            objComplementoPago.fn_ValidaCliente(objComplementoPago, objComplementoPago.cCliente.sRfc);
                            //mensaje de validación cliente
                            objComplementoPago.iResultadoCliente = objComplementoPago.iResultado;
                            objComplementoPago.sMensajeCliente = objComplementoPago.sMensaje;

                            //valida que cliente y proveedor exista en base de datos
                            if (objComplementoPago.iResultado == 1)
                            {
                                //valida que el proveedor se encuentre en sistema
                                objComplementoPago.fn_ValidaProveedor(objComplementoPago);
                                //mensaje de validación proveedor
                                objComplementoPago.iResultadoProveedor = objComplementoPago.iResultado;
                                objComplementoPago.sMensajeProveedor = objComplementoPago.sMensaje;
                                //verifica proveedor valido
                                if (objComplementoPago.iResultado == 1)
                                {
                                    //Se crea una variable
                                    string sDetalle = "";
                                    //Se verifica si el remitente tiene información
                                    if (objArchivoFactura.sRemitente != null && objArchivoFactura.sRemitente != "")
                                    {
                                        //Si tiene, se pasa esa información al detalle
                                        //Remitente del correo electronico
                                        sDetalle = objArchivoFactura.sRemitente.ToString();
                                    }
                                    else if (sCorreo != null && sCorreo != "")
                                    {
                                        //Sí no tiene, se le asigna el correo que se obtubo en la carga por sistema
                                        //Correo del usuario
                                        sDetalle = sCorreo;
                                    }
                                    else
                                    {
                                        //En caso de no caer en los casos anteriores se entiende que el complemento de pago se envia por web service
                                        sDetalle = "Web Service";
                                    }


                                    //Método para crear log de carga                          
                                    objComplementoPago.fn_CrearLogCarga(objComplementoPago, iIdUsuario, sDetalle);
                                    //Se cargan los complementos de pago a una tabla para la carga masiva
                                    objComplementoPago.fn_CargaXmlATabla(objComplementoPago, objComplementoPago.iIdCarga);
                                    //si no existe error al cargar la tabla
                                    if (objComplementoPago.iResultado == 1)
                                    {
                                        //se asigna el tipo de carga
                                        //objComplementoPago.iType = iType;
                                        //guarda la fatura extraida del xml
                                        objComplementoPago.fn_GuardarComplementoPagoXml(objComplementoPago, iIdUsuario);
                                        //si el complemento de pago se guarda correctamente
                                        if (objComplementoPago.iResultado == 1)
                                        {
                                            //Obtiene el id de complemento de pago
                                            objComplementoPago.fn_ObtenerIdComplemento(objComplementoPago);
                                        }
                                        else
                                        {

                                            //guardamos en el log error en base de datos al intentar 
                                            objComplementoPago.fn_CargarTablaLog(objComplementoPago);

                                            objComplementoPago.fn_GuardarComplementoPagoLog(objComplementoPago, objComplementoPago.sMensaje);
                                            objComplementoPago.sMensajeComplementoPago = "Error no controlado al guardar complemento de pagos";
                                        }
                                    }
                                    else
                                    {
                                        //guardamos en el log error no controlado al cargar la tabla
                                        objComplementoPago.fn_CargarTablaLog(objComplementoPago);
                                        objComplementoPago.fn_GuardarComplementoPagoLog(objComplementoPago, objComplementoPago.sMensaje);
                                    }

                                }
                                else
                                {
                                    //guardamos en el log error por el cliente o proveedor
                                    objComplementoPago.fn_CargarTablaLog(objComplementoPago);
                                    objComplementoPago.fn_GuardarComplementoPagoLog(objComplementoPago, objComplementoPago.sMensaje);
                                }

                            }
                            else
                            {
                                //guardamos en el log error por el cliente o proveedor
                                objComplementoPago.fn_CargarTablaLog(objComplementoPago);
                                objComplementoPago.fn_GuardarComplementoPagoLog(objComplementoPago, objComplementoPago.sMensaje);
                            }
                        }//si el complemento de pago ya estaba cargado no se guarda en un log
                        else
                        {
                            //mensaje de validación complemento de pago
                            objComplementoPago.sMensajeComplementoPago = objComplementoPago.sMensaje;
                            objComplementoPago.fn_ErrorLeerArchivo(objComplementoPago);
                            //no guarda log de errores
                        }
                    }
                }
                else
                { //propios

                    //si el complemento de pago ya esta guardada no se vuelve a guardar
                    if (objComplementoPago.iResultado == 1)
                    {
                        // Valida que las facturas relacionadas al complemento se encuentren cargadas en el sistema
                        objComplementoPago.fn_ValidaFacturasCargadas(objComplementoPago);
                        objComplementoPago.iResultadoFacturas = objComplementoPago.iResultado; //Se agrega resultado sobre existencia de las facturas a relacionar
                        objComplementoPago.sMensajeFacturas = objComplementoPago.sMensaje;
                        objComplementoPago.iResultado = 1;

                        //valida que el cliente se encuentre en sistema
                        objComplementoPago.fn_ValidaCliente(objComplementoPago, objComplementoPago.cCliente.sRfc);
                        //mensaje de validación cliente
                        objComplementoPago.iResultadoCliente = objComplementoPago.iResultado; //Se agrega resultado sobre existencia del cliente del complemento P
                        objComplementoPago.sMensajeCliente = objComplementoPago.sMensaje;
                        objComplementoPago.iResultado = 1;

                        //valida que el proveedor se encuentre en sistema
                        objComplementoPago.fn_ValidaProveedor(objComplementoPago);
                        //mensaje de validación proveedor
                        objComplementoPago.iResultadoProveedor = objComplementoPago.iResultado; //Se agrega resultado sobre existencia del proveedor del complemento P
                        objComplementoPago.sMensajeProveedor = objComplementoPago.sMensaje;
                        objComplementoPago.iResultado = 1;

                        //Se crea una variable
                        string sDetalle = "";
                        //Se verifica si el remitente tiene información
                        if (objArchivoFactura.sRemitente != null && objArchivoFactura.sRemitente != "")
                        {
                            //Si tiene, se pasa esa información al detalle
                            //Remitente del correo electronico
                            sDetalle = objArchivoFactura.sRemitente.ToString();
                        }
                        else if (sCorreo != null && sCorreo != "")
                        {
                            //Sí no tiene, se le asigna el correo que se obtubo en la carga por sistema
                            //Correo del usuario
                            sDetalle = sCorreo;
                        }
                        else
                        {
                            //En caso de no caer en los casos anteriores se entiende que el complemento de pago se envia por web service
                            sDetalle = "Web Service";
                        }

                        //Método para crear log de carga                          
                        objComplementoPago.fn_CrearLogCarga(objComplementoPago, iIdUsuario, sDetalle);
                        //Se cargan los complementos de pago a una tabla para la carga masiva
                        objComplementoPago.fn_CargaXmlATabla(objComplementoPago, objComplementoPago.iIdCarga);
                        //si no existe error al cargar la tabla
                        if (objComplementoPago.iResultado == 1)
                        {

                            //guarda la fatura extraida del xml
                            objComplementoPago.fn_GuardarComplementoPagoXml(objComplementoPago, iIdUsuario);
                            //si el complemento de pago se guarda correctamente
                            if (objComplementoPago.iResultado == 1)
                            {
                                //Obtiene el id de complemento de pago
                                objComplementoPago.fn_ObtenerIdComplemento(objComplementoPago);
                            }
                            else
                            {

                                //guardamos en el log error en base de datos al intentar 
                                objComplementoPago.fn_CargarTablaLog(objComplementoPago);

                                objComplementoPago.fn_GuardarComplementoPagoLog(objComplementoPago, objComplementoPago.sMensaje);
                                objComplementoPago.sMensajeComplementoPago = "Error no controlado al guardar complemento de pagos";
                            }
                        }
                        else
                        {
                            //guardamos en el log error no controlado al cargar la tabla
                            objComplementoPago.fn_CargarTablaLog(objComplementoPago);
                            objComplementoPago.fn_GuardarComplementoPagoLog(objComplementoPago, objComplementoPago.sMensaje);
                        }
                    }
                }
            }
            else
            {
                objComplementoPago.sMensaje = "Error al leer XML: " + objComplementoPago.sMensaje;
                //guardamos en el log error por no poder leer el archivo
                objComplementoPago.fn_CargarTablaLog(objComplementoPago);
                objComplementoPago.fn_GuardarComplementoPagoLog(objComplementoPago, objComplementoPago.sMensaje);
                objComplementoPago.fn_ErrorLeerArchivo(objComplementoPago);
                objComplementoPago.iResultadoArchivo = 0;
                objComplementoPago.sMensajeArchivo = "Error al leer archivo XML: " + objComplementoPago.sNomArchivoXml;
            }
        }
        else
        {
            //mensaje de validación del nombre del archivo si existe pdf y xml
            objComplementoPago.sMensajeArchivo = objComplementoPago.sMensaje;
            //guardamos en el log error por nombre de los archivos
            objComplementoPago.fn_CargarTablaLog(objComplementoPago);
            objComplementoPago.fn_GuardarComplementoPagoLog(objComplementoPago, objComplementoPago.sMensaje);
            objComplementoPago.fn_ErrorLeerArchivo(objComplementoPago);
        }
    }
    
    private void fn_ValidaCliente(ComplementoPago objComplementoPago, string sRfcCliente)
    {
        try
        {
            objComplementoPago.cCliente.iIdCliente = 0;
            //valida que el cliente de la factura no sea nulo
            sRfcCliente = (sRfcCliente != null ? sRfcCliente : "");

            if (sRfcCliente== "XEXX010101000")
            {
                objComplementoPago.fn_ValidaClienteExt(objComplementoPago);
                sRfcCliente = objComplementoPago.cCliente.sRfc.ToString();
            }


            if (objComplementoPago.iResultado == 1){

                //instancia conexión
                Conexion objConexion = new Conexion();
                //inicia consulta cliente
                string sQuery = "";
                string sQueryCom = "";
                if (objComplementoPago.cCliente.iIdCliente == 0) {
                    sQuery = "select rfc,idCliente from tcliente where rfc = '" + sRfcCliente + "'";
                    sQueryCom = "select rfc,idComitente from tComitente where rfc = '" + sRfcCliente + "'";
                }
                else
                {
                    sQuery = "select rfc,idCliente from tcliente where rfc = '" + sRfcCliente + "' and idCliente='"+ objComplementoPago.cCliente.iIdCliente + "'";
                    sQueryCom = "select rfc,idComitente from tComitente where rfc = '" + sRfcCliente + "';";
                }
              
                //obtiene cliente
                List<string> sCliente = new List<string>();
                List<string> sComitente = new List<string>();
                sCliente =objConexion.ejecutarConsultaRegistroMultiples(sQuery);
                sComitente = objConexion.ejecutarConsultaRegistroMultiples(sQueryCom);

                // si el rfc esta repetido, que busque en las facturas su cliente
                if (sCliente.Count > 3)
                {
                    objComplementoPago.fn_ValidaClienteExt(objComplementoPago);
                    if (objComplementoPago.iResultado == 1)
                    {
                        sRfcCliente = objComplementoPago.cCliente.sRfc.ToString();
                        sQuery = "select rfc,idCliente from tcliente where rfc = '" + sRfcCliente + "' and idCliente='" + objComplementoPago.cCliente.iIdCliente + "'";
                        sQueryCom = "select rfc,idComitente from tComitente where rfc = '" + sRfcCliente + "';";
                        sCliente = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
                        sComitente = objConexion.ejecutarConsultaRegistroMultiples(sQueryCom);
                    }
                }
                if (objComplementoPago.iResultado == 1)
                {
                    //valida que el cliente del comitente exista
                    if (sCliente.Count == 3)
                    {
                        if (sComitente.Count == 3)
                        {
                            objComplementoPago.cCliente.iIdCliente = int.Parse(sComitente[2].ToString());
                            //cliente del coplemento
                            objComplementoPago.sMensaje = "Comitente: " + objComplementoPago.cCliente.sNomCliente + " - RFC: " + objComplementoPago.cCliente.sRfc + "";
                            //el cliente es valido
                            objComplementoPago.iResultado = 1;
                            objComplementoPago.iComitente = 1;
                        }
                        else
                        {
                            objComplementoPago.cCliente.iIdCliente = int.Parse(sCliente[2].ToString());
                            //cliente del comitente
                            objComplementoPago.sMensaje = "Cliente: " + objComplementoPago.cCliente.sNomCliente + " - RFC: " + objComplementoPago.cCliente.sRfc + "";
                            //el cliente es valido
                            objComplementoPago.iResultado = 1;
                            objComplementoPago.iComitente = 0;
                        }
                    }
                    else
                    {
                        //el cliente del complemento no existe en el sistema
                        objComplementoPago.iResultado = 0;
                        objComplementoPago.sMensaje = "El cliente: " + objComplementoPago.cCliente.sNomCliente + " - RFC: " + objComplementoPago.cCliente.sRfc + " no existe en sistema.";
                    }
                }
            }// fin de la validacion de correcto
        }
        catch (Exception ex)
        {
            //ocurrió una excepción no controlada al validar el cliente
            objComplementoPago.iResultado = 0;
            objComplementoPago.sMensaje = "Excepción al validar cliente: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para cambiar el nombre de un atributo en el xml a minusculas
    /// </summary>
    /// <param name="xDoc"></param>
    /// <param name="sNombre"></param>
    public void fn_CambiarAtributoLower(XmlDocument xDoc, string sNombre)
    {
        try
        {
            //cambia el nombre del atributo a minusculas
            xDoc.LoadXml(xDoc.InnerXml.Replace(sNombre, sNombre.ToLower()));
        }
        catch (Exception ex)
        {
            //si ocurre una excepcion solo se controla que no se detenga la aplicación
        }
    }

    /// <summary>
    /// Método para cambiar el nombre de un atributo en el xml
    /// </summary>
    /// <param name="xDoc"></param>
    /// <param name="sNomAnterior"></param>
    /// <param name="sNomNuevo"></param>
    public void fn_CambiaNombreAtributo(XmlDocument xDoc, string sNomAnterior, string sNomNuevo)
    {
        try
        {
            //reemplaza el nombre del atributo
            xDoc.LoadXml(xDoc.InnerXml.Replace(sNomAnterior, sNomNuevo));
        }
        catch (Exception ex)
        {
            //si ocurre una excepcion solo se controla que no se detenga la aplicación
        }
    }

    /// <summary>
    /// Método que valida que el complemento de pago no este guardada en base de datos
    /// </summary>
    /// <param name="objComplementoPago"></param>
    public void fn_ValidaComplemento(ComplementoPago objComplementoPago)
    {
        try
        {
            //buscamos en base si el complemento de pago ya esta cargado
            fn_ObtenerIdComplemento(objComplementoPago);
            //valida información del complemento de pago
            if (objComplementoPago.iResultado == 1)
            {
                //valida si ya existe un complemento de pago
                if (objComplementoPago.sIdComplementoPago != "" && objComplementoPago.sIdComplementoPago != null)
                {
                  
                        //no se puede cargar este complemento de pago porque ya esta guardada
                        objComplementoPago.iResultado = 0;
                        objComplementoPago.sMensaje = "El complemento de pago: " + objComplementoPago.sUuid + " ya se encuentra guardado.";
                    
                        
                }
                else
                {
                    if (objComplementoPago.sUuid == "")
                    {
                        //no se puede cargar este complemento de pago porque ya esta guardada
                        objComplementoPago.iResultado = 0;
                        objComplementoPago.sMensaje = "El archivo XML no tiene el valor de UUID.";
                    }
                    else
                    {
                        //El complemento de pago aún no se ha guardado
                        objComplementoPago.iResultado = 1;
                        objComplementoPago.sMensaje = "El complemento de pago: " + objComplementoPago.sUuid + " no se encuentra guardado.";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            //ocurrió una excepcion al validar si el complemento de pago existe
            objComplementoPago.iResultado = 0;
            objComplementoPago.sMensaje = "Excepción al validar el complemento de pago: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para consultar id complemento de pago
    /// </summary>
    /// <param name="objComplementoPago"></param>
    public void fn_ObtenerIdComplemento(ComplementoPago objComplementoPago)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Consulta
            string SQuery = "select idComplementoPago from tComplementoPago where UUID = '" + objComplementoPago.sUuid + "'";
            //Se verifica existencia del SP
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(SQuery);
            //valida consulta correcta
            if (sRes[0] == "1")
            {
                //clase de seguridad
                Security secIdComplementoPago = new Security(sRes[1]);
                //asigna id encriptado
                objComplementoPago.sIdComplementoPago = secIdComplementoPago.Encriptar();
                //mensaje de correcto
                objComplementoPago.iResultado = 1;
                objComplementoPago.sMensaje = "Complemento de pago consultado correctamente";
            }
            else
            {
                //mensaje de erro
                objComplementoPago.iResultado = 0;
                objComplementoPago.sMensaje = "Error al consultar el complemento de pago: " + sRes[0].ToString();
            }
        }
        catch (Exception ex)
        {
            //mensaje de error
            objComplementoPago.iResultado = 0;
            objComplementoPago.sMensaje = "Exception al consultar el complemento de pago: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método que valida que exista archivo xml y pdf para el complemento de pago
    /// </summary>
    /// <param name="objComplementoPago"></param>
    public void fn_ValidaNombreArchivo(ComplementoPago objComplementoPago)
    {
        try
        {
            //si el nombre de los xml no esta en nulo
            if (objComplementoPago.sNomArchivoXml != null && objComplementoPago.sNomArchivoPdf != null)
            {
                //el nombre de los archivos es valido
                objComplementoPago.iResultado = 1;
                objComplementoPago.sMensaje = "El nombre de los archivos coincide.";
            }
            else
            {
                //valida cual nombre de archivo esta vacío
                if (objComplementoPago.sNomArchivoXml != null)
                {
                    //mensaje error en el nombre del pdf
                    objComplementoPago.sMensaje = "No se cargo el archivo pdf para el documento xml: " + objComplementoPago.sNomArchivoXml + "";
                }
                else
                {
                    //mensaje error en el nombre del xml
                    objComplementoPago.sMensaje = "No se cargo el archivo xml para el documento pdf: " + objComplementoPago.sNomArchivoPdf + "";
                }
                //respuesta de error
                objComplementoPago.iResultado = 0;
            }
        }
        catch (Exception ex)
        {
            //respuesta de error
            objComplementoPago.iResultado = 0;
            objComplementoPago.sMensaje = "Excepción al validar nombre de archivos: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para validar que el proveedor del complemento de pago sea correcto
    /// </summary>
    /// <param name="objComplementoPago"></param>
    /// <param name="lstProveedor"></param>
    public void fn_ValidaProveedor(ComplementoPago objComplementoPago)
    {
        try
        {
            Conexion objConexion = new Conexion();
            string sQuery = "select rfc from tproveedor where rfc = '" + (objComplementoPago.cProveedor.sRfc != null ? objComplementoPago.cProveedor.sRfc : "") + "'";
            string sProveedor = objConexion.ejecutarConsultaRegistroSimple(sQuery)[1];
            //valida que exista el cliente
            if (sProveedor != null && sProveedor != "")
            {
                //mensaje correcto
                objComplementoPago.iResultado = 1;
                objComplementoPago.sMensaje = "Proveedor: " + objComplementoPago.cProveedor.sNomProveedor + " - RFC: " + objComplementoPago.cProveedor.sRfc + "";
            }
            else
            {
                //mensaje de error
                objComplementoPago.iResultado = 0;
                objComplementoPago.sMensaje = "El Proveedor: " + objComplementoPago.cProveedor.sNomProveedor + " - RFC: " + objComplementoPago.cProveedor.sRfc + " no existe en sistema.";
            }
        }
        catch (Exception ex)
        {
            //mensaje de error
            objComplementoPago.iResultado = 0;
            objComplementoPago.sMensaje = "Excepción al validar proveedor: " + ex.Message;
        }
    }
    //Nuevo
    /// <summary>
    /// Método para validar que existan las facturas relacionadas al complemento cargadas en el sistema
    /// <param name="objComplementoPago"></param>
    /// </summary>
    public void fn_ValidaFacturasCargadas(ComplementoPago objComplementoPago)
    {
        try
        {
            // se declaran las variables a utilizar
            List<string> lstNoFacturas = new List<string>();
            List<string> lstNoFacturasrepetidas = new List<string>();
            Conexion objConexion = new Conexion();
            string sNoFacturasQ = "";
            string sNoFacturas = "";
            string sFaltantes = "";
            string sQuery = "";
            objComplementoPago.sMensaje = "";
            // se valida si esta declarado el valor cPago para despues validar si existen Facturas en su propiedad cPago.lDocuementos
            if (objComplementoPago.cPago != null) {
                if (objComplementoPago.cPago.lDocuementos.Count>0) { 
                    // se recorre la lista que contiene la informacion de las facturas
                     foreach (DocumentoRelacionado objFactura in objComplementoPago.cPago.lDocuementos)
                    {
                             sNoFacturasQ += "'" + objFactura.sUuid + "',";
                             sNoFacturas += objFactura.sUuid + ",";
                             lstNoFacturasrepetidas.Add(objFactura.sUuid.ToUpper());
                    }
                     // se vlida si existe una factura repetida dentro de la lista de facturas
                    foreach (var grouping in lstNoFacturasrepetidas.GroupBy(t => t).Where(t => t.Count() != 1))
                    {
                        objComplementoPago.iResultado = 0;
                        objComplementoPago.sMensaje += "La factura con UUID: " + grouping.Key + " esta repetida " + grouping.Count() + " veces en el archivo XML. <br>";
                    }
                }
                else
                {
                    objComplementoPago.iResultado = 0;
                    objComplementoPago.sMensaje += "El archivo XML no contiene facturas relacionadas";
                }
            }
            else
            {
                objComplementoPago.iResultado = 0;
                objComplementoPago.sMensaje += "El archivo XML no contiene facturas relacionadas";
            }
            
            if (objComplementoPago.iResultado != 0)
            {
                // se consulta en la DB las facturas 
                sQuery = "select tf.uuid from tFactura tf left join tComplementoPago tc on tc.idComplementoPago=tf.idComplementoPago "+
                    " where tf.uuid in (" + sNoFacturasQ.TrimEnd(',') + ") AND tf.idEstatusFactura NOT IN ('1','2','3','15','16','22')"+
                    " AND tf.iTipo='" + objComplementoPago.iType.ToString() + "' AND (tc.idEstatusComplementoPago=2 or tf.idComplementoPago is null); ";

                lstNoFacturas = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
                // se le quita la ultima (,) a la variable para separala por (,)
                sNoFacturas = sNoFacturas.TrimEnd(',');
                // se genera el arreglo en base a la variable string separando por comas cada valor
                string[] arrNoFacturas = sNoFacturas.Split(',');
                // la lista se convierte a mayusculas para poder usar la funcion Contais 
                lstNoFacturas = lstNoFacturas.ConvertAll(d => d.ToUpper());
                // se comparan la lista de facturas del XML y las de a consuta en el DB para ver si se encuntran 
                for (int i = 0; i < arrNoFacturas.Length; i++)
                {
                    // se valida en base a la comparacion de ambas listas para saber si faltan facturas en la DB
                    if (!lstNoFacturas.Contains(arrNoFacturas[i].ToString().ToUpper()))
                    {
                        if (sFaltantes == "")
                        {
                            sFaltantes += "'" + arrNoFacturas[i] + "'";
                        }
                        else
                        {
                            sFaltantes += ",'" + arrNoFacturas[i] + "'";
                        }

                    }
                }
                // en caso de que todas las facturas se encuentren en un estado aceptable
                if (sFaltantes == null || sFaltantes == "")
                {
                    objComplementoPago.iResultado = 1;
                    objComplementoPago.sMensaje = "Todas las facturas relacionadas al complemento de pago " + objComplementoPago.sNoComplementoPago + " se encuentran cargadas en el sistema";
                }
                else
                {
                    // si no se encuentra la factura en la relacion de ambas listas se vuelve a buscar pero esta ves para comprobar su existencia o en que estado se encuentra
                    objComplementoPago.iResultado = 0;
                    objComplementoPago.sMensaje = "No se puede cargar el complemento. <br>";
                    string[] arrfaltantes = sFaltantes.Split(',');
                    // CADA UNA DE LAS FACTURAS FALTANTES  se cosulta en la DB 
                    for (int i = 0; i < arrfaltantes.Length; i++)
                    {
                        sQuery = "select nomEstatusFactura,(case when tc.UUID IS null or tc.idEstatusComplementoPago=2 then '' else 'UUID: '+tc.UUID + (case when tc.noComplementoPago!=''then' No: '+tc.noComplementoPago end) end ) UUID " +
                                 " from tFactura tf " +
                                 "INNER JOIN cEstatusFactura cef on cef.idEstatusFactura = tf.idEstatusFactura "+
                                 "left join tComplementoPago tc on tc.idComplementoPago = tf.idComplementoPago "+
                                 "where tf.uuid in (" + arrfaltantes[i].ToString() + ") AND tf.iTipo='" + objComplementoPago.iType.ToString() + "'; ";
                        List<string> lstFaltantes = new List<string>();
                        lstFaltantes = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
                        string[] arrlstFaltantes = lstFaltantes.ToArray();
                        // Si se encuentra la factura se da a conocer en que estado esta si no se notifica que no esta en la DB
                        if (arrlstFaltantes.Length == 1)
                        {
                            objComplementoPago.sMensaje += ((i + 1) + ". La factura " + arrfaltantes[i].ToString().Replace("'", "") + " no se encuentra. <br>");
                        }
                        else if(arrlstFaltantes.Length == 3)
                        {
                            if (arrlstFaltantes[2].ToString() == "")
                            {
                                objComplementoPago.sMensaje += ((i + 1) + ". La factura " + arrfaltantes[i].ToString().Replace("'", "") + " se encuentra en estado " + arrlstFaltantes[1] + ".<br>");
                            }
                            else
                            {
                                objComplementoPago.sMensaje += ((i + 1) + ". La factura " + arrfaltantes[i].ToString().Replace("'", "") + " se encuentra en estado "
                                    + arrlstFaltantes[1] + " con el complemento " + arrlstFaltantes[2] + ".<br>");
                            }
                        }
                        
                    }



                }
            }
            else
            {
                objComplementoPago.sMensaje = "No se puede cargar el complemento. <br>" + objComplementoPago.sMensaje;
            }// FINDE IF REPETIDAS
        }catch(Exception ex)
        {
            objComplementoPago.iResultado = 1;
            objComplementoPago.sMensaje = "Excepción al validar las facturas relacionadas al complemento de pago: "+ex.Message;
        }
    }
    //ALS
    public void fn_GenerarReporteFacPendientesCP(ComplementoPago objComplementoPago, bool bDemo, string sTipo)
    {
        try
        {
            // Instancia clases
            DataTable objDatos = new DataTable();
            Conexion objConexion = new Conexion();

            // Variables
            int iContador = 0, iColumna = 1, iFila = 2, numFilas = 0;
            string sQuery = "", sCadena = "";
            string[] sResultado = { };
            bool bGrupo1 = true;

            // Ruta de Archivo de Error.
            //string sFecha = DateTime.Now.ToString("ddMMyyyyhhmmss");
            string sRutaArchivoError = HttpContext.Current.Server.MapPath("../../Documentos/GastosPropios/Reportes/ReporteCP/ReporteFacturasPendientesCP/ReporteFacturasPendientesComplementoPago" + ".xlsx");
           
            string sCarpetaArchivo = HttpContext.Current.Server.MapPath("../../Documentos/GastosPropios/Reportes/ReporteCP/ReporteFacturasPendientesCP");
            //Se valida que la carpeta exista
            if (!Directory.Exists(sCarpetaArchivo))
            {
                //En caso de no existir se crea
                Directory.CreateDirectory(sCarpetaArchivo);
            }
           // se valida si existe el archivo
            if (File.Exists(sRutaArchivoError))
            {
                File.Delete(sRutaArchivoError);
            }
            ExcelPackage objReporteExcel = new ExcelPackage(new FileInfo(sRutaArchivoError));
            var objHojaReporte = objReporteExcel.Workbook.Worksheets.Add("Reporte");
            objComplementoPago.sRuta = "../../Documentos/GastosPropios/Reportes/ReporteCP/ReporteFacturasPendientesCP/ReporteFacturasPendientesComplementoPago" + ".xlsx";
            
          

            // Se llena lista con columnas para excel.
            lstColumnasExcel.Add("Fecha Pago");
            lstColumnasExcel.Add("Fecha de carga");
            lstColumnasExcel.Add("Aduana");
            lstColumnasExcel.Add("Documento");
            lstColumnasExcel.Add("RFC Proveedor");
            lstColumnasExcel.Add("Proveedor");
            lstColumnasExcel.Add("Fecha Factura");
            lstColumnasExcel.Add("Serie");
            lstColumnasExcel.Add("Factura");
            lstColumnasExcel.Add("UUID Factura");
            lstColumnasExcel.Add("Importe");
            if (sTipo == "1")
            {
                lstColumnasExcel.Add("Cliente");
            }
            else
            {
                lstColumnasExcel.Add("Comitente");
            }
            
            lstColumnasExcel.Add("Referencia");
            lstColumnasExcel.Add("Método de Pago");
            lstColumnasExcel.Add("Cuenta Gastos");
            lstColumnasExcel.Add("Fecha Cuenta Gastos");
            lstColumnasExcel.Add("Fecha Complemento");
            lstColumnasExcel.Add("Serie complemento pago");
            lstColumnasExcel.Add("Folio Complemento Pago");
            lstColumnasExcel.Add("UUID Complemento");

            // Colores de Celdas.
            Color obj_colorBlanco = System.Drawing.ColorTranslator.FromHtml("#fff");
            Color obj_colorAzulRey = System.Drawing.ColorTranslator.FromHtml("#002060");

            // Crea encabezado de Excel.
            foreach (var columna in lstColumnasExcel)
            {
                // Se agregan encabezados de Excel.
                objHojaReporte.Cells[1, iContador + 1].Value = columna.ToUpper();
                objHojaReporte.Cells[1, iContador + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                objHojaReporte.Cells[1, iContador + 1].Style.Font.Color.SetColor(obj_colorBlanco);
                objHojaReporte.Cells[1, iContador + 1].Worksheet.DefaultColWidth = 24;
                objHojaReporte.Cells[1, iContador + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                objHojaReporte.Cells[1, iContador + 1].Style.VerticalAlignment = ExcelVerticalAlignment.Distributed;


                if (bGrupo1) // Coloca color azul Rey.
                {
                    objHojaReporte.Cells[1, iContador + 1].Style.Fill.BackgroundColor.SetColor(obj_colorAzulRey);
                }

                iContador++;
            }
            if (objComplementoPago.sNoFacturaRep !=""&& objComplementoPago.sNoFacturaRep != null) sCadena += " AND tf.noFactura='"+ objComplementoPago.sNoFacturaRep.ToString()+ "'";
            if (objComplementoPago.sNomCliente != "" && objComplementoPago.sNomCliente != null) sCadena += " AND tcli.nomCliente='" + objComplementoPago.sNomCliente.ToString() + "'";
            if (objComplementoPago.sNomProveedor != "" && objComplementoPago.sNomProveedor != null) sCadena += " AND tp.nomProveedor='" + objComplementoPago.sNomProveedor.ToString() + "'";
            if (objComplementoPago.sReferenciaOperativa != "" && objComplementoPago.sReferenciaOperativa != null && objComplementoPago.sReferenciaOperativa!= "undefined") sCadena += " AND cAd.refOperativa='" + objComplementoPago.sReferenciaOperativa.ToString() + "'";
            if (objComplementoPago.sAduana != "" && objComplementoPago.sAduana != null && objComplementoPago.sAduana !="null")sCadena += " AND cAd.idAduana IN (" + objComplementoPago.sAduana + ")";
            if (objComplementoPago.sFechaInicio != "" && objComplementoPago.sFechaInicio != null
            && objComplementoPago.sFechaFin != "" && objComplementoPago.sFechaFin != null) sCadena += " AND tf.fechaFactura between '" + objComplementoPago.sFechaInicio.ToString() + "' AND '" + objComplementoPago.sFechaFin.ToString() + "' ";
            sCadena += "  AND  tf.iTipo='" + sTipo + "'";

            if (bDemo)
            {
                sQuery =
                     @"SELECT 
                              '' AS sFechaPago,
                              '' AS sFechaCarga,
                              cAd.denominacion sAduana,
                              (SELECT top 1 NUM_STREAM_CODE+'_'+folioAnulacion from tFacturaDirectaCompras_ION where numFactura = tf.noFactura) sDocumento,
                              tp.rfc sRfcProveedor,
                              tp.nomProveedor sProveedor, 
							  CONVERT(VARCHAR(10),CONVERT(DATE, SUBSTRING(tf.fechaFactura , 1, 10)), 103)  sFechafactura,
                              tf.serie sSerieFactura,
                              tf.noFactura sNoFactura, 
                              tf.UUID sUuidFactura,
                              CONVERT(varchar(100),CONVERT(MONEY,tf.monto)) sImporte, 
                              tcli.nomCliente  sCliente,  
                              cAd.refOperativa  sReferencia,
                              tf.MetodoPago sMetododePago,
                              (tdov.cuentaGastos) sCuentaGastos,
                              CONVERT(VARCHAR(10), (tdov.fechaAlta),103) sFechaCuentaGastos,
                              '' AS sFechaComplemento,
                              '' AS sSerieComplemento,
                              'PENDIENTE' AS sFolioComplemento,
                              '' AS sUuidComplemento 
                              FROM tFactura tf 
                              LEFT JOIN tComplementoPago tc ON tc.idComplementoPago=tf.idComplementoPago
                              LEFT JOIN (SELECT  stf.idfactura,ad.denominacion,ad.idAduana,tsr.refOperativa
                                          FROM   tFactura stf
                              			LEFT JOIN tSubReferencia tsr ON stf.idSubReferencia=tsr.idSubReferencia
                              			INNER JOIN cAduana ad ON tsr.idAduana=ad.idAduana) cAd ON cAd.idfactura=tf.idFactura
                              LEFT JOIN (SELECT MAX(tdv.idOrdenVenta) idOrdenVenta,
                              			tdv.idFactura,  
                              			max(tov.cuentaGastos) cuentaGastos,
                              			max(tov.fechaAlta) fechaAlta
                              			FROM tDetalleOrdenVenta tdv 
                              			INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdv.idOrdenVenta 
                              			GROUP BY tdv.idFactura) tdov on tdov.idFactura = tf.idFactura 
                              LEFT JOIN tProveedor tp on tp.idProveedor=tf.idProveedor 
							  LEFT JOIN tCliente tcli on tcli.idCliente=tf.idCliente
							 
                              WHERE 
						 (tf.MetodoPago='PPD' AND tf.idEstatusFactura in (6,14,18,19,20) )
							  and (tf.idComplementoPago is null or tc.idEstatusComplementoPago='2')   ";
                if (sCadena != "")
                {
                    sQuery += sCadena;
                }

                // Coloca datos de consulta en Datatable
                objDatos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
            }
            else
            {
                sQuery =
                     @"SELECT 
                                '' AS sFechaPago,
                                '' AS sFechaCarga,
                                cAd.denominacion sAduana,
                                (SELECT top 1 NUM_STREAM_CODE+'_'+folioAnulacion from tFacturaDirectaCompras_ION where numFactura = tf.noFactura) sDocumento,
                                tp.rfc sRfcProveedor,
                                tp.nomProveedor sProveedor,
								CONVERT(VARCHAR(10),CONVERT(DATE, SUBSTRING(tf.fechaFactura , 1, 10)), 103)  sFechafactura,
                                tf.serie sSerieFactura,
                                tf.noFactura sNoFactura, 
                                tf.UUID sUuidFactura,
                                CONVERT(varchar(100),CONVERT(MONEY,tf.monto)) sImporte, 
                                tcli.nomCliente AS  sCliente,  
                                cAd.refOperativa AS sReferencia,
                                tf.MetodoPago sMetododePago,
                                (tdov.cuentaGastos) sCuentaGastos,
                                CONVERT(VARCHAR(10), (tdov.fechaAlta),103) sFechaCuentaGastos,
                                '' AS sFechaComplemento,
                                '' AS sSerieComplemento,
                                'PENDIENTE' AS sFolioComplemento,
                                '' AS sUuidComplemento 
                                FROM tFactura tf 
                                LEFT JOIN tComplementoPago tc ON tc.idComplementoPago=tf.idComplementoPago
                                LEFT JOIN (SELECT  stf.idfactura,MAX(tsr.denominacion) denominacion,MAX(tsr.refOperativa) refOperativa,MAX(tsr.idAduana)idAduana
                                            FROM   tFactura stf
                                			LEFT JOIN tSubReferencia tsr ON stf.idSubReferencia=tsr.idSubReferencia
											 GROUP BY stf.idfactura, tsr.idSubReferencia) cAd ON cAd.idfactura=tf.idFactura
                                LEFT JOIN (SELECT MAX(tdv.idOrdenVenta) idOrdenVenta,
                                			tdv.idFactura,  
                                			max(tov.cuentaGastos) cuentaGastos,
                                			max(tov.fechaAlta) fechaAlta
                                			FROM tDetalleOrdenVenta tdv 
                                			INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdv.idOrdenVenta 
                                			GROUP BY tdv.idFactura) tdov on tdov.idFactura = tf.idFactura 
                                LEFT JOIN tProveedor tp on tp.idProveedor=tf.idProveedor 
                                LEFT JOIN tCliente tcli on tcli.idCliente=tf.idCliente
                                WHERE 
                                (tf.MetodoPago='PPD' AND tf.idEstatusFactura in (6,14,18,19,20) )
                                and (tf.idComplementoPago is null or tc.idEstatusComplementoPago='2')";
                if (sCadena != "")
                {
                    sQuery += sCadena;
                }
                Conexion_Consulta objConexion_Consulta = new Conexion_Consulta();
                objDatos = objConexion_Consulta.ejecutarConsultaRegistroMultiplesData(sQuery);


            }
            // Se obtiene el número de filas que contiene el datable
            numFilas = objDatos.Rows.Count;
            // Llena excel con la información de la vista.
            foreach (DataRow objFila in objDatos.Rows)
            {
                iColumna = 1;
                //iContador = 0;
                foreach (DataColumn objColumn in objDatos.Columns)
                {
                    if (iColumna == 11)
                    {
                        objHojaReporte.Cells[iFila, iColumna].Style.Numberformat.Format = "$#,##0.00";

                        objHojaReporte.Cells[iFila, iColumna].Value = decimal.Parse(objFila[objColumn.ToString()].ToString());
                    }
                    else
                    {
                        objHojaReporte.Cells[iFila, iColumna].Value = objFila[objColumn.ToString()].ToString();
                    }

                    objHojaReporte.Cells[iFila, iColumna].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    // Se incrementan columnas.
                    //iContador++;
                    iColumna++;
                }
                iFila++;
            }
            objReporteExcel.Save();

            this.iResultado = 1;
            this.sMensaje = "Reporte generado correctamente.";
        }
        catch (Exception ex)
        {
            objComplementoPago.iResultado = 0;
            objComplementoPago.sMensaje = ex.Message;
        }
    }

    public void fn_GenerarReporteComplemento(ComplementoPago objComplementoPago, bool bDemo, string sTipo)
    {
        try
        {
            // Instancia clases
            DataTable objDatos = new DataTable();
            Conexion objConexion = new Conexion();

            // Variables
            int iContador = 0, iColumna = 1, iFila = 2, numFilas = 0;
            string sQuery = "", sCadena = "";
            string[] sResultado = { };
            bool bGrupo1 = true;

            // Ruta de Archivo de Error.
            string sFecha = DateTime.Now.ToString("ddMMyyyyhhmmss");
            string sRutaArchivoError = HttpContext.Current.Server.MapPath("../../Documentos/GastosPropios/Reportes/ReporteCP/ReporteDetalleComplementoPago" +".xlsx");

            if (File.Exists(sRutaArchivoError))
            {
                File.Delete(sRutaArchivoError);
            }

            ExcelPackage objReporteExcel = new ExcelPackage(new FileInfo(sRutaArchivoError));
            var objHojaReporte = objReporteExcel.Workbook.Worksheets.Add("Reporte");
            objComplementoPago.sRuta = "../../Documentos/GastosPropios/Reportes/ReporteCP/ReporteDetalleComplementoPago" + ".xlsx";

            // Se llena lista con columnas para excel.
            lstColumnasExcel.Add("Fecha Pago");
            lstColumnasExcel.Add("Fecha de carga");
            lstColumnasExcel.Add("Aduana");
            lstColumnasExcel.Add("Documento");
            lstColumnasExcel.Add("RFC Proveedor");
            lstColumnasExcel.Add("Proveedor");
            lstColumnasExcel.Add("Fecha Factura");
            lstColumnasExcel.Add("Serie");
            lstColumnasExcel.Add("Factura");
            lstColumnasExcel.Add("UUID Factura");
            lstColumnasExcel.Add("Importe");
            if (sTipo == "1")
            {
                lstColumnasExcel.Add("Cliente");
            }
            else
            {
                lstColumnasExcel.Add("Comitente");
            }
            lstColumnasExcel.Add("Referencia");
            lstColumnasExcel.Add("Método de Pago");
            lstColumnasExcel.Add("Cuenta Gastos");
            lstColumnasExcel.Add("Fecha Cuenta Gastos");
            lstColumnasExcel.Add("Fecha Complemento");
            lstColumnasExcel.Add("Serie complemento pago");
            lstColumnasExcel.Add("Folio Complemento Pago");
            lstColumnasExcel.Add("UUID Complemento");

            // Colores de Celdas.
            Color obj_colorBlanco = System.Drawing.ColorTranslator.FromHtml("#fff");
            Color obj_colorAzulRey = System.Drawing.ColorTranslator.FromHtml("#002060");

            // Crea encabezado de Excel.
            foreach (var columna in lstColumnasExcel)
            {
                // Se agregan encabezados de Excel.
                objHojaReporte.Cells[1, iContador + 1].Value = columna.ToUpper();
                objHojaReporte.Cells[1, iContador + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                objHojaReporte.Cells[1, iContador + 1].Style.Font.Color.SetColor(obj_colorBlanco);
                objHojaReporte.Cells[1, iContador + 1].Worksheet.DefaultColWidth = 24;
                objHojaReporte.Cells[1, iContador + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                objHojaReporte.Cells[1, iContador + 1].Style.VerticalAlignment = ExcelVerticalAlignment.Distributed;


                if (bGrupo1) // Coloca color azul Rey.
                {
                    objHojaReporte.Cells[1, iContador + 1].Style.Fill.BackgroundColor.SetColor(obj_colorAzulRey);
                }

                iContador++;
            }


            if (objComplementoPago.sNoFacturaRep != "" && objComplementoPago.sNoFacturaRep != null) sCadena += " AND tf.noFactura='" + objComplementoPago.sNoFacturaRep.ToString() + "' ";
            if (objComplementoPago.sNomCliente != "" && objComplementoPago.sNomCliente != null) sCadena += " AND (tcli.nomCliente='"+ objComplementoPago.sNomCliente.ToString() + "' or tc.idComitente = (select idComitente from tComitente where rfc =(select TOP 1 rfc from tCliente where nomCliente = '" + objComplementoPago.sNomCliente.ToString() + "')))";
            if (objComplementoPago.sNomProveedor != "" && objComplementoPago.sNomProveedor != null) sCadena += " AND tp.nomProveedor='" + objComplementoPago.sNomProveedor.ToString() + "' ";
            if (objComplementoPago.sReferenciaOperativa != "" && objComplementoPago.sReferenciaOperativa != null && objComplementoPago.sReferenciaOperativa != "undefined") sCadena += " AND cAd.refOperativa='" + objComplementoPago.sReferenciaOperativa.ToString() + "' ";
            if (objComplementoPago.sAduana != "" && objComplementoPago.sAduana != null && objComplementoPago.sAduana != "null") sCadena += " AND cAd.idAduana IN (" + objComplementoPago.sAduana + ")";

            if (objComplementoPago.sNoComplemento != "" && objComplementoPago.sNoComplemento != null && objComplementoPago.sNoComplemento != "null") sCadena += " AND tc.noComplementoPago ='" + objComplementoPago.sNoComplemento + "' ";
            if (objComplementoPago.sNoFacturaRep != "" && objComplementoPago.sNoFacturaRep != null && objComplementoPago.sNoFacturaRep != "null") sCadena += " AND tf.noFactura ='" + objComplementoPago.sNoFacturaRep + "' ";
            if (objComplementoPago.sFechaInicio != "" && objComplementoPago.sFechaInicio != null
            && objComplementoPago.sFechaFin != "" && objComplementoPago.sFechaFin != null) sCadena += " AND tc.fechaPago between '" + objComplementoPago.sFechaInicio.ToString() + "' AND '" + objComplementoPago.sFechaFin.ToString() + "' ";
            sCadena += "  AND  tf.iTipo='" + sTipo + "'";


            if (bDemo) {
                sQuery =
                    @"select CONVERT(VARCHAR(10),CONVERT(DATE,SUBSTRING(tc.fechaPago,1,10)),103) sFechaPago,
                             CONVERT(VARCHAR(10),tlcp.fecha,103) sFechaCarga,
                             cAd.denominacion sAduana,
                             (SELECT TOP 1 NUM_STREAM_CODE+'_'+folioAnulacion from tFacturaDirectaCompras_ION where numFactura = tf.noFactura) sDocumento, 
                             tp.rfc sRfcProveedor,
                             tp.nomProveedor sProveedor,
							 CONVERT(VARCHAR(10),CONVERT(DATE, SUBSTRING(tf.fechaFactura , 1, 10)), 103)  sFechafactura,
                             tf.serie sSerieFactura,
                             tf.noFactura sNoFactura, 
                             tf.UUID sUuidFactura, 
                             CONVERT(varchar(100),CONVERT(MONEY,tf.monto)) sImporte, 
                             case when tc.idComitente is not null then (select top 1 tcl.nomCliente from tCliente tcl where tcl.rfc =
                             (select top 1 rfc from tComitente where idComitente=tc.idComitente)) else (select top 1 nomCliente from tCliente
                             where idCliente=tc.idCliente) end sCliente, 
                             cAd.refOperativa sReferencia,
                             tf.MetodoPago sMetododePago,
                             (tdov.cuentaGastos) sCuentaGastos,
                             CONVERT(VARCHAR(10), (tdov.fechaAlta),103) sFechaCuentaGastos,
                             CONVERT(VARCHAR(10),CONVERT(DATE,SUBSTRING(tc.fechaTimbrado,1,10)),103) sFechaComplemento, 
                             tc.serie sSerieComplemento,
                             tc.noComplementoPago sFolioComplemento,
                             tc.UUID sUuidComplemento 
                             from tComplementoPago tc 
                             LEFT JOIN tFactura tf on tf.idComplementoPago = tc.idComplementoPago 
                             LEFT JOIN (SELECT MAX(tdv.idOrdenVenta) idOrdenVenta,
                             			tdv.idFactura,  
                             			max(tov.cuentaGastos) cuentaGastos,
                             			max(tov.fechaAlta) fechaAlta
                             			FROM tDetalleOrdenVenta tdv 
                             			INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdv.idOrdenVenta 
                             			GROUP BY tdv.idFactura) tdov on tdov.idFactura = tf.idFactura 
                             LEFT JOIN (SELECT  stf.idfactura,ad.denominacion,tsr.refOperativa,tsr.idAduana
                                         FROM tFactura stf   
                             			LEFT JOIN tSubReferencia tsr ON stf.idSubReferencia=tsr.idSubReferencia
                             			INNER JOIN cAduana ad ON tsr.idAduana=ad.idAduana) cAd ON tf.idFactura=cAd.idfactura
                             INNER JOIN tProveedor tp on tp.idProveedor=tc.idProveedor 
							 LEFT JOIN tCliente tcli on tcli.idCliente=tc.idCliente
                             LEFT JOIN (SELECT        MIN(fecha) AS fecha, idComplementoPago
                               FROM            dbo.tLogComplementoPago
                               WHERE   idEstatusComplementoPago = '1'
                               GROUP BY idComplementoPago) tlcp ON tlcp.idComplementoPago=tc.idComplementoPago
                             
                             where  (tf.MetodoPago='PPD'   and tf.idComplementoPago is not null and tc.idEstatusComplementoPago='1')";
                //"select CONVERT(VARCHAR(10),CONVERT(DATE,SUBSTRING(tc.fechaPago,1,10)),103) sFechaPago, " +
                //"(SELECT NUM_STREAM_CODE+'_'+folioAnulacion from tFacturaDirectaCompras_ION where numFactura = tf.noFactura) sDocumento, " +
                //"tp.rfc sRfcProveedor, tp.nomProveedor sProveedor, tf.noFactura sNoFactura, tf.UUID sUuidFactura," +
                //" '$'+CONVERT(varchar(100),CONVERT(MONEY,tf.monto)) sImporte, " +
                //"case when tc.idComitente is not null then (select tcl.nomCliente from tCliente tcl where tcl.rfc =(select rfc from tComitente where idComitente=tc.idComitente)) else (select nomCliente from tCliente where idCliente=tc.idCliente) end sCliente, " +
                //"(SELECT refOperativa FROM tSubReferencia where idSubReferencia=tf.idSubReferencia) sReferencia, " +
                //"(select cuentaGastos from tOrdenVenta where idOrdenVenta = tdov.idDetalleOrden) sCuentaGastos, " +
                //"(select fechaAlta from tOrdenVenta where idOrdenVenta = tdov.idOrdenVenta) sFechaCuentaGastos, " +
                //"CONVERT(VARCHAR(10),CONVERT(DATE,SUBSTRING(tc.fechaTimbrado,1,10)),103) sFechaComplemento, " +
                //"tc.noComplementoPago sFolioComplemento, " +
                //"tc.UUID sUuidComplemento " +
                //"from tComplementoPago tc " +
                //"LEFT JOIN tFactura tf on tf.idComplementoPago = tc.idComplementoPago " +
                //"LEFT JOIN tDetalleOrdenVenta tdov on tdov.idFactura = tf.idFactura " +
                //"INNER JOIN tProveedor tp on tp.idProveedor=tc.idProveedor " +
                //"where tc.idEstatusComplementoPago in (1) " + sCadena;

                // Coloca datos de consulta en Datatable
                if (sCadena != "")
                {
                    sQuery += sCadena;
                }
                objDatos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
            } else {
                sQuery =
                    @"select 
                           
                            CONVERT(VARCHAR(10),CONVERT(DATE,SUBSTRING(tc.fechaPago,1,10)),103) sFechaPago,
                            CONVERT(VARCHAR(10),tlcp.fecha,103) sFechaCarga,
                            cAd.denominacion sAduana,
                            (SELECT TOP 1 NUM_STREAM_CODE+'_'+folioAnulacion from tFacturaDirectaCompras_ION where numFactura = tf.noFactura) sDocumento, 
                            tp.rfc sRfcProveedor,
                            tp.nomProveedor sProveedor,
							 CONVERT(VARCHAR(10),CONVERT(DATE, SUBSTRING(tf.fechaFactura , 1, 10)), 103)  sFechafactura,
                            tf.serie sSerieFactura,
                            tf.noFactura sNoFactura, 
                            tf.UUID sUuidFactura, 
                            CONVERT(varchar(100),CONVERT(MONEY,tf.monto)) sImporte, 
                            case when tc.idComitente is not null then (select top 1 tcl.nomCliente from tCliente tcl where tcl.rfc =
                            (select top 1 rfc from tComitente where idComitente=tc.idComitente)) else (select top 1 nomCliente from tCliente
                            where idCliente=tc.idCliente) end sCliente, 
                            (SELECT refOperativa FROM tSubReferencia where idSubReferencia=tf.idSubReferencia) sReferencia,
                            tf.MetodoPago sMetododePago,
                            (tdov.cuentaGastos) sCuentaGastos,
                            CONVERT(VARCHAR(10), (tdov.fechaAlta),103) sFechaCuentaGastos,
                            CONVERT(VARCHAR(10),CONVERT(DATE,SUBSTRING(tc.fechaTimbrado,1,10)),103) sFechaComplemento, 
                            tc.serie sSerieComplemento,
                            tc.noComplementoPago sFolioComplemento,
                            tc.UUID sUuidComplemento 
                            from tComplementoPago tc 
                            LEFT JOIN tFactura tf on tf.idComplementoPago = tc.idComplementoPago 
                            LEFT JOIN (SELECT  stf.idfactura,MAX(tsr.denominacion)denominacion,MAX(tsr.refOperativa)refOperativa,MAX(tsr.idAduana)idAduana
                                        FROM  tFactura stf 
                            			LEFT JOIN tSubReferencia tsr  ON stf.idSubReferencia=tsr.idSubReferencia
                            			GROUP BY stf.idfactura) cAd ON cAd.idfactura=tf.idFactura
                            LEFT JOIN (SELECT MAX(tdv.idOrdenVenta) idOrdenVenta,
                            			tdv.idFactura,  
                            			max(tov.cuentaGastos) cuentaGastos,
                            			max(tov.fechaAlta) fechaAlta
                            			FROM tDetalleOrdenVenta tdv 
                            			INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdv.idOrdenVenta 
                            			GROUP BY tdv.idFactura) tdov on tdov.idFactura = tf.idFactura 
                            
                            INNER JOIN tProveedor tp on tp.idProveedor=tc.idProveedor 
							LEFT JOIN tCliente tcli on tcli.idCliente=tc.idCliente
                            LEFT JOIN (SELECT        MIN(fecha) AS fecha, idComplementoPago
                               FROM            dbo.tLogComplementoPago
                               WHERE        idEstatusComplementoPago = '1'
                               GROUP BY idComplementoPago) tlcp ON tlcp.idComplementoPago=tc.idComplementoPago
                            
                            where (tf.MetodoPago='PPD'  and tf.idComplementoPago is not null and tc.idEstatusComplementoPago='1') ";

                // "select Distinct CONVERT(VARCHAR(10),CONVERT(DATE,SUBSTRING(tc.fechaPago,1,10)),103) sFechaPago, " +
                //"(SELECT NUM_STREAM_CODE + '_' + folioAnulacion from tFacturaDirectaCompras_ION where numFactura = tf.noFactura) sDocumento,  " +
                //"tp.rfc sRfcProveedor, tp.nomProveedor sProveedor, tf.noFactura sNoFactura, tf.UUID sUuidFactura, '$' + " +
                //"CONVERT(varchar(100), CONVERT(MONEY, tf.monto)) sImporte,  " +
                //"case when tc.idComitente is not null then (select tcl.nomCliente from tCliente tcl where tcl.rfc = (select rfc from tComitente where idComitente = tc.idComitente)) else (select nomCliente from tCliente where idCliente = tc.idCliente) end sCliente , " +
                //"(SELECT refOperativa FROM tSubReferencia where idSubReferencia = tf.idSubReferencia) sReferencia,  " +
                //"(select cuentaGastos from tOrdenVenta where idOrdenVenta = tdov.idDetalleOrden) sCuentaGastos, " +
                //"(select fechaAlta from tOrdenVenta where idOrdenVenta = tdov.idOrdenVenta) sFechaCuentaGastos, " +
                //"CONVERT(VARCHAR(10), CONVERT(DATE, SUBSTRING(tc.fechaTimbrado, 1, 10)), 103) sFechaComplemento,  " +
                //"tc.noComplementoPago sFolioComplemento, " +
                //"tc.UUID sUuidComplemento " +
                //"from tComplementoPago tc " +
                //"LEFT JOIN tFactura tf on tf.idComplementoPago = tc.idComplementoPago " +
                //"LEFT JOIN tDetalleOrdenVenta tdov on tdov.idFactura = tf.idFactura " +
                //"INNER JOIN tProveedor tp on tp.idProveedor = tc.idProveedor " +
                //"where tc.idEstatusComplementoPago in (1) " + sCadena;
                if (sCadena != "")
                {
                    sQuery += sCadena;
                }
                Conexion_Consulta objConexion_Consulta = new Conexion_Consulta();
                objDatos = objConexion_Consulta.ejecutarConsultaRegistroMultiplesData(sQuery);


            }
            // Se obtiene el número de filas que contiene el datable
            numFilas = objDatos.Rows.Count;
            // Llena excel con la información de la vista.
            foreach (DataRow objFila in objDatos.Rows)
            {
                iColumna = 1;
                //iContador = 0;
                foreach (DataColumn objColumn in objDatos.Columns)
                {
                    if (iColumna==11 )
                    {
                        objHojaReporte.Cells[iFila, iColumna].Style.Numberformat.Format = "$#,##0.00";
                       
                        objHojaReporte.Cells[iFila, iColumna].Value =decimal.Parse( objFila[objColumn.ToString()].ToString());
                    }
                    else
                    {
                        objHojaReporte.Cells[iFila, iColumna].Value = objFila[objColumn.ToString()].ToString();
                    }
                   
                    objHojaReporte.Cells[iFila, iColumna].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    // Se incrementan columnas.
                    //iContador++;
                    iColumna++;
                }
                iFila++;
            }
            objReporteExcel.Save();

            this.iResultado = 1;
            this.sMensaje = "Reporte generado correctamente.";
        }
        catch (Exception ex)
        {
            objComplementoPago.iResultado = 0;
            objComplementoPago.sMensaje = ex.Message;
        }
    }

    /// <summary>
    /// Método para crear log carga
    /// </summary>
    /// <param name="objComplementoPago"></param>
    /// <returns></returns>
    public void fn_CrearLogCarga(ComplementoPago objComplementoPago, int iIdUsuario, string sDetalle)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarLogCargaComplemento", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                objConexion.agregarParametroSP("@sDetalle", SqlDbType.VarChar, sDetalle);
                objConexion.agregarParametroSP("@sIdUsuario", SqlDbType.VarChar, iIdUsuario.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@sResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objComplementoPago.iIdCarga = int.Parse(sResOut[1]);
                }
                else
                {
                    //Se retorna el mensaje de error
                    objComplementoPago.iIdCarga = 0;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objComplementoPago.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Metodo para guardar el complemento de pago en una tabla para su carga masiva
    /// </summary>
    /// <param name="objComplementoPago"></param>
    /// <param name="idCarga"></param>
    public void fn_CargaXmlATabla(ComplementoPago objComplementoPago, int idCarga)
    {
        try
        {
            //columnas de la tabla complemento de pago
            string[] arrColumnasComplemento = new string[] {"iIdCliente","rfcCliente","rfcProveedor","iFormaPago","idEstatusComplementoPago",
                                                                "idCarga","sUUID",
                                                                "iNoComplementoPago","fMonto","sFechaPago",
                                                                "sFechaTimbrado","fMoneda","fIva",
                                                                "fRetencion","fSubtotal","fDescuento","sSerie",
                                                                "sFechaEmision","sVersion","sUsoCFDI","iResultadoFacturas","iResultadoProveedor","iResultadoCliente"};

            //columnas de la tabla archivos
            string[] arrColumnasArchivo = new string[] { "nomXml", "nomPdf", "rutaXml",
                                                             "rutaPdf", "cademaXml", "sUuid", "sRutaS3" };

            //columnas de la tabla conceptos
            string[] arrColumnasServicio = new string[] { "cveUnidad","cveProdServ","importe",
                                                              "valorUnitario","descripcion","cantidad","uuid","proveedor","cliente"};

            string[] arrColumnasFactura = new string[] { "idFactura", "sSerie", "fImpPagado", "fImpSaldoAnt", "UUIDCP", "UUID", "fImpSaldoInsoluto", "iNumParcialidad", "sMonedaDR" };

            //string[] arrColumnasFactura = new string[] { "idFactura", "sSerie", "fImpPagado", "fImpSaldoAnt", "noComplementoPago", "UUID" };

            //tabla para guardar los complementos de pago y mandarlos a base de datos
            objComplementoPago.dt_ComplementoXml = new DataTable();
            //tabla para guardar los conceptos y mandarlos a base de datos
            objComplementoPago.dt_ConceptoXml = new DataTable();
            //tabla para guardar las rutas de los archivos
            objComplementoPago.dt_ArchivosComplemento = new DataTable();
            //tabla para guardar las facturas y guardarlas en base de datos
            objComplementoPago.dt_FacturaXml = new DataTable();
            //inatancia clase utilerias
            Utilerias objUtilerias = new Utilerias();
            //se construye la tabla fatura
            objUtilerias.fn_GeneraDataTable(objComplementoPago.dt_ComplementoXml, arrColumnasComplemento);
            //se construye la tabla archivos
            objUtilerias.fn_GeneraDataTable(objComplementoPago.dt_ArchivosComplemento, arrColumnasArchivo);
            //se construye la tabla servicio
            objUtilerias.fn_GeneraDataTable(objComplementoPago.dt_ConceptoXml, arrColumnasServicio);
            //se covierte en INT32 el tipo de dato de la columna "Cantidad"
            objComplementoPago.dt_ConceptoXml.Columns[5].DataType = typeof(decimal);
            //se construye la tabla facturas
            objUtilerias.fn_GeneraDataTable(objComplementoPago.dt_FacturaXml, arrColumnasFactura);

            //verifica la lectura del xml fuera correcta
            if (objComplementoPago.iResultado == 1)
            {
                //guardamos los registros de los archivos
                objComplementoPago.dt_ArchivosComplemento.Rows.Add(objComplementoPago.sNomArchivoXml,
                                                          objComplementoPago.sNomArchivoPdf,
                                                          (objComplementoPago.sCarpeta != "" ? (objComplementoPago.sCarpeta + "\\" + objComplementoPago.sNomArchivoXml) : ""),
                                                          (objComplementoPago.sCarpeta != "" ? (objComplementoPago.sCarpeta + "\\" + objComplementoPago.sNomArchivoPdf) : ""),
                                                          objComplementoPago.sCadenaXml,
                                                          objComplementoPago.sUuid,
                                                          objComplementoPago.sRutaS3);

                //se agrega el complemento de pago a la tabla que se almacenará en base de datos
                objComplementoPago.dt_ComplementoXml.Rows.Add(objComplementoPago.cCliente.iIdCliente,objComplementoPago.cCliente.sRfc,
                    objComplementoPago.cProveedor.sRfc, objComplementoPago.cPago.iFormaDePago, 1, objComplementoPago.iIdCarga,
                    objComplementoPago.sUuid, objComplementoPago.sNoComplementoPago, (objComplementoPago.fMonto == 0 ? objComplementoPago.cPago.fMonto:objComplementoPago.fMonto),
                    objComplementoPago.cPago.sFechaPago, objComplementoPago.sFechaTimbrado,
                    objComplementoPago.cPago.sMoneda, objComplementoPago.fIva,
                    0,objComplementoPago.fSubtotal, 0, objComplementoPago.sSerie,
                    objComplementoPago.sFechaEmision, (objComplementoPago.sversion != null ? objComplementoPago.sversion: ""), objComplementoPago.cCliente.sUsoCFDI,  
                    objComplementoPago.iResultadoFacturas, objComplementoPago.iResultadoProveedor, objComplementoPago.iResultadoCliente);
                
                //verifica si existen servicios
                if (objComplementoPago.lstConcepto.Count() > 0)
                {
                    //se recorre cada uno de los conceptos servicio
                    foreach (Concepto objConcepto in objComplementoPago.lstConcepto)
                    {
                        //se agregan los servicios a la tabla que se almacenará en base de datos
                        objComplementoPago.dt_ConceptoXml.Rows.Add
                            (objConcepto.sClaveUnidad, objConcepto.iClaveProdServ, objConcepto.fImporte, objConcepto.fValorUnitario, objConcepto.sDescripcion,Decimal.Parse( objConcepto.fCantidad.ToString()), objComplementoPago.sUuid, objComplementoPago.cProveedor.sRfc, objComplementoPago.cCliente.sRfc);
                    }
                }
                //Verifica si existen facturas
                if (objComplementoPago.cPago.lDocuementos.Count() > 0)
                {
                    //se recorre cada uno de los conceptos servicio
                    foreach (DocumentoRelacionado objFactura in objComplementoPago.cPago.lDocuementos)
                    {
                        //se agregan los servicios a la tabla que se almacenará en base de datos
                        objComplementoPago.dt_FacturaXml.Rows.Add//objComplementoPago.sUuid--objComplementoPago.sNoComplementoPago
                            (objFactura.sFolio, objFactura.sSerie, objFactura.fImpPagado, objFactura.fImpSaldoAnt, objComplementoPago.sUuid, objFactura.sUuid, objFactura.fImpSaldoInsoluto, objFactura.iNumParcialidad, objFactura.sMonedaDR);
                    }
                }

                objComplementoPago.iResultado = 1;
                objComplementoPago.sMensaje = "Tabla complemento de pago creada correctamente.";
            }
        }//fin try
        catch (Exception ex)
        {
            //error no esperado
            objComplementoPago.iResultado = 0;
            objComplementoPago.sMensaje = "Exception al pasar la información del complemento de pago a la tabla: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método que guardan los complementos de pago en base de datos
    /// </summary>
    /// <param name="objComplementoPago"></param>
    /// <param name="iIdUsuario"></param>
    /// <returns></returns>
    public string fn_GuardarComplementoPagoXml(ComplementoPago objComplementoPago, int iIdUsuario)
    {


        foreach (DataRow row in objComplementoPago.dt_ComplementoXml.Rows)
        {

            foreach (String str in row.ItemArray)
            {
                datosComplementoPago += str.ToString() + ",";
            }

        }
        foreach (DataRow row in objComplementoPago.dt_ArchivosComplemento.Rows)
        {

            foreach (String str in row.ItemArray)
            {
                datosArchivo += str.ToString() + ",";
            }

        }
      
        foreach (DataRow row in objComplementoPago.dt_ConceptoXml.Rows)
        {

            foreach (object str in row.ItemArray)
            {
                datosConcepto += str.ToString() + ",";
            }

        }
        foreach (DataRow row in objComplementoPago.dt_FacturaXml.Rows)
        {

            foreach (String str in row.ItemArray)
            {
                datosFactura += str.ToString() + ",";
            }

        }

        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_GuardarComplementoPagoXml", 0);
            string[] sResOut = new string[2];
            if (sRes == "1")
            {
                try
                {
                    
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSPTabla("@tComplementoPago", objComplementoPago.dt_ComplementoXml);
                    objConexion.agregarParametroSPTabla("@tArchivosComplementoPago", objComplementoPago.dt_ArchivosComplemento);
                    objConexion.agregarParametroSPTabla("@tServicioConceptoComplemento", objComplementoPago.dt_ConceptoXml);
                    objConexion.agregarParametroSPTabla("@tFacturaComplemento", objComplementoPago.dt_FacturaXml);
                    objConexion.agregarParametroSP("@iComitente", SqlDbType.Int, objComplementoPago.iComitente.ToString());
                    objConexion.agregarParametroSP("@iType", SqlDbType.Int, objComplementoPago.iType.ToString());
                    objConexion.agregarParametroSP("@idUsuario", SqlDbType.Int, iIdUsuario.ToString());
                    //objConexion.agregarParametroSP("@sSerie", SqlDbType.VarChar, objComplementoPago.sSerie.ToString());
                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[0] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objComplementoPago.iResultadoInsertComplementoPago = 1;
                        objComplementoPago.iResultado = 1;
                        objComplementoPago.sMensaje = "Complemento de pago guardado con éxito";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objComplementoPago.iResultadoComplementoPago = 0;

                        objComplementoPago.iResultadoInsertComplementoPago = 0;
                        objComplementoPago.iResultado = 0;
                        objComplementoPago.sMensaje = "Error al guardar el complemento de pago: " + sResOut[0].ToString();
                        
                        if (objComplementoPago.sMensaje.Length>990)
                        {
                            objComplementoPago.sMensaje = (objComplementoPago.sMensaje.ToString()).Substring(0, 990);

                        }
                        
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objComplementoPago.iResultado = 0;
                    objComplementoPago.sMensaje = "Excepción al guardar el complemento de pago: " + ex.Message.ToString();
                }
            }
            return sRes;
        }
        catch (Exception ex)
        {
            objComplementoPago.iResultado = 0;
            return ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para guardar los errores al guardar un complemento de pago
    /// </summary>
    /// <param name="objComplementoPago"></param>
    public void fn_CargarTablaLog(ComplementoPago objComplementoPago)
    {
        try
        {
            //columnas de la tabla archivos
            string[] arrColumnasArchivo = new string[] { "nomXml", "nomPdf", "rutaXml", "rutaPdf", "cademaXml", "sUuid","ruta_S3" };
            //tabla para guardar las rutas de los archivos
            objComplementoPago.dt_ArchivosComplemento = new DataTable();
            //inatancia clase utilerias
            Utilerias objUtilerias = new Utilerias();
            //se construye la tabla archivos
            objUtilerias.fn_GeneraDataTable(objComplementoPago.dt_ArchivosComplemento, arrColumnasArchivo);
            //guardamos los registros de los archivos
            objComplementoPago.dt_ArchivosComplemento.Rows.Add(objComplementoPago.sNomArchivoXml,
                                                      objComplementoPago.sNomArchivoPdf,
                                                      (objComplementoPago.sCarpeta != "" ? (objComplementoPago.sCarpeta + "\\" + objComplementoPago.sNomArchivoXml) : ""),
                                                      (objComplementoPago.sCarpeta != "" ? (objComplementoPago.sCarpeta + "\\" + objComplementoPago.sNomArchivoPdf) : ""),
                                                      objComplementoPago.sCadenaXml,
                                                      objComplementoPago.sUuid,
                                                      objComplementoPago.sRutaS3);
            objComplementoPago.iResultado = 1;
            //objComplementoPago.sMensaje = "Tabla log cargada con éxito";
        }//fin try
        catch (Exception ex)
        {
            //error no esperado
            objComplementoPago.iResultado = 0;
            objComplementoPago.sMensaje = "Exception al cargar tabla log";
        }
    }

    /// <summary>
    /// Método para guardar en un log cuando el complemento de pago no se guarda correctamente
    /// </summary>
    /// <param name="objComplementoPago"></param>
    /// <param name="sMensajeError"></param>
    public void fn_GuardarComplementoPagoLog(ComplementoPago objComplementoPago, string sMensajeError)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarComplementoPagoLog", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                if (sMensajeError.Length > 990)
                {
                    sMensajeError = sMensajeError.Substring(0, 990);

                }
                //Se pasan los parametros del SP
                objConexion.agregarParametroSPTabla("@tArchivosComplemento", objComplementoPago.dt_ArchivosComplemento);
                objConexion.agregarParametroSP("@sMensajeError", SqlDbType.VarChar, sMensajeError.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objComplementoPago.iResultado = 1;
                    objComplementoPago.sMensaje = "Log complemento de pago guardado con éxito";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objComplementoPago.iResultado = 0;
                    objComplementoPago.sMensaje = "Error al guardar log complemento de pago: " + sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objComplementoPago.iResultado = 0;
                objComplementoPago.sMensaje = "Excepción al guardar log: " + ex.Message.ToString();
            }
        }
    }

    //Inicio desarrollo por jesus

    /// <summary>
    /// Método para obtener informacion de tarifa
    /// </summary>
    /// <param name="objOrdenPagoCompra"></param>
    public List<ComplementoPago> fn_ObtenerDatosComplemento(ComplementoPago objComplemento)
    {
        //inicia lista
        List<ComplementoPago> lstDatosComplemento = new List<ComplementoPago>();
        //agrega un objeto null en la primer posición 
        lstDatosComplemento.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //arreglo de columnas a consultar
            string[] aColumnas = new string[] { "sIdUsuario", "sFechaEntrada", "sUUID", "sNoComplemento", "sNomCliente", "sNomProveedor", "sFormaPago", "sMonto", "sFechaPago", "sFechaTimbrado", "sSerie" };
            //variable squery
            string sQuery = "SELECT case when tc.UUID is null or tc.UUID = tc.noComplementoPago " +
                " then(SELECT top 1 tu.nomUsuario + ' ' + tu.apPaterno + ' ' + apMaterno FROM tUsuarios tu WHERE tu.idUsuario = (select top 1 idUsuario from " +
                " tLogCargaComplementoPago where fecha = (select top 1 fecha from tLogCargaComplementoPago where idComplementoPago = '" + objComplemento.iIdComplementoPago+"'  order by fecha desc))) " +
                " else (SELECT top 1 tu.nomUsuario + ' ' + tu.apPaterno + ' ' + apMaterno FROM tUsuarios tu WHERE tu.idUsuario = tca.idUsuario)end AS sUsuario, " +
                " (select top 1 CONVERT(VARCHAR(10), tll.fecha, 103) from tLogCargaComplementoPago tll inner join tArchivosComplementoPago taa on taa.idArchivosComplementoPago = tll.idArchivosComplementoPago where taa.idComplementoPago = '" + objComplemento.iIdComplementoPago + "' ) as sFechaEntrada, " +
                " tc.UUID AS sUUID,tc.noComplementoPago AS sNoComplemento, " +
                " case when tc.idComitente is not null then(select top 1 tcl.nomCliente from tCliente tcl where tcl.rfc = (select top 1 rfc from tComitente where idComitente = tc.idComitente)) else (select top 1 nomCliente from tCliente where idCliente = tc.idCliente) end AS sNomCliente, " +
                " (select top 1 tp.nomProveedor from tProveedor tp where tc.idProveedor = tp.idProveedor) AS sNomProveedor ," +
                " (select top 1 ta.conceptoTipoPago from cTipoPago ta where ta.idTipoPago = tc.idTipoPago) AS sFormaPago , " +
                " '$' + CONVERT(VARCHAR(10),Cast(tc.monto as decimal(10,2)))  AS sMonto, " +
                " CONVERT(VARCHAR(10), CONVERT(DATE, SUBSTRING(tc.fechaPago, 1, 10)), 103) AS sFechaPago, " +
                " CONVERT(VARCHAR(10),CONVERT(DATE,SUBSTRING(tc.fechaTimbrado,1,10)),103) AS sFechaTimbrado, " +
                " tc.serie AS sSerie " +
                " FROM    tComplementoPago tc " +
                " left join tCarga tca ON tc.idCarga = tca.idCarga " +
                " where tc.idComplementoPago = '" + objComplemento.iIdComplementoPago + "'; ";
            //"SELECT case when tc.UUID is null or tc.UUID = tc.noComplementoPago " +
            //"then (SELECT tu.nomUsuario + ' ' + tu.apPaterno + ' ' + apMaterno FROM tUsuarios tu WHERE tu.idUsuario = ( select idUsuario from tLogCargaComplementoPago where		fecha = (select top 1 fecha from tLogCargaComplementoPago where idComplementoPago = " + objComplemento.iIdComplementoPago + "  order by fecha desc))) " +
            //"else (SELECT tu.nomUsuario + ' ' + tu.apPaterno + ' ' + apMaterno FROM tUsuarios tu WHERE tu.idUsuario=tca.idUsuario)end AS sUsuario, " +
            //"(select top 1 CONVERT(VARCHAR(10),fecha,103) from tLogCargaComplementoPago where idComplementoPago=" + objComplemento.iIdComplementoPago + " order by fecha desc) as sFechaEntrada, tc.UUID AS sUUID,tc.noComplementoPago AS sNoComplemento,case when tc.idComitente is not null then (select tcl.nomCliente from tCliente tcl where tcl.rfc =(select rfc from tComitente where idComitente=tc.idComitente)) else (select nomCliente from tCliente where idCliente=tc.idCliente) end AS sNomCliente,(select tp.nomProveedor from tProveedor tp where tc.idProveedor=tp.idProveedor) AS sNomProveedor,(select ta.conceptoTipoPago	from cTipoPago ta where ta.idTipoPago=tc.idTipoPago) AS sFormaPago,'$'+CONVERT(VARCHAR(10),tc.monto) AS sMonto,CONVERT(VARCHAR(10),CONVERT(DATE,SUBSTRING(tc.fechaPago,1,10)),103) AS sFechaPago,CONVERT(VARCHAR(10),CONVERT(DATE,SUBSTRING(tc.fechaTimbrado,1,10)),103) AS sFechaTimbrado FROM	tComplementoPago tc left join tCarga tca ON tc.idCarga = tca.idCarga  where tc.idComplementoPago=" + objComplemento.iIdComplementoPago;
            //llena lista
            string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<ComplementoPago>(sQuery, aColumnas, lstDatosComplemento);
            //valida si la consulta se realiza correctamente
            if (sRespuesta == "1")
            {
                //asigna respuesta
                objComplemento.iResultado = 1;
                objComplemento.sMensaje = "Consultado correctamente";
                //agrega objeto a la lista 
                lstDatosComplemento[0] = objComplemento;
            }
            else
            {
                //asigna respuesta
                objComplemento.iResultado = 0;
                objComplemento.sMensaje = sRespuesta;
                //agrega objeto a la lista 
                lstDatosComplemento[0] = objComplemento;
            }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objComplemento.iResultado = 0;
            objComplemento.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lstDatosComplemento[0] = objComplemento;
        }
        return lstDatosComplemento;
    }
           
    /// <summary>
    /// Método para obtener los archivos dentro de una carpeta
    /// </summary>
    /// <param name="lstArchivoComplementoPago"></param>
    /// <param name="sRuta"></param>
    /// <returns></returns>
    public string fn_ObtenerListaArchivos(List<ArchivoFactura> lstArchivoComplementoPago, string sRuta)
    {
        try
        {
            //Descomprime todos los zip que puedan existir
            string sRes = fn_DescomprimeComplementos(sRuta);
            //valida que se descomprimieran correctamente los archivos zip
            if (sRes == "1")
            {
                //Obtener la lista de complementos pdf 
                sRes = fn_ListarArchivosPdf(lstArchivoComplementoPago, sRuta);
                //valida que se listaran correctamente los archivos pdf
                if (sRes == "1")
                {
                    //Obtener la lista de complementos xml
                    sRes = fn_ListarArchivosXml(lstArchivoComplementoPago, sRuta);
                }
            }
            return sRes;
        }
        catch (Exception ex)
        {
            return "Exception al obtener la lista de archivos a procesar: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para descomprimir recursivamente los zip dentro de un directorio 
    /// </summary>
    /// <param name="ruta"></param>
    /// <returns></returns>
    private string fn_DescomprimeComplementos(string ruta)
    {
        try
        {
            DirectoryInfo objDir = new DirectoryInfo(ruta);
            //se descomprimen todos los zip que existan en los subdirectorios
            foreach (var objFile in objDir.GetFiles("*", SearchOption.AllDirectories))
            {
                if (System.IO.Path.GetExtension(objFile.Name).ToLower() == ".zip" ||
                    System.IO.Path.GetExtension(objFile.Name).ToLower() == ".rar")
                {
                    //Descomprime archivo zip
                    ArchivoZip obj = new ArchivoZip();
                    obj.fn_DescromprimirZip(objFile.DirectoryName + "\\" + objFile.Name,
                                         objFile.DirectoryName + "\\" + System.IO.Path.GetFileNameWithoutExtension(objFile.Name));
                    //realiza proceso de busqueda de archivos
                    fn_DescomprimeComplementos(objFile.DirectoryName + "\\" + System.IO.Path.GetFileNameWithoutExtension(objFile.Name));
                }
            }
            return "1";
        }
        catch (Exception ex)
        {
            //se controla que no se detenga la aplicación
            return "Error al descomprimir el zip: " + ex.Message.ToString();
        }
    }
    
    /// <summary>
    /// Método para listar los complementos pdf
    /// </summary>
    /// <param name="lstArchivoComplementoPago"></param>
    /// <param name="ruta"></param>
    /// <returns></returns>
    private string fn_ListarArchivosPdf(List<ArchivoFactura> lstArchivoComplementoPago, string ruta)
    {
        try
        {
            DirectoryInfo objDir = new DirectoryInfo(ruta);
            //se procesan todos los archivos pdf
            foreach (var objFile in objDir.GetFiles("*", SearchOption.AllDirectories))
            {
                //si el archivo es pdf
                if (System.IO.Path.GetExtension(objFile.Name).ToLower() == ".pdf")
                {
                    //valida que el mismo archivo no se carge más de una vez
                    var validacion = (from archivo in lstArchivoComplementoPago
                                      where archivo.sCarpeta == System.IO.Path.GetFileNameWithoutExtension(objFile.Name) &&
                                          archivo.sNomArchivoPdf == objFile.Name
                                      select archivo).FirstOrDefault();

                    if (validacion == null)
                    {
                        //obtenemos el nombre de la carpeta que contiene el complemento
                        string[] arrRuta = objFile.FullName.Split('\\');
                        string sCarpetaCont = arrRuta[arrRuta.Length - 2];

                        //se crea una instancia para guardar la información del pdf
                        ArchivoFactura objArchivoComplementoPago = new ArchivoFactura();
                        objArchivoComplementoPago.sCarpetaCont = sCarpetaCont;
                        objArchivoComplementoPago.sCarpeta = System.IO.Path.GetFileNameWithoutExtension(objFile.Name);
                        objArchivoComplementoPago.sNomArchivoPdf = objFile.Name;
                        objArchivoComplementoPago.sRutaProyecto = objFile.DirectoryName;
                        //se agrega el objeto complemento a la lista
                        lstArchivoComplementoPago.Add(objArchivoComplementoPago);
                    }
                }
            }
            return "1";
        }
        catch (Exception ex)
        {
            //Exception no controlada al lista el archivo pdf
            return "Exception al listar los complementos pdf: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para listar los complementos xml
    /// </summary>
    /// <param name="lstArchivoComplementoPago"></param>
    /// <param name="ruta"></param>
    /// <returns></returns>
    private string fn_ListarArchivosXml(List<ArchivoFactura> lstArchivoComplementoPago, string ruta)
    {
        try
        {
            DirectoryInfo objDir = new DirectoryInfo(ruta);
            //se procesan todos los archivos xml
            foreach (var objFile in objDir.GetFiles("*", SearchOption.AllDirectories))
            {
                //revisa si es un archivo xml
                if (System.IO.Path.GetExtension(objFile.Name).ToLower() == ".xml")
                {
                    //valida que el mismo archivo no se carge más de una vez
                    var validacion = (from archivo in lstArchivoComplementoPago
                                      where archivo.sCarpeta == System.IO.Path.GetFileNameWithoutExtension(objFile.Name) &&
                                          archivo.sNomArchivoXml == objFile.Name
                                      select archivo).FirstOrDefault();
                    if (validacion == null)
                    {
                        //buscamos si ya se guardo un pdf con el mismo nombre
                        ArchivoFactura objArchivoComplementoPago = (from archivo in lstArchivoComplementoPago
                                                                    where archivo.sCarpeta ==
                                                                          System.IO.Path.GetFileNameWithoutExtension(objFile.Name) &&
                                                                          System.IO.Path.GetFileNameWithoutExtension(archivo.sNomArchivoPdf) ==
                                                                          System.IO.Path.GetFileNameWithoutExtension(objFile.Name)
                                                                    select archivo).FirstOrDefault();
                        //si no se guardó un pdf con el mismo nombre
                        if (objArchivoComplementoPago == null)
                        {
                            //obtenemos el nombre de la carpeta que contiene el complemento
                            string[] arrRuta = objFile.FullName.Split('\\');
                            string sCarpetaCont = arrRuta[arrRuta.Length - 2];

                            //se guarda el xml sin archivo pdf
                            objArchivoComplementoPago = new ArchivoFactura();
                            objArchivoComplementoPago.sCarpetaCont = sCarpetaCont;
                            objArchivoComplementoPago.sCarpeta = System.IO.Path.GetFileNameWithoutExtension(objFile.Name);
                            objArchivoComplementoPago.sRutaXml = objFile.DirectoryName + "\\" + objFile.Name;
                            objArchivoComplementoPago.sNomArchivoXml = objFile.Name;
                            objArchivoComplementoPago.sRutaProyecto = objFile.DirectoryName;
                            lstArchivoComplementoPago.Add(objArchivoComplementoPago);
                            // }
                        }
                        else
                        {
                            //si ya se habia procesado el pdf se actualizan los atributos xml
                            objArchivoComplementoPago.sRutaXml = objFile.DirectoryName + "\\" + objFile.Name;
                            objArchivoComplementoPago.sNomArchivoXml = objFile.Name;
                        }
                    }
                }
            }
            return "1";
        }
        catch (Exception ex)
        {
            //Exception no controlada al listar el archivo xml
            return "Exception al listar los complementos xml: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método que valida que se puedan cargar los complementos descargados por correo
    /// </summary>
    /// <param name="objComplementoPago"></param>
    /// <returns></returns>
    public string fn_ValidarComplementoCorreo(ComplementoPago objComplementoPago)
    {
        string alertCorrecto = "style='color: #3c763d; background-color: #dff0d8; border-color: #d6e9c6;'";
        string alertError = "style='color: #8a6d3b;background-color: #fcf8e3;border-color: #faebcc;'";
        string alertCorrecto2 = "style='color: #3c763d; background-color: #dff0d8; border-color: #d6e9c6;width:50%;'";
        //string alertError2 = "style='color: #8a6d3b;background-color: #fcf8e3;border-color: #faebcc;width:50%;'";
        string rfcProveedor = "";
        string rfcCliente = "";

        //inicia tabla
        string tabla = "";
        //abre un renglon
        tabla += "<tr>";
        //primera celda
        string sDatosGeneral;
        try
        {
            rfcProveedor = (objComplementoPago.cProveedor.sNomProveedor != "" ? objComplementoPago.cProveedor.sNomProveedor : "No se puede leer.") + "</br> " +
               "RFC: " + (objComplementoPago.cProveedor.sRfc != "" ? objComplementoPago.cProveedor.sRfc : "No se puede leer.");
            rfcCliente = (objComplementoPago.cCliente.sNomCliente != "" ? objComplementoPago.cCliente.sNomCliente : "No se puede leer.") + "</br> " +
                "RFC: " + (objComplementoPago.cCliente.sRfc != "" ? objComplementoPago.cCliente.sRfc : "No se puede leer.");

        }
        catch
        {
            objComplementoPago.cProveedor = new Proveedor() { sRfc = "No se puede leer...", sNomProveedor = "No se puede leer..." };
            objComplementoPago.cCliente = new Cliente() { sRfc = "No se puede leer...", sNomCliente = "No se puede leer..." };

            rfcProveedor = (objComplementoPago.cProveedor.sNomProveedor != "" ? objComplementoPago.cProveedor.sNomProveedor : "No se puede leer.") + "</br> " +
            "RFC: " + (objComplementoPago.cProveedor.sRfc != "" ? objComplementoPago.cProveedor.sRfc : "No se puede leer.");
            rfcCliente = (objComplementoPago.cCliente.sNomCliente != "" ? objComplementoPago.cCliente.sNomCliente : "No se puede leer.") + "</br> " +
                "RFC: " + (objComplementoPago.cCliente.sRfc != "" ? objComplementoPago.cCliente.sRfc : "No se puede leer.");

        }
        try
        {
            
                sDatosGeneral =
                     "<th " + alertCorrecto + ">" +
                     "<label>NoComplementoPago: </label>" + (objComplementoPago.sNoComplementoPago != null && objComplementoPago.sNoComplementoPago != "" ? objComplementoPago.sNoComplementoPago : "") + "<br />" +
                     "<label>UUID: </label>" + (objComplementoPago.sUuid != null && objComplementoPago.sUuid != "" ? objComplementoPago.sUuid : "") + "<br />" +
                     "<label>Monto: </label>$" + (objComplementoPago.cPago.fMonto != null ? objComplementoPago.cPago.fMonto : 0) + "<br />" +
                     "<label>Moneda: </label>" + (objComplementoPago.cPago.sMoneda != null && objComplementoPago.cPago.sMoneda != "" ? objComplementoPago.cPago.sMoneda : "") +
                     "</th>";
            
            
        }
        catch
        {
            objComplementoPago.cPago = new Pago() { fMonto = 0, sMoneda = "No se puede leer..." };
            
                sDatosGeneral =
                    "<th " + alertCorrecto + ">" +
                    "<label>NoComplementoPago: </label>" + (objComplementoPago.sNoComplementoPago != null && objComplementoPago.sNoComplementoPago != "" ? objComplementoPago.sNoComplementoPago : "") + "<br />" +
                    "<label>UUID: </label>" + (objComplementoPago.sUuid != null && objComplementoPago.sUuid != "" ? objComplementoPago.sUuid : "") + "<br />" +
                    "<label>Monto: </label>$" + (objComplementoPago.cPago.fMonto != null ? objComplementoPago.cPago.fMonto : 0) + "<br />" +
                    "<label>Moneda: </label>" + (objComplementoPago.cPago.sMoneda != null && objComplementoPago.cPago.sMoneda != "" ? objComplementoPago.cPago.sMoneda : "") +
                    "</th>";
            
           
        }
        tabla += sDatosGeneral;

        //valida que se se cargara xml y pdf para el complemento
        if (objComplementoPago.iResultadoArchivo != 0)
        {
            //validar que el complemento no este cargado
            if (objComplementoPago.iResultadoComplementoPago != 0)
            {
                //validar que las facturas se encuentren en el sistema
                if (objComplementoPago.iResultadoFacturas != 0)
                {
                    //validamos que el cliente y el proveedor sea correcto
                    if (objComplementoPago.iResultadoProveedor == 0 || objComplementoPago.iResultadoCliente == 0)
                    {
                        //segunda celda
                        tabla += "<th " + (objComplementoPago.iResultadoCliente == 1 ? alertCorrecto : alertError) + ">" + objComplementoPago.sMensajeClienteHtml + "</th>";
                        //tercera celda
                        tabla += "<th " + (objComplementoPago.iResultadoProveedor == 1 ? alertCorrecto : alertError) + ">" + objComplementoPago.sMensajeProveedorHtml + "</th>";
                        //manda estatus indicando que no se puede cargar al sistema
                        tabla += "<th " + alertError + ">No Cargado</th>";
                    }
                    else
                    {
                        //segunda celda
                        tabla += (objComplementoPago.iResultadoCliente == 1 ? "<th " + alertCorrecto + ">" + objComplementoPago.sMensajeClienteHtml + "</th>" : "<th " + alertError + ">" + objComplementoPago.sMensajeClienteHtml + "</th>");
                        //tercera celda
                        tabla += "<th " + alertCorrecto + ">" + objComplementoPago.sMensajeProveedorHtml + "</th>";
                        //manda estatus indicando que se puede cargar al sistema
                        tabla += "<th " + alertCorrecto + ">Cargado</th>";
                    }
                }
                else
                {
                  
                    tabla += "<th " + alertCorrecto + "> " + rfcCliente + " </th>" + "<th " + alertCorrecto + "> " + rfcProveedor + " </th>";
                    //manda estatus indicando que no se puede cargar al sistema
                    tabla += "<th><table><tr> <th " + alertError + "> No Cargado</th></tr> <tr><th " + alertError + ">" +
                        (objComplementoPago.sMensajeFacturasHtml != "" || objComplementoPago.sMensajeFacturasHtml != null ? objComplementoPago.sMensajeFacturasHtml : "No se puede leer") + "</th> </tr> </table>" +
                        "</th>";
                }
            }
            else
            {
               
                tabla += "<th " + alertCorrecto + "> " + rfcCliente + " </th>" + "<th " + alertCorrecto + "> " + rfcProveedor + " </th>";
                //manda estatus indicando que no se puede cargar al sistema
                tabla += "<th><table><tr> <th " + alertError + "> No Cargado</th></tr> <tr><th " + alertError + ">" +
                    (objComplementoPago.sMensajeComplementoPagoHtml != "" || objComplementoPago.sMensajeComplementoPagoHtml != null ? objComplementoPago.sMensajeComplementoPagoHtml : "No se puede leer") + "</th> </tr> </table>" +
                    "</th>";
            }
        }
        else
        {
           
            tabla += "<th> " + rfcCliente + " </th>" + "<th " + alertCorrecto + "> " + rfcProveedor + " </th>";
            //manda estatus indicando que no se puede cargar al sistema
            tabla += "<th " + alertError + "><table><tr> <th " + alertError + "> No Cargado</th></tr> <tr><th " + alertError + ">" +
                (objComplementoPago.sMensajeArchivoHtml != "" || objComplementoPago.sMensajeArchivoHtml != null ? objComplementoPago.sMensajeArchivoHtml : "No se puede leer") + "</th> </tr> </table>" +
                "</th>";
        }
        //cierra el renglon
        tabla += "</tr>";
        //regresar tabla
        return tabla;
    }
    
    /// <summary>
    /// Método que valida que se puedan cargar las facturas de un zip
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <returns></returns>
    public string fn_ValidarComplementoPagoZip(ComplementoPago objComplementoPago)
    {
        string sIcinoExito = "fa fa-check-circle fa-green-sm";
        string sIcinoError = "fa fa-exclamation-triangle fa-yellow-sm";
        string sDiv = "", sIcon = "";

        //valida que los nombres de los archivos coincida
        if (objComplementoPago.iResultadoArchivo != 0)
        {
            //validar que la factura no este cargada
            if (objComplementoPago.iResultadoComplementoPago != 0)
            {
                //valida que las fcaturas esten cargadas en el sistema
                if (objComplementoPago.iResultadoFacturas != 0)
                {

                    //valida cliente y proveedor de la factura
                    if (objComplementoPago.iResultadoCliente != 0 && objComplementoPago.iResultadoProveedor != 0)
                    {
                        sIcon = sIcinoExito;
                        sDiv = "<div>" +
                        "<div class=\"text-center\">" +
                        "<span data-toggle=\"modal\" data-target=\"#dialogConfirmaCargaMultipleZIP\" " +
                        "class=\"" + sIcinoExito + "\" onclick=\"javascript:fn_ObtenerDatosComplementoPagoMultipleZip(" +
                                                                                                    "'" + (objComplementoPago.sMensajeFacturasHtml != null && objComplementoPago.sMensajeFacturasHtml != "" ? objComplementoPago.sMensajeFacturasHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago "'" + (objComplementoPago.sMensajeArchivoHtml != null ? objComplementoPago.sMensajeArchivoHtml.Replace("\"", "!") : "") + "'," +//mensaje proveedo
                                                                                                    "'" + (objComplementoPago.sMensajeArchivoHtml != null && objComplementoPago.sMensajeArchivoHtml != "" ? objComplementoPago.sMensajeArchivoHtml : "").Replace("\"", "!") + "'," +//mensaje proveedo
                                                                                                    "'" + (objComplementoPago.sMensajeComplementoPagoHtml != null && objComplementoPago.sMensajeComplementoPagoHtml != "" ? objComplementoPago.sMensajeComplementoPagoHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago
                                                                                                    "'" + (objComplementoPago.sMensajeClienteHtml != null && objComplementoPago.sMensajeClienteHtml != "" ? objComplementoPago.sMensajeClienteHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago
                                                                                                    "'" + (objComplementoPago.sMensajeProveedorHtml != null && objComplementoPago.sMensajeProveedorHtml != "" ? objComplementoPago.sMensajeProveedorHtml : "").Replace("\"", "!") + "'," +//mensaje proveedo
                                                                                                    "'" + (objComplementoPago.sUuid != null && objComplementoPago.sUuid != "" ? objComplementoPago.sUuid : "") + "'," +//mensaje uuid
                                                                                                    "'" + (objComplementoPago.sNoComplementoPago != null && objComplementoPago.sNoComplementoPago != "No se pudo leer..." ? objComplementoPago.sNoComplementoPago : "") + "'," +//mensaje nocomplementopago
                                                                                                    "'" + (objComplementoPago.cPago.fMonto != null ? objComplementoPago.cPago.fMonto : 0) + "'," +//mensaje monto
                                                                                                    "'" + (objComplementoPago.cPago.sMoneda != null && objComplementoPago.cPago.sMoneda != "" ? objComplementoPago.cPago.sMoneda : "No se pudo leer...") + "');\"></span>" +
                        "</div>" +
                        "</div>";
                    }
                    else
                    {
                        //valida si existe alguna alerta
                        sIcon = sIcinoError;

                        sDiv = "<div>" +
                            "<div class=\"text-center\">" +
                                "<span data-toggle=\"modal\" data-target=\"#dialogConfirmaCargaMultipleZIP\" " +
                                "class=\"" + sIcinoError + "\" onclick=\"javascript:fn_ObtenerDatosComplementoPagoMultipleZip(" +
                                                                                                            "'" + (objComplementoPago.sMensajeFacturasHtml != null && objComplementoPago.sMensajeFacturasHtml != "" ? objComplementoPago.sMensajeFacturasHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago "'" + (objComplementoPago.sMensajeArchivoHtml != null ? objComplementoPago.sMensajeArchivoHtml.Replace("\"", "!") : "") + "'," +//mensaje proveedo
                                                                                                            "'" + (objComplementoPago.sMensajeArchivoHtml != null && objComplementoPago.sMensajeArchivoHtml != "" ? objComplementoPago.sMensajeArchivoHtml : "").Replace("\"", "!") + "'," +//mensaje proveedo
                                                                                                            "'" + (objComplementoPago.sMensajeComplementoPagoHtml != null && objComplementoPago.sMensajeComplementoPagoHtml != "" ? "" : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago
                                                                                                            "'" + (objComplementoPago.sMensajeClienteHtml != null && objComplementoPago.sMensajeClienteHtml != "" ? objComplementoPago.sMensajeClienteHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago
                                                                                                            "'" + (objComplementoPago.sMensajeProveedorHtml != null && objComplementoPago.sMensajeProveedorHtml != "" ? objComplementoPago.sMensajeProveedorHtml : "").Replace("\"", "!") + "'," +//mensaje proveedo
                                                                                                            "'" + (objComplementoPago.sUuid != null && objComplementoPago.sUuid != "" ? objComplementoPago.sUuid : "") + "'," +//mensaje uuid
                                                                                                            "'" + (objComplementoPago.sNoComplementoPago != null && objComplementoPago.sNoComplementoPago != "No se pudo leer..." ? objComplementoPago.sNoComplementoPago : "") + "'," +//mensaje nocomplementopago
                                                                                                            "'" + (objComplementoPago.cPago.fMonto != null ? objComplementoPago.cPago.fMonto : 0) + "'," +//mensaje monto
                                                                                                            "'" + (objComplementoPago.cPago.sMoneda != null && objComplementoPago.cPago.sMoneda != "" ? objComplementoPago.cPago.sMoneda : "No se pudo leer...") + "');\"></span>" +
                                "</div>" +
                              "</div>";
                    }
                    //sDiv = "<div>" +
                    //    "<div class=\"text-center\">" +
                    //        "<span data-toggle=\"modal\" data-target=\"#dialogConfirmaCargaMultipleZIP\" " +
                    //        "class=\"" + sIcinoExito + "\" onclick=\"javascript:fn_ObtenerDatosComplementoPagoMultipleZip(" +
                    //                                                                                    "'" + (objComplementoPago.sMensajeFacturasHtml != null && objComplementoPago.sMensajeFacturasHtml != "" ? objComplementoPago.sMensajeFacturasHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago "'" + (objComplementoPago.sMensajeArchivoHtml != null ? objComplementoPago.sMensajeArchivoHtml.Replace("\"", "!") : "") + "'," +//mensaje proveedo
                    //                                                                                    "'" + (objComplementoPago.sMensajeArchivoHtml != null && objComplementoPago.sMensajeArchivoHtml != "" ? objComplementoPago.sMensajeArchivoHtml : "").Replace("\"", "!") + "'," +//mensaje proveedo
                    //                                                                                    "'" + (objComplementoPago.sMensajeComplementoPagoHtml != null && objComplementoPago.sMensajeComplementoPagoHtml != "" ? objComplementoPago.sMensajeComplementoPagoHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago
                    //                                                                                    "'" + (objComplementoPago.sMensajeClienteHtml != null && objComplementoPago.sMensajeClienteHtml != "" ? objComplementoPago.sMensajeClienteHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago
                    //                                                                                    "'" + (objComplementoPago.sMensajeProveedorHtml != null && objComplementoPago.sMensajeProveedorHtml != "" ? objComplementoPago.sMensajeProveedorHtml : "").Replace("\"", "!") + "'," +//mensaje proveedo
                    //                                                                                    "'" + (objComplementoPago.sUuid != null && objComplementoPago.sUuid != "" ? objComplementoPago.sUuid : "") + "'," +//mensaje uuid
                    //                                                                                    "'" + (objComplementoPago.sNoComplementoPago != null && objComplementoPago.sNoComplementoPago != "No se pudo leer..." ? objComplementoPago.sNoComplementoPago : "") + "'," +//mensaje nocomplementopago
                    //                                                                                    "'" + (objComplementoPago.cPago.fMonto != null ? objComplementoPago.cPago.fMonto : 0) + "'," +//mensaje monto
                    //                                                                                    "'" + (objComplementoPago.cPago.sMoneda != null && objComplementoPago.cPago.sMoneda != "" ? objComplementoPago.cPago.sMoneda : "No se pudo leer...") + "');\"></span>" +
                    //        "</div>" +
                    //      "</div>";
                }
                else
                {
                    sDiv = "<div>" +
                            "<div class=\"text-center\">" +
                                "<span data-toggle=\"modal\" data-target=\"#dialogConfirmaCargaMultipleZIP\" " +
                                "class=\"" + sIcinoError + "\" onclick=\"javascript:fn_ObtenerDatosComplementoPagoMultipleZip(" +
                                                                                                            "'" + (objComplementoPago.sMensajeFacturasHtml != null && objComplementoPago.sMensajeFacturasHtml != "" ? objComplementoPago.sMensajeFacturasHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago "'" + (objComplementoPago.sMensajeArchivoHtml != null ? objComplementoPago.sMensajeArchivoHtml.Replace("\"", "!") : "") + "'," +//mensaje proveedo
                                                                                                            "'" + (objComplementoPago.sMensajeArchivoHtml != null && objComplementoPago.sMensajeArchivoHtml != "" ? objComplementoPago.sMensajeArchivoHtml : "").Replace("\"", "!") + "'," +//mensaje proveedo
                                                                                                            "'" + (objComplementoPago.sMensajeComplementoPagoHtml != null && objComplementoPago.sMensajeComplementoPagoHtml != "" ? "" : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago
                                                                                                            "'" + (objComplementoPago.sMensajeClienteHtml != null && objComplementoPago.sMensajeClienteHtml != "" ? objComplementoPago.sMensajeClienteHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago
                                                                                                            "'" + (objComplementoPago.sMensajeProveedorHtml != null && objComplementoPago.sMensajeProveedorHtml != "" ? objComplementoPago.sMensajeProveedorHtml : "").Replace("\"", "!") + "'," +//mensaje proveedo
                                                                                                            "'" + (objComplementoPago.sUuid != null && objComplementoPago.sUuid != "" ? objComplementoPago.sUuid : "") + "'," +//mensaje uuid
                                                                                                            "'" + (objComplementoPago.sNoComplementoPago != null && objComplementoPago.sNoComplementoPago != "No se pudo leer..." ? objComplementoPago.sNoComplementoPago : "") + "'," +//mensaje nocomplementopago
                                                                                                            "'" + (objComplementoPago.cPago.fMonto != null ? objComplementoPago.cPago.fMonto : 0) + "'," +//mensaje monto
                                                                                                            "'" + (objComplementoPago.cPago.sMoneda != null && objComplementoPago.cPago.sMoneda != "" ? objComplementoPago.cPago.sMoneda : "No se pudo leer...") + "');\"></span>" +
                                "</div>" +
                              "</div>";
                }
            }
            else
            {
                sDiv = "<div>" +
                        "<div class=\"text-center\">" +
                            "<span data-toggle=\"modal\" data-target=\"#dialogConfirmaCargaMultipleZIP\" " +
                            "class=\"" + sIcinoError + "\" onclick=\"javascript:fn_ObtenerDatosComplementoPagoMultipleZip(" +
                                                                                                        "'" + (objComplementoPago.sMensajeFacturasHtml != null && objComplementoPago.sMensajeFacturasHtml != "" ? objComplementoPago.sMensajeFacturasHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago "'" + (objComplementoPago.sMensajeArchivoHtml != null ? objComplementoPago.sMensajeArchivoHtml.Replace("\"", "!") : "") + "'," +//mensaje proveedo
                                                                                                        "'" + (objComplementoPago.sMensajeArchivoHtml != null && objComplementoPago.sMensajeArchivoHtml != "" ? objComplementoPago.sMensajeArchivoHtml : "").Replace("\"", "!") + "'," +//mensaje proveedo
                                                                                                        "'" + (objComplementoPago.sMensajeComplementoPagoHtml != null && objComplementoPago.sMensajeComplementoPagoHtml != "" ? objComplementoPago.sMensajeComplementoPagoHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago
                                                                                                        "'" + (objComplementoPago.sMensajeClienteHtml != null && objComplementoPago.sMensajeClienteHtml != "" ? objComplementoPago.sMensajeClienteHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago
                                                                                                        "'" + (objComplementoPago.sMensajeProveedorHtml != null && objComplementoPago.sMensajeProveedorHtml != "" ? objComplementoPago.sMensajeProveedorHtml : "").Replace("\"", "!") + "'," +//mensaje proveedo
                                                                                                        "'" + (objComplementoPago.sUuid != null && objComplementoPago.sUuid != "" ? objComplementoPago.sUuid : "") + "'," +//mensaje uuid
                                                                                                        "'" + (objComplementoPago.sNoComplementoPago != null && objComplementoPago.sNoComplementoPago != "No se pudo leer..." ? objComplementoPago.sNoComplementoPago : "") + "'," +//mensaje nocomplementopago
                                                                                                        "'" + (objComplementoPago.cPago.fMonto != null ? objComplementoPago.cPago.fMonto : 0) + "'," +//mensaje monto
                                                                                                        "'" + (objComplementoPago.cPago.sMoneda != null && objComplementoPago.cPago.sMoneda != "" ? objComplementoPago.cPago.sMoneda : "No se pudo leer...") + "');\"></span>" +
                            "</div>" +
                          "</div>";
            }
        }
        else
        {

            objComplementoPago.cPago= new Pago() { fMonto=0,sMoneda= "No se pudo leer..." };

            sDiv = "<div>" +
                    "<div class=\"text-center\">" +
                        "<span data-toggle=\"modal\" data-target=\"#dialogConfirmaCargaMultipleZIP\" " +
                        "class=\"" + sIcinoError + "\" onclick=\"javascript:fn_ObtenerDatosComplementoPagoMultipleZip(" +
                                                                                                    "'" + (objComplementoPago.sMensajeFacturasHtml != null && objComplementoPago.sMensajeFacturasHtml != "" ? objComplementoPago.sMensajeFacturasHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago "'" + (objComplementoPago.sMensajeArchivoHtml != null ? objComplementoPago.sMensajeArchivoHtml.Replace("\"", "!") : "") + "'," +//mensaje proveedo
                                                                                                    "'" + (objComplementoPago.sMensajeArchivoHtml != null && objComplementoPago.sMensajeArchivoHtml != "" ? objComplementoPago.sMensajeArchivoHtml : "").Replace("\"", "!") + "'," +//mensaje proveedo
                                                                                                    "'" + (objComplementoPago.sMensajeComplementoPagoHtml != null && objComplementoPago.sMensajeComplementoPagoHtml != "" ? objComplementoPago.sMensajeComplementoPagoHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago
                                                                                                    "'" + (objComplementoPago.sMensajeClienteHtml != null && objComplementoPago.sMensajeClienteHtml != "" ? objComplementoPago.sMensajeClienteHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago
                                                                                                    "'" + (objComplementoPago.sMensajeProveedorHtml != null && objComplementoPago.sMensajeProveedorHtml != "" ? objComplementoPago.sMensajeProveedorHtml : "").Replace("\"", "!") + "'," +//mensaje proveedo
                                                                                                    "'" + (objComplementoPago.sUuid != null && objComplementoPago.sUuid != "" ? objComplementoPago.sUuid : "") + "'," +//mensaje uuid
                                                                                                    "'" + (objComplementoPago.sNoComplementoPago != null && objComplementoPago.sNoComplementoPago != "No se pudo leer..." ? objComplementoPago.sNoComplementoPago : "") + "'," +//mensaje nocomplementopago
                                                                                                    "'" + (objComplementoPago.cPago.fMonto != null ? objComplementoPago.cPago.fMonto : 0) + "'," +//mensaje monto
                                                                                                    "'" + (objComplementoPago.cPago.sMoneda != null && objComplementoPago.cPago.sMoneda != "" ? objComplementoPago.cPago.sMoneda : "No se pudo leer...") + "');\"></span>" +
                        "</div>" +
                      "</div>";
        }
        return sDiv;
    }
    //ALS
    public void fn_ActualizarEstutusComplementoPago(ComplementoPago objComplemento, int iIdUsuario, int idEstatus,string observacion)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_GuardarEstadoComplentoPago", 0);
            string[] sResOut = new string[2];
            if (sRes == "1")
            {
                try
                {//editando
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@idComplementoPago", SqlDbType.Int, objComplemento.sIdComplementoPago.ToString());
                    objConexion.agregarParametroSP("@idUsuario", SqlDbType.Int, iIdUsuario.ToString());
                    objConexion.agregarParametroSP("@idEstatus", SqlDbType.Int, idEstatus.ToString());
                    objConexion.agregarParametroSP("@Observacion", SqlDbType.VarChar, observacion);
                    //objConexion.agregarParametroSP("@sResOut", SqlDbType.Int, objComplemento..ToString());
                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[0] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objComplemento.iResultado = 1;
                        objComplemento.sMensaje = "El complemento se actualizo con éxito.";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objComplemento.iResultado = 2;
                        objComplemento.sMensaje = "Error al actualizar el Complemento:" + sResOut[0];
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objComplemento.iResultado = 2;
                    objComplemento.sMensaje = "Error al actualizar el Complemento:" + ex.Message.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objComplemento.iResultado = 0;
            objComplemento.sMensaje = "Excepción no controlada: " + ex.Message.ToString();
        }
    }
    public void fn_ValidarComplementoCancelar(ComplementoPago objComplento)
    {
        try
        {
            //instancia conexion
            Conexion objConexion = new Conexion();
            //consulta que verifica el estado de la factura
            string sQuery = "SELECT idEstatusFactura FROM tFactura WHERE idComplementoPago = " + objComplento.iIdComplementoPago + "AND idEstatusFactura!=3";
            List<string> LIST = new List<string>();
            LIST=objConexion.ejecutarConsultaRegistroMultiples(sQuery);
         
                if (LIST.Count>1 )
                {
                //la factura no puede ser cancelada
                objComplento.iResultado = 2;
                objComplento.sMensaje = "El complemento con UUID: " + objComplento.sUUID + " tiene facturas sin cancelar \n" +
                                        "¿Está seguro que desea cancelar el complemento de Pago?";
                objComplento.sContenido = "<div style='color: #8a6d3b;background-color: #fcf8e3;border-color: #faebcc;'>" +
                                            "" + objComplento.sMensaje + "" +
                                            "</div>";
                }
                else
                {
                objComplento.iResultado = 2;
                objComplento.sMensaje = "¿Está seguro que desea cancelar el complemento de Pago: " + objComplento.sUUID + "?.";
                objComplento.sContenido = "" + objComplento.sMensaje + "";
                }
            
        }
        catch (Exception ex)
        {
            objComplento.iResultado = 0;
            objComplento.sMensaje = "Excepción no controlada: " + ex.Message.ToString();
        }
    }
    /// <summary>
    /// valida si se pede abrir el Complemento de pago de acuerdo a sus facturas cargadas en la DB 
    /// </summary>
    /// <param name="objComplento"></param>
    public void fn_ValidarComplementoAbrir(ComplementoPago objComplento)
    {
        try
        {
            Conexion objConexion = new Conexion();
            // consulta el valor de cadenaXML para poder optener el valor de IdDocumento de las facturas relacionadas
            string sQuery = @"select cadenaXML from tArchivosComplementoPago WHERE idComplementoPago='" + objComplento.iIdComplementoPago + "'";
            List<string> listXML= objConexion.ejecutarConsultaRegistroMultiples(sQuery);
            // se eliminan las "
            string xmlcadena = listXML[1].ToString().Replace("\"", "");
            string xmlcadena2 = "";
            //lista que almacenara los valores de UUID
            List<string> listuuid=new List<string>();
            int marcador = 0;
            // se recorre toda la cade de texto para buscar los valores de IdDocumento se detiene al optener el valor de 1 cuando no encuentra mas
            while (marcador == 0){ 
                if (xmlcadena.Contains("IdDocumento=") && marcador == 0)
                {
                    // se busca el indexde la palabra IdDocumento=
                    int inicio = xmlcadena.IndexOf("IdDocumento=");
                    // de remueve el texto desde el inicio asta donde encontro la palabra IdDocumento= y lo borra
                    xmlcadena2 = xmlcadena.Remove(0, inicio + 12);
                    // ahora la cadena principal es el resultado de la operacion anterior opteneiendo una nueva cadena de texto
                    xmlcadena = xmlcadena2;
                    // ahora se busca el primer espacio que seria despues de el valor de UUID ejemplo"F9FB5DD3-8396-4128-8859-D2B8AA1D05F2 FechaTimbrado" antes de la letra F
                    int fin = xmlcadena2.IndexOf(" ");
                    // se toma el valor de inicio de la cadena de texto asta el espacio opteniendo el UUID
                    string text = xmlcadena2.Substring(0, fin);
                    string cadecompleta =text;
                    // SE AGREGA EL VALOR DE UUID A LA LISTA DE UUID'S PARA SER COMPARADA DESPUES
                    listuuid.Add(cadecompleta.ToUpper());

                    marcador = 0;
                }
                else
                {
                    marcador += 1;
                }
            }
            // se consultan las facturas relacionadas al complemento de pago 
            //string listuuidquery = string.Join(",", listuuid);
            sQuery = @"SELECT UUID FROM tFactura WHERE idComplementoPago='" + objComplento.iIdComplementoPago + "'";
            List<string> listDB;
            listDB = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
            // se conviernte en mayusculas las UUIDS
            listDB = listDB.ConvertAll(d => d.ToUpper());
            string Cadenamns = "";
            // se recorre lalista para comprobar el esta de las fcturas
            foreach (string item in listuuid)
            {
                // si la factura aun esta relacionada al complemento de pago 
                if (!listDB.Contains(item))
                {
                    Cadenamns += "La Factura "+ item+" no se encuentra vinculada al Complemento de pago <br> ";
                }
                else
                {
                    // si esta relacioada se comprueba el estatus de la factura
                    sQuery = @"SELECT (SELECT nomEstatusFactura FROM cEstatusFactura WHERE idEstatusFactura=TF.idEstatusFactura) ESTATUS  FROM tFactura TF WHERE TF.idComplementoPago='" + objComplento.iIdComplementoPago +"' AND TF.idEstatusFactura IN ('1','2','3','15','16','22') AND TF.UUID in ('"+item+"')";
                    List<string> listDBestatus;
                    listDBestatus = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
                    if (listDBestatus.Count>1)
                    {
                        Cadenamns += "La Factura " + item + " se encuentra en estado "+ listDBestatus[1].ToString() + " <br> ";
                    }
                   

                }
            }
            // si no se encuentra ningun error puede abrir el complemento de pago
            if (Cadenamns == "")
            {
                objComplento.iResultado = 1;
                if (listuuid.Count > 1) {
                    objComplento.sMensaje = "Las " + (listuuid.Count) + " facturas relacionadas al complemento de pago  se encuentran cargadas en el sistema, ¿Está seguro que desea abrir el complemento de Pago?";
                }
                else
                {
                    objComplento.sMensaje = "La factura relacionada al complemento de pago  se encuentra cargada en el sistema, ¿Está seguro que desea abrir el complemento de Pago?";

                }
                objComplento.sContenido = objComplento.sMensaje;
            }
            else
            {
               
                objComplento.iResultado = 2;
                objComplento.sMensaje = "No se puede abrir el complemento. <br> "+ Cadenamns;
                objComplento.sContenido="<div style='color: #8a6d3b;background-color: #fcf8e3;border-color: #faebcc;'>" +
                                            "" + objComplento.sMensaje + "" +
                                            "</div>";
            }



        }
        catch (Exception ex)
        {
            objComplento.iResultado = 0;
            objComplento.sMensaje = "Excepción no controlada: " + ex.Message.ToString();
        }
    }
    /// <summary>
    /// Asigna el Tipo de carga o modulo de carga delcomplemento de pago deacuerdo con las facturas relacionadas en la DB  
    /// </summary>
    /// <param name="objComplementoPago"></param>
    public void fn_ElegirModuloCarga(ComplementoPago objComplementoPago)
    {
        try { 
        Conexion objconexion = new Conexion();
        List<string> listrespuesta;
        string UUIDs = "";
            // recorreo la lista de documentos relacionados para dar valor a la variable  UUIDs 
            foreach (DocumentoRelacionado objFactura in objComplementoPago.cPago.lDocuementos)
        {
            UUIDs += "'" + objFactura.sUuid + "',";
        }
            //consulta el valor de iTipo DE LAS FACTURAS RELACIONADAS YA CARGADAS EN EL SISTEMA
        string sQuery = "select top 1 iTipo as numero from tFactura where UUID in (" + UUIDs.TrimEnd(',') + ") ; ";
        listrespuesta = objconexion.ejecutarConsultaRegistroMultiples(sQuery);
            // se valida si la consulta se realizo con exito y se optiene el dato de iTipo 
        if (listrespuesta[0] == "1" && listrespuesta.Count==2)
        {
                // si el valor de iTipo generado por la consulta es 1(terceros) o 2(propios) es valido
            if (listrespuesta[1] == "1" || listrespuesta[1] == "2")
            {
                objComplementoPago.iType = int.Parse(listrespuesta[1].ToString());
            }
            else
            {
                objComplementoPago.iResultado = 0;
                objComplementoPago.sMensaje = "Error al determinar el módulo de carga Terceros/Propios.</br> Revise si alguna de las facturas está cargada en el sistema o verifique el asunto del correo.";
            }
        }
        else
        {
            objComplementoPago.iResultado = 0;
            objComplementoPago.sMensaje = "Error al determinar el módulo de carga Terceros/Propios.</br> Revise si alguna de las facturas está cargada en el sistema o verifique el asunto del correo.";

        }
        }catch(Exception ex)
        {
            objComplementoPago.iResultado = 0;
            objComplementoPago.sMensaje = "Error al determinar el módulo de carga Terceros/Propios. Excepción no controlada: "+ ex.Message.ToString();
        }
    }
    /// <summary>
    /// Valida el cliente etranjero con RFC:XEXX010101000 de un complemnto de pago de acuerdo a las facturas del complemento de pago 
    /// ya cargadas en la DB y asigna los valores de cCliente.iIdCliente,cCliente.sNomCliente y cCliente.sRfc 
    /// </summary>
    /// <param name="objComplementoPago"></param>
    private void fn_ValidaClienteExt(ComplementoPago objComplementoPago)
    {
        try
        {
            string UUIDs = "";
            Conexion objConexion = new Conexion();
            // genera el valor de UUIDs recorriendo la lista de documentos(facturas) relacionados 
            foreach (DocumentoRelacionado objFactura in objComplementoPago.cPago.lDocuementos)
            {
                UUIDs += "'" + objFactura.sUuid + "',";
            }
            // consulta en la DB el valor de tc.idCliente ,tc.nomcliente,tc.rfc de las facturas relacionadas
            string sQuery = "select top 1 tc.idCliente ,tc.nomcliente,tc.rfc from tCliente tc inner join tFactura tf on tf.idCliente=tc.idCliente where tf.UUID in(" + UUIDs.TrimEnd(',') + "); ";

            List<string> cliente = new List<string>();
            cliente = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
            // si la consulta se jecuta correctamente(cliente[0])  se optienen los datos de tc.idCliente ,tc.nomcliente,tc.rfc se asignan a las variables cCliente.iIdCliente,cCliente.sNomCliente y cCliente.sRfc
            if (cliente[0] == "1" && cliente.Count==4)
            {
                if (cliente[2].ToString() != "" && cliente[3].ToString() != "")
                {
                    objComplementoPago.cCliente.iIdCliente = int.Parse(cliente[1].ToString());
                    objComplementoPago.cCliente.sNomCliente = cliente[2].ToString();
                    objComplementoPago.cCliente.sRfc = cliente[3].ToString();
                    
                }
                else
                {
                    objComplementoPago.iResultado = 0;
                    objComplementoPago.sMensaje = "No se puede validar cliente: " + objComplementoPago.cCliente.sNomCliente.ToString() + " RFC: " + objComplementoPago.cCliente.sRfc.ToString();
                }

            }
            else
            {
                objComplementoPago.iResultado = 0;
                objComplementoPago.sMensaje = "No se puede validar cliente: " + objComplementoPago.cCliente.sNomCliente.ToString() + " RFC: " + objComplementoPago.cCliente.sRfc.ToString();
            }
        }
        catch (Exception ex)
        {
            //ocurrió una excepción no controlada al validar el cliente
            objComplementoPago.iResultado = 0;
            objComplementoPago.sMensaje = "Excepción al validar cliente: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Consulta los valores para cPago,cCliente,cProveedor correpondientes alas clese Pago,Cliente,Proveedor
    /// para estableser su son null, asignarles un valor para no generar conflictos al notificar errores
    /// </summary>
    /// <param name="objComplementoPago"></param>
    public void fn_ErrorLeerArchivo(ComplementoPago objComplementoPago)
    {
        // se comprueba si el valor de cpago es null, si lo es se le asignan valores por defecto
        if(objComplementoPago.cPago == null) {
            objComplementoPago.cPago = new Pago() { fMonto = 0, sMoneda = "No se puede leer..." };
        }
        // se comprueba si el valor de cCliente es null, si lo es se le asignan valores por defecto
        if (objComplementoPago.cCliente == null)
        {
            objComplementoPago.cCliente = new Cliente() { sNomCliente = "No se puede leer...", sRfc = "No se puede leer..." };
        }
        // se comprueba si el valor de cProveedor es null, si lo es se le asignan valores por defecto
        if (objComplementoPago.cProveedor == null)
        {
            objComplementoPago.cProveedor = new Proveedor() { sNomProveedor = "No se puede leer...", sRfc = "No se puede leer..." };
        }
  
    }
    /// <summary>
    /// Funcion para enviar CP de NAD a los clientes del directorio
    /// </summary>
    /// <param name="ojEnviarComplemento"></param>
    public void fn_EnviarComplementoPagoNADCorreo(ComplementoPago ojEnviarComplemento)
    {
        //se crean los obejetos principales
        List<Cliente> lstClientes = new List<Cliente>();
        lstClientes = ojEnviarComplemento.fn_ConsultarClientesEnvioCP();
        //se obtiene la carpeta local para los archivos 
        string sCarpeta= HttpContext.Current.Server.MapPath("../Documentos/ComplementoPago/ComplementoPagoNAD_Correo");


        foreach (Cliente objClente in lstClientes)
        {
            try {
                //se crea la lista de complementos
                List<ComplementoPago> lstComplemento = new List<ComplementoPago>();
                //se obtiene la lista de complementos
                lstComplemento = ojEnviarComplemento.fn_ConsultarCPCliente(objClente);
                //variablespara el contenido del correo
                string dtbCPFinal = "";
                string sContenidoCP = "";

                //se crea la carpeta
                if (!System.IO.Directory.Exists(sCarpeta))
                {
                    System.IO.Directory.CreateDirectory(sCarpeta);
                }
                // SI CONTIENE COMPLEMENTOS
                if (lstComplemento.Count > 0)
                {
                    //se recorre la lista de CP para obtener archivos e informacion 
                    foreach (ComplementoPago objcomplementoPago in lstComplemento)
                    {
                        try
                        {
                            //se crea el obejeto s3 para la descarga 
                            ServicioS3 objS3 = new ServicioS3();
                            objcomplementoPago.cCliente = objClente;

                            objS3.sRutaFileS3 = objcomplementoPago.sRutaPDF;
                            objS3.sRutaCarpetaDescarga = sCarpeta;
                            objS3.sNombreArchivo = objcomplementoPago.sSerie + ".pdf";
                            //se descarga el pdf
                            objS3.fn_ServiciosS3(objS3, "Descargar");
                            bool bPDF = objS3.bResultado;
                            objcomplementoPago.sMensaje += objS3.sMensaje;
                            objS3.sRutaFileS3 = objcomplementoPago.sRutaXML;
                            objS3.sNombreArchivo = objcomplementoPago.sSerie + ".xml";
                            //se descarga el xml
                            objS3.fn_ServiciosS3(objS3, "Descargar");
                            bool bXML = objS3.bResultado;
                            objcomplementoPago.sMensaje += objS3.sMensaje;
                            //se valida si se descargaron de manera correcta
                            if (bXML && bPDF)
                            {
                                //leer xml para total y moneda
                                objcomplementoPago.sRutaXML = sCarpeta + "\\" + objcomplementoPago.sSerie + ".xml";
                                objcomplementoPago.fn_LeerTotalMonedaXML(objcomplementoPago);
                                if (objcomplementoPago.iResultado == 1)
                                {
                                    string alertContenido = "style='font-size:11pt; color:#000000 ; background-color:#fff; border: 1px solid black; padding:5px'";
                                    sContenidoCP += "<tr> <th align=\"center\" " + alertContenido + ">" + objcomplementoPago.sFechaPago + "</th>" +
                                                    "<th align=\"center\" " + alertContenido + ">" + objcomplementoPago.cCliente.sNomCliente + "</th>" +
                                                    "<th align=\"center\" " + alertContenido + ">" + string.Format(new CultureInfo("es-MX"), "{0:C2}", decimal.Parse(objcomplementoPago.sMonto)) + "</th>" +
                                                    "<th align=\"center\" " + alertContenido + ">" + objcomplementoPago.sMoneda + "</th> <tr>";
                                }
                                else
                                {
                                    objcomplementoPago.fn_GuardarLogEnvioCPNAD(objcomplementoPago, 2);
                                }
                            }
                            else
                            {
                                objcomplementoPago.iResultado = 0;
                                objcomplementoPago.fn_GuardarLogEnvioCPNAD(objcomplementoPago, 2);
                            }

                        }
                        catch (Exception ex)
                        {
                            objcomplementoPago.iResultado = 0;
                            objcomplementoPago.sMensaje = "Error inesperado recorrido CP: " + ex.Message;
                            objcomplementoPago.fn_GuardarLogEnvioCPNAD(objcomplementoPago, 2);
                        }
                    }
                    //estilo del contenido dela tabla de complementos
                    string alertEncabezado = "style='font-size:11pt; color:#fff ; background-color:#002060; border: 1px solid black; padding:5px'";
                    //crear tabla para compartir
                    dtbCPFinal = "<table style='border-collapse: collapse'><tr>" +
                                               "<th " + alertEncabezado + ">FECHA</th>" +
                                               "<th " + alertEncabezado + ">CLIENTE</th>" +
                                               "<th " + alertEncabezado + ">IMPORTE</th>" +
                                               "<th " + alertEncabezado + ">MONEDA</th>" +
                                               "</tr>" + sContenidoCP + "</table>";

                    //enviar email
                    //se crea el objeto para los correos
                    Conexion objConexion = new Conexion();
                    Email objCorreo = new Email("Envio_CP_NAD");


                    //Generamos el SP
                    string sRes = objConexion.generarSP("pa_ConsultarCorreoEnvioCPNAD", 20);
                    //Creamos arreglo para guardar resultado del store
                    string[] arrAtributos = { "sAsunto", "sltCorreos", "sBody" };
                    //Si el procedimiento se generó correctamente
                    if (sRes == "1")
                    {
                        objConexion.agregarParametroSP("@idCliente", System.Data.SqlDbType.Int, objClente.iIdCliente.ToString());
                        // se obtiene la lista de tarifas
                        sRes = objConexion.ejecutarProcRecuperarObjeto(arrAtributos, objCorreo);
                    }
                    // se agega el asunto 
                    objCorreo.sAsunto += (" " + string.Format(new CultureInfo("es-MX"), "{0:C2}", decimal.Parse(lstComplemento[0].sMonto)) + " " + lstComplemento[0].sFechaPago);

                    // se consultan los correos
                    objCorreo.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.Normal);
                   
                    //Se agrega el destino
                    objCorreo._AddCC(objCorreo.sltCorreos);

                    //adjuntar los arhivos
                    foreach (ComplementoPago objArchivosCP in lstComplemento)
                    {
                        if (objArchivosCP.iResultado == 1)
                        {
                            objCorreo._AddAttachment(sCarpeta + "\\" + objArchivosCP.sSerie + ".pdf");
                            objCorreo._AddAttachment(sCarpeta + "\\" + objArchivosCP.sSerie + ".xml");
                        }
                    }

                    //contenido del correo
                    objCorreo.sBody = @"<br></br><p style='font-size:11pt;font-family:Calibri,sans-serif;margin:0;'>
                                    <span style='color:#00337F;font-size:14pt;font-family:Century Gothic,sans-serif;'>" + objCorreo.sBody + @"</span></p>"
                                        + dtbCPFinal + " <br></br><br></br>";

                    //Se agrega el mensaje
                    objCorreo._AddBody(objCorreo.sBody);
                    //se agrega pie del correo
                    objCorreo._AddFooterBody();
                    //Se adjunta el archivo
                    string sRespuesta = objCorreo.sendMail();
                    // insertar en un log
                    if (sRespuesta == "1")
                    {
                        foreach (ComplementoPago objLogCP in lstComplemento)
                        {
                            if (objLogCP.iResultado == 1)
                            {
                                objLogCP.sMensaje = "Se envio con exito.";
                                objLogCP.fn_GuardarLogEnvioCPNAD(objLogCP, 1);
                            }
                        }
                    }
                    else
                    {
                        ojEnviarComplemento.iResultado = 0;
                        ojEnviarComplemento.sMensaje = sRespuesta;
                        ojEnviarComplemento.fn_GuardarLogEnvioCPNAD(ojEnviarComplemento,2);
                    }

                    // limpiar carpeta de los complementos
                    if (System.IO.Directory.Exists(sCarpeta))
                    {
                        System.IO.Directory.Delete(sCarpeta, true);
                    }
                }

            }catch(Exception ex)
            {
                ojEnviarComplemento.iResultado = 0;
                ojEnviarComplemento.sMensaje +="Error inseperado recorrido cliente: "+ex.Message;
                ojEnviarComplemento.fn_GuardarLogEnvioCPNAD(ojEnviarComplemento, 2);
            }
        }

    }
    /// <summary>
    /// Se consulta la lista de clientes con cp para enviar deaerdo al directorio
    /// </summary>
    /// <returns></returns>
    public List<Cliente> fn_ConsultarClientesEnvioCP()
    {
        Conexion objConexion = new Conexion();
        List<Cliente> lstClientes = new List<Cliente>();
        string[] aAtributosCliente = { "iIdCliente", "sNomCliente" };
        //Generamos el SP
        string sRes = objConexion.generarSP("pa_ConsultarEnvioCPCliente", 20);
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {
            //se obtiene la lista de Clientes
            string respuuu = objConexion.ejecutaProcRecuperaObjetoLista<Cliente>(aAtributosCliente, lstClientes);
        }
        return lstClientes;
    }

/// <summary>
/// Consulta la lista de CP de un cliente on el idCliente
/// </summary>
/// <param name="objCliente"></param>
/// <returns></returns>
    public List<ComplementoPago> fn_ConsultarCPCliente(Cliente objCliente)
    {
        Conexion objConexion = new Conexion();
        List<ComplementoPago> lstComplemento = new List<ComplementoPago>();
        string[] aAtributosCP = { "iIdComplementoPago", "sSerie", "sRutaPDF", "sRutaXML" };
        //Generamos el SP
        string sRes = objConexion.generarSP("pa_ConsultarComplementosNADEnvio", 20);
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {
            objConexion.agregarParametroSP("@idCliente", System.Data.SqlDbType.Int, objCliente.iIdCliente.ToString());
            //se obtiene la lista de Clientes
            string respuuu = objConexion.ejecutaProcRecuperaObjetoLista<ComplementoPago>(aAtributosCP, lstComplemento);
        }
        return lstComplemento;
    }
    /// <summary>
    /// Lee el archivo xml (sRutaXML) para obtener el monto, fecha de pago y tipo de moneda
    /// </summary>
    /// <param name="objcomplementoPago"></param>
    public void fn_LeerTotalMonedaXML(ComplementoPago objcomplementoPago)
    {
        try
        {
            //instancia documento
            XmlDocument xDoc = new XmlDocument();

            //carga el xml
            xDoc.Load(objcomplementoPago.sRutaXML);

            //se obtiene el total del pago
            XmlNodeList lstComprobante = xDoc.GetElementsByTagName("pago20:Totales");
            objcomplementoPago.sMonto = ((XmlElement)lstComprobante[0]).GetAttribute("MontoTotalPagos");
            //se obtiene el tipo de moneda
            lstComprobante = xDoc.GetElementsByTagName("pago20:Pago");
            objcomplementoPago.sMoneda= ((XmlElement)lstComprobante[0]).GetAttribute("MonedaP");
            objcomplementoPago.sFechaPago = DateTime.ParseExact(((XmlElement)lstComprobante[0]).GetAttribute("FechaPago").ToString(), "yyyy'-'MM'-'dd'T'HH':'mm':'ss", System.Globalization.CultureInfo.InvariantCulture).ToString("dd-MM-yyyy");
            if (objcomplementoPago.sMonto != "" && objcomplementoPago.sMoneda != "" && objcomplementoPago.sFechaPago!="")
            {
                objcomplementoPago.iResultado = 1;
                objcomplementoPago.sMensaje = "Se consulto correctamente el xml";
            }
            else
            {
                objcomplementoPago.iResultado = 0;
                objcomplementoPago.sMensaje = "Error al leer el XML";

            }
        }
        catch (Exception ex)
        {
            objcomplementoPago.iResultado = 0;
            objcomplementoPago.sMensaje = "Error al obtener el los datos del mxl: " + ex.Message;
        }

    }
    /// <summary>
    /// Guarda el log del proceso de envio de complementos de pago a clientes
    /// </summary>
    /// <param name="objComplemento"></param>
    /// <param name="iEstatus"></param>
    public void fn_GuardarLogEnvioCPNAD(ComplementoPago objComplemento,int iEstatus)
    {
        Conexion objConexion = new Conexion();
        //Generamos el SP
        string sRes = objConexion.generarSP("pa_GuardarLogEnvioCPNAD", 20);
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {
            objConexion.agregarParametroSP("@idCP", System.Data.SqlDbType.Int, objComplemento.iIdComplementoPago.ToString());
            objConexion.agregarParametroSP("@iEstatus", System.Data.SqlDbType.Int, iEstatus.ToString());
            objConexion.agregarParametroSP("@sObservacion", System.Data.SqlDbType.VarChar, objComplemento.sMensaje);
            //se obtiene la lista de Clientes
            sRes= objConexion.ejecutarProc();
        }
       
    }

}