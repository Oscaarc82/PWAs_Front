using Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading;
using System.Web;
using System.Web.SessionState;

/// <summary>
/// Descripción breve de Tools
/// </summary>
public class Tools
{
    public string sResultado { get; private set; }
    public float fProgreso { get; set; }
    public string sFileName { get; set; }
    public bool fCompletado { get; set; }

    #region Datatable factura
    public DataTable dtbFactura { get; set; }
    public DataTable dtbServiciosFactura { get; set; }
    #endregion

    public List<string> lstErrores { get; set; }
    public string sHTMLError { get; set; }
    public int iResultado { get; set; }
    public string sMensaje { get; set; }
    public DataTable dtbResultado { get; set; }

    public string sNombreReporte { get; set; }
    public int iIdReporte { get; set; }
    public string sIdReporte { get; set; }

    public Tools()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    #region CARGA SALDOS INICIALES
    public void fn_GeneraSelectTablas(Tools objTools)
    {
        Utilerias objUtilerias = new Utilerias();
        objUtilerias.sQuery = @"SELECT ROW_NUMBER() OVER(ORDER BY tbls.name), tbls.name
                                FROM sys.tables tbls";
        objUtilerias.sNombre = "hsclTablas";
        objUtilerias.fn_GeneraCombobox(objUtilerias);
        objTools.sResultado = objUtilerias.sContenido;
    }

    private DataTable fn_ObtenerDtbExcel(Tools objTools, HttpContext oContext)
    {
        string sRuta = oContext.Server.MapPath("../../Documentos/Tools/" + objTools.sFileName.Split('.')[0] + "/" + objTools.sFileName);
        ExcelData objExcelData = new ExcelData(sRuta);
        return objExcelData.getData(true).CopyToDataTable();
    }

    private void fn_AumentarProgreso(HttpSessionState objSesion, float fProgresoAumentar)
    {
        float fProgreso = (float)objSesion["fProgresoCarga"];
        fProgreso += fProgresoAumentar;
        if (fProgreso >= 80)
            objSesion.Add("lstErrores", lstErrores);
        objSesion["fProgresoCarga"] = fProgreso;
    }

    public void fn_ProcesaArchivo(object arrParametros)
    {
        // Obtiene la informacion a utilizar, proveniente de base de datos y del excel cargado
        DataTable dtbExcel = fn_ObtenerDtbExcel(this, (HttpContext)((object[])arrParametros)[1]);
        // Quitar duplicados y vacios
        dtbExcel = (from row in dtbExcel.AsEnumerable()
                    where row.Field<object>(3) != null && !String.IsNullOrEmpty(row.Field<object>(3).ToString().Trim())
                    select row).CopyToDataTable();
        // Aumentar progreso en 10%
        fn_AumentarProgreso((HttpSessionState)((object[])arrParametros)[0], 10);
        // Obtener campos requeridos por SP facturas
        this.fn_ObtenerCamposFactura(dtbExcel);
        // Aumentar progreso en 10%
        fn_AumentarProgreso((HttpSessionState)((object[])arrParametros)[0], 10);
        // Obtener campos requeridos por SP Servicio facturas
        this.fn_ObtenerServiciosFactura(dtbExcel);
        // Aumentar progreso en 10%
        fn_AumentarProgreso((HttpSessionState)((object[])arrParametros)[0], 10);
        // Insertar las facturas
        this.fn_InsertarFacturas((HttpSessionState)((object[])arrParametros)[0]);
    }

    private void fn_InsertarFacturas(HttpSessionState objSesion)
    {
        lstErrores = new List<string>();
        // Calcular porcentaje que cada factura va a aumentar
        float fPorcentaje = 50.0f / this.dtbFactura.Rows.Count;
        foreach (DataRow objRow in this.dtbFactura.Rows)
        {
            // Insertar la factura
            string sInsertada = this.fn_InsertarFactura(objRow);
            while (sInsertada.Contains("pa_GuardarFacturaDesdeLQUI"))
            {
                sInsertada = this.fn_InsertarFactura(objRow);
                Thread.Sleep(5000);
            }
            // Si se inserto la factura inserta los servicios
            if (sInsertada == "1")
            {
                var oRes = from row in dtbServiciosFactura.AsEnumerable()
                           where row.Field<object>(0).ToString() == objRow[7].ToString()
                           select row;
                foreach (DataRow objRowServicio in oRes)
                {
                    sInsertada = this.fn_InsertarServiciosFactura(objRowServicio);
                    while (sInsertada.Contains("pa_GuardarServicioFacturaDesdeLQUI"))
                    {
                        sInsertada = this.fn_InsertarServiciosFactura(objRowServicio);
                        Thread.Sleep(5000);
                    }
                }
            }
            if (sInsertada != "1" && sInsertada != "2")
            {
                // Si hubo error se agrega al log
                lstErrores.Add("Error factura: " + objRow["sNoFactura"].ToString() + " " + sInsertada);
            }
            fn_AumentarProgreso(objSesion, fPorcentaje);
        }
        objSesion["lstErrores"] = lstErrores;
        objSesion["fCompletado"] = true;
    }

    private string fn_InsertarServiciosFactura(DataRow objRowServicioTarifa)
    {
        //Instanciamos clase de conexión
        Conexion oConexion = new Conexion();
        //Generamos el SP
        string sRes = oConexion.generarSP("pa_GuardarServicioFacturaDesdeLQUI", 0);
        //Creamos arreglo para guardar resultado del store
        string[] sResOut;
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {
            //Ejecutamos el procedimiento
            oConexion.agregarParametroSP("@sNoFactura", SqlDbType.VarChar, objRowServicioTarifa[0].ToString());
            oConexion.agregarParametroSP("@sCveServicio", SqlDbType.VarChar, objRowServicioTarifa[1].ToString());
            oConexion.agregarParametroSP("@fIVA", SqlDbType.Float, objRowServicioTarifa[2].ToString());
            oConexion.agregarParametroSP("@fRetencion", SqlDbType.Float, objRowServicioTarifa[3].ToString());
            oConexion.agregarParametroSP("@fSubtotal", SqlDbType.Float, objRowServicioTarifa[4].ToString());
            oConexion.agregarParametroSP("@fTotal", SqlDbType.Float, objRowServicioTarifa[5].ToString());
            oConexion.agregarParametroSP("@fDescuento", SqlDbType.Float, objRowServicioTarifa[6].ToString());
            oConexion.agregarParametroSP("@fPorcentajeIva", SqlDbType.Float, objRowServicioTarifa[7].ToString());
            oConexion.agregarParametroSP("@sSerie", SqlDbType.VarChar, objRowServicioTarifa[8].ToString());
            sResOut = oConexion.ejecutarProcOUTPUT_INT("@iResOut");




            return sResOut[0].ToString();
        }
        else
        {
            return "Error al generar el procedimiento pa_GuardarServicioFacturaDesdeLQUI no existe";
        }

    }

    private string fn_InsertarFactura(DataRow objRowTarifa)
    {
        //Instanciamos clase de conexión
        Conexion oConexion = new Conexion();
        //Generamos el SP
        string sRes = oConexion.generarSP("pa_GuardarFacturaDesdeLQUI", 0);
        //Creamos arreglo para guardar resultado del store
        string[] sResOut;
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {
            // Se obtiene objeto datetime
            DateTime objTime;
            try
            {
                objTime = Convert.ToDateTime(objRowTarifa[0].ToString());
            }
            catch (Exception e)
            {
                // Ajustar fecha
                string sFecha = objRowTarifa[0].ToString().Substring(0, 10);
                try
                {
                    objTime = DateTime.ParseExact(sFecha, "dd-MM-yyyy",
                                    CultureInfo.InvariantCulture);
                }
                catch (Exception ex)
                {
                    try
                    {
                        objTime = DateTime.ParseExact(sFecha, "yyyy-dd-MM",
                                    CultureInfo.InvariantCulture);
                    }
                    catch
                    {
                        objTime = DateTime.ParseExact(sFecha, "yyyy-MM-dd",
                                CultureInfo.InvariantCulture);
                    }
                }
            }
            //Ejecutamos el procedimiento
            oConexion.agregarParametroSP("@dFechaFactura", SqlDbType.VarChar, objTime.ToString("o").Substring(0, 19));
            oConexion.agregarParametroSP("@fMonto", SqlDbType.Float, objRowTarifa[1].ToString());
            oConexion.agregarParametroSP("@sPais", SqlDbType.VarChar, objRowTarifa[2].ToString());
            oConexion.agregarParametroSP("@sRFCProveedor", SqlDbType.VarChar, objRowTarifa[3].ToString());
            oConexion.agregarParametroSP("@sRefAdministrativa", SqlDbType.VarChar, objRowTarifa[4].ToString());
            oConexion.agregarParametroSP("@sUUID", SqlDbType.VarChar, objRowTarifa[5].ToString());
            oConexion.agregarParametroSP("@sMoneda", SqlDbType.VarChar, objRowTarifa[6].ToString());
            oConexion.agregarParametroSP("@sNoFactura", SqlDbType.VarChar, objRowTarifa[7].ToString());
            oConexion.agregarParametroSP("@sSerie", SqlDbType.VarChar, objRowTarifa[8].ToString());
            oConexion.agregarParametroSP("@sRFCCliente", SqlDbType.VarChar, objRowTarifa[9].ToString());
            oConexion.agregarParametroSP("@fIva", SqlDbType.Float, objRowTarifa[10].ToString());
            oConexion.agregarParametroSP("@fRetencion", SqlDbType.Float, objRowTarifa[11].ToString());
            oConexion.agregarParametroSP("@fSubtotal", SqlDbType.Float, objRowTarifa[12].ToString());
            oConexion.agregarParametroSP("@fDescuento", SqlDbType.Float, objRowTarifa[13].ToString());
            oConexion.agregarParametroSP("@sFormaPago", SqlDbType.VarChar, objRowTarifa[14].ToString());
            oConexion.agregarParametroSP("@sMetodoPago", SqlDbType.VarChar, objRowTarifa[15].ToString());
            oConexion.agregarParametroSP("@sRefOperativa", SqlDbType.VarChar, objRowTarifa[16].ToString());
            sResOut = oConexion.ejecutarProcOUTPUT_INT("@iResOut");
            if (sResOut[1] == "1")
            {
                return sResOut[1].ToString();
            }
            else
            {
                if (sResOut[1] == "2")
                {
                    return sResOut[1].ToString();
                }
                else
                {

                    return sResOut[0].ToString();
                }
            }
        }
        return "Error al generar el procedimiento pa_GuardarFacturaDesdeLQUI";
    }

    private void fn_ObtenerCamposFactura(DataTable dtbExcel)
    {
        this.dtbFactura = new DataTable();
        dtbFactura.Columns.AddRange(
            new DataColumn[] {
                new DataColumn("dFechaFactura"),
                new DataColumn("fMonto"),
                new DataColumn("sPais"),
                new DataColumn("sRFCProveedor"),
                new DataColumn("sRefAdministrativa"),
                new DataColumn("sUUID"),
                new DataColumn("sMoneda"),
                new DataColumn("sNoFactura"),
                new DataColumn("sSerie"),
                new DataColumn("sRFCCliente"),
                new DataColumn("fIva"),
                new DataColumn("fRetencion"),
                new DataColumn("fSubtotal"),
                new DataColumn("fDescuento"),
                new DataColumn("sFormaPago"),
                new DataColumn("sMetodoPago"),
                new DataColumn("sRefOperativa")
            }
        );
        var res = from row in dtbExcel.AsEnumerable()
                  let array = new object[]
                  {
                            row.Field<object>(8),
                            row.Field<object>(14),
                            row.Field<object>(18),
                            row.Field<object>(5),
                            row.Field<object>(0),
                            row.Field<object>(7),
                            row.Field<object>(9),
                            row.Field<object>(3),
                            row.Field<object>(4),
                            row.Field<object>(6),
                            row.Field<object>(11),
                            row.Field<object>(12),
                            row.Field<object>(10),
                            row.Field<object>(13),
                            row.Field<object>(15),
                            row.Field<object>(17),
                            row.Field<object>(2)
                  }
                  select array;

        foreach (object[] item in res)
        {
            string[] arrRes = new string[17];
            if (item[3] == null || item[3].ToString() == "")
                break;
            if (item[0] == null || item[0].ToString().Trim() == "#N/D")
            {
                item[0] = "";
            }
            for (int i = 0; i < 17; i++)
            {
                if (item[i] == null)
                {
                    arrRes[i] = "";
                }
                else
                {
                    arrRes[i] = item[i].ToString();
                }

            }
            dtbFactura.Rows.Add(arrRes);
        }

        var ores = (from row in dtbFactura.AsEnumerable()
                    group row by new
                    {
                        sFechaFactura = row[0],
                        sPais = row[2],
                        sRFCProveedor = row[3],
                        sRefAdministrativa = row[4],
                        sUUID = row[5],
                        sMoneda = row[6],
                        sNoFactura = row[7],
                        sSerie = row[8],
                        sRFCCliente = row[9],
                        fDescuento = row[13],
                        sFormaPago = row[14],
                        sMetodoPago = row[15],
                        sRefOperativa = row[16],
                    } into rowGroup
                    select new object[]
                    {
                  rowGroup.Key.sFechaFactura,
                  rowGroup.Sum(r => float.Parse(r.Field<object>(1).ToString())),
                  rowGroup.Key.sPais,
                  rowGroup.Key.sRFCProveedor,
                  rowGroup.Key.sRefAdministrativa,
                  rowGroup.Key.sUUID,
                  rowGroup.Key.sMoneda,
                  rowGroup.Key.sNoFactura,
                  rowGroup.Key.sSerie,
                  rowGroup.Key.sRFCCliente,
                  rowGroup.Sum(r => float.Parse(r.Field<object>(10).ToString())),
                  rowGroup.Sum(r => float.Parse(r.Field<object>(11).ToString())),
                  rowGroup.Sum(r => float.Parse(r.Field<object>(12).ToString())),
                  rowGroup.Sum(r => float.Parse(r.Field<object>(13).ToString())),
                  rowGroup.Key.sFormaPago,
                  rowGroup.Key.sMetodoPago,
                  rowGroup.Key.sRefOperativa
                    }).ToList();
        dtbFactura.Rows.Clear();
        foreach (object[] row in ores)
        {
            dtbFactura.Rows.Add(row);
        }
    }

    private void fn_ObtenerServiciosFactura(DataTable dtbExcel)
    {
        this.dtbServiciosFactura = new DataTable();
        dtbServiciosFactura.Columns.AddRange(
            new DataColumn[] {
                new DataColumn("sNoFactura"),
                new DataColumn("sCveServicio"),
                new DataColumn("fIVA"),
                new DataColumn("fRetencion"),
                new DataColumn("fSubtotal"),
                new DataColumn("fTotal"),
                new DataColumn("fDescuento"),
                new DataColumn("fPorcentajeIva"),
                new DataColumn("sSerie")
            }
        );
        var res = from row in dtbExcel.AsEnumerable()
                      //where row.Field<object>(0).ToString().Trim() != "#N/A"
                  let array = new object[]
                  {
                            row.Field<object>(3),
                            row.Field<object>(20),
                            row.Field<object>(11),
                            row.Field<object>(12),
                            row.Field<object>(10),
                            row.Field<object>(14),
                            row.Field<object>(13),
                            row.Field<object>(30),
                            row.Field<object>(4)
                  }
                  select array;

        foreach (object[] item in res)
        {
            string[] arrRes = new string[9];
            if (item[0] == null || item[0].ToString() == "0")
                break;
            for (int i = 0; i < 9; i++)
            {
                if (item[i] == null)
                {
                    arrRes[i] = "";
                }
                else
                {
                    arrRes[i] = item[i].ToString();
                }

            }
            dtbServiciosFactura.Rows.Add(arrRes);
        }
    }
    #endregion

    #region CARGA ARCHIVO LATELEC
    /// <summary>
    /// Método para guardar la informacion del excel cargado por el usuario
    /// </summary>
    /// <param name="sNombre"></param>
    /// <param name="iIdUsuario"></param>
    /// <param name="iType">1=Carga Normal desde sistema 2=Carga desde WS automatica</param>
    /// <returns></returns>

    //Variable indentificadora para el tipo de hoja de excel
    string tipoTabla = "";
    public void fn_CargarArchivoProv(string sNombre, int iIdUsuario, int iType, Tools objTools)
    {
        objTools.lstErrores = new List<string>();
        //Se obtiene el archivo almacenado
        DataTable dtbAGuias;
        DataTable dtbImpo;
        DataTable dtbExpo;

        //Se llama el método para obtener las tablas
        Tuple<DataTable, DataTable, DataTable> objVariasTablas;
        objVariasTablas = fn_ObtenerTablaExcel(sNombre, iType);
        //Se asignan las tablas correspondientes
        dtbAGuias = objVariasTablas.Item1;
        dtbImpo = objVariasTablas.Item2;
        dtbExpo = objVariasTablas.Item3;

        // Quitar duplicados y vacios
        dtbAGuias = fn_QuitarVaciosTabla(dtbAGuias);
        dtbImpo = fn_QuitarVaciosTabla(dtbImpo);
        dtbExpo = fn_QuitarVaciosTabla(dtbExpo);

        //Se combina la informacion Version 1.2
        //Se extrae de Importacion datos para facturas en Asignacion de Guias
        dtbAGuias = fn_ObtenerInfoGuiaImp(dtbAGuias, dtbImpo);

        //Se carga la información por tabla Guias
        fn_GuardarInformacionBDUnica(dtbAGuias, iIdUsuario, objTools, 1);
        string[] arrResGuia = new string[2];
        arrResGuia[0] = objTools.iResultado.ToString();
        arrResGuia[1] = objTools.sMensaje.ToString();

        //Se carga la información por tabla Importacion
        fn_GuardarInformacionBDUnica(dtbImpo, iIdUsuario, objTools, 2);
        string[] arrResImpo = new string[2];
        arrResImpo[0] = objTools.iResultado.ToString();
        arrResImpo[1] = objTools.sMensaje.ToString();

        //Se carga la información por tabla Exportacion
        fn_GuardarInformacionBDUnica(dtbExpo, iIdUsuario, objTools, 3);
        string[] arrResExpo = new string[2];
        arrResExpo[0] = objTools.iResultado.ToString();
        arrResExpo[1] = objTools.sMensaje.ToString();

        //Se actualiza informacion rezagada,Esto no afecta en nada el proceso anterior
        fn_ActualizarInfoRezagada();

        //Se asigna mensaje global
        if (arrResGuia[0] == "1" && arrResImpo[0] == "1" && arrResExpo[0] == "1")
        {
            //Si todos pasaron se asigna resultado correcto
            objTools.iResultado = 1;
            objTools.sMensaje = "Información guardada de forma correcta";
        }
        else
        {
            //Se asigna error
            objTools.iResultado = 0;
            objTools.sMensaje = "Asignación Guias: " + arrResGuia[1] + ", Importación: " + arrResImpo[1] + ", Exportación:" + arrResExpo[1];
        }
        //Se crea la tabla a devolver si hay errores
        string sTabla = "<table class='table'> ";
        string alertEncabezadoError = "style = 'color: #8d6e09; background-color: #f4ce59; border-color: #bce8f1;''";
        sTabla += "<tr><th " + alertEncabezadoError + " style='width: 80px'>   Pestaña    </th>" +
                    "<th " + alertEncabezadoError + " style='width: 80px'>  Observacion  </th>" +
                 "</tr>";
        //Se valida si hay errores, sino se muestra mensaje correcto
        if (objTools.lstErrores.Count() > 0)
        {
            //Se llena la tabla con los errores
            foreach (string sElemento in objTools.lstErrores)
            {
                sTabla += "<tr>" + sElemento +
                        "</tr>";
            }
        }
        else
        {
            sTabla += "<tr><td> CARGADO </td><td> NO SE ENCONTRARON ERRORES </td></tr>";
        }
        //Se cierra la tabla
        sTabla += "</table> ";
        //Se setean los valores
        objTools.sHTMLError = sTabla;
        objTools.dtbResultado = null;
        //Se regresa el objeto
    }

    /// <summary>
    /// Método que regresa en tablas las hojas del libro de excel cargado
    /// </summary>
    /// <param name="sNombre"></param>
    /// <returns></returns>
    private Tuple<DataTable, DataTable, DataTable> fn_ObtenerTablaExcel(string sNombre, int iType)
    {
        string sRuta = "";
        string sCarpeta = "";
        //Se valida si el tipo 1=Carga normal 2=Carga WS
        if (iType == 1)
        {
            //Se crea la ruta donde esta el archivo
            sRuta = HttpContext.Current.Server.MapPath("../../Documentos/Tools/" + sNombre.Split('.')[0] + "/" + sNombre);
            sCarpeta = HttpContext.Current.Server.MapPath("../../Documentos/Tools/" + sNombre.Split('.')[0]);
        }
        else
        {
            //Se crea la ruta donde esta el archivo
            sRuta = HttpContext.Current.Server.MapPath("../Documentos/Tools/" + sNombre.Split('.')[0] + "/" + sNombre);
            sCarpeta = HttpContext.Current.Server.MapPath("../Documentos/Tools/" + sNombre.Split('.')[0]);
        }

        DataTable dtbAsignacionGuias;
        DataTable dtbImportacion;
        DataTable dtbExportacion;
        //Se abre el archivo con la ruta
        using (var stream = File.Open(sRuta, FileMode.Open, FileAccess.Read))
        {
            //Se leen los datos del excel
            using (var reader = ExcelReaderFactory.CreateOpenXmlReader(stream))
            {
                //Se convierte a tabla los datos
                var result = reader.AsDataSet();
                //Se asigna cada tabla obtenida a su correpondiente
                dtbAsignacionGuias = result.Tables[0];
                dtbImportacion = result.Tables[1];
                dtbExportacion = result.Tables[2];
            }
        }
        //Se elimina el archivo
        if (File.Exists(sRuta))
        {
            File.Delete(sRuta);
        }
        //Se elimina la carpeta
        if (Directory.Exists(sCarpeta))
        {
            Directory.Delete(sCarpeta);
        }
        //Se regresan las tablas con datos
        return Tuple.Create(dtbAsignacionGuias, dtbImportacion, dtbExportacion);
    }

    /// <summary>
    /// Método que permite quitar los espacios vacios al final y se quitan las 2 filas iniciales
    /// </summary>
    /// <param name="dtbTabla"></param>
    /// <returns></returns>
    private DataTable fn_QuitarVaciosTabla(DataTable dtbTabla)
    {
        //Se asigna la tabla con los datos especificos
        dtbTabla = (from row in dtbTabla.AsEnumerable()
                    where row.Field<object>(3) != null && !String.IsNullOrEmpty(row.Field<object>(3).ToString().Trim())
                    select row).CopyToDataTable();
        //Se recorre la tabla en busca de columnas vacias
        for (int columna = dtbTabla.Columns.Count - 1; columna > 0; columna--)
        {
            //Se valida que la columna en la primera fila si traiga datos
            if (dtbTabla.Rows[0][columna].ToString() == "")
            {
                dtbTabla.Columns.RemoveAt(columna);
            }
        }
        //Se regresa la tabla
        return dtbTabla;
    }

    /// <summary>
    /// Método que permite almacenar la información en Base de Datos
    /// </summary>
    /// <param name="dtbTablaInsert"></param>
    /// <param name="iIdUsuario"></param>
    /// <returns></returns>
    private void fn_GuardarInformacionBD(DataTable dtbTablaInsert, int iIdUsuario, Tools objTools)
    {
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        //Se crea el objeto a devolver
        string[] arrResultado = new string[2];
        try
        {
            fn_ConvertirTablaGeneral(objTools, dtbTablaInsert);
        }
        catch (Exception ex)
        {
            string sError = "<tr><th>" + tipoTabla + " </th>" +
                            "<th>Ocurrio un error al cargar los  datos de la pestaña mencionada, favor de revisar el conflicto y/o contactar al administrador.</th>" +
                            "</tr>";
            objTools.lstErrores.Add(sError);
            return;
        }

        //****Una vez llena la tabla se almacena en Base de datos
        //Se llama el procedure
        string sRes = objConexion.generarSP("pa_GuardarInformacionReporte", 0);
        //Se valida si existe el procedure
        if (sRes == "1")
        {
            //Se agregan los parametros que se van a recibir
            objConexion.agregarParametroSPTabla("@dtbInfoReporte", objTools.dtbResultado);
            objConexion.agregarParametroSP("@iIdUsuario", SqlDbType.Int, iIdUsuario.ToString());
            //Se ejecuta el proc
            //string[] sResOut = { "" };
            string[] sResOut = objConexion.ejecutarProcOUTPUT_STRING("@iResOut");
            //Se valida si se ejecuto correctamente
            if (sResOut[0] == "1")
            {
                //Se valida si el proc si guardo la info
                if (sResOut[1] == "1")
                {
                    //Se asigna exito
                    arrResultado[0] = "1";
                    arrResultado[1] = "Informacíon guardada con exito";
                }
                else
                {
                    //Se asigna error
                    arrResultado[0] = "0";
                    arrResultado[1] = "Ocurrio un error, favor de contactar al administrador";
                }
            }
            else
            {
                //Se asigna error
                arrResultado[0] = "0";
                arrResultado[1] = "Ocurrio un error, favor de contactar al administrador";
            }
        }
        else
        {
            //Se asigna el resultado
            arrResultado[0] = "0";
            arrResultado[1] = "No se encontro el procedimiento";
        }
        objTools.iResultado = int.Parse(arrResultado[0]); ;
        objTools.sMensaje = arrResultado[1];
    }

    /// <summary>
    /// Método que permite almacenar la información en Base de Datos Linea por Linea
    /// Esto consume menpos recursos que el merge de carga masiva
    /// </summary>
    /// <param name="dtbTablaInsert"></param>
    /// <param name="iIdUsuario"></param>
    /// <returns></returns>
    private void fn_GuardarInformacionBDUnica(DataTable dtbTablaInsert, int iIdUsuario, Tools objTools, int iTipo)
    {
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        string sError = "";
        //Se crea el objeto a devolver
        string[] arrResultado = new string[2];
        try
        {
            fn_ConvertirTablaGral(objTools, dtbTablaInsert, iTipo);
        }
        catch (Exception ex)
        {
            sError = "<tr><th>" + tipoTabla + " </th>" +
                            "<th>Ocurrio un error al cargar los  datos de la pestaña mencionada, favor de revisar el conflicto y/o contactar al administrador.</th>" +
                            "</tr>";
            objTools.lstErrores.Add(sError);
            return;
        }
        bool bDetalle = false;
        //Se recorre la tabla y se guardan por filas en BD
        foreach (DataRow sFila in objTools.dtbResultado.Rows)
        {
            //Se guarda la informacion
            bool bError = fn_GuardarDatosBDReporte(sFila, iIdUsuario);
            if (!bError)
            {
                sError = "<tr><th>" + tipoTabla + " </th>" +
                            "<th>Ocurrio un error al cargar los datos de la factura: " + sFila[0] + "</th>" +
                            "</tr>";
                objTools.lstErrores.Add(sError);
                bDetalle = bError;
            }
        }
        //Se asigna resultado
        if (bDetalle)
        {
            objTools.iResultado = 0;
            objTools.sMensaje = "Ocurrió un error al cargar alguna(s) factura(s)";
        }
        else
        {
            objTools.iResultado = 1;
            objTools.sMensaje = "Información guardada con exito";
        }
    }

    /// <summary>
    /// Método para cargar la informacion de una fila de la tabla que se carga del reporte
    /// </summary>
    /// <param name="sFilaInsertar">Fila con los datos correspondientes de la fila a inserta</param>
    /// <param name="iIdUsuario">Identificador del usuario que realiza la carga</param>
    /// <returns></returns>
    private bool fn_GuardarDatosBDReporte(DataRow sFilaInsertar, int iIdUsuario)
    {
        //Variable a retornar
        bool sRespuesta;
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        //Se llama el procedure
        string sRes = objConexion.generarSP("pa_GuardarInformacionReporteUnica", 0);
        //Se valida si existe el procedure
        if (sRes == "1")
        {
            //Se pasan los parametros
            objConexion.agregarParametroSP("@sFactura", SqlDbType.VarChar, sFilaInsertar[0].ToString());
            objConexion.agregarParametroSP("@sAerolinea", SqlDbType.VarChar, sFilaInsertar[1].ToString());
            objConexion.agregarParametroSP("@sCliente", SqlDbType.VarChar, sFilaInsertar[2].ToString());
            objConexion.agregarParametroSP("@sFecha", SqlDbType.VarChar, sFilaInsertar[3].ToString());
            objConexion.agregarParametroSP("@sGuiaMaster", SqlDbType.VarChar, sFilaInsertar[4].ToString());
            objConexion.agregarParametroSP("@sGuiaHouse", SqlDbType.VarChar, sFilaInsertar[5].ToString());
            objConexion.agregarParametroSP("@iBultos", SqlDbType.Int, sFilaInsertar[6].ToString());
            objConexion.agregarParametroSP("@fPeso", SqlDbType.Decimal, sFilaInsertar[7].ToString());
            objConexion.agregarParametroSP("@sFechaEntrada", SqlDbType.VarChar, sFilaInsertar[8].ToString());
            objConexion.agregarParametroSP("@sFechaSalida", SqlDbType.VarChar, sFilaInsertar[9].ToString());
            objConexion.agregarParametroSP("@fValorUSD", SqlDbType.Decimal, sFilaInsertar[10].ToString());
            objConexion.agregarParametroSP("@fValorMXN", SqlDbType.Decimal, sFilaInsertar[11].ToString());
            objConexion.agregarParametroSP("@fSubtotal", SqlDbType.Decimal, sFilaInsertar[12].ToString());
            objConexion.agregarParametroSP("@fIva", SqlDbType.Decimal, sFilaInsertar[13].ToString());
            objConexion.agregarParametroSP("@fTotal", SqlDbType.Decimal, sFilaInsertar[14].ToString());
            objConexion.agregarParametroSP("@iDiasAlmacenaje", SqlDbType.Int, sFilaInsertar[15].ToString());
            objConexion.agregarParametroSP("@fAlmacenaje", SqlDbType.Decimal, sFilaInsertar[16].ToString());
            objConexion.agregarParametroSP("@fPrevios", SqlDbType.Decimal, sFilaInsertar[17].ToString());
            objConexion.agregarParametroSP("@fManejo", SqlDbType.Decimal, sFilaInsertar[18].ToString());
            objConexion.agregarParametroSP("@fCustodia", SqlDbType.Decimal, sFilaInsertar[19].ToString());
            objConexion.agregarParametroSP("@fManejoValores", SqlDbType.Decimal, sFilaInsertar[20].ToString());
            objConexion.agregarParametroSP("@sInspeccionSeguridad", SqlDbType.VarChar, sFilaInsertar[21].ToString());
            objConexion.agregarParametroSP("@sRegimen", SqlDbType.VarChar, sFilaInsertar[22].ToString());
            objConexion.agregarParametroSP("@fManiobrasRecinto", SqlDbType.Decimal, sFilaInsertar[23].ToString());
            objConexion.agregarParametroSP("@iIdUsuario", SqlDbType.Int, iIdUsuario.ToString());

            string[] sResOut = objConexion.ejecutarProcOUTPUT_STRING("@iResOut");
            //Se valida si se ejecuto correctamente
            if (sResOut[0] == "1")
            {
                //Se valida si el proc si guardo la info
                if (sResOut[1] == "1")
                {
                    //Se asigna exito
                    sRespuesta = true;
                }
                else
                {
                    //Se asigna error
                    sRespuesta = false;
                }
            }
            else
            {
                sRespuesta = false;
            }
        }
        else
        {
            sRespuesta = false;
        }
        return sRespuesta;
    }

    /// <summary>
    /// Método para actualizar el identificador de la factura solo en caso de que no haya estado 
    /// en el momento a la carga de informacion del reporte
    /// </summary>
    private void fn_ActualizarInfoRezagada()
    {
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        //Se crea la consulta
        string sQuery = @"BEGIN TRY
			            UPDATE tcr
			            SET
			            idfactura=(SELECT tf.idfactura FROM tFactura tf WHERE
						            tf.serie+tf.nofactura=tcr.nofactura)
			            FROM tClienteReporte tcr
			            WHERE idFactura is null
		                END TRY
		                BEGIN CATCH

		                END CATCH";
        //Se ejecuta la consulta
        string sRes = objConexion.ejecutarComando(sQuery);
    }

    #region Convertir Tabla Anterior
    /// <summary>
    /// Método para convertir las tablas en una general con los parametros especificados
    /// </summary>
    /// <param name="dtbTablaInsert"></param>
    /// <returns></returns>
    private void fn_ConvertirTablaGeneral(Tools objTools, DataTable dtbTablaInsert)
    {
        //Se quita la primer fila
        dtbTablaInsert.Rows.RemoveAt(0);
        //Se crea la tabla
        DataTable tblGeneral = new DataTable();
        tblGeneral.Columns.AddRange(new DataColumn[]{
            new DataColumn("sFactura",              Type.GetType("System.String")),
            new DataColumn("sAerolinea",            Type.GetType("System.String")),
            new DataColumn("sCliente",              Type.GetType("System.String")),
            new DataColumn("sFecha",                Type.GetType("System.String")),
            new DataColumn("sGuiaMaster",           Type.GetType("System.String")),
            new DataColumn("sGuiaHouse",            Type.GetType("System.String")),
            new DataColumn("iBultos",               Type.GetType("System.Int32")),
            new DataColumn("fPeso",                 Type.GetType("System.Decimal")),
            new DataColumn("sFechaEntrada",         Type.GetType("System.String")),
            new DataColumn("sFechaSalida",          Type.GetType("System.String")),
            new DataColumn("fValorUSD",             Type.GetType("System.Decimal")),
            new DataColumn("fValorMXN",             Type.GetType("System.Decimal")),
            new DataColumn("fSubtotal",             Type.GetType("System.Decimal")),
            new DataColumn("fIva",                  Type.GetType("System.Decimal")),
            new DataColumn("fTotal",                Type.GetType("System.Decimal")),
            new DataColumn("iDiasAlmacenaje",       Type.GetType("System.Int32")),
            new DataColumn("fAlmacenaje",           Type.GetType("System.Decimal")),
            new DataColumn("fPrevios",              Type.GetType("System.Decimal")),
            new DataColumn("fManejo",               Type.GetType("System.Decimal")),
            new DataColumn("fCustodia",             Type.GetType("System.Decimal")),
            new DataColumn("fManejoValores",        Type.GetType("System.Decimal")),
            new DataColumn("sInspeccionSeguridad",  Type.GetType("System.String")),
            new DataColumn("sRegimen",              Type.GetType("System.String")),
        });



        //Variable de columnas
        int iColumnas = dtbTablaInsert.Columns.Count;
        //Se crea variable para object
        var sRes = from fila in dtbTablaInsert.AsEnumerable()
                   let arrFila = new object[] { "" }
                   select arrFila;//Registro nulo solo para inicializar la variable de forma correcta
        //Se valida cuantas columnas trae la tabla ya que asignacion de guias tiene menos que IMPO y EXPO
        if (iColumnas == 17)//Tabla asignacion guia
        {
            #region ObtenerColumnas
            //Se obtienen los datos de la tabla
            sRes = from fila in dtbTablaInsert.AsEnumerable()
                   let arrFila = new object[]
                   {
                        fila.Field<object>(0)!=null?fila.Field<object>(0):"",
                        fila.Field<object>(4),
                        fila.Field<object>(3),
                        fila.Field<object>(1),
                        fila.Field<object>(5),
                        fila.Field<object>(6),
                        0,//Bultos
                        fila.Field<object>(13),//Peso
                        fila.Field<object>(10),//FechaENtrada
                        fila.Field<object>(11),//FechaSalida
                        fila.Field<object>(14),//ValorUSD
                        fila.Field<object>(15),//ValorMXN
                        fila.Field<object>(7),//Subtotal
                        fila.Field<object>(8),//Iva
                        fila.Field<object>(9),//Total
                        fila.Field<object>(12),//Dias almacenaje
                        0,//Almacenaje
                        0,//previos
                        0,//manejo
                        0,//custodia
                        0,//manejo valores
                        "",//inspeccion seguridad
                        "NA"//regimen
                   }
                   select arrFila;
            tipoTabla = "Asignacion de Guia";
            #endregion
        }
        else if (iColumnas == 20)//IMPO
        {
            #region ObtenerColumnas
            //Se obtienen los datos de la tabla
            sRes = from fila in dtbTablaInsert.AsEnumerable()
                   let arrFila = new object[]
                   {
                           fila.Field<object>(0)!=null?fila.Field<object>(0):"",
                           fila.Field<object>(1),
                           fila.Field<object>(2),
                           "",
                           fila.Field<object>(3),
                           fila.Field<object>(4),
                           fila.Field<object>(5),
                           fila.Field<object>(6),
                           fila.Field<object>(7),
                           fila.Field<object>(8),
                           fila.Field<object>(9),
                           fila.Field<object>(10),
                           fila.Field<object>(11),
                           fila.Field<object>(12),
                           fila.Field<object>(13),
                           fila.Field<object>(14),
                           fila.Field<object>(15),
                           fila.Field<object>(16),
                           fila.Field<object>(17),
                           fila.Field<object>(18),
                           fila.Field<object>(19),
                           "","Imp"
                   }
                   select arrFila;
            tipoTabla = "Importacion";
            #endregion
        }
        else //EXPO
        {
            #region ObtenerColumnas
            //Se obtienen los datos de la tabla
            sRes = from fila in dtbTablaInsert.AsEnumerable()
                   let arrFila = new object[]
                   {
                           fila.Field<object>(0)!=null?fila.Field<object>(0):"",
                           fila.Field<object>(1),
                           fila.Field<object>(2),
                           "","",
                           fila.Field<object>(3),
                           fila.Field<object>(4),
                           fila.Field<object>(5),
                           fila.Field<object>(6),
                           fila.Field<object>(7),
                           fila.Field<object>(8),
                           fila.Field<object>(9),
                           fila.Field<object>(10),
                           fila.Field<object>(11),
                           fila.Field<object>(12),
                           0,0,0,
                           fila.Field<object>(13),
                           0,
                           fila.Field<object>(14),
                           fila.Field<object>(15),"Exp"
                   }
                   select arrFila;
            tipoTabla = "Exportacion";
            #endregion
        }

        //Variable de bandera
        bool bBandera = true;
        string sAeroLinea = "";
        string sGuiaHouse = "";

        //Se recorren los datos obtenidos
        foreach (object[] registro in sRes)
        {
            //Se crea variable para obtener los resultados por columna
            string[] sResultado = new string[tblGeneral.Columns.Count];
            DataRow fila = tblGeneral.NewRow();

            //Se recorre cada columna de la tabla
            for (int i = 0; i < tblGeneral.Columns.Count; i++)
            {
                //string sColummna = registro[i].ToString();

                //Se valida que la primera columna traiga factura
                //de no ser asi no se asignan los datos porque se trabaja con el no Factura
                if (i == 0)
                {
                    if (String.IsNullOrWhiteSpace(registro[i].ToString()))
                    {
                        bBandera = false;
                    }
                    else
                    {
                        bBandera = true;
                    }
                }
                sAeroLinea = i == 1 ? registro[i].ToString() : sAeroLinea;
                sGuiaHouse = i == 5 ? registro[i].ToString() : sGuiaHouse;

                //Registros en entero
                if (i == 6 || i == 15)
                {
                    if (String.IsNullOrEmpty(registro[i].ToString()))
                    {
                        fila[i] = 0;
                    }
                    else
                    {
                        fila[i] = int.Parse(registro[i].ToString());
                    }

                }
                else if (i == 8 || i == 9)
                {//Registros tipo fecha
                    if (String.IsNullOrEmpty(registro[i].ToString()))
                    {
                        fila[i] = "";
                    }
                    else
                    {
                        fila[i] = DateTime.Parse(registro[i].ToString()).ToString("yyyy-MM-dd");
                    }
                }
                else if (i == 7 || i == 10 || i == 11 || i == 12
                    || i == 13 || i == 14 || i == 16 || i == 17
                    || i == 18 || i == 19 || i == 20)//Registros decimales
                {
                    //Se valida si es nulo
                    if (String.IsNullOrEmpty(registro[i].ToString()))
                    {
                        fila[i] = 0;
                    }
                    else
                    {
                        fila[i] = decimal.Parse(registro[i].ToString());
                    }
                }
                else //Registros string
                {
                    fila[i] = registro[i];
                }

            }
            //Se valida si la bandera es verdadera y leer los demas campos
            if (bBandera)
            {
                //Se asigna la fila a la tabla
                tblGeneral.Rows.Add(fila);
            }
            else
            {
                string TablaError = "<tr><th>" + tipoTabla + " </th>" +
                    "                   <th>En la pestaña existe una Aero Linea: " + sAeroLinea + " y una Guia House: " + sGuiaHouse + " que no contiene " +
                                            "numero de factura.</th>" +
                                     "</tr>";

                objTools.lstErrores.Add(TablaError);
            }
        }
        objTools.dtbResultado = tblGeneral;

    }
    #endregion

    #region Convertir Tabla Nueva
    /// <summary>
    /// 
    /// </summary>
    /// <param name="objTools">Objeto que permite asignacion de la tabla y mensajes de error</param>
    /// <param name="dtbTablaInsert">Tabla de datos que contiene el excel</param>
    /// <param name="iTipo">1:Hoja Asignacion Guia, 2:Importación, 3:Exportación</param>
    private void fn_ConvertirTablaGral(Tools objTools, DataTable dtbTablaInsert, int iTipo)
    {
        //Se quita la primer fila que son nombres de encabezados(No se utilizan)
        dtbTablaInsert.Rows.RemoveAt(0);
        //Se crea la tabla generica
        DataTable tblGeneral = new DataTable();
        tblGeneral.Columns.AddRange(new DataColumn[]{
            new DataColumn("sFactura",              Type.GetType("System.String")),
            new DataColumn("sAerolinea",            Type.GetType("System.String")),
            new DataColumn("sCliente",              Type.GetType("System.String")),
            new DataColumn("sFecha",                Type.GetType("System.String")),
            new DataColumn("sGuiaMaster",           Type.GetType("System.String")),
            new DataColumn("sGuiaHouse",            Type.GetType("System.String")),
            new DataColumn("iBultos",               Type.GetType("System.Int32")),
            new DataColumn("fPeso",                 Type.GetType("System.Decimal")),
            new DataColumn("sFechaEntrada",         Type.GetType("System.String")),
            new DataColumn("sFechaSalida",          Type.GetType("System.String")),
            new DataColumn("fValorUSD",             Type.GetType("System.Decimal")),
            new DataColumn("fValorMXN",             Type.GetType("System.Decimal")),
            new DataColumn("fSubtotal",             Type.GetType("System.Decimal")),
            new DataColumn("fIva",                  Type.GetType("System.Decimal")),
            new DataColumn("fTotal",                Type.GetType("System.Decimal")),
            new DataColumn("iDiasAlmacenaje",       Type.GetType("System.Int32")),
            new DataColumn("fAlmacenaje",           Type.GetType("System.Decimal")),
            new DataColumn("fPrevios",              Type.GetType("System.Decimal")),
            new DataColumn("fManejo",               Type.GetType("System.Decimal")),
            new DataColumn("fCustodia",             Type.GetType("System.Decimal")),
            new DataColumn("fManejoValores",        Type.GetType("System.Decimal")),
            new DataColumn("sInspeccionSeguridad",  Type.GetType("System.String")),
            new DataColumn("sRegimen",              Type.GetType("System.String")),
            new DataColumn("fManiobrasRecinto",     Type.GetType("System.Decimal")),
        });



        //Variable de columnas
        int iColumnas = dtbTablaInsert.Columns.Count;
        //Se crea variable para object
        var sRes = from fila in dtbTablaInsert.AsEnumerable()
                   let arrFila = new object[] { "" }
                   select arrFila;//Registro nulo solo para inicializar la variable de forma correcta
        //Se valida cuantas columnas trae la tabla ya que asignacion de guias tiene menos que IMPO y EXPO
        //Se valida cual es el tipo de tabla que se cargara porque no tienen las mismas columnas
        switch (iTipo)
        {
            case 1:
                #region ObtenerColumnas Asignacion Guia
                //Se obtienen los datos de la tabla
                sRes = from fila in dtbTablaInsert.AsEnumerable()
                       let arrFila = new object[]
                       {
                        fila.Field<object>(0)??"",
                        fila.Field<object>(4),
                        fila.Field<object>(3),
                        fila.Field<object>(1),
                        fila.Field<object>(5),
                        fila.Field<object>(6),
                        0,//Bultos
                        fila.Field<object>(13),//Peso
                        fila.Field<object>(10),//FechaENtrada
                        fila.Field<object>(11),//FechaSalida
                        fila.Field<object>(14),//ValorUSD
                        fila.Field<object>(15),//ValorMXN
                        fila.Field<object>(7),//Subtotal
                        fila.Field<object>(8),//Iva
                        fila.Field<object>(9),//Total
                        fila.Field<object>(12),//Dias almacenaje
                        0,//Almacenaje
                        0,//previos
                        0,//manejo
                        0,//custodia
                        0,//manejo valores
                        "",//inspeccion seguridad
                        "NA",//regimen
                        0//Maniobras recinto fiscal
                       }
                       select arrFila;
                tipoTabla = "Asignacion de Guia";
                #endregion
                break;
            case 2:
                #region ObtenerColumnas Importacion
                //Se obtienen los datos de la tabla
                sRes = from fila in dtbTablaInsert.AsEnumerable()
                       let arrFila = new object[]
                       {
                           fila.Field<object>(0)??"",
                           fila.Field<object>(1),
                           fila.Field<object>(2),
                           "",
                           fila.Field<object>(3),
                           fila.Field<object>(4),
                           fila.Field<object>(5),
                           fila.Field<object>(6),
                           fila.Field<object>(7),
                           fila.Field<object>(8),
                           fila.Field<object>(9),
                           fila.Field<object>(10),
                           fila.Field<object>(11),
                           fila.Field<object>(12),
                           fila.Field<object>(13),
                           fila.Field<object>(14),
                           fila.Field<object>(15),
                           fila.Field<object>(16),
                           fila.Field<object>(17),
                           fila.Field<object>(18),
                           fila.Field<object>(19),
                           "","Imp",
                           0//Maniobras recinto fiscal
                       }
                       select arrFila;
                tipoTabla = "Importacion";
                #endregion
                break;
            case 3:
                #region ObtenerColumnas Exportacion
                //Se obtienen los datos de la tabla
                sRes = from fila in dtbTablaInsert.AsEnumerable()
                       let arrFila = new object[]
                       {
                           fila.Field<object>(0) ?? "",
                           fila.Field<object>(1),
                           fila.Field<object>(2),
                           "","",
                           fila.Field<object>(3),
                           fila.Field<object>(4),
                           fila.Field<object>(5),
                           fila.Field<object>(6),
                           fila.Field<object>(7),
                           fila.Field<object>(8),
                           fila.Field<object>(9),
                           fila.Field<object>(10),
                           fila.Field<object>(11),
                           fila.Field<object>(12),
                           0,0,0,
                           fila.Field<object>(13),
                           0,
                           fila.Field<object>(14),
                           iColumnas==17?fila.Field<object>(16):fila.Field<object>(15),
                           "Exp",
                           iColumnas==17?fila.Field<object>(15):0//Maniobras recinto fiscal
                       }
                       select arrFila;
                tipoTabla = "Exportacion";
                #endregion
                break;
        }

        //Variable de bandera
        bool bBandera = true;
        string sAeroLinea = "";
        string sGuiaHouse = "";

        //Se recorren los datos obtenidos
        foreach (object[] registro in sRes)
        {
            //Se crea variable para obtener los resultados por columna
            string[] sResultado = new string[tblGeneral.Columns.Count];
            DataRow fila = tblGeneral.NewRow();

            //Se recorre cada columna de la tabla
            for (int i = 0; i < tblGeneral.Columns.Count; i++)
            {
                //Se valida que la primera columna traiga factura
                //de no ser asi no se asignan los datos porque se trabaja con el no Factura
                if (i == 0)
                {
                    if (String.IsNullOrWhiteSpace(registro[i].ToString()))
                    {
                        bBandera = false;
                    }
                    else
                    {
                        bBandera = true;
                    }
                }
                sAeroLinea = i == 1 ? registro[i].ToString() : sAeroLinea;
                sGuiaHouse = i == 5 ? registro[i].ToString() : sGuiaHouse;

                //Registros en entero
                if (i == 6 || i == 15)
                {
                    if (String.IsNullOrEmpty(registro[i].ToString()))
                    {
                        fila[i] = 0;
                    }
                    else
                    {
                        fila[i] = int.Parse(registro[i].ToString());
                    }

                }
                else if (i == 8 || i == 9)
                {//Registros tipo fecha
                    if (String.IsNullOrEmpty(registro[i].ToString()))
                    {
                        fila[i] = "";
                    }
                    else
                    {
                        fila[i] = DateTime.Parse(registro[i].ToString()).ToString("yyyy-MM-dd");
                    }
                }
                else if (i == 7 || i == 10 || i == 11 || i == 12
                    || i == 13 || i == 14 || i == 16 || i == 17
                    || i == 18 || i == 19 || i == 20 || i == 23)//Registros decimales
                {
                    //Se valida si es nulo
                    if (registro[i] == null || String.IsNullOrEmpty(registro[i].ToString()))
                    {
                        fila[i] = 0;
                    }
                    else
                    {
                        fila[i] = decimal.Parse(registro[i].ToString());
                    }
                }
                else //Registros string
                {
                    fila[i] = registro[i];
                }

            }
            //Se valida si la bandera es verdadera y leer los demas campos
            if (bBandera)
            {
                //Se asigna la fila a la tabla
                tblGeneral.Rows.Add(fila);
            }
            else
            {
                string TablaError = "<tr><th>" + tipoTabla + " </th>" +
                    "                   <th>En la pestaña existe una Aero Linea: " + sAeroLinea + " y una Guia House: " + sGuiaHouse + " que no contiene " +
                                            "numero de factura.</th>" +
                                     "</tr>";

                objTools.lstErrores.Add(TablaError);
            }
        }
        objTools.dtbResultado = tblGeneral;

    }
    #endregion

    /// <summary>
    /// Método para comparar y asignar la informacion de Importacion en 
    /// Guia tomando en cuenta la Guia House
    /// </summary>
    /// <param name="dtbGuia">Tabla pestaña Asignación Guia</param>
    /// <param name="dtbImpo">Tabla pestaña Importación</param>
    /// <returns></returns>
    private DataTable fn_ObtenerInfoGuiaImp(DataTable dtbGuia, DataTable dtbImpo)
    {
        string sValorObtener = "";
        bool bBandera;
        //Se agregan 6 columnas vacias a la tabla Guia para guardar los datos
        dtbGuia.Columns.Add(new DataColumn("sFechaEntrada", typeof(string)));
        dtbGuia.Columns.Add(new DataColumn("sFechaDespacho", typeof(string)));
        dtbGuia.Columns.Add(new DataColumn("dAlamacenaje", typeof(string)));
        dtbGuia.Columns.Add(new DataColumn("iPeso", typeof(string)));
        dtbGuia.Columns.Add(new DataColumn("dValorUSD", typeof(string)));
        dtbGuia.Columns.Add(new DataColumn("dValorMXN", typeof(string)));
        //dtbGuia.Columns.Add(new DataColumn("No Aplica",         typeof(string))); //Esta columna solo se creo para diferencia Expo de Guia

        //Se recorre la tabla de Guia para asignar los datos faltantes
        foreach (DataRow dtFilaGuia in dtbGuia.Rows)
        {
            //Se asigna un valor defecto a la variable
            bBandera = false;

            //Se asigna el valor que se va a obtener
            sValorObtener = dtFilaGuia[6].ToString();

            //Se recorre la tabla de Impo
            foreach (DataRow dtFilaImp in dtbImpo.Rows)
            {
                //Cuando coincida el valor se asignan los datos
                if (sValorObtener == dtFilaImp[4].ToString())
                {
                    //Se asignan los datos faltantes
                    //Fecha Entrada
                    dtFilaGuia[10] = dtFilaImp[7].ToString();
                    //Fecha Despacho
                    dtFilaGuia[11] = dtFilaImp[8].ToString();
                    //Dias almacenaje
                    dtFilaGuia[12] = dtFilaImp[14].ToString();
                    //Peso Guia
                    dtFilaGuia[13] = dtFilaImp[6].ToString();
                    //Valor USD--Funcion en prueba descomentar y quitar el 0 si no funciona
                    dtFilaGuia[14] = "0";//dtFilaImp[9].ToString();
                    //Valor MXN--Funcion en prueba descomentar y quitar el 0 si no funciona
                    dtFilaGuia[15] = "0";//dtFilaImp[10].ToString();
                    bBandera = true;
                }
            }
            //Se valida si se obtuvo un resultado en la busqueda
            //Si no hubo coincidencias se asigna en vacio
            if (!bBandera)
            {
                dtFilaGuia[10] = "";
                dtFilaGuia[11] = "";
                dtFilaGuia[12] = "";
                dtFilaGuia[13] = "";
                dtFilaGuia[14] = "";
                dtFilaGuia[15] = "";
                //Se llena una lista con aquellos datos que no tenian
                //información para mandar un alerta
            }
        }
        return dtbGuia;
    }
    #endregion

    #region CARGA TRAFICO REFERENCIA
    /// <summary>
    /// Método para realizar updates en con un excel hacia la bd
    /// </summary>
    public void fn_ActualizarTrafico(string sNombre, string sEx)
    {
        string sRuta = HttpContext.Current.Server.MapPath("../../Documentos/OrdenesVenta/" + sNombre + sEx);
        ExcelData objExcelData = new ExcelData(sRuta);
        try
        {
            // Obtiene la informacion a utilizar, proveniente del excel cargado
            DataTable dtbExcel = objExcelData.getData(true).CopyToDataTable();
            //Se crean las variables que van a recibir la informacion cargada desde el excel 
            string refOpe = "", query = "", query2 = "", query3 = "", datos = "", datos2 = "", datos3 = "";
            string em = "", eh = "", pb = "", bu = "", dm = "", cm = "", mm = "", va = "", fa = "", ob = "";
            string sEmMaster = "", sEmHouse = "";
            string[] res;
            int iContadorPedimento = 0, iContadorSAdicional = 0, iContadorFTrans = 0;
            List<string> lista = new List<string>();
            List<string> listaErrores = new List<string>();
            //Se instancia la conexion a la bd
            Conexion objConexion = new Conexion();
            //Se instancia el pedimento
            Pedimento objPedimento = new Pedimento();
            //En este ciclo for se hace el recorrido del excel cargado que recorre cada renglon o linea horizontal de una matriz drbExcel
            //Tambien se hace la consulta de la referencia operativa cargada en excel y valida que exista.
            for (int i = 0; i < dtbExcel.Rows.Count; i++)
            {
                refOpe = dtbExcel.Rows[i][0].ToString();
                if (refOpe != "" && refOpe != null)
                {
                    query = "SELECT idSubReferencia FROM tSubReferencia WHERE refOperativa = '" + refOpe + "' and idEstatusReferencia not in(4,6,8,12,13)";
                    res = objConexion.ejecutarConsultaRegistroSimple(query);
                    //Se valida que la consulta se haya realizado con exito y encontro la referencia operativa cargada en excel
                    if (res[0] == "1" && res[1] != "")
                    {
                        try//Si hay error no debe afectar la carga de datos
                        {
                            //Se valida si ya se consulto el pedimento y no volver a hacerlo
                            if (!objPedimento.fn_ValidarConsulta(int.Parse(res[1])))
                            {
                                // Se realiza la consulta si no se ha consultado
                                objPedimento.fn_LeerPedimentoGlobal(int.Parse(res[1]));
                            }
                        }
                        catch { }

                        //En este ciclo for se recupera los datos provenientes del excel cargado el recorrido se hace de forma vertical o por columnas
                        //Tambien se asignan los datos racuperados a una lista
                        for (int j = 0; j < 11; j++)
                        {
                            var dat = dtbExcel.Rows[i][j].ToString();
                            lista.Add(dat);
                        }
                        //En este ciclo for se hace la validadcion y asignacion de los datos recuperados en la lista
                        //Si el valor del indice o lista es vacio omite la asignacion de valor a la variable responbable que obtendra el campo a actualizar en la bd
                        for (int z = 0; z < 11; z++)
                        {
                            switch (z)
                            {
                                case 1:
                                    //Sub Adicional 
                                    if (!String.IsNullOrWhiteSpace(lista[z]))
                                    {
                                        iContadorSAdicional++;
                                        em = "embarqueMaster = '" + lista[1] + "',";
                                        sEmMaster = lista[1];
                                    }
                                    else { em = ""; sEmMaster = ""; }
                                    break;
                                case 2:
                                    //Sub Adicional 
                                    if (!String.IsNullOrWhiteSpace(lista[z]))
                                    {
                                        iContadorSAdicional++;
                                        eh = "embarqueHouse = '" + lista[2] + "'";
                                        sEmHouse = lista[2];
                                    }
                                    else { eh = ""; sEmHouse = ""; }
                                    break;
                                case 3:
                                    //Pedimento
                                    if (!String.IsNullOrWhiteSpace(lista[z]))
                                    {
                                        iContadorPedimento++;
                                        pb = "tp.pesoBruto = " + lista[3] + ",";
                                    }
                                    else { pb = ""; }
                                    break;
                                case 4:
                                    //Pedimento
                                    if (!String.IsNullOrWhiteSpace(lista[z]))
                                    {
                                        iContadorPedimento++;
                                        bu = "tp.bulto = " + lista[4] + ",";
                                    }
                                    else { bu = ""; }
                                    break;
                                case 5:
                                    //Pedimento
                                    if (!String.IsNullOrWhiteSpace(lista[z]))
                                    {
                                        iContadorPedimento++;
                                        dm = "tp.descripcionMercancia = '" + lista[5] + "',";
                                    }
                                    else { dm = ""; }
                                    break;
                                case 6:
                                    //Pedimento
                                    if (!String.IsNullOrWhiteSpace(lista[z]))
                                    {
                                        iContadorPedimento++;
                                        cm = "tp.claseMercancia = '" + lista[6] + "',";
                                    }
                                    else { cm = ""; }
                                    break;
                                case 7:
                                    //Pedimento
                                    if (!String.IsNullOrWhiteSpace(lista[z]))
                                    {
                                        iContadorPedimento++;
                                        mm = "tp.marcaMercancia = '" + lista[7] + "',";
                                    }
                                    else { mm = ""; }
                                    break;
                                case 8:
                                    //Pedimento
                                    if (!String.IsNullOrWhiteSpace(lista[z]))
                                    {
                                        iContadorPedimento++;
                                        va = "tp.valorAduana = " + lista[8] + ",";
                                    }
                                    else { va = ""; }
                                    break;
                                case 9:
                                    //Pedimento
                                    if (!String.IsNullOrWhiteSpace(lista[z]))
                                    {
                                        iContadorPedimento++;
                                        fa = "tp.facturas = '" + lista[9] + "'";
                                    }
                                    else { fa = ""; }
                                    break;
                                case 10:
                                    //Folio Transitorio
                                    if (!String.IsNullOrWhiteSpace(lista[z]))
                                    {
                                        iContadorFTrans++;
                                        ob = "tft.observaciones = '" + lista[10] + "'";
                                    }
                                    else { ob = ""; }
                                    break;
                            }
                        }
                        //Una vez validado y asignado valor a tadas las variables se hace una concatenacion que contienen los campos de la bd para hacer la actualizacion
                        datos = pb + bu + dm + cm + mm + va + fa;
                        datos2 = em + eh;
                        datos3 = ob;
                        //Se valida con una variable contador que si todas las variables son vacias a excepcion de una se quita la coma que adiciona mas campos en una consulta a la bd
                        if (iContadorPedimento > 0)
                        {
                            datos = datos.TrimEnd(',');
                        }
                        if (iContadorSAdicional > 0)
                        {
                            datos2 = datos2.TrimEnd(',');
                        }
                        //Se asigna el tipo de consulta a realizar a la variable query
                        query = @"UPDATE TOP(1) tp
                                SET  " + datos + @"
                                FROM tPedimento tp
                                inner join tSubReferencia tsr ON (tp.idAduana = tsr.idAduana AND tp.idPatente = tsr.idPatente AND tp.pedimento = tsr.pedimento)
                                WHERE tsr.refOperativa = '" + refOpe + "'";
                        //Se concatena el tipo de consulta realizar a la variable query2
                        query2 = @"DECLARE @idSubRefAdi int
                                DECLARE @refOpe varchar(30)
                                DECLARE @idSubRef int
                                SET @refOpe = '" + refOpe + @"'
                                SET @idSubRef = (SELECT TOP 1 idSubReferencia FROM tSubReferencia WHERE refOperativa = @refOpe)
                                SET @idSubRefAdi = (SELECT TOP 1 idSubreferenciaAdicional FROM tSubReferenciaAdicional WHERE idSubReferencia = @idSubRef)
                                IF (@idSubRefAdi IS NULL)
                                BEGIN
	                                DECLARE @idAdu int
	                                DECLARE @idOfi int
	                                SET @idAdu = (SELECT TOP 1 idAduana FROM tSubReferencia WHERE refOperativa = @refOpe)
	                                SET @idOfi = (SELECT TOP 1 idOficina FROM tOficinaAduana WHERE idAduana = @idAdu)
	                                IF (@idOfi IS NOT NULL)
	                                BEGIN
		                                INSERT INTO tSubReferenciaAdicional (idSubReferencia,embarqueHouse,embarqueMaster,idOficina)
		                                VALUES (@idSubRef,'" + sEmHouse + "','" + sEmMaster + @"',@idOfi)
	                                END
                                END
                                ELSE
                                BEGIN
	                                UPDATE TOP(1) tSubReferenciaAdicional set " + datos2 + @" WHERE idSubReferenciaAdicional=@idSubRefAdi
                                END";
                        //Se concatena el tipo de consulta realizar a la variable query3
                        query3 = @"UPDATE TOP(1) tft
                                SET " + datos3 + @"
                                FROM tFolioTransitorio tft
                                INNER JOIN tFolioTransitorioSubReferencia tftsr ON tft.idFolioTransitorio = tftsr.idFolioTransitorio
                                INNER JOIN tSubReferencia tsr ON tftsr.idSubReferencia = tsr.idSubReferencia 
                                WHERE tsr.refOperativa = '" + refOpe + "'";
                        //Se valida con una variable contador que si todas las variables que contienen los campos de la bd vienen vacios no se realice la consulta
                        string sRes = "";
                        if (iContadorPedimento > 0)
                        {
                            sRes = objConexion.ejecutarComando(query);
                        }
                        if (iContadorSAdicional > 0)
                        {
                            sRes = objConexion.ejecutarComando(query2);
                        }
                        if (iContadorFTrans > 0)
                        {
                            sRes = objConexion.ejecutarComando(query3);
                        }
                        //Se reinician los valores de los contadores y lista para volver a iniciar el ciclo
                        iContadorPedimento = 0;
                        iContadorSAdicional = 0;
                        iContadorFTrans = 0;
                        lista.Clear();
                    }
                    else
                    {
                        //Se valida que si no se encuentra la referencia en la bd se agrega a una lista de errors
                        if (refOpe != "" && refOpe != null)
                        {
                            listaErrores.Add(refOpe + "<br>");
                            this.fCompletado = true;
                        }
                    }
                }
            }
            this.lstErrores = listaErrores;
            this.iResultado = 1;
            this.sMensaje = "Se realizo la actualizacion con exito.";
            File.Delete(sRuta);
        }
        catch
        {
            this.iResultado = 0;
            this.sMensaje = "Error al leer el archivo excel";
            File.Delete(sRuta);
        }
    }
    #endregion

    #region ENVIAR ARCHIVOS FTP A S3
    /// <summary>
    /// Método para cargar los archivos del servicio FTP al servicio S3
    /// </summary>
    /// <param name="sTipo">Tipo de archivo</param>
    /// <param name="iCantidad">Cantidad de archivos que se enviaran</param>
    /// <returns></returns>
    public Resultado fn_GuardarFTPaS3(string sTipo, int iCantidad, string sFechaInicio, string sFechaFin)
    {
        //Se instancia la clase
        Resultado objResultado = new Resultado();
        Conexion objConexion = new Conexion();
        //Se crean variables
        string sQuery = "";
        string sBucket = "";
        int iCorrectos = 0;
        string sQueryFecha = "";

        //Se valida el tipo de archivo
        switch (sTipo)
        {
            case "NotaCredito":
                sQuery = "select top(" + iCantidad + @") nomPDF,isnull(nomXML,'') nomXML,rutaPDF,isnull(rutaXML,'') rutaXML,idNotaCredito,
                        SUBSTRING(nomXML,1,len(nomXML)-4) as carpeta,
                        'update tArchivosNotaCredito set rutaPDF_S3='''+'NotasCredito/'+SUBSTRING(nomPDF,1,len(nomPDF)-4)+'/'+nomPDF+''',
                        rutaXML_S3='''+'NotasCredito/'+SUBSTRING(nomPDF,1,len(nomPDF)-4)+'/'+nomXML+''' where idNotaCredito='+convert(varchar(30),idNotaCredito)
                        from tArchivosNotaCredito
                        where idNotaCredito is not null and rutaPDF_S3 is null and nomPDF is not null";
                sBucket = "NotasCredito";
                break;
            case "Factura":
                //Se valida si hay fecha, si no se omite
                if (!String.IsNullOrWhiteSpace(sFechaInicio))
                {
                    sQueryFecha = " and tf.fechaFactura between '" + sFechaInicio + "' and '" + sFechaFin + "'";
                }
                sQuery = @"select top(" + iCantidad + @") nomPDF,isnull(nomXML,'') nomXML,rutaPDF,isnull(rutaXML,'') rutaXML,tf.idFactura,
                            SUBSTRING(nomPDF,1,len(nomPDF)-4) as carpeta,
                            'update tArchivosFactura set rutaPDF_S3='''+'Facturas/'+SUBSTRING(nomPDF,1,len(nomPDF)-4)+'/'+nomPDF+''' where idFactura='+convert(varchar(30),tf.idFactura)+
                            case when (taf.nomXML is not null)
                            THEN ' update tArchivosFactura set rutaXML_S3='''+'Facturas/'+SUBSTRING(nomPDF,1,len(nomPDF)-4)+'/'+nomXML+''' where idFactura='+convert(varchar(30),tf.idFactura) ELSE '' END
                            from tArchivosFactura taf
                            inner join tFactura tf on tf.idFactura=taf.idFactura
                            where taf.rutaPDF_S3 is null and taf.nomPDF is not null"
                            + sQueryFecha;
                sBucket = "Facturas";
                break;
            case "ComplementoPago":
                //Se valida si hay fecha, si no se omite
                if (!String.IsNullOrWhiteSpace(sFechaInicio))
                {
                    sQueryFecha = " and tc.fechaPago between '" + sFechaInicio + "' and '" + sFechaFin + "'";
                }
                sQuery = @"select top(" + iCantidad + @") nomPDF,isnull(nomXML,'') nomXML,rutaPDF,isnull(rutaXML,'') rutaXML,tc.idComplementoPago,
                            replace((select t1.value from dbo.fn_Split(rutaPDF,'\') t1 where t1.id=2),'.pdf','')  as carpeta,
                            'update tArchivosComplementoPago set ruta_S3='''+'ComplementoPago/'+replace((select t1.value from dbo.fn_Split(rutaPDF,'\') t1 where t1.id=2),'.pdf','')+'/'+SUBSTRING(nomPDF,1,len(nomPDF)-4)+'''
                                where idComplementoPago='+convert(varchar(30),tc.idComplementoPago)
                            from tArchivosComplementoPago tac
                            inner join tComplementoPago tc on tc.idComplementoPago=tac.idComplementoPago
                            where tc.idComplementoPago is not null and tac.ruta_S3 is null and tac.nomPDF is not null"
                        + sQueryFecha;
                sBucket = "ComplementoPago";
                break;
            case "Solicitud":
                sBucket = "";
                sQuery = "";
                break;
        }
        try
        {
            //Se crea la tabla con los datos obtenidos
            DataTable dtbDatos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
            bool bError = false;
            //Se recorre la tabla
            foreach (DataRow sFila in dtbDatos.Rows)
            {
                //Se descarga del FTP los archivos
                bError = fn_ObtenerArchivoFTP(sFila[2].ToString(), sFila[3].ToString(), sTipo, sFila[0].ToString(), sFila[1].ToString());
                if (!bError)
                {
                    //Se cargan en el S3 los archivos
                    bError = fn_EnviarS3Archivo(sFila[0].ToString(), sFila[1].ToString(), sTipo, sFila[5].ToString(), sBucket);
                    if (!bError)
                    {
                        //Se actualiza la ruta del archivo S3 en Base de Datos
                        string sRes = objConexion.ejecutarComando(sFila[6].ToString());
                        iCorrectos++;
                    }
                }
            }
            if (Directory.Exists(HttpContext.Current.Server.MapPath("~//Documentos//Tools//" + sTipo)))
            {
                //Se elimina la carpeta creada junto con los archivos descargados ya que no se usan
                Directory.Delete(HttpContext.Current.Server.MapPath("~//Documentos//Tools//" + sTipo), true);
            }
            objResultado.iResultado = 1;
            objResultado.sMensaje = "Ejecutado correctamente: " + iCorrectos + " Correctos";
        }
        catch (Exception ex)
        {
            objResultado.iResultado = 0;
            objResultado.sMensaje = "Error:" + ex.ToString();
        }
        return objResultado;
    }

    /// <summary>
    /// Método para obtener el archivo del servicio FTP
    /// </summary>
    /// <param name="sRutaPDF">Ruta del PDF</param>
    /// <param name="sRutaXML">Ruta del XML(en caso de tener)</param>
    /// <param name="sTipo">Tipo de archivo</param>
    /// <param name="sNomPDF">Nombre archivo PDF</param>
    /// <param name="sNomXML">Nombre archivo XML(en caso de tener)</param>
    /// <returns></returns>
    private bool fn_ObtenerArchivoFTP(string sRutaPDF, string sRutaXML, string sTipo, string sNomPDF, string sNomXML)
    {
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        //Se crean las variables
        bool bError = false;
        string sDirectorio = "";
        string sQuery = @"";
        //Se obtiene el servicio
        sQuery = @"select 'ftp://'+tcftp.direccionFtp+'//' from tDirectorioFtp tdftp 
                inner join tCredencialesFtp tcftp on tdftp.idCredencialesFtp=tcftp.idCredencialesFtp
                where tdftp.nombreFTP='transferenciaArchivo'";
        sDirectorio = objConexion.ejecutarConsultaRegistroSimple(sQuery)[1];
        Boolean bTieneXML = true; // No todas las facturas tienen XML, por lo que controla que solo se agregue un rgistro de xml cuando la factura tenga archivo xml.
        //Se valida si hay archivo xmll
        if (String.IsNullOrWhiteSpace(sNomXML))
        {
            bTieneXML = false;
        }

        //Se valida que exista el directorio del tipo
        if (!Directory.Exists(HttpContext.Current.Server.MapPath("~//Documentos//Tools//" + sTipo)))
        {
            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("~//Documentos//Tools//" + sTipo));
        }

        //Se asignan las rutas
        string sRutaLocalPDF = HttpContext.Current.Server.MapPath("~//Documentos//Tools//" + sTipo + "//" + sNomPDF);
        string sRutaLocalXML = HttpContext.Current.Server.MapPath("~//Documentos//Tools//" + sTipo + "//" + sNomXML);

        string sRutaFTPPDF = sDirectorio + sRutaPDF;
        string sRutaFTPXML = sDirectorio + sRutaXML;

        //Archivo PDF
        if (!System.IO.File.Exists(sRutaLocalPDF))
        {
            //Se crea el archivo Tipo vacío
            using (MemoryStream myMemoryStream = new MemoryStream())
            {
                Document myDocument = new Document();
                PdfWriter myTipoWriter = PdfWriter.GetInstance(myDocument, myMemoryStream);
                myDocument.Open();
                myDocument.Add(new Paragraph("Hello World!"));
                myDocument.Close();
                byte[] content = myMemoryStream.ToArray();
                // Write out Tipo from memory stream.
                using (FileStream fs = File.Create(sRutaLocalPDF))
                {
                    fs.Write(content, 0, (int)content.Length);
                }
            }
        }

        //Se instancia el servicio
        FtpWebRequest request = (FtpWebRequest)System.Net.WebRequest.Create(sRutaFTPPDF);
        request.Credentials = new NetworkCredential("ClientAdmin", "q6QQhDVheXLk8TheW");
        request.Method = WebRequestMethods.Ftp.DownloadFile;
        request.UsePassive = true;

        try
        {
            //Se lee el archivo
            using (MemoryStream stream = new MemoryStream())
            {
                ((FtpWebResponse)request.GetResponse()).GetResponseStream().CopyTo(stream);
                System.IO.File.WriteAllBytes(sRutaLocalPDF, stream.ToArray());
            }
            bError = false;
        }
        catch (WebException e)
        {
            bError = true;
        }

        //ARCHIVO XML
        if (bTieneXML)
        {
            if (!System.IO.File.Exists(sRutaLocalXML))
            {
                //Se crea el archivo Tipo vacío
                using (MemoryStream myMemoryStream = new MemoryStream())
                {
                    Document myDocument = new Document();
                    PdfWriter myTipoWriter = PdfWriter.GetInstance(myDocument, myMemoryStream);
                    myDocument.Open();
                    myDocument.Add(new Paragraph("Hello World!"));
                    myDocument.Close();
                    byte[] content = myMemoryStream.ToArray();
                    // Write out Tipo from memory stream.
                    using (FileStream fs = File.Create(sRutaLocalXML))
                    {
                        fs.Write(content, 0, (int)content.Length);
                    }
                }
            }

            //Se instancia el servicio
            request = (FtpWebRequest)System.Net.WebRequest.Create(sRutaFTPXML);
            request.Credentials = new NetworkCredential("ClientAdmin", "q6QQhDVheXLk8TheW");
            request.Method = WebRequestMethods.Ftp.DownloadFile;
            request.UsePassive = true;

            try
            {
                //Se lee el archivo
                using (MemoryStream stream = new MemoryStream())
                {
                    ((FtpWebResponse)request.GetResponse()).GetResponseStream().CopyTo(stream);
                    System.IO.File.WriteAllBytes(sRutaLocalXML, stream.ToArray());
                }
                bError = false;
            }
            catch (WebException e)
            {
                bError = true;
            }
        }

        return bError;
    }

    /// <summary>
    /// Método para enviar el archivo obtenido del FTP al servicio S3
    /// </summary>
    /// <param name="sNomPDF"></param>
    /// <param name="sNomXML"></param>
    /// <param name="sTipo"></param>
    /// <param name="sCarpeta"></param>
    /// <param name="sBucket"></param>
    /// <returns></returns>
    private bool fn_EnviarS3Archivo(string sNomPDF, string sNomXML, string sTipo, string sCarpeta, string sBucket)
    {
        //Se crean variables
        bool bError = false;
        bool bTieneXML = true;
        //Se valida si hay archivo xmll
        if (String.IsNullOrWhiteSpace(sNomXML))
        {
            bTieneXML = false;
        }
        //Se instancia el servicio
        ServicioS3 objServicioS3 = new ServicioS3();
        string sRutaLocalPDF = HttpContext.Current.Server.MapPath("~//Documentos//Tools//" + sTipo + "//" + sNomPDF);
        string sRutaLocalXML = HttpContext.Current.Server.MapPath("~//Documentos//Tools//" + sTipo + "//" + sNomXML);
        //ARCHIVO PDF
        objServicioS3.sNombreArchivo = sNomPDF;
        objServicioS3.sRutaArchivoLocal = sRutaLocalPDF;
        objServicioS3.sRutaDestinoBucketS3 = sBucket + "/" + sCarpeta + "/";
        objServicioS3.fn_ServiciosS3(objServicioS3, "Mover");
        if (!objServicioS3.bResultado)
        {
            bError = true;
        }

        //ARCHIVO XML
        if (bTieneXML && objServicioS3.bResultado)
        {
            objServicioS3.sNombreArchivo = sNomXML;
            objServicioS3.sRutaArchivoLocal = sRutaLocalXML;
            objServicioS3.sRutaDestinoBucketS3 = sBucket + "/" + sCarpeta + "/";
            objServicioS3.fn_ServiciosS3(objServicioS3, "Mover");

            if (!objServicioS3.bResultado)
            {
                bError = true;
            }
        }
        return bError;
    }


    /// <summary>
    /// Método para cargar los archivos de base 64 al servicio S3
    /// </summary>
    /// <param name="sTipo">Tipo de archivo</param>
    /// <param name="iCantidad">Cantidad de archivos que se enviaran</param>
    /// <returns></returns>
    public Resultado fn_MoverCuentaGastosS3(string sTipo, int iCantidad)
    {
        //Se instancian las clase
        int iCorrectos = 0;
        Resultado objResultado = new Resultado();
        Factura objFactura = new Factura();
        Conexion objConexion = new Conexion();
        DataTable dtDatos;
        try
        {
            string sQuery = @"select top(" + iCantidad + @") tft.idFacturaTimbrador,'update tFacturaTimbrador set EstatusTimbrador=2 where idFacturaTimbrador='+convert(varchar(30),tft.idFacturaTimbrador)
                        from tFacturaTimbrador tft
                        inner join tOrdenVenta tov on tov.folioOrdenVenta=tft.folioOVNADSI
                        where tov.idEstatus in(3) and
                        tft.idFacturaTimbrador not in
                        (select idFacturaTimbrador from tArchivosFacturaTimbrador where ruta_S3 is not null)
                        ";
            dtDatos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);


            //Se recorre la totalidad de las facturas
            foreach (DataRow obFila in dtDatos.Rows)
            {
                objFactura.iIdFactura = int.Parse(obFila[0].ToString());
                objFactura.fn_ValidarFacturaTimbrador(objFactura);
                //Se valida que ya exista un registro en el S3
                sQuery = "select count(1) from tArchivosFacturaTimbrador where idFacturaTimbrador=" + obFila[0].ToString();
                string[] sRespuesta = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                //Se parsea el valor 
                if (int.Parse(sRespuesta[1]) > 0)
                {
                    iCorrectos++;
                    //Se actualiza la consulta en la tabla de timbrador mencionando que ya existe en el S3 el archivo
                    sQuery = obFila[1].ToString();
                    //Se ejecuta la consulta
                    objConexion.ejecutarComando(sQuery);
                }
            }
            objResultado.iResultado = 1;
            objResultado.sMensaje = "Proceso ejecutado correctamente, total:" + iCorrectos;
        }
        catch (Exception ex)
        {
            objResultado.iResultado = 0;
            objResultado.sMensaje = "Error fulminante:" + ex.Message;
        }
        return objResultado;
    }
    #endregion

    #region CARGAR COMENTARIOS REFERENCIA
    public void fn_ActualizarTraficoComentarios(string sNombre, string sEx)
    {
        string sRuta = HttpContext.Current.Server.MapPath("../../Documentos/OrdenesVenta/" + sNombre + sEx);
        ExcelData objExcelData = new ExcelData(sRuta);
        try
        {
            // Obtiene la informacion a utilizar, proveniente del excel cargado
            DataTable dtbExcel = objExcelData.getData(true).CopyToDataTable();
            //Se crean las variables que van a recibir la informacion cargada desde el excel 
            string refOpe = "", query = "";
            string[] res;
            List<string> lista = new List<string>();
            List<string> listaErrores = new List<string>();
            //Se instancia la conexion a la bd
            Conexion objConexion = new Conexion();
            //En este ciclo for se hace el recorrido del excel cargado que recorre cada renglon o linea horizontal de una matriz drbExcel
            //Tambien se hace la consulta de la referencia operativa cargada en excel y valida que exista.
            for (int i = 0; i < dtbExcel.Rows.Count; i++)
            {
                refOpe = dtbExcel.Rows[i][0].ToString();
                if (refOpe != "" && refOpe != null)
                {
                    query = "SELECT idSubReferencia FROM tSubReferencia WHERE refOperativa = '" + refOpe + "' AND idEstatusReferencia = 2 OR refOperativa = '" + refOpe + "' AND idEstatusReferencia = 14";
                    res = objConexion.ejecutarConsultaRegistroSimple(query);
                    //Se valida que la consulta se haya realizado con exito y encontro la referencia operativa cargada en excel
                    if (res[0] == "1" && res[1] != "")
                    {
                        //En este ciclo for se recupera los datos provenientes del excel cargado el recorrido se hace de forma vertical o por columnas
                        //Tambien se asignan los datos racuperados a una lista
                        for (int j = 0; j < 2; j++)
                        {
                            var dat = dtbExcel.Rows[i][j].ToString();
                            lista.Add(dat);
                        }
                        //Se realiza el tipo de consulta a realizar a la variable query
                        query = @"UPDATE tSubReferencia
                                SET comentarios = '" + lista[1] + @"'
                                WHERE refOperativa = '" + refOpe + "' AND idEstatusReferencia = 2 OR refOperativa = '" + refOpe + "' AND idEstatusReferencia = 14";
                        objConexion.ejecutarComando(query);
                        lista.Clear();
                    }
                    else
                    {
                        //Se valida que si no se encuentra la referencia en la bd se agrega a una lista de errors
                        if (refOpe != "" && refOpe != null)
                        {
                            listaErrores.Add(refOpe + "<br>");
                            this.fCompletado = true;
                        }
                    }
                }
            }
            this.lstErrores = listaErrores;
            this.iResultado = 1;
            this.sMensaje = "Se realizo la actualizacion con exito.";
            File.Delete(sRuta);
        }
        catch
        {
            this.iResultado = 0;
            this.sMensaje = "Error al leer el archivo excel";
            File.Delete(sRuta);
        }
    }
    #endregion

    #region REPORTEADOR

    /// <summary>
    /// Método para generar los reporte siponibles en Base de Datos
    /// </summary>
    /// <returns></returns>
    public string fn_ObtenerReportesDisponibles()
    {
        string sHTML = "";
        //Se instancia la clase
        Conexion_Reporteador objConexion = new Conexion_Reporteador();
        //Se genera la consulta para obtener los reportes Padres, que se refieren a los encabezados generales del listado de reportes
        string sQuery = @"select idReporte,nomReporte,DBNADSI.dbo.fn_EncodeB64(idReporte) as sIdReporte from tReporte where tipoLista=1";
        //se crean los atributos
        string[] sAtributos = { "iIdReporte", "sNombreReporte", "sIdReporte" };
        List<Tools> lstReportP = new List<Tools>();
        //Se recupera la informacion
        objConexion.ejecutaRecuperaObjetoLista(sQuery, sAtributos, lstReportP);
        if (lstReportP.Count > 0)
        {
            //Se incia el HTML
            sHTML += "<div class='panel-group' id='accordion' role='tablist' aria-multiselectable='true''>";

            //Se recorre la lista de reportes
            foreach (Tools objReportePadre in lstReportP)
            {
                //Variable para generar un nombre al reporte Padre
                string sNombreRP = objReportePadre.sNombreReporte.Replace(' ','-');
                sHTML += @"<div class='panel panel-default'>
                            <div class='panel-heading' role='tab' id='"+sNombreRP+ @"'>
                                <a role='button' data-toggle='collapse' data-parent='#accordion' href='#col-" + sNombreRP + @"' aria-expanded='true' aria-controls='col-" + sNombreRP + @"'>
                                  " + objReportePadre.sNombreReporte + @"
                                </a>
                            </div>
                            <div id='col-" + sNombreRP + @"' class='panel-collapse collapse in' role='tabpanel' aria-labelledby='head-" + sNombreRP + @"'>
                                <div class='panel-body'>
                                    <div class='list-group'>";
                //Se genera la consulta
                sQuery = @"select tr.idReporte as iIdReporte,tr.nomReporte as sNombreReporte,DBNADSI.dbo.fn_EncodeB64(tr.idReporte) as sIdReporte
                        from tReporte tr
                        inner join tGeneradorReporte tgr on tgr.idReporte=tr.idReporte
                        where tipoReporte in('M','F') and idReportePadre=" + objReportePadre.iIdReporte+
						" order by orden";
                List<Tools> lstReport = new List<Tools>();
                //Se recupera la informacion
                objConexion.ejecutaRecuperaObjetoLista(sQuery, sAtributos, lstReport);
                //Se recorre la lista de reportes
                foreach (Tools objReporte in lstReport)
                {
                    //Se asigna por cada reporte un nuevo elemento de tipo lista
                    sHTML += "<a class='list-group-item form-label' onclick='javascript:fn_ObtenerCampos("+'\u0022' + objReporte.sIdReporte + '\u0022'+")'>" + objReporte.sNombreReporte + "</a>";
                }
                sHTML += "</div></div></div></div> ";
            }
            sHTML += "</div>";
        }
        //Se regres el html contruido
        return sHTML;
    }

    /// <summary>
    /// Método para obtener los campos del reporte
    /// </summary>
    /// <param name="iIdReporte"></param>
    /// <returns></returns>
    public void fn_ObtenerCamposReporte(Reporte objReporte)
    {
        //Se instancia la conexion de datos
        Conexion_Reporteador objConexion = new Conexion_Reporteador();
        string sQuery, sHtml="";
        //Se valida que tipo de reporte se van a obtener los campos
        sQuery = "select tipoReporte from tReporte where idReporte="+objReporte.iIdReporte;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

        //Si el reporte es Automatico pasa a otro proceso, el caso de ser manual se pasa a obtener
        //los campos que se dan de alta en Base de Datos
        if (sRes[1] == "M")
        {
            //Se genera la consulta de datos
            
            sQuery = @"select tf.tipo,tf.nomFiltro,tf.width,tf.maxLength,tf.value,tf.query
                    from tReporte tr
                    inner join tFiltrosReporte tfr on tfr.idReporte=tr.idReporte
                    inner join tFiltros tf on tf.idFiltro=tfr.idFiltro
                    where tr.idReporte=" + objReporte.iIdReporte +
                        "order by tfr.orden";
            //Se obtiene la informacion
            DataTable dtbDatos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);

            string sValores = "";
            string sNombreColumna;
            Utilerias objUtilerias;
            //sHtml += "<div class='row'>";
            //Se recorren los datos
            foreach (DataRow drDato in dtbDatos.Rows)
            {
                //Se asigna el codigo HTML 
                sHtml += @"<div class='form-group col-xs-12 col-sm-12 col-md-6 col-lg-3'>
                       <label class='form-label'>" + drDato[1] + ":</label>";
                sNombreColumna = drDato[1].ToString().Replace(' ', '-');
                //Se valida el tipo de dato
                switch (drDato[0].ToString())
                {
                    case "select":
                        ///Se instancia la clase
                        objUtilerias = new Utilerias();
                        ///Se pasan los parámetros
                        objUtilerias.sNombre = "hslc" + sNombreColumna;
                        objUtilerias.sQuery = drDato[5].ToString();
                        ///Se ejecuta el método para generar estructura del combo
                        objUtilerias.fn_GeneraComboboxMultiple(objUtilerias);
                        ///Se asigna el contenido a HTML
                        sHtml += "<div id='hdvCombo" + sNombreColumna + "'>" + objUtilerias.sContenido + "</div>";
                        sValores += "hslc" + sNombreColumna + "|select,";
                        //Se genera el combo con la consulta 
                        break;
                    case "text":
                        //Se asigna el codigo html para caja de texto
                        sHtml += "<input type='text' id='htxt" + sNombreColumna + "' name='ntxt" + sNombreColumna + "' class='input-sm form-control' />";
                        sValores += "htxt" + sNombreColumna + "|text,";
                        break;
                    case "date":
                        //Se asigna codigo html para calendario
                        sHtml += "<input type='date' id='hdate" + sNombreColumna + "' name='ndate" + sNombreColumna + "' class='input-sm form-control' />";
                        sValores += "hdate" + sNombreColumna + "|date,";
                        break;
                    case "selectUnico":
                        ///Se instancia la clase
                        objUtilerias = new Utilerias();
                        ///Se pasan los parámetros
                        objUtilerias.sNombre = "hslc" + sNombreColumna;
                        objUtilerias.sQuery = drDato[5].ToString();
                        ///Se ejecuta el método para generar estructura del combo
                        objUtilerias.fn_GeneraCombobox(objUtilerias);
                        ///Se asigna el contenido a HTML
                        sHtml += "<div id='hdvCombo" + sNombreColumna + "'>" + objUtilerias.sContenido + "</div>";
                        sValores += "hslc" + sNombreColumna + "|select,";
                        //Se genera el combo con la consulta 
                        break;
                }
                sHtml += "</div>";
            }
            //sHtml += "</div>";
            //Se elimina la ultima coma de los valores
            sValores = sValores.TrimEnd(',');
            //Se agrega boton para ejecutar el reporte
            sHtml += @"<div class='col-xs-12 col-sm-12 col-md-12 col-lg-12 text-right'>
                   <br/>
                <button type='submit' class='btn btn-greenS btn-sm' title='Genera Reporte' id='hbtnGeneraReporte' onclick='javascript:fn_GenerarReporte("+'\u0022' + objReporte.sIdReporte + '\u0022'+"," + '\u0022' + sValores + '\u0022' + ",event)'><span class='glyphicon glyphicon-floppy-disk'></span>&nbsp;Genera Reporte</button></div>";
            objReporte.sHTML = sHtml;
        }
        else//Reporte con un proceso de por medio
        {
            sQuery = "select nomReporte from tReporte where idReporte=" + objReporte.iIdReporte;
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            fn_ObtenerCamposReporteFunciones(sRes[1],objReporte);
        }
        
    }

    /// <summary>
    /// Método para contruir el reporte de datos
    /// </summary>
    /// <param name="iIdReporte"></param>
    /// <param name="sDatos"></param>
    /// <param name="iIdUsuario"></param>
    /// <returns></returns>
    public Resultado fn_ObtenerReporte(Reporte objReporte, string[] sDatos, string iIdUsuario)
    {
        //Se instancian las clase de conexion
        Resultado objResultado = new Resultado();
        Conexion_Reporteador objConexionRep = new Conexion_Reporteador();
        bool iAplicaExcel, iAplicaProc;

        //Se valida el tipo de documento que se va a generar (excel,pdf,txt,etc)
        string sQuery = @"select tipoDocumento from tReporte where idReporte=" + objReporte.iIdReporte;
        string[] sRes = objConexionRep.ejecutarConsultaRegistroSimple(sQuery);

        //Se valida si se ejecuto correctamente la consulat
        if (sRes[0] == "1")
        {
            //Se valida que tipo de documento se va a generar
            switch (sRes[1])
            {
                case ".xlsx"://Reporte en EXCEL V1
                    iAplicaExcel = true;
                    break;
                case ".pdf"://Reporte en PDF
                    iAplicaExcel = false;
                    break;
                default:
                    iAplicaExcel = true;
                    break;
            }
            //Se obtiene el controlador del reporte
            sQuery = @"SELECT RTRIM(sao.type) as [type]
                        FROM sys.all_objects sao
                        WHERE sao.name = (
                        select nomGenerador from tGeneradorReporte tgr
                        where idReporte=" + objReporte.iIdReporte + ")";
            sRes = objConexionRep.ejecutarConsultaRegistroSimple(sQuery);
            //Se valida que la lista no venga vacia
            if (sRes[0] == "1")
            {
                //Se valida el tipo de Generador que es
                switch (sRes[1])
                {
                    case "P":
                        //Se ejecuta el procedimeinto del generador
                        iAplicaProc = true;
                        break;
                    case "V":
                        //Se ejecuta la vista del generador
                        iAplicaProc = false;
                        break;
                    default:
                        iAplicaProc = false;
                        break;
                }

                //Una vez validados que tipo de reporte y si es proc se llama el metodo correspondiente
                if(iAplicaExcel && iAplicaProc)
                {
                    //Se generan las hojas del reporte
                    fn_GenerarHojasRep(objResultado, objReporte.iIdReporte, sDatos, iIdUsuario);
                }
                else
                {
                    //Si no aplica por el momento solo se genera el excel
                    objResultado = fn_GenerarReporte(objReporte.iIdReporte, sDatos, iIdUsuario);
                }
            }
            else
            {
                //Se devuelve el reusltado
                objResultado.iResultado = 0;
                objResultado.sMensaje = "Ocurrió un error al intentar el tipo de reporte";
            }
        }
        else
        {
            //Se devuelve el reusltado
            objResultado.iResultado = 0;
            objResultado.sMensaje = "Ocurrió un error al intentar el tipo de reporte";
        }
        //Se devuelve el reusltado
        return objResultado;
    }

    /// <summary>
    /// Método para generar las hojas del reporte
    /// </summary>
    /// <param name="objResultado"></param>
    /// <param name="iIdReporte"></param>
    /// <param name="sDatos"></param>
    /// <param name="sIdUser"></param>
    private void fn_GenerarHojasRep(Resultado objResultado,int iIdReporte,string[] sDatos,string sIdUser)
    {
        //Se instancian las clase
        Conexion_Reporteador objConexionRep = new Conexion_Reporteador();
        DataTable dtbDatos;

        // Ruta de Archivo de Error.
        string sFecha = DateTime.Now.ToString("ddMMyyyyhhmmss");
        //Se obtiene la cantidad de Hojas que contiene el reporte
        string sQuery = @"select tr.nomReporte,tgr.nomGenerador,thr.nomHoja,thr.orden,tr.tipoReporte
                        from tReporte tr
                        inner join tHojaReporte thr on tr.idReporte=thr.idReporte
                        inner join tGeneradorReporte tgr on tgr.idReporte=tr.idReporte
                        where tr.idReporte=" + iIdReporte+
                        "order by thr.orden";
        DataTable dtbHojas = objConexionRep.ejecutarConsultaRegistroMultiplesData(sQuery);
        //Se genera la estructura del reporte

        //Se obtiene el tipo de reporte y se crean variables a usar 
        string stipoReporte = dtbHojas.Rows[0][4].ToString();
        string sRutaArchivoError = "";
        string sRutaArchivo = "";
        string sRutaArchivoDescarga = "";

        //Valida el Tipo de Reporte
        if (stipoReporte == "A")
        {//Tipos de Reporte Automatico
            //nuevo direccion validando el tipo de reporte manual o automatico
            sRutaArchivoError = HttpContext.Current.Server.MapPath("../Documentos/Reportes/Reporteador/" + dtbHojas.Rows[0][0].ToString() + sFecha + ".xlsx");
            sRutaArchivo = HttpContext.Current.Server.MapPath("../Documentos/Reportes/Reporteador/");
            sRutaArchivoDescarga = "../Documentos/Reportes/Reporteador/" + dtbHojas.Rows[0][0].ToString() + sFecha + ".xlsx";
        }
        else
        {//Tipos de Reporte Manual
            sRutaArchivoError = HttpContext.Current.Server.MapPath("../../Documentos/Reportes/Reporteador/" + dtbHojas.Rows[0][0].ToString() + sFecha + ".xlsx");
            sRutaArchivo = HttpContext.Current.Server.MapPath("../../Documentos/Reportes/Reporteador/");
            sRutaArchivoDescarga = "../../Documentos/Reportes/Reporteador/" + dtbHojas.Rows[0][0].ToString() + sFecha + ".xlsx";
        }
        ExcelPackage objReporteExcel = new ExcelPackage(new FileInfo(sRutaArchivoError));
        
        sIdUser=sIdUser??"";
        //Se recorre la cantidad de Hojas
        foreach(DataRow dtFila in dtbHojas.Rows)
        {
            //Se obtiene la informacion de las hojas
            dtbDatos = fn_EjecutarProcHoja(dtFila[1].ToString(), sIdUser, iIdReporte, sDatos, int.Parse(dtFila[3].ToString()));
            //Si la tabla trae datos se agrega la hoja, de no ser asi no continua
            if (dtbDatos.Rows.Count > 0)
            {
                //Se genera la hoja para el excel
                fn_AgregarHojaExcel(objReporteExcel, dtbDatos, dtFila[2].ToString());
            }
        }

        //Una vez terminado se guarda el excel
        objReporteExcel.Save();
        if (File.Exists(sRutaArchivoError))
        {
            //Se asignan los valores
            objResultado.iResultado = 1;
            objResultado.sMensaje = "Reporte Generado Correctamente";
        }
        else
        {
            //Se asignan los valores
            objResultado.iResultado = 0;
            objResultado.sMensaje = "No se ha podido generar correctamente el reporte, favor de volver a intentar. Si el error persiste favor de comunicarse con el area de TI";
        }
        
        objResultado.sRuta = sRutaArchivoDescarga;
    }

    /// <summary>
    /// Método para generar el reporte con solo una Hoja
    /// </summary>
    /// <param name="iIdReporte"></param>
    /// <param name="sDatos"></param>
    /// <param name="iIdUsuario"></param>
    /// <returns></returns>
    public Resultado fn_GenerarReporte(int iIdReporte,string[] sDatos,string iIdUsuario)
    {
        Resultado objResultado = new Resultado();
        Conexion_Reporteador objConexionRep = new Conexion_Reporteador();
        DataTable dtbDatosReporte;

        //Se obtiene el controlador del reporte
        string sQuery = @"SELECT sao.name,RTRIM(sao.type) as [type]
                        FROM sys.all_objects sao
                        WHERE sao.name = (
                        select nomGenerador from tGeneradorReporte tgr
                        where idReporte="+iIdReporte+")";
        List<string> lstGen = objConexionRep.ejecutarConsultaRegistroMultiples(sQuery);
        //Se valida que la lista no venga vacia
        if (lstGen.Count > 1)
        {
            //Se valida el tipo de Generador que es
            switch (lstGen[2])
            {
                case "P":
                    //Se ejecuta el procedimeinto del generador
                    dtbDatosReporte=fn_EjecutarProcGenerador(lstGen[1], iIdUsuario, iIdReporte, sDatos);
                    break;
                case "V":
                    //Se ejecuta la vista del generador
                    dtbDatosReporte = null;
                    break;
                default:
                    dtbDatosReporte = null;
                    break;
            }

            if (dtbDatosReporte != null)
            {
                //Una vez teniendo los datos en tabla se mandan a contruir el archivo
                string[] aRes = fn_GenerarArchivoReporteExcel(dtbDatosReporte, "", "Prueba");
                objResultado.iResultado = 1;
                objResultado.sMensaje = "Reporte Generado";
                objResultado.sRuta = aRes[1];
            }
            
        }
        else
        {
            objResultado.iResultado = 0;
            objResultado.sMensaje = "Ocurri+o un error al intentar encontrar el generador del reporte";
        }
        return objResultado;
    }

    /// <summary>
    /// Método para generar cada hoja del reporte
    /// </summary>
    /// <param name="sGenerador"></param>
    /// <param name="sUser"></param>
    /// <param name="iIdReporte"></param>
    /// <param name="sDatos"></param>
    /// <param name="iHoja"></param>
    /// <returns></returns>
    public DataTable fn_EjecutarProcHoja(string sGenerador,string sUser, int iIdReporte, string[] sDatos,int iHoja, bool bPruebas=false)
    {
        string[] arrDatos = new string[2];
        DataTable dtbDatos;
        DataTable dtbCampos;
        string sRes = "";
        if (bPruebas)
        {
            //Se instancia la clase
            Conexion objConexionRep = new Conexion();
            //Se llama el procedure
            sRes = objConexionRep.generarSP(sGenerador, 0);
            //Se valida si existe el procedure

            //Se crea consulta para los parametros
            string sQuery = @"SELECT sap.name,st.name,sao.type
                    FROM sys.all_parameters sap
                    INNER JOIN sys.all_objects sao ON sap.object_id = sao.object_id 
                    INNER JOIN sys.types st ON st.system_type_id=sap.system_type_id
                    WHERE sap.is_output=0 and sao.name = '" + sGenerador + "' " +
                    "order by sap.parameter_id";

            //Se ejecuta la consulta en una tabla
            dtbCampos = objConexionRep.ejecutarConsultaRegistroMultiplesData(sQuery);
            if (sRes == "1")
            {
                //Se obtiene la cantidad de filas ya que el ultimo campo siempre debe ser el usuario
                int iFilas = dtbCampos.Rows.Count;
                int indice = 0;
                int iTermino = sDatos.Length + 2;
                foreach (DataRow dtFila in dtbCampos.Rows)
                {
                    //Se obtiene el tipo de dato SQL para el campo
                    SqlDbType sDbTipo = fn_ObtenerTipoDato(dtFila[1].ToString());
                    //Se valida el parametro, ya que el proc recibe mas campos
                    if (iTermino == indice + 2)
                    {
                        //Se agrega el numero de Hoja, para presentar la consulta correspondiente
                        objConexionRep.agregarParametroSP("@iHoja", SqlDbType.Int, iHoja.ToString());
                    }
                    else if (iTermino == indice + 1)
                    {
                        //Al final siempre se agrega el usuario
                        objConexionRep.agregarParametroSP("@sIdUsuario", SqlDbType.VarChar, sUser);
                    }
                    else
                    {
                        //Se agrega el parametro correspondiente
                        objConexionRep.agregarParametroSP(dtFila[0].ToString(), sDbTipo, sDatos[indice].ToString());
                    }
                    //Se aumenta el indice
                    indice++;
                }
                //Una vez asignados los datos se ejecuta el proc para obtener los datos
                dtbDatos = objConexionRep.ejecutarProcRegistroMultiplesData();
            }
            else
            {
                //Si no hay datos se coloca en nula la tabla
                dtbDatos = null;
            }

        }
        else { 
            //Se instancia la clase
            Conexion_Reporteador objConexionRep = new Conexion_Reporteador();
            //Se llama el procedure
            sRes = objConexionRep.generarSP(sGenerador, 0);
            //Se valida si existe el procedure
            
            //Se crea consulta para los parametros
            string sQuery = @"SELECT sap.name,st.name,sao.type
                    FROM sys.all_parameters sap
                    INNER JOIN sys.all_objects sao ON sap.object_id = sao.object_id 
                    INNER JOIN sys.types st ON st.system_type_id=sap.system_type_id
                    WHERE sap.is_output=0 and sao.name = '" + sGenerador + "' " +
                    "order by sap.parameter_id";

            //Se ejecuta la consulta en una tabla
            dtbCampos = objConexionRep.ejecutarConsultaRegistroMultiplesData(sQuery);
            if (sRes == "1")
            {
                //Se obtiene la cantidad de filas ya que el ultimo campo siempre debe ser el usuario
                int iFilas = dtbCampos.Rows.Count;
                int indice = 0;
                int iTermino = sDatos.Length + 2;
                foreach (DataRow dtFila in dtbCampos.Rows)
                {
                    //Se obtiene el tipo de dato SQL para el campo
                    SqlDbType sDbTipo = fn_ObtenerTipoDato(dtFila[1].ToString());
                    //Se valida el parametro, ya que el proc recibe mas campos
                    if (iTermino == indice + 2)
                    {
                        //Se agrega el numero de Hoja, para presentar la consulta correspondiente
                        objConexionRep.agregarParametroSP("@iHoja", SqlDbType.Int, iHoja.ToString());
                    }
                    else if (iTermino == indice + 1)
                    {
                        //Al final siempre se agrega el usuario
                        objConexionRep.agregarParametroSP("@sIdUsuario", SqlDbType.VarChar, sUser);
                    }
                    else
                    {
                        //Se agrega el parametro correspondiente
                        objConexionRep.agregarParametroSP(dtFila[0].ToString(), sDbTipo, sDatos[indice].ToString());
                    }
                    //Se aumenta el indice
                    indice++;
                }
                //Una vez asignados los datos se ejecuta el proc para obtener los datos
                dtbDatos = objConexionRep.ejecutarProcRegistroMultiplesData();
            }
            else
            {
                //Si no hay datos se coloca en nula la tabla
                dtbDatos = null;
            }

            //Se valida si tiene columnas especificas para filtrar
            if (dtbDatos != null && dtbDatos.Rows.Count > 0)
            {
                //Se consultan las columnas por la que se deben filtrar los datos
                sQuery = "select ISNULL(ordenColumnas,'') from tHojaReporte where idReporte="+iIdReporte+" and orden="+iHoja;
                string[] sResult = objConexionRep.ejecutarConsultaRegistroSimple(sQuery);
                //Se valida que se ejecute correctamente la consulta
                if (sResult[0] == "1")
                {
                    //Se valida que si haya datos por ordenar, de no ser asi no se ordenan
                    if (sResult[1] != "")
                    {
                        //se crea un dataView para ordenar los datos
                        DataView dtvDatos = dtbDatos.AsDataView();
                        //se toma los datos de BD para ordenar los datos
                        dtvDatos.Sort = sResult[1];
                        //Se regresan los datos ordenados a la tabla original
                        dtbDatos = dtvDatos.ToTable();
                    }
                }
            }
        }
        //Se regresa la tabla
        return dtbDatos;
    }

    /// <summary>
    /// Método para agregar cada hoja al reporte
    /// </summary>
    /// <param name="objReporteExcel"></param>
    /// <param name="dtbDatosRep"></param>
    /// <param name="sNombreHoja"></param>
    public void fn_AgregarHojaExcel(ExcelPackage objReporteExcel,DataTable dtbDatosRep, string sNombreHoja)
    {
        //Variables a construir para hoja del reporte
        var objHojaReporte = objReporteExcel.Workbook.Worksheets.Add(sNombreHoja);
        List<string> lstColumnasExcel = new List<string>();
        int iContador = 0, iFila = 2, iColumna;
        bool bGrupo1 = true;
        // Colores de Celdas.
        Color obj_colorBlanco = System.Drawing.ColorTranslator.FromHtml("#fff");
        Color obj_colorAzulRey = System.Drawing.ColorTranslator.FromHtml("#002060");
        Color oColorAzulClaro = System.Drawing.ColorTranslator.FromHtml("#B4C6E7");
        Color oColorRosa = System.Drawing.ColorTranslator.FromHtml("#FFC7CE");
        Color oColorRojo = System.Drawing.ColorTranslator.FromHtml("#9C0006");

        //Se obtiene la cantidad de columna del data
        foreach (DataColumn dtColumna in dtbDatosRep.Columns)
        {
            lstColumnasExcel.Add(dtColumna.ColumnName);
        }

        // Crea encabezado de Excel.
        foreach (var columna in lstColumnasExcel)
        {
            // Se agregan encabezados de Excel.
            objHojaReporte.Cells[1, iContador + 1].Value = columna.ToUpper();
            objHojaReporte.Cells[1, iContador + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
            objHojaReporte.Cells[1, iContador + 1].Style.Font.Color.SetColor(obj_colorBlanco);
            objHojaReporte.Cells[1, iContador + 1].Worksheet.DefaultColWidth = 25.71;
            objHojaReporte.Cells[1, iContador + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            objHojaReporte.Cells[1, iContador + 1].Style.VerticalAlignment = ExcelVerticalAlignment.Distributed;

            if (bGrupo1) // Coloca color azul Rey.
            {
                objHojaReporte.Cells[1, iContador + 1].Style.Fill.BackgroundColor.SetColor(obj_colorAzulRey);
            }
            iContador++;
        }

        //Se llena el excel con los datos de la tabla
        foreach (DataRow dtFila in dtbDatosRep.Rows)
        {
            iColumna = 1;
            for (int i = 0; i < dtbDatosRep.Columns.Count; i++)
            {
                if (dtbDatosRep.Columns[i].ColumnName.Contains("TOTAL") || dtbDatosRep.Columns[i].ColumnName.Contains("SUBTOTAL") 
                    || dtbDatosRep.Columns[i].ColumnName == "IVA" || dtbDatosRep.Columns[i].ColumnName.Contains("MONTO") 
                    || dtbDatosRep.Columns[i].ColumnName.Contains("IMPORTE") || dtbDatosRep.Columns[i].ColumnName.Contains("RETENCION"))
                {
                    decimal dValor;
                    try
                    {
                        dValor = decimal.Parse(dtFila[i].ToString(), new System.Globalization.CultureInfo("en-US"));
                        objHojaReporte.Cells[iFila, iColumna].Value = dValor;
                    }
                    catch { objHojaReporte.Cells[iFila, iColumna].Value = dtFila[i].ToString(); }
                    objHojaReporte.Cells[iFila, iColumna].Style.Numberformat.Format = "$#,##0.00";
                }
                else
                {
                    objHojaReporte.Cells[iFila, iColumna].Value = dtFila[i].ToString();
                    objHojaReporte.Cells[iFila, iColumna].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }
                iColumna++;
            }
            iFila++;
        }
    }

    /// <summary>
    /// Método para ejecutar el procedimiento generador del reporte
    /// </summary>
    /// <param name="sGenerador"></param>
    /// <param name="sUser"></param>
    /// <param name="iIdReporte"></param>
    /// <param name="sDatos"></param>
    /// <returns></returns>
    private DataTable fn_EjecutarProcGenerador(string sGenerador,string sUser,int iIdReporte,string[] sDatos)
    {
        string[] arrDatos = new string[2];
        DataTable dtbDatos;
        //Se instancia la clase
        Conexion_Reporteador objConexionRep = new Conexion_Reporteador();
        //Se llama el procedure
        string sRes = objConexionRep.generarSP(sGenerador, 0);
        //Se valida si existe el procedure
        if (sRes == "1")
        {
            //Se crea consulta para los parametros
            string sQuery = @"SELECT sap.name,st.name,sao.type
                    FROM sys.all_parameters sap
                    INNER JOIN sys.all_objects sao ON sap.object_id = sao.object_id 
                    INNER JOIN sys.types st ON st.system_type_id=sap.system_type_id
                    WHERE sap.is_output=0 and sao.name = (
                    select nomGenerador from tGeneradorReporte tgr
                    where idReporte=" + iIdReporte + ")";

            //Se ejecuta la consulta en una tabla
            DataTable dtbCampos = objConexionRep.ejecutarConsultaRegistroMultiplesData(sQuery);
            //Se obtiene la cantidad de filas ya que el ultimo campo siempre debe ser el usuario
            int iFilas = dtbCampos.Rows.Count;
            int indice = 0;
            int iTermino = sDatos.Length+1;
            foreach (DataRow dtFila in dtbCampos.Rows)
            {
                //Se obtiene el tipo de dato
                SqlDbType sDbTipo=fn_ObtenerTipoDato(dtFila[1].ToString());
                if (iTermino == indice+1)//Al final siempre se agrega el usuario
                {
                    objConexionRep.agregarParametroSP("@sIdUsuario", SqlDbType.VarChar, sUser);
                }
                else
                {
                    objConexionRep.agregarParametroSP(dtFila[0].ToString(), sDbTipo, sDatos[indice].ToString());
                }
                indice++;
            }
            //Una vez asignados los datos se ejecuta el proc para obtener los datos
            dtbDatos=objConexionRep.ejecutarProcRegistroMultiplesData();
        }
        else
        {
            dtbDatos = null;
        }
        return dtbDatos;
    }

    /// <summary>
    /// Método para obtener el tipo de dato de cada campo de Base de datos
    /// </summary>
    /// <param name="sNombreTipo"></param>
    /// <returns></returns>
    private SqlDbType fn_ObtenerTipoDato(string sNombreTipo)
    {
        SqlDbType dbTipo;
        //Se valida que tipo de dato es el que se va a enviar
        switch (sNombreTipo)
        {
            case "text":
                dbTipo = SqlDbType.Text;
                break;
            case "date":
                dbTipo = SqlDbType.Date;
                break;
            case "tinyint":
                dbTipo = SqlDbType.TinyInt;
                break;
            case "smallint":
                dbTipo = SqlDbType.SmallInt;
                break;
            case "int":
                dbTipo = SqlDbType.Int;
                break;
            case "smalldatetime":
                dbTipo = SqlDbType.SmallDateTime;
                break;
            case "datetime":
                dbTipo = SqlDbType.DateTime;
                break;
            case "float":
                dbTipo = SqlDbType.Float;
                break;
            case "varchar":
                dbTipo = SqlDbType.VarChar;
                break;
            case "nvarchar":
                dbTipo = SqlDbType.NVarChar;
                break;
            case "nchar":
                dbTipo = SqlDbType.NChar;
                break;
            case "decimal":
                dbTipo = SqlDbType.Decimal;
                break;
            case "bigint":
                dbTipo = SqlDbType.BigInt;
                break;
            case "money":
                dbTipo = SqlDbType.Money;
                break;
            default:
                dbTipo = SqlDbType.VarChar;
                break;
        }
        return dbTipo;
    }

    /// <summary>
    /// Método generico para crear cualquier reporte a partir de una tabla de datos
    /// </summary>
    /// <param name="dtbDatosRep"></param>
    /// <param name="sRuta"></param>
    /// <param name="sNombreArchivo"></param>
    /// <returns></returns>
    private string[] fn_GenerarArchivoReporteExcel(DataTable dtbDatosRep,string sRuta,string sNombreArchivo)
    {
        string[] arrDatos=new string[2];
        // Ruta de Archivo de Error.
        string sFecha = DateTime.Now.ToString("ddMMyyyyhhmmss");
        string sRutaArchivoError = HttpContext.Current.Server.MapPath("../../Documentos/Reportes/Reporteador/"+sNombreArchivo+sFecha+".xlsx");//" + sFecha + "
        string sRutaArchivo = HttpContext.Current.Server.MapPath("../../Documentos/Reportes/Reporteador/");
        string sRutaArchivoDescarga = "../../Documentos/Reportes/Reporteador/" + sNombreArchivo + sFecha + ".xlsx";


        ExcelPackage objReporteExcel = new ExcelPackage(new FileInfo(sRutaArchivoError));
        var objHojaReporte = objReporteExcel.Workbook.Worksheets.Add(sNombreArchivo);
        List<string> lstColumnasExcel = new List<string>();
        int iContador = 0,iFila=2, iColumna;
        bool bGrupo1 = true;
        // Colores de Celdas.
        Color obj_colorBlanco = System.Drawing.ColorTranslator.FromHtml("#fff");
        Color obj_colorAzulRey = System.Drawing.ColorTranslator.FromHtml("#002060");
        Color oColorAzulClaro = System.Drawing.ColorTranslator.FromHtml("#B4C6E7");
        Color oColorRosa = System.Drawing.ColorTranslator.FromHtml("#FFC7CE");
        Color oColorRojo = System.Drawing.ColorTranslator.FromHtml("#9C0006");


        if (!Directory.Exists(sRutaArchivo))
        {
            Directory.CreateDirectory(sRutaArchivo);
        }

        //Se obtiene la cantidad de columna del data
        foreach(DataColumn dtColumna in dtbDatosRep.Columns)
        {
            lstColumnasExcel.Add(dtColumna.ColumnName);
        }

        // Crea encabezado de Excel.
        foreach (var columna in lstColumnasExcel)
        {
            // Se agregan encabezados de Excel.
            objHojaReporte.Cells[1, iContador + 1].Value = columna.ToUpper();
            objHojaReporte.Cells[1, iContador + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
            objHojaReporte.Cells[1, iContador + 1].Style.Font.Color.SetColor(obj_colorBlanco);
            objHojaReporte.Cells[1, iContador + 1].Worksheet.DefaultColWidth = 25.71;
            objHojaReporte.Cells[1, iContador + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            objHojaReporte.Cells[1, iContador + 1].Style.VerticalAlignment = ExcelVerticalAlignment.Distributed;

            if (bGrupo1) // Coloca color azul Rey.
            {
                objHojaReporte.Cells[1, iContador + 1].Style.Fill.BackgroundColor.SetColor(obj_colorAzulRey);
            }
            iContador++;
        }

        //Se llena el excel con los datos de la tabla
        foreach(DataRow dtFila in dtbDatosRep.Rows)
        {
            iColumna = 1;
            for(int i=0; i< dtbDatosRep.Columns.Count;i++)
            {
                objHojaReporte.Cells[iFila, iColumna].Value = dtFila[i].ToString();
                objHojaReporte.Cells[iFila, iColumna].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                iColumna++;
            }
            iFila++;
        }
        objReporteExcel.Save();
        arrDatos[0] = "Correcto";
        arrDatos[1] = sRutaArchivoDescarga;
        return arrDatos;
    }


    private string[] fn_EjecutarVistaGenerador(string sGenerador, string sUser)
    {
        string[] arrDatos = new string[2];
        //Se instancia la clase
        Conexion_Reporteador objConexionRep = new Conexion_Reporteador();

        return arrDatos;
    }
    /// <summary>
    /// Función para obtener los campos de aquellos reportes que requieren funciones diferentes
    /// </summary>
    /// <param name="sNombreReporte">Nombre del reporte al que aplica</param>
    /// <param name="objReporte">Objecto del reporte con Identificador</param>
    private void fn_ObtenerCamposReporteFunciones(string sNombreReporte, Reporte objReporte)
    {
        //Aqui se valida el reporte y se debe colocar donde esta la funcion siguiente a ejecutar
        switch (sNombreReporte)
        {
            case "ReporteValidacionREPS":
                //Se genera el HTML del reporte de REPS
                objReporte.sHTML = @"<div class='container-fluid fondo-gris-1'>
                              <div class='row'>
                            <div class='col-lg-4 col-md-4 col-sm-6 col-xs-12'>
                                <label class='form-label'>Archivo Facturas Emitidas:</label>
                                <input type='file' title='Selecciona un archivo' 
                                       id='hbtnArchivoFacturasEmitidas' 
                                       data-fv-notempty='true' 
                                       class='file form-control input-sm' 
                                       data-fv-notempty-message='Seleccione un archivo.' 
                                       data-fv-file='true' 
                                       data-fv-file-extension='xlsx' 
                                       data-fv-file-maxsize='(5120 * 5120 * 5120 * 5120 * 5120) * 2' 
                                       data-fv-file-message='El archivo debe ser Excel.' 
                                       data-show-upload='false' 
                                       data-show-preview='false' 
                                       data-bv-excluded='false'>
                            </div>
                            <div class='col-lg-4 col-md-4 col-sm-6 col-xs-12'>
                                <label class='form-label'>Complementos de Pago:</label>
                                <input type='file' title='Selecciona un archivo' 
                                       id='hbtnArchivoComplementos' 
                                       data-fv-notempty='true' 
                                       class='file form-control input-sm' 
                                       data-fv-notempty-message='Seleccione un archivo.' 
                                       data-fv-file='true' 
                                       data-fv-file-extension='xlsx' 
                                       data-fv-file-maxsize='(5120 * 5120 * 5120 * 5120 * 5120) * 2' 
                                       data-fv-file-message='El archivo debe ser Excel.' 
                                       data-show-upload='false' 
                                       data-show-preview='false' 
                                       data-bv-excluded='false'>
                            </div>
                            <div class='col-lg-4 col-md-4 col-sm-6 col-xs-12'>
                                <label class='form-label'>Archivo Facturas Pagadas:</label>
                                <input type='file' title='Selecciona un archivo' 
                                       id='hbtnArchivoFacturasPagadas' 
                                       data-fv-notempty='true' 
                                       class='file form-control input-sm' 
                                       data-fv-notempty-message='Seleccione un archivo.' 
                                       data-fv-file='true' 
                                       data-fv-file-extension='xlsx' 
                                       data-fv-file-maxsize='(5120 * 5120 * 5120 * 5120 * 5120) * 2' 
                                       data-fv-file-message='El archivo debe ser Excel.' 
                                       data-show-upload='false' 
                                       data-show-preview='false' 
                                       data-bv-excluded='false'>
                            </div>
                            <div class='col-lg-12 col-md-12 col-sm-12 col-xs-12 text-right'>
                                <br />
                                <button class='btn btn-greenS btn-sm' title='Generar Reporte' id='hbtnGenerarReporteFunciones' onclick='javascript:fn_GenerarReporteFuncionesREPS(" + '\u0022'+objReporte.sIdReporte+ '\u0022'+@",event)'><span class='glyphicon glyphicon-floppy-disk'></span>&nbsp;Generar Reporte</button>
                            </div>
                        </div>
                    </div>";
                break;
            case "ReporteMercedesB":
                ///Se instancia la clase
                Utilerias objUtilerias = new Utilerias();
                //Aduanas
                objReporte.sHTML += @"<div class='form-group col-xs-12 col-sm-12 col-md-6 col-lg-3'>
                       <label class='form-label'>Aduana:</label>";
                ///Se pasan los parámetros
                objUtilerias.sNombre = "hslcAduanas";
                objUtilerias.sQuery = @"select 0 as idAduana,'TODAS LAS ADUANAS' as aduana  
                                        UNION  
                                        select idAduana,aduana+' - '+denominacion as aduana 
                                        from DBNADSI.dbo.cAduana";
                ///Se ejecuta el método para generar estructura del combo
                objUtilerias.fn_GeneraComboboxMultiple(objUtilerias);
                ///Se asigna el contenido a HTML
                objReporte.sHTML += "<div id='hdvComboAduanas'>" + objUtilerias.sContenido + "</div>";
                objReporte.sHTML += "</div>";

                //Fecha Inicio
                objReporte.sHTML += @"<div class='form-group col-xs-12 col-sm-12 col-md-6 col-lg-3'>
                                    <label class='form-label'>Fecha Inicio:</label>";
                objReporte.sHTML += "<input type='date' id='hdateFechaInicio' name='ndateFechaInicio' class='input-sm form-control'/>";
                objReporte.sHTML += "</div>";

                //Fecha Fin
                objReporte.sHTML += @"<div class='form-group col-xs-12 col-sm-12 col-md-6 col-lg-3'>
                                    <label class='form-label'>Fecha Fin:</label>";
                objReporte.sHTML += "<input type='date' id='hdateFechaFin' name='ndateFechaFin' class='input-sm form-control'/>";
                objReporte.sHTML += "</div>";

                //Summary Billing
                objReporte.sHTML += @"<div class='form-group col-xs-12 col-sm-12 col-md-6 col-lg-3'>
                                    <label class='form-label'>Summary Billing:</label>";
                objReporte.sHTML += "<input type='text' id='htxtSummary' name='ntxtSummary' class='input-sm form-control'/>";
                objReporte.sHTML += "</div><br />";
                objReporte.sHTML += @"<div class='col-lg-12 col-md-12 col-sm-12 col-xs-12 text-right'>
                                        <button class='btn btn-greenS btn-sm' title='Generar Reporte' id='hbtnGenerarReporteFunciones' onclick='javascript:fn_GenerarReporteMercedesB(" + '\u0022' + objReporte.sIdReporte + '\u0022' + @",event)'><span class='glyphicon glyphicon-floppy-disk'></span>&nbsp;Generar Reporte</button>
                                    </div>";
                break;
            default:
                objReporte.sHTML = "No existe un formato para este reporte, favor de validar con el administrador";
                break;
        }
    }

    /// <summary>
    /// Función que permite generar un reporte especial que lleva diferentes funciones a un reporte generico
    /// </summary>
    /// <param name="objReporte"></param>
    public void fn_GenerarReporteConFunciones(Reporte objReporte)
    {
        //Se instancia la clase
        Conexion_Reporteador objConexion = new Conexion_Reporteador();
        string sQuery = "select nomReporte from tReporte where idReporte=" + objReporte.iIdReporte;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        string sNombreReporte = sRes[1];
        //Aqui se valida el reporte y se debe colocar donde esta la funcion siguiente a ejecutar
        switch (sNombreReporte)
        {
            case "ReporteValidacionREPS":
                //Se genera el reporte de REPS
                objReporte.fn_GeneraReporteREPS(objReporte);
                break;
            case "ReporteMercedesB":
                objReporte.fn_GenerarReporteMercedesB(objReporte);
                break;
            default:
                objReporte.iResultado = 0;
                objReporte.sMensaje = "No hay funcionalidad para generar el reporte";
                break;
        }
    }
    #endregion

    #region FUNCIONES ADICIONALES
    /// <summary>
    /// Función que permite convertir las hojas de un excel a un Datatable
    /// </summary>
    /// <param name="sRuta">Ruta donde se encuentra el archivo de Excel</param>
    /// <param name="iCantidadHojas">Cantidad de Hojas que se van a obtener del archivo, de 1 a n</param>
    /// <returns>Un arreglo de tablas, donde cada tabla corresponde a la hoja, comenzando en la primera Hoja</returns>
    public DataTable[] fn_ConvertirExcelATable(string sRuta,int iCantidadHojas)
    {
        //Se crea un arreglo de Tablas
        DataTable[] dtbDatos=new DataTable[iCantidadHojas];
        //Se abre el archivo con la ruta
        using (var stream = File.Open(sRuta, FileMode.Open, FileAccess.Read))
        {
            //Se leen los datos del excel
            using (var reader = ExcelReaderFactory.CreateOpenXmlReader(stream))
            {
                //Se convierte a tabla los datos
                var result = reader.AsDataSet();
                for (int i = 0; i < iCantidadHojas; i++)
                {
                    //Se asigna cada tabla obtenida a su correpondiente
                    dtbDatos[i] = result.Tables[i];
                }
            }
        }
        //Se elimina el archivo
        if (File.Exists(sRuta))
        {
            File.Delete(sRuta);
        }
        //Se regresan las tablas con datos
        return dtbDatos;
    }

    /// <summary>
    /// Función que permite quitar las filas vacias de una Datatable
    /// </summary>
    /// <param name="dtbDatos">Tabla de Datos</param>
    /// <param name="posicion">Columna que debe inluir datos para tomarlo como referencia</param>
    /// <returns>El Datatable sin filas vacias</returns>
    public DataTable fn_EliminarFilasVacias(DataTable dtbDatos,int posicion)
    {
        return (from tbl in dtbDatos.AsEnumerable()
         where tbl.Field<object>(posicion) != null && !string.IsNullOrWhiteSpace(tbl.Field<object>(posicion).ToString().Trim())
         select tbl).CopyToDataTable();
    }
    #endregion
}