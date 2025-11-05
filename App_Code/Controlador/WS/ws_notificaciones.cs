using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Script.Services;

/// <summary>
/// Descripción breve de ws_notificaciones
/// </summary>
[WebService(Namespace = "http://microsoft.com/webservices/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
[System.Web.Script.Services.ScriptService]
public class ws_notificaciones : System.Web.Services.WebService
{

    public ws_notificaciones()
    {

        //Elimine la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }

    /// <summary>
    /// Metodo usado por las notificaciones para aprobar la cancelacion de una orden
    /// </summary>
    /// <param name="iIdOrdenVenta"></param>
    /// <param name="iIdUsuario"></param>
    /// <returns></returns>
    [WebMethod]
    public static OrdenVenta fn_AprobarCancelacionOV(string sIdOrdenVenta, string iIdUsuario)
    {
        OrdenVenta objOrden = new OrdenVenta();
        // Asignar
        Security objSecurity = new Security(sIdOrdenVenta);
        objOrden.iIdOrdenVenta = int.Parse(objSecurity.DesEncriptar());
        objSecurity = new Security(iIdUsuario);
        objOrden.iIdUsuario = int.Parse(objSecurity.DesEncriptar());
        // Eliminar
        objOrden.fn_CancelarOrden(objOrden);
        // Enviar
        return objOrden;
    }

    /// <summary>
    /// Metodo usado por las notifcaciones para descartar la cancelacion de una orden de venta
    /// </summary>
    /// <param name="iIdOrdenVenta"></param>
    /// <param name="iIdUsuario"></param>
    /// <returns></returns>
    [WebMethod]
    public OrdenVenta fn_DescartarCancelacionOV(string sIdOrdenVenta, string iIdUsuario)
    {
        OrdenVenta objOrden = new OrdenVenta();
        // Asignar
        Security objSecurity = new Security(sIdOrdenVenta);
        objOrden.iIdOrdenVenta = int.Parse(objSecurity.DesEncriptar());
        objSecurity = new Security(iIdUsuario);
        objOrden.iIdUsuario = int.Parse(objSecurity.DesEncriptar());
        // Eliminar
        objOrden.fn_DescartarCancelacion(objOrden);
        // Enviar
        return objOrden;
    }

    [WebMethod]
    public string fn_ConsultarDatosDirectoSUN(string sUsuario,string sContrasenia)
    {
        return fn_ConsultaInformacion(sUsuario, sContrasenia);
    } 

    private string fn_ConsultaInformacion(string sUsuario, string sContrasenia)
    {
        UsuarioWs objCredenciales = new UsuarioWs();
        objCredenciales.sUsuario = sUsuario;
        objCredenciales.sContrasenia = sContrasenia;
        //Método para validar usuario y contraseña
        string[] sRes = objCredenciales.fn_ValidarCredencialesWS(objCredenciales, "ws_notificaciones");
        //if (fn_ValidarUsuarioContrasenia(objWSReferencia))
        if (sRes[0] != "1")
        {
            return "Los accesos no son correctos";
        }
        else
        {
            //Se obtiene la hora para saber cual consulta se ejecutara
            DateTime dtHoy = DateTime.Now;
            //Se crea arreglos de las horas a correr durante la noche
            int[] iHoras = new int[4] { 2,3,4,5 };
            //Se realiza la carga de informacion
            Reporte objReporte = new Reporte();
            if (iHoras.Contains(dtHoy.Hour)){
                return objReporte.fn_ConsultaInfoERPPendientes();
            }
            else
            {
                return objReporte.fn_ConsultaCuentasActualesPendientes();
            }
        }
        
    }
}
