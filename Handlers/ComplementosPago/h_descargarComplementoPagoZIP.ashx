<%@ WebHandler Language="C#" Class="h_descargarComplementoPagoZIP" %>

using System;
using System.Web;
using System.IO;
using System.Collections.Generic;
using System.Net;
using iTextSharp.text;
using iTextSharp.text.pdf;


public class h_descargarComplementoPagoZIP : IHttpHandler
{

    public void ProcessRequest(HttpContext context)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        ComplementoPago objComplementoPago = new ComplementoPago();
        //Se crea la lista
        List<ComplementoPago> lstComplementoPago = new List<ComplementoPago>();
        string sPath = context.Server.MapPath("../../Documentos/ComplementoPago/ComplementoPagoZIP");
        string sRutaZIP = "../../Documentos/ComplementoPago/ComplementoPago.zip";
        string sWhere = context.Request["sWhere"];
        string sQuery = "";
        int error=0;
        string sDirectorio = "";
        sQuery = @"select '''ftp://'+tcftp.direccionFtp+'//''' from tDirectorioFtp tdftp
                    
		inner join tCredencialesFtp tcftp on tdftp.idCredencialesFtp=tcftp.idCredencialesFtp
                    
		where tdftp.nombreFTP='transferenciaArchivo'";
        //sQuery = @"select '''ftp://'+tcftp.direccionFtp+'//'+tdftp.directorio+'//''' from tDirectorioFtp tdftp 
        //           inner join tCredencialesFtp tcftp on tdftp.idCredencialesFtp=tcftp.idCredencialesFtp
        //           where tdftp.nombreFTP='transferenciaArchivo'";

        sDirectorio = objConexion.ejecutarConsultaRegistroSimple(sQuery)[1];

        string[] arrAtributos = { "sNoComplementoPago", "sNombrePDF", "sRutaPDF", "sNombreXML", "sRutaXML" };

        //prueba local 
        sQuery = "SELECT (case when tcop.noComplementoPago='' then 'CP' else tcop.noComplementoPago END )+'_'+tcop.UUID AS sNoComplementoPago, " +
            " tacp.nomPDF AS sNombrePDF, " +
            " (case  when tacp.ruta_S3 is null then (" + sDirectorio + " + tacp.rutaPDF) else tacp.ruta_S3+'.pdf' end ) AS sRutaPDF, " +
            " tacp.nomXML AS sNombreXML, " +
            " (case  when tacp.ruta_S3 is null then (" + sDirectorio + " + tacp.rutaXML) else tacp.ruta_S3+'.xml' end ) AS sRutaXML " +
            " FROM tComplementoPago tcop inner join tArchivosComplementoPago tacp ON tcop.idComplementoPago=tacp.idComplementoPago " +
            " WHERE tcop.idComplementoPago in (select v.idComplementoPago from v_ListaComplementosPago v " + context.Request["sWhere"] + ") ";
        //prueba servidor
        //sQuery = "SELECT tcop.noComplementoPago AS sNoComplementoPago, tacp.nomPDF AS sNombrePDF, 'ftp://127.0.0.1//nsi//' + tacp.rutaPDF AS sRutaPDF, tacp.nomXML AS sNombreXML, 'ftp://127.0.0.1//nsi//' + tacp.rutaXML AS sRutaXML FROM tComplementoPago tcop inner join tArchivosComplementoPago tacp ON tcop.idComplementoPago=tacp.idComplementoPago WHERE tcop.idComplementoPago in (select v.idComplementoPago from v_ListaComplementosPago v " + context.Request["sWhere"] + ")";

        objConexion.ejecutaRecuperaObjetoLista<ComplementoPago>(sQuery, arrAtributos, lstComplementoPago);
        //Ciclo que crea los archivos .pdf y .xml
        for (int i = 0; i < lstComplementoPago.Count; i++)
        {

            if (lstComplementoPago[i].sRutaPDF.Contains("ftp:"))
            {
                try
                {
                    // C R E A C I Ó N  A R C H I V O  P D F  I N I C I O
                    string sRutaArchivo = context.Server.MapPath("../../Documentos/ComplementoPago/ComplementoPagoZIP/" + lstComplementoPago[i].sNoComplementoPago + ".pdf");
                    string sRuta = "../../Documentos/ComplementoPago/ComplementoPagoZIP/" + lstComplementoPago[i].sNoComplementoPago + ".pdf";

                    if (!System.IO.File.Exists(sRutaArchivo))
                    {
                        //Se crea el archivo PDF vacío
                        using (MemoryStream myMemoryStream = new MemoryStream())
                        {
                            Document myDocument = new Document();
                            PdfWriter myPDFWriter = PdfWriter.GetInstance(myDocument, myMemoryStream);
                            myDocument.Open();
                            myDocument.Add(new Paragraph("Hello World!"));
                            myDocument.Close();
                            byte[] content = myMemoryStream.ToArray();
                            // Write out PDF from memory stream. 
                            using (FileStream fs = File.Create(sRutaArchivo))
                            {
                                fs.Write(content, 0, (int)content.Length);
                            }
                        }
                    }

                    FtpWebRequest request = (FtpWebRequest)System.Net.WebRequest.Create(lstComplementoPago[i].sRutaPDF);
                    request.Credentials = new NetworkCredential("ClientAdmin", "q6QQhDVheXLk8TheW");
                    request.Method = WebRequestMethods.Ftp.DownloadFile;
                    request.UsePassive = true;

                    using (MemoryStream stream = new MemoryStream())
                    {
                        ((FtpWebResponse)request.GetResponse()).GetResponseStream().CopyTo(stream);
                        System.IO.File.WriteAllBytes(sRutaArchivo, stream.ToArray());
                    }
                    // C R E A C I Ó N  A R C H I V O  P D F  F I N


                    // C R E A C I Ó N  A R C H I V O  X M L  I N I C I O

                    sRutaArchivo = context.Server.MapPath("../../Documentos/ComplementoPago/ComplementoPagoZIP/" + lstComplementoPago[i].sNoComplementoPago + ".xml");
                    sRuta = "../../Documentos/ComplementoPago/ComplementoPagoZIP/" + lstComplementoPago[i].sNoComplementoPago + ".xml";

                    if (!System.IO.File.Exists(sRutaArchivo))
                    {

                        using (StreamWriter obj_docTXT = new StreamWriter(sRutaArchivo))
                        {
                            ///SE AGREGA LINEA
                            obj_docTXT.WriteLine("Hello World!");
                        }
                    }

                    request = (FtpWebRequest)System.Net.WebRequest.Create(lstComplementoPago[i].sRutaXML);
                    request.Credentials = new NetworkCredential("ClientAdmin", "q6QQhDVheXLk8TheW");
                    request.Method = WebRequestMethods.Ftp.DownloadFile;
                    request.UsePassive = true;

                    using (MemoryStream stream = new MemoryStream())
                    {
                        ((FtpWebResponse)request.GetResponse()).GetResponseStream().CopyTo(stream);
                        System.IO.File.WriteAllBytes(sRutaArchivo, stream.ToArray());
                    }

                    // C R E A C I Ó N  A R C H I V O  X M L  F I N
                }catch
                {
                         error += 1;
                }
            }
            else
            {
                //se genera la decarga por S3
                try {
                    // Se crea el objeto s3 para descargar archivos
                    ServicioS3 servicioS3 = new ServicioS3();
                    servicioS3.sRutaCarpetaDescarga =sPath;
                    servicioS3.sRutaFileS3 = lstComplementoPago[i].sRutaPDF;
                    servicioS3.sNombreArchivo =  lstComplementoPago[i].sNoComplementoPago+".pdf";
                    //se descarga PDF
                    servicioS3.fn_ServiciosS3(servicioS3, "Descargar");
                    bool ResPdf = servicioS3.bResultado;
                    //Se cuenta si existe error
                    if (!ResPdf)
                    {
                        error += 1;
                    }
                    // si cuenta con xml se descarga
                    if (lstComplementoPago[i].sRutaXML != null)
                    {
                        servicioS3.sRutaFileS3 = lstComplementoPago[i].sRutaXML;
                        servicioS3.sNombreArchivo = lstComplementoPago[i].sNoComplementoPago+ ".xml";
                        servicioS3.fn_ServiciosS3(servicioS3, "Descargar");
                        bool ResXml = servicioS3.bResultado;
                        //Se cuenta si existe error
                        if (!ResXml)
                        {
                            error += 1;
                        }
                    }
                }catch {
                    error += 1;
                }
            }
        }// fin del listado de complementos
        objComplementoPago.sRuta = sRutaZIP;
        //Creación del ZIP
        ArchivoZip objArchivoZIP = new ArchivoZip();
        bool reszip = objArchivoZIP.fn_ComprimirCarpetaZIP(sPath, "ComplementoPago", "ComplementoPago");
        //se valida que existe el archivo zip y se creo correctamente
        if (File.Exists(context.Server.MapPath(sRutaZIP)) && !reszip)
        {
            if (error > 0)
            {
                objComplementoPago.sMensaje = "Se ha generado el ZIP, algunos archivos no se encontraron.";
                objComplementoPago.iResultado = 2;
            }
            else
            {
                objComplementoPago.sMensaje = "Se ha generado correctamente el ZIP";
                objComplementoPago.iResultado = 1;
            }
        }
        else
        {
            objComplementoPago.sMensaje = "Ocurrió un error al generar el ZIP";
            objComplementoPago.iResultado = 3;
        }

        //Do the operation as required
        //Devuelve la ruta como respuesta a la llamada ajax
        System.Web.Script.Serialization.JavaScriptSerializer javaScriptSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
        string returnRes = javaScriptSerializer.Serialize(objComplementoPago);
        context.Response.ContentType = "text/html";
        context.Response.Write(returnRes);

        ////Eliminación de todos los archivos de la carpeta
        string[] ficherosCarpeta = Directory.GetFiles(sPath);
        foreach (string ficheroActual in ficherosCarpeta)
            File.Delete(ficheroActual);

    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}