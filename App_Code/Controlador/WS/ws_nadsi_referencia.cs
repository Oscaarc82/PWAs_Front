using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

/// <summary>
/// Descripción breve de ws_nadsi_referencia
/// </summary>
[WebService(Namespace = "http://microsoft.com/webservices/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
// [System.Web.Script.Services.ScriptService]
public class ws_nadsi_referencia : System.Web.Services.WebService {

    public ws_nadsi_referencia () {

        //Elimine la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }

    /// <summary>
    /// Método web para actualizar la información de una referencia
    /// </summary>
    /// <param name="objUsuarioWs"></param>
    /// <param name="sInstancia"></param>
    /// <returns></returns>
    [WebMethod]
    public Respuesta.RespuestaReferencia fn_ActualizarReferencia(UsuarioWs objUsuarioWs, string sInstancia, List<ReferenciaWs> lReferenciaWs)
    {
        //Inicia respuesta referencia
        Respuesta.RespuestaReferencia objRespuestaReferencia = new Respuesta.RespuestaReferencia();
        //Inicia contador correctas
        objRespuestaReferencia.iCorrectos = 0;
        //Inicia contador incorrectas
        objRespuestaReferencia.iIncorrectos = 0;
        //Se asigna error
        objRespuestaReferencia.sCodError = "000";
        //Inicia try
        try
        {
            //Valida usuario
            if (objUsuarioWs.fn_ValidarUsuarioContrasenia(objUsuarioWs))
            {
                if (objUsuarioWs.fn_ExisteInstancia(sInstancia))
                {
                    //Inicia lista de referencias a regresar
                    objRespuestaReferencia.lReferenciaWs = new List<ReferenciaWs>();

                    //Verifica que se haya ingresado por lo menos una referencia
                    if (lReferenciaWs.Count > 0)
                    {
                        //Recorre cada uno de las referencias en la lista
                        foreach (ReferenciaWs objReferenciaWs in lReferenciaWs)
                        {
                            //Valida el formato de los campos
                            objReferenciaWs.fn_ValidarCampos(objReferenciaWs);
                            //Valida si existe error al valiadar los campos
                            if (!objReferenciaWs.bError && !objReferenciaWs.bAdvertencia)
                            {
                                //Método para actualizar las información de la referencia en base de datos
                                objReferenciaWs.fn_ActualizarReferencia(objReferenciaWs);
                                //Valida respuesta de la base de datos
                                if (!objReferenciaWs.bError)
                                {
                                    //Incrementa correctas
                                    objRespuestaReferencia.iCorrectos += 1;
                                    //Variable de respuesta de bd
                                    objRespuestaReferencia.bError = false;
                                    //Asigna fecha de actualización
                                    objRespuestaReferencia.dFechaActualizacion = DateTime.Now;
                                }
                                else
                                {
                                    //Incrementa incorrectas
                                    objRespuestaReferencia.iIncorrectos += 1;
                                    //Variable de respuesta de bd
                                    objRespuestaReferencia.bError = true;
                                    //Mensaje de respuesta de bd
                                    objRespuestaReferencia.sMensaje = "Ocurrio un error al cargar las referencias";
                                    //Asigna fecha de actualización
                                    objRespuestaReferencia.dFechaActualizacion = DateTime.Now;
                                }
                            }
                            else
                            {
                                //Error en la validación
                                objRespuestaReferencia.bError = objReferenciaWs.bError==false?objReferenciaWs.bAdvertencia:true;

                                //Mensaje de error en la validación
                                objRespuestaReferencia.sMensaje = objReferenciaWs.sMensaje=="" ||objReferenciaWs.sMensaje==null?objReferenciaWs.sMensajeEstado:objReferenciaWs.sMensaje;

                                //Incrementa incorrectas
                                objRespuestaReferencia.iIncorrectos += 1;
                                objRespuestaReferencia.sCodError = objReferenciaWs.sCodigoError;
                            }

                            //Agrega referencia a la lista
                            objRespuestaReferencia.lReferenciaWs.Add(objReferenciaWs);
                            //Método para guardar log de referencia
                            objReferenciaWs.fn_LogActualizarReferencia(objReferenciaWs, sInstancia);
                        }
                        if (!objRespuestaReferencia.bError)
                        {
                            //Mensaje de respuesta de bd
                            objRespuestaReferencia.sMensaje = "Éxito al consumir el servicio web";
                        }
                        else
                        {
                            //Mensaje de respuesta de bd
                            objRespuestaReferencia.sMensaje = "Ocurrio un error al actualizar las referencias";
                        }
                    }
                    else
                    {
                        //Existe error
                        objRespuestaReferencia.bError = true;
                        //Envia mensaje de advertencia
                        objRespuestaReferencia.sMensaje = "No se recibio ninguna referencia";
                    }
                }
                else
                {
                    //Existe error
                    objRespuestaReferencia.bError = true;
                    //Se manda error de contraseñas
                    objRespuestaReferencia.sMensaje = "La instancia no existe en el catálogo actual.";
                    //Asigna fecha de actualización
                    objRespuestaReferencia.dFechaActualizacion = DateTime.Now;
                    //Operaciones correctas
                    objRespuestaReferencia.iCorrectos = 0;
                    //Operaciones incorrectas
                    objRespuestaReferencia.iIncorrectos = 1;
                }
            }
            else
            {
                //Existe error
                objRespuestaReferencia.bError = true;
                //Se manda error de contraseñas
                objRespuestaReferencia.sMensaje = "Error: Contraseñas incorrectas.";
                //Asigna fecha de actualización
                objRespuestaReferencia.dFechaActualizacion = DateTime.Now;
                //Operaciones correctas
                objRespuestaReferencia.iCorrectos = 0;
                //Operaciones incorrectas
                objRespuestaReferencia.iIncorrectos = 1;
            }
        }
        catch (Exception ex)
        {
            //Existe error
            objRespuestaReferencia.bError = true;
            //Atrapa exepción al actualizar pedimento
            objRespuestaReferencia.sMensaje = ex.ToString();
            //Asigna fecha de actualización
            objRespuestaReferencia.dFechaActualizacion = DateTime.Now;
            //Operaciones correctas
            objRespuestaReferencia.iCorrectos = 0;
            //Operaciones incorrectas
            objRespuestaReferencia.iIncorrectos = 1;
        }

        //Retorna respuesta referencia
        return objRespuestaReferencia;
    }
    
    
}
