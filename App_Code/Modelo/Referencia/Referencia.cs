using OfficeOpenXml;
using OfficeOpenXml.FormulaParsing;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de Referencia
/// </summary>
public class Referencia
{
    public Referencia() { }
    
    //Se declaran las variables de la clase Referencia
    public int iIdFolioT { get; set; }
    public string arrIdNotaCredito { get; set; }
    public int iIdReferencia { get; set; }
    public int iIdSubReferencia { get; set; }
    public string sIdSubReferencia { get; set; }
    public string sNoReferenciaAdmin { get; set; }
    public string sNoReferenciaOpe { get; set; }
    public string sTipoOperacion { get; set; }
    public string sDenominacion { get; set; }
    public int iIdTipoOperacion { get; set; }
    public string sTipoReferencia { get; set; }
    public int iTipoReferencia { get; set; }
    public string sFechaAlta { get; set; }
    public string sEstatus { get; set; }
    // ALS
    public string sFechacerrada { get; set; }
    public int iIdEstatus { get; set; }
    public string sClavePedimento { get; set; }
    public string sPedimento { get; set; }
    public int iPedimento { get; set; }
    public string sClienteOpe { get; set; }
    public int iIdClienteOperativo { get; set; }
    public int iIdClienteContable { get; set; }
    public string sClienteConta { get; set; }
    public string sCvePedimento { get; set; }
    public int iIdCvePedimento { get; set; }
    public int iIdPlanta { get; set; }
    public string sPlanta { get; set; }
    public string arrIdFactura { get; set; }
    public int iTotal { get; set; }
    public int iIdPatente { get; set; }
    public string sPatente { get; set; }
    public int iIdAduana { get; set; }
    public string sAduana { get; set; }
    public int iReferencia { get; set; }
    public string[] arrPlantasCliente { get; set; }
    public int iIdFactura { get; set; }
    public string sClienteOpeRfc { get; set; }
    public int iTotalServiciosReferencia { get; set; }
    public string sTotalSolicitudTransferencia { get; set; }
    public int iTotalServiciosFactura { get; set; }
    public int iIdServicioReferencia { get; set; }
    public string sMotivo { get; set; }
    public string sPedimentoAdi { get; set; }
    public int iCosto { get; set; }
    public DataTable dtbSubReferencias { get; set; }
    public List<string> lstAduanas { get; set; }

    public string sCVEPedimento { get; set; }
    public string sFechaETA { get; set; }
    public string sFechaPago { get; set; }
    public string sImpPagados { get; set; }
    public string sImpuestosSubcidiados { get; set; }
    public string sPesoBruto { get; set; }
    public string sPesoNeto { get; set; }
    public string sVolumen { get; set; }
    public string sDescripcionMercancia { get; set; }
    public string sClaseMercancia { get; set; }
    public string sMarcaMercancia { get; set; }
    public string sObservaciones { get; set; }
    public string sValorAduana { get; set; }
    public string sBulto { get; set; }
    public string sImpAfianzados { get; set; }
    public string sPartidaPresupuestal { get; set; }
    public string sBarco { get; set; }
    public string sNumeroViaje { get; set; }
    public string sEmbarqueHouse { get; set; }
    public string sEmbarqueMaster { get; set; }
    public string sTransportista { get; set; }
    public string sOficina { get; set; }
    public string sNumeroPlantaDestino { get; set; }
    public string sGastosDirectosCliente { get; set; }
    public int iIdTipoReferencia { get; set; }
    public string sTotalFactura { get; set; }
    public string sTotalFacturaUSD { get; set; }
    public int iIdServicio { get; set; }
    public int iType { get; set; }
    public int iIdOficina { get; set; }
    public int iEspecial { get; set; }

    public int idTarifaReferencia { get; set; }
    public string sFolioTransitorio { get; set; }
    public string sNombreTarifa { get; set; }
    public string sCampo { get; set; }
    public int iImpuesto { get; set; }
    public string sTotalImpuesto { get; set; }
    public int iAnticipo { get; set; }
    public int iFactura { get; set; }
    public int iNotasC { get; set; }

    public int iIdAanticipo { get; set; }
    public double fGastoTercero { get; set; }

    //Se declaran atributos generales
    public int iResultado { get; set; }
    public string sMensaje { get; set; }
    public string sContenido { get; set; }
    public int iIdUsuario { get; set; }

    public int iValido { get; set; }
    public string sRuta { get; set; }
    public string sRutaDat { get; set; }
    public string sFechaInicio { get; set; }
    public string sFechaFin { get; set; }

    //variables para Corresponsales
    public string sTotalCuentaGastos { get; set; }
    public string sExtension { get; set; }
    public List<int> lstSubReferencias { get; private set; }
    public string sRutaDG { get; set; }

    //Variables REFfact
    public string sFacturasRelacionadas { get; set; }
    public int iCantFacturasRelacionadas { get; set; }
    public int iTipoSeleccion { get; set; }

    //Variable para las facturas
    public string sFacturas { get; set; }
    public string sIdNuevaSubreferencia { get; set; }

    //Variables REFIMPUESTOS
    public string sImpuestosRelacionados { get; set; }
    public int iCantImpuestosRelacionados { get; set; }
    public string sImpuestos { get; set; }
    public int iIdImpuesto { get; set; }

    //Variables HONORARIOS
    public string sHonorariosRelacionados { get; set; }
    public int iCantHonorariosRelacionados { get; set; }

    //Variables p. reporte
    public string sFechaElaboracion { get; set; }
    public string sCliente { get; set; }
    public string sGastosTerceros { get; set; }
    public string sGastosNoComprobados { get; set; }
    public string sTotalGastos { get; set; }
    public string sAnticipo { get; set; }
    public string sTotal { get; set; }
    public string sFechaImportacion { get; set; }
    public string sFechaEntrada { get; set; }
    public string sMaterial { get; set; }
    public string sCierreOperativo { get; set; }
    public string sIdEstatus { get; set; }
    //AGREGADOS REPORTE DEPOSITOS EN GARANTIA
    public string sFechaAnt { get; set; }
    public string sMonedaAn { get; set; }
    public string sTipoCambioAn { get; set; }
    public string sFechastf { get; set; }
    public string sTMonedastf { get; set; }
    public string sTCambiostf { get; set; }
    public string sMontoTstf { get; set; }
    public string sFechaDemora { get; set; }
    public string sTMonedaDemora { get; set; }
    public string sTCambioDemora { get; set; }
    public string sRfcBeneficiario { get; set; }
    public string sBeneficiario { get; set; }
    public string sMonedaDep { get; set; }
    public string sTcambioDep { get; set; }

    public int iTieneIdSubReferencia { get; set; }

    //Tabla para mostrar desglose de facturas
    public string sDesgloseFacturas { get; set; }
    public string sDemoras { get; internal set; }
    public string sPerdidaCambiaria { get; internal set; }
    public string sRecuperacion { get; internal set; }
    public string sFechaRecuperacion { get; internal set; }
    public string sReembolso { get; internal set; }
    public string sFechaReembolso { get; internal set; }

    public int sNombreUsuario { get; set; }

    public string sComentarios { get; set; }
    //Reporte de pedientes Nuevo
    public string sAdjudicable { get; set; }
    public string sNombreEC { get; set; }
    public string sNombreEF { get; set; }
    public string sPendiente { get; set; }
    public string sCosto { get; set; }
    public string sCostoBase { get; set; }
    public string sCostoIva { get; set; }
    public string sCostoRetencion { get; set; }
    public int iFechaCierreOpe { get; set; }
    public int iFechaDespacho { get; set; }

    //atributos para cargas masivamente en base de datos
    public DataTable dt_ArchivoFactura;

    /// <summary>
    /// Método obtener servicios
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ObtenerRelacionServicios(Referencia objReferencia)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "sNoReferenciaAdmin", "sTipoOperacion", "sAduana", "sPatente", "sPedimento", "sClienteOpe", "sTipoReferencia" };
        //Se crea la consulta
        string sQuery = "SELECT refAdministrativa AS sNoReferenciaAdmin, (SELECT ct.tipoOperacion FROM cTipoOperacion ct WHERE ct.idTipoOperacion=tsubr.idTipoOperacion) AS sTipoOperacion, " +
        "(SELECT ca.aduana FROM cAduana ca WHERE ca.idAduana=tsubr.idAduana) AS sAduana, (SELECT cp.patente FROM cPatente cp WHERE cp.idPatente=tsubr.idPatente) AS sPatente, " +
        "CASE WHEN pedimento = 0 THEN null ELSE pedimento END AS sPedimento, (SELECT tc.nomCliente FROM tCliente tc WHERE tc.idCliente=tsubr.idClienteOperativo) AS sClienteOpe, " +
        "(SELECT ct.nomTipoReferencia FROM cTipoReferencia ct WHERE ct.idTipoReferencia=tsubr.idTipoReferencia) AS sTipoReferencia FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia=" + objReferencia.iIdSubReferencia;
        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<Referencia>(sQuery, arrAtributos, objReferencia);
        //Se asigna el resultado
        objReferencia.iResultado = 1;
    }

    /// <summary>
    /// Método para validar que la servicio referencia no exista
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ValidarServicioReferernciaExiste(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT COUNT(*) FROM tServicioReferencia WHERE idSubReferencia=" + objReferencia.iIdSubReferencia + " and idServicio=" + objReferencia.iIdServicio;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objReferencia.iResultado = int.Parse(sRes[1]);
        //Se retorna mensaje en caso de que el ciente ya este asignado
        objReferencia.sMensaje = "El servicio ya está asignado a la referencia.";
    }

    /// <summary>
    /// Método para guardar el servicio de la referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_GuardarServicioReferencia(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarServicioReferenciaManual", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objReferencia.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@iIdServicio", SqlDbType.Int, objReferencia.iIdServicio.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objReferencia.iResultado = 1;
                    objReferencia.sMensaje = "Servicio guardado con éxito";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para guardar el relación servicio aduana
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_RelacionServicioAduana(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarRelacionServicioAduana", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objReferencia.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@iIdServicio", SqlDbType.Int, objReferencia.iIdServicio.ToString());
                objConexion.agregarParametroSP("@iType", SqlDbType.Int, objReferencia.iType.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objReferencia.iResultado = 1;
                    //Se verifica la accion que se realizó
                    if (objReferencia.iType == 1)
                        objReferencia.sMensaje = "Aduana asginada con éxito.";
                    else
                        objReferencia.sMensaje = "Aduana desasignada con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para guardar el relación servicio cliente
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_RelacionServicioCliente(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarRelacionServicioCliente", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objReferencia.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@iIdServicio", SqlDbType.Int, objReferencia.iIdServicio.ToString());
                objConexion.agregarParametroSP("@iType", SqlDbType.Int, objReferencia.iType.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objReferencia.iResultado = 1;
                    //Se verifica la accion que se realizó
                    if (objReferencia.iType == 1)
                        objReferencia.sMensaje = "Cliente asginado con éxito.";
                    else
                        objReferencia.sMensaje = "Cliente desasignado con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para obtener datos de la referencia
    /// </summary>
    /// <param name="objComitente"></param>
    public void fn_ObtenerDatosReferencia(Referencia objReferencia)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "sNoReferenciaAdmin", "sNoReferenciaOpe", "sPedimento", "sTipoOperacion", "sTipoReferencia", "sAduana", "sFechaAlta", "sEstatus", "sFechacerrada", "sCvePedimento", "sClienteOpe", "sClienteConta", "sPlanta", "sClienteOpeRfc", "sPedimentoAdi", "iCosto", "iEspecial" };
        //Se crea la consulta
        string sQuery = @"SELECT
                              tsubr.refAdministrativa AS sNoReferenciaAdmin,
                              tsubr.refOperativa AS sNoReferenciaOpe,
                              (SELECT ca.aduana FROM cAduana ca WHERE ca.idAduana=tsubr.idAduana) + '-' + (SELECT cp.patente FROM cPatente cp WHERE cp.idPatente=tsubr.idPatente) + ( case when (tsubr.pedimento<>0) then'-' + CONVERT(VARCHAR(10),tsubr.pedimento) END ) AS sPedimento, 
                              (SELECT ct.tipoOperacion FROM cTipoOperacion ct WHERE ct.idTipoOperacion=tsubr.idTipoOperacion) AS sTipoOperacion, 
                              (SELECT ct.nomTipoReferencia FROM cTipoReferencia AS ct WHERE ct.idTipoReferencia=tsubr.idTipoReferencia) AS sTipoReferencia,
                              (select aduana from cAduana where idAduana=tsubr.idAduana) AS sAduana ,
                              CONVERT(VARCHAR(10),tsubr.fechaAlta,103) AS sFechaAlta, 
                              (SELECT ce.nomEstatusReferencia FROM cEstatusReferencia ce WHERE ce.idEstatusReferencia=tsubr.idEstatusReferencia) AS sEstatus,
                              (select max(CONVERT(varchar,fecha,103)) fecha from tLogSubReferencia where idSubReferencia=tsubr.idSubReferencia and idEstatusReferencia in (16) group by idSubReferencia) AS sFechacerrada,
                              (SELECT cc.cve FROM cClavesPedimento cc WHERE cc.idCvePedimento=tsubr.idCvePedimento) AS sCvePedimento, 
                              (SELECT tc.nomCliente FROM tCliente tc WHERE tc.idCliente=tsubr.idClienteOperativo) AS sClienteOpe, 
                              (SELECT tc.nomCliente FROM tCliente tc WHERE tc.idCliente=tsubr.idClienteContable) AS sClienteConta, 
                              (SELECT tp.nomPlanta FROM tPlanta tp WHERE tp.idPlanta=tsubr.idPlanta) AS sPlanta, 
                              (SELECT tc.rfc FROM tCliente tc WHERE tc.idCliente=tsubr.idClienteContable) AS sClienteOpeRfc,
                              isnull(tsubr.pedimento,'') AS sPedimentoAdi ,
                              isnull((SELECT CASE WHEN (tc.rfc in(select rfc from tComitente)) 
                              THEN 1 ELSE tc.Costo END FROM tCliente tc WHERE tc.idCliente = tsubr.idClienteContable),'0') AS iCosto,
                              (select isnull(especial,0) from tCliente tc where tc.idCliente=tsubr.idClienteContable) AS iEspecial 
                              FROM tReferencia tr inner join tSubReferencia tsubr ON tr.idReferencia=tsubr.idReferencia 
                              WHERE tsubr.idSubReferencia="+ objReferencia.iIdSubReferencia;
        //string sQuery = "SELECT tsubr.refAdministrativa AS sNoReferenciaAdmin, tsubr.refOperativa AS sNoReferenciaOpe, (SELECT ca.aduana FROM cAduana ca WHERE ca.idAduana=tsubr.idAduana) + '-' + (SELECT cp.patente FROM cPatente cp WHERE cp.idPatente=tsubr.idPatente) + ( case when (tsubr.pedimento<>0) then'-' + CONVERT(VARCHAR(10),tsubr.pedimento) END ) AS sPedimento, (SELECT ct.tipoOperacion FROM cTipoOperacion ct WHERE ct.idTipoOperacion=tsubr.idTipoOperacion) AS sTipoOperacion, " +
        //"(SELECT ct.nomTipoReferencia FROM cTipoReferencia AS ct WHERE ct.idTipoReferencia=tsubr.idTipoReferencia) AS sTipoReferencia,(select aduana from cAduana where idAduana=tsubr.idAduana) AS sAduana ,CONVERT(VARCHAR(10),tsubr.fechaAlta,103) AS sFechaAlta, (SELECT ce.nomEstatusReferencia FROM cEstatusReferencia ce WHERE ce.idEstatusReferencia=tsubr.idEstatusReferencia) AS sEstatus, (SELECT cc.cve FROM cClavesPedimento cc WHERE cc.idCvePedimento=tsubr.idCvePedimento) AS sCvePedimento, " +
        //"(SELECT tc.nomCliente FROM tCliente tc WHERE tc.idCliente=tsubr.idClienteOperativo) AS sClienteOpe, (SELECT tc.nomCliente FROM tCliente tc WHERE tc.idCliente=tsubr.idClienteContable) AS sClienteConta, (SELECT tp.nomPlanta FROM tPlanta tp WHERE tp.idPlanta=tsubr.idPlanta) AS sPlanta, (SELECT tc.rfc FROM tCliente tc WHERE tc.idCliente=tsubr.idClienteContable) AS sClienteOpeRfc,isnull(tsubr.pedimento,'') AS sPedimentoAdi " +
        //",isnull((SELECT CASE WHEN (tc.rfc in(select rfc from tComitente)) " +
        //"THEN 1 ELSE tc.Costo END FROM tCliente tc WHERE tc.idCliente = tsubr.idClienteContable),'0') AS iCosto," +
        //"(select isnull(especial,0) from tCliente tc where tc.idCliente=tsubr.idClienteContable) AS iEspecial " +
        //"FROM tReferencia tr inner join tSubReferencia tsubr ON tr.idReferencia=tsubr.idReferencia " +
        //" WHERE tsubr.idSubReferencia=" + objReferencia.iIdSubReferencia;
        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<Referencia>(sQuery, arrAtributos, objReferencia);
        //Se asigna el resultado
        objReferencia.iResultado = 1;
    }

    /// <summary>
    /// Método para guardar el referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_GuardarReferencia(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarReferenciaEditada", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objReferencia.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@dFechaAlta", SqlDbType.DateTime, objReferencia.sFechaAlta);
                objConexion.agregarParametroSP("@iIdEstatus", SqlDbType.Int, objReferencia.iIdEstatus.ToString());
                objConexion.agregarParametroSP("@iIdTipoOperacion", SqlDbType.Int, objReferencia.iIdTipoOperacion.ToString());
                objConexion.agregarParametroSP("@iIdCvePedimento", SqlDbType.Int, objReferencia.iIdCvePedimento.ToString());
                objConexion.agregarParametroSP("@iIdPlanta", SqlDbType.Int, objReferencia.iIdPlanta.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objReferencia.iResultado = 1;
                    objReferencia.sMensaje = "Referencia guardada con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }
    /// <summary>
    /// Usa un excel para descargar los comprobantes asociados, buscando por referencia operativa
    /// </summary>
    /// <param name="sArchivo"></param>
    /// <param name="objReferencia"></param>
    public void descargaMasivaComprobanteTerceros(string sArchivo, Referencia objReferencia)
    {
        #region declaración de objetos y variables
        //Se crean las tablas a ocupa
        DataTable objDatosFactura = new DataTable();
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Instanciamos objetos
        Conexion oConexion = new Conexion();
        Utilerias objUtilerias = new Utilerias();
        string sQuery = "";
        //Se genera la ruta del archivo
        string sRutaArchivo = HttpContext.Current.Server.MapPath("../../Documentos/Tools/" + sArchivo + "/" + sArchivo + ".xlsx");
        string sRutaCarpeta = HttpContext.Current.Server.MapPath("../../Documentos/Tools/" + sArchivo);
        string sFecha = DateTime.Now.ToString("ddMMyyyyhhmmss");
        int iNumeroOPVacias = 0;
        int iNumeroOPNoEncontradas = 0;
        #endregion

        //Comprueba que el archivo exista para evitar errores
        if (File.Exists(sRutaArchivo))
        {
            //Lee el excel
            Tools objTools = new Tools();
            try { 
                DataTable dtbTablaReferencias = objTools.fn_ConvertirExcelATable(sRutaArchivo, 1)[0];
                dtbTablaReferencias.Columns[0].ColumnName = "valor";
                DataView dtv = dtbTablaReferencias.AsDataView();
                dtbTablaReferencias = dtv.ToTable(true, new string[] { "valor" } );

                ExcelPackage objHojaLeer = new ExcelPackage(new FileInfo(sRutaArchivo));
                ExcelWorksheet objWorkSheet = objHojaLeer.Workbook.Worksheets.FirstOrDefault();
                DataTable dtbFinal = new DataTable();
               
                //Si había por lo menos una referencia operatiava, entra para descargar los archivos 
                if (dtbTablaReferencias.Rows.Count > 0)
                {
                    //Generar carpeta donde se guardará todo
                    string sPath = HttpContext.Current.Server.MapPath("../../Documentos/Factura/FacturaZIP/Documentos" + sFecha);
                    if (!Directory.Exists(sPath))
                    {
                        Directory.CreateDirectory(sPath);
                    }
                    try
                    {
                        //Se verifica existencia del SP
                        string sRes = objConexion.generarSP("pa_ConsultaArchivosFacturaReferenciaOperativa", 0, true);
                        if (sRes == "1")
                        {
                            try
                            {
                                //Se pasan los parametros del SP
                                //objConexion.agregarParametroSPTabla("@tFactura", objFacturaXML.dt_FacturaXml);
                                objConexion.agregarParametroSPTabla("@tRefOperativa", dtbTablaReferencias);
                                //Se ejecuta el SP
                                DataTable sResOut = objConexion.ejecutarProcRegistroMultiplesData();

                                //Descarga todas las facturas relacionadas
                                foreach (DataRow row in sResOut.Rows)
                                {   //Extraemos individualmente los valores para que el código sea legible
                                    var nomXML = row[0].ToString();
                                    var nomPDF = row[1].ToString();
                                    var rutaXML_S3 = row[2].ToString();
                                    var rutaPDF_S3 = row[3].ToString();
                                    var refOperativa = row[4].ToString();
                                        
                                    //Genera la carpeta correspondiente a la referencia
                                    string sPathRef = HttpContext.Current.Server.MapPath("../../Documentos/Factura/FacturaZIP/Documentos" + sFecha + "/" + refOperativa.Replace('/', '-'));
                                    if (!Directory.Exists(sPathRef))
                                    {
                                        Directory.CreateDirectory(sPathRef);
                                    }

                                    //Descarga si existen, descarga los archivos en la carpeta
                                    ServicioS3 servicioS3 = new ServicioS3();
                                    servicioS3.sRutaCarpetaDescarga = sPathRef;

                                    if (!string.IsNullOrEmpty(rutaXML_S3))
                                    {
                                        //servicioS3.fn_BuscarRutasMostrar(servicioS3, /*idFacturaTimbrador*/ );
                                        //servicioS3.sRutaCarpetaDescargaVirtual = "";
                                        servicioS3.sRutaFileS3 = rutaXML_S3;
                                        servicioS3.sNombreArchivo = nomXML;
                                        servicioS3.fn_ServiciosS3(servicioS3, "Descargar");
                                        bool ResPdf = servicioS3.bResultado;
                                        if (!ResPdf)
                                        {
                                            iNumeroOPNoEncontradas++;
                                        }
                                    }

                                    if (!string.IsNullOrEmpty(rutaPDF_S3))
                                    {
                                        servicioS3.sRutaFileS3 = rutaPDF_S3;
                                        servicioS3.sNombreArchivo = nomPDF;
                                        servicioS3.fn_ServiciosS3(servicioS3, "Descargar"); ;
                                        bool ResXml = servicioS3.bResultado;
                                        if (!ResXml)
                                        {
                                            iNumeroOPNoEncontradas++;
                                        }
                                    }

                                }
                            }
                            catch (Exception ex)
                            {
                                //Se guarda el mensaje de error
                                objReferencia.iResultado = 0;
                                objReferencia.sMensaje = "Error al consultar: " + ex.Message.ToString();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        objReferencia.iResultado = 0;
                        objReferencia.sMensaje = ex.Message.ToString();
                    }
                    //Generar zip y asignarlo
                    ArchivoZip objArchivoZIP = new ArchivoZip();
                    objArchivoZIP.fn_ComprimirCarpetaZIP(sPath, "Documentos" + sFecha, "Factura/FacturaZIP");

                    objReferencia.sRuta = "../../Documentos/Factura/FacturaZIP/Documentos" + sFecha + ".zip";
                    objReferencia.iResultado = 1;

                    //Borrar carpeta general
                    string[] ficherosCarpeta = Directory.GetDirectories(sPath);
                    /*foreach (string ficheroActual in ficherosCarpeta)
                        Directory.Delete(ficheroActual, true);*/
                    Directory.Delete(sPath, true);
                    objReferencia.sMensaje = "Se está descargando su archivo con éxito.";
                }
                else
                {
                    objReferencia.sMensaje = "El archivo no contenía ninguna referencia.";
                }
            }
            catch (Exception ex)
            {
                objReferencia.sMensaje = "El archivo está vacío.";
            }
            //Eliminar el excel en su carpeta
            if (Directory.Exists(sRutaCarpeta))
                Directory.Delete(sRutaCarpeta, true);
        }

    }

    /// <summary>
    /// Método para guardar el referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_AgregarFacturaReferencia(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_AgregarFacturaReferencia", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objReferencia.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@arrIdFactura", SqlDbType.VarChar, objReferencia.arrIdFactura + ",");
                objConexion.agregarParametroSP("@iTotal", SqlDbType.Int, objReferencia.iTotal.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objReferencia.iResultado = 1;
                    objReferencia.sMensaje = "Facturas agregadas con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para validar número de referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ValidarNumeroReferencia(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        //string sQuery = "SELECT COUNT(*) FROM tSubReferencia tsr WHERE tsr.refAdministrativa='" + objReferencia.sNoReferenciaAdmin + "' and tsr.refOperativa='" + objReferencia.sNoReferenciaOpe + "'";
        string sQuery = "SELECT COUNT(*) FROM tSubReferencia tsr WHERE tsr.refAdministrativa='" + objReferencia.sNoReferenciaAdmin + "'";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        // revisa si la referencia administrativa ya existe
        if (int.Parse(sRes[1]) > 0)
        {
            // ya existe
            sQuery = "SELECT COUNT(*) FROM tSubReferencia tsr WHERE tsr.refOperativa='" + objReferencia.sNoReferenciaOpe + "'";
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // revisa si la referencia operativa ya existe
            if (int.Parse(sRes[1]) > 0)
            {
                // ya existe
                sQuery = "SELECT COUNT(*) FROM tSubReferencia tsr WHERE tsr.refAdministrativa='" + objReferencia.sNoReferenciaAdmin + "' and tsr.refOperativa='" + objReferencia.sNoReferenciaOpe + "'";
                sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                // revisa si ya existe relación entre referencia administrativa y operativa
                if (int.Parse(sRes[1]) > 0)
                {
                    // regresa 1 por que es correcto y va a actualizar la referencia
                    iResultado = 1;

                    objReferencia.sMensaje = "Referencia Correcta";
                }
                else
                {
                    // regresa resultado negativo
                    iResultado = 0;
                    // regresa error por que estan las referencias pero no estan juntas
                    objReferencia.sMensaje = "Tanto la referencia administrativa como Operativa existen en el sistema," +
                        "sin embargo, tienen diferente combinación, favor de validar con el administrador";
                }
            }
            else
            {
                // regresa resultado negativo
                iResultado = 0;
                //la referencia operativa no existe, por eso sacamos con la que ya esta la administrativa
                sQuery = "SELECT top 1 refOperativa FROM tSubReferencia tsr WHERE tsr.refAdministrativa='" + objReferencia.sNoReferenciaAdmin + "'";
                sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                // regresa error por que estan la administrativa pero con otra operativa
                objReferencia.sMensaje = " la referencia administrativa existe ya en el sistema con la Operativa: " + sRes[1] +
                    " no se puede tener la misma referencia administrativa con diferente operativa";
            }
        }
        else
        {
            // valida si la referencia operativa ya existe
            sQuery = "SELECT COUNT(*) FROM tSubReferencia tsr WHERE tsr.refOperativa='" + objReferencia.sNoReferenciaOpe + "'";
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // revisa si la referencia operativa ya existe
            if (int.Parse(sRes[1]) > 0)
            {
                //la referencia administrativa no existe, pero si la operativa
                sQuery = "SELECT top 1 refAdministrativa FROM tSubReferencia tsr WHERE tsr.refOperativa='" + objReferencia.sNoReferenciaOpe + "'";
                sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                // regresa error por que estan la operativa pero con otra administrativa
                objReferencia.sMensaje = " la referencia Operativa existe ya en el sistema con la Administrativa: " + sRes[1] +
                    " no se puede tener la misma referencia Operativa con diferente Administrativa";
            }
            else
            {
                // no la operativa y ni la administrativa estan, por lo cual es una nueva referencia
                // regresa 1 por que es correcto y va a actualizar la referencia
                iResultado = 1;
                objReferencia.sMensaje = "Referencia Correcta";
            }
        }
    }

    public void fn_CerrarReferencias(Referencia objReferencia)
    {
        try
        {
            ExcelData objExcelData = new ExcelData(objReferencia.sRuta);
            DataTable dtExcel = objExcelData.getData(true).CopyToDataTable();
            dtExcel = (from row in dtExcel.AsEnumerable()
                       where row.Field<object>(0) != null && !String.IsNullOrEmpty(row.Field<object>(0).ToString().Trim())
                       select row).CopyToDataTable();
            string sRefOperativa, sTipoFolio, sFolioTransitorio, sFallidas = "";
            objReferencia.lstSubReferencias = new List<int>();
            objReferencia.sEstatus = "Cancelada";

            foreach (DataRow dr in dtExcel.Rows)
            {
                objReferencia.sNoReferenciaOpe = dr.ItemArray[0].ToString();
                if (objReferencia.fn_ValidarCancelacion(objReferencia))
                {
                    objReferencia.fn_CambiarEstatusReferencia(objReferencia);
                }
                else
                {
                    sFallidas = sFallidas + objReferencia.sNoReferenciaOpe + " " + objReferencia.sMensaje + "| ";
                }
                //sRefOperativa = dr.ItemArray[0].ToString();
                //if (fn_RevisarEstatusReferencia(sRefOperativa, objReferencia))
                //{
                //    objReferencia.lstSubReferencias.Add(objReferencia.iIdSubReferencia);
                //    objReferencia.fn_CerrarReferencia(sRefOperativa, objFolioTransitorio.iIdUsuario.ToString());
                //    objReferencia.lstSubReferencias.Clear();
                //}
                //else
                //{
                //    sFallidas = sFallidas + sRefOperativa + ": Se encuentra en un estatus diferente a Abierta. | ";
                //}
            }
            objReferencia.iResultado = 1;
            objReferencia.sObservaciones = sFallidas.TrimEnd('|');
            objReferencia.sMensaje = "Se han procesado todas las referencias.";
        }
        catch (Exception ex)
        {
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = "Ha ocurrido un error al procesar las referencias: " + ex.Message;
        }
    }

    private bool fn_ValidarCancelacion(Referencia objReferencia)
    {
        try
        {
            Conexion objConexion = new Conexion();
            string sQuery = @"SELECT COUNT(refOperativa) FROM tSubReferencia WHERE refOperativa='" + objReferencia.sNoReferenciaOpe + "'";
            string[] sRes;
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (int.Parse(sRes[1]) > 0)
            {
                sQuery = @"SELECT COUNT(refOperativa) FROM tSubReferencia WHERE idEstatusReferencia IN (2,15) AND refOperativa='" + objReferencia.sNoReferenciaOpe + "'";
                sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                if (int.Parse(sRes[1]) > 0)
                {
                    sQuery = @"SELECT COUNT(tsr.refOperativa) FROM tSubReferencia tsr
                                INNER JOIN tSolicitudTransferencia tst
	                                ON tst.idSubreferencia=tsr.idSubReferencia
                                WHERE refOperativa='" + objReferencia.sNoReferenciaOpe + "' AND tst.idEstatusSolicitudTrans!=5";
                    sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                    if (int.Parse(sRes[1]) < 1)
                    {
                        sQuery = @"SELECT COUNT(tsr.refOperativa) FROM tSubReferencia tsr
                                    INNER JOIN tFactura tf 
	                                    ON tf.idSubReferencia=tsr.idSubReferencia
                                    WHERE refOperativa='" + objReferencia.sNoReferenciaOpe + "'";
                        sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                        if (int.Parse(sRes[1]) < 1)
                        {
                            sQuery = @"SELECT COUNT(tsr.refOperativa) FROM tSubReferencia tsr
                                        INNER JOIN tImpuesto ti
	                                        ON ti.idSubreferenciaN=tsr.idSubReferencia
                                        WHERE refOperativa='" + objReferencia.sNoReferenciaOpe + "'";
                            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                            if (int.Parse(sRes[1]) < 1)
                            {
                                return true;
                            }
                            else
                            {
                                objReferencia.iResultado = 0;
                                objReferencia.sMensaje = "La referencia cuenta con gastos.";
                                return false;
                            }
                        }
                        else
                        {
                            objReferencia.iResultado = 0;
                            objReferencia.sMensaje = "La referencia cuenta con gastos.";
                            return false;
                        }
                    }
                    else
                    {
                        objReferencia.iResultado = 0;
                        objReferencia.sMensaje = "La referencia cuenta con gastos.";
                        return false;
                    }
                }
                else
                {
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = "La referencia se encuentra en un estatus diferente a abierta.";
                    return false;
                }
            }
            else
            {
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = "La referencia no existe en NADSI.";
                return false;
            }
        }
        catch (Exception ex)
        {
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = "Ocurrió un error al consultar la referencia";
            return false;
        }
    }

    /// <summary>
    /// Método para guardar el referencia matriz
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_GuardarReferenciaMatriz(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarReferenciaMatriz", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objReferencia.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@iIdPatente", SqlDbType.VarChar, objReferencia.iIdPatente.ToString());
                objConexion.agregarParametroSP("@iIdAduana", SqlDbType.Int, objReferencia.iIdAduana.ToString());
                objConexion.agregarParametroSP("@iIdTipoOperacion", SqlDbType.Int, objReferencia.iIdTipoOperacion.ToString());
                objConexion.agregarParametroSP("@sRefAdministrativa", SqlDbType.VarChar, objReferencia.sNoReferenciaAdmin);
                objConexion.agregarParametroSP("@sRefOperativa", SqlDbType.VarChar, objReferencia.sNoReferenciaOpe);
                objConexion.agregarParametroSP("@iIdTipoReferencia", SqlDbType.Int, objReferencia.iIdTipoReferencia.ToString());
                objConexion.agregarParametroSP("@sPedimento", SqlDbType.VarChar, objReferencia.sPedimento);
                objConexion.agregarParametroSP("@iIdCvePedimento", SqlDbType.Int, objReferencia.iIdCvePedimento.ToString());
                objConexion.agregarParametroSP("@iIdClienteOperativo", SqlDbType.Int, objReferencia.iIdClienteOperativo.ToString());
                objConexion.agregarParametroSP("@iIdClienteContable", SqlDbType.Int, objReferencia.iIdClienteContable.ToString());
                objConexion.agregarParametroSP("@iIdPlanta", SqlDbType.Int, objReferencia.iIdPlanta.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    if (sResOut[1] == "0")
                    {
                        objReferencia.iResultado = 0;
                        objReferencia.sMensaje = "La referencia administrativa ya existe, intenta con otro consecutivo";
                    }
                    else
                    {
                        //Se retorna el mensaje de éxito
                        objReferencia.iResultado = 1;
                        objReferencia.sMensaje = "Referencia guardada con éxito.";
                        objReferencia.iIdSubReferencia = int.Parse(sResOut[1]);
                    }
                    // Se verifica existencia del pedimento en SAII
                    // se instancia clase pedimento
                    Pedimento objPedimento = new Pedimento();
                    // Se pasa el objeto de detalle PCC para obtener la referencia
                    objPedimento.fn_ValidarInfoPedimento(this.sNoReferenciaAdmin, this.sNoReferenciaOpe);
                }
                else
                {
                    //Se retorna el mensaje de error
                    objReferencia.iResultado = 0;
                    if (sResOut[1] == "0")
                        objReferencia.sMensaje = "La referencia ya existe.";
                    else
                        objReferencia.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Metdod obtener clientes contables
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ObtenerClientesContables(Referencia objReferencia)
    {
        string sQuery = "SELECT DISTINCT rc.idClienteSec, c.nomCliente FROM tRelacionCliente rc INNER JOIN tCliente c ON rc.idClienteSec=c.idCliente WHERE rc.idClientePri = " + objReferencia.iIdClienteOperativo;

        //Se crea la variable para almacenar datos
        DataSet dsDatosClientesContables;
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta la consulta para obtener los datos
        dsDatosClientesContables = objConexion.ejecutarConsultaRegistroMultiplesDataSet(sQuery, "clienteContable");
        //Se verifica que se tengan datos
        if (dsDatosClientesContables.Tables["clienteContable"].Rows.Count > 0)
        {
            //Se crea option vacío
            objReferencia.sContenido = "<option value=''></option>";
            //Se recorren los registros
            foreach (DataRow registro in dsDatosClientesContables.Tables["clienteContable"].Rows)
            {
                objReferencia.sContenido += "<option value='" + registro[0] + "'>" + registro[1] + "</option>";
            }
        }
        else
        {
            if (objReferencia.iIdTipoReferencia == 35)
            {
                sQuery = "select DISTINCT idCliente,nomCliente from tCliente where idCliente=" + objReferencia.iIdClienteOperativo;
                dsDatosClientesContables = objConexion.ejecutarConsultaRegistroMultiplesDataSet(sQuery, "clienteContable");
                //Se verifica que se tengan datos
                if (dsDatosClientesContables.Tables["clienteContable"].Rows.Count > 0)
                {
                    //Se crea option vacío
                    objReferencia.sContenido = "<option value=''></option>";
                    //Se recorren los registros
                    foreach (DataRow registro in dsDatosClientesContables.Tables["clienteContable"].Rows)
                    {
                        objReferencia.sContenido += "<option value='" + registro[0] + "'>" + registro[1] + "</option>";
                    }
                }
            }
        }
    }

    /// <summary>
    /// metodo obtener plantas del cliente operativo
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ObtenerPlantasClienteOperativo(Referencia objReferencia)
    {
        string sQuery = "SELECT DISTINCT tc.idPlanta, p.nomPlanta FROM tClientePlanta tc INNER JOIN tPlanta p ON tc.idPlanta=p.idPlanta WHERE tc.idCliente= " + objReferencia.iIdClienteOperativo;
        DataSet dsDatosPlantas;
        Conexion objConexion = new Conexion();
        dsDatosPlantas = objConexion.ejecutarConsultaRegistroMultiplesDataSet(sQuery, "plantasCliente");
        if (dsDatosPlantas.Tables["plantasCliente"].Rows.Count > 0)
        {
            //Se crea option vacío
            objReferencia.sContenido = "<option value=''></option>";
            foreach (DataRow registro in dsDatosPlantas.Tables["plantasCliente"].Rows)
            {
                objReferencia.sContenido += "<option value='" + registro[0] + "'>" + registro[1] + "</option>";
            }
        }
    }

    /// <summary>
    /// metodo obtener clientes operativos de la aduana
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ObtenerClientesOperativo(Referencia objReferencia)
    {
        string sQuery = "select tc.idcliente, tc.nomcliente from tClienteAduana tca inner join tCliente tc on tc.idcliente = tca.idcliente  where tca.idaduana =" + objReferencia.iIdAduana;
        DataSet dsDatosClientesOperativo;
        Conexion objConexion = new Conexion();
        dsDatosClientesOperativo = objConexion.ejecutarConsultaRegistroMultiplesDataSet(sQuery, "clientesOperativo");
        if (dsDatosClientesOperativo.Tables["clientesOperativo"].Rows.Count > 0)
        {
            //Se crea option vacío
            objReferencia.sContenido = "<option value=''></option>";
            foreach (DataRow registro in dsDatosClientesOperativo.Tables["clientesOperativo"].Rows)
            {
                objReferencia.sContenido += "<option value='" + registro[0] + "'>" + registro[1] + "</option>";
            }
        }
    }



    /// <summary>
    /// Método para guardar el subreferencia matriz
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_GuardarSubReferencia(Referencia objReferencia)
    {
        //SE AGAREGARIA UN PARAMETRO sIdUsuario
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarSubReferencia", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objReferencia.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@sRefAdministrativa", SqlDbType.VarChar, objReferencia.sNoReferenciaAdmin);
                objConexion.agregarParametroSP("@sRefOperativa", SqlDbType.VarChar, objReferencia.sNoReferenciaOpe);
                objConexion.agregarParametroSP("@sPedimento", SqlDbType.VarChar, objReferencia.sPedimento);
                objConexion.agregarParametroSP("@iIdCvePedimento", SqlDbType.Int, objReferencia.iIdCvePedimento.ToString());
                objConexion.agregarParametroSP("@iIdClienteOperativo", SqlDbType.Int, objReferencia.iIdClienteOperativo.ToString());
                objConexion.agregarParametroSP("@iIdClienteContable", SqlDbType.Int, objReferencia.iIdClienteContable.ToString());
                objConexion.agregarParametroSP("@iIdPlanta", SqlDbType.Int, objReferencia.iIdPlanta.ToString());

                objConexion.agregarParametroSP("@iIdPatente", SqlDbType.Int, objReferencia.iIdPatente.ToString());
                objConexion.agregarParametroSP("@iIdAduana", SqlDbType.Int, objReferencia.iIdAduana.ToString());
                objConexion.agregarParametroSP("@iIdTipoOperacion", SqlDbType.Int, objReferencia.iIdTipoOperacion.ToString());

                //Se agregaria la siguiente línea
                //objConexion.agregarParametroSP("@idUsuario", SqlDbType.Int, sIdUsuario.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");

                if (sResOut[0] == "1")
                {

                    if (sResOut[1] == "0")
                    {
                        objReferencia.iResultado = 0;
                        objReferencia.sMensaje = "La subreferencia ya existe, y no es de tipo manual o Terrestre para actualizar";
                        objReferencia.iIdSubReferencia = int.Parse(sResOut[1]);
                    }
                    else
                    {
                        //Se retorna el mensaje de éxito
                        objReferencia.iResultado = 1;
                        objReferencia.sMensaje = "Subreferencia guardada con éxito.";
                        objReferencia.iIdSubReferencia = int.Parse(sResOut[1]);
                    }

                    // Se verifica existencia del pedimento en SAII
                    // se instancia clase pedimento
                    Pedimento objPedimento = new Pedimento();
                    // Se pasa el objeto de detalle PCC para obtener la referencia
                    objPedimento.fn_ValidarInfoPedimento(this.sNoReferenciaAdmin, this.sNoReferenciaOpe);

                }
                else
                {
                    //Se retorna el mensaje de error
                    objReferencia.iResultado = 0;
                    if (sResOut[1] == "-1")
                        objReferencia.sMensaje = "La subreferencia ya existe y no es de tipo manual";
                    else
                        objReferencia.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para obtener datos de la referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ObtenerDatosReferenciaAlta(Referencia objReferencia)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "iReferencia", "iIdPatente", "iIdAduana", "iIdTipoOperacion", "sNoReferenciaAdmin", "sNoReferenciaOpe", "iIdTipoReferencia", "sPedimento", "iIdCvePedimento", "iIdClienteOperativo", "iIdClienteContable", "iIdPlanta" };
        //Se crea la consulta
        //string sQuery = "SELECT CASE WHEN (SELECT COUNT(*) FROM tReferencia tr WHERE tr.refAdministrativa=tsubr.refAdministrativa) > 0 THEN 1 ELSE 0 END AS iReferencia, (SELECT tr.idPatente FROM tReferencia tr WHERE tr.idReferencia=tsubr.idReferencia) AS iIdPatente, (SELECT tr.idAduana FROM tReferencia tr WHERE tr.idReferencia=tsubr.idReferencia) AS iIdAduana, (SELECT tr.idTipoOperacion FROM tReferencia tr WHERE tr.idReferencia=tsubr.idReferencia) AS iIdTipoOperacion, " +
        //"tsubr.refAdministrativa AS sNoReferenciaAdmin,tsubr.refOperativa AS sNoReferenciaOpe,  tsubr.idTipoReferencia AS iIdTipoReferencia, CASE WHEN tsubr.pedimento = 0 THEN '' ELSE CONVERT(VARCHAR(7),tsubr.pedimento) END AS sPedimento,tsubr.idCvePedimento AS iIdCvePedimento,tsubr.idClienteOperativo AS iIdClienteOperativo,tsubr.idClienteContable AS iIdClienteContable,tsubr.idPlanta AS iIdPlanta FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia=" + objReferencia.iIdSubReferencia;

        string sQuery = "SELECT CASE WHEN (SELECT COUNT(*) FROM tReferencia tr WHERE tr.refAdministrativa=tsubr.refAdministrativa) > 0 THEN 1 ELSE 0 END AS iReferencia, idPatente AS iIdPatente, idAduana AS iIdAduana, idTipoOperacion AS iIdTipoOperacion, " +
       "tsubr.refAdministrativa AS sNoReferenciaAdmin,tsubr.refOperativa AS sNoReferenciaOpe,  tsubr.idTipoReferencia AS iIdTipoReferencia, CASE WHEN tsubr.pedimento = 0 THEN '' ELSE CONVERT(VARCHAR(7),tsubr.pedimento) END AS sPedimento,tsubr.idCvePedimento AS iIdCvePedimento,tsubr.idClienteOperativo AS iIdClienteOperativo,tsubr.idClienteContable AS iIdClienteContable,tsubr.idPlanta AS iIdPlanta FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia=" + objReferencia.iIdSubReferencia;

        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<Referencia>(sQuery, arrAtributos, objReferencia);
        //Se asigna el resultado
        objReferencia.iResultado = 1;
    }

    public void fn_ObtenerDatosSubReferenciaAlta(Referencia objReferencia)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "iReferencia", "iIdPatente", "iIdAduana", "iIdTipoOperacion", "sNoReferenciaAdmin", "sNoReferenciaOpe", "sPedimento", "iIdCvePedimento", "iIdClienteOperativo", "iIdClienteContable", "iIdPlanta" };
        //Se crea la consulta
        string sQuery = "SELECT CASE WHEN (SELECT COUNT(*) FROM tReferencia tr WHERE tr.refAdministrativa=tsubr.refAdministrativa) > 0 THEN 1 ELSE 0 END AS iReferencia, (SELECT tr.idPatente FROM tReferencia tr WHERE tr.idReferencia=tsubr.idReferencia)  AS iIdPatente,(SELECT tr.idAduana FROM tReferencia tr WHERE tr.idReferencia=tsubr.idReferencia)  AS iIdAduana,  (SELECT tr.idTipoOperacion FROM tReferencia tr WHERE tr.idReferencia=tsubr.idReferencia)  AS iIdTipoOperacion," +
                        "  tsubr.refAdministrativa  AS sNoReferenciaAdmin, tsubr.refOperativa AS sNoReferenciaOpe, CASE WHEN (SELECT COUNT(*) FROM tReferencia tr WHERE tr.refAdministrativa=tsubr.refAdministrativa) > 1  THEN '' " +
                        "else CASE WHEN tsubr.pedimento = 0 THEN '' ELSE CONVERT(VARCHAR(7),tsubr.pedimento) END end AS sPedimento, CASE WHEN (SELECT COUNT(*) FROM tReferencia tr WHERE tr.refAdministrativa=tsubr.refAdministrativa) > 0  THEN ''  else  tsubr.idCvePedimento end AS iIdCvePedimento, tsubr.idClienteOperativo as  iIdClienteOperativo, CASE WHEN (SELECT COUNT(*) FROM tReferencia tr WHERE tr.refAdministrativa=tsubr.refAdministrativa) > 0  THEN '' else tsubr.idClienteContable end AS iIdClienteContable, CASE WHEN (SELECT COUNT(*) FROM tReferencia tr WHERE tr.refAdministrativa=tsubr.refAdministrativa) > 0 " +
                        "THEN '' else tsubr.idPlanta end AS iIdPlanta  FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia=" + objReferencia.iIdSubReferencia;
        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<Referencia>(sQuery, arrAtributos, objReferencia);
        //Se asigna el resultado
        objReferencia.iResultado = 1;
    }


    /// <summary>
    /// Método para buscar una referencia matriz y obtener informacion 
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_BuscarReferenciaMatriz(Referencia objReferencia)
    {

        // iReferencia va dentro de la consulta
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "iReferencia", "iIdPatente", "iIdAduana", "iIdTipoOperacion" };
        //Se crea la consulta
        string sQuery = "SELECT COUNT(*) as iReferencia, tr.idPatente,tr.idAduana,tr.idTipoOperacion FROM tReferencia tr WHERE tr.refAdministrativa='" + objReferencia.sNoReferenciaAdmin +
                 "' group by idAduana, idPatente, idTipoOperacion";
        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<Referencia>(sQuery, arrAtributos, objReferencia);
        //Se asigna el resultado
        objReferencia.iResultado = 1;
    }

    /// <summary>
    /// Método para obtener plantas del cliente
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ObtenerPlantasCliente(Referencia objReferencia)
    {
        //Se crea query
        string sQuery = "SELECT DISTINCT tc.idPlanta FROM tClientePlanta tc WHERE tc.idCliente != " + objReferencia.iIdClienteOperativo;
        //Se crea variable tipo lista
        List<string> lsLlenadoDeCampos;
        //Se abre la conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta la consulta
        lsLlenadoDeCampos = obj_conexion.ejecutarConsultaRegistroMultiples(sQuery);
        //Se verifica que la consulta arroje datos
        if (lsLlenadoDeCampos[0].Equals("1"))
        {
            if (lsLlenadoDeCampos.Count > 1)
            {
                //Se obtienen las plantas
                arrPlantasCliente = lsLlenadoDeCampos.ToArray();
            }
        }
    }

    /// <summary>
    /// Método para eliminar factura de la referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_EliminarFacturaReferencia(Referencia objReferencia)
    {
        //Se valida si la factura de puede eliminar
        if (!fn_ValidarFacturaNotaCredito(objReferencia.iIdFactura))
        {
            //Se retorna el mensaje de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = "La  factura no se puede desasignar debido a que esta relacionada a una Nota de Crédito";
            return;
        }

        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_EliminarFacturaReferencia", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objReferencia.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@iIdFactura", SqlDbType.Int, objReferencia.iIdFactura.ToString());
                objConexion.agregarParametroSP("@iIdUsuario", SqlDbType.Int,objReferencia.iIdUsuario.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objReferencia.iResultado = 1;
                    objReferencia.sMensaje = "Factura Desasignada con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
        /**
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "IF (SELECT idEstatusFactura FROM tFactura WHERE idFactura=" + objReferencia.iIdFactura + ") != 3 UPDATE tFactura SET idSubReferencia = null, idEstatusFactura=1 WHERE idFactura=" + objReferencia.iIdFactura + " ELSE UPDATE tFactura SET idSubReferencia = null WHERE idFactura=" + objReferencia.iIdFactura + "";
        string sRes = objConexion.ejecutarComando(sQuery);
        //Se verifica el resultado
        if (sRes == "1")
        {
            sQuery = "UPDATE tSubReferencia SET idEstatusReferencia=2 WHERE idSubReferencia=" + objReferencia.iIdSubReferencia;
            sRes = objConexion.ejecutarComando(sQuery);
            //
            if (sRes == "1")
            {
                //Se retorna el sResultado 
                objReferencia.iResultado = 1;
                //Se retorna mensaje de éxito
                objReferencia.sMensaje = "Factura eliminada con éxito.";
            }
        }
        else
        {
            //Se retorna el sResultado 
            objReferencia.iResultado = 0;
            //Se retorna mensaje de error
            objReferencia.sMensaje = sRes;
        }
         
         **/
    }

    /// <summary>
    /// Método para validar servicios de la referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ValidarServiciosReferencia(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para obtener total servicios refrencia
        string sQuery = "SELECT COUNT(DISTINCT tsr.idServicio) FROM tServicioReferencia tsr WHERE tsr.idSubReferencia=" + objReferencia.iIdSubReferencia;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objReferencia.iTotalServiciosReferencia = int.Parse(sRes[1]);
        //sQuery para obtener total servicios facturas
        sQuery = "SELECT COUNT(DISTINCT tpsc.idServicio) FROM tServicioFactura tsf inner join tProvServicioConcepto tpsc ON tsf.idProvServicioConcepto=tpsc.idProvServicioConcepto WHERE (SELECT COUNT(*) FROM tFactura tf WHERE tf.idFactura=tsf.idFactura and tf.idSubReferencia=" + objReferencia.iIdSubReferencia + ") <> 0";
        sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objReferencia.iTotalServiciosFactura = int.Parse(sRes[1]);
        //Se validan los servicios de la referencia y de la factura
        if (objReferencia.iTotalServiciosReferencia == objReferencia.iTotalServiciosFactura)
        {
            objReferencia.iResultado = 1;
        }
        else if (objReferencia.iTotalServiciosReferencia > objReferencia.iTotalServiciosFactura)
        {
            objReferencia.iResultado = 2;
            objReferencia.sMensaje = "Faltan facturas de algunos servicios de la referencia. ¿Desea continuar?";
        }
        else
        {
            objReferencia.iResultado = 3;
            objReferencia.sMensaje = "Se registraron servicios de más. ¿Desea continuar?";
        }
    }

    /// <summary>
    /// Método para enviar a tarificar referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_EnviarTarificar(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_EnviarTarificarReferencia", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objReferencia.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@idUsuario", SqlDbType.Int, objReferencia.iIdUsuario.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objReferencia.iResultado = 1;
                    objReferencia.sMensaje = "Referencia enviada correctamente a tarificar.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para enviar a tarificar referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_EnviarFacturar(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_EnviarFacturarReferencia", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objReferencia.iIdSubReferencia.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objReferencia.iResultado = 1;
                    objReferencia.sMensaje = "Referencia enviada correctamente a Facturar.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para enviar a pendiente por validar
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_EnviarPendienteValidar(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_EnviarPendienteValidarTarifa", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objReferencia.iIdSubReferencia.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objReferencia.iResultado = 1;
                    objReferencia.sMensaje = "Referencia enviada correctamente a pendiente por validar.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para obtener total de facturas
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ObtenerTotalFacturas(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT distinct  case when ( " +
           " (SELECT count(*) from tSubReferencia tsbr  WHERE tsbr.idEstatusReferencia not in (7, 3, 4, 9, 12, 13) and tsbr.idSubReferencia =  " + objReferencia.iIdSubReferencia + " ) = 0) " +
            "			then 0 " +

             "           else " +
                "			case when(idRol = 5) " +

                 "               then " +
                    "				case when (select tsbr.idEstatusReferencia from tSubReferencia tsbr where idSubReferencia =  " + objReferencia.iIdSubReferencia + "  ) = 8 " +

            "                            then 0 " +

             "                           else 2 " +

            "                            end " +

             "                   else " +
                "						case when (select tsbr.idEstatusReferencia from tSubReferencia tsbr where idSubReferencia =  " + objReferencia.iIdSubReferencia + " ) = 8 " +

                 "                       then 3 " +

                  "                      else " +
                                            //       "							case when (select count(*) from tFactura where idEstatusFactura not in (6, 13, 14, 16, 17, 21) and idSubReferencia =  " + objReferencia.iIdSubReferencia + " ) > 0 " +

                                            //        "                           then " +

                                            //                                           " 0 " +

                                            //          "                         else " +
                                            //                                            " 1 " +

                                            //"                                   end " +
                                            " 1 " +
              "                          end " +

               "                end " +
                "       end " +
                " FROM tUsuarioComitenteRol tuor inner join tUsuarioComitente tuo ON tuor.idUsuarioComitente = tuo.idUsuarioComitente WHERE tuo.idUsuario = " + objReferencia.iIdUsuario;
        //"SELECT  case when ((SELECT COUNT(*) FROM tFactura tf join tSubReferencia tsbr on tf.idSubReferencia= tsbr.idSubReferencia WHERE tsbr.idEstatusReferencia not in (7,3,4,9,12,13) and tsbr.idSubReferencia= " + objReferencia.iIdSubReferencia + "  )=0) " +
        //                "then 0	else case when(idRol=5) then case when (select tsbr.idEstatusReferencia from tSubReferencia tsbr where idSubReferencia =  " + objReferencia.iIdSubReferencia + " ) = 8 then 0 else 2 end else case when (select tsbr.idEstatusReferencia from tSubReferencia tsbr where idSubReferencia = " + objReferencia.iIdSubReferencia + ") = 8 then 3 else 1 end end end " +
        //                    "FROM tUsuarioComitenteRol tuor inner join tUsuarioComitente tuo ON tuor.idUsuarioComitente=tuo.idUsuarioComitente WHERE tuo.idUsuario= " + objReferencia.iIdUsuario;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objReferencia.iResultado = int.Parse(sRes[1]);
    }

    /// <summary>
    /// Método para obtener total de facturas
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ObtenerEstatusReferencia(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT  case when ((select tsbr.idEstatusReferencia from tSubReferencia tsbr where idSubReferencia = " + objReferencia.iIdSubReferencia + ") in (1,3,4,6,7,8,9,10,12,13,14)) then 0 else 1 end ";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objReferencia.iResultado = int.Parse(sRes[1]);
    }

    /// <summary>
    /// Método para obtener total de facturas
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ObtenerEstatusGastosTerceros(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "select case when ((select tsbr.idEstatusReferencia from tSubReferencia tsbr join cTipoReferencia ct on ct.idTipoReferencia=tsbr.idTipoReferencia where idSubReferencia =  " + objReferencia.iIdSubReferencia + " and ct.aplica='GT y T')  in (10,9,8,3,7,4,12,13)) then 0 else " +
                           " case when (idRol<>5) then case when (((SELECT COUNT(*) FROM tFactura tf join tSubReferencia tsbr on tf.idSubReferencia= tsbr.idSubReferencia where tsbr.idSubReferencia =  " + objReferencia.iIdSubReferencia + ")= 0) AND ((select tsbr.idEstatusReferencia from tSubReferencia tsbr join cTipoReferencia ct on ct.idTipoReferencia=tsbr.idTipoReferencia where idSubReferencia = " + objReferencia.iIdSubReferencia + ") not  in (10,9,8,3,7,4,12,13))) then 1	else 0	end	else 0 end " +
                            "end FROM tUsuarioComitenteRol tuor inner join tUsuarioComitente tuo ON tuor.idUsuarioComitente=tuo.idUsuarioComitente WHERE tuo.idUsuario = " + objReferencia.iIdUsuario;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objReferencia.iResultado = int.Parse(sRes[1]);
    }
    /// <summary>
    /// metodo para obtener el numero de solicitudes de transferencia que tiene una subreferencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ObtenerNumeroSolicitudesTransferencia(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT case when (SELECT COUNT(*) FROM tSolicitudTransferencia  tst where tst.idSubreferencia= tsr.idSubReferencia) = 0 THEN 0 ELSE 1 END  FROM tSubReferencia tsr where tsr.idSubReferencia =" + objReferencia.iIdSubReferencia;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objReferencia.iResultado = int.Parse(sRes[1]);
    }


    /// <summary>
    /// Método para generar tabla de referencias
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_GenerarTablaReferencias(Referencia objReferencia)
    {
        //Se verifica el contenido
        if (objReferencia.sContenido != "0")
        {
            //Consulta para obtener datos
            string sQuery = "SELECT tr.idReferencia AS iIdReferencia, tr.refAdministrativa AS sNoRefAdministrativa, tr.refOperativa AS sNoRefOperativa, CONVERT(VARCHAR(10),tr.fechaAlta,103) AS sFechaAlta, (SELECT ce.nomEstatusReferencia FROM cEstatusReferencia ce WHERE ce.idEstatusReferencia=tr.idEstatusReferencia) AS sEstatus, (SELECT ce.color FROM cEstatusReferencia ce WHERE ce.idEstatusReferencia=tr.idEstatusReferencia) AS sColor, tr.idEstatusReferencia AS iIdEstatus, (SELECT (SELECT tc.nomCliente FROM tCliente tc WHERE tc.idCliente=idClienteContable) FROM tSubReferencia tsubr WHERE tsubr.refAdministrativa=tr.refAdministrativa and tsubr.refOperativa=tr.refOperativa) AS sCliente, (SELECT CASE WHEN tsubr.pedimento = 0 THEN null ELSE tsubr.pedimento END FROM tSubReferencia tsubr WHERE tsubr.refAdministrativa=tr.refAdministrativa and tsubr.refOperativa=tr.refOperativa) AS sPedimento FROM tReferencia tr " + objReferencia.sContenido;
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
                        "<th style='width:17%'>Referencia administrativa</th>" +
                        "<th style='width:17%'>Referencia operativa</th>" +
                        "<th style='width:17%'>Cliente contable</th>" +
                        "<th style='width:16%'>Pedimento</th>" +
                        "<th style='width:16%'>Fecha entrada</th>" +
                        "<th style='width:16%'>Estatus</th>" +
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
                    objReferencia.sContenido += "<tr id='" + registro["iIdReferencia"] + "' style='background-color:#fff;' onclick='fn_ToggleDatatable(this.id)'>" +
                            "<td style='width:17%;' id='td-" + registro["iIdReferencia"] + "' class='" + registro["sColor"] + " tdMadre'><span class='fa fa-caret-right " + registro["sColor"] + "'></span> " + registro["sNoRefAdministrativa"] + "</td>" +
                            "<td style='width:17%' class='tdMadre'>" + registro["sNoRefOperativa"] + "</td>" +
                            "<td style='width:17%' class='tdMadre'>" + registro["sCliente"] + "</td>" +
                            "<td style='width:16%' class='tdMadre'>" + registro["sPedimento"] + "</td>" +
                            "<td style='width:16%' class='tdMadre'>" + registro["sFechaAlta"] + "</td>" +
                            "<td style='width:16%' class='tdMadre'>" + registro["sEstatus"] + "</td>" +
                        "</tr>";
                    //Se crean las subreferencias
                    //Consulta para obtener datos
                    sQuery = "SELECT tsubr.idReferencia AS iIdReferencia, tsubr.refAdministrativa AS sNoRefAdministrativa, tsubr.refOperativa AS sNoRefOperativa, CONVERT(VARCHAR(10),tsubr.fechaAlta,103) AS sFechaAlta, (SELECT ce.nomEstatusReferencia FROM cEstatusReferencia ce WHERE ce.idEstatusReferencia=tsubr.idEstatusReferencia) AS sEstatus, (SELECT ce.color FROM cEstatusReferencia ce WHERE ce.idEstatusReferencia=tsubr.idEstatusReferencia) AS sColor, (SELECT tc.nomCliente FROM tCliente tc WHERE tc.idCliente=tsubr.idClienteOperativo) AS sCliente, CASE WHEN tsubr.pedimento != 0 THEN (SELECT ca.aduana FROM cAduana ca WHERE ca.idAduana=tsubr.idAduana) + '-' + (SELECT cp.patente FROM cPatente cp WHERE cp.idPatente=tsubr.idPatente) + '-' + CONVERT(VARCHAR(10),tsubr.pedimento) ELSE '' END AS sPedimento FROM tSubReferencia tsubr WHERE tsubr.idReferencia=" + registro["iIdReferencia"];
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
                                "<td class='collapse' id='R-" + registro["iIdReferencia"] + "' colspan='6'>" +
                                    "<table class='table'>" +
                                        "<tbody>" +
                                            "<tr style='background-color:#ddd;'>" +
                                                "<td style='width:17%' class='" + registro1["sColor"] + "'>" + registro1["sNoRefAdministrativa"] + "</td>" +
                                                "<td style='width:17%'>" + registro1["sNoRefOperativa"] + "</td>" +
                                                "<td style='width:17%'>" + registro1["sCliente"] + "</td>" +
                                                "<td style='width:16%'>" + registro1["sPedimento"] + "</td>" +
                                                "<td style='width:16%'>" + registro1["sFechaAlta"] + "</td>" +
                                                "<td style='width:16%'>" + registro1["sEstatus"] + "</td>" +
                                            "</tr>" +
                                        "</tbody>" +
                                    "</table>" +
                                "</td>" +
                            "</tr>";
                        }
                    }
                }
            }
            else
            {
                objReferencia.sContenido += "<tr style='background-color:#fff;'><td colspan='6' class='text-center'><b>No hay datos para mostrar</b></td></tr>";
            }
            //Se cierra el body
            objReferencia.sContenido += "</tbody>";
            //Se crea footer
            objReferencia.sContenido += "<tfoot class='tfootHistorial'><tr><td colspan='6'></td></tr></tfoot>";
            //Se cierra la tabla
            objReferencia.sContenido += "</table>";
        }
        else
        {
            //Se crea contenido inicio
            objReferencia.sContenido = "<div style='color: #3c763d; background-color: #90C63D; border-color: #d6e9c6;font-size:20px;border-radius: 5px;' class='text-center'><b>Seleccione un rango de fechas para obtener las referencias</b></div>";
        }
    }

    /// <summary>
    /// Método para cambiar estatus del servicio referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_CambiarEstatusServicio(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_CambiarEstatusServicioReferencia", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdServicioReferencia", SqlDbType.Int, objReferencia.iIdServicioReferencia.ToString());
                objConexion.agregarParametroSP("@sMotivo", SqlDbType.VarChar, objReferencia.sMotivo);
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objReferencia.iResultado = 1;
                    if (objReferencia.iType == 1)
                    {
                        objReferencia.sMensaje = "Servicio cancelado.";
                    }
                    else
                    {
                        objReferencia.sMensaje = "Servicio activado.";
                    }
                }
                else
                {
                    //Se retorna el mensaje de error
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }


    /// <summary>
    /// Método para cambiar estatus del servicio referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_CambiarEstatusReferencia(Referencia objReferencia, int sIdUsuario)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("dbo.pa_CambiarEstatusReferencia", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objReferencia.iIdReferencia.ToString());
                objConexion.agregarParametroSP("@sEstatus", SqlDbType.Int, objReferencia.sEstatus.ToString());
                objConexion.agregarParametroSP("@sIdUsuario", SqlDbType.Int, sIdUsuario.ToString());
                objConexion.agregarParametroSP("@sMotivo", SqlDbType.VarChar, objReferencia.sMotivo);
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                  //Se retorna el mensaje de éxito 
                  objReferencia.sMensaje = "Referencia actualizada correctamente.";
                    
                }
                else
                {
                    //Se retorna el mensaje de error
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }













    /// <summary>
    /// Método para guardar el historial de la referencia
    /// </summary>
    /// <returns>Retorna respuesta dependiendo si se ejecutó con éxito el procedimiento</returns>
    public void fn_GuardarHistorialReferencia(string sIdRefLogisitica, string sRefAdministrativaMatriz, string sRefOperativaMatriz, string sRefAdministrativa, string sRefOperativa, string sAduana, string sPatente, string sPedimento,
                                              string sTipoOperacion, string sTipoReferencia, string sCvePedimento, string sRFCClientePrimario, string sIdPlantaClientePrimario,
                                              string sRFCClienteSecundario, string sIdPlantaClienteSecundario, string sFechaAlta, string sInstancia, string iIdEstatus, string sEstatusReferencia, string sMensaje, string sTipoMaterial,
                                              string sNombreEC)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarHistorialReferencia", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdRefLogisitica", SqlDbType.Int, sIdRefLogisitica);
                objConexion.agregarParametroSP("@sRefAdministrativaMatriz", SqlDbType.VarChar, sRefAdministrativaMatriz);
                objConexion.agregarParametroSP("@sRefOperativaMatriz", SqlDbType.VarChar, sRefOperativaMatriz);
                objConexion.agregarParametroSP("@sRefAdministrativa", SqlDbType.VarChar, sRefAdministrativa);
                objConexion.agregarParametroSP("@sRefOperativa", SqlDbType.VarChar, sRefOperativa);
                objConexion.agregarParametroSP("@sAduana", SqlDbType.VarChar, sAduana);
                objConexion.agregarParametroSP("@sPatente", SqlDbType.VarChar, sPatente);
                objConexion.agregarParametroSP("@sPedimento", SqlDbType.VarChar, sPedimento);
                objConexion.agregarParametroSP("@sTipoOperacion", SqlDbType.VarChar, sTipoOperacion);
                objConexion.agregarParametroSP("@sTipoReferencia", SqlDbType.VarChar, sTipoReferencia);
                objConexion.agregarParametroSP("@sCvePedimento", SqlDbType.VarChar, sCvePedimento);
                objConexion.agregarParametroSP("@sRFCClientePrimario", SqlDbType.VarChar, sRFCClientePrimario);
                objConexion.agregarParametroSP("@sIdPlantaClientePrimario", SqlDbType.VarChar, sIdPlantaClientePrimario);
                objConexion.agregarParametroSP("@sRFCClienteSecundario", SqlDbType.VarChar, sRFCClienteSecundario);
                objConexion.agregarParametroSP("@sIdPlantaClienteSecundario", SqlDbType.VarChar, sIdPlantaClienteSecundario);
                objConexion.agregarParametroSP("@sFechaAlta", SqlDbType.VarChar, sFechaAlta);
                objConexion.agregarParametroSP("@sInstancia", SqlDbType.VarChar, sInstancia);
                objConexion.agregarParametroSP("@iIdEstatus", SqlDbType.Int, iIdEstatus);
                objConexion.agregarParametroSP("@sEstatusReferencia", SqlDbType.VarChar, sEstatusReferencia);
                objConexion.agregarParametroSP("@sTipoMaterial", SqlDbType.VarChar, sTipoMaterial);
                objConexion.agregarParametroSP("@sNombreEC", SqlDbType.VarChar, sNombreEC);
                objConexion.agregarParametroSP("@sMensaje", SqlDbType.VarChar, sMensaje);
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {

                }
                else
                {

                }
            }
            catch (Exception ex)
            {

            }
        }
    }

    /// <summary>
    /// Método para consultar las subReferencias a tarificar
    /// </summary>
    /// <param name="objTarifa"></param>
    public List<Referencia> fn_ConsultaSubReferencias(Referencia objReferencia)
    {
        //inicia lista
        List<Referencia> lReferencia = new List<Referencia>();
        //agrega un objeto null en la primer posición 
        lReferencia.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //arreglo de columnas a consultar
            string[] aColumnas = new string[] { "idTarifaReferencia", "sFolioTransitorio", "sNoReferenciaAdmin", "sNoReferenciaOpe", "sNombreTarifa", "sCampo" };
            //variable squery
            string sQuery = "select ttr.idTarifaReferencia,ttr.folioTransitorio as sFolioTransitorio," +
                            " tsr.refAdministrativa as sRefAdministrativa,tsr.refOperativa as sRefOperativa," +
                            " ctt.nombre as sNombreTarifa," +
                            " '<div class=\"text-center\">'+" +
                            " '<span class=\"fa fa-pencil-square fa-green-sm col-lg-6\" onclick=\"javascript:fn_ObtenerTarifa('''+convert(varchar,ttr.idAduana)+''','''+convert(varchar,ttr.idCliente)+''','''+CONVERT(varchar,tct.idConfTarifa)+''','''+ CONVERT(varchar,tc.razonSocial) +''','''+CONVERT(varchar,ca.aduana)+'-'+ca.denominacion +''','''+CONVERT(varchar,ttr.idTarifaReferencia)+''');\" ></span>'+" +
                            " '<span data-toggle=\"modal\" data-target=\"#dialogEliminarTarifa\" class=\"fa fa-trash fa-red-sm col-lg-6\" onclick=\"javascript:fn_ObtenerId('''+CONVERT(varchar,ttr.idTarifaReferencia)+''','''+ CONVERT(varchar,tc.razonSocial) +''','''+CONVERT(varchar,ca.aduana)+'-'+ca.denominacion +''','''+CONVERT(varchar,ctt.nombre)+''','''+CONVERT(varchar,tsr.refAdministrativa)+ ' | ' + CONVERT(varchar,tsr.refOperativa) +''');\"> '+" +
                            " '</span>'+" +
                            " '</div>' sEditarEliminar" +
                            " from tTarifaReferencia ttr " +
                            " join tSubReferencia tsr on ttr.idSubReferencia = tsr.idSubReferencia" +
                            " join tReferencia tr on tr.idReferencia = tsr.idReferencia" +
                            " join tConfiguracionTarifa tct on ttr.idConfTarifa = tct.idConfTarifa" +
                            " join cTipoTarifa ctt on tct.idTipoTarifa = ctt.idTipoTarifa" +
                            " join tCliente tc on ttr.idCliente = tc.idCliente" +
                            " join cAduana ca on ttr.idAduana = ca.idAduana" +
                            " where ttr.idEstatus = 1 and tsr.idReferencia = " + objReferencia.iIdReferencia + " and tsr.idSubReferencia != " + objReferencia.iIdSubReferencia + "";
            //llena lista
            string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<Referencia>(sQuery, aColumnas, lReferencia);
            //valida si la consulta se realiza correctamente
            if (sRespuesta == "1")
            {
                //asigna respuesta
                objReferencia.iResultado = 1;
                objReferencia.sMensaje = "Consultado correctamente";
                //agrega objeto a la lista 
                lReferencia[0] = objReferencia;
            }
            else
            {
                //asigna respuesta
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = sRespuesta;
                //agrega objeto a la lista 
                lReferencia[0] = objReferencia;
            }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lReferencia[0] = objReferencia;
        }
        return lReferencia;
    }

    /// <summary>
    /// Método para obtener datos fiscales
    /// </summary>
    /// <param name="objTarifa"></param>
    public void fn_ObtenerDatosFiscalesSubReferencia(Referencia objReferencia)
    {
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //arreglo de atributos
            string[] aAtributos = new string[] { "sNoReferenciaOpe", "sFechaAlta", "sTipoOperacion" };
            //variable squery
            string sQuery = "select tsub.refOperativa as sNoReferenciaOpe," +
                            " convert(varchar,convert(date,tsub.fechaAlta)) as sFechaAlta,cto.tipoOperacion as sTipoOperacion from  tSubReferencia tsub" +
                            " join cTipoOperacion cto on tsub.idTipoOperacion = cto.idTipoOperacion" +
                            " where tsub.idSubReferencia = " + objReferencia.iIdReferencia;
            //Consulta los folios
            string sRes = objConexion.ejecutaRecuperaObjeto<Referencia>(sQuery, aAtributos, objReferencia);
            //valida que la consulta se hiciera correctamente
            if (sRes == "1")
            {
                //manda mensajes de correcto
                objReferencia.iResultado = 1;
                objReferencia.sMensaje = "Datos fiscales consultados correctamente";
            }
            else
            {
                //manda mensajes de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = sRes.ToString();
            }
        }
        catch (Exception ex)
        {
            //manda mensajes de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = "Excepción al consultar datos fiscales: " + ex.Message.ToString(); ;
        }
    }

    /// <summary>
    /// Método para obtener datos fiscales
    /// </summary>
    /// <param name="objTarifa"></param>
    public void fn_ObtenerDatosFiscales(Referencia objReferencia)
    {
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //arreglo de atributos
            string[] aAtributos = new string[] { "sFolioTransitorio", "sNoReferenciaOpe", "sFechaAlta", "sTipoOperacion", "sAduana", "sDenominacion", "sPlanta" };
            //variable squery
            string sQuery = " select " +
                            " tft.folioTransitorio as sFolioTransitorio, " +
                            " tsub.refOperativa as sNoReferenciaOpe, " +
                            " convert(varchar,convert(date,tsub.fechaAlta)) as sFechaAlta, " +
                            " cto.tipoOperacion as sTipoOperacion, " +
                            " (select aduana from cAduana  where idAduana = (select idAduana from tPedimento tp where tp.idSubReferencia = tsub.idSubReferencia)) as sAduana, " +
                            " (select denominacion from cAduana  where idAduana = (select idAduana from tPedimento tp where tp.idSubReferencia = tsub.idSubReferencia)) as sDenominacion, " +
                            " (select nomPlanta from tPlanta where idPlanta = (select idPlanta from tsubreferencia tSREF where tSREF.idSubReferencia = tsub.idSubReferencia)) as sPlanta  " +
                            " from tReferencia tr   " +
                            " join tSubReferencia tsub on tr.idReferencia = tsub.idReferencia  " +
                            " join tFolioTransitorioSubReferencia tfts on tfts.idSubReferencia = tsub.idSubReferencia " +
                            " join tFolioTransitorio tft on tft.idFolioTransitorio = tfts.idFolioTransitorio " +
                            " join cTipoOperacion cto on tsub.idTipoOperacion = cto.idTipoOperacion  " +
                            " where tft.idFolioTransitorio = " + objReferencia.iIdFolioT;
            //Consulta los folios
            string sRes = objConexion.ejecutaRecuperaObjeto<Referencia>(sQuery, aAtributos, objReferencia);
            //valida que la consulta se hiciera correctamente
            if (sRes == "1")
            {
                //manda mensajes de correcto
                objReferencia.iResultado = 1;
                objReferencia.sMensaje = "Datos fiscales consultados correctamente";
            }
            else
            {
                //manda mensajes de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = sRes.ToString();
            }
        }
        catch (Exception ex)
        {
            //manda mensajes de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = "Excepción al consultar datos fiscales: " + ex.Message.ToString(); ;
        }
    }

    /// <summary>
    /// Metodo para obtener las subreferencias de una referencia
    /// </summary>
    /// <param name="objReferencia">El objeto referencia</param>
    public void fn_ObtenerSubReferencias(Referencia objReferencia)
    {
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //variable squery
            string sQuery = "SELECT refAdministrativa AS [Referencia Administrativa], " +
                             "          refOperativa AS [Referencia Operativa], " +
                             "          tc.nomCliente AS [Cliente], " +
                             "          ca.aduana + ' - ' + ca.denominacion AS [Aduana], " +
                             "          '<i id=\"idSb' + CONVERT(VARCHAR(12), idSubReferencia) + '\" class=\"fa fa-plus-square fa-green-sm col-lg-12\" style=\"text-align:center;\" onclick=\"javascript:fn_AgregarSubReferencia(' +  " +
                             "           CONVERT(VARCHAR(12), idSubReferencia) " +
                             "           + ')\"></i>' AS [Seleccionar] " +
                             "   FROM tSubReferencia ts " +
                             "       JOIN  " +
                             "        tCliente tc " +
                             "       ON ts.idClienteContable = tc.idCliente " +
                             "       JOIN " +
                             "        cAduana ca " +
                             "       ON ts.idAduana = ca.idAduana " +
                             "   WHERE idReferencia = (SELECT interna.idReferencia  " +
                             "                         FROM tSubReferencia interna " +
                             "                         WHERE interna.idSubReferencia = " + objReferencia.iIdSubReferencia + ") " +
                             "        AND idSubReferencia NOT IN (SELECT idSubReferencia " +
                             "									  FROM tFolioTransitorioSubReferencia tftsi " +
                             "                                    JOIN  " +
                             "                                    tFolioTransitorio tfti " +
                             "                                    ON tftsi.idFolioTransitorio = tfti.idFolioTransitorio " +
                             "                                    WHERE idEstatusFT != (SELECT idEstatusFT FROM cEstatusFolioTransitorio " +
                             "                                                          WHERE nombre = 'Eliminado')) " +
                             "       AND idEstatusReferencia IN " +
                             "      (SELECT idEstatusReferencia FROM cEstatusReferencia WHERE nomEstatusReferencia = 'Listo para tarificar' OR nomEstatusReferencia = 'Saldos Iniciales')";
            //Consulta los folios
            dtbSubReferencias = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
            //manda mensajes de correcto
            objReferencia.iResultado = 1;
            objReferencia.sMensaje = "Consulta realizada correctamente";
        }
        catch (Exception ex)
        {
            //manda mensajes de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = "Excepción al consultar referencias : " + ex.Message.ToString(); ;
        }
    }

    /// <summary>
    /// Obtener las subreferencias de una referencia cuando se quieren editar
    /// </summary>
    /// <param name="objReferencia">Objeto referencia</param>
    public void fn_ObtenerSubReferenciasEditar(Referencia objReferencia)
    {
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //variable squery
            string sQuery = "SELECT refAdministrativa AS [Referencia Administrativa], " +
                             "          refOperativa AS [Referencia Operativa], " +
                             "          tc.nomCliente AS [Cliente], " +
                             "          ca.aduana + ' - ' + ca.denominacion AS [Aduana], " +
                             "          '<i id=\"idSb' + CONVERT(VARCHAR(12), idSubReferencia) + '\" class=\"fa fa-plus-square fa-green-sm col-lg-12\" style=\"text-align:center;\" onclick=\"javascript:fn_AgregarSubReferencia(' +  " +
                             "           CONVERT(VARCHAR(12), idSubReferencia) " +
                             "           + ')\"></i>' AS [Seleccionar] " +
                             "   FROM tSubReferencia ts " +
                             "       JOIN  " +
                             "        tCliente tc " +
                             "       ON ts.idClienteContable = tc.idCliente " +
                             "       JOIN " +
                             "        cAduana ca " +
                             "       ON ts.idAduana = ca.idAduana " +
                             "   WHERE idReferencia = (SELECT interna.idReferencia  " +
                             "                         FROM tSubReferencia interna " +
                             "                         WHERE interna.idSubReferencia = " + objReferencia.iIdSubReferencia + ") " +
                             "        AND idSubReferencia NOT IN (SELECT idSubReferencia " +
                             "									  FROM tFolioTransitorioSubReferencia tftsi " +
                             "                                    JOIN  " +
                             "                                    tFolioTransitorio tfti " +
                             "                                    ON tftsi.idFolioTransitorio = tfti.idFolioTransitorio " +
                             "                                    WHERE idEstatusFT != (SELECT idEstatusFT FROM cEstatusFolioTransitorio " +
                             "                                                          WHERE nombre = 'Eliminado') " +
                             "                                          AND tfti.folioTransitorio != '" + objReferencia.sFolioTransitorio + "'" +
                             "                                          ) " +
                             "       AND idEstatusReferencia IN (7, 9, 14) ";
            //Consulta los folios
            dtbSubReferencias = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
            //manda mensajes de correcto
            objReferencia.iResultado = 1;
            objReferencia.sMensaje = "Consulta realizada correctamente";
        }
        catch (Exception ex)
        {
            //manda mensajes de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = "Excepción al consultar referencias : " + ex.Message.ToString(); ;
        }
    }

    /// <summary>
    /// Metodo para obtener las subreferencias varias
    /// </summary>
    /// <param name="objReferencia">Objeto referencia</param>
    public void fn_ObtenerSubReferenciasVarias(Referencia objReferencia)
    {
        //Se hace join de la lista de aduanas
        string sAduanas = string.Join(",", objReferencia.lstAduanas);

        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //variable squery
            string sQuery = "SELECT  (CASE WHEN (SELECT COUNT(*) FROM tSubReferencia tin WHERE tin.idReferencia = tsr.idReferencia AND idEstatusReferencia = 7 ) > 1 " +
                             "  THEN '<i id=\"idRe' + CONVERT(VARCHAR(12), tsr.idSubReferencia) + " +
                             "       '\"  class=\"fa fa-chevron-down fa-md col-lg-12\" style=\"text-align:center;\" onclick=\"javascript:fn_ObtenerSubReferenciasRow(' +   " +
                             "       CONVERT(VARCHAR(12), idSubReferencia) +  ', event)\">' + tsr.refAdministrativa + '</i>'  " +
                             "   ELSE  " +
                             "       tsr.refAdministrativa  " +
                             "   END) AS [Referencia Administrativa],  " +
                             "   tsr.refOperativa AS [Referencia Operativa],  " +
                             "   tc.nomCliente AS [Cliente],  " +
                             "   (ca.aduana + '-' + ca.denominacion) AS [Aduana],  " +
                             "   (CASE WHEN tsr.idSubReferencia NOT IN  " +
                             "       (SELECT idSubReferencia  " +
                             "       FROM tFolioTransitorioSubReferencia tftsri  " +
                             "       JOIN tFolioTransitorio tfti ON tftsri.idFolioTransitorio = tfti.idFolioTransitorio  " +
                             "       WHERE idEstatusFT != (SELECT idEstatusFT  " +
                             "	                            FROM cEstatusFolioTransitorio  " +
                             "		                        WHERE nombre = 'Eliminado')) " +
                             "   THEN " +
                             "       ('<i id=\"idSb' + CONVERT(VARCHAR(12), idSubReferencia) + '\" class=\"fa fa-check-square fa-green-sm col-lg-12\" style=\"text-align:center;\" onclick=\"javascript:fn_AgregarSubReferencia(' +   " +
                             "       CONVERT(VARCHAR(12), idSubReferencia) +  " +
                             "       ')\"></i>') " +
                             "   ELSE " +
                             "       'Asignado' " +
                             "   END) AS [Seleccionar]  " +
                             "   FROM tSubReferencia tsr  " +
                             "   JOIN  " +
                             "   tCliente tc  " +
                             "   ON tsr.idClienteContable = tc.idCliente  " +
                             "   JOIN  " +
                             "   cAduana ca  " +
                             "   ON tsr.idAduana = ca.idAduana  " +
                             "   WHERE " +
                             "   idEstatusReferencia IN (SELECT idEstatusReferencia FROM cEstatusReferencia WHERE nomEstatusReferencia = 'Listo para tarificar') " +
                             "   AND   " +
                             "   idCliente = " + objReferencia.iIdClienteContable + " " +
                             "   AND  " +
                             "   tsr.idAduana IN (" + sAduanas + ")";
            //Consulta los folios
            dtbSubReferencias = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
            //manda mensajes de correcto
            objReferencia.iResultado = 1;
            objReferencia.sMensaje = "Consulta realizada correctamente";
        }
        catch (Exception ex)
        {
            //manda mensajes de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = "Excepción al consultar referencias : " + ex.Message.ToString(); ;
        }
    }

    /// <summary>
    /// Metodo para obtener las subreferencias varias cuando se quiere editar
    /// </summary>
    /// <param name="objReferencia">Objeto referencia</param>
    public void fn_ObtenerSubReferenciasVariasEdit(Referencia objReferencia)
    {
        //Se hace join de la lista de aduanas
        string sAduanas = string.Join(",", objReferencia.lstAduanas);

        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //variable squery
            string sQuery = "SELECT  (CASE WHEN (SELECT COUNT(*) FROM tSubReferencia tin WHERE tin.idReferencia = tsr.idReferencia AND idEstatusReferencia = 7 ) > 1 " +
                             "  THEN '<i id=\"idRe' + CONVERT(VARCHAR(12), tsr.idSubReferencia) + " +
                             "       '\"  class=\"fa fa-chevron-down fa-md col-lg-12\" style=\"text-align:center;\" onclick=\"javascript:fn_ObtenerSubReferenciasRow(' +   " +
                             "       CONVERT(VARCHAR(12), idSubReferencia) +  ', event)\">' + tsr.refAdministrativa + '</i>'  " +
                             "   ELSE  " +
                             "       tsr.refAdministrativa  " +
                             "   END) AS [Referencia Administrativa],  " +
                             "   tsr.refOperativa AS [Referencia Operativa],  " +
                             "   tc.nomCliente AS [Cliente],  " +
                             "   (ca.aduana + '-' + ca.denominacion) AS [Aduana],  " +
                             "   (CASE WHEN tsr.idSubReferencia NOT IN  " +
                             "       (SELECT idSubReferencia  " +
                             "       FROM tFolioTransitorioSubReferencia tftsri  " +
                             "       JOIN tFolioTransitorio tfti ON tftsri.idFolioTransitorio = tfti.idFolioTransitorio  " +
                             "       WHERE idEstatusFT != (SELECT idEstatusFT  " +
                             "	                            FROM cEstatusFolioTransitorio  " +
                             "		                        WHERE nombre = 'Eliminado') " +
                             "              AND tfti.folioTransitorio != '" + objReferencia.sFolioTransitorio + "') " +
                             "   THEN " +
                             "       ('<i id=\"idSb' + CONVERT(VARCHAR(12), idSubReferencia) + '\" class=\"fa fa-check-square fa-green-sm col-lg-12\" style=\"text-align:center;\" onclick=\"javascript:fn_AgregarSubReferencia(' +   " +
                             "       CONVERT(VARCHAR(12), idSubReferencia) +  " +
                             "       ')\"></i>') " +
                             "   ELSE " +
                             "       'Asignado' " +
                             "   END) AS [Seleccionar]  " +
                             "   FROM tSubReferencia tsr  " +
                             "   JOIN  " +
                             "   tCliente tc  " +
                             "   ON tsr.idClienteContable = tc.idCliente  " +
                             "   JOIN  " +
                             "   cAduana ca  " +
                             "   ON tsr.idAduana = ca.idAduana  " +
                             "   WHERE " +
                             "   idEstatusReferencia IN (3, 7, 9, 14) " +
                             "   AND   " +
                             "   idClienteContable = " + objReferencia.iIdClienteContable + " " +
                             "   AND  " +
                             "   tsr.idAduana IN (" + sAduanas + ")";
            //Consulta los folios
            dtbSubReferencias = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
            //manda mensajes de correcto
            objReferencia.iResultado = 1;
            objReferencia.sMensaje = "Consulta realizada correctamente";
        }
        catch (Exception ex)
        {
            //manda mensajes de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = "Excepción al consultar referencias : " + ex.Message.ToString(); ;
        }
    }

    /// <summary>
    /// Obtener los child rows deuna referencia
    /// </summary>
    /// <param name="objReferencia">Objeto referencia</param>
    public void fn_ObtenerSubReferenciasVariasChild(Referencia objReferencia)
    {
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //variable squery
            string sQuery = "SELECT refAdministrativa AS [Referencia Administrativa], " +
                            "       refOperativa AS [Referencia operativa], " +
                            "       (SELECT '<span style=\"text-align:center;\" class=\"col-lg-12\">' + CONVERT(VARCHAR(10),COUNT(*)) + '</span>'  " +
                            "        FROM tFactura tf  " +
                            "        WHERE tf.idSubReferencia = idSubReferencia) AS [Facturas], " +
                            "   (CASE WHEN idSubReferencia NOT IN  " +
                             "       (SELECT idSubReferencia  " +
                             "       FROM tFolioTransitorioSubReferencia tftsri  " +
                             "       JOIN tFolioTransitorio tfti ON tftsri.idFolioTransitorio = tfti.idFolioTransitorio  " +
                             "       WHERE idEstatusFT != (SELECT idEstatusFT  " +
                             "	                            FROM cEstatusFolioTransitorio  " +
                             "		                        WHERE nombre = 'Eliminado') " +
                             "              AND tfti.folioTransitorio != '" + objReferencia.sFolioTransitorio + "') " +
                             "   THEN " +
                             "       ('<i id=\"idSb' + CONVERT(VARCHAR(12), idSubReferencia) + '\" class=\"fa fa-check-square fa-green-sm col-lg-12\" style=\"text-align:center;\" onclick=\"javascript:fn_AgregarSubReferencia(' +   " +
                             "       CONVERT(VARCHAR(12), idSubReferencia) +  " +
                             "       ')\"></i>') " +
                             "   ELSE " +
                             "       'Asignado' " +
                             "   END) AS [Seleccionar]  " +
                            "FROM tSubReferencia " +
                            "WHERE idReferencia = (SELECT TOP 1 idReferencia FROM tSubReferencia WHERE idSubReferencia = " + iIdSubReferencia + ") " +
                            "AND " +
                            "idSubReferencia != (SELECT MIN(interna.idSubReferencia) FROM tSubReferencia interna WHERE (SELECT TOP 1 idReferencia FROM tSubReferencia WHERE idSubReferencia = " + iIdSubReferencia + ") " + " = interna.idReferencia GROUP BY interna.idReferencia) " +
                            "AND " +
                            "idSubReferencia NOT IN (SELECT idSubReferencia FROM tFolioTransitorioSubReferencia) " +
                            "AND " +
                            "idEstatusReferencia = (SELECT idEstatusReferencia FROM cEstatusReferencia WHERE nomEstatusReferencia = 'Listo para tarificar')";
            //Consulta los folios
            dtbSubReferencias = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
            //Convierte la datatable en tabla html
            string sHTML;
            sHTML = "<table class='table-responsive dataTable htblSubReferenciasChild'>";
            sHTML += "<thead>";
            sHTML += "<th>Referencia Administrativa</th>";
            sHTML += "<th>Referencia Operativa</th>";
            sHTML += "<th>Facturas</th>";
            sHTML += "<th>Seleccionar</th>";
            sHTML += "</thead>";
            sHTML += "<tbody>";
            foreach (DataRow oRow in dtbSubReferencias.Rows)
            {
                sHTML += "<tr>";
                for (int i = 0; i < 4; i++)
                    sHTML += "<td>" + oRow[i] + "</td>";
                sHTML += "</tr>";
            }
            sHTML += "</tbody>";
            sHTML += "</table>";
            sMensaje = sHTML;
            //manda mensajes de correcto
            objReferencia.iResultado = 1;
        }
        catch (Exception ex)
        {
            //manda mensajes de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = "Excepción al consultar referencias : " + ex.Message.ToString(); ;
        }
    }

    /// <summary>
    /// Obtener las subreferencias de una referencia para editar
    /// </summary>
    /// <param name="objReferencia">Objeto referencia</param>
    public void fn_ObtenerSubReferenciasVariasChildEdit(Referencia objReferencia)
    {
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //variable squery
            string sQuery = "SELECT refAdministrativa AS [Referencia Administrativa], " +
                            "       refOperativa AS [Referencia operativa], " +
                            "       (SELECT '<span style=\"text-align:center;\" class=\"col-lg-12\">' + CONVERT(VARCHAR(10),COUNT(*)) + '</span>'  " +
                            "        FROM tFactura tf  " +
                            "        WHERE tf.idSubReferencia = idSubReferencia) AS [Facturas], " +
                            "        ('<i id=\"idSb' + CONVERT(VARCHAR(12), idSubReferencia) + '\" class=\"fa fa-check-square fa-green-sm col-lg-12\" style=\"text-align:center;\" onclick=\"javascript:fn_AgregarSubReferencia(' +  " +
                            "        CONVERT(VARCHAR(12), idSubReferencia) + " +
                            "        ')\"></i>') AS [Seleccionar] " +
                            "FROM tSubReferencia " +
                            "WHERE idReferencia = (SELECT TOP 1 idReferencia FROM tSubReferencia WHERE idSubReferencia = " + iIdSubReferencia + ") " +
                            "AND " +
                            "idSubReferencia != (SELECT MIN(interna.idSubReferencia) FROM tSubReferencia interna WHERE (SELECT TOP 1 idReferencia FROM tSubReferencia WHERE idSubReferencia = " + iIdSubReferencia + ") " + " = interna.idReferencia GROUP BY interna.idReferencia) " +
                            "AND " +
                            "idEstatusReferencia = (SELECT idEstatusReferencia FROM cEstatusReferencia WHERE nomEstatusReferencia = 'Listo para tarificar')";
            //Consulta los folios
            dtbSubReferencias = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
            //Convierte la datatable en tabla html
            string sHTML;
            sHTML = "<table class='table-responsive dataTable htblSubReferenciasChild'>";
            sHTML += "<thead>";
            sHTML += "<th>Referencia Administrativa</th>";
            sHTML += "<th>Referencia Operativa</th>";
            sHTML += "<th>Facturas</th>";
            sHTML += "<th>Seleccionar</th>";
            sHTML += "</thead>";
            sHTML += "<tbody>";
            foreach (DataRow oRow in dtbSubReferencias.Rows)
            {
                sHTML += "<tr>";
                for (int i = 0; i < 4; i++)
                    sHTML += "<td>" + oRow[i] + "</td>";
                sHTML += "</tr>";
            }
            sHTML += "</tbody>";
            sHTML += "</table>";
            sMensaje = sHTML;
            //manda mensajes de correcto
            objReferencia.iResultado = 1;
        }
        catch (Exception ex)
        {
            //manda mensajes de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = "Excepción al consultar referencias : " + ex.Message.ToString(); ;
        }
    }

    /// <summary>
    /// Método que genera un reporte para el cliente FCA
    /// </summary>
    /// <param name="objReferencia"></param>
    [Obsolete("NO USAR - se cambio el proceso a la clase de Reportes.")]
    public void fn_generaReporteFCA(Referencia objReferencia)
    {
        try
        {
            // Instancia clases
            DataTable objDatos = new DataTable();
            Conexion objConexion = new Conexion();
            List<string> lstColumnasExcel = new List<string>();

            // Variables
            int iContador = 0, iColumna = 1, iFila = 2, numFilas = 0;
            string sQuery = "", sCadena = "";
            string[] sResultado = { };
            bool bGrupo1 = true;

            // Ruta de Archivo de Error.
            string sFecha = DateTime.Now.ToString("ddMMyyyyhhmmss");
            string sRutaArchivoError = HttpContext.Current.Server.MapPath("../../Documentos/GastosPropios/Reportes/ReporteFCA/ReporteFCA" + sFecha + ".xlsx");
            ExcelPackage objReporteExcel = new ExcelPackage(new FileInfo(sRutaArchivoError));
            var objHojaReporte = objReporteExcel.Workbook.Worksheets.Add("Reporte");
            objReferencia.sRuta = "../../Documentos/GastosPropios/Reportes/ReporteFCA/ReporteFCA" + sFecha + ".xlsx";

            // Se llena lista con columnas para excel.
            lstColumnasExcel.Add("Factura AA");
            lstColumnasExcel.Add("Moneda");
            lstColumnasExcel.Add("RFC");
            lstColumnasExcel.Add("Serie");
            lstColumnasExcel.Add("Folio");
            lstColumnasExcel.Add("Factura");
            lstColumnasExcel.Add("Proveedor");
            lstColumnasExcel.Add("Tipo Doc");
            lstColumnasExcel.Add("Razón Social");
            lstColumnasExcel.Add("Monto");
            lstColumnasExcel.Add("Fecha Emisión");
            lstColumnasExcel.Add("Fecha Recepción COFIDI");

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

            sQuery = "SELECT '' [Factura AA], '' [Moneda], '' [RFC], '' [Serie], '' [Folio], '' [Factura], '61535' [Proveedor], 1 [TipoDoc], '' [Razón Social], '' [Monto], '' [Fecha emisión], " +
                "'' [Fecha recepcion COFIDI] FROM tPolizaEgreso tpe INNER JOIN tImpuesto ti on tpe.idPolizaEgreso = TI.idPoliza INNER JOIN tSubReferencia TSR ON TI.idSubreferenciaN = TSR.idSubReferencia " +
                "UNION SELECT '', CASE WHEN tf.moneda is null THEN (SELECT cveMoneda FROM cMoneda WHERE idMoneda=(SELECT tpe.idMoneda FROM tPolizaEgreso tpe where tpe.idPolizaEgreso=ti.idPoliza)) " +
                "ELSE TF.moneda END Moneda, CASE WHEN tf.idProveedor is null THEN 'N/A' ELSE (SELECT rfc FROM tProveedor WHERE idProveedor=TF.idProveedor) END RFC, CASE WHEN TF.serie IS NULL THEN 'N/A' ELSE tf.serie END SERIE, " +
                "CASE WHEN TF.noFactura IS NULL THEN (SELECT tpe.numPoliza FROM tPolizaEgreso tpe where tpe.idPolizaEgreso=ti.idPoliza) ELSE TF.noFactura END FOLIO, " +
                "CASE WHEN TF.noFactura IS NULL THEN (SELECT tpe.numPoliza FROM tPolizaEgreso tpe where tpe.idPolizaEgreso=ti.idPoliza) ELSE TF.serie+TF.noFactura END FACTURA, " +
                "CASE WHEN TF.noFactura IS NOT NULL THEN 'TERCERO' ELSE (CASE WHEN TI.idPoliza IS NOT NULL THEN 'OTRO' END) END PROVEEDOR, " +
                "1 TIPODOC, CASE WHEN TF.noFactura IS NOT NULL THEN (SELECT nomProveedor FROM tProveedor WHERE idProveedor = TF.idProveedor) ELSE (CASE WHEN TI.idPoliza IS NOT NULL THEN 'TESORERIA DE LA FEDERACIÓN' END) END PROVEEDOR, " +
                "CASE WHEN TF.noFactura IS NOT NULL THEN tf.monto ELSE TI.Importe END MONTO, CASE WHEN TF.noFactura IS NOT NULL THEN CONVERT(VARCHAR(MAX),tf.fechaFactura) ELSE CONVERT(VARCHAR(MAX),TI.fechaPago) END FECHAEMISIÓN, " +
                "'' FECHARECEPCIÓNCOFIDI FROM tSubReferencia tsr LEFT JOIN tFactura tf ON tsr.idSubReferencia = tf.idSubReferencia LEFT JOIN tImpuesto ti ON ti.idSubreferenciaN = tsr.idSubReferencia " +
                "LEFT JOIN tPolizaEgreso tpe ON tpe.idPolizaEgreso = (SELECT idPoliza FROM tImpuesto WHERE idSubreferenciaN=tsr.idSubReferencia) WHERE tsr.idSubReferencia = " + objReferencia.iIdSubReferencia;
            // Coloca datos de consulta en Datatable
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
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = ex.Message;
        }
    }

    public void fn_MostrarBotonesCambioEstatus(Referencia objReferencia)
    {
        try
        {
            Conexion objConexion = new Conexion();
            string sQuery = @"SELECT CASE WHEN " + objReferencia.iIdUsuario + @" IN (SELECT DISTINCT idusuario 
                            FROM tUsuarioComitente
                            WHERE idUsuarioComitente IN(SELECT idUsuarioComitente

                                                        FROM tUsuarioComitenteRol WHERE idRol = 14
                            )) THEN CASE WHEN idEstatusReferencia IN (2) THEN '1' WHEN idEstatusReferencia IN (12,7,3,4,8,14,9) THEN '2' ELSE '0' END ELSE '0' END " +
                                            "FROM tSubReferencia WHERE idSubReferencia=" + objReferencia.iIdSubReferencia;
            string[] sRes;

            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (sRes[0] == "1")
            {
                objReferencia.iResultado = int.Parse(sRes[1]);
            }
            else
            {
                objReferencia.iResultado = 0;
            }
        }
        catch (Exception ex)
        {
            //manda mensajes de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = "Excepción al ejecutar el proceso : " + ex.Message.ToString(); ;
        }
    }

    public void fn_CambiarEstatusReferencia(Referencia objReferencia)
    {
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_ActualizarEstatusReferencia", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                if (objReferencia.iIdSubReferencia != 0 && String.IsNullOrEmpty(objReferencia.sNoReferenciaOpe))
                {
                    objConexion.agregarParametroSP("@iIdSubreferencia", SqlDbType.VarChar, objReferencia.iIdSubReferencia.ToString());
                    objReferencia.iTieneIdSubReferencia = 1;
                }
                else
                {
                    objConexion.agregarParametroSP("@iIdSubreferencia", SqlDbType.VarChar, objReferencia.sNoReferenciaOpe.ToString());
                    objReferencia.iTieneIdSubReferencia = 0;
                }
                objConexion.agregarParametroSP("@sEstatus", SqlDbType.VarChar, objReferencia.sEstatus);
                objConexion.agregarParametroSP("@iIdUsuario", SqlDbType.VarChar, objReferencia.iIdUsuario.ToString());
                objConexion.agregarParametroSP("@bTieneIdSubReferencia", SqlDbType.VarChar, objReferencia.iTieneIdSubReferencia.ToString());
                //Se ejecuta el SP
                string[] sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objReferencia.iResultado = 1;
                    objReferencia.sMensaje = "Estatus cambiado con éxito";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = sResOut[1];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }

    public void fn_EsClienteFCA(Referencia objReferencia)
    {
        try
        {
            Conexion objConexion = new Conexion();
            string sQuery = "SELECT CASE WHEN (idClienteContable IN (831,2186,3981)) " + // OR idClienteOperativo IN (831,2186)
                            "AND idEstatusReferencia NOT IN (6) THEN 1 ELSE 0 END FROM tSubReferencia " +
                            "WHERE idSubReferencia=" + objReferencia.iIdSubReferencia;
            string[] sRes;

            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (sRes[0] == "1")
            {
                objReferencia.iResultado = int.Parse(sRes[1]);
            }
            else
            {
                objReferencia.iResultado = 0;
            }
        }
        catch (Exception ex)
        {
            //manda mensajes de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = "Excepción al consultar el cliente : " + ex.Message.ToString(); ;
        }
    }

    /// <summary>
    /// Obtener las subreferencias  de un folio
    /// </summary>
    /// <param name="objReferencia">Objeto referencia</param>
    public void fn_ObtenerSubReferenciasFolioChild(Referencia objReferencia)
    {
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //variable squery
            string sQuery = "SELECT refAdministrativa AS [Referencia Administrativa], " +
                            "       refOperativa AS [Referencia operativa], " +
                            "       (SELECT '<span style=\"text-align:center;\" class=\"col-lg-12\">' + CONVERT(VARCHAR(10),COUNT(*)) + '</span>'  " +
                            "        FROM tFactura tf  " +
                            "        WHERE tf.idSubReferencia = idSubReferencia) AS [Facturas] " +
                            "FROM tSubReferencia " +
                            "WHERE idReferencia = (SELECT TOP 1 idReferencia FROM tSubReferencia WHERE idSubReferencia = " + iIdSubReferencia + ") " +
                            "AND " +
                            "idSubReferencia != (SELECT MIN(interna.idSubReferencia) FROM tSubReferencia interna WHERE (SELECT TOP 1 idReferencia FROM tSubReferencia WHERE idSubReferencia = " + iIdSubReferencia + ") " + " = interna.idReferencia GROUP BY interna.idReferencia) " +
                            "AND " +
                            "idSubReferencia IN (SELECT idSubReferencia FROM tFolioTransitorioSubReferencia) ";
            //Consulta los folios
            dtbSubReferencias = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
            //Convierte la datatable en tabla html
            string sHTML;
            sHTML = "<table class='table-responsive dataTable htblSubReferenciasChild'>";
            sHTML += "<thead>";
            sHTML += "<th>Referencia Administrativa</th>";
            sHTML += "<th>Referencia Operativa</th>";
            sHTML += "<th>Facturas</th>";
            sHTML += "</thead>";
            sHTML += "<tbody>";
            foreach (DataRow oRow in dtbSubReferencias.Rows)
            {
                sHTML += "<tr>";
                for (int i = 0; i < 3; i++)
                    sHTML += "<td>" + oRow[i] + "</td>";
                sHTML += "</tr>";
            }
            sHTML += "</tbody>";
            sHTML += "</table>";
            sMensaje = sHTML;
            //manda mensajes de correcto
            objReferencia.iResultado = 1;
        }
        catch (Exception ex)
        {
            //manda mensajes de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = "Excepción al consultar referencias : " + ex.Message.ToString(); ;
        }
    }
    public void fn_CrearRefNoFacturable(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_CrearRefNoFacturable", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objReferencia.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@iIdFactura", SqlDbType.Int, objReferencia.iIdFactura.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objReferencia.iResultado = 1;
                    objReferencia.sMensaje = "Referencia  guardada con éxito";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }
    /// <summary>
    /// Método para cerrar la  referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_CerrarReferencia(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_CerrarReferencia", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objReferencia.iIdSubReferencia.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objReferencia.iResultado = 1;
                    objReferencia.sMensaje = "Referencia cerrada con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }
    /// <summary>
    /// Método para guardar el referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_AgregarFacturaRefNoFacturable(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_AgregarFacturaRefNoFacturable", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objReferencia.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@iIdFactura", SqlDbType.Int, objReferencia.iIdFactura.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objReferencia.iResultado = 1;
                    objReferencia.sMensaje = "Factura agregada con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Función usada para marcar una referencia como tarificada
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_MarcarComoTarificada(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_MarcarSubreferenciaTarificada", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@sIdSubReferencia", SqlDbType.Int, objReferencia.iIdSubReferencia.ToString());
                //Se ejecuta el SP
                string[] sResOut = objConexion.ejecutarProcOUTPUT_INT("@sResOut");
                if (sResOut[1] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objReferencia.iResultado = 1;
                    objReferencia.sMensaje = "Factura tarificada con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }


    /// <summary>
    /// Método para obtener impuestos
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_verificarDatosTablaImporte(Referencia objReferencia)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //sQuery para validar embalajes
            string sQuery = " select count(iIdSubreferencia) from v_ListaDetallePCCFolioTransitorio where iIdSubreferencia = " + objReferencia.iIdSubReferencia;
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

            if (int.Parse(sRes[1]) > 0)
            {
                //Se retorna el sResultado 
                objReferencia.iResultado = int.Parse(sRes[0]);
                objReferencia.iImpuesto = int.Parse(sRes[1]);

                string sQuery1 = " select '$' + CONVERT(VARCHAR(100), convert(money, SUM(impor)), 1)  from v_ListaDetallePCCFolioTransitorio where iIdSubreferencia = " + objReferencia.iIdSubReferencia;
                string[] sRes1 = objConexion.ejecutarConsultaRegistroSimple(sQuery1);

                if (sRes1[0] == "1")
                {

                    objReferencia.sTotalImpuesto = sRes1[1];

                }
                else
                {
                    //Se retorna el sResultado 
                    objReferencia.sTotalImpuesto = sRes1[1];
                }

            }
            else
            {
                //Se retorna el sResultado 
                objReferencia.iResultado = 0;//int.Parse(sRes[0]);
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = ex.Message;
        }
    }

    /// <summary>
    /// Método para obtener impuestos
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_verificarDatosTablaAnticipo(Referencia objReferencia)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //sQuery para validar embalajes
            string sQuery = " select count(idSubReferencia) from v_ListaAnticiposFolioTransitorio where idSubReferencia = " + objReferencia.iIdSubReferencia;
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

            if (sRes[0] == "1")
            {
                //Se retorna el sResultado 
                objReferencia.iResultado = int.Parse(sRes[0]);
                objReferencia.iAnticipo = int.Parse(sRes[1]);

            }
            else
            {
                //Se retorna el sResultado 
                objReferencia.iResultado = int.Parse(sRes[0]);
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = ex.Message;
        }
    }

    /// <summary>
    /// metodo para obtener el numero de solicitudes de transferencia que tiene una subreferencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_mostrarTablaCorresponsalias(Referencia objReferencia)
    {

        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = @"SELECT COUNT(tf.idFactura) FROM tSubReferencia ts
                        INNER JOIN tFactura tf ON ts.idSubReferencia=tf.idSubReferencia
                        INNER JOIN (SELECT idCliente FROM tCliente WHERE
					                        rfc in(SELECT rfc FROM tComitente)) tc ON tc.idCliente=tf.idCliente
                        INNER JOIN (SELECT idProveedor FROM tProveedor WHERE honorarios=1) tp ON tp.idProveedor=tf.idProveedor
                        WHERE ts.idTipoReferencia=47 AND ts.idSubReferencia=" + objReferencia.iIdSubReferencia;

        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objReferencia.iResultado = int.Parse(sRes[1]);
    }

    /// <summary>
    /// Método para obtener informacion de subreferencia
    /// </summary>
    /// <param name="objOrdenPagoCompra"></param>
    public List<Referencia> fn_ObtenerInformacionSubreferenciaAdicional(Referencia objr)
    {
        //inicia lista
        List<Referencia> lstDatosSudAdicional = new List<Referencia>();
        //agrega un objeto null en la primer posición 
        lstDatosSudAdicional.Add(null);

        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //arreglo de columnas a consultar
            string[] aColumnas = new string[] {
                "sTipoOperacion", "sCVEPedimento", "sAduana", "sFechaETA", "sFechaPago", "sImpPagados", "sImpuestosSubcidiados","sGastosDirectosCliente", "sPesoBruto", "sPesoNeto","sVolumen",
                "sDescripcionMercancia", "sClaseMercancia","sMarcaMercancia", "sObservaciones", "sValorAduana","sBulto", "sImpAfianzados", "sPartidaPresupuestal",
                "sBarco", "sNumeroViaje","sEmbarqueHouse", "sEmbarqueMaster", "sTransportista","sOficina", "sNumeroPlantaDestino" };
            //variable squery
            string sQuery = " select " +
                             " (select tipoOperacion from cTipoOperacion cTO where cTO.idTipoOperacion = tSR.idTipoOperacion) as sTipoOperacion, " +
                             " (select cve from cClavesPedimento cCP where cCP.idCvePedimento = tP.idCveDocumento) AS sCVEPedimento, " +
                             " (select aduana + ' - ' + denominacion from cAduana cA where cA.idAduana = tSR.idAduana) AS sAduana, " +
                             " CONVERT(VARCHAR(10),fechaETA,103) as sFechaETA,  CONVERT(VARCHAR(10),fechaPago,103) as sFechaPago, impPagados as sImpPagados, impuestosSubcidiados as sImpuestosSubcidiados, " +
                             " GastosDirectosCliente as sGastosDirectosCliente, pesoBruto as sPesoBruto, pesoNeto as sPesoNeto, volumen as sVolumen,  " +
                             " descripcionMercancia as sDescripcionMercancia, claseMercancia as sClaseMercancia, marcaMercancia as sMarcaMercancia,  " +
                             " observaciones as sObservaciones, valorAduana as sValorAduana, bulto as sBulto, impAfianzados as sImpAfianzados, partidaPresupuestal as sPartidaPresupuestal, " +
                             "  barco as sBarco , numeroViaje as sNumeroViaje,embarqueHouse as sEmbarqueHouse,embarqueMaster as sEmbarqueMaster, transportista as sTransportista, " +
                             " (select nombreOficina from tOficina tOf where tOf.idOficina = tSRA.idOficina) as sOficina,numeroPlantaDestino as sNumeroPlantaDestino, idReferencia as sIdReferencia" +
                             " from tSubReferencia tSR " +
                             " INNER JOIN tPedimento tP on tP.idAduana=tSR.idAduana and tP.idPatente=tSR.idPatente and tP.pedimento = tSR.pedimento " +
                             " left JOIN tsubreferenciaAdicional tSRA on  tSRA.idSubreferencia = tSR.idSubReferencia " +
                             " WHERE tSR.idSubReferencia =" + objr.iIdSubReferencia;
            //llena lista
            string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<Referencia>(sQuery, aColumnas, lstDatosSudAdicional);
            //valida si la consulta se realiza correctamente
            if (sRespuesta == "1")
            {
                //asigna respuesta
                objr.iResultado = 1;
                objr.sMensaje = "Consultado correctamente";
                //agrega objeto a la lista 
                lstDatosSudAdicional[0] = objr;
            }
            else
            {
                //asigna respuesta
                objr.iResultado = 0;
                objr.sMensaje = sRespuesta;
                //agrega objeto a la lista 
                lstDatosSudAdicional[0] = objr;
            }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objr.iResultado = 0;
            objr.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lstDatosSudAdicional[0] = objr;
        }
        return lstDatosSudAdicional;
    }
    /// <summary>
    /// Método para guardar el referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_AgregarNotaCreditoReferencia(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_AgregarNotaCreditoReferencia", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objReferencia.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@arrIdNotaCredito", SqlDbType.VarChar, objReferencia.arrIdNotaCredito + ",");
                objConexion.agregarParametroSP("@iTotal", SqlDbType.Int, objReferencia.iTotal.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objReferencia.iResultado = 1;
                    objReferencia.sMensaje = "Notas Credito agregadas con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para obtener datos factura 
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_verificarDatosTablaFactura(Referencia objReferencia)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //sQuery para validar embalajes
            string sQuery = " select count(iIdSubReferencia) from v_ListaFacturasReferencia where iIdSubReferencia = " + objReferencia.iIdSubReferencia;
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

            if (sRes[0] == "1")
            {
                //Se retorna el sResultado 
                objReferencia.iResultado = int.Parse(sRes[0]);
                objReferencia.iFactura = int.Parse(sRes[1]);

                //Se valida si el tipo de referencia se trata de un corresponsal
                sQuery = " select count(*) from tSubReferencia where idTipoReferencia=(select idTipoReferencia from cTipoReferencia where nomTipoReferencia='Corresponsal') and idSubReferencia= " + objReferencia.iIdSubReferencia;
                sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                //Si no es de corresponsal continua flujo normal
                if (sRes[1] == "0")
                {

                    //se crea la consulta para el monto total de las facturas
                    string sQuery1 = " select '$' + CONVERT(VARCHAR(100), convert(money, SUM(fMontoTotal)), 1)  from v_ListaFacturasReferencia where sMoneda = 'MXN' and iIdSubreferencia = " + objReferencia.iIdSubReferencia;
                    string[] sRes1 = objConexion.ejecutarConsultaRegistroSimple(sQuery1);

                    if (sRes1[0] == "1")
                    {

                        objReferencia.sTotalFactura = sRes1[1];
                        if (objReferencia.sTotalFactura == "") objReferencia.sTotalFactura = "$0";
                        // se checa moneda en Dolares
                        sQuery1 = " select '$' + CONVERT(VARCHAR(100), convert(money, SUM(ISNULL(fMontoTotal,0))), 1)  from v_ListaFacturasReferencia where sMoneda = 'USD' and iIdSubreferencia = " + objReferencia.iIdSubReferencia;
                        sRes1 = objConexion.ejecutarConsultaRegistroSimple(sQuery1);

                        if (sRes1[0] == "1")
                        {
                            //Se retorna el sResultado 
                            objReferencia.sTotalFacturaUSD = sRes1[1];
                            if (objReferencia.sTotalFacturaUSD == "") objReferencia.sTotalFacturaUSD = "$0";
                        }
                    }
                    else
                    {
                        //Se retorna el sResultado 
                        objReferencia.sTotalFactura = sRes1[1];
                    }
                    objReferencia.sTotalCuentaGastos = "";
                }
                else ///Si es corresponsal se realiza lo siguiente
                {
                    //Se envia al metodo para obtener el total de las facturas pago corresponsal
                    string sResult = fn_CalcularMontoFacturasCorresponsal(objReferencia.iIdSubReferencia);
                    //Se obtienen los valores del corresponsal y se genera un arreglo con los datos
                    string[] sValores = sResult.Split('|');
                    //Se recorren los valores y se asignan a su correspondiente
                    objReferencia.sTotalFactura = "$" + sValores[0];
                    objReferencia.sTotalFacturaUSD = "$" + sValores[1];
                    objReferencia.sTotalCuentaGastos = "$" + sValores[2];

                }
            }
            else
            {
                //Se retorna el sResultado 
                objReferencia.iResultado = int.Parse(sRes[0]);
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = "Ocurrio un error inesperado, favor de comunicarse con el administrador";
        }
    }

    /// <summary>
    /// Método para obtener datos factura 
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_verificarDatosTablaCorresponsal(Referencia objReferencia)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //sQuery para validar embalajes
            string sQuery = " select count(iIdSubReferencia) from v_ListaCorresponsal where iIdSubReferencia = " + objReferencia.iIdSubReferencia;
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

            if (sRes[0] == "1")
            {
                //Se retorna el sResultado 
                objReferencia.iResultado = int.Parse(sRes[0]);
                objReferencia.iFactura = int.Parse(sRes[1]);

                //Se valida si el tipo de referencia se trata de un corresponsal
                sQuery = " select count(1) from tSubReferencia where idTipoReferencia=(select idTipoReferencia from cTipoReferencia where nomTipoReferencia='Corresponsal') and idSubReferencia= " + objReferencia.iIdSubReferencia;
                sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                //Si no es de corresponsal continua flujo normal
                if (sRes[1] == "1")
                {
                    //se crea la consulta para el monto total de las facturas
                    string sQuery1 = " select '$' + CONVERT(VARCHAR(100), convert(money, SUM(fMontoTotal)), 1)  from v_ListaCorresponsal where sMoneda = 'MXN' and iIdSubreferencia = " + objReferencia.iIdSubReferencia;
                    string[] sRes1 = objConexion.ejecutarConsultaRegistroSimple(sQuery1);

                    if (sRes1[0] == "1")
                    {
                        objReferencia.sTotalFactura = sRes1[1];
                        if (objReferencia.sTotalFactura == "") objReferencia.sTotalFactura = "$0";
                        // se checa moneda en Dolares
                        sQuery1 = " select '$' + CONVERT(VARCHAR(100), convert(money, SUM(ISNULL(fMontoTotal,0))), 1)  from v_ListaCorresponsal where sMoneda = 'USD' and iIdSubreferencia = " + objReferencia.iIdSubReferencia;
                        sRes1 = objConexion.ejecutarConsultaRegistroSimple(sQuery1);

                        if (sRes1[0] == "1")
                        {
                            //Se retorna el sResultado 
                            objReferencia.sTotalFacturaUSD = sRes1[1];
                            if (objReferencia.sTotalFacturaUSD == "") objReferencia.sTotalFacturaUSD = "$0";
                        }
                    }
                    else
                    {
                        //Se retorna el sResultado 
                        objReferencia.sTotalFactura = sRes1[1];
                        objReferencia.iResultado = 0;
                    }
                }
                else ///Si es corresponsal se realiza lo siguiente
                {
                    //Se coloca el resulta;
                    objReferencia.iResultado = 0;
                }
            }
            else
            {
                //Se retorna el sResultado 
                objReferencia.iResultado = int.Parse(sRes[0]);
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = "Ocurrio un error inesperado, favor de comunicarse con el administrador";
        }
    }

    /// <summary>
    /// Método para obtener datos Notas Crédito 
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_verificarDatosTablaNotaC(Referencia objReferencia)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //sQuery para validar embalajes
            string sQuery = " select count(iIdSubReferencia) from v_ListaNotaCreditoReferencia where iIdSubReferencia = " + objReferencia.iIdSubReferencia;
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

            if (sRes[0] == "1")
            {
                //Se retorna el sResultado 
                objReferencia.iResultado = int.Parse(sRes[0]);
                objReferencia.iNotasC = int.Parse(sRes[1]);

            }
            else
            {
                //Se retorna el sResultado 
                objReferencia.iResultado = int.Parse(sRes[0]);
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = ex.Message;
        }
    }


    /// <summary>
    /// Método para guardar el referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_AgregarGastoTerceroImpuesto_Anticipo(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_AgregarGastoImpuesto_Anticipo", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdAnticipo", SqlDbType.Int, objReferencia.iIdAanticipo.ToString());
                objConexion.agregarParametroSP("@fGastosTerceros", SqlDbType.Float, objReferencia.fGastoTercero.ToString());
                //Se ejecuta el SP
                string[] sResOut = objConexion.ejecutarProcOUTPUT_INT("@sResOut");
                if (sResOut[1] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objReferencia.iResultado = 1;
                    objReferencia.sMensaje = "Gasto de Terceros e Impuesto agregado con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para obtener datos de la referencia
    /// </summary>
    /// <param name="objComitente"></param>
    public void fn_ValidarReferenciaTerrestre(Referencia objReferencia)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "iValido" };
        //Se crea la consulta
        string sQuery = "SELECT CASE WHEN(tsubr.idSubReferencia in (select idSubReferencia from tReferenciaInstancia where idInstancia=1)OR tsubr.idAduana in (select idAduana from tComitenteAduana where idComitente=3))" +
        "THEN '1' ELSE '0' END	AS iValido,tsubr.idClienteOperativo iIdClienteOperativo FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia= '" + objReferencia.iIdSubReferencia + "'";
        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<Referencia>(sQuery, arrAtributos, objReferencia);
        //Se asigna el resultado
        objReferencia.iResultado = 1;
    }

    /// <summary>
    /// Método para obtener refAdministrativa
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ObtenerRefAdministrativa(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        try
        {

            List<string> lstParametros = new List<string>();
            List<string> lstDatos = new List<string>();

            lstParametros.Add("@iIdAduana");
            lstParametros.Add("@iIdTipoReferencia");

            lstDatos.Add(Convert.ToString(objReferencia.iIdAduana.ToString()));
            lstDatos.Add(Convert.ToString(objReferencia.iIdTipoReferencia.ToString()));

            //Se ejecuta el SP
            string sResultado = objConexion.EjecutaStoreProc(lstParametros, lstDatos, "pa_ObtenerRefAdministrativa");

            if (sResultado != "0")
            {
                string srefAdministrativa = "";
                string srefAdministrativa2 = "";

                if (objReferencia.iIdTipoReferencia == 12)
                {
                    srefAdministrativa = sResultado.Substring(0, 5);
                    srefAdministrativa2 = sResultado.Substring(5, 4);
                    srefAdministrativa = srefAdministrativa + 'Z' + srefAdministrativa2;
                    objReferencia.sNoReferenciaAdmin = srefAdministrativa;
                }
                else
                {
                    objReferencia.sNoReferenciaAdmin = sResultado;
                }

                objReferencia.iResultado = 1;
                objReferencia.sMensaje = "Referencia Administrativa consultada con éxito.";

            }
            else
            {
                objReferencia.sNoReferenciaAdmin = "";
                //Se retorna el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = "Eror al consultar Referencia Administrativa.";
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = ex.Message;
        }
    }

    /// <summary>
    /// Método que genera un reporte para el cliente FCA
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_generaReporte(Referencia objReferencia, bool bDemo)
    {
        try
        {
            // Instancia clases
            DataTable objDatos = new DataTable();
            DataTable objClientes = new DataTable();
            Conexion objConexion = new Conexion();
            List<string> lstColumnasExcel = new List<string>();

            // Variables
            int iContador = 0, iColumna = 1, iFila = 2, numFilas = 0, iContRef = 0;
            string sQuery = "", sCadena = "";
            string[] sResultado = { };
            bool bGrupo1 = true;
            List<string> lstResCliente = new List<string>();
            float fTipoCambio = float.Parse(HttpContext.Current.Session["fTipoCambio"].ToString());

            // Ruta de Archivo de Error.
            string sFecha = DateTime.Now.ToString("ddMMyyyyhhmmss");
            string sSumas = "";
            string sRutaArchivoError = HttpContext.Current.Server.MapPath("../../Documentos/GastosPropios/Reportes/ReporteReferencia/ReporteReferencia.xlsx");
            if (File.Exists(sRutaArchivoError))
                File.Delete(sRutaArchivoError);
            ExcelPackage objReporteExcel = new ExcelPackage(new FileInfo(sRutaArchivoError));
            var objHojaReporte = objReporteExcel.Workbook.Worksheets.Add("Reporte");
            objReferencia.sRuta = "../../Documentos/GastosPropios/Reportes/ReporteReferencia/ReporteReferencia.xlsx";

            // Colores de Celdas.
            Color obj_colorBlanco = System.Drawing.ColorTranslator.FromHtml("#fff");
            Color obj_colorAzulRey = System.Drawing.ColorTranslator.FromHtml("#002060");

            if (objReferencia.iType == 4)
            {
                // Se llena lista con columnas para excel.
                lstColumnasExcel.Add("Fecha Elaboración");
                lstColumnasExcel.Add("RFC - Cliente");
                lstColumnasExcel.Add("Referencia Operativa");
                lstColumnasExcel.Add("Referencia Administrativa");
                lstColumnasExcel.Add("Oficina");
                lstColumnasExcel.Add("Gastos");
                lstColumnasExcel.Add("Costo");
                lstColumnasExcel.Add("Imp. Aduanales");
                lstColumnasExcel.Add("Pagos de contado no comprobados");
                lstColumnasExcel.Add("Suma de Gastos");
                lstColumnasExcel.Add("Anticipo");
                lstColumnasExcel.Add("Total");
                lstColumnasExcel.Add("Clave Pedimento");
                lstColumnasExcel.Add("Pedimento");
                lstColumnasExcel.Add("Fecha Importación");
                lstColumnasExcel.Add("Fecha Entrada");
                lstColumnasExcel.Add("Material");
                lstColumnasExcel.Add("Planta");
                lstColumnasExcel.Add("Estatus");
                lstColumnasExcel.Add("Folio Transitorio");
                lstColumnasExcel.Add("Cierre Operativo");
                lstColumnasExcel.Add("Regimen");
            }
            else
            {
                // Se llena lista con columnas para excel.
                lstColumnasExcel.Add("Referencia");
                lstColumnasExcel.Add("Póliza");
                lstColumnasExcel.Add("Fecha");
                lstColumnasExcel.Add("No. Cuenta");
                lstColumnasExcel.Add("Descripción Cuenta");
                lstColumnasExcel.Add("Descripción Póliza");
                lstColumnasExcel.Add("Documento");
                lstColumnasExcel.Add("Débito");
                lstColumnasExcel.Add("Crédito");
            }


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

            switch (objReferencia.iType)
            {
                case 4://Referencias pendientes de facturar                    
                    if (objReferencia.iIdClienteContable == 0)
                    {
                        if (objReferencia.sEstatus == "" || objReferencia.sEstatus == null || objReferencia.sEstatus == "null")
                        {
                            sQuery = "select distinct tsr.idclientecontable,tc.rfc+' - '+tc.nomCliente, tc.nomcliente " +
                        "from tSubReferencia tsr inner join tCliente tc ON tc.idCliente = tsr.idclientecontable " +
                        "where idEstatusReferencia in (2,9,5,8,11,10,14,7,4,3,15) " +
                        "AND tsr.idAduana in (" + objReferencia.sAduana + ") order by tc.nomCliente";
                        }
                        else
                        {
                            sQuery = "select distinct tsr.idclientecontable,tc.rfc+' - '+tc.nomCliente, tc.nomcliente" +
                        "from tSubReferencia tsr inner join tCliente tc ON tc.idCliente = tsr.idclientecontable " +
                        "where idEstatusReferencia in ( " + objReferencia.sEstatus + " ) " +
                        "AND tsr.idAduana in (" + objReferencia.sAduana + ") order by tc.nomCliente";
                        }
                    }
                    else
                    {
                        if (objReferencia.sEstatus == "" || objReferencia.sEstatus == null || objReferencia.sEstatus == "null")
                        {
                            sQuery = "select distinct tsr.idclientecontable,tc.rfc+' - '+tc.nomCliente, tc.nomcliente " +
                        "from tSubReferencia tsr inner join tCliente tc ON tc.idCliente = tsr.idclientecontable " +
                        " where idClienteContable = " + objReferencia.iIdClienteContable + " and idEstatusReferencia in (2,9,5,8,11,10,14,7,4,3,15) " +
                        "AND tsr.idAduana in (" + objReferencia.sAduana + ") order by tc.nomCliente";
                        }
                        else
                        {
                            sQuery = "select distinct tsr.idclientecontable, tc.rfc+' - '+tc.nomCliente, tc.nomcliente " +
                        "from tSubReferencia tsr inner join tCliente tc ON tc.idCliente = tsr.idclientecontable " +
                        "where idclientecontable = " + objReferencia.iIdClienteContable + " and idEstatusReferencia in (" + objReferencia.sEstatus + " ) " +
                        "AND tsr.idAduana in (" + objReferencia.sAduana + ") order by tc.nomCliente";
                        }
                    }
                    objClientes = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
                    int iFilaC = 2;
                    iFila = 3;
                    numFilas = objClientes.Rows.Count;
                    int iTotal = 0;
                    if (numFilas > 0)
                    {
                        foreach (DataRow objFilaC in objClientes.Rows)
                        {
                            objHojaReporte.Cells[iFilaC, 1].Value = objFilaC.ItemArray[1].ToString();
                            objHojaReporte.Cells[iFilaC, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                            objHojaReporte.Cells[iFilaC, 1].Style.Font.Bold = true;
                            objReferencia.iIdClienteContable = int.Parse(objFilaC.ItemArray[0].ToString());

                            if (bDemo)
                            {

                                if (objReferencia.sEstatus == "" || objReferencia.sEstatus == null || objReferencia.sEstatus == "null")
                                {
                                    sQuery = @"SELECT 
	                                             CONVERT(VARCHAR(10),tsr.fechaAlta,103) [Fecha Elaboración]
	                                            ,tc.rfc + ' - ' + tc.nomCliente [RFC - Cliente]
	                                            ,tsr.refOperativa [Referencia Operativa]
	                                            ,tsr.refAdministrativa [Referencia Administrativa]
	                                            ,tof.nombreOficina Oficina
	                                            ,CONVERT(money, ISNULL(tf.total,0)+ISNULL(tfd.total,0)) [Gastos Terceros]
                                                ,CONVERT(money, ISNULL(tfc.total,0)+ISNULL(tfcd.total,0)) [Costo]
	                                            ,CONVERT(money,ISNULL(ti.total,0)) [Imp. Aduanales]
                                                ,CONVERT(money,ISNULL(tst.total,0)+ISNULL(tstd.total,0)) [sGastosNoComprobados]
                                                ,CONVERT(money,ISNULL(tf.total,0) + ISNULL(ti.total,0)+ ISNULL(tst.total,0)+ISNULL(tstd.total,0) +ISNULL(tfc.total,0)+ISNULL(tfd.total,0)+ISNULL(tfcd.total,0)) [Suma de Gastos]
	                                            ,CONVERT(money, ISNULL(ta.monto,0)) Anticipo
	                                            ,CONVERT(money, (ISNULL(tf.total,0) + ISNULL(ti.total,0)+ ISNULL(tst.total,0)+ISNULL(tstd.total,0)+ISNULL(tfc.total,0)+ISNULL(tfd.total,0)+ISNULL(tfcd.total,0)) - ISNULL(ta.monto,0)) Total
	                                            ,ISNULL(cc1.cve,cc2.cve) as [ClavePedimento]
                                                ,RIGHT(YEAR(ISNULL(tp.fechaPago,tsr.fechaAlta)),2) + '-' + LEFT(ca.aduana,2) + '-' + cp.patente + '-' + tsr.pedimento Pedimento
	                                            ,CONVERT(VARCHAR(10),CONVERT(DATE,CASE WHEN ca.aduana NOT IN ('430','160','810','510') 
											    THEN ISNULL(tp.fechaPago,(SELECT TOP 1 ti.fechaPago FROM tImpuesto ti WHERE ti.idSubreferenciaN=tsr.idSubReferencia)) 
											    ELSE CASE WHEN tsr.idTipoOperacion = 1 /*Importación*/ THEN ISNULL(tsra.fechaDespacho,'') ELSE 
											    ISNULL(tp.fechaPago,(SELECT TOP 1 ti.fechaPago FROM tImpuesto ti WHERE ti.idSubreferenciaN=tsr.idSubReferencia)) END  END),103) [Fecha Importación]
                                                ,ISNULL(CONVERT(VARCHAR(10),tp.fechaETA,103),'') [Fecha Entrada]
	                                            ,ISNULL(tctm.nombre,'') Material
	                                            ,ISNULL(tpl.nomPlanta,'') Planta
	                                            ,ce.nomEstatusReferencia Estatus
	                                            ,ISNULL(folioTransitorio,'') [Folio Transitorio]
                                                ,CONVERT(varchar(10),trcr.fechaCierre,103) [Cierre Operativo]
                                                ,ISNULL(cto.tipoOperacion,'') [Tipo Operacion]
                                                ,tsr.idEstatusReferencia
                                            FROM tSubReferencia tsr
                                            WITH (NOLOCK)
                                            INNER JOIN tCliente tc
	                                            ON tc.idCliente=tsr.idClienteContable
                                            LEFT JOIN cTipoOperacion cto
												ON cto.idTipoOperacion=tsr.idTipoOperacion
                                            LEFT JOIN tSubReferenciaAdicional tsra
	                                            ON tsra.idSubReferencia=tsr.idSubReferencia
                                            LEFT JOIN tRegistroCierreReferencia trcr
                                                ON trcr.idSubReferencia=tsr.idSubReferencia
                                            LEFT JOIN tPedimento tp
	                                            ON tp.idAduana=tsr.idAduana AND tp.idPatente = tsr.idPatente AND tp.pedimento=tsr.pedimento
                                            LEFT JOIN cPatente cp 
	                                            ON cp.idPatente=tsr.idPatente
                                            LEFT JOIN cAduana ca
	                                            ON ca.idAduana=tsr.idAduana
                                            LEFT JOIN cClavesPedimento cc1 on cc1.idCvePedimento=tp.idCveDocumento
                                            LEFT JOIN cClavesPedimento cc2 on cc2.idCvePedimento=tsr.idCvePedimento
                                            LEFT JOIN tFolioTransitorioSubReferencia tfts 
	                                            ON tfts.idSubreferencia=tsr.idSubreferencia
                                            LEFT JOIN tFolioTransitorio tft 
	                                            ON tft.idFolioTransitorio = tfts.idFolioTransitorio
                                            LEFT JOIN (SELECT tof.nombreOficina,tofa.idAduana 
			                                            FROM tOficina tof 
			                                            INNER JOIN tOficinaAduana tofa 
				                                            ON tofa.idOficina=tof.idOficina
			                                            ) tof
	                                            ON tof.idAduana=tsr.idAduana
                                            LEFT JOIN (SELECT SUM(tst.montoTotal) total, tst.idSubreferencia
												        FROM tSolicitudTransferencia tst
												        WHERE tst.idEstatusSolicitudTrans IN (3,2,15)
														and idSubreferencia is not null and idTipoMoneda=1
												        GROUP BY tst.idSubreferencia
												        ) tst 
                                                ON tst.idSubreferencia=tsr.idSubReferencia
											LEFT JOIN(SELECT CAST(SUM(tst.montoTotal*tst.montoTipoCambio) AS NUMERIC(36,2)) total, tst.idSubreferencia
														FROM tSolicitudTransferencia tst
														WHERE tst.idEstatusSolicitudTrans IN (3,2,15)
														and idSubreferencia is not null and idTipoMoneda=2
														GROUP BY tst.idSubreferencia) tstd 
                                                ON tstd.idSubreferencia=tsr.idSubReferencia
                                            LEFT JOIN (SELECT SUM(total) total, tf.idSubReferencia
			                                            FROM tServicioFactura tsf
			                                            INNER JOIN tFactura tf
				                                            ON tsf.idFactura=tf.idFactura
                                                        WHERE tf.idEstatusFactura NOT IN (13,20) and isnull(tf.iFCostoGeneral,0)!=1
                                                        AND tf.idCliente NOT IN (SELECT idCliente FROM tCliente 
									                                        WHERE rfc in(SELECT rfc FROM tComitente))
                                                        AND moneda='MXN'
			                                            GROUP BY tf.idSubReferencia
			                                            ) tf
	                                            ON tf.idSubReferencia=tsr.idSubReferencia
                                            LEFT JOIN (SELECT CAST(SUM(total*isnull(tf.tipoCambio," + fTipoCambio + @")) AS NUMERIC(36,2)) total, tf.idSubReferencia
		                                                FROM tServicioFactura tsf
		                                                INNER JOIN tFactura tf
			                                                ON tsf.idFactura=tf.idFactura
                                                        WHERE tf.idEstatusFactura NOT IN (13,20) and isnull(tf.iFCostoGeneral,0)!=1
                                                        AND tf.idCliente NOT IN (SELECT idCliente FROM tCliente 
							                                                WHERE rfc in(SELECT rfc FROM tComitente))
		                                                AND moneda='USD' 
		                                                GROUP BY tf.idSubReferencia
		                                                ) tfd
                                                ON tfd.idSubReferencia=tsr.idSubReferencia
                                            LEFT JOIN(SELECT SUM(total) total, tf.idSubReferencia
			                                            FROM tServicioFactura tsf
			                                            INNER JOIN tFactura tf
				                                            ON tsf.idFactura=tf.idFactura
                                                        WHERE tf.idEstatusFactura NOT IN (13,20) and isnull(tf.iFCostoGeneral,0)!=1
				                                        and tf.idCliente in(SELECT idCliente FROM tCliente 
									                                        WHERE rfc in(SELECT rfc FROM tComitente))
                                                        AND moneda='MXN'
			                                            GROUP BY tf.idSubReferencia) tfc
		                                        ON tfc.idSubReferencia=tsr.idSubReferencia
                                            LEFT JOIN(SELECT CAST(SUM(total*ISNULL(tf.tipoCambio," + fTipoCambio + @")) AS NUMERIC(36,2)) total, tf.idSubReferencia
		                                                FROM tServicioFactura tsf
		                                                INNER JOIN tFactura tf
			                                                ON tsf.idFactura=tf.idFactura
                                                        WHERE tf.idEstatusFactura NOT IN (13,20) and isnull(tf.iFCostoGeneral,0)!=1
		                                                and tf.idCliente in(SELECT idCliente FROM tCliente 
							                                                WHERE rfc in(SELECT rfc FROM tComitente))
		                                                AND moneda='USD'
		                                                GROUP BY tf.idSubReferencia) tfcd
                                                ON tfcd.idSubReferencia=tsr.idSubReferencia
                                            LEFT JOIN (SELECT SUM(Importe) total, ti.idSubReferenciaN
			                                            FROM tImpuesto ti
			                                            GROUP BY ti.idSubReferenciaN
			                                            ) ti
	                                            ON ti.idSubreferenciaN=tsr.idSubReferencia
                                            LEFT JOIN tAnticipo ta
	                                            ON ta.idSubreferencia=tsr.idSubReferencia
                                            LEFT JOIN tPlanta tpl
	                                            ON tpl.idPlanta=tsr.idPlanta
                                            LEFT JOIN cTipoMaterial tctm
                                                ON tctm.idTipoMaterial = tsra.idTipoMaterial
                                            INNER JOIN cEstatusReferencia ce 
	                                            ON ce.idEstatusReferencia=tsr.idEstatusReferencia
                                        where tsr.idEstatusReferencia in (2,9,5,8,11,10,14,7,4,3,15) and tsr.idclientecontable =" +
                                    objFilaC.ItemArray[0].ToString() + @" AND tsr.idAduana in (" + objReferencia.sAduana + @")
                                            AND tsr.idTipoReferencia NOT IN (39,40,41,42,49)
                                        ORDER BY tsr.refOperativa";
                                }
                                else
                                {
                                    sQuery = @"SELECT
	                                             CONVERT(VARCHAR(10),tsr.fechaAlta,103) [Fecha Elaboración]
	                                            ,tc.rfc + ' - ' + tc.nomCliente [RFC - Cliente]
	                                            ,tsr.refOperativa [Referencia Operativa]
	                                            ,tsr.refAdministrativa [Referencia Administrativa]
	                                            ,tof.nombreOficina Oficina
	                                            ,CONVERT(money, ISNULL(tf.total,0)+ISNULL(tfd.total,0)) [Gastos Terceros]
                                                ,CONVERT(money, ISNULL(tfc.total,0)+ISNULL(tfcd.total,0)) [Costo]
	                                            ,CONVERT(money,ISNULL(ti.total,0)) [Imp. Aduanales]
                                                ,CONVERT(money,ISNULL(tst.total,0)+ISNULL(tstd.total,0)) [sGastosNoComprobados]
                                                ,CONVERT(money,ISNULL(tf.total,0) + ISNULL(ti.total,0)+ ISNULL(tst.total,0)+ISNULL(tstd.total,0)+ISNULL(tfc.total,0)+ISNULL(tfd.total,0)+ISNULL(tfcd.total,0)) [Suma de Gastos]
	                                            ,CONVERT(money, ISNULL(ta.monto,0)) Anticipo
	                                            ,CONVERT(money, (ISNULL(tf.total,0) + ISNULL(ti.total,0)+ ISNULL(tst.total,0)+ISNULL(tstd.total,0)+ISNULL(tfc.total,0)+ISNULL(tfd.total,0)+ISNULL(tfcd.total,0)) - ISNULL(ta.monto,0)) Total
	                                            ,ISNULL(cc1.cve,cc2.cve) as [ClavePedimento]
                                                ,RIGHT(YEAR(ISNULL(tp.fechaPago,tsr.fechaAlta)),2) + '-' + LEFT(ca.aduana,2) + '-' + cp.patente + '-' + tsr.pedimento Pedimento
	                                            ,CONVERT(VARCHAR(10),CONVERT(DATE,CASE WHEN ca.aduana NOT IN ('430','160','810','510') 
											    THEN ISNULL(tp.fechaPago,(SELECT TOP 1 ti.fechaPago FROM tImpuesto ti WHERE ti.idSubreferenciaN=tsr.idSubReferencia)) 
											    ELSE CASE WHEN tsr.idTipoOperacion = 1 /*Importación*/ THEN ISNULL(tsra.fechaDespacho,'') ELSE 
											    ISNULL(tp.fechaPago,(SELECT TOP 1 ti.fechaPago FROM tImpuesto ti WHERE ti.idSubreferenciaN=tsr.idSubReferencia)) END  END),103) [Fecha Importación]
                                                ,ISNULL(CONVERT(VARCHAR(10),tp.fechaETA,103),'') [Fecha Entrada]
	                                            ,ISNULL(tctm.nombre,'') Material
	                                            ,ISNULL(tpl.nomPlanta,'') Planta
	                                            ,ce.nomEstatusReferencia Estatus
	                                            ,ISNULL(folioTransitorio,'') [Folio Transitorio]
                                                ,CONVERT(varchar(10),trcr.fechaCierre,103) [Cierre Operativo]
                                                ,ISNULL(cto.tipoOperacion,'') [Tipo Operacion]
                                                ,tsr.idEstatusReferencia
                                            FROM tSubReferencia tsr
                                            WITH (NOLOCK)
                                            INNER JOIN tCliente tc
	                                            ON tc.idCliente=tsr.idClienteContable
                                            LEFT JOIN cTipoOperacion cto
												ON cto.idTipoOperacion=tsr.idTipoOperacion
                                            LEFT JOIN tSubReferenciaAdicional tsra
	                                            ON tsra.idSubReferencia=tsr.idSubReferencia
                                            LEFT JOIN tRegistroCierreReferencia trcr
                                                ON trcr.idSubReferencia=tsr.idSubReferencia
                                            INNER JOIN tPedimento tp
	                                            ON tp.idAduana=tsr.idAduana AND tp.idPatente = tsr.idPatente AND tp.pedimento=tsr.pedimento
                                            INNER JOIN cPatente cp 
	                                            ON cp.idPatente=tsr.idPatente
                                            INNER JOIN cAduana ca
	                                            ON ca.idAduana=tsr.idAduana
                                            LEFT JOIN cClavesPedimento cc1 on cc1.idCvePedimento=tp.idCveDocumento
                                            LEFT JOIN cClavesPedimento cc2 on cc2.idCvePedimento=tsr.idCvePedimento
                                            LEFT JOIN tFolioTransitorioSubReferencia tfts 
	                                            ON tfts.idSubreferencia=tsr.idSubreferencia
                                            LEFT JOIN tFolioTransitorio tft 
	                                            ON tft.idFolioTransitorio = tfts.idFolioTransitorio
                                            LEFT JOIN (SELECT tof.nombreOficina,tofa.idAduana 
			                                            FROM tOficina tof 
			                                            INNER JOIN tOficinaAduana tofa 
				                                            ON tofa.idOficina=tof.idOficina
			                                            ) tof
	                                            ON tof.idAduana=tsr.idAduana
                                            LEFT JOIN (SELECT SUM(tst.montoTotal) total, tst.idSubreferencia
												        FROM tSolicitudTransferencia tst
												        WHERE tst.idEstatusSolicitudTrans IN (3,2,15)
														and idSubreferencia is not null and idTipoMoneda=1
												        GROUP BY tst.idSubreferencia
												        ) tst 
                                                ON tst.idSubreferencia=tsr.idSubReferencia
											LEFT JOIN(SELECT CAST(SUM(tst.montoTotal*tst.montoTipoCambio) AS NUMERIC(36,2)) total, tst.idSubreferencia
														FROM tSolicitudTransferencia tst
														WHERE tst.idEstatusSolicitudTrans IN (3,2,15)
														and idSubreferencia is not null and idTipoMoneda=2
														GROUP BY tst.idSubreferencia) tstd 
                                                ON tstd.idSubreferencia=tsr.idSubReferencia
                                            LEFT JOIN (SELECT SUM(total) total, tf.idSubReferencia
			                                            FROM tServicioFactura tsf
			                                            INNER JOIN tFactura tf
				                                            ON tsf.idFactura=tf.idFactura
                                                        WHERE tf.idEstatusFactura NOT IN (13,20) and isnull(tf.iFCostoGeneral,0)!=1
                                                        AND tf.idCliente NOT IN (SELECT idCliente FROM tCliente 
									                                        WHERE rfc in(SELECT rfc FROM tComitente))
                                                        AND moneda='MXN'
			                                            GROUP BY tf.idSubReferencia
			                                            ) tf
	                                            ON tf.idSubReferencia=tsr.idSubReferencia
                                            LEFT JOIN (SELECT CAST(SUM(total*isnull(tf.tipoCambio," + fTipoCambio + @")) AS NUMERIC(36,2)) total, tf.idSubReferencia
		                                                FROM tServicioFactura tsf
		                                                INNER JOIN tFactura tf
			                                                ON tsf.idFactura=tf.idFactura
                                                        WHERE tf.idEstatusFactura NOT IN (13,20) and isnull(tf.iFCostoGeneral,0)!=1
                                                        AND tf.idCliente NOT IN (SELECT idCliente FROM tCliente 
							                                                WHERE rfc in(SELECT rfc FROM tComitente))
		                                                AND moneda='USD' 
		                                                GROUP BY tf.idSubReferencia
		                                                ) tfd
                                                ON tfd.idSubReferencia=tsr.idSubReferencia
                                            LEFT JOIN(SELECT SUM(total) total, tf.idSubReferencia
			                                            FROM tServicioFactura tsf
			                                            INNER JOIN tFactura tf
				                                            ON tsf.idFactura=tf.idFactura
                                                        WHERE tf.idEstatusFactura NOT IN (13,20) and isnull(tf.iFCostoGeneral,0)!=1
				                                        and tf.idCliente in(SELECT idCliente FROM tCliente 
									                                        WHERE rfc in(SELECT rfc FROM tComitente))
                                                        AND moneda='MXN'
			                                            GROUP BY tf.idSubReferencia) tfc
		                                        ON tfc.idSubReferencia=tsr.idSubReferencia
                                            LEFT JOIN(SELECT CAST(SUM(total*ISNULL(tf.tipoCambio," + fTipoCambio + @")) AS NUMERIC(36,2)) total, tf.idSubReferencia
		                                                FROM tServicioFactura tsf
		                                                INNER JOIN tFactura tf
			                                                ON tsf.idFactura=tf.idFactura
                                                        WHERE tf.idEstatusFactura NOT IN (13,20) and isnull(tf.iFCostoGeneral,0)!=1
		                                                and tf.idCliente in(SELECT idCliente FROM tCliente 
							                                                WHERE rfc in(SELECT rfc FROM tComitente))
		                                                AND moneda='USD'
		                                                GROUP BY tf.idSubReferencia) tfcd
                                                ON tfcd.idSubReferencia=tsr.idSubReferencia
                                            LEFT JOIN (SELECT SUM(Importe) total, ti.idSubReferenciaN
			                                            FROM tImpuesto ti
			                                            GROUP BY ti.idSubReferenciaN
			                                            ) ti
	                                            ON ti.idSubreferenciaN=tsr.idSubReferencia
                                            LEFT JOIN tAnticipo ta
	                                            ON ta.idSubreferencia=tsr.idSubReferencia
                                            LEFT JOIN tPlanta tpl
	                                            ON tpl.idPlanta=tsr.idPlanta
                                            LEFT JOIN cTipoMaterial tctm
                                                ON tctm.idTipoMaterial = tsra.idTipoMaterial
                                            INNER JOIN cEstatusReferencia ce 
	                                            ON ce.idEstatusReferencia=tsr.idEstatusReferencia
                                            WHERE tsr.idEstatusReferencia IN ( " + objReferencia.sEstatus + " ) AND tsr.idclientecontable =" +
                                    objFilaC.ItemArray[0].ToString() + " AND tsr.idAduana IN (" + objReferencia.sAduana + @")
                                            AND tsr.idTipoReferencia NOT IN (39,40,41,42,49)
                                            ORDER BY tsr.refOperativa";
                                }


                                objDatos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);

                            }
                            else
                            {

                                if (objReferencia.sEstatus == "" || objReferencia.sEstatus == null || objReferencia.sEstatus == "null")
                                {
                                    sQuery = @"SELECT
	                                         CONVERT(VARCHAR(10),tsr.fechaAlta,103) [Fecha Elaboración]
	                                        ,tc.rfc + ' - ' + tc.nomCliente [RFC - Cliente]
	                                        ,tsr.refOperativa [Referencia Operativa]
	                                        ,tsr.refAdministrativa [Referencia Administrativa]
	                                        ,tof.nombreOficina Oficina
	                                        ,CONVERT(money, ISNULL(tf.total,0)+ISNULL(tfd.total,0)) [Gastos Terceros]
                                            ,CONVERT(money, ISNULL(tfc.total,0)+ISNULL(tfcd.total,0)) [Costo]
	                                        ,CONVERT(money,ISNULL(ti.total,0)) [Imp. Aduanales]
                                            ,CONVERT(money,ISNULL(tst.total,0)+ISNULL(tstd.total,0)) [sGastosNoComprobados]
                                            ,CONVERT(money,ISNULL(tf.total,0) + ISNULL(ti.total,0)+ ISNULL(tst.total,0)+ISNULL(tstd.total,0)+ISNULL(tfc.total,0)+ISNULL(tfd.total,0)+ISNULL(tfcd.total,0)) [Suma de Gastos]
	                                        ,CONVERT(money, ISNULL(ta.monto,0)) Anticipo
	                                        ,CONVERT(money, (ISNULL(tf.total,0) + ISNULL(ti.total,0)+ ISNULL(tst.total,0)+ISNULL(tstd.total,0)+ISNULL(tfc.total,0)+ISNULL(tfd.total,0)+ISNULL(tfcd.total,0)) - ISNULL(ta.monto,0)) Total
	                                        ,RIGHT(YEAR(ISNULL(tp.fechaPago,tsr.fechaAlta)),2) + '-' + LEFT(tsr.aduana,2) + '-' + tsr.patente + '-' + tsr.pedimento Pedimento
	                                        ,CONVERT(VARCHAR(10),CONVERT(DATE,CASE WHEN tsr.aduana NOT IN ('430','160','810','510') 
											THEN ISNULL(tp.fechaPago,(SELECT TOP 1 ti.fechaPago FROM tImpuesto ti WHERE ti.idSubreferenciaN=tsr.idSubReferencia)) 
											ELSE CASE WHEN tsr.idTipoOperacion = 1 /*Importación*/ THEN ISNULL(tsra.fechaDespacho,'') ELSE 
											ISNULL(tp.fechaPago,(SELECT TOP 1 ti.fechaPago FROM tImpuesto ti WHERE ti.idSubreferenciaN=tsr.idSubReferencia)) END  END),103) [Fecha Importación]
                                            ,ISNULL(CONVERT(VARCHAR(10),tp.fechaETA,103),'') [Fecha Entrada]
	                                        ,ISNULL(tsra.nombre,'') Material
	                                        ,ISNULL(tpl.nomPlanta,'') Planta
	                                        ,tsr.nomEstatusReferencia Estatus
	                                        ,ISNULL(folioTransitorio,'') [Folio Transitorio]
                                            ,CONVERT(varchar(10),trcr.fechaCierre,103) [Cierre Operativo]
                                            ,ISNULL(cto.tipoOperacion,'') [Tipo Operacion]
                                            ,tsr.idEstatusReferencia
                                        FROM tSubReferencia tsr
                                        WITH (NOLOCK)
                                        INNER JOIN tCliente tc
	                                        ON tc.idCliente=tsr.idClienteContable
                                        LEFT JOIN cTipoOperacion cto
												ON cto.idTipoOperacion=tsr.idTipoOperacion
                                        LEFT JOIN tSubReferenciaAdicional tsra
	                                        ON tsra.idSubReferencia=tsr.idSubReferencia
                                        LEFT JOIN tRegistroCierreReferencia trcr
                                            ON trcr.idSubReferencia=tsr.idSubReferencia
                                        LEFT JOIN tPedimento tp
	                                        ON tp.idAduana=tsr.idAduana AND tp.idPatente = tsr.idPatente AND tp.pedimento=tsr.pedimento
                                        LEFT JOIN tFolioTransitorioSubReferencia tfts 
	                                        ON tfts.idSubreferencia=tsr.idSubreferencia
                                        LEFT JOIN tFolioTransitorio tft 
	                                        ON tft.idFolioTransitorio = tfts.idFolioTransitorio
                                        LEFT JOIN (SELECT tof.nombreOficina,tof.idAduana 
			                                        FROM tOficina tof
			                                        ) tof
	                                        ON tof.idAduana=tsr.idAduana
                                        LEFT JOIN (SELECT SUM(tst.montoTotal) total, tst.idSubreferencia
												        FROM tSolicitudTransferencia tst
												        WHERE tst.idEstatusSolicitudTrans IN (3,2,15)
														and idSubreferencia is not null and idTipoMoneda=1
												        GROUP BY tst.idSubreferencia
												        ) tst 
                                                ON tst.idSubreferencia=tsr.idSubReferencia
											LEFT JOIN(SELECT CAST(SUM(tst.montoTotal*tst.montoTipoCambio) AS NUMERIC(36,2)) total, tst.idSubreferencia
														FROM tSolicitudTransferencia tst
														WHERE tst.idEstatusSolicitudTrans IN (3,2,15)
														and idSubreferencia is not null and idTipoMoneda=2
														GROUP BY tst.idSubreferencia) tstd 
                                                ON tstd.idSubreferencia=tsr.idSubReferencia
                                        LEFT JOIN (SELECT SUM(total) total, tf.idSubReferencia
			                                        FROM tServicioFactura tsf
			                                        INNER JOIN tFactura tf
				                                        ON tsf.idFactura=tf.idFactura
                                                    WHERE tf.idEstatusFactura NOT IN (13,20)
                                                    AND tf.idCliente NOT IN (SELECT idCliente FROM tCliente 
									                                        WHERE rfc in(SELECT rfc FROM tComitente))
                                                    AND moneda='MXN'
			                                        GROUP BY tf.idSubReferencia
			                                        ) tf
	                                        ON tf.idSubReferencia=tsr.idSubReferencia
                                        LEFT JOIN (SELECT CAST(SUM(total*isnull(tf.tipoCambio," + fTipoCambio + @")) AS NUMERIC(36,2)) total, tf.idSubReferencia
		                                                FROM tServicioFactura tsf
		                                                INNER JOIN tFactura tf
			                                                ON tsf.idFactura=tf.idFactura
                                                        WHERE tf.idEstatusFactura NOT IN (13,20)
                                                        AND tf.idCliente NOT IN (SELECT idCliente FROM tCliente 
							                                                WHERE rfc in(SELECT rfc FROM tComitente))
		                                                AND moneda='USD' 
		                                                GROUP BY tf.idSubReferencia
		                                                ) tfd
                                                ON tfd.idSubReferencia=tsr.idSubReferencia
                                        LEFT JOIN(SELECT SUM(total) total, tf.idSubReferencia
			                                            FROM tServicioFactura tsf
			                                            INNER JOIN tFactura tf
				                                            ON tsf.idFactura=tf.idFactura
                                                        WHERE tf.idEstatusFactura NOT IN (13,20)
				                                        and tf.idCliente in(SELECT idCliente FROM tCliente 
									                                        WHERE rfc in(SELECT rfc FROM tComitente))
                                                        AND moneda='MXN'
			                                            GROUP BY tf.idSubReferencia) tfc
		                                        ON tfc.idSubReferencia=tsr.idSubReferencia
                                        LEFT JOIN(SELECT CAST(SUM(total*ISNULL(tf.tipoCambio," + fTipoCambio + @")) AS NUMERIC(36,2)) total, tf.idSubReferencia
		                                                FROM tServicioFactura tsf
		                                                INNER JOIN tFactura tf
			                                                ON tsf.idFactura=tf.idFactura
                                                        WHERE tf.idEstatusFactura NOT IN (13,20)
		                                                and tf.idCliente in(SELECT idCliente FROM tCliente 
							                                                WHERE rfc in(SELECT rfc FROM tComitente))
		                                                AND moneda='USD'
		                                                GROUP BY tf.idSubReferencia) tfcd
                                                ON tfcd.idSubReferencia=tsr.idSubReferencia
                                        LEFT JOIN (SELECT SUM(Importe) total, ti.idSubReferenciaN
			                                        FROM tImpuesto ti
			                                        GROUP BY ti.idSubReferenciaN
			                                        ) ti
	                                        ON ti.idSubreferenciaN=tsr.idSubReferencia
                                        LEFT JOIN tAnticipo ta
	                                        ON ta.idSubreferencia=tsr.idSubReferencia
                                        LEFT JOIN tPlanta tpl
	                                        ON tpl.idPlanta=tsr.idPlanta
                                    where tsr.idEstatusReferencia in (2,9,5,8,11,10,14,7,4,3,15) and tsr.idclientecontable = " +
                                    objFilaC.ItemArray[0].ToString() + @" AND tsr.idAduana in (" + objReferencia.sAduana + @")
                                        AND tsr.idTipoReferencia NOT IN (39,40,41,42,49)
                                    ORDER BY tsr.refOperativa";
                                }
                                else
                                {
                                    sQuery = @"SELECT
	                                         CONVERT(VARCHAR(10),tsr.fechaAlta,103) [Fecha Elaboración]
	                                        ,tc.rfc + ' - ' + tc.nomCliente [RFC - Cliente]
	                                        ,tsr.refOperativa [Referencia Operativa]
	                                        ,tsr.refAdministrativa [Referencia Administrativa]
	                                        ,tof.nombreOficina Oficina
	                                        ,CONVERT(money, ISNULL(tf.total,0)+ISNULL(tfd.total,0)) [Gastos Terceros]
                                            ,CONVERT(money, ISNULL(tfc.total,0)+ISNULL(tfcd.total,0)) [Costo]
	                                        ,CONVERT(money,ISNULL(ti.total,0)) [Imp. Aduanales]
                                            ,CONVERT(money,ISNULL(tst.total,0)+ISNULL(tstd.total,0)) [sGastosNoComprobados]
                                            ,CONVERT(money,ISNULL(tf.total,0) + ISNULL(ti.total,0)+ ISNULL(tst.total,0)+ISNULL(tstd.total,0)+ISNULL(tfc.total,0)+ISNULL(tfd.total,0)+ISNULL(tfcd.total,0)) [Suma de Gastos]
	                                        ,CONVERT(money, ISNULL(ta.monto,0)) Anticipo
	                                        ,CONVERT(money, (ISNULL(tf.total,0) + ISNULL(ti.total,0)+ ISNULL(tst.total,0)+ISNULL(tstd.total,0)+ISNULL(tfc.total,0)+ISNULL(tfd.total,0)+ISNULL(tfcd.total,0)) - ISNULL(ta.monto,0)) Total
	                                        ,RIGHT(YEAR(ISNULL(tp.fechaPago,tsr.fechaAlta)),2) + '-' + LEFT(tsr.aduana,2) + '-' + tsr.patente + '-' + tsr.pedimento Pedimento
	                                        ,CONVERT(VARCHAR(10),CONVERT(DATE,CASE WHEN tsr.aduana NOT IN ('430','160','810','510') 
											THEN ISNULL(tp.fechaPago,(SELECT TOP 1 ti.fechaPago FROM tImpuesto ti WHERE ti.idSubreferenciaN=tsr.idSubReferencia)) 
											ELSE CASE WHEN tsr.idTipoOperacion = 1 /*Importación*/ THEN ISNULL(tsra.fechaDespacho,'') ELSE 
											ISNULL(tp.fechaPago,(SELECT TOP 1 ti.fechaPago FROM tImpuesto ti WHERE ti.idSubreferenciaN=tsr.idSubReferencia)) END  END),103) [Fecha Importación]
                                            ,ISNULL(CONVERT(VARCHAR(10),tp.fechaETA,103),'') [Fecha Entrada]
	                                        ,ISNULL(tsra.nombre,'') Material
	                                        ,ISNULL(tpl.nomPlanta,'') Planta
	                                        ,tsr.nomEstatusReferencia Estatus
	                                        ,ISNULL(folioTransitorio,'') [Folio Transitorio]
                                            ,CONVERT(varchar(10),trcr.fechaCierre,103) [Cierre Operativo]
                                            ,ISNULL(cto.tipoOperacion,'') [Tipo Operacion]
                                            ,tsr.idEstatusReferencia
                                        FROM tSubReferencia tsr
                                        WITH (NOLOCK)
                                        INNER JOIN tCliente tc
	                                        ON tc.idCliente=tsr.idClienteContable
                                        LEFT JOIN cTipoOperacion cto
												ON cto.idTipoOperacion=tsr.idTipoOperacion
                                        LEFT JOIN tSubReferenciaAdicional tsra
	                                        ON tsra.idSubReferencia=tsr.idSubReferencia
                                        LEFT JOIN tRegistroCierreReferencia trcr
                                            ON trcr.idSubReferencia=tsr.idSubReferencia
                                        INNER JOIN tPedimento tp
	                                        ON tp.idAduana=tsr.idAduana AND tp.idPatente = tsr.idPatente AND tp.pedimento=tsr.pedimento
                                        LEFT JOIN tFolioTransitorioSubReferencia tfts 
	                                        ON tfts.idSubreferencia=tsr.idSubreferencia
                                        LEFT JOIN tFolioTransitorio tft 
	                                        ON tft.idFolioTransitorio = tfts.idFolioTransitorio
                                        LEFT JOIN (SELECT tof.nombreOficina,tof.idAduana 
			                                        FROM tOficina tof 
			                                        ) tof
	                                        ON tof.idAduana=tsr.idAduana
                                        LEFT JOIN (SELECT SUM(tst.montoTotal) total, tst.idSubreferencia
												        FROM tSolicitudTransferencia tst
												        WHERE tst.idEstatusSolicitudTrans IN (3,2,15)
														and idSubreferencia is not null and idTipoMoneda=1
												        GROUP BY tst.idSubreferencia
												        ) tst 
                                                ON tst.idSubreferencia=tsr.idSubReferencia
											LEFT JOIN(SELECT CAST(SUM(tst.montoTotal*tst.montoTipoCambio) AS NUMERIC(36,2)) total, tst.idSubreferencia
														FROM tSolicitudTransferencia tst
														WHERE tst.idEstatusSolicitudTrans IN (3,2,15)
														and idSubreferencia is not null and idTipoMoneda=2
														GROUP BY tst.idSubreferencia) tstd 
                                                ON tstd.idSubreferencia=tsr.idSubReferencia
                                        LEFT JOIN (SELECT SUM(total) total, tf.idSubReferencia
			                                        FROM tServicioFactura tsf
			                                        INNER JOIN tFactura tf
				                                        ON tsf.idFactura=tf.idFactura
                                                    WHERE tf.idEstatusFactura NOT IN (13,20)
                                                    AND tf.idCliente NOT IN (SELECT idCliente FROM tCliente 
									                                        WHERE rfc in(SELECT rfc FROM tComitente))
                                                    AND moneda='MXN'
			                                        GROUP BY tf.idSubReferencia
			                                        ) tf
	                                        ON tf.idSubReferencia=tsr.idSubReferencia
                                        LEFT JOIN (SELECT CAST(SUM(total*isnull(tf.tipoCambio," + fTipoCambio + @")) AS NUMERIC(36,2)) total, tf.idSubReferencia
		                                                FROM tServicioFactura tsf
		                                                INNER JOIN tFactura tf
			                                                ON tsf.idFactura=tf.idFactura
                                                        WHERE tf.idEstatusFactura NOT IN (13,20)
                                                        AND tf.idCliente NOT IN (SELECT idCliente FROM tCliente 
							                                                WHERE rfc in(SELECT rfc FROM tComitente))
		                                                AND moneda='USD' 
		                                                GROUP BY tf.idSubReferencia
		                                                ) tfd
                                                ON tfd.idSubReferencia=tsr.idSubReferencia
                                        LEFT JOIN(SELECT SUM(total) total, tf.idSubReferencia
			                                            FROM tServicioFactura tsf
			                                            INNER JOIN tFactura tf
				                                            ON tsf.idFactura=tf.idFactura
                                                        WHERE tf.idEstatusFactura NOT IN (13,20)
				                                        and tf.idCliente in(SELECT idCliente FROM tCliente 
									                                        WHERE rfc in(SELECT rfc FROM tComitente))
                                                        AND moneda='MXN'
			                                            GROUP BY tf.idSubReferencia) tfc
		                                        ON tfc.idSubReferencia=tsr.idSubReferencia
                                        LEFT JOIN(SELECT CAST(SUM(total*ISNULL(tf.tipoCambio," + fTipoCambio + @")) AS NUMERIC(36,2)) total, tf.idSubReferencia
		                                                FROM tServicioFactura tsf
		                                                INNER JOIN tFactura tf
			                                                ON tsf.idFactura=tf.idFactura
                                                        WHERE tf.idEstatusFactura NOT IN (13,20)
		                                                and tf.idCliente in(SELECT idCliente FROM tCliente 
							                                                WHERE rfc in(SELECT rfc FROM tComitente))
		                                                AND moneda='USD'
		                                                GROUP BY tf.idSubReferencia) tfcd
                                                ON tfcd.idSubReferencia=tsr.idSubReferencia
                                        LEFT JOIN (SELECT SUM(Importe) total, ti.idSubReferenciaN
			                                        FROM tImpuesto ti
			                                        GROUP BY ti.idSubReferenciaN
			                                        ) ti
	                                        ON ti.idSubreferenciaN=tsr.idSubReferencia
                                        LEFT JOIN tAnticipo ta
	                                        ON ta.idSubreferencia=tsr.idSubReferencia
                                        LEFT JOIN tPlanta tpl
	                                        ON tpl.idPlanta=tsr.idPlanta
                                        WHERE tsr.idEstatusReferencia IN ( " + objReferencia.sEstatus + " ) AND tsr.idclientecontable =" +
                                    objFilaC.ItemArray[0].ToString() + " AND tsr.idAduana IN (" + objReferencia.sAduana + @")
                                        AND tsr.idTipoReferencia NOT IN (39,40,41,42,49)
                                        ORDER BY tsr.refOperativa";
                                }

                                Conexion_Consulta objConexion_Consulta = new Conexion_Consulta();
                                // Coloca datos de consulta en Datatable.
                                objDatos = objConexion_Consulta.ejecutarConsultaRegistroMultiplesData(sQuery);
                            }

                            // Se obtiene el número de filas que contiene el datable
                            numFilas = objDatos.Rows.Count;

                            string sValor = "";

                            if (numFilas > 0)
                            {
                                // Llena excel con la información de la vista.
                                foreach (DataRow objFila in objDatos.Rows)
                                {
                                    iColumna = 1;
                                    //iContador = 0;
                                    foreach (DataColumn objColumn in objDatos.Columns)
                                    {
                                        if (iColumna != 23)
                                        {
                                            if (iColumna == 15 || iColumna == 16)
                                            {
                                                string sfecha = objFila[objColumn.ToString()].ToString() == "01/01/1900 12:00:00 a. m" ? "" : objFila[objColumn.ToString()].ToString();
                                                if (sfecha.Length > 9)
                                                    try { sfecha = sfecha.Substring(0, 10) == "01/01/1900" ? "" : sfecha.Substring(0, 10); } catch { sfecha = ""; }
                                                objHojaReporte.Cells[iFila, iColumna].Value = sfecha;
                                            }
                                            else if (iColumna == 6 || iColumna == 7 || iColumna == 8 || iColumna == 9 || iColumna == 10 || iColumna == 11 || iColumna == 12)
                                            {
                                                try { objHojaReporte.Cells[iFila, iColumna].Value = float.Parse(objFila[objColumn.ToString()].ToString()); }
                                                catch { objHojaReporte.Cells[iFila, iColumna].Value = objFila[objColumn.ToString()].ToString(); };
                                                objHojaReporte.Cells[iFila, iColumna].Style.Numberformat.Format = "$#,##0.00";
                                            }
                                            else if (iColumna == 4)
                                            {
                                                objHojaReporte.Cells[iFila, iColumna].Value = objFila[objColumn.ToString()].ToString();
                                            }
                                            else
                                            {
                                                try { objHojaReporte.Cells[iFila, iColumna].Value = objFila[objColumn.ToString()].ToString(); }
                                                catch { objHojaReporte.Cells[iFila, iColumna].Value = objFila[objColumn.ToString()].ToString(); };
                                            }
                                            objHojaReporte.Cells[iFila, iColumna].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                            
                                            // Se incrementan columnas.                                
                                            iColumna++;
                                            iTotal++;
                                        }
                                        else
                                        {
                                            Color objColorCelda = Color.Transparent;
                                            string cadena = objFila[objColumn.ToString()].ToString();
                                            int iEstatus = int.Parse(objFila[objColumn.ToString()].ToString());
                                            switch (iEstatus)
                                            {
                                                case 2:
                                                    objColorCelda = Color.Red;
                                                    //objHojaReporte.Cells[iFila, 2].Style.Font.Color.SetColor(Color.White);
                                                    break;
                                                case 9:
                                                    objColorCelda = System.Drawing.ColorTranslator.FromHtml("#00B0F0");
                                                    break;
                                                case 5:
                                                    objColorCelda = System.Drawing.ColorTranslator.FromHtml("#ED7D31");
                                                    break;
                                                case 8:
                                                    objColorCelda = System.Drawing.ColorTranslator.FromHtml("#203764");
                                                    //objHojaReporte.Cells[iFila, 2].Style.Font.Color.SetColor(Color.White);
                                                    break;
                                                case 11:
                                                    objColorCelda = System.Drawing.ColorTranslator.FromHtml("#006600");
                                                    //objHojaReporte.Cells[iFila, 2].Style.Font.Color.SetColor(Color.White);
                                                    break;
                                                case 10:
                                                    objColorCelda = System.Drawing.ColorTranslator.FromHtml("#A50021");
                                                    //objHojaReporte.Cells[iFila, 2].Style.Font.Color.SetColor(Color.White);
                                                    break;
                                                case 14:
                                                    objColorCelda = System.Drawing.ColorTranslator.FromHtml("#203764");
                                                    //objHojaReporte.Cells[iFila, 2].Style.Font.Color.SetColor(Color.White);
                                                    break;
                                                case 7:
                                                    objColorCelda = Color.Yellow;
                                                    //objHojaReporte.Cells[iFila, 2].Style.Font.Color.SetColor(Color.White);
                                                    break;
                                                case 4:
                                                    objColorCelda = System.Drawing.ColorTranslator.FromHtml("#92D050");
                                                    break;
                                                case 3:
                                                    objColorCelda = System.Drawing.ColorTranslator.FromHtml("#7030A0");
                                                    //objHojaReporte.Cells[iFila, 2].Style.Font.Color.SetColor(Color.White);
                                                    break;
                                                case 15:
                                                    objColorCelda = System.Drawing.ColorTranslator.FromHtml("#E95781");
                                                    //objHojaReporte.Cells[iFila, 2].Style.Font.Color.SetColor(Color.White);
                                                    break;
                                            }
                                            //objHojaReporte.Cells[iFila, 3].Style.Fill.PatternType = ExcelFillStyle.DarkDown;
                                            //objHojaReporte.Cells[iFila, 3].Style.Fill.BackgroundColor.SetColor(objColorCelda);
                                        }
                                    }
                                    iFila++;
                                }
                                objHojaReporte.Cells[iFila, 5].Value = "Subtotal: ";
                                objHojaReporte.Cells[iFila, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                                objHojaReporte.Cells[iFila, 5].Style.Font.Bold = true;

                                sSumas = sSumas + "{Fila}" + iFila + ",";

                                #region Suma Total Gastos Terceros
                                objHojaReporte.Cells[iFila, 6].Formula = "SUM(F" + (iFilaC + 1) + ":F" + (iFila - 1) + ")";
                                objHojaReporte.Cells[iFila, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                                objHojaReporte.Cells[iFila, 6].Style.Numberformat.Format = "$#,##0.00";
                                objHojaReporte.Cells[iFila, 6].Style.Font.Bold = true;
                                #endregion

                                #region Suma Total Gastos Costo
                                objHojaReporte.Cells[iFila, 7].Formula = "SUM(G" + (iFilaC + 1) + ":G" + (iFila - 1) + ")";
                                objHojaReporte.Cells[iFila, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                                objHojaReporte.Cells[iFila, 7].Style.Numberformat.Format = "$#,##0.00";
                                objHojaReporte.Cells[iFila, 7].Style.Font.Bold = true;
                                #endregion

                                #region Suma Total Impuestos
                                objHojaReporte.Cells[iFila, 8].Formula = "SUM(H" + (iFilaC + 1) + ":H" + (iFila - 1) + ")";
                                objHojaReporte.Cells[iFila, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                                objHojaReporte.Cells[iFila, 8].Style.Numberformat.Format = "$#,##0.00";
                                objHojaReporte.Cells[iFila, 8].Style.Font.Bold = true;
                                #endregion

                                #region Suma Total Gastos No comprobados
                                objHojaReporte.Cells[iFila, 9].Formula = "SUM(I" + (iFilaC + 1) + ":I" + (iFila - 1) + ")";
                                objHojaReporte.Cells[iFila, 9].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                                objHojaReporte.Cells[iFila, 9].Style.Numberformat.Format = "$#,##0.00";
                                objHojaReporte.Cells[iFila, 9].Style.Font.Bold = true;
                                #endregion

                                #region Suma Total Suma de Gastos
                                objHojaReporte.Cells[iFila, 10].Formula = "SUM(J" + (iFilaC + 1) + ":J" + (iFila - 1) + ")";
                                objHojaReporte.Cells[iFila, 10].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                                objHojaReporte.Cells[iFila, 10].Style.Numberformat.Format = "$#,##0.00";
                                objHojaReporte.Cells[iFila, 10].Style.Font.Bold = true;
                                #endregion

                                #region Suma Total Anticipos
                                objHojaReporte.Cells[iFila, 11].Formula = "SUM(K" + (iFilaC + 1) + ":K" + (iFila - 1) + ")";
                                objHojaReporte.Cells[iFila, 11].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                                objHojaReporte.Cells[iFila, 11].Style.Numberformat.Format = "$#,##0.00";
                                objHojaReporte.Cells[iFila, 11].Style.Font.Bold = true;
                                #endregion

                                #region Suma Total Totales
                                objHojaReporte.Cells[iFila, 12].Formula = "SUM(L" + (iFilaC + 1) + ":L" + (iFila - 1) + ")";
                                objHojaReporte.Cells[iFila, 12].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                                objHojaReporte.Cells[iFila, 12].Style.Numberformat.Format = "$#,##0.00";
                                objHojaReporte.Cells[iFila, 12].Style.Font.Bold = true;
                                #endregion

                                iFilaC = iFila + 1;
                                iFila = iFilaC + 1;


                            }
                            else
                            {
                                objHojaReporte.Cells[iFila, 1].Value = "SIN REFERENCIAS";
                                iFilaC = iFila + 1;
                                iFila = iFilaC + 1;
                            }
                            iContRef += numFilas;
                        }
                        objHojaReporte.Cells[iFilaC + 1, 13].Value = iContRef + " Referencias";
                        objHojaReporte.Cells[iFilaC + 1, 13].Style.Font.Bold = true;

                        objHojaReporte.Cells[iFilaC + 2, 5].Value = "Gran Total: ";
                        objHojaReporte.Cells[iFilaC + 2, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        objHojaReporte.Cells[iFilaC + 2, 5].Style.Font.Bold = true;

                        #region Suma Total Gastos Terceros            
                        objHojaReporte.Cells[iFilaC + 2, 6].Formula = "SUM(" + sSumas.TrimEnd(',').Replace("{Fila}", "F") + ")";
                        objHojaReporte.Cells[iFilaC + 2, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        objHojaReporte.Cells[iFilaC + 2, 6].Style.Numberformat.Format = "$#,##0.00";
                        objHojaReporte.Cells[iFilaC + 2, 6].Style.Font.Bold = true;
                        #endregion

                        #region Suma Total Gastos Costo          
                        objHojaReporte.Cells[iFilaC + 2, 7].Formula = "SUM(" + sSumas.TrimEnd(',').Replace("{Fila}", "G") + ")";
                        objHojaReporte.Cells[iFilaC + 2, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        objHojaReporte.Cells[iFilaC + 2, 7].Style.Numberformat.Format = "$#,##0.00";
                        objHojaReporte.Cells[iFilaC + 2, 7].Style.Font.Bold = true;
                        #endregion

                        #region Suma Total Impuestos
                        objHojaReporte.Cells[iFilaC + 2, 8].Formula = "SUM(" + sSumas.TrimEnd(',').Replace("{Fila}", "H") + ")";
                        objHojaReporte.Cells[iFilaC + 2, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        objHojaReporte.Cells[iFilaC + 2, 8].Style.Numberformat.Format = "$#,##0.00";
                        objHojaReporte.Cells[iFilaC + 2, 8].Style.Font.Bold = true;
                        #endregion

                        #region Suma Total Gastos No comprobados
                        objHojaReporte.Cells[iFilaC + 2, 9].Formula = "SUM(" + sSumas.TrimEnd(',').Replace("{Fila}", "I") + ")";
                        objHojaReporte.Cells[iFilaC + 2, 9].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        objHojaReporte.Cells[iFilaC + 2, 9].Style.Numberformat.Format = "$#,##0.00";
                        objHojaReporte.Cells[iFilaC + 2, 9].Style.Font.Bold = true;
                        #endregion

                        #region Suma Total Suma de Gastos
                        objHojaReporte.Cells[iFilaC + 2, 10].Formula = "SUM(" + sSumas.TrimEnd(',').Replace("{Fila}", "J") + ")";
                        objHojaReporte.Cells[iFilaC + 2, 10].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        objHojaReporte.Cells[iFilaC + 2, 10].Style.Numberformat.Format = "$#,##0.00";
                        objHojaReporte.Cells[iFilaC + 2, 10].Style.Font.Bold = true;
                        #endregion

                        #region Suma Total Anticipos
                        objHojaReporte.Cells[iFilaC + 2, 11].Formula = "SUM(" + sSumas.Replace("{Fila}", "K") + ")";
                        objHojaReporte.Cells[iFilaC + 2, 11].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        objHojaReporte.Cells[iFilaC + 2, 11].Style.Numberformat.Format = "$#,##0.00";
                        objHojaReporte.Cells[iFilaC + 2, 11].Style.Font.Bold = true;
                        #endregion

                        #region Suma Total Totales
                        objHojaReporte.Cells[iFilaC + 2, 12].Formula = "SUM(" + sSumas.TrimEnd(',').Replace("{Fila}", "L") + ")";
                        objHojaReporte.Cells[iFilaC + 2, 12].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        objHojaReporte.Cells[iFilaC + 2, 12].Style.Numberformat.Format = "$#,##0.00";
                        objHojaReporte.Cells[iFilaC + 2, 12].Style.Font.Bold = true;
                        #endregion

                        objReferencia.iIdClienteContable = 0;
                        objReferencia.iResultado = 1;
                        objReferencia.sMensaje = "Reporte generado con éxito";
                        if (!fn_EsTerrestre(objReferencia))
                            objReferencia.fn_GeneraReporteDG(objReferencia);
                    }
                    else
                    {
                        objReferencia.iResultado = 0;
                        objReferencia.sMensaje = "No existen referencias para consultar";
                    }
                    break;
                default://Movimiento de una referencia sin facturar y con impuestos
                    sQuery = "select distinct(tsr.idclienteoperativo),(select rfc+' - '+nomCliente from tCliente where idCliente=tsr.idclienteoperativo) " +
                        "from tSubReferencia tsr where tsr.refOperativa='" + objReferencia.sNoReferenciaOpe + "'";
                    lstResCliente = objConexion.ejecutarConsultaRegistroMultiples(sQuery);

                    if (bDemo)
                    {
                        sQuery = @"SELECT
	                             tsr.refOperativa Referencia
	                            ,'' [Póliza]
	                            ,CONVERT(VARCHAR(10),tsr.fechaAlta,103) Fecha
	                            ,cs.cveSunServicio [No. Cuenta]
	                            ,cs.descripcion [Descripción Cuenta]
	                            , '[ '+ tf.noFactura + ' | '+CONVERT(VARCHAR(10),tf.fechaFactura,103)+' | '+tf.UUID+' | TRASPASO DE NADSI A SS ]' [Descripción Poliza]
	                            ,(SELECT TOP 1 ISNULL(NUM_STREAM_CODE,ISNULL(folioAnulacion,'')) FROM tFacturaDirectaCompras_ION WHERE idFactura=tf.idFactura) Documento
	                            ,'$ '+CONVERT(VARCHAR(MAX),CONVERT(MONEY,tsf.total)) [Débito]
	                            ,'$ 0' [Crédito]
                            FROM tSubReferencia tsr 
                            INNER JOIN tFactura tf 
	                            ON tsr.idSubReferencia=tf.idSubReferencia 
                            INNER JOIN tServicioFactura tsf
	                            ON tsf.idFactura=tf.idFactura
                            INNER JOIN tProvServicioConcepto tpsc
	                            ON tpsc.idProvServicioConcepto = tsf.idProvServicioConcepto
                            INNER JOIN cServicio cs
	                            ON cs.idServicio = tpsc.idServicio
                            WHERE refOperativa='" + objReferencia.sNoReferenciaOpe + "'" +
                        " union " +
                        "select tsbr.refoperativa Referencia,'' Poliza,CONVERT(VARCHAR(10),tim.fechaPago,103) Fecha, " +
                        "case when (select SC.cveSunServicio from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tsc.idServicioContribucion = tim.idServicioContribucion )) is null " +
                        "then CASE WHEN (select SC.cveSunServicio from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tIm.idServicio and tSC.idClientePrimario = tsbr.idClienteOperativo and tSC.idClienteSecundario = tsbr.idclienteoperativo )) is null " +
                        "then (select SC.cveSunServicio from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tIm.idServicio and tSC.idClientePrimario is null and tSC.idClienteSecundario is null )) " +
                        "else (select SC.cveSunServicio from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tIm.idServicio and tSC.idClientePrimario = tsbr.idClienteOperativo and tSC.idClienteSecundario = tsbr.idclienteoperativo )) " +
                        "end else (select SC.cveSunServicio from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tsc.idServicioContribucion = tim.idServicioContribucion )) " +
                        "end AS [No. Cuenta], " +
                        "case when (select SC.descripcion from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tsc.idServicioContribucion = tim.idServicioContribucion )) is null " +
                        "then CASE WHEN (select SC.descripcion from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tIm.idServicio and tSC.idClientePrimario = tsbr.idClienteOperativo and tSC.idClienteSecundario = tsbr.idclienteoperativo )) is null " +
                        "then (select SC.descripcion from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tIm.idServicio and tSC.idClientePrimario is null and tSC.idClienteSecundario is null )) else (select SC.descripcion from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tIm.idServicio and tSC.idClientePrimario = tsbr.idClienteOperativo and tSC.idClienteSecundario = tsbr.idclienteoperativo )) " +
                        "end else (select SC.descripcion from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tsc.idServicioContribucion = tim.idServicioContribucion )) " +
                        "end AS [Descripción Cuenta], " +
                        "(select CASE WHEN pedimento is null THEN '' ELSE '[ '+ RIGHT(YEAR(fechaAlta),2)+'-'+(select LEFT(aduana,2) from cAduana where idAduana=tsbr.idAduana)+'-'+ " +
                        "(select patente from cPatente where idPatente=tp.idPatente)+'-'+tp.pedimento + ' | ' + CONVERT(varchar(max),tp.fechaPago,103) + ' | TRASPASO DE NADSI A SS ]' END " +
                        "from tPedimento tp where tp.idaduana = tsbr.idaduana and tp.pedimento = tsbr.pedimento and tp.idpatente=tsbr.idpatente) [Descripción Poliza], " +
                        "'' Documento, " +
                        "'$ ' + CONVERT(VARCHAR(100), convert(money,tim.importe ), 1) Débito, '$ 0' Crédito from tImpuesto tim INNER JOIN  tSubReferencia tsbr ON  tsbr.idSubReferencia = tim.idSubreferencia " +
                        "WHERE tsbr.refOperativa = '" + objReferencia.sNoReferenciaOpe + "' and tim.idSubreferenciaN is not null union " +
                        "select (select refOperativa from tSubReferencia where idSubreferencia=tA.idSubreferencia) as Referencia, " +
                        "'' Póliza,CONVERT(VARCHAR(10),tA.fechaAnticipo,103) as  Fecha, " +
                        "'' [No. Cuenta], " +
                        "'' [Descripción Cuenta], " +
                        "'[ Anticipo | '+(select nomCliente from tCliente where idCliente=(select tsr.idclienteoperativo from tSubReferencia tsr where tsr.idSubReferencia=tA.idSubreferencia)) + " +
                        "' | '+CONVERT(varchar(max),tA.fechaAnticipo,103)+' ] ' [Descripción Póliza], " +
                        "'' [Documento], " +
                        "'$ 0' Debe, " +
                        "'$ ' +  CONVERT(varchar, CAST(tA.monto as money), 1) as Haber " +
                        "from tAnticipo tA where (select refOperativa from tSubReferencia where idSubreferencia=tA.idSubreferencia) = '" + objReferencia.sNoReferenciaOpe + "' union " +
                        "SELECT tsr.refOperativa Referencia, " +
                        "'' Póliza, " +
                        "convert(varchar(10),tnc.fechaNotaCredito,103) Fecha, " +
                        "(SELECT cs.cveSunServicio FROM cServicio cs WHERE cs.idServicio=(SELECT tpsc.idServicio FROM tProvServicioConcepto tpsc " +
                        "WHERE tpsc.idProvServicioConcepto=tsf.idProvServicioConcepto)) AS [No. Cuenta], " +
                        "(SELECT cs.descripcion FROM cServicio cs WHERE cs.idServicio=(SELECT tpsc.idServicio FROM tProvServicioConcepto tpsc " +
                        "WHERE tpsc.idProvServicioConcepto=tsf.idProvServicioConcepto)) AS [Descripción Cuenta], " +
                        "'[ '+ tf.noFactura + ' | '+CONVERT(VARCHAR(10),tf.fechaFactura,103)+' | '+tf.UUID+' ] TRASPASO DE NADSI A SS ]' [Descripción Póliza], " +
                        "'' Documento, " +
                        "'$ 0' Debe, " +
                        "'$ '+CONVERT(VARCHAR(MAX),CONVERT(MONEY,tsf.total)) AS HABER " +
                        "FROM tServicioNotaCredito tsf " +
                        "INNER JOIN tNotaCredito tnc on tsf.idNotaCredito = tnc.idNotaCredito " +
                        "INNER JOIN tNotaCreditoFactura tncf on tncf.idNotaCredito=tnc.idNotaCredito " +
                        "INNER JOIN tFactura tf on tf.idFactura=tncf.idFactura " +
                        "INNER JOIN tSubReferencia tsr on tsr.idSubReferencia=tnc.idSubReferencia WHERE tsr.refOperativa='" + objReferencia.sNoReferenciaOpe + "' ";

                        // Coloca datos de consulta en Datatable
                        objDatos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
                    }
                    else
                    {

                        sQuery = @"SELECT
	                             tsr.refOperativa Referencia
	                            ,'' [Póliza]
	                            ,CONVERT(VARCHAR(10),tsr.fechaAlta,103) Fecha
	                            ,tpsc.cveSunServicio [No. Cuenta]
	                            ,tpsc.descripcion [Descripción Cuenta]
	                            , '[ '+ tf.noFactura + ' | '+CONVERT(VARCHAR(10),tf.fechaFactura,103)+' | '+tf.UUID+' | TRASPASO DE NADSI A SS ]' [Descripción Poliza]
	                            ,(SELECT TOP 1 ISNULL(NUM_STREAM_CODE,ISNULL(folioAnulacion,'')) FROM tFacturaDirectaCompras_ION WHERE idFactura=tf.idFactura) Documento
	                            ,'$ '+CONVERT(VARCHAR(MAX),CONVERT(MONEY,tsf.total)) [Débito]
	                            ,'$ 0' [Crédito]
                            FROM tSubReferencia tsr 
                            INNER JOIN tFactura tf 
	                            ON tsr.idSubReferencia=tf.idSubReferencia 
                            INNER JOIN tServicioFactura tsf
	                            ON tsf.idFactura=tf.idFactura
                            INNER JOIN tProvServicioConcepto tpsc
	                            ON tpsc.idProvServicioConcepto = tsf.idProvServicioConcepto
                            WHERE refOperativa= '" + objReferencia.sNoReferenciaOpe + "'" +
                        "union " +
                        "select tsbr.refoperativa Referencia,'' Poliza,CONVERT(VARCHAR(10),tim.fechaPago,103) Fecha, " +
                        "case when (select tpsc.cveSunServicio from tProvServicioConcepto tpsc where tpsc.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tsc.idServicioContribucion = tim.idServicioContribucion )) is null " +
                        "then CASE WHEN (select tpsc.cveSunServicio from tProvServicioConcepto tpsc where tpsc.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tIm.idServicio and tSC.idClientePrimario = tsbr.idClienteOperativo and tSC.idClienteSecundario = tsbr.idclienteoperativo )) is null " +
                        "then (select tpsc.cveSunServicio from tProvServicioConcepto tpsc where tpsc.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tIm.idServicio and tSC.idClientePrimario is null and tSC.idClienteSecundario is null )) " +
                        "else (select tpsc.cveSunServicio from tProvServicioConcepto tpsc where tpsc.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tIm.idServicio and tSC.idClientePrimario = tsbr.idClienteOperativo and tSC.idClienteSecundario = tsbr.idclienteoperativo )) " +
                        "end else (select tpsc.cveSunServicio from tProvServicioConcepto tpsc where tpsc.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tsc.idServicioContribucion = tim.idServicioContribucion )) " +
                        "end AS [No. Cuenta], " +
                        "case when (select tpsc.descripcion from tProvServicioConcepto tpsc where tpsc.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tsc.idServicioContribucion = tim.idServicioContribucion )) is null " +
                        "then CASE WHEN (select tpsc.descripcion from tProvServicioConcepto tpsc where tpsc.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tIm.idServicio and tSC.idClientePrimario = tsbr.idClienteOperativo and tSC.idClienteSecundario = tsbr.idclienteoperativo )) is null " +
                        "then (select tpsc.descripcion from tProvServicioConcepto tpsc where tpsc.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tIm.idServicio and tSC.idClientePrimario is null and tSC.idClienteSecundario is null )) else (select tpsc.descripcion from tProvServicioConcepto tpsc where tpsc.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tIm.idServicio and tSC.idClientePrimario = tsbr.idClienteOperativo and tSC.idClienteSecundario = tsbr.idclienteoperativo )) " +
                        "end else (select tpsc.descripcion from tProvServicioConcepto tpsc where tpsc.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tsc.idServicioContribucion = tim.idServicioContribucion )) " +
                        "end AS [Descripción Cuenta], " +
                        "(select CASE WHEN pedimento is null THEN '' ELSE '[ '+ RIGHT(YEAR(fechaAlta),2)+'-'+(select LEFT(aduana,2) from tClienteAduana where idAduana=tsbr.idAduana)+'-'+ " +
                        "(select patente from tPedimento where idPatente=tp.idPatente)+'-'+tp.pedimento + ' | ' + CONVERT(varchar(max),tp.fechaPago,103) + ' | TRASPASO DE NADSI A SS ]' END " +
                        "from tPedimento tp where tp.idaduana = tsbr.idaduana and tp.pedimento = tsbr.pedimento and tp.idpatente=tsbr.idpatente) [Descripción Poliza], " +
                        "'' Documento, " +
                        "'$ ' + CONVERT(VARCHAR(100), convert(money,tim.importe ), 1) Débito, '$ 0' Crédito from tImpuesto tim INNER JOIN  tSubReferencia tsbr ON  tsbr.idSubReferencia = tim.idSubreferencia " +
                        "WHERE tsbr.refOperativa = '" + objReferencia.sNoReferenciaOpe + "' and tim.idSubreferenciaN is not null union " +
                        "select (select refOperativa from tSubReferencia where idSubreferencia=tA.idSubreferencia) as Referencia, " +
                        "'' Póliza,CONVERT(VARCHAR(10),tA.fechaAnticipo,103) as  Fecha, " +
                        "'' [No. Cuenta], " +
                        "'' [Descripción Cuenta], " +
                        "'[ Anticipo | '+(select nomCliente from tCliente where idCliente=(select tsr.idclienteoperativo from tSubReferencia tsr where tsr.idSubReferencia=tA.idSubreferencia)) + " +
                        "' | '+CONVERT(varchar(max),tA.fechaAnticipo,103)+' ] ' [Descripción Póliza], " +
                        "'' [Documento], " +
                        "'$ 0' Debe, " +
                        "'$ ' +  CONVERT(varchar, CAST(tA.monto as money), 1) as Haber " +
                        "from tAnticipo tA where (select refOperativa from tSubReferencia where idSubreferencia=tA.idSubreferencia and refOperativa = '" + objReferencia.sNoReferenciaOpe + "') = '" + objReferencia.sNoReferenciaOpe + "' union " +
                        "SELECT tsr.refOperativa Referencia, " +
                        "'' Póliza, " +
                        "convert(varchar(10),tnc.fechaNotaCredito,103) Fecha, " +
                        "(SELECT tpsc.cveSunServicio FROM tProvServicioConcepto tpsc WHERE tpsc.idServicio=(SELECT tpsc.idServicio FROM tProvServicioConcepto tpsc " +
                        "WHERE tpsc.idProvServicioConcepto=tsf.idProvServicioConcepto)) AS [No. Cuenta], " +
                        "(SELECT tpsc.descripcion FROM tProvServicioConcepto tpsc WHERE tpsc.idServicio=(SELECT tpsc.idServicio FROM tProvServicioConcepto tpsc " +
                        "WHERE tpsc.idProvServicioConcepto=tsf.idProvServicioConcepto)) AS [Descripción Cuenta], " +
                        "'[ '+ tf.noFactura + ' | '+CONVERT(VARCHAR(10),tf.fechaFactura,103)+' | '+tf.UUID+' ] TRASPASO DE NADSI A SS ]' [Descripción Póliza], " +
                        "'' Documento, " +
                        "'$ 0' Debe, " +
                        "'$ '+CONVERT(VARCHAR(MAX),CONVERT(MONEY,tsf.total)) AS HABER " +
                        "FROM tServicioNotaCredito tsf " +
                        "INNER JOIN tNotaCredito tnc on tsf.idNotaCredito = tnc.idNotaCredito  " +
                        "INNER JOIN tNotaCreditoFactura tncf on tncf.idNotaCredito=tnc.idNotaCredito " +
                        "INNER JOIN tFactura tf on tf.idFactura=tncf.idFactura " +
                        "INNER JOIN tSubReferencia tsr on tsr.idSubReferencia=tnc.idSubReferencia WHERE tsr.refOperativa='" + objReferencia.sNoReferenciaOpe + "' ";

                        Conexion_Consulta objConexion_Consulta = new Conexion_Consulta();
                        // Coloca datos de consulta en Datatable.
                        objDatos = objConexion_Consulta.ejecutarConsultaRegistroMultiplesData(sQuery);
                    }

                    break;
            }

            if (objReferencia.iType < 4)
            {

                // Se obtiene el número de filas que contiene el datable
                numFilas = objDatos.Rows.Count;
                if (numFilas > 0)
                {
                    objHojaReporte.Cells[iFila, 1].Value = lstResCliente[2].ToString();
                    objHojaReporte.Cells[iFila, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    objHojaReporte.Cells[iFila, 1].Style.Font.Bold = true;
                    objReferencia.iIdClienteContable = int.Parse(lstResCliente[1].ToString());
                    iFila++;
                    // Llena excel con la información de la vista.
                    foreach (DataRow objFila in objDatos.Rows)
                    {
                        iColumna = 1;
                        //iContador = 0;
                        foreach (DataColumn objColumn in objDatos.Columns)
                        {
                            try { objHojaReporte.Cells[iFila, iColumna].Value = float.Parse(objFila[objColumn.ToString()].ToString().TrimStart('$')); } catch { objHojaReporte.Cells[iFila, iColumna].Value = objFila[objColumn.ToString()].ToString(); };
                            objHojaReporte.Cells[iFila, iColumna].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            if (iColumna == 8 || iColumna == 9)
                            {
                                objHojaReporte.Cells[iFila, iColumna].Style.Numberformat.Format = "$#,##0.00";
                            }
                            // Se incrementan columnas.
                            //iContador++;
                            iColumna++;
                        }
                        iFila++;
                    }
                    objReferencia.iResultado = 1;
                    objReferencia.sMensaje = "Reporte generado con éxito";
                }
                else
                {
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = "La referencia solicitada no tiene información";
                }
                objHojaReporte.Cells[iFila, 7].Value = "SUBTOTAL: ";
                objHojaReporte.Cells[iFila, 8].Formula = "SUM(H3:H" + (iFila - 1) + ")";
                objHojaReporte.Cells[iFila, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                objHojaReporte.Cells[iFila, 8].Style.Numberformat.Format = "$#,##0.00";
                objHojaReporte.Cells[iFila, 8].Style.Font.Bold = true;

                objHojaReporte.Cells[iFila, 9].Formula = "SUM(I3:I" + (iFila - 1) + ")";
                objHojaReporte.Cells[iFila, 9].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                objHojaReporte.Cells[iFila, 9].Style.Numberformat.Format = "$#,##0.00";
                objHojaReporte.Cells[iFila, 9].Style.Font.Bold = true;
            }
            if (objReferencia.iResultado == 1)
            {
                objReporteExcel.Save();

                this.iResultado = 1;
                this.sMensaje = "Reporte generado correctamente.";
            }

        }
        catch (Exception ex)
        {
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = ex.Message;
        }
    }

    public void fn_GeneraReporteDG(Referencia objReferencia)
    {
        try
        {
            // Instancia clases
            DataTable objDatos = new DataTable();
            DataTable objClientes = new DataTable();
            Conexion objConexion = new Conexion();
            List<string> lstColumnasExcel = new List<string>();

            // Variables
            int iContador = 0, iColumna = 1, iFila = 2, numFilas = 0, iContRef = 0;
            string sQuery = "", sCadena = "";
            string[] sResultado = { };
            bool bGrupo1 = true;
            List<string> lstResCliente = new List<string>();

            // Ruta de Archivo de Error.
            string sFecha = DateTime.Now.ToString("ddMMyyyyhhmmss");
            string sSumas = "";
            string sRutaArchivoError = HttpContext.Current.Server.MapPath("../../Documentos/GastosPropios/Reportes/ReporteReferenciaDG.xlsx");
            if (File.Exists(sRutaArchivoError))
                File.Delete(sRutaArchivoError);
            ExcelPackage objReporteExcel = new ExcelPackage(new FileInfo(sRutaArchivoError));
            var objHojaReporte = objReporteExcel.Workbook.Worksheets.Add("Reporte DG");
            objReferencia.sRutaDG = "../../Documentos/GastosPropios/Reportes/ReporteReferenciaDG.xlsx";

            // Colores de Celdas.
            Color obj_colorBlanco = System.Drawing.ColorTranslator.FromHtml("#fff");
            Color obj_colorAzulRey = System.Drawing.ColorTranslator.FromHtml("#002060");

            // Se llena lista con columnas para excel.
            lstColumnasExcel.Add("Fecha Elaboración");
            lstColumnasExcel.Add("RFC - Cliente");
            lstColumnasExcel.Add("Referencia Operativa");
            lstColumnasExcel.Add("Referencia Administrativa");
            lstColumnasExcel.Add("Oficina");
            lstColumnasExcel.Add("Gastos");
            lstColumnasExcel.Add("Imp. Aduanales");
            lstColumnasExcel.Add("Suma de Gastos");
            lstColumnasExcel.Add("Anticipo");
            lstColumnasExcel.Add("Total");
            lstColumnasExcel.Add("Pedimento");
            lstColumnasExcel.Add("Fecha Importación");
            lstColumnasExcel.Add("Fecha Entrada");
            lstColumnasExcel.Add("Material");
            lstColumnasExcel.Add("Planta");
            lstColumnasExcel.Add("Estatus");
            lstColumnasExcel.Add("Folio Transitorio");
            lstColumnasExcel.Add("Cierre Operativo");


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

            if (objReferencia.iIdClienteContable == 0)
            {
                if (objReferencia.sEstatus == "" || objReferencia.sEstatus == null || objReferencia.sEstatus == "null")
                {
                    sQuery = "select distinct tsr.idclientecontable,tc.rfc+' - '+tc.nomCliente, tc.nomcliente " +
                "from tSubReferencia tsr inner join tCliente tc ON tc.idCliente = tsr.idclientecontable " +
                "where idEstatusReferencia in (2,9,5,8,11,10,14,7,4,3,15) " +
                "AND tsr.idAduana in (" + objReferencia.sAduana + ") AND tsr.idTipoReferencia = 49 order by tc.nomCliente";
                }
                else
                {
                    sQuery = "select distinct tsr.idclientecontable,tc.rfc+' - '+tc.nomCliente, tc.nomcliente" +
                "from tSubReferencia tsr inner join tCliente tc ON tc.idCliente = tsr.idclientecontable " +
                "where idEstatusReferencia in ( " + objReferencia.sEstatus + " ) " +
                "AND tsr.idAduana in (" + objReferencia.sAduana + ") AND tsr.idTipoReferencia = 49 order by tc.nomCliente";
                }
            }
            else
            {
                if (objReferencia.sEstatus == "" || objReferencia.sEstatus == null || objReferencia.sEstatus == "null")
                {
                    sQuery = "select distinct tsr.idclientecontable,tc.rfc+' - '+tc.nomCliente, tc.nomcliente " +
                "from tSubReferencia tsr inner join tCliente tc ON tc.idCliente = tsr.idclientecontable " +
                " where idClienteContable = " + objReferencia.iIdClienteContable + " and idEstatusReferencia in (2,9,5,8,11,10,14,7,4,3,15) " +
                "AND tsr.idAduana in (" + objReferencia.sAduana + ") AND tsr.idTipoReferencia = 49 order by tc.nomCliente";
                }
                else
                {
                    sQuery = "select distinct tsr.idclientecontable, tc.rfc+' - '+tc.nomCliente, tc.nomcliente" +
                "from tSubReferencia tsr where inner join tCliente tc ON tc.idCliente = tsr.idclientecontable " +
                " idclientecontable = " + objReferencia.iIdClienteContable + " and idEstatusReferencia in (" + objReferencia.sEstatus + " ) " +
                "AND tsr.idAduana in (" + objReferencia.sAduana + ") AND tsr.idTipoReferencia = 49 order by tc.nomCliente";
                }
            }
            objClientes = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
            int iFilaC = 2;
            iFila = 3;
            numFilas = objClientes.Rows.Count;
            int iTotal = 0;
            if (numFilas > 0)
            {
                foreach (DataRow objFilaC in objClientes.Rows)
                {
                    objHojaReporte.Cells[iFilaC, 1].Value = objFilaC.ItemArray[1].ToString();
                    objHojaReporte.Cells[iFilaC, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    objHojaReporte.Cells[iFilaC, 1].Style.Font.Bold = true;
                    objReferencia.iIdClienteContable = int.Parse(objFilaC.ItemArray[0].ToString());
                    if (objReferencia.sEstatus == "" || objReferencia.sEstatus == null || objReferencia.sEstatus == "null")
                    {
                        sQuery = @"SELECT
	                                         CONVERT(VARCHAR(10),tsr.fechaAlta,103) [Fecha Elaboración]
	                                        ,tc.rfc + ' - ' + tc.nomCliente [RFC - Cliente]
	                                        ,tsr.refOperativa [Referencia Operativa]
	                                        ,tsr.refAdministrativa [Referencia Administrativa]
	                                        ,tof.nombreOficina Oficina
	                                        ,CONVERT(money, ISNULL(tf.total,0)) [Gastos Terceros]
	                                        ,CONVERT(money,ISNULL(ti.total,0)) [Imp. Aduanales]
                                            ,CONVERT(money,ISNULL(tf.total,0) + ISNULL(ti.total,0)) [Suma de Gastos]
	                                        ,CONVERT(money, ISNULL(ta.monto,0)) Anticipo
	                                        ,CONVERT(money, (ISNULL(tf.total,0) + ISNULL(ti.total,0)) - ISNULL(ta.monto,0)) Total
	                                        ,RIGHT(YEAR(ISNULL(tp.fechaPago,tsr.fechaAlta)),2) + '-' + LEFT(ca.aduana,2) + '-' + cp.patente + '-' + tsr.pedimento Pedimento
	                                        ,CONVERT(VARCHAR(10),CONVERT(DATE,CASE WHEN ca.aduana NOT IN ('430','160','810','510') 
											THEN ISNULL(tp.fechaPago,(SELECT TOP 1 ti.fechaPago FROM tImpuesto ti WHERE ti.idSubreferenciaN=tsr.idSubReferencia)) 
											ELSE CASE WHEN tsr.idTipoOperacion = 1 /*Importación*/ THEN ISNULL(tsra.fechaDespacho,'') ELSE 
											ISNULL(tp.fechaPago,(SELECT TOP 1 ti.fechaPago FROM tImpuesto ti WHERE ti.idSubreferenciaN=tsr.idSubReferencia)) END  END),103) [Fecha Importación]
                                            ,ISNULL(CONVERT(VARCHAR(10),tp.fechaETA,103),'') [Fecha Entrada]
	                                        ,'' Material
	                                        ,ISNULL(tpl.nomPlanta,'') Planta
	                                        ,ce.nomEstatusReferencia Estatus
	                                        ,ISNULL(folioTransitorio,'') [Folio Transitorio]
                                            ,CONVERT(varchar(10),trcr.fechaCierre,103) [Cierre Operativo]
                                            ,tsr.idEstatusReferencia
                                        FROM tSubReferencia tsr
                                        WITH (NOLOCK)
                                        INNER JOIN tCliente tc
	                                        ON tc.idCliente=tsr.idClienteContable
                                        LEFT JOIN tSubReferenciaAdicional tsra
	                                        ON tsra.idSubReferencia=tsr.idSubReferencia
                                        LEFT JOIN tRegistroCierreReferencia trcr
                                            ON trcr.idSubReferencia=tsr.idSubReferencia
                                        LEFT JOIN tPedimento tp
	                                        ON tp.idAduana=tsr.idAduana AND tp.idPatente = tsr.idPatente AND tp.pedimento=tsr.pedimento
                                        LEFT JOIN cPatente cp 
	                                        ON cp.idPatente=tsr.idPatente
                                        LEFT JOIN cAduana ca
	                                        ON ca.idAduana=tsr.idAduana
                                        LEFT JOIN tFolioTransitorioSubReferencia tfts 
	                                        ON tfts.idSubreferencia=tsr.idSubreferencia
                                        LEFT JOIN tFolioTransitorio tft 
	                                        ON tft.idFolioTransitorio = tfts.idFolioTransitorio
                                        LEFT JOIN (SELECT tof.nombreOficina,tofa.idAduana 
			                                        FROM tOficina tof 
			                                        INNER JOIN tOficinaAduana tofa 
				                                        ON tofa.idOficina=tof.idOficina
			                                        ) tof
	                                        ON tof.idAduana=tsr.idAduana
                                        LEFT JOIN (SELECT SUM(total) total, tf.idSubReferencia
			                                        FROM tServicioFactura tsf
			                                        INNER JOIN tFactura tf
				                                        ON tsf.idFactura=tf.idFactura
			                                        GROUP BY tf.idSubReferencia
			                                        ) tf
	                                        ON tf.idSubReferencia=tsr.idSubReferencia
                                        LEFT JOIN (SELECT SUM(Importe) total, ti.idSubReferenciaN
			                                        FROM tImpuesto ti
			                                        GROUP BY ti.idSubReferenciaN
			                                        ) ti
	                                        ON ti.idSubreferenciaN=tsr.idSubReferencia
                                        LEFT JOIN tAnticipo ta
	                                        ON ta.idSubreferencia=tsr.idSubReferencia
                                        LEFT JOIN tPlanta tpl
	                                        ON tpl.idPlanta=tsr.idPlanta
                                        INNER JOIN cEstatusReferencia ce 
	                                        ON ce.idEstatusReferencia=tsr.idEstatusReferencia
                                    where tsr.idEstatusReferencia in (2,9,5,8,11,10,14,7,4,3,15) and tsr.idclientecontable =" +
                        objFilaC.ItemArray[0].ToString() + @" AND tsr.idAduana in (" + objReferencia.sAduana + @")
                                        AND tsr.idTipoReferencia = 49
                                    ORDER BY tsr.refOperativa";
                    }
                    else
                    {
                        sQuery = @"SELECT
	                                         CONVERT(VARCHAR(10),tsr.fechaAlta,103) [Fecha Elaboración]
	                                        ,tc.rfc + ' - ' + tc.nomCliente [RFC - Cliente]
	                                        ,tsr.refOperativa [Referencia Operativa]
	                                        ,tsr.refAdministrativa [Referencia Administrativa]
	                                        ,tof.nombreOficina Oficina
	                                        ,CONVERT(money, ISNULL(tf.total,0)) [Gastos Terceros]
	                                        ,CONVERT(money,ISNULL(ti.total,0)) [Imp. Aduanales]
                                            ,CONVERT(money,ISNULL(tf.total,0) + ISNULL(ti.total,0)) [Suma de Gastos]
	                                        ,CONVERT(money, ISNULL(ta.monto,0)) Anticipo
	                                        ,CONVERT(money, (ISNULL(tf.total,0) + ISNULL(ti.total,0)) - ISNULL(ta.monto,0)) Total
	                                        ,RIGHT(YEAR(ISNULL(tp.fechaPago,tsr.fechaAlta)),2) + '-' + LEFT(ca.aduana,2) + '-' + cp.patente + '-' + tsr.pedimento Pedimento
	                                        ,CONVERT(VARCHAR(10),CONVERT(DATE,CASE WHEN ca.aduana NOT IN ('430','160','810','510') 
											THEN ISNULL(tp.fechaPago,(SELECT TOP 1 ti.fechaPago FROM tImpuesto ti WHERE ti.idSubreferenciaN=tsr.idSubReferencia)) 
											ELSE CASE WHEN tsr.idTipoOperacion = 1 /*Importación*/ THEN ISNULL(tsra.fechaDespacho,'') ELSE 
											ISNULL(tp.fechaPago,(SELECT TOP 1 ti.fechaPago FROM tImpuesto ti WHERE ti.idSubreferenciaN=tsr.idSubReferencia)) END  END),103) [Fecha Importación]
                                            ,ISNULL(CONVERT(VARCHAR(10),tp.fechaETA,103),'') [Fecha Entrada]
	                                        ,'' Material
	                                        ,ISNULL(tpl.nomPlanta,'') Planta
	                                        ,ce.nomEstatusReferencia Estatus
	                                        ,ISNULL(folioTransitorio,'') [Folio Transitorio]
                                            ,CONVERT(varchar(10),trcr.fechaCierre,103) [Cierre Operativo]
                                            ,tsr.idEstatusReferencia
                                        FROM tSubReferencia tsr
                                        WITH (NOLOCK)
                                        INNER JOIN tCliente tc
	                                        ON tc.idCliente=tsr.idClienteContable
                                        LEFT JOIN tSubReferenciaAdicional tsra
	                                        ON tsra.idSubReferencia=tsr.idSubReferencia
                                        LEFT JOIN tRegistroCierreReferencia trcr
                                            ON trcr.idSubReferencia=tsr.idSubReferencia
                                        INNER JOIN tPedimento tp
	                                        ON tp.idAduana=tsr.idAduana AND tp.idPatente = tsr.idPatente AND tp.pedimento=tsr.pedimento
                                        INNER JOIN cPatente cp 
	                                        ON cp.idPatente=tsr.idPatente
                                        INNER JOIN cAduana ca
	                                        ON ca.idAduana=tsr.idAduana
                                        LEFT JOIN tFolioTransitorioSubReferencia tfts 
	                                        ON tfts.idSubreferencia=tsr.idSubreferencia
                                        LEFT JOIN tFolioTransitorio tft 
	                                        ON tft.idFolioTransitorio = tfts.idFolioTransitorio
                                        LEFT JOIN (SELECT tof.nombreOficina,tofa.idAduana 
			                                        FROM tOficina tof 
			                                        INNER JOIN tOficinaAduana tofa 
				                                        ON tofa.idOficina=tof.idOficina
			                                        ) tof
	                                        ON tof.idAduana=tsr.idAduana
                                        LEFT JOIN (SELECT SUM(total) total, tf.idSubReferencia
			                                        FROM tServicioFactura tsf
			                                        INNER JOIN tFactura tf
				                                        ON tsf.idFactura=tf.idFactura
			                                        GROUP BY tf.idSubReferencia
			                                        ) tf
	                                        ON tf.idSubReferencia=tsr.idSubReferencia
                                        LEFT JOIN (SELECT SUM(Importe) total, ti.idSubReferenciaN
			                                        FROM tImpuesto ti
			                                        GROUP BY ti.idSubReferenciaN
			                                        ) ti
	                                        ON ti.idSubreferenciaN=tsr.idSubReferencia
                                        LEFT JOIN tAnticipo ta
	                                        ON ta.idSubreferencia=tsr.idSubReferencia
                                        LEFT JOIN tPlanta tpl
	                                        ON tpl.idPlanta=tsr.idPlanta
                                        INNER JOIN cEstatusReferencia ce 
	                                        ON ce.idEstatusReferencia=tsr.idEstatusReferencia
                                        WHERE tsr.idEstatusReferencia IN ( " + objReferencia.sEstatus + " ) AND tsr.idclientecontable =" +
                        objFilaC.ItemArray[0].ToString() + " AND tsr.idAduana IN (" + objReferencia.sAduana + @")
                                        AND tsr.idTipoReferencia = 49
                                        ORDER BY tsr.refOperativa";
                    }
                    // Coloca datos de consulta en Datatable
                    objDatos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
                    // Se obtiene el número de filas que contiene el datable
                    numFilas = objDatos.Rows.Count;

                    string sValor = "";

                    if (numFilas > 0)
                    {
                        // Llena excel con la información de la vista.
                        foreach (DataRow objFila in objDatos.Rows)
                        {
                            iColumna = 1;
                            //iContador = 0;
                            foreach (DataColumn objColumn in objDatos.Columns)
                            {
                                if (iColumna != 19)
                                {
                                    if (iColumna == 12 || iColumna == 13)
                                    {
                                        string sfecha = objFila[objColumn.ToString()].ToString() == "01/01/1900 12:00:00 a. m" ? "" : objFila[objColumn.ToString()].ToString();
                                        if (sfecha.Length > 9)
                                            try { sfecha = sfecha.Substring(0, 10) == "01/01/1900" ? "" : sfecha.Substring(0, 10); } catch { sfecha = ""; }
                                        objHojaReporte.Cells[iFila, iColumna].Value = sfecha;
                                    }
                                    else
                                    {
                                        if (iColumna == 4)
                                        {
                                            objHojaReporte.Cells[iFila, iColumna].Value = objFila[objColumn.ToString()].ToString();
                                        }
                                        else
                                        {
                                            try { objHojaReporte.Cells[iFila, iColumna].Value = float.Parse(objFila[objColumn.ToString()].ToString()); }
                                            catch { objHojaReporte.Cells[iFila, iColumna].Value = objFila[objColumn.ToString()].ToString(); };
                                        }
                                        objHojaReporte.Cells[iFila, iColumna].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                    }
                                    if (iColumna == 6 || iColumna == 7 || iColumna == 8 || iColumna == 9 || iColumna == 10)
                                    {
                                        objHojaReporte.Cells[iFila, iColumna].Style.Numberformat.Format = "$#,##0.00";
                                    }
                                    // Se incrementan columnas.                                
                                    iColumna++;
                                    iTotal++;
                                }
                                else
                                {
                                    Color objColorCelda = Color.Transparent;
                                    string cadena = objFila[objColumn.ToString()].ToString();
                                    int iEstatus = int.Parse(objFila[objColumn.ToString()].ToString());
                                    switch (iEstatus)
                                    {
                                        case 2:
                                            objColorCelda = Color.Red;
                                            //objHojaReporte.Cells[iFila, 2].Style.Font.Color.SetColor(Color.White);
                                            break;
                                        case 9:
                                            objColorCelda = System.Drawing.ColorTranslator.FromHtml("#00B0F0");
                                            break;
                                        case 5:
                                            objColorCelda = System.Drawing.ColorTranslator.FromHtml("#ED7D31");
                                            break;
                                        case 8:
                                            objColorCelda = System.Drawing.ColorTranslator.FromHtml("#203764");
                                            //objHojaReporte.Cells[iFila, 2].Style.Font.Color.SetColor(Color.White);
                                            break;
                                        case 11:
                                            objColorCelda = System.Drawing.ColorTranslator.FromHtml("#006600");
                                            //objHojaReporte.Cells[iFila, 2].Style.Font.Color.SetColor(Color.White);
                                            break;
                                        case 10:
                                            objColorCelda = System.Drawing.ColorTranslator.FromHtml("#A50021");
                                            //objHojaReporte.Cells[iFila, 2].Style.Font.Color.SetColor(Color.White);
                                            break;
                                        case 14:
                                            objColorCelda = System.Drawing.ColorTranslator.FromHtml("#203764");
                                            //objHojaReporte.Cells[iFila, 2].Style.Font.Color.SetColor(Color.White);
                                            break;
                                        case 7:
                                            objColorCelda = Color.Yellow;
                                            //objHojaReporte.Cells[iFila, 2].Style.Font.Color.SetColor(Color.White);
                                            break;
                                        case 4:
                                            objColorCelda = System.Drawing.ColorTranslator.FromHtml("#92D050");
                                            break;
                                        case 3:
                                            objColorCelda = System.Drawing.ColorTranslator.FromHtml("#7030A0");
                                            //objHojaReporte.Cells[iFila, 2].Style.Font.Color.SetColor(Color.White);
                                            break;
                                        case 15:
                                            objColorCelda = System.Drawing.ColorTranslator.FromHtml("#E95781");
                                            //objHojaReporte.Cells[iFila, 2].Style.Font.Color.SetColor(Color.White);
                                            break;
                                    }
                                    //objHojaReporte.Cells[iFila, 3].Style.Fill.PatternType = ExcelFillStyle.DarkDown;
                                    //objHojaReporte.Cells[iFila, 3].Style.Fill.BackgroundColor.SetColor(objColorCelda);
                                }
                            }
                            iFila++;
                        }
                        objHojaReporte.Cells[iFila, 5].Value = "Subtotal: ";
                        objHojaReporte.Cells[iFila, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        objHojaReporte.Cells[iFila, 5].Style.Font.Bold = true;

                        sSumas = sSumas + "{Fila}" + iFila + ",";

                        #region Suma Total Gastos Terceros
                        objHojaReporte.Cells[iFila, 6].Formula = "SUM(F" + (iFilaC + 1) + ":F" + (iFila - 1) + ")";
                        objHojaReporte.Cells[iFila, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        objHojaReporte.Cells[iFila, 6].Style.Numberformat.Format = "$#,##0.00";
                        objHojaReporte.Cells[iFila, 6].Style.Font.Bold = true;
                        #endregion

                        #region Suma Total Impuestos
                        objHojaReporte.Cells[iFila, 7].Formula = "SUM(G" + (iFilaC + 1) + ":G" + (iFila - 1) + ")";
                        objHojaReporte.Cells[iFila, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        objHojaReporte.Cells[iFila, 7].Style.Numberformat.Format = "$#,##0.00";
                        objHojaReporte.Cells[iFila, 7].Style.Font.Bold = true;
                        #endregion

                        #region Suma Total Suma de Gastos
                        objHojaReporte.Cells[iFila, 8].Formula = "SUM(H" + (iFilaC + 1) + ":H" + (iFila - 1) + ")";
                        objHojaReporte.Cells[iFila, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        objHojaReporte.Cells[iFila, 8].Style.Numberformat.Format = "$#,##0.00";
                        objHojaReporte.Cells[iFila, 8].Style.Font.Bold = true;
                        #endregion

                        #region Suma Total Anticipos
                        objHojaReporte.Cells[iFila, 9].Formula = "SUM(I" + (iFilaC + 1) + ":I" + (iFila - 1) + ")";
                        objHojaReporte.Cells[iFila, 9].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        objHojaReporte.Cells[iFila, 9].Style.Numberformat.Format = "$#,##0.00";
                        objHojaReporte.Cells[iFila, 9].Style.Font.Bold = true;
                        #endregion

                        #region Suma Total Totales
                        objHojaReporte.Cells[iFila, 10].Formula = "SUM(J" + (iFilaC + 1) + ":J" + (iFila - 1) + ")";
                        objHojaReporte.Cells[iFila, 10].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        objHojaReporte.Cells[iFila, 10].Style.Numberformat.Format = "$#,##0.00";
                        objHojaReporte.Cells[iFila, 10].Style.Font.Bold = true;
                        #endregion

                        iFilaC = iFila + 1;
                        iFila = iFilaC + 1;


                    }
                    else
                    {
                        objHojaReporte.Cells[iFila, 1].Value = "SIN REFERENCIAS";
                        iFila++;
                    }
                    iContRef += numFilas;
                }
                objHojaReporte.Cells[iFilaC + 1, 11].Value = iContRef + " Referencias";
                objHojaReporte.Cells[iFilaC + 1, 11].Style.Font.Bold = true;

                objHojaReporte.Cells[iFilaC + 2, 5].Value = "Gran Total: ";
                objHojaReporte.Cells[iFilaC + 2, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                objHojaReporte.Cells[iFilaC + 2, 5].Style.Font.Bold = true;

                #region Suma Total Gastos Terceros            
                objHojaReporte.Cells[iFilaC + 2, 6].Formula = "SUM(" + sSumas.TrimEnd(',').Replace("{Fila}", "F") + ")";
                objHojaReporte.Cells[iFilaC + 2, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                objHojaReporte.Cells[iFilaC + 2, 6].Style.Numberformat.Format = "$#,##0.00";
                objHojaReporte.Cells[iFilaC + 2, 6].Style.Font.Bold = true;
                #endregion

                #region Suma Total Impuestos
                objHojaReporte.Cells[iFilaC + 2, 7].Formula = "SUM(" + sSumas.TrimEnd(',').Replace("{Fila}", "G") + ")";
                objHojaReporte.Cells[iFilaC + 2, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                objHojaReporte.Cells[iFilaC + 2, 7].Style.Numberformat.Format = "$#,##0.00";
                objHojaReporte.Cells[iFilaC + 2, 7].Style.Font.Bold = true;
                #endregion

                #region Suma Total Suma de Gastos
                objHojaReporte.Cells[iFilaC + 2, 8].Formula = "SUM(" + sSumas.TrimEnd(',').Replace("{Fila}", "H") + ")";
                objHojaReporte.Cells[iFilaC + 2, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                objHojaReporte.Cells[iFilaC + 2, 8].Style.Numberformat.Format = "$#,##0.00";
                objHojaReporte.Cells[iFilaC + 2, 8].Style.Font.Bold = true;
                #endregion

                #region Suma Total Anticipos
                objHojaReporte.Cells[iFilaC + 2, 9].Formula = "SUM(" + sSumas.Replace("{Fila}", "I") + ")";
                objHojaReporte.Cells[iFilaC + 2, 9].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                objHojaReporte.Cells[iFilaC + 2, 9].Style.Numberformat.Format = "$#,##0.00";
                objHojaReporte.Cells[iFilaC + 2, 9].Style.Font.Bold = true;
                #endregion

                #region Suma Total Totales
                objHojaReporte.Cells[iFilaC + 2, 10].Formula = "SUM(" + sSumas.TrimEnd(',').Replace("{Fila}", "J") + ")";
                objHojaReporte.Cells[iFilaC + 2, 10].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                objHojaReporte.Cells[iFilaC + 2, 10].Style.Numberformat.Format = "$#,##0.00";
                objHojaReporte.Cells[iFilaC + 2, 10].Style.Font.Bold = true;
                #endregion

                objReferencia.iResultado = 1;
                objReferencia.sMensaje = "Reporte generado con éxito";
            }

            if (objReferencia.iType < 4)
            {
                // Coloca datos de consulta en Datatable
                objDatos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
                // Se obtiene el número de filas que contiene el datable
                numFilas = objDatos.Rows.Count;
                if (numFilas > 0)
                {
                    objHojaReporte.Cells[iFila, 1].Value = lstResCliente[2].ToString();
                    objHojaReporte.Cells[iFila, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    objHojaReporte.Cells[iFila, 1].Style.Font.Bold = true;
                    objReferencia.iIdClienteContable = int.Parse(lstResCliente[1].ToString());
                    iFila++;
                    // Llena excel con la información de la vista.
                    foreach (DataRow objFila in objDatos.Rows)
                    {
                        iColumna = 1;
                        //iContador = 0;
                        foreach (DataColumn objColumn in objDatos.Columns)
                        {
                            try { objHojaReporte.Cells[iFila, iColumna].Value = float.Parse(objFila[objColumn.ToString()].ToString().TrimStart('$')); } catch { objHojaReporte.Cells[iFila, iColumna].Value = objFila[objColumn.ToString()].ToString(); };
                            objHojaReporte.Cells[iFila, iColumna].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            if (iColumna == 8 || iColumna == 9)
                            {
                                objHojaReporte.Cells[iFila, iColumna].Style.Numberformat.Format = "$#,##0.00";
                            }
                            // Se incrementan columnas.
                            //iContador++;
                            iColumna++;
                        }
                        iFila++;
                    }
                    objReferencia.iResultado = 1;
                    objReferencia.sMensaje = "Reporte generado con éxito";
                }
                //else
                //{
                //    objReferencia.iResultado = 0;
                //    objReferencia.sMensaje = "La referencia solicitada no tiene información";
                //}
                objHojaReporte.Cells[iFila, 7].Value = "SUBTOTAL: ";
                objHojaReporte.Cells[iFila, 8].Formula = "SUM(H3:H" + (iFila - 1) + ")";
                objHojaReporte.Cells[iFila, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                objHojaReporte.Cells[iFila, 8].Style.Numberformat.Format = "$#,##0.00";
                objHojaReporte.Cells[iFila, 8].Style.Font.Bold = true;

                objHojaReporte.Cells[iFila, 9].Formula = "SUM(I3:I" + (iFila - 1) + ")";
                objHojaReporte.Cells[iFila, 9].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                objHojaReporte.Cells[iFila, 9].Style.Numberformat.Format = "$#,##0.00";
                objHojaReporte.Cells[iFila, 9].Style.Font.Bold = true;
            }
            if (objReferencia.iResultado == 1)
            {
                objReporteExcel.Save();

                this.iResultado = 1;
                this.sMensaje = "Reporte generado correctamente.";
            }

        }
        catch (Exception ex)
        {
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = ex.Message;
        }
    }

    /// <summary>
    /// Método que genera un reporte para el cliente BMW
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_GeneraReportePIX(Referencia objReferencia, bool bDemo)
    {
        try
        {
            Conexion objConexion = new Conexion();
            // Instancia clases
            DataTable objDatos = new DataTable();
            // Variables
            int iContador = 0, iColumna = 1, iFila = 2, numFilas = 0, iContRef = 0;
            string sQuery = "", sCadena = "";
            string[] sResultado = { };
            string sLinea = "";
            bool bGrupo1 = true;
            List<string> lstColumnasExcel = new List<string>();
            DataTable dt_Datos = new DataTable();

            // Ruta de Archivo de Error.
            string sFecha = DateTime.Now.ToString("ddMMyyyyhhmmss");
            //string sRutaArchivoError = HttpContext.Current.Server.MapPath("../../Documentos/Reportes/ReportePIX/ReportePIX.xlsx");
            string sRutaArchivoError = HttpContext.Current.Server.MapPath("../../Documentos/Reportes/ReportePIX/ReportePIX" + sFecha + ".xlsx");
            //string sRutaDat = HttpContext.Current.Server.MapPath("../../Documentos/Reportes/ReportePIX/ReportePIX.txt");
            string sRutaDat = HttpContext.Current.Server.MapPath("../../Documentos/Reportes/ReportePIX/ReportePIX" + sFecha + ".txt");

            string sPath = HttpContext.Current.Server.MapPath("../../Documentos/Reportes/ReportePIX");
            string sIds = "";
            string[] sRes;
            if (File.Exists(sRutaArchivoError))
            {
                File.Delete(sRutaArchivoError);
            }
            //if (File.Exists(sRutaDat))
            //{
            //    File.Delete(sRutaDat);
            //}
            System.IO.File.WriteAllText(sRutaDat,"");

            ExcelPackage objReporteExcel = new ExcelPackage(new FileInfo(sRutaArchivoError));
            StreamWriter sw = new StreamWriter(sRutaDat);

            var objHojaReporte = objReporteExcel.Workbook.Worksheets.Add("Reporte PIX");
            
            string sRutaZIP = "../../Documentos/Reportes/ReportePIX"+sFecha+".zip";
            objReferencia.sRuta = sRutaZIP;

            if (File.Exists(sRutaZIP))
            {
                File.Delete(sRutaZIP);
            }
            sRutaZIP = HttpContext.Current.Server.MapPath("../../Documentos/Reportes/ReportePIX"+sFecha+".zip");
            // Colores de Celdas.
            Color obj_colorBlanco = System.Drawing.ColorTranslator.FromHtml("#fff");
            Color obj_colorAzulRey = System.Drawing.ColorTranslator.FromHtml("#002060");

            #region Crea los títulos de las columnas para el excel
            // Se llena lista con columnas para excel.
            //lstColumnasExcel.Add("NUM_FACTURA");
            //lstColumnasExcel.Add("FECHA_FACTURA");
            //lstColumnasExcel.Add("CLAVE_PEDIMENTO");
            //lstColumnasExcel.Add("NUM_PEDIMENTO");
            //lstColumnasExcel.Add("CUENTA");
            //lstColumnasExcel.Add("DTA");
            //lstColumnasExcel.Add("CUO_COMP");
            //lstColumnasExcel.Add("RECARGOS");
            //lstColumnasExcel.Add("IGI_IGE");
            //lstColumnasExcel.Add("PREV");
            //lstColumnasExcel.Add("FLETES_A");
            //lstColumnasExcel.Add("IVA_FLETES_A");
            //lstColumnasExcel.Add("RET_FLETES_A");
            //lstColumnasExcel.Add("MANIOBRAS_A");
            //lstColumnasExcel.Add("IVA_MAN_A");
            //lstColumnasExcel.Add("RET_MAN_A");
            //lstColumnasExcel.Add("DEMORAS_A");
            //lstColumnasExcel.Add("IVA_DEM_A");
            //lstColumnasExcel.Add("RET_DEM_A");
            //lstColumnasExcel.Add("ALMACENAJES_A");
            //lstColumnasExcel.Add("IVA_ALM_A");
            //lstColumnasExcel.Add("RET_ALM_A");
            //lstColumnasExcel.Add("DESCONSOLIDACION_A");
            //lstColumnasExcel.Add("IVA_DES_A");
            //lstColumnasExcel.Add("RET_DES_A");
            //lstColumnasExcel.Add("MONTACARGAS_A");
            //lstColumnasExcel.Add("IVA_MONT_A");
            //lstColumnasExcel.Add("RET_MONT_A");
            //lstColumnasExcel.Add("RECYENT_A");
            //lstColumnasExcel.Add("IVA_RECYENT_A");
            //lstColumnasExcel.Add("RTE_RECYENT_A");
            //lstColumnasExcel.Add("PREVIO_A");
            //lstColumnasExcel.Add("IVA_PREVIO_A");
            //lstColumnasExcel.Add("RET_PREVIO_A");
            //lstColumnasExcel.Add("OTROS_A");
            //lstColumnasExcel.Add("IVA_OTROS_A");
            //lstColumnasExcel.Add("RET_OTROS_A");
            //lstColumnasExcel.Add("ALMACENAJES_M");
            //lstColumnasExcel.Add("IVA_ALM_M");
            //lstColumnasExcel.Add("RET_ALM_M");
            //lstColumnasExcel.Add("DEM_CON");
            //lstColumnasExcel.Add("IVA_DEM_CON_M");
            //lstColumnasExcel.Add("RET_DEM_COM_M");
            //lstColumnasExcel.Add("DESC_M");
            //lstColumnasExcel.Add("IVA_DESC_M");
            //lstColumnasExcel.Add("RET_DESC_M");
            //lstColumnasExcel.Add("MANE_MANI_M");
            //lstColumnasExcel.Add("IVA_MANE_MANI_M");
            //lstColumnasExcel.Add("RET_MANE_MANI_M");
            //lstColumnasExcel.Add("CUST_M");
            //lstColumnasExcel.Add("IVA_CUST_M");
            //lstColumnasExcel.Add("RET_CUST_M");
            //lstColumnasExcel.Add("ETIQ_M");
            //lstColumnasExcel.Add("IVA_ETIQ_M");
            //lstColumnasExcel.Add("RET_ETIQ_M");
            //lstColumnasExcel.Add("FLET_T_M");
            //lstColumnasExcel.Add("IVA_FLET_T_M");
            //lstColumnasExcel.Add("RET_FLET_T_M");
            //lstColumnasExcel.Add("MUELLA_M");
            //lstColumnasExcel.Add("IVA_MUELLA_M");
            //lstColumnasExcel.Add("RET_MUELLA_M");
            //lstColumnasExcel.Add("PREV_M");
            //lstColumnasExcel.Add("IVA_PREV_M");
            //lstColumnasExcel.Add("RET_PREV_M");
            //lstColumnasExcel.Add("SER_COM_M");
            //lstColumnasExcel.Add("IVA_SER_COM_M");
            //lstColumnasExcel.Add("RET_SER_COM_M");
            //lstColumnasExcel.Add("PED_M");
            //lstColumnasExcel.Add("IVA_PED_M");
            //lstColumnasExcel.Add("RET_PED_M");
            //lstColumnasExcel.Add("GAS_PAT_M");
            //lstColumnasExcel.Add("IVA_GAS_PAT_M");
            //lstColumnasExcel.Add("RET_GAS_PAT_M");
            //lstColumnasExcel.Add("HONOR");
            //lstColumnasExcel.Add("IVA_HONOR");
            //lstColumnasExcel.Add("RET_ISR");
            //lstColumnasExcel.Add("RET_IVA");
            //lstColumnasExcel.Add("TOT_SIN_IVA");
            //lstColumnasExcel.Add("TOT_CON_IVA");
            //lstColumnasExcel.Add("NUM_PEDIMENTO");
            //lstColumnasExcel.Add("NUM_PEDIMENTO");
            //lstColumnasExcel.Add("NUM_PEDIMENTO");
            //lstColumnasExcel.Add("NUM_PEDIMENTO");
            //lstColumnasExcel.Add("NUM_PEDIMENTO");
            //lstColumnasExcel.Add("NUM_PEDIMENTO");
            //lstColumnasExcel.Add("NUM_PEDIMENTO");
            //lstColumnasExcel.Add("NUM_PEDIMENTO");
            //lstColumnasExcel.Add("NUM_PEDIMENTO");
            //lstColumnasExcel.Add("Sellos");
            //lstColumnasExcel.Add("Sellos_IVA");
            #endregion

            #region Nuevos encabezados 15/06/2021 PAULA PONCE
            // Se llena lista con columnas para excel.
            lstColumnasExcel.Add("Numero de factura");
            lstColumnasExcel.Add("Fecha factura");
            lstColumnasExcel.Add("Clave de pedimento");
            lstColumnasExcel.Add("Numero de pedimento");
            lstColumnasExcel.Add("Cuenta");
            lstColumnasExcel.Add("DTA");
            lstColumnasExcel.Add("Cuota compensatoria");
            lstColumnasExcel.Add("Recargos");
            lstColumnasExcel.Add("IGI/IGE");
            lstColumnasExcel.Add("PREV");
            lstColumnasExcel.Add("Fletes");
            lstColumnasExcel.Add("IVA Fletes");
            lstColumnasExcel.Add("Retenciones Fletes");
            lstColumnasExcel.Add("Maniobras");
            lstColumnasExcel.Add("IVA Maniobras");
            lstColumnasExcel.Add("Retenciones Maniobras");
            lstColumnasExcel.Add("Demoras");
            lstColumnasExcel.Add("IVA Demoras");
            lstColumnasExcel.Add("Retenciones Demoras");
            lstColumnasExcel.Add("Almacenajes");
            lstColumnasExcel.Add("IVA Almacenajes");
            lstColumnasExcel.Add("Retenciones Almacenajes");
            lstColumnasExcel.Add("Desconsolidación");
            lstColumnasExcel.Add("IVA Desconsolidación");
            lstColumnasExcel.Add("Retenciones Descosolidación");
            lstColumnasExcel.Add("Montacargas");
            lstColumnasExcel.Add("IVA Montacargas ");
            lstColumnasExcel.Add("Retenciones Montacargas");
            lstColumnasExcel.Add("Recolección y entrega");
            lstColumnasExcel.Add("IVA Recolección y entrega");
            lstColumnasExcel.Add("Retenciones Recolección y entrega");
            lstColumnasExcel.Add("Previo");
            lstColumnasExcel.Add("IVA Previo");
            lstColumnasExcel.Add("Retenciones Previo");
            lstColumnasExcel.Add("Otros");
            lstColumnasExcel.Add(" IVA Otros");
            lstColumnasExcel.Add("Retenciones Otros");
            lstColumnasExcel.Add("Almacenajes");
            lstColumnasExcel.Add("IVA Almacenajes");
            lstColumnasExcel.Add("Retenciones Almacenajes");
            lstColumnasExcel.Add("Demoras de contenedores");
            lstColumnasExcel.Add("IVA Demoras de contenedores");
            lstColumnasExcel.Add("Retenciones Demoras de contenedores");
            lstColumnasExcel.Add("Desconsolidación");
            lstColumnasExcel.Add("IVA Desconsolidación");
            lstColumnasExcel.Add("Retenciones Desconsolidación");
            lstColumnasExcel.Add("Manejo y maniobras");
            lstColumnasExcel.Add("IVA Manejo y maniobras");
            lstColumnasExcel.Add("Retenciones Manejo y maniobras");
            lstColumnasExcel.Add("Custodia");
            lstColumnasExcel.Add("IVA Custodia");
            lstColumnasExcel.Add("Retenciones Custodia");
            lstColumnasExcel.Add("Etiquetado");
            lstColumnasExcel.Add("IVA Etiquetado");
            lstColumnasExcel.Add("Retenciones Etiquetado");
            lstColumnasExcel.Add("Flete Terrestre");
            lstColumnasExcel.Add("IVA Flete Terrestre");
            lstColumnasExcel.Add("Retenciones Flete Terrestre");
            lstColumnasExcel.Add("Muellaje");
            lstColumnasExcel.Add("IVA Muellaje");
            lstColumnasExcel.Add("Retenciones Muellaje");
            lstColumnasExcel.Add("Previo");
            lstColumnasExcel.Add("IVA Previo");
            lstColumnasExcel.Add("Retenciones Previo");
            lstColumnasExcel.Add("Servicios complementarios");
            lstColumnasExcel.Add("IVA Servicios complementarios");
            lstColumnasExcel.Add("Retenciones Servicios complementarios");
            lstColumnasExcel.Add("Pedimento");
            lstColumnasExcel.Add("IVA Pedimento");
            lstColumnasExcel.Add("Retenciones Pedimento");
            lstColumnasExcel.Add("Gastos de patio de maniobras");
            lstColumnasExcel.Add("IVA Gastos de patio de maniobras");
            lstColumnasExcel.Add("Retenciones Gastos de patio de maniobras");
            lstColumnasExcel.Add("Honorarios");
            lstColumnasExcel.Add("IVA Honorarios");
            lstColumnasExcel.Add("Retenciones ISR");
            lstColumnasExcel.Add("Retenciones IVA");
            lstColumnasExcel.Add("Total sin IVA");
            lstColumnasExcel.Add("Total con IVA");
            lstColumnasExcel.Add("Pedimento2");
            lstColumnasExcel.Add("Pedimento3");
            lstColumnasExcel.Add("Pedimento4");
            lstColumnasExcel.Add("Pedimento5");
            lstColumnasExcel.Add("Pedimento6");
            lstColumnasExcel.Add("Pedimento7");
            lstColumnasExcel.Add("Pedimento8");
            lstColumnasExcel.Add("Pedimento9");
            lstColumnasExcel.Add("Pedimento10");
            lstColumnasExcel.Add("Sellos");
            lstColumnasExcel.Add("Sellos IVA");
            lstColumnasExcel.Add("IVA Pedimento ");
            #endregion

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

            //sQuery = @"SELECT STUFF(
            //            (SELECT ', ' + CONVERT(VARCHAR(MAX),idFactura)
            //            FROM tFactura
            //            WHERE idSubReferencia IN (
            //             SELECT tsr.idSubReferencia FROM
            //             tSubReferencia tsr
            //             INNER JOIN tLogSubReferencia tlsr ON tlsr.idSubReferencia=tsr.idSubReferencia AND tlsr.idEstatusReferencia=12
            //             WHERE tsr.idClienteContable IN (755,767) AND tsr.idEstatusReferencia = 12
            //             AND CONVERT(VARCHAR,tlsr.fecha,103) BETWEEN '" + objReferencia.sFechaInicio + "' AND '" + objReferencia.sFechaFin + @"'
            //            )
            //            FOR XML PATH ('')),
            //        1,2, '') ";
            sRes = new string[2] { "1", "1" };
            if (sRes[0] == "1")
            {
                sIds = sRes[1];
                if (!String.IsNullOrWhiteSpace(sIds) || !String.IsNullOrEmpty(sIds))
                {

                    if (bDemo)
                    {

                        #region Consulta antigua
                        //sQuery = @"SELECT
                        //                ISNULL(tfti.noFactura,'') NUM_FACTURA
                        //                ,ISNULL(REPLACE(CONVERT(VARCHAR(10),CONVERT(DATE,tfti.fechaFactura),105),'-',''),'') FECHA_FACTURA
                        //                ,ISNULL(ccp.cve,'') CLAVE_PEDIMENTO
                        //                ,ISNULL(cp.patente+' '+tp.pedimento,'') NUM_PEDIMENTO
                        //                ,CASE WHEN tov.idTipoOrdenVenta=4 THEN 'NGL2071211' ELSE 'NGL071211' END CUENTA
                        //                ,ISNULL(dta.total,0) DTA
                        //                ,ISNULL(cuoco.total,0) CUO_COMP
                        //                ,ISNULL(rec.total,0) RECARGOS
                        //                ,ISNULL(igige.total,0) IGI_IGE
                        //                ,ISNULL(prev.total,0) PREV
                        //                ,CASE WHEN ca.idTrafico = 1 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(mama.sub,0) ELSE 0 END ELSE 0 END MANIOBRAS_A
                        //                ,CASE WHEN ca.idTrafico = 1 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(mama.iva,0) ELSE 0 END ELSE 0 END IVA_MAN_A
                        //                ,CASE WHEN ca.idTrafico = 1 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(mama.ret,0) ELSE 0 END ELSE 0 END RET_MAN_A
                        //                ,0 DEMORAS_A
                        //                ,0 IVA_DEM_A
                        //                ,0 RET_DEM_A
                        //                ,CASE WHEN ca.idTrafico = 1 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(alm.sub,0) ELSE 0 END ELSE 0 END ALMACENAJES_A
                        //                ,CASE WHEN ca.idTrafico = 1 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(alm.iva,0) ELSE 0 END ELSE 0 END IVA_ALM_A
                        //                ,CASE WHEN ca.idTrafico = 1 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(alm.ret,0) ELSE 0 END ELSE 0 END RET_ALM_A
                        //                ,CASE WHEN ca.idTrafico = 1 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(desco.sub,0) ELSE 0 END ELSE 0 END DESCONSOLIDACION_A
                        //                ,CASE WHEN ca.idTrafico = 1 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(desco.iva,0) ELSE 0 END ELSE 0 END IVA_DES_A
                        //                ,CASE WHEN ca.idTrafico = 1 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(desco.ret,0) ELSE 0 END ELSE 0 END RET_DES_A
                        //                ,0 MONTACARGAS_A
                        //                ,0 IVA_MONT_A
                        //                ,0 RET_MONT_A
                        //                ,0 RECYENT_A
                        //                ,0 IVA_RECYENT_A
                        //                ,0 RTE_RECYENT_A
                        //                ,CASE WHEN ca.idTrafico = 1 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(rp.sub,0) ELSE 0 END ELSE 0 END PREVIO_A
                        //                ,CASE WHEN ca.idTrafico = 1 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(rp.iva,0) ELSE 0 END ELSE 0 END IVA_PREVIO_A
                        //                ,CASE WHEN ca.idTrafico = 1 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(rp.ret,0) ELSE 0 END ELSE 0 END RET_PREVIO_A
                        //                ,0 OTROS_A
                        //                ,0 IVA_OTROS_A
                        //                ,0 RET_OTROS_A
                        //                ,CASE WHEN ca.idTrafico = 2 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(alm.sub,0) ELSE 0 END ELSE 0 END ALMACENAJES_M
                        //                ,CASE WHEN ca.idTrafico = 2 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(alm.iva,0) ELSE 0 END ELSE 0 END IVA_ALM_M
                        //                ,CASE WHEN ca.idTrafico = 2 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(alm.ret,0) ELSE 0 END ELSE 0 END RET_ALM_M
                        //                ,0 DEM_CON
                        //                ,0 IVA_DEM_CON_M
                        //                ,0 RET_DEM_COM_M
                        //                ,CASE WHEN ca.idTrafico = 2 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(desco.sub,0) ELSE 0 END ELSE 0 END DESC_M
                        //                ,CASE WHEN ca.idTrafico = 2 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(desco.iva,0) ELSE 0 END ELSE 0 END IVA_DESC_M
                        //                ,CASE WHEN ca.idTrafico = 2 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(desco.ret,0) ELSE 0 END ELSE 0 END RET_DESC_M
                        //                ,CASE WHEN ca.idTrafico = 2 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(mama.sub,0) ELSE 0 END ELSE 0 END MANE_MANI_M
                        //                ,CASE WHEN ca.idTrafico = 2 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(mama.iva,0) ELSE 0 END ELSE 0 END IVA_MANE_MANI_M
                        //                ,CASE WHEN ca.idTrafico = 2 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(mama.ret,0) ELSE 0 END ELSE 0 END RET_MANE_MANI_M
                        //    ,0 CUST_M
                        //    ,0 IVA_CUST_M
                        //    ,0 RET_CUST_M
                        //                ,CASE WHEN ca.idTrafico = 2 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(etiq.sub,0) ELSE 0 END ELSE 0 END ETIQ_M
                        //                ,CASE WHEN ca.idTrafico = 2 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(etiq.iva,0) ELSE 0 END ELSE 0 END IVA_ETIQ_M
                        //                ,CASE WHEN ca.idTrafico = 2 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(etiq.ret,0) ELSE 0 END ELSE 0 END RET_ETIQ_M
                        //                ,CASE WHEN ca.idTrafico = 2 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(flet.sub,0) ELSE 0 END ELSE 0 END FLET_T_M
                        //                ,CASE WHEN ca.idTrafico = 2 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(flet.iva,0) ELSE 0 END ELSE 0 END IVA_FLET_T_M
                        //                ,CASE WHEN ca.idTrafico = 2 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(flet.ret,0) ELSE 0 END ELSE 0 END RET_FLET_T_M
                        //                ,CASE WHEN ca.idTrafico = 2 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(dm.sub,0) ELSE 0 END ELSE 0 END MUELLA_M
                        //                ,CASE WHEN ca.idTrafico = 2 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(dm.iva,0) ELSE 0 END ELSE 0 END IVA_MUELLA_M
                        //                ,CASE WHEN ca.idTrafico = 2 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(dm.ret,0) ELSE 0 END ELSE 0 END RET_MUELLA_M
                        //    ,CASE WHEN ca.idTrafico = 2 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(rp.sub,0) ELSE 0 END ELSE 0 END PREV_M
                        //    ,CASE WHEN ca.idTrafico = 2 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(rp.iva,0) ELSE 0 END ELSE 0 END IVA_PREV_M
                        //    ,CASE WHEN ca.idTrafico = 2 THEN CASE WHEN tfti.noSerie LIKE '%T' THEN ISNULL(rp.ret,0) ELSE 0 END ELSE 0 END RET_PREV_M
                        //    ,0 SER_COM_M
                        //    ,0 IVA_SER_COM_M
                        //    ,0 RET_SER_COM_M
                        //                ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(ped.sub,0) ELSE 0 END PED_M
                        //                ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(ped.iva,0) ELSE 0 END IVA_PED_M
                        //                ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(ped.ret,0) ELSE 0 END  RET_PED_M
                        //                ,ISNULL(gas.sub,0)  GAS_PAT_M
                        //                ,ISNULL(gas.iva,0)  IVA_GAS_PAT_M
                        //                ,ISNULL(gas.ret,0)  RET_GAS_PAT_M
                        //                ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(hon.sub,0) ELSE 0 END HONOR
                        //                ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(hon.iva,0) ELSE 0 END IVA_HONOR
                        //                ,(SELECT CASE WHEN tov.idTipoOrdenVenta NOT IN (4,5,6,7) THEN (SELECT ISNULL(SUM(tsf.isr),0) FROM tServicioFactura tsf WHERE tsf.idFactura IN 
                        //                (SELECT idFactura FROM tFactura WHERE idSubReferencia=tsr.idSubReferencia)) ELSE 0 END) RET_ISR
                        //                ,(SELECT ISNULL(SUM(tdov.retencion),0) FROM tDetalleOrdenVenta tdov WHERE tdov.idOrdenVenta=tov.idOrdenVenta AND idTipoOrdenVenta=4) RET_IVA
                        //                ,(SELECT ISNULL(SUM(tdov.importe),0) FROM tDetalleOrdenVenta tdov WHERE tdov.idOrdenVenta=tov.idOrdenVenta) TOT_SIN_IVA
                        //                ,ISNULL(tov.total,0) TOT_CON_IVA
                        //                ,'0' NUM_PEDIMENTO
                        //                ,'0' NUM_PEDIMENTO
                        //                ,'0' NUM_PEDIMENTO
                        //                ,'0' NUM_PEDIMENTO
                        //                ,'0' NUM_PEDIMENTO
                        //                ,'0' NUM_PEDIMENTO
                        //                ,'0' NUM_PEDIMENTO
                        //                ,'0' NUM_PEDIMENTO
                        //                ,'0' NUM_PEDIMENTO
                        //                ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(sell.sub,0) ELSE 0 END Sellos
                        //                ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(sell.iva,0) ELSE 0 END Sellos_IVA
                        //                   ,'0' IVA_PEDIMENTO
                        //               FROM tSubReferencia tsr
                        //WITH (NOLOCK)
                        //            LEFT JOIN tPedimento tp ON tsr.idAduana=tp.idAduana AND tsr.idPatente=tp.idPatente AND tsr.pedimento=tp.pedimento
                        //            LEFT JOIN cClavesPedimento ccp ON ccp.idCvePedimento = tsr.idCvePedimento
                        //            LEFT JOIN cAduana ca ON ca.idAduana=tp.idAduana
                        //            LEFT JOIN cPatente cp ON cp.idPatente=tp.idPatente
                        //            INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idSubReferencia=tsr.idSubReferencia
                        //            INNER JOIN tFolioTransitorio tft ON tft.idFolioTransitorio=tftsr.idFolioTransitorio
                        //            INNER JOIN tOrdenVenta tov ON tov.idFolioTransitorio=tft.idFolioTransitorio
                        //            INNER JOIN (SELECT DISTINCT noFactura, fechaFactura, noSerie, folioOVNADSI FROM tFacturaTimbrador
                        //			WHERE noSerie NOT LIKE 'FN%') tfti
                        //                   ON tfti.folioOVNADSI = tov.folioOrdenVenta
                        //            --INNER JOIN tFactura tf ON tf.idSubReferencia = tsr.idSubReferencia
                        //            INNER JOIN tFacturaVenta_ION tfv
                        //                ON tfv.folioNadsi=tov.folioOrdenVenta AND cmmnt NOT LIKE '%CANCELACION%'
                        //            LEFT JOIN ((SELECT ISNULL(SUM(IMPORTE),0) total, idSubreferenciaN FROM tImpuesto WHERE idServicioContribucion = (
                        //                                SELECT idServicioContribucion FROM tServicioContribucion WHERE
                        //                                idContribucion = (SELECT idContribucion FROM cContribucion WHERE gravamen LIKE '%TRAMITE%')
                        //                                AND idClientePrimario IN (755)) 
                        //               AND idSubreferenciaN IS NOT NULL		
                        //               GROUP BY idSubreferenciaN)) dta
                        //             ON dta.idSubreferenciaN=tsr.idSubReferencia
                        //            LEFT JOIN ((SELECT ISNULL(SUM(IMPORTE),0) total, idSubreferenciaN FROM tImpuesto WHERE idServicioContribucion = (
                        //                                SELECT idServicioContribucion FROM tServicioContribucion WHERE
                        //                                idContribucion = (SELECT idContribucion FROM cContribucion WHERE gravamen LIKE '%COMPENSATORIA%')
                        //                                AND idClientePrimario IN (755)) 
                        //               AND idSubreferenciaN IS NOT NULL		
                        //               GROUP BY idSubreferenciaN)) cuoco
                        //             ON cuoco.idSubreferenciaN=tsr.idSubReferencia
                        //            LEFT JOIN ((SELECT ISNULL(SUM(IMPORTE),0) total, idSubreferenciaN FROM tImpuesto WHERE idServicioContribucion = (
                        //                                SELECT idServicioContribucion FROM tServicioContribucion WHERE
                        //                                idContribucion = (SELECT idContribucion FROM cContribucion WHERE gravamen = 'RECARGOS')
                        //                                AND idClientePrimario IN (755)) 
                        //               AND idSubreferenciaN IS NOT NULL		
                        //               GROUP BY idSubreferenciaN)) rec
                        //             ON rec.idSubreferenciaN=tsr.idSubReferencia
                        //            LEFT JOIN ((SELECT ISNULL(SUM(IMPORTE),0) total, idSubreferenciaN FROM tImpuesto WHERE idServicioContribucion = (
                        //                                SELECT idServicioContribucion FROM tServicioContribucion WHERE
                        //                                idContribucion IN (SELECT idContribucion FROM cContribucion WHERE gravamen LIKE 'PREV%')
                        //                                AND idClientePrimario IN (755)) 
                        //               AND idSubreferenciaN IS NOT NULL		
                        //               GROUP BY idSubreferenciaN)) prev
                        //             ON prev.idSubreferenciaN=tsr.idSubReferencia
                        //            LEFT JOIN ((SELECT ISNULL(SUM(IMPORTE),0) total, idSubreferenciaN FROM tImpuesto WHERE idServicioContribucion = (
                        //                                SELECT idServicioContribucion FROM tServicioContribucion WHERE
                        //                                idContribucion IN (SELECT idContribucion FROM cContribucion WHERE gravamen LIKE '%IMPTO%')
                        //                                AND idClientePrimario IN (755)) 
                        //               AND idSubreferenciaN IS NOT NULL		
                        //               GROUP BY idSubreferenciaN)) igige
                        //             ON igige.idSubreferenciaN=tsr.idSubReferencia
                        //            LEFT JOIN (SELECT SUM(tsf.subtotal) sub, SUM(tsf.iva) iva, SUM(tsf.retencion) ret, tsr.idSubReferencia
                        //               FROM tServicioFactura tsf
                        //               INNER JOIN tProvServicioConcepto tpsc ON tpsc.idProvServicioConcepto=tsf.idProvServicioConcepto
                        //                AND tpsc.idServicio IN (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion like '%ALMACENAJE%')
                        //               INNER JOIN tFactura tf ON tsf.idFactura=tf.idFactura
                        //               INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tf.idSubReferencia
                        //               WHERE tsr.idClienteContable IN (755)
                        //               GROUP BY tsr.idSubReferencia) alm
                        //             ON alm.idSubReferencia=tsr.idSubReferencia
                        //            LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
                        //               FROM tDetalleOrdenVenta tdov
                        //               INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
                        //               INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
                        //               INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
                        //               WHERE tdov.idServicio IN 
                        //               (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion like '%DESCONSOLIDACION%' OR cs.descripcion LIKE '%PAGO DE REVALIDACION%')
                        //               AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
                        //			AND tov.idEstatus=3
                        //               GROUP BY tsr.idSubReferencia) desco
                        //             ON desco.idSubReferencia=tsr.idSubReferencia
                        //            LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
                        //               FROM tDetalleOrdenVenta tdov
                        //               INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
                        //               INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
                        //               INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
                        //               WHERE tdov.idServicio IN 
                        //               (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion LIKE '%MANIOBRAS%')
                        //               AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
                        //			AND tov.idEstatus=3
                        //               GROUP BY tsr.idSubReferencia) mama
                        //             ON mama.idSubReferencia=tsr.idSubReferencia
                        //            LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
                        //               FROM tDetalleOrdenVenta tdov
                        //               INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
                        //               INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
                        //               INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
                        //               WHERE tdov.idServicio IN 
                        //               (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion LIKE '%ETIQUETADO%')
                        //               AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
                        //			AND tov.idEstatus=3
                        //               GROUP BY tsr.idSubReferencia) etiq
                        //             ON etiq.idSubReferencia=tsr.idSubReferencia
                        //            LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
                        //               FROM tDetalleOrdenVenta tdov
                        //               INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
                        //               INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
                        //               INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
                        //               WHERE tdov.idServicio IN 
                        //               (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion LIKE '%FLETE TERRESTRE%')
                        //               AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
                        //			AND tov.idEstatus=3
                        //               GROUP BY tsr.idSubReferencia) flet
                        //             ON flet.idSubReferencia=tsr.idSubReferencia
                        //            LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
                        //               FROM tDetalleOrdenVenta tdov
                        //               INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
                        //               INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
                        //               INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
                        //               WHERE tdov.idServicio IN 
                        //               (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion LIKE '%DERECHOS DE MUELLAJE%')
                        //               AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
                        //			AND tov.idEstatus=3
                        //               GROUP BY tsr.idSubReferencia) dm
                        //             ON dm.idSubReferencia=tsr.idSubReferencia
                        //            LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
                        //               FROM tDetalleOrdenVenta tdov
                        //               INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
                        //               INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
                        //               INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
                        //               WHERE tdov.idServicio IN 
                        //               (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion LIKE '%RECONOCIMIENTO PREVIO%')
                        //               AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
                        //			AND tov.idEstatus=3
                        //               GROUP BY tsr.idSubReferencia) rp
                        //             ON rp.idSubReferencia=tsr.idSubReferencia
                        //            LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
                        //               FROM tDetalleOrdenVenta tdov
                        //               INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
                        //               INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
                        //               INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
                        //               WHERE tdov.idServicio IN 
                        //               (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion LIKE '%VALIDACION DE PEDIMENTO%' OR cs.descripcion LIKE '%PROCESAMIENTO ELECTRONICO%')
                        //               AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
                        //			AND tov.idEstatus=3
                        //               GROUP BY tsr.idSubReferencia) ped
                        //             ON ped.idSubReferencia=tsr.idSubReferencia
                        //            LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
                        //               FROM tDetalleOrdenVenta tdov
                        //               INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
                        //               INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
                        //               INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
                        //               WHERE tdov.idServicio IN 
                        //               (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion LIKE '%GASTOS DE PATIO DE MANIOBRAS%'
                        //                                OR cs.descripcion LIKE '%RECIBO DE TRANSPORTADOR%')
                        //               AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
                        //			AND tov.idEstatus=3
                        //               GROUP BY tsr.idSubReferencia) gas
                        //             ON gas.idSubReferencia=tsr.idSubReferencia
                        //            LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
                        //               FROM tDetalleOrdenVenta tdov
                        //               INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
                        //               INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
                        //               INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
                        //               WHERE tdov.idServicio IN 
                        //               (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion LIKE '%SERVICIO DE COMERCIO EXTERIOR%' OR cs.descripcion 
                        //                                LIKE 'SERVICIOS DE COMERCIO EXTERIOR' OR cs.descripcion LIKE '%CONTRAPRESTACI%')
                        //               AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
                        //			AND tov.idEstatus=3
                        //               GROUP BY tsr.idSubReferencia) hon
                        //             ON hon.idSubReferencia=tsr.idSubReferencia
                        //            LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, tsr.idSubReferencia
                        //               FROM tDetalleOrdenVenta tdov
                        //               INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
                        //               INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
                        //               INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
                        //               WHERE tdov.idServicio IN 
                        //               (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion LIKE '%SELLO FISCAL%' OR cs.descripcion LIKE '%SELLOS DE CONTENEDOR%')
                        //               AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
                        //			AND tov.idEstatus=3
                        //               GROUP BY tsr.idSubReferencia) sell
                        //             ON sell.idSubReferencia=tsr.idSubReferencia
                        //            WHERE tsr.idClienteContable IN (755) AND tsr.idEstatusReferencia = 12
                        //               AND tfv.entry_datetime BETWEEN CONVERT(DATE,'" + objReferencia.sFechaInicio + "') AND CONVERT(DATETIME,'" + objReferencia.sFechaFin + @" 23:59:00') 
                        //               AND tsr.idAduana in (SELECT tuca.idAduana FROM tUsuarioComitenteAduana tuca WHERE tuca.idUsuarioComitente in 
                        //               (SELECT tuc.idUsuarioComitente FROM tUsuarioComitente tuc WHERE tuc.idUsuario =" + objReferencia.iIdUsuario + ")) " +
                        //"ORDER BY tfti.fechaFactura ASC, cp.patente+' '+tp.pedimento ASC, tov.idTipoOrdenVenta ASC";
                        #endregion



                        #region Consulta
                        sQuery = @"SELECT
	                        ISNULL(tfti.noFactura,'') NUM_FACTURA
                            ,ISNULL(REPLACE(CONVERT(VARCHAR(10),CONVERT(DATE,tfti.fechaFactura),105),'-',''),'') FECHA_FACTURA
                            ,ISNULL(ccp.cve,'') CLAVE_PEDIMENTO
                            ,ISNULL(cp.patente+' '+tp.pedimento,'') NUM_PEDIMENTO
                            ,CASE WHEN tov.idTipoOrdenVenta=4 THEN 'NGL2071211' ELSE 'NGL071211' END CUENTA

                            
                            ,CASE WHEN tov.idTipoOrdenVenta in(1,3) THEN ISNULL(dta.total,0) + ISNULL(dtaimd.tot,0) ELSE ISNULL(dta.total,0) + ISNULL(dtaim.tot,0) END DTA

                            ,ISNULL(cuoco.total,0) CUO_COMP
                            ,ISNULL(rec.total,0) RECARGOS
                            ,ISNULL(igige.total,0) IGI_IGE
                            ,ISNULL(prev.total,0) PREV
                            ,0 FLETES_A
                            ,0 IVA_FLETES_A
                            ,0 RET_FLETES_A
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(mani.sub,0) ELSE 0 END MANIOBRAS_A
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(mani.iva,0) ELSE 0 END IVA_MAN_A
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(mani.ret,0) ELSE 0 END RET_MAN_A
                            ,0 DEMORAS_A
                            ,0 IVA_DEM_A
                            ,0 RET_DEM_A
                            ,0 ALMACENAJES_A
                            ,0 IVA_ALM_A
                            ,0 RET_ALM_A
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN CASE WHEN ca.aduana != '430' THEN ISNULL(desca.sub,0) ELSE 0 END ELSE 0 END DESCONSOLIDACION_A
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN CASE WHEN ca.aduana != '430' THEN ISNULL(desca.iva,0) ELSE 0 END ELSE 0 END IVA_DES_A
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN CASE WHEN ca.aduana != '430' THEN ISNULL(desca.ret,0) ELSE 0 END ELSE 0 END RET_DES_A
                            ,0 MONTACARGAS_A
                            ,0 IVA_MONT_A
                            ,0 RET_MONT_A
                            ,0 RECYENT_A
                            ,0 IVA_RECYENT_A
                            ,0 RTE_RECYENT_A
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN CASE WHEN ca.aduana != '430' THEN ISNULL(previ.sub,0) ELSE 0 END ELSE 0 END PREVIO_A
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN CASE WHEN ca.aduana != '430' THEN ISNULL(previ.iva,0) ELSE 0 END ELSE 0 END IVA_PREVIO_A
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN CASE WHEN ca.aduana != '430' THEN ISNULL(previ.ret,0) ELSE 0 END ELSE 0 END RET_PREVIO_A
						   ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(ot.sub,0) WHEN tfti.noSerie LIKE '%CTA' THEN ISNULL(ott.sub,0) ELSE 0 END OTROS_A
                            ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(ot.iva,0) WHEN tfti.noSerie LIKE '%CTA' THEN ISNULL(ott.iva,0) ELSE 0 END IVA_OTROS_A
                            ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(ot.ret,0) WHEN tfti.noSerie LIKE '%CTA' THEN ISNULL(ott.ret,0) ELSE 0 END RET_OTROS_A
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(alm.sub,0) ELSE 0 END ALMACENAJES_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(alm.iva,0) ELSE 0 END IVA_ALM_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(alm.ret,0) ELSE 0 END RET_ALM_M
                            ,0 DEM_CON
                            ,0 IVA_DEM_CON_M
                            ,0 RET_DEM_COM_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN CASE WHEN ca.aduana = '430' THEN ISNULL(descm.sub,0) ELSE 0 END ELSE 0 END DESC_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN CASE WHEN ca.aduana = '430' THEN ISNULL(descm.iva,0) ELSE 0 END ELSE 0 END IVA_DESC_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN CASE WHEN ca.aduana = '430' THEN ISNULL(descm.ret,0) ELSE 0 END ELSE 0 END RET_DESC_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(manemani.sub,0) ELSE 0 END MANE_MANI_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(manemani.iva,0) ELSE 0 END IVA_MANE_MANI_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(manemani.ret,0) ELSE 0 END RET_MANE_MANI_M
                            ,0 CUST_M
                            ,0 IVA_CUST_M
                            ,0 RET_CUST_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(etiq.sub,0) ELSE 0 END ETIQ_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(etiq.iva,0) ELSE 0 END IVA_ETIQ_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(etiq.ret,0) ELSE 0 END RET_ETIQ_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(flet.sub,0) ELSE 0 END FLET_T_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(flet.iva,0) ELSE 0 END IVA_FLET_T_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(flet.ret,0) ELSE 0 END RET_FLET_T_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(muell.sub,0) ELSE 0 END MUELLA_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(muell.iva,0) ELSE 0 END IVA_MUELLA_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(muell.ret,0) ELSE 0 END RET_MUELLA_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN CASE WHEN ca.aduana = '430' THEN ISNULL(previ.sub,0) ELSE 0 END ELSE 0 END PREV_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN CASE WHEN ca.aduana = '430' THEN ISNULL(previ.iva,0) ELSE 0 END ELSE 0 END IVA_PREV_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN CASE WHEN ca.aduana = '430' THEN ISNULL(previ.ret,0) ELSE 0 END ELSE 0 END RET_PREV_M
                            ,0 SER_COM_M
                            ,0 IVA_SER_COM_M
                            ,0 RET_SER_COM_M
                            ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(ped.sub,0) ELSE 0 END PED_M
                            ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(ped.iva,0) ELSE 0 END IVA_PED_M
                            ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(ped.ret,0) ELSE 0 END RET_PED_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(gaspat.sub,0) ELSE 0 END GAS_PAT_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(gaspat.iva,0) ELSE 0 END IVA_GAS_PAT_M
                            ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(gaspat.ret,0) ELSE 0 END RET_GAS_PAT_M
                            ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(hon.sub,0) ELSE 0 END HONOR
                            ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(hon.iva,0) ELSE 0 END IVA_HONOR
                            ,(SELECT CASE WHEN tov.idTipoOrdenVenta NOT IN (4,5,6,7) THEN (SELECT ISNULL(SUM(tsf.isr),0) FROM tServicioFactura tsf WHERE tsf.idFactura IN
                            (SELECT idFactura FROM tFactura WHERE idSubReferencia=tsr.idSubReferencia)) ELSE 0 END) RET_ISR
                            ,(SELECT ISNULL(SUM(tdov.retencion),0.00) FROM tDetalleOrdenVenta tdov WHERE tdov.idOrdenVenta=tov.idOrdenVenta AND idTipoOrdenVenta=4) RET_IVA
                            ,(SELECT ISNULL(SUM(tdov.importe),0.00) FROM tDetalleOrdenVenta tdov WHERE tdov.idOrdenVenta=tov.idOrdenVenta) TOT_SIN_IVA
                            ,ISNULL(tov.total,0.00) TOT_CON_IVA
                            ,'0' NUM_PEDIMENTO
                            ,'0' NUM_PEDIMENTO
                            ,'0' NUM_PEDIMENTO
                            ,'0' NUM_PEDIMENTO
                            ,'0' NUM_PEDIMENTO
                            ,'0' NUM_PEDIMENTO
                            ,'0' NUM_PEDIMENTO
                            ,'0' NUM_PEDIMENTO
                            ,'0' NUM_PEDIMENTO
                            ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(sell.sub,0.00) ELSE 0.00 END Sellos
                            ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(sell.iva,0.00) ELSE 0.00 END Sellos_IVA
                            ,'0' IVA_PEDIMENTO
                        FROM tSubReferencia tsr
					    WITH (NOLOCK)
	                    LEFT JOIN tPedimento tp ON tsr.idAduana=tp.idAduana AND tsr.idPatente=tp.idPatente AND tsr.pedimento=tp.pedimento
	                    LEFT JOIN cClavesPedimento ccp ON ccp.idCvePedimento = tsr.idCvePedimento
	                    LEFT JOIN cAduana ca ON ca.idAduana=tp.idAduana
	                    LEFT JOIN cPatente cp ON cp.idPatente=tp.idPatente
	                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idSubReferencia=tsr.idSubReferencia
	                    INNER JOIN tFolioTransitorio tft ON tft.idFolioTransitorio=tftsr.idFolioTransitorio
	                    INNER JOIN tOrdenVenta tov ON tov.idFolioTransitorio=tft.idFolioTransitorio
	                    INNER JOIN (SELECT DISTINCT substring(noFactura, patindex('%[^0]%',noFactura), (len(noFactura)-patindex('%[^0]%',noFactura))+1) as noFactura, fechaFactura, noSerie, folioOVNADSI FROM tFacturaTimbrador
								    WHERE noSerie NOT LIKE 'FN%' group by folioOVNADSI,noFactura,noSerie,fechaFactura) tfti
                            ON tfti.folioOVNADSI = tov.folioOrdenVenta
	                    --INNER JOIN tFactura tf ON tf.idSubReferencia = tsr.idSubReferencia
	                    --INNER JOIN tFacturaVenta_ION tfv
	                    --    ON tfv.folioNadsi=tov.folioOrdenVenta AND cmmnt NOT LIKE '%CANCELACION%' AND tfti.noSerie != 'FVCO'
					    LEFT JOIN ((SELECT ISNULL(SUM(IMPORTE),0) total, idSubreferenciaN FROM tImpuesto WHERE idServicioContribucion = (
	                                        SELECT idServicioContribucion FROM tServicioContribucion WHERE
	                                        idContribucion = (SELECT idContribucion FROM cContribucion WHERE gravamen LIKE '%TRAMITE%')
	                                        AND idClientePrimario IN (755)) 
				                    AND idSubreferenciaN IS NOT NULL		
				                    GROUP BY idSubreferenciaN)) dta
		                    ON dta.idSubreferenciaN=tsr.idSubReferencia
	                    LEFT JOIN ((SELECT ISNULL(SUM(IMPORTE),0) total, idSubreferenciaN FROM tImpuesto WHERE idServicioContribucion = (
	                                        SELECT idServicioContribucion FROM tServicioContribucion WHERE
	                                        idContribucion = (SELECT idContribucion FROM cContribucion WHERE gravamen LIKE '%COMPENSATORIA%')
	                                        AND idClientePrimario IN (755)) 
				                    AND idSubreferenciaN IS NOT NULL		
				                    GROUP BY idSubreferenciaN)) cuoco
		                    ON cuoco.idSubreferenciaN=tsr.idSubReferencia
	                    LEFT JOIN ((SELECT ISNULL(SUM(IMPORTE),0) total, idSubreferenciaN FROM tImpuesto WHERE idServicioContribucion = (
	                                        SELECT idServicioContribucion FROM tServicioContribucion WHERE
	                                        idContribucion = (SELECT idContribucion FROM cContribucion WHERE gravamen = 'RECARGOS')
	                                        AND idClientePrimario IN (755)) 
				                    AND idSubreferenciaN IS NOT NULL		
				                    GROUP BY idSubreferenciaN)) rec
		                    ON rec.idSubreferenciaN=tsr.idSubReferencia
	                    LEFT JOIN ((SELECT ISNULL(SUM(IMPORTE),0) total, idSubreferenciaN FROM tImpuesto WHERE idServicioContribucion = (
	                                        SELECT idServicioContribucion FROM tServicioContribucion WHERE
	                                        idContribucion IN (SELECT idContribucion FROM cContribucion WHERE gravamen LIKE 'PREV%')
	                                        AND idClientePrimario IN (755)) 
				                    AND idSubreferenciaN IS NOT NULL		
				                    GROUP BY idSubreferenciaN)) prev
		                    ON prev.idSubreferenciaN=tsr.idSubReferencia
	                    LEFT JOIN ((SELECT ISNULL(SUM(IMPORTE),0) total, idSubreferenciaN FROM tImpuesto WHERE idServicioContribucion = (
	                                        SELECT idServicioContribucion FROM tServicioContribucion WHERE
	                                        idContribucion IN (SELECT idContribucion FROM cContribucion WHERE gravamen LIKE '%IMPTO%')
	                                        AND idClientePrimario IN (755)) 
				                    AND idSubreferenciaN IS NOT NULL		
				                    GROUP BY idSubreferenciaN)) igige
		                    ON igige.idSubreferenciaN=tsr.idSubReferencia
	                    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.idServicio IN 
				                    (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion LIKE '%ALMACENAJE%')
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatus IN (3,8)
				                    GROUP BY tsr.idSubReferencia) alm --ALMACENAJES_M
		                    ON alm.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.idServicio IN 
				                    (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion LIKE '%DESCONSOLIDACION%')
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatus IN (3,8)
				                    GROUP BY tsr.idSubReferencia) descm --DESC_M
		                    ON descm.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.idServicio IN 
				                    (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion LIKE '%PAGO DE REVALIDACION%' OR
                                    cs.descripcion LIKE '%DESCONSOLIDACION%')
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatus IN (3,8)
				                    GROUP BY tsr.idSubReferencia) desca --DESCONSOLIDACION_A
		                    ON desca.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.total) tot, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.idServicio IN 
				                    (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion LIKE  '%IMPUESTOS ADUANALES%')
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatus IN (3,8)
				                    GROUP BY tsr.idSubReferencia) dtaim --DTA
		                    ON dtaim.idSubReferencia=tsr.idSubReferencia
						LEFT JOIN (SELECT SUM(tdov.total) tot, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.idServicio IN 
				                    (SELECT cs.idServicio FROM cServicio cs WHERE  cs.descripcion='SERVICIOS EXTRAORDINARIOS')
				                    AND tsr.idClienteContable IN (755) AND tdov.idTipoOrden in(1,3)
								    AND tov.idEstatus IN (3,8)
				                    GROUP BY tsr.idSubReferencia) dtaimd --DTA
		                    ON dtaimd.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.idServicio IN 
				                    (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion LIKE '%ETIQUETADO%')
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatus IN (3,8)
				                    GROUP BY tsr.idSubReferencia) etiq --ETIQ_M
		                    ON etiq.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.idServicio IN 
				                    (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion LIKE '%FLETE TERRESTRE%')
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatus IN (3,8)
				                    GROUP BY tsr.idSubReferencia) flet --FLET_T_M
		                    ON flet.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.idServicio IN 
				                    (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion='GASTOS DE PATIO DE MANIOBRAS')
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatus IN (3,8)
				                    GROUP BY tsr.idSubReferencia) gaspat --GAS_PAT_M
		                    ON gaspat.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.idServicio IN 
				                    (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion LIKE '%SERVICIO DE COMERCIO EXTERIOR%' OR cs.descripcion 
	                                        LIKE 'SERVICIOS DE COMERCIO EXTERIOR' OR cs.descripcion LIKE '%CONTRAPRESTACI%')
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatus IN (3,8)
				                    GROUP BY tsr.idSubReferencia) hon --HONOR
		                    ON hon.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.idServicio IN 
				                    (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion LIKE '%MANEJO Y MANIOBRAS%')
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatus IN (3,8)
				                    GROUP BY tsr.idSubReferencia) manemani --MANE_MANI_M
		                    ON manemani.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.idServicio IN 
				                    (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion = 'MANIOBRAS' 
									    OR cs.descripcion = 'RECIBO DE TRANSPORTADOR')
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatus IN (3,8)
				                    GROUP BY tsr.idSubReferencia) mani --MANIOBRAS_A
		                    ON mani.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.idServicio IN 
				                    (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion = 'DERECHOS DE MUELLAJE')
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatus IN (3,8)
				                    GROUP BY tsr.idSubReferencia) muell --MUELLA_M
		                    ON muell.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.idServicio IN 
				                    (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion = 'PROCESAMIENTO ELECTRONICO')
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatus IN (3,8)
				                    GROUP BY tsr.idSubReferencia) ped --PED_M
		                    ON ped.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.idServicio IN 
				                    (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion = 'RECONOCIMIENTO PREVIO')
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatus IN (3,8)
				                    GROUP BY tsr.idSubReferencia) previ --previo
		                    ON previ.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.idServicio IN 
				                    (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion = 'SELLO FISCAL' OR
									    cs.descripcion like 'SELLOS DE CONTENEDOR%')
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatus IN (3,8)
				                    GROUP BY tsr.idSubReferencia) sell --Sellos
		                    ON sell.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.idServicio IN 
				                    (SELECT cs.idServicio FROM cServicio cs WHERE cs.descripcion = 'VALIDACION DE PEDIMENTO')
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatus IN (3,8)
				                    GROUP BY tsr.idSubReferencia) ot --SELLOS
		                    ON ot.idSubReferencia=tsr.idSubReferencia
						LEFT JOIN (
									SELECT SUM(tdov.importe) sub, SUM(tdov.iva) iva, SUM(tdov.retencion) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.idServicio IN 
				                    (SELECT cs.idServicio FROM cServicio cs WHERE  cs.descripcion = 'SERVICIO LOGISTICO'
                                        or cveSunServicio='CGT000006')
				                    AND tsr.idClienteContable IN (755) AND tdov.idTipoOrden = 3
								    AND tov.idEstatus IN (3,8)
				                    GROUP BY tsr.idSubReferencia) ott --Otros Gastos
						 ON ott.idSubReferencia=tsr.idSubReferencia
	                    WHERE tsr.idClienteContable IN (755) AND tsr.idEstatusReferencia = 12
                        AND tfti.fechaFactura BETWEEN CONVERT(DATE,'" + objReferencia.sFechaInicio + "') AND CONVERT(DATETIME,'" + objReferencia.sFechaFin + @" 23:59:00') " +
                        @"AND tsr.idAduana in ";
                        if (objReferencia.sAduana == "null")
                        {
                            sQuery = sQuery + @"(SELECT tuca.idAduana FROM tUsuarioComitenteAduana tuca WHERE tuca.idUsuarioComitente in 
                                            (SELECT tuc.idUsuarioComitente FROM tUsuarioComitente tuc WHERE tuc.idUsuario = " + objReferencia.iIdUsuario + "))";
                        }
                        else
                        {
                            sQuery = sQuery + "(" + objReferencia.sAduana + ")";
                        }
                        sQuery = sQuery + @"
                                        ORDER BY  cp.patente+' '+tp.pedimento ASC, tfti.fechaFactura ASC, tov.idTipoOrdenVenta ASC";
                        #endregion

                        // Coloca datos de consulta en Datatable
                        objDatos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);

                    }
                    else
                    {
                        #region Consulta NADSI_REP
                        sQuery = @"SELECT
	                        ISNULL(tfti.noFactura,'') NUM_FACTURA
	                        ,ISNULL(REPLACE(CONVERT(VARCHAR(10),CONVERT(DATE,tfti.fechaFactura),105),'-',''),'') FECHA_FACTURA
	                        ,ISNULL(tsr.cve,'') CLAVE_PEDIMENTO
	                        ,ISNULL(tp.patente+' '+tp.pedimento,'') NUM_PEDIMENTO
	                        ,CASE WHEN tov.idTipoOrdenVenta=4 THEN 'NGL2071211' ELSE 'NGL071211' END CUENTA
	                         ,CASE WHEN tov.idTipoOrdenVenta = 3 THEN ISNULL(dta.total,0) + ISNULL(dtaimd.tot,0) ELSE ISNULL(dta.total,0) + ISNULL(dtaim.tot,0) END DTA
	                        ,ISNULL(cuoco.total,0) CUO_COMP
	                        ,ISNULL(rec.total,0) RECARGOS
	                        ,ISNULL(igige.total,0) IGI_IGE
	                        ,ISNULL(prev.total,0) PREV
                            ,0 FLETES_A
                            ,0 IVA_FLETES_A
                            ,0 RET_FLETES_A
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(mani.sub,0) ELSE 0 END MANIOBRAS_A
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN ISNULL(mani.iva,0) ELSE 0 END IVA_MAN_A
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN ISNULL(mani.ret,0) ELSE 0 END RET_MAN_A
	                        ,0 DEMORAS_A
	                        ,0 IVA_DEM_A
	                        ,0 RET_DEM_A
	                        ,0 ALMACENAJES_A
	                        ,0 IVA_ALM_A
	                        ,0 RET_ALM_A
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN CASE WHEN tp.aduana != '430' THEN ISNULL(desca.sub,0) ELSE 0 END ELSE 0 END DESCONSOLIDACION_A
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN CASE WHEN tp.aduana != '430' THEN ISNULL(desca.iva,0) ELSE 0 END ELSE 0 END IVA_DES_A
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN CASE WHEN tp.aduana != '430' THEN ISNULL(desca.ret,0) ELSE 0 END ELSE 0 END  RET_DES_A
	                        ,0 MONTACARGAS_A
	                        ,0 IVA_MONT_A
	                        ,0 RET_MONT_A
	                        ,0 RECYENT_A
	                        ,0 IVA_RECYENT_A
	                        ,0 RTE_RECYENT_A
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN CASE WHEN tp.aduana != '430' THEN ISNULL(previ.sub,0) ELSE 0 END ELSE 0 END PREVIO_A
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN CASE WHEN tp.aduana != '430' THEN ISNULL(previ.iva,0) ELSE 0 END ELSE 0 END IVA_PREVIO_A
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN CASE WHEN tp.aduana != '430' THEN ISNULL(previ.ret,0) ELSE 0 END ELSE 0 END RET_PREVIO_A
						   
                            ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(ot.sub,0) WHEN tfti.noSerie LIKE '%CTA' THEN ISNULL(ott.sub,0) ELSE 0 END OTROS_A
                            ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(ot.iva,0) WHEN tfti.noSerie LIKE '%CTA' THEN ISNULL(ott.iva,0) ELSE 0 END IVA_OTROS_A
                            ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(ot.ret,0) WHEN tfti.noSerie LIKE '%CTA' THEN ISNULL(ott.ret,0) ELSE 0 END RET_OTROS_A

	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN ISNULL(alm.sub,0) ELSE 0 END ALMACENAJES_M
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN ISNULL(alm.iva,0) ELSE 0 END IVA_ALM_M
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN ISNULL(alm.ret,0) ELSE 0 END RET_ALM_M
	                        ,0 DEM_CON
	                        ,0 IVA_DEM_CON_M
	                        ,0 RET_DEM_COM_M
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN CASE WHEN tp.aduana = '430' THEN ISNULL(descm.sub,0) ELSE 0 END ELSE 0 END DESC_M
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN CASE WHEN tp.aduana = '430' THEN ISNULL(descm.iva,0) ELSE 0 END ELSE 0 END IVA_DESC_M
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN CASE WHEN tp.aduana = '430' THEN ISNULL(descm.ret,0) ELSE 0 END ELSE 0 END RET_DESC_M
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN ISNULL(manemani.sub,0) ELSE 0 END MANE_MANI_M
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN ISNULL(manemani.iva,0) ELSE 0 END IVA_MANE_MANI_M
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN ISNULL(manemani.ret,0) ELSE 0 END RET_MANE_MANI_M
					        ,0 CUST_M
					        ,0 IVA_CUST_M
					        ,0 RET_CUST_M
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN ISNULL(etiq.sub,0) ELSE 0 END ETIQ_M
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN ISNULL(etiq.iva,0) ELSE 0 END IVA_ETIQ_M
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN ISNULL(etiq.ret,0) ELSE 0 END RET_ETIQ_M
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN ISNULL(flet.sub,0) ELSE 0 END FLET_T_M
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN ISNULL(flet.iva,0) ELSE 0 END IVA_FLET_T_M
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN ISNULL(flet.ret,0) ELSE 0 END RET_FLET_T_M
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN ISNULL(muell.sub,0) ELSE 0 END MUELLA_M
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN ISNULL(muell.iva,0) ELSE 0 END IVA_MUELLA_M
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN ISNULL(muell.ret,0) ELSE 0 END RET_MUELLA_M
					        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN CASE WHEN tp.aduana = '430' THEN ISNULL(previ.sub,0) ELSE 0 END ELSE 0 END PREV_M
					        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN CASE WHEN tp.aduana = '430' THEN ISNULL(previ.iva,0) ELSE 0 END ELSE 0 END IVA_PREV_M
					        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA'  THEN CASE WHEN tp.aduana = '430' THEN ISNULL(previ.ret,0) ELSE 0 END ELSE 0 END RET_PREV_M
					        ,0 SER_COM_M
					        ,0 IVA_SER_COM_M
					        ,0 RET_SER_COM_M
	                        ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(ped.sub,0) ELSE 0 END PED_M
	                        ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(ped.iva,0) ELSE 0 END IVA_PED_M
	                        ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(ped.ret,0) ELSE 0 END  RET_PED_M
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(gaspat.sub,0) ELSE 0 END GAS_PAT_M
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(gaspat.iva,0) ELSE 0 END IVA_GAS_PAT_M
	                        ,CASE WHEN tfti.noSerie LIKE '%T' OR tfti.noSerie = 'CTA' THEN ISNULL(gaspat.ret,0) ELSE 0 END RET_GAS_PAT_M
	                        ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(hon.sub,0) ELSE 0 END HONOR
	                        ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(hon.iva,0) ELSE 0 END IVA_HONOR
	                        ,(SELECT CASE WHEN tov.idTipoOrdenVenta NOT IN (4,5,6,7) THEN (SELECT ISNULL(SUM(tsf.isr),0) FROM tServicioFactura tsf WHERE tsf.idFactura IN 
	                        (SELECT idFactura FROM tFactura WHERE idSubReferencia=tsr.idSubReferencia)) ELSE 0 END) RET_ISR
	                        ,(SELECT ISNULL(SUM(tdov.retencion_TDOV),0.00) FROM tDetalleOrdenVenta tdov WHERE tdov.idOrdenVenta=tov.idOrdenVenta AND idTipoOrdenVenta=4) RET_IVA
	                        ,(SELECT ISNULL(SUM(tdov.importe),0.00) FROM tDetalleOrdenVenta tdov WHERE tdov.idOrdenVenta=tov.idOrdenVenta) TOT_SIN_IVA
	                        ,ISNULL(tov.total,0.00) TOT_CON_IVA
	                        ,'0' NUM_PEDIMENTO
	                        ,'0' NUM_PEDIMENTO
	                        ,'0' NUM_PEDIMENTO
	                        ,'0' NUM_PEDIMENTO
	                        ,'0' NUM_PEDIMENTO
	                        ,'0' NUM_PEDIMENTO
	                        ,'0' NUM_PEDIMENTO
	                        ,'0' NUM_PEDIMENTO
	                        ,'0' NUM_PEDIMENTO
	                        ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(sell.sub,0.00) ELSE 0.00 END Sellos
	                        ,CASE WHEN tfti.noSerie LIKE '%H' THEN ISNULL(sell.iva,0.00) ELSE 0.00 END Sellos_IVA
                            ,'0' IVA_PEDIMENTO
                        FROM tSubReferencia tsr
					    WITH (NOLOCK)
	                    LEFT JOIN tPedimento tp ON tsr.idAduana=tp.idAduana AND tsr.idPatente=tp.idPatente AND tsr.pedimento=tp.pedimento
	                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idSubReferencia=tsr.idSubReferencia
	                    INNER JOIN tFolioTransitorio tft ON tft.idFolioTransitorio=tftsr.idFolioTransitorio
	                    INNER JOIN tOrdenVenta tov ON tov.idFolioTransitorio=tft.idFolioTransitorio
	                    INNER JOIN (SELECT DISTINCT noFactura, fechaFactura, noSerie, folioOVNADSI FROM tFacturaTimbrador
								    WHERE noSerie NOT LIKE 'FN%') tfti
                            ON tfti.folioOVNADSI = tov.folioOrdenVenta
	                    --INNER JOIN tFactura tf ON tf.idSubReferencia = tsr.idSubReferencia
	                    INNER JOIN tFacturaVenta_ION tfv
	                        ON tfv.folioNadsi=tov.folioOrdenVenta AND cmmnt NOT LIKE '%CANCELACION%'
					    LEFT JOIN ((SELECT ISNULL(SUM(IMPORTE),0) total, idSubreferenciaN FROM tImpuesto WHERE idServicioContribucion = (
	                                        SELECT idServicioContribucion FROM tServicioContribucion WHERE gravamen LIKE '%TRAMITE%'
	                                        AND idClientePrimario IN (755)) 
				                    AND idSubreferenciaN IS NOT NULL		
				                    GROUP BY idSubreferenciaN)) dta
		                    ON dta.idSubreferenciaN=tsr.idSubReferencia
	                    LEFT JOIN ((SELECT ISNULL(SUM(IMPORTE),0) total, idSubreferenciaN FROM tImpuesto WHERE idServicioContribucion = (
	                                        SELECT idServicioContribucion FROM tServicioContribucion WHERE gravamen LIKE '%COMPENSATORIA%'
	                                        AND idClientePrimario IN (755)) 
				                    AND idSubreferenciaN IS NOT NULL		
				                    GROUP BY idSubreferenciaN)) cuoco
		                    ON cuoco.idSubreferenciaN=tsr.idSubReferencia
	                    LEFT JOIN ((SELECT ISNULL(SUM(IMPORTE),0) total, idSubreferenciaN FROM tImpuesto WHERE idServicioContribucion = (
	                                        SELECT idServicioContribucion FROM tServicioContribucion WHERE gravamen = 'RECARGOS'
	                                        AND idClientePrimario IN (755)) 
				                    AND idSubreferenciaN IS NOT NULL		
				                    GROUP BY idSubreferenciaN)) rec
		                    ON rec.idSubreferenciaN=tsr.idSubReferencia
	                    LEFT JOIN ((SELECT ISNULL(SUM(IMPORTE),0) total, idSubreferenciaN FROM tImpuesto WHERE idServicioContribucion = (
	                                        SELECT idServicioContribucion FROM tServicioContribucion WHERE gravamen LIKE 'PREV%'
	                                        AND idClientePrimario IN (755)) 
				                    AND idSubreferenciaN IS NOT NULL		
				                    GROUP BY idSubreferenciaN)) prev
		                    ON prev.idSubreferenciaN=tsr.idSubReferencia
	                    LEFT JOIN ((SELECT ISNULL(SUM(IMPORTE),0) total, idSubreferenciaN FROM tImpuesto WHERE idServicioContribucion = (
	                                        SELECT idServicioContribucion FROM tServicioContribucion WHERE gravamen LIKE '%IMPTO%'
	                                        AND idClientePrimario IN (755)) 
				                    AND idSubreferenciaN IS NOT NULL		
				                    GROUP BY idSubreferenciaN)) igige
		                    ON igige.idSubreferenciaN=tsr.idSubReferencia
	                    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva_TDOV) iva, SUM(tdov.retencion_TDOV) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.descripcion LIKE '%ALMACENAJE%'
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatusOrdenVenta IN (3,8)
				                    GROUP BY tsr.idSubReferencia) alm --ALMACENAJES_M
		                    ON alm.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva_TDOV) iva, SUM(tdov.retencion_TDOV) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.descripcion LIKE '%DESCONSOLIDACION%'
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatusOrdenVenta IN (3,8)
				                    GROUP BY tsr.idSubReferencia) descm --DESC_M
		                    ON descm.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva_TDOV) iva, SUM(tdov.retencion_TDOV) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.descripcion LIKE '%PAGO DE REVALIDACION%' OR
                                    tdov.descripcion LIKE '%DESCONSOLIDACION%'
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatusOrdenVenta IN (3,8)
				                    GROUP BY tsr.idSubReferencia) desca --DESCONSOLIDACION_A
		                    ON desca.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.total) tot, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.descripcion LIKE '%IMPUESTOS ADUANALES%' OR tdov.cveSunServicio = 'CGT000123'
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatusOrdenVenta IN (3,8)
				                    GROUP BY tsr.idSubReferencia) dtaim --DTA
		                    ON dtaim.idSubReferencia=tsr.idSubReferencia

                        LEFT JOIN (SELECT SUM(tdov.total) tot, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.descripcion LIKE 'SERVICIOS EXTRAORDINARIOS'
				                    AND tsr.idClienteContable IN (755) AND tdov.idTipoOrden = 3
								    AND tov.idEstatusOrdenVenta IN (3,8)
				                    GROUP BY tsr.idSubReferencia) dtaimd --DTA
		                    ON dtaimd.idSubReferencia=tsr.idSubReferencia

					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva_TDOV) iva, SUM(tdov.retencion_TDOV) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.descripcion LIKE '%ETIQUETADO%'
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatusOrdenVenta IN (3,8)
				                    GROUP BY tsr.idSubReferencia) etiq --ETIQ_M
		                    ON etiq.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva_TDOV) iva, SUM(tdov.retencion_TDOV) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.descripcion LIKE '%FLETE TERRESTRE%'
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatusOrdenVenta IN (3,8)
				                    GROUP BY tsr.idSubReferencia) flet --FLET_T_M
		                    ON flet.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva_TDOV) iva, SUM(tdov.retencion_TDOV) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.descripcion LIKE '%GASTOS DE PATIO DE MANIOBRAS%'
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatusOrdenVenta IN (3,8)
				                    GROUP BY tsr.idSubReferencia) gaspat --GAS_PAT_M
		                    ON gaspat.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva_TDOV) iva, SUM(tdov.retencion_TDOV) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.descripcion LIKE '%SERVICIO DE COMERCIO EXTERIOR%' OR tdov.descripcion 
	                                        LIKE 'SERVICIOS DE COMERCIO EXTERIOR' OR tdov.descripcion LIKE '%CONTRAPRESTACI%'
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatusOrdenVenta IN (3,8)
				                    GROUP BY tsr.idSubReferencia) hon --HONOR
		                    ON hon.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva_TDOV) iva, SUM(tdov.retencion_TDOV) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.descripcion LIKE '%MANEJO Y MANIOBRAS%'
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatusOrdenVenta IN (3,8)
				                    GROUP BY tsr.idSubReferencia) manemani --MANE_MANI_M
		                    ON manemani.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva_TDOV) iva, SUM(tdov.retencion_TDOV) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.descripcion = 'MANIOBRAS' 
									    OR tdov.descripcion = 'RECIBO DE TRANSPORTADOR'
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatusOrdenVenta IN (3,8)
				                    GROUP BY tsr.idSubReferencia) mani --MANIOBRAS_A
		                    ON mani.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva_TDOV) iva, SUM(tdov.retencion_TDOV) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.descripcion = 'DERECHOS DE MUELLAJE'
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatusOrdenVenta IN (3,8)
				                    GROUP BY tsr.idSubReferencia) muell --MUELLA_M
		                    ON muell.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva_TDOV) iva, SUM(tdov.retencion_TDOV) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.descripcion = 'PROCESAMIENTO ELECTRONICO'
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatusOrdenVenta IN (3,8)
				                    GROUP BY tsr.idSubReferencia) ped --PED_M
		                    ON ped.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva_TDOV) iva, SUM(tdov.retencion_TDOV) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.descripcion = 'RECONOCIMIENTO PREVIO'
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatusOrdenVenta IN (3,8)
				                    GROUP BY tsr.idSubReferencia) previ --previo
		                    ON previ.idSubReferencia=tsr.idSubReferencia
					    LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva_TDOV) iva, SUM(tdov.retencion_TDOV) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE (tdov.descripcion = 'SELLO FISCAL' OR
									    tdov.descripcion like 'SELLOS DE CONTENEDOR%')
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatusOrdenVenta IN (3,8)
				                    GROUP BY tsr.idSubReferencia) sell --Sellos
		                    ON sell.idSubReferencia=tsr.idSubReferencia

                        LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva_TDOV) iva, SUM(tdov.retencion_TDOV) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.descripcion = 'VALIDACION DE PEDIMENTO' OR tdov.cveSunServicio = 'CGT000181'
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatusOrdenVenta IN (3,8)
				                    GROUP BY tsr.idSubReferencia) ot --Sellos
		                    ON ot.idSubReferencia=tsr.idSubReferencia
						LEFT JOIN (SELECT SUM(tdov.importe) sub, SUM(tdov.iva_TDOV) iva, SUM(tdov.retencion_TDOV) ret, tsr.idSubReferencia
				                    FROM tDetalleOrdenVenta tdov
				                    INNER JOIN tOrdenVenta tov ON tov.idOrdenVenta=tdov.idOrdenVenta
				                    INNER JOIN tFolioTransitorioSubReferencia tftsr ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
				                    INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tftsr.idSubReferencia
				                    WHERE tdov.descripcion = 'SERVICIO LOGISTICO'
				                    AND tsr.idClienteContable IN (755) --AND tdov.idTipoOrden = 4
								    AND tov.idEstatusOrdenVenta IN (3,8)
				                    GROUP BY tsr.idSubReferencia) ott --Otros Gastos
						 ON ott.idSubReferencia=tsr.idSubReferencia

	                    WHERE tsr.idClienteContable IN (755) AND tsr.idEstatusReferencia = 12
                        AND tfv.entry_datetime BETWEEN CONVERT(DATE,'" + objReferencia.sFechaInicio + "') AND CONVERT(DATETIME,'" + objReferencia.sFechaFin + @" 23:59:00') " +
                        @"AND tsr.idAduana in ";
                        if (objReferencia.sAduana == "null")
                        {
                            sQuery = sQuery + @"(SELECT tuca.idAduana FROM tUsuarioComitenteAduana tuca WHERE tuca.idUsuarioComitente in 
                                            (SELECT tuc.idUsuarioComitente FROM tUsuarioComitente tuc WHERE tuc.idUsuario = " + objReferencia.iIdUsuario + "))";
                        }
                        else
                        {
                            sQuery = sQuery + "(" + objReferencia.sAduana + ")";
                        }
                        sQuery = sQuery + @"
                                        ORDER BY  cp.patente+' '+tp.pedimento ASC, tfti.fechaFactura ASC, tov.idTipoOrdenVenta ASC";
                        #endregion 

                        Conexion_Consulta objConexion_Consulta = new Conexion_Consulta();
                        // Coloca datos de consulta en Datatable.
                        objDatos = objConexion_Consulta.ejecutarConsultaRegistroMultiplesData(sQuery);

                    }


                    // Se obtiene el número de filas que contiene el datable
                    numFilas = objDatos.Rows.Count;
                    int res = 0;
                    if (numFilas > 0)
                    {
                        // Llena excel con la información de la vista.
                        foreach (DataRow objFila in objDatos.Rows)
                        {
                            iColumna = 1;
                            //iContador = 0;
                            foreach (DataColumn objColumn in objDatos.Columns)
                            {
                                if (iColumna == 91 && iFila > 1)
                                {
                                    objHojaReporte.Cells[iFila, iColumna].Value = "0";
                                }
                                if (iFila > 1 && iColumna > 5 && iColumna < 91)
                                {
                                    if (int.TryParse(objFila[objColumn.ToString()].ToString(), out res))
                                        objHojaReporte.Cells[iFila, iColumna].Style.Numberformat.Format = "#0";
                                    else
                                        objHojaReporte.Cells[iFila, iColumna].Style.Numberformat.Format = "0.00";

                                    objHojaReporte.Cells[iFila, iColumna].Style.Numberformat.Format = "0.00";
                                    decimal dValor = decimal.Parse(objFila[objColumn.ToString()].ToString());
                                    decimal dValorRedondeado = decimal.Round(dValor, 2);
                                    objHojaReporte.Cells[iFila, iColumna].Value = dValorRedondeado;
                                    if (dValorRedondeado == 0)
                                        sLinea += "0.00" + ",";
                                    else
                                        sLinea += dValorRedondeado.ToString() + ",";
                                }
                                else
                                {
                                    if (iFila > 1 && iColumna == 1)
                                    {
                                        objHojaReporte.Cells[iFila, iColumna].Value = objFila[objColumn.ToString()].ToString().Replace("-G0", "").Replace("-GI0", "");
                                        sLinea += objFila[objColumn.ToString()].ToString().Replace("-G0", "").Replace("-GI0","") + ",";
                                    }
                                    else
                                    {
                                        objHojaReporte.Cells[iFila, iColumna].Value = objFila[objColumn.ToString()].ToString();
                                        sLinea += objFila[objColumn.ToString()].ToString() + ",";
                                    }
                                }
                                objHojaReporte.Cells[iFila, iColumna].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                // Se incrementan columnas.
                                //iContador++;
                                iColumna++;
                            }
                            iFila++;
                            sLinea = sLinea.TrimEnd(',');
                            sLinea += "\n";
                        }

                        sw.Write(sLinea);
                        sw.Close();
                        objReporteExcel.Save();

                        if (File.Exists(sRutaZIP))
                        {
                            File.Delete(sRutaZIP);
                        }

                        //Creación del ZIP
                        ArchivoZip objArchivoZIP = new ArchivoZip();
                        //08/09/2022
                        //objArchivoZIP.fn_ComprimirCarpetaZIP(sPath, "ReportePIX", "Reportes");

                        objArchivoZIP.fn_ComprimirCarpetaZIP(sPath, "ReportePIX" + sFecha + "", "Reportes");
                        ////Eliminación de todos los archivos de la carpeta
                        string[] ficherosCarpeta = Directory.GetFiles(sPath);
                        foreach (string ficheroActual in ficherosCarpeta)
                            File.Delete(ficheroActual);

                        this.iResultado = 1;
                        this.sMensaje = "Reporte generado correctamente.";
                    }
                    else
                    {
                        this.iResultado = 0;
                        this.sMensaje = "No existen registros para este reporte";
                    }
                }
                else
                {
                    this.iResultado = 0;
                    this.sMensaje = "No existen facturas válidas para el reporte o las referencias no están cerradas";
                }
            }
            else
            {
                this.iResultado = 0;
                this.sMensaje = "Ha ocurrido un error al generar el reporte";
            }
        }
        catch (Exception ex)
        {
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = ex.Message;
        }
    }
    /// <summary>
    /// metodo para obtener estado de la ultima linea enviada a SS
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ObtenerEstadoReferenciaION(Referencia objReferencia)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //se crea la consulta para traer los datos de la referencia ION ID
            string sQuery = " select top 1 idReferenciaSS from tReferencia_ION trion where trion.idSubReferencia = " + objReferencia.iIdSubReferencia + " order by FECHA_ION desc ";
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // revisa si la consulta se hizo correctamente
            if (sRes[0] == "1")
            {
                // checa si el resultado de la consulta no es vacio
                if (sRes[1] != "")
                {
                    // pone id de la referencia ION
                    objReferencia.iIdReferencia = int.Parse(sRes[1]);
                }
                else
                {
                    // pone 0 en id Referencia ION
                    objReferencia.iIdReferencia = 0;
                    objReferencia.sMensaje = "¿Enviar referencia a SUN?";
                }
            }
            else
            {
                // pone error ya que la consulta no se hizo correctamente
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = sRes[1];
                objReferencia.iIdReferencia = 0;
            }
            // revisa si existe elementos para referencia ION
            if (objReferencia.iIdReferencia != 0)
            {
                // obtiene el ION_FLAG, para ver si hubo error
                string sQuery1 = " select top 1 ION_FLAG from tReferencia_ION trion where trion.idSubReferencia = " + objReferencia.iIdSubReferencia + " order by FECHA_ION desc ";
                string[] sRes1 = objConexion.ejecutarConsultaRegistroSimple(sQuery1);
                //Valida el monto de la Referencia
                if (sRes1[0] == "1")
                {
                    // Pone el mensaje correspondiente
                    if (sRes1[1] == "2")
                    {
                        objReferencia.sMensaje = "Rechazada por Sun Systems";


                    }
                    else if (sRes1[1] == "1")
                    {
                        objReferencia.sMensaje = "Enviada con exito";
                    }
                    else
                    {
                        objReferencia.sMensaje = "En proceso de envío e integración , en espera de respuesta de SunSystems";
                    }
                }
                else
                {
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = sRes[1];
                }
            }
            //Se retorna el sResultado 
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = ex.Message;
        }
    }
    /// <summary>
    /// Procedimiento para reenviar una referencia y el pedimento
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_EnviarReferenciaION(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_ReenviarReferenciaION", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objReferencia.iIdSubReferencia.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                if (sResOut[0] == "1")
                {
                    if (sResOut[1] == "1")
                    {
                        objReferencia.iResultado = 1;
                        objReferencia.sMensaje = "Referencia reenviada con exito";
                    }
                    else
                    {
                        //Se retorna el mensaje de éxito
                        objReferencia.iResultado = 0;
                        objReferencia.sMensaje = "Ocurrio un error, consulte con el administrador";
                    }
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }
    /// <summary>
    /// funcion para validar el numero de oficinas por aduana segun la referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ValidarAduanaOficina(Referencia objReferencia)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //se crea la consulta para traer los datos
            string sQuery = " select count(*) from tOficinaAduana tfa " +
                                " where tfa.idAduana in (select ts.idAduana from tSubReferencia ts " +
                                " where ts.idSubReferencia = " + objReferencia.iIdSubReferencia + " ) ";
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // revisa si la consulta se hizo correctamente
            if (sRes[0] == "1")
            {
                // saca el numero de relaciones
                objReferencia.iResultado = int.Parse(sRes[1]);
                // una aduana no puede tener mas de una oficina, se tiene que revisar
                if (objReferencia.iResultado > 1)
                {
                    objReferencia.sMensaje = "Revisa con el administrador la Aduana-Oficina";
                }
            }
            else
            {
                // pone error ya que la consulta no se hizo correctamente
                objReferencia.iResultado = 2;
                objReferencia.sMensaje = sRes[1];
            }
            // revisa si existe elementos para referencia ION

        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = ex.Message;
        }
    }
    /// <summary>
    /// funcion para relacionar una aduana con oficina segun la referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_RelacionarAduanaOficina(Referencia objReferencia)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //se crea la consulta para traer los datos
            string sQuery = " select ts.idAduana from tSubReferencia ts " +
                                " where ts.idSubReferencia = " + objReferencia.iIdSubReferencia;
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // revisa si la consulta se hizo correctamente
            if (sRes[0] == "1")
            {
                if (int.Parse(sRes[1]) > 0)
                {
                    // se instancia clase de oficina
                    Oficina objOficina = new Oficina();
                    // se pasan los parametros
                    objOficina.iIdOficina = iIdOficina;
                    objOficina.iIdAduana = int.Parse(sRes[1]);
                    // se llama a funcion para guardar oficina aduana 
                    objOficina.fn_GuardarAduanaOficina(objOficina);
                    // saca manda mensaje de exito
                    objReferencia.iResultado = 1;
                    objReferencia.sMensaje = "Oficina - Aduana relaciona con exito";


                }
                else
                {
                    objReferencia.sMensaje = "Ocurrio un error, comuniquese con el adminstrador";
                }
            }
            else
            {
                // pone error ya que la consulta no se hizo correctamente
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = sRes[1];
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = ex.Message;
        }
    }

    public string fn_CalcularMontoFacturasCorresponsal(int iIdSubreferencia)
    {
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        string sResult = "";
        //Se ejecuta el procedimiento que realiza la suma de las facturas
        string sRes1 = objConexion.generarSP("pa_CalcularMontoFacturasCorresponsal", 1);
        //Se valida que exista
        if (sRes1 == "1")
        {
            try
            {
                //Se asignan los parametros
                objConexion.agregarParametroSP("@iIdSubreferencia", SqlDbType.Int, iIdSubreferencia.ToString());
                //Se ejecuta el procedimiento
                string[] sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                //Valida si se ejecuto correctamente
                if (sResOut[0] == "1")
                {
                    //Se asigna el valor 
                    sResult = sResOut[1];
                }
                else
                {
                    //Se coloca valores en 0
                    sResult = "0.00|0.00|0.00";
                }
            }
            catch (Exception ex)
            {
                sResult = "0.00|0.00|0.00";
            }
        }
        return sResult;
    }

    public void fn_ObtenerFacturasAsociadas(Referencia objReferencia)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //sQuery para validar embalajes
            string sQuery = @" select string_agg(tf.idFactura,',') from tFactura tf 
                        inner join tSubReferencia ts on ts.idSubReferencia=tf.idSubReferencia
                        where (tf.idFormaPago = 1 and tf.idEstatusFactura in (2, 6, 14, 15, 18, 19, 20)) 
                        and ts.idEstatusReferencia in(2,5,10,11) and isnull(tf.honorarios,0)=0
                        and tf.idSubReferencia= " + objReferencia.iIdSubReferencia;
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

            if (sRes[0] == "1" && sRes[1] != "")
            {
                //Se retorna el sResultado 
                objReferencia.sFacturasRelacionadas = sRes[1];
                int val = objReferencia.sFacturasRelacionadas.Split(',').Length;
                objReferencia.iCantFacturasRelacionadas = val;
                objReferencia.iResultado = 1;
            }
            else
            {
                //Se retorna el sResultado 
                objReferencia.sFacturasRelacionadas = "";
                objReferencia.iCantFacturasRelacionadas = 0;
                objReferencia.iResultado = 0;
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = ex.Message;
        }
    }

    /// <summary>
    /// Método para cambiar las facturas de referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_CambiarReferencia(Referencia objReferencia)
    {
        //Se crea arreglo para obtener cada factura
        string[] arrFacturas = objReferencia.sFacturas.Split(',');
        //Variable para obtener el num factura
        string sNumFactura = "";
        //Arreglo de datos devueltos
        string[] sRespuesta;
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Lista para facturas correctas
        List<string> lstFacturasCorrectas = new List<string>();
        //Se vacia la variable sFacturas para recontruir con facturas aprobadas
        objReferencia.sFacturas = "";
        //Se crea varible para asignar error
        bool bBandera; string sObservacion = "";
        //Se crea tabla cpn desglose de facturas
        DataTable dtFacturas = new DataTable();

        //Se genera la estructura de la tabla
        string[] arrCol = new string[] { "No.Factura", "Estatus", "Observación" };
        //tabla de validacion 
        DataTable dt_validacion = new DataTable();
        //se construye la tabla
        Utilerias objUtilerias = new Utilerias();
        objUtilerias.fn_GeneraDataTable(dtFacturas, arrCol);

        //Se recorren las facturas
        foreach (string sFactura in arrFacturas)
        {
            sNumFactura = "select serie+noFactura from tFactura where idFactura="+sFactura;
            sRespuesta = objConexion.ejecutarConsultaRegistroSimple(sNumFactura);
            sNumFactura = sRespuesta[1];
            //Se validan por separado las facturas para verificar que no tengan Notas de Credito relacionadas
            if (fn_ValidarFacturaNotaCredito(int.Parse(sFactura)))//Si la factura se aprueba se asigna a la variable, de no ser asi no se asigna
            {
                //Se agrega verdadero
                bBandera = true;
                sObservacion = "Factura cambiada correctamente";
                //Se asigna la lista
                lstFacturasCorrectas.Add(sFactura);
            }
            else
            {
                //Si no se agrega con error
                bBandera = false;
                sObservacion = "La factura no se puede cambiar porque esta relacionada a una Nota de Crédito";
            }
            //Se asigna a la tabla el numero de factura y la observacion
            dtFacturas.Rows.Add(sNumFactura, bBandera == true ? "Cambiada</br><span class='fa fa-check fa-green-sm'></span>" : "No cambiada</br><span class='fa fa-times-circle fa-red-sm'", sObservacion);
        }
        dtFacturas.DefaultView.Sort = "No.Factura asc";
        //Se asignan los campos sin filtro
        string[] arrColumnasFiltro = { "No. Factura" };
        string[] arrColumnasSinFiltro = { "Estatus", "Observación" };
        //Se pasan los parámetros
        objUtilerias.arrColumnasFiltro = arrColumnasFiltro;
        objUtilerias.arrColumnasSinFiltro = arrColumnasSinFiltro;
        objUtilerias.sNombre = "htblFacturasNC";
        //Se ejecuta el método para generar estructura de tabla
        objUtilerias.fn_GeneraTabla(objUtilerias, dtFacturas);
        //Se asigna el contenido de la tabla a la variable
        objReferencia.sDesgloseFacturas = objUtilerias.sContenido;

        //Se valida si la lista de facturas correctas tiene por lo menos una
        if (lstFacturasCorrectas.Count > 0)
        {
            //Se agrega a la variable dichas facturas
            objReferencia.sFacturas = String.Join(",", lstFacturasCorrectas.ToArray());
        }
        else
        {
            //Si no hay facturas correctas no se continua
            //Se guarda el mensaje de error
            objReferencia.iResultado = 1;
            objReferencia.sMensaje = "No se cambio ninguna factura";
            return;
        }
        //*********************************************************SE HACE EL CAMBIO DE LAS FACTURAS CORRECTAS****************************
        
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_CambiarFacturasCredito", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubreferencia", SqlDbType.BigInt, objReferencia.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@iIdNuevaSubreferencia", SqlDbType.BigInt, objReferencia.sIdNuevaSubreferencia.ToString());
                objConexion.agregarParametroSP("@sFacturas", SqlDbType.VarChar, objReferencia.sFacturas.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_STRING("@iResOut");
                if (sResOut[0] == "1")
                {
                    if (sResOut[1] == "1")
                    {
                        //Se guarda el mensaje de error
                        objReferencia.iResultado = 1;
                        objReferencia.sMensaje = "Facturas cambiadas correctamente";
                    }
                    else
                    {
                        //Se guarda el mensaje de error
                        objReferencia.iResultado = 0;
                        objReferencia.sMensaje = "Ocurrió un error inesperado, favor de contactar al administrador";
                    }
                }
                //Se guarda en el log
                fn_GuardarLogCambioFacturas(objReferencia);
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }

    #region fn_GuardarLogCambioFacturas
    /// <summary>
    /// Método para guardar el log del cambio de referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_GuardarLogCambioFacturas(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se crea la query
        string sQuery = "insert into tLogCambioFacturasReferencia(idUsuario,idSubreferenciaA,idSubreferenciaN,fechaCambio,observacion,facturas)" +
                        "values(" + objReferencia.iIdUsuario + "," + objReferencia.iIdSubReferencia + ", " + int.Parse(objReferencia.sIdNuevaSubreferencia) + ", GETDATE(), '" + objReferencia.sMensaje + "','" + objReferencia.sFacturas + "')";

        string sRes = objConexion.ejecutarComando(sQuery);
        if (sRes == "1")
        {
        }
    }
    #endregion

    public bool fn_EsTerrestre(Referencia objReferencia)
    {
        try
        {
            Conexion objConexion = new Conexion();
            string sQuery = @"SELECT TOP 1 CASE WHEN idComitente = 3 THEN 1 ELSE 0 END FROM tusuariocomitente WHERE idusuario=" + objReferencia.iIdUsuario;
            //Se ejecuta la consulta
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

            if (sRes[0] == "1")
            {
                if (sRes[1] == "1")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        catch (Exception ex)
        {
            return false;
        }
    }

    #region fn_AgregarSeleccion
    /// <summary>
    /// Método para quitar agregar la factura seleccionada en BD
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_CambiarSeleccion(Referencia objReferencia)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //sQuery
            string sQuery = "";
            //Se valida la selecion
            if (objReferencia.iTipoSeleccion == 0)//Se elimina la seleccion
            {
                sQuery = "update tFactura set iSeleccion=0 where idFactura=" + objReferencia.iIdFactura;
            }
            else if (objReferencia.iTipoSeleccion == 1)//Se agrega la seleccion
            {
                sQuery = "update tFactura set iSeleccion=1 where idFactura=" + objReferencia.iIdFactura;
            }
            else if (objReferencia.iTipoSeleccion == 2)//Seleccion masiva
            {
                sQuery = "update tFactura set iSeleccion=1 where idFactura in(" + objReferencia.sFacturas + ")";
            }
            else//Deseleccion masiva
            {
                sQuery = "update tFactura set iSeleccion=0 where idFactura in(" + objReferencia.sFacturas + ")";
            }
            //Se ejecuta la actualizacion
            string sRes = objConexion.ejecutarComando(sQuery);

            //Se valida si fue correcto
            if (sRes == "1")
            {
                //Se retorna el sResultado 
                if (objReferencia.iTipoSeleccion == 0)
                {
                    objReferencia.sMensaje = "Factura deseleccionada";
                }
                else if (objReferencia.iTipoSeleccion == 1)
                {
                    objReferencia.sMensaje = "Factura seleccionada";
                }
                else if (objReferencia.iTipoSeleccion == 2)
                {
                    objReferencia.sMensaje = "Facturas seleccionadas";
                }
                else
                {
                    objReferencia.sMensaje = "Facturas deseleccionadas";
                }
                objReferencia.iResultado = 1;
            }
            else
            {
                //Se retorna el sResultado 
                objReferencia.sMensaje = "Ocurrio un error";
                objReferencia.iResultado = 0;
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = ex.Message;
        }
    }
    #endregion


    #region fn_ConfirmarSalida
    /// <summary>
    /// Método para quitar la seleccion de facturas al salir de la pagina
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ConfirmarSalida(Referencia objReferencia)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //sQuery 
            string sQuery = "update tFactura set iSeleccion=0 where (idFormaPago = 1 and idEstatusFactura in (2, 6, 14, 15, 18, 19, 20)) and idSubReferencia =" + objReferencia.iIdSubReferencia;
            string sRes = objConexion.ejecutarComando(sQuery);

            if (sRes == "1")
            {
                //Se retorna el sResultado 
                objReferencia.sMensaje = "Facturas deseleccionadas";
                objReferencia.iResultado = 1;
            }
            else
            {
                //Se retorna el sResultado 
                objReferencia.sMensaje = "Ocurrio un error";
                objReferencia.iResultado = 0;
            }
            //Se deseleccionan los impuestos
            sQuery = "update tImpuesto set iSeleccion=0 where idSubreferenciaN=" + objReferencia.iIdSubReferencia;
            sRes = objConexion.ejecutarComando(sQuery);
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = ex.Message;
        }
    }
    #endregion

    #region Impuestos

    #region fn_ObtenerImpuestos
    /// <summary>
    /// Método para obtener los impuestos asociados a la referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ObtenerImpuestos(Referencia objReferencia)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            /*
            string sQuery = @" select STRING_AGG(idImpuesto,',') from tImpuesto ti
                            inner join tPolizaEgreso tp on tp.idPolizaEgreso = ti.idPoliza
                            inner join tSubReferencia ts on ts.idSubReferencia=ti.idSubreferenciaN
                            where tp.idEstatusPoliza = 1 and ts.idEstatusReferencia in(2,5,10,11) and
							ti.idSubreferenciaN =" + objReferencia.iIdSubReferencia;

            */

            string sQuery = @"
                        SELECT STUFF( (select ','+convert(varchar(30),idImpuesto) from tImpuesto ti
                        inner join tPolizaEgreso tp on tp.idPolizaEgreso = ti.idPoliza
                        inner join tSubReferencia ts on ts.idSubReferencia=ti.idSubreferenciaN
                        where tp.idEstatusPoliza = 1 and ts.idEstatusReferencia in(2,5,10,11) and
                        ti.idSubreferenciaN =" + objReferencia.iIdSubReferencia + @"
                        FOR XML PATH ('')),
                        1,1, '')";
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

            if (sRes[0] == "1" && sRes[1] != "")
            {
                //Se retorna el sResultado 
                objReferencia.sImpuestosRelacionados = sRes[1];
                int val = objReferencia.sImpuestosRelacionados.Split(',').Length;
                objReferencia.iCantImpuestosRelacionados = val;
                objReferencia.iResultado = 1;
            }
            else
            {
                //Se retorna el sResultado 
                objReferencia.sImpuestosRelacionados = "";
                objReferencia.iCantImpuestosRelacionados = 0;
                objReferencia.iResultado = 0;
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objReferencia.sImpuestosRelacionados = "";
            objReferencia.iCantImpuestosRelacionados = 0;
            objReferencia.iResultado = 0;
        }
    }
    #endregion 

    #region fn_CambiarSeleccionImpuestos
    /// <summary>
    /// Método para quitar o agregar impuestos a la seleccion
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_CambiarSeleccionImpuestos(Referencia objReferencia)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //sQuery
            string sQuery = "";
            //Se valida la selecion
            if (objReferencia.iTipoSeleccion == 0)//Se elimina la seleccion
            {
                sQuery = "update tImpuesto set iSeleccion=0 where idImpuesto=" + objReferencia.iIdImpuesto;
            }
            else if (objReferencia.iTipoSeleccion == 1)//Se agrega la seleccion
            {
                sQuery = "update tImpuesto set iSeleccion=1 where idImpuesto=" + objReferencia.iIdImpuesto;
            }
            else if (objReferencia.iTipoSeleccion == 2)//Seleccion masiva
            {
                sQuery = "update tImpuesto set iSeleccion=1 where idImpuesto in(" + objReferencia.sImpuestos + ")";
            }
            else//Deseleccion masiva
            {
                sQuery = "update tImpuesto set iSeleccion=0 where idImpuesto in(" + objReferencia.sImpuestos + ")";
            }
            //Se ejecuta la actualizacion
            string sRes = objConexion.ejecutarComando(sQuery);

            //Se valida si fue correcto
            if (sRes == "1")
            {
                //Se retorna el sResultado 
                if (objReferencia.iTipoSeleccion == 0)
                {
                    objReferencia.sMensaje = "Impuesto deseleccionado";
                }
                else if (objReferencia.iTipoSeleccion == 1)
                {
                    objReferencia.sMensaje = "Impuesto seleccionado";
                }
                else if (objReferencia.iTipoSeleccion == 2)
                {
                    objReferencia.sMensaje = "Impuestos seleccionados";
                }
                else
                {
                    objReferencia.sMensaje = "Impuestos deseleccionados";
                }
                objReferencia.iResultado = 1;
            }
            else
            {
                //Se retorna el sResultado 
                objReferencia.sMensaje = "Ocurrio un error";
                objReferencia.iResultado = 0;
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = ex.Message;
        }
    }
    #endregion

    #region fn_CambiarReferenciaImpuestos
    /// <summary>
    /// Método para cambiar los impuestos de referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_CambiarReferenciaImpuestos(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_CambiarImpuestosReferencia", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubreferencia", SqlDbType.BigInt, objReferencia.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@iIdNuevaSubreferencia", SqlDbType.BigInt, objReferencia.sIdNuevaSubreferencia.ToString());
                objConexion.agregarParametroSP("@sImpuestos", SqlDbType.VarChar, objReferencia.sImpuestos.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_STRING("@iResOut");
                if (sResOut[0] == "1")
                {
                    if (sResOut[1] == "1")
                    {
                        //Se guarda el mensaje de error
                        objReferencia.iResultado = 1;
                        objReferencia.sMensaje = "Impuestos cambiados correctamente";
                    }
                    else
                    {
                        //Se guarda el mensaje de error
                        objReferencia.iResultado = 0;
                        objReferencia.sMensaje = "Ocurrió un error inesperado, favor de contactar al administrador";
                    }
                }
                //Se guarda en el log
                fn_GuardarLogCambioImpuestos(objReferencia);
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }
    #endregion

    #region fn_GuardarLogCambioImpuestos
    /// <summary>
    /// Método para guardar el log del cambio de referencia en impuestos
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_GuardarLogCambioImpuestos(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se crea la query
        string sQuery = "insert into tLogCambioImpuestosReferencia(idUsuario,idSubreferenciaA,idSubreferenciaN,fechaCambio,observacion,impuestos)" +
                        "values(" + objReferencia.iIdUsuario + "," + objReferencia.iIdSubReferencia + ", " + int.Parse(objReferencia.sIdNuevaSubreferencia) + ", GETDATE(), '" + objReferencia.sMensaje + "','" + objReferencia.sImpuestos + "')";

        string sRes = objConexion.ejecutarComando(sQuery);
        if (sRes == "1")
        {
        }
    }
    #endregion

    #endregion

    /// <summary>
    /// Funcion para validar si la Factura tiene relacion a una Nota de credito
    /// </summary>
    /// <param name="iIdFactura"></param>
    /// <returns></returns>
    public bool fn_ValidarFacturaNotaCredito(int iIdFactura)
    {
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        //Se crea la consulta
        string sQuery = @"select count(idServicioNotaCreditoFactura) from tServicioNotaCreditoFactura 
                        where idFactura = " + iIdFactura;
        //Se ejecuta la consulta
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se valida si se ejecuto la consulta correctamente
        if (sRes[0] == "1")
        {
            //Se valida si la factura puede proceder a cambio,eliminacion, o cancelacion
            if (int.Parse(sRes[1]) == 0)
            {
                //Se manda verdadero y procede
                return true;
            }
            else
            {
                //Al no proceder se envia falso
                return false;
            }
        }
        else
        {
            //al haber error se manda falso
            return false;
        }
    }

    #region fn_ObtenerMensajeNC
    /// <summary>
    /// Método para obtener mensaje de confirmacion de la NC
    /// </summary>
    /// <param name="sIdNotaCredito"></param>
    /// <returns></returns>
    public Resultado fn_ObtenerMensajeNC(int sIdNotaCredito)
    {
        //Se instancia la clase
        Resultado objResultado = new Resultado();
        Conexion objConexion = new Conexion();
        //Se crea la consulta
        string sQuery = @"select 
                CASE WHEN ((select count(1) from tServicioNotaCreditoFactura where idServicioNotaCredito 
			                in(select idServicioNotaCredito from tServicioNotaCredito tsnc where tsnc.idNotaCredito=tnc.idNotaCredito))>0)
                THEN 1
                ELSE 
	                CASE WHEN((select count(1) from tNotaCreditoFactura tncf where tncf.idNotaCredito=tnc.idNotaCredito)>0)
	                THEN 1 ELSE 0 END
                END
                from tNotaCredito tnc 
                where tnc.idNotaCredito="+ sIdNotaCredito;
        //Se ejecuta la consulta
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se valida si se ejecuto correctamente
        if (sRes[0] == "1")
        {
            //Se valida si el resultado es valido
            if (sRes[1] == "1")
            {
                //Se asigna resultado
                objResultado.iResultado = 1;
                objResultado.sMensaje = "Existen facturas relacionadas a la nota de crédito las cuales quedarán desvinculadas, ¿Está seguro de continuar..?";
            }
            else
            {
                //Se asigna resultado
                objResultado.iResultado = 2;
                objResultado.sMensaje = "¿Está seguro de desasignar la nota crédito?";
            }
        }
        else
        {
            //Se asigna resultado
            objResultado.iResultado = 0;
            objResultado.sMensaje = "Favor de cerrar el dialog y volver a intentar";
        }
        //Se retorna el resultado
        return objResultado;
    }
    #endregion

    /// <summary>
    /// 
    /// </summary>
    /// <param name="iIdSubreferencia"></param>
    public Referencia fn_ObtenerHonorariosCorresponsal(int iIdSubreferencia)
    {
        //Se crea la clase a retornar
        Referencia objReferencia = new Referencia();
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //sQuery para validar embalajes
            string sQuery = @" select string_agg(tf.idFactura,',') from tFactura tf 
                        inner join tSubReferencia ts on ts.idSubReferencia=tf.idSubReferencia
                        where (tf.idFormaPago = 1 and tf.idEstatusFactura in (2, 6, 14, 15, 18, 19, 20)) 
                        and ts.idEstatusReferencia in(2,5,10,11) and isnull(tf.honorarios,0)=1
                        and tf.idSubReferencia= " + iIdSubreferencia;
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

            if (sRes[0] == "1" && sRes[1] != "")
            {
                //Se retorna el sResultado 
                objReferencia.sHonorariosRelacionados = sRes[1];
                int val = objReferencia.sHonorariosRelacionados.Split(',').Length;
                objReferencia.iCantHonorariosRelacionados = val;
                objReferencia.iResultado = 1;
            }
            else
            {
                //Se retorna el sResultado 
                objReferencia.sHonorariosRelacionados = "";
                objReferencia.iCantHonorariosRelacionados = 0;
                objReferencia.iResultado = 0;
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = ex.Message;
        }
        return objReferencia;
    }

    /// <summary>
    /// Metodo para cambiar las facturas de honorarios de refrencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_CambiarReferenciaHonorario(Referencia objReferencia)
    {
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_CambiarFacturasCredito", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubreferencia", SqlDbType.BigInt, objReferencia.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@iIdNuevaSubreferencia", SqlDbType.BigInt, objReferencia.sIdNuevaSubreferencia.ToString());
                objConexion.agregarParametroSP("@sFacturas", SqlDbType.VarChar, objReferencia.sFacturas.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_STRING("@iResOut");
                if (sResOut[0] == "1")
                {
                    if (sResOut[1] == "1")
                    {
                        //Se guarda el mensaje de error
                        objReferencia.iResultado = 1;
                        objReferencia.sMensaje = "Facturas cambiadas correctamente";
                    }
                    else
                    {
                        //Se guarda el mensaje de error
                        objReferencia.iResultado = 0;
                        objReferencia.sMensaje = "Ocurrió un error inesperado, favor de contactar al administrador";
                    }
                }
                //Se guarda en el log
                fn_GuardarLogCambioFacturas(objReferencia);
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }

    public void fn_comparobar_solicitudes_cerrarDG(Referencia objReferencia)
    {
        Conexion objconexion = new Conexion();
        List<string> list;
        string Query = @"SELECT idSolicitudTransferencia FROM tSolicitudTransferencia WHERE idSubreferencia='" + objReferencia.iIdSubReferencia + "' and  idEstatusSolicitudTrans not in (5,8,9,10,11,12)";
        list = objconexion.ejecutarConsultaRegistroMultiples(Query);
        if (list[0] == "1")
        {
            if (list.Count > 1)
            {
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = "Existen Solicitudes sin Recuperar, Regreso Parcial o Cobrado";


            }
            else
            {
                objReferencia.iResultado = 1;
                objReferencia.sMensaje = "La referencia se modifico a Cerrada/DG";
            }
        }
        else
        {
            objReferencia.iResultado = 2;
            objReferencia.sMensaje = list[0].ToString();

        }


    }
    public void fn_comparobar_solicitudes_cierreautomatico_cerrarDG(Referencia objReferencia)
    {
        Conexion objconexion = new Conexion();
        List<string> list;
        string Query = @"SELECT idSolicitudTransferencia FROM tSolicitudTransferencia WHERE idSubreferencia='" + objReferencia.iIdSubReferencia + "' and  idEstatusSolicitudTrans not in (5,9,10,11)";
        list = objconexion.ejecutarConsultaRegistroMultiples(Query);
        if (list[0] == "1")
        {
            if (list.Count > 1)
            {
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = "Existen Solicitudes sin Recuperar, Regreso Parcial o Cobrado";


            }
            else
            {
                objReferencia.iResultado = 1;
                objReferencia.sMensaje = "La referencia se modifico a Cerrada/DG";
            }
        }
        else
        {
            objReferencia.iResultado = 2;
            objReferencia.sMensaje = list[0].ToString();

        }


    }

    /// <summary>
    /// Método que permitar validar si la referencia puede aplicar un cambio de año del pedimento
    /// </summary>
    /// <param name="iIdUsuario"></param>
    /// <param name="sSubreferencia"></param>
    /// <returns></returns>
    public bool fn_ValidarFechaCambioPedimento(string iIdUsuario,string sSubreferencia)
    {
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        //Se crea variable de fecha
        string sFecha = DateTime.Today.ToString("yyyy");
        string sFechaN = DateTime.Today.AddYears(-1).ToString("yyyy");
        //string sFechaN = "2022";
        bool bValido = false;
        if (sFecha == "2023")
        {
            Security objUsuario = new Security(iIdUsuario);
            //Validar primero si el boton esta activo
            string sQuery = "select count(1) from tUsuarios where idUsuario=1 and apPaterno='NAD1'";
            //Se ejecuta la consulta
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            try
            {
                //Se valida si se ejecuto correctamente
                if (int.Parse(sRes[0]) == 1)
                {
                    if (int.Parse(sRes[1]) == 1)
                    {
                        //Validar que la referencia sea posible candidata a cambio
                        sQuery = @"SELECT count(*)
                            FROM tSubReferencia tsr
                            INNER JOIN tPedimento tp on (tp.idAduana = tsr.idAduana and tsr.pedimento = tp.pedimento and tsr.idPatente = tp.idPatente) 
                            inner join cAduana ca on ca.idAduana=tp.idAduana
                            inner join cPatente cp on cp.idPatente=tp.idPatente
                            WHERE 
                            CONCAT(ca.aduana,cp.patente,tp.pedimento) not in(select concat(aduana,patente,pedimento) from tLogImpuestoConcor group by aduana,patente,pedimento)
                            AND tsr.fechaAlta between '"+sFechaN+ "-01-01' and '" + sFechaN + @"-12-31' and tp.fechaPago is null  and tsr.idEstatusReferencia not in (6,12) and tp.Pedimento != ''
                            and tsr.idSubReferencia=" + sSubreferencia;
                        sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                        //Validar que el usuario tenga el permiso
                        if (int.Parse(sRes[0]) == 1)
                        {
                            if (int.Parse(sRes[1]) > 0)
                            {
                                //Validar que el usuario pueda visualizar el boton
                                sQuery = @"select count(1) from tUsuarioComitenteRol tscr
                            inner join tUsuarioComitente tuc on tuc.idUsuarioComitente=tscr.idUsuarioComitente
                            inner join tUsuarios tu on tu.idUsuario=tuc.idUsuario
                            where tscr.idrol=9 and tu.idUsuario=" + objUsuario.DesEncriptar();
                                sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                                //Validar que el usuario tenga el permiso
                                if (int.Parse(sRes[0]) == 1)
                                {
                                    if (int.Parse(sRes[1]) > 0)
                                    {
                                        //Si aplica
                                        bValido = true;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch
            {//Error
                bValido = false; ;
            }
        }
        return bValido;
    }

    public Resultado fn_CambiarAnioPedimento(int iIdSubreferencia)
    {
        Resultado objResultado = new Resultado();
        Conexion objConexion = new Conexion();
        //Se crea la consulta
        string sQuery = @"UPDATE tSubReferencia SET fechaAlta = '2023-01-01 00:00:00.000' WHERE idSubReferencia ="+ iIdSubreferencia;
        //Se ejecuta la consulta
        string sRes = objConexion.ejecutarComando(sQuery);
        //Si no pasa error se continua
        if (sRes == "1")
        {
            sQuery = @"select tp.idPedimento from tPedimento tp
                    inner join tSubReferencia ts on (ts.idAduana=tp.idAduana and ts.idPatente=tp.idPatente and ts.pedimento=tp.pedimento)
                    where ts.idSubReferencia="+ iIdSubreferencia;
            string[] sResOut = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            //Valida si hay pedimento
            int idpedimento;
            try { idpedimento = int.Parse(sResOut[1]); } catch { idpedimento = 0; }
            //se valida si hay pedimento
            if (idpedimento != 0)
            {
                sQuery = "UPDATE tPedimento SET fechaPago = '2023-01-01 00:00:00.000' WHERE idPedimento ="+idpedimento;
                //Se ejecuta
                sRes = objConexion.ejecutarComando(sQuery);
                if (sRes == "1")
                {
                    //Se ejecutan los procedimientos
                    sQuery = @"declare @sResOut varchar(max);
                                EXEC pa_GuardarReferenciaION "+ iIdSubreferencia + @",@sResOut;
			                    EXEC pa_GuardarPedimentoION " + iIdSubreferencia + ",@sResOut;";
                    //Se ejecuta
                    sRes = objConexion.ejecutarComando(sQuery);
                    objResultado.iResultado = 1;
                    objResultado.sMensaje = "Año cambiado correctamente";
                }
                else
                {
                    objResultado.iResultado = 0;
                    objResultado.sMensaje = "Ocurrió un error al cambiar la fecha";
                }
            }
            else
            {
                objResultado.iResultado = 0;
                objResultado.sMensaje = "No es un pedimento valido";
            }
        }
        else
        {
            objResultado.iResultado = 0;
            objResultado.sMensaje = "Ocurrió un error al cambiar la fecha";
        }

        return objResultado;
    }
    public void fn_ActualizarMotivo(Referencia objReferencia, int iTipo)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_ActalizarMotivos", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@idReferencia", SqlDbType.Int, objReferencia.iIdReferencia.ToString());
                objConexion.agregarParametroSP("@sMotivo", SqlDbType.VarChar, objReferencia.sMotivo.ToString());
                objConexion.agregarParametroSP("@iTipo", SqlDbType.Int, iTipo.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");

                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objReferencia.iResultado = 1;
                    objReferencia.sMensaje = "Se Actalizo con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }
    /// <summary>
    /// Funcion que permite Actualizar el Usuario directo de la referencia para motivos adjudicables
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ActualizarUsuario(Referencia objReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_ActualizarUsuarioRef", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@idReferencia", SqlDbType.Int, objReferencia.iIdReferencia.ToString());
                objConexion.agregarParametroSP("@idUsuario", SqlDbType.VarChar, objReferencia.iIdUsuario.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");

                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objReferencia.iResultado = 1;
                    objReferencia.sMensaje = "Se Actalizo con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objReferencia.iResultado = 0;
                    objReferencia.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objReferencia.iResultado = 0;
                objReferencia.sMensaje = ex.Message;
            }
        }
    }
   
    public Dictionary<string, string>[] fn_ConsultarListaAdjudicable(Referencia objReferencia)
    {
        //se intancia los objetos a usar
        Conexion objConexion = new Conexion();
        DataTable dtbDatos;
        Dictionary<string, string>[] arCuenta = new Dictionary<string, string>[] { };
        try
        {
            //se cran los combos de motivo y adjudicable
            Utilerias objUtileriaComboMotivo = new Utilerias();
            objUtileriaComboMotivo.sQuery = @"select * from CMotivoAtraso;";
            objUtileriaComboMotivo.sNombre = "hslMotivo";
            objUtileriaComboMotivo.fn_ContenidoConboxMotivo(objUtileriaComboMotivo);
            Utilerias objUtileriaComboAdjudicable = new Utilerias();
            objUtileriaComboAdjudicable.sQuery = @"select * from cAdjudicable;";
            objUtileriaComboAdjudicable.sNombre = "hslAdjudicable";
            objUtileriaComboMotivo.fn_ContenidoConboxMotivo(objUtileriaComboAdjudicable);

            // se inicia el procedimiento
            string sRes = objConexion.generarSP("pa_ConsultarMonitorAdjudicable",60);
            //se valida que se inicio bien
            if (sRes == "1")
            {
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objReferencia.iIdClienteContable.ToString());
                objConexion.agregarParametroSP("@iIdUsuario", SqlDbType.Int, objReferencia.iIdUsuario.ToString());
                objConexion.agregarParametroSP("@iIdAduana", SqlDbType.Int, objReferencia.iIdAduana.ToString());
                objConexion.agregarParametroSP("@sNoReferenciaOpe", SqlDbType.VarChar, objReferencia.sNoReferenciaOpe);
                objConexion.agregarParametroSP("@iFechaCierreOpe", SqlDbType.Int, objReferencia.iFechaCierreOpe.ToString());
                objConexion.agregarParametroSP("@iFechaDespacho", SqlDbType.Int, objReferencia.iFechaDespacho.ToString());
            }
            //se obtiene la tabla de datos
            dtbDatos = objConexion.ejecutarProcRegistroMultiplesData();

            // se pasa el numero de filas(+1 por los datos de la columnas) para iniciar el array principal 
            arCuenta = new Dictionary<string, string>[dtbDatos.Rows.Count];

            //se recorre la tabla para otener loa datos
            for (int i = 0; i < dtbDatos.Rows.Count; i++)
            {
                //se crea un diccionario con los datos 
                Dictionary<string, string> dicCuentas = new Dictionary<string, string>();
                string sidReferencia = "";
                string sRefoperativa = "";
                //se recorre fila por culumna 
                for (int j = 0; j < dtbDatos.Columns.Count; j++)
                {
                    switch (dtbDatos.Columns[j].ColumnName.ToString())
                    {
                        case "idSubReferencia":
                            sidReferencia = dtbDatos.Rows[i][j].ToString();
                            break;
                        case "sUsuario":
                            dicCuentas.Add(dtbDatos.Columns[j].ColumnName.ToString(), dtbDatos.Rows[i][j].ToString()+"<div class='text-center'><span class='fa fa-pencil-square fa-green-sm col-lg-6' onclick ='javascript:fn_EditarCliente("+ sidReferencia + ","+sRefoperativa+");'></span></div>");
                            break;
                        case "sMotivoAtraso":
                            dicCuentas.Add(dtbDatos.Columns[j].ColumnName.ToString(),
                       "<select id='hslMotivo" + sidReferencia + "' name='hslMotivo" + sidReferencia + "' data-width='150px' data-live-search='true' title='' data-container='body' class='selectpicker selectAdjudicable'>"
                       + "<option value='' style='display: none;' selected>" + dtbDatos.Rows[i][j].ToString() + "</option>" + objUtileriaComboMotivo.sContenido + "</select>"
                           );
                            break;
                        case "sAdjudicable":
                            dicCuentas.Add(dtbDatos.Columns[j].ColumnName.ToString(),
                       "<div><select id='hslAdjudicable" + sidReferencia + "' name='hslAdjudicable" + sidReferencia + "' data-width='150PX' data-live-search='true' title='' data-container='body' class='selectpicker selectAdjudicable'>"
                        + "<option value='' style='display: none;' selected>" + dtbDatos.Rows[i][j].ToString() + "</option>" + objUtileriaComboAdjudicable.sContenido + "</select></div>"
                            );
                            break;
                        case "sPendienteEspecifico":
                            dicCuentas.Add(dtbDatos.Columns[j].ColumnName.ToString(), "<input type='text' id='htxtPendiente" + sidReferencia + "' name='htxtPendiente" + sidReferencia +
                           "' class='input-sm form-control EditPendiente' runat='server' placeholder='" + dtbDatos.Rows[i][j].ToString() + "' maxlength='250' style='width: 150px;'/>");

                            break;
                        case "sNoReferenciaOpe2":
                            sRefoperativa= dtbDatos.Rows[i][j].ToString();
                            break;
                        default:
                            dicCuentas.Add(dtbDatos.Columns[j].ColumnName.ToString(), dtbDatos.Rows[i][j].ToString());
                            break;
                    }
                    
                    //else
                    //{
                    //    dicCuentas.Add(dtbDatos.Columns[j].ColumnName.ToString(), dtbDatos.Rows[i][j].ToString());
                    //}
                    //if (dtbDatos.Columns[j].ColumnName.ToString() == "sMotivoAtraso")
                    //{
                    //    dicCuentas.Add(dtbDatos.Columns[j].ColumnName.ToString(),
                    //    "<select id='hslMotivo" + sidReferencia + "' name='hslMotivo" + sidReferencia + "' data-width='150px' data-live-search='true' title='' class='selectpicker'>"
                    //    +"<option value='' selected>" + dtbDatos.Rows[i][j].ToString() + "</option>" +objUtileriaComboMotivo.sContenido+"</select>"
                    //        );
                    //}
                    //if (dtbDatos.Columns[j].ColumnName.ToString()== "sAdjudicable")
                    //{
                    //    dicCuentas.Add(dtbDatos.Columns[j].ColumnName.ToString(),
                    //   "<select id='hslAdjudicable" + sidReferencia + "' name='hslAdjudicable" + sidReferencia + "' data-width='150px' data-live-search='true' title='' class='selectpicker'>"
                    //    + "<option value='' selected>" + dtbDatos.Rows[i][j].ToString() + "</option>" + objUtileriaComboAdjudicable.sContenido + "</select>"
                    //        );
                    //}
                    //if (dtbDatos.Columns[j].ColumnName.ToString() == "sPendienteEspecifico")
                    //{
                    //    dicCuentas.Add(dtbDatos.Columns[j].ColumnName.ToString(), "<input type='text' id='htxtPendiente" + sidReferencia + "' name='htxtPendiente" + sidReferencia + 
                    //        "' class='input-sm form-control EditPendiente' runat='server' placeholder='" + dtbDatos.Rows[i][j].ToString() + "' maxlength='250' style='width: 150px;'/>");
                        
                    //}



                }
                //se agrega dccionadio de datos al arreglo princal(ocupando el lugar +1)
                arCuenta[i] = dicCuentas;
            }
            //se regresa la tabla
            return arCuenta;
        }
        catch (Exception ex)
        {
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = "Error inesperado en el log :" + ex.Message;
            return arCuenta;
        }
        

    }


}