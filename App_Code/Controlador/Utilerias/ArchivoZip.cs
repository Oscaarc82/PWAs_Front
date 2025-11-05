using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Ionic.Zip;
using UnRar;

public class ArchivoZip
{
    /// <summary>
    /// Método utilizado para comprimir archivos
    /// </summary>
    /// <param name="Ruta">Ruta del folder que se desea comprimir. (Server.MapPath(...))
    /// <param name="Nombre">el nombre con el que se desea que se guarde el archivo generado. Sin la extension
    /// <returns></returns>
    public Boolean fn_ComprimirCarpeta(string Ruta, string Nombre)
    {
        try
        {
            using (ZipFile zip = new ZipFile())
            {
                zip.AddDirectory(Ruta);
                zip.Save(HttpContext.Current.Server.MapPath("temp/" + Nombre + ".zip"));
                zip.Dispose();
            }
            return false;
        }
        catch
        {
            return true;
        }
    }

    /// <summary>
    /// Método utilizado para descomprimir los archivos de un zip file
    /// </summary>
    /// <param name="ArchivoZip">Ruta donde se encuentra el archivo ZIP
    /// <param name="RutaGuardar">Ruta donde se guardaran los archivos extraídos del ZIP
    /// <returns></returns>
    public string fn_DescromprimirZip(string ArchivoZip, string RutaGuardar)
    {
        try
        {
            //decide si descomprime zip o rar
            if (System.IO.Path.GetExtension(ArchivoZip).ToLower() == ".zip")
            {
                //funciona para descomprimir .zip
                using (ZipFile zip = ZipFile.Read(ArchivoZip))
                {
                    //se pasa la ruta de destino del zip
                    zip.ExtractAll(RutaGuardar);
                    //se libera el objeto zip
                    zip.Dispose();
                }

                return fn_AsignarPermisosCarpeta(RutaGuardar);
            }
            else if (System.IO.Path.GetExtension(ArchivoZip).ToLower() == ".rar")
            {
                //funciona para descomprimir .rar
                Unrar rar = new Unrar();
                //se pasa la ruta del .rar
                rar.Open(ArchivoZip, Unrar.OpenMode.Extract);
                //se pasa la ruta destino
                rar.DestinationPath = RutaGuardar;
                //se extrae cada fichero dentro del rar
                while (rar.ReadHeader())
                { rar.Extract(); }
                //se libera el objeto rar
                rar.Dispose();

                return fn_AsignarPermisosCarpeta(RutaGuardar);
            }
            else
            {
                //retorna error, no se descomprime si no es zip o rar
                return "El archivo está dañado  o no tiene una extensión válida";
            }
        }
        catch (Exception ex)
        {
            return "Exception al descomprimir el archivo: " + ex.Message.ToString();
        }
    }

    public Boolean fn_ComprimirCarpetaZIP(string Ruta, string Nombre, string NombreCarpeta)
    {
        try
        {

            using (ZipFile zip = new ZipFile())
            {
                zip.AddDirectory(Ruta);
                zip.Save(HttpContext.Current.Server.MapPath("../../Documentos/" + NombreCarpeta + "/" + Nombre + ".zip"));
                zip.Dispose();


            }
            return false;
        }
        catch
        {
            return true;
        }
    }

    /// <summary>
    /// Método para descomprimir recursivamente los zip dentro de un directorio 
    /// </summary>
    /// <param name="ruta"></param>
    /// <returns></returns>
    private string fn_DescomprimeZIP(string ruta)
    {
        try
        {
            DirectoryInfo objDir = new DirectoryInfo(ruta);
            //se descomprimen todos los zip que existan en los subdirectorios
            foreach (var objFile in objDir.GetFiles("*", SearchOption.AllDirectories))
            {
                if (System.IO.Path.GetExtension(objFile.Name).ToLower() == ".zip" ||
                    System.IO.Path.GetExtension(objFile.Name).ToLower() == ".rar")
                {
                    //Descomprime archivo zip
                    ArchivoZip obj = new ArchivoZip();
                    obj.fn_DescromprimirZip(objFile.DirectoryName + "\\" + objFile.Name,
                                         objFile.DirectoryName + "\\" + System.IO.Path.GetFileNameWithoutExtension(objFile.Name));
                    //realiza proceso de busqueda de archivos
                    fn_DescomprimeZIP(objFile.DirectoryName + "\\" + System.IO.Path.GetFileNameWithoutExtension(objFile.Name));
                }
            }
            return "1";
        }
        catch (Exception ex)
        {
            //se controla que no se detenga la aplicación
            return "Error al descomprimir el zip: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para obtener los archivos dentro de una carpeta
    /// </summary>
    /// <param name="lstArchivoComplementoPago"></param>
    /// <param name="sRuta"></param>
    /// <returns></returns>
    public string fn_ObtenerListaArchivos(List<ArchivoFactura> lstArchivoComplementoPago, string sRuta)
    {
        try
        {
            //Descomprime todos los zip que puedan existir
            string sRes = fn_DescomprimeZIP(sRuta);
            //valida que se descomprimieran correctamente los archivos zip
            if (sRes == "1")
            {
                //Obtener la lista de complementos pdf 
                sRes = fn_ListarArchivosPdf(lstArchivoComplementoPago, sRuta);
                //valida que se listaran correctamente los archivos pdf
                if (sRes == "1")
                {
                    //Obtener la lista de complementos xml
                    sRes = fn_ListarArchivosXml(lstArchivoComplementoPago, sRuta);
                }
            }
            return sRes;
        }
        catch (Exception ex)
        {
            return "Exception al obtener la lista de archivos a procesar: " + ex.Message.ToString();
        }
    }


    /// <summary>
    /// Método para dar permisos a archivos dentro de una carpeta
    /// </summary>
    /// <param name="sRutaCarpeta"></param>
    /// <returns></returns>
    public string fn_AsignarPermisosCarpeta(string sRutaCarpeta)
    {
        try
        {
            //recorre cada uno de los archivos dentro de la carpeta
            foreach (var sRutaArchivo in Directory.GetFiles(sRutaCarpeta, "*.*"))
            {
                //asigna todos los permisos al archivo
                File.SetAttributes(sRutaArchivo, FileAttributes.Normal);
            }
            return "1";
        }
        catch (Exception ex)
        {
            return "Exception al dar permisos a los archivos: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para listar los complementos pdf
    /// </summary>
    /// <param name="lstArchivos"></param>
    /// <param name="ruta"></param>
    /// <returns></returns>
    private string fn_ListarArchivosPdf(List<ArchivoFactura> lstArchivos, string ruta)
    {
        try
        {
            DirectoryInfo objDir = new DirectoryInfo(ruta);
            //se procesan todos los archivos pdf
            foreach (var objFile in objDir.GetFiles("*", SearchOption.AllDirectories))
            {
                //si el archivo es pdf
                if (System.IO.Path.GetExtension(objFile.Name).ToLower() == ".pdf")
                {
                    //valida que el mismo archivo no se carge más de una vez
                    var validacion = (from archivo in lstArchivos
                                      where archivo.sCarpeta == System.IO.Path.GetFileNameWithoutExtension(objFile.Name) &&
                                          archivo.sNomArchivoPdf == objFile.Name
                                      select archivo).FirstOrDefault();

                    if (validacion == null)
                    {
                        //obtenemos el nombre de la carpeta que contiene el complemento
                        string[] arrRuta = objFile.FullName.Split('\\');
                        string sCarpetaCont = arrRuta[arrRuta.Length - 2];

                        //se crea una instancia para guardar la información del pdf
                        ArchivoFactura objArchivo = new ArchivoFactura();
                        objArchivo.sCarpetaCont = sCarpetaCont;
                        objArchivo.sCarpeta = System.IO.Path.GetFileNameWithoutExtension(objFile.Name);
                        objArchivo.sNomArchivoPdf = objFile.Name;
                        objArchivo.sRutaProyecto = objFile.DirectoryName;
                        //se agrega el objeto complemento a la lista
                        lstArchivos.Add(objArchivo);
                    }
                }
            }
            return "1";
        }
        catch (Exception ex)
        {
            //Exception no controlada al lista el archivo pdf
            return "Exception al listar los archivos pdf: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para listar los complementos xml
    /// </summary>
    /// <param name="lstArchivos"></param>
    /// <param name="ruta"></param>
    /// <returns></returns>
    private string fn_ListarArchivosXml(List<ArchivoFactura> lstArchivos, string ruta)
    {
        try
        {
            DirectoryInfo objDir = new DirectoryInfo(ruta);
            //se procesan todos los archivos xml
            foreach (var objFile in objDir.GetFiles("*", SearchOption.AllDirectories))
            {
                //revisa si es un archivo xml
                if (System.IO.Path.GetExtension(objFile.Name).ToLower() == ".xml")
                {
                    //valida que el mismo archivo no se carge más de una vez
                    var validacion = (from archivo in lstArchivos
                                      where archivo.sCarpeta == System.IO.Path.GetFileNameWithoutExtension(objFile.Name) &&
                                          archivo.sNomArchivoXml == objFile.Name
                                      select archivo).FirstOrDefault();
                    if (validacion == null)
                    {
                        //buscamos si ya se guardo un pdf con el mismo nombre
                        ArchivoFactura objArchivo = (from archivo in lstArchivos
                                                     where archivo.sCarpeta ==
                                                           System.IO.Path.GetFileNameWithoutExtension(objFile.Name) &&
                                                           System.IO.Path.GetFileNameWithoutExtension(archivo.sNomArchivoPdf) ==
                                                           System.IO.Path.GetFileNameWithoutExtension(objFile.Name)
                                                     select archivo).FirstOrDefault();
                        //si no se guardó un pdf con el mismo nombre
                        if (objArchivo == null)
                        {
                            //obtenemos el nombre de la carpeta que contiene el complemento
                            string[] arrRuta = objFile.FullName.Split('\\');
                            string sCarpetaCont = arrRuta[arrRuta.Length - 2];

                            //se guarda el xml sin archivo pdf
                            objArchivo = new ArchivoFactura();
                            objArchivo.sCarpetaCont = sCarpetaCont;
                            objArchivo.sCarpeta = System.IO.Path.GetFileNameWithoutExtension(objFile.Name);
                            objArchivo.sRutaXml = objFile.DirectoryName + "\\" + objFile.Name;
                            objArchivo.sNomArchivoXml = objFile.Name;
                            objArchivo.sRutaProyecto = objFile.DirectoryName;
                            lstArchivos.Add(objArchivo);
                            // }
                        }
                        else
                        {
                            //si ya se habia procesado el pdf se actualizan los atributos xml
                            objArchivo.sRutaXml = objFile.DirectoryName + "\\" + objFile.Name;
                            objArchivo.sNomArchivoXml = objFile.Name;
                        }
                    }
                }
            }
            return "1";
        }
        catch (Exception ex)
        {
            //Exception no controlada al listar el archivo xml
            return "Exception al listar los archivos xml: " + ex.Message.ToString();
        }
    }

}
