using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class Proforma
{
    public Proforma()
    {

    }

    public int iIdReferencia { get; set; }
    public int iGastosTerceros { get; set; }
    public int iImpuestos { get; set; }
    public int iHonorarios { get; set; }
    public int iResultado { get; set; }
    public string sMensaje { get; set; }
    public int iIdFolioT { get; set; } 

    /// <summary>
    /// Método para generar código html para proforma pdf
    /// </summary>
    /// <param name="objProforma"></param>
    public void fn_GenerarProformaPDF(Proforma objProforma, List<Servicio> lstServicio, Cliente objCliente, Referencia objReferencia, Factura objFactura)
    {
        try
        {
            //inicia string html
            string sHtml = "";
            //inicia encabezado del reporte
            sHtml += "<!DOCTYPE html>" +
                //inicio html
                     "<html><head><title></title></head>" +
                //inicio body
                     "<body>" +
                //inicio tabla
                     "<table width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" style=\"font-family: INHERIT; font-size:6px;\" >" +
                     "<tbody>";

            //primer renglón logo y encabezado
            sHtml += "<tr>" +
                //inicio logo
                        "<td colspan=\"5\" style=\"text-align: center;\">" +
                //"<img src=\"\" alt=\"Encabezado PDF\" width=\"100%\" />" +
                        "</td>" +
                //fin logo
                //inicio encabezado
                        "<td colspan=\"15\" style=\"text-align: center;\">" +
                            "<label style=\"font-size:20px !important;\"><b style=\"font-size:20px !important;\"></b></label><br/>" +
                            "<label></label>" +
                        "</td>";
            //fin encabezado
            sHtml += "</tr>";
            //fin primer renglón

            //inicio renglón
            sHtml += "<tr>"+
                     //inicio cliente
                     "<td colspan=\"10\" style=\"text-align: left;\">" +
                         "<div>" +
                            "<label id=\"hlblRazonSocial\">"+objCliente.sRazonSocial+"</label>" +
                         "</div>" +
                         "<div>"+
                            "<label id=\"hlblRfc\">" + objCliente.sRfc + "</label>" +
                            "<label id=\"hlblCalle\">" + objCliente.sCalle + "</label>&nbsp;" +
                            "<label>No Ext </label>&nbsp;" +
                            "<label id=\"hlblNoExterior\"> " + objCliente.sNoExterior + "</label>&nbsp;" +
                            "<label>No Int </label>&nbsp;" +
                            "<label id=\"hlblNoInterior\"> " + objCliente.sNoExterior + "</label>" +
                         "</div>"+
                         "<div>"+
                            "<label id=\"hlblMunicipio\">" + objCliente.sMunicipio + "</label>" +
                            "<label>,</label>&nbsp;"+
                            "<label id=\"hlblCiudad\">" + objCliente.sCiudad + "</label>" +
                            "<label>,</label>&nbsp;"+
                            "<label id=\"hlblPais\">" + objCliente.sPais + "</label>" +
                         "</div>"+
                         "<div>"+
                            "<label>CP:&nbsp;</label>"+
                            "<label id=\"hlblCP\">" + objCliente.sCodPostal + "</label>" +
                         "</div>"+
                     "</td>" +
                     //fin cliente
                     //inicio referencia
                     "<td colspan=\"10\" style=\"text-align: right;\">" +
                        "<div>"+
                            "<label>CUENTA DE GASTOS NO:&nbsp;</label>"+
                            "<label id=\"hlbFolioFiscal\">" + objReferencia.sFolioTransitorio + "</label>" +
                        "</div>"+
                        "<div>"+
                            "<label>No/Ref:&nbsp;</label>"+
                            "<label id=\"hlblReferencia\">" + objReferencia.sNoReferenciaOpe + "</label>" +
                        "</div>"+
                        "<div>"+
                            "<label>FECHA:&nbsp;</label>"+
                            "<label id=\"hlbFecha\">" + objReferencia.sFechaAlta + "</label>" +
                        "</div>"+
                        "<div>"+
                            "<label>REGIMEN ADUANERO:&nbsp;</label>"+
                            "<label id=\"hblRegimen\">" + objReferencia.sTipoOperacion + "</label>" +
                        "</div>"+
                        "<div>"+
                            "<label>EXPEDIDA POR:&nbsp;</label>"+
                            "<label id=\"hlblExpedida\"></label>" +
                        "</div>"+
                     "</td>" +
                     //fin referencia
                    "</tr>";
                    //fin renglón

            //inicio espacio
            sHtml += "<tr><br /></tr>";

            //inicio renglón
            sHtml += "<tr>"+
                         "<td colspan=\"20\" style=\"text-align:left;\">" +
                             "<div>"+
                                 "<label>FACTURA(S):&nbsp;</label><label id=\"hlblFactura\">"+objFactura.sNoFactura+"</label><br />"+
                                 "<label>OBSERVACIONES:&nbsp;</label><label id=\"hlblObservacion\"></label><br />"+
                                 "<label>Pedimento:&nbsp;</label><label id=\"hlblPedimento\">"+objFactura.sPedimento+"</label>"+
                             "</div>"+
                         "</td>"+
                     "</tr>";
            //fin renglón

            //inicio espacio
            sHtml += "<tr><br /></tr>";

            //inicio renglón
            sHtml += "<tr>" +
                        "<td colspan=\"8\" style=\"text-align:left; color:#337ab7;\">Servicio</td>" +
                        "<td colspan=\"3\" style=\"text-align:center; color:#337ab7;\">Importe</td>" +
                        "<td colspan=\"3\" style=\"text-align:center; color:#337ab7;\">Iva</td>" +
                        "<td colspan=\"3\" style=\"text-align:center; color:#337ab7;\">Retención</td>" +
                        "<td colspan=\"3\" style=\"text-align:center; color:#337ab7;\">Total</td>" +
                     "</tr>";
            //fin renglón

            //inicio renglón
            sHtml += "<tr>";
            //recorre cada uno de los resvicios
            int iCnt = 0;
            foreach (Servicio oServicio in lstServicio)
            {
                if (iCnt > 0) {
                    sHtml += "<td colspan=\"8\" style=\"text-align:left;\">" + (!string.IsNullOrEmpty(oServicio.sDescripcion) ? oServicio.sDescripcion.ToString() : "") + "</td>" +
                             "<td colspan=\"3\" style=\"text-align:center;\"><div><div style=\"border-bottom:1px dashed;\">" + oServicio.fSubtotal.ToString() + "</div></div></td>" +
                             "<td colspan=\"3\" style=\"text-align:center;\"><div><div style=\"border-bottom:1px dashed;\">" + oServicio.fIva.ToString() + "</div></div></td>" +
                             "<td colspan=\"3\" style=\"text-align:center;\"><div><div style=\"border-bottom:1px dashed;\">" + oServicio.fRetencion.ToString() + "</div></div></td>" +
                             "<td colspan=\"3\" style=\"text-align:center;\"><div><div style=\"border-bottom:1px dashed;\">" + oServicio.fTotal.ToString() + "</div></div></td>";
                }
                iCnt++;
            }
            sHtml += "</tr>";
            //fin renglón
            
            sHtml += "</tbody>" +
                     //fin body
                     "</table>" +
                     //fin tabla
                     "</body>" +
                     //fin body
                     "</html>";
                     //fin html

            //Mensajes de erro
            objProforma.iResultado = 1;
            objProforma.sMensaje = sHtml;

        }
        catch (Exception ex)
        {
            //Mensajes de erro
            objProforma.iResultado = 0;
            objProforma.sMensaje = "Exception al crear html para proforma pdf: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para generar código html para proforma pdf
    /// </summary>
    /// <param name="objProforma"></param>
    public void fn_GenerarProformaTipoFacturacionPDF(Proforma objProforma, List<Servicio> lstServicio, Cliente objCliente, Referencia objReferencia, Factura objFactura, List<Servicio> lstDatosMercancia, List<Servicio> lstServicioH, Servicio oServicioTotales, Servicio oServicipInfoPedimento)
    {
        try
        {
            //inicia string html
            string sHtml = "";
            //inicia encabezado del reporte
            sHtml += "<!DOCTYPE html>" +
                //inicio html
                     "<html><head><title></title></head>" +
                //inicio body
                     "<body>" +

                /*****************Inicio tabla 1 información *************************/
                     "<table width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" style=\"font-family: Garamond; font-size:8px;\" >" +
                     "<tbody>";

            //primer renglón logo y encabezado
            sHtml += "<tr>" +
                //inicio logo
                        "<td colspan=\"5\" style=\"text-align: center;\">" +
                //"<img src=\"\" alt=\"Encabezado PDF\" width=\"100%\" />" +
                        "</td>" +
                //fin logo
                //inicio encabezado
                        "<td colspan=\"15\" style=\"text-align: center;\">" +
                            "<label style=\"font-size:20px !important;\"><b style=\"font-size:20px !important;\"></b></label><br/>" +
                            "<label></label>" +
                        "</td>";
            //fin encabezado
            sHtml += "</tr>";
            //fin primer renglón


            
            //inicio renglón de espacio
            sHtml += "<tr>" +
                        "<td colspan=\"8\" style=\"text-align:left;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td><br />" +
                     "</tr>";
            //fin renglón de espacio 
            //inicio renglón de espacio
            sHtml += "<tr>" +
                        "<td colspan=\"8\" style=\"text-align:left;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td><br />" +
                     "</tr>";
            //fin renglón de espacio 
            //inicio renglón de espacio
            sHtml += "<tr>" +
                        "<td colspan=\"8\" style=\"text-align:left;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td><br />" +
                     "</tr>";
            //fin renglón de espacio 
            


            //inicio renglón
            sHtml += "<tr>" +
                //inicio cliente
                     "<td colspan=\"10\" style=\"text-align: left;\">" +
                         "<div>" +
                            "<label id=\"hlblRazonSocial\">" + objCliente.sRazonSocial + "</label>" +
                         "</div>" +
                         "<div>" +
                            "<label>" + objCliente.sRfc + "</label>" +
                            "<label>" + objCliente.sCalle + "</label>&nbsp;" +
                            "<label>No Ext </label>&nbsp;" +
                            "<label> " + objCliente.sNoExterior + "</label>&nbsp;" +
                            "<label>No Int </label>&nbsp;" +
                            "<label> " + objCliente.sNoExterior + "</label>" +
                         "</div>" +
                         "<div>" +
                            "<label>" + objCliente.sMunicipio + "</label>" +
                            "<label>,</label>&nbsp;" +
                            "<label>" + objCliente.sCiudad + "</label>" +
                            "<label>,</label>&nbsp;" +
                            "<label>" + objCliente.sPais + "</label>" +
                         "</div>" +
                         "<div>" +
                            "<label>CP:&nbsp;</label>" +
                            "<label>" + objCliente.sCodPostal + "</label>" +
                         "</div>";

                    if (objProforma.iGastosTerceros == 1 && objProforma.iImpuestos == 0 && objProforma.iHonorarios == 0 || objProforma.iGastosTerceros == 0 && objProforma.iImpuestos == 1 && objProforma.iHonorarios == 0)
                       {
                         sHtml += "";
                       } else{
                    
                             sHtml += "<div>" +
                                                     "<label>RECIBIDA POR:&nbsp;</label><label id=\"hlblRecibidapor\"></label><br />" +
                                                     "<label></label>" +
                                                  "</div>";
                     }

                    if (objProforma.iGastosTerceros == 0 && objProforma.iImpuestos == 1 && objProforma.iHonorarios == 0 || objProforma.iGastosTerceros == 1 && objProforma.iImpuestos == 1 && objProforma.iHonorarios == 0)
                     {
                        sHtml += "";
                     } else{
                         sHtml += "<div>" +
                                "<label>CONOCIMIENTO EMBARQUE:&nbsp;</label><label id=\"hlblConocimientoEmbarque\"></label><br />" +
                                "<label id=\"hlblCP\"></label>" +
                             "</div>";
                    
                    }

                     if (objProforma.iGastosTerceros == 0 && objProforma.iImpuestos == 1 && objProforma.iHonorarios == 0 || objProforma.iGastosTerceros == 1 && objProforma.iImpuestos == 1 && objProforma.iHonorarios == 0)
                     {
                         sHtml += "";
                     } else{
                         sHtml += "<div>" +
                           "<label>NUMERO DE EMBARQUE:&nbsp;</label><label id=\"hlblNumeroEmbarque\"></label><br />" +
                           "<label id=\"hlblCP\"></label>" +
                        "</div>";
                     }


            
                     sHtml += "</td>" +
                //fin cliente
                //inicio referencia
                     "<td colspan=\"10\" style=\"text-align: right;\">" +
                        "<div>" +
                            "<label>CUENTA DE GASTOS NO:&nbsp;</label>" +
                            "<label id=\"hlbFolioFiscal\">" + objReferencia.sFolioTransitorio + "</label>" +
                        "</div>" +
                        "<div>" +
                            "<label>No/Ref:&nbsp;</label>" +
                            "<label id=\"hlblReferencia\">" + objReferencia.sNoReferenciaOpe + "</label>" +
                        "</div>" +
                        "<div>" +
                            "<label>FECHA:&nbsp;</label>" +
                            "<label id=\"hlbFecha\">" + objReferencia.sFechaAlta + "</label>" +
                        "</div>" +
                        "<div>" +
                            "<label>REGIMEN ADUANERO:&nbsp;</label>" +
                            "<label id=\"hblRegimen\">" + objReferencia.sTipoOperacion + "</label>" +
                        "</div>" +
                        "<div>" +
                            "<label>REEXPEDIDA POR:&nbsp;</label>" +
                            "<label id=\"hlblExpedida\">" + objReferencia .sDenominacion+ "</label>" +
                        "</div>" +
                        "<div>" +
                            "<label>TALON ADJUNTO:&nbsp;</label>" +
                            "<label id=\"hlblExpedida\">" + objReferencia.sAduana + "</label>" +
                        "</div>" +
                     "</td>" +
                //fin referencia
                    "</tr>";
            //fin renglón

            //inicio renglón
             sHtml += "<tr>" +
                          "<td colspan=\"20\" style=\"text-align:left;\">" +
                              "<div>" +
                                  "<label>FACTURA(S):&nbsp;</label><label id=\"hlblFactura\">" + objFactura.sNoFactura + "</label><br />" +
                                  "<label>OBSERVACIONES:&nbsp;</label><label id=\"hlblObservacion\">" + objFactura.sObservaciones + "</label><br />";

                               if (objProforma.iGastosTerceros == 1 && objProforma.iImpuestos == 0 && objProforma.iHonorarios == 0 || objProforma.iGastosTerceros == 0 && objProforma.iImpuestos == 1 && objProforma.iHonorarios == 0 || objProforma.iGastosTerceros == 1 && objProforma.iImpuestos == 0 && objProforma.iHonorarios == 1)
                                 {
                                   sHtml += "";
                                 } else {
                                     sHtml += "<label>PLANTA:&nbsp;</label><label id=\"hlblPlanta1\">" + objReferencia.sPlanta + "</label>&nbsp;&nbsp;";
                                 }

                              if (objProforma.iGastosTerceros == 0 && objProforma.iImpuestos == 1 && objProforma.iHonorarios == 0)
                                 {
                                  sHtml += "";
                                 } else {
                                  sHtml += "<label>PEDIMENTO NO.&nbsp;</label><label id=\"hlblPedimento\">" + objFactura.sPedimento + "</label>";
                                 }


             sHtml +=        "</div>" +
                         "</td>" +
                     "</tr>";
            //fin renglón

           /****************Fin Tabla información***************/

            //inicio renglón de espacio
            sHtml += "<tr>" +
                        "<td colspan=\"8\" style=\"text-align:left;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td><br />" +
                     "</tr>";
            //fin renglón de espacio 



           /****************Inicio Tabla Mercancia**************/

            //inicio renglón
            sHtml += "<tr>" +
                        "<td colspan=\"8\" style=\"text-align:left; color:#337ab7;\">MARCAS</td>" +
                        "<td colspan=\"3\" style=\"text-align:center; color:#337ab7;\">BULTOS</td>" +
                        "<td colspan=\"3\" style=\"text-align:center; color:#337ab7;\">CLASE</td>" +
                        "<td colspan=\"3\" style=\"text-align:center; color:#337ab7;\">DESCRIPCION</td>" +
                        "<td colspan=\"3\" style=\"text-align:center; color:#337ab7;\">PESO BRUTO</td>" +
                     "</tr>";
            //fin renglón

            //inicio renglón
            sHtml += "<tr>";
            //recorre cada uno de los resvicios
            int iCntM = 0;
            foreach (Servicio oServicioM in lstDatosMercancia)
            {
                if (iCntM > 0)
                {
                    sHtml += "<td colspan=\"8\" style=\"text-align:left;\">" + (!string.IsNullOrEmpty(oServicioM.sMarcaMercancia) ? oServicioM.sMarcaMercancia.ToString() : "") + "</td>" +
                             "<td colspan=\"3\" style=\"text-align:center;\"><div><div style=\"border-bottom:1px dashed;\">" + oServicioM.iBulto.ToString() + "</div></div></td>" +
                             "<td colspan=\"3\" style=\"text-align:center;\"><div><div style=\"border-bottom:1px dashed;\">" + oServicioM.sClaseMercancia + "</div></div></td>" +
                             "<td colspan=\"3\" style=\"text-align:center;\"><div><div style=\"border-bottom:1px dashed;\">" + oServicioM.sDescripcionMercancia + "</div></div></td>" +
                             "<td colspan=\"3\" style=\"text-align:center;\"><div><div style=\"border-bottom:1px dashed;\">" + oServicioM.iPesoBruto.ToString() + " KGS</div></div></td>";
                }
                iCntM++;
            }
            sHtml += "</tr>";
            //fin renglón

            //inicio espacio
            sHtml += "<tr><br /></tr>";

            //se declaran variables PARA TABLA SERVICIOS
                float fTImporte = 0;
                float fTIva = 0;
                float fTRetencion = 0;
                float fTotalFinal = 0;

            //se verifica si es tipo facturacion Honorarios
            if (objProforma.iHonorarios == 1 && objProforma.iGastosTerceros == 0 && objProforma.iImpuestos == 0)
            {
                //inicio renglón
                sHtml += "<tr>" +
                            "<td colspan=\"8\" style=\"text-align:center; color:#337ab7;\">SERVICIO</td>" +
                            "<td colspan=\"3\" style=\"text-align:center; color:#337ab7;\">IMPORTE</td>" +
                            "<td colspan=\"3\" style=\"text-align:center; color:#337ab7;\">IVA</td>" +
                            "<td colspan=\"3\" style=\"text-align:center; color:#337ab7;\">RETENCION</td>" +
                            "<td colspan=\"3\" style=\"text-align:center; color:#337ab7;\">TOTAL</td>" +
                         "</tr>";
                //fin renglón
                //inicio renglón
                sHtml += "<tr>";

                sHtml += "<td colspan=\"8\" style=\"text-align:left;\">TOTAL GASTOS COMPROBADOS</td>" +
                        "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + String.Format("{0:c}", fTImporte) + "</div></div></td>" +
                        "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + String.Format("{0:c}", fTIva) + "</div></div></td>" +
                        "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + String.Format("{0:c}", fTRetencion) + "</div></div></td>" +
                        "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + String.Format("{0:c}", fTotalFinal) + "</div></div></td>";

                           

                        /*Servicios Honorarios*/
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

                                    sHtml += "<td colspan=\"8\" style=\"text-align:left;\">" + (!string.IsNullOrEmpty(oServicioH.sDescripcionH) ? oServicioH.sDescripcionH.ToString() : "") + "</td>" +
                                                "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + String.Format("{0:c}", 0) + "</div></div></td>" +
                                                "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + oServicioH.iPorIvaH + "% &nbsp;&nbsp;" + String.Format("{0:c}", 0) + "</div></div></td>" +
                                                "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + oServicioH.iPorRetencionH + "% &nbsp;&nbsp;" + String.Format("{0:c}", 0) + "</div></div></td>" +
                                                "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + String.Format("{0:c}", 0) + "</div></div></td>";
                                }
                                //incrementa contador
                                iCntServiciosH++;

                            }


                            sHtml += "<td colspan=\"8\" style=\"text-align:left;\">SUBTOTAL</td>" +
                                    "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + String.Format("{0:c}", fTImporte) + "</div></div></td>" +
                                    "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + String.Format("{0:c}", fTIva) + "</div></div></td>" +
                                    "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + String.Format("{0:c}", fTRetencion) + "</div></div></td>" +
                                    "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + String.Format("{0:c}", fTotalFinal) + "</div></div></td>";
                        }


                        sHtml += "</tr>";

                //fin renglón
            }
            else
            {

                /**************TABLA SERVICIOS****************/
                //inicio renglón
                sHtml += "<tr>" +
                            "<td colspan=\"8\" style=\"text-align:center; color:#337ab7;\">SERVICIO</td>" +
                            "<td colspan=\"3\" style=\"text-align:center; color:#337ab7;\">IMPORTE</td>" +
                            "<td colspan=\"3\" style=\"text-align:center; color:#337ab7;\">IVA</td>" +
                            "<td colspan=\"3\" style=\"text-align:center; color:#337ab7;\">RETENCION</td>" +
                            "<td colspan=\"3\" style=\"text-align:center; color:#337ab7;\">TOTAL</td>" +
                         "</tr>";
                //fin renglón


                //inicio renglón
                sHtml += "<tr>";
                //recorre cada uno de los resvicios
                //se declaran variables
                int penultimoElemento = lstServicio.Count() - 2;
                int ultimoElemento = lstServicio.Count() - 1;
                int iCnt = 0;
                
                foreach (Servicio oServicio in lstServicio)
                {
                    fTImporte = fTImporte + oServicio.fSubtotal;
                    fTIva = fTIva + oServicio.fIva;
                    fTRetencion = fTRetencion + oServicio.fRetencion;
                    fTotalFinal = fTotalFinal + oServicio.fTotal;

                    if (iCnt > 0)
                    {
                        if (iCnt == penultimoElemento)
                        {
                            sHtml += "<td colspan=\"8\" style=\"text-align:left;\">TOTAL GASTOS COMPROBADOS</td>" +
                                    "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + String.Format("{0:c}", fTImporte) + "</div></div></td>" +
                                    "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + String.Format("{0:c}", fTIva) + "</div></div></td>" +
                                    "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + String.Format("{0:c}", fTRetencion) + "</div></div></td>" +
                                    "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + String.Format("{0:c}", fTotalFinal) + "</div></div></td>";

                            if (objProforma.iHonorarios == 1)
                            {

                                /*Servicios Honorarios*/
                                //crea contador de servicios
                                int iCntServiciosH1 = 0;

                                //valida consulta correcta
                                if (lstServicioH[0].iResultado == 1)
                                {

                                    //recorre cada uno de los servicios de Honorarios consultados
                                    foreach (Servicio oServicioH in lstServicioH)
                                    {

                                        //omite el primer servisio
                                        if (iCntServiciosH1 > 0)
                                        {

                                            sHtml += "<td colspan=\"8\" style=\"text-align:left;\">" + (!string.IsNullOrEmpty(oServicioH.sDescripcionH) ? oServicioH.sDescripcionH.ToString() : "") + "</td>" +
                                                     "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + String.Format("{0:c}", 0) + "</div></div></td>" +
                                                     "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + oServicioH.iPorIvaH + "% &nbsp;&nbsp;" + String.Format("{0:c}", 0) + "</div></div></td>" +
                                                     "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + oServicioH.iPorRetencionH + "% &nbsp;&nbsp;" + String.Format("{0:c}", 0) + "</div></div></td>" +
                                                     "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + String.Format("{0:c}", 0) + "</div></div></td>";
                                        }
                                        //incrementa contador
                                        iCntServiciosH1++;

                                    }
                                }
                            }
                        }
                        else if (iCnt == ultimoElemento)
                        {
                            sHtml += "<td colspan=\"8\" style=\"text-align:left;\">SUBTOTAL</td>" +
                                    "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + String.Format("{0:c}", fTImporte) + "</div></div></td>" +
                                    "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + String.Format("{0:c}", fTIva) + "</div></div></td>" +
                                    "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + String.Format("{0:c}", fTRetencion) + "</div></div></td>" +
                                    "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + String.Format("{0:c}", fTotalFinal) + "</div></div></td>";


                        }
                        else
                        {
                            sHtml += "<td colspan=\"8\" style=\"text-align:left;\">" + (!string.IsNullOrEmpty(oServicio.sDescripcion) ? oServicio.sDescripcion.ToString() : "") + "</td>" +
                                 "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + String.Format("{0:c}", oServicio.fSubtotal) + "</div></div></td>" +
                                 "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + oServicio.iPorIva + "% &nbsp;&nbsp;" + String.Format("{0:c}", oServicio.fIva) + "</div></div></td>" +
                                 "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + oServicio.iPorRetencion + "% &nbsp;&nbsp;" + String.Format("{0:c}", oServicio.fRetencion) + "</div></div></td>" +
                                 "<td colspan=\"3\" style=\"text-align:right;\"><div><div>" + String.Format("{0:c}", oServicio.fTotal) + "</div></div></td>";

                        }

                    }
                    iCnt++;

                }
                sHtml += "</tr>";
                //fin renglón

            }


            //inicio renglón de espacio
            sHtml += "<tr>" +
                        "<td colspan=\"8\" style=\"text-align:right;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:right;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:right;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:right;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:right;\">&nbsp;</td><br />" +
                     "</tr>";
            //fin renglón de espacio 

            /***Totales***/
            float fSaldoNeto = (fTotalFinal - oServicioTotales.fAnticipo);

            //inicio renglón
            sHtml += "<tr>" +
                "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                         "<td colspan=\"8\" style=\"text-align:center;\">&nbsp;</td>" +
                         "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td><br />" +
                         "<td colspan=\"3\" style=\"text-align:right;\">" +
                             "<div>" +
                                 "<label>TOTAL:&nbsp;</label><br />" +
                                 "<label>[-]ANTICIPOS:&nbsp;</label><br />" +
                                 "<label>SALDO NETO:&nbsp;</label><br />" +
                             "</div>" +
                         "</td>" +
                         "<td colspan=\"6\" style=\"text-align:right;\">" +
                             "<div>" +
                                 "<label id=\"hlblRecibidapor\">" + String.Format("{0:c}", fTotalFinal) + "</label><br />" +
                                 "<label id=\"hlblConocimientoEmbarque\">" + String.Format("{0:c}", oServicioTotales.fAnticipo) + "</label><br />" +
                                 "<label id=\"hlblNumeroEmbarque\">" + String.Format("{0:c}", fSaldoNeto) + "</label><br />" +
                             "</div>" +
                         "</td>" +
                     "</tr>";
            //fin renglón
            
            /*************Fin Tabla ***********/

            //inicio renglón de espacio
            sHtml += "<tr>" +
                        "<td colspan=\"8\" style=\"text-align:left;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td><br />" +
                     "</tr>";
            //fin renglón de espacio 
            //inicio renglón de espacio
            sHtml += "<tr>" +
                        "<td colspan=\"8\" style=\"text-align:left;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td><br />" +
                     "</tr>";
            //fin renglón de espacio 

            //**************Inicio Tabla valores Pedimento *************/
            //inicio espacio
            //sHtml += "<tr><br /></tr>";


            /***VALORES PEDIMENTO ***/
            float fTarifaOficial = oServicipInfoPedimento.fValorAduana + fTotalFinal + oServicipInfoPedimento.fImpuestosPagados + oServicipInfoPedimento.fImpuestosAfianzados;
            //inicio renglón
            sHtml += "<tr>" +
                         "<td colspan=\"5\" style=\"text-align:left;\">" +
                             "<div>" +
                                 "<label>VALOR EN ADUANAS:&nbsp;</label><br />" +
                                 "<label>GTOS COMPROBADOS:&nbsp;</label><br />" +
                                 "<label>IMPUESTOS PAGADOS:&nbsp;</label><br />" +
                                 "<label>IMPUESTOS AFIANZADOS:&nbsp;</label><br />" +
                                 "<label>S/TARIFA OFICIAL:&nbsp;</label><br />" +
                             "</div>" +
                         "</td>" +
                         "<td colspan=\"3\" style=\"text-align:left;\">" +
                             "<div>" +
                                 "<label id=\"hlblRecibidapor\">" + String.Format("{0:c}", oServicipInfoPedimento.fValorAduana) + "</label><br />" +
                                 "<label id=\"hlblConocimientoEmbarque\">" + String.Format("{0:c}", fTotalFinal) + "</label><br />" +
                                 "<label id=\"hlblNumeroEmbarque\">" + String.Format("{0:c}", oServicipInfoPedimento.fImpuestosPagados) + "</label><br />" +
                                 "<label id=\"hlblNumeroEmbarque\">" + String.Format("{0:c}", oServicipInfoPedimento.fImpuestosAfianzados) + "</label><br />" +
                                 "<label id=\"hlblNumeroEmbarque\">" + String.Format("{0:c}", fTarifaOficial) + "</label><br />" +
                             "</div>" +
                         "</td>" +
                         "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                         "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                         "<td colspan=\"6\" style=\"text-align:center;\">&nbsp;</td><br />" +
                     "</tr>";
            //fin renglón

            /************Fin Tabla valores pediemnto *****************/

            //inicio renglón de espacio
            sHtml += "<tr>" +
                        "<td colspan=\"8\" style=\"text-align:left;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td><br />" +
                     "</tr>";
            //fin renglón de espacio 
            //inicio renglón de espacio
            sHtml += "<tr>" +
                        "<td colspan=\"8\" style=\"text-align:left;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td><br />" +
                     "</tr>";
            //fin renglón de espacio 
            //inicio renglón de espacio
            sHtml += "<tr>" +
                        "<td colspan=\"8\" style=\"text-align:left;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td><br />" +
                     "</tr>";
            //fin renglón de espacio 

            /************Inicio Tabla penultima planta 2 ********************/

            //inicio renglón
            sHtml += "<tr>" +
                         "<td colspan=\"20\" style=\"text-align:left;\">" +
                             "<div>";

                              if (objProforma.iGastosTerceros == 1 && objProforma.iImpuestos == 0 && objProforma.iHonorarios == 0 || objProforma.iGastosTerceros == 1 && objProforma.iImpuestos == 1 && objProforma.iHonorarios == 0 || objProforma.iGastosTerceros == 1 && objProforma.iImpuestos == 0 && objProforma.iHonorarios == 1)
                                 {
                                     sHtml += "";
                                 } else {
                                     sHtml +=  "<label>PLANTA:&nbsp;</label><label id=\"hlblPlanta1\">" + objReferencia.sPlanta + "</label><br />";
                                 }

            sHtml +=               "<label>**EL PAGO DE LA CONTRA PRESTACION SE HACE EN UNA SOLA EXHIBICION**</label><br />" +
                              "</div>" +
                         "</td>" +
                     "</tr>";
            //fin renglón


            /****************Fin Tabla penultima planta 2 ********************/
            //inicio renglón de espacio
            sHtml += "<tr>" +
                        "<td colspan=\"8\" style=\"text-align:left;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td><br />" +
                     "</tr>";
            //fin renglón de espacio 
            //inicio renglón de espacio
            sHtml += "<tr>" +
                        "<td colspan=\"8\" style=\"text-align:left;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td><br />" +
                     "</tr>";
            //fin renglón de espacio 
            //inicio renglón de espacio
            sHtml += "<tr>" +
                        "<td colspan=\"8\" style=\"text-align:left;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td>" +
                        "<td colspan=\"3\" style=\"text-align:center;\">&nbsp;</td><br />" +
                     "</tr>";
            //fin renglón de espacio 

            /***************Inicio tabla final  ******************************/


            //inicio renglón
            sHtml += "<tr>" +
                         "<td colspan=\"20\" style=\"text-align:center;\">" +
                             "<div>" +
                                 "<label></label><label id=\"hlblPlanta1\">" + oServicioTotales.sNumeroNombreTotal + "</label><br />" +
                                 "<label>COMPROBANTE EXPEDIDO DE CONFORMIDAD CON EL ART. 84 DE LA LISR Y DEMAS DISPOSICIONES FISCALES</label><br />" +
                              "</div>" +
                         "</td>" +
                     "</tr>";
            //fin renglón


            sHtml += "</tbody>" +
                //fin body
                     "</table>" +
                /****************Fin tabla final**********************/

                     "</body>" +
                //fin body
                     "</html>";
            //fin html

            //Mensajes de erro
            objProforma.iResultado = 1;
            objProforma.sMensaje = sHtml;

        }
        catch (Exception ex)
        {
            //Mensajes de erro
            objProforma.iResultado = 0;
            objProforma.sMensaje = "Exception al crear html para proforma pdf: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para obtener datos de del reporte pdf con tipos de Facturación
    /// </summary>
    /// <param name="objProforma"></param>
    public void fn_ObtenerDatosProformaTipoFacturacionPDF(Proforma objProforma)
    {
        try
        {

            //instancia objeto
            Servicio objServicio = new Servicio();
            //agraga atributos
            objServicio.iIdReferencia = iIdReferencia;
            objServicio.iIdFolioT = iIdFolioT;

            //inicia lista de servicios
            List<Servicio> lstServicio = new List<Servicio>();
            //Método para consultar los servicio de la referencia tarificada
            objServicio.fn_ObtenerServiciosReferenciaCalcularT(objServicio, lstServicio);
            //valida consulta correcta
            if (lstServicio[0].iResultado == 1)
            {
                //instancia objeto
                Cliente objCliente = new Cliente();
                //asigna datos
                objCliente.iIdReferencia = iIdReferencia;
                objCliente.iIdFolioT = iIdFolioT;
                //Método para obtener el cliente de la referencia
                objCliente.fn_ObtenerClienteReferenciaCalcularT(objCliente);
                //valida consulta de cliente referencia
                if (objCliente.iResultado == 1)
                {
                    //Método para obtener los datos del cliente
                    objCliente.fn_ObtenerDatosCliente(objCliente);
                    //valida consulta de cliente
                    if (objCliente.iResultado == 1)
                    {
                        //inicia objeto
                        Referencia objReferencia = new Referencia();
                        //asigna datos
                        objReferencia.iIdReferencia = iIdReferencia;
                        objReferencia.iIdFolioT = iIdFolioT;
                        //Método para obtener datos fiscales
                        objReferencia.fn_ObtenerDatosFiscales(objReferencia);
                        //valida datos referencia
                        if (objReferencia.iResultado == 1)
                        {
                            //inicia objeto
                            Factura objFactura = new Factura();
                            //asigna datos
                            objFactura.iIdReferencia = iIdReferencia;
                            objFactura.iIdFolioT = iIdFolioT;
                            //Método para obtener los datos de la factura
                            objFactura.fn_ObtenerDatosFiscales(objFactura);
                            //valida datos factura
                            if (objFactura.iResultado == 1)
                            {

                                //inicia lista de servicios
                                List<Servicio> lstDatosMercancia = new List<Servicio>();
                                //Método para consultar los datos de la mercancia de la referencia tarificada
                                objServicio.fn_ObtenerInfoMercancia(objServicio, lstDatosMercancia);
                                //valida consulta correcta
                                if (lstDatosMercancia[0].iResultado == 1)
                                {
                                    //inicia lista de servicios Honorarios
                                    List<Servicio> lstServicioH = new List<Servicio>();
                                    //Método para consultar los servicio de la referencia tarificada
                                    objServicio.fn_ObtenerServiciosHonorarios(objServicio, lstServicioH, 0);

                                     //valida consulta correcta
                                    if (lstServicioH[0].iResultado == 1)
                                    {
                                        //se recorre lista de servicios para obtener el total 
                                        int iCnt = 0;
                                        float fTotalFinal = 0;
                                        if (objProforma.iHonorarios == 1 && objProforma.iGastosTerceros == 0 && objProforma.iImpuestos == 0)
                                        {
                                            fTotalFinal = 0;
                                        }
                                        else 
                                        {
                                            foreach (Servicio oServicio in lstServicio)
                                            {
                                                fTotalFinal = fTotalFinal + oServicio.fTotal;
                                                iCnt++;
                                            }
                                        }

                                        objServicio.fTotalFinal = fTotalFinal;
                                        //Metodo para consultar los totales 
                                        Servicio oServicioTotales = objServicio.fn_agregarTotalesCalcularT(objServicio);

                                        //Método para consultar los datos de la mercancia de la referencia tarificada
                                        Servicio oServicipInfoPedimento = objServicio.fn_ObtenerInfoPedimento(objServicio);

                                        //Método para generar código html para proforma pdf
                                        fn_GenerarProformaTipoFacturacionPDF(objProforma, lstServicio, objCliente, objReferencia, objFactura, lstDatosMercancia, lstServicioH, oServicioTotales, oServicipInfoPedimento);
                                        
                                    }
                                    else
                                    {
                                        //Mensajes de error referencia
                                        objProforma.iResultado = 0;
                                        objProforma.sMensaje = "Error al consultar Informacion de Mercancia: " + objFactura.sMensaje;
                                    }

                                }
                                else
                                {
                                    //Mensajes de error referencia
                                    objProforma.iResultado = 0;
                                    objProforma.sMensaje = "Error al consultar Informacion de Mercancia: " + objFactura.sMensaje;
                                }
                                
                            }
                            else
                            {
                                //Mensajes de error referencia
                                objProforma.iResultado = 0;
                                objProforma.sMensaje = "Error al consultar cliente referencia: " + objFactura.sMensaje;
                            }
                        }
                        else
                        {
                            //Mensajes de error referencia
                            objProforma.iResultado = 0;
                            objProforma.sMensaje = "Error al consultar cleinte referencia: " + objReferencia.sMensaje;
                        }
                    }
                    else
                    {
                        //Mensajes de error cliente
                        objProforma.iResultado = 0;
                        objProforma.sMensaje = "Error al consultar cleinte referencia: " + objCliente.sMensaje;
                    }
                }
                else
                {
                    //Mensajes de error cliente referencia
                    objProforma.iResultado = 0;
                    objProforma.sMensaje = "Error al consultar cleinte referencia: " + objCliente.sMensaje;
                }
            }
            else
            {
                //Mensajes de error servicios
                objProforma.iResultado = 0;
                objProforma.sMensaje = "Error al consultar los servicios: " + lstServicio[0].sMensaje;
            }
        }
        catch (Exception ex)
        {
            //Mensajes de error
            objProforma.iResultado = 0;
            objProforma.sMensaje = "Exception al consultar datos para proforma pdf: " + ex.Message.ToString();
        }
    }


    /// <summary>
    /// Método para generar código html para proforma pdf
    /// </summary>
    /// <param name="objProforma"></param>
    public void fn_GenerarProformaPDFSubReferencia(Proforma objProforma, List<Servicio> lstServicio, Cliente objCliente, Referencia objReferencia, Factura objFactura, Servicio objServicio)
    {
        try
        {
            //inicia string html
            string sHtml = "";
            //inicia encabezado del reporte
            sHtml += "<!DOCTYPE html>" +
                //inicio html
                     "<html><head><title></title></head>" +
                //inicio body
                     "<body>" +
                //inicio tabla
                     "<table width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" style=\"font-family: Garamond; font-size:6px;\" >" +
                     "<tbody>";

            //primer renglón logo y encabezado
            sHtml += "<tr>" +
                //inicio logo
                        "<td colspan=\"5\" style=\"text-align: center;\">" +
                          "<img src=\"http://35.169.190.191/NADSI_Pruebas/Styles/Imagenes/LogotipoAltaResolucion.png\" alt=\"Encabezado PDF\" width=\"100%\">" +
                        "</td>" +
                //fin logo
                //inicio encabezado
                        "<td colspan=\"15\" style=\"text-align: center;\">" +
                            "<label style=\"font-size:20px !important;\"><b style=\"font-size:20px !important;\"></b></label><br/>" +
                            "<label></label>" +
                        "</td>";
            //fin encabezado
            sHtml += "</tr>";
            //fin primer renglón

            //inicio espacio
            sHtml += "<tr><br /></tr>";

            //inicio renglón
            sHtml += "<tr>" +
                //inicio cliente
                     "<td colspan=\"10\" style=\"text-align: left;\">" +
                         "<div>" +
                            "<label id=\"hlblRazonSocial\">" + objCliente.sRazonSocial + "</label>" +
                         "</div>" +
                         "<div>" +
                            "<label id=\"hlblRfc\">" + objCliente.sRfc + "</label>" +
                            "<label id=\"hlblCalle\">" + objCliente.sCalle + "</label>&nbsp;" +
                            "<label> No Ext </label>&nbsp;" +
                            "<label id=\"hlblNoExterior\">" + objCliente.sNoExterior + "</label>&nbsp;" +
                            "<label> No Int </label>&nbsp;" +
                            "<label id=\"hlblNoInterior\">" + objCliente.sNoExterior + "</label>" +
                         "</div>" +
                         "<div>" +
                            "<label id=\"hlblMunicipio\">" + objCliente.sMunicipio + "</label>" +
                            "<label>,</label>&nbsp;" +
                            "<label id=\"hlblCiudad\">" + objCliente.sCiudad + "</label>" +
                            "<label>,</label>&nbsp;" +
                            "<label id=\"hlblPais\">" + objCliente.sPais + "</label>" +
                         "</div>" +
                         "<div>" +
                            "<label>CP:&nbsp;</label>" +
                            "<label id=\"hlblCP\">" + objCliente.sCodPostal + "</label>" +
                         "</div>" +
                     "</td>" +
                //fin cliente
                //inicio referencia
                     "<td colspan=\"10\" style=\"text-align: right;\">" +
                        "<div>" +
                            "<label>No/Ref:&nbsp;</label>" +
                            "<label id=\"hlblReferencia\">" + objReferencia.sNoReferenciaOpe + "</label>" +
                        "</div>" +
                        "<div>" +
                            "<label>FECHA:&nbsp;</label>" +
                            "<label id=\"hlbFecha\">" + objReferencia.sFechaAlta + "</label>" +
                        "</div>" +
                        "<div>" +
                            "<label>REGIMEN ADUANERO:&nbsp;</label>" +
                            "<label id=\"hblRegimen\">" + objReferencia.sTipoOperacion + "</label>" +
                        "</div>" +
                     "</td>" +
                //fin referencia
                    "</tr>";
            //fin renglón

            //inicio espacio
            // Espacio
            sHtml += "<tr><td colspan=\"20\" style=\"text-align:left;\"> <br/> </td></tr>";
            



            //inicio renglón
            sHtml += "<tr>" +
                         "<td colspan=\"20\" style=\"text-align:left;\">" +
                             "<div>" +
                                 "<label>FACTURA(S):&nbsp;</label><label id=\"hlblFactura\">" + objFactura.sNoFactura + "</label><br />" +
                                 "<label>OBSERVACIONES:&nbsp;</label><label id=\"hlblObservacion\"></label><br />" +
                                 "<label>Pedimento:&nbsp;</label><label id=\"hlblPedimento\">" + objFactura.sPedimento + "</label>" +
                             "</div>" +
                         "</td>" +
                     "</tr>";
            //fin renglón

            //inicio espacio
            sHtml += "<tr><br/></tr>";
            sHtml += "<tr><td colspan=\"20\" style=\"text-align:left;\"> <br/> </td></tr>";
            

            //inicio renglón
            sHtml += "<tr>" +
                        "<td colspan=\"8\" style=\"text-align:left; color:#337ab7;\">Servicio</td>" +
                        "<td colspan=\"3\" style=\"text-align:center; color:#337ab7;\">Importe</td>" +
                        "<td colspan=\"3\" style=\"text-align:center; color:#337ab7;\">Iva</td>" +
                        "<td colspan=\"3\" style=\"text-align:center; color:#337ab7;\">Retención</td>" +
                        "<td colspan=\"3\" style=\"text-align:center; color:#337ab7;\">Total</td>" +
                     "</tr>";
            //fin renglón

            //inicio renglón
            sHtml += "<tr>";
            //recorre cada uno de los resvicios
            int iCnt = 0;
            // se busca lugar para poner linea
            int penultimoElemento = lstServicio.Count() - 2;
            foreach (Servicio oServicio in lstServicio)
            {
                if (iCnt > 0)
                {
                    if (lstServicio[penultimoElemento].Equals(oServicio))
                    {

                        sHtml += "<td colspan=\"8\" style=\"text-align:left;\">  " + (!string.IsNullOrEmpty(oServicio.sDescripcion) ? oServicio.sDescripcion.ToString() : "") + "</td>" +
                                "<td colspan=\"3\" style=\"text-align:center;\"><div><div style=\"border-bottom:1px dashed;\">  " + String.Format("{0:c}", oServicio.fSubtotal) + "</div></div></td>" +
                               "<td colspan=\"3\" style=\"text-align:center;\"><div><div style=\"border-bottom:1px dashed;\">  " + String.Format("{0:c}", oServicio.fIva) + "</div></div></td>" +
                               "<td colspan=\"3\" style=\"text-align:center;\"><div><div style=\"border-bottom:1px dashed;\">  " + String.Format("{0:c}", oServicio.fRetencion) + "</div></div></td>" +
                               "<td colspan=\"3\" style=\"text-align:center;\"><div><div style=\"border-bottom:1px dashed;\">  " + String.Format("{0:c}", oServicio.fTotal) + "</div></div></td>";

                       // sHtml += "<td colspan=\"20\" style=\"text-align:left;\"><div style=\"border-bottom: 1px dashed;\"></div></td>";   
                         sHtml += "<td colspan=\"20\" style=\"text-align:left;\"> <br/> </td>";


                    }
                    else
                    {

                        sHtml += "<td colspan=\"8\" style=\"text-align:left;\">  " + (!string.IsNullOrEmpty(oServicio.sDescripcion) ? oServicio.sDescripcion.ToString() : "") + "</td>" +
                               "<td colspan=\"3\" style=\"text-align:center;\"><div><div style=\"border-bottom:1px dashed;\">  " + String.Format("{0:c}",oServicio.fSubtotal) + "</div></div></td>" +
                               "<td colspan=\"3\" style=\"text-align:center;\"><div><div style=\"border-bottom:1px dashed;\">  " + String.Format("{0:c}",oServicio.fIva) + "</div></div></td>" +
                               "<td colspan=\"3\" style=\"text-align:center;\"><div><div style=\"border-bottom:1px dashed;\">  " + String.Format("{0:c}",oServicio.fRetencion) + "</div></div></td>" +
                               "<td colspan=\"3\" style=\"text-align:center;\"><div><div style=\"border-bottom:1px dashed;\">  " + String.Format("{0:c}",oServicio.fTotal) + "</div></div></td>";
                    }
               }
                iCnt++;
            }
            sHtml += "</tr>";
            //fin renglón

            // espacio
            sHtml += "<tr><td colspan=\"20\" style=\"text-align:left;\"> <br/> </td></tr>";
            sHtml += "<tr><td colspan=\"20\" style=\"text-align:left;\"> <br/> </td></tr>";
           // ---------------------------------------------------------------------------------------------------------------
            //inicio renglón
           
            sHtml += "<tr>";
            //recorre cada uno de los resvicios
             
                    sHtml += "<td colspan=\"17\" style=\"text-align:right;\"> TOTAL </td>" +
                             "<td colspan=\"3\" style=\"text-align:center;\"><div><div style=\"border-bottom:1px dashed;\">  " + String.Format("{0:c}",objServicio.fSubtotal) + "</div></div></td>" +
                             "<td colspan=\"17\" style=\"text-align:right;\"> [-] ANTICIPOS </td>" +
                             "<td colspan=\"3\" style=\"text-align:center;\"><div><div style=\"border-bottom:1px dashed;\">  " + String.Format("{0:c}", objServicio.fAnticipo) + "</div></div></td>" +
                              "<td colspan=\"17\" style=\"text-align:right;\"> SALDO NETO </td>" +
                             "<td colspan=\"3\" style=\"text-align:center;\"><div><div style=\"border-bottom:1px dashed;\">  " + String.Format("{0:c}", objServicio.fTotal) + "</div></div></td>";
               
            sHtml += "</tr>";
            //fin renglón

           // Espacio
            sHtml += "<tr><td colspan=\"20\" style=\"text-align:left;\"> <br/> </td></tr>";
            sHtml += "<tr><td colspan=\"20\" style=\"text-align:left;\"> <br/> </td></tr>";
            //inicio renglón
           
            sHtml += "<tr>";
            //recorre cada uno de los resvicios

            sHtml += "<td colspan=\"20\" style=\"text-align:center;\"> " + objServicio.sNumeroNombreTotal + " <br/>COMPROBANTE EXPEDIDO DE CONFORMIDAD CON EL ART. 84 DE LA LISR Y DEMAS DISPOSICIONES FISCALES</td>";
               
            sHtml += "</tr>";
            //fin renglón
            // ------------------------------------------------------------------------------------------------
            sHtml += "</tbody>" +
                //fin body
                     "</table>" +
                //fin tabla
                     "</body>" +
                //fin body
                     "</html>";
            //fin html

            //Mensajes de erro
            objProforma.iResultado = 1;
            objProforma.sMensaje = sHtml;

        }
        catch (Exception ex)
        {
            //Mensajes de erro
            objProforma.iResultado = 0;
            objProforma.sMensaje = "Exception al crear html para proforma pdf: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para obtener datos de del reporte pdf
    /// </summary>
    /// <param name="objProforma"></param>
    public void fn_ObtenerDatosProformaPDF(Proforma objProforma)
    {
        try {

            //instancia objeto
            Servicio objServicio = new Servicio();
            //agraga atributos
            objServicio.iIdReferencia = iIdReferencia;
            //inicia lista de servicios
            List<Servicio> lstServicio = new List<Servicio>();
            //Método para consultar los servicio de la referencia tarificada
            objServicio.fn_ObtenerServiciosReferencia(objServicio, lstServicio);
            //valida consulta correcta
            if (lstServicio[0].iResultado == 1)
            {
                //instancia objeto
                Cliente objCliente = new Cliente();
                //asigna datos
                objCliente.iIdReferencia = iIdReferencia;
                //Método para obtener el cliente de la referencia
                objCliente.fn_ObtenerClienteReferencia(objCliente);
                //valida consulta de cliente referencia
                if (objCliente.iResultado == 1) {
                    //Método para obtener los datos del cliente
                    objCliente.fn_ObtenerDatosCliente(objCliente);
                    //valida consulta de cliente
                    if (objCliente.iResultado == 1) {
                        //inicia objeto
                        Referencia objReferencia = new Referencia();
                        //asigna datos
                        objReferencia.iIdReferencia = iIdReferencia;
                        //Método para obtener datos fiscales
                        objReferencia.fn_ObtenerDatosFiscales(objReferencia);
                        //valida datos referencia
                        if(objReferencia.iResultado == 1){
                            //inicia objeto
                            Factura objFactura = new Factura();
                            //asigna datos
                            objFactura.iIdReferencia = iIdReferencia;
                            //Método para obtener los datos de la factura
                            objFactura.fn_ObtenerDatosFiscales(objFactura);
                            //valida datos factura
                            if(objFactura.iResultado == 1){
                                //Método para generar código html para proforma pdf
                                fn_GenerarProformaPDF(objProforma, lstServicio, objCliente, objReferencia, objFactura);
                            }else{
                                //Mensajes de error referencia
                                objProforma.iResultado = 0;
                                objProforma.sMensaje = "Error al consultar cleinte referencia: " + objFactura.sMensaje;
                            }
                        }else{
                            //Mensajes de error referencia
                            objProforma.iResultado = 0;
                            objProforma.sMensaje = "Error al consultar cleinte referencia: " + objReferencia.sMensaje;
                        }
                    }else{
                        //Mensajes de error cliente
                        objProforma.iResultado = 0;
                        objProforma.sMensaje = "Error al consultar cleinte referencia: " + objCliente.sMensaje;
                    }
                }else{
                    //Mensajes de error cliente referencia
                    objProforma.iResultado = 0;
                    objProforma.sMensaje = "Error al consultar cleinte referencia: " + objCliente.sMensaje;
                }
            }
            else {
                //Mensajes de error servicios
                objProforma.iResultado = 0;
                objProforma.sMensaje = "Error al consultar los servicios: " + lstServicio[0].sMensaje;
            }
        }catch(Exception ex){
            //Mensajes de error
            objProforma.iResultado = 0;
            objProforma.sMensaje = "Exception al consultar datos para proforma pdf: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para obtener datos de del reporte pdf
    /// </summary>
    /// <param name="objProforma"></param>
    public void fn_ObtenerDatosProformaPDFSubReferencia(Proforma objProforma)
    {
        try
        {

            //instancia objeto
            Servicio objServicio = new Servicio();
            //agraga atributos
            objServicio.iIdReferencia = iIdReferencia;
            //inicia lista de servicios
            List<Servicio> lstServicio = new List<Servicio>();
            //Método para consultar los servicio de la referencia tarificada
            objServicio.fn_ObtenerServiciosSubReferencia(objServicio, lstServicio);
           
            //valida consulta correcta
            if (lstServicio[0].iResultado == 1)
            {
                // se obtienen los ultimos datos de la lista de servicios
                objServicio= lstServicio.Last();
                objServicio.iIdReferencia = iIdReferencia;
                // inicia objeto de servicios con resultados finales
                Servicio oServicio = objServicio.fn_agregarTotalesPNormal(objServicio);

                if(oServicio.iResultado==1)
                {
                    //instancia objeto
                    Cliente objCliente = new Cliente();
                    //asigna datos
                    objCliente.iIdReferencia = iIdReferencia;
                    //Método para obtener el cliente de la referencia
                    objCliente.fn_ObtenerClienteSubReferencia(objCliente);
                    //valida consulta de cliente referencia
                    if (objCliente.iResultado == 1)
                    {
                        //Método para obtener los datos del cliente
                        objCliente.fn_ObtenerDatosCliente(objCliente);
                        //valida consulta de cliente
                        if (objCliente.iResultado == 1)
                        {
                            //inicia objeto
                            Referencia objReferencia = new Referencia();
                            //asigna datos
                            objReferencia.iIdReferencia = iIdReferencia;
                            //Método para obtener datos fiscales
                            objReferencia.fn_ObtenerDatosFiscalesSubReferencia(objReferencia);
                            //valida datos referencia
                            if (objReferencia.iResultado == 1)
                            {
                                //inicia objeto
                                Factura objFactura = new Factura();
                                //asigna datos
                                objFactura.iIdReferencia = iIdReferencia;
                                //Método para obtener los datos de la factura
                                objFactura.fn_ObtenerDatosFiscalesSubReferencia(objFactura);
                                //valida datos factura
                                if (objFactura.iResultado == 1)
                                {
                                    //Método para generar código html para proforma pdf
                                    fn_GenerarProformaPDFSubReferencia(objProforma, lstServicio, objCliente, objReferencia, objFactura,oServicio);
                                }
                                else
                                {
                                    //Mensajes de error referencia
                                    objProforma.iResultado = 0;
                                    objProforma.sMensaje = "Error al consultar cleinte referencia: " + objFactura.sMensaje;
                                }
                            }
                            else
                            {
                                //Mensajes de error referencia
                                objProforma.iResultado = 0;
                                objProforma.sMensaje = "Error al consultar cleinte referencia: " + objReferencia.sMensaje;
                            }
                        }
                        else
                        {
                            //Mensajes de error cliente
                            objProforma.iResultado = 0;
                            objProforma.sMensaje = "Error al consultar cleinte referencia: " + objCliente.sMensaje;
                        }   
                    }
                    else
                    {
                        //Mensajes de error cliente referencia
                        objProforma.iResultado = 0;
                        objProforma.sMensaje = "Error al consultar cleinte referencia: " + objCliente.sMensaje;
                    }
                
                }
                else
                {
                    //Mensajes de error servicio resultado
                    objProforma.iResultado = 0;
                    objProforma.sMensaje = "Error al consultar el resultado de los servicios: " + objServicio.sMensaje;
            
                }
            }
            else
            {
                //Mensajes de error servicios
                objProforma.iResultado = 0;
                objProforma.sMensaje = "Error al consultar los servicios: " + lstServicio[0].sMensaje;
            }
        }
        catch (Exception ex)
        {
            //Mensajes de error
            objProforma.iResultado = 0;
            objProforma.sMensaje = "Exception al consultar datos para proforma pdf: " + ex.Message.ToString();
        }
    }

    
}
