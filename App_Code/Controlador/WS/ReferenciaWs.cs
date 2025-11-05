using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

public class ReferenciaWs
{
    //constructor de la clase
    public ReferenciaWs()
    {

    }

    /// <summary>
    /// VERSION 3.0
    /// </summary>
    //atributos de la clase
    public int iIdReferencia { get; set; }
    public string sNoReferenciaAdministrativa { get; set; }
    public string sNoReferenciaOperativa { get; set; }
    public string sAduana { get; set; }
    public string sPatente { get; set; }
    public string sPedimento { get; set; }
    public string sTipoMaterial { get; set; }
    public string sEmbarqueMaster { get; set; }
    public string sEmbarqueHouse { get; set; }
    public string sTransportista { get; set; }
    public string sCodigoOficina { get; set; }
    public string sObservacionesCuentaGastos { get; set; }
    public string sNumeroPlantaDestino { get; set; }
    public string sBarco { get; set; }
    public string sNumeroViaje { get; set; }
    public decimal dValorAduana { get; set; }
    public string sRegimen { get; set; }
    public string sFechaImpuestos { get; set; }
    public decimal dImpuestosPagados { get; set; }
    public decimal dImpuestosAfianzados { get; set; }
    public decimal dGastosCliente { get; set; }
    public int iBultos { get; set; }
    public string sFechaArribo { get; set; }
    public decimal dPesoBruto { get; set; }
    public string sDescripcionMercancia { get; set; }
    public string sClaseMercancia { get; set; }
    public string sMarcaMercancia { get; set; }
    public string sFechaImportacion { get; set; }
    public string sObservaciones { get; set; }
    public string sFechaDespacho { get; set; }
    public bool bError { get; set; }
    public string sCodigoError { get; set; }
    public string sMensaje { get; set; }
    public bool bAdvertencia { get; set; }
    public string sMensajeEstado { get; set; }

    /// <summary>
    /// Método para validar el formato de los campos del objeto Referencia
    /// </summary>
    /// <param name="objReferenciaWs"></param>
    public void fn_ValidarCampos(ReferenciaWs objReferenciaWs)
    {
        try
        {
            objReferenciaWs.sCodigoError = "000";
            //clase para validar formatos
            ExpresionRegular objExpresionRegular = new ExpresionRegular();
            //contador de errores
            int iContErrores = 0;
            int iContEstado = 0;

            //se inicia un mensaje de error
            string sContErrores = "Existen campos que no cumplen las validaciones: ";
            string sContEstado = "";


            //valida formato iIdReferencia
            //objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objReferenciaWs.iIdReferencia.ToString(), "^[0-9]+$", 1, 100, "iIdReferencia: debe ser número entero | ");
            ////valida la respuesta
            //if (!objExpresionRegular.bError)
            //{
            //    iContErrores += 1;
            //    sContErrores += objExpresionRegular.sMensaje;
            //}
            //valida formato sNoReferenciaAdministrativa
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objReferenciaWs.sNoReferenciaAdministrativa.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 16, "sNoReferenciaAdministrativa: debe ser una cadena no vacía máximo 15 caracteres | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //valida formato sNoReferenciaOperativa
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objReferenciaWs.sNoReferenciaOperativa.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 50, "sNoReferenciaOperativa: debe ser una cadena no vacía máximo 50 caracteres| ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }

            if (!fn_ValidaReferenciaExiste(objReferenciaWs.iIdReferencia, objReferenciaWs.sNoReferenciaAdministrativa, objReferenciaWs.sNoReferenciaOperativa))
            {
                iContErrores += 1;
                sContErrores += "La Referencia no existe | ";
            }

            //valida formato sTipoMaterial
            //if (fn_ValidarTipoMaterial(objReferenciaWs) != 0)
            //{
            //valida formato sTipoMaterial
            //objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objReferenciaWs.sTipoMaterial.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 100, "sTipoMaterial: debe ser una cadena no vacía | ");
            ////valida la respuesta
            //if (!objExpresionRegular.bError)
            //{
            //    iContErrores += 1;
            //    sContErrores += objExpresionRegular.sMensaje;
            //}
            //}
            //else
            //{
            //    iContErrores += 1;
            //    sContErrores += "sTipoMaterial: nombre de tipo material no existente en el catalogo de tipo material | ";
            //}
            if (objReferenciaWs.sTipoMaterial.ToString().Length > 0)
            {
                if (fn_ValidarTipoMaterial(objReferenciaWs) != 0)
                {
                    //valida formato sTipoMaterial
                    objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objReferenciaWs.sTipoMaterial.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 100, "sTipoMaterial: debe ser una cadena de máximo 100 caracteres | ");
                    //valida la respuesta
                    if (!objExpresionRegular.bError)
                    {
                        iContErrores += 1;
                        sContErrores += objExpresionRegular.sMensaje;
                    }
                }
                else
                {
                    iContErrores += 1;
                    sContErrores += "sTipoMaterial: nombre de tipo material no existente en el catalogo de tipo material | ";
                }
            }

            //valida formato sEmbarqueMaster
            if (objReferenciaWs.sEmbarqueMaster.ToString().Length > 0)
            {
                //objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objReferenciaWs.sEmbarqueMaster.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 50, "sEmbarqueMaster: debe ser una cadena de máximo 50 caracteres | ");
                ////valida la respuesta
                //if (!objExpresionRegular.bError)
                //{
                //    iContErrores += 1;
                //    sContErrores += objExpresionRegular.sMensaje;
                //}
            }
            //valida formato sEmbarqueHouse
            if (objReferenciaWs.sEmbarqueHouse.ToString().Length > 0)
            {
                //objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objReferenciaWs.sEmbarqueHouse.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 50, "sEmbarqueHouse: debe ser una cadena de máximo 50 caracteres | ");
                ////valida la respuesta
                //if (!objExpresionRegular.bError)
                //{
                //    iContErrores += 1;
                //    sContErrores += objExpresionRegular.sMensaje;
                //}
            }
            if (objReferenciaWs.sTransportista.ToString().Length > 0)
            {
                //valida formato sTransportista
                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objReferenciaWs.sTransportista.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 120, "sTransportista: debe ser una cadena de máximo 120 caracteres| ");
                //valida la respuesta
                if (!objExpresionRegular.bError)
                {
                    iContErrores += 1;
                    sContErrores += objExpresionRegular.sMensaje;
                }
            }
            //valida formato sCodigoOficina
            if (fn_ValidarOficina(objReferenciaWs) != 0)
            {
                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objReferenciaWs.sCodigoOficina.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 50, "sCodigoOficina: debe ser una cadena no vacía máximo 50 caracteres | ");
                //valida la respuesta
                if (!objExpresionRegular.bError)
                {
                    iContErrores += 1;
                    sContErrores += objExpresionRegular.sMensaje;
                }
            }
            else
            {
                iContErrores += 1;
                sContErrores += "sCodigoOficina: código numerico no existente en el catalogo de oficinas | ";
            }

            //valida formato sObservacionesCuentaGastos
            if (objReferenciaWs.sObservacionesCuentaGastos.ToString().Length > 0 && objReferenciaWs.sObservacionesCuentaGastos.ToString() != "")
            {
                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objReferenciaWs.sObservacionesCuentaGastos.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 100000, "sObservacionesCuentaGastos: debe ser una cadena no vacía | ");
                //valida la respuesta
                if (!objExpresionRegular.bError)
                {
                    iContErrores += 1;
                    sContErrores += objExpresionRegular.sMensaje;
                }
            }
            //valida formato sNumeroPlantaDestino
            if (objReferenciaWs.sNumeroPlantaDestino.ToString().Length > 0 && objReferenciaWs.sNumeroPlantaDestino.ToString() != "")
            {
                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objReferenciaWs.sNumeroPlantaDestino.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 50, "sNumeroPlantaDestino: debe ser una cadena de máximo 50 caracteres | ");
                //valida la respuesta
                if (!objExpresionRegular.bError)
                {
                    iContErrores += 1;
                    sContErrores += objExpresionRegular.sMensaje;
                }
            }
            //valida formato sBarco
            if (objReferenciaWs.sBarco.ToString().Length > 0 && objReferenciaWs.sBarco.ToString() != "")
            {
                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objReferenciaWs.sBarco.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 50, "sBarco: debe ser una cadena no vacía máximo 50 caracteres | ");
                //valida la respuesta
                if (!objExpresionRegular.bError)
                {
                    iContErrores += 1;
                    sContErrores += objExpresionRegular.sMensaje;
                }
            }
            //valida formato sNumeroViaje
            if (objReferenciaWs.sNumeroViaje.ToString().Length > 0 && objReferenciaWs.sNumeroViaje.ToString() != "")
            {
                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objReferenciaWs.sNumeroViaje.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 50, "sNumeroViaje: debe ser una cadena de máximo 50 caracteres | ");
                //valida la respuesta
                if (!objExpresionRegular.bError)
                {
                    iContErrores += 1;
                    sContErrores += objExpresionRegular.sMensaje;
                }
            }
            //Valor Aduana

            //Regimen

            //Fecha Impuestos
            //try
            //{
            //    DateTime dFecha = DateTime.ParseExact(objReferenciaWs.sFechaImpuestos, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            //    objReferenciaWs.sFechaImpuestos = dFecha.ToString("aaaa-MM-dd");
            //}
            //catch (Exception ex) {
            //    iContErrores += 1;
            //    sContErrores += "sFechaImpuestos: debe ser una fecha con el formato aaaa-mm-dd";
            //}
            //IMpuestos pagados

            //Impuestos afianzados

            //Gastos directos

            //Bultos

            //Fecha Arribo
            //try
            //{
            //    DateTime dFecha = DateTime.ParseExact(objReferenciaWs.sFechaArribo, "yyyy/MM/dd", CultureInfo.InvariantCulture);
            //}
            //catch (Exception ex)
            //{
            //    iContErrores += 1;
            //    sContErrores += "sFechaArribo: debe ser una fecha con el formato aaaa-mm-dd |";
            //}

            //Peso bruto

            //Descripcion mercancia
            if (objReferenciaWs.sDescripcionMercancia.ToString() != "")
            {
                if (objReferenciaWs.sDescripcionMercancia.ToString().Length > 253)
                {
                    objReferenciaWs.sDescripcionMercancia = objReferenciaWs.sDescripcionMercancia.Substring(0, 253);
                }
            }
            //Clase mercancia
            if (objReferenciaWs.sClaseMercancia.ToString() != "")
            {
                if (objReferenciaWs.sClaseMercancia.ToString().Length > 253)
                {
                    objReferenciaWs.sClaseMercancia = objReferenciaWs.sClaseMercancia.Substring(0, 253);
                }
            }
            //Marca mercancia
            if (objReferenciaWs.sMarcaMercancia.ToString() != "")
            {
                if (objReferenciaWs.sMarcaMercancia.ToString().Length > 253)
                {
                    objReferenciaWs.sMarcaMercancia = objReferenciaWs.sMarcaMercancia.Substring(0, 253);
                }
            }
            //Observaciones
            if (objReferenciaWs.sObservaciones.ToString() != "")
            {
                if (objReferenciaWs.sObservaciones.ToString().Length > 253)
                {
                    objReferenciaWs.sObservaciones = objReferenciaWs.sObservaciones.Substring(0, 253);
                }
            }
            ////fecha de importancion
            //if (objReferenciaWs.sFechaImpuestos.ToString().Length > 0 && objReferenciaWs.sFechaImpuestos.ToString() != "")
            //{
            //    objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objReferenciaWs.sFechaImpuestos.ToString(), "^[0-9]{4}[-]{1}[0-9]{2}[-]{1}[0-9]{2}$", 10, 10, "sFechaImpuestos: de ser una fecha con el formato aaaa-mm-dd |");
            //    //Valida la respuesta
            //    if (!objExpresionRegular.bError)
            //    {
            //        iContErrores += 1;
            //        sContErrores += objExpresionRegular.sMensaje;
            //    }
            //}


            //valida si exitió algún error en la validación para verificar el estatus de la referencia
            if (iContErrores == 0)
            {
                //Se crea el query
                string sQuery = " select idEstatusReferencia from tsubreferencia where refAdministrativa = '" + objReferenciaWs.sNoReferenciaAdministrativa + "' and refOperativa = '" + objReferenciaWs.sNoReferenciaOperativa + "' and idRefLogistica =" + objReferenciaWs.iIdReferencia;
                //Se instancia la clase conexión
                Conexion obj_conexion = new Conexion();
                //Se ejecuta el método
                string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);


                //Se retorna el resultado
                if (sRes[1] != "")
                {
                    //Se retorna el resultado
                    // Permitir la actualización en todos los estatus, menos en cerrado y cancelado.
                    if (sRes[1] == "12" || sRes[1] == "6")//(sRes[1] != "2" && sRes[1] != "5" && sRes[1] != "11" && sRes[1] != "15")
                    {
                        //Se crea el query
                        string sQuery2 = " select nomEstatusReferencia from cEstatusReferencia where idEstatusReferencia = " + sRes[1];

                        //Se ejecuta el método
                        string[] sRes2 = obj_conexion.ejecutarConsultaRegistroSimple(sQuery2);

                        iContEstado += 1;
                        sContEstado += " La referencia se encuentra en un estatus " + sRes2[1] + ", y no es posible actualizar. |";
                        iContErrores += 1;
                        sContErrores += sContEstado;
                    }
                }

            }

            //valida si exitió algún error en la validación
            if (iContErrores == 0 && iContEstado == 0)
            {
                //no existió error
                objReferenciaWs.bError = false;

                //el estatus es correcto
                objReferenciaWs.bAdvertencia = false;

                objReferenciaWs.sMensaje = "";
                objReferenciaWs.sMensajeEstado = "";
            }
            else
            {
                //existió error
                objReferenciaWs.bError = true;
                objReferenciaWs.sMensaje = sContErrores;
                objReferenciaWs.sCodigoError = "222";
                //existió error
                objReferenciaWs.bAdvertencia = true;
                objReferenciaWs.sMensajeEstado = sContEstado;
                objReferenciaWs.sCodigoError = "222";

            }

        }
        catch (Exception ex)
        {
            //atrapa excepcion al validar campos
            objReferenciaWs.bError = true;
            objReferenciaWs.sMensaje = "Error al validar campos: " + ex.Message.ToString();
            objReferenciaWs.sCodigoError = "222";
        }
    }

    /// <summary>
    /// Método para actualizar las información de la referencia en base de datos
    /// </summary>
    /// <param name="objReferenciaWs"></param>
    public void fn_ActualizarReferencia(ReferenciaWs objReferenciaWs)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_ActualizarReferencia", 0);
            string[] sResOut = new string[2];
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@iIdReferencia", SqlDbType.Int, objReferenciaWs.iIdReferencia.ToString());
                    objConexion.agregarParametroSP("@sNoReferenciaAdministrativa", SqlDbType.VarChar, objReferenciaWs.sNoReferenciaAdministrativa.ToString());
                    objConexion.agregarParametroSP("@sNoReferenciaOperativa", SqlDbType.VarChar, objReferenciaWs.sNoReferenciaOperativa.ToString());
                    //objConexion.agregarParametroSP("@sAduana", SqlDbType.VarChar, objReferenciaWs.sAduana.ToString());
                    //objConexion.agregarParametroSP("@sPatente", SqlDbType.VarChar, objReferenciaWs.sPatente.ToString());
                    //objConexion.agregarParametroSP("@sPedimento", SqlDbType.VarChar, objReferenciaWs.sPedimento.ToString());
                    objConexion.agregarParametroSP("@sTipoMaterial", SqlDbType.VarChar, objReferenciaWs.sTipoMaterial.ToString());
                    objConexion.agregarParametroSP("@sEmbarqueMaster", SqlDbType.VarChar, objReferenciaWs.sEmbarqueMaster.ToString());
                    objConexion.agregarParametroSP("@sEmbarqueHouse", SqlDbType.VarChar, objReferenciaWs.sEmbarqueHouse.ToString());
                    objConexion.agregarParametroSP("@sTransportista", SqlDbType.VarChar, objReferenciaWs.sTransportista.ToString());
                    objConexion.agregarParametroSP("@sCodigoOficina", SqlDbType.VarChar, objReferenciaWs.sCodigoOficina.ToString());
                    objConexion.agregarParametroSP("@sObservacionesCuentaGastos", SqlDbType.VarChar, objReferenciaWs.sObservacionesCuentaGastos.ToString());
                    objConexion.agregarParametroSP("@sNumeroPlantaDestino", SqlDbType.VarChar, objReferenciaWs.sNumeroPlantaDestino.ToString());
                    objConexion.agregarParametroSP("@sBarco", SqlDbType.VarChar, objReferenciaWs.sBarco.ToString());
                    objConexion.agregarParametroSP("@sNumeroViaje", SqlDbType.VarChar, objReferenciaWs.sNumeroViaje.ToString());
                    objConexion.agregarParametroSP("@dValorAduana", SqlDbType.Decimal, objReferenciaWs.dValorAduana.ToString());
                    objConexion.agregarParametroSP("@sRegimen", SqlDbType.VarChar, objReferenciaWs.sRegimen.ToString());
                    objConexion.agregarParametroSP("@sFechaImpuesto", SqlDbType.VarChar, objReferenciaWs.sFechaImpuestos.ToString());
                    objConexion.agregarParametroSP("@dImpPagados", SqlDbType.Decimal, objReferenciaWs.dImpuestosPagados.ToString());
                    objConexion.agregarParametroSP("@dImpAfianzados", SqlDbType.Decimal, objReferenciaWs.dImpuestosAfianzados.ToString());
                    objConexion.agregarParametroSP("@dGastosDirectos", SqlDbType.Decimal, objReferenciaWs.dGastosCliente.ToString());
                    objConexion.agregarParametroSP("@iBultos", SqlDbType.Int, objReferenciaWs.iBultos.ToString());
                    objConexion.agregarParametroSP("@sFechaArribo", SqlDbType.VarChar, objReferenciaWs.sFechaArribo.ToString());
                    objConexion.agregarParametroSP("@dPesoBruto", SqlDbType.Decimal, objReferenciaWs.dPesoBruto.ToString());
                    objConexion.agregarParametroSP("@sDescripcionMercancia", SqlDbType.VarChar, objReferenciaWs.sDescripcionMercancia.ToString());
                    objConexion.agregarParametroSP("@sClaseMercancia", SqlDbType.VarChar, objReferenciaWs.sClaseMercancia.ToString());
                    objConexion.agregarParametroSP("@sMarcaMercancia", SqlDbType.VarChar, objReferenciaWs.sMarcaMercancia.ToString());
                    objConexion.agregarParametroSP("@sObservaciones", SqlDbType.VarChar, objReferenciaWs.sObservaciones.ToString());
                    objConexion.agregarParametroSP("@sFechaImportacion", SqlDbType.VarChar, objReferenciaWs.sFechaImportacion.ToString());
                    objConexion.agregarParametroSP("@sFechaDespacho", SqlDbType.VarChar, objReferenciaWs.sFechaDespacho.ToString());


                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[0] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objReferenciaWs.bError = false;
                        objReferenciaWs.sMensaje = (sResOut[1].ToString() == "2" ? "Referencia actualizada con éxito" : "Referencia integrada con éxito");
                        objReferenciaWs.sCodigoError = "111";

                        //Se consulta el pedimento en los campos faltantes
                        Pedimento objPedimento = new Pedimento();
                        objPedimento.fn_ValidarInfoPedimento(objReferenciaWs.sNoReferenciaAdministrativa,objReferenciaWs.sNoReferenciaOperativa);
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objReferenciaWs.bError = true;
                        objReferenciaWs.sMensaje = "Error al actualizar referencia: " + sResOut[0];
                        objReferenciaWs.sCodigoError = "222";
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objReferenciaWs.bError = true;
                    objReferenciaWs.sMensaje = "Excepción al actualizar referencia: " + ex.Message.ToString();
                    objReferenciaWs.sCodigoError = "222";
                }
            }
        }
        catch (Exception ex)
        {
            //atrapa Exception al guardar en base de fatos
            objReferenciaWs.bError = true;
            objReferenciaWs.sMensaje = "Excepción al actualizar referencia: " + ex.Message.ToString();
            objReferenciaWs.sCodigoError = "222";
        }
    }

    /// <summary>
    /// Método para guardar log de referencia
    /// </summary>
    /// <param name="objReferenciaWs"></param>
    /// <returns></returns>
    public string fn_LogActualizarReferencia(ReferenciaWs objReferenciaWs, string sInstancia)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //inicia query
            string sQuery = " insert into tLogReferenciaAct(idRefLogistica,refAdministrativa,refOperativa,aduana,patente,pedimento,error,observacion,fechaOperacion,tipoMaterial, " +
                            " embarqueMaster,embarqueHouse,transportista,codigoOficina,observacionesCuentaGastos,numeroPlantaDestino,barco,numeroViaje,instancia" +
                            ",valorAduana,fechaPago,impPagados,bulto,fechaArribo,pesoBruto,descripcionMercancia,claseMercancia,marcaMercancia,observaciones,impAfianzados,regimen,fechaImportacion,fechaDespacho)" +
                            " values(" + objReferenciaWs.iIdReferencia + ",'" + objReferenciaWs.sNoReferenciaAdministrativa + "','" + objReferenciaWs.sNoReferenciaOperativa + "'," +
                            " '" + objReferenciaWs.sAduana + "','" + objReferenciaWs.sPatente + "','" + objReferenciaWs.sPedimento + "','" + objReferenciaWs.bError + "'," +
                            " '" + objReferenciaWs.sMensaje + "',GETDATE(),'" + objReferenciaWs.sTipoMaterial + "','" + objReferenciaWs.sEmbarqueMaster + "'," +
                            " '" + objReferenciaWs.sEmbarqueHouse + "','" + objReferenciaWs.sTransportista + "','" + objReferenciaWs.sCodigoOficina + "','" + objReferenciaWs.sObservacionesCuentaGastos + "'," +
                            " '" + objReferenciaWs.sNumeroPlantaDestino + "','" + objReferenciaWs.sBarco + "','" + objReferenciaWs.sNumeroViaje + "','" + sInstancia + "','" + objReferenciaWs.dValorAduana.ToString() + "'," +
                            "'" + objReferenciaWs.sFechaImpuestos.ToString() + "','" + objReferenciaWs.dImpuestosPagados.ToString() + "','" + objReferenciaWs.iBultos.ToString() + "','" + objReferenciaWs.sFechaArribo.ToString() + "'," +
                            "'" + objReferenciaWs.dPesoBruto.ToString() + "','" + objReferenciaWs.sDescripcionMercancia + "','" + objReferenciaWs.sClaseMercancia + "','" + objReferenciaWs.sMarcaMercancia + "','" + objReferenciaWs.sObservaciones + "'" +
                            ",'" + objReferenciaWs.dImpuestosAfianzados.ToString() + "','" + objReferenciaWs.sRegimen.ToString() + "','" + objReferenciaWs.sFechaImportacion + "','"+objReferenciaWs.sFechaDespacho+"')";
            //ejecuta query
            objConexion.ejecutarComando(sQuery);
            return "1";
        }
        catch (Exception ex)
        {
            return ex.Message.ToString();
        }
    }

    public int fn_ValidarOficina(ReferenciaWs objReferenciaWs)
    {
        int iRes = 0;
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "select COUNT (*) FROM tOficina WHERE codigo ='" + objReferenciaWs.sCodigoOficina + "'";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        return iRes = int.Parse(sRes[1]);
    }
    public int fn_ValidarTipoMaterial(ReferenciaWs objReferenciaWs)
    {
        int iRes = 0;
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para validar embalajes
        string sQuery = "select COUNT (*) FROM cTipoMaterial WHERE nombre ='" + objReferenciaWs.sTipoMaterial + "'";
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        return iRes = int.Parse(sRes[1]);
    }
    #region fn_ValidaReferenciaExiste
    /// <sumary>
    /// Método para validar si la referencia existe
    /// </sumary>
    /// <returns>Retorna true o false dependiendo si el usuario y la contraseña son correctos</returns>
    public  bool fn_ValidaReferenciaExiste(int sIdReferencia, string sReferenciaAdministrativa, string sReferenciaOperativa)
    {
        // se reemplazan los corchetes
        sReferenciaOperativa = sReferenciaOperativa.Replace("[", "/");
        string sQuery = "";
        // se checa si tiene ref Logistica
        sQuery = "SELECT COUNT(idSubreferencia) FROM tSubReferencia tsubr WHERE tsubr.refAdministrativa='" + sReferenciaAdministrativa + "' and tsubr.refOperativa='" + sReferenciaOperativa + "'";
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[1] != "0")
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    #endregion

    public bool fn_CerrarReferencia(string sInstancia,string sRefAdministrativa,string sRefOperativa,string sGuia, string sFechaCierre)
    {
        try
        {
            //Se valida si la guia esta vacia
            sGuia = sGuia != null && sGuia != "" ? sGuia : "";
            //Se instancia la clase
            Conexion objConexion = new Conexion();
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_GuardarRegistroCierreReferencia", 0);
            string[] sResOut = new string[2];
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@sInstancia", SqlDbType.VarChar, sInstancia.ToString());
                    objConexion.agregarParametroSP("@sRefAdministrativa", SqlDbType.VarChar, sRefAdministrativa.ToString());
                    objConexion.agregarParametroSP("@sRefOperativa", SqlDbType.VarChar, sRefOperativa.ToString());
                    objConexion.agregarParametroSP("@sFecha", SqlDbType.VarChar, sFechaCierre.ToString());
                    objConexion.agregarParametroSP("@sGuia", SqlDbType.VarChar, sGuia.ToString());

                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[1] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        return true;
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    //Se valida si se ejecuto correctamente
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        catch (Exception ex)
        {
            return false;
        }
    }

}









