using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


public class Servicio
{

    public Servicio() { 
     
    }

    public int iIdFolioT { get; set; } 
    public int iIdReferencia { get; set; } 
    public int iPorIva { get; set; }
    public int iPorIvaH { get; set; }
    public float fIva { get; set; }
    public int iPorRetencion { get; set; }
    public int iPorRetencionH { get; set; }
    public float fRetencion { get; set; }
    public float fSubtotal { get; set; }
    public float fTotal { get; set; }
    public float fTImporte { get; set; }
    public float fTIva { get; set; }
    public float fTRetencion { get; set; }
    public float fTotalFinal { get; set; }
    public float fSaldoNeto { get; set; }
    public string sDescripcion { get; set; }
    public string sDescripcionH { get; set; }
    public string sMarcaMercancia { get; set; }
    public int iBulto { get; set; }
    public string sClaseMercancia { get; set; }
    public string sDescripcionMercancia { get; set; }
    public int iPesoBruto { get; set; }
    public float fValorAduana { get; set; }
    public float fImpuestosPagados { get; set; }
    public float fImpuestosAfianzados { get; set; }
    public int iResultado { get; set; }
    public string sMensaje { get; set; }
    public string sResultado { get; set; }
    public int iIdServicio { get; set; }

    // variables necesarias para generar proformar
    public string sNumeroNombreTotal { get; set; }
     public float fAnticipo { get; set; }

     /// <summary>
     /// Método para consultar los datos de mercancia de la referencia tarificada
     /// </summary>
     /// <param name="objServicio"></param>
     /// <param name="lstServicio"></param>
     public void fn_ObtenerInfoMercancia(Servicio objServicio, List<Servicio> lstDatosMercancia)
     {
         //instancia primer objeto
         Servicio oServicio = new Servicio();
         //agrega objeto a la lista
         lstDatosMercancia.Add(oServicio);
         try
         {
             //arreglo de atributos
             string[] aAtributos = new string[] { "sMarcaMercancia", "iBulto", "sClaseMercancia", "sDescripcionMercancia", "iPesoBruto"};
             //Instancia conexión
             Conexion objConexion = new Conexion();
             //inica query
             string sQuery = " select marcaMercancia as sMarcaMercancia, bulto as iBulto, claseMercancia as sClaseMercancia, descripcionMercancia as sDescripcionMercancia, pesoBruto as iPesoBruto  " +
                             " from tPedimento  where  idSubReferencia in  (select idSubReferencia from tFolioTransitorioSubReferencia where idFolioTransitorio = " + objServicio.iIdFolioT + " )";
             //obtiene lista de objetos
             string sRes = objConexion.ejecutaRecuperaObjetoLista<Servicio>(sQuery, aAtributos, lstDatosMercancia);

             //valida consulta correcta 
             if (sRes == "1")
             {
                
                 //respuesta de erros
                 lstDatosMercancia[0].iResultado = 1;
                 //mensaje de error
                 lstDatosMercancia[0].sMensaje = "Servicios consultados correctamente.";
             }
             else
             {
                 //respuesta de erros
                 lstDatosMercancia[0].iResultado = 0;
                 //mensaje de error
                 lstDatosMercancia[0].sMensaje = "Error al consultar los servicios: " + sRes;
             }
         }
         catch (Exception ex)
         {
             //respuesta de erros
             lstDatosMercancia[0].iResultado = 0;
             //mensaje de error
             lstDatosMercancia[0].sMensaje = ex.Message.ToString();
         }
     }
     

     /// <summary>
     ///  Método para mostrar tabla de mercancia 
     /// </summary>
     /// <param name="objServicio"></param>
     /// <param name="lstServicio"></param>
     public void fn_CrearTablaInfoMercancia(Servicio objServicio, List<Servicio> lstDatosMercancia)
     {
         try
         {
             //crea contador de servicios
             int iCntMercancia = 0;
            
             //inicia div  
             string sDiv = "";
            
             //recorre cada una de las mercancias consultadas
             foreach (Servicio oServicio in lstDatosMercancia)
             {

                 //omite el primer registro
                 if (iCntMercancia > 0)
                 {

                    //agraga servicio
                    sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                    sDiv += "<label>" + oServicio.sMarcaMercancia + "</label>";
                    sDiv += "</div>";
                    //agraga importe
                    sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                    // sDiv += "<div " + sBorde + ">";
                    sDiv += "<label>&nbsp;&nbsp;" + oServicio.iBulto + "</label>";
                    sDiv += "</div>";
                    // sDiv += "</div>";
                    //agrega iva
                    sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                    // sDiv += "<div " + sBorde + ">";
                    sDiv += "<label>" + oServicio.sClaseMercancia + "</label>";
                    sDiv += "</div>";
                    // sDiv += "</div>";
                    //agrega retención
                    sDiv += "<div class=\"col-lg-4 col-md-4 col-sm-12 col-xs-12\">";
                    // sDiv += "<div " + sBorde + ">";
                    sDiv += "<label>" + oServicio.sDescripcionMercancia + "</label>";
                    sDiv += "</div>";
                    //sDiv += "</div>";
                    //agraga total
                    sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                    sDiv += "<label>" + oServicio.iPesoBruto + " KGS</label>";
                    sDiv += "</div>";
                    // sDiv += "</div>";
                 }
                 //incrementa contador
                 iCntMercancia++;

             }

             //cierra div
             sDiv += "";
             //respuesta de erros
             objServicio.iResultado = 1;
             //mensaje de error
             objServicio.sMensaje = "Datos consultados correctamente.";
             //agrega respuesta
             objServicio.sResultado = sDiv;

         }
         catch (Exception ex)
         {
             //respuesta de erros
             objServicio.iResultado = 0;
             //mensaje de error
             objServicio.sMensaje = ex.Message.ToString();
         }
     }


    /// <summary>
    /// Método para consultar los servicio de la referencia tarificada
    /// </summary>
    /// <param name="objServicio"></param>
    /// <param name="lstServicio"></param>
    public void fn_ObtenerServiciosReferencia(Servicio objServicio, List<Servicio> lstServicio)
    {
        //instancia primer objeto
        Servicio oServicio = new Servicio();
        //agrega objeto a la lista
        lstServicio.Add(oServicio);
        try
        {
            //arreglo de atributos
            string[] aAtributos = new string[] { "sDescripcion", "fSubtotal", "iPorIva", "fIva", "iPorRetencion", "fRetencion", "fTotal" };
            //Instancia conexión
            Conexion objConexion = new Conexion();
            //inica query
            string sQuery = "select " +
                            " cs.descripcion as sDescripcion," +
                            " sum(tsf.subtotal) as fSubtotal," +
                            " cs.iva as iPorIva," +
                            " sum(tsf.iva) as fIva," +
                            " cs.retencion as iPorRetencion," +
                            " sum(tsf.retencion) as fRetencion," +
                            " sum(tsf.total) as fTotal" +
                            " from " +
                            " tSubReferencia tsr" +
                            " join tFactura tf on tsr.idSubReferencia = tf.idSubReferencia " +
                            " join tServicioFactura tsf on tf.idFactura = tsf.idFactura" +
                            " join tProvServicioConcepto tpsc on tsf.idProvServicioConcepto = tpsc.idProvServicioConcepto " +
                            " left join cServicio cs on tpsc.idServicio = cs.idServicio" +
                            " where tsr.idReferencia = " + objServicio.iIdReferencia + "" +
                            " group by cs.descripcion, cs.iva, cs.retencion";
            //obtiene lista de objetos
            string sRes = objConexion.ejecutaRecuperaObjetoLista<Servicio>(sQuery, aAtributos, lstServicio);

            //valida consulta correcta 
            if (sRes == "1")
            {
                //agregan 2 objetos a la lista para agregar subtotal y gastos comprobados 
                lstServicio.Add(oServicio);
                lstServicio.Add(oServicio);
                //respuesta de erros
                lstServicio[0].iResultado = 1;
                //mensaje de error
                lstServicio[0].sMensaje = "Servicios consultados correctamente.";
            }
            else
            {
                //respuesta de erros
                lstServicio[0].iResultado = 0;
                //mensaje de error
                lstServicio[0].sMensaje = "Error al consultar los servicios: " + sRes;
            }
        }
        catch (Exception ex)
        {
            //respuesta de erros
            lstServicio[0].iResultado = 0;
            //mensaje de error
            lstServicio[0].sMensaje = ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para consultar los servicio de la referencia tarificada
    /// </summary>
    /// <param name="objServicio"></param>
    /// <param name="lstServicio"></param>
    public void fn_ObtenerServiciosReferenciaCalcularT(Servicio objServicio, List<Servicio> lstServicio)
    {
        //instancia primer objeto
        Servicio oServicio = new Servicio();
        //agrega objeto a la lista
        lstServicio.Add(oServicio);
        try
        {
            //arreglo de atributos
            string[] aAtributos = new string[] { "sDescripcion", "fSubtotal", "iPorIva", "fIva", "iPorRetencion", "fRetencion", "fTotal" };
            //Instancia conexión
            Conexion objConexion = new Conexion();
            //inica query
            string sQuery = "select " +
                            " cs.descripcion as sDescripcion," +
                            " sum(tsf.subtotal) as fSubtotal," +
                            " cs.iva as iPorIva," +
                            " sum(tsf.iva) as fIva," +
                            " cs.retencion as iPorRetencion," +
                            " sum(tsf.retencion) as fRetencion," +
                            " sum(tsf.total) as fTotal" +
                            " from " +
                            " tSubReferencia tsr" +
                            " join tFactura tf on tsr.idSubReferencia = tf.idSubReferencia " +
                            " join tServicioFactura tsf on tf.idFactura = tsf.idFactura" +
                            " join tProvServicioConcepto tpsc on tsf.idProvServicioConcepto = tpsc.idProvServicioConcepto " +
                            " join cServicio cs on tpsc.idServicio = cs.idServicio" +
                            " where tsr.idSubReferencia in  (select idSubReferencia from tFolioTransitorioSubReferencia where idFolioTransitorio = " + objServicio.iIdFolioT + " )" +
                            " group by cs.descripcion, cs.iva, cs.retencion";
            //obtiene lista de objetos
            string sRes = objConexion.ejecutaRecuperaObjetoLista<Servicio>(sQuery, aAtributos, lstServicio);

            //valida consulta correcta 
            if (sRes == "1")
            {
                //agregan 2 objetos a la lista para agregar subtotal y gastos comprobados 
                lstServicio.Add(oServicio);
                lstServicio.Add(oServicio);
                //respuesta de erros
                lstServicio[0].iResultado = 1;
                //mensaje de error
                lstServicio[0].sMensaje = "Servicios consultados correctamente.";
            }
            else
            {
                //respuesta de erros
                lstServicio[0].iResultado = 0;
                //mensaje de error
                lstServicio[0].sMensaje = "Error al consultar los servicios: " + sRes;
            }
        }
        catch (Exception ex)
        {
            //respuesta de erros
            lstServicio[0].iResultado = 0;
            //mensaje de error
            lstServicio[0].sMensaje = ex.Message.ToString();
        }
    }


    /// <summary>
    /// Método para consultar los servicio de la referencia tarificada
    /// </summary>
    /// <param name="objServicio"></param>
    /// <param name="lstServicio"></param>
    public void fn_ObtenerServiciosSubReferencia(Servicio objServicio, List<Servicio> lstServicio)
    {
        //instancia primer objeto
        Servicio oServicio = new Servicio();
        //agrega objeto a la lista
        lstServicio.Add(oServicio);
        try
        {
            //arreglo de atributos
            string[] aAtributos = new string[] { "sDescripcion", "fSubtotal", "iPorIva", "fIva", "iPorRetencion", "fRetencion", "fTotal" };
            //Instancia conexión
            Conexion objConexion = new Conexion();
            //inica query
            string sQuery = "select " +
                            " cs.descripcion as sDescripcion," +
                            " sum(tsf.subtotal) as fSubtotal," +
                            " cs.iva as iPorIva," +
                            " sum(tsf.iva) as fIva," +
                            " cs.retencion as iPorRetencion," +
                            " sum(tsf.retencion) as fRetencion," +
                            " sum(tsf.total) as fTotal" +
                            " from " +
                            " tSubReferencia tsr" +
                            " join tFactura tf on tsr.idSubReferencia = tf.idSubReferencia " +
                            " join tServicioFactura tsf on tf.idFactura = tsf.idFactura" +
                            " join tProvServicioConcepto tpsc on tsf.idProvServicioConcepto = tpsc.idProvServicioConcepto " +
                            " left join cServicio cs on tpsc.idServicio = cs.idServicio" +
                            " where tsr.idSubReferencia = " + objServicio.iIdReferencia + "" +
                            " group by cs.descripcion, cs.iva, cs.retencion";
            //obtiene lista de objetos
            string sRes = objConexion.ejecutaRecuperaObjetoLista<Servicio>(sQuery, aAtributos, lstServicio);

            //valida consulta correcta 
            if (sRes == "1")
            {
                //respuesta de erros
                lstServicio[0].iResultado = 1;
                //mensaje de error
                lstServicio[0].sMensaje = "Servicios consultados correctamente.";
                fn_ObtenerTotalServicios(lstServicio);
              
            }
            else
            {
                //respuesta de erros
                lstServicio[0].iResultado = 0;
                //mensaje de error
                lstServicio[0].sMensaje = "Error al consultar los servicios: " + sRes;
            }
        }
        catch (Exception ex)
        {
            //respuesta de erros
            lstServicio[0].iResultado = 0;
            //mensaje de error
            lstServicio[0].sMensaje = ex.Message.ToString();
        }
    }

    public void fn_ObtenerTotalServicios(List<Servicio> lstServicio)
    {
        Servicio oServicioAgregar = new Servicio();
        oServicioAgregar.sDescripcion = "SUBTOTAL";
         //crea contador de servicios
         int iCntServicios = 0;
         float totalSubTotal=0.0F;
         float totalIva = 0.0F;
         float totalRetencion = 0.0F;
         float totalTotal = 0.0F;
         //recorre cada uno de los servicios consultados
         foreach (Servicio oServicio in lstServicio)
         {

            
             //omite el primer servisio
             if (iCntServicios > 0)
             {
                 totalSubTotal += oServicio.fSubtotal;
                 totalIva += oServicio.fIva;
                 totalRetencion += oServicio.fRetencion;
                 totalTotal += oServicio.fTotal;

             }
             //incrementa contador
             iCntServicios++;
         }
         oServicioAgregar.fSubtotal = totalSubTotal;
         oServicioAgregar.fIva = totalIva;
         oServicioAgregar.fRetencion = totalRetencion;
         oServicioAgregar.fTotal = totalTotal;
         oServicioAgregar.iResultado = 1;
         
        

         //mensaje de error
         oServicioAgregar.sMensaje = "Servicios consultados correctamente.";
         lstServicio.Add(oServicioAgregar);

        /** oServicioAgregar = new Servicio();
         oServicioAgregar.sDescripcion = "TOTAL";
        oServicioAgregar.sto **/
     }

    /// <summary>
    ///  Método para mostrar los servicios de las referencias tarificadas
    /// </summary>
    /// <param name="objServicio"></param>
    /// <param name="lstServicio"></param>
    public void fn_ObtenerTarifaReferencia(Servicio objServicio, List<Servicio> lstServicio, int iHonorarios, int iGastosTerceros, int iImpuestos)
    {
        try
        {
            //crea contador de servicios
            int iCntServicios = 0;
            // se busca lugar para poner linea
            int penultimoElemento = lstServicio.Count()-2;
            int ultimoElemento = lstServicio.Count() - 1;
            //inicia div  
            string sDiv = "";
            fTImporte = 0;
            fTIva = 0;
            fTRetencion = 0;
            fTotalFinal = 0;
            string sBorde = "style=\"border-top: 1px dashed;\"";

            //SE VALIDA SI EL TIPO DE FACTURACION ES SOLO HONORARIOS 
            if (iHonorarios == 1 && iGastosTerceros == 0 & iImpuestos == 0)
            { //solo honorarios


                //agrega servicio
                sDiv += "<div class=\"col-lg-4 col-md-4 col-sm-12 col-xs-12\">";
                sDiv += "<label>TOTAL GASTOS COMPROBADOS</label>";
                sDiv += "</div>";
                //agrega importe
                sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
               // sDiv += "<div " + sBorde + ">";
                sDiv += "<label>  " + String.Format("{0:c}", fTImporte) + "</label>";
                sDiv += "</div>";
                sDiv += "</div>";
                //agrega iva
                sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                //sDiv += "<div " + sBorde + ">";
                sDiv += "<label>  " + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + String.Format("{0:c}", fTIva) + "</label>";
                sDiv += "</div>";
                sDiv += "</div>";
                //agrega retención
                sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                //sDiv += "<div " + sBorde + ">";
                sDiv += "<label>  " + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + String.Format("{0:c}", fTRetencion) + "</label>";
                sDiv += "</div>";
                sDiv += "</div>";
                //agrega total
                sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
               // sDiv += "<div " + sBorde + ">";
                sDiv += "<label>  " + String.Format("{0:c}", fTotalFinal) + "</label>";
                sDiv += "</div>";
                sDiv += "</div>";

                //inicia lista de servicios Honorarios
                List<Servicio> lstServicioH = new List<Servicio>();
                //Método para consultar los servicio de la referencia tarificada
                objServicio.fn_ObtenerServiciosHonorarios(objServicio, lstServicioH,1);

                
                //crea contador de servicios
                int iCntServiciosH = 0;
                int ultimoElementoH = lstServicioH.Count() - 1;

                //valida consulta correcta
                if (lstServicioH[0].iResultado == 1)
                {

                    //recorre cada uno de los servicios de Honorarios consultados
                    foreach (Servicio oServicioH in lstServicioH)
                    {

                        //omite el primer servisio
                        if (iCntServiciosH > 0)
                        {
                            if (iCntServiciosH == ultimoElementoH)
                            {

                                //agrega servicio
                                sDiv += "<div class=\"col-lg-4 col-md-4 col-sm-12 col-xs-12\">";
                                sDiv += "<label>SUBTOTAL</label>";
                                sDiv += "</div>";
                                //agrega importe
                                sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                                sDiv += "<div " + sBorde + ">";
                                sDiv += "<label>  " + String.Format("{0:c}", fTImporte) + "</label>";
                                sDiv += "</div>";
                                sDiv += "</div>";
                                //agrega iva
                                sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                                sDiv += "<div " + sBorde + ">";
                                sDiv += "<label>  " + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + String.Format("{0:c}", fTIva) + "</label>";
                                sDiv += "</div>";
                                sDiv += "</div>";
                                //agrega retención
                                sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                                sDiv += "<div " + sBorde + ">";
                                sDiv += "<label>  " + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + String.Format("{0:c}", fTRetencion) + "</label>";
                                sDiv += "</div>";
                                sDiv += "</div>";
                                //agrega total
                                sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                                sDiv += "<div " + sBorde + ">";
                                sDiv += "<label>  " + String.Format("{0:c}", fTotalFinal) + "</label>";
                                sDiv += "</div>";
                                sDiv += "</div>";

                            }
                            else
                            {

                                //agrega servicio
                                sDiv += "<div class=\"col-lg-4 col-md-4 col-sm-12 col-xs-12\">";
                                sDiv += "<label>" + oServicioH.sDescripcionH + "</label>";
                                sDiv += "</div>";
                                //agrega importe
                                sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                                // sDiv += "<div " + sBorde + ">";
                                sDiv += "<label> " + String.Format("{0:c}", 0) + "</label>";
                                sDiv += "</div>";
                                // sDiv += "</div>";
                                //agrega iva
                                sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                                // sDiv += "<div " + sBorde + ">";
                                sDiv += "<label> " + oServicioH.iPorIvaH + "% &nbsp;&nbsp;&nbsp;" + String.Format("{0:c}", 0) + "</label>";
                                sDiv += "</div>";
                                // sDiv += "</div>";
                                //agrega retención
                                sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                                // sDiv += "<div " + sBorde + ">";
                                sDiv += "<label>  " + oServicioH.iPorRetencionH + "% &nbsp;&nbsp;&nbsp;" + String.Format("{0:c}", 0) + "</label>";
                                sDiv += "</div>";
                                //sDiv += "</div>";
                                //agrega total
                                sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                                sDiv += "<label>  " + String.Format("{0:c}", 0) + "</label>";
                                sDiv += "</div>";
                            }

                            // llama Funcion para fn_plasmarUltimosResultados para descuento y eso
                            if (iCntServiciosH == ultimoElementoH)
                            {
                                oServicioH.iIdReferencia = objServicio.iIdReferencia;
                                oServicioH.iIdFolioT = objServicio.iIdFolioT;
                                oServicioH.fTotalFinal = objServicio.fTotalFinal;
                                sDiv += fn_plasmarUltimosResultados(oServicioH);

                            }
                        }
                        //incrementa contador
                        iCntServiciosH++;

                    }

                }
            }
            else 
            { //otro

                //recorre cada uno de los servicios consultados
                foreach (Servicio oServicio in lstServicio)
                {

                    fTImporte = fTImporte + oServicio.fSubtotal;
                    fTIva = fTIva + oServicio.fIva;
                    fTRetencion = fTRetencion + oServicio.fRetencion;
                    fTotalFinal = fTotalFinal + oServicio.fTotal;


                    
                    //omite el primer servisio
                    if (iCntServicios > 0)
                    {


                        if (iCntServicios == penultimoElemento)
                        {

                            //agrega servicio
                            sDiv += "<div class=\"col-lg-4 col-md-4 col-sm-12 col-xs-12\">";
                            sDiv += "<label>TOTAL GASTOS COMPROBADOS</label>";
                            sDiv += "</div>";
                            //agrega importe
                            sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                            sDiv += "<div " + sBorde + ">";
                            sDiv += "<label>  " + String.Format("{0:c}", fTImporte) + "</label>";
                            sDiv += "</div>";
                            sDiv += "</div>";
                            //agrega iva
                            sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                            sDiv += "<div " + sBorde + ">";
                            sDiv += "<label>  " + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + String.Format("{0:c}", fTIva) + "</label>";
                            sDiv += "</div>";
                            sDiv += "</div>";
                            //agrega retención
                            sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                            sDiv += "<div " + sBorde + ">";
                            sDiv += "<label>  " + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + String.Format("{0:c}", fTRetencion) + "</label>";
                            sDiv += "</div>";
                            sDiv += "</div>";
                            //agrega total
                            sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                            sDiv += "<div " + sBorde + ">";
                            sDiv += "<label>  " + String.Format("{0:c}", fTotalFinal) + "</label>";
                            sDiv += "</div>";
                            sDiv += "</div>";


                            /*Se obtienen los servicios de Honorarios*/

                            if (iHonorarios == 1) //si el tipo de facturacion contiene Honorarios
                            {
                                //inicia lista de servicios Honorarios
                                List<Servicio> lstServicioH = new List<Servicio>();
                                //Método para consultar los servicio de la referencia tarificada
                                objServicio.fn_ObtenerServiciosHonorarios(objServicio, lstServicioH, 0);

                                //crea contador de servicios
                                int iCntServiciosH = 0;


                                //valida consulta correcta
                                if (lstServicioH[0].iResultado == 1)
                                {

                                    //recorre cada uno de los servicios de Honorarios consultados
                                    foreach (Servicio oServicioH in lstServicioH)
                                    {

                                        //omite el primer servisio
                                        if (iCntServiciosH > 0)
                                        {

                                            //agrega servicio
                                            sDiv += "<div class=\"col-lg-4 col-md-4 col-sm-12 col-xs-12\">";
                                            sDiv += "<label>" + oServicioH.sDescripcionH + "</label>";
                                            sDiv += "</div>";
                                            //agrega importe
                                            sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                                            // sDiv += "<div " + sBorde + ">";
                                            sDiv += "<label> " + String.Format("{0:c}", 0) + "</label>";
                                            sDiv += "</div>";
                                            // sDiv += "</div>";
                                            //agrega iva
                                            sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                                            // sDiv += "<div " + sBorde + ">";
                                            sDiv += "<label> " + oServicioH.iPorIvaH + "% &nbsp;&nbsp;&nbsp;" + String.Format("{0:c}", 0) + "</label>";
                                            sDiv += "</div>";
                                            // sDiv += "</div>";
                                            //agrega retención
                                            sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                                            // sDiv += "<div " + sBorde + ">";
                                            sDiv += "<label>  " + oServicioH.iPorRetencionH + "% &nbsp;&nbsp;&nbsp;" + String.Format("{0:c}", 0) + "</label>";
                                            sDiv += "</div>";
                                            //sDiv += "</div>";
                                            //agrega total
                                            sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                                            sDiv += "<label>  " + String.Format("{0:c}", 0) + "</label>";
                                            sDiv += "</div>";

                                        }
                                        //incrementa contador
                                        iCntServiciosH++;

                                    }

                                }

                            }


                        }
                        else if (iCntServicios == ultimoElemento)
                        {

                            //agrega servicio
                            sDiv += "<div class=\"col-lg-4 col-md-4 col-sm-12 col-xs-12\">";
                            sDiv += "<label>SUBTOTAL</label>";
                            sDiv += "</div>";
                            //agrega importe
                            sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                            sDiv += "<div " + sBorde + ">";
                            sDiv += "<label>  " + String.Format("{0:c}", fTImporte) + "</label>";
                            sDiv += "</div>";
                            sDiv += "</div>";
                            //agrega iva
                            sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                            sDiv += "<div " + sBorde + ">";
                            sDiv += "<label>  " + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + String.Format("{0:c}", fTIva) + "</label>";
                            sDiv += "</div>";
                            sDiv += "</div>";
                            //agrega retención
                            sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                            sDiv += "<div " + sBorde + ">";
                            sDiv += "<label>  " + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + String.Format("{0:c}", fTRetencion) + "</label>";
                            sDiv += "</div>";
                            sDiv += "</div>";
                            //agrega total
                            sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                            sDiv += "<div " + sBorde + ">";
                            sDiv += "<label>  " + String.Format("{0:c}", fTotalFinal) + "</label>";
                            sDiv += "</div>";
                            sDiv += "</div>";

                        }
                        else
                        {

                            //agrega servicio
                            sDiv += "<div class=\"col-lg-4 col-md-4 col-sm-12 col-xs-12\">";
                            sDiv += "<label>" + oServicio.sDescripcion + "</label>";
                            sDiv += "</div>";
                            //agrega importe
                            sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                            // sDiv += "<div " + sBorde + ">";
                            sDiv += "<label> " + String.Format("{0:c}", oServicio.fSubtotal) + "</label>";
                            sDiv += "</div>";
                            // sDiv += "</div>";
                            //agrega iva
                            sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                            // sDiv += "<div " + sBorde + ">";
                            sDiv += "<label> " + oServicio.iPorIva + "% &nbsp;&nbsp;&nbsp;" + String.Format("{0:c}", oServicio.fIva) + "</label>";
                            sDiv += "</div>";
                            // sDiv += "</div>";
                            //agrega retención
                            sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                            // sDiv += "<div " + sBorde + ">";
                            sDiv += "<label>  " + oServicio.iPorRetencion + "% &nbsp;&nbsp;&nbsp;" + String.Format("{0:c}", oServicio.fRetencion) + "</label>";
                            sDiv += "</div>";
                            //sDiv += "</div>";
                            //agrega total
                            sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                            sDiv += "<label>  " + String.Format("{0:c}", oServicio.fTotal) + "</label>";
                            sDiv += "</div>";
                            // sDiv += "</div>";

                        }

                        // llama Funcion para fn_plasmarUltimosResultados para descuento y eso
                        if (iCntServicios == ultimoElemento)
                        {
                            oServicio.iIdReferencia = objServicio.iIdReferencia;
                            oServicio.iIdFolioT = objServicio.iIdFolioT;
                            oServicio.fTotalFinal = objServicio.fTotalFinal;
                            sDiv += fn_plasmarUltimosResultados(oServicio);

                        }

                    }
                    //incrementa contador
                    iCntServicios++;

                }

            }

            //cierra div
            sDiv += "";
            //respuesta de erros
            objServicio.iResultado = 1;
            //mensaje de error
            objServicio.sMensaje = "Datos consultados correctamente.";
            //agrega respuesta
            objServicio.sResultado = sDiv;

        }
        catch (Exception ex)
        {
            //respuesta de erros
            objServicio.iResultado = 0;
            //mensaje de error
            objServicio.sMensaje = ex.Message.ToString();
        }
    }

        /// <summary>
      ///  Método para mostrar los servicios de las referencias tarificadas
    /// </summary>
    /// <param name="objServicio"></param>
    /// <param name="lstServicio"></param>
    public void fn_ObtenerTarifaReferenciaPNormal(Servicio objServicio, List<Servicio> lstServicio)
    {
        try
        {
            //crea contador de servicios
            int iCntServicios = 0;
            // se busca lugar para poner linea
            int penultimoElemento = lstServicio.Count()-2;
            //inicia div  
            string sDiv = "";
            //recorre cada uno de los servicios consultados
            foreach (Servicio oServicio in lstServicio)
            {

                string sBorde = "style=\"border-bottom: 1px dashed;\"";
                //omite el primer servisio
                if (iCntServicios > 0)
                {
                  
                    
                    if (lstServicio[penultimoElemento].Equals(oServicio))
                    {
                          
                    //agraga servicio
                    sDiv += "<div class=\"col-lg-4 col-md-4 col-sm-12 col-xs-12\">";
                    sDiv += "<label>" + oServicio.sDescripcion + "</label>";
                    sDiv += "</div>";
                    //agraga importe
                    sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                    sDiv += "<div " + sBorde + ">";
                    sDiv += "<label>  " + String.Format("{0:c}",oServicio.fSubtotal) + "</label>";
                    sDiv += "</div>";
                    sDiv += "</div>";
                    //agrega iva
                    sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                    sDiv += "<div " + sBorde + ">";
                    sDiv += "<label>  " + String.Format("{0:c}",oServicio.fIva) + "</label>";
                    sDiv += "</div>";
                    sDiv += "</div>";
                    //agrega retención
                    sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                    sDiv += "<div " + sBorde + ">";
                    sDiv += "<label>  " + String.Format("{0:c}",oServicio.fRetencion) + "</label>";
                    sDiv += "</div>";
                    sDiv += "</div>";
                    //agraga total
                        sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                        sDiv += "<div " + sBorde + ">";
                        sDiv += "<label>  " + String.Format("{0:c}",oServicio.fTotal) + "</label>";
                        sDiv += "</div>";
                        sDiv += "</div>";
                        
                    
                    
                    }else{

                    //agraga servicio
                    sDiv += "<div class=\"col-lg-4 col-md-4 col-sm-12 col-xs-12\">";
                    sDiv += "<label>" + oServicio.sDescripcion + "</label>";
                    sDiv += "</div>";
                    //agraga importe
                    sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                   // sDiv += "<div " + sBorde + ">";
                    sDiv += "<label>  " + String.Format("{0:c}",oServicio.fSubtotal) + "</label>";
                    sDiv += "</div>";
                   // sDiv += "</div>";
                    //agrega iva
                    sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                   // sDiv += "<div " + sBorde + ">";
                    sDiv += "<label>  " + String.Format("{0:c}",oServicio.fIva) + "</label>";
                    sDiv += "</div>";
                   // sDiv += "</div>";
                    //agrega retención
                    sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                   // sDiv += "<div " + sBorde + ">";
                    sDiv += "<label>  " + String.Format("{0:c}",oServicio.fRetencion) + "</label>";
                    sDiv += "</div>";
                    //sDiv += "</div>";
                    //agraga total
                        sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
                        sDiv += "<label>  " + String.Format("{0:c}",oServicio.fTotal) + "</label>";
                        sDiv += "</div>";
                       // sDiv += "</div>";

                       
                    }

                    // llama Funcion para fn_plasmarUltimosResultados para descuento y eso
                    if (lstServicio[penultimoElemento + 1].Equals(oServicio)) {
                        oServicio.iIdReferencia = objServicio.iIdReferencia;
                        sDiv += fn_plasmarUltimosResultadosPNormal(oServicio);
                       
                    }
                    
                    
 
                }
                //incrementa contador
                iCntServicios++;


            }


            //cierra div
            sDiv += "";
            //respuesta de erros
            objServicio.iResultado = 1;
            //mensaje de error
            objServicio.sMensaje = "Servicios consultados correctamente.";
            //agrega respuesta
            objServicio.sResultado = sDiv;

        }
        catch (Exception ex)
        {
            //respuesta de erros
            objServicio.iResultado = 0;
            //mensaje de error
            objServicio.sMensaje = ex.Message.ToString();
        }
    }
    
    /// <summary>
    ///  metodo para plasmar los resultados totales de la proforma
    /// </summary>
    /// <param name="objServicio"></param>
    /// <returns></returns>

    public string fn_plasmarUltimosResultados(Servicio objServicio)
    {
        float fTotalFinal = objServicio.fTotalFinal;
        //Metodo para consultar los totales 
        Servicio oServicio = fn_agregarTotalesCalcularT(objServicio);

        //Método para consultar los datos de la mercancia de la referencia tarificada
        Servicio oServicioP = fn_ObtenerInfoPedimento(objServicio);

        string sDiv = "";
        //total
        sDiv += "<div class=\"col-lg-2 col-lg-offset-8 col-md-2 col-md-offset-8 col-sm-12 col-xs-12\" style=\"margin-top:40px;\">";
        sDiv += "<label> TOTAL </label>";
        sDiv += "</div>";
        sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\" style=\"margin-top:40px;\">";
        sDiv += "<label>  " + String.Format("{0:c}", fTotalFinal) + "</label>";
        sDiv += "</div>";

        //anticipo
        sDiv += "<div class=\"col-lg-2 col-lg-offset-8 col-md-2 col-md-offset-8 col-sm-12 col-xs-12\">";
        sDiv += "<label> [-] ANTICIPOS  </label>";
        sDiv += "</div>";
        sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
        sDiv += "<label>  " + String.Format("{0:c}", oServicio.fAnticipo) + "</label>";
        sDiv += "</div>";

        //saldo neto
        sDiv += "<div class=\"col-lg-2 col-lg-offset-8 col-md-2 col-md-offset-8 col-sm-12 col-xs-12\">";
        sDiv += "<label> SALDO NETO  </label>";
        sDiv += "</div>";
        sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
        sDiv += "<label>  " + String.Format("{0:c}", oServicio.fSaldoNeto) + "</label>"; //se resta el anticipo 
        sDiv += "</div>";

        //borde superior de tabla 
        sDiv += "<div style=\"border-top: 1px dashed;\">";
        sDiv += "</div>";
        /******* Tabla de datos pedimento*****/
        float fTarifaOficial = oServicioP.fValorAduana + fTotalFinal + oServicioP.fImpuestosPagados + oServicioP.fImpuestosAfianzados;

        sDiv += "<div class=\"row\" style=\"padding-left: 16px;\">";
        //agraga servicio
        sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\" style=\"border-top: 1px dashed;\">";
        sDiv += "<label>VALOR EN ADUANAS</label>";
        sDiv += "</div>";
        //agraga importe
        sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\" style=\"border-top: 1px dashed;\">";
        // sDiv += "<div " + sBorde + ">";
        sDiv += "<label>&nbsp;&nbsp;" + String.Format("{0:c}", oServicioP.fValorAduana) + "</label>";
        sDiv += "</div>";
        sDiv += "</div>";

        sDiv += "<div class=\"row\" style=\"padding-left: 16px;\">";
        //agraga servicio
        sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
        sDiv += "<label>GTOS COMPROBADOS</label>";
        sDiv += "</div>";
        //agraga importe
        sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
        // sDiv += "<div " + sBorde + ">";
        sDiv += "<label>&nbsp;&nbsp;" + String.Format("{0:c}", fTotalFinal) + "</label>";
        sDiv += "</div>";
        sDiv += "</div>";

        sDiv += "<div class=\"row\" style=\"padding-left: 16px;\">";
        //agraga servicio
        sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
        sDiv += "<label>IMPUESTOS PAGADOS</label>";
        sDiv += "</div>";
        //agraga importe
        sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
        // sDiv += "<div " + sBorde + ">";
        sDiv += "<label>&nbsp;&nbsp;" + String.Format("{0:c}", oServicioP.fImpuestosPagados) + "</label>";
        sDiv += "</div>";
        sDiv += "</div>";

        sDiv += "<div class=\"row\" style=\"padding-left: 16px;\">";
        //agraga servicio
        sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
        sDiv += "<label>IMPUESTOS AFIANZADOS</label>";
        sDiv += "</div>";
        //agraga importe
        sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\" style=\"border-bottom: 1px dashed;\">";
        // sDiv += "<div " + sBorde + ">";
        sDiv += "<label>&nbsp;&nbsp;" + String.Format("{0:c}", oServicioP.fImpuestosAfianzados) + "</label>";
        sDiv += "</div>";
        sDiv += "</div>";

        sDiv += "<div class=\"row\" style=\"padding-left: 16px;\">";
        //agraga servicio
        sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\" style=\"border-bottom: 1px dashed;\">";
        sDiv += "<label>S/TARIFA OFICIAL</label>";
        sDiv += "</div>";
        //agraga importe
        sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\" style=\"border-bottom: 1px dashed;\">";
        // sDiv += "<div " + sBorde + ">";
        sDiv += "<label>&nbsp;&nbsp;" + String.Format("{0:c}", fTarifaOficial) + "</label>";
        sDiv += "</div>";
        sDiv += "</div>";


        /******* Información Pie de Pagina *****/
        sDiv += "<div id=\"hdvPlanta\" class=\"col-xs-6 col-xs-offset-6 col-sm-6 col-sm-offset-6 col-md-6 col-md-offset-3 panel-body text-center\" style=\"left: -596px;\">";
        sDiv += "<label>Planta: </label><label id=\"hlblPlanta2\"></label>";
        sDiv += "</div>";
        sDiv += "<div class=\"col-xs-6 col-xs-offset-6 col-sm-6 col-sm-offset-6 col-md-6 col-md-offset-3 panel-body text-center\" style=\"left: -445px;padding-left: 0px;\">";
        sDiv += "<label style=\"font-size: x-small;\">**EL PAGO DE LA CONTRA PRESTACION SE HACE EN UNA SOLA EXHIBICION**</label>";
        sDiv += "</div>";

        sDiv += "<div class=\"col-xs-6 col-xs-offset-6 col-sm-6 col-sm-offset-6 col-md-6 col-md-offset-3 panel-body text-center\" style=\"margin-top:30px;\">";
        sDiv += "<label>" + oServicio.sNumeroNombreTotal + " <br/>COMPROBANTE EXPEDIDO DE CONFORMIDAD CON EL ART. 84 DE LA LISR Y DEMAS DISPOSICIONES FISCALES</label>";
        sDiv += "</div>";

        return sDiv;

    }


    /// <summary>
    ///  metodo para plasmar los resultados totales de la proforma
    /// </summary>
    /// <param name="objServicio"></param>
    /// <returns></returns>

    public string fn_plasmarUltimosResultadosPNormal(Servicio objServicio)
    {

        Servicio oServicio = fn_agregarTotalesPNormal(objServicio);
        string sDiv = "";
        sDiv += "<div class=\"col-lg-2 col-lg-offset-8 col-md-2 col-md-offset-8 col-sm-12 col-xs-12\" style=\"margin-top:40px;\">";
        sDiv += "<label> TOTAL </label>";
        sDiv += "</div>";
        //agraga total
        sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\" style=\"margin-top:40px;\">";
        sDiv += "<label>  " + String.Format("{0:c}", oServicio.fSubtotal) + "</label>";
        sDiv += "</div>";


        sDiv += "<div class=\"col-lg-2 col-lg-offset-8 col-md-2 col-md-offset-8 col-sm-12 col-xs-12\">";
        sDiv += "<label> [-] ANTICIPOS  </label>";
        sDiv += "</div>";
        //agraga anticipo
        sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
        sDiv += "<label>  " + String.Format("{0:c}", oServicio.fAnticipo) + "</label>";
        sDiv += "</div>";

        sDiv += "<div class=\"col-lg-2 col-lg-offset-8 col-md-2 col-md-offset-8 col-sm-12 col-xs-12\">";
        sDiv += "<label> SALDO NETO  </label>";
        sDiv += "</div>";
        //agraga saldo neto
        sDiv += "<div class=\"col-lg-2 col-md-2 col-sm-12 col-xs-12\">";
        sDiv += "<label>  " + String.Format("{0:c}", oServicio.fTotal) + "</label>";
        sDiv += "</div>";

        sDiv += "<div class=\"col-xs-6 col-xs-offset-6 col-sm-6 col-sm-offset-6 col-md-6 col-md-offset-3 panel-body text-center\" style=\"margin-top:30px;\">";
        sDiv += "<label>" + oServicio.sNumeroNombreTotal + " <br/>COMPROBANTE EXPEDIDO DE CONFORMIDAD CON EL ART. 84 DE LA LISR Y DEMAS DISPOSICIONES FISCALES</label>";
        sDiv += "</div>";

        return sDiv;

    }


    /// <summary>
    /// metodo para agregar la seccion de resultados totales
    /// </summary>
    /// <param name="objServicio"></param>
    public Servicio fn_agregarTotales(Servicio objServicio)
    {
        // se crea instancia
        Servicio oServicio = new Servicio();
       
        try
        {
           
            //arreglo de atributos
            string[] aAtributos = new string[] { "fAnticipo" };
            //Instancia conexión
            Conexion objConexion = new Conexion();
            //inica query
            string sQuery = "select montoTotal as fAnticipo from tSolicitudTransferencia as tst join tSubReferencia as tsr on tst.idSubreferencia=tsr.idSubReferencia where tsr.idSubReferencia = " + objServicio.iIdReferencia;
                            
            //obtiene lista de objetos
            string sRes = objConexion.ejecutaRecuperaObjeto(sQuery,aAtributos,oServicio);

            //valida consulta correcta 
            if (sRes == "1")
            {
                oServicio.fSaldoNeto = objServicio.fTotalFinal - oServicio.fAnticipo;
                oServicio.sNumeroNombreTotal = fn_ObtenerNumeroLetras(oServicio.fSaldoNeto);

                //respuesta de erros
                oServicio.iResultado = 1;
                //mensaje de error
                oServicio.sMensaje = "Datos consultados correctamente.";
                
            }
            else
            {
                //respuesta de erros
                oServicio.iResultado = 0;
                //mensaje de error
                oServicio.sMensaje = "Error al consultar los Datos: " + sRes;
            }
           
        }
        catch (Exception ex)
        {
            //respuesta de erros
            oServicio.iResultado = 0;
            //mensaje de error
            oServicio.sMensaje = ex.Message.ToString();
        }
        return oServicio;
    
    }

    /// <summary>
    /// metodo para agregar la seccion de resultados totales
    /// </summary>
    /// <param name="objServicio"></param>
    public Servicio fn_agregarTotalesCalcularT(Servicio objServicio)
    {
        // se crea instancia
        Servicio oServicio = new Servicio();

        try
        {

            //arreglo de atributos
            string[] aAtributos = new string[] { "fAnticipo" };
            //Instancia conexión
            Conexion objConexion = new Conexion();
            //inica query
            string sQuery = " select sum(fMonto) as fAnticipo " +
                            " from v_ListaAnticiposFolioTransitorio " +
                            " where idSubReferencia in  (select idSubReferencia from tFolioTransitorioSubReferencia where idFolioTransitorio = " + objServicio.iIdFolioT + ")";

            //obtiene lista de objetos
            string sRes = objConexion.ejecutaRecuperaObjeto(sQuery, aAtributos, oServicio);

            //valida consulta correcta 
            if (sRes == "1")
            {
                if (objServicio.fTotalFinal > oServicio.fAnticipo)
                {
                    oServicio.fSaldoNeto = objServicio.fTotalFinal - oServicio.fAnticipo;
                    oServicio.sNumeroNombreTotal = fn_ObtenerNumeroLetras(oServicio.fSaldoNeto);
                }
                else {
                    oServicio.fSaldoNeto = objServicio.fTotalFinal;
                    oServicio.sNumeroNombreTotal = fn_ObtenerNumeroLetras(oServicio.fSaldoNeto);
                }
               

                //respuesta de erros
                oServicio.iResultado = 1;
                //mensaje de error
                oServicio.sMensaje = "Datos consultados correctamente.";

            }
            else
            {
                //respuesta de erros
                oServicio.iResultado = 0;
                //mensaje de error
                oServicio.sMensaje = "Error al consultar los Datos: " + sRes;
            }

        }
        catch (Exception ex)
        {
            //respuesta de erros
            oServicio.iResultado = 0;
            //mensaje de error
            oServicio.sMensaje = ex.Message.ToString();
        }
        return oServicio;

    }


    
    /// <summary>
    /// metodo para agregar la seccion de resultados totales
    /// </summary>
    /// <param name="objServicio"></param>
    public Servicio fn_agregarTotalesPNormal(Servicio objServicio)
    {
        // se crea instancia
        Servicio oServicio = new Servicio();

        try
        {

            //arreglo de atributos
            string[] aAtributos = new string[] { "fAnticipo" };
            //Instancia conexión
            Conexion objConexion = new Conexion();
            //inica query
            string sQuery = "select montoTotal as fAnticipo from tSolicitudTransferencia as tst join tSubReferencia as tsr on tst.idSubreferencia=tsr.idSubReferencia where tsr.idSubReferencia = " + objServicio.iIdReferencia;

            //obtiene lista de objetos
            string sRes = objConexion.ejecutaRecuperaObjeto(sQuery, aAtributos, oServicio);

            //valida consulta correcta 
            if (sRes == "1")
            {
                oServicio.fSubtotal = objServicio.fTotal;

                oServicio.fTotal = objServicio.fTotal - oServicio.fAnticipo;
                oServicio.sNumeroNombreTotal = fn_ObtenerNumeroLetras(oServicio.fTotal);

                //respuesta de erros
                oServicio.iResultado = 1;
                //mensaje de error
                oServicio.sMensaje = "Servicios consultados correctamente.";

            }
            else
            {
                //respuesta de erros
                oServicio.iResultado = 0;
                //mensaje de error
                oServicio.sMensaje = "Error al consultar los servicios: " + sRes;
            }


        }
        catch (Exception ex)
        {
            //respuesta de erros
            oServicio.iResultado = 0;
            //mensaje de error
            oServicio.sMensaje = ex.Message.ToString();
        }
        return oServicio;

    }

    public string fn_ObtenerNumeroLetras(float num)
    {
        string res, dec = "";
        Int64 entero;
        int decimales;
        double nro;

        try
        {
            nro = Convert.ToDouble(num);
        }
        catch
        {
            return "";
        }

        entero = Convert.ToInt64(Math.Truncate(nro));
        decimales = Convert.ToInt32(Math.Round((nro - entero) * 100, 2));
        if (decimales > 0)
        {
            dec = " PESOS " + decimales.ToString() + "/100 M.N.";
        }

        res = toText(Convert.ToDouble(entero)) + dec;
        return res;
    }

    private string toText(double value)
    {
        string Num2Text = "";
        value = Math.Truncate(value);
        if (value == 0) Num2Text = "CERO";
        else if (value == 1) Num2Text = "UNO";
        else if (value == 2) Num2Text = "DOS";
        else if (value == 3) Num2Text = "TRES";
        else if (value == 4) Num2Text = "CUATRO";
        else if (value == 5) Num2Text = "CINCO";
        else if (value == 6) Num2Text = "SEIS";
        else if (value == 7) Num2Text = "SIETE";
        else if (value == 8) Num2Text = "OCHO";
        else if (value == 9) Num2Text = "NUEVE";
        else if (value == 10) Num2Text = "DIEZ";
        else if (value == 11) Num2Text = "ONCE";
        else if (value == 12) Num2Text = "DOCE";
        else if (value == 13) Num2Text = "TRECE";
        else if (value == 14) Num2Text = "CATORCE";
        else if (value == 15) Num2Text = "QUINCE";
        else if (value < 20) Num2Text = "DIECI" + toText(value - 10);
        else if (value == 20) Num2Text = "VEINTE";
        else if (value < 30) Num2Text = "VEINTI" + toText(value - 20);
        else if (value == 30) Num2Text = "TREINTA";
        else if (value == 40) Num2Text = "CUARENTA";
        else if (value == 50) Num2Text = "CINCUENTA";
        else if (value == 60) Num2Text = "SESENTA";
        else if (value == 70) Num2Text = "SETENTA";
        else if (value == 80) Num2Text = "OCHENTA";
        else if (value == 90) Num2Text = "NOVENTA";
        else if (value < 100) Num2Text = toText(Math.Truncate(value / 10) * 10) + " Y " + toText(value % 10);
        else if (value == 100) Num2Text = "CIEN";
        else if (value < 200) Num2Text = "CIENTO " + toText(value - 100);
        else if ((value == 200) || (value == 300) || (value == 400) || (value == 600) || (value == 800)) Num2Text = toText(Math.Truncate(value / 100)) + "CIENTOS";
        else if (value == 500) Num2Text = "QUINIENTOS";
        else if (value == 700) Num2Text = "SETECIENTOS";
        else if (value == 900) Num2Text = "NOVECIENTOS";
        else if (value < 1000) Num2Text = toText(Math.Truncate(value / 100) * 100) + " " + toText(value % 100);
        else if (value == 1000) Num2Text = "MIL";
        else if (value < 2000) Num2Text = "MIL " + toText(value % 1000);
        else if (value < 1000000)
        {
            Num2Text = toText(Math.Truncate(value / 1000)) + " MIL";
            if ((value % 1000) > 0) Num2Text = Num2Text + " " + toText(value % 1000);
        }

        else if (value == 1000000) Num2Text = "UN MILLON";
        else if (value < 2000000) Num2Text = "UN MILLON " + toText(value % 1000000);
        else if (value < 1000000000000)
        {
            Num2Text = toText(Math.Truncate(value / 1000000)) + " MILLONES ";
            if ((value - Math.Truncate(value / 1000000) * 1000000) > 0) Num2Text = Num2Text + " " + toText(value - Math.Truncate(value / 1000000) * 1000000);
        }

        else if (value == 1000000000000) Num2Text = "UN BILLON";
        else if (value < 2000000000000) Num2Text = "UN BILLON " + toText(value - Math.Truncate(value / 1000000000000) * 1000000000000);

        else
        {
            Num2Text = toText(Math.Truncate(value / 1000000000000)) + " BILLONES";
            if ((value - Math.Truncate(value / 1000000000000) * 1000000000000) > 0) Num2Text = Num2Text + " " + toText(value - Math.Truncate(value / 1000000000000) * 1000000000000);
        }
        return Num2Text;

    }

    /// <summary>
    /// Método para consultar los datos de Pedimento
    /// </summary>
    /// <param name="objServicio"></param>
    public Servicio fn_ObtenerInfoPedimento(Servicio objServicio)
    {
        // se crea instancia
        Servicio oServicioP = new Servicio();

        try
        {

            //arreglo de atributos
            string[] aAtributos = new string[] { "fValorAduana", "fImpuestosPagados", "fImpuestosAfianzados" };
            //Instancia conexión
            Conexion objConexion = new Conexion();
            //inica query
            string sQuery = " select SUM(valorAduana) as fValorAduana, SUM(impPagados) as fImpuestosPagados, SUM(impAfianzados) as fImpuestosAfianzados from tPedimento " +
                            " where  idSubReferencia in  (select idSubReferencia from tFolioTransitorioSubReferencia where idFolioTransitorio = " + objServicio.iIdFolioT + " )";

            //obtiene lista de objetos
            string sRes = objConexion.ejecutaRecuperaObjeto(sQuery, aAtributos, oServicioP);

            //valida consulta correcta 
            if (sRes == "1")
            {
                
                //respuesta de erros
                oServicioP.iResultado = 1;
                //mensaje de error
                oServicioP.sMensaje = "Servicios consultados correctamente.";

            }
            else
            {
                //respuesta de erros
                oServicioP.iResultado = 0;
                //mensaje de error
                oServicioP.sMensaje = "Error al consultar los servicios: " + sRes;
            }

        }
        catch (Exception ex)
        {
            //respuesta de erros
            oServicioP.iResultado = 0;
            //mensaje de error
            oServicioP.sMensaje = ex.Message.ToString();
        }
        return oServicioP;

    }

    /// <summary>
    /// Método para consultar los servicio de la referencia tarificada
    /// </summary>
    /// <param name="objServicio"></param>
    /// <param name="lstServicio"></param>
    public void fn_ObtenerServiciosHonorarios(Servicio objServicio, List<Servicio> lstServicioH, int iNum)
    {
        //instancia primer objeto
        Servicio oServicioH = new Servicio();
        //agrega objeto a la lista
        lstServicioH.Add(oServicioH);
        try
        {
            //arreglo de atributos
            string[] aAtributos = new string[] { "sDescripcionH", "iPorIvaH", "iPorRetencionH" };
            //Instancia conexión
            Conexion objConexion = new Conexion();
            //inica query
            string sQuery = " select descripcion as sDescripcionH, iva as iPorIvaH, retencion as iPorRetencionH " +
                            " from tTarifaReferencia tTR " +
                            " inner join tConfiguracionTarifa tCT on tCT.idConfTarifa = tTR.idConfTarifa " +
                            " inner join cServicio cS on cS.idServicio = tCT.idServicio " +
                            " where idFolioSubReferencia in  (select idFolioSubReferencia from tFolioTransitorioSubReferencia where idSubReferencia in " +
                            " (select idSubReferencia from tFolioTransitorioSubReferencia where idFolioTransitorio = " + objServicio.iIdFolioT + " ) ) " +                           
                            " group by descripcion, iva, retencion";
            //obtiene lista de objetos
            string sRes = objConexion.ejecutaRecuperaObjetoLista<Servicio>(sQuery, aAtributos, lstServicioH);

            //valida consulta correcta 
            if (sRes == "1")
            {

                if (iNum == 1)
                {
                    lstServicioH.Add(oServicioH);
                }
                //respuesta de erros
                lstServicioH[0].iResultado = 1;
                //mensaje de error
                lstServicioH[0].sMensaje = "Datos consultados correctamente.";
            }
            else
            {
                //respuesta de erros
                lstServicioH[0].iResultado = 0;
                //mensaje de error
                lstServicioH[0].sMensaje = "Error al consultar los servicios: " + sRes;
            }
        }
        catch (Exception ex)
        {
            //respuesta de erros
            lstServicioH[0].iResultado = 0;
            //mensaje de error
            lstServicioH[0].sMensaje = ex.Message.ToString();
        }
    }

}

