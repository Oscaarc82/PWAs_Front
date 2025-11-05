using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

public class PedimentoWs
{
    //constructor de la clase
    public PedimentoWs()
    {

    }
    //Atributos de a clase
    public int iIdReferencia { get; set; }
    public string sNoReferenciaAdministrativa { get; set; }
    public string sNoReferenciaOperativa { get; set; }
    public string sAduana { get; set; }
    public string sPatente { get; set; }
    public string sPedimento { get; set; }
    public string sClaveDocumento { get; set; }
    public float fTipoCambio { get; set; }
    public string dFechaPago { get; set; }
    public float fValorAduan { get; set; }
    public float fValorComercial { get; set; }
    public float fImpuestosPagados { get; set; }
    public float fImpuestosAfianzados { get; set; }
    public float fPartidaPresupuestal { get; set; }
    public float fGastosDirectosCliente { get; set; }
    public int iNumeroFraccion { get; set; }
    public int iNumeroPartidas { get; set; }
    public int iNumeroRemesas { get; set; }
    public int iNumeroITEMFacturas { get; set; }
    public int iNumeroCoves { get; set; }
    public int iNumeroPartes { get; set; }
    public bool bError { get; set; }
    public string sMensaje { get; set; }

    /// <summary>
    /// Método para validar el formato de los campos del objeto Pedimento
    /// </summary>
    /// <param name="objPedimentoWs"></param>
    /// <returns></returns>
    public void fn_ValidarCampos(PedimentoWs objPedimentoWs)
    {
        try
        {
            //clase para validar formatos
            ExpresionRegular objExpresionRegular = new ExpresionRegular();
            //contador de errores
            int iContErrores = 0;
            //se inicia un mensaje de error
            string sContErrores = "Existen campos que no cumplen las validaciones: ";
            //valida formato iIdReferencia
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objPedimentoWs.iIdReferencia.ToString(), "^[0-9]+$", 1, 100, "iIdReferencia: debe ser número entero | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //valida formato sNoReferenciaAdministrativa
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objPedimentoWs.sNoReferenciaAdministrativa.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 50, "sNoReferenciaAdministrativa: debe ser una cadena no vacía máximo 50 caracteres | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //valida formato sNoReferenciaOperativa
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objPedimentoWs.sNoReferenciaOperativa.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 50, "sNoReferenciaOperativa: debe ser una cadena no vacía máximo 50 caracteres | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //valida formato sAduana
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objPedimentoWs.sAduana.ToString(), "^[0-9]+$", 1, 3, "sAduana: debe ser un entero máximo 3 dígitos | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //valida formato sPatente
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objPedimentoWs.sPatente.ToString(), "^[0-9]{4}$", 4, 4, "sPatente: debe ser un entero de 4 dígitos | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //valida formato sPedimento
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objPedimentoWs.sPedimento.ToString(), "^[0-9]{7}$", 7, 7, "sPedimento: debe ser un entero de 7 dígitos | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //valida formato sClaveDocumento
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objPedimentoWs.sClaveDocumento.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 10, "sClaveDocumento: debe ser una cadena máximo dígitos | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //valida formato fTipoCambio
            objExpresionRegular.fn_ValidaValorFlotante(objExpresionRegular, objPedimentoWs.fTipoCambio.ToString(), "fTipoCambio: número flotante | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //valida formato dFechaPago
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objPedimentoWs.dFechaPago.ToString(), "^[0-9]{4}[-]{1}[0-9]{2}[-]{1}[0-9]{2}$", 10, 10, "dFechaPago: formato correcto aaaa-mm-dd | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //valida formato fValorAduan
            objExpresionRegular.fn_ValidaValorFlotante(objExpresionRegular, objPedimentoWs.fValorAduan.ToString(), "fValorAduan: número flotante | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //valida formato fValorComercial
            objExpresionRegular.fn_ValidaValorFlotante(objExpresionRegular, objPedimentoWs.fValorComercial.ToString(), "fValorComercial: número flotante | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //valida formato fImpuestosPagados
            objExpresionRegular.fn_ValidaValorFlotante(objExpresionRegular, objPedimentoWs.fImpuestosPagados.ToString(), "fImpuestosPagados: número flotante | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //valida formato fImpuestosAfianzados
            objExpresionRegular.fn_ValidaValorFlotante(objExpresionRegular, objPedimentoWs.fImpuestosAfianzados.ToString(), "fImpuestosAfianzados: número flotante | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //valida formato fPartidaPresupuestal
            objExpresionRegular.fn_ValidaValorFlotante(objExpresionRegular, objPedimentoWs.fPartidaPresupuestal.ToString(), "fPartidaPresupuestal: número flotante | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //valida formato fGastosDirectosCliente
            objExpresionRegular.fn_ValidaValorFlotante(objExpresionRegular, objPedimentoWs.fGastosDirectosCliente.ToString(), "fGastosDirectosCliente: número flotante | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //valida formato iNumeroFracción
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objPedimentoWs.iNumeroFraccion.ToString(), "^[0-9]+$", 1, 100, "iNumeroFracción: debe ser un número entero. | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //valida formato iNumeroPartidas
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objPedimentoWs.iNumeroPartidas.ToString(), "^[0-9]+$", 1, 100, "iNumeroPartidas: debe ser un número entero. | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //valida formato iNumeroRemesas
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objPedimentoWs.iNumeroRemesas.ToString(), "^[0-9]+$", 1, 100, "iNumeroRemesas: debe ser un número entero. | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //valida formato iNumeroITEMFacturas
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objPedimentoWs.iNumeroITEMFacturas.ToString(), "^[0-9]+$", 1, 100, "iNumeroITEMFacturas: debe ser un número entero. | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //valida formato iNumeroCoves
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objPedimentoWs.iNumeroCoves.ToString(), "^[0-9]+$", 1, 100, "iNumeroCoves: debe ser un número entero. | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //valida formato iNumeroPartes
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objPedimentoWs.iNumeroPartes.ToString(), "^[0-9]+$", 1, 100, "iNumeroPartes: debe ser un número entero | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }

            //valida si exitió algún error en la validación
            if (iContErrores == 0)
            {
                //no existió error
                objPedimentoWs.bError = false;
            }
            else
            {
                //existió error
                objPedimentoWs.bError = true;
            }
            objPedimentoWs.sMensaje = sContErrores;
        }
        catch (Exception ex)
        {
            //atrapa excepcion al validar campos
            objPedimentoWs.bError = true;
            objPedimentoWs.sMensaje = "Error al validar campos: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para actualizar las información del pedimento en base de datos
    /// </summary>
    /// <param name="objPedimentoWs"></param>
    public void fn_ActualizarPedimento(PedimentoWs objPedimentoWs)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_ActualizarPedimento", 0);
            string[] sResOut = new string[2];
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@iIdReferencia", SqlDbType.Int, objPedimentoWs.iIdReferencia.ToString());
                    objConexion.agregarParametroSP("@sNoReferenciaAdministrativa", SqlDbType.VarChar, objPedimentoWs.sNoReferenciaAdministrativa.ToString());
                    objConexion.agregarParametroSP("@sNoReferenciaOperativa", SqlDbType.VarChar, objPedimentoWs.sNoReferenciaOperativa.ToString());
                    objConexion.agregarParametroSP("@sAduana", SqlDbType.VarChar, objPedimentoWs.sAduana.ToString());
                    objConexion.agregarParametroSP("@sPatente", SqlDbType.VarChar, objPedimentoWs.sPatente.ToString());
                    objConexion.agregarParametroSP("@sPedimento", SqlDbType.VarChar, objPedimentoWs.sPedimento.ToString());
                    objConexion.agregarParametroSP("@sClaveDocumento", SqlDbType.VarChar, objPedimentoWs.sClaveDocumento.ToString());
                    objConexion.agregarParametroSP("@fTipoCambio", SqlDbType.Float, objPedimentoWs.fTipoCambio.ToString());
                    objConexion.agregarParametroSP("@dFechaPago", SqlDbType.VarChar, objPedimentoWs.dFechaPago.ToString());
                    objConexion.agregarParametroSP("@fValorAduan", SqlDbType.Float, objPedimentoWs.fValorAduan.ToString());
                    objConexion.agregarParametroSP("@fValorComercial", SqlDbType.Float, objPedimentoWs.fValorComercial.ToString());
                    objConexion.agregarParametroSP("@fImpuestosPagados", SqlDbType.Float, objPedimentoWs.fImpuestosPagados.ToString());
                    objConexion.agregarParametroSP("@fImpuestosAfianzados", SqlDbType.Float, objPedimentoWs.fImpuestosAfianzados.ToString());
                    objConexion.agregarParametroSP("@fPartidaPresupuestal", SqlDbType.Float, objPedimentoWs.fPartidaPresupuestal.ToString());
                    objConexion.agregarParametroSP("@fGastosDirectosCliente", SqlDbType.Float, objPedimentoWs.fGastosDirectosCliente.ToString());
                    objConexion.agregarParametroSP("@iNumeroFraccion", SqlDbType.Int, objPedimentoWs.iNumeroFraccion.ToString());
                    objConexion.agregarParametroSP("@iNumeroPartidas", SqlDbType.Int, objPedimentoWs.iNumeroPartidas.ToString());
                    objConexion.agregarParametroSP("@iNumeroRemesas", SqlDbType.Int, objPedimentoWs.iNumeroRemesas.ToString());
                    objConexion.agregarParametroSP("@iNumeroITEMFacturas", SqlDbType.Int, objPedimentoWs.iNumeroITEMFacturas.ToString());
                    objConexion.agregarParametroSP("@iNumeroCoves", SqlDbType.Int, objPedimentoWs.iNumeroCoves.ToString());
                    objConexion.agregarParametroSP("@iNumeroPartes", SqlDbType.VarChar, objPedimentoWs.iNumeroPartes.ToString());

                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[0] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objPedimentoWs.bError = false;
                        objPedimentoWs.sMensaje = (sResOut[1].ToString() == "2" ? "Pedimento actualizado con éxito" : "Pedimento integrado con éxito");
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objPedimentoWs.bError = true;
                        objPedimentoWs.sMensaje = "Error al actualizar pedimento: " + sResOut[0];
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objPedimentoWs.bError = true;
                    objPedimentoWs.sMensaje = "Excepción al actualizar pedimento: " + ex.Message.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            //atrapa Exception al guardar en base de fatos
            objPedimentoWs.bError = true;
            objPedimentoWs.sMensaje = "Excepción al guardar pedimento: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para guardar log de pedimento
    /// </summary>
    /// <param name="objPedimentoWs"></param>
    public string fn_LogActualizarPedimento(PedimentoWs objPedimentoWs)
    {   
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //inicia query
            string sQuery = "insert into tLogPedimento(idRefLogistica,refAdministrativa,refOperativa,aduana,patente,pedimento,error,observacion,fechaOperacion)" +
                            " values(" + objPedimentoWs.iIdReferencia + ",'" + objPedimentoWs.sNoReferenciaAdministrativa + "','" + objPedimentoWs.sNoReferenciaOperativa + "',"+
                            " '" + objPedimentoWs.sAduana + "','" + objPedimentoWs.sPatente + "', '" + objPedimentoWs.sPedimento + "',"+
                            " '" + objPedimentoWs.bError + "','" + objPedimentoWs.sMensaje + "',GETDATE())";
            //ejecuta query
            objConexion.ejecutarComando(sQuery);
            return "1";
        }
        catch (Exception ex)
        {
            return ex.Message.ToString();
        }
    }
}
