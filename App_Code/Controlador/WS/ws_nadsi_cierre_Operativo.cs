using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Serialization;

/// <summary>
/// Descripción breve de ws_nadsi_cierre_Operativo
/// </summary>
[WebService(Namespace = "http://microsoft.com/webservices/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
// [System.Web.Script.Services.ScriptService]
public class ws_nadsi_cierre_Operativo : System.Web.Services.WebService {

    public ws_nadsi_cierre_Operativo () {}

    //Se declaran atributos de la clase
    public string sUsuario { get; set; }
    public string sContrasenia { get; set; }
    public string sInstancia { get; set; }
    public string sIdReferencia { get; set; }
    public string sNoReferenciaAdministrativa { get; set; }
    public string sNoReferenciaOperativa { get; set; }
    public string sAduana { get; set; }
    public int iPatente { get; set; }
    public int iPedimento { get; set; }

    //Se declaran atributos generales
    public int iResultado { get; set; }
    public string sMensaje { get; set; }
    public string sContenido { get; set; }
    public int iIdUsuario { get; set; }
    public int iIdWs { get; set; }
    Referencia objReferencia = new Referencia();

    #region fn_CierreOperativoReferencia
    /// <summary>
    /// WS para realizar el cierre operativo de la referencia
    /// </summary>
    /// <param name="sUsuario"></param>
    /// <param name="sContrasenia"></param>
    /// <param name="sIdReferencia"></param>
    /// <param name="sNoReferenciaAdministrativa"></param>
    /// <param name="sNoReferenciaOperativa"></param>
    /// <param name="sServiciosReferenciaArray"></param>
    /// <param name="sServiciosGuiasArray"></param>
    /// <returns></returns>
    [WebMethod]
    public WSReferencia fn_CierreOperativoReferencia(
        string sUsuario, string sContrasenia, string sIdReferencia, string sNoReferenciaAdministrativa, string sNoReferenciaOperativa, string sInstancia, string sAduana, int iPatente, int iPedimento)
    {
        //Se asignan los valores
        this.sUsuario = sUsuario;
        this.sContrasenia = sContrasenia;
        this.sIdReferencia = sIdReferencia;
        this.sNoReferenciaAdministrativa = sNoReferenciaAdministrativa;
        this.sNoReferenciaOperativa = sNoReferenciaOperativa;
        this.sInstancia = sInstancia;
        this.sAduana = sAduana;
        this.iPatente = iPatente;
        this.iPedimento = iPedimento;
        this.iIdWs = 1;

        //Se instancia clase errores
        WSReferencia objWSReferencia = new WSReferencia();
        //Se inicia la lista
        objWSReferencia.lsErrores = new List<string>();
        objWSReferencia.lsMensajeEstatus = new List<string>();
        try
        {
            //Método para validar usuario y contraseña
            if (fn_ValidarUsuarioContrasenia(objWSReferencia))
            {
                //Se validan los datos generales del servicio referencia
                if (fn_ValidarCamposReferencia(objWSReferencia))
                {
                    //Se actualiza el estatus de la referencia
                    fn_ActualizarEstatusReferencia(objWSReferencia);
                    //Se verifica que no haya ocurrido error en la actualizacion
                    if (objWSReferencia.iTotalErrores != 1)
                    {
                        //Se asigna mensaje
                        objWSReferencia.sMensaje += "\n Servicio web consumido con éxito";
                        //Se asigna a la lista de errores un mensaje de exito
                        objWSReferencia.lsErrores.Add("Referencia actualizada correctamente");
                    }
                    else
                    {
                        //Se asigna mensaje de error
                        objWSReferencia.lsErrores.Add(objWSReferencia.sMensaje);
                    }
                }
                else
                {
                    //Se valida si hay errores en las validaciones
                    if (objWSReferencia.lsErrores.Count() > 0)
                    {
                        //Se asigna mensaje
                        objWSReferencia.lsErrores.Insert(0, "Existen errores en las validaciones: ");
                    }
                }
                //Se asignan los datos al log
                fn_LogCierreOperativo(objWSReferencia);

            }
            else
            {
                //Se asigna mensaje de error en las credenciales
                objWSReferencia.sMensaje = "Error: contraseñas incorrectas";
            }
        }
        catch (Exception ex)
        {
            //Se captura error
            objWSReferencia.lsErrores.Add(ex.Message);
            //Se asigna el log
            fn_LogCierreOperativo(objWSReferencia);
        }
        //Se crea variable StringWriter
        StringWriter swWriter = new StringWriter();
        //Se crea variable XmlTextWriter
        XmlTextWriter xtwTextWriter = null;
        try
        {
            //Se crea el  XML
            XmlSerializer xsSerializer = new XmlSerializer(objWSReferencia.GetType());
            xtwTextWriter = new XmlTextWriter(swWriter);
            xsSerializer.Serialize(xtwTextWriter, objWSReferencia);
        }
        catch (Exception ex)
        {
            //Handle Exception Code
        }
        finally
        {
            //Se cierra el Writer
            swWriter.Close();
            if (xtwTextWriter != null)
            {
                xtwTextWriter.Close();
            }
        }
        //Se retorna string con XML
        return objWSReferencia;
    }
    #endregion

    #region fn_ValidarUsuarioContrasenia
    /// <sumary>
    /// Método para validar usuario y contraseña
    /// </sumary>
    /// <returns>Retorna true o false dependiendo si el usuario y la contraseña son correctos</returns>
    public bool fn_ValidarUsuarioContrasenia(WSReferencia objWsReferencia)
    {
        //Consula para obtener datos
        string sQuery = "SELECT usuario, contrasenia FROM tWebService WHERE idWebService=" + this.iIdWs;
        //Se crea objeto de lista
        List<string> lsCampos;
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se llena la lista 
        lsCampos = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
        if (lsCampos[0].Equals("1"))
        {
            if (lsCampos.Count > 1)
            {
                //Se obtienen y desencriptan usuario y contraseña
                Security secUsuario = new Security(lsCampos[1]);
                Security secContrasenia = new Security(lsCampos[2]);
                //Se valida que el usuario y la contraseña sean correctos
                if (this.sUsuario.Equals(secUsuario.DesEncriptar()) && this.sContrasenia.Equals(secContrasenia.DesEncriptar()))
                {
                    //Se retorna éxito
                    return true;
                }
                else
                {
                    //Se crea registro de error
                    objWsReferencia.lsErrores.Add("Usuario o contraseña incorrectos.");
                    //Se guarda historial errores
                    objReferencia.fn_GuardarHistorialReferencia("0", "","","", "", "", "", "", "", "", "", "", "", "", "", "", this.sInstancia, "1","", "Usuario o contraseña incorrectos.","","");
                    //Se retorna error
                    return false;
                }
            }
            else
            {
                //Se crea registro de error
                objWsReferencia.lsErrores.Add("Usuario o contraseña incorrectos.");
                //Se guarda historial errores
                objReferencia.fn_GuardarHistorialReferencia("0", "","","", "", "", "", "", "", "", "", "", "", "", "", "", this.sInstancia, "1","", "Usuario o contraseña incorrectos.","","");
                //Se retorna error
                return false;
            }
        }
        else
        {
            //Se crea registro de error
            objWsReferencia.lsErrores.Add("Usuario o contraseña incorrectos.");
            //Se guarda historial errores
            objReferencia.fn_GuardarHistorialReferencia("0", "","","", "", "", "", "", "", "", "", "", "", "", "", "", this.sInstancia, "1","", "Usuario o contraseña incorrectos.","","");
            //Se retorna error
            return false;
        }
    }
    #endregion

    #region fn_ValidarCamposReferencia
    /// <sumary>
    /// Método para validar datos de referencia
    /// </sumary>
    /// <returns>Retorna cadena con resultado de validación</returns>
    public bool fn_ValidarCamposReferencia(WSReferencia objWSReferencia)
    {
        //Contador de errores
        int iCont = 0;
        int iContEstatus = 0;

        //se crea instancia a clase conexion 
        Conexion objConexion = new Conexion();

        /********** Inicio expresiones regulares **********/
        //Expresión regular para validar números
        Regex regexNumeros = new Regex("/^[0-9]+$/");
        //Expresión regular para validar letras
        Regex regexLetras = new Regex("/^[0-9a-zA-Z-_/]+$/"); 
        
        /********** Fin expresiones regulares **********/



        /********** Inicio validar identificador de la referencia **********/
        //Se valida que el identificador de la referencia no este vacío
        if (this.sIdReferencia == null || this.sIdReferencia == "")
        {
            objWSReferencia.lsErrores.Add("El identificador de la referencia no puede estar vacío.");
            //Se incrementa contador
            iCont++;
        }
        //Se valida que el identificador de la referencia contenga sólo números
        else if (regexNumeros.IsMatch(this.sIdReferencia))
        {
            objWSReferencia.lsErrores.Add("El identificador de la referencia no acepta letras ni caracteres especiales.");
            //Se incrementa contador
            iCont++;
        }
        /********** Fin validar número de referencia administrativa **********/
        else
        {

            /********** Inicio validar Instancia **********/

            if (this.sInstancia == "")
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La instancia no puede estar vacía.");
                //Se incrementa contador
                iCont++;
            }
            else
            {
                //se valida que la instancia exista 
                string sQuerysInstancia = " select COUNT(idInstancia) from cInstancia where nomInstancia = '" + this.sInstancia + "'";

                string[] sResQuerysInstancia = objConexion.ejecutarConsultaRegistroSimple(sQuerysInstancia);


                if (sResQuerysInstancia[1] == "0")
                {
                    objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La instancia no existe en el catálogo actual.");

                    //Se incrementa contador
                    iCont++;
                }
                else
                {
                    //se consulta el id de instancia 
                    string sQuerysidInstancia = " select idInstancia from cInstancia where nomInstancia = '" + this.sInstancia + "'";

                    string[] sResQuerysidInstancia = objConexion.ejecutarConsultaRegistroSimple(sQuerysidInstancia);

                    //se valida que la instancia pertenezca a esa referencia 
                    string sQuerysRefInstancia = " select idInstancia from tReferenciaInstancia where idSubReferencia = " +
                                        " (select idSubReferencia from tSubReferencia where idRefLogistica = " + this.sIdReferencia + " and refAdministrativa = '" + this.sNoReferenciaAdministrativa + "' and refOperativa = '" + this.sNoReferenciaOperativa + "' " +
                                        " and idAduana = (select idAduana from cAduana where aduana = '" + this.sAduana + "') and " +
                                        " idPatente = (select idPatente from cPatente where patente = '" + this.iPatente + "') and " +
                                        " pedimento = '" + this.iPedimento + "')";

                    string[] sResQuerysInstanciaRef = objConexion.ejecutarConsultaRegistroSimple(sQuerysRefInstancia);

                    if (sResQuerysInstanciaRef[0] == "1")
                    {
                        if (sResQuerysInstanciaRef[1] != sResQuerysidInstancia[1])
                        {
                            objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La Instancia no corresponde con la referencia.");

                            //Se incrementa contador
                            iCont++;
                        }
                    }
                }
            }

            /********** Fin validar Instancia **********/


            /********** Inicio validar número de referencia administrativa **********/
            //Se valida que el número de referencia administrativa no este vacío
            if (this.sNoReferenciaAdministrativa == null || this.sNoReferenciaAdministrativa == "")
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia administrativa no puede estar vacío.");
                //Se incrementa contador
                iCont++;
            }//Se valida que el número de referencia administrativa contenga sólo números
            else if (regexLetras.IsMatch(this.sNoReferenciaAdministrativa))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia administrativa no acepta caracteres especiales.");
                //Se incrementa contador
                iCont++;
            }/********** Fin validar número de referencia administrativa **********/

            /********** Inicio validar número de referencia operativa **********/
            //Se valida que el número de referencia operativa no este vacío
            if (this.sNoReferenciaOperativa == null || this.sNoReferenciaOperativa == "")
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia operativa no puede estar vacío.");

                //Se incrementa contador
                iCont++;
            }//Se valida que el número de referencia operativa contenga sólo números
            else if (regexLetras.IsMatch(this.sNoReferenciaOperativa))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia operativa no acepta caracteres especiales.");
                //Se incrementa contador
                iCont++;
            }/********** Fin validar número de referencia administrativa **********/

            /********** Inicio validar Aduana **********/
            //Se valida que la Aduana no este vacía
            if (this.sAduana == null || this.sAduana == "")
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de Aduana no puede estar vacío.");

                //Se incrementa contador
                iCont++;
            }//Se valida que el número de referencia operativa contenga sólo números
            else if (regexNumeros.IsMatch(this.sAduana))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de Aduana no acepta caracteres especiales.");
                //Se incrementa contador
                iCont++;
            }
            
            //se valida que la aduana exista 
            string sQuerysAduana = "select count(idAduana) from cAduana where aduana = '"+ this.sAduana+"'";

            string[] sResQuerysAduana = objConexion.ejecutarConsultaRegistroSimple(sQuerysAduana);


            if (sResQuerysAduana[1] == "0" )
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de Aduana no existe en el catálogo actual.");

                //Se incrementa contador
                iCont++;
            }


            /********** Fin validar Aduana **********/

            /********** Inicio validar Patente **********/
            //Se valida que la Patente no este vacía
            if (this.iPatente == null || this.iPatente == 0)
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de Patente no puede estar vacío.");

                //Se incrementa contador
                iCont++;
            }//Se valida que el número de Patente contenga sólo números
            else if (regexNumeros.IsMatch(this.iPatente.ToString()))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de Patente no acepta caracteres especiales.");
                //Se incrementa contador
                iCont++;
            }

            //se valida que la patente exista 
            string sQueryiPatente = "select count(idPatente) from cPatente where patente = '" + this.iPatente+"'";

            string[] sResQueryiPatente = objConexion.ejecutarConsultaRegistroSimple(sQueryiPatente);


            if (sResQueryiPatente[1] == "0")
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de Patente no existe en el catálogo actual.");

                //Se incrementa contador
                iCont++;
            }
            /********** Fin validar Patente **********/

            /********** Inicio validar Pedimento **********/
            //Se valida que el Pedimento no este vacío
            if (this.iPedimento == null || this.iPedimento == 0)
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de Pedimento no puede estar vacío.");

                //Se incrementa contador
                iCont++;
            }//Se valida que el número de Pedimento contenga sólo números
            else if (regexNumeros.IsMatch(this.iPedimento.ToString()))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de Pedimento no acepta caracteres especiales.");
                //Se incrementa contador
                iCont++;
            }

            //se valida que el pedimento exista 
            string sQueryiPedimento = "select count(idPedimento) from tPedimento where pedimento = '" + this.iPedimento+"'";

            string[] sResQueryiPedimento = objConexion.ejecutarConsultaRegistroSimple(sQueryiPedimento);


            if (sResQueryiPedimento[1] == "0")
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de Pedimento no existe en el catálogo actual.");

                //Se incrementa contador
                iCont++;
            }
            /********** Fin validar Pedimento **********/

            if (!fn_ValidarRefLogisticaExiste(this.sIdReferencia, this.sNoReferenciaAdministrativa, this.sNoReferenciaOperativa, this.sAduana, this.iPatente, this.iPedimento))
            {
                objWSReferencia.lsErrores.Add("No existe una referencia que corresponda con la informacion ingresada. | idReferencia: " + this.sIdReferencia + " | sNoReferenciaAdministrativa: " + this.sNoReferenciaAdministrativa + " | sNoReferenciaOperativa: " + this.sNoReferenciaOperativa
                    + " | sAduana: " + this.sAduana + " | iPatente: " + this.iPatente + " | iPedimento: " + this.iPedimento);
                //Se incrementa contador
                iCont++;
            }
        }

        /********** Inicio validar estaus de referencia  **********/


        // Valida si exitió algún error en la validación
        if (iCont == 0)
        {

            string sQueryiEstatus = " select idEstatusReferencia from tSubReferencia where idRefLogistica = '" + this.sIdReferencia + "' and refAdministrativa = '" + this.sNoReferenciaAdministrativa + "' and refOperativa = '" + this.sNoReferenciaOperativa + "' " +
                                    " and idAduana = (select idAduana from cAduana where aduana = '" + this.sAduana + "') and " +
                                    " idPatente = (select idPatente from cPatente where patente = '" + this.iPatente + "') and " +
                                    " pedimento = '" + this.iPedimento+"'";

            string[] sResQueryiEstatus = objConexion.ejecutarConsultaRegistroSimple(sQueryiEstatus);


            if (sResQueryiEstatus[1] != "2" && sResQueryiEstatus[1] != "5" && sResQueryiEstatus[1] != "11")
            {
                string sQuerysEstatus = " select nomEstatusReferencia from cEstatusReferencia where idEstatusReferencia =" + sResQueryiEstatus[1];

                string[] sResQuerysEstatus = objConexion.ejecutarConsultaRegistroSimple(sQuerysEstatus);


                iContEstatus += 1;
                objWSReferencia.lsMensajeEstatus.Add(" No es posible cerrar la referencia " + this.sIdReferencia + " porque se encuentra en un estatus " + sResQuerysEstatus[1] + ".");
                objWSReferencia.lsErrores.Add(" No es posible cerrar la referencia " + this.sIdReferencia + " porque se encuentra en un estatus " + sResQuerysEstatus[1] + ".");
                
            }

        }

        /********** Fin validar eststus de referencia  **********/

        //Se retorna el resultado 
        if (iCont == 0 && iContEstatus == 0)
            return true;
        else
            objWSReferencia.iTotalRecibidas = 1;

            if (iCont != 0)
            {
                objWSReferencia.iTotalErrores = iCont;
            }
            if (iContEstatus != 0)
            {
                objWSReferencia.iTotalAdvertencia = iContEstatus;
            }
            return false;
    }
    #endregion

    #region fn_ValidarRefLogisticaExiste
    /// <summary>
    /// Método que valida que exista la refrencia verificando que corresponda la refAdministrativa y refOperativa
    /// </summary>
    /// <param name="sIdReferencia"></param>
    /// <param name="sNoReferenciaAdministrativa"></param>
    /// <param name="sNoReferenciaOperativa"></param>
    /// <returns></returns>
    public bool fn_ValidarRefLogisticaExiste(string sIdReferencia, string sNoReferenciaAdministrativa, string sNoReferenciaOperativa, string sAduana, int iPatente, int iPedimento)
    {
        //Se crea el query
        string sQuery = " select COUNT(*) from tSubReferencia where idRefLogistica = '" + sIdReferencia + "' and refAdministrativa = '" + sNoReferenciaAdministrativa + "' and refOperativa = '" + sNoReferenciaOperativa + "' " +
                        " and idAduana = (select idAduana from cAduana where aduana = '" + sAduana + "') and " +
                        " idPatente = (select idPatente from cPatente where patente = '" + iPatente + "') and " +
                        " pedimento = '" + iPedimento+"'";
        
        // Se instanacia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[1] == "1")
            return true;
        else
            return false;
    }
    #endregion

    #region fn_ActualizarEstatusReferencia
    /// <sumary>
    /// Método para actualizar estatus de referencia a ( Listo para tatificar)
    /// </sumary>
    public void fn_ActualizarEstatusReferencia(WSReferencia objWSReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_CierreOperativo", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                objConexion.agregarParametroSP("@sIdReferencia", SqlDbType.Int, this.sIdReferencia.ToString());
                objConexion.agregarParametroSP("@sNoReferenciaAdministrativa", SqlDbType.VarChar, this.sNoReferenciaAdministrativa.ToString());
                objConexion.agregarParametroSP("@sNoReferenciaOperativa", SqlDbType.VarChar, this.sNoReferenciaOperativa.ToString());
                objConexion.agregarParametroSP("@sInstancia", SqlDbType.VarChar, this.sInstancia.ToString());
                objConexion.agregarParametroSP("@sAduana", SqlDbType.VarChar, this.sAduana.ToString());
                objConexion.agregarParametroSP("@iPatente", SqlDbType.Int, this.iPatente.ToString());
                objConexion.agregarParametroSP("@iPedimento", SqlDbType.Int, this.iPedimento.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@sResOut");
                if (sResOut[0] == "1")
                {
                    //Se agrega exito en variable itotalcorrectas
                    objWSReferencia.iTotalCorrectas = 1;
                    objWSReferencia.iTotalRecibidas = 1;
                    objWSReferencia.iTotalActualizadas = 1;
                    //Se asigna mensaje de exito
                    objWSReferencia.sMensaje = "La Referencia se a enviado a Listo para tarificar";
                }
                else
                {
                    //Se agrega error en variable iTotalErrores
                    objWSReferencia.iTotalErrores = 1;
                    objWSReferencia.iTotalRecibidas = 1;
                    //Se asigna mensaje de error
                    objWSReferencia.sMensaje = "Ocurrio un error al actualizar la referencia";
                    //Se captura el error
                    objWSReferencia.lsErrores.Add(sResOut[0]);
                }
            }
            catch (Exception ex)
            {
                //Se agrega error en variable iTotalErrores
                objWSReferencia.iTotalErrores = 1;
                objWSReferencia.iTotalRecibidas = 1;
                //Se captura el error
                objWSReferencia.lsErrores.Add(ex.Message);
            }
        }
    }
    #endregion

    #region fn_LogCierreOperativo
    /// <sumary>
    /// Método para guardar el log del cierre operativo
    /// </sumary>
    public string fn_LogCierreOperativo(WSReferencia objWSReferencia)
    {
        try
        {
            //Variable para recuperar los errores de la lista
            string sLista = "";

            //Se recorre la lista de errores
            foreach (string oWSReferencia in objWSReferencia.lsErrores)
            {
                //Se asigna cada elemneto a la variable sLista
                sLista += oWSReferencia.ToString()+" | ";
            }

            //Se instancia la clase
            Conexion objConexion = new Conexion();

            //Se crea la query
            string sQuery = "insert into tLogCierreOperativoReferencia values('"+this.sIdReferencia.ToString()+"','"+this.sNoReferenciaAdministrativa.ToString()+"','"+this.sNoReferenciaOperativa+"','"+this.sInstancia.ToString()+"',"+
            "'"+this.sAduana.ToString()+"','"+this.iPatente.ToString()+"','"+this.iPedimento.ToString()+"',GETDATE(),'"+sLista+"')";
            
            //Se ejecuta la query
            objConexion.ejecutarComando(sQuery);
            return "1";
        }
        catch(Exception ex){
            return ex.ToString();
        }
    }
    #endregion
}
