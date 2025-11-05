using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

/// <summary>
/// Descripción breve de ws_nadsi_notificaciones
/// </summary>
[WebService(Namespace = "http://microsoft.com/webservices/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
// [System.Web.Script.Services.ScriptService]
public class ws_nadsi_notificaciones : System.Web.Services.WebService
{

    public ws_nadsi_notificaciones()
    {

        //Elimine la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }



    [WebMethod]
    public Respuesta.RespuestaNotificacionesNADSI fn_notificaionesNADSI(UsuarioWs objUsuarioWs)
    {
        //Se instancia clase de respuesta notificaciones NADSI
        Respuesta.RespuestaNotificacionesNADSI objRespuesta = new Respuesta.RespuestaNotificacionesNADSI();

        try
        {
            //Se valida usuario contraseña 
            if (objUsuarioWs.fn_ValidarUsuarioContrasenia(objUsuarioWs))
            {
                //Notificacion Metricas
                ReporteMetricaWS objRepMetri = new ReporteMetricaWS();
                //Se llama a metodo para consultar resgistros de tfactura
                objRespuesta = (Respuesta.RespuestaNotificacionesNADSI)objRepMetri.fn_GeneraReporteMetricas();

            }
            else
            {
                //Se captura error
                objRespuesta.bError = true;
                objRespuesta.sMensaje = " Usuario o contraseña incorrectos.";
            }
        }
        catch (Exception ex)
        {
            //respuesta de error
            objRespuesta.sMensaje = ex.Message;
            objRespuesta.bError = true;
        }
        //se retorna respuesta
        return objRespuesta;
    }

    [WebMethod]
    public string[] fn_EnviarCorreoSemanal(UsuarioWs objUsuarioWs)
    {
        //Se genera resultado
        string[] sResultado = new string[2];
        try
        {
            Reporte objReporte = new Reporte();
            Resultado objResultado = new Resultado();

            //Se valida usuario contraseña 
            if (objUsuarioWs.fn_ValidarUsuarioContrasenia(objUsuarioWs))
            {
                //Se verifica cual reporte se ejecutará
                objReporte.fn_ValidarEnvioReporteNotificacion(objReporte);

               //objReporte.bReporteS = false; //prueba

                //Se verifica si el reporte semanal se enviará
                if (objReporte.bReporteS == true)
                {
                    //Se llama al metodo                   
                    objResultado = objReporte.fn_GenerarReporteGeneralTerceros();                   

                    if (objResultado.iResultado == 1)
                    {
                        //Se manda el correo
                        if (objReporte.fn_EnviarCorreoSemanal(objResultado.sRuta))
                        {
                            //Se captura error
                            sResultado[0] = "111";
                            sResultado[1] = "Ejecucion de reporte Semanal correcto";
                        }
                        else
                        {
                            //Se captura error
                            sResultado[0] = "222";
                            sResultado[1] = "Error al enviar el correo de reporte Semanal";
                        }
                    }
                    else
                    {
                        //Se captura error
                        sResultado[0] = "222";
                        sResultado[1] = "Error al generar el reporte Semanal";
                    }
                }
                else 
                {
                    sResultado[0] = "111";
                    sResultado[1] = "Sin Errores, No se envio el reporte semanal porque no corresponde la fecha establecida";
                }

                //objReporte.bReporteM = false; //prueba

                //Se verifica si el reporte mensual se enviará
                if (objReporte.bReporteM == true)
                {
                    //Se llama al metodo
                    objResultado = objReporte.fn_GenerarReporteClienteDaimler();
                    if (objResultado.iResultado == 1)
                    {
                        //Se manda el correo
                        if (objReporte.fn_EnviarCorreoMensual(objResultado.sRuta))
                        {
                            //Se captura error
                            sResultado[0] = "111";
                            sResultado[1] = sResultado[1] + " - Ejecucion reporte mensual correcto";
                        }
                        else
                        {
                            //Se captura error
                            sResultado[0] = "222";
                            sResultado[1] = sResultado[1] + " - Error al enviar el correo de reporte mensual";
                        }
                    }
                    else
                    {
                        //Se captura error
                        sResultado[0] = "222";
                        sResultado[1] = sResultado[1] + "- Error al generar el reporte mensual";
                    }
                }
                else
                {
                    sResultado[0] = "111";
                    sResultado[1] = sResultado[1] + " - Sin Errores, No se envio el reporte mensual porque no corresponde la fecha establecida";
                }

                //objReporte.bReporteMMB = false; //prueba

                //Se verifica si el reporte mensual de Mercedes Benz se enviará
                if (objReporte.bReporteMMB == true)
                {
                    //Se instancia la clase
                    Tools objTools = new Tools();
                    objReporte.iIdReporte = 3;
                    string[] sDatos = new string[0];

                    //Se llama al metodo generico del reporteador

                    objResultado = objTools.fn_ObtenerReporte(objReporte, sDatos, "");

                    //Se obtiene resultado
                    if (objResultado.iResultado == 1)
                    {
                        //Se manda el correo
                        if (objReporte.fn_EnviarCorreoGenerico(objResultado.sRuta))
                        {
                            //Se borra archivo
                            if (objReporte.fn_EliminarArchivoReporte(objResultado.sRuta))
                            {
                                //Se captura error
                                sResultado[0] = "111";
                                sResultado[1] = sResultado[1] + " - Ejecucion reporte mensual Mercedes correcto";
                            }
                            else
                            {
                                //Se captura error
                                sResultado[0] = "222";
                                sResultado[1] = sResultado[1] + " - Error al borrar archivos de reporte mensual Mercedes";
                            }
                        }
                        else
                        {
                            //Se captura error
                            sResultado[0] = "222";
                            sResultado[1] = sResultado[1] + " - Error al enviar el correo de reporte mensual Mercedes";
                        }
                    }
                    else
                    {
                        //Se captura error
                        sResultado[0] = "222";
                        sResultado[1] = sResultado[1] + "- Error al generar el reporte mensual Mercedes";
                    }
                }
                else
                {
                    sResultado[0] = "111";
                    sResultado[1] = sResultado[1] + " - Sin Errores, No se envio el reporte mensual Mercedes porque no corresponde la fecha establecida";
                }

                //objReporte.bReporteDA = false; //prueba

                //Se verifica si el reporte diario de Anticipos se enviará
                if (objReporte.bReporteDA == true)
                {
                    //Se manda el correo
                    if (objReporte.fn_EnviarCorreoAnticipo())
                    {

                        //Se captura error
                        sResultado[0] = "111";
                        sResultado[1] = sResultado[1] + " - Ejecucion reporte Anticipos correcto";

                    }
                    else
                    {
                        //Se captura error
                        sResultado[0] = "222";
                        sResultado[1] = sResultado[1] + " - Error al enviar el correo de reporte Anticipos";
                    }
                }
                else
                {
                    sResultado[0] = "111";
                    sResultado[1] = sResultado[1] + " - Sin Errores, No se envio el reporte Anticipos porque no corresponde la fecha establecida";
                }

                //objReporte.bFacturaAutoOpV = false; //prueba

                if (objReporte.bFacturaAutoOpV == true)
                {
                    FacturaOperacionV objfactura = new FacturaOperacionV();
                    objfactura.fn_FacturaAutomatica(objfactura);
                    if (objfactura.iResutado == 1)
                    {
                        sResultado[0] = "111";
                        sResultado[1] = sResultado[1] + " - Factura automatica " + objfactura.sMensaje;
                    }
                    else
                    {
                        sResultado[0] = "222";
                        sResultado[1] = sResultado[1] + " - Factura automatica " + objfactura.sMensaje;
                    }
                }
                else
                {
                    sResultado[0] = "111";
                    sResultado[1] = sResultado[1] + " - Sin Errores, No se realizo la facturacion automatica de operaciones virtuales";
                }

                //objReporte.bEnvioEstadoCuenta = false; //prueba

                //para el envio de estado de cuentas
                if (objReporte.bEnvioEstadoCuenta == true)
                {
                    EstadoCuenta objEstadoCuenta = new EstadoCuenta();
                    objEstadoCuenta.fn_NotificarEstadoCuenta(objEstadoCuenta);
                    if (objEstadoCuenta.iResultado == 1)
                    {
                        sResultado[0] = "111";
                        sResultado[1] = sResultado[1] + " - Envio Estado de cuenta " + objEstadoCuenta.sMensaje;
                    }
                    else
                    {
                        sResultado[0] = "222";
                        sResultado[1] = sResultado[1] + " - Envio Estado de cuenta " + objEstadoCuenta.sMensaje;
                    }
                }
                else
                {
                    sResultado[0] = "111";
                    sResultado[1] = sResultado[1] + " - Sin Errores, No se realizo Envio Estado de cuenta";
                }

                //para el envio de complementos NAD a clientes
                ComplementoPago objComplementoPago = new ComplementoPago();
                objComplementoPago.fn_EnviarComplementoPagoNADCorreo(objComplementoPago);
                if (objComplementoPago.iResultado == 1)
                {
                    sResultado[0] = "111";
                    sResultado[1] = sResultado[1] + " - Envio CP NAD " + objComplementoPago.sMensaje;
                }
                else
                {
                    sResultado[0] = "222";
                    sResultado[1] = sResultado[1] + " - Envio CP NAD " + objComplementoPago.sMensaje;
                }

                //objReporte.bReporteDCPNAD = true; //prueba

                //Se verifica si el reporte diario de Complementos Pago Clientes eviados se enviará
                if (objReporte.bReporteDCPNAD == true)
                {
                    //Se instancia la clase
                    Tools objTools = new Tools();
                    objReporte.iIdReporte = 50;
                    string[] sDatos = new string[0];

                    //Se llama al metodo generico del reporteador
                    objResultado = objTools.fn_ObtenerReporte(objReporte, sDatos, "");

                    //Se obtiene resultado
                    if (objResultado.iResultado == 1)
                    {
                        //Se manda el correo
                        if (objReporte.fn_EnviarCorreoCPClientesEnviados(objResultado.sRuta))
                        {
                            //Se borra archivo
                            if (objReporte.fn_EliminarArchivoReporte(objResultado.sRuta))
                            {
                                //Se captura error
                                sResultado[0] = "111";
                                sResultado[1] = sResultado[1] + " - Ejecucion reporte diario de Complementos Pago Clientes eviados correcto";
                            }
                            else
                            {
                                //Se captura error
                                sResultado[0] = "222";
                                sResultado[1] = sResultado[1] + " - Error al borrar archivos de reporte diario de Complementos Pago Clientes eviados";
                            }
                        }
                        else
                        {
                            //Se captura error
                            sResultado[0] = "222";
                            sResultado[1] = sResultado[1] + " - Error al enviar el correo de reporte diario de Complementos Pago Clientes eviados";
                        }
                    }
                    else
                    {
                        //Se captura error
                        sResultado[0] = "222";
                        sResultado[1] = sResultado[1] + "- Error al generar el reporte diario de Complementos Pago Clientes eviados";
                    }
                }
                else
                {
                    sResultado[0] = "111";
                    sResultado[1] = sResultado[1] + " - Sin Errores, No se envio el reporte diario de Complementos Pago Clientes eviados porque no corresponde la fecha establecida";
                }

            }
            else
            {
                //Se captura error
                sResultado[0] = "222";
                sResultado[1] = "Error en el usuario y/o contraseña";
            }
        }
        catch (Exception ex)
        {
            //Se captura error
            sResultado[0] = "333";
            sResultado[1] = "Error innesperado: " + ex.Message;
        }
        return sResultado;
    }
}
