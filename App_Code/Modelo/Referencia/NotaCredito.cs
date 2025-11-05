using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de NotaCredito
/// </summary>
public class NotaCredito
{

    public string sRuta { set; get; }
    List<string> lstColumnasExcel = new List<string>();
    public string sCliente { get; set; }
    public int iDirigidoA { get; set; }
    public string sRfcCliente { get; set; }
    public string sProveedor { get; set; }
    public string sRfcProveedor { get; set; }
    public string sMonto { get; set; }

    public int iIdNotaCredito { get; set; }
    public string sIdNotaCredito { get; set; }
    public string sIdSubReferencia { get; set; }
    public int iIdSubReferencia { get; set; }

    public string sRefOperativa { get; set; }
    public string sEstatusNotaCredito { get; set; }
    public string sRefAdministrativa { set; get; }
    public string sCadenaXml { get; set; }
    public string sMotivo { get; set; }
    public string sNomArchivoXml { get; set; }
    public string sNomArchivoPdf { get; set; }
    public string sCarpeta { get; set; }
    public string sCarpetaCont { get; set; }
    public int iIdCarga { get; set; }
    public int iType { get; set; }
    public string sMensajeArchivo { get; set; }
    public string sMensajeNotaCredito { get; set; }
    public string sMensajeCliente { get; set; }
    public string sMensajeProveedor { get; set; }
    public int iResultadoArchivo { get; set; }
    public int iResultadoNotaCredito { get; set; }
    public int iResultadoCliente { get; set; }
    public int iResultadoProveedor { get; set; }
    public string sMensajeArchivoHtml { get; set; }
    public string sMensajeClienteHtml { get; set; }
    public string sMensajeProveedorHtml { get; set; }
    public string sMensajeNotaCreditoHtml { get; set; }
    public int iResultadoInsertNotaCredito { get; set; }
    // variables para XML nota Credito
    public string sUuid { get; set; }
    public string sSerie { get; set; }
    public string sFolio { get; set; }
    public string sFechaNotaCredito { get; set; }
    public string sFechaEntrada { get; set; }
    public int iTipoPago { get; set; }
    public string sTipoPago { get; set; }
    public string sNoCertificado { get; set; }
    public float fSubtotal { get; set; }
    public string sMoneda { get; set; }
    public float fTipoCambioXML { get; set; }
    public float fMonto { get; set; }
    public float fMontoNotaCredito { get; set; }
    public decimal dMontoProrrateo { get; set; }
   
    public string sTipoComprobante { get; set; }
    public string sMetodoPago { get; set; }
    public string sLugarExpedicion { get; set; }
    public float fIva { get; set; }
    public float fRetencion { get; set; }
    public float fTasa { get; set; }
    public Proveedor cProveedor { get; set; }
    public Cliente cCliente { get; set; }
    public string sTipoRelacion { get; set; }
    public List<DocumentoRelacionado> lstDocumento { get; set; }

    public string sIVAXML { get; set; }
    public string sSubtotalXML { get; set; }
    public string sTotalXML { get; set; }
    public string sRetencionXML { get; set; }
    public List<Concepto> lstConcepto { get; set; }
    public Concepto oConcepto { get; set; }
    //atributos para cargas masivamente en base de datos
    public DataTable dt_NotaCreditoXml;
    public DataTable dt_ConceptoXml;
    public DataTable dt_ArchivosNotaCredito;
    private int iArchivoS3;

    //Variables generales
    public int iResultado { get; set; }
    public string sMensaje { get; set; }
    public string sContenido { get; set; }
    public int iIdUsuario { get; set; }

    //variable para enviar a SUN
    public float fTipoCambio { get; set; }
    public string sPeriodo { get; set; }
    //paulin nuevas variables
    public int iResultadoFacturas { get; set; }
    public string sMensajeFacturas { get; set; }
    public string sMensajeFacturasHtml { get; set; }
    public string sRutaXML { get; set; }
    public string sRutaPDF { get; set; }
    public string sNoNotaCredito { get; set; }
    public int iNotaCreditoA { get; set; }
    //nuevo para carga masiva
    public string sTablaValidacion { get; set; }
    public int iResultadoDialog { get; set; }

    public int iIdCliente { get; set; }
    public string arrIdFactura { get; set; }
    public int iIdProveedor { get; set; }
    public int iTotal { get; set; }
    public int iIdServicio { get; set; }

    //Carga de S3
    public string sRutaPDFS3 { get; set; }
    public string sRutaXMLS3 { get; set; }



    public NotaCredito()
    {
    }
    /// <summary>
    /// Método para Generar reporte de NotaCreditos
    /// </summary>
    /// <param name="objNotaCredito"></param>
    public void fn_GeneraReporteNotaCredito(NotaCredito objNotaCredito, bool bDemo)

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
            string sRutaArchivoError = HttpContext.Current.Server.MapPath("../../Documentos/GastosPropios/Reportes/ReporteDetalleNotaCreditos" + sFecha + ".xlsx");
            ExcelPackage objReporteExcel = new ExcelPackage(new FileInfo(sRutaArchivoError));
            var objHojaReporte = objReporteExcel.Workbook.Worksheets.Add("Reporte");
            this.sRuta = "../../Documentos/GastosPropios/Reportes/ReporteDetalleNotaCreditos" + sFecha + ".xlsx";

            // Se llena lista con columnas para excel.
            lstColumnasExcel.Add("UUID");
            lstColumnasExcel.Add("Folio");
            lstColumnasExcel.Add("Cliente");
            lstColumnasExcel.Add("Proveedor");
            lstColumnasExcel.Add("Fecha nota credito");
            lstColumnasExcel.Add("Tipo pago");
            lstColumnasExcel.Add("Monto");
            //lstColumnasExcel.Add("Referencia administrativa");
            //lstColumnasExcel.Add("Referencia operativa");
            lstColumnasExcel.Add("Estatus");
            lstColumnasExcel.Add("Fecha entrada");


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
            if (!objNotaCredito.sUuid.Equals("") && objNotaCredito.sUuid != null) sCadena += "AND UUID LIKE ('%" + this.sUuid + "%') ";
            if (!objNotaCredito.sFolio.Equals("") && objNotaCredito.sFolio != null) sCadena += "AND  folio LIKE ('%" + this.sFolio + "%') ";
            if (!objNotaCredito.sCliente.Equals("") && objNotaCredito.sCliente != null) sCadena += "AND idCliente in  (SELECT tc.idCliente FROM tCliente tc WHERE nomCliente LIKE '%" + this.sCliente + "%') ";
            if (!objNotaCredito.sProveedor.Equals("") && objNotaCredito.sProveedor != null) sCadena += "AND idProveedor in  (SELECT tp.idProveedor FROM tProveedor tp WHERE nomProveedor LIKE '%" + this.sProveedor + "%') ";
            if (!objNotaCredito.sFechaNotaCredito.Equals("") && objNotaCredito.sFechaNotaCredito != null) sCadena += "AND  FechaNotaCredito LIKE ('%" + this.sFechaNotaCredito + "%') ";
            if (!objNotaCredito.sTipoPago.Equals("") && objNotaCredito.sTipoPago != null) sCadena += "AND idTipoPago in (SELECT ct.idTipoPago FROM cTipoPago ct  WHERE conceptoTipoPago LIKE '%" + this.sTipoPago + "%') ";
            if (!objNotaCredito.sMonto.Equals("") && objNotaCredito.sMonto != null) sCadena += "AND monto LIKE ('%" + this.sMonto + "%') ";
            //if (!objNotaCredito.sRefAdministrativa.Equals("") && objNotaCredito.sRefAdministrativa != null) sCadena += "AND  idSubReferencia in  (SELECT tsubr.idSubReferencia FROM tSubReferencia tsubr WHERE refAdministrativa LIKE '%" + this.sRefAdministrativa + "%') ";
            if (!objNotaCredito.sEstatusNotaCredito.Equals("") && objNotaCredito.sEstatusNotaCredito != null) sCadena += "AND  idEstatusNotaCredito in (SELECT ce.idEstatusNotaCredito FROM cEstatusNotaCredito ce WHERE nomEstatusNotaCredito LIKE '%" + this.sEstatusNotaCredito + "%') ";
            if (!objNotaCredito.sFechaEntrada.Equals("") && objNotaCredito.sFechaEntrada != null) sCadena += "AND  ( idNotaCredito in (select idNotaCredito from tLogNotaCredito where CONVERT(VARCHAR(10),fecha,103) LIKE '%" + this.sFechaEntrada + "%' ) or idCarga in (SELECT idCarga FROM tCarga tc WHERE CONVERT(VARCHAR(10),tc.fechaCarga,103) LIKE '%" + this.sFechaEntrada + "%') ) ";
            //if (!objNotaCredito.sIdSubReferencia.Equals("") && objNotaCredito.sIdSubReferencia != null) sCadena += "AND  idSubReferencia = " + this.sIdSubReferencia;
           
            if(bDemo)
            {



                //// Consulta a vista con el listado de órdenes de compra, dependiendo de id Oficina.
                ///

             
                //// Consulta a vista con el listado de órdenes de compra, dependiendo de id Oficina.
                sQuery = "SELECT DISTINCT tf.UUID  AS sUuid, " +
                          "tf.Folio AS sFolio, " +
                           "(SELECT tc.nomCliente FROM tCliente tc WHERE tc.idCliente=tf.idCliente) AS sCliente, " +
                            "(SELECT tp.nomProveedor FROM tProveedor tp WHERE tp.idProveedor=tf.idProveedor) AS sProveedor, " +
                            "CONVERT(VARCHAR(10),tf.fechaNotaCredito,103) AS sFechaNotaCredito, " +
                            "(SELECT ct.conceptoTipoPago FROM cTipoPago ct WHERE ct.idTipoPago=tf.idTipoPago) AS sTipoPago, " +
                            "CASE WHEN tf.Monto is not null THEN '$' + CONVERT(VArCHAR(50),tf.Monto) ELSE CONVERT(VArCHAR(50),tf.Monto) END AS sMonto, " +
                            //"(SELECT tsubr.refAdministrativa FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia=tf.idSubReferencia) AS sReferenciaAdministrativa, " +
                            //"(SELECT tsubr.refOperativa FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia=tf.idSubReferencia) AS sReferenciaOperativa, " +
                            "(SELECT ce.nomEstatusNotaCredito FROM cEstatusNotaCredito ce WHERE ce.idEstatusNotaCredito=tf.idEstatusNotaCredito) AS sEstatus, " +
                            " case when tf.UUID = tf.folio " +
                            " then (select CONVERT(VARCHAR(10),tlF.fecha,103) from tLogNotaCredito  tlF where tlF.idNotaCredito = tf.idNotaCredito and tlF.observacion = 'NotaCredito ingresada') " +
                            " else (SELECT CONVERT(VARCHAR(10),tcarga.fechaCarga,103) FROM tCarga tcarga WHERE tcarga.idCarga=tf.idCarga) end AS sFechaEntrada " +
                            " FROM tNotaCredito tf INNER JOIN tNotaCreditoFactura tncf ON tf.idNotaCredito=tncf.idNotaCredito " +
                            " INNER JOIN tFactura tnc ON tnc.idFactura=tncf.idFactura" +
                            " WHERE tf.idEstatusNotaCredito not in (select idEstatusNotaCredito from cEstatusNotaCredito where nomEstatusNotaCredito = 'Cancelada') " + sCadena;


                


                // Coloca datos de consulta en Datatable
                objDatos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
            }else{
            
               
                sQuery = "SELECT DISTINCT tf.UUID sUuid," +
                        "tf.Folio  sFolio," +
                        "tc.nomCliente  sCliente, " +
                        "tp.nomProveedor sProveedor, " +
                        "CONVERT(VARCHAR(10), tf.fechaNotaCredito, 103) sFechaNotaCredito," +
                        "tf.conceptoTipoPago sTipoPago, " +
                        "CASE WHEN tf.Monto is not null THEN '$' + CONVERT(VArCHAR(50), tf.Monto)" +
                        "ELSE CONVERT(VArCHAR(50),tf.Monto) END sMonto, " +
                         //"(SELECT tsubr.refAdministrativa FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia = tf.idSubReferencia) sReferenciaAdministrativa,"+
                         //"(SELECT tsubr.refOperativa FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia = tf.idSubReferencia)  sReferenciaOperativa,"+
                         "tf.nomEstatusNotaCredito sEstatus," +
                          " case when tf.UUID = tf.folio" +
                          " then (SELECT CONVERT(VARCHAR(10), tlF.fecha, 103) from tLogNotaCredito tlF where tlF.idNotaCredito = tf.idNotaCredito and tlF.observacion = 'NotaCredito ingresada') " +
                           " else (SELECT CONVERT(VARCHAR(10), tcarga.fechaCarga, 103) FROM tCarga tcarga WHERE tcarga.idCarga = tf.idCarga ) end sFechaEntrada " +
                           " FROM tNotaCredito tf " +
                          " LEFT JOIN tNotaCreditoFactura tncf ON tf.idNotaCredito = tncf.idNotaCredito " +
                           " LEFT JOIN tFactura tnc ON tnc.idFactura = tncf.idFactura" +
                           " LEFT JOIN tCliente tc ON tf.idCliente = tc.idCliente" +
                           " LEFT JOIN tProveedor tp ON tf.idProveedor = tp.idProveedor" +
                            " WHERE tf.nomEstatusNotaCredito <> 'Cancelada' " + sCadena;

                Conexion_Consulta objConexion_Consulta = new Conexion_Consulta();
                objDatos = objConexion_Consulta.ejecutarConsultaRegistroMultiplesData(sQuery);

            }
            // Se obtiene el número de filas que contiene el datable
            numFilas = objDatos.Rows.Count;
            // Llena excel con la información de la vista.
            if (numFilas != 0)
            {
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
            else
            {
                this.iResultado = 3;
                this.sMensaje = "No se ha podido generar el Reporte.";
            }
        }
        catch (Exception ex)
        {
            this.iResultado = 0;
            this.sMensaje = ex.Message;
        }
    }
    public void fn_GuardarNotaCreditoXML(NotaCredito objNotaCredito, ArchivoXML objArchivoXML, int iIdUsuario, int iType, string sCorreo)
    {
        // Estos dayos se deben pasar a objArchivoXML cuando se llame
        #region
        objNotaCredito.sCarpetaCont = objArchivoXML.sCarpetaCont;
        objNotaCredito.sCarpeta = objArchivoXML.sCarpeta;
        objNotaCredito.sNomArchivoXml = objArchivoXML.sNomArchivoXml;
        objNotaCredito.sNomArchivoPdf = objArchivoXML.sNomArchivoPdf;
        //objNotaCredito.iIdSubReferencia = idSubReferencia;
        #endregion
        //valida que la nota credito tenga xml y pedf
        objArchivoXML.fn_ValidaNombreArchivo(objArchivoXML);
        objArchivoXML.iResultadoArchivo = objArchivoXML.iResultado;
        //si la nota credito tiene xml y pdf
        if (objArchivoXML.iResultado == 1)
        {
            //lee el archivo xml
            objArchivoXML.fn_LeerXML<NotaCredito>(3, objArchivoXML, objNotaCredito);
            objNotaCredito.iResultadoArchivo = objArchivoXML.iResultado;
            //valida que la lectura del archivo xml ser realice correctamente
            if (objArchivoXML.iResultado == 1)
            {
                // se asignan los impuestos en el atributo correspondiente
                for (int i = 0; i < lstConcepto.Count; i++)
                {
                    for (int j = 0; j < lstConcepto[i].lstImpuesto.Count; j++)
                    {
                        // se pasan datos de retencion a onjeto de concepto
                        for (int k = 0; k < lstConcepto[i].lstImpuesto[j].lstRetencion.Count; k++)
                        {
                            if (lstConcepto[i].lstImpuesto[j].lstRetencion[k].sImpuestoRetencion == "002")
                            {
                                lstConcepto[i].fTasaOCuotaRetencion = lstConcepto[i].lstImpuesto[j].lstRetencion[k].fTasaOCuotaRetencion;
                                lstConcepto[i].fImporteRetencion = lstConcepto[i].lstImpuesto[j].lstRetencion[k].fImporteRetencion;
                            }
                        }
                        // se pasan datos de traslado a objeto de concepto
                        for (int k = 0; k < lstConcepto[i].lstImpuesto[j].lstTraslado.Count; k++)
                        {
                            lstConcepto[i].fTasaOCuotaTraslado = lstConcepto[i].lstImpuesto[j].lstTraslado[k].fTasaOCuotaTraslado;
                            lstConcepto[i].fImporteTraslado = lstConcepto[i].lstImpuesto[j].lstTraslado[k].fImporteTraslado;
                        }
                    }
                }
                this.sMensajeNotaCredito = "";
                //valida que la nota credito no este guardada en base de datos
                this.fn_ValidaNotaCredito(objNotaCredito); // estos es aqui en notaCredito
                this.iResultadoNotaCredito = objNotaCredito.iResultado;
                this.sMensajeNotaCredito = objNotaCredito.sMensaje;
                ////si la nota credito ya esta guardada no se vuelve a guardar
                //-------------------------------


                if (objNotaCredito.iResultado == 1)
                {
                    //Valida que las facturas relacionadas a la nota de credito se encuentren cargadas en el sistema
                    //objNotaCredito.fn_ValidaFacturasCargadas(objNotaCredito);
                    objNotaCredito.iResultadoFacturas = 1;//objNotaCredito.iResultado;
                    objNotaCredito.sMensajeFacturas = objNotaCredito.sMensaje;


                    //-------------------------
                    if (objNotaCredito.iResultado == 1)
                    {
                        //    //valida que cliente  exista en base de datos
                        objNotaCredito.fn_ValidaCliente(objNotaCredito);
                        // SE ASIGNA EL MENSAJE DE LO QUE PASO CON EL CLIENTE
                        objNotaCredito.sMensajeCliente = objNotaCredito.sMensaje;
                        objNotaCredito.iResultadoCliente = objNotaCredito.iResultado;
                        // verifica cliente valido
                        if (objNotaCredito.iResultado == 1)
                        {
                            //valida que el proveedor se encuentre en sistema
                            objNotaCredito.fn_ValidaProveedor(objNotaCredito);
                            // SE ASIGNA EL MENSAJE DE LO QUE PASO CON PROVEEDOR
                            objNotaCredito.sMensajeProveedor = objNotaCredito.sMensaje;
                            objNotaCredito.iResultadoProveedor = objNotaCredito.iResultado;
                            //verifica proveedor valido
                            if (objNotaCredito.iResultado == 1)
                            {
                                //Se crea una variable
                                string sDetalle = "";
                                //Se verifica si el remitente tiene información
                                if (objArchivoXML.sRemitente != null && objArchivoXML.sRemitente != "")
                                {
                                    //Si tiene, se pasa esa información al detalle
                                    //Remitente del correo electronico
                                    sDetalle = objArchivoXML.sRemitente.ToString();
                                }
                                else if (sCorreo != null && sCorreo != "")
                                {
                                    //Sí no tiene, se le asigna el correo que se obtubo en la carga por sistema
                                    //Correo del usuario
                                    sDetalle = sCorreo;
                                }
                                else
                                {
                                    //En caso de no caer en los casos anteriores se entiende que la nota credito se envia por web service
                                    sDetalle = "Web Service";
                                }
                                //Método para crear log de carga                          
                                objNotaCredito.fn_CrearLogCarga(objNotaCredito, iIdUsuario, sDetalle);
                                //Se cargan las nota creditos a una tabla para la carga masiva
                                objNotaCredito.fn_CargaXmlATabla(objNotaCredito, objNotaCredito.iIdCarga);
                                //si no existe error al cargar la tabla
                                if (objNotaCredito.iResultado == 1)
                                {
                                    //se asigna el tipo de carga
                                    objNotaCredito.iType = iType;
                                    //guarda la fatura extraida del xml
                                    objNotaCredito.fn_GuardarNotaCredito(objNotaCredito, iIdUsuario);

                                    //si la nota credito se guarda correctamente
                                    if (objNotaCredito.iResultado == 1)
                                    {
                                        //Obtiene el id nota credito
                                        objNotaCredito.fn_ObtenerIdNotaCredito(objNotaCredito);
                                    }
                                    else
                                    {
                                        //guardamos en el log error en base de datos al intentar
                                        objNotaCredito.sMensajeNotaCredito = objNotaCredito.sMensaje;
                                        objNotaCredito.fn_CargarTablaLog(objNotaCredito);
                                        objNotaCredito.fn_GuardarNotaCreditoLog(objNotaCredito, objNotaCredito.sMensaje);
                                    }
                                }
                                else
                                {
                                    //guardamos en el log error no controlado al cargar la tabla
                                    objNotaCredito.fn_CargarTablaLog(objNotaCredito);
                                    objNotaCredito.fn_GuardarNotaCreditoLog(objNotaCredito, objNotaCredito.sMensaje);
                                }
                            }
                            else
                            {
                                //guardamos en el log error por el proveedor
                                objNotaCredito.fn_CargarTablaLog(objNotaCredito);
                                objNotaCredito.fn_GuardarNotaCreditoLog(objNotaCredito, objNotaCredito.sMensaje);
                            }
                        }
                        else
                        {
                            //guardamos en el log error por el cliente
                            objNotaCredito.fn_CargarTablaLog(objNotaCredito);
                            objNotaCredito.fn_GuardarNotaCreditoLog(objNotaCredito, objNotaCredito.sMensaje);
                        }
                    }
                }
            }
            else
            {
                //mensaje de validación cliente
                objNotaCredito.sMensajeArchivo = objNotaCredito.sMensaje;
                objNotaCredito.iResultadoArchivo = iResultado;
                //guardamos en el log error no controlado al cargar la tabla
                objNotaCredito.fn_CargarTablaLog(objNotaCredito);
                objNotaCredito.fn_GuardarNotaCreditoLog(objNotaCredito, objNotaCredito.sMensaje);
            }
        }
        else
        {
            //mensaje de validación cliente
            //objNotaCreditoXML.sMensajeArchivo = objNotaCreditoXML.sMensaje;
            ////guardamos en el log error por nombre de los archivos
            objNotaCredito.fn_CargarTablaLog(objNotaCredito);
            objNotaCredito.fn_GuardarNotaCreditoLog(objNotaCredito, objNotaCredito.sMensaje);
        }
    }
    /// <summary>
    /// Método que valida que la Nota credito no este guardada en base de datos
    /// </summary>
    /// <param name="objNotaCredito"></param>
    public void fn_ValidaNotaCredito(NotaCredito objNotaCredito)
    {
        try
        {
            //buscamos en base si la nota credito ya esta cargada
            fn_ObtenerIdNotaCredito(objNotaCredito);
            //valida información de la nota credito
            if (objNotaCredito.iResultado == 1)
            {
                //valida si ya existe una nota credito
                if (objNotaCredito.sIdNotaCredito != "" && objNotaCredito.sIdNotaCredito != null)
                {
                    //no se puede cargar esta nota credito porque ya esta guardada
                    objNotaCredito.iResultado = 0;
                    objNotaCredito.sMensaje = "La nota credito: " + objNotaCredito.sUuid + " ya se encuentra guardada.";
                }
                else
                {
                    //la nota credito aún no se ha guardado
                    objNotaCredito.iResultado = 1;
                    objNotaCredito.sMensaje = "La nota credito: " + objNotaCredito.sUuid + " no se encuentra guardada.";
                }
            }
        }
        catch (Exception ex)
        {
            //ocurrió una excepcion al validar si la nota credito existe
            objNotaCredito.iResultado = 0;
            objNotaCredito.sMensaje = "Excepción al validar la nota credito: " + ex.Message.ToString();
        }
    }
    /// <summary>
    /// Método para consultar id Nota Credito
    /// </summary>
    /// <param name="objNotaCredito"></param>
    public void fn_ObtenerIdNotaCredito(NotaCredito objNotaCredito)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Consulta
            string SQuery = "select idNotaCredito from tNotaCredito where UUID in ('" + objNotaCredito.sUuid + "')";
            //Se verifica existencia del SP
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(SQuery);
            //valida consulta correcta
            if (sRes[0] == "1")
            {
                //clase de seguridad
                Security secIdNotaCredito = new Security(sRes[1]);
                //asigna id encriptado
                objNotaCredito.sIdNotaCredito = secIdNotaCredito.Encriptar();
                //mensaje de correcto
                objNotaCredito.iResultado = 1;
                objNotaCredito.sMensaje = "Nota Credito consultada correctamente";
            }
            else
            {
                //mensaje de erro
                objNotaCredito.iResultado = 0;
                objNotaCredito.sMensaje = "Error al consultar nota credito: " + sRes[0].ToString();
            }
        }
        catch (Exception ex)
        {
            //mensaje de error
            objNotaCredito.iResultado = 0;
            objNotaCredito.sMensaje = "Exception al consultar nota credito: " + ex.Message.ToString();
        }
    }
    /// <summary>
    /// Método para validar que el proveedor de la nota credito sea correcto
    /// </summary>
    /// <param name="objNotaCredito"></param>
    public void fn_ValidaProveedor(NotaCredito objNotaCredito)
    {
        try
        {
            Conexion objConexion = new Conexion();
            string sQuery = "select rfc from tproveedor where rfc = '" + (objNotaCredito.cProveedor.sRfc != null ? objNotaCredito.cProveedor.sRfc : "") + "'";
            string sProveedor = objConexion.ejecutarConsultaRegistroSimple(sQuery)[1];
            //valida que exista el cliente
            if (sProveedor != null && sProveedor != "")
            {
                //mensaje correcto
                objNotaCredito.iResultado = 1;
                objNotaCredito.sMensaje = "Proveedor: " + objNotaCredito.cProveedor.sNomProveedor + " - RFC: " + objNotaCredito.cProveedor.sRfc + "";
            }
            else
            {
                //mensaje de error
                objNotaCredito.iResultado = 0;
                objNotaCredito.sMensaje = "El proveedor: " + objNotaCredito.cProveedor.sNomProveedor + " no existe en sistema.";
            }
        }
        catch (Exception ex)
        {
            //mensaje de error
            objNotaCredito.iResultado = 0;
            objNotaCredito.sMensaje = "Excepción al validar proveedor: " + ex.Message;
        }
    }
    /// <summary>
    /// Método para validar que el cliente de la Nota credito sea correcto
    /// </summary>
    /// <param name="objNotaCredito"></param>
    public void fn_ValidaCliente(NotaCredito objNotaCredito)
    {
        try
        {
            Conexion objConexion = new Conexion();
            string sQuery = "select rfc from tCliente where rfc = '" + (objNotaCredito.cCliente.sRfc != null ? objNotaCredito.cCliente.sRfc : "") + "'";
            string sCliente = objConexion.ejecutarConsultaRegistroSimple(sQuery)[1];
            //valida que exista el cliente
            if (sCliente != null && sCliente != "")
            {
                // valida si la nota tiene Subreferencia
                if (iIdSubReferencia != 0 && iIdSubReferencia != null)
                {
                    // SE CHECA SI EL CLIENTE DE LA SUBREFERENCIA COINCIDE CON EL DE LA NOTA CREDITO 
                    sQuery = "select COUNT(*) from tSubReferencia tsub" +
                                " join tCliente tc on tsub.idClienteOperativo =  tc.idCliente" +
                                " where tsub.idSubReferencia = " + iIdSubReferencia + " AND tc.rfc = '" + sCliente + "'";
                    string iRes = objConexion.ejecutarConsultaRegistroSimple(sQuery)[1];
                    // existe la relacion
                    if (iRes == "1")
                    {
                        //mensaje correcto
                        objNotaCredito.iResultado = 1;
                        objNotaCredito.sMensaje = "Cliente: " + objNotaCredito.cCliente.sNomCliente + " - RFC: " + objNotaCredito.cCliente.sRfc + "";
                    }
                    else
                    {
                        //mensaje de error
                        objNotaCredito.iResultado = 0;
                        objNotaCredito.sMensaje = "El Cliente: " + objNotaCredito.cCliente.sNomCliente + " no coincide con el de la Nota de credito.";
                    }
                }
                else
                {
                    //mensaje correcto
                    objNotaCredito.iResultado = 1;
                    objNotaCredito.sMensaje = "Cliente: " + objNotaCredito.cCliente.sNomCliente + " - RFC: " + objNotaCredito.cCliente.sRfc + "";
                }
            }
            else // se checa si es cliente comitente
            {
                sQuery = "select rfc  from tComitente WHERE rfc =  '" + (objNotaCredito.cCliente.sRfc != null ? objNotaCredito.cCliente.sRfc : "") + "'";
                string sComitente = objConexion.ejecutarConsultaRegistroSimple(sQuery)[1];
                //valida que exista la comitente
                if (sComitente != null && sComitente != "")
                {
                    // valida si la nota tiene Subreferencia
                    if (iIdSubReferencia != 0 && iIdSubReferencia != null)
                    {
                        // SE CHECA SI EL CLIENTE DE LA SUBREFERENCIA COINCIDE CON EL DE LA NOTA CREDITO 
                        sQuery = "select count (*) from tSubReferencia  ts inner join tComitenteAduana tca on ts.idAduana = tca.idAduana " +
                                                    "inner join tComitente tc on tc.idComitente = tca.idComitente " +
                                                            "WHERE   tc.rfc = '" + sCliente + "' AND  ts.idSubReferencia = '" + iIdSubReferencia + "'";
                        string iRes = objConexion.ejecutarConsultaRegistroSimple(sQuery)[1];
                        // existe la relacion
                        if (iRes == "1")
                        {
                            //mensaje correcto
                            objNotaCredito.iResultado = 1;
                            objNotaCredito.sMensaje = "Cliente: " + objNotaCredito.cCliente.sNomCliente + " - RFC: " + objNotaCredito.cCliente.sRfc + "";
                        }
                        else
                        {
                            //mensaje de error
                            objNotaCredito.iResultado = 0;
                            objNotaCredito.sMensaje = "El Cliente: " + objNotaCredito.cCliente.sNomCliente + " no coincide con el de la Nota de credito.";
                        }
                    }
                    else
                    {
                        //mensaje correcto
                        objNotaCredito.iResultado = 1;
                        objNotaCredito.sMensaje = "Cliente: " + objNotaCredito.cCliente.sNomCliente + " - RFC: " + objNotaCredito.cCliente.sRfc + "";
                    }

                }
                else
                {
                    //mensaje de error
                    objNotaCredito.iResultado = 0;
                    objNotaCredito.sMensaje = "El Cliente: " + objNotaCredito.cCliente.sNomCliente + " no existe en sistema.";
                }
            }

        }
        catch (Exception ex)
        {
            //mensaje de error
            objNotaCredito.iResultado = 0;
            objNotaCredito.sMensaje = "Excepción al validar Cliente: " + ex.Message;
        }
    }
    /// <summary>
    /// Método para crear log carga
    /// </summary>
    /// <param name="objNotaCredito"></param>
    /// <param name="iIdUsuario"></param>
    /// <param name="sDetalle"></param>
    public void fn_CrearLogCarga(NotaCredito objNotaCredito, int iIdUsuario, string sDetalle)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarLogCargaNotaCredito", 0);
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
                    objNotaCredito.iIdCarga = int.Parse(sResOut[1]);
                }
                else
                {
                    //Se retorna el mensaje de error
                    objNotaCredito.iIdCarga = 0;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objNotaCredito.sMensaje = ex.Message;
            }
        }
    }
    /// <summary>
    ///  Metodo para guardar las NotaCredito en una tabla para su carga masiva
    /// </summary>
    /// <param name="objNotaCredito"></param>
    /// <param name="idCarga"></param>
    public void fn_CargaXmlATabla(NotaCredito objNotaCredito, int idCarga)
    {
        //agregar los uuid a una variable para pasar para el sp
        string sNoFacturasQ = "";
        if (objNotaCredito.lstDocumento != null)
        {
            foreach (DocumentoRelacionado objFactura in objNotaCredito.lstDocumento)
            {
                sNoFacturasQ += objFactura.sUuid + "|";
            }
        }
        //quita el ultimo '|' generado en la cadena
        string sDocumentosRelacionados = sNoFacturasQ.TrimEnd('|');

        try
        {
            //columnas de la tabla notaCredito
            string[] arrColumnasNotaCredito = new string[] { "sFechaNotaCredito","sMoneda","fSubtotal","fMonto","fIva","fRetencion","sMetodoPago","sUuid",
                                                         "sRfcProveedor","iIdSubReferencia","idCarga",
                                                         "sFolio","sSerie","sRfcCliente",
                                                         "sNomCliente","sTipoPago","sNoCertificado",
                                                           "fTipoCambioXML","sTipoComprobante","sLugarExpedicion","sDocumentosRelacionados","sTipoRelacion"};
            //columnas de la tabla conceptos
            string[] arrColumnasServicio = new string[] { "sDescripcion","sImporte","sValorUnitario",
                                                          "sUuid","sRfcProveedor","fTasa","fImporteTraslado","fTasaOCuotaTraslado","importeRetencion","tasaOCuotaRetencion",
                                                            "importeISR","tasaOCuotaISR","fCantidad","sClaveUnidad","descuento","importeIEPS","tasaOCuotaIEPS","iObjImp"};


            //columnas de la tabla archivos
            string[] arrColumnasArchivo = new string[] { "nomXml", "nomPdf", "rutaXml",
                                                         "rutaPdf", "cademaXml", "sUuid" };


            //tabla para guardar las notaCreditos y mandarlos a base de datos
            objNotaCredito.dt_NotaCreditoXml = new DataTable();
            //tabla para guardar los conceptos y mandarlos a base de datos
            objNotaCredito.dt_ConceptoXml = new DataTable();
            //tabla para guardar las rutas de los archivos
            objNotaCredito.dt_ArchivosNotaCredito = new DataTable();
            //inatancia clase utilerias
            Utilerias objUtilerias = new Utilerias();
            //se construye la tabla fatura
            objUtilerias.fn_GeneraDataTable(objNotaCredito.dt_NotaCreditoXml, arrColumnasNotaCredito);
            //se construye la tabla servicio
            objUtilerias.fn_GeneraDataTable(objNotaCredito.dt_ConceptoXml, arrColumnasServicio);
            //se construye la tabla archivos
            objUtilerias.fn_GeneraDataTable(objNotaCredito.dt_ArchivosNotaCredito, arrColumnasArchivo);

            //verifica la lectura del xml fuera correcta
            if (objNotaCredito.iResultado == 1)
            {
                //guardamos los registros de los archivos
                objNotaCredito.dt_ArchivosNotaCredito.Rows.Add(objNotaCredito.sNomArchivoXml,
                                                          objNotaCredito.sNomArchivoPdf,
                                                          objNotaCredito.sCarpeta + objNotaCredito.sNomArchivoXml,
                                                          objNotaCredito.sCarpeta + objNotaCredito.sNomArchivoPdf,
                                                          objNotaCredito.sCadenaXml,
                                                          objNotaCredito.sUuid);

                //se agrega la NotaCredito a la tabla que se almacenará en base de datos
                objNotaCredito.dt_NotaCreditoXml.Rows.Add(
                    objNotaCredito.sFechaNotaCredito, objNotaCredito.sMoneda, objNotaCredito.fSubtotal, objNotaCredito.fMonto, objNotaCredito.fIva, objNotaCredito.fRetencion,
                    objNotaCredito.sMetodoPago, objNotaCredito.sUuid,
                    objNotaCredito.cProveedor.sRfc, objNotaCredito.iIdSubReferencia, idCarga,
                    objNotaCredito.sFolio, objNotaCredito.sSerie, objNotaCredito.cCliente.sRfc,
                    objNotaCredito.cCliente.sNomCliente, objNotaCredito.sTipoPago, objNotaCredito.sNoCertificado,
                    objNotaCredito.fTipoCambioXML, objNotaCredito.sTipoComprobante, objNotaCredito.sLugarExpedicion, sDocumentosRelacionados, objNotaCredito.sTipoRelacion);


                //verifica si existen servicios
                if (objNotaCredito.lstConcepto.Count() > 0)
                {
                    //se recorre cada uno de los conceptos servicio
                    foreach (Concepto objConcepto in objNotaCredito.lstConcepto)
                    {
                        //se agregan los servicios a la tabla que se almacenará en base de datos
                        objNotaCredito.dt_ConceptoXml.Rows.Add
                            (objConcepto.sDescripcion, objConcepto.fImporte, objConcepto.fValorUnitario,
                             objNotaCredito.sUuid, objNotaCredito.cProveedor.sRfc,
                             objNotaCredito.fTasa, objConcepto.fImporteTraslado, objConcepto.fTasaOCuotaTraslado, 
                             objConcepto.fImporteRetencion, objConcepto.fTasaOCuotaRetencion, 0, 0, objConcepto.fCantidad,
                             objConcepto.sClaveUnidad, objConcepto.fDescuento, objConcepto.fImporteIEPS, objConcepto.fTasaOCuotaIEPS,0);
                    }
                }

            }
            objNotaCredito.iResultado = 1;
            objNotaCredito.sMensaje = "Tabla NotaCredito creada correctamente.";
        }//fin try
        catch (Exception ex)
        {
            //error no esperado
            objNotaCredito.iResultado = 0;
            objNotaCredito.sMensaje = "Exception al pasar la información de la NotaCredito a la tabla: " + ex.Message.ToString();
        }
    }
    /// <summary>
    /// Crea tabla de nota credito para el log
    /// </summary>
    /// <param name="objNotaCredito"></param>
    public void fn_CargarTablaLog(NotaCredito objNotaCredito)
    {
        try
        {
            //columnas de la tabla archivos
            string[] arrColumnasArchivo = new string[] { "nomXml", "nomPdf", "rutaXml", "rutaPdf", "cademaXml", "sUuid" };
            //tabla para guardar las rutas de los archivos
            objNotaCredito.dt_ArchivosNotaCredito = new DataTable();
            //inatancia clase utilerias
            Utilerias objUtilerias = new Utilerias();
            //se construye la tabla archivos
            objUtilerias.fn_GeneraDataTable(objNotaCredito.dt_ArchivosNotaCredito, arrColumnasArchivo);

            //guardamos los registros de los archivos
            objNotaCredito.dt_ArchivosNotaCredito.Rows.Add(objNotaCredito.sNomArchivoXml,
                                                      objNotaCredito.sNomArchivoPdf,
                                                      objNotaCredito.sCarpeta + objNotaCredito.sNomArchivoXml,
                                                      objNotaCredito.sCarpeta + objNotaCredito.sNomArchivoPdf,
                                                      objNotaCredito.sCadenaXml,
                                                      objNotaCredito.sUuid);
            objNotaCredito.iResultado = 1;
            objNotaCredito.sMensaje = "Tabla log cargada con éxito";
        }//fin try
        catch (Exception ex)
        {
            //error no esperado
            objNotaCredito.iResultado = 0;
            objNotaCredito.sMensaje = "Exception al cargar tabla log";
        }
    }
    /// <summary>
    ///  Método para guardar en un log cuando la nota credito no se guarda correctamente
    /// </summary>
    /// <param name="objNotaCredito"></param>
    /// <param name="sMensajeError"></param>
    public void fn_GuardarNotaCreditoLog(NotaCredito objNotaCredito, string sMensajeError)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarNotaCreditoLog", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSPTabla("@tArchivosNotaCredito", objNotaCredito.dt_ArchivosNotaCredito);
                objConexion.agregarParametroSP("@sMensajeError", SqlDbType.VarChar, sMensajeError.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objNotaCredito.iResultado = 1;
                    objNotaCredito.sMensaje = "Log Nota Credito guardada con éxito";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objNotaCredito.iResultado = 0;
                    objNotaCredito.sMensaje = "Error al guardar log Nota Credito: " + sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objNotaCredito.iResultado = 0;
                objNotaCredito.sMensaje = "Excepción al guardar log: " + ex.Message.ToString();
            }
        }
    }
    /// <summary>
    /// Metodo para guardar la nota credito en base de datos
    /// </summary>
    /// <param name="objNotaCredito"></param>
    /// <param name="iIdUsuario"></param>
    /// <returns></returns>
    public string fn_GuardarNotaCredito(NotaCredito objNotaCredito, int iIdUsuario)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_GuardarNotaCreditoXml", 0);
            string[] sResOut = new string[2];
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSPTabla("@tNotaCredito", objNotaCredito.dt_NotaCreditoXml);
                    objConexion.agregarParametroSPTabla("@tArchivosNotaCredito", objNotaCredito.dt_ArchivosNotaCredito);
                    objConexion.agregarParametroSPTabla("@tServicioConcepto", objNotaCredito.dt_ConceptoXml);
                    objConexion.agregarParametroSP("@iType", SqlDbType.Int, objNotaCredito.iType.ToString());
                    objConexion.agregarParametroSP("@idUsuario", SqlDbType.Int, iIdUsuario.ToString());
                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    
                    if (sResOut[0] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objNotaCredito.iResultado = 1;
                        objNotaCredito.iResultadoInsertNotaCredito = 1;
                        objNotaCredito.sMensaje = "Nota Credito guardada con éxito";
     

                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objNotaCredito.iResultado = 0;
                        objNotaCredito.iResultadoInsertNotaCredito = 0;
                        objNotaCredito.sMensaje = "Error al guardar la NotaCredito: " + sResOut[0];
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objNotaCredito.iResultado = 0;
                    objNotaCredito.sMensaje = "Excepción al guardar la NotaCredito: " + ex.Message.ToString();
                }
            }
            return sRes;
        }
        catch (Exception ex)
        {
            objNotaCredito.iResultado = 0;
            return ex.Message.ToString();
        }
    }
    /// <summary>
    /// Método para obtener los mensajes a mostrar al usuario
    /// </summary>
    /// <param name="objNotaCreditoXML"></param>
    public void fn_ObtenerMensajes(NotaCredito objNotaCreditoXML)
    {
        //valida el mensaje del cliente
        if (objNotaCreditoXML.iResultadoCliente == 1)
        {
            //mensaje de éxito
            objNotaCreditoXML.sMensajeClienteHtml = (objNotaCreditoXML.sMensajeCliente == "" || objNotaCreditoXML.sMensajeCliente == "null" || objNotaCreditoXML.sMensajeCliente == null ? "" : "<div class=\"alerta alerta-exito\">" + objNotaCreditoXML.sMensajeCliente + "</div>");
        }
        else
        {
            //mensaje de error
            objNotaCreditoXML.sMensajeClienteHtml = (objNotaCreditoXML.sMensajeCliente == "" || objNotaCreditoXML.sMensajeCliente == "null" || objNotaCreditoXML.sMensajeCliente == null ? "" : "<div class=\"alerta alerta-warning\">" + objNotaCreditoXML.sMensajeCliente + "</div>");
        }
        //valida el mensaje de las facturas en el sistema
        if (objNotaCreditoXML.iResultadoFacturas == 1)
        {
            //mensaje de éxito
            objNotaCreditoXML.sMensajeFacturasHtml = (objNotaCreditoXML.sMensajeFacturas == "" || objNotaCreditoXML.sMensajeFacturas == "null" || objNotaCreditoXML.sMensajeFacturas == null ? "" : "<div class=\"alerta alerta-exito\">" + objNotaCreditoXML.sMensajeFacturas + "</div>");
        }
        else
        {
            if (sMensajeFacturas != null && sMensajeFacturas != "")
            {
                //mensaje de error
                objNotaCreditoXML.sMensajeFacturasHtml = (objNotaCreditoXML.sMensajeFacturas == "" || objNotaCreditoXML.sMensajeFacturas == "null" || objNotaCreditoXML.sMensajeFacturas == null ? "" : "<div class=\"alerta alerta-warning\">" + objNotaCreditoXML.sMensajeFacturas + "</div>");
            }
        }
        //valida el mensaje del proveedor
        if (objNotaCreditoXML.iResultadoProveedor != 0)
        {
            //mensaje de éxito
            objNotaCreditoXML.sMensajeProveedorHtml = (objNotaCreditoXML.sMensajeProveedor == "" || objNotaCreditoXML.sMensajeProveedor == "null" || objNotaCreditoXML.sMensajeProveedor == null ? "" : "<div class=\"alerta alerta-exito\">" + objNotaCreditoXML.sMensajeProveedor + "</div>");
        }
        else
        {
            //mensaje de error
            objNotaCreditoXML.sMensajeProveedorHtml = (objNotaCreditoXML.sMensajeProveedor == "" || objNotaCreditoXML.sMensajeProveedor == "null" || objNotaCreditoXML.sMensajeProveedor == null ? "" : "<div class=\"alerta alerta-warning\">" + objNotaCreditoXML.sMensajeProveedor + "</div>");
        }
        //valida el mensaje del archivo
        if (objNotaCreditoXML.iResultadoArchivo == 0)
        {
            //mensaje de error
            objNotaCreditoXML.sMensajeArchivoHtml = (objNotaCreditoXML.sMensajeArchivo == "" || objNotaCreditoXML.sMensajeArchivo == "null" || objNotaCreditoXML.sMensajeArchivo == null ? "" : "<div class=\"alerta alerta-warning\">" + objNotaCreditoXML.sMensajeArchivo + "</div>");
        }
        //valida el mensaje del factura existente
        if (objNotaCreditoXML.iResultadoNotaCredito == 0)
        {
            //mensaje de error
            objNotaCreditoXML.sMensajeNotaCreditoHtml = (objNotaCreditoXML.sMensajeNotaCredito == "" || objNotaCreditoXML.sMensajeNotaCredito == "null" || objNotaCreditoXML.sMensajeNotaCredito == null ? "" : "<div class=\"alerta alerta-warning\">" + objNotaCreditoXML.sMensajeNotaCredito + "</div>");
        }
        else
        {
            objNotaCreditoXML.sMensajeNotaCreditoHtml = "";
        }
    }
    /// <summary>
    /// Método para obtener datos de la nota Credito
    /// </summary>
    /// <param name="objNotaCredito"></param>
    public void fn_ObtenerDatosNotaCredito(NotaCredito objNotaCredito)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "sUsuario", "sFechaEntrada", "iIdSubReferencia", "sRefAdministrativa", "sRefOperativa", "sFolio", "sUuid", "sProveedor", "sRfcProveedor", "sCliente", "sRfcCliente", "sSerie", "sTipoPago", "sMetodoPago", "sLugarExpedicion", "sMoneda", "sEstatusNotaCredito", "iDirigidoA", "sFechaNotaCredito", "iIdCliente", "iIdProveedor" };
        //Se crea la consulta
        string sQuery = "SELECT distinct (SELECT tu.nomUsuario + ' ' + tu.apPaterno + ' ' + apMaterno FROM tUsuarios tu WHERE tu.idUsuario=tc.idUsuario) AS sUsuario, " +
                        " CONVERT(VARCHAR(50), tc.fechaCarga, 103)  AS sFechaEntrada, " +
                        "  ISNULL((select distinct tsr.idSubReferencia from  tSubReferencia tsr where tf.idSubReferencia=tsr.idSubReferencia ), 0) AS iIdSubReferencia, " +
                        " ISNULL((select distinct tsr.refAdministrativa from  tSubReferencia tsr where tf.idSubReferencia=tsr.idSubReferencia ), '') AS sRefAdministrativa, " +
                        " ISNULL((select distinct tsr.refOperativa from  tSubReferencia tsr where tf.idSubReferencia=tsr.idSubReferencia ), '') AS sRefOperativa, " +
                        "tf.folio AS sfolio, tf.UUID AS sUuid, " +
                        " (SELECT tp.nomProveedor FROM tProveedor tp WHERE tp.idProveedor = tf.idProveedor) AS sProveedor,  " +
                        " (SELECT tp.rfc FROM tProveedor tp WHERE tp.idProveedor = tf.idProveedor) AS sRfcProveedor, " +
                        " (SELECT tc.nomCliente FROM tCliente tc WHERE tc.idCliente = tf.idCliente) AS sCliente, " +
                        " (SELECT tc.rfc FROM tCliente tc WHERE tc.idCliente = tf.idCliente) AS sRfcCliente, " +
                        " tf.serie AS sSerie, " +
                        " (SELECT ct.conceptoTipoPago FROM cTipoPago ct WHERE ct.idTipoPago = tf.idTipoPago) AS sTipoPago, " +
                        " ISNULL(( tf.metodoPago),'-') AS sMetodoPago,  " +
                        " tf.lugarExpedicion AS sLugarExpedicion, " +
                        "   tf.moneda AS sMoneda,  " +
                        "  (SELECT cef.nomEstatusNotaCredito FROM cEstatusNotaCredito cef WHERE cef.idEstatusNotaCredito = tf.idEstatusNotaCredito) AS sEstatusNotaCredito, " +
                        "  CASE WHEN tf.idCliente is  null " +
                        "  THEN " +
                        "             2" +
                        " ELSE " +
                        "   1 " +
                        "END AS iDirigidoA,  " +
                        " tf.fechaNotaCredito as sFechaNotaCredito," +
                        "tf.idCliente as iIdCliente, " +
                        "tf.idProveedor as iIdProveedor " +
                        "   FROM tNotaCredito tf left join tCarga tc ON tf.idCarga = tc.idCarga left join  tNotaCreditoFactura tnf on tnf.idNotaCredito = tf.idNotaCredito " +
                        " left join tFactura tfac on tfac.idFactura = tnf.idFactura " +
                        "WHERE tf.idNotaCredito = " + objNotaCredito.iIdNotaCredito;

        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<NotaCredito>(sQuery, arrAtributos, objNotaCredito);
    }
    /// <summary>
    /// Método para guardar la referencia
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_GuardarReferencia(NotaCredito objNotaCredito)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarReferenciaNotaCredito", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdReferencia", SqlDbType.Int, objNotaCredito.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@iIdNotaCredito", SqlDbType.Int, objNotaCredito.iIdNotaCredito.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objNotaCredito.iResultado = 1;
                    objNotaCredito.sMensaje = "Nota Credito integrada con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objNotaCredito.iResultado = 0;
                    objNotaCredito.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objNotaCredito.iResultado = 0;
                objNotaCredito.sMensaje = ex.Message;
            }
        }
    }
    /// <summary>
    /// Método para obtener detalle de lo conceptos
    /// </summary>
    /// <param name="objNotaCredito"></param>
    public void fn_ObtenerDetalleConceptos(NotaCredito objNotaCredito)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "sSubtotalXML", "sIVAXML", "sRetencionXML", "sTotalXML" };
        //Se crea la consulta
        string sQuery2 = "SELECT CONVERT(VARCHAR(100), convert(money,  ISNULL(tf.subtotal,0)), 1) AS sSubtotalXML,  " +
                         " CONVERT(VARCHAR(100), convert(money,  ISNULL(tf.iva,0)), 1) AS sIVAXML,  " +
                         " CONVERT(VARCHAR(100), convert(money,  ISNULL(tf.retencion,0)), 1) AS sRetencionXML,  " +
                         " CONVERT(VARCHAR(100), convert(money,  ISNULL(tf.monto,0)), 1) AS sTotalXML  " +
                         " FROM tNotaCredito tf WHERE tf.idNotaCredito = " + objNotaCredito.iIdNotaCredito;
        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<NotaCredito>(sQuery2, arrAtributos, objNotaCredito);
    }
    /// <summary>
    /// Método para eliminar nota credito de la referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_EliminarNotaCreditoReferencia(NotaCredito objNotaCredito)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_EliminarNotaCreditoReferencia", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objNotaCredito.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@iIdNotaCredito", SqlDbType.Int, objNotaCredito.iIdNotaCredito.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objNotaCredito.iResultado = 1;
                    objNotaCredito.sMensaje = "Nota Credito eliminada con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objNotaCredito.iResultado = 0;
                    objNotaCredito.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objNotaCredito.iResultado = 0;
                objNotaCredito.sMensaje = ex.Message;
            }
        }

    }
    /// <summary>
    /// Método para verificar los servicios y conceptos de la nota Credito
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_validarServicioNotaCredito(NotaCredito objNotaCredito)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_CambiarEstatusCompletaNotaCredito", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP  

                objConexion.agregarParametroSP("@iIdNotaCredito", SqlDbType.Int, objNotaCredito.iIdNotaCredito.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    if (sResOut[1] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objNotaCredito.iResultado = 1;
                        objNotaCredito.sMensaje = "NotaCredito actualizada a estatus Completa";
                    }
                }
                else
                {
                    //Se retorna el mensaje de error
                    objNotaCredito.iResultado = 0;
                    objNotaCredito.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objNotaCredito.iResultado = 0;
                objNotaCredito.sMensaje = ex.Message;
            }
        }
    }

    //agregado por paulin
    /// <summary>
    /// Método para validar que existan las facturas relacionadas a la nota de credito cargadas en el sistema
    /// <param name="objNotaCredito"></param>
    /// </summary>
    public void fn_ValidaFacturasCargadas(NotaCredito objNotaCredito)
    {
        List<string> lstNoFacturas = new List<string>();
        Conexion objConexion = new Conexion();
        string sNoFacturasQ = "";
        string sNoFacturas = "";
        string sFaltantes = "";
        string sQuery = "";
        //checa si la nota de credito es huerfana
        if (objNotaCredito.lstDocumento != null)
        {
            foreach (DocumentoRelacionado objFactura in objNotaCredito.lstDocumento)
            {
                sNoFacturasQ += "'" + objFactura.sUuid + "',";
                sNoFacturas += objFactura.sUuid + ",";
            }
            sQuery = "select UUID from tFactura where UUID in (" + sNoFacturasQ.TrimEnd(',') + ") and idEstatusFactura in (1,2,6,15,18,20)";
            lstNoFacturas = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
            sNoFacturas = sNoFacturas.TrimEnd(',');
            string[] arrNoFacturas = sNoFacturas.Split(',');
            for (int i = 0; i < arrNoFacturas.Length; i++)
            {
                if (!lstNoFacturas.Contains(arrNoFacturas[i]))
                {
                    sFaltantes += arrNoFacturas[i] + " ";
                }
            }
            if (sFaltantes == null || sFaltantes == "")
            {
                objNotaCredito.iResultado = 1;
                objNotaCredito.sMensaje = "El/Los documento(s) relacionado(s) a la nota de credito " + sNoFacturas + " se encuentra(n) cargado(s) en el sistema";
            }
            else
            {
                objNotaCredito.iResultado = 0;
                objNotaCredito.sMensaje = "No se pudo cargar la nota de credito. El/Los documento(s) relacionado(s) a la nota de credito " + sFaltantes + " no se encuentra(n) cargado(s) en el sistema o no esta(n) en estatus COMPLETA";
            }

        }
        else
        {
            objNotaCredito.iResultado = 1;
            objNotaCredito.sMensaje = "nota de credito sin documento(s) relacionado(s)";
        }
    }

    /// <summary>
    /// metodo para obtener el numero de facturas relacionadas que tiene una nota de credito
    /// </summary>
    /// <param name="objFacturasRel"></param>
    public void fn_ConsultarNumeroFacturasRelacionadas(NotaCredito objFacturasRel)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT COUNT(*) FROM tNotaCredito tnc INNER JOIN tNotaCreditoFactura tncf ON tnc.idNotaCredito=tncf.idNotaCredito INNER JOIN tFactura tf ON tncf.idFactura=tf.idFactura WHERE tnc.idNotaCredito=" + objFacturasRel.iIdNotaCredito + "";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        try
        {
            string sQuery1 = "SELECT '$' + CONVERT(VARCHAR, CONVERT(VARCHAR, CAST(sum(tf.monto) AS MONEY), 1)) AS sMonto " +
                " FROM tfactura tf inner join tNotaCreditoFactura tncf on tf.idFactura = tncf.idFactura " +
                " inner join  tNotaCredito tnc on tnc.idNotaCredito = tncf.idNotaCredito " +
                " where tnc.idNotaCredito = " + objFacturasRel.iIdNotaCredito + "";
            string[] sRes1 = objConexion.ejecutarConsultaRegistroSimple(sQuery1);
            objFacturasRel.sMonto = sRes1[1];
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objFacturasRel.sMensaje = ex.Message;

        }
        //Se retorna el sResultado 
        objFacturasRel.iResultado = int.Parse(sRes[0]);
    }

    /// <summary>
    /// metodo para quitar el archivo descargado del sistema
    /// </summary>
    /// <param name="objNotaCredito"></param>
    public void fn_EliminarReporteNotaCredito(NotaCredito objNotaCredito)
    {
        if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(this.sRuta)))
            System.IO.File.Delete(HttpContext.Current.Server.MapPath(this.sRuta));
        objNotaCredito.iResultado = 1;

    }

    /// <summary>
    /// Método para Generar reporte de NotaCreditos
    /// </summary>
    /// <param name="objNotaCredito"></param>
    public void fn_GenerarReporteConceptos(NotaCredito objNotaCredito)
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
            string sRutaArchivoError = HttpContext.Current.Server.MapPath("../../Documentos/GastosPropios/Reportes/ReporteDetalleNotaCreditos" + sFecha + ".xlsx");
            ExcelPackage objReporteExcel = new ExcelPackage(new FileInfo(sRutaArchivoError));
            var objHojaReporte = objReporteExcel.Workbook.Worksheets.Add("Reporte");
            this.sRuta = "../../Documentos/GastosPropios/Reportes/ReporteDetalleNotaCreditos" + sFecha + ".xlsx";

            // Se llena lista con columnas para excel.
            //lstColumnasExcel.Add("No Factura");
            lstColumnasExcel.Add("Concepto");
            lstColumnasExcel.Add("Servicio");
            lstColumnasExcel.Add("Valor Unitario");
            lstColumnasExcel.Add("Cantidad");
            lstColumnasExcel.Add("SubTotal");
            lstColumnasExcel.Add("IVA");
            lstColumnasExcel.Add("Retencion");
            //lstColumnasExcel.Add("Referencia administrativa");
            //lstColumnasExcel.Add("Referencia operativa");
            lstColumnasExcel.Add("Total");
            //lstColumnasExcel.Add("RelacionPS");
            // select sNoFactura, sConcepto, sServicio, sValorUnitario, fCantidad, sSubTotal, sIVA, sRetencion, sTotal, sRelacionPS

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
            //if (!objNotaCredito.sUuid.Equals("") && objNotaCredito.sUuid != null) sCadena += "AND UUID LIKE ('%" + this.sUuid + "%') ";
            //if (!objNotaCredito.sFolio.Equals("") && objNotaCredito.sFolio != null) sCadena += "AND  folio LIKE ('%" + this.sFolio + "%') ";
            //if (!objNotaCredito.sCliente.Equals("") && objNotaCredito.sCliente != null) sCadena += "AND idCliente in  (SELECT tc.idCliente FROM tCliente tc WHERE nomCliente LIKE '%" + this.sCliente + "%') ";
            //if (!objNotaCredito.sProveedor.Equals("") && objNotaCredito.sProveedor != null) sCadena += "AND idProveedor in  (SELECT tp.idProveedor FROM tProveedor tp WHERE nomProveedor LIKE '%" + this.sProveedor + "%') ";
            //if (!objNotaCredito.sFechaNotaCredito.Equals("") && objNotaCredito.sFechaNotaCredito != null) sCadena += "AND  FechaNotaCredito LIKE ('%" + this.sFechaNotaCredito + "%') ";
            //if (!objNotaCredito.sTipoPago.Equals("") && objNotaCredito.sTipoPago != null) sCadena += "AND idTipoPago in (SELECT ct.idTipoPago FROM cTipoPago ct  WHERE conceptoTipoPago LIKE '%" + this.sTipoPago + "%') ";
            //if (!objNotaCredito.sMonto.Equals("") && objNotaCredito.sMonto != null) sCadena += "AND monto LIKE ('%" + this.sMonto + "%') ";
            ////if (!objNotaCredito.sRefAdministrativa.Equals("") && objNotaCredito.sRefAdministrativa != null) sCadena += "AND  idSubReferencia in  (SELECT tsubr.idSubReferencia FROM tSubReferencia tsubr WHERE refAdministrativa LIKE '%" + this.sRefAdministrativa + "%') ";
            //if (!objNotaCredito.sEstatusNotaCredito.Equals("") && objNotaCredito.sEstatusNotaCredito != null) sCadena += "AND  idEstatusNotaCredito in (SELECT ce.idEstatusNotaCredito FROM cEstatusNotaCredito ce WHERE nomEstatusNotaCredito LIKE '%" + this.sEstatusNotaCredito + "%') ";
            //if (!objNotaCredito.sFechaEntrada.Equals("") && objNotaCredito.sFechaEntrada != null) sCadena += "AND  ( idNotaCredito in (select idNotaCredito from tLogNotaCredito where CONVERT(VARCHAR(10),fecha,103) LIKE '%" + this.sFechaEntrada + "%' ) or idCarga in (SELECT idCarga FROM tCarga tc WHERE CONVERT(VARCHAR(10),tc.fechaCarga,103) LIKE '%" + this.sFechaEntrada + "%') ) ";
            //if (!objNotaCredito.sIdSubReferencia.Equals("") && objNotaCredito.sIdSubReferencia != null) sCadena += "AND  idSubReferencia = " + this.sIdSubReferencia;
            sQuery = "select , sConcepto, sServicio, sValorUnitario, " +//sNoFactura
                "fCantidad, sSubTotal, sIVA, sRetencion, sTotal " +
                "from tFactura tf " +
                "INNER JOIN tNotaCreditoFactura tncf ON tf.idFactura = tncf.idFactura " +
                "INNER JOIN tNotaCredito tnc ON tnc.idNotaCredito = tncf.idNotaCredito " +
                "inner join v_ListaConceptosNotaCredito v  on v.sNoFactura = tf.noFactura " +
                "where tnc.idNotaCredito = " + objNotaCredito.iIdNotaCredito;
            //// Consulta a vista con el listado de órdenes de compra, dependiendo de id Oficina.
            //sQuery = "SELECT tf.UUID  AS sUuid, " +
            // "tf.Folio AS sFolio, " +
            //  "(SELECT tc.nomCliente FROM tCliente tc WHERE tc.idCliente=tf.idCliente) AS sCliente, " +
            //   "(SELECT tp.nomProveedor FROM tProveedor tp WHERE tp.idProveedor=tf.idProveedor) AS sProveedor, " +
            //   "CONVERT(VARCHAR(10),tf.fechaNotaCredito,103) AS sFechaNotaCredito, " +
            //   "(SELECT ct.conceptoTipoPago FROM cTipoPago ct WHERE ct.idTipoPago=tf.idTipoPago) AS sTipoPago, " +
            //   "CASE WHEN tf.Monto is not null THEN '$' + CONVERT(VArCHAR(50),tf.Monto) ELSE CONVERT(VArCHAR(50),tf.Monto) END AS sMonto, " +
            //   //"(SELECT tsubr.refAdministrativa FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia=tf.idSubReferencia) AS sReferenciaAdministrativa, " +
            //   //"(SELECT tsubr.refOperativa FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia=tf.idSubReferencia) AS sReferenciaOperativa, " +
            //   "(SELECT ce.nomEstatusNotaCredito FROM cEstatusNotaCredito ce WHERE ce.idEstatusNotaCredito=tf.idEstatusNotaCredito) AS sEstatus, " +
            //   " case when tf.UUID = tf.folio " +
            //   " then (select CONVERT(VARCHAR(10),tlF.fecha,103) from tLogNotaCredito  tlF where tlF.idNotaCredito = tf.idNotaCredito and tlF.observacion = 'NotaCredito ingresada') " +
            //   " else (SELECT CONVERT(VARCHAR(10),tcarga.fechaCarga,103) FROM tCarga tcarga WHERE tcarga.idCarga=tf.idCarga) end AS sFechaEntrada " +
            //   " FROM tNotaCredito tf INNER JOIN tNotaCreditoFactura tncf ON tf.idNotaCredito=tncf.idNotaCredito " +
            //   " INNER JOIN tFactura tnc ON tnc.idFactura=tncf.idFactura" +
            //   " WHERE tf.idEstatusNotaCredito not in (select idEstatusNotaCredito from cEstatusNotaCredito where nomEstatusNotaCredito = 'Cancelada') " + sCadena;

            //lstColumnasExcel.Add("UUID");
            //lstColumnasExcel.Add("Folio");
            //lstColumnasExcel.Add("Cliente");
            //lstColumnasExcel.Add("Proveedor");
            //lstColumnasExcel.Add("Fecha nota credito");
            //lstColumnasExcel.Add("Tipo pago");
            //lstColumnasExcel.Add("Monto");
            ////lstColumnasExcel.Add("Referencia administrativa");
            ////lstColumnasExcel.Add("Referencia operativa");
            //lstColumnasExcel.Add("Estatus");
            //lstColumnasExcel.Add("Fecha entrada");

            lstColumnasExcel.Add("No Factura");
            lstColumnasExcel.Add("Concepto");
            lstColumnasExcel.Add("Servicio");
            lstColumnasExcel.Add("Valor Unitario");
            lstColumnasExcel.Add("Cantidad");
            lstColumnasExcel.Add("SubTotal");
            lstColumnasExcel.Add("IVA");
            lstColumnasExcel.Add("Retencion");
            //lstColumnasExcel.Add("Referencia administrativa");
            //lstColumnasExcel.Add("Referencia operativa");
            lstColumnasExcel.Add("Total");
            //lstColumnasExcel.Add("RelacionPS");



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
            this.iResultado = 0;
            this.sMensaje = ex.Message;
        }

    }

    /// <summary>
    /// Método para Generar reporte de NotaCreditos de Facturas Relacionadas
    /// </summary>
    /// <param name="objNotaCredito"></param>
    public void fn_GenerarReporteFacturasRelacionadas(NotaCredito objNotaCredito)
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
            string sRutaArchivoError = HttpContext.Current.Server.MapPath("../../Documentos/GastosPropios/Reportes/ReporteDetalleNotaCreditos" + sFecha + ".xlsx");
            ExcelPackage objReporteExcel = new ExcelPackage(new FileInfo(sRutaArchivoError));
            var objHojaReporte = objReporteExcel.Workbook.Worksheets.Add("Reporte");
            this.sRuta = "../../Documentos/GastosPropios/Reportes/ReporteDetalleNotaCreditos" + sFecha + ".xlsx";

            // Se llena lista con columnas para excel.
            lstColumnasExcel.Add("UUID");
            lstColumnasExcel.Add("No. Factura");
            lstColumnasExcel.Add("Cliente");
            lstColumnasExcel.Add("Proveedor");
            lstColumnasExcel.Add("Monto");
            lstColumnasExcel.Add("Estatus");
            lstColumnasExcel.Add("Forma Pago");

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

            sQuery = "select v.UUID,sNoFactura, sNomCliente,sNomProveedor,sMonto, sEstatusFactura, sConceptoFormaPago " +
                "from tFactura tf " +
                "INNER JOIN tNotaCreditoFactura tncf ON tf.idFactura = tncf.idFactura " +
                "INNER JOIN tNotaCredito tnc ON tnc.idNotaCredito = tncf.idNotaCredito " +
                "inner join v_FacturasRelacionadasNotasCredito v  on v.iIdNotaCredito= tnc.idNotaCredito " +
                "where tnc.idNotaCredito = " + objNotaCredito.iIdNotaCredito;

            ///// UUID, No. Factura, Cliente, Proveedor, Monto, Estatus, Forma Pago
            lstColumnasExcel.Add("UUID");
            lstColumnasExcel.Add("No. Factura");
            lstColumnasExcel.Add("Cliente");
            lstColumnasExcel.Add("Proveedor");
            lstColumnasExcel.Add("Monto");
            lstColumnasExcel.Add("Estatus");
            lstColumnasExcel.Add("Forma Pago");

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
            this.iResultado = 0;
            this.sMensaje = ex.Message;
        }

    }
    /// <summary>
    /// FUNCION PARA VALIDAR SI LA NotaCredito ES PARA EL COMITENTE O PARA EL CLIENTE
    /// </summary>
    /// <param name="objNotaCredito"></param>
    public void fn_ValidarTipoNotaCredito(NotaCredito objNotaCredito)
    {
        Conexion objConexion = new Conexion();
        //query sql a ejecutar
        string sQuery = "SELECT CASE WHEN (SELECT count (*)  FROM tComitente tc where tc.rfc = tcl.rfc) > 0 " +
                                    " then " +
                                        " 1 else 2 " +
                                    "end " +
                          " FROM tNotaCredito TF inner join tCliente tcl on tf.idCliente = tcl.idCliente WHERE idNotaCredito =" + objNotaCredito.iIdNotaCredito;
        //variable para obtener la respuesa
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[0] == "1")
        {
            // se regresa resultado
            objNotaCredito.iResultado = 1;
            objNotaCredito.iNotaCreditoA = int.Parse(sRes[1]);

        }
        else
        {
            objNotaCredito.iResultado = 2;
            objNotaCredito.sMensaje = "Ocurrio un problema : " + sRes[1];
        }
    }
    /// <summary>
    /// Metodo para enviar NotaCredito a SUN
    /// </summary>
    /// <param name="objNotaCredito"></param>
    public void fn_EnviarNotaCreditoSUN(NotaCredito objNotaCredito)
    {

        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se crea consulta
        string sQuery = @"select count(1) from tNotaCredito tnc
                        inner join tNotaCreditoFactura tncf on tnc.idNotaCredito=tncf.idNotaCredito
                        inner join tFactura tf on tf.idFactura=tncf.idFactura
                        where tnc.idNotaCredito="+objNotaCredito.iIdNotaCredito+@" and 
                        tf.idEstatusFactura not in(select idEstatusFactura from cEstatusFactura 
		                        where nomEstatusFactura in('En Proceso','Proceso Asignada'))";
        //Se ejecuta la consulta
        string[] sRespuesta = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Validaciones previas al envio
        //Se valida si la o las facturas relacionadas estan en estatus en proceso o Proceso disponible
        if (int.Parse(sRespuesta[1]) == 0)//Si es 0 significa que todas se han enviado a SS
        {
            //Valida si tiene facturas relacionadas que no se asigno monto al servicio
            sQuery = @"select count(tncf.idFactura) from tNotaCredito tnc
                        inner join tNotaCreditoFactura tncf on tnc.idNotaCredito=tncf.idNotaCredito
                        where tnc.idNotaCredito="+ objNotaCredito.iIdNotaCredito + @" and 
                        tncf.idFactura not in(select tf.idFactura from tNotaCredito tnc
					                        inner join tServicioNotaCredito tsnc on tnc.idNotaCredito=tsnc.idNotaCredito
					                        inner join tServicioNotaCreditoFactura tsncf on tsncf.idServicioNotaCredito=tsnc.idServicioNotaCredito
					                        inner join tFactura tf on tf.idFactura=tsncf.idFactura
					                        where tnc.idNotaCredito="+ objNotaCredito.iIdNotaCredito + ")";
            sRespuesta = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (int.Parse(sRespuesta[1]) != 0)//Si hay facturas sin relacion se asigna error
            {
                //Se regresa mensaje de error debido a que existe al menos una factura sin relacion
                objNotaCredito.sMensaje = "Existe por lo menos una factura que no tiene relación con un servicio de la Nota de Crédito";
                objNotaCredito.iResultado = 0;
                return;
            }
        }
        else
        {
            //Se regresa mensaje de error debido a que no estan en proceso las facturas
            objNotaCredito.sMensaje = "Existe por lo menos una factura que no se encuentra en Proceso ó Proceso asignada";
            objNotaCredito.iResultado = 0;
            return;
        }


        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_EnviarNotaCreditoSUN", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP  
                objConexion.agregarParametroSP("@iIdNotaCredito", SqlDbType.Int, objNotaCredito.iIdNotaCredito.ToString());
                objConexion.agregarParametroSP("@fTipoCambio", SqlDbType.Float, objNotaCredito.fTipoCambio.ToString());
                objConexion.agregarParametroSP("@dPeriodo", SqlDbType.Date, DateTime.ParseExact(objNotaCredito.sPeriodo, "dd/MM/yyyy", null).ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    if (sResOut[1] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objNotaCredito.iResultado = 1;
                        objNotaCredito.sMensaje = "NotaCredito enviada con exito a SUN";

                        //se crea query para insertar en el log
                        string sQueryEnviadoAcontaLog = " INSERT INTO tLogEnvioaSUN (idUsuario, idNotaCredito, fecha, descripcion) " +
                                                        " VALUES (" + objNotaCredito.iIdUsuario + "," + objNotaCredito.iIdNotaCredito + ",GETDATE(),'NotaCredito enviada a SUN ')";
                        //se ejecuta la query
                        string sResEnviadoAcontaLog = objConexion.ejecutarComando(sQueryEnviadoAcontaLog);

                    }
                }
                else
                {
                    //Se retorna el mensaje de error
                    objNotaCredito.iResultado = 0;
                    objNotaCredito.sMensaje = sResOut[0]; // checar cual es el error

                    string smensaje = objNotaCredito.sMensaje.Replace("'", "");
                    //se crea query
                    string sQueryEnviadoAcontaLog = " INSERT INTO tLogEnvioaSUN (idUsuario, idNotaCredito, fecha, descripcion) " +
                                                    " VALUES (" + objNotaCredito.iIdUsuario + "," + objNotaCredito.iIdNotaCredito + ",GETDATE(),'NotaCredito no enviada a SUN: " + smensaje + " ')";
                    // se ejecuta query
                    string sResEnviadoAcontaLog = objConexion.ejecutarComando(sQueryEnviadoAcontaLog);
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objNotaCredito.iResultado = 0;
                objNotaCredito.sMensaje = ex.Message;

                string smensaje = ex.Message.Replace("'", "");

                //se crea query
                string sQueryEnviadoAcontaLogEx = " INSERT INTO tLogEnvioaSUN (idUsuario, idNotaCredito, fecha, descripcion) " +
                                                " VALUES (" + objNotaCredito.iIdUsuario + "," + objNotaCredito.iIdNotaCredito + ",GETDATE(),'NotaCredito no enviada a SUN: " + smensaje.ToString() + "')";
                //se ejecuta query
                string sResEnviadoAcontaLogEx = objConexion.ejecutarComando(sQueryEnviadoAcontaLogEx);
            }

        }
    }
    /// <summary>
    /// metodo para obtener tipo moneda y mostrar opciones para enviar a SUN
    /// </summary>
    /// <param name="objNotaCredito"></param>
    public void fn_ObtenerMoneda(NotaCredito objNotaCredito)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "select case when (tf.moneda = 'MXN') then " +
                            "1 else 2 end FROM tNotaCredito tf " +
                "where tf.idEstatusNotaCredito not in (select idEstatusNotaCredito from cEstatusNotaCredito where nomEstatusNotaCredito = 'Cancelada') " +
                "and tf.idNotaCredito = " + objNotaCredito.iIdNotaCredito;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objNotaCredito.iResultado = int.Parse(sRes[1]);
    }


    //<%--<<<<<<<<<<<<<<<<<<<<<<<<<<-----CARGA MASIVA CS----->>>>>>>>>>>>>>>>>>>>>>>>>>>>--%>

    /// <summary>
    /// Método para obtener los archivos dentro de una carpeta
    /// </summary>
    /// <param name="lstArchivoNotaCredito"></param>
    /// <param name="sRuta"></param>
    /// <returns></returns>
    public string fn_ObtenerListaArchivos(List<ArchivoXML> lstArchivoNotaCredito, string sRuta)
    {
        try
        {
            //Descomprime todos los zip que puedan existir
            string sRes = fn_DescomprimeComplementos(sRuta);
            //valida que se descomprimieran correctamente los archivos zip
            if (sRes == "1")
            {
                //Obtener la lista de complementos pdf 
                sRes = fn_ListarArchivosPdf(lstArchivoNotaCredito, sRuta);
                //valida que se listaran correctamente los archivos pdf
                if (sRes == "1")
                {
                    //Obtener la lista de complementos xml
                    sRes = fn_ListarArchivosXml(lstArchivoNotaCredito, sRuta);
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
    /// Método para listar las notas de credito pdf
    /// </summary>
    /// <param name="lstArchivoNotaCredito"></param>
    /// <param name="ruta"></param>
    /// <returns></returns>
    private string fn_ListarArchivosPdf(List<ArchivoXML> lstArchivoNotaCredito, string ruta)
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
                    var validacion = (from archivo in lstArchivoNotaCredito
                                      where archivo.sCarpeta == System.IO.Path.GetFileNameWithoutExtension(objFile.Name) &&
                                          archivo.sNomArchivoPdf == objFile.Name
                                      select archivo).FirstOrDefault();

                    if (validacion == null)
                    {
                        //obtenemos el nombre de la carpeta que contiene el complemento
                        string[] arrRuta = objFile.FullName.Split('\\');
                        string sCarpetaCont = arrRuta[arrRuta.Length - 2];

                        //se crea una instancia para guardar la información del pdf
                        ArchivoXML objArchivoNotaCredito = new ArchivoXML();
                        objArchivoNotaCredito.sCarpetaCont = sCarpetaCont;
                        objArchivoNotaCredito.sCarpeta = System.IO.Path.GetFileNameWithoutExtension(objFile.Name);
                        objArchivoNotaCredito.sNomArchivoPdf = objFile.Name;
                        objArchivoNotaCredito.sRutaProyecto = objFile.DirectoryName;
                        //se agrega el objeto complemento a la lista
                        lstArchivoNotaCredito.Add(objArchivoNotaCredito);
                    }
                }
            }
            return "1";
        }
        catch (Exception ex)
        {
            //Exception no controlada al lista el archivo pdf
            return "Exception al listar las notas de credito pdf: " + ex.Message.ToString();
        }
    }
    /// <summary>
    /// Método para listar los complementos xml
    /// </summary>
    /// <param name="lstArchivoNotaCredito"></param>
    /// <param name="ruta"></param>
    /// <returns></returns>
    private string fn_ListarArchivosXml(List<ArchivoXML> lstArchivoNotaCredito, string ruta)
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
                    var validacion = (from archivo in lstArchivoNotaCredito
                                      where archivo.sCarpeta == System.IO.Path.GetFileNameWithoutExtension(objFile.Name) &&
                                          archivo.sNomArchivoXml == objFile.Name
                                      select archivo).FirstOrDefault();
                    if (validacion == null)
                    {
                        //buscamos si ya se guardo un pdf con el mismo nombre
                        ArchivoXML objArchivoNotaCredito = (from archivo in lstArchivoNotaCredito
                                                            where archivo.sCarpeta ==
                                                                  System.IO.Path.GetFileNameWithoutExtension(objFile.Name) &&
                                                                  System.IO.Path.GetFileNameWithoutExtension(archivo.sNomArchivoPdf) ==
                                                                  System.IO.Path.GetFileNameWithoutExtension(objFile.Name)
                                                            select archivo).FirstOrDefault();
                        //si no se guardó un pdf con el mismo nombre
                        if (objArchivoNotaCredito == null)
                        {
                            //obtenemos el nombre de la carpeta que contiene el complemento
                            string[] arrRuta = objFile.FullName.Split('\\');
                            string sCarpetaCont = arrRuta[arrRuta.Length - 2];

                            //se guarda el xml sin archivo pdf
                            objArchivoNotaCredito = new ArchivoXML();
                            objArchivoNotaCredito.sCarpetaCont = sCarpetaCont;
                            objArchivoNotaCredito.sCarpeta = System.IO.Path.GetFileNameWithoutExtension(objFile.Name);
                            objArchivoNotaCredito.sRutaXml = objFile.DirectoryName + "\\" + objFile.Name;
                            objArchivoNotaCredito.sNomArchivoXml = objFile.Name;
                            objArchivoNotaCredito.sRutaProyecto = objFile.DirectoryName;
                            lstArchivoNotaCredito.Add(objArchivoNotaCredito);
                            // }
                        }
                        else
                        {
                            //si ya se habia procesado el pdf se actualizan los atributos xml
                            objArchivoNotaCredito.sRutaXml = objFile.DirectoryName + "\\" + objFile.Name;
                            objArchivoNotaCredito.sNomArchivoXml = objFile.Name;
                        }
                    }
                }
            }
            return "1";
        }
        catch (Exception ex)
        {
            //Exception no controlada al listar el archivo xml
            return "Exception al listar las notas de credito xml: " + ex.Message.ToString();
        }
    }
    /// <summary>
    /// Método que valida que se puedan cargar las facturas de un zip
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <returns></returns>
    public string fn_ValidarNotaCreditoZip(NotaCredito objNotaCredito)
    {
        string sIcinoExito = "fa fa-check-circle fa-green-sm";
        string sIcinoError = "fa fa-exclamation-triangle fa-yellow-sm";
        string sDiv = "", sIcon = "";

        //valida que los nombres de los archivos coincida
        if (objNotaCredito.iResultadoArchivo != 0)
        {
            //validar que la factura no este cargada
            if (objNotaCredito.iResultadoNotaCredito != 0)
            {
                //valida que las fcaturas esten cargadas en el sistema
                if (objNotaCredito.iResultadoFacturas != 0)
                {
                    //valida cliente y proveedor de la factura
                    if (objNotaCredito.iResultadoCliente == 0 || objNotaCredito.iResultadoProveedor == 0)
                    {
                        //se agrega valerta de error
                        sIcon = sIcinoError;
                    }
                    else
                    {
                        //valida si existe alguna alerta
                        sIcon = (objNotaCredito.iResultadoCliente == 1 ? sIcinoExito : sIcinoError);
                    }
                    sDiv = "<div>" +
                        "<div class=\"text-center\">" +
                            "<span data-toggle=\"modal\" data-target=\"#dialogConfirmaCargaMultipleZIP\" " +
                            "class=\"" + sIcinoExito + "\" onclick=\"javascript:fn_ObtenerDatosNotaCreditoMultipleZip(" +
                                                                                                        "'" + (objNotaCredito.sMensajeFacturasHtml != null && objNotaCredito.sMensajeFacturasHtml != "" ? objNotaCredito.sMensajeFacturasHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago "'" + (objNotaCredito.sMensajeArchivoHtml != null ? objNotaCredito.sMensajeArchivoHtml.Replace("\"", "!") : "") + "'," +//mensaje proveedo
                                                                                                        "'" + (objNotaCredito.sMensajeArchivoHtml != null && objNotaCredito.sMensajeArchivoHtml != "" ? objNotaCredito.sMensajeArchivoHtml : "").Replace("\"", "!") + "'," +//mensaje proveedo
                                                                                                        "'" + (objNotaCredito.sMensajeNotaCreditoHtml != null && objNotaCredito.sMensajeNotaCreditoHtml != "" ? objNotaCredito.sMensajeNotaCreditoHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago
                                                                                                        "'" + (objNotaCredito.sMensajeClienteHtml != null && objNotaCredito.sMensajeClienteHtml != "" ? objNotaCredito.sMensajeClienteHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago
                                                                                                        "'" + (objNotaCredito.sMensajeProveedorHtml != null && objNotaCredito.sMensajeProveedorHtml != "" ? objNotaCredito.sMensajeProveedorHtml : "").Replace("\"", "!") + "'," +//mensaje proveedo
                                                                                                        "'" + (objNotaCredito.sUuid != null && objNotaCredito.sUuid != "" ? objNotaCredito.sUuid : "") + "'," +//mensaje uuid
                                                                                                        "'" + (objNotaCredito.fMonto != null ? objNotaCredito.fMonto : 0) + "'," +//mensaje monto
                                                                                                        "'" + (objNotaCredito.sMoneda != null && objNotaCredito.sMoneda != "" ? objNotaCredito.sMoneda : "No se pudo leer...") + "'," +

                                                                                                        "'" + (objNotaCredito.sFolio != null && objNotaCredito.sFolio != "No se pudo leer..." ? objNotaCredito.sFolio : "") + "');\"></span>" +//mensaje nocomplementopago   ////
                           "</div>" +
                          "</div>";
                }
                else
                {
                    sDiv = "<div>" +
                        "<div class=\"text-center\">" +
                            "<span data-toggle=\"modal\" data-target=\"#dialogConfirmaCargaMultipleZIP\" " +
                            "class=\"" + sIcinoError + "\" onclick=\"javascript:fn_ObtenerDatosNotaCreditoMultipleZip(" +
                                                                                                        "'" + (objNotaCredito.sMensajeFacturasHtml != null && objNotaCredito.sMensajeFacturasHtml != "" ? objNotaCredito.sMensajeFacturasHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago "'" + (objNotaCredito.sMensajeArchivoHtml != null ? objNotaCredito.sMensajeArchivoHtml.Replace("\"", "!") : "") + "'," +//mensaje proveedo
                                                                                                        "'" + (objNotaCredito.sMensajeArchivoHtml != null && objNotaCredito.sMensajeArchivoHtml != "" ? objNotaCredito.sMensajeArchivoHtml : "").Replace("\"", "!") + "'," +//mensaje proveedo
                                                                                                        "'" + (objNotaCredito.sMensajeNotaCreditoHtml != null && objNotaCredito.sMensajeNotaCreditoHtml != "" ? objNotaCredito.sMensajeNotaCreditoHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago
                                                                                                        "'" + (objNotaCredito.sMensajeClienteHtml != null && objNotaCredito.sMensajeClienteHtml != "" ? objNotaCredito.sMensajeClienteHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago
                                                                                                        "'" + (objNotaCredito.sMensajeProveedorHtml != null && objNotaCredito.sMensajeProveedorHtml != "" ? objNotaCredito.sMensajeProveedorHtml : "").Replace("\"", "!") + "'," +//mensaje proveedo
                                                                                                        "'" + (objNotaCredito.sUuid != null && objNotaCredito.sUuid != "" ? objNotaCredito.sUuid : "") + "'," +//mensaje uuid
                                                                                                        "'" + (objNotaCredito.fMonto != null ? objNotaCredito.fMonto : 0) + "'," +//mensaje monto
                                                                                                        "'" + (objNotaCredito.sMoneda != null && objNotaCredito.sMoneda != "" ? objNotaCredito.sMoneda : "No se pudo leer...") + "'," +

                                                                                                        "'" + (objNotaCredito.sFolio != null && objNotaCredito.sFolio != "No se pudo leer..." ? objNotaCredito.sFolio : "") + "');\"></span>" +//mensaje nocomplementopago   ////
                           "</div>" +
                          "</div>";
                }
            }
            else
            {
                sDiv = "<div>" +
                        "<div class=\"text-center\">" +
                            "<span data-toggle=\"modal\" data-target=\"#dialogConfirmaCargaMultipleZIP\" " +
                            "class=\"" + sIcinoError + "\" onclick=\"javascript:fn_ObtenerDatosNotaCreditoMultipleZip(" +
                                                                                                        "'" + (objNotaCredito.sMensajeFacturasHtml != null && objNotaCredito.sMensajeFacturasHtml != "" ? objNotaCredito.sMensajeFacturasHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago "'" + (objNotaCredito.sMensajeArchivoHtml != null ? objNotaCredito.sMensajeArchivoHtml.Replace("\"", "!") : "") + "'," +//mensaje proveedo
                                                                                                        "'" + (objNotaCredito.sMensajeArchivoHtml != null && objNotaCredito.sMensajeArchivoHtml != "" ? objNotaCredito.sMensajeArchivoHtml : "").Replace("\"", "!") + "'," +//mensaje proveedo
                                                                                                        "'" + (objNotaCredito.sMensajeNotaCreditoHtml != null && objNotaCredito.sMensajeNotaCreditoHtml != "" ? objNotaCredito.sMensajeNotaCreditoHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago
                                                                                                        "'" + (objNotaCredito.sMensajeClienteHtml != null && objNotaCredito.sMensajeClienteHtml != "" ? objNotaCredito.sMensajeClienteHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago
                                                                                                        "'" + (objNotaCredito.sMensajeProveedorHtml != null && objNotaCredito.sMensajeProveedorHtml != "" ? objNotaCredito.sMensajeProveedorHtml : "").Replace("\"", "!") + "'," +//mensaje proveedo
                                                                                                        "'" + (objNotaCredito.sUuid != null && objNotaCredito.sUuid != "" ? objNotaCredito.sUuid : "") + "'," +//mensaje uuid
                                                                                                        "'" + (objNotaCredito.fMonto != null ? objNotaCredito.fMonto : 0) + "'," +//mensaje monto
                                                                                                        "'" + (objNotaCredito.sMoneda != null && objNotaCredito.sMoneda != "" ? objNotaCredito.sMoneda : "No se pudo leer...") + "'," +

                                                                                                        "'" + (objNotaCredito.sFolio != null && objNotaCredito.sFolio != "No se pudo leer..." ? objNotaCredito.sFolio : "") + "');\"></span>" +//mensaje nocomplementopago   ////
                           "</div>" +
                          "</div>";
            }
        }
        else
        {
            sDiv = "<div>" +
                        "<div class=\"text-center\">" +
                            "<span data-toggle=\"modal\" data-target=\"#dialogConfirmaCargaMultipleZIP\" " +
                            "class=\"" + sIcinoError + "\" onclick=\"javascript:fn_ObtenerDatosNotaCreditoMultipleZip(" +
                                                                                                        "'" + (objNotaCredito.sMensajeFacturasHtml != null && objNotaCredito.sMensajeFacturasHtml != "" ? objNotaCredito.sMensajeFacturasHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago "'" + (objNotaCredito.sMensajeArchivoHtml != null ? objNotaCredito.sMensajeArchivoHtml.Replace("\"", "!") : "") + "'," +//mensaje proveedo
                                                                                                        "'" + (objNotaCredito.sMensajeArchivoHtml != null && objNotaCredito.sMensajeArchivoHtml != "" ? objNotaCredito.sMensajeArchivoHtml : "").Replace("\"", "!") + "'," +//mensaje proveedo
                                                                                                        "'" + (objNotaCredito.sMensajeNotaCreditoHtml != null && objNotaCredito.sMensajeNotaCreditoHtml != "" ? objNotaCredito.sMensajeNotaCreditoHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago
                                                                                                        "'" + (objNotaCredito.sMensajeClienteHtml != null && objNotaCredito.sMensajeClienteHtml != "" ? objNotaCredito.sMensajeClienteHtml : "").Replace("\"", "!") + "'," +//mensaje nocomplementopago
                                                                                                        "'" + (objNotaCredito.sMensajeProveedorHtml != null && objNotaCredito.sMensajeProveedorHtml != "" ? objNotaCredito.sMensajeProveedorHtml : "").Replace("\"", "!") + "'," +//mensaje proveedo
                                                                                                        "'" + (objNotaCredito.sUuid != null && objNotaCredito.sUuid != "" ? objNotaCredito.sUuid : "") + "'," +//mensaje uuid
                                                                                                        "'" + (objNotaCredito.fMonto != null ? objNotaCredito.fMonto : 0) + "'," +//mensaje monto
                                                                                                        "'" + (objNotaCredito.sMoneda != null && objNotaCredito.sMoneda != "" ? objNotaCredito.sMoneda : "No se pudo leer...") + "'," +

                                                                                                        "'" + (objNotaCredito.sFolio != null && objNotaCredito.sFolio != "No se pudo leer..." ? objNotaCredito.sFolio : "") + "');\"></span>" +//mensaje nocomplementopago   ////
                           "</div>" +
                          "</div>";
        }
        return sDiv;
    }

    /// <summary>
    /// Método para guardar el referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_AgregarFacturaNotaCredito(NotaCredito objNotaCredito)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_AgregarFacturaNotaCredito", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdNotaCredito", SqlDbType.Int, objNotaCredito.iIdNotaCredito.ToString());
                objConexion.agregarParametroSP("@arrIdFactura", SqlDbType.VarChar, objNotaCredito.arrIdFactura + ",");
                objConexion.agregarParametroSP("@iTotal", SqlDbType.Int, objNotaCredito.iTotal.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objNotaCredito.iResultado = 1;
                    objNotaCredito.sMensaje = "Facturas agregadas con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objNotaCredito.iResultado = 0;
                    objNotaCredito.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objNotaCredito.iResultado = 0;
                objNotaCredito.sMensaje = ex.Message;
            }
        }
    }
    /// <summary>
    /// Método para validar que el servicio NC no exista
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_ValidarServicioNotaCreditoExiste(NotaCredito objNotaCredito)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT COUNT(*) FROM tServicioNotaCreditoTemporal tsst WHERE tsst.idNotaCredito=" + objNotaCredito.iIdNotaCredito + " and tsst.idProvServicioConcepto=" + objNotaCredito.iIdServicio;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objNotaCredito.iResultado = int.Parse(sRes[1]);
        //Se retorna mensaje en caso de que el ciente ya este asignado
        objNotaCredito.sMensaje = "El servicio ya está asignado a la solicitud.";
    }
    /// <summary>
    /// Metodo para crear combo de servicio para el prorrateo
    /// </summary>
    /// <param name="objNotaCredito"></param>
    public void fn_CrearComboServicioProrrateo(NotaCredito objNotaCredito)
    {
        //Consulta para obtener datos
        string sQuery = "select distinct tpsc.idProvServicioConcepto, cs.cveSunServicio +' - '+ cs.descripcion  from tNotaCredito tnc inner join tNotaCreditoFactura tncf on tnc.idNotaCredito = tncf.idNotaCredito " +

                        " inner join tFactura tf on tncf.idFactura = tf.idFactura " +

                            " inner join  tServicioFactura tsf on tsf.idfactura = tf.idFactura " +

                                   " inner join tProvServicioConcepto tpsc on tsf.idProvServicioConcepto = tpsc.idProvServicioConcepto " +

                                   "	inner join cServicio cs on cs.idServicio = tpsc.idServicio	" +
                                " where" +
                                " tpsc.idProvServicioConcepto not in (select tt.idProvServicioConcepto from tServicioNotaCreditoTemporal tt where tt.idNotaCredito =" + objNotaCredito.iIdNotaCredito + " ) and " +

                                " tnc.idNotaCredito =" + objNotaCredito.iIdNotaCredito;
        //Se crea la variable para almacenar datos
        DataSet dsDatos;
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta la consulta para obtener los datos
        dsDatos = objConexion.ejecutarConsultaRegistroMultiplesDataSet(sQuery, "ServicioProrrateo");
        //Se verifica que se tengan datos
        if (dsDatos.Tables["ServicioProrrateo"].Rows.Count > 0)
        {
            //Se crea option vacío
            objNotaCredito.sContenido = "<option value=''></option>";
            //Se recorren los registros
            foreach (DataRow registro in dsDatos.Tables["ServicioProrrateo"].Rows)
            {
                objNotaCredito.sContenido += "<option value='" + registro[0] + "'>" + registro[1] + "</option>";
            }
        }
    }
    /// <summary>
    /// Metodo para guardar el servicio de la nota de credito
    /// </summary>
    /// <param name="objNotaCredito"></param>
    public void fn_GuardarServicioNotaCredito(NotaCredito objNotaCredito)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        //Se crea arreglo con atributos
        string[] arrAtributos = { "fMonto", "fMontoNotaCredito" };
        //Se crea la consulta
        string sQuery = "SELECT (SELECT SUM(tsst.total)+" + objNotaCredito.dMontoProrrateo + " FROM tServicioNotaCreditoTemporal tsst WHERE tsst.idNotaCredito=tst.idNotaCredito) AS fMontoTotal, monto AS fMontoNotaCredito FROM tNotaCredito tst WHERE tst.idNotaCredito=" + objNotaCredito.iIdNotaCredito;
        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<NotaCredito>(sQuery, arrAtributos, objNotaCredito);
        // objNotaCredito.fMontoTotal = objNotaCredito.fMontoServicio + objNotaCredito.fMontoTotal;
        //Se verifican totales
        if (objNotaCredito.fMonto > objNotaCredito.fMontoNotaCredito)
        {
            //Se retorna estado
            objNotaCredito.iResultado = 2;
            objNotaCredito.sMensaje = "La suma de los montos de servicios es superior al monto total de la Nota Credito";
        }
        else
        {
            // se ponen los valores en un datatable para pasarlo a BD
            objNotaCredito.fn_CargaTablaConcepto(objNotaCredito);
            //Se verifica existencia del SP
            string sRes1 = objConexion.generarSP("pa_GuardarServicioNotaCreditoProrrateo", 0);
            if (sRes1 == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@iIdNotaCredito", SqlDbType.Int, objNotaCredito.iIdNotaCredito.ToString());
                    objConexion.agregarParametroSP("@iIdProvServicioConcepto", SqlDbType.Int, objNotaCredito.iIdServicio.ToString());
                    objConexion.agregarParametroSP("@fMontoTotalServicio", SqlDbType.Float, objNotaCredito.dMontoProrrateo.ToString());
                    objConexion.agregarParametroSPTabla("@tServicioConcepto", objNotaCredito.dt_ConceptoXml);

                    //Se ejecuta el SP
                    sRes1 = objConexion.ejecutarProc();
                    if (sRes1 == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objNotaCredito.iResultado = 1;
                        objNotaCredito.sMensaje = "Servicio guardado con éxito";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objNotaCredito.iResultado = 0;
                        objNotaCredito.sMensaje = sRes1;
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objNotaCredito.iResultado = 0;
                    objNotaCredito.sMensaje = ex.Message;
                }
            }
        }


    }
    /// <summary>
    /// metodo para cargar tabla de concepto
    /// </summary>
    /// <param name="objNotaCredito"></param>
    /// <param name="idCarga"></param>
    public void fn_CargaTablaConcepto(NotaCredito objNotaCredito)
    {


        try
        {
            //columnas de la tabla conceptos
            string[] arrColumnasServicio = new string[] { "sDescripcion","sImporte","sValorUnitario",
                                                          "sUuid","sRfcProveedor","fTasa","fImporteTraslado","fTasaOCuotaTraslado","importeRetencion",
                                                            "tasaOCuotaRetencion","importeISR","tasaOCuotaISR","fCantidad","sClaveUnidad","descuento",
                                                            "importeIEPS","tasaOCuotaIEPS","iObjImp"};



            //tabla para guardar los conceptos y mandarlos a base de datos
            objNotaCredito.dt_ConceptoXml = new DataTable();
            //inatancia clase utilerias
            Utilerias objUtilerias = new Utilerias();
            //se construye la tabla servicio
            objUtilerias.fn_GeneraDataTable(objNotaCredito.dt_ConceptoXml, arrColumnasServicio);

            //se agregan los servicios a la tabla que se almacenará en base de datos
            objNotaCredito.dt_ConceptoXml.Rows.Add
                ("", this.oConcepto.fImporte, this.oConcepto.fValorUnitario,
                    "", "",
                    0, this.oConcepto.fImporteTraslado, this.oConcepto.fTasaOCuotaTraslado, this.oConcepto.fImporteRetencion, 
                    this.oConcepto.fTasaOCuotaRetencion, 0, 0, this.oConcepto.fCantidad, this.oConcepto.sClaveUnidad, 
                    this.oConcepto.fDescuento, this.oConcepto.fImporteIEPS, this.oConcepto.fTasaOCuotaIEPS,0);



            objNotaCredito.iResultado = 1;
            objNotaCredito.sMensaje = "Tabla Nota Credito creada correctamente.";
        }//fin try
        catch (Exception ex)
        {
            //error no esperado
            objNotaCredito.iResultado = 0;
            objNotaCredito.sMensaje = "Exception al pasar la información de la NotaCredito a la tabla: " + ex.Message.ToString();
        }
    }
    /// <summary>
    /// se elimina el servicio del prorrateo
    /// </summary>
    /// <param name="objNotaCredito"></param>
    public void fn_EliminarServicioNotaCredito(NotaCredito objNotaCredito)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "DELETE FROM tServicioNotaCreditoTemporal WHERE idNotaCredito =" + objNotaCredito.iIdNotaCredito + " AND idServicioNotaCreditoTemporal =" + objNotaCredito.iIdServicio;
        string sRes = objConexion.ejecutarComando(sQuery);
        //Se verifica el resultado
        if (sRes == "1")
        {
            //Se retorna el sResultado 
            objNotaCredito.iResultado = 1;
            //Se retorna mensaje de éxito
            objNotaCredito.sMensaje = "Servicio eliminado con éxito.";
        }
        else
        {
            //Se retorna el sResultado 
            objNotaCredito.iResultado = 0;
            //Se retorna mensaje de error
            objNotaCredito.sMensaje = sRes;
        }
    }
    /// <summary>
    /// se concela el prorrateo de la nota de credito
    /// </summary>
    /// <param name="objNotaCredito"></param>
    public void fn_CancelarProrrateoNotaCredito(NotaCredito objNotaCredito)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "DELETE FROM tServicioNotaCreditoTemporal WHERE idNotaCredito =" + objNotaCredito.iIdNotaCredito;
        string sRes = objConexion.ejecutarComando(sQuery);
        //Se verifica el resultado
        if (sRes == "1")
        {
            //Se retorna el sResultado 
            objNotaCredito.iResultado = 1;
            //Se retorna mensaje de éxito
            objNotaCredito.sMensaje = "Cancelación de prorrateo exitosa";
        }
        else
        {
            //Se retorna el sResultado 
            objNotaCredito.iResultado = 0;
            //Se retorna mensaje de error
            objNotaCredito.sMensaje = sRes;
        }
    }
    /// <summary>
    /// metodo para obteber el concepto del servicio
    /// </summary>
    /// <param name="objNotaCredito"></param>
    public void fn_ObtenerConceptoServicio(NotaCredito objNotaCredito)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "select top 1 cc.concepto  from " +
                            " tProvServicioConcepto tpsc " +
                             " inner join cConcepto cc on tpsc.idConcepto = cc.idConcepto " +
                                   " where tpsc.idProvServicioConcepto = " + objNotaCredito.iIdServicio;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se verifica el resultado
        if (sRes[0] == "1")
        {
            //Se retorna el sResultado 
            objNotaCredito.sContenido = sRes[1];
            objNotaCredito.iResultado = 1;
            //Se retorna mensaje de éxito
            objNotaCredito.sMensaje = "Concepto consultado con éxito.";
        }
        else
        {
            //Se retorna el sResultado 
            objNotaCredito.iResultado = 0;
            //Se retorna mensaje de error
            objNotaCredito.sMensaje = sRes[1];
        }
    }
    /// <summary>
    /// metodo para obtener la suma del servicio
    /// </summary>
    /// <param name="objNotaCredito"></param>
    public void fn_ObtenerSumaServicio(NotaCredito objNotaCredito)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "select  '$' + CONVERT(VARCHAR(100), convert(money,SUM(tsst.total)), 1)  from tServicioNotaCreditoTemporal tsst where tsst.idNotaCredito =" + objNotaCredito.iIdNotaCredito;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se verifica el resultado
        if (sRes[0] == "1")
        {
            //Se retorna el sResultado 
            objNotaCredito.sContenido = sRes[1];
            objNotaCredito.iResultado = 1;
            //Se retorna mensaje de éxito
            objNotaCredito.sMensaje = "Suma consultado con éxito.";
        }
        else
        {
            //Se retorna el sResultado 
            objNotaCredito.iResultado = 0;
            //Se retorna mensaje de error
            objNotaCredito.sMensaje = sRes[1];
        }
    }
    /// <summary>
    /// Metodo para guardar el servicio de la nota de credito
    /// </summary>
    /// <param name="objNotaCredito"></param>
    public void fn_GuardarProrrateoNotaCredito(NotaCredito objNotaCredito)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        //Se crea arreglo de respuesta
        string[] sRes;
        //Se crea la consulta
        string sQuery = "select case when ( convert(decimal(18,5),SUM(tsst.total)) = (select convert(decimal(18,5),tn.monto)  from tNotaCredito tn where idNotaCredito=tsst.idNotaCredito))" +
                            " then '1'	else '0'   end  from tServicioNotaCreditoTemporal tsst where tsst.idNotaCredito =" + objNotaCredito.iIdNotaCredito + " group by idNotaCredito";
        //Se ejecuta el método para obtener datos
        sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        // objNotaCredito.fMontoTotal = objNotaCredito.fMontoServicio + objNotaCredito.fMontoTotal;
        //Se verifican totales
        if (sRes[1] == "1")
        {
            //Se verifica existencia del SP
            string sRes1 = objConexion.generarSP("pa_GuardarProrrateoNotaCredito", 0);
            if (sRes1 == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@iIdNotaCredito", SqlDbType.Int, objNotaCredito.iIdNotaCredito.ToString());
                    //Se ejecuta el SP
                    sRes1 = objConexion.ejecutarProc();
                    if (sRes1 == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objNotaCredito.iResultado = 1;
                        objNotaCredito.sMensaje = "Prorrateo realizado con éxito";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objNotaCredito.iResultado = 0;
                        objNotaCredito.sMensaje = sRes1;
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objNotaCredito.iResultado = 0;
                    objNotaCredito.sMensaje = ex.Message;
                }
            }
        }
        else
        {
            //Se retorna estado
            objNotaCredito.iResultado = 2;
            objNotaCredito.sMensaje = "La suma de los montos de servicios es menor al total de la nota credito";

        }


    }
    /// <summary>
    /// metodo para obtener estatus si es rechazada por ss
    /// </summary>
    /// <param name="objNotaCredito"></param>
    public void fn_ObtenerEstatusNotaCreditoRechazada(NotaCredito objNotaCredito)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar si es una NotaCredito en estatus rechazada por SS
        string sQuery = "select case when (tf.idEstatusNotaCredito  in (11)) then " +
                                 "0  else 1  end " +
                             "FROM tNotaCredito tf where " +
                             " tf.idNotaCredito = " + objNotaCredito.iIdNotaCredito;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

        /// poner mensaje que toca por el error que existe, consultar EN REFERENCIA ION y en cuentas Por Pagar ION
        int iRes = int.Parse(sRes[1]);
        string sMensaje = "";
        if (iRes == 0)
        { // la NotaCredito esta en estatus rechazada
          // variable para devolver mensaje

            // revisa si el error fue en cuentas por pagar
            sQuery = "select top 1 ION_FLAG from tCuentasPorPagar_ION where numFactura  = " +
                                        "(select serie + folio from tNotaCredito where idNotaCredito = " + objNotaCredito.iIdNotaCredito + " ) order by idCuentasPorPagar_ION desc ";
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // checa si hay resultado
            int.TryParse(sRes[1], out iRes);
            if (iRes == 2) // El ion_Flag esta en 2, rechazado
            {
                // revisa el error fue en NotaCredito directa 
                sQuery = "select top 1 ION_FLAG from tFacturaDirectaCompras_ION where numFactura  = " +
                                   "(select serie + folio from tNotaCredito where idNotaCredito = " + objNotaCredito.iIdNotaCredito + ") order by idFacturaDirectaCompras_ION desc "; ;

                sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                if (int.Parse(sRes[1]) == 2) // El ion_Flag esta en 2, rechazado
                {
                    // el error tambien esta reflejado en cuentas por pagar
                    sMensaje = "Revisa en SUN System el error que se genero en el primer envio la Nota Credito a compras, " +
                        "¿Deseas volver a enviar la NotaCredito?";
                    iRes = 0;
                }
                else
                {
                    sMensaje = "Ocurrio un error en un envio previo de la cuenta por pagar a SUN Systems, " +
                                    "   ¿Deseas volver a enviar la Nota Credito? ";
                    iRes = 0;
                }
            }
            else
            {
                // se tiene un estatus conveniente en la NotaCredito
                iRes = 1;
            }

        }
        //Se retorna el sResultado 
        objNotaCredito.iResultado = iRes;
        objNotaCredito.sMensaje = sMensaje;
    }

    #region ASIGNAR SERVICIO FACTURAS
    public Resultado fn_ObtenerServicioFactura(int iIdServicioNotaCredito)
    {
        Resultado oResultado = new Resultado();
        try
        {
            Conexion oConexion = new Conexion();
            string sQuery = "";
            string sDatosServicioNC = "";

            sQuery = @"select csf.cveSunServicio + ' ' + csf.descripcion, cc.concepto, tsnc.iva, tsnc.subtotal, tsnc.total, isnull(csf.idServicio,0) as idServicio
                        from tServicioNotaCredito tsnc
                        inner join tProvServicioConcepto tpsc on tsnc.idProvServicioConcepto = tpsc.idProvServicioConcepto	
                        left join cServicio cs on tpsc.idServicio = cs.idServicio
                        inner join cConcepto cc on tpsc.idConcepto = cc.idConcepto
                        left join (select cs1.idServicio, tsnc1.idNotaCredito, cs1.cveSunServicio, cs1.descripcion, tsnc1.idServicioNotaCredito
			                        from tServicioFactura tsf 
			                        inner join tServicioNotaCreditoFactura tsncf on tsf.idFactura = tsncf.idFactura
			                        inner join tServicioNotaCredito tsnc1 on tsncf.idServicioNotaCredito = tsnc1.idServicioNotaCredito
			                        inner join tProvServicioConcepto tpsc on tsf.idProvServicioConcepto = tpsc.idProvServicioConcepto 
			                        inner join cServicio cs1 on tpsc.idServicio = cs1.idServicio and cs1.cveSunServicio like 'CGT%'
			                        group by cs1.idServicio, tsnc1.idNotaCredito, cs1.cveSunServicio, cs1.descripcion, tsnc1.idServicioNotaCredito) as csf 
                        on csf.idNotaCredito = tsnc.idNotaCredito and csf.idServicio = cs.idServicio and csf.idServicioNotaCredito = tsnc.idServicioNotaCredito
                        where tsnc.idServicioNotaCredito = " + iIdServicioNotaCredito;
            List<string> lstDatosServicioNC = oConexion.ejecutarConsultaRegistroMultiples(sQuery);

            //Medidas col-lg-2 col-md-2 col-sm-6 col-xs-12
            sDatosServicioNC = " <div class='col-lg-3'>" +
                                    "<label class='form-label'>Servicio</label><br>" +
                                    "<label id='hlblServicio'>" + lstDatosServicioNC[1] + "</label>" +
                                "</div>" +
                                " <div class='col-lg-4'>" +
                                    "<label class='form-label'>Concepto</label><br>" +
                                    "<label id='hlblConcepto'>" + lstDatosServicioNC[2] + "</label>" +
                                "</div>" +
                                "<div class='col-lg-1'>" +
                                    "<label class='form-label'>IVA</label><br>" +
                                    "<label id='hlblIVA'>" + lstDatosServicioNC[3] + "</label>" +
                                "</div>" +
                                " <div class='col-lg-2'>" +
                                    "<label class='form-label'>SubTotal</label><br>" +
                                    "<label id='hlblSubTotal'>" + lstDatosServicioNC[4] + "</label>" +
                                "</div>" +
                                "<div class='col-lg-2'>" +
                                    "<label class='form-label'>Total</label><br>" +
                                    "<label id='hlblTotal'>" + lstDatosServicioNC[5] + "</label>" +
                                "</div>" +
                                    "<label id='hlblIdServicioNotaCredito' class='form-label hidden'>" + iIdServicioNotaCredito + "</label>" +
                                    "<label id='hlblIdServicio' class='form-label hidden'>" + lstDatosServicioNC[6] + "</label>";

            oResultado.iResultado = 1;
            oResultado.sMensaje = sDatosServicioNC;
        }
        catch (Exception ex)
        {
            oResultado.iResultado = 0;
            oResultado.sMensaje = "Ocurrió un error al tratar de recuperar el servicio, favor de intentar nuevamente, !!si el error persiste comuníquese con el administrador!!";
        }
        return oResultado;
    }


    #region AGREGAR CONTROL FACTURAS
    /// <summary>
    /// Agregar Control para añadir facturas para dividir el monto de la Nota de Crédito.
    /// </summary>
    /// <param name="iContadorControl"></param>
    /// <returns></returns>
    public Resultado fnAgregarControlFactura(int iContadorControl)
    {
        Resultado oResultado = new Resultado();
        try
        {
            string sHTML = "";

            sHTML = @"<div id='divCF" + iContadorControl + @"' valor='" + iContadorControl + @"'> 
                        <div class='form-group col-xs-12 col-sm-12 col-md-6 col-lg-5'>
                            <label class='form-label'>Factura</label>
                            <input type='text' id='htxtAutocompleteFactura" + iContadorControl + @"' name='htxtAutocompleteFactura" + iContadorControl + @"' class='input-sm form-control' />
                            <label id='hlblIdFactura" + iContadorControl + @"' class='form-label hidden'></label>
                        </div>
                        <div class='form-group col-xs-12 col-sm-12 col-md-6 col-lg-4'>
                            <label class='form-label'>Monto</label>
                            <input type='number' id='htxtMontoFactura" + iContadorControl + @"' name='htxtMontoFactura" + iContadorControl + @"' class='input-sm form-control' />
                        </div>
                        <div class='form-group col-xs-12 col-sm-12 col-md-6 col-lg-1'>
                            <label class='form-label'>Quitar</label>
                            <span class='glyphicon glyphicon-minus' onclick='javascript:fn_QuitarControlFactura(" + iContadorControl + @")'></span>
                        </div>   
                        <div class='form-group col-xs-12 col-sm-12 col-md-6 col-lg-10'>
                            <label id='hlblMensajeFactura" + iContadorControl + @"' class='msnFactura fa-red-xs hidden'></label>
                        </div>
                    </div>";
            oResultado.iResultado = 1;
            oResultado.sMensaje = sHTML;
        }
        catch (Exception ex)
        {
            oResultado.iResultado = 0;
            oResultado.sMensaje = ex.Message;
        }
        return oResultado;
    }
    #endregion

    #region ASIGNAR SERVICIO FACTURAS
    /// <summary>
    /// Asignar los datos del Servicio de la Nota de Crédito.
    /// </summary>
    /// <param name="iIdServicioNotaCredito">Identificador del Servicio de la Nota de Crédito que será modidicado.</param>
    /// <param name="lstSeriviosNotaCredito">Listado de Facturas y Montos con lso que se debe especificar el servicio.</param>
    /// <returns></returns>
    public Resultado fn_AsignarServicioFactura(int iIdServicioNotaCredito, List<ServicioNotaCredito> lstSeriviosNotaCredito)
    {
        Resultado oResultado = new Resultado();
        try
        {
            oResultado.iResultado = 1;
            oResultado.sMensaje = "Montos Asignados Correctamente.";

            Conexion oConexion = new Conexion();
            string sQuery = "";
            string sDatosServicioNC = "";
            // Obtener Datos Servidio Nota Crédito.
            sQuery = @"select tsnc.iva, tsnc.subtotal, tsnc.total, tsnc.valorUnitario, tsnc.cantidad, tsnc.porcentajeIVA, isnull(tsncf.idFactura,0)
                        from tServicioNotaCredito tsnc
                        left join tServicioNotaCreditoFactura tsncf on tsnc.idServicioNotaCredito = tsncf.idServicioNotaCredito
                        where tsnc.idServicioNotaCredito = " + iIdServicioNotaCredito;
            List<string> lstDatosServicioNC = oConexion.ejecutarConsultaRegistroMultiples(sQuery);
            // Verificar Facturas.
            // Obtener Datos Factura.
            // Validar Montos Factura.
            // Calidad Montos Nota Crédito
            decimal dTotalDescontarSNC = 0;
            decimal dTotalFactura = 0;

            decimal dIvaNC = 0;
            decimal dSubtotalNC = 0;
            decimal dTotalNC = 0;
            decimal dValorUnitarioNC = 0;
            decimal dCantidadNC = 0;
            decimal dPorcentajeIVANC = 0;
            int iIdFacturaNC = 0;

            dIvaNC = decimal.Parse(lstDatosServicioNC[1]);
            dSubtotalNC = decimal.Parse(lstDatosServicioNC[2]);
            dTotalNC = decimal.Parse(lstDatosServicioNC[3]);
            dValorUnitarioNC = decimal.Parse(lstDatosServicioNC[4]);
            dCantidadNC = decimal.Parse(lstDatosServicioNC[5]);
            dPorcentajeIVANC = decimal.Parse(lstDatosServicioNC[6]);
            iIdFacturaNC = int.Parse(lstDatosServicioNC[7]);

            List<string> lstDatosFacturaNC;
            DataTable dtlServicioNC = new DataTable();

            dtlServicioNC.Columns.AddRange(new DataColumn[] {
                new DataColumn("iIdServicioNotaCredito", typeof(int)),
                new DataColumn("iIdFactura", typeof(int)),
                new DataColumn("dIva", typeof(decimal)),
                new DataColumn("dSubtotal", typeof(decimal)),
                new DataColumn("dTotal", typeof(decimal)),
                new DataColumn("dValorUnitario", typeof(decimal)),
                new DataColumn("dCantidad", typeof(decimal)),
                new DataColumn("bAfectaRegistro", typeof(decimal))
            });

            bool bFacturasAprobadas = true;
            foreach (ServicioNotaCredito oServicio in lstSeriviosNotaCredito)
            {
                bool bValidaServicio = true;
                sQuery = @"select SUM(tsf.total)
                            from tFactura tf
                            inner join tServicioFactura tsf on tf.idFactura = tsf.idFactura
                            inner join tProvServicioConcepto tpsc on tsf.idProvServicioConcepto = tpsc.idProvServicioConcepto
                            where tf.idFactura = " + oServicio.iIdFactura + @" and tpsc.idServicio = " + oServicio.iIdServicio + @"
                            group by tf.idFactura";
                lstDatosFacturaNC = oConexion.ejecutarConsultaRegistroMultiples(sQuery);
                dTotalFactura = decimal.Parse(lstDatosFacturaNC[1].ToString());

                // Calcula Valores Nuevos.
                // Se envia desde JS - oServicio.dTotal y se usa para calcular el resto e los valores.
                //oServicio.dIva = oServicio.dTotal * dPorcentajeIVANC;
                //oServicio.dSubtotal = oServicio.dTotal - oServicio.dIva;

                oServicio.dSubtotal = oServicio.dTotal / (1 + dPorcentajeIVANC);
                oServicio.dSubtotal = Decimal.Round(oServicio.dSubtotal, 2);
                oServicio.dIva = oServicio.dTotal - oServicio.dSubtotal;

                oServicio.dValorUnitario = oServicio.dTotal / dCantidadNC;
                oServicio.dCantidad = dCantidadNC;
                oServicio.bAfectaRegistro = 0;

                // Valida Datos. Cambiar a proceso de Validación.
                if (oServicio.dTotal > dTotalFactura)
                {
                    bValidaServicio = false;
                    bFacturasAprobadas = false;
                    oServicio.sMensaje = "El monto a descontar " + oServicio.dTotal + ", no puede superar el monto de la factura " + dTotalFactura + ".";
                }

                if (bValidaServicio)
                {
                    dtlServicioNC.Rows.Add(
                        oServicio.iIdServicioNotaCredito,
                        oServicio.iIdFactura,
                        oServicio.dIva,
                        oServicio.dSubtotal,
                        oServicio.dTotal,
                        oServicio.dValorUnitario,
                        oServicio.dCantidad,
                        oServicio.bAfectaRegistro
                        );

                    dTotalDescontarSNC += oServicio.dTotal;
                }
            }

            if (bFacturasAprobadas)
            {

                if (dTotalDescontarSNC > dTotalNC)
                {
                    oResultado.iResultado = 2;
                    bFacturasAprobadas = false;
                    oResultado.sMensaje = "El monto a descontar " + dTotalDescontarSNC + ", no puede superar el monto de la nota de crédito " + dTotalNC + ".";
                }
                else
                {

                    // Se define el resto de monto que sobra en el registro original, y se usa para calcular el resto e los valores.
                    dTotalNC = dTotalNC - dTotalDescontarSNC;
                    dIvaNC = dTotalNC * dPorcentajeIVANC;
                    dSubtotalNC = dTotalNC - dIvaNC;
                    dValorUnitarioNC = dTotalNC / dCantidadNC;
                    int bAfectaRegistro = 1;

                    dtlServicioNC.Rows.Add(
                            iIdServicioNotaCredito,
                            iIdFacturaNC,
                            dIvaNC,
                            dSubtotalNC,
                            dTotalNC,
                            dValorUnitarioNC,
                            dCantidadNC,
                            bAfectaRegistro
                            );
                }

                if (bFacturasAprobadas)
                {
                    // Registrar Facturas.
                    string sRes = oConexion.generarSP("pa_AsignarServicioNotaCredito", 0);
                    string[] sResOut = new string[2];
                    if (sRes == "1")
                    {
                        try
                        {
                            // Asignar los parametros del procedimiento almacenado.
                            oConexion.agregarParametroSP("@iIdUsuario", SqlDbType.Int, iIdUsuario.ToString());
                            oConexion.agregarParametroSPTabla("@tServicioNC", dtlServicioNC);
                            // Ejecuta proceso.
                            sResOut = oConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                            if (sResOut[0] == "1")
                            {
                                if (sResOut[1] == "1")
                                {
                                    oResultado.iResultado = 1;
                                    oResultado.sMensaje = "Servicios asignados correctamente.";
                                }
                                else
                                {
                                    oResultado.iResultado = 0;
                                    oResultado.sMensaje = "Ocurrió un error inesperado, favor de contactar al administrador";
                                }
                            }
                            else
                            {
                                oResultado.iResultado = 0;
                                oResultado.sMensaje = sResOut[0];
                            }
                        }
                        catch (Exception ex)
                        {
                            oResultado.iResultado = 0;
                            oResultado.sMensaje = ex.Message;
                        }
                    }
                }
            }
            else
            {
                {
                    oResultado.iResultado = 2;
                    oResultado.sMensaje = "Los montos por factura superan los datos originales.";
                }
            }
        }
        catch (Exception ex)
        {
            oResultado.iResultado = 0;
            oResultado.sMensaje = ex.Message;
        }
        return oResultado;
    }
    #endregion

    #region ASIGNAR FACTURA SERVICIO
    /// <summary>
    /// Relación un serviicio de la nota de credito con la factura selecionada.
    /// </summary>
    /// <param name="iIdServicioNotaCredito">Identificador del Servicio de la Nota de Crédito que será modidicado.</param>
    /// <param name="iIdFactura">Identificdor de la factura para relacionar al servicio.</param>
    /// <returns></returns>
    public Resultado fn_AsignarFacturaServicioNC(int iIdServicioNotaCredito, int iIdServicio, int iIdFactura)
    {
        Resultado oResultado = new Resultado();
        try
        {
            oResultado.iResultado = 1;
            oResultado.sMensaje = "Montos Asignados Correctamente.";

            Conexion oConexion = new Conexion();
            string sQuery = "";
            string sDatosServicioNC = "";
            // Obtener Datos Servidio Nota Crédito.
            sQuery = @"select tsnc.iva, tsnc.subtotal, tsnc.total, tsnc.valorUnitario, tsnc.cantidad, tsnc.porcentajeIVA, isnull(tsncf.idFactura,0)
                        from tServicioNotaCredito tsnc
                        left join tServicioNotaCreditoFactura tsncf on tsnc.idServicioNotaCredito = tsncf.idServicioNotaCredito
                        where tsnc.idServicioNotaCredito = " + iIdServicioNotaCredito;
            List<string> lstDatosServicioNC = oConexion.ejecutarConsultaRegistroMultiples(sQuery);
            // Verificar Facturas.
            // Obtener Datos Factura.
            // Validar Montos Factura.
            // Calidad Montos Nota Crédito
            decimal dTotalDescontarSNC = 0;
            decimal dTotalFactura = 0;

            decimal dIvaNC = 0;
            decimal dSubtotalNC = 0;
            decimal dTotalNC = 0;
            decimal dValorUnitarioNC = 0;
            decimal dCantidadNC = 0;
            decimal dPorcentajeIVANC = 0;
            int iIdFacturaNC = 0;

            dIvaNC = decimal.Parse(lstDatosServicioNC[1]);
            dSubtotalNC = decimal.Parse(lstDatosServicioNC[2]);
            dTotalNC = decimal.Parse(lstDatosServicioNC[3]);
            dValorUnitarioNC = decimal.Parse(lstDatosServicioNC[4]);
            dCantidadNC = decimal.Parse(lstDatosServicioNC[5]);
            dPorcentajeIVANC = decimal.Parse(lstDatosServicioNC[6]);
            iIdFacturaNC = int.Parse(lstDatosServicioNC[7]);

            List<string> lstDatosFacturaNC;
            DataTable dtlServicioNC = new DataTable();

            dtlServicioNC.Columns.AddRange(new DataColumn[] {
                new DataColumn("iIdServicioNotaCredito", typeof(int)),
                new DataColumn("iIdFactura", typeof(int)),
                new DataColumn("dIva", typeof(decimal)),
                new DataColumn("dSubtotal", typeof(decimal)),
                new DataColumn("dTotal", typeof(decimal)),
                new DataColumn("dValorUnitario", typeof(decimal)),
                new DataColumn("dCantidad", typeof(decimal)),
                new DataColumn("bAfectaRegistro", typeof(decimal))
            });

            bool bFacturasAprobadas = true;
            ServicioNotaCredito oServicio = new ServicioNotaCredito();
            oServicio.iIdFactura = iIdFactura;
            oServicio.iIdServicioNotaCredito = iIdServicioNotaCredito;
            oServicio.iIdServicio = iIdServicio;

            bool bValidaServicio = true;

            string sComplementoServicio = "";
            if (oServicio.iIdServicio == 0)
            {
                sComplementoServicio = "";
            }
            else
            {
                sComplementoServicio = @" and tpsc.idServicio = " + oServicio.iIdServicio + @" ";
            }

            sQuery = @"select SUM(tsf.total)
                            from tFactura tf
                            inner join tServicioFactura tsf on tf.idFactura = tsf.idFactura
                            inner join tProvServicioConcepto tpsc on tsf.idProvServicioConcepto = tpsc.idProvServicioConcepto
                            where tf.idFactura = " + oServicio.iIdFactura + sComplementoServicio + @"
                            group by tf.idFactura";
            lstDatosFacturaNC = oConexion.ejecutarConsultaRegistroMultiples(sQuery);
            dTotalFactura = decimal.Parse(lstDatosFacturaNC[1].ToString());

            // Calcula Valores Nuevos.
            // Se envia desde JS - oServicio.dTotal y se usa para calcular el resto e los valores.
            oServicio.dIva = oServicio.dTotal * dPorcentajeIVANC;
            oServicio.dSubtotal = oServicio.dTotal - oServicio.dIva;
            oServicio.dValorUnitario = oServicio.dTotal / dCantidadNC;
            oServicio.dCantidad = dCantidadNC;
            oServicio.bAfectaRegistro = 0;


            // Valida Datos. Cambiar a proceso de Validación.
            if (oServicio.dTotal > dTotalFactura && oServicio.iIdServicio != 0)
            {
                bValidaServicio = false;
                bFacturasAprobadas = false;
                oServicio.sMensaje = "El monto a descontar " + oServicio.dTotal + ", no puede superar el monto de la factura " + dTotalFactura + ".";
            }

            if (bValidaServicio)
            {
                dTotalDescontarSNC += oServicio.dTotal;
            }

            if (bFacturasAprobadas)
            {
                if (dTotalDescontarSNC > dTotalNC)
                {
                    oResultado.iResultado = 2;
                    bFacturasAprobadas = false;
                    oResultado.sMensaje = "El monto a descontar " + dTotalDescontarSNC + ", no puede superar el monto de la nota de crédito " + dTotalNC + ".";
                }
                else
                {

                    // Se define el resto de monto que sobra en el registro original, y se usa para calcular el resto e los valores.
                    dTotalNC = dTotalNC - dTotalDescontarSNC;
                    dIvaNC = dTotalNC * dPorcentajeIVANC;
                    dSubtotalNC = dTotalNC - dIvaNC;
                    dValorUnitarioNC = dTotalNC / dCantidadNC;

                }

                if (bFacturasAprobadas)
                {
                    // Registrar Facturas.
                    string sRes = oConexion.generarSP("pa_AsignarFacturaServicioNotaCredito", 0);
                    string[] sResOut = new string[2];
                    if (sRes == "1")
                    {
                        try
                        {
                            // Asignar los parametros del procedimiento almacenado.
                            oConexion.agregarParametroSP("@iIdUsuario", SqlDbType.Int, iIdUsuario.ToString());
                            oConexion.agregarParametroSP("@iIdServicioNotaCredito", SqlDbType.Int, oServicio.iIdServicioNotaCredito.ToString());
                            oConexion.agregarParametroSP("@iIdFactura", SqlDbType.Int, oServicio.iIdFactura.ToString());

                            // Ejecuta proceso.
                            sResOut = oConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                            if (sResOut[0] == "1")
                            {
                                if (sResOut[1] == "1")
                                {
                                    oResultado.iResultado = 1;
                                    oResultado.sMensaje = "Servicios asignados correctamente.";
                                }
                                else
                                {
                                    oResultado.iResultado = 0;
                                    oResultado.sMensaje = "Ocurrió un error inesperado, favor de contactar al administrador";
                                }
                            }
                            else
                            {
                                oResultado.iResultado = 0;
                                oResultado.sMensaje = sResOut[0];
                            }
                        }
                        catch (Exception ex)
                        {
                            oResultado.iResultado = 0;
                            oResultado.sMensaje = ex.Message;
                        }
                    }
                }
            }
            else
            {
                {
                    oResultado.iResultado = 2;
                    oResultado.sMensaje = "Los montos por factura superan los datos originales.";
                }
            }
        }
        catch (Exception ex)
        {
            oResultado.iResultado = 0;
            oResultado.sMensaje = ex.Message;
        }
        return oResultado;
    }
    #endregion

    #region DESCONTAR NOTA CREDITO OV
    /// <summary>
    /// Retirar los montos de las notas de credito de la Orden de Venta.
    /// </summary>
    /// <param name="sIdOrdenVenta">Identificador de la Orden de Venta para restar los montos de las notas de credito enlazadas a las facturas que la componen.</param>
    /// <returns>Resultado, iResultado=1 - Exito, 0-Error, sMensaje = Mensaje de repuesta conforme a la ejecución del proceso.</returns>
    public Resultado fn_DescontarNotasCredito(string sIdOrdenVenta)
    {
        Resultado oResultado = new Resultado();
        try
        {
            Conexion oConexion = new Conexion();
            string[] aAtributos = new string[] { "iIdFactura", "iIdServicio", "dSubtotal", "dIva", "dTotal" };
            //string sQuery = @"select tsncf.idFactura as iIdFactura, tpsc.idServicio as iIdServicio,
            //                    SUM(tsnc.subtotal) as dSubtotal, SUM(tsnc.iva) as dIva, SUM(tsnc.total) as dTotal
            //                    from tServicioNotaCredito tsnc
            //                    inner join tServicioNotaCreditoFactura tsncf on tsnc.idServicioNotaCredito = tsncf.idServicioNotaCredito
            //                    inner join tProvServicioConcepto tpsc on tsnc.idProvServicioConcepto = tpsc.idProvServicioConcepto
            //                    where idFactura in (select idFactura from tDetalleOrdenVenta tdov where tdov.idOrdenVenta = " + sIdOrdenVenta + @")
            //                    group by tsncf.idFactura, tpsc.idServicio                                
            //                    order by tsncf.idFactura, tpsc.idServicio";
            string sQuery = "select case when(desglosarIva=1)then '1' else '0' end from tOrdenVenta where idOrdenVenta = " + sIdOrdenVenta ;
            string[] sResult = oConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (sResult[1] == "1")
            {
                //sQuery = @"select tsncf.idFactura as iIdFactura, tpsc.idServicio as iIdServicio,
                //                SUM(tsnc.subtotal) as dSubtotal, SUM(tsnc.iva) as dIva, SUM(tsnc.total) as dTotal
                //                from tServicioNotaCredito tsnc
                //                inner join tServicioNotaCreditoFactura tsncf on tsnc.idServicioNotaCredito = tsncf.idServicioNotaCredito
                //                inner join tProvServicioConcepto tpsc on tsnc.idProvServicioConcepto = tpsc.idProvServicioConcepto
                //                where idFactura in (select idFactura from tDetalleOrdenVenta tdov where tdov.idOrdenVenta = " + sIdOrdenVenta + @")
                //                group by tsncf.idFactura, tpsc.idServicio
                //                order by tsncf.idFactura, tpsc.idServicio";
                sQuery = @"select tsncf.idFactura as iIdFactura,
                            CASE WHEN tnc.idCliente in(SELECT tcl.idCliente
									                            FROM tCliente tcl WHERE
											                            ((TRIM(tcl.rfc) IN (SELECT TRIM(tc.rfc)
																	                            FROM tComitente tc))) )
                            then 
	                            (SELECT idServicio FROM cServicio WHERE cveSunServicio = 'NCO000006')
                            else
	                            tpsc.idServicio
                            end
                            as iIdServicio,
                            SUM(tsnc.subtotal) as dSubtotal, SUM(tsnc.iva) as dIva, SUM(tsnc.total) as dTotal
                            from tServicioNotaCredito tsnc
                            inner join tNotaCredito tnc on tnc.idNotaCredito=tsnc.idNotaCredito
                            inner join tServicioNotaCreditoFactura tsncf on tsnc.idServicioNotaCredito = tsncf.idServicioNotaCredito
                            inner join tProvServicioConcepto tpsc on tsnc.idProvServicioConcepto = tpsc.idProvServicioConcepto
                            where idFactura in (select idFactura from tDetalleOrdenVenta tdov where tdov.idOrdenVenta = "+ sIdOrdenVenta + @")
                            group by tsncf.idFactura, tpsc.idServicio,tnc.idCliente
                            order by tsncf.idFactura, tpsc.idServicio,tnc.idCliente";
            }
            else
            {
                sQuery = @"select tsncf.idFactura as iIdFactura, tpsc.idServicio as iIdServicio,
                                ROUND(SUM(tsnc.total), 2) as dSubtotal, SUM(0) as dIva, ROUND(SUM(tsnc.total), 2) as dTotal
                                from tServicioNotaCredito tsnc
                                inner join tServicioNotaCreditoFactura tsncf on tsnc.idServicioNotaCredito = tsncf.idServicioNotaCredito
                                inner join tProvServicioConcepto tpsc on tsnc.idProvServicioConcepto = tpsc.idProvServicioConcepto
                                where idFactura in (select idFactura from tDetalleOrdenVenta tdov where tdov.idOrdenVenta = " + sIdOrdenVenta + @")
	                            group by tsncf.idFactura, tpsc.idServicio
                                order by tsncf.idFactura, tpsc.idServicio";
            }
            //string sQuery = @"if ((select desglosarIva from tOrdenVenta where idOrdenVenta = " + sIdOrdenVenta + @") = 1)
            //                begin
            //                 select tsncf.idFactura as iIdFactura, tpsc.idServicio as iIdServicio,
            //                 SUM(tsnc.subtotal) as dSubtotal, SUM(tsnc.iva) as dIva, SUM(tsnc.total) as dTotal
            //                 from tServicioNotaCredito tsnc
            //                 inner join tServicioNotaCreditoFactura tsncf on tsnc.idServicioNotaCredito = tsncf.idServicioNotaCredito
            //                 inner join tProvServicioConcepto tpsc on tsnc.idProvServicioConcepto = tpsc.idProvServicioConcepto
            //                 where idFactura in (select idFactura from tDetalleOrdenVenta tdov where tdov.idOrdenVenta = " + sIdOrdenVenta + @")
            //                 group by tsncf.idFactura, tpsc.idServicio                                
            //                 order by tsncf.idFactura, tpsc.idServicio
            //                end
            //                else
            //                begin
            //                 select tsncf.idFactura as iIdFactura, tpsc.idServicio as iIdServicio,
            //                 ROUND(SUM(tsnc.total),2) as dSubtotal, SUM(0) as dIva, ROUND(SUM(tsnc.total),2) as dTotal
            //                 from tServicioNotaCredito tsnc
            //                 inner join tServicioNotaCreditoFactura tsncf on tsnc.idServicioNotaCredito = tsncf.idServicioNotaCredito
            //                 inner join tProvServicioConcepto tpsc on tsnc.idProvServicioConcepto = tpsc.idProvServicioConcepto
            //                 where idFactura in (select idFactura from tDetalleOrdenVenta tdov where tdov.idOrdenVenta = " + sIdOrdenVenta + @")
            //                 group by tsncf.idFactura, tpsc.idServicio                                
            //                 order by tsncf.idFactura, tpsc.idServicio
            //                end";

            List<ServicioNotaCredito> lstServicioNotaCredito = new List<ServicioNotaCredito>();
            oConexion.ejecutaRecuperaObjetoLista<ServicioNotaCredito>(sQuery, aAtributos, lstServicioNotaCredito);

            aAtributos = new string[] { "iIdDetalleOrdenVenta", "iIdFactura", "iIdServicio",
                                        "dImporte", "dIVA", "dTotal", "dImporteConvertido", "dTipoCambio" };

            DataTable dtlDescuentoNotaCredito = new DataTable();
            dtlDescuentoNotaCredito.Columns.AddRange(new DataColumn[]{
                new DataColumn("iIdDetalleOrdenVenta", typeof(int)),
                new DataColumn("dImporte", typeof(decimal)),
                new DataColumn("dIVA", typeof(decimal)),
                new DataColumn("dTotal", typeof(decimal)),
                new DataColumn("dImporteConvertido", typeof(decimal))
            });

            foreach (ServicioNotaCredito oServicioNC in lstServicioNotaCredito)
            {
                sQuery = @"select tdov.idDetalleOrden as iIdDetalleOrdenVenta, tdov.idFactura as iIdFactura, tdov.idServicio as iIdServicio, 
                        tdov.importe as dImporte, tdov.iva as dIVA, tdov.total as dTotal, tdov.importeConvertido as dImporteConvertido,
                        tov.tipoCambio as dTipoCambio
                        from tOrdenVenta tov
                        inner join tDetalleOrdenVenta tdov on tov.idOrdenVenta = tdov.idOrdenVenta
                        where tov.idOrdenVenta = " + sIdOrdenVenta + @" and tdov.idFactura = " + oServicioNC.iIdFactura + @"
                        and tdov.idServicio = " + oServicioNC.iIdServicio + @"
                        order by tdov.idFactura, tdov.idServicio";
                List<DetalleOrdenVenta> lstDetalleOV = new List<DetalleOrdenVenta>();
                oConexion.ejecutaRecuperaObjetoLista<DetalleOrdenVenta>(sQuery, aAtributos, lstDetalleOV);

                decimal dImporteNC = 0; // dSubtotal
                decimal dIVANC = 0;
                decimal dTotalNC = 0;

                dImporteNC = oServicioNC.dSubtotal;
                dIVANC = oServicioNC.dIva;
                dTotalNC = oServicioNC.dTotal;

                foreach (DetalleOrdenVenta oDetalleOV in lstDetalleOV)
                {
                    if (dTotalNC == 0)
                    {
                        break; // Se desconto el monto total de la nota de credito. y ya no se realizaran ajustes en el resto de los registros de Factura-Servicio.
                    }
                    decimal dImporteOV = 0;
                    decimal dIVAOV = 0;
                    decimal dTotalOV = 0;
                    decimal dImporteConvertidoOV = 0;
                    // Importe - Subtotal.
                    dImporteOV = oDetalleOV.dImporte - dImporteNC;

                    if (dImporteOV < 0)
                    {
                        dImporteOV = 0;
                        //Se resta el importe de la OV de importe de la NC
                        dImporteNC = dImporteNC - oDetalleOV.dImporte;
                    }
                    else
                    {
                        dImporteNC = 0;
                    }
                    // IVA.
                    dIVAOV = oDetalleOV.dIVA - dIVANC;

                    if (dIVAOV < 0)
                    {
                        dIVAOV = 0;
                        dIVANC = dIVANC - oDetalleOV.dIVA;
                    }
                    else
                    {
                        dIVANC = 0;
                    }

                    // Total.
                    dTotalOV = oDetalleOV.dTotal - dTotalNC;

                    if (dTotalOV < 0)
                    {
                        dTotalOV = 0;
                        dTotalNC = dTotalNC - oDetalleOV.dTotal;
                    }
                    else
                    {
                        dTotalNC = 0;
                    }

                    dImporteConvertidoOV = dImporteOV * oDetalleOV.dTipoCambio;

                    dtlDescuentoNotaCredito.Rows.Add(
                        oDetalleOV.iIdDetalleOrdenVenta,
                        dImporteOV,
                        dIVAOV,
                        dTotalOV,
                        dImporteConvertidoOV
                        );
                }
            }

            if (dtlDescuentoNotaCredito.Rows.Count > 0)
            {
                // Enviar datatble a base de datos.
                #region EJECUTAR PROCEDIMIENTO
                // Establece conexión con Procedimiento.
                string sRes = oConexion.generarSP("pa_DescontarNotaCreditoOV", 0);
                // Variable obtener resultado del procedimiento.
                string[] sResOut;
                // Si el procedimiento esta disponible regresa 1.
                if (sRes == "1")
                {
                    // Agrega parámetros al procedimiento.
                    oConexion.agregarParametroSPTabla("@tDescuentoNotaCreditoOV", dtlDescuentoNotaCredito);
                    //Ejecutamos el procedimiento
                    sResOut = oConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[0] != "0")
                    {
                        if (sResOut[1] == "1")
                        {
                            oResultado.iResultado = 1;
                        }
                        else
                        {
                            // El procedimiento regreso resultado de error 
                            oResultado.iResultado = 0;
                        }
                    }
                    else
                    {
                        // No se logro ejectar el procedimiento.
                        oResultado.iResultado = 0;
                    }
                }
                else
                {
                    // El procedimiento no esta disponible.
                    oResultado.iResultado = 0;
                }
                #endregion
            }
        }
        catch (Exception ex)
        {
            oResultado.iResultado = 0;
            oResultado.sMensaje = ex.Message;
        }
        return oResultado;
    }
    #endregion

    #endregion

    #region fn_DesasignarFacturaNC
    /// <summary>
    /// Método para desasignar una factura de una referencia
    /// </summary>
    /// <param name="sIdFactura"></param>
    /// <param name="sIdNotaCredito"></param>
    /// <returns></returns>
    public Resultado fn_DesasignarFacturaNC(int iIdFactura, int iIdNotaCredito)
    {
        //Se instancian las clases
        Resultado oResultado = new Resultado();
        Conexion oConexion = new Conexion();
        //Se crea la consulta 
        string sQuery = "delete tNotaCreditoFactura where idNotaCredito="+iIdNotaCredito+" and idFactura="+iIdFactura;
        //Se ejecuta la consulta
        string sRes = oConexion.ejecutarComando(sQuery);
        //Se valida si la consulta se ejecuto de forma correcta
        if (sRes.Equals("1"))
        {
            //Se asigna mensaje de exito
            oResultado.sMensaje = "Factura desasignada correctamente";
            oResultado.iResultado = 1;
        }
        else
        {
            //Se asigna mensaje de error
            oResultado.sMensaje = "La Factura no fue posible desasignarla";
            oResultado.iResultado = 0;
        }

        //Se devuelve el objeto
        return oResultado;
    }
    #endregion

}