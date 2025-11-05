using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Services;

/// <summary>
/// Descripción breve de ws_nadsi_consulta_pedimento
/// </summary>
[WebService(Namespace = "http://microsoft.com/webservices/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
// [System.Web.Script.Services.ScriptService]
public class ws_nadsi_consulta_pedimento : WebService
{

    public ws_nadsi_consulta_pedimento()
    {

        //Elimine la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }

    [WebMethod]
    public void fn_ConsultarPedimentos(string sUsuario, string sContrasenia)
    {
        // Instancia clase usuario
        UsuarioWs objUsuario = new UsuarioWs();
        objUsuario.sUsuario = sUsuario;
        objUsuario.sContrasenia = sContrasenia;
        // Validar informacion
        if (objUsuario.fn_ValidarUsuarioContrasenia(objUsuario))
        {
            // Consulta en global SAII
            Pedimento objPedimento = new Pedimento();
            objPedimento.iTipoConsulta = 1;
            objPedimento.fn_ActualizarPedimentosVarios(objPedimento);
        }
    }

}
