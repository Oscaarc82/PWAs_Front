using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

/// <summary>
/// Descripción breve de ws_nadsi_facturas
/// </summary>
[WebService(Namespace = "http://microsoft.com/webservices/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
// [System.Web.Script.Services.ScriptService]
public class ws_nadsi_facturas : System.Web.Services.WebService
{
    public int iIdSubReferencia { get; set; }

    public string sNoFactura { get; set; }
    public string sUUID { get; set; }
    public string sFecha { get; set; }
    public string sMonto { get; set; }
    public string sPais { get; set; }
    public string sTipoPago { get; set; }
    public string sRFCProveedor { get; set; }
    public string sMoneda { get; set; }
    public string sRFCCliente { get; set; }
    public string sTipoFactura { get; set; }
    public string sPDF { get; set; }
    public string sXML { get; set; }
    public string[] arrServicios { get; set; }


    public ws_nadsi_facturas() { }

    #region fn_ObtenerFacturas
    /// <sumary>
    /// Método para obtener facturas
    /// </sumary>
    /// <param name="sUsuario">Usuario para consumir WS</param>
    /// <param name="sContrasenia">Contraseña para consumir WS</param>
    /// <param name="sPDF">PDF de la factura</param>
    /// <param name="sXML">XML de la factura</param>
    /// <returns>Retorna respuesta dependiendo si se ejecutó con éxito el procedimiento</returns>
    [WebMethod]
    public Respuesta.RespuestaFactura fn_ObtenerFacturas(UsuarioWs objUsuarioWs, string sIdReferencia, string sReferenciaAdministrativa, string sReferenciaOperativa, List<WSFactura> lstWSFactura)
    {
        //Se instancia clase errores
        Respuesta.RespuestaFactura objRespuesta = new Respuesta.RespuestaFactura();
        //Se inicia la lista
        objRespuesta.lstWSFactura = new List<WSFactura>();
        try
        {
            //Se valida usuario contraseña 
            if (objUsuarioWs.fn_ValidarUsuarioContrasenia(objUsuarioWs))
            {
                //Se instancia clase errores
                WSFactura objWSFactura = new WSFactura();
                //Se descompone arreglo facturas
                 objWSFactura.fn_DescomponerArreglo(objRespuesta, sIdReferencia, sReferenciaAdministrativa, sReferenciaOperativa, lstWSFactura);
                 if (objRespuesta.iTotalIncorrectas == 0)
                 {
                     //Se captura éxito
                     objRespuesta.sMensaje = "Servicio ejecutado con éxito";
                     objRespuesta.lstWSFactura = lstWSFactura;
                 }else{
                     // SE SACAN LOS ERRORES DE LAS FACTURAS
                     string sMensajeFac="";
                     foreach(WSFactura oResFactura in lstWSFactura){
                         foreach (String oError in oResFactura.lsErrores ){
                             sMensajeFac += oError;
                         }
                        
                     }
                     //Se captura EL ERROR
                     objRespuesta.bError = true;
                     objRespuesta.sMensaje = sMensajeFac;
                     objRespuesta.lstWSFactura = lstWSFactura;
                 }
                     
            }
            else {
                //Se captura error
                objRespuesta.bError = true;
                objRespuesta.sMensaje = " Usuario o contraseña incorrectos.";
                objRespuesta.iTotalRecibidas = lstWSFactura.Count;
                objRespuesta.iTotalCorrectas = 0;
                objRespuesta.iTotalIncorrectas = lstWSFactura.Count;
                objRespuesta.lstWSFactura = lstWSFactura;
            }
        }
        catch (Exception ex)
        {
            //Se captura error
            objRespuesta.bError = true;
            objRespuesta.sMensaje = "Exception al guardar facturas: " + ex.Message.ToString();
            objRespuesta.iTotalRecibidas = lstWSFactura.Count;
            objRespuesta.iTotalCorrectas = 0;
            objRespuesta.iTotalIncorrectas = lstWSFactura.Count;
            objRespuesta.lstWSFactura = lstWSFactura;
        }

        return objRespuesta;
    }
    #endregion

    #region fn_CompararDatos
    ///// <sumary>
    ///// Método para comparar datos de la factura
    ///// </sumary>
    ///// <param name="objWSFactura">Objeto de la factura</param>
    ///// <returns>Retorna respuesta dependiendo si se ejecutó con éxito el procedimiento</returns>
    //private bool fn_CompararDatos(FacturaXML objFacturaXML, WSFactura objWSFactura)
    //{
    //    //Contador errores
    //    int iCont = 0;
    //    //UUID
    //    if (this.sUUID != "" && (this.sUUID != objFacturaXML.sUuid))
    //    {
    //        //Se incrementa el contador
    //        iCont++;
    //        //Se guarda el mensaje de error
    //        objWSFactura.lsErrores.Add("El UUID de la factura no coincide con el del XML. Factura: " + this.sUUID + " - XML: " + objFacturaXML.sUuid);
    //    }
    //    //Número factura
    //    if (objFacturaXML.sSerie != "")
    //    {
    //        if (this.sNoFactura != "" && (this.sNoFactura != objFacturaXML.sSerie + " " + objFacturaXML.sNoFactura))
    //        {
    //            //Se incrementa el contador
    //            iCont++;
    //            //Se guarda el mensaje de error
    //            objWSFactura.lsErrores.Add("El número de factura no coincide con el del XML. Factura: " + this.sNoFactura + " - XML: " + objFacturaXML.sSerie + " " + objFacturaXML.sNoFactura);
    //        }
    //    }
    //    else
    //    {
    //        if (this.sNoFactura != "" && (this.sNoFactura != objFacturaXML.sNoFactura))
    //        {
    //            //Se incrementa el contador
    //            iCont++;
    //            //Se guarda el mensaje de error
    //            objWSFactura.lsErrores.Add("El número de factura no coincide con el del XML. Factura: " + this.sNoFactura + " - XML: " + objFacturaXML.sNoFactura);
    //        }
    //    }
    //    //Fecha factura
    //    if (this.sFecha != "" && (this.sFecha != objFacturaXML.sFechaFactura))
    //    {
    //        //Se incrementa el contador
    //        iCont++;
    //        //Se guarda el mensaje de error
    //        objWSFactura.lsErrores.Add("La fecha de la factura no coincide con la del XML. Factura: " + this.sFecha + " - XML: " + objFacturaXML.sFechaFactura);
    //    }
    //    //Monto
    //    if (this.sMonto != "" && (Convert.ToDecimal(this.sMonto.ToString()) != Convert.ToDecimal(objFacturaXML.fMonto.ToString())))
    //    {
    //        //Se incrementa el contador
    //        iCont++;
    //        //Se guarda el mensaje de error
    //        objWSFactura.lsErrores.Add("El monto de la factura no coincide con el del XML. Factura: " + this.sMonto + " - XML: " + objFacturaXML.fMonto.ToString());
    //    }
    //    //País
    //    if (this.sPais != "" && (this.sPais != objFacturaXML.sPais))
    //    {
    //        //Se incrementa el contador
    //        iCont++;
    //        //Se guarda el mensaje de error
    //        objWSFactura.lsErrores.Add("El país de la factura no coincide con el del XML. Factura: " + this.sPais + " - XML: " + objFacturaXML.sPais);
    //    }
    //    //Tipo pago
    //    if (this.sTipoPago != "" && (this.sTipoPago != objFacturaXML.sMetodoDePago))
    //    {
    //        //Se incrementa el contador
    //        iCont++;
    //        //Se guarda el mensaje de error
    //        objWSFactura.lsErrores.Add("El tipo de pago de la factura no coincide con el del XML. Factura: " + this.sTipoPago + " - XML: " + objFacturaXML.sMetodoDePago);
    //    }
    //    //RFC Proveedor
    //    if (this.sRFCProveedor != "" && (this.sRFCProveedor != objFacturaXML.cProveedor.sRfc))
    //    {
    //        //Se incrementa el contador
    //        iCont++;
    //        //Se guarda el mensaje de error
    //        objWSFactura.lsErrores.Add("El RFC del proveedor de la factura no coincide con el del XML. Factura: " + this.sRFCProveedor + " - XML: " + objFacturaXML.cProveedor.sRfc);
    //    }
    //    //Moneda
    //    if (this.sMoneda != "" && (this.sMoneda != objFacturaXML.sMoneda))
    //    {
    //        //Se incrementa el contador
    //        iCont++;
    //        //Se guarda el mensaje de error
    //        objWSFactura.lsErrores.Add("La moneda de la factura no coincide con la del XML. Factura: " + this.sMoneda + " - XML: " + objFacturaXML.sMoneda);
    //    }
    //    //Se verifican los errores
    //    if (iCont == 0)
    //    {
    //        return true;
    //    }
    //    else
    //    {
    //        return false;
    //    }
    //}
    #endregion

    #region fn_CompararServicios
    //// <sumary>
    //// Método para comparar servicios de la factura
    //// </sumary>
    //// <param name="objWSFactura">Objeto de la factura</param>
    //// <returns>Retorna respuesta dependiendo si se ejecutó con éxito el procedimiento</returns>
    ////private bool fn_CompararServicios(FacturaXML objFacturaXML, WSFactura objWSFactura)
    ////{
    ////    Contador errores
    ////    int iCont = 0;

    ////    if (objFacturaXML.lstConcepto.Count != this.arrServicios.Length)
    ////    {
    ////        Se incrementa el contador
    ////        iCont++;
    ////        objWSFactura.lsErrores.Add("El total de servicios de la factura no coincide con el del XML. Facturas: " + this.arrServicios.Length.ToString() + " - XML: " + objFacturaXML.lstConcepto.Count.ToString());
    ////    }

    ////    Se verifican los errores
    ////    if (iCont == 0)
    ////    {
    ////        return true;
    ////    }
    ////    else
    ////    {
    ////        return false;
    ////    }
    ////}
    #endregion

    #region fn_GuardarServicios
    ///// <sumary>
    ///// Método para obtener facturas
    ///// </sumary>
    ///// <param name="objWSFactura">Objeto de la factura</param>
    ///// <returns>Retorna respuesta dependiendo si se ejecutó con éxito el procedimiento</returns>
    //private bool fn_GuardarServicios(WSFactura objWSFactura, FacturaXML objFacturaXML)
    //{
    //    //Se instancia la clase conexión 
    //    Conexion objConexion = new Conexion();
    //    //Se verifica que la factura cuente con servicios
    //    if (this.arrServicios.Length != 0)
    //    {
    //        //Se recorre arreglo de servicios
    //        foreach (string sServicio in this.arrServicios)
    //        {
    //            if (fn_ValidarServicioExiste(sServicio))
    //            {
    //                //Se verifica existencia del SP
    //                string sRes = objConexion.generarSP("pa_GuardarServicioFacturaWS", 0);
    //                if (sRes == "1")
    //                {
    //                    try
    //                    {
    //                        //Se pasan los parametros del SP
    //                        objConexion.agregarParametroSP("@sUUID", SqlDbType.VarChar, objFacturaXML.sUuid);
    //                        objConexion.agregarParametroSP("@sRFCProveedor", SqlDbType.VarChar, this.sRFCProveedor);
    //                        objConexion.agregarParametroSP("@sCveSunServicio", SqlDbType.VarChar, sServicio);
    //                        //Se ejecuta el SP
    //                        sRes = objConexion.ejecutarProc();
    //                        if (sRes != "1")
    //                        {
    //                            //Se retorna el mensaje de error
    //                            objWSFactura.lsErrores.Add("Error al guardar el servicio: " + sServicio + ". " + sRes);
    //                            //guardamos en el log error por la factura
    //                            objFacturaXML.fn_CargarTablaLog(objFacturaXML);
    //                            objFacturaXML.fn_GuardarFacturaLog(objFacturaXML, sRes);
    //                        }
    //                    }
    //                    catch (Exception ex)
    //                    {
    //                        //Se guarda el mensaje de error
    //                        objWSFactura.lsErrores.Add("Error al guardar el servicio: " + sServicio + "." + ex.Message);
    //                        //guardamos en el log error por la factura
    //                        objFacturaXML.fn_CargarTablaLog(objFacturaXML);
    //                        objFacturaXML.fn_GuardarFacturaLog(objFacturaXML, ex.Message);
    //                    }
    //                }
    //                else
    //                {
    //                    //Se retorna el mensaje de error
    //                    objWSFactura.lsErrores.Add("Error al guardar el servicio: " + sServicio + "." + sRes);
    //                    //guardamos en el log error por la factura
    //                    objFacturaXML.fn_CargarTablaLog(objFacturaXML);
    //                    objFacturaXML.fn_GuardarFacturaLog(objFacturaXML, sRes);
    //                }
    //            }
    //            else
    //            {
    //                //Se retorna el mensaje de error
    //                objWSFactura.lsErrores.Add("El servicio: " + sServicio + " no existe en el catálogo actual.");
    //                //guardamos en el log error por la factura
    //                objFacturaXML.fn_CargarTablaLog(objFacturaXML);
    //                objFacturaXML.fn_GuardarFacturaLog(objFacturaXML, "El servicio: " + sServicio + " no existe en el catálogo actual.");
    //            }
    //        }
    //    }
    //    else
    //    {
    //        //Se retorna el mensaje de error
    //        objWSFactura.lsErrores.Add("La factura: " + sNoFactura + " no cuenta con servicios.");
    //    }
    //    //Se verifican los errores
    //    if (objWSFactura.lsErrores.Count == 0)
    //        return true;
    //    else
    //    {
    //        return false;
    //    }
    //}
    #endregion

    #region fn_ValidarServicioExiste
    ///// <summary>
    ///// Método para validar que exista el tipo de servicio
    ///// </summary>
    ///// <returns>Retorna respuesta dependiendo si se ejecutó con éxito el procedimiento</returns>
    //private bool fn_ValidarServicioExiste(string sCveSunServicio)
    //{
    //    //Se crea el query
    //    string sQuery = "SELECT COUNT(*) FROM cServicio cs WHERE cs.cveSunServicio='" + sCveSunServicio + "'";
    //    //Se instancia la clase conexión
    //    Conexion obj_conexion = new Conexion();
    //    //Se ejecuta el método
    //    string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
    //    if (sRes[1] == "0")
    //        return false;
    //    else
    //        return true;
    //}
    #endregion

    #region fn_GuardarClienteFactura
    ///// <summary>
    ///// Método para validar que exista el tipo de servicio
    ///// </summary>
    ///// <returns>Retorna respuesta dependiendo si se ejecutó con éxito el procedimiento</returns>
    //private void fn_GuardarClienteFactura(WSFactura objWSFactura, FacturaXML objFacturaXML, string sRFCCliente)
    //{
    //    //Se instancia la clase conexión 
    //    Conexion objConexion = new Conexion();
    //    //Se verifica existencia del SP
    //    string sRes = objConexion.generarSP("fn_GuardarClienteFacturaWS", 0);
    //    if (sRes == "1")
    //    {
    //        try
    //        {
    //            //Se pasan los parametros del SP
    //            objConexion.agregarParametroSP("@sUUID", SqlDbType.VarChar, objFacturaXML.sUuid);
    //            objConexion.agregarParametroSP("@sRFCCliente", SqlDbType.VarChar, this.sRFCCliente);
    //            //Se ejecuta el SP
    //            sRes = objConexion.ejecutarProc();
    //            if (sRes != "1")
    //            {
    //                //Se retorna el mensaje de error
    //                objWSFactura.lsErrores.Add("Error al guardar el cliente de la facrura: " + this.sRFCCliente + ". " + sRes);
    //                //guardamos en el log error por la factura
    //                objFacturaXML.fn_CargarTablaLog(objFacturaXML);
    //                objFacturaXML.fn_GuardarFacturaLog(objFacturaXML, sRes);
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            //Se guarda el mensaje de error
    //            objWSFactura.lsErrores.Add("Error al guardar el cliente de la facrura: " + this.sRFCCliente + ". " + sRes);
    //            //guardamos en el log error por la factura
    //            objFacturaXML.fn_CargarTablaLog(objFacturaXML);
    //            objFacturaXML.fn_GuardarFacturaLog(objFacturaXML, ex.Message);
    //        }
    //    }
    //}
     #endregion

}
