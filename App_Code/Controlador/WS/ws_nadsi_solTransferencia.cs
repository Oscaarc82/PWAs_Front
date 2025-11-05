using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;
using System.IO;
using System.Diagnostics;

/// <summary>
/// Descripción breve de ws_nadsi_solTransferencia
/// </summary>
[WebService(Namespace = "http://microsoft.com/webservices/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio Web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
// [System.Web.Script.Services.ScriptService]
public class ws_nadsi_solTransferencia : System.Web.Services.WebService {

    public ws_nadsi_solTransferencia () {

        //Eliminar la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }

    /// <summary>
    /// Método Web para para cargar las solicitudes de transferencia
    /// </summary>
    /// <param name="objUsuarioWs"></param>
    /// <param name="lSolReferenciaWS"></param>
    /// <returns></returns>
    [WebMethod]
    public Respuesta.RespuestaSolReferencia fn_ObtenerSolicitudTransferencia(UsuarioWs objUsuarioWs, string sInstancia, List<SolicitudTransferenciaWS> lSolReferenciaWS)
    {
        // Instancia clase Stopwatch
        Stopwatch stopWatch = new Stopwatch();
        // Inicia el tiempo en el que se ejecuta Web Service.
        stopWatch.Start();

        // Instancia de la clase Respuesta (Solicitud de Transferencia).
        Respuesta.RespuestaSolReferencia objRespuestaSolReferencia = new Respuesta.RespuestaSolReferencia();

        // Inicializa el contador de correctas.
        objRespuestaSolReferencia.iCorrectos = 0;
        // Inicializa el contador de incorrectas.
        objRespuestaSolReferencia.iIncorrectos = 0;

        //Se valida el usuario con el nuevo metodo
        string[] arrRegistroUsuario = objUsuarioWs.fn_ValidarUsuarioContraseniaN(objUsuarioWs);

        // Inicia Try.
        try
        {
            // Condición para la validación del usuario.
            if (arrRegistroUsuario[0]=="1")
            {
                // Instancia de lista a regresar.
                objRespuestaSolReferencia.lSolReferenciaWS = new List<SolicitudTransferenciaWS>();

                foreach (SolicitudTransferenciaWS oSolicitud in lSolReferenciaWS)
                {
                    // Se Validan los objetos de la lista.
                    oSolicitud.fn_ValidarCampos(oSolicitud);

                    // Error al validar los campos
                    if (!oSolicitud.bError)
                    {
                        //Método para actualizar las información de la referencia en base de datos
                        oSolicitud.fn_ActualizarSolicitudTransferencia(oSolicitud);

                        //Validar que no haya error en la actualizacion
                        if (!oSolicitud.bError)
                        {
                            //Se verifica que la cadena pdf no este vacio para guardarlo
                            if (oSolicitud.sPdf != null && oSolicitud.sPdf != "")
                            {
                                //Se guarda el archivo pdf
                                oSolicitud.fn_GuardarArchivoPDF(oSolicitud.sPdf, oSolicitud.sNoSolicitudTransferencia);
                            }
                            // Se incrementan los campos correctos.
                            objRespuestaSolReferencia.iCorrectos += 1;
                            // Se inserta en tLogSolicitudTransferencia
                            oSolicitud.fn_LogActualizarReferenciaSolTransferencia(oSolicitud, objRespuestaSolReferencia.sMensaje);
                        }
                        else
                        {
                            //Error en la actualizacion
                            objRespuestaSolReferencia.iIncorrectos += 1;
                            // Mensaje al terminar el web service.
                            objRespuestaSolReferencia.sMensaje = oSolicitud.sMensaje;
                            //Se asigna error
                            objRespuestaSolReferencia.bError = true;
                        }
                    }
                    else
                    {
                        // Se incrementan los campos incorrectos.
                        objRespuestaSolReferencia.iIncorrectos += 1;
                        // Mensaje al terminar el web service.
                        objRespuestaSolReferencia.sMensaje = oSolicitud.sMensaje;
                        //Se asigna error
                        objRespuestaSolReferencia.bError = true;
                    }

                    // Agrega Solicitud Transferencia a la lista.
                    objRespuestaSolReferencia.lSolReferenciaWS.Add(oSolicitud);

                    //Se almacena el log de cada solicitud recibida
                    oSolicitud.fn_LogSolTransferencia_WS(oSolicitud, oSolicitud.sMensaje);
                }

                // Asigna fecha de actualización.
                objRespuestaSolReferencia.dFechaActualizacion = DateTime.Now;

                // Para el tiempo de ejecución del Web Service.
                stopWatch.Stop();
                TimeSpan ts = stopWatch.Elapsed;
                string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}",
                                         ts.Hours, ts.Minutes, ts.Seconds,
                                                    ts.Milliseconds / 10);

                // Registra en tLogCarga las tuplas insertadas, y el tiempo que dura el Web Service.
                objRespuestaSolReferencia.fn_LogCarga(sInstancia, lSolReferenciaWS.Count(), elapsedTime);

                //Verifica que no hubo error
                if (!objRespuestaSolReferencia.bError)
                {
                    //Se asigna mensaje
                    objRespuestaSolReferencia.sMensaje = "Las solicitudes se agregaron correctamente \n Se consumio con exito el WS de solicitud de Transferencia...";
                }
                else
                {
                    //Se asigna mensaje de error
                    objRespuestaSolReferencia.sMensaje = "Ocurrió un error con las solicitudes";
               
                }

            }
            else
            {
                // Respuesta Verdadera
                objRespuestaSolReferencia.bError = true;
                // Se manda error de contraseñas
                objRespuestaSolReferencia.sMensaje = arrRegistroUsuario[1];
                // Asigna fecha de actualización
                objRespuestaSolReferencia.dFechaActualizacion = DateTime.Now;
                // Operaciones correctas
                objRespuestaSolReferencia.iCorrectos = 0;
                // Operaciones incorrectas
                objRespuestaSolReferencia.iIncorrectos = 1;
            }
        }
        catch (Exception ex)
        {
            // Existe error.
            objRespuestaSolReferencia.bError = true;
            // Atrapa excepción al actualizar transferencia.
            objRespuestaSolReferencia.sMensaje = ex.ToString();
            // Fecha de actualización.
            objRespuestaSolReferencia.dFechaActualizacion = DateTime.Now;
            // Asigna correctos
            objRespuestaSolReferencia.iCorrectos = 0;
            // Asigna incorrectos
            objRespuestaSolReferencia.iIncorrectos = 1;
            //Se instancia la clase
            SolicitudTransferenciaWS objSolicitud =new SolicitudTransferenciaWS();
            //Se almacena el log
            objSolicitud.fn_LogSolTransferencia_WS(objSolicitud,ex.ToString());
        }
        // Regresa el objeto de la Respuesta.
        return objRespuestaSolReferencia;
    }
}
