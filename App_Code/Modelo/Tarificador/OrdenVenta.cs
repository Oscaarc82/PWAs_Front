using iTextSharp.text;
using iTextSharp.text.pdf;
using OfficeOpenXml;
using Org.BouncyCastle.Asn1;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de OrdenVenta
/// </summary>
public class OrdenVenta
{

    #region Atributos
    public string sDialog { get; set; }
    public decimal dAnticipoGastos { get; set; }
    public decimal dAnticipoImpuestos { get; set; }
    public bool bGenerar { get; set; }
    public int iIdOrdenVenta { get; set; }
    public int iIdFolioTransitorio { get; set; }
    public string sFolioTransitorio { get; set; }
    public string sTipoOrden { get; set; }
    public string sMoneda { get; set; }
    public double dTipoCambio { get; set; }
    public double dIvaTimbrado { get; set; }    
    public string sFolioOrdenVenta { get; set; }
    public string sFolioSunSystem { get; set; }
    public string sFolio { get; set; }
    public string sIdioma { get; set; }
    public bool bTimbrada { get; set; }
    public List<string> lstItemsFiltrado { get; set; }
    public int iTipoFiltrado { get; set; }
    public string sLinkPDF { get; set; }
    public bool bGenerandoPDF { get; set; }
    public bool bEnviar { get; set; }
    public bool bEliminar { get; set; }
    public string sNombreArchivo { get; set; }
    public string sNombrePDF { get; set; }
    public string sNombreXML { get; set; }
    public int iResultado { get; set; }
    public string sMensaje { get; set; }
    public int iIdUsuario { get; set; }
    public int iIdEncargado { get; set; }
    public decimal dTasaIva { get; set; }
    public List<string> lstSubreferencias { get; set; }
    public List<OrdenVenta> lstOrdenes { get; set; }
    public string sHTML_Filtros { get; set; }
    public string sHTML_TabHead { get; set; }
    public string sHTML_TabBody { get; set; }
    public string sCuentaGastos { get; set; }
    public bool bDesglosarIva { get; set; }
    public int iOficina { get; set; }
    public string sSubreferencias { get; set; }
    public int iIdMoneda { get; set; }
    public int iIdIva { get; set; }
    public int iIdOficina { get; set; }
    public string sOficina { get; set; }
    public int iIdSubreferencia { get; set; }
    public string sIdAduana { get; set; }
    public string sRutaPDF { get; set; }
    public string sRutaXML { get; set; }
    public string sRutaS3 { get; set; }
   
    //Encabezado
    public string sNombreComitente { get; set; }
    public string sCalleComitente { get; set; }
    public string sNumeroExtComitente { get; set; }
    public string sCodigoPostalComitente { get; set; }
    public string sCiudadComitente { get; set; }
    public string sColoniaComitente { get; set; }
    public string sMunicipioComitente { get; set; }
    public string sRFCComitente { get; set; }
    public string sCodigoOficinaFacturacion { get; set; }
    public string sRutaLogoNAD { get; set; }
    // Sector A
    public string sSectorA { get; set; }
    public string sNombreCliente { get; set; }
    public string sRFC { get; set; }
    public string sCalle { get; set; }
    public string sNoInterior { get; set; }
    public string sNoExterior { get; set; }
    public string sColonia { get; set; }
    public string sCiudad { get; set; }
    public string sPais { get; set; }
    public string sCP { get; set; }
    public string sClaveCliente { get; set; }
    public string sUsoCFDI { get; set; }
    public string sEstado { get; set; }
    public string sMunicipio { get; set; }
    // Sector B
    public string sSectorB { get; set; }
    public string sRefOperativa { get; set; }
    public string sRefAdministrativa { get; set; }
    public string sTipoOperacion { get; set; }
    public string sAduana { get; set; }
    public string sClaveAduana { get; set; }
    public string sRecibidaPor { get; set; }
    public string sEmbarqueMaster { get; set; }
    public string sEmbarqueHouse { get; set; }
    public string sFecha { get; set; }
    // Sector C
    public string sSectorC { get; set; }
    public string sObservaciones { get; set; }
    public string sPedimento { get; set; }
    public string sFacturas { get; set; }
    public string sPlantaDestino { get; set; }
    // Sector D
    public string sSectorD { get; set; }
    public string sMarca { get; set; }
    public string sBulto { get; set; }
    public string sClase { get; set; }
    public string sDescripcion { get; set; }
    public string sPesoBruto { get; set; }
    public string sUMPesoBruto { get; set; }
    // Sector E
    public string sSectorE { get; set; }
    public DataTable dtbSectorE { get; set; }
    public decimal dTotalImporte { get; set; }
    public decimal dTotalIva { get; set; }
    public decimal dTotalRetencion { get; set; }
    public decimal dtotalFinal { get; set; }
    public string sTablaSectorE { get; set; }
    public bool bAplicaGastos { get; set; }
    public bool bAplicaImpuestos { get; set; }
    public bool bAplicaHonorarios { get; set; }
    public bool bAplicaTimbrado { get; set; }
    public decimal dAnticipos { get; set; }
    public decimal dTotalAjustado { get; set; }
    public string sDatosOV { get; set; }

    // Sector F
    public string sSectorF { get; set; }
    public string sValorAduanas { get; set; }
    public string sGastos { get; set; }
    public string sImpuestosPagados { get; set; }
    public string sImpuestosAfianzados { get; set; }
    public string sTablaSectorF { get; set; }
    public string sSectorF2 { get; set; }
    public string sHistoricoOV { get; set; }
    public DataTable dt_DetalleOrdenV;
    // sector G
    public string sSectorG { get; set; }
    public DataTable dtbAddenda { get; set; }
    public List<List<string>> lstDatosAddenda { get; set; }
    public string sNombreSolicitante { get; set; }
    public string sCorreoSolicitante { get; set; }
    public string sRuta { get; set; }
    public string sExtension { get; set; }
    public string sMetodoPago { get; set; }
    public string sPeriodo { get; set; }
    public int iIdEstatusOV { get; set; }
    public string sEstatusOV { get; set; }
    public bool bAplicaFactura { get; set; }

    public string sCFDI { get; set; }
    public int iAplicaGH { get; set; }
    public bool bRutaWS { get; set; }

    #endregion

    bool bAjusteDecimales;
    public OrdenVenta()
    {
        bAjusteDecimales = true; // Se encuentra desactivado hasta que se libere el proceso.
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    #region Consulta de datos

    public void fn_BuscarOVReferencia(OrdenVenta objOrdenVenta)
    {
        try
        {
            Conexion objConexion = new Conexion();
            string sQuery = @"SELECT idOrdenVenta
                              FROM tOrdenVenta
                              WHERE idFolioTransitorio in (SELECT idFolioTransitorio
							                              FROM tFolioTransitorioSubReferencia
							                              WHERE idSubReferencia=(SELECT idSubReferencia
												                                 FROM tSubReferencia
												                                 WHERE refOperativa='" + objOrdenVenta.sRefOperativa + @"'
													                             )
							                              )";
            List<string> sRes;
            int numeroParseado;
            sRes = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
            //Si el procedimiento se generó correctamente
            if (sRes[0] == "1")
            {
                if (int.TryParse(sRes[1], out numeroParseado))
                {
                    sRes.RemoveAt(0);
                    objOrdenVenta.sObservaciones = string.Join(",", sRes);
                    objOrdenVenta.iResultado = 1;
                    objOrdenVenta.sMensaje = "Se ha consultado correctamente la información";
                }
                else
                {
                    objOrdenVenta.iResultado = 0;
                    objOrdenVenta.sMensaje = "La referencia no cuenta con Orden de Venta";
                }
            }
            else
            {
                objOrdenVenta.iResultado = 0;
                objOrdenVenta.sMensaje = "Ha ocurrido un error al consultar la información";
            }
        }
        catch (Exception ex)
        {
            objOrdenVenta.iResultado = 0;
            //objOrdenVenta.sMensaje = ex.Message;
            objOrdenVenta.sMensaje = "La referencia aún  no cuenta con Folio Transitorio, ni Ordenes de Venta";
        }
    }

    public DataTable fn_ObtenerInformacionOrdenes(OrdenVenta objOrden)
    {
        // Instancia la clase de conexion
        Conexion objConexion = new Conexion();
        // Query para traer los estatus
        string sQuery = "SELECT DISTINCT " +
                        "    (SELECT CASE WHEN ctov.nombre = 'Consultoria' THEN 'Honorarios' ELSE ctov.nombre END FROM cTipoOrdenVenta ctov WHERE ctov.idTipoOrdenVenta = tov.idTipoOrdenVenta), " +
                        "    (SELECT cof.oficina FROM cOficinaFacturacion cof WHERE cof.idOficinaFacturacion = tov.idOficina), " +
                        "    (SELECT cm.cveMoneda FROM cMoneda cm WHERE cm.idMoneda = tov.idMoneda), " +
                        "    CASE WHEN tov.desglosarIva = 1 THEN 'Si' ELSE 'No' END, " +
                        "    tov.tipoCambio, " +
                        "    tov.timbrada, " +
                        "	 tov.idLenguaje " +
                        "FROM " +
                        "    tOrdenVenta tov " +
                        "WHERE " +
                        "    tov.idFolioTransitorio = " + objOrden.iIdFolioTransitorio + " " +
                        "    AND tov.idEstatus NOT IN (5, 7, 10) ";
        // Obtener la informacion en un datatable
        DataTable dtbOrdenesInfo = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        // Retornar la datable
        return dtbOrdenesInfo;
    }

    /// <summary>
    /// Obtener los filtros de los estatus de la subreferencia
    /// </summary>
    public void fn_ObtenerFiltros(OrdenVenta objOrden)
    {
        // Instancia a la clase de conexion
        Conexion objConexion = new Conexion();
        // Query para traer los estatus
        string sQuery = "SELECT DISTINCT ce.estatus, ce.color " +
                        "FROM " +
                        "    tOrdenVenta tor " +
                        "    INNER JOIN " +
                        "    cEstatusOrdenVenta ce " +
                        "    ON tor.idEstatus = ce.idEstatusOrdenVenta";
        //String donde se guardará el resultado
        string sHTML = "<div class='container-fluid'><div class='col-lg-11 col-md-11 col-xm-12'>";
        // Construir los combos
        DataTable dtbColoresFiltro = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        //Por cada row se crea un botón
        foreach (DataRow oRow in dtbColoresFiltro.Rows)
        {
            sHTML += "<button type='button' id='hbtnFiltro" + oRow[0].ToString().Replace(" ", string.Empty) + "' class='btn btn-default btn-sm input-sm' " +
                        " onclick='javascript:fn_FiltrarTabla(\"" + oRow[0].ToString() + "\", event)'>" +
                        "<span class='fa fa-circle' style='color:" + oRow[1].ToString() + "; font-size: 18px;'></span>&nbsp;" + oRow[0].ToString() + "</button>&nbsp;";
        }
        sHTML += "</div>";
        //Se agrega un boton adicional para filtrar
        string sBoton = "<div class='col-lg-1 col-md-1 col-xm-12'>" +
                        "<button type='button' id='hbtnAbrirDialogoFiltro' class='btn btn-greenS btn-sm'>Filtrar Ordenes</button>" +
                        "</div></div>";
        //Se valida si es produccion o pruebas
        string sRuta = HttpContext.Current.Request.Url.AbsoluteUri;
        //if (sRuta.Contains("/nadsi/"))
        //{
        //    objOrden.sHTML_Filtros = sHTML += sBoton;
        //}
        //else
        //{
        objOrden.sHTML_Filtros = "<div class='container-fluid'><div class='col-lg-12 col-md-12 col-xm-12 text-rigth'>" +
            "<button type='button' id='hbtnAbrirDialogoFiltro' class='btn btn-greenS btn-sm'>Filtrar Ordenes</button>" +
            "</div>";
        //}
    }

    /// <summary>
    /// Funcion para consultar la informacion de la orden para 
    /// posterior consulta
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    public void fn_ConsultarOrden(OrdenVenta objOrdenVenta)
    {
        // Instancia a la conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la informacion
        string sQuery = "SELECT " +
                        "    cto.tipoOrdenVenta AS sTipoOrden, " +
                        "    tov.idFolioTransitorio  AS iIdFolioTransitorio, " +
                        "    co.cveMoneda AS sMoneda, " +
                        "    tov.tipoCambio AS dTipoCambio, " +
                        "    tov.folioOrdenVenta AS sFolioOrdenVenta, " +
                        "    ci.idioma AS sIdioma, " +
                        "    tov.timbrada AS bTimbrada, " +
                        "    tov.desglosarIva AS bDesglosarIva, " +
                        "    tov.idOficina AS iOficina, " +
                        "    (SELECT iva FROM cIva WHERE idIva = tov.idIva) AS dTasaIva, " +
                        "    tov.lsSubreferencias AS sSubreferencias " +
                        "FROM " +
                        "    tOrdenVenta tov " +
                        "    INNER JOIN " +
                        "    cTipoOrdenVenta cto " +
                        "    ON tov.idTipoOrdenVenta = cto.idTipoOrdenVenta " +
                        "    INNER JOIN " +
                        "    cMoneda co " +
                        "    ON tov.idMoneda = co.idMoneda " +
                        "    INNER JOIN " +
                        "    cIdioma ci " +
                        "    ON tov.idLenguaje = ci.idIdioma " +
                        "WHERE " +
                        "    idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta;
        // Se realiza la consulta
        objConexion.ejecutaRecuperaObjeto<OrdenVenta>(sQuery, new string[] { "sTipoOrden",
                                                                             "iIdFolioTransitorio",
                                                                             "sMoneda",
                                                                             "dTipoCambio",
                                                                             "sFolioOrdenVenta",
                                                                             "sIdioma",
                                                                             "bTimbrada",
                                                                             "bDesglosarIva",
                                                                             "iOficina",
                                                                             "dTasaIva",
                                                                             "sSubreferencias" }, objOrdenVenta);
        // Obtener subreferencias del folio transitorio
        string[] arrSubReferencias = objOrdenVenta.sSubreferencias.Split(',');
        objOrdenVenta.lstSubreferencias = new List<string>();
        foreach (string s in arrSubReferencias)
            lstSubreferencias.Add(s);
    }

    public void fn_ConsultarFolioTransitorio(OrdenVenta objOrden)
    {
        Conexion objConexion = new Conexion();
        string sQuery = "SELECT TOP 1 " +
                        "    tov.idFolioTransitorio " +
                        "FROM " +
                        "     tOrdenVenta tov " +
                        "WHERE tov.idOrdenVenta = " + objOrden.iIdOrdenVenta;
        objConexion.ejecutaRecuperaObjeto<OrdenVenta>(sQuery, new string[] { "iIdFolioTransitorio" }, objOrden);
    }

    #region  OBTENER INFORMACION SECTORES
    /// 7 Metodos para obtener informacion
    /// de cada uno de los sectores que se
    /// muestran en las ordenes de venta

    /// <summary>
    /// Obtener la información correspondiente al encabezado que se agrega en el PDF de la proforma de Factura - Orden Venta.
    /// </summary>
    /// <param name="objOrdenVenta">Objeto de Orden de Venta para cargar la información.</param>
    private void fn_ObtenerSectorEncabezado(OrdenVenta objOrdenVenta)
    {
        // Asigna datos del comisionista para encabezado del PDF.
        objOrdenVenta.sNombreComitente = "NAD GLOBAL, S.A.DE C.V.";
        objOrdenVenta.sCalleComitente = "SINALOA";
        objOrdenVenta.sNumeroExtComitente = "14";
        objOrdenVenta.sCodigoPostalComitente = "15520";
        objOrdenVenta.sCiudadComitente = "CIUDAD DE MÉXICO";
        objOrdenVenta.sColoniaComitente = "PEÑÓN DE LOS BAÑOS";
        objOrdenVenta.sMunicipioComitente = "VENUSTIANO CARRANZA";
        objOrdenVenta.sRFCComitente = "NGL0712111M2";

        // Obtener logo a agregar.
        //        string sConsultaLogo = @"select logo as sRutaLogoNAD
        //                                        from tConfLogoCliente tclc
        //                                        where tclc.idAduana in (select ts.idAduana 
        //						                                        from tOrdenVenta tov 
        //						                                        inner join tFolioTransitorioSubReferencia tfts on tov.idFolioTransitorio = tfts.idFolioTransitorio
        //						                                        inner join tSubReferencia ts on tfts.idSubReferencia = ts.idSubReferencia
        //						                                        where tov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @"	
        //						                                        group by ts.idAduana )
        //                                        and tclc.idClienteContable in (select ts.idClienteContable 
        //						                                        from tOrdenVenta tov 
        //						                                        inner join tFolioTransitorioSubReferencia tfts on tov.idFolioTransitorio = tfts.idFolioTransitorio
        //						                                        inner join tSubReferencia ts on tfts.idSubReferencia = ts.idSubReferencia
        //						                                        where tov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @"		
        //						                                        group by ts.idClienteContable )
        //                                        and tclc.idClienteOperativo in (select ts.idClienteOperativo
        //						                                        from tOrdenVenta tov 
        //						                                        inner join tFolioTransitorioSubReferencia tfts on tov.idFolioTransitorio = tfts.idFolioTransitorio
        //						                                        inner join tSubReferencia ts on tfts.idSubReferencia = ts.idSubReferencia
        //						                                        where tov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @"		
        //						                                        group by ts.idClienteOperativo )";

        string sConsultaLogo = @"SELECT logo as sRutaLogoNAD
                                        FROM tConfLogoCliente tclc
                                        WHERE tclc.idClienteContable in (select ts.idClienteContable 
						                                        from tOrdenVenta tov 
						                                        inner join tFolioTransitorioSubReferencia tfts on tov.idFolioTransitorio = tfts.idFolioTransitorio
						                                        inner join tSubReferencia ts on tfts.idSubReferencia = ts.idSubReferencia
						                                        where tov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @"		
						                                        group by ts.idClienteContable )";
        // Instancia a la conexion
        Conexion objConexion = new Conexion();
        objConexion.ejecutaRecuperaObjeto<OrdenVenta>(sConsultaLogo, new string[] { "sRutaLogoNAD" }, objOrdenVenta);

        // Si no existe un logo configurado de usar el Logo de NAD.
        if (String.IsNullOrEmpty(objOrdenVenta.sRutaLogoNAD) || string.IsNullOrWhiteSpace(objOrdenVenta.sRutaLogoNAD))
        {
            objOrdenVenta.sRutaLogoNAD = HttpContext.Current.Server.MapPath("~/Styles/Imagenes/LogotipoBajaResolucion.jpg");
        }
        else
        {
            objOrdenVenta.sRutaLogoNAD = HttpContext.Current.Server.MapPath(objOrdenVenta.sRutaLogoNAD);
        }
    }

    /// <summary>
    /// Metodo para obtener la información del sector A
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_ObtenerSectorA(OrdenVenta objOrdenVenta)
    {
        // Instancia a la conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la informacion
        string sQuery =
            "SELECT " +
            "    tc.nomCliente AS sNombreCliente, " +
            "    isnull(rfcGenericoCE,tc.rfc) AS sRFC, " + // Para los clientes extranjeros va a usar el RFC Generico y para el resto el RFC.
            "    tc.calle AS sCalle, " +
            "    tc.noInterior AS sNoInterior, " +
            "    ' ' + tc.noExterior AS sNoExterior, " +
            "    tc.colonia AS sColonia, " +
            "    (SELECT nomCiudad FROM cCiudad cc WHERE cc.idCiudad = tc.idCiudad) AS sCiudad, " +
            "    (SELECT nomPais FROM cPais cp WHERE cp.idPais = tc.idPais) AS sPais, " +
            "    tc.codPostal AS sCP, " +
            "    (SELECT folioTransitorio FROM tFolioTransitorio WHERE idFolioTransitorio =  " + objOrdenVenta.iIdFolioTransitorio + ") AS sFolioTransitorio," +
            "    tc.claveCliente as sClaveCliente, " +
            "    cfdi.cveCFDI as sUsoCFDI, " +
            "    ce.nomEstado as sEstado, " +
            "    municipio as sMunicipio " +
            "FROM " +
            "    tCliente tc " +
            "    left join cCFDI cfdi on tc.idCFDI = cfdi.idCFDI " +
            "    left join cEstado ce on tc.idEstado = ce.idEstado " +
            "WHERE " +
            "    idCliente = (SELECT CASE WHEN idClienteSecundario IS NULL THEN idCliente ELSE idClienteSecundario END FROM tFolioTransitorio WHERE idFolioTransitorio =  " + objOrdenVenta.iIdFolioTransitorio + ")";
        // Se realiza la consulta
        objConexion.ejecutaRecuperaObjeto<OrdenVenta>(sQuery, new string[] { "sNombreCliente",
                                                                             "sRFC",
                                                                             "sCalle",
                                                                             "sNoInterior",
                                                                             "sNoExterior",
                                                                             "sColonia",
                                                                             "sCiudad",
                                                                             "sPais",
                                                                             "sCP",
                                                                             "sFolioTransitorio",
                                                                             "sClaveCliente",
                                                                             "sUsoCFDI",
                                                                             "sEstado",
                                                                             "sMunicipio" }, objOrdenVenta);
        // Capitalizar
        System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase((String.IsNullOrEmpty(objOrdenVenta.sNombreCliente) ? "" : objOrdenVenta.sNombreCliente).ToLower());
        System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase((String.IsNullOrEmpty(objOrdenVenta.sCalle) ? "" : objOrdenVenta.sCalle).ToLower());
        System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase((String.IsNullOrEmpty(objOrdenVenta.sColonia) ? "" : objOrdenVenta.sColonia).ToLower());
        System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase((String.IsNullOrEmpty(objOrdenVenta.sPais) ? "" : objOrdenVenta.sPais).ToLower());
    }

    /// <summary>
    /// Metodo para obtener la informacion del sector B
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_ObtenerSectorB(OrdenVenta objOrdenVenta)
    {
        // Instancia a la conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la informacion
        string sQuery =
            "SELECT " +
            "    ts.refOperativa AS sRefOperativa, " +
            "    ts.refAdministrativa AS sRefAdministrativa," +
            "    (SELECT cto.tipoOperacion FROM cTipoOperacion cto WHERE idTipoOperacion = ts.idTipoOperacion) AS sTipoOperacion, " +
            "    (CASE WHEN " +
            "        (SELECT aduana FROM tOrdenVenta WHERE idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + ") IS NOT NULL " +
            "    THEN " +
            "        (SELECT DISTINCT aduana FROM tOrdenVenta WHERE idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + ") " +
            "    ELSE " +
            "        (SELECT DISTINCT ca.denominacion FROM cAduana ca WHERE idAduana = ts.idAduana) " +
            "    END) AS sAduana, " +
            "    (CASE WHEN " +
            "        (SELECT talonAdjunto FROM tOrdenVenta WHERE idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + ") IS NOT NULL " +
            "    THEN " +
            "        (SELECT talonAdjunto FROM tOrdenVenta WHERE idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + ") " +
            "    ELSE " +
            "        (SELECT ca.aduana FROM cAduana ca WHERE idAduana = ts.idAduana) " +
            "    END) AS sClaveAduana, " +
            "    tsra.barco as sRecibidaPor, tsra.embarqueMaster AS sEmbarqueMaster, tsra.embarqueHouse AS sEmbarqueHouse " +
            "FROM " +
            "    tSubReferencia ts " +
            "    left join tSubReferenciaAdicional tsra on ts.idSubReferencia = tsra.idSubReferencia " +
            "WHERE ts.idSubReferencia = (";
        // Comprobar si lleva filtrado
        if (objOrdenVenta.iTipoFiltrado != 0 && !(lstItemsFiltrado == null || lstItemsFiltrado.Count == 0))
        {
            if (objOrdenVenta.iTipoFiltrado == 1) //  Aduana
            {
                sQuery += @"SELECT TOP 1 tsr.idSubReferencia 
                                FROM tFolioTransitorioSubReferencia tfts 
                                     JOIN
                                     tSubReferencia tsr
                                     ON tfts.idSubReferencia = tsr.idSubReferencia 
                                WHERE tsr.idAduana = " + objOrdenVenta.lstItemsFiltrado[0];
            }
            else // Subreferencia
            {
                sQuery += @"SELECT TOP 1 tsr.idSubReferencia 
                                FROM tFolioTransitorioSubReferencia tfts 
                                     JOIN
                                     tSubReferencia tsr
                                     ON tfts.idSubReferencia = tsr.idSubReferencia 
                                WHERE tsr.idSubReferencia = " + objOrdenVenta.lstItemsFiltrado[0];
            }
        }
        else
        {
            sQuery += @"SELECT TOP 1 tsr.idSubReferencia 
                                FROM tFolioTransitorioSubReferencia tfts 
                                     JOIN
                                     tSubReferencia tsr
                                     ON tfts.idSubReferencia = tsr.idSubReferencia 
                                WHERE tfts.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio;
        }
        sQuery += ")";
        // Se realiza la consulta
        objConexion.ejecutaRecuperaObjeto<OrdenVenta>(sQuery, new string[] { "sRefOperativa",
                                                                             "sRefAdministrativa",
                                                                             "sTipoOperacion",
                                                                             "sAduana",
                                                                             "sClaveAduana",
                                                                             "sRecibidaPor",
                                                                             "sEmbarqueMaster",
                                                                             "sEmbarqueHouse"}, objOrdenVenta); ;
        // Query obtener informacion relacionada a la orden de venta
        sQuery = @"select case when cuentaGastos is null or cuentaGastos = '' 
                    then 'CTA' + 'PENDIENTE' else cuentaGastos end as sCuentaGastos,
                    FORMAT(GETDATE(), 'dd/MM/yyyy hh:mm:ss') as sFecha,
                    isnull(cof.codigo, '') as sCodigoOficinaFacturacion,
                    tov.folioOrdenVenta AS sFolioOrdenVenta
                    from tOrdenVenta tov
                    left join coficinafacturacion cof on tov.idOficina = cof.idOficinaFacturacion
                    WHERE tov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta;

        // Se realiza la consulta
        objConexion.ejecutaRecuperaObjeto<OrdenVenta>(sQuery, new string[] { "sCuentaGastos",
                                                                             "sFecha",
                                                                             "sCodigoOficinaFacturacion",
                                                                             "sFolioOrdenVenta"}, objOrdenVenta);

    }

    /// <summary>
    /// Metodo para obtener la informacion del sector C
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_ObtenerSectorC(OrdenVenta objOrdenVenta)
    {
        // Instancia a la conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la informacion
        string sQuery =
            "SELECT DISTINCT " +
            "    (SELECT distinct observaciones FROM tOrdenVenta WHERE idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + ") AS sObservaciones, " +
            "    (CASE WHEN " +
            "            (SELECT pedimento FROM tOrdenVenta WHERE idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + ") IS NULL" +
            "        THEN " +
            "       RIGHT(YEAR(tsr.fechaAlta),2)+'-'+(SELECT LEFT(aduana,2) " +
            "       FROM cAduana " +
            "       WHERE idAduana = tp.idAduana) + " +
            "       '-' + " +
            "       (SELECT patente " +
            "       FROM cPatente " +
            "       WHERE idPatente = tp.idPatente) + " +
            "       '-' + " +
            "       tp.pedimento " +
            "      ELSE " +
            "            (SELECT pedimento FROM tOrdenVenta WHERE idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + ") " +
            "       END) AS sPedimento, " +
            "       ISNULL((SELECT cpf.nomPlanta FROM cPlantaFacturable cpf WHERE cpf.idPlantaFacturable = (SELECT tft.idPlanta FROM tFolioTransitorio tft WHERE tft.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + ")), 'NO APLICA') AS sPlantaDestino, " +
            "       tp.facturas AS sFacturas " +
            "FROM " +
            "    tPedimento tp " +
            "    RIGHT JOIN " +
            "    tSubReferencia tsr " +
            "    ON tp.idPatente = tsr.idPatente AND tp.idAduana = tsr.idAduana AND tp.pedimento = tsr.pedimento " +
            "    LEFT JOIN " +
            "    tSubReferenciaAdicional tsa " +
            "    ON " +
            "    tsr.idSubReferencia = tsa.idSubReferencia " +
            "WHERE tsr.idSubReferencia IN (SELECT tfts.idSubReferencia " +
            "                    FROM tFolioTransitorioSubReferencia tfts " +
            "                    WHERE tfts.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + " " +
            ")";
        // Se realiza la consulta
        DataTable dtbRes = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        // Recorrer datatable
        objOrdenVenta.sPedimento = String.Empty;
        objOrdenVenta.sObservaciones = String.Empty;
        string sPedimento = "";
        string sPedimento1 = "";
        List<string> lstPedimento = new List<string>();
        List<string> lstObservaciones = new List<string>();
        List<string> lstFacturas = new List<string>();
        foreach (DataRow objRow in dtbRes.Rows)
        {
            // Guardar observacion si no esta vacia
            if (!String.IsNullOrEmpty(objRow[0].ToString()))
            {
                if (!lstObservaciones.Contains(objRow[0].ToString()))
                {
                    lstObservaciones.Add(objRow[0].ToString());
                    objOrdenVenta.sObservaciones += objRow[0].ToString() + ", ";
                }
            }
            // Guardar pedimentos su bi esta vacio
            if (!String.IsNullOrEmpty(objRow[1].ToString()))
            {
                if (!lstPedimento.Contains(objRow[1].ToString()))
                {
                    lstPedimento.Add(objRow[1].ToString());
                    objOrdenVenta.sPedimento += objRow[1].ToString() + ", ";
                }
            }
            objOrdenVenta.sPlantaDestino = objRow[2].ToString();
            // Asignar Facturas.
            if (!String.IsNullOrEmpty(objRow[3].ToString()))
            {
                if (!lstFacturas.Contains(objRow[3].ToString()))
                {
                    lstFacturas.Add(objRow[3].ToString());
                    //objOrdenVenta.sFacturas += objRow[3].ToString() + ", ";
                }
            }

        }
        // Ajustar facturas a mostrar.
        if (lstFacturas.Count > 5)
        {
            objOrdenVenta.sFacturas = "VARIAS";
        }
        else
        {
            objOrdenVenta.sFacturas = String.Join(",", lstFacturas);
        }

        // Eliminar ultimos dos caracteres del pedimento
        objOrdenVenta.sPedimento = objOrdenVenta.sPedimento;
        // Si no contiene "No." 
        //if (!objOrdenVenta.sPedimento.Contains("No."))
        //    objOrdenVenta.sPedimento = " No." + objOrdenVenta.sPedimento;
        objOrdenVenta.sPedimento = objOrdenVenta.sPedimento.TrimEnd(' ');
        objOrdenVenta.sPedimento = objOrdenVenta.sPedimento.TrimEnd(',');
        //objOrdenVenta.sPedimento = objOrdenVenta.sPedimento.Split(',')[0];
        sPedimento = objOrdenVenta.sPedimento;
        // Comrpobar que no esten vacias las observaciones
        objOrdenVenta.sObservaciones = objOrdenVenta.sObservaciones.TrimEnd(' ');
        objOrdenVenta.sObservaciones = objOrdenVenta.sObservaciones.TrimEnd(',') + " ";
        // Facturas, retirar el ultimo espacio y punto y coma.
        objOrdenVenta.sFacturas = String.IsNullOrEmpty(objOrdenVenta.sFacturas) ? "" : objOrdenVenta.sFacturas;
        objOrdenVenta.sFacturas = objOrdenVenta.sFacturas.TrimEnd(' ');
        objOrdenVenta.sFacturas = objOrdenVenta.sFacturas.TrimEnd(',') + " ";
        if (objOrdenVenta.sObservaciones.Length > 250)
        {
            if (sPedimento.Length < 250)
                objOrdenVenta.sObservaciones = objOrdenVenta.sObservaciones.Substring(0, 250 - sPedimento.Length);
        }

        if (!objOrdenVenta.sObservaciones.Contains(sPedimento))
        {
            if (!objOrdenVenta.sObservaciones.Contains("PEDIMENTO"))
            {
                if (sPedimento.Length > 250)
                {
                    objOrdenVenta.sObservaciones = " PEDIMENTO No." + sPedimento;
                }
                else
                {
                    objOrdenVenta.sObservaciones = objOrdenVenta.sObservaciones + " PEDIMENTO No." + sPedimento;
                }
            }
            else
            {
                objOrdenVenta.sObservaciones = objOrdenVenta.sObservaciones + " No." + sPedimento;
            }
        }

        objOrdenVenta.sObservaciones = objOrdenVenta.sObservaciones.TrimEnd(' ');
        objOrdenVenta.sObservaciones = objOrdenVenta.sObservaciones.TrimEnd(',');

    }

    /// <summary>
    /// Metodo para obtener la informacion del sector D
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_ObtenerSectorD(OrdenVenta objOrdenVenta)
    {
        // Instancia a la conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la informacion
        string sQuery =
            @"SELECT ISNULL(SUM(pesoBruto),0) sPesoBruto,
	                ISNULL(SUM(bulto),0) sBulto
                FROM tPedimento tp
                where convert(varchar,tp.idAduana) + '-' + convert(varchar,tp.idPatente) + '-' + convert(varchar,tp.pedimento) in(
                    select convert(varchar,tsr.idAduana) + '-' + convert(varchar,tsr.idPatente) + '-' + convert(varchar,tsr.pedimento)
	                from tSubReferencia tsr
	                JOIN tFolioTransitorioSubReferencia tfts ON tsr.idSubReferencia = tfts.idSubReferencia
                WHERE tfts.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + "" +
             "  group by tsr.idAduana, tsr.idPatente, tsr.pedimento)";
        // Se realiza la consulta.
        objConexion.ejecutaRecuperaObjeto<OrdenVenta>(sQuery, new string[] { "sPesoBruto",
                                                                             "sBulto"}, objOrdenVenta);
        sQuery =
            "SELECT TOP 1 " +
            "    tp.marcaMercancia AS sMarca, " +
            "    LEFT(tp.claseMercancia,30) AS sClase, " +
            "    LEFT(tp.descripcionMercancia,30) AS sDescripcion " +
            "FROM " +
            "    tPedimento tp " +
            "WHERE " +
            "    CONVERT(VARCHAR, tp.idAduana)+CONVERT(VARCHAR, tp.idPatente)+CONVERT(VARCHAR, tp.pedimento) = " +
            "  (SELECT CONVERT(VARCHAR, ts.idAduana)+CONVERT(VARCHAR, ts.idPatente)+CONVERT(VARCHAR, ts.pedimento) " +
            "                    FROM tSubReferencia ts " +
            "                    WHERE idSubReferencia = (SELECT TOP 1 idSubReferencia " +
            "                                             FROM tFolioTransitorioSubReferencia " +
            "                                             WHERE idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + "))";
        // Se realiza la consulta
        objConexion.ejecutaRecuperaObjeto<OrdenVenta>(sQuery, new string[] { "sMarca",
                                                                             "sClase",
                                                                             "sDescripcion"}, objOrdenVenta);
    }

    /// <summary>
    /// Metodo para obtener informacion sector E
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_GenerarSectorE(OrdenVenta objOrdenVenta)
    {
        // Inicializa datatable del sector
        objOrdenVenta.dtbSectorE = new DataTable();
        // Se agregan las columnas del datatable
        objOrdenVenta.dtbSectorE.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("sServicios"),
            new DataColumn("sImporte"),
            new DataColumn("sIva"),
            new DataColumn("sRetencion"),
            new DataColumn("sTotal")
        });
    }

    /// <summary>
    /// Metodo para obtener informacion del sector f
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_ObtenerSectorF(OrdenVenta objOrdenVenta)
    {
        // Instancia a la conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la informacion
        string sQuery =
           @"SELECT TOP 1 
                SUM(tp.valorAduana) AS sValorAduanas, 
                SUM(tp.impPagados) AS sImpuestosPagados, 
                SUM(tp.impAfianzados) AS sImpuestosAfianzados 
            FROM 
                tPedimento tp 
                JOIN
                tSubReferencia tsr
                ON tp.idAduana = tsr.idAduana AND tp.idPatente = tsr.idPatente AND tp.pedimento = tsr.pedimento
            WHERE 
                tsr.idSubReferencia IN (SELECT tfts.idSubReferencia FROM tFolioTransitorioSubReferencia tfts WHERE tfts.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + ")";
        // Se realiza la consulta
        objConexion.ejecutaRecuperaObjeto<OrdenVenta>(sQuery, new string[] { "sValorAduanas",
                                                                             "sImpuestosPagados",
                                                                             "sImpuestosAfianzados" }, objOrdenVenta);
    }
    #endregion

    public void fn_ConvertirArchivo(OrdenVenta objOrdenVenta)
    {
        Byte[] bytes = File.ReadAllBytes(objOrdenVenta.sRuta);
        String file = Convert.ToBase64String(bytes);
        string sFolioOV = "";
        //Instanciamos clase de conexión
        Conexion oConexion = new Conexion();
        string sQuery = "SELECT folioOrdenVenta FROM tOrdenVenta WHERE idOrdenVenta=" + objOrdenVenta.iIdOrdenVenta;
        sFolioOV = oConexion.ejecutarConsultaRegistroSimple(sQuery)[1];
        //Generamos el SP
        string sRes = oConexion.generarSP("pa_GuardarArchivoOV", 0);
        //Creamos arreglo para guardar resultado del store
        string[] sResOut;
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {
            //Ejecutamos el procedimiento
            oConexion.agregarParametroSP("@idOrdenVenta", SqlDbType.Int, objOrdenVenta.iIdOrdenVenta.ToString());
            oConexion.agregarParametroSPBytes("@sCadenaB64", SqlDbType.VarBinary, bytes);
            oConexion.agregarParametroSP("@sExt", SqlDbType.VarChar, objOrdenVenta.sExtension.ToUpper());
            sResOut = oConexion.ejecutarProcOUTPUT_INT("@sResOut");
            if (sResOut[0] == "1")
            {
                if (sResOut[1] == "1") //insert
                {
                    SqlConnection conexion = new SqlConnection(ConfigurationManager.ConnectionStrings["DB_TIMBRADORConnectionString"].ConnectionString);
                    sQuery = "INSERT INTO vwDocumentos(folioNadsi,cadena,tipoDocumento,Fecha) VALUES(@folioNadsi,@cadena,@tipoDocumento,GETDATE())";
                    using (SqlCommand querySaveStaff = new SqlCommand(sQuery))
                    {
                        querySaveStaff.Connection = conexion;
                        querySaveStaff.Parameters.Add("@folioNadsi", SqlDbType.VarChar).Value = sFolioOV;
                        querySaveStaff.Parameters.Add("@cadena", SqlDbType.VarBinary).Value = bytes;
                        querySaveStaff.Parameters.Add("@tipoDocumento", SqlDbType.VarChar).Value = objOrdenVenta.sExtension.ToUpper();
                        conexion.Open();
                        querySaveStaff.ExecuteNonQuery();
                    }
                    conexion.Close();
                    //Se retorna el mensaje de éxito    
                    objOrdenVenta.iResultado = 1;
                }
                else //update
                {
                    SqlConnection conexion = new SqlConnection(ConfigurationManager.ConnectionStrings["DB_TIMBRADORConnectionString"].ConnectionString);
                    sQuery = "UPDATE vwDocumentos SET cadena=@cadena, tipoDocumento=@tipoDocumento, fecha=GETDATE() WHERE folioNadsi = @folioNadsi";
                    using (SqlCommand querySaveStaff = new SqlCommand(sQuery))
                    {
                        querySaveStaff.Connection = conexion;
                        querySaveStaff.Parameters.Add("@folioNadsi", SqlDbType.VarChar).Value = sFolioOV;
                        querySaveStaff.Parameters.Add("@cadena", SqlDbType.VarBinary).Value = bytes;
                        querySaveStaff.Parameters.Add("@tipoDocumento", SqlDbType.VarChar).Value = objOrdenVenta.sExtension.ToUpper();
                        conexion.Open();
                        querySaveStaff.ExecuteNonQuery();
                    }
                    conexion.Close();
                    //Se retorna el mensaje de éxito    
                    objOrdenVenta.iResultado = 1;
                }
            }
            else
            {
                //Se retorna mensaje de error
                objOrdenVenta.iResultado = 0;
            }
        }
    }

    private void fn_ObtenerInformacionAnticipo(OrdenVenta objOrdenVenta)
    {
        // Instancia clase conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la informacion
        string sQuery = @"SELECT 
	                        CASE WHEN ISNULL(ta.monedaOriginal, 'MXN') != (
		                        SELECT (SELECT cm.cveMoneda FROM cMoneda cm WHERE cm.idMoneda = tov.idMoneda)
		                        FROM tOrdenVenta tov
		                        WHERE tov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @"
	                        ) THEN -- Realizar conversion
		                        CASE WHEN ISNULL(ta.monedaOriginal, 'MXN') = 'MXN' THEN -- MXN -> USD
			                        ta.fGastosTerceros / ISNULL(ta.tipocambio, 1)
		                        ELSE -- USD -> MXN
			                        ta.fGastosTerceros * ISNULL(ta.tipocambio, 1)
		                        END
	                        ELSE -- No aplica conversion
		                        ta.fGastosTerceros
	                        END,  -- Obtener el monto en que se va a facturar
	                        CASE WHEN ISNULL(ta.monedaOriginal, 'MXN') != (
		                        SELECT (SELECT cm.cveMoneda FROM cMoneda cm WHERE cm.idMoneda = tov.idMoneda)
		                        FROM tOrdenVenta tov
		                        WHERE tov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @"
	                        ) THEN -- Realizar conversion
		                        CASE WHEN ISNULL(ta.monedaOriginal, 'MXN') = 'MXN' THEN -- MXN -> USD
			                        ta.montoTransaccion / ISNULL(ta.tipocambio, 1)
		                        ELSE -- USD -> MXN
			                        ta.montoTransaccion * ISNULL(ta.tipocambio, 1)
		                        END
	                        ELSE -- No aplica conversion
		                        ta.montoTransaccion
	                        END
                        FROM
	                        tAnticipo ta
                        WHERE
	                        ta.idSubreferencia IN (
		                        SELECT tftsr.idSubReferencia
								FROM tFolioTransitorioSubReferencia tftsr
								WHERE idFolioTransitorio=(SELECT tov.idFolioTransitorio
														  FROM tOrdenVenta tov
															WHERE tov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @" 
                              	                         )
                                )
";//
        // Se ejecuta la consulta
        List<string> lstAnticipo = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
        decimal dGastos = 0.00M;
        decimal dTotal = 0.00M;
        // Verifica que se halla consultado correctamente
        if (lstAnticipo[0] == "1" && lstAnticipo.Count > 1)
        {
            for (int i = 0; i < lstAnticipo.Count(); i++)
            {
                if (i > 0)
                {
                    if ((i % 2) == 0)
                    {
                        dTotal += decimal.Parse(lstAnticipo[i]);
                    }
                    else
                    {
                        dGastos += decimal.Parse(lstAnticipo[i]);
                    }
                }
            }
        }

        // Convierte el resultado a decimal
        objOrdenVenta.dAnticipoGastos = dGastos;
        objOrdenVenta.dAnticipoImpuestos = dTotal - dGastos;

        // Manda llamar a funcion que actualiza registros de anticipo
        objOrdenVenta.fn_ActualizarAnticipos(objOrdenVenta);
        // Verifica el tipo de orden de venta
        if (objOrdenVenta.sTipoOrden.Contains("G"))
        {
            objOrdenVenta.dAnticipos += objOrdenVenta.dAnticipoGastos;
        }
        if (objOrdenVenta.sTipoOrden.Contains("I"))
        {
            objOrdenVenta.dAnticipos += objOrdenVenta.dAnticipoImpuestos;
        }
    }

    private void fn_ActualizarAnticipos(OrdenVenta objOrdenVenta)
    {
        //Instanciamos clase de conexión
        Conexion oConexion = new Conexion();
        //Generamos el SP
        string sRes = oConexion.generarSP("pa_ActualizarAnticipos", 0);
        //Creamos arreglo para guardar resultado del store
        string[] sResOut;
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {
            //Ejecutamos el procedimiento
            oConexion.agregarParametroSP("@iIdOrdenVenta", SqlDbType.Int, objOrdenVenta.iIdOrdenVenta.ToString());
            sResOut = oConexion.ejecutarProcOUTPUT_INT("@sResOut");
            if (sResOut[0] == "1")
            {
                //Se retorna el mensaje de éxito
                objOrdenVenta.iResultado = 1;
            }
            else
            {
                //Se retorna mensaje de error
                objOrdenVenta.iResultado = 0;
            }
        }
    }

    /// <summary>
    /// Metodo para guardar el detalle de la orden
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    [Obsolete("NO USAR - el guardado del detalle se hace desde base de datos")]
    private void fn_GuardarDetalleOrden(DataTable dtbDetalleOrden, int iIdOrdenVenta)
    {
        // Instancia clase conexion
        Conexion objConexion = new Conexion();
        //Realiza la actualización
        //objConexion.bulkTablaGenericoParametro("pa_AgregarDetalleOrden", "@dtbDetalleOrden", dtbDetalleOrden, "@IdOrdenVenta", iIdOrdenVenta.ToString());
    }

    #region OBTENER INFORMACION GASTOS
    private void fn_ObtenerInformacionGastos(OrdenVenta objOrdenVenta)
    {
        // Instancia clase conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la informacion
        string sQuery = @"SELECT case when ci.idioma = 'Español' then cs.descripcion else cs.descripcionIngles end as sServicio,     
                        ISNULL(SUM(tdov.importeConvertido), 0) AS sImporte,
                        ISNULL(tdov.tasaIva, 0) AS sTasaIva,
                        ISNULL(tdov.tasaRetencion, 0) AS sTasaRetencion,
                        ISNULL(SUM(tdov.iva), 0) AS sIva, ISNULL(SUM(tdov.retencion),0) AS sRet,
                        cm.cveMoneda as sMoneda
                        FROM tDetalleOrdenVenta tdov
                        inner join tOrdenVenta tov on tdov.idOrdenVenta = tov.idOrdenVenta
                        inner join cServicio cs on tdov.idServicio = cs.idServicio
                        inner join cMoneda cm on tov.idMoneda = cm.idMoneda
                        inner join cIdioma ci on tov.idLenguaje = ci.idIdioma
                        inner join cTipoOrdenVenta ctov on tdov.idTipoOrdenRegistro = ctov.idTipoOrdenVenta
                        WHERE tdov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @" AND(ctov.tipoOrdenVenta = 'G' AND timbrado = 0)";
        // Comprobar si lleva filtrado
        if (objOrdenVenta.iTipoFiltrado != 0 && !(lstItemsFiltrado == null || lstItemsFiltrado.Count == 0))
        {
            if (objOrdenVenta.iTipoFiltrado == 1) //  Aduana
            {
                sQuery += " AND (SELECT tsr.idAduana " +
                          "   FROM tSubReferencia tsr " +
                          "   WHERE tsr.idSubReferencia = tdov.idSubReferencia) IN (" + string.Join(",", objOrdenVenta.lstItemsFiltrado) + ") ";
            }
            else // Subreferencia
            {
                sQuery += " AND tdov.idSubReferencia IN (" + string.Join(",", objOrdenVenta.lstItemsFiltrado) + ") ";
            }
        }
        sQuery += " GROUP BY ci.idioma, cs.descripcion, cs.descripcionIngles, tdov.tasaIva, tdov.tasaRetencion, cm.cveMoneda";
        // Datatable que retorna la consulta
        DataTable dtbGastos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        // Se agrega la informacion al datatable del sector E
        foreach (DataRow objRow in dtbGastos.Rows)
        {
            // Nuevo row de la datatable del sector E
            DataRow objNewRow = objOrdenVenta.dtbSectorE.NewRow();
            // Se inserta el servicio
            objNewRow[0] = objRow[0];
            // Se inserta el importe
            objNewRow[1] = "$" + fn_FormatearMoneda(objRow[1].ToString());
            // Se suma al total de importe
            objOrdenVenta.dTotalImporte += decimal.Parse(objRow[1].ToString().Trim());
            decimal dIva = 0;
            // Verifica si se desglosa iva
            if (objOrdenVenta.bDesglosarIva)
            {
                // Verifica si hay iva 
                if (objRow[1].ToString() == "" || objRow[2].ToString() == "")
                {
                    dIva = 0;
                }
                else
                {
                    // Se calcula el iva
                    dIva = objRow[6].ToString() != "MXN" ? decimal.Parse(objRow[1].ToString().Trim()) * decimal.Parse(objRow[2].ToString().Trim()) : decimal.Parse(objRow[4].ToString());
                }
                dIva = Math.Truncate(100 * dIva) / 100;
                // Se suma a total de iva
                objOrdenVenta.dTotalIva += dIva;
                // Se inserta el iva
                //AJUSTE REALIZADO PARA LOS CENTAVOS, SI ALGO NO JALA COMENTAR ESTOS PROCESOS Y DESCOMENTAR LOS OTROS
                objNewRow[2] = "$" + fn_FormatearMoneda(dIva.ToString()) + "<span class='pull-left'>" + fn_FormatearMoneda((decimal.Parse((objRow[2].ToString() == "" ? "0" : objRow[2].ToString())) * 100).ToString()) + "%</span>";
                //objNewRow[2] = "$" + fn_FormatearMoneda(objRow[4].ToString()) + "<span class='pull-left'>" + fn_FormatearMoneda((decimal.Parse((objRow[2].ToString() == "" ? "0" : objRow[2].ToString())) * 100).ToString()) + "%</span>";
            }
            else
            {
                // Verifica si hay iva 
                if (objRow[1].ToString() == "" || objRow[2].ToString() == "")
                {
                    dIva = 0;
                }
                else
                {
                    // Se calcula el iva
                    dIva = objRow[6].ToString() != "MXN" ? decimal.Parse(objRow[1].ToString().Trim()) * decimal.Parse(objRow[2].ToString().Trim()) : decimal.Parse(objRow[4].ToString());
                }
                // Se suma a total de iva
                objOrdenVenta.dTotalIva += decimal.Parse(dIva.ToString("#.##"));
                // Se suma a total de iva
                //objOrdenVenta.dTotalIva += dIva;
                // Se inserta el iva
                objNewRow[2] = "$0.00<span class='pull-left'>0%</span>";
            }
            // Se toma el total de iva AJUSTE PARA LOS CENTAVOS, SI NO FUNCIONA COMENTAR LAS DOS LINEAS SIGUIENTES
            //dIva = decimal.Parse(objRow[4].ToString().Trim());
            //objOrdenVenta.dTotalIva += decimal.Parse(objRow[4].ToString().Trim());
            // Se obtiene porcentaje retencion



            decimal dTasaRetencion = decimal.Parse(objRow[3].ToString().Trim());
            // Se calcula la retencion
            // /*decimal dRetencion = dTasaRetencion * decimal.Parse(objRow[1].ToString().Trim()); */

            //decimal dRetencion = decimal.Parse(objRow[5].ToString().Trim());
            decimal dRetencion = dRetencion = objRow[6].ToString() != "MXN" ?
                                dTasaRetencion * decimal.Parse(objRow[1].ToString().Trim()) :
                                decimal.Parse(objRow[5].ToString().Trim());

            // Se suma al total de retencion
            objOrdenVenta.dTotalRetencion += dRetencion;
            // Se inserta la retencion
            objNewRow[3] = "$" + fn_FormatearMoneda(dRetencion.ToString()) + "<span class='pull-left'>" + (dTasaRetencion * 100) + "%</span>";
            // Se calcula el total
            decimal dTotal = decimal.Parse(objRow[1].ToString().Trim()) + dIva - dRetencion;
            // Se suma al total de totales
            objOrdenVenta.dtotalFinal += dTotal;
            objNewRow[4] = "$" + fn_FormatearMoneda(dTotal.ToString());
            objOrdenVenta.dtbSectorE.Rows.Add(objNewRow);
        }
    }
    #endregion


    public void fn_ObtenerIdCFDI_Clientes(OrdenVenta objOrdenVenta)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "sCFDI" };
        //Se crea la consulta
        string sQuery = @"select isnull(cf.cveCFDI,'G03') as sCFDI from tFolioTransitorio tfot " +
                               "inner join tcliente tc on tc.idCliente = tfot.idCliente " +
                               "left join cCFDI cf on cf.idCFDI = tc.idCFDI " +
                               "where tfot.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio;
        //Se ejecuta el método para obtener datos
        string sRes = objConexion.ejecutaRecuperaObjeto<OrdenVenta>(sQuery, arrAtributos, objOrdenVenta);
        //valida consulta
        if (sRes == "1")
        {
            //Se asigna el resultado éxito
            objOrdenVenta.iResultado = 1;
            objOrdenVenta.sMensaje = "Cliente consultado correctamente";
        }
        else
        {
            //Se asigna el resultado erro
            objOrdenVenta.iResultado = 0;
            objOrdenVenta.sMensaje = "Error al consulta los datos del cliente: " + sRes;
        }




    }
    /// <summary>
    /// Metodo para guardar el detalle de la orden
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    public void fn_ValidacionCFDI(OrdenVenta objOrdenVenta)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "sUsoCFDI" };
        //Se crea la consulta
        string sQuery = @"select isnull(cf.cveCFDI,'G03') as sCFDI from tFolioTransitorio tfot " +
                               "inner join tcliente tc on tc.idCliente = tfot.idCliente " +
                               "left join cCFDI cf on cf.idCFDI = tc.idCFDI " +
                               "where tfot.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio;
        //Se ejecuta el método para obtener datos
        string sRes = objConexion.ejecutaRecuperaObjeto<OrdenVenta>(sQuery, arrAtributos, objOrdenVenta);

    }

    /// <summary>
    /// Metodo para obtener informacion de gastos
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    [Obsolete("NO USAR, se guarda desde base de datos esta informacion")]
    private void fn_ObtenerInformacionGastosGuardar(OrdenVenta objOrdenVenta)
    {
        // Instancia clase conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la informacion
        string sQuery = "SELECT " +
                        "    cs.descripcion AS sServicio, " +
                        "    tsf.subtotal AS sImporte, " +
                        "    tsf.porcentajeIVA AS sTasaIva, " +
                        "    tf.retencion AS sTasaRetencion, " +
                        "    tsf.cantidad AS dCantidad, " +
                        "    tf.idFactura AS iFactura, " +
                        "    'G' AS sTipoOrden, " +
                        "    0 AS bTimbrado " +
                        "FROM " +
                        "    tServicioFactura tsf " +
                        "    INNER JOIN " +
                        "    tFactura tf " +
                        "    ON tsf.idFactura = tf.idFactura " +
                        "    INNER JOIN " +
                        "    tProvServicioConcepto tpsc " +
                        "    ON tpsc.idProvServicioConcepto = tsf.idProvServicioConcepto " +
                        "    INNER JOIN " +
                        "    cServicio cs " +
                        "    ON tpsc.idServicio = cs.idServicio " +
                        "    INNER JOIN " +
                        "    tCliente tc " +
                        "    ON tf.idCliente = tc.idCliente " +
                        "WHERE " +
                        "    tf.idSubReferencia IN (" + String.Join(", ", objOrdenVenta.lstSubreferencias.ToArray()) + ")" +
                        "    AND tc.rfc NOT IN (SELECT rfc FROM tComitente) " +
                        "    AND NOT " +
                        "    ((SELECT idTipoReferencia " +
                        "     FROM cTipoReferencia " +
                        "     WHERE nomTipoReferencia = 'Corresponsal') = (SELECT idTipoReferencia " +
                        "                                                  FROM tSubReferencia ts " +
                        "                                                  WHERE ts.idSubReferencia = tf.idSubReferencia) AND tf.idEstatusFactura = (SELECT idEstatusFactura " +
                        "                                                                                                                            FROM cEstatusFactura " +
                        "                                                                                                                            WHERE nomEstatusFactura = 'En Proceso'))";
        // Datatable que retorna la consulta
        DataTable dtbGastos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        // Datatable para guardar el detalle
        DataTable dtbDetalle = new DataTable();
        dtbDetalle.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("sServicio"),
            new DataColumn("dImporte"),
            new DataColumn("dTasaIVA"),
            new DataColumn("dTasaRetencion"),
            new DataColumn("dCantidad"),
            new DataColumn("iFactura"),
            new DataColumn("sTipoOrden"),
            new DataColumn("bTimbrado")
        });
        // Se agrega la informacion al datatable del sector E
        foreach (DataRow objRow in dtbGastos.Rows)
        {
            DataRow objNewRowDetalle = dtbDetalle.NewRow();
            objNewRowDetalle["dCantidad"] = objRow[4];
            objNewRowDetalle["iFactura"] = objRow[5];
            objNewRowDetalle["sTipoOrden"] = objRow[6];
            objNewRowDetalle["bTimbrado"] = objRow[7];
            // Nuevo row de la datatable del sector E
            DataRow objNewRow = objOrdenVenta.dtbSectorE.NewRow();
            // Se inserta el servicio
            objNewRow[0] = objRow[0];
            objNewRowDetalle["sServicio"] = objRow[0];
            // Se inserta el importe
            objNewRow[1] = "$" + fn_FormatearMoneda(objRow[1].ToString());
            objNewRowDetalle["dImporte"] = objRow[1];
            // Se suma al total de importe
            objOrdenVenta.dTotalImporte += decimal.Parse(objRow[1].ToString().Trim());
            decimal dIva = 0;
            // Verifica si se desglosa iva
            if (objOrdenVenta.bDesglosarIva)
            {
                // Verifica si hay iva 
                if (objRow[1].ToString() == "" || objRow[2].ToString() == "")
                {
                    dIva = 0;
                }
                else
                {
                    // Se calcula el iva
                    dIva = decimal.Parse(objRow[1].ToString().Trim()) * decimal.Parse(objRow[2].ToString().Trim());
                }
                // Se suma a total de iva
                objOrdenVenta.dTotalIva += dIva;
                // Se inserta el iva
                objNewRow[2] = "$" + fn_FormatearMoneda(dIva.ToString()) + "<span class='pull-left'>" + fn_FormatearMoneda((decimal.Parse((objRow[2].ToString() == "" ? "0" : objRow[2].ToString())) * 100).ToString()) + "%</span>";
                objNewRowDetalle["dTasaIVA"] = objRow[2];
            }
            else
            {
                // Verifica si hay iva 
                if (objRow[1].ToString() == "" || objRow[2].ToString() == "")
                {
                    dIva = 0;
                }
                else
                {
                    // Se calcula el iva
                    dIva = decimal.Parse(objRow[1].ToString().Trim()) * decimal.Parse(objRow[2].ToString().Trim());
                }
                // Se suma a total de iva
                objOrdenVenta.dTotalIva += dIva;
                // Se suma a total de iva
                objOrdenVenta.dTotalIva += dIva;
                // Se inserta el iva
                objNewRow[2] = "$0.00<span class='pull-left'>0%</span>";
                objNewRowDetalle["dTasaIVA"] = objRow[2];
            }
            // Se calcula la retencion
            decimal dRetencion = decimal.Parse(objRow[3].ToString().Trim());
            // Se suma al total de retencion
            objOrdenVenta.dTotalRetencion += dRetencion;
            // Se inserta la retencion
            objNewRow[3] = "$" + fn_FormatearMoneda(dRetencion.ToString()) + "<span class='pull-left'>" + fn_FormatearMoneda((decimal.Parse(objRow[3].ToString()) * 100 / decimal.Parse(objRow[1].ToString())).ToString()) + "%</span>";
            objNewRowDetalle["dTasaRetencion"] = objRow[3];
            // Se calcula el total
            decimal dTotal = decimal.Parse(objRow[1].ToString().Trim()) + dIva - dRetencion;
            // Se suma al total de totales
            objOrdenVenta.dtotalFinal += dTotal;
            objNewRow[4] = "$" + fn_FormatearMoneda(dTotal.ToString());
            objOrdenVenta.dtbSectorE.Rows.Add(objNewRow);
            dtbDetalle.Rows.Add(objNewRowDetalle);
        }
        // A♫adir peso timbrado
        if (objOrdenVenta.bTimbrada)
        {
            DataRow objNewRowDetalle = dtbDetalle.NewRow();
            objNewRowDetalle["dCantidad"] = 1;
            objNewRowDetalle["sTipoOrden"] = "G";
            objNewRowDetalle["bTimbrado"] = 1;
            DataRow objRowPeso = objOrdenVenta.dtbSectorE.NewRow();
            // Nombre del servicio
            objRowPeso[0] = "SERVICIOS DE COMERCIO EXTERIOR";
            objNewRowDetalle["sServicio"] = "SERVICIOS DE COMERCIO EXTERIOR";
            // Se inserta el importe
            objRowPeso[1] = "$1.00";
            objNewRowDetalle["dImporte"] = 1;
            // Se suma al total del importe
            objOrdenVenta.dTotalImporte++;
            // Iva
            objRowPeso[2] = "$" + objOrdenVenta.dTasaIva + "<span class='pull-left'>" + objOrdenVenta.dTasaIva + "%</span>";
            objNewRowDetalle["dTasaIVA"] = objOrdenVenta.dTasaIva;
            //  Retencion
            objRowPeso[3] = "$0.00<span class='pull-left'>0%</span>";
            objNewRowDetalle["dTasaRetencion"] = 0;
            // Se suma el total de totales
            objOrdenVenta.dtotalFinal++;
            // Se inserta el total
            objRowPeso[4] = "$" + (objOrdenVenta.dTasaIva + 1);
            objOrdenVenta.dtbSectorE.Rows.Add(objRowPeso);
            // Se va a falso la variable para que no se vuelva a timbrar
            objOrdenVenta.bTimbrada = false;
            dtbDetalle.Rows.Add(objNewRowDetalle);
        }
        // Guarder en el detalle de la orden
        objOrdenVenta.fn_GuardarDetalleOrden(dtbGastos, objOrdenVenta.iIdOrdenVenta);
    }

    #region OBTENER INFORMACION IMPUESTOS
    private void fn_ObtenerInformacionImpuestos(OrdenVenta objOrdenVenta)
    {
        // Instancia clase conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la informacion
        string sQuery = "";
        if (objOrdenVenta.sRFC != "VME640813HF6") //Consulta general
        {
            sQuery = @"SELECT case when ci.idioma = 'Español' then cs.descripcion else cs.descripcionIngles end as sServicio,         
                        SUM(tdov.importeConvertido) AS sImporte,     
                        CASE WHEN cs.cveSunServicio IN ('CGT000063','CGT000141') THEN ISNULL(cs.iva,0) ELSE ISNULL(tdov.tasaIva, 0) END AS sTasaIva,    
                        ISNULL(tdov.tasaRetencion, 0) AS sTasaRetencion, 
                        cveSunServicio as sCveSunServicio
                        FROM tDetalleOrdenVenta tdov
                        inner join tOrdenVenta tov on tdov.idOrdenVenta = tov.idOrdenVenta
                        inner join cServicio cs on tdov.idServicio = cs.idServicio
                        inner join cIdioma ci on tov.idLenguaje = ci.idIdioma
                        inner join cTipoOrdenVenta ctov on tdov.idTipoOrdenRegistro = ctov.idTipoOrdenVenta
                        WHERE tdov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + " AND ctov.tipoOrdenVenta = 'I' AND timbrado = 0";
        }
        else //Consulta solo para el cliente volkswagen VME640813HF6
        {
            /* CONSULTA CAMBIADA, SE QUITÓ EL CASE WHEN SOLO PARA VW 27/07/2021
            sQuery = @"SELECT cs.descripcion as sServicio,
                        SUM(tdov.importeConvertido) AS sImporte,
                        CASE WHEN cs.cveSunServicio = 'CGT000088'
                        THEN ISNULL((SELECT sum(importeConvertido) FROM tDetalleOrdenVenta
                                    WHERE idServicio = (SELECT idServicio
                                                        FROM cServicio WHERE cveSunServicio = 'CGT000141') AND idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @"), 0) 
                        ELSE ISNULL(tdov.tasaIva,0) END AS sTasaIva,
                        ISNULL(tdov.tasaRetencion, 0) AS sTasaRetencion
                        FROM tDetalleOrdenVenta tdov
                        inner join tOrdenVenta tov on tdov.idOrdenVenta = tov.idOrdenVenta
                        inner join cServicio cs on tdov.idServicio = cs.idServicio
                        inner join cIdioma ci on tov.idLenguaje = ci.idIdioma
                        inner join cTipoOrdenVenta ctov on tdov.idTipoOrdenRegistro = ctov.idTipoOrdenVenta
                        WHERE tdov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + " AND ctov.tipoOrdenVenta = 'I' AND timbrado = 0 ";
            */
            sQuery = @"SELECT case when ci.idioma = 'Español' then cs.descripcion else cs.descripcionIngles end as  sServicio,
                        SUM(tdov.importeConvertido) AS sImporte,
                        ISNULL(tdov.tasaIva,0) AS sTasaIva,
                        ISNULL(tdov.tasaRetencion, 0) AS sTasaRetencion, 
                        cveSunServicio as sCveSunServicio
                        FROM tDetalleOrdenVenta tdov
                        inner join tOrdenVenta tov on tdov.idOrdenVenta = tov.idOrdenVenta
                        inner join cServicio cs on tdov.idServicio = cs.idServicio
                        inner join cIdioma ci on tov.idLenguaje = ci.idIdioma
                        inner join cTipoOrdenVenta ctov on tdov.idTipoOrdenRegistro = ctov.idTipoOrdenVenta
                        WHERE tdov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + " AND ctov.tipoOrdenVenta = 'I' AND timbrado = 0 ";
        }
        // Comprobar si lleva filtrado
        if (objOrdenVenta.iTipoFiltrado != 0 && !(lstItemsFiltrado == null || lstItemsFiltrado.Count == 0))
        {
            if (objOrdenVenta.iTipoFiltrado == 1) //  Aduana
            {
                sQuery += " AND (SELECT tsr.idAduana " +
                          "   FROM tSubReferencia tsr " +
                          "   WHERE tsr.idSubReferencia = tdov.idSubReferencia) IN (" + string.Join(",", objOrdenVenta.lstItemsFiltrado) + ") ";
            }
            else // Subreferencia
            {
                sQuery += " AND tdov.idSubReferencia IN (" + string.Join(",", objOrdenVenta.lstItemsFiltrado) + ") ";
            }
        }
        sQuery += " GROUP BY ci.idioma, cs.descripcion, cs.descripcionIngles, cs.iva, tdov.tasaIva, tdov.tasaRetencion, cs.cveSunServicio";
        // Datatable que retorna la consulta
        DataTable dtbGastos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        // Se agrega la informacion al datatable del sector E
        foreach (DataRow objRow in dtbGastos.Rows)
        {
            // CGT000063 - IVA IMPUESTOS ADUANALES
            // CGT000141 - IVA PREVALIDACION
            // CGT000088 - PREVALIDACION

            // Nuevo row de la datatable del sector E
            DataRow objNewRow = objOrdenVenta.dtbSectorE.NewRow();
            // Se inserta el servicio
            objNewRow[0] = objRow[0];
            // Se inserta el importa
            objNewRow[1] = objRow[4].ToString() != "CGT000063" ? objRow[4].ToString() == "CGT000141" ? "$0.00" : "$" + fn_FormatearMoneda(objRow[1].ToString()) : "$0.00";
            // Se suma al total de importe
            objOrdenVenta.dTotalImporte += objRow[4].ToString() != "CGT000063" ? objRow[4].ToString() == "CGT000141" ? 0 : decimal.Parse(objRow[1].ToString().Trim()) : 0;
            // Se calcula el iva
            decimal dIva = objRow[4].ToString() != "CGT000088" ?
                                                                objRow[4].ToString() != "CGT000063" ?
                                                                    objRow[4].ToString() == "CGT000141" ?
                                                                        decimal.Parse(objRow[1].ToString().Trim())
                                                                    :
                                                                        decimal.Parse(objRow[2].ToString().Trim())
                                                                 :
                                                                   decimal.Parse(objRow[1].ToString().Trim())
                                                        : decimal.Parse(objRow[2].ToString().Trim());
            // Se suma a total de iva
            objOrdenVenta.dTotalIva += dIva;
            // Se inserta el iva
            dTasaIva = objRow[4].ToString() != "CGT000088" ? objRow[4].ToString() != "CGT000063" ?
                                                                    objRow[4].ToString() == "CGT000141" ?
                                                                        decimal.Parse(objRow[2].ToString().Trim()) * 100
                                                                    :
                                                                        Math.Round((decimal.Parse(objRow[2].ToString()) * 100) / decimal.Parse(objRow[1].ToString()))
                                                                 :
                                                                   decimal.Parse(objRow[2].ToString().Trim()) * 100
                                                               : Math.Round((decimal.Parse(objRow[2].ToString()) * 100) / decimal.Parse(objRow[1].ToString()));
            dTasaIva = Math.Truncate(dTasaIva);
            //objNewRow[2] = "$" + fn_FormatearMoneda(dIva.ToString()) + "<span class='pull-left'>" + fn_FormatearMoneda((decimal.Parse(objRow[2].ToString()) * 100).ToString()) + "%</span>";
            objNewRow[2] = objRow[4].ToString() != "CGT000088"
                ? "$" + fn_FormatearMoneda(dIva.ToString()) + "<span class='pull-left'>" + dTasaIva + "%</span>"
                : "$" + fn_FormatearMoneda((decimal.Parse(objRow[2].ToString())).ToString()) + "<span class='pull-left'>" + dTasaIva + "%</span>";

            // Se calcula la retencion
            decimal dRetencion = decimal.Parse(objRow[1].ToString().Trim()) * decimal.Parse(objRow[3].ToString().Trim());
            // Se suma al total de retencion
            objOrdenVenta.dTotalRetencion += dRetencion;
            // Se inserta la retencion
            objNewRow[3] = "$" + fn_FormatearMoneda(dRetencion.ToString()) + "<span class='pull-left'>" + fn_FormatearMoneda((decimal.Parse(objRow[3].ToString()) * 100).ToString()) + "%</span>";
            // Se calcula el total
            //decimal dTotal = decimal.Parse(objRow[1].ToString().Trim()) + dIva - dRetencion;
            decimal dTotal = objRow[4].ToString() != "CGT000063" ? objRow[4].ToString() == "CGT000141" ? dIva - dRetencion : decimal.Parse(objRow[1].ToString().Trim()) + dIva - dRetencion : dIva - dRetencion;
            // Se suma al total de totales
            objOrdenVenta.dtotalFinal += dTotal;
            objNewRow[4] = "$" + fn_FormatearMoneda(dTotal.ToString()); ;
            objOrdenVenta.dtbSectorE.Rows.Add(objNewRow);
        }
    }
    #endregion

    /// <summary>
    /// Metodo para obtener informacion de impuestos
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    [Obsolete("NO USAR - Este metodo ahora se hace desde base de datos al guardar la orden")]
    private void fn_ObtenerInformacionImpuestosGuardar(OrdenVenta objOrdenVenta)
    {
        // Instancia clase conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la informacion
        string sQuery = "SELECT DISTINCT " +
                        "    cs.descripcion AS sServicio, " +
                        "    ti.importe AS sImporte, " +
                        "    0 AS sTasaIva, " +
                        "    0 AS sTasaRetencion " +
                        "FROM  " +
                        "    tImpuesto ti " +
                        "    INNER JOIN " +
                        "    cServicio cs " +
                        "    ON ti.idServicio = cs.idServicio " +
                        "WHERE " +
                        "    idSubreferencia IN (" + String.Join(", ", objOrdenVenta.lstSubreferencias.ToArray()) + ")";
        // Datatable que retorna la consulta
        DataTable dtbGastos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        // Datatable para guardar el detalle
        DataTable dtbDetalle = new DataTable();
        dtbDetalle.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("sServicio"),
            new DataColumn("dImporte"),
            new DataColumn("dTasaIVA"),
            new DataColumn("dTasaRetencion"),
            new DataColumn("dCantidad"),
            new DataColumn("iFactura"),
            new DataColumn("sTipoOrden"),
            new DataColumn("bTimbrado")
        });
        // Se agrega la informacion al datatable del sector E
        foreach (DataRow objRow in dtbGastos.Rows)
        {
            DataRow objNewRowDetalle = dtbDetalle.NewRow();
            objNewRowDetalle["dCantidad"] = objRow[4];
            objNewRowDetalle["iFactura"] = objRow[5];
            objNewRowDetalle["sTipoOrden"] = objRow[6];
            objNewRowDetalle["bTimbrado"] = objRow[7];
            // Nuevo row de la datatable del sector E
            DataRow objNewRow = objOrdenVenta.dtbSectorE.NewRow();
            // Se inserta el servicio
            objNewRow[0] = objRow[0];
            objNewRowDetalle["sServicio"] = objRow[0];
            // Se inserta el importa
            objNewRow[1] = "$" + fn_FormatearMoneda(objRow[1].ToString());
            objNewRowDetalle["dImporte"] = objRow[1];
            // Se suma al total de importe
            objOrdenVenta.dTotalImporte += decimal.Parse(objRow[1].ToString().Trim());
            // Se calcula el iva
            decimal dIva = decimal.Parse(objRow[1].ToString().Trim()) * decimal.Parse(objRow[2].ToString().Trim());
            // Se suma a total de iva
            objOrdenVenta.dTotalIva += dIva;
            // Se inserta el iva
            dTasaIva = decimal.Parse(objRow[2].ToString());
            objNewRow[2] = "$" + fn_FormatearMoneda(dIva.ToString()) + "<span class='pull-left'>" + fn_FormatearMoneda((decimal.Parse(objRow[2].ToString()) * 100).ToString()) + "%</span>";
            objNewRowDetalle["dTasaIVA"] = objRow[2];
            // Se calcula la retencion
            decimal dRetencion = decimal.Parse(objRow[1].ToString().Trim()) * decimal.Parse(objRow[3].ToString().Trim());
            // Se suma al total de retencion
            objOrdenVenta.dTotalRetencion += dRetencion;
            // Se inserta la retencion
            objNewRow[3] = "$" + fn_FormatearMoneda(dRetencion.ToString()) + "<span class='pull-left'>" + fn_FormatearMoneda((decimal.Parse(objRow[3].ToString()) * 100).ToString()) + "%</span>";
            objNewRowDetalle["dTasaRetencion"] = objRow[3];
            // Se calcula el total
            decimal dTotal = decimal.Parse(objRow[1].ToString().Trim()) + dIva - dRetencion;
            // Se suma al total de totales
            objOrdenVenta.dtotalFinal += dTotal;
            objNewRow[4] = "$" + fn_FormatearMoneda(dTotal.ToString()); ;
            objOrdenVenta.dtbSectorE.Rows.Add(objNewRow);
            dtbDetalle.Rows.Add(objNewRowDetalle);
        }
        // A♫adir peso timbrado
        if (objOrdenVenta.bTimbrada)
        {
            DataRow objNewRowDetalle = dtbDetalle.NewRow();
            objNewRowDetalle["dCantidad"] = 1;
            objNewRowDetalle["sTipoOrden"] = "I";
            objNewRowDetalle["bTimbrado"] = 1;
            DataRow objRowPeso = objOrdenVenta.dtbSectorE.NewRow();
            // Nombre del servicio
            objRowPeso[0] = "SERVICIOS DE COMERCIO EXTERIOR";
            objNewRowDetalle["sServicio"] = "SERVICIOS DE COMERCIO EXTERIOR";
            // Se inserta el importe
            objRowPeso[1] = "$1.00";
            objNewRowDetalle["dImporte"] = 1;
            // Se suma al total del importe
            objOrdenVenta.dTotalImporte++;
            // Iva
            objRowPeso[2] = "$" + objOrdenVenta.dTasaIva + "<span class='pull-left'>" + objOrdenVenta.dTasaIva + "%</span>";
            objNewRowDetalle["dTasaIVA"] = objOrdenVenta.dTasaIva;
            //  Retencion
            objRowPeso[3] = "$0.00<span class='pull-left'>0%</span>";
            objNewRowDetalle["dTasaRetencion"] = 0;
            // Se suma el total de totales
            objOrdenVenta.dtotalFinal++;
            // Se inserta el total
            objRowPeso[4] = "$" + 1 + objOrdenVenta.dTasaIva;
            objOrdenVenta.dtbSectorE.Rows.Add(objRowPeso);
            dtbDetalle.Rows.Add(objNewRowDetalle);
            // Se va a falso la variable para que no se vuelva a timbrar
            objOrdenVenta.bTimbrada = false;
        }
        // Guarder en el detalle de la orden
        objOrdenVenta.fn_GuardarDetalleOrden(dtbGastos, objOrdenVenta.iIdOrdenVenta);
    }

    #region OBTENER INFORMACION TIMBRADO
    /// <summary>
    /// Metodo privado par aobtener el timbrado
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_ObtenerInformacionTimbrado(OrdenVenta objOrdenVenta)
    {
        // Instanciar conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la informacion
        string sQuery = @" SELECT case when ci.idioma = 'Español' then cs.descripcion else cs.descripcionIngles end as sServicio,
                            SUM(tdov.importeConvertido) AS sImporte,
                            ISNULL(tdov.tasaIva, 0) AS sTasaIva,
                            ISNULL(tdov.tasaRetencion, 0) AS sTasaRetencion
                            FROM tDetalleOrdenVenta tdov
                            inner join tOrdenVenta tov on tdov.idOrdenVenta = tov.idOrdenVenta
                            inner join cServicio cs on tdov.idServicio = cs.idServicio
                            inner join cIdioma ci on tov.idLenguaje = ci.idIdioma
                            inner join cTipoOrdenVenta ctov on tdov.idTipoOrdenRegistro = ctov.idTipoOrdenVenta
                            WHERE tdov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @" AND timbrado = 1
                            GROUP BY ci.idioma, cs.descripcion, cs.descripcionIngles, tdov.tasaIva, tdov.tasaRetencion";
        // Datatable que retorna la consulta
        DataTable dtbTarifas = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        // Por cada tarifa recuperada
        foreach (DataRow objRowTarifa in dtbTarifas.Rows)
        {
            // Nuevo row de la datatable del sector E
            DataRow objNewRow = objOrdenVenta.dtbSectorE.NewRow();
            // Se inserta el servicio
            objNewRow[0] = objRowTarifa[0];
            // Se inserta el importa
            objNewRow[1] = "$" + fn_FormatearMoneda(objRowTarifa[1].ToString());
            // Se suma al total de importe
            objOrdenVenta.dTotalImporte += decimal.Parse(objRowTarifa[1].ToString());
            // Se calcula la tasa de iva
            decimal dTasaIvaInterna = decimal.Parse(objRowTarifa[2].ToString()) * (decimal)0.01;
            decimal dIVA = decimal.Parse(objRowTarifa[1].ToString()) * dTasaIvaInterna;
            // Se suma el total de iva
            objOrdenVenta.dTotalIva += dIVA;
            // Se inserta el iva
            objNewRow[2] = "$" + fn_FormatearMoneda(dIVA.ToString()) + "<span class='pull-left'>" + fn_FormatearMoneda((dTasaIvaInterna * 100).ToString()) + "%</span>";
            // Se calcula la tasa de retencion
            decimal dTasaRetencion = decimal.Parse(objRowTarifa[3].ToString());
            
            decimal dRetencion= (decimal.Parse(objRowTarifa[1].ToString()) * dTasaRetencion) / 100;
            // Se suma al total de retencion
            objOrdenVenta.dTotalRetencion += dRetencion;
            // Se inserta la retencion
            objNewRow[3] = "$" + fn_FormatearMoneda(dRetencion.ToString()) + "<span class='pull-left'>" + dTasaRetencion + "%</span>";
            // Se suma al total de totales
            objOrdenVenta.dtotalFinal += decimal.Parse(objRowTarifa[1].ToString()) +
                                         (dIVA) -
                                         (decimal.Parse(objRowTarifa[1].ToString()) * (dTasaRetencion / 100));
            objNewRow[4] = "$" + fn_FormatearMoneda((decimal.Parse(objRowTarifa[1].ToString()) +
                                         (dIVA) -
                                         ((decimal.Parse(objRowTarifa[1].ToString()) * dTasaRetencion) / 100)).ToString());
            objOrdenVenta.dtbSectorE.Rows.Add(objNewRow);
        }
    }
    #endregion

    #region OBTENER INFORMACION HONORARIOS
    private void fn_ObtenerInformacionHonorarios(OrdenVenta objOrdenVenta)
    {
        // Instanciar conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la informacion
        string sQuery = @"SELECT case when ci.idioma = 'Español' then cs.descripcion else cs.descripcionIngles end as sServicio,
                        SUM(tdov.importeConvertido) AS sImporte,
                        ISNULL(tdov.tasaIva, 0) AS sTasaIva,
                        ISNULL(tdov.tasaRetencion, 0) AS sTasaRetencion
                        FROM tDetalleOrdenVenta tdov
                        inner join tOrdenVenta tov on tdov.idOrdenVenta = tov.idOrdenVenta
                        inner join cServicio cs on tdov.idServicio = cs.idServicio
                        inner join cIdioma ci on tov.idLenguaje = ci.idIdioma
                        inner join cTipoOrdenVenta ctov on tdov.idTipoOrdenRegistro = ctov.idTipoOrdenVenta
                        WHERE tdov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @"  AND ctov.tipoOrdenVenta = 'H'";
        // Comprobar si lleva filtrado
        if (objOrdenVenta.iTipoFiltrado != 0 && !(lstItemsFiltrado == null || lstItemsFiltrado.Count == 0))
        {
            if (objOrdenVenta.iTipoFiltrado == 1) //  Aduana
            {
                sQuery += " AND (SELECT tsr.idAduana " +
                          "   FROM tSubReferencia tsr " +
                          "   WHERE tsr.idSubReferencia = tdov.idSubReferencia) IN (" + string.Join(",", objOrdenVenta.lstItemsFiltrado) + ") ";
            }
            else // Subreferencia
            {
                sQuery += " AND tdov.idSubReferencia IN (" + string.Join(",", objOrdenVenta.lstItemsFiltrado) + ") ";
            }
        }
        sQuery += " GROUP BY ci.idioma, cs.descripcion, cs.descripcionIngles, tdov.tasaIva, tdov.tasaRetencion";
        // Datatable que retorna la consulta
        DataTable dtbTarifas = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        // Por cada tarifa recuperada
        foreach (DataRow objRowTarifa in dtbTarifas.Rows)
        {
            // Nuevo row de la datatable del sector E
            DataRow objNewRow = objOrdenVenta.dtbSectorE.NewRow();
            // Se inserta el servicio
            objNewRow[0] = objRowTarifa[0];
            // Se inserta el importa
            objNewRow[1] = "$" + fn_FormatearMoneda(objRowTarifa[1].ToString());
            // Se suma al total de importe
            objOrdenVenta.dTotalImporte += decimal.Parse(objRowTarifa[1].ToString());
            // Se calcula la tasa de iva
            // Se especifica la tasa de IVA multiplicando por 0.01 por como se guarda el porcentaje de IVA en este tipo de registros. 
            dTasaIva = decimal.Parse(objRowTarifa[2].ToString()) * (decimal)0.01;


            decimal dIVA = decimal.Parse(objRowTarifa[1].ToString()) * dTasaIva;


            //if (decimal.Parse(objRowTarifa[4].ToString()) != dIVA)
            //{
            //    dIVA = decimal.Parse(objRowTarifa[4].ToString());
            //}

            // Se suma el total de iva
            objOrdenVenta.dTotalIva += dIVA;
            // Se inserta el iva
            objNewRow[2] = "$" + fn_FormatearMoneda(dIVA.ToString()) + "<span class='pull-left'>" + fn_FormatearMoneda((dTasaIva * 100).ToString()) + "%</span>";
            // Se calcula la tasa de retencion
            decimal dTasaRetencion = decimal.Parse(objRowTarifa[3].ToString()) * (decimal)0.01;
            // Se suma al total de retencion
            objOrdenVenta.dTotalRetencion += decimal.Parse(objRowTarifa[1].ToString()) * dTasaRetencion;
            // Se inserta la retencion
            objNewRow[3] = "$" + fn_FormatearMoneda((decimal.Parse(objRowTarifa[1].ToString()) * dTasaRetencion).ToString()) + "<span class='pull-left'>" + dTasaRetencion * 100 + "%</span>";
            // Se suma al total de totales
            objOrdenVenta.dtotalFinal += decimal.Parse(objRowTarifa[1].ToString()) +
                                         (dIVA) -
                                         (decimal.Parse(objRowTarifa[1].ToString()) * dTasaRetencion);
            objNewRow[4] = "$" + fn_FormatearMoneda((decimal.Parse(objRowTarifa[1].ToString()) +
                                         (dIVA) -
                                         (decimal.Parse(objRowTarifa[1].ToString()) * dTasaRetencion)).ToString());
            objOrdenVenta.dtbSectorE.Rows.Add(objNewRow);
        }
    }
    #endregion

    /// <summary>
    /// Metodo para obtener informacion de honorarios
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    [Obsolete("NO USAR - El guardado se hace desde base de datos")]
    private void fn_ObtenerInformacionHonorariosGuardar(OrdenVenta objOrdenVenta)
    {
        // Instanciar conexion
        Conexion objConexion = new Conexion();
        // Query para obtener las tarifas aplicadas
        string sQuery = "SELECT " +
                        "    tfts.idSubReferencia AS sIdSubReferencia, " +
                        "    ttr.idConfTarifa AS sIdConfTarifa, " +
                        "    ttr.cantidad AS sCantidad, " +
                        "    cs.descripcion AS sServicio " +
                        "FROM " +
                        "    tTarifaReferencia ttr " +
                        "    INNER JOIN " +
                        "    tFolioTransitorioSubReferencia tfts " +
                        "    ON ttr.idFolioSubReferencia = tfts.idFolioSubReferencia " +
                        "    INNER JOIN " +
                        "    tConfiguracionTarifa tct " +
                        "    ON ttr.idConfTarifa = tct.idConfTarifa " +
                        "   INNER JOIN " +
                        "    cServicio cs " +
                        "    ON tct.idServicio = cs.idServicio " +
                        "WHERE tfts.idSubReferencia IN (" + String.Join(", ", objOrdenVenta.lstSubreferencias.ToArray()) + ") AND " +
                        "    idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio;
        // Datatable que retorna la consulta
        DataTable dtbTarifas = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        // Datatable para guardar el detalle
        DataTable dtbDetalle = new DataTable();
        dtbDetalle.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("sServicio"),
            new DataColumn("dImporte"),
            new DataColumn("dTasaIVA"),
            new DataColumn("dTasaRetencion"),
            new DataColumn("dCantidad"),
            new DataColumn("iFactura"),
            new DataColumn("sTipoOrden"),
            new DataColumn("bTimbrado")
        });
        // Por cada tarifa recuperada
        foreach (DataRow objRowTarifa in dtbTarifas.Rows)
        {
            DataRow objNewRowDetalle = dtbDetalle.NewRow();
            objNewRowDetalle["sTipoOrden"] = "H";
            objNewRowDetalle["bTimbrado"] = 0;
            // Se instancia objeto tarifa
            Tarifa objTarifa = new Tarifa();
            // Se agregan los datos para calcular tarifa
            objTarifa.iIdSubReferencia = int.Parse(objRowTarifa[0].ToString().Trim());
            objTarifa.iIdConfTarifa = int.Parse(objRowTarifa[1].ToString().Trim());
            objTarifa.dCantidad = int.Parse(objRowTarifa[2].ToString().Trim());
            objNewRowDetalle["dCantidad"] = objTarifa.dCantidad;
            // Se calcula la tarifa
            objTarifa.fn_ObtenerSubTotal(objTarifa); // (Importe)
            // Se calcula el iva
            objTarifa.fn_ObtenerIva(objTarifa);
            // Se calcula el total
            objTarifa.fn_ObtenerTotal(objTarifa);
            // Nuevo row de la datatable del sector E
            DataRow objNewRow = objOrdenVenta.dtbSectorE.NewRow();
            // Se inserta el servicio
            objNewRow[0] = objRowTarifa[3];
            objNewRowDetalle["sServicio"] = objRowTarifa[3];
            // Se inserta el importa
            objNewRow[1] = "$" + fn_FormatearMoneda(objTarifa.dSubTotal.ToString());
            objNewRowDetalle["dImporte"] = objTarifa.dSubTotal;
            // Se suma al total de importe
            objOrdenVenta.dTotalImporte += objTarifa.dSubTotal;
            // Se calcula la tasa de iva
            dTasaIva = objTarifa.dIva * 100 / objTarifa.dSubTotal;
            // Se suma el total de iva
            objOrdenVenta.dTotalIva += objTarifa.dIva;
            // Se inserta el iva
            objNewRow[2] = "$" + fn_FormatearMoneda(objTarifa.dIva.ToString()) + "<span class='pull-left'>" + fn_FormatearMoneda(dTasaIva.ToString()) + "%</span>";
            objNewRowDetalle["dTasaIVA"] = dTasaIva;
            // Se calcula la tasa de retencion
            decimal dTasaRetencion = 0;
            // Se suma al total de retencion
            objOrdenVenta.dTotalRetencion += 0;
            // Se inserta la retencion
            objNewRow[3] = "$" + 0 + ".00<span class='pull-left'>" + 0 + ".00%</span>";
            objNewRowDetalle["dTasaRetencion"] = 0;
            // Se suma al total de totales
            objOrdenVenta.dtotalFinal += objTarifa.dTotal;
            objNewRow[4] = "$" + fn_FormatearMoneda(objTarifa.dTotal.ToString());
            objOrdenVenta.dtbSectorE.Rows.Add(objNewRow);
            dtbDetalle.Rows.Add(objNewRowDetalle);
        }
        // Añadir tarifas flat
        sQuery = "SELECT " +
                 "      cs.descripcion, " +
                 "      ttf.subtotal, " +
                 "      ISNULL(ttf.iva, 0), " +
                 "      ttf.total " +
                 "  FROM " +
                 "      tTarifasFlat ttf " +
                 "      INNER JOIN " +
                 "      cServicio cs " +
                 "      ON ttf.idServicio = cs.idServicio " +
                 "  WHERE " +
                 "      idSubreferencia IN (" + string.Join(",", objOrdenVenta.lstSubreferencias.ToArray()) + ")";
        // Agregar resultado en datatable temporal
        DataTable dtbFlat = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        // Por cada fila recuperada
        foreach (DataRow objRowTarifa in dtbFlat.Rows)
        {
            DataRow objNewRowDetalle = dtbDetalle.NewRow();
            objNewRowDetalle["sTipoOrden"] = "H";
            objNewRowDetalle["dCantidad"] = 1;
            objNewRowDetalle["bTimbrado"] = 0;
            DataRow objNewRow = objOrdenVenta.dtbSectorE.NewRow();
            // Se inserta el servicio
            objNewRow[0] = objRowTarifa[0];
            objNewRowDetalle["sServicio"] = objRowTarifa[0];
            // Se inserta el importa
            objNewRow[1] = "$" + fn_FormatearMoneda(objRowTarifa[1].ToString());
            objNewRowDetalle["dImporte"] = objRowTarifa[1];
            // Se suma al total de importe
            objOrdenVenta.dTotalImporte += decimal.Parse(objRowTarifa[1].ToString());
            // Se calcula la tasa de iva
            dTasaIva = decimal.Parse(objRowTarifa[2].ToString());
            // Se suma el total de iva
            objOrdenVenta.dTotalIva += decimal.Parse(objRowTarifa[2].ToString()) * decimal.Parse(objRowTarifa[1].ToString()) / 100;
            // Se inserta el iva
            objNewRow[2] = "$" + fn_FormatearMoneda((decimal.Parse(objRowTarifa[2].ToString()) * decimal.Parse(objRowTarifa[1].ToString()) / 100).ToString()) + "<span class='pull-left'>" + fn_FormatearMoneda(dTasaIva.ToString()) + "%</span>";
            objNewRowDetalle["dTasaIVA"] = dTasaIva;
            // Se suma al total de retencion
            objOrdenVenta.dTotalRetencion += 0;
            // Se inserta la retencion
            objNewRow[3] = "$" + 0 + ".00<span class='pull-left'>" + 0 + ".00%</span>";
            objNewRowDetalle["dTasaRetencion"] = 0;
            // Se suma al total de totales
            objOrdenVenta.dtotalFinal += decimal.Parse(objRowTarifa[3].ToString());
            objNewRow[4] = "$" + fn_FormatearMoneda(objRowTarifa[3].ToString());
            objOrdenVenta.dtbSectorE.Rows.Add(objNewRow);
            dtbDetalle.Rows.Add(objNewRowDetalle);
        }
        // Añadir gastos comprobados al costo
        sQuery = "SELECT " +
                        "    cs.descripcion AS sServicio, " +
                        "    tsf.subtotal AS sImporte, " +
                        "    tsf.porcentajeIVA AS sTasaIva, " +
                        "    tsf.retencion / tsf.subtotal AS sTasaRetencion, " +
                        "    tf.idFactura AS idFactura " +
                        "FROM " +
                        "    tServicioFactura tsf " +
                        "    INNER JOIN " +
                        "    tFactura tf " +
                        "    ON tsf.idFactura = tf.idFactura " +
                        "    INNER JOIN " +
                        "    tProvServicioConcepto tpsc " +
                        "    ON tpsc.idProvServicioConcepto = tsf.idProvServicioConcepto " +
                        "    INNER JOIN " +
                        "    cServicio cs " +
                        "    ON tpsc.idServicio = cs.idServicio " +
                        "    INNER JOIN " +
                        "    tCliente tc " +
                        "    ON tf.idCliente = tc.idCliente " +
                        "WHERE " +
                        "    tf.idSubReferencia IN (" + String.Join(", ", objOrdenVenta.lstSubreferencias.ToArray()) + ")" +
                        "    AND tc.rfc IN (SELECT rfc FROM tComitente) " +
                        "    AND NOT " +
                        "    ((SELECT idTipoReferencia " +
                        "     FROM cTipoReferencia " +
                        "     WHERE nomTipoReferencia = 'Corresponsal') = (SELECT idTipoReferencia " +
                        "                                                  FROM tSubReferencia ts " +
                        "                                                  WHERE ts.idSubReferencia = tf.idSubReferencia) AND tf.idEstatusFactura = (SELECT idEstatusFactura " +
                        "                                                                                                                            FROM cEstatusFactura " +
                        "                                                                                                                            WHERE nomEstatusFactura = 'En Proceso'))";
        // Datatable que retorna la consulta
        dtbTarifas = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        // Variable para saber si entro
        decimal dTotalCosto = 0;
        // Por cada registro recuperado
        foreach (DataRow objRow in dtbTarifas.Rows)
        {
            DataRow objNewRowDetalle = dtbDetalle.NewRow();
            objNewRowDetalle["dCantidad"] = 1;
            objNewRowDetalle["iFactura"] = objRow[4];
            objNewRowDetalle["sTipoOrden"] = "H";
            objNewRowDetalle["bTimbrado"] = 0;
            // Nuevo row de la datatable del sector E
            DataRow objNewRow = objOrdenVenta.dtbSectorE.NewRow();
            // Se inserta el servicio
            objNewRow[0] = objRow[0];
            objNewRowDetalle["sServicio"] = objRow[0];
            // Se inserta el importe
            objNewRow[1] = "$" + fn_FormatearMoneda(objRow[1].ToString());
            objNewRowDetalle["dImporte"] = objRow[1];
            // Se suma al total de importe
            objOrdenVenta.dTotalImporte += decimal.Parse(objRow[1].ToString().Trim());
            decimal dIva = 0;
            // Verifica si se desglosa iva
            if (objOrdenVenta.bDesglosarIva)
            {
                // Verifica si hay iva 
                if (objRow[1].ToString() == "" || objRow[2].ToString() == "")
                {
                    dIva = 0;
                    objNewRowDetalle["dTasaIVA"] = 0;
                }
                else
                {
                    // Se calcula el iva
                    dIva = decimal.Parse(objRow[1].ToString().Trim()) * decimal.Parse(objRow[2].ToString().Trim());
                    objNewRowDetalle["dTasaIVA"] = (objRow[2].ToString() == "" ? "0" : objRow[2].ToString());
                }
                // Se suma a total de iva
                objOrdenVenta.dTotalIva += dIva;
                // Se inserta el iva
                objNewRow[2] = "$" + fn_FormatearMoneda(dIva.ToString()) + "<span class='pull-left'>" + fn_FormatearMoneda((decimal.Parse((objRow[2].ToString() == "" ? "0" : objRow[2].ToString())) * 100).ToString()) + "%</span>";
            }
            else
            {
                // Verifica si hay iva 
                if (objRow[1].ToString() == "" || objRow[2].ToString() == "")
                {
                    dIva = 0;
                    objNewRowDetalle["dTasaIVA"] = 0;
                }
                else
                {
                    // Se calcula el iva
                    dIva = decimal.Parse(objRow[1].ToString().Trim()) * decimal.Parse(objRow[2].ToString().Trim());
                    objNewRowDetalle["dTasaIVA"] = (objRow[2].ToString() == "" ? "0" : objRow[2].ToString());
                }
                // Se suma a total de iva
                objOrdenVenta.dTotalIva += dIva;
                // Se inserta el iva
                objNewRow[2] = "$0.00<span class='pull-left'>0%</span>";
            }
            // Se calcula la retencion
            decimal dRetencion = decimal.Parse(objRow[3].ToString().Trim());
            // Se suma al total de retencion
            objOrdenVenta.dTotalRetencion += dRetencion;
            // Se inserta la retencion
            objNewRow[3] = "$" + fn_FormatearMoneda(dRetencion.ToString()) + "<span class='pull-left'>" + fn_FormatearMoneda((decimal.Parse(objRow[3].ToString()) * 100 / decimal.Parse(objRow[1].ToString())).ToString()) + "%</span>";
            objNewRowDetalle["dTasaRetencion"] = decimal.Parse(objRow[3].ToString());
            // Se calcula el total
            decimal dTotal = decimal.Parse(objRow[1].ToString().Trim()) + dIva - dRetencion;
            // Se suma al total de totales
            objOrdenVenta.dtotalFinal += dTotal;
            // Se suma el total al total de costo
            dTotalCosto += dTotal;
            objNewRow[4] = "$" + fn_FormatearMoneda(dTotal.ToString());
            //-objOrdenVenta.dtbSectorE.Rows.Add(objNewRow);
            dtbDetalle.Rows.Add(objNewRowDetalle);
        }
        // Si hay valores en dTotal
        if (dTotalCosto > 0)
        {
            // Verificar si se le cobra comision
            sQuery = "";
            string[] arrRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            // Verificar se halla consultado correctamente
            if (arrRes[0] == "1" && decimal.Parse(arrRes[1]) >= 0)
            {
                DataRow objNewRowDetalle = dtbDetalle.NewRow();
                objNewRowDetalle["dCantidad"] = 1;
                objNewRowDetalle["sTipoOrden"] = "H";
                objNewRowDetalle["bTimbrado"] = 0;
                // Insertar row
                DataRow objNewRow = objOrdenVenta.dtbSectorE.NewRow();
                // Se inserta el servicio
                objNewRow[0] = "SERVICIOS DE COMERCIO EXTERIOR";
                objNewRowDetalle["sServicio"] = "SERVICIOS DE COMERCIO EXTERIOR";
                // Se calcula la comision
                dTotalCosto *= decimal.Parse(arrRes[1]);
                objNewRowDetalle["dImporte"] = dTotalCosto * decimal.Parse(arrRes[1]);
                // Se inserta el importe
                objNewRow[1] = "$" + fn_FormatearMoneda(dTotalCosto.ToString());
                // Se suma al total de importe
                objOrdenVenta.dTotalImporte += dTotalCosto;
                decimal dIva = 0;
                // Verifica si se desglosa iva
                if (objOrdenVenta.bDesglosarIva)
                {
                    // Se calcula el iva
                    dIva = dTotalCosto * (decimal)0.16;
                    // Se suma a total de iva
                    objOrdenVenta.dTotalIva += dIva;
                    // Se inserta el iva
                    objNewRow[2] = "$" + fn_FormatearMoneda(dIva.ToString()) + "<span class='pull-left'>16%</span>";
                }
                else
                {
                    // Se calcula el iva
                    dIva = dTotalCosto * (decimal)0.16;
                    // Se suma a total de iva
                    objOrdenVenta.dTotalIva += dIva;
                    // Se inserta el iva
                    objNewRow[2] = "$0.00<span class='pull-left'>0%</span>";
                }
                objNewRowDetalle["dTasaIVA"] = 0.16;
                // Se calcula la retencion
                decimal dRetencion = 0;
                // Se suma al total de retencion
                objOrdenVenta.dTotalRetencion += dRetencion;
                // Se inserta la retencion
                objNewRow[3] = "$" + fn_FormatearMoneda(dRetencion.ToString()) + "<span class='pull-left'>0%</span>";
                // Se calcula el total
                decimal dTotal = dTotalCosto + dIva - dRetencion;
                // Se suma al total de totales
                objOrdenVenta.dtotalFinal += dTotal;
                objNewRow[4] = "$" + fn_FormatearMoneda(dTotal.ToString());
                objOrdenVenta.dtbSectorE.Rows.Add(objNewRow);
                dtbDetalle.Rows.Add(objNewRowDetalle);
            }
        }
        fn_GuardarDetalleOrden(dtbDetalle, objOrdenVenta.iIdOrdenVenta);
    }

    #region OBTENER INFORMACION IMPUESTOS PDF
    /// <summary>
    /// Metodo para obtener informacion impuestos con el formato para el pdf
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_ObtenerInformacionImpuestosPdf(OrdenVenta objOrdenVenta)
    {
        // Instancia clase conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la informacion
        string sQuery = "";
        if (objOrdenVenta.sRFC != "VME640813HF6") //Consulta general
        {
            sQuery = @"SELECT case when ci.idioma = 'Español' then cs.descripcion else cs.descripcionIngles end as sServicio,
                    SUM(tdov.importeConvertido) AS sImporte,     
                    CASE WHEN cs.cveSunServicio IN ('CGT000063','CGT000141') THEN ISNULL(cs.iva,0) ELSE ISNULL(tdov.tasaIva, 0) END AS sTasaIva,    
                    ISNULL(tdov.tasaRetencion, 0) AS sTasaRetencion,
                    cveSunServicio as sCveSunServicio
                    FROM tDetalleOrdenVenta tdov     
                    inner join tOrdenVenta tov on tdov.idOrdenVenta = tov.idOrdenVenta
                    inner join cServicio cs on tdov.idServicio = cs.idServicio
                    inner join cIdioma ci on tov.idLenguaje = ci.idIdioma
                    inner join cTipoOrdenVenta ctov on tdov.idTipoOrdenRegistro = ctov.idTipoOrdenVenta
                    WHERE tdov.idOrdenVenta =  " + objOrdenVenta.iIdOrdenVenta + @" AND ctov.tipoOrdenVenta = 'I' AND timbrado = 0";
        }
        else //Consulta solo para el cliente volkswagen VME640813HF6
        {
            /* CONSULTA CAMBIADA, SE QUITÓ EL CASE WHEN SOLO PARA VW 27/07/2021
            sQuery = @"SELECT case when ci.idioma = 'Español' then cs.descripcion else cs.descripcionIngles end as sServicio,
                        SUM(tdov.importeConvertido) AS sImporte,
                        CASE WHEN cs.cveSunServicio='CGT000088' THEN
                        ISNULL((SELECT SUM(importeConvertido) 
		                        FROM tDetalleOrdenVenta
		                        WHERE idServicio = (SELECT idServicio 
							                        FROM cServicio 
							                        WHERE cveSunServicio = 'CGT000141') 
		                        AND idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @" ), 0) ELSE ISNULL(tdov.tasaIva,0) END AS sTasaIva,
                        ISNULL(tdov.tasaRetencion, 0) AS sTasaRetencion
                        FROM tDetalleOrdenVenta tdov
                        inner join tOrdenVenta tov on tdov.idOrdenVenta = tov.idOrdenVenta
                        inner join cServicio cs on tdov.idServicio = cs.idServicio
                        inner join cIdioma ci on tov.idLenguaje = ci.idIdioma
                        inner join cTipoOrdenVenta ctov on tdov.idTipoOrdenRegistro = ctov.idTipoOrdenVenta
                        WHERE tdov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @" AND ctov.tipoOrdenVenta = 'I' AND timbrado = 0";
            */
            sQuery = @"SELECT case when ci.idioma = 'Español' then cs.descripcion else cs.descripcionIngles end as  sServicio,
                        SUM(tdov.importeConvertido) AS sImporte,
                        ISNULL(tdov.tasaIva,0) AS sTasaIva,
                        ISNULL(tdov.tasaRetencion, 0) AS sTasaRetencion,
                        cveSunServicio as sCveSunServicio
                        FROM tDetalleOrdenVenta tdov
                        inner join tOrdenVenta tov on tdov.idOrdenVenta = tov.idOrdenVenta
                        inner join cServicio cs on tdov.idServicio = cs.idServicio
                        inner join cIdioma ci on tov.idLenguaje = ci.idIdioma
                        inner join cTipoOrdenVenta ctov on tdov.idTipoOrdenRegistro = ctov.idTipoOrdenVenta
                        WHERE tdov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + " AND ctov.tipoOrdenVenta = 'I' AND timbrado = 0 ";
        }
        //string sQuery = "SELECT " +
        //                "    cs.descripcion AS sServicio, " +
        //                "    SUM(tdo.importeConvertido) AS sImporte, " +
        //                "    CASE WHEN cs.cveSunServicio='CGT000063' THEN ISNULL(tdo.tasaIva, 0) ELSE ISNULL((SELECT SUM(importeConvertido) FROM tDetalleOrdenVenta WHERE idOrdenVenta=" + objOrdenVenta.iIdOrdenVenta + " AND idServicio = (SELECT idServicio FROM cServicio WHERE cveSunServicio='CGT000063')),0) END AS sTasaIva, " +
        //                "    ISNULL(tdo.tasaRetencion, 0) AS sTasaRetencion " +
        //                "FROM  " +
        //                "    tDetalleOrdenVenta tdo " +
        //                "    JOIN " +
        //                "    cServicio cs " +
        //                "    ON tdo.idServicio = cs.idServicio " +
        //                "WHERE " +
        //                "    idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + " " +
        //                "    AND " +
        //                "    idTipoOrdenRegistro = (SELECT idTipoOrdenVenta  " +
        //                "	                        FROM cTipoOrdenVenta  " +
        //                "	                        WHERE tipoOrdenVenta = 'I') AND timbrado = 0 " +
        //                "    AND cs.cveSunServicio != 'CGT000063' ";
        // Comprobar si lleva filtrado
        if (objOrdenVenta.iTipoFiltrado != 0 && !(lstItemsFiltrado == null || lstItemsFiltrado.Count == 0))
        {
            if (objOrdenVenta.iTipoFiltrado == 1) //  Aduana
            {
                sQuery += " AND (SELECT tsr.idAduana " +
                          "   FROM tSubReferencia tsr " +
                          "   WHERE tsr.idSubReferencia = tdov.idSubReferencia) IN (" + string.Join(",", objOrdenVenta.lstItemsFiltrado) + ") ";
            }
            else // Subreferencia
            {
                sQuery += " AND tdov.idSubReferencia IN (" + string.Join(",", objOrdenVenta.lstItemsFiltrado) + ") ";
            }
        }
        sQuery += " GROUP BY ci.idioma, cs.descripcion, cs.descripcionIngles, cs.iva, tdov.tasaIva, tdov.tasaRetencion, cs.cveSunServicio";
        // Datatable que retorna la consulta
        DataTable dtbGastos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        // Se agrega la informacion al datatable del sector E
        foreach (DataRow objRow in dtbGastos.Rows)
        {
            // CGT000063 - IVA IMPUESTOS ADUANALES
            // CGT000141 - IVA PREVALIDACION
            // CGT000088 - PREVALIDACION

            // Nuevo row de la datatable del sector E
            DataRow objNewRow = objOrdenVenta.dtbSectorE.NewRow();
            // Se inserta el servicio
            objNewRow[0] = objRow[0];
            // Se inserta el importa    
            objNewRow[1] = objRow[4].ToString() != "CGT000063" ?
                            objRow[4].ToString() == "CGT000141" && objOrdenVenta.sRFC != "FMO8304236C5" ? "$0.00" //PARA FCA SE MUESTRA EL TOTAL EN EL IMPORTE
                            : "$" + fn_FormatearMoneda(objRow[1].ToString()) :
                            objOrdenVenta.sRFC == "FMO8304236C5"? "$" + fn_FormatearMoneda(objRow[1].ToString()) : "$0.00";//REGLA FORD 
            // Se suma al total de importe
            objOrdenVenta.dTotalImporte += objRow[4].ToString() != "CGT000063" ?
                                                     objRow[4].ToString() == "CGT000141" && objOrdenVenta.sRFC != "FMO8304236C5" 
                                                            ? 0
                                                     : decimal.Parse(objRow[1].ToString().Trim()) 
                                                : objOrdenVenta.sRFC == "FMO8304236C5" ? decimal.Parse(objRow[1].ToString().Trim()) : 0;
            // Se calcula el iva
            decimal dIva = objRow[4].ToString() != "CGT000088" ?
                                                                objRow[4].ToString() != "CGT000063" ?
                                                                    objRow[4].ToString() == "CGT000141" ?
                                                                       objOrdenVenta.sRFC != "FMO8304236C5" ? decimal.Parse(objRow[1].ToString().Trim()) : 0
                                                                    :
                                                                        decimal.Parse(objRow[2].ToString().Trim())
                                                                 :
                                                                  objOrdenVenta.sRFC == "FMO8304236C5" ? 0 : decimal.Parse(objRow[1].ToString().Trim())
                                                        : decimal.Parse(objRow[2].ToString().Trim());
            // Se suma a total de iva
            objOrdenVenta.dTotalIva += dIva;
            // Se inserta la taza de iva
            objNewRow[2] = objRow[4].ToString() != "CGT000088" ? objRow[4].ToString() != "CGT000063" ?
                                                                    objRow[4].ToString() == "CGT000141" && objOrdenVenta.sRFC != "FMO8304236C5" ?
                                                                        decimal.Parse(objRow[2].ToString().Trim()) * 100
                                                                    :
                                                                        Math.Round((decimal.Parse(objRow[2].ToString()) * 100) / decimal.Parse(objRow[1].ToString()))
                                                                 :
                                                                   objOrdenVenta.sRFC == "FMO8304236C5" ? 0.00M : decimal.Parse(objRow[2].ToString().Trim()) * 100
                                                               : Math.Round((decimal.Parse(objRow[2].ToString()) * 100) / decimal.Parse(objRow[1].ToString()));

            //objRow[4].ToString() != "CGT000088" ?
            //                                                ((Math.Round((decimal.Parse(objRow[2].ToString()) * 100) / decimal.Parse(objRow[1].ToString()))).ToString()) + "%"
            //                                               :
            //                                                fn_FormatearMoneda((Math.Round((decimal.Parse(objRow[2].ToString()) * 100) / decimal.Parse(objRow[1].ToString()))).ToString()) + "%";
            //// Se inserta el iva
            objNewRow[3] = "$" + fn_FormatearMoneda(dIva.ToString());
            // Se calcula la retencion
            decimal dRetencion = decimal.Parse(objRow[1].ToString().Trim()) * decimal.Parse(objRow[3].ToString().Trim());
            // Se suma al total de retencion
            objOrdenVenta.dTotalRetencion += dRetencion;
            // Se inserta la taza de retencion
            objNewRow[4] = fn_FormatearMoneda((decimal.Parse(objRow[3].ToString()) * 100).ToString()) + "%";
            // Se inserta la retencion
            objNewRow[5] = "$" + fn_FormatearMoneda(dRetencion.ToString());
            // Se calcula el total
            //decimal dTotal = decimal.Parse(objRow[1].ToString().Trim()) + dIva - dRetencion;
            decimal dTotal = objRow[4].ToString() != "CGT000063" ? 
                                                    objRow[4].ToString() == "CGT000141" && objOrdenVenta.sRFC != "FMO8304236C5" ? 
                                                            dIva - dRetencion 
                                                            : decimal.Parse(objRow[1].ToString().Trim()) + dIva - dRetencion 
                                                : objOrdenVenta.sRFC == "FMO8304236C5" ? 
                                                            decimal.Parse(objRow[1].ToString().Trim()) - dRetencion 
                                                            : dIva - dRetencion;
            // Se suma al total de totales
            objOrdenVenta.dtotalFinal += dTotal;
            objNewRow[6] = "$" + fn_FormatearMoneda(dTotal.ToString());
            objOrdenVenta.dtbSectorE.Rows.Add(objNewRow);
        }
    }
    #endregion

    #region OBTENER INFORMACION GASTOS PDF
    /// <summary>
    /// Metodo para obtener informacion de gastos con formato para el pdf
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_ObtenerInformacionGastosPdf(OrdenVenta objOrdenVenta)
    {
        // Instancia clase conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la informacion
        string sQuery = @"SELECT case when ci.idioma = 'Español' then cs.descripcion else cs.descripcionIngles end as servicio,
                        SUM(tdov.importeConvertido) AS sImporte,
                        ISNULL(tdov.tasaIva, 0) AS sTasaIva,
                        ISNULL(tdov.tasaRetencion, 0) AS sTasaRetencion,
                        ISNULL(SUM(tdov.iva), 0) AS sIva,
                        ISNULL(SUM(tdov.retencion),0) AS sRet,
                        cm.cveMoneda as moneda
                        FROM tDetalleOrdenVenta tdov
                        inner join tOrdenVenta tov on tdov.idOrdenVenta = tov.idOrdenVenta
                        inner join cServicio cs on tdov.idServicio = cs.idServicio
                        inner join cMoneda cm on tov.idMoneda = cm.idMoneda
                        inner join cIdioma ci on tov.idLenguaje = ci.idIdioma
                        inner join cTipoOrdenVenta ctov on tdov.idTipoOrdenRegistro = ctov.idTipoOrdenVenta
                        WHERE tdov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @" 
                        AND(ctov.tipoOrdenVenta = 'G' AND timbrado = 0)";
        // Comprobar si lleva filtrado
        if (objOrdenVenta.iTipoFiltrado != 0 && !(lstItemsFiltrado == null || lstItemsFiltrado.Count == 0))
        {
            if (objOrdenVenta.iTipoFiltrado == 1) //  Aduana
            {
                sQuery += " AND (SELECT tsr.idAduana " +
                          "   FROM tSubReferencia tsr " +
                          "   WHERE tsr.idSubReferencia = tdov.idSubReferencia) IN (" + string.Join(",", objOrdenVenta.lstItemsFiltrado) + ") ";
            }
            else // Subreferencia
            {
                sQuery += " AND tdov.idSubReferencia IN (" + string.Join(",", objOrdenVenta.lstItemsFiltrado) + ") ";
            }
        }
        sQuery += " GROUP BY tdov.idServicio, ci.idioma, cs.descripcion, cs.descripcionIngles,tasaIva, tasaRetencion, idTipoOrdenRegistro, tdov.cveMoneda, cm.cveMoneda";
        // Datatable que retorna la consulta
        DataTable dtbGastos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        // Se agrega la informacion al datatable del sector E
        foreach (DataRow objRow in dtbGastos.Rows)
        {
            // Nuevo row de la datatable del sector E
            DataRow objNewRow = objOrdenVenta.dtbSectorE.NewRow();
            // Se inserta el servicio
            objNewRow[0] = objRow[0];
            // Se inserta el importe
            objNewRow[1] = "$" + fn_FormatearMoneda(objRow[1].ToString());
            // Se suma al total de importe
            objOrdenVenta.dTotalImporte += decimal.Parse(objRow[1].ToString().Trim());
            decimal dIva = 0;
            if (objOrdenVenta.bDesglosarIva)
            {
                // Verifica si hay iva 
                if (objRow[1].ToString() == "" || objRow[2].ToString() == "")
                {
                    dIva = 0;
                }
                else
                {
                    // Se calcula el iva
                    dIva = objRow[6].ToString() != "MXN" ? decimal.Parse(objRow[1].ToString().Trim()) * decimal.Parse(objRow[2].ToString().Trim()) : decimal.Parse(objRow[4].ToString());
                }
                dIva = Math.Truncate(100 * dIva) / 100;
                // Se suma a total de iva
                objOrdenVenta.dTotalIva += dIva;
                // Se inserta la taza de iva
                objNewRow[2] = fn_FormatearMoneda((decimal.Parse((objRow[2].ToString() == "" ? "0" : objRow[2].ToString())) * 100).ToString()).ToString() + "%";
                // Se inserta el iva
                objNewRow[3] = "$" + fn_FormatearMoneda(dIva.ToString());
            }
            else
            {
                // Verifica si hay iva 
                if (objRow[1].ToString() == "" || objRow[2].ToString() == "")
                {
                    dIva = 0;
                }
                else
                {
                    // Se calcula el iva
                    dIva = decimal.Parse((objRow[1].ToString() == "" ? "0" : objRow[1].ToString())) * decimal.Parse((objRow[2].ToString() == "" ? "0" : objRow[2].ToString()));
                }
                // Se suma a total de iva
                objOrdenVenta.dTotalIva += dIva;
                // Se inserta la taza de iva
                objNewRow[2] = "0%";
                // Se inserta el iva
                objNewRow[3] = "$0.00";
            }
            // Se calcula la retencion
            //decimal dRetencion = decimal.Parse(objRow[5].ToString().Trim());

            decimal dTasaRetencion = decimal.Parse(objRow[3].ToString().Trim());
            // Calcula la retención.
            decimal dRetencion = dRetencion = objRow[6].ToString() != "MXN" ?
                                dTasaRetencion * decimal.Parse(objRow[1].ToString().Trim()) :
                                decimal.Parse(objRow[5].ToString().Trim());

            // Se suma al total de retencion
            objOrdenVenta.dTotalRetencion += dRetencion;
            // Se inserta la taza de retencion
            objNewRow[4] = decimal.Parse(objRow[3].ToString().Trim()) * 100 + "%";
            // Se inserta la retencion
            objNewRow[5] = "$" + fn_FormatearMoneda(dRetencion.ToString());
            // Se calcula el total
            decimal dTotal = decimal.Parse(objRow[1].ToString().Trim()) + dIva - dRetencion;
            // Se suma al total de totales
            objOrdenVenta.dtotalFinal += dTotal;
            objNewRow[6] = "$" + fn_FormatearMoneda(dTotal.ToString());

            // Se valida el RFC para el cliente 3M MEXICO para mostar el mismo valor de importe que de total en las cuentas de gastos terceros 
            if (objOrdenVenta.sRFC == "TMM720509PYA" && objOrdenVenta.bTimbrada == false && objOrdenVenta.sTipoOrden == "G")
            {
                // se iguala el importe al total 
                objNewRow[1] = objNewRow[6];
                // Se inserta la taza de iva
                objNewRow[2] = "0%";
                // Se inserta el iva
                objNewRow[3] = "$0.00";
                // Se inserta la taza de retencion
                objNewRow[4] = "0%";
                // Se inserta la retencion
                objNewRow[5] = "$0.00";
                // el total de iva se pasa a 0
                objOrdenVenta.dTotalIva = 0;
                // el total de retencion se pasa a 0
                objOrdenVenta.dTotalRetencion = 0;
                // se igualan los totales de importe
                objOrdenVenta.dTotalImporte=objOrdenVenta.dtotalFinal;
            }

            objOrdenVenta.dtbSectorE.Rows.Add(objNewRow);
        }
    }
    #endregion

    #region  OBTENER INFORMACION TIMBRADO PDF
    private void fn_ObtenerInformacionTimbradoPdf(OrdenVenta objOrdenVenta)
    {
        // Instancia clase conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la informacion
        string sQuery = @"SELECT
                        case when ci.idioma = 'Español' then cs.descripcion else cs.descripcionIngles end as sServicio,     
                        SUM(importeConvertido),
                        tasaIva,
                        ISNULL(tasaRetencion, 0)
                        FROM tDetalleOrdenVenta tdov
                        inner join tOrdenVenta tov on tdov.idOrdenVenta = tov.idOrdenVenta
                        inner join cServicio cs on tdov.idServicio = cs.idServicio
                        inner join cIdioma ci on tov.idLenguaje = ci.idIdioma
                        WHERE tdov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @" AND timbrado = 1
                        GROUP BY ci.idioma, cs.descripcion, cs.descripcionIngles, tasaIva, tasaRetencion, idTipoOrdenRegistro";
        // Datatable que retorna la consulta
        DataTable dtbGastos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        // Se agrega la informacion al datatable del sector E
        foreach (DataRow objRow in dtbGastos.Rows)
        {
            // Nuevo row de la datatable del sector E
            DataRow objNewRow = objOrdenVenta.dtbSectorE.NewRow();
            // Se inserta el servicio
            objNewRow[0] = objRow[0];
            // Se inserta el importa
            objNewRow[1] = "$" + fn_FormatearMoneda(objRow[1].ToString());
            // Se suma al total de importe
            objOrdenVenta.dTotalImporte += decimal.Parse(objRow[1].ToString().Trim());
            // Se calcula el iva
            decimal dIva = decimal.Parse(objRow[1].ToString().Trim()) * decimal.Parse(objRow[2].ToString().Trim()) * (decimal)0.01; // Se usa para convertir la tasa de iva a decimal.
            // Se suma a total de iva
            objOrdenVenta.dTotalIva += dIva;
            // Se inserta la taza de iva
            objNewRow[2] = decimal.Parse(objRow[2].ToString().ToString()) + "%";
            // Se inserta el iva
            objNewRow[3] = "$" + fn_FormatearMoneda(dIva.ToString());
            // Se calcula la retencion
            decimal dRetencion = (decimal.Parse(objRow[1].ToString().Trim()) * decimal.Parse(objRow[3].ToString().Trim())) / 100;
            // Se suma al total de retencion
            objOrdenVenta.dTotalRetencion += dRetencion;
            // Se inserta la taza de retencion
            objNewRow[4] = (decimal.Parse(objRow[3].ToString())).ToString() + "%";
            // Se inserta la retencion
            objNewRow[5] = "$" + fn_FormatearMoneda(dRetencion.ToString());
            // Se calcula el total
            decimal dTotal = decimal.Parse(objRow[1].ToString().Trim()) + dIva - dRetencion;
            // Se suma al total de totales
            objOrdenVenta.dtotalFinal += dTotal;
            objNewRow[6] = "$" + fn_FormatearMoneda(dTotal.ToString());
            objOrdenVenta.dtbSectorE.Rows.Add(objNewRow);
        }
    }
    #endregion

    #region OBTONER INFORMACION HONORARIOS PDF
    /// <summary>
    /// Metodo para obtener informacion de honorarios con formato para pdf
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_ObtenerInformacionHonorariosPdf(OrdenVenta objOrdenVenta)
    {
        // Instancia clase conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la informacion
        string sQuery = @"SELECT case when ci.idioma = 'Español' then cs.descripcion else cs.descripcionIngles end as sServicio,     
                            SUM(tdov.importeConvertido) AS sImporte,
                            ISNULL(tdov.tasaIva, 0) AS sTasaIva,
                            ISNULL(tdov.tasaRetencion, 0) AS sTasaRetencion

                            FROM tDetalleOrdenVenta tdov
                            inner join tOrdenVenta tov on tdov.idOrdenVenta = tov.idOrdenVenta
                            inner join cServicio cs on tdov.idServicio = cs.idServicio
                            inner join cIdioma ci on tov.idLenguaje = ci.idIdioma
                            inner join cTipoOrdenVenta ctov on tdov.idTipoOrdenRegistro = ctov.idTipoOrdenVenta
                            WHERE tdov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + " and ctov.tipoOrdenVenta = 'H'";
        // Comprobar si lleva filtrado
        if (objOrdenVenta.iTipoFiltrado != 0 && !(lstItemsFiltrado == null || lstItemsFiltrado.Count == 0))
        {
            if (objOrdenVenta.iTipoFiltrado == 1) //  Aduana
            {
                sQuery += " AND (SELECT tsr.idAduana " +
                          "   FROM tSubReferencia tsr " +
                          "   WHERE tsr.idSubReferencia = tdov.idSubReferencia) IN (" + string.Join(",", objOrdenVenta.lstItemsFiltrado) + ") ";
            }
            else // Subreferencia
            {
                sQuery += " AND tdov.idSubReferencia IN (" + string.Join(",", objOrdenVenta.lstItemsFiltrado) + ") ";
            }
        }
        sQuery += " GROUP BY ci.idioma, cs.descripcion, cs.descripcionIngles, tdov.tasaIva, tdov.tasaRetencion";
        // Datatable que retorna la consulta
        DataTable dtbGastos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        // Se agrega la informacion al datatable del sector E
        foreach (DataRow objRow in dtbGastos.Rows)
        {
            // Nuevo row de la datatable del sector E
            DataRow objNewRow = objOrdenVenta.dtbSectorE.NewRow();
            // Se inserta el servicio
            objNewRow[0] = objRow[0];
            // Se inserta el importa
            objNewRow[1] = "$" + fn_FormatearMoneda(objRow[1].ToString());
            // Se suma al total de importe
            objOrdenVenta.dTotalImporte += decimal.Parse(objRow[1].ToString().Trim());
            // Se calcula el iva
            decimal dIva = decimal.Parse(objRow[1].ToString().Trim()) * decimal.Parse(objRow[2].ToString().Trim()) * (decimal)0.01;
            // Se suma a total de iva
            objOrdenVenta.dTotalIva += dIva;

            //if (decimal.Parse(objRow[4].ToString()) != dIva)
            //{
            //    dIva = decimal.Parse(objRow[4].ToString());
            //}


            // Se inserta la taza de iva
            objNewRow[2] = decimal.Parse(objRow[2].ToString().ToString()) + "%";
            // Se inserta el iva
            objNewRow[3] = "$" + fn_FormatearMoneda(dIva.ToString());
            // Se calcula la retencion
            decimal dRetencion = decimal.Parse(objRow[1].ToString().Trim()) * decimal.Parse(objRow[3].ToString().Trim()) * (decimal)0.01;
            // Se suma al total de retencion
            objOrdenVenta.dTotalRetencion += dRetencion;
            // Se inserta la taza de retencion
            objNewRow[4] = (decimal.Parse(objRow[3].ToString())).ToString() + "%";
            // Se inserta la retencion
            objNewRow[5] = "$" + fn_FormatearMoneda(dRetencion.ToString());
            // Se calcula el total
            decimal dTotal = decimal.Parse(objRow[1].ToString().Trim()) + dIva - dRetencion;
            // Se suma al total de totales
            objOrdenVenta.dtotalFinal += dTotal;
            objNewRow[6] = "$" + fn_FormatearMoneda(dTotal.ToString());
            objOrdenVenta.dtbSectorE.Rows.Add(objNewRow);
        }
    }
    #endregion

    /// <summary>
    /// Funcion para obtener el formato de moneada
    /// </summary>
    /// <param name="sValor"></param>
    /// <returns></returns>
    private string fn_FormatearMoneda(string sValor)
    {
        return new Moneda().fn_FormatearMoneda(sValor);
    }

    #endregion

    #region Generar orden de venda
    public void fn_GenerarHTML(OrdenVenta objOrdenVenta)
    {
        objOrdenVenta.sHTML_TabHead =
            @"
            <li class=""lstTab"">
	            <a id=""ha{TIPO}_{MONEDA}{IVA}"" data-toggle=""tab"" href=""#hdv{TIPO}_{MONEDA}{IVA}"" aria-expanded=""true"">
		            <span class=""glyphicon glyphicon-blackboard icon_green"">
			            &nbsp;
		            </span>
		            {TIPOS} ({MONEDA} - IVA {IVA}%)
	            </a>
            </li>";
        objOrdenVenta.sHTML_TabBody = @"
            <div id=""hdv{TIPO}_{MONEDA}{IVA}"" class=""tab-pane fade in"">
                <div class=""container-fluid"">
	                <div class=""row"">
		   	            <div class=""col-xs-12"">
		                    <div class=""row"">
		                        <div class=""col-md-6 contenedor"" id=""hdiv{TIPO}_{MONEDA}{IVA}_A"">
		                            {SECTOR_A}
		                        </div>
		                        <div class=""col-md-6 contenedor"" id=""hdiv{TIPO}_{MONEDA}{IVA}_B"">
		                            {SECTOR_B}
		                        </div>
		                    </div>
		                    <div class=""row"">
		                        <div class=""col-md-6 contenedor"" id=""hdiv{TIPO}_{MONEDA}{IVA}_C"">
		                            {SECTOR_C}
		                        </div> 
		                    </div>
		                    <br />
		                    <div class=""row"">
		                        <table id=""htbl{TIPO}_{MONEDA}{IVA}_D"" class=""table-border-gris"">
		                            <thead>
		                                <tr>
		                                    <th>MARCAS</th>
		                                    <th>BULTOS</th>
		                                    <th>CLASE</th>
		                                    <th>DESCRIPCIÓN</th>
		                                    <th>PESO BRUTO</th>
		                                </tr>
		                            </thead>
		                            <tbody>
		                                <tr id=""htr{TIPO}_D"">
		                                    {SECTOR_D}
		                                </tr>
		                            </tbody>
		                        </table>
		                    </div>
		                    <br />
		                    <div class=""row"" id=""hdiv{TIPO}_{MONEDA}{IVA}_E"">
		                        {SECTOR_E}
		                </div>
		                <br />
		                <div class=""row"">
		                    <div class=""col-md-4"">
		                        <div id=""hdiv{TIPO}_{MONEDA}{IVA}_F"">
                                {SECTOR_F}
		                        </div>
		                        <span class=""text-center"" style=""font-size: 10px;"">
		                            **EL PAGO DE LA CONTRA PRESTACION SE HACE EN UNA SOLA EXHIBICION**
		                        </span>
		                    </div>
                            <div class=""col-md-7 col-md-offset-1"">
		                        <div id=""hdiv{TIPO}_{MONEDA}{IVA}_F2"">
                                    {D_ADD}
                                    <br />
                                {SECTOR_F2}
		                        </div>
		                    </div>
		                </div>
		                <br />
		                <br />
		                <div class=""row"">
		                    <div class=""col-md-12 text-center"" style=""font-size: 12px;"">
		                        <span id=""hsp{TIPO}_{MONEDA}{IVA}_G"">
                                {SECTOR_G}
                                </span>
		                        <small><b>COMPROBANTE EXPEDIDO DE CONFORMIDAD CON EL ART. 84 DE LA LISR Y DEMAS DISPOSICIONES FISCALES</b></small>
		                    </div>
		                </div>
			            </div>
		            </div>
	            </div>
	            <br />
	            <br />
	            <div class=""row"">
    	            <div class=""col-md-7 col-md-offset-5"">
        	            <button onclick='javascript:fn_GenerarPDF(event);' type=""button"" tipo=""{TIPO}"" moneda=""{MONEDA}"" iva=""{IVA}"" idOrden=""{ORDEN}"" id=""hbtnGenerarProforma_{ID}"" class=""btn btn-default btn-sm {DESGLOSAR}"" title=""Generar Proforma"">
            	            <span class=""fa fa-file fa-green-sm {DESGLOSAR}""></span>&nbsp;Generar Proforma
        	            </button>
                        <button  onclick='javascript:fn_VolverTarificar(event,2);' type=""button"" tipo=""{TIPO}"" moneda=""{MONEDA}"" iva=""{IVA}"" idOrden=""{ORDEN}"" id=""hbtnRecalcularOV_{ID}"" class=""btn btn-primary btn-sm"" title=""Recalcular OV"">
            	            <span class=""fa fa-history fa-white-sm""></span>&nbsp;Recalcular OV
        	            </button>
        	           ";
        // Verifica si se deben mostrar los botones
        objOrdenVenta.fn_VerificarEnvio(objOrdenVenta);
        if (objOrdenVenta.bEnviar)
        {
            objOrdenVenta.sHTML_TabBody += @"<button  onclick='javascript:fn_VolverTarificar(event,1);' type=""button"" tipo=""{TIPO}"" moneda=""{MONEDA}"" iva=""{IVA}"" idOrden=""{ORDEN}"" id=""hbtnVolverTarificar_{ID}"" class=""btn btn-primary btn-sm"" title=""Volver a tarificar"">
            	            <span class=""fa fa-money fa-white-sm""></span>&nbsp;Volver a tarificar
        	            </button>
        	            <button onclick='javascript:fn_MostrarVentanaExtras(event);' type=""button"" tipo=""{TIPO}"" moneda=""{MONEDA}"" iva=""{IVA}"" idOrden=""{ORDEN}"" id=""hbtnActualizarEnviar_{ID}"" class=""btn btn-success btn-sm {DESGLOSAR}"" title=""Actualizar y enviar a SS"">
            	            <span class=""fa fa-save fa-white-sm""></span>&nbsp;Actualizar y enviar a SS
        	            </button>";
        }
        else
        {
            if (iIdUsuario == 1) // Solo acceso a usuario administrador. //El usuario siempre carga este proceo con id 0  porlo que para activar el botón solo es necesario igual a 0 la condición.
            { // Botón ejecuta proceso refacturación. - Regenera el PDF de la factura de Gastos no Timbrados.
                objOrdenVenta.sHTML_TabBody += @"<button onclick='javascript:fn_RegenerarFactura(event);' type=""button"" tipo=""{TIPO}"" moneda=""{MONEDA}"" iva=""{IVA}"" idOrden=""{ORDEN}"" id=""hbtnRegnerarFactura_{ID}"" class=""btn btn-success btn-sm {DESGLOSAR}"" title=""Regenerar Factura"">
            	            <span class=""fa fa-save fa-white-sm""></span>&nbsp;Regenerar Factura
        	            </button>";
            }
            objOrdenVenta.sHTML_TabBody += objOrdenVenta.sMensaje;
        }
        objOrdenVenta.sHTML_TabBody += @"
    	            </div>
	            </div>
            </div>
            ";
        // Instanciar clase security
        Security objSecurity = new Security(objOrdenVenta.iIdOrdenVenta.ToString());
        // Reemplazar
        if (objOrdenVenta.dTasaIva < 1)
            objOrdenVenta.dTasaIva *= 100;

        // Comprobar si lleva addenda personalizada 
        if (objOrdenVenta.fn_DebeLlevarAddendaParticular(objOrdenVenta))
        {
            // Obtener la tabla que se va a generar
            objOrdenVenta.fn_GenerarTablaAddenda(objOrdenVenta);
            // Generar datatable html 
            Utilerias objUtilerias = new Utilerias();
            objUtilerias.sNombre = "htblAddenda{TIPO}_{MONEDA}{IVA}";
            objUtilerias.sClases = "table-border-gris";
            objUtilerias.arrColumnasFiltro = new string[] { };
            objUtilerias.arrColumnasSinFiltro = new string[] {
                "Servicio", "Cantidad", "Importe", "Posición", "Orden Compra"
            };
            objUtilerias.fn_GeneraTabla(objUtilerias, objOrdenVenta.dtbAddenda);
            objOrdenVenta.sSectorF2 = objUtilerias.sContenido;
        }
        else
        {
            objOrdenVenta.sHTML_TabBody = objOrdenVenta.sHTML_TabBody.Replace("{D_ADD}", "");
        }

        objOrdenVenta.sHTML_TabBody = objOrdenVenta.sHTML_TabBody.Replace("{SECTOR_A}", objOrdenVenta.sSectorA);
        objOrdenVenta.sHTML_TabBody = objOrdenVenta.sHTML_TabBody.Replace("{SECTOR_B}", objOrdenVenta.sSectorB.Replace("{IVA}", objOrdenVenta.dTasaIva.ToString("0")));
        objOrdenVenta.sHTML_TabBody = objOrdenVenta.sHTML_TabBody.Replace("{SECTOR_C}", objOrdenVenta.sSectorC.Replace("{IVA}", objOrdenVenta.dTasaIva.ToString("0")));
        objOrdenVenta.sHTML_TabBody = objOrdenVenta.sHTML_TabBody.Replace("{SECTOR_D}", objOrdenVenta.sSectorD);
        objOrdenVenta.sHTML_TabBody = objOrdenVenta.sHTML_TabBody.Replace("{SECTOR_E}", objOrdenVenta.sSectorE);
        objOrdenVenta.sHTML_TabBody = objOrdenVenta.sHTML_TabBody.Replace("{SECTOR_F}", objOrdenVenta.sSectorF);
        objOrdenVenta.sHTML_TabBody = objOrdenVenta.sHTML_TabBody.Replace("{SECTOR_F2}", objOrdenVenta.sSectorF2);
        objOrdenVenta.sHTML_TabBody = objOrdenVenta.sHTML_TabBody.Replace("{SECTOR_G}", objOrdenVenta.sSectorG);

        objOrdenVenta.sHTML_TabHead = objOrdenVenta.sHTML_TabHead.Replace("{TIPO}", objOrdenVenta.sTipoOrden);
        objOrdenVenta.sHTML_TabHead = objOrdenVenta.sHTML_TabHead.Replace("{MONEDA}", objOrdenVenta.sMoneda);
        objOrdenVenta.sHTML_TabHead = objOrdenVenta.sHTML_TabHead.Replace("{IVA}", objOrdenVenta.dTasaIva.ToString("0"));
        objOrdenVenta.sHTML_TabHead = objOrdenVenta.sHTML_TabHead.Replace("{TIPOS}", objOrdenVenta.sTipoOrden);

        objOrdenVenta.sHTML_TabBody = objOrdenVenta.sHTML_TabBody.Replace("{TIPO}", objOrdenVenta.sTipoOrden);
        objOrdenVenta.sHTML_TabBody = objOrdenVenta.sHTML_TabBody.Replace("{MONEDA}", objOrdenVenta.sMoneda);
        objOrdenVenta.sHTML_TabBody = objOrdenVenta.sHTML_TabBody.Replace("{IVA}", objOrdenVenta.dTasaIva.ToString("0"));
        objOrdenVenta.sHTML_TabBody = objOrdenVenta.sHTML_TabBody.Replace("{TIPOS}", objOrdenVenta.sTipoOrden);
        objOrdenVenta.sHTML_TabBody = objOrdenVenta.sHTML_TabBody.Replace("{ORDEN}", objSecurity.Encriptar());
        objOrdenVenta.sHTML_TabBody = objOrdenVenta.sHTML_TabBody.Replace("{DESGLOSAR}", (objOrdenVenta.bDesglosarIva ? "desglosar" : ""));
        objOrdenVenta.sHTML_TabBody = objOrdenVenta.sHTML_TabBody.Replace("{ID}", objOrdenVenta.iIdOrdenVenta.ToString());
    }

    public bool fn_DebeLlevarAddendaParticular(OrdenVenta objOrdenVenta)
    {
        // Instanciar conexion
        Conexion objConexion = new Conexion();
        // Query para ver si lleva addenda personalizada
        
        //string sQuery = @"SELECT CASE WHEN EXISTS (
	       //                 SELECT *
	       //                 FROM 
		      //                   tFolioTransitorio tft
		      //                   JOIN
		      //                   tCliente tc
		      //                   ON tft.idCliente = tc.idCliente
	       //                 WHERE
		      //                  tc.nomCliente IN ('AUDI MEXICO S.A. DE C.V.', 
        //                                          'VOLKSWAGEN DE MEXICO, S.A. DE C.V.')
		      //                  AND
		      //                  tft.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + @"
        //                ) THEN 1 ELSE 0 END";

        string sQuery = @"SELECT CASE WHEN EXISTS (
	                        SELECT *
	                        FROM 
		                         tFolioTransitorio tft
		                         JOIN
		                         tCliente tc
		                         ON tft.idCliente = tc.idCliente
	                        WHERE
		                        tc.rfc IN ('AAU120905KG9','VME640813HF6')
		                        AND
		                        tft.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + @"
                        ) THEN 1 ELSE 0 END";




        // Realiza consulta
        string[] arrRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (arrRes[0] == "1")
        {
            return arrRes[1] == "1";
        }
        return false;
    }

    public void fn_GenerarTablaAddenda(OrdenVenta objOrdenVenta)
    {
        Security oSOrdenVenta = new Security(objOrdenVenta.iIdOrdenVenta.ToString());
        // Obtener si el cliente es audi o vw
        switch (objOrdenVenta.fn_ClienteAddenda(objOrdenVenta))
        {
            // VW
            case 1:
                fn_AgregarRenglonesAddenda(objOrdenVenta);
                // Agrega campos que solo se insertan una vez
                objOrdenVenta.sHTML_TabBody = objOrdenVenta.sHTML_TabBody.Replace("{D_ADD}", @"
                                    <div class=""row"">
                                        <div class=""col-md-8 form-group"">
                                            <label>Archivo:</label><br />
                                            <input type=""file""
                                            class=""file form-control input-sm""
                                            id=""hfleArchivo""
                                            name=""hfleArchivo""
                                            data-fv-notempty=""true""
                                            data-fv-notempty-message=""Seleccione un archivo.""
                                            data-fv-file=""true"" 
                                            data-fv-file-maxsize=""(5120 * 5120 * 5120 * 5120 * 5120) * 2""
                                            data-show-upload=""false""
                                            data-show-preview=""false""
                                            data-bv-excluded=""false"" />
                                        </div>
                                        <div class=""col-md-4 form-group"">
                                            <br />
                                            <label class=""btn btn-greenS btn-md input-md"" id=""hbtnCargar"" " +
                                            " onclick=\"javascript:fn_CargarArchivo('" + oSOrdenVenta.Encriptar() + "');\">Cargar</label>" +
                                        @"</div>
                                     </div>
                                    <div class=""row"">
                                        <div class=""col-md-6"">
                                            <label>Nombre solicitante</label>
                                        </div>
                                        <div class=""col-md-6"">
                                            <label>Correo solicitante</label>
                                        </div>
                                    </div>
                                    <div class=""row"">
                                        <div class=""col-md-6"">
                                            <input type=""text"" id=""htxtNombreSolicitante{TIPO}_{MONEDA}{IVA}"" name=""htxtNombreSolicitante{TIPO}_{MONEDA}{IVA}"" class=""input-sm form-control"" value="""">
                                        </div>
                                        <div class=""col-md-6"">
                                            <input type=""text"" id=""htxtCorreoSolicitante{TIPO}_{MONEDA}{IVA}"" name=""htxtCorreoSolicitante{TIPO}_{MONEDA}{IVA}"" class=""input-sm form-control"" value="""">
                                        </div>
                                    </div>
                ");
                break;
            // Audi
            case 0:
                fn_AgregarRenglonesAddenda(objOrdenVenta);
                // Agrega campos que solo se insertan una vez
                objOrdenVenta.sHTML_TabBody = objOrdenVenta.sHTML_TabBody.Replace("{D_ADD}", @"
                                    <div class=""row"">
                                        <div class=""col-md-6"">
                                            <label>Correo solicitante</label>
                                        </div>
                                    </div>
                                    <div class=""row"">
                                        <div class=""col-md-6"">
                                            <input type=""text"" id=""htxtCorreoSolicitante{TIPO}_{MONEDA}{IVA}"" name=""htxtCorreoSolicitante{TIPO}_{MONEDA}{IVA}"" class=""input-sm form-control"" value="""">
                                        </div>
                                    </div>
                ");
                break;
            default:
                break;
        }
    }

    private void fn_AgregarRenglonesAddenda(OrdenVenta objOrdenVenta)
    {
        // Obtener numero de renglones a añadir
        objOrdenVenta.dtbAddenda = new DataTable();
        objOrdenVenta.dtbAddenda = objOrdenVenta.fn_ObtenerRenglonesAddenda(objOrdenVenta, 0);
        objOrdenVenta.dtbAddenda.Columns.AddRange(new DataColumn[]
        {
                    new DataColumn("posicion"),
                    new DataColumn("ordenCompra")
        });
        for (int i = 0; i < objOrdenVenta.dtbAddenda.Rows.Count; i++)
        {
            DataRow objRow = objOrdenVenta.dtbAddenda.Rows[i];
            objRow["posicion"] =
                objOrdenVenta.fn_ObtenerInputAddenda(
                    "posicion",
                    i,
                    "",
                    true);
            objRow["ordenCompra"] =
                objOrdenVenta.fn_ObtenerInputAddenda(
                    "ordenCompra",
                    i,
                    "",
                    true);
        }
    }

    private string fn_ObtenerInputAddenda(string sCampo, int iIndice, string sValor, bool bEditable)
    {
        return "<input " + (bEditable ? "" : "disabled") + " type='text' id='htxt" + sCampo + "_" + iIndice + "_{TIPO}_{MONEDA}{IVA}' " +
                "name='htxt" + sCampo + "{TIPO}_{MONEDA}{IVA}' class='input-sm form-control' value='" + sValor + "' index='" + iIndice + "'/>";
    }

    public DataTable fn_ObtenerRenglonesAddenda(OrdenVenta objOrdenVenta, int iCliente)
    {
        // Instanciar conexion
        Conexion objConexion = new Conexion();
        // Query para ver si lleva addenda personalizada
        string sQuery = objOrdenVenta.fn_ObtenerQueryAddenda(objOrdenVenta, iCliente);
        // Realiza consulta
        DataTable dtbRenglonesAddenda = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        return dtbRenglonesAddenda;
    }

    public string fn_ObtenerQueryAddenda(OrdenVenta objOrdenVenta, int iCliente)
    {
        switch (iCliente)
        {
            // Audi
            case 0:
                return @"SELECT 
                            '<label>'+cs.descripcion+'</label>' AS servicio,
							CONVERT(VARCHAR, SUM(tdo.cantidad)) cantidad,
							CONVERT(VARCHAR, ROUND(SUM(tdo.importeConvertido),2)) importe	
						FROM tDetalleOrdenVenta tdo
	                    JOIN
	                        cServicio cs
	                        ON tdo.idServicio = cs.idServicio 
						WHERE tdo.idOrdenVenta= " + objOrdenVenta.iIdOrdenVenta + @"
                        GROUP BY cs.descripcion";
            // VW
            case 1:
                return @"SELECT
							(SELECT cs.descripcion
							 FROM cServicio cs
							 WHERE cs.idServicio = tdov.idServicio) servicio,
							CONVERT(VARCHAR, tdov.cantidad) cantidad,
							CONVERT(VARCHAR, tdov.importe) importe	
						FROM tOrdenVenta tov
						INNER JOIN tDetalleOrdenVenta tdov on tov.idOrdenVenta=tdov.idOrdenVenta
						INNER JOIN cServicio cs on cs.idServicio=tdov.idServicio
						INNER JOIN tFactura tf on tf.idFactura=tdov.idFactura
						WHERE tov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @" 
                        ORDER BY tdov.idDetalleOrden";
            default:
                return @"";
        }
    }

    public int fn_ClienteAddenda(OrdenVenta objOrdenVenta)
    {
        // Instanciar conexion
        Conexion objConexion = new Conexion();
        // Query para ver si lleva addenda personalizada
        string sQuery = @"SELECT 
		                    CASE WHEN tc.rfc = 'AAU120905KG9'THEN 
			                    0
		                    WHEN tc.rfc = 'VME640813HF6' THEN 
			                    1
		                    ELSE 
			                    -1
		                    END
	                    FROM
		                     tFolioTransitorio tft
		                     JOIN
		                     tCliente tc
		                     ON tft.idCliente = tc.idCliente
	                    WHERE
		                    tft.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio;
        // Realiza consulta
        string[] arrRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (arrRes[0] == "1")
        {
            return int.Parse(arrRes[1]);
        }
        return -1;
    }

    /// <summary>
    /// Funcion para actualizar la cuenta de gastos cuando solo se tiene el id de la orden de venta
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    public void fn_ActualizarCuentaOrden(OrdenVenta objOrdenVenta)
    {
        //Instanciamos clase de conexión
        Conexion oConexion = new Conexion();
        //Generamos el SP
        string sRes = oConexion.generarSP("pa_ActualizarCuentaOrden", 0);
        //Creamos arreglo para guardar resultado del store
        string[] sResOut;
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {
            //Agregamos parametros al sp
            oConexion.agregarParametroSP("@iIdOrdenVenta", System.Data.SqlDbType.Int, objOrdenVenta.iIdOrdenVenta.ToString());
            oConexion.agregarParametroSP("@sCuentaGastos", System.Data.SqlDbType.VarChar, objOrdenVenta.sCuentaGastos.ToString());
            oConexion.agregarParametroSP("@sAduana", System.Data.SqlDbType.VarChar, objOrdenVenta.sAduana.ToString());
            oConexion.agregarParametroSP("@sCveAduana", System.Data.SqlDbType.VarChar, objOrdenVenta.sClaveAduana.ToString());
            oConexion.agregarParametroSP("@sPedimento", System.Data.SqlDbType.VarChar, objOrdenVenta.sPedimento.ToString());
            oConexion.agregarParametroSP("@sObservaciones", System.Data.SqlDbType.VarChar, objOrdenVenta.sObservaciones.ToString());
            oConexion.agregarParametroSP("@dTotalAjustado", System.Data.SqlDbType.Decimal, objOrdenVenta.dTotalAjustado.ToString());
            //Ejecutamos el procedimiento
            sResOut = oConexion.ejecutarProcOUTPUT_INT("@sResOut");
            if (sResOut[0] == "1")
            {
                //Se retorna el mensaje de éxito
                objOrdenVenta.iResultado = 1;
            }
            else
            {
                //Se retorna mensaje de error
                objOrdenVenta.iResultado = 0;
            }
        }
    }

    /// <summary>
    /// Metodo para guardar o actualizar una orden de venta
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    public void fn_GuardarActualizar(OrdenVenta objOrdenVenta)
    {
        //Instanciamos clase de conexión
        Conexion oConexion = new Conexion();
        //Generamos el SP
        string sRes = oConexion.generarSP("pa_GuardarOrdenVenta", 0);
        //Creamos arreglo para guardar resultado del store
        string[] sResOut;
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {
            //Agregamos parametros al sp
            oConexion.agregarParametroSP("@iIdFolioTransitorio", System.Data.SqlDbType.Int, objOrdenVenta.iIdFolioTransitorio.ToString());
            oConexion.agregarParametroSP("@sFolioOrdenVenta", System.Data.SqlDbType.VarChar, objOrdenVenta.sFolioOrdenVenta);
            oConexion.agregarParametroSP("@sMoneda", System.Data.SqlDbType.VarChar, objOrdenVenta.sMoneda);
            oConexion.agregarParametroSP("@sTipoOrden", System.Data.SqlDbType.VarChar, objOrdenVenta.sTipoOrden);
            oConexion.agregarParametroSP("@dTipoCambio", System.Data.SqlDbType.Decimal, objOrdenVenta.dTipoCambio.ToString());
            oConexion.agregarParametroSP("@sIdioma", System.Data.SqlDbType.VarChar, objOrdenVenta.sIdioma);
            oConexion.agregarParametroSP("@bTimbrada", System.Data.SqlDbType.Bit, objOrdenVenta.bTimbrada.ToString());
            oConexion.agregarParametroSP("@sSubreferencias", System.Data.SqlDbType.VarChar, String.Join(",", objOrdenVenta.lstSubreferencias.ToArray()));
            oConexion.agregarParametroSP("@dIva", System.Data.SqlDbType.Decimal, objOrdenVenta.dTasaIva.ToString());
            oConexion.agregarParametroSP("@iOficina", System.Data.SqlDbType.Int, objOrdenVenta.iOficina.ToString());
            //Ejecutamos el procedimiento
            sResOut = oConexion.ejecutarProcOUTPUT_INT("@sResOut");
            if (sResOut[0] == "1")
            {
                //Se retorna el mensaje de éxito
                objOrdenVenta.iResultado = 1;
                objOrdenVenta.iIdOrdenVenta = int.Parse(sResOut[1].ToString());
            }
            else
            {
                //Se retorna mensaje de error
                objOrdenVenta.iResultado = 0;
            }
        }
    }

    public void fn_ConsultarPedimentos(OrdenVenta objOrdenVenta)
    {
        // Instanciar conexion
        Conexion objConexion = new Conexion();
        // Query para obtener las subreferencias del folio que necesiten ser consultados
        string sQuery = @"SELECT tsr.idSubReferencia
	                        FROM tPedimento tp
		                         JOIN tSubReferencia tsr
		                         ON tp.idAduana = tsr.idAduana AND
			                        tp.idPatente = tsr.idPatente AND
			                        TRIM(tp.pedimento) = TRIM(tsr.pedimento)
		                         JOIN tDetalleOrdenVenta tdov
		                         ON tdov.idSubReferencia = tsr.idSubReferencia
	                        WHERE tdov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @" AND tp.idEstatus NOT IN (4, 5)";
        // Realiza consulta
        List<string> lstResultados = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
        if (lstResultados[0] == "1")
        {
            Pedimento objPedimento = new Pedimento();
            for (int i = 1; i < lstResultados.Count; i++)
            {
                objPedimento.fn_ActualizarPedimentosDesdeGlobalSAAI(int.Parse(lstResultados[1]));
            }
        }
    }

    public bool fn_ValidarPedimentos(OrdenVenta objOrdenVenta)
    {
        // Instanciar conexion
        Conexion objConexion = new Conexion();
        // Query para ver si estan bien los pedimentos
        string sQuery = @"IF NOT EXISTS (
	                        SELECT *
	                        FROM tPedimento tp
		                         JOIN tSubReferencia tsr
		                         ON tp.idAduana = tsr.idAduana AND
			                        tp.idPatente = tsr.idPatente AND
			                        TRIM(tp.pedimento) = TRIM(tsr.pedimento)
		                         JOIN tDetalleOrdenVenta tdov
		                         ON tdov.idSubReferencia = tsr.idSubReferencia
	                        WHERE tdov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @" AND tp.idEstatus NOT IN (4, 5)
                        ) BEGIN
	                        SELECT 1
                        END ELSE BEGIN
	                        SELECT 0
                        END";
        // Realiza consulta
        string[] arrRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (arrRes[0] == "1")
        {
            return arrRes[1] == "1";
        }
        return false;
    }

    /// <summary>
    /// Metodo para enviar a sun sistem
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    public void fn_EnviarASun(OrdenVenta objOrdenVenta)
    {
        // Actualizar cuenta de gastos
        objOrdenVenta.fn_ActualizarCuentaOrden(objOrdenVenta);
        // Consultar pedimentos
        //objOrdenVenta.fn_ConsultarPedimentos(objOrdenVenta);
        // Validar pedimentos s
        //if (!fn_ValidarPedimentos(objOrdenVenta))
        //{
        //    objOrdenVenta.iResultado = 0;
        //    objOrdenVenta.sMensaje = "No se pudieron consultar todos los pedimentos de la orden";
        //    return;
        //}
        //Instanciamos clase de conexión
        Conexion oConexion = new Conexion();
        // Verificar si lleva addenda
        if (objOrdenVenta.fn_EnviarAddenda(objOrdenVenta))
        {
            string sQuery = @"SELECT (SELECT tft.idCliente FROM tFolioTransitorio tft WHERE tft.idFolioTransitorio = tov.idFolioTransitorio) 
                               FROM tOrdenVenta tov 
                               WHERE tov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta;
            string[] arrRes = oConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (arrRes[0] == "1")
            {
                // Llamar metodo de enviar addenda
                Addenda objAddenda = new Addenda();
                objAddenda.idOrdenVenta = objOrdenVenta.iIdOrdenVenta;
                objAddenda.iIdCliente = int.Parse(arrRes[1]);
                // Verifica si se tiene información particular
                if (objOrdenVenta.lstDatosAddenda.Count != 0 && (
                    objAddenda.iIdCliente == 734 || objAddenda.iIdCliente == 642))
                {
                    // Obtiene la tabla a insertar
                    objAddenda.fn_obtenerDT(objAddenda);
                    // Llena los datos obtenidos de la vista
                    objOrdenVenta.fn_ConstruirDtbAddenda(objAddenda, objOrdenVenta);
                }
                // Envia la addenda
                objAddenda.fn_enviarAddenda(objAddenda, objOrdenVenta.iIdUsuario);
                objOrdenVenta.iResultado = objAddenda.iResultado;
                objOrdenVenta.sMensaje = objAddenda.sMensaje;
            }
            else
            {
                objOrdenVenta.iResultado = 0;
                objOrdenVenta.sMensaje = "Hubo un error al obtener el cliente de la orden";
            }
        }
        if (objOrdenVenta.iResultado != 0)
        {
            //Generamos el SP
            string sRes = oConexion.generarSP("pa_OrdenVenta_ION", 0);
            //Creamos arreglo para guardar resultado del store
            string[] sResOut;
            //Si el procedimiento se generó correctamente
            if (sRes == "1")
            {
                //Agregamos parametros al sp
                oConexion.agregarParametroSP("@iIdOrdenVenta", System.Data.SqlDbType.Int, objOrdenVenta.iIdOrdenVenta.ToString());
                oConexion.agregarParametroSP("@sRefOperativa", System.Data.SqlDbType.VarChar, objOrdenVenta.sRefOperativa);
                oConexion.agregarParametroSP("@sMetodoPago", System.Data.SqlDbType.VarChar, objOrdenVenta.sMetodoPago);
                oConexion.agregarParametroSP("@sPeriodo", System.Data.SqlDbType.Date, DateTime.ParseExact(objOrdenVenta.sPeriodo, "dd/MM/yyyy", null).ToString());
                oConexion.agregarParametroSP("@sUsoCFDI", System.Data.SqlDbType.VarChar, objOrdenVenta.sUsoCFDI);//**********#########************
                //Ejecutamos el procedimiento
                sResOut = oConexion.ejecutarProcOUTPUT_INT("@sResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objOrdenVenta.iResultado = 1;
                }
                else
                {
                    //Se retorna mensaje de error
                    objOrdenVenta.iResultado = 0;
                    objOrdenVenta.sMensaje = "Error al insertar la orden de venta en la tabla de paso";
                    return;
                }
            }
        }
    }

    private void fn_ConstruirDtbAddenda(Addenda objAddenda, OrdenVenta objOrdenVenta)
    {

        // Verificar si datos addenda lleva 3 o 4 columnas
        if (objAddenda.iIdCliente == 642) // Audi
        {
            for (int i = 0; i < objOrdenVenta.lstDatosAddenda.Count; i++)
            {
                objAddenda.dt_Resultado.Rows[i]["correoSolicitante"] =
                objOrdenVenta.sCorreoSolicitante;
                objAddenda.dt_Resultado.Rows[i]["posicion"] =
                    objOrdenVenta.lstDatosAddenda[i][0];
                objAddenda.dt_Resultado.Rows[i]["numeroOrdenCompra"] =
                    objOrdenVenta.lstDatosAddenda[i][1];
            }
        }
        else // VW
        {
            for (int i = 0; i < objAddenda.dt_Resultado.Rows.Count; i++)
            {
                objAddenda.dt_Resultado.Rows[i]["nombreSolicitante"] =
                    objOrdenVenta.sNombreSolicitante;
                objAddenda.dt_Resultado.Rows[i]["correoSolicitante"] =
                    objOrdenVenta.sCorreoSolicitante;
                for (int c = 0; c < objOrdenVenta.lstDatosAddenda.Count; c++)
                {
                    if (objAddenda.dt_Resultado.Rows[i]["descripcionMaterial"].ToString() == objOrdenVenta.lstDatosAddenda[c][2])
                    {
                        objAddenda.dt_Resultado.Rows[i]["posicion"] =
                            objOrdenVenta.lstDatosAddenda[c][0];
                        objAddenda.dt_Resultado.Rows[i]["ordenCompra"] =
                            objOrdenVenta.lstDatosAddenda[c][1];
                    }
                }
            }
        }
    }

    public void fn_EnviarASunDirecto(OrdenVenta objOrdenVenta)
    {
        //Instanciamos clase de conexión
        Conexion oConexion = new Conexion();
        //Generamos el SP
        string sRes = oConexion.generarSP("pa_OrdenVenta_ION", 0);
        //Creamos arreglo para guardar resultado del store
        string[] sResOut;
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {
            //Agregamos parametros al sp
            oConexion.agregarParametroSP("@iIdOrdenVenta", System.Data.SqlDbType.Int, objOrdenVenta.iIdOrdenVenta.ToString());
            //Ejecutamos el procedimiento
            sResOut = oConexion.ejecutarProcOUTPUT_INT("@sResOut");
            if (sResOut[0] == "1")
            {
                //Se retorna el mensaje de éxito
                objOrdenVenta.iResultado = 1;
            }
            else
            {
                //Se retorna mensaje de error
                objOrdenVenta.iResultado = 0;
                objOrdenVenta.sMensaje = "Error al insertar la orden de venta en la tabla de paso";
            }
        }
        // Verificar si lleva addenda
        string sQuery = "SELECT COUNT(*) " +
                        "FROM tCamposAddendaIONClientes tcac " +
                        "WHERE tcac.idCliente IN ( " +
                        "    SELECT (SELECT tft.idCliente FROM tFolioTransitorio tft WHERE tft.idFolioTransitorio = tov.idFolioTransitorio) " +
                        "    FROM tOrdenVenta tov " +
                        "    WHERE tov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + " " +
                        ")";
        string[] res = oConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (res[0] == "1")
        {
            if (int.Parse(res[1]) > 0)
            {
                if (objOrdenVenta.fn_EnviarAddenda(objOrdenVenta))
                {
                    sQuery = @"SELECT (SELECT tft.idCliente FROM tFolioTransitorio tft WHERE tft.idFolioTransitorio = tov.idFolioTransitorio) 
                               FROM tOrdenVenta tov 
                               WHERE tov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta;
                    res = oConexion.ejecutarConsultaRegistroSimple(sQuery);
                    if (res[0] == "1")
                    {
                        // Llamar metodo de enviar addenda
                        Addenda objAddenda = new Addenda();
                        objAddenda.idOrdenVenta = objOrdenVenta.iIdOrdenVenta;
                        objAddenda.iIdCliente = int.Parse(res[1]);
                        objAddenda.fn_enviarAddenda(objAddenda, objOrdenVenta.iIdUsuario);
                        objOrdenVenta.iResultado = objAddenda.iResultado;
                        objOrdenVenta.sMensaje = objAddenda.sMensaje;
                    }
                    else
                    {
                        objOrdenVenta.iResultado = 0;
                        objOrdenVenta.sMensaje = "Hubo un error al obtener el cliente de la orden";
                    }
                }
            }
        }
    }

    public bool fn_EnviarAddenda(OrdenVenta objOrdenVenta)
    {
        /*
        Conexion objConexion = new Conexion();
        string sQuery = @"SELECT 
                                (CASE WHEN folioOrdenVenta LIKE 'HON%' OR timbrada = 1 THEN 1 ELSE 0 END)
                            FROM tOrdenVenta
                            WHERE idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta;
        string[] arrRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if(arrRes[0] == "1")
        {
            if(arrRes[1] == "1")
            {
                return true;
            }
        }
        return false;*/
        return true;
    }

    /// <summary>
    /// Metodo para agrupar las ordenes de acuerdo a iva y moneda
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    public void fn_AgruparOrden(OrdenVenta objOrdenVenta)
    {
        // Lista con ordenes creadas
        objOrdenVenta.lstOrdenes = new List<OrdenVenta>();
        // Comprobar si es de tipo honorario
        if (objOrdenVenta.sTipoOrden != "H")
        {
            // Comprobar es del tipo gastos
            if (objOrdenVenta.sTipoOrden == "G")
            {

                // Se instancia objeto de la clase conexion
                Conexion objConexion = new Conexion();
                // string de la query para realizar la separacion por grupos
                string sQuery = "SELECT DISTINCT " +
                        "    tf.idSubReferencia AS sServicio, " +
                        "    tsf.porcentajeIVA AS sTasaIva " +
                        "FROM " +
                        "    tServicioFactura tsf " +
                        "    INNER JOIN " +
                        "    tFactura tf " +
                        "    ON tsf.idFactura = tf.idFactura " +
                        "    INNER JOIN " +
                        "    tProvServicioConcepto tpsc " +
                        "    ON tpsc.idProvServicioConcepto = tsf.idProvServicioConcepto " +
                        "    INNER JOIN " +
                        "    cServicio cs " +
                        "    ON tpsc.idServicio = cs.idServicio " +
                        "WHERE " +
                        "    tf.idSubReferencia IN (SELECT idSubReferencia FROM tFolioTransitorioSubReferencia WHERE idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + ")";
                // Se recupera una datatable
                DataTable dtbGrupos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
                // Se crean tres listas para contener las subreferencias 
                List<string> lstSubReferencias8 = new List<string>();
                List<string> lstSubReferencias16 = new List<string>();
                List<string> lstSubReferencias0 = new List<string>();
                // Ciclo para insertar las tablas en cada subreferencia
                foreach (DataRow objRow in dtbGrupos.Rows)
                {
                    // Se comprueba el iva
                    if (objRow[1].ToString() == "16" || objRow[1].ToString() == "0.16" || objRow[1].ToString() == "0,16")
                    {
                        lstSubReferencias16.Add(objRow[0].ToString());
                    }
                    else if (objRow[1].ToString() == "8" || objRow[1].ToString() == "0.08" || objRow[1].ToString() == "0,08")
                    {
                        lstSubReferencias8.Add(objRow[0].ToString());
                    }
                    else
                    {
                        lstSubReferencias0.Add(objRow[0].ToString());
                    }
                }
                // Se generan las ordenes de venta
                if (lstSubReferencias8.Count != 0)
                {
                    OrdenVenta objOrden = new OrdenVenta();
                    objOrden.sTipoOrden = objOrdenVenta.sTipoOrden;
                    objOrden.iIdFolioTransitorio = objOrdenVenta.iIdFolioTransitorio;
                    objOrden.sMoneda = objOrdenVenta.sMoneda;
                    objOrden.dTipoCambio = objOrdenVenta.dTipoCambio;
                    objOrden.dTasaIva = 8;
                    objOrden.sFolioOrdenVenta = "";
                    objOrden.sIdioma = objOrdenVenta.sIdioma;
                    objOrden.lstSubreferencias = lstSubReferencias8;
                    objOrden.bDesglosarIva = objOrdenVenta.bDesglosarIva;
                    objOrden.iOficina = objOrdenVenta.iOficina;
                    objOrden.bTimbrada = objOrdenVenta.bTimbrada;
                    objOrden.fn_GenerarOrden(objOrden);
                    lstOrdenes.Add(objOrden);
                }
                if (lstSubReferencias16.Count != 0)
                {
                    OrdenVenta objOrden = new OrdenVenta();
                    objOrden.sTipoOrden = objOrdenVenta.sTipoOrden;
                    objOrden.iIdFolioTransitorio = objOrdenVenta.iIdFolioTransitorio;
                    objOrden.sMoneda = objOrdenVenta.sMoneda;
                    objOrden.dTipoCambio = objOrdenVenta.dTipoCambio;
                    objOrden.sFolioOrdenVenta = "";
                    objOrden.dTasaIva = 16;
                    objOrden.sIdioma = objOrdenVenta.sIdioma;
                    objOrden.lstSubreferencias = lstSubReferencias16;
                    objOrden.bDesglosarIva = objOrdenVenta.bDesglosarIva;
                    objOrden.iOficina = objOrdenVenta.iOficina;
                    objOrden.bTimbrada = objOrdenVenta.bTimbrada;
                    objOrden.fn_GenerarOrden(objOrden);
                    lstOrdenes.Add(objOrden);
                }
                if (lstSubReferencias0.Count != 0)
                {
                    OrdenVenta objOrden = new OrdenVenta();
                    objOrden.sTipoOrden = objOrdenVenta.sTipoOrden;
                    objOrden.iIdFolioTransitorio = objOrdenVenta.iIdFolioTransitorio;
                    objOrden.sMoneda = objOrdenVenta.sMoneda;
                    objOrden.dTipoCambio = objOrdenVenta.dTipoCambio;
                    objOrden.sFolioOrdenVenta = "";
                    objOrden.dTasaIva = 0;
                    objOrden.sIdioma = objOrdenVenta.sIdioma;
                    objOrden.lstSubreferencias = lstSubReferencias0;
                    objOrden.bDesglosarIva = objOrdenVenta.bDesglosarIva;
                    objOrden.iOficina = objOrdenVenta.iOficina;
                    objOrden.bTimbrada = objOrdenVenta.bTimbrada;
                    objOrden.fn_GenerarOrden(objOrden);
                    lstOrdenes.Add(objOrden);
                }
            }
            else if (objOrdenVenta.sTipoOrden == "I")// Tipo impuestos
            {

                // Se instancia objeto de la clase conexion
                Conexion objConexion = new Conexion();
                // string de la query para realizar la separacion por grupos
                string sQuery = "SELECT DISTINCT " +
                                "    ti.idSubReferencia AS sSubReferencia, " +
                                "    0 AS sTasaIva  " +
                                "FROM " +
                                "    (SELECT DISTINCT ti.idSubreferencia, x.idServicio, x.idContribucion FROM " +
                                "    tImpuesto ti, (SELECT idContribucion, idServicio, tsc.idClientePrimario, tsc.idClienteSecundario  " +
                                "                    FROM tServicioContribucion tsc) AS x " +
                                "    WHERE idSubreferencia = (SELECT " +
                                "                            idSubreferencia " +
                                "                          FROM  " +
                                "                            tFolioTransitorioSubReferencia " +
                                "                          WHERE  " +
                                "                            idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + ") AND (ti.idCliente = x.idClientePrimario OR ti.idCliente = x.idClienteSecundario)  " +
                                "    ) AS ti " +
                                "    INNER JOIN cContribucion cc " +
                                "    ON ti.idContribucion = cc.idContribucion " +
                                "UNION  " +
                                "SELECT DISTINCT " +
                                "    ti.idSubReferencia AS sSubReferencia, " +
                                "    0 AS sTasaIva  " +
                                "FROM " +
                                "    (SELECT DISTINCT ti.idSubreferencia, x.idServicio, x.idContribucion FROM " +
                                "    tImpuesto ti, (SELECT idContribucion, idServicio  " +
                                "                    FROM tServicioContribucion tsc " +
                                "                    WHERE idClientePrimario IS NULL AND idClienteSecundario IS NULL) AS x " +
                                "    WHERE idSubreferencia = (SELECT " +
                                "                            idSubreferencia " +
                                "                          FROM " +
                                "                            tFolioTransitorioSubReferencia " +
                                "                          WHERE " +
                                "                            idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + ") " +
                                "    ) AS ti " +
                                "    INNER JOIN cContribucion cc " +
                                "    ON ti.idContribucion = cc.idContribucion ";
                // Se recupera una datatable
                DataTable dtbGrupos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
                // Se crean tres listas para contener las subreferencias 
                List<string> lstSubReferencias8 = new List<string>();
                List<string> lstSubReferencias16 = new List<string>();
                List<string> lstSubReferencias0 = new List<string>();
                // Ciclo para insertar las tablas en cada subreferencia
                foreach (DataRow objRow in dtbGrupos.Rows)
                {
                    // Se comprueba el iva
                    if (objRow[1].ToString() == "16" || objRow[1].ToString() == "0.16" || objRow[1].ToString() == "0,16")
                    {
                        lstSubReferencias16.Add(objRow[0].ToString());
                    }
                    else if (objRow[1].ToString() == "8" || objRow[1].ToString() == "0.08" || objRow[1].ToString() == "0,08")
                    {
                        lstSubReferencias8.Add(objRow[0].ToString());
                    }
                    else
                    {
                        lstSubReferencias0.Add(objRow[0].ToString());
                    }
                }
                // Se generan las ordenes de venta
                if (lstSubReferencias8.Count != 0)
                {
                    OrdenVenta objOrden = new OrdenVenta();
                    objOrden.sTipoOrden = objOrdenVenta.sTipoOrden;
                    objOrden.iIdFolioTransitorio = objOrdenVenta.iIdFolioTransitorio;
                    objOrden.sMoneda = objOrdenVenta.sMoneda;
                    objOrden.dTipoCambio = objOrdenVenta.dTipoCambio;
                    objOrden.dTasaIva = 8;
                    objOrden.sFolioOrdenVenta = "";
                    objOrden.sIdioma = objOrdenVenta.sIdioma;
                    objOrden.lstSubreferencias = lstSubReferencias8;
                    objOrden.bDesglosarIva = objOrdenVenta.bDesglosarIva;
                    objOrden.iOficina = objOrdenVenta.iOficina;
                    objOrden.bTimbrada = objOrdenVenta.bTimbrada;
                    objOrden.fn_GenerarOrden(objOrden);
                    lstOrdenes.Add(objOrden);
                }
                if (lstSubReferencias16.Count != 0)
                {
                    OrdenVenta objOrden = new OrdenVenta();
                    objOrden.sTipoOrden = objOrdenVenta.sTipoOrden;
                    objOrden.iIdFolioTransitorio = objOrdenVenta.iIdFolioTransitorio;
                    objOrden.sMoneda = objOrdenVenta.sMoneda;
                    objOrden.dTipoCambio = objOrdenVenta.dTipoCambio;
                    objOrden.sFolioOrdenVenta = "";
                    objOrden.dTasaIva = 16;
                    objOrden.sIdioma = objOrdenVenta.sIdioma;
                    objOrden.lstSubreferencias = lstSubReferencias16;
                    objOrden.bDesglosarIva = objOrdenVenta.bDesglosarIva;
                    objOrden.iOficina = objOrdenVenta.iOficina;
                    objOrden.bTimbrada = objOrdenVenta.bTimbrada;
                    objOrden.fn_GenerarOrden(objOrden);
                    lstOrdenes.Add(objOrden);
                }
                if (lstSubReferencias0.Count != 0)
                {
                    OrdenVenta objOrden = new OrdenVenta();
                    objOrden.sTipoOrden = objOrdenVenta.sTipoOrden;
                    objOrden.iIdFolioTransitorio = objOrdenVenta.iIdFolioTransitorio;
                    objOrden.sMoneda = objOrdenVenta.sMoneda;
                    objOrden.dTipoCambio = objOrdenVenta.dTipoCambio;
                    objOrden.sFolioOrdenVenta = "";
                    objOrden.dTasaIva = 0;
                    objOrden.sIdioma = objOrdenVenta.sIdioma;
                    objOrden.lstSubreferencias = lstSubReferencias0;
                    objOrden.bDesglosarIva = objOrdenVenta.bDesglosarIva;
                    objOrden.iOficina = objOrdenVenta.iOficina;
                    objOrden.bTimbrada = objOrdenVenta.bTimbrada;
                    objOrden.fn_GenerarOrden(objOrden);
                    lstOrdenes.Add(objOrden);
                }
            }
            else // Impuestos honorarios
            {

                // Se instancia objeto de la clase conexion
                Conexion objConexion = new Conexion();
                // string de la query para realizar la separacion por grupos
                string sQuery = "SELECT DISTINCT * " +
                                "    FROM " +
                                "    (SELECT DISTINCT   " +
                                "        tf.idSubReferencia AS idSubReferencia, " +
                                "        vcf.TasaIva AS sTasaIva " +
                                "    FROM  " +
                                "        tServicioFactura tsf  " +
                                "            INNER JOIN  " +
                                "        v_ConceptosFactura vcf  " +
                                "        ON tsf.idFactura = vcf.idFactura  " +
                                "            INNER JOIN " +
                                "        tFactura tf " +
                                "        ON tsf.idFactura = tf.idFactura " +
                                "    WHERE idSubReferencia IN(SELECT " +
                                "                                idSubReferencia  " +
                                "                             FROM  " +
                                "                                tFolioTransitorioSubReferencia  " +
                                "                             WHERE  " +
                                "                                idFolioTransitorio =  " + objOrdenVenta.iIdFolioTransitorio + ") " +
                                "    UNION  " +
                                "    SELECT DISTINCT " +
                                "        idSubReferencia, " +
                                "        cs.iva * 100 " +
                                "    FROM  " +
                                "        tDetallePCC tdp  " +
                                "        INNER JOIN  " +
                                "        cServicio cs  " +
                                "        ON tdp.idServicio = cs.idServicio  " +
                                "    WHERE idSubReferencia IN(SELECT  " +
                                "                                idSubReferencia " +
                                "                             FROM  " +
                                "                                tFolioTransitorioSubReferencia  " +
                                "                             WHERE  " +
                                "                                idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + ")) AS tbl";
                // Se recupera una datatable
                DataTable dtbGrupos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
                // Se crean tres listas para contener las subreferencias 
                List<string> lstSubReferencias8 = new List<string>();
                List<string> lstSubReferencias16 = new List<string>();
                List<string> lstSubReferencias0 = new List<string>();
                // Ciclo para insertar las tablas en cada subreferencia
                foreach (DataRow objRow in dtbGrupos.Rows)
                {
                    // Se comprueba el iva
                    if (objRow[1].ToString() == "16" || objRow[1].ToString() == "0.16" || objRow[1].ToString() == "0,16")
                    {
                        lstSubReferencias16.Add(objRow[0].ToString());
                    }
                    else if (objRow[1].ToString() == "8" || objRow[1].ToString() == "0.08" || objRow[1].ToString() == "0,08")
                    {
                        lstSubReferencias8.Add(objRow[0].ToString());
                    }
                    else
                    {
                        lstSubReferencias0.Add(objRow[0].ToString());
                    }
                }
                // Se generan las ordenes de venta
                if (lstSubReferencias8.Count != 0)
                {
                    OrdenVenta objOrden = new OrdenVenta();
                    objOrden.sTipoOrden = objOrdenVenta.sTipoOrden;
                    objOrden.iIdFolioTransitorio = objOrdenVenta.iIdFolioTransitorio;
                    objOrden.sMoneda = objOrdenVenta.sMoneda;
                    objOrden.dTipoCambio = objOrdenVenta.dTipoCambio;
                    objOrden.dTasaIva = 8;
                    objOrden.sFolioOrdenVenta = "";
                    objOrden.sIdioma = objOrdenVenta.sIdioma;
                    objOrden.lstSubreferencias = lstSubReferencias8;
                    objOrden.bDesglosarIva = objOrdenVenta.bDesglosarIva;
                    objOrden.iOficina = objOrdenVenta.iOficina;
                    objOrden.bTimbrada = objOrdenVenta.bTimbrada;
                    objOrden.fn_GenerarOrden(objOrden);
                    lstOrdenes.Add(objOrden);
                }
                if (lstSubReferencias16.Count != 0)
                {
                    OrdenVenta objOrden = new OrdenVenta();
                    objOrden.sTipoOrden = objOrdenVenta.sTipoOrden;
                    objOrden.iIdFolioTransitorio = objOrdenVenta.iIdFolioTransitorio;
                    objOrden.sMoneda = objOrdenVenta.sMoneda;
                    objOrden.dTipoCambio = objOrdenVenta.dTipoCambio;
                    objOrden.sFolioOrdenVenta = "";
                    objOrden.dTasaIva = 16;
                    objOrden.sIdioma = objOrdenVenta.sIdioma;
                    objOrden.lstSubreferencias = lstSubReferencias16;
                    objOrden.bDesglosarIva = objOrdenVenta.bDesglosarIva;
                    objOrden.iOficina = objOrdenVenta.iOficina;
                    objOrden.bTimbrada = objOrdenVenta.bTimbrada;
                    objOrden.fn_GenerarOrden(objOrden);
                    lstOrdenes.Add(objOrden);
                }
                if (lstSubReferencias0.Count != 0)
                {
                    OrdenVenta objOrden = new OrdenVenta();
                    objOrden.sTipoOrden = objOrdenVenta.sTipoOrden;
                    objOrden.iIdFolioTransitorio = objOrdenVenta.iIdFolioTransitorio;
                    objOrden.sMoneda = objOrdenVenta.sMoneda;
                    objOrden.dTipoCambio = objOrdenVenta.dTipoCambio;
                    objOrden.sFolioOrdenVenta = "";
                    objOrden.dTasaIva = 0;
                    objOrden.sIdioma = objOrdenVenta.sIdioma;
                    objOrden.lstSubreferencias = lstSubReferencias0;
                    objOrden.bDesglosarIva = objOrdenVenta.bDesglosarIva;
                    objOrden.iOficina = objOrdenVenta.iOficina;
                    objOrden.bTimbrada = objOrdenVenta.bTimbrada;
                    objOrden.fn_GenerarOrden(objOrden);
                    lstOrdenes.Add(objOrden);
                }
            }

        }
        else
        {
            // Se instancia objeto de la clase conexion
            Conexion objConexion = new Conexion();
            // string de la query para realizar la separacion por grupos
            string sQuery = "SELECT DISTINCT * FROM (SELECT DISTINCT " +
                            "    tft.idSubReferencia, " +
                            "    ci.iva " +
                            "FROM " +
                            "    tFolioTransitorioSubReferencia tft " +
                            "    INNER JOIN " +
                            "    tTarifaReferencia tts " +
                            "    ON tft.idFolioSubReferencia = tts.idFolioSubReferencia " +
                            "    INNER JOIN " +
                            "    tConfiguracionTarifa tct " +
                            "    ON tts.idConfTarifa = tct.idConfTarifa " +
                            "    INNER JOIN " +
                            "    cServicio cs " +
                            "    ON tct.idServicio = cs.idServicio " +
                            "    INNER JOIN " +
                            "    tReglaTarifa trt " +
                            "    ON trt.idConfTarifa = tct.idConfTarifa " +
                            "    INNER JOIN " +
                            "    cIva ci " +
                            "    ON trt.idIva = ci.idIva " +
                            "WHERE  " +
                            "    tft.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + " " +
                            "UNION " +
                            "SELECT ttf.idSubreferencia, " +
                            "       ttf.iva " +
                            "FROM  " +
                            "    tTarifasFlat ttf " +
                            "WHERE " +
                            "    ttf.idSubReferencia IN (SELECT idSubreferencia " +
                            "                            FROM tFolioTransitorioSubReferencia " +
                            "                            WHERE idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + ") " +
                            "UNION " +
                            "SELECT " +
                            "    tf.idSubReferencia, " +
                            "    CASE WHEN tsf.iva = 0 THEN 0 ELSE tsf.iva / tsf.subtotal END " +
                            "FROM " +
                            "    tFactura tf " +
                            "    INNER JOIN " +
                            "    tServicioFactura tsf " +
                            "    ON tf.idFactura = tsf.idFactura " +
                            "    INNER JOIN " +
                            "    cConcepto cc " +
                            "    ON cc.idConcepto = tsf.idProvServicioConcepto " +
                            "WHERE " +
                            "    idCliente IN ( " +
                            "        SELECT " +
                            "            tc.idCliente " +
                            "        FROM " +
                            "            tCliente tc " +
                            "        WHERE " +
                            "            tc.rfc IN ( " +
                            "                SELECT " +
                            "                    tco.rfc " +
                            "                FROM " +
                            "                    tComitente tco " +
                            "            ) " +
                            "    ) " +
                            "    AND " +
                            "    idSubReferencia IN ( " +
                            "        SELECT " +
                            "            idSubReferencia " +
                            "        FROM " +
                            "            tFolioTransitorioSubReferencia tftsr " +
                            "        WHERE  " +
                            "            tftsr.idFolioTransitorio = ( " +
                            "                SELECT TOP 1" +
                            "                    tfts.idFolioTransitorio " +
                            "                FROM " +
                            "                    tFolioTransitorioSubReferencia tfts " +
                            "                WHERE " +
                            "                    tfts.idSubReferencia IN (SELECT idSubreferencia " +
                            "                            FROM tFolioTransitorioSubReferencia " +
                            "                            WHERE idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + ") " +
                            "            ) " +
                            "    )" + ") as Source ORDER BY iva DESC";
            // Se recupera una datatable
            DataTable dtbGrupos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
            // Se crean tres listas para contener las subreferencias 
            List<string> lstSubReferencias8 = new List<string>();
            List<string> lstSubReferencias16 = new List<string>();
            List<string> lstSubReferencias0 = new List<string>();
            // Ciclo para insertar las tablas en cada subreferencia
            foreach (DataRow objRow in dtbGrupos.Rows)
            {
                // Se comprueba el iva
                if (objRow[1].ToString() == "16"
                    || objRow[1].ToString().Contains("0.16")
                    || objRow[1].ToString().Contains("0,16")
                    || objRow[1].ToString().Contains("0,159")
                    || objRow[1].ToString().Contains("0.159"))
                {
                    lstSubReferencias16.Add(objRow[0].ToString());
                }
                else if (objRow[1].ToString() == "8" || objRow[1].ToString().Contains("0.08") || objRow[1].ToString().Contains("0,08"))
                {
                    lstSubReferencias8.Add(objRow[0].ToString());
                }
                else
                {
                    if (!lstSubReferencias16.Contains(objRow[0].ToString()) &&
                        !lstSubReferencias8.Contains(objRow[0].ToString()))
                        lstSubReferencias0.Add(objRow[0].ToString());
                }
            }
            // Se generan las ordenes de venta
            if (lstSubReferencias8.Count != 0)
            {
                // Dividir ordenes por moneda
                // query para separar por tipo de moneda
                sQuery = "SELECT DISTINCT * FROM (SELECT DISTINCT " +
                         "       tft.idSubReferencia sub, " +
                         "       (SELECT cveMoneda FROM cMoneda WHERE idMoneda = tct.idMoneda) mon " +
                         "   FROM " +
                         "       tFolioTransitorioSubReferencia tft " +
                         "       INNER JOIN " +
                         "       tTarifaReferencia tts " +
                         "       ON tft.idFolioSubReferencia = tts.idFolioSubReferencia " +
                         "       INNER JOIN " +
                         "       tConfiguracionTarifa tct " +
                         "       ON tts.idConfTarifa = tct.idConfTarifa " +
                         "   WHERE  " +
                         "       tft.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + " " +
                         " UNION " +
                         "SELECT " +
                         "       idSubReferencia, " +
                         "       moneda " +
                         "   FROM  " +
                         "       tFactura " +
                         "   WHERE " +
                         "       idCliente IN( " +
                         "           SELECT		 " +
                         "               tc.idCliente " +
                         "           FROM " +
                         "               tCliente tc " +
                         "           WHERE  " +
                         "               tc.rfc IN( " +
                         "                   SELECT	 " +
                         "                       tco.rfc " +
                         "                   FROM " +
                         "                       tComitente tco " +
                         "               ) " +
                         "       ) " +
                         "   AND  " +
                         "       idSubReferencia IN ( " +
                         "           SELECT " +
                         "               idSubReferencia " +
                         "           FROM  " +
                         "               tFolioTransitorioSubReferencia " +
                         "           WHERE  " +
                         "               idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + " " +
                         "       )" +
                         " ) AS Source";
                // se realiza la consulta y se recupera un datatable
                dtbGrupos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
                // Se crean dos lista para contener las subreferencias
                List<string> lstSubReferenciasMXN = new List<string>();
                List<string> lstSubReferenciasUSD = new List<string>();
                // Ciclo para insertar las subreferencias en cada lista
                foreach (DataRow objRow in dtbGrupos.Rows)
                {
                    // Se comprueba la moneda
                    if (objRow[1].ToString() == "USD")
                    {
                        lstSubReferenciasUSD.Add(objRow[0].ToString());
                    }
                    else
                    {
                        lstSubReferenciasMXN.Add(objRow[0].ToString());
                    }
                }
                // Se generan las ordenes de venta
                if (lstSubReferenciasUSD.Count != 0)
                {
                    OrdenVenta objOrden = new OrdenVenta();
                    objOrden.sTipoOrden = objOrdenVenta.sTipoOrden;
                    objOrden.iIdFolioTransitorio = objOrdenVenta.iIdFolioTransitorio;
                    // Nota realizar la conversion en este punto
                    objOrden.sMoneda = objOrdenVenta.sMoneda;
                    objOrden.dTipoCambio = objOrdenVenta.dTipoCambio;
                    objOrden.sFolioOrdenVenta = "";
                    objOrden.dTasaIva = 8;
                    objOrden.sIdioma = objOrdenVenta.sIdioma;
                    objOrden.lstSubreferencias = lstSubReferenciasUSD;
                    objOrden.bDesglosarIva = objOrdenVenta.bDesglosarIva;
                    objOrden.iOficina = objOrdenVenta.iOficina;
                    objOrden.bTimbrada = objOrdenVenta.bTimbrada;
                    objOrden.fn_GenerarOrden(objOrden);
                    lstOrdenes.Add(objOrden);
                }
                if (lstSubReferenciasMXN.Count != 0 || lstSubReferenciasUSD.Count == 0)
                {
                    OrdenVenta objOrden = new OrdenVenta();
                    objOrden.sTipoOrden = objOrdenVenta.sTipoOrden;
                    objOrden.iIdFolioTransitorio = objOrdenVenta.iIdFolioTransitorio;
                    // Nota realizar la conversion en este punto
                    objOrden.sMoneda = objOrdenVenta.sMoneda;
                    objOrden.dTipoCambio = objOrdenVenta.dTipoCambio;
                    objOrden.sFolioOrdenVenta = "";
                    objOrden.dTasaIva = 8;
                    objOrden.sIdioma = objOrdenVenta.sIdioma;
                    objOrden.lstSubreferencias = lstSubReferenciasUSD.Count == 0 ? lstSubReferencias8 : lstSubReferenciasMXN;
                    objOrden.bDesglosarIva = objOrdenVenta.bDesglosarIva;
                    objOrden.iOficina = objOrdenVenta.iOficina;
                    objOrden.bTimbrada = objOrdenVenta.bTimbrada;
                    objOrden.fn_GenerarOrden(objOrden);
                    lstOrdenes.Add(objOrden);
                }
            }
            if (lstSubReferencias16.Count != 0)
            {
                // Dividir ordenes por moneda
                // query para separar por tipo de moneda
                sQuery = "SELECT DISTINCT " +
                         "       tft.idSubReferencia, " +
                         "       (SELECT cveMoneda FROM cMoneda WHERE idMoneda = tct.idMoneda) " +
                         "   FROM " +
                         "       tFolioTransitorioSubReferencia tft " +
                         "       INNER JOIN " +
                         "       tTarifaReferencia tts " +
                         "       ON tft.idFolioSubReferencia = tts.idFolioSubReferencia " +
                         "       INNER JOIN " +
                         "       tConfiguracionTarifa tct " +
                         "       ON tts.idConfTarifa = tct.idConfTarifa " +
                         "   WHERE  " +
                         "       tft.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio;
                // se realiza la consulta y se recupera un datatable
                dtbGrupos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
                // Se crean dos lista para contener las subreferencias
                List<string> lstSubReferenciasMXN = new List<string>();
                List<string> lstSubReferenciasUSD = new List<string>();
                // Ciclo para insertar las subreferencias en cada lista
                foreach (DataRow objRow in dtbGrupos.Rows)
                {
                    // Se comprueba la moneda
                    if (objRow[1].ToString() == "USD")
                    {
                        lstSubReferenciasUSD.Add(objRow[0].ToString());
                    }
                    else
                    {
                        lstSubReferenciasMXN.Add(objRow[0].ToString());
                    }
                }
                // Se generan las ordenes de venta
                if (lstSubReferenciasUSD.Count != 0)
                {
                    OrdenVenta objOrden = new OrdenVenta();
                    objOrden.sTipoOrden = objOrdenVenta.sTipoOrden;
                    objOrden.iIdFolioTransitorio = objOrdenVenta.iIdFolioTransitorio;
                    // ***********************
                    objOrden.sMoneda = objOrdenVenta.sMoneda;
                    objOrden.dTipoCambio = objOrdenVenta.dTipoCambio;
                    objOrden.sFolioOrdenVenta = "";
                    objOrden.dTasaIva = 16;
                    objOrden.sIdioma = objOrdenVenta.sIdioma;
                    objOrden.lstSubreferencias = lstSubReferenciasUSD;
                    objOrden.bDesglosarIva = objOrdenVenta.bDesglosarIva;
                    objOrden.iOficina = objOrdenVenta.iOficina;
                    objOrden.bTimbrada = objOrdenVenta.bTimbrada;
                    objOrden.fn_GenerarOrden(objOrden);
                    lstOrdenes.Add(objOrden);
                }
                if (lstSubReferenciasMXN.Count != 0 || lstSubReferenciasUSD.Count == 0)
                {
                    OrdenVenta objOrden = new OrdenVenta();
                    objOrden.sTipoOrden = objOrdenVenta.sTipoOrden;
                    objOrden.iIdFolioTransitorio = objOrdenVenta.iIdFolioTransitorio;
                    //**************************
                    objOrden.sMoneda = objOrdenVenta.sMoneda;
                    objOrden.dTipoCambio = objOrdenVenta.dTipoCambio;
                    objOrden.sFolioOrdenVenta = "";
                    objOrden.dTasaIva = 16;
                    objOrden.sIdioma = objOrdenVenta.sIdioma;
                    objOrden.lstSubreferencias = lstSubReferenciasUSD.Count == 0 ? lstSubReferencias16 : lstSubReferenciasMXN;
                    objOrden.bDesglosarIva = objOrdenVenta.bDesglosarIva;
                    objOrden.iOficina = objOrdenVenta.iOficina;
                    objOrden.bTimbrada = objOrdenVenta.bTimbrada;
                    objOrden.fn_GenerarOrden(objOrden);
                    lstOrdenes.Add(objOrden);
                }
            }
            if (lstSubReferencias0.Count != 0)
            {
                // Dividir ordenes por moneda
                // query para separar por tipo de moneda
                sQuery = "SELECT DISTINCT * FROM (SELECT DISTINCT " +
                         "       tft.idSubReferencia sub, " +
                         "       (SELECT cveMoneda FROM cMoneda WHERE idMoneda = tct.idMoneda) mon " +
                         "   FROM " +
                         "       tFolioTransitorioSubReferencia tft " +
                         "       INNER JOIN " +
                         "       tTarifaReferencia tts " +
                         "       ON tft.idFolioSubReferencia = tts.idFolioSubReferencia " +
                         "       INNER JOIN " +
                         "       tConfiguracionTarifa tct " +
                         "       ON tts.idConfTarifa = tct.idConfTarifa " +
                         "   WHERE  " +
                         "       tft.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + " " +
                         " UNION " +
                         "SELECT " +
                         "       idSubReferencia, " +
                         "       moneda " +
                         "   FROM  " +
                         "       tFactura " +
                         "   WHERE " +
                         "       idCliente IN( " +
                         "           SELECT		 " +
                         "               tc.idCliente " +
                         "           FROM " +
                         "               tCliente tc " +
                         "           WHERE  " +
                         "               tc.rfc IN( " +
                         "                   SELECT	 " +
                         "                       tco.rfc " +
                         "                   FROM " +
                         "                       tComitente tco " +
                         "               ) " +
                         "       ) " +
                         "   AND  " +
                         "       idSubReferencia IN ( " +
                         "           SELECT " +
                         "               idSubReferencia " +
                         "           FROM  " +
                         "               tFolioTransitorioSubReferencia " +
                         "           WHERE  " +
                         "               idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + " " +
                         "       )" +
                         " ) AS Source";
                // se realiza la consulta y se recupera un datatable
                dtbGrupos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
                // Se crean dos lista para contener las subreferencias
                List<string> lstSubReferenciasMXN = new List<string>();
                List<string> lstSubReferenciasUSD = new List<string>();
                // Ciclo para insertar las subreferencias en cada lista
                foreach (DataRow objRow in dtbGrupos.Rows)
                {
                    // Se comprueba la moneda
                    if (objRow[1].ToString() == "USD")
                    {
                        lstSubReferenciasUSD.Add(objRow[0].ToString());
                    }
                    else
                    {
                        lstSubReferenciasMXN.Add(objRow[0].ToString());
                    }
                }
                // Se generan las ordenes de venta
                if (lstSubReferenciasUSD.Count != 0)
                {
                    OrdenVenta objOrden = new OrdenVenta();
                    objOrden.sTipoOrden = objOrdenVenta.sTipoOrden;
                    objOrden.iIdFolioTransitorio = objOrdenVenta.iIdFolioTransitorio;
                    //************************
                    objOrden.sMoneda = objOrdenVenta.sMoneda;
                    objOrden.dTipoCambio = objOrdenVenta.dTipoCambio;
                    objOrden.sFolioOrdenVenta = "";
                    objOrden.dTasaIva = 0;
                    objOrden.sIdioma = objOrdenVenta.sIdioma;
                    objOrden.lstSubreferencias = lstSubReferenciasUSD;
                    objOrden.bDesglosarIva = objOrdenVenta.bDesglosarIva;
                    objOrden.iOficina = objOrdenVenta.iOficina;
                    objOrden.bTimbrada = objOrdenVenta.bTimbrada;
                    objOrden.fn_GenerarOrden(objOrden);
                    lstOrdenes.Add(objOrden);
                }
                if (lstSubReferenciasMXN.Count != 0 || lstSubReferenciasUSD.Count == 0)
                {
                    OrdenVenta objOrden = new OrdenVenta();
                    objOrden.sTipoOrden = objOrdenVenta.sTipoOrden;
                    objOrden.iIdFolioTransitorio = objOrdenVenta.iIdFolioTransitorio;
                    //****************************************
                    objOrden.sMoneda = objOrdenVenta.sMoneda;
                    objOrden.dTipoCambio = objOrdenVenta.dTipoCambio;
                    objOrden.sFolioOrdenVenta = "";
                    objOrden.dTasaIva = 0;
                    objOrden.sIdioma = objOrdenVenta.sIdioma;
                    objOrden.lstSubreferencias = lstSubReferenciasUSD.Count == 0 ? lstSubReferencias0 : lstSubReferenciasMXN;
                    objOrden.bDesglosarIva = objOrdenVenta.bDesglosarIva;
                    objOrden.iOficina = objOrdenVenta.iOficina;
                    objOrden.bTimbrada = objOrdenVenta.bTimbrada;
                    objOrden.fn_GenerarOrden(objOrden);
                    lstOrdenes.Add(objOrden);
                }
            }
        }
    }

    /// <summary>
    /// Metodo para generar la orden de venta 
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    public void fn_GenerarOrden(OrdenVenta objOrdenVenta)
    {
        // Consultar informacion
        objOrdenVenta.fn_ObtenerSectorA(objOrdenVenta);
        objOrdenVenta.fn_ObtenerSectorB(objOrdenVenta);
        objOrdenVenta.fn_ObtenerSectorC(objOrdenVenta);
        objOrdenVenta.fn_ObtenerSectorD(objOrdenVenta);
        objOrdenVenta.fn_GenerarSectorE(objOrdenVenta);
        objOrdenVenta.fn_ObtenerSectorF(objOrdenVenta);
        if (objOrdenVenta.sTipoOrden.Contains("G") || objOrdenVenta.sTipoOrden.Contains("I"))
            objOrdenVenta.fn_ObtenerInformacionAnticipo(objOrdenVenta);

        switch (objOrdenVenta.sTipoOrden)
        {
            case "GI":
                objOrdenVenta.fn_GenerarOrdenTipoGI(objOrdenVenta);
                break;
            case "GIH":
                objOrdenVenta.fn_GenerarOrdenTipoGIH(objOrdenVenta);
                break;
            case "G":
                objOrdenVenta.fn_GenerarOrdenTipoG(objOrdenVenta);
                break;
            case "GH":
                objOrdenVenta.fn_GenerarOrdenTipoG(objOrdenVenta);
                break;
            case "C":
                objOrdenVenta.fn_GenerarOrdenTipoGIH(objOrdenVenta);
                break;
            case "H":
                objOrdenVenta.fn_GenerarOrdenTipoH(objOrdenVenta);
                break;
            case "I":
                objOrdenVenta.fn_GenerarOrdenTipoI(objOrdenVenta);
                break;
            case "IH":
                objOrdenVenta.fn_GenerarOrdenTipoIH(objOrdenVenta);
                break;
        }
    }

    /// <summary>
    /// Permmite generar la proforma y factura en formato PDF de las ordenes de venta.
    /// </summary>
    /// <param name="objOrdenVenta">Objeto con Los datos para construir la proforma.</param>
    /// <param name="bFacturar">Indica si se esta generando la factura final o una proforma, True:Factura No Timbrada Terceros, False: Proforma.</param>
    /// <param name="bRefacturar">Indica si se esta refacturando para conservar fecha y metodo de pago de la factura originarl(Regenera el archiv ode factura de G|I|GI no Timbrados)</param>
    public void fn_GenerarOrdenPDF(OrdenVenta objOrdenVenta, bool bFacturar = true, bool bRefacturar = false)
    {
        // Actualizar cuenta de gastos
        objOrdenVenta.fn_ActualizarCuentaOrden(objOrdenVenta);

        // Obtener si va timbrada o no
        Conexion objConexion = new Conexion();
        // Query para obtener si es timbrada
        string sQuery = @"SELECT timbrada AS bTimbrada, cid.idioma as sIdioma 
                            FROM tOrdenVenta tov
                            inner join cIdioma cid on tov.idLenguaje = cid.idIdioma
                            WHERE idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta;
        // Consultar
        objConexion.ejecutaRecuperaObjeto<OrdenVenta>(sQuery, new string[] { "bTimbrada", "sIdioma" }, objOrdenVenta);
        try
        {
            // Consultar informacion
            objOrdenVenta.fn_ObtenerSectorEncabezado(objOrdenVenta);
            objOrdenVenta.fn_ObtenerSectorA(objOrdenVenta);
            objOrdenVenta.fn_ObtenerSectorB(objOrdenVenta);
            objOrdenVenta.fn_ObtenerSectorC(objOrdenVenta);
            objOrdenVenta.fn_ObtenerSectorD(objOrdenVenta);
            objOrdenVenta.fn_GenerarSectorE(objOrdenVenta);
            objOrdenVenta.fn_ObtenerSectorF(objOrdenVenta);

            bAplicaGastos = false;
            bAplicaImpuestos = false;
            bAplicaHonorarios = false;
            bAplicaTimbrado = false;

            switch (objOrdenVenta.sTipoOrden)
            {
                case "GI": // Gastos - Impuestos.
                    bAplicaGastos = true;
                    bAplicaImpuestos = true;
                    bAplicaTimbrado = true;
                    break;
                case "GIH": // Gastos - Impuestos - Honorarios.
                    bAplicaGastos = true;
                    bAplicaImpuestos = true;
                    bAplicaHonorarios = true;
                    break;
                case "G": // Gastos.
                    bAplicaGastos = true;
                    bAplicaTimbrado = true;
                    break;
                case "H": // Honorarios.
                    bAplicaHonorarios = true;
                    break;
                case "I": // Impuestos.
                    bAplicaImpuestos = true;
                    bAplicaTimbrado = true;
                    break;
                case "IH": // Impuestos - Honorarios.
                    bAplicaImpuestos = true;
                    bAplicaHonorarios = true;
                    break;
                case "C": // Consultoria aplica como Honorarios. Se ajsuto para que aplique como GIH
                    bAplicaGastos = true;
                    bAplicaImpuestos = true;
                    bAplicaHonorarios = true;
                    //bAplicaTimbrado = true;
                    break;
            }

            if (bRefacturar)
            {
                // Query obtener informacion relacionada a la orden de venta
                string sQueryFechaTimbrado = @"select FORMAT(convert(datetime,fechaFactura), 'dd/MM/yyyy hh:mm:ss') as sFecha,
                        metodoPago as sMetodoPago
                        from tFacturaTimbrador tft
                        inner join tOrdenVenta tov on tft.folioOVNADSI = tov.folioOrdenVenta where tov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta;

                // Se realiza la consulta
                objConexion.ejecutaRecuperaObjeto<OrdenVenta>(sQueryFechaTimbrado, new string[] { "sFecha", "sMetodoPago" }, objOrdenVenta);
            }

            objOrdenVenta.fn_GenerarPDFOrdenVenta(objOrdenVenta, bFacturar);

            // Retornar mensaje de exito
            objOrdenVenta.iResultado = 1;
        }
        catch (Exception e)
        {
            objOrdenVenta.sMarca = e.Message;
            objOrdenVenta.sMoneda = e.InnerException.ToString();
            objOrdenVenta.sNoExterior = e.StackTrace.ToString();
            objOrdenVenta.iResultado = 0;
        }
    }

    /// <summary>
    /// Metodo para generar la tabla del sector E
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_GenerarTablaSectorE(OrdenVenta objOrdenVenta)
    {
        objOrdenVenta.sTablaSectorE = "<table id='htblGTyIMP_E' class='table-border-gris text-right'>" +
                                                        "<thead>" +
                                                        "      <tr>" +
                                                        "          <th> Servicios </th>" +
                                                        "          <th> Importe </th>" +
                                                        "          <th> Iva </th>" +
                                                        "          <th> Retencion </th>" +
                                                        "          <th> Total </th>" +
                                                        "      </tr>" +
                                                        "  </thead>" +
                                                        "  <tbody> ";
        objOrdenVenta.dAnticipos = 0;
        // Verifica si le aplica impuestos
        if (objOrdenVenta.bAplicaImpuestos)
        {
            objOrdenVenta.fn_ObtenerInformacionImpuestos(objOrdenVenta);
            objOrdenVenta.dAnticipos += objOrdenVenta.dAnticipoImpuestos;
        }

        // Verifica si le aplica gastos terceros
        if (objOrdenVenta.bAplicaGastos)
        {
            objOrdenVenta.fn_ObtenerInformacionGastos(objOrdenVenta);
            objOrdenVenta.dAnticipos += objOrdenVenta.dAnticipoGastos;
        }

        // Genera primera seccion de la tabla
        foreach (DataRow objRow in objOrdenVenta.dtbSectorE.Rows)
        {
            objOrdenVenta.sTablaSectorE += "<tr>";
            objOrdenVenta.sTablaSectorE += "<td>" + objRow[0] + "</td>";
            objOrdenVenta.sTablaSectorE += "<td>" + objRow[1] + "</td>";
            objOrdenVenta.sTablaSectorE += "<td>" + objRow[2] + "</td>";
            objOrdenVenta.sTablaSectorE += "<td>" + objRow[3] + "</td>";
            objOrdenVenta.sTablaSectorE += "<td>" + objRow[4] + "</td>";
            objOrdenVenta.sTablaSectorE += "</tr>";

            //Se llena variable historico OV con la informacion de la tabla
            string sDato1 = objRow[2].ToString();
            string sDato2 = objRow[3].ToString();
            sDato1 = sDato1.Replace("<span class='pull-left'>", "]");
            sDato2 = sDato2.Replace("<span class='pull-left'>", "]");
            sDato1 = sDato1.Replace("</span>", "");
            sDato2 = sDato2.Replace("</span>", "");

            objOrdenVenta.sHistoricoOV += objRow[0] + "]" + objRow[1] + "]" + sDato1 + "]" +
            sDato2 + "]" + objRow[4] + "|";
        }

        // Genera separacion
        objOrdenVenta.sTablaSectorE += "<tr>";
        objOrdenVenta.sTablaSectorE += "<td></td>";
        objOrdenVenta.sTablaSectorE += "<td><hr /></td>";
        objOrdenVenta.sTablaSectorE += "<td><hr /></td>";
        objOrdenVenta.sTablaSectorE += "<td><hr /></td>";
        objOrdenVenta.sTablaSectorE += "<td><hr /></td>";
        objOrdenVenta.sTablaSectorE += "</tr>";

        // Columna total primera seccion
        objOrdenVenta.sTablaSectorE += "<tr>";
        objOrdenVenta.sTablaSectorE += "<td>TOTAL GASTOS COMPROBADOS</td>";
        objOrdenVenta.sTablaSectorE += "<td>$" + fn_FormatearMoneda(objOrdenVenta.dTotalImporte.ToString()) + "</td>";
        objOrdenVenta.sTablaSectorE += "<td>$" + fn_FormatearMoneda(objOrdenVenta.dTotalIva.ToString()) + "</td>";
        objOrdenVenta.sTablaSectorE += "<td>$" + fn_FormatearMoneda(objOrdenVenta.dTotalRetencion.ToString()) + "</td>";
        objOrdenVenta.sTablaSectorE += "<td>$" + fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()) + "</td>";
        objOrdenVenta.sTablaSectorE += "</tr>";

        // Renglon vacio
        objOrdenVenta.sTablaSectorE += "<tr>";
        objOrdenVenta.sTablaSectorE += "<td></td>";
        objOrdenVenta.sTablaSectorE += "<td></td>";
        objOrdenVenta.sTablaSectorE += "<td></td>";
        objOrdenVenta.sTablaSectorE += "<td></td>";
        objOrdenVenta.sTablaSectorE += "<td></td>";
        objOrdenVenta.sTablaSectorE += "</tr>";

        // Resetea el datatable
        objOrdenVenta.fn_GenerarSectorE(objOrdenVenta);

        // Verifica si va timbrada
        if (objOrdenVenta.bTimbrada)
            objOrdenVenta.fn_ObtenerInformacionTimbrado(objOrdenVenta);
        // Verifica si le aplca honorarios
        if (objOrdenVenta.bAplicaHonorarios)
            objOrdenVenta.fn_ObtenerInformacionHonorarios(objOrdenVenta);

        // Genera segunda seccion de la tabla
        foreach (DataRow objRow in objOrdenVenta.dtbSectorE.Rows)
        {
            objOrdenVenta.sTablaSectorE += "<tr>";
            objOrdenVenta.sTablaSectorE += "<td>" + objRow[0] + "</td>";
            objOrdenVenta.sTablaSectorE += "<td>" + objRow[1] + "</td>";
            objOrdenVenta.sTablaSectorE += "<td>" + objRow[2] + "</td>";
            objOrdenVenta.sTablaSectorE += "<td>" + objRow[3] + "</td>";
            objOrdenVenta.sTablaSectorE += "<td>" + objRow[4] + "</td>";
            objOrdenVenta.sTablaSectorE += "</tr>";

            //Se llena variable historico OV con la informacion de la tabla
            string sDato1 = objRow[2].ToString();
            string sDato2 = objRow[3].ToString();
            sDato1 = sDato1.Replace("<span class='pull-left'>", "]");
            sDato2 = sDato2.Replace("<span class='pull-left'>", "]");
            sDato1 = sDato1.Replace("</span>", "");
            sDato2 = sDato2.Replace("</span>", "");

            objOrdenVenta.sHistoricoOV += objRow[0] + "]" + objRow[1] + "]" + sDato1 + "]" +
            sDato2 + "]" + objRow[4] + "|";
        }

        // Genera separacion
        objOrdenVenta.sTablaSectorE += "<tr>";
        objOrdenVenta.sTablaSectorE += "<td></td>";
        objOrdenVenta.sTablaSectorE += "<td><hr /></td>";
        objOrdenVenta.sTablaSectorE += "<td><hr /></td>";
        objOrdenVenta.sTablaSectorE += "<td><hr /></td>";
        objOrdenVenta.sTablaSectorE += "<td><hr /></td>";
        objOrdenVenta.sTablaSectorE += "</tr>";

        // Renglon subtotal
        objOrdenVenta.sTablaSectorE += "<tr>";
        objOrdenVenta.sTablaSectorE += "<td>SUBTOTAL</td>";
        objOrdenVenta.sTablaSectorE += "<td>$" + fn_FormatearMoneda(objOrdenVenta.dTotalImporte.ToString()) + "</td>";
        objOrdenVenta.sTablaSectorE += "<td>$" + fn_FormatearMoneda(objOrdenVenta.dTotalIva.ToString()) + "</td>";
        objOrdenVenta.sTablaSectorE += "<td>$" + fn_FormatearMoneda(objOrdenVenta.dTotalRetencion.ToString()) + "</td>";
        objOrdenVenta.sTablaSectorE += "<td>$" + fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()) + "</td>";
        objOrdenVenta.sTablaSectorE += "</tr>";

        // Renglon total
        objOrdenVenta.sTablaSectorE += "<tr>";
        objOrdenVenta.sTablaSectorE += "<td></td>";
        objOrdenVenta.sTablaSectorE += "<td></td>";
        objOrdenVenta.sTablaSectorE += "<td></td>";
        objOrdenVenta.sTablaSectorE += "<td>TOTAL</td>";
        objOrdenVenta.sTablaSectorE += "<td>$" + fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()) + "</td>";
        objOrdenVenta.sTablaSectorE += "</tr>";

        // Poner valor a gastos
        fn_ObtenerGastosComprobados(objOrdenVenta);

        // Renglon anticipos
        objOrdenVenta.sTablaSectorE += "<tr>";
        objOrdenVenta.sTablaSectorE += "<td></td>";
        objOrdenVenta.sTablaSectorE += "<td></td>";
        objOrdenVenta.sTablaSectorE += "<td></td>";
        objOrdenVenta.sTablaSectorE += "<td>[-] ANTICIPOS</td>";
        objOrdenVenta.sTablaSectorE += "<td>$" + fn_FormatearMoneda(objOrdenVenta.dAnticipos.ToString()) + "</td>";
        objOrdenVenta.sTablaSectorE += "</tr>";

        // Renglon saldo neto 
        objOrdenVenta.sTablaSectorE += "<tr>";
        objOrdenVenta.sTablaSectorE += "<td></td>";
        objOrdenVenta.sTablaSectorE += "<td></td>";
        objOrdenVenta.sTablaSectorE += "<td></td>";
        objOrdenVenta.sTablaSectorE += "<td>SALDO NETO</td>";
        objOrdenVenta.sTablaSectorE += "<td>$" + fn_FormatearMoneda((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos).ToString()) + "</td>";
        objOrdenVenta.sTablaSectorE += "</tr>";

        // Renglon saldo ajustado
        objOrdenVenta.sTablaSectorE += "<tr>";
        objOrdenVenta.sTablaSectorE += "<td></td>";
        objOrdenVenta.sTablaSectorE += "<td></td>";
        objOrdenVenta.sTablaSectorE += "<td></td>";
        objOrdenVenta.sTablaSectorE += "<td>TOTAL AJUSTADO</td>";
        decimal ivaTotalTag = objOrdenVenta.dTasaIva < 1 ? objOrdenVenta.dTasaIva * 100 : objOrdenVenta.dTasaIva;
        objOrdenVenta.sTablaSectorE += "<td><input type='text' style='color:black; text-align:right;' class='input-control' id='htxtTotal" + objOrdenVenta.sTipoOrden + "_" + objOrdenVenta.sMoneda + ivaTotalTag.ToString("0") + "' value='" + fn_FormatearMoneda((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos).ToString()).Replace(",", "") + "'/></td>";
        objOrdenVenta.sTablaSectorE += "</tr>";

        // Se cierra la tabla
        objOrdenVenta.sTablaSectorE += "</tbody>" +
                                       "</table> ";
    }

    private void fn_ObtenerGastosComprobados(OrdenVenta objOrdenVenta)
    {
        // Instanciar conexion
        Conexion objConexion = new Conexion();
        string sQuery = "";
        //idCliente           nomCliente               rfc
        //    1867    LIVINGSTON INTERNATIONAL INC EXTLIVIN0001


        sQuery = "SELECT CASE WHEN idCliente=1867 THEN 1 ELSE 0 END FROM tFolioTransitorio WHERE idFolioTransitorio=" + objOrdenVenta.iIdFolioTransitorio;
        // Ejecutar la query
        string[] arrResultado = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        // Cliente Livingston
        if (arrResultado[1] == "1")
        {
            // Query
            sQuery = @"SELECT ROUND(SUM(a.suma),2,1)
                        FROM ((SELECT CASE WHEN tf.moneda = '" + objOrdenVenta.sMoneda + @"' THEN tf.monto
                            ELSE CASE WHEN tf.moneda='USD'
                                    THEN SUM(tf.monto) * (SELECT tipoCambio FROM tOrdenVenta WHERE idOrdenVenta=" + objOrdenVenta.iIdOrdenVenta + @")  
                                    ELSE SUM(tf.monto) / (SELECT tipoCambio FROM tOrdenVenta WHERE idOrdenVenta=" + objOrdenVenta.iIdOrdenVenta + @") END
                            END suma
                            FROM tFactura tf 
                            INNER JOIN tSubReferencia tsr
	                            ON tsr.idSubReferencia=tf.idSubReferencia
                            WHERE tsr.idSubreferencia IN (SELECT idSubReferencia FROM tFolioTransitorioSubReferencia WHERE idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + @") 
                            AND tf.idFactura IN (select DISTINCT(idFactura) from tDetalleOrdenVenta where idOrdenVenta=" + objOrdenVenta.iIdOrdenVenta + @")
                            GROUP BY tf.moneda, tf.monto) 

                            UNION

                            (SELECT CASE WHEN '" + objOrdenVenta.sMoneda + @"' = 'USD' THEN SUM(ti.Importe) / (SELECT tipoCambio FROM tOrdenVenta WHERE idOrdenVenta=" + objOrdenVenta.iIdOrdenVenta + @")
                                    ELSE SUM(ti.Importe) END
                            suma
                            FROM tImpuesto ti
                            INNER JOIN tSubReferencia tsr
	                            ON tsr.idSubReferencia=ti.idSubReferenciaN
                            WHERE tsr.idSubreferencia IN (SELECT idSubReferencia FROM tFolioTransitorioSubReferencia WHERE idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + @"))
                        ) a";
        }
        else
        {
            // Query
            sQuery = "SELECT SUM(suma) " +
                            "FROM ( " +
                            "SELECT CASE WHEN " +
                            "    tf.moneda = ( " +
                            "         '" + objOrdenVenta.sMoneda + "' " +
                            "    ) THEN  " +
                            "        tf.monto " +
                            "    ELSE  " +
                            "        CASE WHEN " +
                            "            tf.moneda = 'USD' " +
                            "        THEN  " +
                            "            tf.monto * ( " +
                            "                SELECT TOP 1 tipocambio " +
                            "                FROM tFacturaDirectaCompras_ION tfdc " +
                            "                WHERE tfdc.idFactura = tf.idFactura " +
                            "            ) " +
                            "        ELSE  " +
                            "            tf.monto / ( " +
                            "                SELECT TOP 1 tipocambio " +
                            "                FROM tFacturaDirectaCompras_ION tfdc " +
                            "                WHERE tfdc.idFactura = tf.idFactura " +
                            "            ) " +
                            "        END " +
                            "    END AS suma " +
                            "FROM  " +
                            "tFactura tf  " +
                            "WHERE idSubReferencia IN (SELECT idSubReferencia FROM tFolioTransitorioSubReferencia WHERE idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + ") " +
                            "GROUP BY tf.moneda, tf.noFactura, tf.monto, tf.idFactura " +
                            ") AS Source";
        }
        // Ejecutar la query
        arrResultado = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        // Comprueba que no haya habido error
        if (arrResultado[0] == "1")
        {
            if (arrResultado[1] == "0" || String.IsNullOrEmpty(arrResultado[1]))
            {
                //Se retorna el sResultado en caso de error
                objOrdenVenta.iResultado = 0;
                //Se retorna mensaje de error
                objOrdenVenta.sMensaje += "Gastos comprobados,";
            }
            else
            {
                // Guardar valor
                objOrdenVenta.sGastos = arrResultado[1].ToString();
            }
        }
    }

    /// <summary>
    ///  Metodo para generar la tabla del sector F
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_GenerarTablaSectorF(OrdenVenta objOrdenVenta)
    {
        objOrdenVenta.sTablaSectorF = "<table id='htblGTyIMP_F' class='table-border-gris'>" +
                                                            "<thead> " +
                                                                "<tr> " +
                                                                    "<th></th>" +
                                                                    "<th></th>" +
                                                                "</tr>" +
                                                            "</thead>" +
                                                            "<tbody>";
        objOrdenVenta.fn_AgregarRowTablaSectorF(objOrdenVenta, "VALOR EN ADUANAS", "$ " + fn_FormatearMoneda(objOrdenVenta.sValorAduanas != null ? objOrdenVenta.sValorAduanas : "0".ToString()));
        objOrdenVenta.fn_AgregarRowTablaSectorF(objOrdenVenta, "GTOS COMPROBADOS", "$ " + fn_FormatearMoneda(objOrdenVenta.sGastos != null ? objOrdenVenta.sGastos : "0"));
        objOrdenVenta.fn_AgregarRowTablaSectorF(objOrdenVenta, "IMPUESTOS PAGADOS", "$ " + fn_FormatearMoneda(objOrdenVenta.sImpuestosPagados != null ? objOrdenVenta.sImpuestosPagados : "0"));
        objOrdenVenta.fn_AgregarRowTablaSectorF(objOrdenVenta, "IMPUESTOS AFIANZADOS", "$ " + fn_FormatearMoneda(objOrdenVenta.sImpuestosAfianzados != null ? objOrdenVenta.sImpuestosAfianzados : "0"));
        objOrdenVenta.fn_AgregarRowTablaSectorF(objOrdenVenta, "S/TARIFA OFICIAL", "$ " + (fn_FormatearMoneda((decimal.Parse(objOrdenVenta.sValorAduanas != null ? objOrdenVenta.sValorAduanas : "0") +
                                                                                            decimal.Parse(objOrdenVenta.sGastos != null ? objOrdenVenta.sGastos : "0") +
                                                                                            decimal.Parse(objOrdenVenta.sImpuestosPagados != null ? objOrdenVenta.sImpuestosPagados : "0") +
                                                                                            decimal.Parse(objOrdenVenta.sImpuestosAfianzados != null ? objOrdenVenta.sImpuestosAfianzados : "0")).ToString())));
        // Cerrar tabla
        objOrdenVenta.sTablaSectorF += "</tbody></table>";
    }

    /// <summary>
    /// Metodo para agregar un renglon a la tabla del sector F
    /// </summary>
    /// <param name="objOrdenVenta">Objeto orden de venta que contiene la orden</param>
    /// <param name="sTitulo">Titulo del row</param>
    /// <param name="sContenido">Contenido del row</param>
    private void fn_AgregarRowTablaSectorF(OrdenVenta objOrdenVenta, string sTitulo, string sContenido)
    {
        objOrdenVenta.sTablaSectorF += "<tr>" +
                                             "<th>" + sTitulo + "</th>" +
                                             "<td>" + sContenido + "</td>" +
                                       "</tr>";
    }

    private void fn_GenerarSectorA(OrdenVenta objOrdenVenta)
    {
        objOrdenVenta.sNombreCliente = String.IsNullOrEmpty(objOrdenVenta.sNombreCliente) ? "" : objOrdenVenta.sNombreCliente.ToUpper();
        objOrdenVenta.sRFC = String.IsNullOrEmpty(objOrdenVenta.sRFC) ? "" : objOrdenVenta.sRFC.ToUpper();
        objOrdenVenta.sCalle = String.IsNullOrEmpty(objOrdenVenta.sCalle) ? "" : objOrdenVenta.sCalle.ToUpper();
        objOrdenVenta.sNoExterior = String.IsNullOrEmpty(objOrdenVenta.sNoExterior) ? "" : objOrdenVenta.sNoExterior.ToUpper();
        objOrdenVenta.sNoInterior = String.IsNullOrEmpty(objOrdenVenta.sNoInterior) ? "" : objOrdenVenta.sNoInterior.ToUpper();
        objOrdenVenta.sColonia = String.IsNullOrEmpty(objOrdenVenta.sColonia) ? "" : objOrdenVenta.sColonia.ToUpper();
        objOrdenVenta.sCiudad = String.IsNullOrEmpty(objOrdenVenta.sCiudad) ? "" : objOrdenVenta.sCiudad.ToUpper();
        objOrdenVenta.sMunicipio = String.IsNullOrEmpty(objOrdenVenta.sMunicipio) ? "" : objOrdenVenta.sMunicipio.ToUpper();
        objOrdenVenta.sEstado = String.IsNullOrEmpty(objOrdenVenta.sEstado) ? "" : objOrdenVenta.sEstado.ToUpper();
        objOrdenVenta.sPais = String.IsNullOrEmpty(objOrdenVenta.sPais) ? "" : objOrdenVenta.sPais.ToUpper();
        objOrdenVenta.sCP = String.IsNullOrEmpty(objOrdenVenta.sCP) ? "" : objOrdenVenta.sCP.ToUpper();
        objOrdenVenta.sUsoCFDI = String.IsNullOrEmpty(objOrdenVenta.sUsoCFDI) ? "" : objOrdenVenta.sUsoCFDI.ToUpper();
        objOrdenVenta.sRecibidaPor = String.IsNullOrEmpty(objOrdenVenta.sRecibidaPor) ? "" : objOrdenVenta.sRecibidaPor.ToUpper();

        if (objOrdenVenta.sNombreCliente != null)
            objOrdenVenta.fn_AgregarInfoSectorA(objOrdenVenta.sNombreCliente, objOrdenVenta);
        if (objOrdenVenta.sRFC != null)
            objOrdenVenta.fn_AgregarInfoSectorA(objOrdenVenta.sRFC, objOrdenVenta);
        if (objOrdenVenta.sCalle != null)
            objOrdenVenta.fn_AgregarInfoSectorA(objOrdenVenta.sCalle, objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorA((objOrdenVenta.sNoInterior != null ? "No.Int " +
                                            objOrdenVenta.sNoInterior : "") +
                                            (objOrdenVenta.sNoExterior != null ? " No.Ext" +
                                            objOrdenVenta.sNoExterior : ""), objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorA((objOrdenVenta.sColonia != null ? objOrdenVenta.sColonia +
                                            ", " : "") +
                                            (objOrdenVenta.sCiudad != null ? objOrdenVenta.sCiudad +
                                            ", " : "") +
                                            (objOrdenVenta.sMunicipio != null ? objOrdenVenta.sMunicipio +
                                            ", " : "") +
                                            (objOrdenVenta.sEstado != null ? objOrdenVenta.sEstado +
                                            ", " : "") +
                                            (objOrdenVenta.sPais != null ? objOrdenVenta.sPais +
                                            "," : ""), objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorA((objOrdenVenta.sCP != null ? "CP: " +
                                            objOrdenVenta.sCP : ""), objOrdenVenta);
    }

    private void fn_GenerarSectorB(OrdenVenta objOrdenVenta)
    {
        // Sector B
        objOrdenVenta.fn_AgregarInfoSectorB("CUENTA DE GASTOS NO: <input type='text' id='htxtCuenta_" + objOrdenVenta.sTipoOrden + "_" + objOrdenVenta.sMoneda + "{IVA}" + "' value='" + objOrdenVenta.sCuentaGastos + "' disabled>", objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorB("N/REF: <label id='htxtRef' class='hidden' runat='server'>" + objOrdenVenta.sRefOperativa + "</label>" + objOrdenVenta.sRefOperativa, objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorB("FECHA: " + objOrdenVenta.sFecha, objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorB("REGIMEN ADUANERO: " + objOrdenVenta.sTipoOperacion, objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorB("REEXPEDIDA POR: <input type='text' id='htxtAduana_" + objOrdenVenta.sTipoOrden + "_" + objOrdenVenta.sMoneda + "{IVA}" + "' value='" + objOrdenVenta.sAduana + "'>", objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorB("TALON ADJUNTO: <input type='text' id='htxtCveAduana_" + objOrdenVenta.sTipoOrden + "_" + objOrdenVenta.sMoneda + "{IVA}" + "' value='" + objOrdenVenta.sClaveAduana + "'>", objOrdenVenta);
    }

    private void fn_GenerarSectorC(OrdenVenta objOrdenVenta)
    {
        if (objOrdenVenta.sFacturas != null)
            objOrdenVenta.fn_AgregarInfoSectorC("FACTURA(S): " + objOrdenVenta.sFacturas, objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorC("OBSERVACIONES: <input type='text' id='htxtObservaciones_" + objOrdenVenta.sTipoOrden + "_" + objOrdenVenta.sMoneda + "{IVA}" + "' name='htxtObservaciones' class='input-sm form-control' value='" + (objOrdenVenta.sObservaciones == "undefined" ? "" : objOrdenVenta.sObservaciones) + "'>", objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorC("PEDIMENTO: <input type='text' id='htxtPedimento_" + objOrdenVenta.sTipoOrden + "_" + objOrdenVenta.sMoneda + "{IVA}" + "' value='" + objOrdenVenta.sPedimento + "'>", objOrdenVenta);
    }

    private void fn_GenerarSectorD(OrdenVenta objOrdenVenta)
    {
        objOrdenVenta.fn_AgregarInfoSectorD(objOrdenVenta.sMarca, objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorD(objOrdenVenta.sBulto, objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorD(objOrdenVenta.sClase, objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorD(objOrdenVenta.sDescripcion, objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorD(objOrdenVenta.sPesoBruto, objOrdenVenta);
    }

    /// <summary>
    /// Metodo para generar una orden de tipo Gastos/Impuestos
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_GenerarOrdenTipoGI(OrdenVenta objOrdenVenta)
    {
        // Sector A
        fn_GenerarSectorA(objOrdenVenta);
        // Sector B
        fn_GenerarSectorB(objOrdenVenta);
        // Sector C
        fn_GenerarSectorC(objOrdenVenta);
        // Sector D
        fn_GenerarSectorD(objOrdenVenta);
        // Sector E
        objOrdenVenta.bAplicaGastos = true;
        objOrdenVenta.bAplicaImpuestos = true;
        objOrdenVenta.fn_GenerarTablaSectorE(objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorE(objOrdenVenta.sTablaSectorE, objOrdenVenta);
        // Sector F
        objOrdenVenta.fn_GenerarTablaSectorF(objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorF(objOrdenVenta.sTablaSectorF, objOrdenVenta);
        // Sector G
        // Instancia clase moneda
        Moneda objMoneda = new Moneda();
        objOrdenVenta.fn_AgregarInfoSectorG(objMoneda.fn_ConvertirATexto((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos), objOrdenVenta.sMoneda, objOrdenVenta.sIdioma), objOrdenVenta);
    }

    /// <summary>
    /// Metodo para generar una orden del tipo Gastos/Impuestos/Honorarios
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_GenerarOrdenTipoGIH(OrdenVenta objOrdenVenta)
    {
        // Sector A
        fn_GenerarSectorA(objOrdenVenta);
        // Sector B
        fn_GenerarSectorB(objOrdenVenta);
        // Sector C
        fn_GenerarSectorC(objOrdenVenta);
        // Sector D
        fn_GenerarSectorD(objOrdenVenta);
        // Sector E
        objOrdenVenta.bAplicaGastos = true;
        objOrdenVenta.bAplicaImpuestos = true;
        objOrdenVenta.bAplicaHonorarios = true;
        objOrdenVenta.fn_GenerarTablaSectorE(objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorE(objOrdenVenta.sTablaSectorE, objOrdenVenta);
        // Sector F
        objOrdenVenta.fn_GenerarTablaSectorF(objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorF(objOrdenVenta.sTablaSectorF, objOrdenVenta);
        // Sector G
        // Instancia clase moneda
        Moneda objMoneda = new Moneda();
        objOrdenVenta.fn_AgregarInfoSectorG(objMoneda.fn_ConvertirATexto((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos), objOrdenVenta.sMoneda, objOrdenVenta.sIdioma), objOrdenVenta);
    }

    /// <summary>
    /// Metodo para generar una orden del tipo Gastos
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_GenerarOrdenTipoG(OrdenVenta objOrdenVenta)
    {
        // Sector A
        fn_GenerarSectorA(objOrdenVenta);
        // Sector B
        fn_GenerarSectorB(objOrdenVenta);
        // Sector C
        fn_GenerarSectorC(objOrdenVenta);
        // Sector D
        fn_GenerarSectorD(objOrdenVenta);
        // Sector E
        objOrdenVenta.bAplicaGastos = true;
        objOrdenVenta.fn_GenerarTablaSectorE(objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorE(objOrdenVenta.sTablaSectorE, objOrdenVenta);
        // Sector F
        objOrdenVenta.fn_GenerarTablaSectorF(objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorF(objOrdenVenta.sTablaSectorF, objOrdenVenta);
        // Sector G
        // Instancia clase moneda
        Moneda objMoneda = new Moneda();
        objOrdenVenta.fn_AgregarInfoSectorG(objMoneda.fn_ConvertirATexto((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos), objOrdenVenta.sMoneda, objOrdenVenta.sIdioma), objOrdenVenta);
    }

    /// <summary>
    /// Metodo para gvenerar orden del tipo Honorarios
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_GenerarOrdenTipoH(OrdenVenta objOrdenVenta)
    {
        // Sector A
        fn_GenerarSectorA(objOrdenVenta);
        // Sector B
        fn_GenerarSectorB(objOrdenVenta);
        // Sector C
        fn_GenerarSectorC(objOrdenVenta);
        // Sector D
        fn_GenerarSectorD(objOrdenVenta);
        // Sector E
        objOrdenVenta.bAplicaHonorarios = true;
        objOrdenVenta.fn_GenerarTablaSectorE(objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorE(objOrdenVenta.sTablaSectorE, objOrdenVenta);
        // Sector F
        objOrdenVenta.fn_GenerarTablaSectorF(objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorF(objOrdenVenta.sTablaSectorF, objOrdenVenta);
        // Sector G
        // Instancia clase moneda
        Moneda objMoneda = new Moneda();
        objOrdenVenta.fn_AgregarInfoSectorG(objMoneda.fn_ConvertirATexto((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos), objOrdenVenta.sMoneda, objOrdenVenta.sIdioma), objOrdenVenta);
    }

    /// <summary>
    /// Metodo para generar orden del tipo Impuestos
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_GenerarOrdenTipoI(OrdenVenta objOrdenVenta)
    {
        // Sector A
        fn_GenerarSectorA(objOrdenVenta);
        // Sector B
        fn_GenerarSectorB(objOrdenVenta);
        // Sector C
        fn_GenerarSectorC(objOrdenVenta);
        // Sector D
        fn_GenerarSectorD(objOrdenVenta);
        // Sector E
        objOrdenVenta.bAplicaImpuestos = true;
        objOrdenVenta.fn_GenerarTablaSectorE(objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorE(objOrdenVenta.sTablaSectorE, objOrdenVenta);
        // Sector F
        objOrdenVenta.fn_GenerarTablaSectorF(objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorF(objOrdenVenta.sTablaSectorF, objOrdenVenta);
        // Sector G
        // Instancia clase moneda
        Moneda objMoneda = new Moneda();
        objOrdenVenta.fn_AgregarInfoSectorG(objMoneda.fn_ConvertirATexto((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos), objOrdenVenta.sMoneda, objOrdenVenta.sIdioma), objOrdenVenta);
    }

    /// <summary>
    /// Metodo para generar orden de tipo Impuestos/Honorarios
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_GenerarOrdenTipoIH(OrdenVenta objOrdenVenta)
    {
        // Sector A
        fn_GenerarSectorA(objOrdenVenta);
        // Sector B
        fn_GenerarSectorB(objOrdenVenta);
        // Sector C
        fn_GenerarSectorC(objOrdenVenta);
        // Sector D
        fn_GenerarSectorD(objOrdenVenta);
        // Sector E
        objOrdenVenta.bAplicaHonorarios = true;
        objOrdenVenta.bAplicaImpuestos = true;
        objOrdenVenta.fn_GenerarTablaSectorE(objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorE(objOrdenVenta.sTablaSectorE, objOrdenVenta);
        // Sector F
        objOrdenVenta.fn_GenerarTablaSectorF(objOrdenVenta);
        objOrdenVenta.fn_AgregarInfoSectorF(objOrdenVenta.sTablaSectorF, objOrdenVenta);
        // Sector G
        // Instancia clase moneda
        Moneda objMoneda = new Moneda();
        objOrdenVenta.fn_AgregarInfoSectorG(objMoneda.fn_ConvertirATexto((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos), objOrdenVenta.sMoneda, objOrdenVenta.sIdioma), objOrdenVenta);
    }

    /// <summary>
    /// Metodo para agregar informacion al sector A
    /// </summary>
    /// <param name="sInfo">Información a agregar</param>
    /// <param name="objOrdenVenta"></param>
    private void fn_AgregarInfoSectorA(string sInfo, OrdenVenta objOrdenVenta)
    {
        // Agregar html al sector
        objOrdenVenta.sSectorA += sInfo + "<br />";
    }

    /// <summary>
    /// Metodo para agregar información al sector B
    /// </summary>
    /// <param name="sInfo">Información a agregar</param>
    /// <param name="objOrdenVenta"></param>
    private void fn_AgregarInfoSectorB(string sInfo, OrdenVenta objOrdenVenta)
    {
        // Agregar html al sector
        objOrdenVenta.sSectorB += sInfo + "<br />";
    }

    /// <summary>
    /// Metodo para agregar informacion al sector C
    /// </summary>
    /// <param name="sInfo">Informacion a agregar</param>
    /// <param name="objOrdenVenta"></param>
    private void fn_AgregarInfoSectorC(string sInfo, OrdenVenta objOrdenVenta)
    {
        // Agregar html al sector
        objOrdenVenta.sSectorC += sInfo + "<br />";
    }

    /// <summary>
    /// Metodo para agregar informacion al sector D
    /// </summary>
    /// <param name="sInfo">Información a agregar</param>
    /// <param name="objOrdenVenta"></param>
    private void fn_AgregarInfoSectorD(string sInfo, OrdenVenta objOrdenVenta)
    {
        // Agregar html al sector
        objOrdenVenta.sSectorD += "<td>" + sInfo + "</td>";
    }

    /// <summary>
    /// Metodo para agregar información al sector E
    /// </summary>
    /// <param name="sInfo">Informacion a agregar</param>
    /// <param name="objOrdenVenta"></param>
    private void fn_AgregarInfoSectorE(string sInfo, OrdenVenta objOrdenVenta)
    {
        // Agregar html al sector
        objOrdenVenta.sSectorE += sInfo;
    }

    /// <summary>
    /// Metodo para agregar información al sector F
    /// </summary>
    /// <param name="sInfo">Información a agregar</param>
    /// <param name="objOrdenVenta"></param>
    private void fn_AgregarInfoSectorF(string sInfo, OrdenVenta objOrdenVenta)
    {
        // Agregar html al sector
        objOrdenVenta.sSectorF += sInfo;
    }

    /// <summary>
    /// Metodo para agregar información al sector G
    /// </summary>
    /// <param name="sInfo">Información a agregar</param>
    /// <param name="objOrdenVenta"></param>
    private void fn_AgregarInfoSectorG(string sInfo, OrdenVenta objOrdenVenta)
    {
        // Agregar html al sector
        objOrdenVenta.sSectorG += "<b>" + sInfo + "<br />";
    }

    /******************************/
    #endregion

    #region Generar PDF
    #region FORMATO ANTERIOR
    #region PDF TIPO GI
    /// <summary>
    /// Metodo para generar un pdf de orden de venta del tipo Gastos Impuestos
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    [Obsolete("Formato anterior.")]
    private void fn_GenerarPDFTipoGI(OrdenVenta objOrdenVenta)
    {
        // Declarar el documento
        Document objDocumento = new Document(PageSize.LETTER);

        // Definir donde se va a guardar el pdf
        DateTime Hoy = DateTime.Now;
        objOrdenVenta.sNombreArchivo = "OrdenVentaGastosImpuestos_" + objOrdenVenta.sFolioTransitorio.Replace('/', '_')
                                       + "_"
                                       + Hoy.Year
                                       + Hoy.Month
                                       + Hoy.Day
                                       + Hoy.Hour
                                       + Hoy.Minute
                                       + Hoy.Second
                                       + ".pdf";
        string sRuta = HttpContext.Current.Server.MapPath("../../Documentos/OrdenesVenta/" + objOrdenVenta.sNombreArchivo);
        PdfWriter objWriter = PdfWriter.GetInstance(objDocumento, new FileStream(sRuta, FileMode.Create));

        // Poner titulo y autor
        objDocumento.AddTitle("Orden de venta");
        objDocumento.AddCreator("NAD GLOBAL");

        // Se abre el archivo para modificarlo
        objDocumento.Open();

        // Agregar footer
        PdfFooter objFooter = new PdfFooter();
        objFooter.sNombreArchivo = sNombreArchivo;
        objWriter.PageEvent = objFooter;

        // Añadir table contenedora de los sectores A, B y C
        PdfPTable tblSectoresABC = new PdfPTable(2);
        tblSectoresABC.WidthPercentage = 100;

        // Se declara la fuente a usar
        BaseFont bfFuente = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, false);
        Font ftFuente = new Font(bfFuente, 7);
        Font ftFuenteGrande = new Font(bfFuente, 9);

        // SECTOR A //////////////////
        PdfPCell clSectorA = new PdfPCell();
        clSectorA.Border = PdfPCell.NO_BORDER;
        //Agregar informacion
        fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sNombreCliente, ftFuenteGrande);
        fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sRFC, ftFuenteGrande);
        fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sCalle + " "
                                          + objOrdenVenta.sNoExterior + " "
                                          + objOrdenVenta.sNoInterior + " "
                                          + objOrdenVenta.sColonia + " "
                                          + objOrdenVenta.sCiudad + ", "
                                          + objOrdenVenta.sPais + ", CP:"
                                          + objOrdenVenta.sCP, ftFuenteGrande);
        // Agregar sector
        tblSectoresABC.AddCell(clSectorA);
        ///////////////////////////////////

        // SECTOR B ///////////////////////
        PdfPCell clSectorB = new PdfPCell();
        clSectorB.Border = PdfPCell.NO_BORDER;
        // Tabla del sector B
        PdfPTable tblSectorB = new PdfPTable(3);
        // Agregar informacion
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "CUENTA DE GASTOS NO: ",
                                            objOrdenVenta.sCuentaGastos, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "N/REF: ",
                                            objOrdenVenta.sRefOperativa, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "FECHA: ",
                                            objOrdenVenta.sFecha, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "REGIMEN ADUANERO: ",
                                            objOrdenVenta.sTipoOperacion, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "REEXPEDIDA POR: ",
                                            objOrdenVenta.sAduana, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "TALON ADJUNTO: ",
                                            objOrdenVenta.sClaveAduana, ftFuenteGrande);
        // Agregar tabla a celda
        clSectorB.AddElement(tblSectorB);
        // Agregar sector
        tblSectoresABC.AddCell(clSectorB);
        //////////////////////////////////


        // SECTOR C //////////////////////
        PdfPCell clSectorC = new PdfPCell();
        clSectorC.Border = PdfPCell.NO_BORDER;
        // Agregar informacion
        fn_AgregarInfoSectorCPdf(clSectorC, "FACTURA(S): " + objOrdenVenta.sFacturas, ftFuenteGrande);
        fn_AgregarInfoSectorCPdf(clSectorC, "OBSERVACIONES: " + objOrdenVenta.sObservaciones, ftFuenteGrande);
        if (objOrdenVenta.sPlantaDestino != "NO APLICA")
            fn_AgregarInfoSectorCPdf(clSectorC, "PLANTA: " + objOrdenVenta.sPlantaDestino, ftFuenteGrande);
        fn_AgregarInfoSectorCPdf(clSectorC, "PEDIMENTO: " + objOrdenVenta.sPedimento, ftFuenteGrande);
        // Agregar sector
        tblSectoresABC.AddCell(clSectorC);
        tblSectoresABC.AddCell(fn_ObtenerCell(new Phrase(""), Element.ALIGN_CENTER, 1));
        //////////////////////////////////

        // Agregar sectores A B y C
        objDocumento.Add(tblSectoresABC);
        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));

        // SECTOR D //////////////////////
        PdfPTable tblSectorD = new PdfPTable(5);
        tblSectorD.WidthPercentage = 100;
        // Agregar informacion
        // Encabezados
        fn_AgregarInfoSectorDPdf(tblSectorD, "MARCAS", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "BULTOS", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "CLASE", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "DESCRIPCION", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "PESO BRUTO", ftFuente);
        // Info
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sMarca, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sBulto, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sClase, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sDescripcion, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sPesoBruto, ftFuente);
        // Agregar seccion
        objDocumento.Add(tblSectorD);
        //////////////////////////////////

        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));

        // SECTOR E //////////////////////
        PdfPTable tblSectorE = new PdfPTable(6);
        tblSectorE.WidthPercentage = 100;
        // Encabezado
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Servicios", ftFuente, 2);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Importe", ftFuente, 1);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Iva", ftFuente, 1);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Retencion", ftFuente, 1);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Total", ftFuente, 1);
        // Informacion
        // Servicios
        objOrdenVenta.dtbSectorE = new DataTable();
        objOrdenVenta.dtbSectorE.Columns.AddRange(new DataColumn[]{
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn()
        });
        objOrdenVenta.fn_ObtenerInformacionGastosPdf(objOrdenVenta);
        objOrdenVenta.fn_ObtenerInformacionImpuestosPdf(objOrdenVenta);

        foreach (DataRow objRow in objOrdenVenta.dtbSectorE.Rows)
        {
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[0].ToString(), ftFuente, 2, false);
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[1].ToString(), ftFuente, 1, false);
            fn_AgregarInfoSectorECompPdf(tblSectorE, objRow[2].ToString(), objRow[3].ToString(), ftFuente, 1);
            fn_AgregarInfoSectorECompPdf(tblSectorE, objRow[4].ToString(), objRow[5].ToString(), ftFuente, 1);
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[6].ToString(), ftFuente, 1, false);
        }

        // Espacio para total
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);

        // Total gastos
        fn_AgregarInfoSectorEPdf(tblSectorE, "TOTAL GASTOS COMPROBADOS", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, fn_FormatearMoneda(objOrdenVenta.dTotalImporte.ToString()), ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", fn_FormatearMoneda(objOrdenVenta.dTotalIva.ToString()), ftFuente, 1);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", fn_FormatearMoneda(objOrdenVenta.dTotalRetencion.ToString()), ftFuente, 1);
        fn_AgregarInfoSectorEPdf(tblSectorE, fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()), ftFuente, 1, false);

        // Si esta timbrada
        if (objOrdenVenta.bTimbrada)
        {
            objOrdenVenta.dtbSectorE = new DataTable();
            objOrdenVenta.dtbSectorE.Columns.AddRange(new DataColumn[]{
                new DataColumn(),
                new DataColumn(),
                new DataColumn(),
                new DataColumn(),
                new DataColumn(),
                new DataColumn(),
                new DataColumn()
            });
            objOrdenVenta.fn_ObtenerInformacionTimbradoPdf(objOrdenVenta);

            foreach (DataRow objRow in objOrdenVenta.dtbSectorE.Rows)
            {
                fn_AgregarInfoSectorEPdf(tblSectorE, objRow[0].ToString(), ftFuente, 2, false);
                fn_AgregarInfoSectorEPdf(tblSectorE, objRow[1].ToString(), ftFuente, 1, false);
                fn_AgregarInfoSectorECompPdf(tblSectorE, objRow[2].ToString(), objRow[3].ToString(), ftFuente, 1);
                fn_AgregarInfoSectorECompPdf(tblSectorE, objRow[4].ToString(), objRow[5].ToString(), ftFuente, 1);
                fn_AgregarInfoSectorEPdf(tblSectorE, objRow[6].ToString(), ftFuente, 1, false);
            }
        }

        // Espacio para total
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);

        // Total
        fn_AgregarInfoSectorEPdf(tblSectorE, "SUBTOTAL", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, fn_FormatearMoneda(objOrdenVenta.dTotalImporte.ToString()), ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", fn_FormatearMoneda(objOrdenVenta.dTotalIva.ToString()), ftFuente, 1);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", fn_FormatearMoneda(objOrdenVenta.dTotalRetencion.ToString()), ftFuente, 1);
        fn_AgregarInfoSectorEPdf(tblSectorE, fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()), ftFuente, 1, false);

        // Totales, anticipo y saldo neto
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", "TOTAL", ftFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorE, "$" + fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()), ftFuente, 1, false);

        objOrdenVenta.fn_ObtenerInformacionAnticipo(objOrdenVenta);

        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", "[-] ANTICIPOS", ftFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorE, "$" + fn_FormatearMoneda(objOrdenVenta.dAnticipos.ToString()), ftFuente, 1, false);

        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", "SALDO NETO", ftFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorE, "$" + fn_FormatearMoneda((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos).ToString()), ftFuente, 1, false);

        // Agregar seccion
        objDocumento.Add(tblSectorE);
        //////////////////////////////////

        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));

        // SECTOR F //////////////////////
        // Tabla de la seccion
        PdfPTable tblSectorF = new PdfPTable(2);
        tblSectorF.WidthPercentage = 95;
        // Celda izquierda
        PdfPCell objCelda = new PdfPCell();
        objCelda.Border = PdfPCell.NO_BORDER;
        objCelda.CellEvent = new TopButtomDoubleMargenCell();
        // Tabla interna
        PdfPTable tblSectorInterna = new PdfPTable(3);
        tblSectorInterna.WidthPercentage = 95;
        // Agregar información
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "VALOR EN ADUANAS", "$" + fn_FormatearMoneda(objOrdenVenta.sValorAduanas != null ? objOrdenVenta.sValorAduanas : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "GTOS COMPROBADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sGastos != null ? objOrdenVenta.sGastos : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "IMPUESTOS PAGADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sImpuestosPagados != null ? objOrdenVenta.sImpuestosPagados : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "IMPUESTOS AFIANZADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sImpuestosAfianzados != null ? objOrdenVenta.sImpuestosAfianzados : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "", "", ftFuenteGrande, true);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "S/TARIFA OFICIAL", "$" + fn_FormatearMoneda(((decimal.Parse(objOrdenVenta.sValorAduanas != null ? objOrdenVenta.sValorAduanas : "0") +
                                                                               decimal.Parse(objOrdenVenta.sGastos != null ? objOrdenVenta.sGastos : "0") +
                                                                               decimal.Parse(objOrdenVenta.sImpuestosPagados != null ? objOrdenVenta.sImpuestosPagados : "0") +
                                                                               decimal.Parse(objOrdenVenta.sImpuestosAfianzados != null ? objOrdenVenta.sImpuestosAfianzados : "0"))).ToString()), ftFuenteGrande, false);
        // Agregar tabla interna a celda izquierda
        objCelda.AddElement(tblSectorInterna);
        // Celda derecha
        PdfPCell objCeldaHelp = fn_ObtenerCell(new Phrase(""), 0, 1);
        // Agregar a la tabla
        tblSectorF.AddCell(objCelda);
        tblSectorF.AddCell(objCeldaHelp);
        // Agregar seecion
        objDocumento.Add(tblSectorF);

        // Agregar espacio en blanco
        objDocumento.Add(new Phrase("\n"));

        // Agregar mensaje de pago
        objDocumento.Add(new Phrase("        **EL PAGO DE LA CONTRA PRESTACION SE HACE EN UNA SOLA EXHIBICION**", ftFuente));

        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));
        //////////////////////////////////

        // SECTOR G //////////////////////
        // Instancia clase moneda
        Moneda objMoneda = new Moneda();
        objDocumento.Add(new Paragraph(objMoneda.fn_ConvertirATexto((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos), objOrdenVenta.sMoneda, objOrdenVenta.sIdioma), ftFuenteGrande) { Alignment = Element.ALIGN_CENTER });
        objDocumento.Add(new Paragraph("COMPROBANTE EXPEDIDO DE CONFORMIDAD CON EL ART. 84 DE LA LISR Y DEMAS DISPOSICIONES FISCALES", ftFuente) { Alignment = Element.ALIGN_CENTER });
        //////////////////////////////////

        // Cerrar documento
        objDocumento.Close();
        objWriter.Close();
    }
    #endregion

    #region PDF TIPO GIH
    /// <summary>
    /// Metodo para generar pdf de orden de tipo de venta del tipo Gastos/Impuestos/Honorarios
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    [Obsolete("Formato anterior.")]
    private void fn_GenerarPDFTipoGIH(OrdenVenta objOrdenVenta)
    {
        // Declarar el documento
        Document objDocumento = new Document(PageSize.LETTER);

        // Definir donde se va a guardar el pdf
        DateTime Hoy = DateTime.Now;
        objOrdenVenta.sNombreArchivo = "OrdenVentaGastosImpuestosHonorarios_" + objOrdenVenta.sFolioTransitorio.Replace('/', '_')
                                       + "_"
                                       + Hoy.Year
                                       + Hoy.Month
                                       + Hoy.Day
                                       + Hoy.Hour
                                       + Hoy.Minute
                                       + Hoy.Second
                                       + ".pdf";
        string sRuta = HttpContext.Current.Server.MapPath("../../Documentos/OrdenesVenta/" + objOrdenVenta.sNombreArchivo);
        PdfWriter objWriter = PdfWriter.GetInstance(objDocumento, new FileStream(sRuta, FileMode.Create));

        // Poner titulo y autor
        objDocumento.AddTitle("Orden de venta");
        objDocumento.AddCreator("NAD GLOBAL");

        // Se abre el archivo para modificarlo
        objDocumento.Open();

        // Agregar footer
        PdfFooter objFooter = new PdfFooter();
        objFooter.sNombreArchivo = sNombreArchivo;
        objWriter.PageEvent = objFooter;

        // Añadir table contenedora de los sectores A, B y C
        PdfPTable tblSectoresABC = new PdfPTable(2);
        tblSectoresABC.WidthPercentage = 100;

        // Se declara la fuente a usar
        BaseFont bfFuente = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, false);
        Font ftFuente = new Font(bfFuente, 7);
        Font ftFuenteGrande = new Font(bfFuente, 9);

        // SECTOR A //////////////////
        PdfPCell clSectorA = new PdfPCell();
        clSectorA.Border = PdfPCell.NO_BORDER;
        //Agregar informacion
        fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sNombreCliente, ftFuenteGrande);
        fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sRFC, ftFuenteGrande);
        fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sCalle + " "
                                          + objOrdenVenta.sNoExterior + " "
                                          + objOrdenVenta.sNoInterior + " "
                                          + objOrdenVenta.sColonia + " "
                                          + objOrdenVenta.sCiudad + ", "
                                          + objOrdenVenta.sPais + ", CP:"
                                          + objOrdenVenta.sCP, ftFuenteGrande);
        // Agregar sector
        tblSectoresABC.AddCell(clSectorA);
        ///////////////////////////////////

        // SECTOR B ///////////////////////
        PdfPCell clSectorB = new PdfPCell();
        clSectorB.Border = PdfPCell.NO_BORDER;
        // Tabla del sector B
        PdfPTable tblSectorB = new PdfPTable(3);
        // Agregar informacion
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "CUENTA DE GASTOS NO: ",
                                            objOrdenVenta.sCuentaGastos, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "N/REF: ",
                                            objOrdenVenta.sRefOperativa, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "FECHA: ",
                                            objOrdenVenta.sFecha, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "REGIMEN ADUANERO: ",
                                            objOrdenVenta.sTipoOperacion, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "REEXPEDIDA POR: ",
                                            objOrdenVenta.sAduana, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "TALON ADJUNTO: ",
                                            objOrdenVenta.sClaveAduana, ftFuenteGrande);
        // Agregar tabla a celda
        clSectorB.AddElement(tblSectorB);
        // Agregar sector
        tblSectoresABC.AddCell(clSectorB);
        //////////////////////////////////


        // SECTOR C //////////////////////
        PdfPCell clSectorC = new PdfPCell();
        clSectorC.Border = PdfPCell.NO_BORDER;
        // Agregar informacion
        fn_AgregarInfoSectorCPdf(clSectorC, "CONOCIMIENTO EMBARQUE: " + objOrdenVenta.sTipoOperacion, ftFuenteGrande);
        fn_AgregarInfoSectorCPdf(clSectorC, "FACTURA(S): " + objOrdenVenta.sFacturas, ftFuenteGrande);
        fn_AgregarInfoSectorCPdf(clSectorC, "OBSERVACIONES: " + objOrdenVenta.sObservaciones, ftFuenteGrande);
        if (objOrdenVenta.sPlantaDestino != "NO APLICA")
            fn_AgregarInfoSectorCPdf(clSectorC, "PLANTA: " + objOrdenVenta.sPlantaDestino, ftFuenteGrande);
        fn_AgregarInfoSectorCPdf(clSectorC, "PEDIMENTO: " + objOrdenVenta.sPedimento, ftFuenteGrande);
        // Agregar sector
        tblSectoresABC.AddCell(clSectorC);
        tblSectoresABC.AddCell(fn_ObtenerCell(new Phrase(""), Element.ALIGN_CENTER, 1));
        //////////////////////////////////

        // Agregar sectores A B y C
        objDocumento.Add(tblSectoresABC);
        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));

        // SECTOR D //////////////////////
        PdfPTable tblSectorD = new PdfPTable(5);
        tblSectorD.WidthPercentage = 100;
        // Agregar informacion
        // Encabezados
        fn_AgregarInfoSectorDPdf(tblSectorD, "MARCAS", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "BULTOS", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "CLASE", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "DESCRIPCION", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "PESO BRUTO", ftFuente);
        // Info
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sMarca, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sBulto, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sClase, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sDescripcion, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sPesoBruto, ftFuente);
        // Agregar seccion
        objDocumento.Add(tblSectorD);
        //////////////////////////////////

        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));

        // SECTOR E //////////////////////
        PdfPTable tblSectorE = new PdfPTable(6);
        tblSectorE.WidthPercentage = 100;
        // Reinstanciar datatable
        objOrdenVenta.dtbSectorE = new DataTable();
        objOrdenVenta.dtbSectorE.Columns.AddRange(new DataColumn[]{
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn()
        });
        // Encabezado
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Servicios", ftFuente, 2);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Importe", ftFuente, 1);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Iva", ftFuente, 1);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Retencion", ftFuente, 1);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Total", ftFuente, 1);
        // Informacion
        objOrdenVenta.fn_ObtenerInformacionGastosPdf(objOrdenVenta);
        objOrdenVenta.fn_ObtenerInformacionImpuestosPdf(objOrdenVenta);

        foreach (DataRow objRow in objOrdenVenta.dtbSectorE.Rows)
        {
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[0].ToString(), ftFuente, 2, false);
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[1].ToString(), ftFuente, 1, false);
            fn_AgregarInfoSectorECompPdf(tblSectorE, objRow[2].ToString(), objRow[3].ToString(), ftFuente, 1);
            fn_AgregarInfoSectorECompPdf(tblSectorE, objRow[4].ToString(), objRow[5].ToString(), ftFuente, 1);
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[6].ToString(), ftFuente, 1, false);
        }
        // Espacio en blanco
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        // Total gastos
        fn_AgregarInfoSectorEPdf(tblSectorE, "TOTAL GASTOS COMPROBADOS", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, fn_FormatearMoneda(objOrdenVenta.dTotalImporte.ToString()), ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", fn_FormatearMoneda(objOrdenVenta.dTotalIva.ToString()), ftFuente, 1);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", fn_FormatearMoneda(objOrdenVenta.dTotalRetencion.ToString()), ftFuente, 1);
        fn_AgregarInfoSectorEPdf(tblSectorE, fn_FormatearMoneda((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos).ToString()), ftFuente, 1, false);
        // Servicios
        objOrdenVenta.dtbSectorE = new DataTable();
        objOrdenVenta.dtbSectorE.Columns.AddRange(new DataColumn[]{
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn()
        });
        objOrdenVenta.fn_ObtenerInformacionHonorariosPdf(objOrdenVenta);

        foreach (DataRow objRow in objOrdenVenta.dtbSectorE.Rows)
        {
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[0].ToString(), ftFuente, 2, false);
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[1].ToString(), ftFuente, 1, false);
            fn_AgregarInfoSectorECompPdf(tblSectorE, objRow[2].ToString(), objRow[3].ToString(), ftFuente, 1);
            fn_AgregarInfoSectorECompPdf(tblSectorE, objRow[4].ToString(), objRow[5].ToString(), ftFuente, 1);
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[6].ToString(), ftFuente, 1, false);
        }

        // Espacio para total
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);

        // Total
        fn_AgregarInfoSectorEPdf(tblSectorE, "SUBTOTAL", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, fn_FormatearMoneda(objOrdenVenta.dTotalImporte.ToString()), ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", fn_FormatearMoneda(objOrdenVenta.dTotalIva.ToString()), ftFuente, 1);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", fn_FormatearMoneda(objOrdenVenta.dTotalRetencion.ToString()), ftFuente, 1);
        fn_AgregarInfoSectorEPdf(tblSectorE, fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()), ftFuente, 1, false);

        // Totales, anticipo y saldo neto
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", "TOTAL", ftFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorE, "$" + fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()), ftFuente, 1, false);

        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", "[-] ANTICIPOS", ftFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorE, "$" + fn_FormatearMoneda(objOrdenVenta.dAnticipos.ToString()), ftFuente, 1, false);

        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", "SALDO NETO", ftFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorE, "$" + fn_FormatearMoneda((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos).ToString()), ftFuente, 1, false);

        // Agregar seccion
        objDocumento.Add(tblSectorE);
        //////////////////////////////////

        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));

        // SECTOR F //////////////////////
        // Tabla de la seccion
        PdfPTable tblSectorF = new PdfPTable(2);
        tblSectorF.WidthPercentage = 95;
        // Celda izquierda
        PdfPCell objCelda = new PdfPCell();
        objCelda.Border = PdfPCell.NO_BORDER;
        objCelda.CellEvent = new TopButtomDoubleMargenCell();
        // Tabla interna
        PdfPTable tblSectorInterna = new PdfPTable(3);
        tblSectorInterna.WidthPercentage = 95;
        // Agregar información
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "VALOR EN ADUANAS", "$" + fn_FormatearMoneda(objOrdenVenta.sValorAduanas != null ? objOrdenVenta.sValorAduanas : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "GTOS COMPROBADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sGastos != null ? objOrdenVenta.sGastos : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "IMPUESTOS PAGADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sImpuestosPagados != null ? objOrdenVenta.sImpuestosPagados : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "IMPUESTOS AFIANZADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sImpuestosAfianzados != null ? objOrdenVenta.sImpuestosAfianzados : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "", "", ftFuenteGrande, true);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "S/TARIFA OFICIAL", "$" + fn_FormatearMoneda(((decimal.Parse(objOrdenVenta.sValorAduanas != null ? objOrdenVenta.sValorAduanas : "0") +
                                                                               decimal.Parse(objOrdenVenta.sGastos != null ? objOrdenVenta.sGastos : "0") +
                                                                               decimal.Parse(objOrdenVenta.sImpuestosPagados != null ? objOrdenVenta.sImpuestosPagados : "0") +
                                                                               decimal.Parse(objOrdenVenta.sImpuestosAfianzados != null ? objOrdenVenta.sImpuestosAfianzados : "0"))).ToString()), ftFuenteGrande, false);
        // Agregar tabla interna a celda izquierda
        objCelda.AddElement(tblSectorInterna);
        // Celda derecha
        PdfPCell objCeldaHelp = fn_ObtenerCell(new Phrase(""), 0, 1);
        // Agregar a la tabla
        tblSectorF.AddCell(objCelda);
        tblSectorF.AddCell(objCeldaHelp);
        // Agregar seecion
        objDocumento.Add(tblSectorF);

        // Agregar planta
        if (objOrdenVenta.sPlantaDestino != "NO APLICA")
            objDocumento.Add(new Phrase("        Planta:" + objOrdenVenta.sPlantaDestino, ftFuenteGrande));

        // Agregar espacio en blanco
        objDocumento.Add(new Phrase("\n"));

        // Agregar mensaje de pago
        objDocumento.Add(new Phrase("        **EL PAGO DE LA CONTRA PRESTACION SE HACE EN UNA SOLA EXHIBICION**", ftFuente));

        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));
        //////////////////////////////////

        // SECTOR G //////////////////////
        // Instancia clase moneda
        Moneda objMoneda = new Moneda();
        objDocumento.Add(new Paragraph(objMoneda.fn_ConvertirATexto((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos), objOrdenVenta.sMoneda, objOrdenVenta.sIdioma), ftFuenteGrande) { Alignment = Element.ALIGN_CENTER });
        objDocumento.Add(new Paragraph("COMPROBANTE EXPEDIDO DE CONFORMIDAD CON EL ART. 84 DE LA LISR Y DEMAS DISPOSICIONES FISCALES", ftFuente) { Alignment = Element.ALIGN_CENTER });
        //////////////////////////////////

        // Cerrar documento
        objDocumento.Close();
        objWriter.Close();
    }
    #endregion

    #region PDF TIPO G
    /// <summary>
    /// Metodo para generar pdf de orden de venta del tipo Gastos
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    [Obsolete("Formato anterior.")]
    private void fn_GenerarPDFTipoG(OrdenVenta objOrdenVenta)
    {
        // Declarar el documento
        Document objDocumento = new Document(PageSize.LETTER);

        // Definir donde se va a guardar el pdf
        DateTime Hoy = DateTime.Now;
        objOrdenVenta.sNombreArchivo = "OrdenVentaGastos_" + objOrdenVenta.sFolioTransitorio.Replace('/', '_')
                                       + "_"
                                       + Hoy.Year
                                       + Hoy.Month
                                       + Hoy.Day
                                       + Hoy.Hour
                                       + Hoy.Minute
                                       + Hoy.Second
                                       + ".pdf";
        string sRuta = HttpContext.Current.Server.MapPath("../../Documentos/OrdenesVenta/" + objOrdenVenta.sNombreArchivo);
        PdfWriter objWriter = PdfWriter.GetInstance(objDocumento, new FileStream(sRuta, FileMode.Create));

        // Poner titulo y autor
        objDocumento.AddTitle("Orden de venta");
        objDocumento.AddCreator("NAD GLOBAL");

        // Se abre el archivo para modificarlo
        objDocumento.Open();

        // Agregar footer
        PdfFooter objFooter = new PdfFooter();
        objFooter.sNombreArchivo = sNombreArchivo;
        objWriter.PageEvent = objFooter;

        // Añadir table contenedora de los sectores A, B y C
        PdfPTable tblSectoresABC = new PdfPTable(2);
        tblSectoresABC.WidthPercentage = 100;

        // Se declara la fuente a usar
        BaseFont bfFuente = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, false);
        Font ftFuente = new Font(bfFuente, 7);
        Font ftFuenteGrande = new Font(bfFuente, 9);

        // SECTOR A //////////////////
        PdfPCell clSectorA = new PdfPCell();
        clSectorA.Border = PdfPCell.NO_BORDER;
        //Agregar informacion
        fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sNombreCliente, ftFuenteGrande);
        fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sRFC, ftFuenteGrande);
        fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sCalle + " "
                                          + objOrdenVenta.sNoExterior + " "
                                          + objOrdenVenta.sNoInterior + " "
                                          + objOrdenVenta.sColonia + " "
                                          + objOrdenVenta.sCiudad + ", "
                                          + objOrdenVenta.sPais + ", CP:"
                                          + objOrdenVenta.sCP, ftFuenteGrande);
        // Agregar sector
        tblSectoresABC.AddCell(clSectorA);
        ///////////////////////////////////

        // SECTOR B ///////////////////////
        PdfPCell clSectorB = new PdfPCell();
        clSectorB.Border = PdfPCell.NO_BORDER;
        // Tabla del sector B
        PdfPTable tblSectorB = new PdfPTable(3);
        // Agregar informacion
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "CUENTA DE GASTOS NO: ",
                                            objOrdenVenta.sCuentaGastos, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "N/REF: ",
                                            objOrdenVenta.sRefOperativa, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "FECHA: ",
                                            objOrdenVenta.sFecha, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "REGIMEN ADUANERO: ",
                                            objOrdenVenta.sTipoOperacion, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "REEXPEDIDA POR: ",
                                            objOrdenVenta.sAduana, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "TALON ADJUNTO: ",
                                            objOrdenVenta.sClaveAduana, ftFuenteGrande);
        // Agregar tabla a celda
        clSectorB.AddElement(tblSectorB);
        // Agregar sector
        tblSectoresABC.AddCell(clSectorB);
        //////////////////////////////////


        // SECTOR C //////////////////////
        PdfPCell clSectorC = new PdfPCell();
        clSectorC.Border = PdfPCell.NO_BORDER;
        // Agregar informacion
        fn_AgregarInfoSectorCPdf(clSectorC, "CONOCIMIENTO EMBARQUE: " + objOrdenVenta.sTipoOperacion, ftFuenteGrande);
        fn_AgregarInfoSectorCPdf(clSectorC, "FACTURA(S): " + objOrdenVenta.sFacturas, ftFuenteGrande);
        fn_AgregarInfoSectorCPdf(clSectorC, "OBSERVACIONES: " + objOrdenVenta.sObservaciones, ftFuenteGrande);
        if (objOrdenVenta.sPlantaDestino != "NO APLICA")
            fn_AgregarInfoSectorCPdf(clSectorC, "PLANTA: " + objOrdenVenta.sPlantaDestino, ftFuenteGrande);
        fn_AgregarInfoSectorCPdf(clSectorC, "PEDIMENTO: " + objOrdenVenta.sPedimento, ftFuenteGrande);
        // Agregar sector
        tblSectoresABC.AddCell(clSectorC);
        tblSectoresABC.AddCell(fn_ObtenerCell(new Phrase(""), Element.ALIGN_CENTER, 1));
        //////////////////////////////////

        // Agregar sectores A B y C
        objDocumento.Add(tblSectoresABC);
        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));

        // SECTOR D //////////////////////
        PdfPTable tblSectorD = new PdfPTable(5);
        tblSectorD.WidthPercentage = 100;
        // Agregar informacion
        // Encabezados
        fn_AgregarInfoSectorDPdf(tblSectorD, "MARCAS", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "BULTOS", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "CLASE", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "DESCRIPCION", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "PESO BRUTO", ftFuente);
        // Info
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sMarca, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sBulto, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sClase, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sDescripcion, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sPesoBruto, ftFuente);
        // Agregar seccion
        objDocumento.Add(tblSectorD);
        //////////////////////////////////

        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));

        // SECTOR E //////////////////////
        PdfPTable tblSectorE = new PdfPTable(6);
        tblSectorE.WidthPercentage = 100;
        // Encabezado
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Servicios", ftFuente, 2);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Importe", ftFuente, 1);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Iva", ftFuente, 1);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Retencion", ftFuente, 1);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Total", ftFuente, 1);
        // Informacion
        // Espacio en blanco
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        // Reinstanciar datatable
        objOrdenVenta.dtbSectorE = new DataTable();
        objOrdenVenta.dtbSectorE.Columns.AddRange(new DataColumn[]{
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn()
        });
        // Informacion
        objOrdenVenta.fn_ObtenerInformacionGastosPdf(objOrdenVenta);

        foreach (DataRow objRow in objOrdenVenta.dtbSectorE.Rows)
        {
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[0].ToString(), ftFuente, 2, false);
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[1].ToString(), ftFuente, 1, false);
            fn_AgregarInfoSectorECompPdf(tblSectorE, objRow[2].ToString(), objRow[3].ToString(), ftFuente, 1);
            fn_AgregarInfoSectorECompPdf(tblSectorE, objRow[4].ToString(), objRow[5].ToString(), ftFuente, 1);
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[6].ToString(), ftFuente, 1, false);
        }
        // Espacio en blanco
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);

        // Total gastos
        fn_AgregarInfoSectorEPdf(tblSectorE, "TOTAL GASTOS COMPROBADOS", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, fn_FormatearMoneda(objOrdenVenta.dTotalImporte.ToString()), ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", fn_FormatearMoneda(objOrdenVenta.dTotalIva.ToString()), ftFuente, 1);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", fn_FormatearMoneda(objOrdenVenta.dTotalRetencion.ToString()), ftFuente, 1);
        fn_AgregarInfoSectorEPdf(tblSectorE, fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()), ftFuente, 1, false);

        // Si esta timbrada
        if (objOrdenVenta.bTimbrada)
        {
            objOrdenVenta.dtbSectorE = new DataTable();
            objOrdenVenta.dtbSectorE.Columns.AddRange(new DataColumn[]{
                new DataColumn(),
                new DataColumn(),
                new DataColumn(),
                new DataColumn(),
                new DataColumn(),
                new DataColumn(),
                new DataColumn()
            });
            objOrdenVenta.fn_ObtenerInformacionTimbradoPdf(objOrdenVenta);

            foreach (DataRow objRow in objOrdenVenta.dtbSectorE.Rows)
            {
                fn_AgregarInfoSectorEPdf(tblSectorE, objRow[0].ToString(), ftFuente, 2, false);
                fn_AgregarInfoSectorEPdf(tblSectorE, objRow[1].ToString(), ftFuente, 1, false);
                fn_AgregarInfoSectorECompPdf(tblSectorE, objRow[2].ToString(), objRow[3].ToString(), ftFuente, 1);
                fn_AgregarInfoSectorECompPdf(tblSectorE, objRow[4].ToString(), objRow[5].ToString(), ftFuente, 1);
                fn_AgregarInfoSectorEPdf(tblSectorE, objRow[6].ToString(), ftFuente, 1, false);
            }
        }

        // Espacio para total
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);

        // Total
        fn_AgregarInfoSectorEPdf(tblSectorE, "SUBTOTAL", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, fn_FormatearMoneda(objOrdenVenta.dTotalImporte.ToString()), ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", fn_FormatearMoneda(objOrdenVenta.dTotalIva.ToString()), ftFuente, 1);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", fn_FormatearMoneda(objOrdenVenta.dTotalRetencion.ToString()), ftFuente, 1);
        fn_AgregarInfoSectorEPdf(tblSectorE, fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()), ftFuente, 1, false);

        // Totales, anticipo y saldo neto
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", "TOTAL", ftFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorE, "$" + fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()), ftFuente, 1, false);

        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", "[-] ANTICIPOS", ftFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorE, "$" + fn_FormatearMoneda(objOrdenVenta.dAnticipos.ToString()), ftFuente, 1, false);

        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", "SALDO NETO", ftFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorE, "$" + fn_FormatearMoneda((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos).ToString()), ftFuente, 1, false);

        // Agregar seccion
        objDocumento.Add(tblSectorE);
        //////////////////////////////////

        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));

        // SECTOR F //////////////////////
        // Tabla de la seccion
        PdfPTable tblSectorF = new PdfPTable(2);
        tblSectorF.WidthPercentage = 95;
        // Celda izquierda
        PdfPCell objCelda = new PdfPCell();
        objCelda.Border = PdfPCell.NO_BORDER;
        objCelda.CellEvent = new TopButtomDoubleMargenCell();
        // Tabla interna
        PdfPTable tblSectorInterna = new PdfPTable(3);
        tblSectorInterna.WidthPercentage = 95;
        // Agregar información
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "VALOR EN ADUANAS", "$" + fn_FormatearMoneda(objOrdenVenta.sValorAduanas != null ? objOrdenVenta.sValorAduanas : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "GTOS COMPROBADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sGastos != null ? objOrdenVenta.sGastos : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "IMPUESTOS PAGADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sImpuestosPagados != null ? objOrdenVenta.sImpuestosPagados : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "IMPUESTOS AFIANZADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sImpuestosAfianzados != null ? objOrdenVenta.sImpuestosAfianzados : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "", "", ftFuenteGrande, true);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "S/TARIFA OFICIAL", "$" + fn_FormatearMoneda(((decimal.Parse(objOrdenVenta.sValorAduanas != null ? objOrdenVenta.sValorAduanas : "0") +
                                                                               decimal.Parse(objOrdenVenta.sGastos != null ? objOrdenVenta.sGastos : "0") +
                                                                               decimal.Parse(objOrdenVenta.sImpuestosPagados != null ? objOrdenVenta.sImpuestosPagados : "0") +
                                                                               decimal.Parse(objOrdenVenta.sImpuestosAfianzados != null ? objOrdenVenta.sImpuestosAfianzados : "0"))).ToString()), ftFuenteGrande, false);
        // Agregar tabla interna a celda izquierda
        objCelda.AddElement(tblSectorInterna);
        // Celda derecha
        PdfPCell objCeldaHelp = fn_ObtenerCell(new Phrase(""), 0, 1);
        // Agregar a la tabla
        tblSectorF.AddCell(objCelda);
        tblSectorF.AddCell(objCeldaHelp);
        // Agregar seecion
        objDocumento.Add(tblSectorF);

        // Agregar planta
        if (objOrdenVenta.sPlantaDestino != "NO APLICA")
            objDocumento.Add(new Phrase("        Planta:" + objOrdenVenta.sPlantaDestino, ftFuenteGrande));

        // Agregar espacio en blanco
        objDocumento.Add(new Phrase("\n"));

        // Agregar mensaje de pago
        objDocumento.Add(new Phrase("        **EL PAGO DE LA CONTRA PRESTACION SE HACE EN UNA SOLA EXHIBICION**", ftFuente));

        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));
        //////////////////////////////////

        // SECTOR G //////////////////////
        // Instancia clase moneda
        Moneda objMoneda = new Moneda();
        objDocumento.Add(new Paragraph(objMoneda.fn_ConvertirATexto((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos), objOrdenVenta.sMoneda, objOrdenVenta.sIdioma), ftFuenteGrande) { Alignment = Element.ALIGN_CENTER });
        objDocumento.Add(new Paragraph("COMPROBANTE EXPEDIDO DE CONFORMIDAD CON EL ART. 84 DE LA LISR Y DEMAS DISPOSICIONES FISCALES", ftFuente) { Alignment = Element.ALIGN_CENTER });
        //////////////////////////////////

        // Cerrar documento
        objDocumento.Close();
        objWriter.Close();
    }
    #endregion

    #region PDF TIPO H
    /// <summary>
    /// Metodo para generar pdf de orden de venta del tipo Honorarios
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    [Obsolete("Formato anterior.")]
    private void fn_GenerarPDFTipoH(OrdenVenta objOrdenVenta)
    {
        // Declarar el documento
        Document objDocumento = new Document(PageSize.LETTER);

        // Definir donde se va a guardar el pdf
        DateTime Hoy = DateTime.Now;
        objOrdenVenta.sNombreArchivo = "OrdenVentaHonorarios_" + objOrdenVenta.sFolioTransitorio.Replace('/', '_')
                                       + "_"
                                       + Hoy.Year
                                       + Hoy.Month
                                       + Hoy.Day
                                       + Hoy.Hour
                                       + Hoy.Minute
                                       + Hoy.Second
                                       + ".pdf";
        string sRuta = HttpContext.Current.Server.MapPath("../../Documentos/OrdenesVenta/" + objOrdenVenta.sNombreArchivo);
        PdfWriter objWriter = PdfWriter.GetInstance(objDocumento, new FileStream(sRuta, FileMode.Create));

        // Poner titulo y autor
        objDocumento.AddTitle("Orden de venta");
        objDocumento.AddCreator("NAD GLOBAL");

        // Se abre el archivo para modificarlo
        objDocumento.Open();

        // Agregar footer
        PdfFooter objFooter = new PdfFooter();
        objFooter.sNombreArchivo = sNombreArchivo;
        objWriter.PageEvent = objFooter;

        // Añadir table contenedora de los sectores A, B y C
        PdfPTable tblSectoresABC = new PdfPTable(2);
        tblSectoresABC.WidthPercentage = 100;

        // Se declara la fuente a usar
        BaseFont bfFuente = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, false);
        Font ftFuente = new Font(bfFuente, 7);
        Font ftFuenteGrande = new Font(bfFuente, 9);

        // SECTOR A //////////////////
        PdfPCell clSectorA = new PdfPCell();
        clSectorA.Border = PdfPCell.NO_BORDER;
        //Agregar informacion
        fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sNombreCliente, ftFuenteGrande);
        fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sRFC, ftFuenteGrande);
        fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sCalle + " "
                                          + objOrdenVenta.sNoExterior + " "
                                          + objOrdenVenta.sNoInterior + " "
                                          + objOrdenVenta.sColonia + " "
                                          + objOrdenVenta.sCiudad + ", "
                                          + objOrdenVenta.sPais + ", CP:"
                                          + objOrdenVenta.sCP, ftFuenteGrande);
        // Agregar sector
        tblSectoresABC.AddCell(clSectorA);
        ///////////////////////////////////

        // SECTOR B ///////////////////////
        PdfPCell clSectorB = new PdfPCell();
        clSectorB.Border = PdfPCell.NO_BORDER;
        // Tabla del sector B
        PdfPTable tblSectorB = new PdfPTable(3);
        // Agregar informacion
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "CUENTA DE GASTOS NO: ",
                                            objOrdenVenta.sCuentaGastos, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "N/REF: ",
                                            objOrdenVenta.sRefOperativa, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "FECHA: ",
                                            objOrdenVenta.sFecha, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "REGIMEN ADUANERO: ",
                                            objOrdenVenta.sTipoOperacion, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "REEXPEDIDA POR: ",
                                            objOrdenVenta.sAduana, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "TALON ADJUNTO: ",
                                            objOrdenVenta.sClaveAduana, ftFuenteGrande);
        // Agregar tabla a celda
        clSectorB.AddElement(tblSectorB);
        // Agregar sector
        tblSectoresABC.AddCell(clSectorB);
        //////////////////////////////////


        // SECTOR C //////////////////////
        PdfPCell clSectorC = new PdfPCell();
        clSectorC.Border = PdfPCell.NO_BORDER;
        // Agregar informacion
        fn_AgregarInfoSectorCPdf(clSectorC, "CONOCIMIENTO EMBARQUE: " + objOrdenVenta.sTipoOperacion, ftFuenteGrande);
        fn_AgregarInfoSectorCPdf(clSectorC, "FACTURA(S): " + objOrdenVenta.sFacturas, ftFuenteGrande);
        fn_AgregarInfoSectorCPdf(clSectorC, "OBSERVACIONES: " + objOrdenVenta.sObservaciones, ftFuenteGrande);
        if (objOrdenVenta.sPlantaDestino != "NO APLICA")
            fn_AgregarInfoSectorCPdf(clSectorC, "PLANTA: " + objOrdenVenta.sPlantaDestino, ftFuenteGrande);
        fn_AgregarInfoSectorCPdf(clSectorC, "PEDIMENTO: " + objOrdenVenta.sPedimento, ftFuenteGrande);
        // Agregar sector
        tblSectoresABC.AddCell(clSectorC);
        tblSectoresABC.AddCell(fn_ObtenerCell(new Phrase(""), Element.ALIGN_CENTER, 1));
        //////////////////////////////////

        // Agregar sectores A B y C
        objDocumento.Add(tblSectoresABC);
        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));

        // SECTOR D //////////////////////
        PdfPTable tblSectorD = new PdfPTable(5);
        tblSectorD.WidthPercentage = 100;
        // Agregar informacion
        // Encabezados
        fn_AgregarInfoSectorDPdf(tblSectorD, "MARCAS", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "BULTOS", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "CLASE", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "DESCRIPCION", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "PESO BRUTO", ftFuente);
        // Info
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sMarca, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sBulto, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sClase, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sDescripcion, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sPesoBruto, ftFuente);
        // Agregar seccion
        objDocumento.Add(tblSectorD);
        //////////////////////////////////

        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));

        // SECTOR E //////////////////////
        PdfPTable tblSectorE = new PdfPTable(6);
        tblSectorE.WidthPercentage = 100;
        // Encabezado
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Servicios", ftFuente, 2);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Importe", ftFuente, 1);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Iva", ftFuente, 1);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Retencion", ftFuente, 1);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Total", ftFuente, 1);
        // Informacion
        // Espacio en blanco
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        // Total gastos
        fn_AgregarInfoSectorEPdf(tblSectorE, "TOTAL GASTOS COMPROBADOS", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, "$0.00", ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", "$0.00", ftFuente, 1);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", "$0.00", ftFuente, 1);
        fn_AgregarInfoSectorEPdf(tblSectorE, "$0.00", ftFuente, 1, false);
        // Servicios
        objOrdenVenta.dtbSectorE = new DataTable();
        objOrdenVenta.dtbSectorE.Columns.AddRange(new DataColumn[]{
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn()
        });
        objOrdenVenta.fn_ObtenerInformacionHonorariosPdf(objOrdenVenta);

        foreach (DataRow objRow in objOrdenVenta.dtbSectorE.Rows)
        {
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[0].ToString(), ftFuente, 2, false);
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[1].ToString(), ftFuente, 1, false);
            fn_AgregarInfoSectorECompPdf(tblSectorE, objRow[2].ToString(), objRow[3].ToString(), ftFuente, 1);
            fn_AgregarInfoSectorECompPdf(tblSectorE, objRow[4].ToString(), objRow[5].ToString(), ftFuente, 1);
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[6].ToString(), ftFuente, 1, false);
        }

        // Espacio para total
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);

        // Total
        fn_AgregarInfoSectorEPdf(tblSectorE, "SUBTOTAL", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, fn_FormatearMoneda(objOrdenVenta.dTotalImporte.ToString()), ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", fn_FormatearMoneda(objOrdenVenta.dTotalIva.ToString()), ftFuente, 1);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", fn_FormatearMoneda(objOrdenVenta.dTotalRetencion.ToString()), ftFuente, 1);
        fn_AgregarInfoSectorEPdf(tblSectorE, fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()), ftFuente, 1, false);

        // Totales, anticipo y saldo neto
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", "TOTAL", ftFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorE, "$" + fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()), ftFuente, 1, false);

        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", "[-] ANTICIPOS", ftFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorE, "$" + fn_FormatearMoneda(objOrdenVenta.dAnticipos.ToString()), ftFuente, 1, false);

        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", "SALDO NETO", ftFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorE, "$" + fn_FormatearMoneda((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos).ToString()), ftFuente, 1, false);

        // Agregar seccion
        objDocumento.Add(tblSectorE);
        //////////////////////////////////

        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));

        // SECTOR F //////////////////////
        // Tabla de la seccion
        PdfPTable tblSectorF = new PdfPTable(2);
        tblSectorF.WidthPercentage = 95;
        // Celda izquierda
        PdfPCell objCelda = new PdfPCell();
        objCelda.Border = PdfPCell.NO_BORDER;
        objCelda.CellEvent = new TopButtomDoubleMargenCell();
        // Tabla interna
        PdfPTable tblSectorInterna = new PdfPTable(3);
        tblSectorInterna.WidthPercentage = 95;
        // Agregar información
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "VALOR EN ADUANAS", "$" + fn_FormatearMoneda(objOrdenVenta.sValorAduanas != null ? objOrdenVenta.sValorAduanas : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "GTOS COMPROBADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sGastos != null ? objOrdenVenta.sGastos : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "IMPUESTOS PAGADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sImpuestosPagados != null ? objOrdenVenta.sImpuestosPagados : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "IMPUESTOS AFIANZADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sImpuestosAfianzados != null ? objOrdenVenta.sImpuestosAfianzados : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "", "", ftFuenteGrande, true);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "S/TARIFA OFICIAL", "$" + fn_FormatearMoneda(((decimal.Parse(objOrdenVenta.sValorAduanas != null ? objOrdenVenta.sValorAduanas : "0") +
                                                                               decimal.Parse(objOrdenVenta.sGastos != null ? objOrdenVenta.sGastos : "0") +
                                                                               decimal.Parse(objOrdenVenta.sImpuestosPagados != null ? objOrdenVenta.sImpuestosPagados : "0") +
                                                                               decimal.Parse(objOrdenVenta.sImpuestosAfianzados != null ? objOrdenVenta.sImpuestosAfianzados : "0"))).ToString()), ftFuenteGrande, false);
        // Agregar tabla interna a celda izquierda
        objCelda.AddElement(tblSectorInterna);
        // Celda derecha
        PdfPCell objCeldaHelp = fn_ObtenerCell(new Phrase(""), 0, 1);
        // Agregar a la tabla
        tblSectorF.AddCell(objCelda);
        tblSectorF.AddCell(objCeldaHelp);
        // Agregar seecion
        objDocumento.Add(tblSectorF);

        // Agregar planta
        if (objOrdenVenta.sPlantaDestino != "NO APLICA")
            objDocumento.Add(new Phrase("        Planta:" + objOrdenVenta.sPlantaDestino, ftFuenteGrande));

        // Agregar espacio en blanco
        objDocumento.Add(new Phrase("\n"));

        // Agregar mensaje de pago
        objDocumento.Add(new Phrase("        **EL PAGO DE LA CONTRA PRESTACION SE HACE EN UNA SOLA EXHIBICION**", ftFuente));

        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));
        //////////////////////////////////

        // SECTOR G //////////////////////
        // Instancia clase moneda
        Moneda objMoneda = new Moneda();
        objDocumento.Add(new Paragraph(objMoneda.fn_ConvertirATexto((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos), objOrdenVenta.sMoneda, objOrdenVenta.sIdioma), ftFuenteGrande) { Alignment = Element.ALIGN_CENTER });
        objDocumento.Add(new Paragraph("COMPROBANTE EXPEDIDO DE CONFORMIDAD CON EL ART. 84 DE LA LISR Y DEMAS DISPOSICIONES FISCALES", ftFuente) { Alignment = Element.ALIGN_CENTER });
        //////////////////////////////////

        // Cerrar documento
        objDocumento.Close();
        objWriter.Close();
    }
    #endregion

    #region PDF TIPO I
    /// <summary>
    /// Metodo para generar pdf de orden de venta del tipo Impuestos
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    [Obsolete("Formato anterior.")]
    private void fn_GenerarPDFTipoI(OrdenVenta objOrdenVenta)
    {
        // Declarar el documento
        Document objDocumento = new Document(PageSize.LETTER);

        // Definir donde se va a guardar el pdf
        DateTime Hoy = DateTime.Now;
        objOrdenVenta.sNombreArchivo = "OrdenVentaImpuestos_" + objOrdenVenta.sFolioTransitorio.Replace('/', '_')
                                       + "_"
                                       + Hoy.Year
                                       + Hoy.Month
                                       + Hoy.Day
                                       + Hoy.Hour
                                       + Hoy.Minute
                                       + Hoy.Second
                                       + ".pdf";
        string sRuta = HttpContext.Current.Server.MapPath("../../Documentos/OrdenesVenta/" + objOrdenVenta.sNombreArchivo);
        PdfWriter objWriter = PdfWriter.GetInstance(objDocumento, new FileStream(sRuta, FileMode.Create));


        // Poner titulo y autor
        objDocumento.AddTitle("Orden de venta");
        objDocumento.AddCreator("NAD GLOBAL");

        // Se abre el archivo para modificarlo
        objDocumento.Open();

        // Agregar footer
        PdfFooter objFooter = new PdfFooter();
        objFooter.sNombreArchivo = sNombreArchivo;
        objWriter.PageEvent = objFooter;

        // Añadir table contenedora de los sectores A, B y C
        PdfPTable tblSectoresABC = new PdfPTable(2);
        tblSectoresABC.WidthPercentage = 100;

        // Se declara la fuente a usar
        BaseFont bfFuente = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, false);
        Font ftFuente = new Font(bfFuente, 7);
        Font ftFuenteGrande = new Font(bfFuente, 9);

        // SECTOR A //////////////////
        PdfPCell clSectorA = new PdfPCell();
        clSectorA.Border = PdfPCell.NO_BORDER;
        //Agregar informacion
        fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sNombreCliente, ftFuenteGrande);
        fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sRFC, ftFuenteGrande);
        fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sCalle + " "
                                          + objOrdenVenta.sNoExterior + " "
                                          + objOrdenVenta.sNoInterior + " "
                                          + objOrdenVenta.sColonia + " "
                                          + objOrdenVenta.sCiudad + ", "
                                          + objOrdenVenta.sPais + ", CP:"
                                          + objOrdenVenta.sCP, ftFuenteGrande);
        // Agregar sector
        tblSectoresABC.AddCell(clSectorA);
        ///////////////////////////////////

        // SECTOR B ///////////////////////
        PdfPCell clSectorB = new PdfPCell();
        clSectorB.Border = PdfPCell.NO_BORDER;
        // Tabla del sector B
        PdfPTable tblSectorB = new PdfPTable(3);
        // Agregar informacion
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "CUENTA DE GASTOS NO: ",
                                            objOrdenVenta.sCuentaGastos, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "N/REF: ",
                                            objOrdenVenta.sRefOperativa, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "FECHA: ",
                                            objOrdenVenta.sFecha, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "REGIMEN ADUANERO: ",
                                            objOrdenVenta.sTipoOperacion, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "REEXPEDIDA POR: ",
                                            objOrdenVenta.sAduana, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "TALON ADJUNTO: ",
                                            objOrdenVenta.sClaveAduana, ftFuenteGrande);
        // Agregar tabla a celda
        clSectorB.AddElement(tblSectorB);
        // Agregar sector
        tblSectoresABC.AddCell(clSectorB);
        //////////////////////////////////


        // SECTOR C //////////////////////
        PdfPCell clSectorC = new PdfPCell();
        clSectorC.Border = PdfPCell.NO_BORDER;
        // Agregar informacion
        fn_AgregarInfoSectorCPdf(clSectorC, "CONOCIMIENTO EMBARQUE: " + objOrdenVenta.sTipoOperacion, ftFuenteGrande);
        fn_AgregarInfoSectorCPdf(clSectorC, "FACTURA(S): " + objOrdenVenta.sFacturas, ftFuenteGrande);
        fn_AgregarInfoSectorCPdf(clSectorC, "OBSERVACIONES: " + objOrdenVenta.sObservaciones, ftFuenteGrande);
        if (objOrdenVenta.sPlantaDestino != "NO APLICA")
            fn_AgregarInfoSectorCPdf(clSectorC, "PLANTA: " + objOrdenVenta.sPlantaDestino, ftFuenteGrande);
        fn_AgregarInfoSectorCPdf(clSectorC, "PEDIMENTO: " + objOrdenVenta.sPedimento, ftFuenteGrande);
        // Agregar sector
        tblSectoresABC.AddCell(clSectorC);
        tblSectoresABC.AddCell(fn_ObtenerCell(new Phrase(""), Element.ALIGN_CENTER, 1));
        //////////////////////////////////

        // Agregar sectores A B y C
        objDocumento.Add(tblSectoresABC);
        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));

        // SECTOR D //////////////////////
        PdfPTable tblSectorD = new PdfPTable(5);
        tblSectorD.WidthPercentage = 100;
        // Agregar informacion
        // Encabezados
        fn_AgregarInfoSectorDPdf(tblSectorD, "MARCAS", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "BULTOS", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "CLASE", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "DESCRIPCION", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "PESO BRUTO", ftFuente);
        // Info
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sMarca, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sBulto, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sClase, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sDescripcion, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sPesoBruto, ftFuente);
        // Agregar seccion
        objDocumento.Add(tblSectorD);
        //////////////////////////////////

        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));

        // SECTOR E //////////////////////
        PdfPTable tblSectorE = new PdfPTable(6);
        tblSectorE.WidthPercentage = 100;
        // Encabezado
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Servicios", ftFuente, 2);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Importe", ftFuente, 1);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Iva", ftFuente, 1);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Retencion", ftFuente, 1);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Total", ftFuente, 1);
        // Informacion
        // Reinstanciar datatable
        objOrdenVenta.dtbSectorE = new DataTable();
        objOrdenVenta.dtbSectorE.Columns.AddRange(new DataColumn[]{
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn()
        });
        // Informacion
        objOrdenVenta.fn_ObtenerInformacionImpuestosPdf(objOrdenVenta);

        foreach (DataRow objRow in objOrdenVenta.dtbSectorE.Rows)
        {
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[0].ToString(), ftFuente, 2, false);
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[1].ToString(), ftFuente, 1, false);
            fn_AgregarInfoSectorECompPdf(tblSectorE, objRow[2].ToString(), objRow[3].ToString(), ftFuente, 1);
            fn_AgregarInfoSectorECompPdf(tblSectorE, objRow[4].ToString(), objRow[5].ToString(), ftFuente, 1);
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[6].ToString(), ftFuente, 1, false);
        }
        // Espacio en blanco
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);

        // Total gastos
        fn_AgregarInfoSectorEPdf(tblSectorE, "TOTAL GASTOS COMPROBADOS", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, fn_FormatearMoneda(objOrdenVenta.dTotalImporte.ToString()), ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", fn_FormatearMoneda(objOrdenVenta.dTotalIva.ToString()), ftFuente, 1);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", fn_FormatearMoneda(objOrdenVenta.dTotalRetencion.ToString()), ftFuente, 1);
        fn_AgregarInfoSectorEPdf(tblSectorE, fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()), ftFuente, 1, false);

        // Si esta timbrada
        if (objOrdenVenta.bTimbrada)
        {
            objOrdenVenta.dtbSectorE = new DataTable();
            objOrdenVenta.dtbSectorE.Columns.AddRange(new DataColumn[]{
                new DataColumn(),
                new DataColumn(),
                new DataColumn(),
                new DataColumn(),
                new DataColumn(),
                new DataColumn(),
                new DataColumn()
            });
            objOrdenVenta.fn_ObtenerInformacionTimbradoPdf(objOrdenVenta);

            foreach (DataRow objRow in objOrdenVenta.dtbSectorE.Rows)
            {
                fn_AgregarInfoSectorEPdf(tblSectorE, objRow[0].ToString(), ftFuente, 2, false);
                fn_AgregarInfoSectorEPdf(tblSectorE, objRow[1].ToString(), ftFuente, 1, false);
                fn_AgregarInfoSectorECompPdf(tblSectorE, objRow[2].ToString(), objRow[3].ToString(), ftFuente, 1);
                fn_AgregarInfoSectorECompPdf(tblSectorE, objRow[4].ToString(), objRow[5].ToString(), ftFuente, 1);
                fn_AgregarInfoSectorEPdf(tblSectorE, objRow[6].ToString(), ftFuente, 1, false);
            }
        }

        // Espacio para total
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);

        // Total
        fn_AgregarInfoSectorEPdf(tblSectorE, "SUBTOTAL", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, fn_FormatearMoneda(objOrdenVenta.dTotalImporte.ToString()), ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", fn_FormatearMoneda(objOrdenVenta.dTotalIva.ToString()), ftFuente, 1);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", fn_FormatearMoneda(objOrdenVenta.dTotalRetencion.ToString()), ftFuente, 1);
        fn_AgregarInfoSectorEPdf(tblSectorE, fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()), ftFuente, 1, false);

        // Totales, anticipo y saldo neto
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", "TOTAL", ftFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorE, "$" + fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()), ftFuente, 1, false);

        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", "[-] ANTICIPOS", ftFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorE, "$" + fn_FormatearMoneda(objOrdenVenta.dAnticipos.ToString()), ftFuente, 1, false);

        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", "SALDO NETO", ftFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorE, "$" + fn_FormatearMoneda((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos).ToString()), ftFuente, 1, false);

        // Agregar seccion
        objDocumento.Add(tblSectorE);
        //////////////////////////////////

        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));

        // SECTOR F //////////////////////
        // Tabla de la seccion
        PdfPTable tblSectorF = new PdfPTable(2);
        tblSectorF.WidthPercentage = 95;
        // Celda izquierda
        PdfPCell objCelda = new PdfPCell();
        objCelda.Border = PdfPCell.NO_BORDER;
        objCelda.CellEvent = new TopButtomDoubleMargenCell();
        // Tabla interna
        PdfPTable tblSectorInterna = new PdfPTable(3);
        tblSectorInterna.WidthPercentage = 95;
        // Agregar información
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "VALOR EN ADUANAS", "$" + fn_FormatearMoneda(objOrdenVenta.sValorAduanas != null ? objOrdenVenta.sValorAduanas : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "GTOS COMPROBADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sGastos != null ? objOrdenVenta.sGastos : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "IMPUESTOS PAGADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sImpuestosPagados != null ? objOrdenVenta.sImpuestosPagados : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "IMPUESTOS AFIANZADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sImpuestosAfianzados != null ? objOrdenVenta.sImpuestosAfianzados : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "", "", ftFuenteGrande, true);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "S/TARIFA OFICIAL", "$" + fn_FormatearMoneda(((decimal.Parse(objOrdenVenta.sValorAduanas != null ? objOrdenVenta.sValorAduanas : "0") +
                                                                               decimal.Parse(objOrdenVenta.sGastos != null ? objOrdenVenta.sGastos : "0") +
                                                                               decimal.Parse(objOrdenVenta.sImpuestosPagados != null ? objOrdenVenta.sImpuestosPagados : "0") +
                                                                               decimal.Parse(objOrdenVenta.sImpuestosAfianzados != null ? objOrdenVenta.sImpuestosAfianzados : "0"))).ToString()), ftFuenteGrande, false);
        // Agregar tabla interna a celda izquierda
        objCelda.AddElement(tblSectorInterna);
        // Celda derecha
        PdfPCell objCeldaHelp = fn_ObtenerCell(new Phrase(""), 0, 1);
        // Agregar a la tabla
        tblSectorF.AddCell(objCelda);
        tblSectorF.AddCell(objCeldaHelp);
        // Agregar seecion
        objDocumento.Add(tblSectorF);

        // Agregar planta
        if (objOrdenVenta.sPlantaDestino != "NO APLICA")
            objDocumento.Add(new Phrase("        Planta:" + objOrdenVenta.sPlantaDestino, ftFuenteGrande));

        // Agregar espacio en blanco
        objDocumento.Add(new Phrase("\n"));

        // Agregar mensaje de pago
        objDocumento.Add(new Phrase("        **EL PAGO DE LA CONTRA PRESTACION SE HACE EN UNA SOLA EXHIBICION**", ftFuente));

        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));
        //////////////////////////////////

        // SECTOR G //////////////////////
        // Instancia clase moneda
        Moneda objMoneda = new Moneda();
        objDocumento.Add(new Paragraph(objMoneda.fn_ConvertirATexto((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos), objOrdenVenta.sMoneda, objOrdenVenta.sIdioma), ftFuenteGrande) { Alignment = Element.ALIGN_CENTER });
        objDocumento.Add(new Paragraph("COMPROBANTE EXPEDIDO DE CONFORMIDAD CON EL ART. 84 DE LA LISR Y DEMAS DISPOSICIONES FISCALES", ftFuente) { Alignment = Element.ALIGN_CENTER });
        //////////////////////////////////

        // Cerrar documento
        objDocumento.Close();
        objWriter.Close();
    }
    #endregion

    #region PDF TIPO IH
    /// <summary>
    /// Metodo para generar pdf de orden de tipo de venta del tipo Impuestos/Honorarios
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    [Obsolete("Formato anterior.")]
    private void fn_GenerarPDFTipoIH(OrdenVenta objOrdenVenta)
    {
        // Declarar el documento
        Document objDocumento = new Document(PageSize.LETTER);

        // Definir donde se va a guardar el pdf
        DateTime Hoy = DateTime.Now;
        objOrdenVenta.sNombreArchivo = "OrdenVentaImpuestosHonorarios_" + objOrdenVenta.sFolioTransitorio.Replace('/', '_')
                                       + "_"
                                       + Hoy.Year
                                       + Hoy.Month
                                       + Hoy.Day
                                       + Hoy.Hour
                                       + Hoy.Minute
                                       + Hoy.Second
                                       + ".pdf";
        string sRuta = HttpContext.Current.Server.MapPath("../../Documentos/OrdenesVenta/" + objOrdenVenta.sNombreArchivo);
        PdfWriter objWriter = PdfWriter.GetInstance(objDocumento, new FileStream(sRuta, FileMode.Create));

        // Poner titulo y autor
        objDocumento.AddTitle("Orden de venta");
        objDocumento.AddCreator("NAD GLOBAL");

        // Se abre el archivo para modificarlo
        objDocumento.Open();

        // Agregar footer
        PdfFooter objFooter = new PdfFooter();
        objFooter.sNombreArchivo = sNombreArchivo;
        objWriter.PageEvent = objFooter;

        // Añadir table contenedora de los sectores A, B y C
        PdfPTable tblSectoresABC = new PdfPTable(2);
        tblSectoresABC.WidthPercentage = 100;

        // Se declara la fuente a usar
        BaseFont bfFuente = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, false);
        Font ftFuente = new Font(bfFuente, 7);
        Font ftFuenteGrande = new Font(bfFuente, 9);

        // SECTOR A //////////////////
        PdfPCell clSectorA = new PdfPCell();
        clSectorA.Border = PdfPCell.NO_BORDER;
        //Agregar informacion
        fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sNombreCliente, ftFuenteGrande);
        fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sRFC, ftFuenteGrande);
        fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sCalle + " "
                                          + objOrdenVenta.sNoExterior + " "
                                          + objOrdenVenta.sNoInterior + " "
                                          + objOrdenVenta.sColonia + " "
                                          + objOrdenVenta.sCiudad + ", "
                                          + objOrdenVenta.sPais + ", CP:"
                                          + objOrdenVenta.sCP, ftFuenteGrande);
        // Agregar sector
        tblSectoresABC.AddCell(clSectorA);
        ///////////////////////////////////

        // SECTOR B ///////////////////////
        PdfPCell clSectorB = new PdfPCell();
        clSectorB.Border = PdfPCell.NO_BORDER;
        // Tabla del sector B
        PdfPTable tblSectorB = new PdfPTable(3);
        // Agregar informacion
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "CUENTA DE GASTOS NO: ",
                                            objOrdenVenta.sCuentaGastos + '/' + objOrdenVenta.sTipoOrden, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "N/REF: ",
                                            objOrdenVenta.sRefOperativa, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "FECHA: ",
                                            objOrdenVenta.sFecha, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "REGIMEN ADUANERO: ",
                                            objOrdenVenta.sTipoOperacion, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "REEXPEDIDA POR: ",
                                            objOrdenVenta.sAduana, ftFuenteGrande);
        fn_AgregarInfoSectorBPdf(tblSectorB,
                                            "TALON ADJUNTO: ",
                                            objOrdenVenta.sClaveAduana, ftFuenteGrande);
        // Agregar tabla a celda
        clSectorB.AddElement(tblSectorB);
        // Agregar sector
        tblSectoresABC.AddCell(clSectorB);
        //////////////////////////////////


        // SECTOR C //////////////////////
        PdfPCell clSectorC = new PdfPCell();
        clSectorC.Border = PdfPCell.NO_BORDER;
        // Agregar informacion
        fn_AgregarInfoSectorCPdf(clSectorC, "CONOCIMIENTO EMBARQUE: " + objOrdenVenta.sTipoOperacion, ftFuenteGrande);
        fn_AgregarInfoSectorCPdf(clSectorC, "FACTURA(S): " + objOrdenVenta.sFacturas, ftFuenteGrande);
        fn_AgregarInfoSectorCPdf(clSectorC, "OBSERVACIONES: " + objOrdenVenta.sObservaciones, ftFuenteGrande);
        if (objOrdenVenta.sPlantaDestino != "NO APLICA")
            fn_AgregarInfoSectorCPdf(clSectorC, "PLANTA: " + objOrdenVenta.sPlantaDestino, ftFuenteGrande);
        fn_AgregarInfoSectorCPdf(clSectorC, "PEDIMENTO: " + objOrdenVenta.sPedimento, ftFuenteGrande);
        // Agregar sector
        tblSectoresABC.AddCell(clSectorC);
        tblSectoresABC.AddCell(fn_ObtenerCell(new Phrase(""), Element.ALIGN_CENTER, 1));
        //////////////////////////////////

        // Agregar sectores A B y C
        objDocumento.Add(tblSectoresABC);
        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));

        // SECTOR D //////////////////////
        PdfPTable tblSectorD = new PdfPTable(5);
        tblSectorD.WidthPercentage = 100;
        // Agregar informacion
        // Encabezados
        fn_AgregarInfoSectorDPdf(tblSectorD, "MARCAS", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "BULTOS", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "CLASE", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "DESCRIPCION", ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, "PESO BRUTO", ftFuente);
        // Info
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sMarca, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sBulto, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sClase, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sDescripcion, ftFuente);
        fn_AgregarInfoSectorDPdf(tblSectorD, objOrdenVenta.sPesoBruto, ftFuente);
        // Agregar seccion
        objDocumento.Add(tblSectorD);
        //////////////////////////////////

        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));

        // SECTOR E //////////////////////
        PdfPTable tblSectorE = new PdfPTable(6);
        tblSectorE.WidthPercentage = 100;
        // Encabezado
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Servicios", ftFuente, 2);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Importe", ftFuente, 1);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Iva", ftFuente, 1);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Retencion", ftFuente, 1);
        fn_AgregarEncabezadoSectorEPdf(tblSectorE, "Total", ftFuente, 1);
        // Reinstanciar datatable
        objOrdenVenta.dtbSectorE = new DataTable();
        objOrdenVenta.dtbSectorE.Columns.AddRange(new DataColumn[]{
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn()
        });
        // Informacion
        objOrdenVenta.fn_ObtenerInformacionImpuestosPdf(objOrdenVenta);

        foreach (DataRow objRow in objOrdenVenta.dtbSectorE.Rows)
        {
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[0].ToString(), ftFuente, 2, false);
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[1].ToString(), ftFuente, 1, false);
            fn_AgregarInfoSectorECompPdf(tblSectorE, objRow[2].ToString(), objRow[3].ToString(), ftFuente, 1);
            fn_AgregarInfoSectorECompPdf(tblSectorE, objRow[4].ToString(), objRow[5].ToString(), ftFuente, 1);
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[6].ToString(), ftFuente, 1, false);
        }
        // Espacio en blanco
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        // Total gastos
        fn_AgregarInfoSectorEPdf(tblSectorE, "TOTAL GASTOS COMPROBADOS", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, fn_FormatearMoneda(objOrdenVenta.dTotalImporte.ToString()), ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", fn_FormatearMoneda(objOrdenVenta.dTotalIva.ToString()), ftFuente, 1);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", fn_FormatearMoneda(objOrdenVenta.dTotalRetencion.ToString()), ftFuente, 1);
        fn_AgregarInfoSectorEPdf(tblSectorE, fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()), ftFuente, 1, false);
        // Servicios
        objOrdenVenta.dtbSectorE = new DataTable();
        objOrdenVenta.dtbSectorE.Columns.AddRange(new DataColumn[]{
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn()
        });
        objOrdenVenta.fn_ObtenerInformacionHonorariosPdf(objOrdenVenta);

        foreach (DataRow objRow in objOrdenVenta.dtbSectorE.Rows)
        {
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[0].ToString(), ftFuente, 2, false);
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[1].ToString(), ftFuente, 1, false);
            fn_AgregarInfoSectorECompPdf(tblSectorE, objRow[2].ToString(), objRow[3].ToString(), ftFuente, 1);
            fn_AgregarInfoSectorECompPdf(tblSectorE, objRow[4].ToString(), objRow[5].ToString(), ftFuente, 1);
            fn_AgregarInfoSectorEPdf(tblSectorE, objRow[6].ToString(), ftFuente, 1, false);
        }

        // Espacio para total
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);
        fn_AgregarInfoSectorEPdf(tblSectorE, " ", ftFuente, 1, true);

        // Total
        fn_AgregarInfoSectorEPdf(tblSectorE, "SUBTOTAL", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, fn_FormatearMoneda(objOrdenVenta.dTotalImporte.ToString()), ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", fn_FormatearMoneda(objOrdenVenta.dTotalIva.ToString()), ftFuente, 1);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", fn_FormatearMoneda(objOrdenVenta.dTotalRetencion.ToString()), ftFuente, 1);
        fn_AgregarInfoSectorEPdf(tblSectorE, fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()), ftFuente, 1, false);

        // Totales, anticipo y saldo neto
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", "TOTAL", ftFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorE, "$" + fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()), ftFuente, 1, false);

        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", "[-] ANTICIPOS", ftFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorE, "$" + fn_FormatearMoneda(objOrdenVenta.dAnticipos.ToString()), ftFuente, 1, false);

        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE, "", ftFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE, "", "SALDO NETO", ftFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorE, "$" + fn_FormatearMoneda((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos).ToString()), ftFuente, 1, false);

        // Agregar seccion
        objDocumento.Add(tblSectorE);
        //////////////////////////////////

        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));

        // SECTOR F //////////////////////
        // Tabla de la seccion
        PdfPTable tblSectorF = new PdfPTable(2);
        tblSectorF.WidthPercentage = 95;
        // Celda izquierda
        PdfPCell objCelda = new PdfPCell();
        objCelda.Border = PdfPCell.NO_BORDER;
        objCelda.CellEvent = new TopButtomDoubleMargenCell();
        // Tabla interna
        PdfPTable tblSectorInterna = new PdfPTable(3);
        tblSectorInterna.WidthPercentage = 95;
        // Agregar información
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "VALOR EN ADUANAS", "$" + fn_FormatearMoneda(objOrdenVenta.sValorAduanas != null ? objOrdenVenta.sValorAduanas : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "GTOS COMPROBADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sGastos != null ? objOrdenVenta.sGastos : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "IMPUESTOS PAGADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sImpuestosPagados != null ? objOrdenVenta.sImpuestosPagados : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "IMPUESTOS AFIANZADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sImpuestosAfianzados != null ? objOrdenVenta.sImpuestosAfianzados : "0"), ftFuenteGrande, false);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "", "", ftFuenteGrande, true);
        fn_AgregarInfoSectorFPdf(tblSectorInterna, "S/TARIFA OFICIAL", "$" + fn_FormatearMoneda(((decimal.Parse(objOrdenVenta.sValorAduanas != null ? objOrdenVenta.sValorAduanas : "0") +
                                                                               decimal.Parse(objOrdenVenta.sGastos != null ? objOrdenVenta.sGastos : "0") +
                                                                               decimal.Parse(objOrdenVenta.sImpuestosPagados != null ? objOrdenVenta.sImpuestosPagados : "0") +
                                                                               decimal.Parse(objOrdenVenta.sImpuestosAfianzados != null ? objOrdenVenta.sImpuestosAfianzados : "0"))).ToString()), ftFuenteGrande, false);
        // Agregar tabla interna a celda izquierda
        objCelda.AddElement(tblSectorInterna);
        // Celda derecha
        PdfPCell objCeldaHelp = fn_ObtenerCell(new Phrase(""), 0, 1);
        // Agregar a la tabla
        tblSectorF.AddCell(objCelda);
        tblSectorF.AddCell(objCeldaHelp);
        // Agregar seecion
        objDocumento.Add(tblSectorF);

        // Agregar planta
        if (objOrdenVenta.sPlantaDestino != "NO APLICA")
            objDocumento.Add(new Phrase("        Planta:" + objOrdenVenta.sPlantaDestino, ftFuenteGrande));

        // Agregar espacio en blanco
        objDocumento.Add(new Phrase("\n"));

        // Agregar mensaje de pago
        objDocumento.Add(new Phrase("        **EL PAGO DE LA CONTRA PRESTACION SE HACE EN UNA SOLA EXHIBICION**", ftFuente));

        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));
        //////////////////////////////////

        // SECTOR G //////////////////////
        // Instancia clase moneda
        Moneda objMoneda = new Moneda();
        objDocumento.Add(new Paragraph(objMoneda.fn_ConvertirATexto((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos), objOrdenVenta.sMoneda, objOrdenVenta.sIdioma), ftFuenteGrande) { Alignment = Element.ALIGN_CENTER });
        objDocumento.Add(new Paragraph("COMPROBANTE EXPEDIDO DE CONFORMIDAD CON EL ART. 84 DE LA LISR Y DEMAS DISPOSICIONES FISCALES", ftFuente) { Alignment = Element.ALIGN_CENTER });
        //////////////////////////////////

        // Cerrar documento
        objDocumento.Close();
        objWriter.Close();
    }
    #endregion
    #endregion

    #region NUEVO FORMATO PDF
    #region GENERAR PDF ORDEN VENTA
    /// <summary>
    /// Metodo para generar un pdf de orden de venta con la previa asignación de los tipos para incluir gastos, impuestos y /o honorarios según sea el caso.
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_GenerarPDFOrdenVenta(OrdenVenta objOrdenVenta, bool bFacturar)
    {
        // Declarar el documento.
        Document objDocumento = new Document(PageSize.LETTER);
        objDocumento.SetMargins(objDocumento.LeftMargin, objDocumento.RightMargin, objDocumento.TopMargin + 100, objDocumento.BottomMargin);
        // Definir donde se va a guardar el pdf.
        objOrdenVenta.sNombreArchivo = objOrdenVenta.sCuentaGastos.Replace('/', '_') + ".pdf";
        string sRuta = "";
        if (objOrdenVenta.bRutaWS == true)
        {
            sRuta = HttpContext.Current.Server.MapPath("../Documentos/OrdenesVenta/" + objOrdenVenta.sFolioOrdenVenta + "/");
        }
        else
        {
            sRuta = HttpContext.Current.Server.MapPath("../../Documentos/OrdenesVenta/" + objOrdenVenta.sFolioOrdenVenta + "/");
        }

        if (!Directory.Exists(sRuta))
        {
            Directory.CreateDirectory(sRuta);
        }

        sRuta += objOrdenVenta.sNombreArchivo;
        objOrdenVenta.sNombreArchivo = objOrdenVenta.sFolioOrdenVenta + "/" + objOrdenVenta.sCuentaGastos.Replace('/', '_') + ".pdf";
        objOrdenVenta.sRuta = sRuta;
        PdfWriter objWriter = PdfWriter.GetInstance(objDocumento, new FileStream(sRuta, FileMode.Create));

        // Poner titulo y autor.
        objDocumento.AddTitle("Orden de venta");
        objDocumento.AddCreator("NAD GLOBAL");

        // Agregar plantilla encabezado y pie de página..
        PdfPlantilla objFooter = new PdfPlantilla();
        objFooter.oOrdenVenta = objOrdenVenta;
        objFooter.bFacturar = bFacturar;
        objWriter.PageEvent = objFooter;

        // Se abre el archivo para modificarlo.
        objDocumento.Open();

        // Añadir tabla contenedor de los sectores A, B y C.
        PdfPTable tblSectoresAB = new PdfPTable(2);
        tblSectoresAB.WidthPercentage = 100;
        float[] aAnchosColumnaSectorAB = new float[2];
        aAnchosColumnaSectorAB[0] = 57;
        aAnchosColumnaSectorAB[1] = 43;
        tblSectoresAB.SetWidths(aAnchosColumnaSectorAB);

        PdfPTable tblSectorC = new PdfPTable(1);
        tblSectorC.WidthPercentage = 100;
        float[] aAnchosColumnaSectorC = new float[1];
        aAnchosColumnaSectorC[0] = 100;
        tblSectorC.SetWidths(aAnchosColumnaSectorC);

        // Se declara la fuente a usar.
        BaseFont oBFFuente = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
        BaseFont oBFFuenteBold = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false);
        Font oFuenteChica = new Font(oBFFuente, 7);
        Font oFuente = new Font(oBFFuente, 7);
        Font oFuenteGrande = new Font(oBFFuente, 8);
        Font oFuenteChicaBold = new Font(oBFFuenteBold, 7);
        Font oFuenteBold = new Font(oBFFuenteBold, 8);
        Font oFuenteGrandeBold = new Font(oBFFuenteBold, 8);

        // SECTOR A.
        PdfPCell clSectorA = new PdfPCell();
        clSectorA.Border = PdfPCell.NO_BORDER;
        // Datos de cliente o cliente secundario del folio transitorio de la orden de venta.

        objOrdenVenta.sNombreCliente = String.IsNullOrEmpty(objOrdenVenta.sNombreCliente) ? "" : objOrdenVenta.sNombreCliente.ToUpper();
        objOrdenVenta.sRFC = String.IsNullOrEmpty(objOrdenVenta.sRFC) ? "" : objOrdenVenta.sRFC.ToUpper();
        objOrdenVenta.sCalle = String.IsNullOrEmpty(objOrdenVenta.sCalle) ? "" : objOrdenVenta.sCalle.ToUpper();
        objOrdenVenta.sNoExterior = String.IsNullOrEmpty(objOrdenVenta.sNoExterior) ? "" : objOrdenVenta.sNoExterior.ToUpper();
        objOrdenVenta.sNoInterior = String.IsNullOrEmpty(objOrdenVenta.sNoInterior) ? "" : objOrdenVenta.sNoInterior.ToUpper();
        objOrdenVenta.sColonia = String.IsNullOrEmpty(objOrdenVenta.sColonia) ? "" : objOrdenVenta.sColonia.ToUpper();
        objOrdenVenta.sCiudad = String.IsNullOrEmpty(objOrdenVenta.sCiudad) ? "" : objOrdenVenta.sCiudad.ToUpper();
        objOrdenVenta.sMunicipio = String.IsNullOrEmpty(objOrdenVenta.sMunicipio) ? "" : objOrdenVenta.sMunicipio.ToUpper();
        objOrdenVenta.sEstado = String.IsNullOrEmpty(objOrdenVenta.sEstado) ? "" : objOrdenVenta.sEstado.ToUpper();
        objOrdenVenta.sPais = String.IsNullOrEmpty(objOrdenVenta.sPais) ? "" : objOrdenVenta.sPais.ToUpper();
        objOrdenVenta.sCP = String.IsNullOrEmpty(objOrdenVenta.sCP) ? "" : objOrdenVenta.sCP.ToUpper();
        objOrdenVenta.sUsoCFDI = String.IsNullOrEmpty(objOrdenVenta.sUsoCFDI) ? "" : objOrdenVenta.sUsoCFDI.ToUpper();
        objOrdenVenta.sRecibidaPor = String.IsNullOrEmpty(objOrdenVenta.sRecibidaPor) ? "" : objOrdenVenta.sRecibidaPor.ToUpper();

        fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sNombreCliente, oFuenteGrande);
        fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sRFC, oFuenteGrande);
        fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sCalle + " "
                                          + objOrdenVenta.sNoExterior + " "
                                          + objOrdenVenta.sNoInterior + " "
                                          + objOrdenVenta.sColonia + " "
                                          + objOrdenVenta.sCiudad + ", "
                                          + objOrdenVenta.sMunicipio + ", "
                                          + objOrdenVenta.sEstado + ", "
                                          + objOrdenVenta.sPais + ", CP:"
                                          + objOrdenVenta.sCP, oFuenteGrande);
        fn_AgregarInfoSectorAPdf(clSectorA, "UsoCFDI: " + objOrdenVenta.sUsoCFDI + "    RECIBIDA POR: " + objOrdenVenta.sRecibidaPor, oFuenteGrande);
        fn_AgregarInfoSectorAPdf(clSectorA, "", oFuenteGrande);

        fn_AgregarInfoSectorAPdf(clSectorA, "Conocimiento de Embarque / Guía Master:" + objOrdenVenta.sEmbarqueMaster, oFuenteGrande);
        fn_AgregarInfoSectorAPdf(clSectorA, "No Guía/ Orden de Embarque/ Guía Master:" + objOrdenVenta.sEmbarqueHouse, oFuenteGrande);

        // Agregar sector A.
        tblSectoresAB.AddCell(clSectorA);

        // SECTOR B.
        PdfPCell clSectorB = new PdfPCell();
        clSectorB.Border = PdfPCell.NO_BORDER;
        // Tabla del sector B.
        PdfPTable tblSectorB = new PdfPTable(2);
        // Agregar información.
        fn_AgregarInfoSectorBPdf2(tblSectorB, "CLAVE CLIENTE: ", objOrdenVenta.sClaveCliente, oFuenteGrande);
        fn_AgregarInfoSectorBPdf2(tblSectorB, "CUENTA DE GASTOS NO: ", objOrdenVenta.sCuentaGastos, oFuenteGrande);
        fn_AgregarInfoSectorBPdf2(tblSectorB, "N/REF: ", objOrdenVenta.sFolioOrdenVenta, oFuenteGrande); // REF ADMINISTRATIVA.
        fn_AgregarInfoSectorBPdf2(tblSectorB, "FECHA: ", objOrdenVenta.sFecha, oFuenteGrande);
        fn_AgregarInfoSectorBPdf2(tblSectorB, "REF OPERATIVA: ", objOrdenVenta.sRefOperativa, oFuenteGrande);
        fn_AgregarInfoSectorBPdf2(tblSectorB, "REGIMEN ADUANERO: ", objOrdenVenta.sTipoOperacion, oFuenteGrande);
        fn_AgregarInfoSectorBPdf2(tblSectorB, "TALON ADJUNTO: ", objOrdenVenta.sClaveAduana, oFuenteGrande);
        fn_AgregarInfoSectorBPdf2(tblSectorB, "REEXPEDIDA POR: ", objOrdenVenta.sAduana, oFuenteGrande);

        // Agregar tabla a celda.
        clSectorB.AddElement(tblSectorB);
        // Agregar sector B.
        tblSectoresAB.AddCell(clSectorB);
        tblSectoresAB.AddCell(fn_ObtenerCell(new Phrase(""), Element.ALIGN_CENTER, 1));
        // Agregar sectores A y B.
        objDocumento.Add(tblSectoresAB);

        // Agregar sector C.
        // SECTOR C.
        PdfPCell clSectorC = new PdfPCell();
        clSectorC.Border = PdfPCell.NO_BORDER;
        // Agregar información.
        fn_AgregarInfoSectorCPdf(clSectorC, "FACTURA(S): " + objOrdenVenta.sFacturas, oFuenteGrande);
        fn_AgregarInfoSectorCPdf(clSectorC, "OBSERVACIONES: ", oFuenteGrande);
        fn_AgregarInfoSectorCPdf(clSectorC, objOrdenVenta.sObservaciones, oFuenteGrande);

        if (objOrdenVenta.sPlantaDestino != "NO APLICA")
            fn_AgregarInfoSectorCPdf(clSectorC, "PLANTA: " + objOrdenVenta.sPlantaDestino, oFuenteGrande);
        if (!objOrdenVenta.sObservaciones.Contains(objOrdenVenta.sPedimento))
            fn_AgregarInfoSectorCPdf(clSectorC, "PEDIMENTO: " + objOrdenVenta.sPedimento, oFuenteGrande);
        // Agregar sector C.
        tblSectorC.AddCell(clSectorC);
        tblSectorC.AddCell(fn_ObtenerCell(new Phrase(""), Element.ALIGN_CENTER, 1));

        // Agregar sectores A, B y C.
        objDocumento.Add(tblSectorC);

        // Agregar espacio en blanco.
        objDocumento.Add(new Paragraph("  "));

        // SECTOR D.
        PdfPTable tblSectorD = new PdfPTable(5);
        float[] aAnchoColumnasSectorD = new float[5];
        aAnchoColumnasSectorD[0] = 2;
        aAnchoColumnasSectorD[1] = 1;
        aAnchoColumnasSectorD[2] = 1;
        aAnchoColumnasSectorD[3] = 3;
        aAnchoColumnasSectorD[4] = 1;
        tblSectorD.SetWidths(aAnchoColumnasSectorD);
        tblSectorD.WidthPercentage = 100;
        // Agregar información.
        // Encabezados.
        fn_AgregarInfoAlineacion(tblSectorD, "MARCAS", oFuente, Element.ALIGN_LEFT);
        fn_AgregarInfoAlineacion(tblSectorD, "BULTOS", oFuente, Element.ALIGN_LEFT);
        fn_AgregarInfoAlineacion(tblSectorD, "CLASE", oFuente, Element.ALIGN_LEFT);
        fn_AgregarInfoAlineacion(tblSectorD, "DESCRIPCION", oFuente, Element.ALIGN_LEFT);
        fn_AgregarInfoAlineacion(tblSectorD, "PESO BRUTO", oFuente, Element.ALIGN_LEFT);
        // Información.
        objOrdenVenta.sUMPesoBruto = "KGS.";
        fn_AgregarInfoAlineacion(tblSectorD, objOrdenVenta.sMarca, oFuente, Element.ALIGN_LEFT);
        fn_AgregarInfoAlineacion(tblSectorD, objOrdenVenta.sBulto, oFuente, Element.ALIGN_LEFT);
        fn_AgregarInfoAlineacion(tblSectorD, objOrdenVenta.sClase, oFuente, Element.ALIGN_LEFT);
        fn_AgregarInfoAlineacion(tblSectorD, objOrdenVenta.sDescripcion, oFuente, Element.ALIGN_LEFT);
        fn_AgregarInfoAlineacion(tblSectorD, objOrdenVenta.sPesoBruto + " " + objOrdenVenta.sUMPesoBruto, oFuente, Element.ALIGN_LEFT);
        // Agregar seccion D.
        objDocumento.Add(tblSectorD);

        // Agregar espacio en blanco.
        objDocumento.Add(new Paragraph("  "));

        // SECTOR E.

        // Definir Lineas de Totales - Formato.
        PdfPTable tblLineas = new PdfPTable(10);
        // Define anchos de columnas.
        float[] aAnchosColumnaLinea = new float[10];
        aAnchosColumnaLinea[0] = 70;
        aAnchosColumnaLinea[1] = 50;
        aAnchosColumnaLinea[2] = 150;
        aAnchosColumnaLinea[3] = 100;
        aAnchosColumnaLinea[4] = 100;
        aAnchosColumnaLinea[5] = 15;
        aAnchosColumnaLinea[6] = 110;
        aAnchosColumnaLinea[7] = 15;
        aAnchosColumnaLinea[8] = 110;
        aAnchosColumnaLinea[9] = 100;
        tblLineas.SetWidths(aAnchosColumnaLinea);
        tblLineas.WidthPercentage = 100;

        fn_AgregarEncabezadoSectorEPdf(tblLineas, " ", oFuente, 1, false);
        fn_AgregarEncabezadoSectorEPdf(tblLineas, "", oFuente, 1, false);
        fn_AgregarEncabezadoSectorEPdf(tblLineas, "", oFuente, 2, false);
        fn_AgregarEncabezadoSectorEPdf(tblLineas, "", oFuente, 1);
        fn_AgregarEncabezadoSectorEPdf(tblLineas, "", oFuente, 1, false);
        fn_AgregarEncabezadoSectorEPdf(tblLineas, "", oFuente, 1);
        fn_AgregarEncabezadoSectorEPdf(tblLineas, "", oFuente, 1, false);
        fn_AgregarEncabezadoSectorEPdf(tblLineas, "", oFuente, 1);
        fn_AgregarEncabezadoSectorEPdf(tblLineas, "", oFuente, 1);

        // Define anchos de columnas.
        float[] aAnchosColumna = new float[8];
        aAnchosColumna[0] = 70;
        aAnchosColumna[1] = 50;
        aAnchosColumna[2] = 150;
        aAnchosColumna[3] = 100;
        aAnchosColumna[4] = 100;
        aAnchosColumna[5] = 125;
        aAnchosColumna[6] = 125;
        aAnchosColumna[7] = 100;

        float[] aAnchosColumnaGeneral = new float[9];
        aAnchosColumnaGeneral[0] = 70;
        aAnchosColumnaGeneral[1] = 50;
        aAnchosColumnaGeneral[2] = 250;
        aAnchosColumnaGeneral[3] = 100;
        aAnchosColumnaGeneral[4] = 40;
        aAnchosColumnaGeneral[5] = 85;
        aAnchosColumnaGeneral[6] = 40;
        aAnchosColumnaGeneral[7] = 85;
        aAnchosColumnaGeneral[8] = 100;

        // Tabla para añadir Sector E.
        PdfPTable tblSectorE = new PdfPTable(9);
        tblSectorE.SetWidths(aAnchosColumnaGeneral);
        tblSectorE.WidthPercentage = 100;

        // Encabezado del Sector E.
        PdfPTable tblEncabezadoSectorE = new PdfPTable(8);
        tblEncabezadoSectorE.SetWidths(aAnchosColumna);
        tblEncabezadoSectorE.WidthPercentage = 100;
        fn_AgregarEncabezadoSectorEPdf(tblEncabezadoSectorE, "CANTIDAD", oFuenteBold, 1, false, Element.ALIGN_LEFT, true);
        fn_AgregarEncabezadoSectorEPdf(tblEncabezadoSectorE, "U.M.", oFuenteBold, 1, false);
        fn_AgregarEncabezadoSectorEPdf(tblEncabezadoSectorE, "SERVICIOS", oFuenteBold, 2, false);
        fn_AgregarEncabezadoSectorEPdf(tblEncabezadoSectorE, "IMPORTE", oFuenteBold, 1, false);
        fn_AgregarEncabezadoSectorEPdf(tblEncabezadoSectorE, "IVA", oFuenteBold, 1, false);
        fn_AgregarEncabezadoSectorEPdf(tblEncabezadoSectorE, "RETENCION", oFuenteBold, 1, false);
        fn_AgregarEncabezadoSectorEPdf(tblEncabezadoSectorE, "TOTAL", oFuenteBold, 1, false);

        // Agregar encabezado y lineas como sepeador.
        objDocumento.Add(tblEncabezadoSectorE);
        objDocumento.Add(tblLineas);

        // Agregar el detalle.
        if (bAplicaGastos || bAplicaImpuestos)
        {
            objOrdenVenta.dtbSectorE = new DataTable();
            objOrdenVenta.dtbSectorE.Columns.AddRange(new DataColumn[]{
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn()
            });

            if (bAplicaGastos)
            {
                objOrdenVenta.fn_ObtenerInformacionGastosPdf(objOrdenVenta);
            }

            if (bAplicaImpuestos)
            {
                objOrdenVenta.fn_ObtenerInformacionImpuestosPdf(objOrdenVenta);
            }

            foreach (DataRow objRow in objOrdenVenta.dtbSectorE.Rows)
            {
                fn_AgregarInfoSectorEPdf(tblSectorE, "", oFuente, 1, false, 0, true, 1);
                fn_AgregarInfoSectorEPdf(tblSectorE, "", oFuente, 1, false, 0, true, 1);
                fn_AgregarInfoSectorEPdf(tblSectorE, objRow[0].ToString(), oFuente, 1, false, Element.ALIGN_LEFT, true, 1);
                fn_AgregarInfoSectorEPdf(tblSectorE, objRow[1].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
                decimal dPorcentajeIVA = 0;
                decimal dPorcentajeRetencion = 0;
                dPorcentajeIVA = decimal.Round(decimal.Parse(objRow[2].ToString().Replace("%", "")), 0);
                dPorcentajeRetencion = decimal.Round(decimal.Parse(objRow[4].ToString().Replace("%", "")), 0);
                fn_AgregarInfoSectorEPdf(tblSectorE, " " + dPorcentajeIVA.ToString() + " %", oFuente, 1, false, Element.ALIGN_CENTER, true, 1);
                fn_AgregarInfoSectorEPdf(tblSectorE, objRow[3].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
                fn_AgregarInfoSectorEPdf(tblSectorE, " " + dPorcentajeRetencion.ToString() + " %", oFuente, 1, false, Element.ALIGN_CENTER, true, 1);
                fn_AgregarInfoSectorEPdf(tblSectorE, objRow[5].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
                fn_AgregarInfoSectorEPdf(tblSectorE, objRow[6].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
            }
        }
        // Tabla para Sector E parte 2.
        PdfPTable tblSectorE2 = new PdfPTable(9);
        tblSectorE2.SetWidths(aAnchosColumnaGeneral);
        tblSectorE2.WidthPercentage = 100;
        // Total gastos
        fn_AgregarInfoSectorEPdf(tblSectorE2, "", oFuente, 1, false);
        fn_AgregarInfoSectorEPdf(tblSectorE2, "", oFuente, 1, false);
        fn_AgregarInfoSectorEPdf(tblSectorE2, "TOTAL GASTOS COMPROBADOS", oFuente, 1, false);
        fn_AgregarInfoSectorEPdf(tblSectorE2, fn_FormatearMoneda(objOrdenVenta.dTotalImporte.ToString()), oFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE2, "", fn_FormatearMoneda(objOrdenVenta.dTotalIva.ToString()), oFuente, 2);
        fn_AgregarInfoSectorECompPdf(tblSectorE2, "", fn_FormatearMoneda(objOrdenVenta.dTotalRetencion.ToString()), oFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorE2, fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()), oFuente, 1, false);
        //  Asignar el total de gastos comprobados para reportar totales en Sector F.
        //objOrdenVenta.sGastos = objOrdenVenta.dtotalFinal.ToString();
        // Poner valor a gastos
        fn_ObtenerGastosComprobados(objOrdenVenta);

        if (bAplicaTimbrado)
        {
            // Si esta timbrada.
            if (objOrdenVenta.bTimbrada)
            {
                objOrdenVenta.dtbSectorE = new DataTable();
                objOrdenVenta.dtbSectorE.Columns.AddRange(new DataColumn[]{
                new DataColumn(),
                new DataColumn(),
                new DataColumn(),
                new DataColumn(),
                new DataColumn(),
                new DataColumn(),
                new DataColumn()
            });
                objOrdenVenta.fn_ObtenerInformacionTimbradoPdf(objOrdenVenta);

                foreach (DataRow objRow in objOrdenVenta.dtbSectorE.Rows)
                {
                    fn_AgregarInfoSectorEPdf(tblSectorE, "", oFuente, 1, false, 0, true, 1);
                    fn_AgregarInfoSectorEPdf(tblSectorE, "", oFuente, 1, false, 0, true, 1);
                    fn_AgregarInfoSectorEPdf(tblSectorE, objRow[0].ToString(), oFuente, 1, false, Element.ALIGN_LEFT, true, 1);
                    fn_AgregarInfoSectorEPdf(tblSectorE, objRow[1].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
                    decimal dPorcentajeIVA = 0;
                    decimal dPorcentajeRetencion = 0;
                    dPorcentajeIVA = decimal.Round(decimal.Parse(objRow[2].ToString().Replace("%", "")), 0);
                    dPorcentajeRetencion = decimal.Round(decimal.Parse(objRow[4].ToString().Replace("%", "")), 0);
                    fn_AgregarInfoSectorEPdf(tblSectorE, " " + dPorcentajeIVA.ToString() + " %", oFuente, 1, false, Element.ALIGN_CENTER, true, 1);
                    fn_AgregarInfoSectorEPdf(tblSectorE, objRow[3].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
                    fn_AgregarInfoSectorEPdf(tblSectorE, " " + dPorcentajeRetencion.ToString() + " %", oFuente, 1, false, Element.ALIGN_CENTER, true, 1);
                    fn_AgregarInfoSectorEPdf(tblSectorE, objRow[5].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
                    fn_AgregarInfoSectorEPdf(tblSectorE, objRow[6].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
                }
            }
        }

        if (bAplicaHonorarios)
        {

            // Servicios.
            objOrdenVenta.dtbSectorE = new DataTable();
            objOrdenVenta.dtbSectorE.Columns.AddRange(new DataColumn[]{
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn()
        });
            objOrdenVenta.fn_ObtenerInformacionHonorariosPdf(objOrdenVenta);

            foreach (DataRow objRow in objOrdenVenta.dtbSectorE.Rows)
            {
                fn_AgregarInfoSectorEPdf(tblSectorE, "", oFuente, 1, false, 0, true, 1);
                fn_AgregarInfoSectorEPdf(tblSectorE, "", oFuente, 1, false, 0, true, 1);
                fn_AgregarInfoSectorEPdf(tblSectorE, objRow[0].ToString(), oFuente, 1, false, Element.ALIGN_LEFT, true, 1);
                fn_AgregarInfoSectorEPdf(tblSectorE, objRow[1].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
                decimal dPorcentajeIVA = 0;
                decimal dPorcentajeRetencion = 0;
                dPorcentajeIVA = decimal.Round(decimal.Parse(objRow[2].ToString().Replace("%", "")), 0);
                dPorcentajeRetencion = decimal.Round(decimal.Parse(objRow[4].ToString().Replace("%", "")), 0);
                fn_AgregarInfoSectorEPdf(tblSectorE, " " + dPorcentajeIVA.ToString() + " %", oFuente, 1, false, Element.ALIGN_CENTER, true, 1);
                fn_AgregarInfoSectorEPdf(tblSectorE, objRow[3].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
                fn_AgregarInfoSectorEPdf(tblSectorE, " " + dPorcentajeRetencion.ToString() + " %", oFuente, 1, false, Element.ALIGN_CENTER, true, 1);
                fn_AgregarInfoSectorEPdf(tblSectorE, objRow[5].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
                fn_AgregarInfoSectorEPdf(tblSectorE, objRow[6].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
            }
        }

        // Tablas para Sector E parte 3.
        PdfPTable tblSectorE3 = new PdfPTable(9);
        tblSectorE3.SetWidths(aAnchosColumnaGeneral);
        tblSectorE3.WidthPercentage = 100;
        // Total
        fn_AgregarInfoSectorEPdf(tblSectorE3, "", oFuente, 1, false);
        fn_AgregarInfoSectorEPdf(tblSectorE3, "", oFuente, 1, false);
        fn_AgregarInfoSectorEPdf(tblSectorE3, "SUBTOTAL", oFuente, 1, false);
        fn_AgregarInfoSectorEPdf(tblSectorE3, fn_FormatearMoneda(objOrdenVenta.dTotalImporte.ToString()), oFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorE3, "", fn_FormatearMoneda(objOrdenVenta.dTotalIva.ToString()), oFuente, 2);
        fn_AgregarInfoSectorECompPdf(tblSectorE3, "", fn_FormatearMoneda(objOrdenVenta.dTotalRetencion.ToString()), oFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorE3, fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()), oFuente, 1, false);

        // Espacios formato.
        fn_AgregarInfoSectorEPdf(tblSectorE3, " ", oFuente, 1, false);
        fn_AgregarInfoSectorEPdf(tblSectorE3, " ", oFuente, 1, false);
        fn_AgregarInfoSectorEPdf(tblSectorE3, " ", oFuente, 1, false);
        fn_AgregarInfoSectorEPdf(tblSectorE3, " ", oFuente, 1, false);
        fn_AgregarInfoSectorEPdf(tblSectorE3, " ", oFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE3, " ", oFuente, 2, false);
        fn_AgregarInfoSectorEPdf(tblSectorE3, " ", oFuente, 1, false);

        // Agregar seccion E.
        objDocumento.Add(tblSectorE);
        objDocumento.Add(tblLineas);
        objDocumento.Add(tblSectorE2);

        // Linea de subtototal  solo se incluye cuando la ORden de Venta es timbrada.
        if (bTimbrada || objOrdenVenta.sTipoOrden == "C" || objOrdenVenta.sTipoOrden == "H")
        {
            objDocumento.Add(tblLineas);
            objDocumento.Add(tblSectorE3);
        }
        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));

        // SECTOR F.
        // Tabla Sector F.
        PdfPTable tblSectorF = new PdfPTable(2);
        tblSectorF.WidthPercentage = 100;
        // Totales, anticipo y saldo neto.
        PdfPTable tblSectorTASN = new PdfPTable(4);
        tblSectorTASN.WidthPercentage = 100;
        if (objOrdenVenta.sTipoOrden == "H")
        {
            fn_AgregarInfoSectorEPdf(tblSectorTASN, "", oFuente, 1, false);
            fn_AgregarInfoSectorECompPdf(tblSectorTASN, "", "SUBTOTAL", oFuente, 2);
            fn_AgregarInfoSectorEPdf(tblSectorTASN, "$" + fn_FormatearMoneda(objOrdenVenta.dTotalImporte.ToString()), oFuente, 1, false);

            fn_AgregarInfoSectorEPdf(tblSectorTASN, "", oFuente, 1, false);
            fn_AgregarInfoSectorECompPdf(tblSectorTASN, "", "IVA", oFuente, 2);
            fn_AgregarInfoSectorEPdf(tblSectorTASN, "$" + fn_FormatearMoneda(objOrdenVenta.dTotalIva.ToString()), oFuente, 1, false);
        }
        fn_AgregarInfoSectorEPdf(tblSectorTASN, "", oFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorTASN, "", "TOTAL", oFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorTASN, "$" + fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()), oFuente, 1, false);

        objOrdenVenta.fn_ObtenerInformacionAnticipo(objOrdenVenta);

        fn_AgregarInfoSectorEPdf(tblSectorTASN, "", oFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorTASN, "", "[-] ANTICIPOS", oFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorTASN, "$" + fn_FormatearMoneda(objOrdenVenta.dAnticipos.ToString()), oFuente, 1, false);

        fn_AgregarInfoSectorEPdf(tblSectorTASN, "", oFuente, 1, false);
        fn_AgregarInfoSectorECompPdf(tblSectorTASN, "", "SALDO NETO", oFuente, 2);
        fn_AgregarInfoSectorEPdf(tblSectorTASN, "$" + fn_FormatearMoneda((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos).ToString()), oFuente, 1, false);

        // Tabla interna del Sector F.
        PdfPTable tblSectorInterna = new PdfPTable(2);
        tblSectorInterna.WidthPercentage = 100;
        // Agregar información.
        fn_AgregarInfoSectorFPdf2(tblSectorInterna, " ", " ", oFuenteGrande, false);
        fn_AgregarInfoSectorFPdf2(tblSectorInterna, "VALOR EN ADUANAS", "$" + fn_FormatearMoneda(objOrdenVenta.sValorAduanas != null ? objOrdenVenta.sValorAduanas : "0"), oFuenteGrande, false);
        fn_AgregarInfoSectorFPdf2(tblSectorInterna, "GTOS COMPROBADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sGastos != null ? objOrdenVenta.sGastos : "0"), oFuenteGrande, false);
        fn_AgregarInfoSectorFPdf2(tblSectorInterna, "IMPUESTOS PAGADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sImpuestosPagados != null ? objOrdenVenta.sImpuestosPagados : "0"), oFuenteGrande, false);
        fn_AgregarInfoSectorFPdf2(tblSectorInterna, "IMPUESTOS AFIANZADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sImpuestosAfianzados != null ? objOrdenVenta.sImpuestosAfianzados : "0"), oFuenteGrande, false);
        fn_AgregarInfoSectorFPdf2(tblSectorInterna, "", "", oFuenteGrande, false);
        fn_AgregarInfoSectorFPdf2(tblSectorInterna, " ", "", oFuenteGrande, true);
        fn_AgregarInfoSectorFPdf2(tblSectorInterna, "S/TARIFA OFICIAL", "$" + fn_FormatearMoneda(((decimal.Parse(objOrdenVenta.sValorAduanas != null ? objOrdenVenta.sValorAduanas : "0") +
                                                                               decimal.Parse(objOrdenVenta.sGastos != null ? objOrdenVenta.sGastos : "0") +
                                                                               decimal.Parse(objOrdenVenta.sImpuestosPagados != null ? objOrdenVenta.sImpuestosPagados : "0") +
                                                                               decimal.Parse(objOrdenVenta.sImpuestosAfianzados != null ? objOrdenVenta.sImpuestosAfianzados : "0"))).ToString()), oFuenteGrande, false);

        //PdfPTable tblSectorTotales = new PdfPTable(2);
        //tblSectorTotales.WidthPercentage = 100;
        PdfPCell clSectorTotales = new PdfPCell();
        clSectorTotales.Border = PdfPCell.NO_BORDER;
        // Agregar tabla a celda.
        clSectorTotales.AddElement(tblSectorInterna);
        // Agregar sector.
        tblSectorF.AddCell(clSectorTotales);
        // Agregar tabla a celda.
        clSectorTotales = new PdfPCell();
        clSectorTotales.Border = PdfPCell.NO_BORDER;
        clSectorTotales.AddElement(tblSectorTASN);
        // Agregar sector.
        tblSectorF.AddCell(clSectorTotales);
        // Agregar Sector F.
        objDocumento.Add(tblSectorF);

        // Agregar espacio en blanco.
        objDocumento.Add(new Phrase("\n"));

        // Agregar espacio en blanco
        objDocumento.Add(new Paragraph("  "));

        // SECTOR G.
        // Instancia clase moneda.
        Moneda objMoneda = new Moneda();
        string sTextoMoneda = "";
        sTextoMoneda = objMoneda.fn_ConvertirATexto((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos), objOrdenVenta.sMoneda, objOrdenVenta.sIdioma);

        sTextoMoneda = String.IsNullOrEmpty(sTextoMoneda) ? "" : sTextoMoneda.ToUpper();
        objDocumento.Add(new Paragraph(sTextoMoneda, oFuenteGrande) { Alignment = Element.ALIGN_RIGHT });

        // Cerrar documento.
        objDocumento.Close();
        objWriter.Close();
    }
    #endregion
    #endregion

    #region METODOS AUXILIARES PDF
    /// <summary>
    /// Metodo para agregar informacion al pdf en el sector A
    /// </summary>
    /// <param name="objContainer">PdfPCell correspondiente al sector A</param>
    /// <param name="sInfo">Información a agregar</param>
    /// <param name="objFuente">Fuente en la cual se va a insertar la información</param>
    private void fn_AgregarInfoSectorAPdf(PdfPCell objContainer, string sInfo, Font objFuente)
    {
        // Agregar el elemento al contenedor
        objContainer.AddElement(new Phrase(sInfo, objFuente));
    }

    /// <summary>
    /// Metodo para agregar informacion al pdf en el sector B
    /// </summary>
    /// <param name="tblContainer">PdfPTable correspondiente al sector B</param>
    /// <param name="sInfoIzquierda">Información que va en la parte izquierda</param>
    /// <param name="sInfoDerecha">Información que va en la parte derecha</param>
    /// <param name="objFuente">Fuente en la cual se inserta la información</param>
    private void fn_AgregarInfoSectorBPdf(PdfPTable tblContainer, string sInfoIzquierda, string sInfoDerecha, Font objFuente)
    {
        // Obtener la celda izquierda
        PdfPCell objCellIzquierda = fn_ObtenerCell(new Phrase(sInfoIzquierda, objFuente), Element.ALIGN_RIGHT, 2);
        // Obtener la celda derecha
        PdfPCell objCellDerecha = fn_ObtenerCell(new Phrase(sInfoDerecha, objFuente), Element.ALIGN_LEFT, 1);
        // Agregar celdas al contenedor
        tblContainer.AddCell(objCellIzquierda);
        tblContainer.AddCell(objCellDerecha);
    }

    /// <summary>
    /// Metodo para agregar informacion al pdf en el sector B
    /// </summary>
    /// <param name="tblContainer">PdfPTable correspondiente al sector B</param>
    /// <param name="sInfoIzquierda">Información que va en la parte izquierda</param>
    /// <param name="sInfoDerecha">Información que va en la parte derecha</param>
    /// <param name="objFuente">Fuente en la cual se inserta la información</param>
    private void fn_AgregarInfoSectorBPdf2(PdfPTable tblContainer, string sInfoIzquierda, string sInfoDerecha, Font objFuente)
    {
        // Obtener la celda izquierda
        PdfPCell objCellIzquierda = fn_ObtenerCell(new Phrase(sInfoIzquierda, objFuente), Element.ALIGN_RIGHT, 1);
        // Obtener la celda derecha
        PdfPCell objCellDerecha = fn_ObtenerCell(new Phrase(sInfoDerecha, objFuente), Element.ALIGN_LEFT, 1);
        // Agregar celdas al contenedor
        tblContainer.AddCell(objCellIzquierda);
        tblContainer.AddCell(objCellDerecha);
    }

    /// <summary>
    /// Metodo para agregar informacion al sector C
    /// </summary>
    /// <param name="objContainer">PdfPCell correspondiente al sector C</param>
    /// <param name="sInfo">Informacion a agregar</param>
    /// <param name="objFuente">Fuente en la cual se va a insertar la informacion</param>
    private void fn_AgregarInfoSectorCPdf(PdfPCell objContainer, string sInfo, Font objFuente)
    {
        // Agregar el elemento al contenedor
        objContainer.AddElement(new Phrase(sInfo, objFuente));
    }

    /// <summary>
    /// Metodo para agregar informacion al pdf en el sector D
    /// </summary>
    /// <param name="tblContainer">PdfPTable correspondiente al sector D</param>
    /// <param name="sInfo">Informacion a agregar</param>
    /// <param name="objFuente">Fuente en la cual se va a agregar la informacion</param>
    private void fn_AgregarInfoSectorDPdf(PdfPTable tblContainer, string sInfo, Font objFuente)
    {
        // Generar celda
        PdfPCell objCell = fn_ObtenerCell(new Phrase(sInfo, objFuente), Element.ALIGN_CENTER, 1);
        // Agregar celda a la tabla
        tblContainer.AddCell(objCell);
    }

    /// <summary>
    /// Metodo para agregar informacion al pdf en el sector D
    /// </summary>
    /// <param name="tblContainer">PdfPTable correspondiente al sector D</param>
    /// <param name="sInfo">Informacion a agregar</param>
    /// <param name="objFuente">Fuente en la cual se va a agregar la informacion</param>
    private void fn_AgregarInfoAlineacion(PdfPTable tblContainer, string sInfo, Font objFuente, int iAlign)
    {
        // Generar celda
        PdfPCell objCell = fn_ObtenerCell(new Phrase(sInfo, objFuente), iAlign, 1);
        // Agregar celda a la tabla
        tblContainer.AddCell(objCell);
    }

    /// <summary>
    /// Metodo para agregar informacion al tabla.
    /// </summary>
    /// <param name="tblContainer">PdfPTable correspondiente al sector D</param>
    /// <param name="sInfo">Informacion a agregar</param>
    /// <param name="objFuente">Fuente en la cual se va a agregar la informacion</param>
    private void fn_AgregarInfo(PdfPTable tblContainer, string sInfo, Font objFuente, int iAlign, int iColspan)
    {
        // Generar celda
        PdfPCell objCell = fn_ObtenerCell(new Phrase(sInfo, objFuente), iAlign, iColspan);
        // Agregar celda a la tabla
        tblContainer.AddCell(objCell);
    }

    /// <summary>
    /// Metodo para agregar encabezados a la tabla del sector E
    /// </summary>
    /// <param name="tblContainer">PdfPTable correspondiente al sector E</param>
    /// <param name="sInfo">Informacion a agregar</param>
    /// <param name="objFuente">Fuente en la cual se va a insertar la informacion</param>
    /// <param name="iColspan">Colspan de esa columna</param>
    /// <param name="bUnderLine">Indica si debe incluir line inferior</param>
    private void fn_AgregarEncabezadoSectorEPdf(PdfPTable tblContainer, string sInfo, Font objFuente, int iColspan, bool bUnderLine = true, int iAlign = 0, bool bAlign = false)
    {
        // Generar celda.
        PdfPCell objCell = new PdfPCell();

        if (!bAlign)
        {
            iAlign = Element.ALIGN_CENTER;
        }

        if (bUnderLine)
        {
            objCell = fn_ObtenerCellUnderline(new Phrase(sInfo, objFuente), iAlign, iColspan);
        }
        else
        {
            objCell = fn_ObtenerCell(new Phrase(sInfo, objFuente), iAlign, iColspan);
        }
        // Añadir celda
        tblContainer.AddCell(objCell);
    }

    /// <summary>
    /// Metodo para agregar informacion al sector E (celda)
    /// </summary>
    /// <param name="tblContainer">PdfPTable correspondiente a la tabla del sector E</param>
    /// <param name="sInfo">Informacion a agregar</param>
    /// <param name="objFuente">Fuente en la cual se va a insertar la informacion</param>
    /// <param name="iColspan">Colspan de esa columna</param>
    /// <param name="bDashed">Indica si debe de incluir una linea inferior</param>
    private void fn_AgregarInfoSectorEPdf(PdfPTable tblContainer, string sInfo, Font objFuente, int iColspan, bool bDashed, int iAlign = 0, bool bAlign = false, int iPadding = 1)
    {
        // Si no se indica la alineación se mantiene a la derecha, de lo contrario usa la alinecación especificada. 
        if (!bAlign)
        {
            iAlign = Element.ALIGN_RIGHT;
        }

        // Generar celda
        PdfPCell objCell;
        if (bDashed)
        {
            objCell = fn_ObtenerCellUnderlineDashed(new Phrase(sInfo, objFuente), iAlign, iColspan, iPadding);
        }
        else
        {
            objCell = fn_ObtenerCell(new Phrase(sInfo, objFuente), iAlign, iColspan, iPadding);
        }
        tblContainer.AddCell(objCell);
    }

    /// <summary>
    /// Metodo para agregar informacion en una celda con alineacion izquierda y derecha del sector E del pdf
    /// </summary>
    /// <param name="tblContainer">PdfPTable correspondiente al sector E</param>
    /// <param name="sInfoL">Informaciion a agregarse a la izquierda</param>
    /// <param name="sInfoR">Informacion a agregarse a la derecha</param>
    /// <param name="objFuente">Fuente en la cual se va a insertar la informacion</param>
    /// <param name="iColspan">Colspan de la columna</param>
    private void fn_AgregarInfoSectorECompPdf(PdfPTable tblContainer, string sInfoL, string sInfoR, Font objFuente, int iColspan, int iPadding = 0)
    {
        // Generar tabla con celda
        PdfPCell objCelda = new PdfPCell();
        objCelda.Border = PdfPCell.NO_BORDER;
        objCelda.Colspan = iColspan;

        PdfPTable tblCelda = new PdfPTable(2);
        tblCelda.WidthPercentage = 100;
        tblCelda.AddCell(fn_ObtenerCell(new Phrase(sInfoL, objFuente), Element.ALIGN_LEFT, iColspan, iPadding));
        tblCelda.AddCell(fn_ObtenerCell(new Phrase(sInfoR, objFuente), Element.ALIGN_RIGHT, iColspan, iPadding));

        // Agregar tabla a celda
        objCelda.AddElement(tblCelda);

        // Agregar celda a tabla contenedora
        tblContainer.AddCell(objCelda);
    }

    /// <summary>
    /// Metodo para agregar info al sector F del pdf de orden de venta
    /// </summary>
    /// <param name="tblContainer">PdfPTable correspondiente al sector f del PDF</param>
    /// <param name="sInfoL">Informacion que debe ir a la izquierda</param>
    /// <param name="sInfoR">Informacion que debe ir a la derecha</param>
    /// <param name="objFuente">Fuente en la cual se va a agregar la informacion</param>
    /// <param name="bUnderlined">Indica si debe de estar subrayada la informacion</param>
    private void fn_AgregarInfoSectorFPdf(PdfPTable tblContainer, string sInfoL, string sInfoR, Font objFuente, bool bUnderlined)
    {
        // Declarar celda izquierda
        PdfPCell objCellL = fn_ObtenerCell(new Phrase(sInfoL, objFuente), PdfPCell.ALIGN_LEFT, 2);
        // Declarar celda derecha
        PdfPCell objCellR;

        if (bUnderlined)
        {
            objCellR = fn_ObtenerCellUnderline(new Phrase(sInfoR, objFuente), PdfPCell.ALIGN_RIGHT, 1);
        }
        else
        {
            objCellR = fn_ObtenerCell(new Phrase(sInfoR, objFuente), PdfPCell.ALIGN_RIGHT, 1);
        }
        // Agregar celdas a la tabla
        tblContainer.AddCell(objCellL);
        tblContainer.AddCell(objCellR);
    }

    /// <summary>
    /// Metodo para agregar info al sector F del pdf de orden de venta
    /// </summary>
    /// <param name="tblContainer">PdfPTable correspondiente al sector f del PDF</param>
    /// <param name="sInfoL">Informacion que debe ir a la izquierda</param>
    /// <param name="sInfoR">Informacion que debe ir a la derecha</param>
    /// <param name="objFuente">Fuente en la cual se va a agregar la informacion</param>
    /// <param name="bUnderlined">Indica si debe de estar subrayada la informacion</param>
    private void fn_AgregarInfoSectorFPdf2(PdfPTable tblContainer, string sInfoL, string sInfoR, Font objFuente, bool bUnderlined)
    {
        // Declarar celda izquierda
        PdfPCell objCellL = fn_ObtenerCell(new Phrase(sInfoL, objFuente), PdfPCell.ALIGN_LEFT, 1);
        // Declarar celda derecha
        PdfPCell objCellR;

        if (bUnderlined)
        {
            objCellR = fn_ObtenerCellUnderline(new Phrase(sInfoR, objFuente), PdfPCell.ALIGN_RIGHT, 1);
        }
        else
        {
            objCellR = fn_ObtenerCell(new Phrase(sInfoR, objFuente), PdfPCell.ALIGN_RIGHT, 1);
        }
        // Agregar celdas a la tabla
        tblContainer.AddCell(objCellL);
        tblContainer.AddCell(objCellR);
    }

    /// <summary>
    /// Metodo para obtener una celda estandar
    /// </summary>
    /// <param name="phFrase">Objeto Phrase con el texto que contendrá la celda</param>
    /// <param name="iAlign">Alineacion del texto en la celda</param>
    /// <param name="iColspan">Colspan de la celda</param>
    /// <returns></returns>
    private PdfPCell fn_ObtenerCell(Phrase phFrase, int iAlign, int iColspan, int iPadding = 1)
    {
        PdfPCell cell = new PdfPCell(phFrase);
        cell.HorizontalAlignment = iAlign;
        cell.Border = PdfPCell.NO_BORDER;
        cell.Colspan = iColspan;
        cell.Padding = iPadding;

        return cell;
    }

    /// <summary>
    /// Metodo para obtener una celda con borde inferior
    /// </summary>
    /// <param name="phFrase">Objeto Phrase con el texto que contendrá la celda</param>
    /// <param name="iAlign">Alineacion del texto en la celda</param>
    /// <param name="iColspan">Colspan de la celda</param>
    /// <returns></returns>
    private PdfPCell fn_ObtenerCellUnderline(Phrase phFrase, int iAlign, int iColspan)
    {
        PdfPCell cell = new PdfPCell(phFrase);
        cell.HorizontalAlignment = iAlign;
        cell.Border = PdfPCell.BOTTOM_BORDER;
        cell.Colspan = iColspan;
        return cell;
    }

    /// <summary>
    /// Metodo para obtener una celda con borde inferior tipo discontinuo
    /// </summary>
    /// <param name="phFrase">Objeto Phrase con el texto que contendrá la celda</param>
    /// <param name="iAlign">Alineacion del texto en la celda</param>
    /// <param name="iColspan">Colspan de la celda</param>
    /// <returns></returns>
    private PdfPCell fn_ObtenerCellUnderlineDashed(Phrase phFrase, int iAlign, int iColspan, int iPadding = 1)
    {
        PdfPCell cell = new PdfPCell(phFrase);
        cell.HorizontalAlignment = iAlign;
        cell.Border = PdfPCell.NO_BORDER;
        DotCell objDot = new DotCell();
        cell.CellEvent = objDot;
        cell.Border = PdfPCell.NO_BORDER;
        cell.Colspan = iColspan;
        cell.Padding = iPadding;
        return cell;
    }

    #endregion
    #endregion

    #region CLASES INTERNAS PDF PAGE EVENT
    #region PDFFooter
    /// <summary>
    /// Clase interna para agregar el pie de pagina al pdf
    /// </summary>
    protected internal class PdfFooter : IPdfPageEvent
    {
        /// Nombre del rachivo
        public string sNombreArchivo { get; set; }

        public void OnChapter(PdfWriter writer, Document document, float paragraphPosition, Paragraph title)
        {
        }

        public void OnChapterEnd(PdfWriter writer, Document document, float paragraphPosition)
        {
        }

        public void OnCloseDocument(PdfWriter writer, Document document)
        {
        }

        /// <summary>
        /// Metodo que se ejecuta cuando se llega al final de la pagina
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="document"></param>
        public void OnEndPage(PdfWriter writer, Document document)
        {
            PdfContentByte cb = writer.DirectContent;
            ColumnText ct = new ColumnText(cb);
            DateTime Hoy = new DateTime();

            cb.BeginText();
            ///Base de color para fuente
            var FontColour = new BaseColor(29, 102, 136);
            cb.SetFontAndSize(FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 7, iTextSharp.text.Font.NORMAL, FontColour).BaseFont, 7.0f);
            cb.SetTextMatrix(document.LeftMargin, document.BottomMargin);
            cb.ShowText(String.Format("" + sNombreArchivo + "\n\n©NG Customs " + Hoy.Year + ". ©Todos los derechos reservados."));
            cb.EndText();
        }

        public void OnGenericTag(PdfWriter writer, Document document, Rectangle rect, string text)
        {
        }

        public void OnOpenDocument(PdfWriter writer, Document document)
        {
        }

        public void OnParagraph(PdfWriter writer, Document document, float paragraphPosition)
        {
        }

        public void OnParagraphEnd(PdfWriter writer, Document document, float paragraphPosition)
        {
        }

        public void OnSection(PdfWriter writer, Document document, float paragraphPosition, int depth, Paragraph title)
        {
        }

        public void OnSectionEnd(PdfWriter writer, Document document, float paragraphPosition)
        {
        }

        public void OnStartPage(PdfWriter writer, Document document)
        {
        }
    }
    #endregion

    #region PDFPlantilla
    /// <summary>
    /// Clase para agregar formato de encabezado y pie de pagina a PDF.
    /// </summary>
    public class PdfPlantilla : iTextSharp.text.pdf.PdfPageEventHelper
    {
        protected PdfTemplate oPlantillaTotalHojas;
        protected BaseFont oBaseFontHelvetica;
        public OrdenVenta oOrdenVenta;
        protected BaseFont oBFont;
        protected BaseFont oBFBold;
        protected Font oFuenteChica;
        protected Font oFuente;
        protected Font oFuenteGrande;
        protected Font oFuenteChicaBold;
        protected Font oFuenteBold;
        protected Font oFuenteGrandeBold;
        public bool bFacturar;

        public override void OnOpenDocument(PdfWriter oPDFWriter, Document oDocument)
        {
            // Inicializar Plantillas y Fuente.
            oPlantillaTotalHojas = oPDFWriter.DirectContent.CreateTemplate(100, 100);
            oPlantillaTotalHojas.BoundingBox = new Rectangle(-20, -20, 100, 100);
            oBaseFontHelvetica = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.WINANSI, BaseFont.NOT_EMBEDDED);

            // Declarar fuentes.
            oBFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
            oBFBold = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false);
            oFuenteChica = new Font(oBFont, 7);
            oFuente = new Font(oBFont, 8);
            oFuenteGrande = new Font(oBFont, 9);
            oFuenteChicaBold = new Font(oBFBold, 7);
            oFuenteBold = new Font(oBFBold, 8);
            oFuenteGrandeBold = new Font(oBFBold, 9);
        }

        public override void OnEndPage(PdfWriter oPDFWriter, Document oDocument)
        {
            // Declarar tabla de encabezado.
            PdfPTable tblEncabezado = new PdfPTable(3);
            tblEncabezado.WidthPercentage = 100;
            tblEncabezado.TotalWidth = oDocument.PageSize.Width - oDocument.LeftMargin - oDocument.RightMargin;

            // Si se fatura se agrega logo de NAD, de lo contrario se indica solo el espacio.
            if (bFacturar)
            {
                // Si no existe un logo configurado de usar el Logo de NAD.
                if (String.IsNullOrEmpty(oOrdenVenta.sRutaLogoNAD) || string.IsNullOrWhiteSpace(oOrdenVenta.sRutaLogoNAD))
                {
                    oOrdenVenta.sRutaLogoNAD = HttpContext.Current.Server.MapPath("~/Styles/Imagenes/LogotipoBajaResolucion.jpg");
                }

                Image oImagen = Image.GetInstance(oOrdenVenta.sRutaLogoNAD);
                oImagen.BorderWidth = 0;
                oImagen.Alignment = Element.ALIGN_RIGHT;
                float fEscala = 0.0f;
                fEscala = (100 / oImagen.Width) * 120;
                oImagen.ScalePercent(fEscala);
                PdfPCell clImagen = new PdfPCell(oImagen);
                clImagen.Border = PdfPCell.NO_BORDER;
                tblEncabezado.AddCell(clImagen);
            }
            else
            {
                PdfPCell clImagen = new PdfPCell();
                clImagen.Border = PdfPCell.NO_BORDER;
                tblEncabezado.AddCell(clImagen);
            }

            // Agregar Datos del comicionista.
            PdfPCell clDatosEmpresa = new PdfPCell();
            clDatosEmpresa.Border = PdfPCell.NO_BORDER;
            PdfPTable tblDatosEmpresa = new PdfPTable(1);
            tblDatosEmpresa.WidthPercentage = 100;
            oOrdenVenta.fn_AgregarInfo(tblDatosEmpresa, oOrdenVenta.sNombreComitente, oFuenteGrandeBold, Element.ALIGN_CENTER, 1);
            oOrdenVenta.fn_AgregarInfo(tblDatosEmpresa, oOrdenVenta.sCalleComitente + " NO. " + oOrdenVenta.sNumeroExtComitente, oFuenteGrande, Element.ALIGN_CENTER, 1);
            oOrdenVenta.fn_AgregarInfo(tblDatosEmpresa, "C.P. " + oOrdenVenta.sCodigoPostalComitente + " " + oOrdenVenta.sCiudadComitente + " " + oOrdenVenta.sColoniaComitente, oFuenteGrande, Element.ALIGN_CENTER, 1);
            oOrdenVenta.fn_AgregarInfo(tblDatosEmpresa, oOrdenVenta.sMunicipioComitente, oFuenteGrande, Element.ALIGN_CENTER, 1);
            oOrdenVenta.fn_AgregarInfo(tblDatosEmpresa, "R.F.C " + oOrdenVenta.sRFCComitente, oFuenteGrandeBold, Element.ALIGN_CENTER, 1);

            clDatosEmpresa.AddElement(tblDatosEmpresa);
            tblEncabezado.AddCell(clDatosEmpresa);

            // Agregar Datos Expedición.
            PdfPCell clDatosExpedicion = new PdfPCell();
            clDatosExpedicion.Border = PdfPCell.NO_BORDER;
            PdfPTable tblDatosExpedicion = new PdfPTable(1);
            tblDatosEmpresa.WidthPercentage = 100;
            oOrdenVenta.fn_AgregarInfo(tblDatosExpedicion, "Lugar de Expedición", oFuenteChica, Element.ALIGN_CENTER, 1);
            oOrdenVenta.fn_AgregarInfo(tblDatosExpedicion, oOrdenVenta.sCodigoOficinaFacturacion, oFuenteChicaBold, Element.ALIGN_CENTER, 1);
            oOrdenVenta.fn_AgregarInfo(tblDatosExpedicion, "Serie / Folio / Fecha y Hora de Emisión", oFuenteChica, Element.ALIGN_CENTER, 1);
            string sFolioFactura = oOrdenVenta.sCuentaGastos.Replace('/', '-');
            string sSerie = sFolioFactura.Substring(0, 3);
            string sFolio = sFolioFactura.Substring(3, sFolioFactura.Length - 3);
            oOrdenVenta.fn_AgregarInfo(tblDatosExpedicion, sSerie + " / " + sFolio + " / " + oOrdenVenta.sFecha, oFuenteChicaBold, Element.ALIGN_CENTER, 1);
            oOrdenVenta.fn_AgregarInfo(tblDatosExpedicion, "Número de Certificado CSD", oFuenteChica, Element.ALIGN_CENTER, 1);
            oOrdenVenta.fn_AgregarInfo(tblDatosExpedicion, " ", oFuenteChica, Element.ALIGN_CENTER, 1);
            oOrdenVenta.fn_AgregarInfo(tblDatosExpedicion, "FOLIO FISCAL", oFuenteChica, Element.ALIGN_CENTER, 1);
            oOrdenVenta.fn_AgregarInfo(tblDatosExpedicion, " ", oFuenteChica, Element.ALIGN_CENTER, 1);

            clDatosExpedicion.AddElement(tblDatosExpedicion);
            tblEncabezado.AddCell(clDatosExpedicion);

            // Añadir tabla del encabezado al documento especificando la posición.
            tblEncabezado.WriteSelectedRows(0, -1, oDocument.LeftMargin, oDocument.PageSize.Height - 36, oPDFWriter.DirectContent);

            // Añadir el area de Paginación.
            PdfContentByte oContenedor = oPDFWriter.DirectContent;
            oContenedor.SaveState();
            string sPaginacion = "Pág. " + oPDFWriter.PageNumber + " de ";
            float dAlto = oDocument.Bottom - 20;
            float dLagoTexto = oBaseFontHelvetica.GetWidthPoint(sPaginacion, 7);
            oContenedor.BeginText();
            oContenedor.SetFontAndSize(oBaseFontHelvetica, 7);
            float dAjuste = oBaseFontHelvetica.GetWidthPoint("0", 7);
            oContenedor.SetTextMatrix(oDocument.Right - dLagoTexto - dAjuste, dAlto);
            oContenedor.ShowText(sPaginacion);
            oContenedor.EndText();
            // Definir el espacio de plantilla para número total de páginas.
            oContenedor.AddTemplate(oPlantillaTotalHojas, oDocument.Right - dAjuste, dAlto);
            oContenedor.RestoreState();
        }

        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            // Asignar el ultimo número de pagina como número total de paginas en la platilla de Total.
            oPlantillaTotalHojas.BeginText();
            oPlantillaTotalHojas.SetFontAndSize(oBaseFontHelvetica, 7);
            oPlantillaTotalHojas.SetTextMatrix(0, 0);
            int iNumeroPagina = writer.PageNumber;
            oPlantillaTotalHojas.ShowText(Convert.ToString(iNumeroPagina));
            oPlantillaTotalHojas.EndText();
        }

    }
    #endregion
    #endregion

    #region Generar ordenes

    [Obsolete("Reemplazado por otro metodo - fn_GenerarDivididas")]
    public List<OrdenVenta> fn_GenerarDividas(OrdenVenta objOrdenVenta)
    {
        // Lista que contendra las ordenes obtenidas
        List<OrdenVenta> lstGeneradas = objOrdenVenta.fn_ObtenerTodasOrdenesGeneradas(objOrdenVenta);
        /* Se va a recorrer la lista de ordenes generadas manteniendo una lista separada de 
         * los tipos, para solamente dividir una orden de cada tipo y luego comparar las que ya existen
         * y las que faltan por agregar
         */
        List<OrdenVenta> lstDivididas = new List<OrdenVenta>();
        List<string> lstTipoOrden = new List<string>();
        foreach (OrdenVenta objOrden in lstGeneradas)
        {
            // Si no lo contiene la divide
            if (!lstTipoOrden.Contains(objOrden.sTipoOrden))
            {
                lstDivididas.AddRange(objOrden.fn_DividirOrden(objOrden));
                lstTipoOrden.Add(objOrden.sTipoOrden);
            }
        }
        // Recorre la lista de ordenes generadas y si no la encuentra la agrega a la lista que se 
        // va a retornar
        // Las que queden despues de esto son las que se tienen que volver a generar
        List<OrdenVenta> lstOrdenesAGenerar = new List<OrdenVenta>();
        foreach (OrdenVenta objOrdenDividida in lstDivididas)
        {
            bool bEncontrada = false;
            foreach (OrdenVenta objOrden in lstGeneradas)
            {
                bEncontrada = (objOrden.sTipoOrden == objOrdenDividida.sTipoOrden &&
                               (objOrden.dTasaIva == objOrdenDividida.dTasaIva ||
                                objOrden.dTasaIva == objOrdenDividida.dTasaIva * 100 ||
                                objOrden.dTasaIva == -1));
                if (bEncontrada) break;
            }

            if (!bEncontrada)
            {
                objOrdenDividida.iIdOficina = lstGeneradas[0].iIdOficina;
                lstOrdenesAGenerar.Add(objOrdenDividida);
            }
        }
        // Retornar la lista de ordenes a generar de nuevo
        return lstOrdenesAGenerar;
    }

    public List<OrdenVenta> fn_GenerarDivididas(OrdenVenta objOrdenVenta)
    {
        // Lista que contendra las ordenes obtenidas
        List<OrdenVenta> lstGeneradas = objOrdenVenta.fn_ObtenerTodasOrdenesGeneradas(objOrdenVenta);
        return lstGeneradas;
    }

    /// <summary>
    /// Verifica si se va a dividir la orden en base al cliente
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    /// <returns></returns>
    public bool fn_VerificarCliente(OrdenVenta objOrdenVenta)
    {
        Conexion objConexion = new Conexion();
        string sQuery = "SELECT " +
                        "        CASE WHEN idCliente IN ( " +
                        "            SELECT tc.idCliente " +
                        "            FROM tCliente tc " +
                        "            WHERE tc.nomCliente LIKE '%FCA%' " +
                        "        ) THEN 1 ELSE 0 END " +
                        "    FROM tFolioTransitorio tft " +
                        "    WHERE IdFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio;

        string[] arrRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (arrRes[0] == "1")
        {
            return arrRes[1] != "1";
        }

        return true;
    }

    /// <summary>
    ///  Metodo que se encarga de separar una orden de venta dependiendo de la tasa de iva
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    /// <returns></returns>
    public List<OrdenVenta> fn_DividirOrden(OrdenVenta objOrdenVenta)
    {
        // Lista que contendra las ordenes obtenidas
        List<OrdenVenta> lstOrdenes = new List<OrdenVenta>();
        List<OrdenVenta> lstOrdenesNew = new List<OrdenVenta>();
        // Instancia conexion con la base de datos
        Conexion objConexion = new Conexion();
        // Query para obtener las divisiones
        string sQuery = objOrdenVenta.fn_ObtenerQuerySeparar(objOrdenVenta);
        // Ejecuta query y recupera lista de objetos
        string[] arrAtributos = new string[] { "dTasaIva" };
        objConexion.ejecutaRecuperaObjetoLista<OrdenVenta>(sQuery, arrAtributos, lstOrdenes);
        // Se verifica si se va a quitar la de iva 0
        //bool bQuitarCero = lstOrdenes.Count > 1;
        lstOrdenesNew = new List<OrdenVenta>(lstOrdenes);
        // Recorrer las ordenes para validarlas y agregarles su informacion
        foreach (OrdenVenta objOrden in lstOrdenes)
        {
            /*
            // Comprueba si se debe quitar
            if (bQuitarCero)
            {
                // Verifica si esta orden tiene tasa 0 y la quita
                if (objOrden.dTasaIva == 0) {
                    lstOrdenesNew.Remove(objOrden);
                    continue; // Continua la ejecucion en la siguiente iteracion
                }
            }*/
            lstOrdenes = lstOrdenesNew;
            // Asigna valores
            objOrden.iIdFolioTransitorio = objOrdenVenta.iIdFolioTransitorio;
            objOrden.sMoneda = objOrdenVenta.sMoneda;
            objOrden.dTipoCambio = objOrdenVenta.dTipoCambio;
            objOrden.bDesglosarIva = objOrdenVenta.bDesglosarIva;
            objOrden.iOficina = objOrdenVenta.iOficina;
            objOrden.sTipoOrden = objOrdenVenta.sTipoOrden;
            objOrden.sIdioma = objOrdenVenta.sIdioma;
            objOrden.bTimbrada = objOrdenVenta.bTimbrada;
        }
        // Retorna resultado
        return lstOrdenes;
    }

    /// <summary>
    /// Metodo privado util para almacenar las querys con las cuales se realiza la separacion
    /// de las ordenes de venta
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    /// <returns></returns>
    private string fn_ObtenerQuerySeparar(OrdenVenta objOrdenVenta)
    {
        switch (objOrdenVenta.sTipoOrden)
        {
            case "GI":
                return "SELECT DISTINCT " +
                       "     ISNULL(tsf.porcentajeIVA, 0.00) " +
                       " FROM " +
                       "     tFactura tf " +
                       "     JOIN " +
                       "     tServicioFactura tsf " +
                       "     ON tf.idFactura = tsf.idFactura " +
                       " WHERE " +
                       "     tf.idSubReferencia IN ( " +
                       "         SELECT " +
                       "             tfts.idSubReferencia " +
                       "         FROM " +
                       "             tFolioTransitorioSubReferencia tfts " +
                       "         WHERE " +
                       "             tfts.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + " " +
                       "     ) AND tf.idCliente NOT IN ( " +
                       "         SELECT " +
                       "             (SELECT TOP 1 tcl.idCliente  " +
                       "              FROM tCliente tcl " +
                       "              WHERE TRIM(tcl.rfc) LIKE '%' + TRIM(tc.rfc) + '%') " +
                       "         FROM " +
                       "             tComitente tc " +
                       "         WHERE " +
                       "             (SELECT TOP 1 tcl.idCliente  " +
                       "              FROM tCliente tcl " +
                       "              WHERE TRIM(tcl.rfc) LIKE '%' + TRIM(tc.rfc) + '%') IS NOT NULL " +
                       "     ) AND tsf.idServicioFactura NOT IN ( " +
                       "	SELECT " +
                       "		tetg.idServicioFactura " +
                       "	FROM " +
                       "		tEnvioTraficoGastos tetg " +
                       "	WHERE " +
                       "		tetg.idSubReferenciaOrigen = tf.idSubReferencia " +
                       ")";
            case "G":
                return "SELECT DISTINCT " +
                       "     ISNULL(tsf.porcentajeIVA, 0.00) " +
                       " FROM " +
                       "     tFactura tf " +
                       "     JOIN " +
                       "     tServicioFactura tsf " +
                       "     ON tf.idFactura = tsf.idFactura " +
                       " WHERE " +
                       "     tf.idSubReferencia IN ( " +
                       "         SELECT " +
                       "             tfts.idSubReferencia " +
                       "         FROM " +
                       "             tFolioTransitorioSubReferencia tfts " +
                       "         WHERE " +
                       "             tfts.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + " " +
                       "     ) AND tf.idCliente NOT IN ( " +
                       "         SELECT " +
                       "             (SELECT TOP 1 tcl.idCliente  " +
                       "              FROM tCliente tcl " +
                       "              WHERE TRIM(tcl.rfc) LIKE '%' + TRIM(tc.rfc) + '%') " +
                       "         FROM " +
                       "             tComitente tc " +
                       "         WHERE " +
                       "             (SELECT TOP 1 tcl.idCliente  " +
                       "              FROM tCliente tcl " +
                       "              WHERE TRIM(tcl.rfc) LIKE '%' + TRIM(tc.rfc) + '%') IS NOT NULL " +
                       "     ) AND tsf.idServicioFactura NOT IN ( " +
                       "	SELECT " +
                       "		tetg.idServicioFactura " +
                       "	FROM " +
                       "		tEnvioTraficoGastos tetg " +
                       "	WHERE " +
                       "		tetg.idSubReferenciaOrigen = tf.idSubReferencia " +
                       ")";
            case "I":
                return "SELECT 0.00";
            case "H":
                return "SELECT DISTINCT * FROM " +
                       " ( " +
                       " SELECT DISTINCT " +
                       "     ISNULL((SELECT ci.iva FROM cIva ci WHERE ci.idIva = ttm.idIva), 0) AS IVA " +
                       " FROM  " +
                       "     tTarifasManuales ttm " +
                       " WHERE " +
                       "     ttm.idSubreferencia IN ( " +
                       "         SELECT	 " +
                       "             tftsr.idSubReferencia " +
                       "         FROM  " +
                       "             tFolioTransitorioSubReferencia tftsr " +
                       "         WHERE " +
                       "             tftsr.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + " " +
                       "     ) " +
                       " ) A UNION (	 " +
                       " SELECT DISTINCT " +
                       "     ISNULL((SELECT TOP 1 (SELECT ci.iva FROM cIva ci WHERE ci.idIva = trt.idIva) " +
                       "      FROM tReglaTarifa trt  " +
                       "      WHERE trt.idConfTarifa = ttr.idConfTarifa) * 0.01, 0) " +
                       " FROM " +
                       "     tTarifaReferencia ttr " +
                       " WHERE " +
                       "     ttr.idFolioSubReferencia IN ( " +
                       "         SELECT " +
                       "             tfts.idFolioSubReferencia " +
                       "         FROM " +
                       "             tFolioTransitorioSubReferencia tfts " +
                       "         WHERE " +
                       "             tfts.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + " " +
                       "     ) " +
                       " ) UNION ( " +
                       " SELECT DISTINCT  " +
                       "     ISNULL(tsf.porcentajeIVA, 0) " +
                       " FROM " +
                       "     tFactura tf " +
                       "     JOIN " +
                       "     tServicioFactura tsf " +
                       "     ON tf.idFactura = tsf.idFactura " +
                       " WHERE " +
                       "     ISNULL(tsf.porcentajeIVA, 0) != 0 AND " +
                       "     tf.idSubReferencia IN ( " +
                       "         SELECT " +
                       "             tfts.idSubReferencia " +
                       "         FROM " +
                       "             tFolioTransitorioSubReferencia tfts " +
                       "         WHERE " +
                       "             tfts.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + " " +
                       "     ) AND tf.idCliente IN ( " +
                       "         SELECT " +
                       "             (SELECT TOP 1 tcl.idCliente  " +
                       "              FROM tCliente tcl " +
                       "              WHERE TRIM(tcl.rfc) LIKE '%' + TRIM(tc.rfc) + '%') " +
                       "         FROM " +
                       "             tComitente tc " +
                       "         WHERE " +
                       "             (SELECT TOP 1 tcl.idCliente  " +
                       "              FROM tCliente tcl " +
                       "              WHERE TRIM(tcl.rfc) LIKE '%' + TRIM(tc.rfc) + '%') IS NOT NULL " +
                       "     ) AND tsf.idServicioFactura NOT IN ( " +
                       "	SELECT " +
                       "		tetg.idServicioFactura " +
                       "	FROM " +
                       "		tEnvioTraficoGastos tetg " +
                       "	WHERE " +
                       "		tetg.idSubReferenciaOrigen = tf.idSubReferencia " +
                       "    ) " +
                       " ) ";
            default:
                return "SELECT 0.16";
        }
    }

    /// <summary>
    ///  Metodo para guardar ordenes en base de datos
    /// </summary>
    /// <param name="lstOrdenes"></param>
    public void fn_GuardarOrdenes(List<OrdenVenta> lstOrdenes, bool bDividir, bool bDividirEspecial,int idUser)
    {
        // Verificar halla ordenes
        if (lstOrdenes.Count == 0)
        {
            this.iResultado = 1;
            return;
        }
        // Convertir lista de ordenes en datatable
        DataTable dtbOrdenes = new DataTable();
        dtbOrdenes.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idFolioTransitorio"),
            new DataColumn("sMoneda"),
            new DataColumn("dTipoCambio"),
            new DataColumn("bDesglosarIva"),
            new DataColumn("iOficina"),
            new DataColumn("sTipoOrden"),
            new DataColumn("sIdioma"),
            new DataColumn("bTimbrada"),
            new DataColumn("dTasaIva"),
            new DataColumn("dIvaTimbrado"),
            new DataColumn("sUsuario")
        });
        // Recorrer lista para llenar la datatable
        foreach (OrdenVenta objOrden in lstOrdenes)
        {
            dtbOrdenes.Clear();
            DataRow objRow = dtbOrdenes.NewRow();
            objRow["idFolioTransitorio"] = objOrden.iIdFolioTransitorio;
            objRow["sMoneda"] = objOrden.sMoneda;
            objRow["dTipoCambio"] = objOrden.dTipoCambio;
            objRow["bDesglosarIva"] = objOrden.bDesglosarIva;
            objRow["iOficina"] = objOrden.iOficina == 0 ? objOrden.iIdOficina : objOrden.iOficina;
            objRow["sTipoOrden"] = objOrden.sTipoOrden;
            objRow["sIdioma"] = objOrden.sIdioma;
            objRow["bTimbrada"] = objOrden.bTimbrada;
            objRow["dTasaIva"] = objOrden.dTasaIva; 
            objRow["dIvaTimbrado"] = objOrden.dIvaTimbrado;
            objRow["sUsuario"] = idUser;
            dtbOrdenes.Rows.Add(objRow);

            if (objOrden.dTipoCambio == 1 || objOrden.dTipoCambio == 0)
            {
                objOrden.iResultado = -1;
                objOrden.sMensaje = "El tipo de cambio no es correcto";
            }
            else
                objOrden.iResultado = 1;

            // Instancia clase de conexion
            Conexion objConexion = new Conexion();
            if (objOrden.iResultado == 1)
            {
                //Se valida que si es tipo de Orden GH sea G
                string sTipoOrdenQuery = objOrden.sTipoOrden;
                if (sTipoOrdenQuery == "GH") {
                    sTipoOrdenQuery = "G";
                }

                // Consulta si se genero separada
                string sQuery = "SELECT TOP 1 ISNULL(separada, 1) FROM tOrdenVenta tov WHERE idFolioTransitorio = " + objOrden.iIdFolioTransitorio + " AND ((SELECT tipoOrdenVenta FROM cTipoOrdenVenta ctov WHERE ctov.idTipoOrdenVenta = tov.idTipoOrdenVenta)) = '" + sTipoOrdenQuery + "' ";
                string[] arrRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                if (arrRes[0] == "1")
                {
                    if (arrRes[1] == "False")
                    {
                        if (!bDividir) //Valida que en la generación realmente se haya seleccionado no dividir
                            bDividir = false;
                    }
                }
                else
                {
                    this.iResultado = 0;
                    return;
                }
                // Si no se va a dividir se usa el otro metodo
                string sRes;
                if (lstOrdenes[0].dTasaIva == -1 || objOrden.sTipoOrden == "GI" || !bDividir)
                {
                    // Guardar las ordenes nuevas en base de datos
                    sRes = objConexion.bulkTablaGenerico("[pa_GuardarNuevasOrdenesJuntas]", "@tblOrdenes", dtbOrdenes);
                }
                else
                {
                    // Guardar las ordenes nuevas en base de datos
                    sRes = objConexion.bulkTablaGenerico("[pa_GuardarNuevasOrdenes]", "@tblOrdenes", dtbOrdenes);
                }

                // Comprueba resultado
                if (sRes == "1")
                {
                    this.iResultado = 1;
                    sQuery = @"SELECT
			                    CASE WHEN
				                    tft.idCliente IN (
					                    SELECT tc.idCliente
					                    FROM tCliente tc
					                    WHERE tc.nomCliente LIKE '%FORD%' 
				                    ) AND (SELECT COUNT(idEstatusFactura) FROM tFactura WHERE idSubReferencia IN (
						                    SELECT idSubReferencia FROM tSubReferencia
						                    WHERE idSubReferencia IN (SELECT idSubReferencia
						                    FROM tFolioTransitorioSubReferencia WHERE idFolioTransitorio=" + objOrden.iIdFolioTransitorio + @"))
						                    AND idEstatusFactura=20
						                    )
						                    >0
			                    THEN 1 ELSE 0 END
	                    FROM tFolioTransitorio tft
	                    WHERE tft.idFolioTransitorio = " + objOrden.iIdFolioTransitorio;
                    arrRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                    if (arrRes[0] == "1")
                    {
                        if (arrRes[1] == "1")
                        {
                            sRes = objConexion.generarSP("pa_InsertarImpuestosGastos", 0);
                            if (sRes == "1")
                            {
                                //Se pasan los parametros del SP
                                objConexion.agregarParametroSP("@idFolioTransitorio", SqlDbType.Int, objOrden.iIdFolioTransitorio.ToString());
                                objConexion.agregarParametroSP("@dTipoCambio", SqlDbType.Decimal, objOrden.dTipoCambio.ToString());

                                sRes = objConexion.ejecutarProc();
                            }
                        }
                    }
                }
                else
                    this.iResultado = -1;
            }

            if (bAjusteDecimales)
            {
                // Realiza ajuste de Decimales
                string sConsulta = "select idOrdenVenta from tOrdenVenta where idFolioTransitorio = " + objOrden.iIdFolioTransitorio;
                List<string> lstIdOrdenes = new List<string>();
                lstIdOrdenes = objConexion.ejecutarConsultaRegistroMultiples(sConsulta);
                lstIdOrdenes.RemoveAt(0); // Omite el resulatdo de la eecución para tomar solo los datos.
                                          // Descontar Notas Crédito.
                NotaCredito oNotaCredito = new NotaCredito();
                foreach (string sIdOrdenes in lstIdOrdenes)
                {
                    oNotaCredito.fn_DescontarNotasCredito(sIdOrdenes);
                    objOrden.fn_VerificarDecimalesOrdenVenta(sIdOrdenes);
                }
            }
        }
    }

    /// <summary>
    /// Metodo utilizar para obtener todas las ordenes generadas independientemente del estatus
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    /// <returns></returns>
    public List<OrdenVenta> fn_ObtenerTodasOrdenesGeneradas(OrdenVenta objOrdenVenta)
    {
        // Instanciar clase de conexion
        Conexion objConexion = new Conexion();
        // Query para obtener las orden
        string sQuery = "SELECT " +
                        "    tov.idOrdenVenta AS iIdOrdenVenta, " +
                        "    " + objOrdenVenta.iIdFolioTransitorio + " AS iIdFolioTransitorio, " +
                        "    (SELECT cm.cveMoneda FROM cMoneda cm WHERE cm.idMoneda = tov.idMoneda) AS sMoneda, " +
                        "    tov.tipoCambio AS dTipoCambio, " +
                        "    ISNULL((SELECT ci.iva FROM cIva ci WHERE ci.idIva = tov.idIva), -1) AS dTasaIva, " +
                        "    tov.idOficina AS iIdOficina, " +
                        "    tov.timbrada AS bTimbrada, " +
                        "    1 AS bDesglosarIva, " +
                        "    (SELECT ctov.tipoOrdenVenta FROM cTipoOrdenVenta ctov WHERE ctov.idTipoOrdenVenta = tov.idTipoOrdenVenta) AS sTipoOrden, " +
                        "    (SELECT ci.idioma FROM cIdioma ci WHERE ci.idIdioma = idLenguaje) AS sIdioma " +
                        "FROM " +
                        "    tOrdenVenta tov " +
                        "WHERE " +
                        "    tov.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + " " +
                        "    AND tov.idEstatus = 1 AND tov.separada = 1";
        // Arreglo de atributos a obtener
        string[] arrAtributos = new string[] { "iIdOrdenVenta", "iIdFolioTransitorio", "sMoneda", "dTipoCambio", "dTasaIva", "iIdOficina", "bTimbrada", "bDesglosarIva", "sTipoOrden", "sIdioma" };
        // Lista donde se van a guardar
        List<OrdenVenta> lstOrdenesVenta = new List<OrdenVenta>();
        // Se realiza la consulta
        objConexion.ejecutaRecuperaObjetoLista<OrdenVenta>(sQuery, arrAtributos, lstOrdenesVenta);
        // Se retorna la lista
        return lstOrdenesVenta;
    }

    /// <summary>
    /// Metodo para obtener una lista de las ordenes que ya se generaron anteriormente
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    /// <returns></returns>
    public List<OrdenVenta> fn_ObtenerOrdenesGeneradas(OrdenVenta objOrdenVenta)
    {
        // Instanciar clase de conexion
        Conexion objConexion = new Conexion();
        // Query para obtener las orden
        string sQuery = "SELECT " +
                        "    tov.idOrdenVenta AS iIdOrdenVenta, " +
                        "    " + objOrdenVenta.iIdFolioTransitorio + " AS iIdFolioTransitorio, " +
                        "    (SELECT cm.cveMoneda FROM cMoneda cm WHERE cm.idMoneda = tov.idMoneda) AS sMoneda, " +
                        "    tov.tipoCambio AS dTipoCambio, " +
                        "    ISNULL((SELECT ci.iva FROM cIva ci WHERE ci.idIva = tov.idIva), -1) AS dTasaIva, " +
                        "    tov.idOficina AS iIdOficina, " +
                        "    tov.timbrada AS bTimbrada, " +
                        "    1 AS bDesglosarIva, " +
                        "    (SELECT ctov.tipoOrdenVenta FROM cTipoOrdenVenta ctov WHERE ctov.idTipoOrdenVenta = tov.idTipoOrdenVenta) AS sTipoOrden, " +
                        "    (SELECT ci.idioma FROM cIdioma ci WHERE ci.idIdioma = idLenguaje) AS sIdioma " +
                        "FROM " +
                        "    tOrdenVenta tov " +
                        "WHERE " +
                        "    tov.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + " AND " +
                        "    tov.idEstatus = 1";
        // Arreglo de atributos a obtener
        string[] arrAtributos = new string[] { "iIdOrdenVenta", "iIdFolioTransitorio", "sMoneda", "dTipoCambio", "dTasaIva", "iIdOficina", "bTimbrada", "bDesglosarIva", "sTipoOrden", "sIdioma" };
        // Lista donde se van a guardar
        List<OrdenVenta> lstOrdenesVenta = new List<OrdenVenta>();
        // Se realiza la consulta
        objConexion.ejecutaRecuperaObjetoLista<OrdenVenta>(sQuery, arrAtributos, lstOrdenesVenta);
        // Se retorna la lista
        return lstOrdenesVenta;
    }

    /// <summary>
    /// Metodo para obtener datos de una orden de venta para
    /// posteriormente poderla generar 
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    /// <returns></returns>
    public OrdenVenta fn_ObtenerOrden(OrdenVenta objOrdenVenta)
    {
        // Instanciar clase de conexion
        Conexion objConexion = new Conexion();
        // Query para obtener las orden

        string sQuery = "SELECT " +
                        "    tov.idOrdenVenta AS iIdOrdenVenta, " +
                        "    tov.idFolioTransitorio AS iIdFolioTransitorio, " +
                        "    (SELECT cm.cveMoneda FROM cMoneda cm WHERE cm.idMoneda = tov.idMoneda) AS sMoneda, " +
                        "    tov.tipoCambio AS dTipoCambio, " +
                        "    tov.idIva AS iIdIva, " +
                        "    tov.idOficina AS iIdOficina, " +
                        "    tov.timbrada AS bTimbrada, " +
                        "    1 AS bDesglosarIva, " +
                        "    (SELECT ctov.tipoOrdenVenta FROM cTipoOrdenVenta ctov WHERE ctov.idTipoOrdenVenta = tov.idTipoOrdenVenta) AS sTipoOrden, " +
                        "    cid.idioma as sIdioma  " +
                        " FROM tOrdenVenta tov " +
                        " inner join cIdioma cid on tov.idLenguaje = cid.idIdioma " +
                        " WHERE tov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta;
        // Arreglo de atributos a obtener
        string[] arrAtributos = new string[] { "iIdOrdenVenta", "iIdFolioTransitorio", "sMoneda", "dTipoCambio", "iIdIva", "iIdOficina", "bTimbrada", "bDesglosarIva", "sTipoOrden", "sIdioma" };
        // Se realiza la consulta
        objConexion.ejecutaRecuperaObjeto<OrdenVenta>(sQuery, arrAtributos, objOrdenVenta);
        // Retorna
        return objOrdenVenta;
    }

    /// <summary>
    /// Metodo para generar el HTML de multiples ordenes de venta
    /// </summary>
    /// <param name="lstGenerar">Lista de las ordenes de venta a generar</param>
    /// <param name="lstItemsFiltrado">Lista de items para realizar filtrado</param>
    /// <param name="iTipoFiltrado">El tipo de filtrado que se va a utilizar</param>
    /// <returns></returns>
    public List<OrdenVenta> fn_GenerarOrdenes(List<OrdenVenta> lstGenerar, List<string> lstItemsFiltrado, int iTipoFiltrado)
    {
        // Iterar sobre la lista de ordenes de venta
        foreach (OrdenVenta objOrden in lstGenerar)
        {
            objOrden.lstItemsFiltrado = lstItemsFiltrado;
            objOrden.iTipoFiltrado = iTipoFiltrado;
            objOrden.fn_GenerarOrden(objOrden);
            objOrden.fn_GenerarHTML(objOrden);
        }
        return lstGenerar;
    }

    /// <summary>
    /// Metodo utilizado para eliminar una orden de venta,
    /// este metodo hace uso del procedimiento pa_VolverTarificar
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    public void fn_EliminarOrden(OrdenVenta objOrdenVenta)
    {
        // Verificar si se puede eliminar
        objOrdenVenta.fn_VerifiarEliminacion(objOrdenVenta);
        // Si ya se envio se retorna mensaje de error
        if (!objOrdenVenta.bEliminar)
        {
            objOrdenVenta.iResultado = 0;
            return;
        }
        //Instanciamos clase de conexión
        Conexion oConexion = new Conexion();
        //Generamos el SP
        string sRes = oConexion.generarSP("pa_VolverTarificar", 0);
        //Creamos arreglo para guardar resultado del store
        string[] sResOut;
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {
            //Agregamos parametros al sp
            oConexion.agregarParametroSP("@iIdOrdenVenta", System.Data.SqlDbType.Int, objOrdenVenta.iIdOrdenVenta.ToString());
            oConexion.agregarParametroSP("@iTipo", System.Data.SqlDbType.Int, objOrdenVenta.iTipoFiltrado.ToString());
		//Ejecutamos el procedimiento
            sResOut = oConexion.ejecutarProcOUTPUT_INT("@sResOut");
            if (sResOut[0] == "1")
            {
                //Se retorna el mensaje de éxito
                objOrdenVenta.iResultado = 1;
                objOrdenVenta.iIdFolioTransitorio = int.Parse(sResOut[1]);
            }
            else
            {
                //Se retorna mensaje de error
                objOrdenVenta.iResultado = 0;
            }
        }

        if (bAjusteDecimales)
        {   // Ejecuta el proceso para descontar montos de las Notas Crédito.
            NotaCredito oNotaCredito = new NotaCredito();
            oNotaCredito.fn_DescontarNotasCredito(objOrdenVenta.iIdOrdenVenta.ToString());
            // Ejecuta el proceso para validar los decimales de la orden de venta.
            OrdenVenta oOrdenVenta = new OrdenVenta();
            oOrdenVenta.fn_VerificarDecimalesOrdenVenta(objOrdenVenta.iIdOrdenVenta.ToString());
        }
    }

    /// <summary>
    /// Metodo para formar el dialogo de cancelacion de una orden de venta
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    public void fn_ObtenerDialogCancelar(OrdenVenta objOrdenVenta)
    {
        // Verifica si el usuario es encargado
        Conexion objConexion = new Conexion();
        string sQuery = "SELECT " +
                        "CASE WHEN EXISTS ( " +
                        "    SELECT * " +
                        "    FROM tUsuarios tu " +
                        "         JOIN " +
                        "         tUsuarioComitente tuc " +
                        "         ON tu.idUsuario = tuc.idUsuario " +
                        "         JOIN " +
                        "         tUsuarioComitenteRol tucr " +
                        "         ON tuc.idUsuarioComitente = tucr.idUsuarioComitente " +
                        "    WHERE " +
                        "        tucr.idRol = 9 " +
                        "        AND " +
                        "        tu.idUsuario = " + objOrdenVenta.iIdUsuario + " " +
                        ") THEN 1 ELSE 0 END";
        string[] arrRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        if (arrRes[0] == "1")
        {
            if (arrRes[1] == "1")
            {
                // Encargado
                objOrdenVenta.sDialog = "<label>Esta accion cancelará la orden de venta ¿Está seguro de querer continuar?</label>";
                objOrdenVenta.iResultado = 2;
            }
            else
            {
                // Usuario normal
                // Agregar combo seleccione encargado
                Utilerias objUtilerias = new Utilerias();
                objUtilerias.sNombre = "hslcEncargado";
                objUtilerias.sQuery = "SELECT DISTINCT tu.idUsuario, tu.nomUsuario + ' ' + tu.apPaterno + ' ' + tu.apMaterno " +
                                      "  FROM tUsuarios tu " +
                                      "       JOIN " +
                                      "       tUsuarioComitente tuc " +
                                      "       ON tu.idUsuario = tuc.idUsuario " +
                                      "       JOIN " +
                                      "       tUsuarioComitenteRol tucr " +
                                      "       ON tuc.idUsuarioComitente = tucr.idUsuarioComitente " +
                                      "  WHERE " +
                                      "      tucr.idRol = 9";
                objUtilerias.fn_GeneraCombobox(objUtilerias);

                objOrdenVenta.sDialog = "Selecciona encargado: " + objUtilerias.sContenido;
                objOrdenVenta.sDialog += "<br><br><label>Esta accion iniciará el proceso de cancelacion de la orden de venta ¿Está seguro de querer continuar?</label>";
                objOrdenVenta.iResultado = 1;
            }
        }
        else
        {
            // Error
            objOrdenVenta.iResultado = 0;
        }
    }

    /// <summary>
    /// Metodo utilizado para llamar al procedimiento que se encarga de descartar
    /// la cancelacion de una orden de venta
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    public void fn_DescartarCancelacion(OrdenVenta objOrdenVenta)
    {
        //Instanciamos clase de conexión
        Conexion oConexion = new Conexion();
        //Generamos el SP
        string sRes = oConexion.generarSP("pa_DescartarCancelacionOrden", 0);
        //Creamos arreglo para guardar resultado del store
        string[] sResOut;
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {
            //Agregamos parametros al sp
            oConexion.agregarParametroSP("@iIdOrdenVenta", System.Data.SqlDbType.Int, objOrdenVenta.iIdOrdenVenta.ToString());
            oConexion.agregarParametroSP("@iIdUsuario", System.Data.SqlDbType.Int, objOrdenVenta.iIdUsuario.ToString());
            //Ejecutamos el procedimiento
            sResOut = oConexion.ejecutarProcOUTPUT_INT("@sResOut");
            if (sResOut[0] != "0")
            {
                if (sResOut[0] == "1")
                {
                    // Se retorna el mensaje de éxito 
                    objOrdenVenta.iResultado = 1;
                }
                else
                {
                    // Se retorna mensaje de error
                    objOrdenVenta.iResultado = 0;
                }
            }
            else
            {
                //Se retorna mensaje de error
                objOrdenVenta.iResultado = 0;
            }
        }
    }

    /// <summary>
    /// Metodo utilizado para llamar al procedimiento almacenado que se encarga
    /// de cancelar una orden de venta
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    public void fn_CancelarOrden(OrdenVenta objOrdenVenta)
    {
        //Instanciamos clase de conexión
        Conexion oConexion = new Conexion();
        //Generamos el SP
        string sRes = oConexion.generarSP("pa_CancelarOrden", 0);
        //Creamos arreglo para guardar resultado del store
        string[] sResOut;
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {
            // Si no se tiene id de encargado, se autoasigna al mismo usuario
            if (objOrdenVenta.iIdEncargado == 0)
                objOrdenVenta.iIdEncargado = iIdUsuario;
            //Agregamos parametros al sp
            oConexion.agregarParametroSP("@iIdOrdenVenta", System.Data.SqlDbType.Int, objOrdenVenta.iIdOrdenVenta.ToString());
            oConexion.agregarParametroSP("@iIdUsuario", System.Data.SqlDbType.Int, objOrdenVenta.iIdUsuario.ToString());
            oConexion.agregarParametroSP("@iIdEncargado", System.Data.SqlDbType.Int, objOrdenVenta.iIdEncargado.ToString());
            //Ejecutamos el procedimiento
            sResOut = oConexion.ejecutarProcOUTPUT_INT("@sResOut");
            if (sResOut[0] != "0")
            {
                if (sResOut[0] == "1")
                {
                    // Se retorna el mensaje de éxito proceso cancelacion
                    objOrdenVenta.iResultado = 1;
                    // Obtener el correo del encargado
                    string sQuery = "SELECT tu.correoElectronico " +
                                    "FROM tUsuarios tu " +
                                    "WHERE tu.idUsuario = " + objOrdenVenta.iIdEncargado + " ";
                    List<string> lstRes = oConexion.ejecutarConsultaRegistroMultiples(sQuery);
                    string sCorreo = lstRes[1];
                    if (lstRes[0] != "1")
                    {
                        //Se retorna mensaje de error
                        objOrdenVenta.iResultado = 0;
                        return;
                    }
                    sQuery = "SELECT tu.nomUsuario + ' ' + tu.apPaterno + ' ' + tu.apMaterno " +
                                    "FROM tUsuarios tu " +
                                    "WHERE tu.idUsuario = " + objOrdenVenta.iIdUsuario + " ";
                    lstRes = oConexion.ejecutarConsultaRegistroMultiples(sQuery);
                    string sUsuario = lstRes[1];
                    if (lstRes[0] != "1")
                    {
                        //Se retorna mensaje de error
                        objOrdenVenta.iResultado = 0;
                        return;
                    }
                    sQuery = "SELECT tov.folioOrdenVenta " +
                                    "FROM tOrdenVenta tov " +
                                    "WHERE tov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta;
                    lstRes = oConexion.ejecutarConsultaRegistroMultiples(sQuery);
                    string sFolioOrden = lstRes[1];
                    if (lstRes[0] != "1")
                    {
                        //Se retorna mensaje de error
                        objOrdenVenta.iResultado = 0;
                        return;
                    }
                    // Enviar correo
                    if (objOrdenVenta.iIdUsuario != objOrdenVenta.iIdEncargado)
                    {
                        // Enviar correo a encargado
                        Email objEmail = new Email("Solicitud cancelación orden de venta");
                        objEmail.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.Normal);
                        objEmail._AddTo(sCorreo);
                        string sHtml = "<html>";
                        sHtml += "<h2>Nueva solicitud cancelación de orden de venta</h2>";
                        sHtml += "El usuario \"" + sUsuario + "\" ha solicitado una cancelacion en la orden de venta \"" + sFolioOrden +
                            "\"<br> Ingrese al sistema para aprobarla o descartarla ";
                        sHtml += "</html>";
                        objEmail._AddBody(sHtml);
                        objEmail.sendMail();
                        objOrdenVenta.iResultado = 1;
                    }
                    else
                    {
                        //Se retorna el mensaje de éxito cancelacion
                        objOrdenVenta.iResultado = 2;
                    }
                }
                else
                {
                    //Se retorna el mensaje de éxito cancelacion
                    objOrdenVenta.iResultado = 2;
                }
            }
            else
            {
                //Se retorna mensaje de error
                objOrdenVenta.iResultado = 0;
            }
        }
    }

    /// <summary>
    /// Metodo usado para las validaciones de aquellos clientes que requieren de filtrado, 
    /// antes de realizarse un envio de una orden de venta se compara para saber si todas 
    /// las subreferencias involucradas en el folio transitorio ya coinciden con al menos una
    /// orden de venta
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    public void fn_PreEnviar(OrdenVenta objOrdenVenta)
    {
        // Instanciar clase de conexion
        Conexion objConexion = new Conexion();
        // Arreglo de clientes que se van a validar con este metodo
        int[] arrClientes = new int[] { 996 };
        // Query para obtener las orden
        string sQuery = "SELECT CASE WHEN COUNT(*) > 0 AND tft.idCliente IN (" + string.Join(",", arrClientes) + ") THEN " +
                        "                2 " +
                        "            ELSE " +
                        "                1 " +
                        "            END " +
                        "    FROM tFolioTransitorio tft " +
                        "         JOIN " +
                        "         tOrdenVenta tov " +
                        "         ON tft.idFolioTransitorio = tov.idFolioTransitorio " +
                        "         JOIN " +
                        "         tFolioTransitorioSubReferencia tfts " +
                        "         ON tft.idFolioTransitorio = tfts.idFolioTransitorio " +
                        "    WHERE " +
                        "        tfts.idSubReferencia NOT IN ( " +
                        "            SELECT DISTINCT tdov.idSubReferencia " +
                        "            FROM tDetalleOrdenVenta tdov " +
                        "            WHERE tdov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + " " +
                        "        ) AND tov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + " " +
                        "   GROUP BY tft.idCliente ";
        // Arreglo de atributos a obtener
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        // Verificar resultado
        if (sRes[0] == "1")
        {
            // Poner en iResultado
            objOrdenVenta.iResultado = sRes[1] == "" ? 1 : int.Parse(sRes[1]);
        }
        else
        {
            objOrdenVenta.iResultado = 0;
        }
    }

    /// <summary>
    /// Metodo utilizado para validar las condiciones en las cuales una orden de venta
    /// puede ser eliminada
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    public void fn_VerifiarEliminacion(OrdenVenta objOrdenVenta)
    {
        // Instanciar clase de conexion
        Conexion objConexion = new Conexion();
        // Creamos arreglo con las querys que queremos validar
        string[] arrQuerys = new string[]{
            // Query para validar el estatus de la orden de venta
            @"SELECT CASE WHEN idEstatus NOT IN (
                SELECT idEstatusOrdenVenta 
                FROM cEstatusOrdenVenta
                WHERE estatus IN (
                    'Enviada', 'Cerrada', 'Cancelada'
                ) 
             ) THEN 1 ELSE 0 END FROM tOrdenVenta 
             WHERE idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta
        };
        // Evaluamos las consultas de validacion
        int[] arrRes = objOrdenVenta.fn_ValidarEnvioQuerys(arrQuerys, objConexion);
        if (arrRes[0] == 1)
        {
            objOrdenVenta.bEliminar = true;
        }
        else
        {
            objOrdenVenta.bEliminar = false;
            if (arrRes[2] == 0)
                objOrdenVenta.sMensaje = "La orden ya ha sido enviada a SUN";
            else
                objOrdenVenta.sMensaje = "Hubo un error al validar el estatus de la orden de venta";
        }
    }

    /// <summary>
    /// Verifica si una orden cumple con todas las validaciones para ser enviada a SUN
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    public void fn_VerificarEnvio(OrdenVenta objOrdenVenta)
    {
        // Instanciar clase de conexion
        Conexion objConexion = new Conexion();
        // Creamos arreglo con las querys que queremos validar
        string[] arrQuerys = new string[]{
            // Query para validar el estatus de la orden de venta [0]
            @"SELECT CASE WHEN idEstatus IN (
                SELECT idEstatusOrdenVenta  
                FROM cEstatusOrdenVenta 
                WHERE estatus IN (
                    'Nuevo'
                ) 
             ) THEN 1 ELSE 0 END FROM tOrdenVenta 
             WHERE idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta,
            /*Query para validar las solicitudes de transferencia*/
            // Si todas las solicitudes cumplen se envia un 1
            @"SELECT 
	            CASE WHEN COUNT(*) = 0 THEN 1 ELSE 0 END
            FROM tOrdenVenta tov
	            JOIN tDetalleOrdenVenta tdov ON tov.idOrdenVenta = tdov.idOrdenVenta
	            JOIN tSolicitudTransferencia tst ON tst.idSubreferencia = tdov.idSubReferencia
	            JOIN cEstatusSolicitudTrans cest ON tst.idEstatusSolicitudTrans = cest.idEstatusSolicitudTrans
            WHERE cest.nomEstatusSolTransferencia IN ('ABIERTA','PENDIENTE POR PAGAR','PAGADA')
	            AND tov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta,
            // Query para validar las facturas [1]
            @"SELECT 
	            CASE WHEN COUNT(*) = 0 THEN 1 ELSE 0 END
            FROM tOrdenVenta tov
	             JOIN
	             tFolioTransitorioSubReferencia tfts
	             ON
	             tov.idFolioTransitorio = tfts.idFolioTransitorio
	             JOIN
	             tFactura tf
	             ON tfts.idSubReferencia = tf.idSubReferencia
	             JOIN
	             cEstatusFactura cef
	             ON tf.idEstatusFactura = cef.idEstatusFactura
            WHERE
	            cef.nomEstatusFactura NOT IN (
		            'En Proceso', 'Pagada', 'Saldos iniciales', 'Pago Corresponsal', 'Proceso Asignada', 'Pagada Asignada'
	            )
	            AND
	            tov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta,
            // Query para validar que las referencias se hallan enviado a SUN [2]
            @"SELECT 
	            CASE WHEN EXISTS (
		            SELECT *
		            FROM tDetalleOrdenVenta tdov
		            WHERE tdov.idOrdenVenta ='" + objOrdenVenta.iIdOrdenVenta + "' "+ 
			              @" AND tdov.idSubReferencia NOT IN (
				            SELECT tri.idSubReferencia
				            FROM tReferencia_ION tri
				            WHERE tri.ION_FLAG = 1
			              ) 
	            ) THEN 0 ELSE 1 END",
            // Query para validar que los pedimentos se hallan enviado a SUN [3]
            @"SELECT CASE WHEN COUNT(1) > 0 THEN 0 ELSE 1 END  
            FROM tDetalleOrdenVenta tdov
            inner join tSubReferencia tsr on tdov.idSubReferencia = tsr.idSubReferencia
            inner join (select tsr.idSubReferencia
			            from (select tsr.idSubReferencia, tsr.idAduana, tsr.idPatente, tsr.pedimento, tp.fechaPago, tsr.fechaAlta,
						            (substring(convert(varchar(4),year(isnull(tp.fechaPago, (isnull(tsr.fechaAlta,GETDATE()))))),3,2)+  
															            (select Substring(aduana,0,3) from cAduana cA where cA.idAduana = tsr.idAduana) + 
															            (select convert(varchar(5),Patente) from cpatente cp where cp.idpatente = tsr.idPatente) +
															            tsr.pedimento) as numPedimento
						            from  tSubReferencia tsr
						            left join tPedimento tp on tsr.idAduana = tp.idAduana
													            and tsr.idPatente = tp.idPatente
													            and tsr.pedimento = tp.pedimento
						            where tsr.idTipoReferencia NOT IN (35,47,51,30,38)
						            and idEstatusReferencia not in (6,12,13)
						            group by tsr.idSubReferencia, tsr.idAduana, tsr.idPatente, tsr.pedimento, tp.fechaPago, tsr.fechaAlta) as tsr
			            left join (select tpi.numPedimento
						            from tPedimento_ION tpi
						            where tpi.ION_FLAG = 1
						            group by tpi.numPedimento) as tpi 
				            on tsr.numPedimento = tpi.numPedimento 
						            WHERE tpi.numPedimento is null) tspe on tdov.idSubReferencia = tspe.idSubReferencia
            WHERE tdov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @"  
            AND tsr.idTipoReferencia NOT IN (12,35,47,51,30,37,38,36)"
            ,

        
            ////Query para validar si en la OV vienen Referencias de Tipo Corresponsal y si tienen por lo menos una factura de honorarios cargada
            @"select 
                    case when count(1)>0 then 0 else 1 end 
            from tOrdenVenta tov
            inner join tFolioTransitorio tft on tft.idFolioTransitorio=tov.idFolioTransitorio
            inner join tFolioTransitorioSubReferencia tfts on tft.idFolioTransitorio=tfts.idFolioTransitorio
            inner join tSubReferencia ts on ts.idSubReferencia=tfts.idSubReferencia
            left join tCliente tcl on tcl.idCliente = tft.idCliente
            where ts.idTipoReferencia=47 and 
            (select count(1) from tFactura where idSubReferencia=ts.idSubReferencia and honorarios=1)=0
            and tov.idTipoOrdenVenta=4
            and tcl.rfc <> 'FMO8304236C5'
            and tov.idOrdenVenta="+objOrdenVenta.iIdOrdenVenta,

            //Query para validar que la OV no este en 0 en el detalle de la Orden de Venta


            @"SELECT 
                CASE WHEN (SELECT COUNT(1) FROM tDetalleOrdenVenta dto WHERE dto.idOrdenVenta = tov.idOrdenVenta) < 1 THEN 0
                ELSE 1 end

                FROM tOrdenVenta tov
                WHERE tov.idOrdenVenta="+  objOrdenVenta.iIdOrdenVenta,

        };

        // Evaluamos las consultas de validacion
        int[] arrRes = objOrdenVenta.fn_ValidarEnvioQuerys(arrQuerys, objConexion);
        if (arrRes[0] == 1)
        {
            objOrdenVenta.bEnviar = true;
        }
        else
        {
            objOrdenVenta.bEnviar = false;

            // Segun la definicion del metodo de validar, arrRes[1] obtiene el indice del error y arrRes[2] si fue error o violacion de una validacion
            switch (arrRes[1])
            {
                case 0:
                    if (arrRes[2] == 0)
                        objOrdenVenta.sMensaje = "La orden ya ha sido enviada";
                    else
                        objOrdenVenta.sMensaje = "Hubo un error al obtener el estatus de la orden";
                    break;
                case 1:
                    if (arrRes[2] == 0)
                        objOrdenVenta.sMensaje = "Existe por lo menos una solicitud de transferencia que no ha sido comprobada en la orden de venta";
                    else
                        objOrdenVenta.sMensaje = "Hubo un error al obtener el estatus de las facturas";
                    break;
                case 2:
                    if (arrRes[2] == 0)
                        objOrdenVenta.sMensaje = "Existe por lo menos una factura que no ha sido enviada a SUN en la orden de venta";
                    else
                        objOrdenVenta.sMensaje = "Hubo un error al obtener el estatus de las facturas";
                    break;
                case 3:
                    if (arrRes[2] == 0)
                        objOrdenVenta.sMensaje = "Existe por lo menos una referencia que no ha sido enviada a SUN en la orden de venta";
                    else
                        objOrdenVenta.sMensaje = "Hubo un error al obtener el estatus de las referencias";
                    break;
                case 4:
                    if (arrRes[2] == 0)
                        objOrdenVenta.sMensaje = "Existe por lo menos un pedimento que no ha sido enviado a SUN en la orden de venta";
                    else
                        objOrdenVenta.sMensaje = "Hubo un error al obtener el estatus de los pedimentos";
                    break;

                case 5:
                    if (arrRes[2] == 0)
                        objOrdenVenta.sMensaje = "Existe por lo menos una referencia que no tiene facturas de Honorarios Corresponsal cargadas";
                    else
                        objOrdenVenta.sMensaje = "Hubo un error al obtener la cantidad de facturas de corresponsale";
                    break;

                case 6:
                    if (arrRes[2] == 0)
                        objOrdenVenta.sMensaje = "No se puede mandar una Orden de Venta en 0, favor de recalcular";
                    else
                        objOrdenVenta.sMensaje = "Hubo un error al obtener el detalle de la orden de venta";
                    break;

                default:
                    objOrdenVenta.sMensaje = "Ocurrio un error al validar la orden de venta para su envio";
                    break;
            }
        }
    }


    /// <summary>
    /// Obtiene un arreglo de querys de registro simple que retornen 1 para
    /// correcto y 0 para error, en caso de que todas las querys retornen 1
    /// se retorna true en caso contrario, si alguna falla se retorna false
    /// </summary>
    /// <param name="arrQuerys">Arreglo de querys</param>
    /// <param name="objConexion">Objeto conexion de la bd donde se va a validar</param>
    /// <returns>Arreglo donde el primer elemento indica si fue valido 
    /// ,el segundo indica el indice de la consulta donde fallo y el tercero
    /// indica si fue un error al validar o no</returns>
    private int[] fn_ValidarEnvioQuerys(string[] arrQuerys, Conexion objConexion)
    {
        for (int i = 0; i < arrQuerys.Length; i++)
        {
            string sQuery = arrQuerys[i];
            string[] sResConsulta = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (sResConsulta[0] == "0")
                return new int[] { 0, i, 1 };
            if (sResConsulta[1] == "0")
                return new int[] { 0, i, 0 };
        }
        return new int[] { 1, -1, 0 };
    }

    #endregion

    #region fn_ReenvioOVSS
    public void fn_ReenvioOVSS(OrdenVenta objOrdenVenta)
    {
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        //Se genera el Proc
        string sRes = objConexion.generarSP("pa_ReenvioOVSS", 0);
        //Se crea la variable de retorno
        string[] sResOut;
        //Se valida el Proc
        try
        {
            if (sRes == "1")
            {
                objConexion.agregarParametroSP("@iIdOrdenVenta", SqlDbType.Int, objOrdenVenta.iIdOrdenVenta.ToString());
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@sResOut");
                if (sResOut[1] == "1")
                {
                    objOrdenVenta.iResultado = 1;
                    objOrdenVenta.sMensaje = "Orden Venta Reenviada Correctamente";
                }
                else
                {
                    objOrdenVenta.iResultado = 0;
                    objOrdenVenta.sMensaje = "Ocurrió un error al enviar la Orden Venta";
                }
            }
        }
        catch (Exception ex)
        {
            objOrdenVenta.iResultado = 0;
            objOrdenVenta.sMensaje = "Ocurrió un error al enviar la Orden Venta";
        }
    }
    #endregion

    #region AJUSTAR DECIMALES OV
    /// <summary>
    /// Verificar si la oprden de venta requiere que se redonden los datos por servicio, aduana y pedimento.
    /// </summary>
    /// <param name="sIdOrdenVenta">Identificador de la Orden de Venta a evaluar.</param>
    /// <returns>Resultado, iResultado:1-Exito, 0-Error.</returns>
    public Resultado fn_VerificarDecimalesOrdenVenta(string sIdOrdenVenta)
    {
        Resultado oResultado = new Resultado();
        try
        {
            string[] aAtributos = new string[] { "iIdServicio", "iIdAduana ", "iIdPatente", "sPedimento", "dImporte", "dIVA", "dTotal", "dImporteConvertido", "iIdDOVPrimerRegistro" };
            string sQuery = @"select idServicio as iIdServicio, ts.idAduana as iIdAduana, ts.idPatente as iIdPatente, ts.pedimento as sPedimento,
                                SUM(importe) as dImporte, SUM(iva) as dIVA, SUM(total) as dTotal, SUM(importeConvertido) as dImporteConvertido,
                                (select top 1 idDetalleOrden 
                                    from tDetalleOrdenVenta t
                                    inner join tSubReferencia t2 on t.idSubReferencia = t2.idSubReferencia
                                    where t.idOrdenVenta = tdov.idOrdenVenta and t.idServicio = tdov.idServicio and t2.idAduana = ts.idAduana) as iIdDOVPrimerRegistro
                                from tDetalleOrdenVenta tdov
                                inner join tSubReferencia ts on tdov.idSubReferencia = ts.idSubReferencia
                                where idOrdenVenta = " + sIdOrdenVenta + @"
                                group by idOrdenVenta, idServicio, ts.idAduana, ts.idPatente, ts.pedimento
                                order by idOrdenVenta, idServicio, ts.idAduana, ts.idPatente, ts.pedimento";

            // Proceso registro a registro, el resultado es igual a redondear cada liena.
            //sQuery = @"select idServicio as iIdServicio, ts.idAduana as iIdAduana, ts.idPatente as iIdPatente, ts.pedimento as sPedimento,
            //            importe as dImporte, iva as dIVA, total as dTotal, importeConvertido as dImporteConvertido,
            //            idDetalleOrden as iIdDOVPrimerRegistro
            //            from tDetalleOrdenVenta tdov
            //            inner join tSubReferencia ts on tdov.idSubReferencia = ts.idSubReferencia
            //            where idOrdenVenta = " + sIdOrdenVenta + @"
            //            order by idOrdenVenta, idServicio, ts.idAduana, ts.idPatente, ts.pedimento";

            List<DetalleOrdenVenta> lstDetalleOV = new List<DetalleOrdenVenta>();
            Conexion oConexion = new Conexion();
            oConexion.ejecutaRecuperaObjetoLista(sQuery, aAtributos, lstDetalleOV);

            DataTable dtlAjusteDecimales = new DataTable();
            dtlAjusteDecimales.Columns.AddRange(new DataColumn[]{
                new DataColumn("iIdOrdenVenta", typeof(int)),
                new DataColumn("dImporteD", typeof(decimal)),
                new DataColumn("dIVAD", typeof(decimal)),
                new DataColumn("dTotalD", typeof(decimal)),
                new DataColumn("dImporteConvertidoD", typeof(decimal))
            });

            foreach (DetalleOrdenVenta oDetalleOV in lstDetalleOV)
            {
                decimal dImporteR = 0;
                decimal dIVAR = 0;
                decimal dTotalR = 0;
                decimal dImporteConvertidoR = 0;

                decimal dImporteD = 0;
                decimal dIVAD = 0;
                decimal dTotalD = 0;
                decimal dImporteConvertidoD = 0;

                dImporteR = decimal.Round(oDetalleOV.dImporte, 2);
                dIVAR = decimal.Round(oDetalleOV.dIVA, 2);
                dTotalR = decimal.Round(oDetalleOV.dTotal, 2);
                dImporteConvertidoR = decimal.Round(oDetalleOV.dImporteConvertido, 2);

                dImporteD = dImporteR - oDetalleOV.dImporte;
                dIVAD = dIVAR - oDetalleOV.dIVA;
                dTotalD = dTotalR - oDetalleOV.dTotal;
                dImporteConvertidoD = dImporteConvertidoR - oDetalleOV.dImporteConvertido;

                if (dImporteD != 0 || dIVAD != 0 || dTotalD != 0 || dImporteConvertidoD != 0)
                {
                    dtlAjusteDecimales.Rows.Add(
                        oDetalleOV.iIdDOVPrimerRegistro,
                        dImporteD,// + oDetalleOV.dImporte,
                        dIVAD,// + oDetalleOV.dIVA,
                        dTotalD,// + oDetalleOV.dTotal,
                        dImporteConvertidoD// + oDetalleOV.dImporteConvertido
                        );
                }
            }
            if (dtlAjusteDecimales.Rows.Count > 0)
            {
                // Enviar datatble a base de datos.
                #region EJECUTAR PROCEDIMIENTO
                // Establece conexión con Procedimiento.
                string sRes = oConexion.generarSP("pa_AjustarDecimalesOV", 0);
                // Variable obtener resultado del procedimiento.
                string[] sResOut;
                // Si el procedimiento esta disponible regresa 1.
                if (sRes == "1")
                {
                    // Agrega parámetros al procedimiento.
                    oConexion.agregarParametroSPTabla("@tAjusteDecimalesOV", dtlAjusteDecimales);
                    //Ejecutamos el procedimiento
                    sResOut = oConexion.ejecutarProcOUTPUT_INT("@sResOut");
                    if (sResOut[0] != "0")
                    {
                        if (sResOut[1] == "1")
                        {
                            oResultado.iResultado = 1;
                        }
                        else
                        {
                            // El procedimiento regreso resultado de error 
                            oResultado.iResultado = 0;
                        }
                    }
                    else
                    {
                        // No se logro ejectar el procedimiento.
                        oResultado.iResultado = 0;
                    }
                }
                else
                {
                    // El procedimiento no esta disponible.
                    oResultado.iResultado = 0;
                }
                #endregion
            }
        }
        catch (Exception ex)
        {
            oResultado.iResultado = 0;
            oResultado.sMensaje = ex.Message;
        }
        return oResultado;
    }
    #endregion

    #region CREAR FACTURA TIMBRADOR
    /// <summary>
    /// Permite realizar el regisro de la factura final para las Ordenes de Venta que son de Gastos/Impuesto/Gastos Impuesto y que no son timbradas.
    /// </summary>
    /// <param name="oOrdenVenta">Datos para geenerar la Factura de la Orden de Venta.</param>
    /// <returns>Resultado, iResultado: 1 - Exito, 0 - Error.</returns>
    public Resultado fn_CrearFacturaTimbrador(OrdenVenta oOrdenVenta, bool bRefacturar = false)
    {
        Resultado oResultado = new Resultado();
        try
        {
            Conexion oConexion = new Conexion();
            if (!bRefacturar)
            {
                oOrdenVenta.fn_ActualizarCuentaGastos(oOrdenVenta.iIdOrdenVenta, oOrdenVenta.sTipoOrden);
            }
            oOrdenVenta.fn_GenerarOrdenPDF(oOrdenVenta, true, bRefacturar);
            byte[] aArchivo = null;
            using (FileStream oArchivo = new FileStream(oOrdenVenta.sRuta, FileMode.Open, FileAccess.Read))
            {
                aArchivo = System.IO.File.ReadAllBytes(oOrdenVenta.sRuta);
                oArchivo.Read(aArchivo, 0, Convert.ToInt32(aArchivo.Length));
                oArchivo.Close();
            }
            string sArchivoPDF = Convert.ToBase64String(aArchivo);
            string sFolioFactura = oOrdenVenta.sCuentaGastos.Replace('/', '-');
            string sSerie = sFolioFactura.Substring(0, 3);
            string sFolio = sFolioFactura.Substring(3, sFolioFactura.Length - 3);
            string sRFCProveedor = "NGL0712111M2";
            string sNombreProveedor = "NAD GLOBAL, S.A. DE C.V.";
            string sMetodoPagoOV = oOrdenVenta.sMetodoPago;
            string sPais = "MEX";
            string sTipoPago = "99";
            string sFormaPago = "99";
            string sArregloServicios = "";

            //FORMAT(tov.fechaAlta,'yyyy-MM-dd hh:mm:sss'),
            string sQuery = @"select folioOrdenVenta, dbo.fn_OrganizarFecha('" + oOrdenVenta.sFecha + @"'),
                            tc.rfc, tc.nomCliente, 
                            sum(tdov.total) as monto,sum(tdov.iva) as ivaTotal,sum(tdov.retencion) as retencionTotal,sum(tdov.importe) as subtotal,
                            --case when cm.cveMoneda = 'MXN' then sum(tdov.total) else sum(tdov.total * tov.tipoCambio) end as monto,
                            --case when cm.cveMoneda = 'MXN' then sum(tdov.iva) else sum(tdov.iva * tov.tipoCambio) end as ivaTotal,
                            --case when cm.cveMoneda = 'MXN' then sum(tdov.retencion) else sum(tdov.retencion * tov.tipoCambio) end as retencionTotal,
                            --case when cm.cveMoneda = 'MXN' then sum(tdov.importe) else sum(tdov.importe * tov.tipoCambio) end as subtotal,
                            cm.cveMoneda
                            from tOrdenVenta tov
                            inner join tDetalleOrdenVenta tdov on tov.idOrdenVenta = tdov.idOrdenVenta
                            inner join tFolioTransitorio tf on tov.idFolioTransitorio = tf.idFolioTransitorio
                            inner join tCliente tc on tf.idCliente = tc.idCliente
                            inner join cMoneda cm on tov.idMoneda = cm.idMoneda
                            where tov.idOrdenVenta = " + oOrdenVenta.iIdOrdenVenta + @"
                            group by folioOrdenVenta, tov.fechaAlta, tc.rfc, tc.nomCliente, cm.cveMoneda";
            List<string> lstDatosFactura = oConexion.ejecutarConsultaRegistroMultiples(sQuery);

            //Obtener Servicio 
            string sQueryServicios = @"select cs.descripcion as [Concepto], 
                                        cs.cveSunServicio as [Servicio],
                                        0 as [ISR],
                                        SUM(importe / cantidad) as [Valor Unitario],
                                        SUM(cantidad) as [Cantidad],
                                        SUM(tdov.iva) as [IVA],
                                        SUM(tdov.retencion) as [Retencion], 
                                        SUM(importe) as [Importe],
                                        SUM(total) as [Total]
                                        from tDetalleOrdenVenta tdov
                                        inner join cServicio cs on tdov.idServicio = cs.idServicio
                                        where idOrdenVenta = " + oOrdenVenta.iIdOrdenVenta + @"
                                        group by cs.descripcion, cs.cveSunServicio";

            List<string> lstServiciosFactura = oConexion.ejecutarConsultaRegistroMultiples(sQueryServicios);
            List<string> lstServicios = new List<string>();
            for (int i = 1; lstServiciosFactura.Count > i; i = i + 9)
            {
                List<string> lstDatosServicio = new List<string>();
                lstDatosServicio.Add(lstServiciosFactura[i]);
                lstDatosServicio.Add(lstServiciosFactura[i + 1]);
                lstDatosServicio.Add(lstServiciosFactura[i + 2]);
                lstDatosServicio.Add(lstServiciosFactura[i + 3]);
                lstDatosServicio.Add(lstServiciosFactura[i + 4]);
                lstDatosServicio.Add(lstServiciosFactura[i + 5]);
                lstDatosServicio.Add(lstServiciosFactura[i + 6]);
                lstDatosServicio.Add(lstServiciosFactura[i + 7]);
                lstDatosServicio.Add(lstServiciosFactura[i + 8]);
                string sDatosServicio = "";
                sDatosServicio = String.Join(",", lstDatosServicio);
                lstServicios.Add(sDatosServicio);
            }
            sArregloServicios += String.Join("|", lstServicios);

            string sInsert = @"if exists(select idFacturaTimbrador from tFacturaTimbrador where folioOVNADSI = '" + lstDatosFactura[1] + @"')
                        begin
                            update tFacturaTimbrador set noFactura = '" + sFolio + "', noSerie = '" + sSerie + "', UUID = '" + sSerie + sFolio + "',fechaFactura = '" + lstDatosFactura[2] + @"',
                                                            rfcProveedor = '" + sRFCProveedor + "', nombreProveedor = '" + sNombreProveedor + "', rfcCliente = '" + lstDatosFactura[3] + "', nombreCliente = '" + lstDatosFactura[4] + @"',
                                                            monto = " + lstDatosFactura[5] + ", ivaTotal = " + lstDatosFactura[6] + ", retencionTotal = " + lstDatosFactura[7] + ",subtotal = " + lstDatosFactura[8] + ",moneda = '" + lstDatosFactura[9] + @"',
                                                            pais = '" + sPais + "',tipoPago = '" + sTipoPago + "',formaPago = '" + sFormaPago + "',metodoPago = '" + sMetodoPagoOV + @"',
                                                            arrServicios = '" + sArregloServicios + "', FECHA_INV = GETDATE(), cadenaPDF = '" + sArchivoPDF + @"'
                            where folioOVNADSI = '" + lstDatosFactura[1] + @"'
                        end
                        else
                        begin
                            insert into tFacturaTimbrador
                            (folioOVNADSI, folioOrdenVentaSS, noFactura, noSerie, UUID, fechaFactura,
                            rfcProveedor, nombreProveedor, rfcCliente, nombreCliente,
                            monto, ivaTotal, retencionTotal, subtotal, moneda,
                            pais, tipoPago, formaPago, metodoPago,
                            arrServicios, FECHA_INV, cadenaPDF)
                            values('" + lstDatosFactura[1] + "', '" + lstDatosFactura[1] + "', '" + sFolio + @"', '" + sSerie + "', '" + sSerie + sFolio + "', '" + lstDatosFactura[2] + @"',
                            '" + sRFCProveedor + "', '" + sNombreProveedor + "', '" + lstDatosFactura[3] + "', '" + lstDatosFactura[4] + @"',
                            " + lstDatosFactura[5] + ", " + lstDatosFactura[6] + ", " + lstDatosFactura[7] + ", " + lstDatosFactura[8] + ", '" + lstDatosFactura[9] + @"',
                            '" + sPais + @"', " + sTipoPago + @", " + sFormaPago + @", '" + sMetodoPagoOV + @"',
                            '" + sArregloServicios + @"', GETDATE(), '" + sArchivoPDF + @"')
                        end";

            string[] aResultado = oConexion.ejecutarConsultaRegistroSimple(sInsert);

            if (aResultado[0] == "1")
            {
                oResultado.iResultado = 1;
                oResultado.sMensaje = "Registro exitoso.";

                if (bRefacturar)
                {
                    // Eliminar registro de archivo para remplazar.
                    string sDelete = @"Delete from tArchivosFacturaTimbrador 
	                                    where idFacturaTimbrador in (select idFacturaTimbrador
								                                    from tFacturaTimbrador 
								                                    where folioOVNADSI = '" + lstDatosFactura[1] + @"')";
                    aResultado = oConexion.ejecutarConsultaRegistroSimple(sDelete);

                    if (aResultado[0] == "1")
                    {
                        oResultado.iResultado = 1;
                        oResultado.sMensaje = "Registro exitoso.";
                    }
                    else
                    {
                        oResultado.iResultado = 0;
                        oResultado.sMensaje = "Ocurrio un error al regstrar la factura.";
                    }
                }
            }
            else
            {
                oResultado.iResultado = 0;
                oResultado.sMensaje = "Ocurrio un error al regstrar la factura.";
            }

        }
        catch (Exception ex)
        {
            oResultado.iResultado = 0;
            oResultado.sMensaje = ex.Message;
        }
        return oResultado;
    }
    #endregion

    #region VERIFICAR DIVIDIR ORDEN VENTA
    public List<int> VerificarDividirOrdenVenta(int iIdOrdenVenta)
    {
        List<int> lstOrdenesVenta = new List<int>();
        Conexion oConexion = new Conexion();
        Resultado oResultado = new Resultado();
        // Enviar datatble a base de datos.
        #region EJECUTAR PROCEDIMIENTO
        // Establece conexión con Procedimiento.
        string sRes = oConexion.generarSP("pa_DividirOrdenVenta", 0);
        // Variable obtener resultado del procedimiento.
        string[] sResOut;
        // Si el procedimiento esta disponible regresa 1.
        if (sRes == "1")
        {
            // Agrega parámetros al procedimiento.
            oConexion.agregarParametroSP("@iIdOrdenVenta", SqlDbType.Int, iIdOrdenVenta.ToString());
            //Ejecutamos el procedimiento
            sResOut = oConexion.ejecutarProcOUTPUT_INT("@sResOut");
            if (sResOut[0] != "0")
            {
                if (sResOut[1] == "1")
                {
                    oResultado.iResultado = 1;
                }
                else
                {
                    // El procedimiento regreso resultado de error 
                    oResultado.iResultado = 0;
                }
            }
            else
            {
                // No se logro ejectar el procedimiento.
                oResultado.iResultado = 0;
            }
        }
        else
        {
            // El procedimiento no esta disponible.
            oResultado.iResultado = 0;
        }
        #endregion

        string sQuery = @"select idOrdenVentaDerivada 
                            from tOrdenVentaEnlazada
                            where idOrdenVentaOriginal = " + iIdOrdenVenta + @"
                            group by idOrdenVentaDerivada";
        List<string> lstIdOV = oConexion.ejecutarConsultaRegistroMultiples(sQuery);
        lstIdOV.RemoveAt(0);
        foreach (string sId in lstIdOV)
        {
            lstOrdenesVenta.Add(int.Parse(sId));
        }

        // Si no de ha dividio la orden no tendra datos en la lista de Ordenes por lo que se debe enviar la Orden Original, de lo contrario la orden de Venta original no se envia.
        if (lstOrdenesVenta.Count() == 0)
        {
            lstOrdenesVenta.Add(iIdOrdenVenta);
        }

        return lstOrdenesVenta;
    }
    #endregion

    #region VERIFICAR ES TIMBRADA
    public bool fn_VerificarEsTimbrada(int iIdOrdenVenta)
    {
        bool bEsTimbrada = false;
        Conexion oConexion = new Conexion();
        string sQuery = "select timbrada from tOrdenVenta where idOrdenVenta = " + iIdOrdenVenta;
        string[] aResultadoTimbrada = oConexion.ejecutarConsultaRegistroSimple(sQuery);

        if (aResultadoTimbrada[1].ToString() == "True")
        {
            bEsTimbrada = true;
        }

        return bEsTimbrada;
    }
    #endregion

    #region VERIFICAR ES GASTO / IMPUESTO CONSULTORIA
    public bool fn_VerificarEsGIConsultoria(int iIdOrdenVenta)
    {
        bool bEsGastosImpuestoConsultoria = false;
        Conexion oConexion = new Conexion();
        string sQuery = @"select case when COUNT(1) > 0 then 1 else 0 end bEsGastosImpuestoConsultoria
                            from tOrdenVenta
                            where idTipoOrdenVenta = 7 and idOrdenVenta = " + iIdOrdenVenta + @"
                            and LEFT(folioOrdenVenta, 3) in (select codigoOV from cTipoOrdenVenta where tipoOrdenVenta in ('G', 'I', 'GI'))";
        string[] aResultadoCGI = oConexion.ejecutarConsultaRegistroSimple(sQuery);

        if (aResultadoCGI[1].ToString() == "1")
        {
            bEsGastosImpuestoConsultoria = true;
        }

        bEsGastosImpuestoConsultoria = false; // ENVIA FALSO HASTA QUE SE VALIDE EL PROCESO PARA LAS ORDENES DE VENTA DE CONSULTORIA.

        return bEsGastosImpuestoConsultoria;
    }
    #endregion

    #region ACTUALIZAR ESTATUS ORDEN VENTA
    public bool fn_ActualzarEstatusOrdenVenta(int iIdOrdenVenta, int iIdEstatus)
    {
        bool bEjecutado = false;
        string sFolioSun = "";
        if (iIdEstatus == 2)
        {
            sFolioSun = " , folioSun = 'No recibido' ";
        }
        string sUpdate = "update tOrdenVenta set idEstatus = " + iIdEstatus + sFolioSun + " where idOrdenVenta = " + iIdOrdenVenta;
        Conexion oConexion = new Conexion();

        string[] aResultado = oConexion.ejecutarConsultaRegistroSimple(sUpdate);

        if (aResultado[0] == "1")
        {
            bEjecutado = true;
        }
        return bEjecutado;
    }
    #endregion

    #region CERRAR ORDEN VENTA
    /// <summary>
    /// Permite cerrar una Orden de venta cuando la factura final para las Ordenes de Venta que son de Gastos/Impuesto/Gastos Impuesto y que no son timbradas.
    /// </summary>
    /// <param name="oOrdenVenta">Datos para geenerar la Factura de la Orden de Venta.</param>
    /// <returns>Resultado, iResultado: 1 - Exito, 0 - Error.</returns>
    public Resultado fn_CerrarOrdenVenta(int iIdOrdenVenta, string sTipoOrden, int iIdUsuario)
    {
        Resultado oResultado = new Resultado();
        try
        {
            Conexion oConexion = new Conexion();

            if (String.IsNullOrEmpty(sTipoOrden) || String.IsNullOrWhiteSpace(sTipoOrden))
            { // Obtiene el tipo de Orden. 

                string sQuery = @"select cto.tipoOrdenVenta
                                    from tOrdenVenta tov
                                    inner join cTipoOrdenVenta cto on tov.idTipoOrdenVenta = cto.idTipoOrdenVenta
                                    where tov.idOrdenVenta = " + iIdOrdenVenta;

                string[] aResultado = oConexion.ejecutarConsultaRegistroSimple(sQuery);
                sTipoOrden = aResultado[1];
            }

            // Cuando la Orden de Venta es tipo Gastos, Impuestos o Gastos Impuestos y 
            // Realiza el proceso para cerrar la orden como "Cerrada Pendiente Copntabilizar" hasta que llegue el cierre desde SS.
            if ((sTipoOrden == "G" || sTipoOrden == "I" || sTipoOrden == "GI" || (fn_VerificarEsGIConsultoria(iIdOrdenVenta))) && !fn_VerificarEsTimbrada(iIdOrdenVenta))
            {
                // Enviar datatble a base de datos.
                #region EJECUTAR PROCEDIMIENTO
                // Establece conexión con Procedimiento.
                string sRes = oConexion.generarSP("pa_CerrarOrdenVenta", 0);
                // Variable obtener resultado del procedimiento.
                string[] sResOut;
                // Si el procedimiento esta disponible regresa 1.
                if (sRes == "1")
                {
                    // Agrega parámetros al procedimiento.
                    oConexion.agregarParametroSP("@iIdUsuario", SqlDbType.Int, iIdUsuario.ToString());
                    oConexion.agregarParametroSP("@iIdOrdenVenta", SqlDbType.Int, iIdOrdenVenta.ToString());
                    //Ejecutamos el procedimiento
                    sResOut = oConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[0] != "0")
                    {
                        if (sResOut[1] == "1")
                        {
                            oResultado.iResultado = 1;
                            oResultado.sMensaje = "Orden Venta Cerrada";
                        }
                        else
                        {
                            // El procedimiento regreso resultado de error 
                            oResultado.iResultado = 0;
                            oResultado.sMensaje = "El procedimiento regreso resultado de error";
                        }
                    }
                    else
                    {
                        // No se logro ejectar el procedimiento.
                        oResultado.iResultado = 0;
                        oResultado.sMensaje = "No se logro ejectar el procedimiento.";
                    }
                }
                else
                {
                    // El procedimiento no esta disponible.
                    oResultado.iResultado = 0;
                    oResultado.sMensaje = "El procedimiento no esta disponible.";
                }
                #endregion
            }
            else
            {
                oResultado.iResultado = 1;
                oResultado.sMensaje = "Orden Venta No aplica proceso.";
            }
        }
        catch (Exception ex)
        {
            oResultado.iResultado = 0;
            oResultado.sMensaje = ex.Message;
        }
        return oResultado;
    }
    #endregion

    #region ACTUALIZAR CUENTA DE GASTOS TERCEROS NO TIMBRADOS.
    /// <summary>
    /// Permite cerrar una Orden de venta cuando la factura final para las Ordenes de Venta que son de Gastos/Impuesto/Gastos Impuesto y que no son timbradas.
    /// </summary>
    /// <param name="iIdOrdenVenta">Identificador de la Orden</param>
    /// <param name="sTipoOrden">Tipo de la Orden</param>
    /// <returns>Resultado, iResultado: 1 - Exito, 0 - Error.</returns>
    public Resultado fn_ActualizarCuentaGastos(int iIdOrdenVenta, string sTipoOrden)
    {
        Resultado oResultado = new Resultado();
        try
        {
            Conexion oConexion = new Conexion();
            // Cuando la Orden de Venta es tipo Gastos, Impuestos o Gastos Impuestos y 
            // Realiza el proceso para cerrar la orden como "Cerrada Pendiente Copntabilizar" hasta que llegue el cierre desde SS.
            if ((sTipoOrden == "G" || sTipoOrden == "I" || sTipoOrden == "GI" || (fn_VerificarEsGIConsultoria(iIdOrdenVenta))) && !fn_VerificarEsTimbrada(iIdOrdenVenta))
            {
                // Enviar datatble a base de datos.
                #region EJECUTAR PROCEDIMIENTO
                // Establece conexión con Procedimiento.
                string sRes = oConexion.generarSP("pa_ActualizarCuentaGastos", 0);
                // Variable obtener resultado del procedimiento.
                string[] sResOut;
                // Si el procedimiento esta disponible regresa 1.
                if (sRes == "1")
                {
                    // Agrega parámetros al procedimiento.
                    oConexion.agregarParametroSP("@idOrdenVenta", SqlDbType.Int, iIdOrdenVenta.ToString());
                    //Ejecutamos el procedimiento
                    sResOut = oConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[0] != "0")
                    {
                        if (sResOut[1] == "1")
                        {
                            oResultado.iResultado = 1;
                            oResultado.sMensaje = "Orden Venta Cerrada";
                        }
                        else
                        {
                            // El procedimiento regreso resultado de error 
                            oResultado.iResultado = 0;
                            oResultado.sMensaje = "El procedimiento regreso resultado de error";
                        }
                    }
                    else
                    {
                        // No se logro ejectar el procedimiento.
                        oResultado.iResultado = 0;
                        oResultado.sMensaje = "No se logro ejectar el procedimiento.";
                    }
                }
                else
                {
                    // El procedimiento no esta disponible.
                    oResultado.iResultado = 0;
                    oResultado.sMensaje = "El procedimiento no esta disponible.";
                }
                #endregion
            }
            else
            {
                oResultado.iResultado = 1;
                oResultado.sMensaje = "Orden Venta No aplica proceso.";
            }
        }
        catch (Exception ex)
        {
            oResultado.iResultado = 0;
            oResultado.sMensaje = ex.Message;
        }
        return oResultado;
    }
    #endregion

    #region VERIFICAR ORDENES DIVIDIDAS
    /// <summary>
    /// Permite identificar cuando se debe volver a generar una orden de venta en el proceso dividida, ya sea por que se elimino o cancelo solo una de las ordenes.
    /// </summary>
    /// <param name="iIdFolioTransitorio">Identificador del Folio Transitorio</param>
    /// <param name="sTipoOrdenVenta">Tipo de Orden de Venta a Verificar - Por el momento solo aplica a Gastos pero se puede indicar el necesario.</param>
    /// <returns>Lista de Las Ordenes que deben ser agregadas a la lista para generarlas.</returns>
    public List<OrdenVenta> fn_VertificarOrdenesDividias(int iIdFolioTransitorio, string sTipoOrdenVenta)
    {
        List<OrdenVenta> lstOrdenVentaGenerar = new List<OrdenVenta>();
        try
        {
            List<string> lstEstatusOVGenerar = new List<string> { "Cancelada" };
            // Identificar ordenes de venta creadas.
            string[] aAtributos = new string[] {"iIdFolioTransitorio"," iIdOrdenVenta","iIdEstatusOV","sEstatusOV",
                                                "dTasaIva","sMoneda","dTipoCambio","bDesglosarIva",
                                                "iOficina","sTipoOrden","sIdioma","bTimbrada" };

            string sQuery = @"select tov.idFolioTransitorio as iIdFolioTransitorio, idOrdenVenta as iIdOrdenVenta, idEstatus as iIdEstatusOV, ceo.estatus as sEstatusOV,
                            convert(float,ci.iva)/100 as dTasaIva, cm.cveMoneda as sMoneda, tipoCambio as dTipoCambio, desglosarIva as bDesglosarIva, 
                            idOficina as iOficina, cto.tipoOrdenVenta as sTipoOrden, cid.idioma as sIdioma, timbrada as bTimbrada
                            from tOrdenVenta tov 
                            inner join cTipoOrdenVenta cto on tov.idTipoOrdenVenta = cto.idTipoOrdenVenta
                            inner join cIVA ci on tov.idIva = ci.idIva
                            inner join cEstatusOrdenVenta ceo on tov.idEstatus = ceo.idEstatusOrdenVenta
                            inner join cMoneda cm on tov.idMoneda = cm.idMoneda
                            inner join cIdioma cid on tov.idLenguaje = cid.idIdioma
                            where cto.tipoOrdenVenta = '" + sTipoOrdenVenta + "' and tov.idFolioTransitorio = " + iIdFolioTransitorio;

            List<OrdenVenta> lstOrdenVentaExistente = new List<OrdenVenta>();
            Conexion oConexion = new Conexion();
            oConexion.ejecutaRecuperaObjetoLista<OrdenVenta>(sQuery, aAtributos, lstOrdenVentaExistente);

            List<OrdenVenta> lstOrdenesGenerar = new List<OrdenVenta>();
            // Verificar si existen ordenes de venta creadas. - Si no hay el proceso termina, ya que no es necesario crearlas si el usuario no lo indica.
            if (lstOrdenVentaExistente.Count > 0)
            {
                // Identificar ordenes de Venta se deben crear al dividir la ov.
                OrdenVenta oOV = new OrdenVenta();
                oOV.iIdFolioTransitorio = lstOrdenVentaExistente[0].iIdFolioTransitorio;
                oOV.sMoneda = lstOrdenVentaExistente[0].sMoneda;
                oOV.dTipoCambio = lstOrdenVentaExistente[0].dTipoCambio;
                oOV.bDesglosarIva = lstOrdenVentaExistente[0].bDesglosarIva;
                oOV.iOficina = lstOrdenVentaExistente[0].iOficina;
                oOV.sTipoOrden = lstOrdenVentaExistente[0].sTipoOrden;
                oOV.sIdioma = lstOrdenVentaExistente[0].sIdioma;
                oOV.bTimbrada = lstOrdenVentaExistente[0].bTimbrada;
                lstOrdenesGenerar.AddRange(fn_DividirOrden(oOV));

                // Verifiar si existen ordenes de venta que se deben crear al dividir la ov. - Si no hay el proceso termina.
                if (lstOrdenesGenerar.Count() > 0)
                {
                    // Validar estatus de las ordenes creadas.
                    // Verifica si se encuentran creadas y no canceladas todas las ordenes necesarias.
                    foreach (OrdenVenta oOVGenerar in lstOrdenesGenerar)
                    {
                        OrdenVenta oOVExistente = new OrdenVenta();
                        oOVExistente = lstOrdenVentaExistente.Find(oOVE => oOVE.dTasaIva == oOVGenerar.dTasaIva);
                        if (oOVExistente != null)
                        {
                            // Verifica el estatus de las ordenes creadas, si son Canceladas, envia la orden para regenerarlas, de lo contrario no se generan.
                            if (lstEstatusOVGenerar.Contains(oOVExistente.sEstatusOV))
                            {
                                // La orden se debe volver a generar, Si el estatus no esta en la lista no se debe agregar.
                                lstOrdenVentaGenerar.Add(oOVGenerar);
                            }
                        }
                        else
                        {
                            // Falta orden venta - Si no esta se debe volver a generar.
                            lstOrdenVentaGenerar.Add(oOVGenerar);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            this.sMensaje = ex.Message;
            lstOrdenVentaGenerar.Clear();
        }
        return lstOrdenVentaGenerar;
    }
    #endregion

    #region INSERTAR HISTORICO DETALLE ORDEN VENTA
    /// <summary>
    /// Método para guardar historico de Detalle Orden Venta
    /// </summary>
    /// <param name="objOrden"></param>
    /// <returns></returns>
    public void fn_GuardarDatosHistoricoOrdenVenta(OrdenVenta objOrden)
    {
        try
        {

            //Se construye lista para los datos de detalle OV                                                                
            List<string> lstDetalleOrdenV = new List<string>();
            List<string> lstDatosOV = new List<string>();
            int iDetalleOrdenV = 0;

            //Se quita el ultimo caracter de la cadena
            string sDatosOV = objOrden.sDatosOV.TrimEnd('|');
            //Se llena la lista
            lstDetalleOrdenV = sDatosOV.Split('|').ToList();
            iDetalleOrdenV = lstDetalleOrdenV.Count();

            //Se valida que vengan datos
            if (sDatosOV != "")
            {
                //columnas de la tabla Orden Venta Detalle
                string[] arrColumnasDOV = new string[] { "idOrdenVenta", "cveServicio", "importe", "iva", "tasaIva", "retencion",
                "tasaRetencion", "totalMXN"};

                //Se crea tabla para guardar los datos de detalle OV y mandarlos a base de datos
                objOrden.dt_DetalleOrdenV = new DataTable();

                //Instancia clase utilerias
                Utilerias objUtilerias = new Utilerias();

                //Se construye la tabla de los datos de detalle OV
                objUtilerias.fn_GeneraDataTable(objOrden.dt_DetalleOrdenV, arrColumnasDOV);

                //Se recorre cada uno de los registros para obtener los datos
                for (int i = 0; i < iDetalleOrdenV; i++)
                {
                    //Se crea lista de Datos Servicios para guardar en la tabla
                    lstDatosOV = lstDetalleOrdenV[i].Split(']').ToList();

                    //se acomoda el formato de los datos
                    string sDato1 = lstDatosOV[1].Remove(0, 1);
                    string sDato2 = lstDatosOV[2].Remove(0, 1);
                    string sDato3 = lstDatosOV[3].TrimEnd('%');
                    string sDato4 = lstDatosOV[4].Remove(0, 1);
                    string sDato5 = lstDatosOV[5].TrimEnd('%');
                    string sDato6 = lstDatosOV[6].Remove(0, 1);


                    //Se agregan los servicios a la tabla que se almacenará en base de datos
                    objOrden.dt_DetalleOrdenV.Rows.Add(
                        objOrden.iIdOrdenVenta,
                        lstDatosOV[0], //DESCRIPCION SER
                        sDato1.Replace(",", ""), //IMPORTE
                        sDato2.Replace(",", ""), //IVA 
                        sDato3, //TASA IVA
                        sDato4.Replace(",", ""), //RETENCION
                        sDato5, //TASA RETENCION
                        sDato6.Replace(",", "") //TOTAL
                    );

                }

                //Se instancia la clase conexión 
                Conexion objConexion = new Conexion();
                //Se verifica existencia del SP
                string sRes = objConexion.generarSP("pa_GuardarHistoricoDetalleOrdenVenta", 0);
                string[] sResOut = new string[2];
                if (sRes == "1")
                {
                    try
                    {
                        //Se pasan los parametros del SP
                        objConexion.agregarParametroSPTabla("@tHDatosOV", objOrden.dt_DetalleOrdenV);


                        //Se ejecuta el SP
                        sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                        if (sResOut[0] == "1")
                        {
                            objOrden.iResultado = 1;
                        }
                        else
                        {
                            objOrden.iResultado = 0;
                        }
                    }
                    catch (Exception ex)
                    {
                        objOrden.iResultado = 0;
                    }
                }
                else
                {
                    objOrden.iResultado = 0;
                }
            }
            else
            {
                objOrden.iResultado = 0;
            }
        }
        catch (Exception ex)
        {
            // Se retorna el mensaje de éxito 
            objOrden.iResultado = 0;
        }
    }
    #endregion

    public void fn_VerificarAplicaGastoHonorario(OrdenVenta objOrdenVenta)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "iAplicaGH" };
        //Se crea la consulta
        string sQuery = @"select isnull(aplicaGH,0) AS iAplicaGH from tCliente where 
                        idCliente = (select idCliente from tFolioTransitorio where idFolioTransitorio= " + objOrdenVenta.iIdFolioTransitorio + ")";
        //Se ejecuta el método para obtener datos
        string sRes = objConexion.ejecutaRecuperaObjeto<OrdenVenta>(sQuery, arrAtributos, objOrdenVenta);
        //valida consulta
        if (sRes == "1")
        {
            //Se asigna el resultado éxito
            objOrdenVenta.iResultado = 1;
            objOrdenVenta.sMensaje = "Cliente consultado correctamente";
        }
        else
        {
            //Se asigna el resultado erro
            objOrdenVenta.iResultado = 0;
            objOrdenVenta.sMensaje = "Error al consulta los datos del cliente: " + sRes;
        }

    }

    /// <summary>
    /// Funcion para generar el PDF deacuerdo a Un folio trasitorio de acuerdo al referencia
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    public void fn_GenerarOrdenPDFMasiva(OrdenVenta objOrdenVenta)
    {
        try
        {
            // Se busca la informacion Base del archivo PDF
            objOrdenVenta.fn_ObtenerSectorEncabezado(objOrdenVenta);
            objOrdenVenta.fn_ObtenerSectorA(objOrdenVenta);
            objOrdenVenta.fn_ObtenerSectorB_Masiva(objOrdenVenta);
            objOrdenVenta.fn_ObtenerSectorC_Masiva(objOrdenVenta);
            objOrdenVenta.fn_ObtenerSectorD_Masiva(objOrdenVenta);
            objOrdenVenta.fn_GenerarSectorE(objOrdenVenta);
            objOrdenVenta.fn_ObtenerSectorF_Masiva(objOrdenVenta);

            bAplicaGastos = false;
            bAplicaImpuestos = false;
            bAplicaHonorarios = false;
            bAplicaTimbrado = false;
            // se valida que inforacion contable va a tener el PDF deacuerdo al tipo de orden
            switch (objOrdenVenta.sTipoOrden)
            {
                case "GI": // Gastos - Impuestos.
                    bAplicaGastos = true;
                    bAplicaImpuestos = true;
                    bAplicaTimbrado = true;
                    break;
                case "G": // Gastos.
                    bAplicaGastos = true;
                    bAplicaTimbrado = true;
                    break;
                case "I": // Impuestos.
                    bAplicaImpuestos = true;
                    bAplicaTimbrado = true;
                    break;

                case "H": // Honorarios.
                    bAplicaHonorarios = true;
                    break;
            }

            // se genera el Archivo pdf
            objOrdenVenta.fn_GenerarPDFOrdenVenta_Masiva(objOrdenVenta);

            // Retornar mensaje de exito
            objOrdenVenta.iResultado = 1;
        }
        catch (Exception e)
        {
            objOrdenVenta.sMarca = e.Message;
            objOrdenVenta.sMoneda = e.InnerException.ToString();
            objOrdenVenta.sNoExterior = e.StackTrace.ToString();
            objOrdenVenta.iResultado = 0;
        }
    }
    /// <summary>
    /// Funcion para generar el SectorB del PDF cuando se genera por referencia de forma masiva
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_ObtenerSectorB_Masiva(OrdenVenta objOrdenVenta)
    {
        // Instancia a la conexion
        Conexion objConexion = new Conexion();
        string sQuery = "";
        // Query para obtener la informacion
        if (objOrdenVenta.iIdOrdenVenta == 0)
        {
            sQuery = @"SELECT ts.refOperativa AS sRefOperativa, ts.refAdministrativa AS sRefAdministrativa, cto.tipoOperacion AS sTipoOperacion, ca.denominacion AS sAduana,
                            ca.aduana AS sClaveAduana, tsra.barco as sRecibidaPor, tsra.embarqueMaster AS sEmbarqueMaster, tsra.embarqueHouse AS sEmbarqueHouse 
                        FROM 
                            tSubReferencia ts 
                            left join tSubReferenciaAdicional tsra on ts.idSubReferencia = tsra.idSubReferencia
                        	left join cAduana ca on ca.idAduana=ts.idAduana
                        	left join cTipoOperacion cto on cto.idTipoOperacion = ts.idTipoOperacion 
                        WHERE ts.idSubReferencia in (" + objOrdenVenta.iIdSubreferencia + ");";
        }
        else
        {
            sQuery =
                "SELECT " +
                "    ts.refOperativa AS sRefOperativa, " +
                "    ts.refAdministrativa AS sRefAdministrativa," +
                "    (SELECT cto.tipoOperacion FROM cTipoOperacion cto WHERE idTipoOperacion = ts.idTipoOperacion) AS sTipoOperacion, " +
                "    (CASE WHEN " +
                "        (SELECT aduana FROM tOrdenVenta WHERE idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + ") IS NOT NULL " +
                "    THEN " +
                "        (SELECT DISTINCT aduana FROM tOrdenVenta WHERE idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + ") " +
                "    ELSE " +
                "        (SELECT DISTINCT ca.denominacion FROM cAduana ca WHERE idAduana = ts.idAduana) " +
                "    END) AS sAduana, " +
                "    (CASE WHEN " +
                "        (SELECT talonAdjunto FROM tOrdenVenta WHERE idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + ") IS NOT NULL " +
                "    THEN " +
                "        (SELECT talonAdjunto FROM tOrdenVenta WHERE idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + ") " +
                "    ELSE " +
                "        (SELECT ca.aduana FROM cAduana ca WHERE idAduana = ts.idAduana) " +
                "    END) AS sClaveAduana, " +
                "    tsra.barco as sRecibidaPor, tsra.embarqueMaster AS sEmbarqueMaster, tsra.embarqueHouse AS sEmbarqueHouse " +
                "FROM " +
                "    tSubReferencia ts " +
                "    left join tSubReferenciaAdicional tsra on ts.idSubReferencia = tsra.idSubReferencia " +
                "WHERE ts.idSubReferencia in (" + objOrdenVenta.iIdSubreferencia + ");";
        }

        // Se realiza la consulta
        objConexion.ejecutaRecuperaObjeto<OrdenVenta>(sQuery, new string[] { "sRefOperativa",
                                                                             "sRefAdministrativa",
                                                                             "sTipoOperacion",
                                                                             "sAduana",
                                                                             "sClaveAduana",
                                                                             "sRecibidaPor",
                                                                             "sEmbarqueMaster",
                                                                             "sEmbarqueHouse"}, objOrdenVenta); ;

        // Query obtener informacion relacionada a la orden de venta
        if (objOrdenVenta.iIdOrdenVenta == 0)
        {
            sQuery = @"select 'CTAPENDIENTE'as sCuentaGastos, FORMAT(GETDATE(), 'dd/MM/yyyy hh:mm:ss') as sFecha,
                    (select cof.codigo from cOficinaFacturacion cof where cof.idOficinaFacturacion='" + objOrdenVenta.iIdOficina + "') as sCodigoOficinaFacturacion," +
                    "'PENDIENTE' AS sFolioOrdenVenta";
        }
        else
        {
            sQuery = @"select case when cuentaGastos is null or cuentaGastos = '' 
                    then 'CTA' + 'PENDIENTE' else cuentaGastos end as sCuentaGastos,
                    FORMAT(GETDATE(), 'dd/MM/yyyy hh:mm:ss') as sFecha,
                    isnull(cof.codigo, '') as sCodigoOficinaFacturacion,
                    tov.folioOrdenVenta AS sFolioOrdenVenta
                    from tOrdenVenta tov
                    left join coficinafacturacion cof on tov.idOficina = cof.idOficinaFacturacion
                    WHERE tov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta;
        }
        // Se realiza la consulta
        objConexion.ejecutaRecuperaObjeto<OrdenVenta>(sQuery, new string[] { "sCuentaGastos",
                                                                             "sFecha",
                                                                             "sCodigoOficinaFacturacion",
                                                                             "sFolioOrdenVenta"}, objOrdenVenta);

    }
    /// <summary>
    /// Funcion para generar el SectorC del PDF cuando se genera por referencia de forma masiva
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_ObtenerSectorC_Masiva(OrdenVenta objOrdenVenta)
    {
        // Instancia a la conexion
        Conexion objConexion = new Conexion();

        // Query para obtener la informacion
        string sQuery =
               "SELECT DISTINCT " +
            "    (SELECT distinct observaciones FROM tOrdenVenta WHERE idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + ") AS sObservaciones, " +
            "    (CASE WHEN " +
            "            (SELECT pedimento FROM tOrdenVenta WHERE idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + ") IS NULL" +
            "        THEN " +
            "       RIGHT(YEAR(tsr.fechaAlta),2)+'-'+(SELECT LEFT(aduana,2) " +
            "       FROM cAduana " +
            "       WHERE idAduana = tp.idAduana) + " +
            "       '-' + " +
            "       (SELECT patente " +
            "       FROM cPatente " +
            "       WHERE idPatente = tp.idPatente) + " +
            "       '-' + " +
            "       tp.pedimento " +
            "      ELSE " +
            "            (SELECT pedimento FROM tOrdenVenta WHERE idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + ") " +
            "       END) AS sPedimento, " +
            "       ISNULL((SELECT cpf.nomPlanta FROM cPlantaFacturable cpf WHERE cpf.idPlantaFacturable = (SELECT tft.idPlanta FROM tFolioTransitorio tft WHERE tft.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + ")), 'NO APLICA') AS sPlantaDestino, " +
            "       tp.facturas AS sFacturas " +
            "FROM " +
            "    tPedimento tp " +
            "    RIGHT JOIN " +
            "    tSubReferencia tsr " +
            "    ON tp.idPatente = tsr.idPatente AND tp.idAduana = tsr.idAduana AND tp.pedimento = tsr.pedimento " +
            "    LEFT JOIN " +
            "    tSubReferenciaAdicional tsa " +
            "    ON " +
            "    tsr.idSubReferencia = tsa.idSubReferencia " +
            "WHERE tsr.idSubReferencia IN (SELECT tfts.idSubReferencia " +
            "                    FROM tFolioTransitorioSubReferencia tfts " +
            "                    WHERE tfts.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + " and tfts.idSubReferencia= " + objOrdenVenta.iIdSubreferencia +
            " ) ";


        // Se realiza la consulta
        DataTable dtbRes = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        // Recorrer datatable
        objOrdenVenta.sPedimento = String.Empty;
        objOrdenVenta.sObservaciones = String.Empty;
        string sPedimento = "";
        string sPedimento1 = "";
        List<string> lstPedimento = new List<string>();
        List<string> lstObservaciones = new List<string>();
        List<string> lstFacturas = new List<string>();
        foreach (DataRow objRow in dtbRes.Rows)
        {
            // Guardar observacion si no esta vacia
            if (!String.IsNullOrEmpty(objRow[0].ToString()))
            {
                if (!lstObservaciones.Contains(objRow[0].ToString()))
                {
                    lstObservaciones.Add(objRow[0].ToString());
                    objOrdenVenta.sObservaciones += objRow[0].ToString() + ", ";
                }
            }
            // Guardar pedimentos su bi esta vacio
            if (!String.IsNullOrEmpty(objRow[1].ToString()))
            {
                if (!lstPedimento.Contains(objRow[1].ToString()))
                {
                    lstPedimento.Add(objRow[1].ToString());
                    objOrdenVenta.sPedimento += objRow[1].ToString() + ", ";
                }
            }
            objOrdenVenta.sPlantaDestino = objRow[2].ToString();
            // Asignar Facturas.
            if (!String.IsNullOrEmpty(objRow[3].ToString()))
            {
                if (!lstFacturas.Contains(objRow[3].ToString()))
                {
                    lstFacturas.Add(objRow[3].ToString());
                    //objOrdenVenta.sFacturas += objRow[3].ToString() + ", ";
                }
            }

        }
        // Ajustar facturas a mostrar.
        if (lstFacturas.Count > 5)
        {
            objOrdenVenta.sFacturas = "VARIAS";
        }
        else
        {
            objOrdenVenta.sFacturas = String.Join(",", lstFacturas);
        }

        // Eliminar ultimos dos caracteres del pedimento
        objOrdenVenta.sPedimento = objOrdenVenta.sPedimento;
        // Si no contiene "No." 
        //if (!objOrdenVenta.sPedimento.Contains("No."))
        //    objOrdenVenta.sPedimento = " No." + objOrdenVenta.sPedimento;
        objOrdenVenta.sPedimento = objOrdenVenta.sPedimento.TrimEnd(' ');
        objOrdenVenta.sPedimento = objOrdenVenta.sPedimento.TrimEnd(',');
        //objOrdenVenta.sPedimento = objOrdenVenta.sPedimento.Split(',')[0];
        sPedimento = objOrdenVenta.sPedimento;
        // Comrpobar que no esten vacias las observaciones
        objOrdenVenta.sObservaciones = objOrdenVenta.sObservaciones.TrimEnd(' ');
        objOrdenVenta.sObservaciones = objOrdenVenta.sObservaciones.TrimEnd(',') + " ";
        // Facturas, retirar el ultimo espacio y punto y coma.
        objOrdenVenta.sFacturas = String.IsNullOrEmpty(objOrdenVenta.sFacturas) ? "" : objOrdenVenta.sFacturas;
        objOrdenVenta.sFacturas = objOrdenVenta.sFacturas.TrimEnd(' ');
        objOrdenVenta.sFacturas = objOrdenVenta.sFacturas.TrimEnd(',') + " ";
        if (objOrdenVenta.sObservaciones.Length > 250)
        {
            if (sPedimento.Length < 250)
                objOrdenVenta.sObservaciones = objOrdenVenta.sObservaciones.Substring(0, 250 - sPedimento.Length);
        }

        if (!objOrdenVenta.sObservaciones.Contains(sPedimento))
        {
            if (!objOrdenVenta.sObservaciones.Contains("PEDIMENTO"))
            {
                if (sPedimento.Length > 250)
                {
                    objOrdenVenta.sObservaciones = " PEDIMENTO No." + sPedimento;
                }
                else
                {
                    objOrdenVenta.sObservaciones = objOrdenVenta.sObservaciones + " PEDIMENTO No." + sPedimento;
                }
            }
            else
            {
                objOrdenVenta.sObservaciones = objOrdenVenta.sObservaciones + " No." + sPedimento;
            }
        }

        objOrdenVenta.sObservaciones = objOrdenVenta.sObservaciones.TrimEnd(' ');
        objOrdenVenta.sObservaciones = objOrdenVenta.sObservaciones.TrimEnd(',');

    }
    /// <summary>
    /// Funcion para generar el SectorD del PDF cuando se genera por referencia de forma masiva
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_ObtenerSectorD_Masiva(OrdenVenta objOrdenVenta)
    {
        // Instancia a la conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la informacion
        string sQuery =
            @"SELECT ISNULL(SUM(pesoBruto),0) sPesoBruto,
	                ISNULL(SUM(bulto),0) sBulto
                FROM tPedimento tp
                where convert(varchar,tp.idAduana) + '-' + convert(varchar,tp.idPatente) + '-' + convert(varchar,tp.pedimento) in(
                    select convert(varchar,tsr.idAduana) + '-' + convert(varchar,tsr.idPatente) + '-' + convert(varchar,tsr.pedimento)
	                from tSubReferencia tsr
	                JOIN tFolioTransitorioSubReferencia tfts ON tsr.idSubReferencia = tfts.idSubReferencia
                WHERE tfts.idFolioTransitorio = " + objOrdenVenta.iIdFolioTransitorio + @" 
                        and tsr.idSubReferencia=" + objOrdenVenta.iIdSubreferencia + @"
             group by tsr.idAduana, tsr.idPatente, tsr.pedimento)";
        // Se realiza la consulta.
        objConexion.ejecutaRecuperaObjeto<OrdenVenta>(sQuery, new string[] { "sPesoBruto",
                                                                             "sBulto"}, objOrdenVenta);
        sQuery =
            @"SELECT TOP 1 tp.marcaMercancia AS sMarca, LEFT(tp.claseMercancia,30) AS sClase, LEFT(tp.descripcionMercancia,30) AS sDescripcion 
             FROM tPedimento tp 
             WHERE CONVERT(VARCHAR, tp.idAduana)+CONVERT(VARCHAR, tp.idPatente)+CONVERT(VARCHAR, tp.pedimento) = 
                    (SELECT CONVERT(VARCHAR, ts.idAduana)+CONVERT(VARCHAR, ts.idPatente)+CONVERT(VARCHAR, ts.pedimento) 
                     FROM tSubReferencia ts WHERE idSubReferencia =" + objOrdenVenta.iIdSubreferencia + @");";
        // Se realiza la consulta
        objConexion.ejecutaRecuperaObjeto<OrdenVenta>(sQuery, new string[] { "sMarca",
                                                                             "sClase",
                                                                             "sDescripcion"}, objOrdenVenta);
    }
    /// <summary>
    /// Funcion para generar el SectorF del PDF cuando se genera por referencia de forma masiva
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_ObtenerSectorF_Masiva(OrdenVenta objOrdenVenta)
    {
        // Instancia a la conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la informacion
        string sQuery =
           @"SELECT TOP 1 
                SUM(tp.valorAduana) AS sValorAduanas, 
                SUM(tp.impPagados) AS sImpuestosPagados, 
                SUM(tp.impAfianzados) AS sImpuestosAfianzados 
            FROM 
                tPedimento tp 
                JOIN
                tSubReferencia tsr
                ON tp.idAduana = tsr.idAduana AND tp.idPatente = tsr.idPatente AND tp.pedimento = tsr.pedimento
            WHERE 
                tsr.idSubReferencia =" + objOrdenVenta.iIdSubreferencia + ";";
        // Se realiza la consulta
        objConexion.ejecutaRecuperaObjeto<OrdenVenta>(sQuery, new string[] { "sValorAduanas",
                                                                             "sImpuestosPagados",
                                                                             "sImpuestosAfianzados" }, objOrdenVenta);
    }
    /// <summary>
    /// Funcion para armar el Archivo fisico PDF
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_GenerarPDFOrdenVenta_Masiva(OrdenVenta objOrdenVenta)
    {
        Document objDocumento = new Document(PageSize.LETTER);
        try
        {
            // Declarar el documento.

            objDocumento.SetMargins(objDocumento.LeftMargin, objDocumento.RightMargin, objDocumento.TopMargin + 100, objDocumento.BottomMargin);
            // Definir donde se va a guardar el pdf.
            //string sCarpeta = (objOrdenVenta.iIdOrdenVenta == 0 ? "SIN_OV_" : "") + objOrdenVenta.sFolioTransitorio.Replace('/', '_');
            //string sRuta = HttpContext.Current.Server.MapPath("../../Documentos/OrdenesVenta/OrdenventaZIP/OrdenventaZIP/" + sCarpeta + "/");

            if (!Directory.Exists(objOrdenVenta.sRuta))
            {
                Directory.CreateDirectory(objOrdenVenta.sRuta);
            }
            objOrdenVenta.sNombreArchivo = objOrdenVenta.sSubreferencias.Replace('/', '_') + "_" + objOrdenVenta.sTipoOrden + ".pdf";
            //sRuta += objOrdenVenta.sNombreArchivo;
            objOrdenVenta.sRuta = objOrdenVenta.sRuta+ objOrdenVenta.sNombreArchivo;
            PdfWriter objWriter = PdfWriter.GetInstance(objDocumento, new FileStream(objOrdenVenta.sRuta, FileMode.Create));

            //Encabezado
            #region Encabezado
            // Poner titulo y autor.
            objDocumento.AddTitle("Orden de venta");
            objDocumento.AddCreator("NAD GLOBAL");

            // Agregar plantilla encabezado y pie de página..
            PdfPlantilla objFooter = new PdfPlantilla();
            objFooter.oOrdenVenta = objOrdenVenta;
            objFooter.bFacturar = false;
            objWriter.PageEvent = objFooter;

            // Se abre el archivo para modificarlo.
            objDocumento.Open();

            // Añadir tabla contenedor de los sectores A, B y C.
            PdfPTable tblSectoresAB = new PdfPTable(2);
            tblSectoresAB.WidthPercentage = 100;
            float[] aAnchosColumnaSectorAB = new float[2];
            aAnchosColumnaSectorAB[0] = 57;
            aAnchosColumnaSectorAB[1] = 43;
            tblSectoresAB.SetWidths(aAnchosColumnaSectorAB);

            PdfPTable tblSectorC = new PdfPTable(1);
            tblSectorC.WidthPercentage = 100;
            float[] aAnchosColumnaSectorC = new float[1];
            aAnchosColumnaSectorC[0] = 100;
            tblSectorC.SetWidths(aAnchosColumnaSectorC);

            // Se declara la fuente a usar.
            BaseFont oBFFuente = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
            BaseFont oBFFuenteBold = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false);
            Font oFuenteChica = new Font(oBFFuente, 7);
            Font oFuente = new Font(oBFFuente, 7);
            Font oFuenteGrande = new Font(oBFFuente, 8);
            Font oFuenteChicaBold = new Font(oBFFuenteBold, 7);
            Font oFuenteBold = new Font(oBFFuenteBold, 8);
            Font oFuenteGrandeBold = new Font(oBFFuenteBold, 8);
            #endregion

            // SECTOR A,B,C
            #region SECTOR A,B,C

            //SECTOR A.
            PdfPCell clSectorA = new PdfPCell();
            clSectorA.Border = PdfPCell.NO_BORDER;
            // Datos de cliente o cliente secundario del folio transitorio de la orden de venta.

            objOrdenVenta.sNombreCliente = String.IsNullOrEmpty(objOrdenVenta.sNombreCliente) ? "" : objOrdenVenta.sNombreCliente.ToUpper();
            objOrdenVenta.sRFC = String.IsNullOrEmpty(objOrdenVenta.sRFC) ? "" : objOrdenVenta.sRFC.ToUpper();
            objOrdenVenta.sCalle = String.IsNullOrEmpty(objOrdenVenta.sCalle) ? "" : objOrdenVenta.sCalle.ToUpper();
            objOrdenVenta.sNoExterior = String.IsNullOrEmpty(objOrdenVenta.sNoExterior) ? "" : objOrdenVenta.sNoExterior.ToUpper();
            objOrdenVenta.sNoInterior = String.IsNullOrEmpty(objOrdenVenta.sNoInterior) ? "" : objOrdenVenta.sNoInterior.ToUpper();
            objOrdenVenta.sColonia = String.IsNullOrEmpty(objOrdenVenta.sColonia) ? "" : objOrdenVenta.sColonia.ToUpper();
            objOrdenVenta.sCiudad = String.IsNullOrEmpty(objOrdenVenta.sCiudad) ? "" : objOrdenVenta.sCiudad.ToUpper();
            objOrdenVenta.sMunicipio = String.IsNullOrEmpty(objOrdenVenta.sMunicipio) ? "" : objOrdenVenta.sMunicipio.ToUpper();
            objOrdenVenta.sEstado = String.IsNullOrEmpty(objOrdenVenta.sEstado) ? "" : objOrdenVenta.sEstado.ToUpper();
            objOrdenVenta.sPais = String.IsNullOrEmpty(objOrdenVenta.sPais) ? "" : objOrdenVenta.sPais.ToUpper();
            objOrdenVenta.sCP = String.IsNullOrEmpty(objOrdenVenta.sCP) ? "" : objOrdenVenta.sCP.ToUpper();
            objOrdenVenta.sUsoCFDI = String.IsNullOrEmpty(objOrdenVenta.sUsoCFDI) ? "" : objOrdenVenta.sUsoCFDI.ToUpper();
            objOrdenVenta.sRecibidaPor = String.IsNullOrEmpty(objOrdenVenta.sRecibidaPor) ? "" : objOrdenVenta.sRecibidaPor.ToUpper();

            fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sNombreCliente, oFuenteGrande);
            fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sRFC, oFuenteGrande);
            fn_AgregarInfoSectorAPdf(clSectorA, objOrdenVenta.sCalle + " "
                                              + objOrdenVenta.sNoExterior + " "
                                              + objOrdenVenta.sNoInterior + " "
                                              + objOrdenVenta.sColonia + " "
                                              + objOrdenVenta.sCiudad + ", "
                                              + objOrdenVenta.sMunicipio + ", "
                                              + objOrdenVenta.sEstado + ", "
                                              + objOrdenVenta.sPais + ", CP:"
                                              + objOrdenVenta.sCP, oFuenteGrande);
            fn_AgregarInfoSectorAPdf(clSectorA, "UsoCFDI: " + objOrdenVenta.sUsoCFDI + "    RECIBIDA POR: " + objOrdenVenta.sRecibidaPor, oFuenteGrande);
            fn_AgregarInfoSectorAPdf(clSectorA, "", oFuenteGrande);

            fn_AgregarInfoSectorAPdf(clSectorA, "Conocimiento de Embarque / Guía Master:" + objOrdenVenta.sEmbarqueMaster, oFuenteGrande);
            fn_AgregarInfoSectorAPdf(clSectorA, "No Guía/ Orden de Embarque/ Guía Master:" + objOrdenVenta.sEmbarqueHouse, oFuenteGrande);

            // Agregar sector A.
            tblSectoresAB.AddCell(clSectorA);

            // SECTOR B.
            PdfPCell clSectorB = new PdfPCell();
            clSectorB.Border = PdfPCell.NO_BORDER;
            // Tabla del sector B.
            PdfPTable tblSectorB = new PdfPTable(2);
            // Agregar información.
            fn_AgregarInfoSectorBPdf2(tblSectorB, "CLAVE CLIENTE: ", objOrdenVenta.sClaveCliente, oFuenteGrande);
            fn_AgregarInfoSectorBPdf2(tblSectorB, "CUENTA DE GASTOS NO: ", objOrdenVenta.sCuentaGastos, oFuenteGrande);
            fn_AgregarInfoSectorBPdf2(tblSectorB, "N/REF: ", objOrdenVenta.sFolioOrdenVenta, oFuenteGrande); // REF ADMINISTRATIVA.
            fn_AgregarInfoSectorBPdf2(tblSectorB, "FECHA: ", objOrdenVenta.sFecha, oFuenteGrande);
            fn_AgregarInfoSectorBPdf2(tblSectorB, "REF OPERATIVA: ", objOrdenVenta.sRefOperativa, oFuenteGrande);
            fn_AgregarInfoSectorBPdf2(tblSectorB, "REGIMEN ADUANERO: ", objOrdenVenta.sTipoOperacion, oFuenteGrande);
            fn_AgregarInfoSectorBPdf2(tblSectorB, "TALON ADJUNTO: ", objOrdenVenta.sClaveAduana, oFuenteGrande);
            fn_AgregarInfoSectorBPdf2(tblSectorB, "REEXPEDIDA POR: ", objOrdenVenta.sAduana, oFuenteGrande);

            // Agregar tabla a celda.
            clSectorB.AddElement(tblSectorB);
            // Agregar sector B.
            tblSectoresAB.AddCell(clSectorB);
            tblSectoresAB.AddCell(fn_ObtenerCell(new Phrase(""), Element.ALIGN_CENTER, 1));
            // Agregar sectores A y B.
            objDocumento.Add(tblSectoresAB);

            // Agregar sector C.
            // SECTOR C.
            PdfPCell clSectorC = new PdfPCell();
            clSectorC.Border = PdfPCell.NO_BORDER;
            // Agregar información.
            fn_AgregarInfoSectorCPdf(clSectorC, "FACTURA(S): " + objOrdenVenta.sFacturas, oFuenteGrande);
            fn_AgregarInfoSectorCPdf(clSectorC, "OBSERVACIONES: ", oFuenteGrande);
            fn_AgregarInfoSectorCPdf(clSectorC, objOrdenVenta.sObservaciones, oFuenteGrande);

            if (objOrdenVenta.sPlantaDestino != "NO APLICA")
                fn_AgregarInfoSectorCPdf(clSectorC, "PLANTA: " + objOrdenVenta.sPlantaDestino, oFuenteGrande);
            if (!objOrdenVenta.sObservaciones.Contains(objOrdenVenta.sPedimento))
                fn_AgregarInfoSectorCPdf(clSectorC, "PEDIMENTO: " + objOrdenVenta.sPedimento, oFuenteGrande);
            // Agregar sector C.
            tblSectorC.AddCell(clSectorC);
            tblSectorC.AddCell(fn_ObtenerCell(new Phrase(""), Element.ALIGN_CENTER, 1));

            // Agregar sectores A, B y C.
            objDocumento.Add(tblSectorC);

            // Agregar espacio en blanco.
            objDocumento.Add(new Paragraph("  "));
            #endregion

            // SECTOR D.
            #region SECTOR D
            PdfPTable tblSectorD = new PdfPTable(5);
            float[] aAnchoColumnasSectorD = new float[5];
            aAnchoColumnasSectorD[0] = 2;
            aAnchoColumnasSectorD[1] = 1;
            aAnchoColumnasSectorD[2] = 1;
            aAnchoColumnasSectorD[3] = 3;
            aAnchoColumnasSectorD[4] = 1;
            tblSectorD.SetWidths(aAnchoColumnasSectorD);
            tblSectorD.WidthPercentage = 100;
            // Agregar información.
            // Encabezados.
            fn_AgregarInfoAlineacion(tblSectorD, "MARCAS", oFuente, Element.ALIGN_LEFT);
            fn_AgregarInfoAlineacion(tblSectorD, "BULTOS", oFuente, Element.ALIGN_LEFT);
            fn_AgregarInfoAlineacion(tblSectorD, "CLASE", oFuente, Element.ALIGN_LEFT);
            fn_AgregarInfoAlineacion(tblSectorD, "DESCRIPCION", oFuente, Element.ALIGN_LEFT);
            fn_AgregarInfoAlineacion(tblSectorD, "PESO BRUTO", oFuente, Element.ALIGN_LEFT);
            // Información.
            objOrdenVenta.sUMPesoBruto = "KGS.";
            fn_AgregarInfoAlineacion(tblSectorD, objOrdenVenta.sMarca, oFuente, Element.ALIGN_LEFT);
            fn_AgregarInfoAlineacion(tblSectorD, objOrdenVenta.sBulto, oFuente, Element.ALIGN_LEFT);
            fn_AgregarInfoAlineacion(tblSectorD, objOrdenVenta.sClase, oFuente, Element.ALIGN_LEFT);
            fn_AgregarInfoAlineacion(tblSectorD, objOrdenVenta.sDescripcion, oFuente, Element.ALIGN_LEFT);
            fn_AgregarInfoAlineacion(tblSectorD, objOrdenVenta.sPesoBruto + " " + objOrdenVenta.sUMPesoBruto, oFuente, Element.ALIGN_LEFT);
            // Agregar seccion D.
            objDocumento.Add(tblSectorD);

            // Agregar espacio en blanco.
            objDocumento.Add(new Paragraph("  "));
            #endregion

            // SECTOR E.
            #region SECTOR E

            // Definir Lineas de Totales - Formato.
            PdfPTable tblLineas = new PdfPTable(10);
            // Define anchos de columnas.
            float[] aAnchosColumnaLinea = new float[10];
            aAnchosColumnaLinea[0] = 70;
            aAnchosColumnaLinea[1] = 50;
            aAnchosColumnaLinea[2] = 150;
            aAnchosColumnaLinea[3] = 100;
            aAnchosColumnaLinea[4] = 100;
            aAnchosColumnaLinea[5] = 15;
            aAnchosColumnaLinea[6] = 110;
            aAnchosColumnaLinea[7] = 15;
            aAnchosColumnaLinea[8] = 110;
            aAnchosColumnaLinea[9] = 100;
            tblLineas.SetWidths(aAnchosColumnaLinea);
            tblLineas.WidthPercentage = 100;

            fn_AgregarEncabezadoSectorEPdf(tblLineas, " ", oFuente, 1, false);
            fn_AgregarEncabezadoSectorEPdf(tblLineas, "", oFuente, 1, false);
            fn_AgregarEncabezadoSectorEPdf(tblLineas, "", oFuente, 2, false);
            fn_AgregarEncabezadoSectorEPdf(tblLineas, "", oFuente, 1);
            fn_AgregarEncabezadoSectorEPdf(tblLineas, "", oFuente, 1, false);
            fn_AgregarEncabezadoSectorEPdf(tblLineas, "", oFuente, 1);
            fn_AgregarEncabezadoSectorEPdf(tblLineas, "", oFuente, 1, false);
            fn_AgregarEncabezadoSectorEPdf(tblLineas, "", oFuente, 1);
            fn_AgregarEncabezadoSectorEPdf(tblLineas, "", oFuente, 1);

            // Define anchos de columnas.
            float[] aAnchosColumna = new float[8];
            aAnchosColumna[0] = 70;
            aAnchosColumna[1] = 50;
            aAnchosColumna[2] = 150;
            aAnchosColumna[3] = 100;
            aAnchosColumna[4] = 100;
            aAnchosColumna[5] = 125;
            aAnchosColumna[6] = 125;
            aAnchosColumna[7] = 100;

            float[] aAnchosColumnaGeneral = new float[9];
            aAnchosColumnaGeneral[0] = 70;
            aAnchosColumnaGeneral[1] = 50;
            aAnchosColumnaGeneral[2] = 250;
            aAnchosColumnaGeneral[3] = 100;
            aAnchosColumnaGeneral[4] = 40;
            aAnchosColumnaGeneral[5] = 85;
            aAnchosColumnaGeneral[6] = 40;
            aAnchosColumnaGeneral[7] = 85;
            aAnchosColumnaGeneral[8] = 100;

            // Tabla para añadir Sector E.
            PdfPTable tblSectorE = new PdfPTable(9);
            tblSectorE.SetWidths(aAnchosColumnaGeneral);
            tblSectorE.WidthPercentage = 100;

            // Encabezado del Sector E.
            PdfPTable tblEncabezadoSectorE = new PdfPTable(8);
            tblEncabezadoSectorE.SetWidths(aAnchosColumna);
            tblEncabezadoSectorE.WidthPercentage = 100;
            fn_AgregarEncabezadoSectorEPdf(tblEncabezadoSectorE, "CANTIDAD", oFuenteBold, 1, false, Element.ALIGN_LEFT, true);
            fn_AgregarEncabezadoSectorEPdf(tblEncabezadoSectorE, "U.M.", oFuenteBold, 1, false);
            fn_AgregarEncabezadoSectorEPdf(tblEncabezadoSectorE, "SERVICIOS", oFuenteBold, 2, false);
            fn_AgregarEncabezadoSectorEPdf(tblEncabezadoSectorE, "IMPORTE", oFuenteBold, 1, false);
            fn_AgregarEncabezadoSectorEPdf(tblEncabezadoSectorE, "IVA", oFuenteBold, 1, false);
            fn_AgregarEncabezadoSectorEPdf(tblEncabezadoSectorE, "RETENCION", oFuenteBold, 1, false);
            fn_AgregarEncabezadoSectorEPdf(tblEncabezadoSectorE, "TOTAL", oFuenteBold, 1, false);

            // Agregar encabezado y lineas como sepeador.
            objDocumento.Add(tblEncabezadoSectorE);
            objDocumento.Add(tblLineas);

            // Agregar el detalle.//revisar
            if (bAplicaGastos || bAplicaImpuestos)
            {
                objOrdenVenta.dtbSectorE = new DataTable();
                objOrdenVenta.dtbSectorE.Columns.AddRange(new DataColumn[]{
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn()
            });

                if (bAplicaGastos)
                {
                    objOrdenVenta.fn_ObtenerInformacionGastosPdf_Masiva(objOrdenVenta);// revisar
                }

                if (bAplicaImpuestos)
                {
                    objOrdenVenta.fn_ObtenerInformacionImpuestosPdf_Masiva(objOrdenVenta);//revisar
                }

                foreach (DataRow objRow in objOrdenVenta.dtbSectorE.Rows)
                {
                    fn_AgregarInfoSectorEPdf(tblSectorE, "", oFuente, 1, false, 0, true, 1);
                    fn_AgregarInfoSectorEPdf(tblSectorE, "", oFuente, 1, false, 0, true, 1);
                    fn_AgregarInfoSectorEPdf(tblSectorE, objRow[0].ToString(), oFuente, 1, false, Element.ALIGN_LEFT, true, 1);
                    fn_AgregarInfoSectorEPdf(tblSectorE, objRow[1].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
                    decimal dPorcentajeIVA = 0;
                    decimal dPorcentajeRetencion = 0;
                    dPorcentajeIVA = decimal.Round(decimal.Parse(objRow[2].ToString().Replace("%", "")), 0);
                    dPorcentajeRetencion = decimal.Round(decimal.Parse(objRow[4].ToString().Replace("%", "")), 0);
                    fn_AgregarInfoSectorEPdf(tblSectorE, " " + dPorcentajeIVA.ToString() + " %", oFuente, 1, false, Element.ALIGN_CENTER, true, 1);
                    fn_AgregarInfoSectorEPdf(tblSectorE, objRow[3].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
                    fn_AgregarInfoSectorEPdf(tblSectorE, " " + dPorcentajeRetencion.ToString() + " %", oFuente, 1, false, Element.ALIGN_CENTER, true, 1);
                    fn_AgregarInfoSectorEPdf(tblSectorE, objRow[5].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
                    fn_AgregarInfoSectorEPdf(tblSectorE, objRow[6].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
                }
            }
            // Tabla para Sector E parte 2.
            PdfPTable tblSectorE2 = new PdfPTable(9);
            tblSectorE2.SetWidths(aAnchosColumnaGeneral);
            tblSectorE2.WidthPercentage = 100;
            // Total gastos
            fn_AgregarInfoSectorEPdf(tblSectorE2, "", oFuente, 1, false);
            fn_AgregarInfoSectorEPdf(tblSectorE2, "", oFuente, 1, false);
            fn_AgregarInfoSectorEPdf(tblSectorE2, "TOTAL GASTOS COMPROBADOS", oFuente, 1, false);
            fn_AgregarInfoSectorEPdf(tblSectorE2, fn_FormatearMoneda(objOrdenVenta.dTotalImporte.ToString()), oFuente, 1, false);
            fn_AgregarInfoSectorECompPdf(tblSectorE2, "", fn_FormatearMoneda(objOrdenVenta.dTotalIva.ToString()), oFuente, 2);
            fn_AgregarInfoSectorECompPdf(tblSectorE2, "", fn_FormatearMoneda(objOrdenVenta.dTotalRetencion.ToString()), oFuente, 2);
            fn_AgregarInfoSectorEPdf(tblSectorE2, fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()), oFuente, 1, false);
            //  Asignar el total de gastos comprobados para reportar totales en Sector F.
            //objOrdenVenta.sGastos = objOrdenVenta.dtotalFinal.ToString();
            // Poner valor a gastos
            fn_ObtenerGastosComprobados_Masiva(objOrdenVenta);
            //revisar
            if (bAplicaTimbrado)
            {
                // Si esta timbrada.
                if (objOrdenVenta.bTimbrada)
                {
                    objOrdenVenta.dtbSectorE = new DataTable();
                    objOrdenVenta.dtbSectorE.Columns.AddRange(new DataColumn[]{
                new DataColumn(),
                new DataColumn(),
                new DataColumn(),
                new DataColumn(),
                new DataColumn(),
                new DataColumn(),
                new DataColumn()
            });
                    objOrdenVenta.fn_ObtenerInformacionTimbradoPdf_Masiva(objOrdenVenta);

                    foreach (DataRow objRow in objOrdenVenta.dtbSectorE.Rows)
                    {
                        fn_AgregarInfoSectorEPdf(tblSectorE, "", oFuente, 1, false, 0, true, 1);
                        fn_AgregarInfoSectorEPdf(tblSectorE, "", oFuente, 1, false, 0, true, 1);
                        fn_AgregarInfoSectorEPdf(tblSectorE, objRow[0].ToString(), oFuente, 1, false, Element.ALIGN_LEFT, true, 1);
                        fn_AgregarInfoSectorEPdf(tblSectorE, objRow[1].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
                        decimal dPorcentajeIVA = 0;
                        decimal dPorcentajeRetencion = 0;
                        dPorcentajeIVA = decimal.Round(decimal.Parse(objRow[2].ToString().Replace("%", "")), 0);
                        dPorcentajeRetencion = decimal.Round(decimal.Parse(objRow[4].ToString().Replace("%", "")), 0);
                        fn_AgregarInfoSectorEPdf(tblSectorE, " " + dPorcentajeIVA.ToString() + " %", oFuente, 1, false, Element.ALIGN_CENTER, true, 1);
                        fn_AgregarInfoSectorEPdf(tblSectorE, objRow[3].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
                        fn_AgregarInfoSectorEPdf(tblSectorE, " " + dPorcentajeRetencion.ToString() + " %", oFuente, 1, false, Element.ALIGN_CENTER, true, 1);
                        fn_AgregarInfoSectorEPdf(tblSectorE, objRow[5].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
                        fn_AgregarInfoSectorEPdf(tblSectorE, objRow[6].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
                    }
                }
            }

            if (bAplicaHonorarios)
            {

                // Servicios.
                objOrdenVenta.dtbSectorE = new DataTable();
                objOrdenVenta.dtbSectorE.Columns.AddRange(new DataColumn[]{
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn(),
            new DataColumn()
        });
                objOrdenVenta.fn_ObtenerInformacionHonorariosPdf_Masiva(objOrdenVenta);// revisar

                foreach (DataRow objRow in objOrdenVenta.dtbSectorE.Rows)
                {
                    fn_AgregarInfoSectorEPdf(tblSectorE, "", oFuente, 1, false, 0, true, 1);
                    fn_AgregarInfoSectorEPdf(tblSectorE, "", oFuente, 1, false, 0, true, 1);
                    fn_AgregarInfoSectorEPdf(tblSectorE, objRow[0].ToString(), oFuente, 1, false, Element.ALIGN_LEFT, true, 1);
                    fn_AgregarInfoSectorEPdf(tblSectorE, objRow[1].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
                    decimal dPorcentajeIVA = 0;
                    decimal dPorcentajeRetencion = 0;
                    dPorcentajeIVA = decimal.Round(decimal.Parse(objRow[2].ToString().Replace("%", "")), 0);
                    dPorcentajeRetencion = decimal.Round(decimal.Parse(objRow[4].ToString().Replace("%", "")), 0);
                    fn_AgregarInfoSectorEPdf(tblSectorE, " " + dPorcentajeIVA.ToString() + " %", oFuente, 1, false, Element.ALIGN_CENTER, true, 1);
                    fn_AgregarInfoSectorEPdf(tblSectorE, objRow[3].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
                    fn_AgregarInfoSectorEPdf(tblSectorE, " " + dPorcentajeRetencion.ToString() + " %", oFuente, 1, false, Element.ALIGN_CENTER, true, 1);
                    fn_AgregarInfoSectorEPdf(tblSectorE, objRow[5].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
                    fn_AgregarInfoSectorEPdf(tblSectorE, objRow[6].ToString(), oFuente, 1, false, Element.ALIGN_RIGHT, true, 1);
                }
            }

            // Tablas para Sector E parte 3.
            PdfPTable tblSectorE3 = new PdfPTable(9);
            tblSectorE3.SetWidths(aAnchosColumnaGeneral);
            tblSectorE3.WidthPercentage = 100;
            // Total
            fn_AgregarInfoSectorEPdf(tblSectorE3, "", oFuente, 1, false);
            fn_AgregarInfoSectorEPdf(tblSectorE3, "", oFuente, 1, false);
            fn_AgregarInfoSectorEPdf(tblSectorE3, "SUBTOTAL", oFuente, 1, false);
            fn_AgregarInfoSectorEPdf(tblSectorE3, fn_FormatearMoneda(objOrdenVenta.dTotalImporte.ToString()), oFuente, 1, false);
            fn_AgregarInfoSectorECompPdf(tblSectorE3, "", fn_FormatearMoneda(objOrdenVenta.dTotalIva.ToString()), oFuente, 2);
            fn_AgregarInfoSectorECompPdf(tblSectorE3, "", fn_FormatearMoneda(objOrdenVenta.dTotalRetencion.ToString()), oFuente, 2);
            fn_AgregarInfoSectorEPdf(tblSectorE3, fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()), oFuente, 1, false);

            // Espacios formato.
            fn_AgregarInfoSectorEPdf(tblSectorE3, " ", oFuente, 1, false);
            fn_AgregarInfoSectorEPdf(tblSectorE3, " ", oFuente, 1, false);
            fn_AgregarInfoSectorEPdf(tblSectorE3, " ", oFuente, 1, false);
            fn_AgregarInfoSectorEPdf(tblSectorE3, " ", oFuente, 1, false);
            fn_AgregarInfoSectorEPdf(tblSectorE3, " ", oFuente, 2, false);
            fn_AgregarInfoSectorEPdf(tblSectorE3, " ", oFuente, 2, false);
            fn_AgregarInfoSectorEPdf(tblSectorE3, " ", oFuente, 1, false);

            // Agregar seccion E.
            objDocumento.Add(tblSectorE);
            objDocumento.Add(tblLineas);
            objDocumento.Add(tblSectorE2);

            // Linea de subtototal  solo se incluye cuando la ORden de Venta es timbrada.
            if (bTimbrada || objOrdenVenta.sTipoOrden == "H")
            {
                objDocumento.Add(tblLineas);
                objDocumento.Add(tblSectorE3);
            }
            // Agregar espacio en blanco
            objDocumento.Add(new Paragraph("  "));
            #endregion

            // SECTOR F.
            #region SECTOR F
            // Tabla Sector F.
            PdfPTable tblSectorF = new PdfPTable(2);
            tblSectorF.WidthPercentage = 100;
            // Totales, anticipo y saldo neto.
            PdfPTable tblSectorTASN = new PdfPTable(4);
            tblSectorTASN.WidthPercentage = 100;
            if (objOrdenVenta.sTipoOrden == "H")
            {
                fn_AgregarInfoSectorEPdf(tblSectorTASN, "", oFuente, 1, false);
                fn_AgregarInfoSectorECompPdf(tblSectorTASN, "", "SUBTOTAL", oFuente, 2);
                fn_AgregarInfoSectorEPdf(tblSectorTASN, "$" + fn_FormatearMoneda(objOrdenVenta.dTotalImporte.ToString()), oFuente, 1, false);

                fn_AgregarInfoSectorEPdf(tblSectorTASN, "", oFuente, 1, false);
                fn_AgregarInfoSectorECompPdf(tblSectorTASN, "", "IVA", oFuente, 2);
                fn_AgregarInfoSectorEPdf(tblSectorTASN, "$" + fn_FormatearMoneda(objOrdenVenta.dTotalIva.ToString()), oFuente, 1, false);
            }
            fn_AgregarInfoSectorEPdf(tblSectorTASN, "", oFuente, 1, false);
            fn_AgregarInfoSectorECompPdf(tblSectorTASN, "", "TOTAL", oFuente, 2);
            fn_AgregarInfoSectorEPdf(tblSectorTASN, "$" + fn_FormatearMoneda(objOrdenVenta.dtotalFinal.ToString()), oFuente, 1, false);
            //revisar
            objOrdenVenta.fn_ObtenerInformacionAnticipo_Masiva(objOrdenVenta);//REVISAR

            fn_AgregarInfoSectorEPdf(tblSectorTASN, "", oFuente, 1, false);
            fn_AgregarInfoSectorECompPdf(tblSectorTASN, "", "[-] ANTICIPOS", oFuente, 2);
            fn_AgregarInfoSectorEPdf(tblSectorTASN, "$" + fn_FormatearMoneda(objOrdenVenta.dAnticipos.ToString()), oFuente, 1, false);

            fn_AgregarInfoSectorEPdf(tblSectorTASN, "", oFuente, 1, false);
            fn_AgregarInfoSectorECompPdf(tblSectorTASN, "", "SALDO NETO", oFuente, 2);
            fn_AgregarInfoSectorEPdf(tblSectorTASN, "$" + fn_FormatearMoneda((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos).ToString()), oFuente, 1, false);

            // Tabla interna del Sector F.
            PdfPTable tblSectorInterna = new PdfPTable(2);
            tblSectorInterna.WidthPercentage = 100;
            // Agregar información.
            fn_AgregarInfoSectorFPdf2(tblSectorInterna, " ", " ", oFuenteGrande, false);
            fn_AgregarInfoSectorFPdf2(tblSectorInterna, "VALOR EN ADUANAS", "$" + fn_FormatearMoneda(objOrdenVenta.sValorAduanas != null ? objOrdenVenta.sValorAduanas : "0"), oFuenteGrande, false);
            fn_AgregarInfoSectorFPdf2(tblSectorInterna, "GTOS COMPROBADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sGastos != null ? objOrdenVenta.sGastos : "0"), oFuenteGrande, false);
            fn_AgregarInfoSectorFPdf2(tblSectorInterna, "IMPUESTOS PAGADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sImpuestosPagados != null ? objOrdenVenta.sImpuestosPagados : "0"), oFuenteGrande, false);
            fn_AgregarInfoSectorFPdf2(tblSectorInterna, "IMPUESTOS AFIANZADOS", "$" + fn_FormatearMoneda(objOrdenVenta.sImpuestosAfianzados != null ? objOrdenVenta.sImpuestosAfianzados : "0"), oFuenteGrande, false);
            fn_AgregarInfoSectorFPdf2(tblSectorInterna, "", "", oFuenteGrande, false);
            fn_AgregarInfoSectorFPdf2(tblSectorInterna, " ", "", oFuenteGrande, true);
            fn_AgregarInfoSectorFPdf2(tblSectorInterna, "S/TARIFA OFICIAL", "$" + fn_FormatearMoneda(((decimal.Parse(objOrdenVenta.sValorAduanas != null ? objOrdenVenta.sValorAduanas : "0") +
                                                                                   decimal.Parse(objOrdenVenta.sGastos != null ? objOrdenVenta.sGastos : "0") +
                                                                                   decimal.Parse(objOrdenVenta.sImpuestosPagados != null ? objOrdenVenta.sImpuestosPagados : "0") +
                                                                                   decimal.Parse(objOrdenVenta.sImpuestosAfianzados != null ? objOrdenVenta.sImpuestosAfianzados : "0"))).ToString()), oFuenteGrande, false);

            //PdfPTable tblSectorTotales = new PdfPTable(2);
            //tblSectorTotales.WidthPercentage = 100;
            PdfPCell clSectorTotales = new PdfPCell();
            clSectorTotales.Border = PdfPCell.NO_BORDER;
            // Agregar tabla a celda.
            clSectorTotales.AddElement(tblSectorInterna);
            // Agregar sector.
            tblSectorF.AddCell(clSectorTotales);
            // Agregar tabla a celda.
            clSectorTotales = new PdfPCell();
            clSectorTotales.Border = PdfPCell.NO_BORDER;
            clSectorTotales.AddElement(tblSectorTASN);
            // Agregar sector.
            tblSectorF.AddCell(clSectorTotales);
            // Agregar Sector F.
            objDocumento.Add(tblSectorF);

            // Agregar espacio en blanco.
            objDocumento.Add(new Phrase("\n"));

            // Agregar espacio en blanco
            objDocumento.Add(new Paragraph("  "));
            #endregion

            // SECTOR G.
            // Instancia clase moneda.
            Moneda objMoneda = new Moneda();
            string sTextoMoneda = "";
            sTextoMoneda = objMoneda.fn_ConvertirATexto((objOrdenVenta.dtotalFinal - objOrdenVenta.dAnticipos), objOrdenVenta.sMoneda, objOrdenVenta.sIdioma);

            sTextoMoneda = String.IsNullOrEmpty(sTextoMoneda) ? "" : sTextoMoneda.ToUpper();
            objDocumento.Add(new Paragraph(sTextoMoneda, oFuenteGrande) { Alignment = Element.ALIGN_RIGHT });

            // Cerrar documento.
            objDocumento.Close();
            objWriter.Close();
        }
        catch (Exception e)
        {
            objOrdenVenta.sMarca = e.Message;
            objOrdenVenta.sMoneda = e.InnerException.ToString();
            objOrdenVenta.sNoExterior = e.StackTrace.ToString();
            objOrdenVenta.iResultado = 0;
        }

    }
    /// <summary>
    /// Funcion para obtener la información de los honorarios de auerdo a un folio transitorio y subreferencia
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_ObtenerInformacionHonorariosPdf_Masiva(OrdenVenta objOrdenVenta)
    {
        // Instancia clase conexion
        Conexion objConexion = new Conexion();
        string sQuery = "";
        string sIdSubreferencia = " and tsr.idSubReferencia in (" + objOrdenVenta.iIdSubreferencia + ") ";
        string sIdAduana = " and tsr.idAduana in (" + objOrdenVenta.sIdAduana + ") ";

        // Query para obtener la informacion
        if (objOrdenVenta.iIdOrdenVenta != 0)
        {

            sQuery = @"SELECT case when ci.idioma = 'Español' then cs.descripcion else cs.descripcionIngles end as sServicio,     
                            SUM(tdov.importeConvertido) AS sImporte,
                            ISNULL(tdov.tasaIva, 0) AS sTasaIva,
                            ISNULL(tdov.tasaRetencion, 0) AS sTasaRetencion

                            FROM tDetalleOrdenVenta tdov
                            inner join tOrdenVenta tov on tdov.idOrdenVenta = tov.idOrdenVenta
                            inner join cServicio cs on tdov.idServicio = cs.idServicio
                            inner join cIdioma ci on tov.idLenguaje = ci.idIdioma
                            inner join cTipoOrdenVenta ctov on tdov.idTipoOrdenRegistro = ctov.idTipoOrdenVenta
                            WHERE tdov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + " and ctov.tipoOrdenVenta = 'H' " +
                            " AND tdov.idSubReferencia IN (" + objOrdenVenta.iIdSubreferencia + ")  " +
                            " GROUP BY ci.idioma, cs.descripcion, cs.descripcionIngles, tdov.tasaIva, tdov.tasaRetencion ";
        }
        else
        {
            #region sQuery
            sQuery = @"DECLARE @idfoliotransitorio int=" + objOrdenVenta.iIdFolioTransitorio + @"
                       DECLARE @idioma varchar(50)='" + objOrdenVenta.sIdioma + @"'
                       DECLARE @sRFCClienteFolio VARCHAR(20)=(select tcl.rfc from tCliente tcl where tcl.idCliente=(SELECT idCliente FROM tFolioTransitorio WHERE idFolioTransitorio = @idfoliotransitorio))
                       DECLARE @bTieneAduanaConsultoria BIT;
                       DECLARE @iConsultaAduanaAlCosto int;
                       DECLARE @IdMoneda int =(select idMoneda from cMoneda where cveMoneda='" + objOrdenVenta.sMoneda + @"') 
                       set @bTieneAduanaConsultoria = (SELECT case when COUNT(1) > 0 then 1 else 0 end as bTieneAduanaConsultoria
                       								FROM tFolioTransitorioSubReferencia tfts
                       								inner join tSubReferencia tsr on tfts.idSubReferencia = tsr.idSubReferencia
                       								WHERE tfts.idFolioTransitorio =@idfoliotransitorio
                       								and tsr.idAduana = (select idAduana from cAduana where aduana = '648'))
                       if(@bTieneAduanaConsultoria = 1)
                       	begin
                       		set @iConsultaAduanaAlCosto = (select idAduana from cAduana where aduana = '648')
                       	end 
                       	else
                       	begin
                       		set @iConsultaAduanaAlCosto = 0
                       	end
                            --tarifa maunales  -------------------------------------------------------------------------------------------------------------------------------------------------------
                           SELECT DISTINCT 
                           (case @idioma when 'Español' then cs.descripcion else cs.descripcionIngles end) as sServicio,     
                             sum (ttm.subtotal) AS sImporte,
                             (SELECT ci.iva FROM cIva ci WHERE ci.idIva = ttm.idIva) AS sTasaIva,
                             '0' AS sTasaRetencion
                           FROM  tSubReferencia tsr 
                       	inner join tTarifasManuales ttm ON ttm.idSubreferencia = tsr.idSubReferencia
                       	inner join cServicio cs ON cs.idServicio=ttm.idServicio
                        WHERE tsr.idSubReferencia IN (SELECT tfts.idSubReferencia 
                                                              FROM tFolioTransitorioSubReferencia tfts 
                                                              WHERE tfts.idFolioTransitorio = @idfoliotransitorio)
                                " + sIdSubreferencia + " " + sIdAduana + @"
                       	group by cs.descripcion,cs.descripcionIngles,ttm.idIva
                           union
                       	-- tarifas  ------------------------------------------------------------------------------------------------------------------------------------------------------------
                       	SELECT DISTINCT 
                       	(case @idioma when 'Español' then cs.descripcion else cs.descripcionIngles end) as sServicio,     
                       	  sum ((CASE WHEN ( tct.idMoneda ) != (@IdMoneda) THEN 
									CASE WHEN (@IdMoneda) = 2 THEN
											ttr.subtotal / " + objOrdenVenta.dTipoCambio + @"
										ELSE ttr.subtotal * " + objOrdenVenta.dTipoCambio + @" END 
								ELSE ttr.subtotal END)) AS sImporte,
                       	  (SELECT ci.iva FROM cIva ci WHERE ci.idIva = (SELECT trt.idIva FROM tReglaTarifa trt WHERE trt.idConfTarifa = ttr.idConfTarifa)) AS sTasaIva,
                       	  (SELECT cr.retencion FROM cRetencion cr WHERE cr.idRetencion = (SELECT trt.idRetencion FROM tReglaTarifa trt WHERE trt.idConfTarifa = ttr.idConfTarifa)) AS sTasaRetencion
                       	FROM tSubReferencia tsr 
                       	inner join tFolioTransitorioSubReferencia tsrf on tsrf.idsubreferencia=tsr.idSubReferencia
                       	inner join tTarifaReferencia ttr ON ttr.idFolioSubReferencia=tsrf.idFolioSubReferencia
                       	inner join tConfiguracionTarifa tct  on tct.idConfTarifa = ttr.idConfTarifa
                       	inner join cServicio cs ON cs.idServicio=tct.idServicio
                                          WHERE tsr.idSubReferencia IN (SELECT tfts.idSubReferencia 
                                                              FROM tFolioTransitorioSubReferencia tfts 
                                                              WHERE tfts.idFolioTransitorio = @idfoliotransitorio)
                                          " + sIdSubreferencia + " " + sIdAduana + @"
                            group by    cs.descripcion,cs.descripcionIngles,ttr.idConfTarifa
                            
                            --Insertar gastos al costo-----------------------------------------------------------------------------------------------------------------------------------------------------------------------
                       	union
                       	SELECT DISTINCT 
                       
                       	 (CASE WHEN (SELECT COUNT(idServicioFacturar) FROM tConfServiciosFacturacion WHERE idCliente = (SELECT idCliente FROM tFolioTransitorio WHERE idFolioTransitorio=@idfoliotransitorio)
                       						AND idServicioTercero = tpsc.idServicio
                       						and idAduana = @iConsultaAduanaAlCosto) > 0
                       			THEN
                       				(select (case @idioma when 'Español' then descripcion else descripcionIngles end)descripcion from cServicio where idServicio=(SELECT idServicioFacturar FROM tConfServiciosFacturacion 
                       				WHERE idCliente = (SELECT idCliente FROM tFolioTransitorio WHERE idFolioTransitorio=@idfoliotransitorio)
                       				AND idServicioTercero = tpsc.idServicio
                       				and idAduana = @iConsultaAduanaAlCosto))
                       			ELSE 
                       				case when @iConsultaAduanaAlCosto = (select idAduana from cAduana where aduana = '648')
                       				then
                       					(SELECT descripcion FROM cServicio WHERE cveSunServicio = 'NCS000036')
                       				else
                       					case when @sRFCClienteFolio='NME980506LPA'--SOLO APLICA PARA EL CLIENTE NESTLE
                       					THEN
                       						(SELECT descripcion FROM cServicio WHERE cveSunServicio = 'NCO000019')
                       					ELSE
                       						(SELECT descripcion FROM cServicio WHERE cveSunServicio = 'NCO000006')
                       					END
                       				end
                       			END)as sServicio,     
                               sum((CASE WHEN tf.moneda !=('" + objOrdenVenta.sMoneda + @"') 
                                        THEN CASE WHEN ('" + objOrdenVenta.sMoneda + @"') =('USD')
										THEN  
											(tsf.subtotal - tsf.descuento) / " + objOrdenVenta.dTipoCambio + @"
										ELSE  
											(tsf.subtotal - tsf.descuento) * " + objOrdenVenta.dTipoCambio + @"
										END
								ELSE 
									(tsf.subtotal - tsf.descuento)
								END) )AS sImporte,
                      CASE WHEN ISNULL(tsf.porcentajeIVA, 0) = 0 THEN
                       				(SELECT tasa FROM cOficinaFacturacion WHERE idOficinaFacturacion = '" + objOrdenVenta.iIdOficina + @"' )
                      ELSE
                       				ISNULL(ISNULL((SELECT TOP 1 iva FROM cIva WHERE idIva = 
                       				(SELECT TOP 1 idIva 
                       				FROM tReglaTarifa trt 
                       				WHERE trt.idConfTarifa = 
                       										(select TOP 1 idConfTarifa 
                       										from tTarifaReferencia 
                       										where idFolioSubReferencia in (
                       												select idFolioSubReferencia 
                       												from tFolioTransitorioSubReferencia 
                       												where idFolioTransitorio=(@idfoliotransitorio))))), 
                       				(SELECT TOP 1 iva 
                       								FROM cIva 
                       								WHERE idIva = (
                       									select TOP 1 idIva 
                       									from tTarifasManuales 
                       									where idSubreferencia in (
                       										select idSubReferencia 
                       										from tFolioTransitorioSubReferencia 
                       										where idFolioTransitorio=(SELECT idFolioTransitorio
                       																	FROM tOrdenVenta
                       																	WHERE idOrdenVenta=@idfoliotransitorio))))),tsf.porcentajeIVA*100)
                       	END AS sTasaIva,
                        '0' AS sTasaRetencion
                        FROM tSubReferencia tsr 
 
                       	inner join tFolioTransitorioSubReferencia tsrf on tsrf.idsubreferencia=tsr.idSubReferencia
                       	inner join tFolioTransitorio tfo on tfo.idFolioTransitorio=tsrf.idFolioTransitorio
                       	inner join tFactura tf on tf.idSubReferencia=tsr.idSubReferencia
                       	INNER JOIN tServicioFactura tsf ON tsf.idFactura=tf.idFactura
                       	INNER JOIN tProvServicioConcepto tpsc ON tpsc.idProvServicioConcepto=tsf.idProvServicioConcepto
                        WHERE tf.idSubReferencia IN (SELECT tfts.idSubReferencia
                                          							FROM tFolioTransitorioSubReferencia tfts
                                          							WHERE tfts.idFolioTransitorio = @idfoliotransitorio) 
                        AND tsf.idServicioFactura NOT IN (SELECT tetg.idServicioFactura 
                                          								 FROM tEnvioTraficoGastos tetg 
                                          								 WHERE tetg.idSubReferenciaOrigen = tf.idSubReferencia) 
                        AND tf.idCliente IN (SELECT tcl.idCliente  FROM tCliente tcl WHERE ((TRIM(tcl.rfc) IN (SELECT TRIM(tc.rfc)FROM tComitente tc)))) 
                        AND tf.idEstatusFactura != 20
                        AND ISNULL(tf.honorarios,0)=0
                       	AND tfo.idCliente not in (SELECT idCliente FROM tCliente WHERE rfc IN ('EXTLIVIN0001'))
                                          " + sIdSubreferencia + " " + sIdAduana + @"
                       group by  tpsc.idServicio,tsf.porcentajeIVA
                       union 
                       ---- comision ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
                       SELECT DISTINCT 
                       (case @idioma when 'Español' then cs.descripcion else cs.descripcionIngles end) as sServicio,     
                         sum (tcft.subtotal) AS sImporte,
                         (SELECT ci.iva FROM cIva ci WHERE ci.idIva = tcft.idIva) AS sTasaIva,
                         '0' AS sTasaRetencion
                       FROM tSubReferencia tsr 
                       		inner join tFolioTransitorioSubReferencia tsrf on tsrf.idsubreferencia=tsr.idSubReferencia
                       		inner join tComisionFolioTransitorio tcft on tcft.idFolioTransitorio=tsrf.idfoliotransitorio
                       		inner join cServicio cs on cs.idServicio=tcft.idServicio
                            WHERE tsr.idSubReferencia IN (SELECT tfts.idSubReferencia 
                                                                FROM tFolioTransitorioSubReferencia tfts 
                                                                WHERE tfts.idFolioTransitorio = @idfoliotransitorio)
                                                   " + sIdSubreferencia + " " + sIdAduana + @"
                       group by cs.descripcion,cs.descripcionIngles,tcft.idIva";
            #endregion
        }
        // Datatable que retorna la consulta
        DataTable dtbGastos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        // Se agrega la informacion al datatable del sector E
        foreach (DataRow objRow in dtbGastos.Rows)
        {
            // Nuevo row de la datatable del sector E
            DataRow objNewRow = objOrdenVenta.dtbSectorE.NewRow();
            // Se inserta el servicio
            objNewRow[0] = objRow[0];
            // Se inserta el importa
            objNewRow[1] = "$" + fn_FormatearMoneda(objRow[1].ToString());
            // Se suma al total de importe
            objOrdenVenta.dTotalImporte += decimal.Parse(objRow[1].ToString().Trim());
            // Se calcula el iva
            decimal dIva = decimal.Parse(objRow[1].ToString().Trim()) * decimal.Parse(objRow[2].ToString().Trim()) * (decimal)0.01;
            // Se suma a total de iva
            objOrdenVenta.dTotalIva += dIva;

            //if (decimal.Parse(objRow[4].ToString()) != dIva)
            //{
            //    dIva = decimal.Parse(objRow[4].ToString());
            //}


            // Se inserta la taza de iva
            objNewRow[2] = decimal.Parse(objRow[2].ToString().ToString()) + "%";
            // Se inserta el iva
            objNewRow[3] = "$" + fn_FormatearMoneda(dIva.ToString());
            // Se calcula la retencion
            decimal dRetencion = decimal.Parse(objRow[1].ToString().Trim()) * decimal.Parse(objRow[3].ToString().Trim()) * (decimal)0.01;
            // Se suma al total de retencion
            objOrdenVenta.dTotalRetencion += dRetencion;
            // Se inserta la taza de retencion
            objNewRow[4] = (decimal.Parse(objRow[3].ToString())).ToString() + "%";
            // Se inserta la retencion
            objNewRow[5] = "$" + fn_FormatearMoneda(dRetencion.ToString());
            // Se calcula el total
            decimal dTotal = decimal.Parse(objRow[1].ToString().Trim()) + dIva - dRetencion;
            // Se suma al total de totales
            objOrdenVenta.dtotalFinal += dTotal;
            objNewRow[6] = "$" + fn_FormatearMoneda(dTotal.ToString());
            objOrdenVenta.dtbSectorE.Rows.Add(objNewRow);
        }
    }
    /// <summary>
    /// Funcion para obtener la información de los Impuestos de acuerdo a un folio transitorio y subreferencia
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_ObtenerInformacionImpuestosPdf_Masiva(OrdenVenta objOrdenVenta)
    {
        // Instancia clase conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la informacion
        string sQuery = "";
        if (objOrdenVenta.sRFC != "VME640813HF6") //Consulta general
        {
            if (objOrdenVenta.iIdOrdenVenta != 0)
            {
                sQuery = @"SELECT case when ci.idioma = 'Español' then cs.descripcion else cs.descripcionIngles end as sServicio,
                    SUM(tdov.importeConvertido) AS sImporte,     
                    CASE WHEN cs.cveSunServicio IN ('CGT000063','CGT000141') THEN ISNULL(cs.iva,0) ELSE ISNULL(tdov.tasaIva, 0) END AS sTasaIva,    
                    ISNULL(tdov.tasaRetencion, 0) AS sTasaRetencion,
                    cveSunServicio as sCveSunServicio
                    FROM tDetalleOrdenVenta tdov     
                    inner join tOrdenVenta tov on tdov.idOrdenVenta = tov.idOrdenVenta
                    inner join cServicio cs on tdov.idServicio = cs.idServicio
                    inner join cIdioma ci on tov.idLenguaje = ci.idIdioma
                    inner join cTipoOrdenVenta ctov on tdov.idTipoOrdenRegistro = ctov.idTipoOrdenVenta
                    WHERE tdov.idOrdenVenta =  " + objOrdenVenta.iIdOrdenVenta + @" AND ctov.tipoOrdenVenta = 'I' AND timbrado = 0 and tdov.idSubReferencia='" + objOrdenVenta.iIdSubreferencia + @"' 
                    GROUP BY ci.idioma, cs.descripcion, cs.descripcionIngles, cs.iva, tdov.tasaIva, tdov.tasaRetencion, cs.cveSunServicio; ";
            }
            else
            {
                sQuery = @"DECLARE @idfoliotransitorio int=" + objOrdenVenta.iIdFolioTransitorio + @"
                        DECLARE @idioma varchar(50)='" + objOrdenVenta.sIdioma + @"'
                        DECLARE @idmonedaPE int=(select top 1 idMoneda FROM tPolizaEgreso tpe inner JOIN tImpuesto ti on tpe.idPolizaEgreso = ti.idPoliza where ti.idSubreferenciaN='744028')
                        DECLARE @IdMoneda int =(select idMoneda from cMoneda where cveMoneda='" + objOrdenVenta.sMoneda + @"') 

                        SELECT 
                        case when (select SC.cveSunServicio + ' - ' + descripcion from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tsc.idServicioContribucion = ti.idServicioContribucion )) is null
                        then
                        		CASE WHEN (select SC.cveSunServicio + ' - ' + descripcion from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tI.idServicio and tSC.idClientePrimario = tsr.idClienteOperativo and tSC.idClienteSecundario = tsr.idClienteContable )) is null
                        		then
                        			(select (case when @idioma = 'Español' then SC.descripcion else SC.descripcionIngles end) from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tI.idServicio and tSC.idClientePrimario is null and tSC.idClienteSecundario is null ))
                        		else
                        			(select (case when @idioma = 'Español' then SC.descripcion else SC.descripcionIngles end) from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tI.idServicio and tSC.idClientePrimario = tsr.idClienteOperativo and tSC.idClienteSecundario = tsr.idClienteContable ))
                        		end
                        else 
                        		(select (case when @idioma = 'Español' then SC.descripcion else SC.descripcionIngles end) from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tsc.idServicioContribucion = ti.idServicioContribucion ))
                        end AS sServicio,
                        sum ((CASE WHEN @idmonedaPE !=@IdMoneda
									THEN CASE WHEN @IdMoneda =2
											THEN ti.Importe / " + objOrdenVenta.dTipoCambio + @" ELSE ti.Importe * " + objOrdenVenta.dTipoCambio + @"
									END
							ELSE
							ti.Importe
						END) )as Importe,
                        (select iva from cservicio where idservicio=(case when 
						(select SC.cveSunServicio + ' - ' + descripcion from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tsc.idServicioContribucion = ti.idServicioContribucion )) is null
						then
								-- OPCIONES CUANDO NO SE HIZO COMO DEBE
								CASE WHEN (select SC.cveSunServicio + ' - ' + descripcion from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tI.idServicio and tSC.idClientePrimario = tsr.idClienteOperativo and tSC.idClienteSecundario = tsr.idClienteContable )) is null
								then
									(select SC.idServicio from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tI.idServicio and tSC.idClientePrimario is null and tSC.idClienteSecundario is null ))
								else
									(select SC.idServicio from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tI.idServicio and tSC.idClientePrimario = tsr.idClienteOperativo and tSC.idClienteSecundario = tsr.idClienteContable ))
								end
						 else 
						(select SC.idServicio from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tsc.idServicioContribucion = ti.idServicioContribucion ))
						end)) AS sTasaIva,
                        '0' AS tasaRetencion,
						case when (select SC.cveSunServicio + ' - ' + descripcion from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tsc.idServicioContribucion = ti.idServicioContribucion )) is null
                        then
                        		CASE WHEN (select SC.cveSunServicio + ' - ' + descripcion from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tI.idServicio and tSC.idClientePrimario = tsr.idClienteOperativo and tSC.idClienteSecundario = tsr.idClienteContable )) is null
                        		then
                        			(select SC.cveSunServicio from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tI.idServicio and tSC.idClientePrimario is null and tSC.idClienteSecundario is null ))
                        		else
                        			(select SC.cveSunServicio from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tI.idServicio and tSC.idClientePrimario = tsr.idClienteOperativo and tSC.idClienteSecundario = tsr.idClienteContable ))
                        		end
                        else 
                        		(select SC.cveSunServicio from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tsc.idServicioContribucion = ti.idServicioContribucion ))
                        end AS sCveSunServicio
                        FROM  tImpuesto ti
                        JOIN tPolizaEgreso tpe ON ti.idPoliza = tpe.idPolizaEgreso
                        JOIN tSubReferencia tsr ON tsr.idSubReferencia = ti.idSubReferenciaN
                        INNER JOIN tFolioTransitorioSubReferencia tfts on tfts.idSubReferencia=tsr.idSubReferencia
                        INNER JOIN tFolioTransitorio tf ON tf.idFolioTransitorio=tfts.idFolioTransitorio
                        WHERE 
                        tf.idFolioTransitorio=@idfoliotransitorio 
                        and tsr.idSubReferencia in (" + objOrdenVenta.iIdSubreferencia + @")
                        AND ti.idImpuesto NOT IN (
                        							SELECT
                        								teti.idImpuesto
                        							FROM
                        								tEnvioTraficoImpuestos teti
                        							WHERE
                        								teti.idSubReferenciaOrigen = ti.idSubreferencia
                        						) AND ti.idFormaPago = 1
                        GROUP BY ti.idServicioContribucion,ti.idServicio,tsr.idClienteOperativo,tsr.idClienteContable;";

            }
        }
        else //Consulta solo para el cliente volkswagen VME640813HF6
        {

            if (objOrdenVenta.iIdOrdenVenta != 0)
            {
                sQuery = @"SELECT case when ci.idioma = 'Español' then cs.descripcion else cs.descripcionIngles end as  sServicio,
                        SUM(tdov.importeConvertido) AS sImporte,
                        ISNULL(tdov.tasaIva,0) AS sTasaIva,
                        ISNULL(tdov.tasaRetencion, 0) AS sTasaRetencion,
                        cveSunServicio as sCveSunServicio
                        FROM tDetalleOrdenVenta tdov
                        inner join tOrdenVenta tov on tdov.idOrdenVenta = tov.idOrdenVenta
                        inner join cServicio cs on tdov.idServicio = cs.idServicio
                        inner join cIdioma ci on tov.idLenguaje = ci.idIdioma
                        inner join cTipoOrdenVenta ctov on tdov.idTipoOrdenRegistro = ctov.idTipoOrdenVenta
                        WHERE tdov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + " AND ctov.tipoOrdenVenta = 'I' AND timbrado = 0 and tdov.idSubReferencia='" + objOrdenVenta.iIdSubreferencia + @"' 
                        GROUP BY ci.idioma, cs.descripcion, cs.descripcionIngles, cs.iva, tdov.tasaIva, tdov.tasaRetencion, cs.cveSunServicio; ";
            }
            else
            {
                sQuery = @"DECLARE @idfoliotransitorio int=" + objOrdenVenta.iIdFolioTransitorio + @"
                        DECLARE @idioma varchar(50)='" + objOrdenVenta.sIdioma + @"'
                        DECLARE @idmonedaPE int=(select top 1 idMoneda FROM tPolizaEgreso tpe inner JOIN tImpuesto ti on tpe.idPolizaEgreso = ti.idPoliza where ti.idSubreferenciaN='744028')
                        DECLARE @IdMoneda int =(select idMoneda from cMoneda where cveMoneda='" + objOrdenVenta.sMoneda + @"') 

                        SELECT 
                        case when (select SC.cveSunServicio + ' - ' + descripcion from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tsc.idServicioContribucion = ti.idServicioContribucion )) is null
                        then
                        		CASE WHEN (select SC.cveSunServicio + ' - ' + descripcion from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tI.idServicio and tSC.idClientePrimario = tsr.idClienteOperativo and tSC.idClienteSecundario = tsr.idClienteContable )) is null
                        		then
                        			(select (case when @idioma = 'Español' then SC.descripcion else SC.descripcionIngles end) from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tI.idServicio and tSC.idClientePrimario is null and tSC.idClienteSecundario is null ))
                        		else
                        			(select (case when @idioma = 'Español' then SC.descripcion else SC.descripcionIngles end) from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tI.idServicio and tSC.idClientePrimario = tsr.idClienteOperativo and tSC.idClienteSecundario = tsr.idClienteContable ))
                        		end
                        else 
                        		(select (case when @idioma = 'Español' then SC.descripcion else SC.descripcionIngles end) from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tsc.idServicioContribucion = ti.idServicioContribucion ))
                        end AS sServicio,
                        sum ((CASE WHEN @idmonedaPE !=@IdMoneda
									THEN CASE WHEN @IdMoneda =2
											THEN ti.Importe / " + objOrdenVenta.dTipoCambio + @" ELSE ti.Importe * " + objOrdenVenta.dTipoCambio + @"
									END
							ELSE
							ti.Importe
						END) )as Importe,
                        (select iva from cservicio where idservicio=(case when 
						(select SC.cveSunServicio + ' - ' + descripcion from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tsc.idServicioContribucion = ti.idServicioContribucion )) is null
						then
								-- OPCIONES CUANDO NO SE HIZO COMO DEBE
								CASE WHEN (select SC.cveSunServicio + ' - ' + descripcion from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tI.idServicio and tSC.idClientePrimario = tsr.idClienteOperativo and tSC.idClienteSecundario = tsr.idClienteContable )) is null
								then
									(select SC.idServicio from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tI.idServicio and tSC.idClientePrimario is null and tSC.idClienteSecundario is null ))
								else
									(select SC.idServicio from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tI.idServicio and tSC.idClientePrimario = tsr.idClienteOperativo and tSC.idClienteSecundario = tsr.idClienteContable ))
								end
						 else 
						(select SC.idServicio from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tsc.idServicioContribucion = ti.idServicioContribucion ))
						end)) AS sTasaIva,
                        '0' AS tasaRetencion,
						case when (select SC.cveSunServicio + ' - ' + descripcion from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tsc.idServicioContribucion = ti.idServicioContribucion )) is null
                        then
                        		CASE WHEN (select SC.cveSunServicio + ' - ' + descripcion from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tI.idServicio and tSC.idClientePrimario = tsr.idClienteOperativo and tSC.idClienteSecundario = tsr.idClienteContable )) is null
                        		then
                        			(select SC.cveSunServicio from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tI.idServicio and tSC.idClientePrimario is null and tSC.idClienteSecundario is null ))
                        		else
                        			(select SC.cveSunServicio from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tSC.idContribucion =  tI.idServicio and tSC.idClientePrimario = tsr.idClienteOperativo and tSC.idClienteSecundario = tsr.idClienteContable ))
                        		end
                        else 
                        		(select SC.cveSunServicio from cServicio SC where SC.idServicio = (select top 1 tSC.idServicio from tServicioContribucion tSC where tsc.idServicioContribucion = ti.idServicioContribucion ))
                        end AS sCveSunServicio
                        FROM  tImpuesto ti
                        JOIN tPolizaEgreso tpe ON ti.idPoliza = tpe.idPolizaEgreso
                        JOIN tSubReferencia tsr ON tsr.idSubReferencia = ti.idSubReferenciaN
                        INNER JOIN tFolioTransitorioSubReferencia tfts on tfts.idSubReferencia=tsr.idSubReferencia
                        INNER JOIN tFolioTransitorio tf ON tf.idFolioTransitorio=tfts.idFolioTransitorio
                        WHERE 
                        tf.idFolioTransitorio=@idfoliotransitorio 
                        and tsr.idSubReferencia in (" + objOrdenVenta.iIdSubreferencia + @")
                      
                        AND ti.idImpuesto NOT IN (
                        							SELECT
                        								teti.idImpuesto
                        							FROM
                        								tEnvioTraficoImpuestos teti
                        							WHERE
                        								teti.idSubReferenciaOrigen = ti.idSubreferencia
                        						) AND ti.idFormaPago = 1
                        GROUP BY ti.idServicioContribucion,ti.idServicio,tsr.idClienteOperativo,tsr.idClienteContable;";

            }
        }

        // Datatable que retorna la consulta
        DataTable dtbGastos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        // Se agrega la informacion al datatable del sector E
        foreach (DataRow objRow in dtbGastos.Rows)
        {
            // CGT000063 - IVA IMPUESTOS ADUANALES
            // CGT000141 - IVA PREVALIDACION
            // CGT000088 - PREVALIDACION

            // Nuevo row de la datatable del sector E
            DataRow objNewRow = objOrdenVenta.dtbSectorE.NewRow();
            // Se inserta el servicio
            objNewRow[0] = objRow[0];
            // Se inserta el importa    
            objNewRow[1] = objRow[4].ToString() != "CGT000063" ?
                                objRow[4].ToString() == "CGT000141" && objOrdenVenta.sRFC != "FMO8304236C5" ? "$0.00" //PARA FCA SE MUESTRA EL TOTAL EN EL IMPORTE
                                : "$" + fn_FormatearMoneda(objRow[1].ToString()) 
                            :objOrdenVenta.sRFC == "FMO8304236C5" ? "$" + fn_FormatearMoneda(objRow[1].ToString()) : "$0.00";
            // Se suma al total de importe
            objOrdenVenta.dTotalImporte += objRow[4].ToString() != "CGT000063" ?
                                                                        objRow[4].ToString() == "CGT000141" && objOrdenVenta.sRFC != "FMO8304236C5" ? 0
                                                                : decimal.Parse(objRow[1].ToString().Trim()) 
                                                    : objOrdenVenta.sRFC == "FMO8304236C5" ? decimal.Parse(objRow[1].ToString().Trim()) : 0;
            // Se calcula el iva
            decimal dIva = objRow[4].ToString() != "CGT000088" ?
                                                                objRow[4].ToString() != "CGT000063" ?
                                                                    objRow[4].ToString() == "CGT000141" ?
                                                                       objOrdenVenta.sRFC != "FMO8304236C5" ? decimal.Parse(objRow[1].ToString().Trim()) : 0
                                                                    :
                                                                        decimal.Parse(objRow[2].ToString().Trim())
                                                                 :
                                                                   objOrdenVenta.sRFC == "FMO8304236C5" ? 0 : decimal.Parse(objRow[1].ToString().Trim())
                                                        : decimal.Parse(objRow[2].ToString().Trim());
            // Se suma a total de iva
            objOrdenVenta.dTotalIva += dIva;
            // Se inserta la taza de iva
            objNewRow[2] = objRow[4].ToString() != "CGT000088" ? objRow[4].ToString() != "CGT000063" ?
                                                                    objRow[4].ToString() == "CGT000141" && objOrdenVenta.sRFC != "FMO8304236C5" ?
                                                                        decimal.Parse(objRow[2].ToString().Trim()) * 100
                                                                    :
                                                                        Math.Round((decimal.Parse(objRow[2].ToString()) * 100) / decimal.Parse(objRow[1].ToString()))
                                                                 :
                                                                   objOrdenVenta.sRFC == "FMO8304236C5" ? 0 : decimal.Parse(objRow[2].ToString().Trim()) * 100
                                                               : Math.Round((decimal.Parse(objRow[2].ToString()) * 100) / decimal.Parse(objRow[1].ToString()));

            //objRow[4].ToString() != "CGT000088" ?
            //                                                ((Math.Round((decimal.Parse(objRow[2].ToString()) * 100) / decimal.Parse(objRow[1].ToString()))).ToString()) + "%"
            //                                               :
            //                                                fn_FormatearMoneda((Math.Round((decimal.Parse(objRow[2].ToString()) * 100) / decimal.Parse(objRow[1].ToString()))).ToString()) + "%";
            //// Se inserta el iva
            objNewRow[3] = "$" + fn_FormatearMoneda(dIva.ToString());
            // Se calcula la retencion
            decimal dRetencion = decimal.Parse(objRow[1].ToString().Trim()) * decimal.Parse(objRow[3].ToString().Trim());
            // Se suma al total de retencion
            objOrdenVenta.dTotalRetencion += dRetencion;
            // Se inserta la taza de retencion
            objNewRow[4] = fn_FormatearMoneda((decimal.Parse(objRow[3].ToString()) * 100).ToString()) + "%";
            // Se inserta la retencion
            objNewRow[5] = "$" + fn_FormatearMoneda(dRetencion.ToString());
            // Se calcula el total
            //decimal dTotal = decimal.Parse(objRow[1].ToString().Trim()) + dIva - dRetencion;
            decimal dTotal = objRow[4].ToString() != "CGT000063" ? 
                                                        objRow[4].ToString() == "CGT000141" && objOrdenVenta.sRFC != "FMO8304236C5" ? dIva - dRetencion : decimal.Parse(objRow[1].ToString().Trim()) + dIva - dRetencion 
                                          : objOrdenVenta.sRFC == "FMO8304236C5" ? decimal.Parse(objRow[1].ToString().Trim())-dRetencion : dIva - dRetencion;
            // Se suma al total de totales
            objOrdenVenta.dtotalFinal += dTotal;
            objNewRow[6] = "$" + fn_FormatearMoneda(dTotal.ToString());
            objOrdenVenta.dtbSectorE.Rows.Add(objNewRow);
        }
    }
    /// <summary>
    /// Funcion para obtener la información de los Gastos de acuerdo a un folio transitorio y subreferencia
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_ObtenerInformacionGastosPdf_Masiva(OrdenVenta objOrdenVenta)
    {
        // Instancia clase conexion
        Conexion objConexion = new Conexion();
        string sQuery = "";
        // Query para obtener la informacion
        if (objOrdenVenta.iIdOrdenVenta != 0)
        {
            sQuery = @"SELECT case when ci.idioma = 'Español' then cs.descripcion else cs.descripcionIngles end as servicio,
                        SUM(tdov.importeConvertido) AS sImporte,
                        ISNULL(tdov.tasaIva, 0) AS sTasaIva,
                        ISNULL(tdov.tasaRetencion, 0) AS sTasaRetencion,
                        ISNULL(SUM(tdov.iva), 0) AS sIva,
                        ISNULL(SUM(tdov.retencion),0) AS sRet,
                        cm.cveMoneda as moneda
                        FROM tDetalleOrdenVenta tdov
                        inner join tOrdenVenta tov on tdov.idOrdenVenta = tov.idOrdenVenta
                        inner join cServicio cs on tdov.idServicio = cs.idServicio
                        inner join cMoneda cm on tov.idMoneda = cm.idMoneda
                        inner join cIdioma ci on tov.idLenguaje = ci.idIdioma
                        inner join cTipoOrdenVenta ctov on tdov.idTipoOrdenRegistro = ctov.idTipoOrdenVenta
                        WHERE tdov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @" 
                        AND(ctov.tipoOrdenVenta = 'G' AND timbrado = 0)
                        AND tdov.idSubReferencia IN (" + objOrdenVenta.iIdSubreferencia + ")" +
                       "GROUP BY tdov.idServicio, ci.idioma, cs.descripcion, cs.descripcionIngles,tasaIva, tasaRetencion, idTipoOrdenRegistro, tdov.cveMoneda, cm.cveMoneda";
        }
        else
        {
            sQuery = @"DECLARE @idfoliotransitorio int=" + objOrdenVenta.iIdFolioTransitorio + @"
                       DECLARE @idioma varchar(50)='" + objOrdenVenta.sIdioma + @"'
                         
                         --GASTOS
                        select distinct
                        (select (case when @idioma = 'Español' then cs.descripcion else cs.descripcionIngles end) from cservicio cs where cs.idServicio=tpsc.idServicio) AS sServicio,
                        (case when tfa.moneda!='" + objOrdenVenta.sMoneda + @"' THEN 
							CASE WHEN '" + objOrdenVenta.sMoneda + @"'='USD' THEN	
                        ROUND(SUM(dbo.fn_ConvertirValorMonedaMNX(tfa.moneda,(tsf.subtotal - tsf.descuento),tfa.tipoCambio,tsr.idTipoReferencia,tfa.UUID,tfa.serie,tfa.noFactura,tfa.idProveedor))/" + objOrdenVenta.dTipoCambio + @",2)
							ELSE
							ROUND(SUM(dbo.fn_ConvertirValorMonedaMNX(tfa.moneda,(tsf.subtotal - tsf.descuento),tfa.tipoCambio,tsr.idTipoReferencia,tfa.UUID,tfa.serie,tfa.noFactura,tfa.idProveedor))*" + objOrdenVenta.dTipoCambio + @",2)
							END
						ELSE
						ROUND(SUM(dbo.fn_ConvertirValorMonedaMNX(tfa.moneda,(tsf.subtotal - tsf.descuento),tfa.tipoCambio,tsr.idTipoReferencia,tfa.UUID,tfa.serie,tfa.noFactura,tfa.idProveedor)),2)
						END	)	
						AS IMPORTE,
                        ISNULL(tsf.porcentajeIVA, 0) AS sTasaIva,
                        (SUM(tsf.retencion) /  CASE WHEN SUM((tsf.subtotal - tsf.descuento)) = 0 THEN 1 ELSE SUM((tsf.subtotal - tsf.descuento)) END) AS tasaRetencion,
                        (case when tfa.moneda!='" + objOrdenVenta.sMoneda + @"' THEN 
							CASE WHEN '" + objOrdenVenta.sMoneda + @"'='USD' THEN	
                        ROUND(SUM(dbo.fn_ConvertirValorMonedaMNX(tfa.moneda,tsf.iva,tfa.tipoCambio,tsr.idTipoReferencia,tfa.UUID,tfa.serie,tfa.noFactura,tfa.idProveedor)/" + objOrdenVenta.dTipoCambio + @"),2)
							ELSE
							ROUND(SUM(dbo.fn_ConvertirValorMonedaMNX(tfa.moneda,tsf.iva,tfa.tipoCambio,tsr.idTipoReferencia,tfa.UUID,tfa.serie,tfa.noFactura,tfa.idProveedor)*" + objOrdenVenta.dTipoCambio + @"),2)
							END
						ELSE
						ROUND(SUM(dbo.fn_ConvertirValorMonedaMNX(tfa.moneda,tsf.iva,tfa.tipoCambio,tsr.idTipoReferencia,tfa.UUID,tfa.serie,tfa.noFactura,tfa.idProveedor)),2)
						END	)	as iva,
                        (case when tfa.moneda!='" + objOrdenVenta.sMoneda + @"' THEN 
							CASE WHEN '" + objOrdenVenta.sMoneda + @"'='USD' THEN	
                        ROUND(SUM(dbo.fn_ConvertirValorMonedaMNX(tfa.moneda,tsf.retencion,tfa.tipoCambio,tsr.idTipoReferencia,tfa.UUID,tfa.serie,tfa.noFactura,tfa.idProveedor)/" + objOrdenVenta.dTipoCambio + @"),2)
							ELSE
							ROUND(SUM(dbo.fn_ConvertirValorMonedaMNX(tfa.moneda,tsf.retencion,tfa.tipoCambio,tsr.idTipoReferencia,tfa.UUID,tfa.serie,tfa.noFactura,tfa.idProveedor)*" + objOrdenVenta.dTipoCambio + @"),2)
							END
						ELSE
						ROUND(SUM(dbo.fn_ConvertirValorMonedaMNX(tfa.moneda,tsf.retencion,tfa.tipoCambio,tsr.idTipoReferencia,tfa.UUID,tfa.serie,tfa.noFactura,tfa.idProveedor)),2)
						END	)	AS sRet,
                        (SELECT cm.cveMoneda FROM cMoneda cm WHERE cm.cveMoneda = '" + objOrdenVenta.sMoneda + @"') as idMoneda
                        FROM tServicioFactura tsf
                        inner join tFactura tfa ON tfa.idFactura = tsf.idFactura
                        inner join tProvServicioConcepto tpsc on tpsc.idProvServicioConcepto = tsf.idProvServicioConcepto
                        inner join tSubReferencia tsr on tfa.idSubReferencia = tsr.idSubReferencia
                        INNER JOIN tFolioTransitorioSubReferencia tfts on tfts.idSubReferencia=tsr.idSubReferencia
                        inner join tFolioTransitorio tf on tf.idFolioTransitorio=tfts.idFolioTransitorio
                        WHERE tfa.idSubReferencia IN (SELECT tfts.idSubReferencia
                        													FROM tFolioTransitorioSubReferencia tfts
                        													WHERE tfts.idFolioTransitorio = @idFolioTransitorio) 
                        and tsr.idSubReferencia in (" + objOrdenVenta.iIdSubreferencia + @")
                       
                        AND tsf.idServicioFactura NOT IN (SELECT tetg.idServicioFactura
                        																FROM tEnvioTraficoGastos tetg
                        																WHERE tetg.idSubReferenciaOrigen = tfa.idSubReferencia) 
                        							AND tfa.idCliente NOT IN (SELECT tcl.idCliente
                        														FROM tCliente tcl 
                        														WHERE ((TRIM(tcl.rfc) IN (SELECT TRIM(tc.rfc) FROM tComitente tc)))) 
                        							AND tfa.idEstatusFactura != 20
                        							
                        group by tpsc.idServicio,tsf.porcentajeIVA,tfa.moneda";

        }
        // Datatable que retorna la consulta
        DataTable dtbGastos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        // Se agrega la informacion al datatable del sector E
        foreach (DataRow objRow in dtbGastos.Rows)
        {
            // Nuevo row de la datatable del sector E
            DataRow objNewRow = objOrdenVenta.dtbSectorE.NewRow();
            // Se inserta el servicio
            objNewRow[0] = objRow[0];
            // Se inserta el importe
            objNewRow[1] = "$" + fn_FormatearMoneda(objRow[1].ToString());
            // Se suma al total de importe
            objOrdenVenta.dTotalImporte += decimal.Parse(objRow[1].ToString().Trim());
            decimal dIva = 0;
            if (objOrdenVenta.bDesglosarIva)
            {
                // Verifica si hay iva 
                if (objRow[1].ToString() == "" || objRow[2].ToString() == "")
                {
                    dIva = 0;
                }
                else
                {
                    // Se calcula el iva
                    dIva = objRow[6].ToString() != "MXN" ? decimal.Parse(objRow[1].ToString().Trim()) * decimal.Parse(objRow[2].ToString().Trim()) : decimal.Parse(objRow[4].ToString());
                }
                dIva = Math.Truncate(100 * dIva) / 100;
                // Se suma a total de iva
                objOrdenVenta.dTotalIva += dIva;
                // Se inserta la taza de iva
                objNewRow[2] = fn_FormatearMoneda((decimal.Parse((objRow[2].ToString() == "" ? "0" : objRow[2].ToString())) * 100).ToString()).ToString() + "%";
                // Se inserta el iva
                objNewRow[3] = "$" + fn_FormatearMoneda(dIva.ToString());
            }
            else
            {
                // Verifica si hay iva 
                if (objRow[1].ToString() == "" || objRow[2].ToString() == "")
                {
                    dIva = 0;
                }
                else
                {
                    // Se calcula el iva
                    dIva = decimal.Parse((objRow[1].ToString() == "" ? "0" : objRow[1].ToString())) * decimal.Parse((objRow[2].ToString() == "" ? "0" : objRow[2].ToString()));
                }
                // Se suma a total de iva
                objOrdenVenta.dTotalIva += dIva;
                // Se inserta la taza de iva
                objNewRow[2] = "0%";
                // Se inserta el iva
                objNewRow[3] = "$0.00";
            }
            // Se calcula la retencion
            //decimal dRetencion = decimal.Parse(objRow[5].ToString().Trim());

            decimal dTasaRetencion = decimal.Parse(objRow[3].ToString().Trim());
            // Calcula la retención.
            decimal dRetencion = dRetencion = objRow[6].ToString() != "MXN" ?
                                dTasaRetencion * decimal.Parse(objRow[1].ToString().Trim()) :
                                decimal.Parse(objRow[5].ToString().Trim());

            // Se suma al total de retencion
            objOrdenVenta.dTotalRetencion += dRetencion;
            // Se inserta la taza de retencion
            objNewRow[4] = decimal.Parse(objRow[3].ToString().Trim()) * 100 + "%";
            // Se inserta la retencion
            objNewRow[5] = "$" + fn_FormatearMoneda(dRetencion.ToString());
            // Se calcula el total
            decimal dTotal = decimal.Parse(objRow[1].ToString().Trim()) + dIva - dRetencion;
            // Se suma al total de totales
            objOrdenVenta.dtotalFinal += dTotal;
            objNewRow[6] = "$" + fn_FormatearMoneda(dTotal.ToString());
            objOrdenVenta.dtbSectorE.Rows.Add(objNewRow);
        }
    }
    /// <summary>
    /// Funcion para obtener la información de los Gastos Comprobados de acuerdo a un folio transitorio y subreferencia
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_ObtenerGastosComprobados_Masiva(OrdenVenta objOrdenVenta)
    {
        // Instanciar conexion
        Conexion objConexion = new Conexion();
        string sQuery = "";
        //idCliente           nomCliente               rfc
        //    1867    LIVINGSTON INTERNATIONAL INC EXTLIVIN0001


        sQuery = "SELECT CASE WHEN idCliente=1867 THEN 1 ELSE 0 END FROM tFolioTransitorio WHERE idFolioTransitorio=" + objOrdenVenta.iIdFolioTransitorio;
        // Ejecutar la query
        string[] arrResultado = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        // Cliente Livingston
        if (arrResultado[1] == "1")
        {
            // Query
            if (objOrdenVenta.iIdOrdenVenta != 0)
            {
                sQuery = @"SELECT ROUND(SUM(a.suma),2,1)
                        FROM ((SELECT CASE WHEN tf.moneda = '" + objOrdenVenta.sMoneda + @"' THEN tf.monto
                            ELSE CASE WHEN tf.moneda='USD'
                                    THEN SUM(tf.monto) * (SELECT tipoCambio FROM tOrdenVenta WHERE idOrdenVenta=" + objOrdenVenta.iIdOrdenVenta + @")  
                                    ELSE SUM(tf.monto) / (SELECT tipoCambio FROM tOrdenVenta WHERE idOrdenVenta=" + objOrdenVenta.iIdOrdenVenta + @") END
                            END suma
                            FROM tFactura tf 
                            INNER JOIN tSubReferencia tsr
	                            ON tsr.idSubReferencia=tf.idSubReferencia
                            WHERE tsr.idSubreferencia IN (" + objOrdenVenta.iIdSubreferencia + @" ) 
                            AND tf.idFactura IN (select DISTINCT(idFactura) from tDetalleOrdenVenta where idOrdenVenta=" + objOrdenVenta.iIdOrdenVenta + @")
                            GROUP BY tf.moneda, tf.monto) 

                            UNION

                            (SELECT CASE WHEN '" + objOrdenVenta.sMoneda + @"' = 'USD' THEN SUM(ti.Importe) / (SELECT tipoCambio FROM tOrdenVenta WHERE idOrdenVenta=" + objOrdenVenta.iIdOrdenVenta + @")
                                    ELSE SUM(ti.Importe) END
                            suma
                            FROM tImpuesto ti
                            INNER JOIN tSubReferencia tsr
	                            ON tsr.idSubReferencia=ti.idSubReferenciaN
                            WHERE tsr.idSubreferencia IN (" + objOrdenVenta.iIdSubreferencia + @" ))
                        ) a";
            }
            else
            {
                sQuery = @"SELECT ROUND(SUM(a.suma),2,1)
                        FROM ((SELECT CASE WHEN tf.moneda = '" + objOrdenVenta.sMoneda + @"' THEN tf.monto
                            ELSE CASE WHEN tf.moneda='" + objOrdenVenta.sMoneda + @"'
                                    THEN SUM(tf.monto) * " + objOrdenVenta.dTipoCambio + @"
                                    ELSE SUM(tf.monto) / " + objOrdenVenta.dTipoCambio + @" END
                            END suma
                            FROM tFactura tf 
                            INNER JOIN tSubReferencia tsr ON tsr.idSubReferencia=tf.idSubReferencia
							JOIN 	tServicioFactura tsf ON tsf.idFactura=tf.idFactura
                            WHERE tsr.idSubreferencia IN (" + objOrdenVenta.iIdSubreferencia + @" )
							AND tsf.idServicioFactura NOT IN (SELECT tetg.idServicioFactura FROM tEnvioTraficoGastos tetg WHERE tetg.idSubReferenciaOrigen = tf.idSubReferencia) 
							AND tf.idCliente IN (SELECT tcl.idCliente FROM tCliente tcl WHERE((TRIM(tcl.rfc) IN (SELECT TRIM(tc.rfc)FROM tComitente tc))) ) 
							AND tf.idEstatusFactura != 20
							AND ISNULL(tf.honorarios,0)=0
                            GROUP BY tf.moneda, tf.monto) 

                            UNION

                            (SELECT CASE WHEN '" + objOrdenVenta.sMoneda + @"' = 'USD' THEN SUM(ti.Importe) / " + objOrdenVenta.dTipoCambio + @"
                                    ELSE SUM(ti.Importe) END
                            suma
                            FROM tImpuesto ti
                            INNER JOIN tSubReferencia tsr
	                            ON tsr.idSubReferencia=ti.idSubReferenciaN
                            WHERE tsr.idSubreferencia IN (" + objOrdenVenta.iIdSubreferencia + @")
                            --AND ti.idImpuesto NOT IN (SELECT teti.idImpuesto FROM tEnvioTraficoImpuestos teti WHERE teti.idSubReferenciaOrigen = ti.idSubreferencia) 
							--AND ti.idFormaPago = 1
                            )) a";
            }
        }
        else
        {
            // Query
            sQuery = "SELECT SUM(suma) " +
                            "FROM ( " +
                            "SELECT CASE WHEN " +
                            "    tf.moneda = ( " +
                            "         '" + objOrdenVenta.sMoneda + "' " +
                            "    ) THEN  " +
                            "        tf.monto " +
                            "    ELSE  " +
                            "        CASE WHEN " +
                            "            tf.moneda = 'USD' " +
                            "        THEN  " +
                            "            tf.monto * ( " +
                            "                SELECT TOP 1 tipocambio " +
                            "                FROM tFacturaDirectaCompras_ION tfdc " +
                            "                WHERE tfdc.idFactura = tf.idFactura " +
                            "            ) " +
                            "        ELSE  " +
                            "            tf.monto / ( " +
                            "                SELECT TOP 1 tipocambio " +
                            "                FROM tFacturaDirectaCompras_ION tfdc " +
                            "                WHERE tfdc.idFactura = tf.idFactura " +
                            "            ) " +
                            "        END " +
                            "    END AS suma " +
                            "FROM  " +
                            "tFactura tf  " +
                            "WHERE idSubReferencia IN (" + objOrdenVenta.iIdSubreferencia + ") " +
                            "GROUP BY tf.moneda, tf.noFactura, tf.monto, tf.idFactura " +
                            ") AS Source";
        }
        // Ejecutar la query
        arrResultado = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        // Comprueba que no haya habido error
        if (arrResultado[0] == "1")
        {
            if (arrResultado[1] == "0" || String.IsNullOrEmpty(arrResultado[1]))
            {
                //Se retorna el sResultado en caso de error
                objOrdenVenta.iResultado = 0;
                //Se retorna mensaje de error
                objOrdenVenta.sMensaje += "Gastos comprobados,";
            }
            else
            {
                // Guardar valor
                objOrdenVenta.sGastos = arrResultado[1].ToString();
            }
        }
    }
    /// <summary>
    /// Funcion para obtener la información de los Gastos ya Timbrados de acuerdo a un folio transitorio y subreferencia
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_ObtenerInformacionTimbradoPdf_Masiva(OrdenVenta objOrdenVenta)
    {
        // Instancia clase conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la informacion
        string sQuery = @"SELECT
                        case when ci.idioma = 'Español' then cs.descripcion else cs.descripcionIngles end as sServicio,     
                        SUM(importeConvertido),
                        tasaIva,
                        ISNULL(tasaRetencion, 0)
                        FROM tDetalleOrdenVenta tdov
                        inner join tOrdenVenta tov on tdov.idOrdenVenta = tov.idOrdenVenta
                        inner join tFolioTransitorioSubReferencia tfts on tfts.idFolioTransitorio=tov.idFolioTransitorio 
                        inner join cServicio cs on tdov.idServicio = cs.idServicio
                        inner join cIdioma ci on tov.idLenguaje = ci.idIdioma
                        WHERE tdov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @" AND timbrado = 1 and tfts.idSubReferencia=" + objOrdenVenta.iIdSubreferencia + @"
                        GROUP BY ci.idioma, cs.descripcion, cs.descripcionIngles, tasaIva, tasaRetencion, idTipoOrdenRegistro";
        // Datatable que retorna la consulta
        DataTable dtbGastos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        // Se agrega la informacion al datatable del sector E
        foreach (DataRow objRow in dtbGastos.Rows)
        {
            // Nuevo row de la datatable del sector E
            DataRow objNewRow = objOrdenVenta.dtbSectorE.NewRow();
            // Se inserta el servicio
            objNewRow[0] = objRow[0];
            // Se inserta el importa
            objNewRow[1] = "$" + fn_FormatearMoneda(objRow[1].ToString());
            // Se suma al total de importe
            objOrdenVenta.dTotalImporte += decimal.Parse(objRow[1].ToString().Trim());
            // Se calcula el iva
            decimal dIva = decimal.Parse(objRow[1].ToString().Trim()) * decimal.Parse(objRow[2].ToString().Trim()) * (decimal)0.01; // Se usa para convertir la tasa de iva a decimal.
            // Se suma a total de iva
            objOrdenVenta.dTotalIva += dIva;
            // Se inserta la taza de iva
            objNewRow[2] = decimal.Parse(objRow[2].ToString().ToString()) + "%";
            // Se inserta el iva
            objNewRow[3] = "$" + fn_FormatearMoneda(dIva.ToString());
            // Se calcula la retencion
            decimal dRetencion = (decimal.Parse(objRow[1].ToString().Trim()) * decimal.Parse(objRow[3].ToString().Trim())) / 100;
            // Se suma al total de retencion
            objOrdenVenta.dTotalRetencion += dRetencion;
            // Se inserta la taza de retencion
            objNewRow[4] = (decimal.Parse(objRow[3].ToString())).ToString() + "%";
            // Se inserta la retencion
            objNewRow[5] = "$" + fn_FormatearMoneda(dRetencion.ToString());
            // Se calcula el total
            decimal dTotal = decimal.Parse(objRow[1].ToString().Trim()) + dIva - dRetencion;
            // Se suma al total de totales
            objOrdenVenta.dtotalFinal += dTotal;
            objNewRow[6] = "$" + fn_FormatearMoneda(dTotal.ToString());
            objOrdenVenta.dtbSectorE.Rows.Add(objNewRow);
        }
    }
    /// <summary>
    /// Funcion para obtener la información de los Anticipos de acuerdo a un folio transitorio y subreferencia
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    private void fn_ObtenerInformacionAnticipo_Masiva(OrdenVenta objOrdenVenta)
    {
        // Instancia clase conexion
        Conexion objConexion = new Conexion();
        // Query para obtener la informacion
        string sQuery = "";
        if (objOrdenVenta.iIdOrdenVenta != 0)
        {
            sQuery = @"SELECT 
	                        CASE WHEN ISNULL(ta.monedaOriginal, 'MXN') != (
		                        SELECT (SELECT cm.cveMoneda FROM cMoneda cm WHERE cm.idMoneda = tov.idMoneda)
		                        FROM tOrdenVenta tov
		                        WHERE tov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @"
	                        ) THEN -- Realizar conversion
		                        CASE WHEN ISNULL(ta.monedaOriginal, 'MXN') = 'MXN' THEN -- MXN -> USD
			                        ta.fGastosTerceros / ISNULL(ta.tipocambio, 1)
		                        ELSE -- USD -> MXN
			                        ta.fGastosTerceros * ISNULL(ta.tipocambio, 1)
		                        END
	                        ELSE -- No aplica conversion
		                        ta.fGastosTerceros
	                        END,  -- Obtener el monto en que se va a facturar
	                        CASE WHEN ISNULL(ta.monedaOriginal, 'MXN') != (
		                        SELECT (SELECT cm.cveMoneda FROM cMoneda cm WHERE cm.idMoneda = tov.idMoneda)
		                        FROM tOrdenVenta tov
		                        WHERE tov.idOrdenVenta = " + objOrdenVenta.iIdOrdenVenta + @"
	                        ) THEN -- Realizar conversion
		                        CASE WHEN ISNULL(ta.monedaOriginal, 'MXN') = 'MXN' THEN -- MXN -> USD
			                        ta.montoTransaccion / ISNULL(ta.tipocambio, 1)
		                        ELSE -- USD -> MXN
			                        ta.montoTransaccion * ISNULL(ta.tipocambio, 1)
		                        END
	                        ELSE -- No aplica conversion
		                        ta.montoTransaccion
	                        END
                        FROM
	                        tAnticipo ta
                        WHERE
	                        ta.idSubreferencia IN (" + objOrdenVenta.iIdSubreferencia + ");";//
        }
        else
        {
            sQuery = @"SELECT 
	                        CASE WHEN ISNULL(ta.monedaOriginal, 'MXN') != ('" + objOrdenVenta.sMoneda + @"' )--PONER MONEDA
							THEN -- Realizar conversion
									CASE WHEN ISNULL(ta.monedaOriginal, 'MXN') = 'MXN' THEN -- MXN -> USD
			                        ta.fGastosTerceros / ISNULL(ta.tipocambio, 1)
									ELSE -- USD -> MXN
			                        ta.fGastosTerceros * ISNULL(ta.tipocambio, 1)
									END
	                        ELSE -- No aplica conversion
		                        ta.fGastosTerceros
	                        END,  -- Obtener el monto en que se va a facturar
							CASE WHEN ISNULL(ta.monedaOriginal, 'MXN') != ('" + objOrdenVenta.sMoneda + @"')--PONER MONEDA
							THEN -- Realizar conversion
		                        CASE WHEN ISNULL(ta.monedaOriginal, 'MXN') = 'MXN' THEN -- MXN -> USD
			                        ta.montoTransaccion / ISNULL(ta.tipocambio, 1)
									ELSE -- USD -> MXN
			                        ta.montoTransaccion * ISNULL(ta.tipocambio, 1)
		                        END
	                        ELSE -- No aplica conversion
		                        ta.montoTransaccion
	                        END
                    FROM tAnticipo ta
                    WHERE ta.idSubreferencia IN (" + objOrdenVenta.iIdSubreferencia + ");";
        }
        // Se ejecuta la consulta
        List<string> lstAnticipo = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
        decimal dGastos = 0.00M;
        decimal dTotal = 0.00M;
        // Verifica que se halla consultado correctamente
        if (lstAnticipo[0] == "1" && lstAnticipo.Count > 1)
        {
            for (int i = 0; i < lstAnticipo.Count(); i++)
            {
                if (i > 0)
                {
                    if ((i % 2) == 0)
                    {
                        dTotal += decimal.Parse(lstAnticipo[i]);
                    }
                    else
                    {
                        dGastos += decimal.Parse(lstAnticipo[i]);
                    }
                }
            }
        }

        // Convierte el resultado a decimal
        objOrdenVenta.dAnticipoGastos = dGastos;
        objOrdenVenta.dAnticipoImpuestos = dTotal - dGastos;

        // Manda llamar a funcion que actualiza registros de anticipo
        //objOrdenVenta.fn_ActualizarAnticipos(objOrdenVenta);
        // Verifica el tipo de orden de venta
        if (objOrdenVenta.sTipoOrden.Contains("G"))
        {
            objOrdenVenta.dAnticipos += objOrdenVenta.dAnticipoGastos;
        }
        if (objOrdenVenta.sTipoOrden.Contains("I"))
        {
            objOrdenVenta.dAnticipos += objOrdenVenta.dAnticipoImpuestos;
        }
    }
    /// <summary>
    /// Obtiene información básica para las órdenes de venta
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    public void fn_ObtenerDatosOrdenVenta(OrdenVenta objOrdenVenta)
    {
        Conexion objConexion = new Conexion();
        string[] arrAtributos = { "sFolioOrdenVenta", "sFolioSunSystem", "sFolio", "sNombreCliente", "sRefOperativa", "sEstado", "sTipoOrden",
            "sFecha", "sCuentaGastos", "sOficina", "iIdEstatusOV"};

        string sQuery = @"SELECT TOP 1
	                tov.folioOrdenVenta AS sFolioOrdenVenta,
	                REPLACE(REPLACE(REPLACE(ISNULL(tov.folioSun, 'No recibido'), CHAR(13), ''), CHAR(10), ''), CHAR(34), '') AS sFolioSunSystem,
	                tft.folioTransitorio AS sFolio,
	                (select nomCliente from tCliente where idCliente=tft.idCliente) AS sNombreCliente,
	                ((SELECT TOP 1 tsr.refOperativa FROM tSubReferencia tsr WHERE tsr.idSubReferencia IN  ( SELECT idSubReferencia FROM tFolioTransitorioSubReferencia tfts WHERE tfts.idFolioTransitorio = tft.idFolioTransitorio) ORDER BY refOperativa)) AS sRefOperativa,
	                ce.estatus AS sEstado,
	                cto.nombre AS sTipoOrden,
	                CONVERT( VARCHAR, tov.fechaAlta, 105 ) AS sFecha,
	                tov.cuentaGastos AS sCuentaGastos,
	                co.oficina AS sOficina,
	                ce.idEstatusOrdenVenta AS iIdEstatusOV
                FROM
	                tFolioTransitorio tft 
	                INNER JOIN tOrdenVenta tov ON tov.idFolioTransitorio = tft.idFolioTransitorio
	                INNER JOIN cTipoOrdenVenta cto ON tov.idTipoOrdenVenta = cto.idTipoOrdenVenta
	                INNER JOIN cIdioma ci ON tov.idLenguaje = ci.idIdioma
	                INNER JOIN cMoneda cm ON tov.idMoneda = cm.idMoneda
	                INNER JOIN cOficinaFacturacion co ON tov.idOficina = co.idOficinaFacturacion
	                INNER JOIN cEstatusOrdenVenta ce ON tov.idEstatus = ce.idEstatusOrdenVenta
	                LEFT JOIN cIva civ ON tov.idIva = civ.idIva
	                left JOIN  (select idOrdenVentaOriginal
				                from tOrdenVentaEnlazada 
				                group by idOrdenVentaOriginal) as toveo on tov.idOrdenVenta = toveo.idOrdenVentaOriginal
	                LEFT JOIN tOrdenVentaEnlazada toved on tov.idOrdenVenta = toved.idOrdenVentaDerivada
	                LEFT JOIN (select folioOrdenVenta, ION_FLAG
			                from tOrdenVenta_ION where ION_FLAG = 8
			                group by folioOrdenVenta, ION_FLAG) tovi on tov.folioOrdenVenta = tovi.folioOrdenVenta 
	                left join (select idFacturaTimbrador,folioOVNADSI from tFacturaTimbrador group by folioOVNADSI,idFacturaTimbrador) tfct on tfct.folioOVNADSI=tov.folioOrdenVenta 
	                WHERE tov.idOrdenVenta =" + objOrdenVenta.iIdOrdenVenta;
        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<OrdenVenta>(sQuery, arrAtributos, objOrdenVenta);
        
        //"sFolioOrdenVenta", "sFolioSunSystem", "sFolio", "sNombreCliente", "sRefOperativa", "sEstado", "sTipoOrden","sFecha", "sCuentaGastos", "sOficina", "iIdEstatusOV"
        //Se asigna el resultado
        objOrdenVenta.iResultado = 1;
    }

    /// <summary>
    /// Descarga en un zip las órdenes de venta 
    /// </summary>
    /// <param name="arrOrdenVenta">Lista de ordenes de venta a descargar</param>
    /// <param name="objOrdenVenta"></param>
    /// <param name="iTipo">Tipo de zip, sea agrupado por ref operativa (0) o todas juntas (1)</param>
    public void fn_DescargaMasivaArchivosZIP(string[] arrOrdenVenta, OrdenVenta objOrdenVenta, int iTipo)
    {
        //Se instancian los objetos y variables
        var objUtilerias = new Utilerias();
        var objConexion = new Conexion();
        string sFecha = DateTime.Now.ToString("ddMMyyyyhhmmss");

        var iNumeroOVNoEncontradas = 0;

        //Agrega la lista de OV a una tabla
        string[] arrColumnasArchivo = new string[] { "sData" };
        var dt_ArchivoOV = new DataTable();
        objUtilerias.fn_GeneraDataTable(dt_ArchivoOV, arrColumnasArchivo);
        string sOrdenVenta = "";
        //Crea una tabla con la id de orden venta a descargar 
        foreach(var idOrdenVenta in arrOrdenVenta)
        {
            dt_ArchivoOV.Rows.Add(idOrdenVenta);
            sOrdenVenta = sOrdenVenta + idOrdenVenta + ",";
        }

        //Comprueba que todas las solicitudes tengan archivos en S3, y si no, trata de recuperarlos 
        fn_ValidarFacturaTimbradorArr(sOrdenVenta);

        try
        {
            //Aquí se guardarán temporalmente todos los documentos para evitar descargas duplicadas
            string sPathRecopilatorio = HttpContext.Current.Server.MapPath("../../Documentos/FacturaTimbrador/FacturaZIP/DocumentosRecopilatorio" + sFecha);
            if (!Directory.Exists(sPathRecopilatorio))
            {
                Directory.CreateDirectory(sPathRecopilatorio);
            }
            //Generar carpeta donde se guardarán archivos agrupados
            string sPath = HttpContext.Current.Server.MapPath("../../Documentos/FacturaTimbrador/FacturaZIP/Documentos" + sFecha);
            if (!Directory.Exists(sPath))
            {
                Directory.CreateDirectory(sPath);
            }

            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_ConsultaArchivosOV", 0, true);
            if (sRes == "1")
            {
                try
                {
                    /*
                    //Aquí se guardarán temporalmente todos los documentos para evitar descargas duplicadas
                    string sPathRecopilatorio = HttpContext.Current.Server.MapPath("../../Documentos/FacturaTimbrador/FacturaZIP/DocumentosRecopilatorio" + sFecha);
                    if (!Directory.Exists(sPathRecopilatorio))
                    {
                        Directory.CreateDirectory(sPathRecopilatorio);
                    }

                    //Generar carpeta donde se guardarán archivos agrupados
                    string sPath = HttpContext.Current.Server.MapPath("../../Documentos/FacturaTimbrador/FacturaZIP/Documentos" + sFecha);
                    if (!Directory.Exists(sPath))
                    {
                        Directory.CreateDirectory(sPath);
                    }*/

                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSPTabla("@tIdOrdenVenta", dt_ArchivoOV);

                    //Llama al SP para obtener tabla con: OrdenVenta, ReferenciaOperativa, rutas3, nombrePDF, nombreXML 
                    DataTable sResOut = objConexion.ejecutarProcRegistroMultiplesData();

                    //Descarga todos los archivos relacionados
                    foreach (DataRow row in sResOut.Rows)
                    {   //Extraemos individualmente los valores para que el código sea legible
                        var sNomPDF = row[0].ToString();
                        var sNomXML = row[1].ToString();
                        var sRutaPDF = row[2].ToString();
                        var sRutaXML = row[3].ToString();
                        var sRutaS3 = row[4].ToString();
                        var sFolioOrdenVenta = row[5].ToString();
                        var sRefOperativa = row[6].ToString();

                        //Descarga si existen, descarga los archivos en la carpeta
                        ServicioS3 servicioS3 = new ServicioS3();
                        servicioS3.sRutaCarpetaDescarga = sPathRecopilatorio;

                        if (!string.IsNullOrEmpty(sNomPDF) && !File.Exists(sPathRecopilatorio + '\\' + sNomPDF))
                        {
                            //servicioS3.fn_BuscarRutasMostrar(servicioS3, /*idFacturaTimbrador*/ );
                            //servicioS3.sRutaCarpetaDescargaVirtual = "";
                            servicioS3.sRutaFileS3 = sRutaS3 + "/" + sNomPDF;
                            servicioS3.sNombreArchivo = sNomPDF;
                            servicioS3.fn_ServiciosS3(servicioS3, "Descargar");
                            bool ResPdf = servicioS3.bResultado;
                            if (!ResPdf)
                            {
                                iNumeroOVNoEncontradas++;
                            }
                        }

                        if (!string.IsNullOrEmpty(sNomXML) && !File.Exists(sPathRecopilatorio + '\\' + sNomXML))
                        {
                            servicioS3.sRutaFileS3 = sRutaS3 + "/" + sNomXML;
                            servicioS3.sNombreArchivo = sNomXML;
                            servicioS3.fn_ServiciosS3(servicioS3, "Descargar"); ;
                            bool ResXml = servicioS3.bResultado;
                            if (!ResXml)
                            {
                                iNumeroOVNoEncontradas++;
                            }
                        }

                        //Se genera la estructura agrupada en caso de proceder
                        if(iTipo == 0)
                        {
                            //Se genera la carpeta de la referencia operativa en caso de no existir, o una carpeta para la orden de venta si no tiene referencia operativa
                            string localPath = "";
                            if (string.IsNullOrEmpty(sRefOperativa))
                                localPath = HttpContext.Current.Server.MapPath("../../Documentos/FacturaTimbrador/FacturaZIP/Documentos" + sFecha + "/SRO-" + sFolioOrdenVenta);
                            else
                                localPath = HttpContext.Current.Server.MapPath("../../Documentos/FacturaTimbrador/FacturaZIP/Documentos" + sFecha + "/" + sRefOperativa.Replace('/', '-'));

                            if (!Directory.Exists(localPath))
                            {
                                Directory.CreateDirectory(localPath);
                            }

                            //Si tiene un pdf, buscará el archivo en el recopilatorio y lo pasará a la carpeta correspondiente
                            if (!string.IsNullOrEmpty(sNomPDF))
                            {
                                if (File.Exists(sPathRecopilatorio + '\\' + sNomPDF))
                                    File.Copy(sPathRecopilatorio + '\\' + sNomPDF, localPath + '\\' + sNomPDF);

                            }

                            //Si tiene un XML, buscará el archivo en el recopilatorio y lo pasará a la carpeta correspondiente
                            if (!string.IsNullOrEmpty(sNomXML))
                            {
                                if (File.Exists(sPathRecopilatorio + '\\' + sNomXML))
                                    File.Copy(sPathRecopilatorio + '\\' + sNomXML, localPath + "\\" + sNomXML);
                            }

                        }
                    }

                    //Generamos el zip y borramos las carpetas 


                    if(iTipo == 0)
                    {
                        //Generar zip y asignarlo
                        ArchivoZip objArchivoZIP = new ArchivoZip();
                        objArchivoZIP.fn_ComprimirCarpetaZIP(sPath, "Documentos" + sFecha, "FacturaTimbrador/FacturaZIP");

                       
                    }
                    else
                    {
                        //Generar zip y asignarlo
                        ArchivoZip objArchivoZIP = new ArchivoZip();
                        objArchivoZIP.fn_ComprimirCarpetaZIP(sPathRecopilatorio, "Documentos" + sFecha, "FacturaTimbrador/FacturaZIP");
                        /*
                        objOrdenVenta.sRuta = "../../Documentos/FacturaTimbrador/FacturaZIP/Documentos" + sFecha + ".zip";
                        objOrdenVenta.iResultado = 1;
                        objOrdenVenta.sMensaje = "Se está descargando su .zip:";*/
                    }
                    //Asignamos los datos de respuesta
                    objOrdenVenta.sRuta = "../../Documentos/FacturaTimbrador/FacturaZIP/Documentos" + sFecha + ".zip";
                    objOrdenVenta.iResultado = 1;
                    objOrdenVenta.sMensaje = "Se está descargando su .zip:";

                    //Borrar carpeta
                    string[] ficherosCarpeta = Directory.GetDirectories(sPath);
                    foreach (string ficheroActual in ficherosCarpeta)
                        Directory.Delete(ficheroActual, true);
                    Directory.Delete(sPath, true);

                    if (Directory.Exists(sPathRecopilatorio))
                    Directory.Delete(sPathRecopilatorio, true);

                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objOrdenVenta.iResultado = 0;
                    objOrdenVenta.sMensaje = "Error al consultar la información: " + ex.Message.ToString();

                    //Borrar carpetas en caso de error, para que no se queden archivos muertos
                    if (Directory.Exists(sPathRecopilatorio))
                        Directory.Delete(sPathRecopilatorio, true);
                    
                    string[] ficherosCarpeta = Directory.GetDirectories(sPath);
                    foreach (string ficheroActual in ficherosCarpeta)
                        Directory.Delete(ficheroActual, true);
                    Directory.Delete(sPath, true);
                }
            }
        }
        catch (Exception ex)
        { //Se guarda mensaje en caso de error 
            objOrdenVenta.iResultado = 0;
            objOrdenVenta.sMensaje = "Error al consultar la información: " + ex.Message.ToString();
        }
    }
    
    /// <summary>
    /// Comprueba si estas ordenes de ventas tienen registros en S3, si no, trata de generarlos 
    /// </summary>
    /// <param name="sOrdenVenta"></param>
    public static void fn_ValidarFacturaTimbradorArr(string sOrdenVenta)
    {
        Conexion oConexion = new Conexion();
        Factura objFactura;
        string sQuery = "";
        //Busca, entre las ordenes de venta enlistadas, aquellas cuya ruta_S3 sea nula y obtiene su idFacturaTimbrador
        sQuery = @"SELECT tft.idFacturaTimbrador 
                        from tFacturaTimbrador tft
                        inner join tOrdenVenta tov on tft.folioOVNADSI = tov.folioOrdenVenta
                    where 
                    tft.idFacturaTimbrador not in(select idFacturaTimbrador from tArchivosFacturaTimbrador where ruta_S3 is not null)
                    and	tov.idOrdenVenta in(" + sOrdenVenta.Substring(0, sOrdenVenta.Length - 1) + @")";

        var arrFacturaTimbrador = oConexion.ejecutarConsultaRegistroMultiples(sQuery);
        arrFacturaTimbrador[0] = "";

        //Ejecutará fn_ValidarFacturaTimbrador por cada registro sin ruta_S3 que encuentre 
        if (arrFacturaTimbrador.Count > 1)
        {
            foreach (var sIdFactura in arrFacturaTimbrador)
            {
                if (!string.IsNullOrEmpty(sIdFactura))
                {
                    objFactura = new Factura();
                    //Se parsea el identificador
                    objFactura.iIdFactura = int.Parse(sIdFactura);
                    //Se llama la funcion para validar
                    objFactura.fn_ValidarFacturaTimbrador(objFactura);

                }
            }
        }
    }

    /// <summary>
    /// Metodo para validar si es factura del timbrador
    /// </summary>
    /// <param name="sIdFactura"></param>
    /// <returns></returns>
    public static Factura fn_ValidarFacturaTimbrador(string sIdFacturaTimbrador)
    {
        //Se instancia la clase
        Factura objFactura = new Factura();
        //Se parsea el identificador
        objFactura.iIdFactura = int.Parse(sIdFacturaTimbrador);
        //Se llama la funcion para validar
        objFactura.fn_ValidarFacturaTimbrador(objFactura);
        //Se retorna el objeto
        return objFactura;
    }

    /// <summary>
    /// Genera un arreglo de ID de OrdenVenta a descargar PDF y XML
    /// </summary>
    /// <param name="sWhere">Query filtro para elegir las órdenes de venta</param>
    /// <param name="objOrdenVenta">Objeto donde guardar la respuesta</param>
    /// <param name="iTipo">Si los archivos estarán agrupados por referencia operativa o todos juntos</param>
    public void fn_DescargaMasivaFiltro(string sWhere, OrdenVenta objOrdenVenta, int iTipo)
    {
        Conexion oConexion = new Conexion();
        //Agregamos and a la query para poder agregarla
        if (!string.IsNullOrEmpty(sWhere)) 
            sWhere = " and " + sWhere;
        //Ejecutamos la consulta
        string sQuery = @"select idOrdenVenta from v_ListaOrdenesV2 where iIdEstatus in (3, 4, 8) " + sWhere;
        var arrIdOrdenVenta = oConexion.ejecutarConsultaRegistroMultiples(sQuery);
        //Cambiamos el valor del primer registro, correspondiente al estatus, para que fn_DescargaMasivaArchivosZIP pueda omitirlo 
        arrIdOrdenVenta[0] = "";
        //Convertimos la lista resultante a un arreglo para poder enviarlo
        var arrOrdenVenta = arrIdOrdenVenta.ToArray();
        //Se ejecuta fn_DescargaMasivaArchivosZIP si es que devuelve por lo menos una orden de venta
        if (arrIdOrdenVenta.Count > 1)
            objOrdenVenta.fn_DescargaMasivaArchivosZIP(arrOrdenVenta, objOrdenVenta, iTipo);
        else objOrdenVenta.sMensaje = "No se encontraron Ordenes de Venta.";
    }


}
