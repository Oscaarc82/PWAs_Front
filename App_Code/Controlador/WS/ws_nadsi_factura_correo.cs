using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using LumiSoft.Net.POP3.Client;

/// <summary>
/// Descripción breve de ws_nadsi_factura_correo
/// </summary>
[WebService(Namespace = "http://microsoft.com/webservices/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
// [System.Web.Script.Services.ScriptService]
public class ws_nadsi_factura_correo : System.Web.Services.WebService
{

    public ws_nadsi_factura_correo()
    {
        //Elimine la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }

    /// <summary>
    /// Método web para consultar las facturas enviadas a los correos de las oficinas
    /// </summary>
    /// <param name="usuarioWs"></param>
    /// <returns></returns>
    [WebMethod]
    public Respuesta.RespuestaFacturaCorreo fn_ConsultaFacturaCorreo(UsuarioWs usuarioWs)
    {
        //instancia de la clase respuesta
        Respuesta.RespuestaFacturaCorreo objRespuesta = new Respuesta.RespuestaFacturaCorreo();
        try
        {
            ////se crea una lista de correos para guardar los correos configurados
            List<FacturaCorreo> lstFacturaCorreo = new List<FacturaCorreo>();
            //valida usuario
            if (usuarioWs.fn_ValidarUsuarioContrasenia(usuarioWs))
            {
                //instancia para consultar mensajes de una dirección de correo
                FacturaCorreo objFacturaCorreo = new FacturaCorreo();
                //Método para consultar las direcciones de correo configuradas de las oficinas
                objFacturaCorreo.fn_ObtenerDireccionCorreoOficina(objFacturaCorreo, lstFacturaCorreo);
                //Se crea la respuesta
                objRespuesta.bError = false;
                objRespuesta.sMensaje = "Se realizó la consulta de los correos configurados.";
                objRespuesta.lFacturaCorreo = lstFacturaCorreo;
            }
            else
            {
                //Se manda error de contraseñas
                objRespuesta.bError = true;
                objRespuesta.sMensaje = "Error: Contraseñas incorrectas.";
                objRespuesta.lFacturaCorreo = lstFacturaCorreo;
            }
        }
        catch (Exception ex)
        {
            //atrapa exepción al cargar listado de clientes
            objRespuesta.bError = true;
            objRespuesta.sMensaje = "Exception: " + ex.Message.ToString();
        }
        //retorna la clase 
        return objRespuesta;
    }
}
