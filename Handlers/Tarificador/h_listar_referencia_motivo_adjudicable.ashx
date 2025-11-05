<%@ WebHandler Language="C#" Class="h_listar_referencia_motivo_adjudicable" %>

using System;
using System.Web;
using System.Data;
using System.Collections.Generic;

public class h_listar_referencia_motivo_adjudicable : IHttpHandler {

    public void ProcessRequest (HttpContext context) {
        #region Variables
        ///Se obtienen variables generales
        context.Response.ContentType = "text/plain";
        int sEcho = Int32.Parse(context.Request["draw"]);
        int sDisplayLength = Int32.Parse(context.Request["length"]);
        int sDisplayStart = Int32.Parse(context.Request["start"]);
        string sVista = context.Request["sVista"];

        string sWhere;
        try
        {
            sWhere = context.Request["sWhere"];
            sWhere = String.IsNullOrEmpty(sWhere) ? "" : sWhere.Replace("\0", "");
        }
        catch
        {
            sWhere = "";
        }
        string sOrderBy;
        try
        {
            sOrderBy = context.Request["sOrderBy"];
            sOrderBy = String.IsNullOrEmpty(sOrderBy) ? "" : sOrderBy.Replace("\0", "");
            if (sOrderBy != "")
                sOrderBy = sOrderBy + ",";
        }
        catch
        {
            sOrderBy = "";
        }
        //Se obtiene arreglo de columnas
        string[] sSeparador = { "," };
        string sColumnas = context.Request["sColumnas"];
        string[] arrColumnas = sColumnas.Split(sSeparador, StringSplitOptions.RemoveEmptyEntries);
        string search = context.Request["search[value]"];
        #endregion
        #region Filtro
        /*** FILTRO ***/
        System.Text.StringBuilder where = new System.Text.StringBuilder();
        string sWhereClause = string.Empty;
        for (int i = 0; i < arrColumnas.Length; i++)
        {
            if (where.ToString().Equals(""))
            {
                where.Append(" WHERE ");
            }
            string sText = context.Request["columns[" + i + "][search][value]"];
            if (!sText.Equals(""))
            {
                where.Append("  " + arrColumnas[i] + " like '%" + sText + "%' AND");
            }
            sWhereClause = where.ToString().Substring(0, (where.ToString().Length - 3));
        }
        if (sWhereClause.Length < 5)
            sWhereClause = "";
        if (sWhereClause == "")
        {
            if (sWhere != "")
                sWhereClause += " WHERE " + sWhere;
        }
        else
        {
            if (sWhere != "")
                sWhereClause += " AND " + sWhere;
        }
        #endregion
        #region Ordenar
        /*** ORDENAR ***/
        System.Text.StringBuilder orderBy = new System.Text.StringBuilder();
        string sOrderByClause = string.Empty;
        List<int> iNumOrden = new List<int>();
        //Check which column is to be sorted by in which direction
        for (int i = 0; i < arrColumnas.Length; i++)
        {
            if (context.Request.Params["order[" + i + "][column]"] != null)
            {
                iNumOrden.Add( int.Parse(context.Request.Params["order[" + i + "][column]"].ToString()));
                orderBy.Append(context.Request.Params["order[" + i + "][column]"]);
                orderBy.Append(" ");
                orderBy.Append(context.Request.Params["order[" + i + "][dir]"]);
                orderBy.Append(" ");
            }
        }
        sOrderByClause = orderBy.ToString();
        //Replace the number corresponding the column position by the corresponding name of the column in the database
        if (!String.IsNullOrEmpty(sOrderByClause))
        {
            for (int i = 0; i < arrColumnas.Length; i++)
            {
                if (iNumOrden.Contains(i))
                {
                    sOrderByClause = sOrderByClause.Replace(i.ToString(), ", " + arrColumnas[(i)] + "");
                }

            }
            //Eliminate the first comma of the variable "order"
            sOrderByClause = sOrderByClause.Remove(0, 1);
        }
        sOrderByClause = " ORDER BY  sCliente asc, dateFechaElaboracion asc ";
        //sOrderByClause = "ORDER BY " + sOrderBy + sOrderByClause;
        #endregion
        #region Query
        /*** QUERY ***/
        string sQuery = "SELECT * FROM ( SELECT ROW_NUMBER() OVER ({0}) AS RowNumber, " +
            " * FROM ( SELECT ( SELECT COUNT(1) FROM " + sVista + " {1} ) AS TotalDisplayRows, " +
            "(SELECT COUNT(1) FROM " + sVista + " ) AS TotalRows, " +
            "* " +
            "FROM " + sVista + " {1}) RawResults ) " +
            "Results WHERE RowNumber BETWEEN {2} AND {3}";
        string sDisplayLengthMod = sDisplayLength == -1 ? "TotalDisplayRows" : (sDisplayLength + sDisplayStart).ToString();
        //sQuery = "exec dbo.Listar_RefAdjudicable @iUsuario=68 , @iCliente=1353,@sDisplayStart=1,@sDisplayLengthMod=10;";
        sQuery = String.Format(sQuery, sOrderByClause, sWhereClause, sDisplayStart + 1, sDisplayLengthMod);
        //Get result rows from DB
        System.Data.SqlClient.SqlConnection conn = new
        System.Data.SqlClient.SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DB_NADSIConnectionString"].ConnectionString);
        conn.Open();
        System.Data.SqlClient.SqlCommand cmd = conn.CreateCommand();
        cmd.CommandText = sQuery;
        cmd.CommandType = System.Data.CommandType.Text;
        cmd.CommandTimeout = 120;
        System.Data.IDataReader rdrBrowsers = cmd.ExecuteReader();
        #endregion
        #region COMBOS
        //se cran los combos de motivo y adjudicable
        Utilerias objUtileriaComboMotivo = new Utilerias();
        objUtileriaComboMotivo.sQuery = @"select * from CMotivoAtraso;";
        objUtileriaComboMotivo.sNombre = "hslMotivo";
        fn_ContenidoConboxMotivo(objUtileriaComboMotivo);
        Utilerias objUtileriaComboAdjudicable = new Utilerias();
        objUtileriaComboAdjudicable.sQuery = @"select * from cAdjudicable;";
        objUtileriaComboAdjudicable.sNombre = "hslAdjudicable";
        fn_ContenidoConboxMotivo(objUtileriaComboAdjudicable);
        #endregion
        #region Json
        /*** JSON ***/
        System.Text.StringBuilder json = new System.Text.StringBuilder();
        string sOutputJson = string.Empty;
        int iTotalDisplayRecords = 0;
        int iTotalRecords = 0;
        while (rdrBrowsers.Read())
        {
            if (iTotalRecords == 0)
                iTotalRecords = Int32.Parse(rdrBrowsers["TotalRows"].ToString());
            if (iTotalDisplayRecords == 0)
                iTotalDisplayRecords = Int32.Parse(rdrBrowsers["TotalDisplayRows"].ToString());
            json.Append("{");
            ///Ciclo para recorrer los registros de las tablas
            ///
            for (int i = 0; i < arrColumnas.Length; i++)
            {
                string sContenidoCelda = "";
                //sIdCliente,sIdSubreferencia,idUausrio,sUsuario,sCliente,sNoReferenciaOpe,sOficina,sGastosNoComprobados,
                //sTotalGastos,sAnticipo,sTotal,sPedimento,sFechaImportacion,sMotivoAtraso,sAdjudicable,sPendienteEspecifico
                if (arrColumnas[i] == "sUsuario")
                {
                    sContenidoCelda = rdrBrowsers[arrColumnas[i]].ToString();
                }
                if (arrColumnas[i] == "sCliente")
                {
                    sContenidoCelda = rdrBrowsers[arrColumnas[i]].ToString();
                }
                if (arrColumnas[i] == "sFechaElaboracion")
                {
                    sContenidoCelda = rdrBrowsers[arrColumnas[i]].ToString();
                }
                if (arrColumnas[i] == "sNoReferenciaOpe")
                {
                    sContenidoCelda = rdrBrowsers[arrColumnas[i]].ToString();
                }
                if (arrColumnas[i] == "sOficina")
                {
                    sContenidoCelda = rdrBrowsers[arrColumnas[i]].ToString();
                }
                if (arrColumnas[i] == "sGastosNoComprobados")
                {
                    sContenidoCelda = rdrBrowsers[arrColumnas[i]].ToString();
                }
                if (arrColumnas[i] == "sTotalGastos")
                {
                    sContenidoCelda = rdrBrowsers[arrColumnas[i]].ToString();
                }
                if (arrColumnas[i] == "sAnticipo")
                {
                    sContenidoCelda = rdrBrowsers[arrColumnas[i]].ToString();
                }
                if (arrColumnas[i] == "sTotal")
                {
                    sContenidoCelda = rdrBrowsers[arrColumnas[i]].ToString();
                }
                if (arrColumnas[i] == "sPedimento")
                {
                    sContenidoCelda = rdrBrowsers[arrColumnas[i]].ToString();
                }
                if (arrColumnas[i] == "sFechaImportacion")
                {
                    sContenidoCelda = rdrBrowsers[arrColumnas[i]].ToString();
                }
                if (arrColumnas[i] == "sCierreOperativo")
                {
                    sContenidoCelda = rdrBrowsers[arrColumnas[i]].ToString();
                }
                if (arrColumnas[i] == "sMotivoAtraso")
                {
                    sContenidoCelda = "<select id='hslMotivo" + rdrBrowsers["sIdSubreferencia"] + "' name='hslMotivo" + rdrBrowsers["sIdSubreferencia"] + "' data-width='150px' data-live-search='true' title='' class='selectpicker'>";
                    sContenidoCelda += "<option value='' selected>" + rdrBrowsers[arrColumnas[i]].ToString() + "</option>";
                    sContenidoCelda += objUtileriaComboMotivo.sContenido;
                    sContenidoCelda += "</select>";
                }
                if (arrColumnas[i] == "sAdjudicable")
                {
                    sContenidoCelda = "<select id='hslAdjudicable" + rdrBrowsers["sIdSubreferencia"] + "' name='hslAdjudicable" + rdrBrowsers["sIdSubreferencia"] + "' data-width='150px' data-live-search='true' title='' class='selectpicker'>";
                    sContenidoCelda += "<option value='' selected>" + rdrBrowsers[arrColumnas[i]].ToString() + "</option>";
                    sContenidoCelda += objUtileriaComboAdjudicable.sContenido;
                    sContenidoCelda += "</select>";
                }
                if (arrColumnas[i] == "sPendienteEspecifico")
                {
                    sContenidoCelda = "<input type='text' id='htxtPendiente" + rdrBrowsers["sIdSubreferencia"] + "' name='htxtPendiente" + rdrBrowsers["sIdSubreferencia"] + "'  class='input-sm form-control EditPendiente' runat='server' placeholder='" + rdrBrowsers[arrColumnas[i]].ToString() + "' maxlength='250' style='width: 150px;'/>";
                }
                //fin de la validacion de la columna 

                if (i == arrColumnas.Length - 1)
                {
                    json.Append("\"" + arrColumnas[i] + "\":\"" + "<div>" + sContenidoCelda + "</div>" + " \"");
                }
                else
                {
                    json.Append("\"" + arrColumnas[i] + "\":\"" + "<div>" + sContenidoCelda + "</div>" + " \",");
                }
            }
            json.Append("},");
        }
        sOutputJson = json.ToString();
        if (!sOutputJson.Equals(""))
        {
            sOutputJson = sOutputJson.Remove(sOutputJson.Length - 1);
        }
        System.Text.StringBuilder response = new System.Text.StringBuilder();
        sOutputJson = sOutputJson.Replace(System.Environment.NewLine, "");
        sOutputJson = sOutputJson.Replace("\u0009", "");
        response.Append("{");
        response.Append("\"draw\": ");
        response.Append(sEcho);
        response.Append(",");
        response.Append("\"recordsTotal\": ");
        response.Append(iTotalRecords);
        response.Append(",");
        response.Append("\"recordsFiltered\": ");
        response.Append(iTotalDisplayRecords);
        response.Append(",");
        response.Append("\"data\": [");
        response.Append(sOutputJson);
        response.Append("]}");
        sOutputJson = response.ToString();
        #endregion
        #region Resultado
        /*** RESULTADO ***/
        context.Response.Clear();
        context.Response.ClearHeaders();
        context.Response.ClearContent();
        context.Response.Write(sOutputJson);
        context.Response.Flush();
        context.Response.End();
        #endregion
    }
    public string fn_ContenidoConboxMotivo(Utilerias objUtileria) {

        //Se crea la variable para almacenar datos
        DataSet dsDatos;
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta la consulta para obtener los datos
        dsDatos = objConexion.ejecutarConsultaRegistroMultiplesDataSet(objUtileria.sQuery, objUtileria.sNombre);
        //Se verifica que se tengan datos
        if (dsDatos.Tables[objUtileria.sNombre].Rows.Count > 0)
        {
            foreach (DataRow drRegistro in dsDatos.Tables[objUtileria.sNombre].Rows)
            {
                //Se crea el registro
                objUtileria.sContenido += "<option value='" + drRegistro[0].ToString() + "'>" + drRegistro[1].ToString() + "</option>";
            }
        }
        else
        {
            //Se crea registro vacío
            objUtileria.sContenido += "";
        }
        return objUtileria.sContenido;
    }

    public bool IsReusable {
        get {
            return false;
        }
    }

}