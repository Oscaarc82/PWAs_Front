using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CargaS3Amazon;
using System.IO;





/// <summary>
/// Descripción breve de ServicioS3
/// </summary>
public class ServicioS3
{

    private string sBucketName { get; set; }
    private string sAccessKeyID { get; set; }
    private string sSecretAccessKey { get; set; }
    public string sMensaje { get; set; }
    public bool bResultado { get; set; }
    public string sRutaFileS3 { get; set; }
    public string sRutaCarpetaDescarga { get; set; }
    public string sRutaCarpetaDescargaVirtual { get; set; }
    public string sRutaArchivoDescargado { get; set; }
    public string sNombreArchivo { get; set; }
    public string sRutaArchivoLocal { get; set; }
    public string sRutaDestinoBucketS3 { get; set; }
    public int iIdentificador { get; set; }



    public ServicioS3()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    private void fn_InstanciarClaves(ServicioS3 S3)
    {
        try
        {
            Conexion objconexion = new Conexion();
            List<string> Datos;
            string sQuery = "select nomBucket,llaveAcceso,claveAcceso from tAccesosAWS;";
            Datos = objconexion.ejecutarConsultaRegistroMultiples(sQuery);

            if (Datos[0] == "1")
            {
                if (Datos.Count == 4)
                {
                    Security DesAcces = new Security(Datos[2].ToString());
                    Security DeSecret = new Security(Datos[3].ToString());
                    S3.sBucketName = Datos[1];
                    S3.sAccessKeyID = DesAcces.DesEncriptar();
                    S3.sSecretAccessKey = DeSecret.DesEncriptar();
                    S3.bResultado = true;
                    S3.sMensaje = "Las claves se asignaron";
                }
                else
                {
                    S3.bResultado = false;
                    S3.sMensaje = "Error al consultar las claves";
                }
            }
            else
            {
                S3.bResultado = false;
                S3.sMensaje = "Error al consultar las claves";
            }
        }
        catch (Exception ex)
        {
            S3.bResultado = false;
            S3.sMensaje = "Error inesperado: " + ex.Message;
        }
    }


    private string fn_DescargarArchivo(ServicioS3 S3)
    {
        string rutafinal = "";
        try
        {

            //s3.sRutaFileS3,s3.sRutaCarpetaDescarga,S3.sNombreArchivo
            S3.fn_InstanciarClaves(S3);
            S3_Eventos servicioS3 = new S3_Eventos(S3.sBucketName, S3.sAccessKeyID, S3.sSecretAccessKey);
            bool Existe = servicioS3.S3_ExisteObjeto(S3.sRutaFileS3);
            if (Existe)
            {
                rutafinal = servicioS3.S3_DescargarFileLocal(S3.sRutaFileS3, S3.sRutaCarpetaDescarga + "/" + S3.sNombreArchivo);

                S3.bResultado = true;
                S3.sMensaje = "El archivo se descargo con éxito";
            }
            else
            {
                S3.bResultado = false;
                S3.sMensaje = "El archivo no existe";
            }

        }
        catch (Exception ex)
        {
            S3.bResultado = false;
            S3.sMensaje = "Error innesperado: " + ex.Message;

        }
        return rutafinal;
    }

    private void fn_MoverArchivo(ServicioS3 S3,bool bTags)
    {
        try
        {
            // se instancain las claves de Buket
            S3.fn_InstanciarClaves(S3);
            S3_Eventos servicioS3 = new S3_Eventos(S3.sBucketName, S3.sAccessKeyID, S3.sSecretAccessKey);
            bool respuesta;
            // se valida si es para enviar con Tags
            if (bTags == false)
            {
                respuesta = servicioS3.S3_EnviarArchivo(S3.sRutaArchivoLocal, S3.sRutaDestinoBucketS3, S3.sNombreArchivo);
            }
            else
            {
                List<S3_Eventos.TagsArchivo> LstTagsS3 = new List<S3_Eventos.TagsArchivo> { new S3_Eventos.TagsArchivo {Key="NADSI",Value="NADSI" }};
                respuesta = servicioS3.S3_EnviarArchivo(S3.sRutaArchivoLocal, S3.sRutaDestinoBucketS3, S3.sNombreArchivo, LstTagsS3);
            }

            bool Existe = servicioS3.S3_ExisteObjeto(S3.sRutaDestinoBucketS3 + S3.sNombreArchivo);
            // se valida que se movio con exito y si exite en el Buket de acuwerdo con la ruta
            if (respuesta && Existe)
            {
                S3.bResultado = true;
                S3.sMensaje = "El archivo se movio con éxito";
            }
            else
            {
                S3.bResultado = false;
                S3.sMensaje = "El archivo no se movio al almacenamiento";
            }
        }
        catch (Exception ex)
        {
            S3.bResultado = false;
            S3.sMensaje = "Error innesperado: " + ex.Message;
        }
    }
    /// <summary>
    /// Funcion que permite descargar o mover un archivo del S3 de acuerdo 
    /// al tipo de operacion que se indica ("Mover","Descargar")
    /// </summary>
    /// <param name="S3"></param>
    /// <param name="TipoOperacion"></param>
    public void fn_ServiciosS3(ServicioS3 S3, string TipoOperacion, bool bTags = false)
    {
        switch (TipoOperacion)
        {
            case "Mover":
                if ((S3.sNombreArchivo == "" && S3.sRutaArchivoLocal == "" && S3.sRutaDestinoBucketS3 == "") || (S3.sNombreArchivo == null && S3.sRutaArchivoLocal == null && S3.sRutaDestinoBucketS3 == null))
                {
                    S3.sMensaje = "No se puede realizar la acción de Mover: Datos incompletos";
                    S3.bResultado = false;
                }
                else
                {
                    S3.fn_MoverArchivo(S3, bTags);
                }

                break;
            case "Descargar":
                if ((S3.sRutaFileS3 == "" && S3.sRutaCarpetaDescarga == "" && S3.sNombreArchivo == "") || (S3.sNombreArchivo == null && S3.sRutaFileS3 == null && S3.sRutaCarpetaDescarga == null))
                {
                    S3.sMensaje = "No se puede realizar la acción de Descargar: Datos incompletos";
                    S3.bResultado = false;
                }
                else
                {
                    S3.fn_DescargarArchivo(S3);
                }
                break;
        }
    }
    /// <summary>
    /// Método que permite buscar las rutas que se van a cargar al S3
    /// </summary>
    /// <param name="S3"></param>
    /// <param name="sTipo"></param>
    public void fn_BuscarRutasMover(ServicioS3 S3, string sTipo)
    {
        switch (sTipo)
        {
            case "Cliente":
                S3.sRutaArchivoLocal = HttpContext.Current.Server.MapPath("~\\Documentos\\ArchivosClientes\\");
                S3.sRutaDestinoBucketS3 = "Configuracion/Cliente/";
                break;
            case "ComplementoPago":
                S3.sRutaArchivoLocal = HttpContext.Current.Server.MapPath("~\\Documentos\\ComplementoPago\\");
                S3.sRutaDestinoBucketS3 = "ComplementoPago/";
                break;
            case "CuentaGastos":
                S3.sRutaArchivoLocal = HttpContext.Current.Server.MapPath("~\\Documentos\\OrdenesVenta\\");
                S3.sRutaDestinoBucketS3 = "Facturacion/CuentaGastos/";
                break;
            case "Factura":
                S3.sRutaArchivoLocal = HttpContext.Current.Server.MapPath("~\\Documentos\\Factura\\");
                S3.sRutaDestinoBucketS3 = "Facturas/";
                break;
            case "NotaCredito":
                S3.sRutaArchivoLocal = HttpContext.Current.Server.MapPath("~\\Documentos\\NotasCredito\\");
                S3.sRutaDestinoBucketS3 = "NotasCredito/";
                break;
            case "SolicitudTrans":
                S3.sRutaArchivoLocal = HttpContext.Current.Server.MapPath("~\\Documentos\\SolicitudTransferencia\\");
                S3.sRutaDestinoBucketS3 = "SolTransferencia/";
                break;
            default:
                S3.bResultado = false;
                S3.sMensaje = "Indique un valor para sTipo correcto";
                break;

        }
    }
    /// <summary>
    /// Permite buscar las rutas y el nombre del archivo que se desea mostrar
    /// </summary>
    /// <param name="S3"></param>
    /// <param name="iIdentificador"></param>
    /// <param name="sTipo"></param>
    /// <param name="sTipoArchivo"></param>
    public void fn_BuscarRutasMostrar(ServicioS3 S3, int iIdentificador, string sTipo, string sTipoArchivo)
    {
        try
        {
            switch (sTipo)
            {
                case "Cliente":
                    #region Cliente
                    // la lista que almacenara la direccion del archivo en el s3 y el nombre con el que se va a mostar
                    List<string> lstRespuesta;
                    //en ves de ser PDF O XML se busca la constancia o otro tipo de archivo
                    switch (sTipoArchivo)
                    {
                        case "CSF":
                            sTipoArchivo = "nombre_CSF_PDF";
                            break;
                        case "CRZ":
                            sTipoArchivo = "nombre_CRZ_PDF";
                            break;
                        case "CDF":
                            sTipoArchivo = "nombre_CDF_PDF";
                            break;
                        case "OTRO1":
                            sTipoArchivo = "nombre_OTRO1_PDF";
                            break;
                        case "OTRO2":
                            sTipoArchivo = "nombre_OTRO2_PDF";
                            break;

                    }
                    //Se instancia la conexión
                    Conexion objConexion = new Conexion();
                    //Se crea la consulta
                    string sQuery = "SELECT ruta_S3 + " + sTipoArchivo + " +'.pdf' AS sRuta ," + sTipoArchivo + "+'.pdf' as sNombre from tArchivosCliente where idCliente='" + iIdentificador + "';";
                    lstRespuesta = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
                    // si se consulto bien 
                    if (lstRespuesta[0] == "1")
                    {
                        // si cuenta con los 2 datos
                        if (lstRespuesta.Count == 3)
                        {
                            //ruta del archivo en el s3
                            S3.sRutaFileS3 = lstRespuesta[1];
                            // ruta vistual y fisica
                            S3.sRutaCarpetaDescargaVirtual = "../../Documentos/Factura/";
                            S3.sRutaCarpetaDescarga = HttpContext.Current.Server.MapPath(S3.sRutaCarpetaDescargaVirtual);
                            //nombre del archivo para mostar
                            S3.sNombreArchivo = lstRespuesta[2];
                            // resultados
                            S3.bResultado = true;
                            S3.sMensaje = "Se consulto con éxito";
                        }
                        else
                        {
                            S3.bResultado = false;
                            S3.sMensaje = "Error al consultar";
                        }

                    }
                    else
                    {
                        S3.bResultado = false;
                        S3.sMensaje = "Error al consultar";
                    }
                    #endregion
                    break;
                case "ComplementoPago":
                    #region ComplementoPago
                    Conexion objConexion2 = new Conexion();
                    //Se crea la consulta
                    string sQuery2 = "SELECT ruta_S3 AS sRuta ,nomPDF as sNombreP,nomXML as sNombreX from tArchivosComplementoPago where idComplementoPago='" + iIdentificador + "';";
                    lstRespuesta = objConexion2.ejecutarConsultaRegistroMultiples(sQuery2);
                    // si se consulto bien
                    if (lstRespuesta[0] == "1")
                    {
                        // si cunta con los 2 datos
                        if (lstRespuesta.Count == 4)
                        {
                            switch (sTipoArchivo)
                            {
                                case ".pdf":
                                    //ruta del archivo en el s3
                                    S3.sRutaFileS3 = lstRespuesta[1] + ".pdf";
                                    //nombre del archivo para mostar
                                    S3.sNombreArchivo = lstRespuesta[2];
                                    break;
                                case ".xml":
                                    //ruta del archivo en el s3
                                    S3.sRutaFileS3 = lstRespuesta[1] + ".xml";
                                    //nombre del archivo para mostar
                                    S3.sNombreArchivo = lstRespuesta[3];
                                    break;
                                case ".pdf_ws":
                                    //ruta del archivo en el s3
                                    S3.sRutaFileS3 = lstRespuesta[1] + ".pdf";
                                    //nombre del archivo para mostar
                                    S3.sNombreArchivo = lstRespuesta[2];
                                    break;
                                case ".xml_ws":
                                    //ruta del archivo en el s3
                                    S3.sRutaFileS3 = lstRespuesta[1] + ".xml";
                                    //nombre del archivo para mostar
                                    S3.sNombreArchivo = lstRespuesta[3];
                                    break;
                            }

                            //ruta vistual y fisica
                            if (sTipoArchivo == ".pdf_ws" || sTipoArchivo == ".xml_ws")
                            {
                                S3.sRutaCarpetaDescargaVirtual = "../Documentos/";
                            }
                            else
                            {
                                S3.sRutaCarpetaDescargaVirtual = "../../Documentos/";
                            }
                            S3.sRutaCarpetaDescarga = HttpContext.Current.Server.MapPath(S3.sRutaCarpetaDescargaVirtual);
                            // resultados
                            S3.bResultado = true;
                            S3.sMensaje = "Se consulto con éxito";
                        }
                        else
                        {
                            S3.bResultado = false;
                            S3.sMensaje = "Error al consultar";
                        }

                    }
                    else
                    {
                        S3.bResultado = false;
                        S3.sMensaje = "Error al consultar";
                    }
                    break;
                #endregion
                
                case "CuentaGastos":
                    #region Cuenta Gastos
                    // la lista que almacenara la direccion del archivo en el s3 y el nombre con el que se va a mostar
                    List<string> lstRespuestaCG;

                    //Se instancia la conexión
                    Conexion objConexionCG = new Conexion();

                    string sQueryCG = "";
                    //Se verifica que tipo de archivo es
                    if (sTipoArchivo == "PDF" || sTipoArchivo == "PDF_ZIP" || sTipoArchivo == "PDF_WS")
                    { //Se crea la consulta para PDF
                        sQueryCG = "SELECT ruta_S3 +'/'+ nomPDF  AS sRuta, nomPDF as sNombre from tArchivosFacturaTimbrador where idFacturaTimbrador = " + iIdentificador + ";";

                    }
                    if (sTipoArchivo == "XML" || sTipoArchivo == "XML_ZIP" || sTipoArchivo == "XML_WS")
                    { //Se crea la consulta para PDF
                        sQueryCG = "SELECT ruta_S3 +'/'+ nomXML  AS sRuta, nomXML as sNombre from tArchivosFacturaTimbrador where idFacturaTimbrador = " + iIdentificador + ";";

                    }

                    lstRespuestaCG = objConexionCG.ejecutarConsultaRegistroMultiples(sQueryCG);
                    // si se consulto bien 
                    if (lstRespuestaCG[0] == "1")
                    {
                        // si cuenta con los 2 datos
                        if (lstRespuestaCG.Count == 3)
                        {
                            //ruta del archivo en el s3
                            S3.sRutaFileS3 = lstRespuestaCG[1];

                            //Se valida cual direccion debe tomar
                            if (sTipoArchivo == "PDF" || sTipoArchivo == "XML")
                            {
                                // ruta virtual
                                S3.sRutaCarpetaDescargaVirtual = "../../Documentos/FacturaTimbrador/";
                            }
                            else if (sTipoArchivo == "PDF_ZIP" || sTipoArchivo == "XML_ZIP")
                            {
                                // ruta virtual
                                S3.sRutaCarpetaDescargaVirtual = "../../Documentos/FacturaTimbrador/FacturaZIP/FacturaZIP/";
                            }
                            else if (sTipoArchivo == "PDF_WS" || sTipoArchivo == "XML_WS")
                            { // ruta virtual 
                                S3.sRutaCarpetaDescargaVirtual = "../Documentos/FacturaTimbrador/";
                            }

                            // ruta fisica
                            S3.sRutaCarpetaDescarga = HttpContext.Current.Server.MapPath(S3.sRutaCarpetaDescargaVirtual);
                            //nombre del archivo para mostar
                            S3.sNombreArchivo = lstRespuestaCG[2];
                            // resultados
                            S3.bResultado = true;
                            S3.sMensaje = "Se consulto con éxito";
                        }
                        else
                        {
                            S3.bResultado = false;
                            S3.sMensaje = "Error al consultar";
                        }

                    }
                    else
                    {
                        S3.bResultado = false;
                        S3.sMensaje = "Error al consultar";
                    }

                    break;
                #endregion
                case "Factura":
                    #region Factura
                    Conexion objConexionf = new Conexion();
                    string sQueryF = "";
                    if (sTipoArchivo == "pdf" || sTipoArchivo == "PDF_WS")
                    {
                        sQueryF = "select ta.rutaPDF_S3 as sRuta, tf.noFactura+'.pdf' as sNombre from tArchivosFactura ta inner join tFactura tf on tf.idFactura=ta.idFactura where ta.idFactura='" + iIdentificador + "';";
                    }
                    else
                    {
                        sQueryF = "select ta.rutaXML_S3 as sRuta, tf.noFactura+'.xml' as sNombre from tArchivosFactura ta inner join tFactura tf on tf.idFactura=ta.idFactura where ta.idFactura='" + iIdentificador + "';";
                    }
                    // la lista que almacenara la direccion del archivo en el s3 y el nombre con el que se va a mostar
                    List<string> lstRespuestaF;

                    lstRespuestaF = objConexionf.ejecutarConsultaRegistroMultiples(sQueryF);
                    // si se consulto bien 
                    if (lstRespuestaF[0] == "1")
                    {
                        // si cuenta con los 2 datos
                        if (lstRespuestaF.Count == 3)
                        {
                            //ruta del archivo en el s3
                            S3.sRutaFileS3 = lstRespuestaF[1];
                            // ruta vistual y fisica
                            if (sTipoArchivo == "PDF_WS" || sTipoArchivo == "XML_WS")
                            {
                                S3.sRutaCarpetaDescargaVirtual = "../Documentos/";
                            }
                            else
                            { //pdf o xml
                                S3.sRutaCarpetaDescargaVirtual = "../../Documentos/";
                            }
                            S3.sRutaCarpetaDescarga = HttpContext.Current.Server.MapPath(S3.sRutaCarpetaDescargaVirtual);
                            //nombre del archivo para mostar
                            S3.sNombreArchivo = lstRespuestaF[2];
                            // resultados
                            S3.bResultado = true;
                            S3.sMensaje = "Se consulto con éxito";
                        }
                        else
                        {
                            S3.bResultado = false;
                            S3.sMensaje = "Error al consultar";
                        }

                    }
                    else
                    {
                        S3.bResultado = false;
                        S3.sMensaje = "Error al consultar";
                    }
                    #endregion
                    break;
                case "NotaCredito":
                    #region NotaCredito
                    // la lista que almacenara la direccion del archivo en el s3 y el nombre con el que se va a mostar
                    List<string> lstRespuestaNT;
                    string sQueryNT = "";

                    //Se instancia la conexión
                    Conexion objConexionNT = new Conexion();
                    if (sTipoArchivo == "pdf")
                    {
                        //Se crea la consulta
                        sQueryNT = "SELECT rutaPDF_S3 AS sRuta ,nomPDF as sNombre from tArchivosNotaCredito where idNotaCredito ='" + iIdentificador + "';";
                    }
                    else
                    {
                        sQueryNT = "SELECT rutaXML_S3 AS sRuta ,nomXML as sNombre from tArchivosNotaCredito where idNotaCredito ='" + iIdentificador + "';";

                    }

                    lstRespuestaNT = objConexionNT.ejecutarConsultaRegistroMultiples(sQueryNT);
                    // si se consulto bien 
                    if (lstRespuestaNT[0] == "1")
                    {
                        // si cunta con los 2 datos
                        if (lstRespuestaNT.Count == 3)
                        {
                            //ruta del archivo en el s3
                            S3.sRutaFileS3 = lstRespuestaNT[1];
                            // ruta vistual y fisica
                            S3.sRutaCarpetaDescargaVirtual = "../../Documentos/";
                            S3.sRutaCarpetaDescarga = HttpContext.Current.Server.MapPath(S3.sRutaCarpetaDescargaVirtual);
                            //nombre del archivo para mostar
                            S3.sNombreArchivo = lstRespuestaNT[2];
                            // resultados
                            S3.bResultado = true;
                            S3.sMensaje = "Se consulto con éxito";
                        }
                        else
                        {
                            S3.bResultado = false;
                            S3.sMensaje = "Error al consultar";
                        }

                    }
                    else
                    {
                        S3.bResultado = false;
                        S3.sMensaje = "Error al consultar";
                    }
                    #endregion
                    break;
                case "SolicitudTrans":
                    #region SolicitudTrans
                    // la lista que almacenara la direccion del archivo en el s3 y el nombre con el que se va a mostar
                    List<string> lstRespuestaST;
                    string sQueryST = "";

                    //Se instancia la conexión
                    Conexion objConexionST = new Conexion();

                    //Se crea la consulta
                    sQueryST = "SELECT ruta_S3+'/'+nomSolicitudPDF AS sRuta , nomSolicitudPDF as sNombre from tSolicitudTransferencia where idSolicitudTransferencia ='" + iIdentificador + "';";


                    lstRespuestaST = objConexionST.ejecutarConsultaRegistroMultiples(sQueryST);
                    // si se consulto bien 
                    if (lstRespuestaST[0] == "1")
                    {
                        // si cunta con los 2 datos
                        if (lstRespuestaST.Count == 3)
                        {
                            //ruta del archivo en el s3
                            S3.sRutaFileS3 = lstRespuestaST[1];
                            // ruta vistual y fisica
                            S3.sRutaCarpetaDescargaVirtual = "../../Documentos/";
                            S3.sRutaCarpetaDescarga = HttpContext.Current.Server.MapPath(S3.sRutaCarpetaDescargaVirtual);
                            //nombre del archivo para mostar
                            S3.sNombreArchivo = lstRespuestaST[2];
                            // resultados
                            S3.bResultado = true;
                            S3.sMensaje = "Se consulto con éxito";
                        }
                        else
                        {
                            S3.bResultado = false;
                            S3.sMensaje = "Error al consultar";
                        }

                    }
                    else
                    {
                        S3.bResultado = false;
                        S3.sMensaje = "Error al consultar";
                    }
                    #endregion
                    break;
                default:
                    S3.bResultado = false;
                    S3.sMensaje = "Indique un valor para sTipo correcto";
                    break;
            }

        }
        catch (Exception ex)
        {
            S3.bResultado = false;
            S3.sMensaje = "Error inesperado: " + ex.Message;
        }
    }

    /// <summary>
    /// Método para obtener el archivo del S3 solo para el expediente
    /// </summary>
    /// <param name="sRutaArchivo"></param>
    /// <param name="sNombreArch"></param>
    /// <param name="sRutaDescarga"></param>
    /// <returns></returns>
    public bool fn_ObtenerArchivoS3(string sRutaArchivo,string sNombreArch,string sRutaDescarga)
    {
        //Se retorna el valor
        return fn_DescargarArchivoDirecto(sRutaArchivo,sNombreArch,sRutaDescarga);
    }
    /// <summary>
    /// Método no accesible desde otra clase para descarga directa del archivo
    /// </summary>
    /// <param name="sRutaArchivo"></param>
    /// <param name="sNombreArch"></param>
    /// <param name="sRutaDescarga"></param>
    /// <returns></returns>
    private bool fn_DescargarArchivoDirecto(string sRutaArchivo, string sNombreArch,string sRutaDescarga)
    {
        string rutafinal = "";
        try
        {
            //Se instancian las clase
            this.fn_InstanciarClaves(this);
            //Se llama al S3
            S3_Eventos servicioS3 = new S3_Eventos(this.sBucketName, this.sAccessKeyID, this.sSecretAccessKey);
            //Valida si existe el archivo en la ruta proporcionada
            bool Existe = servicioS3.S3_ExisteObjeto(sRutaArchivo);
            if (Existe)
            {
                //Se descarga el archivo
                rutafinal = servicioS3.S3_DescargarFileLocal(sRutaArchivo, sRutaDescarga+sNombreArch);
                return true;
            }
            else
            {
                //En caso de existir error
                return false;
            }
        }
        catch(Exception ex)
        {
            //En caso de existir error
            return false;
        }
    }

}