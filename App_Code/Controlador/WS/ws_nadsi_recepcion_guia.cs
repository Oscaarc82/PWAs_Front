using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Diagnostics;

/// <summary>
/// Descripción breve de ws_nadsi_recepcion_guia
/// </summary>
[WebService(Namespace = "http://microsoft.com/webservices/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio Web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
// [System.Web.Script.Services.ScriptService]
public class ws_nadsi_recepcion_guia : System.Web.Services.WebService {

    public ws_nadsi_recepcion_guia () {

        //Eliminar la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }

    [WebMethod]
    public Respuesta.RespuestaRecepcionGuia fn_RegistrarGuia(UsuarioWs objUsuarioWs, List<RecepcionGuiaWs> objRecepcionGuiaWs, string sInstancia)
    {
        Stopwatch stopWatch = new Stopwatch();
        stopWatch.Start();
        
        //Inicia respuesta Guia
        Respuesta.RespuestaRecepcionGuia objRespuestaRecepcionGuia = new Respuesta.RespuestaRecepcionGuia();
        //inicia contador correctas
        objRespuestaRecepcionGuia.iCorrectos = 0;
        //inicia contador incorrectas
        objRespuestaRecepcionGuia.iIncorrectos = 0;
        //inicia try
        try
        {
            //valida usuario
            if (objUsuarioWs.fn_ValidarUsuarioContrasenia(objUsuarioWs))
            {

                //inicia lista de Guias a regresar
                objRespuestaRecepcionGuia.lRecepcionGuiaWs = new List<RecepcionGuiaWs>();

                //recorre cada uno de las Guias en la lista
                foreach (RecepcionGuiaWs objGuiaWs in objRecepcionGuiaWs)
                {
                    //valida el formato de los campos
                    objGuiaWs.fn_ValidarCampos(objGuiaWs);

                    //valida si existe error al valiadar los campos
                    if (!objGuiaWs.bError)
                    {
                        //Método para actualizar las información de la Guia en base de datos
                        objGuiaWs.fn_RegistrarGuia(objGuiaWs, sInstancia);
                        //valida respuesta de la base de datos
                        if (!objGuiaWs.bError)
                        {
                            //incrementa correctas
                            objRespuestaRecepcionGuia.iCorrectos += 1;
                            //método para guardar log de Guia
                            objGuiaWs.fn_LogRecepcionGuia(objGuiaWs, sInstancia, 1);
                        }
                        else
                        {
                            //incrementa incorrectas
                            objRespuestaRecepcionGuia.iIncorrectos += 1;
                            //error en la validación
                            objRespuestaRecepcionGuia.bError = objGuiaWs.bError;
                            //mensaje de error en la validación
                            objRespuestaRecepcionGuia.sMensaje = objGuiaWs.sMensaje;
                            //método para guardar log de Guia
                            objGuiaWs.fn_LogRecepcionGuia(objGuiaWs, sInstancia, 1);
                        }
                    }
                    else
                    {
                        //error en la validación
                        objRespuestaRecepcionGuia.bError = objGuiaWs.bError;
                        //mensaje de error en la validación
                        objRespuestaRecepcionGuia.sMensaje = objGuiaWs.sMensaje;
                        //incrementa incorrectas
                        objRespuestaRecepcionGuia.iIncorrectos += 1;

                        //Variable bandera para errores
                        int iIncorrectas = 0; 
                        //Se recorren las guias para verificar errores en las validaciones
                        foreach (GuiaWs cGuia in objGuiaWs.lstGuias)
                        {
                            //Si el mensaje de la guia viene vacio
                            if (cGuia.sMensaje != "")
                            {
                                //Se incrementa incorrectas
                                iIncorrectas++;
                            }
                        }
                        //Se que no haya guias incorrectas
                        if (iIncorrectas==0)
                        {
                            //método para guardar log de Guia con errores generales
                            objGuiaWs.fn_LogRecepcionGuia(objGuiaWs, sInstancia, 1);
                        }
                        else
                        {
                            //método para guardar log de Guia con errores en cada guia
                            objGuiaWs.fn_LogRecepcionGuia(objGuiaWs, sInstancia, 2);
                        }

                    }
                    //asigna fecha de actualización
                    objRespuestaRecepcionGuia.dFechaActualizacion = DateTime.Now;
                    //muestra la lista de guias con los posibles errores
                    objRespuestaRecepcionGuia.lRecepcionGuiaWs.Add(objGuiaWs);
                    
                }

                //Validar que no existio ningun error
                if (!objRespuestaRecepcionGuia.bError)
                {
                    //variable de respuesta de bd
                    objRespuestaRecepcionGuia.bError = false;
                    //mensaje de respuesta de bd
                    objRespuestaRecepcionGuia.sMensaje = "Éxito al consumir el servicio web";
                }
                else
                {
                    //variable de respuesta de bd
                    objRespuestaRecepcionGuia.bError = true;
                    //mensaje de respuesta de bd
                    objRespuestaRecepcionGuia.sMensaje = "Ocurrió un error en las guias";
                }

                // log de caro --------------------------------------------------------------------
                stopWatch.Stop();
                TimeSpan ts = stopWatch.Elapsed;
                string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}",
                                         ts.Hours, ts.Minutes, ts.Seconds,
                                                    ts.Milliseconds / 10);


                objRespuestaRecepcionGuia.fn_LogRecepcionGuia(sInstancia, objRecepcionGuiaWs.Count(), elapsedTime);
                

            }
            else
            {
                //existe error
                objRespuestaRecepcionGuia.bError = true;
                //Se manda error de contraseñas
                objRespuestaRecepcionGuia.sMensaje = "Error: Contraseñas incorrectas.";
                //asigna fecha de actualización
                objRespuestaRecepcionGuia.dFechaActualizacion = DateTime.Now;
                //operaciones correctas
                objRespuestaRecepcionGuia.iCorrectos = 0;
                //operaciones incorrectas
                objRespuestaRecepcionGuia.iIncorrectos = 1;
            }
        }
        //inicia catch
        catch (Exception ex)
        {
            //existe error
            objRespuestaRecepcionGuia.bError = true;
            //atrapa exepción al actualizar pedimento
            objRespuestaRecepcionGuia.sMensaje = ex.ToString();
            //asigna fecha de actualización
            objRespuestaRecepcionGuia.dFechaActualizacion = DateTime.Now;
            //operaciones correctas
            objRespuestaRecepcionGuia.iCorrectos = 0;
            //operaciones incorrectas
            objRespuestaRecepcionGuia.iIncorrectos = 1;

            //método para guardar log de Guia
            //objGuiaWs.fn_LogRecepcionGuia(objGuiaWs, sInstancia);
        }

        //retorna respuesta Guia
        return objRespuestaRecepcionGuia;
    }

    
}