using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Services;

/// <summary>
/// Descripción breve de ws_cliente
/// </summary>
[WebService(Namespace = "http://microsoft.com/webservices/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
// [System.Web.Script.Services.ScriptService]
public class ws_cliente : System.Web.Services.WebService
{

    public ws_cliente()
    {

        //Elimine la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }

    /// <summary>
    /// Servicio web guardar clientes
    /// </summary>
    /// <param name="usuarioWs"></param>
    /// <param name="lCliente"></param>
    /// <returns></returns>
    [WebMethod]
    public Respuesta.RespuestaCliente fn_ObtenerClientes(UsuarioWs usuarioWs, List<ClienteWs> lCliente)
    {
        //instancia de la clase respuesta
        Respuesta.RespuestaCliente objRespuesta = new Respuesta.RespuestaCliente();

        try
        {
            //valida usuario
            if (usuarioWs.fn_ValidarUsuarioContrasenia(usuarioWs))
            {
                //valida que venga al menos un cliente
                if (lCliente.Count > 0)
                {
                    //instancia clase cliente
                    ClienteWs objCliente = new ClienteWs();
                    objRespuesta.lCliente = new List<ClienteWs>();
                    //recorre cada cliente
                    foreach (ClienteWs cCliente in lCliente)
                    {
                        //Valida que los datos del cliente sean correctos
                        string sRes = objCliente.fn_ValidarCliente(cCliente);
                        if (sRes == "1")
                        {
                            //valida que se cree bien la tabla
                            sRes = objCliente.fn_CrearTablaCliente(cCliente);
                            if (sRes == "1")
                            {
                                //valida la información del cliente
                                sRes = objCliente.fn_CargarCliente(cCliente);
                                if (sRes == "1")
                                {
                                    //Manda cliente a base de datos
                                    objCliente.fn_GuardarCliente(cCliente);

                                }
                                else
                                {
                                    //error al validar la información del cliente
                                    cCliente.bError = true;
                                    cCliente.sMensaje = sRes;
                                }
                            }
                            else
                            {
                                //error al cargar la tabla
                                cCliente.bError = true;
                                cCliente.sMensaje = sRes;
                            }
                        }
                        else
                        {
                            //no se cumplen las validaciones
                            cCliente.bError = true;
                            cCliente.sMensaje = sRes;
                        }
                        // se guarda en el log de cliente
                        objCliente.fn_RegistrarLogCliente(cCliente);

                        // se añade cliente a lista de respuesta
                        objRespuesta.lCliente.Add(cCliente);
                    }
                    //agrega mensaje de que se procesaron todos los clientes
                    foreach (ClienteWs cCliente in lCliente) {
                        if (cCliente.bError) {
                            objRespuesta.bError = true;
                            objRespuesta.sMensaje += "| Existe error en el cliente: "+cCliente.sNomCliente +",revisar lista de objetos| " ;
                        }
                    }
                    if (!objRespuesta.bError) {
                        objRespuesta.sMensaje = "Clientes guardados correctamente";
                    }
                    
                }
                else
                {
                    objRespuesta.lCliente = new List<ClienteWs>();
                    objRespuesta.lCliente = lCliente;
                    objRespuesta.bError = true;
                    objRespuesta.sMensaje = "No se recibió nungún cliente";
                }
            }
            else
            {
                //Se manda error de contraseñas
                objRespuesta.lCliente = new List<ClienteWs>();
                objRespuesta.lCliente = lCliente;
                objRespuesta.bError = true;
                objRespuesta.sMensaje = "Error: Contraseñas incorrectas.";
            }
        }
        catch (Exception ex)
        {
            //atrapa exepción al cargar listado de clientes
            objRespuesta.lCliente = new List<ClienteWs>();
            objRespuesta.lCliente = lCliente;
            objRespuesta.bError = true;
            objRespuesta.sMensaje = "Exception: " + ex.Message.ToString();
        }
        //retorna la clase 
        return objRespuesta;
    }

    
}
