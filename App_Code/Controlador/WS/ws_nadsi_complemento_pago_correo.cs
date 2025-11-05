using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

/// <summary>
/// Summary description for ws_nadsi_complemento_pago_correo
/// </summary>
[WebService(Namespace = "http://microsoft.com/webservices/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
// [System.Web.Script.Services.ScriptService]
public class ws_nadsi_complemento_pago_correo : System.Web.Services.WebService
{

    public ws_nadsi_complemento_pago_correo()
    {
        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    /// <summary>
    /// Método web para consultar los complementos enviados a los correos de las oficinas
    /// </summary>
    /// <param name="usuarioWs"></param>
    /// <returns></returns>
    [WebMethod]
    public Respuesta.RespuestaComplementoPagoCorreo fn_ConsultaComplementoPagoCorreo(UsuarioWs usuarioWs)
    {
        //instancia de la clase respuesta
        Respuesta.RespuestaComplementoPagoCorreo objRespuesta = new Respuesta.RespuestaComplementoPagoCorreo();
        try
        {
            ////se crea una lista de correos para guardar los correos configurados
            List<ComplementoPagoCorreo> lstComplementoPagoCorreo = new List<ComplementoPagoCorreo>();
            //valida usuario
            if (usuarioWs.fn_ValidarUsuarioContrasenia(usuarioWs))
            {
                //instancia para consultar mensajes de una dirección de correo
                ComplementoPagoCorreo objComplementoPagoCorreo = new ComplementoPagoCorreo();
                //Método para consultar las direcciones de correo configuradas de las oficinas
                objComplementoPagoCorreo.fn_ObtenerDireccionCorreoOficina(objComplementoPagoCorreo, lstComplementoPagoCorreo);
                //Se crea la respuesta
                objRespuesta.bError = false;
                objRespuesta.sMensaje = "Se realizó la consulta de los correos configurados.";
                objRespuesta.lstComplementoPagoCorreo = lstComplementoPagoCorreo;
            }
            else
            {
                //Se manda error de contraseñas
                objRespuesta.bError = true;
                objRespuesta.sMensaje = "Error: Contraseñas incorrectas.";
                objRespuesta.lstComplementoPagoCorreo = lstComplementoPagoCorreo;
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
