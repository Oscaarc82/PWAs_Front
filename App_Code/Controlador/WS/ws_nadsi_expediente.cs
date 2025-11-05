using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

/// <summary>
/// Descripción breve de ws_nadsi_expediente
/// </summary>
[WebService(Namespace = "http://microsoft.com/webservices/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
// [System.Web.Script.Services.ScriptService]
public class ws_nadsi_expediente : System.Web.Services.WebService
{

    public ws_nadsi_expediente()
    {

    }

    // Se consume metodo desde consola para programar la ejecución del proceso de envio desde la cofiguración de tareas.
    [WebMethod]
    public Resultado fn_EnviarExpedienteConcor(string sUsuario, string sContrasenia,int iDiasRestar)
    {
        Resultado oResultado = new Resultado();
        try
        {
            if(iDiasRestar == 0)
            {
                iDiasRestar = 1;
            }

            UsuarioWs objUsuarioWs = new UsuarioWs();
            objUsuarioWs.sUsuario = sUsuario;
            objUsuarioWs.sContrasenia = sContrasenia;
            //Valida usuario
            if (objUsuarioWs.fn_ValidarUsuarioContrasenia(objUsuarioWs))
            {
                Expediente oExpedeinte = new Expediente();
                oResultado = oExpedeinte.EnviarExpedienteWS(iDiasRestar);
            }
            else
            {
                oResultado.iResultado = 2;
                oResultado.sMensaje = "Error: Contraseñas incorrectas.";
            }
        }
        catch (Exception ex)
        {
            oResultado.iResultado = 0;
            oResultado.sMensaje = ex.Message;
        }
        return oResultado;
    }
}
