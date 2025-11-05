using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de Prealerta
/// </summary>
public class Prealerta
{
    //Se declaran las variables que se van a utilizar
    public int iIdPrealerta { get; set; }
    public string sIdPrealerta { get; set; }
    public string sNoPrealerta { get; set; }
    public int iIdAduana { get; set; }
    public string sAduana { get; set; }
    public int iIdPatente { get; set; }
    public string sPatente { get; set; }
    public int iIdCliente { get; set; }
    public string sCliente { get; set; }
    public int iIdRecinto { get; set; }
    public string sRecinto { get; set; }
    public string sGuiaMaster  { get; set; }
    public string sGuiaHouse { get; set; }
    public int iIdPlanta { get; set; }
    public string sPlanta { get; set; }
    public int iCantidadBultos { get; set; }
    public string sETA { get; set; }
    public string sFechaEntrada { get; set; }
    public float rPeso { get; set; }
    public string sObservaciones { get; set; }
    public string arrIdFactura { get; set; }
    public int iTotal { get; set; }
    public int iIdFactura { get; set; }
    public int iIdSubReferencia { get; set; }
    //Se declaran atributos generales
    public int iResultado { get; set; }
    public string sMensaje { get; set; }
    public string sContenido { get; set; }
    public int iIdUsuario { get; set; }

	public Prealerta() { }

    /// <summary>
    /// Método para validar la prealerta
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ValidarPrealertaExiste(Prealerta objPrealerta)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT COUNT(*) FROM tPrealerta tp WHERE tp.numPrealerta='" + objPrealerta.sNoPrealerta + "'";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objPrealerta.iResultado = int.Parse(sRes[1]);
        //Se retorna mensaje en caso de que el ciente ya este asignado
        objPrealerta.sMensaje = "La prealerta ya existe.";
    }

    /// <summary>
    /// Método para guardar prealerta
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_GuardarPrealerta(Prealerta objPrealerta)
    {
        //Se reacomoda formato fecha
        objPrealerta.sETA = objPrealerta.sETA.Substring(6,4) + '-' + objPrealerta.sETA.Substring(3,2) + '-' + objPrealerta.sETA.Substring(0,2);
        objPrealerta.sFechaEntrada = objPrealerta.sFechaEntrada.Substring(6, 4) + '-' + objPrealerta.sFechaEntrada.Substring(3, 2) + '-' + objPrealerta.sFechaEntrada.Substring(0, 2);
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarPrealerta", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdPrealerta", SqlDbType.Int, objPrealerta.iIdPrealerta.ToString());
                objConexion.agregarParametroSP("@iIdAduana", SqlDbType.Int, objPrealerta.iIdAduana.ToString());
                objConexion.agregarParametroSP("@iIdPatente", SqlDbType.Int, objPrealerta.iIdPatente.ToString());
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objPrealerta.iIdCliente.ToString());
                objConexion.agregarParametroSP("@iIdRecinto", SqlDbType.Int, objPrealerta.iIdRecinto.ToString());
                objConexion.agregarParametroSP("@sGuiaMaster", SqlDbType.VarChar, objPrealerta.sGuiaMaster);
                objConexion.agregarParametroSP("@sGuiaHouse", SqlDbType.VarChar, objPrealerta.sGuiaHouse);
                objConexion.agregarParametroSP("@iIdPlanta", SqlDbType.Int, objPrealerta.iIdPlanta.ToString());
                objConexion.agregarParametroSP("@iCantidadBultos", SqlDbType.Int, objPrealerta.iCantidadBultos.ToString());
                objConexion.agregarParametroSP("@dETA", SqlDbType.DateTime, objPrealerta.sETA);
                objConexion.agregarParametroSP("@dFechaEntrada", SqlDbType.DateTime, objPrealerta.sFechaEntrada);
                objConexion.agregarParametroSP("@rPeso", SqlDbType.Float, objPrealerta.rPeso.ToString());
                objConexion.agregarParametroSP("@sObservaciones", SqlDbType.VarChar, objPrealerta.sObservaciones);
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objPrealerta.iResultado = 1;
                    objPrealerta.sMensaje = "Prealerta guardada con éxito.";
                    objPrealerta.iIdPrealerta = int.Parse(sResOut[1]);
                }
                else
                {
                    //Se retorna el mensaje de error
                    objPrealerta.iResultado = 0;
                    objPrealerta.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objPrealerta.iResultado = 0;
                objPrealerta.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para obtener datos de la prealerta
    /// </summary>
    /// <param name="objPrealerta"></param>
    public void fn_ObtenerDatosPrealerta(Prealerta objPrealerta)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "sNoPrealerta", "iIdAduana", "iIdPatente", "iIdCliente", "iIdRecinto", "sGuiaMaster", "sGuiaHouse", "iIdPlanta", "iCantidadBultos", "sETA", "sFechaEntrada", "rPeso", "sObservaciones" };
        //Se crea la consulta
        string sQuery = "SELECT tp.numPrealerta AS sNoPrealerta, idAduana AS iIdAduana, idPatente AS iIdPatente, idCliente AS iIdCliente, "+
        "idRecinto AS iIdRecinto, guiaMaster AS sGuiaMaster, guiaHouse AS sGuiaHouse, idPlanta AS iIdPlanta, cantidadBultos AS iCantidadBultos, CONVERT(VARCHAR(10),eta,103) AS sETA, "+
        "CONVERT(VARCHAR(10),fechaEntrada,103) AS sFechaEntrada, peso AS rPeso, observaciones AS sObservaciones FROM tPrealerta tp WHERE tp.idPrealerta=" + objPrealerta.iIdPrealerta;
        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<Prealerta>(sQuery, arrAtributos, objPrealerta);
        //Se asigna el resultado
        objPrealerta.iResultado = 1;
    }

    /// <summary>
    /// Método para guardar el prealerta
    /// </summary>
    /// <param name="objPrealerta"></param>
    public void fn_AgregarFacturaPrealerta(Prealerta objPrealerta)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_AgregarFacturaPrealerta", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdPrealerta", SqlDbType.Int, objPrealerta.iIdPrealerta.ToString());
                objConexion.agregarParametroSP("@arrIdFactura", SqlDbType.VarChar, objPrealerta.arrIdFactura + ",");
                objConexion.agregarParametroSP("@iTotal", SqlDbType.Int, objPrealerta.iTotal.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objPrealerta.iResultado = 1;
                    objPrealerta.sMensaje = "Facturas agregadas con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objPrealerta.iResultado = 0;
                    objPrealerta.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objPrealerta.iResultado = 0;
                objPrealerta.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para eliminar factura de la prealerta
    /// </summary>
    /// <param name="objPrealerta"></param>
    public void fn_EliminarFacturaPrealerta(Prealerta objPrealerta)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "DELETE FROM tPrealertaFactura WHERE idPrealerta=" + objPrealerta.iIdPrealerta + " and idFactura=" + objPrealerta.iIdFactura;
        string sRes = objConexion.ejecutarComando(sQuery);
        //Se verifica el resultado
        if (sRes == "1")
        {
            //Se retorna el sResultado 
            objPrealerta.iResultado = 1;
            //Se retorna mensaje de éxito
            objPrealerta.sMensaje = "Factura eliminada con éxito.";
        }
        else
        {
            //Se retorna el sResultado 
            objPrealerta.iResultado = 0;
            //Se retorna mensaje de error
            objPrealerta.sMensaje = sRes;
        }
    }

    /// <summary>
    /// Método para obtener total de facturas
    /// </summary>
    /// <param name="objPrealerta"></param>
    public void fn_ObtenerTotalFacturas(Prealerta objPrealerta)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT COUNT(*) FROM tPrealertaFactura tpf WHERE tpf.idPrealerta=" + objPrealerta.iIdPrealerta;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objPrealerta.iResultado = int.Parse(sRes[1]);
    }
    
    /// <summary>
    /// Método para guardar el prealerta
    /// </summary>
    /// <param name="objPrealerta"></param>
    public void fn_PasarAReferencia(Prealerta objPrealerta)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_PasarAReferencia", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdPrealerta", SqlDbType.Int, objPrealerta.iIdPrealerta.ToString());
                objConexion.agregarParametroSP("@arrIdFactura", SqlDbType.VarChar, objPrealerta.arrIdFactura + ",");
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objPrealerta.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@iTotal", SqlDbType.Int, objPrealerta.iTotal.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objPrealerta.iResultado = 1;
                    objPrealerta.sMensaje = "Prealerta enlazada con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objPrealerta.iResultado = 0;
                    objPrealerta.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objPrealerta.iResultado = 0;
                objPrealerta.sMensaje = ex.Message;
            }
        }
    }

}