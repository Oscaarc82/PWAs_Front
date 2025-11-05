using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.Web;
using System.Data;

/// <summary>
/// Descripción breve de Expediente
/// </summary>
public class Expediente
{
    public string sFolioPedimento { set; get; }
    public int iIdAduana { set; get; }
    public string sAduana { set; get; }
    public int iIdPatente { set; get; }
    public string sPatente { set; get; }
    public string sPedimento { set; get; }
    public string sFechaPago { set; get; }
    public DateTime dtFechaPago { set; get; }
    public string sNombreArchivoDescargaZIP { set; get; }
    public int iIdEtiqueta { set; get; }
    public string sNombreArchivo { set; get; }
    public byte[] aArchivoBytes { set; get; }
    public string sNombreArchivoDescarga { set; get; }
    private bool bContingencia { get; set; }
    private string sNoFactura { get; set; }//fechaInicio, fechaFin, idCliente, bBuscarFechaPago
    private string sfechaInicio { get; set; }
    private string sfechaFin { get; set; }
    private string iIdCliente { get; set; }
    private string sBuscarFechaPago { get; set; }
    private int iComplementoNAD { get; set; }
    private int iIdDocumento { get; set; }
    private string sUsuario { get; set; }
    private string sPassword { get; set; }
    private string sSummaryBilly { get; set; }
    private string sFactura { get; set; }
    private decimal dTotalFactura  { get; set; }
    private decimal dAnticipoFactura { get; set; }
    private decimal dSaldoFactura { get; set; }
    private string sMoneda  { get; set; }
    public string sUuid { get; set; }
    private DateTime dtFechaFactura { get; set; }
    private static string sUser= "NADSI.Qro";
    private static string sPass = "6s#G8$ztAguJ9UXJvMjAyMkp1bjI3";
    public Expediente()
    {
        bContingencia = true;
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }
    // Enviar la información de los Expedientes correspondiente 
    // 7 - CUENTA DE GASTOS NAD.
    // 16- CUENTA DE GASTOS TERCEROS.

    #region EnviarExpedienteWS
    /// <summary>
    /// Método que permite enviar los expedientes correspondientes de un pedimento en una cuenta facturada
    /// </summary>
    /// <param name="iNumeroDias">Cantidad de dias que se resta la fecha actual</param>
    /// <returns></returns>
    public Resultado EnviarExpedienteWS(int iNumeroDias)
    {
        // se crea la tabla para almacenar la consulta de los expedientes a enviar
        DataTable dt_Pedimentos;
        int dtHora = DateTime.Now.Hour;
        
        //Se instancia la clase
        Conexion oConexion = new Conexion();

        // se consulta en la base de datos solo los resultados con bEjecutado=0
        string sQuery = "select fechaInicio, fechaFin, idCliente, bBuscarFechaPago,aduana,patente,pedimento,idFechaProgramada from tFechaProgramada where bEjecutado = 0;";
        dt_Pedimentos = oConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        //Se valida si hay resultados de busqueda, de no ser asi significa que es el recorrido del dia

        if (dt_Pedimentos.Rows.Count > 0)
        {
            //RECORRIDO POR DATOS EN FECHAS PROGRAMADAS
            return fn_EnviarExpedientePorPedimento(dt_Pedimentos);
        }
        else if (dtHora == 1 || dtHora == 2 || dtHora == 3)
        {
            //RECORRIDO DEL DIA PRUEBA DE PEDIMENTO POR PEDIMENTO
            return fn_EnviarExpedienteDiaPedimento(iNumeroDias);
        }
        else if(dtHora == 5 || dtHora == 6)
        {
            return fn_EnviarExpedientesRezagados();
        }
        else
        {
            //RECORRIDO DEL DIA
            return fn_EnviarExpedientePorHora(iNumeroDias); //***Metodo para enviar expedientes por hora****
        }
    }

    #endregion

    #region EXPEDIENTE POR DIA
    /// <summary>
    /// Método que permite enviar las cuentas que se hayan facturado por dia
    /// </summary>
    /// <param name="iNumeroDias"></param>
    /// <returns></returns>
    private Resultado fn_EnviarExpedientePorDia(int iNumeroDias)
    {
        //Se obtiene el dia de ejecucion
        DateTime dtHoy = new DateTime();
        dtHoy = DateTime.Now;
        //Se instancia la clase
        Expediente objExpediente = new Expediente();
        Resultado objResultado = new Resultado();

        //comprueba si es la instancia de pruebas
        string sRuta = HttpContext.Current.Request.Url.ToString();
        //Se asignan las fechas
        objExpediente.sfechaInicio = dtHoy.AddDays(-iNumeroDias).ToString("yyyy-MM-dd"); // Se establece el rango de envio con el día anterior.
        objExpediente.sfechaFin = dtHoy.AddDays(-iNumeroDias + 1).ToString("yyyy-MM-dd");
        try
        {
            //inicia el proceso para ir recuperando los docuentos de cada expediente (PDF,XML)
            List<Expediente> lstExpediente = new List<Expediente>();
            lstExpediente = ObtenerExpedienteWS(objExpediente.sfechaInicio, objExpediente.sfechaFin, "0", false, "", "", "", 2, "0");

            //Se recorren los expedientes que van a enviar   
            foreach (Expediente oExpediente in lstExpediente)
            {
                //Se valida la ruta de carga de datos
                if (sRuta.Contains("/nadsi_prepro/"))//PRUEBAS
                {
                    //Se instancia el servicio Web
                    ServiceEEConcorPruebas.ServiceEEConcorClient oServiceEEConcor = new ServiceEEConcorPruebas.ServiceEEConcorClient();
                    oServiceEEConcor.ClientCredentials.UserName.UserName = "EE.ERP";
                    oServiceEEConcor.ClientCredentials.UserName.Password = "eEt2R&m7wTUE2]+ZUGRqd]puG?_G+nf.RrH@KWj";
                    ServiceEEConcorPruebas.CCargarDocumento oCargarDocumento = new ServiceEEConcorPruebas.CCargarDocumento();
                    ServiceEEConcorPruebas.ResponseCargarDocumento oResponseCargarDocumento = new ServiceEEConcorPruebas.ResponseCargarDocumento();

                    //Se asignan los parametros
                    oCargarDocumento.Patente = oExpediente.sPatente;
                    oCargarDocumento.CveAduanaDespacho = oExpediente.sAduana;
                    oCargarDocumento.Pedimento = oExpediente.sPedimento;
                    oCargarDocumento.FechaPago = oExpediente.dtFechaPago;
                    oCargarDocumento.NombreArchivoDescargaZip = oExpediente.sNombreArchivoDescargaZIP;
                    oCargarDocumento.IDEtiqueta = oExpediente.iIdEtiqueta;
                    oCargarDocumento.NombreDeArchivo = oExpediente.sNombreArchivo;
                    oCargarDocumento.ContenidoArchivoBytes = oExpediente.aArchivoBytes;
                    oCargarDocumento.NombreArchivoDescarga = oExpediente.sNombreArchivoDescarga;
                    //Datos Opcionales
                    oCargarDocumento.Edocument = null;
                    oCargarDocumento.Comentarios = null;
                    try
                    {
                        //Se carga el documento
                        oResponseCargarDocumento = oServiceEEConcor.CargarDocumento(oCargarDocumento);
                        // Código - 111: Devuelve mensaje “Operación completada correctamente.”
                        // Código - 222: Devuelve mensaje de información(Validaciones, fin de procesos, etc.)
                        if (oResponseCargarDocumento._ResponseCode == 111)
                        {
                            objResultado.iResultado = 1;
                            objResultado.sMensaje = oResponseCargarDocumento._ResponseMessage;
                        }
                        else
                        {
                            objResultado.iResultado = 2;
                            objResultado.sMensaje = oResponseCargarDocumento._ResponseMessage;
                        }
                    }
                    catch (Exception ex)
                    {
                        objResultado.iResultado = 2;
                        objResultado.sMensaje = ex.Message;
                    }

                }
                else
                {
                    //Se instancia el servicio
                    ServiceEEConcor.ServiceEEConcorClient oServiceEEConcor = new ServiceEEConcor.ServiceEEConcorClient();
                    oServiceEEConcor.ClientCredentials.UserName.UserName = "NADSI.Qro";
                    oServiceEEConcor.ClientCredentials.UserName.Password = "6s#G8$ztAguJ9UXJvMjAyMkp1bjI3";
                    ServiceEEConcor.CCargarDocumento oCargarDocumento = new ServiceEEConcor.CCargarDocumento();
                    ServiceEEConcor.ResponseCargarDocumento oResponseCargarDocumento = new ServiceEEConcor.ResponseCargarDocumento();

                    //Se asignan los parametros
                    oCargarDocumento.Patente = oExpediente.sPatente;
                    oCargarDocumento.CveAduanaDespacho = oExpediente.sAduana;
                    oCargarDocumento.Pedimento = oExpediente.sPedimento;
                    oCargarDocumento.FechaPago = oExpediente.dtFechaPago;
                    oCargarDocumento.NombreArchivoDescargaZip = oExpediente.sNombreArchivoDescargaZIP;
                    oCargarDocumento.IDEtiqueta = oExpediente.iIdEtiqueta;
                    oCargarDocumento.NombreDeArchivo = oExpediente.sNombreArchivo;
                    oCargarDocumento.ContenidoArchivoBytes = oExpediente.aArchivoBytes;
                    oCargarDocumento.NombreArchivoDescarga = oExpediente.sNombreArchivoDescarga;
                    //Datos Opcionales
                    oCargarDocumento.Edocument = null;
                    oCargarDocumento.Comentarios = null;
                    try
                    {
                        //Se carga el archivo
                        oResponseCargarDocumento = oServiceEEConcor.CargarDocumento(oCargarDocumento);
                        // Código - 111: Devuelve mensaje “Operación completada correctamente.”
                        // Código - 222: Devuelve mensaje de información(Validaciones, fin de procesos, etc.)
                        if (oResponseCargarDocumento._ResponseCode == 111)
                        {
                            objResultado.iResultado = 1;
                            objResultado.sMensaje = oResponseCargarDocumento._ResponseMessage;
                        }
                        else
                        {
                            objResultado.iResultado = 2;
                            objResultado.sMensaje = oResponseCargarDocumento._ResponseMessage;
                        }
                    }
                    catch (Exception ex)
                    {
                        objResultado.iResultado = 2;
                        objResultado.sMensaje = ex.Message;
                    }
                }
                //Se registra en el log si no existe el registro
                fn_GuardarLogPorDia(oExpediente.sAduana, oExpediente.sPatente, oExpediente.sPedimento, objExpediente.sfechaInicio, objExpediente.sfechaFin, "El expediente se envió con éxito.");
            }

            //Se validan los errores
            if (lstExpediente.Count > 0)
            {
                objResultado.sMensaje = "El expediente se envió con éxito.";
                objResultado.iResultado = 1;
            }
            else
            {
                objResultado.iResultado = 0;
                objResultado.sMensaje = "No existen archivos en el periodo seleccionado.";
            }
        }
        catch (Exception ex)
        {
            objResultado.iResultado = 0;
            objResultado.sMensaje = "Ocurrió un error al enviar los expedientes";
        }
        return objResultado;
    }
    #endregion

    #region EXPEDIENTE POR PEDIMENTO
    /// <summary>
    /// Método que permite enviar los expedientes de un pedimento que se registra en BD
    /// </summary>
    /// <param name="dtbPedimentos"></param>
    /// <returns></returns>
    private Resultado fn_EnviarExpedientePorPedimento(DataTable dtbPedimentos)
    {
        //Se instancia la clase
        Resultado objResultado = new Resultado();
        //Se instancia la conexion
        Conexion objConexion = new Conexion();
        // se recorre cada una de las filas de la tabala
        foreach (DataRow pedimento in dtbPedimentos.Rows)
        {
            string dtHoy = DateTime.Now.ToString("yyyy-MM-dd");

            // se crea un nuevo expediente 
            Expediente objExpediente = new Expediente();
            objExpediente.sfechaInicio = dtHoy;
            objExpediente.sfechaFin = dtHoy;
            objExpediente.iIdCliente = "0";
            objExpediente.sAduana = pedimento[4].ToString();
            objExpediente.sPatente = pedimento[5].ToString();
            objExpediente.sPedimento = pedimento[6].ToString();
            string sIdFechaprogramada = pedimento[7].ToString();
            List<string> lstFacturasenviadas = new List<string>();
            int errores = 0;
            int enviados = 0;
            string observacion = "";
            string sNofacturasLog = "";
            string idLogExpediente = "0";

            //inicia el proceso para buscar los valores de iIdAduana, iIdPatente
            List<Expediente> lstExpedientes = new List<Expediente>();
            string[] aAtributos = new string[] { "sFolioPedimento", "iIdAduana", "iIdPatente", "sAduana", "sPatente", "sPedimento", "sFechaPago" };

            string sQuery = @"SELECT ca.aduana + '-' + cp.patente + '-' + ts.pedimento as sFolioPedimento, 
                            ts.idAduana as iIdAduana, ts.idPatente as iIdPatente, 
                            ca.aduana as sAduana, cp.patente as sPatente, ts.pedimento as sPedimento,
                            FORMAt(tp.fechaPago,'yyyy-MM-dd') as sFechaPago
                            FROM tFacturaTimbrador tf 
                            inner join tOrdenVenta tov on tf.folioOVNADSI = tov.folioOrdenVenta
                            inner join tFolioTransitorioSubReferencia tfts on tov.idFolioTransitorio = tfts.idFolioTransitorio
                            inner join tSubReferencia ts on tfts.idSubReferencia = ts.idSubReferencia
                            inner join cAduana ca on ts.idAduana = ca.idAduana
                            inner join cPatente cp on ts.idPatente = cp.idPatente
                            inner join tPedimento tp on (ts.idAduana = tp.idAduana
			                            and ts.idPatente = tp.idPatente
			                            and ts.pedimento = tp.pedimento)
                            where ca.aduana='" + objExpediente.sAduana + "' and cp.patente='"+objExpediente.sPatente+"'"+
                            " and tp.pedimento in('" + objExpediente.sPedimento + "') and tp.fechaPago is not null "+
                            " group by ca.aduana, cp.patente, ts.pedimento,ts.idAduana, ts.idPatente,tp.fechaPago";
            objConexion.ejecutaRecuperaObjetoLista<Expediente>(sQuery, aAtributos, lstExpedientes);
            
            //Se registra en el log el pedimento
            idLogExpediente = fn_GuardarLogBD(objExpediente.sAduana, objExpediente.sPatente, objExpediente.sPedimento, objExpediente.iIdCliente, objExpediente.sfechaInicio, objExpediente.sfechaFin);

            if (lstExpedientes.Count > 0)
            {
                try
                {
                    List<Expediente> lstExpediente = new List<Expediente>();
                    //lstExpediente = ObtenerExpedienteWS(objExpediente.sfechaInicio, objExpediente.sfechaFin, objExpediente.iIdCliente, bBuscarFechaPago, objExpediente.sAduana, objExpediente.sPatente, objExpediente.sPedimento, iTipo, idLogExpediente);
                    lstExpediente = ObtenerExpedienteS3(lstExpedientes[0].iIdAduana, lstExpedientes[0].sAduana, lstExpedientes[0].iIdPatente, lstExpedientes[0].sPatente, lstExpedientes[0].sPedimento, lstExpedientes[0].sFolioPedimento, lstExpedientes[0].sFechaPago, idLogExpediente);

                    //Se recorre la lista de cada expediente para ser enviados el servicio en concor
                    foreach (Expediente oExpediente in lstExpediente)
                    {
                        //comprueba si es la instancia de pruebas
                        string sRuta = HttpContext.Current.Request.Url.ToString();
                        //Se valida la instancia a donde se cargara el archivo
                        if (sRuta.Contains("/nadsi_prepro/"))
                        {
                            // pruebas------------------------------------------------------------------------------------------------------------------------
                            ServiceEEConcorPruebas.ServiceEEConcorClient oServiceEEConcor = new ServiceEEConcorPruebas.ServiceEEConcorClient();
                            oServiceEEConcor.ClientCredentials.UserName.UserName = "EE.ERP";
                            oServiceEEConcor.ClientCredentials.UserName.Password = "eEt2R&m7wTUE2]+ZUGRqd]puG?_G+nf.RrH@KWj";
                            ServiceEEConcorPruebas.CCargarDocumento oCargarDocumento = new ServiceEEConcorPruebas.CCargarDocumento();
                            ServiceEEConcorPruebas.ResponseCargarDocumento oResponseCargarDocumento = new ServiceEEConcorPruebas.ResponseCargarDocumento();
                            // pruebas------------------------------------------------------------------------------------------------------------------------
                            // DateTime dtFecha = new DateTime(2017, 07, 28);
                            // 28 / 07 / 2017  -- 1669 - 430 - 7008583 - "16694307008583.zip"
                            oCargarDocumento.Patente = oExpediente.sPatente;
                            oCargarDocumento.CveAduanaDespacho = oExpediente.sAduana;
                            oCargarDocumento.Pedimento = oExpediente.sPedimento;
                            oCargarDocumento.FechaPago = oExpediente.dtFechaPago;
                            oCargarDocumento.NombreArchivoDescargaZip = oExpediente.sNombreArchivoDescargaZIP;
                            oCargarDocumento.IDEtiqueta = oExpediente.iIdEtiqueta;
                            oCargarDocumento.NombreDeArchivo = oExpediente.sNombreArchivo;
                            oCargarDocumento.ContenidoArchivoBytes = oExpediente.aArchivoBytes;
                            oCargarDocumento.NombreArchivoDescarga = oExpediente.sNombreArchivoDescarga;
                            //Datos Opcionales
                            oCargarDocumento.Edocument = null;
                            oCargarDocumento.Comentarios = null;

                            try
                            {
                                //Se asignan los datos enviados y se carga el archivo
                                enviados += 1;
                                oResponseCargarDocumento = oServiceEEConcor.CargarDocumento(oCargarDocumento);
                                // Código - 111: Devuelve mensaje “Operación completada correctamente.”
                                // Código - 222: Devuelve mensaje de información(Validaciones, fin de procesos, etc.)
                                if (oResponseCargarDocumento._ResponseCode == 111)
                                {
                                    //Se asigna el resultado
                                    objResultado.iResultado = 1;
                                    objResultado.sMensaje = oResponseCargarDocumento._ResponseMessage;
                                    //Se registra en el log
                                    fn_RegistrarLogExpediente(oExpediente, objResultado.iResultado, objResultado.sMensaje, idLogExpediente);
                                    //Se agrega a la lista de facturas
                                    if (!lstFacturasenviadas.Contains(oExpediente.sNoFactura.ToString()))
                                    {
                                        lstFacturasenviadas.Add(oExpediente.sNoFactura.ToString());
                                    }
                                    fn_ActualizarEnvioArchivo(oExpediente.iIdDocumento, oExpediente.iIdEtiqueta);
                                }
                                else
                                {
                                    //Se asigna resultado y se registra en el log
                                    objResultado.iResultado = 2;
                                    objResultado.sMensaje = oResponseCargarDocumento._ResponseMessage;
                                    fn_RegistrarLogExpediente(oExpediente, objResultado.iResultado, objResultado.sMensaje, idLogExpediente);
                                    errores += 1;
                                }
                            }
                            catch (Exception ex)
                            {
                                //Se registra error en el log
                                objResultado.iResultado = 2;
                                objResultado.sMensaje = ex.Message;
                                fn_RegistrarLogExpediente(oExpediente, objResultado.iResultado, objResultado.sMensaje, idLogExpediente);
                                errores += 1;
                            }
                        }
                        else//PRODUCCION
                        {
                            //Se instancia el servicio
                            ServiceEEConcor.ServiceEEConcorClient oServiceEEConcor = new ServiceEEConcor.ServiceEEConcorClient();
                            oServiceEEConcor.ClientCredentials.UserName.UserName = "NADSI.Qro";
                            oServiceEEConcor.ClientCredentials.UserName.Password = "6s#G8$ztAguJ9UXJvMjAyMkp1bjI3";
                            ServiceEEConcor.CCargarDocumento oCargarDocumento = new ServiceEEConcor.CCargarDocumento();
                            ServiceEEConcor.ResponseCargarDocumento oResponseCargarDocumento = new ServiceEEConcor.ResponseCargarDocumento();

                            //Se agregan los parametros
                            oCargarDocumento.Patente = oExpediente.sPatente;
                            oCargarDocumento.CveAduanaDespacho = oExpediente.sAduana;
                            oCargarDocumento.Pedimento = oExpediente.sPedimento;
                            oCargarDocumento.FechaPago = oExpediente.dtFechaPago;
                            oCargarDocumento.NombreArchivoDescargaZip = oExpediente.sNombreArchivoDescargaZIP;
                            oCargarDocumento.IDEtiqueta = oExpediente.iIdEtiqueta;
                            oCargarDocumento.NombreDeArchivo = oExpediente.sNombreArchivo;
                            oCargarDocumento.ContenidoArchivoBytes = oExpediente.aArchivoBytes;
                            oCargarDocumento.NombreArchivoDescarga = oExpediente.sNombreArchivoDescarga;
                            oCargarDocumento.Usuario = "NADSI.Qro";
                            oCargarDocumento.Password = "6s#G8$ztAguJ9UXJvMjAyMkp1bjI3";
                            //Datos Opcionales
                            oCargarDocumento.Edocument = (oExpediente.iIdEtiqueta == 2031 ? oExpediente.sUuid.ToString() : null);
                            oCargarDocumento.Comentarios = null;
                            //ADICIONALES PARA FACTURAS NAD
                            if (oExpediente.iIdEtiqueta == 7)
                            {
                                oCargarDocumento.SummaryBilly = oExpediente.sSummaryBilly;
                                oCargarDocumento.Factura = oExpediente.sFactura;
                                oCargarDocumento.TotalFactura = oExpediente.dTotalFactura;
                                oCargarDocumento.AnticipoFactura = oExpediente.dAnticipoFactura;
                                oCargarDocumento.SaldoFactura = oExpediente.dSaldoFactura;
                                oCargarDocumento.Moneda = oExpediente.sMoneda;
                                oCargarDocumento.FechaFactura = oExpediente.dtFechaFactura;
                            }
                            else
                            {
                                oCargarDocumento.SummaryBilly = "";
                                oCargarDocumento.Factura = "";
                                oCargarDocumento.Moneda = "";
                                oCargarDocumento.FechaFactura = "";
                            }
                            try
                            {
                                //Se asignan los correctos y se carga el archivo
                                enviados += 1;
                                oResponseCargarDocumento = oServiceEEConcor.CargarDocumento(oCargarDocumento);
                                // Código - 111: Devuelve mensaje “Operación completada correctamente.”
                                // Código - 222: Devuelve mensaje de información(Validaciones, fin de procesos, etc.)
                                if (oResponseCargarDocumento._ResponseCode == 111)
                                {
                                    //Se asigna el resultado
                                    objResultado.iResultado = 1;
                                    objResultado.sMensaje = oResponseCargarDocumento._ResponseMessage;
                                    //Se registra en el log
                                    fn_RegistrarLogExpediente(oExpediente, objResultado.iResultado, objResultado.sMensaje, idLogExpediente);
                                    //Se asignan las facturas a la lista
                                    if (!lstFacturasenviadas.Contains(oExpediente.sNoFactura.ToString()))
                                    {
                                        lstFacturasenviadas.Add(oExpediente.sNoFactura.ToString());
                                    }
                                    fn_ActualizarEnvioArchivo(oExpediente.iIdDocumento, oExpediente.iIdEtiqueta);
                                }
                                else
                                {
                                    //Se asigna el resultado
                                    objResultado.iResultado = 2;
                                    objResultado.sMensaje = oResponseCargarDocumento._ResponseMessage;
                                    fn_RegistrarLogExpediente(oExpediente, objResultado.iResultado, objResultado.sMensaje, idLogExpediente);
                                    errores += 1;
                                }
                            }
                            catch (Exception ex)
                            {
                                //Se registra en el log el resultado si causa excepton
                                objResultado.iResultado = 2;
                                objResultado.sMensaje = ex.Message;
                                fn_RegistrarLogExpediente(oExpediente, objResultado.iResultado, objResultado.sMensaje, idLogExpediente);
                                errores += 1;
                            }

                        }
                    }

                    // si existen errores toma eltotal de enviados y cunatos de estos son errores
                    if (errores > 0)
                    {
                        observacion = "Enviados: " + enviados + " - Errores: " + errores;
                    }
                    else
                    {
                        // si nose envia ningun expedeinte lo registra 
                        if (lstExpediente.Count > 0)
                        {
                            observacion = "El expediente se envió con éxito.";
                        }
                        else
                        {
                            observacion = "No existen archivos en el periodo seleccionado.";
                        }
                    }

                    // se separa por (,) la lista de enviados correctamente con respuesta Código - 111
                    sNofacturasLog = string.Join(",", lstFacturasenviadas);
                    //Se inserta el log del expediente enviado
                    fn_GuardarCambioEstatus(sNofacturasLog, observacion, sIdFechaprogramada, idLogExpediente);
                }
                catch (Exception ex) //
                {
                    FaultException o = new FaultException(ex.Message);
                    objResultado.iResultado = 0;
                    objResultado.sMensaje = ex.Message;
                    string sMensaje = objResultado.sMensaje.Replace("'", "");
                    sNofacturasLog = string.Join(",", lstFacturasenviadas);
                    // se inserta el log del expediente enviado
                    fn_GuardarCambioEstatus(sNofacturasLog, ex.Message.ToString(), sIdFechaprogramada, idLogExpediente);
                }

            }
            else
            {
                objResultado.iResultado = 1;
                objResultado.sMensaje = "No se encontraron expedientes";
                // se inserta el log del expediente enviado
                fn_GuardarCambioEstatus(sNofacturasLog, objResultado.sMensaje, sIdFechaprogramada, idLogExpediente);
            }
        }// fin de foraech de la tabla de expedientes con la consuta en latabla tfechaprogramada 
        return objResultado;
    }
    #endregion

    #region LOGS REGISTROS
    /// <summary>
    /// Método para guardar el registro del pedimento en Base de Datos
    /// </summary>
    /// <param name="sAduana"></param>
    /// <param name="sPatente"></param>
    /// <param name="sPedimento"></param>
    /// <param name="iIdCliente"></param>
    /// <param name="sfechaInicio"></param>
    /// <param name="sfechaFin"></param>
    /// <returns></returns>
    private string fn_GuardarLogBD(string sAduana, string sPatente, string sPedimento, string iIdCliente, string sfechaInicio, string sfechaFin)
    {
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        //Variable para almacenar el id del log
        string idLogExpediente = "0";
        //Se llama al procedure
        string sRes = objConexion.generarSP("pa_GuardarLogExpediente", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            //Se pasan los parametros del SP
            objConexion.agregarParametroSP("@Aduana", SqlDbType.VarChar, sAduana);
            objConexion.agregarParametroSP("@Patente", SqlDbType.VarChar, sPatente);
            objConexion.agregarParametroSP("@Pedimento", SqlDbType.VarChar, sPedimento);
            objConexion.agregarParametroSP("@idCliente", SqlDbType.VarChar, iIdCliente);
            objConexion.agregarParametroSP("@fechainicio", SqlDbType.VarChar, sfechaInicio);
            objConexion.agregarParametroSP("@fechafin", SqlDbType.VarChar, sfechaFin);
            //Se ejecuta el SP
            sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
            if (sResOut[0] == "1")
            {
                if (sResOut.Length > 1)
                {
                    idLogExpediente = sResOut[1];
                }
            }
        }
        return idLogExpediente;
    }

    /// <summary>
    /// Función para guardar el pedimento que se mando por medio del log
    /// </summary>
    /// <param name="sAduana"></param>
    /// <param name="sPatente"></param>
    /// <param name="sPedimento"></param>
    /// <param name="sFechaCarga"></param>
    /// <param name="sFechaInicio"></param>
    /// <param name="sFechaFin"></param>
    private void fn_GuardarLogPorDia(string sAduana, string sPatente, string sPedimento, string sFechaInicio, string sFechaFin,string sObservacion)
    {
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        string sRes = objConexion.generarSP("pa_SOGuardarLogExpediente", 0);
        if (sRes == "1")
        {
            //Tipo 1, consulta por hora
            objConexion.agregarParametroSP("@sAduana", SqlDbType.VarChar, sAduana);
            objConexion.agregarParametroSP("@sPatente", SqlDbType.VarChar, sPatente);
            objConexion.agregarParametroSP("@sPedimento", SqlDbType.VarChar, sPedimento);
            objConexion.agregarParametroSP("@sObservacion", SqlDbType.VarChar, sObservacion);
            objConexion.agregarParametroSP("@fInicio", SqlDbType.VarChar, sFechaInicio);
            objConexion.agregarParametroSP("@fFin", SqlDbType.VarChar, sFechaFin);
            sRes=objConexion.ejecutarProc();
        }
        ////Se crea consulta para validar si no existe un registro en el log de ese pedimento
        ////en el mismo dia
        //string sQuery = @"select count(1) from tLogEnvioExpediente 
        //                where Aduana='" + sAduana + "' and Patente='" + sPatente + "' and Pedimento='" + sPedimento + @"'
        //                and convert(date,fecha)='" + sFechaCarga.ToString("yyyy-MM-dd") + "'";
        //int idLogExpediente;
        ////Se ejecuta la consulta
        //string[] sResOut = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        ////Se parsea el resultado
        //try { idLogExpediente = int.Parse(sResOut[1]); } catch { idLogExpediente = 0; }
        //if (idLogExpediente > 0)
        //{
        //    sQuery = @"update top(1) tlog set fechaFin=getdate() , observacion='"+ sObservacion + @"'
        //                from tLogEnvioExpediente tlog
        //                where Aduana='" + sAduana + "' and Patente='" + sPatente + "' and Pedimento='" + sPedimento + @"'
        //                and convert(date,fecha)='" + sFechaCarga.ToString("yyyy-MM-dd") + "'";
        //}
        //else
        //{
        //    sQuery = @"insert into tLogEnvioExpediente(fechaInicio,fechaFin,fecha,observacion,Aduana,Patente,Pedimento)
        //            values('" + sFechaInicio + "','" + sFechaFin + "',getdate(),'"+ sObservacion + "','" + sAduana + "','" + sPatente + "','" + sPedimento + "')";
        //}
        ////Se ejecuta la consulta correspondiente
        //objConexion.ejecutarComando(sQuery);
    }

    /// <summary>
    /// Método para guardar el cambio de Ejecutado de los expedientes
    /// </summary>
    /// <param name="noFacturasLog"></param>
    /// <param name="sMensaje"></param>
    /// <param name="idLogFecha"></param>
    /// <param name="idLogExpediente"></param>
    private void fn_GuardarCambioEstatus(string noFacturasLog, string sMensaje, string idLogFecha, string idLogExpediente)
    {
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        //Se crea la consulta a ejecutar
        string sUpdate = "update tLogEnvioExpediente set FacturasEnviadas='" + noFacturasLog + "',observacion='" + sMensaje + "' where idEnvioExpediente='" + idLogExpediente + "';";
        objConexion.ejecutarComando(sUpdate);
        sUpdate = "update tFechaProgramada set bEjecutado=1 where idFechaProgramada='" + idLogFecha + "';";
        objConexion.ejecutarComando(sUpdate);
    }

    /// <summary>
    /// Registra el log de los archivos que se han enviado al expediente y el resultado del envio.
    /// </summary>
    /// <param name="oExpediente">Datos del archivo enviado.</param>
    /// <param name="iResultado">Resultado del envio</param>
    /// <param name="sObservacion">Observaciones adicionales para almacenar.</param>
    public void fn_RegistrarLogExpediente(Expediente oExpediente, int iResultado, string sObservacion, string idEnvioEx)
    {
        sObservacion = String.IsNullOrEmpty(sObservacion) ? "" : sObservacion.Replace("'", "");
        string sInsert = "insert into tLogArchivosExpediente " +
           " (aduana, patente, pedimento, fechaPago, nombreArchivo, etiqueta, fecha, resultado, observacion,idEnvioExpediente) " +
           " values " +
           " ('" + oExpediente.sAduana + "', '" + oExpediente.sPatente + "', '" + oExpediente.sPedimento + "', '" + oExpediente.sFechaPago + "'," +
           " '" + oExpediente.sNombreArchivo + "', " + oExpediente.iIdEtiqueta + ", getdate(), " + iResultado + ", '" + sObservacion + "','" + idEnvioEx + "')";
        Conexion oConexion = new Conexion();
        string res = oConexion.ejecutarComando(sInsert);
    }
    #endregion

    #region OBTENER EXPEDIENTE
    /// <summary>
    /// Obtener archivos del expediente.
    /// </summary>
    /// <param name="sIdCliente"></param>
    /// <param name="sFechaInicio"></param>
    /// <param name="sFechaFin"></param>
    /// <param name="bBuscarFechaPago">Determinaa si de realiza la busqueda del expediente por la fecha de pago por la fecha de Facturación.</param>
    /// <returns></returns>
    public List<Expediente> ObtenerExpedienteWS(string sFechaInicio, string sFechaFin, string sIdCliente, bool bBuscarFechaPago, string sAduana, string sPatente, string sPedimento, int iTipo, string idEnvioEx)
    {
        List<Expediente> lstArchivosExpediente = new List<Expediente>();

        try
        {
            List<string> lstFacturasNEncontradas = new List<string>();
            // Se instancia la conexión.
            Conexion objConexion = new Conexion();
            Factura objFactura = new Factura();
            //NotaCredito objNotaCredito = new NotaCredito();
            //Se crea la lista
            List<Factura> lstFactura = new List<Factura>();
            List<Factura> lstFacturaTimbrador = new List<Factura>();
            List<Factura> lstComplemento = new List<Factura>();

            string sDirectorio = "";
            string sQuery = @"";

            if (bContingencia)
            {
                sQuery = @"select '''ftp://'+tcftp.direccionFtp+'//''' from tDirectorioFtp tdftp 
                inner join tCredencialesFtp tcftp on tdftp.idCredencialesFtp=tcftp.idCredencialesFtp
                where tdftp.nombreFTP='transferenciaArchivo'";
            }
            else
            {
                sQuery = @"select '''ftp://'+tcftp.direccionFtp+'//'+tdftp.directorio+'//''' from tDirectorioFtp tdftp 
                inner join tCredencialesFtp tcftp on tdftp.idCredencialesFtp=tcftp.idCredencialesFtp
                where tdftp.nombreFTP='transferenciaArchivo'";
            }

            sDirectorio = objConexion.ejecutarConsultaRegistroSimple(sQuery)[1];

            string[] aAtributosF = { "sNoFactura", "sNombrePDF", "sRutaPDF", "sNombreXML", "sRutaXML", "iIdFactura" };
            string[] aAtributosFT = { "sNoFactura", "sNombrePDF", "sRutaPDF", "sNombreXML", "sRutaXML", "sSerie", "iIdFacturaTimbrador" };

            List<Expediente> lstExpediente = new List<Expediente>();
            string[] aAtributos = new string[] { "sFolioPedimento", "iIdAduana", "iIdPatente", "sAduana", "sPatente", "sPedimento", "sFechaPago" };

            string sCondicionCliente = "";
            if (sIdCliente != "0")
            {
                sCondicionCliente = " and ts.idClienteOperativo = " + sIdCliente + " ";
            }

            if (bBuscarFechaPago)
            {// ENVIA TODO LO DE LA FECHA SELECCIONADA Y EL CLINETE 
                sQuery = @"select ca.aduana + '-' + cp.patente + '-' + ts.pedimento as sFolioPedimento, 
                        ts.idAduana as iIdAduana, ts.idPatente as iIdPatente, 
                        ca.aduana as sAduana, cp.patente as sPatente, ts.pedimento as sPedimento,
                        FORMAt(tp.fechaPago,'yyyy-MM-dd') as sFechaPago
                        from tSubReferencia ts 
                        inner join cAduana ca on ts.idAduana = ca.idAduana
                        inner join cPatente cp on ts.idPatente = cp.idPatente
                        left join tPedimento tp on (ts.idAduana = tp.idAduana
							                        and ts.idPatente = tp.idPatente
							                        and ts.pedimento = tp.pedimento
							                        and ts.idCvePedimento = tp.idCveDocumento)
                        where tp.fechaPago between '" + sFechaInicio + "' and '" + sFechaFin + @"'
                        " + sCondicionCliente + @"
                        group by ca.aduana, cp.patente, ts.pedimento,ts.idAduana, ts.idPatente,tp.fechaPago";
            }
            else
            {
                if (iTipo == 1)
                {//ENVIA TODO LO DEL PEDIMENTO
                    sQuery = @"SELECT ca.aduana + '-' + cp.patente + '-' + ts.pedimento as sFolioPedimento, 
                            ts.idAduana as iIdAduana, ts.idPatente as iIdPatente, 
                            ca.aduana as sAduana, cp.patente as sPatente, ts.pedimento as sPedimento,
                            FORMAt(tp.fechaPago,'yyyy-MM-dd') as sFechaPago
                            FROM tFacturaTimbrador tf 
                            inner join tOrdenVenta tov on tf.folioOVNADSI = tov.folioOrdenVenta
                            inner join tFolioTransitorioSubReferencia tfts on tov.idFolioTransitorio = tfts.idFolioTransitorio
                            inner join tSubReferencia ts on tfts.idSubReferencia = ts.idSubReferencia
                            inner join cAduana ca on ts.idAduana = ca.idAduana
                            inner join cPatente cp on ts.idPatente = cp.idPatente
                            inner join tPedimento tp on (ts.idAduana = tp.idAduana
			                            and ts.idPatente = tp.idPatente
			                            and ts.pedimento = tp.pedimento)
                            where ca.aduana='" + sAduana + @"' and cp.patente='" + sPatente + @"'
                            and tp.pedimento in('" + sPedimento + @"')
                            group by ca.aduana, cp.patente, ts.pedimento,ts.idAduana, ts.idPatente,tp.fechaPago";
                }
                else
                {//ENVIA TODO ENTRE LAS FECHAS DE UN DIA ANTERIOR SELECCIONADAS -- fallaconvert
                 //--and ts.idCvePedimento = tp.idCveDocumento
                    sQuery = @"SELECT ca.aduana + '-' + cp.patente + '-' + ts.pedimento as sFolioPedimento, 
                     ts.idAduana as iIdAduana, ts.idPatente as iIdPatente, 
                     ca.aduana as sAduana, cp.patente as sPatente, ts.pedimento as sPedimento,
                     FORMAt(tp.fechaPago,'yyyy-MM-dd') as sFechaPago
                     FROM tFacturaTimbrador tf 
                     inner join tOrdenVenta tov on tf.folioOVNADSI = tov.folioOrdenVenta
                     inner join tFolioTransitorioSubReferencia tfts on tov.idFolioTransitorio = tfts.idFolioTransitorio
                     inner join tSubReferencia ts on tfts.idSubReferencia = ts.idSubReferencia
                     inner join cAduana ca on ts.idAduana = ca.idAduana
                     inner join cPatente cp on ts.idPatente = cp.idPatente
                     inner join tPedimento tp on (ts.idAduana = tp.idAduana
                        and ts.idPatente = tp.idPatente
                        and ts.pedimento = tp.pedimento)
                     where convert(date,tf.fechaFactura) between '" + sFechaInicio + "' and '" + sFechaFin + @"'
                     and tp.fechaPago is not null
                     and concat(ca.aduana,cp.patente,ts.pedimento) not in(select concat(tl.Aduana,tl.Patente,tl.Pedimento) pedim from tLogEnvioExpediente tl
												group by tl.Aduana,tl.Patente,tl.Pedimento)
                     " + sCondicionCliente + @"
                     group by ca.aduana, cp.patente, ts.pedimento,ts.idAduana, ts.idPatente,tp.fechaPago";
                }
            }

            objConexion.ejecutaRecuperaObjetoLista<Expediente>(sQuery, aAtributos, lstExpediente);

            List<string> lstIdFacturaTimbrador = new List<string>();

            foreach (Expediente oExpediente in lstExpediente)
            {
                sQuery = @"SELECT tf.idFacturaTimbrador
                            FROM tFacturaTimbrador tf 
                            inner join tOrdenVenta tov on tf.folioOVNADSI = tov.folioOrdenVenta
                            inner join tFolioTransitorioSubReferencia tfts on tov.idFolioTransitorio = tfts.idFolioTransitorio
                            inner join tSubReferencia ts on tfts.idSubReferencia = ts.idSubReferencia                            
                            where ts.idAduana = " + oExpediente.iIdAduana + @" and ts.idPatente = " + oExpediente.iIdPatente + @" and ts.pedimento = '" + oExpediente.sPedimento + @"'
                            and tf.idFacturaTimbrador not in (select idFacturaTimbrador from tArchivosFacturaTimbrador where ruta_S3 is not null)
                            group by tf.idFacturaTimbrador";
                lstIdFacturaTimbrador = new List<string>();
                lstIdFacturaTimbrador = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
                lstIdFacturaTimbrador.RemoveAt(0);
                foreach (string sIdFacturaTimbrador in lstIdFacturaTimbrador)
                {
                    Factura oFactura = new Factura();
                    oFactura.iIdFactura = int.Parse(sIdFacturaTimbrador);
                    objFactura.fn_ValidarFacturaTimbrador(oFactura);
                }

                lstFactura = new List<Factura>();
                lstFacturaTimbrador = new List<Factura>();
                lstComplemento = new List<Factura>();

                sQuery = @"select tf.noFactura AS sNoFactura, taf.nomPDF AS sNombrePDF, " + sDirectorio + " + taf.rutaPDF AS sRutaPDF, taf.nomXML AS sNombreXML, " + sDirectorio + @" + taf.rutaXML AS sRutaXML, tf.idFactura as iIdFactura
                from tSubReferencia ts 
                inner join tFactura tf on ts.idSubReferencia = tf.idSubReferencia
                inner join tArchivosFactura taf on tf.idFactura=taf.idFactura
                where ts.idAduana = " + oExpediente.iIdAduana + @" and ts.idPatente = " + oExpediente.iIdPatente + @" and ts.pedimento = '" + oExpediente.sPedimento + @"'
                group by tf.noFactura, taf.nomPDF, taf.rutaPDF, taf.nomXML, taf.rutaXML,tf.idFactura";

                objConexion.ejecutaRecuperaObjetoLista<Factura>(sQuery, aAtributosF, lstFactura);

                sQuery = "SELECT tf.noFactura AS sNoFactura, taf.nomPDF AS sNombrePDF, " + sDirectorio + " + taf.rutaPDF AS sRutaPDF, taf.nomXML AS sNombreXML, " + sDirectorio + @" + taf.rutaXML AS sRutaXML, tf.noSerie as sSerie, tf.idFacturaTimbrador as iIdFacturaTimbrador
                FROM tFacturaTimbrador tf 
                inner join tArchivosFacturaTimbrador taf ON tf.idFacturaTimbrador=taf.idFacturaTimbrador 
                inner join tOrdenVenta tov on tf.folioOVNADSI = tov.folioOrdenVenta
                inner join tFolioTransitorioSubReferencia tfts on tov.idFolioTransitorio = tfts.idFolioTransitorio
                inner join tSubReferencia ts on tfts.idSubReferencia = ts.idSubReferencia                
                where ts.idAduana = " + oExpediente.iIdAduana + @" and ts.idPatente = " + oExpediente.iIdPatente + @" and ts.pedimento = '" + oExpediente.sPedimento + @"'
                group by  tf.noFactura, taf.nomPDF,  taf.rutaPDF, taf.nomXML, taf.rutaXML, tf.noSerie, tf.idFacturaTimbrador";

                objConexion.ejecutaRecuperaObjetoLista<Factura>(sQuery, aAtributosFT, lstFacturaTimbrador);


                #region complemnto de pago
                sQuery = @"select tc.noComplementoPago AS sNoFactura, tac.nomPDF AS sNombrePDF, " + sDirectorio + @" + tac.rutaPDF AS sRutaPDF, tac.nomXML AS sNombreXML, " + sDirectorio + @" + tac.rutaXML AS sRutaXML, tc.idComplementoPago AS iIdFactura
                                 from tComplementoPago tc
                                 inner join (select tff.idComplementoPago from tFactura tff inner join tSubReferencia ts on ts.idSubReferencia=tff.idSubReferencia
                                  				where ts.idAduana=" + oExpediente.iIdAduana + @" and ts.idPatente= " + oExpediente.iIdPatente + @" and ts.pedimento  = '" + oExpediente.sPedimento + @"'
                                  		    ) tf on tf.idComplementoPago=tc.idComplementoPago
                                 inner join tArchivosComplementoPago tac on tac.idComplementoPago=tc.idComplementoPago
                                 group by tc.noComplementoPago, tac.nomPDF, tac.rutaPDF, tac.nomXML, tac.rutaXML, tc.idComplementoPago";

                objConexion.ejecutaRecuperaObjetoLista<Factura>(sQuery, aAtributosF, lstComplemento);
                #endregion


                #region proceso Complementos
                // Ciclo que crea los archivos .pdf y .xml de los complementos de pago.
                for (int i = 0; i < lstComplemento.Count; i++)
                {
                    lstComplemento[i].sNoFactura = lstComplemento[i].sNoFactura.Replace('/', '-').Replace('\\', '-');
                    byte[] aBytesXML = new byte[0];
                    byte[] aBytesPDF = new byte[0];
                    Boolean bXML = true;
                    Boolean bPDF = true;
                    Boolean bTieneXML = true;
                    Boolean bArchivosS3 = true;
                    string sErrorPDF = "";
                    string sErrorXML = "";

                    //Descarga de archivos dede el s3

                    //Se verifica que exista el archivo pfd en el S3
                    if (lstComplemento[i].sNombrePDF != null)
                    {
                        //Variables con parametros que se utilizarán
                        string sTipoArchivo = ".pdf_ws";
                        string sTipo = "ComplementoPago";
                        string sRutaLocal = "";
                        //Instancia a clase S3
                        ServicioS3 servicioS3 = new ServicioS3();

                        //Metodo para obtener las rutas correspondientes
                        servicioS3.fn_BuscarRutasMostrar(servicioS3, lstComplemento[i].iIdFactura, sTipo, sTipoArchivo);
                        if (servicioS3.bResultado == true)
                        {
                            //Se asigna la ruta local que se utilizara concatenando el nombre del archivo
                            sRutaLocal = servicioS3.sRutaCarpetaDescarga + servicioS3.sNombreArchivo;

                            //se verifica si existe el archivo para no crear otro con terminacion numerica(1), por el uso del doble click
                            if (File.Exists(sRutaLocal))
                            {
                                File.Delete(sRutaLocal);
                            }
                            else
                            { //Lo crea porque no existe
                                servicioS3.fn_ServiciosS3(servicioS3, "Descargar");
                            }

                            //Se verifica si se pudo descargar correctamente el archivo en carpeta local
                            if (servicioS3.bResultado != false)
                            {
                                //Se convierte el archivo en byte                               
                                aBytesPDF = System.IO.File.ReadAllBytes(sRutaLocal);

                                //Se eliminan los archivos creados en el proyecto
                                if (File.Exists(sRutaLocal))
                                {
                                    File.Delete(sRutaLocal);
                                }

                            }
                            else
                            {
                                //Existe error al descargar archivo del S3
                                bPDF = false;
                                sErrorPDF = lstComplemento[i].sNoFactura + "|" + oExpediente.sFolioPedimento + "|" + "Existe error al descargar archivo del S3";
                                lstFacturasNEncontradas.Add(sErrorPDF);
                                bArchivosS3 = false;
                            }
                        }
                        else
                        { //Existe error al buscar las rutas S3 del archivo
                            bPDF = false;
                            sErrorPDF = lstComplemento[i].sNoFactura + "|" + oExpediente.sFolioPedimento + "|" + "Existe error al buscar las rutas S3 del archivo";
                            lstFacturasNEncontradas.Add(sErrorPDF);
                            bArchivosS3 = false;
                        }
                    }

                    //Se verifica que exista el archivo XML en el S3
                    if (lstComplemento[i].sNombreXML != null)
                    {
                        //Variables con parametros que se utilizarán
                        string sTipoArchivo = ".xml_ws";
                        string sTipo = "ComplementoPago";
                        string sRutaLocal = "";
                        //Instancia a clase S3
                        ServicioS3 servicioS3 = new ServicioS3();

                        //Metodo para obtener las rutas correspondientes
                        servicioS3.fn_BuscarRutasMostrar(servicioS3, lstComplemento[i].iIdFactura, sTipo, sTipoArchivo);
                        if (servicioS3.bResultado == true)
                        {
                            //Se asigna la ruta local que se utilizara concatenando el nombre del archivo
                            sRutaLocal = servicioS3.sRutaCarpetaDescarga + servicioS3.sNombreArchivo;

                            //se verifica si existe el archivo para no crear otro con terminacion numerica(1), por el uso del doble click
                            if (File.Exists(sRutaLocal))
                            {
                                File.Delete(sRutaLocal);
                            }
                            else
                            { //Lo crea porque no existe
                                servicioS3.fn_ServiciosS3(servicioS3, "Descargar");
                            }

                            //Se verifica si se pudo descargar correctamente el archivo en carpeta local
                            if (servicioS3.bResultado != false)
                            {   //Se convierte el archivo en byte    
                                aBytesXML = System.IO.File.ReadAllBytes(sRutaLocal);

                                //Se eliminan los archivos creados en el proyecto
                                if (File.Exists(sRutaLocal))
                                {
                                    File.Delete(sRutaLocal);
                                }
                            }
                            else
                            {
                                //Existe error al descargar archivo del S3
                                bXML = false;
                                sErrorXML = lstComplemento[i].sNoFactura + "|" + oExpediente.sFolioPedimento + "|" + "Existe error al descargar archivo del S3";
                                lstFacturasNEncontradas.Add(sErrorXML);
                                bArchivosS3 = false;
                            }
                        }
                        else
                        { //Existe error al buscar las rutas S3 del archivo
                            bXML = false;
                            sErrorXML = lstComplemento[i].sNoFactura + "|" + oExpediente.sFolioPedimento + "|" + "Existe error al buscar las rutas S3 del archivo";
                            lstFacturasNEncontradas.Add(sErrorXML);
                            bArchivosS3 = false;
                        }
                    }
                    else
                    {
                        bTieneXML = false; // Indica que esta factura no tiene XML.
                    }

                    //Se verifica si exitieron archivos en S3
                    if (bArchivosS3 == false)
                    { //No existieron archivos en el S3, comienza el proceso de descarga del FTP
                        //se reinician valiables para verificar errores en descarga de archivos
                        bXML = true;
                        bPDF = true;

                        FtpWebRequest request = (FtpWebRequest)System.Net.WebRequest.Create(lstComplemento[i].sRutaPDF);
                        request.Credentials = new NetworkCredential("ClientAdmin", "q6QQhDVheXLk8TheW");
                        request.Method = WebRequestMethods.Ftp.DownloadFile;
                        request.UsePassive = true;
                        try
                        {
                            using (MemoryStream stream = new MemoryStream())
                            {
                                ((FtpWebResponse)request.GetResponse()).GetResponseStream().CopyTo(stream);
                                aBytesPDF = stream.ToArray();
                            }
                        }
                        catch (Exception ex)
                        {
                            bPDF = false;
                            sErrorPDF = lstComplemento[i].sNoFactura + "|" + oExpediente.sFolioPedimento + "|" + ex.Message;
                            lstFacturasNEncontradas.Add(sErrorPDF);
                        }

                        if (lstComplemento[i].sRutaXML != null)
                        {
                            request = (FtpWebRequest)System.Net.WebRequest.Create(lstComplemento[i].sRutaXML);
                            request.Credentials = new NetworkCredential("ClientAdmin", "q6QQhDVheXLk8TheW");
                            request.Method = WebRequestMethods.Ftp.DownloadFile;
                            request.UsePassive = true;
                            try
                            {
                                using (MemoryStream stream = new MemoryStream())
                                {
                                    ((FtpWebResponse)request.GetResponse()).GetResponseStream().CopyTo(stream);
                                    aBytesXML = stream.ToArray();
                                }

                            }
                            catch (Exception ex)
                            {
                                bXML = false;
                                sErrorXML = lstComplemento[i].sNoFactura + "|" + oExpediente.sFolioPedimento + "|" + ex.Message;
                                lstFacturasNEncontradas.Add(sErrorXML);
                            }
                        }
                        else
                        {
                            bTieneXML = false; // Indica que este complemento no tiene XML.
                        }
                    }

                    DateTime dtFP;
                    dtFP = DateTime.TryParse(oExpediente.sFechaPago, out dtFP) ? dtFP : DateTime.Today;
                    Expediente oArchivoExpedientePDF = new Expediente();
                    Expediente oArchivoExpedienteXML = new Expediente();

                    // 2031- COMPLEMENTOS DE PAGO.
                    oArchivoExpedienteXML.sPatente = "1234";
                    oArchivoExpedienteXML.sAduana = "123";
                    oArchivoExpedienteXML.sPedimento = "1234567";
                    oArchivoExpedienteXML.dtFechaPago = dtFP;// duda de este campo
                    oArchivoExpedienteXML.sFechaPago = oExpediente.sFechaPago;
                    oArchivoExpedienteXML.iIdEtiqueta = 2031;
                    oArchivoExpedienteXML.sNombreArchivo = lstComplemento[i].sNoFactura + ".xml";
                    oArchivoExpedienteXML.sNoFactura = lstComplemento[i].sNoFactura;
                    if (bXML) // Si se ubico el archivo, se envia la información.
                    {
                        oArchivoExpedienteXML.sNombreArchivoDescargaZIP = ""; // NOMENTLATURA STANDAR - PATENTECVEADUANAPEDIMENTO.zip
                        oArchivoExpedienteXML.aArchivoBytes = aBytesXML;
                        oArchivoExpedienteXML.sNombreArchivoDescarga = lstComplemento[i].sNoFactura + ".xml";

                        lstArchivosExpediente.Add(oArchivoExpedienteXML);
                    }
                    else
                    {
                        //Registra log error.
                        fn_RegistrarLogExpediente(oArchivoExpedienteXML, 2, "Error al obtener el archivo del servidor. |" + sErrorXML, idEnvioEx);
                    }

                    oArchivoExpedientePDF.sPatente = "1234";
                    oArchivoExpedientePDF.sAduana = "123";
                    oArchivoExpedientePDF.sPedimento = "1234567";
                    oArchivoExpedientePDF.dtFechaPago = dtFP;// duda de este campo
                    oArchivoExpedientePDF.sFechaPago = oExpediente.sFechaPago;
                    oArchivoExpedientePDF.iIdEtiqueta = 2031;
                    oArchivoExpedientePDF.sNombreArchivo = lstComplemento[i].sNoFactura + ".pdf";
                    oArchivoExpedientePDF.sNoFactura = lstComplemento[i].sNoFactura;
                    if (bPDF) // Si se ubico el archivo, se envia la información.
                    {
                        oArchivoExpedientePDF.sNombreArchivoDescargaZIP = "";
                        oArchivoExpedientePDF.aArchivoBytes = aBytesPDF;
                        oArchivoExpedientePDF.sNombreArchivoDescarga = lstComplemento[i].sNoFactura + ".pdf";

                        lstArchivosExpediente.Add(oArchivoExpedientePDF);
                    }
                    else
                    {
                        //Registra log error.
                        fn_RegistrarLogExpediente(oArchivoExpedientePDF, 2, "Error al obtener el archivo del servidor. |" + sErrorPDF, idEnvioEx);
                    }

                }
                #endregion

                #region Proceso Facturas
                // Ciclo que crea los archivos .pdf y .xml de las facturas de gastos terceros.
                for (int i = 0; i < lstFactura.Count; i++)
                {
                    lstFactura[i].sNoFactura = lstFactura[i].sNoFactura.Replace('/', '-').Replace('\\', '-');
                    byte[] aBytesXML = new byte[0];
                    byte[] aBytesPDF = new byte[0];
                    Boolean bXML = true;
                    Boolean bPDF = true;
                    Boolean bTieneXML = true; // No todas las facturas tienen XML, por lo que controla que solo se agregue un rgistro de xml cuando la factura tenga archivo xml.
                    Boolean bArchivosS3 = true;
                    string sErrorPDF = "";
                    string sErrorXML = "";

                    //Descarga de archivos dede el s3

                    //Se verifica que exista el archivo pfd en el S3
                    if (lstFactura[i].sNombrePDF != null)
                    {
                        //Variables con parametros que se utilizarán
                        string sTipoArchivo = "PDF_WS";
                        string sTipo = "Factura";
                        string sRutaLocal = "";
                        //Instancia a clase S3
                        ServicioS3 servicioS3 = new ServicioS3();

                        //Metodo para obtener las rutas correspondientes
                        servicioS3.fn_BuscarRutasMostrar(servicioS3, lstFactura[i].iIdFactura, sTipo, sTipoArchivo);
                        if (servicioS3.bResultado == true)
                        {
                            //Se asigna la ruta local que se utilizara concatenando el nombre del archivo
                            sRutaLocal = servicioS3.sRutaCarpetaDescarga + servicioS3.sNombreArchivo;

                            //se verifica si existe el archivo para no crear otro con terminacion numerica(1), por el uso del doble click
                            if (File.Exists(sRutaLocal))
                            {
                                File.Delete(sRutaLocal);
                            }
                            else
                            { //Lo crea porque no existe
                                servicioS3.fn_ServiciosS3(servicioS3, "Descargar");
                            }

                            //Se verifica si se pudo descargar correctamente el archivo en carpeta local
                            if (servicioS3.bResultado != false)
                            {
                                //Se convierte el archivo en byte                               
                                aBytesPDF = System.IO.File.ReadAllBytes(sRutaLocal);

                                //Se eliminan los archivos creados en el proyecto
                                if (File.Exists(sRutaLocal))
                                {
                                    File.Delete(sRutaLocal);
                                }

                            }
                            else
                            {
                                //Existe error al descargar archivo del S3
                                bPDF = false;
                                sErrorPDF = lstFactura[i].sNoFactura + "|" + oExpediente.sFolioPedimento + "|" + "Existe error al descargar archivo del S3";
                                lstFacturasNEncontradas.Add(sErrorPDF);
                                bArchivosS3 = false;
                            }
                        }
                        else
                        { //Existe error al buscar las rutas S3 del archivo
                            bPDF = false;
                            sErrorPDF = lstFactura[i].sNoFactura + "|" + oExpediente.sFolioPedimento + "|" + "Existe error al buscar las rutas S3 del archivo";
                            lstFacturasNEncontradas.Add(sErrorPDF);
                            bArchivosS3 = false;
                        }
                    }

                    //Se verifica que exista el archivo XML en el S3
                    if (lstFactura[i].sNombreXML != null)
                    {
                        //Variables con parametros que se utilizarán
                        string sTipoArchivo = "XML_WS";
                        string sTipo = "Factura";
                        string sRutaLocal = "";
                        //Instancia a clase S3
                        ServicioS3 servicioS3 = new ServicioS3();

                        //Metodo para obtener las rutas correspondientes
                        servicioS3.fn_BuscarRutasMostrar(servicioS3, lstFactura[i].iIdFactura, sTipo, sTipoArchivo);
                        if (servicioS3.bResultado == true)
                        {
                            //Se asigna la ruta local que se utilizara concatenando el nombre del archivo
                            sRutaLocal = servicioS3.sRutaCarpetaDescarga + servicioS3.sNombreArchivo;

                            //se verifica si existe el archivo para no crear otro con terminacion numerica(1), por el uso del doble click
                            if (File.Exists(sRutaLocal))
                            {
                                File.Delete(sRutaLocal);
                            }
                            else
                            { //Lo crea porque no existe
                                servicioS3.fn_ServiciosS3(servicioS3, "Descargar");
                            }

                            //Se verifica si se pudo descargar correctamente el archivo en carpeta local
                            if (servicioS3.bResultado != false)
                            {   //Se convierte el archivo en byte    
                                aBytesXML = System.IO.File.ReadAllBytes(sRutaLocal);

                                //Se eliminan los archivos creados en el proyecto
                                if (File.Exists(sRutaLocal))
                                {
                                    File.Delete(sRutaLocal);
                                }
                            }
                            else
                            {
                                //Existe error al descargar archivo del S3
                                bXML = false;
                                sErrorXML = lstFactura[i].sNoFactura + "|" + oExpediente.sFolioPedimento + "|" + "Existe error al descargar archivo del S3";
                                lstFacturasNEncontradas.Add(sErrorXML);
                                bArchivosS3 = false;
                            }
                        }
                        else
                        { //Existe error al buscar las rutas S3 del archivo
                            bXML = false;
                            sErrorXML = lstFactura[i].sNoFactura + "|" + oExpediente.sFolioPedimento + "|" + "Existe error al buscar las rutas S3 del archivo";
                            lstFacturasNEncontradas.Add(sErrorXML);
                            bArchivosS3 = false;
                        }
                    }
                    else
                    {
                        bTieneXML = false; // Indica que esta factura no tiene XML.
                    }

                    //Se verifica si existieron archivos en S3
                    if (bArchivosS3 == false)
                    { //No existieron archivos en el S3, comienza el proceso de descarga del FTP
                        //se reinician valiables para verificar errores en descarga de archivos
                        bXML = true;
                        bPDF = true;

                        FtpWebRequest request = (FtpWebRequest)System.Net.WebRequest.Create(lstFactura[i].sRutaPDF);
                        request.Credentials = new NetworkCredential("ClientAdmin", "q6QQhDVheXLk8TheW");
                        request.Method = WebRequestMethods.Ftp.DownloadFile;
                        request.UsePassive = true;
                        try
                        {
                            using (MemoryStream stream = new MemoryStream())
                            {
                                ((FtpWebResponse)request.GetResponse()).GetResponseStream().CopyTo(stream);
                                aBytesPDF = stream.ToArray();
                            }
                        }
                        catch (Exception ex)
                        {
                            bPDF = false;
                            sErrorPDF = lstFactura[i].sNoFactura + "|" + oExpediente.sFolioPedimento + "|" + ex.Message;
                            lstFacturasNEncontradas.Add(sErrorPDF);
                        }

                        if (lstFactura[i].sRutaXML != null)
                        {
                            request = (FtpWebRequest)System.Net.WebRequest.Create(lstFactura[i].sRutaXML);
                            request.Credentials = new NetworkCredential("ClientAdmin", "q6QQhDVheXLk8TheW");
                            request.Method = WebRequestMethods.Ftp.DownloadFile;
                            request.UsePassive = true;
                            try
                            {
                                using (MemoryStream stream = new MemoryStream())
                                {
                                    ((FtpWebResponse)request.GetResponse()).GetResponseStream().CopyTo(stream);
                                    aBytesXML = stream.ToArray();
                                }

                            }
                            catch (Exception ex)
                            {
                                bXML = false;
                                sErrorXML = lstFactura[i].sNoFactura + "|" + oExpediente.sFolioPedimento + "|" + ex.Message;
                                lstFacturasNEncontradas.Add(sErrorXML);
                            }
                        }
                        else
                        {
                            bTieneXML = false; // Indica que esta factura no tiene XML.
                        }
                    }

                    DateTime dtFP;
                    dtFP = DateTime.TryParse(oExpediente.sFechaPago, out dtFP) ? dtFP : DateTime.Today;
                    Expediente oArchivoExpedientePDF = new Expediente();
                    Expediente oArchivoExpedienteXML = new Expediente();

                    // 16- CUENTA DE GASTOS TERCEROS.
                    oArchivoExpedienteXML.sPatente = oExpediente.sPatente;
                    oArchivoExpedienteXML.sAduana = oExpediente.sAduana;
                    oArchivoExpedienteXML.sPedimento = oExpediente.sPedimento;
                    oArchivoExpedienteXML.dtFechaPago = dtFP;
                    oArchivoExpedienteXML.sFechaPago = oExpediente.sFechaPago;
                    oArchivoExpedienteXML.iIdEtiqueta = 16;
                    oArchivoExpedienteXML.sNombreArchivo = lstFactura[i].sNoFactura + ".xml";
                    oArchivoExpedienteXML.sNoFactura = lstFactura[i].sNoFactura;
                    if (bXML) // Si se ubico el archivo, se envia la información.
                    {
                        if (bTieneXML) // Solo se agrega el XML cuando la factura tiene un archivo XML.
                        {
                            oArchivoExpedienteXML.sNombreArchivoDescargaZIP = oExpediente.sPatente + oExpediente.sAduana + oExpediente.sPedimento + ".zip"; // NOMENTLATURA STANDAR - PATENTECVEADUANAPEDIMENTO.zip
                            oArchivoExpedienteXML.aArchivoBytes = aBytesXML;
                            oArchivoExpedienteXML.sNombreArchivoDescarga = lstFactura[i].sNoFactura + ".xml";

                            lstArchivosExpediente.Add(oArchivoExpedienteXML);
                        }
                        else
                        {
                            fn_RegistrarLogExpediente(oArchivoExpedienteXML, 3, "La Factura no tiene registro de XMl por lo que no se envia.", idEnvioEx);
                        }
                    }
                    else
                    {
                        //Registra log error.
                        fn_RegistrarLogExpediente(oArchivoExpedienteXML, 2, "Error al obtener el archivo del servidor. |" + sErrorXML, idEnvioEx);
                    }

                    oArchivoExpedientePDF.sPatente = oExpediente.sPatente;
                    oArchivoExpedientePDF.sAduana = oExpediente.sAduana;
                    oArchivoExpedientePDF.sPedimento = oExpediente.sPedimento;
                    oArchivoExpedientePDF.dtFechaPago = dtFP;
                    oArchivoExpedientePDF.sFechaPago = oExpediente.sFechaPago;
                    oArchivoExpedientePDF.iIdEtiqueta = 16;
                    oArchivoExpedientePDF.sNombreArchivo = lstFactura[i].sNoFactura + ".pdf";
                    oArchivoExpedientePDF.sNoFactura = lstFactura[i].sNoFactura;
                    if (bPDF) // Si se ubico el archivo, se envia la información.
                    {
                        oArchivoExpedientePDF.sNombreArchivoDescargaZIP = oExpediente.sPatente + oExpediente.sAduana + oExpediente.sPedimento + ".zip";
                        oArchivoExpedientePDF.aArchivoBytes = aBytesPDF;
                        oArchivoExpedientePDF.sNombreArchivoDescarga = lstFactura[i].sNoFactura + ".pdf";

                        lstArchivosExpediente.Add(oArchivoExpedientePDF);
                    }
                    else
                    {
                        //Registra log error.
                        fn_RegistrarLogExpediente(oArchivoExpedientePDF, 2, "Error al obtener el archivo del servidor. |" + sErrorPDF, idEnvioEx);
                    }
                }

                // Ciclo que obtiene los archivos .pdf y .xml de facturas de nadglobal.
                for (int i = 0; i < lstFacturaTimbrador.Count; i++)
                {
                    byte[] aBytesXML = new byte[0];
                    byte[] aBytesPDF = new byte[0];
                    Boolean bXML = true;
                    Boolean bPDF = true;
                    Boolean bTieneXML = true; // No todas las facturas tienen XML, por lo que controla que solo se agregue un rgistro de xml cuando la factura tenga archivo xml.
                    Boolean bArchivosS3 = true;
                    string sErrorPDF = "";
                    string sErrorXML = "";

                    //Descarga de archivos dede el s3

                    //Se verifica que exista el archivo pfd en el S3
                    if (lstFacturaTimbrador[i].sNombrePDF != null)
                    {
                        //Variables con parametros que se utilizarán
                        string sTipoArchivo = "PDF_WS";
                        string sTipo = "CuentaGastos";
                        string sRutaLocal = "";
                        //Instancia a clase S3
                        ServicioS3 servicioS3 = new ServicioS3();

                        //Metodo para obtener las rutas correspondientes
                        servicioS3.fn_BuscarRutasMostrar(servicioS3, lstFacturaTimbrador[i].iIdFacturaTimbrador, sTipo, sTipoArchivo);
                        if (servicioS3.bResultado == true)
                        {
                            //Se asigna la ruta local que se utilizara concatenando el nombre del archivo
                            sRutaLocal = servicioS3.sRutaCarpetaDescarga + servicioS3.sNombreArchivo;

                            //se verifica si existe el archivo para no crear otro con terminacion numerica(1), por el uso del doble click
                            if (File.Exists(sRutaLocal))
                            {
                                File.Delete(sRutaLocal);
                            }
                            else
                            { //Lo crea porque no existe
                                servicioS3.fn_ServiciosS3(servicioS3, "Descargar");
                            }

                            //Se verifica si se pudo descargar correctamente el archivo en carpeta local
                            if (servicioS3.bResultado != false)
                            {
                                //Se convierte el archivo en byte                               
                                aBytesPDF = System.IO.File.ReadAllBytes(sRutaLocal);

                                //Se eliminan los archivos creados en el proyecto
                                if (File.Exists(sRutaLocal))
                                {
                                    File.Delete(sRutaLocal);
                                }

                            }
                            else
                            {
                                //Existe error al descargar archivo del S3
                                bPDF = false;
                                sErrorPDF = lstFacturaTimbrador[i].sNoFactura + "|" + oExpediente.sFolioPedimento + "|" + "Existe error al descargar archivo del S3";
                                lstFacturasNEncontradas.Add(sErrorPDF);
                                bArchivosS3 = false;
                            }
                        }
                        else
                        { //Existe error al buscar las rutas S3 del archivo
                            bPDF = false;
                            sErrorPDF = lstFacturaTimbrador[i].sNoFactura + "|" + oExpediente.sFolioPedimento + "|" + "Existe error al buscar las rutas S3 del archivo";
                            lstFacturasNEncontradas.Add(sErrorPDF);
                            bArchivosS3 = false;
                        }
                    }

                    //Se verifica que exista el archivo XML en el S3
                    if (lstFacturaTimbrador[i].sNombreXML != null)
                    {
                        //Variables con parametros que se utilizarán
                        string sTipoArchivo = "XML_WS";
                        string sTipo = "CuentaGastos";
                        string sRutaLocal = "";
                        //Instancia a clase S3
                        ServicioS3 servicioS3 = new ServicioS3();

                        //Metodo para obtener las rutas correspondientes
                        servicioS3.fn_BuscarRutasMostrar(servicioS3, lstFacturaTimbrador[i].iIdFacturaTimbrador, sTipo, sTipoArchivo);
                        if (servicioS3.bResultado == true)
                        {
                            //Se asigna la ruta local que se utilizara concatenando el nombre del archivo
                            sRutaLocal = servicioS3.sRutaCarpetaDescarga + servicioS3.sNombreArchivo;

                            //se verifica si existe el archivo para no crear otro con terminacion numerica(1), por el uso del doble click
                            if (File.Exists(sRutaLocal))
                            {
                                File.Delete(sRutaLocal);
                            }
                            else
                            { //Lo crea porque no existe
                                servicioS3.fn_ServiciosS3(servicioS3, "Descargar");
                            }

                            //Se verifica si se pudo descargar correctamente el archivo en carpeta local
                            if (servicioS3.bResultado != false)
                            {   //Se convierte el archivo en byte    
                                aBytesXML = System.IO.File.ReadAllBytes(sRutaLocal);

                                //Se eliminan los archivos creados en el proyecto
                                if (File.Exists(sRutaLocal))
                                {
                                    File.Delete(sRutaLocal);
                                }
                            }
                            else
                            {
                                //Existe error al descargar archivo del S3
                                bXML = false;
                                sErrorXML = lstFacturaTimbrador[i].sNoFactura + "|" + oExpediente.sFolioPedimento + "|" + "Existe error al descargar archivo del S3";
                                lstFacturasNEncontradas.Add(sErrorXML);
                                bArchivosS3 = false;
                            }
                        }
                        else
                        { //Existe error al buscar las rutas S3 del archivo
                            bXML = false;
                            sErrorXML = lstFacturaTimbrador[i].sNoFactura + "|" + oExpediente.sFolioPedimento + "|" + "Existe error al buscar las rutas S3 del archivo";
                            lstFacturasNEncontradas.Add(sErrorXML);
                            bArchivosS3 = false;
                        }
                    }
                    else
                    {
                        bTieneXML = false; // Indica que esta factura no tiene XML.
                    }


                    //Se llenan variables que se enviaran de respuesta
                    DateTime dtFP;
                    dtFP = DateTime.TryParse(sFechaPago, out dtFP) ? dtFP : DateTime.Today;
                    Expediente oArchivoExpedientePDF = new Expediente();
                    Expediente oArchivoExpedienteXML = new Expediente();

                    // 7 - CUENTA DE GASTOS NAD.
                    //Archivo XML
                    oArchivoExpedienteXML.sPatente = oExpediente.sPatente;
                    oArchivoExpedienteXML.sAduana = oExpediente.sAduana;
                    oArchivoExpedienteXML.sPedimento = oExpediente.sPedimento;
                    oArchivoExpedienteXML.dtFechaPago = dtFP;
                    oArchivoExpedienteXML.sFechaPago = oExpediente.sFechaPago;
                    oArchivoExpedienteXML.iIdEtiqueta = 7;
                    oArchivoExpedienteXML.sNombreArchivo = lstFacturaTimbrador[i].sNoFactura + ".xml";
                    oArchivoExpedienteXML.sNoFactura = lstFacturaTimbrador[i].sNoFactura;

                    if (bXML) // Si se ubico el archivo, se envia la información.
                    {
                        if (bTieneXML) // Solo se agrega el XML cuando la factura tiene un archivo XML.
                        {
                            oArchivoExpedienteXML.sNombreArchivoDescargaZIP = oExpediente.sPatente + oExpediente.sAduana + oExpediente.sPedimento + ".zip";
                            oArchivoExpedienteXML.aArchivoBytes = aBytesXML;
                            oArchivoExpedienteXML.sNombreArchivoDescarga = lstFacturaTimbrador[i].sNoFactura + ".xml";

                            lstArchivosExpediente.Add(oArchivoExpedienteXML);
                        }
                        else
                        {
                            fn_RegistrarLogExpediente(oArchivoExpedienteXML, 3, "La Factura no tiene registro de XMl por lo que no se envia.", idEnvioEx);
                        }
                    }
                    else
                    {
                        //Registra log error.
                        fn_RegistrarLogExpediente(oArchivoExpedienteXML, 2, "Error al obtener el archivo del servidor. |" + sErrorXML, idEnvioEx);
                    }

                    //Archivo PDF
                    oArchivoExpedientePDF.sPatente = oExpediente.sPatente;
                    oArchivoExpedientePDF.sAduana = oExpediente.sAduana;
                    oArchivoExpedientePDF.sPedimento = oExpediente.sPedimento;
                    oArchivoExpedientePDF.dtFechaPago = dtFP;
                    oArchivoExpedientePDF.sFechaPago = oExpediente.sFechaPago;
                    oArchivoExpedientePDF.iIdEtiqueta = 7;
                    oArchivoExpedientePDF.sNombreArchivo = lstFacturaTimbrador[i].sNoFactura + ".pdf";
                    oArchivoExpedientePDF.sNoFactura = lstFacturaTimbrador[i].sNoFactura;

                    if (bPDF) // Si se ubico el archivo, se envia la información.
                    {
                        oArchivoExpedientePDF.sNombreArchivoDescargaZIP = oExpediente.sPatente + oExpediente.sAduana + oExpediente.sPedimento + ".zip";
                        oArchivoExpedientePDF.aArchivoBytes = aBytesPDF;
                        oArchivoExpedientePDF.sNombreArchivoDescarga = lstFacturaTimbrador[i].sNoFactura + ".pdf";

                        lstArchivosExpediente.Add(oArchivoExpedientePDF);
                    }
                    else
                    {
                        //Registra log error.
                        fn_RegistrarLogExpediente(oArchivoExpedientePDF, 2, "Error al obtener el archivo del servidor. |" + sErrorPDF, idEnvioEx);
                    }
                }
                #endregion
            }
        }
        catch (Exception ex)
        {
            lstArchivosExpediente = new List<Expediente>();
            Expediente oAEXML = new Expediente();
            fn_RegistrarLogExpediente(oAEXML, 2, "Error:" + ex.Message, idEnvioEx);
        }
        return lstArchivosExpediente;
    }

    #endregion

    #region EXPEDIENTE POR DIA POR PEDIMENTO
    public Resultado fn_EnviarExpedienteDiaPedimento(int iNumeroDias)
    {
        //Objeto a devolver
        Resultado objResultado = new Resultado();
        Conexion objConexion = new Conexion();
        DataTable dtbPedimentos;
        //Se obtiene el dia de ejecucion
        DateTime dtHoy = new DateTime();
        dtHoy = DateTime.Now;
        //Consulta para obtener los pedimentos de un dia anterior
        string sQuery = "";
        //comprueba si es la instancia de pruebas
        string sRuta = HttpContext.Current.Request.Url.ToString();
        //Se asignan las fechas
        string sfechaInicio = dtHoy.AddDays(-iNumeroDias).ToString("yyyy-MM-dd"); // Se establece el rango de envio con el día anterior.
        string sfechaFin = dtHoy.AddDays(-iNumeroDias + 1).ToString("yyyy-MM-dd");

        //Se utiliza un procedimiento para generar la consulta
        string sRes = objConexion.generarSP("pa_SOConsultaExpedienteEnvio", 0);
        if (sRes == "1")
        {
            //Tipo 2, consulta por dia
            objConexion.agregarParametroSP("@iTipo", SqlDbType.Int, "2");
            dtbPedimentos = objConexion.ejecutarProcRegistroMultiplesData();
        }
        else
        {
            dtbPedimentos = null;
        }

     //   //Se genera la consulta para obtener los pedimentos del dia anterior a la fecha dada
     //   sQuery = @"SELECT top 100 ts.idAduana as iIdAduana,ca.aduana as sAduana,ts.idPatente as iIdPatente,
     //               cp.patente as sPatente,ts.pedimento as sPedimento,
     //               ca.aduana + '-' + cp.patente + '-' + ts.pedimento as sFolioPedimento, 
     //               FORMAt(tp.fechaPago,'yyyy-MM-dd') as sFechaPago
     //               FROM tFacturaTimbrador tf 
     //               inner join tOrdenVenta tov on tf.folioOVNADSI = tov.folioOrdenVenta and tov.idEstatus in(3,4,8)
     //               inner join tFolioTransitorioSubReferencia tfts on tov.idFolioTransitorio = tfts.idFolioTransitorio
     //               inner join tSubReferencia ts on tfts.idSubReferencia = ts.idSubReferencia
     //               inner join cAduana ca on ts.idAduana = ca.idAduana
     //               inner join cPatente cp on ts.idPatente = cp.idPatente
     //               inner join tPedimento tp on (ts.idAduana = tp.idAduana
     //               and ts.idPatente = tp.idPatente
     //               and ts.pedimento = tp.pedimento)
     //               where ca.aduana='800' and cp.patente='1680' and tp.pedimento='3001752'
     //               --where convert(date,tf.fechaFactura) between '" + sfechaInicio + "' and '" + sfechaFin + @"'
     //               --and tp.fechaPago is not null
     //               --and concat(ca.aduana,cp.patente,ts.pedimento) not in(select concat(tl.Aduana,tl.Patente,tl.Pedimento) pedim from tLogEnvioExpediente tl
					//--							                    group by tl.Aduana,tl.Patente,tl.Pedimento)
     //               group by ca.aduana,ts.idAduana, cp.patente,ts.idPatente, ts.pedimento,tp.fechaPago";
     //   dtbPedimentos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);

        objResultado = fn_EnviarExpedienteGral(dtbPedimentos, sfechaInicio, sfechaFin, dtHoy);

        //se regresa el objeto
        return objResultado;
    }

    /// <summary>
    /// Metodo para mandar expedientes antesriores de lo que va del año, y que tengan
    /// pedimento pagado y cuenta terminada
    /// </summary>
    /// <returns></returns>
    public Resultado fn_EnviarExpedientesRezagados()
    {
        //Objeto a devolver
        Resultado objResultado=new Resultado();
        Conexion objConexion = new Conexion();
        DataTable dtbPedimentos;
        //Se obtiene el dia de ejecucion
        DateTime dtHoy = new DateTime();
        dtHoy = DateTime.Now;
        //Se asignan las fechas
        string sfechaInicio = dtHoy.AddDays(-30).ToString("yyyy-MM-dd"); // Se establece el rango de envio con el día anterior.
        string sfechaFin = dtHoy.AddDays(-30 + 1).ToString("yyyy-MM-dd");

        //Se utiliza un procedimiento para generar la consulta
        string sRes = objConexion.generarSP("pa_SOConsultaExpedienteEnvio", 0);
        if (sRes == "1")
        {
            //Tipo 2, consulta pedimentos sin fecha de pago y con cuentas de gastos
            objConexion.agregarParametroSP("@iTipo", SqlDbType.Int, "3");
            dtbPedimentos = objConexion.ejecutarProcRegistroMultiplesData();
            //Antes de enviar el expediente se consultan los pedimentos para la fecha de pago

            Pedimento objPedimento = new Pedimento();
            string[] sResultado;
            foreach(DataRow fila in dtbPedimentos.Rows)
            {
                sResultado = objPedimento.fn_ConsultaPedimentosRezagados(int.Parse(fila[0].ToString()));
                if (sResultado[0]=="1")
                {
                    fn_EnviarExpedienteUnico(int.Parse(fila[1].ToString()), fila[2].ToString(), int.Parse(fila[3].ToString()), fila[4].ToString(), fila[5].ToString(), fila[6].ToString(), sResultado[1]);
                }
            }
        }
        else
        {
            objResultado.iResultado = 2;
            objResultado.sMensaje = "No hay pedimentos para enviar";
        }
        //se regresa el objeto
        return objResultado;
    }

    #endregion

    #region EXPEDIENTE POR DIA POR PEDIMENTO SOLO CON EL S3
    /// <summary>
    /// Método nuevo para enviar el expediente solo tomando en consideracion archivos en S3
    /// </summary>
    /// <param name="iIdAduana"></param>
    /// <param name="sAduana"></param>
    /// <param name="iIdPatente"></param>
    /// <param name="sPatente"></param>
    /// <param name="sPedimento"></param>
    /// <param name="sFolioPedimento"></param>
    /// <param name="sFechaPago"></param>
    /// <param name="idEnvioEx"></param>
    /// <returns></returns>
    private List<Expediente> ObtenerExpedienteS3(int iIdAduana,string sAduana, int iIdPatente,string sPatente, string sPedimento, string sFolioPedimento,string sFechaPago, string idEnvioEx)
    {
        //Se crea la lista de expediente
        List<Expediente> lstArchivosExpediente = new List<Expediente>();
        List<string> lstFacturasNEncontradas = new List<string>();
        List<Factura> lstFactura;
        List<Factura> lstFacturaTimbrador;
        List<Factura> lstComplemento;
        List<Factura> lstComplementoNAD;
        List<string> lstIdFacturaTimbrador;
        // Se instancia la conexión.
        Conexion objConexion = new Conexion();
        Factura objFactura = new Factura();
        string sQuery = "";
        string[] aAtributosF = { "sNoFactura", "sNombrePDF", "sRutaPDF", "sNombreXML", "sRutaXML", "iIdFactura" };
        string[] aAtributosC = { "sUUID","sNoFactura", "sNombrePDF", "sRutaPDF", "sNombreXML", "sRutaXML", "iIdFactura" };
        string[] aAtributosFT = { "sNoFactura", "sNombrePDF", "sRutaPDF", "sNombreXML", "sRutaXML", "sSerie", "iIdFacturaTimbrador", "sSumaryBilly", "sFactura",
                                  "dTotalFactura","dTotalAnticipo","dSaldoFactura","sMoneda","dtFechaFactura",};

        try
        {
            //Se crea la consulta de las cuentas NAD
            sQuery = @"SELECT tf.idFacturaTimbrador
                            FROM tFacturaTimbrador tf 
                            inner join tOrdenVenta tov on tf.folioOVNADSI = tov.folioOrdenVenta and tov.idEstatus in(3,4,8)
                            inner join tFolioTransitorioSubReferencia tfts on tov.idFolioTransitorio = tfts.idFolioTransitorio
                            inner join tSubReferencia ts on tfts.idSubReferencia = ts.idSubReferencia                            
                            where ts.idAduana = " + iIdAduana + @" and ts.idPatente = " + iIdPatente + @" and ts.pedimento = '" + sPedimento + @"'
                            and tf.idFacturaTimbrador not in (select idFacturaTimbrador from tArchivosFacturaTimbrador where ruta_S3 is not null)
                            group by tf.idFacturaTimbrador";
            lstIdFacturaTimbrador = new List<string>();
            lstIdFacturaTimbrador = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
            lstIdFacturaTimbrador.RemoveAt(0);
            //Se recorre la lista del timbrador
            foreach (string sIdFacturaTimbrador in lstIdFacturaTimbrador)
            {
                Factura oFactura = new Factura();
                oFactura.iIdFactura = int.Parse(sIdFacturaTimbrador);
                objFactura.fn_ValidarFacturaTimbrador(oFactura);
            }

            lstFactura = new List<Factura>();
            lstFacturaTimbrador = new List<Factura>();
            lstComplemento = new List<Factura>();
            lstComplementoNAD = new List<Factura>();

            #region Consultas
            //Consulta FACTURAS DE TERCEROS
            sQuery = @"select (case tf.noFactura when  '' then (CONCAT('FGT',tf.idFactura)) else ( isnull(tf.serie,'')+tf.noFactura) end) AS sNoFactura,
                taf.nomPDF AS sNombrePDF,taf.rutaPDF_S3 AS sRutaPDF, taf.nomXML AS sNombreXML,taf.rutaXML_S3 AS sRutaXML, tf.idFactura as iIdFactura
                from tSubReferencia ts 
                inner join tFactura tf on ts.idSubReferencia = tf.idSubReferencia
                inner join tArchivosFactura taf on tf.idFactura=taf.idFactura
                where ts.idAduana = " + iIdAduana + @" and ts.idPatente = " + iIdPatente + @" and ts.pedimento = '" + sPedimento + @"'
                group by tf.serie,tf.noFactura, taf.nomPDF, taf.rutaPDF_S3, taf.nomXML, taf.rutaXML_S3,tf.idFactura";

            objConexion.ejecutaRecuperaObjetoLista<Factura>(sQuery, aAtributosF, lstFactura);

            sQuery = @"SELECT tf.noSerie+tf.noFactura AS sNoFactura, taf.nomPDF AS sNombrePDF,taf.ruta_S3 +'/'+ taf.nomPDF as sRutaPDF, taf.nomXML AS sNombreXML,taf.ruta_S3 +'/'+ taf.nomXML as sRutaXML, tf.noSerie as sSerie, tf.idFacturaTimbrador as iIdFacturaTimbrador,
                       ISNULL(tsa.numeroPlantaDestino,'') as [sSumaryBilly],tov.cuentaGastos as [sFactura],tdg.total as[dTotalFactura],
                       isnull(tant.monto,0) as [dTotalAnticipo], tdg.total-isnull(tant.monto,0) as[dTotalGeneral],
                       tf.moneda as [sMoneda] ,tf.fechaFactura as [dtFechaFactura]
                       FROM tFacturaTimbrador tf 
                       inner join tArchivosFacturaTimbrador taf ON tf.idFacturaTimbrador=taf.idFacturaTimbrador 
                       inner join tOrdenVenta tov on tf.folioOVNADSI = tov.folioOrdenVenta and tov.idEstatus in(3,4,8)
                       inner join tFolioTransitorioSubReferencia tfts on tov.idFolioTransitorio = tfts.idFolioTransitorio
                       inner join tSubReferencia ts on tfts.idSubReferencia = ts.idSubReferencia
                       left join (select tftsub.idFolioTransitorio,tsa.numeroPlantaDestino from tSubReferenciaAdicional tsa 
                                    inner join tFolioTransitorioSubReferencia tftsub on tsa.idSubReferencia=tftsub.idSubReferencia
                                    inner join tFolioTransitorio tfol on tfol.idFolioTransitorio=tftsub.idFolioTransitorio
                                    inner join tCliente tc on tc.idCliente=tfol.idCliente
                                    where len(isnull(numeroPlantaDestino,''))>2 and tc.rfc in('DVC910102VDA','MME070619C87')
                       group by tftsub.idFolioTransitorio,tsa.numeroPlantaDestino) tsa on tsa.idFolioTransitorio=tfts.idFolioTransitorio
                       INNER JOIN (select 
                                   case when tov.idTipoOrdenVenta!=4 and tov.timbrada=0 
                                   then
                                   sum(cast(td.importeConvertido+(CASE WHEN td.idTipoOrdenRegistro=5
                                                          		THEN isnull(td.iva,0)
                                                          		ELSE
                                                               case when td.idMoneda=2 THEN
                                                               case when isnull(tasaIva,0) in(16,8,4) 
                                                                   then importeConvertido*(isnull(tasaIva,0)*0.01)
                                                                   else importeConvertido*isnull(tasaIva,0) end
                                                               ELSE iva END
                                                           END
                                           )-(case when td.idMoneda=2
                                                       then importeConvertido*isnull(tasaRetencion,0)
                                                       else isnull(retencion,0) end) as numeric(32,2)))
                                   else
                                   cast(sum(importeConvertido+(CASE WHEN td.idTipoOrdenRegistro=5
                                                           THEN isnull(td.iva,0)
                                                           ELSE
                                                               case when isnull(tasaIva,0) in(16,8,4) 
                                                                   then cast(importeConvertido*(isnull(tasaIva,0)*0.01)as money)
                                                                   else cast(importeConvertido*isnull(tasaIva,0)as money) 
                                                                   end 
                                                           END
                                                               )-(case when td.idMoneda=2
                                                       then importeConvertido*isnull(tasaRetencion,0)
                                                       else isnull(retencion,0) end))as numeric(32,2))
                                   end  as total, TD.idOrdenVenta
                                               FROM tDetalleOrdenVenta TD 
                                               inner join tOrdenVenta tov on tov.idOrdenVenta=td.idOrdenVenta
                                               group by TD.idOrdenVenta,tov.idTipoOrdenVenta,tov.timbrada) AS tdg on tdg.idOrdenVenta=tov.idOrdenVenta
                       LEFT JOIN (SELECT TOV1.idOrdenVenta,sum(TA.monto) monto,sum(TA.montoInforme) montoInforme 
                                                           FROM tAnticipo TA 
                                                           INNER JOIN tSubReferencia TS ON TS.idSubReferencia=TA.idSubreferencia 
                                                           INNER JOIN tFolioTransitorioSubReferencia TTT ON TTT.idSubReferencia=TS.idSubReferencia 
                                                           INNER JOIN tOrdenVenta TOV1 ON TOV1.idFolioTransitorio=TTT.idFolioTransitorio 
                                                           WHERE TOV1.idTipoOrdenVenta!=4 
                                                           GROUP BY TOV1.idOrdenVenta) tant ON tant.idOrdenVenta = tov.idOrdenVenta
                       where ts.idAduana = " + iIdAduana + @" and ts.idPatente = " + iIdPatente + @" and ts.pedimento = '" + sPedimento + @"'
                       group by  tf.noSerie,tf.noFactura, taf.nomPDF, taf.nomXML,taf.ruta_S3, taf.rutaXML,tf.noSerie, 
                       tf.idFacturaTimbrador,tsa.numeroPlantaDestino,tov.cuentaGastos,tdg.total,tant.monto,tf.moneda ,tf.fechaFactura";

            objConexion.ejecutaRecuperaObjetoLista<Factura>(sQuery, aAtributosFT, lstFacturaTimbrador);

            //CONSULTA COMPLEMENTOS Terceros
            sQuery = @"select tc.UUID,(case tc.noComplementoPago when '' then (CONCAT('CP',tc.idComplementoPago)) else (isnull(serie,'')+tc.noComplementoPago) end) AS sNoFactura,
                       tac.nomPDF AS sNombrePDF, tac.ruta_S3+'.pdf' AS sRutaPDF,  tac.nomXML AS sNombreXML,tac.ruta_S3+'.xml' AS sRutaXML, tc.idComplementoPago AS iIdFactura
                                 from tComplementoPago tc
                                 inner join (select tff.idComplementoPago from tFactura tff inner join tSubReferencia ts on ts.idSubReferencia=tff.idSubReferencia
                                  				where ts.idAduana=" + iIdAduana + @" and ts.idPatente= " + iIdPatente + @" and ts.pedimento  = '" + sPedimento + @"'
                                  		    ) tf on tf.idComplementoPago=tc.idComplementoPago
                                 inner join tArchivosComplementoPago tac on tac.idComplementoPago=tc.idComplementoPago
                                 group by tc.UUID,tc.serie,tc.noComplementoPago, tac.nomPDF, tac.ruta_S3, tac.nomXML,tc.idComplementoPago";

            objConexion.ejecutaRecuperaObjetoLista<Factura>(sQuery, aAtributosC, lstComplemento);

            //CONSULTA COMPLEMENTOS NAD
            sQuery = @"select tc.serie+tc.folio as sNoFactura,
                                tac.nomPDF AS sNombrePDF,
                                tac.ruta_S3 +'/'+ tac.nomPDF as sRutaPDF,
                                tac.nomXML AS sNombreXML,
                                tac.ruta_S3 +'/'+ tac.nomXML as sRutaXML,
                                tc.idComplementoPagoNAD as iIdFactura
                              FROM tComplementoPagoNAD tc
                                 inner join tFacturaTimbrador tf ON tf.idComplementoPagoNAD=tc.idComplementoPagoNAD
                                 inner join tArchivosComplementoNAD tac ON tac.idComplementoPagoNAD=tc.idComplementoPagoNAD
                                 inner join tOrdenVenta tov on tf.folioOVNADSI = tov.folioOrdenVenta and tov.idEstatus in(3,4,8)
                                 inner join tFolioTransitorioSubReferencia tfts on tov.idFolioTransitorio = tfts.idFolioTransitorio
                                 inner join tSubReferencia ts on tfts.idSubReferencia = ts.idSubReferencia   
                              where ts.idAduana = " + iIdAduana + @" and ts.idPatente = "+ iIdPatente + @" and ts.pedimento = '"+ sPedimento + @"' 
                              group by tc.serie,tc.folio,tac.nomPDF, tac.nomXML,tac.ruta_S3,tc.idComplementoPagoNAD";

            objConexion.ejecutaRecuperaObjetoLista<Factura>(sQuery, aAtributosF, lstComplementoNAD);

            #endregion

            //Ruta donde se van a descargar los archivos
            string sRutaDescarga = HttpContext.Current.Server.MapPath("../Documentos/Expediente/");

            #region Proceso Complementos Terceros
            // Ciclo que crea los archivos .pdf y .xml de los complementos de pago.
            for (int i = 0; i < lstComplemento.Count; i++)
            {
                lstComplemento[i].sNoFactura = lstComplemento[i].sNoFactura.Replace('/', '-').Replace('\\', '-');
                byte[] aBytesXML = new byte[0];
                byte[] aBytesPDF = new byte[0];
                bool bXML = true;
                bool bPDF = true;
                string sErrorPDF = "";
                string sErrorXML = "";
                string sRutaFinal = "";

                if (!String.IsNullOrWhiteSpace(lstComplemento[i].sNombrePDF))
                {
                    //Se asigna la ruta final
                    sRutaFinal = sRutaDescarga + lstComplemento[i].sNombrePDF;
                    //Se instancia la clase
                    ServicioS3 objServicio = new ServicioS3();
                    bool bResultado = objServicio.fn_ObtenerArchivoS3(lstComplemento[i].sRutaPDF, lstComplemento[i].sNombrePDF, sRutaDescarga);
                    //Se verifica si se pudo descargar correctamente el archivo en carpeta local
                    if (bResultado)
                    {
                        //Se convierte el archivo en byte                               
                        aBytesPDF = System.IO.File.ReadAllBytes(sRutaFinal);
                        //Se eliminan los archivos creados en el proyecto
                        if (File.Exists(sRutaFinal))
                        {
                            File.Delete(sRutaFinal);
                        }
                    }
                    else
                    {
                        //Existe error al descargar archivo del S3
                        bPDF = false;
                        sErrorPDF = lstComplemento[i].sNoFactura + "|" + sFolioPedimento + "|" + "Existe error al descargar archivo del S3";
                        lstFacturasNEncontradas.Add(sErrorPDF);
                    }
                }
                else
                {
                    bPDF = false;
                }

                if (!String.IsNullOrWhiteSpace(lstComplemento[i].sNombreXML))
                {
                    sRutaFinal = sRutaDescarga + lstComplemento[i].sNombreXML;

                    ServicioS3 objServicio = new ServicioS3();
                    bool bResultado = objServicio.fn_ObtenerArchivoS3(lstComplemento[i].sRutaXML, lstComplemento[i].sNombreXML, sRutaDescarga);
                    //Se verifica si se pudo descargar correctamente el archivo en carpeta local
                    if (bResultado)
                    {
                        //Se convierte el archivo en byte                               
                        aBytesXML = System.IO.File.ReadAllBytes(sRutaFinal);
                        //Se eliminan los archivos creados en el proyecto
                        if (File.Exists(sRutaFinal))
                        {
                            File.Delete(sRutaFinal);
                        }
                    }
                    else
                    {
                        //Existe error al descargar archivo del S3
                        bXML = false;
                        sErrorPDF = lstComplemento[i].sNoFactura + "|" + sFolioPedimento + "|" + "Existe error al descargar archivo del S3";
                        lstFacturasNEncontradas.Add(sErrorPDF);
                    }
                }
                else
                {
                    bXML = false;
                    sErrorPDF = lstComplemento[i].sNoFactura + "|" + sFolioPedimento + "|" + "No tiene archivo XML";
                    lstFacturasNEncontradas.Add(sErrorPDF);
                }

                DateTime dtFP;
                dtFP = DateTime.TryParse(sFechaPago, out dtFP) ? dtFP : DateTime.Today;
                Expediente oArchivoExpedientePDF = new Expediente();
                Expediente oArchivoExpedienteXML = new Expediente();

                // 2031- COMPLEMENTOS DE PAGO.
                oArchivoExpedienteXML.sPatente = sPatente;
                oArchivoExpedienteXML.sAduana = sAduana;
                oArchivoExpedienteXML.sPedimento = sPedimento;
                oArchivoExpedienteXML.dtFechaPago = dtFP;// duda de este campo
                oArchivoExpedienteXML.sFechaPago = sFechaPago;
                oArchivoExpedienteXML.iIdEtiqueta = 2031;
                oArchivoExpedienteXML.sNombreArchivo = lstComplemento[i].sNoFactura + ".xml";
                oArchivoExpedienteXML.sNoFactura = lstComplemento[i].sNoFactura;
                oArchivoExpedienteXML.iIdDocumento = lstComplemento[i].iIdFactura;
                oArchivoExpedienteXML.sUuid = lstComplemento[i].sUUID;
                if (bXML) // Si se ubico el archivo, se envia la información.
                {
                    oArchivoExpedienteXML.sNombreArchivoDescargaZIP = ""; // NOMENTLATURA STANDAR - PATENTECVEADUANAPEDIMENTO.zip
                    oArchivoExpedienteXML.aArchivoBytes = aBytesXML;
                    oArchivoExpedienteXML.sNombreArchivoDescarga = lstComplemento[i].sNoFactura + ".xml";

                    lstArchivosExpediente.Add(oArchivoExpedienteXML);
                }
                else
                {
                    //Registra log error.
                    fn_RegistrarLogExpediente(oArchivoExpedienteXML, 2, "Error al obtener el archivo del servidor. |" + sErrorXML, idEnvioEx);
                }

                oArchivoExpedientePDF.sPatente = sPatente;
                oArchivoExpedientePDF.sAduana = sAduana;
                oArchivoExpedientePDF.sPedimento = sPedimento;
                oArchivoExpedientePDF.dtFechaPago = dtFP;// duda de este campo
                oArchivoExpedientePDF.sFechaPago = sFechaPago;
                oArchivoExpedientePDF.iIdEtiqueta = 2031;
                oArchivoExpedientePDF.sNombreArchivo = lstComplemento[i].sNoFactura + ".pdf";
                oArchivoExpedientePDF.sNoFactura = lstComplemento[i].sNoFactura;
                oArchivoExpedientePDF.iIdDocumento = lstComplemento[i].iIdFactura;
                oArchivoExpedientePDF.sUuid = lstComplemento[i].sUUID;
                if (bPDF) // Si se ubico el archivo, se envia la información.
                {
                    oArchivoExpedientePDF.sNombreArchivoDescargaZIP = "";
                    oArchivoExpedientePDF.aArchivoBytes = aBytesPDF;
                    oArchivoExpedientePDF.sNombreArchivoDescarga = lstComplemento[i].sNoFactura + ".pdf";

                    lstArchivosExpediente.Add(oArchivoExpedientePDF);
                }
                else
                {
                    //Registra log error.
                    fn_RegistrarLogExpediente(oArchivoExpedientePDF, 2, "Error al obtener el archivo del servidor. |" + sErrorPDF, idEnvioEx);
                }

            }
            #endregion

            #region Proceso Facturas
            // Ciclo que crea los archivos .pdf y .xml de las facturas de gastos terceros.
            for (int i = 0; i < lstFactura.Count; i++)
            {
                lstFactura[i].sNoFactura = lstFactura[i].sNoFactura.Replace('/', '-').Replace('\\', '-');
                byte[] aBytesXML = new byte[0];
                byte[] aBytesPDF = new byte[0];
                bool bXML = true;
                bool bPDF = true;
                string sErrorPDF = "";
                string sErrorXML = "";
                string sRutaFinal = "";

                if (!String.IsNullOrWhiteSpace(lstFactura[i].sNombrePDF))
                {
                    sRutaFinal = sRutaDescarga + lstFactura[i].sNombrePDF;
                    ServicioS3 objServicio = new ServicioS3();
                    bool bResultado = objServicio.fn_ObtenerArchivoS3(lstFactura[i].sRutaPDF, lstFactura[i].sNombrePDF, sRutaDescarga);
                    //Se verifica si se pudo descargar correctamente el archivo en carpeta local
                    if (bResultado)
                    {
                        //Se convierte el archivo en byte                               
                        aBytesPDF = System.IO.File.ReadAllBytes(sRutaFinal);
                        //Se eliminan los archivos creados en el proyecto
                        if (File.Exists(sRutaFinal))
                        {
                            File.Delete(sRutaFinal);
                        }
                    }
                    else
                    {
                        //Existe error al descargar archivo del S3
                        bPDF = false;
                        sErrorPDF = lstFactura[i].sNoFactura + "|" + sFolioPedimento + "|" + "Existe error al descargar archivo del S3";
                        lstFacturasNEncontradas.Add(sErrorPDF);
                    }
                }
                else
                {
                    bPDF = false;
                }

                if (!String.IsNullOrWhiteSpace(lstFactura[i].sNombreXML))
                {
                    sRutaFinal = sRutaDescarga + lstFactura[i].sNombreXML;

                    ServicioS3 objServicio = new ServicioS3();
                    bool bResultado = objServicio.fn_ObtenerArchivoS3(lstFactura[i].sRutaXML, lstFactura[i].sNombreXML, sRutaDescarga);
                    //Se verifica si se pudo descargar correctamente el archivo en carpeta local
                    if (bResultado)
                    {
                        //Se convierte el archivo en byte                               
                        aBytesXML = System.IO.File.ReadAllBytes(sRutaFinal);
                        //Se eliminan los archivos creados en el proyecto
                        if (File.Exists(sRutaFinal))
                        {
                            File.Delete(sRutaFinal);
                        }
                    }
                    else
                    {
                        //Existe error al descargar archivo del S3
                        bXML = false;
                        sErrorPDF = lstFactura[i].sNoFactura + "|" + sFolioPedimento + "|" + "Existe error al descargar archivo del S3";
                        lstFacturasNEncontradas.Add(sErrorPDF);
                    }
                }
                else
                {
                    bXML = false;
                    sErrorPDF = lstFactura[i].sNoFactura + "|" +sFolioPedimento + "|" + "No tiene archivo XML";
                    lstFacturasNEncontradas.Add(sErrorPDF);
                }

                DateTime dtFP;
                dtFP = DateTime.TryParse(sFechaPago, out dtFP) ? dtFP : DateTime.Today;
                Expediente oArchivoExpedientePDF = new Expediente();
                Expediente oArchivoExpedienteXML = new Expediente();

                // 16- CUENTA DE GASTOS TERCEROS.
                oArchivoExpedienteXML.sPatente = sPatente;
                oArchivoExpedienteXML.sAduana = sAduana;
                oArchivoExpedienteXML.sPedimento = sPedimento;
                oArchivoExpedienteXML.dtFechaPago = dtFP;
                oArchivoExpedienteXML.sFechaPago = sFechaPago;
                oArchivoExpedienteXML.iIdEtiqueta = 16;
                oArchivoExpedienteXML.sNombreArchivo = lstFactura[i].sNoFactura + ".xml";
                oArchivoExpedienteXML.sNoFactura = lstFactura[i].sNoFactura;
                oArchivoExpedienteXML.iIdDocumento = lstFactura[i].iIdFactura;
                if (bXML) // Si se ubico el archivo, se envia la información.
                {
                    oArchivoExpedienteXML.sNombreArchivoDescargaZIP = sPatente + sAduana + sPedimento + ".zip"; // NOMENTLATURA STANDAR - PATENTECVEADUANAPEDIMENTO.zip
                    oArchivoExpedienteXML.aArchivoBytes = aBytesXML;
                    oArchivoExpedienteXML.sNombreArchivoDescarga = lstFactura[i].sNoFactura + ".xml";

                    lstArchivosExpediente.Add(oArchivoExpedienteXML);
                }
                else
                {
                    //Registra log error.
                    fn_RegistrarLogExpediente(oArchivoExpedienteXML, 2, "Error al obtener el archivo del servidor. |" + sErrorXML, idEnvioEx);
                }

                oArchivoExpedientePDF.sPatente = sPatente;
                oArchivoExpedientePDF.sAduana = sAduana;
                oArchivoExpedientePDF.sPedimento = sPedimento;
                oArchivoExpedientePDF.dtFechaPago = dtFP;
                oArchivoExpedientePDF.sFechaPago = sFechaPago;
                oArchivoExpedientePDF.iIdEtiqueta = 16;
                oArchivoExpedientePDF.sNombreArchivo = lstFactura[i].sNoFactura + ".pdf";
                oArchivoExpedientePDF.sNoFactura = lstFactura[i].sNoFactura;
                oArchivoExpedientePDF.iIdDocumento = lstFactura[i].iIdFactura;
                if (bPDF) // Si se ubico el archivo, se envia la información.
                {
                    oArchivoExpedientePDF.sNombreArchivoDescargaZIP = sPatente + sAduana + sPedimento + ".zip";
                    oArchivoExpedientePDF.aArchivoBytes = aBytesPDF;
                    oArchivoExpedientePDF.sNombreArchivoDescarga = lstFactura[i].sNoFactura + ".pdf";

                    lstArchivosExpediente.Add(oArchivoExpedientePDF);
                }
                else
                {
                    //Registra log error.
                    fn_RegistrarLogExpediente(oArchivoExpedientePDF, 2, "Error al obtener el archivo del servidor. |" + sErrorPDF, idEnvioEx);
                }
            }
            #endregion

            #region Proceso Cuenta Gastos
            // Ciclo que obtiene los archivos .pdf y .xml de facturas de nadglobal.
            for (int i = 0; i < lstFacturaTimbrador.Count; i++)
            {
                byte[] aBytesXML = new byte[0];
                byte[] aBytesPDF = new byte[0];
                bool bXML = true;
                bool bPDF = true;
                string sErrorPDF = "";
                string sErrorXML = "";
                string sRutaFinal = "";

                if (!String.IsNullOrWhiteSpace(lstFacturaTimbrador[i].sNombrePDF))
                {
                    sRutaFinal = sRutaDescarga + lstFacturaTimbrador[i].sNombrePDF;

                    ServicioS3 objServicio = new ServicioS3();
                    bool bResultado = objServicio.fn_ObtenerArchivoS3(lstFacturaTimbrador[i].sRutaPDF, lstFacturaTimbrador[i].sNombrePDF, sRutaDescarga);
                    //Se verifica si se pudo descargar correctamente el archivo en carpeta local
                    if (bResultado)
                    {
                        //Se convierte el archivo en byte                               
                        aBytesPDF = System.IO.File.ReadAllBytes(sRutaFinal);
                        //Se eliminan los archivos creados en el proyecto
                        if (File.Exists(sRutaFinal))
                        {
                            File.Delete(sRutaFinal);
                        }
                    }
                    else
                    {
                        //Existe error al descargar archivo del S3
                        bPDF = false;
                        sErrorPDF = lstFacturaTimbrador[i].sNoFactura + "|" + sFolioPedimento + "|" + "Existe error al descargar archivo del S3";
                        lstFacturasNEncontradas.Add(sErrorPDF);
                    }
                }
                else
                {
                    bPDF = false;
                }

                if (!String.IsNullOrWhiteSpace(lstFacturaTimbrador[i].sNombreXML))
                {
                    sRutaFinal = sRutaDescarga + lstFacturaTimbrador[i].sNombreXML;
                    ServicioS3 objServicio = new ServicioS3();
                    bool bResultado = objServicio.fn_ObtenerArchivoS3(lstFacturaTimbrador[i].sRutaXML, lstFacturaTimbrador[i].sNombreXML, sRutaDescarga);
                    //Se verifica si se pudo descargar correctamente el archivo en carpeta local
                    if (bResultado)
                    {
                        //Se convierte el archivo en byte                               
                        aBytesXML = System.IO.File.ReadAllBytes(sRutaFinal);
                        //Se eliminan los archivos creados en el proyecto
                        if (File.Exists(sRutaFinal))
                        {
                            File.Delete(sRutaFinal);
                        }
                    }
                    else
                    {
                        //Existe error al descargar archivo del S3
                        bXML = false;
                        sErrorPDF = lstFacturaTimbrador[i].sNoFactura + "|" + sFolioPedimento + "|" + "Existe error al descargar archivo del S3";
                        lstFacturasNEncontradas.Add(sErrorPDF);
                    }
                }
                else
                {
                    bXML = false;
                    sErrorPDF = lstFacturaTimbrador[i].sNoFactura + "|" + sFolioPedimento + "|" + "No tiene archivo XML";
                    lstFacturasNEncontradas.Add(sErrorPDF);
                }


                //Se llenan variables que se enviaran de respuesta
                DateTime dtFP;
                dtFP = DateTime.TryParse(sFechaPago, out dtFP) ? dtFP : DateTime.Today;
                Expediente oArchivoExpedientePDF = new Expediente();
                Expediente oArchivoExpedienteXML = new Expediente();

                // 7 - CUENTA DE GASTOS NAD.
                //Archivo XML
                oArchivoExpedienteXML.sPatente = sPatente;
                oArchivoExpedienteXML.sAduana = sAduana;
                oArchivoExpedienteXML.sPedimento = sPedimento;
                oArchivoExpedienteXML.dtFechaPago = dtFP;
                oArchivoExpedienteXML.sFechaPago = sFechaPago;
                oArchivoExpedienteXML.iIdEtiqueta = 7;
                oArchivoExpedienteXML.sNombreArchivo = lstFacturaTimbrador[i].sNoFactura + ".xml";
                oArchivoExpedienteXML.sNoFactura = lstFacturaTimbrador[i].sNoFactura;
                oArchivoExpedienteXML.iIdDocumento = lstFacturaTimbrador[i].iIdFacturaTimbrador;
                //Campos adicionales para Facturas NAD
                oArchivoExpedienteXML.sSummaryBilly = lstFacturaTimbrador[i].sSumaryBilly;
                oArchivoExpedienteXML.sFactura = lstFacturaTimbrador[i].sFactura;
                oArchivoExpedienteXML.dTotalFactura = lstFacturaTimbrador[i].dTotalFactura;
                oArchivoExpedienteXML.dAnticipoFactura = lstFacturaTimbrador[i].dTotalAnticipo;
                oArchivoExpedienteXML.dSaldoFactura = lstFacturaTimbrador[i].dSaldoFactura;
                oArchivoExpedienteXML.sMoneda = lstFacturaTimbrador[i].sMoneda;
                oArchivoExpedienteXML.dtFechaFactura = lstFacturaTimbrador[i].dtFechaFactura;

                if (bXML) // Si se ubico el archivo, se envia la información.
                {
                    oArchivoExpedienteXML.sNombreArchivoDescargaZIP = sPatente + sAduana + sPedimento + ".zip";
                    oArchivoExpedienteXML.aArchivoBytes = aBytesXML;
                    oArchivoExpedienteXML.sNombreArchivoDescarga = lstFacturaTimbrador[i].sNoFactura + ".xml";

                    lstArchivosExpediente.Add(oArchivoExpedienteXML);
                }
                else
                {
                    //Registra log error.
                    fn_RegistrarLogExpediente(oArchivoExpedienteXML, 2, "Error al obtener el archivo del servidor. |" + sErrorXML, idEnvioEx);
                }

                //Archivo PDF
                oArchivoExpedientePDF.sPatente = sPatente;
                oArchivoExpedientePDF.sAduana = sAduana;
                oArchivoExpedientePDF.sPedimento = sPedimento;
                oArchivoExpedientePDF.dtFechaPago = dtFP;
                oArchivoExpedientePDF.sFechaPago = sFechaPago;
                oArchivoExpedientePDF.iIdEtiqueta = 7;
                oArchivoExpedientePDF.sNombreArchivo = lstFacturaTimbrador[i].sNoFactura + ".pdf";
                oArchivoExpedientePDF.sNoFactura = lstFacturaTimbrador[i].sNoFactura;
                oArchivoExpedientePDF.iIdDocumento = lstFacturaTimbrador[i].iIdFacturaTimbrador;
                //Campos adicionales para Facturas NAD
                oArchivoExpedientePDF.sSummaryBilly = lstFacturaTimbrador[i].sSumaryBilly;
                oArchivoExpedientePDF.sFactura = lstFacturaTimbrador[i].sFactura;
                oArchivoExpedientePDF.dTotalFactura = lstFacturaTimbrador[i].dTotalFactura;
                oArchivoExpedientePDF.dAnticipoFactura = lstFacturaTimbrador[i].dTotalAnticipo;
                oArchivoExpedientePDF.dSaldoFactura = lstFacturaTimbrador[i].dSaldoFactura;
                oArchivoExpedientePDF.sMoneda = lstFacturaTimbrador[i].sMoneda;
                oArchivoExpedientePDF.dtFechaFactura = lstFacturaTimbrador[i].dtFechaFactura;

                if (bPDF) // Si se ubico el archivo, se envia la información.
                {
                    oArchivoExpedientePDF.sNombreArchivoDescargaZIP = sPatente + sAduana + sPedimento + ".zip";
                    oArchivoExpedientePDF.aArchivoBytes = aBytesPDF;
                    oArchivoExpedientePDF.sNombreArchivoDescarga = lstFacturaTimbrador[i].sNoFactura + ".pdf";

                    lstArchivosExpediente.Add(oArchivoExpedientePDF);
                }
                else
                {
                    //Registra log error.
                    fn_RegistrarLogExpediente(oArchivoExpedientePDF, 2, "Error al obtener el archivo del servidor. |" + sErrorPDF, idEnvioEx);
                }
            }
            #endregion

            #region Proceso Complementos Pago NAD
            // Ciclo que obtiene los archivos .pdf y .xml de facturas de nadglobal.
            for (int i = 0; i < lstComplementoNAD.Count; i++)
            {
                byte[] aBytesXML = new byte[0];
                byte[] aBytesPDF = new byte[0];
                bool bXML = true;
                bool bPDF = true;
                string sErrorPDF = "";
                string sErrorXML = "";
                string sRutaFinal = "";

                if (!String.IsNullOrWhiteSpace(lstComplementoNAD[i].sNombrePDF))
                {
                    sRutaFinal = sRutaDescarga + lstComplementoNAD[i].sNombrePDF;

                    ServicioS3 objServicio = new ServicioS3();
                    bool bResultado = objServicio.fn_ObtenerArchivoS3(lstComplementoNAD[i].sRutaPDF, lstComplementoNAD[i].sNombrePDF, sRutaDescarga);
                    //Se verifica si se pudo descargar correctamente el archivo en carpeta local
                    if (bResultado)
                    {
                        //Se convierte el archivo en byte                               
                        aBytesPDF = System.IO.File.ReadAllBytes(sRutaFinal);
                        //Se eliminan los archivos creados en el proyecto
                        if (File.Exists(sRutaFinal))
                        {
                            File.Delete(sRutaFinal);
                        }
                    }
                    else
                    {
                        //Existe error al descargar archivo del S3
                        bPDF = false;
                        sErrorPDF = lstComplementoNAD[i].sNoFactura + "|" + sFolioPedimento + "|" + "Existe error al descargar archivo del S3";
                        lstFacturasNEncontradas.Add(sErrorPDF);
                    }
                }
                else
                {
                    bPDF = false;
                }

                if (!String.IsNullOrWhiteSpace(lstComplementoNAD[i].sNombreXML))
                {
                    sRutaFinal = sRutaDescarga + lstComplementoNAD[i].sNombreXML;
                    ServicioS3 objServicio = new ServicioS3();
                    bool bResultado = objServicio.fn_ObtenerArchivoS3(lstComplementoNAD[i].sRutaXML, lstComplementoNAD[i].sNombreXML, sRutaDescarga);
                    //Se verifica si se pudo descargar correctamente el archivo en carpeta local
                    if (bResultado)
                    {
                        //Se convierte el archivo en byte                               
                        aBytesXML = System.IO.File.ReadAllBytes(sRutaFinal);
                        //Se eliminan los archivos creados en el proyecto
                        if (File.Exists(sRutaFinal))
                        {
                            File.Delete(sRutaFinal);
                        }
                    }
                    else
                    {
                        //Existe error al descargar archivo del S3
                        bXML = false;
                        sErrorPDF = lstComplementoNAD[i].sNoFactura + "|" + sFolioPedimento + "|" + "Existe error al descargar archivo del S3";
                        lstFacturasNEncontradas.Add(sErrorPDF);
                    }
                }
                else
                {
                    bXML = false;
                    sErrorPDF = lstComplementoNAD[i].sNoFactura + "|" + sFolioPedimento + "|" + "No tiene archivo XML";
                    lstFacturasNEncontradas.Add(sErrorPDF);
                }


                //Se llenan variables que se enviaran de respuesta
                DateTime dtFP;
                dtFP = DateTime.TryParse(sFechaPago, out dtFP) ? dtFP : DateTime.Today;
                Expediente oArchivoExpedientePDF = new Expediente();
                Expediente oArchivoExpedienteXML = new Expediente();

                // 7 - CUENTA DE GASTOS NAD.
                //Archivo XML
                oArchivoExpedienteXML.iComplementoNAD = lstComplementoNAD[i].iIdFactura;
                oArchivoExpedienteXML.sPatente = sPatente;
                oArchivoExpedienteXML.sAduana = sAduana;
                oArchivoExpedienteXML.sPedimento = sPedimento;
                oArchivoExpedienteXML.dtFechaPago = dtFP;
                oArchivoExpedienteXML.sFechaPago = sFechaPago;
                oArchivoExpedienteXML.iIdEtiqueta = 2032;
                oArchivoExpedienteXML.sNombreArchivo = lstComplementoNAD[i].sNoFactura + ".xml";
                oArchivoExpedienteXML.sNoFactura = lstComplementoNAD[i].sNoFactura;
                oArchivoExpedienteXML.iIdDocumento = lstComplementoNAD[i].iIdFactura;

                if (bXML) // Si se ubico el archivo, se envia la información.
                {
                    oArchivoExpedienteXML.sNombreArchivoDescargaZIP = sPatente + sAduana + sPedimento + ".zip";
                    oArchivoExpedienteXML.aArchivoBytes = aBytesXML;
                    oArchivoExpedienteXML.sNombreArchivoDescarga = lstComplementoNAD[i].sNoFactura + ".xml";

                    lstArchivosExpediente.Add(oArchivoExpedienteXML);
                }
                else
                {
                    //Registra log error.
                    fn_RegistrarLogExpediente(oArchivoExpedienteXML, 2, "Error al obtener el archivo del servidor. |" + sErrorXML, idEnvioEx);
                }

                //Archivo PDF
                oArchivoExpedientePDF.iComplementoNAD = lstComplementoNAD[i].iIdFactura;
                oArchivoExpedientePDF.sPatente = sPatente;
                oArchivoExpedientePDF.sAduana = sAduana;
                oArchivoExpedientePDF.sPedimento = sPedimento;
                oArchivoExpedientePDF.dtFechaPago = dtFP;
                oArchivoExpedientePDF.sFechaPago = sFechaPago;
                oArchivoExpedientePDF.iIdEtiqueta = 2032;
                oArchivoExpedientePDF.sNombreArchivo = lstComplementoNAD[i].sNoFactura + ".pdf";
                oArchivoExpedientePDF.sNoFactura = lstComplementoNAD[i].sNoFactura;
                oArchivoExpedientePDF.iIdDocumento = lstComplementoNAD[i].iIdFactura;

                if (bPDF) // Si se ubico el archivo, se envia la información.
                {
                    oArchivoExpedientePDF.sNombreArchivoDescargaZIP = sPatente + sAduana + sPedimento + ".zip";
                    oArchivoExpedientePDF.aArchivoBytes = aBytesPDF;
                    oArchivoExpedientePDF.sNombreArchivoDescarga = lstComplementoNAD[i].sNoFactura + ".pdf";

                    lstArchivosExpediente.Add(oArchivoExpedientePDF);
                }
                else
                {
                    //Registra log error.
                    fn_RegistrarLogExpediente(oArchivoExpedientePDF, 2, "Error al obtener el archivo del servidor. |" + sErrorPDF, idEnvioEx);
                }
            }
            #endregion

        }
        catch (Exception ex)
        {
            lstArchivosExpediente = new List<Expediente>();
            Expediente oAEXML = new Expediente();
            fn_RegistrarLogExpediente(oAEXML, 2, "Error:" + ex.Message, idEnvioEx);
        }
        return lstArchivosExpediente;
    }
    #endregion

    #region EXPEDIENTE POR HORA 
    private Resultado fn_EnviarExpedientePorHora(int iNumeroDias)
    {
        //Objeto a devolver
        Resultado objResultado;
        Conexion objConexion = new Conexion();
        DataTable dtbPedimentos;
        //Se obtiene el dia de ejecucion
        DateTime dtHoy = DateTime.Now;
        //Consulta para obtener los pedimentos de un dia anterior
        string sQuery;
        //comprueba si es la instancia de pruebas
        string sRuta = HttpContext.Current.Request.Url.ToString();
        //Se asignan las fechas
        string sFechaHoy = dtHoy.ToString("yyyy-MM-dd HH:mm:ss");
        string sFechaMinima = dtHoy.AddHours(-2).ToString("yyyy-MM-dd HH:mm:ss");

        //Se utiliza un procedimiento para generar la consulta
        string sRes = objConexion.generarSP("pa_SOConsultaExpedienteEnvio", 0);
        if (sRes == "1")
        {
            //Tipo 1, consulta por hora
            objConexion.agregarParametroSP("@iTipo", SqlDbType.Int,"1");
            dtbPedimentos = objConexion.ejecutarProcRegistroMultiplesData();
        }
        else
        {
            dtbPedimentos = null;
        }
        //Se genera la consulta para obtener los pedimentos del dia anterior a la fecha dada
     //   sQuery = @"SELECT top 100 
     //               ts.idAduana as iIdAduana,
     //               ca.aduana as sAduana,
     //               ts.idPatente as iIdPatente,
     //               cp.patente as sPatente,ts.pedimento as sPedimento,
     //               ca.aduana + '-' + cp.patente + '-' + ts.pedimento as sFolioPedimento, 
     //               FORMAt(tp.fechaPago,'yyyy-MM-dd') as sFechaPago
     //               FROM tFacturaTimbrador tf 
     //               inner join tOrdenVenta tov on tf.folioOVNADSI = tov.folioOrdenVenta and tov.idEstatus in(3,8)
     //               inner join tFolioTransitorioSubReferencia tfts on tov.idFolioTransitorio = tfts.idFolioTransitorio
     //               inner join tSubReferencia ts on tfts.idSubReferencia = ts.idSubReferencia
     //               inner join cAduana ca on ts.idAduana = ca.idAduana
     //               inner join cPatente cp on ts.idPatente = cp.idPatente
     //               inner join tPedimento tp on (ts.idAduana = tp.idAduana
     //               and ts.idPatente = tp.idPatente
     //               and ts.pedimento = tp.pedimento)
     //               --where tf.fechaFactura between '" + sFechaMinima + "' and '" + sFechaHoy + @"' 
     //               --and tp.fechaPago is not null
     //               --and concat(ca.aduana,cp.patente,ts.pedimento) not in(select concat(tl.Aduana,tl.Patente,tl.Pedimento) pedim from tLogEnvioExpediente tl
					//--							                    group by tl.Aduana,tl.Patente,tl.Pedimento)
     //               --where ca.aduana='800' and cp.patente='1680' and tp.pedimento='3021034'
     //               group by ca.aduana,ts.idAduana, cp.patente,ts.idPatente, ts.pedimento,tp.fechaPago";
        //dtbPedimentos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);

        //Se mandan los expedientes con el envio general
        objResultado = fn_EnviarExpedienteGral(dtbPedimentos, sFechaHoy, sFechaMinima, dtHoy);

        //se regresa el objeto
        return objResultado;
    }
    #endregion

    #region ENVIO GENERAL EXPEDIENTES
    /// <summary>
    /// Método para obtener los expedientes y enviarlos a concor a parti de un datatable de pedimentos
    /// </summary>
    /// <param name="dtbPedimentos"></param>
    /// <param name="sFechaHoy"></param>
    /// <param name="sFechaMinima"></param>
    /// <param name="dtHoy"></param>
    /// <returns></returns>
    private Resultado fn_EnviarExpedienteGral(DataTable dtbPedimentos,string sFechaHoy,string sFechaMinima,DateTime dtHoy)
    {
        //Objeto a devolver
        Resultado objResultado = new Resultado();
        //comprueba si es la instancia de pruebas
        string sRuta = HttpContext.Current.Request.Url.ToString();

        //Se recorren los pedimentos de uno en uno y se envia el expediente para
        //minimizar el tiempo de traer primero todo y despues enviar todo
        foreach (DataRow oPedimento in dtbPedimentos.Rows)
        {
            List<Expediente> lstExpediente;
            int errores = 0;
            int enviados = 0;
            string observacion = "";
            try
            {
                //inicia el proceso para ir recuperando los docuentos de cada expediente (PDF,XML)
                lstExpediente = new List<Expediente>();
                lstExpediente = ObtenerExpedienteS3(int.Parse(oPedimento[0].ToString()), oPedimento[1].ToString(), int.Parse(oPedimento[2].ToString()), oPedimento[3].ToString(), oPedimento[4].ToString(), oPedimento[5].ToString(), oPedimento[6].ToString(), "0");

                //Se recorren los expedientes que van a enviar   
                foreach (Expediente oExpediente in lstExpediente)
                {
                    //Se valida la ruta de carga de datos
                    if (sRuta.Contains("/nadsi_prepro/"))//PRUEBAS
                    {
                        //Se instancia el servicio Web
                        ServiceEEConcorPruebas.ServiceEEConcorClient oServiceEEConcor = new ServiceEEConcorPruebas.ServiceEEConcorClient();
                        oServiceEEConcor.ClientCredentials.UserName.UserName = "EE.ERP";
                        oServiceEEConcor.ClientCredentials.UserName.Password = "eEt2R&m7wTUE2]+ZUGRqd]puG?_G+nf.RrH@KWj";
                        ServiceEEConcorPruebas.CCargarDocumento oCargarDocumento = new ServiceEEConcorPruebas.CCargarDocumento();
                        ServiceEEConcorPruebas.ResponseCargarDocumento oResponseCargarDocumento = new ServiceEEConcorPruebas.ResponseCargarDocumento();

                        //Se asignan los parametros
                        oCargarDocumento.Patente = oExpediente.sPatente;
                        oCargarDocumento.CveAduanaDespacho = oExpediente.sAduana;
                        oCargarDocumento.Pedimento = oExpediente.sPedimento;
                        oCargarDocumento.FechaPago = oExpediente.dtFechaPago;
                        oCargarDocumento.NombreArchivoDescargaZip = oExpediente.sNombreArchivoDescargaZIP;
                        oCargarDocumento.IDEtiqueta = oExpediente.iIdEtiqueta;
                        oCargarDocumento.NombreDeArchivo = oExpediente.sNombreArchivo;
                        oCargarDocumento.ContenidoArchivoBytes = oExpediente.aArchivoBytes;
                        oCargarDocumento.NombreArchivoDescarga = oExpediente.sNombreArchivoDescarga;
                        //Datos Opcionales
                        oCargarDocumento.Edocument = null;
                        oCargarDocumento.Comentarios = null;
                        try
                        {
                            //Se carga el documento
                            oResponseCargarDocumento = oServiceEEConcor.CargarDocumento(oCargarDocumento);
                            // Código - 111: Devuelve mensaje “Operación completada correctamente.”
                            // Código - 222: Devuelve mensaje de información(Validaciones, fin de procesos, etc.)
                            if (oResponseCargarDocumento._ResponseCode == 111)
                            {
                                objResultado.iResultado = 1;
                                objResultado.sMensaje = oResponseCargarDocumento._ResponseMessage;
                                fn_ActualizarEnvioArchivo(oExpediente.iIdDocumento,oExpediente.iIdEtiqueta);
                            }
                            else
                            {
                                objResultado.iResultado = 2;
                                objResultado.sMensaje = oResponseCargarDocumento._ResponseMessage;
                            }
                        }
                        catch (Exception ex)
                        {
                            objResultado.iResultado = 2;
                            objResultado.sMensaje = ex.Message;
                        }

                    }
                    else
                    {
                        //Se instancia el servicio
                        ServiceEEConcor.ServiceEEConcorClient oServiceEEConcor = new ServiceEEConcor.ServiceEEConcorClient();
                        oServiceEEConcor.ClientCredentials.UserName.UserName = "NADSI.Qro";
                        oServiceEEConcor.ClientCredentials.UserName.Password = "6s#G8$ztAguJ9UXJvMjAyMkp1bjI3";
                        ServiceEEConcor.CCargarDocumento oCargarDocumento = new ServiceEEConcor.CCargarDocumento();
                        ServiceEEConcor.ResponseCargarDocumento oResponseCargarDocumento = new ServiceEEConcor.ResponseCargarDocumento();

                        //Se agregan los parametros
                        oCargarDocumento.Patente = oExpediente.sPatente;
                        oCargarDocumento.CveAduanaDespacho = oExpediente.sAduana;
                        oCargarDocumento.Pedimento = oExpediente.sPedimento;
                        oCargarDocumento.FechaPago = oExpediente.dtFechaPago;
                        oCargarDocumento.NombreArchivoDescargaZip = oExpediente.sNombreArchivoDescargaZIP;
                        oCargarDocumento.IDEtiqueta = oExpediente.iIdEtiqueta;
                        oCargarDocumento.NombreDeArchivo = oExpediente.sNombreArchivo;
                        oCargarDocumento.ContenidoArchivoBytes = oExpediente.aArchivoBytes;
                        oCargarDocumento.NombreArchivoDescarga = oExpediente.sNombreArchivoDescarga;
                        oCargarDocumento.Usuario = "NADSI.Qro";
                        oCargarDocumento.Password = "6s#G8$ztAguJ9UXJvMjAyMkp1bjI3";
                        //Datos Opcionales
                        oCargarDocumento.Edocument = (oExpediente.iIdEtiqueta == 2031 ? oExpediente.sUuid.ToString() : null);
                        oCargarDocumento.Comentarios = null;
                        //ADICIONALES PARA FACTURAS NAD
                        if (oExpediente.iIdEtiqueta == 7)
                        {
                            oCargarDocumento.SummaryBilly = oExpediente.sSummaryBilly;
                            oCargarDocumento.Factura = oExpediente.sFactura;
                            oCargarDocumento.TotalFactura = oExpediente.dTotalFactura;
                            oCargarDocumento.AnticipoFactura = oExpediente.dAnticipoFactura;
                            oCargarDocumento.SaldoFactura = oExpediente.dSaldoFactura;
                            oCargarDocumento.Moneda = oExpediente.sMoneda;
                            oCargarDocumento.FechaFactura = oExpediente.dtFechaFactura;
                        }
                        else
                        {
                            oCargarDocumento.SummaryBilly = "";
                            oCargarDocumento.Factura = "";
                            oCargarDocumento.Moneda = "";
                            oCargarDocumento.FechaFactura = "";
                        }
                        try
                        {
                            //Se carga el archivo
                            oResponseCargarDocumento = oServiceEEConcor.CargarDocumento(oCargarDocumento);
                            // Código - 111: Devuelve mensaje “Operación completada correctamente.”
                            // Código - 222: Devuelve mensaje de información(Validaciones, fin de procesos, etc.)
                            if (oResponseCargarDocumento._ResponseCode == 111)
                            {
                                enviados += 1;
                                objResultado.iResultado = 1;
                                objResultado.sMensaje = oResponseCargarDocumento._ResponseMessage;
                                fn_ActualizarEnvioArchivo(oExpediente.iIdDocumento, oExpediente.iIdEtiqueta);
                            }
                            else
                            {
                                errores += 1;
                                objResultado.iResultado = 2;
                                objResultado.sMensaje = oResponseCargarDocumento._ResponseMessage;
                            }
                        }
                        catch (Exception ex)
                        {
                            errores += 1;
                            objResultado.iResultado = 2;
                            objResultado.sMensaje = ex.Message;
                        }
                    }
                }
                // si existen errores toma eltotal de enviados y cunatos de estos son errores
                if (errores > 0)
                {
                    observacion = "Enviados: " + enviados + " - Errores: " + errores;
                }
                else
                {
                    // si nose envia ningun expedeinte lo registra 
                    if (lstExpediente.Count > 0)
                    {
                        observacion = "El expediente se envió con éxito.";
                    }
                    else
                    {
                        observacion = "No existen archivos en el periodo seleccionado.";
                    }
                }
                //Se registra en el log si no existe el registro
                fn_GuardarLogPorDia(oPedimento[1].ToString(), oPedimento[3].ToString(), oPedimento[4].ToString(), sFechaMinima, sFechaHoy,observacion);

                //Se validan los errores
                if (lstExpediente.Count > 0)
                {
                    objResultado.sMensaje = "El expediente se envió con éxito.";
                    objResultado.iResultado = 1;
                }
                else
                {
                    objResultado.iResultado = 0;
                    objResultado.sMensaje = "No existen archivos en el periodo seleccionado.";
                }
                lstExpediente.Clear();
            }
            catch (Exception ex)
            {
                objResultado.iResultado = 0;
                objResultado.sMensaje = "Ocurrió un error al enviar los expedientes: " + ex.ToString();
            }
            Console.WriteLine("Envio de pedimento:" + oPedimento[0].ToString() + "-" + oPedimento[1].ToString() + "-" + oPedimento[2].ToString());
        }

        //se regresa el objeto
        return objResultado;
    }

    /// <summary>
    /// Método para enviar el expediente de un solo pedimento
    /// </summary>
    /// <param name="iIdAduana"></param>
    /// <param name="sAduana"></param>
    /// <param name="iIdPatente"></param>
    /// <param name="sPatente"></param>
    /// <param name="sPedimento"></param>
    /// <param name="sFolioPedimento"></param>
    /// <param name="sFechaPago"></param>
    /// <returns></returns>
    private Resultado fn_EnviarExpedienteUnico(int iIdAduana, string sAduana, int iIdPatente, string sPatente, string sPedimento, string sFolioPedimento, string sFechaPago)
    {
        //Objeto a devolver
        Resultado objResultado = new Resultado();
        List<Expediente> lstExpediente;
        int errores = 0;
        int enviados = 0;
        string observacion = "";
        try
        {
            //inicia el proceso para ir recuperando los docuentos de cada expediente (PDF,XML)
            lstExpediente = new List<Expediente>();
            lstExpediente = ObtenerExpedienteS3(iIdAduana,sAduana,iIdPatente,sPatente,sPedimento,sFolioPedimento,sFechaPago, "0");

            //Se recorren los expedientes que van a enviar   
            foreach (Expediente oExpediente in lstExpediente)
            {
                //Se instancia el servicio
                ServiceEEConcor.ServiceEEConcorClient oServiceEEConcor = new ServiceEEConcor.ServiceEEConcorClient();
                oServiceEEConcor.ClientCredentials.UserName.UserName = sUser;
                oServiceEEConcor.ClientCredentials.UserName.Password = sPass;
                ServiceEEConcor.CCargarDocumento oCargarDocumento = new ServiceEEConcor.CCargarDocumento();
                ServiceEEConcor.ResponseCargarDocumento oResponseCargarDocumento = new ServiceEEConcor.ResponseCargarDocumento();

                //Se agregan los parametros
                oCargarDocumento.Patente = oExpediente.sPatente;
                oCargarDocumento.CveAduanaDespacho = oExpediente.sAduana;
                oCargarDocumento.Pedimento = oExpediente.sPedimento;
                oCargarDocumento.FechaPago = oExpediente.dtFechaPago;
                oCargarDocumento.NombreArchivoDescargaZip = oExpediente.sNombreArchivoDescargaZIP;
                oCargarDocumento.IDEtiqueta = oExpediente.iIdEtiqueta;
                oCargarDocumento.NombreDeArchivo = oExpediente.sNombreArchivo;
                oCargarDocumento.ContenidoArchivoBytes = oExpediente.aArchivoBytes;
                oCargarDocumento.NombreArchivoDescarga = oExpediente.sNombreArchivoDescarga;
                oCargarDocumento.Usuario = sUser;
                oCargarDocumento.Password = sPass;
                //Datos Opcionales
                oCargarDocumento.Edocument = (oExpediente.iIdEtiqueta == 2031 ? oExpediente.sUuid.ToString() : null);
                oCargarDocumento.Comentarios = null;
                //ADICIONALES PARA FACTURAS NAD
                if (oExpediente.iIdEtiqueta == 7)
                {
                    oCargarDocumento.SummaryBilly = oExpediente.sSummaryBilly;
                    oCargarDocumento.Factura = oExpediente.sFactura;
                    oCargarDocumento.TotalFactura = oExpediente.dTotalFactura;
                    oCargarDocumento.AnticipoFactura = oExpediente.dAnticipoFactura;
                    oCargarDocumento.SaldoFactura = oExpediente.dSaldoFactura;
                    oCargarDocumento.Moneda = oExpediente.sMoneda;
                    oCargarDocumento.FechaFactura = oExpediente.dtFechaFactura;
                }
                else
                {
                    oCargarDocumento.SummaryBilly = "";
                    oCargarDocumento.Factura = "";
                    oCargarDocumento.Moneda = "";
                    oCargarDocumento.FechaFactura = "";
                }
                try
                {
                    //Se carga el archivo
                    oResponseCargarDocumento = oServiceEEConcor.CargarDocumento(oCargarDocumento);
                    // Código - 111: Devuelve mensaje “Operación completada correctamente.”
                    // Código - 222: Devuelve mensaje de información(Validaciones, fin de procesos, etc.)
                    if (oResponseCargarDocumento._ResponseCode == 111)
                    {
                        enviados += 1;
                        objResultado.iResultado = 1;
                        objResultado.sMensaje = oResponseCargarDocumento._ResponseMessage;
                        fn_ActualizarEnvioArchivo(oExpediente.iIdDocumento, oExpediente.iIdEtiqueta);
                    }
                    else
                    {
                        errores += 1;
                        objResultado.iResultado = 2;
                        objResultado.sMensaje = oResponseCargarDocumento._ResponseMessage;
                    }
                }
                catch (Exception ex)
                {
                    errores += 1;
                    objResultado.iResultado = 2;
                    objResultado.sMensaje = ex.Message;
                }
            }
            // si existen errores toma eltotal de enviados y cunatos de estos son errores
            if (errores > 0)
            {
                observacion = "Enviados: " + enviados + " - Errores: " + errores;
            }
            else
            {
                // si nose envia ningun expedeinte lo registra 
                if (lstExpediente.Count > 0)
                {
                    observacion = "El expediente se envió con éxito.";
                }
                else
                {
                    observacion = "No existen archivos en el periodo seleccionado.";
                }
            }
            //Se registra en el log si no existe el registro
            fn_GuardarLogPorDia(sAduana, sPatente, sPedimento, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), observacion);

            //Se validan los errores
            if (lstExpediente.Count > 0)
            {
                objResultado.sMensaje = "El expediente se envió con éxito.";
                objResultado.iResultado = 1;
            }
            else
            {
                objResultado.iResultado = 0;
                objResultado.sMensaje = "No existen archivos en el periodo seleccionado.";
            }
            lstExpediente.Clear();
        }
        catch (Exception ex)
        {
            objResultado.iResultado = 0;
            objResultado.sMensaje = "Ocurrió un error al enviar los expedientes: " + ex.ToString();
        }

        //se regresa el objeto
        return objResultado;
    }
    #endregion


    #region EXPEDIENTE COMPLEMENTOS PAGO NAD
    public Resultado fn_EnviarComplementosNAD(string sFecha)
    {
        //Objeto a devolver
        Resultado objResultado = new Resultado();
        Conexion objConexion = new Conexion();
        DataTable dtbPedimentos;
        //Se obtiene el dia de ejecucion
        DateTime dtHoy = DateTime.Now;
        //Consulta para obtener los pedimentos de un dia anterior
        string sQuery;
        //comprueba si es la instancia de pruebas
        string sRuta = HttpContext.Current.Request.Url.ToString();
        //Se asignan las fechas
        string sfechaInicio = dtHoy.ToString("yyyy-MM-dd"); // Se establece el rango de envio con el día anterior.
        string sfechaFin = dtHoy.ToString("yyyy-MM-dd");
        //Si no hay fecha especifica se manda lo que haya por enviar
        string sFechaComplemento = string.IsNullOrWhiteSpace(sFecha) ? "" : " and convert(date,tc.fecha_timbrado) between '"+sFecha+"' and '"+sFecha+" 23:59:59' ";
        //Se genera la consulta para obtener los pedimentos del dia anterior a la fecha dada
        sQuery = @"select top 50 ts.idAduana as iIdAduana,
                ca.aduana as sAduana,
                ts.idPatente as iIdPatente,
                cp.patente as sPatente,ts.pedimento as sPedimento,
                ca.aduana + '-' + cp.patente + '-' + ts.pedimento as sFolioPedimento, 
                FORMAt(tp.fechaPago,'yyyy-MM-dd') as sFechaPago
                FROM tComplementoPagoNAD tc
                    inner join tFacturaTimbrador tf ON tf.idComplementoPagoNAD=tc.idComplementoPagoNAD
                    inner join tArchivosComplementoNAD tac ON tac.idComplementoPagoNAD=tc.idComplementoPagoNAD
                    inner join tOrdenVenta tov on tf.folioOVNADSI = tov.folioOrdenVenta and tov.idEstatus not in(1,5,6,10)
                    inner join tFolioTransitorioSubReferencia tfts on tov.idFolioTransitorio = tfts.idFolioTransitorio
                    inner join tSubReferencia ts on tfts.idSubReferencia = ts.idSubReferencia 
				    inner join tPedimento tp on (tp.idAduana=ts.idAduana and tp.idPatente=ts.idPatente and tp.pedimento=ts.pedimento)
				    inner join cAduana ca on ca.idAduana=tp.idAduana
				    inner join cPatente cp on cp.idPatente=tp.idPatente
                where isnull(tc.iEnvio,0) <> 1 
			    and tp.fechaPago is not null
                "+sFechaComplemento+
                "group by ca.aduana,ts.idAduana, cp.patente,ts.idPatente, ts.pedimento,tp.fechaPago";
        dtbPedimentos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        foreach (DataRow oPedimento in dtbPedimentos.Rows)
        {
            //Se obtiene la lista de expedientes a enviar y se pasan para envio
            objResultado=fn_EnviarTipoExpedienteConcor(fn_ObtenerExpedienteS3Tipo(int.Parse(oPedimento[0].ToString()), oPedimento[1].ToString(), int.Parse(oPedimento[2].ToString()), oPedimento[3].ToString(), oPedimento[4].ToString(), oPedimento[5].ToString(), oPedimento[6].ToString(), "0", 4),sfechaInicio,sfechaFin,dtHoy);
        }
        

        //se regresa el objeto
        return objResultado;
    }
    #endregion

    #region ObtenerExpedienteS3Tipo
    /// <summary>
    /// Método para obtener solos los archivos que hagan falta de pasar
    /// </summary>
    /// <param name="iIdAduana"></param>
    /// <param name="sAduana"></param>
    /// <param name="iIdPatente"></param>
    /// <param name="sPatente"></param>
    /// <param name="sPedimento"></param>
    /// <param name="sFolioPedimento"></param>
    /// <param name="sFechaPago"></param>
    /// <param name="idEnvioEx"></param>
    /// <param name="iType"></param>
    /// <returns></returns>
    private List<Expediente> fn_ObtenerExpedienteS3Tipo(int iIdAduana, string sAduana, int iIdPatente, string sPatente, string sPedimento, string sFolioPedimento, string sFechaPago, string idEnvioEx,int iType)
    {
        //Se crea la lista de expediente
        List<Expediente> lstArchivosExpediente = new List<Expediente>();
        List<string> lstFacturasNEncontradas = new List<string>();
        List<Factura> lstFactura;
        List<Factura> lstFacturaTimbrador;
        List<Factura> lstComplemento;
        List<Factura> lstComplementoNAD;
        List<string> lstIdFacturaTimbrador;
        // Se instancia la conexión.
        Conexion objConexion = new Conexion();
        Factura objFactura = new Factura();
        string sQuery = "";
        string[] aAtributosF = { "sNoFactura", "sNombrePDF", "sRutaPDF", "sNombreXML", "sRutaXML", "iIdFactura" };
        string[] aAtributosFT = { "sNoFactura", "sNombrePDF", "sRutaPDF", "sNombreXML", "sRutaXML", "sSerie", "iIdFacturaTimbrador" };

        try
        {
            //Ruta donde se van a descargar los archivos
            string sRutaDescarga = HttpContext.Current.Server.MapPath("../../Documentos/Expediente/");
            switch (iType)
            {
                case 1://Factura terceros
                    lstFactura = new List<Factura>();
                    #region Proceso Facturas
                    //Consulta FACTURAS DE TERCEROS
                    sQuery = @"select isnull(tf.serie,'')+tf.noFactura AS sNoFactura, taf.nomPDF AS sNombrePDF,taf.rutaPDF_S3 AS sRutaPDF, taf.nomXML AS sNombreXML,taf.rutaXML_S3 AS sRutaXML, tf.idFactura as iIdFactura
                        from tSubReferencia ts 
                        inner join tFactura tf on ts.idSubReferencia = tf.idSubReferencia
                        inner join tArchivosFactura taf on tf.idFactura=taf.idFactura
                        where ts.idAduana = " + iIdAduana + @" and ts.idPatente = " + iIdPatente + @" and ts.pedimento = '" + sPedimento + @"'
                        group by tf.noFactura, taf.nomPDF, taf.rutaPDF_S3, taf.nomXML, taf.rutaXML_S3,tf.idFactura";

                    objConexion.ejecutaRecuperaObjetoLista<Factura>(sQuery, aAtributosF, lstFactura);
                    // Ciclo que crea los archivos .pdf y .xml de las facturas de gastos terceros.
                    for (int i = 0; i < lstFactura.Count; i++)
                    {
                        lstFactura[i].sNoFactura = lstFactura[i].sNoFactura.Replace('/', '-').Replace('\\', '-');
                        byte[] aBytesXML = new byte[0];
                        byte[] aBytesPDF = new byte[0];
                        bool bXML = true;
                        bool bPDF = true;
                        string sErrorPDF = "";
                        string sErrorXML = "";
                        string sRutaFinal = "";

                        if (!String.IsNullOrWhiteSpace(lstFactura[i].sNombrePDF))
                        {
                            sRutaFinal = sRutaDescarga + lstFactura[i].sNombrePDF;
                            ServicioS3 objServicio = new ServicioS3();
                            bool bResultado = objServicio.fn_ObtenerArchivoS3(lstFactura[i].sRutaPDF, lstFactura[i].sNombrePDF, sRutaDescarga);
                            //Se verifica si se pudo descargar correctamente el archivo en carpeta local
                            if (bResultado)
                            {
                                //Se convierte el archivo en byte                               
                                aBytesPDF = System.IO.File.ReadAllBytes(sRutaFinal);
                                //Se eliminan los archivos creados en el proyecto
                                if (File.Exists(sRutaFinal))
                                {
                                    File.Delete(sRutaFinal);
                                }
                            }
                            else
                            {
                                //Existe error al descargar archivo del S3
                                bPDF = false;
                                sErrorPDF = lstFactura[i].sNoFactura + "|" + sFolioPedimento + "|" + "Existe error al descargar archivo del S3";
                                lstFacturasNEncontradas.Add(sErrorPDF);
                            }
                        }
                        else
                        {
                            bPDF = false;
                        }

                        if (!String.IsNullOrWhiteSpace(lstFactura[i].sNombreXML))
                        {
                            sRutaFinal = sRutaDescarga + lstFactura[i].sNombreXML;

                            ServicioS3 objServicio = new ServicioS3();
                            bool bResultado = objServicio.fn_ObtenerArchivoS3(lstFactura[i].sRutaXML, lstFactura[i].sNombreXML, sRutaDescarga);
                            //Se verifica si se pudo descargar correctamente el archivo en carpeta local
                            if (bResultado)
                            {
                                //Se convierte el archivo en byte                               
                                aBytesXML = System.IO.File.ReadAllBytes(sRutaFinal);
                                //Se eliminan los archivos creados en el proyecto
                                if (File.Exists(sRutaFinal))
                                {
                                    File.Delete(sRutaFinal);
                                }
                            }
                            else
                            {
                                //Existe error al descargar archivo del S3
                                bXML = false;
                                sErrorPDF = lstFactura[i].sNoFactura + "|" + sFolioPedimento + "|" + "Existe error al descargar archivo del S3";
                                lstFacturasNEncontradas.Add(sErrorPDF);
                            }
                        }
                        else
                        {
                            bXML = false;
                            sErrorPDF = lstFactura[i].sNoFactura + "|" + sFolioPedimento + "|" + "No tiene archivo XML";
                            lstFacturasNEncontradas.Add(sErrorPDF);
                        }

                        DateTime dtFP;
                        dtFP = DateTime.TryParse(sFechaPago, out dtFP) ? dtFP : DateTime.Today;
                        Expediente oArchivoExpedientePDF = new Expediente();
                        Expediente oArchivoExpedienteXML = new Expediente();

                        // 16- CUENTA DE GASTOS TERCEROS.
                        oArchivoExpedienteXML.sPatente = sPatente;
                        oArchivoExpedienteXML.sAduana = sAduana;
                        oArchivoExpedienteXML.sPedimento = sPedimento;
                        oArchivoExpedienteXML.dtFechaPago = dtFP;
                        oArchivoExpedienteXML.sFechaPago = sFechaPago;
                        oArchivoExpedienteXML.iIdEtiqueta = 16;
                        oArchivoExpedienteXML.sNombreArchivo = lstFactura[i].sNoFactura + ".xml";
                        oArchivoExpedienteXML.sNoFactura = lstFactura[i].sNoFactura;
                        oArchivoExpedienteXML.iIdDocumento = lstFactura[i].iIdFactura;
                        if (bXML) // Si se ubico el archivo, se envia la información.
                        {
                            oArchivoExpedienteXML.sNombreArchivoDescargaZIP = sPatente + sAduana + sPedimento + ".zip"; // NOMENTLATURA STANDAR - PATENTECVEADUANAPEDIMENTO.zip
                            oArchivoExpedienteXML.aArchivoBytes = aBytesXML;
                            oArchivoExpedienteXML.sNombreArchivoDescarga = lstFactura[i].sNoFactura + ".xml";

                            lstArchivosExpediente.Add(oArchivoExpedienteXML);
                        }
                        else
                        {
                            //Registra log error.
                            fn_RegistrarLogExpediente(oArchivoExpedienteXML, 2, "Error al obtener el archivo del servidor. |" + sErrorXML, idEnvioEx);
                        }

                        oArchivoExpedientePDF.sPatente = sPatente;
                        oArchivoExpedientePDF.sAduana = sAduana;
                        oArchivoExpedientePDF.sPedimento = sPedimento;
                        oArchivoExpedientePDF.dtFechaPago = dtFP;
                        oArchivoExpedientePDF.sFechaPago = sFechaPago;
                        oArchivoExpedientePDF.iIdEtiqueta = 16;
                        oArchivoExpedientePDF.sNombreArchivo = lstFactura[i].sNoFactura + ".pdf";
                        oArchivoExpedientePDF.sNoFactura = lstFactura[i].sNoFactura;
                        oArchivoExpedientePDF.iIdDocumento = lstFactura[i].iIdFactura;
                        if (bPDF) // Si se ubico el archivo, se envia la información.
                        {
                            oArchivoExpedientePDF.sNombreArchivoDescargaZIP = sPatente + sAduana + sPedimento + ".zip";
                            oArchivoExpedientePDF.aArchivoBytes = aBytesPDF;
                            oArchivoExpedientePDF.sNombreArchivoDescarga = lstFactura[i].sNoFactura + ".pdf";

                            lstArchivosExpediente.Add(oArchivoExpedientePDF);
                        }
                        else
                        {
                            //Registra log error.
                            fn_RegistrarLogExpediente(oArchivoExpedientePDF, 2, "Error al obtener el archivo del servidor. |" + sErrorPDF, idEnvioEx);
                        }
                    }
                    #endregion
                    break;
                case 2://Complementos terceros
                    lstComplemento = new List<Factura>();
                    #region Proceso Complementos Terceros

                    //CONSULTA COMPLEMENTOS Terceros
                    sQuery = @"select isnull(serie,'')+tc.noComplementoPago AS sNoFactura,tac.nomPDF AS sNombrePDF, tac.ruta_S3+'.pdf' AS sRutaPDF,  tac.nomXML AS sNombreXML,tac.ruta_S3+'.xml' AS sRutaXML, tc.idComplementoPago AS iIdFactura
                                 from tComplementoPago tc
                                 inner join (select tff.idComplementoPago from tFactura tff inner join tSubReferencia ts on ts.idSubReferencia=tff.idSubReferencia
                                  				where ts.idAduana=" + iIdAduana + @" and ts.idPatente= " + iIdPatente + @" and ts.pedimento  = '" + sPedimento + @"'
                                  		    ) tf on tf.idComplementoPago=tc.idComplementoPago
                                 inner join tArchivosComplementoPago tac on tac.idComplementoPago=tc.idComplementoPago
                                 group by tc.noComplementoPago, tac.nomPDF, tac.ruta_S3, tac.nomXML,tc.idComplementoPago";

                    objConexion.ejecutaRecuperaObjetoLista<Factura>(sQuery, aAtributosF, lstComplemento);
                    // Ciclo que crea los archivos .pdf y .xml de los complementos de pago.
                    for (int i = 0; i < lstComplemento.Count; i++)
                    {
                        lstComplemento[i].sNoFactura = lstComplemento[i].sNoFactura.Replace('/', '-').Replace('\\', '-');
                        byte[] aBytesXML = new byte[0];
                        byte[] aBytesPDF = new byte[0];
                        bool bXML = true;
                        bool bPDF = true;
                        string sErrorPDF = "";
                        string sErrorXML = "";
                        string sRutaFinal = "";

                        if (!String.IsNullOrWhiteSpace(lstComplemento[i].sNombrePDF))
                        {
                            //Se asigna la ruta final
                            sRutaFinal = sRutaDescarga + lstComplemento[i].sNombrePDF;
                            //Se instancia la clase
                            ServicioS3 objServicio = new ServicioS3();
                            bool bResultado = objServicio.fn_ObtenerArchivoS3(lstComplemento[i].sRutaPDF, lstComplemento[i].sNombrePDF, sRutaDescarga);
                            //Se verifica si se pudo descargar correctamente el archivo en carpeta local
                            if (bResultado)
                            {
                                //Se convierte el archivo en byte                               
                                aBytesPDF = System.IO.File.ReadAllBytes(sRutaFinal);
                                //Se eliminan los archivos creados en el proyecto
                                if (File.Exists(sRutaFinal))
                                {
                                    File.Delete(sRutaFinal);
                                }
                            }
                            else
                            {
                                //Existe error al descargar archivo del S3
                                bPDF = false;
                                sErrorPDF = lstComplemento[i].sNoFactura + "|" + sFolioPedimento + "|" + "Existe error al descargar archivo del S3";
                                lstFacturasNEncontradas.Add(sErrorPDF);
                            }
                        }
                        else
                        {
                            bPDF = false;
                        }

                        if (!String.IsNullOrWhiteSpace(lstComplemento[i].sNombreXML))
                        {
                            sRutaFinal = sRutaDescarga + lstComplemento[i].sNombreXML;

                            ServicioS3 objServicio = new ServicioS3();
                            bool bResultado = objServicio.fn_ObtenerArchivoS3(lstComplemento[i].sRutaXML, lstComplemento[i].sNombreXML, sRutaDescarga);
                            //Se verifica si se pudo descargar correctamente el archivo en carpeta local
                            if (bResultado)
                            {
                                //Se convierte el archivo en byte                               
                                aBytesXML = System.IO.File.ReadAllBytes(sRutaFinal);
                                //Se eliminan los archivos creados en el proyecto
                                if (File.Exists(sRutaFinal))
                                {
                                    File.Delete(sRutaFinal);
                                }
                            }
                            else
                            {
                                //Existe error al descargar archivo del S3
                                bXML = false;
                                sErrorPDF = lstComplemento[i].sNoFactura + "|" + sFolioPedimento + "|" + "Existe error al descargar archivo del S3";
                                lstFacturasNEncontradas.Add(sErrorPDF);
                            }
                        }
                        else
                        {
                            bXML = false;
                            sErrorPDF = lstComplemento[i].sNoFactura + "|" + sFolioPedimento + "|" + "No tiene archivo XML";
                            lstFacturasNEncontradas.Add(sErrorPDF);
                        }

                        DateTime dtFP;
                        dtFP = DateTime.TryParse(sFechaPago, out dtFP) ? dtFP : DateTime.Today;
                        Expediente oArchivoExpedientePDF = new Expediente();
                        Expediente oArchivoExpedienteXML = new Expediente();

                        // 2031- COMPLEMENTOS DE PAGO.
                        oArchivoExpedienteXML.sPatente = "1234";
                        oArchivoExpedienteXML.sAduana = "123";
                        oArchivoExpedienteXML.sPedimento = "1234567";
                        oArchivoExpedienteXML.dtFechaPago = dtFP;// duda de este campo
                        oArchivoExpedienteXML.sFechaPago = sFechaPago;
                        oArchivoExpedienteXML.iIdEtiqueta = 2031;
                        oArchivoExpedienteXML.sNombreArchivo = lstComplemento[i].sNoFactura + ".xml";
                        oArchivoExpedienteXML.sNoFactura = lstComplemento[i].sNoFactura;
                        oArchivoExpedienteXML.iIdDocumento = lstComplemento[i].iIdFactura;
                        if (bXML) // Si se ubico el archivo, se envia la información.
                        {
                            oArchivoExpedienteXML.sNombreArchivoDescargaZIP = ""; // NOMENTLATURA STANDAR - PATENTECVEADUANAPEDIMENTO.zip
                            oArchivoExpedienteXML.aArchivoBytes = aBytesXML;
                            oArchivoExpedienteXML.sNombreArchivoDescarga = lstComplemento[i].sNoFactura + ".xml";

                            lstArchivosExpediente.Add(oArchivoExpedienteXML);
                        }
                        else
                        {
                            //Registra log error.
                            fn_RegistrarLogExpediente(oArchivoExpedienteXML, 2, "Error al obtener el archivo del servidor. |" + sErrorXML, idEnvioEx);
                        }

                        oArchivoExpedientePDF.sPatente = "1234";
                        oArchivoExpedientePDF.sAduana = "123";
                        oArchivoExpedientePDF.sPedimento = "1234567";
                        oArchivoExpedientePDF.dtFechaPago = dtFP;// duda de este campo
                        oArchivoExpedientePDF.sFechaPago = sFechaPago;
                        oArchivoExpedientePDF.iIdEtiqueta = 2031;
                        oArchivoExpedientePDF.sNombreArchivo = lstComplemento[i].sNoFactura + ".pdf";
                        oArchivoExpedientePDF.sNoFactura = lstComplemento[i].sNoFactura;
                        oArchivoExpedientePDF.iIdDocumento = lstComplemento[i].iIdFactura;
                        if (bPDF) // Si se ubico el archivo, se envia la información.
                        {
                            oArchivoExpedientePDF.sNombreArchivoDescargaZIP = "";
                            oArchivoExpedientePDF.aArchivoBytes = aBytesPDF;
                            oArchivoExpedientePDF.sNombreArchivoDescarga = lstComplemento[i].sNoFactura + ".pdf";

                            lstArchivosExpediente.Add(oArchivoExpedientePDF);
                        }
                        else
                        {
                            //Registra log error.
                            fn_RegistrarLogExpediente(oArchivoExpedientePDF, 2, "Error al obtener el archivo del servidor. |" + sErrorPDF, idEnvioEx);
                        }

                    }
                    #endregion
                    break;
                case 3://Factura NAD
                    lstFacturaTimbrador = new List<Factura>();
                    #region Proceso Cuenta Gastos
                    //Se valida solo lo que se vaya a obtener de ese expediente
                    //Se crea la consulta de las cuentas NAD
                    sQuery = @"SELECT tf.idFacturaTimbrador
                            FROM tFacturaTimbrador tf 
                            inner join tOrdenVenta tov on tf.folioOVNADSI = tov.folioOrdenVenta and tov.idEstatus in(3,4,8)
                            inner join tFolioTransitorioSubReferencia tfts on tov.idFolioTransitorio = tfts.idFolioTransitorio
                            inner join tSubReferencia ts on tfts.idSubReferencia = ts.idSubReferencia                            
                            where ts.idAduana = " + iIdAduana + @" and ts.idPatente = " + iIdPatente + @" and ts.pedimento = '" + sPedimento + @"'
                            and tf.idFacturaTimbrador not in (select idFacturaTimbrador from tArchivosFacturaTimbrador where ruta_S3 is not null)
                            group by tf.idFacturaTimbrador";
                    lstIdFacturaTimbrador = new List<string>();
                    lstIdFacturaTimbrador = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
                    lstIdFacturaTimbrador.RemoveAt(0);
                    //Se recorre la lista del timbrador
                    foreach (string sIdFacturaTimbrador in lstIdFacturaTimbrador)
                    {
                        Factura oFactura = new Factura();
                        oFactura.iIdFactura = int.Parse(sIdFacturaTimbrador);
                        objFactura.fn_ValidarFacturaTimbrador(oFactura);
                    }
                    //CONSULTAS FACTURAS NAD GLOBAL
                    sQuery = @"SELECT tf.noSerie+tf.noFactura AS sNoFactura, taf.nomPDF AS sNombrePDF,taf.ruta_S3 +'/'+ taf.nomPDF as sRutaPDF, taf.nomXML AS sNombreXML,taf.ruta_S3 +'/'+ taf.nomXML as sRutaXML, tf.noSerie as sSerie, tf.idFacturaTimbrador as iIdFacturaTimbrador
                FROM tFacturaTimbrador tf 
                inner join tArchivosFacturaTimbrador taf ON tf.idFacturaTimbrador=taf.idFacturaTimbrador 
                inner join tOrdenVenta tov on tf.folioOVNADSI = tov.folioOrdenVenta and tov.idEstatus in(3,4,8)
                inner join tFolioTransitorioSubReferencia tfts on tov.idFolioTransitorio = tfts.idFolioTransitorio
                inner join tSubReferencia ts on tfts.idSubReferencia = ts.idSubReferencia                
                where ts.idAduana = " + iIdAduana + @" and ts.idPatente = " + iIdPatente + @" and ts.pedimento = '" + sPedimento + @"'
                group by  tf.noFactura, taf.nomPDF, taf.nomXML,taf.ruta_S3, taf.rutaXML,tf.noSerie, tf.idFacturaTimbrador";

                    objConexion.ejecutaRecuperaObjetoLista<Factura>(sQuery, aAtributosFT, lstFacturaTimbrador);

                    // Ciclo que obtiene los archivos .pdf y .xml de facturas de nadglobal.
                    for (int i = 0; i < lstFacturaTimbrador.Count; i++)
                    {
                        byte[] aBytesXML = new byte[0];
                        byte[] aBytesPDF = new byte[0];
                        bool bXML = true;
                        bool bPDF = true;
                        string sErrorPDF = "";
                        string sErrorXML = "";
                        string sRutaFinal = "";

                        if (!String.IsNullOrWhiteSpace(lstFacturaTimbrador[i].sNombrePDF))
                        {
                            sRutaFinal = sRutaDescarga + lstFacturaTimbrador[i].sNombrePDF;

                            ServicioS3 objServicio = new ServicioS3();
                            bool bResultado = objServicio.fn_ObtenerArchivoS3(lstFacturaTimbrador[i].sRutaPDF, lstFacturaTimbrador[i].sNombrePDF, sRutaDescarga);
                            //Se verifica si se pudo descargar correctamente el archivo en carpeta local
                            if (bResultado)
                            {
                                //Se convierte el archivo en byte                               
                                aBytesPDF = System.IO.File.ReadAllBytes(sRutaFinal);
                                //Se eliminan los archivos creados en el proyecto
                                if (File.Exists(sRutaFinal))
                                {
                                    File.Delete(sRutaFinal);
                                }
                            }
                            else
                            {
                                //Existe error al descargar archivo del S3
                                bPDF = false;
                                sErrorPDF = lstFacturaTimbrador[i].sNoFactura + "|" + sFolioPedimento + "|" + "Existe error al descargar archivo del S3";
                                lstFacturasNEncontradas.Add(sErrorPDF);
                            }
                        }
                        else
                        {
                            bPDF = false;
                        }

                        if (!String.IsNullOrWhiteSpace(lstFacturaTimbrador[i].sNombreXML))
                        {
                            sRutaFinal = sRutaDescarga + lstFacturaTimbrador[i].sNombreXML;
                            ServicioS3 objServicio = new ServicioS3();
                            bool bResultado = objServicio.fn_ObtenerArchivoS3(lstFacturaTimbrador[i].sRutaXML, lstFacturaTimbrador[i].sNombreXML, sRutaDescarga);
                            //Se verifica si se pudo descargar correctamente el archivo en carpeta local
                            if (bResultado)
                            {
                                //Se convierte el archivo en byte                               
                                aBytesXML = System.IO.File.ReadAllBytes(sRutaFinal);
                                //Se eliminan los archivos creados en el proyecto
                                if (File.Exists(sRutaFinal))
                                {
                                    File.Delete(sRutaFinal);
                                }
                            }
                            else
                            {
                                //Existe error al descargar archivo del S3
                                bXML = false;
                                sErrorPDF = lstFacturaTimbrador[i].sNoFactura + "|" + sFolioPedimento + "|" + "Existe error al descargar archivo del S3";
                                lstFacturasNEncontradas.Add(sErrorPDF);
                            }
                        }
                        else
                        {
                            bXML = false;
                            sErrorPDF = lstFacturaTimbrador[i].sNoFactura + "|" + sFolioPedimento + "|" + "No tiene archivo XML";
                            lstFacturasNEncontradas.Add(sErrorPDF);
                        }


                        //Se llenan variables que se enviaran de respuesta
                        DateTime dtFP;
                        dtFP = DateTime.TryParse(sFechaPago, out dtFP) ? dtFP : DateTime.Today;
                        Expediente oArchivoExpedientePDF = new Expediente();
                        Expediente oArchivoExpedienteXML = new Expediente();

                        // 7 - CUENTA DE GASTOS NAD.
                        //Archivo XML
                        oArchivoExpedienteXML.sPatente = sPatente;
                        oArchivoExpedienteXML.sAduana = sAduana;
                        oArchivoExpedienteXML.sPedimento = sPedimento;
                        oArchivoExpedienteXML.dtFechaPago = dtFP;
                        oArchivoExpedienteXML.sFechaPago = sFechaPago;
                        oArchivoExpedienteXML.iIdEtiqueta = 7;
                        oArchivoExpedienteXML.sNombreArchivo = lstFacturaTimbrador[i].sNoFactura + ".xml";
                        oArchivoExpedienteXML.sNoFactura = lstFacturaTimbrador[i].sNoFactura;
                        oArchivoExpedienteXML.iIdDocumento = lstFacturaTimbrador[i].iIdFacturaTimbrador;

                        if (bXML) // Si se ubico el archivo, se envia la información.
                        {
                            oArchivoExpedienteXML.sNombreArchivoDescargaZIP = sPatente + sAduana + sPedimento + ".zip";
                            oArchivoExpedienteXML.aArchivoBytes = aBytesXML;
                            oArchivoExpedienteXML.sNombreArchivoDescarga = lstFacturaTimbrador[i].sNoFactura + ".xml";

                            lstArchivosExpediente.Add(oArchivoExpedienteXML);
                        }
                        else
                        {
                            //Registra log error.
                            fn_RegistrarLogExpediente(oArchivoExpedienteXML, 2, "Error al obtener el archivo del servidor. |" + sErrorXML, idEnvioEx);
                        }

                        //Archivo PDF
                        oArchivoExpedientePDF.sPatente = sPatente;
                        oArchivoExpedientePDF.sAduana = sAduana;
                        oArchivoExpedientePDF.sPedimento = sPedimento;
                        oArchivoExpedientePDF.dtFechaPago = dtFP;
                        oArchivoExpedientePDF.sFechaPago = sFechaPago;
                        oArchivoExpedientePDF.iIdEtiqueta = 7;
                        oArchivoExpedientePDF.sNombreArchivo = lstFacturaTimbrador[i].sNoFactura + ".pdf";
                        oArchivoExpedientePDF.sNoFactura = lstFacturaTimbrador[i].sNoFactura;
                        oArchivoExpedientePDF.iIdDocumento = lstFacturaTimbrador[i].iIdFacturaTimbrador;

                        if (bPDF) // Si se ubico el archivo, se envia la información.
                        {
                            oArchivoExpedientePDF.sNombreArchivoDescargaZIP = sPatente + sAduana + sPedimento + ".zip";
                            oArchivoExpedientePDF.aArchivoBytes = aBytesPDF;
                            oArchivoExpedientePDF.sNombreArchivoDescarga = lstFacturaTimbrador[i].sNoFactura + ".pdf";

                            lstArchivosExpediente.Add(oArchivoExpedientePDF);
                        }
                        else
                        {
                            //Registra log error.
                            fn_RegistrarLogExpediente(oArchivoExpedientePDF, 2, "Error al obtener el archivo del servidor. |" + sErrorPDF, idEnvioEx);
                        }
                    }
                    #endregion
                    break;
                case 4://Complementos NAD
                    lstComplementoNAD = new List<Factura>();
                    #region Proceso Complementos Pago NAD
                    //CONSULTA COMPLEMENTOS NADSI
                    //CONSULTA COMPLEMENTOS NAD
                    sQuery = @"select tc.serie+tc.folio as sNoFactura,
                                tac.nomPDF AS sNombrePDF,
                                tac.ruta_S3 +'/'+ tac.nomPDF as sRutaPDF,
                                tac.nomXML AS sNombreXML,
                                tac.ruta_S3 +'/'+ tac.nomXML as sRutaXML,
                                tc.idComplementoPagoNAD as iIdFactura
                              FROM tComplementoPagoNAD tc
                                 inner join tFacturaTimbrador tf ON tf.idComplementoPagoNAD=tc.idComplementoPagoNAD
                                 inner join tArchivosComplementoNAD tac ON tac.idComplementoPagoNAD=tc.idComplementoPagoNAD
                                 inner join tOrdenVenta tov on tf.folioOVNADSI = tov.folioOrdenVenta and tov.idEstatus in(3,4,8)
                                 inner join tFolioTransitorioSubReferencia tfts on tov.idFolioTransitorio = tfts.idFolioTransitorio
                                 inner join tSubReferencia ts on tfts.idSubReferencia = ts.idSubReferencia   
                              where ts.idAduana = " + iIdAduana + @" and ts.idPatente = " + iIdPatente + @" and ts.pedimento = '" + sPedimento + @"' 
                              group by tc.serie,tc.folio,tac.nomPDF, tac.nomXML,tac.ruta_S3,tc.idComplementoPagoNAD";

                    objConexion.ejecutaRecuperaObjetoLista<Factura>(sQuery, aAtributosF, lstComplementoNAD);
                    // Ciclo que obtiene los archivos .pdf y .xml de facturas de nadglobal.
                    for (int i = 0; i < lstComplementoNAD.Count; i++)
                    {
                        byte[] aBytesXML = new byte[0];
                        byte[] aBytesPDF = new byte[0];
                        bool bXML = true;
                        bool bPDF = true;
                        string sErrorPDF = "";
                        string sErrorXML = "";
                        string sRutaFinal = "";

                        if (!String.IsNullOrWhiteSpace(lstComplementoNAD[i].sNombrePDF))
                        {
                            sRutaFinal = sRutaDescarga + lstComplementoNAD[i].sNombrePDF;

                            ServicioS3 objServicio = new ServicioS3();
                            bool bResultado = objServicio.fn_ObtenerArchivoS3(lstComplementoNAD[i].sRutaPDF, lstComplementoNAD[i].sNombrePDF, sRutaDescarga);
                            //Se verifica si se pudo descargar correctamente el archivo en carpeta local
                            if (bResultado)
                            {
                                //Se convierte el archivo en byte                               
                                aBytesPDF = System.IO.File.ReadAllBytes(sRutaFinal);
                                //Se eliminan los archivos creados en el proyecto
                                if (File.Exists(sRutaFinal))
                                {
                                    File.Delete(sRutaFinal);
                                }
                            }
                            else
                            {
                                //Existe error al descargar archivo del S3
                                bPDF = false;
                                sErrorPDF = lstComplementoNAD[i].sNoFactura + "|" + sFolioPedimento + "|" + "Existe error al descargar archivo del S3";
                                lstFacturasNEncontradas.Add(sErrorPDF);
                            }
                        }
                        else
                        {
                            bPDF = false;
                        }

                        if (!String.IsNullOrWhiteSpace(lstComplementoNAD[i].sNombreXML))
                        {
                            sRutaFinal = sRutaDescarga + lstComplementoNAD[i].sNombreXML;
                            ServicioS3 objServicio = new ServicioS3();
                            bool bResultado = objServicio.fn_ObtenerArchivoS3(lstComplementoNAD[i].sRutaXML, lstComplementoNAD[i].sNombreXML, sRutaDescarga);
                            //Se verifica si se pudo descargar correctamente el archivo en carpeta local
                            if (bResultado)
                            {
                                //Se convierte el archivo en byte                               
                                aBytesXML = System.IO.File.ReadAllBytes(sRutaFinal);
                                //Se eliminan los archivos creados en el proyecto
                                if (File.Exists(sRutaFinal))
                                {
                                    File.Delete(sRutaFinal);
                                }
                            }
                            else
                            {
                                //Existe error al descargar archivo del S3
                                bXML = false;
                                sErrorPDF = lstComplementoNAD[i].sNoFactura + "|" + sFolioPedimento + "|" + "Existe error al descargar archivo del S3";
                                lstFacturasNEncontradas.Add(sErrorPDF);
                            }
                        }
                        else
                        {
                            bXML = false;
                            sErrorPDF = lstComplementoNAD[i].sNoFactura + "|" + sFolioPedimento + "|" + "No tiene archivo XML";
                            lstFacturasNEncontradas.Add(sErrorPDF);
                        }


                        //Se llenan variables que se enviaran de respuesta
                        DateTime dtFP;
                        dtFP = DateTime.TryParse(sFechaPago, out dtFP) ? dtFP : DateTime.Today;
                        Expediente oArchivoExpedientePDF = new Expediente();
                        Expediente oArchivoExpedienteXML = new Expediente();

                        // 7 - CUENTA DE GASTOS NAD.
                        //Archivo XML
                        oArchivoExpedienteXML.iComplementoNAD = lstComplementoNAD[i].iIdFactura;
                        oArchivoExpedienteXML.sPatente = sPatente;
                        oArchivoExpedienteXML.sAduana = sAduana;
                        oArchivoExpedienteXML.sPedimento = sPedimento;
                        oArchivoExpedienteXML.dtFechaPago = dtFP;
                        oArchivoExpedienteXML.sFechaPago = sFechaPago;
                        oArchivoExpedienteXML.iIdEtiqueta = 2032;
                        oArchivoExpedienteXML.sNombreArchivo = lstComplementoNAD[i].sNoFactura + ".xml";
                        oArchivoExpedienteXML.sNoFactura = lstComplementoNAD[i].sNoFactura;
                        oArchivoExpedienteXML.iIdDocumento = lstComplementoNAD[i].iIdFactura;

                        if (bXML) // Si se ubico el archivo, se envia la información.
                        {
                            oArchivoExpedienteXML.sNombreArchivoDescargaZIP = sPatente + sAduana + sPedimento + ".zip";
                            oArchivoExpedienteXML.aArchivoBytes = aBytesXML;
                            oArchivoExpedienteXML.sNombreArchivoDescarga = lstComplementoNAD[i].sNoFactura + ".xml";

                            lstArchivosExpediente.Add(oArchivoExpedienteXML);
                        }
                        else
                        {
                            //Registra log error.
                            fn_RegistrarLogExpediente(oArchivoExpedienteXML, 2, "Error al obtener el archivo del servidor. |" + sErrorXML, idEnvioEx);
                        }

                        //Archivo PDF
                        oArchivoExpedientePDF.iComplementoNAD = lstComplementoNAD[i].iIdFactura;
                        oArchivoExpedientePDF.sPatente = sPatente;
                        oArchivoExpedientePDF.sAduana = sAduana;
                        oArchivoExpedientePDF.sPedimento = sPedimento;
                        oArchivoExpedientePDF.dtFechaPago = dtFP;
                        oArchivoExpedientePDF.sFechaPago = sFechaPago;
                        oArchivoExpedientePDF.iIdEtiqueta = 2032;
                        oArchivoExpedientePDF.sNombreArchivo = lstComplementoNAD[i].sNoFactura + ".pdf";
                        oArchivoExpedientePDF.sNoFactura = lstComplementoNAD[i].sNoFactura;
                        oArchivoExpedientePDF.iIdDocumento = lstComplementoNAD[i].iIdFactura;

                        if (bPDF) // Si se ubico el archivo, se envia la información.
                        {
                            oArchivoExpedientePDF.sNombreArchivoDescargaZIP = sPatente + sAduana + sPedimento + ".zip";
                            oArchivoExpedientePDF.aArchivoBytes = aBytesPDF;
                            oArchivoExpedientePDF.sNombreArchivoDescarga = lstComplementoNAD[i].sNoFactura + ".pdf";

                            lstArchivosExpediente.Add(oArchivoExpedientePDF);
                        }
                        else
                        {
                            //Registra log error.
                            fn_RegistrarLogExpediente(oArchivoExpedientePDF, 2, "Error al obtener el archivo del servidor. |" + sErrorPDF, idEnvioEx);
                        }
                    }
                    #endregion
                    break;
            }
        }
        catch (Exception ex)
        {
            
        }
        return lstArchivosExpediente;
    }

    private Resultado fn_EnviarTipoExpedienteConcor(List<Expediente> lstExpediente, string sFechaHoy, string sFechaMinima, DateTime dtHoy)
    {
        //Objeto a devolver
        Resultado objResultado = new Resultado();
        //comprueba si es la instancia de pruebas
        string sRuta = HttpContext.Current.Request.Url.ToString();
        //Se recorren los expedientes que van a enviar   
        foreach (Expediente oExpediente in lstExpediente)
        {
            //Se valida la ruta de carga de datos
            if (sRuta.Contains("/nadsi_prepro/"))//PRUEBAS
            {
                //Se instancia el servicio Web
                ServiceEEConcorPruebas.ServiceEEConcorClient oServiceEEConcor = new ServiceEEConcorPruebas.ServiceEEConcorClient();
                oServiceEEConcor.ClientCredentials.UserName.UserName = "EE.ERP";
                oServiceEEConcor.ClientCredentials.UserName.Password = "eEt2R&m7wTUE2]+ZUGRqd]puG?_G+nf.RrH@KWj";
                ServiceEEConcorPruebas.CCargarDocumento oCargarDocumento = new ServiceEEConcorPruebas.CCargarDocumento();
                ServiceEEConcorPruebas.ResponseCargarDocumento oResponseCargarDocumento = new ServiceEEConcorPruebas.ResponseCargarDocumento();

                //Se asignan los parametros
                oCargarDocumento.Patente = oExpediente.sPatente;
                oCargarDocumento.CveAduanaDespacho = oExpediente.sAduana;
                oCargarDocumento.Pedimento = oExpediente.sPedimento;
                oCargarDocumento.FechaPago = oExpediente.dtFechaPago;
                oCargarDocumento.NombreArchivoDescargaZip = oExpediente.sNombreArchivoDescargaZIP;
                oCargarDocumento.IDEtiqueta = oExpediente.iIdEtiqueta;
                oCargarDocumento.NombreDeArchivo = oExpediente.sNombreArchivo;
                oCargarDocumento.ContenidoArchivoBytes = oExpediente.aArchivoBytes;
                oCargarDocumento.NombreArchivoDescarga = oExpediente.sNombreArchivoDescarga;
                //Datos Opcionales
                oCargarDocumento.Edocument = null;
                oCargarDocumento.Comentarios = null;
                try
                {
                    //Se carga el documento
                    oResponseCargarDocumento = oServiceEEConcor.CargarDocumento(oCargarDocumento);
                    // Código - 111: Devuelve mensaje “Operación completada correctamente.”
                    // Código - 222: Devuelve mensaje de información(Validaciones, fin de procesos, etc.)
                    if (oResponseCargarDocumento._ResponseCode == 111)
                    {
                        objResultado.iResultado = 1;
                        objResultado.sMensaje = oResponseCargarDocumento._ResponseMessage;
                        fn_ActualizarEnvioArchivo(oExpediente.iIdDocumento, oExpediente.iIdEtiqueta);
                    }
                    else
                    {
                        objResultado.iResultado = 2;
                        objResultado.sMensaje = oResponseCargarDocumento._ResponseMessage;
                    }
                }
                catch (Exception ex)
                {
                    objResultado.iResultado = 2;
                    objResultado.sMensaje = ex.Message;
                }

            }
            else
            {
                //Se instancia el servicio
                ServiceEEConcor.ServiceEEConcorClient oServiceEEConcor = new ServiceEEConcor.ServiceEEConcorClient();
                oServiceEEConcor.ClientCredentials.UserName.UserName = "NADSI.Qro";
                oServiceEEConcor.ClientCredentials.UserName.Password = "6s#G8$ztAguJ9UXJvMjAyMkp1bjI3";
                ServiceEEConcor.CCargarDocumento oCargarDocumento = new ServiceEEConcor.CCargarDocumento();
                ServiceEEConcor.ResponseCargarDocumento oResponseCargarDocumento = new ServiceEEConcor.ResponseCargarDocumento();

                //Se asignan los parametros
                oCargarDocumento.Patente = oExpediente.sPatente;
                oCargarDocumento.CveAduanaDespacho = oExpediente.sAduana;
                oCargarDocumento.Pedimento = oExpediente.sPedimento;
                oCargarDocumento.FechaPago = oExpediente.dtFechaPago;
                oCargarDocumento.NombreArchivoDescargaZip = oExpediente.sNombreArchivoDescargaZIP;
                oCargarDocumento.IDEtiqueta = oExpediente.iIdEtiqueta;
                oCargarDocumento.NombreDeArchivo = oExpediente.sNombreArchivo;
                oCargarDocumento.ContenidoArchivoBytes = oExpediente.aArchivoBytes;
                oCargarDocumento.NombreArchivoDescarga = oExpediente.sNombreArchivoDescarga;
                //Datos Opcionales
                oCargarDocumento.Edocument = null;
                oCargarDocumento.Comentarios = null;
                try
                {
                    //Se carga el archivo
                    oResponseCargarDocumento = oServiceEEConcor.CargarDocumento(oCargarDocumento);
                    // Código - 111: Devuelve mensaje “Operación completada correctamente.”
                    // Código - 222: Devuelve mensaje de información(Validaciones, fin de procesos, etc.)
                    if (oResponseCargarDocumento._ResponseCode == 111)
                    {
                        objResultado.iResultado = 1;
                        objResultado.sMensaje = oResponseCargarDocumento._ResponseMessage;
                        fn_ActualizarEnvioArchivo(oExpediente.iIdDocumento, oExpediente.iIdEtiqueta);
                    }
                    else
                    {
                        objResultado.iResultado = 2;
                        objResultado.sMensaje = oResponseCargarDocumento._ResponseMessage;
                    }
                }
                catch (Exception ex)
                {
                    objResultado.iResultado = 2;
                    objResultado.sMensaje = ex.Message;
                }
            }
        }

        //Se validan los errores
        if (lstExpediente.Count > 0)
        {
            objResultado.sMensaje = "El expediente se envió con éxito.";
            objResultado.iResultado = 1;
        }
        else
        {
            objResultado.iResultado = 0;
            objResultado.sMensaje = "No existen archivos en el periodo seleccionado.";
        }
        lstExpediente.Clear();
        return objResultado;
    }
    #endregion

    #region ACTUALIZAR DOCUMENTO ENVIADO
    /// <summary>
    /// Método que permite actualizar el envio del documento a concor y no se vuelva a enviar
    /// </summary>
    /// <param name="iIdDocumento"></param>
    /// <param name="iEtiqueta"></param>
    private void fn_ActualizarEnvioArchivo(int iIdDocumento, int iEtiqueta)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        bool bRes;
        try
        {
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_ActualizarEnvioArchivo", 0);
            if (sRes == "1")
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdDocumento", SqlDbType.Int, iIdDocumento.ToString());
                objConexion.agregarParametroSP("@iEtiqueta", SqlDbType.Int, iEtiqueta.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    bRes = true;
                }
            }
        }
        catch { bRes = false; }
    }
    #endregion
}