using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Xml;
using System.Xml.Linq;

/// <summary>
/// Descripción breve de FacturaXML
/// </summary>
public class FacturaXML
{
    /// <summary>
    /// Constructor
    /// </summary>
    public FacturaXML()
    {
        this.sIdFactura = "";
        this.sIdSubReferencia = "";
        this.sCadenaXml = "";
        this.sFechaFactura = "";
        this.sMoneda = "";
        this.fSubtotal = 0.0M;
        this.fMonto = 0.0M;
        this.fIVA = 0.0M;
        this.fRetenciones = 0.0M;
        this.fDescuento = 0.0M;
        this.sPais = "";
        this.fTasa = 0.0M;
        this.sMetodoDePago = "";
        this.sNoFactura = "";
        this.sSerie = "";
        this.sNoPedimento = "";
        this.sUuid = "";
        this.sNomArchivoXml = "";
        this.sNomArchivoPdf = "";
        this.sCarpeta = "";
        this.sCarpetaCont = "";
        this.iIdSubReferencia = 0;
        this.iIdFactura = 0;
        this.iIdCarga = 0;
        this.iType = 0;
        this.sNoReferencia = "";
        this.sGuia = "";
        this.iResultado = 0;
        this.sMensaje = "";
        this.iResultadoCliente = 0;
        this.sMensajeCliente = "";
        this.sMensajeClienteHtml = "";
        this.iResultadoProveedor = 0;
        this.sMensajeProveedor = "";
        this.iResultadoArchivo = 0;
        this.sMensajeArchivo = "";
        this.sMensajeReferencia = "";
        this.iResultadoFactura = 0;
        this.sMensajeFactura = "";
        this.sFormaPago = "";
        this.sTipoComprobante = "";
        this.sCadenaXml64 = "";
        this.sCadenaPdf64 = "";
    }

    //atributos de la clase
    public string sIdFactura { get; set; }
    public string sIdSubReferencia { get; set; }
    public string sCadenaXml { get; set; }
    public string sFechaFactura { get; set; }
    public string sMoneda { get; set; }
    public decimal fSubtotal { get; set; }
    public decimal fMonto { get; set; }
    public decimal fIVA { get; set; }
    public decimal fRetenciones { get; set; }
    public decimal fDescuento { get; set; }
    public string sPais { get; set; }
    public decimal fTasa { get; set; }
    public string sMetodoDePago { get; set; }
    public string sNoFactura { get; set; }
    public string sSerie { get; set; }
    public string sFechaf { get; set; }
    public string sVersionCFDI { get; set; }
    public string sNoPedimento { get; set; }
    public string sUuid { get; set; }
    public Proveedor cProveedor { get; set; }
    public Cliente cCliente { get; set; }
    public List<Concepto> lstConcepto { get; set; }
    public List<String> lstGuiasReferencia { get; set; }
    public string sNomArchivoXml { get; set; }
    public string sNomArchivoPdf { get; set; }
    public string sMensajeReferencia { get; set; }
    public string sCarpeta { get; set; }
    public string sCarpetaCont { get; set; }
    public int iIdSubReferencia { get; set; }
    public int iIdFactura { get; set; }
    public int iResultadoReferencia { get; set; }
    public int iIdCarga { get; set; }
    public int iType { get; set; }
    public string sNoReferencia { get; set; }
    public string sGuia { get; set; }
    public string sEnvioFactura { get; set; }

    public string datosFactura { get; set; }
    public string datosArchivo { get; set; }
    public string datosConcepto { get; set; }

    //atributos para cargas masivamente en base de datos
    public DataTable dt_FacturaXml;
    public DataTable dt_ConceptoXml;
    public DataTable dt_ArchivosFactura;
    public DataTable dt_GuiasRefrencia;
    //atributos para la carga manual de facturas
    public int iResultadoDialog { get; set; }
    public int iResultado { get; set; }
    public int iResultadoInsertFactura { get; set; }
    public string sMensaje { get; set; }
    public int iResultadoCliente { get; set; }
    public string sMensajeCliente { get; set; }
    public string sMensajeClienteHtml { get; set; }
    public int iResultadoProveedor { get; set; }
    public string sMensajeProveedor { get; set; }
    public string sMensajeProveedorHtml { get; set; }
    public int iResultadoArchivo { get; set; }
    public string sMensajeArchivo { get; set; }
    public string sMensajeArchivoHtml { get; set; }
    public int iResultadoFactura { get; set; }
    public string sMensajeFactura { get; set; }
    public string sMensajeFacturaHtml { get; set; }
    public string sTablaValidacion { get; set; }
    public string sMensajeReferenciaHtml { get; set; }
    public string[] arrServicios { get; set; }
    public string sMensajeRel { get; set; }
    public int iResultadoRelacion { get; set; }
    public string sMensajeRelación { get; set; }
    public int idGasto { get; set; }
    public string sMensajeRelaciónHtml { get; set; }
    public int iResultadoConceptos { get; set; }
    public string sFormaPago { get; set; }
    public string sTipoComprobante { get; set; }
    public string sCadenaXml64 { get; set; }
    public string sCadenaPdf64 { get; set; }
    public string sUsoCFDI { get; set; }
    public string sCarpeta_S3 { get; set; }
    public string sIdClienteExt { get; set; }
    public string sFacturasC { get; set; }
    public decimal fTotalISR { get; set; }
    public decimal fTotalRetencion { get; set; }
    public int iIdPolizaContable { get; set; }
    public int iIdComitenteFCCH { get; set; }
    public int iConfirmarCF { get; set; }
    public int iResultadoFormaPago { get; set; }
    public string sMensajeFormaPago { get; set; }
    public string sMensajeFormaPagoHtml { get; set; }
    public int iResultadoUsoCFDI { get; set; }
    public string sMensajeUsoCFDI { get; set; }
    public string sMensajeUsoCFDIHtml { get; set; }
    public string sRfcProvFCCH { get; set; }
    public string sNomProvFCCH { get; set; }

    /// <summary>
    /// Método para guardar la informaciónd e la factura en base de datos
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <param name="objArchivoFactura"></param>
    /// <param name="idSubReferencia"></param>
    /// <param name="iIdUsuario"></param>
    /// <param name="iType"></param>
    public void fn_GuardarFactura(FacturaXML objFacturaXML, ArchivoFactura objArchivoFactura, int idSubReferencia, int iIdUsuario, int iType, string sCorreo)
    {
        objFacturaXML.sCarpetaCont = objArchivoFactura.sCarpetaCont;
        objFacturaXML.sCarpeta = objArchivoFactura.sCarpeta;
        objFacturaXML.sNomArchivoXml = objArchivoFactura.sNomArchivoXml;
        objFacturaXML.sNomArchivoPdf = objArchivoFactura.sNomArchivoPdf;
        objFacturaXML.iIdSubReferencia = idSubReferencia;
        objFacturaXML.sCarpeta_S3 = objArchivoFactura.sCarpeta_S3;
        //valida que la factura tenga xml y pedf
        objFacturaXML.fn_ValidaNombreArchivo(objFacturaXML);
        objFacturaXML.iResultadoArchivo = objFacturaXML.iResultado;
        //si la factura tiene xml y pdf
        if (objFacturaXML.iResultado == 1)
        {
            //lee el archivo xml
            objFacturaXML.fn_LeerXML(objFacturaXML, objArchivoFactura);

            //Se valida que la factura contenga guia y referencia 
            if (objFacturaXML.sGuia != "" && objFacturaXML.sNoReferencia != "")
            {
                //inserta referencias y guias de la factuta (Revisar descomentar la sig linea)
                objFacturaXML.fn_GuardarReferenciaGuia(objFacturaXML);
            }

            //valida que la lectura del archivo xml ser realice correctamente
            if (objFacturaXML.iResultado == 1)
            {
                //validar CFDI 
                objFacturaXML.fn_ValidaCFDIFactura(objFacturaXML);
                objFacturaXML.iResultadoFactura = objFacturaXML.iResultado;

                //si la factura no corresponde al CFDI requerido no se guarda
                if (objFacturaXML.iResultado == 1)
                {
                    //valida que la factura no este guardada en base de datos
                    objFacturaXML.fn_ValidaFactura(objFacturaXML);
                    objFacturaXML.iResultadoFactura = objFacturaXML.iResultado;
                    //si la factura ya esta guardada no se vuelve a guardar
                    if (objFacturaXML.iResultado == 1)
                    {
                        // se valida que sea una archivo de factura
                        if (objFacturaXML.sTipoComprobante == "I" || objFacturaXML.sTipoComprobante == "ingreso")
                        {
                            //Realiza la validación solo si es una factura de terceros y costo general
                            if ((iType <= 2 || iType == 7 || iType == 8) && idSubReferencia == 0)
                            {
                                //Se valida que sea factura costo general
                                if (iType == 7 || iType == 8)
                                {
                                    //para facturas costo general se valida que el cliente sea de los especificados
                                    objFacturaXML.fn_ValidaClienteFacturaCG(objFacturaXML);
                                    objFacturaXML.iResultadoCliente = objFacturaXML.iResultado;
                                    objFacturaXML.sMensajeCliente = objFacturaXML.sMensaje;

                                }

                                //valida si no hay errores para continuar
                                if (objFacturaXML.iResultado != 0)
                                {
                                    //valida que el cliente se encuentre en sistema
                                    objFacturaXML.fn_ValidaClienteReferencias(objFacturaXML, objFacturaXML.iIdSubReferencia);
                                    //mensaje de validación cliente
                                    objFacturaXML.iResultadoCliente = objFacturaXML.iResultado;
                                    objFacturaXML.sMensajeCliente = objFacturaXML.sMensaje;
                                }
                            }


                            //Se realizan validaciones si la factura es de Caja chica 
                            if (iType == 9 || iType == 10)
                            {//facturas caja chica
                             
                                //Se valida que para facturas Caja Chica el cliente sea el comitente seleccionado para la poliza contable
                                objFacturaXML.fn_ValidaClienteFacturaCCH(objFacturaXML);
                                objFacturaXML.iResultadoCliente = objFacturaXML.iResultado;
                                objFacturaXML.sMensajeCliente = objFacturaXML.sMensaje;

                                //Se valida el tipo de pago
                                if (objFacturaXML.sMetodoDePago == "PUE" && objFacturaXML.sFormaPago == "1")
                                {                                    
                                    objFacturaXML.iResultadoFormaPago = 1;
                                }
                                else
                                {
                                    if (iType == 9)
                                    {//mensaje Forma de pago para facturas caja chica carga individual

                                        //se valida si ya se confirmo la carga o debe enviarse el error
                                        if (objFacturaXML.iConfirmarCF == 1)
                                        {
                                            objFacturaXML.iResultadoFormaPago = 1;
                                        }
                                        else
                                        {
                                            objFacturaXML.iResultadoFormaPago = 2;
                                            objFacturaXML.sMensajeFormaPago = "Esta factura contiene un método de pago: " + objFacturaXML.sFormaPago + " y una forma de pago: " + objFacturaXML.sMetodoDePago + ", ¿Desea Continuar con la carga?";
                                        }
                                    }
                                    else
                                    {
                                        objFacturaXML.iResultadoFormaPago = 0;
                                        objFacturaXML.sMensajeFormaPago = "Esta factura contiene un método de pago: " + objFacturaXML.sFormaPago + " y una forma de pago: " + objFacturaXML.sMetodoDePago;
                                    }
                                }

                                //Se valida USO CFDI
                                if (objFacturaXML.sUsoCFDI != "CP01")
                                {
                                    objFacturaXML.iResultadoUsoCFDI = 1;
                                }
                                else
                                {
                                    objFacturaXML.iResultadoUsoCFDI = 0;
                                    objFacturaXML.sMensajeUsoCFDI = "El uso del CFDI de esta factura es: " + objFacturaXML.sUsoCFDI;

                                }

                                //Se valida si existio algun error
                                if (objFacturaXML.iResultadoFormaPago == 1 && objFacturaXML.iResultadoUsoCFDI == 1 && objFacturaXML.iResultadoCliente == 1)
                                {
                                    objFacturaXML.iResultado = 1;
                                }
                                else
                                {
                                    objFacturaXML.iResultado = 0;
                                }
                            }

                            //valida que cliente y proveedor exista en base de datos
                            if (objFacturaXML.iResultado != 0)
                            {
                                objFacturaXML.iType= iType;
                                //valida que el proveedor se encuentre en sistema
                                objFacturaXML.fn_ValidaProveedor(objFacturaXML);
                                //mensaje de validación proveedor
                                objFacturaXML.iResultadoProveedor = objFacturaXML.iResultado;
                                objFacturaXML.sMensajeProveedor = objFacturaXML.sMensaje;


                                //verifica proveedor valido
                                if (objFacturaXML.iResultado == 1)
                                {
                                    //Se crea una variable
                                    string sDetalle = "";
                                    //Se verifica si el remitente tiene información
                                    if (objArchivoFactura.sRemitente != null && objArchivoFactura.sRemitente != "")
                                    {
                                        //Si tiene, se pasa esa información al detalle
                                        //Remitente del correo electronico
                                        sDetalle = objArchivoFactura.sRemitente.ToString();
                                    }
                                    else if (sCorreo != null && sCorreo != "")
                                    {
                                        //Sí no tiene, se le asigna el correo que se obtubo en la carga por sistema
                                        //Correo del usuario
                                        sDetalle = sCorreo;
                                    }
                                    else
                                    {
                                        //En caso de no caer en los casos anteriores se entiende que la factura se envia por web service
                                        sDetalle = "Web Service";
                                    }
                                    //Método para crear log de carga                          
                                    objFacturaXML.fn_CrearLogCarga(objFacturaXML, iIdUsuario, sDetalle);
                                    objFacturaXML.fn_ConvertirPdfXMLBase64(objFacturaXML, objArchivoFactura);
                                    //Se cargan las facturas a una tabla para la carga masiva
                                    objFacturaXML.fn_CargaXmlATabla(objFacturaXML, objFacturaXML.iIdCarga);
                                    //si no existe error al cargar la tabla
                                    if (objFacturaXML.iResultado == 1)
                                    {
                                        //se asigna el tipo de carga
                                        objFacturaXML.iType = iType;
                                        //guarda la fatura extraida del xml
                                        switch (objFacturaXML.iType)
                                        {
                                            case 3://GASTO FIJO
                                                Conexion objConexion = new Conexion();
                                                string sQuery = "";
                                                string[] sRes = { };
                                                objFacturaXML.fn_GuardarFacturaXml(objFacturaXML, iIdUsuario);
                                                objFacturaXML.fn_ObtenerIdFactura(objFacturaXML);
                                                fn_validarRelacionConceptoServicio(objFacturaXML, iIdUsuario);
                                                sQuery = "select count(idProvServicioConcepto) from tServicioFactura where idfactura = (select idFactura from tFactura where UUID='" + objFacturaXML.sUuid + "')";
                                                sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                                                if (int.Parse(sRes[1]) == objFacturaXML.lstConcepto.Count())
                                                {
                                                    //fn_validarRelacionConceptoServicio(objFacturaXML, iIdUsuario);
                                                    //objFacturaXML.fn_GuardarFacturaXml(objFacturaXML, iIdUsuario);                                            
                                                    sQuery = "update tFactura set idEstatusFactura=2 where uuid='" + objFacturaXML.sUuid + "'";
                                                    objConexion.ejecutarComando(sQuery);
                                                }
                                                else
                                                {
                                                    objFacturaXML.sMensaje = "El total de conceptos de la factura no coinciden con el total de servicios del gasto fijo, se guardará la factura pero no se comprobará el gasto";
                                                    objFacturaXML.iResultado = 0;
                                                }
                                                break;
                                            case 4://ORDEN DE COMPRA
                                                objConexion = new Conexion();
                                                objFacturaXML.fn_GuardarFacturaXml(objFacturaXML, iIdUsuario);
                                                objFacturaXML.fn_ObtenerIdFactura(objFacturaXML);
                                                objFacturaXML.fn_validarRelacionConceptoServicio(objFacturaXML, iIdUsuario);
                                                sQuery = "select count(idProvServicioConcepto) from tServicioFactura where idfactura = (select idFactura from tFactura where UUID='" + objFacturaXML.sUuid + "')";
                                                sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                                                if (int.Parse(sRes[1]) == objFacturaXML.lstConcepto.Count())
                                                {
                                                    //fn_validarRelacionConceptoServicio(objFacturaXML, iIdUsuario);
                                                    //objFacturaXML.fn_GuardarFacturaXml(objFacturaXML, iIdUsuario);
                                                    sQuery = "update tFactura set idEstatusFactura=2 where uuid='" + objFacturaXML.sUuid + "'";
                                                    objConexion.ejecutarComando(sQuery);
                                                }
                                                else
                                                {
                                                    objFacturaXML.sMensaje = "El total de conceptos de la factura no coinciden con el total de servicios del gasto fijo";
                                                    objFacturaXML.iResultado = 0;
                                                }
                                                break;
                                            case 5://FACTURA DIRECTA                                        
                                                objFacturaXML.fn_GuardarFacturaXml(objFacturaXML, iIdUsuario);
                                                fn_validarRelacionConceptoServicio(objFacturaXML, iIdUsuario);
                                                break;
                                            case 8://FACTURA ORIGINAL COSTO GENERAL                                        
                                                objFacturaXML.fn_GuardarFacturaXmlOriginalCG(objFacturaXML, iIdUsuario);
                                                break;
                                            default://FACTURA DE TERCEROS, COSTO GENERAL y PROPIOS
                                                objFacturaXML.fn_GuardarFacturaXml(objFacturaXML, iIdUsuario);
                                                break;
                                        }
                                        objFacturaXML.sMensajeRelación = sMensaje;
                                        objFacturaXML.iResultadoConceptos = iResultado;
                                        //si la factura se guarda correctamente
                                        if (objFacturaXML.iResultado == 1)
                                        {
                                            //SE VERIFICA QUE TIPO DE FACTURA ES
                                            if (objFacturaXML.iType == 8)
                                            {//Factura Original Costo General

                                                //se verifica si el idfactura trae valor
                                                if (objFacturaXML.sIdFactura != "")
                                                {//trae idfactura
                                                 //mensaje de correcto
                                                    objFacturaXML.iResultado = 1;
                                                    objFacturaXML.sMensaje = "Factura consultada correctamente";
                                                }
                                                else
                                                {
                                                    //mensaje de erro
                                                    objFacturaXML.iResultado = 0;
                                                    objFacturaXML.sMensaje = "Error al consultar factura";
                                                }
                                            }
                                            else
                                            { //cualquier otro tipo de factura
                                              //Obtiene el id factura
                                                objFacturaXML.fn_ObtenerIdFactura(objFacturaXML);
                                            }
                                        }
                                        else
                                        {
                                            //guardamos en el log error en base de datos al intentar 
                                            objFacturaXML.fn_CargarTablaLog(objFacturaXML);
                                            objFacturaXML.fn_GuardarFacturaLog(objFacturaXML, objFacturaXML.sMensaje, null, null, null);
                                        }
                                    }
                                    else
                                    {
                                        //guardamos en el log error no controlado al cargar la tabla
                                        objFacturaXML.fn_CargarTablaLog(objFacturaXML);
                                        objFacturaXML.fn_GuardarFacturaLog(objFacturaXML, objFacturaXML.sMensaje, null, null, null);
                                    }
                                }
                                else
                                {
                                    //guardamos en el log error por el cliente o proveedor
                                    objFacturaXML.fn_CargarTablaLog(objFacturaXML);
                                    objFacturaXML.fn_GuardarFacturaLog(objFacturaXML, objFacturaXML.sMensaje, null, null, null);
                                }

                                //valida si la factura se ligo a una referencia 
                                // objFacturaXML.fn_EnviarFacturaAConta(objFacturaXML, objArchivoFactura.sRutaXml, sCorreo);
                            }
                            else
                            {
                                //guardamos en el log error por el cliente o proveedor
                                objFacturaXML.fn_CargarTablaLog(objFacturaXML);
                                objFacturaXML.fn_GuardarFacturaLog(objFacturaXML, objFacturaXML.sMensaje, null, null, null);
                            }
                        }
                        else
                        {
                            //mensaje de validación factura
                            objFacturaXML.sMensajeFactura = "El documento no es una factura (tipo comprobante diferente a 'I')";
                            objFacturaXML.iResultado = 0;
                            objFacturaXML.iResultadoFactura = 0;

                        }
                    }//si la factura ya estaba cargada no se guarda en un log
                    else
                    {
                        //mensaje de validación factura
                        objFacturaXML.sMensajeFactura = objFacturaXML.sMensaje;
                        //no guarda log de errores
                    }
                }//si la factura ya estaba cargada no se guarda en un log
                else
                {
                    //mensaje de validación factura
                    objFacturaXML.sMensajeFactura = objFacturaXML.sMensaje;
                    //no guarda log de errores
                }
            }
            else
            {
                //guardamos en el log error por no poder leer el archivo
                objFacturaXML.fn_CargarTablaLog(objFacturaXML);
                objFacturaXML.fn_GuardarFacturaLog(objFacturaXML, objFacturaXML.sMensaje, null, null, null);
            }
        }
        else
        {
            //mensaje de validación cliente
            objFacturaXML.sMensajeArchivo = objFacturaXML.sMensaje;
            //guardamos en el log error por nombre de los archivos
            objFacturaXML.fn_CargarTablaLog(objFacturaXML);
            objFacturaXML.fn_GuardarFacturaLog(objFacturaXML, objFacturaXML.sMensaje, null, null, null);
        }
    }

    public void fn_validarRelacionConceptoServicio(FacturaXML objFacturaXML, int iIdUsuario)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_ProrratearGasto", 0);
            string[] sResOut = new string[2];
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP                    
                    objConexion.agregarParametroSP("@iIdFactura", SqlDbType.VarChar, objFacturaXML.sIdFactura);
                    objConexion.agregarParametroSP("@iIdGasto", SqlDbType.VarChar, objFacturaXML.idGasto.ToString());
                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sRes");
                    if (sResOut[0] == "1")
                    {
                        objFacturaXML.iResultado = 1;
                        objFacturaXML.sMensaje = "Prorrateo realizado con éxito";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objFacturaXML.iResultado = 0;
                        objFacturaXML.sMensaje = "Error al prorratear: " + sResOut[0];
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objFacturaXML.iResultado = 0;
                    objFacturaXML.sMensaje = "Excepción al prorratear: " + ex.Message.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            objFacturaXML.iResultado = 0;
        }

        //Conexion objConexion = new Conexion();
        //string sQuery = "";
        //DataTable dtUpdates = new DataTable();
        //Utilerias objUtilerias = new Utilerias();
        //string[] arrColumnasUpdate = new string[] { "idGastoServicio", "idArea", "idOficina", "porcentaje", "monto" };
        //objUtilerias.fn_GeneraDataTable(dtUpdates, arrColumnasUpdate);
        //bool bExiste = true;
        //sQuery = "select case when (select count(distinct idProvServicioConcepto) from tProvServicioConcepto where idProvServicioConcepto in (" +
        //         "select idProvServicioConcepto from tServicioFactura tsf " +
        //         "where idfactura = dbo.fn_DecodeB64('" + objFacturaXML.sIdFactura + "')) and idServicio is not null) = (select count(distinct idProvServicioConcepto) from tServicioFactura tsf " +
        //         "where idfactura = dbo.fn_DecodeB64('" + objFacturaXML.sIdFactura + "')) then 1 else 0 end";
        //if (objConexion.ejecutarConsultaRegistroSimple(sQuery)[1] == "0")
        //{
        //    bExiste = false;
        //    //No Asociados
        //    sQuery = "update tGasto set serviciosAsociados=0 where idGasto = " + objFacturaXML.idGasto;
        //    objConexion.ejecutarComando(sQuery);
        //}
        //if (bExiste)
        //{
        //    decimal fTotal = 0, fTotalPrecioUnitario = 0, fTotalIVA = 0, fTotalRetencion = 0;
        //    objFacturaXML.iResultadoRelacion = 1;
        //    objFacturaXML.sMensajeRelación = "Los servicios y los conceptos se encuentran relacionados";
        //    List<string> lstDatos = new List<string>();
        //    switch (objFacturaXML.iType)
        //    {
        //        case 3://GASTO FIJO
        //            for (int i = 0; i < objFacturaXML.arrServicios.Length; i++)
        //            {
        //                //Servicios asociados
        //                if (objFacturaXML.fMonto != 0)
        //                    sQuery = "update tGasto set monto=" + objFacturaXML.fMonto + ", serviciosAsociados=1 where idGasto=" + objFacturaXML.idGasto;
        //                else
        //                {
        //                    sQuery = "select monto from tFactura where idFactura=dbo.fn_DecodeB64('" + objFacturaXML.sIdFactura + "')";
        //                    objFacturaXML.fMonto = decimal.Parse(objConexion.ejecutarConsultaRegistroSimple(sQuery)[1]);
        //                    sQuery = "update tGasto set monto=" + objFacturaXML.fMonto + ", serviciosAsociados=1 where idGasto=" + objFacturaXML.idGasto;
        //                }
        //                objConexion.ejecutarComando(sQuery);
        //                //fTotalPrecioUnitario += objFacturaXML.lstConcepto[i].fImporte;
        //                //fTotalIVA += objFacturaXML.lstConcepto[i].fImporteTraslado;
        //                //fTotalRetencion += objFacturaXML.lstConcepto[i].fImporteRetencion;
        //                sQuery = "select * from tProrrateo where idGastoServicio =(select idGastoServicio " +
        //                    "from tGastoServicio where idGasto=" + objFacturaXML.idGasto + " and idServicio=" + objFacturaXML.arrServicios[i] + ")";
        //                dtUpdates = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        //                foreach (DataRow row in dtUpdates.Rows)
        //                {
        //                    sQuery = "select idServicio,sum(iva) fIva,sum(isr) fISR, sum(retencion) fRetencion, sum(total) fMonto, sum(subtotal)-SUM(descuento) fSubTotal" +
        //                             " from tServicioFactura tsf inner join tProvServicioConcepto tpsc on tsf.idProvServicioConcepto = tpsc.idProvServicioConcepto" +
        //                             " where idfactura = dbo.fn_DecodeB64('" + objFacturaXML.sIdFactura + "') and idServicio=" + arrServicios[i] + " group by idServicio";
        //                    lstDatos = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
        //                    try
        //                    {
        //                        sQuery = " if not exists(select * from tDesgloseGasto where idProrrateo =" + row[0] + " and idFechasCumplimiento = " +
        //                    "(select top(1)idFechasCumplimiento from tFechasCumplimiento where idGasto = " + objFacturaXML.idGasto + " order by idFechasCumplimiento desc))" +
        //                    "insert into tDesgloseGasto values(" + row[0] + "," + //ID ´RPRRATEO
        //                    (decimal.Parse(lstDatos[6]) * decimal.Parse(row[4].ToString())) / 100 + // MONTO
        //                    "," + (decimal.Parse(lstDatos[2]) * decimal.Parse(row[4].ToString())) / 100 + "," + // IVA
        //                    (decimal.Parse(lstDatos[4]) * decimal.Parse(row[4].ToString())) / 100 + "," +// RETENCION
        //                    (decimal.Parse(lstDatos[5]) * decimal.Parse(row[4].ToString())) / 100 + // TOTAL
        //                    ",(select top(1)idFechasCumplimiento from tFechasCumplimiento where idGasto=" + objFacturaXML.idGasto + " order by idFechasCumplimiento desc)," + //FECHAS CUMPLIMIENTO
        //                    (decimal.Parse(lstDatos[3]) * decimal.Parse(row[4].ToString())) / 100 + ")";// ISR
        //                        objConexion.ejecutarComando(sQuery);
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        objFacturaXML.sMensaje = "Errror al insertar el desglose: " + ex.Message;
        //                        objFacturaXML.iResultadoRelacion = 0;
        //                    }
        //                }
        //            }
        //            break;
        //        case 4://ORDEN COMPRA
        //            sQuery = "insert into tFechasCumplimiento values(GETDATE()," + objFacturaXML.idGasto + "," + iIdUsuario + ")";
        //            objConexion.ejecutarComando(sQuery);
        //            for (int i = 0; i < objFacturaXML.arrServicios.Length; i++)
        //            {
        //                if (objFacturaXML.fMonto != 0)
        //                    sQuery = "update tGasto set monto=" + objFacturaXML.fMonto + ", serviciosAsociados=1 where idGasto=" + objFacturaXML.idGasto;
        //                else
        //                {
        //                    sQuery = "select monto from tFactura where idFactura=dbo.fn_DecodeB64('" + objFacturaXML.sIdFactura + "')";
        //                    objFacturaXML.fMonto = decimal.Parse(objConexion.ejecutarConsultaRegistroSimple(sQuery)[1]);
        //                    sQuery = "update tGasto set monto=" + objFacturaXML.fMonto + ", serviciosAsociados=1 where idGasto=" + objFacturaXML.idGasto;
        //                }
        //                objConexion.ejecutarComando(sQuery);
        //                //fTotalPrecioUnitario += objFacturaXML.lstConcepto[i].fImporte;
        //                //fTotalIVA += objFacturaXML.lstConcepto[i].fImporteTraslado;
        //                //fTotalRetencion += objFacturaXML.lstConcepto[i].fImporteRetencion;
        //                sQuery = "select * from tProrrateo where idGastoServicio =(select idGastoServicio " +
        //                    "from tGastoServicio where idGasto=" + objFacturaXML.idGasto + " and idServicio=" + objFacturaXML.arrServicios[i] + ")";
        //                dtUpdates = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        //                foreach (DataRow row in dtUpdates.Rows)
        //                {
        //                    sQuery = "select idServicio,sum(iva) fIva,sum(isr) fISR, sum(retencion) fRetencion, sum(total) fMonto, sum(subtotal) fSubTotal" +
        //                             " from tServicioFactura tsf inner join tProvServicioConcepto tpsc on tsf.idProvServicioConcepto = tpsc.idProvServicioConcepto" +
        //                             " where idfactura = dbo.fn_DecodeB64('" + objFacturaXML.sIdFactura + "') and idServicio=" + arrServicios[i] + " group by idServicio";
        //                    lstDatos = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
        //                    try
        //                    {
        //                        sQuery = " if not exists(select * from tDesgloseGasto where idProrrateo =" + row[0] + " and idFechasCumplimiento = " +
        //                    "(select top(1)idFechasCumplimiento from tFechasCumplimiento where idGasto = " + objFacturaXML.idGasto + " order by idFechasCumplimiento desc))" +
        //                    "insert into tDesgloseGasto values(" + row[0] + "," + //ID ´RPRRATEO
        //                    (decimal.Parse(lstDatos[6]) * decimal.Parse(row[4].ToString())) / 100 + // MONTO
        //                    "," + (decimal.Parse(lstDatos[2]) * decimal.Parse(row[4].ToString())) / 100 + "," + // IVA
        //                    (decimal.Parse(lstDatos[4]) * decimal.Parse(row[4].ToString())) / 100 + "," +// RETENCION
        //                    (decimal.Parse(lstDatos[5]) * decimal.Parse(row[4].ToString())) / 100 + // TOTAL
        //                    ",(select top(1)idFechasCumplimiento from tFechasCumplimiento where idGasto=" + objFacturaXML.idGasto + " order by idFechasCumplimiento desc)," + //FECHAS CUMPLIMIENTO
        //                    (decimal.Parse(lstDatos[3]) * decimal.Parse(row[4].ToString())) / 100 + ")";// ISR
        //                        objConexion.ejecutarComando(sQuery);
        //                    }
        //                    catch
        //                    {
        //                        objFacturaXML.sMensaje = "El servicio asociado a la factura no concuerda con el servicio del gasto";
        //                        objFacturaXML.iResultadoRelacion = 0;
        //                    }
        //                }
        //            }
        //            break;
        //    }
        //    if (objFacturaXML.iResultadoRelacion == 0)
        //    {
        //        objFacturaXML.iResultado = 0;
        //    }
        //    else
        //    {
        //        fTotal = (fTotalPrecioUnitario + fTotalIVA) - fTotalRetencion;
        //        sQuery = "update tGasto set idEstatus=3, total=" + objFacturaXML.fMonto + " where idGasto=" + objFacturaXML.idGasto;
        //        objConexion.ejecutarComando(sQuery);
        //        objFacturaXML.iResultado = 1;
        //    }
        //}
        //else
        //{
        //    objFacturaXML.iResultadoRelacion = 0;
        //    objFacturaXML.sMensaje = "Los servicios y los conceptos no se encuentran relacionados";
        //}
    }

    /// <summary>
    /// Método para obtener los mensajes a mostrar al usuario
    /// </summary>
    /// <param name="objFacturaXML"></param>
    public void fn_ObtenerMensajes(FacturaXML objFacturaXML)
    {

        //valida el mensaje del uso de CFDI
        if (objFacturaXML.iResultadoUsoCFDI == 0)
        {
            //mensaje de error
            objFacturaXML.sMensajeUsoCFDIHtml = "<div class=\"alerta alerta-warning\">" + objFacturaXML.sMensajeUsoCFDI + "</div>";
        }
        else
        {
            objFacturaXML.sMensajeUsoCFDIHtml = "";
        }

        //valida el mensaje de la forma de pago
        if (objFacturaXML.iResultadoFormaPago == 0)
        {
            //mensaje de error
            objFacturaXML.sMensajeFormaPagoHtml = "<div class=\"alerta alerta-warning\">" + objFacturaXML.sMensajeFormaPago + "</div>";
        }
        else
        {
            objFacturaXML.sMensajeFormaPagoHtml = "";
        }


        //valida el mensaje del cliente
        if (objFacturaXML.iResultadoCliente == 1)
        {
            //mensaje de éxito
            objFacturaXML.sMensajeClienteHtml = "<div class=\"alerta alerta-exito\">" + objFacturaXML.sMensajeCliente + "</div>";
        }
        else
        {
            //mensaje de error
            objFacturaXML.sMensajeClienteHtml = "<div class=\"alerta alerta-warning\">" + objFacturaXML.sMensajeCliente + "</div>";
        }

        //valida el mensaje del proveedor
        if (objFacturaXML.iResultadoProveedor != 0)
        {
            //mensaje de éxito
            objFacturaXML.sMensajeProveedorHtml = "<div class=\"alerta alerta-exito\">" + objFacturaXML.sMensajeProveedor + "</div>";
        }
        else
        {
            //mensaje de error
            objFacturaXML.sMensajeProveedorHtml = "<div class=\"alerta alerta-warning\">" + objFacturaXML.sMensajeProveedor + "</div>";
        }

        if (objFacturaXML.iResultadoReferencia == 0 && (objFacturaXML.sIdSubReferencia != "" || objFacturaXML.iIdSubReferencia != 0))
        {
            if (sMensajeReferencia == "")
            {
                objFacturaXML.sMensajeReferencia = "Factura y Referencia relacionadas con éxito";
                objFacturaXML.sMensajeReferenciaHtml = "<div class=\"alerta alerta-exito\">" + objFacturaXML.sMensajeReferencia + "</div>";
            }
        }
        else
        {            //mensaje de éxito
            objFacturaXML.sMensajeReferenciaHtml = "<div class=\"alerta alerta-warning\">" + objFacturaXML.sMensajeReferencia + "</div>";
        }

        if (objFacturaXML.iResultadoConceptos == 0)
        {
            if (objFacturaXML.sMensajeRelación != "")
            {
                objFacturaXML.sMensajeRelaciónHtml = "<div class=\"alerta alerta-warning\">" + objFacturaXML.sMensajeRelación + "</div>";
            }
        }

        //valida el mensaje del archivo
        if (objFacturaXML.iResultadoArchivo == 0)
        {
            //mensaje de error
            objFacturaXML.sMensajeArchivoHtml = "<div class=\"alerta alerta-warning\">" + objFacturaXML.sMensajeArchivo + "</div>";
        }
        //valida el mensaje del factura existente
        if (objFacturaXML.iResultadoFactura == 0)
        {
            //mensaje de error
            objFacturaXML.sMensajeFacturaHtml = "<div class=\"alerta alerta-warning\">" + objFacturaXML.sMensajeFactura + "</div>";
        }
    }

    /// <summary>
    /// Metodo para guardar las facturas en una tabla para su carga masiva
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <param name="idCarga"></param>
    public void fn_CargaXmlATabla(FacturaXML objFacturaXML, int idCarga)
    {
        try
        {
            //columnas de la tabla facturas
            string[] arrColumnasFactura = new string[] { "sFechaFactura","sDescuento","sMoneda","fSubtotal","fMonto","fIVA","fRetenciones",
                                                         "sPais","sMetodoDePago","sFormaPago","sUuid",
                                                         "sRfcProveedor","iIdSubReferencia","idCarga",
                                                         "sNoFactura","sSerie","sRfcCliente",
                                                         "sNumPedimento","sNomCliente","sRefOperativa","sUsoCFDI","sRegimenFiscalEmisor","sRegimenFiscalReceptor","fTotalISR","fTotalRetencion","iIdPolizaContable","sVersionCFDI"};
            //columnas de la tabla conceptos
            string[] arrColumnasServicio = new string[] { "sDescripcion","sImporte","sValorUnitario",
                                                          "sUuid","sRfcProveedor","fTasa","fImporteTraslado",
                                                          "fTasaOCuotaTraslado","fImporteRetencion","fTasaOCuotaRetencion",
                                                          "fImporteISR","fTasaOCuotaISR","fCantidad","sCveUnidad","sDescuento","fImporteIEPS","fTasaOCuotaIEPS","iObjImp"};


            //columnas de la tabla archivos- E AGREGA EL CAMPO DELAS RUTAS S3
            string[] arrColumnasArchivo = new string[] { "nomXml", "nomPdf","rutaXml_S3","rutaPdf_S3", "cademaXml", "cademaXml64", "cademaPdf64", "sUuid"};

            //columnas de la tabla de guiasReferencia
            string[] arraColumnasGuias = new string[] { "noGuiaMaster", "noGuiaHouse", "iIdSubReferencia" };

            //tabla para guardar las facturas y mandarlos a base de datos
            objFacturaXML.dt_FacturaXml = new DataTable();
            //tabla para guardar los conceptos y mandarlos a base de datos
            objFacturaXML.dt_ConceptoXml = new DataTable();
            //tabla para guardar las rutas de los archivos
            objFacturaXML.dt_ArchivosFactura = new DataTable();
            //tabla para guardar las guias
            objFacturaXML.dt_GuiasRefrencia = new DataTable();
            //inatancia clase utilerias
            Utilerias objUtilerias = new Utilerias();
            //se construye la tabla fatura
            objUtilerias.fn_GeneraDataTable(objFacturaXML.dt_FacturaXml, arrColumnasFactura);
            //se construye la tabla servicio
            objUtilerias.fn_GeneraDataTable(objFacturaXML.dt_ConceptoXml, arrColumnasServicio);
            //se construye la tabla archivos
            objUtilerias.fn_GeneraDataTable(objFacturaXML.dt_ArchivosFactura, arrColumnasArchivo);
            //Se construye la tabla de guiasReferencia
            objUtilerias.fn_GeneraDataTable(objFacturaXML.dt_GuiasRefrencia, arraColumnasGuias);


            //verifica la lectura del xml fuera correcta
            if (objFacturaXML.iResultado == 1)
            {
                //guardamos los registros de los archivos
                objFacturaXML.dt_ArchivosFactura.Rows.Add(objFacturaXML.sNomArchivoXml,
                                                          objFacturaXML.sNomArchivoPdf,
                                                          objFacturaXML.sCarpeta_S3 + objFacturaXML.sNomArchivoXml,
                                                          objFacturaXML.sCarpeta_S3 + objFacturaXML.sNomArchivoPdf,
                                                          objFacturaXML.sCadenaXml,
                                                          objFacturaXML.sCadenaXml64,
                                                          objFacturaXML.sCadenaPdf64,
                                                          objFacturaXML.sUuid);

                //se agrega la factura a la tabla que se almacenará en base de datos
                objFacturaXML.dt_FacturaXml.Rows.Add(
                    objFacturaXML.sFechaFactura, objFacturaXML.fDescuento, objFacturaXML.sMoneda, objFacturaXML.fSubtotal, objFacturaXML.fMonto, objFacturaXML.fIVA, objFacturaXML.fRetenciones,
                    objFacturaXML.sPais, objFacturaXML.sMetodoDePago, objFacturaXML.sFormaPago, objFacturaXML.sUuid,
                    objFacturaXML.cProveedor.sRfc, objFacturaXML.iIdSubReferencia, idCarga,
                    objFacturaXML.sNoFactura, objFacturaXML.sSerie, objFacturaXML.cCliente.sRfc,
                    objFacturaXML.sNoPedimento, objFacturaXML.cCliente.sNomCliente, objFacturaXML.sNoReferencia, objFacturaXML.sUsoCFDI, objFacturaXML.cProveedor.sRegimenFiscalEmisor,objFacturaXML.cCliente.sRegimenFiscalReceptor, objFacturaXML.fTotalISR, objFacturaXML.fTotalRetencion, objFacturaXML.iIdPolizaContable, objFacturaXML.sVersionCFDI);


                //verifica si existen servicios
                if (objFacturaXML.lstConcepto.Count() > 0)
                {
                    //se recorre cada uno de los conceptos servicio
                    foreach (Concepto objConcepto in objFacturaXML.lstConcepto)
                    {
                        //se agregan los servicios a la tabla que se almacenará en base de datos
                        objFacturaXML.dt_ConceptoXml.Rows.Add
                            (objConcepto.sDescripcion, objConcepto.fImporte, objConcepto.fValorUnitario,
                             objFacturaXML.sUuid, objFacturaXML.cProveedor.sRfc,
                             objFacturaXML.fTasa, objConcepto.fImporteTraslado, objConcepto.fTasaOCuotaTraslado,
                             objConcepto.fImporteRetencion, objConcepto.fTasaOCuotaRetencion, objConcepto.fImporteISR,
                             objConcepto.fTasaOCuotaISR, objConcepto.fCantidad, objConcepto.sClaveUnidad, objConcepto.fDescuento,
                             objConcepto.fImporteIEPS, objConcepto.fTasaOCuotaIEPS, objConcepto.iObjImp);
                    }
                }

                //Se verifica si existen guias
                if (objFacturaXML.lstGuiasReferencia.Count() > 0)
                {
                    foreach (String sGuiaRef in objFacturaXML.lstGuiasReferencia)
                    {
                        //Se toma el nombre del archivo
                        String[] sDatos = sGuiaRef.Split(',');
                        foreach (var sDato in sDatos)
                            Console.WriteLine(sDato);
                        //se agregan los registros a la tabla
                        objFacturaXML.dt_GuiasRefrencia.Rows.Add(sDatos[0], sDatos[1], sDatos[2]);
                    }
                }
            }
            objFacturaXML.iResultado = 1;
            objFacturaXML.sMensaje = "Tabla factura creada correctamente.";
        }//fin try
        catch (Exception ex)
        {
            //error no esperado
            objFacturaXML.iResultado = 0;
            objFacturaXML.sMensaje = "Exception al pasar la información de la factura a la tabla: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para leer una factura xml 
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <param name="objArchivoXml"></param>
    public void fn_LeerXML(FacturaXML objFacturaXML, ArchivoFactura objArchivoXml)
    {
        try
        {
            //instancia documento
            XmlDocument xDoc = new XmlDocument();

            //carga el xml
            xDoc.Load(objArchivoXml.sRutaXml);

            //se controla que se puedan obtener los atributos del xml
            //atributos nodo Comprobante
            fn_CambiarAtributoLower(xDoc, "Fecha");
            fn_CambiarAtributoLower(xDoc, "Moneda");
            fn_CambiarAtributoLower(xDoc, "SubTotal");
            fn_CambiarAtributoLower(xDoc, "subTotal");
            fn_CambiarAtributoLower(xDoc, "Total");
            fn_CambiaNombreAtributo(xDoc, "MetodoPago", "metodoDePago");
            fn_CambiarAtributoLower(xDoc, "metodoDePago");
            fn_CambiarAtributoLower(xDoc, "MetodoDePago");
            fn_CambiarAtributoLower(xDoc, "formaPago");
            fn_CambiarAtributoLower(xDoc, "FormaPago");
            fn_CambiarAtributoLower(xDoc, "Folio");
            fn_CambiarAtributoLower(xDoc, "Serie");
            fn_CambiaNombreAtributo(xDoc, "TipoComprobante", "TipoDeComprobante");
            fn_CambiarAtributoLower(xDoc, "tipoDeComprobante");
            fn_CambiarAtributoLower(xDoc, "TipoDeComprobante");
            //Atributos del Emisor
            fn_CambiarAtributoLower(xDoc, "Nombre");
            fn_CambiarAtributoLower(xDoc, "Rfc");
            fn_CambiarAtributoLower(xDoc, "Pais");
            fn_CambiarAtributoLower(xDoc, "UsoCFDI");
            fn_CambiarAtributoLower(xDoc, "RegimenFiscal");
            fn_CambiarAtributoLower(xDoc, "RegimenFiscalReceptor");
            //se obtiene el nodo Complemento
            fn_CambiarAtributoLower(xDoc, "UUID");
            //se obtiene el nodo cfdi:Impuestos
            fn_CambiarAtributoLower(xDoc, "Impuesto");
            fn_CambiarAtributoLower(xDoc, "Tasa");
            //se obtiene el nodo Conceptos
            fn_CambiarAtributoLower(xDoc, "Descripcion");
            fn_CambiarAtributoLower(xDoc, "Importe");
            fn_CambiarAtributoLower(xDoc, "ValorUnitario");
            fn_CambiarAtributoLower(xDoc, "valorUnitario");
            //se obtiene el nodo cfdi:Addenda
            fn_CambiarAtributoLower(xDoc, "Extra11");
            fn_CambiarAtributoLower(xDoc, "Numero");

            //obtiene la cadena xml
            objFacturaXML.sCadenaXml = xDoc.InnerXml;

            //se obtiene el nodo del Comprobante
            XmlNodeList lstComprobante = xDoc.GetElementsByTagName("cfdi:Comprobante");
            foreach (XmlElement objComprobante in lstComprobante)
            {
                #region datosGenerales
                //atributos nodo Comprobante
                //string sFecha = objComprobante.GetAttribute("fecha");
                string sHora = objComprobante.GetAttribute("fecha");
                string sDescuento = objComprobante.GetAttribute("Descuento");
                string sMoneda = objComprobante.GetAttribute("moneda");
                string sSubtotal = objComprobante.GetAttribute("subtotal");
                string sTotal = objComprobante.GetAttribute("total");
                string sMetodoDePago = objComprobante.GetAttribute("metododepago");
                string sFormaPago = objComprobante.GetAttribute("formapago");
                string sNoFactura = objComprobante.GetAttribute("folio");
                string sSerie = objComprobante.GetAttribute("serie");
                string sVersion = objComprobante.GetAttribute("Version");
                string sFecha = objComprobante.GetAttribute("fecha");
                if (String.IsNullOrEmpty(sSerie)) sSerie = objComprobante.GetAttribute("Serie");
                string sTipoComprobante = objComprobante.GetAttribute("tipodecomprobante");
                string sFechaF = (sFecha.Length >= 10 ? sFecha.Substring(0, 10) : "");
                //int ihoraT = sHora.Length -8;
                //string sHoraI = (sHora.Contains(":") ? sHora.Substring(ihoraT, 8) : ""); 

                //obtiene datos de la factura 
                //objFacturaXML.sFechaFactura = sFecha;

                //obtiene descuento
                try { objFacturaXML.fDescuento = decimal.Parse(sDescuento); }
                catch { objFacturaXML.fDescuento = 0; }
                //obtiene moneda
                objFacturaXML.sMoneda = sMoneda;
                //obtiene subtotal
                try { objFacturaXML.fSubtotal = decimal.Parse(sSubtotal); }
                catch { objFacturaXML.fSubtotal = 0; }
                //obtiene monto
                try { objFacturaXML.fMonto = decimal.Parse(sTotal); }
                catch { objFacturaXML.fMonto = 0; }
                //obtiene FORMA DE PAGO
                try { objFacturaXML.sFormaPago = int.Parse(sFormaPago).ToString(); }
                catch
                {
                    objFacturaXML.sFormaPago = "21";
                }
                //obtiene metodo pago
                objFacturaXML.sMetodoDePago = sMetodoDePago;
                objFacturaXML.sTipoComprobante = sTipoComprobante;
                objFacturaXML.sNoFactura = sNoFactura;
                objFacturaXML.sSerie = sSerie;
                objFacturaXML.sVersionCFDI = sVersion;
                objFacturaXML.sFechaf = sFechaF;
                #endregion

                #region Emisor
                //se obtiene el nodo Emisor(Proveedor)
                XmlNodeList lstEmisor = ((XmlElement)lstComprobante[0]).GetElementsByTagName("cfdi:Emisor");
                foreach (XmlElement objEmisor in lstEmisor)
                {
                    //Atributos del Emisor
                    string sNombreEmisor = objEmisor.GetAttribute("nombre");
                    string sRfcEmisor = objEmisor.GetAttribute("rfc");
                    string sRegimenFiscalEmisor = objEmisor.GetAttribute("regimenfiscal");

                    //Instancia para almacenar el proveedor
                    Proveedor objProveedor = new Proveedor();
                    objProveedor.sRfc = sRfcEmisor;
                    objProveedor.sNomProveedor = sNombreEmisor;
                    objProveedor.sRegimenFiscalEmisor = sRegimenFiscalEmisor;

                    //obtiene datos de la factura proveedor
                    objFacturaXML.cProveedor = objProveedor;

                    //se obtiene el nodo DomicilioFiscal
                    XmlNodeList lstDomicilioFiscal = ((XmlElement)lstEmisor[0]).GetElementsByTagName("cfdi:DomicilioFiscal");
                    foreach (XmlElement objDomicilioFiscal in lstDomicilioFiscal)
                    {
                        //atributos nodo DomicilioFiscal proveedor
                        string sPais = objDomicilioFiscal.GetAttribute("pais");
                        //obtiene datos de la factura proveedor
                        objFacturaXML.sPais = sPais;
                    }
                }
                #endregion

                #region receptor
                //se obtiene el nodo receptor(Cliente)
                XmlNodeList lstReceptor = ((XmlElement)lstComprobante[0]).GetElementsByTagName("cfdi:Receptor");
                foreach (XmlElement objReceptor in lstReceptor)
                {
                    //Atributos del Emisor
                    string sNombreReceptor = objReceptor.GetAttribute("nombre");
                    string sRfcReceptor = objReceptor.GetAttribute("rfc");
                    string sUcfdiReceptor = objReceptor.GetAttribute("usocfdi");
                    string sRegimenFiscalReceptor = objReceptor.GetAttribute("regimenfiscalReceptor");

                    //Instancia para almacenar el cliente
                    Cliente objCliente = new Cliente();
                    objCliente.sNomCliente = sNombreReceptor;
                    objCliente.sRfc = sRfcReceptor;
                    objCliente.sCFDI = sUcfdiReceptor;
                    objCliente.sRegimenFiscalReceptor = sRegimenFiscalReceptor;
                    //obtiene datos de la factura cliente
                    objFacturaXML.cCliente = objCliente;
                    objFacturaXML.sUsoCFDI = sUcfdiReceptor;
                }
                #endregion

                #region complemento
                //se obtiene el nodo Complemento
                XmlNodeList lstComplemento = ((XmlElement)lstComprobante[0]).GetElementsByTagName("cfdi:Complemento");
                foreach (XmlElement objComplemento in lstComplemento)
                {
                    //se obtiene el nodo TimbreFiscalDigital
                    XmlNodeList lstTimbreFiscalDigital = ((XmlElement)lstComplemento[0]).GetElementsByTagName("tfd:TimbreFiscalDigital");
                    foreach (XmlElement objTimbreFiscalDigital in lstTimbreFiscalDigital)
                    {
                        //se obtiene fecha de timbrado 
                        objFacturaXML.sFechaFactura = objTimbreFiscalDigital.GetAttribute("fechaTimbrado");

                        //atributos nodo TimbreFiscalDigital
                        string sUUID = objTimbreFiscalDigital.GetAttribute("uuid");
                        //se valida que el UUI contenga un dato 
                        if (sUUID != "")
                        {
                            //obtiene datos de la factura 
                            objFacturaXML.sUuid = sUUID;
                        }
                        else
                        {
                            //obtiene datos de la factura 
                            objFacturaXML.sUuid = sNoFactura;
                        }
                    }
                }
                //se valida que el UUI contenga un dato 
                if (objFacturaXML.sUuid == "")
                {
                    //obtiene datos de la factura 
                    objFacturaXML.sUuid = sNoFactura;
                }

                #endregion

                #region Tasa
                objFacturaXML.fRetenciones = 0;
                objFacturaXML.fIVA = 0;
                objFacturaXML.fTasa = 0;
                objFacturaXML.fTotalISR = 0;
                objFacturaXML.fTotalRetencion = 0;
                //se obtiene el nodo cfdi:Impuestos
                XmlNodeList lstImpuestosT = ((XmlElement)lstComprobante[0]).GetElementsByTagName("cfdi:impuestos");
                foreach (XmlElement objImpuestosT in lstImpuestosT)
                {
                    //se obtiene la tasa iva
                    string sIVA = objImpuestosT.GetAttribute("totalimpuestosTrasladados");
                    //se obtiene la tasa iva
                    string sRetencion = objImpuestosT.GetAttribute("totalimpuestosRetenidos");

                    //Se verifica si es el de impuestos totales
                    if (sIVA != "" || sRetencion != "")
                    {
                        //Se asignan los valores
                        try { objFacturaXML.fIVA = decimal.Parse(sIVA); }
                        catch { objFacturaXML.fIVA = 0; }
                        try { objFacturaXML.fRetenciones = decimal.Parse(sRetencion); }
                        catch { objFacturaXML.fRetenciones = 0; }
                        //se obtiene el nodo cfdi:Traslados
                        XmlNodeList lstTraslados = ((XmlElement)objImpuestosT).GetElementsByTagName("cfdi:Traslados");
                        foreach (XmlElement objTraslados in lstTraslados)
                        {
                            //se obtiene el nodo cfdi:Traslado
                            XmlNodeList lstTraslado = ((XmlElement)lstTraslados[0]).GetElementsByTagName("cfdi:Traslado");
                            foreach (XmlElement objTraslado in lstTraslado)
                            {
                                //si el concepto es iva
                                if (objTraslado.GetAttribute("impuesto") == "IVA")
                                {
                                    //se obtiene la tasa iva
                                    string sTasa = objTraslado.GetAttribute("tasa");
                                    //Se agrega al objeto factura
                                    objFacturaXML.fTasa = decimal.Parse(sTasa);
                                }
                            }
                        }

                        //se obtiene el nodo cfdi:Retenciones
                        XmlNodeList lstRetenciones = ((XmlElement)objImpuestosT).GetElementsByTagName("cfdi:Retenciones");
                        foreach (XmlElement objRetenciones in lstRetenciones)
                        {
                            //se obtiene el nodo cfdi:Retencion
                            XmlNodeList lstRetencion = ((XmlElement)lstRetenciones[0]).GetElementsByTagName("cfdi:Retencion");
                            foreach (XmlElement objRetencion in lstRetencion)
                            {
                                //Se obtiene el tipo de impuesto
                                string sImpuestoRetencion = objRetencion.GetAttribute("impuesto");
                                //se valida que el impuesto sea 002 para guardar los demas datos 
                                if (sImpuestoRetencion == "002")
                                {//Retencion
                                    string sImporteImpuestoRetencion = objRetencion.GetAttribute("importe");

                                    //se guardan datos en el objeto de concepto
                                    try { objFacturaXML.fTotalRetencion = decimal.Parse(sImporteImpuestoRetencion); }
                                    catch { objFacturaXML.fTotalRetencion = 0; }
                                }

                                //se valida que el impuesto sea 003 para guardar los demas datos de IEPS
                                if (sImpuestoRetencion == "001")
                                {//ISR
                                    string sImporteImpuestoISR = objRetencion.GetAttribute("importe");

                                    //se guardan datos en el objeto de concepto
                                    try { objFacturaXML.fTotalISR = decimal.Parse(sImporteImpuestoISR); }
                                    catch { objFacturaXML.fTotalISR = 0; }
                                }
                            }
                        }
                    }
                }
                #endregion

                #region concepto
                //se obtiene el nodo Conceptos
                XmlNodeList lstTotalConceptos = ((XmlElement)lstComprobante[0]).GetElementsByTagName("cfdi:Conceptos");
                foreach (XmlElement objTotalConcepto in lstTotalConceptos)
                {
                    //Se crea una lista para guardar los conceptos
                    List<Concepto> lstConcepto = new List<Concepto>();
                    //se obtiene el nodo TimbreFiscalDigital
                    XmlNodeList lstConceptos = ((XmlElement)lstTotalConceptos[0]).GetElementsByTagName("cfdi:Concepto");
                    foreach (XmlElement objConceptos in lstConceptos)
                    {
                        //Instancia Concepto
                        Concepto objConcepto = new Concepto();
                        //Se obtiene datos del concepto
                        string sDescripcion = objConceptos.GetAttribute("descripcion");
                        string sImporte = objConceptos.GetAttribute("importe");
                        string sValorUnitario = objConceptos.GetAttribute("valorunitario");
                        string sCantidad = objConceptos.GetAttribute("Cantidad");
                        string sCveUnidad = objConceptos.GetAttribute("ClaveUnidad");
                        string sDescuentoC = objConceptos.GetAttribute("Descuento");
                        string sObjImp = objConceptos.GetAttribute("ObjetoImp");
                        //Se agrega al objeto factura


                        //Se valida si es un proveedor que es el mismo concepto pero que agrega una guia
                        if (objFacturaXML.cProveedor.sRfc == "SLO030415G77")
                        {
                            objConcepto.sDescripcion = sDescripcion.Trim().Split(' ')[0].ToString().ToUpper();
                        }
                        else
                        {
                            objConcepto.sDescripcion = sDescripcion;
                        }

                        //objConcepto.sDescripcion = sDescripcion;
                        try { objConcepto.fImporte = decimal.Parse(sImporte); }
                        catch { objConcepto.fImporte = 0; }
                        try { objConcepto.fValorUnitario = decimal.Parse(sValorUnitario); }
                        catch { objConcepto.fValorUnitario = 0; }
                        try { objConcepto.fCantidad = decimal.Parse(sCantidad); }
                        catch { objConcepto.fCantidad = 0; }
                        objConcepto.sClaveUnidad = sCveUnidad;
                        try { objConcepto.fDescuento = decimal.Parse(sDescuentoC); }
                        catch { objConcepto.fDescuento = 0; }
                        try { objConcepto.iObjImp = int.Parse(sObjImp); }
                        catch { objConcepto.iObjImp = 0; }


                        //se recorren los impuestos
                        XmlNodeList lstImpuestosC = ((XmlElement)objConceptos).GetElementsByTagName("cfdi:impuestos");
                        foreach (XmlElement objImpuestos in lstImpuestosC)
                        {
                            //se inicializan las variables en 0
                            objConcepto.fImporteTraslado = 0;
                            objConcepto.fTasaOCuotaTraslado = 0;
                            objConcepto.fImporteRetencion = 0;
                            objConcepto.fTasaOCuotaRetencion = 0;

                            //se recorren los nodos de Traslados
                            XmlNodeList lstTraslados = ((XmlElement)objImpuestos).GetElementsByTagName("cfdi:Traslados");
                            foreach (XmlElement objTraslados in lstTraslados)
                            {
                                //se recorren los nodos de Traslado
                                XmlNodeList lstTraslado = ((XmlElement)objTraslados).GetElementsByTagName("cfdi:Traslado");
                                foreach (XmlElement objTraslado in lstTraslado)
                                {

                                    //Se obtiene datos del concepto traslado
                                    string sImpuestoTraslado = objTraslado.GetAttribute("impuesto");
                                    //se valida que el impuesto sea 002 para guardar los demas datos 
                                    if (sImpuestoTraslado == "002")
                                    {
                                        string sImporteTraslado = objTraslado.GetAttribute("importe");
                                        string sTasaOCuotaTraslado = objTraslado.GetAttribute("tasaOCuota");

                                        //se guardan datos en el objeto de concepto
                                        try { objConcepto.fImporteTraslado = decimal.Parse(sImporteTraslado); }
                                        catch { objConcepto.fImporteTraslado = 0; }
                                        try { objConcepto.fTasaOCuotaTraslado = decimal.Parse(sTasaOCuotaTraslado); }
                                        catch { objConcepto.fTasaOCuotaTraslado = 0; }
                                    }

                                    //se valida que el impuesto sea 003 para guardar los demas datos de IEPS
                                    if (sImpuestoTraslado == "003")
                                    {
                                        string sImporteIEPS = objTraslado.GetAttribute("importe");
                                        string sTasaOCuotaIEPS = objTraslado.GetAttribute("tasaOCuota");

                                        //se guardan datos en el objeto de concepto
                                        try { objConcepto.fImporteIEPS = decimal.Parse(sImporteIEPS); }
                                        catch { objConcepto.fImporteIEPS = 0; }
                                        try { objConcepto.fTasaOCuotaIEPS = decimal.Parse(sTasaOCuotaIEPS); }
                                        catch { objConcepto.fTasaOCuotaIEPS = 0; }
                                    }
                                }

                                //se recorren los nodos de Retenciones
                                XmlNodeList lstRetenciones = ((XmlElement)objImpuestos).GetElementsByTagName("cfdi:Retenciones");
                                foreach (XmlElement objRetenciones in lstRetenciones)
                                {
                                    //se recorren los nodos de Retencion
                                    XmlNodeList lstRetencion = ((XmlElement)lstRetenciones[0]).GetElementsByTagName("cfdi:Retencion");
                                    foreach (XmlElement objRetencion in lstRetencion)
                                    {
                                        //Se obtiene datos del concepto Retencion
                                        string sImpuestoRetencion = objRetencion.GetAttribute("impuesto");
                                        //se valida que el impuesto sea 002 para guardar los demas datos de Retención
                                        if (sImpuestoRetencion == "002")
                                        {
                                            string sImporteRetencion = objRetencion.GetAttribute("importe");
                                            string sTasaOCuotaRetencion = objRetencion.GetAttribute("tasaOCuota");

                                            //se guardan datos en el objeto de concepto
                                            try { objConcepto.fImporteRetencion = decimal.Parse(sImporteRetencion); }
                                            catch { objConcepto.fImporteRetencion = 0; }
                                            try { objConcepto.fTasaOCuotaRetencion = decimal.Parse(sTasaOCuotaRetencion); }
                                            catch { objConcepto.fTasaOCuotaRetencion = 0; }
                                        }

                                        //se valida que el impuesto sea 001 para guardar los demas datos de ISR
                                        if (sImpuestoRetencion == "001")
                                        {
                                            string sImporteISR = objRetencion.GetAttribute("importe");
                                            string sTasaOCuotaISR = objRetencion.GetAttribute("tasaOCuota");

                                            //se guardan datos en el objeto de concepto
                                            try { objConcepto.fImporteISR = decimal.Parse(sImporteISR); }
                                            catch { objConcepto.fImporteISR = 0; }
                                            try { objConcepto.fTasaOCuotaISR = decimal.Parse(sTasaOCuotaISR); }
                                            catch { objConcepto.fTasaOCuotaISR = 0; }
                                        }
                                    }

                                    //Se valida que si es factura de proveedor FERNANDO DUARTE ZUÑIGA
                                    if (objFacturaXML.cProveedor.sRfc.ToString() == "DUZF7907231P1")
                                    {//Se suman los montos de retenciones obtenidos
                                        objConcepto.fImporteRetencion = objConcepto.fImporteRetencion + objConcepto.fImporteISR;
                                        objConcepto.fTasaOCuotaRetencion = objConcepto.fTasaOCuotaRetencion + objConcepto.fTasaOCuotaISR;
                                    }
                                }
                            }
                            //se recorren los nodos de Retenciones
                            XmlNodeList lstRetencionesImp = ((XmlElement)objImpuestos).GetElementsByTagName("cfdi:Retenciones");
                            foreach (XmlElement objRetenciones in lstRetencionesImp)
                            {
                                //se recorren los nodos de Retencion
                                XmlNodeList lstRetencionImp = ((XmlElement)lstRetencionesImp[0]).GetElementsByTagName("cfdi:Retencion");
                                foreach (XmlElement objRetencion in lstRetencionImp)
                                {
                                    //Se obtiene datos del concepto Retencion
                                    string sImpuestoRetencion = objRetencion.GetAttribute("impuesto");
                                    //se valida que el impuesto sea 002 para guardar los demas datos de Retención
                                    if (sImpuestoRetencion == "002")
                                    {
                                        string sImporteRetencion = objRetencion.GetAttribute("importe");
                                        string sTasaOCuotaRetencion = objRetencion.GetAttribute("tasaOCuota");

                                        //se guardan datos en el objeto de concepto
                                        try { objConcepto.fImporteRetencion = decimal.Parse(sImporteRetencion); }
                                        catch { objConcepto.fImporteRetencion = 0; }
                                        try { objConcepto.fTasaOCuotaRetencion = decimal.Parse(sTasaOCuotaRetencion); }
                                        catch { objConcepto.fTasaOCuotaRetencion = 0; }
                                    }

                                    //se valida que el impuesto sea 001 para guardar los demas datos de ISR
                                    if (sImpuestoRetencion == "001")
                                    {
                                        string sImporteISR = objRetencion.GetAttribute("importe");
                                        string sTasaOCuotaISR = objRetencion.GetAttribute("tasaOCuota");

                                        //se guardan datos en el objeto de concepto
                                        try { objConcepto.fImporteISR = decimal.Parse(sImporteISR); }
                                        catch { objConcepto.fImporteISR = 0; }
                                        try { objConcepto.fTasaOCuotaISR = decimal.Parse(sTasaOCuotaISR); }
                                        catch { objConcepto.fTasaOCuotaISR = 0; }
                                    }
                                }
                                //Se valida que si es factura de proveedor FERNANDO DUARTE ZUÑIGA
                                if (objFacturaXML.cProveedor.sRfc.ToString() == "DUZF7907231P1")
                                {//Se suman los montos de retenciones obtenidos
                                    objConcepto.fImporteRetencion = objConcepto.fImporteRetencion + objConcepto.fImporteISR;
                                    objConcepto.fTasaOCuotaRetencion = objConcepto.fTasaOCuotaRetencion + objConcepto.fTasaOCuotaISR;
                                }
                            }
                        }
                        //se agrega objeto a lista con los valores del concepto 
                        lstConcepto.Add(objConcepto);
                    }
                    //Se agraga la lista de conceptos al objeto
                    objFacturaXML.lstConcepto = lstConcepto;
                }
                #endregion

                #region pedimento
                //agregamos numero pedimento (si la factura trae)
                objFacturaXML.sNoPedimento = fn_ObtenerPedimento(lstComprobante);
                #endregion

                #region referencia
                string[] sRespuesta = fn_ObtenerReferenciaGuia(lstComprobante);
                objFacturaXML.sNoReferencia = sRespuesta[0];
                objFacturaXML.sGuia = sRespuesta[1];
                #endregion
            }

            //mensaje correcto
            objFacturaXML.iResultado = 1;
            objFacturaXML.sMensaje = "Factura: " + objFacturaXML.sUuid + " obtenida con éxito";
        }
        catch (Exception ex)
        {
            //mensaje error
            objFacturaXML.iResultado = 0;
            objFacturaXML.sMensaje = "Error al leer xml: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para cambiar el nombre de un atributo en el xml a minusculas
    /// </summary>
    /// <param name="xDoc"></param>
    /// <param name="sNombre"></param>
    public void fn_CambiarAtributoLower(XmlDocument xDoc, string sNombre)
    {
        // Cambia el nombre del atributo a minusculas
        string sXMLActual = xDoc.InnerXml;
        try
        {
            if (sXMLActual.Contains(sNombre))
            {
                string sXML = sXMLActual.Replace(sNombre, sNombre.ToLower());
                xDoc.LoadXml(sXML);
            }
        }
        catch (Exception ex)
        {
            string sMensajeError = ex.Message;
            // Si no puede llenar el xml con el nuevo, se mantiene el actual para no perder la continuidad.
            try { xDoc.LoadXml(sXMLActual); }
            catch (Exception ex1)
            {
                string sMensajeError1 = ex.Message;
                //si ocurre una excepcion solo se controla que no se detenga la aplicación
            }
        }
    }

    /// <summary>
    /// Método para cambiar el nombre de un atributo en el xml
    /// </summary>
    /// <param name="xDoc"></param>
    /// <param name="sNomAnterior"></param>
    /// <param name="sNomNuevo"></param>
    public void fn_CambiaNombreAtributo(XmlDocument xDoc, string sNomAnterior, string sNomNuevo)
    {
        try
        {
            //reemplaza el nombre del atributo
            xDoc.LoadXml(xDoc.InnerXml.Replace(sNomAnterior, sNomNuevo));
        }
        catch (Exception ex)
        {
            //si ocurre una excepcion solo se controla que no se detenga la aplicación
        }
    }

    /// <summary>
    /// Método que recupera el folio del pedimento
    /// </summary>
    /// <param name="lstComprobante"></param>
    /// <returns></returns>
    private string fn_ObtenerPedimento(XmlNodeList lstComprobante)
    {
        string sNumeroPedimento = "";
        try
        {
            //se obtiene el nodo cfdi:Addenda
            XmlNodeList lstAdenada = ((XmlElement)lstComprobante[0]).GetElementsByTagName("cfdi:Addenda");
            foreach (XmlElement objAdenda in lstAdenada)
            {
                //se obtiene el nodo operacion
                XmlNodeList lstOperacion = ((XmlElement)lstAdenada[0]).GetElementsByTagName("operacion");
                //se obtiene el nodo operacion para FORD y MAZDA
                XmlNodeList lstOperacionMF = ((XmlElement)lstAdenada[0]).GetElementsByTagName("wf:wfactura");
                //se obtiene el nodo generales
                XmlNodeList lstGenerales = ((XmlElement)lstAdenada[0]).GetElementsByTagName("cfdi:Generales");

                if (lstOperacion.Count > 0)
                {
                    foreach (XmlElement objOperacion in lstOperacion)
                    {
                        //se obtiene el nodo patente 
                        XmlNodeList lstPatente = ((XmlElement)lstOperacion[0]).GetElementsByTagName("patente");
                        foreach (XmlElement objPatente in lstPatente)
                        {
                            //se obtiene el nodo pedimento 
                            XmlNodeList lstPedimento = ((XmlElement)lstPatente[0]).GetElementsByTagName("pedimento");
                            foreach (XmlElement objPedimento in lstPedimento)
                            {
                                //se obtiene el folio del pedimento
                                sNumeroPedimento = objPedimento.GetAttribute("numero");
                            }
                        }
                    }
                }
                else if (lstOperacionMF.Count > 0)
                {
                    //se busca el folio del pedimento en
                    foreach (XmlElement objOperacion in lstOperacionMF)
                    {
                        //se obtiene el folio del pedimento
                        sNumeroPedimento = (objOperacion.GetAttribute("extra11").Length >= 12 ? objOperacion.GetAttribute("extra11").Substring(5, 7) : "");
                    }
                }
                else if (lstGenerales.Count > 0)
                {//valida si el nodo existe
                    //recorre el nodo
                    foreach (XmlElement objGeneral in lstGenerales)
                    {
                        //se obtiene el folio del pedimento
                        sNumeroPedimento = objGeneral.GetAttribute("Pedimento");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            //si cae en error inesperado el folio de pedimento se manda vacio
            sNumeroPedimento = "";
        }
        if (sNumeroPedimento != "")
        {
            try
            {
                //se valida si la cadena de pedimento es numerica o trae otros caracteres
                var sNumPedimento = sNumeroPedimento;
                int iNumPedimento;
                bool isNumber = int.TryParse(sNumPedimento, out iNumPedimento);

                if (isNumber == true)
                {//numerica 
                    //verifica que contenga solo 7 caracteres
                    if (sNumeroPedimento.Length > 7)
                    {
                        //se obtiene la cantidad de caracteres correspondiente
                        sNumeroPedimento = sNumeroPedimento.Substring(0, 7);
                    }
                }
                else
                {//otros caracteres
                    sNumeroPedimento = "";
                }
            }
            catch
            {
                sNumeroPedimento = "";
            }
        }

        return sNumeroPedimento;
    }

    /// <summary>
    /// Método para extraer las refrencias y números de guia 
    /// </summary>
    /// <param name="lstComprobante"></param>
    /// <returns></returns>
    private string[] fn_ObtenerReferenciaGuia(XmlNodeList lstComprobante)
    {
        string sNoReferencia = "";
        string sGuiaMaster = "";
        string sGuiaHouse = "";
        string sGuias = "";
        string[] sRespuesta = new string[2];
        lstGuiasReferencia = new List<string>();
        try
        {
            //se obtiene el nodo cfdi:Addenda
            XmlNodeList lstAdenada = ((XmlElement)lstComprobante[0]).GetElementsByTagName("cfdi:Addenda");
            foreach (XmlElement objAdenda in lstAdenada)
            {
                //se obtiene el nodo generales
                XmlNodeList lstGenerales = ((XmlElement)lstAdenada[0]).GetElementsByTagName("cfdi:Generales");
                //se obtiene el nodo operacion
                XmlNodeList lstOperacion = ((XmlElement)lstAdenada[0]).GetElementsByTagName("operacion");               
                //se obtiene el nodo Encabezado
                XmlNodeList lstEncabezado = ((XmlElement)lstAdenada[0]).GetElementsByTagName("Encabezado");


                //valida si el nodo existe
                if (lstGenerales.Count > 0)
                {
                    //recorre el nodo
                    foreach (XmlElement objGeneral in lstGenerales)
                    {

                        //obtiene la referencia
                        sNoReferencia = objGeneral.GetAttribute("Referencia").Trim();
                        //obtiene la guia master
                        sGuiaMaster = objGeneral.GetAttribute("GuiaMaster").Replace(",", "");
                        //obtiene la guia house
                        sGuiaHouse = objGeneral.GetAttribute("GuiaHouse").Replace(",", "");
                        //concatena los resultados
                        sGuias += sGuiaMaster + "&" + sGuiaHouse + "|";

                        //se valida que no vengan vacios los datos 
                        if (sNoReferencia != "" && sGuiaMaster != "" && sGuiaHouse != "")
                        {
                            lstGuiasReferencia.Add(sGuiaMaster + "," + sGuiaHouse + "," + sNoReferencia + "|");
                        }
                    }
                }
                else if (lstOperacion.Count > 0)
                {
                    foreach (XmlElement objOperacion in lstOperacion)
                    {
                        //se obtiene el nodo patente 
                        XmlNodeList lstPatente = ((XmlElement)lstOperacion[0]).GetElementsByTagName("patente");
                        foreach (XmlElement objPatente in lstPatente)
                        {
                            //obtiene la referencia
                            //sNoReferencia = "";

                            //se obtiene el nodo guias 
                            XmlNodeList lstGuia = ((XmlElement)lstPatente[0]).GetElementsByTagName("guia");
                            for (int i = 0; i < lstGuia.Count; i++)
                            {
                                //obtiene la guia master
                                sGuiaMaster = ""; //lstGuia[i].InnerXml;
                                //obtiene la guia house
                                sGuiaHouse = lstGuia[i].InnerXml;
                                //concatena los resultados
                                sGuias += sGuiaMaster + "&" + sGuiaHouse + "|";
                                lstGuiasReferencia.Add(sGuiaMaster + "," + sGuiaHouse + "," + sNoReferencia + "|");
                            }
                        }
                    }
                } 
                else if (lstEncabezado.Count > 0)
                {
                    //recorre el nodo
                    foreach (XmlElement objEncabezadoA in lstEncabezado)
                    {

                        //obtiene la guia master
                        sGuiaMaster = objEncabezadoA.GetAttribute("GuiaMaster").Replace(",", "");
                        //obtiene la guia house
                        sGuiaHouse = objEncabezadoA.GetAttribute("GuiaHouse").Replace(",", "");
                        //concatena los resultados
                        sGuias += sGuiaMaster + "&" + sGuiaHouse + "|";

                        //se valida que no vengan vacios los datos 
                        if (sNoReferencia != "" && sGuiaMaster != "" && sGuiaHouse != "")
                        {
                            lstGuiasReferencia.Add(sGuiaMaster + "," + sGuiaHouse + "," + sNoReferencia + "|");
                        }
                    }
                }

                //valida si se consultó referencia guia
                if (sGuias.Length > 2)
                {
                    sGuias = sGuias.Substring(0, sGuias.Length - 1);
                }
                else
                {
                    sGuias = "";
                }
            }
        }
        catch (Exception ex)
        {
            //si cae en error inesperado el folio de pedimento se manda vacio
            sNoReferencia = "";
            sGuias = "";
        }
        sRespuesta[0] = sNoReferencia;
        sRespuesta[1] = sGuias;

        return sRespuesta;
    }

    /// <summary>
    /// Método que guarda las facturas en base de datos
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <param name="iIdUsuario"></param>
    /// <returns></returns>
    public string fn_GuardarFacturaXml(FacturaXML objFacturaXML, int iIdUsuario)
    {

        //Se comentan ya que no se les encontro un uso
        //foreach (DataRow row in objFacturaXML.dt_FacturaXml.Rows)
        //{
        //    foreach (String str in row.ItemArray)
        //    {
        //        datosFactura += str.ToString() + ",";
        //    }
        //}
        //foreach (DataRow row in objFacturaXML.dt_ArchivosFactura.Rows)
        //{
        //    foreach (String str in row.ItemArray)
        //    {
        //        datosArchivo += str.ToString() + ",";
        //    }
        //}
        //foreach (DataRow row in objFacturaXML.dt_ConceptoXml.Rows)
        //{
        //    foreach (String str in row.ItemArray)
        //    {
        //        datosConcepto += str.ToString() + ",";
        //    }
        //}

        if (objFacturaXML.sEnvioFactura == null || objFacturaXML.sEnvioFactura == "")
        {
            objFacturaXML.sEnvioFactura = "Carga Masiva";
        }

        //Se valida si la factura su totalidad de servicios es menor a 75
        //Se usa el proceso normal
        if (objFacturaXML.dt_ConceptoXml.Rows.Count < 75)
        {
            try
            {
                //Se instancia la clase conexión 
                Conexion objConexion = new Conexion();
                //Se verifica existencia del SP
                string sRes = objConexion.generarSP("pa_GuardarFacturaXml", 0, true);
                string[] sResOut = new string[2];
                if (sRes == "1")
                {
                    try
                    {
                        //Se pasan los parametros del SP
                        objConexion.agregarParametroSPTabla("@tFactura", objFacturaXML.dt_FacturaXml);
                        objConexion.agregarParametroSPTabla("@tArchivosFactura", objFacturaXML.dt_ArchivosFactura);
                        objConexion.agregarParametroSPTabla("@tServicioConcepto", objFacturaXML.dt_ConceptoXml);
                        //objConexion.agregarParametroSPTabla("@tGuiasReferencia", objFacturaXML.dt_GuiasRefrencia);
                        objConexion.agregarParametroSP("@sGuiasReferencias", SqlDbType.VarChar, objFacturaXML.sGuia);
                        objConexion.agregarParametroSP("@iType", SqlDbType.Int, objFacturaXML.iType.ToString());
                        objConexion.agregarParametroSP("@idUsuario", SqlDbType.Int, iIdUsuario.ToString());
                        objConexion.agregarParametroSP("@sEnvio", SqlDbType.VarChar, objFacturaXML.sEnvioFactura.ToString());
                        //Se ejecuta el SP
                        sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                        if (sResOut[0] == "1")
                        {
                            //Se retorna el mensaje de éxito
                            objFacturaXML.iResultadoInsertFactura = 1;
                            objFacturaXML.iResultado = 1;
                            objFacturaXML.sMensaje = "Factura guardada con éxito";
                        }
                        else
                        {
                            //Se retorna el mensaje de error
                            objFacturaXML.iResultadoInsertFactura = 0;
                            objFacturaXML.iResultado = 0;
                            objFacturaXML.sMensaje = "Error al guardar la factura: " + sResOut[0];
                        }
                    }
                    catch (Exception ex)
                    {
                        //Se guarda el mensaje de error
                        objFacturaXML.iResultado = 0;
                        objFacturaXML.sMensaje = "Excepción al guardar la factura: " + ex.Message.ToString();
                    }
                }
                return sRes;
            }
            catch (Exception ex)
            {
                objFacturaXML.iResultado = 0;
                return ex.Message.ToString();
            }
        }
        else//Si excede mas de 75 lineas de servicios, se manda mejor a cargar por separado
        {
            //Si la factura contiene mas de 50 servicios se utiliza otro metodo para
            //cargar la factura y no se cierre la conexion
            return fn_CargarFacturaGrandeBD(objFacturaXML, iIdUsuario);
        }
    }

    /// <summary>
    /// Método para cargar una factura que cuente con mas de 75 servicios, esto para no saturar la BD
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <param name="iIdUsuario"></param>
    /// <returns></returns>
    private string fn_CargarFacturaGrandeBD(FacturaXML objFacturaXML, int iIdUsuario)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_GuardarFacturaXmlGrande", 0, true);
            string[] sResOut = new string[2];
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSPTabla("@tFactura", objFacturaXML.dt_FacturaXml);
                    objConexion.agregarParametroSPTabla("@tArchivosFactura", objFacturaXML.dt_ArchivosFactura);
                    //objConexion.agregarParametroSPTabla("@tServicioConcepto", objFacturaXML.dt_ConceptoXml);
                    //objConexion.agregarParametroSPTabla("@tGuiasReferencia", objFacturaXML.dt_GuiasRefrencia);
                    objConexion.agregarParametroSP("@sGuiasReferencias", SqlDbType.VarChar, objFacturaXML.sGuia);
                    objConexion.agregarParametroSP("@iType", SqlDbType.Int, objFacturaXML.iType.ToString());
                    objConexion.agregarParametroSP("@idUsuario", SqlDbType.Int, iIdUsuario.ToString());
                    objConexion.agregarParametroSP("@sEnvio", SqlDbType.VarChar, objFacturaXML.sEnvioFactura.ToString());
                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[0] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objFacturaXML.iResultadoInsertFactura = 1;
                        objFacturaXML.iResultado = 1;
                        objFacturaXML.sMensaje = "Factura guardada con éxito";
                        int iRes;
                        try
                        {
                            iRes = int.Parse(sResOut[1].ToString());
                        }
                        catch { iRes = 0; }
                        if (iRes > 0)
                        {
                            if (fn_CargarServiciosFactura(objFacturaXML, iRes))
                            {
                                objFacturaXML.iResultadoInsertFactura = 1;
                                objFacturaXML.iResultado = 1;
                                objFacturaXML.sMensaje = "Factura guardada con éxito";
                            }
                            else
                            {
                                objFacturaXML.iResultadoInsertFactura = 0;
                                objFacturaXML.iResultado = 0;
                                objFacturaXML.sMensaje = "Error fatal al cargar los servicios";
                            }

                        }
                        else
                        {
                            objFacturaXML.iResultadoInsertFactura = 0;
                            objFacturaXML.iResultado = 0;
                            objFacturaXML.sMensaje = "Error fatal al cargar los servicios";
                        }
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objFacturaXML.iResultadoInsertFactura = 0;
                        objFacturaXML.iResultado = 0;
                        objFacturaXML.sMensaje = "Error al guardar la factura: " + sResOut[0];
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objFacturaXML.iResultado = 0;
                    objFacturaXML.sMensaje = "Excepción al guardar la factura: " + ex.Message.ToString();
                }
            }
            return sRes;
        }
        catch (Exception ex)
        {
            objFacturaXML.iResultado = 0;
            return ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método ára cargar los servicios de la facturas
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <param name="iIdFactura"></param>
    /// <returns></returns>
    private bool fn_CargarServiciosFactura(FacturaXML objFacturaXML,int iIdFactura)
    {
        int iContadorServ=0;
        foreach (Concepto concepto in objFacturaXML.lstConcepto)
        {
            try
            {
                //Se instancia la clase conexión 
                Conexion objConexion = new Conexion();
                //Se verifica existencia del SP
                string sRes = objConexion.generarSP("pa_GuardarServiciosFacturaXmlGrande", 0, true);
                string[] sResOut = new string[2];
                if (sRes == "1")
                {
                    try
                    {
                        //Se pasan los parametros del SP
                        objConexion.agregarParametroSP("@iIdFactura", SqlDbType.BigInt, iIdFactura.ToString());
                        objConexion.agregarParametroSP("@descripcion", SqlDbType.VarChar, concepto.sDescripcion);
                        objConexion.agregarParametroSP("@importe", SqlDbType.Float, concepto.fImporte.ToString());
                        objConexion.agregarParametroSP("@valorUnitario", SqlDbType.Float, concepto.fValorUnitario.ToString());
                        objConexion.agregarParametroSP("@UUID", SqlDbType.VarChar, objFacturaXML.sUuid);
                        objConexion.agregarParametroSP("@proveedor", SqlDbType.VarChar, objFacturaXML.cProveedor.sRfc);
                        objConexion.agregarParametroSP("@tasa", SqlDbType.Float, objFacturaXML.fTasa.ToString());
                        objConexion.agregarParametroSP("@importeTraslado", SqlDbType.Float, concepto.fImporteTraslado.ToString());
                        objConexion.agregarParametroSP("@tasaOCuotaTraslado", SqlDbType.Float, concepto.fTasaOCuotaTraslado.ToString());
                        objConexion.agregarParametroSP("@importeRetencion", SqlDbType.Float, concepto.fImporteRetencion.ToString());
                        objConexion.agregarParametroSP("@tasaOCuotaRetencion", SqlDbType.Float, concepto.fTasaOCuotaRetencion.ToString());
                        objConexion.agregarParametroSP("@importeISR", SqlDbType.Float, concepto.fImporteISR.ToString());
                        objConexion.agregarParametroSP("@tasaOCuotaISR", SqlDbType.Float, concepto.fTasaOCuotaISR.ToString());
                        objConexion.agregarParametroSP("@cantidad", SqlDbType.Float, concepto.fCantidad.ToString());
                        objConexion.agregarParametroSP("@cveUnidad", SqlDbType.VarChar, concepto.sClaveUnidad);
                        objConexion.agregarParametroSP("@descuento", SqlDbType.Float, concepto.fDescuento.ToString());
                        objConexion.agregarParametroSP("@importeIEPS", SqlDbType.Float, concepto.fImporteIEPS.ToString());
                        objConexion.agregarParametroSP("@tasaOCuotaIEPS", SqlDbType.Float, concepto.fTasaOCuotaIEPS.ToString());

                        //Se ejecuta el SP
                        sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                        if (sResOut[0] == "1")
                        {
                            //Se retorna el mensaje de éxito
                            iContadorServ++;
                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
        if (objFacturaXML.dt_ConceptoXml.Rows.Count > iContadorServ)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    /// <summary>
    /// Método que valida que el cliente de la factura coincida con la subReferencia principal
    /// o la subreferencia de la carpeta que contiene las facturas
    /// o la subreferencia del nombre del archivo
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <param name="iIdSubRefereniaCuerpo"></param>
    public void fn_ValidaClienteReferencias(FacturaXML objFacturaXML, int iIdSubRefereniaCuerpo)
    {
        int iIdReferenciaAddenda = 0;
        string sRfcClienteReferencia = "";
        try
        {
            //obtiene referencia addenda
            string sNoReferenciaAddenda = objFacturaXML.sNoReferencia;
            //valida referencia addenda no vacia
            if (sNoReferenciaAddenda != null && sNoReferenciaAddenda != "" && iIdSubRefereniaCuerpo==0)
            {
                //obtiene id referencia
                iIdReferenciaAddenda = fn_ObtenerIdSubReferencia(sNoReferenciaAddenda);
                //asigna id referencia
                objFacturaXML.iIdSubReferencia = iIdReferenciaAddenda;
                objFacturaXML.iResultado = 1;
                objFacturaXML.sMensaje = "Cliente: " + objFacturaXML.cCliente.sNomCliente + " - RFC: " + objFacturaXML.cCliente.sRfc + "";
            }
            else
            {
                #region REFERENCIA PROPORCIONADA
                // Validar Cliente con la referencia proporcionada por el Usuario/WS.
                #region Referencia - Cliente Operativo
                // Obtiene el rfc del cliente operativo de la referencia.
                sRfcClienteReferencia = fn_ObtenerClienteReferencia(iIdSubRefereniaCuerpo);
                // Valida la refrencia indicada.
                // Verifica si el cliente de la factura (RFC-FAC) coincide con el cliente operativo de la referencia (RFC-REF-OP).
                fn_ValidaCliente(objFacturaXML, objFacturaXML.cCliente.sRfc, sRfcClienteReferencia);

                // Si el iResultado es 2:Error Validación, por lo tanto si es diferente de 2 se asigna el id de la subreferencia al modelo de factura.
                // Cuando iResultado 1 indica que la validación fue correcta.
                if (objFacturaXML.iResultado != 2)
                {
                    // Asigna id referencia.
                    objFacturaXML.iIdSubReferencia = iIdSubRefereniaCuerpo;
                }

                // Si ocurrio algun error el iResultado será diferente de 1:Exito, y 0:Error no controlado, 
                if (objFacturaXML.iResultado != 1 && objFacturaXML.iResultado != 0)
                { // Si no aprueba la validacion el cliente no corresponde y 
                  // verifica que la aduana de la referencia del comitente coincida con la aduana de la referencia.
                    fn_ValidaAduanaComitenteReferencia(objFacturaXML, objFacturaXML.cCliente.sRfc, iIdSubRefereniaCuerpo);

                    // Si aprueba indica iResultado 1:Exito, por lo tanto si es diferente de 2:Error Validación se asigan el id de la subreferencia.
                    if (objFacturaXML.iResultado != 2)
                    {
                        // Asigna id referencia.
                        objFacturaXML.iIdSubReferencia = iIdSubRefereniaCuerpo;
                    }

                }
                #endregion

                #region Referencia - Cliente Contable
                // Si no se valida la relación con el Cliente Operativo, realiza el proceso con el cliente Contable.
                if (objFacturaXML.iResultado != 1)
                {
                    // Restablece mensaje de referencia para eveluar nuevamente.
                    objFacturaXML.iResultadoReferencia = 0;
                    objFacturaXML.sMensajeReferencia = "";

                    // Obtiene el rfc del Cliente Contable de la referencia.
                    sRfcClienteReferencia = fn_ObtenerClienteContableReferencia(iIdSubRefereniaCuerpo);
                    // Valida la refrencia indicada.
                    // Verifica si el cliente de la factura (RFC-FAC) coincide con el cliente contable de la referencia (RFC-REF-CO).
                    fn_ValidaCliente(objFacturaXML, objFacturaXML.cCliente.sRfc, sRfcClienteReferencia);

                    // Si el iResultado es 2:Error Validación, por lo tanto si es diferente de 2 se asigna el id de la subreferencia al modelo de factura.
                    // Cuando iResultado 1 indica que la validación fue correcta.
                    if (objFacturaXML.iResultado != 2)
                    {
                        // Asigna id referencia.
                        objFacturaXML.iIdSubReferencia = iIdSubRefereniaCuerpo;
                    }

                    // Valida que los clientes coincidan, si ocurrio algun error el iResultado será diferente de 1:Exito, y 0:Error no controlado, 
                    if (objFacturaXML.iResultado != 1 && objFacturaXML.iResultado != 0)
                    {// Si no aprueba la validacion el cliente no corresponde y 
                     // verifica que la aduana de la referencia del comitente coincida con la aduana de la referencia.
                        fn_ValidaAduanaComitenteReferencia(objFacturaXML, objFacturaXML.cCliente.sRfc, iIdSubRefereniaCuerpo);

                        // Si aprueba indica iResultado 1:Exito, por lo tanto si es diferente de 2:Error Validación se asigan el id de la subreferencia.
                        if (objFacturaXML.iResultado != 2)
                        {
                            // Asigna id referencia.
                            objFacturaXML.iIdSubReferencia = iIdSubRefereniaCuerpo;
                        }

                    }
                }
                #endregion
                #endregion

                if (objFacturaXML.iResultado != 1 || objFacturaXML.iIdSubReferencia == 0)
                { // En caso de que no se apruebe la validación o que la subreferencia no se haya asignado aun, 
                  // se verifica si se uso el nombre de la carpeta como medio para indicar la referencia de la factura.
                    #region REFERENCIA NOMBRE CARPETA 
                    // Validar Cliente con la Referencia Obbtenida del nombre de la carpeta.
                    #region Carpeta - Cliente Operativo
                    // Obtiene la subreferencia de la carpeta.
                    string sSubReferenciaCarpeta = objFacturaXML.sCarpetaCont;
                    if (sSubReferenciaCarpeta == null) { sSubReferenciaCarpeta = ""; }
                    sSubReferenciaCarpeta = sSubReferenciaCarpeta.Replace("[[", "[").Replace("[", "/");

                    int iIdSubReferenciaCarpeta = 0;
                    if (sSubReferenciaCarpeta != "")
                    {
                        iIdSubReferenciaCarpeta = fn_ObtenerIdSubReferencia(sSubReferenciaCarpeta);
                        // Validar solo si la carpeta es una subreferencia.
                        if (iIdSubReferenciaCarpeta != 0)
                        {
                            // Restablece mensaje de referencia para evaluar nuevamente.
                            objFacturaXML.iResultadoReferencia = 0;
                            objFacturaXML.sMensajeReferencia = "";

                            // Obtiene el rfc del cliente operativo de la referencia.
                            sRfcClienteReferencia = fn_ObtenerClienteReferencia(iIdSubReferenciaCarpeta);

                            // Verifica si el cliente de la factura (RFC-FAC) coincide con el cliente operativo de la referencia carpeta (RFC-REF-OP).
                            fn_ValidaCliente(objFacturaXML, objFacturaXML.cCliente.sRfc, sRfcClienteReferencia);

                            // Si el iResultado es 2:Error Validación, por lo tanto si es diferente de 2 se asigna el id de la subreferencia al modelo de factura.
                            // Cuando iResultado 1 indica que la validación fue correcta.
                            if (iIdSubReferenciaCarpeta != 0 && objFacturaXML.iResultado != 2)
                            {
                                objFacturaXML.iIdSubReferencia = iIdSubReferenciaCarpeta;
                            }

                            // Valida que los clientes coincidan, si ocurrio algun error el iResultado será diferente de 1:Exito, y 0:Error no controlado, 
                            if (objFacturaXML.iResultado != 1 && objFacturaXML.iResultado != 0)
                            {// Si no aprueba la validacion el cliente no corresponde y 
                             // verifica que la aduana de la referencia del comitente coincida con la aduana de la referencia.
                                fn_ValidaAduanaComitenteReferencia(objFacturaXML, objFacturaXML.cCliente.sRfc, iIdSubReferenciaCarpeta);

                                // Si aprueba indica iResultado 1:Exito, por lo tanto si es diferente de 2:Error Validación se asigan el id de la subreferencia.
                                if (objFacturaXML.iResultado != 2)
                                {
                                    // Asigna id referencia.
                                    objFacturaXML.iIdSubReferencia = iIdSubReferenciaCarpeta;
                                }

                            }
                        }
                    }

                    #endregion
                    #region Carpeta - Cliente Contable
                    // Si no se valida la relación con el Cliente Operativo, realiza el proceso con el cliente Contable.
                    if (objFacturaXML.iResultado != 1)
                    {
                        // Obtiene la subreferencia de la carpeta.
                        sSubReferenciaCarpeta = objFacturaXML.sCarpetaCont;
                        if (sSubReferenciaCarpeta == null) { sSubReferenciaCarpeta = ""; }
                        sSubReferenciaCarpeta = sSubReferenciaCarpeta.Replace("[[", "[").Replace("[", "/");
                        iIdSubReferenciaCarpeta = fn_ObtenerIdSubReferencia(sSubReferenciaCarpeta);
                        // Validar solo si la carpeta es una subreferencia.
                        if (iIdSubReferenciaCarpeta != 0)
                        {
                            // Restablece mensaje de referencia para eveluar nuevamente.
                            objFacturaXML.iResultadoReferencia = 0;
                            objFacturaXML.sMensajeReferencia = "";

                            // Obtiene el rfc del cliente contable de la referencia.
                            sRfcClienteReferencia = fn_ObtenerClienteContableReferencia(iIdSubReferenciaCarpeta);
                            // Valida la refrencia de la carpeta.
                            // Verifica si el cliente de la factura (RFC-FAC) coincide con el cliente contable de la referencia carpeta (RFC-REF-CO).
                            fn_ValidaCliente(objFacturaXML, objFacturaXML.cCliente.sRfc, sRfcClienteReferencia);

                            // Si el iResultado es 2:Error Validación, por lo tanto si es diferente de 2 se asigna el id de la subreferencia al modelo de factura.
                            // Cuando iResultado 1 indica que la validación fue correcta.
                            if (iIdSubReferenciaCarpeta != 0)
                            {
                                objFacturaXML.iIdSubReferencia = iIdSubReferenciaCarpeta;
                            }

                            // Valida que los clientes coincidan, si ocurrio algun error el iResultado será diferente de 1:Exito, y 0:Error no controlado, 
                            if (objFacturaXML.iResultado != 1 && objFacturaXML.iResultado != 0)
                            {// Si no aprueba la validacion el cliente no corresponde y 
                             // verifica que la aduana de la referencia del comitente coincida con la aduana de la referencia.
                                fn_ValidaAduanaComitenteReferencia(objFacturaXML, objFacturaXML.cCliente.sRfc, iIdSubReferenciaCarpeta);

                                // Si aprueba indica iResultado 1:Exito, por lo tanto si es diferente de 2:Error Validación se asigan el id de la subreferencia.
                                if (objFacturaXML.iResultado != 2)
                                {
                                    // Asigna id referencia.
                                    objFacturaXML.iIdSubReferencia = iIdSubReferenciaCarpeta;
                                }
                            }
                        }
                    }
                    #endregion
                    #endregion
                }

                if (objFacturaXML.iResultado != 1 || objFacturaXML.iIdSubReferencia == 0)
                {// En caso de que no se apruebe la validación o que la subreferencia no se haya asignado aun, 
                 // se verifica si se uso el nombre del archivo como medio para indicar la referencia de la factura.

                    #region REFERENCIA NOMBRE ARCHIVO
                    // Validar el cliente con la Referencia Obtenida desde el nombre del archivo.
                    #region Archivo - Cliente Operativo
                    // Obtiene la subreferencia del archivo.
                    string sSubReferenciaArchivo = System.IO.Path.GetFileNameWithoutExtension(objFacturaXML.sNomArchivoXml);
                    if (sSubReferenciaArchivo == null) { sSubReferenciaArchivo = ""; }
                    sSubReferenciaArchivo = sSubReferenciaArchivo.Replace("[[", "[").Replace("[", "/");
                    int iIdSubReferenciaArchivo = 0;
                    // Validar solo si la carpeta es una subreferencia.
                    if (sSubReferenciaArchivo != "")
                    {
                        iIdSubReferenciaArchivo = fn_ObtenerIdSubReferencia(sSubReferenciaArchivo);
                        // Validar solo si la carpeta es una subreferencia.
                        if (iIdSubReferenciaArchivo != 0)
                        {
                            // Restablece mensaje de referencia para eveluar nuevamente.
                            objFacturaXML.iResultadoReferencia = 0;
                            objFacturaXML.sMensajeReferencia = "";

                            // Obtiene el rfc del cliente operativo de la referencia.
                            sRfcClienteReferencia = fn_ObtenerClienteReferencia(iIdSubReferenciaArchivo);

                            // Verifica si el cliente de la factura (RFC-FAC) coincide con el cliente operativo de la referencia del archivo (RFC-REF-OP).
                            fn_ValidaCliente(objFacturaXML, objFacturaXML.cCliente.sRfc, sRfcClienteReferencia);

                            // Si el iResultado es 2:Error Validación, por lo tanto si es diferente de 2 se asigna el id de la subreferencia al modelo de factura.
                            // Cuando iResultado 1 indica que la validación fue correcta.
                            if (iIdSubReferenciaArchivo != 0 && objFacturaXML.iResultado != 2)
                            {
                                objFacturaXML.iIdSubReferencia = iIdSubReferenciaArchivo;
                            }

                            // Valida que exista relación de factura con referencia, si ocurrio algun error el iResultado será diferente de 1:Exito, y 0:Error no controlado, 
                            if (objFacturaXML.iResultado != 1 && objFacturaXML.iResultado != 0)
                            {// Si no aprueba la validacion el cliente no corresponde y 
                             // verifica que la aduana de la referencia del comitente coincida con la aduana de la referencia.
                                fn_ValidaAduanaComitenteReferencia(objFacturaXML, objFacturaXML.cCliente.sRfc, iIdSubReferenciaArchivo);
                                // Si aprueba indica iResultado 1:Exito, por lo tanto si es diferente de 2:Error Validación se asigan el id de la subreferencia.
                                if (objFacturaXML.iResultado != 2)
                                {
                                    // Asigna id referencia.
                                    objFacturaXML.iIdSubReferencia = iIdSubReferenciaArchivo;
                                }
                            }
                        }
                    }
                    #endregion
                    #region Archivo - Cliente Contable
                    // Si no se valida la relación con el Cliente Operativo, realiza el proceso con el cliente Contable.
                    if (objFacturaXML.iResultado != 1)
                    {
                        // Obtiene la subreferencia del archivo.
                        sSubReferenciaArchivo = System.IO.Path.GetFileNameWithoutExtension(objFacturaXML.sNomArchivoXml);
                        if (sSubReferenciaArchivo == null) { sSubReferenciaArchivo = ""; }
                        sSubReferenciaArchivo = sSubReferenciaArchivo.Replace("[[", "[").Replace("[", "/");
                        iIdSubReferenciaArchivo = fn_ObtenerIdSubReferencia(sSubReferenciaArchivo);
                        // Validar solo si la carpeta es una subreferencia.
                        if (iIdSubReferenciaArchivo != 0)
                        {
                            // Restablece mensaje de referencia para eveluar nuevamente.
                            objFacturaXML.iResultadoReferencia = 0;
                            objFacturaXML.sMensajeReferencia = "";

                            // Obtiene el rfc del cliente contable de la referencia.
                            sRfcClienteReferencia = fn_ObtenerClienteContableReferencia(iIdSubReferenciaArchivo);

                            // Verifica si el cliente de la factura (RFC-FAC) coincide con el cliente contable de la referencia archivo (RFC-REF-CO).
                            fn_ValidaCliente(objFacturaXML, objFacturaXML.cCliente.sRfc, sRfcClienteReferencia);

                            // Si el iResultado es 2:Error Validación, por lo tanto si es diferente de 2 se asigna el id de la subreferencia al modelo de factura.
                            // Cuando iResultado 1 indica que la validación fue correcta.
                            // Validar solo si la carpeta es una subreferencia.
                            if (iIdSubReferenciaArchivo != 0)
                            {
                                objFacturaXML.iIdSubReferencia = iIdSubReferenciaArchivo;
                            }
                            // Valida que exista relacion de factura con referencia, si ocurrio algun error el iResultado será diferente de 1:Exito, y 0:Error no controlado, 
                            if (objFacturaXML.iResultado != 1 && objFacturaXML.iResultado != 0)
                            {// Si no aprueba la validacion el cliente no corresponde y 
                             // verifica que la aduana de la referencia del comitente coincida con la aduana de la referencia.
                                fn_ValidaAduanaComitenteReferencia(objFacturaXML, objFacturaXML.cCliente.sRfc, iIdSubReferenciaArchivo);

                                // Si aprueba indica iResultado 1:Exito, por lo tanto si es diferente de 2:Error Validación se asigan el id de la subreferencia.
                                if (objFacturaXML.iResultado != 2)
                                {
                                    // Asigna id referencia.
                                    objFacturaXML.iIdSubReferencia = iIdSubReferenciaArchivo;
                                }
                            }
                        }
                    }
                    #endregion
                    #endregion
                }

                ////valida que exista relacion de factura con referencia
                //if (objFacturaXML.iResultado != 1)
                //{
                //    //valida que exista relacion de factura con referencia
                //    if (objFacturaXML.iResultado != 1)
                //    {
                //        // cuando no encuentra nada con el rfc de cliente operativo checa el contable
                //        #region
                //        // se realizan las mismas operaciones pero ahora con el cliente contable de la referencia -----------------------------------------------
                //        if (objFacturaXML.iResultado != 1)
                //        {
                //            //valida que exista relacion de factura con referencia
                //            if (objFacturaXML.iResultado != 1)
                //            {
                //                //valida que exista relacion de factura con referencia
                //                if (objFacturaXML.iResultado != 1)
                //                {

                //                }
                //            }
                //        }
                //        #endregion
                //    }
                //}
                // Terminan las llaves de las validaciones.
            }
        }
        catch (Exception ex)
        {
            objFacturaXML.iResultado = 0;
            objFacturaXML.sMensaje = "Exception al validar cliente de la factura con cliente de la referencia: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para validar que el cliente de la factura sea correcto
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <param name="sRfcClienteFactura"></param>
    /// <param name="sRfcClienteReferencia"></param>
    public void fn_ValidaCliente(FacturaXML objFacturaXML, string sRfcClienteFactura, string sRfcClienteReferencia)
    {
        try
        {
            //valida que el cliente de la factura no sea nulo
            sRfcClienteFactura = (sRfcClienteFactura != null ? sRfcClienteFactura : "");
            //valida que el cliente de la referencia no sea nulo
            sRfcClienteReferencia = (sRfcClienteReferencia != null ? sRfcClienteReferencia : "");

            //instancia conexión
            Conexion objConexion = new Conexion();
            //inicia consulta cliente
            string sQuery = "";

            //se valida si el rfc del cliente es general o específico 
            if (sRfcClienteFactura == "XEXX010101000" || sRfcClienteFactura == "EXTR920901TS4" || sRfcClienteFactura == "XAXX010101000")
            { //rfc general 
                if (objFacturaXML.sIdClienteExt == null)
                {
                    //se obtiene el cliente solo con el nombre 
                    sQuery = " select top 1 rfc from tcliente where idEstatus = 1 and REPLACE(REPLACE(replace(nomCliente,',',''),'.',''),' ','') = REPLACE(REPLACE(replace(replace('" + objFacturaXML.cCliente.sNomCliente + "',',',''),'.',''),' ',''),'amp;','') ";
                }
                else
                {
                    List<string> cliext;
                    
                    sQuery = " select top 1 rfc from tcliente where idEstatus = 1 and idcliente ='"+ objFacturaXML.sIdClienteExt + "';";

                    string sQuerycliext = " select top 1 rfc,nomCliente from tcliente where idEstatus = 1 and idcliente ='" + objFacturaXML.sIdClienteExt + "';";
                    cliext = objConexion.ejecutarConsultaRegistroMultiples(sQuerycliext);
                    objFacturaXML.cCliente.sRfc = cliext[1];
                    objFacturaXML.cCliente.sNomCliente = cliext[2];
                }
            }
            else
            { //rfc específico

                //se obtiene el cliente con el rfc y el nombre
                //sQuery = " select  rfc from tcliente where  (REPLACE(REPLACE(replace(nomCliente,',',''),'.',''),' ','') =  replace(replace(replace('" + objFacturaXML.cCliente.sNomCliente + "',',',''),'.',''),' ','') or rfc = '" + sRfcClienteFactura + "') and idEstatus = 1 ";
                sQuery = " select  case when " +
                         " (select top 1 rfc from tcliente where  rfc = '" + sRfcClienteFactura + "' and idEstatus = 1) is not null " +
                         "   then  " +
                         " (select top 1 rfc from tcliente where  rfc = '" + sRfcClienteFactura + "' and idEstatus = 1) " +
                         " else " +
                         " (select top 1 rfc from tcliente where REPLACE(REPLACE(replace(nomCliente,',',''),'.',''),' ','') =  REPLACE(replace(replace(replace('" + objFacturaXML.cCliente.sNomCliente + "',',',''),'.',''),' ',''),'amp;','') and idEstatus = 1) " +
                         " end  ";
            }

            //obtiene cliente
            string sCliente = objConexion.ejecutarConsultaRegistroSimple(sQuery)[1];

            //valida que el cliente de la factura exista
            if (sCliente != null && sCliente != "")
            {
                //cliente de la factura
                objFacturaXML.sMensaje = "Cliente: " + objFacturaXML.cCliente.sNomCliente + " - RFC: " + objFacturaXML.cCliente.sRfc + "";
                //el cliente es valido
                objFacturaXML.iResultado = 1;
                //valida que exista referencia
                if (sRfcClienteReferencia != null && sRfcClienteReferencia != "")
                {
                    //valida si el cliente de factura es igual al cliente de la referencia
                    if (sCliente != sRfcClienteReferencia)
                    {
                        //Se crea la ocnsulta para saber si el rfc del comitente como cliente aparece en la factura
                        string sQUery = "SELECT top 1 tcli.rfc FROM tClienteComitente tcc " +
                                        "INNER JOIN tComitente tcom ON tcc.idComitente = tcom.idComitente " +
                                        "INNER JOIN tCliente tcli ON tcc.idCliente = tcli.idCliente " +
                                        "WHERE tcom.rfc = '" + sRfcClienteFactura + "' AND tcli.rfc = '" + sRfcClienteReferencia + "'";
                        //Se ejecuta la ocnsulta
                        string[] sComitente = objConexion.ejecutarConsultaRegistroSimple(sQUery);
                        //Se comparaan el rfcCOmitente con el rfc que tiene la factura
                        if (sComitente[1] != sRfcClienteFactura)
                        {
                            //se iguala iIdSubreferencia a 0 porque no es correcto el cliente 
                            objFacturaXML.iIdSubReferencia = 0;
                            //el cliente es valido
                            objFacturaXML.iResultado = 2;
                            objFacturaXML.iResultadoReferencia = 1;
                            //el cliente de la factura no coincide con el cliente de la referencia
                            objFacturaXML.sMensajeReferencia = "El cliente: " + objFacturaXML.cCliente.sNomCliente + " al que se facturan los servicios no corresponde con la referencia, la factura se guardara sin relación a la referencia.";
                        }
                    }
                }
            }
            else
            {
                //el cliente de la factura no existe en el sistema
                objFacturaXML.iResultado = 0;
                objFacturaXML.sMensaje = "El cliente: " + objFacturaXML.cCliente.sNomCliente + " no existe en sistema.";
            }
        }
        catch (Exception ex)
        {
            //ocurrió una excepción no controlada al validar el cliente
            objFacturaXML.iResultado = 0;
            objFacturaXML.sMensaje = "Excepción al validar cliente: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para validar que la aduana del comitente coincida con la aduana de la referencia
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <param name="sRfcClienteFactura"></param>
    /// <param name="iIdSubRefereniaCuerpo"></param>
    public void fn_ValidaAduanaComitenteReferencia(FacturaXML objFacturaXML, string sRfcClienteFactura, int iIdSubRefereniaCuerpo)
    {
        try
        {
            //valida que el cliente de la factura no sea nulo
            sRfcClienteFactura = (sRfcClienteFactura != null ? sRfcClienteFactura : "");

            //instancia conexión
            Conexion objConexion = new Conexion();

            //Se crea la ocnsulta para saber si el rfc del comitente como cliente aparece en la factura
            string sQuery = " SELECT COUNT(*) FROM tSubReferencia tsubr where idSubReferencia = " + iIdSubRefereniaCuerpo + " and " +
                            " tsubr.idAduana in (select idAduana from tClienteAduana where idCliente = (select idCliente from tCliente " +
                            " where (rfc in (select rfc from tComitente where rfc = '" + sRfcClienteFactura + "' ))))";

            //Se ejecuta la ocnsulta
            string[] sResuesta = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            //Se valida que esxista un resultado
            if (sResuesta[0] == "1")
            {
                //se valida que esten relacionados por aduana 
                if (sResuesta[1] != "0")
                {
                    //el cliente es valido
                    objFacturaXML.iResultado = 1;
                    objFacturaXML.sMensajeReferencia = "";
                    objFacturaXML.iResultadoReferencia = 0;
                }
                else
                {
                    //se iguala iIdSubreferencia a 0 porque no es correcto el cliente 
                    objFacturaXML.iIdSubReferencia = 0;
                    //el cliente es valido
                    objFacturaXML.iResultado = 2;
                    //el cliente de la factura no coincide con el cliente de la referencia
                    objFacturaXML.sMensaje = "El cliente: " + objFacturaXML.cCliente.sNomCliente + " al que se facturan los servicios no corresponde con la referencia, la factura se guardara sin relación a la referencia.";
                }

            }

        }
        catch (Exception ex)
        {
            //ocurrió una excepción no controlada al validar la Aduana
            objFacturaXML.iResultado = 0;
            objFacturaXML.sMensaje = "Excepción al validar Aduana: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para obtener el rfc del cliente de la subreferencia
    /// </summary>
    /// <param name="idSubReferencia"></param>
    /// <returns></returns>
    private string fn_ObtenerClienteReferencia(int idSubReferencia)
    {
        string sRfcCliente = "";
        try
        {
            if (idSubReferencia != 0)
            {
                Conexion objConexion = new Conexion();
                string sQuery = "select tc.rfc from tSubReferencia tsub" +
                                " join tCliente tc on tsub.idClienteOperativo =  tc.idCliente" +
                                " where tsub.idSubReferencia = " + idSubReferencia + "";
                string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                if (sRes[0] == "1")
                {
                    sRfcCliente = sRes[1].ToString();
                }
                else
                {
                    sRfcCliente = "";
                }
            }
            else
            {
                sRfcCliente = "";
            }
        }
        catch (Exception ex)
        {
            sRfcCliente = "";
        }
        return sRfcCliente;
    }
    /// <summary>
    /// Método para obtener el rfc del cliente contable de la subreferencia
    /// </summary>
    /// <param name="idSubReferencia"></param>
    /// <returns></returns>
    private string fn_ObtenerClienteContableReferencia(int idSubReferencia)
    {
        string sRfcCliente = "";
        try
        {
            if (idSubReferencia != 0)
            {
                Conexion objConexion = new Conexion();
                string sQuery = "select tc.rfc from tSubReferencia tsub" +
                                " join tCliente tc on tsub.idClienteContable =  tc.idCliente" +
                                " where tsub.idSubReferencia = " + idSubReferencia + "";
                string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                if (sRes[0] == "1")
                {
                    sRfcCliente = sRes[1].ToString();
                }
                else
                {
                    sRfcCliente = "";
                }
            }
            else
            {
                sRfcCliente = "";
            }
        }
        catch (Exception ex)
        {
            sRfcCliente = "";
        }
        return sRfcCliente;
    }

    /// <summary>
    /// Método para validar que el proveedor de la factura sea correcto
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <param name="lstProveedor"></param>
    public void fn_ValidaProveedor(FacturaXML objFacturaXML)
    {
        try
        {
            Conexion objConexion = new Conexion();
            //Se valida el tipo de factura
            if (objFacturaXML.iType != 9 && objFacturaXML.iType != 10)
            {//cualquier factura

                string sQuery = "select rfc from tproveedor where rfc = '" + (objFacturaXML.cProveedor.sRfc != null ? objFacturaXML.cProveedor.sRfc : "") + "'";
                string sProveedor = objConexion.ejecutarConsultaRegistroSimple(sQuery)[1];
                //valida que exista el cliente
                if (sProveedor != null && sProveedor != "")
                {
                    //mensaje correcto
                    objFacturaXML.iResultado = 1;
                    objFacturaXML.sMensaje = "Proveedor: " + objFacturaXML.cProveedor.sNomProveedor + " - RFC: " + objFacturaXML.cProveedor.sRfc + "";
                }
                else
                {
                    if (objFacturaXML.cProveedor.sRfc == "XEXX010101001")
                    {
                        //mensaje correcto
                        objFacturaXML.sMensaje = "Proveedor: " + objFacturaXML.cProveedor.sNomProveedor + " - RFC: " + objFacturaXML.cProveedor.sRfc + "";
                        objFacturaXML.iResultado = 1;
                    }
                    else
                    {
                        //mensaje de error
                        objFacturaXML.iResultado = 0;
                        objFacturaXML.sMensaje = "El proveedor: " + objFacturaXML.cProveedor.sNomProveedor + " no existe en sistema.";
                    }
                }
            }
            else
            { //facturas caja chica

                //Se obtiene el proveedor de poliza

                //Se crea arreglo con atributos
                string[] arrAtributos = { "sRfc", "sNomProveedor" };

                string sQuery = @" select rfc as sRfc,nomProveedor as sNomProveedor from tProveedor where rfc=
                                    (SELECT SUBSTRING (codigoAnalisis,2,LEN(codigoAnalisis)-1) 
									FROM tPolizaContable TPC
                                    INNER JOIN tProveedorCajaChica TPCC ON TPCC.idProveedorCC=TPC.idProveedor
                                    WHERE idPolizaContable = " + objFacturaXML.iIdPolizaContable + ")" ;
                //Se ejecuta el método para obtener datos
                objConexion.ejecutaRecuperaObjeto<Proveedor>(sQuery, arrAtributos, objFacturaXML.cProveedor);

                //objFacturaXML.cProveedor.sRfc = objFacturaXML.sRfcProvFCCH;
                //objFacturaXML.cProveedor.sNomProveedor = objFacturaXML.sNomProvFCCH;

                objFacturaXML.iResultado = 1;
                objFacturaXML.sMensajeProveedor = "Proveedor: correcto";
            }
        }
        catch (Exception ex)
        {
            //mensaje de error
            objFacturaXML.iResultado = 0;
            objFacturaXML.sMensaje = "Excepción al validar proveedor: " + ex.Message;
        }
    }

    /// <summary>
    /// Método que valida que exista archivo xml y pdf para la factura
    /// </summary>
    /// <param name="objFacturaXML"></param>
    public void fn_ValidaNombreArchivo(FacturaXML objFacturaXML)
    {
        try
        {
            //si el nombre de los xml no esta en nulo
            if (objFacturaXML.sNomArchivoXml != null && objFacturaXML.sNomArchivoPdf != null)
            {
                //el nombre de los archivos es valido
                objFacturaXML.iResultado = 1;
                objFacturaXML.sMensaje = "El nombre de los archivos coincide.";
            }
            else
            {
                //valida cual nombre de archivo esta vacío
                if (objFacturaXML.sNomArchivoXml != null)
                {
                    //mensaje error en el nombre del pdf
                    objFacturaXML.sMensaje = "No se cargo el archivo pdf para el documento xml: " + objFacturaXML.sNomArchivoXml + "";
                }
                else
                {
                    //mensaje error en el nombre del xml
                    objFacturaXML.sMensaje = "No se cargo el archivo xml para el documento pdf: " + objFacturaXML.sNomArchivoPdf + "";
                }
                //respuesta de error
                objFacturaXML.iResultado = 0;
            }
        }
        catch (Exception ex)
        {
            //respuesta de error
            objFacturaXML.iResultado = 0;
            objFacturaXML.sMensaje = "Excepción al validar nombre de archivos: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método que valida que la factura no este guardada en base de datos
    /// </summary>
    /// <param name="objFacturaXML"></param>
    public void fn_ValidaFactura(FacturaXML objFacturaXML)
    {
        try
        {
            //buscamos en base si la factura ya esta cargada
            fn_ObtenerIdFactura(objFacturaXML);
            //valida información de la factura
            if (objFacturaXML.iResultado == 1)
            {
                //valida si ya existe una factura
                if (objFacturaXML.sIdFactura != "" && objFacturaXML.sIdFactura != null)
                {
                    //no se puede cargar esta factura porque ya esta guardada
                    objFacturaXML.iResultado = 0;
                    objFacturaXML.sMensaje = "La factura: " + objFacturaXML.sUuid + " ya se encuentra guardada.";
                }
                else
                {
                    //la factura aún no se ha guardado
                    objFacturaXML.iResultado = 1;
                    objFacturaXML.sMensaje = "La factura: " + objFacturaXML.sUuid + " no se encuentra guardada.";
                }
            }
        }
        catch (Exception ex)
        {
            //ocurrió una excepcion al validar si la factura existe
            objFacturaXML.iResultado = 0;
            objFacturaXML.sMensaje = "Excepción al validar la factura: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para consultar id factura
    /// </summary>
    /// <param name="objFacturaXML"></param>
    public void fn_ObtenerIdFactura(FacturaXML objFacturaXML)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Consulta
            string SQuery = "select idFactura from tfactura where UUID = '" + objFacturaXML.sUuid + "'";
            //Se verifica existencia del SP
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(SQuery);
            //valida consulta correcta
            if (sRes[0] == "1")
            {
                //clase de seguridad
                Security secIdFactura = new Security(sRes[1]);
                //asigna id encriptado
                objFacturaXML.sIdFactura = secIdFactura.Encriptar();
                //mensaje de correcto
                objFacturaXML.iResultado = 1;
                objFacturaXML.sMensaje = "Factura consultada correctamente";
            }
            else
            {
                //mensaje de erro
                objFacturaXML.iResultado = 0;
                objFacturaXML.sMensaje = "Error al consultar factura: " + sRes[0].ToString();
            }
        }
        catch (Exception ex)
        {
            //mensaje de error
            objFacturaXML.iResultado = 0;
            objFacturaXML.sMensaje = "Exception al consultar factura: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método que valida que se puedan cargar las facturas de un zip
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <returns></returns>
    public string fn_ValidarFacturaZip(FacturaXML objFacturaXML)
    {
        string sIcinoExito = "fa fa-check-circle fa-green-sm";
        string sIcinoError = "fa fa-exclamation-triangle fa-yellow-sm";
        string sDiv = "", sIcon = "";
        objFacturaXML.sFacturasC = "";

        //valida que los nombres de los archivos coincida
        if (objFacturaXML.iResultadoArchivo != 0)
        {
            //validar que la factura no este cargada
            if (objFacturaXML.iResultadoFactura != 0)
            {
                //valida cliente y proveedor de la factura
                if (objFacturaXML.iResultadoCliente == 0 || objFacturaXML.iResultadoProveedor == 0)
                {
                    if (objFacturaXML.iType > 2 && objFacturaXML.iResultadoCliente == 0 && objFacturaXML.iResultadoProveedor == 1)
                    {
                        sIcon = sIcinoExito;
                    }
                    else
                    {
                        //se agrega valerta de error
                        sIcon = sIcinoError;
                    }
                }
                else
                {
                    //valida si existe alguna alerta
                    sIcon = (objFacturaXML.iResultadoCliente == 1 ? sIcinoExito : sIcinoError);
                    //valida si se guardo con exito la factura
                    objFacturaXML.sFacturasC = (objFacturaXML.iResultadoCliente == 1 ? "'" + objFacturaXML.sUuid + "'" + "," : "");
                }

                //Se valida el tipo de factura
                if (objFacturaXML.iType == 9 || objFacturaXML.iType == 10)
                {//factura caja chica
                    sDiv = "<div>" +
                            "<div class=\"text-center\">" +
                                "<span data-toggle=\"modal\" data-target=\"#dialogConfirmaCarga\" " +
                                "class=\"" + sIcon + "\" onclick=\"javascript:fn_ObtenerDatosFactura('" + (objFacturaXML.sMensajeUsoCFDIHtml != null ? objFacturaXML.sMensajeUsoCFDIHtml.Replace("\"", "!") : "") + "'," +//mensaje uso CFDI
                                                                                                     "'" + (objFacturaXML.sMensajeFormaPagoHtml != null ? objFacturaXML.sMensajeFormaPagoHtml.Replace("\"", "!") : "") + "'," +//mensaje Forma de Pago
                                                                                                     "''," +//mensaje Archivo
                                                                                                     "''," +//mensaje Factura
                                                                                                     "'" + (objFacturaXML.sMensajeClienteHtml != null ? objFacturaXML.sMensajeClienteHtml.Replace("\"", "!") : "") + "'," +//mensaje cliente
                                                                                                     "'" + (objFacturaXML.sMensajeProveedorHtml != null ? objFacturaXML.sMensajeProveedorHtml.Replace("\"", "!") : "") + "'," +//mensaje proveedo
                                                                                                     "'" + (objFacturaXML.sUuid != null && objFacturaXML.sUuid != "" ? objFacturaXML.sUuid : "") + "'," +//mensaje uuid
                                                                                                     "'" + (objFacturaXML.sNoFactura != null && objFacturaXML.sNoFactura != "" ? objFacturaXML.sNoFactura : "") + "'," +//mensaje nofactura
                                                                                                     "'" + (objFacturaXML.fMonto != null ? objFacturaXML.fMonto : 0) + "'," +//mensaje monto
                                                                                                     "'" + (objFacturaXML.sMoneda != null && objFacturaXML.sMoneda != "" ? objFacturaXML.sMoneda : "") + "');\"></span>" +
                            "</div>" +
                          "</div>";
                }
                else
                {//todas las facturas
                    sDiv = "<div>" +
                            "<div class=\"text-center\">" +
                                "<span data-toggle=\"modal\" data-target=\"#dialogConfirmaCarga\" " +
                                "class=\"" + sIcon + "\" onclick=\"javascript:fn_ObtenerDatosFactura(''," +//mensaje referencia
                                                                                                    "''," +//mensaje factura
                                                                                                    "''," +//mensaje nomArchivo
                                                                                                    "'" + (objFacturaXML.sMensajeClienteHtml != null ? objFacturaXML.sMensajeClienteHtml.Replace("\"", "!") : "") + "'," +//mensaje cliente
                                                                                                    "'" + (objFacturaXML.sMensajeProveedorHtml != null ? objFacturaXML.sMensajeProveedorHtml.Replace("\"", "!") : "") + "'," +//mensaje proveedo
                                                                                                    "'" + (objFacturaXML.sUuid != null && objFacturaXML.sUuid != "" ? objFacturaXML.sUuid : "") + "'," +//mensaje uuid
                                                                                                    "'" + (objFacturaXML.sNoFactura != null && objFacturaXML.sNoFactura != "" ? objFacturaXML.sNoFactura : "") + "'," +//mensaje nofactura
                                                                                                    "'" + (objFacturaXML.fMonto != null ? objFacturaXML.fMonto : 0) + "'," +//mensaje monto
                                                                                                    "'" + (objFacturaXML.sMoneda != null && objFacturaXML.sMoneda != "" ? objFacturaXML.sMoneda : "") + "');\"></span>" +
                            "</div>" +
                          "</div>";
                }
            }
            else
            {
                //Se valida el tipo de factura
                if (objFacturaXML.iType == 9 || objFacturaXML.iType == 10)
                {
                    sDiv = "<div>" +
                        "<div class=\"text-center\">" +
                            "<span data-toggle=\"modal\" data-target=\"#dialogConfirmaCarga\" " +
                            "class=\"" + sIcinoError + "\" onclick=\"javascript:fn_ObtenerDatosFactura(''," +//mensaje uso cfdi" +
                                                                                                       "''," +//mensaje forma de pago
                                                                                                       "''," +//mensaje archivo
                                                                                                       "'" + (objFacturaXML.sMensajeFacturaHtml != null ? objFacturaXML.sMensajeFacturaHtml.Replace("\"", "!") : "") + "'," +//mensaje factura
                                                                                                       "''," +//mensaje cliente
                                                                                                       "''," +//mensaje proveedor
                                                                                                       "'" + (objFacturaXML.sUuid != null && objFacturaXML.sUuid != "" ? objFacturaXML.sUuid : "") + "'," +//mensaje uuid
                                                                                                       "'" + (objFacturaXML.sNoFactura != null && objFacturaXML.sNoFactura != "" ? objFacturaXML.sNoFactura : "") + "'," +//mensaje nofactura
                                                                                                       "'" + (objFacturaXML.fMonto != null ? objFacturaXML.fMonto : 0) + "'," +//mensaje monto
                                                                                                       "'" + (objFacturaXML.sMoneda != null && objFacturaXML.sMoneda != "" ? objFacturaXML.sMoneda : "") + "');\"></span>" +
                        "</div>" +
                      "</div>";
                }
                else
                {
                    sDiv = "<div>" +
                            "<div class=\"text-center\">" +
                                "<span data-toggle=\"modal\" data-target=\"#dialogConfirmaCarga\" " +
                                "class=\"" + sIcinoError + "\" onclick=\"javascript:fn_ObtenerDatosFactura(''," +//mensaje nom archivo" +
                        "                                                                                   '" + (objFacturaXML.sMensajeFacturaHtml != null ? objFacturaXML.sMensajeFacturaHtml.Replace("\"", "!") : "") + "'," +//mensaje factura
                                                                                                          "''," +//mensaje nom archivo
                                                                                                          "''," +//mensaje cliente
                                                                                                          "''," +//mensaje proveedor
                                                                                                          "'" + (objFacturaXML.sUuid != null && objFacturaXML.sUuid != "" ? objFacturaXML.sUuid : "") + "'," +//mensaje uuid
                                                                                                          "'" + (objFacturaXML.sNoFactura != null && objFacturaXML.sNoFactura != "" ? objFacturaXML.sNoFactura : "") + "'," +//mensaje nofactura
                                                                                                          "'" + (objFacturaXML.fMonto != null ? objFacturaXML.fMonto : 0) + "'," +//mensaje monto
                                                                                                          "'" + (objFacturaXML.sMoneda != null && objFacturaXML.sMoneda != "" ? objFacturaXML.sMoneda : "") + "');\"></span>" +
                            "</div>" +
                          "</div>";
                }
            }
        }
        else
        {
            sIcon = sIcinoError;
            //Se valida el tipo de factura
            if (objFacturaXML.iType == 9 || objFacturaXML.iType == 10)
            {
                sDiv = "<div>" +
                        "<div class=\"text-center\">" +
                            "<span data-toggle=\"modal\" data-target=\"#dialogConfirmaCarga\" " +
                            "class=\"" + sIcon + "\" onclick=\"javascript:fn_ObtenerDatosFactura(''," +//mensaje uso cfdi
                                                                                                "''," +//mensaje forma de pago                                                                                                
                                                                                                "'" + (objFacturaXML.sMensajeArchivoHtml != null ? objFacturaXML.sMensajeArchivoHtml.Replace("\"", "!") : "") + "'," +//mensaje archivo
                                                                                                "''," +//mensaje factura
                                                                                                "''," +//mensaje cliente
                                                                                                "''," +//mensaje proveedor
                                                                                                "'" + (objFacturaXML.sUuid != null && objFacturaXML.sUuid != "" ? objFacturaXML.sUuid : "") + "'," +//mensaje uuid
                                                                                                "'" + (objFacturaXML.sNoFactura != null && objFacturaXML.sNoFactura != "" ? objFacturaXML.sNoFactura : "") + "'," +//mensaje nofactura
                                                                                                "'" + (objFacturaXML.fMonto != null ? objFacturaXML.fMonto : 0) + "'," +//mensaje monto
                                                                                                "'" + (objFacturaXML.sMoneda != null && objFacturaXML.sMoneda != "" ? objFacturaXML.sMoneda : "") + "');\"></span>" +
                        "</div>" +
                      "</div>";
            }
            else
            {
                sDiv = "<div>" +
                        "<div class=\"text-center\">" +
                            "<span data-toggle=\"modal\" data-target=\"#dialogConfirmaCarga\" " +
                            "class=\"" + sIcon + "\" onclick=\"javascript:fn_ObtenerDatosFactura(''," +//mensaje factura
                                                                                                "'" + (objFacturaXML.sMensajeArchivoHtml != null ? objFacturaXML.sMensajeArchivoHtml.Replace("\"", "!") : "") + "'," +//mensaje archivo
                                                                                                "''," +//mensaje cliente
                                                                                                "''," +//mensaje proveedor
                                                                                                "'" + (objFacturaXML.sUuid != null && objFacturaXML.sUuid != "" ? objFacturaXML.sUuid : "") + "'," +//mensaje uuid
                                                                                                "'" + (objFacturaXML.sNoFactura != null && objFacturaXML.sNoFactura != "" ? objFacturaXML.sNoFactura : "") + "'," +//mensaje nofactura
                                                                                                "'" + (objFacturaXML.fMonto != null ? objFacturaXML.fMonto : 0) + "'," +//mensaje monto
                                                                                                "'" + (objFacturaXML.sMoneda != null && objFacturaXML.sMoneda != "" ? objFacturaXML.sMoneda : "") + "');\"></span>" +
                        "</div>" +
                      "</div>";
            }
        }
        return sDiv;
    }

    /// <summary>
    /// Método que valida que se puedan cargar las facturas descargadas por correo
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <returns></returns>
    public string fn_ValidarFacturaCorreo(FacturaXML objFacturaXML)
    {
        string alertCorrecto = "style='color: #3c763d; background-color: #dff0d8; border-color: #d6e9c6;'";
        string alertError = "style='color: #8a6d3b;background-color: #fcf8e3;border-color: #faebcc;'";
        //inicia tabla
        string tabla = "";
        //abre un renglon
        tabla += "<tr>";
        //primera celda
        string sDatosGeneral =
                 "<th " + alertCorrecto + ">" +
                 "<label>NoFactura:</label>" + (objFacturaXML.sNoFactura != null && objFacturaXML.sNoFactura != "" ? objFacturaXML.sNoFactura : "") + "<br />" +
                 "<label>UUID:</label>" + (objFacturaXML.sUuid != null && objFacturaXML.sUuid != "" ? objFacturaXML.sUuid : "") + "<br />" +
                 "<label>Monto:</label>$" + (objFacturaXML.fMonto != null ? objFacturaXML.fMonto : 0) + "<br />" +
                 "<label>Moneda:</label>" + (objFacturaXML.sMoneda != null && objFacturaXML.sMoneda != "" ? objFacturaXML.sMoneda : "") +
                 "</th>";
        tabla += sDatosGeneral;

        //valida que se se cargara xml y pdf para la factura
        if (objFacturaXML.iResultadoArchivo != 0)
        {
            //validar que la factura no este cargada
            if (objFacturaXML.iResultadoFactura != 0)
            {
                //validamos que el cliente y el proveedor sea correcto
                if (objFacturaXML.iResultadoProveedor == 0 || objFacturaXML.iResultadoCliente == 0)
                {
                    //segunda celda
                    tabla += "<th " + (objFacturaXML.iResultadoCliente == 1 ? alertCorrecto : alertError) + ">" + objFacturaXML.sMensajeClienteHtml + "</th>";
                    //tercera celda
                    tabla += "<th " + (objFacturaXML.iResultadoProveedor == 1 ? alertCorrecto : alertError) + ">" + objFacturaXML.sMensajeProveedorHtml + "</th>";
                    //manda estatus indicando que no se puede cargar al sistema
                    tabla += "<th " + alertError + ">No Cargado</th>";
                }
                else
                {
                    //segunda celda
                    tabla += (objFacturaXML.iResultadoCliente == 1 ? "<th " + alertCorrecto + ">" + objFacturaXML.sMensajeClienteHtml + "</th>" : "<th " + alertError + ">" + objFacturaXML.sMensajeClienteHtml + "</th>");
                    //tercera celda
                    tabla += "<th " + alertCorrecto + ">" + objFacturaXML.sMensajeProveedorHtml + "</th>";
                    //manda estatus indicando que se puede cargar al sistema
                    tabla += "<th " + alertCorrecto + ">Cargado</th>";
                }
            }
            else
            {
                //segunda celda
                tabla += "<th colspan=\"2\" " + alertError + ">" + objFacturaXML.sMensajeFacturaHtml + "</th>";
                //manda estatus indicando que no se puede cargar al sistema
                tabla += "<th " + alertError + ">No Cargado</th>";
            }
        }
        else
        {
            //segunda celda
            tabla += "<th colspan=\"2\" " + alertError + ">" + objFacturaXML.sMensajeArchivoHtml + "</th>";
            //manda estatus indicando que no se puede cargar al sistema
            tabla += "<th " + alertError + ">No Cargado</th>";
        }
        //cierra el renglon
        tabla += "</tr>";
        //regresar tabla
        return tabla;
    }

    /// <summary>
    /// Método para crear log carga
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <returns></returns>
    public void fn_CrearLogCarga(FacturaXML objFacturaXML, int iIdUsuario, string sDetalle)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarLogCargaFacturaWS", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                objConexion.agregarParametroSP("@sDetalle", SqlDbType.VarChar, sDetalle);
                objConexion.agregarParametroSP("@sIdUsuario", SqlDbType.VarChar, iIdUsuario.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@sResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objFacturaXML.iIdCarga = int.Parse(sResOut[1]);
                }
                else
                {
                    //Se retorna el mensaje de error
                    objFacturaXML.iIdCarga = 0;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objFacturaXML.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para obtener los archivos dentro de una carpeta
    /// </summary>
    /// <param name="lstArchivoFactura"></param>
    /// <param name="iIdSubReferenciaCuerpo"></param>
    /// <param name="sRuta"></param>
    /// <returns></returns>
    public string fn_ObtenerListaArchivos(List<ArchivoFactura> lstArchivoFactura, int iIdSubReferenciaCuerpo, string sRuta)
    {
        try
        {
            //Descomprime todos los zip que puedan existir
            string sRes = fn_DescomprimeFacturas(sRuta);
            //valida que se descomprimieran correctamente los archivos zip
            if (sRes == "1")
            {
                //Obtener la lista de facturas pdf 
                sRes = fn_ListarArchivosPdf(lstArchivoFactura, iIdSubReferenciaCuerpo, sRuta);
                //valida que se listaran correctamente los archivos pdf
                if (sRes == "1")
                {
                    //Obtener la lista de facturas xml
                    sRes = fn_ListarArchivosXml(lstArchivoFactura, iIdSubReferenciaCuerpo, sRuta);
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
    /// Método para descomprimir recursivamente los zip dentro de un directorio 
    /// </summary>
    /// <param name="ruta"></param>
    /// <returns></returns>
    private string fn_DescomprimeFacturas(string ruta)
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
                    fn_DescomprimeFacturas(objFile.DirectoryName + "\\" + System.IO.Path.GetFileNameWithoutExtension(objFile.Name));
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
    /// Método para listar las facturas pdf
    /// </summary>
    /// <param name="lstArchivoFactura"></param>
    /// <param name="iIdSubReferenciaCuerpo"></param>
    /// <param name="ruta"></param>
    /// <returns></returns>
    private string fn_ListarArchivosPdf(List<ArchivoFactura> lstArchivoFactura, int iIdSubReferenciaCuerpo, string ruta)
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
                    var validacion = (from archivo in lstArchivoFactura
                                      where archivo.sCarpeta == System.IO.Path.GetFileNameWithoutExtension(objFile.Name) &&
                                          archivo.sNomArchivoPdf == objFile.Name
                                      select archivo).FirstOrDefault();

                    if (validacion == null)
                    {
                        //obtenemos el nombre de la carpeta que contiene la factura
                        string[] arrRuta = objFile.FullName.Split('\\');
                        string sCarpetaCont = arrRuta[arrRuta.Length - 2];

                        //se crea una instancia para guardar la información del pdf
                        ArchivoFactura objArchivoFactura = new ArchivoFactura();
                        objArchivoFactura.sCarpetaCont = sCarpetaCont;
                        objArchivoFactura.sCarpeta = System.IO.Path.GetFileNameWithoutExtension(objFile.Name);
                        objArchivoFactura.sNomArchivoPdf = objFile.Name;
                        //objArchivoFactura.iIdSubReferencia = iIdSubReferenciaCuerpo;
                        objArchivoFactura.sRutaProyecto = objFile.DirectoryName;
                        //se agrega el objeto factura a la lista
                        lstArchivoFactura.Add(objArchivoFactura);
                    }
                }
            }
            return "1";
        }
        catch (Exception ex)
        {
            //Exception no controlada al lista el archivo pdf
            return "Exception al listar las facturas pdf: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para listar las facturas xml
    /// </summary>
    /// <param name="lstArchivoFactura"></param>
    /// <param name="iIdSubReferenciaCuerpo"></param>
    /// <param name="ruta"></param>
    /// <returns></returns>
    private string fn_ListarArchivosXml(List<ArchivoFactura> lstArchivoFactura, int iIdSubReferenciaCuerpo, string ruta)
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
                    var validacion = (from archivo in lstArchivoFactura
                                      where archivo.sCarpeta == System.IO.Path.GetFileNameWithoutExtension(objFile.Name) &&
                                          archivo.sNomArchivoXml == objFile.Name
                                      select archivo).FirstOrDefault();
                    if (validacion == null)
                    {
                        //buscamos si ya se guardo un pdf con el mismo nombre
                        ArchivoFactura objArchivoFactura = (from archivo in lstArchivoFactura
                                                            where archivo.sCarpeta ==
                                                                  System.IO.Path.GetFileNameWithoutExtension(objFile.Name) &&
                                                                  System.IO.Path.GetFileNameWithoutExtension(archivo.sNomArchivoPdf) ==
                                                                  System.IO.Path.GetFileNameWithoutExtension(objFile.Name)
                                                            select archivo).FirstOrDefault();
                        //si no se guardó un pdf con el mismo nombre
                        if (objArchivoFactura == null)
                        {
                            ////se crea una instancia para guardar la información del pdf
                            //objArchivoFactura = new ArchivoFactura();
                            //objArchivoFactura.sRutaXml = objFile.DirectoryName + "\\" + objFile.Name;

                            ////se obtiene el numero de factura del xml
                            //FacturaXML objFacturaXML = new FacturaXML();
                            //fn_LeerXML(objFacturaXML, objArchivoFactura);

                            ////si se puede obtener el numro de factura del xml
                            //if (objFacturaXML.iResultado == 1)
                            //{
                            //    //buscamos el nofactura en los nombres del pdf
                            //    objArchivoFactura = (from archivo in lstArchivoFactura
                            //                         where archivo.sCarpeta.Contains(objFacturaXML.sNoFactura) &&
                            //                               archivo.sNomArchivoPdf.Contains(objFacturaXML.sNoFactura)
                            //                         select archivo).FirstOrDefault();

                            //    //si el nombre de pdf no tiene ningun numero de factura
                            //    if (objArchivoFactura == null)
                            //    {
                            //        //obtenemos el nombre de la carpeta que contiene la factura
                            //        string[] arrRuta = objFile.FullName.Split('\\');
                            //        string sCarpetaCont = arrRuta[arrRuta.Length - 2];

                            //        //si encontramos un pdf con el numero de factura
                            //        objArchivoFactura = new ArchivoFactura();
                            //        objArchivoFactura.sCarpetaCont = sCarpetaCont;
                            //        objArchivoFactura.sCarpeta = System.IO.Path.GetFileNameWithoutExtension(objFile.Name);
                            //        objArchivoFactura.sRutaXml = objFile.DirectoryName + "\\" + objFile.Name;
                            //        objArchivoFactura.sNomArchivoXml = objFile.Name;
                            //        //objArchivoFactura.iIdSubReferencia = iIdSubReferenciaCuerpo;
                            //        objArchivoFactura.sRutaProyecto = objFile.DirectoryName;
                            //        //objArchivoFactura.sNomArchivoPdf = "";
                            //        lstArchivoFactura.Add(objArchivoFactura);
                            //    }
                            //    else
                            //    {
                            //        //si ya se habia procesado el pdf se actualizan los atributos xml
                            //        objArchivoFactura.sRutaXml = objFile.DirectoryName + "\\" + objFile.Name;
                            //        objArchivoFactura.sNomArchivoXml = objFile.Name;
                            //    }
                            //}
                            //else
                            //{
                            //obtenemos el nombre de la carpeta que contiene la factura
                            string[] arrRuta = objFile.FullName.Split('\\');
                            string sCarpetaCont = arrRuta[arrRuta.Length - 2];

                            //se guarda el xml sin archivo pdf
                            objArchivoFactura = new ArchivoFactura();
                            objArchivoFactura.sCarpetaCont = sCarpetaCont;
                            objArchivoFactura.sCarpeta = System.IO.Path.GetFileNameWithoutExtension(objFile.Name);
                            objArchivoFactura.sRutaXml = objFile.DirectoryName + "\\" + objFile.Name;
                            objArchivoFactura.sNomArchivoXml = objFile.Name;
                            //objArchivoFactura.iIdSubReferencia = iIdSubReferenciaCuerpo;
                            objArchivoFactura.sRutaProyecto = objFile.DirectoryName;
                            //objArchivoFactura.sNomArchivoPdf = "";
                            lstArchivoFactura.Add(objArchivoFactura);
                            // }
                        }
                        else
                        {
                            //si ya se habia procesado el pdf se actualizan los atributos xml
                            objArchivoFactura.sRutaXml = objFile.DirectoryName + "\\" + objFile.Name;
                            objArchivoFactura.sNomArchivoXml = objFile.Name;
                        }
                    }
                }
            }
            return "1";
        }
        catch (Exception ex)
        {
            //Exception no controlada al listar el archivo xml
            return "Exception al listar las facturas xml: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para invertir una cadena de texto
    /// </summary>
    /// <param name="s"></param>
    /// <returns></returns>
    public static string fn_InvertirCadena(string s)
    {
        char[] charArray = s.ToCharArray();
        Array.Reverse(charArray);
        return new string(charArray);
    }

    /// <summary>
    ///  Método para obtener el id de la subreferencia a partir del folio de la subreferencia
    /// </summary>
    /// <param name="sSubReferencia"></param>
    /// <returns></returns>
    public int fn_ObtenerIdSubReferencia(string sSubReferencia)
    {
        int iIdSubReferenia = 0;
        try
        {
            string sProvRFC = "";
            string sQuery = "";
            string sClien = "";
            try
            {
                //Si pasa esta validacion significa que si hay proveedor, de o ser asi se asigna una consulta normal
                sProvRFC = this.cProveedor.sRfc;
                sClien = this.cCliente.sRfc;
                sQuery = @"select top(1) idSubReferencia from tSubReferencia where idEstatusReferencia in(2,5,10,11)
                        and idTipoReferencia not in(39,40,41) and idAduana in((select idAduana from tProveedorAduana where idProveedor=(select idProveedor from tProveedor where rfc='" + sProvRFC + @"')))
                        and idAduana not in((Select idAduana from cAduana where aduana in('640')))
                        and idClienteContable=(select idcliente from tCliente where rfc='"+ sClien + @"')
                        and refOperativa like'%" + sSubReferencia + "%'";

            }
            catch
            {
                //Al no haber proveedor se hace consulta simple para obtener la referencia
                sQuery = @"select top(1) idSubReferencia from tSubReferencia where idEstatusReferencia in(2,5,10,11)
                        and idTipoReferencia not in(39,40,41) 
                        and idAduana not in((Select idAduana from cAduana where aduana in('640')))
                        and refOperativa='" + sSubReferencia + "'";
            }

            //Se instancia la clase
            Conexion objConexion = new Conexion();
            //Se ejecuta la consulta
            string[] sRespuesta = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            //Valida si se obtuvieron datos
            if (sRespuesta[0] == "1" && sRespuesta[1] != "")
                iIdSubReferenia = int.Parse(sRespuesta[1]);
        }
        catch (Exception ex)
        {
            iIdSubReferenia = 0;
        }
        return iIdSubReferenia;
    }

    /// <summary>
    /// Método para guardar los errores al guardar una factura
    /// </summary>
    /// <param name="objFacturaXML"></param>
    public void fn_CargarTablaLog(FacturaXML objFacturaXML)
    {
        try
        {

            //columnas de la tabla archivos
            string[] arrColumnasArchivo = new string[] { "nomXml", "nomPdf", "rutaXml", "rutaPdf", "rutaXml_S3", "rutaPdf_S3", "cadenaXml", "cadenaXml64", "cadenaPdf64", "sUuid" };
            //tabla para guardar las rutas de los archivos
            objFacturaXML.dt_ArchivosFactura = new DataTable();
            //inatancia clase utilerias
            Utilerias objUtilerias = new Utilerias();
            //se construye la tabla archivos
            objUtilerias.fn_GeneraDataTable(objFacturaXML.dt_ArchivosFactura, arrColumnasArchivo);

            //guardamos los registros de los archivos
            objFacturaXML.dt_ArchivosFactura.Rows.Add(objFacturaXML.sNomArchivoXml,
                                                      objFacturaXML.sNomArchivoPdf,
                                                      objFacturaXML.sCarpeta_S3 + objFacturaXML.sNomArchivoXml,
                                                      objFacturaXML.sCarpeta_S3 + objFacturaXML.sNomArchivoPdf,
                                                      objFacturaXML.sCadenaXml,
                                                      objFacturaXML.sCadenaXml64,objFacturaXML.sCadenaPdf64,
                                                      objFacturaXML.sUuid);
            objFacturaXML.iResultado = 1;

        }//fin try
        catch (Exception ex)
        {
            //error no esperado
            objFacturaXML.iResultado = 0;
            objFacturaXML.sMensaje = "Exception al cargar tabla log";
        }
    }

    /// <summary>
    /// Método para guardar en un log cuando la factura no se guarda correctamente
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <param name="sMensajeError"></param>
    public void fn_GuardarFacturaLog(FacturaXML objFacturaXML, string sMensajeError, string sRefAdministrativa, string sRefOperativa, string sIdReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();


        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarFacturaLog", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //se valida que tenga un valor la variable envio 
                if (objFacturaXML.sEnvioFactura == "" || objFacturaXML.sEnvioFactura == null)
                {
                    objFacturaXML.sEnvioFactura = "Web Service";
                }
                //Se pasan los parametros del SP
                objConexion.agregarParametroSPTabla("@tArchivosFactura", objFacturaXML.dt_ArchivosFactura);
                objConexion.agregarParametroSP("@sMensajeError", SqlDbType.VarChar, sMensajeError.ToString());
                objConexion.agregarParametroSP("@sEnvioFactura", SqlDbType.VarChar, objFacturaXML.sEnvioFactura.ToString());
                objConexion.agregarParametroSP("@idReferencia", SqlDbType.VarChar, "");
                objConexion.agregarParametroSP("@sReferenciaAdministrativa", SqlDbType.VarChar, "");
                objConexion.agregarParametroSP("@sReferenciaOperativa", SqlDbType.VarChar, "");
                objConexion.agregarParametroSP("@sNoFactura", SqlDbType.VarChar, objFacturaXML.sNoFactura.ToString());
                objConexion.agregarParametroSP("@sUuid", SqlDbType.VarChar, objFacturaXML.sUuid.ToString());
                objConexion.agregarParametroSP("@sFechaFactura", SqlDbType.VarChar, objFacturaXML.sFechaFactura.ToString());
                objConexion.agregarParametroSP("@sMonto", SqlDbType.VarChar, objFacturaXML.fMonto.ToString());
                objConexion.agregarParametroSP("@sPais", SqlDbType.VarChar, objFacturaXML.sPais.ToString());
                objConexion.agregarParametroSP("@sTipoPago", SqlDbType.VarChar, objFacturaXML.sFormaPago.ToString());
                objConexion.agregarParametroSP("@sMetodoPago", SqlDbType.VarChar, objFacturaXML.sMetodoDePago.ToString());
                objConexion.agregarParametroSP("@sRfcProveedor", SqlDbType.VarChar, objFacturaXML.cProveedor.sRfc.ToString());
                objConexion.agregarParametroSP("@sMoneda", SqlDbType.VarChar, objFacturaXML.sMoneda.ToString());
                objConexion.agregarParametroSP("@sRfcCliente", SqlDbType.VarChar, objFacturaXML.cCliente.sRfc.ToString());
                objConexion.agregarParametroSP("@sTipoFactura", SqlDbType.VarChar, objFacturaXML.iType.ToString());
                objConexion.agregarParametroSP("@sSolicitudTrans", SqlDbType.VarChar, "");
                objConexion.agregarParametroSP("@sCadenaPDF", SqlDbType.VarChar, "");
                objConexion.agregarParametroSP("@sCadenaXML", SqlDbType.VarChar, "");
                objConexion.agregarParametroSP("@sServicios", SqlDbType.VarChar, "");
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objFacturaXML.iResultado = 1;
                    objFacturaXML.sMensaje = "Log factura guardada con éxito";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objFacturaXML.iResultado = 0;
                    objFacturaXML.sMensaje = "Error al guardar log factura: " + sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objFacturaXML.iResultado = 0;
                objFacturaXML.sMensaje = "Excepción al guardar log: " + ex.Message.ToString();
            }
        }
    }

    /// <summary>
    /// Método para guardar la referencia y guias de la factura
    /// </summary>
    /// <param name="objFacturaXML"></param>
    private void fn_GuardarReferenciaGuia(FacturaXML objFacturaXML)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarReferenciaGuia", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@sNoReferencia", SqlDbType.VarChar, objFacturaXML.sNoReferencia);
                objConexion.agregarParametroSP("@sGuia", SqlDbType.VarChar, objFacturaXML.sGuia);
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                if (sResOut[0] == "1")
                {
                    //se valida si la respuesta devuelta
                    if (sResOut[1] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objFacturaXML.iResultado = 1;
                        objFacturaXML.sMensaje = "Referencia guias guardado éxito";
                    }
                    else if (sResOut[1] == "2")
                    {
                        //Se retorna el mensaje de éxito
                        objFacturaXML.iResultado = 0;
                        objFacturaXML.sMensaje = "Referencia se encuentra vacia";
                    }
                    else if (sResOut[1] == "3")
                    {
                        //Se retorna el mensaje de éxito
                        objFacturaXML.iResultado = 0;
                        objFacturaXML.sMensaje = "Guia se encuentra vacia";
                    }
                }
                else
                {
                    //Se retorna el mensaje de error
                    objFacturaXML.iResultado = 0;
                    objFacturaXML.sMensaje = "Error al guardar referencia guias: " + sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objFacturaXML.iResultado = 0;
                objFacturaXML.sMensaje = "Excepción al guardar referencia guias: " + ex.Message.ToString();
            }
        }
    }

    /// <summary>
    /// Método para enviar facturas a aconta
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <param name="sRutaArchivo"></param>
    /// <param name="sCorreo"></param>
    private void fn_EnviarFacturaAConta(FacturaXML objFacturaXML, string sRutaArchivo, string sCorreo)
    {
        try
        {
            //inicia clase de conexión
            Conexion objConexion = new Conexion();

            //valida que la factura se ligara a una referencia
            if (objFacturaXML.iIdSubReferencia > 0)
            {



                //inicia query
                string sQuery = "select refOperativa from tSubReferencia tsub where tsub.idSubReferencia = " + objFacturaXML.iIdSubReferencia + "";
                //consulta referencia operativa
                string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                //obtiene número referencia operativa
                string sNoReferenciaOperativa = "";
                if (sRes[0] == "1")
                {
                    //obtiene número referencia operativa
                    sNoReferenciaOperativa = sRes[1];

                    //se remplazan las / por doble (
                    sNoReferenciaOperativa = sNoReferenciaOperativa.Replace("/", "(");

                    //se pone el nombre de la referencia Operativa entre corchetes 
                    sNoReferenciaOperativa = "[" + sNoReferenciaOperativa + "]";

                    ///*se eliminan los datos que vengan despues de los corchetes */
                    ////se obtiene la posición del caracter
                    //int iPosicion = sNoReferenciaOperativa.LastIndexOf("[");

                    ////Se valida que la referencia contenga [ para concatenar la guia 
                    //if (iPosicion != -1)
                    //{ //contiene [

                    //    //se obtiene solo la cadena antes del ultimo [
                    //    sNoReferenciaOperativa = sNoReferenciaOperativa.Substring(0, iPosicion + 1);

                    //    /*se obtiene la guia House o Master */
                    //    //query para obtener 6 caracteres de la guia House o master

                    //    string sQueryGuia = " SELECT case when  noGuiaHouse != '' then " +
                    //                        " REPLICATE('0', 6 - LEN(RTRIM(convert(char(6),noGuiaHouse))))+ RTRIM(convert(char(6),noGuiaHouse)) " +
                    //                        " else  " +
                    //                        " REPLICATE('0', 6 - LEN(RTRIM(convert(char(6),noGuiaMaster))))+ RTRIM(convert(char(6),noGuiaMaster)) " +
                    //                        " end " +
                    //                        " FROM dbo.tGuia WHERE idGuia = (SELECT idGuia from dbo.tGuiaReferencia where idSubReferencia = " + objFacturaXML.iIdSubReferencia + ")";

                    //    //consulta Guia
                    //    sRes = objConexion.ejecutarConsultaRegistroSimple(sQueryGuia);
                    //    //se verifica que traiga resultado 
                    //    if (sRes[0] == "1")
                    //    {
                    //        //se concatenan 6 caracteres de la guia House o master
                    //        sNoReferenciaOperativa = sNoReferenciaOperativa + sRes[1];
                    //    }

                    //}

                    //parte la ruta del archivo
                    string[] aRutaRaiz = sRutaArchivo.Split('\\');
                    //obtiene ruta raiz
                    string sRutaRaiz = "";
                    for (int i = 0; i < aRutaRaiz.Count() - 1; i++)
                    {
                        sRutaRaiz += aRutaRaiz[i].ToString() + "\\";
                    }

                    //obtiene ruta xml
                    string sRutaXmlCopy = sRutaRaiz + sNoReferenciaOperativa + ".xml";
                    //obtiene ruta pdf 
                    string sRutaPdfCopy = sRutaRaiz + sNoReferenciaOperativa + ".pdf";
                    //obtien ruta del pdf
                    string sRutaXml = sRutaRaiz + objFacturaXML.sNomArchivoXml;
                    //obtien ruta del pdf
                    string sRutaPdf = sRutaRaiz + objFacturaXML.sNomArchivoPdf;
                    //crea copia del xml
                    System.IO.File.Copy(sRutaXml, sRutaXmlCopy);
                    //crea copia del ppdf
                    System.IO.File.Copy(sRutaPdf, sRutaPdfCopy);

                    //query aduana de la referencia
                    sQuery = "select idAduana from tSubReferencia where idSubReferencia = " + objFacturaXML.iIdSubReferencia + "";
                    //consulta aduana referencia
                    sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                    //obtiene idAduan de la referencia
                    int iIdAduanaReferencia = 0;
                    if (sRes[0] == "1")
                    {
                        try
                        {
                            iIdAduanaReferencia = int.Parse(sRes[1].ToString());
                        }
                        catch
                        {
                            iIdAduanaReferencia = 0;
                        }
                    }

                    sQuery = "";
                    //valida que la refrencia sea 640 para definir los correos a los que se enviaran las facturas
                    if (iIdAduanaReferencia == 100)
                    { //es aduana 640 = 100

                        //Se obtiene el rfc del cliente 
                        string[] arrCliente = objFacturaXML.sMensajeCliente.Split(':');
                        string sRFC = arrCliente[2].Trim();
                        //query para obtener si el cliente es cliente o solo comitente 
                        string sQuery1 = "select count(idComitente) from tComitente where rfc = '" + sRFC + "'";
                        //consulta aduana referencia
                        sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery1);

                        //verifica si es comitente o no 
                        if (sRes[1] != "0")
                        { //si es comitente
                          //obtiene correos de comitente
                            sQuery = " (select tio.correoNG as sCorreo " +
                                " from tOficinaAduana toa " +
                                " join tOficina tof on toa.idOficina = tof.idOficina " +
                                " join tInstanciaOficina tio on tio.idOficina = tof.idOficina " +
                                " where idAduana = " + iIdAduanaReferencia + " ) " +
                                " union " +
                                " (select correoElectronico as sCorreo " +
                                " from tUsuarios where idusuario  " +
                                " in (select idUsuario from tusuariocomitente where idusuariocomitente " +
                                " in (select idusuariocomitente from tUsuarioComitenteRol where idrol = 6)) and idEstatus in (1,4)) ";
                        }
                        else
                        {//no es comitente
                         //obtiene correos de cliente
                            sQuery = " (select tio.correoCliente as sCorreo " +
                                " from tOficinaAduana toa " +
                                " join tOficina tof on toa.idOficina = tof.idOficina " +
                                " join tInstanciaOficina tio on tio.idOficina = tof.idOficina " +
                                " where idAduana = " + iIdAduanaReferencia + " ) " +
                                " union " +
                                " (select correoElectronico as sCorreo " +
                                " from tUsuarios where idusuario  " +
                                " in (select idUsuario from tusuariocomitente where idusuariocomitente " +
                                " in (select idusuariocomitente from tUsuarioComitenteRol where idrol = 6)) and idEstatus in (1,4)) ";

                        }

                    }
                    else
                    { //se envia solo a tesoreria 

                        sQuery = " select correoElectronico as sCorreo " +
                        " from tUsuarios where idusuario " +
                        " in (select idUsuario from tusuariocomitente where idusuariocomitente " +
                        " in (select idusuariocomitente from tUsuarioComitenteRol where idrol = 6)) and idEstatus in (1,4)";

                    }

                    //string para pasar correos
                    string sDestinos = "";
                    //inicia lista de correos
                    List<string> lCorreo = new List<string>();
                    //consulta correos
                    lCorreo = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
                    //valida que se consultaran correos con éxito
                    if (lCorreo[0] == "1")
                    {
                        for (int i = 0; i < lCorreo.Count(); i++)
                        {
                            if (i > 0)
                            {
                                sDestinos += lCorreo[i].ToString() + ";";
                            }
                        }
                    }

                    //valida que se consultaran correos
                    if (sDestinos.Length > 0)
                    {
                        sDestinos = sDestinos.Substring(0, sDestinos.Length - 1);


                        //inicia objeto para enviar correos
                        Email objEmail = new Email("Factura Correo");
                        //inicia tipo de correo y prioridad
                        objEmail.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.High);
                        //agrega destino
                        objEmail._AddTo(sDestinos);
                        //agrega cuerpo correo
                        objEmail._AddBody("");
                        //agrega adjunto xml
                        objEmail._AddAttachment(sRutaXmlCopy);
                        //agrega adjunto pdf
                        objEmail._AddAttachment(sRutaPdfCopy);
                        //envia email
                        objEmail.sendMail();


                        //se agrega un 1 en iEnviadoAconta
                        string sQueryEnviadoAconta = "update tFactura set iEnviadoAconta = 1 where noFactura = '" + objFacturaXML.sNoFactura + "'";
                        //consulta referencia operativa
                        string sResEnviadoAconta = objConexion.ejecutarComando(sQueryEnviadoAconta);
                    }
                    else
                    {
                        string sQueryEnviadoAconta2 = "update tFactura set iEnviadoAconta = 0 where noFactura = '" + objFacturaXML.sNoFactura + "'";
                        //consulta referencia operativa
                        string sResEnviadoAconta2 = objConexion.ejecutarComando(sQueryEnviadoAconta2);
                    }

                    //Elimina xml copiado
                    System.IO.File.Delete(sRutaXmlCopy);
                    //Elimina pdf copiado
                    System.IO.File.Delete(sRutaPdfCopy);
                }
            }
            else
            {

                try
                {

                    //se agrega un 1 en iEnviadoAconta
                    string sQueryEnviadoAconta1 = "update tFactura set iEnviadoAconta = 0 where noFactura = '" + objFacturaXML.sNoFactura + "'";
                    //consulta referencia operativa
                    string sResEnviadoAconta1 = objConexion.ejecutarComando(sQueryEnviadoAconta1);
                }
                catch (Exception ex)
                {

                }

            }

        }
        catch (Exception ex)
        {

        }
    }


    /// <summary>
    /// Metodo que valida el estatus en el que se encuentra una subreferecia 
    /// </summary>
    /// <param name="iIdSubReferencia"></param>
    /// <returns></returns>
    public bool fn_ValidarEstatusReferencia(int iIdSubReferencia)
    {
        //Consulta para validar el estatus de la referencia
        string sQuery = "SELECT CASE WHEN ((SELECT DISTINCT tsubr.idEstatusReferencia FROM tSubReferencia tsubr WHERE tsubr.idSubReferencia=" + iIdSubReferencia + ") IN (3,4,6,10,12)) " +
                        "THEN '0' " + //No se asigna la referencia a la factura por que el estatus de la referencia no lo permite
                        "ELSE '1' " + //Se puede asignar la referencia
                        "END";
        //Se instancia la clase conexion
        Conexion objConexion = new Conexion();
        //Se ejecuta la consulta 
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna un resultado validando lo recibido por la consulta
        //Si la condicion se cumple retorna true= se asigna, si no, retorna false= no se asigna
        return sRes[1].Equals("1") ? true : false;
    }

    #region VALIDAR NOMBRE ARCHIVO FACTURA
    /// <summary>
    /// Verificar y ajusta el nombre del archivo pdf para asegurar que no exista otro pdf con el mismo nombre.
    /// </summary>
    /// <param name="oFactura">Archivo de Factura para reasignar el nombre del pdf.</param>
    /// <param name="sRutaUbicacion">Ruta donde se encuentra el archivo.</param>
    public void fn_ValidarNombreArchivoPdf(ArchivoFactura oFactura, string sRutaUbicacion)
    {
        // Se instancia la clase Conexión.
        Conexion objConexion = new Conexion();

        // Consulta para verificar si ya existe el nombre del archivo registrado.
        oFactura.sCarpeta = String.IsNullOrEmpty(oFactura.sCarpeta) ? "" : oFactura.sCarpeta;
        string sQuery = "select COUNT(1) from tArchivosFactura ta " +
                        " where nomPDF ='" + oFactura.sCarpeta.Trim() + ".pdf'";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

        // Si la respuesta es mayor a 0 se ajusta el nombre con un consecutivo del número de facturas cargada al sistema.
        if (sRes[1] != "0")
        {
            // Se obtiene numero de archivos de factura actual en el sistema.
            sQuery = "select COUNT(1) from tArchivosFactura";
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // Se asigna el nuevo nombre del archivo.
            File.Move(sRutaUbicacion + "\\" + oFactura.sNomArchivoPdf, sRutaUbicacion + "\\" + oFactura.sCarpeta + sRes[1] + ".pdf");
            oFactura.sNomArchivoPdf = oFactura.sCarpeta + sRes[1] + ".pdf";
        }
    }

    /// <summary>
    /// Verificar y ajusta el nombre del archivo xml para asegurar que no exista otro pdf con el mismo nombre.
    /// </summary>
    /// <param name="oFactura">Archivo de Factura para reasignar el nombre.</param>
    /// <param name="sRutaUbicacion">Ruta donde se encuentra el archivo.</param>
    public void fn_ValidarNombreArchivoXML(ArchivoFactura oFactura, string sRutaUbicacion)
    {
        // Se instancia la clase Conexión.
        Conexion objConexion = new Conexion();

        // Consulta para verificar si ya existe el nombre del archivo registrado.
        oFactura.sCarpeta = String.IsNullOrEmpty(oFactura.sCarpeta) ? "" : oFactura.sCarpeta;
        string sQuery = "select COUNT(1) from tArchivosFactura ta " +
                        " where nomXML ='" + oFactura.sCarpeta.Trim() + ".xml'";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

        // Si la respuesta es mayor a 0 se ajusta el nombre con un consecutivo del número de facturas cargada al sistema.
        if (sRes[1] != "0")
        {
            // se obtiene numero de archivos de factura
            sQuery = "select COUNT(1) from tArchivosFactura";
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // se asigna el nombre del archivo
            File.Move(sRutaUbicacion + "\\" + oFactura.sNomArchivoXml, sRutaUbicacion + "\\" + oFactura.sCarpeta + sRes[1] + ".xml");
            oFactura.sNomArchivoXml = oFactura.sCarpeta + sRes[1] + ".xml";
            oFactura.sRutaXml = sRutaUbicacion + "\\" + oFactura.sNomArchivoXml;
        }
    }
    #endregion

    #region CONVERTIR PDF Y XML A BASE 64
    /// <summary>
    /// Permite convertir el archvo xml y el pdf de las facturas cargadas a base 64 para ser almacenados en base de datos.
    /// </summary>
    /// <param name="oFacturaXML"></param>
    /// <param name="oArchivoFactura"></param>
    public void fn_ConvertirPdfXMLBase64(FacturaXML oFacturaXML, ArchivoFactura oArchivoFactura)
    {
        string sRutaXML = "";
        string sRutaPDF = "";
        string sArchivoXML = "";
        string sArchivoPDF = "";
        try
        {
            sRutaXML = sRutaPDF = oArchivoFactura.sRutaXml;
            sRutaPDF = sRutaPDF = oArchivoFactura.sRutaXml.Replace(".xml", ".pdf");

            byte[] aArchivo = null;
            using (FileStream oArchivo = new FileStream(sRutaXML, FileMode.Open, FileAccess.Read))
            {
                aArchivo = System.IO.File.ReadAllBytes(sRutaXML);
                oArchivo.Read(aArchivo, 0, Convert.ToInt32(aArchivo.Length));
                oArchivo.Close();
            }
            sArchivoXML = Convert.ToBase64String(aArchivo);

            aArchivo = null;
            using (FileStream oArchivo = new FileStream(sRutaPDF, FileMode.Open, FileAccess.Read))
            {
                aArchivo = System.IO.File.ReadAllBytes(sRutaPDF);
                oArchivo.Read(aArchivo, 0, Convert.ToInt32(aArchivo.Length));
                oArchivo.Close();
            }
            sArchivoPDF = Convert.ToBase64String(aArchivo);
        }
        catch (Exception)
        {

            throw;
        }
        oFacturaXML.sCadenaXml64 = sArchivoXML;
        oFacturaXML.sCadenaPdf64 = sArchivoPDF;
    }

    /// <summary>
    /// Método para generar archivos XML y PDF de Factura desde base 64 y cadema de XML guardados en Base de datos.
    /// Este método es para apoyo a casos especiales y no tiene relación a un flujo actual en el sistema.
    /// </summary>
    /// <param name="iIdFactura"></param>
    /// <param name="oArchivoFactura"></param>
    /// <param name="bGuardarFTP"></param>
    public Resultado fn_GuardarArhivosBase64()
    {
        string sIdFacturas = "";
        bool bGuardarFTP = false;
        bool bObtenerArchivoXML = true;
        Resultado oResultado = new Resultado();
        sIdFacturas = @"1";
        List<ArchivoFactura> lstArchivosFactura = new List<ArchivoFactura>();

        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Atributos
        string[] aAtributos = { "sNomArchivoXml", "sNomArchivoPdf", "sRutaXml", "sRutaProyecto", "sCadenaXml64", "sCadenaPdf64", "sFolioFactura", "sCadenaXml" };
        //sQuery 
        string sQuery = @"select nomXML as sNomArchivoXml, nomPDF as sNomArchivoPdf, 
                            rutaXML as sRutaXml, rutaPDF as sRutaProyecto, 
                            cadenaXML64 as sCadenaXml64, cadenaPDF64 as sCadenaPdf64,
                            LTRIM(RTRIM(serie)) + LTRIM(RTRIM(noFactura))  as sFolioFactura, cadenaXML as sCadenaXml
                            from tFactura tf
                            inner join tArchivosFactura taf on tf.idFactura = taf.idFactura
                            where tf.idFactura in(" + sIdFacturas + ")";

        objConexion.ejecutaRecuperaObjetoLista<ArchivoFactura>(sQuery, aAtributos, lstArchivosFactura);

        string sRutaArchivos = "";
        string sRutaProyecto = "";
        try
        {
            foreach (ArchivoFactura oArchivoFactura in lstArchivosFactura)
            {
                sRutaArchivos = oArchivoFactura.sRutaProyecto.Replace(oArchivoFactura.sNomArchivoPdf, "");
                sRutaProyecto = HttpContext.Current.Server.MapPath("..\\Documentos\\Facturas");
                sRutaArchivos = sRutaProyecto + "\\" + sRutaArchivos;
                oArchivoFactura.sRutaProyecto = sRutaProyecto + oArchivoFactura.sRutaProyecto;
                oArchivoFactura.sRutaXml = sRutaProyecto + oArchivoFactura.sRutaXml;

                if (!bObtenerArchivoXML)
                {
                    // Crea archivo pdf.
                    // Verifica si existe la carpeta.
                    if (!Directory.Exists(sRutaArchivos))
                        Directory.CreateDirectory(sRutaArchivos);

                    // Verifica si existe el archivo.
                    if (File.Exists(oArchivoFactura.sRutaProyecto))
                        // Elimina el archivo.
                        File.Delete(oArchivoFactura.sRutaProyecto);

                    // Crea archivo PDF vacío.
                    using (MemoryStream myMemoryStream = new MemoryStream())
                    {
                        Document myDocument = new Document();
                        PdfWriter myPDFWriter = PdfWriter.GetInstance(myDocument, myMemoryStream);
                        myDocument.Open();
                        myDocument.Add(new Paragraph("Archivo PDF"));
                        myDocument.Close();
                        byte[] content = myMemoryStream.ToArray();
                        // Genenrar el pdf.
                        using (FileStream fs = File.Create(oArchivoFactura.sRutaProyecto))
                        {
                            fs.Write(content, 0, (int)content.Length);
                        }
                    }
                    // Convertir Base 64 de PDF a arreglo de bytes.
                    byte[] aPDF = Convert.FromBase64String(oArchivoFactura.sCadenaPdf64);
                    // Se guarda el archivo
                    System.IO.File.WriteAllBytes(oArchivoFactura.sRutaProyecto, aPDF);

                    // En caso de contar con el la cadena xml.
                    if (!String.IsNullOrEmpty(oArchivoFactura.sCadenaXml64) && !String.IsNullOrWhiteSpace(oArchivoFactura.sCadenaXml64))
                    {
                        // Crear el archivo xml.
                        // Verifica si existe la carpeta.
                        if (!Directory.Exists(sRutaArchivos))
                            Directory.CreateDirectory(sRutaArchivos);

                        // Verifica si existe el archivo.
                        if (File.Exists(oArchivoFactura.sRutaXml))
                            //Se elimina el archivo
                            File.Delete(oArchivoFactura.sRutaXml);
                        // Crear el archivo XML vacío.
                        XDocument doc = new XDocument(new XDeclaration("1.0", "utf-16", "yes"),
                                                      new XElement("RootNode",
                                                                    new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                                                    new XAttribute(XNamespace.Xmlns + "xsd", "http://www.w3.org/2001/XMLSchema"),
                                                                    new XAttribute("Name", "X_SoftwareUpdate"),
                                                                    new XAttribute("LocaleId", "1033")));

                        doc.Save(oArchivoFactura.sRutaXml);
                        // Convertir Base 64 de XML a arreglo de bytes.
                        byte[] aXML = Convert.FromBase64String(oArchivoFactura.sCadenaXml64);

                        // Guarda el archivo.
                        System.IO.File.WriteAllBytes(oArchivoFactura.sRutaXml, aXML);
                    }
                }
                else
                {
                    // string sRutaTxt = oArchivoFactura.sRutaXml.Replace(".xml", ".txt");
                    string sRutaTxt = sRutaArchivos + oArchivoFactura.sFolioFactura + ".txt";
                    string sRutaXML = sRutaArchivos + oArchivoFactura.sFolioFactura + ".xml";

                    // Verifica si existe la carpeta.
                    if (!Directory.Exists(sRutaArchivos))
                        Directory.CreateDirectory(sRutaArchivos);

                    // Verificar si existe archivo.
                    if (System.IO.File.Exists(oArchivoFactura.sRutaXml))
                        // Eliminar archivo para remplazarlo.
                        System.IO.File.Delete(oArchivoFactura.sRutaXml);
                    // Verificar si existe archivo.
                    if (System.IO.File.Exists(sRutaTxt))
                        // Eliminar archivo para remplazarlo.
                        System.IO.File.Delete(sRutaTxt);

                    // Crear archivo txt.
                    System.IO.StreamWriter escritor = new System.IO.StreamWriter(sRutaTxt);
                    escritor.WriteLine(oArchivoFactura.sCadenaXml);
                    // Cerrar las escritura del archivo.
                    escritor.Close();
                    escritor.Dispose();

                    File.Move(sRutaTxt, sRutaXML);

                    oArchivoFactura.sRutaXml = sRutaXML;
                }

                if (bGuardarFTP)
                {
                    //Instancia para manjar archivo pdf
                    ArchivoFactura objArchivoFactura = new ArchivoFactura();

                    //Valida si hay cadena xml
                    if (!String.IsNullOrEmpty(oArchivoFactura.sCadenaXml64) && !String.IsNullOrWhiteSpace(oArchivoFactura.sCadenaXml64))
                    {
                        objArchivoFactura.sCarpeta = oArchivoFactura.sNomArchivoPdf.Replace(".pdf", "");
                        objArchivoFactura.sRutaProyecto = sRutaArchivos.Replace(sCarpeta + "\\", "");
                        objArchivoFactura.sRutaXml = oArchivoFactura.sRutaXml;
                        objArchivoFactura.sNomArchivoXml = oArchivoFactura.sNomArchivoXml;
                        objArchivoFactura.sNomArchivoPdf = oArchivoFactura.sNomArchivoPdf;

                    }
                    else
                    {
                        objArchivoFactura.sCarpeta = oArchivoFactura.sNomArchivoPdf.Replace(".pdf", "");
                        objArchivoFactura.sRutaProyecto = sRutaArchivos.Replace(sCarpeta + "\\", "");
                        objArchivoFactura.sNomArchivoPdf = oArchivoFactura.sNomArchivoPdf;
                    }

                    //instancia clase para mover archivos a direccion ftp
                    ServicioFtp objServicioFtp = new ServicioFtp("transferenciaArchivo");
                    //obtine configuración del servidor ftp
                    objServicioFtp.fn_ObtenerServidorFtp(objServicioFtp);
                    //transfiere archivo a la dirección ftp configurada fn_MoverArchivoAFtp(ServicioFtp objServicioFtp, ArchivoFactura objArchivoFactura, string rutaProyecto)
                    objServicioFtp.fn_MoverArchivoAFtp(objServicioFtp, objArchivoFactura, sRutaArchivos);

                    //se elimina la carpeta de facturas del servidor aplicativo
                    if (System.IO.Directory.Exists(sRutaArchivos))
                        System.IO.Directory.Delete(sRutaArchivos, true);
                }
            }
            oResultado.iResultado = 1;
            oResultado.sMensaje = "Facturas generadas correctamente";
            oResultado.sRuta = sRutaArchivos;
        }
        catch (Exception ex)
        {
            oResultado.iResultado = 0;
            oResultado.sMensaje = ex.Message;
            oResultado.sRuta = sRutaArchivos;
        }
        return oResultado;
    }
    #endregion

    #region GURADRA ARCHIVO FACTURA
    /// <summary>
    /// Método para guardar la informaciónd e la factura en base de datos
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <param name="objArchivoFactura"></param>
    /// <param name="iIdFactura"></param>
    /// <param name="iIdUsuario"></param>
    /// <param name="iTipo"></param>
    public void fn_GuardarArchivoFactura(FacturaXML objFacturaXML, ArchivoFactura objArchivoFactura, int iIdFactura, bool bTieneXML)
    {
        objFacturaXML.sCarpetaCont = objArchivoFactura.sCarpetaCont;
        objFacturaXML.sCarpeta = objArchivoFactura.sCarpeta;
        objFacturaXML.sNomArchivoXml = objArchivoFactura.sNomArchivoXml;
        objFacturaXML.sNomArchivoPdf = objArchivoFactura.sNomArchivoPdf;

        string sRutaXML = "";
        string sRutaPDF = "";
        string sArchivoXML = "";
        string sArchivoPDF = "";

        //string sRutaProyecto = HttpContext.Current.Server.MapPath("~//Documentos//Factura//");
        //sRutaPDF = sRutaProyecto + objFacturaXML.sCarpeta + "\\" + objFacturaXML.sNomArchivoPdf;
        //sRutaXML = sRutaProyecto + objFacturaXML.sCarpeta + "\\" + objFacturaXML.sNomArchivoXml;

        sRutaPDF = objArchivoFactura.sRutaPdf;
        sRutaXML = objArchivoFactura.sRutaXml;

        byte[] aArchivo = null;
        if (bTieneXML)
        {
            using (FileStream oArchivo = new FileStream(sRutaXML, FileMode.Open, FileAccess.Read))
            {
                aArchivo = System.IO.File.ReadAllBytes(sRutaXML);
                oArchivo.Read(aArchivo, 0, Convert.ToInt32(aArchivo.Length));
                oArchivo.Close();
            }
            sArchivoXML = Convert.ToBase64String(aArchivo);


            //instancia documento
            XmlDocument xDoc = new XmlDocument();
            //carga el xml
            xDoc.Load(sRutaXML);
            objFacturaXML.sCadenaXml = xDoc.InnerXml;
        }
        aArchivo = null;
        using (FileStream oArchivo = new FileStream(sRutaPDF, FileMode.Open, FileAccess.Read))
        {
            aArchivo = System.IO.File.ReadAllBytes(sRutaPDF);
            oArchivo.Read(aArchivo, 0, Convert.ToInt32(aArchivo.Length));
            oArchivo.Close();
        }
        sArchivoPDF = Convert.ToBase64String(aArchivo);

        objFacturaXML.sCadenaXml64 = sArchivoXML;
        objFacturaXML.sCadenaPdf64 = sArchivoPDF;

        // Se instancia la clase conexión.
        Conexion objConexion = new Conexion();

        string sQuery = "";
        if (bTieneXML)
        {
            // Insert de Archivo de Factura.
            sQuery = @"insert into tArchivosFactura (nomXML,nomPDF,
                                rutaXML,rutaPDF,
                                cadenaXML,idFactura,
                                cadenaXML64,cadenaPDF64)" +
            " values ('" + objFacturaXML.sNomArchivoXml + "','" + objFacturaXML.sNomArchivoPdf + "'," +
            "'" + objFacturaXML.sCarpeta + "\\" + objFacturaXML.sNomArchivoXml + "'," +
            "'" + objFacturaXML.sCarpeta + "\\" + objFacturaXML.sNomArchivoPdf + "'," +
            "'" + objFacturaXML.sCadenaXml + "'," + iIdFactura + "," +
            "'" + objFacturaXML.sCadenaXml64 + "','" + objFacturaXML.sCadenaPdf64 + "')";
        }
        else
        {
            // Insert de Archivo de Factura.
            sQuery = @"insert into tArchivosFactura (nomXML,nomPDF,
                                rutaXML,rutaPDF,
                                cadenaXML,idFactura,
                                cadenaXML64,cadenaPDF64)" +
            " values (null,'" + objFacturaXML.sNomArchivoPdf + "'," +
            "null,'" + objFacturaXML.sCarpeta + "\\" + objFacturaXML.sNomArchivoPdf + "'," +
            "null," + iIdFactura + "," +
            "null,'" + objFacturaXML.sCadenaPdf64 + "')";
        }
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[0] == "1")
        {
            objFacturaXML.iResultado = 1;
        }
        else {
            objFacturaXML.iResultado = 0;
        }
    }
    #endregion
    /// <summary>
    /// Método que valida que el CFDI de la factura corresponda a la version 4.0
    /// </summary>
    /// <param name="objFacturaXML"></param>
    public void fn_ValidaCFDIFactura(FacturaXML objFacturaXML)
    {
        try
        {

            //valida CFDI 4.0 de la factura
            if (objFacturaXML.sVersionCFDI == "4.0")
            {
                //CFDI correcto
                objFacturaXML.iResultado = 1;
            }
            else if (objFacturaXML.sVersionCFDI == "3.3")
            {//se revisa que la fecha sea menor que 31 de marzo de 2023 para ser aceptada
                DateTime dFechaFactura;
                DateTime dFechaLimite;
                string sFechaLimite = "2023-03-31";

                DateTime.TryParse(sFechaLimite, out dFechaLimite);
                DateTime.TryParse(objFacturaXML.sFechaf, out dFechaFactura);

                //Se valida que la fecha factura sea menor que la fecha limite
                if (dFechaFactura <= dFechaLimite)
                {
                    //CFDI y fecha correcta
                    objFacturaXML.iResultado = 1;
                }
                else
                {
                    //la factura aún no se ha guardado
                    objFacturaXML.iResultado = 0;
                    objFacturaXML.sMensaje = "La factura: " + objFacturaXML.sUuid + " contiene CFDI versión " + objFacturaXML.sVersionCFDI + " con fecha de emisión posterior al 31-03-2023";
                }
            }
            else
            {  //la factura aún no se ha guardado
                objFacturaXML.iResultado = 0;
                objFacturaXML.sMensaje = "La factura: " + objFacturaXML.sUuid + " contiene CFDI versión " + objFacturaXML.sVersionCFDI;
            }
        }
        catch (Exception ex)
        {
            //ocurrió una excepcion al validar si la factura existe
            objFacturaXML.iResultado = 0;
            objFacturaXML.sMensaje = "Excepción al validar CFDI de la factura: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para validar que el cliente de la factura sea especificamente el seleccionado en la poliza contable para facturas caja chica
    /// </summary>
    /// <param name="objFacturaXML"></param>
    public void fn_ValidaClienteFacturaCCH(FacturaXML objFacturaXML)
    {
        try
        {
            //Se asigna valor de cliente factura
            string sRfcClienteFactura = objFacturaXML.cCliente.sRfc;
            //valida que el cliente de la factura no sea nulo
            sRfcClienteFactura = sRfcClienteFactura != null ? sRfcClienteFactura : "";

            //instancia conexión
            Conexion objConexion = new Conexion();
            //inicia consulta cliente
            string sQuery = "";

            //se obtiene el cliente solo con el nombre 
            sQuery = @"select idComitente from tComitente where rfc= '" + sRfcClienteFactura + "'";

            //obtiene cliente
            string sCliente = objConexion.ejecutarConsultaRegistroSimple(sQuery)[1];

            //valida que el cliente de la factura sea de los clientes definidos
            if (sCliente == objFacturaXML.iIdComitenteFCCH.ToString())
            {
                //cliente de la factura
                objFacturaXML.sMensaje = "Cliente correcto para factura";
                //el cliente es valido
                objFacturaXML.iResultado = 1;

            }
            else
            {
                //el cliente de la factura no existe en el sistema
                objFacturaXML.iResultado = 0;
                objFacturaXML.sMensaje = "El cliente: " + objFacturaXML.cCliente.sNomCliente + ", no corresponde al de la Póliza Contable.";
            }
        }
        catch (Exception ex)
        {
            //ocurrió una excepción no controlada al validar el cliente
            objFacturaXML.iResultado = 0;
            objFacturaXML.sMensaje = "Excepción al validar cliente: " + ex.Message.ToString();
        }
    }


    /// <summary>
    /// Método para validar que el cliente de la factura sea especificamente de los requeridos para facturas costo general
    /// </summary>
    /// <param name="objFacturaXML"></param>
    public void fn_ValidaClienteFacturaCG(FacturaXML objFacturaXML)
    {
        try
        {
            //Se asigna valor de cliente factura
            string sRfcClienteFactura = objFacturaXML.cCliente.sRfc;
            //valida que el cliente de la factura no sea nulo
            sRfcClienteFactura = sRfcClienteFactura != null ? sRfcClienteFactura : "";

            //instancia conexión
            Conexion objConexion = new Conexion();
            //inicia consulta cliente
            string sQuery = "";

            //se obtiene el cliente solo con el nombre 
            sQuery = @" DECLARE @tclienteFTemp TABLE(idLogFacturaTmp INT IDENTITY, rfc varchar(max));
                        insert into @tclienteFTemp (rfc)
                        select rfc from tcliente where rfc in 
                        ('CAN921222BXA', --CORPORACION ADUANERA NORIEGA SC
                        'NIN990809G63',  --NAD INTERNATIONAL SA DE CV
                        'NCU170922HQ0',  --NG CUSTOMS SC
                        'NGL0712111M2')  --NAD GLOBAL SA DE CV

                        select count(*) from @tclienteFTemp where rfc = '" + sRfcClienteFactura + "'";

            //obtiene cliente
            string sCliente = objConexion.ejecutarConsultaRegistroSimple(sQuery)[1];

            //valida que el cliente de la factura sea de los clientes definidos
            if (sCliente != "0")
            {
                //cliente de la factura
                objFacturaXML.sMensaje = "Cliente correcto para facturas costo general";
                //el cliente es valido
                objFacturaXML.iResultado = 1;

            }
            else
            {
                //el cliente de la factura no existe en el sistema
                objFacturaXML.iResultado = 0;
                objFacturaXML.sMensaje = "El cliente: " + objFacturaXML.cCliente.sNomCliente + ", no está configurado para facturas Costo General.";
            }
        }
        catch (Exception ex)
        {
            //ocurrió una excepción no controlada al validar el cliente
            objFacturaXML.iResultado = 0;
            objFacturaXML.sMensaje = "Excepción al validar cliente: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método que guarda las facturas Costo General original en base de datos
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <param name="iIdUsuario"></param>
    /// <returns></returns>
    public void fn_GuardarFacturaXmlOriginalCG(FacturaXML objFacturaXML, int iIdUsuario)
    {

        try
        {
            //Se asignan valores 
            string sNombrePDFFCG = objFacturaXML.sNomArchivoPdf;
            string sNombreXMLFCG = objFacturaXML.sNomArchivoXml;
            string sRFCProveedor = objFacturaXML.cProveedor.sRfc;
            string rutaXML_S3 = objFacturaXML.sCarpeta_S3 + objFacturaXML.sNomArchivoXml;
            string rutaPDF_S3 = objFacturaXML.sCarpeta_S3 + objFacturaXML.sNomArchivoPdf;

            //instancia conexión
            Conexion objConexion = new Conexion();
            //inicia consulta 
            string sQuery = "";

            //se obtiene el cliente solo con el nombre 
            sQuery = @" declare @iIdProveedor int, @idArchivofactura int;
                        set @iIdProveedor = (select idProveedor from tProveedor where rfc='" + sRFCProveedor + "') " +

                       " insert into tArchivoFacturaCG (nomXML,nomPDF,idProveedor,rutaXML_S3,rutaPDF_S3) " +
                       " values('" + sNombreXMLFCG + "','" + sNombrePDFFCG + "',@iIdProveedor,'" + rutaXML_S3 + "','" + rutaPDF_S3 + "') " +
                      @" set @idArchivofactura = SCOPE_IDENTITY()
                        select idArchivoFCG from tArchivoFacturaCG where idArchivoFCG=@idArchivofactura";

            //obtiene 
            string sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery)[1];

            //valida que el se inserto un registro
            if (sRes != "")
            {
                //Se retorna el mensaje de éxito
                objFacturaXML.iResultadoInsertFactura = 1;
                objFacturaXML.iResultado = 1;
                objFacturaXML.sMensaje = "Archivos de Factura guardados con éxito";
                objFacturaXML.sIdFactura = sRes;
            }
            else
            {
                //Se retorna el mensaje de error
                objFacturaXML.iResultadoInsertFactura = 0;
                objFacturaXML.iResultado = 0;
                objFacturaXML.sMensaje = "Error al guardar los Archivos de factura ";
                objFacturaXML.sIdFactura = sRes;
            }
        }
        catch (Exception ex)
        {
            objFacturaXML.iResultado = 0;
            //return ex.Message.ToString();
            //ocurrió una excepción no controlada al validar el cliente
            objFacturaXML.iResultado = 0;
            objFacturaXML.sMensaje = "Excepción al cargar factura: " + ex.Message.ToString();
        }
    }

    #region VALIDAR NOMBRE ARCHIVO FACTURA COSTO GENERAL ORIGINAL
    /// <summary>
    /// Verificar y ajusta el nombre del archivo pdf para asegurar que no exista otro pdf con el mismo nombre.
    /// </summary>
    /// <param name="oFactura">Archivo de Factura para reasignar el nombre del pdf.</param>
    /// <param name="sRutaUbicacion">Ruta donde se encuentra el archivo.</param>
    public void fn_ValidarNombreArchivoPdfFCGO(ArchivoFactura oFactura, string sRutaUbicacion)
    {
        // Se instancia la clase Conexión.
        Conexion objConexion = new Conexion();

        // Consulta para verificar si ya existe el nombre del archivo registrado.
        oFactura.sCarpeta = String.IsNullOrEmpty(oFactura.sCarpeta) ? "" : oFactura.sCarpeta;
        string sQuery = "select COUNT(1) from tArchivoFacturaCG ta " +
                        " where nomPDF ='" + oFactura.sCarpeta.Trim() + ".pdf'";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

        // Si la respuesta es mayor a 0 se ajusta el nombre con un consecutivo del número de facturas cargada al sistema.
        if (sRes[1] != "0")
        {
            // Se obtiene numero de archivos de factura actual en el sistema.
            sQuery = "select COUNT(1) from tArchivoFacturaCG";
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // Se asigna el nuevo nombre del archivo.
            File.Move(sRutaUbicacion + "\\" + oFactura.sNomArchivoPdf, sRutaUbicacion + "\\" + oFactura.sCarpeta + sRes[1] + ".pdf");
            oFactura.sNomArchivoPdf = oFactura.sCarpeta + sRes[1] + ".pdf";
        }
    }

    /// <summary>
    /// Verificar y ajusta el nombre del archivo xml para asegurar que no exista otro pdf con el mismo nombre.
    /// </summary>
    /// <param name="oFactura">Archivo de Factura para reasignar el nombre.</param>
    /// <param name="sRutaUbicacion">Ruta donde se encuentra el archivo.</param>
    public void fn_ValidarNombreArchivoXMLFCGO(ArchivoFactura oFactura, string sRutaUbicacion)
    {
        // Se instancia la clase Conexión.
        Conexion objConexion = new Conexion();

        // Consulta para verificar si ya existe el nombre del archivo registrado.
        oFactura.sCarpeta = String.IsNullOrEmpty(oFactura.sCarpeta) ? "" : oFactura.sCarpeta;
        string sQuery = "select COUNT(1) from tArchivoFacturaCG ta " +
                        " where nomXML ='" + oFactura.sCarpeta.Trim() + ".xml'";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

        // Si la respuesta es mayor a 0 se ajusta el nombre con un consecutivo del número de facturas cargada al sistema.
        if (sRes[1] != "0")
        {
            // se obtiene numero de archivos de factura
            sQuery = "select COUNT(1) from tArchivoFacturaCG";
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // se asigna el nombre del archivo
            File.Move(sRutaUbicacion + "\\" + oFactura.sNomArchivoXml, sRutaUbicacion + "\\" + oFactura.sCarpeta + sRes[1] + ".xml");
            oFactura.sNomArchivoXml = oFactura.sCarpeta + sRes[1] + ".xml";
            oFactura.sRutaXml = sRutaUbicacion + "\\" + oFactura.sNomArchivoXml;
        }
    }
    #endregion

    /// <summary>
    /// Método para relacionar archivos factura original y factura guardada costo general manual
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <param name="iIdUsuario"></param>
    /// <returns></returns>
    public void fn_AsociarFacturaArchivosFactura(FacturaXML objFacturaXML)
    {

        try
        {
            int iIdFacturaManual = objFacturaXML.iIdFactura;
            int iIdArchivosFactura = int.Parse(objFacturaXML.sIdFactura);
            string sUUID = objFacturaXML.sUuid;

            //instancia conexión
            Conexion objConexion = new Conexion();
            //inicia consulta cliente
            string sQuery = "";

            //se obtiene el cliente solo con el nombre 
            sQuery = @" update tfactura set UUID='" + sUUID + "' where idFactura=" + iIdFacturaManual +
                      " update tArchivoFacturaCG set idFactura=" + iIdFacturaManual + " where idArchivoFCG=" + iIdArchivosFactura;

            //consulta referencia operativa
            string sRes = objConexion.ejecutarComando(sQuery);

            //valida que el se inserto un registro
            if (sRes == "1")
            {
                //Se retorna el mensaje de éxito
                objFacturaXML.iResultado = 1;
            }
            else
            {
                //Se retorna el mensaje de error
                objFacturaXML.iResultado = 0;
                objFacturaXML.sMensaje = "Error al relacionar factura con archivos ";
            }
        }
        catch (Exception ex)
        {
            objFacturaXML.iResultado = 0;
            objFacturaXML.sMensaje = "Excepción al relacionar factura con archivos: " + ex.Message.ToString();
        }
    }
}