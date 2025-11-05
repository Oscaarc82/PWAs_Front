<%@ WebHandler Language="C#" Class="h_descargarFacturaTimbradorZIP" %>

using System;
using System.Web;
using System.IO;
using System.Collections.Generic;
using System.Net;
using iTextSharp.text;
using iTextSharp.text.pdf;

public class h_descargarFacturaTimbradorZIP : IHttpHandler
{

    public void ProcessRequest(HttpContext context)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        Factura objFactura = new Factura();
        //Se crea la lista
        List<Factura> lstFactura = new List<Factura>();
        string sPath = context.Server.MapPath("../../Documentos/FacturaTimbrador/FacturaZIP/FacturaZIP/");
        string sRutaZIP = "../../Documentos/FacturaTimbrador/FacturaZIP/FacturasZIP.zip";
        string sWhere = context.Request["sWhere"];
        string sIdFacturaTimbrador = "";

        if (!Directory.Exists(sPath))
        {
            Directory.CreateDirectory(sPath);
        }

        //ruta que se retornará
        objFactura.sRuta = sRutaZIP;

        //Comprueba que el id de factura no venga encriptado
        if (context.Request["sIdFacturaTimbrador"] != null)
        {
            Security secIdFactura = new Security(context.Request["sIdFacturaTimbrador"]);
            sIdFacturaTimbrador = secIdFactura.DesEncriptar();
        }

        //SE OBTIENEN ARCHIVOS DEL S3
        ServicioS3 servicioS3 = new ServicioS3();
        string sRuta=sRutaZIP;
        int iIdFacturaTimbrador = int.Parse(sIdFacturaTimbrador);

        //Archivo PDF
        servicioS3.fn_BuscarRutasMostrar(servicioS3,iIdFacturaTimbrador,"CuentaGastos","PDF_ZIP");
        if (servicioS3.bResultado == true)
        {
            // se verifica si existe el archivo para no crear otro con terminacion numerica(1), por el uso del doble click
            if (!File.Exists(servicioS3.sRutaCarpetaDescarga + servicioS3.sNombreArchivo))
            {
                servicioS3.fn_ServiciosS3(servicioS3, "Descargar");
            }

            if (servicioS3.bResultado == false)
            {
                sRuta = "0";
            }
        }
        else
        {
            sRuta = "0";
        }
        //Archivo XML
        servicioS3.fn_BuscarRutasMostrar(servicioS3,iIdFacturaTimbrador,"CuentaGastos","XML_ZIP");
        if (servicioS3.bResultado == true)
        {
            // se verifica si existe el archivo para no crear otro con terminacion numerica(1), por el uso del doble click
            if (!File.Exists(servicioS3.sRutaCarpetaDescarga + servicioS3.sNombreArchivo))
            {
                servicioS3.fn_ServiciosS3(servicioS3, "Descargar");
            }

            if (servicioS3.bResultado == false)
            {
                sRuta = "0";
            }
        }
        else
        {
            sRuta = "0";
        }

        if (!File.Exists(sRuta))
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
        objArchivoZIP.fn_ComprimirCarpetaZIP(sPath, "FacturasZIP", "FacturaTimbrador/FacturaZIP");
        try
        {
            ////Eliminación de todos los archivos de la carpeta
            string[] ficherosCarpeta = Directory.GetFiles(sPath);
            foreach (string ficheroActual in ficherosCarpeta)
                File.Delete(ficheroActual);
        }
        catch
        {
            //La eliminacion no afecta la descarga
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
