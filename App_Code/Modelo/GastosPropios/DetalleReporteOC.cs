using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using OfficeOpenXml;
using System.IO;
using System.Data;
using System.Drawing;
using OfficeOpenXml.Style;

/// <summary>
/// Descripción breve de DetalleReporteOC
/// </summary>
public class DetalleReporteOC
{
    # region VARIABLES
    // Variables de Respuesta
    public int iIdResultado { set; get; }
    public string sMensaje { set; get; }

    // Variables de Objeto
    public int iIdOficina { set; get; }
    public string sFechaSolicitud { set; get; }
    public string sFechaVencimiento { set; get; }
    public string sRuta { set; get; }

    // Listas del objeto.
    List<string> lstColumnasExcel = new List<string>();
    # endregion
    public DetalleReporteOC()
	{
		//
		// TODO: Agregar aquí la lógica del constructor
		//
	}

    /// <summary>
    /// Método para Generar reporte de Órdenes de Compra.
    /// </summary>
    /// <param name="objDetalleReporteOC"></param>
    public void fn_GeneraReporteOC(DetalleReporteOC objDetalleReporteOC)
    {
        try
        {
            // Instancia clases
            DataTable objDatos = new DataTable();
            Conexion objConexion = new Conexion();

            // Variables
            int iContador = 0, iColumna = 1, iFila = 2, numFilas = 0;
            string sQuery = "", sQuery2 = "";
            string[] sResultado = { };
            bool bGrupo1 = true, bGrupo2 = false, bGrupo3 = false;

            // Ruta de Archivo de Error.
            string sFecha = DateTime.Now.ToString("ddMMyyyyhhmmss");
            string sRutaArchivoError = HttpContext.Current.Server.MapPath("../../Documentos/GastosPropios/Reportes/ReporteDetalleOC" + sFecha + ".xlsx");
            ExcelPackage objReporteExcel = new ExcelPackage(new FileInfo(sRutaArchivoError));
            var objHojaReporte = objReporteExcel.Workbook.Worksheets.Add("Reporte");
            this.sRuta = "../../Documentos/GastosPropios/Reportes/ReporteDetalleOC" + sFecha + ".xlsx";
            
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

            // Colores de Celdas.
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

            if (sFechaSolicitud != "" && sFechaVencimiento != "")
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
                        " where tloc.idEstatusOrdenCompra = 3 and idOficina = " + iIdOficina + " and CONVERT(VARCHAR(10),toc.fechaSolicitud,103) = '" + sFechaSolicitud + "'" +
                        " and CONVERT(VARCHAR(10),toc.fechaVencimiento,103) = '" + sFechaVencimiento + "'";

                // Query para el total del campo pagado.
                sQuery2 = "Select" +
                            " '$ '+CONVERT(VARCHAR,CONVERT(MONEY,SUM((toc.monto * tofc.porcentaje) / 100)),1) sPagado" +
                            " from tOrdenCompra toc join tOficinaOCompra tofc " +
                            " on toc.idOrdenCompra = tofc.idOrdenCompra join tAreaOCompra tac " +
                            " on tac.idOrdenCompra = toc.idOrdenCompra join tLogOrdenCompra tloc " +
                            " on tloc.idOrdenCompra = toc.idOrdenCompra " +
                            " where tloc.idEstatusOrdenCompra = 3 and idOficina = " + iIdOficina + " and " +
                            " CONVERT(VARCHAR(10),toc.fechaSolicitud,103) = '" + sFechaSolicitud + "' and " +
                            " CONVERT(VARCHAR(10),toc.fechaVencimiento,103) = '" + sFechaVencimiento + "'";
            }
            else if (sFechaSolicitud != "")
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
                        " where tloc.idEstatusOrdenCompra = 3 and idOficina = " + iIdOficina + " and CONVERT(VARCHAR(10),toc.fechaSolicitud,103) = '" + sFechaSolicitud + "'";

                // Query para el total del campo pagado.
                sQuery2 = "Select" +
                            " '$ '+CONVERT(VARCHAR,CONVERT(MONEY,SUM((toc.monto * tofc.porcentaje) / 100)),1) sPagado" +
                            " from tOrdenCompra toc join tOficinaOCompra tofc " +
                            " on toc.idOrdenCompra = tofc.idOrdenCompra join tAreaOCompra tac " +
                            " on tac.idOrdenCompra = toc.idOrdenCompra join tLogOrdenCompra tloc " +
                            " on tloc.idOrdenCompra = toc.idOrdenCompra " +
                            " where tloc.idEstatusOrdenCompra = 3 and idOficina = " + iIdOficina + " and " +
                            " CONVERT(VARCHAR(10),toc.fechaSolicitud,103) = '" + sFechaSolicitud + "'";
            }
            else if (sFechaVencimiento != "")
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
                        " where tloc.idEstatusOrdenCompra = 3 and idOficina = " + iIdOficina + " and CONVERT(VARCHAR(10),toc.fechaVencimiento,103) = '" + sFechaVencimiento + "'";

                // Query para el total del campo pagado.
                sQuery2 = "Select" +
                            " '$ '+CONVERT(VARCHAR,CONVERT(MONEY,SUM((toc.monto * tofc.porcentaje) / 100)),1) sPagado" +
                            " from tOrdenCompra toc join tOficinaOCompra tofc " +
                            " on toc.idOrdenCompra = tofc.idOrdenCompra join tAreaOCompra tac " +
                            " on tac.idOrdenCompra = toc.idOrdenCompra join tLogOrdenCompra tloc " +
                            " on tloc.idOrdenCompra = toc.idOrdenCompra " +
                            " where tloc.idEstatusOrdenCompra = 3 and idOficina = " + iIdOficina + " and " +
                            " CONVERT(VARCHAR(10),toc.fechaVencimiento,103) = '" + sFechaVencimiento + "'";
            }
            else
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
                        " where tloc.idEstatusOrdenCompra = 3 and idOficina = " + iIdOficina;

                // Query para el total del campo pagado.
                sQuery2 = "Select" +
                            " '$ '+CONVERT(VARCHAR,CONVERT(MONEY,SUM((toc.monto * tofc.porcentaje) / 100)),1) sPagado" +
                            " from tOrdenCompra toc join tOficinaOCompra tofc " +
                            " on toc.idOrdenCompra = tofc.idOrdenCompra join tAreaOCompra tac " +
                            " on tac.idOrdenCompra = toc.idOrdenCompra join tLogOrdenCompra tloc " +
                            " on tloc.idOrdenCompra = toc.idOrdenCompra " +
                            " where tloc.idEstatusOrdenCompra = 3 and idOficina = " + iIdOficina;
            }

            // Coloca datos de consulta en Datatable
            objDatos =  objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
            // Coloca datos de consulta en arreglo
            sResultado = objConexion.ejecutarConsultaRegistroSimple(sQuery2);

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

            // Coloca total
            objHojaReporte.Cells[numFilas + 2, 5].Value = "TOTAL PAGADO";
            objHojaReporte.Cells[numFilas + 2, 5].Style.Font.Size = 12;
            objHojaReporte.Cells[numFilas + 2, 5].Style.Font.Name = "Calibri"; 
            objHojaReporte.Cells[numFilas + 2, 7].Value = sResultado[1];
            objHojaReporte.Cells[numFilas + 2, 7].Style.Font.Size = 12;
            objHojaReporte.Cells[numFilas + 2, 7].Style.Font.Name = "Calibri";
            objHojaReporte.Cells[numFilas + 2, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            
            objReporteExcel.Save();

            this.iIdResultado = 1;
            this.sMensaje = "Reporte generado correctamente.";
        } catch(Exception ex) {
            this.iIdResultado = 0;
            this.sMensaje = ex.Message;
        }
    }
}