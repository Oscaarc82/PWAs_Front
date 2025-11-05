using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml;

/// <summary>
/// Descripción breve de ArchivosXML
/// </summary>
public class ArchivoXML
{
    public string sRutaProyecto { get; set; }
    public string sCarpeta { get; set; }
    public string sCarpetaCont { get; set; }
    public string sRutaXml { get; set; }
    public string sNomArchivoXml { get; set; }
    public string sNomArchivoPdf { get; set; }
    public int iIdSubReferencia { get; set; }
    public string sRemitente { get; set; }
    public int iResultado { get; set; }
    public string sMensaje { get; set; }
    public int iResultadoArchivo { get; set; }
    public string sVercion { get; set; }

    public ArchivoXML()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }
    /// <summary>
    /// Método para leer un  ARCHIVO xml 
    /// </summary>
    /// <param name="objFacturaXML"></param>
    /// <param name="objArchivoXml"></param>
    public void fn_LeerXML<Object>(int iTipo, ArchivoXML objAchivoXML, Object objArchivo)
    {
        try
        {
            //instancia documento
            XmlDocument xDoc = new XmlDocument();

            //carga el xml
            xDoc.Load(objAchivoXML.sRutaXml);

            // declaramos lista de atributos de clase etiquetaXML
            List<EtiquetaXML> lEtiquetaXML = new List<EtiquetaXML>();
            //Se crea arreglo con atributos
            string[] arrAtributos = { "sEtiqueta", "sAtributo", "sTag", "iNivel" };
            // obtenemos de base de datos eqtiquetas pasando iTipo
            string sQuery = "select te.etiqueta as sEtiqueta, te.atributo sAtributo, te.tag as sTag, te.nivel iNivel from tEtiquetaXML  te WHERE te.idTipoDocumentoXML =" + iTipo;
            //Se instancia la clase conexion
            Conexion objConexion = new Conexion();
            //Se ejecuta el método para obtener datos
            objConexion.ejecutaRecuperaObjetoLista<EtiquetaXML>(sQuery, arrAtributos, lEtiquetaXML);
            //se controla que se puedan obtener los atributos del xml
            //atributos nodo Comprobante
            //foreach (EtiquetaXML oEtiqueta in lEtiquetaXML)
            //{
            //    fn_CambiarAtributoLower(xDoc, oEtiqueta.sEtiqueta);
            //}
            ////fn_CambiaNombreAtributo(xDoc, "MetodoPago", "metodoDePago");
            ////obtiene la cadena xml
            objArchivo.GetType().GetProperty("sCadenaXml").SetValue(objArchivo, Convert.ChangeType(xDoc.InnerXml, objArchivo.GetType().GetProperty("sCadenaXml").PropertyType, null), null);

            //se obtiene el nodo del Comprobante
            //XmlElement objComprobante = xDoc.GetElementById();
            XmlNodeList lstComprobante = xDoc.GetElementsByTagName("cfdi:Comprobante");
            //objComprobante
            // se obtiene etiquetas del tag comprobante
            var lEtiquetaComp = lEtiquetaXML.Where(oEtiquetaComp => oEtiquetaComp.sTag == "Comprobante");
            foreach (XmlElement objComprobante in lstComprobante)
            {
                #region datosGenerales
                foreach (EtiquetaXML oEtiquetaComp in lEtiquetaComp)
                {
                    // se asigna la etiqueta al objeto
                    try
                    {
                        objArchivo.GetType().GetProperty(oEtiquetaComp.sAtributo).SetValue(objArchivo, Convert.ChangeType(objComprobante.GetAttribute(oEtiquetaComp.sEtiqueta), objArchivo.GetType().GetProperty(oEtiquetaComp.sAtributo).PropertyType, null), null);
                    }
                    catch { objArchivo.GetType().GetProperty(oEtiquetaComp.sAtributo).SetValue(objArchivo, 0, null); }
                }

                #endregion

                #region CfdiRelacionados
                //se obtiene el nodo CfdiRelacionados
                XmlNodeList lstTotalDocumentos = objComprobante.GetElementsByTagName("cfdi:CfdiRelacionados");
                // se esta dentro del nodo de cfdi:CfdiRelacionados
                foreach (XmlElement objTotalDocumento in lstTotalDocumentos)
                {
                    // se sacan etiquetas dentro de cfdi:CfdiRelacionados
                    var lEtiquetaCfdiRelacionados = lEtiquetaXML.Where(oEtiquetaComp => oEtiquetaComp.sTag == "CfdiRelacionados");
                    // se asignan los valores de las etiquetas al objeto
                    foreach (EtiquetaXML oEtiquetaCfdiRelacionados in lEtiquetaCfdiRelacionados)
                    {
                        // se asigna la etiqueta al objeto
                        try
                        {
                            objArchivo.GetType().GetProperty(oEtiquetaCfdiRelacionados.sAtributo).SetValue(objArchivo, Convert.ChangeType(objTotalDocumento.GetAttribute(oEtiquetaCfdiRelacionados.sEtiqueta), objArchivo.GetType().GetProperty(oEtiquetaCfdiRelacionados.sAtributo).PropertyType, null), null);
                        }
                        catch { objArchivo.GetType().GetProperty(oEtiquetaCfdiRelacionados.sAtributo).SetValue(objArchivo, 0, null); }
                    }
                    //Se crea una lista para guardar los Documentos
                    List<DocumentoRelacionado> lstDocumento = new List<DocumentoRelacionado>();
                    //se obtiene el nodo Documento
                    XmlNodeList lstDocumentos = ((XmlElement)lstTotalDocumentos[0]).GetElementsByTagName("cfdi:CfdiRelacionado");
                    // se obtiene etiquetas del tag Documento Relacionado
                    var lEtiquetaDocumento = lEtiquetaXML.Where(oEtiquetaComp => oEtiquetaComp.sTag == "CfdiRelacionado");
                    foreach (XmlElement objDocumentos in lstDocumentos)
                    {
                        //Instancia Doucmento
                        DocumentoRelacionado objDocumento = new DocumentoRelacionado();

                        foreach (EtiquetaXML oEtiquetaDocumento in lEtiquetaDocumento)
                        {
                            // se asigna la etiqueta al objeto
                            try
                            {
                                objDocumento.GetType().GetProperty(oEtiquetaDocumento.sAtributo).SetValue(objDocumento, Convert.ChangeType(objDocumentos.GetAttribute(oEtiquetaDocumento.sEtiqueta), objDocumento.GetType().GetProperty(oEtiquetaDocumento.sAtributo).PropertyType, null), null);
                            }
                            catch { objDocumento.GetType().GetProperty(oEtiquetaDocumento.sAtributo).SetValue(objDocumento, 0, null); }
                        }

                        
                        //se agrega objeto a lista con los valores del concepto 
                        lstDocumento.Add(objDocumento);
                    }
                    //Se agraga la lista de conceptos al objeto
                    objArchivo.GetType().GetProperty("lstDocumento").SetValue(objArchivo, lstDocumento, null);
                }
                #endregion

                #region Emisor
                //se obtiene el nodo Emisor(Proveedor)
                XmlNodeList lstEmisor = objComprobante.GetElementsByTagName("cfdi:Emisor");
                // se obtiene etiquetas del tag Emisor
                var lEtiquetaEmisor = lEtiquetaXML.Where(oEtiquetaComp => oEtiquetaComp.sTag == "Emisor");
                foreach (XmlElement objEmisor in lstEmisor)
                {
                    //Atributos del Emisor //string sNombreEmisor = objEmisor.GetAttribute("nombre");   //string sRfcEmisor = objEmisor.GetAttribute("rfc");

                    //Instancia para almacenar el proveedor
                    Proveedor objProveedor = new Proveedor();

                    foreach (EtiquetaXML oEtiquetaEmisor in lEtiquetaEmisor)
                    {
                        // se asigna la etiqueta al objeto
                        try
                        {
                            objProveedor.GetType().GetProperty(oEtiquetaEmisor.sAtributo).SetValue(objProveedor, Convert.ChangeType(objEmisor.GetAttribute(oEtiquetaEmisor.sEtiqueta), objProveedor.GetType().GetProperty(oEtiquetaEmisor.sAtributo).PropertyType, null), null);
                        }
                        catch { }
                    }
                    //obtiene datos del proveedor
                    objArchivo.GetType().GetProperty("cProveedor").SetValue(objArchivo, objProveedor, null);

                    //se obtiene el nodo DomicilioFiscal
                    //XmlNodeList lstDomicilioFiscal = ((XmlElement)lstEmisor[0]).GetElementsByTagName("cfdi:DomicilioFiscal");
                    //foreach (XmlElement objDomicilioFiscal in lstDomicilioFiscal)
                    //{
                    //    //atributos nodo DomicilioFiscal proveedor
                    //    string sPais = objDomicilioFiscal.GetAttribute("pais");
                    //    //obtiene datos de la factura proveedor
                    //    objArchivo.GetType().GetProperty("sPais").SetValue(objArchivo, Convert.ChangeType(sPais, objArchivo.GetType().GetProperty("sPais").PropertyType, null), null);
                    //}
                }
                #endregion

                #region receptor
                //se obtiene el nodo receptor(Cliente)
                XmlNodeList lstReceptor = objComprobante.GetElementsByTagName("cfdi:Receptor");
                // se obtiene etiquetas del tag Receptor
                var lEtiquetaReceptor = lEtiquetaXML.Where(oEtiquetaComp => oEtiquetaComp.sTag == "Receptor");
                foreach (XmlElement objReceptor in lstReceptor)
                {
                    //Atributos del Emisor   //string sNombreReceptor = objReceptor.GetAttribute("nombre");    //string sRfcReceptor = objReceptor.GetAttribute("rfc");
                    //Instancia para almacenar el cliente
                    Cliente objCliente = new Cliente();

                    foreach (EtiquetaXML oEtiquetaReceptor in lEtiquetaReceptor)
                    {
                        // se asigna la etiqueta al objeto
                        try
                        {
                            objCliente.GetType().GetProperty(oEtiquetaReceptor.sAtributo).SetValue(objCliente, Convert.ChangeType(objReceptor.GetAttribute(oEtiquetaReceptor.sEtiqueta), objCliente.GetType().GetProperty(oEtiquetaReceptor.sAtributo).PropertyType, null), null);
                        }
                        catch { }
                    }
                    //obtiene datos del cliente
                    objArchivo.GetType().GetProperty("cCliente").SetValue(objArchivo, objCliente, null);

                }
                #endregion

                #region complemento
                //se obtiene el nodo Complemento
                XmlNodeList lstComplemento = objComprobante.GetElementsByTagName("cfdi:Complemento");
                // se obtiene etiquetas del tag Complemento
                var lEtiquetaComplemento = lEtiquetaXML.Where(oEtiquetaComp => oEtiquetaComp.sTag == "Complemento");
                foreach (XmlElement objComplemento in lstComplemento)
                {
                    //se obtiene el nodo TimbreFiscalDigital
                    XmlNodeList lstTimbreFiscalDigital = ((XmlElement)lstComplemento[0]).GetElementsByTagName("tfd:TimbreFiscalDigital");
                    // se obtiene etiquetas del tag TimbreFiscalDigital
                    var lEtiquetaTimbreFiscalDigital = lEtiquetaXML.Where(oEtiquetaComp => oEtiquetaComp.sTag == "TimbreFiscalDigital");
                    foreach (XmlElement objTimbreFiscalDigital in lstTimbreFiscalDigital)
                    {
                        foreach (EtiquetaXML oEtiquetaTimbreFiscalDigital in lEtiquetaTimbreFiscalDigital)
                        {
                            // se asigna la etiqueta al objeto
                            try
                            {
                                objArchivo.GetType().GetProperty(oEtiquetaTimbreFiscalDigital.sAtributo).SetValue(objArchivo, Convert.ChangeType(objTimbreFiscalDigital.GetAttribute(oEtiquetaTimbreFiscalDigital.sEtiqueta), objArchivo.GetType().GetProperty(oEtiquetaTimbreFiscalDigital.sAtributo).PropertyType, null), null);
                            }
                            catch { }
                        }
                    }
                }

                #endregion

                #region Tasa

                //se obtiene el nodo cfdi:Impuestos
                XmlNodeList lstImpuestos = objComprobante.GetElementsByTagName("cfdi:Impuestos");
                // se obtiene etiquetas del tag impuestos
                var lEtiquetaImpuestos = lEtiquetaXML.Where(oEtiquetaComp => oEtiquetaComp.sTag == "Impuestos");
                foreach (XmlElement objImpuestos in lstImpuestos)
                {
                    foreach (EtiquetaXML oEtiquetaImpuestos in lEtiquetaImpuestos)
                    {
                        // se asigna la etiqueta al objeto
                        try
                        {
                            objArchivo.GetType().GetProperty(oEtiquetaImpuestos.sAtributo).SetValue(objArchivo, Convert.ChangeType(objImpuestos.GetAttribute(oEtiquetaImpuestos.sEtiqueta), objArchivo.GetType().GetProperty(oEtiquetaImpuestos.sAtributo).PropertyType, null), null);
                        }
                        catch { objArchivo.GetType().GetProperty(oEtiquetaImpuestos.sAtributo).SetValue(objArchivo, 0, null); }
                    }
                    //se obtiene el nodo cfdi:Traslados
                    XmlNodeList lstTraslados = ((XmlElement)lstImpuestos[0]).GetElementsByTagName("cfdi:Traslados");
                    foreach (XmlElement objTraslados in lstTraslados)
                    {
                        //se obtiene el nodo cfdi:Traslado
                        XmlNodeList lstTraslado = ((XmlElement)lstTraslados[0]).GetElementsByTagName("cfdi:Traslado");
                        // se obtiene etiquetas del tag Traslado
                        var lEtiquetaTraslado = lEtiquetaXML.Where(oEtiquetaComp => oEtiquetaComp.sTag == "Traslado" && oEtiquetaComp.iNivel == 1);
                        foreach (XmlElement objTraslado in lstTraslado)
                        {
                            foreach (EtiquetaXML oEtiquetaTraslado in lEtiquetaTraslado)
                            {
                                // se asigna la etiqueta al objeto
                                try
                                {
                                    objArchivo.GetType().GetProperty(oEtiquetaTraslado.sAtributo).SetValue(objArchivo, Convert.ChangeType(objTraslado.GetAttribute(oEtiquetaTraslado.sEtiqueta), objArchivo.GetType().GetProperty(oEtiquetaTraslado.sAtributo).PropertyType, null), null);
                                }
                                catch { objArchivo.GetType().GetProperty(oEtiquetaTraslado.sAtributo).SetValue(objArchivo, 0, null); }
                            }
                        }
                    }
                }
                #endregion

                #region concepto
                //se obtiene el nodo Conceptos
                XmlNodeList lstTotalConceptos = objComprobante.GetElementsByTagName("cfdi:Conceptos");
                foreach (XmlElement objTotalConcepto in lstTotalConceptos)
                {
                    //Se crea una lista para guardar los conceptos
                    List<Concepto> lstConcepto = new List<Concepto>();
                    //se obtiene el nodo Concepto
                    XmlNodeList lstConceptos = ((XmlElement)lstTotalConceptos[0]).GetElementsByTagName("cfdi:Concepto");
                    // se obtiene etiquetas del tag Concepto
                    var lEtiquetaConcepto = lEtiquetaXML.Where(oEtiquetaComp => oEtiquetaComp.sTag == "Concepto");
                    foreach (XmlElement objConceptos in lstConceptos)
                    {
                        //Instancia Concepto
                        Concepto objConcepto = new Concepto();

                        foreach (EtiquetaXML oEtiquetaConcepto in lEtiquetaConcepto)
                        {
                            // se asigna la etiqueta al objeto
                            try
                            {
                                objConcepto.GetType().GetProperty(oEtiquetaConcepto.sAtributo).SetValue(objConcepto, Convert.ChangeType(objConceptos.GetAttribute(oEtiquetaConcepto.sEtiqueta), objConcepto.GetType().GetProperty(oEtiquetaConcepto.sAtributo).PropertyType, null), null);
                            }
                            catch { objConcepto.GetType().GetProperty(oEtiquetaConcepto.sAtributo).SetValue(objConcepto, 0, null); }
                        }

                        #region impuesto-concepto

                        //se recorren los impuestos
                        XmlNodeList lstImpuestosC = objConceptos.GetElementsByTagName("cfdi:Impuestos");
                        List<Impuesto> lstImpuesto = new List<Impuesto>();
                        foreach (XmlElement objImpuestos in lstImpuestosC)
                        {
                            // Se instancia objeto Impuesto
                            Impuesto objImpuesto = new Impuesto();
                            //se recorren los nodos de Traslados
                            XmlNodeList lstTraslados = objImpuestos.GetElementsByTagName("cfdi:Traslados");
                            List<Traslado> lstTrasladoC = new List<Traslado>();
                            foreach (XmlElement objTraslados in lstTraslados)
                            {

                                //se recorren los nodos de Traslado
                                XmlNodeList lstTraslado = objTraslados.GetElementsByTagName("cfdi:Traslado");
                                Traslado objTrasladoC = new Traslado();
                                // se obtiene etiquetas del tag Traslado
                                var lEtiquetaTraslado = lEtiquetaXML.Where(oEtiquetaComp => oEtiquetaComp.sTag == "Traslado" && oEtiquetaComp.iNivel == 2);
                                foreach (XmlElement objTraslado in lstTraslado)
                                {
                                    // se recorren etiquetas
                                    foreach (EtiquetaXML oEtiquetaTraslado in lEtiquetaTraslado)
                                    {
                                        // se asigna la etiqueta al objeto
                                        try
                                        {
                                            //objConcepto.GetType().GetProperty(oEtiquetaTraslado.sAtributo).SetValue(objConcepto, Convert.ChangeType(objTraslado.GetAttribute(oEtiquetaTraslado.sEtiqueta), objConcepto.GetType().GetProperty(oEtiquetaTraslado.sAtributo).PropertyType, null), null);
                                            objTrasladoC.GetType().GetProperty(oEtiquetaTraslado.sAtributo).SetValue(objTrasladoC, Convert.ChangeType(objTraslado.GetAttribute(oEtiquetaTraslado.sEtiqueta), objTrasladoC.GetType().GetProperty(oEtiquetaTraslado.sAtributo).PropertyType, null), null);
                                        }
                                        catch
                                        { //objConcepto.GetType().GetProperty(oEtiquetaTraslado.sAtributo).SetValue(objConcepto, 0, null); 
                                            //objTrasladoC.GetType().GetProperty(oEtiquetaTraslado.sAtributo).SetValue(objTrasladoC, 0, null);
                                        }
                                    }
                                    // añadimos el objeto traslado a la lista
                                    lstTrasladoC.Add(objTrasladoC);
                                }
                                // agregamos la lista de traslado al objeto impuesto
                                objImpuesto.GetType().GetProperty("lstTraslado").SetValue(objImpuesto, lstTrasladoC, null);

                                //se recorren los nodos de Retenciones
                                XmlNodeList lstRetenciones = objImpuestos.GetElementsByTagName("cfdi:Retenciones");
                                List<Retencion> lstRetencionC = new List<Retencion>();
                                foreach (XmlElement objRetenciones in lstRetenciones)
                                {
                                    //se recorren los nodos de Retencion
                                    XmlNodeList lstRetencion = objRetenciones.GetElementsByTagName("cfdi:Retencion");
                                    // se obtiene etiquetas del tag Traslado
                                    var lEtiquetaRetencion = lEtiquetaXML.Where(oEtiquetaComp => oEtiquetaComp.sTag == "Retencion");
                                    Retencion objRentencionC = new Retencion();
                                    foreach (XmlElement objRetencion in lstRetencion)
                                    {
                                        foreach (EtiquetaXML oEtiquetaRetencion in lEtiquetaRetencion)
                                        {
                                            // se asigna la etiqueta al objeto
                                            try
                                            {
                                                objRentencionC.GetType().GetProperty(oEtiquetaRetencion.sAtributo).SetValue(objRentencionC, Convert.ChangeType(objRetencion.GetAttribute(oEtiquetaRetencion.sEtiqueta), objRentencionC.GetType().GetProperty(oEtiquetaRetencion.sAtributo).PropertyType, null), null);
                                            }
                                            catch
                                            { //objRentencionC.GetType().GetProperty(oEtiquetaRetencion.sAtributo).SetValue(objRentencionC, 0, null); }
                                            }
                                        }

                                    }
                                    lstRetencionC.Add(objRentencionC);
                                }
                                // se agregue lista de retenciones al impuesto
                                objImpuesto.GetType().GetProperty("lstRetencion").SetValue(objImpuesto, lstRetencionC, null);
                            }
                            lstImpuesto.Add(objImpuesto);
                        }
                        //SE AGREGA lista a concepto
                        objConcepto.GetType().GetProperty("lstImpuesto").SetValue(objConcepto, lstImpuesto, null);
                        #endregion
                        //se agrega objeto a lista con los valores del concepto 
                        lstConcepto.Add(objConcepto);
                    }
                    //Se agraga la lista de conceptos al objeto
                    objArchivo.GetType().GetProperty("lstConcepto").SetValue(objArchivo, lstConcepto, null);
                }
                #endregion

                #region Addenda
                //agregamos numero pedimento
                //se obtiene el nodo cfdi:Addenda
                XmlNodeList lstAdenada = objComprobante.GetElementsByTagName("cfdi:Addenda");
                foreach (XmlElement objAdenda in lstAdenada)
                {
                    //se obtiene el nodo operacion
                    XmlNodeList lstOperacion = ((XmlElement)lstAdenada[0]).GetElementsByTagName("operacion");
                    //se obtiene el nodo operacion para FORD y MAZDA
                    XmlNodeList lstOperacionMF = ((XmlElement)lstAdenada[0]).GetElementsByTagName("wf:wfactura");
                    //se obtiene el nodo generales
                    XmlNodeList lstGenerales = ((XmlElement)lstAdenada[0]).GetElementsByTagName("cfdi:Generales");


                    foreach (XmlElement objOperacion in lstOperacion)
                    {
                        //se obtiene el nodo patente 
                        XmlNodeList lstPatente = ((XmlElement)lstOperacion[0]).GetElementsByTagName("patente");
                        foreach (XmlElement objPatente in lstPatente)
                        {
                            //se obtiene el nodo pedimento 
                            XmlNodeList lstPedimento = ((XmlElement)lstPatente[0]).GetElementsByTagName("pedimento");
                            // se obtiene etiquetas del tag Traslado
                            var lEtiquetaPedimento = lEtiquetaXML.Where(oEtiquetaComp => oEtiquetaComp.sTag == "pedimento");
                            foreach (XmlElement objPedimento in lstPedimento)
                            {
                                //se obtiene el folio del pedimento
                                foreach (EtiquetaXML oEtiquetaPedimento in lEtiquetaPedimento)
                                {
                                    // se asigna la etiqueta al objeto
                                    try
                                    {
                                        objArchivo.GetType().GetProperty(oEtiquetaPedimento.sAtributo).SetValue(objArchivo, Convert.ChangeType(objPedimento.GetAttribute(oEtiquetaPedimento.sEtiqueta), objArchivo.GetType().GetProperty(oEtiquetaPedimento.sAtributo).PropertyType, null), null);
                                    }
                                    catch { }
                                }

                                //se obtiene el nodo guia 
                                XmlNodeList lstGuia = objPedimento.GetElementsByTagName("guia");
                                // se obtiene etiquetas del tag Traslado
                                var lEtiquetaGuia = lEtiquetaXML.Where(oEtiquetaComp => oEtiquetaComp.sTag == "guia");
                                foreach (XmlElement objGuia in lstGuia)
                                {
                                    //se obtiene Guia
                                    foreach (EtiquetaXML oEtiquetaGuia in lEtiquetaGuia)
                                    {
                                        // se asigna la etiqueta al objeto
                                        try
                                        {
                                            objArchivo.GetType().GetProperty(oEtiquetaGuia.sAtributo).SetValue(objArchivo, Convert.ChangeType(objGuia.GetAttribute(oEtiquetaGuia.sEtiqueta), objArchivo.GetType().GetProperty(oEtiquetaGuia.sAtributo).PropertyType, null), null);
                                        }
                                        catch { }
                                    }

                                }
                            }
                        }
                    }


                    // se obtiene etiquetas del tag Generales
                    var lEtiquetaGenerales = lEtiquetaXML.Where(oEtiquetaComp => oEtiquetaComp.sTag == "Generales");
                    //recorre el nodo
                    foreach (XmlElement objGeneral in lstGenerales)
                    {
                        //se obtiene Generales
                        foreach (EtiquetaXML oEtiquetaGeneral in lEtiquetaGenerales)
                        {
                            // se asigna la etiqueta al objeto
                            try
                            {
                                objArchivo.GetType().GetProperty(oEtiquetaGeneral.sAtributo).SetValue(objArchivo, Convert.ChangeType(objGeneral.GetAttribute(oEtiquetaGeneral.sEtiqueta), objArchivo.GetType().GetProperty(oEtiquetaGeneral.sAtributo).PropertyType, null), null);
                            }
                            catch { }
                        }
                    }

                    //se busca el folio del pedimento en
                    foreach (XmlElement objOperacion in lstOperacionMF)
                    {
                        //se obtiene el folio del pedimento
                        string sNumeroPedimento = (objOperacion.GetAttribute("extra11").Length >= 12 ? objOperacion.GetAttribute("extra11").Substring(5, 7) : "");
                        objArchivo.GetType().GetProperty("sNoPedimento").SetValue(objArchivo, Convert.ChangeType(sNumeroPedimento, objArchivo.GetType().GetProperty("sNoPedimento").PropertyType, null), null);
                    }
                }

                #endregion

                #region Pago
                // variable para acompletar la etqueta que se buscara en el xml
                string version = "";
                // si la vercion es 2.0 y es un complemnto de pago la etueta abuscar sera <pago20:Pagos/>
                if (objArchivo.GetType().ToString() == "ComplementoPago" && objAchivoXML.sVercion == "2.0") {
                    version = "20";
                }
                else
                {
                   // si no continuara con la etqueta <pago10:Pagos />
                   version = "10";
                }

                //se obtiene el nodo Pagos
                XmlNodeList lstTotalPagos = objComprobante.GetElementsByTagName("pago"+ version + ":Pagos");
                foreach (XmlElement objTotalPago in lstTotalPagos)
                {
                   

                    // solo para la vercion 2.0
                    if (objArchivo.GetType().ToString() == "ComplementoPago" && objAchivoXML.sVercion == "2.0")
                    {
                        //se obtiene el nodo Totales
                        XmlNodeList lstTotales = ((XmlElement)lstTotalPagos[0]).GetElementsByTagName("pago" + version + ":Totales");
                        // se obtiene etiquetas del tag Pago
                        var lEtiquetaToales = lEtiquetaXML.Where(oEtiquetaComp => oEtiquetaComp.sTag == "Totales");
                        foreach (XmlElement objTotales in lstTotales)
                        {
                            foreach (EtiquetaXML oEtiquetaTotales in lEtiquetaToales)
                            {
                                // se asigna la etiqueta al objeto
                                try
                                {
                                    objArchivo.GetType().GetProperty(oEtiquetaTotales.sAtributo).SetValue(objArchivo, Convert.ChangeType(objTotales.GetAttribute(oEtiquetaTotales.sEtiqueta), objArchivo.GetType().GetProperty(oEtiquetaTotales.sAtributo).PropertyType, null), null);
                                }
                                catch { objArchivo.GetType().GetProperty(oEtiquetaTotales.sAtributo).SetValue(objArchivo, 0, null); }
                            }
                        }
                    }

                    //Instancia Pago
                    Pago objPago = new Pago();
                    //se obtiene el nodo Pago
                    XmlNodeList lstPagos = ((XmlElement)lstTotalPagos[0]).GetElementsByTagName("pago" + version + ":Pago");
                    //Se crea una lista para guardar los Docto
                    List<DocumentoRelacionado> lstDocto = new List<DocumentoRelacionado>();
                    // se obtiene etiquetas del tag Pago
                    var lEtiquetaPago = lEtiquetaXML.Where(oEtiquetaComp => oEtiquetaComp.sTag == "Pago");
                    foreach (XmlElement objPagos in lstPagos)
                    {
                        // recorre las etiquetas de pago
                        foreach (EtiquetaXML oEtiquetaPago in lEtiquetaPago)
                        {
                            // se asigna la etiqueta al objeto
                            try
                            {
                                objPago.GetType().GetProperty(oEtiquetaPago.sAtributo).SetValue(objPago, Convert.ChangeType(objPagos.GetAttribute(oEtiquetaPago.sEtiqueta), objPago.GetType().GetProperty(oEtiquetaPago.sAtributo).PropertyType, null), null);
                            }
                            catch { objPago.GetType().GetProperty(oEtiquetaPago.sAtributo).SetValue(objPago, 0, null); }
                        }
                        
                        //se recorren los DoctoRelacionado
                        XmlNodeList lstDoctoRelacionado = objPagos.GetElementsByTagName("pago" + version + ":DoctoRelacionado");
                        // se obtiene etiquetas del tag DoctoRelacionado
                        var lEtiquetaDoctoRelacionado = lEtiquetaXML.Where(oEtiquetaComp => oEtiquetaComp.sTag == "DoctoRelacionado");
                        foreach (XmlElement objDoctoRelacionados in lstDoctoRelacionado)
                        {
                            //Instancia Documento
                            DocumentoRelacionado objDocumento = new DocumentoRelacionado();
                            // recorre las etiquetas de DoctoRelacionado
                            foreach (EtiquetaXML oEtiquetaDoctoRelacionado in lEtiquetaDoctoRelacionado)
                            {
                                // se asigna la etiqueta al objeto
                                try
                                {
                                    objDocumento.GetType().GetProperty(oEtiquetaDoctoRelacionado.sAtributo).SetValue(objDocumento, Convert.ChangeType(objDoctoRelacionados.GetAttribute(oEtiquetaDoctoRelacionado.sEtiqueta), objDocumento.GetType().GetProperty(oEtiquetaDoctoRelacionado.sAtributo).PropertyType, null), null);
                                }
                                catch { objDocumento.GetType().GetProperty(oEtiquetaDoctoRelacionado.sAtributo).SetValue(objDocumento, 0, null); }
                            }
                            //se agrega objeto a lista con los valores del concepto 
                            lstDocto.Add(objDocumento);
                        }
                        
                    }
                    //se guardan los documento relacionados
                    objPago.lDocuementos = lstDocto;
                    //Se agraga la lista de conceptos al objeto
                    objArchivo.GetType().GetProperty("cPago").SetValue(objArchivo, objPago, null);
                }
                
             
                #endregion
            }
            //mensaje correcto
            objArchivo.GetType().GetProperty("iResultado").SetValue(objArchivo, 1, null);
            objArchivo.GetType().GetProperty("sMensaje").SetValue(objArchivo, "Archivo leido con Exito", null);
        }
        catch (Exception ex)
        {
            //mensaje error
            objArchivo.GetType().GetProperty("iResultado").SetValue(objArchivo, 0, null);
            objArchivo.GetType().GetProperty("sMensaje").SetValue(objArchivo, "Error al leer xml" + ex.Message.ToString(), null);
        }
    }

    /// <summary>
    /// Método para cambiar el nombre de un atributo en el xml a minusculas
    /// </summary>
    /// <param name="xDoc"></param>
    /// <param name="sNombre"></param>
    public void fn_CambiarAtributoLower(XmlDocument xDoc, string sNombre)
    {
        try
        {
            //cambia el nombre del atributo a minusculas
            xDoc.LoadXml(xDoc.InnerXml.Replace(sNombre, sNombre.ToLower()));
        }
        catch (Exception ex)
        {
            //si ocurre una excepcion solo se controla que no se detenga la aplicación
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
    /// Método que valida que exista archivo xml y pdf
    /// </summary>
    /// <param name="objFacturaXML"></param>
    public void fn_ValidaNombreArchivo(ArchivoXML objArchivo)
    {
        try
        {
            //si el nombre de los xml no esta en nulo
            if (objArchivo.sNomArchivoXml != null && objArchivo.sNomArchivoPdf != null)
            {
                //el nombre de los archivos es valido
                objArchivo.iResultado = 1;
                objArchivo.sMensaje = "El nombre de los archivos coincide.";
            }
            else
            {
                //valida cual nombre de archivo esta vacío
                if (objArchivo.sNomArchivoXml != null)
                {
                    //mensaje error en el nombre del pdf
                    objArchivo.sMensaje = "No se cargo el archivo pdf para el documento xml: " + objArchivo.sNomArchivoXml + "";
                }
                else
                {
                    //mensaje error en el nombre del xml
                    objArchivo.sMensaje = "No se cargo el archivo xml para el documento pdf: " + objArchivo.sNomArchivoPdf + "";
                }
                //respuesta de error
                objArchivo.iResultado = 0;
            }
        }
        catch (Exception ex)
        {
            //respuesta de error
            objArchivo.iResultado = 0;
            objArchivo.sMensaje = "Excepción al validar nombre de archivos: " + ex.Message.ToString();
        }
    }

    public void fn_LeerEncabezado(ArchivoFactura objArchivo )
    {
        //instancia documento
        XmlDocument xDoc = new XmlDocument();

        //carga el xml
        xDoc.Load(objArchivo.sRutaXml);

        //se obtiene el nodo del Comprobante
        XmlNodeList lstComprobante = xDoc.GetElementsByTagName("cfdi:Comprobante");
        foreach (XmlElement objComprobante in lstComprobante)
        {
            objArchivo.sTipo=objComprobante.GetAttribute("TipoDeComprobante");
        }
    }
    public void fn_LeerVercion(ArchivoXML objArchivo)
    {
        try
        {
            //instancia documento
            XmlDocument xDoc = new XmlDocument();

            //carga el xml
            xDoc.Load(objArchivo.sRutaXml);

            //se obtiene el nodo del Comprobante
            XmlNodeList lstComprobante = xDoc.GetElementsByTagName("pago10:Pagos");

            // se recorre la lista de los valores de la etiqueta del xml
            foreach (XmlElement pagos in lstComprobante)
            {
                //se optiene el valor de la vercion del documento xml
                objArchivo.sVercion = pagos.GetAttribute("Version");
            }
            // si aun no tiene valor 
            if (objArchivo.sVercion == "" || objArchivo.sVercion == null)
            {
                // se busca en la etiqueta pago20:Pagos de la vercion 
                lstComprobante = xDoc.GetElementsByTagName("pago20:Pagos");

                // se recorre la lista y sebusca el valor de la vercion 
                foreach (XmlElement pagos in lstComprobante)
                {
                    // se asigna el valor de la vercion 
                    objArchivo.sVercion = pagos.GetAttribute("Version");
                }
            }
            // si no ne encuentra aun la vercion se notifica el error
            if(objArchivo.sVercion=="" || objArchivo.sVercion ==null)
            {
                //respuesta de error
                objArchivo.iResultado = 0;
                objArchivo.sMensaje = "Error al validar la vercion de XML";
            }
            else
            {
                //se notifica si exiaste el valor de la vercion
                objArchivo.iResultado = 1;
                objArchivo.sMensaje = "La vercion del XML es: "+ objArchivo.sVercion.ToString();

            }

        }catch(Exception ex)
        {
            //respuesta de error
            objArchivo.iResultado = 0;
            objArchivo.sMensaje = "Excepción al validar la vercion de XML: " + ex.Message.ToString();
        }

    }
 }