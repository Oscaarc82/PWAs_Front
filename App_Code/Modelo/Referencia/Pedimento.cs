using System;
using System.Collections.Generic;
using System.Linq;
using GlobalWeb;
using System.Data;
using System.Globalization;
using System.ServiceModel;
using System.Text.RegularExpressions;
using System.Threading;
using System.Diagnostics;
using System.Threading.Tasks;

/// <summary>
/// Descripción breve de Pedimento
/// </summary>
public class Pedimento
{
	//constructor de la clase
    public Pedimento()
    {

    }

    #region Atributos
    //Atributos de a clase
    public bool bUltimo { get; set; }
    public int iIdPedimento { get; set; }
    public int iIdReferencia { get; set; }
    public int iIdSubReferencia { get; set; }
    public int iIdFolioTransitorio { get; set; }
    public string sInstancia { get; set; }
    public string sAduana { get; set; }
    public string sPatente { get; set; }
    public string sPedimento { get; set; }
    public string sFechaAlta { get; set; }
    public string sClaveDocumento { get; set; }
    public decimal dTipoCambio { get; set; }
    public string dFechaPago { get; set; }
    public decimal dValorAduana { get; set; }
    public decimal dValorComercial { get; set; }
    public decimal dImpuestosPagados { get; set; }
    public decimal dImpuestosAfianzados { get; set; }
    public decimal dPartidaPresupuestal { get; set; }
    public decimal dGastosDirectosCliente { get; set; }
    public int iCantidadFacturas { get; set; }
    public int iCantidadGuiaHouse { get; set; }
    public int iCantidadGuiaMaster { get; set; }
    public int iCantidadContenedores { get; set; }
    public int iCantidadAutos { get; set; }
    public int iTipoTransporte { get; set; }
    public int iCantidadCandados { get; set; }
    public string sCveContenedor { get; set; }
    public int iNumeroFraccion { get; set; }
    public int iNumeroPartida { get; set; }
    public int iNumeroRemesas { get; set; }
    public int iNumeroITEMFacturas { get; set; }
    public int iNumeroCoves { get; set; }
    public int iNumeroPartes { get; set; }
    public long iBulto { get; set; }
    public decimal dPesoBruto { get; set; }
    public decimal dPesoNeto { get; set; }
    public string sVolumen { get; set; }
    public string sDescripcionMercancia { get; set; }
    public string sClaseMercancia { get; set; }
    public string sMarcaMercancia { get; set; }
    public string sObservaciones { get; set; }
    public string dFechaETA { get; set; }
    public string sFacturas { get; set; }
    public string sFacturasComerciales { get; set; }
    public string sContenedor { get; set; }
    public string sTipoContenedor { get; set; }
    public decimal dTotalFactura { get; set; }
    public int iMetConsultados { get; set; }
    public int iPedConsultados { get; set; }
    public int iPedPorConsultar { get; set; }
    public List<Pedimento> lstPedimentosThread { get; set; }
    public Stopwatch oStop { get; set; }
    public List<Pedimento> lstPedimentosPacks { get; set; }
    public Pedimento oSiguientePedimentoPack { get; set; }
    public string sCoves { get; set; }
    private string sGuiasMaster { get; set; }
    private string sGuiasHouse { get; set; }

    public List<Pedimento> lstPedimentosNoEncontrados { get; set; }

    public bool bError { get; set; }
    public string sMensaje { get; set; }
    public string sUsuario { get; set; }
    public string sPassword { get; set; }
    public int iResultado { get; set; }
    public bool bConsultado { get; set; }
    public int iConsultados { get; set; }
    public string sHtml { get; set; }
    public string sGuiaHouse { get; set; }
    public int iIdPedimentoGuia { get; set; }
    public static int bConsultando { get; set; }
    public int iProceso { get; set; }
    public int iTipoConsulta { get; set; }

    public string sFechaEntrada { get; set; }
    public string sFacturadoA { get; set; }
    public string sIcoterms { get; set; }
    public string sPlanta { get; set; }
    public string sClase { get; set; }
    public string sDescripcion { get; set; }
    public string sCodigoPlanta { get; set; }


    public static Task oTask501;
    public static Task oTask502;
    public static Task oTask503;
    public static Task oTask504;
    public static Task oTask505;
    public static Task oTask506;
    public static Task oTask507;
    public static Task oTask510;
    public static Task oTask511;
    public static Task oTask516;
    public static Task oTask551;
    public static Task oTask552;
    public static Task oTaskDetalle;

    public Thread oThread { get; set; }
    private static string sUser = "GSW.Queretaro";
    private static string sPass = "31@10X2s";
    #endregion

    #region Metodo principal actualizar
    /// <summary>
    /// Actualiar un pedimento tomando la información desde global saai
    /// </summary>
    /// <param name="iIdSubReferencia">id de la subreferencia a la cual pertenece el pedimento</param>
    /// <returns></returns>
    public string fn_ActualizarPedimentosDesdeGlobalSAAI(int iIdSubReferencia)
    {
        //Conexion oConexion;
        // List<Pedimento> lstPedimentos;
        string sRes = "";
        try
        {

            // Consulta en global SAII
            Pedimento objPedimento = new Pedimento();
            objPedimento.iTipoConsulta = 4;
            objPedimento.iIdSubReferencia = iIdSubReferencia;
            objPedimento.fn_ActualizarPedimentosVarios(objPedimento);
            sRes = objPedimento.iResultado.ToString();

            return sRes;

            //Se crea el cliente de global site para consultar información
            //GlobalSAAIWEB_RegistrosSAAIM3SoapClient oClienteSite = new GlobalSAAIWEB_RegistrosSAAIM3SoapClient();
            //GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite = new GlobalSAAIWEB_RegistrosSAAIM3();



            //Usuario y contraseña para el webservice
            //sUsuario = "GSW.Queretaro";
            //sPassword = "31@10X2s";

            //Se declara una conexion a base de datos
            //oConexion = new Conexion();

            //Se declara una lista de pedimentos a los cuales se van a actualizar
            //lstPedimentos = new List<Pedimento>();

            ////Se consulta una lista de las subreferencias que tienen estatus 1 o 4 para ser consultadas en Global site
            //string[] arrNombreColumnas = { "iIdPedimento", "sAduana", "sPatente", "sPedimento", "sFechaAlta", "iIdReferencia", "sInstancia" };
            //string sQuery = "SELECT tP.idPedimento, cA.aduana AS sAduana, cP.patente AS sPatente, tP.pedimento,convert(varchar(10)," +
            //            "ts.fechaAlta ,103) as sFechaAlta,ts.idSubReferencia as iIdReferencia," +
            //            "(select (select nomInstancia from cInstancia where idInstancia=tr.idInstancia) from tReferenciaInstancia tr where idSubReferencia=ts.idSubReferencia) as sInstancia FROM tPedimento tP " +
            //            "INNER JOIN cAduana cA ON tP.idAduana = cA.idAduana INNER JOIN cPatente cP ON tP.idPatente = cP.idPatente " +
            //            "INNER JOIN tSubReferencia ts on(tP.idAduana = ts.idAduana and tP.idPatente = ts.idPatente and tP.pedimento = ts.pedimento) " +
            //            "WHERE tP.idEstatus in (1, 4, 5) AND tP.pedimento!='' and tP.pedimento is not null and tP.pedimento!='0' AND ts.idSubReferencia = " + iIdSubReferencia + " ";
            //oConexion.ejecutaRecuperaObjetoLista(sQuery, arrNombreColumnas, lstPedimentos);

            ////Se valida que el pedimento contenga firma de banco para proseguir con la consulta
            //fn_PedimentosAbiertosPagados(lstPedimentos, oClienteSite);

            // Recorrer el arreglo de pedimentos para ver si se obtuvo la informacion de todos
            //foreach(Pedimento objPedimento in lstPedimentos)
            //{
            //    if (!objPedimento.bConsultado)
            //    {
            //        this.bConsultado = false;
            //        return "No se encontro informacion de todos los pedimentos";
            //    }
            //}
            //this.bConsultado = true;

            ////Se obtienen los datos provenientes de registro 501
            //fn_ObtenerDatos501(lstPedimentos, oClienteSite);

            ////Se obtiene los datos provenientes de registro 502
            //fn_ObtenerDatos502(lstPedimentos, oClienteSite);

            ////Se obtiene los datos provenientes de registro 502
            //fn_ObtenerDatos503(lstPedimentos, oClienteSite);

            ////Se obtiene los datos provenientes de registro 502
            //fn_ObtenerDatos504(lstPedimentos, oClienteSite);

            ////Se obtienen los datos provenientes de registro 505
            //fn_ObtenerDatos505(lstPedimentos, oClienteSite);

            ////Se obtienen los datos provenientes de registro 506
            //fn_ObtenerDatos506(lstPedimentos, oClienteSite);

            ////Se obtienen los datos provenientes de registro 507
            //fn_ObtenerDatos507(lstPedimentos, oClienteSite);

            ////Se obtienen los datos provenientes de registro 510
            //fn_ObtenerDatos510(lstPedimentos, oClienteSite);

            ////Se obtienen los datos provenientes de registro 511
            //ObtenerDatos511(lstPedimentos, oClienteSite);

            ////Se obtiene  los datos provenientes de registro 551
            //fn_ObtenerDatos551(lstPedimentos, oClienteSite);

            ////Se obtiene  los datos provenientes de registro 552
            //fn_ObtenerDatos552(lstPedimentos, oClienteSite);

            ////SE obtienen los detalles de la factura
            //fn_ObtenerDatosDetalle(lstPedimentos, oClienteSite);
        }
        catch (Exception e)
        {
            return sRes + e;
        }

        //int icont = 0;
        //// Recorrer el arreglo de pedimentos para ver si se obtuvo la informacion en coves y facturas
        //foreach (Pedimento objPedimento in lstPedimentos)
        //{
        //    if(objPedimento.sCoves!=null && objPedimento.sCoves != "") { icont++; }
        //    else if(objPedimento.sFacturas != null && objPedimento.sFacturas != "") { icont++; }
        //}
        
        //if (icont > 0)
        //{
        //    //Se actualiza el pedimento
        //    fn_ConsultaTerminadaPedimentos(lstPedimentos);
        //}
        //else
        //{
        //    //Convertir lista de objetos a DataTable
        //    DataTable dtbPedimentos = fn_ObtenerDatatable(lstPedimentos);

        //    //Realiza la actualización
        //    oConexion.bulkTablaGenerico("pa_ActualizarPedimentos", "@dtbPedimentos", dtbPedimentos);
        //}
        //return sRes;
    }
    #endregion

    #region fn_ActualizarPedimentosDesdeGlobalSAAI
    /// <summary>
    /// Método para actualizar los pedimentos desde WS
    /// </summary>
    public void fn_ActualizarPedimentosDesdeGlobalSAAI()
    {
        Conexion oConexion;
        this.iResultado = 1;
        // Almacenar tiempo inicial
        this.oStop = Stopwatch.StartNew();
        this.oStop.Start();
        try
        {
            //Se declara una conexion a base de datos
            oConexion = new Conexion();

            //Se declara una lista de pedimentos a los cuales se van a actualizar
            lstPedimentosThread = new List<Pedimento>();
            lstPedimentosNoEncontrados=new List<Pedimento>();

            //Se consulta una lista de las subreferencias que tienen estatus 1 o 4 para ser consultadas en Global site
            string[] arrNombreColumnas = { "iIdPedimento", "sAduana", "sPatente", "sPedimento", "sFechaAlta", "iIdReferencia", "sInstancia" };
            this.iPedPorConsultar = 2000;
            string sQuery = "EXEC pa_IniciarConsultaPedimento";
            oConexion.ejecutaRecuperaObjetoLista(sQuery, arrNombreColumnas, lstPedimentosThread);

            // Validar halla informacion
            if(lstPedimentosThread == null || lstPedimentosThread.Count == 0)
            {
                iResultado = 0;
                this.sMensaje = "Consulta mal configurada";
                fn_ConsultaTerminada(this);
                return;
            }

            bConsultando = 1;
            //Se recorre el listado de los pedimentos
            foreach (Pedimento oPedimento in lstPedimentosThread)
            {
                //Usuario y contraseña para el webservice
                oPedimento.sUsuario = "GSW.Queretaro";
                oPedimento.sPassword = "31@10X2s";
                if (bConsultando != 1)
                    break;
                //Se valida que exista informacion para poder obtener informacion faltante
                if(oPedimento.fn_PedimentosAbiertosPagados(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()))
                {
                    try
                    {
                        //Se ejecutan tareas asincronicas para obtener los datos
                        oTask501 = new Task(() => oPedimento.fn_ObtenerDatos501(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask501.Start();
                        oTask502 = new Task(() => oPedimento.fn_ObtenerDatos502(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask502.Start();
                        oTask505 = new Task(() => oPedimento.fn_ObtenerDatos505(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask505.Start();
                        oTask506 = new Task(() => oPedimento.fn_ObtenerDatos506(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask506.Start();
                        oTask507 = new Task(() => oPedimento.fn_ObtenerDatos507(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask507.Start();
                        oTask510 = new Task(() => oPedimento.fn_ObtenerDatos510(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask510.Start();
                        oTask511 = new Task(() => oPedimento.fn_ObtenerDatos511(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask511.Start();
                        oTask551 = new Task(() => oPedimento.fn_ObtenerDatos551(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask551.Start();
                        oTaskDetalle = new Task(() => oPedimento.fn_ObtenerDatosDetalle(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTaskDetalle.Start();

                        //Se espera a que terminen todas las tareas
                        Task.WaitAll(new Task[] { oTask505, oTask506, oTask507, oTask510, oTask511, oTask551, oTaskDetalle });

                        //Se crea una tupla CORRECTA
                        this.sHtml += "<tr style='border: 1px solid black;'><td style='border: 1px solid black; padding: 4px;'>" +
                                            oPedimento.sAduana + "-" + oPedimento.sPatente + "-" + oPedimento.sPedimento + "</td>" +
                                    "<td style='border: 1px solid black;  padding: 4px; color: blue'>Consultado</td></tr>";
                        this.iPedConsultados++;
                    } catch (Exception e)
                    {
                        //Se crea una tupla de ERROR
                        this.sHtml += "<tr style='border: 1px solid black;'><td style='border: 1px solid black; padding: 4px;'>" +
                                        oPedimento.sAduana + "-" + oPedimento.sPatente + "-" + oPedimento.sPedimento + "</td>" +
                                "<td style='border: 1px solid black;  padding: 4px; color: red'>Error</td></tr>";
                    }
                    
                } else
                {
                    //Se crea una tupla de NO ENCONTRADO
                    this.sHtml += "<tr style='border: 1px solid black;'><td style='border: 1px solid black; padding: 4px;'>" +
                                        oPedimento.sAduana + "-" + oPedimento.sPatente + "-" + oPedimento.sPedimento + "</td>" +
                                "<td style='border: 1px solid black;  padding: 4px; color: orange'>No encontrado</td></tr>";
                }
            }

            //Se ejecuta el método para terminar la ejecución
            fn_ConsultaTerminada(this);
        }
        catch (Exception e)
        {
            // Agregar error al mensaje
            this.sMensaje = e.Message;
            this.sMensaje = "<hr> " + e.StackTrace;
            this.iResultado = 0;
            fn_ConsultaTerminada(this);
        }      
    }
    #endregion



    #region fn_ConsultaTerminada
    /// <summary>
    /// Método para guardar los datos de los pedimentos
    /// </summary>
    /// <param name="oPedimento"></param>
    public void fn_ConsultaTerminada(Pedimento oPedimento)
    {
        //Se declara una conexion a base de datos
        Conexion oConexion = new Conexion();

        if (oPedimento.iProceso != 1)
        {
            //Convertir lista de objetos a DataTable
            DataTable dtbCoves;
            DataTable dtbFacturas;
            DataTable dtbPedimentos;
            DataTable dtbPedimentosNoEncontrados;
            //Se crea un objeto Tuple para convertir varias tablas con un listado
            Tuple<DataTable, DataTable, DataTable> objTuple;

            //Se llama el método para obtener los DataTables de los pedimentos
            objTuple = fn_ObtenerDatatableVarias(this.lstPedimentosThread);

            //Se asignan los valores devueltos del objeto Tuple
            dtbPedimentos = objTuple.Item1;
            dtbCoves = objTuple.Item2;
            dtbFacturas = objTuple.Item3;

            string sRes = "";
            // Terminar conteo
            this.oStop.Stop();

            //Valida que la tabla contenga tuplas 
            if (dtbPedimentos.Rows.Count != 0)
            {
                // Guardar en base de datos
                sRes = oConexion.bulkTablaGenericoVarias("pa_ActualizarPedimentosVarios", "@dtbPedimentos", "@dtbCoves", "@dtbFacturas", dtbPedimentos, dtbCoves, dtbFacturas);
            }

            //Convertir a tabla los pedimentos no encontrados
            dtbPedimentosNoEncontrados = fn_ObtenerDatatableNoEncontrados(this.lstPedimentosNoEncontrados);
            oConexion.bulkTablaGenerico("pa_ActualizarPedimentosNoEncontrados", "@dtbPedimentos", dtbPedimentosNoEncontrados);
            // Terminar conteo
            this.oStop.Stop();

            // Enviar correo 
            Email objEmail = new Email("Consulta pedimento");
            objEmail.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.Normal);
            objEmail._AddTo("jesus.guerrero@nadglobal.com");
            objEmail._AddCC("carlos.arriaga@nadglobal.com");
            // Verificar si hubo error
            if (this.iResultado != 1)
            {
                string sHtml = "<html>";
                sHtml += "<h2>Error en la consulta de los pedimentos</h2>";
                sHtml += "<hr> <h4>Resumen de los pedimentos (" + this.iPedConsultados + "/" + this.lstPedimentosThread.Count + "):<h4>";
                sHtml += "<table style='border: 1px solid black;'>";
                sHtml += this.sHtml;
                sHtml += "</table>";
                sHtml += "<hr> <h4 style='color:red;'>Error: " + this.sMensaje + "</h4>";
                sHtml += "<hr> Tiempo invertido: " + (this.oStop.ElapsedMilliseconds) + "ms";
                sHtml += "</html>";
                objEmail._AddBody(sHtml);
            }
            else
            {
                string sHtml = "<html>";
                sHtml += "<h2>Consulta completada correctamente</h2>";
                sHtml += "<hr> <h4>Resumen de los pedimentos (" + this.iPedConsultados + "/" + this.lstPedimentosThread.Count + "):<h4>";
                sHtml += "<table style='border: 1px solid black;'>";
                sHtml += this.sHtml;
                sHtml += "</table>";
                sHtml += "<hr> Tiempo invertido: " + (this.oStop.ElapsedMilliseconds) + "ms  ";
                sHtml += "<hr> Tiempo invertido: " + sRes + "";
                sHtml += "</html>";
                objEmail._AddBody(sHtml);
            }

            // Poner resultado en dos para que no vuelva a entrar
            this.iResultado = 2;
            //objEmail.sendMail();
        }
        else if (oPedimento.iProceso == 1)
        {
            DataTable dtbPedimentos;
            DataTable dtbPedimentosNoEncontrados;

            //Convertir lista de pedimentos en un Datatable
            dtbPedimentos = fn_ObtenerDatatable(this.lstPedimentosThread);

            string sRes = "";

            if (dtbPedimentos.Rows.Count != 0)
            {  // Guardar en base de datos
                sRes = oConexion.bulkTablaGenerico("pa_ActualizarPedimentosVariosInfo", "@dtbPedimentos", dtbPedimentos);
            }

            //Convertir a tabla los pedimentos no encontrados
            dtbPedimentosNoEncontrados = fn_ObtenerDatatableNoEncontrados(this.lstPedimentosNoEncontrados);
            sRes = oConexion.bulkTablaGenerico("pa_ActualizarPedimentosNoEncontrados", "@dtbPedimentos", dtbPedimentosNoEncontrados);
            this.iResultado= int.Parse(sRes);
            if (this.iResultado == 1)
            {
                this.sMensaje = "Ejecutado correctamente";
            }
            else
            {
                this.sMensaje = "Error en la consulta";
            }
        }

    }
    #endregion


    #region fn_ExisteInformacionEnSAAI
    /// <summary>
    /// Consulta si existe información del pedimento relacionado a una subreferencia en global SAAI
    /// </summary>
    /// <param name="iIdSubReferencia">id de la sub referencia</param>
    /// <returns></returns>
    public bool fn_ExisteInformacionEnSAAI(int iIdSubReferencia)
    {
        //Variable para validar si existe el pedimento
        bool bExiste = true;

        //Se crea el cliente de global site para consultar información
        GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite = new GlobalSAAIWEB_RegistrosSAAIM3();

        //Usuario y contraseña para el webservice
        sUsuario = "GSW.Queretaro";
        sPassword = "31@10X2s";

        //Se declara una conexion a base de datos
        Conexion oConexion = new Conexion();

        //Se declara una lista de pedimentos a los cuales se van a actualizar
        List<Pedimento> lstPedimentos = new List<Pedimento>();

        //Se consulta una lista de las subreferencias que tienen estatus 1 o 4 para ser consultadas en Global site
        string[] arrNombreColumnas = { "iIdPedimento", "sAduana", "sPatente", "sPedimento", "sFechaAlta" };
        string sQuery = "SELECT tP.idPedimento, cA.aduana AS sAduana, cP.patente AS sPatente, tP.pedimento,convert(varchar(10),"+
                        "ts.fechaAlta ,103) as sFechaAlta FROM tPedimento tP "+
                        "INNER JOIN cAduana cA ON tP.idAduana = cA.idAduana INNER JOIN cPatente cP ON tP.idPatente = cP.idPatente "+
                        "INNER JOIN tSubReferencia ts on(tP.idAduana = ts.idAduana and tP.idPatente = ts.idPatente and tP.pedimento = ts.pedimento) "+
                        "WHERE tP.idEstatus in (1, 4, 5) AND tP.pedimento!='' and tP.pedimento is not null and tP.pedimento!='0' AND  ts.idSubReferencia = " + iIdSubReferencia + " " ;
            oConexion.ejecutaRecuperaObjetoLista(sQuery, arrNombreColumnas, lstPedimentos);


        // Por cada pedimento en la lista
        foreach (Pedimento oPedimento in lstPedimentos)
        {
            //Se agrega como fecha inicial el alta de la referencia
            string sFechaInicial = oPedimento.sFechaAlta;
            DateTime dtFechaInicial = DateTime.ParseExact(sFechaInicial, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            DateTime dtFechaFin = DateTime.ParseExact(sFechaInicial, "dd/MM/yyyy",CultureInfo.InvariantCulture);
            sFechaInicial = dtFechaInicial.AddMonths(-1).ToString("dd/MM/yyyy");
            string sFechaFin = dtFechaFin.AddMonths(2).ToString("dd/MM/yyyy");
            oClienteSite.Timeout = 5000;
            CWSRegistrosPublicosPedimentos[] arrRegistros;
            try
            {
                //Se obtiene la información del pedimento desde global site
                arrRegistros = oClienteSite.PedimentosAbiertosPagados(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento,sFechaInicial,sFechaFin,"");
                
            }catch(Exception ex)
            {
                if (ex.ToString().Contains("tiempo")|| ex.ToString().Contains("time"))
                {
                    arrRegistros = oClienteSite.PedimentosAbiertosPagados(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento, "", "", "");
                }
                else
                {
                    arrRegistros = null;
                }
            }
            //Si se encontraron registros 
            if (arrRegistros == null || arrRegistros.Count() == 0)
            {
                //No existe el pedimento
                bExiste = false;
            }
            else
            {
                if (!String.IsNullOrEmpty(arrRegistros[0].FirmaBanco))
                {
                    //Existe el pedimento
                    bExiste = true;
                }
                else
                {
                    bExiste = false;
                }
            }
        }
        return bExiste;
    }

    #endregion

    #region fn_PedimentosAbiertosPagados Metodo Inicial LISTA
    /// <summary>
    /// Metodo principal para validar que exista firma de banco de una lista de pedimentos
    /// y poder consultar los metodos relacionados
    /// </summary>
    /// <param name="lstPedimentos"></param>
    /// <param name="oClienteSite"></param>
    public void fn_PedimentosAbiertosPagados(List<Pedimento> lstPedimentos, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        foreach (Pedimento oPedimento in lstPedimentos)
        {
            //Se agrega como fecha inicial el alta de la referencia
            string sFechaInicial = oPedimento.sFechaAlta;
            DateTime dtFechaInicial = DateTime.ParseExact(sFechaInicial, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            DateTime dtFechaFin = DateTime.ParseExact(sFechaInicial, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            sFechaInicial = dtFechaInicial.AddMonths(-1).ToString("dd/MM/yyyy");
            string sFechaFin = dtFechaFin.AddMonths(2).ToString("dd/MM/yyyy");

            CWSRegistrosPublicosPedimentos[] arrRegistros;
            oClienteSite.Timeout = 5000;
            try 
            {
                arrRegistros = oClienteSite.PedimentosAbiertosPagados(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento, sFechaInicial, sFechaFin, "");
            }
            catch (Exception ex)
            {
                if (ex.ToString().Contains("tiempo")|| ex.ToString().Contains("time"))
                {
                    arrRegistros = oClienteSite.PedimentosAbiertosPagados(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento, "", "", "");
                }
                else
                {
                    arrRegistros = null;
                }
            }

            //Se valida si ya se encuentra firma de banco
            if (arrRegistros != null&& arrRegistros.Count()>0)
            {
                if (!String.IsNullOrEmpty(arrRegistros[0].FirmaBanco))
                {
                    oPedimento.bConsultado = true;
                    iConsultados++;
                }
            }
        }
    }
    #endregion

    #region fn_PedimentosAbiertosPagados Metodo Inicial UNICO
    /// <summary>
    /// Metodo incial para validar si un pedimento contiene firma de banco
    /// y consultar sus registros
    /// </summary>
    /// <param name="oPedimento"></param>
    /// <param name="oClienteSite"></param>
    /// <returns></returns>
    public bool fn_PedimentosAbiertosPagados(Pedimento oPedimento, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        //Se agrega como fecha inicial el alta de la referencia
        string sFechaInicial = oPedimento.sFechaAlta;
        DateTime dtFechaInicial = DateTime.ParseExact(sFechaInicial, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        DateTime dtFechaFin = DateTime.ParseExact(sFechaInicial, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        sFechaInicial = dtFechaInicial.AddMonths(-1).ToString("dd/MM/yyyy");
        string sFechaFin = dtFechaFin.AddMonths(2).ToString("dd/MM/yyyy");

        CWSRegistrosPublicosPedimentos[] arrRegistros;
        oClienteSite.Timeout = 5000;
        try
        {
            arrRegistros = oClienteSite.PedimentosAbiertosPagados(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento, sFechaInicial, sFechaFin, "");
        }
        catch (Exception ex)
        {
            arrRegistros = null;
        }

        //Se valida si ya se encuentra firma de banco
        if (arrRegistros != null && arrRegistros.Count() > 0)
        {
            if (!String.IsNullOrEmpty(arrRegistros[0].FirmaBanco))
            {
                oPedimento.bConsultado = true;
                iConsultados++;
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }
        
    }


    public bool fn_ValidarPedimentoPagado(Pedimento oPedimento, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        CWSRegistrosPublicos[] arrRegistros;
        oClienteSite.Timeout = 5000;
        try
        {
            arrRegistros = oClienteSite.Registros501Pagados(oPedimento.sUsuario, oPedimento.sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento, "", "", "");
        }
        catch (Exception ex)
        {
            arrRegistros = null;
        }

        //Se valida si ya se encuentra firma de banco
        if (arrRegistros != null && arrRegistros.Count() > 0)
        {
            if (!String.IsNullOrEmpty(arrRegistros[0].CAMPO_8))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }

    }
    #endregion 

    #region Obtener datos

    /// <summary>
    /// Obtener datos desde el global sai metodo 501
    /// </summary>
    /// <param name="lstPedimentos">lista de pedimentos</param>
    /// <param name="oClienteSite">el cliente del WS</param>
    public void fn_ObtenerDatos501(List<Pedimento> lstPedimentos, GlobalWeb.GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        // Por cada pedimento en la lista
        foreach (Pedimento oPedimento in lstPedimentos)
        {

            CWSRegistrosPublicos[] arrRegistros;
            oClienteSite.Timeout = 5000;
            try
            {
                //Se obtiene la información del pedimento desde global site
                arrRegistros = oClienteSite.Registros501(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
            }
            catch (Exception)
            {
                arrRegistros = null;
            }

            //Si se encontraron registros 
            if (arrRegistros != null)
            {
                //Se realizan validaciones para planta EXWORK
                bool bPlanta = arrRegistros[0].CAMPO_52.Contains("EXWORK");
                if (bPlanta == true)
                {
                    //NombrePlanta
                    oPedimento.sPlanta = arrRegistros[0].CAMPO_52;
                    //codigoPlanta
                    oPedimento.sCodigoPlanta = "Operación EXW";
                }
                else
                {  //NombrePlanta
                    oPedimento.sPlanta = arrRegistros[0].CAMPO_53;
                    //codigoPlanta
                    oPedimento.sCodigoPlanta = arrRegistros[0].CAMPO_52;
                }

                //Se realiza validación para clase
                string sClase = arrRegistros[0].CAMPO_49.ToUpper();

                Boolean bClase = sClase.Contains("BULTOS");
                Boolean bClase2 = sClase.Contains("CONTENEDOR");
                Boolean bClase3 = sClase.Contains("CONTENEDORES");
                Boolean bClase4 = sClase.Contains("VEHICULO");
                Boolean bClase5 = sClase.Contains("VEHICULOS");

                //clase
                oPedimento.sClase = arrRegistros[0].CAMPO_49;
                if (bClase == true) { oPedimento.sClase = "Bultos"; }
                if (bClase2 == true) { oPedimento.sClase = "Contenedor"; }
                if (bClase3 == true) { oPedimento.sClase = "Contenedores"; }
                if (bClase4 == true) { oPedimento.sClase = "Vehiculo"; }
                if (bClase5 == true) { oPedimento.sClase = "Vehiculos"; }

                //Se verifica si se contiene la clase vehiculo o vehiculos               
                Boolean bClaseS = oPedimento.sClase.Contains("Vehiculo");
                Boolean bClaseP = oPedimento.sClase.Contains("Vehiculos");
                string sDecripcion = "Mercancias Varias";
                if (bClaseS == true) { sDecripcion = "Automovil"; }
                if (bClaseP == true) { sDecripcion = "Automoviles"; }

                //Descripcion
                oPedimento.sDescripcion = sDecripcion;
                //Facturado A
                oPedimento.sFacturadoA = arrRegistros[0].CAMPO_22;
                //Clave de pedimento
                oPedimento.sClaveDocumento = arrRegistros[0].CAMPO_6;
                //Tipo de cambio
                string sTipoCambio = String.IsNullOrEmpty(arrRegistros[0].CAMPO_11) ? "0" : arrRegistros[0].CAMPO_11;
                oPedimento.dTipoCambio = decimal.Parse(sTipoCambio, CultureInfo.InvariantCulture);
                // Valuar en aduanas 
                string sValorAduana = String.IsNullOrEmpty(arrRegistros[0].CAMPO_50) ? "0" : arrRegistros[0].CAMPO_50;
                oPedimento.dValorAduana = decimal.Parse(sValorAduana, CultureInfo.InvariantCulture);
                //Peso bruto
                string sPesoBruto = String.IsNullOrEmpty(arrRegistros[0].CAMPO_17) ? "0" : arrRegistros[0].CAMPO_17;
                oPedimento.dPesoBruto = decimal.Parse(sPesoBruto, CultureInfo.InvariantCulture);
                //Bulto
                string sBulto = String.IsNullOrEmpty(arrRegistros[0].CAMPO_49) ? "0" : arrRegistros[0].CAMPO_49;
                Match oMatch = Regex.Match(sBulto, "(\\d+)");
                sBulto = String.IsNullOrEmpty(oMatch.Value) ? "0" : oMatch.Value;
                oPedimento.iBulto = long.Parse(sBulto, CultureInfo.InvariantCulture);
            }
        }
    }
    #endregion

    #region fn_ObtenerDatos501
    /// <summary>
    /// Obtener datos desde el global sai metodo 501
    /// </summary>
    /// <param name="oPedimento">lis</param>
    /// <param name="oClienteSite">el cliente del WS</param>
    public void fn_ObtenerDatos501(Pedimento oPedimento, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
         CWSRegistrosPublicos[] arrRegistros;
        oClienteSite.Timeout = 5000;
        try
        {
            //Se obtiene la información del pedimento desde global site
            arrRegistros = oClienteSite.Registros501(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
        }
        catch (Exception ex)
        {
            arrRegistros = null;
        }
        //Si se encontraron registros 
        if (arrRegistros != null)
        {
            //Se realizan validaciones para planta EXWORK
            Boolean bPlanta = arrRegistros[0].CAMPO_52.Contains("EXWORK");
            if (bPlanta == true)
            {
                //NombrePlanta
                oPedimento.sPlanta = arrRegistros[0].CAMPO_52;
                //codigoPlanta
                oPedimento.sCodigoPlanta = "Operación EXW";
            }
            else
            {  //NombrePlanta
                oPedimento.sPlanta = arrRegistros[0].CAMPO_53;
                //codigoPlanta
                oPedimento.sCodigoPlanta = arrRegistros[0].CAMPO_52;
            }

            //Se realiza validación para clase
            string sClase = arrRegistros[0].CAMPO_49.ToUpper();
            
            Boolean bClase = sClase.Contains("BULTOS");
            Boolean bClase2 = sClase.Contains("CONTENEDOR");
            Boolean bClase3 = sClase.Contains("CONTENEDORES");
            Boolean bClase4 = sClase.Contains("VEHICULO");
            Boolean bClase5 = sClase.Contains("VEHICULOS");

            //clase
            oPedimento.sClase = arrRegistros[0].CAMPO_49;
            if (bClase  == true) { oPedimento.sClase = "Bultos"; }
            if (bClase2 == true) { oPedimento.sClase = "Contenedor"; }
            if (bClase3 == true) { oPedimento.sClase = "Contenedores"; }
            if (bClase4 == true) { oPedimento.sClase = "Vehiculo"; }
            if (bClase5 == true) { oPedimento.sClase = "Vehiculos"; }

            //Se verifica si se contiene la clase vehiculo o vehiculos               
            Boolean bClaseS = oPedimento.sClase.Contains("Vehiculo");
            Boolean bClaseP = oPedimento.sClase.Contains("Vehiculos");
            string sDecripcion = "Mercancias Varias";
            if (bClaseS == true) { sDecripcion = "Automovil"; }
            if (bClaseP == true) { sDecripcion = "Automoviles"; }

            //Descripcion
            oPedimento.sDescripcion = sDecripcion;
            //Facturado A
            oPedimento.sFacturadoA = arrRegistros[0].CAMPO_22;
            //Clave de pedimento
            oPedimento.sClaveDocumento = arrRegistros[0].CAMPO_6;
            //Tipo de cambio
            string sTipoCambio = String.IsNullOrEmpty(arrRegistros[0].CAMPO_11) ? "0" : arrRegistros[0].CAMPO_11;
            oPedimento.dTipoCambio = decimal.Parse(sTipoCambio, CultureInfo.InvariantCulture);
            // Valuar en aduanas 
            string sValorAduana = String.IsNullOrEmpty(arrRegistros[0].CAMPO_50) ? "0" : arrRegistros[0].CAMPO_50;
            oPedimento.dValorAduana = decimal.Parse(sValorAduana, CultureInfo.InvariantCulture);
            //Peso bruto
            string sPesoBruto = String.IsNullOrEmpty(arrRegistros[0].CAMPO_17) ? "0" : arrRegistros[0].CAMPO_17;
            oPedimento.dPesoBruto = decimal.Parse(sPesoBruto, CultureInfo.InvariantCulture);
            //Bulto
            string sBulto = String.IsNullOrEmpty(arrRegistros[0].CAMPO_49) ? "0" : arrRegistros[0].CAMPO_49;
            Match oMatch = Regex.Match(sBulto, "(\\d+)");
            sBulto = String.IsNullOrEmpty(oMatch.Value) ? "0" : oMatch.Value;
            oPedimento.iBulto = long.Parse(sBulto, CultureInfo.InvariantCulture);

            //Tipo de transporte            
            if (arrRegistros[0].CAMPO_18.ToString() != "")
            {
                oPedimento.iTipoTransporte = int.Parse(arrRegistros[0].CAMPO_18);
            }
            else
            {
                oPedimento.iTipoTransporte = 0;
            }
        }
    }
    #endregion

    #region fn_ObtenerDatos502
    /// <summary>
    /// Obtener datos de una lista de pedimentos
    /// </summary>
    /// <param name="lstPedimentos"></param>
    /// <param name="oClienteSite"></param>
    public void fn_ObtenerDatos502(List<Pedimento> lstPedimentos, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        foreach(Pedimento oPedimento in lstPedimentos)
        {
            oClienteSite.Timeout = 5000;
            CWSRegistrosPublicos[] arrRegistros;
            try
            {
                arrRegistros = oClienteSite.Registros502(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
            }
            catch (Exception ex)
            {
                arrRegistros = null;
            }

            if (arrRegistros != null)
            {
                oPedimento.sTipoContenedor = arrRegistros[0].CAMPO_5;
                oPedimento.sContenedor = arrRegistros[0].CAMPO_7;
            }
        }
    }

    
    /// <summary>
    /// Obtener datos de un solo Pedimento
    /// </summary>
    /// <param name="oPedimento"></param>
    /// <param name="oClienteSite"></param>
    public void fn_ObtenerDatos502(Pedimento oPedimento, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        oClienteSite.Timeout = 5000;
        CWSRegistrosPublicos[] arrRegistros;
        try
        {
            arrRegistros = oClienteSite.Registros502(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
        }
        catch (Exception ex)
        {
            arrRegistros = null;
        }

        if (arrRegistros != null)
        {
            oPedimento.sTipoContenedor = arrRegistros[0].CAMPO_5;
            oPedimento.sContenedor = arrRegistros[0].CAMPO_7;
        }
    }
    #endregion

    #region fn_ObtenerDatos503
    /// <summary>
    /// Obtener datos de una lista de pedimentos
    /// </summary>
    /// <param name="lstPedimentos"></param>
    /// <param name="oClienteSite"></param>
    public void fn_ObtenerDatos503(List<Pedimento> lstPedimentos, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        foreach (Pedimento oPedimento in lstPedimentos)
        {
            oClienteSite.Timeout = 5000;
            CWSRegistrosPublicos[] arrRegistros;
            try
            {
                arrRegistros = oClienteSite.Registros503(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
            }
            catch (Exception ex)
            {
                arrRegistros = null;
            }

            if (arrRegistros != null)
            {
                int iCGuiaMaster = (from x in arrRegistros where !String.IsNullOrEmpty(x.CAMPO_4) && x.CAMPO_4 == "M" select x.CAMPO_3).Distinct().Count();
                oPedimento.iCantidadGuiaMaster = iCGuiaMaster;

                int iCGuiaHouse = (from x in arrRegistros where !String.IsNullOrEmpty(x.CAMPO_4) && x.CAMPO_4 == "H" select x.CAMPO_3).Distinct().Count();
                oPedimento.iCantidadGuiaHouse = iCGuiaHouse;
            }
        }
    }


    /// <summary>
    /// Obtener datos de un solo Pedimento
    /// </summary>
    /// <param name="oPedimento"></param>
    /// <param name="oClienteSite"></param>
    public void fn_ObtenerDatos503(Pedimento oPedimento, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        oClienteSite.Timeout = 5000;
        CWSRegistrosPublicos[] arrRegistros;
        try
        {
            arrRegistros = oClienteSite.Registros503(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
        }
        catch (Exception ex)
        {
            arrRegistros = null;
        }

        if (arrRegistros != null)
        {
            int iCGuiaMaster = (from x in arrRegistros where !String.IsNullOrEmpty(x.CAMPO_4) && x.CAMPO_4 =="M" select x.CAMPO_3).Distinct().Count();
            oPedimento.iCantidadGuiaMaster = iCGuiaMaster;
            oPedimento.sGuiasMaster= String.Join(",", (from x in arrRegistros where !String.IsNullOrEmpty(x.CAMPO_4) && x.CAMPO_4 == "M" select x.CAMPO_3).Distinct());

            int iCGuiaHouse = (from x in arrRegistros where !String.IsNullOrEmpty(x.CAMPO_4) && x.CAMPO_4 == "H"  select x.CAMPO_3).Distinct().Count();
            oPedimento.iCantidadGuiaHouse = iCGuiaHouse;
            oPedimento.sGuiasHouse = String.Join(",", (from x in arrRegistros where !String.IsNullOrEmpty(x.CAMPO_4) && x.CAMPO_4 == "H" select x.CAMPO_3).Distinct());
        }
    }
    #endregion

    #region fn_ObtenerDatos504
    /// <summary>
    /// Obtener datos de una lista de pedimentos
    /// </summary>
    /// <param name="lstPedimentos"></param>
    /// <param name="oClienteSite"></param>
    public void fn_ObtenerDatos504(List<Pedimento> lstPedimentos, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        foreach (Pedimento oPedimento in lstPedimentos)
        {
            oClienteSite.Timeout = 5000;
            CWSRegistrosPublicos[] arrRegistros;
            try
            {
                arrRegistros = oClienteSite.Registros504(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
            }
            catch (Exception ex)
            {
                arrRegistros = null;
            }

            //cadena con claves de contenedores
            string sCveContenedor = "";

            if (arrRegistros != null)
            {
                //Contenedores
                int iCContenedores = (from x in arrRegistros where !String.IsNullOrEmpty(x.CAMPO_3) select x.CAMPO_3).Distinct().Count();
                oPedimento.iCantidadContenedores = iCContenedores;
                //claves contenedores

                for (int i = 0; i < iCContenedores; i++)
                {
                    sCveContenedor = sCveContenedor + arrRegistros[i].CAMPO_4 + ",";
                }

                sCveContenedor = sCveContenedor.TrimEnd(',');
                oPedimento.sCveContenedor = sCveContenedor;
            }
        }
    }

    /// <summary>
    /// Obtener datos de un solo Pedimento
    /// </summary>
    /// <param name="oPedimento"></param>
    /// <param name="oClienteSite"></param>
    public void fn_ObtenerDatos504(Pedimento oPedimento, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        oClienteSite.Timeout = 5000;
        CWSRegistrosPublicos[] arrRegistros;
        try
        {
            arrRegistros = oClienteSite.Registros504(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
        }
        catch (Exception ex)
        {
            arrRegistros = null;
        }

        //cadena con claves de contenedores
        string sCveContenedor = "";

        if (arrRegistros != null)
        {
            //Contenedores
            int iCContenedores = (from x in arrRegistros where !String.IsNullOrEmpty(x.CAMPO_3) select x.CAMPO_3).Distinct().Count();
            oPedimento.iCantidadContenedores = iCContenedores;
            //claves contenedores

            for (int i = 0; i < iCContenedores; i++)
            {
                sCveContenedor = sCveContenedor + arrRegistros[i].CAMPO_4 + ",";
            }

            sCveContenedor = sCveContenedor.TrimEnd(',');
            oPedimento.sCveContenedor = sCveContenedor;
        }
    }
    #endregion

    #region fn_ObtenerDatos505
    /// <summary>
    /// Obtener datos desde el global sai metodo 505
    /// </summary>
    /// <param name="lstPedimentos">lista de pedimentos</param>
    /// <param name="oClienteSite">el cliente del WS</param>
    public void fn_ObtenerDatos505(List<Pedimento> lstPedimentos, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        // Por cada pedimento en la lista
        foreach (Pedimento oPedimento in lstPedimentos)
        {
            CWSRegistrosPublicos[] arrRegistros;
            oClienteSite.Timeout = 5000;
            try
            {
                //Se obtienen los datos del registro
                arrRegistros = oClienteSite.Registros505(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
            }
            catch (Exception)
            {
                arrRegistros = null;
            }
            //Si se encontraron registros 
            if (arrRegistros != null)
            {
                //Icoterms
                oPedimento.sIcoterms = arrRegistros[0].CAMPO_5;

                // Numero de coves
                int iNCoves = (from x in arrRegistros where !String.IsNullOrEmpty(x.CAMPO_18) select x.CAMPO_18).Distinct().Count();
                oPedimento.iNumeroCoves = iNCoves;

                //Se recorre la lista de COVES
                oPedimento.sCoves = String.Join(",", (from x in arrRegistros where !String.IsNullOrEmpty(x.CAMPO_18) select x.CAMPO_18).Distinct());


                //Numero de facturas
                int iNFacturas = (from x in arrRegistros where !String.IsNullOrEmpty(x.CAMPO_4) select x.CAMPO_4).Distinct().Count();
                oPedimento.iCantidadFacturas = iNFacturas;

                if (iNFacturas > 5)
                {
                    oPedimento.sFacturasComerciales = "VARIAS";
                }
                else
                {
                    oPedimento.sFacturasComerciales = String.Join(" ,", (from x in arrRegistros
                                                                         where !String.IsNullOrEmpty(x.CAMPO_4)
                                                                         select x.CAMPO_4).Distinct());
                }
                oPedimento.sFacturas = String.Join("@", (from x in arrRegistros where !String.IsNullOrEmpty(x.CAMPO_4) 
                                                         select x.CAMPO_4+"|"+x.CAMPO_18+"|"+x.CAMPO_12+"|"+x.CAMPO_7
                                                         ).Distinct());
            }
        }
    }
    #endregion

    #region fn_ObtenerDatos505
    /// <summary>
    /// Obtener datos desde el global sai metodo 505
    /// </summary>
    /// <param name="oPedimento">pedimento</param>
    /// <param name="oClienteSite">el cliente del WS</param>
    public void fn_ObtenerDatos505(Pedimento oPedimento, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        oClienteSite.Timeout = 5000;
        CWSRegistrosPublicos[] arrRegistros;
        try
        {
            arrRegistros = oClienteSite.Registros505(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
        }
        catch (Exception)
        {
            arrRegistros = null;
        }

        //Si se encontraron registros 
        if (arrRegistros != null)
        {
            //Icoterms
            oPedimento.sIcoterms = arrRegistros[0].CAMPO_5;

            // Numero de coves
            int iNCoves = (from x in arrRegistros where !String.IsNullOrEmpty(x.CAMPO_18) select x.CAMPO_18).Distinct().Count();
            oPedimento.iNumeroCoves = iNCoves;

            //Se recorre la lista de COVES
            oPedimento.sCoves = String.Join(",", (from x in arrRegistros where !String.IsNullOrEmpty(x.CAMPO_18) select x.CAMPO_18).Distinct());

            //Numero de facturas
            int iNFacturas = (from x in arrRegistros where !String.IsNullOrEmpty(x.CAMPO_4) select x.CAMPO_4).Distinct().Count();
            oPedimento.iCantidadFacturas = iNFacturas;
            if (iNFacturas > 5)
            {
                oPedimento.sFacturasComerciales = "VARIAS";
            }
            else
            {
                oPedimento.sFacturasComerciales = String.Join(" ,", (from x in arrRegistros
                                                                     where !String.IsNullOrEmpty(x.CAMPO_4)
                                                                     select x.CAMPO_4).Distinct());
            }

            oPedimento.sFacturas = String.Join("@", (from x in arrRegistros
                                                     where !String.IsNullOrEmpty(x.CAMPO_4)
                                                     select x.CAMPO_4 + "|" + x.CAMPO_18 + "|" + x.CAMPO_12 + "|" + x.CAMPO_7
                                                 ).Distinct());
        }
    }
    #endregion

    #region fn_ObtenerDatos506
    /// <summary>
    /// Obtener datos desde el global sai metodo 506
    /// </summary>
    /// <param name="lstPedimentos">lista de pedimentos</param>
    /// <param name="oClienteSite">el cliente del WS</param>
    public void fn_ObtenerDatos506(List<Pedimento> lstPedimentos, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        // Por cada pedimento en la lista
        foreach (Pedimento oPedimento in lstPedimentos)
        {
            CWSRegistrosPublicos[] arrRegistros;
            oClienteSite.Timeout = 5000;
            try
            {
                // Verificar que fechas utilizar en este
                arrRegistros = oClienteSite.Registros506(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento, "", "");
            }
            catch (Exception)
            {
                arrRegistros = null;
            }
            //Si se encontraron registros 
            if (arrRegistros != null)
            {
                foreach (CWSRegistrosPublicos oRegistros in arrRegistros)
                {
                    //Fecha Entrada
                    if (oRegistros.CAMPO_3 == "1")
                    {
                        oPedimento.sFechaEntrada = oRegistros.CAMPO_4;
                    }
                    else if (oRegistros.CAMPO_3 == "5")
                    {
                        oPedimento.sFechaEntrada = oRegistros.CAMPO_4;
                    }

                    //fECHA DE PAGO
                    if (oRegistros.CAMPO_3 == "2")
                    {
                        oPedimento.dFechaPago = oRegistros.CAMPO_4;
                    }
                    else if (oRegistros.CAMPO_3 == "1")
                    {
                        oPedimento.dFechaETA = oRegistros.CAMPO_4;
                    }
                }
            }
        }
    }
    #endregion

    #region fn_ObtenerDatos506
    /// <summary>
    /// Obtener datos desde el global sai metodo 506
    /// </summary>
    /// <param name="oPedimento">Pedimento</param>
    /// <param name="oClienteSite">el cliente del WS</param>
    public void fn_ObtenerDatos506(Pedimento oPedimento, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        oClienteSite.Timeout = 5000;
        CWSRegistrosPublicos[] arrRegistros;
        try {
            // Verificar que fechas utilizar en este
            arrRegistros = oClienteSite.Registros506(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento, "", "");
        }
        catch (Exception)
        {
            arrRegistros = null;
        }

        //Si se encontraron registros 
        if (arrRegistros != null)
        {
            foreach (CWSRegistrosPublicos oRegistros in arrRegistros)
            {
                //Fecha Entrada
                if (oRegistros.CAMPO_3 == "1")
                {
                    oPedimento.sFechaEntrada = oRegistros.CAMPO_4;
                }
                else if (oRegistros.CAMPO_3 == "5")
                {
                    oPedimento.sFechaEntrada = oRegistros.CAMPO_4;
                }

                //fECHA DE PAGO
                if (oRegistros.CAMPO_3 == "2")
                {
                    oPedimento.dFechaPago = oRegistros.CAMPO_4;
                }
                else if (oRegistros.CAMPO_3 == "1")
                {
                    oPedimento.dFechaETA = oRegistros.CAMPO_4;
                }
            }
        }
    }
    #endregion

    #region fn_ObtenerDatos507
    /// <summary>
    /// Obtener datos desde el global sai metodo 507
    /// </summary>
    /// <param name="lstPedimentos">lista de pedimentos</param>
    /// <param name="oClienteSite">el cliente del WS</param>
    public void fn_ObtenerDatos507(List<Pedimento> lstPedimentos, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        // Por cada pedimento en la lista
        foreach (Pedimento oPedimento in lstPedimentos)
        {
            CWSRegistrosPublicos[] arrRegistros;
            oClienteSite.Timeout = 5000;
            try
            {
                arrRegistros = oClienteSite.Registros507(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
            }
            catch (Exception)
            {
                arrRegistros = null;
            }

            //Si se encontraron registros 
            if (arrRegistros != null)
            {                
                int iCanRegistros = arrRegistros.Count();
                int iCantidadRemesas = 0;
                int iTotalCantidadRemesas = 0;
                string sWhere = "";
                //se recorre arreglo con registros obtenidos
                for (int i = 0; i < iCanRegistros; i++)
                {
                    sWhere = arrRegistros[i].CAMPO_3;
                    //Se verifica que el campo 3 contenga las leras RC
                    if (sWhere == "RC")
                    {
                        //se obtiene el dato del registro donde contenga el RC
                        string sValor = arrRegistros[i].CAMPO_4;

                        //Se revisa si es solo un caracter o requiere realizar operacion
                        if (sValor.Length == 1)
                        {//una caracter
                         //variable
                            int j = 1;
                            //Se verifica si el caracter es numerico
                            bool result = int.TryParse(sValor, out j);
                            //Si el caracter es numerico se coloca 1 si no se agrega 0 para evitar errores
                            iTotalCantidadRemesas = result == true ? iTotalCantidadRemesas + 1 : iTotalCantidadRemesas + 0;
                        }
                        else
                        {//varios caracteres
                         //Se verifica si los caracteres son numericos
                            int k = 1;
                            bool result1 = int.TryParse(sValor, out k);
                            if (result1 == false)
                            {//si no son numericos los caracteres

                                //Se verifica si la cadena contiene el caracter - para realizar proceso
                                bool bCarcater = sValor.Contains("-");
                                if (bCarcater == true)
                                {//contiene caracter "-"
                                 //Se crea un arreglo para guardar valores que vienen en el campo
                                    string[] sCadenaV = sValor.Split('-');
                                    //Se calculan cantidades obtenidas
                                    iCantidadRemesas = int.Parse(sCadenaV[1]) > int.Parse(sCadenaV[0]) ? (int.Parse(sCadenaV[1]) - int.Parse(sCadenaV[0])) + 1 : (int.Parse(sCadenaV[0]) - int.Parse(sCadenaV[1])) + 1;
                                    //se suman al total de remesas
                                    iTotalCantidadRemesas = iTotalCantidadRemesas + iCantidadRemesas;
                                }
                                else
                                { //no contiene caracter y se iguala a cero para evitar errores
                                    iTotalCantidadRemesas = iTotalCantidadRemesas + 0;
                                }
                            }
                            else
                            {//si son numericos los caracteres
                             //se suman al total de remesas
                                iTotalCantidadRemesas = iTotalCantidadRemesas + 1;
                            }
                        }
                    }
                }
                oPedimento.iNumeroRemesas = iTotalCantidadRemesas;
            }
        }
    }
    #endregion

    #region fn_ObtenerDatos507
    /// <summary>
    /// Obtener datos desde el global sai metodo 507
    /// </summary>
    /// <param name="oPedimento">Pedimento</param>
    /// <param name="oClienteSite">el cliente del WS</param>
    public void fn_ObtenerDatos507(Pedimento oPedimento, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        oClienteSite.Timeout = 5000;
        CWSRegistrosPublicos[] arrRegistros;
        try {
            arrRegistros = oClienteSite.Registros507(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
        }
        catch (Exception)
        {
            arrRegistros = null;
        }
        
        //Si se encontraron registros 
        if (arrRegistros != null)
        {            
            int iCanRegistros = arrRegistros.Count();
            int iCantidadRemesas = 0;
            int iTotalCantidadRemesas = 0;
            string sWhere = "";
            //se recorre arreglo con registros obtenidos
            for (int i = 0; i < iCanRegistros; i++)
            {
                sWhere = arrRegistros[i].CAMPO_3;
                //Se verifica que el campo 3 contenga las leras RC
                if (sWhere == "RC")
                {
                    //se obtiene el dato del registro donde contenga el RC
                    string sValor = arrRegistros[i].CAMPO_4; 

                    //Se revisa si es solo un caracter o requiere realizar operacion
                    if (sValor.Length == 1)
                    {//una caracter
                        //variable
                        int j = 1;
                        //Se verifica si el caracter es numerico
                        bool result = int.TryParse(sValor, out j);
                        //Si el caracter es numerico se coloca 1 si no se agrega 0 para evitar errores
                        iTotalCantidadRemesas = result == true ? iTotalCantidadRemesas + 1 : iTotalCantidadRemesas + 0;
                    }
                    else
                    {//varios caracteres
                        //Se verifica si los caracteres son numericos
                        int k = 1;                        
                        bool result1 = int.TryParse(sValor, out k);
                        if (result1 == false)
                        {//si no son numericos los caracteres

                            //Se verifica si la cadena contiene el caracter - para realizar proceso
                            bool bCarcater = sValor.Contains("-");
                            if (bCarcater == true)
                            {//contiene caracter "-"
                             //Se crea un arreglo para guardar valores que vienen en el campo
                                string[] sCadenaV = sValor.Split('-');
                                //Se calculan cantidades obtenidas
                                iCantidadRemesas = int.Parse(sCadenaV[1]) > int.Parse(sCadenaV[0]) ? (int.Parse(sCadenaV[1]) - int.Parse(sCadenaV[0])) + 1 : (int.Parse(sCadenaV[0]) - int.Parse(sCadenaV[1])) + 1;
                                //se suman al total de remesas
                                iTotalCantidadRemesas = iTotalCantidadRemesas + iCantidadRemesas;
                            }
                            else
                            { //no contiene caracter y se iguala a cero para evitar errores
                                iTotalCantidadRemesas = iTotalCantidadRemesas + 0;
                            }
                        }
                        else
                        {//si son numericos los caracteres
                            //se suman al total de remesas
                            iTotalCantidadRemesas = iTotalCantidadRemesas + 1;
                        }
                    }
                }
            }
            oPedimento.iNumeroRemesas = iTotalCantidadRemesas;
        }
    }
    #endregion

    #region fn_ObtenerDatos510
    /// <summary>
    /// Obtener datos desde el global sai metodo 510
    /// </summary>
    /// <param name="lstPedimentos">lista de pedimentos</param>
    /// <param name="oClienteSite">el cliente del WS</param>
    public void fn_ObtenerDatos510(List<Pedimento> lstPedimentos, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        // Por cada pedimento en la lista
        foreach (Pedimento oPedimento in lstPedimentos)
        {
            // Se obtienen los datos de global site
            CWSRegistrosPublicos[] arrRegistros;
            oClienteSite.Timeout = 5000;
            try
            {
                arrRegistros = oClienteSite.Registros510(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
            }
            catch (Exception)
            {
                arrRegistros = null;
            }

            //Si existen registros
            if (arrRegistros != null)
            {
                //Se suman todos los valores del campo 5 y se agrega como impuestos pagados
                decimal dSuma = (from x in arrRegistros select decimal.Parse(String.IsNullOrEmpty(x.CAMPO_5) ? "0" : x.CAMPO_5)).Sum();
                oPedimento.dImpuestosPagados = dSuma;
            }
        }
    }
    #endregion

    #region fn_ObtenerDatos510
    /// <summary>
    /// Obtener datos desde el global sai metodo 510
    /// </summary>
    /// <param name="oPedimento">pedimento</param>
    /// <param name="oClienteSite">el cliente del WS</param>
    public void fn_ObtenerDatos510(Pedimento oPedimento, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        oClienteSite.Timeout = 5000;
        CWSRegistrosPublicos[] arrRegistros;
        try {
            // Se obtienen los datos de global site
            arrRegistros = oClienteSite.Registros510(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
        }
        catch (Exception)
        {
            arrRegistros = null;
        }
        //Si existen registros
        if (arrRegistros != null)
        {
            //Se suman todos los valores del campo 5 y se agrega como impuestos pagados
            decimal dSuma = (from x in arrRegistros select decimal.Parse(String.IsNullOrEmpty(x.CAMPO_5) ? "0" : x.CAMPO_5)).Sum();
            oPedimento.dImpuestosPagados = dSuma;
        }
    }
    #endregion

    #region ObtenerDatos511
    /// <summary>
    /// Obtener datos desde el global sai metodo 511
    /// </summary>
    /// <param name="lstPedimentos">lista de pedimentos</param>
    /// <param name="oClienteSite">el cliente del WS</param>
    public void ObtenerDatos511(List<Pedimento> lstPedimentos, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        // Por cada pedimento en la lista
        foreach (Pedimento oPedimento in lstPedimentos)
        {
            CWSRegistrosPublicos[] arrRegistros;
            try
            {
                arrRegistros = oClienteSite.Registros511(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
            }
            catch (Exception)
            {
                arrRegistros = null;
            }
            //Si se encontraron registros 
            if (arrRegistros != null)
            {
                //Se concatenan las observaciones usando un pipe como división entre ellas
                string sObservaciones = string.Join(" | ",(from x in arrRegistros select x.CAMPO_4));
                //Observaciones
                oPedimento.sObservaciones = sObservaciones;
            }
        }
    }
    #endregion

    #region fn_ObtenerDatos511
    /// <summary>
    /// Obtener datos desde el global sai metodo 511
    /// </summary>
    /// <param name="oPedimento">Pedimento</param>
    /// <param name="oClienteSite">el cliente del WS</param>
    public void fn_ObtenerDatos511(Pedimento oPedimento, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {

        oClienteSite.Timeout = 5000;
        CWSRegistrosPublicos[] arrRegistros;
        try {
            arrRegistros = oClienteSite.Registros511(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
        }
        catch (Exception)
        {
            arrRegistros = null;
        }

        //Si se encontraron registros 
        if (arrRegistros != null)
        {
            //Se concatenan las observaciones usando un pipe como división entre ellas
            string sObservaciones = string.Join(" | ", (from x in arrRegistros select x.CAMPO_4));
            //Observaciones
            oPedimento.sObservaciones = sObservaciones;
        }
    }
    #endregion


    #region fn_ObtenerDatos516
    /// <summary>
    /// Obtener datos de una lista de pedimentos
    /// </summary>
    /// <param name="lstPedimentos"></param>
    /// <param name="oClienteSite"></param>
    public void fn_ObtenerDatos516(List<Pedimento> lstPedimentos, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        foreach (Pedimento oPedimento in lstPedimentos)
        {
            oClienteSite.Timeout = 5000;
            CWSRegistrosPublicos[] arrRegistros;
            try
            {
                arrRegistros = oClienteSite.Registros516(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
            }
            catch (Exception ex)
            {
                arrRegistros = null;
            }

            if (arrRegistros != null)
            {
                //candados
                int iCCandado = (from x in arrRegistros where !String.IsNullOrEmpty(x.CAMPO_1) select x.CAMPO_1).Distinct().Count();
                oPedimento.iCantidadCandados = iCCandado;

            }
        }
    }


    /// <summary>
    /// Obtener datos de un solo Pedimento
    /// </summary>
    /// <param name="oPedimento"></param>
    /// <param name="oClienteSite"></param>
    public void fn_ObtenerDatos516(Pedimento oPedimento, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        oClienteSite.Timeout = 5000;
        CWSRegistrosPublicos[] arrRegistros;
        try
        {
            arrRegistros = oClienteSite.Registros516(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
        }
        catch (Exception ex)
        {
            arrRegistros = null;
        }

        if (arrRegistros != null)
        {
            //candados
            int iCCandado = (from x in arrRegistros where !String.IsNullOrEmpty(x.CAMPO_1) select x.CAMPO_1).Distinct().Count();
            oPedimento.iCantidadCandados = iCCandado;
        }
    }
    #endregion


    #region fn_ObtenerDatos551
    /// <summary>
    /// Obtener datos desde el global sai metodo 551
    /// </summary>
    /// <param name="lstPedimentos">lista de pedimentos</param>
    /// <param name="oClienteSite">el cliente del WS</param>
    public void fn_ObtenerDatos551(List<Pedimento> lstPedimentos, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        // Por cada pedimento en la lista
        foreach (Pedimento oPedimento in lstPedimentos)
        {
            CWSRegistrosPublicos[] arrRegistros;
            try
            {
                arrRegistros = oClienteSite.Registros551(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
            }
            catch (Exception)
            {
                arrRegistros = null;
            }
            //Si se encontraron registros 
            if (arrRegistros != null)
            {
                // Fracciones arancelarias
                oPedimento.iNumeroFraccion =
                    (from x in arrRegistros select int.Parse(String.IsNullOrEmpty(x.CAMPO_3) ? "0" : x.CAMPO_3, CultureInfo.InvariantCulture)).Distinct().Count();
                // Numeros de partid
                oPedimento.iNumeroPartida =
                    (from x in arrRegistros select int.Parse(String.IsNullOrEmpty(x.CAMPO_4) ? "0" : x.CAMPO_4, CultureInfo.InvariantCulture)).Distinct().Count();
                // Valor comercial
                oPedimento.dValorComercial =
                    (from x in arrRegistros select decimal.Parse(String.IsNullOrEmpty(x.CAMPO_9) ? "0" : x.CAMPO_9, CultureInfo.InvariantCulture)).Sum();
                //Descripcion de la mercancia
                oPedimento.sDescripcionMercancia = string.Join(" | ", (from x in arrRegistros
                                                                       where !String.IsNullOrEmpty(x.CAMPO_6) 
                                                                       select x.CAMPO_6)); 
                //Modelo de la mercancia
                oPedimento.sClaseMercancia = string.Join(" | ", (from x in arrRegistros
                                                                 where !String.IsNullOrEmpty(x.CAMPO_20)
                                                                 select x.CAMPO_20)); 
                //Marca mercancia
                oPedimento.sMarcaMercancia = string.Join(" | ", (from x in arrRegistros
                                                                 where !String.IsNullOrEmpty(x.CAMPO_19)
                                                                 select x.CAMPO_19)); 
            }
        }
    }
    #endregion

    #region fn_ObtenerDatos551
    /// <summary>
    /// Obtener datos desde el global sai metodo 551
    /// </summary>
    /// <param name="oPedimento">Pedimento</param>
    /// <param name="oClienteSite">el cliente del WS</param>
    public void fn_ObtenerDatos551(Pedimento oPedimento, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        oClienteSite.Timeout = 5000;
        CWSRegistrosPublicos[] arrRegistros;
        try
        {
            arrRegistros = oClienteSite.Registros551(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
        }
        catch (Exception)
        {
            arrRegistros = null;
        }

        //Si se encontraron registros 
        if (arrRegistros != null)
        {
            // Fracciones arancelarias
            oPedimento.iNumeroFraccion =
                (from x in arrRegistros select int.Parse(String.IsNullOrEmpty(x.CAMPO_3) ? "0" : x.CAMPO_3, CultureInfo.InvariantCulture)).Distinct().Count();
            // Numeros de partid
            oPedimento.iNumeroPartida =
                (from x in arrRegistros select int.Parse(String.IsNullOrEmpty(x.CAMPO_4) ? "0" : x.CAMPO_4, CultureInfo.InvariantCulture)).Distinct().Count();
            // Valor comercial
            oPedimento.dValorComercial =
                (from x in arrRegistros select decimal.Parse(String.IsNullOrEmpty(x.CAMPO_9) ? "0" : x.CAMPO_9, CultureInfo.InvariantCulture)).Sum();
            //Descripcion de la mercancia
            oPedimento.sDescripcionMercancia = string.Join(" | ", (from x in arrRegistros
                                                                    where !String.IsNullOrEmpty(x.CAMPO_6)
                                                                    select x.CAMPO_6));
            //Modelo de la mercancia
            oPedimento.sClaseMercancia = string.Join(" | ", (from x in arrRegistros
                                                                where !String.IsNullOrEmpty(x.CAMPO_20)
                                                                select x.CAMPO_20));
            //Marca mercancia
            oPedimento.sMarcaMercancia = string.Join(" | ", (from x in arrRegistros
                                                                where !String.IsNullOrEmpty(x.CAMPO_19)
                                                                select x.CAMPO_19));

        }
    }
    #endregion


    #region fn_ObtenerDatos552
    /// <summary>
    /// Obtener datos de una lista de pedimentos
    /// </summary>
    /// <param name="lstPedimentos"></param>
    /// <param name="oClienteSite"></param>
    public void fn_ObtenerDatos552(List<Pedimento> lstPedimentos, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        foreach (Pedimento oPedimento in lstPedimentos)
        {
            oClienteSite.Timeout = 5000;
            CWSRegistrosPublicos[] arrRegistros;
            try
            {
                arrRegistros = oClienteSite.Registros552(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
            }
            catch (Exception ex)
            {
                arrRegistros = null;
            }

            if (arrRegistros != null)
            {
                int iAutos = (from x in arrRegistros where !String.IsNullOrEmpty(x.CAMPO_4) select x.CAMPO_4).Distinct().Count();
                oPedimento.iCantidadAutos = iAutos;
            }
        }
    }


    /// <summary>
    /// Obtener datos de un solo Pedimento
    /// </summary>
    /// <param name="oPedimento"></param>
    /// <param name="oClienteSite"></param>
    public void fn_ObtenerDatos552(Pedimento oPedimento, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        oClienteSite.Timeout = 5000;
        CWSRegistrosPublicos[] arrRegistros;
        try
        {
            arrRegistros = oClienteSite.Registros552(sUsuario, sPassword, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
        }
        catch (Exception ex)
        {
            arrRegistros = null;
        }

        if (arrRegistros != null)
        {
            int iAutos = (from x in arrRegistros where !String.IsNullOrEmpty(x.CAMPO_4)  select x.CAMPO_4).Distinct().Count();
            oPedimento.iCantidadAutos = iAutos;
        }
    }
    #endregion


    #region fn_ObtenerDatosDetalleVarios
    /// <summary>
    /// Obtener datos desde el global sai metodo detalles
    /// </summary>
    /// <param name="lstPedimentos">lista de pedimentos</param>
    /// <param name="oClienteSite">el cliente del WS</param>
    public void fn_ObtenerDatosDetalle(List<Pedimento> lstPedimentos, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        //Se ingrsan las credenciales especificas para este metodo
        string sUsuarioB = "GSW.Queretaro";
        string sPasswordB = "31@10X2s";

        // Por cada pedimento en la lista
        foreach (Pedimento oPedimento in lstPedimentos)
        {
            CWSRegistrosPublicosDetalleFactura[] arrRegistros;
            try
            {
                arrRegistros = oClienteSite.RegistrosDetalleFactura(sUsuarioB, sPasswordB, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
            }
            catch (Exception)
            {
                arrRegistros = null;
            }
           
            //Si se encontraron registros 
            if (arrRegistros != null)
            {
                //Obtenemos el número de elementos
                int iNItems = arrRegistros.Count();
                oPedimento.iNumeroITEMFacturas = iNItems;

                //Se obtiene la cantidad de numeros de partes
                int iCantidad =
                    (from x in arrRegistros
                     where !String.IsNullOrEmpty(x.NumeroParte)
                     select x.NumeroParte).Distinct().Count();
                oPedimento.iNumeroPartes = iCantidad;
            }
        }
    }
    #endregion

    #region fn_ObtenerDatosDetalle
    /// <summary>
    /// Obtener datos desde el global sai metodo detalles
    /// </summary>
    /// <param name="oPedimento">Pedimento</param>
    /// <param name="oClienteSite">el cliente del WS</param>
    public void fn_ObtenerDatosDetalle(Pedimento oPedimento, GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite)
    {
        //Se ingrsan las credenciales especificas para este metodo
        string sUsuarioB = "GSW.Queretaro";
        string sPasswordB = "31@10X2s";

        oClienteSite.Timeout = 5000;
        CWSRegistrosPublicosDetalleFactura[] arrRegistros;
        try {
            arrRegistros = oClienteSite.RegistrosDetalleFactura(sUsuarioB, sPasswordB, oPedimento.sPatente, oPedimento.sAduana, oPedimento.sPedimento);
        }
        catch (Exception)
        {
            arrRegistros = null;
        }
        
        //Si se encontraron registros 
        if (arrRegistros != null)
        {
            //Obtenemos el número de elementos
            int iNItems = arrRegistros.Count();
            oPedimento.iNumeroITEMFacturas = iNItems;

            //Se obtiene la cantidad de numeros de partes
            int iCantidad =
                (from x in arrRegistros
                    where !String.IsNullOrEmpty(x.NumeroParte)
                    select x.NumeroParte).Distinct().Count();
            oPedimento.iNumeroPartes = iCantidad;
        }
    }

    #endregion

    #region Obtener Datatable

    /// <summary>
    /// Convierte una lista de pedimentos en un datatable
    /// </summary>
    /// <param name="lstPedimentos">lista de objetos pedimento</param>
    /// <returns></returns>
    public DataTable fn_ObtenerDatatable(List<Pedimento> lstPedimentos)
    {
        //Declarando el datatable
        DataTable dtbResultado = new DataTable();
        
        //Definir columnas del datatable de los encontrados
        dtbResultado.Columns.AddRange(new DataColumn[]{
            new DataColumn("iIdPedimento",           Type.GetType("System.Int32")),
            new DataColumn("iIdReferencia",          Type.GetType("System.Int32")),
            new DataColumn("sAduana",                Type.GetType("System.String")),
            new DataColumn("sPatente",               Type.GetType("System.String")),
            new DataColumn("sPedimento",             Type.GetType("System.String")),
            new DataColumn("sClaveDocumento",        Type.GetType("System.String")),
            new DataColumn("fTipoCambio",            Type.GetType("System.Decimal")),
            new DataColumn("dFechaPago",             Type.GetType("System.String")),
            new DataColumn("fValorAduana",           Type.GetType("System.Decimal")),
            new DataColumn("fValorComercial",        Type.GetType("System.Decimal")),
            new DataColumn("fImpuestosPagados",      Type.GetType("System.Decimal")),
            new DataColumn("fImpuestosAfianzados",   Type.GetType("System.Decimal")),
            new DataColumn("fPartidaPresupuestal",   Type.GetType("System.Decimal")),
            new DataColumn("fGastosDirectosCliente", Type.GetType("System.Decimal")),
            new DataColumn("iCantidadFacturas",      Type.GetType("System.Int32")),
            new DataColumn("iNumeroFraccion",        Type.GetType("System.Int32")),
            new DataColumn("iNumeroPartida",         Type.GetType("System.Int32")),
            new DataColumn("iNumeroRemesas",         Type.GetType("System.Int32")),
            new DataColumn("iNumeroITEMFacturas",    Type.GetType("System.Int32")),
            new DataColumn("iNumeroCoves",           Type.GetType("System.Int32")),
            new DataColumn("iNumeroPartes",          Type.GetType("System.Int32")),
            new DataColumn("iBulto",                 Type.GetType("System.Int64")),
            new DataColumn("fPesoBruto",             Type.GetType("System.Decimal")),
            new DataColumn("fPesoNeto",              Type.GetType("System.Decimal")),
            new DataColumn("sVolumen",               Type.GetType("System.String")),
            new DataColumn("sDescripcionMercancia",  Type.GetType("System.String")),
            new DataColumn("sClaseMercancia",        Type.GetType("System.String")),
            new DataColumn("sMarcaMercancia",        Type.GetType("System.String")),
            new DataColumn("sObservaciones",         Type.GetType("System.String")),
            new DataColumn("dFechaETA",              Type.GetType("System.String")),
            new DataColumn("sContenedor",            Type.GetType("System.String")),
            new DataColumn("sTipoContenedor",        Type.GetType("System.String")),
            new DataColumn("sInstancia",             Type.GetType("System.String")),
            new DataColumn("sFacturas",              Type.GetType("System.String")),
            new DataColumn("dFechaEntrada",          Type.GetType("System.String")), 
            new DataColumn("sIconterms",             Type.GetType("System.String")), 
            new DataColumn("sFacturadoA",            Type.GetType("System.String")), 
            new DataColumn("sPlanta",                Type.GetType("System.String")), 
            new DataColumn("sClase",                 Type.GetType("System.String")), 
            new DataColumn("sDescripcion",           Type.GetType("System.String")), 
            new DataColumn("sCodigoPlanta",          Type.GetType("System.String")),
            new DataColumn("iCantidadGuiaHouse",          Type.GetType("System.String")),
            new DataColumn("iCantidadGuiaMaster",          Type.GetType("System.String")),
            new DataColumn("iCantidadContenedores",          Type.GetType("System.String")),
        });
        //Se agrega un row por cada pedimento
        foreach (Pedimento oPedimento in lstPedimentos)
        {
            // Se revisa si fue consultado
            if (oPedimento.bConsultado)
            {
                //Se crea el row
                DataRow oRow = dtbResultado.NewRow();

                //Se asignan los valores
                oRow["iIdPedimento"] = oPedimento.iIdPedimento;
                oRow["iIdReferencia"] = oPedimento.iIdReferencia;
                oRow["sAduana"] = oPedimento.sAduana;
                oRow["sPatente"] = oPedimento.sPatente;
                oRow["sPedimento"] = oPedimento.sPedimento;
                oRow["sClaveDocumento"] = oPedimento.sClaveDocumento;
                oRow["fTipoCambio"] = oPedimento.dTipoCambio;
                oRow["dFechaPago"] = String.IsNullOrEmpty(oPedimento.dFechaPago) ? DBNull.Value.ToString() : DateTime.ParseExact(oPedimento.dFechaPago, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("yyyy-MM-dd HH:mm:ss.fff");
                oRow["fValorAduana"] = oPedimento.dValorAduana;
                oRow["fValorComercial"] = oPedimento.dValorComercial;
                oRow["fImpuestosPagados"] = oPedimento.dImpuestosPagados;
                oRow["fImpuestosAfianzados"] = oPedimento.dImpuestosAfianzados;
                oRow["fPartidaPresupuestal"] = oPedimento.dPartidaPresupuestal;
                oRow["fGastosDirectosCliente"] = oPedimento.dGastosDirectosCliente;
                oRow["iCantidadFacturas"] = oPedimento.iCantidadFacturas;
                oRow["iNumeroFraccion"] = oPedimento.iNumeroFraccion;
                oRow["iNumeroPartida"] = oPedimento.iNumeroPartida;
                oRow["iNumeroRemesas"] = oPedimento.iNumeroRemesas;
                oRow["iNumeroITEMFacturas"] = oPedimento.iNumeroITEMFacturas;
                oRow["iNumeroCoves"] = oPedimento.iNumeroCoves;
                oRow["iNumeroPartes"] = oPedimento.iNumeroPartes;
                oRow["iBulto"] = oPedimento.iBulto;
                oRow["fPesoBruto"] = oPedimento.dPesoBruto;
                oRow["fPesoNeto"] = oPedimento.dPesoNeto;
                oRow["sVolumen"] = oPedimento.sVolumen != null ? (oPedimento.sVolumen.Length > 49 ? oPedimento.sVolumen.Substring(0, 48) : oPedimento.sVolumen) : "";
                oRow["sDescripcionMercancia"] = oPedimento.sDescripcionMercancia != null ? (oPedimento.sDescripcionMercancia.Length > 252 ? oPedimento.sDescripcionMercancia.Substring(0, 252) : oPedimento.sDescripcionMercancia) : "";
                oRow["sClaseMercancia"] = oPedimento.sClaseMercancia != null ? (oPedimento.sClaseMercancia.Length > 252 ? oPedimento.sClaseMercancia.Substring(0, 252) : oPedimento.sClaseMercancia) : "";
                oRow["sMarcaMercancia"] = oPedimento.sMarcaMercancia != null ? (oPedimento.sMarcaMercancia.Length > 252 ? oPedimento.sMarcaMercancia.Substring(0, 252) : oPedimento.sMarcaMercancia) : "";
                oRow["sObservaciones"] = oPedimento.sObservaciones != null ? (oPedimento.sObservaciones.Length > 252 ? oPedimento.sObservaciones.Substring(0, 252) : oPedimento.sObservaciones) : "";
                oRow["dFechaETA"] = String.IsNullOrEmpty(oPedimento.dFechaETA) ? DBNull.Value.ToString() : DateTime.ParseExact(oPedimento.dFechaETA, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("yyyy-MM-dd HH:mm:ss.fff");
                oRow["sContenedor"] = oPedimento.sContenedor != null ? oPedimento.sContenedor : "";
                oRow["sTipoContenedor"] = oPedimento.sTipoContenedor != null ? oPedimento.sTipoContenedor : "";
                oRow["sInstancia"] = oPedimento.sInstancia;
                oRow["sFacturas"] = oPedimento.sFacturasComerciales;
                oRow["dFechaEntrada"] = String.IsNullOrEmpty(oPedimento.sFechaEntrada) ? DBNull.Value.ToString() : DateTime.ParseExact(oPedimento.sFechaEntrada, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("yyyy-MM-dd HH:mm:ss.fff");
                oRow["sIconterms"] = oPedimento.sIcoterms; 
                oRow["sFacturadoA"] = oPedimento.sFacturadoA; 
                oRow["sPlanta"] = oPedimento.sPlanta; 
                oRow["sClase"] = oPedimento.sClase; 
                oRow["sDescripcion"] = oPedimento.sDescripcion; 
                oRow["sCodigoPlanta"] = oPedimento.sCodigoPlanta;
                oRow["iCantidadGuiaHouse"] = oPedimento.iCantidadGuiaHouse;
                oRow["iCantidadGuiaMaster"] = oPedimento.iCantidadGuiaMaster;
                oRow["iCantidadContenedores"] = oPedimento.iCantidadContenedores;

                dtbResultado.Rows.Add(oRow);
            }
            else
            {
                this.lstPedimentosNoEncontrados.Add(oPedimento);
            }
        }

        
        return dtbResultado;
    }

    #endregion

    #region fn_ObtenerEstatusPedimento
    public void fn_ObtenerEstatusPedimento(Pedimento objPedimento)
    {
        // Instanciar conexion
        Conexion objConexion = new Conexion();
        // Query para obtener el estatus
        string sQuery = "SELECT " +
                        "    CASE WHEN idEstatus = (SELECT " +
                        "                                idEstatus " +
                        "                            FROM " +
                        "                                cEstatus " +
                        "                            WHERE " +
                        "                                nomEstatus = 'Consultado') THEN " +
                        "    '0' " +
                        "    ELSE " +
                        "    '1' " +
                        "    END " +
                        "FROM " +
                        "    tPedimento " +
                        "WHERE " +
                        "    idSubReferencia = " + objPedimento.iIdSubReferencia;
        // Ejecutar consulta
        string[] lstResultado = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        // Se verifica el resultado
        if (lstResultado[1] != "")
        {
            // Se verifica el resultado
            if(lstResultado[1] == "1")
            {
                // Si el resultado es 1 se debe de consultar
                objPedimento.iResultado = 1;
            } else
            {
                // Si no es porque ya ha sido consultado
                objPedimento.iResultado = 0;
            }
        }
        else
        {
            // Se pone como si no hubiera informacion
            objPedimento.iResultado = 0; 
        }
    }
    #endregion

    #region fn_ValidarInfoPedimento
    /// <summary>
    /// metodo para verificar pago de pedimento
    /// </summary>
    /// <param name="sRefAdministrativa"></param>
    /// <param name="sRefOperativa"></param>
    /// <returns></returns>
    public bool fn_ValidarInfoPedimento(string sRefAdministrativa, string sRefOperativa)
    {
        // variable para obtener el estatus y referencia
        int iEstatus = 0;
        int iReferencia = 0;
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //sQuery para realizar consulta
        //string sQuery = "select idEstatus from tPedimento WHERE pedimento = " +
        //                    "(select pedimento from tSubReferencia WHERE refAdministrativa = '" + sRefAdministrativa + "' " +
        //                        "AND refOperativa = '" + sRefOperativa + "')";
        string sQuery = @"SELECT CASE WHEN ISNULL(tlog.idEstatus,0)!=0 
	                        THEN 
		                        CASE WHEN tlog.idEstatus=2 THEN 5 ELSE TP.idEstatus END 
                        ELSE tp.idEstatus END
                        FROM tPedimento tp
                        INNER JOIN tSubReferencia ts on (ts.idAduana=tp.idAduana AND ts.idPatente=tp.idPatente AND ts.pedimento=tp.pedimento)
                        LEFT JOIN tLogConsultaDetallePedimento tlog on tlog.idPedimento=tp.idPedimento
                        WHERE ts.refAdministrativa='"+sRefAdministrativa+"' AND ts.refOperativa='"+sRefOperativa+"'";

        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

        if (sRes[1] != "")
        {
            //Se retorna el sResultado 
            iEstatus = int.Parse(sRes[1]);
            if (iEstatus == 5) // checa si el estatus si ya fue consultado el pedimento
            {
                // indica que existe info en tPedimento
                return true;
            }
            else
            {
                sQuery = "select idSubReferencia from tSubReferencia WHERE refAdministrativa = '" + sRefAdministrativa + "' " +
                                   "AND refOperativa = '" + sRefOperativa + "'";
                sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                //Se retorna el sResultado 
                iReferencia = int.Parse(sRes[1]);
                // checa si existe informacion en SAAI
                bool bExiste = fn_ExisteInformacionEnSAAI(iReferencia);
                if (bExiste == true)
                {
                    // inserta informacion en tPedimento
                    fn_ActualizarPedimentosDesdeGlobalSAAI(iReferencia);
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        else {
            return false;
        }
    }
    #endregion

    #region fn_ExisteInformacionEnSAAIVarias
    public bool fn_ExisteInformacionEnSAAIVarias(int iIdSubReferencia)
    {
        // Instanciar clase de conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la lista de subreferencias
        string sQuery = "SELECT " +
	                    "    idSubReferencia " +
                        "FROM " +
	                    "    tFolioTransitorioSubReferencia " +
                        "WHERE " +
	                    "    idFolioTransitorio  =   (SELECT idFolioTransitorio  " +
                        "	                         FROM tFolioTransitorioSubReferencia " +
						"	                         WHERE idSubReferencia = " + iIdSubReferencia + ")";
        // Recupera lista
        List<string> lstSubreferencia = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
        // Eliminar el primer elemento de la lista
        lstSubreferencia.RemoveAt(0);
        // Iterar lista buscando información
        foreach (string sItem in lstSubreferencia)
        {
            if (!fn_ExisteInformacionEnSAAI(int.Parse(sItem)))
                return false;
        }
        return true;
    }
    #endregion

    #region fn_ActualizarPedimentosDesdeGlobalSAAIVarias
    /// <summary>
    /// Método para actualizar la informacion de los pedimentos
    /// </summary>
    /// <param name="iIdSubReferencia"></param>
    public void fn_ActualizarPedimentosDesdeGlobalSAAIVarias(int iIdSubReferencia)
    {
        // Instanciar clase de conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la lista de subreferencias
        string sQuery = "SELECT " +
                        "    idSubReferencia " +
                        "FROM " +
                        "    tFolioTransitorioSubReferencia " +
                        "WHERE " +
                        "    idFolioTransitorio  =   (SELECT idFolioTransitorio  " +
                        "	                         FROM tFolioTransitorioSubReferencia " +
                        "	                         WHERE idSubReferencia = " + iIdSubReferencia + ")";
        // Recupera lista
        List<string> lstSubreferencia = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
        // Quitar primer elemento de la lsita
        lstSubreferencia.RemoveAt(0);
        // Iterar lista buscando información
        foreach (string sItem in lstSubreferencia)
        {
            fn_ActualizarPedimentosDesdeGlobalSAAI(int.Parse(sItem));
        }
    }
    #endregion

    #region fn_ValidarPedimentosFolio
    /// <summary>
    /// Metodo para validar la informcion del folio del pedimento
    /// </summary>
    /// <param name="objPedimento"></param>
    public void fn_ValidarPedimentosFolio(Pedimento objPedimento)
    {
        // Instanciar clase de conexion
        Conexion objConexion = new Conexion();
        // Query para obtener el numero de pedimentos sin consultar
        string sQuery = "SELECT " +
                        "    COUNT(*) " +
                        "FROM " +
                        "    tPedimento tp " +
                        "WHERE " +
                        "    tp.idSubReferencia IN ( " +
                        "        SELECT " +
                        "            tftsr.idSubReferencia " +
                        "        FROM " +
                        "            tFolioTransitorioSubReferencia tftsr " +
                        "        WHERE " +
                        "            tftsr.idFolioTransitorio = " + objPedimento.iIdFolioTransitorio + " " +
                        "    ) AND idEstatus != ( " +
                        "        SELECT " +
                        "            ce.idEstatus " +
                        "        FROM " +
                        "            cEstatus ce " +
                        "        WHERE " +
                        "            ce.nomEstatus = 'Consultado' " +
                        "    )";
        // Recupera registro
        string[] arrResultado = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        // Validar consulta
        if(arrResultado[0] == "1")
        {
            // Verifica si hay pedimentos sin consultar
            if(int.Parse(arrResultado[1]) > 0)
            {
                objPedimento.iResultado = 2;
            } else
            {
                objPedimento.iResultado = 1;
            }
        } else
        {
            objPedimento.iResultado = 0;
            objPedimento.sMensaje = "Hubo un problema al consultar los pedimentos en la base de datos";   
        }
    }
    #endregion

    #region fn_ConsultarPedimentosFolio
    /// <summary>
    /// Metodo para consultar el folio del pedimento
    /// </summary>
    /// <param name="objPedimento"></param>
    public void fn_ConsultarPedimentosFolio(Pedimento objPedimento)
    {
        // Instanciar clase de conexion
        Conexion objConexion = new Conexion();
        // Query para obtener los folios
        string sQuery = "SELECT " +
                        "    tftsr.idSubReferencia " +
                        "FROM " +
                        "    tFolioTransitorioSubReferencia tftsr " +
                        "WHERE  " +
                        "    tftsr.idFolioTransitorio = " + objPedimento.iIdFolioTransitorio;
        // Realizar la consulta
        List<string> lstPedimentos = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
        // Verifica el resultado de la consulta
        if(lstPedimentos[0] == "1")
        {
            // Realizar consulta
            for(int i = 1; i < lstPedimentos.Count; i++)
            {
                // Consulta el pedimento
                objPedimento.fn_ActualizarPedimentosDesdeGlobalSAAI(int.Parse(lstPedimentos[i]));
                // Si no se consulto se regresa el error
                if(!objPedimento.bConsultado)
                {
                    objPedimento.iResultado = 2;
                    return;
                }
            }
            objPedimento.iResultado = 1;
        }
    }
    #endregion

    #region Obtener Datatable
    /// <summary>
    /// Convierte una lista de pedimentos en un datatable de los pedimentos no encontrados
    /// </summary>
    /// <param name="lstPedimentos">lista de objetos pedimento</param>
    /// <returns></returns>
    public DataTable fn_ObtenerDatatableNoEncontrados(List<Pedimento> lstPedimentos)
    {
        //Declarando el datatable
        DataTable dtbNoEncontrado = new DataTable();

        //Definir columnas del datatable de los encontrados
        dtbNoEncontrado.Columns.AddRange(new DataColumn[]{
            new DataColumn("iIdPedimento",           Type.GetType("System.Int32")),
        });

        //Se agrega un row por cada pedimento
        foreach (Pedimento oPedimento in lstPedimentos)
        {
            //Se crea el row
            DataRow oRow = dtbNoEncontrado.NewRow();

            //Se asignan los valores
            oRow["iIdPedimento"] = oPedimento.iIdPedimento;

            dtbNoEncontrado.Rows.Add(oRow);
        }
        return dtbNoEncontrado;
    }

    #endregion

    #region Obtener DatatableVarias

    /// <summary>
    /// Convierte una lista de pedimentos en 3 datatables distintos
    /// </summary>
    /// <param name="lstPedimentos">lista de objetos pedimento</param>
    /// <returns></returns>
    public Tuple<DataTable, DataTable, DataTable> fn_ObtenerDatatableVarias(List<Pedimento> lstPedimentos)
    {
        //Declarando el datatable
        DataTable dtbResultado = new DataTable();
        DataTable dtbCoves = new DataTable();
        DataTable dtbFacturas = new DataTable();

        //2302002222
        //Definir columnas del datatable de los encontrados
        dtbResultado.Columns.AddRange(new DataColumn[]{
            new DataColumn("iIdPedimento",           Type.GetType("System.Int32")),
            new DataColumn("iIdReferencia",          Type.GetType("System.Int32")),
            new DataColumn("sAduana",                Type.GetType("System.String")),
            new DataColumn("sPatente",               Type.GetType("System.String")),
            new DataColumn("sPedimento",             Type.GetType("System.String")),
            new DataColumn("sClaveDocumento",        Type.GetType("System.String")),
            new DataColumn("fTipoCambio",            Type.GetType("System.Decimal")),
            new DataColumn("dFechaPago",             Type.GetType("System.String")),
            new DataColumn("fValorAduana",           Type.GetType("System.Decimal")),
            new DataColumn("fValorComercial",        Type.GetType("System.Decimal")),
            new DataColumn("fImpuestosPagados",      Type.GetType("System.Decimal")),
            new DataColumn("fImpuestosAfianzados",   Type.GetType("System.Decimal")),
            new DataColumn("fPartidaPresupuestal",   Type.GetType("System.Decimal")),
            new DataColumn("fGastosDirectosCliente", Type.GetType("System.Decimal")),
            new DataColumn("iCantidadFacturas",      Type.GetType("System.Int32")),
            new DataColumn("iNumeroFraccion",        Type.GetType("System.Int32")),
            new DataColumn("iNumeroPartida",         Type.GetType("System.Int32")),
            new DataColumn("iNumeroRemesas",         Type.GetType("System.Int32")),
            new DataColumn("iNumeroITEMFacturas",    Type.GetType("System.Int32")),
            new DataColumn("iNumeroCoves",           Type.GetType("System.Int32")),
            new DataColumn("iNumeroPartes",          Type.GetType("System.Int32")),
            new DataColumn("iBulto",                 Type.GetType("System.Int64")),
            new DataColumn("fPesoBruto",             Type.GetType("System.Decimal")),
            new DataColumn("fPesoNeto",              Type.GetType("System.Decimal")),
            new DataColumn("sVolumen",               Type.GetType("System.String")),
            new DataColumn("sDescripcionMercancia",  Type.GetType("System.String")),
            new DataColumn("sClaseMercancia",        Type.GetType("System.String")),
            new DataColumn("sMarcaMercancia",        Type.GetType("System.String")),
            new DataColumn("sObservaciones",         Type.GetType("System.String")),
            new DataColumn("dFechaETA",              Type.GetType("System.String")),
            new DataColumn("sContenedor",            Type.GetType("System.String")),
            new DataColumn("sTipoContenedor",        Type.GetType("System.String")),
            new DataColumn("sInstancia",             Type.GetType("System.String")),
            new DataColumn("sFacturas",              Type.GetType("System.String")),
            new DataColumn("dFechaEntrada",          Type.GetType("System.String")), 
            new DataColumn("sIconterms",             Type.GetType("System.String")), 
            new DataColumn("sFacturadoA",            Type.GetType("System.String")), 
            new DataColumn("sPlanta",            Type.GetType("System.String")), 
            new DataColumn("sClase",            Type.GetType("System.String")), 
            new DataColumn("sDescripcion",            Type.GetType("System.String")), 
            new DataColumn("sCodigoPlanta",            Type.GetType("System.String")), 
        });

        //Definir columnas del datatable de los coves
        dtbCoves.Columns.AddRange(new DataColumn[]{
            new DataColumn("iIdPedimento",           Type.GetType("System.Int32")),
            new DataColumn("sCove",                  Type.GetType("System.String"))
        });
        //Definir columnas del datatable de los coves
        dtbFacturas.Columns.AddRange(new DataColumn[]{
            new DataColumn("iIdPedimento",           Type.GetType("System.Int32")),
            new DataColumn("sFactura",               Type.GetType("System.String")),
            new DataColumn("sCove",                  Type.GetType("System.String")),
            new DataColumn("sNomProveedor",          Type.GetType("System.String")),
            new DataColumn("dTotalFactura",          Type.GetType("System.Decimal"))
        });
        //Se agrega un row por cada pedimento
        foreach (Pedimento oPedimento in lstPedimentos)
        {
            // Se revisa si fue consultado
            if (oPedimento.bConsultado)
            {
                //Se crea el row
                DataRow oRow = dtbResultado.NewRow();

                //Se asignan los valores
                oRow["iIdPedimento"] = oPedimento.iIdPedimento;
                oRow["iIdReferencia"] = oPedimento.iIdReferencia;
                oRow["sAduana"] = oPedimento.sAduana;
                oRow["sPatente"] = oPedimento.sPatente;
                oRow["sPedimento"] = oPedimento.sPedimento;
                oRow["sClaveDocumento"] = oPedimento.sClaveDocumento;
                oRow["fTipoCambio"] = oPedimento.dTipoCambio;
                oRow["dFechaPago"] = String.IsNullOrEmpty(oPedimento.dFechaPago) ? DBNull.Value.ToString() : DateTime.ParseExact(oPedimento.dFechaPago, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("yyyy-MM-dd HH:mm:ss.fff");
                oRow["fValorAduana"] = oPedimento.dValorAduana;
                oRow["fValorComercial"] = oPedimento.dValorComercial;
                oRow["fImpuestosPagados"] = oPedimento.dImpuestosPagados;
                oRow["fImpuestosAfianzados"] = oPedimento.dImpuestosAfianzados;
                oRow["fPartidaPresupuestal"] = oPedimento.dPartidaPresupuestal;
                oRow["fGastosDirectosCliente"] = oPedimento.dGastosDirectosCliente;
                oRow["iCantidadFacturas"] = oPedimento.iCantidadFacturas;
                oRow["iNumeroFraccion"] = oPedimento.iNumeroFraccion;
                oRow["iNumeroPartida"] = oPedimento.iNumeroPartida;
                oRow["iNumeroRemesas"] = oPedimento.iNumeroRemesas;
                oRow["iNumeroITEMFacturas"] = oPedimento.iNumeroITEMFacturas;
                oRow["iNumeroCoves"] = oPedimento.iNumeroCoves;
                oRow["iNumeroPartes"] = oPedimento.iNumeroPartes;
                oRow["iBulto"] = oPedimento.iBulto;
                oRow["fPesoBruto"] = oPedimento.dPesoBruto;
                oRow["fPesoNeto"] = oPedimento.dPesoNeto;
                oRow["sVolumen"] = oPedimento.sVolumen!=null? (oPedimento.sVolumen.Length>49 ? oPedimento.sVolumen.Substring(0,48):oPedimento.sVolumen):"";
                oRow["sDescripcionMercancia"] = oPedimento.sDescripcionMercancia!=null?(oPedimento.sDescripcionMercancia.Length > 252 ?oPedimento.sDescripcionMercancia.Substring(0,252):oPedimento.sDescripcionMercancia):"";
                oRow["sClaseMercancia"] = oPedimento.sClaseMercancia!=null?(oPedimento.sClaseMercancia.Length > 252 ?oPedimento.sClaseMercancia.Substring(0, 252) :oPedimento.sClaseMercancia):"";
                oRow["sMarcaMercancia"] = oPedimento.sMarcaMercancia!=null?(oPedimento.sMarcaMercancia.Length > 252 ? oPedimento.sMarcaMercancia.Substring(0, 252) :oPedimento.sMarcaMercancia):"";
                oRow["sObservaciones"] = oPedimento.sObservaciones!=null?(oPedimento.sObservaciones.Length > 252 ? oPedimento.sObservaciones.Substring(0, 252) :oPedimento.sObservaciones):"";
                oRow["dFechaETA"] = String.IsNullOrEmpty(oPedimento.dFechaETA) ? DBNull.Value.ToString() : DateTime.ParseExact(oPedimento.dFechaETA, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("yyyy-MM-dd HH:mm:ss.fff");
                oRow["sContenedor"] = oPedimento.sContenedor!=null ? oPedimento.sContenedor: "";
                oRow["sTipoContenedor"] = oPedimento.sTipoContenedor!=null ? oPedimento.sTipoContenedor:"";
                oRow["sInstancia"] = oPedimento.sInstancia;
                oRow["sFacturas"] = oPedimento.sFacturasComerciales;
                oRow["dFechaEntrada"] = String.IsNullOrEmpty(oPedimento.sFechaEntrada) ? DBNull.Value.ToString() : DateTime.ParseExact(oPedimento.sFechaEntrada, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("yyyy-MM-dd HH:mm:ss.fff");
                oRow["sIconterms"] = oPedimento.sIcoterms; 
                oRow["sFacturadoA"] = oPedimento.sFacturadoA; 
                oRow["sPlanta"] = oPedimento.sPlanta; 
                oRow["sClase"] = oPedimento.sClase; 
                oRow["sDescripcion"] = oPedimento.sDescripcion; 
                oRow["sCodigoPlanta"] = oPedimento.sCodigoPlanta; 

                dtbResultado.Rows.Add(oRow);

                if (oPedimento.sCoves != null && oPedimento.sCoves != "")
                {
                    //Recorrer los coves del pedimento
                    string[] sCoves = oPedimento.sCoves.Split(',');
                    foreach (string sCove in sCoves)
                    {
                        //Se crea el row
                        DataRow oRowCove = dtbCoves.NewRow();
                        oRowCove["iIdPedimento"] = oPedimento.iIdPedimento;
                        oRowCove["sCove"] = sCove;

                        dtbCoves.Rows.Add(oRowCove);
                    }
                }
                if (oPedimento.sFacturas != null && oPedimento.sFacturas != "")
                {
                    //Recorrer las facturas del pedimento
                    string[] sFacturas = oPedimento.sFacturas.Split('@');
                    foreach (string sFactura in sFacturas)
                    {
                        //Se crea el row
                        DataRow oRowFactura = dtbFacturas.NewRow();
                        oRowFactura["iIdPedimento"] = oPedimento.iIdPedimento;
                        string[] sInfoFact = sFactura.Split('|');
                        oRowFactura["sFactura"] = sInfoFact[0];
                        oRowFactura["sCove"] = sInfoFact[1];
                        oRowFactura["sNomProveedor"] = sInfoFact[2];
                        oRowFactura["dTotalFactura"] = sInfoFact[3];

                        dtbFacturas.Rows.Add(oRowFactura);
                    }
                }
            }
            else
            {
                this.lstPedimentosNoEncontrados.Add(oPedimento);
            }
        }


        return Tuple.Create(dtbResultado, dtbCoves, dtbFacturas);
    }

    #endregion

    #region fn_ConsultaTerminadaPedimentos
    /// <summary>
    /// Metodo para actualizar los pedimentos al tener coves y facturas
    /// </summary>
    /// <param name="lstPedimentos"></param>
    public void fn_ConsultaTerminadaPedimentos(List<Pedimento> lstPedimentos)
    {
        //Se declara una conexion a base de datos
        Conexion oConexion = new Conexion();
        //Convertir lista de objetos a DataTable
        DataTable dtbCoves;
        DataTable dtbFacturas;
        DataTable dtbPedimentos;
        //Se crea un objeto Tuple para convertir varias tablas con un listado
        Tuple<DataTable, DataTable, DataTable> objTuple;

        //Se llama el método para obtener los DataTables de los pedimentos
        objTuple = fn_ObtenerDatatableVarias(lstPedimentos);

        //Se asignan los valores devueltos del objeto Tuple
        dtbPedimentos = objTuple.Item1;
        dtbCoves = objTuple.Item2;
        dtbFacturas = objTuple.Item3;
        string sRes = "";

        //Valida que la tabla contenga tuplas
        if (dtbPedimentos.Rows.Count != 0)
        {
            // Guardar en base de datos
            sRes = oConexion.bulkTablaGenericoVarias("pa_ActualizarPedimentosVarios", "@dtbPedimentos", "@dtbCoves", "@dtbFacturas", dtbPedimentos, dtbCoves, dtbFacturas);
        }
    }

    #endregion

    #region Pedimento Guia
    public void fn_ActualizarPedimentoGuia()
    {        
        //Se instancia el web servrice
        GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite = new GlobalSAAIWEB_RegistrosSAAIM3();
        //Se instancia lista de objetos pedimentos 
        List<Pedimento> lstPedimentos = new List<Pedimento>();
        //Se instaciona la conexion a bd
        Conexion oConexion = new Conexion();
        
        //Se ingrsan las credenciales especificas para este metodo
        string sUsuarioB = "GSW.Queretaro";
        string sPasswordB = "31@10X2s";        

        //Se consulta una lista de facturas que tienen estatus 1 para ser consultadas en Global site
        string[] arrNombreColumnas = { "iIdPedimentoGuia","iIdPedimento", "sAduana", "sPatente",  "sPedimento", "sGuiaHouse" };
        string sQuery = @"SELECT tpg.idPedimentoGuia iIdPedimentoGuia ,tp.idPedimento iIdPedimento,ca.aduana sAduana,cp.patente sPatente,ts.pedimento sPedimento,tpg.guiaHouse as sGuiaHouse
                            FROM tSubReferencia ts
                            INNER JOIN cAduana ca ON ca.idAduana = ts.idAduana
                            INNER JOIN cPatente cp ON cp.idPatente = ts.idPatente
                            INNER JOIN tPedimento tp ON tp.idAduana = ts.idAduana and tp.idPatente = ts.idPatente and tp.pedimento = ts.pedimento
                            INNER JOIN tPedimentoGuia tpg ON tpg.idPedimento = tp.idPedimento
                            WHERE tpg.idEstatus = 1 GROUP BY tpg.idPedimentoGuia,tp.idPedimento,ca.aduana,cp.patente,ts.pedimento,tpg.guiaHouse";
        //Se realiza consulta a la BD
        oConexion.ejecutaRecuperaObjetoLista(sQuery, arrNombreColumnas, lstPedimentos);

        //Se hace recorrido para obtener los datos del arreglo
        foreach (Pedimento oPedimento in lstPedimentos)
        {
            //Se crea objeto de registros a recibir
            CWSOP_FacturaGuia_Entity arrRegistros;
            try
            {
                //Se asigna y obtiene los datos del web serice(SOP_ConsultaFacturasGuias)
                arrRegistros = oClienteSite.SOP_ConsultaFacturasGuias(sUsuarioB,sPasswordB,oPedimento.sPatente,oPedimento.sAduana,oPedimento.sPedimento,"",oPedimento.sGuiaHouse);
            }
            catch (Exception)
            {
                arrRegistros = null;
            }

            //Si se encontraron registros hace la actualizacion
            if (arrRegistros != null && arrRegistros.DatosGuias != null)
            {
                //Se asigna el dato especifico que se obtuvo de la consulta al web service
                string sFactura = String.Join(",",(from x in arrRegistros.DatosGuias.Facturas select x.NumeroFactura).Distinct());
                string sQueryUpdate = "UPDATE tPedimentoGuia SET facturas = '"+sFactura+ "',idEstatus = 5 WHERE idPedimentoGuia = "+oPedimento.iIdPedimentoGuia+ " AND idPedimento = " + oPedimento.iIdPedimento + " AND guiaHouse= " + oPedimento.sGuiaHouse+ "";
                oConexion.ejecutarComando(sQueryUpdate);
            }
        }
    }
    #endregion

    #region Metodo asincrono para guardado de pedimento
    /// <summary>
    /// Método para conocer si el pedimento se consulto con anterioridad y se consulto corretamente
    /// true=Si se consulto false= aun no se consulta
    /// </summary>
    /// <param name="iIdSubreferencia"></param>
    /// <returns></returns>
    public bool fn_ValidarConsulta(int iIdSubreferencia)
    {
        //Variable a retornar
        bool bRes;
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        //Se crea la consulta
        string sQuery = @"select count(1) from tPedimento tp
            inner join tSubReferencia ts on (tp.idAduana=ts.idAduana and tp.idPatente=ts.idPatente and tp.pedimento=ts.pedimento)
            inner join tLogConsultaDetallePedimento tlog on tlog.idPedimento=tp.idPedimento
            where ts.idSubReferencia="+ iIdSubreferencia + " and tlog.idEstatus=2";
        //Se ejecuta la consulta
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        try
        {
            if (int.Parse(sRes[1]) > 0)
            {
                bRes = true;
            }
            else
            {
                bRes = false;
            }
        }
        catch
        {
            bRes = false;
        }
        return bRes;
    }

    /// <summary>
    /// Método Asincrono en pruebas para leer en menor tiempo los datos de un pedimento 
    /// que se consulta a Global Saiee
    /// </summary>
    /// <param name="iIdSubreferencia"></param>
    /// <returns></returns>
    public Resultado fn_LeerPedimentoGlobal(int iIdSubreferencia)
    {
        Conexion objConexion = new Conexion();
        Resultado objResultado = new Resultado();
        bool bRes = false;
        //Se consulta una lista de las subreferencias que tienen estatus 1 o 4 para ser consultadas en Global site
        string[] arrNombreColumnas = { "iIdPedimento", "sAduana", "sPatente", "sPedimento", "sFechaAlta", "iIdSubReferencia", "sInstancia" };
        string sQuery = "SELECT TOP(1) tP.idPedimento as iIdPedimento, cA.aduana AS sAduana, cP.patente AS sPatente, tP.pedimento as sPedimento,convert(varchar(10)," +
                        "ts.fechaAlta ,103) as sFechaAlta,ts.idSubReferencia as iIdSubReferencia," +
                        "(select (select nomInstancia from cInstancia where idInstancia=tr.idInstancia) from tReferenciaInstancia tr where idSubReferencia=ts.idSubReferencia) as sInstancia FROM tPedimento tP " +
                        "INNER JOIN cAduana cA ON tP.idAduana = cA.idAduana INNER JOIN cPatente cP ON tP.idPatente = cP.idPatente " +
                        "INNER JOIN tSubReferencia ts on(tP.idAduana = ts.idAduana and tP.idPatente = ts.idPatente and tP.pedimento = ts.pedimento) " +
                        "WHERE tP.idEstatus in (1, 4, 5) AND tP.pedimento!='' and tP.pedimento is not null and tP.pedimento!='0' AND ts.idSubReferencia = " + iIdSubreferencia + " ";
        objConexion.ejecutaRecuperaObjeto<Pedimento>(sQuery, arrNombreColumnas, this);
        //Se asignan los accesos
        this.sUsuario = "GSW.Queretaro";
        this.sPassword = "31@10X2s";
        //Se valida que exista informacion para poder obtener informacion faltante
        if (this.fn_PedimentosAbiertosPagados(this, new GlobalSAAIWEB_RegistrosSAAIM3()))
        {
            try
            {
                //Se ejecutan tareas asincronicas para obtener los datos
                oTask501 = new Task(() => this.fn_ObtenerDatos501(this, new GlobalSAAIWEB_RegistrosSAAIM3()));
                oTask501.Start();
                oTask502 = new Task(() => this.fn_ObtenerDatos502(this, new GlobalSAAIWEB_RegistrosSAAIM3()));
                oTask502.Start();
                oTask505 = new Task(() => this.fn_ObtenerDatos505(this, new GlobalSAAIWEB_RegistrosSAAIM3()));
                oTask505.Start();
                oTask506 = new Task(() => this.fn_ObtenerDatos506(this, new GlobalSAAIWEB_RegistrosSAAIM3()));
                oTask506.Start();
                oTask507 = new Task(() => this.fn_ObtenerDatos507(this, new GlobalSAAIWEB_RegistrosSAAIM3()));
                oTask507.Start();
                oTask510 = new Task(() => this.fn_ObtenerDatos510(this, new GlobalSAAIWEB_RegistrosSAAIM3()));
                oTask510.Start();
                oTask511 = new Task(() => this.fn_ObtenerDatos511(this, new GlobalSAAIWEB_RegistrosSAAIM3()));
                oTask511.Start();
                oTask551 = new Task(() => this.fn_ObtenerDatos551(this, new GlobalSAAIWEB_RegistrosSAAIM3()));
                oTask551.Start();
                oTaskDetalle = new Task(() => this.fn_ObtenerDatosDetalle(this, new GlobalSAAIWEB_RegistrosSAAIM3()));
                oTaskDetalle.Start();

                //Se espera a que terminen todas las tareas
                Task.WaitAll(new Task[] { oTask505, oTask506, oTask507, oTask510, oTask511, oTask551, oTaskDetalle });
                //Si todo esta correcto se guarda la informacion
                fn_AsignarDatosCorrectos(this);
                bRes=fn_GuardarInfoPedimento(this);
                fn_GuardarFacturasPedimento(this);

                //Se asigna el resultado
                objResultado.iResultado = bRes?1:0;
                objResultado.sMensaje = bRes?"Se ejecuto correctamente la consulta":"Ocurrio un error al guardar el pedimento";
            }
            catch (Exception ex)
            {
                objResultado.iResultado = 2;
                objResultado.sMensaje = "Ocurrió n error en la consulta asincrona: "+ex.Message;
            }

        }
        return objResultado;
    }

    /// <summary>
    /// Método que funciona para asignar las informacion en formato correcto para base de datos
    /// </summary>
    /// <param name="objPedimento"></param>
    private void fn_AsignarDatosCorrectos(Pedimento objPedimento)
    {
        //Se asignan los valores con el formato preestablecido
        objPedimento.dFechaPago = String.IsNullOrEmpty(objPedimento.dFechaPago) ? DBNull.Value.ToString() : DateTime.ParseExact(objPedimento.dFechaPago, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");
        objPedimento.sVolumen = objPedimento.sVolumen != null ? (objPedimento.sVolumen.Length > 49 ? objPedimento.sVolumen.Substring(0, 48) : objPedimento.sVolumen) : "";
        objPedimento.sDescripcionMercancia = objPedimento.sDescripcionMercancia != null ? (objPedimento.sDescripcionMercancia.Length > 250 ? objPedimento.sDescripcionMercancia.Substring(0, 250) : objPedimento.sDescripcionMercancia) : "";
        objPedimento.sClaseMercancia = objPedimento.sClaseMercancia != null ? (objPedimento.sClaseMercancia.Length > 250 ? objPedimento.sClaseMercancia.Substring(0, 250) : objPedimento.sClaseMercancia) : "";
        objPedimento.sMarcaMercancia = objPedimento.sMarcaMercancia != null ? (objPedimento.sMarcaMercancia.Length > 250 ? objPedimento.sMarcaMercancia.Substring(0, 250) : objPedimento.sMarcaMercancia) : "";
        objPedimento.sObservaciones = objPedimento.sObservaciones != null ? (objPedimento.sObservaciones.Length > 250 ? objPedimento.sObservaciones.Substring(0, 250) : objPedimento.sObservaciones) : "";
        objPedimento.dFechaETA = String.IsNullOrEmpty(objPedimento.dFechaETA) ? DBNull.Value.ToString() : DateTime.ParseExact(objPedimento.dFechaETA, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");
        objPedimento.sContenedor = objPedimento.sContenedor != null ? objPedimento.sContenedor : "";
        objPedimento.sTipoContenedor = objPedimento.sTipoContenedor != null ? objPedimento.sTipoContenedor : "";
        objPedimento.sFechaEntrada = String.IsNullOrEmpty(objPedimento.sFechaEntrada) ? DBNull.Value.ToString() : DateTime.ParseExact(objPedimento.sFechaEntrada, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");
        objPedimento.sIcoterms = objPedimento.sIcoterms != null ? objPedimento.sIcoterms : "";
        objPedimento.sCveContenedor = objPedimento.sCveContenedor != null && objPedimento.sCveContenedor != "" ? objPedimento.sCveContenedor : "";
    }

    /// <summary>
    /// Método que funciona para obtener los datos de las facturas y Coves usando el metodo
    /// Asincrono de consulta
    /// </summary>
    /// <param name="objPedimento"></param>
    /// <returns></returns>
    private DataTable fn_ObtenerDataAsync(Pedimento objPedimento)
    {
        //Declarando el datatable
        DataTable dtbFacturas = new DataTable();

        //Definir columnas del datatable de las facturas
        dtbFacturas.Columns.AddRange(new DataColumn[]{
            new DataColumn("iIdPedimento",           Type.GetType("System.Int32")),
            new DataColumn("sFactura",               Type.GetType("System.String")),
            new DataColumn("sCove",                  Type.GetType("System.String")),
            new DataColumn("sNomProveedor",          Type.GetType("System.String")),
            new DataColumn("dTotalFactura",          Type.GetType("System.Decimal"))
        });
        // Se revisa si fue consultado
        if (objPedimento.bConsultado)
        {
            //Se revisa si trae facturas
            if (objPedimento.sFacturas != null && objPedimento.sFacturas != "")
            {
                //Recorrer las facturas del pedimento
                string[] sFacturas = objPedimento.sFacturas.Split('@');
                foreach (string sFactura in sFacturas)
                {
                    //Se crea el row
                    DataRow oRowFactura = dtbFacturas.NewRow();
                    oRowFactura["iIdPedimento"] = objPedimento.iIdPedimento;
                    string[] sInfoFact = sFactura.Split('|');
                    oRowFactura["sFactura"] = sInfoFact[0];
                    oRowFactura["sCove"] = sInfoFact[1];
                    oRowFactura["sNomProveedor"] = sInfoFact[2];
                    oRowFactura["dTotalFactura"] = sInfoFact[3];

                    dtbFacturas.Rows.Add(oRowFactura);
                }
            }
        }
        return dtbFacturas;
    }

    /// <summary>
    /// Método que funciona para obtener los datos de las facturas y Coves usando el metodo
    /// Asincrono de consulta
    /// </summary>
    /// <param name="objPedimento"></param>
    /// <returns></returns>
    private DataTable fn_ObtenerDataAsyncGuias(Pedimento objPedimento)
    {
        //Declarando el datatable
        DataTable dtbGuias = new DataTable();
        string sGuiaM, sGuiaH;
        //Definir columnas del datatable de las facturas
        dtbGuias.Columns.AddRange(new DataColumn[]{
            new DataColumn("iIdPedimento",Type.GetType("System.Int32")),
            new DataColumn("sGuiaMaster", Type.GetType("System.String")),
            new DataColumn("sGuiaHouse",  Type.GetType("System.String"))
        });
        // Se revisa si fue consultado
        if (objPedimento.bConsultado)
        {
            if (objPedimento.iCantidadGuiaMaster > 0 || objPedimento.iCantidadGuiaHouse > 0)
            {
                //Se genera la tabla a partir de las guias master
                //Recorrer las facturas del pedimento
                string[] sGuiasMaster = objPedimento.sGuiasMaster.Split(',');
                string[] sGuiasHouse = objPedimento.sGuiasHouse.Split(',');
                //Se valida cuales tiene mas guias
                if (objPedimento.iCantidadGuiaMaster > objPedimento.iCantidadGuiaHouse)
                {
                    for (int i = 0; i < sGuiasMaster.Length; i++)
                    {
                        //Se crea el row
                        try { sGuiaM = sGuiasMaster[i] ?? ""; } catch { sGuiaM = ""; }
                        try { sGuiaH = sGuiasHouse[i] ?? ""; } catch { sGuiaH = ""; }
                        DataRow oRowGuia = dtbGuias.NewRow();
                        oRowGuia["iIdPedimento"] = objPedimento.iIdPedimento;
                        oRowGuia["sGuiaMaster"] = sGuiaM;
                        oRowGuia["sGuiaHouse"] = sGuiaH;
                        dtbGuias.Rows.Add(oRowGuia);
                    }
                }
                else
                {
                    for (int i = 0; i < sGuiasHouse.Length; i++)
                    {
                        //Se crea el row
                        try { sGuiaM = sGuiasMaster[i] ?? ""; } catch { sGuiaM = ""; }
                        try { sGuiaH = sGuiasHouse[i] ?? ""; } catch { sGuiaH = ""; }
                        DataRow oRowGuia = dtbGuias.NewRow();
                        oRowGuia["iIdPedimento"] = objPedimento.iIdPedimento;
                        oRowGuia["sGuiaMaster"] = sGuiaM;
                        oRowGuia["sGuiaHouse"] = sGuiaH;
                        dtbGuias.Rows.Add(oRowGuia);
                    }
                }
            }
        }
        return dtbGuias;
    }

    /// <summary>
    /// Método para guardar la informacion del pedimento sin utilizar una tabla
    /// </summary>
    /// <param name="objPedimento"></param>
    /// <returns></returns>
    private bool fn_GuardarInfoPedimento(Pedimento objPedimento)
    {
        bool bResultado=true;
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarDatosPedimento", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdPedimento", SqlDbType.Int, objPedimento.iIdPedimento.ToString());
                objConexion.agregarParametroSP("@sAduana", SqlDbType.VarChar, objPedimento.sAduana);
                objConexion.agregarParametroSP("@sPatente", SqlDbType.VarChar, objPedimento.sPatente);
                objConexion.agregarParametroSP("@sPedimento", SqlDbType.VarChar, objPedimento.sPedimento);
                objConexion.agregarParametroSP("@sClaveDocumento", SqlDbType.VarChar, objPedimento.sClaveDocumento);
                objConexion.agregarParametroSP("@fTipoCambio", SqlDbType.Decimal, objPedimento.dTipoCambio.ToString());
                objConexion.agregarParametroSP("@dFechaPago", SqlDbType.Date, objPedimento.dFechaPago.ToString());
                objConexion.agregarParametroSP("@fValorAduana", SqlDbType.Decimal, objPedimento.dValorAduana.ToString());
                objConexion.agregarParametroSP("@fValorComercial", SqlDbType.Decimal, objPedimento.dValorComercial.ToString());
                objConexion.agregarParametroSP("@fImpuestosPagados", SqlDbType.Decimal, objPedimento.dImpuestosPagados.ToString());
                objConexion.agregarParametroSP("@fImpuestosAfianzados", SqlDbType.Decimal, objPedimento.dImpuestosAfianzados.ToString());
                objConexion.agregarParametroSP("@fPartidaPresupuestal", SqlDbType.Decimal, objPedimento.dPartidaPresupuestal.ToString());
                objConexion.agregarParametroSP("@fGastosDirectosCliente", SqlDbType.Decimal, objPedimento.dGastosDirectosCliente.ToString());
                objConexion.agregarParametroSP("@iCantidadFacturas", SqlDbType.Int, objPedimento.iCantidadFacturas.ToString());
                objConexion.agregarParametroSP("@iNumeroFraccion", SqlDbType.Int, objPedimento.iNumeroFraccion.ToString());
                objConexion.agregarParametroSP("@iNumeroPartida", SqlDbType.Int, objPedimento.iNumeroPartida.ToString());
                objConexion.agregarParametroSP("@iNumeroRemesas", SqlDbType.Int, objPedimento.iNumeroRemesas.ToString());
                objConexion.agregarParametroSP("@iNumeroITEMFacturas", SqlDbType.Int, objPedimento.iNumeroITEMFacturas.ToString());
                objConexion.agregarParametroSP("@iNumeroCoves", SqlDbType.Int, objPedimento.iNumeroCoves.ToString());
                objConexion.agregarParametroSP("@iNumeroPartes", SqlDbType.Int, objPedimento.iNumeroPartes.ToString());
                objConexion.agregarParametroSP("@iBulto", SqlDbType.BigInt, objPedimento.iBulto.ToString());
                objConexion.agregarParametroSP("@fPesoBruto", SqlDbType.Decimal, objPedimento.dPesoBruto.ToString());
                objConexion.agregarParametroSP("@fPesoNeto", SqlDbType.Decimal, objPedimento.dPesoNeto.ToString());
                objConexion.agregarParametroSP("@sVolumen", SqlDbType.VarChar, objPedimento.sVolumen);
                objConexion.agregarParametroSP("@sDescripcionMercancia", SqlDbType.VarChar, objPedimento.sDescripcionMercancia);
                objConexion.agregarParametroSP("@sClaseMercancia", SqlDbType.VarChar, objPedimento.sClaseMercancia);
                objConexion.agregarParametroSP("@sMarcaMercancia", SqlDbType.VarChar, objPedimento.sMarcaMercancia);
                objConexion.agregarParametroSP("@sObservaciones", SqlDbType.VarChar, objPedimento.sObservaciones);
                objConexion.agregarParametroSP("@dFechaETA", SqlDbType.VarChar, objPedimento.dFechaETA);
                objConexion.agregarParametroSP("@sContenedor", SqlDbType.VarChar, objPedimento.sContenedor);
                objConexion.agregarParametroSP("@sTipoContenedor", SqlDbType.VarChar, objPedimento.sTipoContenedor);
                objConexion.agregarParametroSP("@sInstancia", SqlDbType.VarChar, objPedimento.sInstancia);
                objConexion.agregarParametroSP("@sFacturas", SqlDbType.VarChar, objPedimento.sFacturasComerciales);
                objConexion.agregarParametroSP("@dFechaEntrada", SqlDbType.VarChar, objPedimento.sFechaEntrada);
                objConexion.agregarParametroSP("@sIconterms", SqlDbType.VarChar, objPedimento.sIcoterms);
                objConexion.agregarParametroSP("@sFacturadoA", SqlDbType.VarChar, objPedimento.sFacturadoA);
                objConexion.agregarParametroSP("@sPlanta", SqlDbType.VarChar, objPedimento.sPlanta);
                objConexion.agregarParametroSP("@sClase", SqlDbType.VarChar, objPedimento.sClase);
                objConexion.agregarParametroSP("@sDescripcion", SqlDbType.VarChar, objPedimento.sDescripcion);
                objConexion.agregarParametroSP("@sCodigoPlanta", SqlDbType.VarChar, objPedimento.sCodigoPlanta);
                objConexion.agregarParametroSP("@iCantidadGuiaHouse", SqlDbType.Int, objPedimento.iCantidadGuiaHouse.ToString());
                objConexion.agregarParametroSP("@iCantidadGuiaMaster", SqlDbType.Int, objPedimento.iCantidadGuiaMaster.ToString());
                objConexion.agregarParametroSP("@iCantidadContenedores", SqlDbType.Int, objPedimento.iCantidadContenedores.ToString());
                objConexion.agregarParametroSP("@iCantidadAutos", SqlDbType.Int, objPedimento.iCantidadAutos.ToString());
                objConexion.agregarParametroSP("@iTipoTransporte", SqlDbType.Int, objPedimento.iTipoTransporte.ToString());
                //objConexion.agregarParametroSP("@iCantidadCajas", SqlDbType.Int, objPedimento.iCantidadCajas.ToString());
                //objConexion.agregarParametroSP("@iCantidadFurgones", SqlDbType.Int, objPedimento.iCantidadFurgones.ToString());
                objConexion.agregarParametroSP("@iCantidadCandados", SqlDbType.Int, objPedimento.iCantidadCandados.ToString());
                objConexion.agregarParametroSP("@sCveContenedor", SqlDbType.VarChar, objPedimento.sCveContenedor);
                //Se ejecuta el SP
                string[] sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                if (sResOut[1] == "1")
                {
                    //Se asina el resultado
                    bResultado = true;
                }
                else
                {
                    //Se asina el resultado
                    bResultado = false;
                }
            }
            catch (Exception ex)
            {
                //Se asina el resultado
                bResultado = false;
            }
        }
        return bResultado;
    }

    /// <summary>
    /// Método para guardar la informacion de consulta del pedimento sin utilizar una tabla
    /// </summary>
    /// <param name="objPedimento"></param>
    /// <returns></returns>
    private bool fn_GuardarInfoPedimentoInfo(Pedimento objPedimento)
    {
        bool bResultado = true;
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarDatosPedimentoInfo", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdPedimento", SqlDbType.Int, objPedimento.iIdPedimento.ToString());
                //objConexion.agregarParametroSP("@sAduana", SqlDbType.VarChar, objPedimento.sAduana);
                //objConexion.agregarParametroSP("@sPatente", SqlDbType.VarChar, objPedimento.sPatente);
                //objConexion.agregarParametroSP("@sPedimento", SqlDbType.VarChar, objPedimento.sPedimento);
                objConexion.agregarParametroSP("@sClaveDocumento", SqlDbType.VarChar, objPedimento.sClaveDocumento);
                //objConexion.agregarParametroSP("@fTipoCambio", SqlDbType.Decimal, objPedimento.dTipoCambio.ToString());
                objConexion.agregarParametroSP("@dFechaPago", SqlDbType.Date, objPedimento.dFechaPago.ToString());
                //objConexion.agregarParametroSP("@fValorAduana", SqlDbType.Decimal, objPedimento.dValorAduana.ToString());
                //objConexion.agregarParametroSP("@fValorComercial", SqlDbType.Decimal, objPedimento.dValorComercial.ToString());
                //objConexion.agregarParametroSP("@fImpuestosPagados", SqlDbType.Decimal, objPedimento.dImpuestosPagados.ToString());
                //objConexion.agregarParametroSP("@fImpuestosAfianzados", SqlDbType.Decimal, objPedimento.dImpuestosAfianzados.ToString());
                //objConexion.agregarParametroSP("@fPartidaPresupuestal", SqlDbType.Decimal, objPedimento.dPartidaPresupuestal.ToString());
                //objConexion.agregarParametroSP("@fGastosDirectosCliente", SqlDbType.Decimal, objPedimento.dGastosDirectosCliente.ToString());
                //objConexion.agregarParametroSP("@iCantidadFacturas", SqlDbType.Int, objPedimento.iCantidadFacturas.ToString());
                //objConexion.agregarParametroSP("@iNumeroFraccion", SqlDbType.Int, objPedimento.iNumeroFraccion.ToString());
                objConexion.agregarParametroSP("@iNumeroPartida", SqlDbType.Int, objPedimento.iNumeroPartida.ToString());
                objConexion.agregarParametroSP("@iNumeroRemesas", SqlDbType.Int, objPedimento.iNumeroRemesas.ToString());
                //objConexion.agregarParametroSP("@iNumeroITEMFacturas", SqlDbType.Int, objPedimento.iNumeroITEMFacturas.ToString());
                objConexion.agregarParametroSP("@iNumeroCoves", SqlDbType.Int, objPedimento.iNumeroCoves.ToString());
                //objConexion.agregarParametroSP("@iNumeroPartes", SqlDbType.Int, objPedimento.iNumeroPartes.ToString());
                //objConexion.agregarParametroSP("@iBulto", SqlDbType.BigInt, objPedimento.iBulto.ToString());
                //objConexion.agregarParametroSP("@fPesoBruto", SqlDbType.Decimal, objPedimento.dPesoBruto.ToString());
                //objConexion.agregarParametroSP("@fPesoNeto", SqlDbType.Decimal, objPedimento.dPesoNeto.ToString());
                //objConexion.agregarParametroSP("@sVolumen", SqlDbType.VarChar, objPedimento.sVolumen);
                //objConexion.agregarParametroSP("@sDescripcionMercancia", SqlDbType.VarChar, objPedimento.sDescripcionMercancia);
                //objConexion.agregarParametroSP("@sClaseMercancia", SqlDbType.VarChar, objPedimento.sClaseMercancia);
                //objConexion.agregarParametroSP("@sMarcaMercancia", SqlDbType.VarChar, objPedimento.sMarcaMercancia);
                //objConexion.agregarParametroSP("@sObservaciones", SqlDbType.VarChar, objPedimento.sObservaciones);
                //objConexion.agregarParametroSP("@dFechaETA", SqlDbType.VarChar, objPedimento.dFechaETA);
                objConexion.agregarParametroSP("@sContenedor", SqlDbType.VarChar, objPedimento.sContenedor);
                objConexion.agregarParametroSP("@sTipoContenedor", SqlDbType.VarChar, objPedimento.sTipoContenedor);
                objConexion.agregarParametroSP("@sInstancia", SqlDbType.VarChar, objPedimento.sInstancia);
                //objConexion.agregarParametroSP("@sFacturas", SqlDbType.VarChar, objPedimento.sFacturasComerciales);
                objConexion.agregarParametroSP("@dFechaEntrada", SqlDbType.VarChar, objPedimento.sFechaEntrada);
                objConexion.agregarParametroSP("@sIconterms", SqlDbType.VarChar, objPedimento.sIcoterms);
                objConexion.agregarParametroSP("@sFacturadoA", SqlDbType.VarChar, objPedimento.sFacturadoA);
                objConexion.agregarParametroSP("@sPlanta", SqlDbType.VarChar, objPedimento.sPlanta);
                objConexion.agregarParametroSP("@sClase", SqlDbType.VarChar, objPedimento.sClase);
                objConexion.agregarParametroSP("@sDescripcion", SqlDbType.VarChar, objPedimento.sDescripcion);
                objConexion.agregarParametroSP("@sCodigoPlanta", SqlDbType.VarChar, objPedimento.sCodigoPlanta);
                objConexion.agregarParametroSP("@iCantidadGuiaHouse", SqlDbType.Int, objPedimento.iCantidadGuiaHouse.ToString());
                objConexion.agregarParametroSP("@iCantidadGuiaMaster", SqlDbType.Int, objPedimento.iCantidadGuiaMaster.ToString());
                objConexion.agregarParametroSP("@iCantidadContenedores", SqlDbType.Int, objPedimento.iCantidadContenedores.ToString());
                objConexion.agregarParametroSP("@iCantidadAutos", SqlDbType.Int, objPedimento.iCantidadAutos.ToString());
                objConexion.agregarParametroSP("@iTipoTransporte", SqlDbType.Int, objPedimento.iTipoTransporte.ToString());
               // objConexion.agregarParametroSP("@iCantidadCajas", SqlDbType.Int, objPedimento.iCantidadCajas.ToString());
               // objConexion.agregarParametroSP("@iCantidadFurgones", SqlDbType.Int, objPedimento.iCantidadFurgones.ToString());
                objConexion.agregarParametroSP("@iCantidadCandados", SqlDbType.Int, objPedimento.iCantidadCandados.ToString());
                objConexion.agregarParametroSP("@sCveContenedor", SqlDbType.VarChar, objPedimento.sCveContenedor);
                //Se ejecuta el SP
                string[] sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                if (sResOut[1] == "1")
                {
                    //Se asina el resultado
                    bResultado = true;
                }
                else
                {
                    //Se asina el resultado
                    bResultado = false;
                }
            }
            catch (Exception ex)
            {
                //Se asina el resultado
                bResultado = false;
            }
        }
        return bResultado;
    }


    /// <summary>
    /// Método que carga la informacion de las facturas del pedimento en base de datos de una a una
    /// </summary>
    /// <param name="objPedimento"></param>
    private void fn_GuardarFacturasPedimento(Pedimento objPedimento)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        //Se obtiene la tabla de facturas
        DataTable dtbDatosFacturas = fn_ObtenerDataAsync(objPedimento);
        
        //Se recorre la tabla
        foreach (DataRow fila in dtbDatosFacturas.Rows)
        {
            //se guardan las facturas
            fn_GuardarDatosFacturaAsync(int.Parse(fila[0].ToString()),fila[1].ToString(), fila[2].ToString(), fila[3].ToString(),decimal.Parse(fila[4].ToString()));
        }

        //Se obtiene la tabla de Guias
        DataTable dtbGuias = fn_ObtenerDataAsyncGuias(objPedimento);

        //Se recorre la tabla para guardar las guias
        foreach (DataRow fila in dtbGuias.Rows)
        {
            //Se guardan las guias
            fn_GuardarDatosAsyncGuias(int.Parse(fila[0].ToString()), fila[1].ToString(), fila[2].ToString());
        }

        //Se liberan los recursos usados de las tablas
        dtbDatosFacturas.Dispose();
        dtbGuias.Dispose();
    }

    /// <summary>
    /// Método que permite guardar la factura del pedimento en Base de datos
    /// </summary>
    /// <param name="iIdPedimento"></param>
    /// <param name="sFactura"></param>
    /// <param name="sCove"></param>
    /// <param name="sNomProveedor"></param>
    /// <param name="dTotalFactura"></param>
    private void fn_GuardarDatosFacturaAsync(int iIdPedimento,string sFactura,string sCove,string sNomProveedor,decimal dTotalFactura)
    {
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarFacturasPedimento", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdPedimento", SqlDbType.BigInt, iIdPedimento.ToString());
                objConexion.agregarParametroSP("@sFactura", SqlDbType.VarChar, sFactura);
                objConexion.agregarParametroSP("@sCove", SqlDbType.VarChar, sCove);
                objConexion.agregarParametroSP("@sNomProveedor", SqlDbType.VarChar, sNomProveedor);
                objConexion.agregarParametroSP("@dTotalFactura", SqlDbType.Decimal, dTotalFactura.ToString());

                //Se ejecuta el SP
                string[] sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                if (sResOut[0] == "1")
                {
                    //Se asina el resultado
                }
            }
            catch
            {
            }
        }
    }

    /// <summary>
    /// Método para guardar las guias del pedimento
    /// </summary>
    /// <param name="iIdPedimento"></param>
    /// <param name="sGuiaMaster"></param>
    /// <param name="sGuiaHouse"></param>
    private void fn_GuardarDatosAsyncGuias(int iIdPedimento, string sGuiaMaster, string sGuiaHouse)
    {
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarGuiasPedimento", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdPedimento", SqlDbType.BigInt, iIdPedimento.ToString());
                objConexion.agregarParametroSP("@sGuiaMaster", SqlDbType.VarChar, sGuiaMaster);
                objConexion.agregarParametroSP("@sGuiaHouse", SqlDbType.VarChar, sGuiaHouse);

                //Se ejecuta el SP
                string[] sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                if (sResOut[0] == "1")
                {
                    //Se asina el resultado
                }
            }
            catch
            {
            }
        }
    }
    #endregion


    #region Metodo principal actualizar
    /// <summary>
    /// Actualiar un pedimento tomando la información desde global saai
    /// </summary>
    /// <param name="iIdSubReferencia">id de la subreferencia a la cual pertenece el pedimento</param>
    /// <returns></returns>
    public string fn_ActualizarPedimentosDesdeGlobalSAAIFord(int iIdSubReferencia)
    {
        Conexion oConexion;
        List<Pedimento> lstPedimentos;
        try
        {
            //Se crea el cliente de global site para consultar información
            //GlobalSAAIWEB_RegistrosSAAIM3SoapClient oClienteSite = new GlobalSAAIWEB_RegistrosSAAIM3SoapClient();
            GlobalSAAIWEB_RegistrosSAAIM3 oClienteSite = new GlobalSAAIWEB_RegistrosSAAIM3();

            //Usuario y contraseña para el webservice
            sUsuario = "GSW.Queretaro";
            sPassword = "31@10X2s";

            //Se declara una conexion a base de datos
            oConexion = new Conexion();

            //Se declara una lista de pedimentos a los cuales se van a actualizar
            lstPedimentos = new List<Pedimento>();

            //Se consulta una lista de las subreferencias que tienen estatus 1 o 4 para ser consultadas en Global site
            string[] arrNombreColumnas = { "iIdPedimento", "sAduana", "sPatente", "sPedimento", "sFechaAlta", "iIdReferencia", "sInstancia" };
            string sQuery = "SELECT tP.idPedimento, cA.aduana AS sAduana, cP.patente AS sPatente, tP.pedimento,convert(varchar(10)," +
                        "ts.fechaAlta ,103) as sFechaAlta,ts.idSubReferencia as iIdReferencia," +
                        "(select (select nomInstancia from cInstancia where idInstancia=tr.idInstancia) from tReferenciaInstancia tr where idSubReferencia=ts.idSubReferencia) as sInstancia FROM tPedimento tP " +
                        "INNER JOIN cAduana cA ON tP.idAduana = cA.idAduana INNER JOIN cPatente cP ON tP.idPatente = cP.idPatente " +
                        "INNER JOIN tSubReferencia ts on(tP.idAduana = ts.idAduana and tP.idPatente = ts.idPatente and tP.pedimento = ts.pedimento) " +
                        "WHERE tP.idEstatus in (1, 4, 5) AND tP.pedimento!='' and tP.pedimento is not null and tP.pedimento!='0' AND ts.idSubReferencia = " + iIdSubReferencia + " ";
            oConexion.ejecutaRecuperaObjetoLista(sQuery, arrNombreColumnas, lstPedimentos);

            //Se valida que el pedimento contenga firma de banco para proseguir con la consulta
            fn_PedimentosAbiertosPagados(lstPedimentos, oClienteSite);

            // Recorrer el arreglo de pedimentos para ver si se obtuvo la informacion de todos
            foreach (Pedimento objPedimento in lstPedimentos)
            {
                if (!objPedimento.bConsultado)
                {
                    this.bConsultado = false;
                    return "No se encontro informacion de todos los pedimentos";
                }
            }
            this.bConsultado = true;

            //Se obtienen los datos provenientes de registro 501
            fn_ObtenerDatos501(lstPedimentos, oClienteSite);

            //Se obtiene los datos provenientes de registro 502
            //fn_ObtenerDatos502(lstPedimentos, oClienteSite);

            //Se obtienen los datos provenientes de registro 505
            //fn_ObtenerDatos505(lstPedimentos, oClienteSite);

            //Se obtienen los datos provenientes de registro 506
            fn_ObtenerDatos506(lstPedimentos, oClienteSite);

            //Se obtienen los datos provenientes de registro 507
            //fn_ObtenerDatos507(lstPedimentos, oClienteSite);

            //Se obtienen los datos provenientes de registro 510
            //fn_ObtenerDatos510(lstPedimentos, oClienteSite);

            //Se obtienen los datos provenientes de registro 511
            //ObtenerDatos511(lstPedimentos, oClienteSite);

            //Se obtiene  los datos provenientes de registro 551
            //fn_ObtenerDatos551(lstPedimentos, oClienteSite);

            //SE obtienen los detalles de la factura
            fn_ObtenerDatosDetalle(lstPedimentos, oClienteSite);
        }
        catch (Exception e)
        {
            return "Ocurrió un error de conexión";
        }

        int icont = 0;
        // Recorrer el arreglo de pedimentos para ver si se obtuvo la informacion en coves y facturas
        foreach (Pedimento objPedimento in lstPedimentos)
        {
            if (objPedimento.sCoves != null && objPedimento.sCoves != "") { icont++; }
            else if (objPedimento.sFacturas != null && objPedimento.sFacturas != "") { icont++; }
        }

        if (icont > 0)
        {
            //Se actualiza el pedimento
            fn_ConsultaTerminadaPedimentos(lstPedimentos);
        }
        else
        {
            //Convertir lista de objetos a DataTable
            DataTable dtbPedimentos = fn_ObtenerDatatable(lstPedimentos);

            //Realiza la actualización
            oConexion.bulkTablaGenerico("pa_ActualizarPedimentos", "@dtbPedimentos", dtbPedimentos);
        }
        return "1";
    }
    #endregion

    #region fn_Actualizar Pedimentos Varios
    /// <summary>
    /// Método para consultar de forma masiva los pedimentos
    /// </summary>
    /// <param name="iTipo">1:Consulta general 2:Consulta FORD 3:Consulta Pedimento Manual</param>
    public void fn_ActualizarPedimentosVarios(Pedimento objPedimento)
    {
        Conexion oConexion;
        this.iResultado = 1;
        try
        {
            //Se declara una conexion a base de datos
            oConexion = new Conexion();

            //Se declara una lista de pedimentos a los cuales se van a actualizar
            lstPedimentosThread = new List<Pedimento>();
            lstPedimentosNoEncontrados = new List<Pedimento>();

            //Se consulta una lista de las subreferencias que tienen estatus 1 o 4 para ser consultadas en Global site
            string[] arrNombreColumnas = { "iIdPedimento", "sAduana", "sPatente", "sPedimento", "sFechaAlta", "iIdReferencia", "sInstancia" };
            this.iPedPorConsultar = 2000;
            string sQuery = "";
            if (objPedimento.iTipoConsulta == 1)
            {
                //Iniciar consulta ws
                sQuery = "EXEC pa_IniciarConsultaPedimento";
            }
            if (objPedimento.iTipoConsulta == 2)
            {
                //Iniciar consulta manual FORD
                sQuery = "EXEC pa_IniciarConsultaPedimentoFORD";
            }
            if (objPedimento.iTipoConsulta == 3)
            {
                //Iniciar consulta de pedimento manual
                sQuery = "EXEC pa_IniciarConsultaPedimento_prueba";
            }
            if (objPedimento.iTipoConsulta == 4)
            {
                //Iniciar consulta de pedimento manual
                //sQuery = "EXEC pa_IniciarConsultaPedimento_prueba";

                //Se consulta una lista de las subreferencias que tienen estatus 1 o 4 para ser consultadas en Global site
                sQuery = "SELECT tP.idPedimento, cA.aduana AS sAduana, cP.patente AS sPatente, tP.pedimento,convert(varchar(10)," +
                            "ts.fechaAlta ,103) as sFechaAlta,ts.idSubReferencia as iIdReferencia," +
                            "(select (select nomInstancia from cInstancia where idInstancia=tr.idInstancia) from tReferenciaInstancia tr where idSubReferencia=ts.idSubReferencia) as sInstancia FROM tPedimento tP " +
                            "INNER JOIN cAduana cA ON tP.idAduana = cA.idAduana INNER JOIN cPatente cP ON tP.idPatente = cP.idPatente " +
                            "INNER JOIN tSubReferencia ts on(tP.idAduana = ts.idAduana and tP.idPatente = ts.idPatente and tP.pedimento = ts.pedimento) " +
                            "WHERE tP.idEstatus in (1, 4, 5) AND tP.pedimento!='' and tP.pedimento is not null and tP.pedimento!='0' AND ts.idSubReferencia = " + objPedimento.iIdSubReferencia + " ";
               
            }
            if (objPedimento.iTipoConsulta == 5)
            {
                //SOLO APLICA COMO METODO PARA LAS FACTURAS VIRTUALES
                sQuery = "SELECT tP.idPedimento, cA.aduana AS sAduana, cP.patente AS sPatente, tP.pedimento,convert(varchar(10)," +
                            "ts.fechaAlta ,103) as sFechaAlta,ts.idSubReferencia as iIdReferencia," +
                            "'NADSI' as sInstancia FROM tPedimento tP " +
                            "INNER JOIN cAduana cA ON tP.idAduana = cA.idAduana INNER JOIN cPatente cP ON tP.idPatente = cP.idPatente " +
                            "INNER JOIN tSubReferencia ts on(tP.idAduana = ts.idAduana and tP.idPatente = ts.idPatente and tP.pedimento = ts.pedimento) " +
                            "WHERE tP.idEstatus in (1, 4, 5) AND tP.pedimento!='' and tP.pedimento is not null and tP.pedimento!='0' AND ts.idSubReferencia = " + objPedimento.iIdSubReferencia + " ";
            }
                oConexion.ejecutaRecuperaObjetoLista(sQuery, arrNombreColumnas, lstPedimentosThread);

            // Validar halla informacion
            if (lstPedimentosThread == null || lstPedimentosThread.Count == 0)
            {
                this.iResultado = 0;
                this.sMensaje = "Consulta mal configurada";
                //Se retorna mensaje en vivo
                Console.WriteLine("Consulta mal configurada");
                return;
            }

            //Se recorre el listado de los pedimentos
            foreach (Pedimento oPedimento in lstPedimentosThread)
            {
                //Usuario y contraseña para el webservice
                oPedimento.sUsuario = "GSW.Queretaro";
                oPedimento.sPassword = "31@10X2s";
                //Se valida que exista informacion para poder obtener informacion faltante
                if (oPedimento.fn_PedimentosAbiertosPagados(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()))
                {
                    try
                    {
                        //Se ejecutan tareas asincronicas para obtener los datos 
                        oTask501 = new Task(() => oPedimento.fn_ObtenerDatos501(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask501.Start();
                        oTask502 = new Task(() => oPedimento.fn_ObtenerDatos502(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask502.Start();
                        oTask503 = new Task(() => oPedimento.fn_ObtenerDatos503(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask503.Start();
                        oTask504 = new Task(() => oPedimento.fn_ObtenerDatos504(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask504.Start();
                        oTask505 = new Task(() => oPedimento.fn_ObtenerDatos505(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask505.Start();
                        oTask506 = new Task(() => oPedimento.fn_ObtenerDatos506(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask506.Start();
                        oTask507 = new Task(() => oPedimento.fn_ObtenerDatos507(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask507.Start();
                        oTask510 = new Task(() => oPedimento.fn_ObtenerDatos510(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask510.Start();
                        oTask511 = new Task(() => oPedimento.fn_ObtenerDatos511(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask511.Start();
                        oTask516 = new Task(() => oPedimento.fn_ObtenerDatos516(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask516.Start();
                        oTask551 = new Task(() => oPedimento.fn_ObtenerDatos551(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask551.Start();
                        oTask552 = new Task(() => oPedimento.fn_ObtenerDatos552(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask552.Start();
                        oTaskDetalle = new Task(() => oPedimento.fn_ObtenerDatosDetalle(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTaskDetalle.Start();

                        //Se espera a que terminen todas las tareas
                        Task.WaitAll(new Task[] { oTask501, oTask502, oTask503, oTask504, oTask505, oTask506, oTask507, oTask510, oTask511, oTask516, oTask551, oTask552, oTaskDetalle });

                        //Se completan los datos a llenar
                        fn_AsignarDatosCorrectos(oPedimento);

                        bool bRes;
                        //Se valida el tipo de obtencion de datos pedimentos
                        if (objPedimento.iTipoConsulta == 1 || objPedimento.iTipoConsulta == 2 || objPedimento.iTipoConsulta == 4 || objPedimento.iTipoConsulta == 5)
                        { //proceso ws, Ford y consulta detalle subReferencia
                            //Se guarda la informacion
                            bRes = fn_GuardarInfoPedimento(oPedimento);
                        }
                        else
                        {//Solo se guardan los datos del pedimento que no afecten el trafico ya agregado
                            bRes = fn_GuardarInfoPedimentoInfo(oPedimento);
                        }

                        //Se guardan sus facturas y Guias
                        fn_GuardarFacturasPedimento(oPedimento);

                        //retorna respuesta
                        if (bRes == true)
                        {
                            objPedimento.iResultado = 1;
                            objPedimento.sMensaje = "Información consultada correctamente";
                        }
                        else
                        {
                            objPedimento.iResultado = 2;
                            objPedimento.sMensaje = "Ocurrio un error al consultar la informacion";
                        }
                    }
                    catch (Exception e)
                    {
                        //Se guarda el registro de consulta
                        fn_GuardarRegistroConsulta(oPedimento.iIdPedimento);
                        objPedimento.iResultado = 2;
                        objPedimento.sMensaje = "Error al consultar información: "+ e;
                    }
                }
                else
                {
                    //Se guarda el registro de consulta
                    fn_GuardarRegistroConsulta(oPedimento.iIdPedimento);
                    objPedimento.iResultado = 2;
                    objPedimento.sMensaje = "Error al consultar información: Pedimentos no pagados";
                }
            }                       
        }
        catch (Exception e)
        {
            // Agregar error al mensaje
            this.sMensaje = e.Message;
            this.sMensaje = "<hr> " + e.StackTrace;
            this.iResultado = 2;
            Console.WriteLine("Error:" + e.Message);
        }
    }

    /// <summary>
    /// Método para guardar el registro que se consulto el pedimento pero no se encontro
    /// </summary>
    /// <param name="iIdPedimento"></param>
    private void fn_GuardarRegistroConsulta(int iIdPedimento)
    {
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        //Se crea la consulta a ejecutar
        string sQuery = "UPDATE TOP(1) tLogConsultaDetallePedimento set fecha=getdate(),idEstatus=3 WHERE idPedimento="+iIdPedimento;
        //Se ejecuta la consulta
        string sRes = objConexion.ejecutarComando(sQuery);
    }

    /// <summary>
    /// Método para consultar informacion de los pedimentos que no se 
    /// consultaron en su tiempo, y ya cuentan con una cuenta de gastos
    /// </summary>
    /// <param name="objPedimento"></param>
    public string[] fn_ConsultaPedimentosRezagados(int iIdPedimento)
    {
        string[] sResultado = new string[2];
        Conexion oConexion;
        this.iResultado = 1;
        try
        {
            //Se declara una conexion a base de datos
            oConexion = new Conexion();

            //Se declara una lista de pedimentos a los cuales se van a actualizar
            List<Pedimento> lstPedimentos = new List<Pedimento>();
            DataTable dtbPedimentos = new DataTable();

            //Se consulta una lista de las subreferencias que tienen estatus 1 o 4 para ser consultadas en Global site
            string[] arrNombreColumnas = { "iIdPedimento", "sAduana", "sPatente", "sPedimento", "sFechaAlta", "iIdReferencia", "sInstancia" };
            string sRes = oConexion.generarSP("pa_SOConsultaPedimento", 0);
            oConexion.agregarParametroSP("@idPedimento", SqlDbType.BigInt, iIdPedimento.ToString());
            dtbPedimentos = oConexion.ejecutarProcRegistroMultiplesData();
            lstPedimentos = (from DataRow fila in dtbPedimentos.Rows
                             select new Pedimento()
                             {
                                 iIdPedimento = int.Parse(fila[0].ToString()),
                                 sAduana = fila[1].ToString(),
                                 sPatente = fila[2].ToString(),
                                 sPedimento = fila[3].ToString(),
                                 sFechaAlta = fila[4].ToString(),
                                 iIdReferencia = int.Parse(fila[5].ToString()),
                                 sInstancia = fila[6].ToString()
                             }).ToList();

            // Validar halla informacion
            if (lstPedimentos == null || !lstPedimentos.Any())
            {
                sResultado[0] = "0";
                sResultado[1] = "0";
                return sResultado;
            }

            //Se recorre el listado de los pedimentos
            foreach (Pedimento oPedimento in lstPedimentos)
            {
                //Usuario y contraseña para el webservice
                oPedimento.sUsuario = sUser;
                oPedimento.sPassword = sPass;
                //Se valida que exista informacion para poder obtener informacion faltante
                if (oPedimento.fn_PedimentosAbiertosPagados(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()))
                {
                    try
                    {
                        //Se ejecutan tareas asincronicas para obtener los datos 
                        oTask501 = new Task(() => oPedimento.fn_ObtenerDatos501(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask501.Start();
                        oTask502 = new Task(() => oPedimento.fn_ObtenerDatos502(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask502.Start();
                        oTask503 = new Task(() => oPedimento.fn_ObtenerDatos503(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask503.Start();
                        oTask504 = new Task(() => oPedimento.fn_ObtenerDatos504(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask504.Start();
                        oTask505 = new Task(() => oPedimento.fn_ObtenerDatos505(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask505.Start();
                        oTask506 = new Task(() => oPedimento.fn_ObtenerDatos506(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask506.Start();
                        oTask507 = new Task(() => oPedimento.fn_ObtenerDatos507(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask507.Start();
                        //oTask510 = new Task(() => oPedimento.fn_ObtenerDatos510(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        //oTask510.Start();
                        //oTask511 = new Task(() => oPedimento.fn_ObtenerDatos511(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        //oTask511.Start();
                        //oTask551 = new Task(() => oPedimento.fn_ObtenerDatos551(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        //oTask551.Start();
                        oTask552 = new Task(() => oPedimento.fn_ObtenerDatos552(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask552.Start();
                        //oTaskDetalle = new Task(() => oPedimento.fn_ObtenerDatosDetalle(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        //oTaskDetalle.Start();

                        //Se espera a que terminen todas las tareas
                        Task.WaitAll(new Task[] { oTask501, oTask502, oTask503, oTask504, oTask505, oTask506, oTask507, //oTask510, oTask511, oTask551,
                                                                                                                        oTask552 });

                        //Se completan los datos a llenar
                        fn_AsignarDatosCorrectos(oPedimento);

                        if (fn_GuardarInfoPedimentoInfo(oPedimento))
                        {
                            sResultado[0] = "1";
                            sResultado[1] = oPedimento.dFechaPago;
                        }
                        else
                        {
                            sResultado[0] = "0";
                            sResultado[1] = "1";
                        }
                        
                    }
                    catch
                    {
                        //Se guarda el registro de consulta
                        fn_GuardarRegistroConsulta(oPedimento.iIdPedimento);
                        sResultado[0] = "0";
                        sResultado[1] = "0";
                    }
                }
                else
                {
                    //Se guarda el registro de consulta
                    fn_GuardarRegistroConsulta(oPedimento.iIdPedimento);
                    sResultado[0] = "0";
                    sResultado[1] = "0";
                }
            }
        }
        catch
        {
            sResultado[0] = "0";
            sResultado[1] = "0";
        }
        return sResultado;
    }
    #endregion


    #region fn_ActualizarPedimentosDesdeGlobalSAAIFord
    /// <summary>
    /// Método para actualizar los pedimentos desde WS
    /// </summary>
    public void fn_ActualizarPedimentosDesdeGlobalSAAIFord()
    {
        Conexion oConexion;
        this.iResultado = 1;
        // Almacenar tiempo inicial
        this.oStop = Stopwatch.StartNew();
        this.oStop.Start();
        try
        {
            //Se declara una conexion a base de datos
            oConexion = new Conexion();

            //Se declara una lista de pedimentos a los cuales se van a actualizar
            lstPedimentosThread = new List<Pedimento>();
            lstPedimentosNoEncontrados = new List<Pedimento>();

            //Se consulta una lista de las subreferencias que tienen estatus 1 o 4 para ser consultadas en Global site
            string[] arrNombreColumnas = { "iIdPedimento", "sAduana", "sPatente", "sPedimento", "sFechaAlta", "iIdReferencia", "sInstancia" };
            this.iPedPorConsultar = 2000;
            string sQuery = "EXEC pa_IniciarConsultaPedimentoFORD";
            oConexion.ejecutaRecuperaObjetoLista(sQuery, arrNombreColumnas, lstPedimentosThread);

            // Validar halla informacion
            if (lstPedimentosThread == null || lstPedimentosThread.Count == 0)
            {
                iResultado = 0;
                this.sMensaje = "Consulta mal configurada";
                fn_ConsultaTerminadaFord(this);
                return;
            }

            bConsultando = 1;
            //Se recorre el listado de los pedimentos
            foreach (Pedimento oPedimento in lstPedimentosThread)
            {
                //Usuario y contraseña para el webservice
                oPedimento.sUsuario = "GSW.Queretaro";
                oPedimento.sPassword = "31@10X2s";
                if (bConsultando != 1)
                    break;
                //Se valida que exista informacion para poder obtener informacion faltante
                if (oPedimento.fn_PedimentosAbiertosPagados(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()))
                {
                    try
                    {
                        //Se ejecutan tareas asincronicas para obtener los datos
                        oTask501 = new Task(() => oPedimento.fn_ObtenerDatos501(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask501.Start();
                        
                        oTask506 = new Task(() => oPedimento.fn_ObtenerDatos506(oPedimento, new GlobalSAAIWEB_RegistrosSAAIM3()));
                        oTask506.Start();
                        
                        //Se espera a que terminen todas las tareas
                        //Task.WaitAll(new Task[] { oTask505, oTask506, oTask507, oTask510, oTask511, oTask551, oTaskDetalle });
                        Task.WaitAll(new Task[] { oTask506, oTask501 });

                        //Se crea una tupla CORRECTA
                        this.sHtml += "<tr style='border: 1px solid black;'><td style='border: 1px solid black; padding: 4px;'>" +
                                            oPedimento.sAduana + "-" + oPedimento.sPatente + "-" + oPedimento.sPedimento + "</td>" +
                                    "<td style='border: 1px solid black;  padding: 4px; color: blue'>Consultado</td></tr>";
                        this.iPedConsultados++;
                    }
                    catch (Exception e)
                    {
                        //Se crea una tupla de ERROR
                        this.sHtml += "<tr style='border: 1px solid black;'><td style='border: 1px solid black; padding: 4px;'>" +
                                        oPedimento.sAduana + "-" + oPedimento.sPatente + "-" + oPedimento.sPedimento + "</td>" +
                                "<td style='border: 1px solid black;  padding: 4px; color: red'>Error</td></tr>";
                    }

                }
                else
                {
                    //Se crea una tupla de NO ENCONTRADO
                    this.sHtml += "<tr style='border: 1px solid black;'><td style='border: 1px solid black; padding: 4px;'>" +
                                        oPedimento.sAduana + "-" + oPedimento.sPatente + "-" + oPedimento.sPedimento + "</td>" +
                                "<td style='border: 1px solid black;  padding: 4px; color: orange'>No encontrado</td></tr>";
                }
            }

            //Se ejecuta el método para terminar la ejecución
            fn_ConsultaTerminadaFord(this);
        }
        catch (Exception e)
        {
            // Agregar error al mensaje
            this.sMensaje = e.Message;
            this.sMensaje = "<hr> " + e.StackTrace;
            this.iResultado = 0;
            fn_ConsultaTerminadaFord(this);
        }
    }
    #endregion

    #region fn_ConsultaTerminadaFord
    /// <summary>
    /// Método para gurdar los datos de los pedimentos
    /// </summary>
    /// <param name="oPedimento"></param>
    public void fn_ConsultaTerminadaFord(Pedimento oPedimento)
    {
        //Se declara una conexion a base de datos
        Conexion oConexion = new Conexion();
        //Convertir lista de objetos a DataTable
        DataTable dtbCoves;
        DataTable dtbFacturas;
        DataTable dtbPedimentos;
        DataTable dtbPedimentosNoEncontrados;
        //Se crea un objeto Tuple para convertir varias tablas con un listado
        Tuple<DataTable, DataTable, DataTable> objTuple;

        //Se llama el método para obtener los DataTables de los pedimentos
        objTuple = fn_ObtenerDatatableVarias(this.lstPedimentosThread);

        //Se asignan los valores devueltos del objeto Tuple
        dtbPedimentos = objTuple.Item1;
        dtbCoves = objTuple.Item2;
        dtbFacturas = objTuple.Item3;
        string sRes = "";
        // Terminar conteo
        this.oStop.Stop();

        //Valida que la tabla contenga tuplas
        if (dtbPedimentos.Rows.Count != 0)
        {
            // Guardar en base de datos
            sRes = oConexion.bulkTablaGenericoVarias("pa_ActualizarPedimentosVarios_prueba", "@dtbPedimentos", "@dtbCoves", "@dtbFacturas", dtbPedimentos, dtbCoves, dtbFacturas);

        }

        //Convertir a tabla los pedimentos no encontrados
        dtbPedimentosNoEncontrados = fn_ObtenerDatatableNoEncontrados(this.lstPedimentosNoEncontrados);
        oConexion.bulkTablaGenerico("pa_ActualizarPedimentosNoEncontrados", "@dtbPedimentos", dtbPedimentosNoEncontrados);
        // Terminar conteo
        this.oStop.Stop();

        // Enviar correo 
        //Email objEmail = new Email("Consulta pedimento Ford");
        //objEmail.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.Normal);
        //objEmail._AddTo("Yessica.Torres@nadglobal.com");
        //objEmail._AddCC("Yessica.Torres@nadglobal.com");
        //// Verificar si hubo error
        //if (this.iResultado != 1)
        //{
        //    string sHtml = "<html>";
        //    sHtml += "<h2>Error en la consulta de los pedimentos</h2>";
        //    sHtml += "<hr> <h4>Resumen de los pedimentos (" + this.iPedConsultados + "/" + this.lstPedimentosThread.Count + "):<h4>";
        //    sHtml += "<table style='border: 1px solid black;'>";
        //    sHtml += this.sHtml;
        //    sHtml += "</table>";
        //    sHtml += "<hr> <h4 style='color:red;'>Error: " + this.sMensaje + "</h4>";
        //    sHtml += "<hr> Tiempo invertido: " + (this.oStop.ElapsedMilliseconds) + "ms";
        //    sHtml += "</html>";
        //    objEmail._AddBody(sHtml);
        //}
        //else
        //{
        //    string sHtml = "<html>";
        //    sHtml += "<h2>Consulta completada correctamente</h2>";
        //    sHtml += "<hr> <h4>Resumen de los pedimentos (" + this.iPedConsultados + "/" + this.lstPedimentosThread.Count + "):<h4>";
        //    sHtml += "<table style='border: 1px solid black;'>";
        //    sHtml += this.sHtml;
        //    sHtml += "</table>";
        //    sHtml += "<hr> Tiempo invertido: " + (this.oStop.ElapsedMilliseconds) + "ms  ";
        //    sHtml += "<hr> Tiempo invertido: " + sRes + "";
        //    sHtml += "</html>";
        //    objEmail._AddBody(sHtml);
        //}
        // Poner resultado en dos para que no vuelva a entrar
        this.iResultado = 2;
        //objEmail.sendMail();
    }
    #endregion

}

