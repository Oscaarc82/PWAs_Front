using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de SolicitudTransferencia
/// </summary>
public class SolicitudTransferencia
{

    public SolicitudTransferencia()
    {
        iComisionista = 0;
    }

    //Se declaran las variables de la clase
    public int iIdSolicitudTransferencia { get; set; }
    public string sIdSolicitudTransferencia { get; set; }
    public string sNumeroSolicitud { get; set; }
    public int iIdReferencia { get; set; }
    public string sRefAdministrativa { get; set; }
    public string sRefOperativa { get; set; }
    public int iIdAduana { get; set; }
    public int iIdComitente { get; set; }
    public string sGuiaMaster { get; set; }
    public string sGuiaHouse { get; set; }
    public int iIdClientePrimario { get; set; }

    public string sClientePrimario { get; set; }
    public string sRFCClientePrimario { get; set; }
    public int iIdClienteSecundario { get; set; }
    public string sClienteSecundario { get; set; }
    public string sRFCClienteSecundario { get; set; }
    public int iIdProveedor { get; set; }
    public string sRFCProveedor { get; set; }
    public int iIdTipoMoneda { get; set; }
    public float fComision { get; set; }
    public int iIdTipoCambio { get; set; }
    public float fMontoTotal { get; set; }
    public string sMontoTotal { get; set; }
    public int iIdBanco { get; set; }
    public int iIdCuentaBancaria { get; set; }
    public string sNombreSolicitante { get; set; }
    public string sEncargadoTesoreria { get; set; }
    public string sFirmaOperaciones { get; set; }
    public int iIdFirmaOperaciones { get; set; }
    public string sObservaciones { get; set; }
    public string sCargoA { get; set; }
    public string sFechaAlta { get; set; }
    public string sHoraAlta { get; set; }
    public int iIdCliente { get; set; }
    public int iIdServicio { get; set; }
    public int iIdServicioSolicitudTransferencia { get; set; }
    public string sRutaPDF { get; set; }
    public int iRutaS3 { get; set; }
    public float fMontoServicio { get; set; }
    public string sNombreArchivo { get; set; }
    public int iIdSubReferencia { get; set; }
    public string sInstancia { get; set; }
    //-----------------------------------------

    public string sAduana { get; set; }
    public int sNombreClientePrimario { get; set; }
    public int iIdTipoSolicitud { get; set; }
    public int iIdPdfSolicitud { get; set; }

    // variables para comprobar solicitud de transferencia
    public string sServicio { get; set; }
    public string sEstatus { get; set; }
    public string sNomEstatus { get; set; }
    public float fMontoFactura { get; set; }
    public float fMontoSolicitud { get; set; }
    public string sMontoSolicitud { get; set; }
    public float fDiferencia { get; set; }
    public float fFaltante { get; set; }
    public float fRestante { get; set; }
    public bool bIndicador { get; set; }
    public int iIdFactura { get; set; }
    public string sNoFactura { get; set; }
    public string arrIdFactura { get; set; }
    public int iTotal { get; set; }
    public int iTotalCrearSolicitud { get; set; }

    public float fTipoCambio { get; set; }
    public string sMontoOtrasSolicitud { get; set; }
    public int iOpcionComprobacion { get; set; }
    public string sPeriodo { get; set; }
    //Atributos para solicutd de transferencia propia
    public string sOficina { get; set; }
    public string sOrdenCompra { get; set; }
    public int iIdOficina { get; set; }
    public string sCliente { get; set; }
    public string sServicios { get; set; }
    public string sProveedor { get; set; }
    public string sRfcCliente { get; set; }
    public string sRfcProveedor { get; set; }
    public int iIdMoneda { get; set; }
    public float fMontoCambio { get; set; }

    //Se declaran atributos generales
    public int iResultado { get; set; }
    public string sMensaje { get; set; }
    public string sContenido { get; set; }
    public int iIdUsuario { get; set; }
    public string sPedimento { get; set; }
    // Atributo para saber si fue carga manual o no
    public string sTipoCarga { get; set; }

    public int iIdTipoReferencia { get; set; }

    public float fMontoSolicitudUSD { get; set; }
    public string sMontoSolicitudUSD { get; set; }

    //Variables para tipo cambio
    public float fTotalFacturas { get; set; }
    public float fTotalSolicitud { get; set; }
    public float fTotalTipoCambio { get; set; }

    //Variables Saldo favor
    public float fSaldoDisponible { get; set; }
    public float fMontoSaldoFavor { get; set; }
    public string saldos { get; set; }
    public int iIdSaldoFavor { get; set; }
    public int iOpcion { get; set; }
    public string sCuentaBancaria { get; set; }

    //Variables Cargos Operativos
    public int iAplicaCargo { get; set; }
    public string sNomAutoriza { get; set; }
    public string sCodEmpleado { get; set; }
    public string sAdjudicable { get; set; }

    // objeto de Deposito en Garantia
    public DepositoGarantia objDepositoGarantia { get; set; }
    // variable para saber si es para el comisionista o comitente
    public int iComisionista { get; set; }
    public string sComisionista { get; set; }
    public string sTipoSolicitud { get; set; }
    public string sFechaPago { get; set; }
    public string sFechaComprobacion { get; set; }
    public string sRuta { get; private set; }
    List<string> lstColumnasExcel = new List<string>();
   

    public decimal dMontoSolicitud { get; set; }
    public decimal dMontoFactura { get; set; }
    public decimal dMonto { get; set; }
    public decimal dMontoOtrasSolicitud { get; set; }
    public decimal dMontoTotal { get; set; }
    public decimal dDiferencia { get; set; }
    


    /// <summary>
    /// Método para obtener RFC cliente
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_ObtenerRFCCliente(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT tc.rfc FROM tCliente tc WHERE tc.idCliente=" + objSolicitudTransferencia.iIdCliente.ToString();
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objSolicitudTransferencia.sMensaje = sRes[1];
    }

    /// <summary>
    /// Método para obtener RFC proveedor
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_ObtenerRFCProveedor(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT tp.rfc FROM tProveedor tp WHERE tp.idProveedor=" + objSolicitudTransferencia.iIdProveedor.ToString();
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objSolicitudTransferencia.sMensaje = sRes[1];
    }

    /// <summary>
    /// Método para guardar la solicitud de transferencia
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_GuardarSolicitudTransferencia(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarSolicitudTransferencia", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSolicitudTransferencia", SqlDbType.Int, objSolicitudTransferencia.iIdSolicitudTransferencia.ToString());
                objConexion.agregarParametroSP("@iIdReferencia", SqlDbType.VarChar, objSolicitudTransferencia.iIdReferencia.ToString());
                objConexion.agregarParametroSP("@iIdAduana", SqlDbType.Int, objSolicitudTransferencia.iIdAduana.ToString());
                objConexion.agregarParametroSP("@sGuiaMaster", SqlDbType.VarChar, objSolicitudTransferencia.sGuiaMaster);
                objConexion.agregarParametroSP("@sGuiaHouse", SqlDbType.VarChar, objSolicitudTransferencia.sGuiaHouse);
                objConexion.agregarParametroSP("@iIdClientePrimario", SqlDbType.Int, objSolicitudTransferencia.iIdClientePrimario.ToString());
                objConexion.agregarParametroSP("@iIdClienteSecundario", SqlDbType.Int, objSolicitudTransferencia.iIdClienteSecundario.ToString());
                objConexion.agregarParametroSP("@iIdProveedor", SqlDbType.Int, objSolicitudTransferencia.iIdProveedor.ToString());
                objConexion.agregarParametroSP("@iIdTipoMoneda", SqlDbType.Int, objSolicitudTransferencia.iIdTipoMoneda.ToString());
                objConexion.agregarParametroSP("@fComision", SqlDbType.Float, objSolicitudTransferencia.fComision.ToString());
                objConexion.agregarParametroSP("@iIdTipoCambio", SqlDbType.Int, objSolicitudTransferencia.iIdTipoCambio.ToString());
                objConexion.agregarParametroSP("@fMontoTotal", SqlDbType.Float, objSolicitudTransferencia.fMontoTotal.ToString());
                objConexion.agregarParametroSP("@iIdBanco", SqlDbType.Int, objSolicitudTransferencia.iIdBanco.ToString());
                objConexion.agregarParametroSP("@iIdCuentaBancaria", SqlDbType.Int, objSolicitudTransferencia.iIdCuentaBancaria.ToString());
                objConexion.agregarParametroSP("@sNombreSolicitante", SqlDbType.VarChar, objSolicitudTransferencia.sNombreSolicitante);
                objConexion.agregarParametroSP("@sEncargadoTesoreria", SqlDbType.VarChar, objSolicitudTransferencia.sEncargadoTesoreria);
                objConexion.agregarParametroSP("@sFirmaOperaciones", SqlDbType.VarChar, objSolicitudTransferencia.sFirmaOperaciones);
                objConexion.agregarParametroSP("@sObservaciones", SqlDbType.VarChar, objSolicitudTransferencia.sObservaciones);
                objConexion.agregarParametroSP("@sCargoA", SqlDbType.VarChar, objSolicitudTransferencia.sCargoA);
                objConexion.agregarParametroSP("@iIdTipoSolicitud", SqlDbType.Int, objSolicitudTransferencia.iIdTipoSolicitud.ToString());
                objConexion.agregarParametroSP("@fTipoCambio", SqlDbType.Float, objSolicitudTransferencia.fTipoCambio.ToString());
                objConexion.agregarParametroSP("@iComisionista", SqlDbType.Float, objSolicitudTransferencia.iComisionista.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objSolicitudTransferencia.iResultado = 1;
                    objSolicitudTransferencia.sMensaje = "Solicitud de transferencia guardada con éxito.";
                    objSolicitudTransferencia.iIdSolicitudTransferencia = int.Parse(sResOut[1]);
                }
                else
                {
                    //Se retorna el mensaje de error
                    objSolicitudTransferencia.iResultado = 0;
                    objSolicitudTransferencia.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objSolicitudTransferencia.iResultado = 0;
                objSolicitudTransferencia.sMensaje = ex.Message;
            }
        }
    }

    public void fn_ValidarServicioSolicitudGPExiste(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT COUNT(*) FROM tServicioSolicitudTransferenciaGP tsst WHERE tsst.idSolicitudTransferencia=" + objSolicitudTransferencia.iIdSolicitudTransferencia + " and tsst.idServicio=" + objSolicitudTransferencia.iIdServicio;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objSolicitudTransferencia.iResultado = int.Parse(sRes[1]);
        //Se retorna mensaje en caso de que el ciente ya este asignado
        objSolicitudTransferencia.sMensaje = "El servicio ya está asignado a la solicitud.";
    }

    public void fn_GuardarServicioSolicitudGP(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        //Se crea arreglo con atributos
        string[] arrAtributos = { "fMontoTotal", "fMontoSolicitud" };
        //Se crea la consulta
        string sQuery = @"SELECT (SELECT SUM(tsst.total) FROM tServicioSolicitudTransferenciaGP tsst 
                        WHERE tsst.idSolicitudTransferencia=tst.idSolTransferenciaGP) AS fMontoTotal
                        ,CASE WHEN idMoneda=1 THEN montoOriginal ELSE montoTotal END AS fMontoSolicitud 
                        FROM tSolTransferenciaGP tst WHERE tst.idSolTransferenciaGP=" + objSolicitudTransferencia.iIdSolicitudTransferencia;
        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<SolicitudTransferencia>(sQuery, arrAtributos, objSolicitudTransferencia);
        objSolicitudTransferencia.fMontoTotal += objSolicitudTransferencia.fMontoServicio;
        //Se verifican totales
        if (objSolicitudTransferencia.fMontoTotal > objSolicitudTransferencia.fMontoSolicitud)
        {
            //Se retorna estado
            objSolicitudTransferencia.iResultado = 2;
            objSolicitudTransferencia.sMensaje = "La suma de los montos de servicios es superior al monto total de la solicitud de transferencia";
        }
        else
        {

            //Se verifica existencia del SP
            string sRes1 = objConexion.generarSP("pa_GuardarServicioSolicitudTransferenciaGP", 0);
            if (sRes1 == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@iIdSolicitudTransferencia", SqlDbType.Int, objSolicitudTransferencia.iIdSolicitudTransferencia.ToString());
                    objConexion.agregarParametroSP("@iIdServicio", SqlDbType.Int, objSolicitudTransferencia.iIdServicio.ToString());
                    objConexion.agregarParametroSP("@fMontoServicio", SqlDbType.Float, objSolicitudTransferencia.fMontoServicio.ToString());
                    //Se ejecuta el SP
                    sRes1 = objConexion.ejecutarProc();
                    if (sRes1 == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objSolicitudTransferencia.iResultado = 1;
                        objSolicitudTransferencia.sMensaje = "Servicio guardado con éxito";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objSolicitudTransferencia.iResultado = 0;
                        objSolicitudTransferencia.sMensaje = sRes1;
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objSolicitudTransferencia.iResultado = 0;
                    objSolicitudTransferencia.sMensaje = ex.Message;
                }
            }
        }
    }

    /// <summary>
    /// Método para generar el reporte de solicitudes de transferencia
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    /// <param name="sFechaIni"></param>
    /// <param name="sFechaFin"></param>
    public void fn_generaReporteSolicitud(SolicitudTransferencia objSolicitudTransferencia, string sFechaIni, string sFechaFin,string sComisionista, bool bDemo)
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
            string sRutaArchivoError = HttpContext.Current.Server.MapPath("../../Documentos/GastosPropios/Reportes/ReporteST/ReporteDetalleSolicitudTransferencia" + sFecha + ".xlsx");
            ExcelPackage objReporteExcel = new ExcelPackage(new FileInfo(sRutaArchivoError));
            var objHojaReporte = objReporteExcel.Workbook.Worksheets.Add("Reporte");
            objSolicitudTransferencia.sRuta = "../../Documentos/GastosPropios/Reportes/ReporteST/ReporteDetalleSolicitudTransferencia" + sFecha + ".xlsx";

            // Se llena lista con columnas para excel.
            lstColumnasExcel.Add("No Solicitud Transferencia");
            lstColumnasExcel.Add("Referencia Administrativa");
            lstColumnasExcel.Add("Referencia Operativa");
            lstColumnasExcel.Add("Aduana");
            lstColumnasExcel.Add("Cliente");
            lstColumnasExcel.Add("Proveedor");
            lstColumnasExcel.Add("Estatus");
            lstColumnasExcel.Add("Tipo Cambio");
            lstColumnasExcel.Add("Fecha Alta");
            lstColumnasExcel.Add("Fecha Pago");
            lstColumnasExcel.Add("Fecha Comprobación");
            lstColumnasExcel.Add("Monto Total");
            lstColumnasExcel.Add("Observaciones");
            lstColumnasExcel.Add("Servicio");
            lstColumnasExcel.Add("No Factura");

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

            if (!objSolicitudTransferencia.sNumeroSolicitud.Equals("") && objSolicitudTransferencia.sNumeroSolicitud != null) sCadena += "AND tsf.noSolicitudTransferencia LIKE('%" + objSolicitudTransferencia.sNumeroSolicitud + "%')";
            if (!objSolicitudTransferencia.sRefAdministrativa.Equals("") && objSolicitudTransferencia.sRefAdministrativa != null) sCadena += "AND tsr.refAdministrativa LIKE('%" + objSolicitudTransferencia.sRefAdministrativa + "%')";
            if (!objSolicitudTransferencia.sRefOperativa.Equals("") && objSolicitudTransferencia.sRefOperativa != null) sCadena += "AND tsr.refOperativa LIKE('%" + objSolicitudTransferencia.sRefOperativa + "%')";
            if (!objSolicitudTransferencia.sAduana.Equals("") && objSolicitudTransferencia.sAduana != null) sCadena += "AND ca.denominacion LIKE('%" + objSolicitudTransferencia.sAduana + "%')";
            if (!objSolicitudTransferencia.sCliente.Equals("") && objSolicitudTransferencia.sCliente != null) sCadena += "AND tc.nomCliente LIKE('%" + objSolicitudTransferencia.sCliente + "%')";
            if (!objSolicitudTransferencia.sProveedor.Equals("") && objSolicitudTransferencia.sProveedor != null) sCadena += "AND tp.nomProveedor LIKE('%" + objSolicitudTransferencia.sProveedor + "%')";
            if (!objSolicitudTransferencia.sEstatus.Equals("") && objSolicitudTransferencia.sEstatus != null) sCadena += "AND cesf.nomEstatusSolTransferencia LIKE('%" + objSolicitudTransferencia.sEstatus + "%')";
            if (!objSolicitudTransferencia.sFechaAlta.Equals("") && objSolicitudTransferencia.sFechaAlta != null) sCadena += "AND CONVERT(VARCHAR(100), tsf.fechaAlta,103) LIKE('%" + objSolicitudTransferencia.sFechaAlta + "%')";
            if (!objSolicitudTransferencia.sFechaPago.Equals("") && objSolicitudTransferencia.sFechaPago != null) sCadena += "AND (SELECT TOP(1)FechaPago FROM tLogPagoSolicitudTrans WHERE idSolicitudTransferencia=tsf.idSolicitudTransferencia),103) LIKE('%" + objSolicitudTransferencia.sFechaPago + "%')";
            if (!sComisionista.Equals("") && sComisionista != null) sCadena += "AND Comisionista=(case when('nad global' like'%"+sComisionista+"%')then 1 else 0 end) ";

            //Opciones de filtrado adicional 10/06/2021
            if (!sFechaIni.Equals("") && sFechaIni != null && !sFechaFin.Equals("") && sFechaFin != null)
            {
                //Variable de fechas
                DateTime dtFechaIni = DateTime.ParseExact(sFechaIni, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime dtFechaFin = DateTime.ParseExact(sFechaFin, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                sCadena += "AND convert(date,tsf.fechaAlta)>='" + dtFechaIni.ToString("yyyy-MM-dd") + "' and  convert(date,tsf.fechaAlta)<='" + dtFechaFin.ToString("yyyy-MM-dd") + "' ";
            }

            if (bDemo)
            {
                if (!objSolicitudTransferencia.sNumeroSolicitud.Equals("") && objSolicitudTransferencia.sNumeroSolicitud != null) sCadena += "AND tsf.noSolicitudTransferencia LIKE('%" + objSolicitudTransferencia.sNumeroSolicitud + "%')";
                if (!objSolicitudTransferencia.sRefAdministrativa.Equals("") && objSolicitudTransferencia.sRefAdministrativa != null) sCadena += "AND tsr.refAdministrativa LIKE('%" + objSolicitudTransferencia.sRefAdministrativa + "%')";
                if (!objSolicitudTransferencia.sRefOperativa.Equals("") && objSolicitudTransferencia.sRefOperativa != null) sCadena += "AND tsr.refOperativa LIKE('%" + objSolicitudTransferencia.sRefOperativa + "%')";
                if (!objSolicitudTransferencia.sAduana.Equals("") && objSolicitudTransferencia.sAduana != null) sCadena += "AND ca.denominacion LIKE('%" + objSolicitudTransferencia.sAduana + "%')";
                if (!objSolicitudTransferencia.sCliente.Equals("") && objSolicitudTransferencia.sCliente != null) sCadena += "AND tc.nomCliente LIKE('%" + objSolicitudTransferencia.sCliente + "%')";
                if (!objSolicitudTransferencia.sProveedor.Equals("") && objSolicitudTransferencia.sProveedor != null) sCadena += "AND tp.nomProveedor LIKE('%" + objSolicitudTransferencia.sProveedor + "%')";
                if (!objSolicitudTransferencia.sEstatus.Equals("") && objSolicitudTransferencia.sEstatus != null) sCadena += "AND cesf.nomEstatusSolTransferencia LIKE('%" + objSolicitudTransferencia.sEstatus + "%')";
                if (!objSolicitudTransferencia.sFechaAlta.Equals("") && objSolicitudTransferencia.sFechaAlta != null) sCadena += "AND CONVERT(VARCHAR(100), tsf.fechaAlta,103) LIKE('%" + objSolicitudTransferencia.sFechaAlta + "%')";
                if (!objSolicitudTransferencia.sFechaPago.Equals("") && objSolicitudTransferencia.sFechaPago != null) sCadena += "AND (SELECT TOP(1)FechaPago FROM tLogPagoSolicitudTrans WHERE idSolicitudTransferencia=tsf.idSolicitudTransferencia),103) LIKE('%" + objSolicitudTransferencia.sFechaPago + "%')";
                if (!sComisionista.Equals("") && sComisionista != null) sCadena += "AND Comisionista=(case when('nad global' like'%" + sComisionista + "%')then 1 else 0 end) ";

                //Opciones de filtrado adicional 10/06/2021
                if (!sFechaIni.Equals("") && sFechaIni != null && !sFechaFin.Equals("") && sFechaFin != null)
                {
                    //Variable de fechas
                    DateTime dtFechaIni = DateTime.ParseExact(sFechaIni, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    DateTime dtFechaFin = DateTime.ParseExact(sFechaFin, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    sCadena += "AND convert(date,tsf.fechaAlta)>='" + dtFechaIni.ToString("yyyy-MM-dd") + "' and  convert(date,tsf.fechaAlta)<='" + dtFechaFin.ToString("yyyy-MM-dd") + "' ";
                }

                sQuery = "SELECT noSolicitudTransferencia sNoSolTransferencia, " +
                "tsr.refAdministrativa sRefAdministrativa, " +
                "tsr.refOperativa sRefOperativa, " +
                "ca.denominacion sAduana, " +
                "tc.nomCliente sCliente, " +
                "tp.nomProveedor sProveedor, " +
                "cesf.nomEstatusSolTransferencia sEstatus, " +
                "CASE WHEN tsf.idTipoMoneda=1 THEN '$' + CONVERT(VARCHAR(100), CONVERT(MONEY,1)) ELSE '$' + CONVERT(VARCHAR(100), CONVERT(MONEY,tsf.montoTipoCambio)) END fTipoCambio, " +
                "CONVERT(VARCHAR(100), tsf.fechaAlta,103) sFechaAlta, " +
                "CONVERT(VARCHAR(100),(SELECT TOP(1)FechaPago FROM tLogPagoSolicitudTrans WHERE idSolicitudTransferencia=tsf.idSolicitudTransferencia),103) sFechaPago, " +
                "CASE WHEN tsf.idEstatusSolicitudTrans !=6 THEN 'N/A' ELSE CONVERT(VARCHAR(100),(select top 1 FechaComprobacion from tLogComprobacionSolicitudTrans where idSolicitudTransferencia = tsf.idSolicitudTransferencia order by FechaComprobacion desc ),103) END sFechaComprobacion, " +
                "(SELECT '$' + CONVERT(VARCHAR(100), CONVERT(MONEY,montoTotal), 1)) AS sMontoTotal, " +
                "(SELECT TOP(1)observaciones FROM tLogSolTransferencia_WS where noSolicitudTransferencia=tsf.noSolicitudTransferencia) sObservaciones, " +
                "(SELECT cs.cveSunServicio + ' - ' + cs.descripcion FROM cServicio cs WHERE cs.idServicio=tstt.idServicio) sServicio, " +
                "(select noFactura from tFactura where idFactura = tstf.idFactura) sNoFactura " +
                "FROM tSolicitudTransferencia tsf " +
                    "INNER JOIN tSubReferencia tsr on tsr.idSubReferencia = tsf.idSubreferencia " +
                    "INNER JOIN cAduana ca on ca.idAduana=tsf.idAduana " +
                    "INNER JOIN tCliente tc on tc.idCliente=tsf.idClientePrimario " +
                    "INNER JOIN tProveedor tp on tp.idProveedor=tsf.idProveedor " +
                    "INNER JOIN cEstatusSolicitudTrans cesf on cesf.idEstatusSolicitudTrans=tsf.idEstatusSolicitudTrans " +
                    "LEFT JOIN tSolicitudTransferenciaFactura tstf on tstf.idSolicitudTransferencia = tsf.idSolicitudTransferencia " +
                    "LEFT JOIN tServicioSolicitudTransferencia tstt on tstt.idSolicitudTransferencia = tstf.idSolicitudTransferencia " +
                            "where tsf.idEstatusSolicitudTrans not in (5) " + sCadena;

                // Coloca datos de consulta en Datatable
                objDatos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);

            } else {

                if (!objSolicitudTransferencia.sNumeroSolicitud.Equals("") && objSolicitudTransferencia.sNumeroSolicitud != null) sCadena += "AND tsf.noSolicitudTransferencia LIKE('%" + objSolicitudTransferencia.sNumeroSolicitud + "%')";
                if (!objSolicitudTransferencia.sRefAdministrativa.Equals("") && objSolicitudTransferencia.sRefAdministrativa != null) sCadena += "AND tsr.refAdministrativa LIKE('%" + objSolicitudTransferencia.sRefAdministrativa + "%')";
                if (!objSolicitudTransferencia.sRefOperativa.Equals("") && objSolicitudTransferencia.sRefOperativa != null) sCadena += "AND tsr.refOperativa LIKE('%" + objSolicitudTransferencia.sRefOperativa + "%')";
                if (!objSolicitudTransferencia.sAduana.Equals("") && objSolicitudTransferencia.sAduana != null) sCadena += "AND tsr.denominacion LIKE('%" + objSolicitudTransferencia.sAduana + "%')";
                if (!objSolicitudTransferencia.sCliente.Equals("") && objSolicitudTransferencia.sCliente != null) sCadena += "AND tc.nomCliente LIKE('%" + objSolicitudTransferencia.sCliente + "%')";
                if (!objSolicitudTransferencia.sProveedor.Equals("") && objSolicitudTransferencia.sProveedor != null) sCadena += "AND tp.nomProveedor LIKE('%" + objSolicitudTransferencia.sProveedor + "%')";
                if (!objSolicitudTransferencia.sEstatus.Equals("") && objSolicitudTransferencia.sEstatus != null) sCadena += "AND tsf.nomEstatusSolTransferencia LIKE('%" + objSolicitudTransferencia.sEstatus + "%')";
                if (!objSolicitudTransferencia.sFechaAlta.Equals("") && objSolicitudTransferencia.sFechaAlta != null) sCadena += "AND CONVERT(VARCHAR(100), tsf.fechaAlta,103) LIKE('%" + objSolicitudTransferencia.sFechaAlta + "%')";
                if (!objSolicitudTransferencia.sFechaPago.Equals("") && objSolicitudTransferencia.sFechaPago != null) sCadena += "AND (SELECT TOP(1)FechaPago FROM tLogPagoSolicitudTrans WHERE idSolicitudTransferencia=tsf.idSolicitudTransferencia),103) LIKE('%" + objSolicitudTransferencia.sFechaPago + "%')";
                if (!sComisionista.Equals("") && sComisionista != null) sCadena += "AND Comisionista=(case when('nad global' like'%" + sComisionista + "%')then 1 else 0 end) ";

                //Opciones de filtrado adicional 10/06/2021
                if (!sFechaIni.Equals("") && sFechaIni != null && !sFechaFin.Equals("") && sFechaFin != null)
                {
                    //Variable de fechas
                    DateTime dtFechaIni = DateTime.ParseExact(sFechaIni, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    DateTime dtFechaFin = DateTime.ParseExact(sFechaFin, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    sCadena += "AND convert(date,tsf.fechaAlta)>='" + dtFechaIni.ToString("yyyy-MM-dd") + "' and  convert(date,tsf.fechaAlta)<='" + dtFechaFin.ToString("yyyy-MM-dd") + "' ";
                }

                sQuery = "SELECT noSolicitudTransferencia sNoSolTransferencia, " +
                "tsr.refAdministrativa sRefAdministrativa, " +
                "tsr.refOperativa sRefOperativa, " +
                "tsr.denominacion sAduana, " +
                "tc.nomCliente sCliente, " +
                "tp.nomProveedor sProveedor, " +
                "tsf.nomEstatusSolTransferencia sEstatus, " +
                "CASE WHEN tsf.idTipoMoneda=1 THEN '$' + CONVERT(VARCHAR(100), CONVERT(MONEY,1)) ELSE '$' + CONVERT(VARCHAR(100), CONVERT(MONEY,tsf.montoTipoCambio)) END fTipoCambio, " +
                "CONVERT(VARCHAR(100), tsf.fechaAlta,103) sFechaAlta, " +
                "CONVERT(VARCHAR(100),(SELECT TOP(1)FechaPago FROM tLogPagoSolicitudTrans WHERE idSolicitudTransferencia=tsf.idSolicitudTransferencia),103) sFechaPago, " +
                "CASE WHEN tsf.idEstatusSolicitudTrans !=6 THEN 'N/A' ELSE CONVERT(VARCHAR(100),(select top 1 FechaComprobacion from tLogComprobacionSolicitudTrans where idSolicitudTransferencia = tsf.idSolicitudTransferencia order by FechaComprobacion desc ),103) END sFechaComprobacion, " +
                "(SELECT '$' + CONVERT(VARCHAR(100), CONVERT(MONEY,montoTotal), 1)) AS sMontoTotal, " +
                "(SELECT TOP(1)observaciones FROM tLogSolTransferencia_WS where noSolicitudTransferencia=tsf.noSolicitudTransferencia) sObservaciones, " +
                "tstt.cveSunServicio + ' - ' + tstt.descripcion sServicio, " +
                "(select noFactura from tFactura where idFactura = tstf.idFactura) sNoFactura  " +
                "FROM tSolicitudTransferencia tsf " +
                    "INNER JOIN tSubReferencia tsr on tsr.idSubReferencia = tsf.idSubreferencia " +
                    "INNER JOIN tCliente tc on tc.idCliente=tsf.idClientePrimario " +
                    "INNER JOIN tProveedor tp on tp.idProveedor=tsf.idProveedor " +
                    "LEFT JOIN tSolicitudTransferenciaFactura tstf on tstf.idSolicitudTransferencia = tsf.idSolicitudTransferencia " +
                    "LEFT join tServicioSolicitudTransferencia tstt on tstt.idSolicitudTransferencia = tstf.idSolicitudTransferencia " +
                    
                        "where tsf.idEstatusSolicitudTrans not in (5) " + sCadena;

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
            objSolicitudTransferencia.iResultado = 0;
            objSolicitudTransferencia.sMensaje = ex.Message;
        }
    }

    public void fn_ObtenerDatosOrdenCompra(SolicitudTransferencia objSolicitudTransferencia)
    {
        Conexion objConexion = new Conexion();
        string[] arrAtributos = { "sOficina", "iIdOficina", "sCliente", "iIdCliente", "sRfcCliente", "sProveedor", "iIdProveedor", "sRfcProveedor", "iIdMoneda", "fMontoTotal", "sServicios" };

        string sQuery = "select tof.nombreOficina sOficina, tof.idOficina iIdOficina, tc.nomCliente sCliente, tc.idCliente iIdCliente, tc.rfc sRfcCliente,  " +
                        "tp.nomProveedor sProveedor,tp.idProveedor iIdProveedor, tp.rfc sRfcProveedor, tg.idMoneda iIdMoneda, case when tg.idMoneda != 1 then (select SUM(valorTotalTrans) FROM tOrdenCompra_ION where noOrdenCompra=tg.codigoGasto and comisionista=(select cveComitente from tComitente where idComitente=tg.idComitente)) else (select SUM(valorTotalBase) FROM tOrdenCompra_ION where noOrdenCompra=tg.codigoGasto and comisionista=(select cveComitente from tComitente where idComitente=tg.idComitente)) end fMontoTotal, " +
                        "(SELECT STUFF((SELECT ', ''' + cveSunServicio + '''' FROM cServicio cs INNER JOIN tGastoServicio tgs ON tgs.idServicio = cs.idServicio where tgs.idGasto=tg.idGasto FOR XML PATH ('')),1,2, '')) sServicios " +
                        "from tGasto tg inner join tOrdenCompra_ION tocion on tg.codigoGasto=tocion.noOrdenCompra inner join tOficina tof on tof.codigo = tocion.codOficina " +
                        "inner join tCliente tc on tc.rfc = (select rfc from tComitente where idComitente=tg.idComitente) inner join tProveedor tp on tp.idProveedor = tg.idProveedor where tg.idGasto = " + objSolicitudTransferencia.iIdSubReferencia + " and tof.idOficina in (select idOficina from tOficinaAduana where idAduana in (select idAduana from tComitenteAduana where idComitente=tg.idComitente))";
        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<SolicitudTransferencia>(sQuery, arrAtributos, objSolicitudTransferencia);
        //Se asigna el resultado
        objSolicitudTransferencia.iResultado = 1;
    }

    public void fn_ObtenerDatosSolicitudGP(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = {"sNumeroSolicitud","sOrdenCompra", "sOficina", "iIdOficina", "sCliente", "iIdCliente", "sRfcCliente", "sProveedor", "iIdProveedor",
            "sRfcProveedor", "iIdMoneda", "iIdTipoCambio", "fMontoCambio", "fMontoTotal", "iIdBanco", "iIdCuentaBancaria", "sNombreSolicitante",
            "sEncargadoTesoreria", "sFirmaOperaciones", "sObservaciones", "sCargoA", "iIdTipoSolicitud","sServicios" };
        //Se crea la consulta
        string sQuery = @"select tstgp.noSolicitudTransferencia sNumeroSolicitud, tg.codigoGasto sOrdenCompra
                        ,tof.nombreOficina sOficina, tof.idOficina iIdOficina, tc.nomCliente sCliente
                        , tc.idCliente iIdCliente, tc.rfc sRfcCliente, tp.nomProveedor sProveedor
                        ,tp.idProveedor iIdProveedor, tp.rfc sRfcProveedor, tg.idMoneda iIdMoneda
                        , tstgp.tipoCambio iIdTipoCambio, tstgp.montoConvertido fMontoCambio, tstgp.montoOriginal fMontoTotal
                        , (select idBanco from tProveedorCuentasBancarias where idProveedorCuentasBancarias=tstgp.idProveedorCuentasBancarias) iIdBanco
                        , tstgp.idProveedorCuentasBancarias iIdCuentaBancaria, tstgp.nombreSolicitante sNombreSolcitiante
                        , tstgp.encargadoTesoreria sEncargadoTesoreria, tstgp.firmaOperaciones sFirmaOperaciones, tstgp.observaciones sObservaciones
                        , tstgp.cargoA sCargoA, tstgp.idTipoSolicitudT iIdTipoSolicitud, (SELECT STUFF((SELECT ', ''' + cveSunServicio + '''' 
                        FROM cServicio cs INNER JOIN tGastoServicio tgs ON tgs.idServicio = cs.idServicio where tgs.idGasto=tg.idGasto FOR XML PATH ('')),1,2, '')) sServicios 
                        from tsoltransferenciagp tstgp 
                        inner join tGasto tg on tg.codigoGasto = tstgp.cveOrdenCompra and tg.idComitente=(select idComitente from tComitente where rfc=(select 
                        rfc from tCliente where idCliente=tstgp.idComitenteCliente))
                        inner join tOrdenCompra_ION tocion on tg.codigoGasto=tocion.noOrdenCompra and tocion.comisionista=(select cveComitente from tComitente where idComitente=tg.idComitente)
                        inner join tOficina tof on tof.codigo = tocion.codOficina 
                        inner join tCliente tc on tc.rfc = (select rfc from tComitente where idComitente=tg.idComitente) 
                        inner join tProveedor tp on tp.idProveedor = tg.idProveedor 
                        where idSolTransferenciaGP=" + objSolicitudTransferencia.iIdSolicitudTransferencia;
        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<SolicitudTransferencia>(sQuery, arrAtributos, objSolicitudTransferencia);
        //Se asigna el resultado
        objSolicitudTransferencia.iResultado = 1;
    }

    public void fn_GuardarSolicitudTransferenciaGP(SolicitudTransferencia objSolicitudTransferencia)
    {
        float fMonto = 0;
        if (objSolicitudTransferencia.iIdMoneda == 1)
            fMonto = objSolicitudTransferencia.fMontoTotal;
        else
            fMonto = objSolicitudTransferencia.fMontoTotal * objSolicitudTransferencia.fMontoCambio;
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SPss
        string sRes = objConexion.generarSP("pa_GuardarSolicitudTransferenciaGP", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSolTransfferencia", SqlDbType.Int, objSolicitudTransferencia.iIdSolicitudTransferencia.ToString());
                objConexion.agregarParametroSP("@sCveOrdenCompra", SqlDbType.VarChar, objSolicitudTransferencia.sOrdenCompra);
                objConexion.agregarParametroSP("@iIdOficina", SqlDbType.Int, objSolicitudTransferencia.iIdOficina.ToString());
                objConexion.agregarParametroSP("@iIdComitente", SqlDbType.Int, objSolicitudTransferencia.iIdCliente.ToString());
                objConexion.agregarParametroSP("@iIdProveedor", SqlDbType.Int, objSolicitudTransferencia.iIdProveedor.ToString());
                objConexion.agregarParametroSP("@iIdTipoMoneda", SqlDbType.Int, objSolicitudTransferencia.iIdTipoMoneda.ToString());
                objConexion.agregarParametroSP("@fComision", SqlDbType.Float, objSolicitudTransferencia.fComision.ToString());
                objConexion.agregarParametroSP("@iIdTipoCambio", SqlDbType.Int, objSolicitudTransferencia.iIdTipoCambio.ToString());
                objConexion.agregarParametroSP("@fMontoTotal", SqlDbType.Float, fMonto.ToString());
                objConexion.agregarParametroSP("@fMontoOriginal", SqlDbType.Float, objSolicitudTransferencia.fMontoTotal.ToString());
                objConexion.agregarParametroSP("@fMontoConvertido", SqlDbType.Float, objSolicitudTransferencia.fMontoCambio.ToString());
                objConexion.agregarParametroSP("@idProvCuentaBancaria", SqlDbType.Int, objSolicitudTransferencia.iIdCuentaBancaria.ToString());
                objConexion.agregarParametroSP("@sNombreSolicitante", SqlDbType.VarChar, objSolicitudTransferencia.sNombreSolicitante);
                objConexion.agregarParametroSP("@sEncargadoTesoreria", SqlDbType.VarChar, objSolicitudTransferencia.sEncargadoTesoreria);
                objConexion.agregarParametroSP("@sFirmaOperaciones", SqlDbType.VarChar, objSolicitudTransferencia.sFirmaOperaciones);
                objConexion.agregarParametroSP("@sObservaciones", SqlDbType.VarChar, objSolicitudTransferencia.sObservaciones);
                objConexion.agregarParametroSP("@sCargoA", SqlDbType.VarChar, objSolicitudTransferencia.sCargoA);
                objConexion.agregarParametroSP("@idTipoSolicitudT", SqlDbType.Int, objSolicitudTransferencia.iIdTipoSolicitud.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objSolicitudTransferencia.iResultado = 1;
                    objSolicitudTransferencia.sMensaje = "Solicitud de transferencia guardada con éxito.";
                    objSolicitudTransferencia.iIdSolicitudTransferencia = int.Parse(sResOut[1]);
                }
                else
                {
                    //Se retorna el mensaje de error
                    objSolicitudTransferencia.iResultado = 0;
                    objSolicitudTransferencia.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objSolicitudTransferencia.iResultado = 0;
                objSolicitudTransferencia.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para obtener datos de la referencia administrativa (nR20.05.18)
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_ObtenerDatosRefAdmin(SolicitudTransferencia objSolicitudTransferencia)
    {
        Conexion objConexion = new Conexion();
        string[] arrAtributos = {  "sRefOperativa", "iIdAduana", "sAduana", "iIdClientePrimario", "sRFCClientePrimario", "iIdClienteSecundario", "sRFCClienteSecundario",
                                                                           "sClientePrimario", "sClienteSecundario", "sGuiaMaster", "sGuiaHouse","iIdTipoReferencia"};
        string sQuery = "SELECT  tsr.refOperativa AS sRefOperativa, " +
                        "ca.idAduana AS iIdAduana, ca.aduana+'-'+ca.denominacion AS sAduana, " +
                        "tc.idCliente AS iIdClientePrimario ,tc.rfc AS sRfcClientePrimario, " +
                        "tcc.idCliente AS iIdClienteSecundario,tcc.rfc AS sRfcClienteSecundario, " +
                         "tc.nomCliente AS sClientePrimario, tcc.nomCliente AS sClienteSecundario, " +
                         "(Select TOP 1 tg.noGuiaMaster from tGuia tg join tGuiaReferencia tgr on tg.idGuia = tgr.idGuia where tgr.idSubReferencia=tsr.idSubreferencia) AS sGuiaMaster, " +
                        "(Select TOP 1 tg.noGuiaHouse from tGuia tg join tGuiaReferencia tgr on tg.idGuia = tgr.idGuia where tgr.idSubReferencia=tsr.idSubreferencia) AS sGuiaHouse, " +
                        " tsr.idTipoReferencia  AS iIdTipoReferencia " +
                         "FROM tSubReferencia tsr INNER JOIN cAduana ca ON tsr.idAduana=ca.idAduana " +
                        "LEFT JOIN tCliente tc ON tsr.idClienteOperativo=tc.idCliente " +
                        "LEFT JOIN tCliente tcc ON tsr.idClienteContable=tcc.idCliente WHERE tsr.idSubReferencia= " + objSolicitudTransferencia.iIdSubReferencia;
        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<SolicitudTransferencia>(sQuery, arrAtributos, objSolicitudTransferencia);
        //Se asigna el resultado
        objSolicitudTransferencia.iResultado = 1;


    }

    /// <summary>
    /// Método para obtener datos de la solicitud
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_ObtenerDatosSolicitud(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "sNumeroSolicitud", "sRefAdministrativa", "sRefOperativa", "iIdAduana", "sGuiaMaster", "sGuiaHouse", "iIdClientePrimario", "sRFCClientePrimario", "iIdClienteSecundario", "sRFCClienteSecundario", "iIdProveedor", "sRFCProveedor", "iIdTipoMoneda", "fComision", "iIdTipoCambio", "fMontoTotal", "iIdBanco", "iIdCuentaBancaria", "sNombreSolicitante", "sEncargadoTesoreria", "sObservaciones", "sCargoA", "sFechaAlta", "sHoraAlta", "sFirmaOperaciones","iIdFirmaOperaciones", "iIdTipoSolicitud", "sEstatus", "sAduana", "sClientePrimario", "sClienteSecundario","sTipoCarga","iIdTipoReferencia","sRutaPDF" ,"fTipoCambio","iComisionista","sProveedor","iIdSubReferencia", "sPedimento", "sInstancia","sCuentaBancaria","sNomEstatus"
        ,"iAplicaCargo","sNomAutoriza","sAdjudicable","sCodEmpleado","iRutaS3"};
        //Se crea la consulta
        string sQuery = "SELECT noSolicitudTransferencia AS sNumeroSolicitud, (SELECT tsubr.refAdministrativa FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia=tst.idSubReferencia) AS sRefAdministrativa, " +
                        " (SELECT tsubr.refOperativa FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia=tst.idSubReferencia) AS sRefOperativa, " +
                        "  idAduana AS iIdAduana, noGuiaMaster AS sGuiaMaster, " +
                        " noGuiaHouse AS sGuiaHouse, idClientePrimario AS iIdClientePrimario, " +
                        " (SELECT tc.rfc FROM tCliente tc WHERE tc.idCliente=tst.idClientePrimario) AS sRFCClientePrimario, " +
                        " idClienteSecundario AS iIdClienteSecundario, (SELECT tc.rfc FROM tCliente tc WHERE tc.idCliente=tst.idClienteSecundario) AS sRFCClienteSecundario, " +
                        " idProveedor AS iIdProveedor, (SELECT tp.rfc FROM tProveedor tp WHERE tp.idProveedor=tst.idProveedor) AS sRFCProveedor," +
                        " idTipoMoneda AS iIdTipoMoneda, ISNULL(comision,0) AS fComision, ISNULL(idTipoCambio,0) AS iIdTipoCambio, montoTotal AS fMontoTotal," +
                        " idBanco AS iIdBanco, (SELECT top 1 tpcb.idProveedorCuentasBancarias FROM tProveedorCuentasBancarias tpcb WHERE tpcb.numCuenta=tst.noCuentaBancaria AND tpcb.idProveedor = tst.idProveedor ) iIdCuentaBancaria," +
                        " nombreSolicitante AS sNombreSolicitante, encargadoTesoreria AS sEncargadoTesoreria, observaciones AS sObservaciones, cargoA AS sCargoA, " +
                        " CONVERT(VARCHAR(10),fechaAlta,103) AS sFechaAlta, (SUBSTRING(CONVERT(VARCHAR(30),fechaAlta,100),14,12)) AS sHoraAlta, " +
                        " firmaOperaciones AS sFirmaOperaciones,(select top 1 idFirmaOperacion from cFirmaOperacion where nombreGerente like '%'+tst.firmaOperaciones+'%') iIdFirmaOperaciones, idTipoSolicitudTrans AS iIdTipoSolicitud, idEstatusSolicitudTrans as sEstatus, " +
                        " (SELECT ca.aduana+'-'+ca.denominacion FROM cAduana ca WHERE ca.idAduana= tst.idAduana) AS sAduana, " +
                         "(SELECT tcp.nomCliente FROM tCliente tcp WHERE tcp.idCliente = tst.idClientePrimario) AS sClientePrimario, " +
                         " (SELECT tcc.nomCliente FROM tCliente tcc WHERE tcc.idCliente = tst.idClienteSecundario) AS sClienteSecundario, " +
                         "  (select isnull((select TOP 1 idLogSolTransferencia_WS from tLogSolTransferencia_WS ws where ws.noSolicitudTransferencia = tst.noSolicitudTransferencia ORDER BY fechaRecepcion desc),0)) AS sTipoCarga, " +
                         "  (select tsubr.idTipoReferencia FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia=tst.idSubReferencia ) AS iIdTipoReferencia, " +
                           "isnull(rutaSolicitudPDF, '') AS sRutaPDF, " +
                         " montoTipoCambio AS fTipoCambio, isnull(comisionista,'') as iComisionista, " +
                         " (SELECT tp.nomProveedor FROM tProveedor tp WHERE tp.idProveedor = tst.idProveedor) AS sProveedor, " +
                         " tst.idSubReferencia AS iIdSubReferencia," +
                         " (select pedimento  from tSubReferencia where idSubReferencia =  tst.idSubReferencia ) as sPedimento, " +
                         "CASE WHEN ((select COUNT(*) from tLogSolTransferencia_WS tlogw where tlogw.noSolicitudTransferencia  = tst.noSolicitudTransferencia)=0) " +
                        "THEN CASE WHEN(SELECT nomInstancia FROM cInstancia ci WHERE ci.idInstancia = (select top 1 idInstancia from tLogSolTransferencia where idSolicitudTransferencia = tst.idSolicitudTransferencia))is null " +
                        "THEN 'NADSI'  ELSE (SELECT nomInstancia FROM cInstancia ci WHERE ci.idInstancia = (select top 1 idInstancia from tLogSolTransferencia where idSolicitudTransferencia = tst.idSolicitudTransferencia )) " +
                        "END ELSE (select top 1  instancia from tLogSolTransferencia_WS tlogw where tlogw.noSolicitudTransferencia = tst.noSolicitudTransferencia order by idLogSolTransferencia_WS desc) END AS sInstancia, " +
                        "tst.noCuentaBancaria as sCuentaBancaria, " +
                     " (select ce.nomEstatusSolTransferencia from cEstatusSolicitudTrans ce where ce.idEstatusSolicitudTrans = tst.idEstatusSolicitudTrans) AS sNomEstatus, CASE WHEN tst.iCargo=1 THEN 1 ELSE 0 END as iAplicaCargo,isnull(nomAutoriza,'') as sNomAutoriza, isnull(adjudicable,'') as sAdjudicable," +
                     " (select isnull(STRING_AGG(tdst.codProveedor+'|'+convert(varchar(10),tdst.porcentaje),','),'') from tDesgloseSolicitudTransferencia tdst where tdst.idSolicitudTransferencia = tst.idSolicitudTransferencia) AS sCodEmpleado, case when ruta_S3 is null then 0 else 1 end AS iRutaS3" +
                     " FROM tSolicitudTransferencia tst WHERE tst.idSolicitudTransferencia=" + objSolicitudTransferencia.iIdSolicitudTransferencia;
        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<SolicitudTransferencia>(sQuery, arrAtributos, objSolicitudTransferencia);
        //Se asigna el resultado
        objSolicitudTransferencia.iResultado = 1;
    }

    /// <summary>
    /// Método para verificar la solicitud de la transferencia
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_VerificarSolicitudPDF(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT COUNT(*) FROM tSolicitudTransferencia tst WHERE tst.idSolicitudTransferencia=" + objSolicitudTransferencia.iIdSolicitudTransferencia + " and (tst.nomSolicitudPDF is not null and tst.rutaSolicitudPDF is not null)";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objSolicitudTransferencia.iResultado = int.Parse(sRes[1]);
    }

    /// <summary>
    /// Método para validar que la servicio solicitud no exista
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_ValidarServicioSolicitudExiste(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT COUNT(*) FROM tServicioSolicitudTransferencia tsst WHERE tsst.idSolicitudTransferencia=" + objSolicitudTransferencia.iIdSolicitudTransferencia + " and tsst.idServicio=" + objSolicitudTransferencia.iIdServicio;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objSolicitudTransferencia.iResultado = int.Parse(sRes[1]);
        //Se retorna mensaje en caso de que el ciente ya este asignado
        objSolicitudTransferencia.sMensaje = "El servicio ya está asignado a la solicitud.";
    }

    /// <summary>
    /// Método para guardar el servicio de la solicitud
    /// </summary>
    /// <param name="objSolicitudTrasferencia"></param>
    public void fn_GuardarServicioSolicitud(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        //Se crea arreglo con atributos
        string[] arrAtributos = { "fMontoTotal", "fMontoSolicitud" };
        //Se crea la consulta
        string sQuery = "SELECT (SELECT SUM(tsst.total)+" + objSolicitudTransferencia.fMontoServicio + " FROM tServicioSolicitudTransferencia tsst WHERE tsst.idSolicitudTransferencia=tst.idSolicitudTransferencia) AS fMontoTotal, montoTotal AS fMontoSolicitud FROM tSolicitudTransferencia tst WHERE tst.idSolicitudTransferencia=" + objSolicitudTransferencia.iIdSolicitudTransferencia;
        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<SolicitudTransferencia>(sQuery, arrAtributos, objSolicitudTransferencia);
        // objSolicitudTransferencia.fMontoTotal = objSolicitudTransferencia.fMontoServicio + objSolicitudTransferencia.fMontoTotal;
        //Se verifican totales
        if (objSolicitudTransferencia.fMontoTotal > objSolicitudTransferencia.fMontoSolicitud)
        {
            //Se retorna estado
            objSolicitudTransferencia.iResultado = 2;
            objSolicitudTransferencia.sMensaje = "La suma de los montos de servicios es superior al monto total de la solicitud de transferencia";
        }
        else
        {

            //Se verifica existencia del SP
            string sRes1 = objConexion.generarSP("pa_GuardarServicioSolicitudTransferencia", 0);
            if (sRes1 == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@iIdSolicitudTransferencia", SqlDbType.Int, objSolicitudTransferencia.iIdSolicitudTransferencia.ToString());
                    objConexion.agregarParametroSP("@iIdServicio", SqlDbType.Int, objSolicitudTransferencia.iIdServicio.ToString());
                    objConexion.agregarParametroSP("@fMontoServicio", SqlDbType.Float, objSolicitudTransferencia.fMontoServicio.ToString());
                    //Se ejecuta el SP
                    sRes1 = objConexion.ejecutarProc();
                    if (sRes1 == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objSolicitudTransferencia.iResultado = 1;
                        objSolicitudTransferencia.sMensaje = "Servicio guardado con éxito";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objSolicitudTransferencia.iResultado = 0;
                        objSolicitudTransferencia.sMensaje = sRes1;
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objSolicitudTransferencia.iResultado = 0;
                    objSolicitudTransferencia.sMensaje = ex.Message;
                }
            }
        }


    }

    /// <summary>
    /// Método para eliminar el servicio de la solicitud
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_EliminarServicioSolicitudTransferencia(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "DELETE FROM tServicioSolicitudTransferencia WHERE idServicioSolTransferencia=" + objSolicitudTransferencia.iIdServicioSolicitudTransferencia;
        string sRes = objConexion.ejecutarComando(sQuery);
        //Se verifica el resultado
        if (sRes == "1")
        {
            //Se retorna el sResultado 
            objSolicitudTransferencia.iResultado = 1;
            //Se retorna mensaje de éxito
            objSolicitudTransferencia.sMensaje = "Servicio eliminado con éxito.";
        }
        else
        {
            //Se retorna el sResultado 
            objSolicitudTransferencia.iResultado = 0;
            //Se retorna mensaje de error
            objSolicitudTransferencia.sMensaje = sRes;
        }
    }

    public void fn_actualizarRef(SolicitudTransferencia objSolicitudTransferencia)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Query
            string sQuery = "update tSolicitudTransferencia set idsubreferencia='" + objSolicitudTransferencia.iIdSubReferencia + "' where idSolicitudTransferencia=" + objSolicitudTransferencia.iIdSolicitudTransferencia;
            sQuery += "\nUPDATE tFactura SET idSubReferencia = " + objSolicitudTransferencia.iIdSubReferencia + @", idEstatusFactura = case when  idEstatusFactura = 6 and idFormaPago = 2 then 18 else idEstatusFactura end WHERE idFactura IN (
	                        SELECT idFactura FROM tSolicitudTransferenciaFactura
	                        WHERE idSolicitudTransferencia=" + objSolicitudTransferencia.iIdSolicitudTransferencia + @"
                        )";
            sQuery += "\ninsert into tLogSolTransferencia (idSolicitudTransferencia,idInstancia,observacion,fecha,estatus,idUsuario) " +
                    "select tst.idSolicitudTransferencia,(select idInstancia from cInstancia ci where ci.nomInstancia = 'NADSI'),'SE REALIZÓ CAMBIO MANUAL EN LA SUBREFERENCIA', GETDATE(), ce.nomEstatusSolTransferencia,'" + objSolicitudTransferencia.iIdUsuario + "' " +
                    "FROM tSolicitudTransferencia tst inner join cEstatusSolicitudTrans ce on ce.idEstatusSolicitudTrans = tst.idEstatusSolicitudTrans  WHERE tst.idSolicitudTransferencia = '" + objSolicitudTransferencia.iIdSolicitudTransferencia + "'";
            //Se ejecuta el SP
            string sRes = objConexion.ejecutarComando(sQuery);
            if (sRes == "1")
            {
                //Se retorna el mensaje de éxito
                objSolicitudTransferencia.iResultado = 1;
                objSolicitudTransferencia.sMensaje = "Solicitud actualizada correctamente";
            }
            else
            {
                //Se retorna el mensaje de error
                objSolicitudTransferencia.iResultado = 0;
                objSolicitudTransferencia.sMensaje = sRes;
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objSolicitudTransferencia.iResultado = 0;
            objSolicitudTransferencia.sMensaje = "Excepción no controlada: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para guardar monto
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_GuardarMontoServicio(SolicitudTransferencia objSolicitudTransferencia)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_GuardarMontoServicioSolicitudTransferencia", 0);
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@iIdServicioSolicitudTransferencia", SqlDbType.Int, objSolicitudTransferencia.iIdServicioSolicitudTransferencia.ToString());
                    objConexion.agregarParametroSP("@fMonto", SqlDbType.Float, objSolicitudTransferencia.fMontoServicio.ToString());
                    //Se ejecuta el SP
                    sRes = objConexion.ejecutarProc();
                    if (sRes == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objSolicitudTransferencia.iResultado = 1;
                        objSolicitudTransferencia.sMensaje = "Monto actualizado con éxito.";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objSolicitudTransferencia.iResultado = 2;
                        objSolicitudTransferencia.sMensaje = sRes;
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objSolicitudTransferencia.iResultado = 2;
                    objSolicitudTransferencia.sMensaje = "Error al guardar el monto del servicio:" + ex.Message.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objSolicitudTransferencia.iResultado = 0;
            objSolicitudTransferencia.sMensaje = "Excepción no controlada: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para validar generar solicitud PDF
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_ValidarGenerarSolicitudPDF(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT COUNT(*) FROM tServicioSolicitudTransferencia tsst WHERE tsst.idSolicitudTransferencia=" + objSolicitudTransferencia.iIdSolicitudTransferencia;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        if (int.Parse(sRes[1]) == 0)
        {
            //Se retorna estado
            objSolicitudTransferencia.iResultado = 2;
        }
        else
        {
            //Se crea arreglo con atributos
            string[] arrAtributos = { "fMontoServicio", "fMontoTotal" };
            //Se crea la consulta
            sQuery = "SELECT (SELECT SUM(tsst.subtotal) FROM tServicioSolicitudTransferencia tsst WHERE tsst.idSolicitudTransferencia=tst.idSolicitudTransferencia) AS fMontoServicio, montoTotal AS fMontoTotal FROM tSolicitudTransferencia tst WHERE tst.idSolicitudTransferencia=" + objSolicitudTransferencia.iIdSolicitudTransferencia;
            //Se ejecuta el método para obtener datos
            objConexion.ejecutaRecuperaObjeto<SolicitudTransferencia>(sQuery, arrAtributos, objSolicitudTransferencia);
            //Se verifican totales
            if (objSolicitudTransferencia.fMontoServicio - objSolicitudTransferencia.fMontoTotal > 1)
            {
                //Se retorna estado
                objSolicitudTransferencia.iResultado = 3;
            }
            else
            {
                //Se retorna estado
                objSolicitudTransferencia.iResultado = 1;
            }
        }
    }

    /// <summary>
    /// Método para guardar archivo solicitud transferencia PDF
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_GuardarArchivoSolicitudTransferenciaPDF(SolicitudTransferencia objSolicitudTransferencia)
    {

        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_GuardarPDFSolicitudTransferencia", 0);
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@iIdSolicitud", SqlDbType.Int, objSolicitudTransferencia.iIdSolicitudTransferencia.ToString());
                    objConexion.agregarParametroSP("@sRutaPDF", SqlDbType.VarChar, objSolicitudTransferencia.sRutaPDF.ToString());
                    objConexion.agregarParametroSP("@sNombreArchivo", SqlDbType.VarChar, objSolicitudTransferencia.sNombreArchivo.ToString());
                    //Se ejecuta el SP
                    sRes = objConexion.ejecutarProc();
                    if (sRes == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objSolicitudTransferencia.iResultado = 1;
                        objSolicitudTransferencia.sMensaje = "Pdf registrado éxito.";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objSolicitudTransferencia.iResultado = 2;
                        objSolicitudTransferencia.sMensaje = sRes;
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objSolicitudTransferencia.iResultado = 2;
                    objSolicitudTransferencia.sMensaje = "Error al guardar el Pdf:" + ex.Message.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objSolicitudTransferencia.iResultado = 0;
            objSolicitudTransferencia.sMensaje = "Excepción no controlada: " + ex.Message.ToString();
        }
    }

    public void fn_ObtenerIdTipoSolicitudGP(SolicitudTransferencia objSolicitud)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT idTipoSolicitudT from tSolTransferenciaGP WHERE idSolTransferenciaGP =" + objSolicitud.iIdSolicitudTransferencia;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        objSolicitud.iIdTipoSolicitud = int.Parse(sRes[1]);
        //Se retorna el sResultado 
        objSolicitud.iResultado = int.Parse(sRes[1]);
    }

    public void fn_ConsultaComprobacionSolicitudGP(SolicitudTransferencia objSolicitud, Factura objFactura)
    {
        //inicia lista
        List<SolicitudTransferencia> lSolicitud = new List<SolicitudTransferencia>();
        // se declaran variables
        string sTabla = "";
        int aparicion = -1;
        //agrega un objeto null en la primer posición 
        // lSolicitud.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //arreglo de columnas a consultar
            string[] aColumnas = new string[] { "iIdFactura", "iIdServicio", "sServicio", "sNoFactura", "fMontoSolicitud", "fMontoFactura", "fRestante", "fFaltante" };
            //variable squery
            string sQuery = "SELECT tf.idFactura as iIdFactura,  " +
                            "idServicio as iIdServicio, " +
                            "(SELECT CASE WHEN cs.cveSunServicio is null or cs.cveSunServicio = '' THEN cs.descripcion ELSE   cs.cveSunServicio + ' - ' + cs.descripcion END FROM cServicio cs WHERE cs.idServicio=tpsc.idServicio) AS sServicio,  " +
                            "tf.noFactura  as sNoFactura,  " +
                            "(SELECT tsst.total FROM tServicioSolicitudTransferenciaGP tsst WHERE  tsst.idServicio = tpsc.idServicio  and  tsst.idSolicitudTransferencia= " + objSolicitud.iIdSolicitudTransferencia + " ) 	AS fMontoSolicitud,  " +
                            "(select  tsf.total - (SELECT IsNull( SUM(tsst.total), 0) FROM tServicioSolicitudTransferencia tsst WHERE  tsst.idServicio = tpsc.idServicio  and  tsst.idSolicitudTransferencia in " +
                            "(select idSolicitudTransferencia from tSolicitudTransferenciaFactura tstf where tstf.idFactura= tf.idFactura and tstf.idSolicitudTransferencia<> " + objSolicitud.iIdSolicitudTransferencia + ")))    AS fMontoFactura,  " +
                            "case when  ((SELECT tsst.total FROM tServicioSolicitudTransferenciaGP tsst WHERE  tsst.idServicio = tpsc.idServicio  and  tsst.idSolicitudTransferencia= " + objSolicitud.iIdSolicitudTransferencia + " ) < " +
                            "(select  tsf.total - (SELECT IsNull( SUM(tsst.total), 0) FROM tServicioSolicitudTransferenciaGP tsst WHERE  tsst.idServicio = tpsc.idServicio  and  tsst.idSolicitudTransferencia in (select idSolicitudTransferencia from tSolicitudTransferenciaFacturaGP  tstf where tstf.idFactura= tf.idFactura and tstf.idSolicitudTransferencia<> " + objSolicitud.iIdSolicitudTransferencia + ")))) " +
                            "then 0 " +
                            "else " +
                            "round((select  (SELECT tsst.total FROM tServicioSolicitudTransferenciaGP tsst WHERE  tsst.idServicio = tpsc.idServicio  and  tsst.idSolicitudTransferencia= " + objSolicitud.iIdSolicitudTransferencia + " ) - " +
                            "(select  tsf.total - (SELECT IsNull( SUM(tsst.total), 0) FROM tServicioSolicitudTransferenciaGP tsst WHERE  tsst.idServicio = tpsc.idServicio  and  tsst.idSolicitudTransferencia in (select idSolicitudTransferencia from tSolicitudTransferenciaFacturaGP tstf where tstf.idFactura= tf.idFactura and tstf.idSolicitudTransferencia<> " + objSolicitud.iIdSolicitudTransferencia + "))) ),2,0) end as fRestante, " +
                            "case when  ( (SELECT tsst.total FROM tServicioSolicitudTransferenciaGP tsst WHERE  tsst.idServicio = tpsc.idServicio  and  tsst.idSolicitudTransferencia= " + objSolicitud.iIdSolicitudTransferencia + ") > " +
                            "(select  tsf.total - (SELECT IsNull( SUM(tsst.total), 0) FROM tServicioSolicitudTransferenciaGP tsst WHERE  tsst.idServicio = tpsc.idServicio  and  tsst.idSolicitudTransferencia in (select idSolicitudTransferencia from tSolicitudTransferenciaFacturaGP tstf where tstf.idFactura= tf.idFactura and tstf.idSolicitudTransferencia<> " + objSolicitud.iIdSolicitudTransferencia + ")))  ) " +
                            "then 0 " +
                            "else " +
                            "round((select  tsf.total - (SELECT IsNull( SUM(tsst.total), 0) FROM tServicioSolicitudTransferenciaGP tsst WHERE  tsst.idServicio = tpsc.idServicio  and  tsst.idSolicitudTransferencia in (select idSolicitudTransferencia from tSolicitudTransferenciaFacturaGP tstf where tstf.idFactura= tf.idFactura and tstf.idSolicitudTransferencia<> " + objSolicitud.iIdSolicitudTransferencia + "))  - " +
                            "(select  (SELECT tsst.total FROM tServicioSolicitudTransferenciaGP tsst WHERE  tsst.idServicio = tpsc.idServicio  and  tsst.idSolicitudTransferencia=" + objSolicitud.iIdSolicitudTransferencia + " )   ) ),2,0)   end as   fFaltante  " +
                            "from tProvServicioConcepto tpsc join tServicioFactura tsf on tpsc.idProvServicioConcepto = tsf.idProvServicioConcepto join tfactura tf on tf.idFactura= tsf.idFactura  where tsf.idFactura in " +
                            "(select idFactura from tSolicitudTransferenciaFacturaGP where idSolicitudTransferencia=" + objSolicitud.iIdSolicitudTransferencia + " ) and idServicio in (select idServicio from tServicioSolicitudTransferenciaGP where idSolicitudTransferencia= " + objSolicitud.iIdSolicitudTransferencia + " ) order by idServicio asc";
            //llena lista
            string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<SolicitudTransferencia>(sQuery, aColumnas, lSolicitud);

            //inicia tabla 
            sTabla += "<table cellpadding='5' cellspacing='0' border='0' style='padding-left:0px;width: 100%;' id='htblComprobarFactura'>";

            sTabla += "<thead style='display:table-row-group;'>";
            sTabla += "<tr>";
            sTabla += "<th><center><b>Servicio</b></center></th>";
            sTabla += "<th><center><b>No factura</b></center></th>";
            sTabla += "<th><center><b>Monto solicitud transferencia disponible</b></center></th>";
            sTabla += "<th><center><b>Monto servicio factura</b></center></th>";
            sTabla += "<th><center><b>Faltante</b></center></th>";
            sTabla += "<th><center><b>Restante</b></center></th>";
            sTabla += "<th><center><b>Indicador</b></center></th>";
            //sTabla += "<th><center><b>Resolver</b></center></th>";


            sTabla += "</tr>";
            sTabla += "</thead>";
            sTabla += "<tbody>";

            int numeroElementos = lSolicitud.Count();
            int empezar;
            //recorre cada objeto de la respuesta
            foreach (SolicitudTransferencia eleSolicitud in lSolicitud)
            {
                empezar = lSolicitud.IndexOf(eleSolicitud);
                //deja todos con errores
                eleSolicitud.bIndicador = false;
                // if (sValalor.iVencido != '1') {
                //   if (iIndex > 0) {
                sTabla += "<tr>";
                sTabla += "<td style='width: 21.3%;'>" + eleSolicitud.sServicio + "</td>";
                sTabla += "<td style='width: 21.3%;'>" + eleSolicitud.sNoFactura + "</td>";
                for (int i = empezar; i < numeroElementos; i++)
                {
                    if ((empezar + 1) < numeroElementos)
                    {
                        if (eleSolicitud.iIdServicio == lSolicitud[empezar + 1].iIdServicio)
                        {
                            aparicion = empezar + 1;
                            break;
                        }
                    }
                }

                if (aparicion != -1)
                {
                    lSolicitud[aparicion].fMontoSolicitud = eleSolicitud.fRestante;
                    if (lSolicitud[aparicion].fMontoSolicitud >= 0 && eleSolicitud.fRestante >= 0 && eleSolicitud.fFaltante <= 0)
                    {
                        eleSolicitud.bIndicador = true;
                    }
                    // lSolicitud.RemoveAt(aparicion);
                    if (lSolicitud[aparicion].fMontoSolicitud > lSolicitud[aparicion].fMontoFactura)
                    {
                        lSolicitud[aparicion].fRestante = lSolicitud[aparicion].fMontoSolicitud - lSolicitud[aparicion].fMontoFactura;
                        lSolicitud[aparicion].fFaltante = 0;

                    }
                    else
                    {
                        lSolicitud[aparicion].fFaltante = lSolicitud[aparicion].fMontoFactura - lSolicitud[aparicion].fMontoSolicitud;
                        lSolicitud[aparicion].fRestante = 0;
                    }
                }

                if (eleSolicitud.fFaltante == 0 && eleSolicitud.fRestante == 0)
                {
                    eleSolicitud.bIndicador = true;
                }

                sTabla += "<td style='width: 21.3%;'>" + eleSolicitud.fMontoSolicitud + "</td>";

                sTabla += "<td style='width: 21.3%;'>" + eleSolicitud.fMontoFactura + "</td>";
                sTabla += "<td style='width: 21.3%;'>" + eleSolicitud.fFaltante + "</td>";
                sTabla += "<td style='width: 21.3%;'>" + eleSolicitud.fRestante + "</td>";

                if (eleSolicitud.bIndicador)
                {
                    sTabla += "<td style='width: 21.3%;'><div class='text-center servicios-correctos'><span class='fa fa-check fa-green-sm'></span></div></td>";

                }
                else
                {
                    sTabla += "<td style='width: 21.3%;'><div class='text-center'><span class='fa fa-close fa-red-sm'></span></div></td>";
                }
                //if (!eleSolicitud.bIndicador)
                //{
                //    if (eleSolicitud.fFaltante > eleSolicitud.fRestante)
                //    {
                //        // opciones para el radio button cuando falta dinero
                //      //  sTabla += "<td style='width: 30.3%;'><div class='text-center'><div class='checkboxAzul contenedorAzul'><input type='radio' class='estiloRadioAnimadoAzul hrbnFaltaNotificar'  id='hrbnFaltaNotificar-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "' name= 'hrbnFactura-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'   value='" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'  />  <label for='hrbnFaltaNotificar-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "' onclick=''>Notificar SUN falta dinero</label></div></div>" +
                //       //             "<div class='text-center'><div class='checkboxAzul contenedorAzul'><input type='radio' class='estiloRadioAnimadoAzul hrbnCrear'  id='hrbnFaltaCrear-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "' name= 'hrbnFactura-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'   value='" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'  />  <label for='hrbnFaltaCrear-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "' onclick=''>Crear Nueva Solicitud</label></div></div>" +
                //        //    "</td>";
                //        sTabla += "<td style='width: 30.3%;'><div class='text-center form-group'><select id='hslcFactura-" + eleSolicitud.iIdFactura + "' name='hslcFactura-" + eleSolicitud.iIdFactura + "' data-width='100%' data-live-search='true' title='' class='select-comprobar' data-bv-excluded='false' data-bv-notempty data-bv-notempty-message='El campo  no debe estar vacío.'>" +
                //                    "<option value='' aria-selected='false'></option>"+
                //                    "<option value='" + eleSolicitud.iIdFactura + "/" + eleSolicitud.sNoFactura + "%" + eleSolicitud.iIdServicio + "&" + eleSolicitud.sServicio + "!" + eleSolicitud.fFaltante + "' class='optFaltaNotificar'  id='optNotificar-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'>Notificar SUN System</option>" +
                //                    "<option value='" + eleSolicitud.iIdFactura + "/"+eleSolicitud.sNoFactura +"%" + eleSolicitud.iIdServicio+"&"+eleSolicitud.sServicio+"!"+eleSolicitud.fFaltante + "' class='optFaltaCrear'  id='optFaltaCrear-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'>Crear Nueva Solicitud</option>" +
                //                     "<option value='" + eleSolicitud.iIdFactura + "/" + eleSolicitud.sNoFactura + "%" + eleSolicitud.iIdServicio + "&" + eleSolicitud.sServicio + "!" + eleSolicitud.fFaltante + "' class='optFaltaAsociarSolicitud'  id='optFaltaAsociarSolicitud-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'>Asociar a otra Solicitud</option>" +

                //                    "</select></div></td>";
                //    }
                //    else
                //    {
                //        // opciones para el radio button cuando sobra dinero
                //       // sTabla += "<td style='width: 30.3%;'><div class='text-center'><div class='checkboxAzul contenedorAzul'><input type='radio' class='estiloRadioAnimadoAzul hrbnSobraNotificar'  id='hrbnSobraNotificar-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "' name= 'hrbnFactura-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'   value='" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'  />  <label for='hrbnSobraNotificar-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "' onclick=''>Notificar SUN sobra dinero</label></div></div>" +
                //        //            "<div class='text-center'><div class='checkboxAzul contenedorAzul'><input type='radio' class='estiloRadioAnimadoAzul hrbnSobraEsperar'  id='hrbnSobraEsperar-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "' name= 'hrbnFactura-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'   value='" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'  />  <label for='hrbnSobraEsperar-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "' onclick=''>Esperar otra Factura</label></div></div>" +
                //        //            "</td>";
                //        sTabla += "<td style='width: 30.3%;'><div class='text-center form-group'><select id='hslcFactura-" + eleSolicitud.iIdFactura + "' name='hslcFactura-" + eleSolicitud.iIdFactura + "' data-width='100%' data-live-search='true' title='' class='select-comprobar' data-bv-excluded='false' data-bv-notempty data-bv-notempty-message='El campo  no debe estar vacío.'>" +
                //                   "<option value='' aria-selected='false'></option>" +
                //                   "<option value='" + eleSolicitud.iIdFactura + "/" + eleSolicitud.sNoFactura + "%" + eleSolicitud.iIdServicio + "&" + eleSolicitud.sServicio + "!" + eleSolicitud.fRestante + "' class='optSobraNotificar'  id='optNotificar-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'>Notificar SUN System</option>" +
                //                   "<option value='" + eleSolicitud.iIdFactura + "/" + eleSolicitud.sNoFactura + "%" + eleSolicitud.iIdServicio + "&" + eleSolicitud.sServicio + "!" + eleSolicitud.fRestante + "' class='optSobraAsociarFactura'  id='optSobraAsociarFactura-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'>Asociar otra factura</option>" +

                //                   "</select></div></td>";
                //    }
                //}
                //else {
                //    sTabla += "<td style='width: 30.3%;'><div class='text-center form-group'><select id='hslcFactura-" + eleSolicitud.iIdFactura + "' name='hslcFactura-" + eleSolicitud.iIdFactura + "' data-width='100%' data-live-search='true' title='' class='select-comprobar' data-bv-excluded='false' data-bv-notempty data-bv-notempty-message='El campo  no debe estar vacío.'>" +
                //                   "<option  value='" + eleSolicitud.iIdFactura + "/" + eleSolicitud.sNoFactura + "/" + eleSolicitud.sServicio + "' class='optCorrecto'  id='optCorrecto-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "' aria-selected='true'>Servicio correcto</option>" +
                //                  "</select></div></td>";
                //}

                sTabla += "</tr>";

            }
            sTabla += "</tbody>";
            sTabla += "<tfoot style='display:table-header-group;'>";
            sTabla += "<tr>";
            sTabla += "<td><input type='text' style='width: 100%;' class='form-control input-sm'></td>";
            sTabla += "<td><input type='text' style='width: 100%;' class='form-control input-sm'></td>";
            sTabla += "<td></td>";
            sTabla += "<td></td>";
            sTabla += "<td></td>";
            sTabla += "<td></td>";
            sTabla += "<td></td>";
            //sTabla += "<td></td>";
            sTabla += "</tr>";
            sTabla += "</tfoot>";
            sTabla += "</table>";
            //valida si la consulta se realiza correctamente
            if (sRespuesta == "1")
            {
                //asigna respuesta
                objSolicitud.iResultado = 1;
                objSolicitud.sMensaje = "Datos consultados correctamente";
                objSolicitud.sContenido = sTabla;
                //agrega objeto a la lista 
                // lOrdenPagoCompra[0] = objOrdenPagoCompra;
            }
            else
            {
                //asigna respuesta
                objSolicitud.iResultado = 0;
                objSolicitud.sMensaje = sRespuesta;
                objSolicitud.sContenido = sTabla;

            }
            // EMPIEZA PROCESO PARA OBTENER DATOS FINALES DE LAS FACTURAS
            //Se crea arreglo con atributos
            string[] arrAtributos = { "sSubtotalXML", "sIVAXML", "sRetencionXML", "sDescuentoXML", "sTotalXML", "sTotal" };
            //Se crea la consulta para la factura
            sQuery = " select   CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(tf.subtotal),0)), 1)  AS sSubtotalXML," +
                             "CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(tf.iva),0)), 1) AS sIVAXML," +
                             "  CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(tf.retencion),0)), 1)  AS sRetencionXML," +
                              " CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(tf.descuento),0)), 1)  AS sDescuentoXML," +
                              " CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(tf.monto),0)), 1) AS sTotalXML," +
                               " ISNULL(SUM(tf.monto),0) AS sTotal " +
                               "from tFactura tf inner join  tSolicitudTransferenciaFacturaGP tstf on " +
                               "tstf.idFactura= tf.idFactura where tstf.idSolicitudTransferencia= " + objSolicitud.iIdSolicitudTransferencia;
            //Se ejecuta el método para obtener datos
            objConexion.ejecutaRecuperaObjeto<Factura>(sQuery, arrAtributos, objFactura);

            //se trae el total de las demas solicitudes de transferencia
            sQuery = "SELECT IsNull( SUM(tst.montoTotal), 0 ) FROM tSolTransferenciaGP tst inner join  " +
                     "(SELECT DISTINCT (idSolicitudTransferencia) as idSolicitud FROM tSolicitudTransferenciaFacturaGP tstf " +
                     "where tstf.idFactura in (select tstf2.idFactura from tSolicitudTransferenciaFacturaGP tstf2 where tstf2.idSolicitudTransferencia=" + objSolicitud.iIdSolicitudTransferencia +
                     ") ) FAV ON tst.idSolTransferenciaGP = FAV.idSolicitud " +
                        " WHERE tst.idSolTransferenciaGP <> " + objSolicitud.iIdSolicitudTransferencia;
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            //Se asigna el monto de todas las solicitudes
            objSolicitud.fMontoSolicitud = float.Parse(sRes[1]);
            // se realiza operacion de monto sobrante de la factura
            objSolicitud.fMontoFactura = float.Parse(objFactura.sTotal) - objSolicitud.fMontoSolicitud;
            // se asigna el monto de las facturas
            objFactura.sMonto = String.Format(new CultureInfo("en-US"), "{0:C}", objSolicitud.fMontoFactura);
            // se asigna la suma de las otras solicitudes
            objSolicitud.sMontoOtrasSolicitud = String.Format(new CultureInfo("en-US"), "{0:C}", objSolicitud.fMontoSolicitud);
            // obtiene el total de la solicitud con descuento de deposito en garantia si es que aplica
            sQuery = "SELECT IsNull(tst.montoOriginal,0) " +
                       "FROM tSolTransferenciaGP tst WHERE tst.idSolTransferenciaGP =" + objSolicitud.iIdSolicitudTransferencia;
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // se asigna el monto total de la solicitud
            objSolicitud.fMontoTotal = float.Parse(sRes[1]);
            // se muestra el monto original de la solicitud
            objSolicitud.sMontoSolicitud = String.Format(new CultureInfo("en-US"), "{0:C}", objSolicitud.fMontoTotal);

            // se crea combo de soluciones

            if (Math.Round(objSolicitud.fMontoTotal - objSolicitud.fMontoFactura) < 0)
            {
                // se obtiene el saldo total de las operaciones
                objSolicitud.sMontoTotal = "-" + String.Format(new CultureInfo("en-US"), "{0:C}", ((objSolicitud.fMontoTotal - objSolicitud.fMontoFactura) * -1));
                objFactura.sContenido += "<form id='hfrmOpcionesComprobar' method='post' action=''><td style='width: 30.3%;'><div class='text-center form-group'><select id='hslcComprobacion' name='hslcComprobacion' data-width='100%' data-live-search='true' title='' class='select-comprobar' data-bv-excluded='false' data-bv-notempty='' data-bv-notempty-message='El campo  no debe estar vacío.' tabindex='-98' data-bv-field='hslcComprobacion'>" +
                           "<option value='' aria-selected='false'></option>" +
                            "<option value='1'>Notificar SUN System</option>" +
                            "<option value='2'>Crear Nueva Solicitud</option>" +
                             "<option value='3'>Asociar a otra Solicitud</option>" +
                            "</select></div></td></form>";
            }
            else if (Math.Round(objSolicitud.fMontoTotal - objSolicitud.fMontoFactura) > 0)
            {
                // se obtiene el saldo total de las operaciones
                objSolicitud.fDiferencia = objSolicitud.fMontoTotal - objSolicitud.fMontoFactura;
                objSolicitud.sMontoTotal = String.Format(new CultureInfo("en-US"), "{0:C}", (objSolicitud.fMontoTotal - objSolicitud.fMontoFactura));
                objFactura.sContenido += "<form id='hfrmOpcionesComprobar' method='post' action=''><td style='width: 30.3%;'><div class='text-center form-group'><select id='hslcComprobacion' name='hslcComprobacion' data-width='100%' data-live-search='true' title='' class='select-comprobar' data-bv-excluded='false' data-bv-notempty='' data-bv-notempty-message='El campo  no debe estar vacío.' tabindex='-98' data-bv-field='hslcComprobacion'>" +
                           "<option value='' aria-selected='false'></option>" +
                           "<option value='4'>Asociar otra factura</option>" +
                            "<option value='9'>Saldo a favor</option>" +
                           "</select></div></td></form>";
            }
            else
            {
                // se obtiene el saldo total de las operaciones
                objSolicitud.sMontoTotal = String.Format(new CultureInfo("en-US"), "{0:C}", (objSolicitud.fMontoTotal - objSolicitud.fMontoFactura));
                objFactura.sContenido += "<form id='hfrmOpcionesComprobar' method='post' action=''><td style='width: 30.3%;'><div class='text-center form-group'><select id='hslcComprobacion' name='hslcComprobacion' data-width='100%' data-live-search='true' title='' class='select-comprobar' data-bv-excluded='false' data-bv-notempty='' data-bv-notempty-message='El campo  no debe estar vacío.' tabindex='-98' data-bv-field='hslcComprobacion'>" +
                       "<option  value='5' aria-selected='true'>Saldo correcto</option>" +
                       "</select></div></td></form>";
            }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objSolicitud.iResultado = 0;
            objSolicitud.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lSolicitud[0] = objSolicitud;
        }
    }

    public void fn_ComprobarSolicitudGP(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Se instancia la clase conexión 
        //Conexion objConexion = new Conexion();
        ////Se verifica existencia del SP
        //string sRes = objConexion.generarSP("pa_ComprobarSolicitud", 0);
        //string[] sResOut = new string[2];
        //if (sRes == "1")
        //{
        //    try
        //    {
        //        //Se pasan los parametros del SP
        //        objConexion.agregarParametroSP("@iIdSolicitudTransferencia", SqlDbType.Int, objSolicitudTransferencia.iIdSolicitudTransferencia.ToString());
        //        objConexion.agregarParametroSP("@arrIdFactura", SqlDbType.VarChar, objSolicitudTransferencia.arrIdFactura + ",");
        //        objConexion.agregarParametroSP("@iTotal", SqlDbType.Int, objSolicitudTransferencia.iTotal.ToString());
        //        objConexion.agregarParametroSP("@iTotalCrearSolicitud", SqlDbType.Int, objSolicitudTransferencia.iTotalCrearSolicitud.ToString());
        //        objConexion.agregarParametroSP("@fTipoCambio", SqlDbType.Float, objSolicitudTransferencia.fTipoCambio.ToString());
        //        //Se ejecuta el SP
        //        sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
        //        if (sResOut[0] == "1")
        //        {
        //            //Se retorna el mensaje de éxito
        //            objSolicitudTransferencia.iResultado = 1;
        //            objSolicitudTransferencia.sMensaje = "Solicitud de transferencia comprobada con éxito.";
        //        }
        //        else
        //        {
        //            //Se retorna el mensaje de error
        //            objSolicitudTransferencia.iResultado = 0;
        //            objSolicitudTransferencia.sMensaje = sResOut[0];
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //Se guarda el mensaje de error
        //        objSolicitudTransferencia.iResultado = 0;
        //        objSolicitudTransferencia.sMensaje = ex.Message;
        //    }
        //}

        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_ComprobarSolicitudCompletaGP", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSolicitudTransferencia", SqlDbType.Int, objSolicitudTransferencia.iIdSolicitudTransferencia.ToString());
                objConexion.agregarParametroSP("@arrCadena", SqlDbType.VarChar, objSolicitudTransferencia.arrIdFactura + ",");
                objConexion.agregarParametroSP("@iTotal", SqlDbType.Int, objSolicitudTransferencia.iTotal.ToString());
                objConexion.agregarParametroSP("@iOpcionComprobacion", SqlDbType.Int, objSolicitudTransferencia.iOpcionComprobacion.ToString());
                objConexion.agregarParametroSP("@fTipoCambio", SqlDbType.Float, objSolicitudTransferencia.fTipoCambio.ToString());
                objConexion.agregarParametroSP("@sPeriodo", SqlDbType.VarChar, objSolicitudTransferencia.sPeriodo);
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objSolicitudTransferencia.iResultado = 1;
                    objSolicitudTransferencia.sMensaje = "Solicitud de transferencia comprobada con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objSolicitudTransferencia.iResultado = 0;
                    objSolicitudTransferencia.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objSolicitudTransferencia.iResultado = 0;
                objSolicitudTransferencia.sMensaje = ex.Message;
            }
        }
    }

    public void fn_ValidarFacturasGP(SolicitudTransferencia objSolicitud)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT Count(*) from tFactura tf inner join tSolicitudTransferenciaFacturaGP  tsf on tf.idFactura = tsf.idFactura where tf.idEstatusFactura <> 15 and tsf.idSolicitudTransferencia = " + objSolicitud.iIdSolicitudTransferencia;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        if (sRes[1] == "0")
        {
            objSolicitud.iResultado = 1;
            objSolicitud.sMensaje = "Facturas en estatus completa";
        }
        else
        {
            objSolicitud.iResultado = 2;
            objSolicitud.sMensaje = "No todas las facturas están en estatus completa ";
        }
    }

    public void fn_ObtenerTipoMonedaGP(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT ts.idMoneda FROM tSolTransferenciaGP ts WHERE ts.idSolTransferenciaGP = " + objSolicitudTransferencia.iIdSolicitudTransferencia;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objSolicitudTransferencia.iIdTipoMoneda = int.Parse(sRes[1]);
    }

    /// <summary>
    /// Método para guardar la direccion del archivo general de la solicitud
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_GuardarDreccionPdfSolicitud(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "UPDATE tSolicitudTransferencia SET nomSolicitudPDF='" + objSolicitudTransferencia.sNombreArchivo + "', rutaSolicitudPDF='" + objSolicitudTransferencia.sRutaPDF + "', ruta_S3='SolTransferencia' WHERE idSolicitudTransferencia=" + objSolicitudTransferencia.iIdSolicitudTransferencia;
        string sRes = objConexion.ejecutarComando(sQuery);
        //Se verifica el resultado
        if (sRes == "1")
        {
            //Se retorna el sResultado 
            objSolicitudTransferencia.iResultado = 1;
        }
        else
        {
            //Se retorna el sResultado 
            objSolicitudTransferencia.iResultado = 0;
            //Se retorna mensaje de error
            objSolicitudTransferencia.sMensaje = sRes;
        }
    }

    public void fn_ValidarMontoServicioGP(SolicitudTransferencia objSolicitud)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = " select case when (round(tst.montoOriginal,1,0) = round((select IsNull( SUM(tsst.total), 0) from tServicioSolicitudTransferenciaGP tsst where idSolicitudTransferencia=" + objSolicitud.iIdSolicitudTransferencia + "),1,0)) " +
                              "then 0 else  1 end from tSolTransferenciaGP tst where idSolTransferenciaGP= " + objSolicitud.iIdSolicitudTransferencia;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objSolicitud.iResultado = int.Parse(sRes[1]);
    }

    public void fn_validarServicioSolicitudP(SolicitudTransferencia objSolicitud)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "select COUNT(*) " +
                        "from tServicioSolicitudTransferenciaGP tsst where idSolicitudTransferencia= " + objSolicitud.iIdSolicitudTransferencia + " and idServicio not in ( select idServicio from " +
                      "tProvServicioConcepto tpsc join tServicioFactura tsf on tpsc.idProvServicioConcepto = tsf.idProvServicioConcepto join tfactura tf on tf.idFactura= tsf.idFactura " +
                       " where tsf.idFactura in (select idFactura from tSolicitudTransferenciaFacturaGP where idSolicitudTransferencia=" + objSolicitud.iIdSolicitudTransferencia + " ) and idServicio in (select idServicio from tServicioSolicitudTransferenciaGP where idSolicitudTransferencia= " + objSolicitud.iIdSolicitudTransferencia + ") ) ";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objSolicitud.iResultado = int.Parse(sRes[1]);
    }

    public void fn_ValidarExisteProvConceptoGP(SolicitudTransferencia objSolicitud)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "select COUNT(*) from tProvServicioConcepto where idServicio is null " +
                                    "and idProvServicioConcepto in (select idProvServicioConcepto from tServicioFactura " +
                                                                                "where idFactura in ( select idFactura from tSolicitudTransferenciaFacturaGP " +
                                                                                                                            "where idSolicitudTransferencia=" + objSolicitud.iIdSolicitudTransferencia + ") )";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objSolicitud.iResultado = int.Parse(sRes[1]);
    }

    /// <summary>
    /// Método para obtener datos de archivo descargar
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_ObtenerDatosDescargarSolicitudPDF(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "sRutaPDF", "sNombreArchivo" };
        //Se crea la consulta
        string sQuery = "SELECT rutaSolicitudPDF AS sRutaPDF, nomSolicitudPDF AS sNombreArchivo FROM tSolicitudTransferencia tst WHERE tst.idSolicitudTransferencia=" + objSolicitudTransferencia.iIdSolicitudTransferencia;
        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<SolicitudTransferencia>(sQuery, arrAtributos, objSolicitudTransferencia);
        //Se asigna el resultado
        objSolicitudTransferencia.iResultado = 1;
    }

    /// <summary>
    /// Metodo para obtener los bancos de un proveedor(nR19.05.18)
    /// </summary>
    /// <param name="objSolicitudTRansferencia"></param>
    public void fn_CrearComboBanco(SolicitudTransferencia objSolicitudTransferencia)
    {
        //COnsulta SQL
        string sQuery = "SELECT Distinct cb.idBanco, cb.nomBanco FROM cBanco cb INNER JOIN tProveedorCuentasBancarias tpcb ON cb.idBanco=tpcb.idBanco WHERE tpcb.idProveedor=" + objSolicitudTransferencia.iIdProveedor;
        //Se crea la variable para almacenar datos
        DataSet dsDatos;
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta la consulta para obtener los datos
        dsDatos = objConexion.ejecutarConsultaRegistroMultiplesDataSet(sQuery, "bancos");
        //Se verifica que se tengan datos
        if (dsDatos.Tables["bancos"].Rows.Count > 0)
        {
            //Se crea option vacío
            objSolicitudTransferencia.sContenido = "<option value=''></option>";
            //Se recorren los registros
            foreach (DataRow registro in dsDatos.Tables["bancos"].Rows)
            {
                objSolicitudTransferencia.sContenido += "<option value='" + registro[0] + "'>" + registro[1] + "</option>";
            }
        }
    }

    /// <summary>
    /// Método para obtener combo cuenta bancaria
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_CrearComboCuentaBancaria(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Consulta para obtener datos
        string sQuery = "SELECT tpcb.idProveedorCuentasBancarias, tpcb.numCuenta FROM tProveedorCuentasBancarias tpcb WHERE tpcb.idBanco=" + objSolicitudTransferencia.iIdBanco + " AND tpcb.idProveedor = " + objSolicitudTransferencia.iIdProveedor + "AND tpcb.idProveedorCuentasBancarias in (select distinct tcanp.idProveedorCuentasBancarias from tcodigoanalisisprov tcanp where tcanp.idProveedor=tpcb.idProveedor)";
        //Se crea la variable para almacenar datos
        DataSet dsDatos;
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta la consulta para obtener los datos
        dsDatos = objConexion.ejecutarConsultaRegistroMultiplesDataSet(sQuery, "cuentaBancaria");
        //Se verifica que se tengan datos
        if (dsDatos.Tables["cuentaBancaria"].Rows.Count > 0)
        {
            //Se crea option vacío
            //objSolicitudTransferencia.sContenido = "<option value=''></option>";
            //Se recorren los registros
            foreach (DataRow registro in dsDatos.Tables["cuentaBancaria"].Rows)
            {
                if (dsDatos.Tables["cuentaBancaria"].Rows.Count == 1)
                {
                    objSolicitudTransferencia.iIdCuentaBancaria = int.Parse(registro[0].ToString());
                }
                objSolicitudTransferencia.sContenido += "<option value='" + registro[0] + "'>" + registro[1] + "</option>";

            }
        }
    }

    /// <summary>
    /// Método para obtener combo referencia operativa
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_CrearComboRefOperativa(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Consulta para obtener datos
        string sQuery = "SELECT tsubr.idSubReferencia, tsubr.refOperativa FROM tSubReferencia tsubr WHERE tsubr.refAdministrativa in (SELECT t.refAdministrativa FROM tSubReferencia t WHERE t.idSubReferencia=" + objSolicitudTransferencia + ")";
        //Se crea la variable para almacenar datos
        DataSet dsDatos;
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta la consulta para obtener los datos
        dsDatos = objConexion.ejecutarConsultaRegistroMultiplesDataSet(sQuery, "referenciaOperativa");
        //Se verifica que se tengan datos
        if (dsDatos.Tables["referenciaOperativa"].Rows.Count > 0)
        {
            //Se crea option vacío
            objSolicitudTransferencia.sContenido = "<option value=''></option>";
            //Se recorren los registros
            foreach (DataRow registro in dsDatos.Tables["referenciaOperativa"].Rows)
            {
                objSolicitudTransferencia.sContenido += "<option value='" + registro[0] + "'>" + registro[1] + "</option>";
            }
        }
    }

    /// <summary>
    /// Método para obtener combo cliente secundario
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_CrearComboClienteSecundario(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Consulta para obtener datos
        string sQuery = "SELECT DISTINCT idCliente,nomCliente FROM (SELECT tc.idCliente, tc.nomCliente FROM tCliente tc WHERE tc.idCliente=" + objSolicitudTransferencia.iIdClientePrimario + " UNION SELECT tc.idCliente, tc.nomCliente FROM tCliente tc WHERE tc.idCliente in (SELECT trc.idClienteSec FROM tRelacionCliente trc WHERE trc.idClientePri=" + objSolicitudTransferencia.iIdClientePrimario + ")) AS t";
        //Se crea la variable para almacenar datos
        DataSet dsDatos;
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta la consulta para obtener los datos
        dsDatos = objConexion.ejecutarConsultaRegistroMultiplesDataSet(sQuery, "clienteSecundario");
        //Se verifica que se tengan datos
        if (dsDatos.Tables["clienteSecundario"].Rows.Count > 0)
        {
            //Se crea option vacío
            objSolicitudTransferencia.sContenido = "<option value=''></option>";
            //Se recorren los registros
            foreach (DataRow registro in dsDatos.Tables["clienteSecundario"].Rows)
            {
                objSolicitudTransferencia.sContenido += "<option value='" + registro[0] + "'>" + registro[1] + "</option>";
            }
        }
    }

    /// <summary>
    /// Método para obtener combo cliente primario
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_ComboClientePrimario(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Consulta para obtener datos
        string sQuery = "select tc.idCliente,tc.nomCliente from tClienteAduana tca inner join tCliente " +
                        " tc on tca.idCliente = tc.idCliente where idAduana = " + objSolicitudTransferencia.iIdAduana.ToString();
        //Se crea la variable para almacenar datos
        DataSet dsDatos;
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta la consulta para obtener los datos
        dsDatos = objConexion.ejecutarConsultaRegistroMultiplesDataSet(sQuery, "clientePrimario");
        //Se verifica que se tengan datos
        if (dsDatos.Tables["clientePrimario"].Rows.Count > 0)
        {
            //Se crea option vacío
            objSolicitudTransferencia.sContenido = "<option value=''></option>";
            //Se recorren los registros
            foreach (DataRow registro in dsDatos.Tables["clientePrimario"].Rows)
            {
                objSolicitudTransferencia.sContenido += "<option value='" + registro[0] + "'>" + registro[1] + "</option>";
            }
        }
    }

    /// <summary>
    /// Método para obtener los proveedores pertenecientes a un cliente y aduana(nR21.05.18)
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_FiltrarComboProveedor(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Consulta para obtener datos
        string sQuery = "SELECT tp.idProveedor,tp.nomProveedor FROM tClienteProveedor tcpr " +
                        "JOIN tProveedor tp ON tcpr.idProveedor=tp.idProveedor " +
                        "JOIN tProveedorAduana tpa ON tpa.idProveedor=tp.idProveedor " +
                        "WHERE tcpr.idCliente=" + objSolicitudTransferencia.iIdClientePrimario + " AND tpa.idAduana= " + objSolicitudTransferencia.iIdAduana;
        //Se crea la variable para almacenar datos
        DataSet dsDatos;
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta la consulta para obtener los datos
        dsDatos = objConexion.ejecutarConsultaRegistroMultiplesDataSet(sQuery, "proveedor");
        //Se verifica que se tengan datos
        if (dsDatos.Tables["proveedor"].Rows.Count > 0)
        {
            //Se crea option vacío
            objSolicitudTransferencia.sContenido = "<option value=''></option>";
            //Se recorren los registros
            foreach (DataRow registro in dsDatos.Tables["proveedor"].Rows)
            {
                objSolicitudTransferencia.sContenido += "<option value='" + registro[0] + "'>" + registro[1] + "</option>";
            }
        }
    }
    public void fn_FiltrarComboFirmaOperacion(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Consulta para obtener datos
        string sQuery = "select top 1 idFirmaOperacion from tFirmaAduana where idAduana =  " + objSolicitudTransferencia.iIdAduana;

        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta la consulta para obtener los datos
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[1] != "")
        {
            // se regresa valor
            objSolicitudTransferencia.iIdFirmaOperaciones = int.Parse(sRes[1]);
        }
        else
        {
            // se regresa valor
            objSolicitudTransferencia.iIdFirmaOperaciones = 0;
        }



    }

    /// <summary>
    /// Método para generar la estrucutra de la tabla comprobacion solicitud
    /// </summary>
    /// <param name="objOrdenPagoCompra"></param>
    /// 
    /**
    public void fn_ConsultaComprobacionSolicitud(SolicitudTransferencia objSolicitud, Factura objFactura)
    {
        //inicia lista
        List<SolicitudTransferencia> lSolicitud = new List<SolicitudTransferencia>();
        // se declaran variables
        string sTabla="";
        int aparicion=-1;
        //agrega un objeto null en la primer posición 
       // lSolicitud.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //arreglo de columnas a consultar
            string[] aColumnas = new string[] { "iIdFactura", "iIdServicio", "sServicio", "sNoFactura", "fMontoSolicitud", "fMontoFactura", "fRestante", "fFaltante" };
            //variable squery
            string sQuery = "SELECT tf.idFactura as iIdFactura, "+
			                " idServicio as iIdServicio, "+
			                " (SELECT CASE WHEN cs.cveSunServicio is null or cs.cveSunServicio = '' THEN cs.descripcion ELSE   cs.cveSunServicio + ' - ' + cs.descripcion END FROM cServicio cs WHERE cs.idServicio=tpsc.idServicio) AS sServicio, "+
			                " tf.noFactura  as sNoFactura, "+
                            " (SELECT tsst.total FROM tServicioSolicitudTransferencia tsst WHERE  tsst.idServicio = tpsc.idServicio  and  tsst.idSolicitudTransferencia= " + objSolicitud.iIdSolicitudTransferencia + " ) 	AS fMontoSolicitud, " +
                            " (select  tsf.total - (SELECT IsNull( SUM(tsst.total), 0) FROM tServicioSolicitudTransferencia tsst WHERE  tsst.idServicio = tpsc.idServicio  and  tsst.idSolicitudTransferencia in (select idSolicitudTransferencia from tSolicitudTransferenciaFactura tstf where tstf.idFactura= tf.idFactura and tstf.idSolicitudTransferencia<> " + objSolicitud.iIdSolicitudTransferencia + "))) " +
	                         "   AS fMontoFactura, "+
                             " case when  ((SELECT tsst.total FROM tServicioSolicitudTransferencia tsst WHERE  tsst.idServicio = tpsc.idServicio  and  tsst.idSolicitudTransferencia= " + objSolicitud.iIdSolicitudTransferencia + " ) < " +
                             " (select  tsf.total - (SELECT IsNull( SUM(tsst.total), 0) FROM tServicioSolicitudTransferencia tsst WHERE  tsst.idServicio = tpsc.idServicio  and  tsst.idSolicitudTransferencia in (select idSolicitudTransferencia from tSolicitudTransferenciaFactura tstf where tstf.idFactura= tf.idFactura and tstf.idSolicitudTransferencia<> " + objSolicitud.iIdSolicitudTransferencia + ")))) " +
			                 "then 0 "+  
			                 "else "+
                            "round((select  (SELECT tsst.total FROM tServicioSolicitudTransferencia tsst WHERE  tsst.idServicio = tpsc.idServicio  and  tsst.idSolicitudTransferencia= " + objSolicitud.iIdSolicitudTransferencia + " ) -  (select  tsf.total - (SELECT IsNull( SUM(tsst.total), 0) FROM tServicioSolicitudTransferencia tsst WHERE  tsst.idServicio = tpsc.idServicio  and  tsst.idSolicitudTransferencia in (select idSolicitudTransferencia from tSolicitudTransferenciaFactura tstf where tstf.idFactura= tf.idFactura and tstf.idSolicitudTransferencia<> " + objSolicitud.iIdSolicitudTransferencia + "))) ),2,0) end as fRestante, " +
                            "case when  ( (SELECT tsst.total FROM tServicioSolicitudTransferencia tsst WHERE  tsst.idServicio = tpsc.idServicio  and  tsst.idSolicitudTransferencia= " + objSolicitud.iIdSolicitudTransferencia + ") > " +
                                    " (select  tsf.total - (SELECT IsNull( SUM(tsst.total), 0) FROM tServicioSolicitudTransferencia tsst WHERE  tsst.idServicio = tpsc.idServicio  and  tsst.idSolicitudTransferencia in (select idSolicitudTransferencia from tSolicitudTransferenciaFactura tstf where tstf.idFactura= tf.idFactura and tstf.idSolicitudTransferencia<> " + objSolicitud.iIdSolicitudTransferencia + "))) " +
								" )    then 0 "+  
									"else "+
                            "round((select  tsf.total - (SELECT IsNull( SUM(tsst.total), 0) FROM tServicioSolicitudTransferencia tsst WHERE  tsst.idServicio = tpsc.idServicio  and  tsst.idSolicitudTransferencia in (select idSolicitudTransferencia from tSolicitudTransferenciaFactura tstf where tstf.idFactura= tf.idFactura and tstf.idSolicitudTransferencia<> " + objSolicitud.iIdSolicitudTransferencia + ")) " +
                            " -	(select  (SELECT tsst.total FROM tServicioSolicitudTransferencia tsst WHERE  tsst.idServicio = tpsc.idServicio  and  tsst.idSolicitudTransferencia=" + objSolicitud.iIdSolicitudTransferencia + " )   ) ),2,0)   end as   fFaltante " +
	                         " from tProvServicioConcepto tpsc join tServicioFactura tsf on tpsc.idProvServicioConcepto = tsf.idProvServicioConcepto join tfactura tf on tf.idFactura= tsf.idFactura "+
                             " where tsf.idFactura in (select idFactura from tSolicitudTransferenciaFactura where idSolicitudTransferencia=" + objSolicitud.iIdSolicitudTransferencia + " ) and idServicio in (select idServicio from tServicioSolicitudTransferencia where idSolicitudTransferencia= " + objSolicitud.iIdSolicitudTransferencia + " ) order by idServicio asc";
            //llena lista
            string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<SolicitudTransferencia>(sQuery, aColumnas, lSolicitud);
            
              //inicia tabla 
            sTabla += "<table cellpadding='5' cellspacing='0' border='0' style='padding-left:0px;width: 100%;' id='htblComprobarFactura'>";

                sTabla += "<thead style='display:table-row-group;'>";
                sTabla += "<tr>";
                sTabla += "<th><center><b>Servicio</b></center></th>";
                sTabla += "<th><center><b>No factura</b></center></th>";
                sTabla += "<th><center><b>Monto solicitud transferencia disponible</b></center></th>";
                sTabla += "<th><center><b>Monto servicio factura</b></center></th>";
                sTabla += "<th><center><b>Faltante</b></center></th>";
                sTabla += "<th><center><b>Restante</b></center></th>";
                sTabla += "<th><center><b>Indicador</b></center></th>";
                //sTabla += "<th><center><b>Resolver</b></center></th>";
               
           
                sTabla += "</tr>";
                sTabla += "</thead>";
                sTabla += "<tbody>";

                int numeroElementos = lSolicitud.Count() ;
                int empezar;
                //recorre cada objeto de la respuesta
                foreach(SolicitudTransferencia eleSolicitud in lSolicitud ) {
                    empezar = lSolicitud.IndexOf(eleSolicitud);
                    //deja todos con errores
                    eleSolicitud.bIndicador=false;
                   // if (sValalor.iVencido != '1') {
                     //   if (iIndex > 0) {
                            sTabla += "<tr>";
                            sTabla += "<td style='width: 21.3%;'>" + eleSolicitud.sServicio + "</td>";
                            sTabla += "<td style='width: 21.3%;'>" + eleSolicitud.sNoFactura + "</td>";
                                for(int i= empezar; i<numeroElementos;  i++) {
                                   if ((empezar+1)<numeroElementos){
                                             if (eleSolicitud.iIdServicio == lSolicitud[empezar+1].iIdServicio)
                                             {             
                                                   aparicion= empezar+1;
                                                   break;
                                         }      
                                }    
                              }
                                
                                if (aparicion != -1) { 
                                   lSolicitud[aparicion].fMontoSolicitud= eleSolicitud.fRestante;
                                   if (lSolicitud[aparicion].fMontoSolicitud >= 0 && eleSolicitud.fRestante>=0 && eleSolicitud.fFaltante<=0) {
                                       eleSolicitud.bIndicador = true;
                                   }
                                   // lSolicitud.RemoveAt(aparicion);
                                   if (lSolicitud[aparicion].fMontoSolicitud > lSolicitud[aparicion].fMontoFactura)
                                    {
                                        lSolicitud[aparicion].fRestante = lSolicitud[aparicion].fMontoSolicitud - lSolicitud[aparicion].fMontoFactura;
                                        lSolicitud[aparicion].fFaltante = 0;
                                      
                                    }
                                    else
                                    {
                                        lSolicitud[aparicion].fFaltante = lSolicitud[aparicion].fMontoFactura - lSolicitud[aparicion].fMontoSolicitud;
                                        lSolicitud[aparicion].fRestante = 0;
                                    }
                                }

                                if (eleSolicitud.fFaltante==0 && eleSolicitud.fRestante==0) {
                                    eleSolicitud.bIndicador = true;
                                }

                            sTabla += "<td style='width: 21.3%;'>" + eleSolicitud.fMontoSolicitud + "</td>";

                            sTabla += "<td style='width: 21.3%;'>" + eleSolicitud.fMontoFactura + "</td>";
                            sTabla += "<td style='width: 21.3%;'>" + eleSolicitud.fFaltante + "</td>";
                            sTabla += "<td style='width: 21.3%;'>" + eleSolicitud.fRestante + "</td>";

                             if (eleSolicitud.bIndicador){
                                 sTabla += "<td style='width: 21.3%;'><div class='text-center servicios-correctos'><span class='fa fa-check fa-green-sm'></span></div></td>";
                               
                              }else{
                                 sTabla += "<td style='width: 21.3%;'><div class='text-center'><span class='fa fa-close fa-red-sm'></span></div></td>";
                              }
                             //if (!eleSolicitud.bIndicador)
                             //{
                             //    if (eleSolicitud.fFaltante > eleSolicitud.fRestante)
                             //    {
                             //        // opciones para el radio button cuando falta dinero
                             //      //  sTabla += "<td style='width: 30.3%;'><div class='text-center'><div class='checkboxAzul contenedorAzul'><input type='radio' class='estiloRadioAnimadoAzul hrbnFaltaNotificar'  id='hrbnFaltaNotificar-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "' name= 'hrbnFactura-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'   value='" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'  />  <label for='hrbnFaltaNotificar-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "' onclick=''>Notificar SUN falta dinero</label></div></div>" +
                             //       //             "<div class='text-center'><div class='checkboxAzul contenedorAzul'><input type='radio' class='estiloRadioAnimadoAzul hrbnCrear'  id='hrbnFaltaCrear-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "' name= 'hrbnFactura-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'   value='" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'  />  <label for='hrbnFaltaCrear-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "' onclick=''>Crear Nueva Solicitud</label></div></div>" +
                             //        //    "</td>";
                             //        sTabla += "<td style='width: 30.3%;'><div class='text-center form-group'><select id='hslcFactura-" + eleSolicitud.iIdFactura + "' name='hslcFactura-" + eleSolicitud.iIdFactura + "' data-width='100%' data-live-search='true' title='' class='select-comprobar' data-bv-excluded='false' data-bv-notempty data-bv-notempty-message='El campo  no debe estar vacío.'>" +
                             //                    "<option value='' aria-selected='false'></option>"+
                             //                    "<option value='" + eleSolicitud.iIdFactura + "/" + eleSolicitud.sNoFactura + "%" + eleSolicitud.iIdServicio + "&" + eleSolicitud.sServicio + "!" + eleSolicitud.fFaltante + "' class='optFaltaNotificar'  id='optNotificar-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'>Notificar SUN System</option>" +
                             //                    "<option value='" + eleSolicitud.iIdFactura + "/"+eleSolicitud.sNoFactura +"%" + eleSolicitud.iIdServicio+"&"+eleSolicitud.sServicio+"!"+eleSolicitud.fFaltante + "' class='optFaltaCrear'  id='optFaltaCrear-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'>Crear Nueva Solicitud</option>" +
                             //                     "<option value='" + eleSolicitud.iIdFactura + "/" + eleSolicitud.sNoFactura + "%" + eleSolicitud.iIdServicio + "&" + eleSolicitud.sServicio + "!" + eleSolicitud.fFaltante + "' class='optFaltaAsociarSolicitud'  id='optFaltaAsociarSolicitud-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'>Asociar a otra Solicitud</option>" +
                                                  
                             //                    "</select></div></td>";
                             //    }
                             //    else
                             //    {
                             //        // opciones para el radio button cuando sobra dinero
                             //       // sTabla += "<td style='width: 30.3%;'><div class='text-center'><div class='checkboxAzul contenedorAzul'><input type='radio' class='estiloRadioAnimadoAzul hrbnSobraNotificar'  id='hrbnSobraNotificar-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "' name= 'hrbnFactura-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'   value='" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'  />  <label for='hrbnSobraNotificar-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "' onclick=''>Notificar SUN sobra dinero</label></div></div>" +
                             //        //            "<div class='text-center'><div class='checkboxAzul contenedorAzul'><input type='radio' class='estiloRadioAnimadoAzul hrbnSobraEsperar'  id='hrbnSobraEsperar-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "' name= 'hrbnFactura-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'   value='" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'  />  <label for='hrbnSobraEsperar-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "' onclick=''>Esperar otra Factura</label></div></div>" +
                             //        //            "</td>";
                             //        sTabla += "<td style='width: 30.3%;'><div class='text-center form-group'><select id='hslcFactura-" + eleSolicitud.iIdFactura + "' name='hslcFactura-" + eleSolicitud.iIdFactura + "' data-width='100%' data-live-search='true' title='' class='select-comprobar' data-bv-excluded='false' data-bv-notempty data-bv-notempty-message='El campo  no debe estar vacío.'>" +
                             //                   "<option value='' aria-selected='false'></option>" +
                             //                   "<option value='" + eleSolicitud.iIdFactura + "/" + eleSolicitud.sNoFactura + "%" + eleSolicitud.iIdServicio + "&" + eleSolicitud.sServicio + "!" + eleSolicitud.fRestante + "' class='optSobraNotificar'  id='optNotificar-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'>Notificar SUN System</option>" +
                             //                   "<option value='" + eleSolicitud.iIdFactura + "/" + eleSolicitud.sNoFactura + "%" + eleSolicitud.iIdServicio + "&" + eleSolicitud.sServicio + "!" + eleSolicitud.fRestante + "' class='optSobraAsociarFactura'  id='optSobraAsociarFactura-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "'>Asociar otra factura</option>" +

                             //                   "</select></div></td>";
                             //    }
                             //}
                             //else {
                             //    sTabla += "<td style='width: 30.3%;'><div class='text-center form-group'><select id='hslcFactura-" + eleSolicitud.iIdFactura + "' name='hslcFactura-" + eleSolicitud.iIdFactura + "' data-width='100%' data-live-search='true' title='' class='select-comprobar' data-bv-excluded='false' data-bv-notempty data-bv-notempty-message='El campo  no debe estar vacío.'>" +
                             //                   "<option  value='" + eleSolicitud.iIdFactura + "/" + eleSolicitud.sNoFactura + "/" + eleSolicitud.sServicio + "' class='optCorrecto'  id='optCorrecto-" + eleSolicitud.iIdFactura + "/" + eleSolicitud.iIdServicio + "' aria-selected='true'>Servicio correcto</option>" +
                             //                  "</select></div></td>";
                             //}

                            sTabla += "</tr>";
                     
                }
                sTabla += "</tbody>";
                sTabla += "<tfoot style='display:table-header-group;'>";
                sTabla += "<tr>";
                sTabla += "<td><input type='text' style='width: 100%;' class='form-control input-sm'></td>";
                sTabla += "<td><input type='text' style='width: 100%;' class='form-control input-sm'></td>";
                sTabla += "<td></td>";
                sTabla += "<td></td>";
                sTabla += "<td></td>";
                sTabla += "<td></td>";
                sTabla += "<td></td>";
                //sTabla += "<td></td>";
                sTabla += "</tr>";
                sTabla += "</tfoot>";
                sTabla += "</table>";
            //valida si la consulta se realiza correctamente
            if (sRespuesta == "1")
            {
                //asigna respuesta
                objSolicitud.iResultado = 1;
                objSolicitud.sMensaje = "Datos consultados correctamente";
                objSolicitud.sContenido = sTabla;
                //agrega objeto a la lista 
               // lOrdenPagoCompra[0] = objOrdenPagoCompra;
            }
            else
            {
                //asigna respuesta
                objSolicitud.iResultado = 0;
                objSolicitud.sMensaje = sRespuesta;
                objSolicitud.sContenido = sTabla;
              
            }
            // EMPIEZA PROCESO PARA OBTENER DATOS FINALES DE LAS FACTURAS
            //Se crea arreglo con atributos
            string[] arrAtributos = { "sSubtotalXML", "sIVAXML", "sRetencionXML", "sDescuentoXML", "sTotalXML", "sTotal" };
            //Se crea la consulta para la factura
            sQuery = " select   CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(tf.subtotal),0)), 1)  AS sSubtotalXML," +
                             "CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(tf.iva),0)), 1) AS sIVAXML," +
                             "  CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(tf.retencion),0)), 1)  AS sRetencionXML," +
                              " CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(tf.descuento),0)), 1)  AS sDescuentoXML," +
                              " CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(tf.monto),0)), 1) AS sTotalXML," +
                               " ISNULL(SUM(tf.monto),0) AS sTotal " +
                               "from tFactura tf inner join  tSolicitudTransferenciaFactura tstf on " +
                               "tstf.idFactura= tf.idFactura where tstf.idSolicitudTransferencia= " + objSolicitud.iIdSolicitudTransferencia;
            //Se ejecuta el método para obtener datos
            objConexion.ejecutaRecuperaObjeto<Factura>(sQuery, arrAtributos, objFactura);

            //se trae el total de las demas solicitudes de transferencia
            sQuery = "SELECT IsNull( SUM(tst.montoTotal), 0 )  FROM tSolicitudTransferencia tst inner join  "+
																								" (SELECT DISTINCT (idSolicitudTransferencia) as idSolicitud FROM tSolicitudTransferenciaFactura tstf "+
                                                                                                " where tstf.idFactura in (select tstf2.idFactura from tSolicitudTransferenciaFactura tstf2 where tstf2.idSolicitudTransferencia=  "+objSolicitud.iIdSolicitudTransferencia +") ) FAV ON tst.idSolicitudTransferencia = FAV.idSolicitud " +
						" WHERE tst.idSolicitudTransferencia <> " + objSolicitud.iIdSolicitudTransferencia;
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            //Se asigna el monto de todas las solicitudes
            objSolicitud.fMontoSolicitud = float.Parse(sRes[1]);
            // se realiza operacion de monto sobrante de la factura
            objSolicitud.fMontoFactura = float.Parse(objFactura.sTotal) - objSolicitud.fMontoSolicitud;
            // se asigna el monto de las facturas
            objFactura.sMonto = String.Format(new CultureInfo("en-US"),"{0:C}", objSolicitud.fMontoFactura);
            // se asigna la suma de las otras solicitudes
            objSolicitud.sMontoOtrasSolicitud = String.Format(new CultureInfo("en-US"), "{0:C}", objSolicitud.fMontoSolicitud);
            // obtiene el total de la solicitud con descuento de deposito en garantia si es que aplica
            sQuery = "SELECT IsNull(tst.montoTotal,0) " +
	                   "FROM tSolicitudTransferencia tst WHERE tst.idSolicitudTransferencia =" + objSolicitud.iIdSolicitudTransferencia;
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // se asigna el monto total de la solicitud
            objSolicitud.fMontoTotal = float.Parse(sRes[1]);
            // se muestra el monto original de la solicitud
            objSolicitud.sMontoSolicitud = String.Format(new CultureInfo("en-US"), "{0:C}", objSolicitud.fMontoTotal);

            // se crea combo de soluciones
        
            if (Math.Round(objSolicitud.fMontoTotal - objSolicitud.fMontoFactura) < 0)
             {
                 // se obtiene el saldo total de las operaciones
                 objSolicitud.sMontoTotal = "-" + String.Format(new CultureInfo("en-US"), "{0:C}", ((objSolicitud.fMontoTotal - objSolicitud.fMontoFactura)*-1));
                 objFactura.sContenido += "<form id='hfrmOpcionesComprobar' method='post' action=''><td style='width: 30.3%;'><div class='text-center form-group'><select id='hslcComprobacion' name='hslcComprobacion' data-width='100%' data-live-search='true' title='' class='select-comprobar' data-bv-excluded='false' data-bv-notempty='' data-bv-notempty-message='El campo  no debe estar vacío.' tabindex='-98' data-bv-field='hslcComprobacion'>" +
                            "<option value='' aria-selected='false'></option>" +
                             "<option value='1'>Notificar SUN System</option>" +
                             "<option value='2'>Crear Nueva Solicitud</option>" +
                              "<option value='3'>Asociar a otra Solicitud</option>" +
                             "</select></div></td></form>";
             }
            else if (Math.Round(objSolicitud.fMontoTotal - objSolicitud.fMontoFactura) > 0)
             {
                 // se obtiene el saldo total de las operaciones
                 objSolicitud.fDiferencia = objSolicitud.fMontoTotal - objSolicitud.fMontoFactura;
                 objSolicitud.sMontoTotal = String.Format(new CultureInfo("en-US"), "{0:C}", (objSolicitud.fMontoTotal - objSolicitud.fMontoFactura));
                 objFactura.sContenido += "<form id='hfrmOpcionesComprobar' method='post' action=''><td style='width: 30.3%;'><div class='text-center form-group'><select id='hslcComprobacion' name='hslcComprobacion' data-width='100%' data-live-search='true' title='' class='select-comprobar' data-bv-excluded='false' data-bv-notempty='' data-bv-notempty-message='El campo  no debe estar vacío.' tabindex='-98' data-bv-field='hslcComprobacion'>" +
                            "<option value='' aria-selected='false'></option>" +
                            "<option value='4'>Asociar otra factura</option>" +
                             "<option value='9'>Saldo a favor</option>" +
                            "</select></div></td></form>";
             }else{
                 // se obtiene el saldo total de las operaciones
                 objSolicitud.sMontoTotal = String.Format(new CultureInfo("en-US"), "{0:C}", (objSolicitud.fMontoTotal - objSolicitud.fMontoFactura));
                 objFactura.sContenido += "<form id='hfrmOpcionesComprobar' method='post' action=''><td style='width: 30.3%;'><div class='text-center form-group'><select id='hslcComprobacion' name='hslcComprobacion' data-width='100%' data-live-search='true' title='' class='select-comprobar' data-bv-excluded='false' data-bv-notempty='' data-bv-notempty-message='El campo  no debe estar vacío.' tabindex='-98' data-bv-field='hslcComprobacion'>" +
                        "<option  value='5' aria-selected='true'>Saldo correcto</option>" +
                        "</select></div></td></form>";
             }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objSolicitud.iResultado = 0;
            objSolicitud.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lSolicitud[0] = objSolicitud;
        }
       
    }
    **/
    public void fn_ConsultaComprobacionSolicitud(SolicitudTransferencia objSolicitud, Factura objFactura)
    {
        //inicia lista
        List<SolicitudTransferencia> lSolicitud = new List<SolicitudTransferencia>();

        //agrega un objeto null en la primer posición 
        // lSolicitud.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();

            // EMPIEZA PROCESO PARA OBTENER DATOS FINALES DE LAS FACTURAS
            //Se crea arreglo con atributos
            string[] arrAtributos = { "sSubtotalXML", "sIVAXML", "sRetencionXML", "sDescuentoXML", "sTotalXML", "sTotal" };
            //Se crea la consulta para la factura
            string sQuery = " select   CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(tf.subtotal),0)), 1)  AS sSubtotalXML," +
                             "CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(tf.iva),0)), 1) AS sIVAXML," +
                             "  CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(tf.retencion),0)), 1)  AS sRetencionXML," +
                              " CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(tf.descuento),0)), 1)  AS sDescuentoXML," +
                              " CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(tf.monto),0)), 1) AS sTotalXML," +
                               " CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(tf.monto),0)), 1) AS sTotal " +
                               "from tFactura tf inner join  tSolicitudTransferenciaFactura tstf on " +
                               "tstf.idFactura= tf.idFactura where tstf.idSolicitudTransferencia= " + objSolicitud.iIdSolicitudTransferencia;
            //Se ejecuta el método para obtener datos
            objConexion.ejecutaRecuperaObjeto<Factura>(sQuery, arrAtributos, objFactura);
            //se obtiene el tipo de moneda de ST
            sQuery = "select idtipomoneda from tSolicitudTransferencia where idSolicitudTransferencia  =" + objSolicitud.iIdSolicitudTransferencia;
            // se saca el tipo moneda a la variable
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // MXN = 1 Y USD = 2
            objSolicitud.iIdTipoMoneda = int.Parse(sRes[1]);
            //se trae el total de las demas solicitudes de transferencia
            sQuery = "SELECT CONVERT(money,IsNull( SUM(tst.montoTotal), 0 ))  FROM tSolicitudTransferencia tst inner join  " +
                                                                                                " (SELECT DISTINCT (idSolicitudTransferencia) as idSolicitud FROM tSolicitudTransferenciaFactura tstf " +
                                                                                                " where tstf.idFactura in (select tstf2.idFactura from tSolicitudTransferenciaFactura tstf2 where tstf2.idSolicitudTransferencia=  " + objSolicitud.iIdSolicitudTransferencia + ") ) FAV ON tst.idSolicitudTransferencia = FAV.idSolicitud " +
                        " WHERE tst.idSolicitudTransferencia <> " + objSolicitud.iIdSolicitudTransferencia + " AND tst.idTipoMoneda =" + objSolicitud.iIdTipoMoneda;
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            //Se asigna el monto de todas las solicitudes
            objSolicitud.dMontoSolicitud = decimal.Parse(sRes[1]);
            // se realiza operacion de monto sobrante de la factura
            //float s = float.Parse(objFactura.sTotal.ToString("0.00");
            objSolicitud.dMontoFactura = decimal.Parse(objFactura.sTotal) - objSolicitud.dMontoSolicitud;
            // se asigna el monto de las facturas
            objFactura.sMonto = String.Format(new CultureInfo("en-US"), "{0:C}", objSolicitud.dMontoFactura);
            // se asigna la suma de las otras solicitudes
            objSolicitud.sMontoOtrasSolicitud = String.Format(new CultureInfo("en-US"), "{0:C}", objSolicitud.dMontoSolicitud);
            // obtiene el total de la solicitud 
            sQuery = "SELECT IsNull(tst.montoTotal,0) " +
                       "FROM tSolicitudTransferencia tst WHERE tst.idSolicitudTransferencia =" + objSolicitud.iIdSolicitudTransferencia;
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // se asigna el monto total de la solicitud
            objSolicitud.dMontoTotal = decimal.Parse(sRes[1]);
            // se muestra el monto original de la solicitud
            objSolicitud.sMontoSolicitud = String.Format(new CultureInfo("en-US"), "{0:C}", objSolicitud.dMontoTotal);

            // se crea combo de soluciones

            if (Math.Round(objSolicitud.dMontoTotal - objSolicitud.dMontoFactura) < 0)
            {
                // se obtiene el saldo total de las operaciones
                objSolicitud.sMontoTotal = "-" + String.Format(new CultureInfo("en-US"), "{0:C}", ((objSolicitud.dMontoTotal - objSolicitud.dMontoFactura) * -1));
                objFactura.sContenido += "<form id='hfrmOpcionesComprobar' method='post' action=''><td style='width: 30.3%;'><div class='text-center form-group'><select id='hslcComprobacion' name='hslcComprobacion' data-width='100%' data-live-search='true' title='' class='select-comprobar' data-bv-excluded='false' data-bv-notempty='' data-bv-notempty-message='El campo  no debe estar vacío.' tabindex='-98' data-bv-field='hslcComprobacion'>" +
                           "<option value='' aria-selected='false'></option>" +
                            "<option value='1'>Notificar SUN System</option>" +
                            "<option value='2'>Crear Nueva Solicitud</option>" +
                             "<option value='3'>Asociar a otra Solicitud</option>" +
                            "</select></div></td></form>";
            }
            else if (Math.Round(objSolicitud.dMontoTotal - objSolicitud.dMontoFactura) > 0)
            {
                // se obtiene el saldo total de las operaciones
                objSolicitud.dDiferencia = objSolicitud.dMontoTotal - objSolicitud.dMontoFactura;
                objSolicitud.sMontoTotal = String.Format(new CultureInfo("en-US"), "{0:C}", (objSolicitud.dMontoTotal - objSolicitud.dMontoFactura));
                objFactura.sContenido += "<form id='hfrmOpcionesComprobar' method='post' action=''><td style='width: 30.3%;'><div class='text-center form-group'><select id='hslcComprobacion' name='hslcComprobacion' data-width='100%' data-live-search='true' title='' class='select-comprobar' data-bv-excluded='false' data-bv-notempty='' data-bv-notempty-message='El campo  no debe estar vacío.' tabindex='-98' data-bv-field='hslcComprobacion'>" +
                           "<option value='' aria-selected='false'></option>" +
                           "<option value='4'>Asociar otra factura</option>" +
                            "<option value='9'>Saldo a favor</option>" +
                           "</select></div></td></form>";
            }
            else
            {
                // se obtiene el saldo total de las operaciones
                objSolicitud.sMontoTotal = String.Format(new CultureInfo("en-US"), "{0:C}", (objSolicitud.dMontoTotal - objSolicitud.dMontoFactura));
                objFactura.sContenido += "<form id='hfrmOpcionesComprobar' method='post' action=''><td style='width: 30.3%;'><div class='text-center form-group'><select id='hslcComprobacion' name='hslcComprobacion' data-width='100%' data-live-search='true' title='' class='select-comprobar' data-bv-excluded='false' data-bv-notempty='' data-bv-notempty-message='El campo  no debe estar vacío.' tabindex='-98' data-bv-field='hslcComprobacion'>" +
                       "<option  value='5' aria-selected='true'>Saldo correcto</option>" +
                       "</select></div></td></form>";
            }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objSolicitud.iResultado = 0;
            objSolicitud.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lSolicitud[0] = objSolicitud;
        }

    }
    /// <summary>
    /// metodo para comprobar solicitud de transferencia realizando las acciones correspondientes
    /// </summary>
    public void fn_ComprobarSolicitud(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Se instancia la clase conexión 
        //Conexion objConexion = new Conexion();
        ////Se verifica existencia del SP
        //string sRes = objConexion.generarSP("pa_ComprobarSolicitud", 0);
        //string[] sResOut = new string[2];
        //if (sRes == "1")
        //{
        //    try
        //    {
        //        //Se pasan los parametros del SP
        //        objConexion.agregarParametroSP("@iIdSolicitudTransferencia", SqlDbType.Int, objSolicitudTransferencia.iIdSolicitudTransferencia.ToString());
        //        objConexion.agregarParametroSP("@arrIdFactura", SqlDbType.VarChar, objSolicitudTransferencia.arrIdFactura + ",");
        //        objConexion.agregarParametroSP("@iTotal", SqlDbType.Int, objSolicitudTransferencia.iTotal.ToString());
        //        objConexion.agregarParametroSP("@iTotalCrearSolicitud", SqlDbType.Int, objSolicitudTransferencia.iTotalCrearSolicitud.ToString());
        //        objConexion.agregarParametroSP("@fTipoCambio", SqlDbType.Float, objSolicitudTransferencia.fTipoCambio.ToString());
        //        //Se ejecuta el SP
        //        sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
        //        if (sResOut[0] == "1")
        //        {
        //            //Se retorna el mensaje de éxito
        //            objSolicitudTransferencia.iResultado = 1;
        //            objSolicitudTransferencia.sMensaje = "Solicitud de transferencia comprobada con éxito.";
        //        }
        //        else
        //        {
        //            //Se retorna el mensaje de error
        //            objSolicitudTransferencia.iResultado = 0;
        //            objSolicitudTransferencia.sMensaje = sResOut[0];
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //Se guarda el mensaje de error
        //        objSolicitudTransferencia.iResultado = 0;
        //        objSolicitudTransferencia.sMensaje = ex.Message;
        //    }
        //}

        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_ComprobarSolicitudCompleta", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSolicitudTransferencia", SqlDbType.Int, objSolicitudTransferencia.iIdSolicitudTransferencia.ToString());
                objConexion.agregarParametroSP("@arrCadena", SqlDbType.VarChar, objSolicitudTransferencia.arrIdFactura + ",");
                objConexion.agregarParametroSP("@iTotal", SqlDbType.Int, objSolicitudTransferencia.iTotal.ToString());
                objConexion.agregarParametroSP("@iOpcionComprobacion", SqlDbType.Int, objSolicitudTransferencia.iOpcionComprobacion.ToString());
                objConexion.agregarParametroSP("@fTipoCambio", SqlDbType.Float, objSolicitudTransferencia.fTipoCambio.ToString());
                objConexion.agregarParametroSP("@sPeriodo", SqlDbType.VarChar, objSolicitudTransferencia.sPeriodo);
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objSolicitudTransferencia.iResultado = 1;
                    objSolicitudTransferencia.sMensaje = "Solicitud de transferencia comprobada con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objSolicitudTransferencia.iResultado = 0;
                    objSolicitudTransferencia.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objSolicitudTransferencia.iResultado = 0;
                objSolicitudTransferencia.sMensaje = ex.Message;
            }
        }

    }



    /// <summary>
    /// metodo para obtener el numero de facturas que hay sin provConcepto 
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ValidarExisteProvConcepto(SolicitudTransferencia objSolicitud)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "select COUNT(*) from tProvServicioConcepto where idServicio is null " +
                                    "and idProvServicioConcepto in (select idProvServicioConcepto from tServicioFactura " +
                                                                                "where idFactura in ( select idFactura from tSolicitudTransferenciaFactura " +
                                                                                                                            "where idSolicitudTransferencia=" + objSolicitud.iIdSolicitudTransferencia + ") )";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objSolicitud.iResultado = int.Parse(sRes[1]);
    }

    /// <summary>
    /// metodo para  verificar que la suma de los servicios
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ValidarMontoServicio(SolicitudTransferencia objSolicitud)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = " select case when (round(tst.montoTotal,1,0) = round((select IsNull( SUM(tsst.total), 0) from tServicioSolicitudTransferencia tsst where idSolicitudTransferencia=" + objSolicitud.iIdSolicitudTransferencia + "),1,0)) " +
                              "then 0 else  1 end from tSolicitudTransferencia tst where idSolicitudTransferencia= " + objSolicitud.iIdSolicitudTransferencia;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objSolicitud.iResultado = int.Parse(sRes[1]);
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
    /// genera combo de opciones para seleccionar una posible solitud para una factura
    /// </summary>
    /// <param name="objFactura"></param>
    /// <param name="iIdUsuario"></param>
    public void fn_generarComboAsociarFacturaSolicitud(SolicitudTransferencia objSolicitud)
    {
        try
        {
            //inicia lista
            List<SolicitudTransferencia> lSolicitud = new List<SolicitudTransferencia>();
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            string[] aColumnas = new string[] { "iIdSolicitudTransferencia", "sNumeroSolicitud" };
            string sOpciones = "";
            //string consulta 
            string sQuery = "select idSolicitudTransferencia, noSolicitudTransferencia as sNumeroSolicitud  FROM tSolicitudTransferencia tst " +
                                   " where tst.idEstatusSolicitudTrans=3 and " +
                                   " idClientePrimario=(SELECT tf.idCliente FROM tFactura tf WHERE tf.idFactura= " + objSolicitud.iIdFactura + " ) " +
                                   " AND IdProveedor=(SELECT tf.idProveedor FROM tFactura tf WHERE tf.idFactura=" + objSolicitud.iIdFactura + ") " +
                                    " AND IdSubReferencia= " + objSolicitud.iIdReferencia + " AND tst.idSolicitudTransferencia not in  (select tstf.idSolicitudTransferencia FROM tSolicitudTransferenciaFactura tstf where tstf.idFactura = " + objSolicitud.iIdFactura + ")";
            //llena lista
            string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<SolicitudTransferencia>(sQuery, aColumnas, lSolicitud);

            foreach (SolicitudTransferencia eleSolicitud in lSolicitud)
            {

                sOpciones += "<option value='" + objSolicitud.iIdFactura + "|" + eleSolicitud.iIdSolicitudTransferencia + "' class='optAsociarSolicitud' id='optAsociarSolicitud" + eleSolicitud.iIdSolicitudTransferencia + "/" + objSolicitud.iIdFactura + "'>" + eleSolicitud.sNumeroSolicitud + "</option>";
            }

            //valida si la consulta se realiza correctamente
            if (sRespuesta == "1")
            {
                //asigna respuesta
                objSolicitud.iResultado = 1;
                objSolicitud.sMensaje = "Datos consultados correctamente";
                objSolicitud.sContenido = sOpciones;
                //agrega objeto a la lista 
                // lOrdenPagoCompra[0] = objOrdenPagoCompra;
            }
            else
            {
                //asigna respuesta
                objSolicitud.iResultado = 0;
                objSolicitud.sMensaje = sRespuesta;
                objSolicitud.sContenido = sOpciones;

            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objSolicitud.iResultado = 0;
            objSolicitud.sMensaje = "Excepción no controlada: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// genera combo de opciones para seleccionar una posible factura para una solicitud
    /// </summary>
    /// <param name="objFactura"></param>
    /// <param name="iIdUsuario"></param>
    public void fn_generarComboAsociarServicioFactura(SolicitudTransferencia objSolicitud)
    {
        try
        {
            //inicia lista
            List<SolicitudTransferencia> lSolicitud = new List<SolicitudTransferencia>();
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            string[] aColumnas = new string[] { "iIdFactura", "sNoFactura" };
            string sOpciones = "";
            //string consulta 
            string sQuery = "  SELECT idFactura AS iIdFactura, tf.noFactura AS sNoFactura " +
                                " FROM tFactura tf  WHERE (tf.idSubReferencia is null) " +
                                " and tf.idEstatusFactura != 3  and idCliente=(SELECT tst.idClientePrimario  from tSolicitudTransferencia tst where tst.idSolicitudTransferencia= " + objSolicitud.iIdSolicitudTransferencia + ") " +
                                " AND IdProveedor=(SELECT tf.idProveedor FROM tSolicitudTransferencia tf WHERE tf.idSolicitudTransferencia=" + objSolicitud.iIdSolicitudTransferencia + ") " +
                                " and idFactura not in (select tstf.idFactura FROM tSolicitudTransferenciaFactura tstf where tstf.idSolicitudTransferencia = " + objSolicitud.iIdSolicitudTransferencia + ")" +
                                " AND idFactura in (select idFactura from tServicioFactura where idProvServicioConcepto in (select idProvServicioConcepto from tProvServicioConcepto where idServicio=" + objSolicitud.iIdServicio + " ))";
            ;
            //llena lista
            string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<SolicitudTransferencia>(sQuery, aColumnas, lSolicitud);

            foreach (SolicitudTransferencia eleSolicitud in lSolicitud)
            {

                sOpciones += "<option value='" + eleSolicitud.iIdFactura + "' class='optAsociarServicioFactura'>" + eleSolicitud.sNoFactura + "</option>";
            }

            //valida si la consulta se realiza correctamente
            if (sRespuesta == "1")
            {
                //asigna respuesta
                objSolicitud.iResultado = 1;
                objSolicitud.sMensaje = "Datos consultados correctamente";
                objSolicitud.sContenido = sOpciones;
                //agrega objeto a la lista 
                // lOrdenPagoCompra[0] = objOrdenPagoCompra;
            }
            else
            {
                //asigna respuesta
                objSolicitud.iResultado = 0;
                objSolicitud.sMensaje = sRespuesta;
                objSolicitud.sContenido = sOpciones;

            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objSolicitud.iResultado = 0;
            objSolicitud.sMensaje = "Excepción no controlada: " + ex.Message.ToString();
        }
    }


    /// <summary>
    /// metodo para obtener el numero de facturas que hay sin provConcepto 
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ValidarRefAdministrativa(SolicitudTransferencia objSolicitud)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar 
        string sQuery = "select COUNT (*) from tSubReferencia where refAdministrativa ='" + objSolicitud.sRefAdministrativa + "' and idTipoReferencia not in(select idTipoReferencia from cTipoReferencia where nomTipoReferencia like'%sin cobro%')";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (int.Parse(sRes[1]) != 0)
        {
            sQuery = "select idSubReferencia from tSubReferencia where refAdministrativa ='" + objSolicitud.sRefAdministrativa + "'";
            string[] sRes1 = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            objSolicitud.iIdReferencia = int.Parse(sRes1[1]);
        }
        //Se retorna el sResultado 
        objSolicitud.iResultado = int.Parse(sRes[1]);

    }

    public void fn_ObtenerIdTipoSolicitud(SolicitudTransferencia objSolicitud)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT idTipoSolicitudTrans from tSolicitudTransferencia WHERE idSolicitudTransferencia =" + objSolicitud.iIdSolicitudTransferencia;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        objSolicitud.iIdTipoSolicitud = int.Parse(sRes[1]);
        //Se retorna el sResultado 
        objSolicitud.iResultado = int.Parse(sRes[1]);

    }


    /// <summary>
    /// Método para obtener los archivos dentro de una carpeta
    /// </summary>
    /// <param name="lstArchivoFactura"></param>
    /// <param name="iIdSubReferenciaCuerpo"></param>
    /// <param name="sRuta"></param>
    /// <returns></returns>
    public string fn_ObtenerListaArchivos(List<ArchivoFactura> lstArchivoFactura, int iIdSolicitud, string sRuta)
    {
        try
        {
            //Descomprime todos los zip que puedan existir
            string sRes = fn_DescomprimePdf(sRuta);
            //valida que se descomprimieran correctamente los archivos zip
            if (sRes == "1")
            {
                //Obtener la lista de facturas pdf 
                sRes = fn_ListarArchivosPdf(lstArchivoFactura, iIdSolicitud, sRuta);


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
    private string fn_DescomprimePdf(string ruta)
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
                    fn_DescomprimePdf(objFile.DirectoryName + "\\" + System.IO.Path.GetFileNameWithoutExtension(objFile.Name));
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
    /// Método para listar las facturas pdf
    /// </summary>
    /// <param name="lstArchivoFactura"></param>
    /// <param name="iIdSubReferenciaCuerpo"></param>
    /// <param name="ruta"></param>
    /// <returns></returns>
    private string fn_ListarArchivosPdf(List<ArchivoFactura> lstArchivoFactura, int iIdSolicitud, string ruta)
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
                    var validacion = (from archivo in lstArchivoFactura
                                      where archivo.sCarpeta == System.IO.Path.GetFileNameWithoutExtension(objFile.Name) &&
                                          archivo.sNomArchivoPdf == objFile.Name
                                      select archivo).FirstOrDefault();

                    if (validacion == null)
                    {
                        //obtenemos el nombre de la carpeta que contiene la factura
                        string[] arrRuta = objFile.FullName.Split('\\');
                        string sCarpetaCont = arrRuta[arrRuta.Length - 2];

                        //se crea una instancia para guardar la información del pdf
                        ArchivoFactura objArchivoFactura = new ArchivoFactura();
                        objArchivoFactura.sCarpetaCont = sCarpetaCont;
                        objArchivoFactura.sCarpeta = sCarpetaCont;
                        objArchivoFactura.sNomArchivoPdf = objFile.Name;
                        //objArchivoFactura.iIdSubReferencia = iIdSubReferenciaCuerpo;
                        objArchivoFactura.sRutaProyecto = objFile.DirectoryName;
                        //se agrega el objeto factura a la lista
                        lstArchivoFactura.Add(objArchivoFactura);
                    }
                }
            }
            return "1";
        }
        catch (Exception ex)
        {
            //Exception no controlada al lista el archivo pdf
            return "Exception al listar las facturas pdf: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para eliminar el pdf de la solicitud
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_EliminarPdfSolicitud(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "delete from tSolicitudTransferenciaPDF where idSolicitudTransferenciaPDF=" + objSolicitudTransferencia.iIdPdfSolicitud;
        string sRes = objConexion.ejecutarComando(sQuery);
        //Se verifica el resultado
        if (sRes == "1")
        {
            //Se retorna el sResultado 
            objSolicitudTransferencia.iResultado = 1;
            //Se retorna mensaje de éxito
            objSolicitudTransferencia.sMensaje = "PDF eliminado con éxito.";
        }
        else
        {
            //Se retorna el sResultado 
            objSolicitudTransferencia.iResultado = 0;
            //Se retorna mensaje de error
            objSolicitudTransferencia.sMensaje = sRes;
        }
    }
    /// <summary>
    /// Funcion para cambiar estatus de solicitud PD o M a comprobada por PDF
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_ComprobarSolicitudPdf(SolicitudTransferencia objSolicitudTransferencia)
    {

        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar
        string sQuery = "select COUNT (*) from tSolicitudTransferenciaPDF where idSolicitudTransferencia  =" + objSolicitudTransferencia.iIdSolicitudTransferencia;
        string[] sRes1 = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (int.Parse(sRes1[1]) != 0)
        {
            sQuery = "Update tSolicitudTransferencia set idEstatusSolicitudTrans = 6 where idSolicitudTransferencia = " + objSolicitudTransferencia.iIdSolicitudTransferencia;
            string sRes = objConexion.ejecutarComando(sQuery);
            //Se verifica el resultado
            if (sRes == "1")
            {
                //Se retorna el sResultado 
                objSolicitudTransferencia.iResultado = 1;
                //Se retorna mensaje de éxito
                objSolicitudTransferencia.sMensaje = "Solicitud comprobada con exito.";
            }
            else
            {
                //Se retorna el sResultado 
                objSolicitudTransferencia.iResultado = 0;
                //Se retorna mensaje de error
                objSolicitudTransferencia.sMensaje = sRes;
            }
        }
        else
        {
            //Se retorna el sResultado 
            objSolicitudTransferencia.iResultado = 0;
            //Se retorna mensaje de error
            objSolicitudTransferencia.sMensaje = "No existen PDF asignados";
        }

    }
    /// <summary>
    /// obtiene el tipo de moneda de la solicitud
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_ObtenerTipoMoneda(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT ts.idTipoMoneda FROM tSolicitudTransferencia ts WHERE ts.idSolicitudTransferencia = " + objSolicitudTransferencia.iIdSolicitudTransferencia;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objSolicitudTransferencia.iIdTipoMoneda = int.Parse(sRes[1]);
    }
    public void fn_ValidarMontoFacturasSolicitud(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_ValidarMontoFacturasSolicitud", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSolicitudTransferencia", SqlDbType.Int, objSolicitudTransferencia.iIdSolicitudTransferencia.ToString());
                objConexion.agregarParametroSP("@arrCadena", SqlDbType.VarChar, objSolicitudTransferencia.arrIdFactura + ",");
                objConexion.agregarParametroSP("@iTotal", SqlDbType.Int, objSolicitudTransferencia.iTotal.ToString());
                objConexion.agregarParametroSP("@fMonto", SqlDbType.Float, objSolicitudTransferencia.fDiferencia.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    if (sResOut[1] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objSolicitudTransferencia.iResultado = 1;
                        objSolicitudTransferencia.sMensaje = "Solicitud de transferencia completa.";
                    }
                    else if (sResOut[1] == "2")
                    {
                        //Se retorna el mensaje de éxito
                        objSolicitudTransferencia.iResultado = 2;
                        objSolicitudTransferencia.sMensaje = "No se alcanza a cubrir lo restante de la solicitud.";
                    }
                    else
                    {
                        //Se retorna el mensaje de éxito
                        objSolicitudTransferencia.iResultado = 3;
                        objSolicitudTransferencia.sMensaje = "Los valores de las facturas sobrepasan lo restante de la solicitud.";
                    }
                }
                else
                {
                    //Se retorna el mensaje de error
                    objSolicitudTransferencia.iResultado = 0;
                    objSolicitudTransferencia.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objSolicitudTransferencia.iResultado = 0;
                objSolicitudTransferencia.sMensaje = ex.Message;
            }
        }
    }
    /// <summary>
    /// metodo para validar que las facturas esten en estatus comprobado
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_ValidarFacturas(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT Count(*) from tFactura tf inner join tSolicitudTransferenciaFactura  tsf on tf.idFactura = tsf.idFactura where tf.idEstatusFactura <> 15 and tsf.idSolicitudTransferencia = " + objSolicitudTransferencia.iIdSolicitudTransferencia;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        if (sRes[1] == "0")
        {
            objSolicitudTransferencia.iResultado = 1;
            objSolicitudTransferencia.sMensaje = "Facturas en estatus completa";
        }
        else
        {
            objSolicitudTransferencia.iResultado = 2;
            objSolicitudTransferencia.sMensaje = "No todas las facturas están en estatus completa ";
        }

    }
    /// <summary>
    /// Método para guardar el referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_AgregarSolicitudRefNoFacturable(SolicitudTransferencia objSolicitud)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_AgregarSolicitudRefNoFacturable", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objSolicitud.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@iIdSolicitud", SqlDbType.Int, objSolicitud.iIdSolicitudTransferencia.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objSolicitud.iResultado = 1;
                    objSolicitud.sMensaje = "Solicitud agregada con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objSolicitud.iResultado = 0;
                    objSolicitud.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objSolicitud.iResultado = 0;
                objSolicitud.sMensaje = ex.Message;
            }
        }
    }
    public void fn_CrearRefNoFacturableSol(SolicitudTransferencia objSolicitud)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_CrearRefNoFacturableSol", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objSolicitud.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@iIdSolicitud", SqlDbType.Int, objSolicitud.iIdSolicitudTransferencia.ToString());
                //Se ejecuta el SP
                string[] aRespuesta = objConexion.ejecutarProcOUTPUT_STRING("@sRespuesta");
                if (aRespuesta[0] == "1")
                {
                    if (aRespuesta[1] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objSolicitud.iResultado = 1;
                        objSolicitud.sMensaje = "Referencia  guardada con éxito";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objSolicitud.iResultado = 0;
                        objSolicitud.sMensaje = aRespuesta[0];
                    }
                }
                else
                {
                    //Se retorna el mensaje de error
                    objSolicitud.iResultado = 0;
                    objSolicitud.sMensaje = aRespuesta[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objSolicitud.iResultado = 0;
                objSolicitud.sMensaje = ex.Message;
            }
        }
    }
    public SolicitudTransferencia fn_ConsultarTipoCambioPedimento(SolicitudTransferencia objSolicitud)
    {
        // Variable para referencia adminsitrativa y operativa en arreglo
        string[] arrAtributos = { "sRefAdministrativa", "sRefOperativa" };
        // se instancia conexion
        Conexion objConexion = new Conexion();
        // se crea query
        string sQuery = "select ts.refAdministrativa srefAdministrativa, ts.refOperativa srefOperativa from tSubReferencia ts where ts.idSubReferencia =" + objSolicitud.iIdSubReferencia;
        objConexion.ejecutaRecuperaObjeto(sQuery, arrAtributos, objSolicitud);
        // checa ref administrativa y operativa de la referencia
        // Se verifica existencia del pedimento en SAII
        // se instancia clase pedimento
        Pedimento objPedimento = new Pedimento();
        // se instancia variable de respuesta
        bool bRespuesta;
        // Se pasa el objeto para validar info
        bRespuesta = objPedimento.fn_ValidarInfoPedimento(objSolicitud.sRefAdministrativa, objSolicitud.sRefOperativa);
        if (bRespuesta)
        {
            // arreglo de respuesta
            string[] arrRes;
            // se obtiene monto de pedimento
            arrRes = objConexion.ejecutarConsultaRegistroSimple("select isnull(tp.tipoCambio,0) from tSubReferencia  ts " +
                                                        "inner join tPedimento tp on(tp.pedimento = ts.pedimento and tp.idAduana = ts.idAduana " +
                                                          " and tp.idPatente = tp.idPatente)  where ts.idSubReferencia = " + objSolicitud.iIdSubReferencia);

            // se checa que el tipo de cambio no sea ""
            if (arrRes[1].Equals(""))
            {
                // sino hay info de pedimento se manda mensaje de error
                objSolicitud.iResultado = 0;
                objSolicitud.sMensaje = "No hay información del pedimiento por el momento.";
            }
            else
            {
                // se asigna el monto de tipo de cambio
                objSolicitud.fTipoCambio = float.Parse(arrRes[1]);
                objSolicitud.iResultado = 1;
            }
        }
        else
        {
            // sino hay info de pedimento se manda mensaje de error
            objSolicitud.iResultado = 0;
            objSolicitud.sMensaje = "No hay información del pedimiento por el momento.";
        }

        return objSolicitud;
    }
    /// <summary>
    /// funcion para hacer cambio respecto a los Deposito en Garantia
    /// </summary>
    /// <param name="objSolicitud"></param>
    public void fn_CambioEstatusDG(SolicitudTransferencia objSolicitud)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        string[] sResOut = new string[2];
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_CambiarDepositoGarantiaST", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP               
                objConexion.agregarParametroSP("@iIdSolicitud", SqlDbType.Int, objSolicitud.iIdSolicitudTransferencia.ToString());
                objConexion.agregarParametroSP("@iIdSolicitudDemora", SqlDbType.VarChar, objSolicitud.objDepositoGarantia.iIdSolicitudDemora.ToString());
                objConexion.agregarParametroSP("@iTipoDG", SqlDbType.Int, objSolicitud.objDepositoGarantia.iTipoDG.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                if (sResOut[0] == "1")
                {
                    string sQuery = @"select idSubreferencia from tSolicitudTransferencia where idSolicitudTransferencia='"+ objSolicitud.iIdSolicitudTransferencia.ToString() + "';";
                    List<string> listid;
                    listid = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
                    Referencia objReferencia = new Referencia();
                    objReferencia.iIdSubReferencia =int.Parse(listid[1]);
                    objReferencia.fn_comparobar_solicitudes_cierreautomatico_cerrarDG(objReferencia);

                    if (objReferencia.iResultado == 1)
                    {
                        objReferencia.sEstatus = "Cerrada DG";
                        objReferencia.fn_CambiarEstatusReferencia(objReferencia);
                        if (objReferencia.iResultado == 1)
                        {
                            objSolicitud.iResultado = 1;
                            objSolicitud.sMensaje = "Se ha Cambiado con exito,la referecnia se mofico a Cerrada/DG en automatico";

                        }
                        else
                        {
                            objSolicitud.iResultado = 1;
                            objSolicitud.sMensaje = "Se ha Cambiado con exito, Exixtio un problema al cambiar el estatus de la referencia en automatico";
                        }
                        
                    }
                    else if(objReferencia.iResultado == 0)
                    {
                        objSolicitud.iResultado = 1;
                        objSolicitud.sMensaje = "Se ha Cambiado con exito";

                    }
                    else
                    {
                        objSolicitud.sMensaje = "Se ha Cambiado con exito, Error al comprobar estatus de la referencia: " + objReferencia.sMensaje;
                    }

                }
                else
                {
                    //Se retorna el mensaje de error
                    objSolicitud.iResultado = 0;
                    objSolicitud.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objSolicitud.iResultado = 0;
                objSolicitud.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Metodo para validar cada estatus del Deposito en Garantia
    /// </summary>
    /// <param name="objSolicitud"></param>
    public void fn_ValidarEstatusDG(SolicitudTransferencia objSolicitud)
    {
        //Se valida el estatus
        if (objSolicitud.objDepositoGarantia.iTipoDG == 2)
        {
            //Se valida el monto de la demora contra el DG
            if (fn_ValidarMontoDemora(objSolicitud))
            {
                //Se envia al metodo para el cliente y tipo de cambio
                if (fn_ValidarClienteTCambio(objSolicitud))
                {
                    //Se asigna resultado
                    objSolicitud.iResultado = 1;
                }
                else
                {
                    //Se asigna resultado
                    objSolicitud.iResultado = 0;
                    objSolicitud.sMensaje = "El cliente y/o el tipo de cambio de la Demora son distintos de la solicitud de Depósito de Garantía";
                }
            }
            else
            {
                //Se asigna resultado
                objSolicitud.iResultado = 0;
                objSolicitud.sMensaje = "El monto de la Demora es mayor al de la solicitud y no se permite su asignación";
            }
        }
        else
        {
            //Se envia al metodo para el cliente y tipo de cambio
            if (fn_ValidarClienteTCambio(objSolicitud))
            {
                //Se asigna resultado
                objSolicitud.iResultado = 1;
            }
            else
            {
                //Se asigna resultado
                objSolicitud.iResultado = 0;
                objSolicitud.sMensaje = "El cliente y/o el tipo de cambio de la Demora son distintos de la solicitud de Depósito de Garantía";
            }
        }
    }

    /// <summary>
    /// funcion para validar la suma de la solicitudes de demora seleccionadas
    /// </summary>
    /// <param name="objSolicitud"></param>
    public bool fn_ValidarClienteTCambio(SolicitudTransferencia objSolicitud)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery 
        string sQuery = "select CASE WHEN ((select tsolicitud.idClienteSecundario from tSolicitudTransferencia tsolicitud where tsolicitud.idSolicitudTransferencia=" + objSolicitud.objDepositoGarantia.iIdSolicitudDemora + ")=tsol.idClienteSecundario) " +
                        "THEN CASE WHEN((select tsolicitud.montoTipoCambio from tSolicitudTransferencia tsolicitud where tsolicitud.idSolicitudTransferencia = " + objSolicitud.objDepositoGarantia.iIdSolicitudDemora + ") = tsol.montoTipoCambio) " +
                        "THEN '1' ELSE '0' END " +
                        "ELSE '0' END from tSolicitudTransferencia tsol where tsol.idSolicitudTransferencia =" + objSolicitud.iIdSolicitudTransferencia;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        if (sRes[1] == "1")
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    /// <summary>
    /// Método para validar si la Demora es mayor al Deposito en Garantia
    /// </summary>
    /// <param name="objSolicitud"></param>
    public bool fn_ValidarMontoDemora(SolicitudTransferencia objSolicitud)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery 
        string sQuery = "SELECT CASE WHEN(tsol.montoTotal>(select montoTotal from tSolicitudTransferencia ts where ts.idSolicitudTransferencia=" + objSolicitud.iIdSolicitudTransferencia + ")) " +
                        "THEN '0' ELSE '1' END " +
                        "FROM tSolicitudTransferencia tsol where tsol.idSolicitudTransferencia =" + objSolicitud.objDepositoGarantia.iIdSolicitudDemora;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[1] == "1")
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    /// <summary>
    /// metodo temporal para pagar solicitud transferencia desde ION
    /// </summary>
    /// <param name="objSolicitud"></param>
    public void fn_PagarST(SolicitudTransferencia objSolicitud)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        string[] sResOut = new string[2];
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_PagarSolicitudTransTemporal", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP               
                objConexion.agregarParametroSP("@iIdSolicitud", SqlDbType.Int, objSolicitud.iIdSolicitudTransferencia.ToString());

                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objSolicitud.iResultado = 1;
                    objSolicitud.sMensaje = "Solicitud pagada con éxito";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objSolicitud.iResultado = 0;
                    objSolicitud.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objSolicitud.iResultado = 0;
                objSolicitud.sMensaje = ex.Message;
            }
        }
    }
    /// <summary>
    /// Método para obtener Monto Total de Solicitud Transferencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ObtenerMontoTotalSolicitudTransferencia(SolicitudTransferencia objSolicitud)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //se crea la consulta para el monto total de las Solicitudes de Transferencia en MXN
            string sQuery1 = " select '$' + CONVERT(VARCHAR(100), convert(money, SUM(iMontoTotalSolicitud)), 1)  from v_ListaSolicitudesTransferencia where sMoneda = 'MXN' and iIdSubreferencia = " + objSolicitud.iIdSubReferencia;
            string[] sRes1 = objConexion.ejecutarConsultaRegistroSimple(sQuery1);
            //Valida el monto de la solicitud
            if (sRes1[0] == "1")
            {
                objSolicitud.sMontoSolicitud = sRes1[1];
                if (sMontoSolicitud == "") sMontoSolicitud = "$0";
                //se crea la consulta para el monto total de las Solicitudes de Transferencia en USD
                sQuery1 = " select '$' + CONVERT(VARCHAR(100), convert(money, SUM(iMontoTotalSolicitud)), 1)  from v_ListaSolicitudesTransferencia where sMoneda = 'USD' and iIdSubreferencia = " + objSolicitud.iIdSubReferencia;
                sRes1 = objConexion.ejecutarConsultaRegistroSimple(sQuery1);
                objSolicitud.sMontoSolicitudUSD = sRes1[1];
                if (sMontoSolicitudUSD == "") sMontoSolicitudUSD = "$0";

            }
            else
            {
                //Se retorna el sResultado 
                objSolicitud.sMontoSolicitud = sRes1[1];
                objSolicitud.sMontoSolicitudUSD = "";
            }
            //Se retorna el sResultado 
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objSolicitud.iResultado = 0;
            objSolicitud.sMensaje = ex.Message;
        }
    }
    /// <summary>
    /// Método para mover la ST a saldo a favor
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_MoverSaldoFavor(SolicitudTransferencia objSolicitudTransferencia)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            string[] sResOut = new string[2];
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_GuardarSaldoFavor", 0);
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@iIdSolicitud", SqlDbType.Int, objSolicitudTransferencia.iIdSolicitudTransferencia.ToString());

                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[0] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objSolicitudTransferencia.iResultado = 1;
                        objSolicitudTransferencia.sMensaje = "Saldo a favor registrado con exito";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objSolicitudTransferencia.iResultado = 2;
                        objSolicitudTransferencia.sMensaje = sResOut[1];
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objSolicitudTransferencia.iResultado = 2;
                    objSolicitudTransferencia.sMensaje = "Error al guardar saldo a favor:" + ex.Message.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objSolicitudTransferencia.iResultado = 0;
            objSolicitudTransferencia.sMensaje = "Excepción no controlada: " + ex.Message.ToString();
        }
    }


    #region fn_ValidarFacturasIguales
    /// <summary>
    /// Método para validar que todas las facturas de solicitudes tengan el mismo tipo de moneda
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_ValidarFacturasIguales(SolicitudTransferencia objSolicitudTransferencia)
    {
        try
        {
            //Se instancia la clase
            Conexion objConexion = new Conexion();

            //Se valida el tipo de referencia
            string sQuery = "select (select (select ct.nomTipoReferencia from cTipoReferencia ct where ct.idTipoReferencia=ts.idTipoReferencia) from tSubReferencia ts where ts.idSubreferencia=tsol.idSubreferencia) from tSolicitudTransferencia tsol where idSolicitudTransferencia=" + objSolicitudTransferencia.iIdSolicitudTransferencia;
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

            if (sRes[1] != "Corresponsal")
            {

                //Se obtiene la cantidad de facturas que contiene la solicitud de transferencia
                sQuery = "select COUNT(*) from tSolicitudTransferenciaFactura where idSolicitudTransferencia=" + objSolicitudTransferencia.iIdSolicitudTransferencia
                            + "  and idFactura is not null ";
                sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                //Se obtienen la catidad de las facturas relacionadas
                sQuery = "select COUNT(*) from tSolicitudTransferenciaFactura tstf inner join tFactura tf on tstf.idfactura=tf.idfactura " +
                         "where tf.moneda='MXN' and tstf.idSolicitudTransferencia=" + objSolicitudTransferencia.iIdSolicitudTransferencia;
                string[] sRes1 = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                //Se valida que contenga facturas la solicitud
                if (sRes[1] != "0")
                {
                    //Se validad que todas las facturas tengan el mismo tipo de moneda MXN
                    if (sRes[1] == sRes1[1])
                    {
                        //Se asigna valor correcto
                        objSolicitudTransferencia.iResultado = 1;
                    }
                    //Se valida si la cantidad de solicitudes es igual a 0, significa que las facturas todas estan en moneda USD
                    else if (sRes1[1] == "0")
                    {
                        objSolicitudTransferencia.iResultado = 1;
                    }
                    else//Si no esto significa que los tipos de monedas en las facturas son diferentes
                    {
                        objSolicitudTransferencia.iResultado = 2;
                        objSolicitudTransferencia.sMensaje = "El tipo de Moneda de las facturas no es igual";
                    }
                }
            }
            else
            {
                objSolicitudTransferencia.iResultado = 1;
            }

        }
        catch (Exception ex)
        {
            objSolicitudTransferencia.sMensaje = ex.ToString();
        }
    }
    #endregion

    #region fn_ValidarFacturaSolicitud
    /// <summary>
    /// Método para validar que el tipo de moneda de la solicitud sea igual que el tipo de moneda de las facturas
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_ValidarFacturaSolicitud(SolicitudTransferencia objSolicitudTransferencia)
    {
        try
        {
            //Se instancia la clase
            Conexion objConexion = new Conexion();
            //Se obtiene la cantidad de facturas que contiene la solicitud de transferencia
            string sQuery = "select top 1 tf.moneda from tSolicitudTransferenciaFactura tst inner join tFactura tf on tst.idFactura=tf.idFactura " +
                            "where idSolicitudTransferencia=" + objSolicitudTransferencia.iIdSolicitudTransferencia;
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            //Se obtienen la catidad de las facturas relacionadas
            sQuery = "select cm.cveMoneda from tSolicitudTransferenciaFactura tstf inner join tSolicitudTransferencia tst on tstf.idSolicitudTransferencia=tst.idSolicitudTransferencia " +
                     "inner join cMoneda cm on tst.idTipoMoneda=cm.idMoneda where tstf.idSolicitudTransferencia=" + objSolicitudTransferencia.iIdSolicitudTransferencia;
            string[] sRes1 = objConexion.ejecutarConsultaRegistroSimple(sQuery);

            //Se valida que contenga facturas la solicitud
            if (sRes[1] == sRes1[1])
            {
                objSolicitudTransferencia.iResultado = 1;
            }
            else
            {
                objSolicitudTransferencia.iResultado = 2;
            }

        }
        catch (Exception ex)
        {
            objSolicitudTransferencia.sMensaje = ex.ToString();
        }
    }
    #endregion

    #region fn_ObtenerTipoCambio
    /// <summary>
    /// Método para obtener el tipo de cambio de la solicitud
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_ObtenerTipoCambio(SolicitudTransferencia objSolicitudTransferencia)
    {
        try
        {
            //Se instancia la clase
            Conexion objConexion = new Conexion();
            //Se crea arreglo con atributos
            string[] arrAtributos = { "fTotalFacturas", "fTotalSolicitud", "fTipoCambio" };
            //Se obtiene la cantidad de facturas que contiene la solicitud de transferencia
            string sQuery = "select ISNULL(SUM(tf.monto),0) AS dTotalFacturas,ISNULL(SUM(tst.montoTotal),0) AS dTotalSolicitud, ISNULL(SUM(tst.montoTipoCambio),0) AS fTipoCambio " +
                            "from tFactura tf inner join  tSolicitudTransferenciaFactura tstf on tstf.idFactura= tf.idFactura inner join tSolicitudTransferencia tst on tstf.idSolicitudTransferencia=tst.idSolicitudTransferencia " +
                            "where tstf.idSolicitudTransferencia=" + objSolicitudTransferencia.iIdSolicitudTransferencia;
            //Se ejecuta el método para obtener datos
            objConexion.ejecutaRecuperaObjeto<SolicitudTransferencia>(sQuery, arrAtributos, objSolicitudTransferencia);

            //Se obtiene el tipo de moneda de las facturas
            sQuery = "select top 1 tf.moneda from tSolicitudTransferenciaFactura tst inner join tFactura tf on tst.idFactura=tf.idFactura " +
                            "where idSolicitudTransferencia=" + objSolicitudTransferencia.iIdSolicitudTransferencia;
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            //Se obtiene el tipo de moneda de la solicitud
            sQuery = "select cm.cveMoneda from tSolicitudTransferenciaFactura tstf inner join tSolicitudTransferencia tst on tstf.idSolicitudTransferencia=tst.idSolicitudTransferencia " +
                     "inner join cMoneda cm on tst.idTipoMoneda=cm.idMoneda where tstf.idSolicitudTransferencia=" + objSolicitudTransferencia.iIdSolicitudTransferencia;
            string[] sRes1 = objConexion.ejecutarConsultaRegistroSimple(sQuery);

            ////Tipo de cambio multiplicado por los dolares
            //if (sRes[1] == "USD")
            //{
            //    objSolicitudTransferencia.fTipoCambio = objSolicitudTransferencia.fTipoCambio*objSolicitudTransferencia.fTotalFacturas;
            //}
            //else
            //{
            //    objSolicitudTransferencia.fTipoCambio = objSolicitudTransferencia.fTipoCambio * objSolicitudTransferencia.fTotalSolicitud;
            //}

            if (sRes1[1] == "MXN")
            {
                //Asignar el tipo de cambio
                objSolicitudTransferencia.fTipoCambio = objSolicitudTransferencia.fTotalSolicitud / objSolicitudTransferencia.fTotalFacturas;
            }
            else
            {
                //asignar el tipo de cambio
                objSolicitudTransferencia.fTipoCambio = objSolicitudTransferencia.fTotalFacturas / objSolicitudTransferencia.fTotalSolicitud;
            }

        }
        catch (Exception ex)
        {
            //Asignar mensaje de error
            objSolicitudTransferencia.sMensaje = ex.ToString();
            objSolicitudTransferencia.iResultado = 3;
        }
    }
    #endregion

    #region fn_LlenarTablaComprobacionTipoMoneda
    /// <summary>
    /// Metodo para obtener la tabla con el tipo de cambio de la solcitud
    /// </summary>
    /// <param name="objSolicitud"></param>
    /// <param name="objFactura"></param>
    /// <param name="fMonto"></param>
    public void fn_LlenarTablaComprobacionTipoMoneda(SolicitudTransferencia objSolicitud, Factura objFactura, float fMonto)
    {
        //inicia lista
        List<SolicitudTransferencia> lSolicitud = new List<SolicitudTransferencia>();

        //agrega un objeto null en la primer posición 
        // lSolicitud.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();

            // EMPIEZA PROCESO PARA OBTENER DATOS FINALES DE LAS FACTURAS
            //Se crea arreglo con atributos
            string[] arrAtributos = { "sSubtotalXML", "sIVAXML", "sRetencionXML", "sDescuentoXML", "sTotalXML", "sTotal" };
            //Se crea la consulta para la factura
            string sQuery = " select   CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(tf.subtotal),0)), 1)  AS sSubtotalXML," +
                             "CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(tf.iva),0)), 1) AS sIVAXML," +
                             "  CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(tf.retencion),0)), 1)  AS sRetencionXML," +
                              " CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(tf.descuento),0)), 1)  AS sDescuentoXML," +
                              " CONVERT(VARCHAR(100), convert(money,  ISNULL(SUM(tf.monto),0)), 1) AS sTotalXML," +
                               " ISNULL(SUM(tf.monto),0) AS sTotal " +
                               "from tFactura tf inner join  tSolicitudTransferenciaFactura tstf on " +
                               "tstf.idFactura= tf.idFactura where tstf.idSolicitudTransferencia= " + objSolicitud.iIdSolicitudTransferencia;
            //Se ejecuta el método para obtener datos
            objConexion.ejecutaRecuperaObjeto<Factura>(sQuery, arrAtributos, objFactura);
            //se obtiene el tipo de moneda de ST
            sQuery = "select idtipomoneda from tSolicitudTransferencia where idSolicitudTransferencia  =" + objSolicitud.iIdSolicitudTransferencia;
            // se saca el tipo moneda a la variable
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // MXN = 1 Y USD = 2
            objSolicitud.iIdTipoMoneda = int.Parse(sRes[1]);
            //se trae el total de las demas solicitudes de transferencia
            sQuery = "SELECT IsNull( SUM(tst.montoTotal), 0 )  FROM tSolicitudTransferencia tst inner join  " +
                                                                                                " (SELECT DISTINCT (idSolicitudTransferencia) as idSolicitud FROM tSolicitudTransferenciaFactura tstf " +
                                                                                                " where tstf.idFactura in (select tstf2.idFactura from tSolicitudTransferenciaFactura tstf2 where tstf2.idSolicitudTransferencia=  " + objSolicitud.iIdSolicitudTransferencia + ") ) FAV ON tst.idSolicitudTransferencia = FAV.idSolicitud " +
                        " WHERE tst.idSolicitudTransferencia <> " + objSolicitud.iIdSolicitudTransferencia + " AND tst.idTipoMoneda =" + objSolicitud.iIdTipoMoneda;
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            //Se asigna el monto de todas las solicitudes
            objSolicitud.fMontoSolicitud = float.Parse(sRes[1]);
            // se realiza operacion de monto sobrante de la factura
            objSolicitud.fMontoFactura = float.Parse(objFactura.sTotal) * fMonto;
            // se asigna el monto de las facturas
            objFactura.sMonto = String.Format(new CultureInfo("en-US"), "{0:C}", objSolicitud.fMontoFactura);
            // se asigna la suma de las otras solicitudes
            objSolicitud.sMontoOtrasSolicitud = String.Format(new CultureInfo("en-US"), "{0:C}", objSolicitud.fMontoSolicitud);
            // obtiene el total de la solicitud 
            sQuery = "SELECT IsNull(tst.montoTotal,0) " +
                       "FROM tSolicitudTransferencia tst WHERE tst.idSolicitudTransferencia =" + objSolicitud.iIdSolicitudTransferencia;
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // se asigna el monto total de la solicitud
            objSolicitud.fMontoTotal = float.Parse(sRes[1]);
            // se muestra el monto original de la solicitud
            objSolicitud.sMontoSolicitud = String.Format(new CultureInfo("en-US"), "{0:C}", objSolicitud.fMontoTotal);

            // se crea combo de soluciones

            if (Math.Round(objSolicitud.fMontoTotal - objSolicitud.fMontoFactura) < 0)
            {
                // se obtiene el saldo total de las operaciones
                objSolicitud.sMontoTotal = "-" + String.Format(new CultureInfo("en-US"), "{0:C}", ((objSolicitud.fMontoTotal - objSolicitud.fMontoFactura) * -1));
                objFactura.sContenido += "<form id='hfrmOpcionesComprobar' method='post' action=''><td style='width: 30.3%;'><div class='text-center form-group'><select id='hslcComprobacion' name='hslcComprobacion' data-width='100%' data-live-search='true' title='' class='select-comprobar' data-bv-excluded='false' data-bv-notempty='' data-bv-notempty-message='El campo  no debe estar vacío.' tabindex='-98' data-bv-field='hslcComprobacion'>" +
                           "<option value='' aria-selected='false'></option>" +
                            "<option value='1'>Notificar SUN System</option>" +
                            "<option value='2'>Crear Nueva Solicitud</option>" +
                             "<option value='3'>Asociar a otra Solicitud</option>" +
                            "</select></div></td></form>";
            }
            else if (Math.Round(objSolicitud.fMontoTotal - objSolicitud.fMontoFactura) > 0)
            {
                // se obtiene el saldo total de las operaciones
                objSolicitud.fDiferencia = objSolicitud.fMontoTotal - objSolicitud.fMontoFactura;
                objSolicitud.sMontoTotal = String.Format(new CultureInfo("en-US"), "{0:C}", (objSolicitud.fMontoTotal - objSolicitud.fMontoFactura));
                objFactura.sContenido += "<form id='hfrmOpcionesComprobar' method='post' action=''><td style='width: 30.3%;'><div class='text-center form-group'><select id='hslcComprobacion' name='hslcComprobacion' data-width='100%' data-live-search='true' title='' class='select-comprobar' data-bv-excluded='false' data-bv-notempty='' data-bv-notempty-message='El campo  no debe estar vacío.' tabindex='-98' data-bv-field='hslcComprobacion'>" +
                           "<option value='' aria-selected='false'></option>" +
                           "<option value='4'>Asociar otra factura</option>" +
                            "<option value='9'>Saldo a favor</option>" +
                           "</select></div></td></form>";
            }
            else
            {
                // se obtiene el saldo total de las operaciones
                objSolicitud.sMontoTotal = String.Format(new CultureInfo("en-US"), "{0:C}", (objSolicitud.fMontoTotal - objSolicitud.fMontoFactura));
                objFactura.sContenido += "<form id='hfrmOpcionesComprobar' method='post' action=''><td style='width: 30.3%;'><div class='text-center form-group'><select id='hslcComprobacion' name='hslcComprobacion' data-width='100%' data-live-search='true' title='' class='select-comprobar' data-bv-excluded='false' data-bv-notempty='' data-bv-notempty-message='El campo  no debe estar vacío.' tabindex='-98' data-bv-field='hslcComprobacion'>" +
                       "<option  value='5' aria-selected='true'>Saldo correcto</option>" +
                       "</select></div></td></form>";
            }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objSolicitud.iResultado = 0;
            objSolicitud.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lSolicitud[0] = objSolicitud;
        }

    }
    #endregion 

    /// <summary>
    /// Método para obtener el saldo disponible
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_ObtenerSaldoDisponible(SolicitudTransferencia objSolicitudTransferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery 
        string sQuery = "select (isnull((select TOP 1 tsf.saldoAfavor from tSaldoFavor tsf where idProveedor " +
                        "= (select tsol.idProveedor from tSolicitudTransferencia tsol where tsol.idSolicitudTransferencia = '" + objSolicitudTransferencia.iIdSolicitudTransferencia + "' ) AND " +
                        "tsf.idOficina = (select toa.idOficina from tOficinaAduana toa WHERE toa.idAduana = (select ts.idAduana  from tSolicitudTransferencia ts where ts.idSolicitudTransferencia = '" + objSolicitudTransferencia.iIdSolicitudTransferencia + "')) " +
                        "AND idTipoMoneda = (select tsol.idTipoMoneda from tSolicitudTransferencia tsol where tsol.idSolicitudTransferencia = '" + objSolicitudTransferencia.iIdSolicitudTransferencia + "') " +
                        "AND cuentaBancaria = (select tsol.noCuentaBancaria from tSolicitudTransferencia tsol where tsol.idSolicitudTransferencia = '" + objSolicitudTransferencia.iIdSolicitudTransferencia + "') " +
                        "ORDER BY Fecha DESC),0))AS fSaldoDisponible";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objSolicitudTransferencia.fSaldoDisponible = float.Parse(sRes[1]);
        objSolicitudTransferencia.iResultado = int.Parse(sRes[0]);
    }

    /// <summary>
    /// Método para obtener el saldo disponible
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_EditarSolicitud(SolicitudTransferencia objSolicitudTransferencia)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Query
            string sQuery = "update tSolicitudTransferencia set observaciones='" + objSolicitudTransferencia.sObservaciones + "' where idSolicitudTransferencia=" + objSolicitudTransferencia.iIdSolicitudTransferencia;
            sQuery += "\ninsert into tLogSolTransferencia (idSolicitudTransferencia,idInstancia,observacion,fecha,estatus,idUsuario) " +
                    "select tst.idSolicitudTransferencia,(select idInstancia from cInstancia ci where ci.nomInstancia = '" + objSolicitudTransferencia.sInstancia + "'),'Se realizo cambio manual en las observaciones', GETDATE(), ce.nomEstatusSolTransferencia,'" + objSolicitudTransferencia.iIdUsuario + "' " +
                    "FROM tSolicitudTransferencia tst inner join cEstatusSolicitudTrans ce on ce.idEstatusSolicitudTrans = tst.idEstatusSolicitudTrans  WHERE tst.idSolicitudTransferencia = '" + objSolicitudTransferencia.iIdSolicitudTransferencia + "'";
            //Se ejecuta el SP
            string sRes = objConexion.ejecutarComando(sQuery);
            if (sRes == "1")
            {
                //Se retorna el mensaje de éxito
                objSolicitudTransferencia.iResultado = 1;
                objSolicitudTransferencia.sMensaje = "Solicitud actualizada correctamente";
            }
            else
            {
                //Se retorna el mensaje de error
                objSolicitudTransferencia.iResultado = 0;
                objSolicitudTransferencia.sMensaje = sRes;
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objSolicitudTransferencia.iResultado = 0;
            objSolicitudTransferencia.sMensaje = "Excepción no controlada: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para obtener el saldo disponible
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_AsignarSaldoFavorSolicitud(SolicitudTransferencia objSolicitudTransferencia)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            string[] sResOut = new string[2];
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_AplicarSaldoFavorSolicitud", 0);
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@iIdSolicitud", SqlDbType.Int, objSolicitudTransferencia.iIdSolicitudTransferencia.ToString());
                    objConexion.agregarParametroSP("@fMontoSaldoFavor", SqlDbType.Float, objSolicitudTransferencia.fMontoSaldoFavor.ToString());

                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[0] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objSolicitudTransferencia.iResultado = 1;
                        objSolicitudTransferencia.sMensaje = "Saldo a favor registrado con exito";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objSolicitudTransferencia.iResultado = 2;
                        objSolicitudTransferencia.sMensaje = sResOut[1];
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objSolicitudTransferencia.iResultado = 2;
                    objSolicitudTransferencia.sMensaje = "Error al guardar saldo a favor:" + ex.Message.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objSolicitudTransferencia.iResultado = 0;
            objSolicitudTransferencia.sMensaje = "Excepción no controlada: " + ex.Message.ToString();
        }
    }
    /// <summary>
    /// funcion para enviar Solicitud transferencia a SUN System
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_EnviarSS(SolicitudTransferencia objSolicitudTransferencia)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            string[] sResOut = new string[2];
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_GuardarSolicitudTransferencia_ION", 0);
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@iIdSolicitud", SqlDbType.Int, objSolicitudTransferencia.iIdSolicitudTransferencia.ToString());

                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[0] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objSolicitudTransferencia.iResultado = 1;
                        objSolicitudTransferencia.sMensaje = "Enviada con exito a SUN Systems";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objSolicitudTransferencia.iResultado = 0;
                        objSolicitudTransferencia.sMensaje = sResOut[1];
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objSolicitudTransferencia.iResultado = 0;
                    objSolicitudTransferencia.sMensaje = "Error al guardar saldo a favor:" + ex.Message.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objSolicitudTransferencia.iResultado = 0;
            objSolicitudTransferencia.sMensaje = "Excepción no controlada: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para  asignar un saldo a favor a la solicitud
    /// implementando validaciones en las cantidades
    /// </summary>
    /// <param name="objSolTransferencia"></param>
    public void fn_AceptarSaldoAFavor(SolicitudTransferencia objSolTransferencia)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            string[] sResOut = new string[2];
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_AsignarSaldoAFavor", 0);
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@iIdSolTransferencia", SqlDbType.Int, objSolTransferencia.iIdSolicitudTransferencia.ToString());
                    objConexion.agregarParametroSP("@sSaldos", SqlDbType.VarChar, objSolTransferencia.saldos.ToString());

                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@iResOut");
                    if (sResOut[0] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objSolTransferencia.iResultado = 1;
                        objSolTransferencia.sMensaje = "Se asigno saldo correctamente";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objSolTransferencia.iResultado = 0;
                        objSolTransferencia.sMensaje = sResOut[1];
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objSolTransferencia.iResultado = 0;
                    objSolTransferencia.sMensaje = "Error al guardar saldo a favor:" + ex.Message.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objSolTransferencia.iResultado = 0;
            objSolTransferencia.sMensaje = "Excepción no controlada: " + ex.Message.ToString();
        }

    }

    /// <summary>
    /// Método para cambiar el estatus
    /// </summary>
    /// <param name="objSolicitud"></param>
    public void fn_CambiarEstatusSaldo(SolicitudTransferencia objSolicitud)
    {
        try
        {
            //Se instancia la clase
            Conexion objConexion = new Conexion();
            //Se crea la consulta
            string sQuery = "";
            //Se valida la opcion
            if (objSolicitud.iOpcion == 1)
            {
                sQuery += "update tSaldoFavor set idEstatusSaldoFavor=2 where idSaldoFavor=" + objSolicitud.iIdSaldoFavor;
            }
            else
            {
                sQuery += "update tSaldoFavor set idEstatusSaldoFavor=1 where idSaldoFavor=" + objSolicitud.iIdSaldoFavor;
            }
            //Se ejecuta la consulta
            string sResOut = objConexion.ejecutarComando(sQuery);
            if (sResOut == "1")
            {
                if (iOpcion == 1)
                {
                    objSolicitud.iResultado = 1;
                    objSolicitud.sMensaje = "El Saldo a Favor se cerró correctamente";
                }
                else
                {
                    objSolicitud.iResultado = 1;
                    objSolicitud.sMensaje = "El Saldo a Favor se abrió correctamente";
                }
            }
            else
            {
                objSolicitud.iResultado = 2;
                objSolicitud.sMensaje = "Ocurrió un error al modificar el saldo";
            }
        }
        catch (Exception ex)
        {
            objSolicitud.iResultado = 2;
            objSolicitud.sMensaje = "Ocurrió un error al modificar el saldo, favor de intentar nuevamente";
        }


    }

    /// <summary>
    /// Método para guardar el desgloce de los datos que s enviaran a Sun System
    /// </summary>
    /// <param name="arrDatosCO"></param>
    /// <param name="sIdSolicitud"></param>
    /// <param name="sIdUsuario"></param>
    /// <returns></returns>
    public Resultado fn_GuardarCargoOperativo(List<string[]> arrDatosCO, int iIdSolicitud, int iIdUsuario, string sAdjuadicable, string sAutoriza)
    {
        //Se instancia la clase
        Resultado objResultado = new Resultado();
        Conexion objConexion = new Conexion();
        //Variable para concatenar datos
        string sDesglose = "";
        //Variable de porcentaje
        float fPorcentaje;

        //Se inicializa 
        try
        {
            //Se agregan los registros a la tabla
            foreach (string[] sValor in arrDatosCO)
            {
                //Se asigna el porcentaje
                fPorcentaje = float.Parse(sValor[2])/100;
                //Se concatenea el desgloce en una variable
                sDesglose += sValor[1]+"|"+fPorcentaje.ToString()+",";
            }
            //Se quita la ultima coma
            sDesglose = sDesglose.Substring(0, sDesglose.Length - 1);

            //Se verifica que exista en procedure
            string sRes = objConexion.generarSP("pa_GuardarCargoOperativo", 0);
            if (sRes == "1")
            {
                //Se pasan los parametros
                objConexion.agregarParametroSP("@sAdjudicable", SqlDbType.VarChar, sAdjuadicable);
                objConexion.agregarParametroSP("@sAutoriza", SqlDbType.VarChar, sAutoriza);
                objConexion.agregarParametroSP("@iIdUsuario", SqlDbType.Int, iIdUsuario.ToString());
                objConexion.agregarParametroSP("@iIdSolicitud", SqlDbType.Int, iIdSolicitud.ToString());
                objConexion.agregarParametroSP("@sDesglose", SqlDbType.VarChar, sDesglose);
                string[] sResOut = objConexion.ejecutarProcOUTPUT_STRING("sResOut");
                if (sResOut[0] == "1")
                {
                    if (sResOut[1] == "1")
                    {
                        objResultado.iResultado = 1;
                        objResultado.sMensaje = "Cargo Operativo registrado correctamente";
                    }
                    else
                    {
                        objResultado.iResultado = 0;
                        objResultado.sMensaje = "Ocurrió un error, al guardar el cargo operativo, "+sResOut[1];
                    }
                }
                else
                {
                    objResultado.iResultado = 0;
                    objResultado.sMensaje = "Ocurrió un error, favor de comunicarse con el administrador, "+sResOut[1];
                }
            }
            else
            {
                objResultado.iResultado = 0;
                objResultado.sMensaje = "Ocurrió un error, favor de comunicarse con el administrador";
            }

        }
        catch
        {
            objResultado.iResultado = 0;
            objResultado.sMensaje = "Ocurrió un error, favor de comunicarse con el administrador";
        }
        //Se devuelve el resultado
        return objResultado;
    }

    /// <summary>
    /// Método para realizar el cambio de estatus con la opcion selecccionada
    /// </summary>
    /// <param name="iIdSaldoFavor"></param>
    /// <param name="sOpcion"></param>
    /// <param name=""></param>
    /// <param name="sIdUsuario"></param>
    /// <returns></returns>
    public Resultado fn_CambiarEstatusOpcion(int iIdSaldoFavor, string sOpcion,int sIdUsuario)
    {
        //Se instancia la clase
        Resultado objResultado = new Resultado();
        Conexion objConexion = new Conexion();
        //Se crea la query
        string sQuery = "";
        //Se crea mensaje
        string sMensaje = "";

        //Se valida la opcion
        switch (sOpcion)
        {
            case "opAbrirSF":
                sQuery = "update tSaldoFavor set idEstatusSaldoFavor=1 where idSaldoFavor="+iIdSaldoFavor;
                sMensaje = "Se abrió correctamente el Saldo a Favor";
                break;
            case "opCerrarSF":
                sQuery = "update tSaldoFavor set idEstatusSaldoFavor=2 where idSaldoFavor=" + iIdSaldoFavor;
                sMensaje = "Se cerró correctamente el Saldo a Favor";
                break;
            case "opRecuperarSF":
                sQuery = "update tSaldoFavor set idEstatusSaldoFavor=4,fechaRecuperado=GETDATE() where idSaldoFavor=" + iIdSaldoFavor;
                sMensaje = "Se marcó como Recuperado el Saldo a Favor de forma exitosa";
                break;
            case "opEliminarSF":
                sQuery = @"update tSaldoFavor set idEstatusSaldoFavor=5,Documento=Documento+'-C' where idSaldoFavor="+ iIdSaldoFavor + @"
                        update tSolicitudTransferencia set idEstatusSolicitudTrans = 3
                        where idSolicitudTransferencia = (select idSolicitudTransferencia from tSaldoFavor where idSaldoFavor = "+ iIdSaldoFavor + ")";
                sMensaje = "Se cambió la solicitud como pagada y se eliminó el Saldo a Favor";
                break;
        }

        //Se ejecuta la consulta
        string sRes = objConexion.ejecutarComando(sQuery);
        //Se valida si todo fue correcto
        if (sRes.Equals("1")){
            //Se asigna true
            objResultado.iResultado = 1;
        }
        else
        {
            //Se asigna error y false
            objResultado.iResultado = 0;
            sMensaje = "Ocurrió Un error innesperado, favor de contactarse con el administrador";
        }
        //Se asiggna el mensaje para el resultado
        objResultado.sMensaje = sMensaje;
        //Se devuelve el resultado
        return objResultado;
    }

    /// <summary>
    /// Método para guardar el log del cambio del saldo
    /// </summary>
    /// <param name="iIdSaldoFavor"></param>
    /// <param name="iIdUsuario"></param>
    /// <param name="sObservacion"></param>
    public void fn_GuardarLogCambio(int iIdSaldoFavor,int iIdUsuario,string sObservacion)
    {
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        //Se crea la consulta
        string sQuery = @"insert into tLogSaldoFavor(fecha,documento,abono,cargo,descripcion,idSaldoFavor,idUsuario)
                        values(GETDATE(), (select Documento from tSaldoFavor where idSaldoFavor = "+ iIdSaldoFavor + @"),0,0,
                        '"+sObservacion+"',"+ iIdSaldoFavor + ","+ iIdUsuario + ")";
        //Se ejecuta la consulta
        string sRes = objConexion.ejecutarComando(sQuery);
    }
    
}