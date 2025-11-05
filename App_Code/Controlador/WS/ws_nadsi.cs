using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Serialization;

/// <summary>
/// WS para consumir datos del sistema NAD Smart Invoice
/// </summary>
[WebService(Namespace = "http://microsoft.com/webservices/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
// [System.Web.Script.Services.ScriptService]
public class ws_nadsi : System.Web.Services.WebService
{

    public ws_nadsi() { }

    //Se declaran atributos de la clase
    public string sUsuario { get; set; }
    public string sContrasenia { get; set; }
    public string[] sReferenciaArray { get; set; }
    public string sIdReferencia { get; set; }
    public string sNoReferenciaAdministrativa { get; set; }
    public string sNoReferenciaOperativa { get; set; }
    public string sNoReferenciaAdministrativaMatriz { get; set; }
    public string sNoReferenciaOperativaMatriz { get; set; }
    public string sInstancia { get; set; }
    public string sAduana { get; set; }
    public string sPatente { get; set; }
    public string sPedimento { get; set; }
    public string sTipoOperacion { get; set; }
    public string sCvePedimento { get; set; }
    public string sTipoReferencia { get; set; }
    public string sIdOficina { get; set; }
    public string sRFCClientePrimario { get; set; }
    public string sIdPlantaClientePrimario { get; set; }
    public string sRFCClienteSecundario { get; set; }
    public string sIdPlantaClienteSecundario { get; set; }
    public string sMaterial { get; set; }
    public string sFechaAlta { get; set; }
    public string sPeso { get; set; }
    public string sDescripcion { get; set; }
    public string sObservaciones { get; set; }
    public string sEstatusReferencia { get; set; }
    public string sCodigoError { get; set; }
    public string sTipoMaterial { get; set; }
    public string sNombreEC { get; set; }

    //Contadores
    public int iCantidadTuplas { get; set; }
    public int iCantidadCorrectas { get; set; }
    public int iCantidadErroneas { get; set; }
    //Atributos para WS Servicio - Referencia
    public string[] sServiciosReferenciaArray { get; set; }
    public string[] sServiciosGuiasArray { get; set; }
    public string sCveSunServicio { get; set; }
    public string sEstatusServicio { get; set; }
    public string sMotivoServicio { get; set; }
    public int iIdLogCarga { get; set; }
    //Atributos para arr GuiasServicio
    public string sNoGuiaMaster { get; set; }
    public string sNoGuiaHouse { get; set; }
    //Atributos para mandar los servicios y guias como cadenas
    public string sServiciosReferencias { get; set; }
    public string sServiciosGuias { get; set; }
    public int iCont = 0;

    //Se declaran atributos generales
    public int iResultado { get; set; }
    public string sMensaje { get; set; }
    public string sContenido { get; set; }
    public int iIdUsuario { get; set; }
    public int iIdWs { get; set; }
    Referencia objReferencia = new Referencia();

    #region fn_ObtenerEncabezadoReferencias
    /// <sumary>
    /// WS para obtener encabezado de las referencias
    /// </sumary>
    /// <param name="sUsuario">Usuario para consumir WS</param>
    /// <param name="sContrasenia">Contraseña para consumir WS</param>
    /// <param name="sIdReferenciaArray">Identificador de la referencia</param>
    /// <param name="sInstancia">Instancia de la refefrencia</param>
    /// <returns>Retorna respuesta dependiendo si se ejecutó con éxito el procedimiento</returns>
    [WebMethod]
    public WSReferencia fn_ObtenerEncabezadoReferencias(string sUsuario, string sContrasenia, string[] sReferenciaArray, string sInstancia)
    {
        //Se asignan los valores
        this.sUsuario = sUsuario;
        this.sContrasenia = sContrasenia;
        this.sReferenciaArray = sReferenciaArray;
        this.sInstancia = sInstancia;
        this.iIdWs = 1;
        this.sCodigoError = "100";

        //Se adigna el valor a referencia matriz en nulo si no es de NL
        /**if (sInstancia != "NL") {
            this.sNoReferenciaAdministrativaMatriz = this.sNoReferenciaAdministrativa;
            this.sNoReferenciaOperativaMatriz = this.sNoReferenciaOperativa;
        }**/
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
                //Método para descomponer arreglo
                fn_DescomponerArray(objWSReferencia);
            }
            else
            {
                sCodigoError = "101";
            }
        }
        catch (Exception e)
        {
            string sError = "";
            if (e.ToString().Contains("time out"))
            {
                sError = "El tiempo de espera de conexión se ha sobrepasado, te sugerimos volver a enviar la referencia en un momento";
            }
            else
            {
                sError = "Ocurrio un error al intentar validar el usuario y los datos de la referencia, favor de comunicarse con el administrador";
            }
            string sArreglo = String.Join("|", sReferenciaArray);
            //Se captura error
            objWSReferencia.lsErrores.Add(sError);
            //Se guarda historial errores
            objReferencia.fn_GuardarHistorialReferencia("0", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", sInstancia, "1", "", e.Message + " | " + sArreglo, "","");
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
                    objReferencia.fn_GuardarHistorialReferencia("0", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", sInstancia, "1", "", "Usuario o contraseña incorrectos.", "","");
                    //Se retorna error
                    return false;
                }
            }
            else
            {
                //Se crea registro de error
                objWsReferencia.lsErrores.Add("Usuario o contraseña incorrectos.");
                //Se guarda historial errores
                objReferencia.fn_GuardarHistorialReferencia("0", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", sInstancia, "1", "", "Usuario o contraseña incorrectos.", "","");
                //Se retorna error
                return false;
            }
        }
        else
        {
            //Se crea registro de error
            objWsReferencia.lsErrores.Add("Usuario o contraseña incorrectos.");
            //Se guarda historial errores
            objReferencia.fn_GuardarHistorialReferencia("0", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", sInstancia, "1", "", "Usuario o contraseña incorrectos.", "","");
            //Se retorna error
            return false;
        }
    }
    #endregion

    #region fn_DescomponerArray
    /// <sumary>
    /// Método descomponer arreglo
    /// </sumary>
    public void fn_DescomponerArray(WSReferencia objWSReferencia)
    {
        //Se obtiene total de referencias
        objWSReferencia.iTotalRecibidas = sReferenciaArray.Length;
        //Función para crear registro cargo
        fn_GuardarRegistroCarga(objWSReferencia, 1);
        //Se valida la instancia
        if (fn_ValidaInstancia(objWSReferencia))
        {
            //Se recorre el arreglo para validar campos
            foreach (var arrReferencias in sReferenciaArray)
            {
                string[] sReferencias = arrReferencias.Split(',');
                //Se obtienen los campos
                this.sIdReferencia = sReferencias[0].Trim();
                this.sNoReferenciaAdministrativa = sReferencias[1].Trim();
                this.sNoReferenciaOperativa = sReferencias[2].Trim();
                this.sAduana = sReferencias[3].Trim();
                this.sPatente = sReferencias[4].Trim();
                this.sPedimento = sReferencias[5].Trim();
                this.sTipoOperacion = sReferencias[6].Trim();
                this.sTipoReferencia = sReferencias[7].Trim();
                this.sCvePedimento = sReferencias[8].Trim();
                this.sRFCClientePrimario = sReferencias[9].Trim();
                this.sIdPlantaClientePrimario = sReferencias[10].Trim();
                this.sRFCClienteSecundario = sReferencias[11].Trim();
                this.sIdPlantaClienteSecundario = sReferencias[12].Trim();
                this.sFechaAlta = sReferencias[13].Trim();
                this.sEstatusReferencia = sReferencias[14].Trim();
                //Se adigna el valor a referencia matriz en nulo si no es de NL
                if (this.sInstancia != "NL")
                {
                    this.sNoReferenciaAdministrativaMatriz = this.sNoReferenciaAdministrativa;
                    this.sNoReferenciaOperativaMatriz = this.sNoReferenciaOperativa;
                    this.sTipoMaterial = "";
                }
                //Se obtiene resultado de validador de datos
                fn_ValidarDatosEncabezadoReferencia(objWSReferencia);
            }
        }
        else
        {
            //Se obtiene total incorrectas
            objWSReferencia.iTotalErrores = objWSReferencia.iTotalRecibidas;
        }
        //Función para crear registro cargo
        fn_GuardarRegistroCarga(objWSReferencia, 2);
    }
    #endregion

    #region fn_GuardarRegistroCarga
    /// <sumary>
    /// Método para guardar registro de la carga
    /// </sumary>
    public void fn_GuardarRegistroCarga(WSReferencia objWSReferencia, int iType)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarRegistroCarga", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                if (iType == 1)
                {
                    objConexion.agregarParametroSP("@iIdLogCarga", SqlDbType.Int, "0");
                    objConexion.agregarParametroSP("@iCantidadTuplas", SqlDbType.Int, "0");
                    objConexion.agregarParametroSP("@iCantidadCorrectas", SqlDbType.Int, "0");
                    objConexion.agregarParametroSP("@iCantidadErrores", SqlDbType.Int, "0");
                }
                else
                {
                    objConexion.agregarParametroSP("@iIdLogCarga", SqlDbType.Int, this.iIdLogCarga.ToString());
                    objConexion.agregarParametroSP("@iCantidadTuplas", SqlDbType.Int, objWSReferencia.iTotalRecibidas.ToString());
                    objConexion.agregarParametroSP("@iCantidadCorrectas", SqlDbType.Int, objWSReferencia.iTotalCorrectas.ToString());
                    objConexion.agregarParametroSP("@iCantidadErrores", SqlDbType.Int, objWSReferencia.iTotalErrores.ToString());
                }
                objConexion.agregarParametroSP("@sInstancia", SqlDbType.VarChar, this.sInstancia);
                objConexion.agregarParametroSP("@iType", SqlDbType.Int, iType.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    //Se obtiene el id del log de carga
                    this.iIdLogCarga = int.Parse(sResOut[1]);
                }
                else
                {
                    //Se captura el error
                    objWSReferencia.lsErrores.Add(sResOut[0]);
                    //Se guarda historial errores
                    objReferencia.fn_GuardarHistorialReferencia(this.sIdReferencia, this.sNoReferenciaAdministrativaMatriz, this.sNoReferenciaOperativaMatriz, this.sNoReferenciaAdministrativa, this.sNoReferenciaOperativa,
                     this.sAduana, this.sPatente, this.sPedimento, this.sTipoOperacion, this.sTipoReferencia, this.sCvePedimento, this.sRFCClientePrimario,
                     this.sIdPlantaClientePrimario, this.sRFCClienteSecundario, this.sIdPlantaClienteSecundario, this.sFechaAlta, sInstancia, "1", this.sEstatusReferencia, sResOut[0], this.sTipoMaterial,""
                     );
                }
            }
            catch (Exception ex)
            {
                //Se captura el error
                objWSReferencia.lsErrores.Add(ex.Message);
                //Se guarda historial errores
                objReferencia.fn_GuardarHistorialReferencia(this.sIdReferencia, this.sNoReferenciaAdministrativaMatriz, this.sNoReferenciaOperativaMatriz, this.sNoReferenciaAdministrativa, this.sNoReferenciaOperativa,
                    this.sAduana, this.sPatente, this.sPedimento, this.sTipoOperacion, this.sTipoReferencia, this.sCvePedimento, this.sRFCClientePrimario,
                    this.sIdPlantaClientePrimario, this.sRFCClienteSecundario, this.sIdPlantaClienteSecundario, this.sFechaAlta, sInstancia, "1", this.sEstatusReferencia, ex.Message, this.sTipoMaterial,"");

            }
        }
    }
    #endregion

    #region fn_ValidaInstancia
    /// <sumary>
    /// Método para validar instancia de la referencia
    /// </sumary>
    /// <returns>Retorna cadena con resultado de validación</returns>
    public bool fn_ValidaInstancia(WSReferencia objWSReferencia)
    {
        //Se crea variable
        int iCont = 0;
        /********** Inicio expresiones regulares **********/
        //Expresión regular para validar letras
        Regex regexLetras = new Regex(@"^[a-zA-Z]+$");

        /********** Inicio validar instancia **********/
        //Se valida que la instancia no este vacia
        if (this.sInstancia == null || this.sInstancia == "")
        {
            objWSReferencia.lsErrores.Add("La instancia no puede estar vacía.");
            //Se guarda historial errores
            objReferencia.fn_GuardarHistorialReferencia(this.sIdReferencia, this.sNoReferenciaAdministrativaMatriz, this.sNoReferenciaOperativaMatriz, this.sNoReferenciaAdministrativa, this.sNoReferenciaOperativa,
                     this.sAduana, this.sPatente, this.sPedimento, this.sTipoOperacion, this.sTipoReferencia, this.sCvePedimento, this.sRFCClientePrimario,
                     this.sIdPlantaClientePrimario, this.sRFCClienteSecundario, this.sIdPlantaClienteSecundario, this.sFechaAlta, sInstancia, "1", this.sEstatusReferencia, "Id referencia: " + sIdReferencia + "La instancia no puede estar vacía.", this.sTipoMaterial,"");
            //Se incrementa contador
            iCont++;
            sCodigoError = "200";
        }
        //Se valida que el formato sea correcto 
        else if (!regexLetras.IsMatch(this.sInstancia))
        {
            //Se valida que la instancia contenga sólo números
            objWSReferencia.lsErrores.Add("La instancia no acepta números ni caracteres especiales.");
            //Se guarda historial errores
            objReferencia.fn_GuardarHistorialReferencia(this.sIdReferencia, this.sNoReferenciaAdministrativaMatriz, this.sNoReferenciaOperativaMatriz, this.sNoReferenciaAdministrativa, this.sNoReferenciaOperativa,
                     this.sAduana, this.sPatente, this.sPedimento, this.sTipoOperacion, this.sTipoReferencia, this.sCvePedimento, this.sRFCClientePrimario,
                     this.sIdPlantaClientePrimario, this.sRFCClienteSecundario, this.sIdPlantaClienteSecundario, this.sFechaAlta, sInstancia, "1", this.sEstatusReferencia, "La instancia (" + this.sInstancia + ") no acepta números ni caracteres especiales.", this.sTipoMaterial,"");
            //Se incrementa contador
            iCont++;
            sCodigoError = "200";
        }
        // Se valida que la instancia exista 
        else if (!fn_ExisteInstancia(this.sInstancia))
        {
            objWSReferencia.lsErrores.Add("La instancia no existe en el catálogo actual.");
            //Se guarda historial errores
            objReferencia.fn_GuardarHistorialReferencia(this.sIdReferencia, this.sNoReferenciaAdministrativaMatriz, this.sNoReferenciaOperativaMatriz, this.sNoReferenciaAdministrativa, this.sNoReferenciaOperativa,
                     this.sAduana, this.sPatente, this.sPedimento, this.sTipoOperacion, this.sTipoReferencia, this.sCvePedimento, this.sRFCClientePrimario,
                     this.sIdPlantaClientePrimario, this.sRFCClienteSecundario, this.sIdPlantaClienteSecundario, this.sFechaAlta, sInstancia, this.sEstatusReferencia, "1", "La instancia (" + this.sInstancia + ") no existe en el catálogo actual.", this.sTipoMaterial,"");

            //Se incrementa contador
            iCont++;
            sCodigoError = "200";
        }
        /********** Fin validar instancia **********/
        //Se retorna resultado
        if (iCont == 0)
            return true;
        else
            return false;
    }
    #endregion

    #region fn_ValidarDatosEncabezadoReferencia
    /// <sumary>
    /// Método para validar datos de la referencia
    /// </sumary>
    /// <returns>Retorna cadena con resultado de validación</returns>
    public void fn_ValidarDatosEncabezadoReferencia(WSReferencia objWSReferencia)
    {
        //Se crea variable
        int iCont = 0;
        //variable de estatus 
        int iEstatusCorrecto = 0;
        /********** Inicio expresiones regulares **********/
        //Expresión regular para validar números
        Regex regexNumeros = new Regex("^[0-9]+$");
        //Expresión regular para validar letras
        Regex regexLetras = new Regex(@"^[a-zA-Z0-9/-]+$");
        //Expresión regular para validar refAdministrativa
        Regex regexRefAdmin = new Regex(@"^[a-zA-Z0-9/]+$");
        //Expresión regular para validar refOperativa
        Regex regexRefOper = new Regex(@"^[\d\w\s/-]*$");
        //Expresión regular para validar RFCCLiente
        Regex regexRfcClient = new Regex(@"^[a-zA-Z0-9]+[&]?[a-zA-Z0-9]*$");
        /********** Fin expresiones regulares **********/

        /********** Inicio validar identificador de la referencia **********/
        //Se valida que el identificador de la referencia no este vacío
        if (this.sIdReferencia == null || this.sIdReferencia == "")
        {
            objWSReferencia.lsErrores.Add("El identificador de la referencia no puede estar vacío.");
            //Se incrementa contador
            iCont++;
            sCodigoError = "200";
        }
        //Se valida que el identificador de la referencia contenga sólo números
        else if (!regexNumeros.IsMatch(sIdReferencia))
        {
            objWSReferencia.lsErrores.Add("El identificador de la referencia no acepta letras ni caracteres especiales.");
            //Se incrementa contador
            iCont++;
            sCodigoError = "200";
        }/********** Fin validar número de referencia administrativa **********/
        else
        {
            /********** Inicio validar número de referencia administrativa **********/
            //Se valida que el número de referencia administrativa no este vacío
            if (this.sNoReferenciaAdministrativa == null || this.sNoReferenciaAdministrativa == "")
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia administrativa no puede estar vacío.");
                //Se incrementa contador
                iCont++;
                sCodigoError = "200";
            }//Se valida que el número de referencia administrativa TENGA MAXIMO 15 CARACTERES
            else if (this.sNoReferenciaAdministrativa.Length > 15)
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia administrativa no debe tener mas de 15 caracteres.");
                iCont++;
                sCodigoError = "200";
            }//Se valida que el número de referencia administrativa contenga sólo números
            else if (!regexRefAdmin.IsMatch(this.sNoReferenciaAdministrativa))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia administrativa no acepta caracteres especiales excepto /.");
                //Se incrementa contador
                iCont++;
                sCodigoError = "200";
            }
            /********** Fin validar número de referencia administrativa **********/


            /********** Inicio validar número de referencia operativa **********/
            //Se valida que el número de referencia operativa no este vacío 
            if (this.sNoReferenciaOperativa == null || this.sNoReferenciaOperativa == "")
            {
                //******************** En este caso se permite vacia, si decea lo contrario, descomentar las sig lineas *******************

                //objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia operativa no puede estar vacío.");
                ////Se incrementa contador
                //iCont++;

            }//Se valida que el número de referencia operativa contenga sólo números
            else if (!regexRefOper.IsMatch(this.sNoReferenciaOperativa))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia operativa no acepta caracteres especiales excepto _ - /.");
                //Se incrementa contador
                iCont++;
                sCodigoError = "200";
            }
            /********** Fin validar número de referencia operativa **********/


            /********** Inicio validar aduana **********/
            // Si sAduana viene vacia lo permite sin validar 
            if (this.sAduana == null || this.sAduana == "")
            {

            }
            // Se valida el formato de la aduana
            else if (this.sAduana.Length > 3 && this.sAduana.Length != 0)
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El formato de Aduana no es correcto, acepta mínimo 1 digito y máximo 3.");
                //Se incrementa contador
                iCont++;
                sCodigoError = "200";
            }
            else if (this.sAduana == "649")
            {
                // Cuando la aduana es correcta se verifica si es la aduna 649 - "Queretaro de consultoria"
                // se asigna a aduana 648 "Consultoria" para palicar las mismas reglas de negocio definidas por el equipo y asegurar que 
                this.sAduana = "648";
            }
            // Se valida que la aduana contenga sólo números
            else if (!regexNumeros.IsMatch(this.sAduana))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La clave de aduana no acepta letras ni caracteres especiales.");
                //Se incrementa contador
                iCont++;
                sCodigoError = "200";
            }
            // Se valida que la aduana exista
            else if (!fn_ExisteAduana(this.sAduana))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La aduana " + this.sAduana + " no existe en el catálogo actual.");
                //Se incrementa contador
                iCont++;
                sCodigoError = "200";
            }
            /********** Fin validar aduana **********/


            /********** Inicio validar patente **********/
            // Si sPatente viene vacio se permite
            if (this.sPatente == null || this.sPatente == "")
            {
                //objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La patente no puede ir vacía.");
                ////Se incrementa contador
                //iCont++;
            }
            //Se valida el formato de la patente
            else if (this.sPatente.Length != 4 && this.sPatente.Length != 0)
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La patente no tiene el formato correcto. Acepta 4 dígitos numéricos exactos.");
                //Se incrementa contador
                iCont++;
                sCodigoError = "200";
            }
            //Se valida que la patente contenga sólo números
            else if (!regexNumeros.IsMatch(this.sPatente))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de patente no acepta letras ni caracteres especiales.");
                //Se incrementa contador
                iCont++;
                sCodigoError = "200";
            }
            //Se valida que exista la patente
            else if (!fn_ExistePatente(this.sPatente))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La patente " + this.sPatente + " no existe en el catálogo actual.");
                //Se incrementa contador
                iCont++;
                sCodigoError = "200";
            }
            /********** Fin validar patente **********/


            /********** Inicio validar pedimento **********/
            //Se valida que el pedimento no sea vacío si viene de 
            if (this.sPedimento == "" || this.sPedimento == null)
            {
                //************En caso de requerir validar si el pedimento viene vacio descomentar las siguientes lineas***************************
                //Revisar tambien el la funcion fn_ObtenerTiporeferenciaAdmin

                //objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de pedimento no puede estar vacío.");
                ////Se incrementa contador
                //iCont++;
            }
            //Se valida el formato del número de pedimento
            else if (this.sPedimento.Length != 7 && this.sPedimento.Length != 0)
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de pedimento no tiene el formato correcto. Acepta 7 dígitos numéricos exactos.");
                //Se incrementa contador
                iCont++;
                sCodigoError = "200";
            }
            //Se valida que el número de pedimento contenga sólo números
            else if (!regexNumeros.IsMatch(this.sPedimento))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de pedimento no acepta letras ni caracteres especiales.");
                //Se incrementa contador
                iCont++;
                sCodigoError = "200";
            }
            /********** Fin validar pedimento **********/


            /********** Inicio validar tipo de operación **********/
            // Si el tipo de operación esta vacio, se permite
            if (this.sTipoOperacion == null || this.sTipoOperacion == "")
            {

            }
            // Se valida que corresponda a I o E
            else if (this.sTipoOperacion != "I" && this.sTipoOperacion != "E")
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El tipo de operación no tiene el formato correcto (Importación: I - Exportación: E).");
                //Se incrementa contador
                iCont++;
                sCodigoError = "200";
            }
            else if (!regexLetras.IsMatch(this.sTipoOperacion))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El tipo de operación no acepta caracteres especiales.");
                //Se incrementa contador
                iCont++;
                sCodigoError = "200";
            }
            /********** Fin validar tipo de operación **********/


            /********** Inicio validar tipo de referencia **********/
            // Si el tipo de referencia viene vacia, se permite
            if (this.sTipoReferencia == null || this.sTipoReferencia == "")
            {
                //Se valida si viene vacia la referencia y es de NL
                if (this.sInstancia == "NL")
                {
                    objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El tipo de referencia no debe de estar vacío");
                    //Se incrementa contador
                    iCont++;
                    sCodigoError = "200";
                }
            }
            else if (!regexNumeros.IsMatch(this.sTipoReferencia))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El tipo de referencia no acepta letras ni caracteres especiales.");
                //Se incrementa contador
                iCont++;
                sCodigoError = "200";
            }
            else if (!fn_ExisteTipoReferencia(this.sTipoReferencia))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El tipo de referencia no existe en el catálogo actual.");
                //Se incrementa contador
                iCont++;
                sCodigoError = "200";
            }
            /********** Fin validar tipo de referencia **********/


            /********** Inicio validar clave de pedimento **********/
            // Si cvePedimento viene vacia, se permite
            if (this.sCvePedimento == null || this.sCvePedimento == "")
            {

            }
            //Se valida que la clave de pedimento no tenga caracteres especiales
            else if (!regexLetras.IsMatch(this.sCvePedimento))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La clave del pedimento no acepta caracteres especiales.");
                //Se incrementa contador
                iCont++;
                sCodigoError = "200";
            }
            else if (!fn_ExisteCvePedimento(this.sCvePedimento))
            {
                if (this.sCvePedimento == "0")
                {
                    objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La clave del pedimento no debe ser 0.");
                }
                else
                {
                    objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La clave del pedimento no existe en el catálogo actual.");
                }
                //Se incrementa contador
                iCont++;
                sCodigoError = "200";
            }
            /********** Fin validar clave de pedimento **********/

            //se pone la instancia en mayusculas
            this.sInstancia = this.sInstancia.ToUpper();


            /********** Inicio validar el cliente primario **********/
            if (this.sRFCClientePrimario == "" || this.sRFCClientePrimario == null)
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El RFC cliente primario no debe estar vacío.");
                //Se incrementa contador
                iCont++;
                sCodigoError = "200";
            }
            else if (this.sRFCClientePrimario.Length < 12 || this.sRFCClientePrimario.Length > 14)
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El RFC cliente primario no tiene la longitud correcta.");
                //Se incrementa contador
                iCont++;
                sCodigoError = "200";
            }
            else if (!regexRfcClient.IsMatch(this.sRFCClientePrimario))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El RFC cliente primario no acepta caracteres especiales ni espacios, excepto &");
                //Se incrementa contador
                iCont++;
                sCodigoError = "200";
            }
            /********** Fin validar el cliente primario **********/

            /********************INICIO VALIDAR REFERENCIA*******************************/

            string[] sValorRefAdministrativa = new string[2];
            string[] sValorRefOperativa = new string[2];

            //Realiza validacion de referencia administrativa y se asigna la respuesta y el valor 
            sValorRefAdministrativa = fn_ValidarExisteAdministrativa(this.sNoReferenciaAdministrativa);

            //Realiza validacion de referencia operativa y se asigna la respuesta y el valor 
            sValorRefOperativa = fn_ValidarExisteOperativa(this.sNoReferenciaOperativa);

            //Valida si existe la referencia administrativa
            if (sValorRefAdministrativa[0] == "1")
            {
                //Valida si existe la referencia operativa
                if (sValorRefOperativa[0] == "1")
                {
                    //Valida que ambos datos esten relacionados para la actualizacion
                    if (!fn_ValidarExisteReferencia(this.sNoReferenciaAdministrativa, this.sNoReferenciaOperativa))
                    {
                        //Este error aparece cuando los datos de la refAdministrativa y Operativa son diferentes a los enviados anteriormente
                        objWSReferencia.lsErrores.Add("No se puede actualizar la referencia porque los datos enviados no coinciden con los almacenados anteriormente");
                        //Se incrementa el contador
                        iCont++;
                    }
                    //Permite actualizar
                }
                else
                {
                    objWSReferencia.lsErrores.Add("La referencia Administrativa " + this.sNoReferenciaAdministrativa + " ya se encuentra asignada a la referencia operativa " + sValorRefAdministrativa[1] + " | ");
                    //Se incrementa el contador
                    iCont++;
                    if (sCodigoError != "200") sCodigoError = "301";
                }
            }
            else
            {
                //Valida si existe la referencia operativa y que las referencias no sean de NT
                if (sValorRefOperativa[0] == "1" && this.sInstancia != "NT")
                {
                    objWSReferencia.lsErrores.Add("La referencia Operativa " + this.sNoReferenciaOperativa + " ya se encuentra asignada a la referencia administrativa " + sValorRefOperativa[1] + " | ");
                    //Se incrementa el contador
                    iCont++;
                    if (sCodigoError != "200") sCodigoError = "302";
                }
                //Si no esta registrada significa que es nueva la referencia 
            }
            /********************FIN VALIDAR REFERENCIA*******************************/


            /********** INICIO validar cliente insercion**********/
            //Se verifica si el RFC del cliente primario y secundario son diferentes
            if (this.sRFCClientePrimario.ToString() != this.sRFCClienteSecundario.ToString())
            {
                //VALIDACION TEMPORAL A CLIENTE KUMHO y rerencias Prov MAZDA
                //Se vallida si el rfc es diferente de EXTR920901TS4 y que no es referencia de kumho
                if (this.sRFCClientePrimario != "EXTR920901TS4" && !this.sNoReferenciaOperativa.Contains("-KTK-") && !this.sNoReferenciaOperativa.Contains("NL8-MTM-"))
                {
                    //Se verifica si existe el cliente primario
                    if (!fn_ExisteRFCClientePrimario(this.sRFCClientePrimario.ToString()))
                    {
                        ////Se verifica si estan mandando el RFCHomologado de 13 Caracteres
                        //if (this.sRFCClientePrimario.Length > 12)
                        //{
                        //    //Se corta la cadena para obtener el rfc normal
                        //    string sRfc = this.sRFCClientePrimario.Substring(1);
                        //    //Se manda llamar emetodo y se pasan los parametros
                        //    //fn_GuardarNuevoCLiente(sRfc, this.sRFCClientePrimario, 1, 1);
                        //}
                        //else
                        //{
                        //    //Se concatena una 'C' para formar el rfcHomologado
                        //    string sRfcHomologado = 'C' + this.sRFCClientePrimario;
                        //    //Se manda llamar emetodo y se pasan los parametros
                        //    //fn_GuardarNuevoCLiente(this.sRFCClientePrimario, sRfcHomologado, 1, 1);
                        //}
                        objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El RFC cliente primario no existe.");
                        //Se incrementa contador
                        iCont++;
                        sCodigoError = "200";
                    }
                    //Se verifica si existe el cliente secundario
                    if (!fn_ExisteRFCClienteSecundario(this.sRFCClienteSecundario))
                    {
                        ////Se verifica si estan mandando el RFCHomologado de 13 Caracteres
                        //if (this.sRFCClienteSecundario.Length > 12)
                        //{
                        //    //Se corta la cadena para obtener el rfc normal
                        //    string sRfc = this.sRFCClienteSecundario.Substring(1);
                        //    //Se manda llamar emetodo y se pasan los parametros
                        //    //fn_GuardarNuevoCLiente(sRfc, this.sRFCClienteSecundario, 1, 2);
                        //}
                        //else
                        //{
                        //    //Se concatena una 'C' para formar el rfcHomologado
                        //    string sRfcHomologado = 'C' + this.sRFCClienteSecundario;
                        //    //Se manda llamar emetodo y se pasan los parametros
                        //    //fn_GuardarNuevoCLiente(this.sRFCClienteSecundario, sRfcHomologado, 1, 2);
                        //}
                        objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El RFC cliente secundario no existe.");
                        //Se incrementa contador
                        iCont++;
                        sCodigoError = "200";
                    }
                }
            }
            else
            {
                //VALIDACION TEMPORAL A CLIENTE KUMHO
                //Se vallida si el rfc es diferente de EXTR920901TS4 y que no es referencia de kumho
                if (this.sRFCClientePrimario != "EXTR920901TS4" && !this.sNoReferenciaOperativa.Contains("-KTK-") && !this.sNoReferenciaOperativa.Contains("NL8-MTM-"))
                {
                    //En caso de ser iguales solo se inserta el cliente primario
                    //Se verifica si existe el cliente primario
                    if (!fn_ExisteRFCClientePrimario(this.sRFCClientePrimario))
                    {

                        ////Se verifica si estan mandando el RFCHomologado de 13 Caracteres
                        //if (this.sRFCClientePrimario.Length > 12)
                        //{
                        //    //Se corta la cadena para obtener el rfc normal
                        //    string sRfc = this.sRFCClientePrimario.Substring(1);
                        //    //Se manda llamar emetodo y se pasan los parametros
                        //    fn_GuardarNuevoCLiente(sRfc, this.sRFCClientePrimario, 1, 1);
                        //}
                        //else
                        //{
                        //    //Se concatena una 'C' para formar el rfcHomologado
                        //    string sRfcHomologado = 'C' + this.sRFCClientePrimario;
                        //    //Se manda llamar emetodo y se pasan los parametros
                        //    fn_GuardarNuevoCLiente(this.sRFCClientePrimario, sRfcHomologado, 1, 1);
                        //}
                        objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El RFC cliente primario no existe.");
                        //Se incrementa contador
                        iCont++;
                        sCodigoError = "200";
                    }
                }
            }
            /********** INICIO validar cliente insercion**********/

            /**Se remplaza el simbolos de pipe | por coma en la planta********/
            this.sIdPlantaClientePrimario = this.sIdPlantaClientePrimario.Replace("|", ",");
            //this.sIdPlantaClienteSecundario = this.sIdPlantaClienteSecundario.Replace("|", ",");
            this.sIdPlantaClientePrimario = this.sIdPlantaClientePrimario.Replace("–", "-");
            //this.sIdPlantaClienteSecundario = this.sIdPlantaClienteSecundario.Replace("–", "-");

            //Expresión regular para validar planta
            Regex regexIPlanta = new Regex(@"^[a-zA-Z0-9À-ÿ) (-.,&/]+$");
            int iInstancia = 0;//nombre planta 


            /********** Inicio validar planta cliente primario **********/
            // Si la planta vine vacia, se permite
            if (this.sIdPlantaClientePrimario == "" || this.sIdPlantaClientePrimario == null)
            {

            }
            //Se valida que la planta tenga el formato correcto
            else if (!regexIPlanta.IsMatch(this.sIdPlantaClientePrimario))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". Error en el formato de la planta del cliente primario");
                //Se incrementa contador
                iCont++;
            }

            //VALIDACION TEMPORAL A CLIENTE KUMHO y prov MAZDA
            //Se vallida si el rfc es diferente de EXTR920901TS4 y que no es referencia de kumho
            if (this.sRFCClientePrimario != "EXTR920901TS4" && !this.sNoReferenciaOperativa.Contains("-KTK-") && !this.sNoReferenciaOperativa.Contains("NL8-MTM-"))
            {
                //Se valida que no venga vacia la planta
                if (this.sIdPlantaClientePrimario != "" && fn_ExisteRFCClientePrimario(this.sRFCClientePrimario))
                {
                    //Se verifica que exista la planta del cliente
                    string[] sValidarPlanta = fn_ExistePlantaCliente(this.sIdPlantaClientePrimario, this.sRFCClientePrimario, iInstancia);
                    //Se verifica que se realizo correctamente la validacion
                    if (sValidarPlanta[0] != "1")
                    {
                        //Se verifica si es un error especifico
                        if (sValidarPlanta[1] != "")
                        {
                            //Se asigna el error
                            objWSReferencia.lsErrores.Add(sValidarPlanta[1] + " | ");
                        }
                        //Se incrementa contador
                        iCont++;
                    }
                    //Se valida que la planta pertenezca al cliente 
                    if (!fn_ValidarPlantaClientePrimario(this.sIdPlantaClientePrimario, this.sRFCClientePrimario, iInstancia) && sIdPlantaClientePrimario != "")
                    {
                        if (!fn_RelacionarPlantaCliente(this.sIdPlantaClientePrimario, this.sRFCClientePrimario, iInstancia))
                        {
                            objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La planta no pertenece al cliente primario.");
                            //Se incrementa contador
                            iCont++;
                        }
                    }
                }
            }
            /********** Fin validar planta cliente primario **********/



            /********** Inicio validar el cliente secundario **********/
            //Se valida que no venga vacio
            if (this.sRFCClienteSecundario == "" || this.sRFCClienteSecundario == null)
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El RFC cliente secuandario no debe estar vacío.");
                //Se incrementa contador
                iCont++;
            }
            //Se valida que tenga la longitud correcta
            else if (this.sRFCClienteSecundario.Length < 12 || this.sRFCClienteSecundario.Length > 14)
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El RFC cliente secundario no tiene la longitud correcta.");
                //Se incrementa contador
                iCont++;
            }
            //Se valida que no tenga caracteres especiales
            else if (!regexRfcClient.IsMatch(this.sRFCClienteSecundario))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El RFC cliente secundario no acepta caracteres especiales ni espacios, excepto &.");
                //Se incrementa contador
                iCont++;
            }
            /********** Fin validar el cliente secundario **********/



            /********** Inicio validar planta cliente secundario **********/
            // Si la planta del cliente secundario viene vacia, se permite
            if (this.sIdPlantaClienteSecundario == "" || this.sIdPlantaClienteSecundario == null)
            {

            }
            //Se valida que solo tenga números y letras
            else if (!regexIPlanta.IsMatch(this.sIdPlantaClienteSecundario))
            {
                //objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". Error en el formato de la planta del cliente secundario");
                ////Se incrementa contador
                //iCont++;
            }

            //VALIDACION TEMPORAL A CLIENTE KUMHO
            //Se vallida si el rfc es diferente de EXTR920901TS4 y que no es referencia de kumho
            if (this.sRFCClienteSecundario != "EXTR920901TS4" && !this.sNoReferenciaOperativa.Contains("-KTK-") && !this.sNoReferenciaOperativa.Contains("NL8-MTM-"))
            {
                //Se valida que no este vacia la planta
                if (this.sIdPlantaClienteSecundario != "" && fn_ExisteRFCClienteSecundario(this.sRFCClienteSecundario))
                {
                    //Se valida si la planta existe
                    string[] sValidar = fn_ExistePlantaCliente(this.sIdPlantaClientePrimario, this.sRFCClientePrimario, iInstancia);
                    //Se verifica si se ejecuto correctamnete la validacion del cliente con la planta
                    if (sValidar[0] != "1")
                    {
                        //Se verifica si contiene un error especifico
                        if (sValidar[1] != "")
                        {
                            //Se asigna el error especifico
                            objWSReferencia.lsErrores.Add(sValidar[1] + " | ");
                        }
                        //Se incrementa contador
                        iCont++;
                    }
                    //Se valida que pertenesca al cliente secundario
                    if (!fn_ValidarPlantaClienteSecundario(this.sIdPlantaClienteSecundario, this.sRFCClienteSecundario, iInstancia) && sIdPlantaClienteSecundario != "")
                    {
                        if (!fn_RelacionarPlantaCliente(this.sIdPlantaClienteSecundario, this.sRFCClienteSecundario, iInstancia))
                        {
                            objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La planta no pertenece al cliente secundario.");
                            //Se incrementa contador
                            iCont++;
                        }
                    }
                }
            }
            /********** Fin validar planta cliente secundario **********/



            /********** Inicio validar fecha alta **********/
            if (!fn_isDate(this.sFechaAlta))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La fecha alta no tiene el formato correcto.");
                //Se incrementa contador
                iCont++;
                //VALIDA QUE NO EXISTA UN ERROR CON CÓDIGO 300, SI ES ASÍ NO ASIGNA NADA POR QUE TIENE MÁS IMPORTANCIA EL 30O
                if (sCodigoError != "301" || sCodigoError != "302") sCodigoError = "200";
            }/********** Fin validar fecha alta **********/


        }

        /*********************Validar estatus de la referencia*******************/
        this.sEstatusReferencia = this.sEstatusReferencia.Trim();
        //Validar Estatus de la referencia
        if (this.sEstatusReferencia != "1" && this.sEstatusReferencia != "0")
        {
            objWSReferencia.lsErrores.Add("El estatus de la referencia debe de ser 1 para Activo o 0 para Cancelada.");
            //Se incrementa el contador
            iCont++;
            if (sCodigoError != "301" || sCodigoError != "302") sCodigoError = "200";
        }
        else if (!fn_ValidarEstatusReferencia(this.sNoReferenciaAdministrativa, this.sNoReferenciaOperativa, this.sIdReferencia, this.sAduana, this.sPatente, this.sPedimento) && this.sEstatusReferencia != "1")
        {
            objWSReferencia.lsErrores.Add("La referencia aún no se encuentra registrada y no puede contener un estatus 0 de Cancelada");
            //Se incrementa el contador
            iCont++;
            if (sCodigoError != "301" || sCodigoError != "302") sCodigoError = "200";
        }
        else if (this.sEstatusReferencia == "0")
        {
            // Si la Referencia se va a cancelar, se valida que no tenga Gastos para poder cancelarla.
            Resultado oResultado = fn_ValidarCancelaReferencia(this.sNoReferenciaOperativa);
            if (oResultado.iResultado == 0)
            {
                objWSReferencia.lsErrores.Add(oResultado.sMensaje);
                //Se incrementa el contador
                iCont++;
            }
        }
        /*********************FIN Validar estatus de la referencia*******************/

        /****Se valida que la subreferencia este en estatus Abierta, Abierta por cancelación o Abierta por gastos de terceros para poder actualizarla****/
        if (iCont == 0)
        {
            //Se crea el query
            string sQuery = "select idEstatusReferencia from tsubreferencia where refAdministrativa = '" + sNoReferenciaAdministrativa + "' and refOperativa = '" + sNoReferenciaOperativa + "'";
            //Se instancia la clase conexión
            Conexion obj_conexion = new Conexion();
            //Se ejecuta el método
            string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);


            //Se retorna el resultado
            if (sRes[1] != "")
            {
                //Se retorna el resultado
                if (sRes[1] != "2" && sRes[1] != "5" && sRes[1] != "11")
                {
                    //Se crea el query
                    string sQuery2 = " select nomEstatusReferencia from cEstatusReferencia where idEstatusReferencia = " + sRes[1];

                    //Se ejecuta el método
                    string[] sRes2 = obj_conexion.ejecutarConsultaRegistroSimple(sQuery2);

                    objWSReferencia.lsMensajeEstatus.Add("Id referencia: " + this.sIdReferencia + ". La referencia se encuentra en un estatus " + sRes2[1] + ", y no es posible actualizar.");
                    //Se incrementa contador
                    iEstatusCorrecto++;
                }
            }

        }
        /********** Fin validar estatus **********/


        //Se valida el total de errores
        if (iCont == 0 && iEstatusCorrecto == 0)
        {
            //Método para guardar referencias
            fn_GuardarEncabezadoReferencia(objWSReferencia);
            if (sInstancia == "NT") objWSReferencia.sMensaje = sCodigoError;
        }
        else
        {

            if (iCont != 0)
            {
                objWSReferencia.iTotalErrores++;
                //Se guarda historial errores
                objReferencia.fn_GuardarHistorialReferencia(this.sIdReferencia, this.sNoReferenciaAdministrativaMatriz, this.sNoReferenciaOperativaMatriz, this.sNoReferenciaAdministrativa, this.sNoReferenciaOperativa,
                      this.sAduana, this.sPatente, this.sPedimento, this.sTipoOperacion, this.sTipoReferencia, this.sCvePedimento, this.sRFCClientePrimario,
                      this.sIdPlantaClientePrimario, this.sRFCClienteSecundario, this.sIdPlantaClienteSecundario, this.sFechaAlta, sInstancia, "1", this.sEstatusReferencia, sCodigoError + ": " + String.Join("|", objWSReferencia.lsErrores.ToArray()), this.sTipoMaterial,"");
                if (sInstancia == "NT")
                {
                    objWSReferencia.sMensaje = sCodigoError == "200" ? sCodigoError + ": " + String.Join("|", objWSReferencia.lsErrores.ToArray()) : sCodigoError;
                }

            }
            if (iEstatusCorrecto != 0) { objWSReferencia.iTotalAdvertencia++; }
        }
        //Se reinicia a 0
        iCont = 0;
        iEstatusCorrecto = 0;
    }
    #endregion

    #region fn_GuardarEncabezadoReferencia
    /// <summary>
    /// Método para guardar referencia
    /// </summary>
    /// <returns>Retorna respuesta dependiendo si se ejecutó con éxito el procedimiento</returns>
    public void fn_GuardarEncabezadoReferencia(WSReferencia objWsReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarEncabezadoReferencia", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdReferencia", SqlDbType.Int, int.Parse(this.sIdReferencia).ToString());
                objConexion.agregarParametroSP("@sNoReferenciaAdministrativaMatriz", SqlDbType.VarChar, this.sNoReferenciaAdministrativaMatriz);
                objConexion.agregarParametroSP("@sNoReferenciaOperativaMatriz", SqlDbType.VarChar, this.sNoReferenciaOperativaMatriz);
                objConexion.agregarParametroSP("@sNoReferenciaAdministrativa", SqlDbType.VarChar, this.sNoReferenciaAdministrativa);
                objConexion.agregarParametroSP("@sNoReferenciaOperativa", SqlDbType.VarChar, this.sNoReferenciaOperativa);
                objConexion.agregarParametroSP("@sAduana", SqlDbType.VarChar, this.sAduana);
                objConexion.agregarParametroSP("@sPatente", SqlDbType.VarChar, this.sPatente);
                objConexion.agregarParametroSP("@sPedimento", SqlDbType.VarChar, this.sPedimento);
                objConexion.agregarParametroSP("@sTipoOperacion", SqlDbType.VarChar, this.sTipoOperacion);
                objConexion.agregarParametroSP("@sTipoReferencia", SqlDbType.VarChar, this.sTipoReferencia);
                objConexion.agregarParametroSP("@sCvePedimento", SqlDbType.VarChar, this.sCvePedimento);
                objConexion.agregarParametroSP("@sRFCClientePrimario", SqlDbType.VarChar, this.sRFCClientePrimario);
                objConexion.agregarParametroSP("@sIdPlantaClientePrimario", SqlDbType.VarChar, this.sIdPlantaClientePrimario);
                objConexion.agregarParametroSP("@sRFCClienteSecundario", SqlDbType.VarChar, this.sRFCClienteSecundario);
                objConexion.agregarParametroSP("@sIdPlantaClienteSecundario", SqlDbType.VarChar, this.sIdPlantaClienteSecundario);
                objConexion.agregarParametroSP("@sFechaAlta", SqlDbType.DateTime, this.sFechaAlta);
                objConexion.agregarParametroSP("@iIdLogCarga", SqlDbType.VarChar, this.iIdLogCarga.ToString());
                objConexion.agregarParametroSP("@sEstatusReferencia", SqlDbType.VarChar, this.sEstatusReferencia.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] != "1")
                {
                    //Se retorna el mensaje de error
                    objWsReferencia.lsErrores.Add("Id referencia: " + sIdReferencia + ". Error al integrar la referencia en BD. Mensaje: " + sResOut[0]);
                    //Se guarda historial errores
                    objReferencia.fn_GuardarHistorialReferencia(this.sIdReferencia, this.sNoReferenciaAdministrativaMatriz, this.sNoReferenciaOperativaMatriz, this.sNoReferenciaAdministrativa, this.sNoReferenciaOperativa,
                    this.sAduana, this.sPatente, this.sPedimento, this.sTipoOperacion, this.sTipoReferencia, this.sCvePedimento, this.sRFCClientePrimario,
                    this.sIdPlantaClientePrimario, this.sRFCClienteSecundario, this.sIdPlantaClienteSecundario, this.sFechaAlta, sInstancia, "1", this.sEstatusReferencia, "Id referencia: " + sIdReferencia + ". Error al integrar la referencia en BD. Mensaje: " + sResOut[0], this.sTipoMaterial,"");
                    //Se incrementa contador erroneas
                    objWsReferencia.iTotalErrores++;
                    if (sCodigoError != "301" || sCodigoError != "302" || sCodigoError != "200") sCodigoError = "400";
                }
                else
                {
                    if (sResOut[1] == "1")
                        //Se incrementa cantidad actualizadas
                        objWsReferencia.iTotalActualizadas++;
                    //Se incrementa cantidad correctas
                    objWsReferencia.iTotalCorrectas++;
                    //Se guarda historial errores                   
                    objReferencia.fn_GuardarHistorialReferencia(this.sIdReferencia, this.sNoReferenciaAdministrativaMatriz, this.sNoReferenciaOperativaMatriz, this.sNoReferenciaAdministrativa, this.sNoReferenciaOperativa,
                    this.sAduana, this.sPatente, this.sPedimento, this.sTipoOperacion, this.sTipoReferencia, this.sCvePedimento, this.sRFCClientePrimario,
                    this.sIdPlantaClientePrimario, this.sRFCClienteSecundario, this.sIdPlantaClienteSecundario, this.sFechaAlta, sInstancia, "2", this.sEstatusReferencia, "Referencia agregada correctamente.", this.sTipoMaterial,"");
                    // Se verifica existencia del pedimento en SAII
                    // se instancia clase pedimento
                    Pedimento objPedimento = new Pedimento();
                    // Se pasa el objeto de detalle PCC para obtener la referencia
                    objPedimento.fn_ValidarInfoPedimento(this.sNoReferenciaAdministrativa, this.sNoReferenciaOperativa);

                }
            }
            catch (Exception ex)
            {
                //Variable de error
                string sError;
                // Se valida si existio un error
                if (ex.ToString().Contains("time out"))
                {
                    sError = " El tiempo de espera de conexión se ha sobrepasado, te sugerimos volver a enviar la referencia en un momento";
                }
                else
                {
                    sError = " Ocurrió un error inesperado al guardar la referencia, favor de comunicarse con el administrador";
                }
                //Se captura el error
                objWsReferencia.lsErrores.Add(sError);
                if (sCodigoError != "301" || sCodigoError != "302" || sCodigoError != "200") sCodigoError = "400";
                //Se guarda historial errores
                objReferencia.fn_GuardarHistorialReferencia(this.sIdReferencia, this.sNoReferenciaAdministrativaMatriz, this.sNoReferenciaOperativaMatriz, this.sNoReferenciaAdministrativa, this.sNoReferenciaOperativa,
                    this.sAduana, this.sPatente, this.sPedimento, this.sTipoOperacion, this.sTipoReferencia, this.sCvePedimento, this.sRFCClientePrimario,
                    this.sIdPlantaClientePrimario, this.sRFCClienteSecundario, this.sIdPlantaClienteSecundario, this.sFechaAlta, sInstancia, "1", this.sEstatusReferencia, ex.Message, this.sTipoMaterial,"");
            }
        }
    }
    #endregion

    #region fn_isDate
    ///<sumary>
    ///Método para validar si es fecha string
    ///</sumary>
    ///<param name="fecha"></param>
    public static Boolean fn_isDate(String fecha)
    {
        try
        {
            DateTime.Parse(fecha);
            return true;
        }
        catch
        {
            return false;
        }
    }
    #endregion

    #region fn_ExistePatente
    ///<sumary>
    ///Método para validar si existe la patente
    ///</sumary>
    ///<param name="sPatente"></param>
    public static Boolean fn_ExistePatente(string sPatente)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM cPatente cp WHERE cp.patente=" + sPatente;
        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el resultado
        if (sRes[1] == "0")
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    #endregion

    #region fn_ExisteAduana
    ///<sumary>
    ///Método para validar si existe la aduana
    ///</sumary>
    ///<param name="sAduana"></param>
    public static Boolean fn_ExisteAduana(string sAduana)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM cAduana ca WHERE ca.aduana=" + sAduana;
        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el resultado
        if (sRes[1] == "0")
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    #endregion

    #region fn_ExisteCvePedimento
    ///<sumary>
    ///Método para validar si existe la clave de pedimento
    ///</sumary>
    ///<param name="sCvePedimento"></param>
    public static Boolean fn_ExisteCvePedimento(string sCvePedimento)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM cClavesPedimento cc WHERE cc.cve = '" + sCvePedimento + "'";
        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el resultado
        if (sRes[1] == "0")
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    #endregion

    #region fn_ExisteTipoReferencia
    ///<sumary>
    ///Método para validar si existe el tipo de referencia
    ///</sumary>
    ///<param name="sTipoReferencia"></param>
    public static Boolean fn_ExisteTipoReferencia(string sTipoReferencia)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM cTipoReferencia ct WHERE ct.idTipoReferencia=" + sTipoReferencia;
        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el resultado
        if (sRes[1] == "0")
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    #endregion

    #region fn_ExisteRFCClientePrimario
    ///<sumary>
    ///Método para validar si existe el cliente primario
    ///</sumary>
    ///<param name="sClientePrimario"></param>
    public static Boolean fn_ExisteRFCClientePrimario(string sRFCClientePrimario)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM tCliente tc WHERE tc.rfcHomologado='" + sRFCClientePrimario.Trim() + "' OR tc.rfc='" + sRFCClientePrimario.Trim() + "'";

        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método        
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el resultado
        if (sRes[1] == "0")
        {
            return false;
        }
        else
        {
            return true;
        }
        //Ultimo cambio efectuado 02/03/2020    
    }
    #endregion

    #region fn_ExisteRFCClienteSecundario
    ///<sumary>
    ///Método para validar si existe el cliente secundario
    ///</sumary>
    ///<param name="sClienteSecundario"></param>
    public static Boolean fn_ExisteRFCClienteSecundario(string sRFCClienteSecundario)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM tCliente tc WHERE tc.rfcHomologado='" + sRFCClienteSecundario.Trim() + "' OR tc.rfc='" + sRFCClienteSecundario.Trim() + "'";
        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el resultado
        if (sRes[1] == "0")
        {
            return false;
        }
        else
        {
            return true;
        }
        //Ultimo cambio efectuado 02/03/2020        
    }
    #endregion

    #region fn_ExistePlantaClientePrimario
    /// <summary>
    /// Método para validar si existe la relacion entre la planta y el cliente
    /// </summary>
    /// <param name="sIdPlantaClientePrimario"></param>
    /// <param name="sRFCClientePrimario"></param>
    /// <param name="iInstancia"></param>
    /// <returns></returns>
    public static string[] fn_ExistePlantaCliente(string sIdPlantaClientePrimario, string sRFCClientePrimario, int iInstancia)
    {
        string[] result = new string[2];
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_ValidarPlantaCliente", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@sRFCClientePrimario", SqlDbType.VarChar, sRFCClientePrimario);
                objConexion.agregarParametroSP("@sIdPlantaClientePrimario", SqlDbType.VarChar, sIdPlantaClientePrimario);
                objConexion.agregarParametroSP("@iInstancia", SqlDbType.Int, iInstancia.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] != "1")
                {
                    //Se retorna el mensaje de error
                    result[0] = "0";
                    result[1] = sResOut[0];
                }
                else
                {
                    result[0] = "1";
                    result[1] = "1";
                }
            }
            catch (Exception ex)
            {
                result[0] = "0";
                result[1] = "Ocurrió un error al intentar validar la planta con el cliente";
            }
        }
        return result;
    }
    #endregion

    #region fn_ExistePlantaClienteSecundario
    ///<sumary>
    ///Método para validar si existe la planta
    ///</sumary>
    ///<param name="sPlanta"></param>
    public static Boolean fn_ExistePlantaClienteSecundario(string sPlanta, int iInstancia)
    {

        //Se crea el query
        string sQuery = "";
        if (iInstancia == 1)
        { //idPlanta
            sQuery = "SELECT COUNT(*) FROM tPlanta tp WHERE tp.nomPlanta= '" + sPlanta + "'";
        }
        else
        { //nombre planta
            sQuery = "SELECT COUNT(*) FROM tPlanta tp WHERE tp.nomPlanta= '" + sPlanta + "'";
        }


        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el resultado
        if (sRes[1] == "0")
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    #endregion

    #region fn_ExisteInstancia
    ///<sumary>
    ///Método para validar si existe la instancia
    ///</sumary>
    ///<param name="sInstancia"></param>
    public static Boolean fn_ExisteInstancia(string sInstancia)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM cInstancia ci WHERE ci.nomInstancia='" + sInstancia + "'";
        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el resultado
        if (sRes[1] == "0")
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    #endregion

    #region fn_ValidarPlantaClientePrimario
    ///<sumary>
    ///Método para validar que la planta pertenezca al cliente primario
    ///</sumary>
    ///<param name="sPlanta"></param>
    ///<param name="sClientePrimario"></param>
    public static Boolean fn_ValidarPlantaClientePrimario(string sPlanta, string sClientePrimario, int iInstancia)
    {
        //Se crea el query
        string sQuery = "";
        if (iInstancia == 1)
        { //idPlanta
            sQuery = "SELECT COUNT(*) FROM tClientePlanta tcp WHERE tcp.idCliente=(SELECT tc.idCliente FROM tCliente tc WHERE (tc.rfcHomologado='" + sClientePrimario + "' or tc.rfc ='" + sClientePrimario + "') AND tc.idEstatus=1) and tcp.idPlanta=(SELECT top 1 tp.idPlanta FROM tPlanta tp WHERE tp.nomPlanta='" + sPlanta + "')";
        }
        else
        { //nombre planta
            sQuery = "SELECT COUNT(*) FROM tClientePlanta tcp WHERE tcp.idCliente=(SELECT tc.idCliente FROM tCliente tc WHERE (tc.rfcHomologado='" + sClientePrimario + "' or tc.rfc ='" + sClientePrimario + "') AND tc.idEstatus=1) and tcp.idPlanta=(SELECT top 1 tp.idPlanta FROM tPlanta tp WHERE tp.nomPlanta='" + sPlanta + "')";
        }

        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el resultado
        if (sRes[1] == "0")
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    #endregion

    #region fn_RelacionarPlantaCliente
    /// <summary>
    /// Funcion para relacionar planta con cliente primario
    /// </summary>
    public static bool fn_RelacionarPlantaCliente(string sPlanta, string sCliente, int iInstancia)
    {
        bool bRes = false;
        //Se crea el query
        string sQuery = "";
        if (iInstancia == 1)
        { //idPlanta
            sQuery = "INSERT INTO tClientePlanta (idCliente,idPlanta) VALUES ((SELECT tc.idCliente FROM tCliente tc WHERE tc.rfcHomologado='" + sCliente + "' or tc.rfc ='" + sCliente + "' and idEstatus=1), (SELECT top 1 tp.idPlanta FROM tPlanta tp WHERE tp.nomPlanta='" + sPlanta + "'))";
        }
        else
        { //nombre planta
            sQuery = "INSERT INTO tClientePlanta (idCliente,idPlanta) VALUES ((SELECT tc.idCliente FROM tCliente tc WHERE tc.rfcHomologado='" + sCliente + "' or tc.rfc ='" + sCliente + "' and idEstatus=1), (SELECT top 1 tp.idPlanta FROM tPlanta tp WHERE tp.nomPlanta='" + sPlanta + "'))";
        }
        //Se instanacia la clase Coenxón
        Conexion objConexion = new Conexion();
        //Se ejecuta la sentencia sql
        string sRes = objConexion.ejecutarComando(sQuery);
        if (sRes == "1")
        {
            bRes = true;
        }
        return bRes;
    }
    #endregion 

    #region fn_ValidarPlantaClienteSecundario
    ///<sumary>
    ///Método para validar que la planta pertenezca al cliente primario
    ///</sumary>
    ///<param name="sPlanta"></param>
    ///<param name="sClienteSecundario"></param>
    public static Boolean fn_ValidarPlantaClienteSecundario(string sPlanta, string sClienteSecundario, int iInstancia)
    {
        //Se crea el query
        string sQuery = "";
        if (iInstancia == 1)
        { //idPlanta
            sQuery = "SELECT COUNT(*) FROM tClientePlanta tcp WHERE tcp.idCliente=(SELECT tc.idCliente FROM tCliente tc WHERE tc.rfcHomologado='" + sClienteSecundario + "' OR tc.rfc='" + sClienteSecundario + "' and idEstatus='1') and tcp.idPlanta=(SELECT top 1 tp.idPlanta FROM tPlanta tp WHERE tp.nomPlanta='" + sPlanta + "')";
        }
        else
        { //nombre planta
            sQuery = "SELECT COUNT(*) FROM tClientePlanta tcp WHERE tcp.idCliente=(SELECT tc.idCliente FROM tCliente tc WHERE tc.rfcHomologado='" + sClienteSecundario + "' OR tc.rfc='" + sClienteSecundario + "' and idEstatus='1') and tcp.idPlanta=(SELECT top 1 tp.idPlanta FROM tPlanta tp WHERE tp.nomPlanta='" + sPlanta + "')";
        }

        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el resultado
        if (sRes[1] == "0")
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    #endregion
    #region fn_ValidarExisteAdministrativa
    /// <summary>
    /// 
    /// </summary>
    /// <param name="sRefAdministrativa"></param>
    /// <returns></returns>
    public string[] fn_ValidarExisteAdministrativa(string sRefAdministrativa)
    {
        //Variable a retornar
        string[] sResultado = new string[2];
        //Se crea el query
        string sQuery = "select COUNT(*) from tSubReferencia where refAdministrativa='" + sRefAdministrativa + "'";
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[1] == "1")
        {
            //Se asigna un 1 para TRUE
            sResultado[0] = "1";
            //Se crea el query
            sQuery = "select refOperativa from tSubReferencia where refAdministrativa='" + sRefAdministrativa + "'";
            //Se ejecuta el método
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

            //Se asigna el valor devuelto
            sResultado[1] = sRes[1];
        }
        else
        {
            sResultado[0] = "0";
            sResultado[1] = "0";
        }
        return sResultado;
    }
    #endregion

    #region fn_ValidarExisteOperativa
    /// <summary>
    /// 
    /// </summary>
    /// <param name="sRefOperativa"></param>
    /// <returns></returns>
    public string[] fn_ValidarExisteOperativa(string sRefOperativa)
    {
        //Variable a retornar
        string[] sResultado = new string[2];
        //Se crea el query
        string sQuery = "select COUNT(*) from tSubReferencia where refOperativa='" + sRefOperativa + "'";
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[1] == "1")
        {
            //Se asigna un 1 para TRUE
            sResultado[0] = "1";
            //Se crea el query
            sQuery = "select refAdministrativa from tSubReferencia where refOperativa='" + sRefOperativa + "'";
            //Se ejecuta el método
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

            //Se asigna el valor devuelto
            sResultado[1] = sRes[1];
        }
        else
        {
            sResultado[0] = "0";
            sResultado[1] = "0";
        }
        return sResultado;
    }
    #endregion

    #region fn_ValidarExisteReferencia
    /// <summary>
    /// 
    /// </summary>
    /// <param name="sRefAdministrativa"></param>
    /// <param name="sRefOperativa"></param>
    /// <returns></returns>
    public bool fn_ValidarExisteReferencia(string sRefAdministrativa, string sRefOperativa)
    {
        //Se crea el query
        string sQuery = "select COUNT(*) from tSubReferencia where refAdministrativa='" + sRefAdministrativa + "' and refOperativa='" + sRefOperativa + "'";
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[1] == "1")
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    #endregion

    #region fn_ValidarEstatusReferencia
    /// <summary>
    /// Método para validar que la referencia si es nueva no contenga el estatus 0
    /// </summary>
    /// <param name="sRefAdministrativa"></param>
    /// <param name="sRefOperativa"></param>
    /// <param name="sRefLogistica"></param>
    /// <param name="sAduana"></param>
    /// <param name="sPatente"></param>
    /// <param name="sPedimento"></param>
    /// <returns></returns>
    public bool fn_ValidarEstatusReferencia(string sRefAdministrativa, string sRefOperativa, string sRefLogistica, string sAduana, string sPatente, string sPedimento)
    {
        //Se crea el query
        string sQuery = "select COUNT(*) from tSubReferencia where refAdministrativa='" + sRefAdministrativa + "' and refOperativa='" + sRefOperativa + "' " +
                        "and idAduana=(select idAduana from cAduana where aduana='" + sAduana + "') " +
                        "and idPatente=(select idPatente from cPatente where patente='" + sPatente + "')";
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[1] == "0")
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    #endregion

    #region fn_ObtenerServicioReferencia
    /// <sumary>
    /// WS para obtener los servicos de las referencias 
    /// </sumary>
    /// <param name="sUsuario">Usuario para consumir WS</param>
    /// <param name="sContrasenia">Contraseña para consumir WS</param>
    /// <param name="sServiciReferenciaArray">Identificador de la referencia</param>
    /// <returns>Retorna respuesta dependiendo si se ejecutó con éxito el procedimiento</returns>
    [WebMethod]
    public WSReferencia fn_ObtenerServicioReferencia(string sUsuario, string sContrasenia, string sIdReferencia, string sNoReferenciaAdministrativa, string sNoReferenciaOperativa, string[] sServiciosReferenciaArray, string[] sServiciosGuiasArray)
    {
        //Se asignan los valores
        this.sUsuario = sUsuario;
        this.sContrasenia = sContrasenia;
        this.sIdReferencia = sIdReferencia;
        this.sNoReferenciaAdministrativa = sNoReferenciaAdministrativa;
        this.sNoReferenciaOperativa = sNoReferenciaOperativa;
        this.sServiciosReferenciaArray = sServiciosReferenciaArray;
        this.sServiciosGuiasArray = sServiciosGuiasArray;
        this.sInstancia = sInstancia;
        this.iIdWs = 1;
        //Se instancia clase errores
        WSReferencia objWSReferencia = new WSReferencia();
        //Se inicia la lista
        objWSReferencia.lsErrores = new List<string>();
        try
        {
            //Método para validar usuario y contraseña
            if (fn_ValidarUsuarioContrasenia(objWSReferencia))
            {
                //Se validan los datos generales del sericio referencia
                if (fn_ValidarDatosGeneralesServicioReferencia(objWSReferencia))
                {

                    if (sServiciosReferenciaArray[0] != "" && this.sServiciosReferenciaArray != null)
                    {
                        //Método para descomponer arreglo servicios Referencia
                        fn_DescomponerServicioReferenciaArray(objWSReferencia);


                        if (this.sServiciosGuiasArray[0] != "" && this.sServiciosGuiasArray != null)
                        {
                            //Método para descomponer arreglo servicios Guia
                            fn_DescomponerServicioGuiaArray(objWSReferencia);
                        }
                        else
                        {
                            sServiciosGuias = "0";
                        }


                    }
                    else
                    {
                        string sError = "El Arreglo servicio Referencia no debe estar vacío.";
                        //no debe estar vacio 
                        objWSReferencia.lsErrores.Add(sError);
                        //Se incrementa el contador

                        objWSReferencia.iTotalErrores = 1;
                        this.iCont = 1;
                        fn_LogServicioReferencia(sError);
                    }


                    if (this.iCont == 0)
                    {
                        //Se guarda el servicio de la referencia
                        fn_GuardarServicioReferencia(objWSReferencia);
                    }
                    else
                    {
                        //objWSReferencia.lsErrores.Add("Existen campos que no cumplen la validación");
                        //fn_LogServicioReferencia("Existen campos que no cumplen la validación");
                    }

                } //Si ocurre un error al validar los datos de la referencia
                else
                {
                    //Validar que el arreglo de los servicios de referencia no se encuentre vacio
                    if (sServiciosReferenciaArray[0] != "" && this.sServiciosReferenciaArray != null)
                    {
                        //Se recorre el arreglo para validar campos
                        foreach (var arrServiciosReferencia in sServiciosReferenciaArray)
                        {
                            //Se  crea e arreglo
                            string[] arrServicio = arrServiciosReferencia.Split(',');
                            //Se obtiene el id del servicio
                            this.sCveSunServicio = arrServicio[0].ToString().Trim();
                            this.sEstatusServicio = arrServicio[1].ToString().Trim();
                            this.sMotivoServicio = arrServicio[2].ToString().Trim();
                            //Se carga en el log
                            fn_LogServicioReferencia("La referencia no existe: " + this.sIdReferencia);
                        }
                    }//Si el arreglo esta vacio, se guarda en log
                    else
                    {
                        //Se asignan variables vacias
                        this.sCveSunServicio = "";
                        this.sEstatusServicio = "";
                        this.sMotivoServicio = "";
                        //Se carga en el log
                        fn_LogServicioReferencia("No se cargaron servicios de referencia");
                    }

                    //Validar que el arreglo de los servicios de guias no se encuentre vacio
                    if (this.sServiciosGuiasArray[0] != "" && this.sServiciosGuiasArray != null)
                    {
                        //Se recorre el arreglo para validar los campos
                        foreach (var arrServiciosGuias in sServiciosGuiasArray)
                        {
                            //Se crea el arreglo
                            string[] arrGuiasServicio = arrServiciosGuias.Split(',');

                            //se checa si el elemento no esta vacio
                            if (arrGuiasServicio.Length == 5)
                            {
                                //Se obtienen los datos del arreglo
                                this.sCveSunServicio = arrGuiasServicio[0].ToString().Trim();
                                this.sEstatusServicio = arrGuiasServicio[1].ToString().Trim();
                                this.sMotivoServicio = arrGuiasServicio[2].ToString().Trim();
                                this.sNoGuiaMaster = arrGuiasServicio[3].ToString().Trim();
                                this.sNoGuiaHouse = arrGuiasServicio[4].ToString().Trim();
                                //Se carga en el log
                                fn_LogServicioReferencia("La referencia no existe: " + sIdReferencia);
                            }
                        }
                    }//Si el arreglo esta vacio, se guarda en log
                    else
                    {
                        //Se asignan variables vacias
                        this.sCveSunServicio = "";
                        this.sEstatusServicio = "";
                        this.sMotivoServicio = "";
                        this.sNoGuiaMaster = "";
                        this.sNoGuiaHouse = "";
                        //Se carga en el log
                        fn_LogServicioReferencia("No se cargaron servicios de guías");
                    }
                }
            }
        }
        catch (Exception e)
        {
            //Se captura error
            objWSReferencia.lsErrores.Add(e.Message);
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

    #region fn_ValidarDatosGeneralesServicioReferencia
    /// <sumary>
    /// Método para validar datos generales del servicio referencia
    /// </sumary>
    /// <returns>Retorna cadena con resultado de validación</returns>
    public bool fn_ValidarDatosGeneralesServicioReferencia(WSReferencia objWSReferencia)
    {
        //Contador de errores
        int iCont = 0;
        /********** Inicio expresiones regulares **********/
        //Expresión regular para validar números
        Regex regexNumeros = new Regex("/^[0-9]+$/");
        //Expresión regular para validar letras
        Regex regexLetras = new Regex("/^[0-9a-zA-Z-_/]+$/");
        /********** Fin expresiones regulares **********/
        //variable para guardar errores
        string sError = "";

        /********** Inicio validar identificador de la referencia **********/
        if (!fn_ValidarRefLogisticaExiste(this.sIdReferencia, this.sNoReferenciaAdministrativa, this.sNoReferenciaOperativa))
        {
            objWSReferencia.lsErrores.Add("No existe una referencia que corresponda con la informacion ingresada. | " + this.sIdReferencia + " | " + this.sNoReferenciaAdministrativa + " | " + sNoReferenciaOperativa);

            sError += "No existe una referencia que corresponda con la informacion ingresada. | " + this.sIdReferencia + " | " + this.sNoReferenciaAdministrativa + " | " + sNoReferenciaOperativa + "|";
            //Se incrementa contador
            iCont++;
        }
        //Se valida que el identificador de la referencia no este vacío
        else if (this.sIdReferencia == null || this.sIdReferencia == "")
        {
            objWSReferencia.lsErrores.Add("El identificador de la referencia no puede estar vacío.");
            sError += "El identificador de la referencia no puede estar vacío.";
            //Se incrementa contador
            iCont++;
        }
        //Se valida que el identificador de la referencia contenga sólo números
        else if (regexNumeros.IsMatch(this.sIdReferencia))
        {
            objWSReferencia.lsErrores.Add("El identificador de la referencia no acepta letras ni caracteres especiales.");
            sError += "El identificador de la referencia no acepta letras ni caracteres especiales.";
            //Se incrementa contador
            iCont++;
        }
        /********** Fin validar número de referencia administrativa **********/
        else
        {
            /********** Inicio validar número de referencia administrativa **********/
            //Se valida que el número de referencia administrativa no este vacío
            if (this.sNoReferenciaAdministrativa == null || this.sNoReferenciaAdministrativa == "")
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia administrativa no puede estar vacío.");
                sError += "Id referencia: " + this.sIdReferencia + ". El número de referencia administrativa no puede estar vacío.";
                //Se incrementa contador
                iCont++;
            }//Se valida que el número de referencia administrativa contenga sólo números
            else if (regexLetras.IsMatch(this.sNoReferenciaAdministrativa))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia administrativa no acepta caracteres especiales.");
                sError += "Id referencia: " + this.sIdReferencia + ". El número de referencia administrativa no acepta caracteres especiales.";
                //Se incrementa contador
                iCont++;
            }/********** Fin validar número de referencia administrativa **********/

            /********** Inicio validar número de referencia operativa **********/
            //Se valida que el número de referencia operativa no este vacío
            if (this.sNoReferenciaOperativa == null || this.sNoReferenciaOperativa == "")
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia operativa no puede estar vacío.");
                sError += "Id referencia: " + this.sIdReferencia + ". El número de referencia operativa no puede estar vacío.";
                //Se incrementa contador
                iCont++;
            }//Se valida que el número de referencia operativa contenga sólo números
            else if (regexLetras.IsMatch(this.sNoReferenciaOperativa))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia operativa no acepta caracteres especiales.");
                sError += "Id referencia: " + this.sIdReferencia + ". El número de referencia operativa no acepta caracteres especiales.";
                //Se incrementa contador
                iCont++;
            }/********** Fin validar número de referencia administrativa **********/
        }
        //Se retorna el resultado 
        if (iCont == 0)
            return true;
        else
            fn_LogServicioReferencia(sError);
        return false;

    }
    #endregion

    #region fn_ValidarReferenciaExiste
    /// <summary>
    /// Método para validar que la referencia exista
    /// </summary>
    /// <returns>Retorna respuesta dependiendo si se ejecutó con éxito el procedimiento</returns>
    public bool fn_ValidarReferenciaExiste(string sNoRefAdministrativa, string sNoRefOperativa)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM tSubReferencia tsr WHERE tsr.refAdministrativa='" + sNoRefAdministrativa + "' and tsr.refOperativa='" + sNoRefOperativa + "'";
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[1] == "0")
            return true;
        else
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
    public bool fn_ValidarRefLogisticaExiste(string sIdReferencia, string sNoReferenciaAdministrativa, string sNoReferenciaOperativa)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM tSubReferencia tr WHERE tr.idRefLogistica='" + sIdReferencia + "' AND tr.refAdministrativa='" + sNoReferenciaAdministrativa + "' AND tr.refOperativa='" + sNoReferenciaOperativa + "'";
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

    #region fn_DescomponerServicioReferenciaArray
    /// <sumary>
    /// Método descomponer arreglo
    /// </sumary>
    public void fn_DescomponerServicioReferenciaArray(WSReferencia objWSReferencia)
    {
        //Se recorre el arreglo para validar campos
        foreach (var arrServiciosReferencia in sServiciosReferenciaArray)
        {
            //Se  crea e arreglo
            string[] arrServicio = arrServiciosReferencia.Split(',');
            objWSReferencia.iTotalRecibidas++;
            //Se obtiene el id del servicio
            this.sCveSunServicio = arrServicio[0].ToString().Trim();
            this.sEstatusServicio = arrServicio[1].ToString().Trim();
            this.sMotivoServicio = arrServicio[2].ToString().Trim();
            //Se obtiene resultado de validador de datos
            if (this.sCveSunServicio != "" && this.sEstatusServicio != "" && this.sMotivoServicio != "")
            {
                fn_ValidarDatosServicioReferencia(objWSReferencia);
            }


        }
    }
    #endregion

    #region fn_DescomponerServicioGuiaArray
    /// <summary>
    /// Metodo para descomponer el arreglo nR29.05.18
    /// </summary>
    /// <param name="objWSReferencia"></param>
    public void fn_DescomponerServicioGuiaArray(WSReferencia objWSReferencia)
    {
        //Se recorre el arreglo para validar los campos
        foreach (var arrServiciosGuias in sServiciosGuiasArray)
        {
            //Se crea el arreglo
            string[] arrGuiasServicio = arrServiciosGuias.Split(',');

            //se checa si el elemento no esta vacio
            if (arrGuiasServicio.Length == 5)
            {
                objWSReferencia.iTotalRecibidas++;
                //Se obtienen los datos del arreglo
                this.sCveSunServicio = arrGuiasServicio[0].ToString().Trim();
                this.sEstatusServicio = arrGuiasServicio[1].ToString().Trim();
                this.sMotivoServicio = arrGuiasServicio[2].ToString().Trim();
                this.sNoGuiaMaster = arrGuiasServicio[3].ToString().Trim();
                this.sNoGuiaHouse = arrGuiasServicio[4].ToString().Trim();
                //Se obtiene resultado de las validaciones
                fn_ValidarDatosServicioGuia(objWSReferencia);
            }
        }
    }

    #endregion

    #region fn_ValidarDatosServicioReferencia
    /// <sumary>
    /// Método para validar datos del servicio referencia
    /// </sumary>
    /// <returns>Retorna cadena con resultado de validación</returns>
    public void fn_ValidarDatosServicioReferencia(WSReferencia objWSReferencia)
    {
        //Contador de errores
        //int iCont = 0;
        /********** Inicio expresiones regulares **********/
        //Expresión regular para validar números
        Regex regexNumeros = new Regex("^[0-9]+$");
        //Expresión regular para validar letras
        Regex regexLetras = new Regex(@"^[0-9a-zA-Z-ÿ\u00f1\u00d1\s_/]+$");
        /********** Fin expresiones regulares **********/
        //Variable de errores para log
        string sError = "";

        /********** Inicio validar cveSunServicio **********/
        //Se valida que la clave del servicio no este vacío
        if (this.sCveSunServicio == null || this.sCveSunServicio == "")
        {
            objWSReferencia.lsErrores.Add("La clave de servicio no puede estar vacía.");
            sError += "La clave de servicio no puede estar vacía.|";
            //Se incrementa el contador
            iCont++;
        }
        //Se valida el formato de la clave del servicio
        else if (!regexLetras.IsMatch(this.sCveSunServicio))
        {
            objWSReferencia.lsErrores.Add("El tipo de servicio no acepta caracteres especiales. Excepto _ y /");
            sError += "El tipo de servicio no acepta caracteres especiales. Excepto _ y / |";
            //Se incrementa el contador
            iCont++;
        }
        //Se valida que el servicio exista
        else if (!fn_ValidarServicioExiste(this.sCveSunServicio))
        {
            objWSReferencia.lsErrores.Add("El servicio " + this.sCveSunServicio + " no existe en el catálogo actual.");
            sError += "El servicio " + this.sCveSunServicio + " no existe en el catálogo actual. |";
            //Se incrementa el contador
            iCont++;
        }


        /********** Inicio validar estatus servicio **********/
        //Se valida que el estatus del servicio no este vacío
        if (this.sEstatusServicio == null || this.sEstatusServicio == "")
        {
            objWSReferencia.lsErrores.Add("El estatus del servicio no puede estar vacío.");
            sError += "El estatus del servicio no puede estar vacío. |";
            //Se incrementa el contador
            iCont++;
        }
        //Se valida que el estatus del servicio
        else if (!regexNumeros.IsMatch(this.sEstatusServicio))
        {
            objWSReferencia.lsErrores.Add("El estatus del servicio no acepta caracteres especiales.");
            sError += "El estatus del servicio no acepta caracteres especiales. |";
            //Se incrementa el contador
            iCont++;
        }
        //Se valida que el estatus del servicio sea el correcto
        else if (this.sEstatusServicio != "0" && this.sEstatusServicio != "1")
        {
            objWSReferencia.lsErrores.Add("El estatus del servicio " + this.sCveSunServicio + " no es correcto. Activo: 1 - Inactivo: 0.");
            sError += "El estatus del servicio " + this.sCveSunServicio + " no es correcto. Activo: 1 - Inactivo: 0. |";
            //Se incrementa el contador
            iCont++;
        }


        /********** Inicio validar motivo servicio **********/
        //Se valida que el motivo del servicio no este vacío
        if (!regexLetras.IsMatch(this.sMotivoServicio))
        {
            objWSReferencia.lsErrores.Add("El motivo del servicio no acepta caracteres especiales.");
            sError += "El motivo del servicio no acepta caracteres especiales. |";
            //Se incrementa el contador
            iCont++;
        }


        //Se valida el total de errores
        if (iCont == 0)
        {
            //Método para guardar referencias
            //fn_GuardarServicioReferencia(objWSReferencia);
            this.sServiciosReferencias = this.sServiciosReferencias + this.sCveSunServicio + ',' + this.sEstatusServicio + ',' + this.sMotivoServicio + '|';
        }
        else
        {
            //Se incrementa contador
            objWSReferencia.iTotalErrores++;

            this.sNoGuiaMaster = "";
            this.sNoGuiaHouse = "";
            fn_LogServicioReferencia(sError);
        }
        //Se reinicia contador errores
        //iCont = 0;
    }
    #endregion

    #region fn_ValidarDatosServicioGuia
    /// <summary>
    /// Metodo que valida los datos de ServicioGuia
    /// </summary>
    /// <param name="objWSReferencia"></param>
    public void fn_ValidarDatosServicioGuia(WSReferencia objWSReferencia)
    {
        //Contador de errores
        //int iCont = 0;
        /********** Inicio expresiones regulares **********/
        //Expresión regular para validar números
        Regex regexNumeros = new Regex("^[0-9]+$");
        //Expresión regular para validar letras
        Regex regexLetras = new Regex(@"^[0-9a-zA-Z-\s_/]+$");
        /********** Fin expresiones regulares **********/
        //Variable de errores para log
        string sError = "";

        /********** Inicio validar cveSunServicio **********/
        //Se valida que la clave del servicio no este vacío
        if (this.sCveSunServicio == null || this.sCveSunServicio == "")
        {
            objWSReferencia.lsErrores.Add("La clave de servicio no puede estar vacía.");
            sError += "La clave de servicio no puede estar vacía.";
            //Se incrementa el contador
            iCont++;
        }
        //Se valida el formato de la clave del servicio
        else if (!regexLetras.IsMatch(this.sCveSunServicio))
        {
            objWSReferencia.lsErrores.Add("El tipo de servicio no acepta caracteres especiales. Excepto _ y /");
            sError += "El tipo de servicio no acepta caracteres especiales. Excepto _ y /";
            //Se incrementa el contador
            iCont++;
        }
        //Se valida que el servicio exista
        else if (!fn_ValidarServicioExiste(this.sCveSunServicio))
        {
            objWSReferencia.lsErrores.Add("El servicio " + this.sCveSunServicio + "asociado a la guía no existe en el catálogo actual.");
            sError += "El servicio " + this.sCveSunServicio + "asociado a la guía no existe en el catálogo actual.";
            //Se incrementa el contador
            iCont++;
        }/********** Fin validar cveSunServicio **********/


        /********** Inicio validar estatus servicio **********/
        //Se valida que el estatus del servicio no este vacío
        if (this.sEstatusServicio == null || this.sEstatusServicio == "")
        {
            objWSReferencia.lsErrores.Add("El estatus del servicio no puede estar vacío.");
            sError += "El estatus del servicio no puede estar vacío.";
            //Se incrementa el contador
            iCont++;
        }
        //Se valida que el estatus del servicio
        else if (!regexNumeros.IsMatch(this.sEstatusServicio))
        {
            objWSReferencia.lsErrores.Add("El estatus del servicio no acepta caracteres especiales.");
            sError += "El estatus del servicio no acepta caracteres especiales.";
            //Se incrementa el contador
            iCont++;
        }
        //Se valida que el estatus del servicio sea el correcto
        else if (this.sEstatusServicio != "0" && this.sEstatusServicio != "1")
        {
            objWSReferencia.lsErrores.Add("El estatus del servicio " + this.sCveSunServicio + " no es correcto. Activo: 1 - Inactivo: 0.");
            sError += "El estatus del servicio " + this.sCveSunServicio + " no es correcto. Activo: 1 - Inactivo: 0.";
            //Se incrementa el contador
            iCont++;
        }/********** Fin validar estatus servicio **********/


        /********** Inicio validar motivo servicio **********/
        //Se valida que el motivo del servicio no este vacío
        if (!regexLetras.IsMatch(this.sMotivoServicio))
        {
            objWSReferencia.lsErrores.Add("El motivo del servicio no acepta caracteres especiales.");
            sError += "El motivo del servicio no acepta caracteres especiales.";
            //Se incrementa el contador
            iCont++;
        }/********** Fin validar motivo servicio **********/


        /********** Inicio validar guiaMaster **********/
        //Si la guiaMaster viene se vacia se le asigna el valor de la guiaHouse
        if (this.sNoGuiaMaster == "" || this.sNoGuiaMaster == null)
        {
            this.sNoGuiaMaster = this.sNoGuiaHouse;
            //Se valida que el formato sea correcto
            if (!regexLetras.IsMatch(this.sNoGuiaMaster))
            {
                objWSReferencia.lsErrores.Add("El número de Guía Master referencia Guía House no acepta caracteres especiales.");
                sError += "El número de Guía Master referencia Guía House no acepta caracteres especiales.";
                //Se incrementa el contador
                iCont++;
            }

        } /********** Fin validar guiaMaster **********/


        /********** Inicio validar Guia House **********/
        //Se valida que la Guia Master no este vacía
        if (this.sNoGuiaHouse != "")
        {
            //Se valida que el estatus del servicio
            if (!regexLetras.IsMatch(this.sNoGuiaHouse))
            {
                objWSReferencia.lsErrores.Add("El número de Guía House no debe de estar vacio y no acepta caracteres especiales.");
                sError += "El número de Guía House no acepta caracteres especiales.";
                //Se incrementa el contador
                iCont++;
            }
        }/********** Fin validar Guia House **********/


        /********** Inicio validar Guia Master y House **********/
        //Se valida si la guiaMaster y guiaHouse existen
        if (!fn_ValidarGuiaExiste(this.sNoGuiaMaster, this.sNoGuiaHouse))
        {
            objWSReferencia.lsErrores.Add("La guía " + this.sNoGuiaMaster + " | " + this.sNoGuiaHouse + " no se encuentra registrada.");
            sError += "La guía " + this.sNoGuiaMaster + " | " + this.sNoGuiaHouse + " no se encuentra registrada.";
            //Se incrementa el contador
            iCont++;
        }
        //Se valida que la guiaMaster y guiaHouse pertenezcan a la referencia matriz
        if (!fn_GuiaPerteneceReferencia(this.sIdReferencia, this.sNoReferenciaAdministrativa, this.sNoReferenciaOperativa, this.sNoGuiaMaster, this.sNoGuiaHouse))
        {
            objWSReferencia.lsErrores.Add("La guía " + this.sNoGuiaMaster + " | " + this.sNoGuiaHouse + " no pertenece a la referencia matriz.");
            sError += "La guía " + this.sNoGuiaMaster + " | " + this.sNoGuiaHouse + " no pertenece a la referencia matriz.";
            //Se incrementa el contador
            iCont++;
        }


        //Se valida el total de errores
        if (iCont == 0)
        {
            //Método para guardar referencias
            //fn_GuardarServicioReferencia(objWSReferencia);
            this.sServiciosGuias = this.sServiciosGuias + this.sCveSunServicio + ',' + this.sEstatusServicio + ',' + this.sMotivoServicio + ',' + this.sNoGuiaMaster + ',' + this.sNoGuiaHouse + '|';
        }
        else
        {
            //Se incrementa contador
            objWSReferencia.iTotalErrores++;
            //Se carga el log
            fn_LogServicioReferencia(sError);
        }
        //Se reinicia contador errores
        //iCont = 0;

    }
    #endregion

    #region fn_GuardarServicioReferencia
    /// <summary>
    /// Método para guardar el servicio de la referencia
    /// </summary>
    /// <returns>Retorna respuesta dependiendo si se ejecutó con éxito el procedimiento</returns>
    public void fn_GuardarServicioReferencia(WSReferencia objWsReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarServicioReferencia", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdReferencia", SqlDbType.Int, this.sIdReferencia);
                objConexion.agregarParametroSP("@sRefAdministrativa", SqlDbType.VarChar, this.sNoReferenciaAdministrativa);
                objConexion.agregarParametroSP("@sRefOperativa", SqlDbType.VarChar, this.sNoReferenciaOperativa);
                objConexion.agregarParametroSP("@sServiciosReferencia", SqlDbType.VarChar, this.sServiciosReferencias);
                objConexion.agregarParametroSP("@sServiciosGuias", SqlDbType.VarChar, this.sServiciosGuias);

                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] != "1")
                {
                    //Se retorna el mensaje de error
                    objWsReferencia.lsErrores.Add("Id referencia: " + sIdReferencia + ". Error al integrar el servicio de la referencia en BD. Mensaje: " + sResOut[0]);
                    //Se incrementa contador erroneas
                    this.iCantidadErroneas++;
                    //Se incrementa contador
                    objWsReferencia.iTotalErrores++;

                    //Se crea lista para guardar la cadena de Servicios de referencia
                    List<string> lServiciosReferencia = this.sServiciosReferencias.Split('|').ToList();
                    //Se elimina el ultimo elemento de la lista
                    lServiciosReferencia.Remove(lServiciosReferencia.Last());
                    //Se recorre el arreglo de los servicios de referencia
                    foreach (var cServiciosReferencia in lServiciosReferencia)
                    {
                        //Arreglo para guardar la informacion de cada servicio
                        string[] arrServiciosReferencias = cServiciosReferencia.Split(',');
                        //Se setean los datos
                        this.sCveSunServicio = arrServiciosReferencias[0].ToString().Trim();
                        this.sEstatusServicio = arrServiciosReferencias[1].ToString().Trim();
                        this.sMotivoServicio = arrServiciosReferencias[2].ToString().Trim();
                        this.sNoGuiaMaster = null;
                        this.sNoGuiaHouse = null;
                        //Se carga en el log
                        fn_LogServicioReferencia("Id referencia: " + sIdReferencia + ". Error al integrar el servicio de la referencia en BD. Mensaje: " + sResOut[0]);


                    }
                    if (sServiciosGuias != "0")
                    {
                        //Se crea lista para guardar la cadena de Servicios de Guias
                        List<string> lServiciosGuias = this.sServiciosGuias.Split('|').ToList();
                        //Se elimina el ultimo elemento de la lista
                        lServiciosGuias.Remove(lServiciosGuias.Last());
                        //Se recorre el arreglo de los servicios de referencia
                        foreach (var cServiciosGuia in lServiciosGuias)
                        {
                            //Arreglo para guardar la informacion de cada servicio
                            string[] arrServiciosGuias = cServiciosGuia.Split(',');
                            //Se setean los datos
                            this.sCveSunServicio = arrServiciosGuias[0].ToString().Trim();
                            this.sEstatusServicio = arrServiciosGuias[1].ToString().Trim();
                            this.sMotivoServicio = arrServiciosGuias[2].ToString().Trim();
                            this.sNoGuiaMaster = arrServiciosGuias[3].ToString().Trim();
                            this.sNoGuiaHouse = arrServiciosGuias[4].ToString().Trim();
                            //Se carga en el log
                            fn_LogServicioReferencia("Id referencia: " + sIdReferencia + ". Error al integrar el servicio de la guia de la referencia en BD. Mensaje: " + sResOut[0]);
                        }
                    }


                }
                else
                {
                    //Se incrementa cantidad correctas
                    this.iCantidadCorrectas = (Convert.ToInt32(sResOut[1]));
                    //Se incrementa contador

                    if (Convert.ToInt32(sResOut[1]) > objWsReferencia.iTotalRecibidas)
                    {
                        objWsReferencia.iTotalCorrectas = objWsReferencia.iTotalRecibidas;
                    }
                    else
                    {
                        objWsReferencia.iTotalCorrectas = Convert.ToInt32(sResOut[1]);
                    }
                }
                //Se incrementa contador tuplas
                this.iCantidadTuplas++;
            }
            catch (Exception ex)
            {
                //Se captura el error
                objWsReferencia.lsErrores.Add(ex.Message);
                //Se incrementa contador
                objWsReferencia.iTotalErrores++;
            }
        }
    }
    #endregion

    #region fn_ObtenerTiporeferenciaAdmin
    /// <summary>
    /// Método para obtener el id del tipo de referencia admin
    /// </summary>
    /// <returns>Retorna respuesta dependiendo si se ejecutó con éxito el procedimiento</returns>
    public string fn_ObtenerTiporeferenciaAdmin()
    {
        //Se crea el query
        string sQuery = "SELECT ISNULL((SELECT ct.idTipoReferencia FROM cTipoReferencia ct WHERE ct.nomTipoReferencia='Admin'),0)";
        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        return sRes[1];
    }
    #endregion

    #region fn_ValidarServicioExiste
    /// <summary>
    /// Método para validar que exista el tipo de servicio
    /// </summary>
    /// <returns>Retorna respuesta dependiendo si se ejecutó con éxito el procedimiento</returns>
    public bool fn_ValidarServicioExiste(string sCveSunServicio)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM cServicio cs WHERE cs.cveSunServicio='" + sCveSunServicio + "'";
        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[1] == "0")
            return false;
        else
            return true;
    }
    #endregion

    #region fn_ValidarGuiaExiste
    /// <summary>
    /// Metodo que valida que la guiaMaster y guiaHouse se encuentren en la BD
    /// </summary>
    /// <param name="sGuiaMaster"></param>
    /// <param name="sGuiaHouse"></param>
    /// <returns></returns>
    public bool fn_ValidarGuiaExiste(string sGuiaMaster, string sGuiaHouse)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM tGuia tg WHERE tg.sGuiaMaster='" + sGuiaMaster + "' AND tg.sGuiaHouse='" + sGuiaHouse + "'";
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[1] == "0")
            return false;
        else
            return true;
    }
    #endregion

    #region fn_GuiaPerteneceReferencia
    /// <summary>
    /// Método que valida la pertenecía de la guía con la referencia matriz
    /// </summary>
    /// <param name="sRefAdministrativa"></param>
    /// <param name="sRefOperativa"></param>
    /// <param name="sGuiaMaster"></param>
    /// <param name="sGuiaHouse"></param>
    /// <returns></returns>
    public bool fn_GuiaPerteneceReferencia(string idReferencia, string sRefAdministrativa, string sRefOperativa, string sGuiaMaster, string sGuiaHouse)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM tReferencia tr INNER JOIN tSubReferencia tsr ON tr.idReferencia=tsr.idReferencia " +
                        "INNER JOIN tGuiaReferencia tgr ON tsr.idSubReferencia = tgr.idSubReferencia " +
                        "INNER JOIN tGuia tg ON tgr.idGuia = tg.idGuia " +
                        "WHERE tsr.idRefLogistica=" + idReferencia + " AND tsr.refAdministrativa = '" + sRefAdministrativa + "' AND tsr.refOperativa = '" + sRefOperativa + "' " +
                        "AND tg.noGuiaMaster = '" + sGuiaMaster + "' AND tg.noGuiaHouse = '" + sGuiaHouse + "'";
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (sRes[1] == "0")
            return false;
        else
            return true;
    }
    #endregion

    #region fn_GuardarNuevoCLiente
    /// <summary>
    /// Metodo para guardar el cliente, si no existe
    /// </summary>
    /// <param name="sRfc"></param>
    /// <param name="sRfcHomologado"></param>
    /// <param name="iEstatus"></param>
    /// <param name="iTipo"></param>
    public void fn_GuardarNuevoCLiente(string sRfc, string sRfcHomologado, int iEstatus, int iTipo)
    {
        //se crear la sentencia sql
        string sQuery = "INSERT INTO tCliente (rfc,rfcHomologado, idEstatus, idTipoCliente) VALUES('" + sRfc + "','" + sRfcHomologado + "', " + iEstatus + ", " + iTipo + ")";
        //Se instanacia la clase Coenxón
        Conexion objConexion = new Conexion();
        //Se ejecuta la sentencia sql
        string sRes = objConexion.ejecutarComando(sQuery);

    }
    #endregion


    #region fn_LogServicioReferencia
    /// <summary>
    /// Metodo para guardar el cliente, si no existe
    /// </summary>
    /// <param name="sMensaje"></param>
    public string fn_LogServicioReferencia(string sMensaje)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //inicia query
            string sQuery = "insert into tLogServiciosReferencia values('" + this.sIdReferencia + "','" + this.sNoReferenciaAdministrativa + "'," +
            "'" + this.sNoReferenciaOperativa + "','" + this.sCveSunServicio + "','" + this.sEstatusServicio + "','" + this.sMotivoServicio + "'," +
            "'" + this.sNoGuiaMaster + "','" + this.sNoGuiaHouse + "',GETDATE(),'" + sMensaje + "')";
            //ejecuta query
            objConexion.ejecutarComando(sQuery);
            return "1";
        }
        catch (Exception ex)
        {
            return ex.Message.ToString();
        }
    }
    #endregion


    #region fn_ObtenerEncabezadoReferenciasNL
    /// <sumary>
    /// WS para obtener encabezado de las referencias
    /// </sumary>
    /// <param name="sUsuario">Usuario para consumir WS</param>
    /// <param name="sContrasenia">Contraseña para consumir WS</param>
    /// <param name="sIdReferenciaArray">Identificador de la referencia</param>
    /// <param name="sInstancia">Instancia de la refefrencia</param>
    /// <returns>Retorna respuesta dependiendo si se ejecutó con éxito el procedimiento</returns>
    [WebMethod]
    public WSReferencia fn_ObtenerEncabezadoReferenciasNL(string sUsuario, string sContrasenia, string[] sReferenciaArray, string sInstancia)
    {
        //Se asignan los valores
        this.sUsuario = sUsuario;
        this.sContrasenia = sContrasenia;
        this.sReferenciaArray = sReferenciaArray;
        this.sInstancia = sInstancia;
        this.iIdWs = 1;
        //Se instancia clase errores
        WSReferencia objWSReferencia = new WSReferencia();
        //Se inicia la lista
        objWSReferencia.lsErrores = new List<string>();
        objWSReferencia.lsMensajeEstatus = new List<string>();
        UsuarioWs objCredenciales = new UsuarioWs();
        objCredenciales.sUsuario = sUsuario;
        objCredenciales.sContrasenia = sContrasenia;

        try
        {
            //Método para validar usuario y contraseña
            string[] sRes = objCredenciales.fn_ValidarCredencialesWS(objCredenciales, "ws_nadsiNL");
            //if (fn_ValidarUsuarioContrasenia(objWSReferencia))
            if (sRes[0]=="1")
            {
                //Método para descomponer arreglo
                fn_DescomponerArrayNL(objWSReferencia);
            }
            else
            {
                objWSReferencia.lsErrores.Add(sRes[2]);
            }
        }
        catch (Exception e)
        {
            string sError = "";
            if (e.ToString().Contains("time out"))
            {
                sError = "El tiempo de espera de conexión se ha sobrepasado, te sugerimos volver a enviar la referencia en un momento";
            }
            else
            {
                sError = "Ocurrio un error al intentar validar el usuario y los datos de la referencia, favor de comunicarse con el administrador";
            }
            string sArreglo = String.Join("|", sReferenciaArray);
            //Se captura error
            objWSReferencia.lsErrores.Add(sError);
            //Se guarda historial errores
            objReferencia.fn_GuardarHistorialReferencia("0", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", sInstancia, "1", "", e.Message + " | " + sArreglo, "","");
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

    #region fn_DescomponerArrayNL
    /// <sumary>
    /// Método descomponer arreglo
    /// </sumary>
    public void fn_DescomponerArrayNL(WSReferencia objWSReferencia)
    {
        //Se obtiene total de referencias
        objWSReferencia.iTotalRecibidas = sReferenciaArray.Length;
        //Función para crear registro cargo
        fn_GuardarRegistroCarga(objWSReferencia, 1);
        //Se valida la instancia
        if (fn_ValidaInstancia(objWSReferencia))
        {
            //Se recorre el arreglo para validar campos
            foreach (var arrReferencias in sReferenciaArray)
            {
                string[] sReferencias = arrReferencias.Split(',');
                //Se obtienen los campos
                this.sIdReferencia = sReferencias[0].Trim();
                this.sNoReferenciaAdministrativaMatriz = sReferencias[1].Trim();
                this.sNoReferenciaOperativaMatriz = sReferencias[2].Trim();
                this.sNoReferenciaAdministrativa = sReferencias[3].Trim();
                this.sNoReferenciaOperativa = sReferencias[4].Trim();
                this.sAduana = sReferencias[5].Trim();
                this.sPatente = sReferencias[6].Trim();
                this.sPedimento = sReferencias[7].Trim();
                this.sTipoOperacion = sReferencias[8].Trim();
                this.sTipoReferencia = sReferencias[9].Trim();
                this.sCvePedimento = sReferencias[10].Trim();
                this.sRFCClientePrimario = sReferencias[11].Trim();
                this.sIdPlantaClientePrimario = sReferencias[12].Trim();
                this.sRFCClienteSecundario = sReferencias[13].Trim();
                this.sIdPlantaClienteSecundario = sReferencias[14].Trim();
                this.sFechaAlta = sReferencias[15].Trim();
                this.sEstatusReferencia = sReferencias[16].Trim();
                this.sTipoMaterial = sReferencias[17].Trim();
                this.sNombreEC = sReferencias.Length > 18 ? sReferencias[18].Trim():"" ; //Validación para evitar error en lectura
                //Se obtiene resultado de validador de datos
                fn_ValidarDatosEncabezadoReferenciaNL(objWSReferencia);
            }
        }
        else
        {
            //Se obtiene total incorrectas
            objWSReferencia.iTotalErrores = objWSReferencia.iTotalRecibidas;
        }
        //Función para crear registro cargo
        fn_GuardarRegistroCarga(objWSReferencia, 2);
    }
    #endregion

    #region fn_ValidarDatosEncabezadoReferenciaNL
    /// <sumary>
    /// Método para validar datos de la referencia
    /// </sumary>
    /// <returns>Retorna cadena con resultado de validación</returns>
    public void fn_ValidarDatosEncabezadoReferenciaNL(WSReferencia objWSReferencia)
    {
        //Se crea variable
        int iCont = 0;
        //variable de estatus 
        int iEstatusCorrecto = 0;
        /********** Inicio expresiones regulares **********/
        //Expresión regular para validar números
        Regex regexNumeros = new Regex("^[0-9]+$");
        //Expresión regular para validar letras
        Regex regexLetras = new Regex(@"^[a-zA-Z0-9/-]+$");
        //Expresión regular para validar refAdministrativa
        Regex regexRefAdmin = new Regex(@"^[a-zA-Z0-9/]+$");
        //Expresión regular para validar refOperativa
        Regex regexRefOper = new Regex(@"^[\d\w\s/-]*$");
        //Expresión regular para validar RFCCLiente
        Regex regexRfcClient = new Regex(@"^[a-zA-Z0-9]+[&]?[a-zA-Z0-9]*$");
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
        else if (!regexNumeros.IsMatch(sIdReferencia))
        {
            objWSReferencia.lsErrores.Add("El identificador de la referencia no acepta letras ni caracteres especiales.");
            //Se incrementa contador
            iCont++;
        }/********** Fin validar número de referencia administrativa **********/
        else
        {
            /********** Inicio validar número de referencia administrativa MATRIZ**********/
            //Se valida que el número de referencia administrativa MATRIZ no este vacío
            if (this.sNoReferenciaAdministrativaMatriz == null || this.sNoReferenciaAdministrativaMatriz == "")
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia administrativa MATRIZ no puede estar vacío.");
                //Se incrementa contador
                iCont++;
            }//Se valida que el número de referencia administrativa MATRIZ TENGA MAXIMO 15 CARACTERES
            else if (this.sNoReferenciaAdministrativaMatriz.Length > 15)
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia administrativa MATRIZ no debe tener mas de 15 caracteres.");
                iCont++;
            }//Se valida que el número de referencia administrativa MATRIZ este corecto el fromato
            else if (!regexRefAdmin.IsMatch(this.sNoReferenciaAdministrativaMatriz))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia administrativa MATRIZ no acepta caracteres especiales excepto /.");
                //Se incrementa contador
                iCont++;
            }
            /********** Fin validar número de referencia administrativa MATRIZ**********/


            /********** Inicio validar número de referencia operativa MATRIZ**********/
            //Se valida que el número de referencia operativa no este vacío 
            if (this.sNoReferenciaOperativaMatriz == null || this.sNoReferenciaOperativaMatriz == "")
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia operativa Matriz no puede estar vacío.");
                //Se incrementa contador
                iCont++;
            }//Se valida el formato
            else if (!regexRefOper.IsMatch(this.sNoReferenciaOperativaMatriz))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia operativa MATRIZ no acepta caracteres especiales excepto _ - /.");
                //Se incrementa contador
                iCont++;
            }
            /********** Fin validar número de referencia operativa MATRIZ**********/

            /********** Inicio validar número de referencia administrativa **********/
            //Se valida que el número de referencia administrativa no este vacío
            if (this.sNoReferenciaAdministrativa == null || this.sNoReferenciaAdministrativa == "")
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia administrativa no puede estar vacío.");
                //Se incrementa contador
                iCont++;
            }//Se valida que el número de referencia administrativa TENGA MAXIMO 15 CARACTERES
            else if (this.sNoReferenciaAdministrativa.Length > 15)
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia administrativa no debe tener mas de 15 caracteres.");
                iCont++;
            }//Se valida que el número de referencia administrativa contenga sólo números
            else if (!regexRefAdmin.IsMatch(this.sNoReferenciaAdministrativa))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia administrativa no acepta caracteres especiales excepto /.");
                //Se incrementa contador
                iCont++;
            }
            /********** Fin validar número de referencia administrativa **********/


            /********** Inicio validar número de referencia operativa **********/
            //Se valida que el número de referencia operativa no este vacío 
            if (this.sNoReferenciaOperativa == null || this.sNoReferenciaOperativa == "")
            {
                //******************** En este caso se permite vacia, si decea lo contrario, descomentar las sig lineas *******************

                //objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia operativa no puede estar vacío.");
                ////Se incrementa contador
                //iCont++;

            }//Se valida que el número de referencia operativa contenga sólo números
            else if (!regexRefOper.IsMatch(this.sNoReferenciaOperativa))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de referencia operativa no acepta caracteres especiales excepto _ - /.");
                //Se incrementa contador
                iCont++;
            }
            /********** Fin validar número de referencia operativa **********/


            /********** Inicio validar aduana **********/
            // Si sAduana viene vacia lo permite sin validar 
            if (this.sAduana == null || this.sAduana == "")
            {

            }
            // Se valida el formato de la aduana
            else if (this.sAduana.Length > 3 && this.sAduana.Length != 0)
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El formato de Aduana no es correcto, acepta mínimo 1 digito y máximo 3.");
                //Se incrementa contador
                iCont++;
            }
            // Se valida que la aduana contenga sólo números
            else if (!regexNumeros.IsMatch(this.sAduana))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La clave de aduana no acepta letras ni caracteres especiales.");
                //Se incrementa contador
                iCont++;
            }
            // Se valida que la aduana exista
            else if (!fn_ExisteAduana(this.sAduana))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La aduana " + this.sAduana + " no existe en el catálogo actual.");
                //Se incrementa contador
                iCont++;
            }
            else if (this.sAduana == "649")
            {
                // Cuando la aduana es correcta se verifica si es la aduna 649 - "Queretaro de consultoria"
                // se asigna a aduana 648 "Consultoria" para palicar las mismas reglas de negocio definidas por el equipo y asegurar que 
                this.sAduana = "648";
            }
            /********** Fin validar aduana **********/


            /********** Inicio validar patente **********/
            // Si sPatente viene vacio se permite
            if (this.sPatente == null || this.sPatente == "")
            {
                //objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La patente no puede ir vacía.");
                ////Se incrementa contador
                //iCont++;
            }
            //Se valida el formato de la patente
            else if (this.sPatente.Length != 4 && this.sPatente.Length != 0)
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La patente no tiene el formato correcto. Acepta 4 dígitos numéricos exactos.");
                //Se incrementa contador
                iCont++;
            }
            //Se valida que la patente contenga sólo números
            else if (!regexNumeros.IsMatch(this.sPatente))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de patente no acepta letras ni caracteres especiales.");
                //Se incrementa contador
                iCont++;
            }
            //Se valida que exista la patente
            else if (!fn_ExistePatente(this.sPatente))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La patente " + this.sPatente + " no existe en el catálogo actual.");
                //Se incrementa contador
                iCont++;
            }
            /********** Fin validar patente **********/


            /********** Inicio validar pedimento **********/
            //Se valida que el pedimento no sea vacío si viene de 
            if (this.sPedimento == "" || this.sPedimento == null)
            {
                //************En caso de requerir validar si el pedimento viene vacio descomentar las siguientes lineas***************************
                //Revisar tambien el la funcion fn_ObtenerTiporeferenciaAdmin

                //objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de pedimento no puede estar vacío.");
                ////Se incrementa contador
                //iCont++;
            }
            //Se valida el formato del número de pedimento
            else if (this.sPedimento.Length != 7 && this.sPedimento.Length != 0)
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de pedimento no tiene el formato correcto. Acepta 7 dígitos numéricos exactos.");
                //Se incrementa contador
                iCont++;
            }
            //Se valida que el número de pedimento contenga sólo números
            else if (!regexNumeros.IsMatch(this.sPedimento))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El número de pedimento no acepta letras ni caracteres especiales.");
                //Se incrementa contador
                iCont++;
            }
            /********** Fin validar pedimento **********/


            /********** Inicio validar tipo de operación **********/
            // Si el tipo de operación esta vacio, se permite
            if (this.sTipoOperacion == null || this.sTipoOperacion == "")
            {

            }
            // Se valida que corresponda a I o E
            else if (this.sTipoOperacion != "I" && this.sTipoOperacion != "E")
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El tipo de operación no tiene el formato correcto (Importación: I - Exportación: E).");
                //Se incrementa contador
                iCont++;
            }
            else if (!regexLetras.IsMatch(this.sTipoOperacion))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El tipo de operación no acepta caracteres especiales.");
                //Se incrementa contador
                iCont++;
            }
            /********** Fin validar tipo de operación **********/


            /********** Inicio validar tipo de referencia **********/
            // Si el tipo de referencia viene vacia, se permite
            if (this.sTipoReferencia == null || this.sTipoReferencia == "")
            {
                //Se valida si viene vacia la referencia y es de NL
                if (this.sInstancia == "NL")
                {
                    objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El tipo de referencia no debe de estar vacío");
                    //Se incrementa contador
                    iCont++;
                }
            }
            else if (!regexNumeros.IsMatch(this.sTipoReferencia))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El tipo de referencia no acepta letras ni caracteres especiales.");
                //Se incrementa contador
                iCont++;
            }
            else if (!fn_ExisteTipoReferencia(this.sTipoReferencia))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El tipo de referencia no existe en el catálogo actual.");
                //Se incrementa contador
                iCont++;
            }
            /********** Fin validar tipo de referencia **********/


            /********** Inicio validar clave de pedimento **********/
            // Si cvePedimento viene vacia, se permite
            if (this.sCvePedimento == null || this.sCvePedimento == "")
            {

            }
            //Se valida que la clave de pedimento no tenga caracteres especiales
            else if (!regexLetras.IsMatch(this.sCvePedimento))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La clave del pedimento no acepta caracteres especiales.");
                //Se incrementa contador
                iCont++;
            }
            else if (!fn_ExisteCvePedimento(this.sCvePedimento))
            {
                if (this.sCvePedimento == "0")
                {
                    objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La clave del pedimento no debe ser 0.");
                }
                else
                {
                    objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La clave del pedimento no existe en el catálogo actual.");
                }
                //Se incrementa contador
                iCont++;
            }
            /********** Fin validar clave de pedimento **********/

            //se pone la instancia en mayusculas
            this.sInstancia = this.sInstancia.ToUpper();


            /********** Inicio validar el cliente primario **********/
            if (this.sRFCClientePrimario == "" || this.sRFCClientePrimario == null)
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El RFC cliente primario no debe estar vacío.");
                //Se incrementa contador
                iCont++;
            }
            else if (this.sRFCClientePrimario.Length < 12 || this.sRFCClientePrimario.Length > 14)
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El RFC cliente primario no tiene la longitud correcta.");
                //Se incrementa contador
                iCont++;
            }
            else if (!regexRfcClient.IsMatch(this.sRFCClientePrimario))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El RFC cliente primario no acepta caracteres especiales ni espacios, excepto &");
                //Se incrementa contador
                iCont++;
            }
            /********** Fin validar el cliente primario **********/

            /********************INICIO VALIDAR REFERENCIA*******************************/

            string[] sValorRefAdministrativa = new string[2];
            string[] sValorRefOperativa = new string[2];

            //Realiza validacion de referencia administrativa y se asigna la respuesta y el valor 
            sValorRefAdministrativa = fn_ValidarExisteAdministrativa(this.sNoReferenciaAdministrativa);

            //Realiza validacion de referencia operativa y se asigna la respuesta y el valor 
            sValorRefOperativa = fn_ValidarExisteOperativa(this.sNoReferenciaOperativa);

            //Valida si existe la referencia administrativa
            if (sValorRefAdministrativa[0] == "1")
            {
                //Valida si existe la referencia operativa
                if (sValorRefOperativa[0] == "1")
                {
                    //Valida que ambos datos esten relacionados para la actualizacion
                    if (!fn_ValidarExisteReferencia(this.sNoReferenciaAdministrativa, this.sNoReferenciaOperativa))
                    {
                        //Este error aparece cuando los datos de la refAdministrativa y Operativa son diferentes a los enviados anteriormente
                        objWSReferencia.lsErrores.Add("No se puede actualizar la referencia porque los datos enviados no coinciden con los almacenados anteriormente");
                        //Se incrementa el contador
                        iCont++;
                    }
                    //Permite actualizar
                }
                else
                {
                    objWSReferencia.lsErrores.Add("La referencia Administrativa " + this.sNoReferenciaAdministrativa + " ya se encuentra asignada a la referencia operativa " + sValorRefAdministrativa[1] + " | ");
                    //Se incrementa el contador
                    iCont++;
                }
            }
            else
            {
                //Valida si existe la referencia operativa
                if (sValorRefOperativa[0] == "1")
                {
                    objWSReferencia.lsErrores.Add("La referencia Operativa " + this.sNoReferenciaOperativa + " ya se encuentra asignada a la referencia administrativa " + sValorRefOperativa[1] + " | ");
                    //Se incrementa el contador
                    iCont++;
                }
                //Si no esta registrada significa que es nueva la referencia 
            }
            /********************FIN VALIDAR REFERENCIA*******************************/


            /********** INICIO validar cliente insercion**********/
            //Se verifica si el RFC del cliente primario y secundario son diferentes
            if (this.sRFCClientePrimario.ToString() != this.sRFCClienteSecundario.ToString())
            {
                //Se verifica si existe el cliente primario
                if (!fn_ExisteRFCClientePrimario(this.sRFCClientePrimario.ToString()))
                {
                    objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El RFC cliente primario no existe.");
                    //Se incrementa contador
                    iCont++;
                }
                //Se verifica si existe el cliente secundario
                if (!fn_ExisteRFCClienteSecundario(this.sRFCClienteSecundario))
                {
                    objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El RFC cliente secundario no existe.");
                    //Se incrementa contador
                    iCont++;
                }
            }
            else
            {
                //En caso de ser iguales solo se inserta el cliente primario
                //Se verifica si existe el cliente primario
                if (!fn_ExisteRFCClientePrimario(this.sRFCClientePrimario))
                {
                    objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El RFC cliente primario no existe.");
                    //Se incrementa contador
                    iCont++;
                }
            }
            /********** INICIO validar cliente insercion**********/

            /**Se remplaza el simbolos de pipe | por coma en la planta********/
            this.sIdPlantaClientePrimario = this.sIdPlantaClientePrimario.Replace("|", ",");
            this.sIdPlantaClienteSecundario = this.sIdPlantaClienteSecundario.Replace("|", ",");
            this.sIdPlantaClientePrimario = this.sIdPlantaClientePrimario.Replace("–", "-");
            this.sIdPlantaClienteSecundario = this.sIdPlantaClienteSecundario.Replace("–", "-");

            //Expresión regular para validar planta
            Regex regexIPlanta = new Regex(@"^[a-zA-Z0-9À-ÿ) (-.,&/]+$");
            int iInstancia = 0;//nombre planta 
            /********** Inicio validar planta cliente primario **********/
            // Si la planta vine vacia, se permite
            if (this.sIdPlantaClientePrimario == "" || this.sIdPlantaClientePrimario == null)
            {

            }
            //Se valida que la planta tenga el formato correcto
            else if (!regexIPlanta.IsMatch(this.sIdPlantaClientePrimario))
            {
                //objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". Error en el formato de la planta del cliente primario");
                ////Se incrementa contador
                //iCont++;
            }

            //Se valida que no venga vacia la planta
            if (this.sIdPlantaClientePrimario != "" && fn_ExisteRFCClientePrimario(this.sRFCClientePrimario))
            {
                //Se verifica que exista la planta del cliente
                string[] sValidarPlanta = fn_ExistePlantaCliente(this.sIdPlantaClientePrimario, this.sRFCClientePrimario, iInstancia);
                //Se verifica que se realizo correctamente la validacion
                if (sValidarPlanta[0] != "1")
                {
                    //Se verifica si es un error especifico
                    if (sValidarPlanta[1] != "")
                    {
                        //Se asigna el error
                        objWSReferencia.lsErrores.Add(sValidarPlanta[1] + " | ");
                    }
                    //Se incrementa contador
                    iCont++;
                }
                //Se valida que la planta pertenezca al cliente 
                if (!fn_ValidarPlantaClientePrimario(this.sIdPlantaClientePrimario, this.sRFCClientePrimario, iInstancia))
                {
                    if (!fn_RelacionarPlantaCliente(this.sIdPlantaClientePrimario, this.sRFCClientePrimario, iInstancia))
                    {
                        objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La planta no pertenece al cliente primario.");
                        //Se incrementa contador
                        iCont++;
                    }
                }
            }


            /********** Fin validar planta cliente primario **********/



            /********** Inicio validar el cliente secundario **********/
            //Se valida que no venga vacio
            if (this.sRFCClienteSecundario == "" || this.sRFCClienteSecundario == null)
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El RFC cliente secuandario no debe estar vacío.");
                //Se incrementa contador
                iCont++;
            }
            //Se valida que tenga la longitud correcta
            else if (this.sRFCClienteSecundario.Length < 12 || this.sRFCClienteSecundario.Length > 14)
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El RFC cliente secundario no tiene la longitud correcta.");
                //Se incrementa contador
                iCont++;
            }
            //Se valida que no tenga caracteres especiales
            else if (!regexRfcClient.IsMatch(this.sRFCClienteSecundario))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El RFC cliente secundario no acepta caracteres especiales ni espacios, excepto &.");
                //Se incrementa contador
                iCont++;
            }
            /********** Fin validar el cliente secundario **********/



            /********** Inicio validar planta cliente secundario **********/
            // Si la planta del cliente secundario viene vacia, se permite
            if (this.sIdPlantaClienteSecundario == "" || this.sIdPlantaClienteSecundario == null)
            {

            }
            //Se valida que solo tenga números y letras
            else if (!regexIPlanta.IsMatch(this.sIdPlantaClienteSecundario))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". Error en el formato de la planta del cliente secundario");
                //Se incrementa contador
                iCont++;
            }

            //Se valida que no este vacia la planta
            if (this.sIdPlantaClienteSecundario != "" && fn_ExisteRFCClienteSecundario(this.sRFCClienteSecundario))
            {
                //Se valida si la planta existe
                string[] sValidar = fn_ExistePlantaCliente(this.sIdPlantaClientePrimario, this.sRFCClientePrimario, iInstancia);
                //Se verifica si se ejecuto correctamnete la validacion del cliente con la planta
                if (sValidar[0] != "1")
                {
                    //Se verifica si contiene un error especifico
                    if (sValidar[1] != "")
                    {
                        //Se asigna el error especifico
                        objWSReferencia.lsErrores.Add(sValidar[1] + " | ");
                    }
                    //Se incrementa contador
                    iCont++;
                }
                //Se valida que pertenesca al cliente secundario
                if (!fn_ValidarPlantaClienteSecundario(this.sIdPlantaClienteSecundario, this.sRFCClienteSecundario, iInstancia) && sIdPlantaClienteSecundario != "")
                {
                    if (!fn_RelacionarPlantaCliente(this.sIdPlantaClienteSecundario, this.sRFCClienteSecundario, iInstancia))
                    {
                        objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La planta no pertenece al cliente secundario.");
                        //Se incrementa contador
                        iCont++;
                    }
                }
            }
            /********** Fin validar planta cliente secundario **********/



            /********** Inicio validar fecha alta **********/
            if (!fn_isDate(this.sFechaAlta))
            {
                objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". La fecha alta no tiene el formato correcto.");
                //Se incrementa contador
                iCont++;
            }/********** Fin validar fecha alta **********/

            /************Se valida el Tipo de Material ****************/
            if (this.sTipoMaterial != null && this.sTipoMaterial != "")
            {
                //Se valida si existe
                if (!fn_ValidarTipoMaterial(this.sTipoMaterial))
                {
                    objWSReferencia.lsErrores.Add("Id referencia: " + this.sIdReferencia + ". El tipo de material no existe.");
                    //Se incrementa contador
                    iCont++;
                }
            }

        }

        /*********************Validar estatus de la referencia*******************/
        this.sEstatusReferencia = this.sEstatusReferencia.Trim();
        //Validar Estatus de la referencia
        if (this.sEstatusReferencia != "1" && this.sEstatusReferencia != "0")
        {
            objWSReferencia.lsErrores.Add("El estatus de la referencia debe de ser 1 para Activo o 0 para Cancelada.");
            //Se incrementa el contador
            iCont++;
        }
        else if (!fn_ValidarEstatusReferencia(this.sNoReferenciaAdministrativa, this.sNoReferenciaOperativa, this.sIdReferencia, this.sAduana, this.sPatente, this.sPedimento) && this.sEstatusReferencia != "1")
        {
            objWSReferencia.lsErrores.Add("La referencia aún no se encuentra registrada y no puede contener un estatus 0 de Cancelada");
            //Se incrementa el contador
            iCont++;
        }
        else if (this.sEstatusReferencia == "0")
        {
            // Si la Referencia se va a cancelar, se valida que no tenga Gastos para poder cancelarla.
            Resultado oResultado = fn_ValidarCancelaReferencia(this.sNoReferenciaOperativa);
            if (oResultado.iResultado == 0)
            {
                objWSReferencia.lsErrores.Add(oResultado.sMensaje);
                //Se incrementa el contador
                iCont++;
            }
        }
        /*********************FIN Validar estatus de la referencia*******************/

        /****Se valida que la subreferencia este en estatus Abierta, Abierta por cancelación o Abierta por gastos de terceros para poder actualizarla****/
        if (iCont == 0)
        {
            //Se crea el query
            string sQuery = "select idEstatusReferencia from tsubreferencia where refAdministrativa = '" + sNoReferenciaAdministrativa + "' and refOperativa = '" + sNoReferenciaOperativa + "'";
            //Se instancia la clase conexión
            Conexion obj_conexion = new Conexion();
            //Se ejecuta el método
            string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);


            //Se retorna el resultado
            if (sRes[1] != "")
            {
                //Se retorna el resultado
                if (sRes[1] != "2" && sRes[1] != "5" && sRes[1] != "11")
                {
                    //Se crea el query
                    string sQuery2 = "select nomEstatusReferencia from cEstatusReferencia where idEstatusReferencia = " + sRes[1];

                    //Se ejecuta el método
                    string[] sRes2 = obj_conexion.ejecutarConsultaRegistroSimple(sQuery2);

                    objWSReferencia.lsMensajeEstatus.Add("Id referencia: " + this.sIdReferencia + ". La referencia se encuentra en un estatus " + sRes2[1] + ", y no es posible actualizar.");
                    //Se incrementa contador
                    iEstatusCorrecto++;
                }
            }

        }
        /********** Fin validar estatus **********/


        //Se valida el total de errores
        if (iCont == 0 && iEstatusCorrecto == 0)
        {
            //Método para guardar referencias
            fn_GuardarEncabezadoReferenciaNL(objWSReferencia);
        }
        else
        {

            if (iCont != 0)
            {
                objWSReferencia.iTotalErrores++;
                //Se guarda historial errores
                objReferencia.fn_GuardarHistorialReferencia(this.sIdReferencia, this.sNoReferenciaAdministrativaMatriz, this.sNoReferenciaOperativaMatriz, this.sNoReferenciaAdministrativa, this.sNoReferenciaOperativa,
                      this.sAduana, this.sPatente, this.sPedimento, this.sTipoOperacion, this.sTipoReferencia, this.sCvePedimento, this.sRFCClientePrimario,
                      this.sIdPlantaClientePrimario, this.sRFCClienteSecundario, this.sIdPlantaClienteSecundario, this.sFechaAlta, sInstancia, "1", this.sEstatusReferencia, String.Join("|", objWSReferencia.lsErrores.ToArray()), this.sTipoMaterial,
                      this.sNombreEC);

            }
            if (iEstatusCorrecto != 0) { objWSReferencia.iTotalAdvertencia++; }
        }
        //Se reinicia a 0
        iCont = 0;
        iEstatusCorrecto = 0;
    }
    #endregion

    #region fn_GuardarEncabezadoReferenciaNL
    /// <summary>
    /// Método para guardar referencia
    /// </summary>
    /// <returns>Retorna respuesta dependiendo si se ejecutó con éxito el procedimiento</returns>
    public void fn_GuardarEncabezadoReferenciaNL(WSReferencia objWsReferencia)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarEncabezadoReferenciaNL", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdReferencia", SqlDbType.Int, int.Parse(this.sIdReferencia).ToString());
                objConexion.agregarParametroSP("@sNoReferenciaAdministrativaMatriz", SqlDbType.VarChar, this.sNoReferenciaAdministrativaMatriz);
                objConexion.agregarParametroSP("@sNoReferenciaOperativaMatriz", SqlDbType.VarChar, this.sNoReferenciaOperativaMatriz);
                objConexion.agregarParametroSP("@sNoReferenciaAdministrativa", SqlDbType.VarChar, this.sNoReferenciaAdministrativa);
                objConexion.agregarParametroSP("@sNoReferenciaOperativa", SqlDbType.VarChar, this.sNoReferenciaOperativa);
                objConexion.agregarParametroSP("@sAduana", SqlDbType.VarChar, this.sAduana);
                objConexion.agregarParametroSP("@sPatente", SqlDbType.VarChar, this.sPatente);
                objConexion.agregarParametroSP("@sPedimento", SqlDbType.VarChar, this.sPedimento);
                objConexion.agregarParametroSP("@sTipoOperacion", SqlDbType.VarChar, this.sTipoOperacion);
                objConexion.agregarParametroSP("@sTipoReferencia", SqlDbType.VarChar, this.sTipoReferencia);
                objConexion.agregarParametroSP("@sCvePedimento", SqlDbType.VarChar, this.sCvePedimento);
                objConexion.agregarParametroSP("@sRFCClientePrimario", SqlDbType.VarChar, this.sRFCClientePrimario);
                objConexion.agregarParametroSP("@sIdPlantaClientePrimario", SqlDbType.VarChar, this.sIdPlantaClientePrimario);
                objConexion.agregarParametroSP("@sRFCClienteSecundario", SqlDbType.VarChar, this.sRFCClienteSecundario);
                objConexion.agregarParametroSP("@sIdPlantaClienteSecundario", SqlDbType.VarChar, this.sIdPlantaClienteSecundario);
                objConexion.agregarParametroSP("@sFechaAlta", SqlDbType.DateTime, this.sFechaAlta);
                objConexion.agregarParametroSP("@iIdLogCarga", SqlDbType.VarChar, this.iIdLogCarga.ToString());
                objConexion.agregarParametroSP("@sEstatusReferencia", SqlDbType.VarChar, this.sEstatusReferencia.ToString());
                objConexion.agregarParametroSP("@sTipoMaterial", SqlDbType.VarChar, this.sTipoMaterial.ToString());
                objConexion.agregarParametroSP("@sNombreEC", SqlDbType.VarChar, this.sNombreEC.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] != "1")
                {
                    //Se retorna el mensaje de error
                    objWsReferencia.lsErrores.Add("Id referencia: " + sIdReferencia + ". Error al integrar la referencia en BD. Mensaje: " + sResOut[0]);
                    //Se guarda historial errores
                    objReferencia.fn_GuardarHistorialReferencia(this.sIdReferencia, this.sNoReferenciaAdministrativaMatriz, this.sNoReferenciaOperativaMatriz, this.sNoReferenciaAdministrativa, this.sNoReferenciaOperativa,
                    this.sAduana, this.sPatente, this.sPedimento, this.sTipoOperacion, this.sTipoReferencia, this.sCvePedimento, this.sRFCClientePrimario,
                    this.sIdPlantaClientePrimario, this.sRFCClienteSecundario, this.sIdPlantaClienteSecundario, this.sFechaAlta, sInstancia, "1", this.sEstatusReferencia, "Id referencia: " + sIdReferencia + ". Error al integrar la referencia en BD. Mensaje: " + sResOut[0], this.sTipoMaterial,
                    this.sNombreEC);
                    //Se incrementa contador erroneas
                    objWsReferencia.iTotalErrores++;
                }
                else
                {
                    if (sResOut[1] == "1")
                        //Se incrementa cantidad actualizadas
                        objWsReferencia.iTotalActualizadas++;
                    //Se incrementa cantidad correctas
                    objWsReferencia.iTotalCorrectas++;
                    //Se guarda historial errores                   
                    objReferencia.fn_GuardarHistorialReferencia(this.sIdReferencia, this.sNoReferenciaAdministrativaMatriz, this.sNoReferenciaOperativaMatriz, this.sNoReferenciaAdministrativa, this.sNoReferenciaOperativa,
                    this.sAduana, this.sPatente, this.sPedimento, this.sTipoOperacion, this.sTipoReferencia, this.sCvePedimento, this.sRFCClientePrimario,
                    this.sIdPlantaClientePrimario, this.sRFCClienteSecundario, this.sIdPlantaClienteSecundario, this.sFechaAlta, sInstancia, "2", this.sEstatusReferencia, "Referencia agregada correctamente.", this.sTipoMaterial,
                    this.sNombreEC);
                    // Se verifica existencia del pedimento en SAII
                    // se instancia clase pedimento
                    Pedimento objPedimento = new Pedimento();
                    // Se pasa el objeto de detalle PCC para obtener la referencia
                    objPedimento.fn_ValidarInfoPedimento(this.sNoReferenciaAdministrativa, this.sNoReferenciaOperativa);
                }
            }
            catch (Exception ex)
            {
                string sError;
                if (ex.ToString().Contains("time out"))
                {
                    sError = " El tiempo de espera de conexión se ha sobrepasado, te sugerimos volver a enviar la referencia en un momento";
                }
                else
                {
                    sError = " Ocurrió un error inesperado al guardar la referencia, favor de comunicarse con el administrador";
                }
                //Se captura el error
                objWsReferencia.lsErrores.Add(sError);
                //Se guarda historial errores
                objReferencia.fn_GuardarHistorialReferencia(this.sIdReferencia, this.sNoReferenciaAdministrativaMatriz, this.sNoReferenciaOperativaMatriz, this.sNoReferenciaAdministrativa, this.sNoReferenciaOperativa,
                    this.sAduana, this.sPatente, this.sPedimento, this.sTipoOperacion, this.sTipoReferencia, this.sCvePedimento, this.sRFCClientePrimario,
                    this.sIdPlantaClientePrimario, this.sRFCClienteSecundario, this.sIdPlantaClienteSecundario, this.sFechaAlta, sInstancia, "1", this.sEstatusReferencia, ex.Message, this.sTipoMaterial,
                    this.sNombreEC);
            }
        }
    }
    #endregion


    /// <summary>
    /// Método para validar si existe el tipo de material
    /// </summary>
    /// <param name="sCve"></param>
    /// <returns></returns>
    private bool fn_ValidarTipoMaterial(string sCve)
    {
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        //Se crea la consulta
        string sQuery = "select count(idTipoMaterial) from cTipoMaterial where cveLogistica='" + sCve + "'";
        //Se ejecuta la consulta
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se valida la consulta
        if (int.Parse(sRes[1]) > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    #region fn_ObtenerEstatusReferencia
    /// <summary>
    /// Métodp para verificar el estatus que se encuentra la referencia
    /// </summary>
    /// <param name="sUsuario"></param>
    /// <param name="sContrasenia"></param>
    /// <param name="sRefAdministrativa"></param>
    /// <param name="sRefOperativa"></param>
    /// <returns></returns>
    [WebMethod]
    public string[] fn_ObtenerEstatusReferencia(string sUsuario, string sContrasenia, string sRefAdministrativa, string sRefOperativa, string sInstancia)
    {
        //Se instancia la clase de expresion
        ExpresionRegular objExpresionRegular = new ExpresionRegular();
        //Se crea el arreglo que se devolvera
        string[] sRespuesta;
        //Se crea la observacion
        string sObservacion = "";
        //Se crea el error
        string sError = "111";
        //Se crea la variable con el estatus
        string sEstatus = "0";
        int iCont = 0;

        try
        {
            //Se valida el usuario y la contraseña
            if (fn_ValidarUsuarioContraseniaConsulta(sUsuario, sContrasenia))
            {
                //Se quitan los espacios en blanco de inicio y fin
                sRefAdministrativa = sRefAdministrativa.Trim();
                //Valida formato sNoReferenciaAdministrativa
                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, sRefAdministrativa, "^[a-zA-Z0-9/]+$", 1, 15, "sRefAdministrativa: debe ser una cadena alfanumerica, no vacía, máximo 15 caracteres, sin caracteres especiales solo / | ");
                //valida la respuesta
                if (!objExpresionRegular.bError)
                {
                    iCont += 1;
                    sObservacion += objExpresionRegular.sMensaje;
                }

                //Se quitan los espacios en blanco de inicio y fin
                sRefOperativa = sRefOperativa.Trim();
                // Valida formato sNoReferenciaOperativa
                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, sRefOperativa, "^[\\d\\w\\s/-]*$", 1, 30, "sRefOperativa: es una cadena en mayusculas, no acepta caracteres especiales excepto _ - /. | ");
                // Valida la respuesta
                if (!objExpresionRegular.bError)
                {
                    iCont += 1;
                    sObservacion += objExpresionRegular.sMensaje;
                }

                //Valida si no hay error en el formato
                if (iCont == 0)
                {
                    //Se instancia la clase de conexion
                    Conexion objConexion = new Conexion();
                    //Se crea la query
                    string sQuery = "select count(idSubReferencia) from tSubReferencia where refAdministrativa='" + sRefAdministrativa + "' and refOperativa='" + sRefOperativa + "'";
                    //Valida si existe la referencia
                    string[] sResOut = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                    //Se valida si se ejecuto correctamente
                    if (sResOut[0] == "1")
                    {
                        //Se valida si existe la referencia
                        if (int.Parse(sResOut[1]) > 0)
                        {
                            //Una vez que se valido que si existe, se devuelve el estatus
                            sQuery = "select convert(varchar(50),ts.idEstatusReferencia) +','+(select ce.nomEstatusReferencia from cEstatusReferencia ce where ce.idEstatusReferencia=ts.idEstatusReferencia) " +
                                "from tSubReferencia ts where refAdministrativa='" + sRefAdministrativa + "' and refOperativa='" + sRefOperativa + "'";
                            //Se ejecuta la consulta
                            sResOut = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                            //Se valida que se ejecutó correctamente
                            if (sResOut[0] == "1")
                            {
                                string[] sValor = sResOut[1].Split(',');
                                //Se asigna el estatus
                                sEstatus = sValor[0];
                                sObservacion = sValor[1];
                                sError = "111";
                            }
                            else
                            {
                                sObservacion = "Ocurrió un error en la consulta, favor de contactar al administrador o esperar...";
                                sError = "222";
                            }
                        }
                        else
                        {
                            sObservacion = "La referencia no existe";
                            sError = "222";
                        }
                    }
                    else
                    {
                        sObservacion = "Ocurrió un error en la consulta, favor de contactar al administrador o esperar...";
                        sError = "222";
                    }
                }
                else
                {
                    sError = "222";
                }

            }
            else
            {
                sObservacion = "El usuario o la contraseña son incorrectos";
                sError = "222";
            }
        }
        catch (Exception ex)
        {
            sObservacion = "Ocurrió un error inesperado (" + ex.Message.ToString() + ")";
            sError = "222";
        }
        //Se registra en el log
        fn_GuardarLogConsulta(sRefAdministrativa, sRefOperativa, sInstancia, sObservacion, sError);

        //Se asignan los valores a devolver
        sRespuesta = new string[3];
        sRespuesta[0] = sError;
        sRespuesta[1] = sEstatus;
        sRespuesta[2] = sObservacion;

        //Se regresa el resultado
        return sRespuesta;
    }
    #endregion

    #region fn_ValidarUsuarioContraseniaConsulta
    /// <summary>
    /// Método para validar el usuario y la contraseña de la consulta de la  referencia
    /// </summary>
    /// <param name="sUsuario"></param>
    /// <param name="sContrasenia"></param>
    /// <returns></returns>
    public bool fn_ValidarUsuarioContraseniaConsulta(string sUsuario, string sContrasenia)
    {
        //Consula para obtener datos
        string sQuery = "SELECT usuario, contrasenia FROM tWebService WHERE idWebService=" + 1;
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
                if (sUsuario.Equals(secUsuario.DesEncriptar()) && sContrasenia.Equals(secContrasenia.DesEncriptar()))
                {
                    //Se retorna éxito
                    return true;
                }
                else
                {
                    //Se retorna error
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        else
        {//Se retorna error
            return false;
        }
    }
    #endregion

    #region fn_GuardarLogConsulta
    /// <summary>
    /// Método para guardar el log
    /// </summary>
    /// <param name="sUsuario"></param>
    /// <param name="sContrasenia"></param>
    /// <param name="sRefAdministrativa"></param>
    /// <param name="sRefOperativa"></param>
    /// <param name="sInstancia"></param>
    /// <param name="sObservacion"></param>
    public void fn_GuardarLogConsulta(string sRefAdministrativa, string sRefOperativa, string sInstancia, string sObservacion, string sError)
    {
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        //Se crea la Query
        string sQuery = "insert into tLogConsultaEstatusReferencia(refAdministrativa,refOperativa,instancia,estatusConsulta,observacion,fecha)" +
                        "values('" + sRefAdministrativa + "', '" + sRefOperativa + "', '" + sInstancia + "', '" + sError + "', '" + sObservacion + "', getdate())";
        //Se ejecuta la consulta
        objConexion.ejecutarComando(sQuery);
    }
    #endregion

    #region fn_CierreOperativo
    /// <summary>
    /// Método para realizar el cierre operativo de las referencias
    /// </summary>
    /// <returns></returns>
    [WebMethod]
    public string[] fn_CierreOperativo(string sUsuario, string sContrasenia, string sInstancia, string sRefAdministrativa, string sRefOperativa, string sGuia, string sFechaCierre)
    {
        string[] sRespuesta = new string[2];
        //Se valida el usuario y la contraseña
        UsuarioWs objUsuarioWS = new UsuarioWs();
        //Se instancia la clase
        ReferenciaWs objReferenciaWS = new ReferenciaWs();
        objUsuarioWS.sUsuario = sUsuario;
        objUsuarioWS.sContrasenia = sContrasenia;
        if (objUsuarioWS.fn_ValidarUsuarioContrasenia(objUsuarioWS))
        {
            if (sFechaCierre != null && sFechaCierre != "")
            {
                //Se valida que la referencia exista
                if (objReferenciaWS.fn_ValidaReferenciaExiste(0, sRefAdministrativa, sRefOperativa))
                {
                    //Se valida que se realice el cierre
                    if (objReferenciaWS.fn_CerrarReferencia(sInstancia, sRefAdministrativa, sRefOperativa, sGuia, sFechaCierre))
                    {
                        sRespuesta[0] = "111";
                        sRespuesta[1] = "La referencia " + sRefOperativa + " se guardó el cierre correctamente";
                    }
                    else
                    {
                        sRespuesta[0] = "222";
                        sRespuesta[1] = "Ocurrio un error al actualizar, favor de contactar al administrador";
                    }
                }
                else
                {
                    sRespuesta[0] = "222";
                    sRespuesta[1] = "La referencia no existe";
                }
            }
            else
            {
                sRespuesta[0] = "222";
                sRespuesta[1] = "La fecha de cierre no puede estar vacía";
            }
        }
        else
        {
            sRespuesta[0] = "222";
            sRespuesta[1] = "El usuario o la contraseña son incorrectos";
        }

        fn_LogCierreReferencia(sInstancia, sRefAdministrativa, sRefOperativa, sFechaCierre, sGuia, sRespuesta[1].ToString());

        return sRespuesta;
    }
    #endregion

    #region fn_LogCierreReferencia
    /// <summary>
    /// Metodo para guardar el log del cierre
    /// </summary>
    /// <param name="sInstancia"></param>
    /// <param name="sRefAdministrativa"></param>
    /// <param name="sRefOperativa"></param>
    /// <param name="sFechaCierre"></param>
    /// <param name="sGuia"></param>
    /// <param name="sMensaje"></param>
    public void fn_LogCierreReferencia(string sInstancia, string sRefAdministrativa, string sRefOperativa, string sFechaCierre, string sGuia, string sMensaje)
    {
        try
        {
            //Se crea la instancia de la clase
            Conexion objConexion = new Conexion();
            //Se crea la consulta
            string sQuery = "insert into tLogRegistroCierreReferencia(instancia,refAdministrativa,refOperativa,fechaCierre,guia,fechaRecepcion,observacion)" +
                            "values('" + sInstancia + "', '" + sRefAdministrativa + "', '" + sRefOperativa + "', '" + sFechaCierre + "', '" + sGuia + "', GETDATE(),'" + sMensaje + "')";
            string sRes = objConexion.ejecutarComando(sQuery);
        }
        catch
        {

        }
    }
    #endregion

    #region VALIDAR GASTOS EN REFERENCIA A CANCELAR
    /// <summary>
    /// Valida que la referencia que se va a cancelar no tenga gastos asignados para permitirlo.
    /// </summary>
    /// <param name="sRefOperativa">Referencia Operativa.</param>
    /// <returns>Resultado: iResultado= 1-Cuando se puede cancelar,  0-Cuando no se puede cancelar. </returns>
    private Resultado fn_ValidarCancelaReferencia(string sRefOperativa)
    {
        Resultado oResultado = new Resultado();
        try
        {
            Conexion objConexion = new Conexion();
            string sQuery = @"SELECT COUNT(refOperativa) FROM tSubReferencia WHERE refOperativa='" + sRefOperativa + "'";
            string[] sRes;
            sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (int.Parse(sRes[1]) > 0)
            {
                sQuery = @"SELECT COUNT(tsr.refOperativa) FROM tSubReferencia tsr
                                INNER JOIN tSolicitudTransferencia tst
	                                ON tst.idSubreferencia=tsr.idSubReferencia
                                WHERE refOperativa='" + sRefOperativa + "' AND tst.idEstatusSolicitudTrans!=5";
                sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                if (int.Parse(sRes[1]) < 1)
                {
                    sQuery = @"SELECT COUNT(tsr.refOperativa) FROM tSubReferencia tsr
                                    INNER JOIN tFactura tf 
	                                    ON tf.idSubReferencia=tsr.idSubReferencia
                                    WHERE refOperativa='" + sRefOperativa + "'";
                    sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                    if (int.Parse(sRes[1]) < 1)
                    {
                        sQuery = @"SELECT COUNT(tsr.refOperativa) FROM tSubReferencia tsr
                                        INNER JOIN tImpuesto ti
	                                        ON ti.idSubreferenciaN=tsr.idSubReferencia
                                        WHERE refOperativa='" + sRefOperativa + "'";
                        sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                        if (int.Parse(sRes[1]) < 1)
                        {
                            oResultado.iResultado = 1;
                            oResultado.sMensaje = "La referencia no tiene gastos, por lo que puede cancelarse.";
                        }
                        else
                        {
                            oResultado.iResultado = 0;
                            oResultado.sMensaje = "La referencia cuenta con gastos, no puede contener un estatus 0 de Cancelada";
                        }
                    }
                    else
                    {
                        oResultado.iResultado = 0;
                        oResultado.sMensaje = "La referencia cuenta con gastos, no puede contener un estatus 0 de Cancelada";
                    }
                }
                else
                {
                    oResultado.iResultado = 0;
                    oResultado.sMensaje = "La referencia cuenta con gastos, no puede contener un estatus 0 de Cancelada";
                }
            }
            else
            {
                oResultado.iResultado = 0;
                oResultado.sMensaje = "La referencia aún no se encuentra registrada y no puede contener un estatus 0 de Cancelada";
            }
        }
        catch (Exception ex)
        {
            oResultado.iResultado = 0;
            oResultado.sMensaje = " Ocurrió un error inesperado al verificar los gastos de la referencia para permitir el estatus 0 de Cancelada, favor de comunicarse con el administrador";
        }
        return oResultado;
    }
    #endregion
}
