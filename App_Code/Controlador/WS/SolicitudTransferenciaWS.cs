using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.IO;

/// <summary>
/// Descripción breve de SolicitudTransferenciaWS
/// </summary>
public class SolicitudTransferenciaWS
{
    public SolicitudTransferenciaWS()
    {
        this.sInstancia = "";
        this.sNoSolicitudTransferencia = "";
        this.iIdReferencia = 0;
        this.sNoReferenciaAdministrativa = "";
        this.sNoReferenciaOperativa = "";
        this.sAduana = "";
        this.sNoGuiaMaster = "";
        this.sNoGuiaHouse = "";
        this.sRFCClientePrimario = "";
        this.sRFCClienteSecundario = "";
        this.sNombreProveedor = "";
        this.sRFCProveedor = "";
        this.sTipoMoneda = "";
        this.fComision = 0;
        this.sTipoCambio = "";
        this.fMontoTipoCambio = 0;
        this.fMontoTotalSolicitud = 0;
        this.sNombreBanco = "";
        this.sNoCuentaBancaria = "";
        this.sNombreSolicitante = "";
        this.sNombreEncargadoTesoreria = "";
        this.sObservaciones = "";
        this.sTipoSolicitudTrans = "";
        this.iIdEstatusSolicitudTrans = 0;
        this.sPdf = "";
        this.sCargoA = "";
        this.iComisionista = 0;
        this.sCodEmpleado = "";
        this.sNomAutoriza = "";
        this.sAdjudicable = "";


    }

    // Atributos de la clase.
    public string sInstancia { set; get; }
    public string sNoSolicitudTransferencia { set; get; }
    public int iIdReferencia { set; get; }
    public string sNoReferenciaAdministrativa { set; get; }
    public string sNoReferenciaOperativa { set; get; }
    public string sAduana { get; set; }
    public string sNoGuiaMaster { set; get; }
    public string sNoGuiaHouse { set; get; }
    public string sRFCClientePrimario { set; get; }
    public string sRFCClienteSecundario { set; get; }
    public string sNombreProveedor { set; get; }
    public string sRFCProveedor { set; get; }
    public string sTipoMoneda { set; get; }
    public float fComision { set; get; }
    public string sTipoCambio { set; get; }
    public float fMontoTipoCambio { set; get; }
    public decimal fMontoTotalSolicitud { set; get; }
    public string sNombreBanco { set; get; }
    public string sNoCuentaBancaria { set; get; }
    public string sNombreSolicitante { set; get; }
    public string sNombreEncargadoTesoreria { set; get; }
    public string sFirmaOperaciones { set; get; }
    public string sObservaciones { set; get; }
    public string dFechaAlta { set; get; }
    public string sTipoSolicitudTrans { set; get; }
    public int iIdTipoSolicitudTrans { set; get; }
    public List<SevicioWS> lstServicioWs { set; get; }
    //public byte[] bPdf { set; get; }
    public string sPdf { set; get; }
    public int iIdEstatusSolicitudTrans { set; get; }
    public string sIdEstatusSolicitudTrans { set; get; }
    public bool bError { get; set; }
    public string sMensaje { get; set; }
    public string sCargoA { get; set; }
    public int iComisionista { get; set; }
    //Cargos operativos
    public string sCodEmpleado { get; set; }
    public string sNomAutoriza { get; set; }
    public string sAdjudicable { get; set; }
    /// <summary>
    /// Método para validar los campos con el fo
    /// </summary>
    /// <param name="objSoliTransferencia"></param>
    public void fn_ValidarCampos(SolicitudTransferenciaWS objSoliTransferencia)
    {
        // Inicia Try.
        try
        {

            // Clase para validar formatos.
            ExpresionRegular objExpresionRegular = new ExpresionRegular();
            //se crea instancia a clase conexion 
            Conexion objConexion = new Conexion();

            //variable para validar el total de servicios
            decimal fTotalServicios = 0;
            // Contenedor de Errores
            int iContErrores = 0;
            // Se inicia un mensaje de error.
            string sContErrores = "Existen campos que no cumplen las validaciones: ";

            // valida tipo cambio si es 0 pone el del dia, esto es para SUN SYSTEM
            if (this.fMontoTipoCambio == 0)
            {
                #region Obtener tipo cambio del dia
                ConexionMoneda obj_ConexionMon = new ConexionMoneda();
                string sQueryTipoCambio = "select top 1 CONVERT (decimal(5,3), isnull(valorDolaR,1)) from tValorDolar where fechaAplicacion = CONVERT(DATE,GETDATE())";
                //string sQueryTipoCambio = "select 19.780";
                string[] sRespuestaTipoCambio = obj_ConexionMon.ejecutarConsultaRegistroSimple(sQueryTipoCambio);
                // se pone el tipo cambio
                if(sRespuestaTipoCambio[1]!=null && sRespuestaTipoCambio[1] != "")
                {
                    try
                    {
                        this.fMontoTipoCambio = float.Parse(sRespuestaTipoCambio[1]);
                    }
                    catch (Exception ex)
                    {
                        this.fMontoTipoCambio = 0;
                    }
                }
                else
                {
                    this.fMontoTipoCambio = 0;
                }
                #endregion
            }


            // Valida formato iIdReferencia
            // objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.iIdReferencia.ToString(), "^[0-9]+$", 1, 4, "iIdReferencia: debe ser un entero máximo 4 dígitos | ");
            // Se valida la respuesta.
            if (objSoliTransferencia.iIdReferencia < 0 && objSoliTransferencia.sInstancia == "NL")
            {
                iContErrores += 1;
                sContErrores += "iIdReferencia: Debe ser un entero no vacío | ";
            }
            else
            {
                //Se quitan los espacios en blanco de inicio y fin
                objSoliTransferencia.sRFCClientePrimario = objSoliTransferencia.sRFCClientePrimario.Trim();
                // Valida formato sRFCClientePrimario
                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.sRFCClientePrimario.ToString(), "^([A-Z-0-9&])*$", 1, 14, "sRFCClientePrimario: debe ser un RFC no vacio máximo 14 caracteres | ");
                // Valida la respuesta
                if (!objExpresionRegular.bError)
                {
                    iContErrores += 1;
                    sContErrores += objExpresionRegular.sMensaje;
                }

                //Se quitan los espacios en blanco de inicio y fin
                objSoliTransferencia.sRFCClienteSecundario = objSoliTransferencia.sRFCClienteSecundario.Trim();
                // Valida formato sRFCClienteSecundario
                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.sRFCClienteSecundario.ToString(), "^([A-Z-0-9&])*$", 1, 14, "sRFCClienteSecundario: debe ser un RFC no vacio máximo 14 caracteres | ");
                // Valida la respuesta
                if (!objExpresionRegular.bError)
                {
                    iContErrores += 1;
                    sContErrores += objExpresionRegular.sMensaje;
                }

                // Valida el RFC Primario que exista
                string sQueryCliente = "SELECT COUNT(*) FROM tCliente WHERE rfcHomologado='"+objSoliTransferencia.sRFCClientePrimario+"' and idEstatus='1'";
                string[] sResQueryCliente = objConexion.ejecutarConsultaRegistroSimple(sQueryCliente);
                //se valida resultado
                if (sResQueryCliente[1] != "1")
                {
                    iContErrores += 1;
                    sContErrores += " sRFCClientePrimario: no existe el rfc del cliente primario | ";
                }

                // Valida el RFC Secundario que exista
                sQueryCliente = "SELECT COUNT(*) FROM tCliente WHERE rfcHomologado='" + objSoliTransferencia.sRFCClienteSecundario + "' and idEstatus='1'";
                sResQueryCliente = objConexion.ejecutarConsultaRegistroSimple(sQueryCliente);
                //se valida resultado
                if (sResQueryCliente[1] != "1")
                {
                    iContErrores += 1;
                    sContErrores += " sRFCClienteSecundario: no existe el rfc del cliente secundario | ";
                }

                // Valida formato sNoReferenciaAdministrativa
                //objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.sNoReferenciaAdministrativa.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 50, "sNoReferenciaAdministrativa: debe ser una cadena alfanumerica con mayúsculas no vacía máximo 50 caracteres | ");
                ////valida la respuesta
                //if (!objExpresionRegular.bError)
                //{
                //    iContErrores += 1;
                //    sContErrores += objExpresionRegular.sMensaje;
                //}

                //Se quitan los espacios en blanco de inicio y fin
                objSoliTransferencia.sNoReferenciaOperativa = objSoliTransferencia.sNoReferenciaOperativa.Trim();
                // Valida formato sNoReferenciaOperativa
                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.sNoReferenciaOperativa.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 50, "sNoReferenciaOperativa: debe ser una cadena alfanumerica con mayúsculas no vacía máximo 50 caracteres | ");
                // Valida la respuesta
                if (!objExpresionRegular.bError)
                {
                    iContErrores += 1;
                    sContErrores += objExpresionRegular.sMensaje;
                }

                

                //Se quitan los espacios en blanco de inicio y fin
                objSoliTransferencia.sAduana = objSoliTransferencia.sAduana.Trim();
                // Valida formato sAduana
                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.sAduana.ToString(), "^[0-9]+$", 1, 3, "sAduana: debe ser un entero máximo 3 dígitos | ");
                // Valida la respuesta
                if (!objExpresionRegular.bError)
                {
                    iContErrores += 1;
                    sContErrores += objExpresionRegular.sMensaje;
                }

                // Valida iCobro A
                if(objSoliTransferencia.iComisionista != 1 && objSoliTransferencia.iComisionista != 2){
                    iContErrores += 1;
                    sContErrores += "iComisionista: debe ser 1 para Cliente o 2 para NAD Global";
                }
                //objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.iComisionista.ToString(), "^[0-9]+$", 1, 3, "iComisionista: debe ser 0 para Cliente  | ");
                //// Valida la respuesta
                //if (!objExpresionRegular.bError)
                //{
                //    iContErrores += 1;
                //    sContErrores += objExpresionRegular.sMensaje;
                //}



                //Se valida que los datos correspondan a los datos de la refLogistica
                string sQuery = "";
                //Valida de que instancia proviene
                if (objSoliTransferencia.sInstancia == "NL")
                {
                    sQuery = " select count(idSubreferencia) from tsubreferencia " +
                                " where refAdministrativa = '" + objSoliTransferencia.sNoReferenciaAdministrativa + "' and refOperativa = '" + objSoliTransferencia.sNoReferenciaOperativa + "' and idAduana = (select idAduana from cAduana where aduana = '" + objSoliTransferencia.sAduana + "') " +
                                " and  idClienteOperativo = (select idCliente from tCliente where rfcHomologado = '" + objSoliTransferencia.sRFCClientePrimario + "' and idEstatus='1') " +
                                " and idClienteContable = (select idCliente from tCliente where rfcHomologado = '" + objSoliTransferencia.sRFCClienteSecundario + "' and idEstatus='1')";
                }
                else
                {
                    sQuery = " select count(idSubreferencia) from tsubreferencia " +
                                " where refOperativa = '" + objSoliTransferencia.sNoReferenciaOperativa + "' and idAduana = (select idAduana from cAduana where aduana = '" + objSoliTransferencia.sAduana + "') " +
                                " and  idClienteOperativo = (select idCliente from tCliente where rfcHomologado = '" + objSoliTransferencia.sRFCClientePrimario + "' and idEstatus='1') " +
                                " and idClienteContable = (select idCliente from tCliente where rfcHomologado = '" + objSoliTransferencia.sRFCClienteSecundario + "' and idEstatus='1')";
                }

                string[] sResQuery;
                //se valida resultado
                if (fn_ExisteReferencia(sQuery))
                {
                    if(objSoliTransferencia.sInstancia == "NL")
                    {
                        //Se valida el estatus de la referencia
                        sQuery = " select idEstatusReferencia from tsubreferencia " +
                                 "where refAdministrativa = '" + objSoliTransferencia.sNoReferenciaAdministrativa + "' and refOperativa = '" + objSoliTransferencia.sNoReferenciaOperativa + "' and idAduana = (select idAduana from cAduana where aduana = '" + objSoliTransferencia.sAduana + "') " +
                                 "and  idClienteOperativo = (select idCliente from tCliente where rfcHomologado = '" + objSoliTransferencia.sRFCClientePrimario + "' and idEstatus='1') " +
                                 "and idClienteContable = (select idCliente from tCliente where rfcHomologado = '" + objSoliTransferencia.sRFCClienteSecundario + "' and idEstatus='1')";
                    }
                    else
                    {
                        //Se valida el estatus de la referencia
                        sQuery = " select idEstatusReferencia from tsubreferencia " +
                                 "where refOperativa = '" + objSoliTransferencia.sNoReferenciaOperativa + "' and idAduana = (select idAduana from cAduana where aduana = '" + objSoliTransferencia.sAduana + "') " +
                                 "and  idClienteOperativo = (select idCliente from tCliente where rfcHomologado = '" + objSoliTransferencia.sRFCClientePrimario + "' and idEstatus='1') " +
                                 "and idClienteContable = (select idCliente from tCliente where rfcHomologado = '" + objSoliTransferencia.sRFCClienteSecundario + "' and idEstatus='1')";
                    }
                    
                    sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                    //Se valida que no se encuentren en estatus 4,7,12
                    if (sResQuery[1] == "4" || sResQuery[1] == "7" || sResQuery[1] == "12")
                    {
                        sQuery = "select nomEstatusReferencia from cEstatusReferencia where idEstatusReferencia='"+sResQuery[1]+"'";
                        sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                        //Se incrementan los errores
                        iContErrores += 1;
                        sContErrores += " Referencia: no es posible asignar la solicitud a la referencia porque la referencia se encuentra en un estatus: "+sResQuery[1]+" | ";
                    }

                    //Se quitan los espacios en blanco de inicio y fin
                    objSoliTransferencia.sTipoSolicitudTrans = objSoliTransferencia.sTipoSolicitudTrans.Trim();
                    // Se valida formato sTipoSolicitudTrans
                    objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.sTipoSolicitudTrans.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 20, "sTipoSolicitudTrans: debe ser una cadena no vacía máximo 20 caracteres | ");

                    // Valida la respuesta
                    if (!objExpresionRegular.bError)
                    {
                        iContErrores += 1;
                        sContErrores += objExpresionRegular.sMensaje;
                    }
                    else
                    { //se verifica que exista el sTipoSolicitudTrans

                        string sQuery2 = "select idTipoSolicitudTrans from dbo.cTipoSolicitudTrans where conceptoTipoSolicitudTrans like '%" + objSoliTransferencia.sTipoSolicitudTrans + "%'";
                        string[] sResQuery2 = objConexion.ejecutarConsultaRegistroSimple(sQuery2);

                        //se valida resultado
                        if (sResQuery2[0] == "1" && sResQuery2[1] != "")
                        {
                            objSoliTransferencia.iIdTipoSolicitudTrans = int.Parse(sResQuery2[1]);

                        }
                        else
                        {

                            iContErrores += 1;
                            sContErrores += " sTipoSolicitudTrans: no existente | ";

                        }
                    }

                    //Se quitan los espacios en blanco de inicio y fin
                    objSoliTransferencia.sInstancia = objSoliTransferencia.sInstancia.Trim();
                    // Valida formato sInstancia.
                    objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.sInstancia.ToString(), "^((SOP){0,1}(NL){0,1}(NI){0,1}(NT){0,1}(SGCE){0,1}){2,5}$", 1, 100, "sInstancia: NL(Nad Logística), NI (Nad Inspecciones), NT (Nad Tráfico), SOP (Supervición de Operaciones y Productividad) o SGCE |");
                    // Se valida la respuesta.
                    if (!objExpresionRegular.bError)
                    {
                        iContErrores += 1;
                        sContErrores += objExpresionRegular.sMensaje;
                    }

                    //Se quitan los espacios en blanco de inicio y fin
                    objSoliTransferencia.sNoSolicitudTransferencia = objSoliTransferencia.sNoSolicitudTransferencia.Trim();
                    // Valida formato sNoSolicitudTransferencia
                    objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.sNoSolicitudTransferencia.ToString(), "^([A-Z-0-9])*$", 1, 50, "sNoSolicitudTransferencia: debe contener una clave mayúsculas no vacía máximo 50 caracteres |");
                    // Se valida la respuesta.
                    if (!objExpresionRegular.bError)
                    {
                        iContErrores += 1;
                        sContErrores += objExpresionRegular.sMensaje;
                    }
                    //Se valida si la solicitud ya existe y ya fue enviada
                    else if (!fn_ValidarSolicitud(objSoliTransferencia.sNoSolicitudTransferencia))
                    {
                        iContErrores += 1;
                        sContErrores += "sNoSolicitudTransferencia: la solicitud ya no puede ser actualizada porque ya fue enviada a SUN | ";
                    }

                    //// Valida formato sNoGuiaMaster
                    //objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.sNoGuiaMaster.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 255, "sNoGuiaMaster: debe ser una cadena no vacía máximo 255 caracteres | ");
                    //// Valida la respuesta
                    //if (!objExpresionRegular.bError)
                    //{
                    //    iContErrores += 1;
                    //    sContErrores += objExpresionRegular.sMensaje;
                    //}
                    //// Valida formato sNoGuiaHouse
                    //objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.sNoGuiaHouse.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 255, "sNoGuiaHouse: debe ser una cadena no vacía máximo 255 caracteres | ");
                    //// Valida la respuesta
                    //if (!objExpresionRegular.bError)
                    //{
                    //    iContErrores += 1;
                    //    sContErrores += objExpresionRegular.sMensaje;
                    //}

                    //Se quitan los espacios en blanco de inicio y fin
                    objSoliTransferencia.sNombreProveedor = objSoliTransferencia.sNombreProveedor.Trim();
                    //Valida que el nombre del proveedor no este vacio
                    if (objSoliTransferencia.sNombreProveedor == null | objSoliTransferencia.sNombreProveedor == "" | objSoliTransferencia.sNombreProveedor.Count() > 100)
                    {
                        iContErrores += 1;
                        sContErrores += "sNombreProveedor: debe ser una cadena no vacía máximo 100 caracteres | ";
                    }

                    //// Valida formato sNombreProveedor
                    //objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.sNombreProveedor.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 100, "sNombreProveedor: debe ser una cadena no vacía máximo 100 caracteres | ");
                    //// Valida la respuesta
                    //if (!objExpresionRegular.bError)
                    //{
                    //    iContErrores += 1;
                    //    sContErrores += objExpresionRegular.sMensaje;
                    //}

                    //Se quitan los espacios en blanco de inicio y fin
                    objSoliTransferencia.sRFCProveedor = objSoliTransferencia.sRFCProveedor.Trim();
                    // Valida formato sRFCProveedor
                   // objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.sRFCProveedor.ToString(), "^([A-Z-0-9])*$", 1, 50, "sRFCProveedor: debe ser un RFC no vacio máximo 50 caracteres | ");
                    // Valida la respuesta
                    //if (!objExpresionRegular.bError)
                    //{
                    //    iContErrores += 1;
                    //    sContErrores += objExpresionRegular.sMensaje;
                    //}

                    //Se quitan los espacios en blanco de inicio y fin
                    objSoliTransferencia.sCargoA = objSoliTransferencia.sCargoA.Trim();
                    // Valida formato sCargoA
                    if (objSoliTransferencia.sCargoA.Length > 0 && objSoliTransferencia.sCargoA != "")
                    {
                        objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.sCargoA.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 255, "sCargadoA: debe ser una cadena de máximo 100 caracteres | ");
                        // Valida la respuesta
                        if (!objExpresionRegular.bError)
                        {
                            iContErrores += 1;
                            sContErrores += objExpresionRegular.sMensaje;
                        }
                    }

                    // Valida Proveedor 
                    // -------- HECHO POR GERARDO
                    string sQueryProveedor = "SELECT COUNT(idProveedor) from tProveedor WHERE rfc = '" + objSoliTransferencia.sRFCProveedor + "' and idEstatus!=2";
                    string[] sResQueryProveedor = objConexion.ejecutarConsultaRegistroSimple(sQueryProveedor);
                    //se valida resultado
                    if (sResQueryProveedor[1] != "1")
                    {
                        iContErrores += 1;
                        sContErrores += " sRFCProveedor: no existe el rfc del proveedor | ";
                    }

                    /// TERMINA HECHO POR GERARDO
                    //valida que el rfc del proveedor corresponda a la aduana y el cliente de la referencia


                    //string sQueryProveedor = "  (SELECT STUFF (( SELECT + ' ' + tp.rfc  + ',' FROM tClienteProveedor tcpr JOIN tProveedor tp " +
                    //                         "  ON tcpr.idProveedor=tp.idProveedor JOIN tProveedorAduana tpa " +
                    //                         "  ON tpa.idProveedor=tp.idProveedor " +
                    //                         "  WHERE  tpa.idAduana= (select idAduana  from cAduana where aduana = '" + objSoliTransferencia.sAduana + "') " + 
                    //                         " AND tcpr.idCliente= (select idCliente from tCliente where rfcHomologado = '" + objSoliTransferencia.sRFCClientePrimario + "')  FOR xml path('')), 1, 1, ''))  ";

                    //string[] sResQueryProveedor = objConexion.ejecutarConsultaRegistroSimple(sQueryProveedor);

                    //int iCorrecto = 0;
                    //int iIncorrecto = 0;

                    ////se valida que traiga resultados 
                    //if (sResQueryProveedor[0] == "1")
                    //{
                    //    //se realiza arreglo con la cadena 
                    //    string[] arrRFCProv = sResQueryProveedor[1].Split(',');

                    //    //se recorre arreglo  para comparar valor 

                    //    for (var i = 0; i < arrRFCProv.Length-1; i++) {

                    //        //se valida resultado
                    //        if (arrRFCProv[i] == objSoliTransferencia.sRFCProveedor)
                    //        {
                    //            iCorrecto++;
                    //        }
                    //        else {
                    //            iIncorrecto++;
                    //        } 
                    //    }
                    //}

                    ////se valida si el proveedor corresponde con el cliente 
                    //if (iCorrecto == 0)
                    //{
                    //    iContErrores += 1;
                    //    sContErrores += " sRFCProveedor: no corresponde al cliente primario agregado | ";
                    //}
                    //else { 

                    //si el proveedor corresponde con  el banco  y cuenta bancaria correspondiente

                    //string sQueryProveedorBanco = "  select COUNT(*) from tProveedorCuentasBancarias " +
                    //                              "  where idBanco = (select idBanco from cBanco where nomBanco = '" + objSoliTransferencia.sNombreBanco + "') " +
                    //                              "  and idProveedor = (select idProveedor from tProveedor where rfc = '" + objSoliTransferencia.sRFCProveedor + "') and numCuenta = '" + objSoliTransferencia.sNoCuentaBancaria + "' ";

                    //string[] sResQueryProveedorBanco = objConexion.ejecutarConsultaRegistroSimple(sQueryProveedorBanco);


                    //if (sResQueryProveedorBanco[1] == "0")
                    //    {
                    //        iContErrores += 1;
                    //        sContErrores += " sNombreBanco y sNoCuentaBancaria: el banco y la cuenta no corresponden al proveedor agregado | ";
                    //    }
                    //}


                    if (objSoliTransferencia.iIdTipoSolicitudTrans == 1 || objSoliTransferencia.iIdTipoSolicitudTrans==5) //Gastos Terceros y tambien de tipo cheque
                    {

                        // Foreach para recorrer la lista de solicitud de transferencia.
                        foreach (SevicioWS solicitud in objSoliTransferencia.lstServicioWs)
                        {
                            // Valida formato sCveSunServicio.
                            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, solicitud.sCveSunServicio.ToString(), "^([A-Z-0-9])*$", 1, 25, "sCveSunServicio: debe ser una clave alfanumérica de máximo 25 caracteres | ");

                            // Valida la respuesta
                            if (!objExpresionRegular.bError)
                            {
                                iContErrores += 1;
                                sContErrores += objExpresionRegular.sMensaje;
                            }
                            else
                            {
                                /*SE VALIDA QUE EL SERVICIO EXISTA*/

                                string sQuery1 = "select idServicio from cServicio WHERE cveSunServicio = '" + solicitud.sCveSunServicio.ToString() + "'";
                                string[] sResQuery1 = objConexion.ejecutarConsultaRegistroSimple(sQuery1);


                                if (sResQuery1[1] == "")
                                {

                                    iContErrores += 1;
                                    sContErrores += " sCveSunServicio: no existente | ";

                                }
                            }

                            // Valida formato fMontoServicio.
                            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, solicitud.fMontoServicio.ToString(), "^[0-9]+([.][0-9]+)?$", 1, 15, "fMontoServicio: debe ser un número float o entero máximo 8 dígitos  | ");

                            // Valida la respuesta
                            if (!objExpresionRegular.bError)
                            {
                                iContErrores += 1;
                                sContErrores += objExpresionRegular.sMensaje;
                            }
                            else
                            {

                                //validar si la cantidad es menor o igual que el total de solicitud
                                if (objSoliTransferencia.fMontoTotalSolicitud >= solicitud.fMontoServicio)
                                {

                                    fTotalServicios += solicitud.fMontoServicio;

                                }
                                else
                                {
                                    iContErrores += 1;
                                    sContErrores += " fMontoServicio: es mayor que el Monto Total de Solicitud | ";

                                }

                            }
                        }
                    }

                    //Se quitan los espacios en blanco de inicio y fin
                    objSoliTransferencia.sTipoMoneda = objSoliTransferencia.sTipoMoneda.Trim();
                    // se valida tipo moneda sea MXN o USD
                    if (objSoliTransferencia.sTipoMoneda.ToUpper() == "USD" || objSoliTransferencia.sTipoMoneda.ToUpper() == "MXN")
                    {
                        //// Valida formato sTipoMoneda
                        //objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.sTipoMoneda.ToString(), "^[A-Z]*$", 1, 5, "sTipoMoneda: debe ser una cadena máximo 5 caracteres | ");
                        //// Se valida la respuesta.
                        //if (!objExpresionRegular.bError)
                        //{
                        //    iContErrores += 1;
                        //    sContErrores += objExpresionRegular.sMensaje;
                        //}
                        //else
                        //{


                            //se valida si no es MXN
                            if (objSoliTransferencia.sTipoMoneda.ToUpper() == "USD")
                            {
                                //// Valida formato sTipoCambio
                                //objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.sTipoCambio.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 10, "sTipoCambio: debe ser una cadena máximo 100 caracteres | ");
                                //// Se valida la respuesta.
                                //if (!objExpresionRegular.bError)
                                //{
                                //    iContErrores += 1;
                                //    sContErrores += objExpresionRegular.sMensaje;
                                //}

                                // Valida formato fMontoTipoCambio.
                                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.fMontoTipoCambio.ToString(), "^[0-9]+([.][0-9]+)?$", 1, 8, "fMontoTipoCambio: debe ser un número float o entero máximo 8 dígitos | ");

                                // Valida la respuesta
                                if (!objExpresionRegular.bError)
                                {
                                    iContErrores += 1;
                                    sContErrores += objExpresionRegular.sMensaje;
                                }

                            }

                        //}
                    }
                    else {
                        iContErrores += 1;
                        sContErrores += "sTipoMoneda: debe ser MXN o USD |";
                    }
                    // Se valida formato fComision
                    objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.fComision.ToString(), "^[0-9]+([.][0-9]+)?$", 0, 8, "fComision: debe ser número float o entero máximo 8 dígitos | ");

                    //valida la respuesta
                    if (!objExpresionRegular.bError)
                    {
                        iContErrores += 1;
                        sContErrores += objExpresionRegular.sMensaje;
                    }


                    // Se valida formato fMontoTotalSolicitud
                    objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.fMontoTotalSolicitud.ToString(), "^[0-9]+([.][0-9]+)?$", 1, 15, "fMontoTotalSolicitud: debe ser número float o entero máximo 8 dígitos | ");

                    //valida la respuesta
                    if (!objExpresionRegular.bError)
                    {
                        iContErrores += 1;
                        sContErrores += objExpresionRegular.sMensaje;
                    }
                    else
                    { //se valida que el total de los servicios sea menor o igual al total de la solicitud

                        if (fTotalServicios > objSoliTransferencia.fMontoTotalSolicitud)
                        {
                            iContErrores += 1;
                            sContErrores += " La cantidad total de servicios es mayor que el monto total de solicitud | ";
                        }

                    }

                    //Se quitan los espacios en blanco de inicio y fin
                    objSoliTransferencia.sNombreBanco = objSoliTransferencia.sNombreBanco.Trim();
                    //Valida que el sNombreBanco no sea mayor a
                    if (objSoliTransferencia.sNombreBanco.Count() > 255)
                    {
                        iContErrores += 1;
                        sContErrores += "sNombreBanco: debe ser una cadena máximo 255 caracteres ";
                    }

                    //// Valida formato sNombreBanco
                    //objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.sNombreBanco.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 255, "sNombreBanco: debe ser una cadena máximo 255 caracteres | ");
                    //// Se valida la respuesta.
                    //if (!objExpresionRegular.bError)
                    //{
                    //    iContErrores += 1;
                    //    sContErrores += objExpresionRegular.sMensaje;
                    //}

                    //Se quitan los espacios en blanco de inicio y fin
                    objSoliTransferencia.sNoCuentaBancaria = objSoliTransferencia.sNoCuentaBancaria.Replace("/","").Trim();
                    objSoliTransferencia.sNoCuentaBancaria = objSoliTransferencia.sNoCuentaBancaria.Replace(" ", "");
                    if (objSoliTransferencia.sNoCuentaBancaria.Count() > 0)
                    {
                        // Valida formato sNoCuentaBancaria
                        objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.sNoCuentaBancaria.ToString(), "^[0-9]+$", 1, 50, "sNoCuentaBancaria: debe ser una cadena  máximo 50 caracteres | ");
                        // Valida la respuesta
                        if (!objExpresionRegular.bError)
                        {
                            iContErrores += 1;
                            sContErrores += objExpresionRegular.sMensaje;
                        }
                    }

                    //Se quitan los espacios en blanco de inicio y fin
                    objSoliTransferencia.sNombreSolicitante = objSoliTransferencia.sNombreSolicitante.Trim();
                    // Valida formato sNombreSolicitante
                    objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.sNombreSolicitante.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 255, "sNombreSolicitante: debe ser una cadena no vacía con solo un espacio entre palabras máximo 255 caracteres  | ");
                    // Valida la respuesta
                    if (!objExpresionRegular.bError)
                    {
                        iContErrores += 1;
                        sContErrores += objExpresionRegular.sMensaje;
                    }

                    //Se quitan los espacios en blanco de inicio y fin
                    objSoliTransferencia.sNombreEncargadoTesoreria = objSoliTransferencia.sNombreEncargadoTesoreria.Trim();
                    // Valida formato sNombreEncargadoTesoreria
                    objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.sNombreEncargadoTesoreria.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 255, "sNombreEncargadoTesoreria: debe ser una cadena no vacía máximo 255 caracteres | ");
                    // Valida la respuesta
                    if (!objExpresionRegular.bError)
                    {
                        iContErrores += 1;
                        sContErrores += objExpresionRegular.sMensaje;
                    }
                    //// Valida formato sFirmaOperaciones
                    //objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.sFirmaOperaciones.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 255, "sFirmaOperaciones: debe ser una cadena no vacía máximo 255 caracteres | ");
                    //// Valida la respuesta
                    //if (!objExpresionRegular.bError)
                    //{
                    //    iContErrores += 1;
                    //    sContErrores += objExpresionRegular.sMensaje;
                    //}

                    //Se quitan los espacios en blanco de inicio y fin
                    //objSoliTransferencia.sObservaciones = objSoliTransferencia.sObservaciones.Trim();
                    //// Valida formato sObservaciones--
                    //objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.sObservaciones.ToString(), "^[\\S]+(\\s[\\S]+)*$", 0, 255, "sObservaciones: debe ser una cadena no vacía máximo 255 caracteres | ");
                    //// Valida la respuesta
                    //if (!objExpresionRegular.bError)
                    //{
                    //    iContErrores += 1;
                    //    sContErrores += objExpresionRegular.sMensaje;
                    //}
                    //valida formato dFechaAlta
                    objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objSoliTransferencia.dFechaAlta.ToString(), "^[0-9]{4}[-]{1}[0-9]{2}[-]{1}[0-9]{2}$", 10, 10, "dFechaAlta: formato correcto aaaa-mm-dd | ");
                    //valida la respuesta
                    if (!objExpresionRegular.bError)
                    {
                        iContErrores += 1;
                        sContErrores += objExpresionRegular.sMensaje;
                    }


                    //*************************VALIDACION CARGOS OPERATIVOS********************************/
                    if(objSoliTransferencia.sNomAutoriza!="" && objSoliTransferencia.sNomAutoriza != null&& objSoliTransferencia.sNomAutoriza != "NULL")
                    {
                        if (objSoliTransferencia.sNomAutoriza.Length > 70)
                        {
                            iContErrores += 1;
                            sContErrores += "sNomAutoriza: Debe ser una cadena alfanuemerica de maximo 70 caracteres | ";
                        }
                    }
                    if(objSoliTransferencia.sCodEmpleado!="" && objSoliTransferencia.sCodEmpleado != null && objSoliTransferencia.sCodEmpleado != "NULL")
                    {
                        if (objSoliTransferencia.sCodEmpleado.Length > 250)
                        {
                            iContErrores += 1;
                            sContErrores += "sCodEmpleado: Debe ser una cadena alfanuemerica de maximo 250 caracteres | ";
                        }
                    }
                    if (objSoliTransferencia.sAdjudicable != "" && objSoliTransferencia.sAdjudicable != null && objSoliTransferencia.sAdjudicable != "NULL")
                    {
                        if (objSoliTransferencia.sAdjudicable.Length > 20)
                        {
                            iContErrores += 1;
                            sContErrores += "sAdjudicable: Debe ser una cadena alfanuemerica de maximo 20 caracteres | ";
                        }
                    }
                }
                else
                {
                    //Se incrementan los error
                    iContErrores += 1;
                    //Se valida la instancia
                    if (objSoliTransferencia.sInstancia == "NL")
                    {
                        sQuery = " select count(idSubreferencia) from tsubreferencia " +
                                    " where refAdministrativa = '" + objSoliTransferencia.sNoReferenciaAdministrativa + "' and refOperativa = '" + objSoliTransferencia.sNoReferenciaOperativa + "'";
                    }
                    else
                    {
                        sQuery = " select count(idSubreferencia) from tsubreferencia " +
                                    " where refOperativa = '" + objSoliTransferencia.sNoReferenciaOperativa + "' ";
                    }

                    //Se valida si la causa fue que no existe la referencia o que los datos no corresponden
                    if (fn_ExisteReferencia(sQuery))
                    {
                        //Se asigna mensaje
                        sContErrores += " la referencia si existe, pero la información no corresponde con los datos enviados en la referencia | ";
                    }
                    else
                    {
                        //Se asigna mensaje
                        sContErrores += " la referencia no existe | ";
                    }
                }
            }

            if (iContErrores == 0)
            {
                /*****Se valida el estatus de la solicitud de transferencia si es que ya existe****/

                //string sQueryiEstatus = " select idEstatusSolicitudTrans from tSolicitudTransferencia where noSolicitudTransferencia = '" + objSoliTransferencia.sNoSolicitudTransferencia + "' " +
                //                        " and idSubreferencia = (select idSubReferencia from tSubReferencia where refAdministrativa = '" + objSoliTransferencia.sNoReferenciaAdministrativa + "' " +
                //                        " and refOperativa = '" + objSoliTransferencia.sNoReferenciaOperativa + "' and idRefLogistica = " + objSoliTransferencia.iIdReferencia + " ) ";
                string sQueryiEstatus = " select idEstatusSolicitudTrans from tSolicitudTransferencia where noSolicitudTransferencia = '" + objSoliTransferencia.sNoSolicitudTransferencia + "' " +
                                        " and idSubreferencia = (select idSubReferencia from tSubReferencia where refOperativa = '" + objSoliTransferencia.sNoReferenciaOperativa + "')";

                string[] sResQueryiEstatus = objConexion.ejecutarConsultaRegistroSimple(sQueryiEstatus);

                //
                if (sResQueryiEstatus[1] != "1" && sResQueryiEstatus[1] != "13" && sResQueryiEstatus[1] != "14" && sResQueryiEstatus[1] != "15" && sResQueryiEstatus[1] != "")
                {
                    //string sQuerysEstatus = " select nomEstatusSolTransferencia from cEstatusSolicitudTrans where idEstatusSolicitudTrans = ( " +
                    //                    " select idEstatusSolicitudTrans from tSolicitudTransferencia where noSolicitudTransferencia = '" + objSoliTransferencia.sNoSolicitudTransferencia + "' " +
                    //                    " and idSubreferencia = (select idSubReferencia from tSubReferencia where refAdministrativa = '" + objSoliTransferencia.sNoReferenciaAdministrativa + "' " +
                    //                    " and refOperativa = '" + objSoliTransferencia.sNoReferenciaOperativa + "' and idRefLogistica = " + objSoliTransferencia.iIdReferencia + " ) )";
                    string sQuerysEstatus = " select nomEstatusSolTransferencia from cEstatusSolicitudTrans where idEstatusSolicitudTrans = ( " +
                                        " select idEstatusSolicitudTrans from tSolicitudTransferencia where noSolicitudTransferencia = '" + objSoliTransferencia.sNoSolicitudTransferencia + "' " +
                                        " and idSubreferencia = (select idSubReferencia from tSubReferencia where refOperativa = '" + objSoliTransferencia.sNoReferenciaOperativa + "') )";

                    string[] sResQuerysEstatus = objConexion.ejecutarConsultaRegistroSimple(sQuerysEstatus);


                    sIdEstatusSolicitudTrans = " Estatus Solicitud Transferencia: no es posible actualizar la Solicitud de Transferencia porque se encuentra en estatus " + sResQuerysEstatus[1] + " ";
                    iIdEstatusSolicitudTrans = int.Parse(sResQueryiEstatus[1]);
                }
                else
                {

                    iIdEstatusSolicitudTrans = 1;
                    sIdEstatusSolicitudTrans = "ABIERTA";
                }
            }
            // Valida si exitió algún error en la validación
            if (iContErrores == 0)
            {
                //no existió error
                objSoliTransferencia.bError = false;
            }
            else
            {
                //si no hay errores se quita mensaje
                objSoliTransferencia.bError = true;
            }
            //Mensaje de errores
            objSoliTransferencia.sMensaje = sContErrores;
        }
        catch (Exception ex)
        {
            // Atrapa excepcion al validar campos.
            objSoliTransferencia.bError = true;
            objSoliTransferencia.sMensaje = "Error al validar campos: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para actualizar la solicitud de transferencia.
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_ActualizarSolicitudTransferencia(SolicitudTransferenciaWS objSolicitudTransferencia)
    {
        // Instancia de la clase Conexion.
        Conexion objConexion = new Conexion();
        // Se verifica existencia de la solicitud de transferencia.
        string sRes = objConexion.generarSP("pa_ActualizarSolicitudTransferencia", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                // Se pasan como parámetros los objetos de SolicitudTransferencia a Base de Datos.
                objConexion.agregarParametroSP("@sInstancia", SqlDbType.VarChar, objSolicitudTransferencia.sInstancia.ToString());
                objConexion.agregarParametroSP("@sNoSolicitudTransferencia", SqlDbType.VarChar, objSolicitudTransferencia.sNoSolicitudTransferencia.ToString());
                objConexion.agregarParametroSP("@iIdReferencia", SqlDbType.Int, objSolicitudTransferencia.iIdReferencia.ToString());
                objConexion.agregarParametroSP("@sNoReferenciaAdministrativa", SqlDbType.VarChar, objSolicitudTransferencia.sNoReferenciaAdministrativa.ToString());
                objConexion.agregarParametroSP("@sNoReferenciaOperativa", SqlDbType.VarChar, objSolicitudTransferencia.sNoReferenciaOperativa.ToString());
                objConexion.agregarParametroSP("@sAduana", SqlDbType.VarChar, objSolicitudTransferencia.sAduana.ToString());
                objConexion.agregarParametroSP("@sNoGuiaMaster", SqlDbType.VarChar, objSolicitudTransferencia.sNoGuiaMaster.ToString());
                objConexion.agregarParametroSP("@sNoGuiaHouse", SqlDbType.VarChar, objSolicitudTransferencia.sNoGuiaHouse.ToString());
                objConexion.agregarParametroSP("@sRFCClientePrimario", SqlDbType.VarChar, objSolicitudTransferencia.sRFCClientePrimario.ToString());
                objConexion.agregarParametroSP("@sNombreProveedor", SqlDbType.VarChar, objSolicitudTransferencia.sNombreProveedor.ToString());
                objConexion.agregarParametroSP("@sRFCProveedor", SqlDbType.VarChar, objSolicitudTransferencia.sRFCProveedor.ToString());
                objConexion.agregarParametroSP("@sTipoMoneda", SqlDbType.VarChar, objSolicitudTransferencia.sTipoMoneda.ToString());
                objConexion.agregarParametroSP("@fComision", SqlDbType.Float, objSolicitudTransferencia.fComision.ToString());
                objConexion.agregarParametroSP("@sTipoCambio", SqlDbType.VarChar, objSolicitudTransferencia.sTipoCambio.ToString());
                objConexion.agregarParametroSP("@fMontoTipoCambio", SqlDbType.Float, objSolicitudTransferencia.fMontoTipoCambio.ToString());
                objConexion.agregarParametroSP("@fMontoTotalSolicitud", SqlDbType.Float, objSolicitudTransferencia.fMontoTotalSolicitud.ToString());
                objConexion.agregarParametroSP("@sNombreBanco", SqlDbType.VarChar, objSolicitudTransferencia.sNombreBanco.ToString());
                objConexion.agregarParametroSP("@sNoCuentaBancaria", SqlDbType.VarChar, objSolicitudTransferencia.sNoCuentaBancaria.ToString());
                objConexion.agregarParametroSP("@sNombreSolicitante", SqlDbType.VarChar, objSolicitudTransferencia.sNombreSolicitante.ToString());
                objConexion.agregarParametroSP("@sNombreEncargadoTesoreria", SqlDbType.VarChar, objSolicitudTransferencia.sNombreEncargadoTesoreria.ToString());
                objConexion.agregarParametroSP("@sObservaciones", SqlDbType.VarChar, objSolicitudTransferencia.sObservaciones.ToString());
                objConexion.agregarParametroSP("@dFechaAlta", SqlDbType.VarChar, objSolicitudTransferencia.dFechaAlta.ToString());
                objConexion.agregarParametroSP("@sRFCClienteSecundario", SqlDbType.VarChar, objSolicitudTransferencia.sRFCClienteSecundario);
                objConexion.agregarParametroSP("@sFirmaOperaciones", SqlDbType.VarChar, objSolicitudTransferencia.sFirmaOperaciones);
                objConexion.agregarParametroSP("@sTipoSolicitudTrans", SqlDbType.VarChar, objSolicitudTransferencia.sTipoSolicitudTrans);
                objConexion.agregarParametroSP("@sCargoA", SqlDbType.VarChar, objSolicitudTransferencia.sCargoA);
                objConexion.agregarParametroSP("@iComisionista", SqlDbType.Int, objSolicitudTransferencia.iComisionista.ToString());
                objConexion.agregarParametroSP("@sCodEmpleado", SqlDbType.VarChar, objSolicitudTransferencia.sCodEmpleado.ToString());
                objConexion.agregarParametroSP("@sNomAutoriza", SqlDbType.VarChar, objSolicitudTransferencia.sNomAutoriza.ToString());
                objConexion.agregarParametroSP("@sAdjudicable", SqlDbType.VarChar, objSolicitudTransferencia.sAdjudicable.ToString());
				
                //Se valida el tipo de solicitud
                if (objSolicitudTransferencia.iIdTipoSolicitudTrans == 1 || objSolicitudTransferencia.iIdTipoSolicitudTrans==5) //Gastos Terceros
                {
                    string sServicio = "";
                    // Se recorre lista de Servicios.
                    foreach (SevicioWS oServicioWs in objSolicitudTransferencia.lstServicioWs)
                    {
                        sServicio += oServicioWs.sCveSunServicio + "|" + oServicioWs.fMontoServicio.ToString() + "@";
                    }
                    objConexion.agregarParametroSP("@sServicios", SqlDbType.VarChar, sServicio);
                    objConexion.agregarParametroSP("@idEstatusSolicitudTrans", SqlDbType.Int, objSolicitudTransferencia.iIdEstatusSolicitudTrans.ToString());
                }
                else {
                    objConexion.agregarParametroSP("@sServicios", SqlDbType.VarChar, "");
                    objConexion.agregarParametroSP("@idEstatusSolicitudTrans", SqlDbType.Int, objSolicitudTransferencia.iIdEstatusSolicitudTrans.ToString());
                
                }

                // Se ejecuta el store procedure.
                sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                if (sResOut[0] == "1")
                {
                    objSolicitudTransferencia.bError = false;
                    objSolicitudTransferencia.sMensaje = "La solicitud de transferencia se realizo correctamente.";
                }
                else
                {
                    objSolicitudTransferencia.bError = true;
                    objSolicitudTransferencia.sMensaje = "Error al consultar la solicitud de transferencia: " + sResOut[0];
                }
            }
            catch (Exception ex)
            {
                // Mensajes de Excepción.
                objSolicitudTransferencia.bError = true;
                objSolicitudTransferencia.sMensaje = "Excepción al cargar la solicitud de transferencia" + ex.Message.ToString();
            }
        }
    }

    /// <summary>
    /// Método para insertar en la tabla tLogSolicitudTransferencia
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    /// <returns></returns>
    public string fn_LogActualizarReferenciaSolTransferencia(SolicitudTransferenciaWS objSolicitudTransferencia, string sObservacion)
    {
        try
        {
            string sResultado = "";
            // Instancia Clase Conexión.
            Conexion objConexion = new Conexion();

            // Se verifica existencia de la solicitud de transferencia.
            string sRes = objConexion.generarSP("pa_ActualizarLogCargaSolTransferencia", 0);
            string[] sResOut = new string[2];
            if (sRes == "1")
            {
                try
                {
                    // Se pasan como parámetros los objetos de SolicitudTransferencia a Base de Datos.
                    objConexion.agregarParametroSP("@sSolicitudTransferencia", SqlDbType.VarChar, objSolicitudTransferencia.sNoSolicitudTransferencia.ToString());
                    objConexion.agregarParametroSP("@sInstancia", SqlDbType.VarChar, objSolicitudTransferencia.sInstancia.ToString());
                    objConexion.agregarParametroSP("@sObservacion", SqlDbType.VarChar, sObservacion);
                    objConexion.agregarParametroSP("@idEstatusSolicitudTrans", SqlDbType.Int, objSolicitudTransferencia.iIdEstatusSolicitudTrans.ToString());

                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[0] == "1")
                    {
                        sResultado = "tLogSolicitudTransferencia cargada con éxito.";
                    }
                    else
                    {
                        sResultado = "Error en la carga: " + sResOut[1];
                    }

                } catch(Exception ex) {
                    sResultado = ex.Message.ToString();
                }
            }
            return sResultado;
        }
        catch (Exception ex)
        {
            return ex.Message.ToString();
        }
    }

    
    public string fn_LogCarga(ReferenciaWs objReferenciaWs)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //inicia query
            string sQuery = "insert into tLogReferenciaAct(idRefLogistica,refAdministrativa,refOperativa,aduana,patente,pedimento,error,observacion,fechaOperacion)" +
                            " values(" + objReferenciaWs.iIdReferencia + ",'" + objReferenciaWs.sNoReferenciaAdministrativa + "','" + objReferenciaWs.sNoReferenciaOperativa + "'," +
                            " '" + objReferenciaWs.sAduana + "','" + objReferenciaWs.sPatente + "','" + objReferenciaWs.sPedimento + "'," +
                            " '" + objReferenciaWs.bError + "','" + objReferenciaWs.sMensaje.Replace("'", "") + "',GETDATE())";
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
    /// Método para insertar en la tabla tLogRecepcionSolicitudTrans
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    /// <returns></returns>
    public string fn_LogSolTransferencia_WS(SolicitudTransferenciaWS objSolicitudTrans, string sRespuestaWS)
    {
        try
        {
            //Variable para desglozar la lista de los servicios
            string sLista = "";
            //Se recorre la lista de servicios
            foreach (SevicioWS oServicioWs in objSolicitudTrans.lstServicioWs)
            {
                sLista += oServicioWs.sCveSunServicio + "|" + oServicioWs.fMontoServicio.ToString() + "@";
            }
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //inicia query
            string sQuery = "insert into tLogSolTransferencia_WS(instancia,noSolicitudTransferencia,idReferencia,noReferenciaAdministrativa,noReferenciaOperativa,aduana,sNoGuiaMaster,sNoGuiaHouse,rfcClientePrimario,"+
            "rfcClienteSecundario,nombreProveedor,rcfProveedor,serviciosArray,tipoMoneda,comision,tipoCambio,montoTipoCambio,montoTotalSolicitud,nombreBanco,cuentaBancaria,nombreSolicitante,nombreEncargadoTesoreria,"+
            "firmaOperaciones,observaciones,fechaAlta,tipoSolicitud,idEstatusSolicitudTrans,archivoPdf,cargoA,fechaRecepcion,respuestaWS,Comisionista,nomAutoriza,codEmpleado,adjudicable)" +
            " values('" +objSolicitudTrans.sInstancia+"','"+objSolicitudTrans.sNoSolicitudTransferencia+"',"+
            "'"+objSolicitudTrans.iIdReferencia+"','"+objSolicitudTrans.sNoReferenciaAdministrativa+"','"+objSolicitudTrans.sNoReferenciaOperativa+"','"+objSolicitudTrans.sAduana+"',"+
            "'"+objSolicitudTrans.sNoGuiaMaster+"','"+objSolicitudTrans.sNoGuiaHouse+"','"+objSolicitudTrans.sRFCClientePrimario+"','"+objSolicitudTrans.sRFCClienteSecundario+"','"+objSolicitudTrans.sNombreProveedor+"',"+
            "'"+objSolicitudTrans.sRFCProveedor+"','"+sLista+"','"+objSolicitudTrans.sTipoMoneda+"','"+objSolicitudTrans.fComision.ToString()+"','"+objSolicitudTrans.sTipoCambio+"','"+objSolicitudTrans.fMontoTipoCambio.ToString()+"',"+
            "'"+objSolicitudTrans.fMontoTotalSolicitud.ToString()+"','"+objSolicitudTrans.sNombreBanco+"','"+objSolicitudTrans.sNoCuentaBancaria+"','"+objSolicitudTrans.sNombreSolicitante+"','"+sNombreEncargadoTesoreria+"','"+objSolicitudTrans.sFirmaOperaciones+"',"+
            "'"+objSolicitudTrans.sObservaciones+"','"+objSolicitudTrans.dFechaAlta.ToString()+"','"+objSolicitudTrans.sTipoSolicitudTrans+"','"+objSolicitudTrans.iIdEstatusSolicitudTrans.ToString()+"','"+objSolicitudTrans.sPdf+"','"+objSolicitudTrans.sCargoA+"',GETDATE(),"+
            "'"+sRespuestaWS+"','" + objSolicitudTrans.iComisionista + "','"+objSolicitudTrans.sNomAutoriza+"','"+objSolicitudTrans.sCodEmpleado+"','"+objSolicitudTrans.sAdjudicable+"')";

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
    /// Método para guardar el archivo pdf
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    /// <returns></returns>
    public void fn_GuardarArchivoPDF(string sPDF, string sNoSolicitudTransferencia)
    {
        //Se crea objeto de Solicitud
        SolicitudTransferencia objSolicitudTransferencia = new SolicitudTransferencia();

        //Se obtiene el id de la referencia
        string[] sSolicitud = fn_ObtenerIdSolicitudTrans(sNoSolicitudTransferencia);
        //Se almacena el id de la solicitud
        int iIdSolicitud = int.Parse(sSolicitud[1]);

        //Se crea el nombre del archivo
        string sNombreArchivo = "SolicitudTransferencia_" + iIdSolicitud + ".pdf";
        //Se crea la ruta inicial
        string sRutaInicial = HttpContext.Current.Server.MapPath("~\\Documentos\\");
        //Se crea la ruta
        string sRuta = sRutaInicial + "SolicitudTransferencia\\" + sNombreArchivo;

        //Se verifica si existe el archivo
        if (File.Exists(sRuta))
            //Se elimina el archivo
            File.Delete(sRuta);

        //Se crea variable para almacenar arreglo byte
        byte[] arrbPDF = Convert.FromBase64String(sPDF);
        //Se guarda el archivo
        System.IO.File.WriteAllBytes(sRuta, arrbPDF);

        ////Se crea el objeto para guardar el pdf en el servidor
        //ServicioFtp objServicioFtp = new ServicioFtp("transferenciaArchivo");
        ////obtine configuracion del servidor ftp
        //objServicioFtp.fn_ObtenerServidorFtp(objServicioFtp);

        //se crea una instancia para guardar la información del pdf
        ArchivoFactura objArchivoFactura = new ArchivoFactura();
        objArchivoFactura.sCarpetaCont = "SolicitudTransferencia";
        objArchivoFactura.sCarpeta = "SolicitudTransferencia";
        objArchivoFactura.sNomArchivoPdf = sNombreArchivo;
        objArchivoFactura.sRutaProyecto = sRutaInicial + "SolicitudTransferencia";
        try
        {
            //Se pasan los parametros
            objSolicitudTransferencia.sRutaPDF = objArchivoFactura.sCarpeta + "\\" + objArchivoFactura.sNomArchivoPdf;
            objSolicitudTransferencia.sNombreArchivo = objArchivoFactura.sNomArchivoPdf;
            objSolicitudTransferencia.iIdSolicitudTransferencia = iIdSolicitud;
            //Se ejecuta el método para guardar 
            objSolicitudTransferencia.fn_GuardarDreccionPdfSolicitud(objSolicitudTransferencia);

            //transfiere archivo al servidor ftp
            //descomentar objServicioFtp.fn_MoverArchivoAFtpPDFSolicitud(objServicioFtp, objArchivoFactura, objArchivoFactura.sRutaProyecto);

            //Se envian archivos al S3
            ServicioS3 servicioS3 = new ServicioS3();
            //se buscan las rutas donde se va almacenar de manera local(sRutaArchivoLocal) y en en S3(sRutaDestinoBucketS3)
            servicioS3.fn_BuscarRutasMover(servicioS3, "SolicitudTrans");
            //Guardado de Archivo PDF
            servicioS3.sRutaArchivoLocal = servicioS3.sRutaArchivoLocal + objArchivoFactura.sNomArchivoPdf;
            servicioS3.sNombreArchivo = objArchivoFactura.sNomArchivoPdf;

            //se guarda el archivo en s3 "Mover"
            bool bTags = true;
            servicioS3.fn_ServiciosS3(servicioS3, "Mover", bTags);
            //se comprueba la accion de mover al s3
            if (servicioS3.bResultado == false)
            {//"No se pudo cargar el archivo";
                objSolicitudTransferencia.iRutaS3 = 0;
            }
            else
            {//"Se pudo cargar el archivo";
                objSolicitudTransferencia.iRutaS3 = 1;
            }
        }
        catch (Exception ex)
        {
            //Mensaje de error
            objSolicitudTransferencia.sMensaje = ex.Message.ToString();

        }
        //slimina el archivo 
        if (System.IO.File.Exists(sRuta))
            System.IO.File.Delete(sRuta);
    }

    /// <summary>
    /// Método para obtener el id de la solicitud
    /// </summary>
    /// <param name="sNoSolicitudTransferencia"></param>
    /// <returns></returns>
    public string[] fn_ObtenerIdSolicitudTrans(string sNoSolicitudTransferencia)
    {
        string[] sResOut = new string[2];
        try
        {
            // Se crea objeto
            Conexion objConexion = new Conexion();
            //Se crea query
            string sQuery = "select idSolicitudTransferencia from tSolicitudTransferencia where noSolicitudTransferencia='" + sNoSolicitudTransferencia + "'";
            //Se ejecuta la query
            sResOut = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            return sResOut;
        }
        catch (Exception ex)
        {
            sResOut[1] = ex.ToString();
            return sResOut;
        }
    }

    /// <summary>
    /// Método para validar si ya existe el numero de solictud y si ya fue enviado a SUN
    /// </summary>
    /// <param name="sNoSolicitudTransferencia"></param>
    /// <returns></returns>
    public bool fn_ValidarSolicitud(string sNoSolicitudTransferencia)
    {
        string[] sResOut=new string[2];
        try
        {
            // Se crea objeto
            Conexion objConexion = new Conexion();
            //Se crea query
            string sQuery = "select CASE WHEN '"+sNoSolicitudTransferencia+"' IN(select noSolicitudTransferencia from tSolicitudTransferencia) "+
                            "THEN CASE WHEN((select idEstatusSolicitudTrans from tSolicitudTransferencia where noSolicitudTransferencia = '"+sNoSolicitudTransferencia+"') in(1, 13, 14,15)) THEN(select '1') "+
                            " ELSE(select '0') END ELSE(select '1') END AS sEstatus ";
            sResOut = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        }
        catch (Exception ex)
        {
            sResOut[1] = ex.ToString();
            return false;
        }
        //Valida si existe la solicitud y si ya fue enviada a SUN
        if (sResOut[1] == "1")
            return true;
        else
            return false;
    }

    /// <summary>
    /// Metodo que valida que exista el cliente
    /// </summary>
    /// <param name="sCliente"></param>
    /// <returns></returns>
    public bool fn_ExisteReferencia(string sQuery)
    {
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
}