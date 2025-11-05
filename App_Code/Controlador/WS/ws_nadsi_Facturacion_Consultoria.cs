using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

/// <summary>
/// Web Service que permite cargar los datos de una cuenta y procesarse dentro del sistema para su posterior facturación.
/// </summary>
[WebService(Namespace = "http://microsoft.com/webservices/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
// [System.Web.Script.Services.ScriptService]
public class ws_nadsi_Facturacion_Consultoria : System.Web.Services.WebService
{

    public ws_nadsi_Facturacion_Consultoria()
    {

        //Elimine la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }

    /// <summary>
    /// Método que permite registrar un folio con servicios a facturar
    /// </summary>
    /// <param name="objUsuarioWs"></param>
    /// <param name="sInstancia"></param>
    /// <param name="sRefAdministrativa"></param>
    /// <param name="sRefOperativa"></param>
    /// <param name="sRFCCliente"></param>
    /// <param name="sFolioTransitorio"></param>
    /// <param name="sArrServicios"></param>
    /// <param name="sMoneda"></param>
    /// <param name="dTipoCambio"></param>
    /// <returns></returns>
    [WebMethod]
    public Respuesta.RespuestaFacturacionConsultoria fn_CargarFolioFacturar(UsuarioWs objUsuarioWs, string sInstancia, string sRefAdministrativa, string sRefOperativa, string sRFCCliente, string sFolioTransitorio, string sArrServicios, string sMoneda, decimal dTipoCambio)
    {
        //Se instancia clase de respuesta facturacion consultoria
        Respuesta.RespuestaFacturacionConsultoria objRespuesta = new Respuesta.RespuestaFacturacionConsultoria();
        //Se instancia clase para realizar validaciones con metodos de clase
        FacturacionConsultoria objFacturacionConsultoria = new FacturacionConsultoria();
        //Se instancia clase para validar formatos
        ExpresionRegular objExpresionRegular = new ExpresionRegular();

        //Se llenan atributos de clase FacturacionConsultoria
        objFacturacionConsultoria.sInstancia = sInstancia;
        objFacturacionConsultoria.sRefAdministrativa = sRefAdministrativa;
        objFacturacionConsultoria.sRefOperativa = sRefOperativa;
        objFacturacionConsultoria.sRFCCliente = sRFCCliente;
        objFacturacionConsultoria.sFolioTransitorio = sFolioTransitorio;
        objFacturacionConsultoria.sArrServicios = sArrServicios;
        objFacturacionConsultoria.sMoneda = sMoneda;
        objFacturacionConsultoria.dTipoCambio = dTipoCambio;

        //Se llena variable con nombre de WS para validar usuario y contraseña
        string sNombreWS = "ws_nadsi_Facturacion_Consultoria";

        try
        {
            //VALIDACIÓN DE DATOS DE ENTRADA

            //Se valida usuario y contraseña
            if (objUsuarioWs.fn_ValidarUsuarioContraseniaGenerico(objUsuarioWs, sNombreWS))
            {
                //Se llama metodo para validaciones
                fn_ValidarDatos(objFacturacionConsultoria, objRespuesta, objUsuarioWs);

                //Se valida que no existan errores para continuar
                if (objRespuesta.bError == false)
                {
                    //Se realiza insercion de Datos               
                    objFacturacionConsultoria.fn_InsertarDatosCuentaFacturacion(objFacturacionConsultoria, objRespuesta);
                }
            }
            else
            {
                //Se captura error                
                objRespuesta.bError = true;
                objRespuesta.sMensaje = " Usuario o contraseña incorrectos. ";
                objRespuesta.sCodigoError = "222";
                //Se registra Log de Facturacion Consultoria
                objFacturacionConsultoria.fn_LogFacturacionConsultoria(objFacturacionConsultoria, objRespuesta);
            }
        }
        catch (Exception ex)
        {
            //respuesta de error
            objRespuesta.bError = true;
            objRespuesta.sMensaje = ex.Message;
            objRespuesta.sCodigoError = "333";
            //Se registra Log de Facturacion Consultoria
            objFacturacionConsultoria.fn_LogFacturacionConsultoria(objFacturacionConsultoria, objRespuesta);
        }
        //se retorna respuesta
        return objRespuesta;
    }

    /// <summary>
    /// Método que permite validar los datos de entrada y retornar errores que puedan surgir
    /// </summary>
    /// <param name="objFacturacionConsultoria"></param>
    /// <param name="objRespuesta"></param>
    /// <param name="objUsuarioWs"></param>
    public void fn_ValidarDatos(FacturacionConsultoria objFacturacionConsultoria, Respuesta.RespuestaFacturacionConsultoria objRespuesta, UsuarioWs objUsuarioWs)
    {
        string sMensajeError = "";
        int icontadorError = 0;
        ExpresionRegular objExpresionRegular = new ExpresionRegular();


        //Se valida que la instancia no este vacia
        if (objFacturacionConsultoria.sInstancia == "")
        {
            //Se captura error
            icontadorError++;
            sMensajeError += " La instancia no puede estar vacía. |";
        }else if (!objUsuarioWs.fn_ExisteInstancia(objFacturacionConsultoria.sInstancia)) //Se valida que la instancia exista
        {
            //Se captura error
            icontadorError++;
            sMensajeError += " La instancia no existe en el catálogo actual. |";
        }

        //Se valida que no este vacia la referenciaAdministrativa    
        if (objFacturacionConsultoria.sRefAdministrativa == "")
        {
            //Se captura error
            icontadorError++;
            sMensajeError += " La referencia administrativa no puede estar vacía. |";
        }
        else
        {
            //Se valida que este correcto el formato de la referenciaAdministrativa                  
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objFacturacionConsultoria.sRefAdministrativa, "^[\\S]+(\\s[\\S]+)*$", 1, 15, " El formato de la referencia Administrativa es incorrecto: debe ser una cadena no vacía de máximo 15 caracteres. ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                //Se captura error
                icontadorError++;
                sMensajeError += objExpresionRegular.sMensaje + "|";
            }
        }

        //Se valida que no este vacia la Referencia Operativa    
        if (objFacturacionConsultoria.sRefOperativa == "")
        {
            //Se captura error
            icontadorError++;
            sMensajeError += " La referencia operativa  no puede estar vacía. |";

        }
        else
        {
            //Se valida que este correcto el formato de la Referencia Operativa                        
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objFacturacionConsultoria.sRefOperativa, "^[\\S]+(\\s[\\S]+)*$", 1, 25, " El formato de la referencia Operativa es incorrecto: debe ser una cadena no vacía de máximo 25 caracteres. ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                //Se captura error
                icontadorError++;
                sMensajeError += objExpresionRegular.sMensaje + "|";

            }
        }

        //Se valida que se encuentre registrada la referencia en el sistema
        if (!objFacturacionConsultoria.fn_ValidaReferenciaExiste(objFacturacionConsultoria.sRefAdministrativa, objFacturacionConsultoria.sRefOperativa))
        {
            //Se captura error
            icontadorError++;
            sMensajeError += " La referencia Administrativa con la referencia Operativa no existe en NADSI o se encuentra en un estatus cerrada. |";

        }

        //Se valida que el rfc del cliente no este vacio 
        if (objFacturacionConsultoria.sRFCCliente == "")
        {
            //Se captura error
            icontadorError++;
            sMensajeError += " El RFC del cliente no puede estar vacío |";

        }
        else
        {
            //Se valida que el formato del RFC este correcto                       
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objFacturacionConsultoria.sRFCCliente, "^[\\S]+(\\s[\\S]+)*$", 1, 15, " EL formato del RFC del Cliente es incorrecto: debe ser una cadena no vacía de máximo 15 caracteres. ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                //Se captura error
                icontadorError++;
                sMensajeError += objExpresionRegular.sMensaje + "|";
            }
            else if (!objFacturacionConsultoria.fn_ValidaClienteExiste(objFacturacionConsultoria.sRFCCliente)) //Se valida que se encuentre registrado el Cliente
            {
                //Se captura error 
                icontadorError++;
                sMensajeError += " EL Cliente no existe en NADSI. |";
            }
        }

        //Se valida que el folio no se encuentre vacío
        if (objFacturacionConsultoria.sFolioTransitorio == "")
        {
            //Se captura error 
            icontadorError++;
            sMensajeError += " El folio Transitorio no puede estar vacío. |";
        }
        else {
            //Se valida que el formato del Folio este correcto                     
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objFacturacionConsultoria.sFolioTransitorio, "^[a-zA-Z0-9-\\/]+$", 1, 20, " El formato del Folio Transitorio es incorrecto, debe ser una cadena sin símbolos de máximo 20 caracteres. ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                //Se captura error
                icontadorError++;
                sMensajeError += objExpresionRegular.sMensaje + "|";
            }
            else if (!objFacturacionConsultoria.fn_ValidaFolioExiste(objFacturacionConsultoria.sFolioTransitorio)) //Se valida que no se encuentre registrado el Folio
            {
                //Se captura error
                icontadorError++;
                sMensajeError += " El folio Transitorio ya existe facturado en el sistema. |";
            }
        }

        //Se construye lista para servicios                                                                 
        List<string> lstServicios = new List<string>();
        int iServicios = 0;
        //Se valida que la cadena de servicios no venga vacia
        if (objFacturacionConsultoria.sArrServicios != "" && objFacturacionConsultoria.sArrServicios != "|")
        {
            lstServicios = objFacturacionConsultoria.sArrServicios.Split('|').ToList();
            iServicios = lstServicios.Count();
        }

        //se verifica que tenga más de un servicio
        if (iServicios >= 1)
        {
            //Se valida que el servicio tenga los datos: Clave servicio a facturar, importe, porcentaje Iva 

            //variable para concatenar datos correctos de servicios
            string sDatosServicio = "";
            //variable para concatenar errores de servicios
            string sErrorDatoServicio = "";
            //variable para contar cantidad de errores
            int iCantidadErrores = 0;

            //Se recorre la lista de servicios para verificar que tenga los datos completos
            for (int i = 0; i < iServicios; i++)
            {
                //variable para contar la cantidad de datos Servicio
                int iDatosServicio = 0;

                //Se valida que la cadena de Datos servicios no venga vacia
                if (lstServicios[i] != "" && lstServicios[i] != ",")
                {
                    //Se crea lista de datos servicio
                    List<string> lstDatosServicio = new List<string>();
                    lstDatosServicio = lstServicios[i].Split(',').ToList();
                    iDatosServicio = lstDatosServicio.Count();

                    //Se valida que se contenga la informacion completa por servicio
                    if (iDatosServicio == 3)
                    {//se valida que contenga tres datos
                        if (lstDatosServicio[0] != "" && lstDatosServicio[1] != "" && lstDatosServicio[2] != "")
                        {
                            //Se valida la existencia de la informacion de datos
                            objFacturacionConsultoria.sCveServicio = lstDatosServicio[0];
                            objFacturacionConsultoria.fn_ValidaServicioExiste(objFacturacionConsultoria);
                            if (objFacturacionConsultoria.bRespuesta == true)
                            { //se obtienen los datos
                                sDatosServicio += objFacturacionConsultoria.sDatosServicio + ",";
                            }
                            else
                            { //se concatena error
                                sErrorDatoServicio += "La clave de servicio " + lstDatosServicio[0] + " : no se encuentra registrada, ";
                                iCantidadErrores++;
                            }

                            //Se valida que el importe sea en formato decimal
                            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, lstDatosServicio[1], "^[0-9]+([.][0-9]+)?$", "El importe " + lstDatosServicio[1] + ": debe ser en formato decimal");
                            //Verifica la respuesta
                            if (!objExpresionRegular.bError)
                            { //se concatena error
                                sErrorDatoServicio += objExpresionRegular.sMensaje + ",";
                                iCantidadErrores++;
                            }
                            else
                            {
                                //se obtienen los datos con el importe
                                sDatosServicio += lstDatosServicio[1] + ",";
                            }

                            //Se valida que el porcentaje de IVA sea de tipo entero 
                            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, lstDatosServicio[2], "^[0-9]+$", 1, 3, "El porcentaje de IVA " + lstDatosServicio[2] + ": debe ser solo formato numérico.");
                            //Verifica la respuesta
                            if (!objExpresionRegular.bError)
                            { //se concatena error
                                sErrorDatoServicio += objExpresionRegular.sMensaje;
                                iCantidadErrores++;
                            }
                            else
                            {
                                //se obtienen los datos con el importe y el porcentaje IVA
                                sDatosServicio += lstDatosServicio[2] + ",";
                            }

                        }
                        else
                        {//se concatena error
                            sErrorDatoServicio += " El servicio no cuenta con la informacion completa: Clave servicio a facturar, importe y porcentaje de Iva separado por coma";
                            iCantidadErrores++;
                        }
                    }
                    else
                    {//se concatena error
                        sErrorDatoServicio += " El servicio no cuenta con la informacion completa: Clave servicio a facturar, importe y porcentaje de Iva separado por coma";
                        iCantidadErrores++;
                    }

                    //Se elimina la ultima (,) que tengan las cadenas
                    //se obtienen los datos correctos por servicio
                    sDatosServicio = sDatosServicio.TrimEnd(',') + "]";
                    //se obtienen los errores por servicio
                    sErrorDatoServicio = sErrorDatoServicio.TrimEnd(',') + "]";

                }
            }

            //Se valida si existen errores en Servicios
            if (iCantidadErrores >= 1)
            {
                //Se captura error
                icontadorError++;
                sMensajeError += " Existen errores en los Datos de servicios enviados: " + sErrorDatoServicio.TrimEnd(']') + "|";

            }
            else { //Se enviandatos de servicios en el objeto
                objFacturacionConsultoria.sDatosServicio = sDatosServicio.TrimEnd(']');
            }
        }
        else {
            //Se captura error
            icontadorError++;
            sMensajeError += " Se debe de incluir por lo menos un servicio. |";
        }

        //Se valida que la moneda no este vacía
        if (objFacturacionConsultoria.sMoneda == "")
        {
            //Se captura error
            icontadorError++;
            sMensajeError += " La moneda no puede estar vacía. |";

        }else if (objFacturacionConsultoria.sMoneda.Replace(" ", "").ToUpper() != "MXN" && objFacturacionConsultoria.sMoneda.Replace(" ", "").ToUpper() != "USD") //Se valida el formato de la moneda
        {
            //Se captura error
            icontadorError++;
            sMensajeError += " El formato de la moneda es incorrecto, debe ser MXN o USD. |";
        }

        //Se valida que el tipo de cambio sea 0 si es en MXN u otra cantidad si es en USD
        if (objFacturacionConsultoria.dTipoCambio == 0 && objFacturacionConsultoria.sMoneda.Replace(" ", "").ToUpper() == "MXN" || objFacturacionConsultoria.dTipoCambio != 0 && objFacturacionConsultoria.sMoneda.Replace(" ", "").ToUpper() == "USD")
        {
            //Se valida formato del tipo de cambio
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objFacturacionConsultoria.dTipoCambio.ToString(), "^[0-9]+([.][0-9]{1,5})?$", " El tipo de cambio: Admite como máximo 5 dígitos después del punto. Formato sin comas, ni símbolos. ");

            //Valida la respuesta
            if (!objExpresionRegular.bError)
            {   //Se captura error
                icontadorError++;
                sMensajeError += objExpresionRegular.sMensaje + "|";
            }
        }
        else
        {
            //Se captura error
            icontadorError++;
            sMensajeError += " Solo la cuenta en MXN debe incluir 0 en el Tipo de Cambio.|";
        }

        //Se verifica si existieron errores
        if (icontadorError == 0)
        {
            //Si no exitieron errores retorna false
            objRespuesta.bError = false;
        }
        else
        {
            //Se registra error
            objRespuesta.bError = true;
            objRespuesta.sCodigoError = "222";
            objRespuesta.sMensaje = sMensajeError;
            //Se registra Log de Facturacion Consultoria
            objFacturacionConsultoria.fn_LogFacturacionConsultoria(objFacturacionConsultoria, objRespuesta);

        }

    }
}
