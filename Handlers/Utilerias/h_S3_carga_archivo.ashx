<%@ WebHandler Language="C#" Class="h_S3_carga_archivo" %>

using System;
using System.Web;

public class h_S3_carga_archivo: IHttpHandler {

    public void ProcessRequest (HttpContext context) {
        context.Response.ContentType = "text/plain";
        CargaArchivo obj_cargaArchivo = new CargaArchivo();
        HttpPostedFile archivo = context.Request.Files["file"];
        ServicioS3 servicioS3 = new ServicioS3();

        string sNombreArchivo = context.Request["nombre"].ToString();
        string carpeta = context.Request["carpeta"].ToString();
        string sTipo=context.Request["tipo"].ToString() ;
        //se buscan las rutas donde se va almacenar de manera local(sRutaArchivoLocal) y en en S3(sRutaDestinoBucketS3)
        servicioS3.fn_BuscarRutasMover(servicioS3,sTipo);

        //se crea la ruta completa del archivo
        //string sRutaInicial = HttpContext.Current.Server.MapPath("~\\Documentos\\");
        //string sRutaInicial = servicioS3.sRutaArchivoLocal;
        string sRuta = servicioS3.sRutaArchivoLocal + carpeta;

        //se comprueba si existe el repositrio si no lo crea
        if (!System.IO.Directory.Exists(sRuta))
        {
            System.IO.Directory.CreateDirectory(sRuta);
        }
        // se guarda el archivo en la aplicacion 
        sNombreArchivo = sNombreArchivo + System.IO.Path.GetExtension(archivo.FileName.ToString());
        sRuta = sRuta +"\\"+ sNombreArchivo;
        archivo.SaveAs(sRuta);



        // se asigna la direccion locoal del archivo
        servicioS3.sRutaArchivoLocal = sRuta;
        // se asigna la rutadon de se quiere guardar en el s3
        servicioS3.sRutaDestinoBucketS3 += carpeta+"/";
        servicioS3.sNombreArchivo = sNombreArchivo;
        //se guarda el archivo en s3 "Mover"
        servicioS3.fn_ServiciosS3(servicioS3,"Mover");
        // se comprueba la accion de mover al s3
        if(servicioS3.bResultado == false){
            obj_cargaArchivo.iResultado = 0;
            obj_cargaArchivo.sMensaje = "No se pudo cargar el archivo";

        }
        else
        {
            obj_cargaArchivo.iResultado = 1;
            obj_cargaArchivo.sMensaje = "Archivo cargado correctamente.";
        }

        //seregresal el objeto obj_cargaArchivo con el resultado y el mensaje 
        System.Web.Script.Serialization.JavaScriptSerializer javaScriptSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
        string returnRes = javaScriptSerializer.Serialize(obj_cargaArchivo);
        context.Response.ContentType = "text/html";
        context.Response.Write(returnRes);
    }

    public bool IsReusable {
        get {
            return false;
        }
    }

}