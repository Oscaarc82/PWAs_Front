using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de FolioTransitorio
/// </summary>
public class FolioTransitorio
{
    public int iIdFolioTransitorio { get; set; }
    public string sFolioTransitorio { get; set; }
    public int iIdTipoFactura { get; set; }
    public int iIdEstatusFT { get; set; }
    public List<int> lstSubReferencias { get; set; }
    public List<int> lstIdAduanas { get; set; }
    public List<string> lstTipoFactura { get; set; }
    public int iIdRefOperativaUnica { get; set; }
    public int iIdCliente { get; set; }
    public int iIdTipo { get; set; }
    public int iIdSubReferenciaMadre { get; set; }
    public int iIdSubreferencia { get; set; }
    public string sRefOperativa { get; set; }
    public string sRefAdministrativa { get; set; }
    public string sFechaAlta { get; set; }
    public string sTipoReferencia { get; set; }
    public string sClienteOperativo { get; set; }
    public string sClienteContable { get; set; }
    public string sNombrePlanta { get; set; }
    public string sNombreEstatusReferencia { get; set; }
    public string sPedimento { get; set; }
    public string sPedimentos { get; set; }
    public string sTipoOperacion { get; set; }
    public string sCVEPedimento { get; set; }
    public string sClavePedimento { get; set; }
    public string sNombreFolioTransitorio { get; set; }
    public string sIdAduana { get; set; }
    public string sIdCliente { get; set; }
    public string sFechaRevision { get; set; }
    public string sNombreUsuario { get; set; }
    public int idTipoFactura { get; set; }
    public string sIdSubReferencia { get; set; }
    public string sTipoFactura { get; set; }
    public string sObservacionesG { get; set; }

    public string sAduana { get; set; }
    public string sAduanas { get; set; }
    public string sAduanaOvGeneral { get; set; }
    public string sTalonOvGeneral { get; set; }
    public string sObservacionesOv { get; set; }
    public string sPedimentoOv { get; set; }
    public string sAduanaOv { get; set; }
    public string sTalonOv { get; set; }
    public string sFechaETA { get; set; }
    public string sFechaPago { get; set; }
    public string sImpPagados { get; set; }
    public string sImpuestosSubcidiados { get; set; }
    public string sGastosDirectosCliente { get; set; }
    public string sPesoBruto { get; set; }
    public string sPesoNeto { get; set; }
    public string sVolumen { get; set; }
    public string sDescripcionMercancia { get; set; }
    public string sClaseMercancia { get; set; }
    public string sMarcaMercancia { get; set; }
    public int iIdPlanta { get; set; }
    public string sPlanta { get; set; }
    public string sProveedor { get; set; }
    public string sFactura { get; set; }
    public string sFacturasMercancia { get; set; }
    public string sTalonAdjunto { get; set; }
    public string sObservaciones { get; set; }
    public string sValorAduana { get; set; }
    public string sBulto { get; set; }
    public string sBultos { get; set; }
    public string sImpAfianzados { get; set; }
    public string sPartidaPresupuestal { get; set; }
    public string sBarco { get; set; }
    public string sNumeroViaje { get; set; }
    public string sEmbarqueHouse { get; set; }
    public string sEmbarqueMaster { get; set; }
    public string sTransportista { get; set; }
    public string sOficina { get; set; }
    public string sNumeroPlantaDestino { get; set; }
    public decimal fImpuestosPagados { get; set; }
    public decimal fImpuestosSubsidiados { get; set; }
    public decimal fGastosDirectosCliente { get; set; }
    public decimal fPesoBruto { get; set; }
    public decimal fPesoNeto { get; set; }
    public decimal fValorAduanas { get; set; }
    public decimal fBultos { get; set; }
    public decimal fImpuestosAfianzados { get; set; }
    public decimal fPartidaPresupuestal { get; set; }
    public string sIdReferencia { get; set; }
    public int iIdClienteSecundario { get; set; }
    public string sPedido { get; set; }
    public string sFechaModulacion { get; set; }
    //Variables generales
    public int iResultado { get; set; }
    public string sMensaje { get; set; }
    public string sContenido { get; set; }
    public int iIdUsuario { get; set; }
    public string sConocimientoMaster { get; set; }
    public string sIdServicio { get; set; }
    public string fMonto { get; set; }
    public string fSubtotal { get; set; }
    public string fIva { get; set; }
    public byte bFCA { get; set; }
    public int iAduanasL { get; set; }
    public string sRuta { get; set; }
    public string sExtension { get; set; }
    public string sFolioReferenciaExistente { get; set; }
    public int iIdOficina { get; set; }
    public int iRegistroInfoCom { get; set; }
    public string sAETC { get; set; }
    public string sFOLIO { get; set; }
    public string sCOLAAVION { get; set; }
    public string sVuelo { get; set; }
    public string sFechaL { get; set; }
    public string sTIPOL { get; set; }
    public string sComentarios { get; set; }
    public int iIdOrdenVenta { get; set; }
    public int iCajas { get; set; }
    public int iAutos { get; set; }
    public int iMedioTrans { get; set; }
    public string sHtmlTarifa { get; set; }
    public int iMenu { get; set; }

    /// <summary>
    /// Constructor de la clase
    /// </summary>
    public FolioTransitorio()
    {
        //Se inicializa la lista de subreferencias
        lstSubReferencias = new List<int>();
    }

    /// <summary>
    /// Metodo para obtener un folio dinamico para el tipo de factura normal
    /// </summary>
    public void fn_ObtenerFolioDinamico()
    {
        //Se instancia una conexion con la bd
        Conexion oConexion = new Conexion();
        //Se define la query para traer el nuevo id
        string sQuery = "SELECT 'FT-NORMAL-PENDIENTE'" +
                        "FROM tFolioTransitorio " +
                        "WHERE idTipoFactura = 1";
        //Se realiza la consulta
        string[] aResultado = oConexion.ejecutarConsultaRegistroSimple(sQuery);

        //Se asigna el resultado a iResultado
        iResultado = int.Parse(aResultado[0]);

        //Se asigna el folio obtenido
        sFolioTransitorio = aResultado[1];
    }

    /// <summary>
    /// Metodo para insertar o actualizar folio segun sea el caso
    /// </summary>
    /// <param name="oFolio">el objeto folio con la información asignada</param>
    public void fn_InsertarActualizarFolio(FolioTransitorio oFolio, string sIdUsuario)
    {
        //antes de actualizar se valida que el folio no tenga OV ya facturadas
        //Si tiene OV no permite modifica
        if (!fn_ValidarFolioRef(oFolio.sFolioTransitorio))
        {
            oFolio.iResultado = 0;
            oFolio.sMensaje = "El Folio ya tiene OV facturadas y no se pueden cargar mas referencias";
            return;
        }
        try
        {
            //Convertirmos la lista de subreferencias en un string
            string slstSubReferencias = string.Join(",", oFolio.lstSubReferencias);
            //Instanciamos clase de conexión
            Conexion oConexion = new Conexion();
            //Generamos el SP
            string sRes = oConexion.generarSP("pa_GuardarFolioTransitorio", 0);
            //Creamos arreglo para guardar resultado del store
            string[] sResOut;
            //Si el procedimiento se generó correctamente
            if (sRes == "1")
            {
                //Agregamos parametros al sp
                oConexion.agregarParametroSP("@sFolio", System.Data.SqlDbType.VarChar, oFolio.sFolioTransitorio);
                oConexion.agregarParametroSP("@iIdTipoFactura", System.Data.SqlDbType.Int, oFolio.iIdTipoFactura.ToString());
                oConexion.agregarParametroSP("@slstSubReferencias", System.Data.SqlDbType.VarChar, slstSubReferencias);
                oConexion.agregarParametroSP("@sIdUsuario", System.Data.SqlDbType.VarChar, sIdUsuario);
                //Ejecutamos el procedimiento
                sResOut = oConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                if (sResOut[0] == "1")
                {// Se ejecutó corretamente.
                    int iIdFolioTransitorioL = 0;
                    iIdFolioTransitorioL = int.TryParse(sResOut[1], out iIdFolioTransitorioL) ? iIdFolioTransitorioL : 0;

                    string[] aMensaje = sResOut[1].ToString().Split('|');

                    if (aMensaje[0] == "0")
                    {// Si el procedimiento retorna una respuesta 0, indica que no se pudo ejecutar y debe retornar error.
                     // Se retorna mensaje de error.
                     //oFolio.iIdFolioTransitorio = iIdFolioTransitorioL;
                        oFolio.sFolioTransitorio = "";
                        oFolio.iResultado = 0;
                        oFolio.sMensaje = "Error al guardar el folio: " + aMensaje[1];
                    }
                    else
                    {// De lo contrario, se asignael idFolioTransitorio y se retorna el mensaje de éxito.
                        oFolio.sFolioTransitorio = fn_ConsultarFolioTransitorio(iIdFolioTransitorioL);
                        oFolio.iIdFolioTransitorio = iIdFolioTransitorioL;
                        oFolio.iResultado = 1;
                        oFolio.sMensaje = "Folio guardado con éxito";
                        //Se recalcula la comisión
                        fn_RecalculaComision(oFolio);
                    }
                }
                else
                {
                    //Se retorna mensaje de error
                    oFolio.iResultado = 0;
                    oFolio.sMensaje = "Error al guardar el folio: " + sResOut[0];
                }
            }
        }
        catch (Exception ex)
        {
            //Atrapa excepcion
            oFolio.iResultado = 0;
            oFolio.sMensaje = "Excepción al guardar el folio: " + ex.Message;
        }
    }

    /// <summary>
    /// Método para recalcular la comisión
    /// </summary>
    /// <param name="objFolioTransitorio"></param>
    public void fn_RecalculaComision(FolioTransitorio objFolioTransitorio)
    {
        try
        {
            Conexion objConexion = new Conexion();
            string sQuery = @"IF EXISTS(SELECT idComisionFolio FROM tComisionFolioTransitorio WHERE idFolioTransitorio = " + objFolioTransitorio.iIdFolioTransitorio + @" )
                              BEGIN
                                DELETE FROM tComisionFolioTransitorio WHERE idFolioTransitorio = " + objFolioTransitorio.iIdFolioTransitorio + @"
                              END";
        }
        catch (Exception ex)
        {
            objFolioTransitorio.iResultado = 1;
            objFolioTransitorio.sMensaje = "Folio guardado con éxito, pero ocurrió un error al actualizar la comisión";
        }
    }

    /// <summary>
    /// Metodo para insertar o actualizar folio segun sea el caso
    /// </summary>
    /// <param name="oFolio">el objeto folio con la información asignada</param>
    public void fn_InsertarActualizarFolioMasivo(FolioTransitorio oFolio, string sIdUsuario)
    {
        try
        {
            //Convertirmos la lista de subreferencias en un string
            string slstSubReferencias = string.Join(",", oFolio.lstSubReferencias);
            //Instanciamos clase de conexión
            Conexion oConexion = new Conexion();
            //Generamos el SP
            string sRes = oConexion.generarSP("pa_GuardarFolioTransitorioMasivo", 0);
            //Creamos arreglo para guardar resultado del store
            string[] sResOut;
            //Si el procedimiento se generó correctamente
            if (sRes == "1")
            {
                //Agregamos parametros al sp
                oConexion.agregarParametroSP("@sFolio", System.Data.SqlDbType.VarChar, oFolio.sFolioTransitorio);
                oConexion.agregarParametroSP("@iIdTipoFactura", System.Data.SqlDbType.Int, oFolio.iIdTipoFactura.ToString());
                oConexion.agregarParametroSP("@slstSubReferencias", System.Data.SqlDbType.VarChar, slstSubReferencias);
                oConexion.agregarParametroSP("@sIdUsuario", System.Data.SqlDbType.VarChar, sIdUsuario);
                //Ejecutamos el procedimiento
                sResOut = oConexion.ejecutarProcOUTPUT_INT("@sResOut");
                if (sResOut[0] == "1")
                {// Se ejecutó corretamente.
                    int iIdFolioTransitorioL = 0;
                    iIdFolioTransitorioL = int.TryParse(sResOut[1], out iIdFolioTransitorioL) ? iIdFolioTransitorioL : 0;

                    if (sResOut[1] == "0")
                    {// Si el procedimiento retorna una respuesta 0, indica que no se pudo ejecutar y debe retornar error.
                     // Se retorna mensaje de error.
                     //oFolio.iIdFolioTransitorio = iIdFolioTransitorioL;
                        oFolio.sFolioTransitorio = "";
                        oFolio.iResultado = 0;
                        oFolio.sMensaje = "Error al guardar el folio: " + sResOut[0];
                    }
                    else
                    {// De lo contrario, se asignael idFolioTransitorio y se retorna el mensaje de éxito.
                        oFolio.sFolioTransitorio = fn_ConsultarFolioTransitorio(iIdFolioTransitorioL);
                        oFolio.iResultado = 1;
                        oFolio.sMensaje = "Folio guardado con éxito";
                        string sQuery = @"UPDATE tFolioTransitorio SET idEstatusFT=1 WHERE idFolioTransitorio=" + iIdFolioTransitorioL;
                        oConexion.ejecutarComando(sQuery);
                    }
                }
                else
                {
                    //Se retorna mensaje de error
                    oFolio.iResultado = 0;
                    oFolio.sMensaje = "Error al guardar el folio: " + sResOut[0];
                }
            }
        }
        catch (Exception ex)
        {
            //Atrapa excepcion
            oFolio.iResultado = 0;
            oFolio.sMensaje = "Excepción al guardar el folio: " + ex.Message;
        }
    }

    private string fn_ConsultarFolioTransitorio(int iIdFolioT)
    {
        string sFolioTransitorio = "";
        try
        {
            Conexion oConexion = new Conexion();
            string[] aFolioTransitorio = new string[2];
            string sConsultaFolio = "select folioTransitorio from tFolioTransitorio where idFolioTransitorio = " + iIdFolioT;
            aFolioTransitorio = oConexion.ejecutarConsultaRegistroSimple(sConsultaFolio);
            sFolioTransitorio = aFolioTransitorio[1];
        }
        catch (Exception ex)
        { // Regresa el folio en blanco para no interferir con el flujo habitual del proceso.
            sFolioTransitorio = "";
        }
        return sFolioTransitorio;
    }

    /// <summary>
    /// Metodo para realizar eliminación de un folio
    /// </summary>
    /// <param name="oFolio">objeto folio con la información</param>
    public void fn_EliminarFolioTransitorio(FolioTransitorio oFolio, string sIdUsuario)
    {
        try
        {
            //Instanciamos clase de conexión
            Conexion oConexion = new Conexion();
            //Generamos el SP
            string sRes = oConexion.generarSP("pa_EliminarFolioTransitorio", 0);
            //Creamos arreglo para guardar resultado del store
            string[] sResOut;
            //Si el procedimiento se generó correctamente
            if (sRes == "1")
            {
                //Agregamos parametros al sp
                oConexion.agregarParametroSP("@sFolioTransitorio", System.Data.SqlDbType.VarChar, oFolio.sFolioTransitorio);
                oConexion.agregarParametroSP("@iIdUsuario", System.Data.SqlDbType.Int, sIdUsuario);
                //Ejecutamos el procedimiento
                sResOut = oConexion.ejecutarProcOUTPUT_INT("@sResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    oFolio.iResultado = 1;
                    oFolio.sMensaje = "Folio eliminado con éxito";
                }
                else
                {
                    //Se retorna mensaje de error
                    oFolio.iResultado = 0;
                    oFolio.sMensaje = "Error al eliminar el folio: " + sResOut[0];
                }
            }
        }
        catch (Exception ex)
        {
            //Atrapa excepcion
            oFolio.iResultado = 0;
            oFolio.sMensaje = "Excepción al guardar el folio: " + ex.Message;
        }
    }

    /// <summary>
    /// Metodo para validar folios transitorios
    /// </summary>
    /// <param name="oFolio">objeto folio transitorio con el resultado de la validación</param>
    public void fn_Validar(FolioTransitorio oFolio)
    {
        //Se instancia una conexion con la bd
        Conexion oConexion = new Conexion();
        //Se define la query para traer el nuevo id
        string sQuery = "SELECT idFolioTransitorio " +
                        "FROM tFolioTransitorio " +
                        "WHERE folioTransitorio = '" + oFolio.sFolioTransitorio + "'";
        //Se realiza la consulta
        string[] aResultado = oConexion.ejecutarConsultaRegistroSimple(sQuery);

        //Se asigna el resultado a iResultado
        oFolio.iResultado = int.Parse(aResultado[0]);

        //Se verifica si hay un valor
        if (!String.IsNullOrEmpty(aResultado[1]))
            oFolio.iResultado = 2;

        //Se asigna el folio obtenido
        sFolioTransitorio = aResultado[1];
    }


    /// <summary>
    /// Método para obtener informacion de tarifa
    /// </summary>
    /// <param name="objOrdenPagoCompra"></param>
    public List<FolioTransitorio> fn_ObtenerInformacionTarifa(FolioTransitorio objFolioT)
    {
        //inicia lista
        List<FolioTransitorio> lstDatosTarifa = new List<FolioTransitorio>();
        //agrega un objeto null en la primer posición 
        lstDatosTarifa.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //arreglo de columnas a consultar
            string[] aColumnas = new string[] { "sRefOperativa", "sRefAdministrativa", "sFechaAlta", "sTipoReferencia", "sClienteOperativo", "sClienteContable", "sNombrePlanta", "sNombreEstatusReferencia",
                "sPedimento", "sTipoOperacion", "sCVEPedimento", "sTalonAdjunto", "sAduana", "sFechaETA", "sFechaPago", "sImpPagados", "sImpuestosSubcidiados","sGastosDirectosCliente", "sPesoBruto", "sPesoNeto","sVolumen",
                "sDescripcionMercancia", "sClaseMercancia","sMarcaMercancia", "sObservaciones", "sValorAduana","sBulto", "sImpAfianzados", "sPartidaPresupuestal",
                "sBarco", "sNumeroViaje","sEmbarqueHouse", "sEmbarqueMaster", "sTransportista","sOficina", "sNumeroPlantaDestino","sIdReferencia", "sProveedor", "sFactura", "iIdClienteSecundario", "sFechaModulacion"};
            //variable squery
            string sQuery = " select " +
                             " refOperativa as sRefOperativa, refAdministrativa as sRefAdministrativa, " +
                             " CONVERT(VARCHAR(10),fechaAlta,103)  as sFechaAlta,  " +
                             " (select nomTipoReferencia from cTipoReferencia cTR where cTR.idTipoReferencia  = tSR.idTipoReferencia) as sTipoReferencia, " +
                             " (select nomCliente from tCliente where idCliente = idClienteOperativo) as sClienteOperativo, " +
                             " (select nomCliente from tCliente where idCliente = idClienteContable) as sClienteContable, " +
                             " (select nomPlanta  from tPlanta tP where  tP.idPlanta = tSR.idPlanta) as sNombrePlanta, " +
                             " (select nomEstatusReferencia from cEstatusReferencia cE where cE.idEstatusReferencia = tSR.idEstatusReferencia) as sNombreEstatusReferencia, " +
                             " tSR.pedimento as sPedimento,  " +
                             " (select tipoOperacion from cTipoOperacion cTO where cTO.idTipoOperacion = tSR.idTipoOperacion) as sTipoOperacion, " +
                             " (select cve from cClavesPedimento cCP where cCP.idCvePedimento = tP.idCveDocumento) AS sCVEPedimento, " +
                             " (select aduana from cAduana cA where cA.idAduana = tSR.idAduana) AS sTalonAdjunto, " +
                             " (select (SELECT trafico FROM cTrafico ct WHERE cA.idTrafico = ct.idTrafico) + ' - ' + aduana + ' - ' + denominacion from cAduana cA where cA.idAduana = tSR.idAduana) AS sAduana, " +
                             " CONVERT(VARCHAR(10),fechaETA,103) as sFechaETA,  CONVERT(VARCHAR(10),fechaPago,103) as sFechaPago, impPagados as sImpPagados, impuestosSubcidiados as sImpuestosSubcidiados, " +
                             " GastosDirectosCliente as sGastosDirectosCliente, pesoBruto as sPesoBruto, pesoNeto as sPesoNeto, volumen as sVolumen,  " +
                             " descripcionMercancia as sDescripcionMercancia, claseMercancia as sClaseMercancia, marcaMercancia as sMarcaMercancia,  " +
                             " observaciones as sObservaciones, valorAduana as sValorAduana, bulto as sBulto, impAfianzados as sImpAfianzados, partidaPresupuestal as sPartidaPresupuestal, " + " tSRA.numeroPlantaDestino as sPedido" +
                             "  barco as sBarco , numeroViaje as sNumeroViaje,embarqueHouse as sEmbarqueHouse,embarqueMaster as sEmbarqueMaster, transportista as sTransportista, " +
                             " (select nombreOficina from tOficina tOf where tOf.idOficina = tSRA.idOficina) as sOficina,numeroPlantaDestino as sNumeroPlantaDestino, idReferencia as sIdReferencia, " +
                             " (SELECT nomProveedor FROM tProveedor tP WHERE tP.idProveedor = tf.idProveedor) as sProveedor, " +
                             " tP.facturas AS sFactura, " +
                             " (SELECT idClienteSecundario FROM tFolioTransitorio WHERE idFolioTransitorio = " + objFolioT.iIdFolioTransitorio + ") as iIdClienteSecundario, " +
                             " (SELECT fechaModulacion FROM tFolioTransitorio WHERE idFolioTransitorio = " + objFolioT.iIdFolioTransitorio + ") as sFechaModulacion " +
                             " from tSubReferencia tSR " +
                             " left JOIN tPedimento tP on tP.idSubReferencia = tSR.idSubReferencia " +
                             " left JOIN tsubreferenciaAdicional tSRA on  tSRA.idSubreferencia = tSR.idSubReferencia " +
                             " left JOIN tFactura tf on tSR.idSubReferencia = tf.idSubReferencia " +
                             " WHERE tSR.idSubReferencia =" + objFolioT.iIdSubreferencia;
            //llena lista
            string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<FolioTransitorio>(sQuery, aColumnas, lstDatosTarifa);
            //valida si la consulta se realiza correctamente
            if (sRespuesta == "1")
            {
                //asigna respuesta
                objFolioT.iResultado = 1;
                objFolioT.sMensaje = "Consultado correctamente";
                //agrega objeto a la lista 
                lstDatosTarifa[0] = objFolioT;
            }
            else
            {
                //asigna respuesta
                objFolioT.iResultado = 0;
                objFolioT.sMensaje = sRespuesta;
                //agrega objeto a la lista 
                lstDatosTarifa[0] = objFolioT;
            }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objFolioT.iResultado = 0;
            objFolioT.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lstDatosTarifa[0] = objFolioT;
        }
        return lstDatosTarifa;
    }

    /// <summary>
    /// Método para obtener informacion de Folio Transitorio
    /// </summary>
    /// <param name="objOrdenPagoCompra"></param>
    public List<FolioTransitorio> fn_ObtenerInformacionFolioTransitorio(FolioTransitorio objFolioT)
    {
        //inicia lista
        List<FolioTransitorio> lstDatosFolioT = new List<FolioTransitorio>();
        //agrega un objeto null en la primer posición 
        lstDatosFolioT.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //arreglo de columnas a consultar
            string[] aColumnas = new string[] { "sNombreFolioTransitorio", "sIdAduana", "sIdCliente", "sFechaRevision", "sNombreUsuario", "sTipoFactura", "sIdSubReferencia" };
            //variable squery
            string sQuery = " select folioTransitorio as sNombreFolioTransitorio, " +
                              " (SELECT STUFF ((SELECT  '| ' + convert(varchar(50),idAduana) " +
                              " from  tSubReferencia where idSubReferencia in  " +
                              " (select idSubReferencia from tFolioTransitorioSubReferencia tFtS where tFtS.idFolioTransitorio = " + objFolioT.iIdFolioTransitorio + ") " +
                              " FOR xml path('')), 1, 1, ''))      " +
                              " as sIdAduana,  " +
                              " idCliente as sIdCliente, " +
                              "  (select  CONVERT(VARCHAR(10),fecha,103) from tLogFolioTransitorio WHERE idEstatusFT = 1 and idFolioTransitorio = " + objFolioT.iIdFolioTransitorio + " ) AS sFechaRevision, " +
                              "  (select nomUsuario + ' ' + apPaterno + ' ' + apMaterno from tUsuarios where idUsuario = " + objFolioT.iIdUsuario + ") as sNombreUsuario, " +
                              "  (select tipoFactura from cTipoFactura cTF where cTF.idTipoFactura = tFT.idTipoFactura) as sTipoFactura , " +
                              "  (SELECT STUFF ((SELECT  '| ' + convert(varchar(50),idSubReferencia) " +
                              "  FROM  tFolioTransitorioSubReferencia " +
                              "  where idFolioTransitorio = " + objFolioT.iIdFolioTransitorio +
                              "  FOR xml path('')), 1, 1, ''))     " +
                              "   as sIdSubReferencia  " +
                              "  from tFolioTransitorio tFT " +
                              "  where idFolioTransitorio = " + objFolioT.iIdFolioTransitorio;
            //llena lista
            string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<FolioTransitorio>(sQuery, aColumnas, lstDatosFolioT);
            //valida si la consulta se realiza correctamente
            if (sRespuesta == "1")
            {
                //asigna respuesta
                objFolioT.iResultado = 1;
                objFolioT.sMensaje = "Consultado correctamente";
                //agrega objeto a la lista 
                lstDatosFolioT[0] = objFolioT;
            }
            else
            {
                //asigna respuesta
                objFolioT.iResultado = 0;
                objFolioT.sMensaje = sRespuesta;
                //agrega objeto a la lista 
                lstDatosFolioT[0] = objFolioT;
            }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objFolioT.iResultado = 0;
            objFolioT.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lstDatosFolioT[0] = objFolioT;
        }
        return lstDatosFolioT;
    }

    /// <summary>
    /// Metodo para obtener la información de un folio
    /// </summary>
    /// <param name="oFolio">Un objeto folio con el campo sFolioTransitorio lleno</param>
    public void fn_ObtenerInformacionFolio(FolioTransitorio oFolio)
    {
        //Obtiene tipo de factura
        fn_ObtenerTipoFactura(oFolio);
        //Obtiene si es tipo de factura normal o unica
        oFolio.iIdTipo = fn_ObtenerTipoFacturaIndex(oFolio);
        //Dependiendo el tipo se llama a un metodo u otro
        if (oFolio.iIdTipo == 1) //Normal 
        {
            fn_ObtenerInformacionFolioNormal(oFolio);
        }
        else if (oFolio.iIdTipo == 2) //Unica
        {
            fn_ObtenerInformacionFolioUnica(oFolio);
        }
        else if (oFolio.iIdTipo == 3) // Varias
        {
            fn_ObtenerInformacionFolioVarias(oFolio);
        }
        else //Error
        {
            oFolio.iResultado = -1;
        }

        //Si hubo error pone el reusltado a 0 sino a 1
        if (oFolio.iResultado == -1)
            oFolio.iResultado = 0;
        else
            oFolio.iResultado = 1;
    }

    /// <summary>
    /// Metodo para obtener el tipo de factura del folio
    /// </summary>
    /// <param name="oFolio">Objeto folio con el campo sFolioTransitorio</param>
    public void fn_ObtenerTipoFactura(FolioTransitorio oFolio)
    {
        //Instancia clase de conexion
        Conexion oConexion = new Conexion();
        //Query
        string sQuery = "SELECT tft.idTipoFactura " +
                        "FROM tFolioTransitorio tft " +
                        "WHERE tft.folioTransitorio = '" + oFolio.sFolioTransitorio + "'";
        //Se ejecuta la query
        string[] aResultado = oConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se verifica que se halla realizado correctamente la consulta
        if (aResultado[0] == "1") //Correcto
        {
            //Se asigna 
            oFolio.iIdTipoFactura = int.Parse(aResultado[1]);
        }
        else //Error
        {
            oFolio.iResultado = -1;
        }
    }

    /// <summary>
    /// Metodo para obtener la información de un folio de factura normal
    /// </summary>
    /// <param name="oFolio">Objeto folio con el campo sFolioTransitorio</param>
    public void fn_ObtenerInformacionFolioNormal(FolioTransitorio oFolio)
    {
        //Instancia clase conexion
        Conexion oConexion = new Conexion();
        //Query para obtener la referencia 
        string sQuery = "SELECT tftsr.idSubReferencia " +
                        "FROM " +
                        "    tFolioTransitorio tft " +
                        "    JOIN " +
                        "    tFolioTransitorioSubReferencia tftsr " +
                        "    ON tft.idFolioTransitorio = tftsr.idFolioTransitorio " +
                        "WHERE " +
                        "    tft.folioTransitorio = '" + oFolio.sFolioTransitorio + "'";
        //Se ejecuta la query
        string[] aResultado = oConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Instancia lista de subreferencias
        oFolio.lstSubReferencias = new List<int>();
        //Se verifica que se halla realizado correctamente la consulta
        if (aResultado[0] == "1") //Correcto
        {
            //Se verifica no venga vacio 
            if (aResultado[1] != "")
            {
                oFolio.lstSubReferencias.Add(int.Parse(aResultado[1]));
                // Obtener subreferencia 
                sQuery = "SELECT (SELECT tsri.refOperativa FROM tSubReferencia tsri WHERE tsri.idSubReferencia = MIN(tsr.idSubReferencia)) " +
                    "FROM tSubReferencia tsr " +
                    "WHERE idReferencia = (SELECT TOP 1 tsri.idReferencia " +
                    "		                  FROM tFolioTransitorio tft " +
                    "			                   JOIN " +
                    "			                   tFolioTransitorioSubReferencia tftsr " +
                    "		                   ON tft.idFolioTransitorio = tftsr.idFolioTransitorio " +
                    "		                   JOIN " +
                    "		                   tSubReferencia tsri " +
                    "		                   ON tftsr.idSubReferencia = tsri.idSubReferencia " +
                    "		                   WHERE tft.folioTransitorio = '" + oFolio.sFolioTransitorio + "')";
                aResultado = oConexion.ejecutarConsultaRegistroSimple(sQuery);
                if (aResultado[0] == "1")
                {
                    //Se asigna 
                    oFolio.sRefAdministrativa = String.IsNullOrEmpty(aResultado[1]) ? "-" : aResultado[1];
                }
            }
        }
        else //Error
        {
            oFolio.iResultado = -1;
        }
    }

    /// <summary>
    /// Metodo para obtener la información de un folio de factura tipo unica
    /// </summary>
    /// <param name="oFolio">Objeto folio con el campo sFolioTransitorio</param>
    public void fn_ObtenerInformacionFolioUnica(FolioTransitorio oFolio)
    {
        //Instancia clase conexion
        Conexion oConexion = new Conexion();
        //Query para obtener la subreferencia madre
        string sQuery = "SELECT MIN(tsr.idSubReferencia) " +
                "FROM tSubReferencia tsr " +
                "WHERE idReferencia = (SELECT TOP 1 tsri.idReferencia " +
                "		                  FROM tFolioTransitorio tft " +
                "			                   JOIN " +
                "			                   tFolioTransitorioSubReferencia tftsr " +
                "		                   ON tft.idFolioTransitorio = tftsr.idFolioTransitorio " +
                "		                   JOIN " +
                "		                   tSubReferencia tsri " +
                "		                   ON tftsr.idSubReferencia = tsri.idSubReferencia " +
                "		                   WHERE tft.folioTransitorio = '" + oFolio.sFolioTransitorio + "')";
        //Se ejecuta la query
        string[] aResultado = oConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se verifica que se halla realizado correctamente la consulta
        if (aResultado[0] == "1") //Correcto
        {
            //Se asigna 
            oFolio.iIdSubReferenciaMadre = int.Parse(String.IsNullOrEmpty(aResultado[1]) ? "-1" : aResultado[1]);
            // Obtener subreferencia madre
            sQuery = "SELECT (SELECT tsri.refOperativa FROM tSubReferencia tsri WHERE tsri.idSubReferencia = MIN(tsr.idSubReferencia)) " +
                "FROM tSubReferencia tsr " +
                "WHERE idReferencia = (SELECT TOP 1 tsri.idReferencia " +
                "		                  FROM tFolioTransitorio tft " +
                "			                   JOIN " +
                "			                   tFolioTransitorioSubReferencia tftsr " +
                "		                   ON tft.idFolioTransitorio = tftsr.idFolioTransitorio " +
                "		                   JOIN " +
                "		                   tSubReferencia tsri " +
                "		                   ON tftsr.idSubReferencia = tsri.idSubReferencia " +
                "		                   WHERE tft.folioTransitorio = '" + oFolio.sFolioTransitorio + "')";
            aResultado = oConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (aResultado[0] == "1")
            {
                //Se asigna 
                oFolio.sRefAdministrativa = String.IsNullOrEmpty(aResultado[1]) ? "-" : aResultado[1];
            }
        }
        else //Error
        {
            oFolio.iResultado = -1;
        }
        //Query para obtener las subreferencias asignadas
        sQuery = "SELECT tftsr.idSubReferencia " +
                 "FROM " +
                 "   tFolioTransitorio tft " +
                 "   JOIN " +
                 "   tFolioTransitorioSubReferencia tftsr " +
                 "   ON tft.idFolioTransitorio = tftsr.idFolioTransitorio " +
                 "WHERE " +
                 "   tft.folioTransitorio = '" + oFolio.sFolioTransitorio + "'";
        //Se ejecuta la query
        List<string> lstSubreferenciasC = oConexion.ejecutarConsultaRegistroMultiples(sQuery);
        //Inicializa la lista
        lstSubReferencias = new List<int>();
        //por cada lista se agrega
        for (int i = 1; i < lstSubreferenciasC.Count(); i++)
        {
            lstSubReferencias.Add(int.Parse(lstSubreferenciasC[i]));
        }
    }

    /// <summary>
    /// Metodo para obtener la información de un folio con factura de tipo varias
    /// </summary>
    /// <param name="oFolio">Objeto folio con el campo sFolioTransitorio</param>
    public void fn_ObtenerInformacionFolioVarias(FolioTransitorio oFolio)
    {
        //Instancia clase conexion
        Conexion oConexion = new Conexion();
        //Query para obtener el cliente

        //Se quitó el TOP 1 por que solo se mostraba un cliente en el combo y se necesita

        string sQuery = "SELECT TOP 1 tft.idCliente " +
                        "FROM  " +
                        "    tFolioTransitorio tft " +
                        "    JOIN " +
                        "    tFolioTransitorioSubReferencia tftsr " +
                        "    ON tft.idFolioTransitorio = tftsr.idFolioTransitorio " +
                        "    JOIN " +
                        "    tSubReferencia tsr " +
                        "    ON tftsr.idSubReferencia = tsr.idSubReferencia " +
                        "WHERE " +
                        "    tft.folioTransitorio = '" + oFolio.sFolioTransitorio + "'";
        //Se ejecuta la query
        string[] aResultado = oConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se verifica que se halla realizado correctamente la consulta
        if (aResultado[0] == "1") //Correcto
        {
            //Si no tiene cliente asignado
            if (String.IsNullOrEmpty(aResultado[1]))
            {
                oFolio.iIdCliente = -1;
            }
            else
            {
                //Se asigna el cliente
                oFolio.iIdCliente = int.Parse(aResultado[1]);
            }
        }
        else //Error
        {
            oFolio.iResultado = -1;
        }
        //Query para obtener las aduanas
        sQuery = " SELECT DISTINCT tsrd.idAduana " +
                 "FROM " +
                 "	tFolioTransitorio tft " +
                 "   JOIN  " +
                 "    tFolioTransitorioSubReferencia tftsr  " +
                 "   ON tft.idFolioTransitorio = tftsr.idFolioTransitorio  " +
                 "   JOIN   " +
                 "  tSubReferencia tsr  " +
                 "   ON tftsr.idSubReferencia = tsr.idSubReferencia " +
                 "   JOIN " +
                 "  tSubReferencia tsrd " +
                 "	ON tsr.idReferencia = tsrd.idReferencia " +
                 "WHERE tft.folioTransitorio = '" + oFolio.sFolioTransitorio + "'";
        //Se obtiene la lista de aduanas
        List<string> lstAduanas = oConexion.ejecutarConsultaRegistroMultiples(sQuery);
        //Instanciar la lista
        lstIdAduanas = new List<int>();
        //Se pasa de la lsita de string a la de int
        for (int i = 1; i < lstAduanas.Count; i++)
        {
            lstIdAduanas.Add(int.Parse(lstAduanas[i]));
        }
        //Query para obtener las subreferencias asignadas
        sQuery = "SELECT tftsr.idSubReferencia " +
                 "FROM " +
                 "   tFolioTransitorio tft " +
                 "   JOIN " +
                 "   tFolioTransitorioSubReferencia tftsr " +
                 "   ON tft.idFolioTransitorio = tftsr.idFolioTransitorio " +
                 "WHERE " +
                 "   tft.folioTransitorio = '" + oFolio.sFolioTransitorio + "'";
        //Se ejecuta la query
        List<string> lstSubreferenciasC = oConexion.ejecutarConsultaRegistroMultiples(sQuery);
        //Inicializa la lista
        lstSubReferencias = new List<int>();
        //por cada lista se agrega
        for (int i = 1; i < lstSubreferenciasC.Count(); i++)
        {
            lstSubReferencias.Add(int.Parse(lstSubreferenciasC[i]));
        }
    }
    /// <summary>
    /// Método que actualiza el cliente del folio transitorio
    /// </summary>
    /// <param name="objFolioTransitorio"></param>
    public void fn_ActualizarCliente(FolioTransitorio objFolioTransitorio)
    {
        Conexion objConexion = new Conexion();
        string sRes;
        if (objFolioTransitorio.iIdCliente != 0)
        {
            string sQuery = @"UPDATE tFolioTransitorio SET idCliente=" + objFolioTransitorio.iIdCliente + @"
                              ,idClienteSecundario =" + objFolioTransitorio.iIdCliente + @"
                              WHERE idFolioTransitorio=" + objFolioTransitorio.iIdFolioTransitorio;
            sRes = objConexion.ejecutarComando(sQuery);
            if (sRes == "1")
            {
                objFolioTransitorio.iResultado = 1;
                objFolioTransitorio.sMensaje = "Se cambió el cliente correctamente";
            }
            else
            {
                objFolioTransitorio.iResultado = 0;
                objFolioTransitorio.sMensaje = sRes;
            }
        }
        else
        {
            objFolioTransitorio.iResultado = 0;
            objFolioTransitorio.sMensaje = "Error con el cliente";
        }
    }

    /// <summary>
    /// Metodo para obtener la posición de un tipo de factura
    /// </summary>
    /// <param name="oFolio">Objeto folio con el campo sFolioTransitorio</param>
    /// <returns>indice del tipo de factura (1-3)</returns>
    public int fn_ObtenerTipoFacturaIndex(FolioTransitorio oFolio)
    {
        //Se instancia objeto de la clase conexion
        Conexion oConexion = new Conexion();
        //Query para consultar si es normal o unica
        string sQuery = "SELECT " +
                        "    CASE WHEN  " +
                        "        tipoFactura = 'Normal' " +
                        "    THEN " +
                        "        '1' " +
                        "    ELSE " +
                        "        CASE WHEN " +
                        "            tipoFactura = 'Consolidada única' " +
                        "        THEN " +
                        "            '2' " +
                        "        ELSE " +
                        "            CASE WHEN " +
                        "                tipoFactura = 'Consolidada varias' " +
                        "            THEN " +
                        "                '3' " +
                        "            END " +
                        "        END " +
                        "    END " +
                        "FROM tFolioTransitorio tft " +
                        "    JOIN " +
                        "     cTipoFactura ctf " +
                        "    ON tft.idTipoFactura = ctf.idTipoFactura " +
                        "WHERE folioTransitorio = '" + oFolio.sFolioTransitorio + "'";
        //Se ejecuta la query
        string[] aResultado = oConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se verifica que se halla realizado correctamente la consulta
        if (aResultado[0] == "1")
        {
            //Se retorna el resultado
            return int.Parse(aResultado[1]);
        }
        else //Error
        {
            return -1;
        }
    }

    public void fn_GuardarGias(FolioTransitorio objFolioT)
    {
        try
        {
            string sGuia = objFolioT.sConocimientoMaster + "&" + objFolioT.sEmbarqueHouse + "&Alta&1|";
            //Instanciamos clase de conexión
            Conexion oConexion = new Conexion();
            #region Consulta de ref adm y op
            string[] arrAtributos = new string[] { "sRefOperativa", "sRefAdministrativa" };
            string sQuery = @"SELECT refOperativa sRefOperativa, refAdministrativa sRefAdministrativa
                              FROM tSubReferencia
                              WHERE idSubReferencia=" + objFolioT.iIdSubreferencia;
            oConexion.ejecutaRecuperaObjeto<FolioTransitorio>(sQuery, arrAtributos, objFolioT);
            #endregion
            //Generamos el SP
            string sRes = oConexion.generarSP("pa_AgregarGuias", 0);
            //Creamos arreglo para guardar resultado del store
            string[] sResOut;
            //Si el procedimiento se generó correctamente
            if (sRes == "1")
            {
                //Agregamos parametros al sp
                oConexion.agregarParametroSP("@iIdRefLogistica", System.Data.SqlDbType.Int, "0");
                oConexion.agregarParametroSP("@sRefAdministrativa", System.Data.SqlDbType.VarChar, objFolioT.sRefAdministrativa);
                oConexion.agregarParametroSP("@sRefOperativa", System.Data.SqlDbType.VarChar, objFolioT.sRefOperativa);
                oConexion.agregarParametroSP("@sInstancia", System.Data.SqlDbType.VarChar, "NL");
                oConexion.agregarParametroSP("@sGuia", System.Data.SqlDbType.VarChar, sGuia);
                //Ejecutamos el procedimiento
                sResOut = oConexion.ejecutarProcOUTPUT_INT("@sResOut");
                if (sResOut[0] == "1")
                {
                    if (sResOut[1] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objFolioT.iResultado = 1;
                        objFolioT.sMensaje = "Datos guardado con éxito";
                    }
                    else if (sResOut[1] == "2")
                    {
                        //Se retorna el mensaje de error
                        objFolioT.iResultado = 0;
                        objFolioT.sMensaje = "No se pudo encontrar el pedimento asociado a la subreferencia";
                    }
                    else
                    {
                        // Se retorna el mensaje de error
                        objFolioT.iResultado = 0;
                        objFolioT.sMensaje = "La subreferencia no contiene su información adicional";
                    }
                }
                else
                {
                    //Se retorna mensaje de error
                    objFolioT.iResultado = 0;
                    objFolioT.sMensaje = "Error al guardar los Datos: " + sResOut[0];
                }
            }
        }
        catch (Exception ex)
        {
            //Atrapa excepcion
            objFolioT.iResultado = 0;
            objFolioT.sMensaje = "Excepción al guardar Datos: " + ex.Message;
        }
    }

    public void fn_CargarFolios(FolioTransitorio objFolioTransitorio)
    {
        try
        {
            Conexion objConexion = new Conexion();
            ExcelData objExcelData = new ExcelData(objFolioTransitorio.sRuta);
            DataTable dtExcel = objExcelData.getData(true).CopyToDataTable();
            dtExcel = (from row in dtExcel.AsEnumerable()
                       where row.Field<object>(0) != null && !String.IsNullOrEmpty(row.Field<object>(0).ToString().Trim())
                       select row).CopyToDataTable();
            string sRefOperativa, sTipoFolio, sFolioTransitorio, sFallidas = "";
            objFolioTransitorio.lstSubReferencias = new List<int>();
            string sQuery = "";
            string[] sRes;

            foreach (DataRow dr in dtExcel.Rows)
            {
                sRefOperativa = dr.ItemArray[0].ToString();
                sTipoFolio = dr.ItemArray[1].ToString();
                sFolioTransitorio = dr.ItemArray[2].ToString();
                sQuery = @"SELECT COUNT(refOperativa) FROM tSubReferencia WHERE refOperativa='" + sRefOperativa + "'";
                sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                if (int.Parse(sRes[1]) < 1)
                {
                    sFallidas = sFallidas + sRefOperativa + ": No existe en el sistema. | ";
                }
                else
                {
                    if (fn_RevisarEstatusReferencia(sRefOperativa, objFolioTransitorio))
                    {
                        if (fn_RevisarFolioTransitorioReferencia(sRefOperativa, objFolioTransitorio))
                        {
                            if (sTipoFolio == "C" && (String.IsNullOrEmpty(sFolioTransitorio) || String.IsNullOrWhiteSpace(sFolioTransitorio)))
                            {
                                sFallidas = sFallidas + sRefOperativa + ": No se ha ingresado un folio transitorio válido. | ";
                            }
                            else
                            {
                                //Se valida que el folio donde se cargara la referencia no este ya facturado
                                if (fn_ValidarFolioRef(sFolioTransitorio))
                                {
                                    objFolioTransitorio.iIdTipoFactura = sTipoFolio == "C" ? 4 : 1;
                                    objFolioTransitorio.sFolioTransitorio = sTipoFolio == "C" ? sFolioTransitorio : "FT-NORMAL-PENDIENTE";
                                    objFolioTransitorio.lstSubReferencias.Add(objFolioTransitorio.iIdSubreferencia);
                                    objFolioTransitorio.fn_InsertarActualizarFolioMasivo(objFolioTransitorio, objFolioTransitorio.iIdUsuario.ToString());
                                    objFolioTransitorio.lstSubReferencias.Clear();
                                }
                                else
                                {
                                    sFallidas = sFallidas + "La referencia: "+sRefOperativa+" no se puede asignar al folio:"+ sFolioTransitorio + ", porque ya se encuentra en el sistema Facturado. | ";
                                }
                                
                            }
                        }
                        else
                        {
                            sFallidas = sFallidas + sRefOperativa + ": Se encuentra en un Folio Transitorio. " + objFolioTransitorio.sFolioReferenciaExistente + " | ";
                        }
                    }
                    else
                    {
                        sFallidas = sFallidas + sRefOperativa + ": Se encuentra en un estatus diferente a Abierta. | ";
                    }
                }
            }
            objFolioTransitorio.iResultado = 1;
            objFolioTransitorio.sObservaciones = sFallidas;
            objFolioTransitorio.sMensaje = "Se han procesado todas las referencias.";
        }
        catch (Exception ex)
        {
            objFolioTransitorio.iResultado = 0;
            objFolioTransitorio.sMensaje = "Ha ocurrido un error al procesar las referencias: " + ex.Message;
        }

    }

    /// <summary>
    /// Verifica que la referencia este en estatus correspondiente para relizar el proceso, debe ser Abierto.
    /// </summary>
    /// <param name="sRefOperativa">Referencia Operativa</param>
    /// <param name="objFolioTransitorio">Objeto para asignar identificador de refeencia aprobada para proceso.</param>
    /// <returns>Resultado boleano, True: Especifica si se puede proceder a integar a un folio transitorio, False: Referencia no apta para proceso.</returns>
    public bool fn_RevisarEstatusReferencia(string sRefOperativa, FolioTransitorio objFolioTransitorio)
    {
        Conexion objConexion = new Conexion();
        string sQuery = @"SELECT CASE idEstatusReferencia WHEN 2 /*Abierta*/ THEN '1' ELSE '0' END, idSubreferencia FROM tSubReferencia
                          WHERE refOperativa='" + sRefOperativa + "'";
        List<string> sRes = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
        if (sRes[0] == "1")
        {
            if (sRes[1] == "1")
            {
                objFolioTransitorio.iIdSubreferencia = int.Parse(sRes[2].ToString());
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

    /// <summary>
    /// Permmite validar que la referencia no e haya reistrado en un folio transitoio previamente, 
    /// ya que la referencias pueden ser reaperturadas momentaneamente para realizar ajsutes excepcioales, 
    /// y no debe permitirse que se vuelvan a agregar a un folo.
    /// </summary>
    /// <param name="sRefOperativa">Referencia Operativa</param>
    /// /// <param name="objFolioTransitorio">Objeto para asignar folio transitario donde se ubica una de referencia no aprobada para proceso.</param>
    /// <returns>Resultado boleano, True: Especifica si se puede proceder a integar a un folio transitorio, False: Referencia no apta para proceso.</returns>
    public bool fn_RevisarFolioTransitorioReferencia(string sRefOperativa, FolioTransitorio objFolioTransitorio)
    {
        bool bRegistroAprobado = true;
        Conexion objConexion = new Conexion();
        string sQuery = @"SELECT top 1 case COUNT(tfts.idSubReferencia) when 0 then '1' else '0' end as bAprobado, isnull(tf.folioTransitorio,'') as sFolioTransitorio
                            FROM tSubReferencia ts
                            LEFT JOIN  tFolioTransitorioSubReferencia tfts on ts.idSubReferencia = tfts.idSubReferencia
                            LEFT JOIN tFolioTransitorio tf on tfts.idFolioTransitorio = tf.idFolioTransitorio
                            LEFT JOIN cEstatusFolioTransitorio ceft on tf.idEstatusFT = ceft.idEstatusFT and ceft.nombre != 'Eliminado'
                            WHERE refOperativa='" + sRefOperativa + "'" +
                            " GROUP BY tf.folioTransitorio";
        List<string> sRes = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
        if (sRes[0] == "1")
        {
            if (sRes[1] == "1")
            {
                bRegistroAprobado = true;
            }
            else
            {
                objFolioTransitorio.sFolioReferenciaExistente = sRes[2].ToString();
                bRegistroAprobado = false;
            }
        }
        else
        {
            bRegistroAprobado = false;
        }
        return bRegistroAprobado;
    }

    private bool fn_ValidarFolioRef(string sFolioTransitorio)
    {
        //Se crea la variable a regresa
        bool bAprobado = false;
        //se instancia la clase
        Conexion objConexion = new Conexion();
        //Se crea la consulta
        string sQuery = @"SELECT CASE COUNT(1) WHEN 0 THEN 1 ELSE 0 END FROM tOrdenVenta tov
                    INNER JOIN cEstatusOrdenVenta ce on ce.idEstatusOrdenVenta = tov.idEstatus
                    INNER JOIN tFolioTransitorio tft on tft.idFolioTransitorio = tov.idFolioTransitorio
                    WHERE ce.estatus not in('Nuevo','Cancelada','Proceso cancelación','Eliminada')
                    and tft.folioTransitorio = '" + sFolioTransitorio+"'";
        //Se ejecuta la consulta
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se valida que se haya ejecutado bien la consulta
        if (sRes[0] == "1")
        {
            if (sRes[1] == "1")
            {
                bAprobado = true;
            }
            else
            {
                bAprobado = false;
            }
        }
        return bAprobado;
    }

    /// <summary>
    /// Metodo para guardar datos de Folio Transitorio
    /// </summary>
    /// <param name="oFolio">el objeto folio con la información asignada</param>
    public void fn_GuardarDatosFolioTransitorio(FolioTransitorio objFolioT)
    {
        try
        {
            if (!String.IsNullOrEmpty(objFolioT.sEmbarqueHouse) || !String.IsNullOrEmpty(objFolioT.sEmbarqueMaster))
            {
                objFolioT.fn_GuardarGias(objFolioT);
            }
            //Instanciamos clase de conexión
            Conexion oConexion = new Conexion();
            //Generamos el SP
            string sRes = oConexion.generarSP("pa_GuardarDatosFolioTransitorio", 0);
            //Creamos arreglo para guardar resultado del store
            string[] sResOut;
            //Si el procedimiento se generó correctamente
            if (sRes == "1")
            {
                //Agregamos parametros al sp
                oConexion.agregarParametroSP("@iIdFolioTransitorio", System.Data.SqlDbType.Int, objFolioT.iIdFolioTransitorio.ToString());
                oConexion.agregarParametroSP("@iIdSubReferencia", System.Data.SqlDbType.Int, objFolioT.iIdSubreferencia.ToString());
                oConexion.agregarParametroSP("@iIdUsuario", System.Data.SqlDbType.Int, objFolioT.iIdUsuario.ToString());
                oConexion.agregarParametroSP("@iIdCliente", System.Data.SqlDbType.Int, objFolioT.iIdCliente.ToString());
                oConexion.agregarParametroSP("@sBarco", System.Data.SqlDbType.VarChar, objFolioT.sBarco.ToString());
                oConexion.agregarParametroSP("@fImpuestosPagados", System.Data.SqlDbType.Float, objFolioT.fImpuestosPagados.ToString());
                oConexion.agregarParametroSP("@sClaseMercancia", System.Data.SqlDbType.VarChar, objFolioT.sClaseMercancia.ToString());
                oConexion.agregarParametroSP("@sObservaciones", System.Data.SqlDbType.VarChar, objFolioT.sObservaciones.ToString());
                oConexion.agregarParametroSP("@sDescripcionMercancia", System.Data.SqlDbType.VarChar, objFolioT.sDescripcionMercancia.ToString());
                oConexion.agregarParametroSP("@sPedido", System.Data.SqlDbType.VarChar, objFolioT.sPedido.ToString());
                oConexion.agregarParametroSP("@sTalonAdjunto", System.Data.SqlDbType.VarChar, objFolioT.sTalonAdjunto.ToString());
                oConexion.agregarParametroSP("@fBultos", System.Data.SqlDbType.Float, objFolioT.fBultos.ToString());
                oConexion.agregarParametroSP("@sTransportista", System.Data.SqlDbType.VarChar, objFolioT.sTransportista.ToString());
                oConexion.agregarParametroSP("@sMarcaMercancia", System.Data.SqlDbType.VarChar, objFolioT.sMarcaMercancia.ToString());
                oConexion.agregarParametroSP("@fPesoBruto", System.Data.SqlDbType.Decimal, objFolioT.fPesoBruto.ToString());
                if (String.IsNullOrEmpty(objFolioT.sConocimientoMaster)) objFolioT.sConocimientoMaster = "";
                oConexion.agregarParametroSP("@sEmbarqueMaster", System.Data.SqlDbType.VarChar, objFolioT.sConocimientoMaster.ToString());
                if (String.IsNullOrEmpty(objFolioT.sEmbarqueHouse)) objFolioT.sEmbarqueHouse = "";
                oConexion.agregarParametroSP("@sEmbarqueHouse", System.Data.SqlDbType.VarChar, objFolioT.sEmbarqueHouse.ToString());
                oConexion.agregarParametroSP("@fValorAduanas", System.Data.SqlDbType.Float, objFolioT.fValorAduanas.ToString());
                oConexion.agregarParametroSP("@sFechaPago", System.Data.SqlDbType.VarChar, objFolioT.sFechaPago.ToString());
                oConexion.agregarParametroSP("@iIdPlanta", System.Data.SqlDbType.Int, objFolioT.iIdPlanta.ToString());
                oConexion.agregarParametroSP("@sFacturasMercancia", System.Data.SqlDbType.VarChar, objFolioT.sFacturasMercancia.ToString());
                oConexion.agregarParametroSP("@sObservacionesG", System.Data.SqlDbType.VarChar, objFolioT.sObservacionesG.ToString());
                //Ejecutamos el procedimiento
                sResOut = oConexion.ejecutarProcOUTPUT_INT("@sResOut");
                if (sResOut[0] == "1")
                {
                    if (sResOut[1] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objFolioT.iResultado = 1;
                        objFolioT.sMensaje = "Datos guardado con éxito";
                    }
                    else if (sResOut[1] == "2")
                    {
                        //Se retorna el mensaje de error
                        objFolioT.iResultado = 0;
                        objFolioT.sMensaje = "No se pudo encontrar el pedimento asociado a la subreferencia";
                    }
                    else
                    {
                        // Se retorna el mensaje de error
                        objFolioT.iResultado = 0;
                        objFolioT.sMensaje = "La subreferencia no contiene su información adicional";
                    }
                }
                else
                {
                    //Se retorna mensaje de error
                    objFolioT.iResultado = 0;
                    objFolioT.sMensaje = "Error al guardar los Datos: " + sResOut[0];
                }
            }
        }
        catch (Exception ex)
        {
            //Atrapa excepcion
            objFolioT.iResultado = 0;
            objFolioT.sMensaje = "Excepción al guardar Datos: " + ex.Message;
        }
    }

    /// <summary>
    /// Metodo para obtener los tipos de factura que tienen los folios transitorios
    /// </summary>
    /// <param name="oFolio"></param>
    public void fn_ObtenerTiposDeFacturaFolios(FolioTransitorio oFolio)
    {
        //Se instancia la clase de conexion
        Conexion oConexion = new Conexion();
        //Se crea la query para traer los tipos de factura
        string sQuery = "SELECT DISTINCT ctf.tipoFactura " +
                        "FROM tFolioTransitorio tft " +
                        "     JOIN " +
                        "     cTipoFactura ctf " +
                        "     ON tft.idTipoFactura = ctf.idTipoFactura";
        //Se realiza la consulta 
        lstTipoFactura = oConexion.ejecutarConsultaRegistroMultiples(sQuery);
    }

    /// <summary>
    /// Metodo para obtener el id deun folio
    /// </summary>
    /// <param name="oFolio"></param>
    public void fn_ObtenerIdFolio(FolioTransitorio oFolio)
    {
        //Se instancia objeto de la clase conexion
        Conexion oConexion = new Conexion();
        //Query para consultar si es normal o unica
        string sQuery = "SELECT idFolioTransitorio " +
                        "FROM tFolioTransitorio " +
                        "WHERE folioTransitorio = '" + oFolio.sFolioTransitorio + "'";
        //Se ejecuta la query
        string[] aResultado = oConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se verifica que se halla realizado correctamente la consulta
        if (aResultado[0] == "1")
        {
            //Se retorna el resultado
            iIdFolioTransitorio = int.Parse(aResultado[1]);
        }
        else //Error
        {
            iIdFolioTransitorio = 0;
        }
    }

    public void fn_ConsultarTipoFolio(FolioTransitorio oFolio)
    {
        Conexion objConexion = new Conexion();
        string sQuery = "SELECT " +
                        "    (SELECT ctf.tipoFactura " +
                        "     FROM cTipoFactura ctf " +
                        "     WHERE ctf.idTipoFactura = tft.idTipoFactura), idCliente " +
                        "FROM tFolioTransitorio tft " +
                        "WHERE tft.idFolioTransitorio = " + oFolio.iIdFolioTransitorio;
        objConexion.ejecutaRecuperaObjeto<FolioTransitorio>(sQuery, new string[] { "sTipoFactura", "iIdCliente" }, oFolio);
    }
    /// <summary>
    /// Funcion para consultar ID de un folio transitorio
    /// </summary>
    /// <param name="oFolio"></param>
    public void fn_ConsultarFolio(FolioTransitorio oFolio)
    {
        Conexion objConexion = new Conexion();
        string sQuery = @"select tf.idFolioTransitorio from tFolioTransitorio tf where tf.folioTransitorio ='" + oFolio.sFolioTransitorio + "'";
        objConexion.ejecutaRecuperaObjeto<FolioTransitorio>(sQuery, new string[] { "iIdFolioTransitorio" }, oFolio);
    }
    /// <summary>
    /// Funcion para buscar un Folio transitorio, regresa una lista con los ID del folio y OV 
    /// </summary>
    /// <param name="oFolio"></param>
    /// <returns></returns>
    public void fn_ConsultarFolio_orden(FolioTransitorio oFolio)
    {
        Conexion objConexion = new Conexion();
        string sQuery = @"select top 1 tf.idFolioTransitorio,(case  when tov.idOrdenVenta IS null then '0' else tov.idOrdenVenta end) as idOrdenVenta, tf.folioTransitorio 
                         from tFolioTransitorio tf 
                         left join tOrdenVenta tov on tov.idFolioTransitorio = tf.idFolioTransitorio 
                         where tf.idFolioTransitorio ='" + oFolio.iIdFolioTransitorio + "'";
        objConexion.ejecutaRecuperaObjeto<FolioTransitorio>(sQuery, new string[] { "iIdFolioTransitorio", "iIdOrdenVenta", "sFolioTransitorio" }, oFolio);

    }

    public Utilerias fn_GenerarComboFiltrado(FolioTransitorio objFolio)
    {
        Utilerias objComboSubreferencias = new Utilerias();
        string sQueryComboSub = "SELECT " +
                                "    DISTINCT tsr.idSubReferencia, " +
                                "    tsr.refOperativa " +
                                "FROM tFolioTransitorioSubReferencia tfts " +
                                "     JOIN " +
                                "     tSubReferencia tsr " +
                                "     ON tfts.idSubReferencia = tsr.idSubReferencia " +
                                "     JOIN " +
                                "     tUsuarioComitenteAduana tuca " +
                                "     ON tuca.idAduana = tsr.idAduana " +
                                "WHERE tfts.idFolioTransitorio = " + objFolio.iIdFolioTransitorio + " " +
                                "      AND " +
                                "      tuca.idUsuarioComitente IN ( " +
                                "        SELECT tuc.idUsuarioComitente " +
                                "        FROM tUsuarioComitente tuc " +
                                "        WHERE tuc.idUsuario = " + objFolio.iIdUsuario + " " +
                                "      ) " +
                                "      AND " +
                                "      tuca.idAduana IN (" + string.Join(",", objFolio.lstIdAduanas) + ")";
        objComboSubreferencias.sNombre = "hslcSubReferencias";
        objComboSubreferencias.sQuery = sQueryComboSub;
        objComboSubreferencias.fn_GeneraComboboxMultiple(objComboSubreferencias);
        return objComboSubreferencias;
    }

    public Utilerias[] fn_GenerarCombos(FolioTransitorio objFolio)
    {
        Utilerias objComboSubreferencias = new Utilerias();
        string sQueryComboSub = "SELECT " +
                                "   DISTINCT tsr.idSubReferencia, " +
                                "    tsr.refOperativa " +
                                "FROM tFolioTransitorioSubReferencia tfts " +
                                "     JOIN " +
                                "     tSubReferencia tsr " +
                                "     ON tfts.idSubReferencia = tsr.idSubReferencia " +
                                "     JOIN " +
                                "     tUsuarioComitenteAduana tuca " +
                                "     ON tuca.idAduana = tsr.idAduana " +
                                "WHERE tfts.idFolioTransitorio = " + objFolio.iIdFolioTransitorio + " " +
                                "      AND " +
                                "      tuca.idUsuarioComitente IN ( " +
                                "        SELECT tuc.idUsuarioComitente " +
                                "        FROM tUsuarioComitente tuc " +
                                "        WHERE tuc.idUsuario = " + objFolio.iIdUsuario + " " +
                                "      ) ORDER BY tsr.refOperativa";
        objComboSubreferencias.sNombre = "hslcSubReferencias";
        objComboSubreferencias.sQuery = sQueryComboSub;
        objComboSubreferencias.fn_GeneraComboboxMultiple(objComboSubreferencias);
        Utilerias objComboAduanas = new Utilerias();
        string sQueryComboAduanas = "SELECT DISTINCT " +
                                    "    tuca.idAduana, " +
                                    "    (SELECT ca.aduana + '-' + ca.denominacion " +
                                    "    FROM cAduana ca " +
                                    "    WHERE ca.idAduana = tuca.idAduana) " +
                                    "FROM tFolioTransitorioSubReferencia tfts " +
                                    "     JOIN " +
                                    "     tSubReferencia tsr " +
                                    "     ON tfts.idSubReferencia = tsr.idSubReferencia " +
                                    "     JOIN " +
                                    "     tUsuarioComitenteAduana tuca " +
                                    "     ON tuca.idAduana = tsr.idAduana " +
                                    "WHERE tfts.idFolioTransitorio = " + objFolio.iIdFolioTransitorio + " " +
                                    "      AND " +
                                    "      tuca.idUsuarioComitente IN ( " +
                                    "        SELECT tuc.idUsuarioComitente " +
                                    "        FROM tUsuarioComitente tuc " +
                                    "        WHERE tuc.idUsuario = " + objFolio.iIdUsuario + " " +
                                    "      )";
        objComboAduanas.sNombre = "hslcAduanas";
        objComboAduanas.sQuery = sQueryComboAduanas;
        objComboAduanas.fn_GeneraComboboxMultiple(objComboAduanas);
        return new Utilerias[] { objComboSubreferencias, objComboAduanas };
    }

    /// <summary>
    /// Funcion para consultar los tipos de las referencias del folio transitorio
    /// </summary>
    /// <param name="oFolio"></param>
    public void fn_ConsultarTiposReferencia(FolioTransitorio oFolio)
    {
        // Se instancia clase de conexion
        Conexion objConexion = new Conexion();
        // Query para consultar el tipo
        string sQuery = "SELECT " +
                        "    (SELECT aplica " +
                        "     FROM cTipoReferencia " +
                        "     WHERE idTipoReferencia = tsr.idTipoReferencia) " +
                        "FROM  " +
                        "    tFolioTransitorioSubReferencia tfts " +
                        "    JOIN " +
                        "    tSubReferencia tsr " +
                        "    ON tfts.idSubReferencia = tsr.idSubReferencia " +
                        "WHERE  " +
                        "    tfts.idFolioTransitorio = " + oFolio.iIdFolioTransitorio;
        //Se ejecuta la query
        List<string> lstResultado = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
        //Se verifica que se halla realizado correctamente la consulta
        if (lstResultado[0] == "1")
        {
            //Variables para saber si entro a uno de los tispo
            bool bGT = false;
            bool bT = false;
            //Recorrer la lista
            foreach (string sItem in lstResultado)
            {
                if (sItem.Trim() == "GT")
                    bGT = true;
                else if (sItem.Trim() == "T")
                    bT = true;
            }
            //Se verifica en que categoria calló
            if (bGT && !bT)
                sTipoReferencia = "GT";
            else if (bT && !bGT)
                sTipoReferencia = "T";
            else
                sTipoReferencia = "GT y T";
        }
        else //Error
        {
            sTipoReferencia = "";
        }
    }

    #region Nuevos metodos

    public void fn_ObtenerInformacionFolioT(FolioTransitorio objFolioTransitorio)
    {
        // Instancia conexion 
        Conexion objConexion = new Conexion();
        Usuario objUsuario = new Usuario();
        //arreglo de columnas a consultar
        string[] arrColumnas = new string[] {"sFolioTransitorio",
                                           "sNombreUsuario",
                                           "sFechaRevision",
                                           "sTipoFactura",
                                           "iIdCliente",
                                           "sObservaciones",
                                           "sPedimentos",
                                           "iIdPlanta",
                                           "sPlanta",
                                           "bFCA"
                                           };
        // Crea la query para obtener los datos
        string sQuery = @"SELECT 
                            tft.folioTransitorio AS sFolioTransitorio, 
                            (SELECT nomUsuario + ' ' + apPaterno + ' ' + apMaterno FROM tUsuarios WHERE idUsuario = " + objFolioTransitorio.iIdUsuario + @") as sNombreUsuario, 
                            tlft.fecha AS sFecha, 
                            ctf.tipoFactura AS sTipoFactura, 
                            ISNULL(tft.idCliente, -1) AS iIdCliente,
                            ISNULL(tft.observaciones, '') AS sObservaciones, 
                            ISNULL(tft.pedimentos, (
                                STUFF((
                                     SELECT ', No. ' + ca.aduana + '-' + cp.patente + '-' + tsr.pedimento + ' '
                                     FROM tFolioTransitorioSubReferencia tfts
                                          JOIN
                                          tSubReferencia tsr
                                          ON tfts.idSubReferencia = tsr.idSubReferencia
                                          JOIN
                                          cAduana ca
                                          ON tsr.idAduana = ca.idAduana
                                          JOIN
                                          cPatente cp
                                          ON tsr.idPatente = cp.idPatente
                                     WHERE tfts.idFolioTransitorio = tft.idFolioTransitorio
                                     FOR XML PATH('')
                                ),1,1,'')
                            )) AS sPedimentos,
                            ISNULL(tft.idPlanta, (SELECT idPlantaFacturable FROM cPlantaFacturable WHERE nomPlanta = 'NO APLICA')) AS iIdPlanta, 
                            (SELECT nomPlanta FROM tPlanta tp WHERE tp.idPlanta = tft.idPlanta) as sPlanta,
                            CASE WHEN tft.idCliente IN (SELECT idCliente FROM tCliente WHERE nomCliente LIKE '%FCA%') THEN 1 ELSE 0 END AS bFCA                             
                        FROM tFolioTransitorio tft 
                             JOIN 
                             tLogFolioTransitorio tlft 
                             ON tft.idFolioTransitorio = tlft.idFolioTransitorio 
                             JOIN 
                             cTipoFactura ctf 
                             ON tft.idTipoFactura = ctf.idTipoFactura 
                        WHERE tlft.idEstatusFT = 1 
                              AND 
                              tft.idFolioTransitorio = " + objFolioTransitorio.iIdFolioTransitorio;
        //llena lista
        string sRespuesta = objConexion.ejecutaRecuperaObjeto<FolioTransitorio>(sQuery, arrColumnas, objFolioTransitorio);
        
        // Verifica la respuesta
        if (sRespuesta == "1")
        {
            // Verifica si se obtuvo cliente
            if (objFolioTransitorio.iIdCliente == -1)
            {
                // Si no se obtuve se trae el de la subreferencia
                sQuery = "SELECT TOP 1 " +
                         "       idClienteContable " +
                         "   FROM tFolioTransitorioSubReferencia tfts " +
                         "        JOIN " +
                         "        tSubReferencia tsr " +
                         "        ON tfts.idSubReferencia = tsr.idSubReferencia " +
                         "   WHERE  " +
                         "       idFolioTransitorio = " + objFolioTransitorio.iIdFolioTransitorio;
                // Consultar
                string[] arrResultado = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                // Verifica que se halla consultado correctamente
                if (arrResultado[0] == "1")
                {
                    // Asignar el cliente
                    objFolioTransitorio.iIdCliente = int.Parse(arrResultado[1]);
                }
                else
                {
                    objFolioTransitorio.sMensaje = "Hubo un error al obtener el cliente";
                    objFolioTransitorio.iResultado = 0;
                }
            }
        }
        else
        {
            objFolioTransitorio.sMensaje = "Hubo un error al consultar el folio";
            objFolioTransitorio.iResultado = 0;
        }

        //Se obtiene la oficina actual del folio
        sQuery = @"select case when isnull(tft.aplicaCambioOficina,0)=1
                    then
	                    isnull((select top 1 tof.idOficina from tFolioTransitorio tft
		                    cross apply (select top 1 ts.idAduana 
					                    from tFolioTransitorioSubReferencia tfts 
					                    inner join tSubReferencia ts on tfts.idSubreferencia=ts.idSubreferencia
					                    where tfts.idFolioTransitorio=tft.idFolioTransitorio)	as tfs
		                    inner join tCambioOficinaF tcof on tcof.idCliente=tft.idCliente and tcof.idAduana=tfs.idAduana
		                    inner join tOficina tof on tof.idOficina=tcof.idOficinaIngreso
		                    where tft.idFolioTransitorio=tft.idFolioTransitorio),0)
                    else
	                    isnull((select top 1 tof.idOficina from tSubReferencia ts
			                    left join tSubReferenciaAdicional tsa on ts.idSubReferencia=tsa.idSubReferencia
			                    inner join tOficina tof on tof.idOficina=tsa.idOficina
			                    where ts.idSubReferencia=(select top 1 idSubReferencia 
										                    from tFolioTransitorioSubReferencia tfts 
										                    where tfts.idFolioTransitorio=tft.idFolioTransitorio)),0)
                    end
                    from tFolioTransitorio tft
                    where tft.idFolioTransitorio=" + +objFolioTransitorio.iIdFolioTransitorio + "";
        string[] sOficina = objConexion.ejecutarConsultaRegistroSimple(sQuery);

        //Se asigna resultado
        try
        {
            objFolioTransitorio.iIdOficina = int.Parse(sOficina[1]);
        }
        catch 
        {
            objFolioTransitorio.iIdOficina = 0;
        }

        //Se validan las funciones que se bloquean al usuario
        string sNombreFuncion = "Alta-Tarifa-Manual";
        //Se valida si el usario se le permite dar de alta tarifas manuales
        if(objUsuario.fn_validarBloqueoFuncionesUsuario(objFolioTransitorio.iIdUsuario, sNombreFuncion,objFolioTransitorio.iMenu))
        {
            //Se agrega boton para dar de alta tarifas
            objFolioTransitorio.sHtmlTarifa = @"<span class='fa fa-plus-circle fa-green-md center icon-add tooltipAzul' id='hbtnAgregarTarifaManual'>
                                          <span class='tooltip-top tooltiptextAzul'>Agregar tarifa manual</span></span>";
        }
        else
        {//Se agrega vacio
            objFolioTransitorio.sHtmlTarifa = "";
        }
    }

    public void fn_ObtenerInformacionSubreferencia(FolioTransitorio objFolioTransitorio)
    {
        // Instancia conexion
        Conexion objConexion = new Conexion();
        // Arreglo de columnas a consultar
        string[] arrColumnas = new string[] { "sRefAdministrativa", "sRefOperativa", "sValorAduana", "sConocimientoMaster", "sTipoOperacion",
                                              "sTipoMaterial", "sEmbarqueHouse", "fValorAduanas", "fPesoBruto", "sClienteContable", "sClienteOperativo",
                                              "sFactura", "sFechaAlta", "sTransportista", "sPedimento", "sFechaETA", "sBultos", "sTalonAdjunto",
                                              "sOficina", "sFechaPago", "sDescripcionMercancia", "sObservaciones", "sObservacionesOv", "sPedimentoOv", "sAduanaOv", "sTalonOv", "sFechaModulacion", "sPlanta",
                                              "sClaseMercancia", "sAduana", "fImpuestosPagados", "sBarco", "sMarcaMercancia", "sClavePedimento", "sFacturasMercancia", "sObservacionesG", "sPedido","bFCA","iRegistroInfoCom","iAduanasL"};
        // Crea la query para obtener los datos
        string sQuery = @"SELECT TOP 1
                            ISNULL(tsr.refAdministrativa, '') AS sRefAdministrativa, 
                            ISNULL(tsr.refOperativa, '') AS sRefOperativa, 
                            ISNULL(tp.valorAduana, 0) AS sValorAduana, 
                            ISNULL(tsra.embarqueMaster, '') AS sConocimientoMaster, 
                            ISNULL(cto.tipoOperacion, '') AS sTipoOperacion, 
                            ISNULL(ctm.nombre, '') AS sTipoMaterial, 
                            ISNULL(tsra.embarqueHouse, '') AS sEmbarqueHouse, 
                            ISNULL(tp.valorAduana, 0) AS fValorAduanas, 
                            ISNULL(tp.pesoBruto, 0) AS fPesoBruto, 
                            ISNULL((SELECT nomCliente FROM tCliente WHERE idCliente = tsr.idClienteContable), '') AS sClienteContable, 
                            ISNULL((SELECT nomCliente FROM tCliente WHERE idCliente = tsr.idClienteOperativo), '') AS sClienteOperativo, 
                            ISNULL(tp.facturas, '') AS sFactura, 
                            CASE WHEN YEAR(tsr.fechaAlta) < 2000 THEN '' ELSE CONVERT(VARCHAR(10), tsr.fechaAlta, 103) END AS sFechaAlta, 
                            ISNULL(tsra.transportista, '') AS sTransportista, 
                            'No. ' + ISNULL(tp.pedimento, '') AS sPedimento, 
                            CASE WHEN YEAR(tp.fechaETA) < 2000 THEN '' ELSE CONVERT(VARCHAR(10), tp.fechaETA, 103) END AS sFechaETA, 
                            ISNULL(tp.bulto, 0) AS sBultos, 
                            ISNULL(ca.aduana, '') AS sTalonAdjunto, 
                            ISNULL(tof.nombreOficina, '') AS sOficina, 
                            CASE WHEN YEAR(tp.fechaPago)<2000 THEN '' ELSE CONVERT(VARCHAR(10), tp.fechaPago, 103) END AS sFechaPago,  
                            LEFT(ISNULL(tp.descripcionMercancia, ''),30) AS sDescripcionMercancia, 
                            ISNULL(tp.observaciones, '') AS sObservaciones, 
                            ISNULL(tftsr.observaciones, '') AS sObservacionesOv,
                            ISNULL(tftsr.pedimento, ca.aduana + '-' + cp.patente + '-' + tsr.pedimento) AS sPedimentoOv,
                            ISNULL(tftsr.aduana, ca.denominacion) AS sAduanaOv,
                            ISNULL(tftsr.talonAdjunto, ca.aduana) AS sTalonOv,
                            CASE WHEN YEAR(tft.fechaModulacion) < 2000 THEN '' ELSE ISNULL(tft.fechaModulacion, '') END AS sFechaModulacion, 
                            ISNULL(tpl.nomPlanta, '') AS sPlanta, 
                            ISNULL(tp.claseMercancia, '') AS sClaseMercancia, 
                            ISNULL(ct.trafico + ' - ' + ca.aduana + ' - ' + ca.denominacion, '-') AS sAduana, 
                            ISNULL(tp.impPagados, 0) AS fImpuestosPagados, 
                            ISNULL(tsra.barco, '') AS sBarco, 
                            ISNULL(tp.marcaMercancia, '') AS sMarcaMercancia, 
                            ISNULL(ccp.cve, '') AS sClavePedimento, 
                            ISNULL(tp.facturas, 0) AS sFacturasMercancia,
                            ISNULL(tft.observaciones, '') AS sObservacionesG,
	                        ISNULL(tsra.numeroPlantaDestino,'') AS sPedido,
                            CASE WHEN tft.idCliente IN (SELECT idCliente FROM tCliente WHERE nomCliente LIKE '%FCA%') THEN 1 ELSE 0 END AS bFCA,
                            (select count(*)from tInformacionComplementariaFacturacion ticf where ticf.idSubReferencia = tsr.idSubreferencia) as iRegistroInfoCom,
                            (case when ca.aduana = '240' or ca.aduana = '800' then 1 else 0 end ) as iAduanasL

                        FROM 
                            tSubReferencia tsr 
                            LEFT JOIN 
                            cTipoOperacion cto 
                            ON tsr.idTipoOperacion = cto.idTipoOperacion 
                            LEFT JOIN 
                            cAduana ca 
                            ON tsr.idAduana = ca.idAduana 
                            LEFT JOIN 
                            tPlanta tpl 
                            ON tsr.idPlanta = tpl.idPlanta 
                            LEFT JOIN 
                            cTrafico ct 
                            ON ca.idTrafico = ct.idTrafico 
                            LEFT JOIN 
                            tPedimento tp 
                            ON tsr.idAduana = tp.idAduana AND tsr.idPatente = tp.idPatente AND tsr.pedimento = tp.pedimento 
                            LEFT JOIN 
                            tSubReferenciaAdicional tsra 
                            ON tsr.idSubReferencia = tsra.idSubReferencia 
                            LEFT JOIN 
                            cTipoMaterial ctm 
                            ON tsra.idTipoMaterial = ctm.idTipoMaterial 
                            LEFT JOIN 
                            tOficina tof 
                            ON tsra.idOficina = tof.idOficina 
                            LEFT JOIN 
                            cClavesPedimento ccp 
                            ON tp.idCveDocumento = ccp.idCvePedimento 
                            LEFT JOIN
                            tFolioTransitorioSubReferencia tftsr
                            ON tftsr.idSubReferencia = tsr.idSubReferencia
                            LEFT JOIN
                            tFolioTransitorio tft
                            ON tft.idFolioTransitorio = tftsr.idFolioTransitorio
                            LEFT JOIN
                            cPatente cp
                            ON tsr.idPatente = cp.idPatente
                        WHERE 
                            tsr.idSubReferencia = " + objFolioTransitorio.iIdSubreferencia;
        //llena lista
        string sRespuesta = objConexion.ejecutaRecuperaObjeto<FolioTransitorio>(sQuery, arrColumnas, objFolioTransitorio);
        // Valida que se halla consultado correctamente
        if (sRespuesta != "1")
        {
            objFolioTransitorio.iResultado = 0;
            objFolioTransitorio.sMensaje = "Error al consultar la referencia";
        }
        else
        {
            objFolioTransitorio.iResultado = 1;
        }
    }

    public bool fn_EsNormal(FolioTransitorio objFolioTransitorio)
    {
        Conexion objConexion = new Conexion();
        string sQuery = "SELECT TOP 1 idTipoFactura FROM tFolioTransitorio WHERE idFolioTransitorio = " + objFolioTransitorio.iIdFolioTransitorio;
        string[] arrRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        return arrRes[0] == "1" && arrRes[1] == "1";
    }

    public void fn_ObtenerInformacionSubreferenciaCuenta(FolioTransitorio objFolioTransitorio)
    {
        // Instancia conexion
        Conexion objConexion = new Conexion();
        // Arreglo de columnas a consultar
        string[] arrColumnas = new string[] { "sAduanaOvGeneral", "sTalonOvGeneral" };
        // Crea la query para obtener los datos
        string sQuery = @"SELECT TOP 1
                            ISNULL(tft.aduana, ca.denominacion) AS sAduanaOvGeneral,
                            ISNULL(tft.talonAdjunto, ca.aduana) AS sTalonOvGeneral
                        FROM 
                            tSubReferencia tsr 
                            JOIN
                            tFolioTransitorioSubReferencia tftsr
                            ON tftsr.idSubReferencia = tsr.idSubReferencia
                            JOIN
                            tFolioTransitorio tft
                            ON tft.idFolioTransitorio = tftsr.idFolioTransitorio
                            JOIN
                            cAduana ca
                            ON ca.idAduana = tsr.idAduana
                        WHERE 
                            tsr.idSubReferencia = " + objFolioTransitorio.iIdSubreferencia;
        //llena lista
        string sRespuesta = objConexion.ejecutaRecuperaObjeto<FolioTransitorio>(sQuery, arrColumnas, objFolioTransitorio);
        // Valida que se halla consultado correctamente
        if (sRespuesta != "1")
        {
            objFolioTransitorio.iResultado = 0;
            objFolioTransitorio.sMensaje = "Error al consultar la referencia";
        }
        else
        {
            objFolioTransitorio.iResultado = 1;
        }
    }

    public Utilerias fn_GenerarDtbTarifas(int iIdSubReferencia, int iIdMaterial)
    {
        // Instancia clase de utilerias
        Utilerias objUtilerias = new Utilerias();
        Conexion objConexion = new Conexion();
        // Ejecuta query para obtener las tarifas
        string sQuery = @"SELECT  
                            (SELECT TOP 1 nombre FROM cTipoTarifa ctt WHERE ctt.idTipoTarifa = tct.idTipoTarifa) AS Tarifa, 
                            (SELECT TOP 1 tipoOperacion FROM cTipoOperacion cto WHERE cto.idTipoOperacion = tct.idTipoOperacion) AS Operacion, 
                            (SELECT TOP 1 nombre FROM cTipoReglaTarifa ctrt WHERE ctrt.idTipoRegla = (SELECT TOP 1 idtipoRegla FROM tReglaTarifa trt WHERE trt.idConfTarifa = tct.idConfTarifa)) + 
                            '/ ' + (SELECT TOP 1 nombre FROM cTipoRangoTarifa ctrt WHERE ctrt.idTipoRangoTarifa = (SELECT TOP 1 trt.idTipoRangoTarifa FROM tReglaTarifa trt WHERE trt.idConfTarifa = tct.idConfTarifa)) +
                            ' / ' + (SELECT 
	                                CASE WHEN ctrt.nombre = 'Fijo' THEN
		                                CASE WHEN ctrnt.idTipoRangoTarifa = 1 THEN '$' ELSE '' END + 
		                                CONVERT(VARCHAR, trt.valor) +
		                                CASE WHEN ctrnt.idTipoRangoTarifa = 1 THEN '' ELSE '%' END
	                                ELSE
		                                'Por rango'
	                                END
                                FROM 
	                                tReglaTarifa trt
	                                JOIN
	                                cTipoReglaTarifa ctrt
	                                ON trt.idTipoRegla = ctrt.idTipoRegla
	                                JOIN
	                                cTipoRangoTarifa ctrnt
	                                ON trt.idTipoRangoTarifa = ctrnt.idTipoRangoTarifa
                                WHERE
	                                trt.idConfTarifa = tct.idConfTarifa) AS Regla, 
                            (SELECT TOP 1 cveSunServicio + ' - ' + descripcion FROM cServicio cs WHERE cs.idServicio = tct.idServicio) AS Servicio, 
                            CONVERT(VARCHAR, (SELECT TOP 1 iva FROM cIva WHERE idIva = (SELECT TOP 1 idIva FROM tReglaTarifa trt WHERE trt.idConfTarifa = tct.idConfTarifa))) + '%' AS IVA,
                            CONVERT(VARCHAR, (SELECT TOP 1 retencion FROM cRetencion WHERE idRetencion = (SELECT TOP 1 idRetencion FROM tReglaTarifa trt WHERE trt.idConfTarifa = tct.idConfTarifa))) + '%' AS Retencion,
                            '<input id=''htxtCantidad' + CONVERT(VARCHAR,tct.idConfTarifa) + ''' dataID=''' + CONVERT(VARCHAR,tct.idConfTarifa) + ''' class=''input-sm form-control control-tarifa'' type=''number'' onchange=''fn_ChangeCantidadTarifa(this)'' ' 
                            + (CASE WHEN EXISTS (SELECT * FROM tTarifaReferencia ttr WHERE ttr.idConfTarifa = tct.idConfTarifa AND ttr.idFolioSubReferencia = 
                            (SELECT idFolioSubReferencia FROM tFolioTransitorioSubReferencia WHERE idSubReferencia = " + iIdSubReferencia + @")) THEN 'value=''' + CONVERT(VARCHAR, (SELECT cantidad FROM tTarifaReferencia ttr WHERE ttr.idConfTarifa = tct.idConfTarifa AND ttr.idFolioSubReferencia = (SELECT idFolioSubReferencia FROM tFolioTransitorioSubReferencia WHERE idSubReferencia = " + iIdSubReferencia + @"))) + '''' ELSE 'value=''''' END) +'/>' AS Cantidad, 
                                                    '<input id=''htxtMonto' + CONVERT(VARCHAR,tct.idConfTarifa) + ''' class=''input-sm form-control'' type=''number'' disabled ' + (CASE WHEN EXISTS (SELECT * FROM tTarifaReferencia ttr WHERE ttr.idConfTarifa = tct.idConfTarifa AND ttr.idFolioSubReferencia = 
                            (SELECT idFolioSubReferencia FROM tFolioTransitorioSubReferencia WHERE idSubReferencia = " + iIdSubReferencia + @")) THEN 'value=''' + CONVERT(VARCHAR, (SELECT subtotal / cantidad FROM tTarifaReferencia ttr WHERE ttr.idConfTarifa = tct.idConfTarifa AND ttr.idFolioSubReferencia = (SELECT idFolioSubReferencia FROM tFolioTransitorioSubReferencia WHERE idSubReferencia = " + iIdSubReferencia + @"))) + '''' ELSE 'value=''' + (SELECT CONVERT(VARCHAR, MIN(cobroMinimo)) FROM tReglaTarifa WHERE idConfTarifa = tct.idConfTarifa) + '''' END) +'/>' AS Monto, 
                            '<input id=''htxtSubtotal' + CONVERT(VARCHAR,tct.idConfTarifa) + ''' 
                             class=''input-sm form-control'' type=''number'' disabled ' + (CASE WHEN EXISTS (SELECT * FROM tTarifaReferencia ttr WHERE ttr.idConfTarifa = tct.idConfTarifa AND ttr.idFolioSubReferencia = 
                            (SELECT idFolioSubReferencia FROM tFolioTransitorioSubReferencia WHERE idSubReferencia = " + iIdSubReferencia + @")) THEN 'value=''' + CONVERT(VARCHAR, (SELECT subtotal FROM tTarifaReferencia ttr WHERE ttr.idConfTarifa = tct.idConfTarifa AND ttr.idFolioSubReferencia = (SELECT idFolioSubReferencia FROM tFolioTransitorioSubReferencia WHERE idSubReferencia = " + iIdSubReferencia + @"))) + '''' ELSE 'value=''''' END) +'/>' AS Subtotal, 
                            '<input id=''htxtMontoIVA' + CONVERT(VARCHAR,tct.idConfTarifa) + ''' class=''input-sm form-control'' type=''number'' disabled ' + (CASE WHEN EXISTS (SELECT * FROM tTarifaReferencia ttr WHERE ttr.idConfTarifa = tct.idConfTarifa AND ttr.idFolioSubReferencia = 
                            (SELECT idFolioSubReferencia FROM tFolioTransitorioSubReferencia WHERE idSubReferencia = " + iIdSubReferencia + @")) THEN 'value=''' + CONVERT(VARCHAR, (SELECT iva FROM tTarifaReferencia ttr WHERE ttr.idConfTarifa = tct.idConfTarifa AND ttr.idFolioSubReferencia = (SELECT idFolioSubReferencia FROM tFolioTransitorioSubReferencia WHERE idSubReferencia = " + iIdSubReferencia + @"))) + '''' ELSE 'value=''''' END) +'/>' AS MontoIVA,
	                        '<input id=''htxtMontoRetencion' + CONVERT(VARCHAR,tct.idConfTarifa) + ''' class=''input-sm form-control'' type=''number'' disabled ' +  'value=''''' +'/>' AS MontoRetencion,  
                            '<input id=''htxtTotal' + CONVERT(VARCHAR,tct.idConfTarifa) + ''' class=''input-sm form-control'' type=''number'' disabled ' + (CASE WHEN EXISTS (SELECT * FROM tTarifaReferencia ttr WHERE ttr.idConfTarifa = tct.idConfTarifa AND ttr.idFolioSubReferencia = 
                            (SELECT idFolioSubReferencia FROM tFolioTransitorioSubReferencia WHERE idSubReferencia = " + iIdSubReferencia + ")) THEN 'value=''' + CONVERT(VARCHAR, (SELECT total FROM tTarifaReferencia ttr WHERE ttr.idConfTarifa = tct.idConfTarifa AND ttr.idFolioSubReferencia = (SELECT idFolioSubReferencia FROM tFolioTransitorioSubReferencia WHERE idSubReferencia = " + iIdSubReferencia + @"))) + '''' ELSE 'value=''''' END) +'/>' AS Total, 
                            '<div class=''text-center''><span id=''hbtnAsignar' + CONVERT(VARCHAR,tct.idConfTarifa) + ''' dataID =''' + CONVERT(VARCHAR,tct.idConfTarifa) + 
                            ''' class=''fa fa-check-square fa-' + (CASE WHEN EXISTS (SELECT * FROM tTarifaReferencia ttr WHERE ttr.idConfTarifa = tct.idConfTarifa AND ttr.idFolioSubReferencia = 
                            (SELECT idFolioSubReferencia FROM tFolioTransitorioSubReferencia WHERE idSubReferencia = " + iIdSubReferencia + @")) THEN 'red' ELSE 'green' END) + '-sm btn-agregar'' onclick=''fn_ClicAgregar(event);''></span></div>' AS Controles 
                        FROM tConfiguracionTarifa tct 
                        WHERE tct.idTipoMaterial = " + iIdMaterial + @"  AND tct.idTipoOperacion = ( 
                            SELECT idTipoOperacion 
                            FROM tSubReferencia 
                            WHERE idSubReferencia = " + iIdSubReferencia + @" 
                        ) AND 
                              tct.idCliente = ( 
                            SELECT TOP 1 idCliente 
                            FROM tFolioTransitorio tft 
                                 JOIN 
                                 tFolioTransitorioSubReferencia tfts 
                                 ON tft.idFolioTransitorio = tfts.idFolioTransitorio 
                            WHERE idSubReferencia = " + iIdSubReferencia + @" 
                        ) AND tct.idEstatus != 2 
                         AND tct.idConfTarifa IN (SELECT tcta.idConfTarifa FROM tConfiguracionTarifaAduan tcta WHERE tcta.idConfTarifa = tct.idConfTarifa AND 
                                     tcta.idAduana = (SELECT tsub.idAduana FROM tSubReferencia tsub WHERE tsub.idSubReferencia = " + iIdSubReferencia + @")) 
                         AND 1 = (SELECT 
                                          CASE WHEN  
                                                  (SELECT cs.cveSunServicio 
                                                  FROM cServicio cs 
                                                  WHERE cs.idServicio = tct.idServicio) LIKE 'NCS%' 
                                          THEN 
                                              CASE WHEN tsr.idTipoReferencia = 51 THEN 
                                                  1 
                                              ELSE 
                                                  0 
                                              END 
                                          ELSE 
                                              CASE WHEN tsr.idTipoReferencia = 51 THEN 
                                                  0 
                                              ELSE 
                                                  1 
                                              END 
                                          END 
                                      FROM tSubReferencia tsr 
                                      WHERE tsr.idSubReferencia = " + iIdSubReferencia + ")";
        DataTable dtbTarifas = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        // Generar el datatable
        objUtilerias.sNombre = "htblTarifasAsignar";
        objUtilerias.arrColumnasFiltro = new string[] { "Tarifa", "Operacion", "Regla", "Servicio", "IVA", "Retencion" };
        objUtilerias.arrColumnasSinFiltro = new string[] { "Cantidad", "Monto", "Subtotal", "MontoIVA", "MontoRetencion", "Total", "Controles" };
        objUtilerias.fn_GeneraTabla(objUtilerias, dtbTarifas);
        // Retornar el datatable generado
        return objUtilerias;
    }

    public Utilerias fn_LlenarTablaNormal(FolioTransitorio oFolio)
    {
        Conexion objConexion = new Conexion();
        string sQuery = "SELECT DISTINCT  '<span class=\"fa fa-circle\" style=\"color:'  " +
                        "            + ceft.color  + '; font-size: 18px;\"></span>&nbsp;'  " +
                        "            + tf.folio AS [Folio_transitorio],            " +
                        "            ceft.nombre [Estatus],         " +
                        "            tc.nomCliente [Cliente],          " +
                        "            ca.aduana + '-' + ca.denominacion [Aduana], " +
                        "            ts.refOperativa [Referencia_operativa],         " +
                        "            '<div class=\"text-center\">' +   " +
                        "            (CASE WHEN ceft.nombre = 'Eliminado' THEN " +
                        "                '&nbsp' " +
                        "            ELSE " +
                        "            '&nbsp;' +  " +
                        "            '<span class=\"fa fa-check fa-green-sm tooltipAzul\" font-size: 18px;\" onclick=\"javascript:fn_NuevoTarificarFolio(''' + dbo.fn_EncodeB64(tf.folio) + ''')\"><span class=\"tooltip-top tooltiptextAzul\">Tarificar Nuevo</span></span>' +  " +
                        "            (CASE WHEN ceft.nombre = 'Nuevo' THEN " +
                        "            '<span class=\"fa fa-pencil fa-yellow-sm tooltipAzul\" font-size: 18px;\" onclick=\"javascript:fn_EditarFolio(''' + dbo.fn_EncodeB64(tf.folio) + ''')\"><span class=\"tooltip-top tooltiptextAzul\">Editar</span></span>'  " +
                        "            ELSE " +
                        "            '&nbsp;' " +
                        "            END)+ " +
                        "            '<span class=\"fa fa-trash fa-red-sm tooltipAzul\" font-size: 18px;\" onclick=\"javascript:fn_EliminarFolio(''' + dbo.fn_EncodeB64(tf.folio) + ''')\"><span class=\"tooltip-top tooltiptextAzul\">Eliminar</span></span></div>' " +
                        "            END) AS [Controles] " +
                        "    FROM      " +
                        "        (SELECT tft.folioTransitorio AS [folio],  " +
                        "                MIN(tfts.idSubReferencia) AS [Referencia]       " +
                        "         FROM tFolioTransitorio tft            " +
                        "         LEFT JOIN           " +
                        "         tFolioTransitorioSubReferencia tfts            " +
                        "         ON tft.idFolioTransitorio = tfts.idFolioTransitorio      " +
                        "         WHERE idTipoFactura = 1 " +
                        "         GROUP BY tft.folioTransitorio) AS [tf]     " +
                        "         JOIN       " +
                        "         tFolioTransitorio tft       " +
                        "         ON tf.folio = tft.folioTransitorio        " +
                        "         JOIN       " +
                        "         cEstatusFolioTransitorio ceft       " +
                        "         ON tft.idEstatusFT = ceft.idEstatusFT         " +
                        "         LEFT JOIN       " +
                        "         tSubReferencia ts       " +
                        "         ON tf.Referencia = ts.idSubReferencia      " +
                        "         LEFT JOIN       " +
                        "         tCliente tc       " +
                        "         ON ts.idClienteContable = tc.idCliente        " +
                        "         LEFT JOIN       " +
                        "         cAduana ca       " +
                        "         ON ts.idAduana = ca.idAduana       " +
                        "    WHERE  " +
                        "        ca.idAduana IN ( " +
                        "            SELECT tuca.idAduana " +
                        "            FROM tUsuarioComitenteAduana tuca " +
                        "                 JOIN " +
                        "                 tUsuarioComitente tuc " +
                        "                 ON tuca.idUsuarioComitente = tuc.idUsuarioComitente " +
                        "            WHERE " +
                        "                tuc.idUsuario = " + oFolio.iIdUsuario + " " +
                        "        )";
        DataTable dtbDatos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        Utilerias objUtilerias = new Utilerias();
        objUtilerias.arrColumnasFiltro = new string[] { "Folio_transitorio", "Estatus", "Cliente", "Aduana", "Referencia_operativa" };
        objUtilerias.arrColumnasSinFiltro = new string[] { "Controles" };
        objUtilerias.sNombre = "htblLista_hdvNormal";
        objUtilerias.fn_GeneraTabla(objUtilerias, dtbDatos);
        return objUtilerias;
    }

    #endregion

    public void fn_ActualizaMonto(FolioTransitorio objFolio)
    {
        try
        {
            Conexion objConexion = new Conexion();
            string sQuery = @"UPDATE tServicioFactura
                              SET total=" + objFolio.fMonto +
                            @" , subtotal=" + objFolio.fSubtotal +
                            @" , iva=" + objFolio.fIva +
                            @" WHERE idServicioFactura=" + objFolio.sIdServicio;

            string sRes = objConexion.ejecutarComando(sQuery);
            if (sRes == "1")
            {
                objFolio.iResultado = 1;
                objFolio.sMensaje = "Se actualizó el monto correctamente.";
            }
            else
            {
                objFolio.iResultado = 2;
                objFolio.sMensaje = "Ocurrió un error al actualizar el monto.";
            }
        }
        catch (Exception e)
        {
            objFolio.iResultado = 3;
            objFolio.sMensaje = "Ha ocurrido una excepción al actualizar el monto: " + e.Message.ToString();
        }
    }

    /// <summary>
    /// Método para validar si el cliente y aduana se pueden cambiar de oficina
    /// </summary>
    /// <param name="iIdFolioTransitorio"></param>
    /// <param name="iIdCliente"></param>
    /// <returns></returns>
    public Resultado fn_ValidarCambioOficina(int iIdFolioTransitorio, int iIdCliente)
    {
        //Se instancian las clases
        Resultado objResultado = new Resultado();
        Conexion objConexion = new Conexion();
        //Se crea la consulta
        string sQuery = @"select case when count(*)>0 then 1 else 0 end from tCambioOficinaF tco
                        where tco.idCliente="+iIdCliente+@" and tco.idAduana=(select idAduana from tSubReferencia ts where ts.idSubreferencia=
                        (select top 1 idSubReferencia from tFolioTransitorioSubreferencia tfts 
	                        where tfts.idFolioTransitorio="+iIdFolioTransitorio+"))";
        //Se ejecuta la consulta
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se valida que haya resultado
        if (sRes[0] == "1")
        {
            //Se valida que permita realizar el cambio
            if (sRes[1] == "1")
            {
                //Se asigna resultado
                objResultado.iResultado = 1;
            }
            else
            {
                //Se asigna resultado
                objResultado.iResultado = 0;
            }
        }
        else
        {
            //Se asigna resultado
            objResultado.iResultado = 0;
        }
        //Se devuelve el objeto
        return objResultado;
    }

    /// <summary>
    /// Método para realizar el cambio de oficina del folio transitorio
    /// </summary>
    /// <param name="iIdFolioTransitorio"></param>
    /// <param name="iIdOficina"></param>
    /// <returns></returns>
    public Resultado fn_CambiarOficina(int iIdFolioTransitorio, int iIdOficina)
    {
        //Se instancia la clase
        Resultado objResultado = new Resultado();
        Conexion objConexion = new Conexion();
        //Se crea la consulta 
        string sQuery = @"select isnull(tof.idOficina,0) from tSubReferencia ts
                        left join tSubReferenciaAdicional tsa on ts.idSubReferencia=tsa.idSubReferencia
                        inner join tOficina tof on tof.idOficina=tsa.idOficina
                        where ts.idSubReferencia=(select top 1 idSubReferencia 
							                        from tFolioTransitorioSubReferencia tfts 
							                        where tfts.idFolioTransitorio="+iIdFolioTransitorio+")";
        //Se valida si es la misma oficina que tenia asignada
        string[] sResOut = objConexion.ejecutarConsultaRegistroSimple(sQuery);

        //Se valida si hubo exito en la consulta
        if (sResOut[0]!="1")
        {
            objResultado.iResultado = 0;
            objResultado.sMensaje = "Ocurrió un error al cambiar la oficina";
            return objResultado;
        }

        int iOficinaO;
        try
        {
            iOficinaO=int.Parse(sResOut[1]);
        }
        catch { iOficinaO = 0; }
        //Se valida si es la oficina anterior
        if (iOficinaO == iIdOficina || iIdOficina==0)
        {
            //Se quita la seleccion
            sQuery = "update tFolioTransitorio set aplicaCambioOficina=0 where idFolioTransitorio="+iIdFolioTransitorio;
        }
        else
        {
            //Se cambia la oficina
            sQuery = "update tFolioTransitorio set aplicaCambioOficina=1 where idFolioTransitorio=" + iIdFolioTransitorio;
        }
        //Se ejecuta la consulta
        string sRes = objConexion.ejecutarComando(sQuery);
        //Se valida si se ejecuto correctamente
        if (sRes == "1")
        {
            objResultado.iResultado = 1;
            objResultado.sMensaje = "Oficina cambiada correctamente";
        }
        else
        {
            objResultado.iResultado = 0;
            objResultado.sMensaje = "Ocurrió un error al cambiar la oficina";
        }

        //Se regresa el objeto
        return objResultado;
    }

    /// <summary>
    /// Metodo para obtener la informacion complementaria obtenida por SOP
    /// </summary>
    /// <param name="objFolioTransitorio"></param>
    public void fn_ObtenerInformacionComplementaria(FolioTransitorio objFolioTransitorio)
    {
        // Instancia conexion
        Conexion objConexion = new Conexion();
        // Arreglo de columnas a consultar
        string[] arrColumnas = new string[] { "sAETC", "sFOLIO", "sCOLAAVION", "sVuelo", "sFechaL",
                                              "sTIPOL", "sComentarios"};
        // Crea la query para obtener los datos
        string sQuery = @"SELECT AETC as sAETC, Folio as sFOLIO, ColaAvion AS sCOLAAVION, Vuelo AS sVuelo,
                        case when FechaLiberacion is null then ''else CONVERT(varchar,FechaLiberacion,103) end as sFechaL,
                        TipoLiberacion as sTIPOL, Comentarios as sComentarios
		                FROM tInformacionComplementariaFacturacion where idSubreferencia =" + objFolioTransitorio.iIdSubreferencia;
        //llena lista
        string sRespuesta = objConexion.ejecutaRecuperaObjeto<FolioTransitorio>(sQuery, arrColumnas, objFolioTransitorio);
        // Valida que se halla consultado correctamente
        if (sRespuesta != "1")
        {
            objFolioTransitorio.iResultado = 0;
            objFolioTransitorio.sMensaje = "Error al consultar la referencia";
        }
        else
        {
            objFolioTransitorio.iResultado = 1;
        }
    }

    /// <summary>
    /// Metodo para crear la tabla con datos de Guia y Factura de la información complementaria
    /// </summary>
    /// <param name="objFolioTransitorio"></param>
    /// <returns></returns>
    public DataTable fn_CrearTablaGuiasFactura(FolioTransitorio objFolioTransitorio)
    {
        // Instanciar clase conexion
        Conexion objConexion = new Conexion();
        string sQuery;
        sQuery = "SELECT Guia, NoFacturaComercial, PesoFactura, BultoFactura FROM tInformacionComplementariaFacturacion where idSubreferencia = " + objFolioTransitorio.iIdSubreferencia;

        // Ejecutar la consulta
        DataTable dtbGuiaFactura = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);
        // Retornar datatable 
        return dtbGuiaFactura;
    }

    /// <summary>
    /// Metodo para obtener la informacion pedimento para Laredo
    /// </summary>
    /// <param name="objFolioTransitorio"></param>
    public void fn_ObtenerInformacionPedimentoLaredo(FolioTransitorio objFolioTransitorio)
    {
        // Instancia conexion
        Conexion objConexion = new Conexion();
        // Arreglo de columnas a consultar
        string[] arrColumnas = new string[] { "iCajas", "iAutos", "iMedioTrans" };

        // Crea la query para obtener los datos
        string sQuery = @"SELECT CantidadContenedores as iCajas,cantidadAutos as iAutos,TipoTransporte as iMedioTrans
		                    FROM tPedimento tP 	
		                    where  idSubReferencia =" + objFolioTransitorio.iIdSubreferencia;
        //llena lista
        string sRespuesta = objConexion.ejecutaRecuperaObjeto<FolioTransitorio>(sQuery, arrColumnas, objFolioTransitorio);
        // Valida que se halla consultado correctamente
        if (sRespuesta != "1")
        {
            objFolioTransitorio.iResultado = 0;
            objFolioTransitorio.sMensaje = "Error al consultar la referencia";
        }
        else
        {
            objFolioTransitorio.iResultado = 1;
        }
    }
}