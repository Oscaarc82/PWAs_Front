using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

/// <summary>
/// Descripción breve de Guia
/// </summary>
public class Guia
{
	public Guia()
	{}
    // atributos de la clase
    public int iIdServicioReferencia { get; set; }
    public string sMotivo { get; set; }
    public int iType { get; set; }
    public int iIdSubReferencia { get; set; }
    public int iIdServicio { get; set; }
    public int iIdGuia { get; set; }
    public string sGuiaMaster { get; set; }
    public string sGuiaHouse { get; set; }
    public string sFecha { get; set; }
    public string sEstatus { get; set; }

    //Se declaran atributos generales
    public int iResultado { get; set; }
    public string sMensaje { get; set; }
    public string sContenido { get; set; }
    public int iIdUsuario { get; set; }

    /// <summary>
    /// Método para validar que la servicio referencia no exista
    /// </summary>
    /// <param name="objGuia"></param>
    public void fn_ValidarServicioReferernciaExiste(Guia objGuia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "SELECT COUNT(*) FROM tServicioReferencia WHERE idSubReferencia=" + objGuia.iIdSubReferencia + " and idServicio=" + objGuia.iIdServicio;
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objGuia.iResultado = int.Parse(sRes[1]);
        //Se retorna mensaje en caso de que el ciente ya este asignado
        objGuia.sMensaje = "El servicio ya está asignado a la Guia.";
    }

    /// <summary>
    /// Método para guardar el servicio de la referencia
    /// </summary>
    /// <param name="objGuia"></param>
    public void fn_GuardarServicioReferencia(Guia objGuia)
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
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objGuia.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@iIdServicio", SqlDbType.Int, objGuia.iIdServicio.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objGuia.iResultado = 1;
                    objGuia.sMensaje = "Servicio guardado con éxito";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objGuia.iResultado = 0;
                    objGuia.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objGuia.iResultado = 0;
                objGuia.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para cambiar estatus del servicio referencia
    /// </summary>
    /// <param name="objGuia"></param>
    public void fn_CambiarEstatusServicio(Guia objGuia)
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
                objConexion.agregarParametroSP("@iIdServicioReferencia", SqlDbType.Int, objGuia.iIdServicioReferencia.ToString());
                objConexion.agregarParametroSP("@sMotivo", SqlDbType.VarChar, objGuia.sMotivo);
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objGuia.iResultado = 1;
                    if (objGuia.iType == 1)
                    {
                        objGuia.sMensaje = "Servicio cancelado.";
                    }
                    else
                    {
                        objGuia.sMensaje = "Servicio activado.";
                    }
                }
                else
                {
                    //Se retorna el mensaje de error
                    objGuia.iResultado = 0;
                    objGuia.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objGuia.iResultado = 0;
                objGuia.sMensaje = ex.Message;
            }
        }
    }

   
}