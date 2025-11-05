using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

public class TipoServicioFtp
{
    public TipoServicioFtp() {
        this.dtTipoServicioFtp = new DataTable();
        this.dtTipoServicioFtp.Columns.Add("Servicio");
        this.dtTipoServicioFtp.Columns.Add("Descripcion");
        this.dtTipoServicioFtp.Columns.Add("Iva");
        this.dtTipoServicioFtp.Columns.Add("Retencio");
        this.dtTipoServicioFtp.Columns.Add("ClaveSat");
    }

    public bool bError { get; set; }
    public string sMensaje { get; set; }
    public DataTable dtTipoServicioFtp { get; set; }

    //atributos para ftp
    public string sDireccionFtp {get;set;}	
    public string sUsuario {get;set;}	
    public string sContrasenia {get;set;}	
    public string sDirectorio {get;set;}
    public string sNombreArchivo { get; set; }	


    /// <summary>
    /// lee el archivo ftp y guarda los resultados en un datatable
    /// </summary>
    /// <param name="objTipoServicioFtp"></param>
    public void fn_ObtenerTipoServiciosFTP(TipoServicioFtp objTipoServicioFtp)
    {
        try
        {
            //instancia clase conexion
            Conexion objConexion = new Conexion();
            string[] arrAtributos = new string[] { "sDireccionFtp", "sUsuario", "sContrasenia", "sDirectorio", "sNombreArchivo" };
            string consulta = "select t_cf.direccionFtp sDireccionFtp, t_cf.usuario sUsuario, t_cf.contrasenia sContrasenia," +
                              " t_df.directorio sDirectorio, t_df.nombreArchivo sNombreArchivo from tCredencialesFtp t_cf join tDirectorioFtp t_df" +
                              " on t_cf.idCredencialesFtp = t_df.idCredencialesFtp"+
                              " where t_df.nombreFTP = 'tipoServicio'";
            objConexion.ejecutaRecuperaObjeto<TipoServicioFtp>(consulta, arrAtributos, objTipoServicioFtp);

            //ruta del archivo ftp
            FtpWebRequest dirFtp = ((FtpWebRequest)FtpWebRequest.Create("ftp://" + objTipoServicioFtp.sDireccionFtp + "/"+ objTipoServicioFtp.sDirectorio +"/"+ objTipoServicioFtp.sNombreArchivo +""));
            // Los datos del usuario (credenciales)
            NetworkCredential cr = new NetworkCredential("" + objTipoServicioFtp.sUsuario + "", ""+ objTipoServicioFtp.sContrasenia +"");
            dirFtp.Credentials = cr;
            // El comando a ejecutar usando la enumeración de WebRequestMethods.Ftp
            dirFtp.Method = WebRequestMethods.Ftp.DownloadFile;
            // Obtener el resultado del comando
            StreamReader reader = new StreamReader(dirFtp.GetResponse().GetResponseStream());
            // Leer el stream
            //quitamos el encabezado
            reader.ReadLine();
            //se guardan los tipos de servicio en un arreglo
            string sRes = reader.ReadToEnd();
            string[] arrTipoServicios = sRes.Split('\n');
            //se recorren los tipo de servicio
            foreach (string sLineaTipoServicios in arrTipoServicios)
            {
                string[] arrServicio = sLineaTipoServicios.Split('|');
                objTipoServicioFtp.dtTipoServicioFtp.Rows.Add(arrServicio[0], "",arrServicio[1], arrServicio[2], arrServicio[3].Replace("\r",""));
            }
            //se cierra el stream
            reader.Close();

            //Retorna mensaje de lectura correcta
            objTipoServicioFtp.bError = true;
            objTipoServicioFtp.sMensaje = "Lectura de archivo ftp correcta.";
        }
        catch (Exception ex)
        {
            //retorna mensaje de excepción
            objTipoServicioFtp.bError = false;
            objTipoServicioFtp.sMensaje = "Error: error al leer el archivo ftp: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// guarda tipo servicios
    /// </summary>
    /// <param name="objTipoServicioFtp"></param>
    public void fn_GuardarTipoServiciosFTP(TipoServicioFtp objTipoServicioFtp)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = "";//objConexion.ejecutaCargaMasiva("@tTipoServicio", "pa_GuardarTipoServiciosWs", objTipoServicioFtp.dtTipoServicioFtp);

        if (sRes == "1")
        {
            //Se retorna el mensaje de éxito
            objTipoServicioFtp.bError = true;
            objTipoServicioFtp.sMensaje = "Tipo de servicios guardado con éxito.";
        }
        else {
            //Se retorna el mensaje de éxito
            objTipoServicioFtp.bError = false;
            objTipoServicioFtp.sMensaje = "Error: error en base de datos " + sRes;
        }
    }

    public void fn_GuardarTipoServiciosBD(TipoServicioFtp objTipoServicioFtp)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarTipoServiciosBd", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objTipoServicioFtp.bError = true;
                    objTipoServicioFtp.sMensaje = "Tipo de servicios guardado con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objTipoServicioFtp.bError = false;
                    objTipoServicioFtp.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objTipoServicioFtp.bError = false;
                objTipoServicioFtp.sMensaje = ex.Message.ToString();
            }
        }
    }
}
