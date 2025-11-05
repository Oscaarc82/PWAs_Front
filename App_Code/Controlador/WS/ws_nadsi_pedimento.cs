using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

/// <summary>
/// Descripción breve de ws_nadsi_pedimento
/// </summary>
[WebService(Namespace = "http://microsoft.com/webservices/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
// [System.Web.Script.Services.ScriptService]
public class ws_nadsi_pedimento : System.Web.Services.WebService
{

    public ws_nadsi_pedimento()
    {

        //Elimine la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }

    /// <summary>
    /// Método para actualizar la información del un pedimeto
    /// </summary>
    /// <param name="objUsuarioWs"></param>
    /// <param name="sInstancia"></param>
    /// <param name="objPedimentoWs"></param>
    /// <returns></returns>
    [WebMethod]
    public Respuesta.RespuestaPedimento fn_PedimentoPagado(UsuarioWs objUsuarioWs, string sInstancia, List<PedimentoWs> lPedimentoWs)
    {
        //Inicia respuesta pedimento
        Respuesta.RespuestaPedimento objRespuestaPedimento = new Respuesta.RespuestaPedimento();
        //inicia contador correctas
        objRespuestaPedimento.iCorrectos = 0;
        //inicia contador incorrectas
        objRespuestaPedimento.iIncorrectos = 0;
        //inicia try
        try
        {
            //valida usuario
            if (objUsuarioWs.fn_ValidarUsuarioContrasenia(objUsuarioWs))
            {
                //inicia lista de pedimentos a regresar
                objRespuestaPedimento.lPedimentoWs = new List<PedimentoWs>();

                //recorre cada uno de los pedimentos en la lista
                foreach (PedimentoWs objPedimentoWs in lPedimentoWs)
                {
                    //valida el formato de los campos
                    objPedimentoWs.fn_ValidarCampos(objPedimentoWs);
                    //valida si existe error al valiadar los campos
                    if (!objPedimentoWs.bError)
                    {
                        //Método para actualizar las información del pedimento en base de datos
                        objPedimentoWs.fn_ActualizarPedimento(objPedimentoWs);
                        //valida respuesta de la base de datos
                        if (!objPedimentoWs.bError)
                        {
                            //incremete correctas
                            objRespuestaPedimento.iCorrectos += 1;
                        }
                        else {
                            //incrementa incorrectas
                            objRespuestaPedimento.iIncorrectos += 1;
                        }
                    }
                    else
                    {
                        //error en la validación
                        objRespuestaPedimento.bError = objPedimentoWs.bError;
                        //mensaje de error en la validación
                        objRespuestaPedimento.sMensaje = objPedimentoWs.sMensaje;
                        //incrementa incorrectas
                        objRespuestaPedimento.iIncorrectos += 1;
                    }
                    //variable de respuesta de bd
                    objRespuestaPedimento.bError = false;
                    //mensaje de respuesta de bd
                    objRespuestaPedimento.sMensaje = "Éxito al consumir el servicio web";
                    //asigna fecha de actualización
                    objRespuestaPedimento.dFechaActualizacion = DateTime.Now;
                    //agrga pedimento a la lista
                    objRespuestaPedimento.lPedimentoWs.Add(objPedimentoWs);

                    //método para guardar log de pedimento
                    objPedimentoWs.fn_LogActualizarPedimento(objPedimentoWs);
                }
            }
            else
            {
                //existe error
                objRespuestaPedimento.bError = true;
                //Se manda error de contraseñas
                objRespuestaPedimento.sMensaje = "Error: Contraseñas incorrectas.";
                //asigna fecha de actualización
                objRespuestaPedimento.dFechaActualizacion = DateTime.Now;
                //operaciones correctas
                objRespuestaPedimento.iCorrectos = 0;
                //operaciones incorrectas
                objRespuestaPedimento.iIncorrectos = 1;
            }
        }
        //inicia catch
        catch (Exception ex)
        {
            //existe error
            objRespuestaPedimento.bError = true;
            //atrapa exepción al actualizar pedimento
            objRespuestaPedimento.sMensaje = ex.ToString();
            //asigna fecha de actualización
            objRespuestaPedimento.dFechaActualizacion = DateTime.Now;
            //operaciones correctas
            objRespuestaPedimento.iCorrectos = 0;
            //operaciones incorrectas
            objRespuestaPedimento.iIncorrectos = 1;
        }
        return objRespuestaPedimento;
    }
}
