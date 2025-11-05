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
/// Descripción breve de ReporteOrdenPago
/// </summary>
public class ReporteOrdenPago
{
	public ReporteOrdenPago()
	{
		//
		// TODO: Agregar aquí la lógica del constructor
		//
	}

    #region VARIABLES
    // Variables de Objeto
    public int iIdOficina { set; get; }
    public string sOficina { set; get; }
    public string sCantidadOC { set; get; }
    public string sMonto { set; get; }
    public string sPagado { set; get; }
    public string sRestante { set; get; }
    public string sRuta { set; get; }
    public List<string> lstColumnasExcel { set; get; }

    // Variables de Listado
    public string sNombre { get; set; }
    public string sContenido { get; set; }
    public string sClases { get; set; }
    public string[] sArrColumnasFiltro { get; set; }
    public string[] sArrColumnasSinFiltro { get; set; }
    
    // Variables globales
    public int iIdResultado { set; get; }
    public string sMensaje { set; get; }

    #endregion

    ///<sumary>
    ///Método para crear estructura de tabla
    ///</sumary>
    ///<param name="this.></param>
    public void fn_GeneraEstructuraTabla(ReporteOrdenPago objRepOrdenPago)
    {
        //Se abre la tabla
        this.sContenido = "<table id='" + this.sNombre + "' class='" + this.sClases + "'>";
        //Se abre en encabezado
        this.sContenido += "<thead style='display:table-row-group;'></tr>";
        //Se verifica que el arreglo no este vacío
        if (this.sArrColumnasFiltro != null)
        {
            ///Ciclo para agregar columna al header con filtro
            foreach (string sColumna in this.sArrColumnasFiltro)
            {
                //Se agrega columna
                this.sContenido += "<th>" + sColumna + "</th>";
            }
        }
        //Se verifica que el arreglo no este vacío
        if (this.sArrColumnasSinFiltro != null)
        {
            ///Ciclo para agregar columna al header sin filtro
            foreach (string sColumna in this.sArrColumnasSinFiltro)
            {
                //Se agrega columna
                this.sContenido += "<th>" + sColumna + "</th>";
            }
        }
        //Se cierra en encabezado
        this.sContenido += "</tr></thead>";
        //se abre footer de la tabla
        this.sContenido += "<tfoot style='display: table-header-group;'><tr>";
        //Se verifica que el arreglo no este vacío
        if (this.sArrColumnasFiltro != null)
        {
            ///Ciclo para agregar columna de busqueda a footer
            for (int i = 0; i < sArrColumnasFiltro.Length; i++)
            {   
                //Se agrega filtro
                this.sContenido += "<td><input id='htxtColumna" + (i + 1) + "' type='text' style='width: 100%;' class='form-control input-sm' /></td>";
            }
        }
        //Se verifica que el arreglo no este vacío
        if (this.sArrColumnasSinFiltro != null)
        {
            for (int i = 0; i < sArrColumnasSinFiltro.Length; i++)
            {
                //No se agrega filtro
                this.sContenido += "<td></td>";
            }
        }
        //se cierra la tabla
        this.sContenido += "</tr></tfoot><tbody></tbody></table>";
        //Se cierra la tabla
        this.sContenido += "</table>";
    }

    /// <summary>
    /// Método para generara reporte
    /// </summary>
    /// <param name="objRepOrdenPago"></param>
    public void fn_GeneraReporteOficinas(ReporteOrdenPago objRepOrdenPago)
    {
        try
        {
            // Instancia clases
            DataTable objDatos = new DataTable();
            Conexion objConexion = new Conexion();

            // Variables
            int iContador = 0, iColumna = 1, iFila = 2, numFilas = 0;
            string sQuery = "", sQuery2 = "", sWhere = "";
            string[] sResQuery2 = { };
            List<string> lstIdsOficina = new List<string>();
            bool bGrupo1 = true, bGrupo2 = false, bGrupo3 = false;

            // Ruta de Reporte.
            string sRutaArchivoError = HttpContext.Current.Server.MapPath("../../Documentos/GastosPropios/Reportes/ReporteGeneral.xlsx");
            
            // Checa si existe el mismo archivo
            if (File.Exists(sRutaArchivoError))
                //Se elimina el archivo
                File.Delete(sRutaArchivoError);

            // Crea Excel e instancia un objeto con la ruta
            ExcelPackage objReporteExcel = new ExcelPackage(new FileInfo(sRutaArchivoError));
            var objHojaReporte = objReporteExcel.Workbook.Worksheets.Add("Reporte General");
            this.sRuta = "../../Documentos/GastosPropios/Reportes/ReporteGeneral.xlsx";
            
            // Se inicializa lista
            lstColumnasExcel = new List<string>();

            // Se llena lista con columnas para excel.
            lstColumnasExcel.Add("Departamento");
            lstColumnasExcel.Add("Oficina");
            lstColumnasExcel.Add("Autorizado Por");
            lstColumnasExcel.Add("Orden de Compra/ Transacción");
            lstColumnasExcel.Add("Proveedor");
            lstColumnasExcel.Add("Total");
            lstColumnasExcel.Add("Pagado");
            lstColumnasExcel.Add("Pendiente");
            lstColumnasExcel.Add("Factura");
            lstColumnasExcel.Add("Detalles Adicionales");
            lstColumnasExcel.Add("Descripción");
            lstColumnasExcel.Add("Vencimiento");
            lstColumnasExcel.Add("Fecha de Pago");
            lstColumnasExcel.Add("Estatus");

            // Colores.
            Color obj_colorBlanco = System.Drawing.ColorTranslator.FromHtml("#fff");
            Color obj_colorRojo = System.Drawing.ColorTranslator.FromHtml("#a94442");
            Color obj_colorAzulRey = System.Drawing.ColorTranslator.FromHtml("#002060");
            Color obj_colorAzulClaro = System.Drawing.ColorTranslator.FromHtml("#538DD5");
            Color obj_colorVerde = System.Drawing.ColorTranslator.FromHtml("#00B050");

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
                else if (bGrupo2) // Coloca color azul claro.
                {
                    objHojaReporte.Cells[1, iContador + 1].Style.Fill.BackgroundColor.SetColor(obj_colorAzulClaro);
                }
                else if (bGrupo3) // Coloca color verde.
                {
                    objHojaReporte.Cells[1, iContador + 1].Style.Fill.BackgroundColor.SetColor(obj_colorVerde);
                }

                // Ifs para los encabezados, determina el color.
                if (columna.Trim().ToUpper() == "AUTORIZADO POR")
                {
                    bGrupo1 = false;
                    bGrupo2 = true;
                }
                else if (columna.Trim().ToUpper() == "DESCRIPCIÓN")
                {
                    bGrupo2 = false;
                    bGrupo1 = true;
                }
                else if (columna.Trim().ToUpper() == "VENCIMIENTO")
                {
                    bGrupo1 = false;
                    bGrupo3 = true;
                }
                
                iContador++;
            }

            if (iIdOficina == 0)
            {
                // Verifica variables para hacer Where 
                //sWhere = iIdOficina.ToString() != "0" ? sWhere += " and iIdOficina = " + iIdOficina.ToString() : sWhere;
                sWhere = sOficina != "" ? sWhere += " and sOficina Like '%" + sOficina + "%'" : sWhere;
                sWhere = sCantidadOC != "" ? sWhere += " and sCantOfiOC Like '%" + sCantidadOC + "%'" : sWhere;
                sWhere = sMonto != "" ? sWhere += " and sMonto Like '%" + sMonto + "%'" : sWhere;
                sWhere = sPagado != "" ? sWhere += " and sPagado Like '%" + sPagado + "%'" : sWhere;
                sWhere = sRestante != "" ? sWhere += " and sRestante Like '%" + sRestante + "%'" : sWhere;

                if(sWhere != "") 
                    // Quita el primer ( and ) para colocar correctamente where
                    sWhere = " Where " + sWhere.Substring(5);

                // Consulta para traer id´s Oficinas
                sQuery = "Select idOficina from v_ListaRepOrdenPago" + sWhere + " order by sOficina asc";

                // Coloca datos de consulta en Datatable
                lstIdsOficina = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
            }
            else
            {
                // Coloca id a arreglo
                lstIdsOficina.Add("1"); 
                lstIdsOficina.Add(iIdOficina.ToString());
            }
            
            // Recorre id´s
            foreach (var sId in lstIdsOficina)
            {
                if (sId != "1")
                {
                    //// Consulta a vista con el listado de órdenes de compra, dependiendo de id Oficina.
                    sQuery = "Select Distinct" +
                             " (select ca.nomArea from cArea ca where ca.idArea = tac.idArea) sDepartamento, " +
                            " (Select tof.nombreOficina from tOficina tof where tof.idOficina = tofc.idOficina) sOficina," +
                            " (select tu.nomUsuario + ' ' + tu.apPaterno from tUsuarios tu where tu.idUsuario = toc.idUsuario) sAutorizadoPor," +
                            " toc.cveOrdenCompra sClaveCompra," +
                            " (select nomProveedor from tProveedor tp where tp.idProveedor = toc.idProveedor) sProveedor," +
                            " '$ '+CONVERT(VARCHAR,CONVERT(MONEY,toc.monto),1) sTotal," +
                            " '$ '+CONVERT(VARCHAR,CONVERT(MONEY,(toc.monto * tofc.porcentaje) / 100),1) sPagado," +
                            " '$ '+CONVERT(VARCHAR,CONVERT(MONEY,toc.monto - ((toc.monto * tofc.porcentaje) / 100)),1) sPendiente," +
                            " toc.detallesAdicionalesI sFactura," +
                            " toc.detallesAdicionalesII sDetallesAdicionales," +
                            " toc.descripcion sDescripcion," +
                            " CONVERT(VARCHAR(10),toc.fechaVencimiento,103) sFechaVencimiento," +
                            " CONVERT(VARCHAR(10),toc.fechaSolicitud,103) sFechaSolicitud," +
                            " (Select coc.nomEstatus from cEstatusOrdenCompra coc where coc.idEstatusOrdenCompra = tloc.idEstatusOrdenCompra) sEstatus" +
                            " from tOrdenCompra toc join tOficinaOCompra tofc" +
                            " on toc.idOrdenCompra = tofc.idOrdenCompra join tAreaOCompra tac" +
                            " on tac.idOrdenCompra = toc.idOrdenCompra join tLogOrdenCompra tloc" +
                            " on tloc.idOrdenCompra = toc.idOrdenCompra" +
                            " where tloc.idEstatusOrdenCompra = 3 and idOficina = " + sId;

                    // Query para el total del campo pagado.
                    sQuery2 = "Select" +
                                " '$ '+CONVERT(VARCHAR,CONVERT(MONEY,SUM((toc.monto * tofc.porcentaje) / 100)),1) sPagado" +
                                " from tOrdenCompra toc join tOficinaOCompra tofc " +
                                " on toc.idOrdenCompra = tofc.idOrdenCompra join tAreaOCompra tac " +
                                " on tac.idOrdenCompra = toc.idOrdenCompra join tLogOrdenCompra tloc " +
                                " on tloc.idOrdenCompra = toc.idOrdenCompra " +
                                " where tloc.idEstatusOrdenCompra = 3 and idOficina = " + sId;

                    // Coloca datos de consulta en Datatable
                    objDatos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);

                    // Coloca datos de consulta en arreglo
                    sResQuery2 = objConexion.ejecutarConsultaRegistroSimple(sQuery2);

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
                            iColumna++;
                        }
                        iFila++;
                    }

                    // Coloca total pagado
                    objHojaReporte.Cells[iFila, 6].Value = "TOTAL PAGADO";
                    objHojaReporte.Cells[iFila, 6].Style.Font.Size = 12;
                    objHojaReporte.Cells[iFila, 6].Style.Font.Name = "Calibri";
                    objHojaReporte.Cells[iFila, 7].Value = sResQuery2[1];
                    objHojaReporte.Cells[iFila, 7].Style.Font.Size = 12;
                    objHojaReporte.Cells[iFila, 7].Style.Font.Name = "Calibri";
                    objHojaReporte.Cells[iFila, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // incrementa Fila
                    iFila = iFila + 2;
                } 
            }

            // Guarda Excel
            objReporteExcel.Save();

            this.iIdResultado = 1;
            this.sMensaje = "Reporte generado correctamente.";
        } catch(Exception ex) {
            this.iIdResultado = 0;
            this.sMensaje = "Ocurrio un error inesperado:" + ex.Message;
        }
    }

    /// <summary>
    /// Método para validar el botón para generar el reporte.
    /// </summary>
    /// <param name="objRepOrdenPago"></param>
    public void fn_ValidarGeneracionReporte(ReporteOrdenPago objRepOrdenPago)
    {
        // Instancia clase conexión
        Conexion objConexion = new Conexion();

        // Declaración de variables
        string sQuery = "", sWhere = "";
        string[] sResQuery = { };

        // Inicia try
        try
        {
            // Ceca si seleccionón una oficina
            if (iIdOficina == 0)
            {
                // Verifica variables para hacer Where 
                //sWhere = iIdOficina.ToString() != "0" ? sWhere += " and iIdOficina = " + iIdOficina.ToString() : sWhere;
                sWhere = sOficina != "" ? sWhere += " and sOficina Like '%" + sOficina + "%'" : sWhere;
                sWhere = sCantidadOC != "" ? sWhere += " and sCantOfiOC Like '%" + sCantidadOC + "%'" : sWhere;
                sWhere = sMonto != "" ? sWhere += " and sMonto Like '%" + sMonto + "%'" : sWhere;
                sWhere = sPagado != "" ? sWhere += " and sPagado Like '%" + sPagado + "%'" : sWhere;
                sWhere = sRestante != "" ? sWhere += " and sRestante Like '%" + sRestante + "%'" : sWhere;

                if (sWhere != "")
                    // Quita el primer ( and ) para colocar correctamente where
                    sWhere = " Where " + sWhere.Substring(5);

                // Consulta para traer id´s Oficinas
                sQuery = "Select COUNT(idOficina) from v_ListaRepOrdenPago" + sWhere + " group by sOficina, idOficina order by sOficina asc";

                // Coloca datos de consulta en Datatable
                sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            }
            else
            {
                sQuery = "Select COUNT(idOficina) from v_ListaRepOrdenPago Where idOficina = " + iIdOficina;
                sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            }

            if (sResQuery[1] != "0" && sResQuery[1] != "")
            {
                this.iIdResultado = 1;
                this.sMensaje = "Tiene almenos un registro en vista";
            }
            else
            {
                this.iIdResultado = 2;
                this.sMensaje = "No tiene registros en vista";
            }
        }
        catch (Exception ex)
        {
            this.iIdResultado = 0;
            this.sMensaje = "Ocurrio un error inesperado: " + ex.Message;
        }
    }
}