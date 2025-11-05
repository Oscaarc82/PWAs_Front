using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

public class ServicioFtp
{
    public string sTipoFtp { get; set; }
    public string sUsuario { get; set; }
    public string sPassword { get; set; }
    public string sServidorFtp { get; set; }
    public string sCarpetaFtp { get; set; }
    public bool bError { get; set; }
    public string sMensaje { get; set; }

    private bool bContingencia { get; set; }

    /// <summary>
    /// Constructor de la clase
    /// </summary>
    /// <param name="sTipoFtp"></param>
    public ServicioFtp(string sTipoFtp)
    {
        this.sTipoFtp = sTipoFtp;
        this.bContingencia = true;
    }


    /// <summary>
    /// Método para mover un archivo a un servidor ftp
    /// </summary>
    /// <param name="objServicioFtp"></param>
    /// <param name="objArchivoFactura"></param>
    /// <param name="rutaProyecto"></param>
    public void fn_MoverArchivoAFtp(ServicioFtp objServicioFtp, ArchivoFactura objArchivoFactura, string rutaProyecto)
    {
        try
        {
            //variable para controlar los errores
            int iError = 0;
            if (!String.IsNullOrEmpty(objArchivoFactura.sNomArchivoXml))
            {
                //método para mover el archivo xml
                fn_ValidaArchivoFtp(objServicioFtp, rutaProyecto, objArchivoFactura.sCarpeta, objArchivoFactura.sNomArchivoXml);
                //valida si hay error en la carga del xml
                if (objServicioFtp.bError)
                {
                    //error al cargar el archivo xml
                    iError = 1;
                }
            }

            if (!String.IsNullOrEmpty(objArchivoFactura.sNomArchivoPdf))
            {
                //método para mover el archivo pdf
                fn_ValidaArchivoFtp(objServicioFtp, rutaProyecto, objArchivoFactura.sCarpeta, objArchivoFactura.sNomArchivoPdf);
                if (objServicioFtp.bError)
                {
                    //error al cargar el archivo pdf
                    iError = 2;
                }
            }
            //manda mensajes 
            objServicioFtp.bError = (iError == 0 ? false : true);
            objServicioFtp.sMensaje = (iError == 0 ? "Archivos transferidos con éxito al servidor ftp" : "Error al transferir los archivos al servidor ftp");

            //Eliminar carpeta que contiene las facturas
            //if (System.IO.Directory.Exists(rutaProyecto + objArchivoFactura.sCarpeta))
            //    System.IO.Directory.Delete(rutaProyecto + objArchivoFactura.sCarpeta, true);

        }
        catch (Exception ex)
        {
            objServicioFtp.bError = true;
            objServicioFtp.sMensaje = ex.Message.ToString();
            System.ArgumentException argEx = new System.ArgumentException("Excepcion al transferir el archivo al servidor FTP", "", ex);
            //Se Instancia la clase
            Conexion objConexion = new Conexion();
            //Se crea la consulta
            string sQueryError = "insert into tErrorCargafactura (factura,error,fecha) values('" + objArchivoFactura.sNomArchivoPdf + "','" + ex.ToString() + "','" + DateTime.Now.ToString() + "')";
            //Se obtiene el resultado
            objConexion.ejecutarComando(sQueryError);
            throw argEx;
        }
    }

    /// <summary>
    /// Método para mover un archivo a un servidor ftp
    /// </summary>
    /// <param name="objServicioFtp"></param>
    /// <param name="objArchivoFactura"></param>
    /// <param name="rutaProyecto"></param>
    public void fn_MoverArchivoAFtpPDFSolicitud(ServicioFtp objServicioFtp, ArchivoFactura objArchivoFactura, string rutaProyecto)
    {
        try
        {
            //variable para controlar los errores
            int iError = 0;

            //método para mover el archivo pdf
            fn_ValidaArchivoFtp(objServicioFtp, rutaProyecto, objArchivoFactura.sCarpeta, objArchivoFactura.sNomArchivoPdf);
            if (objServicioFtp.bError)
            {
                //error al cargar el archivo pdf
                iError = 2;
            }

            //manda mensajes 
            objServicioFtp.bError = (iError == 0 ? false : true);
            objServicioFtp.sMensaje = (iError == 0 ? "Archivos transferidos con éxito al servidor ftp" : "Error al transferir los archivos al servidor ftp");

            //Eliminar carpeta que contiene las facturas
            if (System.IO.Directory.Exists(rutaProyecto + objArchivoFactura.sCarpeta))
                System.IO.Directory.Delete(rutaProyecto + objArchivoFactura.sCarpeta, true);

        }
        catch (Exception ex)
        {
            objServicioFtp.bError = true;
            objServicioFtp.sMensaje = ex.Message.ToString();
            System.ArgumentException argEx = new System.ArgumentException("Excepcion al transferir el archivo al servidor FTP", "", ex);
            throw argEx;
        }
    }

    /// <summary>
    /// Consulta la configuración del ftp de base de datos
    /// </summary>
    /// <param name="objServicioFtp"></param>
    public void fn_ObtenerServidorFtp(ServicioFtp objServicioFtp)
    {
        try
        {
            Conexion objConexion = new Conexion();
            string[] arrCol = new string[] { "sUsuario", "sPassword", "sServidorFtp", "sCarpetaFtp" };
            //Consulta configuracion ftp
            string sQuery = "select t_cf.usuario sUsuario,t_cf.contrasenia sPassword,t_cf.direccionFtp sServidorFtp," +
                            " t_df.directorio sCarpetaFtp" +
                            " from tDirectorioFtp t_df join tCredencialesFtp t_cf" +
                            " on t_df.idCredencialesFtp = t_cf.idCredencialesFtp" +
                            " where t_df.nombreFTP = '" + this.sTipoFtp + "'";
            objConexion.ejecutaRecuperaObjeto<ServicioFtp>(sQuery, arrCol, objServicioFtp);
        }
        catch (Exception ex)
        {
            objServicioFtp.bError = true;
            objServicioFtp.sMensaje = ex.Message.ToString();
            System.ArgumentException argEx = new System.ArgumentException("Excepcion al obtener los datos del servidor FTP", "", ex);
            throw argEx;
        }
    }

    /// <summary>
    /// Método que para validar el archivo a cargar al servidor ftp
    /// </summary>
    /// <param name="objServicioFtp"></param>
    /// <param name="rutaProyecto"></param>
    /// <param name="sCarpeta"></param>
    /// <param name="sNomArchivo"></param>
    public void fn_ValidaArchivoFtp(ServicioFtp objServicioFtp, string rutaProyecto, string sCarpeta, string sNomArchivo)
    {
        try
        {
            //Se verifica si existe el directorio
            if (!fn_ExisteDirectorio(objServicioFtp, sCarpeta))
            {
                //si el directorio no existe en el ftp se crea
                fn_CreaDirectorio(objServicioFtp, sCarpeta);
            }
            else
            {
                //En caso de existir el directorio se elimina el archivo si existe
                fn_EliminaArchivo(objServicioFtp, sCarpeta, sNomArchivo);
            }

            //Se carga el archio
            fn_CargarArchivo(objServicioFtp, rutaProyecto, sCarpeta, sNomArchivo);

            objServicioFtp.bError = objServicioFtp.bError;
            objServicioFtp.sMensaje = objServicioFtp.sMensaje;
        }
        catch (Exception ex)
        {

            objServicioFtp.bError = true;
            objServicioFtp.sMensaje = ex.Message.ToString();
            System.ArgumentException argEx = new System.ArgumentException("Excepcion al validar el archivo", "", ex);
            Conexion objConexion = new Conexion();
            //Se crea la consulta
            string sQueryError = "insert into tErrorCargafactura (factura,error,fecha) values('" + sNomArchivo + "','" + ex.ToString() + "','" + DateTime.Now.ToString() + "')";
            //Se obtiene el resultado
            objConexion.ejecutarComando(sQueryError);
            throw argEx;
        }
    }


    /// <summary>
    /// Método que verifica si existe una carpeta en un servidor ftp
    /// </summary>
    /// <param name="objServicioFtp"></param>
    /// <param name="sCarpeta"></param>
    /// <returns></returns>
    public bool fn_ExisteDirectorio(ServicioFtp objServicioFtp, string sCarpeta)
    {
        bool bExiste = true;
        try
        {
            try
            {
                //Utilizar esta linea para pruebas en local
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create("ftp://" + this.sServidorFtp + "//" + this.sCarpetaFtp + "//" + sCarpeta + "//");
                if (this.bContingencia)
                {
                    request = (FtpWebRequest)WebRequest.Create("ftp://" + this.sServidorFtp + "//" + sCarpeta + "//");
                }
                else
                {
                    request = (FtpWebRequest)WebRequest.Create("ftp://" + this.sServidorFtp + "//" + this.sCarpetaFtp + "//" + sCarpeta + "//");
                }
                //Utilizar esta linea para uso en servidor remoto
                //FtpWebRequest request = (FtpWebRequest)WebRequest.Create("ftp://127.0.0.1//" + this.sCarpetaFtp + "//" + sCarpeta + "//");
                //Uso de conexion activa
                request.UsePassive = true;
                //Credenciales para autenticacion en servidor ftp
                request.Credentials = new NetworkCredential(this.sUsuario, this.sPassword);
                //Metodo utilizado (Listado del directorio FTP)
                request.Method = WebRequestMethods.Ftp.ListDirectory;
                //Manejador para la respuesta del servidor FTP
                FtpWebResponse respuesta = (FtpWebResponse)request.GetResponse();
                //Se cierra la conexión
                respuesta.Close();
                //Se
                objServicioFtp.bError = false;
                objServicioFtp.sMensaje = "Carpeta validada con éxito en servidor ftp";
            }
            catch (WebException ex)
            {
                if (ex.Response != null)
                {
                    FtpWebResponse respuesta = (FtpWebResponse)ex.Response;
                    if (respuesta.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable)
                    {
                        bExiste = false;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            objServicioFtp.bError = true;
            objServicioFtp.sMensaje = ex.Message.ToString();
            System.ArgumentException argEx = new System.ArgumentException("Excepcion al validar si existe el directorio", "", ex);
            throw argEx;
        }

        return bExiste;
    }


    /// <summary>
    /// Método que crea una carpeta en el director ftp
    /// </summary>
    /// <param name="objServicioFtp"></param>
    /// <param name="sCarpeta"></param>
    public bool fn_CreaDirectorio(ServicioFtp objServicioFtp, string sCarpeta)
    {
        bool bSeCreo = true;

        try
        {
            try
            {
                //Utilizar esta linea para pruebas en local
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create("ftp://" + this.sServidorFtp + "//" + this.sCarpetaFtp + "//" + sCarpeta);
                if (this.bContingencia)
                {
                    request = (FtpWebRequest)WebRequest.Create("ftp://" + this.sServidorFtp + "//" + sCarpeta);
                }
                else
                {
                    request = (FtpWebRequest)WebRequest.Create("ftp://" + this.sServidorFtp + "//" + this.sCarpetaFtp + "//" + sCarpeta);
                }
                //Utilizar esta linea para uso en servidor remoto
                //FtpWebRequest request = (FtpWebRequest)WebRequest.Create("ftp://127.0.0.1//" + this.sCarpetaFtp + "//" + sCarpeta);
                //Uso de conexion activa
                request.UsePassive = true;
                //Credenciales para autenticacion en servidor ftp
                request.Credentials = new NetworkCredential(this.sUsuario, this.sPassword);
                //Metodo utilizado (Creación de un directorio en el servidor ftp)
                request.Method = WebRequestMethods.Ftp.MakeDirectory;
                //Manejador para la respuesta del servidor FTP
                FtpWebResponse respuesta = (FtpWebResponse)request.GetResponse();
                //Se cierra la conexión
                respuesta.Close();

                objServicioFtp.bError = false;
                objServicioFtp.sMensaje = "Directorio creado con éxito en servidor ftp.";
            }
            catch (WebException ex)
            {

                if (ex.Response != null)
                {
                    FtpWebResponse respuesta = (FtpWebResponse)ex.Response;
                    if (respuesta.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable)
                    {
                        bSeCreo = false;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            objServicioFtp.bError = true;
            objServicioFtp.sMensaje = ex.Message.ToString();
            System.ArgumentException argEx = new System.ArgumentException("Excepcion al crear el directorio", "", ex);
            throw argEx;
        }

        return bSeCreo;
    }


    /// <summary>
    /// Método que elimina un archivo del servidro ftp
    /// </summary>
    /// <param name="objServicioFtp"></param>
    /// <param name="sCarpeta"></param>
    /// <param name="sNomArchivo"></param>
    /// <returns></returns>
    public bool fn_EliminaArchivo(ServicioFtp objServicioFtp, string sCarpeta, string sNomArchivo)
    {
        bool bEliminado = true;
        try
        {
            try
            {
                //Utilizar esta linea para pruebas en local
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create("ftp://" + this.sServidorFtp + "//" + this.sCarpetaFtp + "//" + sCarpeta + "//" + sNomArchivo);
                if (this.bContingencia)
                {
                    request = (FtpWebRequest)WebRequest.Create("ftp://" + this.sServidorFtp + "//" + sCarpeta + "//" + sNomArchivo);
                }
                else
                {
                    request = (FtpWebRequest)WebRequest.Create("ftp://" + this.sServidorFtp + "//" + this.sCarpetaFtp + "//" + sCarpeta + "//" + sNomArchivo);
                }

                //Utilizar esta linea para uso en servidor remoto
                //FtpWebRequest request = (FtpWebRequest)WebRequest.Create("ftp://127.0.0.1//" + this.sCarpetaFtp + "//" + sCarpeta + "//" + sNomArchivo);
                //Uso de conexion activa
                request.UsePassive = true;
                //Credenciales para autenticacion en servidor ftp
                request.Credentials = new NetworkCredential(this.sUsuario, this.sPassword);
                //Metodo utilizado (Borrado de archivo en el directorio FTP)
                request.Method = WebRequestMethods.Ftp.DeleteFile;
                //Manejador para la respuesta del servidor FTP
                FtpWebResponse respuesta = (FtpWebResponse)request.GetResponse();
                //Se cierra la conexión
                respuesta.Close();

                objServicioFtp.bError = false;
                objServicioFtp.sMensaje = "Archivo eliminado con éxito en servidor ftp.";
            }
            catch (WebException ex)
            {
                if (ex.Response != null)
                {
                    FtpWebResponse respuesta = (FtpWebResponse)ex.Response;
                    if (respuesta.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable)
                    {
                        bEliminado = false;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            objServicioFtp.bError = true;
            objServicioFtp.sMensaje = ex.Message.ToString();
            System.ArgumentException argEx = new System.ArgumentException("Excepcion al eliminar el archivo", "", ex);
            throw argEx;
        }

        return bEliminado;
    }


    /// <summary>
    /// Metodo que transfiere un archivo de una ruta en la aplicación a un servidor ftp
    /// </summary>
    /// <param name="objServicioFtp"></param>
    /// <param name="rutaProyecto"></param>
    /// <param name="sCarpeta"></param>
    /// <param name="sNomArchivo"></param>
    public void fn_CargarArchivo(ServicioFtp objServicioFtp, string rutaProyecto, string sCarpeta, string sNomArchivo)
    {
        string path = "";
        string pathftp = "";
        try
        {
            pathftp = "ftp://" + this.sServidorFtp + "//" + this.sCarpetaFtp + "//" + sCarpeta + "//" + sNomArchivo;
            if (this.bContingencia)
            {
                pathftp = "ftp://" + this.sServidorFtp + "//" + sCarpeta + "//" + sNomArchivo;
            }
            else
            {
                pathftp = "ftp://" + this.sServidorFtp + "//" + this.sCarpetaFtp + "//" + sCarpeta + "//" + sNomArchivo;
            }

            //Utilizar esta linea para pruebas en local
            FtpWebRequest objRequest = (FtpWebRequest)WebRequest.Create(pathftp);
            //Utilizar esta linea para uso en servidor remoto

            //Uso de conexion activa
            objRequest.UsePassive = true;
            //Credenciales para autenticacion en servidor ftp
            objRequest.Credentials = new NetworkCredential(this.sUsuario, this.sPassword);
            //Metodo utilizado (Subida de archivo al servidor FTP)
            objRequest.Method = WebRequestMethods.Ftp.UploadFile;

            objRequest.RenameTo = sNomArchivo;
            path = rutaProyecto + "\\" + sNomArchivo;
            //Se combierte el archivo local a un areglo de byte
            byte[] fileContents = System.IO.File.ReadAllBytes(path);
            objRequest.ContentLength = fileContents.Length;

            //crea un Stream para pasar el archivo copiado al servidor ftp
            Stream requestStream = objRequest.GetRequestStream();
            //escribe el archivo copiado en el servidro ftp
            requestStream.Write(fileContents, 0, fileContents.Length);
            //cierra el stream
            requestStream.Close();
            //crea objResponse para controlar la respuesta
            FtpWebResponse objResponse = (FtpWebResponse)objRequest.GetResponse();
            //cierre respuesta
            objResponse.Close();

            objServicioFtp.bError = false;
            objServicioFtp.sMensaje = "Archivo: " + sNomArchivo + " transferido con éxito a servidor ftp.";
        }
        catch (WebException ex)
        {
            Conexion objConexion = new Conexion();
            string sQuery;
            if (ex.Response != null)
            {
                FtpWebResponse respuesta = (FtpWebResponse)ex.Response;
                if (respuesta.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable)
                {
                    objServicioFtp.bError = true;
                    objServicioFtp.sMensaje = ex.Message.ToString();
                    System.ArgumentException argEx = new System.ArgumentException("Error al transferir el archivo: " + sNomArchivo + " a servidor Ftp", "", ex);

                    //Se crea la consulta
                    sQuery = "insert into tErrorCargafactura (factura,error,fecha) values('" + sNomArchivo + "','" + ex.ToString() + "','" + DateTime.Now.ToString() + "')";
                    //Se obtiene el resultado
                    objConexion.ejecutarComando(sQuery);
                    throw argEx;
                }
                //Se crea la consulta
                sQuery = "insert into tErrorCargafactura (factura,error,fecha) values('" + sNomArchivo + "','" + ex.ToString() + "','" + DateTime.Now.ToString() + "')";
                //Se obtiene el resultado
                objConexion.ejecutarComando(sQuery);
            }
        }
    }


    //Método para descargar archivos del servidor ftp
    public void fn_DescargarArchivo(ServicioFtp objServicioFtp, string sFicFTP, string sDirLocal)
    {
        try
        {
            //ruta del archivo ftp
            FtpWebRequest dirFtp = ((FtpWebRequest)FtpWebRequest.Create(sFicFTP));
            //Uso de conexion activa
            dirFtp.UsePassive = true;
            // Los datos del usuario (credenciales)
            NetworkCredential cr = new NetworkCredential(this.sUsuario, this.sPassword);
            dirFtp.Credentials = cr;
            // El comando a ejecutar usando la enumeración de WebRequestMethods.Ftp
            dirFtp.Method = WebRequestMethods.Ftp.DownloadFile;
            // Obtener el resultado del comando en un StreamReader
            StreamReader reader = new StreamReader(dirFtp.GetResponse().GetResponseStream());
            //Instancia objeto memorystream
            MemoryStream ms = new MemoryStream();
            //Copia el StreamReader al MemoryStream
            reader.BaseStream.CopyTo(ms);
            //convierte el MemoryStream a un arreglo de bytes
            byte[] data = ms.ToArray();
            //Construye ruta para guardar el archivo
            string sRuta = Path.Combine(sDirLocal, Path.GetFileName(sFicFTP));
            //escribe el arreglo de bytes en un archivo
            System.IO.File.WriteAllBytes(sRuta, data);
            // Cerrar el stream abierto.
            reader.Close();
            //asignamos variables de respuesta
            objServicioFtp.bError = false;
            objServicioFtp.sMensaje = "Archivo: " + Path.GetFileName(sFicFTP) + Path.GetExtension(sFicFTP) + " descargado correctamente.";
        }
        catch (Exception ex)
        {
            objServicioFtp.bError = true;
            objServicioFtp.sMensaje = "Excepción al descargar el archivo: " + ex.Message.ToString();
            System.ArgumentException argEx = new System.ArgumentException("Excepción al descargar el archivo: ", "", ex);
            throw argEx;

        }
    }
    //nuevo

    /// <summary>
    /// Método para mover un archivo a un servidor ftp
    /// </summary>
    /// <param name="objServicioFtp"></param>
    /// <param name="objArchivoFactura"></param>
    /// <param name="rutaProyecto"></param>
    public void fn_MoverNotaCreditoAFtp(ServicioFtp objServicioFtp, ArchivoXML objArchivoNotaCredito, string rutaProyecto)
    {
        try
        {
            //variable para controlar los errores
            int iError = 0;
            //método para mover el archivo xml
            fn_ValidaArchivoFtp(objServicioFtp, rutaProyecto, objArchivoNotaCredito.sCarpeta, objArchivoNotaCredito.sNomArchivoXml);
            //valida si hay error en la carga del xml
            if (objServicioFtp.bError)
            {
                //error al cargar el archivo xml
                iError = 1;
            }

            //método para mover el archivo pdf
            fn_ValidaArchivoFtp(objServicioFtp, rutaProyecto, objArchivoNotaCredito.sCarpeta, objArchivoNotaCredito.sNomArchivoPdf);
            if (objServicioFtp.bError)
            {
                //error al cargar el archivo pdf
                iError = 2;
            }

            //manda mensajes 
            objServicioFtp.bError = (iError == 0 ? false : true);
            objServicioFtp.sMensaje = (iError == 0 ? "Archivos transferidos con éxito al servidor ftp" : "Error al transferir los archivos al servidor ftp");

            //Eliminar carpeta que contiene las facturas
            if (System.IO.Directory.Exists(rutaProyecto + objArchivoNotaCredito.sCarpeta))
                System.IO.Directory.Delete(rutaProyecto + objArchivoNotaCredito.sCarpeta, true);

        }
        catch (Exception ex)
        {
            objServicioFtp.bError = true;
            objServicioFtp.sMensaje = ex.Message.ToString();
            System.ArgumentException argEx = new System.ArgumentException("Excepcion al transferir el archivo al servidor FTP", "", ex);
            //Se Instancia la clase
            Conexion objConexion = new Conexion();
            //Se crea la consulta
            string sQueryError = "insert into tErrorCargafactura (factura,error,fecha) values('" + objArchivoNotaCredito.sNomArchivoPdf + "','" + ex.ToString() + "','" + DateTime.Now.ToString() + "')";
            //Se obtiene el resultado
            objConexion.ejecutarComando(sQueryError);
            throw argEx;
        }
    }
}
