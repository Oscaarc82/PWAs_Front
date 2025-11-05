<%@ WebHandler Language="C#" Class="h_S3_mostar_archivo" %>

using System;
using System.Web;
using System.IO;


public class h_S3_mostar_archivo : IHttpHandler {

    public void ProcessRequest(HttpContext context)
    {

        int iIdObjeto = 0;
        string sTipoArchivo = context.Request["sTipoArchivo"].ToString();
        string sTipo= context.Request["sTipo"].ToString();
        ServicioS3 servicioS3 = new ServicioS3();
        string sRuta = "";

        //Se obtiene el id
        if (esEntero(context.Request["sIdentificador"].ToString()))
        {
            iIdObjeto = int.Parse(context.Request["sIdentificador"].ToString());
        }
        else
        {
            //objeto para desencriptar el idSubReferencia
            Security secId = new Security(context.Request["sIdentificador"].ToString());
            iIdObjeto = int.Parse(secId.DesEncriptar());
        }

        servicioS3.fn_BuscarRutasMostrar(servicioS3,iIdObjeto,sTipo,sTipoArchivo);
        if (servicioS3.bResultado == true){
               
            sRuta = servicioS3.sRutaCarpetaDescargaVirtual+servicioS3.sNombreArchivo;

                // se verifica si existe el archivo para no crear otro con terminacion numerica(1), por el uso del doble click
            if (!File.Exists(servicioS3.sRutaCarpetaDescarga+servicioS3.sNombreArchivo)){
                servicioS3.fn_ServiciosS3(servicioS3,"Descargar");
            }
           

            if (servicioS3.bResultado == false){
                sRuta = "0";
            }
        }
        else { sRuta = "0";}

        System.Web.Script.Serialization.JavaScriptSerializer javaScriptSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
        string returnRes = javaScriptSerializer.Serialize(sRuta);
        context.Response.ContentType = "text/html";
        context.Response.Write(returnRes);

    }
    public bool IsReusable {
        get {
            return false;
        }
    }
    public static bool esEntero(string sString)
    {
        try
        {
            int.Parse(sString);
            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
    }

}