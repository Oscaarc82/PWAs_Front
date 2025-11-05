using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Text;

/// <summary>
/// Descripción breve de PolizaWS
/// </summary>
public class PolizaWs
{
	public PolizaWs()
	{
		
	}
    //atributos de la clase
    public string sInstancia { get; set; } 
    public string sNumeroPoliza { get; set; }
    public string sTipoCheque { get; set; }
    public string sCuentaBanco { get; set; }
    public string sFecha { get; set; }
    public string sFormaPago { get; set; }
    public decimal fImporte { get; set; }
    public string sClaveMoneda { get; set; }
    public decimal fTipoCambio { get; set; }
    public string sComentarios { get; set; }
    public int iNumeroCheque { get; set; }
    public string sNombreBeneficiario { get; set; }
    public string sCliente { get; set; }
    

    //public List<DetallePPWs> lDetallePP_DEV { get; set; }
    public List<DetallePCCWs> lDetallePCC { get; set; }

   // public List<DetalleCNPWs> lDetalleCNP { get; set; }

    public bool bError { get; set; }
    public string sMensaje { get; set; }
    public int iInstanciaExiste { get; set; }
    public int iCorrectos { get; set; }
    public int iIncorrectos { get; set; }

    /// <summary>
    /// Método para validar el formato de los campos del objeto Referencia
    /// </summary>
    /// <param name="objReferenciaWs"></param>
    public void fn_ValidarCampos(PolizaWs objPolizaWs)
    {
        try
        {
            //clase para validar formatos
            ExpresionRegular objExpresionRegular = new ExpresionRegular();
            //se crea instancia a clase conexion 
            Conexion objConexion = new Conexion();
            //contador de errores
            int iContErrores = 0;
            //se inicia un mensaje de error
            string sContErrores = "Existen campos que no cumplen las validaciones: ";


            int iNumDetalle = 1;
            //Se concatenan valores de detalle recorriendo lista lDetallePCC
            for (var i = 0; i < objPolizaWs.lDetallePCC.Count; i++)
            {

                
               // objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, lDetallePCC[i].sReferenciaOperativa, "^((([A-Z,.]|[a-z]|[0-9]|[\\s]|[\\d]|[À-ÿ]))?|([A-Z\\s\\d]*))$", 1, 50, " Referencia Operativa de DetallePCC " + iNumDetalle + " : debe ser una cadena no vacía máximo 50 caracteres | ");

                //valida que no este vacia sReferenciaOperativa
                int iTamañoCadena = lDetallePCC[i].sReferenciaOperativa.Length;
                //valida la respuesta
                if (iTamañoCadena < 1 || iTamañoCadena > 50)
                {
                    iContErrores += 1;
                    sContErrores += " Referencia Operativa de DetallePCC " + iNumDetalle + " : debe ser una cadena no vacía máximo 50 caracteres | ";
                }
                else
                {

                    //valida que no este vacia  sReferenciaAdministrativa
                    //objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, lDetallePCC[i].sReferenciaAdministrativa, "^((([A-Z,.]|[a-z]|[0-9]|[\\s]|[\\d]|[À-ÿ]))?|([A-Z\\s\\d]*))$", 1, 50, " Referencia Administrativa de DetallePCC " + iNumDetalle + " : debe ser una cadena no vacía máximo 50 caracteres | ");
                   
                    //valida la respuesta
                    int iTamañoCadena1 = lDetallePCC[i].sReferenciaAdministrativa.Length;
                    if (iTamañoCadena1 < 1 || iTamañoCadena1 > 50)
                    {
                        iContErrores += 1;
                        sContErrores += " Referencia Administrativa de DetallePCC " + iNumDetalle + " : debe ser una cadena no vacía máximo 50 caracteres | ";
                    }
                    else
                    {

                        //valida que exista la sReferencia 

                        string sQuery = "select idEstatusReferencia  from tSubreferencia where refAdministrativa = '" + lDetallePCC[i].sReferenciaAdministrativa + "' and refOperativa = '" + lDetallePCC[i].sReferenciaOperativa + "'";
                        string[] sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                        //se valida resultado
                        if (sResQuery[0] == "1")
                        {
                            //se valida el estatus de la referencia
                            if (sResQuery[1] == "12") //estatus cerrado
                            {
                                //se genera una subReferencia 
                                //Se verifica existencia del SP
                                string sRes = objConexion.generarSP("pa_CrearSubreferenciaPoliza", 0);
                                string[] sResOut = new string[2];
                                if (sRes == "1")
                                {
                                    try
                                    {
                                        //Se pasan los parametros del SP
                                        objConexion.agregarParametroSP("@sRefAdministrativa", SqlDbType.VarChar, lDetallePCC[i].sReferenciaAdministrativa);
                                        objConexion.agregarParametroSP("@sRefOperativa", SqlDbType.VarChar, lDetallePCC[i].sReferenciaOperativa);

                                        //Se ejecuta el SP
                                        sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                                        if (sResOut[0] == "1")
                                        {
                                            //Se retorna el mensaje de éxito
                                            objPolizaWs.bError = false;
                                            
                                        }
                                        else
                                        {
                                            //Se retorna el mensaje de error
                                            objPolizaWs.bError = true;
                                            objPolizaWs.sMensaje = "Error al agregar la SubReferencia: " + sResOut[0];
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        //Se guarda el mensaje de error
                                        objPolizaWs.bError = true;
                                        objPolizaWs.sMensaje = "Excepción al agregar la SubReferencia: " + ex.Message.ToString();
                                    }
                                }
                            }
                            else if (sResQuery[1] == "")
                            { //no existe referencia

                                iContErrores += 1;
                                sContErrores += " Referencia de DetallePCC " + iNumDetalle + " : no existente | ";
                            }

                        }

                    }

                }
                //se incrementa numero de detalle 
                iNumDetalle = iNumDetalle + 1;
            }

            //valida formato sInstancia
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objPolizaWs.sInstancia.ToString(), "^[A-Za-zÀ-ÿ\\s]+(\\/([A-Za-zÀ-ÿ\\s]+))*$", 1, 100, "sInstancia: La instancia no debe estar vacía y no acepta números ni caracteres especiales.  | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            else {

                //valida que exista la sInstancia 

                string sQuery = " select idInstancia from cInstancia where nomInstancia like '%" + objPolizaWs.sInstancia + "%'";
                string[] sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                //se valida resultado
                if (sResQuery[0] == "1")
                {
                    //se valida el estatus de la referencia
                    if (sResQuery[1] == "")
                    { //no existe instancia

                        iContErrores += 1;
                        sContErrores += " Instancia: no existente | ";
                        iInstanciaExiste = 0;
                    }
                    else { //existe la instancia

                        iInstanciaExiste = 1;
                    
                    }

                }
            }


            //valida si exitió algún error en la validación
            if (iContErrores == 0)
            {
                //no existió error
                objPolizaWs.bError = false;
            }
            else
            {
                //existió error
                objPolizaWs.bError = true;
            }
            objPolizaWs.sMensaje = sContErrores;
        }
        catch (Exception ex)
        {
            //atrapa excepcion al validar campos
            objPolizaWs.bError = true;
            objPolizaWs.sMensaje = "Error al validar campos: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para insertar la información de la poliza en base de datos
    /// </summary>
    /// <param name="objPolizaWs"></param>
    public void fn_AgregarPoliza(PolizaWs objPolizaWs)
    {
        try
        {
            //Se crean variables que contendran los detalles 
           // string sDetallePP = "";
            string sDetallePCC = "";
           // string sDetalleCNP = "";

            string sTCheque =  objPolizaWs.sTipoCheque;


            //if (sTCheque.ToUpper() != "PCC")
            //{
            //    //Se concatenan valores de detalle recorriendo lista lDetallePP_DEV
            //    for (var i = 0; i < objPolizaWs.lDetallePP_DEV.Count; i++)
            //    {

            //        sDetallePP = sDetallePP + objPolizaWs.lDetallePP_DEV[i].sDocumento + ",";
            //        sDetallePP = sDetallePP + objPolizaWs.lDetallePP_DEV[i].fImporte.ToString() + ",";
            //        sDetallePP = sDetallePP + "|";

            //    }
            //}


            if (sTCheque.ToUpper() == "PCC")
            {
                //Se concatenan valores de detalle recorriendo lista lDetallePCC
                for (var i = 0; i < objPolizaWs.lDetallePCC.Count; i++)
                {

                    sDetallePCC = sDetallePCC + objPolizaWs.lDetallePCC[i].sReferenciaOperativa + ",";
                    sDetallePCC = sDetallePCC + objPolizaWs.lDetallePCC[i].sReferenciaAdministrativa + ",";
                    sDetallePCC = sDetallePCC + objPolizaWs.lDetallePCC[i].sCveSunServicio + ",";
                    sDetallePCC = sDetallePCC + objPolizaWs.lDetallePCC[i].sCuenta + ",";
                    sDetallePCC = sDetallePCC + objPolizaWs.lDetallePCC[i].fIva.ToString() + ",";
                    sDetallePCC = sDetallePCC + objPolizaWs.lDetallePCC[i].fRetencion.ToString() + ",";
                    sDetallePCC = sDetallePCC + objPolizaWs.lDetallePCC[i].sMoneda.ToUpper() + ",";
                    sDetallePCC = sDetallePCC + objPolizaWs.lDetallePCC[i].fImporte.ToString() + ",";
                    sDetallePCC = sDetallePCC + "|";

                }
            }

            //if (sTCheque.ToUpper() != "PCC")
            //{
            //    //Se concatenan valores de detalle recorriendo lista lDetalleCNP
            //    for (var i = 0; i < objPolizaWs.lDetalleCNP.Count; i++)
            //    {

            //        sDetalleCNP = sDetalleCNP + objPolizaWs.lDetalleCNP[i].sCuenta + ",";
            //        sDetalleCNP = sDetalleCNP + objPolizaWs.lDetalleCNP[i].sDescripcion + ",";
            //        sDetalleCNP = sDetalleCNP + objPolizaWs.lDetalleCNP[i].fCargo + ",";
            //        sDetalleCNP = sDetalleCNP + objPolizaWs.lDetalleCNP[i].fAbono.ToString() + ",";
            //        sDetalleCNP = sDetalleCNP + "|";

            //    }

            //}

            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_GuardarPoliza", 0);
            string[] sResOut = new string[2];
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@sInstancia", SqlDbType.VarChar, objPolizaWs.sInstancia);
                    objConexion.agregarParametroSP("@sNumeroPoliza", SqlDbType.VarChar, objPolizaWs.sNumeroPoliza);
                    objConexion.agregarParametroSP("@sTipoCheque", SqlDbType.VarChar, objPolizaWs.sTipoCheque);
                    objConexion.agregarParametroSP("@sCuentaBanco", SqlDbType.VarChar, objPolizaWs.sCuentaBanco);
                    objConexion.agregarParametroSP("@sFecha", SqlDbType.VarChar, objPolizaWs.sFecha);
                    objConexion.agregarParametroSP("@sFormaPago", SqlDbType.VarChar, objPolizaWs.sFormaPago);
                    objConexion.agregarParametroSP("@fImporteP", SqlDbType.Float, objPolizaWs.fImporte.ToString());
                    objConexion.agregarParametroSP("@sClaveMoneda", SqlDbType.VarChar, objPolizaWs.sClaveMoneda.ToUpper());
                    objConexion.agregarParametroSP("@fTipoCambio", SqlDbType.Float, objPolizaWs.fTipoCambio.ToString());
                    objConexion.agregarParametroSP("@sComentarios", SqlDbType.VarChar, objPolizaWs.sComentarios);
                    objConexion.agregarParametroSP("@iNumeroCheque", SqlDbType.Int, objPolizaWs.iNumeroCheque.ToString());
                    objConexion.agregarParametroSP("@sNombreBeneficiario", SqlDbType.VarChar, objPolizaWs.sNombreBeneficiario);
                    objConexion.agregarParametroSP("@sCliente", SqlDbType.VarChar, objPolizaWs.sCliente);
                    //DetallePPWs
                   // objConexion.agregarParametroSP("@sDetallePP", SqlDbType.VarChar, sDetallePP);
                    //DetallePCCWs
                    objConexion.agregarParametroSP("@sDetallePCC", SqlDbType.VarChar, sDetallePCC);
                    //DetalleCNPWs
                   // objConexion.agregarParametroSP("@sDetalleCNP", SqlDbType.VarChar, sDetalleCNP);


                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[0] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objPolizaWs.bError = false;
                        objPolizaWs.sMensaje = "Póliza agregada con éxito";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objPolizaWs.bError = true;
                        objPolizaWs.sMensaje = "Error al agregar la Póliza: " + sResOut[0];
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objPolizaWs.bError = true;
                    objPolizaWs.sMensaje = "Excepción al agregar la Póliza: " + ex.Message.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            //atrapa Exception al guardar en base de fatos
            objPolizaWs.bError = true;
            objPolizaWs.sMensaje = "Excepción al agregar la Póliza: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para guardar log de Póliza
    /// </summary>
    /// <param name="objPolizaWs"></param>
    /// <returns></returns>
    public string fn_LogPoliza(PolizaWs objPolizaWs)
    {
        try
        {


            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //inicia query
            string sQuery = " insert into tLogCarga (fecha,idInstancia,cantidadTuplas,cantidadCorrectas,cantidadIncorrectas,idTipoCarga) " +
                            " values(getdate(),(select idInstancia from dbo.cInstancia where nomInstancia like '%" + objPolizaWs.sInstancia + "%'),1," + objPolizaWs.iCorrectos + "," + objPolizaWs.iIncorrectos + ",10) ";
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