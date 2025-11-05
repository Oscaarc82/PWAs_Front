using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;

/// <summary>
/// Descripción breve de ws_tipo_servicio
/// </summary>
[WebService(Namespace = "http://microsoft.com/webservices/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
// [System.Web.Script.Services.ScriptService]
public class ws_tipo_servicio : System.Web.Services.WebService {

    public ws_tipo_servicio () {

        //Elimine la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }

    /// <summary>
    /// web services para obtener los tipos de servicio
    /// del archivo depositado por sun system en el servidor ftp
    /// </summary>
    /// <param name="usuarioWs"></param>
    /// <returns></returns>
    [WebMethod]
    public Respuesta fn_ObtenerTipoServiciosFtp(UsuarioWs usuarioWs)
    {
        //Instancia la clase de respuesta
        Respuesta objRespuesta = new Respuesta();
        try{
            //valida credenciales
            if (usuarioWs.fn_ValidarUsuarioContrasenia(usuarioWs))
            {
                //instancia clase que lee el archivo ftp
                TipoServicioFtp objTipoServicioFtp = new TipoServicioFtp();
                //lee archivo ftp
                objTipoServicioFtp.fn_ObtenerTipoServiciosFTP(objTipoServicioFtp);
                //verifica lectura correcta
                if (objTipoServicioFtp.bError)
                {
                    //guarda tipo de servicio
                    objTipoServicioFtp.fn_GuardarTipoServiciosFTP(objTipoServicioFtp);
                    //respuesta de guardar en base de datos
                    objRespuesta.bError = objTipoServicioFtp.bError;
                    objRespuesta.sMensaje = objTipoServicioFtp.sMensaje;
                }
                else {
                    //se manda error de lectura de archivo ftp
                    objRespuesta.bError = false;
                    objRespuesta.sMensaje = objTipoServicioFtp.sMensaje;
                }
            }
            else {
                //Se manda error de contraseñas
                objRespuesta.bError = false;
                objRespuesta.sMensaje = "Error: Contraseñas incorrectas.";
            }
        }catch(Exception ex){
            //se manda error de excepcion
            objRespuesta.bError = false;
            objRespuesta.sMensaje = "Error: error al leer el archivo. "+ex.Message.ToString();
        }
        //envia correo de alerta
        fn_EnvioCorreoServicio(objRespuesta, "Carga por ftp. ");


        return objRespuesta;
    }

    /// <summary>
    /// Método para cargar los tipos de servicio desde base de datos
    /// </summary>
    /// <param name="usuarioWs"></param>
    /// <returns></returns>
    [WebMethod]
    public Respuesta fn_ObtenerTipoServiciosBD(UsuarioWs usuarioWs)
    {
        //Instancia la clase de respuesta
        Respuesta objRespuesta = new Respuesta();
        try
        {
            //valida credenciales
            if (usuarioWs.fn_ValidarUsuarioContrasenia(usuarioWs))
            {
                //instancia clase que lee el archivo ftp
                TipoServicioFtp objTipoServicioFtp = new TipoServicioFtp();
                //guarda tipo de servicio
                objTipoServicioFtp.fn_GuardarTipoServiciosBD(objTipoServicioFtp);
                //respuesta de guardar en base de datos
                objRespuesta.bError = objTipoServicioFtp.bError;
                objRespuesta.sMensaje = objTipoServicioFtp.sMensaje;
            }
            else
            {
                //Se manda error de contraseñas
                objRespuesta.bError = false;
                objRespuesta.sMensaje = "Error: Contraseñas incorrectas.";
            }
        }
        catch (Exception ex)
        {
            //se manda error de excepcion
            objRespuesta.bError = false;
            objRespuesta.sMensaje = "Error: error en base de datos. " + ex.Message.ToString();
        }
        //envia correo de alerta
        fn_EnvioCorreoServicio(objRespuesta, "Carga por BD. ");

        return objRespuesta;
    }

    /// <summary>
    /// metodo para enviar correo
    /// </summary>
    /// <param name="objTipoServicioRespuesta"></param>
    /// <param name="tipoCarga"></param>
    public void fn_EnvioCorreoServicio(Respuesta objRespuesta, string tipoCarga)
    {
        try
        {
            //conexion
            Conexion objConexion = new Conexion();
            //consulta de usuarios admin
            string sQuery = "select isnull(STUFF("+
                            " (SELECT CAST(';' AS varchar(MAX)) +  correoElectronico"+
                            " FROM v_ListaCorreoUsuarioAdmin"+
                            " ORDER BY correoElectronico"+
                            " FOR XML PATH('')"+
                            " ), 1, 1, ''),'') as correoElectronico";
            string toEmail = objConexion.ejecutarConsultaRegistroSimple(sQuery)[1];
            //inicia clase email
            Email objEmail = new Email("Tipo Servicio");
            objEmail.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.High);

            //agrega destinos
            objEmail._AddTo(toEmail);
            //agrega cuerpo del correo
            objEmail._AddBody(tipoCarga + objRespuesta.sMensaje.ToString() + " - " + DateTime.Now.ToString());
            //envia email
            objEmail.sendMail();
        }
        catch (Exception ex) {        
        }
    }
}
