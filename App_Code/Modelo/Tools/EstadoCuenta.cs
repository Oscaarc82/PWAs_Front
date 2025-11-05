using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;

/// <summary>
/// Descripción breve de EstadoCuenta
/// </summary>
public class EstadoCuenta
{
    public int iIdConfiguracion { set; get; }
    public bool bNotificacion { set; get; }
    public int idCliente { set; get; }
    public string sClave { set; get; }
    public string sEnlace { set; get; }
    public int iResultado { set; get; }
    public string sMensaje { set; get; }
    public string sBody { set; get; }
    public string sAsunto { set; get; }
    public string sltCorreos{ set; get; }
    


    public EstadoCuenta()
    {
     
    }
    public void fn_NotificarEstadoCuenta(EstadoCuenta objEstadoCuenta)
    {
        List<EstadoCuenta> lstEstadoCuenta = new List<EstadoCuenta>();
        lstEstadoCuenta = fn_ConsultarPaNotificar(objEstadoCuenta);
        Conexion objConexion = new Conexion();

        foreach (EstadoCuenta objEstado in lstEstadoCuenta)
        {
            try
            {
                objEstado.sClave = fn_GenerarClave();
                objEstado.fn_GuardarConfiNotificacion(objEstado);
                if (objEstado.iResultado == 1 && objEstado.iIdConfiguracion!=0)
                {
                    //se crea el objeto para los correos
                    Email objCorreo = new Email("Envio_Estado_Cuenta");
                    Security objSecId = new Security(objEstado.iIdConfiguracion.ToString());
                    Security objSecClave = new Security(objEstado.sClave);

                    //Generamos el SP
                    string sRes = objConexion.generarSP("pa_ConsultarCorreoNotificacionClienteEstadoCuenta", 20);
                    //Creamos arreglo para guardar resultado del store
                    string[] arrAtributos = { "sAsunto", "sltCorreos", "sBody", "sEnlace" };
                    //Si el procedimiento se generó correctamente
                    if (sRes == "1")
                    {
                        objConexion.agregarParametroSP("@idCliente", System.Data.SqlDbType.Int, objEstado.idCliente.ToString());
                        // se obtiene la lista de tarifas
                        sRes = objConexion.ejecutarProcRecuperarObjeto(arrAtributos, objEstado);
                    }
                    if (sRes == "1")
                    {

                        //agregamos el asunto del correo
                        objCorreo.sAsunto = objEstado.sAsunto;

                        // se consultan los correos
                        objCorreo.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.Normal);
                        
                        //Se agrega el destino
                        objCorreo._AddCC(objEstado.sltCorreos);
                        objEstado.sEnlace += "?sId=" + objSecId.Encriptar() + "&iItem=" + objSecClave.Encriptar();
                        objEstado.sBody = @"<br></br><p style='font-size:11pt;font-family:Calibri,sans-serif;margin:0;'>
                                    <span style='color:#00337F;font-size:14pt;font-family:Century Gothic,sans-serif;'>" + objEstado.sBody + @"</span></p>
                                 <br></br><br></br>
                                 <p style='font-size:14pt;font-family:Calibri,sans-serif;margin:0;'>
                                    <span style='color:#00337F;'><a href='" + objEstado.sEnlace + @"' target='_blank' rel='noopener noreferrer' data-auth='NotApplicable' data-linkindex='0'>
                                    <b><span lang='es' style='color:#8CC63E;font-size:14pt;font-family:Century Gothic,sans-serif;'>CONSULTAR ESTADO DE CUENTA</span></b></a>
                                    </span>
                                  </p>
                                 <br></br><br></br>";
                        objEstado.sBody += @"<div>
                    <p style='font-size:11pt;font-family:Calibri,sans-serif;margin:0;line-height:11.0pt;'><b><span lang='es' style='color:#1F497D;font-size:9pt;font-family:Century Gothic,sans-serif;'>NAD Global</span></b><b><span lang='es' style='color:#7BBD2F;font-size:9pt;font-family:Century Gothic,sans-serif;'></span></b></p>
                    <p style='font-size:11pt;font-family:Calibri,sans-serif;margin:0;line-height:11.0pt;'><span lang='es' style='color:#1F497D;font-family:Century Gothic,sans-serif;'>_____________________________________</span><span lang='es' style='color:#00337F;font-size:10.5pt;font-family:Century Gothic,sans-serif;'></span></p>
                    <p style='font-size:11pt;font-family:Calibri,sans-serif;margin:0;line-height:11.0pt;'><span lang='es' style='color:#00337F;font-size:10.5pt;font-family:Century Gothic,sans-serif;'>&nbsp;</span></p>
                    <p style='font-size:11pt;font-family:Calibri,sans-serif;margin:0;line-height:11.0pt;'><b><span lang='es' style='color:#1F497D;font-size:9pt;font-family:Century Gothic,sans-serif;'>Teléfono:</span></b><span lang='es' style='color:#1F497D;font-size:9pt;font-family:Century Gothic,sans-serif;'>&nbsp;+52 (442) 248 26 24&nbsp;</span><span lang='es' style='color:black;font-size:10.5pt;font-family:Century Gothic,sans-serif;'></span></p>
                    <p style='font-size:11pt;font-family:Calibri,sans-serif;margin:0;line-height:11.0pt;'><span lang='es' style='color:#063C7E;font-size:9pt;font-family:Century Gothic,sans-serif;'>Av. Sierra de&nbsp;Zimapán No. 4 Int. 22&nbsp;Col. Villas del Sol. Querétaro, México.</span><span lang='es' style='color:black;font-size:10.5pt;font-family:Century Gothic,sans-serif;'></span></p>
                    <p style='font-size:11pt;font-family:Calibri,sans-serif;margin:0;line-height:11.0pt;'><span lang='es' style='color:black;font-size:10.5pt;font-family:Century Gothic,sans-serif;'>&nbsp;</span></p>
                    <p style='font-size:11pt;font-family:Calibri,sans-serif;margin:0;line-height:11.0pt;'><b><span lang='es' style='color:#1F497D;font-size:9pt;font-family:Century Gothic,sans-serif;'>Certificaciones: ISO 9001, NMX-R-026.</span></b><span lang='es' style='color:black;font-size:10.5pt;font-family:Century Gothic,sans-serif;'></span></p>
                    <p style='font-size:11pt;font-family:Calibri,sans-serif;margin:0;'><span style='color:#00337F;'><a href='http://www.nadglobal.com/' target='_blank' rel='noopener noreferrer' data-auth='NotApplicable' data-linkindex='0'><b><span lang='es' style='color:#8CC63E;font-size:9pt;font-family:Century Gothic,sans-serif;'>www.nadglobal.com</span></b></a></span><b><span lang='es' style='color:#00337F;font-size:10.5pt;font-family:Century Gothic,sans-serif;'></span></b></p>
                    <p style='font-size:11pt;font-family:Calibri,sans-serif;margin:0;'><b><span lang='es' style='color:#7BBD2F;font-size:7.5pt;font-family:Century Gothic,sans-serif;'>&nbsp;</span></b></p>
                    <p style='font-size:11pt;font-family:Calibri,sans-serif;margin:0;'><b><span lang='es' style='color:#7BBD2F;font-size:7.5pt;font-family:Century Gothic,sans-serif;'>Antes de imprimir este correo por favor comprueba que es necesario hacerlo. Cuida el medio ambiente.</span></b><b><span lang='es' style='color:#7BBD2F;font-size:10.5pt;font-family:Century Gothic,sans-serif;'>&nbsp;&nbsp;</span></b><span lang='es' style='color:#00337E;font-size:12pt;font-family:Century Gothic,sans-serif;'></span></p>
                    <p style='font-size:11pt;font-family:Calibri,sans-serif;text-align:justify;margin:0;'><span lang='es' style='color:black;font-size:8pt;font-family:Century Gothic,sans-serif;'>&nbsp;</span></p>
                    <p style='font-size:11pt;font-family:Calibri,sans-serif;margin:0;'><b><span lang='es' style='color:#00337F;font-size:8pt;font-family:Century Gothic,sans-serif;letter-spacing:1.0pt;'>“AVISO DE CONFIDENCIALIDAD.</span></b><span lang='es' style='color:#00337F;font-size:8pt;font-family:Century Gothic,sans-serif;letter-spacing:1.0pt;'>&nbsp;Este mensaje, incluyendo cualquier archivo adjunto, puede contener información que es confidencial y legalmente protegida, estando destinada solo para el uso exclusivo de la persona nombrada como destinatario. Si recibe este mensaje por error favor de notificarlo inmediatamente al remitente y eliminarlo de su computadora, quedando estrictamente prohibido cualquier revisión, difusión, distribución o copia de este mensaje o de sus anexos. El criterio y asesoría dada con este mensaje en seguimiento a cualquier consulta recibida por este medio, reflejan el punto de vista particular de quien lo emite y pudiera ser diverso a los criterios o a la interpretación de las autoridades fiscales, por lo que los mismos no podrán interpretarse en sentido contrario, hasta en tanto no sean validados y entregados formalmente por el área legal de NAD.</span><span lang='es' style='color:black;font-size:8pt;font-family:Century Gothic,sans-serif;'></span></p>
                    <p style='font-size:11pt;font-family:Calibri,sans-serif;text-align:justify;margin:0;'><b><span lang='es' style='color:#00337F;font-size:8pt;font-family:Century Gothic,sans-serif;letter-spacing:1.0pt;'>AVISO DE PRIVACIDAD CORTO.</span></b><span lang='es' style='color:#00337F;font-size:8pt;font-family:Century Gothic,sans-serif;letter-spacing:1.0pt;'>&nbsp;NAD Global, S.A. de C.V., empresa formalmente establecida al amparo de las leyes mexicanas, con domicilio social y para recibir notificaciones o solicitudes el ubicado en calle Sinaloa No. 14, Col. Peñón de los Baños, Delegación Venustiano Carranza, C.P. 15520, México, Distrito Federal; como responsable del tratamiento de sus datos personales, hace de su conocimiento que la información personal obtenida es tratada de manera protegida y de acuerdo a las finalidades que han sido consentidas expresa o tácitamente; las finalidades principales del tratamiento son las referidas al cumplimiento de las obligaciones derivadas de nuestra relación, que pueden ser comerciales, mercantiles, técnicas o jurídicas. Conozca nuestro Aviso de Privacidad en su versión completa ingresando a&nbsp;</span><span style='color:#00337F;font-size:8pt;'><a href='http://www.nadglobal.com/privacidad-clientes.html' target='_blank' rel='noopener noreferrer' data-auth='NotApplicable' data-linkindex='1'><span lang='es' style='color:#00337F;font-family:Century Gothic,sans-serif;'>Aviso de privacidad clientes - NAD Global</span></a></span><span lang='es' style='color:#00337F;font-size:8pt;font-family:Century Gothic,sans-serif;'>&nbsp;<span style='letter-spacing:1.0pt;'>o envié un correo electrónico a&nbsp;</span></span><span style='color:#00337F;font-size:8pt;'><a href='mailto:avisodeprivacidad@nadglobal.com' data-linkindex='2'><span lang='es' style='color:#00337F;font-family:Century Gothic,sans-serif;letter-spacing:1.0pt;'>avisodeprivacidad@nadglobal.com</span></a></span><span lang='es' style='color:#00337F;font-size:8pt;font-family:Century Gothic,sans-serif;letter-spacing:1.0pt;'>&nbsp;y se lo haremos llegar.<b>”&nbsp;</b></span><span lang='es' style='color:#00337E;font-size:8pt;font-family:Century Gothic,sans-serif;'></span></p>
                    </div>";
                        //Se agrega el mensaje
                        objCorreo._AddBody(objEstado.sBody);
                        //Se adjunta el archivo
                        string sRespuesta = objCorreo.sendMail();
                        //si se envio el correo se cambian los estatus del log de las facturas
                        if (sRespuesta == "1")
                        {
                            fn_ActualiarConfiguracionEstadoCuenta(objEstado);
                        }
                        else
                        {
                            //se guarda el log
                            objEstado.sMensaje = sRespuesta;
                            fn_logConfiguracionEstadoCuenta(objEstado, 2);
                        }
                    }
                    else
                    {
                        //se guarda el log
                        objEstado.sMensaje = sRes;
                        fn_logConfiguracionEstadoCuenta(objEstado, 2);
                    }
                }
                else
                {
                    //se guarda el log
                    objEstado.sMensaje +=(" idcliente "+objEstado.idCliente+". idConf "+objEstado.iIdConfiguracion);
                    fn_logConfiguracionEstadoCuenta(objEstado,2);
                }

            }catch(Exception ex) 
            {
                objEstado.iResultado = 0;
                objEstado.sMensaje = "Error inesperado: " + ex.Message;
            }
        }

    }
    public List<EstadoCuenta> fn_ConsultarPaNotificar(EstadoCuenta objEstadoCuenta)
    {
        
        Conexion_Reporteador objConexion = new Conexion_Reporteador ();
        List<EstadoCuenta> lstEstadoCuenta = new List<EstadoCuenta>();
        try
        {
            //Generamos el SP
            string sRes = objConexion.generarSP("pa_ConsultarNotificacionEstadoCuenta", 20);
            //Creamos arreglo para guardar resultado del store
            string[] arrAtributos = { "idCliente" };
            //Si el procedimiento se generó correctamente
            if (sRes == "1")
            {
                objConexion.agregarParametroSP("@iTipo", System.Data.SqlDbType.Int, "2");
                // se obtiene la lista
                sRes = objConexion.ejecutaProcRecuperaObjetoLista<EstadoCuenta>(arrAtributos, lstEstadoCuenta);
            }
        }
        catch(Exception ex)
        {
            objEstadoCuenta.iResultado = 0;
            objEstadoCuenta.sMensaje = "Error inesperado: " + ex.Message;
        }
        return lstEstadoCuenta;
    }
    public string fn_GenerarClave()
    {

        string letras = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string signos = "#%.-_!&$*";

        Random random = new Random();
        int longitud = random.Next(20, 26);
        StringBuilder claveBuilder = new StringBuilder();

            // Agregar al menos 5 caracteres especiales
            for (int i = 0; i < 5; i++)
            {
                char signo = signos[random.Next(signos.Length)];
                claveBuilder.Insert(random.Next(claveBuilder.Length + 1), signo);
            }

            // Agregar el resto de los caracteres
            for (int i = claveBuilder.Length; i < longitud; i++)
            {
                char caracter = (i % 2 == 0) ? letras[random.Next(letras.Length)] : signos[random.Next(signos.Length)];
                claveBuilder.Insert(random.Next(claveBuilder.Length + 1), caracter);
            }
       
        return claveBuilder.ToString();
    }
    public void fn_GuardarConfiNotificacion(EstadoCuenta objEstadoCuenta)
    {
        Conexion_Reporteador objConexion = new Conexion_Reporteador();
        List<EstadoCuenta> lstEstadoCuenta = new List<EstadoCuenta>();
        try
        {
            //Generamos el SP
            string sRes = objConexion.generarSP("pa_GuardarConfEnvioCuentas", 0);
            //Creamos arreglo para guardar resultado del store
            string[] arrAtributos = { "iIdConfiguracion" };
            //Si el procedimiento se generó correctamente
            if (sRes == "1")
            {
                objConexion.agregarParametroSP("@sClave", System.Data.SqlDbType.VarChar, objEstadoCuenta.sClave.ToString());
                objConexion.agregarParametroSP("@idCliente", System.Data.SqlDbType.Int, objEstadoCuenta.idCliente.ToString());
                // se obtiene la lista de tarifas
                sRes = objConexion.ejecutarProcRecuperarObjeto(arrAtributos, objEstadoCuenta);
            }
            if (sRes == "1")
            {
                objEstadoCuenta.iResultado = 1;
                objEstadoCuenta.sMensaje = "Se registro";
            }
            else
            {
                objEstadoCuenta.iResultado = 0;
                objEstadoCuenta.sMensaje = "Error inesperado: " + sRes;
            }
        }
        catch(Exception ex)
        {
            objEstadoCuenta.iResultado = 0;
            objEstadoCuenta.sMensaje = "Error inesperado: " + ex.Message;

        }
    }
    public void fn_ActualiarConfiguracionEstadoCuenta(EstadoCuenta objEstadoCuenta)
    {
        Conexion_Reporteador objConexion = new Conexion_Reporteador();
        List<EstadoCuenta> lstEstadoCuenta = new List<EstadoCuenta>();
        try
        {

            //Generamos el SP
            string sRes = objConexion.generarSP("pa_ActualizarConiguracionEstadoCuenta", 0);
            //Si el procedimiento se generó correctamente
            if (sRes == "1")
            {
                //se agregan parametros
                objConexion.agregarParametroSP("@iIdConfiguracion", System.Data.SqlDbType.Int, objEstadoCuenta.iIdConfiguracion.ToString());
                objConexion.agregarParametroSP("@urlEnlace", System.Data.SqlDbType.VarChar, objEstadoCuenta.sEnlace);
                // se ejecuta el procedimiento
                sRes = objConexion.ejecutarProc();
            }
        }catch(Exception ex)
        {
            objEstadoCuenta.iResultado = 0;
            objEstadoCuenta.sMensaje = "Error inesperado: " + ex.Message;

        }

    }
    public void fn_logConfiguracionEstadoCuenta(EstadoCuenta objCuenta, int iEstatus)
    {
        try
        {
            //se instanacia las clases para su uso
            Conexion_Reporteador objConexionRep = new Conexion_Reporteador();

            //se inica el procediemiento
            string sRes = objConexionRep.generarSP("pa_GuardarLogEstadoCuenta", 0);
            //se valida que inicio
            if (sRes == "1")
            {
                //se agrgan los parametros
                objConexionRep.agregarParametroSP("@idConfiguracion", System.Data.SqlDbType.Int, objCuenta.iIdConfiguracion.ToString());
                objConexionRep.agregarParametroSP("@iEstatus", System.Data.SqlDbType.Int, iEstatus.ToString());
                objConexionRep.agregarParametroSP("@sObservacion", System.Data.SqlDbType.VarChar, objCuenta.sMensaje);

            }
            //se consulta y regresa los valores especificos del arrglo
            sRes = objConexionRep.ejecutarProc();
            if (sRes == "1")
            {
                objCuenta.iResultado = 1;
                objCuenta.sMensaje = "Se guardo conexito";
            }
            else
            {
                objCuenta.iResultado = 0;
                objCuenta.sMensaje = "Error en el log :" + sRes;
            }
        }
        catch (Exception ex)
        {
            objCuenta.iResultado = 0;
            objCuenta.sMensaje = "Error inesperado en el log :" + ex.Message;
        }
    }
}