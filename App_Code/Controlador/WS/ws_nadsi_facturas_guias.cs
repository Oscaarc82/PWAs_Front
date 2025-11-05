using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;

/// <summary>
/// Descripción breve de ws_nadsi_facturas_guias
/// </summary>
[WebService(Namespace = "http://microsoft.com/webservices/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
// [System.Web.Script.Services.ScriptService]
public class ws_nadsi_facturas_guias : System.Web.Services.WebService {

    public ws_nadsi_facturas_guias () {

        //Elimine la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
        //Datos generales de la referencia matriz  

    }
    
    
    public string sIdReferenciaGuia { get; set; }
    public string sRefAdministrativaGuia {get; set;}
    public string sRefOperativaGuia { get; set; }
    public string sRes { get; set; }

    [WebMethod]
    public Respuesta.RespuestaGuiasFacturas fn_ObtenerFacturasGuias(UsuarioWs objUsuarioWs,string sIdReferencia, string sRefAdministrativa, string sRefOperativa, List<GuiaFacturasWs> lstWSGuiaFacturas)
    {
        //Se instancia clase errores
        Respuesta.RespuestaGuiasFacturas objRespuesta = new Respuesta.RespuestaGuiasFacturas();
        objRespuesta.lstWsGuiaFacturas = new List<GuiaFacturasWs>();
        objRespuesta.lsErrores = new List<string>();

        try {
            //Se valida el usuario y contraseña
            if(objUsuarioWs.fn_ValidarUsuarioContrasenia(objUsuarioWs))
            {
                //Se valida que el formato de sIdReferencia, sRefAdministrativa, sRefOperativa sea correcto
                fn_validarDatosReferencia(objRespuesta,sIdReferencia, sRefAdministrativa, sRefOperativa);
                if (objRespuesta.iTotalIncorrectas==0)
                {
                    if (fn_ValidarExisteReferencia(sIdReferencia,sRefAdministrativa,sRefOperativa))
                    {

                        //+++++++++++++++++++Se recorren cada una de las guias recibidas++++++++++++++++++++++++++++
                        foreach (GuiaFacturasWs oGuiaFactura in lstWSGuiaFacturas)
                        {
                            ////Se valida que la guia no este vacia y que tenga house o master 
                            if ((oGuiaFactura.sGuiaMaster != "" && oGuiaFactura.sGuiaMaster != null) || (oGuiaFactura.sGuiaHouse != "" && oGuiaFactura.sGuiaHouse != null))
                            {
                                //Se valida que la Guia Exista
                                if (fn_ValidarExisteGuia(oGuiaFactura.sGuiaMaster.ToString(), oGuiaFactura.sGuiaHouse.ToString()))
                                {
                                    //Se valida y obtienen los datos de la referencia
                                    ws_nadsi_facturas_guias objFactGuias = new ws_nadsi_facturas_guias();
                                    fn_ObtenerDatosSubReferencia(objFactGuias, oGuiaFactura.sGuiaMaster, oGuiaFactura.sGuiaHouse, sIdReferencia);

                                    if (objFactGuias.sRes == "1")
                                    {

                                        //Se obtienen los datos de la referencia
                                        ws_nadsi_facturas objWSNadsiFacturas = new ws_nadsi_facturas();
                                        // se declara objeto de respuesta
                                        Respuesta.RespuestaFactura objRespuestaFactura = new Respuesta.RespuestaFactura();
                                        //Se descompone arreglo facturas
                                        //objWSNadsiFacturas.fn_ObtenerFacturas(objUsuarioWs, objFactGuias.sIdReferenciaGuia, objFactGuias.sRefAdministrativaGuia, objFactGuias.sRefOperativaGuia, oGuiaFactura.lstFacturas);
                                        objRespuestaFactura = objWSNadsiFacturas.fn_ObtenerFacturas(objUsuarioWs, sIdReferencia, objFactGuias.sRefAdministrativaGuia, objFactGuias.sRefOperativaGuia, oGuiaFactura.lstFacturas);

                                        if (!objRespuestaFactura.bError)
                                        {
                                            //Se captura éxito
                                            objRespuesta.bError = false;
                                            objRespuesta.sMensaje = "Servicio ejecutado con éxito";
                                            //objRespuesta.lstWsGuiaFacturas = lstWSGuiaFacturas;
                                            objRespuesta.iTotalRecibidas = lstWSGuiaFacturas.Count;
                                            objRespuesta.iTotalCorrectas = lstWSGuiaFacturas.Count;
                                        }
                                        else {
                                            // error con la factura
                                            objRespuesta.bError = true;
                                            objRespuesta.lsErrores.Add("| "+objRespuestaFactura.sMensaje +" |");
                                            objRespuesta.iTotalRecibidas = lstWSGuiaFacturas.Count;
                                            objRespuesta.iTotalIncorrectas++;
                                        }

                                    }
                                    else {
                                        objRespuesta.bError = true;
                                        objRespuesta.lsErrores.Add("La referencia no existe en el catalogo actual ");
                                        objRespuesta.iTotalRecibidas = lstWSGuiaFacturas.Count;
                                        objRespuesta.iTotalIncorrectas++;
                                    }

                                }
                                else
                                {
                                    objRespuesta.bError = true;
                                    objRespuesta.iTotalRecibidas = lstWSGuiaFacturas.Count;
                                    objRespuesta.iTotalIncorrectas++;
                                    objRespuesta.lstWsGuiaFacturas = lstWSGuiaFacturas;
                                    objRespuesta.lsErrores.Add("La relación "+oGuiaFactura.sGuiaMaster+" | "+oGuiaFactura.sGuiaHouse+" no existe en el catalogo actual ");
                                }

                            }
                            else
                            {
                                objRespuesta.bError = true;
                                objRespuesta.iTotalRecibidas = lstWSGuiaFacturas.Count;
                                objRespuesta.iTotalIncorrectas++;
                                objRespuesta.lstWsGuiaFacturas = lstWSGuiaFacturas;
                                objRespuesta.lsErrores.Add("La Guia no puede estar vacia debe contener Guia House o Guia Master");
                            }

                        }
                        //+++++++++++++++++++Se recorren cada una de las guias recibidas++++++++++++++++++++++++++++

                    }
                    else 
                    {
                        //Se captura error
                        objRespuesta.bError = true;
                        objRespuesta.iTotalRecibidas = lstWSGuiaFacturas.Count;
                        objRespuesta.iTotalCorrectas = 0;
                        objRespuesta.iTotalIncorrectas = lstWSGuiaFacturas.Count;
                        objRespuesta.lstWsGuiaFacturas = lstWSGuiaFacturas;
                        objRespuesta.sMensaje = "No existe la Referencia que corresponde a los datos ingresados | refLogistica, refAdministrativa, ref Operativa";
                    }
                }
            }
            else
            {
                //Se captura error
                objRespuesta.bError=true;
                objRespuesta.iTotalRecibidas=lstWSGuiaFacturas.Count;
                objRespuesta.iTotalCorrectas=0;
                objRespuesta.iTotalIncorrectas=lstWSGuiaFacturas.Count;
                objRespuesta.lstWsGuiaFacturas=lstWSGuiaFacturas;
                objRespuesta.sMensaje="Credenciales incorrectas";
            }
        }catch(Exception ex)
        {
            //Se captura error
            objRespuesta.bError = true;           
            objRespuesta.iTotalRecibidas = lstWSGuiaFacturas.Count;
            objRespuesta.iTotalCorrectas = 0;
            objRespuesta.iTotalIncorrectas = lstWSGuiaFacturas.Count;
            objRespuesta.lstWsGuiaFacturas = lstWSGuiaFacturas;
            objRespuesta.sMensaje = "Exception al guardar facturas: " + ex.Message.ToString();
        }
        return objRespuesta;
    }

    #region fn_validarDatosReferencia(objRespuesta ,sIdReferencia ,sRefAdministrativa, sRefOperativa)
    /// <summary>
    /// Metodo que valida los datos generales de la referencia
    /// </summary>
    /// <returns></returns>
    public Respuesta.RespuestaGuiasFacturas fn_validarDatosReferencia(Respuesta.RespuestaGuiasFacturas objRespuesta ,string sIdReferencia, string sRefAdministrativa, string sRefOperativa)
    {
        //Contador de errores
        int iCont = 0;
        /********** Inicio expresiones regulares **********/
        //Expresión regular para validar números
        Regex regexNumeros = new Regex("^[0-9]+$");
        //Expresión regular para validar letras
        Regex regexLetras = new Regex("^[0-9a-zA-Z-_/]+$");
        /********** Fin expresiones regulares **********/
        //Respuesta.RespuestaGuiasFacturas objRespuesta = new Respuesta.RespuestaGuiasFacturas();

        if (sIdReferencia != "" && sIdReferencia != null)
        {
            if (regexNumeros.IsMatch(sIdReferencia))
            {
                if (sRefAdministrativa != "" && sRefAdministrativa != null)
                {
                    if (regexLetras.IsMatch(sRefAdministrativa))
                    {
                        if (sRefOperativa != "" && sRefOperativa != null)
                        {
                            if (regexLetras.IsMatch(sRefOperativa))
                            {
                                iCont = 0;
                            }
                            else
                            {
                                //Se captura error
                                objRespuesta.bError = true;
                                objRespuesta.sMensaje = "La referencia operativa no puede contener caracteres especiales, unicamente _ , / ";
                                iCont++;
                            }
                        }
                        else
                        {
                            //Se captura error
                            objRespuesta.bError = true;
                            objRespuesta.sMensaje = "La referencia operativa no puede estar vacía. ";
                            iCont++;

                        }
                    }
                    else
                    {
                        //Se captura error
                        objRespuesta.bError = true;
                        objRespuesta.sMensaje = "La referencia administrativa no puede contener caracteres especiales, unicamente _ , / ";
                        iCont++;

                    }
                }
                else
                {
                    //Se captura error
                    objRespuesta.bError = true;
                    objRespuesta.sMensaje = "La referencia administrativa no puede estar vacía. ";
                    iCont++;

                }
            }
            else
            {
                //Se captura error
                objRespuesta.bError = true;
                objRespuesta.sMensaje = "El ID de la referencia solo acepta caracteres numericos. ";
                iCont++;

            }            
        }
        else
        {
            //Se captura error
            objRespuesta.bError = true;
            objRespuesta.sMensaje = "El ID de la referencia no puede estar vacío. ";
            iCont++;
       
        }

        objRespuesta.iTotalIncorrectas = iCont;
        return objRespuesta;
    
    }
    #endregion

    #region fn_ValidarExisteReferencia(sIdReferencia, sRefAdministrativa, sRefOperativa)
    /// <summary>
    /// Metodo que verifica que exista una referencia asociada al sIdReferencia, sRefAdministrativa, sRefOperativa
    /// </summary>
    /// <param name="sIdReferencia"></param>
    /// <param name="sRefAdministrativa"></param>
    /// <param name="sRefOperativa"></param>
    /// <returns></returns>
    public static Boolean fn_ValidarExisteReferencia(string sIdReferencia, string sRefAdministrativa, string sRefOperativa)
    {
        //string sQuery = "Select COUNT(*) from tReferencia tr " +
        //              "INNER JOIN tSubReferencia tsr ON tsr.idReferencia= tr.idReferencia AND tsr.refAdministrativa=tr.refAdministrativa AND tsr.refOperativa=tr.refOperativa " +
        //              "WHERE tsr.refAdministrativa='" + sRefAdministrativa + "' AND tsr.refOperativa='" + sRefOperativa + "'";
        string sQuery = "SELECT COUNT(*) FROM tReferencia tr INNER JOIN tSubReferencia tsr ON tr.idReferencia=tsr.idReferencia WHERE tsr.refAdministrativa='" + sRefAdministrativa + "' AND tsr.refOperativa='" + sRefOperativa + "' AND tr.idRefLogistica=" + sIdReferencia + "";
        Conexion objConexion = new Conexion();
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[1] == "0")
            return false;
        else

            return true;
    }
    #endregion

    #region fn_ValidarExisteGuia(sGuiaMaster, sGuiaHouse)
    /// <summary>
    /// Metodo que valida la existencia de la Guia
    /// </summary>
    /// <param name="sGuiaMaster"></param>
    /// <param name="sGuiaHouse"></param>
    /// <returns></returns>
    public static Boolean fn_ValidarExisteGuia(string sGuiaMaster, string sGuiaHouse)
    {
        string sQuery = "SELECT COUNT(*) FROM tGuia tg WHERE tg.noGuiaMaster ='" + sGuiaMaster + "' OR tg.noGuiaHouse='" + sGuiaHouse + "' ";
        Conexion obj_conexion = new Conexion();
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[1] == "0")
            return false;
        else
            return true;
    }
    #endregion

    #region fn_ObtenerDatosSubReferencia(oFacturasGuias, sGuiaMaster, sGuiaHouse)
    /// <summary>
    /// Metodo que obtiene los datos de la referencia
    /// </summary>
    /// <param name="sGuiaMaster"></param>
    /// <param name="sGuiaHouse"></param>
    /// <returns></returns>
    public static ws_nadsi_facturas_guias fn_ObtenerDatosSubReferencia(ws_nadsi_facturas_guias oFacturasGuias, string sGuiaMaster, string sGuiaHouse, string sIdRefLogistica)
    {
        string sQuery = "SELECT tr.idReferencia, tsr.refAdministrativa, tsr.refOperativa " +
                        "FROM tReferencia tr " +
                        "INNER JOIN tSubReferencia tsr ON tr.idReferencia=tsr.idReferencia " +
                        "INNER JOIN tGuiaReferencia tgr ON tsr.idSubReferencia= tgr.idSubReferencia " +
                        "INNER JOIN tGuia tg ON tg.idGuia = tgr.idGuia " +
                        "WHERE (tg.noGuiaMaster ='" + sGuiaMaster + "' OR tg.noGuiaHouse='" + sGuiaHouse + "') and  tr.idRefLogistica = '" + sIdRefLogistica + "'";
        List<string> lsCampos;
        
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se llena la lista 
        lsCampos = objConexion.ejecutarConsultaRegistroMultiples(sQuery);

        if (lsCampos.Count > 1)
        {
            //ws_nadsi_facturas_guias objWsFacturasGuias = new ws_nadsi_facturas_guias();
            oFacturasGuias.sIdReferenciaGuia = lsCampos[1].ToString();
            oFacturasGuias.sRefAdministrativaGuia = lsCampos[2].ToString();
            oFacturasGuias.sRefOperativaGuia = lsCampos[3].ToString();
            oFacturasGuias.sRes = lsCampos[0];
            
        }
        else {
            oFacturasGuias.sRes = "0";
        }

        return oFacturasGuias;
    }
    #endregion


}
