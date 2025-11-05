using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using OfficeOpenXml;
using System.IO;
using System.Drawing;
using OfficeOpenXml.Style;

/// <summary>
/// Descripción breve de OrdenPago
/// </summary>
public class OrdenPago
{
    # region VARIABLES
    // Variables de Respuesta
    public string sResultado { set; get; }
    public string sMensaje { set; get; }
    public string sQuery { set; get; }

    // Variables de Objeto
    public string sRuta { set; get; }
    public DataTable objDataColumnas { set; get; }
    public string sRefNumerica { set; get; }
    public string sRefAlfanumerica { set; get; }
    public string sProveedor { set; get; }
    public string sRFC { set; get; }
    public string rfc { set; get; }
    public string sDepartamento { set; get; }
    public string sOficina { set; get; }
    public string sPorcentaje { set; get; }
    public string[] sPorcentajes { set; get; }
    public string sNombreUsuarioCarga { set; get; }
    public string sAutorizador { set; get; }
    public string[] sNombreUsuarioAutoriza { set; get; }
    public string[] aColumnas { set; get; }

    public int iIdDepartamento { set; get; }
    public string sNomDepartamento { set; get; }
    public string[] sOficinas { set; get; }
    public int iIdOficina { set; get; }
    public string sNomOficina { set; get; }
    public int iIdUsuarioA { set; get; }
    public string sNomUsuarioA { set; get; }
    public int iIdProveedor { set; get; }
    public string sNomProveedor { set; get; }
    public int iIdRefCuentaBancaria { set; get; }
    public int iIdProveedorCuentaBancaria { set; get; }
    public string dtFechaSolicitud { set; get; }
    public string dtFechaVencimiento { set; get; }
    public string sCveOrdenCompra { set; get; }
    public string sMonto { set; get; }
    public string sImpuesto { set; get; }
    public string sDetallesI { set; get; }
    public string sDetallesII { set; get; }
    public string sDescripcion { set; get; }
    public string refNumerica { set; get; }
    public string refNumericaP { set; get; }
    public string refAlfanumerica { set; get; }
    public string refAlfanumericaP { set; get; }
    public int iIdUsuarioCarga { set; get; }
    public string sNomUsuarioC { set; get; }
    public string sOficinaPorcentaje { set; get; }
    public string[] sCalculoPorcentaje { set; get; }

    public int iIdComitente { set; get; }
    public int iIdTipoReferencia { set; get; }
    public string sRefCuentaBancariaRefNumOAlf { set; get; }
    public int iIdRefCBVariable { set; get; }
    public string sTablaCarga { set; get; }
    public int iIdBanco { set; get; }
    public string sContenido { set; get; }
    public string[] sAreas { set; get;}
    public string sIdAreas { set; get; }
    public string sNomenclatura { set; get; }

    // Instancia de listas de Orden de Compra
    List<OrdenPago> lOrdenPagoDepartamento = new List<OrdenPago>();
    List<OrdenPago> lOrdenPagoOficina = new List<OrdenPago>();
    List<OrdenPago> lOrdenPagoAutorizado = new List<OrdenPago>();
    List<OrdenPago> lOrdenPagoProveedor = new List<OrdenPago>();
    List<OrdenPago> lOrdenPagoReferencias = new List<OrdenPago>();
    List<OrdenPago> lstProveedorCuentaBancaria = new List<OrdenPago>();
    List<OrdenPago> lstReferenciaCuentaBancaria = new List<OrdenPago>();
    List<OrdenPago> lstReferenciasCuentasBancarias = new List<OrdenPago>();
    List<string> lstCvesOrdenesCompra = new List<string>();
    List<string> lstEstatusOrdenCompra = new List<string>();
    # endregion

    # region LEER EXCEL E INSERTARLO EN BD
    /// <summary>
    /// Función para crear DataTable de las columnas del Excel.
    /// </summary>
    /// <param name="iHoja"></param>
    public void fn_CrearDataTableExcel(int iHoja)
    {
        try
        {
            // Instancias
            Conexion objConexion = new Conexion();
            DataTable objData = new DataTable();

            // Declaración de Variables
            string sQuery = "";
            // Squery para obtener todas las plantillas de las ordenes de pago.
            sQuery = "select * from cColumnaPlantillaOrdenPago where iIdPlantilla = (select TOP 1 cP.iId from cPlatillaOrdenPago cP where iActivo = 1 and iIdHoja = " + iHoja + " order by iIndice Desc)";
            // Crea DataTable de las columnas que vendrán en el excel.
            objData = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
            // Verifica que el DataTable tenga errores.
            if (!objData.HasErrors)
            {
                if (objData.Rows.Count > 0)
                {
                    this.objDataColumnas = objData;
                    this.sResultado = "1";
                    this.sMensaje = "DataTable creado correctamente.";
                }
                else
                {
                    this.sResultado = "0";
                    this.sMensaje = "El DataTable no tine datos.";
                }
            }
            else
            {
                this.sResultado = "0";
                this.sMensaje = "La plantilla no contiene encabezados.";
            }
            //return objData;
        }
        catch (Exception ex)
        {
            this.sResultado = "0";
            this.sMensaje = ex.Message;
        }
    }

    /// <summary>
    /// Función para leer el Excel.
    /// </summary>
    public void fn_LeerExcel()
    {
        try
        {
            // Instancia clases.
            ExcelData objExcelData = new ExcelData(this.sRuta);
            DataTable objDataTable = new DataTable();
            DataTable objDatos = new DataTable();
            Conexion objConexion = new Conexion();
            ExpresionRegular objExpresionRegular = new ExpresionRegular();

            // Ruta de Archivo de Error.
            string sFecha = DateTime.Now.ToString("ddMMyyyyhhmmss");
            string sRutaArchivoError = HttpContext.Current.Server.MapPath("../../Documentos/GastosPropios/ArchivosErrores/ListaErrores" + sFecha + ".xlsx");
            ExcelPackage objExcelErrores = new ExcelPackage(new FileInfo(sRutaArchivoError));
            var objHojaErrores = objExcelErrores.Workbook.Worksheets.Add("Errores");
            this.sRuta = "../../Documentos/GastosPropios/ArchivosErrores/ListaErrores" + sFecha + ".xlsx";

            // Declaración de Varibales
            bool iEliminarRow = false, iObligatorio = true, iIsValido = true, iFilaValida = true, banFisrt = true, banAgregar = true,
                banFactFisrt = true, bOrdenCompra = true, banVariale = true, banRFC = true;
            int iContador = 0, iInicioFilas = 8, iContadorFila = 0, iFilaExcelError = 2, iColumnaExcelError = 1, iCol = 1, numColumna = 0, iNumExcelError = 0, numFila = 0;
            decimal sumaPorcentajes = 0;
            string sContenido = "", isExcel = "1"; 
            char cPade = '|', cEspacio = ' ', cDiagonal = '/';
            bool bGrupo1 = true, bGrupo2 = false, bGrupo3 = false, bFirst = true, bFinish = true;
            string[] sResQuery = {};

            // Declaración de listas para los errores.
            List<string> lstCamposExcel = new List<string>();
            List<List<ListaError>> lstFilasErrores = new List<List<ListaError>>();
            List<ListaError> lstColumnaErrro = new List<ListaError>();
            ListaError objError = new ListaError();
            // Inicializa lista para agregar las claves de las órdenes de compra
            lstCvesOrdenesCompra = new List<string>();
            List<string> lstFacturas = new List<string>();
            List<string> lstProveedores = new List<string>();
            List<string> lstEncabezados = new List<string>();
            List<string> lstErrorEncabezados = new List<string>();

            // Crea encabezado del Excel.
            fn_CrearDataTableExcel(0);

            // Verifica que el excel no tenga errores y contenga columnas.
            if(this.sResultado.Equals("1")) {
                try
                {
                    objDataTable = objExcelData.getData(true).CopyToDataTable();
                }
                catch (Exception ex)
                {
                    isExcel = "2";
                }

                if (isExcel == "1") // Si el valor es 1 significa que el formato del excel es correcto.
                {
                    // Colores de Celdas.
                    Color obj_colorBlanco = System.Drawing.ColorTranslator.FromHtml("#fff");
                    Color obj_colorRojo = System.Drawing.ColorTranslator.FromHtml("#a94442");
                    Color obj_colorAzulRey = System.Drawing.ColorTranslator.FromHtml("#002060");
                    Color obj_colorAzulClaro = System.Drawing.ColorTranslator.FromHtml("#538DD5");
                    Color obj_colorVerde = System.Drawing.ColorTranslator.FromHtml("#00B050");

                    // Foreach para llenar DataTable con las columnas del excel.
                    foreach (DataRow objFila in this.objDataColumnas.Rows)
                    {
                        // Se agregan encabezados de Excel.
                        objDatos.Columns.Add(objFila["sNombreColumna"].ToString());
                        objHojaErrores.Cells[1, iContador+1].Value = objFila["sNombreColumna"].ToString().ToUpper();
                        objHojaErrores.Cells[1, iContador + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        objHojaErrores.Cells[1, iContador + 1].Style.Font.Color.SetColor(obj_colorBlanco);
                        objHojaErrores.Cells[1, iContador + 1].Worksheet.DefaultColWidth = 24;
                        objHojaErrores.Cells[1, iContador + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        objHojaErrores.Cells[1, iContador + 1].Style.VerticalAlignment = ExcelVerticalAlignment.Distributed;

                        if (bGrupo1) // Coloca color azul Rey.
                        {
                            objHojaErrores.Cells[1, iContador + 1].Style.Fill.BackgroundColor.SetColor(obj_colorAzulRey);
                        }
                        else if (bGrupo2) // Coloca color azul claro.
                        {
                            objHojaErrores.Cells[1, iContador + 1].Style.Fill.BackgroundColor.SetColor(obj_colorAzulClaro);
                        }
                        else if (bGrupo3) // Coloca color verde.
                        {
                            objHojaErrores.Cells[1, iContador + 1].Style.Fill.BackgroundColor.SetColor(obj_colorVerde);
                        }

                        // Ifs para los encabezados, determina el color.
                        if (objFila["sNombreColumna"].ToString().ToUpper() == "AUTORIZADO POR")
                        {
                            bGrupo1 = false;
                            bGrupo2 = true;
                        }
                        else if (objFila["sNombreColumna"].ToString().ToUpper() == "DESCRIPCIÓN")
                        {
                            bGrupo2 = false;
                            bGrupo1 = true;
                        }
                        else if (objFila["sNombreColumna"].ToString().ToUpper() == "VENCIMIENTO")
                        {
                            bGrupo1 = false;
                            bGrupo3 = true;
                        }
                    
                        iContador++;
                    }
                    /// Llena lista con encabezados para validación del formato de Excel.
                    lstEncabezados.Add("INDUCTOR"); 
                    lstEncabezados.Add("DEPARTAMENTO");
                    lstEncabezados.Add("OFICINA");
                    lstEncabezados.Add("PORCENTAJE");
                    lstEncabezados.Add("AUTORIZADO POR");
                    lstEncabezados.Add("ORDEN DE COMPRA /TRANSACCIÓN");
                    lstEncabezados.Add("PROVEEDOR");
                    lstEncabezados.Add("RFC");
                    lstEncabezados.Add("MONTO");
                    lstEncabezados.Add("IMPUESTO");
                    lstEncabezados.Add("REFERENCIA NUMERICA");
                    lstEncabezados.Add("REFERENCIA ALFANUMERICA");
                    lstEncabezados.Add("DETALLES ADICIONALES I / FACTURA");
                    lstEncabezados.Add("DETALLES ADICIONALES II");
                    lstEncabezados.Add("DESCRIPCIÓN");
                    lstEncabezados.Add("VENCIMIENTO");

                    iContadorFila = 0;
                    // Obtiene el número de columnas que tiene el excel.
                    numColumna = objDataTable.Columns.Count;
                    // Obtiene el número de filas que tiene el excel.
                    numFila = objDataTable.Rows.Count;

                    // Si no cumple con la validación, manda el error de validación de formato.
                    if (numColumna > 15 && numFila > 7 && objDataTable.Rows[7].ItemArray[15].ToString().Trim().ToUpper() == "VENCIMIENTO")
                    {
                        // Foreach para verificar que el encabezado del excel cumple con el formato correcto.
                        foreach (DataRow objFila in objDataTable.Rows)
                        {
                            /// Al llegar a la fila con la posición 7, significa que va a leer los encabezados.
                            if (iContadorFila == 7)
                            {
                                // Recorre la lista de encabezados del excel.
                                foreach (var encabezado in lstEncabezados)
                                {
                                    // Ignora el campo inductor
                                    if (encabezado != "INDUCTOR")
                                    {
                                        // Si en la lista no contiene los nombres de los encabezados que están en el excel, manda error.
                                        if (!lstEncabezados.Contains(objFila[iCol].ToString().Trim().ToUpper()))
                                        {
                                            isExcel = "2";
                                            iNumExcelError = iCol;
                                            if (objFila[iCol].ToString().Trim().ToUpper() != "VO.BO. PATY C" || objFila[iCol].ToString().Trim().ToUpper() != "ESTATUS")
                                                lstErrorEncabezados.Add("1" + objFila[iCol].ToString().Trim().ToUpper());
                                            else
                                                lstErrorEncabezados.Add(iCol.ToString());
                                        }
                                        else
                                        {
                                            // Inserta el campo Inductor
                                            if (!lstErrorEncabezados.Contains("INDUCTOR"))
                                                lstErrorEncabezados.Add("INDUCTOR");
                                            lstErrorEncabezados.Add(objFila[iCol].ToString().Trim().ToUpper());
                                        }
                                        iCol++;
                                    }
                                }
                            }
                            iContadorFila++;
                        }
                    }
                    else
                        isExcel = "2";

                    if (isExcel == "1")
                    {
                        iContadorFila = 0;
                        try
                        {
                            // Foreach para recorrer el excel y eliminar las 8 primeras filas.
                            foreach (DataRow objFila in objDataTable.Rows)
                            {
                                // Inicializa variables
                                iEliminarRow = true;
                                iContador = 0;

                                // Checa cada uno de los campos de las columnas.
                                foreach (DataRow objFilaEncabezado in objDataColumnas.Rows)
                                {
                                    // Checa que toda la fila que no venga vacía
                                    iEliminarRow = !string.IsNullOrEmpty(objFila[iContador].ToString()) ? false : iEliminarRow;
                                    iContador++;
                                }

                                // Después de eliminar las primeras 8 filas, checa que no vengan vacios los primeros campos de la columna 
                                // (INDUCTOR | 0, DEPARTAMENTO | 1, OFICINA | 2, PORCENTAJE | 3, AUTORIZADO POR | 4, ORDEN DE COMPRA /TRANSACCIÓN | 5, PROVEEDOR | 6).
                                bFinish = iContadorFila > 8 && string.IsNullOrEmpty(objFila[0].ToString()) && string.IsNullOrEmpty(objFila[1].ToString())
                                    && string.IsNullOrEmpty(objFila[2].ToString()) && string.IsNullOrEmpty(objFila[3].ToString()) && string.IsNullOrEmpty(objFila[4].ToString())
                                    && string.IsNullOrEmpty(objFila[5].ToString()) ? false : bFinish;

                                // Si no se cumple condición, no se agrega una nueva fila al Datatable.
                                if (!iEliminarRow && bFinish && iContadorFila >= iInicioFilas)
                                {
                                    DataRow objNewFila = objDatos.NewRow(); ;
                                    objDatos.Rows.Add(objNewFila);
                                    iContador = 0;
                                    foreach (DataRow objFilaEncabezado in objDataColumnas.Rows)
                                    {
                                        objNewFila[objFilaEncabezado["sNombreColumna"].ToString()] = objFila[iContador];
                                        iContador++;
                                    }
                                }
                                iContadorFila++;
                            }
                        }
                        catch (Exception ex)
                        {
                            isExcel = "2";
                        }
                    }
                }
            }///fin foreach filas
            if (isExcel == "1")
            {
                // Foreach para recorrer las filas que tiene el excel y las valida.
                foreach (DataRow objFila in objDatos.Rows)
                {
                    iContador = 0;
                    iFilaValida = true;
                    lstColumnaErrro = new List<ListaError>();
                    List<string> lstTiposReferencia = new List<string>();
                    banVariale = true; 
                    banRFC = true;
                    bOrdenCompra = true;
                    sumaPorcentajes = 0;
                    // foreach para recorrer las columnas de la fila que contiene el excel.
                    foreach (DataRow objFilaEncabezado in objDataColumnas.Rows)
                    {
                        objError = new ListaError();
                        Boolean iIsVacio = true;
                        sContenido = objFila[objFilaEncabezado["sNombreColumna"].ToString()].ToString();
                        iObligatorio = bool.Parse(objFilaEncabezado["iObligatorio"].ToString());
                        objError.iError = false;
                        objError.sContenido = sContenido;
                        if (iObligatorio)
                        {
                            iIsValido = string.IsNullOrEmpty(sContenido) ? false : iIsValido;
                            iFilaValida = string.IsNullOrEmpty(sContenido) ? false : iFilaValida;
                            objError.iError = string.IsNullOrEmpty(sContenido) ? true : objError.iError;
                            objError.sContenido = string.IsNullOrEmpty(sContenido) ? "Este campo es obligatorio, no puede estar vacío." : sContenido;
                            iIsVacio = string.IsNullOrEmpty(sContenido) ? false : iIsVacio;
                        }
                        if (iContador == 1)
                        {
                            if (iIsVacio)
                            {
                                sDepartamento = objFila["DEPARTAMENTO"].ToString().Trim();
                                sAreas = sDepartamento.Split(cDiagonal);
                                // Valida que no contenga caracteres especiales u otro caracter que no sea letras.
                                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, sDepartamento, "^[A-Za-zÀ-ÿ\\s]+(\\/([A-Za-zÀ-ÿ\\s]+))*$", "El campo departamento no cumple con el formato adecuado.");

                                banVariale = !objExpresionRegular.bError ? false : banVariale;
                                iIsValido = !objExpresionRegular.bError ? false : iIsValido;
                                iFilaValida = !objExpresionRegular.bError ? false : iFilaValida;
                                objError.iError = !objExpresionRegular.bError ? true : objError.iError;
                                objError.sContenido = !objExpresionRegular.bError ? objExpresionRegular.sMensaje : sContenido;

                                if (banVariale)
                                {
                                    for (int i = 0; i < sAreas.Length; i++)
                                    {
                                        sQuery = "select idArea from cArea where nomArea = '" + sAreas[i] + "' or nomenclatura = '" + sAreas[i] + "'";
                                        sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                                        iIsValido = sResQuery[1] == "" ? false : iIsValido;
                                        iFilaValida = sResQuery[1] == "" ? false : iFilaValida;
                                        objError.iError = sResQuery[1] == "" ? true : objError.iError;
                                        objError.sContenido = sResQuery[1] == "" ? "El área " + sAreas[i] + " no se encuentra registrada." : sContenido;
                                        // Si encuentra error, para el for.
                                        if (objError.iError)
                                            break;
                                    }
                                }
                                banVariale = true;
                            }
                        }
                        if (iContador == 2)
                        {
                            if (iIsVacio)
                            {
                                sOficina = objFila["OFICINA"].ToString().Trim().ToUpper();
                                sOficinas = sOficina.Split(cPade);

                                // Valida que no contenga caracteres especiales u otro caracter que no sea letras.
                                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, sOficina, "^[A-Za-zÀ-ÿ\\s]+(\\|([A-Za-zÀ-ÿ\\s]+))*$", "El campo oficina no cumple con el formato adecuado.");

                                iIsValido = !objExpresionRegular.bError ? false : iIsValido;
                                iFilaValida = !objExpresionRegular.bError ? false : iFilaValida;
                                objError.iError = !objExpresionRegular.bError ? true : objError.iError;
                                objError.sContenido = !objExpresionRegular.bError ? objExpresionRegular.sMensaje : sContenido;
                                // Variable para verificar que la oficina es incorrecta.
                                banVariale = !objExpresionRegular.bError ? false : banVariale;

                                if (banVariale)
                                {
                                    for (int i = 0; i < sOficinas.Length; i++)
                                    {
                                        sQuery = "select idOficina from tOficina where nombreOficina = '" + sOficinas[i].Trim() + "' or nomenclatura = '" + sOficinas[i].Trim() + "'";
                                        sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                                        iIsValido = sResQuery[1] == "" ? false : iIsValido;
                                        iFilaValida = sResQuery[1] == "" ? false : iFilaValida;
                                        objError.iError = sResQuery[1] == "" ? true : objError.iError;
                                        objError.sContenido = sResQuery[1] == "" ? "La oficina " + sOficinas[i] + " no se encuentra registrada." : sContenido;
                                        banVariale = sResQuery[1] == "" ? false : banVariale;
                                        // Si encuentra error, para el for.
                                        if (objError.iError)
                                            break;
                                    }
                                }
                            }
                            else
                                banVariale = false;
                        }
                        // Validación para el porcentaje de las oficinas.
                        if (iContador == 3)
                        {
                            if (iIsVacio)
                            {
                                if (banVariale)
                                {
                                    sPorcentaje = objFila["PORCENTAJE"].ToString();
                                    sPorcentajes = sPorcentaje.Split(cPade);

                                    // Valida que no contenga caracteres especiales u otro caracter que no sea una pleca y números decimales.
                                    objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, sPorcentaje, "^((([\\d]+(\\.[\\d]+)?)|(\\.[\\d]))+(((\\|[\\d]+)(\\.[\\d]+)?)|(\\|[\\.]{1}[\\d]+))*)$", "El campo porcentaje no cumple con el formato adecuado.");

                                    banVariale = !objExpresionRegular.bError ? false : banVariale;
                                    iIsValido = !objExpresionRegular.bError ? false : iIsValido;
                                    iFilaValida = !objExpresionRegular.bError ? false : iFilaValida;
                                    objError.iError = !objExpresionRegular.bError ? true : objError.iError;
                                    objError.sContenido = !objExpresionRegular.bError ? objExpresionRegular.sMensaje : sContenido;

                                    if (banVariale)
                                    {
                                        if (sPorcentajes.Length != sOficinas.Length)
                                        {
                                            if (sPorcentajes.Length > sOficinas.Length)
                                            {
                                                iIsValido = false;
                                                iFilaValida = false;
                                                objError.iError = true;
                                                objError.sContenido = "Ingresaste más porcentajes que oficinas, favor de ingresar el mismo número de oficinas y porcentajes.";
                                            }
                                            else if (sPorcentajes.Length < sOficinas.Length)
                                            {
                                                iIsValido = false;
                                                iFilaValida = false;
                                                objError.iError = true;
                                                objError.sContenido = "Ingresaste menos porcentajes que oficinas, favor de ingresar el mismo número de oficinas y porcentajes.";
                                            }
                                        }
                                        else
                                        {
                                            // Recorre el número de porcentajes que vienen en el excel, para verificar que cumplen con el 100%.
                                            for (int i = 0; i < sPorcentajes.Length; i++)
                                            {
                                                sumaPorcentajes += decimal.Parse(sPorcentajes[i]);
                                            }
                                            if (sumaPorcentajes != 100)
                                            {
                                                if (sumaPorcentajes == 0)
                                                {
                                                    iIsValido = false;
                                                    iFilaValida = false;
                                                    objError.iError = true;
                                                    objError.sContenido = "El porcentaje es incorrecto, el valor total del campo debe de ser 100%.";
                                                }
                                                else if (sumaPorcentajes > 100)
                                                {
                                                    iIsValido = false;
                                                    iFilaValida = false;
                                                    objError.iError = true;
                                                    objError.sContenido = "El porcentaje es incorrecto, la cantidad ingresada excede del 100%.";
                                                }
                                                else if (sumaPorcentajes < 100)
                                                {
                                                    iIsValido = false;
                                                    iFilaValida = false;
                                                    objError.iError = true;
                                                    objError.sContenido = "El porcentaje es incorrecto, la cantidad ingresada es menor del 100%.";
                                                }
                                            }
                                        }
                                    }
                                    banVariale = true;
                                }
                                else
                                {
                                    iIsValido = false;
                                    iFilaValida = false;
                                    objError.iError = true;
                                    objError.sContenido = "El campo oficina es incorrecto.";
                                    banVariale = true;
                                }
                            }
                        }
                        if (iContador == 4)
                        {
                            if (iIsVacio)
                            {
                                sAutorizador = objFila["AUTORIZADO POR"].ToString().Trim().ToUpper();
                                sNombreUsuarioAutoriza = sAutorizador.Split(cEspacio);

                                // Valida que la cadena venga con el formato correcto del usuario (Nombre Apellido).
                                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, sAutorizador, "^[A-Za-zÀ-ÿ]+(\\s[A-Za-zÀ-ÿ]+)$", "El campo autorizado por, no cumple con el formato adecuado.");

                                banVariale = !objExpresionRegular.bError ? false : banVariale;
                                iIsValido = !objExpresionRegular.bError ? false : iIsValido;
                                iFilaValida = !objExpresionRegular.bError ? false : iFilaValida;
                                objError.iError = !objExpresionRegular.bError ? true : objError.iError;
                                objError.sContenido = !objExpresionRegular.bError ? objExpresionRegular.sMensaje : sContenido;

                                if (banVariale)
                                {
                                    sQuery = "select idUsuario from tUsuarios where nomUsuario = '" + sNombreUsuarioAutoriza[0] + "' and apPaterno = '" + sNombreUsuarioAutoriza[1] + "'";
                                    sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                                    iIsValido = sResQuery[1] == "" ? false : iIsValido;
                                    iFilaValida = sResQuery[1] == "" ? false : iFilaValida;
                                    objError.iError = sResQuery[1] == "" ? true : objError.iError;
                                    objError.sContenido = sResQuery[1] == "" ? "El Usuario no se encuentra registrado." : sContenido;
                                }
                                banVariale = true;
                            }
                        }
                        // Validación de la clave de Orden de Compra
                        if (iContador == 5)
                        {
                            sCveOrdenCompra = objFila["ORDEN DE COMPRA /TRANSACCIÓN"].ToString().Trim().ToUpper();

                            if (iIsVacio)
                            {
                                // Valida que la cadena venga con el formato correcto del usuario (Nombre Apellido).
                                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, sCveOrdenCompra, "^[A-Za-z\\d]+$", "El campo orden de compra no cumple con el formato adecuado.");

                                banVariale = !objExpresionRegular.bError ? false : banVariale;
                                iIsValido = !objExpresionRegular.bError ? false : iIsValido;
                                iFilaValida = !objExpresionRegular.bError ? false : iFilaValida;
                                objError.iError = !objExpresionRegular.bError ? true : objError.iError;
                                objError.sContenido = !objExpresionRegular.bError ? objExpresionRegular.sMensaje : sContenido;

                                if (banVariale)
                                {
                                    if (banFisrt)
                                        lstCvesOrdenesCompra.Add(sCveOrdenCompra);
                                    // Recorre las órdenes de compra que ya se agregarón.
                                    foreach (var sCvesCompra in lstCvesOrdenesCompra)
                                    {
                                        if (!banFisrt)
                                        {
                                            banVariale = sCvesCompra == sCveOrdenCompra ? false : banVariale;
                                            if (!banVariale)
                                            {
                                                iIsValido = false;
                                                iFilaValida = false;
                                                objError.iError = true;
                                                objError.sContenido = "La órden de compra " + sCvesCompra + " no puede repetirse.";
                                                banAgregar = false;
                                                bOrdenCompra = false;
                                                break;
                                            }
                                        }
                                    }
                                    if (!banFisrt)
                                    {
                                        if (banAgregar)
                                            lstCvesOrdenesCompra.Add(sCveOrdenCompra);
                                    }
                                    else
                                        banFisrt = false;

                                }
                                else
                                {
                                    bOrdenCompra = false;
                                }
                                // Inicializa variables para otros errores.
                                banVariale = true;
                                banAgregar = true;
                            }
                            else
                            {
                                bOrdenCompra = false;
                            }
                            banVariale = true;
                        }
                        if (iContador == 6)
                        {
                            if (iIsVacio)
                            {
                                sProveedor = objFila["PROVEEDOR"].ToString();
                                // Valida que la cadena venga con el formato correcto del proveedor (Nombre) acepta números.
                                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, sProveedor, "^[A-Za-z\\s\\d\\.\\,]+$", "El campo proveedor no cumple con el formato adecuado.");

                                //banVariale = !objExpresionRegular.bError ? false : banVariale;
                                iIsValido = !objExpresionRegular.bError ? false : iIsValido;
                                iFilaValida = !objExpresionRegular.bError ? false : iFilaValida;
                                objError.iError = !objExpresionRegular.bError ? true : objError.iError;
                                objError.sContenido = !objExpresionRegular.bError ? objExpresionRegular.sMensaje : sContenido;
                            }
                        }
                        if (iContador == 7)
                        {
                            if (iIsVacio)
                            {
                                sRFC = objFila["RFC"].ToString().Trim();
                                // Valida que la cadena venga con el formato correcto del proveedor (Nombre) acepta números.
                                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, sRFC, "^[A-Z\\d]+$", "El campo rfc no cumple con el formato adecuado.");

                                banVariale = !objExpresionRegular.bError ? false : banVariale;
                                iIsValido = !objExpresionRegular.bError ? false : iIsValido;
                                iFilaValida = !objExpresionRegular.bError ? false : iFilaValida;
                                objError.iError = !objExpresionRegular.bError ? true : objError.iError;
                                objError.sContenido = !objExpresionRegular.bError ? objExpresionRegular.sMensaje : sContenido;

                                if (banVariale)
                                {
                                    sQuery = "select idProveedor from tProveedor where rfc = '" + sRFC + "'";
                                    sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                                    if (sResQuery[1] == "")
                                    {
                                        iIsValido = false;
                                        iFilaValida = false;
                                        objError.iError = true;
                                        objError.sContenido = "El rfc no se encuentra registrado.";
                                        banRFC = false;
                                    }
                                }
                                banVariale = true;
                            }
                            else
                                banRFC = false;
                            // Se setea variable para manipular otros errores
                            banVariale = true;
                        }
                        // Validación para el monto.
                        if (iContador == 8)
                        {
                            if (iIsVacio)
                            {
                                // Valida que la cadena venga con el formato correcto de la referencia numérica acepta solo números.
                                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objFila["Monto"].ToString(), "^[0-9]+(\\.[0-9]+)?$", "El campo monto no cumple con el formato adecuado.");

                                iIsValido = !objExpresionRegular.bError ? false : iIsValido;
                                iFilaValida = !objExpresionRegular.bError ? false : iFilaValida;
                                objError.iError = !objExpresionRegular.bError ? true : objError.iError;
                                objError.sContenido = !objExpresionRegular.bError ? objExpresionRegular.sMensaje : sContenido;
                                banVariale = !objExpresionRegular.bError ? false : banVariale;

                                if (banVariale)
                                {
                                    if (objFila["Monto"].ToString() == "0")
                                    {
                                        iIsValido = false;
                                        iFilaValida = false;
                                        objError.iError = true;
                                        objError.sContenido = "El campo monto es incorrecto, favor de ingresar una cantidad entera diferente de 0.";
                                    }
                                }
                            }
                        }
                        // Validación para el impuesto.
                        if (iContador == 9)
                        {
                            // Valida que la cadena venga con el formato correcto de la referencia numérica acepta solo números.
                            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objFila["Impuesto"].ToString().Trim(), "^[0-9]*(\\.[0-9]+)?$", "El campo impuesto no cumple con el formato adecuado.");

                            iIsValido = !objExpresionRegular.bError ? false : iIsValido;
                            iFilaValida = !objExpresionRegular.bError ? false : iFilaValida;
                            objError.iError = !objExpresionRegular.bError ? true : objError.iError;
                            objError.sContenido = !objExpresionRegular.bError ? objExpresionRegular.sMensaje : sContenido;
                        }
                        if (iContador == 10)
                        {
                            if (objFila["Referencia Numerica"].ToString() != "")
                            {
                                if (banRFC)
                                {
                                    // Valida que la cadena venga con el formato correcto de la referencia numérica acepta solo números.
                                    objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objFila["Referencia Numerica"].ToString().Trim(), "^[\\d]*$", "El campo referencia numérica no cumple con el formato adecuado.");

                                    banVariale = !objExpresionRegular.bError ? false : banVariale;
                                    iIsValido = !objExpresionRegular.bError ? false : iIsValido;
                                    iFilaValida = !objExpresionRegular.bError ? false : iFilaValida;
                                    objError.iError = !objExpresionRegular.bError ? true : objError.iError;
                                    objError.sContenido = !objExpresionRegular.bError ? objExpresionRegular.sMensaje : sContenido;
                                    if (banVariale)
                                    {
                                        sRefNumerica = objFila["Referencia Numerica"].ToString().Trim();
                                        sQuery = "select COUNT(trcb.idReferenciaCuentaBancaria) from tReferenciaCuentaBancaria trcb join tProveedorCuentasBancarias tpcb " +
                                                 " on trcb.idProveedorCuentasBancarias = tpcb.idProveedorCuentasBancarias join tProveedor tp" +
                                                 " on tpcb.idProveedor = tp.idProveedor" +
                                                 " where trcb.referenciaNumerica = '" + sRefNumerica + "' and tp.rfc = '" + sRFC + "' and trcb.idComitente = " + iIdComitente + "";
                                        sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                                        if (sResQuery[1] == "0")
                                        {
                                            sQuery = "select trcb.idTipoReferencia from tReferenciaCuentaBancaria trcb join tProveedorCuentasBancarias tpcb " +
                                                     " on trcb.idProveedorCuentasBancarias = tpcb.idProveedorCuentasBancarias join tProveedor tp" +
                                                     " on tpcb.idProveedor = tp.idProveedor" +
                                                     " where tp.rfc = '" + sRFC + "' and tp.rfc = '" + sRFC + "' and trcb.idComitente = " + iIdComitente + "";
                                            lstTiposReferencia = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
                                            if (lstTiposReferencia.Count > 1)
                                            {
                                                if (!lstTiposReferencia.Contains("44"))
                                                {
                                                    iIsValido = false;
                                                    iFilaValida = false;
                                                    objError.iError = true;
                                                    objError.sContenido = "La referencia es incorrecta.";
                                                }
                                            }
                                            else
                                            {
                                                sQuery = "select COUNT(trcb.idReferenciaCuentaBancaria) from tReferenciaCuentaBancaria trcb join tProveedorCuentasBancarias tpcb " +
                                                     " on trcb.idProveedorCuentasBancarias = tpcb.idProveedorCuentasBancarias join tProveedor tp" +
                                                     " on tpcb.idProveedor = tp.idProveedor" +
                                                     " where tp.rfc = '" + sRFC + "' and trcb.idComitente = " + iIdComitente + "";
                                                sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                                                // No corresponde al proveedor ni al comitente.
                                                iIsValido = sResQuery[1] == "0" ? false : iIsValido;
                                                iFilaValida = sResQuery[1] == "0" ? false : iFilaValida;
                                                objError.iError = sResQuery[1] == "0" ? true : objError.iError;
                                                objError.sContenido = sResQuery[1] == "0" ? "Esta referencia no corresponde con la cuenta bancaria." : sContenido;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    iIsValido = false;
                                    iFilaValida = false;
                                    objError.iError = true;
                                    objError.sContenido = "El rfc o el proveedor es incorrecto, tienen que estar ligados a la referencia numérica.";
                                }
                            }
                            // Variable se coloca en True para poder poder manipular otros errores.
                            banVariale = true;
                        }
                        if (iContador == 11)
                        {
                            if (objFila["Referencia Alfanumerica"].ToString() != "")
                            {
                                if (banRFC)
                                {
                                    // Valida que la cadena venga con el formato correcto de la referencia alfanumérica acepta solo números y letras.
                                    objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objFila["Referencia Alfanumerica"].ToString().Trim(), "^[\\dA-Za-z]*$", "El campo referencia alfanumérica no cumple con el formato adecuado.");

                                    banVariale = !objExpresionRegular.bError ? false : banVariale;
                                    iIsValido = !objExpresionRegular.bError ? false : iIsValido;
                                    iFilaValida = !objExpresionRegular.bError ? false : iFilaValida;
                                    objError.iError = !objExpresionRegular.bError ? true : objError.iError;
                                    objError.sContenido = !objExpresionRegular.bError ? objExpresionRegular.sMensaje : sContenido;

                                    if (banVariale)
                                    {
                                        sRefAlfanumerica = objFila["Referencia Alfanumerica"].ToString().Trim();
                                        sQuery = "select COUNT(trcb.idReferenciaCuentaBancaria) from tReferenciaCuentaBancaria trcb join tProveedorCuentasBancarias tpcb " +
                                                 " on trcb.idProveedorCuentasBancarias = tpcb.idProveedorCuentasBancarias join tProveedor tp" +
                                                 " on tpcb.idProveedor = tp.idProveedor" +
                                                 " where trcb.referenciaAlfanumerica = '" + sRefAlfanumerica + "' and tp.rfc = '" + sRFC + "' and trcb.idComitente = " + iIdComitente + "";
                                        sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                                        if (sResQuery[1] == "0")
                                        {
                                            // Limpia lista para poder verificar si es variable o no.
                                            lstTiposReferencia = new List<string>();
                                            sQuery = "select trcb.idTipoReferencia from tReferenciaCuentaBancaria trcb join tProveedorCuentasBancarias tpcb " +
                                                     " on trcb.idProveedorCuentasBancarias = tpcb.idProveedorCuentasBancarias join tProveedor tp" +
                                                     " on tpcb.idProveedor = tp.idProveedor" +
                                                     " where tp.rfc = '" + sRFC + "' and tp.rfc = '" + sRFC + "' and trcb.idComitente = " + iIdComitente + "";
                                            lstTiposReferencia = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
                                            if (lstTiposReferencia.Count > 1)
                                            {
                                                if (!lstTiposReferencia.Contains("44"))
                                                {
                                                    iIsValido = false;
                                                    iFilaValida = false;
                                                    objError.iError = true;
                                                    objError.sContenido = "La referencia es incorrecta.";
                                                }
                                            }
                                            else
                                            {
                                                sQuery = "select COUNT(trcb.idReferenciaCuentaBancaria) from tReferenciaCuentaBancaria trcb join tProveedorCuentasBancarias tpcb " +
                                                     " on trcb.idProveedorCuentasBancarias = tpcb.idProveedorCuentasBancarias join tProveedor tp" +
                                                     " on tpcb.idProveedor = tp.idProveedor" +
                                                     " where tp.rfc = '" + sRFC + "' and trcb.idComitente = " + iIdComitente + "";
                                                sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                                                // No corresponde al proveedor ni al comitente.
                                                iIsValido = sResQuery[1] == "0" ? false : iIsValido;
                                                iFilaValida = sResQuery[1] == "0" ? false : iFilaValida;
                                                objError.iError = sResQuery[1] == "0" ? true : objError.iError;
                                                objError.sContenido = sResQuery[1] == "0" ? "Esta referencia no corresponde con la cuenta bancaria." : sContenido;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    iIsValido = false;
                                    iFilaValida = false;
                                    objError.iError = true;
                                    objError.sContenido = "El rfc o el proveedor es incorrecto, tienen que estar ligados a la referencia alfanumérica.";
                                }
                            }
                            // Variable se coloca en True para poder manipular otros errores.
                            banVariale = true;
                        }
                        // Validación para los detalles I
                        if (iContador == 12)
                        {
                            if (iIsVacio)
                            {
                                if (banRFC)
                                {
                                    sDetallesI = objFila["Detalles Adicionales I / FACTURA"].ToString().Trim().ToUpper();
                                    // Valida que la cadena venga con el formato correcto de la referencia alfanumérica acepta números y letras.
                                    objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, sDetallesI, "^((([A-Z,.]|[a-z]|[\\s]|[\\d]|[À-ÿ]){20})?|([A-Z\\s\\d]*))$", "El campo detalles I/ Factura no cumple con el formato adecuado.");

                                    //banVariale = !objExpresionRegular.bError ? false : banVariale;
                                    iIsValido = !objExpresionRegular.bError ? false : iIsValido;
                                    iFilaValida = !objExpresionRegular.bError ? false : iFilaValida;
                                    objError.iError = !objExpresionRegular.bError ? true : objError.iError;
                                    objError.sContenido = !objExpresionRegular.bError ? objExpresionRegular.sMensaje : sContenido;
                                    banVariale = !objExpresionRegular.bError ? false : banVariale;

                                    // Checa que no se repita.
                                    if (banVariale)
                                    {
                                        if (banFactFisrt)
                                            lstFacturas.Add(sDetallesI + sProveedor);

                                        if (!banFactFisrt)
                                        {
                                            if (!lstFacturas.Contains(sDetallesI + sProveedor))
                                            {
                                                lstFacturas.Add(sDetallesI + sProveedor);
                                            }
                                            else if (((sDetallesI + sProveedor) == "PENDIENTE POR PAGAR" + sProveedor) || ((sDetallesI + sProveedor) == "PENDIENTE DE PAGO" + sProveedor) || ((sDetallesI + sProveedor) == "ANTICIPO" + sProveedor))
                                            {
                                                lstFacturas.Add(sDetallesI + sProveedor);
                                            }
                                            else
                                            {
                                                iIsValido = false;
                                                iFilaValida = false;
                                                objError.iError = true;
                                                objError.sContenido = "La factura " + sDetallesI + " con el proveedor " + sProveedor + " no puede repetirse.";
                                                banVariale = false;
                                            }
                                        }
                                        else
                                            banFactFisrt = false;
                                    }
                                    // Checa que la factura no exista.
                                    if (banVariale)
                                    {
                                        if (bOrdenCompra)
                                        {
                                            // Query para verificar las órdenes de compra si están estatus diferente a Nuevo o Rechazo.
                                            sQuery = "Select COUNT(toc.idOrdenCompra) From tOrdenCompra toc join tLogOrdenCompra tloc" +
                                                    " on toc.idOrdenCompra = tloc.idOrdenCompra " +
                                                    " Where toc.cveOrdenCompra = '" + sCveOrdenCompra + "' and (tloc.idEstatusOrdenCompra = 1 or tloc.idEstatusOrdenCompra = 4)";
                                            sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                                            if (sResQuery[1] != "0")
                                            {
                                                // Query para verificar que se va a actualizar la orden de compra.
                                                sQuery = "Select COUNT(idOrdenCompra) from tOrdenCompra Where cveOrdenCompra = '" + sCveOrdenCompra +
                                                         "' and detallesAdicionalesI = '" + sDetallesI + "'";
                                                sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                                                if (sResQuery[1] != "1")
                                                {
                                                    sQuery = "select COUNT(idOrdenCompra) from tordencompra where detallesAdicionalesI='" + sDetallesI + "' and " +
                                                         " idProveedor = (Select idProveedor From tProveedor where rfc = '" + sRFC + "')";
                                                    sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                                                    iIsValido = sResQuery[1] != "0" ? false : iIsValido;
                                                    iFilaValida = sResQuery[1] != "0" ? false : iFilaValida;
                                                    objError.iError = sResQuery[1] != "0" ? true : objError.iError;
                                                    objError.sContenido = sResQuery[1] != "0" ? "Ya existe la orden de compra con la fatura " + sDetallesI + " y el rfc " + sRFC + "." : sContenido;
                                                }
                                            }
                                            else
                                            {
                                                // Query para verificar que las órdenes de compra son nuevas.
                                                sQuery = "select COUNT(idOrdenCompra) from tOrdenCompra where cveOrdenCompra = '" + sCveOrdenCompra + "'";
                                                sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                                                if(sResQuery[1] != "0")
                                                    // Si almenos se ingresa un valor a la lista, hay error.
                                                    lstEstatusOrdenCompra.Add(sCveOrdenCompra);
                                            }
                                        }
                                        else
                                        {
                                            iIsValido = false;
                                            iFilaValida = false;
                                            objError.iError = true;
                                            objError.sContenido = "El campo orden de compra es incorrecto.";
                                        }
                                    }
                                }
                                else
                                {
                                    iIsValido = false;
                                    iFilaValida = false;
                                    objError.iError = true;
                                    objError.sContenido = "El rfc es incorrecto.";
                                }
                            }
                            // Variable se coloca en True para poder manipular otros errores.
                            banVariale = true;
                        }
                        // Validación para los detalles II
                        if (iContador == 13)
                        {
                            // Valida que la cadena venga con el formato correcto de los detalles adicionales II (Longitud no mayor a 20 y no acepta caracteres especiales).
                            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objFila["Detalles Adicionales II"].ToString(), "^[A-Za-z\\s\\d\\/\\.\\,]*$", "El campo detalles II no cumple con el formato adecuado.");

                            // banVariale = !objExpresionRegular.bError ? false : banVariale;
                            iIsValido = !objExpresionRegular.bError ? false : iIsValido;
                            iFilaValida = !objExpresionRegular.bError ? false : iFilaValida;
                            objError.iError = !objExpresionRegular.bError ? true : objError.iError;
                            objError.sContenido = !objExpresionRegular.bError ? objExpresionRegular.sMensaje : sContenido;
                        }
                        if (iContador == 14)
                        {
                            if (iIsVacio)
                            {
                                // Valida que la cadena venga con el formato correcto de los detalles adicionales I (Longitud no mayor a 20 y no acepta caracteres especiales).
                                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objFila["Descripción"].ToString(), "^[A-Za-zÀ-ÿ\\s\\d\\/\\.]+$", "El campo descripción no cumple con el formato adecuado.");

                                iIsValido = !objExpresionRegular.bError ? false : iIsValido;
                                iFilaValida = !objExpresionRegular.bError ? false : iFilaValida;
                                objError.iError = !objExpresionRegular.bError ? true : objError.iError;
                                objError.sContenido = !objExpresionRegular.bError ? objExpresionRegular.sMensaje : sContenido;
                            }
                        }
                        if (iContador == 15)
                        {
                            if (iIsVacio)
                            {
                                // Valida que la cadena venga con el formato correcto de los detalles adicionales I (Longitud no mayor a 20 y no acepta caracteres especiales).
                                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objFila["VENCIMIENTO"].ToString().Trim(), "^(([\\d]{4})\\s){1}(([\\d]{2})\\s){1}([\\d]{2})$", "El campo fecha vencimiento no cumple con el formato adecuado, favor de introducir formato (aaaa mm dd)");

                                iIsValido = !objExpresionRegular.bError ? false : iIsValido;
                                iFilaValida = !objExpresionRegular.bError ? false : iFilaValida;
                                objError.iError = !objExpresionRegular.bError ? true : objError.iError;
                                objError.sContenido = !objExpresionRegular.bError ? objExpresionRegular.sMensaje : sContenido;
                            }
                        }
                        lstColumnaErrro.Add(objError);
                        iContador++;
                    }
                    // termina foreach para recorrer las columnas de la fila que contiene el excel.
                    if (!iFilaValida)
                    {
                        lstFilasErrores.Add(lstColumnaErrro);
                    }
                }

                if (objDatos.Rows.Count != 0)
                {
                    // Si ningún campo es incorrecto, crea Datatable para mandar a procedimiento.
                    if (iIsValido)
                    {
                        fn_CrearDataTableOrdenCompra(objDatos);
                    }
                    else
                    {
                        // Mensaje cuando existen errores en los campos del excel.
                        this.sResultado = "2";
                        this.sMensaje = "Existen valores no válidos en el archivo Excel, no es posible continuar.";
                        // Recorre lista de errores.
                        foreach (List<ListaError> lstColumnError in lstFilasErrores)
                        {
                            iColumnaExcelError = 1;
                            foreach (ListaError objErrorExel in lstColumnError)
                            {
                                objHojaErrores.Cells[iFilaExcelError, iColumnaExcelError].Value = objErrorExel.sContenido;
                                // Si la variable iError es true, existe error en el campo que recorre de la lista.
                                if (objErrorExel.iError)
                                {
                                    Color obj_colorBlanco = System.Drawing.ColorTranslator.FromHtml("#fff");
                                    Color obj_colorRojo = System.Drawing.ColorTranslator.FromHtml("#a94442");
                                    objHojaErrores.Cells[iFilaExcelError, iColumnaExcelError].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    objHojaErrores.Cells[iFilaExcelError, iColumnaExcelError].Style.Font.Color.SetColor(obj_colorBlanco);
                                    objHojaErrores.Cells[iFilaExcelError, iColumnaExcelError].Style.Fill.BackgroundColor.SetColor(obj_colorRojo);

                                }
                                iColumnaExcelError++;
                            }
                            iFilaExcelError++;
                        }
                        objExcelErrores.Save();
                    }
                }
                else
                {
                    sResultado = "5";
                    sMensaje = "El archivo excel no contiene información para cargar, favor de revisarlo.";
                }
            }
            else if (iNumExcelError != 0)
            {
                // Mensaje cuando el encabezado del excel es incorrecto.
                sResultado = "4";
                sMensaje = "Error en los encabezados del archivo Excel.";
                
                // Coloca variable en 1 para agregar las columnas.
                iColumnaExcelError = 1;
                bFirst = true;

                // Colores para los campos de excel.
                Color obj_colorBlanco = System.Drawing.ColorTranslator.FromHtml("#fff");
                Color obj_colorRojo = System.Drawing.ColorTranslator.FromHtml("#a94442");
                Color obj_colorVerde = System.Drawing.ColorTranslator.FromHtml("#00B050");
                Color obj_colorAzulRey = System.Drawing.ColorTranslator.FromHtml("#002060");
                Color obj_colorGris = System.Drawing.ColorTranslator.FromHtml("#E7E6E6");
                Color obj_colorAzul = System.Drawing.ColorTranslator.FromHtml("#203764");

                // Genera encabezados correctos.
                foreach (var sEncabezadoCorr in lstEncabezados)
                {
                    if (bFirst)
                    {
                        objHojaErrores.Cells.Clear();

                        // Título del Excel.
                        objHojaErrores.Cells["F1:J1"].Merge = true;
                        objHojaErrores.Cells["F1"].Value = "Error de Encabezado";
                        objHojaErrores.Cells["F1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        objHojaErrores.Cells["F1"].Style.Font.Bold = true;
                        objHojaErrores.Cells["F1"].Style.Font.Size = 30;
                        objHojaErrores.Cells["F1"].Style.Font.Name = "Franklin Gothic Medium";
                        objHojaErrores.Cells["F1"].Style.Font.Color.SetColor(obj_colorAzul);
                        objHojaErrores.Cells["F1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        objHojaErrores.Cells["F1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        objHojaErrores.Cells["F1"].Style.Fill.BackgroundColor.SetColor(obj_colorGris);

                        // Se juntan dos Celdas.
                        objHojaErrores.Cells["A4:B4"].Merge = true;
                        objHojaErrores.Cells["A4"].Value = "Encabezado correcto:";
                        objHojaErrores.Cells["A4"].AddComment("Para continuar, favor de colocar el encabezado correcto. Puede copiar los encabezados y colocarlos en su Excel.", "Alejandro Ruiz García");
                        objHojaErrores.Cells[4, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        objHojaErrores.Cells[4, 1].Style.Font.Bold = true;
                        objHojaErrores.Cells[4, 1].Style.Font.Size = 18;
                        objHojaErrores.Cells[4, 1].Style.Font.Color.SetColor(obj_colorBlanco);
                        objHojaErrores.Cells[4, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        objHojaErrores.Cells[4, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        objHojaErrores.Cells[4, 1].Style.Fill.BackgroundColor.SetColor(obj_colorAzulRey);
                        objHojaErrores.Cells[6, iColumnaExcelError].Worksheet.DefaultColWidth = 25;
                        bFirst = false;
                    }
                    objHojaErrores.Cells[6, iColumnaExcelError].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    objHojaErrores.Cells[6, iColumnaExcelError].Style.Font.Color.SetColor(obj_colorBlanco);
                    objHojaErrores.Cells[6, iColumnaExcelError].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    objHojaErrores.Cells[6, iColumnaExcelError].Style.VerticalAlignment = ExcelVerticalAlignment.Distributed;
                    objHojaErrores.Cells[6, iColumnaExcelError].Style.Fill.BackgroundColor.SetColor(obj_colorVerde);
                    objHojaErrores.Cells[6, iColumnaExcelError].Value = sEncabezadoCorr;

                    iColumnaExcelError++;
                }

                // Coloca variable en 1 para agregar las columnas.
                iColumnaExcelError = 1;
                // Coloca variable bFirst en true para colocar la primera celda.
                bFirst = true;
                // Recorre listado de errores en el encabezado del excel.
                foreach(var sEncabezado in lstErrorEncabezados) 
                {
                    if (bFirst)
                    {
                        // Se juntan dos Celdas.
                        objHojaErrores.Cells["A9:B9"].Merge = true; 
                        objHojaErrores.Cells["A9"].Value = "Encabezado ingresado:";
                        objHojaErrores.Cells[9, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        objHojaErrores.Cells[9, 1].Style.Font.Bold = true;
                        objHojaErrores.Cells[9, 1].Style.Font.Size = 18;
                        objHojaErrores.Cells[9, 1].Style.Font.Color.SetColor(obj_colorBlanco);
                        objHojaErrores.Cells[9, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        objHojaErrores.Cells[9, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        objHojaErrores.Cells[9, 1].Style.Fill.BackgroundColor.SetColor(obj_colorAzulRey);
                        bFirst = false;
                    }
                    objHojaErrores.Cells[11, iColumnaExcelError].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    objHojaErrores.Cells[11, iColumnaExcelError].Style.Font.Color.SetColor(obj_colorBlanco);
                    objHojaErrores.Cells[11, iColumnaExcelError].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    objHojaErrores.Cells[11, iColumnaExcelError].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    objHojaErrores.Cells[11, iColumnaExcelError].Style.VerticalAlignment = ExcelVerticalAlignment.Distributed;
                    
                    // Checa si colocó el campo del encabezado, correcto.
                    if (sEncabezado.Substring(0, 1) == "1")
                    {
                        objHojaErrores.Cells[11, iColumnaExcelError].Style.Fill.BackgroundColor.SetColor(obj_colorRojo);
                        // Checa si viene vacía.
                        if(sEncabezado.Substring(1) == "")
                            objHojaErrores.Cells[11, iColumnaExcelError].Value = "Columna vacía, favor de colocar el título del encabezado";
                        else
                            objHojaErrores.Cells[11, iColumnaExcelError].Value = sEncabezado.Substring(1);
                    }
                    else
                    {
                        objHojaErrores.Cells[11, iColumnaExcelError].Value = sEncabezado;
                        objHojaErrores.Cells[11, iColumnaExcelError].Style.Fill.BackgroundColor.SetColor(obj_colorVerde);
                    }
                    iColumnaExcelError++;
                }
                objExcelErrores.Save();
            }
            else if (objDataTable.Rows[7].ItemArray[15].ToString().Trim().ToUpper() != "VENCIMIENTO")
            {
                // Mensaje cuando el encabezado del excel es incorrecto.
                sResultado = "4";
                sMensaje = "Error de formato del archivo Excel.";

                // Coloca variable en 1 para agregar las columnas.
                iColumnaExcelError = 1;
                bFirst = true;
                
                // Se setean las banderas para colocar el color correspondiente en el encabezado.
                bGrupo1 = true;
                bGrupo3 = false;

                // Colores para los campos de excel.
                Color obj_colorBlanco = System.Drawing.ColorTranslator.FromHtml("#fff");
                Color obj_colorRojo = System.Drawing.ColorTranslator.FromHtml("#a94442");
                Color obj_colorVerde = System.Drawing.ColorTranslator.FromHtml("#00B050");
                Color obj_colorAzulRey = System.Drawing.ColorTranslator.FromHtml("#002060");
                Color obj_colorGris = System.Drawing.ColorTranslator.FromHtml("#E7E6E6");
                Color obj_colorAzul = System.Drawing.ColorTranslator.FromHtml("#203764");
                Color obj_colorAzulClaro = System.Drawing.ColorTranslator.FromHtml("#538DD5");

                // Genera encabezados correctos.
                foreach (var sEncabezadoCorr in lstEncabezados)
                {
                    if (bFirst)
                    {
                        objHojaErrores.Cells.Clear();

                        // Título del Excel.
                        objHojaErrores.Cells["F1:J1"].Merge = true;
                        objHojaErrores.Cells["F1"].Value = "Error de Encabezado";
                        objHojaErrores.Cells["F1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        objHojaErrores.Cells["F1"].Style.Font.Bold = true;
                        objHojaErrores.Cells["F1"].Style.Font.Size = 30;
                        objHojaErrores.Cells["F1"].Style.Font.Name = "Franklin Gothic Medium";
                        objHojaErrores.Cells["F1"].Style.Font.Color.SetColor(obj_colorAzul);
                        objHojaErrores.Cells["F1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        objHojaErrores.Cells["F1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        objHojaErrores.Cells["F1"].Style.Fill.BackgroundColor.SetColor(obj_colorGris);

                        // Se juntan dos Celdas.
                        objHojaErrores.Cells["A6:B6"].Merge = true;
                        objHojaErrores.Cells["A6"].Value = "Encabezado correcto:";
                        objHojaErrores.Cells["A6"].AddComment("Para continuar, favor de colocar el encabezado correcto. Puede copiar los encabezados y colocarlos en su Excel.", "Alejandro Ruiz García");
                        objHojaErrores.Cells[6, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        objHojaErrores.Cells[6, 1].Style.Font.Bold = true;
                        objHojaErrores.Cells[6, 1].Style.Font.Size = 18;
                        objHojaErrores.Cells[6, 1].Style.Font.Color.SetColor(obj_colorBlanco);
                        objHojaErrores.Cells[6, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        objHojaErrores.Cells[6, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        objHojaErrores.Cells[6, 1].Style.Fill.BackgroundColor.SetColor(obj_colorVerde);
                        bFirst = false;
                    }

                    objHojaErrores.Cells[9, iColumnaExcelError].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    objHojaErrores.Cells[9, iColumnaExcelError].Style.Font.Color.SetColor(obj_colorBlanco);
                    objHojaErrores.Cells[9, iColumnaExcelError].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    objHojaErrores.Cells[9, iColumnaExcelError].Style.VerticalAlignment = ExcelVerticalAlignment.Distributed;
                    objHojaErrores.Cells[9, iColumnaExcelError].Value = sEncabezadoCorr;
                    
                    if (bGrupo1) // Coloca color azul Rey.
                    {
                        objHojaErrores.Cells[9, iColumnaExcelError].Style.Fill.BackgroundColor.SetColor(obj_colorAzulRey);
                    }
                    else if (bGrupo2) // Coloca color azul claro.
                    {
                        objHojaErrores.Cells[9, iColumnaExcelError].Style.Fill.BackgroundColor.SetColor(obj_colorAzulClaro);
                    }
                    else if (bGrupo3) // Coloca color verde.
                    {
                        objHojaErrores.Cells[9, iColumnaExcelError].Style.Fill.BackgroundColor.SetColor(obj_colorVerde);
                    }

                    // Ifs para los encabezados, determina el color.
                    if (sEncabezadoCorr.ToUpper() == "AUTORIZADO POR")
                    {
                        bGrupo1 = false;
                        bGrupo2 = true;
                    }
                    else if (sEncabezadoCorr.ToUpper() == "DESCRIPCIÓN")
                    {
                        bGrupo2 = false;
                        bGrupo1 = true;
                    }
                    else if (sEncabezadoCorr.ToUpper() == "VENCIMIENTO")
                    {
                        bGrupo1 = false;
                        bGrupo3 = true;
                    }

                    iColumnaExcelError++;
                }

                // El archivo de errores se guarda.
                objExcelErrores.Save();
            }
            else
            {
                // Mensaje cuando el formato del archivo de Excel es incorrecto.
                this.sResultado = "3";
                this.sMensaje = "Formato del archivo de Excel incorrecto.";
            }
            this.objDataColumnas = null;
        } catch(Exception ex) {
            this.objDataColumnas = null;
            this.sResultado = "0";
            this.sMensaje = ex.Message;
        }
    }
    
    /// <summary>
    /// Función para crear listas desde BD.
    /// </summary>
    public void fn_LlenaListas()
    {
        //instancia conexión
        Conexion objConexion = new Conexion();

        // Llenar lista Orden de PAgo Departamento.
        //arreglo de columnas a consultar
        aColumnas = new string[] { "iIdDepartamento", "sNomDepartamento", "sNomenclatura" };

        sQuery = "select idArea as iIdDepartamento, UPPER(nomArea) as sNomDepartamento, UPPER(nomenclatura) as sNomenclatura from cArea";
        string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<OrdenPago>(sQuery, aColumnas, lOrdenPagoDepartamento);

        // Llenar lista Orden de PAgo Oficina.
        //arreglo de columnas a consultar
        aColumnas = new string[] { "iIdOficina", "sNomOficina", "sNomenclatura" };

        sQuery = "select idOficina as iIdOficina, UPPER(nombreOficina) as sNomOficina, UPPER(nomenclatura) As sNomenclatura from tOficina";
        sRespuesta = objConexion.ejecutaRecuperaObjetoLista<OrdenPago>(sQuery, aColumnas, lOrdenPagoOficina);

        // Llenar lista Orden de PAgo Oficina.
        //arreglo de columnas a consultar
        aColumnas = new string[] { "iIdUsuarioA", "sNomUsuarioA" };

        sQuery = "select idUsuario as iIdUsuarioA,UPPER(nomUsuario +' '+ apPaterno+' '+apMaterno) as sNomUsuarioA from tUsuarios";
        sRespuesta = objConexion.ejecutaRecuperaObjetoLista<OrdenPago>(sQuery, aColumnas, lOrdenPagoAutorizado);

        // Llenar lista Orden de PAgo Oficina.
        //arreglo de columnas a consultar
        aColumnas = new string[] { "iIdProveedor", "sNomProveedor", "sRFC" };

        sQuery = "select idProveedor as iIdProveedor, nomProveedor as sNomProveedor, RTRIM(LTRIM(rfc)) as sRFC from tProveedor";
        sRespuesta = objConexion.ejecutaRecuperaObjetoLista<OrdenPago>(sQuery, aColumnas, lOrdenPagoProveedor);

        // Llenar lista Orden de PAgo Referencias Cuentas Bancarias
        //arreglo de columnas a consultar
        aColumnas = new string[] { "iIdRefCuentaBancaria", "iIdProveedorCuentaBancaria", "iIdComitente", "iIdTipoReferencia", "refNumericaP", "refAlfanumericaP", "rfc" };
        sQuery = "select idReferenciaCuentaBancaria as iIdRefCuentaBancaria, trcb.idProveedorCuentasBancarias as iIdProveedorCuentaBancaria, "+
                 " idComitente as iIdComitente,idTipoReferencia as iIdTipoReferencia, referenciaNumerica as refNumericaP, referenciaAlfanumerica as refAlfanumericaP,"+
                 " tp.rfc as sRFC "+
                 " from tReferenciaCuentaBancaria trcb join tProveedorCuentasBancarias tpcb "+
                 " on trcb.idProveedorCuentasBancarias = tpcb.idProveedorCuentasBancarias join tProveedor tp"+
                 " on tpcb.idProveedor = tp.idProveedor";
        objConexion.ejecutaRecuperaObjetoLista<OrdenPago>(sQuery, aColumnas, lstReferenciasCuentasBancarias);
    }

    /// <summary>
    /// Función para Crear DataTable e insertarlo en BD para las ordenes de compra.
    /// </summary>
    /// <param name="objOrdenCompra"></param>
    public void fn_CrearDataTableOrdenCompra(DataTable objOrdenCompra)
    {
        // Instancia Clase Conexión
        Conexion objConexion = new Conexion();
        // LlenaListas
        fn_LlenaListas();

        // Variables id
        int iIdArea = 0, iIdUsuario = 0, iContador = 0, iIdOfc = 0;
        char cPaid = '|', cDiagonal = '/';
        string[] sResQuery = { };

        // Datatable para almacenar los datos del archivo.
        DataTable dtOrdenCompra = new DataTable();
        dtOrdenCompra.Columns.AddRange(new DataColumn[15]{
            new DataColumn("cveOrdenCompra", typeof(string)),
            new DataColumn("idTipoOrdenCompra", typeof(int)),
            new DataColumn("idUsuario", typeof(int)),
            new DataColumn("idMoneda", typeof(int)),
            new DataColumn("monto", typeof(decimal)),
            new DataColumn("impuesto", typeof(decimal)),
            new DataColumn("detallesAdicionalesI", typeof(string)),
            new DataColumn("detallesAdicionalesII", typeof(string)),
            new DataColumn("descripcion", typeof(string)),
            new DataColumn("fechaSolicitud", typeof(string)),
            new DataColumn("fechaVencimiento", typeof(string)),
            new DataColumn("idProveedor", typeof(int)),
            new DataColumn("ofcPorcentaje", typeof(string)),
            new DataColumn("sRefCuentaBancariaRefNumOAlf", typeof(string)),
            new DataColumn("sIdArea", typeof(string))
        });
                    

        foreach (DataRow objFila in objOrdenCompra.Rows)
        {
            iContador = 0;
            sOficinaPorcentaje = "";
            sRefCuentaBancariaRefNumOAlf = "";
            sIdAreas = "";
            foreach (DataRow objFilaEncabezado in objDataColumnas.Rows)
            {
                // Recupera id´s de las áreas y las concatena en una cadena.
                if (iContador == 1)
                {
                    sDepartamento = objFila["DEPARTAMENTO"].ToString().Trim();
                    sAreas = sDepartamento.Split(cDiagonal);
                    for (int i = 0; i < sAreas.Length; i++)
                    {
                        iIdArea = (from lstDep in lOrdenPagoDepartamento
                                   where lstDep.sNomDepartamento == sAreas[i].ToString().Trim().ToUpper() || lstDep.sNomenclatura == sAreas[i].ToString().Trim().ToUpper()
                                   select lstDep.iIdDepartamento).FirstOrDefault();
                        sIdAreas += iIdArea + "|";
                    }
                }
                // Recupera id´s de las oficinas y los porcentajes que el corresponden y las concatena en una cadena.
                if (iContador == 3)
                {
                    sOficina = objFila["OFICINA"].ToString().Trim();
                    sOficinas = sOficina.Split(cPaid);
                    sPorcentaje = objFila["PORCENTAJE"].ToString();
                    sPorcentajes = sPorcentaje.Split(cPaid);

                    for (int i = 0; i < sPorcentajes.Length; i++)
                    {
                        iIdOfc = (from lstOfc in lOrdenPagoOficina
                                   where lstOfc.sNomOficina == sOficinas[i].ToString().Trim().ToUpper() || lstOfc.sNomenclatura == sOficinas[i].ToString().Trim().ToUpper()
                                   select lstOfc.iIdOficina).FirstOrDefault();
                        sOficinaPorcentaje += iIdOfc + "|" + sPorcentajes[i] + "@";
                    }
                }
                // id usuario que autoriza la orden de compra.
                if (iContador == 4)
                {
                    sAutorizador = objFila["AUTORIZADO POR"].ToString().ToUpper().Trim();
                    iIdUsuario = (from lstUsu in lOrdenPagoAutorizado
                                  where lstUsu.sNomUsuarioA.Contains(sAutorizador)
                                  select lstUsu.iIdUsuarioA).FirstOrDefault();
                }
                if (iContador == 5)
                {
                    sCveOrdenCompra = objFila["ORDEN DE COMPRA /TRANSACCIÓN"].ToString();
                }
                if (iContador == 7)
                {
                    rfc = objFila["RFC"].ToString().ToUpper().Trim();
                    var objPipo = (from lstProv in lOrdenPagoProveedor
                                   where lstProv.sRFC.Trim() == rfc
                                   select lstProv.iIdProveedor);
                    iIdProveedor = (from lstProv in lOrdenPagoProveedor
                                    where lstProv.sRFC == rfc
                                    select lstProv.iIdProveedor).FirstOrDefault();
                }
                if (iContador == 8)
                {
                    sMonto = objFila["Monto"].ToString();
                }
                if (iContador == 9)
                {
                    sImpuesto = objFila["Impuesto"].ToString();
                    if (sImpuesto == "")
                    {
                        sImpuesto = "0";
                    }
                }

                if (iContador == 11)
                {
                    sRFC = objFila["RFC"].ToString().ToUpper();
                    if (objFila["Referencia Numerica"].ToString() != "")
                    {
                        // Valida si el excel viene con RefNumerica y RefAlfanumerica.
                        if (objFila["Referencia Alfanumerica"].ToString() != "")
                        {
                            // Checamos la referencia numérica y nos traemos la Referencia Cuenta Bancaria.
                            sQuery = "select trc.idReferenciaCuentaBancaria from tProveedor tp join tProveedorCuentasBancarias tpc"+
                                    " on tp.idProveedor = tpc.idProveedor join tReferenciaCuentaBancaria trc"+
                                    " on tpc.idProveedorCuentasBancarias = trc.idProveedorCuentasBancarias "+
                                    " where UPPER(tp.rfc) = '" + sRFC.ToUpper() + "' and UPPER(trc.referenciaNumerica) = '" + objFila["Referencia Numerica"].ToString().ToUpper() + "'";
                            sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                            // Valida que la referencia numérica exista (fija)
                            if (sResQuery[1] == "")
                            {
                                sQuery = "Select trcb.idReferenciaCuentaBancaria from tProveedor tp inner join tProveedorCuentasBancarias tpcb"+
                                         " on tp.idProveedor = tpcb.idProveedor inner join tReferenciaCuentaBancaria trcb"+
                                         " on tpcb.idProveedorCuentasBancarias = trcb.idProveedorCuentasBancarias"+
                                         " where UPPER(rfc) = '" + sRFC.ToUpper() + "' and trcb.idTipoReferencia = 44 and trcb.idComitente = " + iIdComitente + "";
                                sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                                // Se pasa idReferencia Variable más la referencia numérica.
                                sRefCuentaBancariaRefNumOAlf += sResQuery[1] + "|" + objFila["Referencia Numerica"].ToString() + "&1/";

                                // Obtiene id de la referencia bancaria si tiene referencia alfanumerica.
                                sQuery = "select trc.idReferenciaCuentaBancaria from tProveedor tp join tProveedorCuentasBancarias tpc" +
                                    " on tp.idProveedor = tpc.idProveedor join tReferenciaCuentaBancaria trc" +
                                    " on tpc.idProveedorCuentasBancarias = trc.idProveedorCuentasBancarias " +
                                    " where UPPER(tp.rfc) = '" + sRFC.ToUpper() + "' and UPPER(trc.referenciaAlfanumerica) = '" + objFila["Referencia Alfanumerica"].ToString().ToUpper() + "'";
                                sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                                if (sResQuery[1] == "")
                                {
                                    sQuery = "Select trcb.idReferenciaCuentaBancaria from tProveedor tp inner join tProveedorCuentasBancarias tpcb" +
                                         " on tp.idProveedor = tpcb.idProveedor inner join tReferenciaCuentaBancaria trcb" +
                                         " on tpcb.idProveedorCuentasBancarias = trcb.idProveedorCuentasBancarias" +
                                         " where UPPER(rfc) = '" + sRFC.ToUpper() + "' and trcb.idTipoReferencia = 44 and trcb.idComitente = " + iIdComitente + "";
                                    sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                                    // Se pasa idReferencia más la referencia alfanumérica
                                    sRefCuentaBancariaRefNumOAlf += sResQuery[1] + "|" + objFila["Referencia Alfanumerica"].ToString().ToUpper() + "&2/";
                                }
                                else
                                {
                                    // Se pasa idReferencia más la referencia alfanumérica
                                    sRefCuentaBancariaRefNumOAlf += sResQuery[1] + "|" + objFila["Referencia Alfanumerica"].ToString().ToUpper() + "&2/";
                                }
                                
                            } 
                            else
                            {
                                // Se pasa idReferencia más la referencia alfanumérica
                                sRefCuentaBancariaRefNumOAlf += sResQuery[1] + "|" + objFila["Referencia Numerica"].ToString() + "&1/";

                                // Obtiene id de la referencia bancaria si tiene referencia alfanumerica.
                                sQuery = "select trc.idReferenciaCuentaBancaria from tProveedor tp join tProveedorCuentasBancarias tpc" +
                                    " on tp.idProveedor = tpc.idProveedor join tReferenciaCuentaBancaria trc" +
                                    " on tpc.idProveedorCuentasBancarias = trc.idProveedorCuentasBancarias " +
                                    " where UPPER(tp.rfc) = '" + sRFC.ToUpper() + "' and UPPER(trc.referenciaAlfanumerica) = '" + objFila["Referencia Alfanumerica"].ToString().ToUpper() + "'";
                                sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                                if (sResQuery[1] == "")
                                {
                                    sQuery = "Select trcb.idReferenciaCuentaBancaria from tProveedor tp inner join tProveedorCuentasBancarias tpcb" +
                                         " on tp.idProveedor = tpcb.idProveedor inner join tReferenciaCuentaBancaria trcb" +
                                         " on tpcb.idProveedorCuentasBancarias = trcb.idProveedorCuentasBancarias" +
                                         " where rfc = '" + sRFC.ToUpper() + "' and trcb.idTipoReferencia = 44 and trcb.idComitente = " + iIdComitente + "";
                                    sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                                    // Se pasa idReferencia Variable más la referencia numérica.
                                    sRefCuentaBancariaRefNumOAlf += sResQuery[1] + "|" + objFila["Referencia Alfanumerica"].ToString().ToUpper() + "&2/";
                                }
                                else
                                {
                                    // Se pasa idReferencia más la referencia alfanumérica
                                    sRefCuentaBancariaRefNumOAlf += sResQuery[1] + "|" + objFila["Referencia Alfanumerica"].ToString().ToUpper() + "&2/";
                                }
                                
                            }
                        }
                        else
                        {
                            // Checamos la referencia numérica y nos traemos la Referencia Cuenta Bancaria.
                            sQuery = "select trc.idReferenciaCuentaBancaria from tProveedor tp join tProveedorCuentasBancarias tpc" +
                                    " on tp.idProveedor = tpc.idProveedor join tReferenciaCuentaBancaria trc" +
                                    " on tpc.idProveedorCuentasBancarias = trc.idProveedorCuentasBancarias " +
                                    " where UPPER(tp.rfc) = '" + sRFC.ToUpper() + "' and trc.referenciaNumerica = '" + objFila["Referencia Numerica"].ToString() + "'";
                            sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                            // Valida que la Referencia Numérica sea fija.
                            if (sResQuery[1] == "")
                            {
                                sQuery = "Select trcb.idReferenciaCuentaBancaria from tProveedor tp inner join tProveedorCuentasBancarias tpcb" +
                                     " on tp.idProveedor = tpcb.idProveedor inner join tReferenciaCuentaBancaria trcb" +
                                     " on tpcb.idProveedorCuentasBancarias = trcb.idProveedorCuentasBancarias" +
                                     " where rfc = '" + sRFC.ToUpper() + "' and trcb.idTipoReferencia = 44 and trcb.idComitente = " + iIdComitente + "";
                                sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                                // Se pasa idReferencia Variable más la referencia numérica.
                                sRefCuentaBancariaRefNumOAlf += sResQuery[1] + "|" + objFila["Referencia Numerica"].ToString() + "&1/";
                            }
                            else
                            {
                                // Se pasa idReferencia más la referencia numérica.
                                sRefCuentaBancariaRefNumOAlf += sResQuery[1] + "|" + objFila["Referencia Numerica"].ToString() + "&1/";
                            }
                        }
                    }
                    else if (objFila["Referencia Alfanumerica"].ToString() == "")
                    {
                        sRefCuentaBancariaRefNumOAlf = "|&2";
                    }
                    else
                    {
                        sQuery = "select trc.idReferenciaCuentaBancaria from tProveedor tp join tProveedorCuentasBancarias tpc" +
                                    " on tp.idProveedor = tpc.idProveedor join tReferenciaCuentaBancaria trc" +
                                    " on tpc.idProveedorCuentasBancarias = trc.idProveedorCuentasBancarias " +
                                    " where UPPER(tp.rfc) = '" + sRFC.ToUpper() + "' and UPPER(trc.referenciaAlfanumerica) = '" + objFila["Referencia Alfanumerica"].ToString().ToUpper() + "'";
                        sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                        // Valida que la Referencia Alfanumérica sea fija.
                        if (sResQuery[1] == "")
                        {
                            sQuery = "Select trcb.idReferenciaCuentaBancaria from tProveedor tp inner join tProveedorCuentasBancarias tpcb" +
                                 " on tp.idProveedor = tpcb.idProveedor inner join tReferenciaCuentaBancaria trcb" +
                                 " on tpcb.idProveedorCuentasBancarias = trcb.idProveedorCuentasBancarias" +
                                 " where rfc = '" + objFila["RFC"].ToString() + "' and trcb.idTipoReferencia = 44 and trcb.idComitente = " + iIdComitente + "";
                            sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                            // Se pasa idReferencia Variable más la referencia numérica.
                            sRefCuentaBancariaRefNumOAlf += sResQuery[1] + "|" + objFila["Referencia Alfanumerica"].ToString().ToUpper() + "&2/";
                        }
                        else
                        {
                            // Se pasa idReferencia más la referencia alfanumérica
                            sRefCuentaBancariaRefNumOAlf += sResQuery[1] + "|" + objFila["Referencia Alfanumerica"].ToString() + "&2/";
                        }
                        
                    }
                }

                if (iContador == 12)
                { 
                    sDetallesI = objFila["Detalles Adicionales I / FACTURA"].ToString().ToUpper();
                    if ("PENDIENTE POR PAGAR" == sDetallesI || "PENDIENTE DE PAGO" == sDetallesI || "ANTICIPO" == sDetallesI)
                        sDetallesI = "";
                    else
                        sDetallesI = objFila["Detalles Adicionales I / FACTURA"].ToString();
                }
                if (iContador == 13)
                {
                    sDetallesII = objFila["Detalles Adicionales II"].ToString();
                }
                if (iContador == 14)
                {
                    sDescripcion = objFila["Descripción"].ToString();
                }

                if (iContador == 15)
                {
                    DateTime hoy = DateTime.Today;
                    dtFechaSolicitud = hoy.ToString("yyyy-MM-dd");
                    dtFechaVencimiento = objFila["VENCIMIENTO"].ToString().Replace(' ', '-');
                }
                iContador++;
            }
            dtOrdenCompra.Rows.Add(
                        sCveOrdenCompra,
                        1,
                        iIdUsuario,
                        1,
                        decimal.Parse(sMonto),
                        decimal.Parse(sImpuesto),
                        sDetallesI,
                        sDetallesII,
                        sDescripcion,
                        dtFechaSolicitud,
                        dtFechaVencimiento,
                        iIdProveedor,
                        sOficinaPorcentaje,
                        sRefCuentaBancariaRefNumOAlf,
                        sIdAreas
                        );
        }

        ///Si la lista almenos tiene un registro, las órdenes de compra no tienen estatus nuevo o rechazo.
        if (lstEstatusOrdenCompra.Count() == 0)
        {
            // Checa que exista el procedimiento almacenado.
            string sRespuesta = objConexion.generarSP("pa_CrearOrdenPago", 0);
            if (sRespuesta == "1")
            {
                try
                {
                    // Se pasan parametros al procedimiento.
                    objConexion.agregarParametroSPTabla("@tOrdenCompraType", dtOrdenCompra);
                    objConexion.agregarParametroSP("@usuario", SqlDbType.VarChar, sNombreUsuarioCarga);
                    objConexion.agregarParametroSP("@iIdComitente", SqlDbType.Int, iIdComitente.ToString());
                    objConexion.agregarParametroSP("@iIdBanco", SqlDbType.Int, iIdBanco.ToString());

                    // Se ejecuta procedimiento y se guardan los resultados.
                    string[] aRespuesta = objConexion.ejecutarProcOUTPUT_STRING("@sRes");

                    // Checa el mensaje que se manda al usuario.
                    if (aRespuesta[1] == "1")
                    {
                        this.sResultado = "1";
                        this.sMensaje = "Orden de Pago cargada correctamente.";
                    }
                    else if (aRespuesta[1] == "3")
                    {
                        this.sResultado = "1";
                        this.sMensaje = "Se actualizarón varias órdenes de pago correctamente.";
                    }
                    else if (aRespuesta[1] == "2")
                    {
                        this.sResultado = "1";
                        this.sMensaje = "Se agregaron y actualizaron algunas órdenes de pago correctamente.";
                    }
                    else if (aRespuesta[1] == "4")
                    {
                        this.sResultado = "3";
                        this.sMensaje = "No es posible actualizar las órdenes de compra porque no tienen un estatus nuevo o rechazado.";
                    }
                    else
                    {
                        this.sResultado = "2";
                        this.sMensaje = aRespuesta[0];
                    }
                }
                catch (Exception ex)
                {
                    this.sResultado = "0";
                    this.sMensaje = ex.Message;
                }
            }
            else
            {
                this.sResultado = "0";
                this.sMensaje = "Error al cargar la orden de pago.";
            }
        }
        else
        {
            this.sResultado = "3";
            this.sMensaje = "No es posible actualizar las órdenes de compra porque no tienen un estatus nuevo o rechazado.";
        }
    }
    # endregion

    # region CAMBIAR ESTATUS ORDEN DE PAGO
    /// <summary>
    /// Método para cambiar el estatus de las ordenes de pago.
    /// </summary>
    public void fn_CambiarEstatusOrdenesCompra(OrdenPago objOrdenPago)
    {
        // Instancia clase conexión
        Conexion objConexion = new Conexion();

        try
        {
            // Variable sQuery
            string sQuery = "";
            // Variable para ejecutar Query
            string msg = "";

            // sQuery para cambiar estatus en la orden de pago.
            sQuery = "update tOrdenPago set idEstatusOrdenPago = 2 where idEstatusOrdenPago = 1";
            objConexion.ejecutarComando(sQuery);
            // sQuery para cambiar estatus en el log de la orden de compra.
            sQuery = "update tLogOrdenCompra set idEstatusOrdenCompra = 5 where idEstatusOrdenCompra = 1";
            msg = objConexion.ejecutarComando(sQuery);
            if (msg == "1")
            {
                //Se retorna el mensaje de éxito
                objOrdenPago.sResultado = "1";
                objOrdenPago.sMensaje = "Ordenes de Pago enviadas a Tesorería con éxito.";
            }
            else
            {
                objOrdenPago.sResultado = "0";
                objOrdenPago.sMensaje = msg;
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objOrdenPago.sMensaje = "0";
            objOrdenPago.sMensaje = ex.Message;
        }

    }

    /// <summary>
    /// Función para verificar que haya ordenes de compra en estatus nuevo.
    /// Si hay ordenes de compra nuevas, se muestra botón "Enviar a Tesorería".
    /// </summary>
    /// <param name="objOrdenPago"></param>
    public void fn_ChecarOrdenPago(OrdenPago objOrdenPago)
    {
        // Instancia clase conexión
        Conexion objConexion = new Conexion();
        try
        {
            // Variable sQuery
            string sQuery = "";

            //Variable para ejecutar Query
            List<string> prueba = new List<string>();

            //sQuery para cambiar estatus.
            sQuery = "Select idOrdenPago from tOrdenPago where idEstatusOrdenPago = 1";
            prueba = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
            if (prueba.Count > 1)
            {
                // Se retorna el mensaje de éxito
                objOrdenPago.sResultado = "1";
                objOrdenPago.sMensaje = "Si hay Ordenes de Pago nuevas.";
            }
            else
            {
                objOrdenPago.sResultado = "0";
                objOrdenPago.sMensaje = "No Hay Ordenes de Pago nuevas.";
            }
        }
        catch (Exception ex)
        {
            // Se guarda el mensaje de error
            objOrdenPago.sMensaje = "0";
            objOrdenPago.sMensaje = ex.Message;
        }
    }
    # endregion

    #region COMBOS AUTOCOMPLETE
    public void fn_CrearComboBanco(OrdenPago objOrdenPago)
    {
        //Consulta para obtener datos
        string sQuery = "Select cb.idBanco,cb.nomBanco from cBanco cb join tComitenteBanco tcb"+
                        " on cb.idBanco = tcb.idBanco where tcb.idComitente = "+objOrdenPago.iIdComitente.ToString();
        //Se crea la variable para almacenar datos
        DataSet dsDatos;
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta la consulta para obtener los datos
        dsDatos = objConexion.ejecutarConsultaRegistroMultiplesDataSet(sQuery, "banco");
        //Se verifica que se tengan datos
        if (dsDatos.Tables["banco"].Rows.Count > 0)
        {
            //Se crea option vacío
            objOrdenPago.sContenido = "<option value=''></option>";
            //Se recorren los registros
            foreach (DataRow registro in dsDatos.Tables["banco"].Rows)
            {
                objOrdenPago.sContenido += "<option value='" + registro[0] + "'>" + registro[1] + "</option>";
            }
        }
    }
    #endregion

    public OrdenPago()
	{
		//
		// TODO: Agregar aquí la lógica del constructor
		//
	}
}

public class ListaError{

    public string sContenido { get; set; }
    public bool iError { get; set; }
    public List<object> lstErrores { get; set; }
    public ListaError()
    {
    }
}