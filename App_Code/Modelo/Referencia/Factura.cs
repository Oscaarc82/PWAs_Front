using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using System.IO;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Xml.Linq;

/// <summary>
/// Descripción breve de Factura
/// </summary>
public class Factura
{

    //Se crean las variables 

    // variable para generar Excel
    public string sRuta { set; get; }
    public string sRutaS3 { set; get; }    
List<string> lstColumnasExcel = new List<string>();
    public string sFiltros { set; get; }
    public string sWhere { set; get; }
    public string sCarpeta { set; get; }
    public string sNomArchivoPdf { get; set; }
    public string sRefAdministrativa { set; get; }
    public string sRefOperativa { set; get; }
    public string iArchivoXML { set; get; }
    public string sCliente { get; set; }
    public string sProveedor { get; set; }
    public string sTipoPago { get; set; }
    public int iIdTipoPago { get; set; }
    public string sMonto { get; set; }
    public string sNoReferenciaAdmin { get; set; }
    public string sIVATotal { get; set; }
    public string sRetencionTotal { get; set; }
    public string sSubTotal { get; set; }
    public int iIdReferencia { get; set; }
    public int iProveedorServicio { get; set; }
    public int iClienteServicio { get; set; }
    public string sIdLugarEmision { get; set; }
    public int iIdMetodoPago { get; set; }
    public int iIdFormaPago { get; set; }
    public int iIdFaturarA { get; set; }
    public string sIdFactura { get; set; }
    public int iIdFactura { get; set; }
    public int iIdFacturaTimbrador { get; set; }
    public string sFechaFactura { get; set; }
    public float rMonto { get; set; }
    public string sUsuario { get; set; }
    public string sFechaEntrada { get; set; }
    public string sFechaRegistro { get; set; }
    public string iIdSubReferencia { get; set; }
    public string sFolio { get; set; }
    public string sPedimento { get; set; }
    public string sObservaciones { get; set; }
    public string sNoFactura { get; set; }
    public string sMetodoPago { get; set; }
    public string sFormaPago { get; set; }
    public string sLugar { get; set; }
    public string sMoneda { get; set; }
    public string sEstatusFactura { get; set; }
    public string sEmisor { get; set; }
    public string sRFCEmisor { get; set; }
    public string sReceptor { get; set; }
    public string sRFCReceptor { get; set; }
    public string sSerie { get; set; }
    public string sFolioOVNADSI { get; set; }    
    public string sServicio { get; set; }
    public int iFacturarA { get; set; }
    public int iIdServicio { get; set; }
    public int iIdProvServicio { get; set; }
    public string sIdConcepto { get; set; }
    public int iIdConcepto { get; set; }
    public int iIdProveedor { get; set; }
    public int iIdMoneda { get; set; }
    public int iIdCliente { get; set; }
    public string sRFC { get; set; }
    public int iComitente { get; set; }
    public string sSubtotal { get; set; }
    public string sIVA { get; set; }
    public string sRetencion { get; set; }
    public int iAplicaIVA { get; set; }
    public int iAplicaRetencion { get; set; }
    public int iAplicaDescuento { get; set; }
    public string sDescuento { get; set; }
    public float fDescuento { get; set; }
    public float fIVA { get; set; }
    public float fRetencion { get; set; }
    public string sTotal { get; set; }
    public string sSubtotalXML { get; set; }
    public string sIVAXML { get; set; }
    public string sRetencionXML { get; set; }
    public string sDescuentoXML { get; set; }
    public string sTotalXML { get; set; }
    public string sSubtotalClase { get; set; }
    public string sIVAClase { get; set; }
    public string sRetencionClase { get; set; }
    public string sDescuentoClase { get; set; }
    public string sTotalClase { get; set; }
    public string sNombrePDF { get; set; }
    public string sRutaPDF { get; set; }
    public string sNombreXML { get; set; }
    public string sRutaXML { get; set; }
    public string sUUID { get; set; }
    public string sSubReferencia { get; set; }
    public int iIdServicioFactura { get; set; }
    public int iType { get; set; }
    public string sMotivo { get; set; }
    public int iIdFolioT { get; set; }
    public int iEnviarConta { get; set; }
    public string sNoReferenciaOperativa { get; set; }
    public string sCveGasto { get; set; }
    public string sPDF { get; set; }
    public string sXML { get; set; }
    public int iTipoFactura { get; set; }
    public string sUsoCFDI { get; set; }
    public int iIdAduana { get; set; }
    public int iIdccosto { get; set; }
    public int iIdSolicitudTrans { get; set; }
    public string sNoSolicitudTrans { get; set; }
    public string sLugarEmision { get; set; }
    public int iIdCCosto { get; set; }
    public string srfcClienteFCG { get; set; }


    public string sCargaArchFO { get; set; }
    public int sEnviarT { get; set; }

    //variables para relacionar solicitudes
    public string arrIdSolicitud { get; set; }
    public int iTotal { get; set; }

    //Variables generales
    public int iResultado { get; set; }
    public string sMensaje { get; set; }
    public string sContenido { get; set; }
    public int iIdUsuario { get; set; }

    //variable para enviar a SUN
    public float fTipoCambio { get; set; }
    public string sPeriodo { get; set; }
    public string iIdGasto { get; set; }

    //Variable para Depositos en Garantia
    public int iIdSolicitudDG { get; set; }

    //Variable para Corresponsal
    public int iIdTipoReferencia { get; set; }
    public string sTipoCambio { get; set; }

    //Variable de cliente ref
    public string sNomClienteReferencia { get; set; }
    public string sCuentaGastos { get; set; }

    //Variable de nota de credito
    public int iIdNotaCredito { get; set; }
    public string sCarpeta_S3 { set; get; }
    //EXPEDIENTE
    public string sFactura { set; get; }
    public string sSumaryBilly { set; get; }
    public decimal dTotalFactura { set; get; }
    public decimal dTotalAnticipo { set; get; }
    public decimal dSaldoFactura { set; get; }
    public DateTime dtFechaFactura { get; set; }
    public string sNumSemanaEnvio{ set; get; }
    public string sFechaEnvio { set; get; }
    public int iEstatusRevicionF { set; get; }
    public int iEstatusRevicionC { set; get; }
    public int iEtiquetaGasto { set; get; }
    public string sCorreoNotificacionPago { set; get; }
    public int iRefNumerica { set; get; }
    public string sRefAlfaNumerica { set; get; }
    public string sFechaRecepcionSolicitud { set; get; }
    public string sFechaLimitePago { set; get; }

    public Factura() { }

    /// <summary>
    /// Método para obtener datos de la factura
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ObtenerDatosFactura(Factura objFactura)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "sUsuario", "sFechaEntrada", "iIdSubReferencia", "sNoFactura", "sFolio", "sEmisor", "sRFCEmisor", "sReceptor", "sRFCReceptor", "sSerie", "sPedimento", "sTipoPago", "sFormaPago", "sMetodoPago", "sLugar", "sMoneda", "sEstatusFactura", "iFacturarA", "sRefAdministrativa", "sRefOperativa", "iArchivoXML", "sCveGasto", "iIdTipoReferencia", "sTipoCambio", "fTipoCambio", "sNomClienteReferencia", "iTipoFactura", "sUsoCFDI", "iIdCliente", "iIdFormaPago", "iIdAduana", "iIdSolicitudTrans", "sNoSolicitudTrans", "iIdCCosto", "srfcClienteFCG" };
        //Se crea la consulta
        //  string sQuery = "SELECT (SELECT tu.nomUsuario + ' ' + tu.apPaterno + ' ' + apMaterno FROM tUsuarios tu WHERE tu.idUsuario=tc.idUsuario) AS sUsuario, CONVERT(VARCHAR(10),tc.fechaCarga,103) AS sFechaEntrada, ISNULL(tsubr.idSubReferencia,0) AS iIdSubReferencia, tf.UUID AS sFolio, CASE WHEN tf.pedimento is not null and tf.pedimento != 0 THEN tf.pedimento ELSE CASE WHEN tsubr.pedimento = 0 THEN null ELSE tsubr.pedimento END END AS sPedimento, tf.noFactura AS sNoFactura, " +
        //"(SELECT ct.conceptoTipoPago FROM cTipoPago ct WHERE ct.idTipoPago=tf.idTipoPago) AS sMetodoPago, tf.pais AS sLugar, (SELECT tp.nomProveedor FROM tProveedor tp WHERE tp.idProveedor=tf.idProveedor) AS sEmisor, (SELECT tp.rfc FROM tProveedor tp WHERE tp.idProveedor=tf.idProveedor) AS sRFCEmisor, " +
        //"(SELECT tc.nomCliente FROM tCliente tc WHERE tc.idCliente=tf.idCliente) AS sReceptor, (SELECT tc.rfc FROM tCliente tc WHERE tc.idCliente=tf.idCliente) AS sRFCReceptor, (SELECT cfpf.conceptoFormaPago FROM cFormaPagoFactura cfpf WHERE cfpf.idFormaPago=tf.idFormaPago) AS sFormaPago, CASE WHEN tf.idCliente is null THEN 0 ELSE CASE WHEN (SELECT tc.rfc FROM tCliente tc WHERE tc.idCliente=tf.idCliente) in (SELECT tc.rfc FROM tComitente tc) THEN 1 ELSE 2 END END AS iFacturarA FROM tFactura tf left join tCarga tc ON tf.idCarga=tc.idCarga left join tSubReferencia tsubr ON tsubr.idSubReferencia=tf.idSubReferencia WHERE tf.idFactura=" + objFactura.iIdFactura;

        //string sQuery = "SELECT CASE WHEN tc.idUsuario = 69 THEN(SELECT tc.sDetalle) ELSE " +
        //    "(SELECT tu.nomUsuario + ' ' + tu.apPaterno + ' ' + apMaterno FROM tUsuarios tu WHERE tu.idUsuario = tc.idUsuario) " +
        //    "END AS sUsuario, " +
        //    "CONVERT(VARCHAR(10), tc.fechaCarga, 103) AS sFechaEntrada, " +
        //    "ISNULL(tsubr.idSubReferencia, 0) AS iIdSubReferencia, tf.UUID AS sFolio, " +
        //    "CASE WHEN tf.pedimento is not null and tf.pedimento != 0 THEN tf.pedimento " +
        //    "ELSE CASE WHEN tsubr.pedimento = 0 THEN null ELSE tsubr.pedimento END END AS sPedimento, " +
        //    "tf.noFactura AS sNoFactura, " +
        //    "(SELECT ct.conceptoTipoPago FROM cTipoPago ct WHERE ct.idTipoPago = tf.idTipoPago) AS sMetodoPago, " +
        //    "tf.pais AS sLugar, " +
        //    "(SELECT tp.nomProveedor FROM tProveedor tp WHERE tp.idProveedor = tf.idProveedor) AS sEmisor, " +
        //    "(SELECT tp.rfc FROM tProveedor tp WHERE tp.idProveedor = tf.idProveedor) AS sRFCEmisor, " +
        //    "(SELECT tc.nomCliente FROM tCliente tc WHERE tc.idCliente = tf.idCliente) AS sReceptor, " +
        //    "(SELECT tc.rfc FROM tCliente tc WHERE tc.idCliente = tf.idCliente) AS sRFCReceptor, " +
        //    "CASE WHEN tf.idCliente is null THEN 0 " +
        //    "ELSE CASE WHEN(SELECT tc.rfc FROM tCliente tc WHERE tc.idCliente = tf.idCliente) in " +
        //    "(SELECT tc.rfc FROM tComitente tc) THEN 1 ELSE 2 END END AS iFacturarA " +
        //    "FROM tFactura tf left join tCarga tc ON tf.idCarga = tc.idCarga " +
        //    "left join tSubReferencia tsubr ON tsubr.idSubReferencia = tf.idSubReferencia " +
        //    "WHERE tf.idFactura =" + objFactura.iIdFactura;
        string sQuery = " SELECT case when tf.idCarga is null " +
                        " then (SELECT tu.nomUsuario + ' ' + tu.apPaterno + ' ' + apMaterno " +
                        " FROM tUsuarios tu WHERE tu.idUsuario = ( select top 1 idUsuario from tLogFactura where idFactura = " + objFactura.iIdFactura + " order by fecha desc)) " +
                        " else (SELECT tu.nomUsuario + ' ' + tu.apPaterno + ' ' + apMaterno FROM tUsuarios tu WHERE tu.idUsuario=tc.idUsuario) " +
                        " end AS sUsuario, " +
                        " case when tf.idCarga is null  then (select top 1 CONVERT(VARCHAR(10), fecha, 103) from tLogFactura where idFactura = " + objFactura.iIdFactura + " order by fecha desc) " +
                        " else CONVERT(VARCHAR(10), tc.fechaCarga, 103) end AS sFechaEntrada,  " +
                        " ISNULL(tsubr.idSubReferencia, 0) AS iIdSubReferencia, tf.noFactura AS sNoFactura, tf.UUID AS sFolio,  " +
                        " (SELECT tp.nomProveedor FROM tProveedor tp WHERE tp.idProveedor = tf.idProveedor) AS sEmisor,  " +
                        " (SELECT tp.rfc FROM tProveedor tp WHERE tp.idProveedor = tf.idProveedor) AS sRFCEmisor,  " +
                        " (SELECT tc.nomCliente FROM tCliente tc WHERE tc.idCliente = tf.idCliente) AS sReceptor,  " +
                        " (SELECT tc.rfc FROM tCliente tc WHERE tc.idCliente = tf.idCliente) AS sRFCReceptor, tf.serie AS sSerie, " +
                        " ISNULL(CASE WHEN tf.pedimento is not null and tf.pedimento != 0 THEN tf.pedimento ELSE CASE WHEN tsubr.pedimento = 0 THEN null ELSE tsubr.pedimento END END,0) AS sPedimento,  " +
                        " (SELECT ct.conceptoTipoPago FROM cTipoPago ct WHERE ct.idTipoPago = tf.idTipoPago) AS sTipoPago,  " +
                        " ISNULL((SELECT cfpf.conceptoFormaPago FROM cFormaPagoFactura cfpf WHERE cfpf.idFormaPago = tf.idFormaPago),'-') AS sFormaPago,  " +
                        " ISNULL(tf.MetodoPago,'-') AS sMetodoPago,  " +
                        " CASE WHEN tf.pais != '' THEN tf.pais ELSE '-' END AS sLugar, " +
                        " tf.moneda AS sMoneda,  " +
                        " (SELECT cef.nomEstatusFactura FROM cEstatusFactura cef WHERE cef.idEstatusFactura = tf.idEstatusFactura) AS sEstatusFactura, " +
                        " CASE WHEN tf.idCliente is null THEN 0 ELSE CASE WHEN(SELECT tc.rfc FROM tCliente tc WHERE tc.idCliente = tf.idCliente) in (SELECT tc.rfc FROM tComitente tc) THEN 1 ELSE 2 END END AS iFacturarA,  " +
                        " tsubr.refAdministrativa AS sRefAdministrativa, tsubr.refOperativa AS sRefOperativa, case when nomXML is null then 'O' else '1' end  AS iArchivoXML, " +
                        " CASE WHEN tf.iTipo = 2 then (select codigoGasto from tGasto where idGasto = tf.idGasto) else null end as sCveGasto," +
                        " tsubr.idTipoReferencia as iIdTipoReferencia, '$'+ CONVERT(VARCHAR(25),CONVERT(DECIMAL(10,5),ISNULL(tf.tipoCambio,0))) as sTipoCambio, isnull(tf.tipoCambio,'') as fTipoCambio" +
                        " ,isnull((select nomCliente from tCliente where idCliente=tsubr.idClienteContable),'') as sNomClienteReferencia,isnull(tf.honorarios,0) as iTipoFactura,tf.usoCFDI, tf.idCliente,tf.idFormaPago,tf.idAduana, " +
                        " (select top 1 idSolicitudTransferencia from tSolicitudTransferenciaFactura tstf where tstf.idFactura = tf.idfactura) as iIdSolicitudTrans, (select top 1 noSolicitudTransferencia from tSolicitudTransferencia where idSolicitudTransferencia=(select top 1 idSolicitudTransferencia from tSolicitudTransferenciaFactura tstf where tstf.idFactura = tf.idfactura)) as sNoSolicitudTrans, " +
                        "tf.idCodigoCosto, (select rfcCliente from tproveedorClienteFCG tpcfcg where tpcfcg.idProveedor = tf.idProveedor) as srfcClienteFCG " +
                        " FROM tFactura tf left join tCarga tc ON tf.idCarga = tc.idCarga left join tSubReferencia tsubr ON tsubr.idSubReferencia = tf.idSubReferencia LEFT JOIN tArchivosFactura taf on taf.idfactura = tf.idFactura WHERE tf.idFactura =" + objFactura.iIdFactura;

        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<Factura>(sQuery, arrAtributos, objFactura);
    }

    /// <summary>
    /// Método para guardar la referencia
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_GuardarReferencia(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarReferenciaFactura", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdReferencia", SqlDbType.Int, objFactura.iIdReferencia.ToString());
                objConexion.agregarParametroSP("@iIdFactura", SqlDbType.Int, objFactura.iIdFactura.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objFactura.iResultado = 1;
                    objFactura.sMensaje = "Factura integrada con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objFactura.iResultado = 0;
                objFactura.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para guardar servicio concepto
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_GuardarServicioConcepto(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarServicioConcepto", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdFactura", SqlDbType.Int, objFactura.iIdFactura.ToString());
                objConexion.agregarParametroSP("@iIdServicio", SqlDbType.Int, objFactura.iIdServicio.ToString());
                objConexion.agregarParametroSP("@iIdProvServicioConcepto", SqlDbType.Int, objFactura.iIdProvServicio.ToString());
                objConexion.agregarParametroSP("@iIdNotaCredito",SqlDbType.Int,objFactura.iIdNotaCredito.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objFactura.iResultado = 1;
                    objFactura.sMensaje = "Servicio guardado con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objFactura.iResultado = 0;
                objFactura.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para validar que el servicio proveedor
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ValidarServicioProveedorExiste(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT COUNT(*) FROM tProvServicioConcepto tp WHERE tp.idProveedor=" + objFactura.iIdProveedor + " and tp.idServicio=" + objFactura.iIdServicio;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objFactura.iResultado = int.Parse(sRes[1]);
        //Se retorna mensaje en caso de que el ciente ya este asignado
        objFactura.sMensaje = "El servicio ya está asignado al proveedor.";
    }

    /// <summary>
    /// Método para guardar servicio proveedor
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_GuardarServicioProveedor(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarServicioProveedor", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdProveedor", SqlDbType.Int, objFactura.iIdProveedor.ToString());
                objConexion.agregarParametroSP("@iIdServicio", SqlDbType.Int, objFactura.iIdServicio.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objFactura.iResultado = 1;
                    objFactura.sMensaje = "Servicio guardado con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objFactura.iResultado = 0;
                objFactura.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para obtener detalle de lo conceptos
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ObtenerDetalleConceptos(Factura objFactura)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "sSubtotal", "sIVA", "sRetencion", "sDescuento", "sTotal" };
        //Se crea la consulta
        string sQuery = "SELECT CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(subtotal),0)), 1) AS sSubtotal, " +
            " CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(iva),0)), 1) AS sIVA, " +
            " CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(retencion),0)), 1) AS sRetencion, " +
            " CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(descuento),0)), 1) AS sDescuento, " +
            " CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(total),0)), 1) AS sTotal " +
            "FROM tServicioFactura tsf WHERE tsf.idFactura=" + objFactura.iIdFactura;
        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<Factura>(sQuery, arrAtributos, objFactura);

        //Se crea arreglo con atributos
        string[] arrAtributos2 = { "sSubtotalXML", "sIVAXML", "sRetencionXML", "sDescuentoXML", "sTotalXML" };
        //Se crea la consulta
        string sQuery2 = "SELECT CONVERT(VARCHAR(100), convert(money,  ISNULL(tf.subtotal,0)), 1) AS sSubtotalXML,  " +
                         " CONVERT(VARCHAR(100), convert(money,  ISNULL(tf.iva,0)), 1) AS sIVAXML,  " +
                         " CONVERT(VARCHAR(100), convert(money,  ISNULL(tf.retencion,0)), 1)  AS sRetencionXML,  " +
                         " CONVERT(VARCHAR(100), convert(money,  ISNULL(tf.descuento,0)), 1)  AS sDescuentoXML,  " +
                         " CONVERT(VARCHAR(100), convert(money,  ISNULL(tf.monto,0)), 1) AS sTotalXML  " +
                         " FROM tFactura tf WHERE tf.idFactura = " + objFactura.iIdFactura;
        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<Factura>(sQuery2, arrAtributos2, objFactura);

        ////Se compara el subtotal
        //if (((float.Parse(objFactura.sSubtotal) - float.Parse(objFactura.sSubtotalXML)) > -1.0) && ((float.Parse(objFactura.sSubtotal) - float.Parse(objFactura.sSubtotalXML)) < 1.0))
        //    objFactura.sSubtotalClase = "label-green";
        //else
        //    objFactura.sSubtotalClase = "label-red";
        ////Se compara el iva
        //if (((float.Parse(objFactura.sIVA) - float.Parse(objFactura.sIVAXML)) > -1.0) && ((float.Parse(objFactura.sIVA) - float.Parse(objFactura.sIVAXML)) < 1.0))
        //    objFactura.sIVAClase = "label-green";
        //else
        //    objFactura.sIVAClase = "label-red";
        ////Se compara la retención
        //if (((float.Parse(objFactura.sRetencion) - float.Parse(objFactura.sRetencionXML)) > -1.0) && ((float.Parse(objFactura.sRetencion) - float.Parse(objFactura.sRetencionXML)) < 1.0))
        //    objFactura.sRetencionClase = "label-green";
        //else
        //    objFactura.sRetencionClase = "label-red";
        ////Se compara la descuento
        //if (((float.Parse(objFactura.sDescuento) - float.Parse(objFactura.sDescuentoXML)) > -1.0) && ((float.Parse(objFactura.sDescuento) - float.Parse(objFactura.sDescuentoXML)) < 1.0))
        //    objFactura.sDescuentoClase = "label-green";
        //else
        //    objFactura.sDescuentoClase = "label-red";
        ////Se compara el total
        //if (((float.Parse(objFactura.sTotal) - float.Parse(objFactura.sTotalXML)) > -1.0) && ((float.Parse(objFactura.sTotal) - float.Parse(objFactura.sTotalXML)) < 1.0))
        //    objFactura.sTotalClase = "label-green";
        //else
        //    objFactura.sTotalClase = "label-red";
    }

    /// <summary>
    /// Método para enviar correo
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_EnvioCorreoServicioInexistente(Factura objFactura)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //sQuery para validar embalajes
            string sQuery = "SELECT (SELECT cc.concepto FROM cConcepto cc WHERE cc.idConcepto=tpsc.idConcepto) FROM tProvServicioConcepto tpsc WHERE tpsc.idProvServicioConcepto=" + objFactura.iIdServicio;
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            //consulta de usuarios admin
            //string sQuery = "";
            //string toEmail = objConexion.ejecutarConsultaRegistroSimple(sQuery)[1];
            //inicia clase email
            Email objEmail = new Email("Servicio");
            objEmail.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.High);
            //agrega destinos
            objEmail._AddTo("armando@vlca.mx");
            objEmail._AddCC("ccamacho@lcamx.com");
            //agrega cuerpo del correo
            objEmail._AddBody("<div style='color: #8a6d3b;background-color: #fcf8e3;border-color: #faebcc;' class='text-center'>El concepto \"" + sRes[1] + "\" no esta registrado. Favor de registrarlo y enviarlo a NAD Smart Invoice.</div>");
            //envia email
            objEmail.sendMail();
            //Se retorna el resultado
            objFactura.iResultado = 1;
            objFactura.sMensaje = "Alerta enviada con éxito.";
        }
        catch (Exception ex)
        {
            objFactura.iResultado = 0;
            objFactura.sMensaje = ex.Message;
        }
    }

    public void fn_GuardarServicioConceptoN(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarServicioConceptoN", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdFactura", SqlDbType.Int, objFactura.iIdFactura.ToString());
                objConexion.agregarParametroSP("@iIdServicio", SqlDbType.Int, objFactura.iIdServicio.ToString());
                objConexion.agregarParametroSP("@iIdProvServicioConcepto", SqlDbType.Int, objFactura.iIdProvServicio.ToString());
                if (objFactura.iIdServicioFactura != 0)
                    objConexion.agregarParametroSP("@iIdServicioFactura", SqlDbType.Int, objFactura.iIdServicioFactura.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objFactura.iResultado = 1;
                    objFactura.sMensaje = "Servicio guardado con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objFactura.iResultado = 0;
                objFactura.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para obtener datos PDF
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ObtenerDatosPDF(Factura objFactura)
    {
        //instancia conexion
        Conexion objConexion = new Conexion();
        //consulta que verifica el estado de la factura
        string sQuery = " select noFactura from tFactura where idFactura = " + objFactura.iIdFactura + "";
        //arreglo de atributos a llenar
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objFactura.sNoFactura = sRes[1];

    }

    /// <summary>
    /// Método que valida si la factura puede ser cancelada
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ValidaCancelarFactura(Factura objFactura)
    {
        try {
            Conexion objConexion = new Conexion();
            objFactura.sMensaje = "";
            string MensajeError = "";


            // Confirmar estatus de la factura ---------------------------------------------------------------------------------------
            string sQuery = "select ce.nomEstatusFactura sContenido from tFactura tf join cEstatusFactura ce" +
                            " on tf.idEstatusFactura = ce.idEstatusFactura" +
                            " and ce.idEstatusFactura in(select idEstatusFactura from cEstatusFactura" +
                            " where nomEstatusFactura in ('Cancelada','En Proceso','Terminada'))" +
                            " where idFactura = " + objFactura.iIdFactura + "";
            //arreglo de atributos a llenar
            string[] sArrAtributos = new string[] { "sContenido" };
            //consulta la factura si esta no se puede cancelar
            string EstatusRespuesta=objConexion.ejecutaRecuperaObjeto<Factura>(sQuery, sArrAtributos, objFactura);
            //valida si esta en los estados que no se pueden cancelar
            if (EstatusRespuesta == "1")
            {
                if (objFactura.sContenido != "" && objFactura.sContenido != null)
                {
                    objFactura.iResultado = 1;
                    objFactura.sMensaje += "La factura con UUID: " + objFactura.sUUID + " no se puede cancelar porque se encuentra en estado " + objFactura.sContenido + "<br>";
                    objFactura.sContenido = "";
                }
            }
            else
            {
                MensajeError += EstatusRespuesta + "<br>";
            }
       
            
            // Confirmar estatus de la referencia de la factura ---------------------------------------------------------------------------------------

            sQuery = "select ts.refAdministrativa sSubReferencia, ce.nomEstatusReferencia sContenido from tFactura tf" +
                                    " join tSubReferencia ts on tf.idSubReferencia = ts.idSubReferencia" +
                                    " join cEstatusReferencia ce on ts.idEstatusReferencia = ce.idEstatusReferencia" +
                                    " and ce.idEstatusReferencia in (select cer.idEstatusReferencia from cEstatusReferencia cer" +
                                    " where cer.nomEstatusReferencia in ('LISTO PARA TARIFICAR'))" +
                                    " where tf.idFactura = " + objFactura.iIdFactura + " and tf.idSubReferencia = " + objFactura.iIdSubReferencia + "";
            //arreglo de atributos a llenar
            sArrAtributos = new string[] { "sSubReferencia", "sContenido" };
            //consulta la factura si esta no se puede cancelar
            string ReferenciaRespuesta = objConexion.ejecutaRecuperaObjeto<Factura>(sQuery, sArrAtributos, objFactura);
            //valida si la factura se puede cancelar
            if (ReferenciaRespuesta == "1")
            {
                if (objFactura.sContenido != "" && objFactura.sContenido != null)
                {
                    objFactura.iResultado = 1;
                    objFactura.sMensaje += "La factura con UUID: " + objFactura.sUUID + " no se puede cancelar" +
                                                  " porque la referencia " + objFactura.sSubReferencia + " a la que está asignada" +
                                                  " se encuentra en estado " + objFactura.sContenido + "<br>";
                    objFactura.sContenido = "";
                }
            }
            else
            {
                MensajeError += ReferenciaRespuesta+"<br>";
            }
            // Confirmar si la Factura esta vinculada a un complemento Pago ---------------------------------------------------------------------------------------

            sQuery = "SELECT 'No. '+TC.noComplementoPago+' UUID:'+ TC.UUID AS sContenido FROM tComplementoPago TC " +
                            "INNER JOIN tFactura TF ON TF.idComplementoPago = TC.idComplementoPago " +
                            "WHERE TC.idEstatusComplementoPago != '2'AND TF.idEstatusFactura IN (6,14,16,18,19,20) AND TF.idFactura = '" + objFactura.iIdFactura + "';";
            sArrAtributos = new string[] { "sContenido" };
            string ComplementoRespuesta = objConexion.ejecutaRecuperaObjeto<Factura>(sQuery, sArrAtributos, objFactura);
            if (ComplementoRespuesta == "1")
            {
                if (objFactura.sContenido != "" && objFactura.sContenido != null)
                {
                    objFactura.iResultado = 1;
                    objFactura.sMensaje += "La Factura con el UUID: " + objFactura.sUUID + " se encuentra relacionada al complemento de pago " + objFactura.sContenido;
                    objFactura.sContenido = "";
                }
            }
            else
            {
                MensajeError += ComplementoRespuesta + "<br>";
            }



            // Si no encontro ningun fallo
            if (ComplementoRespuesta == "1" && ReferenciaRespuesta == "1" && EstatusRespuesta == "1" && MensajeError == "")
            {
                //si existe alguna coincidencia 
                if(objFactura.iResultado == 1)
                {
                    objFactura.sContenido = "<div style='color: #8a6d3b;background-color: #fcf8e3;border-color: #faebcc;'>" +
                                       "" + objFactura.sMensaje + "" +
                                       "</div>";
                }
                else
                {
                    objFactura.iResultado = 2;
                    objFactura.sMensaje = "¿Está seguro que desea cancelar la factura: " + objFactura.sUUID + "?.";
                    objFactura.sContenido = "" + objFactura.sMensaje + "";
                }

            }
            else
            {
                objFactura.iResultado = 0;
                objFactura.sMensaje = "Excepción no controlada: "+MensajeError;
            }
            
            //--------------------------------------------------------------------------------------------------------------
            //try
            //{
            //    //instancia conexion
            //    Conexion objConexion = new Conexion();
            //    //consulta que verifica el estado de la factura
            //    string sQuery = "select ce.nomEstatusFactura sContenido from tFactura tf join cEstatusFactura ce" +
            //                    " on tf.idEstatusFactura = ce.idEstatusFactura" +
            //                    " and ce.idEstatusFactura in(select idEstatusFactura from cEstatusFactura" +
            //                    " where nomEstatusFactura in ('Cancelada','En Proceso','Terminada'))" +
            //                    " where idFactura = " + objFactura.iIdFactura + "";
            //    //arreglo de atributos a llenar
            //    string[] sArrAtributos = new string[] { "sContenido" };
            //    //consulta la factura si esta no se puede cancelar
            //    objConexion.ejecutaRecuperaObjeto<Factura>(sQuery, sArrAtributos, objFactura);
            //    //valida si esta en los estados que no se pueden cancelar
            //    if (objFactura.sContenido != "" && objFactura.sContenido != null)
            //    {
            //        //la factura no puede ser cancelada
            //        objFactura.iResultado = 1;
            //        objFactura.sMensaje = "La factura con UUID: " + objFactura.sUUID + " no se puede cancelar porque se encuentra en estado " + objFactura.sContenido + "";
            //        objFactura.sContenido = "<div style='color: #8a6d3b;background-color: #fcf8e3;border-color: #faebcc;'>" +
            //                                "" + objFactura.sMensaje + "" +
            //                                "</div>";
            //    }
            //    else
            //    {
            //        //consulta que verifica si la factura no puede cancelar
            //        sQuery = "select ts.refAdministrativa sSubReferencia, ce.nomEstatusReferencia sContenido from tFactura tf" +
            //                        " join tSubReferencia ts on tf.idSubReferencia = ts.idSubReferencia" +
            //                        " join cEstatusReferencia ce on ts.idEstatusReferencia = ce.idEstatusReferencia" +
            //                        " and ce.idEstatusReferencia in (select cer.idEstatusReferencia from cEstatusReferencia cer" +
            //                        " where cer.nomEstatusReferencia in ('LISTO PARA TARIFICAR'))" +
            //                        " where tf.idFactura = " + objFactura.iIdFactura + " and tf.idSubReferencia = " + objFactura.iIdSubReferencia + "";
            //        //arreglo de atributos a llenar
            //        sArrAtributos = new string[] { "sSubReferencia", "sContenido" };
            //        //consulta la factura si esta no se puede cancelar
            //        objConexion.ejecutaRecuperaObjeto<Factura>(sQuery, sArrAtributos, objFactura);
            //        //valida si la factura se puede cancelar
            //        if (objFactura.sContenido != "" && objFactura.sContenido != null)
            //        {
            //            //la factura no puede ser cancelada
            //            objFactura.iResultado = 1;
            //            objFactura.sMensaje = "La factura con UUID: " + objFactura.sUUID + " no se puede cancelar" +
            //                                  " porque la referencia " + objFactura.sSubReferencia + " a la que está asignada" +
            //                                  " se encuentra en estado " + objFactura.sContenido + "";
            //            objFactura.sContenido = "<div style='color: #8a6d3b;background-color: #fcf8e3;border-color: #faebcc;'>" +
            //                                    "" + objFactura.sMensaje + "" +
            //                                    "</div>";
            //        }
            //        else
            //        {
            //            objFactura.fn_ComprobarFacturaComplementoPgo(objFactura);
            //            if (objFactura.iResultado ==1)
            //            {
            //                objFactura.iResultado = 2;
            //                objFactura.sMensaje = "¿Está seguro que desea cancelar la factura: " + objFactura.sUUID + "?.";
            //                objFactura.sContenido = "" + objFactura.sMensaje + "";
            //            }
            //            else
            //            {
            //                objFactura.iResultado = 1;
            //                objFactura.sContenido = "<div style='color: #8a6d3b;background-color: #fcf8e3;border-color: #faebcc;'>" +
            //                                    "" + objFactura.sMensaje + "" +
            //                                    "</div>";
            //            }

            //        }
            //    }
        }
        catch (Exception ex)
        {
            objFactura.iResultado = 0;
            objFactura.sMensaje = "Excepción no controlada: " + ex.Message.ToString();
        }
    }

    public void fn_AgregarSolicitudFacturaGP(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_AgregarSolicitudFacturaGP", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdFactura", SqlDbType.Int, objFactura.iIdFactura.ToString());
                objConexion.agregarParametroSP("@arrIdSolicitud", SqlDbType.VarChar, objFactura.arrIdSolicitud + ",");
                objConexion.agregarParametroSP("@iTotal", SqlDbType.Int, objFactura.iTotal.ToString());
                objConexion.agregarParametroSP("@iIdGasto", SqlDbType.Int, objFactura.iIdGasto);
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objFactura.iResultado = 1;
                    objFactura.sMensaje = "Factura agregada con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objFactura.iResultado = 0;
                objFactura.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para desvincular la factura de una referencia
    /// </summary>
    /// <param name="objFactura"></param>
    /// <param name="iIdUsuario"></param>
    /// <param name="idEstatus"></param>
    public void fn_DesvincularFacturaReferencia(Factura objFactura, int iIdUsuario)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //string consulta 
            string sQuery = "update tFactura set idSubReferencia =  null where idFactura = " + objFactura.iIdFactura + "";
            //variable respuesta
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (sRes[0] == "1")
            {
                objFactura.iResultado = 1;
                objFactura.sMensaje = "Factura desvinculada de la referencia con éxito";
            }
            else
            {
                objFactura.iResultado = 0;
                objFactura.sMensaje = "Error al desvincular la factura de la referencia";
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objFactura.iResultado = 0;
            objFactura.sMensaje = "Excepción no controlada: " + ex.Message.ToString();
        }
    }


    /// <summary>
    /// Método para cancelar una factura
    /// </summary>
    /// <param name="objFactura"></param>
    /// <param name="iIdUsuario"></param>
    /// <param name="idEstatus"></param>
    public void fn_CancelarFactura(Factura objFactura, int iIdUsuario, int idEstatus)
    {
        try
        {
           
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_GuardarEstadoFactura", 0);
            string[] sResOut = new string[2];
                if (sRes == "1")
                {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@idFactura", SqlDbType.Int, objFactura.iIdFactura.ToString());
                    objConexion.agregarParametroSP("@idUsuario", SqlDbType.Int, iIdUsuario.ToString());
                    objConexion.agregarParametroSP("@sMotivo", SqlDbType.VarChar, objFactura.sMotivo);
                    objConexion.agregarParametroSP("@idEstatus", SqlDbType.Int, idEstatus.ToString());
                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[0] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objFactura.iResultado = 1;
                        objFactura.sMensaje = "La factura se canceló con éxito.";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objFactura.iResultado = 2;
                        objFactura.sMensaje = "Error al cancelar la factura:" + sResOut[0];
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objFactura.iResultado = 2;
                    objFactura.sMensaje = "Error al cancelar la factura:" + ex.Message.ToString();
                }
             }
            
         
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objFactura.iResultado = 0;
            objFactura.sMensaje = "Excepción no controlada: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para generar tabla facturas no cargadas
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_GenerarTablaFacturas(Factura objReferencia)
    {
        //Se verifica el contenido
        if (objReferencia.sContenido != "0")
        {
            /*
            //Consulta para obtener datos
            string sQuery = " select sUuid,sNoFactura,sFechaFactura,sConceptoTipoPago,sMoneda," +
                            " sNomEstatusFactura,sFecha,sUsuario,sColor,idFactura,idEstatusFactura" +
                            " from" +
                            " (" +
                            " select tf.UUID sUuid,tf.noFactura sNoFactura,tf.fechaFactura sFechaFactura," +
                            " isnull(ct.conceptoTipoPago,'') sConceptoTipoPago,tf.moneda sMoneda," +
                            " cef.nomEstatusFactura sNomEstatusFactura," +
                            " (select top 1 convert(date,tlf.fecha) from tLogFactura tlf where tf.idFactura = tlf.idFactura" +
                            " order by tlf.fecha desc) sFecha," +
                            " (select top 1 tu.nomUsuario+' '+tu.apMaterno from tUsuarios tu join tLogFactura tlf " +
                            " on tu.idUsuario = tlf.idUsuario" +
                            " where tlf.idFactura = tf.idFactura order by tlf.fecha desc) sUsuario," +
                            " cef.color sColor,tf.idFactura,tf.idEstatusFactura" +
                            " from tFactura tf" +
                            " left join cTipoPago ct on tf.idTipoPago = ct.idTipoPago" +
                            " join cEstatusFactura cef on cef.idEstatusFactura = tf.idEstatusFactura" +
                            " group by tf.UUID,tf.noFactura,tf.fechaFactura,ct.conceptoTipoPago,tf.moneda," +
                            " cef.nomEstatusFactura,cef.color,tf.idFactura,tf.idEstatusFactura" +
                            " ) t1" +
                            " " + objReferencia.sContenido;

            */

            string sQuery = @"
          SELECT tf.UUID sUuid,tf.noFactura sNoFactura,tf.fechaFactura sFechaFactura, isnull(ct.conceptoTipoPago,'') sConceptoTipoPago,
         tf.moneda sMoneda, 
         cef.nomEstatusFactura sNomEstatusFactura, 
         convert(date,tlf.fecha) AS sFecha, 
         (SELECT tu.nomUsuario+' '+tu.apMaterno from tUsuarios tu WHERE tu.idUsuario = tlf.idUsuario) 
         sUsuario, cef.color sColor,tf.idFactura,tf.idEstatusFactura 
         FROM tFactura tf 
         INNER join cTipoPago ct on tf.idTipoPago = ct.idTipoPago 
         INNER join cEstatusFactura cef on cef.idEstatusFactura = tf.idEstatusFactura
         INNER JOIN tLogFactura tlf ON tf.idFactura = tlf.idFactura" + objReferencia.sContenido;


            //WHERE  convert(date,tlf.fecha) between '2022-08-31' and '2022-09-01'  and tf.idEstatusFactura=6
            //AND tf.idSubReferencia IN (SELECT idSubReferencia FROM tSubReferencia WHERE refOperativa = 'Q00456/20')

            //Se crea la variable para almacenar datos
            DataSet dsDatos;
            //Se instancia la clase conexión
            Conexion objConexion = new Conexion();
            //Se ejecuta la consulta para obtener los embalajes
            dsDatos = objConexion.ejecutarConsultaRegistroMultiplesDataSet(sQuery, "referencias");
            //Se abre la tabla
            objReferencia.sContenido = "<table class='table datatable table-responsive' id='htblReferencias' border='1' bordercolor='#ddd' style='border-radius: 15px !important;'>";
            //Se crea el encabezado
            objReferencia.sContenido += "<thead class='theadHistorial'>" +
                    "<tr>" +
                        "<th style='width:16%'>UUID</th>" +
                        "<th style='width:12%'>NoFactura</th>" +
                        "<th style='width:12%'>Fecha entrada</th>" +
                        "<th style='width:12%'>Tipo Pago</th>" +
                        "<th style='width:12%'>Moneda</th>" +
                        "<th style='width:12%'>Estatus</th>" +
                        "<th style='width:12%'>Fecha</th>" +
                        "<th style='width:12%'>Usuario</th>" +
                    "</tr>" +
                "</thead>";
            //Se abre el body
            objReferencia.sContenido += "<tbody>";
            //Se verifica que se tengan embalajes asignados
            if (dsDatos.Tables["referencias"].Rows.Count > 0)
            {
                foreach (DataRow registro in dsDatos.Tables["referencias"].Rows)
                {
                    //Se crea la referencia
                    objReferencia.sContenido += "<tr id='" + registro["idFactura"] + "' style='background-color:#fff;' onclick='fn_ToggleDatatable(this.id)'>" +
                            "<td style='width:16%;' id='td-" + registro["idFactura"] + "' class='" + registro["sColor"] + " tdMadre'><span class='fa fa-caret-right " + registro["sColor"] + "'></span> " + registro["sUuid"] + "</td>" +
                            "<td style='width:12%' class='tdMadre'>" + registro["sNoFactura"] + "</td>" +
                            "<td style='width:12%' class='tdMadre'>" + registro["sFechaFactura"] + "</td>" +
                            "<td style='width:12%' class='tdMadre'>" + registro["sConceptoTipoPago"] + "</td>" +
                            "<td style='width:12%' class='tdMadre'>" + registro["sMoneda"] + "</td>" +
                            "<td style='width:12%' class='tdMadre'>" + registro["sNomEstatusFactura"] + "</td>" +
                            "<td style='width:12%' class='tdMadre'>" + registro["sfecha"] + "</td>" +
                            "<td style='width:12%' class='tdMadre'>" + registro["sUsuario"] + "</td>" +
                     //   "</tr>";
                     "<tr>" +
                        "<td class='collapse R-" + registro["idFactura"] + "' colspan='8'>" +
                            "<table class='table' id='ts"+ registro["idFactura"] + "'>" +
                                "<tbody>" +
                                "<tr style='background-color:#ddd;'>" +
                                    "<td style='width:16%' class='td-listoFacturar'></td>" +
                                    "<td style='width:12%'></td>" +
                                    "<td style='width:12%'></td>" +
                                    "<td style='width:12%'></td>" +
                                    "<td style='width:12%'></td>" +
                                    "<td style='width:12%'></td>" +
                                    "<td style='width:12%'></td>" +
                                    "<td style='width:12%'></td>" +
                                "</tr>" +
                                "</tbody>" +
                            "</table>" +
                        "</td>" +
                    "</tr>";

                    //Se crean las subreferencias
                    //Consulta para obtener datos
                    /*sQuery = "select tf.UUID sUuid,tf.noFactura sNoFactura,tf.fechaFactura sFechaFactura,ct.conceptoTipoPago sConceptoTipoPago,tf.moneda sMoneda," +
                             " cef.nomEstatusFactura sNomEstatusFactura,tlf.fecha sFecha,tu.nomUsuario+' '+tu.apPaterno sUsuario,cef.color sColor,tf.idFactura," +
                             " tlf.idLogFactura" +
                             " from tLogFactura tlf" +
                             " left join tFactura tf on tlf.idFactura = tf.idFactura" +
                             " left join cTipoPago ct on tf.idTipoPago = ct.idTipoPago" +
                             " left join cEstatusFactura cef on cef.idEstatusFactura = tlf.idEstatusFactura" +
                             " left join tUsuarios tu on tu.idUsuario = tlf.idUsuario" +
                             " where tf.idFactura = " + registro["idFactura"] + "" +
                             " order by tlf.fecha desc";*/
                    /*
                    sQuery = @"

                             SELECT tf.UUID sUuid,tf.noFactura sNoFactura,tf.fechaFactura sFechaFactura,ct.conceptoTipoPago sConceptoTipoPago,tf.moneda sMoneda, cef.nomEstatusFactura sNomEstatusFactura,
                            tlf.fecha sFecha,tu.nomUsuario+' '+tu.apPaterno sUsuario,cef.color sColor,tf.idFactura, tlf.idLogFactura 
                            from tLogFactura tlf 
                            INNER join tFactura tf on tlf.idFactura = tf.idFactura 
                            INNER join cTipoPago ct on tf.idTipoPago = ct.idTipoPago 
                            INNER join cEstatusFactura cef on cef.idEstatusFactura = tlf.idEstatusFactura 
                            INNER join tUsuarios tu on tu.idUsuario = tlf.idUsuario 
                            WHERE tf.idFactura = " + registro["idFactura"] + " order by tlf.fecha desc";
                    
                    //Se crea la variable para almacenar datos
                    DataSet dsDatos1;
                    //Se ejecuta la consulta para obtener los embalajes
                    dsDatos1 = objConexion.ejecutarConsultaRegistroMultiplesDataSet(sQuery, "subreferencias");
                    //Se verifica que se tengan embalajes asignados
                    if (dsDatos1.Tables["subreferencias"].Rows.Count > 0)
                    {
                        foreach (DataRow registro1 in dsDatos1.Tables["subreferencias"].Rows)
                        {
                            //Se crea la subreferencia
                            objReferencia.sContenido += "<tr>" +
                                "<td class='collapse R-" + registro["idFactura"] + "' colspan='8'>" +
                                    "<table class='table'>" +
                                        "<tbody>" +
                                            "<tr style='background-color:#ddd;'>" +
                                                "<td style='width:16%' class='" + registro1["sColor"] + "'>" + registro1["sUuid"] + "</td>" +
                                                "<td style='width:12%'>" + registro1["sNoFactura"] + "</td>" +
                                                "<td style='width:12%'>" + registro1["sFechaFactura"] + "</td>" +
                                                "<td style='width:12%'>" + registro1["sConceptoTipoPago"] + "</td>" +
                                                "<td style='width:12%'>" + registro1["sMoneda"] + "</td>" +
                                                "<td style='width:12%'>" + registro1["sNomEstatusFactura"] + "</td>" +
                                                "<td style='width:12%'>" + registro1["sfecha"] + "</td>" +
                                                "<td style='width:12%'>" + registro1["sUsuario"] + "</td>" +
                                            "</tr>" +
                                        "</tbody>" +
                                    "</table>" +
                                "</td>" +
                            "</tr>";
                        }
                    }*/
                }
            }
            else
            {
                objReferencia.sContenido += "<tr style='background-color:#fff;'><td colspan='8' class='text-center'><b>No hay datos para mostrar</b></td></tr>";
            }
            //Se cierra el body
            objReferencia.sContenido += "</tbody>";
            //Se crea footer
            objReferencia.sContenido += "<tfoot class='tfootHistorial'><tr><td colspan='8'></td></tr></tfoot>";
            //Se cierra la tabla
            objReferencia.sContenido += "</table>";
        }
        else
        {
            //Se crea contenido inicio
            objReferencia.sContenido = "<div style='color: #3c763d; background-color: #90C63D; border-color: #d6e9c6;font-size:20px;border-radius: 5px;' class='text-center'><b>Seleccione un número de factura</b></div>";
        }
    }

    public void fn_enviarASunGP(Factura objFactura)
    {
        Conexion objConexion = new Conexion();
        string sRes = objConexion.generarSP("pa_EnviarFacturaGPSUN", 0);
        string[] sResOut;
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdFactura", SqlDbType.Int, objFactura.iIdFactura.ToString());
                objConexion.agregarParametroSP("@fTipoCambio", SqlDbType.Float, objFactura.fTipoCambio.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objFactura.iResultado = 1;
                    objFactura.sMensaje = "La factura se envió correctamente a SUN";

                }
                else
                {
                    //Se retorna el mensaje de error
                    objFactura.iResultado = 2;
                    objFactura.sMensaje = "Error al enviar la factura a SUN: " + sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objFactura.iResultado = 2;
                objFactura.sMensaje = "Excepción no controlada:" + ex.Message.ToString();
            }
        }
    }

    /// <summary>
    /// Método para eliminar el log de una factura que no se cargó correctamente
    /// </summary>
    /// <param name="objFactura"></param>
    /// <param name="iIdArchivoFactura"></param>
    public void fn_EliminarRegistroLog(Factura objFactura, int iIdArchivoFactura)
    {
        try
        {
            //instancia clase conexion
            Conexion objConexion = new Conexion();
            //query sql a ejecutar
            string sQuery = "delete tArchivosFactura where idArchivosFactura = " + iIdArchivoFactura + "";
            //variable para obtener la respuesa
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (sRes[0] == "1")
            {
                //query sql a ejecutar
                sQuery = "delete tLogCargaFactura where idArchivosFactura = " + iIdArchivoFactura + "";
                //variable para obtener la respuesa
                sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                if (sRes[0] == "1")
                {
                    //error al borra el log de carga
                    objFactura.iResultado = 1;
                    objFactura.sMensaje = "Log de carga borrado con éxito.";
                }
                else
                {
                    //error al borra el log de carga
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = "Error al borra el log Factura: " + sRes[1];
                }
            }
            else
            {
                //error al borra el log de carga
                objFactura.iResultado = 0;
                objFactura.sMensaje = "Error al borra el log Factura: " + sRes[1];
            }
        }
        catch (Exception ex)
        {
            //manda mensaje de error
            objFactura.iResultado = 0;
            objFactura.sMensaje = "Error al borra el log Factura: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para aplicar o cancelar IVA
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_AplicarCancelarIVA(Factura objFactura)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_AplicarCancelarIVA", 0);
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@iIdServicioFactura", SqlDbType.Int, objFactura.iIdServicioFactura.ToString());
                    objConexion.agregarParametroSP("@iType", SqlDbType.Int, objFactura.iType.ToString());
                    //Se ejecuta el SP
                    sRes = objConexion.ejecutarProc();
                    if (sRes == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objFactura.iResultado = 1;
                        if (objFactura.iType == 1)
                            objFactura.sMensaje = "IVA aplicado con éxito.";
                        else
                            objFactura.sMensaje = "IVA cancelado con éxito.";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objFactura.iResultado = 2;
                        if (objFactura.iType == 1)
                            objFactura.sMensaje = "Error al aplicar IVA: " + sRes;
                        else
                            objFactura.sMensaje = "Error al cancelar IVA: " + sRes;
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objFactura.iResultado = 2;
                    objFactura.sMensaje = "Excepción no controlada:" + ex.Message.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objFactura.iResultado = 0;
            objFactura.sMensaje = "Excepción no controlada: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para aplicar o cancelar retencion
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_AplicarCancelarRetencion(Factura objFactura)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_AplicarCancelarRetencion", 0);
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@iIdServicioFactura", SqlDbType.Int, objFactura.iIdServicioFactura.ToString());
                    objConexion.agregarParametroSP("@iType", SqlDbType.Int, iType.ToString());
                    //Se ejecuta el SP
                    sRes = objConexion.ejecutarProc();
                    if (sRes == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objFactura.iResultado = 1;
                        if (objFactura.iType == 1)
                            objFactura.sMensaje = "Retención aplicada con éxito.";
                        else
                            objFactura.sMensaje = "Retención cancelada con éxito.";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objFactura.iResultado = 2;
                        if (objFactura.iType == 1)
                            objFactura.sMensaje = "Error al aplicar retención: " + sRes;
                        else
                            objFactura.sMensaje = "Error al cancelar retención: " + sRes;
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objFactura.iResultado = 2;
                    objFactura.sMensaje = "Error al cancelar la factura:" + ex.Message.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objFactura.iResultado = 0;
            objFactura.sMensaje = "Excepción no controlada: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para guardar descuento
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_GuardarDescuento(Factura objFactura)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_GuardarDescuentoFactura", 0);
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@iIdServicioFactura", SqlDbType.Int, objFactura.iIdServicioFactura.ToString());
                    objConexion.agregarParametroSP("@fDescuento", SqlDbType.Float, fDescuento.ToString());
                    //Se ejecuta el SP
                    sRes = objConexion.ejecutarProc();
                    if (sRes == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objFactura.iResultado = 1;
                        objFactura.sMensaje = "Descuento aplicado con éxito.";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objFactura.iResultado = 2;
                        objFactura.sMensaje = sRes;
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objFactura.iResultado = 2;
                    objFactura.sMensaje = "Error al guardar el descuento de la factura:" + ex.Message.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objFactura.iResultado = 0;
            objFactura.sMensaje = "Excepción no controlada: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para obtener los datos de la factura
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ObtenerDatosFiscales(Factura objFactura)
    {
        try
        {
            //inicia conexion
            Conexion objConexion = new Conexion();
            //arreglo de atributos
            string[] aAtributos = new string[] { "sNoFactura", "sPedimento", "sObservaciones" };
            //inicia query
            string sQuery = " select top 1 " +
                            " (select STUFF( (SELECT CAST(',' AS varchar(MAX)) + CONVERT(varchar,tfacs.noFactura) " +
                            " FROM tSubReferencia tsubs " +
                            " join tFactura tfacs on tsubs.idSubReferencia = tfacs.idSubReferencia " +
                            " where  tfacs.idSubReferencia = tSR.idSubReferencia " +
                            " ORDER BY tfacs.noFactura FOR XML PATH('') ), 1, 1, '') ) as sNoFactura, " +
                            " convert(varchar,ca.aduana)+'-'+convert(varchar,cp.patente)+'-'+convert(varchar,tSR.pedimento) as sPedimento, " +
                            " (select observaciones  from tPedimento tP where tP.idSubReferencia = tSR.idSubReferencia) as sObservaciones   " +
                            " from tSubReferencia tSR " +
                            " left join cAduana ca on ca.idAduana = tSR.idAduana " +
                            " left join cPatente cp on cp.idPatente = tSR.idPatente  " +
                            " where tSR.idSubReferencia in (select idSubReferencia from tFolioTransitorioSubReferencia where idFolioTransitorio = " + objFactura.iIdFolioT + " ) ";

            //realiza consulta
            string sRes = objConexion.ejecutaRecuperaObjeto<Factura>(sQuery, aAtributos, objFactura);
            //valida cosulta
            if (sRes == "1")
            {
                //Mensajes de exito
                objFactura.iResultado = 1;
                objFactura.sMensaje = "Consultado correctamente";
            }
            else
            {
                //Mensajes de error
                objFactura.iResultado = 0;
                objFactura.sMensaje = "Error al consultar facturas: " + sRes;
            }
        }
        catch (Exception ex)
        {
            //Mensajes de error
            objFactura.iResultado = 0;
            objFactura.sMensaje = "Exception al consultar facturas: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para obtener los datos de la factura
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ObtenerDatosFiscalesSubReferencia(Factura objFactura)
    {
        try
        {
            //inicia conexion
            Conexion objConexion = new Conexion();
            //arreglo de atributos
            string[] aAtributos = new string[] { "sNoFactura", "sPedimento" };
            //inicia query
            string sQuery = "select" +
                            " (select STUFF(" +
                            " (SELECT CAST(',' AS varchar(MAX)) + CONVERT(varchar,tfacs.noFactura)" +
                            " FROM tSubReferencia tsubs join tFactura tfacs on tsubs.idSubReferencia = tfacs.idSubReferencia" +
                            " where  tsubs.idSubReferencia = tsub.idSubReferencia" +
                            " ORDER BY tfacs.noFactura" +
                            " FOR XML PATH('')" +
                            " ), 1, 1, '')" +
                            " ) as sNoFactura," +
                            " convert(varchar,ca.aduana)+'-'+convert(varchar,cp.patente)+'-'+convert(varchar,tsub.pedimento) as sPedimento" +
                            " from tReferencia tr" +
                            " join tSubReferencia tsub on tr.idReferencia = tsub.idReferencia" +
                            " join tFactura tfac on tsub.idSubReferencia = tfac.idSubReferencia" +
                            " left join cAduana ca on ca.idAduana = tsub.idAduana" +
                            " left join cPatente cp on cp.idPatente = tsub.idPatente" +
                            " where tsub.idSubReferencia = " + objFactura.iIdReferencia + "" +
                            " and tr.refAdministrativa = tsub.refAdministrativa";
            //realiza consulta
            string sRes = objConexion.ejecutaRecuperaObjeto<Factura>(sQuery, aAtributos, objFactura);
            //valida cosulta
            if (sRes == "1")
            {
                //Mensajes de exito
                objFactura.iResultado = 1;
                objFactura.sMensaje = "Consultado correctamente";
            }
            else
            {
                //Mensajes de error
                objFactura.iResultado = 0;
                objFactura.sMensaje = "Error al consultar facturas: " + sRes;
            }
        }
        catch (Exception ex)
        {
            //Mensajes de error
            objFactura.iResultado = 0;
            objFactura.sMensaje = "Exception al consultar facturas: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para relacionar facturas con la solicitud de transferencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_AgregarSolicitudFactura(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_AgregarSolicitudFactura", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdFactura", SqlDbType.Int, objFactura.iIdFactura.ToString());
                objConexion.agregarParametroSP("@arrIdSolicitud", SqlDbType.VarChar, objFactura.arrIdSolicitud + ",");
                objConexion.agregarParametroSP("@iTotal", SqlDbType.Int, objFactura.iTotal.ToString());
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objFactura.iIdSubReferencia);
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objFactura.iResultado = 1;
                    objFactura.sMensaje = "Factura agregada con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objFactura.iResultado = 0;
                objFactura.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para Generar reporte de Facturas
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_GeneraReporteFactura(Factura objFactura)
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
            string sRutaArchivoError = HttpContext.Current.Server.MapPath("../../Documentos/GastosPropios/Reportes/ReporteDF/ReporteDetalleFacturas" + sFecha + ".xlsx");
            ExcelPackage objReporteExcel = new ExcelPackage(new FileInfo(sRutaArchivoError));
            var objHojaReporte = objReporteExcel.Workbook.Worksheets.Add("Reporte");
            this.sRuta = "../../Documentos/GastosPropios/Reportes/ReporteDF/ReporteDetalleFacturas" + sFecha + ".xlsx";

            // Se llena lista con columnas para excel.
            lstColumnasExcel.Add("UUID");
            lstColumnasExcel.Add("Serie Factura");
            lstColumnasExcel.Add("NoFactura");
            lstColumnasExcel.Add("Cliente");
            lstColumnasExcel.Add("RFC Proveedor");
            lstColumnasExcel.Add("Proveedor");
            lstColumnasExcel.Add("Fecha factura");
            lstColumnasExcel.Add("Tipo pago");
            lstColumnasExcel.Add("Monto total");
            lstColumnasExcel.Add("Estatus");
            lstColumnasExcel.Add("Forma Pago");
            lstColumnasExcel.Add("Concepto");
            lstColumnasExcel.Add("Servicio");
            lstColumnasExcel.Add("Subtotal");
            lstColumnasExcel.Add("Cantidad");
            lstColumnasExcel.Add("IVA");
            lstColumnasExcel.Add("ISR");
            lstColumnasExcel.Add("Retención");
            lstColumnasExcel.Add("Total");
            lstColumnasExcel.Add("Referencia administrativa");
            lstColumnasExcel.Add("Referencia operativa");
            lstColumnasExcel.Add("Fecha entrada");
            lstColumnasExcel.Add("Folio SS CXP");
            lstColumnasExcel.Add("Folio FDC");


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

            DateTime objFechaFact = this.sFechaEntrada != null && this.sFechaEntrada != "" ? DateTime.Parse(this.sFechaFactura) : DateTime.Parse("01/01");


            if (!objFactura.sSubReferencia.Equals("") && objFactura.sSubReferencia != null) sCadena += "AND idSubReferencia =" + sSubReferencia + " ";
            if (!objFactura.sUUID.Equals("") && objFactura.sUUID != null) sCadena += "AND UUID LIKE ('%" + this.sUUID + "%') ";
            if (!objFactura.sNoFactura.Equals("") && objFactura.sNoFactura != null) sCadena += "AND  NoFactura LIKE ('%" + this.sNoFactura + "%') ";
            if (!objFactura.sCliente.Equals("") && objFactura.sCliente != null) sCadena += "AND idCliente in  (SELECT tc.idCliente FROM tCliente tc WHERE nomCliente LIKE '%" + this.sCliente + "%') ";
            if (!objFactura.sProveedor.Equals("") && objFactura.sProveedor != null) sCadena += "AND idProveedor in  (SELECT tp.idProveedor FROM tProveedor tp WHERE nomProveedor LIKE '%" + this.sProveedor + "%') ";
            if (!objFactura.sFechaFactura.Equals("") && objFactura.sFechaFactura != null) sCadena += "AND  FechaFactura LIKE ('%" + objFechaFact.ToString("yyyy-MM-dd") + "%') ";
            
            
            
            if (!objFactura.sTipoPago.Equals("") && objFactura.sTipoPago != null) sCadena += "AND conceptoTipoPago  LIKE '%" + this.sTipoPago + "%' ";
            if (!objFactura.sEstatusFactura.Equals("") && objFactura.sEstatusFactura != null) sCadena += "AND  nomEstatusFactura  LIKE '%" + this.sEstatusFactura + "%' ";
            if (!objFactura.sFormaPago.Equals("") && objFactura.sFormaPago != null) sCadena += "AND conceptoFormaPago LIKE '%" + this.sFormaPago + "%' ";
            

            if (!objFactura.sMonto.Equals("") && objFactura.sMonto != null) sCadena += "AND monto LIKE ('%" + this.sMonto + "%') ";
            if (!objFactura.sRefAdministrativa.Equals("") && objFactura.sRefAdministrativa != null && objFactura.sRefAdministrativa != "undefined") sCadena += "AND  idSubReferencia in  (SELECT tsubr.idSubReferencia FROM tSubReferencia tsubr WHERE refAdministrativa LIKE '%" + this.sRefAdministrativa + "%') ";

            if (!objFactura.sFechaEntrada.Equals("") && objFactura.sFechaEntrada != null) sCadena += "AND  ( tf.idFactura in (select idFactura from tLogFactura where CONVERT(VARCHAR(10),fecha,103) LIKE '%" + this.sFechaEntrada + "%' ) or idCarga in (SELECT idCarga FROM tCarga tc WHERE CONVERT(VARCHAR(10),tc.fechaCarga,103) LIKE '%" + this.sFechaEntrada + "%') ) ";
            

            //// Consulta a vista con el listado de órdenes de compra, dependiendo de id Oficina.
            /*
            sQuery = @"		 SELECT tf.UUID  AS sUUID, 
                tf.serie AS sSerieFactura,
                tf.noFactura AS sNoFactura,  
                (SELECT tc.nomCliente FROM tCliente tc WHERE tc.idCliente=tf.idCliente) AS sCliente, 
                (SELECT tp.rfc FROM tProveedor tp WHERE tp.idProveedor=tf.idProveedor) AS sRFCProveedor,
                (SELECT tp.nomProveedor FROM tProveedor tp WHERE tp.idProveedor=tf.idProveedor) AS sProveedor, 
                CONVERT(VARCHAR(10),tf.fechaFactura,103) AS sFechaFactura, 
                (SELECT tf.conceptoTipoPago ) AS sTipoPago,  
                CASE WHEN tf.monto is not null THEN '$' + CONVERT(VArCHAR(50),tf.monto) ELSE CONVERT(VArCHAR(50),tf.monto) END AS sMontoTotal, 
                (tf.nomEstatusFactura) AS sEstatus, 
                (tf.conceptoFormaPago) AS sFormaPago, 
                (select tpsc.concepto from tProvServicioConcepto tpsc where tpsc.idProvServicioConcepto=tsf.idProvServicioConcepto) AS sConcepto, 
                (select tpsc.cveSunServicio +' - ' + tpsc.descripcion  from tProvServicioConcepto tpsc where tpsc.idProvServicioConcepto=tsf.idProvServicioConcepto) AS sServicio, 
                (select '$'+CONVERT(VARCHAR,sum(subtotal)) from tServicioFactura where idFactura = tf.idFactura and idProvServicioConcepto=tsf.idProvServicioConcepto) as sSubtotal, 
                (select sum(cantidad) from tServicioFactura where idFactura = tf.idFactura and idProvServicioConcepto=tsf.idProvServicioConcepto) as sCantidad, 
                (select '$'+CONVERT(VARCHAR,sum(iva)) from tServicioFactura where idFactura = tf.idFactura and idProvServicioConcepto=tsf.idProvServicioConcepto) as sIVA, 
                (select '$'+CONVERT(VARCHAR,sum(isr)) from tServicioFactura where idFactura = tf.idFactura and idProvServicioConcepto=tsf.idProvServicioConcepto) as sISR, 
                (select '$'+CONVERT(VARCHAR,sum(retencion)) from tServicioFactura where idFactura = tf.idFactura and idProvServicioConcepto=tsf.idProvServicioConcepto) as sRetencion, 
                (select '$'+CONVERT(VARCHAR,sum(total)) from tServicioFactura where idFactura = tf.idFactura and idProvServicioConcepto=tsf.idProvServicioConcepto) as sTotal, 
                (SELECT TOP 1 tsubr.refAdministrativa FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia=tf.idSubReferencia) AS sReferenciaAdministrativa, 
                (SELECT TOP 1 tsubr.refOperativa FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia=tf.idSubReferencia) AS sReferenciaOperativa, 
                case when tf.UUID = tf.noFactura  then (select CONVERT(VARCHAR(10),tlF.fecha,103) from tLogFactura  tlF where tlF.idFactura = tf.idFactura and tlF.observacion = 'Factura ingresada') 
                else (SELECT CONVERT(VARCHAR(10),tcarga.fechaCarga,103) FROM tCarga tcarga WHERE tcarga.idCarga=tf.idCarga) end AS sFechaEntrada, 
                isnull(tf.numDiarioCXP,'') as sNumDiarioCXP, 
                isnull(tf.folioFDC,'') as sFolioFDC  
                FROM tFactura tf 
                INNER join tServicioFactura tsf on tsf.idFactura=tf.idFactura 
                WHERE tf. nomEstatusFactura != 'Cancelada' " + sCadena;
            */
            sQuery = @"             		
            SELECT tf.UUID  AS sUUID, 
                tf.serie AS sSerieFactura,
                tf.noFactura AS sNoFactura,  
                (SELECT tc.nomCliente FROM tCliente tc WHERE tc.idCliente=tf.idCliente) AS sCliente, 
                (SELECT tp.rfc FROM tProveedor tp WHERE tp.idProveedor=tf.idProveedor) AS sRFCProveedor,
                (SELECT tp.nomProveedor FROM tProveedor tp WHERE tp.idProveedor=tf.idProveedor) AS sProveedor, 
                CONVERT(VARCHAR(10),tf.fechaFactura,103) AS sFechaFactura, 
                (SELECT conceptoTipoPago FROM cTipoPago WHERE idTipoPago =  tf.idTipoPago ) AS sTipoPago,  
                CASE WHEN tf.monto is not null THEN '$' + CONVERT(VArCHAR(50),tf.monto) ELSE CONVERT(VArCHAR(50),tf.monto) END AS sMontoTotal, 
                (SELECT nomEstatusFactura FROM cEstatusFactura WHERE idEstatusFactura = tf.idEstatusFactura) AS sEstatus, 
                (SELECT conceptoFormaPago FROM cFormaPagoFactura WHERE idFormaPago = tf.idFormaPago) AS sFormaPago, 
                ( (SELECT concepto FROM cConcepto WHERE idConcepto =  (SELECT tpsc.idConcepto from tProvServicioConcepto tpsc where tpsc.idProvServicioConcepto=tsf.idProvServicioConcepto))) AS sConcepto, 
                ((SELECT cs.cveSunServicio +' - ' + cs.descripcion FROM cServicio cs WHERE cs.idServicio = (SELECT tpsc.idServicio from tProvServicioConcepto tpsc where tpsc.idProvServicioConcepto=tsf.idProvServicioConcepto) )  ) AS sServicio, 
                (select '$'+CONVERT(VARCHAR,sum(subtotal)) from tServicioFactura where idFactura = tf.idFactura and idProvServicioConcepto=tsf.idProvServicioConcepto) as sSubtotal, 
                (select sum(cantidad) from tServicioFactura where idFactura = tf.idFactura and idProvServicioConcepto=tsf.idProvServicioConcepto) as sCantidad, 
                (select '$'+CONVERT(VARCHAR,sum(iva)) from tServicioFactura where idFactura = tf.idFactura and idProvServicioConcepto=tsf.idProvServicioConcepto) as sIVA, 
                (select '$'+CONVERT(VARCHAR,sum(isr)) from tServicioFactura where idFactura = tf.idFactura and idProvServicioConcepto=tsf.idProvServicioConcepto) as sISR, 
                (select '$'+CONVERT(VARCHAR,sum(retencion)) from tServicioFactura where idFactura = tf.idFactura and idProvServicioConcepto=tsf.idProvServicioConcepto) as sRetencion, 
                (select '$'+CONVERT(VARCHAR,sum(total)) from tServicioFactura where idFactura = tf.idFactura and idProvServicioConcepto=tsf.idProvServicioConcepto) as sTotal, 
                (SELECT TOP 1 tsubr.refAdministrativa FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia=tf.idSubReferencia) AS sReferenciaAdministrativa, 
                (SELECT TOP 1 tsubr.refOperativa FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia=tf.idSubReferencia) AS sReferenciaOperativa, 
                case when tf.UUID = tf.noFactura  then (select CONVERT(VARCHAR(10),tlF.fecha,103) from tLogFactura  tlF where tlF.idFactura = tf.idFactura and tlF.observacion = 'Factura ingresada') 
                else (SELECT CONVERT(VARCHAR(10),tcarga.fechaCarga,103) FROM tCarga tcarga WHERE tcarga.idCarga=tf.idCarga) end AS sFechaEntrada, 
                isnull(tf.numDiarioCXP,'') as sNumDiarioCXP, 
                isnull(tf.folioFDC,'') as sFolioFDC  
                FROM tFactura tf 
                INNER join tServicioFactura tsf on tsf.idFactura=tf.idFactura 
                WHERE tf.idEstatusFactura IN (SELECT idEstatusFactura FROM cEstatusFactura WHERE nomEstatusFactura != 'Cancelada') " +sCadena;


            //Se instancia la clase conexion
            //Conexion_Consulta objConexion_Consulta = new Conexion_Consulta();
            
            //Se obtienen los valores de las etiquetas
            //objDatos = objConexion_Consulta.ejecutarConsultaRegistroMultiplesData(sQuery);
            objDatos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);

            // Se obtiene el número de filas que contiene el datable
            numFilas = objDatos.Rows.Count;
            // Llena excel con la información de la vista.
            foreach (DataRow objFila in objDatos.Rows)
            {
                iColumna = 1;
                //iContador = 0;
                foreach (DataColumn objColumn in objDatos.Columns)
                {
                    objHojaReporte.Cells[iFila, iColumna].Value = objFila[objColumn.ToString()].ToString();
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
            this.iResultado = 0;
            this.sMensaje = ex.Message;
        }
    }

    /// <summary>
    /// metodo para quitar el archivo descargado del sistema
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_EliminarReporteFactura(Factura objFactura)
    {
        if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(this.sRuta)))
            System.IO.File.Delete(HttpContext.Current.Server.MapPath(this.sRuta));
        objFactura.iResultado = 1;

    }

    /// <summary>
    /// Método para obtener datos del usuario 
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ObtenerDatosUsuario(Factura objFactura)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "sUsuario", "sFechaRegistro" };

        string sQuery = " select nomUsuario+ ' ' + apPaterno + ' ' + apMaterno as sUsuario, CONVERT(VARCHAR(10),getdate(),103) as sFechaRegistro  " +
                        " from tUSUARIOS where idUsuario = " + objFactura.iIdUsuario;

        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<Factura>(sQuery, arrAtributos, objFactura);
    }


    /// <summary>
    /// Método para obtener datos 
    /// </summary>
    /// <param name="objFactura"></param>
    public List<Factura> fn_ObtenerDatos(Factura objFactura)
    {
        //inicia lista
        List<Factura> lDatos = new List<Factura>();
        //agrega un objeto null en la primer posición 
        lDatos.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //Se declaran variables 

            //Se valida que información se obtendrá

            if (objFactura.iIdConcepto != 0 && objFactura.iIdProveedor != 0)
            {
                //arreglo de columnas a consultar
                string[] aColumnas = new string[] { "iIdServicio", "sServicio" };
                //variable squery
                string sQuery = " select case when tPSC.idServicio is null then 0 else tPSC.idServicio end as iIdServicio, case when count(idServicio) != 0 then " +
                                " (select cveSunServicio + ' - ' + descripcion from cServicio where idServicio in " +
                                " (select idServicio from tProvServicioConcepto where idConcepto = " + objFactura.iIdConcepto + " and idProveedor = " + objFactura.iIdProveedor + ")) else " +
                                " '0' end as sServicio from tProvServicioConcepto tPSC where idConcepto = " + objFactura.iIdConcepto + " and idProveedor = " + objFactura.iIdProveedor +
                                " group by tPSC.idServicio ";
                //llena lista
                string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<Factura>(sQuery, aColumnas, lDatos);
                //valida si la consulta se realiza correctamente
                if (sRespuesta == "1")
                {
                    //asigna respuesta
                    objFactura.iResultado = 1;
                    objFactura.sMensaje = "Consultado correctamente";
                    //agrega objeto a la lista 
                    lDatos[0] = objFactura;
                }
                else
                {
                    //asigna respuesta
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = sRespuesta;
                    //agrega objeto a la lista 
                    lDatos[0] = objFactura;
                }

            }
            if ((objFactura.iIdSubReferencia != "0" && objFactura.iIdSubReferencia != null) && (objFactura.iIdProveedor == 0))
            {
                //arreglo de columnas a consultar
                string[] aColumnas = new string[] { "sPedimento" };
                //variable squery
                string sQuery = " select pedimento sPedimento from tSubReferencia where idSubReferencia = " + objFactura.iIdSubReferencia;
                //llena lista
                string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<Factura>(sQuery, aColumnas, lDatos);
                //valida si la consulta se realiza correctamente
                if (sRespuesta == "1")
                {
                    //asigna respuesta
                    objFactura.iResultado = 1;
                    objFactura.sMensaje = "Consultado correctamente";
                    //agrega objeto a la lista 
                    lDatos[0] = objFactura;
                }
                else
                {
                    //asigna respuesta
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = sRespuesta;
                    //agrega objeto a la lista 
                    lDatos[0] = objFactura;
                }


            }
            if (objFactura.iIdProveedor != 0 && objFactura.iIdConcepto == 0)
            {
                //arreglo de columnas a consultar
                string[] aColumnas = new string[] { "sRFC", "iIdCliente", "sCliente" };
                //variable squery
                string sQuery = " select rfc sRFC, " +
                                " case when (select count(idCliente) from tClienteProveedor where idProveedor = " + objFactura.iIdProveedor + ") != 1 then '0'  " +
                                " else " +
                                "    case when (select idCliente from tClienteProveedor where idProveedor = " + objFactura.iIdProveedor + ") not in (select idClienteSec from tRelacionCliente where idClientePri = (select idCliente from tClienteProveedor where idProveedor = " + objFactura.iIdProveedor + ")) " +
                                "    then '0' else (select Convert(varchar(10),idCliente) from tClienteProveedor where idProveedor = " + objFactura.iIdProveedor + " and idCliente = (select idClienteContable from tSubReferencia where idSubReferencia = " + objFactura.iIdSubReferencia + " ))  end " +
                                " end iIdCliente, " +
                                " case when (select count(idCliente) from tClienteProveedor where idProveedor = " + objFactura.iIdProveedor + " ) != 1 then '0'  " +
                                " else " +
                                "    case when (select idCliente from tClienteProveedor where idProveedor = " + objFactura.iIdProveedor + ") not in (select idClienteSec from tRelacionCliente where idClientePri = (select idCliente from tClienteProveedor where idProveedor = " + objFactura.iIdProveedor + "))  " +
                                "    then '0' else (select nomCliente from tCliente where idCliente = (select idCliente from tClienteProveedor where idProveedor = " + objFactura.iIdProveedor + " and idCliente = (select idClienteContable from tSubReferencia where idSubReferencia = " + objFactura.iIdSubReferencia + " )))  end " +
                                "  end sCliente  " +
                                "  from tProveedor where idProveedor = " + objFactura.iIdProveedor + "";

                //" select rfc sRFC, case when (select count(idCliente) from tClienteProveedor where idProveedor = " + objFactura.iIdProveedor + ") != 1 then '0' " +
                //            " else (select Convert(varchar(10),idCliente) from tClienteProveedor where idProveedor = " + objFactura.iIdProveedor + " ) " +
                //            " end iIdCliente,case when (select count(idCliente) from tClienteProveedor where idProveedor = " + objFactura.iIdProveedor + " ) != 1 then '0' " +
                //            " else (select nomCliente from tCliente where idCliente = (select idCliente from tClienteProveedor where idProveedor = " + objFactura.iIdProveedor + " )) " +
                //            " end sCliente from tProveedor where idProveedor = " + objFactura.iIdProveedor; 

                //llena lista
                string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<Factura>(sQuery, aColumnas, lDatos);
                //valida si la consulta se realiza correctamente
                if (sRespuesta == "1")
                {
                    //asigna respuesta
                    objFactura.iResultado = 1;
                    objFactura.sMensaje = "Consultado correctamente";
                    //agrega objeto a la lista 
                    lDatos[0] = objFactura;
                }
                else
                {
                    //asigna respuesta
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = sRespuesta;
                    //agrega objeto a la lista 
                    lDatos[0] = objFactura;
                }

            }
            if (objFactura.iIdCliente != 0)
            {
                //arreglo de columnas a consultar
                string[] aColumnas = new string[] { "sRFC", "iComitente" };
                //variable squery
                string sQuery = " select tC.rfc sRFC, (select count(tCo.rfc) from tComitente tCo where tCo.rfc = tC.rfc) iComitente " +
                                " from tCliente tC where idCliente = " + objFactura.iIdCliente;
                //llena lista
                string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<Factura>(sQuery, aColumnas, lDatos);
                //valida si la consulta se realiza correctamente
                if (sRespuesta == "1")
                {
                    //asigna respuesta
                    objFactura.iResultado = 1;
                    objFactura.sMensaje = "Consultado correctamente";
                    //agrega objeto a la lista 
                    lDatos[0] = objFactura;
                }
                else
                {
                    //asigna respuesta
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = sRespuesta;
                    //agrega objeto a la lista 
                    lDatos[0] = objFactura;
                }

            }

        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objFactura.iResultado = 0;
            objFactura.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lDatos[0] = objFactura;
        }
        return lDatos;
    }

    /// <summary>
    /// Método para obtener conceptos Factura 
    /// </summary>
    /// <param name="objFactura"></param>
    public List<Factura> fn_VisualizarFacturaConceptos(Factura objFactura)
    {
        //inicia lista
        List<Factura> lDatos = new List<Factura>();
        //agrega un objeto null en la primer posición 
        lDatos.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //Se declaran variables 

            //Se valida que información se obtendrá

            if (objFactura.iIdFactura > 0)
            {
                //arreglo de columnas a consultar
                string[] aColumnas = new string[] { "iIdConcepto", "sConcepto", "iIdServicio", "sServicio", "sSubtotal", "sIva", "sRetencion", "sDescuento", "sTotal" };
                //variable squery
                string sQuery = " SELECT tPSC.idConcepto as iIdConcepto, concepto as sConcepto, tPSC.idServicio as iIdServicio , cveSunServicio + ' - ' + descripcion AS sServicio, " +
                                " subtotal as sSubtotal, tSF.iva as sIva, tSF.retencion as sRetencion, tSF.descuento as sDescuento, subtotal + tSF.iva + tSF.retencion - (tSF.descuento) as sTotal " +
                                " FROM tServicioFactura tSF " +
                                " inner join tProvServicioConcepto tPSC on tPSC.idProvServicioConcepto = tSF.idProvServicioConcepto " +
                                " inner join cConcepto cC on cC.idConcepto = tPSC.idConcepto " +
                                " inner join cServicio cS on cS.idServicio = tPSC.idServicio " +
                                " where idFactura = " + objFactura.iIdFactura;
                //llena lista
                string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<Factura>(sQuery, aColumnas, lDatos);
                //valida si la consulta se realiza correctamente
                if (sRespuesta == "1")
                {
                    //asigna respuesta
                    objFactura.iResultado = 1;
                    objFactura.sMensaje = "Consultado correctamente";
                    //agrega objeto a la lista 
                    lDatos[0] = objFactura;
                }
                else
                {
                    //asigna respuesta
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = sRespuesta;
                    //agrega objeto a la lista 
                    lDatos[0] = objFactura;
                }

            }

        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objFactura.iResultado = 0;
            objFactura.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lDatos[0] = objFactura;
        }
        return lDatos;
    }

    /// <summary>
    /// Método para calcular IVA y Retencion 
    /// </summary>
    /// <param name="objFactura"></param>
    public List<Factura> fn_CalcularIVARetencion(Factura objFactura)
    {
        //inicia lista
        List<Factura> lDatos = new List<Factura>();
        //agrega un objeto null en la primer posición 
        lDatos.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //public string sTotal { get; set; }

            //arreglo de columnas a consultar
            string[] aColumnas = new string[] { "fIVA", "fRetencion" };
            //variable squery
            string sQuery = " select case when  count(iva) > 0 then sum(iva) else 0 end  fIVA, " +
                                   " case when  count(retencion) > 0 then sum(retencion) else 0 end  fRetencion " +
                                   " from cServicio where idServicio = " + objFactura.iIdServicio;
            //llena lista
            string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<Factura>(sQuery, aColumnas, lDatos);
            //valida si la consulta se realiza correctamente
            if (sRespuesta == "1")
            {

                //Se realizan calculos 
                double fIVATotal = ((Convert.ToDouble(objFactura.sSubTotal) * lDatos[1].fIVA) / 100);
                objFactura.sIVATotal = fIVATotal.ToString("N2");
                double fRetencionTotal = ((Convert.ToDouble(objFactura.sSubTotal) * lDatos[1].fRetencion) / 100);
                objFactura.sRetencionTotal = fRetencionTotal.ToString("N2");
                //Se realizan respuestas
                objFactura.iResultado = 1;
                objFactura.sMensaje = "Consultado correctamente";
                //agrega objeto a la lista 
                lDatos[0] = objFactura;
            }
            else
            {
                //asigna respuesta
                objFactura.iResultado = 0;
                objFactura.sMensaje = sRespuesta;
                //agrega objeto a la lista 
                lDatos[0] = objFactura;
            }

        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objFactura.iResultado = 0;
            objFactura.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lDatos[0] = objFactura;
        }
        return lDatos;
    }


    /// <summary>
    /// Método para guardar factura
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_GuardarFactura(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarFactura", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP  
                objConexion.agregarParametroSP("@iIdFacturaE", SqlDbType.Int, objFactura.iIdFactura.ToString());
                objConexion.agregarParametroSP("@iIdUsuario", SqlDbType.Int, objFactura.iIdUsuario.ToString());
                objConexion.agregarParametroSP("@sIdSubReferencia", SqlDbType.VarChar, objFactura.iIdSubReferencia);
                objConexion.agregarParametroSP("@sSerie", SqlDbType.VarChar, objFactura.sSerie);
                objConexion.agregarParametroSP("@sNoFactura", SqlDbType.VarChar, objFactura.sNoFactura);
                objConexion.agregarParametroSP("@sPedimento", SqlDbType.VarChar, objFactura.sPedimento);
                objConexion.agregarParametroSP("@iIdProveedor", SqlDbType.Int, objFactura.iIdProveedor.ToString());
                objConexion.agregarParametroSP("@sIdLugarEmision", SqlDbType.VarChar, objFactura.sIdLugarEmision);
                objConexion.agregarParametroSP("@iIdMoneda", SqlDbType.Int, objFactura.iIdMoneda.ToString());
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objFactura.iIdCliente.ToString());
                objConexion.agregarParametroSP("@iIdTipoPago", SqlDbType.Int, objFactura.iIdTipoPago.ToString());
                objConexion.agregarParametroSP("@iIdFormaPago", SqlDbType.Int, objFactura.iIdFormaPago.ToString());
                objConexion.agregarParametroSP("@iIdFaturarA", SqlDbType.Int, objFactura.iIdFaturarA.ToString());
                objConexion.agregarParametroSP("@iIdSolicitudTrans", SqlDbType.Int, objFactura.arrIdSolicitud.ToString());
                objConexion.agregarParametroSP("@sMetodoPago", SqlDbType.VarChar, objFactura.sMetodoPago);
                objConexion.agregarParametroSP("@iIdSolicitudDG", SqlDbType.Int, objFactura.iIdSolicitudDG.ToString());

                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    if (int.Parse(sResOut[1]) != 2)
                    {
                        //Se retorna el mensaje de éxito
                        objFactura.iResultado = 1;
                        objFactura.sMensaje = "Factura Guardada con éxito.";
                        objFactura.iIdFactura = int.Parse(sResOut[1]);
                    }
                    else
                    {
                        //Se retorna el mensaje de éxito
                        objFactura.iResultado = 2;
                        objFactura.sMensaje = "La Factura ya se encuentra registrada.";
                        objFactura.iIdFactura = int.Parse(sResOut[1]);

                    }
                }
                else
                {
                    //Se retorna el mensaje de error
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objFactura.iResultado = 0;
                objFactura.sMensaje = ex.Message;
            }
        }
    }


    /// <summary>
    /// Método para obtener relación de proveedor ,servicio y cliente 
    /// </summary>
    /// <param name="objFactura"></param>
    /// <returns></returns>
    public List<Factura> fn_verificarRelacionServicioProveedorCliente(Factura objFactura)
    {
        //inicia lista
        List<Factura> lDatos = new List<Factura>();
        //agrega un objeto null en la primer posición 
        lDatos.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();

            //arreglo de columnas a consultar
            string[] aColumnas = new string[] { "iProveedorServicio" };

            //variable squery
            string sQuery = "";
            //Verifica si tiene un valor la referencia
            if (objFactura.iIdSubReferencia != "0")
            { //Trae referencia
                sQuery = "select count(idProveedorServicio) as iProveedorServicio from tProveedorServicio where idServicio = " + objFactura.iIdServicio + " and idProveedorAduana = (select idProveedorAduana from tProveedorAduana where idProveedor = " + objFactura.iIdProveedor + " and idAduana = (select idAduana from tSubReferencia where idSubReferencia = " + objFactura.iIdSubReferencia + ")) ";
            }
            else
            { //No trae referencia
                sQuery = "select count(idProveedorServicio) as iProveedorServicio from tProveedorServicio where idServicio = " + objFactura.iIdServicio + " and idProveedorAduana = (select idProveedorAduana from tProveedorAduana where idProveedor = " + objFactura.iIdProveedor + " and idAduana = " + objFactura.iIdAduana + " ) ";
            }

            //llena lista
            string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<Factura>(sQuery, aColumnas, lDatos);
            //valida si la consulta se realiza correctamente
            if (sRespuesta == "1")
            {
                //asigna respuesta
                objFactura.iResultado = 1;
                objFactura.sMensaje = "Consultado correctamente";
                //agrega objeto a la lista 
                lDatos[0] = objFactura;
            }
            else
            {
                //asigna respuesta
                objFactura.iResultado = 0;
                objFactura.sMensaje = sRespuesta;
                //agrega objeto a la lista 
                lDatos[0] = objFactura;
            }

            //arreglo de columnas a consultar
            string[] aColumnas1 = new string[] { "iClienteServicio" };

            //variable squery
            string sQuery1 = "";

            //Verifica si tiene un valor la referencia
            if (objFactura.iIdSubReferencia != "0")
            { //Trae referencia
                sQuery1 = "select  count(idClienteServicio) iClienteServicio from tClienteServicio where idServicio = " + objFactura.iIdServicio + " and idClienteAduana = (select idClienteAduana from tClienteAduana where idCliente = " + objFactura.iIdCliente + " and idAduana = (select idAduana from tSubReferencia where idSubReferencia = " + objFactura.iIdSubReferencia + "))";
            }
            else
            { //No trae referencia
                sQuery1 = "select  count(idClienteServicio) iClienteServicio from tClienteServicio where idServicio = " + objFactura.iIdServicio + " and idClienteAduana = (select idClienteAduana from tClienteAduana where idCliente = " + objFactura.iIdCliente + " and idAduana = " + objFactura.iIdAduana + " ) ";
            }

            //llena lista
            string sRespuesta1 = objConexion.ejecutaRecuperaObjetoLista<Factura>(sQuery1, aColumnas1, lDatos);
            //valida si la consulta se realiza correctamente
            if (sRespuesta1 == "1")
            {
                //asigna respuesta
                objFactura.iResultado = 1;
                objFactura.sMensaje = "Consultado correctamente";
                //agrega objeto a la lista 
                lDatos[0] = objFactura;
            }
            else
            {
                //asigna respuesta
                objFactura.iResultado = 0;
                objFactura.sMensaje = sRespuesta;
                //agrega objeto a la lista 
                lDatos[0] = objFactura;
            }

        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objFactura.iResultado = 0;
            objFactura.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lDatos[0] = objFactura;
        }
        return lDatos;
    }


    /// <summary>
    /// Método para guardar factura
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_AsignarRelacionClientePoveedorAduanaServicio(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_asignarRelacionClienteProveedorAduanaServicio", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP  

                objConexion.agregarParametroSP("@sIdSubReferencia", SqlDbType.VarChar, objFactura.iIdSubReferencia);
                objConexion.agregarParametroSP("@iIdServicio", SqlDbType.Int, objFactura.iIdServicio.ToString());
                objConexion.agregarParametroSP("@iIdProveedor", SqlDbType.Int, objFactura.iIdProveedor.ToString());
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objFactura.iIdCliente.ToString());
                objConexion.agregarParametroSP("@iAsignar", SqlDbType.Int, objFactura.iType.ToString());

                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objFactura.iResultado = 1;
                    objFactura.sMensaje = "Relacion Agregada con éxito.";
                    objFactura.iIdFactura = int.Parse(sResOut[1]);
                }
                else
                {
                    //Se retorna el mensaje de error
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objFactura.iResultado = 0;
                objFactura.sMensaje = ex.Message;
            }
        }
    }


    /// <summary>
    /// Método para guardar conceptos de factura
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_GuardarConcepto(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        //Se verifica de que tipo de referencia es la factura (esto caso corresponsal)
        //Se consulta el tipo de referencia a la que pertenece
        string sQuery = "select (select tsub.idTipoReferencia from tSubReferencia tsub where idSubReferencia=tf.idSubReferencia) from tFactura tf where idFactura=" + objFactura.iIdFactura + "";
        string[] sResult = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se valida si se obtuvo resultados
        if (sResult[0] == "1")
        {
            //Se valida si no esta vacio
            if (sResult[1] != "")
            {
                //Se asigna el tipo de referencia
                objFactura.iIdTipoReferencia = int.Parse(sResult[1]);
            }
            else
            {
                objFactura.iIdTipoReferencia = 0;
            }
        }
        else
        {
            //Se asigna el valor de 0
            objFactura.iIdTipoReferencia = 0;
        }
        //Se quitan las , del total
        objFactura.sTotal = objFactura.sTotal.Replace(",", "");
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarConceptosFactura", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP  
                objConexion.agregarParametroSP("@iIdProveedor", SqlDbType.Int, objFactura.iIdProveedor.ToString());
                objConexion.agregarParametroSP("@iIdServicio", SqlDbType.Int, objFactura.iIdServicio.ToString());
                objConexion.agregarParametroSP("@iIdConcepto", SqlDbType.Int, objFactura.iIdConcepto.ToString());
                objConexion.agregarParametroSP("@sIdConcepto", SqlDbType.VarChar, objFactura.sIdConcepto);
                objConexion.agregarParametroSP("@sIVA", SqlDbType.VarChar, objFactura.sIVA);
                objConexion.agregarParametroSP("@sRetencion", SqlDbType.VarChar, objFactura.sRetencion);
                objConexion.agregarParametroSP("@sSubtotal", SqlDbType.VarChar, objFactura.sSubTotal);
                objConexion.agregarParametroSP("@sTotal", SqlDbType.VarChar, objFactura.sTotal);
                objConexion.agregarParametroSP("@iIdFactura", SqlDbType.Int, objFactura.iIdFactura.ToString());
                objConexion.agregarParametroSP("@iAplicaIVA", SqlDbType.Int, objFactura.iAplicaIVA.ToString());
                objConexion.agregarParametroSP("@iAplicaRetencion", SqlDbType.Int, objFactura.iAplicaRetencion.ToString());
                objConexion.agregarParametroSP("@sDescuento", SqlDbType.VarChar, objFactura.sDescuento);
                objConexion.agregarParametroSP("@iAplicaDescuento", SqlDbType.Int, objFactura.iAplicaDescuento.ToString());
                objConexion.agregarParametroSP("@iType", SqlDbType.Int, objFactura.iType.ToString());
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objFactura.iIdCliente.ToString());


                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    if (sResOut[1] == "2")
                    { // ya esxiste 

                        //Se retorna el mensaje de éxito
                        objFactura.iResultado = 2;
                        objFactura.sMensaje = "Concepto ya existente para esta factura";
                        objFactura.iIdFactura = int.Parse(sResOut[1]);
                    }
                    else if (sResOut[1] == "3")
                    {
                        //Se retorna el mensaje de éxito
                        objFactura.iResultado = 1;
                        objFactura.sMensaje = "Concepto Eliminado con éxito.";
                        objFactura.iIdFactura = int.Parse(sResOut[1]);
                    }
                    else if (sResOut[1] == "4")
                    {
                        //Se retorna el mensaje de éxito
                        objFactura.iResultado = 1;
                        objFactura.sMensaje = "Concepto Editado con éxito.";
                        objFactura.iIdFactura = int.Parse(sResOut[1]);
                    }
                    else
                    {
                        //Se retorna el mensaje de éxito
                        objFactura.iResultado = 1;
                        objFactura.sMensaje = "Concepto Guardado con éxito.";
                        objFactura.iIdFactura = int.Parse(sResOut[1]);
                    }
                }
                else
                {
                    //Se retorna el mensaje de error
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objFactura.iResultado = 0;
                objFactura.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para agregar ruta de factura
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_AgregarPDFFactura(Factura objFactura,string sCarpeta)
    {
        // Se instancia la clase conexión.
        Conexion objConexion = new Conexion();

        string sRutaPDF = "";
        string sArchivoPDF = "";
        string sRutaProyecto = HttpContext.Current.Server.MapPath("~//Documentos//Factura//");
        //sRutaPDF = sRutaProyecto + objFactura.sCarpeta; //AXL-AB-28393-A\AXL-AB-28393-A.pdf
        sRutaPDF = sRutaProyecto + sCarpeta+"\\"+ objFactura.sNomArchivoPdf;
        byte[] aArchivo = null;
        using (FileStream oArchivo = new FileStream(sRutaPDF, FileMode.Open, FileAccess.Read))
        {
            aArchivo = System.IO.File.ReadAllBytes(sRutaPDF);
            oArchivo.Read(aArchivo, 0, Convert.ToInt32(aArchivo.Length));
            oArchivo.Close();
        }
        sArchivoPDF = Convert.ToBase64String(aArchivo);

        // Insert de Archivo de Factura.
        string sQuery = "insert into tArchivosFactura (nomXML,nomPDF,rutaXML,rutaPDF,cadenaXML,idFactura,cadenaXML64,cadenaPDF64,rutaPDF_S3)" +
        " values (null,'" + objFactura.sNomArchivoPdf + "',null,null,null," + objFactura.sIdFactura + ",null,'" + sArchivoPDF + "','"+ objFactura.sCarpeta_S3 + "')";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
    }

    /// <summary>
    /// Método para pagar facturas
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_PagarFacturas(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        try
        {
            //Variable sQuery
            string sQuery = "";
            //Variable para ejecutar Query
            string msg = "";
            string sDescripción = "";
            string sPagado = "";

            //Se valida la descripción
            if (objFactura.iType != 1)
            { //se quitara el pago
                sDescripción = " 'Factura sin pagar' ";
                sPagado = "1";
            }
            else
            { //se quitara el pago
                sDescripción = " 'Factura Pagada' ";
                sPagado = "0";
            }

            //Se verifica que factura se pagará
            if (objFactura.iIdFactura != 0)
            { //Se paga solo una factura

                //sQuery para cambiar banderaPago
                sQuery = " UPDATE tFactura set iPagado = " + objFactura.iType + " where idFactura = " + objFactura.iIdFactura;

                msg = objConexion.ejecutarComando(sQuery);
                if (msg == "1")
                {

                    //sQuery para agregar en Log
                    sQuery = " INSERT INTO tLogFactura values(" + objFactura.iIdFactura + "," + objFactura.iIdUsuario + ",getdate()," + sDescripción + ",(select idEstatusFactura from tFactura where idFactura = " + objFactura.iIdFactura + "))";

                    msg = objConexion.ejecutarComando(sQuery);
                    if (msg == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objFactura.iResultado = 1;
                        objFactura.sMensaje = "Factura actualizada con éxito";
                    }
                    else
                    {
                        objFactura.iResultado = 0;
                        objFactura.sMensaje = msg;
                    }
                }
                else
                {
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = msg;
                }
            }
            else
            { /*Pago de varias facturas*/

                //Se verifica que facturas se pagarán
                if (objFactura.sWhere != "")
                { /*Se pagan las facturas filtradas*/

                    //sQuery para cambiar banderaPago
                    sQuery = "UPDATE tFactura set iPagado = " + objFactura.iType + " where idFactura in (SELECT idFactura FROM v_ListaIntegracionFacturas WHERE " + objFactura.sWhere + ")";

                    msg = objConexion.ejecutarComando(sQuery);
                    if (msg == "1")
                    {

                        //sQuery para agregar en Log
                        sQuery = " INSERT INTO tLogFactura (idFactura,idUsuario,fecha,observacion,idEstatusFactura) " +
                                 " SELECT idFactura," + objFactura.iIdUsuario + ", getdate()," + sDescripción + ",idEstatusFactura " +
                                 " FROM tFactura where idFactura in (SELECT idFactura FROM v_ListaIntegracionFacturas WHERE " + objFactura.sWhere + ")";

                        msg = objConexion.ejecutarComando(sQuery);
                        if (msg == "1")
                        {
                            //Se retorna el mensaje de éxito
                            objFactura.iResultado = 1;
                            //Se valida la descripción
                            if (objFactura.iType != 1)
                            { //se quitara el pago
                                objFactura.sContenido = "0";
                            }
                            else
                            { //se quitara el pago
                                objFactura.sContenido = "1";
                            }
                            objFactura.sMensaje = "Facturas actualizadas con éxito";
                        }
                        else
                        {
                            objFactura.iResultado = 0;
                            objFactura.sMensaje = msg;
                        }
                    }
                    else
                    {
                        objFactura.iResultado = 0;
                        objFactura.sMensaje = msg;
                    }

                }
                else
                { /*Se pagan todas las facturas */

                    //sQuery para cambiar banderaPago
                    sQuery = "UPDATE tFactura set iPagado = " + objFactura.iType;

                    msg = objConexion.ejecutarComando(sQuery);
                    if (msg == "1")
                    {

                        //sQuery para agregar en Log
                        sQuery = " INSERT INTO tLogFactura (idFactura,idUsuario,fecha,observacion,idEstatusFactura) " +
                                 " SELECT idFactura," + objFactura.iIdUsuario + ", getdate()," + sDescripción + ",idEstatusFactura " +
                                 " FROM tFactura ";

                        msg = objConexion.ejecutarComando(sQuery);
                        if (msg == "1")
                        {
                            //Se retorna el mensaje de éxito
                            objFactura.iResultado = 1;
                            //Se valida la descripción
                            if (objFactura.iType != 1)
                            { //se quitara el pago
                                objFactura.sContenido = "0";
                            }
                            else
                            { //se quitara el pago
                                objFactura.sContenido = "1";
                            }
                            objFactura.sMensaje = "Facturas actualizadas con éxito";
                        }
                        else
                        {
                            objFactura.iResultado = 0;
                            objFactura.sMensaje = msg;
                        }
                    }
                    else
                    {
                        objFactura.iResultado = 0;
                        objFactura.sMensaje = msg;
                    }
                }
            }

        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objFactura.iResultado = 0;
            objFactura.sMensaje = ex.Message;
        }
    }

    /// <summary>
    /// Metodo para enviar factura a SUN
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_EnviarFacturaSUN(Factura objFactura)
    {

        ////Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        // se validan las ST si estan comprobadas
        int iStComprobada = fn_validarSolicitudComprabada(objFactura.iIdFactura);
        if (iStComprobada == 1)
        {
            //Se valida si el proveedor tiene codigo de analisis de tercero
            if (!fn_ValidaProveedorTerceroFactura(objFactura.iIdFactura))
            {
                //Se retorna el mensaje de error
                objFactura.iResultado = 0;
                objFactura.sMensaje = "El proveedor de la factura no tiene código de análisis de Tercero, favor de solicitar la configuración y volver a enviar.";
                return;
            }
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_EnviarFacturaSUN", 0);
            string[] sResOut = new string[2];
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP  
                    objConexion.agregarParametroSP("@iIdFactura", SqlDbType.Int, objFactura.iIdFactura.ToString());
                    objConexion.agregarParametroSP("@fTipoCambio", SqlDbType.Float, objFactura.fTipoCambio.ToString());
                    objConexion.agregarParametroSP("@dPeriodo", SqlDbType.Date, DateTime.ParseExact(objFactura.sPeriodo, "dd/MM/yyyy", null).ToString());
                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@iResOut");
                    if (sResOut[0] == "1")
                    {
                        if (sResOut[1] == "1")
                        {
                            //Se retorna el mensaje de éxito
                            objFactura.iResultado = 1;
                            objFactura.sMensaje = "Factura enviada con exito a SUN";
                            // objFactura.iIdFactura = int.Parse(sResOut[1]);

                            //se guarda tLogEnvioAConta
                            string sQueryEnviadoAcontaLog = " INSERT INTO tLogEnvioaSUN (idUsuario, idFactura, fecha, descripcion) " +
                                                            " VALUES (" + objFactura.iIdUsuario + "," + objFactura.iIdFactura + ",GETDATE(),'Factura enviada a SUN ')";
                            //consulta referencia operativa
                            string sResEnviadoAcontaLog = objConexion.ejecutarComando(sQueryEnviadoAcontaLog);


                            // por ahora solo se envia desde QRO
                            //Se verifica si la factura ya se envio a conta
                            /**string sQueryConta = " select case when iEnviadoAconta is null then 0 else iEnviadoAconta end from tFactura where idFactura = " + objFactura.iIdFactura;

                            string[] sResConta = objConexion.ejecutarConsultaRegistroSimple(sQueryConta);
                            if (sResConta[0] == "1")
                            {
                                //se manda el valor 
                                objFactura.iEnviarConta = int.Parse(sResConta[1]);
                            }
                            else
                            {
                                objFactura.iEnviarConta = 0;
                            } **/
                            objFactura.iEnviarConta = 1;

                        }
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objFactura.iResultado = 0;
                        objFactura.sMensaje = sResOut[0]; // checar cual es el error
                                                          //objFactura.sMensaje = "El número de pedimento no es correcto, favor de revisar la referencia"; // Manda mensaje comprensible para el usuario

                        string smensaje = objFactura.sMensaje.Replace("'", "");
                        //se guarda tLogEnvioAConta
                        string sQueryEnviadoAcontaLog = " INSERT INTO tLogEnvioaSUN (idUsuario, idFactura, fecha, descripcion) " +
                                                        " VALUES (" + objFactura.iIdUsuario + "," + objFactura.iIdFactura + ",GETDATE(),'Factura no enviada a SUN: " + smensaje + " ')";
                        //consulta referencia operativa
                        string sResEnviadoAcontaLog = objConexion.ejecutarComando(sQueryEnviadoAcontaLog);
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = ex.Message;

                    string smensaje = ex.Message.Replace("'", "");

                    //se guarda tLogEnvioAConta
                    string sQueryEnviadoAcontaLogEx = " INSERT INTO tLogEnvioaSUN (idUsuario, idFactura, fecha, descripcion) " +
                                                    " VALUES (" + objFactura.iIdUsuario + "," + objFactura.iIdFactura + ",GETDATE(),'Factura no enviada a SUN: " + smensaje.ToString() + "')";
                    //consulta referencia operativa
                    string sResEnviadoAcontaLogEx = objConexion.ejecutarComando(sQueryEnviadoAcontaLogEx);
                }

            }
        }
        else // las ST no estan comprobadas
        {
            //Se guarda el mensaje de error
            objFactura.iResultado = 0;
            objFactura.sMensaje = "Revisa la comprobación de las Solicitudes Transferencia relacionadas a la factura";
        }
    }

    public int fn_validarSolicitudComprabada(int iIdFactura)
    {
        ////Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        // variable de regreso
        int iRes = 0;
        //Se verifica si hay St no comprobadas relacionada a la factura
        string sQuery = " select case when (select COUNT(*) from tFactura tf inner join tSolicitudTransferenciaFactura tsf " +
                                                                               " on tf.idfactura = tsf.idFactura " +
                                                                              "  where tf.idFactura = " + iIdFactura + ") > 0 " +
                           " then " +
                                "	case when((select COUNT(*) from tSolicitudTransferencia tst inner  join  " +
                            "   tSolicitudTransferenciaFactura tsf on tst.idSolicitudTransferencia = tsf.idSolicitudTransferencia  " +
                                                                  "   where tsf.idFactura =" + iIdFactura +
                                                                         "    and idEstatusSolicitudTrans NOt IN(6)) > 0)  " +
                                    "   then   " +
                                        "    0  " +
                                    " else   " +
                                        "     1  " +
                                    " end " +
                            " else    " +
                                  "1 " +
                          "   end  ";

        // se traen los datos
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //se manda el valor 
        iRes = int.Parse(sRes[1]);
        // se regresa respuesta
        return iRes;
    }

    /// <summary>
    /// Método para verificar los servicios de la solicitud
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_validarServicioSolicitud(SolicitudTransferencia objSolicitud)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "select COUNT(*) " +
                        "from tServicioSolicitudTransferencia tsst where idSolicitudTransferencia= " + objSolicitud.iIdSolicitudTransferencia + " and idServicio not in ( select idServicio from " +
                      "tProvServicioConcepto tpsc join tServicioFactura tsf on tpsc.idProvServicioConcepto = tsf.idProvServicioConcepto join tfactura tf on tf.idFactura= tsf.idFactura " +
                       " where tsf.idFactura in (select idFactura from tSolicitudTransferenciaFactura where idSolicitudTransferencia=" + objSolicitud.iIdSolicitudTransferencia + " ) and idServicio in (select idServicio from tServicioSolicitudTransferencia where idSolicitudTransferencia= " + objSolicitud.iIdSolicitudTransferencia + ") ) ";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objSolicitud.iResultado = int.Parse(sRes[1]);
    }

    /// <summary>
    /// Método para verificar los servicios y conceptos de la factura
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_validarServicioFactura(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_CambiarEstatusCompletaFacturaProvServicio", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP  

                objConexion.agregarParametroSP("@iIdProvServicio", SqlDbType.Int, objFactura.iIdProvServicio.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    if (sResOut[1] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objFactura.iResultado = 1;
                        objFactura.sMensaje = "Verificacion de concepto realizado con con exitó";
                    }
                }
                else
                {
                    //Se retorna el mensaje de error
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objFactura.iResultado = 0;
                objFactura.sMensaje = ex.Message;
            }
        }
        ////sQuery para validar embalajes
        //string sQuery = "SELECT COUNT(*) FROM tServicioFactura tSF "+
        //                          "inner join tProvServicioConcepto tPSC on tPSC.idProvServicioConcepto = tSF.idProvServicioConcepto  "+
        //                            "left  join cServicio cS on cS.idServicio = tPSC.idServicio  where idFactura = "+objFactura.iIdFactura+" and tpsc.idServicio is null";
        //string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        ////Se retorna el sResultado 
        //objFactura.iResultado = int.Parse(sRes[1]);
    }

    /// <summary>
    /// metodo para obtener estatus y mostrar boton enviar a SUN
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ObtenerEstatus(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        //string sQuery = "select case when (tf.idEstatusFactura  in (2,4,5)) then "+ 
        string sQuery = "select case when (tf.idEstatusFactura  in (15,22)) then " +
                                "1  else 0  end " +
                            "FROM tFactura tf where tf.idEstatusFactura not in " +
                            "(select idEstatusFactura from cEstatusFactura where nomEstatusFactura = 'Cancelada') " +
                            "and tf.idFactura = " + objFactura.iIdFactura;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objFactura.iResultado = int.Parse(sRes[1]);
    }

    /// <summary>
    /// metodo para obtener tipo moneda y mostrar opciones para enviar a SUN
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ObtenerMoneda(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "select case when (tf.moneda = 'MXN') then " +
                            "1 else 2 end FROM tFactura tf " +
                "where tf.idEstatusFactura not in (select idEstatusFactura from cEstatusFactura where nomEstatusFactura = 'Cancelada') " +
                "and tf.idFactura = " + objFactura.iIdFactura;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objFactura.iResultado = int.Parse(sRes[1]);
    }

    /// <summary>
    /// metodo para obtener estatus de la factura
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ObtenerEstatusFactura(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "select tf.idEstatusFactura " +
                            "FROM tFactura tf where  tf.idFactura = " + objFactura.iIdFactura;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objFactura.iResultado = int.Parse(sRes[1]);
    }
    /// <summary>
    /// Metodo que valida el estatus de la referencia
    /// </summary>
    /// <param name="iIdReferencia"></param>
    /// <returns></returns>
    public void fn_ValidarEstatusReferencia(Factura objFactura)
    {

        //Se instanacia la clase conexion
        Conexion objConexion = new Conexion();
        //Se crea la consulta
        string sQuery = "SELECT CASE WHEN((SELECT DISTINCT tsubr.idEstatusReferencia FROM tSubReferencia tsubr " +
                        "WHERE tsubr.idSubReferencia = " + iIdReferencia + ") IN(3, 4, 6, 10, 12, 13,18)) THEN '0' ELSE '1' END";
        //Se ejecuta la consulta
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

        //Retornamos el resultado
        objFactura.iResultado = int.Parse(sRes[1]);
    }

    /// <summary>
    /// Método para guardar factura
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_GuardarFacturaGP(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarFacturaGP", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP  
                objConexion.agregarParametroSP("@iIdFacturaE", SqlDbType.Int, objFactura.iIdFactura.ToString());
                objConexion.agregarParametroSP("@iIdUsuario", SqlDbType.Int, objFactura.iIdUsuario.ToString());
                objConexion.agregarParametroSP("@sIdGasto", SqlDbType.VarChar, objFactura.iIdGasto);
                objConexion.agregarParametroSP("@sSerie", SqlDbType.VarChar, objFactura.sSerie);
                objConexion.agregarParametroSP("@sNoFactura", SqlDbType.VarChar, objFactura.sNoFactura);
                objConexion.agregarParametroSP("@iIdProveedor", SqlDbType.Int, objFactura.iIdProveedor.ToString());
                objConexion.agregarParametroSP("@sIdLugarEmision", SqlDbType.VarChar, objFactura.sIdLugarEmision);
                objConexion.agregarParametroSP("@iIdMoneda", SqlDbType.Int, objFactura.iIdMoneda.ToString());
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objFactura.iIdCliente.ToString());
                objConexion.agregarParametroSP("@iIdMetodoPago", SqlDbType.Int, objFactura.iIdMetodoPago.ToString());
                objConexion.agregarParametroSP("@iIdFormaPago", SqlDbType.Int, objFactura.iIdFormaPago.ToString());
                objConexion.agregarParametroSP("@iIdFaturarA", SqlDbType.Int, objFactura.iIdFaturarA.ToString());

                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    if (int.Parse(sResOut[1]) != 2)
                    {
                        //Se retorna el mensaje de éxito
                        objFactura.iResultado = 1;
                        objFactura.sMensaje = "Factura Guardada con éxito.";
                        objFactura.iIdFactura = int.Parse(sResOut[1]);
                    }
                    else
                    {
                        //Se retorna el mensaje de éxito
                        objFactura.iResultado = 2;
                        objFactura.sMensaje = "La Factura ya se encuentra registrada.";
                        objFactura.iIdFactura = int.Parse(sResOut[1]);

                    }
                }
                else
                {
                    //Se retorna el mensaje de error
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objFactura.iResultado = 0;
                objFactura.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para enviar facturas a aconta
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <param name="sRutaArchivo"></param>
    /// <param name="sCorreo"></param>
    public void fn_MandarCorreoConta(Factura objFactura, string sRutaArchivos)
    {
        //Variable para verificar que se ingreso de la aduana 640
        bool bBandera = false;
        try
        {
            DirectoryInfo dir = new DirectoryInfo(HttpContext.Current.Server.MapPath
              ("~\\Documentos\\Factura\\"));

            string sRutaArchivo = dir.FullName + "TemporalPDF.pdf";

            //inicia clase de conexión
            Conexion objConexion = new Conexion();
            //inicia query
            string sQuery = " select refOperativa from tSubReferencia tsub " +
                            " inner join tFactura tf on tf.idSubReferencia = tsub.idSubReferencia " +
                            " where idFactura = " + objFactura.iIdFactura;
            //consulta referencia operativa
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            //obtiene número referencia operativa
            string sNoReferenciaOperativa = "";
            if (sRes[0] == "1")
            {
                //obtiene número referencia operativa
                sNoReferenciaOperativa = sRes[1];

                //se remplazan las / por doble [[
                sNoReferenciaOperativa = sNoReferenciaOperativa.Replace("/", "(");

                //se pone el nombre de la referencia Operativa entre corchetes 
                sNoReferenciaOperativa = "[" + sNoReferenciaOperativa + "]";


                //parte la ruta del archivo
                string[] aRutaRaiz = sRutaArchivo.Split('\\');
                //obtiene ruta raiz
                string sRutaRaiz = "";
                for (int i = 0; i < aRutaRaiz.Count() - 1; i++)
                {
                    sRutaRaiz += aRutaRaiz[i].ToString() + "\\";
                }

                //Obtener nombre de archivo 

                string[] aNombreArchivo = sRutaArchivos.Split('/');
                //obtiene ruta raiz
                string sNombreArchivos = "";
                for (int i = 0; i < aNombreArchivo.Count(); i++)
                {
                    if (i == aNombreArchivo.Count() - 1)
                    {
                        sNombreArchivos += aNombreArchivo[i].ToString();
                    }
                }

                string sNombreArchivo = sNombreArchivos.Substring(0, sNombreArchivos.Length - 4);

                //se agrega el nombre del archivo 
                objFactura.sNoReferenciaOperativa = sNoReferenciaOperativa;

                //obtiene ruta xml
                string sRutaXmlCopy = sRutaRaiz + sNoReferenciaOperativa + ".xml";
                //obtiene ruta pdf 
                string sRutaPdfCopy = sRutaRaiz + sNoReferenciaOperativa + ".pdf";
                //obtien ruta del pdf
                string sRutaXml = sRutaRaiz + sNombreArchivo + ".xml";
                //obtien ruta del pdf
                string sRutaPdf = sRutaRaiz + sNombreArchivo + ".pdf";

                //Verifica que no existan los archivos
                if (System.IO.File.Exists(sRutaXmlCopy) || System.IO.File.Exists(sRutaPdfCopy))
                {
                    //Elimina xml copiado
                    System.IO.File.Delete(sRutaXmlCopy);
                    //Elimina pdf copiado
                    System.IO.File.Delete(sRutaPdfCopy);
                }

                //crea copia del xml
                System.IO.File.Copy(sRutaXml, sRutaXmlCopy);
                //crea copia del ppdf
                System.IO.File.Copy(sRutaPdf, sRutaPdfCopy);

                //query aduana de la referencia
                sQuery = " select idAduana from tSubReferencia ts inner join tFactura tf on tf.idSubReferencia = ts.idSubReferencia " +
                         " where idfactura = " + objFactura.iIdFactura;
                //consulta aduana referencia
                sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                //obtiene idAduan de la referencia
                int iIdAduanaReferencia = 0;
                if (sRes[0] == "1")
                {
                    try
                    {
                        iIdAduanaReferencia = int.Parse(sRes[1].ToString());
                    }
                    catch
                    {
                        iIdAduanaReferencia = 0;
                    }
                }

                //variable para saber si solo envio a tesoreria o tambien al aconta 
                int iEnvio = 0;

                sQuery = "";
                //valida que la refrencia sea 640 para definir los correos a los que se enviaran las facturas
                if (iIdAduanaReferencia == 100)
                { //es aduana 640 = 100
                    //Se asigna valor a la bandera
                    bBandera = true;

                    //query para obtener si el cliente de la factura es cliente o solo comitente 
                    string sQuery1 = " select count(idComitente) from tComitente tc where rfc = ( select rfc from tCliente tcl " +
                                     " inner join tFactura tf on tf.idCliente = tcl.idCliente " +
                                     " where idfactura = " + objFactura.iIdFactura + ")";

                    //consulta aduana referencia
                    sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery1);

                    //verifica si es comitente o no 
                    if (sRes[1] != "0")
                    { //si es comitente
                        //obtiene correos de comitente

                        sQuery = " (select tio.correoNG as sCorreo " +
                            " from tOficinaAduana toa " +
                            " join tOficina tof on toa.idOficina = tof.idOficina " +
                            " join tInstanciaOficina tio on tio.idOficina = tof.idOficina " +
                            " where idAduana = " + iIdAduanaReferencia + " ) ";
                        //" union " +
                        //" (select correoElectronico as sCorreo " +
                        //" from tUsuarios where idusuario  " +
                        //" in (select idUsuario from tusuariocomitente where idusuariocomitente " +
                        //" in (select idusuariocomitente from tUsuarioComitenteRol where idrol = 6)) and idEstatus in (1,4)) ";
                    }
                    else
                    {//no es comitente
                        //obtiene correos de cliente

                        sQuery = " (select tio.correoCliente as sCorreo " +
                            " from tOficinaAduana toa " +
                            " join tOficina tof on toa.idOficina = tof.idOficina " +
                            " join tInstanciaOficina tio on tio.idOficina = tof.idOficina " +
                            " where idAduana = " + iIdAduanaReferencia + " ) ";
                        //" union " +
                        //" (select correoElectronico as sCorreo " +
                        //" from tUsuarios where idusuario  " +
                        //" in (select idUsuario from tusuariocomitente where idusuariocomitente " +
                        //" in (select idusuariocomitente from tUsuarioComitenteRol where idrol = 6)) and idEstatus in (1,4)) ";

                    }


                    iEnvio = 1; //el correo se enviara a tesoreria y al aconta 
                }
                else
                { //se envia solo a tesoreria 

                    sQuery = " select 'esther.arvizu@nadglobal.com' ";

                    //sQuery = " select correoElectronico as sCorreo " +
                    //" from tUsuarios where idusuario " +
                    //" in (select idUsuario from tusuariocomitente where idusuariocomitente " +
                    //" in (select idusuariocomitente from tUsuarioComitenteRol where idrol = 6)) and idEstatus in (1,4)";

                    iEnvio = 2; //el correo se enviara solo a tesoreria  
                }

                //string para pasar correos
                string sDestinos = "";
                //inicia lista de correos
                List<string> lCorreo = new List<string>();
                //consulta correos
                lCorreo = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
                //valida que se consultaran correos con éxito
                if (lCorreo[0] == "1")
                {
                    for (int i = 0; i < lCorreo.Count(); i++)
                    {
                        if (i > 0)
                        {
                            sDestinos += lCorreo[i].ToString() + ";";
                        }
                    }
                }

                //valida que se consultaran correos
                if (sDestinos.Length > 0)
                {
                    sDestinos = sDestinos.Substring(0, sDestinos.Length - 1);

                    //inicia objeto para enviar correos
                    Email objEmail = new Email("Factura Correo");
                    //inicia tipo de correo y prioridad
                    objEmail.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.High);
                    //agrega destino
                    objEmail._AddTo(sDestinos);
                    //agrega cuerpo correo
                    objEmail._AddBody("");
                    //agrega adjunto xml
                    objEmail._AddAttachment(sRutaXmlCopy);
                    //agrega adjunto pdf
                    objEmail._AddAttachment(sRutaPdfCopy);
                    //envia email
                    objEmail.sendMail();

                    //se agrega un 1 en iEnviadoAconta
                    string sQueryEnviadoAconta = "update tFactura set iEnviadoAconta = 1 where idfactura = " + objFactura.iIdFactura;
                    //consulta referencia operativa
                    string sResEnviadoAconta = objConexion.ejecutarComando(sQueryEnviadoAconta);

                    //Se retorna el mensaje de éxito
                    objFactura.iResultado = 1;

                    //se valida que tipo de envio se realizo
                    if (iEnvio == 1) //se envio al aconta y a tesoreria 
                    {
                        objFactura.sMensaje = "Confirmación de Correo Enviado al A conta y Tesoreria con éxito";

                    }
                    else if (iEnvio == 2)
                    { //el correo se envio solo a tesoreria 

                        objFactura.sMensaje = "Confirmación de Correo Enviado a Tesoreria con éxito";
                    }

                    //se guarda tLogEnvioAConta
                    string sQueryEnviadoAcontaLog = " INSERT INTO tLogEnvioAConta (idUsuario, idFactura, fecha, descripcion,nombreArchivos) " +
                                                    " VALUES (" + objFactura.iIdUsuario + "," + objFactura.iIdFactura + ",GETDATE(),'Factura enviada al A Conta','" + objFactura.sNoReferenciaOperativa + "')";
                    //consulta referencia operativa
                    string sResEnviadoAcontaLog = objConexion.ejecutarComando(sQueryEnviadoAcontaLog);
                }
                else
                {

                    //se guarda tLogEnvioAConta
                    string sQueryEnviadoAcontaLog = " INSERT INTO tLogEnvioAConta (idUsuario, idFactura, fecha, descripcion,nombreArchivos) " +
                                                    " VALUES (" + objFactura.iIdUsuario + "," + objFactura.iIdFactura + ",GETDATE(),'Factura no enviada al A Conta: No se encontraron correos de destino','" + objFactura.sNoReferenciaOperativa + "')";
                    //consulta referencia operativa
                    string sResEnviadoAcontaLog = objConexion.ejecutarComando(sQueryEnviadoAcontaLog);

                    //Se retorna el mensaje de éxito
                    objFactura.iResultado = 2;
                    objFactura.sMensaje = "No se encontraron correos de destino";
                }

                //Elimina xml copiado
                System.IO.File.Delete(sRutaXmlCopy);
                //Elimina pdf copiado
                System.IO.File.Delete(sRutaPdfCopy);

                //Elimina xml descargado
                System.IO.File.Delete(sRutaXml);
                //Elimina pdf descargado
                System.IO.File.Delete(sRutaPdf);


            }

        }
        catch (Exception ex)
        {
            DirectoryInfo dir = new DirectoryInfo(HttpContext.Current.Server.MapPath
             ("~\\Documentos\\Factura\\"));

            //inicia clase de conexión
            Conexion objConexion = new Conexion();

            string[] arrAtributos = { "sNombrePDF", "sNombreXML" };

            //Se crea la consulta para obtener nombre de los archivos 
            string sQuery = "SELECT taf.nomPDF AS sNombrePDF, taf.nomXML as sNombreXML FROM tFactura tf inner join tArchivosFactura taf ON tf.idFactura=taf.idFactura WHERE tf.idFactura= " + objFactura.iIdFactura;

            //Se ejecuta el método para obtener datos
            objConexion.ejecutaRecuperaObjeto<Factura>(sQuery, arrAtributos, objFactura);

            //Se guarda el mensaje de error
            objFactura.iResultado = 2;
            objFactura.sMensaje = ex.Message;

            string smensaje = ex.Message.Replace("'", "");

            //se guarda tLogEnvioAConta
            string sQueryEnviadoAcontaLogEx = " INSERT INTO tLogEnvioAConta (idUsuario, idFactura, fecha, descripcion,nombreArchivos) " +
                                            " VALUES (" + objFactura.iIdUsuario + "," + objFactura.iIdFactura + ",GETDATE(),'Factura no enviada al A Conta: " + smensaje.ToString() + "','" + objFactura.sNoReferenciaOperativa + "')";
            //consulta referencia operativa
            string sResEnviadoAcontaLogEx = objConexion.ejecutarComando(sQueryEnviadoAcontaLogEx);

            //Se verifica que la bandera este activa= aduana 640
            if (bBandera)
            {
                //mensaje para usuario final 
                objFactura.sMensaje = "Surgió un error al enviar correo, favor de intentarlo de nuevo";
                //consulta para regresar al estatus a completa
                string sQueryCambiarEstatus = "update tFactura set idEstatusFactura = 15 where idfactura = " + objFactura.iIdFactura;
                //ejecuta la consulta
                string sResEstatus = objConexion.ejecutarComando(sQueryCambiarEstatus);
                //se agrega un 0 en iEnviadoAconta
                string sQueryNoEnviadoAconta = "update tFactura set iEnviadoAconta = 0 where idfactura = " + objFactura.iIdFactura;
                //ejecuta la consulta
                string sResNoEnviado = objConexion.ejecutarComando(sQueryNoEnviadoAconta);
            }

            //se eliminan los archivos descargados
            System.IO.File.Delete(dir + objFactura.sNombreXML);
            //Elimina pdf copiado
            System.IO.File.Delete(dir + objFactura.sNombrePDF);

        }
    }
    /// <summary>
    /// FUNCION PARA VALIDAR SI LA FACTURA ES PARA EL COMITENTE O PARA EL CLIENTE
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ValidarTipoFactura(Factura objFactura)
    {
        Conexion objConexion = new Conexion();
        //query sql a ejecutar
        string sQuery = "SELECT CASE WHEN (SELECT count (*)  FROM tComitente tc where tc.rfc = tcl.rfc) > 0 " +
                                    " then " +
                                        " 1 else 2 " +
                                    "end " +
                          " FROM tFactura TF inner join tCliente tcl on tf.idCliente = tcl.idCliente WHERE idFactura =" + objFactura.iIdFactura;
        //variable para obtener la respuesa
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[0] == "1")
        {
            // se regresa resultado
            objFactura.iResultado = 1;
            // se pasa el resultado de la consulta
            objFactura.iFacturarA = int.Parse(sRes[1]);
        }
        else
        {
            objFactura.iResultado = 2;
            objFactura.sMensaje = "Ocurrio un problema : " + sRes[1];
        }
    }

    /// <summary>
    /// Método para verificar monto de factura cuenta de terceros vs facturas de terceros
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ValidarMontoCuentaGastos(Factura objFactura)
    {
        //Metodo para validar si es el tipo de factura que se debe validar
        //de no ser asi asigna un resultado exitoso
        if (fn_ValidarTipoFactura(objFactura.iIdFactura))
        {
            //Se retorna el mensaje de éxito
            objFactura.iResultado = 1;
            objFactura.sMensaje = "Factura verificada correctamente";
            return;
        }
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_verificacionMontoFacturaCuentaGastos", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP  
                objConexion.agregarParametroSP("@iIdFactura", SqlDbType.Int, objFactura.iIdFactura.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@sResOut");
                if (sResOut[0] == "1")
                {
                    if (sResOut[1] == "1" || sResOut[1] == "0")
                    {
                        //Se retorna el mensaje de éxito
                        objFactura.iResultado = 1;
                        objFactura.sMensaje = "Factura verificada correctamente";
                    }
                    if (sResOut[1] == "2")
                    {
                        //Se retorna el mensaje de éxito
                        objFactura.iResultado = 2;
                        objFactura.sMensaje = "El Monto de la Factura (cuenta de gastos) no corresponde con el monto de las facturas de terceros";
                    }
                }
                else
                {
                    //Se retorna el mensaje de error
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objFactura.iResultado = 0;
                objFactura.sMensaje = ex.Message;
            }
        }

    }
    /// <summary>
    /// Metodo para validar las condiciones de pago 
    /// del proveedor que le pueden aplicar a una Factura
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ValidarCondicionesPagoProv(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery 
        // se checa si existen condiciones de pago de este proveedor
        string sQuery = "select COUNT(*) from tCondicionPagoProv where idProveedor = (select idProveedor from " +
                                                                         "tFactura where idFactura =" + objFactura.iIdFactura + ")";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        // si hay condiciones de pago
        if (sRes[1] != "0")
        {
            // se ejecuta proceso para validar la condicion de pago que aplique
            //Se verifica existencia del SP
            string sRes1 = objConexion.generarSP("pa_ValidarCondicionPagoProv", 0);
            string[] sResOut = new string[2];
            if (sRes1 == "1")
            {
                try
                {
                    //Se pasan los parametros del SP  
                    objConexion.agregarParametroSP("@iIdFactura", SqlDbType.Int, objFactura.iIdFactura.ToString());

                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[0] == "1")
                    {
                        if (sResOut[1] == "1")
                        {
                            //Se retorna el mensaje de éxito
                            objFactura.iResultado = 1;
                            objFactura.sMensaje = "La condición de pago se cumple";
                        }
                        else
                        {
                            //Se retorna el mensaje
                            objFactura.iResultado = 2;
                            // se pone mensaje que trae desde el procedimiento
                            objFactura.sMensaje = sResOut[1];

                        }
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objFactura.iResultado = 0;
                        objFactura.sMensaje = sResOut[0];
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = ex.Message;
                }
            }



        }
        else
        {
            objFactura.iResultado = 1;
            objFactura.sMensaje = "No hay condiciones de pago";
        }
    }

    /// <summary>
    /// Metodo para validar la factura del timbrador
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ValidarFacturaTimbrador(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery 
        //Se verifica que contenga archivos la factura del timbrador
        string sQuery = "select COUNT(*) from tfacturaTimbrador where idFacturaTimbrador='" + objFactura.iIdFactura + "' and cadenaPDF is not null";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Si se encuentra registrada la factura
        if (sRes[1] == "1")
        {
            //Se verifica si los archivos ya se guardaron en el servidor
            sQuery = "select COUNT(*) from tarchivosfacturaTimbrador where idFacturaTimbrador='" + objFactura.iIdFactura + "' and ruta_S3 is not null";
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            //Si no se han guardado se realiza el almacenamiento
            if (sRes[1] == "0")
            {
                //Se guardan los archivos pdf y xml en el servidor
                fn_guardarArhivos(objFactura);
            }
        }
    }

    /// <summary>
    /// Mewtodo que almacena los archivos en el servidor ftp
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_guardarArhivos(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Atributos
        string[] aAtributos = { "sNoFactura", "sPDF", "sXML", "sSerie", "sFolioOVNADSI" };
        //sQuery 
        string sQuery = "select noFactura AS sNoFactura,cadenaPDF AS sPDF,cadenaXML AS sXML, noSerie AS sSerie, folioOVNADSI AS sFolioOVNADSI from tfacturatimbrador where idFacturaTimbrador='" + objFactura.iIdFactura + "'";
        objConexion.ejecutaRecuperaObjeto<Factura>(sQuery, aAtributos, objFactura);
        try
        {


            //Se crea el archivo pdf
            //Se verifica si existe la carpeta
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("~/Documentos/FacturaTimbrador/" + objFactura.sFolioOVNADSI + "/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("~/Documentos/FacturaTimbrador/" + objFactura.sFolioOVNADSI + "/"));
            //Se crea la ruta
            string sRuta = HttpContext.Current.Server.MapPath("~/Documentos/FacturaTimbrador/" + objFactura.sFolioOVNADSI + "/" + objFactura.sSerie + objFactura.sNoFactura + ".pdf");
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
            byte[] arrbPDF = Convert.FromBase64String(objFactura.sPDF);
            //Se guarda el archivo
            System.IO.File.WriteAllBytes(sRuta, arrbPDF);

            //Valida si hay cadena xml
            if (objFactura.sXML != null && objFactura.sXML != "")
            {
                ///Se crea el archivo xml
                //Se verifica si existe la carpeta
                if (!Directory.Exists(HttpContext.Current.Server.MapPath("~/Documentos/FacturaTimbrador/" + objFactura.sFolioOVNADSI + "/")))
                    Directory.CreateDirectory(HttpContext.Current.Server.MapPath("~/Documentos/FacturaTimbrador/" + objFactura.sFolioOVNADSI + "/"));
                //Se crea la ruta
                sRuta = HttpContext.Current.Server.MapPath("~/Documentos/FacturaTimbrador/" + objFactura.sFolioOVNADSI + "/" + objFactura.sSerie + objFactura.sNoFactura + ".xml");
                //Se verifica si existe el archivo
                if (File.Exists(sRuta))
                    //Se elimina el archivo
                    File.Delete(sRuta);
                //Se crea el archivo XML vacío
                XDocument doc = new XDocument(new XDeclaration("1.0", "utf-16", "yes"), new XElement("RootNode", new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"), new XAttribute(XNamespace.Xmlns + "xsd", "http://www.w3.org/2001/XMLSchema"), new XAttribute("Name", "X_SoftwareUpdate"), new XAttribute("LocaleId", "1033")));
                doc.Save(sRuta);
                //Se crea variable para almacenar arreglo byte
                byte[] arrbXML = Convert.FromBase64String(objFactura.sXML);

                //Se guarda el archivo
                System.IO.File.WriteAllBytes(sRuta, arrbXML);
            }
            else
            {
                //Se verifica si no existe registro o solo hay que actualizar ruta de s3
                sQuery = "select COUNT(*) from tarchivosfacturaTimbrador where idFacturaTimbrador='" + objFactura.iIdFactura + "'";
                string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                if (sRes[1] == "0")
                { //Se inserta registro
                    //Se crea la consulta
                    sQuery = " INSERT INTO tArchivosFacturaTimbrador(nomXML,nomPDF,rutaXML,rutaPDF,cadenaXML,idFacturaTimbrador,ruta_S3)" +
                        " VALUES (null,'" + objFactura.sSerie + objFactura.sNoFactura + ".pdf',null,'FacturaTimbrador\\'+'" + objFactura.sFolioOVNADSI + "'+'\\'+'" + objFactura.sSerie + objFactura.sNoFactura + ".pdf',null,'" + objFactura.iIdFactura + "','Facturacion/CuentaGastos/" + objFactura.sFolioOVNADSI + "')";
                    //Se ejecuta el método para obtener datos
                    objConexion.ejecutarComando(sQuery);
                }
                else
                {//Se actualiza con la ruta de s3
                    //Se crea la consulta
                    sQuery = " update tArchivosFacturaTimbrador set ruta_S3='Facturacion/CuentaGastos/" + objFactura.sFolioOVNADSI + "' where idFacturaTimbrador='" + objFactura.iIdFactura + "'";
                    //Se ejecuta el método para obtener datos
                    objConexion.ejecutarComando(sQuery);
                }

            }

            ////////////////////*****************************************///////////////////////////////////
            //Se guarda en el servidor ftp
            //obtiene nombre de carpeta
            string carpeta = System.IO.Path.GetFileNameWithoutExtension(objFactura.sFolioOVNADSI);
            //obtiene la ruta del proyecto (REVISAR RUTA )
            string rutaProyecto = HttpContext.Current.Server.MapPath("~//Documentos//FacturaTimbrador//");
            //se crea la ruta del archivo
            string pathXml = Path.Combine(rutaProyecto, carpeta + "\\", objFactura.sSerie + objFactura.sNoFactura);
            //Instancia para mandar archivo pdf
            ArchivoFactura objArchivoFactura = new ArchivoFactura();

            //Valida si hay cadena xml
            if (objFactura.sXML != null && objFactura.sXML != "")
            {
                //Se verifica si no existe registro o solo hay que actualizar ruta de s3
                sQuery = "select COUNT(*) from tarchivosfacturaTimbrador where idFacturaTimbrador='" + objFactura.iIdFactura + "'";
                string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                if (sRes[1] == "0")
                { //Se realiza insercion de registro
                    objArchivoFactura.sRutaProyecto = rutaProyecto;
                    objArchivoFactura.sCarpeta = "FacturaTimbrador//" + carpeta;
                    objArchivoFactura.sRutaXml = pathXml;
                    objArchivoFactura.sNomArchivoXml = objFactura.sSerie + objFactura.sNoFactura + ".xml";
                    objArchivoFactura.sNomArchivoPdf = objFactura.sSerie + objFactura.sNoFactura + ".pdf";
                    objFactura.sRutaS3 = "Facturacion/CuentaGastos/";
                    //Se guardan los datos
                    string cadena = "(select CONVERT(VARCHAR(max), CONVERT(XML, '" + objFactura.sXML + "').value('.','varbinary(max)')))";
                    fn_GuardarDatosArchivosTimbrador(objFactura, "FacturaTimbrador", cadena);
                }
                else
                { //Se realiza solo actualización con la ruta de s3                    
                    objArchivoFactura.sNomArchivoXml = objFactura.sSerie + objFactura.sNoFactura + ".xml";
                    objArchivoFactura.sNomArchivoPdf = objFactura.sSerie + objFactura.sNoFactura + ".pdf";
                    //Se crea la consulta
                    sQuery = " update tArchivosFacturaTimbrador set ruta_S3='Facturacion/CuentaGastos/" + objFactura.sFolioOVNADSI + "' where idFacturaTimbrador='" + objFactura.iIdFactura + "'";
                    //Se ejecuta el método para obtener datos
                    objConexion.ejecutarComando(sQuery);
                }
            }
            else
            {
                objArchivoFactura.sRutaProyecto = rutaProyecto;
                objArchivoFactura.sCarpeta = "FacturaTimbrador//" + carpeta;
                objArchivoFactura.sNomArchivoPdf = objFactura.sSerie + objFactura.sNoFactura + ".pdf";
            }

            ////instancia clase para mover archivos a direccion ftp
            //ServicioFtp objServicioFtp = new ServicioFtp("transferenciaArchivo");
            ////obtine configuración del servidor ftp
            //objServicioFtp.fn_ObtenerServidorFtp(objServicioFtp);
            ////transfiere archivo a la dirección ftp configurada fn_MoverArchivoAFtp(ServicioFtp objServicioFtp, ArchivoFactura objArchivoFactura, string rutaProyecto)
            //objServicioFtp.fn_MoverArchivoAFtp(objServicioFtp, objArchivoFactura, rutaProyecto + carpeta);

            //Se envian archivos al S3
            ServicioS3 servicioS3 = new ServicioS3();
            //se buscan las rutas donde se va almacenar de manera local(sRutaArchivoLocal) y en en S3(sRutaDestinoBucketS3)
            servicioS3.fn_BuscarRutasMover(servicioS3, "CuentaGastos");
            servicioS3.sRutaArchivoLocal = HttpContext.Current.Server.MapPath("~\\Documentos\\FacturaTimbrador\\");
            string sRutaLocal = servicioS3.sRutaArchivoLocal + objFactura.sFolioOVNADSI + "\\";
            servicioS3.sRutaDestinoBucketS3 = servicioS3.sRutaDestinoBucketS3 + objFactura.sFolioOVNADSI + "/";
            //Guardado de Archivo PDF
            servicioS3.sRutaArchivoLocal = sRutaLocal + objArchivoFactura.sNomArchivoPdf;            
            servicioS3.sNombreArchivo = objArchivoFactura.sNomArchivoPdf;

            //se guarda el archivo en s3 "Mover"
            bool bTags = true;// se hace el envio con Tags
            servicioS3.fn_ServiciosS3(servicioS3, "Mover", bTags);
            
            //Se verifica si existe archivo xml
            if (objFactura.sXML != null && objFactura.sXML != "")
            {
                //Guardado de Archivo xml
                servicioS3.sRutaArchivoLocal = HttpContext.Current.Server.MapPath("~\\Documentos\\FacturaTimbrador\\");
                sRutaLocal = servicioS3.sRutaArchivoLocal + objFactura.sFolioOVNADSI + "\\";
                servicioS3.sRutaArchivoLocal = sRutaLocal + objArchivoFactura.sNomArchivoXml;
                servicioS3.sNombreArchivo = objArchivoFactura.sNomArchivoXml;

                //se guarda el archivo en s3 "Mover"
                servicioS3.fn_ServiciosS3(servicioS3, "Mover", bTags);
            }

            //se elimina la carpeta de facturas del servidor aplicativo
            if (System.IO.Directory.Exists(rutaProyecto + carpeta))
                System.IO.Directory.Delete(rutaProyecto + carpeta, true);
        }
        catch (Exception e)
        {
            string ex = e.Message;
        }
    }

    /// <summary>
    /// Metodo para guardar los datos de los archivos en base de datos
    /// </summary>
    /// <param name="objFactura"></param>
    /// <param name="sCarpeta"></param>
    /// <param name="sCadenaXML"></param>
    public void fn_GuardarDatosArchivosTimbrador(Factura objFactura, string sCarpeta, string sCadenaXML)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        string sRutaS3;
        if (objFactura.sRutaS3 != "")
        {
            sRutaS3 = "'" + objFactura.sRutaS3 + objFactura.sFolioOVNADSI + "'";
        }
        else
        { sRutaS3 = "null"; }

        //Se crea la consulta
        string sQuery = " INSERT INTO tArchivosFacturaTimbrador(nomXML,nomPDF,rutaXML,rutaPDF,cadenaXML,idFacturaTimbrador,ruta_S3) " +
            "VALUES ('" + objFactura.sSerie + objFactura.sNoFactura + ".xml','" + objFactura.sSerie + objFactura.sNoFactura + ".pdf','" + sCarpeta + "'+'\\'+'" + objFactura.sFolioOVNADSI + "'+'\\'+'" + objFactura.sSerie + objFactura.sNoFactura + ".xml','" + sCarpeta + "'+'\\'+'" + objFactura.sFolioOVNADSI + "'+'\\'+'" + objFactura.sSerie + objFactura.sNoFactura + ".pdf'," + sCadenaXML + ",'" + objFactura.iIdFactura + "'," + sRutaS3 + ")";
        //Se ejecuta el método para obtener datos
        objConexion.ejecutarComando(sQuery);
    }

    /// <summary>
    /// Metodo para devolver el detalle de la factura del timbrador
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ObtenerDatosFacturaTimbrador(Factura objFactura)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "sNoFactura", "sFolio", "sEmisor", "sRFCEmisor", "sReceptor", "sRFCReceptor", "sSerie", "sTipoPago", "sFormaPago", "sMetodoPago", "sLugar", "sMoneda", "iFacturarA", "iArchivoXML" };
        //Se crea la consulta
        string sQuery = " SELECT tft.noFactura AS sNoFactura, tft.UUID AS sFolio, ISNULL(tft.nombreProveedor,'-') AS sEmisor,  " +
                        "ISNULL(tft.rfcProveedor,'-') AS sRFCEmisor,ISNULL(tft.nombreCliente,'-') AS sReceptor,  " +
                        "ISNULL(tft.rfcCliente,'-') AS sRFCReceptor, tft.noSerie AS sSerie, ISNULL(tft.tipoPago,'-') AS sTipoPago,  " +
                        "ISNULL(tft.formaPago,'-') AS sFormaPago, ISNULL(tft.MetodoPago,'-') AS sMetodoPago,  " +
                        "CASE WHEN tft.pais != '' THEN tft.pais ELSE '-' END AS sLugar, tft.moneda AS sMoneda, " +
                        "CASE WHEN tft.rfcCliente is null THEN 0 ELSE CASE WHEN(tft.rfcCliente in (SELECT tc.rfc FROM tComitente tc)) THEN 1 ELSE 2 END END AS iFacturarA, " +
                        "case when tft.cadenaXML is null then 'O' else '1' end  AS iArchivoXML " +
                        "FROM tFacturaTimbrador tft WHERE tft.idFacturaTimbrador =" + objFactura.iIdFactura;

        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<Factura>(sQuery, arrAtributos, objFactura);
    }

    /// <summary>
    /// Método para obtener detalle de lo conceptos de la factura del timbrador
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ObtenerDetalleConceptosTimbrador(Factura objFactura)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "sSubtotalXML", "sIVAXML", "sRetencionXML", "sDescuentoXML", "sTotalXML" };
        //Se crea la consulta
        string sQuery2 = "SELECT CONVERT(VARCHAR(100), convert(money,  ISNULL(tf.subtotal,0)), 1) AS sSubtotalXML,  " +
                         " CONVERT(VARCHAR(100), convert(money,  ISNULL(tf.ivaTotal,0)), 1) AS sIVAXML,  " +
                         " CONVERT(VARCHAR(100), convert(money,  ISNULL(tf.retencionTotal,0)), 1)  AS sRetencionXML,  " +
                         " CONVERT(VARCHAR(100), convert(money,  0), 1)  AS sDescuentoXML,  " +
                         " CONVERT(VARCHAR(100), convert(money,  ISNULL(tf.monto,0)), 1) AS sTotalXML  " +
                         " FROM tFacturaTimbrador tf WHERE tf.idFacturaTimbrador = " + objFactura.iIdFactura;
        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<Factura>(sQuery2, arrAtributos, objFactura);
    }

    /// <summary>
    /// Metodo para obtener las rutas de los archivos
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ObtenerDatosTimbrador(Factura objFactura)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "iIdFactura", "sNoFactura", "sSerie", "sCuentaGastos" };
        //Se crea la consulta
        string sQuery = "select tft.idFacturaTimbrador AS iIdFactura,tft.noFactura AS sNoFactura,tft.noSerie AS sSerie, REPLACE(tov.cuentaGastos,'/','-') as sCuentaGastos " +
                         "from tFacturaTimbrador tft " +
                         "INNER JOIN tArchivosFacturaTimbrador taf on tft.idFacturaTimbrador=taf.idFacturaTimbrador " +
                         "inner join tOrdenVenta tov on tft.folioOVNADSI = tov.folioOrdenVenta " +
                         "where tft.idFacturaTimbrador=" + objFactura.iIdFactura;
        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<Factura>(sQuery, arrAtributos, objFactura);
    }

    /// <summary>
    /// metodo para obtener estatus si es rechazada por ss
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ObtenerEstatusFacturaRechazada(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar si es una factura en estatus rechazada por SS
        string sQuery = "select case when (tf.idEstatusFactura  in (22)) then " +
                                 "0  else 1  end " +
                             "FROM tFactura tf where " +
                             " tf.idFactura = " + objFactura.iIdFactura;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

        /// poner mensaje que toca por el error que existe, consultar EN REFERENCIA ION y en cuentas Por Pagar ION
        int iRes = int.Parse(sRes[1]);
        string sMensaje = "";
        if (iRes == 0)
        { // la factura esta en estatus rechazada
          // variable para devolver mensaje

            // revisa si el error fue en cuentas por pagar
            sQuery = "select top 1 ION_FLAG from tCuentasPorPagar_ION where numFactura  = " +
                                        "(select serie + noFactura from tfactura where idFactura = " + objFactura.iIdFactura + " ) order by idCuentasPorPagar_ION desc ";
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // checa si hay resultado
            int.TryParse(sRes[1], out iRes);
            if (iRes == 2) // El ion_Flag esta en 2, rechazado
            {
                // revisa el error fue en factura directa 
                sQuery = "select top 1 ION_FLAG from tFacturaDirectaCompras_ION where numFactura  = " +
                                   "(select serie + noFactura from tfactura where idFactura = " + objFactura.iIdFactura + ") order by idFacturaDirectaCompras_ION desc "; ;

                sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                if (int.Parse(sRes[1]) == 2) // El ion_Flag esta en 2, rechazado
                {
                    // el error tambien esta reflejado en cuentas por pagar
                    sMensaje = "Revisa en SUN System el error que se genero en el primer envio la factura a compras, " +
                        "¿Deseas volver a enviar la factura?";
                    iRes = 0;
                }
                else
                {
                    sMensaje = "Ocurrio un error en un envio previo de la cuenta por pagar a SUN Systems, " +
                                    "   ¿Deseas volver a enviar la factura? ";
                    iRes = 0;
                }
            }
            else
            {
                // se tiene un estatus conveniente en la factura
                iRes = 1;
            }

        }
        //Se retorna el sResultado 
        objFactura.iResultado = iRes;
        objFactura.sMensaje = sMensaje;
    }
    /// <summary>
    /// valida que el nombre del archivo pdf no exista
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ValidarArchivoPdf(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar si ya existe el nombre del archivo
        string sQuery = "select COUNT(1) from tArchivosFactura ta " +
                                               " where nomPDF ='" + objFactura.sNomArchivoPdf.Trim() + ".pdf'";
        // 
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

        if (sRes[1] != "0")
        {
            // se obtiene numero de archivos de factura
            sQuery = "select COUNT(1) from tArchivosFactura";
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // se asigna el nombre del archivo
            objFactura.sNomArchivoPdf = objFactura.sNomArchivoPdf + sRes[1];
            objFactura.iResultado = 1;
        }
        else if (sRes[1] == "0")
        {
            objFactura.iResultado = 1;
        }
        else
        {
            objFactura.iResultado = 0;
        }
    }

    /// <summary>
    /// valida que el nombre del archivo xml no exista
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ValidarArchivoXML(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar si ya existe el nombre del archivo
        string sQuery = "select COUNT(1) from tArchivosFactura ta " +
                                               " where nomXML ='" + objFactura.sNombreXML.Trim() + ".xml'";
        // 
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

        if (sRes[1] != "0")
        {
            // se obtiene numero de archivos de factura
            sQuery = "select COUNT(1) from tArchivosFactura";
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // se asigna el nombre del archivo
            objFactura.sNombreXML = objFactura.sNombreXML + sRes[1];
            objFactura.iResultado = 1;
        }
        else if (sRes[1] == "0")
        {
            objFactura.iResultado = 1;
        }
        else
        {
            objFactura.iResultado = 0;
        }
    }

    /// <summary>
    /// Método para modificar el tipo de cambio de la factura
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ModificarTCFactura(Factura objFactura)
    {
        //Se instancia la clase de conexión
        Conexion objConexion = new Conexion();
        //Query
        string sQuery = "update tFactura set tipoCambio=" + objFactura.fTipoCambio + " where idFactura=" + objFactura.iIdFactura;
        //string sQuery = "";
        //Se ejecuta
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se realiza validación
        if (sRes[0] == "1")
        {
            objFactura.iResultado = 1;
        }
        else
        {
            objFactura.iResultado = 0;
            objFactura.sMensaje = "No se pudo actualizar el tipo de cambio";
        }
    }

    /// <summary>
    /// Metodo para validar si la factura tiene tipo de cambio
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ObtenerTipoCambio(Factura objFactura)
    {
        try
        {
            //Se instancia la clase
            Conexion objConexion = new Conexion();
            //Se geera la query
            string sQuery = "select count(*) from tFactura where idFactura=" + objFactura.iIdFactura + " and tipoCambio is not null";

            //Se ejecuta la consulta
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            //Se valida si contiene tipo de cambio
            if (int.Parse(sRes[1]) > 0)
            {
                //Se obtiene la consulta de conocer si es factura corresponsal
                sQuery = "select count(1) from tFactura where idFactura=" + objFactura.iIdFactura + " and moneda='USD' and tipoCambio is not null " +
                        "and idEstatusFactura = 20";
                //Se ejecuta la consulta
                sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                //Se valida si la factura es de corresponsal para bloquear el tipo de cambio
                if (int.Parse(sRes[1]) >= 1)
                {
                    //Si es de corresponsal se bloquea con un 2
                    objFactura.iResultado = 2;
                }
                else
                {
                    //Si la factura es normal no se bloquea y se usa el 1
                    objFactura.iResultado = 1;
                }
                //Se obtiene el tipo de cambio
                sQuery = "select tipoCambio from tFactura where idFactura=" + objFactura.iIdFactura;
                sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                objFactura.fTipoCambio = float.Parse(sRes[1]);
            }
            else
            {
                //No se asigna tipo de cambio
                objFactura.iResultado = 0;
            }
        }
        catch
        {
            //No se asigna tipo de cambio
            objFactura.iResultado = 0;
        }
    }

    /// <summary>
    /// Método para consultar el tipo de factura
    /// </summary>
    /// <param name="iIdFactura"></param>
    /// <returns></returns>
    public Resultado fn_ConsultarTipoFactura(int iIdFactura)
    {
        //Se instancia la clase
        Resultado objResultado = new Resultado();
        Conexion objConexion = new Conexion();
        //Se crea la consulta
        string sQuery = "select iTipo from tFactura where idFactura="+iIdFactura;
        //Se ejecuta la consulta
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se asigna el resultado
        objResultado.iResultado =int.Parse(sRes[1]);
        //se devuelve el resultado
        return objResultado;
    }

    /// <summary>
    /// Método para validar si el proveedor de la factura tiene codigo de analisis
    /// </summary>
    /// <param name="iIdFactura"></param>
    /// <returns></returns>
    private bool fn_ValidaProveedorTerceroFactura(int iIdFactura)
    {
        //Se instacia la clase
        Conexion objConexion = new Conexion();
        //Se crea la consulta
        string sQuery = @"select count(1)
                        from tProveedor tp 
                        inner join tTipoProveedor ttp on tp.idProveedor = ttp.idProveedor
                        inner join cTipoProveedor ctp on  ttp.idTipo = ctp.idTipoProveedor
                        where tp.idProveedor = (SELECT tf.idProveedor 
						                        from tFactura tf 
						                        where tf.idFactura = "+ iIdFactura + @")
                        and ctp.idTipoProveedor = (SELECT isnull(tf.iTipo,1)
							                        from tFactura tf 
							                        where tf.idFactura = "+ iIdFactura + ")";
        //Se ejecuta la consulta
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se asigna el resultado
        if (sRes[0] == "1")
        {
            //Se valida si obtuvo resultado
            try
            {
                //Se trae resultado significa que si hay codigo
                if (int.Parse(sRes[1]) != 0)
                {
                    return true;
                }
                else //Si trae resultado 0 significa que no hay codigo
                {
                    return false;
                }
            }
            catch
            {
                //Continua al siguiente proceso por si hay error
                return true;
            }
        }
        else
        {
            //Continua al siguiente proceso por si hay error
            return true;
        }
    }

    /// <summary>
    /// Método para validar si el tipo de factura es de referencia corresponsal y no es tipo honorario
    /// </summary>
    /// <param name="iIdFactura"></param>
    /// <returns></returns>
    private bool fn_ValidarTipoFactura(int iIdFactura)
    {
        //Se instacia la clase
        Conexion objConexion = new Conexion();
        //Se crea la consulta
        string sQuery = @"select case when(ct.nomTipoReferencia='Corresponsal' and isnull(tf.honorarios,0)=1)
                        THEN '1' ELSE 
	                        CASE WHEN (ct.nomTipoReferencia='Corresponsal')
	                        THEN '2' ELSE '0' END
                        END from tFactura tf 
                        inner join tSubReferencia ts on ts.idSubReferencia=tf.idSubReferencia
                        inner join cTipoReferencia ct on ct.idTipoReferencia=ts.idTipoReferencia
                        where idFactura="+ iIdFactura;
        //Se ejecuta la consulta
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se asigna el resultado
        if (sRes[0] == "1")
        {
            //El resultado 1=significa que es una factura de referencia corresponsal y de honorarios y esta no se valida
            //El resultado 0=significa que es una factura que no es de referencia corresponsal y esta no se valida
            if (sRes[1] == "1" || sRes[1] == "0")
            {
                return true;
            }
            else if(sRes[1] == "2")//El resultado 2=significa que es una factura de referencia corresponsal y esta se debe validar
            {
                return false;
            }
            else//Se coloca el else si hay un error continua con la validacion
            {
                return false;
            }
        }
        else//Se coloca el else si hay un error continua con la validacion
        {
            return false;
        }
    }

    public void fn_ValidaFacturaComplementoPago(Factura objFactura)
    {
        Conexion objConexion = new Conexion();
        string sQuery = "SELECT 'No. '+TC.noComplementoPago+' UUID:'+ TC.UUID AS sContenido FROM tComplementoPago TC " +
                            "INNER JOIN tFactura TF ON TF.idComplementoPago = TC.idComplementoPago " +
                            "WHERE TC.idEstatusComplementoPago != '2' AND TF.idEstatusFactura IN(6,14,16,18,19,20) AND TF.idFactura = '" + objFactura.iIdFactura + "';";
        //Se ejecuta la consulta
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se valida si se ejecuto la consulta correctamente
        if (sRes[0] == "1")
        {
            //Se valida si la factura puede proceder a cambio,eliminacion, o cancelacion
            if (sRes[1] !="" && sRes[1] != null)
            {
                objFactura.iResultado = 0;
                objFactura.sMensaje = "No se permite la cancelación de la factura porque se encuentra relacionada al complemento de pago " + sRes[1].ToString();
                //Se manda verdadero y procede
                //return true;
            }
            else
            {
                objFactura.iResultado = 1;
                objFactura.sMensaje = "Exito";
                //Al no proceder se envia falso
                //return false;
            }
        }
        else
        {
            objFactura.iResultado = 2;
            objFactura.sMensaje = sRes[0].ToString();
        }
    }

    public void fn_GenerarSubTabla(Factura objReferencia, string sId)
    {
        //Se verifica el contenido
        if (objReferencia.sContenido != "0")
        {
            string sQuery;
            sQuery = @"SELECT tf.UUID sUuid,tf.noFactura sNoFactura,tf.fechaFactura sFechaFactura,ct.conceptoTipoPago sConceptoTipoPago,tf.moneda sMoneda, cef.nomEstatusFactura sNomEstatusFactura,
                    tlf.fecha sFecha,tu.nomUsuario+' '+tu.apPaterno sUsuario,cef.color sColor,tf.idFactura, tlf.idLogFactura 
                    from tLogFactura tlf 
                    INNER join tFactura tf on tlf.idFactura = tf.idFactura 
                    INNER join cTipoPago ct on tf.idTipoPago = ct.idTipoPago 
                    INNER join cEstatusFactura cef on cef.idEstatusFactura = tlf.idEstatusFactura 
                    INNER join tUsuarios tu on tu.idUsuario = tlf.idUsuario 
                    WHERE tf.idFactura = " + sId + " order by tlf.fecha desc";

            //Se instancia la clase conexión
            Conexion objConexion = new Conexion();
            //Se crea la variable para almacenar datos
            DataSet dsDatos;
            //Se ejecuta la consulta para obtener los embalajes
            dsDatos = objConexion.ejecutarConsultaRegistroMultiplesDataSet(sQuery, "subreferencias");
            //Se verifica que se tengan embalajes asignados
            if (dsDatos.Tables["subreferencias"].Rows.Count > 0)
            {
                foreach (DataRow registro in dsDatos.Tables["subreferencias"].Rows)
                {
                    //Se crea la subreferencia
                    objReferencia.sContenido += "<table class='table'>" +
                                "<tbody>" +
                                    "<tr style='background-color:#ddd;'>" +
                                        "<td style='width:16%' class='" + registro["sColor"] + "'>" + registro["sUuid"] + "</td>" +
                                        "<td style='width:12%'>" + registro["sNoFactura"] + "</td>" +
                                        "<td style='width:12%'>" + registro["sFechaFactura"] + "</td>" +
                                        "<td style='width:12%'>" + registro["sConceptoTipoPago"] + "</td>" +
                                        "<td style='width:12%'>" + registro["sMoneda"] + "</td>" +
                                        "<td style='width:12%'>" + registro["sNomEstatusFactura"] + "</td>" +
                                        "<td style='width:12%'>" + registro["sfecha"] + "</td>" +
                                        "<td style='width:12%'>" + registro["sUsuario"] + "</td>" +
                                    "</tr>" +
                                "</tbody>" +
                            "</table>";
                }
            }
        }
        else
        {
            //Se crea contenido inicio
            objReferencia.sContenido = "<div style='color: #3c763d; background-color: #90C63D; border-color: #d6e9c6;font-size:20px;border-radius: 5px;' class='text-center'><b>Seleccione un número de factura</b></div>";
        }
    }

    /// <summary>
    /// Método para Guardar Factura de Costo General
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_GuardarFacturaCostoGeneral(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarFacturaCostoGeneral", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP  
                objConexion.agregarParametroSP("@iIdFacturaE", SqlDbType.Int, objFactura.iIdFactura.ToString());
                objConexion.agregarParametroSP("@iIdUsuario", SqlDbType.Int, objFactura.iIdUsuario.ToString());
                objConexion.agregarParametroSP("@sIdSubReferencia", SqlDbType.VarChar, objFactura.iIdSubReferencia);
                objConexion.agregarParametroSP("@iIdSolicitudTrans", SqlDbType.Int, objFactura.iIdSolicitudTrans.ToString());
                objConexion.agregarParametroSP("@sSerie", SqlDbType.VarChar, objFactura.sSerie);
                objConexion.agregarParametroSP("@sNoFactura", SqlDbType.VarChar, objFactura.sNoFactura); 
                objConexion.agregarParametroSP("@sPedimento", SqlDbType.VarChar, objFactura.sPedimento);
                objConexion.agregarParametroSP("@iIdProveedor", SqlDbType.Int, objFactura.iIdProveedor.ToString());
                objConexion.agregarParametroSP("@sLugarEmision", SqlDbType.VarChar, objFactura.sLugarEmision);
                objConexion.agregarParametroSP("@iIdMoneda", SqlDbType.Int, objFactura.iIdMoneda.ToString());
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objFactura.iIdCliente.ToString());
                objConexion.agregarParametroSP("@iIdTipoPago", SqlDbType.Int, objFactura.iIdTipoPago.ToString());
                objConexion.agregarParametroSP("@iIdFormaPago", SqlDbType.Int, objFactura.iIdFormaPago.ToString());
                objConexion.agregarParametroSP("@iIdFaturarA", SqlDbType.Int, objFactura.iIdFaturarA.ToString());
                //objConexion.agregarParametroSP("@iIdSolicitudTrans", SqlDbType.Int, objFactura.arrIdSolicitud.ToString());
                objConexion.agregarParametroSP("@sMetodoPago", SqlDbType.VarChar, objFactura.sMetodoPago);
                objConexion.agregarParametroSP("@iIdAduana", SqlDbType.Int, objFactura.iIdAduana.ToString()); 
                //objConexion.agregarParametroSP("@iIdccosto", SqlDbType.Int, objFactura.iIdccosto.ToString());

                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    if (int.Parse(sResOut[1]) != 2)
                    {
                        //Se retorna el mensaje de éxito
                        objFactura.iResultado = 1;
                        objFactura.sMensaje = "Factura Guardada con éxito.";
                        objFactura.iIdFactura = int.Parse(sResOut[1]);

                        //Se verifica si se requiere cargar 3 archivos de factura
                    }
                    else
                    {
                        //Se retorna el mensaje de éxito
                        objFactura.iResultado = 2;
                        objFactura.sMensaje = "La Factura ya se encuentra registrada.";
                        objFactura.iIdFactura = int.Parse(sResOut[1]);

                    }
                }
                else
                {
                    //Se retorna el mensaje de error
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objFactura.iResultado = 0;
                objFactura.sMensaje = ex.Message;
            }
        }
    }


    /// <summary>
    /// Método para guardar relacion
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_AsignarRelacionClientePoveedorAduanaServicioFCG(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_asignarRelacionClienteProveedorAduanaServicioFCG", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP  

                objConexion.agregarParametroSP("@sIdSubReferencia", SqlDbType.VarChar, objFactura.iIdSubReferencia);
                objConexion.agregarParametroSP("@iIdServicio", SqlDbType.Int, objFactura.iIdServicio.ToString());
                objConexion.agregarParametroSP("@iIdProveedor", SqlDbType.Int, objFactura.iIdProveedor.ToString());
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objFactura.iIdCliente.ToString());
                objConexion.agregarParametroSP("@iAsignar", SqlDbType.Int, objFactura.iType.ToString());
                objConexion.agregarParametroSP("@iIdAduana1", SqlDbType.Int, objFactura.iIdAduana.ToString());

                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objFactura.iResultado = 1;
                    objFactura.sMensaje = "Relacion Agregada con éxito.";
                    objFactura.iIdFactura = int.Parse(sResOut[1]);
                }
                else
                {
                    //Se retorna el mensaje de error
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objFactura.iResultado = 0;
                objFactura.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para guardar Datos de Solicitud Transferencia en factura Costo General
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_GuardarDatosSolicitudTransFacturaCG(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        //SE VERIFICA SI SON VARIOS DATOS A INSERTAR
        if (objFactura.iIdCCosto != 0)
        { //se inserta solo un dato

            string sQuery1 = "update tFactura set idCodigoCosto=" + objFactura.iIdCCosto + " where idFactura=" + objFactura.iIdFactura;

            //Se ejecuta
            string[] sRes1 = objConexion.ejecutarConsultaRegistroSimple(sQuery1);
            //Se realiza validación
            if (sRes1[0] == "1")
            {
                objFactura.iResultado = 1;
                objFactura.sMensaje = "CCosto asignado con éxito.";
            }
            else
            {
                objFactura.iResultado = 0;
                objFactura.sMensaje = "No se pudo actualizar la factura";
            }

        }
        else if (objFactura.iIdCliente != 0) {

            string sQuery2 = "update tFactura set idCliente=" + objFactura.iIdCliente + " where idFactura=" + objFactura.iIdFactura;

            //Se ejecuta
            string[] sRes2 = objConexion.ejecutarConsultaRegistroSimple(sQuery2);
            //Se realiza validación
            if (sRes2[0] == "1")
            {
                objFactura.iResultado = 1;
                objFactura.sMensaje = "Receptor asignado éxito.";
            }
            else
            {
                objFactura.iResultado = 0;
                objFactura.sMensaje = "No se pudo actualizar la factura";
            }
        }
        else
        {

            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_GuardarDatosSolicitudTransFacturaCG", 0);
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP 
                    objConexion.agregarParametroSP("@iIdSolicitudTrans", SqlDbType.Int, objFactura.iIdSolicitudTrans.ToString());
                    objConexion.agregarParametroSP("@iIdReferencia", SqlDbType.Int, objFactura.iIdReferencia.ToString());
                    objConexion.agregarParametroSP("@iIdFactura", SqlDbType.Int, objFactura.iIdFactura.ToString());
                    objConexion.agregarParametroSP("@iPedimento", SqlDbType.Int, objFactura.sPedimento);
                    objConexion.agregarParametroSP("@iIdAduana", SqlDbType.Int, objFactura.iIdAduana.ToString());
                    objConexion.agregarParametroSP("@iIdFormaPago", SqlDbType.Int, objFactura.iIdFormaPago.ToString());

                    //Se ejecuta el SP
                    sRes = objConexion.ejecutarProc();
                    if (sRes == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objFactura.iResultado = 1;
                        objFactura.sMensaje = "Factura Actualizada con éxito.";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objFactura.iResultado = 0;
                        objFactura.sMensaje = sRes;
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = ex.Message;
                }
            }
        }
    }

    /// <summary>
    /// Método para agregar ruta de Factura Costo general
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_AgregarPDFFacturaCostoGeneral(Factura objFactura, string sCarpeta)
    {
        // Se instancia la clase conexión.
        Conexion objConexion = new Conexion();

        string sRutaPDF = "";
        string sArchivoPDF = "";
        string sRutaProyecto = HttpContext.Current.Server.MapPath("~//Documentos//Factura//");
        //sRutaPDF = sRutaProyecto + objFactura.sCarpeta; //AXL-AB-28393-A\AXL-AB-28393-A.pdf
        sRutaPDF = sRutaProyecto + sCarpeta + "\\" + objFactura.sNomArchivoPdf;
        byte[] aArchivo = null;
        using (FileStream oArchivo = new FileStream(sRutaPDF, FileMode.Open, FileAccess.Read))
        {
            aArchivo = System.IO.File.ReadAllBytes(sRutaPDF);
            oArchivo.Read(aArchivo, 0, Convert.ToInt32(aArchivo.Length));
            oArchivo.Close();
        }
        sArchivoPDF = Convert.ToBase64String(aArchivo);

        // Insert de Archivo de Factura.
        string sQuery = @" if((select count(*) from tArchivosFactura where idFactura="+ objFactura.sIdFactura +")!=0)"+
                            @" begin --edita resgistro
		                         update tArchivosFactura set nomPDF= '" + objFactura.sNomArchivoPdf + "',rutaPDF= '" + objFactura.sCarpeta + "', cadenaPDF64='" + sArchivoPDF + "',rutaPDF_S3='" + objFactura.sCarpeta_S3 + "' where idFactura=" + objFactura.sIdFactura +
                            @" end 
                          else
	                        begin --inserta registro
                                 insert into tArchivosFactura (nomXML,nomPDF,rutaXML,rutaPDF,cadenaXML,idFactura,cadenaXML64,cadenaPDF64,rutaPDF_S3)
                                 values (null,'" + objFactura.sNomArchivoPdf + "',null,'" + objFactura.sCarpeta + "',null," + objFactura.sIdFactura + ",null,'" + sArchivoPDF + "','" + objFactura.sCarpeta_S3 + "')" +
                            " end";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
    }
    /// <summary>
    /// valida que el nombre del archivo pdf de Factura Costo General original no exista
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ValidarArchivoPdfFCGO(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar si ya existe el nombre del archivo
        string sQuery = "select COUNT(1) from tArchivoFacturaCG ta " +
                                               " where nomPDF ='" + objFactura.sNomArchivoPdf.Trim() + ".pdf'";

        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

        if (sRes[1] != "0")
        {
            // se obtiene numero de archivos de factura
            sQuery = "select COUNT(1) from tArchivoFacturaCG";
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // se asigna el nombre del archivo
            objFactura.sNomArchivoPdf = objFactura.sNomArchivoPdf + sRes[1];
            objFactura.iResultado = 1;
        }
        else if (sRes[1] == "0")
        {
            objFactura.iResultado = 1;
        }
        else
        {
            objFactura.iResultado = 0;
        }
    }

    /// <summary>
    /// valida que el nombre del archivo xml de Factura Costo General no exista
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ValidarArchivoXMLFCGO(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar si ya existe el nombre del archivo
        string sQuery = "select COUNT(1) from tArchivoFacturaCG ta " +
                                               " where nomXML ='" + objFactura.sNombreXML.Trim() + ".xml'";
        // 
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

        if (sRes[1] != "0")
        {
            // se obtiene numero de archivos de factura
            sQuery = "select COUNT(1) from tArchivoFacturaCG";
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // se asigna el nombre del archivo
            objFactura.sNombreXML = objFactura.sNombreXML + sRes[1];
            objFactura.iResultado = 1;
        }
        else if (sRes[1] == "0")
        {
            objFactura.iResultado = 1;
        }
        else
        {
            objFactura.iResultado = 0;
        }
    }

    public void fn_ConsultaInfoAdd(Factura objFactura)
    {
        string sQuery = @"select CONCAT(tusu.nomUsuario,' ',tusu.apPaterno,' ',tusu.apMaterno) as nombre,tinf.semanaenvio,CONVERT(VARCHAR(10), tinf.fechaenvio, 103) as fechaenvio,
                          tinf.referenciaNumerica,tinf.referenciaAlfa,tp.CorreoNotificacionPago, tinf.estatusrevicionF,tinf.estatusrevicionC,CONVERT(VARCHAR(10), fechaRecepcionSol, 103),CONVERT(VARCHAR(10), fechaLimitePago, 103),tinf.idEtiquetaGastoAdd  
                          FROM tFactura tf 
						  LEFT JOIN tInfoAddFacturaPropia tinf  on tinf.idFactura=tf.idFactura
						  LEFT JOIN tGasto tg on tg.idGasto=tf.idGasto
						  LEFT JOIN tUsuarios tusu on tusu.idUsuario=tg.idUsuarioAutoriza
						  LEFT JOIN tProveedor tp on tp.idProveedor=tf.idProveedor
                          where tf.idFactura='" + objFactura.iIdFactura + "';";
        string[] arrAtributos = { "sUsuario", "sNumSemanaEnvio", "sFechaEnvio", "iRefNumerica", "sRefAlfaNumerica", "sCorreoNotificacionPago", "iEstatusRevicionF", "iEstatusRevicionC", "sFechaRecepcionSolicitud", "sFechaLimitePago", "iEtiquetaGasto" };
        Conexion objConexion = new Conexion();
        objConexion.ejecutaRecuperaObjeto<Factura>(sQuery, arrAtributos, objFactura);
    }
    public void fn_GuardarInfoAdd(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardaInfoAddPropias", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP  

                objConexion.agregarParametroSP("@idFactura", SqlDbType.Int, objFactura.iIdFactura.ToString());
                //objConexion.agregarParametroSP("@codigoProveedor", SqlDbType.VarChar, objFactura.sProveedor);
                //objConexion.agregarParametroSP("@numeroGastofijo", SqlDbType.VarChar, objFactura.sCveGasto);
                //objConexion.agregarParametroSP("@idUsuario", SqlDbType.Int, objFactura.iIdUsuario.ToString());
                objConexion.agregarParametroSP("@semanaEnvio", SqlDbType.VarChar, objFactura.sNumSemanaEnvio.ToString());
                objConexion.agregarParametroSP("@fechaEnvio", SqlDbType.VarChar, objFactura.sFechaEnvio);
                //objConexion.agregarParametroSP("@estatus", SqlDbType.Int,objFactura.sEstatusFactura);
                objConexion.agregarParametroSP("@iRefNumerica", SqlDbType.Int, objFactura.iRefNumerica.ToString());
                objConexion.agregarParametroSP("@sRefAlafaNumerica", SqlDbType.VarChar, objFactura.sRefAlfaNumerica);
                objConexion.agregarParametroSP("@estatusRevicionF", SqlDbType.Int, objFactura.iEstatusRevicionF.ToString());
                objConexion.agregarParametroSP("@estatusRevicionC", SqlDbType.Int, objFactura.iEstatusRevicionC.ToString());
                objConexion.agregarParametroSP("@fechaRep", SqlDbType.VarChar, objFactura.sFechaRecepcionSolicitud);
                objConexion.agregarParametroSP("@fechaLim", SqlDbType.VarChar, objFactura.sFechaLimitePago);
                objConexion.agregarParametroSP("@idEtiquetaGastoAdd", SqlDbType.Int, objFactura.iEtiquetaGasto.ToString());

                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    if (sResOut[1] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objFactura.iResultado = 1;
                        objFactura.sMensaje = "Agregada con éxito.";
                    }
                    else if (sResOut[1] == "2")
                    {
                        //Se retorna el mensaje de éxito
                        objFactura.iResultado = 1;
                        objFactura.sMensaje = "Actualizada con éxito.";
                    }
                }
                else
                {
                    //Se retorna el mensaje de error
                    objFactura.iResultado = 0;
                    objFactura.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objFactura.iResultado = 0;
                objFactura.sMensaje = ex.Message;
            }
        }
    }
    public void fn_OptenerValidarFacturaSun(Factura objFactura)
    {
        //Se instancia la clase conexión 
        //Conexion objConexion = new Conexion();
        ////sQuery para validar
        //string sQuery = @"select case when (tinf.estatusRevicionC=1 and tinf.estatusRevicionF=1) then 
        //                        1  else 0  end
        //                    FROM tFactura tf  LEFT JOIN tInfoAddFacturaPropia tinf on tinf.idFactura = tf.idFactura

        //                    where tf.idEstatusFactura not in 
        //                    (select idEstatusFactura from cEstatusFactura where nomEstatusFactura = 'Cancelada') 
        //                    and tf.idFactura = " + objFactura.iIdFactura;
        //string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        ////Se retorna el sResultado 
        //objFactura.iResultado = int.Parse(sRes[1]);
        objFactura.iResultado = 1;
    }
    public void fn_ValidarUsuEnvioSun(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar
           string sQuery = @"select (case when count(tucr.idRolUsuarioComitente)>0 then 1 else 0 end )
                        from tUsuarios tu  
                        inner join tUsuarioComitente tuc on tu.idUsuario=tuc.idUsuario
                        inner join tUsuarioComitenteRol tucr on tuc.idUsuarioComitente=tucr.idUsuarioComitente
                        inner join cRol cr on cr.idRol=tucr.idRol
                        where cr.nomRol='ComprasModGastosPropios-User' and tu.idUsuario='" + objFactura.iIdUsuario + "';";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

        //Se retorna el sResultado 
        objFactura.iResultado = int.Parse(sRes[1]);
    }
    public void fn_ValidarUsuConta(Factura objFactura)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar
        string sQuery = @"select (case when count(tucr.idRolUsuarioComitente)>0 then 1 else 0 end )
                        from tUsuarios tu  
                        inner join tUsuarioComitente tuc on tu.idUsuario=tuc.idUsuario
                        inner join tUsuarioComitenteRol tucr on tuc.idUsuarioComitente=tucr.idUsuarioComitente
                        inner join cRol cr on cr.idRol=tucr.idRol
                        where cr.nomRol in ('ContabilidadModGastosPropios-User','ContabilidadModGastosPropios-Gerente-User') and tu.idUsuario='" + objFactura.iIdUsuario + "';";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

        //Se retorna el sResultado 
        objFactura.iResultado = int.Parse(sRes[1]);
    }
    public void fn_ValidaCancelarFacturaPropia(Factura objFactura)
    {
        try
        {
            Conexion objConexion = new Conexion();
            objFactura.sMensaje = "";
            string MensajeError = "";
            string ComplementoRespuesta = "";

            // Confirmar si la Factura esta vinculada a un complemento Pago ---------------------------------------------------------------------------------------

            string [] sArrAtributos = new string[] { "sContenido", "sUUID", "iTipoFactura" };
            string sRes = objConexion.generarSP("pa_ValidarCancelacionFacturaPropiaCP", 0);

            if (sRes == "1")
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdFactura", SqlDbType.Int, objFactura.iIdFactura.ToString());
                //Se ejecuta el SP
                ComplementoRespuesta = objConexion.ejecutarProcRecuperarObjeto<Factura>(sArrAtributos, objFactura);

            }
            
            if (ComplementoRespuesta == "1")
            {
                //SI CUENTA CON UN COMLEMENTO Y ESTA EN ESTATUS EN PROCESO NO SE PUEDE CANCELAR
                if (objFactura.sContenido != "" && objFactura.sContenido != null)
                {
                    objFactura.iResultado = 1;
                    objFactura.sMensaje += "La Factura con el UUID: " + objFactura.sUUID + " se encuentra relacionada al complemento de pago " + objFactura.sContenido;
                    objFactura.sContenido = "";
                }
            }
            else
            {
                MensajeError += ComplementoRespuesta + "<br>";
            }



            // Si no encontro ningun fallo
            if (ComplementoRespuesta == "1" )
            {
                //si existe alguna coincidencia 
                if (objFactura.iResultado == 1)
                {
                    objFactura.sContenido = "<div style='color: #8a6d3b;background-color: #fcf8e3;border-color: #faebcc;'>" +
                                       "" + objFactura.sMensaje + "" +
                                       "</div>";
                }
                else
                {
                    objFactura.iResultado = 2;
                    objFactura.sMensaje = "¿Está seguro que desea cancelar la factura: " + objFactura.sUUID + "?.";
                    objFactura.sContenido = "" + objFactura.sMensaje + "";
                }

            }
            else
            {
                objFactura.iResultado = 0;
                objFactura.sMensaje = "Excepción no controlada: " + MensajeError;
            }
        }
        catch (Exception ex)
        {
            objFactura.iResultado = 0;
            objFactura.sMensaje = "Excepción no controlada: " + ex.Message.ToString();
        }
    }
}

