using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

public class Cliente
{

    public int iIdCliente { get; set; }
    public string sIdCliente { get; set; }
    public int iResultado { get; set; }
    public string sMensaje { get; set; }
    public string sNomCliente { get; set; }
    public string sRfc { get; set; }
    public string sRazonSocial { get; set; }
    public string sCalle { get; set; }
    public string sNoInterior { get; set; }
    public string sNoExterior { get; set; }
    public string sColonia { get; set; } //Nuevo
    public string sCodPostal { get; set; }
    public int iIdCiudad { get; set; }
    public string sCiudad { get; set; }
    public int iIdEstado { get; set; } //Nuevo
    public string sEstado { get; set; } //Nuevo
    public int iIdPais { get; set; }
    public string sPais { get; set; }
    public string sMunicipio { get; set; }
    public string sCorreoElectronico { get; set; }
    public string fComision { get; set; }
    public int iIdTipoCliente { get; set; }
    public string sClaveCliente { get; set; }
    public int iIdAduana { get; set; }
    public int iIdComitente { get; set; }
    public int iIdProveedor { get; set; }
    public int iIdServicio { get; set; }
    public int iAsignado { get; set; }
    public int iAccion { get; set; }
    public string sIdServicios { get; set; }
    public string sNomServicio { get; set; }
    public int iIdClienteSecundario { get; set; }
    public int iIdReferencia { get; set; }
    public int iIdFolioT { get; set; }
    public int iIdFormaPago { get; set; }
    public int iIdCFDI { get; set; }
    public string sCFDI { get; set; }
    public string sRFCNADSI { get; set; }
    public string sMetodoPago { get; set; }
    public string sFormaPago { get; set; }
    public string sCveFormaPago { get; set; }
    public string sUsoCFDI { get; set; }
    public string sRegimenFiscalReceptor { get; set; }    

    public int iIdTipo { get; set; }

    public int sCSF { get; set; }
    public int sCRZ { get; set; }
    public int sCDF { get; set; }
    public int sOTRO1 { get; set; }
    public int sOTRO2 { get; set; }
    public string sRFCGENERICO { get; set; }
    public DataTable LogCliente { get; set; }
    public int iIdUsuarioFac { get; set; }
    public int iDiasCredito { get; set; }

    private string sModificaciones { get; set; }

    /// <summary>
    /// Método para obtener datos del cliente
    /// </summary>
    /// <param name="objComitente"></param>
    public void fn_ObtenerDatosCliente(Cliente objCliente)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "sNomCliente", "sRfc", "sRazonSocial", "sCalle", "sNoInterior",
                                  "sNoExterior", "sColonia", "sCodPostal", "sMunicipio", "sCorreoElectronico", "fComision",
                                  "iIdCiudad", "iIdEstado" ,"iIdPais", "iIdTipoCliente","sClaveCliente",
                                  "sCiudad", "sEstado","sPais","sFormaPago","sCveFormaPago","iIdFormaPago","iIdCFDI","sMetodoPago","sCFDI","sRFCNADSI","sRFCGENERICO","iIdTipo","iDiasCredito"};
        //Se crea la consulta
        string sQuery = @"select nomCliente sNomCliente
	                    , rfc sRfc
	                    , razonSocial sRazonSocial
	                    , calle sCalle
	                    , noInterior sNoInterior
	                    , noExterior sNoExterior
	                    , colonia sColonia
	                    , codPostal sCodPostal
	                    , municipio as sMunicipio
	                    , correoElectronico sCorreoElectronico
	                    , convert(varchar,comision) fComision
	                    , ISNULL(t_cl.idCiudad,(select top 1 idCiudad from cCiudad where cveCiudad='VACIO')) iIdCiudad
	                    , ISNULL(t_cl.idEstado,(select top 1 idEstado from cEstado where cveEstado='VAC')) iIdEstado
	                    , ISNULL(t_cl.idPais,(select top 1 idPais from cPais where cvePais='VAC')) iIdPais
	                    , idTipoCliente iIdTipoCliente
	                    , claveCliente sClaveCliente
	                    , ISNULL((SELECT Cadena FROM dbo.fn_StringSplit(c_ci.nomCiudad,'-') WHERE Posicion=1),' ') sCiudad
	                    , ISNULL(c_es.nomEstado,' ') sEstado
	                    , ISNULL(UPPER(c_pa.nomPais),' ') sPais
	                    , (select ct.conceptoTipoPago from cTipoPago ct where ct.idTipoPago=t_cl.idTipoPago) as sFormaPago
                        , (select ct.cveTipoPago from cTipoPago ct where ct.idTipoPago=t_cl.idTipoPago) as sCveFormaPago
	                    , t_cl.idTipoPago as iIdFormaPago
	                    , t_cl.idCFDI as iIdCFDI
	                    , t_cl.metodoPago as sMetodoPago
                        , isnull((select cveCFDI from cCFDI cc where cc.idCFDI=t_cl.idCFDI),'') as sCFDI
                        , t_cl.rfcHomologado as sRFCNADSI
                        , t_cl.rfcGenericoCE as sRFCGENERICO
                        , t_cl.idTipoCliente AS iIdTipo
                        , t_cl.numeroDiasCredito AS iDiasCredito
                    from tCliente t_cl 
                    left join cCiudad  c_ci 
	                    on t_cl.idCiudad = c_ci.idCiudad 
                    left join cEstado c_es 
	                    on t_cl.idEstado = c_es.idEstado 
                    left join cPais  c_pa 
	                    on t_cl.idPais = c_pa.idPais 
                    where idCliente =" + objCliente.iIdCliente;
        //Se ejecuta el método para obtener datos
        string sRes = objConexion.ejecutaRecuperaObjeto<Cliente>(sQuery, arrAtributos, objCliente);
        //valida consulta
        if (sRes == "1")
        {
            //Se asigna el resultado éxito
            objCliente.iResultado = 1;
            objCliente.sMensaje = "Cliente consultado correctamente";
        }
        else
        {
            //Se asigna el resultado erro
            objCliente.iResultado = 0;
            objCliente.sMensaje = "Error al consulta los datos del cliente: " + sRes;
        }

    }

    /// <summary>
    /// Método para guardar cliente
    /// </summary>
    /// <param name="objComitente"></param>
    public void fn_GuardarCliente(Cliente objCliente,string sIdUsuario)
    {
        //Antes de guardar el cliente se obtiene en un nuevo objeto los datos actuales
        //para enviarse en notificacion a Sistemas administrativos
        Cliente objClienteAnterior = new Cliente();
        //Se valida si es cliente nuevo
        if (!String.IsNullOrEmpty(objCliente.iIdCliente.ToString()))
        {
            //Se adigna el id y se obtienen los datos
            objClienteAnterior.iIdCliente = objCliente.iIdCliente;
            objClienteAnterior.fn_ObtenerDatosCliente(objClienteAnterior);
        }
        

        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarCliente", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objCliente.iIdCliente.ToString());
                objConexion.agregarParametroSP("@sNomCliente", SqlDbType.VarChar, objCliente.sNomCliente);
                objConexion.agregarParametroSP("@sRfc", SqlDbType.VarChar, objCliente.sRfc);
                objConexion.agregarParametroSP("@sRazonSocial", SqlDbType.VarChar, objCliente.sRazonSocial);
                objConexion.agregarParametroSP("@sCalle", SqlDbType.VarChar, objCliente.sCalle);
                objConexion.agregarParametroSP("@sNoInterior", SqlDbType.VarChar, objCliente.sNoInterior.ToString());
                objConexion.agregarParametroSP("@sNoExterior", SqlDbType.VarChar, objCliente.sNoExterior.ToString());
                objConexion.agregarParametroSP("@sColonia", SqlDbType.VarChar, objCliente.sColonia);
                objConexion.agregarParametroSP("@sCodPostal", SqlDbType.VarChar, objCliente.sCodPostal);
                objConexion.agregarParametroSP("@iIdCiudad", SqlDbType.Int, objCliente.iIdCiudad.ToString());
                objConexion.agregarParametroSP("@iIdEstado", SqlDbType.Int, objCliente.iIdEstado.ToString());
                objConexion.agregarParametroSP("@iIdPais", SqlDbType.Int, objCliente.iIdPais.ToString());
                objConexion.agregarParametroSP("@sMunicipio", SqlDbType.VarChar, objCliente.sMunicipio.ToString());
                objConexion.agregarParametroSP("@sCorreoElectronico", SqlDbType.VarChar, objCliente.sCorreoElectronico);
                objConexion.agregarParametroSP("@fComision", SqlDbType.VarChar, objCliente.fComision.ToString());
                objConexion.agregarParametroSP("@sClaveCliente", SqlDbType.VarChar, objCliente.sClaveCliente.ToString());
                objConexion.agregarParametroSP("@sCiudad", SqlDbType.VarChar, objCliente.sCiudad.ToString());
                objConexion.agregarParametroSP("@sEstado", SqlDbType.VarChar, objCliente.sEstado.ToString());
                objConexion.agregarParametroSP("@sPais", SqlDbType.VarChar, objCliente.sPais.ToString());
                objConexion.agregarParametroSP("@iIdFormaPago", SqlDbType.Int, objCliente.iIdFormaPago.ToString());
                objConexion.agregarParametroSP("@iIdCFDI", SqlDbType.Int, objCliente.iIdCFDI.ToString());
                objConexion.agregarParametroSP("@sMetodoPago", SqlDbType.VarChar, objCliente.sMetodoPago.ToString());

                objConexion.agregarParametroSP("@iIdTipoCliente", SqlDbType.VarChar, objCliente.iIdTipoCliente.ToString());

                objConexion.agregarParametroSP("@sIdUsuario", SqlDbType.Int, sIdUsuario);
                objConexion.agregarParametroSP("@iDiasCredito", SqlDbType.Int, objCliente.iDiasCredito.ToString());

                string csf = objCliente.sCSF.ToString();
                string crz = objCliente.sCRZ.ToString();
                string cdf = objCliente.sCDF.ToString();
                string otro1 = objCliente.sOTRO1.ToString();
                string otro2 = objCliente.sOTRO2.ToString();

                if (csf == "1")
                {
                    csf = "CSF" + objCliente.sRfc.ToString();
                    objCliente.sModificaciones += "\nSe modifico la Constancia de Situación Fiscal";
                }
                else
                {
                    csf = "";
                }

                if (crz == "1")
                {
                    crz = "CRZ" + objCliente.sRfc.ToString();
                    objCliente.sModificaciones += "\nSe modificó el archivo de Cambio de Razón Social";
                }
                else
                {
                    crz = "";
                }

                if (cdf == "1")
                {
                    cdf = "CDF" + objCliente.sRfc.ToString();
                    objCliente.sModificaciones += "\nSe modificó el archivo de Cambio de Domicilio Fiscal";
                }
                else
                {
                    cdf = "";
                }

                if (otro1 == "1")
                {
                    otro1 = "OTRO1" + objCliente.sRfc.ToString();
                    objCliente.sModificaciones += "\nSe modificó el archivo de otros numero 1";
                }
                else
                {
                    otro1 = "";
                }

                if (otro2 == "1")
                {
                    otro2 = "OTRO2" + objCliente.sRfc.ToString();
                    objCliente.sModificaciones += "\nSe modificó el archivo de otros numero 2";
                }
                else
                {
                    otro2 = "";
                }

                objConexion.agregarParametroSP("@sCSF", SqlDbType.VarChar, csf);
                objConexion.agregarParametroSP("@sCRZ", SqlDbType.VarChar, crz);
                objConexion.agregarParametroSP("@sCDF", SqlDbType.VarChar, cdf);
                objConexion.agregarParametroSP("@sOTRO1", SqlDbType.VarChar, otro1);
                objConexion.agregarParametroSP("@sOTRO2", SqlDbType.VarChar, otro2);

                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");


                if (sResOut[0] == "1")
                {

                    //// se envia cliente a Global
                    //bool iResGlobal = fn_EnvioClienteNL(objCliente);
                    //if (iResGlobal)
                    //{
                    //Se retorna el mensaje de éxito
                    objCliente.iResultado = 1;
                    objCliente.iIdCliente = int.Parse(sResOut[1]);
                    //objCliente.fn_LogCliente(objCliente, "1", "1");
                    objCliente.sMensaje = "Cliente guardado con éxito.";
                    //}
                    //else
                    //{
                    //    //Se retorna el mensaje con la aclaracion del error en Global
                    //    objCliente.iResultado = 0;
                    //    objCliente.sMensaje = "Cliente guardado en NADSI, pero no fue enviado a NAD Logisitica: " + objCliente.sMensaje;
                    //    objCliente.iIdCliente = int.Parse(sResOut[1]);
                    //}


                    /*
                    string query = "INSERT INTO tArchivosCliente(idArchivosCliente,idCliente,nombre_CSF_PDF,nombre_CRZ_PDF,nombre_CDF_PDF,nombre_OTRO1_PDF,nombre_OTRO2_PDF,rutaPDF)"
                                    +"VALUES('',"+idcli+",'"+csf+"','"+crz+ "','"+cdf+ "','"+otro1+ "','"+otro2+"','')";
                    objConexion.ejecutarComando(query);
                    */
                }
                else
                {
                    //Se retorna el mensaje de error
                    objCliente.iResultado = 0;
                    objCliente.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objCliente.iResultado = 0;
                objCliente.sMensaje = ex.Message;
            }
        }

        //Se valida que la operacion se realizo con exito y se envia correo de notificacion
        if (objCliente.iResultado == 1)
        {
            //Con los datos anteriores y los nuevos se mandan al metodo de envio de correo
            fn_EnviarNotificacionModificacionCliente(objClienteAnterior, objCliente.iIdCliente);
        }
    }


    /// <summary>
    /// Método para quitar Comitente
    /// </summary>
    /// <param name="objComitente"></param>
    public void fn_QuitarCliente(Cliente objCliente)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_QuitarCliente", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objCliente.iIdCliente.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objCliente.iResultado = 1;
                    objCliente.sMensaje = "Cliente quitado con éxito.";
                    objCliente.iIdCiudad = int.Parse(sResOut[1]);
                }
                else
                {
                    //Se retorna el mensaje de error
                    objCliente.iResultado = 0;
                    objCliente.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objCliente.iResultado = 0;
                objCliente.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para validar que la cliente no exista
    /// </summary>
    /// <param name="objCliente"></param>
    public void fn_ValidarComitenteExiste(Cliente objCliente)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery
        string sQuery = "";
        if (objCliente.sClaveCliente == "")
        {
            sQuery = "SELECT count(*) FROM tCliente WHERE rfc='" + objCliente.sRfc + "' and idCliente !=" + objCliente.iIdCliente;
        }
        else
        {
            sQuery = "SELECT COUNT(*) FROM tCliente WHERE claveCliente='" + objCliente.sClaveCliente + "' and idCliente != " + objCliente.iIdCliente + "";
        }
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el iResultado 
        objCliente.iResultado = int.Parse(sRes[1]);
        //Se retorna mensaje en caso de que exista la Comitente
        objCliente.sMensaje = "El cliente ya existe.";
    }

    /// <summary>
    /// Método para guardar el cliente comitente
    /// </summary>
    /// <param name="objAduana"></param>
    public void fn_GuardarClienteComitente(Cliente objCliente)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarClienteComitente", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdComitente", SqlDbType.Int, objCliente.iIdComitente.ToString());
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objCliente.iIdCliente.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objCliente.iResultado = 1;
                    objCliente.sMensaje = "Comitente guardado con éxito";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objCliente.iResultado = 0;
                    objCliente.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objCliente.iResultado = 0;
                objCliente.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para guardar el cliente de la aduana
    /// </summary>
    /// <param name="objAduana"></param>
    public void fn_GuardarClienteAduana(Cliente objCliente)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarClienteAduana", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdAduana", SqlDbType.Int, objCliente.iIdAduana.ToString());
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objCliente.iIdCliente.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objCliente.iResultado = 1;
                    objCliente.sMensaje = "Aduana guardada con éxito";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objCliente.iResultado = 0;
                    objCliente.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objCliente.iResultado = 0;
                objCliente.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para guardar el cliente proveedor
    /// </summary>
    /// <param name="objAduana"></param>
    public void fn_GuardarClienteProveedor(Cliente objCliente)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarClienteProveedor", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdProveedor", SqlDbType.Int, objCliente.iIdProveedor.ToString());
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objCliente.iIdCliente.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objCliente.iResultado = 1;
                    objCliente.sMensaje = "Proveedor guardado con éxito";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objCliente.iResultado = 0;
                    objCliente.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objCliente.iResultado = 0;
                objCliente.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para quitar comitente
    /// </summary>
    /// <param name="objComitente"></param>
    public void fn_QuitarComitente(Cliente objCliente)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_QuitarClienteComitente", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdComitente", SqlDbType.Int, objCliente.iIdComitente.ToString());
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objCliente.iIdCliente.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objCliente.iResultado = 1;
                    objCliente.sMensaje = "Comitente eliminado con éxito";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objCliente.iResultado = 0;
                    objCliente.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objCliente.iResultado = 0;
                objCliente.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para quitar aduana
    /// </summary>
    /// <param name="objComitente"></param>
    public void fn_QuitarAduana(Cliente objCliente)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_QuitarClienteAduana", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdAduana", SqlDbType.Int, objCliente.iIdAduana.ToString());
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objCliente.iIdCliente.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objCliente.iResultado = 1;
                    objCliente.sMensaje = "Aduana eliminada con éxito";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objCliente.iResultado = 0;
                    objCliente.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objCliente.iResultado = 0;
                objCliente.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para quitar proveedor
    /// </summary>
    /// <param name="objComitente"></param>
    public void fn_QuitarProveedor(Cliente objCliente)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_QuitarClienteProveedor", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdProveedor", SqlDbType.Int, objCliente.iIdProveedor.ToString());
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objCliente.iIdCliente.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objCliente.iResultado = 1;
                    objCliente.sMensaje = "Proveedor eliminado con éxito";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objCliente.iResultado = 0;
                    objCliente.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objCliente.iResultado = 0;
                objCliente.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para validar que la cliente secundario
    /// </summary>
    /// <param name="objCliente"></param>
    public void fn_ValidarClienteSecundario(Cliente objCliente)
    {
        //verificamos si que quiere agregar el primario
        if (objCliente.iIdCliente == objCliente.iIdClienteSecundario)
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //sQuery
            string sQuery = "select count(*) from tCliente t_clp join tRelacionCliente t_rc" +
                            " on t_clp.idCliente = t_rc.idClientePri where t_clp.idCliente = " + objCliente.iIdCliente + " AND t_rc.idClienteSec = " + objCliente.iIdClienteSecundario;
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            //Se retorna el iResultado 
            objCliente.iResultado = int.Parse(sRes[1]);

            if (objCliente.iResultado != 0)
            {
                //Se retorna mensaje ya existe un cliente
                objCliente.sMensaje = "No es posible agregar al mismo cliente porque ya existe un cliente secundario.";

            }
            else
            {
                objCliente.sMensaje = "Agregando cliente.";
            }

            
        }
        else
        {
            //Se retorna el iResultado 
            objCliente.iResultado = int.Parse("0");
            //Se retorna mensaje 
            objCliente.sMensaje = "Agregando cliente.";
        }
    }

    /// <summary>
    /// Método para guardar cliente secundario
    /// </summary>
    /// <param name="objComitente"></param>
    public void fn_GuardarClienteSecundario(Cliente objCliente)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarClienteSecundario", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objCliente.iIdCliente.ToString());
                objConexion.agregarParametroSP("@iIdClienteSecundario", SqlDbType.Int, objCliente.iIdClienteSecundario.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");

                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objCliente.iResultado = 1;
                    objCliente.sMensaje = "Cliente secundario guardado con éxito.";
                    objCliente.iIdCiudad = int.Parse(sResOut[1]);
                }
                else
                {
                    //Se retorna el mensaje de error
                    objCliente.iResultado = 0;
                    objCliente.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objCliente.iResultado = 0;
                objCliente.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para quitar cliente secundario
    /// </summary>
    /// <param name="objComitente"></param>
    public void fn_QuitarClienteSecundario(Cliente objCliente)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_QuitarClienteSecundario", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objCliente.iIdCliente.ToString());
                objConexion.agregarParametroSP("@iIdClienteSecundario", SqlDbType.Int, objCliente.iIdClienteSecundario.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");

                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objCliente.iResultado = 1;
                    objCliente.sMensaje = "Cliente secundario eliminado con éxito.";
                    objCliente.iIdCiudad = int.Parse(sResOut[1]);
                }
                else
                {
                    //Se retorna el mensaje de error
                    objCliente.iResultado = 0;
                    objCliente.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objCliente.iResultado = 0;
                objCliente.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para quitar el cliente aduana servicio
    /// </summary>
    /// <param name="objAduana"></param>
    public void fn_GuardarClienteServicio(Cliente objCliente)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarClienteServicio", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdAduana", SqlDbType.Int, objCliente.iIdAduana.ToString());
                objConexion.agregarParametroSP("@iIdServicio", SqlDbType.Int, objCliente.iIdServicio.ToString());
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objCliente.iIdCliente.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");

                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objCliente.iResultado = 1;
                    objCliente.sMensaje = "Servicio guardado con éxito.";
                    objCliente.iIdServicio = int.Parse(sResOut[1]);
                }
                else
                {
                    //Se retorna el mensaje de error
                    objCliente.iResultado = 0;
                    objCliente.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objCliente.iResultado = 0;
                objCliente.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para quitar el cliente aduana servicios multiples
    /// </summary>
    /// <param name="objAduana"></param>
    public void fn_GuardarClienteConfiguracionServicio(Cliente objCliente)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarClienteServiciosMultiples", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdAduana", SqlDbType.Int, objCliente.iIdAduana.ToString());
                objConexion.agregarParametroSP("@iIdServicio", SqlDbType.Int, objCliente.iIdServicio.ToString());
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objCliente.iIdCliente.ToString());
                objConexion.agregarParametroSP("@sIdServicios", SqlDbType.VarChar, objCliente.sIdServicios);
                objConexion.agregarParametroSP("@iAccion", SqlDbType.Int, objCliente.iAccion.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");

                if (sResOut[0] == "1")
                {
                    //se verifica si esistia o si si se inserto
                    if (sResOut[1] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objCliente.iResultado = 1;
                        objCliente.sMensaje = "Configuración de Servicios guardados con éxito.";
                        objCliente.iIdServicio = int.Parse(sResOut[1]);
                    }
                    else if (sResOut[1] == "2")
                    {
                        //Se retorna el mensaje de éxito
                        objCliente.iResultado = 2;
                        objCliente.sMensaje = "Ya se encuentra registrado esa configuración de servicios.";
                        objCliente.iIdServicio = int.Parse(sResOut[1]);
                    }
                    else if (sResOut[1] == "3")
                    {
                        //Se retorna el mensaje de éxito
                        objCliente.iResultado = 1;
                        objCliente.sMensaje = "Configuración de servicios Eliminada con éxito.";
                        objCliente.iIdServicio = int.Parse(sResOut[1]);
                    }
                    else if (sResOut[1] == "4")
                    {
                        //Se retorna el mensaje de éxito
                        objCliente.iResultado = 1;
                        objCliente.sMensaje = "Configuración de servicios Editada con éxito.";
                        objCliente.iIdServicio = int.Parse(sResOut[1]);
                    }
                    else if (sResOut[1] == "5")
                    {
                        //Se retorna el mensaje de éxito
                        objCliente.iResultado = 2;
                        objCliente.sMensaje = "No es posible eliminar el servicio, por que se encuentra asiganada a otra Aduana.";
                        objCliente.iIdServicio = int.Parse(sResOut[1]);
                    }
                }
                else
                {
                    //Se retorna el mensaje de error
                    objCliente.iResultado = 0;
                    objCliente.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objCliente.iResultado = 0;
                objCliente.sMensaje = ex.Message;
            }
        }
    }


    /// <summary>
    /// Método para consultar las Ordenes de Compra
    /// </summary>
    /// <param name="objOrdenPagoCompra"></param>
    public List<Cliente> fn_ObtenerDatosServicio(Cliente objCliente)
    {
        //inicia lista
        List<Cliente> lstDatosServicio = new List<Cliente>();
        //agrega un objeto null en la primer posición 
        lstDatosServicio.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //arreglo de columnas a consultar
            string[] aColumnas = new string[] { "sNomServicio", "sIdServicios" };
            //variable squery
            string sQuery = " SELECT idServicio as sNomServicio, (SELECT STUFF ((SELECT  ',' + convert(varchar(max),tCSM1.idServicio) " +
                            " from cServicio cS1 inner join tConfiguracionServicioMultiple tCSM1 on cS1.idServicio = tCSM1.idServicio " +
                            " where idConfigServicio = tCS.idConfigServicio FOR xml path('')), 1, 1, '')) sIdServicios " +
                            " from tConfiguracionServicio AS tCS " +
                            " where idConfigServicio = " + objCliente.iIdServicio;
            //llena lista
            string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<Cliente>(sQuery, aColumnas, lstDatosServicio);
            //valida si la consulta se realiza correctamente
            if (sRespuesta == "1")
            {
                //asigna respuesta
                objCliente.iResultado = 1;
                objCliente.sMensaje = "Consultado correctamente";
                //agrega objeto a la lista 
                lstDatosServicio[0] = objCliente;
            }
            else
            {
                //asigna respuesta
                objCliente.iResultado = 0;
                objCliente.sMensaje = sRespuesta;
                //agrega objeto a la lista 
                lstDatosServicio[0] = objCliente;
            }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objCliente.iResultado = 0;
            objCliente.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lstDatosServicio[0] = objCliente;
        }
        return lstDatosServicio;
    }

    /// <summary>
    /// Método para asignar y desasignar el cliente aduana servicios multiples
    /// </summary>
    /// <param name="objCliente"></param>
    public void fn_AsignarServicio(Cliente objCliente)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_AsignarClienteServiciosMultiples", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdAduana", SqlDbType.Int, objCliente.iIdAduana.ToString());
                objConexion.agregarParametroSP("@iIdServicio", SqlDbType.Int, objCliente.iIdServicio.ToString());
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objCliente.iIdCliente.ToString());
                objConexion.agregarParametroSP("@iAsignado", SqlDbType.Int, objCliente.iAsignado.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");

                if (sResOut[0] == "1")
                {
                    //se verifica si esistia o si si se inserto
                    if (sResOut[1] == "1")
                    {

                        //Se retorna el mensaje de éxito
                        objCliente.iResultado = 1;
                        objCliente.sMensaje = "Servicio Asignado con éxito.";
                        objCliente.iIdServicio = int.Parse(sResOut[1]);
                    }
                    else
                    {
                        //Se retorna el mensaje de éxito
                        objCliente.iResultado = 2;
                        objCliente.sMensaje = "Asignación de Servicio Eliminada con éxito.";
                        objCliente.iIdServicio = int.Parse(sResOut[1]);
                    }
                }
                else
                {
                    //Se retorna el mensaje de error
                    objCliente.iResultado = 0;
                    objCliente.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objCliente.iResultado = 0;
                objCliente.sMensaje = ex.Message;
            }
        }
    }


    /// <summary>
    /// Método para guardar el cliente aduana servicio
    /// </summary>
    /// <param name="objAduana"></param>
    public void fn_QuitarServicio(Cliente objCliente)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_QuitarClienteServicio", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdAduana", SqlDbType.Int, objCliente.iIdAduana.ToString());
                objConexion.agregarParametroSP("@iIdServicio", SqlDbType.Int, objCliente.iIdServicio.ToString());
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objCliente.iIdCliente.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");

                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objCliente.iResultado = 1;
                    objCliente.sMensaje = "Servicio eliminado con éxito.";
                    objCliente.iIdServicio = int.Parse(sResOut[1]);
                }
                else
                {
                    //Se retorna el mensaje de error
                    objCliente.iResultado = 0;
                    objCliente.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objCliente.iResultado = 0;
                objCliente.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para obtener el cliente de la referencia
    /// </summary>
    /// <param name="objCliente"></param>
    /// <returns></returns>
    public void fn_ObtenerClienteReferencia(Cliente objCliente)
    {
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //inicia query de coconsulta
            string sQuery = "select tsub.idClienteOperativo" +
                            " from tReferencia tr" +
                            " join tSubReferencia tsub on tr.idReferencia = tsub.idReferencia" +
                            " where  tsub.idReferencia = " + objCliente.iIdReferencia + "  and tr.refAdministrativa = tsub.refAdministrativa";
            //3032
            //realiza consulta
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            //valida consulta correcta
            if (sRes[0] == "1")
            {
                //respuesta correcto
                objCliente.iResultado = 1;
                //mensaje correcto
                objCliente.sMensaje = "Consultado correctamente";
                //obtiene id cliente
                objCliente.iIdCliente = Convert.ToInt16(sRes[1].ToString());
            }
            else
            {
                //respuesta error
                objCliente.iResultado = 0;
                //Mensaje error
                objCliente.sMensaje = "Error al consultar cliente referencia: " + sRes[1].ToString();
            }

        }
        catch (Exception ex)
        {
            //respuesta error
            objCliente.iResultado = 0;
            //Mensaje error
            objCliente.sMensaje = "Excepción al consultar cliente referencia: " + ex.ToString();
        }
    }

    /// <summary>
    /// Método para obtener el cliente de la referencia
    /// </summary>
    /// <param name="objCliente"></param>
    /// <returns></returns>
    public void fn_ObtenerClienteReferenciaCalcularT(Cliente objCliente)
    {
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //inicia query de coconsulta
            string sQuery = "select tsub.idClienteOperativo" +
                            " from tReferencia tr" +
                            " join tSubReferencia tsub on tr.idReferencia = tsub.idReferencia " +
                            " where  tsub.idSubReferencia in (select idSubReferencia from tFolioTransitorioSubReferencia where idFolioTransitorio = " + objCliente.iIdFolioT + ") ";
            //3032
            //realiza consulta
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            //valida consulta correcta
            if (sRes[0] == "1")
            {
                //respuesta correcto
                objCliente.iResultado = 1;
                //mensaje correcto
                objCliente.sMensaje = "Consultado correctamente";
                //obtiene id cliente
                objCliente.iIdCliente = Convert.ToInt16(sRes[1].ToString());
            }
            else
            {
                //respuesta error
                objCliente.iResultado = 0;
                //Mensaje error
                objCliente.sMensaje = "Error al consultar cliente referencia: " + sRes[1].ToString();
            }

        }
        catch (Exception ex)
        {
            //respuesta error
            objCliente.iResultado = 0;
            //Mensaje error
            objCliente.sMensaje = "Excepción al consultar cliente referencia: " + ex.ToString();
        }
    }

    /// <summary>
    /// Método para obtener el cliente de la referencia
    /// </summary>
    /// <param name="objCliente"></param>
    /// <returns></returns>
    public void fn_ObtenerClienteSubReferencia(Cliente objCliente)
    {
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //inicia query de coconsulta
            string sQuery = "select tsub.idClienteOperativo" +
                            " from tReferencia tr" +
                            " join tSubReferencia tsub on tr.idReferencia = tsub.idReferencia" +
                            " where  tsub.idSubReferencia = " + objCliente.iIdReferencia + "  and tr.refAdministrativa = tsub.refAdministrativa";
            //3032
            //realiza consulta
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            //valida consulta correcta
            if (sRes[0] == "1")
            {
                //respuesta correcto
                objCliente.iResultado = 1;
                //mensaje correcto
                objCliente.sMensaje = "Consultado correctamente";
                //obtiene id cliente
                objCliente.iIdCliente = Convert.ToInt16(sRes[1].ToString());
            }
            else
            {
                //respuesta error
                objCliente.iResultado = 0;
                //Mensaje error
                objCliente.sMensaje = "Error al consultar cliente referencia: " + sRes[1].ToString();
            }

        }
        catch (Exception ex)
        {
            //respuesta error
            objCliente.iResultado = 0;
            //Mensaje error
            objCliente.sMensaje = "Excepción al consultar cliente referencia: " + ex.ToString();
        }
    }
    /// <summary>
    /// Metodo para enviar cliente a Nad Logistica
    /// </summary>
    /// <param name="objCliente"></param>
    public void fn_EnviarClienteGlobal(Cliente objCliente, string sClaveNG, int iIdAduanaLogistica, string sIdPlantaLogistica, Usuario objUsuario)
    {
        // se obtiene datos del cliente
        fn_ObtenerDatosCliente(objCliente);
        //instancia conexión
        Conexion objConexion = new Conexion();
        //arreglo de columnas a consultar para estado y pais
        string[] aColumnas = new string[] { "sEstado", "sPais" };
        //variable squery
        string sQuery = " select ce.cveEstado sEstado, ISNULL(cp.cvePais,' ') sPais  from tCliente tc inner join cEstado ce on tc.idEstado = ce.idEstado " +
                                         " inner join cPais cp on tc.idPais = cp.idPais " +
                                                 " WHERE tc.idCliente =  " + objCliente.iIdCliente;
        //llena lista
        objConexion.ejecutaRecuperaObjeto(sQuery, aColumnas, objCliente);
        // se obtiene nombre de planta
        string sPlanta = "";
        string[] sResPlanta;
        sQuery = "SELECT  nomPlanta FROM tPlanta where idPlanta = " + sIdPlantaLogistica;
        sResPlanta = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        sPlanta = sResPlanta[1];

        //  instancias clases del WS de ClienteGlobal
        ClienteGlobal.Service1Client oClienteGlobal = new ClienteGlobal.Service1Client();
        ClienteGlobal.CClienteSecundario oClienteSecundario = new ClienteGlobal.CClienteSecundario();


        //ClienteGlobal.CAduana oAduana = new ClienteGlobal.CAduana();
        // variable pasa password
        string sPass = "";
        //// se genera el password PARA aduanas
        //string sPass = fn_CreaHash("QRDWSCATALOGOADUANAS", "qrNA0901");
        //// se saca el idAduana
        //oAduana = oClienteGlobal.catalogoAduanas("AEROPUERTO", "QRDWS", sPass);
        // //captura datos de aduana
        //ClienteGlobal.CAduanas[] arrAduanas = oAduana.Datos;
        //ClienteGlobal.CAduanas oAduanaB = arrAduanas[0];
        //// se obtiene id de aduana
        //int IdAduana = oAduanaB.idaduana;
        // se genera el password para cliente
        sPass = fn_CreaHash("QRDWSALTACLIENTECONTABLE", "qrNA0901");

        //SE REALIZA VALIDACION PARA CLIENTE EXTRANGERO Y NACIONAL
        string srfcNADSI = "";
        string srfcubstring = objCliente.sRfc.Substring(0, 3);

        if (objCliente.sRfc == "XEXX010101000" || srfcubstring == "EXT")
        {//si el rfc es de un extrangero se envia el rfc homologado
            srfcNADSI = objCliente.sRFCNADSI;
            if (objCliente.sCiudad == "LAREDO                                            " || objCliente.sCiudad == "LAREDO TEXAS                                      ")
            {
                if(objCliente.sRFCGENERICO == "" || objCliente.sRFCGENERICO == null)
                {
                    objCliente.sRFCGENERICO = "XEXX010101000";
                }
                objCliente.sRfc = objCliente.sRFCGENERICO;
            }
        }



        // se ejecuta el metodo de alta cliente
        oClienteSecundario = oClienteGlobal.AltaClienteContable2(objCliente.iIdCliente.ToString(), objCliente.sRfc, iIdAduanaLogistica,
                                                            objCliente.sNomCliente, sPlanta, sClaveNG, "", objCliente.sCalle, objCliente.sNoExterior,
                                                            objCliente.sNoInterior, objCliente.sCodPostal, objCliente.sColonia, objCliente.sCiudad, objCliente.sPais, objCliente.sEstado, "QRDWS", sPass, objCliente.sCFDI, srfcNADSI);


        string sRes = oClienteSecundario.ResponseCode;
        // respuesta del WS -- 111 se realizo correctamente
        if (sRes == "111")
        {
            objCliente.iResultado = 1;
            // se guarda relacion del cliente con la aduana y planta en NADSI
            // checa que la planta no este vacia
            if (sIdPlantaLogistica == "")
            {
                sIdPlantaLogistica = "0";
            }
            //Se verifica existencia del SP
            sRes = objConexion.generarSP("pa_RelacionarClienteLogistica", 0);
            string[] sResOut = new string[2];
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@iIdAduanaLogistica", SqlDbType.Int, iIdAduanaLogistica.ToString());
                    objConexion.agregarParametroSP("@iIdPlanta", SqlDbType.Int, sIdPlantaLogistica);
                    objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objCliente.iIdCliente.ToString());
                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");

                    if (sResOut[0] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objCliente.iResultado = 1;
                        objCliente.sMensaje = "Cliente relacionado con éxito.";
                        //Se almacena el log del cliente
                        fn_LogEnvioCliente(objUsuario, objCliente, iIdAduanaLogistica, sIdPlantaLogistica, sClaveNG.ToString(), oClienteSecundario.ResponseMessage.ToString());

                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objCliente.iResultado = 0;
                        objCliente.sMensaje = "Cliente enviado a NAD Logistica, pero no se relacionó con la planta y aduana seleccionadas : " + sResOut[0];
                        fn_LogEnvioCliente(objUsuario, objCliente, iIdAduanaLogistica, sIdPlantaLogistica, sClaveNG.ToString(), oClienteSecundario.ResponseMessage.ToString() + " | " + objCliente.sMensaje);

                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objCliente.iResultado = 0;
                    objCliente.sMensaje = ex.Message;
                }
            }

        }
        else
        {
            objCliente.iResultado = 0;
            objCliente.sMensaje = oClienteSecundario.ResponseMessage;

            //Se almacena el log del cliente
            fn_LogEnvioCliente(objUsuario, objCliente, iIdAduanaLogistica, sIdPlantaLogistica, sClaveNG.ToString(), oClienteSecundario.ResponseMessage.ToString());

        }
    }
    /// <summary>
    /// metodo para generar password para NAD Logistica
    /// </summary>
    /// <param name="sCadena"></param>
    /// <param name="sLlave"></param>
    /// <returns></returns>
    public string fn_CreaHash(string sCadena, string sLlave)
    {
        //Se instancia Security y sEncoding
        System.Text.UTF8Encoding sEncoding = new System.Text.UTF8Encoding();
        //Se convierten valores a arreglo
        byte[] arrKey = sEncoding.GetBytes(sLlave);
        byte[] arrText = sEncoding.GetBytes(sCadena);
        // se encriptan los arreglos en sHMACSHA1
        System.Security.Cryptography.HMACSHA1 oHMACSHA1 = new System.Security.Cryptography.HMACSHA1(arrKey);
        byte[] arrHashCode = oHMACSHA1.ComputeHash(arrText);
        // se elimienan -
        string sHash = BitConverter.ToString(arrHashCode).Replace("-", "");
        // regresa respuesta
        return sHash.ToUpper();
    }

    /// <summary>
    /// Método para guardar el log de carga del cliente
    /// </summary>
    /// <param name="objUsuario"></param>
    /// <param name="objCliente"></param>
    /// <param name="iIdAduanaLogistica"></param>
    /// <param name="iIdPlantaLogistica"></param>
    /// <param name="sClaveNG"></param>
    /// <param name="dtFechaEnvio"></param>
    /// <param name="dtFechaRespuesta"></param>
    /// <param name="sRespuestaWS"></param>
    /// <returns>"1" correcto ó mensaje error</returns>
    public string fn_LogEnvioCliente(Usuario objUsuario, Cliente objCliente, int iIdAduanaLogistica, string sIdPlantaLogistica, string sClaveNG, string sRespuestaWS)
    {
        try
        {
            //Se instancia la clase conexion
            Conexion objConexion = new Conexion();
            //Inicia query
            string query = "insert into [tLogEnvioClienteNL](idUsuario,idCliente,idAduanaLogistica,idPlantaLogistica,claveNG,fechaEnvio,respuestaWs) " +
                "values(" + objUsuario.iIdUsuario + "," + objCliente.iIdCliente + "," + iIdAduanaLogistica + ",'" + sIdPlantaLogistica + "','" + sClaveNG + "',getdate(),'" + sRespuestaWS + "')";
            //Ejecuta query
            objConexion.ejecutarConsultaRegistroSimple(query);
            //retorna resultado
            return "1";
        }
        catch (Exception ex)
        {
            //Retorna error
            return ex.Message.ToString();
        }
    }

    //#region fn_EnvioClienteNL
    ///// <summary>
    ///// 
    ///// </summary>
    ///// <param name="objCliente"></param>
    //public bool fn_EnvioClienteNL(Cliente objCliente)
    //{
    //    //Se instancia la clase
    //    Usuario objUsuario=new Usuario();
    //    //Se instancia el servicio de referencia
    //    ClienteGlobal.Service1Client oClienteGlobal = new ClienteGlobal.Service1Client();
    //    ClienteGlobal.CClienteSecundario oClienteSecundario = new ClienteGlobal.CClienteSecundario();
    //    //Variable para almacenar la respuesta
    //    string sRes;
    //    //Variable para la cobtraseña
    //    string sPass;

    //    //Se asigna la contraseña
    //    sPass = fn_CreaHash("QRDWSALTACLIENTECONTABLE", "qrNA0901");
    //    //Fecha de envio
    //    DateTime dtFechaEnvio = DateTime.Now;
    //    //Se envian los datos a NL
    //    oClienteSecundario = oClienteGlobal.AltaClienteContable(objCliente.iIdCliente.ToString(),objCliente.sRfc,objCliente.iIdAduana,objCliente.sNomCliente,"",objCliente.sClaveCliente.ToString(), "QRDWS", sPass);

    //    //Se asigna la respuesta
    //    sRes = oClienteSecundario.ResponseCode;

    //    //Fecha de termino
    //    DateTime dtFechaRespuesta = DateTime.Now;
    //    //Se valida la respuesta
    //    if (sRes == "111")
    //    {
    //        fn_LogEnvioCliente(objUsuario, objCliente, 0, "", objCliente.sClaveCliente, dtFechaEnvio, oClienteSecundario.ResponseMessage.ToString());
    //        return true;
    //    }
    //    else
    //    {
    //        fn_LogEnvioCliente(objUsuario, objCliente, 0, "", objCliente.sClaveCliente, dtFechaEnvio, oClienteSecundario.ResponseMessage.ToString());
    //        return false;
    //    }

    //}
    //#endregion

    #region fn_GuardarConfiguracion
    /// <summary>
    /// Método que permite guardar la configuracion de clinetes de NT
    /// </summary>
    /// <param name="iIdClienteO"></param>
    /// <param name="iIdClienteC"></param>
    /// <param name="sSufijo"></param>
    /// <param name="iIdClienteSufijo"></param>
    /// <returns></returns>
    public Resultado fn_GuardarConfiguracion(int iIdClienteO, int iIdClienteC, string sSufijo, int iIdClienteSufijo)
    {
        //Se crea el resultado a devolver
        Resultado objResultado = new Resultado();
        //Se intancia la clase
        Conexion objConexion = new Conexion();
        //Se crea la variable de consulta
        string sQuery = "";
        string sQueryValidar = "";

        //Se valida si el alta no incluye sufijo
        if (iIdClienteSufijo == 0)
        {
            sQueryValidar = "select case when(count(1)>0)THEN '1' ELSE '0' end from tClienteContableRef " +
                            "where idClienteOperativo = " + iIdClienteO + " and idClienteContable = " + iIdClienteC + " and idInstancia = 1 and sufijo is null";
            sQuery = "insert into tClienteContableRef(idClienteOperativo,idClienteContable,idInstancia)" +
                        "values(" + iIdClienteO + ", " + iIdClienteC + ", (select idInstancia from cInstancia where nomInstancia = 'NT'))";
        }
        else
        {
            sQueryValidar = "select case when(count(1)>0)THEN '1' ELSE '0' end from tClienteContableRef " +
                            "where idClienteOperativo = " + iIdClienteO + " and idClienteContable = " + iIdClienteC + " and idInstancia = 1 " +
                            "and sufijo='" + sSufijo + "' and idClienteContableSufijo=" + iIdClienteSufijo;
            sQuery = "insert into tClienteContableRef(idClienteOperativo,idClienteContable,idInstancia,sufijo,idClienteContableSufijo)" +
                     "values(" + iIdClienteO + ", " + iIdClienteC + ", (select idInstancia from cInstancia where nomInstancia = 'NT'), '" + sSufijo + "', " + iIdClienteSufijo + ")";
        }
        //Se valida si la configuracion existe
        string[] sResOut = objConexion.ejecutarConsultaRegistroSimple(sQueryValidar);

        //Si ya existe la configuracion se regresa mensaje
        if (sResOut[1] == "1")
        {
            //Se asigna resultado de prueba
            objResultado.iResultado = 0;
            objResultado.sMensaje = "¡¡¡La configuración ya se encuentra guardada¡¡¡";
            return objResultado;
        }
        //Se ejecuta la consulta
        string sRes = objConexion.ejecutarComando(sQuery);
        //Se valida si se ejecuto correctamente
        if (sRes == "1")
        {
            //Se asigna resultado de prueba
            objResultado.iResultado = 1;
            objResultado.sMensaje = "Se ha registrado correctamente la configuración";
        }
        else
        {
            //Se asigna resultado de prueba
            objResultado.iResultado = 0;
            objResultado.sMensaje = "Ocurrió un error al guardar la configuración, favor de intentar nuevamente o comunicarse con el administrador";
        }

        //Se devuelve el objeto
        return objResultado;
    }
    #endregion

    /// <summary>
    /// Método para eliminar la configuracion del cliente en Base de Datos
    /// </summary>
    /// <param name="iIdConfiguracion"></param>
    /// <returns></returns>
    public Resultado fn_EliminarConfiguracion(int iIdConfiguracion)
    {
        //Se crea el objeto a devolver
        Resultado objResultado = new Resultado();
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        //Se crea la consulta
        string sQuery = "delete TOP(1) tClienteContableRef where idClienteContableRef=" + iIdConfiguracion;
        //Se ejecuta la consulta
        string sRes = objConexion.ejecutarComando(sQuery);
        //Se valida el resultado
        if (sRes == "1")
        {
            //Se asignan los datos
            objResultado.iResultado = 1;
            objResultado.sMensaje = "Se elimino la configuración correctamente";
        }
        else
        {
            //Se asignan los datos
            objResultado.iResultado = 0;
            objResultado.sMensaje = "No se pudo eliminar la configuración favor de intentar nuevamente o comunicarse con el administrador";
        }

        //Se devuelve el resultado
        return objResultado;
    }/// <summary>
    /// Método que registra la relación entre CLIENTE, USUARIO DE FACTURACION Y ADUANA
    /// </summary>
    /// <param name="objCliente"></param>
    /// <param name="iIdUsuario"></param>
    public void fn_AsignarUsuarioFac(Cliente objCliente,int iIdUsuario)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarClienteUsuarioFac", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@idUsuarioFac", SqlDbType.Int, objCliente.iIdUsuarioFac.ToString());
                objConexion.agregarParametroSP("@idCliente", SqlDbType.Int, objCliente.iIdCliente.ToString());
                objConexion.agregarParametroSP("@idAduana", SqlDbType.Int, objCliente.iIdAduana.ToString());
                objConexion.agregarParametroSP("@idUsuario", SqlDbType.Int, iIdUsuario.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");

                if (sResOut[0] == "1")
                {
                    if (sResOut[1] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objCliente.iResultado = 1;
                        objCliente.sMensaje = "Se registro con éxito.";
                    }else if (sResOut[1] == "2")
                    {
                        objCliente.iResultado = 2;
                        objCliente.sMensaje = "Ya existe el registro.";
                    }
                }
                else
                {
                    //Se retorna el mensaje de error
                    objCliente.iResultado = 0;
                    objCliente.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objCliente.iResultado = 0;
                objCliente.sMensaje = ex.Message;
            }
        }
    }
    /// <summary>
    /// Método  que actualiza el Usuario de facturacion de un Cliente
    /// </summary>
    /// <param name="objCliente"></param>
    /// <param name="iIdUsuario"></param>
    public void fn_ActualizarAsignarUsuarioFac(Cliente objCliente,int iIdUsuarioOLD, int iIdUsuario)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_ActualizarClienteUsuarioFac", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@idUsuarioFac", SqlDbType.Int, objCliente.iIdUsuarioFac.ToString());
                objConexion.agregarParametroSP("@idUsuarioFacOLD", SqlDbType.Int, iIdUsuarioOLD.ToString());
                objConexion.agregarParametroSP("@idCliente", SqlDbType.Int, objCliente.iIdCliente.ToString());
                objConexion.agregarParametroSP("@idUsuario", SqlDbType.Int, iIdUsuario.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");

                if (sResOut[0] == "1")
                {
                    if (sResOut[1] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objCliente.iResultado = 1;
                        objCliente.sMensaje = "Se registro con éxito.";
                    }
                    else if(sResOut[1] == "2"){
                        //Se retorna el mensaje de que existe el registro
                        objCliente.iResultado = 0;
                        objCliente.sMensaje = "El cliente ya está relacionado a este usuario.";
                    }
                }
                else
                {
                    //Se retorna el mensaje de error
                    objCliente.iResultado = 0;
                    objCliente.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objCliente.iResultado = 0;
                objCliente.sMensaje = ex.Message;
            }
        }
    }
    /// <summary>
    /// Método que Elimina el registro de la relación CLIENTE, USUARIO DE FACTURACION Y ADUANA
    /// </summary>
    /// <param name="objCliente"></param>
    /// <param name="idRegistro"></param>
    public void fn_EliminarAduanaUsuarioFac(Cliente objCliente,int idRegistro)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_EliminarAduanaUsuarioFac", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@idRegistro", SqlDbType.Int, idRegistro.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");

                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objCliente.iResultado = 1;
                    objCliente.sMensaje = "Se Elimino con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objCliente.iResultado = 0;
                    objCliente.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objCliente.iResultado = 0;
                objCliente.sMensaje = ex.Message;
            }
        }
    }
    /// <summary>
    /// Método para realizar la consulta si existe mas de un registro en la base de datos para 
    /// poder eliminar sn perder información, regresa un objeto Resultado con iResultado= 1 para eliminar
    /// </summary>
    /// <param name="idRegistro"></param>
    /// <returns></returns>
    public Resultado fn_ValidarEliminarAduanaUsuarioFac(int idRegistro)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        Resultado objResultado = new Resultado();
        try
        {

            //Se verifica existencia del SP
            //string sQuery = @"select count(tc.idCliente) from tClienteAduanaFacturacion tc 
            //                 where idCliente=(select tc2.idCliente from tClienteAduanaFacturacion tc2 where tc2.idClienteAduanaFacturacion='" + idRegistro + "');";
            string sQuery = @"select count(tc.idClienteUsuarioFacturacion) from tClienteUsuarioFacturacion tc 
                             where idCliente=(select tc2.idCliente from tClienteUsuarioFacturacion tc2 where tc2.idClienteUsuarioFacturacion='" + idRegistro + @"')
                             and idusuario=(select tc3.idusuario from tClienteUsuarioFacturacion tc3 where tc3.idClienteUsuarioFacturacion= '" + idRegistro + "')";
            string[] sRes = new string[2];
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (sRes[0] == "1")
            {
                int val = int.Parse(sRes[1].ToString());
                //Se valida si existe mas de 1 registro para poder proceder a eliminar registros
                if (val < 2)
                {   //regresa el valor de 0 para no permitir su eliminacion
                    objResultado.iResultado = 0;
                    objResultado.sMensaje = "No se puede eliminar, Debe agregar antes una nueva Aduana.";
                }
                else
                {
                    //regresa el valor de 1 para permitir su eliminacion
                    objResultado.iResultado = 1;
                    objResultado.sMensaje = "Se puede eliminar la Aduana.";
                }
            }
            else {
                objResultado.sMensaje = "Error al consultar si se puede eliminar.";
                objResultado.iResultado = 0;
            }
            return objResultado;
        }
        catch (Exception ex){
            objResultado.iResultado = 0;
            objResultado.sMensaje ="Error inesperado al consultar si se puede eliminar.";
            return objResultado;
        }
        
    }

    /// <summary>
    /// Método para enviar notificacion a Sistemas administrativos sobre un alta o ajuste de un cliente
    /// </summary>
    /// <param name="objClienteAnterior"></param>
    /// <param name="idCliente"></param>
    private void fn_EnviarNotificacionModificacionCliente(Cliente objClienteAnterior,int idCliente)
    {
        //Se instancia la clase
        Email objEmail = new Email("Alta-Modificación Cliente");
        try
        {
            //Se crea un nuevo objeto con el cambio del cliente
            Cliente objCliente = new Cliente();
            Reporte objReporte = new Reporte();
            //Se asigna el id y se obtienen los datos
            objCliente.iIdCliente = idCliente;
            objCliente.fn_ObtenerDatosCliente(objCliente);

            
            //Se inicializa la configuracion del correo
            objEmail.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.Normal);
            objEmail._AddTo("SistemasAdmitivos@nadglobal.com ");
            objEmail._AddCC("jesus.guerrero@nadglobal.com");

            //Se genera el excel
            string sRuta = objReporte.fn_ReporteLayoutCliente(objClienteAnterior, objCliente);
            //Se valida que se haya generado correctamente
            if (sRuta != "")
            {
                objEmail._AddAttachment(sRuta);
                objEmail._AddBody(objCliente.sModificaciones);
            }
            else
            {
                objEmail._AddBody("No se pudo generar el excel con modificación al cliente:"+objCliente.sRfc+" "+objCliente.sNomCliente);
            }
            objEmail.sendMail();
        }
        catch
        {
            //No debe afectar el proceso anterior
            objEmail.cerrarCorreo();
        }
    }

    
}

