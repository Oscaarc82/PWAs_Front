using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for GastoFijo
/// </summary>
public class GastoFijo
{
    public GastoFijo()
    {
        //
        // TODO: Add constructor logic here
        //

        this.arrMonto = null;
    }

    public string sDivDesplegable { get; set; }
    public string[] arrOficina { get; set; }
    public string[] arrDepto { get; set; }
    public string[] arrPorcentaje { get; set; }
    public DataTable dt_DeptoOficina { get; set; }
    public DataTable dt_GastoFijo { get; set; }
    public string sIdServicio { get; set; }
    public string[] arrServicio { get; set; }
    public int iIdComitente { get; set; }
    public int iIdProveedor { get; set; }
    public int iIdMoneda { get; set; }
    public float fMonto { get; set; }
    public string sMonto { get; set; }
    public int iIdAutoriza { get; set; }
    public int iDia { get; set; }
    public int iIdPeriodicidad { get; set; }
    public int iIdResponsable { get; set; }
    public int iResultadoInsert { get; set; }
    public int iResultado { get; set; }
    public int iFactura { get; set; }
    public string sMensaje { get; set; }
    public string sMoneda { get; set; }
    public string sProveedor { get; set; }
    public int iIdUsuario { get; set; }
    public int iRepetirCada { get; set; }
    public int idGasto { get; set; }
    public List<string> lstDatosTablaProrrateo { get; set; }
    public List<string> lstDpto { get; set; }
    public List<string> lstOficina { get; set; }
    public List<string> lstPorcentajeOficina { get; set; }
    public List<string> lstPorcentajeDpto { get; set; }
    public List<Concepto> lstConcepto { get; set; }
    public int iNotificar { get; set; }
    public string[] arrMonto { get; set; }
    public List<string> lstGastoFijoServicio { get; set; }
    public DataTable dt_ServicioMonto { get; set; }
    public string sNoFactura { get; set; }
    public DataTable dtInfoPro { get; set; }
    public int iTipo { get; set; }
    public string[] arrCantidad { get; set; }
    public int idFactura { get; set; }
    public string sIdFactura { get; set; }
    public string sIVA { get; set; }
    public string sRetencion { get; set; }
    public string sSubtotal { get; set; }
    public string sTotal { get; set; }
    public string sIdProvServicioConcepto { get; set; }
    public string sTotalFactura { get; set; }
    public string sTotalSolicitudTransferencia { get; set; }
    public int iOpFactura { get; set; }
    public string sMotivoCancelacion { get; set; }
    public string sCodigoGasto { get; set; }
    public double fTipoCambio { get; set; }

    public void fn_guardarGastoFijo(GastoFijo objGastoFijo)
    {
        string sValor = "", sIdDepartamento = "", sIdOficina = "";
        objGastoFijo.dt_DeptoOficina = new DataTable();
        objGastoFijo.dt_ServicioMonto = new DataTable();
        float fMonto = 0;
        string[] arrColumnasServicioMonto = new string[] { "idGasto", "idServicio", "cantidad" };
        string[] arrColumnasDeptoOficina = new string[] { "idServicio", "idOficina", "idDepartamento", "porcentaje", "monto" };
        Utilerias objUtilerias = new Utilerias();
        objUtilerias.fn_GeneraDataTable(objGastoFijo.dt_DeptoOficina, arrColumnasDeptoOficina);
        objUtilerias.fn_GeneraDataTable(objGastoFijo.dt_ServicioMonto, arrColumnasServicioMonto);
        for (int i = 0; i < objGastoFijo.arrServicio.Length; i++)
        {
            string[] arrPorcentajeServicio = objGastoFijo.arrPorcentaje[i].TrimEnd('/').Split('/');
            string[] arrDepartamentoServicio = objGastoFijo.arrDepto[i].TrimEnd('/').Split('/');
            string[] arrOficinaServicio = objGastoFijo.arrOficina[i].TrimEnd('/').Split('/');

            for (int b = 0; b < arrPorcentajeServicio.Length; b++)
            {
                try
                {
                    sValor = arrPorcentajeServicio[b].Substring(0, arrPorcentajeServicio[b].IndexOf('|'));
                    sIdDepartamento = arrDepartamentoServicio[int.Parse(arrPorcentajeServicio[b].Substring(arrPorcentajeServicio[b].IndexOf('|') + 1, arrPorcentajeServicio[b].IndexOf('-') - (arrPorcentajeServicio[b].IndexOf('|') + 1))) - 1];
                    sIdOficina = arrOficinaServicio[int.Parse(arrPorcentajeServicio[b].Substring(arrPorcentajeServicio[b].IndexOf('-') + 1, arrPorcentajeServicio[b].Length - (arrPorcentajeServicio[b].LastIndexOf('-') + 1))) - 1];
                    fMonto = float.Parse(arrMonto[0]);
                    objGastoFijo.dt_DeptoOficina.Rows.Add(objGastoFijo.arrServicio[i], sIdOficina, sIdDepartamento, sValor, "1");
                }
                catch (Exception ex)
                {
                    throw new Exception("El error se produjo en ConsultaCorrelativo", ex);
                }
            }
            if (objGastoFijo.iTipo == 1 || objGastoFijo.iTipo == 3)
            {
                try { objGastoFijo.dt_ServicioMonto.Rows.Add(objGastoFijo.idGasto, int.Parse(objGastoFijo.arrServicio[i]), 1); } catch { }
            }
            else
            {
                try { objGastoFijo.dt_ServicioMonto.Rows.Add(objGastoFijo.idGasto, int.Parse(objGastoFijo.arrServicio[i]), objGastoFijo.arrCantidad[i]); } catch { }
            }
        }
        objGastoFijo.fMonto = fMonto;
        fn_ejecutarProcInsert(objGastoFijo);

    }

    public void fn_validaFacturaCargadaRelacion(GastoFijo objGastoFijo)
    {
        Conexion objConexion = new Conexion();
        string sRes = "";
        string sQuery = "if exists(select * from tLogFactura where convert(date,fecha) between (select max(convert(date,fecha)) from tLogFactura where" +
            " idFactura in (select top(1)idFactura from tFactura where idGasto=" + objGastoFijo.idGasto + " order by idFactura desc)) " +
            "and (select case when idPeriodicidad=1 then DATEADD(DAY,-notificar,fechaCumplimiento) else DATEADD(DAY,-notificar,fechaCumplimiento) end from tGasto where idGasto=" + objGastoFijo.idGasto + ")) select 1 else select 0";
        sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery)[1];
        objGastoFijo.iResultado = int.Parse(sRes);
    }

    public void fn_GuardarFD(GastoFijo objGastoFijo)
    {
        objGastoFijo.dt_ServicioMonto = new DataTable();
        string[] arrColumnasServicioMonto = new string[] { "idGasto", "idServicio", "cantidad" };
        Utilerias objUtilerias = new Utilerias();
        objUtilerias.fn_GeneraDataTable(objGastoFijo.dt_ServicioMonto, arrColumnasServicioMonto);
        for (int i = 0; i < objGastoFijo.arrServicio.Length; i++)
        {
            objGastoFijo.dt_ServicioMonto.Rows.Add(objGastoFijo.idGasto, int.Parse(objGastoFijo.arrServicio[i]), 1);
        }
        fn_GuardaFD(objGastoFijo);
    }

    public string fn_GuardaFD(GastoFijo objGastoFijo)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_GuardaFD", 0);
            string[] sResOut = new string[2];
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP                    
                    objConexion.agregarParametroSP("@idComitente", SqlDbType.Int, objGastoFijo.iIdComitente.ToString());
                    objConexion.agregarParametroSP("@idProveedor", SqlDbType.Int, objGastoFijo.iIdProveedor.ToString());
                    objConexion.agregarParametroSP("@fMonto", SqlDbType.Float, objGastoFijo.fMonto.ToString());
                    objConexion.agregarParametroSP("@idMoneda", SqlDbType.Int, objGastoFijo.iIdMoneda.ToString());
                    objConexion.agregarParametroSP("@idAutoriza", SqlDbType.Int, objGastoFijo.iIdAutoriza.ToString());
                    objConexion.agregarParametroSP("@iIdFactura", SqlDbType.Int, objGastoFijo.idFactura.ToString());
                    objConexion.agregarParametroSPTabla("@GastoServicio", objGastoFijo.dt_ServicioMonto);
                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[0] == "1")
                    {
                        string sQuery = "select top(1)idGasto from tGasto order by idGasto desc";
                        //Se retorna el mensaje de éxito
                        objGastoFijo.idGasto = int.Parse(objConexion.ejecutarConsultaRegistroSimple(sQuery)[1]);
                        objGastoFijo.iResultadoInsert = 1;
                        objGastoFijo.iResultado = 1;
                        objGastoFijo.sMensaje = "Factura Directa guardado con éxito";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objGastoFijo.iResultadoInsert = 0;
                        objGastoFijo.iResultado = 0;
                        objGastoFijo.sMensaje = "Error al guardar el gasto: " + sResOut[0];
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objGastoFijo.iResultado = 0;
                    objGastoFijo.sMensaje = "Excepción al guardar el gasto: " + ex.Message.ToString();
                }
            }
            return sRes;
        }
        catch (Exception ex)
        {
            objGastoFijo.iResultado = 0;
            return ex.Message.ToString();
        }
    }

    public void fn_ObtenerInfoGasto(GastoFijo objGastoFijo)
    {
        string sDiv = "";
        Conexion objConexion = new Conexion();
        string sQuery = "if exists(select * from tfactura where idGasto=" + objGastoFijo.idGasto + ")select case when (select itipo from tGasto where idGasto=" + objGastoFijo.idGasto + ")=1 then '0' else (select uuid from tFactura where idGasto=" + objGastoFijo.idGasto + ") end else select 0";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[0] == "1")
        {
            sDiv += "<label for=\"htxtMotivoCancelacion\">Ingresa el motivo de cancelación</label>" +
                    "<textarea class=\"form-control\" id=\"htxtMotivoCancelacion\" rows=\"3\"></textarea><br />"; // TextArea de motivo de cancelación
            if (sRes[1] != "0")//Tiene facturas asociadas
            {
                sDiv += "<label class=\"text\">El gasto tiene asociada la factura: " +
                        "<label id=\"hlblFacturaAsociada\" class=\"form-label\">" + sRes[1] + "</label>. ¿Qué desea hacer con ella?</label><br />" +
                        "<span class=\"contenedorAzul\">" +
                        "<input class=\"estiloRadioAnimadoAzul\" name=\"hbrnGrupo\" id=\"hrbnDesasociar\" value=\"1\" type=\"radio\">" +
                        "<label id=\"hlblrbnDesasociar\" for=\"hrbnDesasociar\">Desasociar</label></span>" +
                        "<span class=\"contenedorRojo\">" +
                        " <input class=\"estiloRadioAnimadoRojo\" name=\"hbrnGrupo\" id=\"hrbnEliminar\" value=\"2\" type=\"radio\">" +
                        "<label id=\"hlblrbnEliminar\" for=\"hrbnEliminar\">Cancelar</label></span>";
            }
            sQuery = "select idFactura from tFactura where uuid='" + sRes[1] + "'";
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (sRes[0] == "1")
            {
                sDiv += "<label class=\"hidden\" id=\"hlblIdFacturaAsociada\">" + sRes[1] + "</label>";
            }
            objGastoFijo.iResultado = 1;
            objGastoFijo.sDivDesplegable = sDiv;
        }
        else
        {
            objGastoFijo.iResultado = 0;
            objGastoFijo.sMensaje = "Ocurrió un error al consultar las facturas relacionadas al gasto";
        }
    }

    public string fn_CancelarGastoFijo(GastoFijo objGastoFijo)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_EliminarGasto", 0);
            string[] sResOut = new string[2];
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP                    
                    objConexion.agregarParametroSP("@iIdGasto", SqlDbType.Int, objGastoFijo.idGasto.ToString());
                    objConexion.agregarParametroSP("@iIdUsuario", SqlDbType.Int, objGastoFijo.iIdUsuario.ToString());
                    objConexion.agregarParametroSP("@iOpFactura", SqlDbType.Int, objGastoFijo.iOpFactura.ToString());
                    objConexion.agregarParametroSP("@sMotivoCancelacion", SqlDbType.VarChar, objGastoFijo.sMotivoCancelacion);
                    objConexion.agregarParametroSP("@iIdFactura", SqlDbType.Int, objGastoFijo.idFactura.ToString());
                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[0] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objGastoFijo.iResultadoInsert = 1;
                        objGastoFijo.iResultado = 1;
                        objGastoFijo.sMensaje = "Gasto cancelado con éxito";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objGastoFijo.iResultadoInsert = 0;
                        objGastoFijo.iResultado = 0;
                        objGastoFijo.sMensaje = "Error al cancelar el gasto: " + sResOut[0];
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objGastoFijo.iResultado = 0;
                    objGastoFijo.sMensaje = "Excepción al cancelar el gasto: " + ex.Message.ToString();
                }
            }
            return sRes;
        }
        catch (Exception ex)
        {
            objGastoFijo.iResultado = 0;
            return ex.Message.ToString();
        }
    }

    public string fn_ejecutarProcInsert(GastoFijo objGastoFijo)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_GuardarGasto", 0);
            string[] sResOut = new string[2];
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP                    
                    objConexion.agregarParametroSP("@idComitente", SqlDbType.Int, objGastoFijo.iIdComitente.ToString());
                    objConexion.agregarParametroSP("@idGasto", SqlDbType.Int, objGastoFijo.idGasto.ToString());
                    objConexion.agregarParametroSP("@idProveedor", SqlDbType.Int, objGastoFijo.iIdProveedor.ToString());
                    objConexion.agregarParametroSP("@fMonto", SqlDbType.Float, objGastoFijo.fMonto.ToString());
                    objConexion.agregarParametroSP("@idMoneda", SqlDbType.Int, objGastoFijo.iIdMoneda.ToString());
                    objConexion.agregarParametroSP("@idUsuarioAutoriza", SqlDbType.Int, objGastoFijo.iIdAutoriza.ToString());
                    objConexion.agregarParametroSP("@idUsuario", SqlDbType.Int, objGastoFijo.iIdUsuario.ToString());
                    objConexion.agregarParametroSP("@iDia", SqlDbType.Int, objGastoFijo.iDia.ToString());
                    objConexion.agregarParametroSP("@idPeriodicidad", SqlDbType.Int, objGastoFijo.iIdPeriodicidad.ToString());
                    objConexion.agregarParametroSP("@iRepetirCada", SqlDbType.Int, objGastoFijo.iRepetirCada.ToString());
                    objConexion.agregarParametroSP("@idUsuarioResponsable", SqlDbType.Int, objGastoFijo.iIdResponsable.ToString());
                    objConexion.agregarParametroSP("@iTipo", SqlDbType.Int, objGastoFijo.iTipo.ToString());
                    objConexion.agregarParametroSP("@notificar", SqlDbType.Int, objGastoFijo.iNotificar.ToString());
                    objConexion.agregarParametroSPTabla("@Prorrateo", objGastoFijo.dt_DeptoOficina);
                    objConexion.agregarParametroSPTabla("@ServicioMonto", objGastoFijo.dt_ServicioMonto);
                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[0] == "1")
                    {
                        string sQuery = "select top(1)idGasto from tGasto order by idGasto desc";
                        //Se retorna el mensaje de éxito
                        objGastoFijo.idGasto = int.Parse(objConexion.ejecutarConsultaRegistroSimple(sQuery)[1]);
                        objGastoFijo.iResultadoInsert = 1;
                        objGastoFijo.iResultado = 1;
                        objGastoFijo.sMensaje = "Gasto guardado con éxito";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objGastoFijo.iResultadoInsert = 0;
                        objGastoFijo.iResultado = 0;
                        objGastoFijo.sMensaje = "Error al guardar el gasto: " + sResOut[0];
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objGastoFijo.iResultado = 0;
                    objGastoFijo.sMensaje = "Excepción al guardar el gasto: " + ex.Message.ToString();
                }
            }
            return sRes;
        }
        catch (Exception ex)
        {
            objGastoFijo.iResultado = 0;
            return ex.Message.ToString();
        }
    }

    public List<GastoFijo> fn_ObtenerDatosGastoFijo(GastoFijo objGastoFijo)
    {
        //inicia lista
        List<GastoFijo> lstDatosGastoFijo = new List<GastoFijo>();
        List<string> lstDatosTablaProrrateo = new List<string>();
        //agrega un objeto null en la primer posición 
        lstDatosGastoFijo.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //arreglo de columnas a consultar
            string[] aColumnas = new string[] { "sCodigoGasto", "iIdComitente", "iIdProveedor", "fMonto", "iIdMoneda", "iIdUsuarioAutoriza", "iDia", 
                                                "iIdPeriodicidad", "iRepetirCada", "iIdResponsable", "iNotificar" };
            //variable squery
            string sQuery = @"select codigoGasto sCodigoGasto, idComitente iIdComitente, idProveedor iIdProveedor, monto fMonto, idMoneda iIdMoneda, idUsuarioAutoriza iIdUsuarioAutoriza, 
                            dia iDia, idPeriodicidad iIdPeriodicidad, repetirCada iRepetirCada, idResponsable iIdResponsable, notificar iNotificar from 
                            tGasto where idGasto = " + objGastoFijo.idGasto;
            //llena lista
            string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<GastoFijo>(sQuery, aColumnas, lstDatosGastoFijo);
            //Recupera la factura si existe
            sQuery = "select top(1)dbo.fn_EncodeB64(idFactura) from tFactura where idGasto=" + objGastoFijo.idGasto + " order by idFactura desc";
            objGastoFijo.sIdFactura = objConexion.ejecutarConsultaRegistroSimple(sQuery)[1];
            if (objGastoFijo.sIdFactura == "")
            {
                objGastoFijo.sIdFactura = null;
            }
            //valida si la consulta se realiza correctamente
            if (sRespuesta == "1")
            {
                //asigna respuesta
                objGastoFijo.iResultado = 1;
                objGastoFijo.sMensaje = "Consultado correctamente";
                //agrega objeto a la lista 
                lstDatosGastoFijo[0] = objGastoFijo;
            }
            else
            {
                //asigna respuesta
                objGastoFijo.iResultado = 0;
                objGastoFijo.sMensaje = sRespuesta;
                //agrega objeto a la lista 
                lstDatosGastoFijo[0] = objGastoFijo;
            }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objGastoFijo.iResultado = 0;
            objGastoFijo.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lstDatosGastoFijo[0] = objGastoFijo;
        }
        return lstDatosGastoFijo;
    }

    public GastoFijo fn_ObtenerGastoFijoServicios(GastoFijo objGastoFijo)
    {
        List<string> lstGastoFijoServicio = new List<string>();
        Conexion objConexion = new Conexion();
        string sQuery = "select distinct(cs.descripcion)+'|'+ CONVERT(varchar,tgf.idServicio) from tGastoServicio tgf inner join cServicio cs on tgf.idServicio = cs.idServicio where idGasto = " + objGastoFijo.idGasto + "";
        lstGastoFijoServicio = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
        objGastoFijo.arrMonto = new string[lstGastoFijoServicio.Count - 1];
        objGastoFijo.arrCantidad = new string[lstGastoFijoServicio.Count - 1];
        for (int i = 0; i < lstGastoFijoServicio.Count; i++)
        {
            if (i > 0)
            {
                string[] arrServi = lstGastoFijoServicio[i].Split('|');
                sQuery = "select 0" + objGastoFijo.idGasto + " and idServicio=" + arrServi[1];
                objGastoFijo.arrMonto[i - 1] = objConexion.ejecutarConsultaRegistroSimple(sQuery)[1];
                sQuery = "select cantidad from tGastoServicio where idGasto=" + objGastoFijo.idGasto + " and idServicio=" + arrServi[1];
                objGastoFijo.arrCantidad[i - 1] = objConexion.ejecutarConsultaRegistroSimple(sQuery)[1];
            }
        }
        objGastoFijo.lstGastoFijoServicio = lstGastoFijoServicio;
        return objGastoFijo;

    }

    public GastoFijo fn_infoProrrateo(GastoFijo objGastoFijo)
    {
        Conexion objConexion = new Conexion();
        objGastoFijo.dtInfoPro = new DataTable();
        string sQuery = "select cs.cveSunServicio+' - '+cs.descripcion Servicio, ca.nomArea Area, tof.nombreOficina Oficina, '$'+convert(varchar,(convert(money,tdg.monto))) Subtotal, " +
            "'$'+convert(varchar,(convert(money,tdg.IVA))) IVA,'$'+convert(varchar,(convert(money,tdg.retencion))) Retención, '$'+convert(varchar,(convert(money,tdg.isr))) ISR, '$'+convert(varchar,(convert(money,tdg.total))) Total " +
            "from tDesgloseGasto tdg " +
            "inner join tProrrateo tp on tdg.idProrrateo=tp.idProrrateo inner join tOficina tof on tof.idOficina=tp.idOficina inner join cArea ca on ca.idArea=tp.idArea " +
            "inner join tGastoServicio tgs on tgs.idGastoServicio=tp.idGastoServicio inner join tGasto tg on tg.idGasto=tgs.idGasto inner join cServicio cs on cs.idServicio=tgs.idServicio " +
            "where tg.idGasto=" + objGastoFijo.idGasto + " and tgs.idServicio=" + objGastoFijo.sIdServicio + " and " +
            "idFechasCumplimiento = (select top(1)tfc.idFechasCumplimiento from tFechasCumplimiento tfc where tfc.idGasto=" + objGastoFijo.idGasto + " order by idFechasCumplimiento desc)";
        objGastoFijo.dtInfoPro = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);

        return objGastoFijo;
    }

    public GastoFijo fn_obtenerOficinaDeptoPorcentaje(GastoFijo objGastoFijo)
    {
        Conexion objConexion = new Conexion();
        string sQuery = "select distinct(ca.nomArea)+'|'+CONVERT(varchar,ca.idArea) from tProrrateo tgf inner join cArea ca on ca.idArea = tgf.idArea inner join tOficina tof on tof.idOficina = tgf.idOficina" +
            " inner join tGastoServicio tgs on tgs.idGastoServicio = tgf.idGastoServicio inner join cServicio cs on cs.idServicio = tgs.idServicio where tgf.idGastoServicio=(select idGastoServicio from tGastoServicio where idGasto =" + objGastoFijo.idGasto + " and idServicio = " + objGastoFijo.sIdServicio + ")";
        objGastoFijo.lstDpto = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
        objGastoFijo.lstOficina = new List<string>();
        objGastoFijo.lstPorcentajeDpto = new List<string>();
        sQuery = "select (select distinct(convert(varchar,idServicio)) +',' from tGastoServicio where idGasto = " + objGastoFijo.idGasto + " for xml path (''))";
        for (int i = 0; i < lstDpto.Count(); i++)
        {
            if (i > 0)
            {
                string[] arrDpto = lstDpto[i].Split('|');
                sQuery = "select(select ','+CONVERT(varchar,porcentaje) from tProrrateo where idArea =" + arrDpto[1] + " and idGastoServicio = (select idGastoServicio from tGastoServicio where idGasto =" + objGastoFijo.idGasto + " and idServicio=" + objGastoFijo.sIdServicio + ") for xml path (''))";
                objGastoFijo.lstPorcentajeDpto.Add(objConexion.ejecutarConsultaRegistroSimple(sQuery)[1]);
                sQuery = "select (select ','+tof.nombreOficina+'|'+CONVERT(varchar,tgf.idOficina) from tProrrateo tgf inner join tOficina tof on tgf.idOficina=tof.idOficina where idArea = " + arrDpto[1] +
                " and idGastoServicio= (select idGastoServicio from tGastoServicio where idGasto = " + objGastoFijo.idGasto + " and idServicio=" + objGastoFijo.sIdServicio + ") for xml path (''))";
                objGastoFijo.lstOficina.Add(objConexion.ejecutarConsultaRegistroSimple(sQuery)[1]);
            }
        }
        return objGastoFijo;
    }


    public void fn_obtenerDatosFactura(GastoFijo objGastoFijo)
    {
        Conexion objConexion = new Conexion();
        Concepto objConcepto = new Concepto();
        List<string> lstServicios = new List<string>();
        objGastoFijo.lstConcepto = new List<Concepto>();
        Utilerias objUtilerias = new Utilerias();
        DataTable dt_infoFactura = new DataTable();
        string sQuery = "";
        if (objGastoFijo.iTipo != 3 && objGastoFijo.iTipo != 1 || objGastoFijo.iTipo == null)
        {
            sQuery = "update tFactura set idGasto=" + objGastoFijo.idGasto + " where idFactura = " + objGastoFijo.idFactura;
            objConexion.ejecutarComando(sQuery);
            sQuery = "insert into tFechasCumplimiento values(getdate()," + objGastoFijo.idGasto + "," + objGastoFijo.iIdUsuario + ")";
            objConexion.ejecutarComando(sQuery);
        }
        string[] arrColumnasInfoF = new string[] { "iva", "retencion", "subtotal", "total", "idServicio" };
        objUtilerias.fn_GeneraDataTable(dt_infoFactura, arrColumnasInfoF);
        sQuery = "select distinct(idServicio) from tProvServicioConcepto where idProvServicioConcepto in " +
            "(select idProvServicioConcepto from tServicioFactura where idFactura=" + objGastoFijo.idFactura + ")";
        lstServicios = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
        objGastoFijo.arrServicio = lstServicios.ToArray();
        List<string> lstDatos = new List<string>();
        DataTable dtUpdates = new DataTable();
        string[] arrColumnasUpdate = new string[] { "idGastoServicio", "idArea", "idOficina", "porcentaje", "monto" };
        objUtilerias.fn_GeneraDataTable(dtUpdates, arrColumnasUpdate);
        if (objGastoFijo.fMonto != 0)
        {
            sQuery = "update tGasto set monto=" + objGastoFijo.fMonto + " where idGasto=" + objGastoFijo.idGasto;
            objConexion.ejecutarComando(sQuery);
        }
        for (int i = 1; i < objGastoFijo.arrServicio.Length; i++)
        {
            sQuery = "select * from tProrrateo where idGastoServicio =(select idGastoServicio " +
                "from tGastoServicio where idGasto=" + objGastoFijo.idGasto + " and idServicio=" + objGastoFijo.arrServicio[i] + ")";
            dtUpdates = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
            foreach (DataRow row in dtUpdates.Rows)
            {
                sQuery = "select idServicio,sum(iva) fIva,case when sum(isr) is null then 0 else sum(isr) end fISR, sum(retencion) fRetencion, sum(total) fMonto, sum(subtotal)-SUM(descuento) fSubTotal" +
                                     " from tServicioFactura tsf inner join tProvServicioConcepto tpsc on tsf.idProvServicioConcepto = tpsc.idProvServicioConcepto" +
                                     " where idfactura = " + objGastoFijo.idFactura + " and idServicio=" + arrServicio[i] + " group by idServicio";
                lstDatos = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
                sQuery = " if not exists(select * from tDesgloseGasto where idProrrateo =" + row[0] + " and idFechasCumplimiento = " +
            "(select top(1)idFechasCumplimiento from tFechasCumplimiento where idGasto = " + objGastoFijo.idGasto + " order by idFechasCumplimiento desc))" +
            "insert into tDesgloseGasto values(" + row[0] + "," + //ID ´RPRRATEO
            (float.Parse(lstDatos[6]) * float.Parse(row[4].ToString())) / 100 + // MONTO
            "," + (float.Parse(lstDatos[2]) * float.Parse(row[4].ToString())) / 100 + "," + // IVA
            (float.Parse(lstDatos[4]) * float.Parse(row[4].ToString())) / 100 + "," +// RETENCION
            (float.Parse(lstDatos[5]) * float.Parse(row[4].ToString())) / 100 + // TOTAL
            ",(select top(1)idFechasCumplimiento from tFechasCumplimiento where idGasto=" + objGastoFijo.idGasto + " order by idFechasCumplimiento desc)," + //FECHAS CUMPLIMIENTO
            (float.Parse(lstDatos[3]) * float.Parse(row[4].ToString())) / 100 + ")";// ISR
                objConexion.ejecutarComando(sQuery);
            }
        }
        sQuery = "update tGasto set idEstatus=3, serviciosAsociados=1 where idGasto = " + objGastoFijo.idGasto + "; update tFactura set idEstatusFactura = 2 where idFactura = " + objGastoFijo.idFactura;
        objConexion.ejecutarComando(sQuery);
    }

    public void fn_ObtenerNumeroSolicitudesTransferencia(GastoFijo objGastoFijo)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT case when (SELECT COUNT(*) FROM tSolTransferenciaGP  tst where tst.cveordenCompra= tg.codigoGasto) = 0 THEN 0 ELSE 1 END  FROM tGasto tg where tg.idGasto =" + objGastoFijo.idGasto;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objGastoFijo.iResultado = int.Parse(sRes[1]);
    }

    public void fn_obtenerServiciosFactura(GastoFijo objGastoFijo)
    {
        Conexion objConexion = new Conexion();
        Utilerias objUtilerias = new Utilerias();
        DataTable dt_infoFactura = new DataTable();
        string[] arrColumnasInfoF = new string[] { "idProvServicioConcepto" };
        objUtilerias.fn_GeneraDataTable(dt_infoFactura, arrColumnasInfoF);
        string sQuery = "select idProvServicioConcepto " +
            "from tServicioFactura where idFactura =" + objGastoFijo.idFactura;
        dt_infoFactura = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        foreach (DataRow row in dt_infoFactura.Rows)
        {
            objGastoFijo.sIdProvServicioConcepto += row[0] + ",";
        }
        sQuery = "select distinct(tpsc.idServicio) from tProvServicioConcepto tpsc" +
            " inner join cServicio cs on tpsc.idServicio = cs.idServicio where idProvServicioConcepto in (" +
            objGastoFijo.sIdProvServicioConcepto.TrimEnd(',') + ")";
        objGastoFijo.arrServicio = objConexion.ejecutarConsultaRegistroMultiples(sQuery).ToArray();
        string[] aColumnas = new string[] { "fMonto", "sMoneda", "iIdMoneda", "iIdProveedor", "sProveedor", "iIdComitente" };
        sQuery = "select tf.monto fMonto, tf.moneda sMoneda, cm.idMoneda iIdMoneda, tf.idProveedor iIdProveedor, tp.nomProveedor sProveedor, " +
            "(select idComitente from tComitente where rfc=(select rfc from tCliente tc where tc.idCliente = tf.idCliente )) iIdComitente from tFactura tf " +
            "inner join tProveedor tp on tf.idProveedor=tp.idProveedor inner join cMoneda cm on tf.moneda = cm.cveMoneda where idFactura = " + objGastoFijo.idFactura;
        objConexion.ejecutaRecuperaObjeto<GastoFijo>(sQuery, aColumnas, objGastoFijo);
    }

    public void fn_AsociarGastoFijoFactura(GastoFijo objGastoFijo)
    {
        Conexion objConexion = new Conexion();
        string sQuery = "update tFactura set idGasto = " + objGastoFijo.idGasto + " where idFactura = '" + objGastoFijo.idFactura + "'";
        string sRes = objConexion.ejecutarComando(sQuery);
        if (sRes == "1")
        {
            sQuery = "update tGasto set idEstatus=3 where idGasto=" + objGastoFijo.idGasto;
            sRes = objConexion.ejecutarComando(sQuery);
            if (sRes == "1")
            {
                objGastoFijo.sMensaje = "Factura asociada correctamente";
                sQuery = "insert into tlogGastoFijo values(" + objGastoFijo.idGasto + "," + objGastoFijo.iIdUsuario + ",GETDATE(),'Carga de factura')";
                objConexion.ejecutarComando(sQuery);
                sQuery = "update tFactura set idEstatusFactura=15 where idfactura=" + objGastoFijo.idFactura;
                objConexion.ejecutarComando(sQuery);
            }
        }
        else
        {
            objGastoFijo.sMensaje = "Ocurrió un error al asociar la factura " + sRes;
        }
    }

    public void fn_validarConceptosAsociados(GastoFijo objGastoFijo)
    {
        Conexion objConexion = new Conexion();
        string sQuery = "select top(1)idFactura from tFactura where idGasto = " + objGastoFijo.idGasto + " order by idFactura desc";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[0] == "1")
        {
            try { objGastoFijo.idFactura = int.Parse(sRes[1]); } catch { }
            sQuery = "if exists(select * from tGasto where idGasto=" + objGastoFijo.idGasto + " and serviciosAsociados = 2)" +
                " select 1 else select 0";
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (sRes[1] == "1")
            {
                sQuery = "if exists (select * from tProrrateo where idGastoServicio in (select top(1)idGastoServicio from tGastoServicio where idGasto=" + objGastoFijo.idGasto + ")) select 1 else select 0";
                sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                if (sRes[1] == "1")
                    fn_obtenerDatosFactura(objGastoFijo);
            }
            sQuery = "select case when serviciosAsociados=1 then (select 1) else (select 0) end from tGasto where idGasto = " +
                objGastoFijo.idGasto;
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            objGastoFijo.iResultado = int.Parse(sRes[1]);
        }
    }

    /// <summary>
    /// Método para obtener total de facturas
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ObtenerEstatusGasto(GastoFijo objGasto)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT  case when ((select tg.idEstatus from tGasto tg where idGasto = " + objGasto.idGasto + ") in (9,8,3,7,4,12,13)) then 0 else 1 end ";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objGasto.iResultado = int.Parse(sRes[1]);
    }

    public void fn_verificarDatosTablaFactura(GastoFijo objGastoFijo)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //sQuery para validar embalajes
            string sQuery = " select count(iIdGasto) from v_ListaFacturasGasto where iIdGasto = " + objGastoFijo.idGasto;
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

            if (sRes[0] == "1")
            {
                //Se retorna el sResultado 
                objGastoFijo.iResultado = int.Parse(sRes[0]);
                objGastoFijo.iFactura = int.Parse(sRes[1]);
                //se crea la consulta para el monto total de las facturas
                string sQuery1 = " select '$' + CONVERT(VARCHAR(100), convert(money, SUM(fMontoTotal)), 1)  from v_ListaFacturasGasto where iIdGasto = " + objGastoFijo.idGasto;
                string[] sRes1 = objConexion.ejecutarConsultaRegistroSimple(sQuery1);

                if (sRes1[0] == "1")
                {

                    objGastoFijo.sTotalFactura = sRes1[1];

                }
                else
                {
                    //Se retorna el sResultado 
                    objGastoFijo.sTotalFactura = sRes1[1];
                }

            }
            else
            {
                //Se retorna el sResultado 
                objGastoFijo.iResultado = int.Parse(sRes[0]);
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objGastoFijo.iResultado = 0;
            objGastoFijo.sMensaje = ex.Message;
        }
    }

    public void fn_ObtenerMontoTotalSolicitudTransferencia(GastoFijo objGastoFijo)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //se crea la consulta para el monto total de las Solicitudes de Transferencia
            string sQuery1 = " select '$' + CONVERT(VARCHAR(100), convert(money, SUM(iMontoTotalSolicitud)), 1)  from v_ListaSolicitudesTransferenciaGP where iIdGasto = " + objGastoFijo.idGasto;
            string[] sRes1 = objConexion.ejecutarConsultaRegistroSimple(sQuery1);

            if (sRes1[0] == "1")
            {
                objGastoFijo.sTotalSolicitudTransferencia = sRes1[1];
                if (sRes1[1] == "")
                {
                    objGastoFijo.iResultadoInsert = 0;
                }
            }
            else
            {
                //Se retorna el sResultado 
                objGastoFijo.sTotalSolicitudTransferencia = sRes1[1];
            }
            //Se retorna el sResultado 
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objGastoFijo.iResultado = 0;
            objGastoFijo.sMensaje = ex.Message;
        }
    }

    public void fn_DesasociarFactura(GastoFijo objGastoFijo)
    {
        Conexion objConexion = new Conexion();
        string sQuery = "update tfactura set idGasto=null where idFactura = " + objGastoFijo.idFactura;
        string sRes = objConexion.ejecutarComando(sQuery);
        if (sRes == "1")
        {
            objGastoFijo.iResultado = 1;
            objGastoFijo.sMensaje = "Se desasignó correctamente la factura";
        }
        else
        {
            objGastoFijo.iResultado = 0;
            objGastoFijo.sMensaje = sRes;
        }
    }

    public void fn_ObtenerTipoCambio(GastoFijo objGasto)
    {
        
    }
}