using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

/// <summary>
/// Descripción breve de FacturacionConsultoria
/// </summary>
public class FacturacionConsultoria
{

    //metodos set y get de parametros de entrada
    public string sInstancia { get; set; }  
    public string sRFCCliente { get; set; }
    public string sFolioTransitorio { get; set; }
    public string sArrServicios { get; set; }
    public string sMoneda { get; set; }
    public decimal dTipoCambio { get; set; }
    public string sRefAdministrativa { get; set; }
    public string sRefOperativa { get; set; }
    public string sDatosServicio { get; set; }
    public string sCveServicio { get; set; }

    public DataTable dt_ServicioFT;

    //metodos set y get de respuesta
    public bool bRespuesta { get; set; }


    public FacturacionConsultoria()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    #region fn_ValidaReferenciaExiste
    /// <sumary>
    /// Método para validar si la referencia existe
    /// </sumary>
    /// <returns>Retorna true o false dependiendo si la referencia existe</returns>
    public bool fn_ValidaReferenciaExiste(string sReferenciaAdministrativa, string sReferenciaOperativa)
    {
        // se reemplazan los corchetes
        sReferenciaOperativa = sReferenciaOperativa.Replace("[", "/");
        string sQuery = "";
        // se construye consulta
        sQuery = "SELECT COUNT(idSubreferencia) FROM tSubReferencia tsubr WHERE tsubr.refAdministrativa='" + sReferenciaAdministrativa + "' and tsubr.refOperativa='" + sReferenciaOperativa + "' and idEstatusReferencia in (2,5,7,10,11,14)";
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

    #region fn_ValidaClienteExiste
    /// <sumary>
    /// Método para validar si el Cliente existe
    /// </sumary>
    /// <returns>Retorna true o false dependiendo si el cliente existe</returns>
    public bool fn_ValidaClienteExiste(string sRFCCliente)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM tCliente tc where (tc.rfc='" + sRFCCliente + "' or tc.rfcHomologado='" + sRFCCliente + "') and idEstatus=1";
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
    #endregion

    #region fn_ValidaFolioExiste
    /// <sumary>
    /// Método para validar si el Folio Transitorio existe
    /// </sumary>
    /// <returns>Retorna true o false dependiendo si el Folio existe</returns>
    public bool fn_ValidaFolioExiste(string sFolioTransitorio)
    {
        //Se crea variable
        string sQuery = "";
        //se construye consulta
        sQuery = " select idFolioTransitorio from tFolioTransitorio where folioTransitorio = '" + sFolioTransitorio + "'";
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[1] == "")
        { 
            return true; //No existe pero se envia true para que continue y lo inserte
        }
        else
        { //Si existe, se valida que no este facturado para poder actualizar

            //Se crea variable
            string sQuery2 = "";
            //se construye consulta
            sQuery2 = " select idEstatus from tOrdenVenta tov where tov.idFolioTransitorio =" + sRes[1] + " and idTipoOrdenVenta=4";

            string[] sRes2 = objConexion.ejecutarConsultaRegistroSimple(sQuery2);
            if (sRes2[1] == "1" || sRes2[1] == "5" || sRes2[1] == "6" || sRes2[1] == "")
            {
                return true; //Existe pero se actualiza porque no esta facturado
            }
            else
            {
                return false; //Existe y No se pude actualizar porque esta facturado
            }
        }
    }
    #endregion

    #region fn_ValidaServicioExiste
    /// <sumary>
    /// Método para validar si el Servicio Existe
    /// </sumary>
    /// <returns>Retorna true o false dependiendo si el servicio es correcto</returns>
    public void fn_ValidaServicioExiste(FacturacionConsultoria objsDatosServicio)
    {
        string sQuery = "";
        //Se crea consulta de BD
        sQuery = " select convert(varchar,idServicio) from cServicio where cveSunServicio = '" + objsDatosServicio.sCveServicio + "' ";
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[1] != "")
        {
            //Se llena atributo con datos de servicio y se retorna un true verificando existencia
            objsDatosServicio.sDatosServicio = sRes[1];
            objsDatosServicio.bRespuesta = true;
            
        }
        else
        {
            objsDatosServicio.bRespuesta = false;
           
        }
    }
    #endregion

    /// <summary>
    /// Método para Insertar Datos de Cuenta en base de datos
    /// </summary>
    /// <param name="objsDatosServicio"></param>
    /// <param name="objRespuesta"></param>
    public void fn_InsertarDatosCuentaFacturacion(FacturacionConsultoria objsDatosServicio, Respuesta.RespuestaFacturacionConsultoria objRespuesta)
    {
        
        try
        {

            
            //columnas de la tabla servicios
            string[] arrColumnasServicio = new string[] { "iIdServicio", "fImporte", "iPocentajeIVA" };

            //Se crea tabla para guardar los servicios y mandarlos a base de datos
            objsDatosServicio.dt_ServicioFT = new DataTable();

            //Instancia clase utilerias
            Utilerias objUtilerias = new Utilerias();

            //Se construye la tabla servicio
            objUtilerias.fn_GeneraDataTable(objsDatosServicio.dt_ServicioFT, arrColumnasServicio);

            //Se construye lista para servicios                                                                 
            List<string> lstServicios = new List<string>();
            List<string> lstDatosServicios = new List<string>();
            int iServicios = 0;

            //Se valida que la cadena de servicios no venga vacia
            if (objsDatosServicio.sDatosServicio != "")
            {
                lstServicios = objsDatosServicio.sDatosServicio.Split(']').ToList();
                iServicios = lstServicios.Count();

                //Se recorre cada uno de los servicios para obtener los datos
                for (int i = 0; i < iServicios; i++)
                {
                    //Se crea lista de Datos Servicios para guardar en la tabla
                    lstDatosServicios = lstServicios[i].Split(',').ToList();
                   
                    //Se agregan los servicios a la tabla que se almacenará en base de datos
                    objsDatosServicio.dt_ServicioFT.Rows.Add(lstDatosServicios[0], lstDatosServicios[1], lstDatosServicios[2]);
                   
                }

                //Se instancia la clase conexión 
                Conexion objConexion = new Conexion();
                //Se verifica existencia del SP
                string sRes = objConexion.generarSP("pa_GuardarFolioTransitorioFacturacionWS", 0);
                string[] sResOut = new string[2];
                if (sRes == "1")
                {
                    try
                    {
                        //Se pasan los parametros del SP
                        objConexion.agregarParametroSP("@sFolioTransitorio", SqlDbType.VarChar, objsDatosServicio.sFolioTransitorio.ToString());
                        objConexion.agregarParametroSP("@sInstancia", SqlDbType.VarChar, objsDatosServicio.sInstancia.ToString());
                        objConexion.agregarParametroSP("@sRefAdministrativa", SqlDbType.VarChar, objsDatosServicio.sRefAdministrativa.ToString());
                        objConexion.agregarParametroSP("@sRefOperativa", SqlDbType.VarChar, objsDatosServicio.sRefOperativa.ToString());
                        objConexion.agregarParametroSP("@sRFCCliente", SqlDbType.VarChar, objsDatosServicio.sRFCCliente.ToString());
                        objConexion.agregarParametroSPTabla("@tServicios", objsDatosServicio.dt_ServicioFT);
                        objConexion.agregarParametroSP("@sMoneda", SqlDbType.VarChar, objsDatosServicio.sMoneda.ToString().ToUpper());
                        objConexion.agregarParametroSP("@dTipoCambio", SqlDbType.Decimal, objsDatosServicio.dTipoCambio.ToString());


                        //Se ejecuta el SP
                        sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                        if (sResOut[0] == "1")
                        {
                            //Se retorna el mensaje de éxito
                            objRespuesta.bError = false;
                            objRespuesta.sMensaje = (sResOut[1].ToString() == "2" ? "Cuenta actualizada con éxito" : "Cuenta cargada con éxito");
                            objRespuesta.sCodigoError = "111";

                            //Se registra Log de Facturacion Consultoria
                            objsDatosServicio.fn_LogFacturacionConsultoria(objsDatosServicio,objRespuesta);

                        }
                        else
                        {
                            //Se retorna el mensaje de error
                            objRespuesta.bError = true;
                            objRespuesta.sMensaje = "Error al actualizar Cuenta: " + sResOut[0];
                            objRespuesta.sCodigoError = "222";

                            //Se registra Log de Facturacion Consultoria
                            objsDatosServicio.fn_LogFacturacionConsultoria(objsDatosServicio,objRespuesta);
                        }
                    }
                    catch (Exception ex)
                    {
                        //Se guarda el mensaje de error
                        objRespuesta.bError = true;
                        objRespuesta.sMensaje = "Excepción al cargar Cuenta: " + ex.Message.ToString();
                        objRespuesta.sCodigoError = "222";

                        //Se registra Log de Facturacion Consultoria
                        objsDatosServicio.fn_LogFacturacionConsultoria(objsDatosServicio,objRespuesta);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            //Atrapa Exception al guardar en base de fatos
            objRespuesta.bError = true;
            objRespuesta.sMensaje = "Excepción al cargar Cuenta: " + ex.Message.ToString();
            objRespuesta.sCodigoError = "222";
           
            //Se registra Log de Facturacion Consultoria
            objsDatosServicio.fn_LogFacturacionConsultoria(objsDatosServicio,objRespuesta);
        }
    }

    /// <summary>
    /// Método para guardar log de Facturación Consultoria
    /// </summary>
    /// <param name="objFacturacionConsultoria"></param>
    /// <param name="objRespuesta"></param>
    /// <returns></returns>
    public string fn_LogFacturacionConsultoria(FacturacionConsultoria objFacturacionConsultoria, Respuesta.RespuestaFacturacionConsultoria objRespuesta)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //inicia query
            string sQuery = " INSERT INTO tLogWSFacturacionConsultoria (sInstancia,sRefAdministrativa,sRefOperativa,sRFCCliente,sFolioTransitorio,sArrServicios, "+
                            "sMoneda,sTipoCambio,fecha,sObservaciones)"+
					        "values('"+ objFacturacionConsultoria.sInstancia + "', '" + objFacturacionConsultoria.sRefAdministrativa + "', '" + objFacturacionConsultoria.sRefOperativa + "', '" + objFacturacionConsultoria.sRFCCliente +
                            "', '" + objFacturacionConsultoria.sFolioTransitorio + "', '" + objFacturacionConsultoria.sArrServicios + "', '" + objFacturacionConsultoria.sMoneda + "', '" + objFacturacionConsultoria.dTipoCambio.ToString() + 
                            "', GETDATE(), '" + objRespuesta.sMensaje + "')";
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