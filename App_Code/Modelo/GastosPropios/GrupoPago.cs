using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

/// <summary>
/// Descripción breve de GrupoPago
/// </summary>
public class GrupoPago
{
	public GrupoPago()
	{
		//
		// TODO: Agregar aquí la lógica del constructor
		//
	}

    #region VARIABLES
    // Variables de Objeto
    public string sRutaCompleta { set; get; }
    public int iIdGrupoPago { set; get; }
    public string sFecha { set; get; }
    public int iIdAutor { set; get; }
    public int iIdEstatus { set; get; }
    public int iIdComitente { set; get; }
    public string sArchivoPDF { set; get; }
    public string sIdsGrupoPago { set; get; }
    public int iIdUsuario { set; get; }
    public bool bCheckTodos { set; get; }
    public bool bCheckGP { set; get; }
    public int iSelect { set; get; }
    public string sCveGrupoPago { set; get; }
    public string sRutaR { set; get; }

    //Se declaran atributos de LayOut
    public string sClaveOperacion { get; set; }
    public string sAsuntoBeneficiario { get; set; }
    public string sAsuntoOrdenante { get; set; }
    public string sConceptoCIE { get; set; }
    public string sConvenioCIE { get; set; }
    public string sDivisaOperacion { get; set; }
    public string sImporteOperacion { get; set; }
    public string sTitularAsuntoBeneficiario { get; set; }
    public string sNumeroBancoBeneficiario { get; set; }
    public string sMotivoPago { get; set; }
    public string sDisponibilidad { get; set; }
    public string sReferenciaCIE { get; set; }
    public string sCadena1 { get; set; }
    public string sEspacio1 { get; set; }
    public string sFechaPago { get; set; }
    public string sTransaccion { get; set; }
    public string sReferencia { get; set; }
    public string sSecuencial { get; set; }
    public string sRFC { get; set; }
    public string sMoneda { get; set; }
    public string sCodigoBeneficiario { get; set; }
    public string sMonto { get; set; }
    public string sEspacio2 { get; set; }
    public string sReferenciaNumerica { get; set; }
    public string sReferenciaAlfanumerica { get; set; }
    public string sDetallesAdicionalesI { get; set; }
    public string sDetallesAdicionalesII { get; set; }
    public string sCodigoTransaccion { get; set; }
    public string sTipoCuenta { get; set; }
    public string sNombreBeneficiario { get; set; }
    public string sEspacio3 { get; set; }
    public string sDireccionBeneficiario { get; set; }
    public string sEspacio4 { get; set; }
    public string sCodigoBancoBeneficiario { get; set; }
    public string sEspacio5 { get; set; }
    public string sNumeroCuentaBeneficiario { get; set; }
    public string sTipoCuentaBeneficiario { get; set; }
    public string sDireccionBanco { get; set; }
    public string sImporte { get; set; }
    public string sCadena2 { get; set; }
    public string sCadena3 { get; set; }
    public string sFechaAcreditacion { get; set; }
    public string sNumeroCuentaDebitoPropia { get; set; }
    public string sEspacio6 { get; set; }
    public string sEspacio7 { get; set; }
    public string sCadena4 { get; set; }
    public string sMail { get; set; }
    public string sImporteMaximo { get; set; }
    public string sEspacio8 { get; set; }
    public string sNotificacion { get; set; }
    public string sEspacio9 { get; set; }
    public string sEspacio10 { get; set; }
    public string sEspacio11 { get; set; }
    public string sEspacio12 { get; set; }
    public string sEspacio13 { get; set; }
    public string sEspacio14 { get; set; }
    public string sEspacio15 { get; set; }
    public string sEspacio16 { get; set; }

    // Variables de Respuesta
    public int iIdResultado { set; get; }
    public string sMensaje { set; get; }
    #endregion

    /// <summary>
    /// Función para mostrar PDF.
    /// </summary>
    /// <param name="objGrupoPago"></param>
    /// <returns></returns>
    public string fn_mostrarPDF(GrupoPago objGrupoPago)
    {
        // Instancias clases
        Conexion objConexion = new Conexion();

        // Consulta para sacar nombre y ruta del pdf
        string sQuery = "select rutaPDF + '' + nomPDF from tGrupoPago where idGrupoPago = " + iIdGrupoPago;
        string[] sResultado = objConexion.ejecutarConsultaRegistroSimple(sQuery);

        // Validación 
        if (sResultado[0] == "1")
        {
            sRutaCompleta = sResultado[1];
        }
 
        return sRutaCompleta;
    }

    /// <summary>
    /// Función para eliminar el grupo de pago.
    /// </summary>
    public void fn_EliminarGrupoPago()
    {
            // Instancia Clase Conexión.7
        Conexion objConexion = new Conexion();

        // Declaración de variables.
        string sRespuesta = "";
        string[] aRespuesta = { };

        // Manda llamar procedimiento almacenado.
        sRespuesta = objConexion.generarSP("pa_EliminarGrupoPago", 0);

        if (sRespuesta == "1")
        {
            try
            {
                // Se pasan parametros a procedimiento almacenado.
                objConexion.agregarParametroSP("@iIdGrupoPago", SqlDbType.Int, iIdGrupoPago.ToString());
                objConexion.agregarParametroSP("@iIdUsuario", SqlDbType.Int, iIdUsuario.ToString());

                // Retorna variable desde BD.
                aRespuesta = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");

                if (aRespuesta[1] == "1")
                {
                    iIdResultado = 1;
                    sMensaje = "Grupo de Pago eliminado correctamente.";
                }
                else
                {
                    iIdResultado = 2;
                    sMensaje = "Error en procedimiento: " + aRespuesta[0];
                }
            }
            catch (Exception ex)
            {
                iIdResultado = 0;
                sMensaje = "Error inesperado: " + ex.Message;
            }
        }
        else
        {
            iIdResultado = 0;
            sMensaje = "Error de conexión, favor de intentar más tarde.";
        }
    }

    /// <summary>
    /// Función para guardar PDF en sistema.
    /// </summary>
    /// <param name="objGrupoPago"></param>
    public void fn_GuardarPDF(GrupoPago objGrupoPago)
    {
        try
        {
            // Instancia clase conexión.
            Conexion objConexion = new Conexion();

            // Declara variables.
            string sQuery = "";
            string[] sIdsGP = { }, sResQuery = { };

            // Update para actualizar la ruta del PDF y el nombre del PDF.
            sQuery = "Update tGrupoPago set nomPDF = '" + sArchivoPDF + ".pdf', rutaPDF = '" + sRutaCompleta + "', idEstatusGrupoPago = 3" +
                        " where idGrupoPago in (" + sIdsGrupoPago + ")";
            sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

            // Separa los id´s en arreglo
            sIdsGP = sIdsGrupoPago.Split(',');

            // Checa cuantos id´s tiene el string
            if (sIdsGP.Length > 1)
            {
                for (int i = 0; i < sIdsGP.Length; i++)
                {
                    // Inserta en log de grupo
                    sQuery = "insert into tLogGrupoPago values (" + sIdsGP[i] + ", " + iIdUsuario + ", 3, GETDATE(), 'Carga de PDF')";
                    sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                }
            }
            else
            {
                // Inserta en log de grupo
                sQuery = "insert into tLogGrupoPago values (" + sIdsGrupoPago + ", " + iIdUsuario + ", 3, GETDATE(), 'Carga de PDF')";
                sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            }

            // Update para actualizar la bandera de pagado a las órdenes de compra que se cargó PDF.
            sQuery = "Update tOrdenCompra set banderaPagado = 1 where idOrdenCompra in " +
                        " (Select toc.idOrdenCompra from tGrupoPago tgp join tGrupoPagoOrdenCompra tgpo" +
                        " on tgp.idGrupoPago = tgpo.idGrupoPago join tOrdenCompra toc" +
                        " on toc.idOrdenCompra = tgpo.idOrdenCompra" +
                        " where tgpo.idGrupoPago in (" + sIdsGrupoPago + ")  " +
                        " Group by toc.idOrdenCompra)";
            sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

            if (sResQuery[0] == "1")
            {
                iIdResultado = 1;
                sMensaje = "Archivo PDF cargado correctamente.";
            }
            else
            {
                iIdResultado = 0;
                sMensaje = "No se pudo cargar el archivo PDF correctamente.";
            }
        }
        catch (Exception ex)
        {
            iIdResultado = 0;
            sMensaje = "Error inesperado: " + ex.Message;
        }
    }

    /// <summary>
    /// Método para validar el botón de la carga de PDF.
    /// </summary>
    /// <param name="objGrupoPago"></param>
    public void fn_ValidaBotonCargaPDF(GrupoPago objGrupoPago)
    {
        try
        {
            // Instacia clase conexión.
            Conexion objConexion = new Conexion();

            // Declaración de variables.
            string sQuery = "";
            string[] sRespuesta = { };

            // Validación de filtros
            if (iIdComitente != 0 && iIdEstatus != 0 && sFecha != "" && iIdAutor != 0)
            { // Todos
                // Query para verificar que existen registros en listado de Grupos de Pago
                sQuery = "Select COUNT(idComitente) From v_ListaGruposDePago where idComitente = " + iIdComitente + " and idEstatus = " + iIdEstatus +
                            " and fechaCreacion = '" + sFecha + "' and idUsuario = " + iIdAutor;
            }
            else if (iIdComitente != 0 && iIdEstatus != 0 && sFecha != "")
            { // Comitente, estatus, fecha
                // Query para verificar que existen registros en listado de Grupos de Pago
                sQuery = "Select COUNT(idComitente) From v_ListaGruposDePago where idComitente = " + iIdComitente + " and idEstatus = " + iIdEstatus +
                            " and fechaCreacion = '" + sFecha + "'";
            }
            else if (iIdComitente != 0 && sFecha != "" && iIdAutor != 0)
            { // Comitente, fecha, autor
                // Query para verificar que existen registros en listado de Grupos de Pago
                sQuery = "Select COUNT(idComitente) From v_ListaGruposDePago where idComitente = " + iIdComitente + 
                            " and fechaCreacion = '" + sFecha + "' and idUsuario = " + iIdAutor;
            }
            else if (iIdComitente != 0 && iIdEstatus != 0 && iIdAutor != 0)
            { // Comitente, estatus, autor
                // Query para verificar que existen registros en listado de Grupos de Pago
                sQuery = "Select COUNT(idComitente) From v_ListaGruposDePago where idComitente = " + iIdComitente + " and idEstatus = " + iIdEstatus +
                            " and idUsuario = " + iIdAutor;
            }
            else if (iIdComitente != 0 && iIdEstatus != 0)
            { // Comitente y estatus
                // Query para verificar que existen registros en listado de Grupos de Pago
                sQuery = "Select COUNT(idComitente) From v_ListaGruposDePago where idComitente = " + iIdComitente + " and idEstatus = " + iIdEstatus;
            }
            else if (iIdComitente != 0 && iIdAutor != 0)
            { // Comitente, Autor
                // Query para verificar que existen registros en listado de Grupos de Pago
                sQuery = "Select COUNT(idComitente) From v_ListaGruposDePago where idComitente = " + iIdComitente + " and idUsuario = " + iIdAutor;
            }
            else if (iIdComitente != 0 && sFecha != "")
            { // Comitente, fecha
                // Query para verificar que existen registros en listado de Grupos de Pago
                sQuery = "Select COUNT(idComitente) From v_ListaGruposDePago where idComitente = " + iIdComitente + " and fechaCreacion = '" + sFecha + "'";
            }
            else if (iIdComitente != 0)
            { // Comitente
                // Query para verificar que existen registros en listado de Grupos de Pago
                sQuery = "Select COUNT(idComitente) From v_ListaGruposDePago where idComitente = " + iIdComitente;
            }
            
            // Se ejecuta Query
            sRespuesta = objConexion.ejecutarConsultaRegistroSimple(sQuery);

            // Si la respuesta es 0 se oculta botón sino se muestra
            if (sRespuesta[1] != "0")
            {
                iIdResultado = 1;
            }
            else
            {
                iIdResultado = 2;
            }
        }
        catch (Exception ex)
        {
            iIdResultado = 0;
            sMensaje = "Ocurrio un error inesperado: " + ex.Message;
        }
    }

    /// <summary>
    /// Método para seleccionar todos los grupos de pago para cargarle PDF
    /// </summary>
    /// <param name="objGrupoPago"></param>
    public void fn_SeleccionarTodos(GrupoPago objGrupoPago)
    {
        // Instancia clase conexión
        Conexion objConexion = new Conexion();

        // Declaración de variables
        string sQuery = "";
        List<string> lstIdGruposPago = new List<string>();
        int iNumIdGP = 0, iContIdGP = 0;
        bool bFirst = true;

        try
        {
            // Validación de filtros
            if (iIdComitente != 0 && iIdEstatus != 0 && sFecha != "" && iIdAutor != 0)
            { // Todos
                // Query para traernos el id de los grupos de pago
                sQuery = "Select idGrupoPago From v_ListaGruposDePago " +
                            " where idComitente = " + iIdComitente + " and idEstatus = " + iIdEstatus +
                            " and fechaCreacion = '" + sFecha + "' and idUsuario = " + iIdAutor;
            }
            else if (iIdComitente != 0 && iIdEstatus != 0 && sFecha != "")
            { // Comitente, estatus, fecha
                // Query para traernos el id de los grupos de pago
                sQuery = "Select idGrupoPago From v_ListaGruposDePago " +
                            " where idComitente = " + iIdComitente + " and idEstatus = " + iIdEstatus +
                            " and fechaCreacion = '" + sFecha + "'";
            }
            else if (iIdComitente != 0 && sFecha != "" && iIdAutor != 0)
            { // Comitente, fecha, autor
                // Query para traernos el id de los grupos de pago
                sQuery = "Select idGrupoPago From v_ListaGruposDePago " +
                            " where idComitente = " + iIdComitente +
                            " and fechaCreacion = '" + sFecha + "' and idUsuario = " + iIdAutor;
            }
            else if (iIdComitente != 0 && iIdEstatus != 0 && iIdAutor != 0)
            { // Comitente, estatus, autor
                // Query para traernos el id de los grupos de pago
                sQuery = "Select idGrupoPago From v_ListaGruposDePago " +
                            " where idComitente = " + iIdComitente + " and idEstatus = " + iIdEstatus +
                            " and idUsuario = " + iIdAutor;
            }
            else if (iIdComitente != 0 && iIdEstatus != 0)
            { // Comitente y estatus
                // Query para traernos el id de los grupos de pago
                sQuery = "Select idGrupoPago From v_ListaGruposDePago " +
                            " where idComitente = " + iIdComitente + " and idEstatus = " + iIdEstatus;
            }
            else if (iIdComitente != 0 && iIdAutor != 0)
            { // Comitente, Autor
                // Query para traernos el id de los grupos de pago
                sQuery = "Select idGrupoPago From v_ListaGruposDePago " +
                            " where idComitente = " + iIdComitente + " and idUsuario = " + iIdAutor;
            }
            else if (iIdComitente != 0 && sFecha != "")
            { // Comitente, fecha
                // Query para traernos el id de los grupos de pago
                sQuery = "Select idGrupoPago From v_ListaGruposDePago " +
                            " where idComitente = " + iIdComitente + "and fechaCreacion = '" + sFecha + "'";
            }
            else if (iIdComitente != 0)
            { // Comitente
                // Query para traernos el id de los grupos de pago
                sQuery = "Select idGrupoPago From v_ListaGruposDePago " +
                            " where idComitente = " + iIdComitente + " and idEstatus = 2";
            }

            // Coloca id's a lista
            lstIdGruposPago = objConexion.ejecutarConsultaRegistroMultiples(sQuery);

            // Obtenemos el número total de id´s
            iNumIdGP = (lstIdGruposPago.Count - 1);

            // Se recorre lista
            foreach (var sId in lstIdGruposPago)
            {
                if (!bFirst)
                {
                    if (iNumIdGP != iContIdGP)
                    {
                        sIdsGrupoPago += sId + ",";
                    }
                    else
                    {
                        sIdsGrupoPago += sId;
                    }
                }
                else
                    bFirst = false;
                // Cuenta id que se van agregando
                iContIdGP++;
            }

            // Se valida que se hayan recuperado las id´s correctamente.
            if (lstIdGruposPago[0] == "1")
            {
                iIdResultado = 1;
                sMensaje = sIdsGrupoPago;
            }
            else
            {
                iIdResultado = 0;
                sMensaje = "Error al seleccionar todos";
            }
        }
        catch(Exception ex)
        {
            iIdResultado = 0;
            sMensaje = "Error inesperado: " + ex.Message;
        }
    }


    /// <summary>
    /// Método para seleccionar individualmente Grupo de Pago
    /// </summary>
    /// <param name="objGrupoPago"></param>
    public void fn_SeleccionarGruposPago(GrupoPago objGrupoPago)
    {
        // Instancia clase conexión
        Conexion objConexion = new Conexion();

        // Declaración de variables
        string sQuery = "", sQuery2 = "";
        string[] sResQuery = { }, sResQuery2 = { }, sArrIdGP = { };

        try
        {
            // Checa si el check de grupo se seleccionó o no
            if (bCheckGP)
            {
                if (sIdsGrupoPago != "")
                { // Checa si hay check´s de grupo seleccionados
                    // Query para ver el número de id´s que están seleccionados
                    sQuery = "Select COUNT(idGrupoPago) From v_ListaGruposDePago where idComitente = " + iIdComitente + " and idGrupoPago in (" + sIdsGrupoPago + ")";
                    sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                    // Query para checar el número de checks disponibles
                    sQuery2 = "Select COUNT(idGrupoPago) From v_ListaGruposDePago where idComitente = " + iIdComitente + " and idEstatus = 2";
                    sResQuery2 = objConexion.ejecutarConsultaRegistroSimple(sQuery2);

                    // Condición para ver si individualmente se seleccionaron todos.
                    if (sResQuery[1] == sResQuery2[1])
                    {
                        iIdResultado = 2;
                    }
                    else
                    {
                        iIdResultado = 3;
                    }
                }
                else
                {
                    sIdsGrupoPago += iIdGrupoPago.ToString();
                }
            }
            else
            {
                // Quita la opción de "Seleccionar Todos"
                iIdResultado = 3;
                sMensaje = sIdsGrupoPago;
            }
        }
        catch (Exception ex)
        {
            iIdResultado = 0;
            sMensaje = "Ocurrio un error inesperado: " + ex.Message;
        }
    }

    /// <summary>
    /// Método para descargar el Lay Out
    /// </summary>
    /// <param name="objGrupoPago"></param>
    public List<GrupoPago> fn_DescargarLayOut(GrupoPago objGrupoPago)
    {
        // Declaración de variables
        string sQuery = "", sQuery2 = "", sQuery3 = "", sRespuesta = "", sRuta = "", sRutaR = "", sCveGrupo = "";
        string[] sResQuery = { }, sRespuestaQuery = { }, arrColumnas;
        List<GrupoPago> lstLayOut = new List<GrupoPago>();

        // Instancia conexión
        Conexion objConexion = new Conexion();

        //agrega un objeto null en la primer posición 
        lstLayOut.Add(null);
        try
        {
            //Se declaran variables a utilizar
            sCveGrupo = "LayOut_" + sCveGrupoPago;
            
            // Validar creacion de LayOut 
            if (iIdComitente == 2)
            { //Creación de LayOut Banamex

                //arreglo de columnas a consultar
                arrColumnas = new string[] { "sCadena1", "sEspacio1", "sFechaPago", "sTransaccion", "sReferencia", "sSecuencial", "sRFC", "sMoneda", "sCodigoBeneficiario", "sMonto", "sEspacio2", 
                                                  "sReferenciaNumerica","sReferenciaAlfanumerica", "sDetallesAdicionalesI", "sDetallesAdicionalesII", "sCodigoTransaccion", "sTipoCuenta", "sNombreBeneficiario", 
                                                  "sEspacio3","sDireccionBeneficiario","sEspacio4", "sCodigoBancoBeneficiario", "sEspacio5", "sNumeroCuentaBeneficiario", "sTipoCuentaBeneficiario", "sDireccionBanco",
                                                  "sImporte", "sCadena2", "sCadena3","sFechaAcreditacion", "sNumeroCuentaDebitoPropia", "sEspacio6","sEspacio7", "sCadena4", "sMail", "sImporteMaximo", "sEspacio8", "sNotificacion",
                                                  "sEspacio9","sEspacio10","sEspacio11","sEspacio12","sEspacio13", "sEspacio14", "sEspacio15", "sEspacio16"};
                //variable squery
                sQuery = " select  sCadena1, sEspacio1, sFechaPago, sTransaccion, sReferencia, sSecuencial, sRFC, sMoneda, sCodigoBeneficiario,sMonto, sEspacio2, " +
                                " sReferenciaNumerica, sReferenciaAlfanumerica, sDetallesAdicionalesI, sDetallesAdicionalesII, sCodigoTransaccion, sTipoCuenta, sNombreBeneficiario, " +
                                " sEspacio3, sDireccionBeneficiario, sEspacio4, sCodigoBancoBeneficiario, sEspacio5, sNumeroCuentaBeneficiario, sTipoCuentaBeneficiario, sDireccionBanco,  " +
                                " sImporte, sCadena2, sCadena3, sFechaAcreditacion, sNumeroCuentaDebitoPropia, sEspacio6, sEspacio7, sCadena4, sMail, sImporteMaximo, sEspacio8, sNotificacion," +
                                " sEspacio9, sEspacio10, sEspacio11, sEspacio12, sEspacio13, sEspacio14, sEspacio15, sEspacio16  " +
                                " FROM v_LayOutBanamex  " +
                                " WHERE idGrupoPago = " + iIdGrupoPago;

                //llena lista
                sRespuesta = objConexion.ejecutaRecuperaObjetoLista<GrupoPago>(sQuery, arrColumnas, lstLayOut);
                
                //valida si la consulta se realiza correctamente
                if (sRespuesta == "1")
                {
                    // Agrega objeto a la lista 
                    lstLayOut[0] = objGrupoPago;

                    //Ruta donde se guardaran los LayOut
                    sRuta = HttpContext.Current.Server.MapPath(@"../../Documentos/GastosPropios/LayOut/" + sCveGrupo + ".txt");
                    sRutaR = "../../Documentos/GastosPropios/LayOut/" + sCveGrupo + ".txt";
                    //Verificar si existe archivo
                    if (System.IO.File.Exists(sRuta))
                    {
                        //Eliminar archivo para remplazarlo 
                        System.IO.File.Delete(sRuta);
                    }

                    //Crear archivo txt
                    System.IO.StreamWriter escritor = new System.IO.StreamWriter(sRuta);

                    // Recorre lista
                    foreach (GrupoPago objLinea in lstLayOut)
                    {
                        if (objLinea.sCadena1 != null)
                        {
                            //Se concatena la linea del txt
                            //var sVariable = objLinea.sIdOrdenCompra+""+objLinea.sIdOrdenPago;

                            var sVariable = objLinea.sCadena1 + objLinea.sEspacio1 + objLinea.sFechaPago + objLinea.sTransaccion + objLinea.sReferencia + objLinea.sSecuencial + objLinea.sRFC +
                            objLinea.sMoneda + objLinea.sCodigoBeneficiario + objLinea.sMonto + objLinea.sEspacio2 + objLinea.sReferenciaNumerica + objLinea.sReferenciaAlfanumerica +
                            objLinea.sDetallesAdicionalesI + objLinea.sDetallesAdicionalesII + objLinea.sCodigoTransaccion + objLinea.sTipoCuenta + objLinea.sNombreBeneficiario +
                            objLinea.sEspacio3 + objLinea.sDireccionBeneficiario + objLinea.sEspacio4 + objLinea.sCodigoBancoBeneficiario + objLinea.sEspacio5 + objLinea.sNumeroCuentaBeneficiario +
                            objLinea.sTipoCuentaBeneficiario + objLinea.sDireccionBanco + objLinea.sImporte + objLinea.sCadena2 + objLinea.sCadena3 + objLinea.sFechaAcreditacion + objLinea.sNumeroCuentaDebitoPropia +
                            objLinea.sEspacio6 + objLinea.sEspacio7 + objLinea.sCadena4 + objLinea.sMail + objLinea.sImporteMaximo + objLinea.sEspacio8 + objLinea.sNotificacion +
                            objLinea.sEspacio9 + objLinea.sEspacio10 + objLinea.sEspacio11 + objLinea.sEspacio12 + objLinea.sEspacio13 + objLinea.sEspacio14 + objLinea.sEspacio15 + objLinea.sEspacio16;


                            //Se escribe linea en el txt
                            escritor.WriteLine(sVariable.ToString());
                        }
                    }

                    // Query para sacar el monto total del Lay Out
                    sQuery3 = "select 'TRL'+REPLICATE('0', 15 - LEN(RTRIM(convert(char(15),COUNT(sCadena1)))))+" +
                                " RTRIM(convert(char(15),COUNT(sCadena1))) + " +
                                " REPLICATE('0', 15 - LEN(LTRIM(STR(SUM(CONVERT(float,sMonto))))))+ LTRIM(STR(SUM(CONVERT(float,sMonto))))+ " +
                                " REPLICATE('0',15) + REPLICATE('0', 15 - LEN(RTRIM(convert(char(15),COUNT(sCadena1)))))+ " +
                                " RTRIM(convert(char(15),COUNT(sCadena1))) sMontoTotal" +
                                " from v_LayOutBanamex" +
                                " where idGrupoPago =" + iIdGrupoPago;
                    // Recupera datos de la query 3
                    sRespuestaQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery3);

                    if (sRespuestaQuery[0] == "1")
                        //Se coloca resultado en LayOut 
                        escritor.WriteLine(sRespuestaQuery[1].ToString());

                    //cerrar las escritura del archivo
                    escritor.Close();
                    escritor.Dispose();

                    // Se cambia bandera pagado a ordenes de compra 
                    sQuery2 = " update tOrdenCompra set banderaPagado = 1 " +
                              " where idOrdenCompra in (select idOrdenCompra from dbo.tGrupoPagoOrdenCompra where idGrupoPago = " + iIdGrupoPago + " )";


                    //Variable para ejecutar Query
                    sRespuesta = objConexion.ejecutarComando(sQuery2);


                    if (sRespuesta != "1")
                    {
                        objGrupoPago.iIdResultado = 0;
                        objGrupoPago.sMensaje = sRespuesta;
                    }

                    //asigna respuesta
                    objGrupoPago.iIdResultado = 1;
                    objGrupoPago.sMensaje = "Lay Out Banamex Creado con éxito";
                    objGrupoPago.sRutaR = sRutaR;
                    //agrega objeto a la lista 
                    lstLayOut[0] = objGrupoPago;

                }
                else
                {
                    //asigna respuesta
                    objGrupoPago.iIdResultado = 0;
                    objGrupoPago.sMensaje = sRespuesta;
                    //agrega objeto a la lista 
                    lstLayOut[0] = objGrupoPago;
                }
            }
            else if (iIdComitente == 1)
            { //Creación de LayOut Bancomer

                //arreglo de columnas a consultar
                arrColumnas = new string[] { "sClaveOperacion", "sConceptoCIE", "sConvenioCIE","sAsuntoBeneficiario","sAsuntoOrdenante","sDivisaOperacion","sImporteOperacion", 
                                   "sTitularAsuntoBeneficiario", "sTipoCuenta","sNumeroBancoBeneficiario","sMotivoPago","sReferenciaNumerica","sDisponibilidad", "sReferenciaCIE"};
                //variable squery
                sQuery = " select  sClaveOperacion,sConceptoCIE, sConvenioCIE, sAsuntoBeneficiario,sAsuntoOrdenante,sDivisaOperacion,sImporteOperacion, " +
                                   " sTitularAsuntoBeneficiario, sTipoCuenta,sNumeroBancoBeneficiario,sMotivoPago,sReferenciaNumerica,sDisponibilidad, sReferenciaCIE " +
                                   " FROM v_LayOutBancomer  " +
                                   " WHERE idGrupoPago = " + iIdGrupoPago +
                                   " Order by sClaveOperacion desc ";


                //llena lista
                sRespuesta = objConexion.ejecutaRecuperaObjetoLista<GrupoPago>(sQuery, arrColumnas, lstLayOut);
                //valida si la consulta se realiza correctamente
                if (sRespuesta == "1")
                {

                    //agrega objeto a la lista 
                    lstLayOut[0] = objGrupoPago;

                    //Ruta donde se guardaran los LayOut
                    sRuta = HttpContext.Current.Server.MapPath(@"../../Documentos/GastosPropios/LayOut/" + sCveGrupo + ".txt");
                    sRutaR = "../../Documentos/GastosPropios/LayOut/" + sCveGrupo + ".txt";
                    //Verificar si existe archivo
                    if (System.IO.File.Exists(sRuta))
                    {
                        //Eliminar archivo para remplazarlo 
                        System.IO.File.Delete(sRuta);
                    }

                    //Crear archivo txt
                    System.IO.StreamWriter escritor = new System.IO.StreamWriter(sRuta);
                    // Recorre listado
                    foreach (GrupoPago objLinea in lstLayOut)
                    {
                        if (objLinea.sClaveOperacion != null)
                        {
                            //Se concatena la linea del txt
                            //var sVariable = objLinea.sIdOrdenCompra+""+objLinea.sIdOrdenPago;

                            var sVariable = objLinea.sClaveOperacion + objLinea.sConceptoCIE + objLinea.sConvenioCIE + objLinea.sAsuntoBeneficiario + objLinea.sAsuntoOrdenante +
                                objLinea.sDivisaOperacion + objLinea.sImporteOperacion + objLinea.sTitularAsuntoBeneficiario + objLinea.sTipoCuenta + objLinea.sNumeroBancoBeneficiario +
                                objLinea.sMotivoPago + objLinea.sReferenciaNumerica + objLinea.sDisponibilidad + objLinea.sReferenciaCIE;


                            //Se escribe linea en el txt
                            escritor.WriteLine(sVariable.ToString());
                        }
                    }

                    //cerrar las escritura del archivo
                    escritor.Close();
                    escritor.Dispose();
                    //se cambia bandera pagado a ordenes de compra 
                    sQuery2 = " update tOrdenCompra set banderaPagado = 1 " +
                              " where idOrdenCompra in (select idOrdenCompra from dbo.tGrupoPagoOrdenCompra where idGrupoPago = " + iIdGrupoPago + " )";


                    //Variable para ejecutar Query
                    sRespuesta = objConexion.ejecutarComando(sQuery2);


                    if (sRespuesta != "1")
                    {
                        objGrupoPago.iIdResultado = 0;
                        objGrupoPago.sMensaje = sRespuesta;
                    }

                    //asigna respuesta
                    objGrupoPago.iIdResultado = 1;
                    objGrupoPago.sMensaje = "Lay Out Bancomer Creado con éxito";
                    objGrupoPago.sRutaR = sRutaR;
                    //agrega objeto a la lista 
                    lstLayOut[0] = objGrupoPago;

                }
                else
                {
                    //asigna respuesta
                    objGrupoPago.iIdResultado = 0;
                    objGrupoPago.sMensaje = sRespuesta;
                    //agrega objeto a la lista 
                    lstLayOut[0] = objGrupoPago;
                }
            }

        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objGrupoPago.iIdResultado = 0;
            objGrupoPago.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lstLayOut[0] = objGrupoPago;
        }
        return lstLayOut;
    }
}