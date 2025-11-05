using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net.Mail;
using System.Net;

/// <summary>
/// Descripción breve de Email
/// </summary>
public class Email
{
    public String sAsunto { get; set; }
    public String sCorreoPerfil { get; set; } //--variable que recupera el correo que se utilizara para mandar el correo
    public String sNombrePerfil { get; set; } //--variable que recupera el nombre del perfil que se mostrara en el nombre del correo
    public String sUsuarioPerfil { get; set; } //--variable que recupera el password del correo
    public String sPassPerfil { get; set; } //--variable que recupera el password del correo
    public String sHostPerfil { get; set; } //--variable que recupera el servidor de correo saliente
    public String iPuertoPerfil { get; set; } //--variable que recupera el numero de puerto por el cual sale el correo
    public bool bSslPerfil { get; set; } //--variable que recupera si aplica conexion ssl
    public String sBody { get; set; }
    public String sltCorreos { get; set; }


    Conexion con;
    MailMessage _Correo;
    SmtpClient _Smtp;
    /// <summary>
    /// constructor
    /// </summary>
    /// <param name="html">es html: true/false</param>
    /// <param name="prioridad">prioridad, ej: System.Net.Mail.MailPriority.High/Low/Normal</param>
    /// <param name="tipoAlerta">tipo alerta configurada en base de datos</param>
    public Email(String tipoAlerta){

        con = new Conexion();
        //obtiene el perfil del correo
        string[] arrAtr = new string[] { "sAsunto", "sUsuarioPerfil", "sPassPerfil", "sHostPerfil",
                                         "iPuertoPerfil", "bSslPerfil", "sCorreoPerfil", "sNombrePerfil"};
        string sQuery = "select t_ca.asunto sAsunto,t_cp.usuario sUsuarioPerfil,"+
                        " dbo.fn_DecodeB64(t_cp.contrasenia) sPassPerfil,t_cp.servidorSalida sHostPerfil,"+
                        " convert(varchar,t_cp.puertoSalida) iPuertoPerfil, enableSsl bSslPerfil,"+
                        " t_cp.correo sCorreoPerfil,t_ca.nombreAlerta sNombrePerfil"+
                        " from tCorreoAlerta t_ca"+
                        " join tCorreoPerfil t_cp on t_ca.idPerfilCorreo = t_cp.idPerfilCorreo"+
                        " where t_ca.nombreAlerta = '" + tipoAlerta + "'";
        con.ejecutaRecuperaObjeto<Email>(sQuery, arrAtr, this);
    }

    /// <summary>
    /// Método que establece la configuración del correo
    /// </summary>
    /// <param name="html"></param>
    /// <param name="prioridad"></param>
    /// <param name="?"></param>
    public void fn_IniciarConfiguracionCorreo(bool html,MailPriority prioridad) {
        //instancia a objeto Correo
        _Correo = new MailMessage();
        _Correo.IsBodyHtml = html;
        _Correo.Priority = prioridad;
        _Correo.Subject = this.sAsunto;
        //pasa parametros de salida del correo
        recuperaInfoCorreo();
    }
    /// <summary>
    /// Método para ingresar lista destinos de correos separados por ;
    /// </summary>
    /// <param name="destinos"></param>
    public void _AddTo(String destinos)
    {
        ///se recupera lista de correos en arreglo
        string[] correos = destinos.Split(';');
        //--si es mayor se recorreo el arreglo
        if (correos.Length > 0)
        {
            ///se recorre lista de correos para agregar el correo
            for (int i = 0; i < correos.Length; i++)
            {
                _Correo.To.Add(new MailAddress(correos[i].ToString()));
            }
        }
        
    }

    /// <summary>
    /// Método para ingresar destinos en copia separados por ;
    /// </summary>
    /// <param name="destinos"></param>
    public void _AddCC(String destinos)
    {
        ///se recupera lista de correos en arreglo
        string[] correos = destinos.Split(';');
        //--si es mayor se recorreo el arreglo
        if (correos.Length > 0)
        {
            ///se recorre lista de correos para agregar el correo
            for (int i = 0; i < correos.Length; i++)
            {
                _Correo.CC.Add(new MailAddress(correos[i].ToString()));
            }
        }
    }

    /// <summary>
    /// Método para ingresar destinos con Copia Oculta separados por ;
    /// </summary>
    /// <param name="destinos"></param>
    public void _AddBCC(String destinos)
    {
        ///se recupera lista de correos en arreglo
        string[] correos = destinos.Split(';');
        //--si es mayor se recorreo el arreglo
        if (correos.Length > 0)
        {
            ///se recorre lista de correos para agregar el correo
            for (int i = 0; i < correos.Length; i++)
            {
                _Correo.Bcc.Add(new MailAddress(correos[i].ToString()));
            }
        }
    }

    /// <summary>
    /// Método para ingresar el cuerpo del correo
    /// </summary>
    /// <param name="cuerpoCorreo"></param>
    public void _AddBody(String cuerpoCorreo)
    {
        _Correo.Body = cuerpoCorreo;
    }

    /// <summary>
    /// Método agregar adjunto
    /// </summary>
    /// <param name="adjunto"></param>
    public void _AddAttachment(String adjunto)
    {
        Attachment att = new Attachment(adjunto);
        _Correo.Attachments.Add(att);
    }

    /// <summary>
    /// Método para hacer el envio del correo
    /// </summary>
    /// <returns></returns>
    public string sendMail() { 
        try{
            
            _Smtp.Send(_Correo);
            _Correo.Dispose();
            _Smtp.Dispose();
            return "1";
        }
        catch (Exception ex)
        {
            return "Error enviando correo electrónico: " + ex.Message;
        }   
    }


    /// <summary>
    /// recupera informacion del correo
    /// </summary>
    private void recuperaInfoCorreo()
    {
        //correo del remitente
        _Correo.From = new MailAddress(this.sCorreoPerfil,this.sNombrePerfil);
        //configuración del smtp
        _Smtp = new SmtpClient();
        _Smtp.Credentials = new NetworkCredential(this.sUsuarioPerfil, sPassPerfil);
        _Smtp.Host = this.sHostPerfil;
        _Smtp.Port = int.Parse(this.iPuertoPerfil);
        _Smtp.EnableSsl = this.bSslPerfil;
    }
        
    /// <summary>
    /// Método para cerrar el correo en caso de error
    /// </summary>
    public void cerrarCorreo()
    {
        _Correo.Dispose();
        _Smtp.Dispose();
    }

    public void _AddFooterBody()
    {
        _Correo.Body += @"<div>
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
    }
}