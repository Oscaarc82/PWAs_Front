<%@ WebHandler Language="C#" Class="h_descargarFacturaZIP" %>

using System;
using System.Web;
using System.IO;
using System.Collections.Generic;
using System.Net;
using iTextSharp.text;
using iTextSharp.text.pdf;



public class h_descargarFacturaZIP : IHttpHandler
{

    public void ProcessRequest(HttpContext context)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        Factura objFactura = new Factura();
        NotaCredito objNotaCredito = new NotaCredito();
        //Se crea la lista
        List<Factura> lstFactura = new List<Factura>();
        List<NotaCredito> lstNotaCredito = new List<NotaCredito>();
        string sFecha = DateTime.Now.ToString("ddMMyyyyhhmmss");
        string sPath = context.Server.MapPath("../../Documentos/Factura/FacturaZIP/Facturas"+sFecha);
        string sRutaCarpeta=context.Server.MapPath("../../Documentos/Factura/FacturaZIP/Facturas"+sFecha);
        string sRutaZIP = "../../Documentos/Factura/FacturaZIP/Facturas"+sFecha+".zip";
        string sWhere = context.Request["sWhere"];
        string sQuery = "";
        string sIdSubReferencia = "";
        string sIdGasto = "";
        string sIdFactura = "";
        string sVista = context.Request["sVista"];
        string isNotaCredito = context.Request["isNotaCredito"];
        string sQueryNC = "";
        int iIdNotaCredito = 0;
        bool bEncontroTodosLosArchivos = true;
        //Contingencia
        bool contingencia = true;

        if (!Directory.Exists(sPath))
        {
            Directory.CreateDirectory(sPath);
        }

        string sDirectorio = "";
        if (contingencia)
        {
            sQuery = @"select '''ftp://'+tcftp.direccionFtp+'//''' from tDirectorioFtp tdftp
                        inner join tCredencialesFtp tcftp on tdftp.idCredencialesFtp=tcftp.idCredencialesFtp
                        where tdftp.nombreFTP='transferenciaArchivo'";
        }
        else
        {
            sQuery = @"select '''ftp://'+tcftp.direccionFtp+'//'+tdftp.directorio+'//''' from tDirectorioFtp tdftp 
                       inner join tCredencialesFtp tcftp on tdftp.idCredencialesFtp=tcftp.idCredencialesFtp
                       where tdftp.nombreFTP='transferenciaArchivo'";
        }

        sDirectorio = objConexion.ejecutarConsultaRegistroSimple(sQuery)[1];

        //Comprueba que el id de la nota de credito no venga encriptado
        if (context.Request["sIdNotaCredito"] != null && context.Request["sIdNotaCredito"] != "")
        {
            Security secIdNotaCredito = new Security(context.Request["sIdNotaCredito"]);
            iIdNotaCredito = Int32.Parse(secIdNotaCredito.DesEncriptar());
        }

        //Comprueba que el id de factura no venga encriptado
        if (context.Request["sIdFactura"] != null)
        {
            Security secIdFactura = new Security(context.Request["sIdFactura"]);
            sIdFactura = secIdFactura.DesEncriptar();
        }

        //Si existe subreferencia la desencripta en caso de ser necesario
        if (context.Request["sIdSubReferencia"] != null)
        {
            //Compara que no se encuentre encriptada la subreferencia
            if (context.Request["iEncriptado"] == null)
            {
                //Desencripta la subreferencia
                Security secIdReferencia = new Security(context.Request["sIdSubReferencia"]);
                sIdSubReferencia = secIdReferencia.DesEncriptar();
            }
            else
            {
                sIdSubReferencia = context.Request["sIdSubReferencia"];
            }
        }
        else
        {
            sIdSubReferencia = null;
        }
        //Si existe subreferencia la desencripta en caso de ser necesario
        if (context.Request["sIdGasto"] != null)
        {

            //Desencripta la subreferencia
            Security secIdReferencia = new Security(context.Request["sIdGasto"]);
            sIdGasto = secIdReferencia.DesEncriptar();
        }
        else
        {
            sIdGasto = null;
        }

        //obtiene la query para saber si se recuperara tambien para las notas de credito


        string[] arrAtributos = { "sNoFactura", "sNombrePDF", "sRutaPDF", "sNombreXML", "sRutaXML" };

        string[] arrAtributosNC = { "sNoNotaCredito", "sNombrePDF", "sRutaPDF", "sNombreXML", "sRutaXML" };


        if (isNotaCredito == "1")
        {
            //S3
            sQueryNC = "SELECT tnc.folio AS sNoNotaCredito, tanc.nomPDF AS sNombrePDF," +
            "(CASE WHEN tanc.rutaPDF_S3 IS NULL THEN (" + sDirectorio + "+tanc.rutaPDF) ELSE tanc.rutaPDF_S3 END) AS sRutaPDF, tanc.nomXML AS sNombreXML," +
            "(CASE WHEN tanc.rutaXML_S3 IS NULL THEN (" + sDirectorio + "+tanc.rutaXML) ELSE tanc.rutaXML_S3 END) AS sRutaXML" +
            " FROM tNotaCredito tnc" +
            "   inner join tArchivosNotaCredito tanc" +
            " ON tnc.idNotaCredito=tanc.idNotaCredito " +
            " WHERE tnc.idNotaCredito " +
            " in (" + iIdNotaCredito + ") ";

            //prueba local
            //     sQueryNC = "SELECT tnc.folio AS sNoNotaCredito, tanc.nomPDF AS sNombrePDF," +
            //"" + sDirectorio + " + tanc.rutaPDF AS sRutaPDF, tanc.nomXML AS sNombreXML," +
            //"" + sDirectorio + " + tanc.rutaXML AS sRutaXML" +
            //" FROM tNotaCredito tnc" +
            //"   inner join tArchivosNotaCredito tanc" +
            //" ON tnc.idNotaCredito=tanc.idNotaCredito " +
            //" WHERE tnc.idNotaCredito " +
            //" in (" + iIdNotaCredito + ") ";
            //prueba servidor
            //sQueryNC = "SELECT tnc.folio AS sNoNotaCredito, tanc.nomPDF AS sNombrePDF," +
            //"'ftp://127.0.0.1//nsi//' + tanc.rutaPDF AS sRutaPDF, tanc.nomXML AS sNombreXML," +
            //"'ftp://127.0.0.1//nsi//' + tanc.rutaXML AS sRutaXML" +
            //"FROM tFactura tf " +
            //"INNER JOIN tNotaCreditoFactura tncf	ON tf.idFactura=tncf.idFactura " +
            //"INNER JOIN tNotaCredito tnc ON tnc.idNotaCredito=tncf.idNotaCredito  " +
            //"inner join tArchivosNotaCredito tanc" +
            //" ON tnc.idNotaCredito=tanc.idNotaCredito " +
            //" WHERE tnc.idNotaCredito " +
            //" in (" + iIdNotaCredito + ") " + context.Request["sWhere"] + "";

            //prueba local 
            //sQuery = "SELECT tf.noFactura AS sNoFactura, taf.nomPDF AS sNombrePDF, " +
            //    "" + sDirectorio + "' + taf.rutaPDF AS sRutaPDF, taf.nomXML AS sNombreXML, " +
            //    "" + sDirectorio + " + taf.rutaXML AS sRutaXML FROM tFactura tf " +
            //    " inner join tArchivosFactura taf ON tf.idFactura=taf.idFactura " +
            //    " inner join tNotaCreditoFactura tncf  on tncf.idFactura=tf.idFactura " +
            //    " inner join tNotaCredito tnc on tnc.idNotaCredito=tncf.idNotaCredito " +
            //    " WHERE tf.idFactura in (select tf.idFactura from tFactura tf " +
            //    " inner join tNotaCreditoFactura tncf on tncf.idFactura=tf.idFactura " +
            //    " inner join tNotaCredito tnc on tnc.idNotaCredito=tncf.idNotaCredito " +
            //    " inner join v_ListaIntegracionFacturas v on v.sNoFactura=tf.noFactura " + context.Request["sWhere"] + ") and tnc.idNotaCredito in (" + iIdNotaCredito + ")";

            //S3
            sQuery = "SELECT tf.noFactura AS sNoFactura, taf.nomPDF AS sNombrePDF, " +
                " (CASE WHEN taf.rutaPDF_S3 IS NULL THEN (" + sDirectorio + "+taf.rutaPDF) ELSE taf.rutaPDF_S3 END) AS sRutaPDF, taf.nomXML AS sNombreXML, " +
                " (CASE WHEN taf.rutaXML_S3 IS NULL THEN (" + sDirectorio + "+taf.rutaXML) ELSE taf.rutaXML_S3 END) AS sRutaXML FROM tFactura tf " +
                " inner join tArchivosFactura taf ON tf.idFactura=taf.idFactura " +
                " inner join tNotaCreditoFactura tncf  on tncf.idFactura=tf.idFactura " +
                " inner join tNotaCredito tnc on tnc.idNotaCredito=tncf.idNotaCredito " +
                " WHERE tf.idFactura in (select tf.idFactura from tFactura tf " +
                " inner join tNotaCreditoFactura tncf on tncf.idFactura=tf.idFactura " +
                " inner join tNotaCredito tnc on tnc.idNotaCredito=tncf.idNotaCredito " +
                " inner join v_ListaIntegracionFacturas v on v.sNoFactura=tf.noFactura " + context.Request["sWhere"] + ") and tnc.idNotaCredito in (" + iIdNotaCredito + ")";


            //prueba servidor
            //sQuery = "SELECT tf.noFactura AS sNoFactura, " +
            //    "taf.nomPDF AS sNombrePDF, 'ftp://127.0.0.1//nsi//' + taf.rutaPDF AS sRutaPDF," +
            //    " taf.nomXML AS sNombreXML, 'ftp://127.0.0.1//nsi//' + taf.rutaXML AS sRutaXML " +
            //    "FROM tFactura tf " +
            //    "INNER JOIN tNotaCreditoFactura tncf	ON tf.idFactura=tncf.idFactura " +
            //    "INNER JOIN tNotaCredito tnc ON tnc.idNotaCredito=tncf.idNotaCredito  " +
            //    "inner join tArchivosFactura taf ON tf.idFactura=taf.idFactura " +
            //     " WHERE tnc.idNotaCredito " +
            //    " in (" + iIdNotaCredito + ") " + context.Request["sWhere"] + "";
        }
        else if (sIdFactura != "")
        {
            //prueba local 
            //sQuery = "SELECT tf.noFactura AS sNoFactura, taf.nomPDF AS sNombrePDF, " + sDirectorio + " + taf.rutaPDF AS sRutaPDF, taf.nomXML AS sNombreXML, " + sDirectorio + " + taf.rutaXML AS sRutaXML FROM tFactura tf inner join tArchivosFactura taf ON tf.idFactura=taf.idFactura WHERE tf.idFactura = " + sIdFactura;
            //prueba servidor
            //sQuery = "SELECT tf.noFactura AS sNoFactura, taf.nomPDF AS sNombrePDF, 'ftp://127.0.0.1//nsi//' + taf.rutaPDF AS sRutaPDF, taf.nomXML AS sNombreXML, 'ftp://127.0.0.1//nsi//' + taf.rutaXML AS sRutaXML FROM tFactura tf inner join tArchivosFactura taf ON tf.idFactura=taf.idFactura WHERE tf.idFactura in (select idFactura from v_ListaIntegracionFacturas " + context.Request["sWhere"] + ") and idSubReferencia = " + sIdSubReferencia;

            //S3 
            //Se verifica si es archivo de factura Costo General Original   
            string sType = context.Request["sType"];
            if (sType == "8")
            { //Archivos Factura CG original

                sQuery = "SELECT REPLACE(taf.nomPDF,'.pdf','') AS sNoFactura, taf.nomPDF AS sNombrePDF, taf.rutaPDF_S3  AS sRutaPDF, taf.nomXML AS sNombreXML, taf.rutaXML_S3 AS sRutaXML FROM tFactura tf inner join tArchivoFacturaCG taf ON tf.idFactura=taf.idFactura WHERE tf.idFactura = " + sIdFactura;
            }
            else
            { //Archivos factura normal
                
                sQuery = "SELECT tf.noFactura AS sNoFactura, taf.nomPDF AS sNombrePDF,(CASE WHEN taf.rutaPDF_S3 IS NULL THEN (" + sDirectorio + "+taf.rutaPDF) ELSE taf.rutaPDF_S3 END)   AS sRutaPDF, taf.nomXML AS sNombreXML,(CASE WHEN taf.rutaXML_S3 IS NULL THEN (" + sDirectorio + "+taf.rutaXML) ELSE taf.rutaXML_S3 END)  AS sRutaXML FROM tFactura tf inner join tArchivosFactura taf ON tf.idFactura=taf.idFactura WHERE tf.idFactura = " + sIdFactura;
            }
        }
        else if (sIdGasto != null && sIdGasto != "")
        {
            //prueba local 
            //sQuery = "SELECT tf.noFactura AS sNoFactura, taf.nomPDF AS sNombrePDF, " + sDirectorio + " + taf.rutaPDF AS sRutaPDF, taf.nomXML AS sNombreXML, " + sDirectorio + " + taf.rutaXML AS sRutaXML FROM tFactura tf inner join tArchivosFactura taf ON tf.idFactura=taf.idFactura WHERE tf.idFactura in (select v.idFactura from " + sVista + " v" + context.Request["sWhere"] + ")";
            //prueba servidor
            //sQuery = "SELECT tf.noFactura AS sNoFactura, taf.nomPDF AS sNombrePDF, 'ftp://127.0.0.1//nsi//' + taf.rutaPDF AS sRutaPDF, taf.nomXML AS sNombreXML, 'ftp://127.0.0.1//nsi//' + taf.rutaXML AS sRutaXML FROM tFactura tf inner join tArchivosFactura taf ON tf.idFactura=taf.idFactura WHERE tf.idFactura in (select idFactura from v_ListaIntegracionFacturas " + context.Request["sWhere"] + ") and idSubReferencia = " + sIdSubReferencia;
            //S3
            sQuery = "SELECT tf.noFactura AS sNoFactura, taf.nomPDF AS sNombrePDF, (CASE WHEN taf.rutaPDF_S3 IS NULL THEN (" + sDirectorio + "+taf.rutaPDF) ELSE taf.rutaPDF_S3 END)    AS sRutaPDF, taf.nomXML AS sNombreXML, (CASE WHEN taf.rutaXML_S3 IS NULL THEN (" + sDirectorio + "+taf.rutaXML) ELSE taf.rutaXML_S3 END) AS sRutaXML FROM tFactura tf inner join tArchivosFactura taf ON tf.idFactura=taf.idFactura WHERE tf.idFactura in (select v.idFactura from " + sVista + " v" + context.Request["sWhere"] + ")";

        }
        else if (sIdSubReferencia != null && sIdSubReferencia != "")
        {
            //prueba local 
            //sQuery = "SELECT tf.noFactura AS sNoFactura, taf.nomPDF AS sNombrePDF, " + sDirectorio + " + taf.rutaPDF AS sRutaPDF, taf.nomXML AS sNombreXML, " + sDirectorio + " + taf.rutaXML AS sRutaXML FROM tFactura tf inner join tArchivosFactura taf ON tf.idFactura=taf.idFactura WHERE tf.idFactura in (select v.idFactura from " + sVista + " v" + context.Request["sWhere"] + ") and idSubReferencia = " + sIdSubReferencia;
            //prueba servidor
            //sQuery = "SELECT tf.noFactura AS sNoFactura, taf.nomPDF AS sNombrePDF, 'ftp://127.0.0.1//nsi//' + taf.rutaPDF AS sRutaPDF, taf.nomXML AS sNombreXML, 'ftp://127.0.0.1//nsi//' + taf.rutaXML AS sRutaXML FROM tFactura tf inner join tArchivosFactura taf ON tf.idFactura=taf.idFactura WHERE tf.idFactura in (select idFactura from v_ListaIntegracionFacturas " + context.Request["sWhere"] + ") and idSubReferencia = " + sIdSubReferencia;
            //S3
            sQuery = "SELECT tf.noFactura AS sNoFactura, taf.nomPDF AS sNombrePDF,(CASE WHEN taf.rutaPDF_S3 IS NULL THEN (" + sDirectorio + "+taf.rutaPDF) ELSE taf.rutaPDF_S3 END)    AS sRutaPDF, taf.nomXML AS sNombreXML, (CASE WHEN taf.rutaXML_S3 IS NULL THEN (" + sDirectorio + "+taf.rutaXML) ELSE taf.rutaXML_S3 END) AS sRutaXML FROM tFactura tf inner join tArchivosFactura taf ON tf.idFactura=taf.idFactura WHERE tf.idFactura in (select v.idFactura from " + sVista + " v" + context.Request["sWhere"] + ") and idSubReferencia = " + sIdSubReferencia;

        }
        else
        {
            //prueba local 
            //sQuery = "SELECT tf.noFactura AS sNoFactura, taf.nomPDF AS sNombrePDF, " + sDirectorio + " + taf.rutaPDF AS sRutaPDF, taf.nomXML AS sNombreXML, " + sDirectorio + " + taf.rutaXML AS sRutaXML FROM tFactura tf inner join tArchivosFactura taf ON tf.idFactura=taf.idFactura WHERE tf.idFactura in (select v.idFactura from " + sVista + " v" + context.Request["sWhere"] + ")";
            //prueba servidor
            //sQuery = "SELECT tf.noFactura AS sNoFactura, taf.nomPDF AS sNombrePDF, 'ftp://127.0.0.1//nsi//' + taf.rutaPDF AS sRutaPDF, taf.nomXML AS sNombreXML, 'ftp://127.0.0.1//nsi//' + taf.rutaXML AS sRutaXML FROM tFactura tf inner join tArchivosFactura taf ON tf.idFactura=taf.idFactura WHERE tf.idFactura in (select idFactura from v_ListaIntegracionFacturas " + context.Request["sWhere"] + ")";
            //S3
            sQuery = "SELECT tf.noFactura AS sNoFactura, taf.nomPDF AS sNombrePDF,(CASE WHEN taf.rutaPDF_S3 IS NULL THEN (" + sDirectorio + "+taf.rutaPDF) ELSE taf.rutaPDF_S3 END)   AS sRutaPDF, taf.nomXML AS sNombreXML, (CASE WHEN taf.rutaXML_S3 IS NULL THEN (" + sDirectorio + "+taf.rutaXML) ELSE taf.rutaXML_S3 END) AS sRutaXML FROM tFactura tf inner join tArchivosFactura taf ON tf.idFactura=taf.idFactura WHERE tf.idFactura in (select v.idFactura from " + sVista + " v" + context.Request["sWhere"] + ")";
        }

        if (isNotaCredito == "1")
        {

            objConexion.ejecutaRecuperaObjetoLista<Factura>(sQuery, arrAtributos, lstFactura);
            //Ciclo que crea los archivos .pdf y .xml de facturas
            for (int i = 0; i < lstFactura.Count; i++)
            {
                if (lstFactura[i].sRutaPDF.Contains("ftp://") )
                {
                    try
                    {
                        // C R E A C I Ó N  A R C H I V O  P D F  I N I C I O
                        string sRutaArchivo = context.Server.MapPath("../../Documentos/Factura/FacturaZIP/Facturas"+sFecha+"/" + lstFactura[i].sNoFactura + ".pdf");
                        string sRuta = "../../Documentos/Factura/FacturaZIP/Facturas"+sFecha+"/" + lstFactura[i].sNoFactura + ".pdf";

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

                        FtpWebRequest request = (FtpWebRequest)System.Net.WebRequest.Create(lstFactura[i].sRutaPDF);
                        request.Credentials = new NetworkCredential("ClientAdmin", "q6QQhDVheXLk8TheW");
                        request.Method = WebRequestMethods.Ftp.DownloadFile;
                        request.UsePassive = true;

                        using (MemoryStream stream = new MemoryStream())
                        {
                            ((FtpWebResponse)request.GetResponse()).GetResponseStream().CopyTo(stream);
                            System.IO.File.WriteAllBytes(sRutaArchivo, stream.ToArray());
                        }
                        // C R E A C I Ó N  A R C H I V O  P D F  F I N

                        if (lstFactura[i].sRutaXML != null)
                        {
                            // C R E A C I Ó N  A R C H I V O  X M L  I N I C I O

                            sRutaArchivo = context.Server.MapPath("../../Documentos/Factura/FacturaZIP/Facturas"+sFecha+"/" + lstFactura[i].sNoFactura + ".xml");
                            sRuta = "../../Documentos/Factura/FacturaZIP/Facturas"+sFecha+"/" + lstFactura[i].sNoFactura + ".xml";

                            if (!System.IO.File.Exists(sRutaArchivo))
                            {

                                using (StreamWriter obj_docTXT = new StreamWriter(sRutaArchivo))
                                {
                                    ///SE AGREGA LINEA
                                    obj_docTXT.WriteLine("Hello World!");
                                }
                            }
                            request = (FtpWebRequest)System.Net.WebRequest.Create(lstFactura[i].sRutaXML);
                            request.Credentials = new NetworkCredential("ClientAdmin", "q6QQhDVheXLk8TheW");
                            request.Method = WebRequestMethods.Ftp.DownloadFile;
                            request.UsePassive = true;

                            using (MemoryStream stream = new MemoryStream())
                            {
                                ((FtpWebResponse)request.GetResponse()).GetResponseStream().CopyTo(stream);
                                System.IO.File.WriteAllBytes(sRutaArchivo, stream.ToArray());
                            }

                        }
                        // C R E A C I Ó N  A R C H I V O  X M L  F I N
                    }
                    catch
                    {
                        bEncontroTodosLosArchivos = false;

                    }
                }
                else
                {
                    // se genera si es en s3
                    try {

                        ServicioS3 servicioS3 = new ServicioS3();
                        servicioS3.sRutaCarpetaDescarga =sPath;
                        servicioS3.sRutaFileS3 = lstFactura[i].sRutaPDF;
                        servicioS3.sNombreArchivo =  lstFactura[i].sNoFactura+".pdf";
                        servicioS3.fn_ServiciosS3(servicioS3, "Descargar");
                        bool ResPdf = servicioS3.bResultado;
                        if (!ResPdf)
                        {
                            bEncontroTodosLosArchivos = false;
                        }
                        if (lstFactura[i].sRutaXML != null)
                        {
                            servicioS3.sRutaFileS3 = lstFactura[i].sRutaXML;
                            servicioS3.sNombreArchivo = lstFactura[i].sNoFactura + ".xml";
                            servicioS3.fn_ServiciosS3(servicioS3, "Descargar");
                            bool ResXml = servicioS3.bResultado;
                            if (!ResXml)
                            {
                                bEncontroTodosLosArchivos = false;
                            }
                        }
                    }catch {
                        bEncontroTodosLosArchivos = false;
                    }

                }
            }
            ///generar nota credito archivos

            objConexion.ejecutaRecuperaObjetoLista<NotaCredito>(sQueryNC, arrAtributosNC, lstNotaCredito);
            //Ciclo que crea los archivos .pdf y .xml de notas de credito
            for (int i = 0; i < lstNotaCredito.Count; i++)
            {
                if (lstNotaCredito[i].sRutaPDF.Contains("ftp://"))
                {

                    try
                    {
                        // C R E A C I Ó N  A R C H I V O  P D F  I N I C I O
                        string sRutaArchivo = context.Server.MapPath("../../Documentos/Factura/FacturaZIP/Facturas"+sFecha+"/NotaCredito-" + lstNotaCredito[i].sNoNotaCredito + ".pdf");
                        string sRuta = "../../Documentos/Factura/FacturaZIP/Facturas"+sFecha+"/NotaCredito-" + lstNotaCredito[i].sNoNotaCredito + ".pdf";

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

                        FtpWebRequest request = (FtpWebRequest)System.Net.WebRequest.Create(lstNotaCredito[i].sRutaPDF);
                        request.Credentials = new NetworkCredential("ClientAdmin", "q6QQhDVheXLk8TheW");
                        request.Method = WebRequestMethods.Ftp.DownloadFile;
                        request.UsePassive = true;

                        using (MemoryStream stream = new MemoryStream())
                        {
                            ((FtpWebResponse)request.GetResponse()).GetResponseStream().CopyTo(stream);
                            System.IO.File.WriteAllBytes(sRutaArchivo, stream.ToArray());
                        }
                        // C R E A C I Ó N  A R C H I V O  P D F  F I N

                        if (lstNotaCredito[i].sRutaXML != null)
                        {
                            // C R E A C I Ó N  A R C H I V O  X M L  I N I C I O
                            sRutaArchivo = context.Server.MapPath("../../Documentos/Factura/FacturaZIP/Facturas"+sFecha+"/NotaCredito-" + lstNotaCredito[i].sNoNotaCredito + ".xml");
                            sRuta = "../../Documentos/Factura/FacturaZIP/Facturas"+sFecha+"/NotaCredito-" + lstNotaCredito[i].sNoNotaCredito + ".xml";

                            if (!System.IO.File.Exists(sRutaArchivo))
                            {

                                using (StreamWriter obj_docTXT = new StreamWriter(sRutaArchivo))
                                {
                                    ///SE AGREGA LINEA
                                    obj_docTXT.WriteLine("Hello World!");
                                }
                            }
                            request = (FtpWebRequest)System.Net.WebRequest.Create(lstNotaCredito[i].sRutaXML);
                            request.Credentials = new NetworkCredential("ClientAdmin", "q6QQhDVheXLk8TheW");
                            request.Method = WebRequestMethods.Ftp.DownloadFile;
                            request.UsePassive = true;

                            using (MemoryStream stream = new MemoryStream())
                            {
                                ((FtpWebResponse)request.GetResponse()).GetResponseStream().CopyTo(stream);
                                System.IO.File.WriteAllBytes(sRutaArchivo, stream.ToArray());
                            }

                        }
                        // C R E A C I Ó N  A R C H I V O  X M L  F I N
                    }
                    catch
                    {
                        bEncontroTodosLosArchivos = false;
                    }
                }
                else
                {
                    // se genera si es en s3
                    try {

                        ServicioS3 servicioS3 = new ServicioS3();
                        servicioS3.sRutaCarpetaDescarga =sPath;
                        servicioS3.sRutaFileS3 = lstNotaCredito[i].sRutaPDF;
                        servicioS3.sNombreArchivo ="NotaCredito-"+  lstNotaCredito[i].sNoNotaCredito+".pdf";
                        servicioS3.fn_ServiciosS3(servicioS3, "Descargar");
                        bool ResPdf = servicioS3.bResultado;
                        if (!ResPdf)
                        {
                            bEncontroTodosLosArchivos = false;
                        }
                        if (lstNotaCredito[i].sRutaXML != null)
                        {
                            servicioS3.sRutaFileS3 = lstNotaCredito[i].sRutaXML;
                            servicioS3.sNombreArchivo = "NotaCredito-" + lstNotaCredito[i].sNoNotaCredito + ".xml";
                            servicioS3.fn_ServiciosS3(servicioS3, "Descargar");
                            bool ResXml = servicioS3.bResultado;
                            if (!ResXml)
                            {
                                bEncontroTodosLosArchivos = false;
                            }
                        }
                    }catch {
                        bEncontroTodosLosArchivos = false;
                    }

                }

            }

            //
            objFactura.sRuta = sRutaZIP;
            if (!File.Exists(sRutaZIP))
            {
                objFactura.sMensaje = "Se ha generado correctamente el ZIP";
                objFactura.iResultado = 1;
            }
            else
            {
                objFactura.sMensaje = "Ocurrió un error al generar el ZIP";
                objFactura.iResultado = 2;
            }
            //Do the operation as required
            //Devuelve la ruta como respuesta a la llamada ajax
            System.Web.Script.Serialization.JavaScriptSerializer javaScriptSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            string returnRes = javaScriptSerializer.Serialize(objFactura);
            context.Response.ContentType = "text/html";
            context.Response.Write(returnRes);

            //Creación del ZIP
            ArchivoZip objArchivoZIP = new ArchivoZip();
            objArchivoZIP.fn_ComprimirCarpetaZIP(sPath, "Facturas"+sFecha, "Factura/FacturaZIP");

            ////Eliminación de todos los archivos de la carpeta
            //string[] ficherosCarpeta = Directory.GetFiles(sRutaCarpeta);
            //foreach (string ficheroActual in ficherosCarpeta)
            //{
            //    File.Delete(ficheroActual);
            //}
            try
            {
                if (Directory.Exists(sRutaCarpeta))
                {
                    Directory.Delete(sRutaCarpeta, true);
                }
            }
            catch
            {
                //Si hay errores que no afecte en la descarga
            }


        }
        else
        {// inicio descargar zip facturas 

            objConexion.ejecutaRecuperaObjetoLista<Factura>(sQuery, arrAtributos, lstFactura);

            //Ciclo que crea los archivos .pdf y .xml
            for (int i = 0; i < lstFactura.Count; i++)
            {
                if (lstFactura[i].sRutaPDF.Contains("ftp://"))
                {

                    #region codigo_ftp
                    // C R E A C I Ó N  A R C H I V O  P D F  I N I C I O
                    string sRutaArchivo = context.Server.MapPath("../../Documentos/Factura/FacturaZIP/Facturas"+sFecha+"/" + lstFactura[i].sNoFactura + ".pdf");
                    string sRuta = "../../Documentos/FacturaZIP/Facturas"+sFecha+"/" + lstFactura[i].sNoFactura + ".pdf";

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

                    FtpWebRequest request = (FtpWebRequest)System.Net.WebRequest.Create(lstFactura[i].sRutaPDF);
                    request.Credentials = new NetworkCredential("ClientAdmin", "q6QQhDVheXLk8TheW");
                    request.Method = WebRequestMethods.Ftp.DownloadFile;
                    request.UsePassive = true;
                    try
                    {
                        using (MemoryStream stream = new MemoryStream())
                        {
                            ((FtpWebResponse)request.GetResponse()).GetResponseStream().CopyTo(stream);
                            System.IO.File.WriteAllBytes(sRutaArchivo, stream.ToArray());
                        }

                    }
                    catch (Exception ex)
                    {
                        bEncontroTodosLosArchivos = false;
                        string sError = lstFactura[i].sNoFactura + "|" + ex.Message + "|";
                        System.IO.File.Delete(sRutaArchivo);
                    }
                    // C R E A C I Ó N  A R C H I V O  P D F  F I N

                    if (lstFactura[i].sRutaXML != null)
                    {
                        // C R E A C I Ó N  A R C H I V O  X M L  I N I C I O

                        sRutaArchivo = context.Server.MapPath("../../Documentos/Factura/FacturaZIP/Facturas"+sFecha+"/" + lstFactura[i].sNoFactura + ".xml");
                        sRuta = "../../Documentos/Factura/FacturaZIP/Facturas"+sFecha+"/" + lstFactura[i].sNoFactura + ".xml";

                        if (!System.IO.File.Exists(sRutaArchivo))
                        {

                            using (StreamWriter obj_docTXT = new StreamWriter(sRutaArchivo))
                            {
                                ///SE AGREGA LINEA
                                obj_docTXT.WriteLine("Hello World!");
                            }
                        }
                        request = (FtpWebRequest)System.Net.WebRequest.Create(lstFactura[i].sRutaXML);
                        request.Credentials = new NetworkCredential("ClientAdmin", "q6QQhDVheXLk8TheW");
                        request.Method = WebRequestMethods.Ftp.DownloadFile;
                        request.UsePassive = true;
                        try
                        {
                            using (MemoryStream stream = new MemoryStream())
                            {
                                ((FtpWebResponse)request.GetResponse()).GetResponseStream().CopyTo(stream);
                                System.IO.File.WriteAllBytes(sRutaArchivo, stream.ToArray());
                            }

                        }
                        catch (Exception ex)
                        {
                            bEncontroTodosLosArchivos = false;
                            string sError = lstFactura[i].sNoFactura + "|" + ex.Message + "|";
                            System.IO.File.Delete(sRutaArchivo);
                        }

                    }
                    // C R E A C I Ó N  A R C H I V O  X M L  F I N
                    #endregion
                }
                else
                {
                    try {

                        ServicioS3 servicioS3 = new ServicioS3();
                        servicioS3.sRutaCarpetaDescarga =sPath;
                        servicioS3.sRutaFileS3 = lstFactura[i].sRutaPDF;
                        servicioS3.sNombreArchivo =  lstFactura[i].sNoFactura+".pdf";
                        servicioS3.fn_ServiciosS3(servicioS3, "Descargar");
                        bool ResPdf = servicioS3.bResultado;
                        if (!ResPdf)
                        {
                            bEncontroTodosLosArchivos = false;
                        }
                        if (lstFactura[i].sRutaXML != null)
                        {
                            servicioS3.sRutaFileS3 = lstFactura[i].sRutaXML;
                            servicioS3.sNombreArchivo = lstFactura[i].sNoFactura + ".xml";
                            servicioS3.fn_ServiciosS3(servicioS3, "Descargar");
                            bool ResXml = servicioS3.bResultado;
                            if (!ResXml)
                            {
                                bEncontroTodosLosArchivos = false;
                            }
                        }
                    }catch {
                        bEncontroTodosLosArchivos = false;
                    }
                }
            }
            objFactura.sRuta = sRutaZIP;
            if (!File.Exists(sRutaZIP))
            {
                objFactura.sMensaje = "Se ha generado correctamente el ZIP";
                objFactura.iResultado = 1;
            }
            else
            {
                objFactura.sMensaje = "Ocurrió un error al generar el ZIP";
                objFactura.iResultado = 2;
            }

            if (!bEncontroTodosLosArchivos)
            {
                objFactura.sMensaje = "Se ha generado el ZIP, pero no se han ubicado todos los archivos.";
                objFactura.iResultado = 1;
            }
            //Do the operation as required
            //Devuelve la ruta como respuesta a la llamada ajax
            System.Web.Script.Serialization.JavaScriptSerializer javaScriptSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            string returnRes = javaScriptSerializer.Serialize(objFactura);
            context.Response.ContentType = "text/html";
            context.Response.Write(returnRes);

            //Creación del ZIP
            ArchivoZip objArchivoZIP = new ArchivoZip();
            objArchivoZIP.fn_ComprimirCarpetaZIP(sPath, "Facturas"+sFecha, "Factura/FacturaZIP");

            ////Eliminación de todos los archivos de la carpeta
            //string[] ficherosCarpeta = Directory.GetFiles(sRutaCarpeta);
            //foreach (string ficheroActual in ficherosCarpeta)
            //{
            //    File.Delete(ficheroActual);
            //}
            try
            {
                if (Directory.Exists(sRutaCarpeta))
                {
                    Directory.Delete(sRutaCarpeta, true);
                }
            }
            catch
            {
                //Si hay errores que no afecte en la descarga
            }




        }
    }
    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

}
