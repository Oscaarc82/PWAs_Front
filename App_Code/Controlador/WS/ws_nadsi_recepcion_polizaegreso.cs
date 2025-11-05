using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Xml;
using System.Xml.Serialization;

/// <summary>
/// Descripción breve de ws_nadsi_recepcion_polizaegreso
/// </summary>
[WebService(Namespace = "http://microsoft.com/webservices/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
// [System.Web.Script.Services.ScriptService]
public class ws_nadsi_recepcion_polizaegreso : System.Web.Services.WebService {

    public ws_nadsi_recepcion_polizaegreso () {

        //Elimine la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }


    #region fn_IMpuestoConcor
    /// <summary>
    ///  Metodo para recepcionar los Impuestos
    /// </summary>
    /// <returns></returns>
    [WebMethod]
    public Respuesta.RespuestaImpuesto fn_ImpuestoConcor(UsuarioWs objUsuarioWs, List<ImpuestoWs> LImpuesto)
    {
        //Inicia respuesta Poliza
        Respuesta.RespuestaImpuesto objRespuestaImpuesto = new Respuesta.RespuestaImpuesto();
        //Inicia contador correctas
        objRespuestaImpuesto.iCorrectos = 0;
        //Inicia contador incorrectas
        objRespuestaImpuesto.iIncorrectos = 0;
        //Se asigna codigo de error
        objRespuestaImpuesto.sCodigoError = "";
        //Inicia try
        try
        {
            //Validacion de usuario nuevo
            string[] sResultado = objUsuarioWs.fn_ValidarUsuarioContraseniaWS(objUsuarioWs);
            //Valida usuario
            if (sResultado[0].Equals("1"))
            {
                //Valida que se hayan ingresado por lo menos un impuesto
                if (LImpuesto.Count > 0)
                {
                    //Se instancia la lista de impuestos
                    objRespuestaImpuesto.lImpuesto = new List<ImpuestoWs>();

                    //Recorre cada impuesto que ha sido ingresado
                    foreach (ImpuestoWs objImpuesto in LImpuesto)
                    {
                        //Valida que los datos del impuesto sean correctos
                        objImpuesto.fn_ValidarCampos(objImpuesto);

                        //Valida si existe un error al validar los datos
                        if (!objImpuesto.bError)
                        {
                            //Método para actualizar las información de la poliza en base de datos
                            objImpuesto.fn_AgregarImpuesto(objImpuesto);
                            //Valida respuesta de la base de datos
                            if (!objImpuesto.bError)
                            {
                                //Variable de respuesta de bd
                                objRespuestaImpuesto.bError = false;
                                //Asigna fecha de actualización
                                objRespuestaImpuesto.dFechaActualizacion = DateTime.Now;
                                //Agrega el impuesto a la lista
                                objRespuestaImpuesto.objImpuestoWs = objImpuesto;
                                //Datos para log
                                objImpuesto.iCorrectos = 1;
                                objImpuesto.iIncorrectos = objRespuestaImpuesto.iIncorrectos;
                                //Método para guardar log de carga
                                objImpuesto.fn_LogImpuesto(objImpuesto);
                                //Se asigna codigo de error
                                objImpuesto.sCodigoError = "111";
                            }
                            else
                            {
                                //Incrementa incorrectas
                                objRespuestaImpuesto.iIncorrectos += 1;
                                objRespuestaImpuesto.bError = true;
                                objImpuesto.bError = true;
                                objImpuesto.sCodigoError = "222";
                            }
                        }
                        else
                        {
                            //Error en la validación
                            objRespuestaImpuesto.bError = objImpuesto.bError;
                            //Mensaje de error en la validación
                            objRespuestaImpuesto.sMensaje = objImpuesto.sMensaje;
                            //Se asigna codigo de error
                            objImpuesto.sCodigoError = "222";
                            //Incrementa incorrectas
                            objRespuestaImpuesto.iIncorrectos += 1;
                        }
                        //Se agrega el impuesto a la lista
                        objRespuestaImpuesto.lImpuesto.Add(objImpuesto);
                        //Se carga el log del impuesto
                        objImpuesto.fn_LogImpuestoConcor(objImpuesto);
                    }
                    //Se verifica que no haya error 
                    if (!objRespuestaImpuesto.bError)
                    {
                        //Se asigna mensaje de exito
                        objRespuestaImpuesto.sMensaje = "Los impuestos se agregaron correctamente \nServicio web consumido con éxito";
                        objRespuestaImpuesto.sCodigoError = "111";
                    }
                    else
                    {
                        //Se asigna mensaje a la respuesta, con errores
                        objRespuestaImpuesto.sMensaje = "Existen errores en los impuestos";
                        objRespuestaImpuesto.sCodigoError = "222";
                    }
                }
                else
                {
                    objRespuestaImpuesto.lImpuesto = new List<ImpuestoWs>();
                    objRespuestaImpuesto.lImpuesto = LImpuesto;
                    //Error con los impuestos 
                    objRespuestaImpuesto.bError = true;
                    //Mensaje de error en la validación
                    objRespuestaImpuesto.sMensaje = "No se recibió nungún Impuesto";
                    objRespuestaImpuesto.sCodigoError = "222";
                }
            }
            else
            {
                //Existe error
                objRespuestaImpuesto.bError = true;
                //Se manda error de contraseñas
                objRespuestaImpuesto.sMensaje = sResultado[2];
                //Se asigna el codigo de error
                objRespuestaImpuesto.sCodigoError = sResultado[1];
                //Asigna fecha de actualización
                objRespuestaImpuesto.dFechaActualizacion = DateTime.Now;
                //Operaciones correctas
                objRespuestaImpuesto.iCorrectos = 0;
                //Operaciones incorrectas
                objRespuestaImpuesto.iIncorrectos = 1;
            }
        }
        catch (Exception ex)
        {
            //Existe error
            objRespuestaImpuesto.bError = true;
            //Atrapa exepción al actualizar pedimento
            objRespuestaImpuesto.sMensaje = ex.ToString();
            //Asigna fecha de actualización
            objRespuestaImpuesto.dFechaActualizacion = DateTime.Now;
            //Operaciones correctas
            objRespuestaImpuesto.iCorrectos = 0;
            //Operaciones incorrectas
            objRespuestaImpuesto.iIncorrectos = 1;
            //Se asigna el codigo de error
            objRespuestaImpuesto.sCodigoError = "222";
        }

        //StringWriter sWriter = new StringWriter();
        //XmlTextWriter xtWriter = null;
        //try
        //{
        //    XmlSerializer xSerial = new XmlSerializer(objRespuestaImpuesto.GetType());
        //    xtWriter = new XmlTextWriter(sWriter);
        //    xSerial.Serialize(xtWriter, objRespuestaImpuesto);
        //}
        //finally
        //{
        //    sWriter.Close();
        //    if (xtWriter != null)
        //    {
        //        xtWriter.Close();
        //    }
        //}

        //Retorna respuesta
        return objRespuestaImpuesto;
    }
    #endregion


    #region fn_PagoPedimento
    /// <summary>
    ///  Metodo para registrar la fecha de pago del pedimento
    /// </summary>
    /// <returns></returns>
    [WebMethod]
    public string[] fn_PagoPedimento(string sUsuario, string sContrasenia, string sAduana, string sPatente, string sPedimento, string sFechaPago)
    {
        //Clase para validar formatos
        ExpresionRegular objExpresionRegular = new ExpresionRegular();
        //Se crea bandera de errores
        int iContError = 0;
        //Se crea variable de mensaje
        string sContError = "";
        //Se crea arreglo de datos a devolver
        string[] arrResultado = new string[2];
        
        //Se instancia la clase
        UsuarioWs objUsuario = new UsuarioWs();
        //Se pasan los parametros
        objUsuario.sUsuario = sUsuario;
        objUsuario.sContrasenia = sContrasenia;

        //Se quitan los espacios en blanco
        sAduana = sAduana.Trim();
        sPatente = sPatente.Trim();
        sPedimento = sPedimento.Trim();
        sFechaPago = sFechaPago.Trim();

        //Se valida si el usuario existe
        if (objUsuario.fn_ValidarUsuarioContrasenia(objUsuario))
        {
            //Valida formato sAduana
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, sAduana, "^[0-9]{3}$", 3, 3, "sAduana: No debe de estar vació y solo se permiten 3 dígitos | ");
            //Valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContError++;
                sContError += objExpresionRegular.sMensaje;
            }
            //Valida formato sFechaPago
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, sPatente, "^[0-9]{4}$", 4, 4, "sPatente: No debe de estar vació y solo se permiten 4 dígitos | ");
            //Valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContError++;
                sContError += objExpresionRegular.sMensaje;
            }
            //Valida formato sFechaPago
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, sPedimento, "^[0-9]{7}$", 7, 7, "sPedimento: No debe de estar vació y solo se permiten 7 dígitos | ");
            //Valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContError++;
                sContError += objExpresionRegular.sMensaje;
            }
            //Valida formato sFechaPago
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, sFechaPago, "^[0-9]{4}[-]{1}[0-9]{2}[-]{1}[0-9]{2}$", 10, 10, "El formato de la fecha es incorrecto, el correcto es: aaaa-mm-dd |");
            //Valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContError++;
                sContError += objExpresionRegular.sMensaje;
            }

            //Si no hay error en los campos
            if (iContError == 0)
            {
                //Se valida si existe el pedimento
                if (fn_ValidarPedimento(sAduana, sPatente, sPedimento))
                {
                    //Se actualiza la fecha de pago de pedimento en la tabla
                    if (fn_ActualizaFechaPedimento(sAduana, sPatente, sPedimento, sFechaPago))
                    {
                        //Se retorna el mensaje de error
                        arrResultado[0] = "111";
                        arrResultado[1] = "Fecha de Pago registrada correctamente";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        arrResultado[0] = "222";
                        arrResultado[1] = "Ocurrió un error al actualizar el pedimento";
                    }
                }
                else
                {
                    //Se retorna el mensaje de error
                    arrResultado[0] = "222";
                    arrResultado[1] = "El pedimento no existe";
                }
            }
            else
            {
                arrResultado[0] = "222";
                arrResultado[1] = sContError;
            }
        }
        else
        {
            //Se retorna el mensaje de error
            arrResultado[0] = "222";
            arrResultado[1] = "El usuario o la contraseña son incorrectos";
        }

        //Se guarda el log 
        fn_GuardarLogPedimento(sAduana, sPatente, sPedimento, sFechaPago, arrResultado[1]);
        //Se regresa el resultado
        return arrResultado;
    }
    #endregion 

    /// <summary>
    /// Se valida si existe el pedimento
    /// </summary>
    /// <param name="sAduana"></param>
    /// <param name="sPatente"></param>
    /// <param name="sPedimento"></param>
    /// <returns></returns>
    public bool fn_ValidarPedimento(string sAduana,string sPatente,string sPedimento)
    {
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        //Se crea la consulta
        string sQuery = "select count(idPedimento) from tPedimento where idAduana in(select idAduana from cAduana where aduana='"+sAduana+"') "+
                        "and idPatente = (select idPatente from cPatente where patente = '"+sPatente+"') and pedimento = '"+sPedimento+"'";
        //Se ejecuta la consulta
        string[] sResOut=objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se valida la existencia
        if (int.Parse(sResOut[1]) > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    #region fn_ActualizaFechaPedimento
    /// <summary>
    /// Método para actualizar la fecha de pago del pedimento
    /// </summary>
    /// <param name="sAduana"></param>
    /// <param name="sPatente"></param>
    /// <param name="sPedimento"></param>
    /// <param name="sFechaPago"></param>
    /// <returns></returns>
    public bool fn_ActualizaFechaPedimento(string sAduana, string sPatente, string sPedimento, string sFechaPago)
    {
        try
        {
            //Se instancia la clase
            Conexion objConexion = new Conexion();
            //Se crea la consulta
            string sQuery = "update tPedimento set fechaPago='"+sFechaPago+"' where idAduana in(select idAduana from cAduana where aduana='"+sAduana+"') "+
                            "and idPatente = (select idPatente from cPatente where patente = '"+sPatente+"') and pedimento = '"+sPedimento+"'";
            //Se ejecuta la consulta
            string[] sResOut = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (sResOut[0] == "1")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        catch (Exception)
        {
            return false;
        }
    }
    #endregion

    #region fn_GuardarLogPedimento
    /// <summary>
    /// Método para guardar el log de la fecha de  pago del pedimento
    /// </summary>
    /// <param name="sUsuario"></param>
    /// <param name="sContrasenia"></param>
    /// <param name="sAduana"></param>
    /// <param name="sPatente"></param>
    /// <param name="sPedimento"></param>
    /// <param name="sFechaPago"></param>
    public void fn_GuardarLogPedimento(string sAduana, string sPatente, string sPedimento, string sFechaPago, string sObservacion)
    {
        try
        {
            //Se instancia la clase
            Conexion objConexion = new Conexion();
            //Se crea la consulta
            string sQuery = "insert into tLogFechaPagoPedimento(aduana,patente,pedimento,fechaPago,fechaRecepcion,observacion)"+
                        "values('"+sAduana+"', '"+sPatente+"', '"+sPedimento+"', '"+sFechaPago+"', GETDATE(), '"+sObservacion+"')";
            //Se ejecuta la consulta
            objConexion.ejecutarComando(sQuery);
        }
        catch (Exception)
        {

        }
    }
    #endregion
}