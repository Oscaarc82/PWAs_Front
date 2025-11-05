using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de ImpuestoWs
/// </summary>
public class ImpuestoWs
{
    public bool bError { get; set; }
    public string sMensaje { get; set; }
    public int iCorrectos { get; set; }
    public int iIncorrectos { get; set; }
    public string sCodigoError { get; set; }

    public string sInstancia { get; set; }
    public string sCliente { get; set; }
    public string sTipoOperacion { get; set; }
    public string sRefOperativa { get; set; }
    public string sPedimento { get; set; }
    public float fEfectivo { get; set; }
    public string sBanco { get; set; }
    public string sDesCuenta { get; set; }
    public string sServicio { get; set; }
    public float fImporte { get; set; }
    public string sFechaPago { get; set; }
    public string sFormaPago { get; set; }


    //Constructor
    public ImpuestoWs()
    {
        this.bError = false;
        this.sMensaje = "";
        this.iCorrectos = 0;
        this.sCodigoError = "";
        this.iIncorrectos = 0;
        this.sInstancia = "";
        this.sCliente = "";
        this.sTipoOperacion = "";
        this.sPedimento = "";
        this.fEfectivo = 0;
        this.sBanco = "";
        this.sDesCuenta = "";
        this.sServicio = "";
        this.fImporte = 0;
        this.sFechaPago = "";
    }
    /// <summary>
    /// Método para ivalidar que los campos que se han agregado tengan el formato correcto
    /// </summary>
    /// <param name="objPolizaWs"></param>
    public void fn_ValidarCampos(ImpuestoWs objImpuestoWs)
    {
        try
        {
            //Clase para validar formatos
            ExpresionRegular objExpresionRegular = new ExpresionRegular();
            //Se crea instancia a clase conexion 
            Conexion objConexion = new Conexion();
            //contador de errores
            int iContErrores = 0;
            //Se inicia un mensaje de error
            string sContErrores = "Existen campos que no cumplen las validaciones: ";


            //Valida formato sInstancia
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objImpuestoWs.sInstancia.ToString(), "^(NT|SOP|CC|NL)$", 1, 3, "sInstancia: La instancia no debe estar vacía y debe ser NT(NAD Trafico), NL(NAD Logística), SOP(Sistema de operaciones y productividad) o CC(Concor).  | ");
            //Valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }

            //Valida formato sCliente
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objImpuestoWs.sCliente.ToString(), "^([A-Za-z0-9&])*$", 10, 15, "sCliente: Debe ser un RFC no vacío y máximo 15 caracteres | ");
            //Valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            else if (!fn_ExisteCliente(objImpuestoWs.sCliente))
            {
                iContErrores += 1;
                sContErrores += "Aún no hay información del cliente. |";
            }

            //Valida formato sTipoOperacion
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objImpuestoWs.sTipoOperacion.ToString(), "^[IE]$", 1, 1, "sTipoOperacion: El tipo de operación no debe estar vacía y solo acepta una letra I(Importación) ó E(Exportación).  | ");
            //Valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }

            //Valida formato sRefOperativa
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objImpuestoWs.sRefOperativa.ToString(), "^[A-Za-z0-9/-]*$", 1, 30, "sRefOperativa: No debe de estar vacía y acepta máximo 30 caracteres incluyendo el uso del '/', '-' y digitos numéricos | ");
            //Valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }

            //Valida formato sPedimento
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objImpuestoWs.sPedimento.ToString(), "^[0-9]{14,14}$", 8, 14, "sPedimento: debe ser un entero de 14 dígitos, (3d)aduana+(4d)patente+(7d)pedimento. | ");
            //Valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }

            if (objImpuestoWs.sRefOperativa != null && objImpuestoWs.sRefOperativa != "" && objImpuestoWs.sPedimento != null && objImpuestoWs.sPedimento != "" &&objImpuestoWs.sPedimento.Count()==14)
            {
                //Se valida que exista el pedimento con la referencia
                if (!fn_ExisteReferencia(objImpuestoWs.sPedimento, objImpuestoWs.sRefOperativa))
                {
                    iContErrores += 1;
                    sContErrores += "Aún no hay información de la referencia con el pedimento. |";
                }
            }

            //Valida formato fEfectivo
            objExpresionRegular.fn_ValidaValorFlotante(objExpresionRegular, objImpuestoWs.fEfectivo.ToString(), "fEfectivo: número flotante | ");
            //Valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }

            if (objImpuestoWs.sBanco != null && objImpuestoWs.sBanco != "")
            {
                //Valida formato sBanco
                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objImpuestoWs.sBanco.ToString(), "^[0-9]{2}$", 0, 2, "sBanco: La clave del banco no acepta más de 2 dígitos enteros.  | ");
                //Valida la respuesta
                if (!objExpresionRegular.bError)
                {
                    iContErrores += 1;
                    sContErrores += objExpresionRegular.sMensaje;
                }

                //Se valida que exista en el catalogo
                if (!fn_ExisteBanco(objImpuestoWs.sBanco))
                {
                    iContErrores+= 1;
                    sContErrores += "Aún no hay información del Banco. |";
                }
            }
            //Valida formato sDesCuenta
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objImpuestoWs.sDesCuenta.ToString(), "^[\\S]+(\\s[\\S]+)*$", 0, 50, "sDesCuenta: La cuenta no debe estar vacía y es un alfanumérico de máximo 50 caracteres.  | ");
            //Valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }

            //Valida formato sServicio
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objImpuestoWs.sServicio.ToString(), "^[A-Za-z0-9.\\s]*$", 1, 9, "sServicio:La clave del servicio no debe de estar vacío y no acepta caracteres especiales| ");
            //Valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            else if (!fn_ExisteServicio(objImpuestoWs.sServicio))
            {
                iContErrores += 1;
                sContErrores += "Aún no hay información del servicio. |";
            }

            //Valida formato fImporte
            objExpresionRegular.fn_ValidaValorFlotante(objExpresionRegular, objImpuestoWs.fImporte.ToString(), "fImporte: número flotante | ");
            //Valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }

            //Valida formato sFechaPago
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objImpuestoWs.sFechaPago.ToString(), "^[0-9]{4}[-]{1}[0-9]{2}[-]{1}[0-9]{2}$", 10, 10, "sFechaPago: formato correcto aaaa-mm-dd | ");
            //Valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }

            //Valida formato sFormaPago
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objImpuestoWs.sFormaPago.ToString(), "^[0-9]{1,2}$", 1, 2, "sForma pago: La forma de pago no debe de estar vacío y solo acepta máximo dos números| ");
            //Valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            else if (!fn_ExisteFormaPago(objImpuestoWs.sFormaPago))
            {
                iContErrores += 1;
                sContErrores += "Aún no hay información de la forma de pago. |";
            }

            //Valida si exitió algún error en la validación
            if (iContErrores == 0)
            {
                //No existió error
                objImpuestoWs.bError = false;
            }
            else
            {
                //Existió error
                objImpuestoWs.bError = true;
            }
            objImpuestoWs.sMensaje = sContErrores;
        }
        catch (Exception ex)
        {
            //Atrapa excepcion al validar campos
            objImpuestoWs.bError = true;
            objImpuestoWs.sMensaje = "Error al validar campos: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para insertar la información de la poliza en base de datos
    /// </summary>
    /// <param name="objPolizaWs"></param>
    public void fn_AgregarImpuesto(ImpuestoWs objImpuestoWs)
    {
        try
        {

            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_GuardarImpuestoConcor", 0);
            string[] sResOut = new string[2];
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@sInstancia", SqlDbType.VarChar, objImpuestoWs.sInstancia);
                    objConexion.agregarParametroSP("@sCliente", SqlDbType.VarChar, objImpuestoWs.sCliente);
                    objConexion.agregarParametroSP("@sTipoOperacion", SqlDbType.VarChar, objImpuestoWs.sTipoOperacion);
                    objConexion.agregarParametroSP("@sRefOperativa", SqlDbType.VarChar, objImpuestoWs.sRefOperativa);
                    objConexion.agregarParametroSP("@sPedimento", SqlDbType.VarChar, objImpuestoWs.sPedimento);
                    objConexion.agregarParametroSP("@fEfectivo", SqlDbType.Float, objImpuestoWs.fEfectivo.ToString());
                    objConexion.agregarParametroSP("@sBanco", SqlDbType.VarChar, objImpuestoWs.sBanco);
                    objConexion.agregarParametroSP("@sDesCuenta", SqlDbType.VarChar, objImpuestoWs.sDesCuenta);
                    objConexion.agregarParametroSP("@sServicio", SqlDbType.VarChar, objImpuestoWs.sServicio.ToUpper());
                    objConexion.agregarParametroSP("@fImporte", SqlDbType.Float, objImpuestoWs.fImporte.ToString());
                    objConexion.agregarParametroSP("@sFechaPago", SqlDbType.VarChar, objImpuestoWs.sFechaPago);
                    objConexion.agregarParametroSP("@sFormaPago", SqlDbType.VarChar, objImpuestoWs.sFormaPago);


                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[0] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objImpuestoWs.bError = false;
                        objImpuestoWs.sMensaje = "Impuesto registrado con éxito";
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objImpuestoWs.bError = true;
                        objImpuestoWs.sMensaje = "Error al agregar el impuesto: " + sResOut[0];
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objImpuestoWs.bError = true;
                    objImpuestoWs.sMensaje = "Excepción al agregar el impuesto: " + ex.Message.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            //Atrapa Exception al guardar en base de fatos
            objImpuestoWs.bError = true;
            objImpuestoWs.sMensaje = "Excepción al agregar el impuesto: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para guardar log de Póliza
    /// </summary>
    /// <param name="objPolizaWs"></param>
    /// <returns></returns>
    public string fn_LogImpuesto(ImpuestoWs objImpuestoWs)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //inicia query
            string sQuery = " INSERT INTO tLogCarga (fecha,idInstancia,cantidadTuplas,cantidadCorrectas,cantidadIncorrectas,idTipoCarga) " +
                            " VALUES(getdate(),(select idInstancia from dbo.cInstancia where nomInstancia like '%" + objImpuestoWs.sInstancia + "%'),1," + objImpuestoWs.iCorrectos + "," + objImpuestoWs.iIncorrectos + ",10) ";
            //ejecuta query
            objConexion.ejecutarComando(sQuery);
            return "1";
        }
        catch (Exception ex)
        {
            return ex.Message.ToString();
        }
    }


    /// <summary>
    /// Metodo que valida que exista el pedimento
    /// </summary>
    /// <param name="sCliente"></param>
    /// <returns></returns>
    public bool fn_ExisteReferencia(string sPedimento, string sRefOperativa)
    {
        //Variables para separar el pedimento
        string sAduana = sPedimento.Substring(0, 3);
        string sPatente = sPedimento.Substring(3, 4);
        string sPedimen = sPedimento.Substring(7, 7);
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM tSubReferencia tsubr" +
                    " INNER JOIN caduana ca on tsubr.idaduana=ca.idaduana" +
                    " INNER JOIN cpatente cp on tsubr.idpatente=cp.idpatente" +
                    " INNER JOIN tPedimento tp on ( tsubr.idpatente=tp.idpatente and tsubr.idaduana=tp.idaduana and tsubr.pedimento= tp.pedimento )" +
                    " WHERE tsubr.refOperativa='" + sRefOperativa + "' AND ca.aduana='" + sAduana + " ' AND cp.patente='" + sPatente + "'" +
                    " AND tsubr.pedimento='" + sPedimen + "'";
        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el resultado
        if (sRes[1] == "0")
            return false;
        else
            return true;
    }
    /// <summary>
    /// Metodo que valida que exista el cliente
    /// </summary>
    /// <param name="sCliente"></param>
    /// <returns></returns>
    public bool fn_ExisteCliente(string sCliente)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM tCliente tc where tc.rfcHomologado='" + sCliente + "' and idEstatus=1";
        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el resultado
        if (sRes[1] == "0")
            return false;
        else
            return true;
    }

    /// <summary>
    /// Metodo que valida que exista el banco
    /// </summary>
    /// <param name="sBanco"></param>
    /// <returns></returns>
    public bool fn_ExisteBanco(string sBanco)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM cBanco cb where cb.ClaveConcor='" + sBanco + "'";
        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el resultado
        if (sRes[1] == "0")
            return false;
        else
            return true;
    }

    /// <summary>
    ///  Metodo que valida que exista el servicio
    /// </summary>
    /// <param name="sServicio"></param>
    /// <returns></returns>
    public bool fn_ExisteServicio(string sServicio)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM cContribucion WHERE abreviatura='"+sServicio+"'";
        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el resultado
        if (sRes[1] == "0")
            return false;
        else
            return true;
    }

    /// <summary>
    ///  Metodo que valida que exista la forma de pago
    /// </summary>
    /// <param name="sServicio"></param>
    /// <returns></returns>
    public bool fn_ExisteFormaPago(string sFormaPago)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM cFormaPagoPedimento WHERE clave='" + sFormaPago + "'";
        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el resultado
        if (sRes[1] == "0")
            return false;
        else
            return true;
    }

    /// <summary>
    ///  Metodo que valida que exista la forma de pago
    /// </summary>
    /// <param name="sServicio"></param>
    /// <returns></returns>
    public string fn_LogImpuestoConcor(ImpuestoWs objImpuesto)
    {
        try
        {
            //Variables para separar el pedimento
            string sAduana = sPedimento.Substring(0, 3);
            string sPatente = sPedimento.Substring(3, 4);
            string sPedimen = sPedimento.Substring(7, 7);
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //inicia query
            string sQuery = "insert into tLogImpuestoConcor values('" + objImpuesto.sInstancia + "','" + objImpuesto.sCliente + "','" + sAduana + "','" + sPatente + "','" + sPedimen + "','" + objImpuesto.sTipoOperacion + "',"+
            "'"+objImpuesto.sRefOperativa+"','" + objImpuesto.sBanco + "','"+objImpuesto.sServicio+"','"+objImpuesto.sFormaPago+"','"+objImpuesto.sDesCuenta+"','"+objImpuesto.sFechaPago+"','"+objImpuesto.fEfectivo.ToString()+"','"+objImpuesto.fImporte.ToString()+"',GETDATE(),'"+objImpuesto.sMensaje+"')";
            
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