using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de OrdenPagoCompra
/// </summary>
public class OrdenPagoCompra
{
	public OrdenPagoCompra()
	{
		//
		// TODO: Agregar aquí la lógica del constructor
		//
	}

    //Se declaran las variables de la clase
    public int iIdOrdenPago { get; set; }
    public int iIdGrupoPago { get; set; }
    public int iIdOrdenCompra { get; set; }
    public string iBanderaPago { get; set; }
    public string idOrdenPago { get; set; }
    public string idOrdenCompra { get; set; }
   
    public int iCheck { get; set; }
    public string sOrdenPC { get; set; }
    public string sNombreOA { get; set; }
    public string sAutorizado { get; set; }

    public string sNomProveedor { get; set; }
    public string sRFCP { get; set; }
    public string sMonto { get; set; }
    public string sMontoOC { get; set; }
    public string sImpuesto { get; set; }

    public string sReferenciaNumerica { get; set; }

    public string sReferenciaAlfanumerica { get; set; }
    public string sDetallesAdicionalesI { get; set; }
    public string sDetallesAdicionalesII { get; set; }

    public string sDescripcion { get; set; }
    public string sFechaSolicitud { get; set; }
    public string sFechaVencimiento { get; set; }

    public string sNomEstatus { get; set; }
    public string sPagado { get; set; }
    public string sCveGrupoPago { get; set; }
    public string sNomUsuario { get; set; }
    public string sFechaCreacion { get; set; }
    public string iVencido { get; set; }
    public string sArrOC { set; get; }
    public bool bSelecTodas { set; get; }
    public int iIdComitente { set; get; }
    public int iIdEstatus { set; get; }
    public string sFechaInicio { set; get; }
    public string sFechaFin { set; get; }
    public int iTipoFechas { set; get; }
    public string sIdOrdenesCompra { set; get; }
    public int iIdResOC { set; get; }
    public bool bCheckOC { set; get; }

    //Se declaran atributos generales
    public int iResultado { get; set; }
    public string sMensaje { get; set; }
    public string sContenido { get; set; }
    public int iIdUsuario { get; set; }



    /// <summary>
    /// Método para consultar las Ordenes de Compra Minimizada
    /// </summary>
    /// <param name="objOrdenPagoCompra"></param>
    public List<OrdenPagoCompra> fn_ConsultaOrdenCompraMinimizada(OrdenPagoCompra objOrdenPagoCompra)
    {
        //inicia lista
        List<OrdenPagoCompra> lOrdenPagoCompra = new List<OrdenPagoCompra>();
        //agrega un objeto null en la primer posición 
        lOrdenPagoCompra.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //arreglo de columnas a consultar
            string[] aColumnas = new string[] { "sOrdenPC", "sNombreOA", "sNomProveedor", "sMonto", "sDescripcion", "sFechaSolicitud", "sFechaVencimiento", "sNomEstatus", "sPagado", "iVencido", "idOrdenCompra" };
            //variable squery
            string sQuery = " select '          ' + cveOrdenCompra  as sOrdenPC , " +
							 " (SELECT STUFF ((SELECT  '| ' + nombreOficina + ' ' + convert(varchar(10),porcentaje) + '% ' " + 
							 " FROM  tOrdenCompra as tOCOM " +
							 " inner join  dbo.tOficinaOCompra as tOAC   on tOAC.idOrdenCompra  = tOCOM.idOrdenCompra " +
							 " inner join  dbo.tOficina     as tOf   on tOf.idOficina      = tOAC.idOficina " +
							 " where tOCOM.idOrdenCompra = tOC.idOrdenCompra AND tOCOM.idOrdenPago = tOPA.idOrdenPago " +
							 " FOR xml path('')), 1, 1, ''))      " +
							 "  as sNombreOA," +
                             " nomProveedor as sNomProveedor, '$ ' + CONVERT(varchar, CAST(monto as money), 1) as sMonto ,  " +
                             " descripcion as sDescripcion, CONVERT(VARCHAR(10),fechaSolicitud,103) as sFechaSolicitud , CONVERT(VARCHAR(10),fechaVencimiento,103) as sFechaVencimiento , case when nomEstatus ='Pendiente' then 'Nuevo' else nomEstatus end as sNomEstatus ,   " +
                             " CASE WHEN (tLOC.idEstatusOrdenCompra = 5 OR tLOC.idEstatusOrdenCompra = 4 )  " +
                             " THEN   " +
                             "    '<div class=\"text-center\"><input type=\"checkbox\" name=\"OCSelect\" data-idOC=\"' + CONVERT(VARCHAR(10),tOC.idOrdenCompra) + '\" data-idOP=\"' + CONVERT(VARCHAR(10), tOC.idOrdenPago) + '\" ></input></div>'     " + 
                             " ELSE  " +
                             " ''  " +
                             " END  as sPagado,  " +
                             " case when ( fechaVencimiento < GETDATE ( )) then '1' else '0' end as iVencido, tOC.idOrdenCompra as idOrdenCompra  " +
                             " from tOrdenCompra as tOC   " +
                             " inner join  dbo.tOrdenPago                 as tOPA  on tOPA.idOrdenPago                 = tOC.idOrdenPago  " +
                             " inner join  dbo.tLogOrdenCompra            as tLOC  on tLOC.idOrdenCompra               = tOC.idOrdenCompra  " +
                             " inner join  dbo.cEstatusOrdenCompra        as cEOC  on cEOC.idEstatusOrdenCompra        = tLOC.idEstatusOrdenCompra   " +
                             " inner join  dbo.tUsuarios                  as tU    on tU.idUsuario                     = tOC.idUsuario     " +
                             " inner join  dbo.tProveedor                 as tP    on tP.idProveedor				    = tOC.idProveedor " +
                             " where tLOC.idEstatusOrdenCompra!=1 and idEstatusOrdenPago = 2 and tOC.idOrdenPago = " + objOrdenPagoCompra.iIdOrdenPago + " order by sFechaVencimiento asc"; 
            //llena lista
            string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<OrdenPagoCompra>(sQuery, aColumnas, lOrdenPagoCompra);
            //valida si la consulta se realiza correctamente
            if (sRespuesta == "1")
            {
                //asigna respuesta
                objOrdenPagoCompra.iResultado = 1;
                objOrdenPagoCompra.sMensaje = "Consultado correctamente";
                //agrega objeto a la lista 
                lOrdenPagoCompra[0] = objOrdenPagoCompra;
            }
            else
            {
                //asigna respuesta
                objOrdenPagoCompra.iResultado = 0;
                objOrdenPagoCompra.sMensaje = sRespuesta;
                //agrega objeto a la lista 
                lOrdenPagoCompra[0] = objOrdenPagoCompra;
            }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objOrdenPagoCompra.iResultado = 0;
            objOrdenPagoCompra.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lOrdenPagoCompra[0] = objOrdenPagoCompra;
        }
        return lOrdenPagoCompra;
    }



    /// <summary>
    /// Método para consultar las Ordenes de Compra
    /// </summary>
    /// <param name="objOrdenPagoCompra"></param>
    public List<OrdenPagoCompra> fn_ConsultaOrdenesCompra(OrdenPagoCompra objOrdenPagoCompra)
    {
        //inicia lista
        List<OrdenPagoCompra> lOrdenPagoCompra = new List<OrdenPagoCompra>();
        //agrega un objeto null en la primer posición 
        lOrdenPagoCompra.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //arreglo de columnas a consultar
            string[] aColumnas = new string[] { "sOrdenPC", "sNombreOA", "sAutorizado", "sNomProveedor", "sRFCP", "sMonto", "sImpuesto", "sReferenciaNumerica", "sReferenciaAlfanumerica", "sDetallesAdicionalesI", "sDetallesAdicionalesII", "sDescripcion", "sFechaSolicitud", "sFechaVencimiento", "sNomEstatus", "sPagado", "iVencido" };
            //variable squery
            string sQuery =   " select '          ' + cveOrdenCompra  as sOrdenPC ,  " +
                              " (SELECT STUFF ((SELECT  '| ' + nombreOficina + ' ' + convert(varchar(10),porcentaje) + '% ' " +
                              " FROM  tOrdenCompra as tOCOM " +
                              " inner join  dbo.tOficinaOCompra as tOAC   on tOAC.idOrdenCompra  = tOCOM.idOrdenCompra " +
                              " inner join  dbo.tOficina     as tOf   on tOf.idOficina      = tOAC.idOficina " +
                              " where tOCOM.idOrdenCompra = tOC.idOrdenCompra AND tOCOM.idOrdenPago = tOPA.idOrdenPago " +
                              " FOR xml path('')), 1, 1, ''))     " +
                              " as sNombreOA,  " +
                              " nomUsuario + ' '+ apPaterno + ' ' + apMaterno as sAutorizado,  " +
                              " nomProveedor as sNomProveedor, tP.rfc AS sRFCP, '$ ' + CONVERT(varchar, CAST(monto as money), 1) as sMonto , case when impuesto = convert(varchar(max),0) then '' else '$ ' +  convert(varchar(max), impuesto) end as sImpuesto ,  " +
                              " CASE WHEN ( (select  referenciaNumerica  from tOrdenCompraReferenciaCB tOCRCB inner join tOrdenCompra TOC1 on TOC1.idOrdenCompra = tOCRCB.idOrdenCompra " +
							  " 	where TOC1.idOrdenCompra = tOC.idOrdenCompra and referenciaNumerica is not null ) !='') " +
							  "		THEN (select  referenciaNumerica  from tOrdenCompraReferenciaCB tOCRCB inner join tOrdenCompra TOC1 on TOC1.idOrdenCompra = tOCRCB.idOrdenCompra " +
							  "  	where TOC1.idOrdenCompra = tOC.idOrdenCompra and referenciaNumerica is not null  ) " +
							  "	    ELSE ' ' END as sReferenciaNumerica, " +
                              "     CASE WHEN ( (select  referenciaAlfanumerica  from tOrdenCompraReferenciaCB tOCRCB inner join tOrdenCompra TOC1 on TOC1.idOrdenCompra = tOCRCB.idOrdenCompra " +
							  "	    where TOC1.idOrdenCompra = tOC.idOrdenCompra and referenciaAlfanumerica is not null ) !='') " +
							  "	    THEN (select  referenciaAlfanumerica  from tOrdenCompraReferenciaCB tOCRCB inner join tOrdenCompra TOC1 on TOC1.idOrdenCompra = tOCRCB.idOrdenCompra " +
							  "	    where TOC1.idOrdenCompra = tOC.idOrdenCompra and referenciaAlfanumerica is not null   ) " +
							  "     ELSE ' ' END as sReferenciaAlfanumerica, " +
                              "     detallesAdicionalesI as sDetallesAdicionalesI, detallesAdicionalesII as sDetallesAdicionalesII, descripcion as sDescripcion, CONVERT(VARCHAR(10),fechaSolicitud,103) as sFechaSolicitud , CONVERT(VARCHAR(10),fechaVencimiento,103) as sFechaVencimiento , case when nomEstatus ='Pendiente' then 'Nuevo' else nomEstatus end as sNomEstatus ,   " +
                              " CASE WHEN (tLOC.idEstatusOrdenCompra = 5 OR tLOC.idEstatusOrdenCompra = 4 )  " +
                              " THEN   " +
                              "     '<div class=\"text-center\"><input type=\"checkbox\" name=\"OCSelect\" data-idOC=\"' + CONVERT(VARCHAR(10),tOC.idOrdenCompra) + '\" data-idOP=\"' + CONVERT(VARCHAR(10),tOC.idOrdenPago) + '\"></input></div>'     " +
                              "  ELSE  " +
                              "  ''  " +
                              "  END  as sPagado,   " +
                              "  case when ( fechaVencimiento < GETDATE ( )) then '1' else '0' end as iVencido " +
                              " from tOrdenCompra as tOC   " +
                              "  inner join  dbo.tOrdenPago                 as tOPA  on tOPA.idOrdenPago                 = tOC.idOrdenPago  " +
                              "  inner join  dbo.tLogOrdenCompra            as tLOC  on tLOC.idOrdenCompra               = tOC.idOrdenCompra  " +
                              "  inner join  dbo.cEstatusOrdenCompra        as cEOC  on cEOC.idEstatusOrdenCompra        = tLOC.idEstatusOrdenCompra   " +
                              "  inner join  dbo.tUsuarios                  as tU    on tU.idUsuario                     = tOC.idUsuario   " +
                              "  inner join  dbo.tProveedor                 as tP    on tP.idProveedor				    = tOC.idProveedor " +
                              " where tLOC.idEstatusOrdenCompra!=1 and idEstatusOrdenPago = 2 and tOC.idOrdenPago = " + objOrdenPagoCompra.iIdOrdenPago + " order by sFechaVencimiento asc"; 
            //llena lista
            string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<OrdenPagoCompra>(sQuery, aColumnas, lOrdenPagoCompra);
            //valida si la consulta se realiza correctamente
            if (sRespuesta == "1")
            {
                //asigna respuesta
                objOrdenPagoCompra.iResultado = 1;
                objOrdenPagoCompra.sMensaje = "Consultado correctamente";
                //agrega objeto a la lista 
                lOrdenPagoCompra[0] = objOrdenPagoCompra;
            }
            else
            {
                //asigna respuesta
                objOrdenPagoCompra.iResultado = 0;
                objOrdenPagoCompra.sMensaje = sRespuesta;
                //agrega objeto a la lista 
                lOrdenPagoCompra[0] = objOrdenPagoCompra;
            }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objOrdenPagoCompra.iResultado = 0;
            objOrdenPagoCompra.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lOrdenPagoCompra[0] = objOrdenPagoCompra;
        }
        return lOrdenPagoCompra;
    }



    /// <summary>
    /// Método para cambiar banderaPagado
    /// </summary>
    /// <param name="objOrdenPago"></param>
    public void fn_banderaPagado(OrdenPagoCompra objOrdenPago)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

         try
        {
            //Variable sQuery
            string sQuery = "";
            //Variable sBanderaPago
            string sBanderaPago = objOrdenPago.iBanderaPago;
            //Variable para ejecutar Query
            string msg ="";

            if (objOrdenPago.iCheck == 1)
            { //Selección Orden Pago -completo

                if (sBanderaPago != "1")
                { //Seleción

                    //sQuery para cambiar banderaPago
                    sQuery += " update tOrdenCompra set  banderaPagado = 1 " +
                            " where idOrdenPago = " + objOrdenPago.idOrdenPago +
                            " and  idOrdenCompra in (select  tOC.idOrdenCompra from tLogOrdenCompra as tLOC " +
                            " inner join tOrdenCompra as tOC on tLOC.idOrdenCompra = tOC.idOrdenCompra " +
                            " where idEstatusOrdenCompra = 5 or idEstatusOrdenCompra = 4) ";



                        msg += objConexion.ejecutarComando(sQuery);
                        if (msg == "1")
                        {
                            //Se retorna el mensaje de éxito
                            objOrdenPago.iResultado = 1;
                            objOrdenPago.sMensaje = "Bandera Actualizada con éxito";
                        }
                        else {
                            objOrdenPago.iResultado = 0;
                            objOrdenPago.sMensaje = msg;
                        }
                }
                else
                {  //deselección
                    //sQuery para cambiar banderaPago
                    sQuery += " update tOrdenCompra set  banderaPagado = 0 " +
                              " where idOrdenPago = " + objOrdenPago.idOrdenPago +
                              " and  idOrdenCompra in (select  tOC.idOrdenCompra from tLogOrdenCompra as tLOC " +
                              " inner join tOrdenCompra as tOC on tLOC.idOrdenCompra = tOC.idOrdenCompra " +
                              " where idEstatusOrdenCompra = 5 or idEstatusOrdenCompra = 4) ";
                             


                        msg += objConexion.ejecutarComando(sQuery);
                        if (msg == "1")
                        {
                            //Se retorna el mensaje de éxito
                            objOrdenPago.iResultado = 1;
                            objOrdenPago.sMensaje = "Bandera Actualizada con éxito";
                        }
                        else {
                            objOrdenPago.iResultado = 0;
                            objOrdenPago.sMensaje = msg;
                        }

                }

            }
            else
            { //Selección de Orden de Compra -individual
                if (sBanderaPago != "1")
                { //Seleción

                    //sQuery para cambiar banderaPago
                    sQuery += " update tOrdenCompra set  banderaPagado = 1 " +
                             " where idOrdenCompra = " + objOrdenPago.idOrdenCompra ;

                        msg += objConexion.ejecutarComando(sQuery);
                        if (msg == "1")
                        {
                            //Se retorna el mensaje de éxito
                            objOrdenPago.iResultado = 1;
                            objOrdenPago.sMensaje = "Bandera Actualizada con éxito";
                        }
                        else {
                            objOrdenPago.iResultado = 0;
                            objOrdenPago.sMensaje = msg;
                        }
                }
                else
                { //Deselección
                    //sQuery para cambiar banderaPago
                    sQuery += " update tOrdenCompra set  banderaPagado = 0 " +
                              " where idOrdenCompra = " + objOrdenPago.idOrdenCompra;

                        msg += objConexion.ejecutarComando(sQuery);
                        if (msg == "1")
                        {
                            //Se retorna el mensaje de éxito
                            objOrdenPago.iResultado = 1;
                            objOrdenPago.sMensaje = "Bandera Actualizada con éxito";
                        }
                        else {
                            objOrdenPago.iResultado = 0;
                            objOrdenPago.sMensaje = msg;
                        }
                }

            }
  
        }
         catch (Exception ex)
         {
             //Se guarda el mensaje de error
             objOrdenPago.iResultado = 0;
             objOrdenPago.sMensaje = ex.Message;
         }
    }


    /// <summary>
    /// Método para crear Grupo Pago layout
    /// </summary>
    /// <param name="objOrdenPago"></param>
    public void fn_crear_grupo_pago_layout(OrdenPagoCompra objOrdenPago)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_CrearGrupoPagoLayOut", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdUsuario", SqlDbType.Int, objOrdenPago.iIdUsuario.ToString());
                objConexion.agregarParametroSP("@sOrdenCompra", SqlDbType.VarChar, objOrdenPago.idOrdenCompra);
                

                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objOrdenPago.iResultado = 1;
                    objOrdenPago.sMensaje = "Grupo creado con éxito.";
                    objOrdenPago.iIdGrupoPago = int.Parse(sResOut[1]);
                }
                else
                {
                    //Se retorna el mensaje de error
                    objOrdenPago.iResultado = 0;
                    objOrdenPago.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objOrdenPago.iResultado = 0;
                objOrdenPago.sMensaje = ex.Message;
            }
        }
    }


        
    /// <summary>
    ///  Método para consultar OC Y SUMAR 
    /// </summary>
    /// <param name="objOrdenPagoCompra"></param>
    public List<OrdenPagoCompra> fn_CosultarCveOCSumaMonto(OrdenPagoCompra objOrdenPagoCompra)
    {
        //inicia lista
        List<OrdenPagoCompra> lOrdenCompra = new List<OrdenPagoCompra>();
        //agrega un objeto null en la primer posición 
        lOrdenCompra.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //arreglo de columnas a consultar
            string[] aColumnas = new string[] { "sOrdenPC", "sMontoOC", "sMonto" };
            
            //Se valida cual sQuery se ejecuta
                //Variable sQuery
            string sQuery = "";
            if (iIdOrdenCompra != 0)
            {
                //variable sQuery
                sQuery += " select tOC.idOrdenCompra AS sOrdenPC, monto as sMontoOC, monto as sMonto " +
                             " from  tOrdenCompra tOC " +
                             " inner join tLogOrdenCompra tLOC on tOC.idOrdenCompra = tLOC.idOrdenCompra  " +
                             " where (tLOC.idEstatusOrdenCompra=5 or idEstatusOrdenCompra =4) and tOC.idOrdenCompra = " + objOrdenPagoCompra.iIdOrdenCompra;
            }
            else
            {

                //variable sQuery
                sQuery += " select tOC.idOrdenCompra AS sOrdenPC, monto  as sMontoOC, " +
                                " (select sum(monto)  as monto from  tOrdenCompra tOC inner join tLogOrdenCompra tLOC " +
                                " on tOC.idOrdenCompra = tLOC.idOrdenCompra where (tLOC.idEstatusOrdenCompra=5 or  " +
                                " idEstatusOrdenCompra =4) and idOrdenPago = " + objOrdenPagoCompra.iIdOrdenPago + ") as sMonto  " +
                                " from  tOrdenCompra tOC " +
                                " inner join tLogOrdenCompra tLOC on tOC.idOrdenCompra = tLOC.idOrdenCompra " +
                                " where (tLOC.idEstatusOrdenCompra=5 or idEstatusOrdenCompra =4) and idOrdenPago = " + objOrdenPagoCompra.iIdOrdenPago;
            }
            //llena lista
            string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<OrdenPagoCompra>(sQuery, aColumnas, lOrdenCompra);

            // Manda llamar función para ver si todas las OC se seleccionaron
            //fn_SeleccionarOrdenesCompra(objOrdenPagoCompra);

            //valida si la consulta se realiza correctamente
            if (sRespuesta == "1")
            {
                //asigna respuesta
                objOrdenPagoCompra.iResultado = 1;
                objOrdenPagoCompra.sMensaje = "Consultado correctamente";
                //agrega objeto a la lista 
                lOrdenCompra[0] = objOrdenPagoCompra;
            }
            else
            {
                //asigna respuesta
                objOrdenPagoCompra.iResultado = 0;
                objOrdenPagoCompra.sMensaje = sRespuesta;
                //agrega objeto a la lista 
                lOrdenCompra[0] = objOrdenPagoCompra;
            }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objOrdenPagoCompra.iResultado = 0;
            objOrdenPagoCompra.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lOrdenCompra[0] = objOrdenPagoCompra;
        }
        return lOrdenCompra;
    }

    /// <summary>
    /// Método para seleccionar órdenes de compra
    /// </summary>
    /// <param name="objOrdenPagoCompra"></param>
    public void fn_SeleccionarOrdenesCompra(OrdenPagoCompra objOrdenPagoCompra)
    {
        // Instancia clase conexión
        Conexion objConexion = new Conexion();

        // Declaración de variables
        string sQuery = "", sQuery2 = "";
        string[] sResQuery = { }, sResQuery2 = { }, sArrIdGP = { };

        // Checa si el check de grupo se seleccionó o no
        if (objOrdenPagoCompra.bCheckOC)
        {
            if (objOrdenPagoCompra.sIdOrdenesCompra != "")
            { // Checa si hay check´s de grupo seleccionados
                // Query para ver el número de id´s que están seleccionados
                sQuery = "Select COUNT(idOrdenCompra) From dbo.v_ListaOrdenesPC where idComitente = " + objOrdenPagoCompra.iIdComitente + " and idOrdenCompra in (" + objOrdenPagoCompra.sIdOrdenesCompra + ")";
                sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                // Query para checar el número de checks disponibles
                sQuery2 = "select COUNT(idOrdenCompra) from dbo.v_ListaOrdenesPC where idComitente = " + objOrdenPagoCompra.iIdComitente + " and idEstatus != 2 and idEstatus != 3";
                sResQuery2 = objConexion.ejecutarConsultaRegistroSimple(sQuery2);

                // Condición para ver si individualmente se seleccionaron todos.
                if (sResQuery[1] == sResQuery2[1])
                {
                    objOrdenPagoCompra.iIdResOC = 2;
                }
                else
                {
                    objOrdenPagoCompra.iIdResOC = 3;
                }
            }
            else
            {
                objOrdenPagoCompra.sIdOrdenesCompra += objOrdenPagoCompra.iIdOrdenCompra.ToString();
            }
        }
        else
        {
            // Quita la opción de "Seleccionar Todos"
            objOrdenPagoCompra.iIdResOC = 3;
        }
        // Coloca (|) en lugar de (,)
        objOrdenPagoCompra.sIdOrdenesCompra = objOrdenPagoCompra.sIdOrdenesCompra.Replace(',', '|');
    }

    /// <summary>
    /// Método para seleccionar todas las órdenes de compra
    /// </summary>
    /// <param name="objOPagoCompra"></param>
    public void fn_SeleccionarTodasOC(OrdenPagoCompra objOPagoCompra)
    {
        // Instancia clase conexión
        Conexion objConexion = new Conexion();

        // Declaración de variables
        string sQuery = "", sQuery2 = "";
        string[] sResQuery = { };
        List<string> lstIdOrdenesCompra = new List<string>();
        bool bFirst = true;
        int iNumId = 0, iContId = 0;

        try
        {
            // Validación si "Seleccionar Todos" esta activado
            if (bSelecTodas)
            {
                // Validación para sacar el total de las OC
                if (iIdComitente != 0 && sFechaInicio != "" && iIdEstatus != 0)
                { // Cuando existen filtros en los tres
                    if (iIdEstatus == 4 || iIdEstatus == 5)
                    {
                        if (iTipoFechas == 1)
                        { // Fecha solicitd
                            // Recupera el monto total de las órdenes de compra
                            sQuery = "select CASE WHEN CONVERT(varchar, CAST(SUM(CAST(monto AS MONEY)) as money), 1) is not null then" +
                                " CONVERT(varchar, CAST(SUM(CAST(monto AS MONEY)) as money), 1) else '0' end as monto " +
                                " from v_ListaOrdenesPC where idComitente = " + iIdComitente + " and idEstatus = " + iIdEstatus + " and (fechaSolicitud between '" + sFechaInicio + "' and '" + sFechaFin + "')";

                            // Recupera las id de los montos que se recuperaron
                            sQuery2 = "select (Select idOrdenCompra from tOrdenCompra " +
                                        " where cveOrdenCompra in (SUBSTRING(ordenPC, 52,30))) idOrdenCompra " +
                                        " from v_ListaOrdenesPC where idComitente = " + iIdComitente + " and idEstatus = " + iIdEstatus + " and (fechaSolicitud between '" + sFechaInicio + "' and '" + sFechaFin + "')";
                        }
                        else
                        { // Fecha Vencimiento
                            // Recupera el monto total de las órdenes de compra
                            sQuery = "select CASE WHEN CONVERT(varchar, CAST(SUM(CAST(monto AS MONEY)) as money), 1) is not null then" +
                                " CONVERT(varchar, CAST(SUM(CAST(monto AS MONEY)) as money), 1) else '0' end as monto " +
                                " from v_ListaOrdenesPC where idComitente = " + iIdComitente + " and idEstatus = " + iIdEstatus + " and (fechaVencimiento LIKE '%" + sFechaInicio + "%' OR fechaVencimiento LIKE '%" + sFechaFin + "%')";

                            // Recupera las id de los montos 
                            sQuery2 = "select (Select idOrdenCompra from tOrdenCompra " +
                                        " where cveOrdenCompra in (SUBSTRING(ordenPC, 52,30))) idOrdenCompra " +
                                        " from v_ListaOrdenesPC where idComitente = " + iIdComitente + " and idEstatus = " + iIdEstatus + " and (fechaVencimiento LIKE '%" + sFechaInicio + "%' OR fechaVencimiento LIKE '%" + sFechaFin + "%')";
                        }
                        sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                        lstIdOrdenesCompra = objConexion.ejecutarConsultaRegistroMultiples(sQuery2);

                        // Coloca la cantidad de ids que tiene lista
                        iNumId = (lstIdOrdenesCompra.Count - 1);

                        // Recorre listado de las id de orden de compra
                        foreach (var sId in lstIdOrdenesCompra)
                        {
                            // Condición para ignorar el primer registro de lista
                            if (!bFirst)
                            {
                                if (iNumId != iContId)
                                    sIdOrdenesCompra += sId + "|";
                                else
                                    sIdOrdenesCompra += sId;
                            }
                            else
                            {
                                bFirst = false;
                            }
                            iContId++;
                        }
                        if (sResQuery[1] != "0")
                        {
                            iResultado = 1;
                            sMensaje = sResQuery[1];
                        }
                        else
                        {
                            iResultado = 2;
                            sMensaje = "Favor de filtrar órdenes de compra con estatus Nuevo o Rechazo";
                        }
                    }
                    else
                    {
                        iResultado = 2;
                        sMensaje = "Favor de filtrar órdenes de compra con estatus Nuevo o Rechazo";
                    }
                }
                else if (iIdComitente != 0 && iIdEstatus != 0)
                { // Cuando solo Estatus y Comitente tiene filtro
                    if (iIdEstatus == 4 || iIdEstatus == 5)
                    {
                        // Recupera el monto total de las órdenes de compra
                        sQuery = "select CASE WHEN CONVERT(varchar, CAST(SUM(CAST(monto AS MONEY)) as money), 1) is not null then" +
                                " CONVERT(varchar, CAST(SUM(CAST(monto AS MONEY)) as money), 1) else '0' end as monto " +
                                " from v_ListaOrdenesPC where idComitente = " + iIdComitente + " and idEstatus = " + iIdEstatus;
                        sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                        // Recupera las id de los montos que se recuperaron
                        sQuery2 = "select (Select idOrdenCompra from tOrdenCompra " +
                                    " where cveOrdenCompra in (SUBSTRING(ordenPC, 52,30))) idOrdenCompra " +
                                    " from v_ListaOrdenesPC where idComitente = " + iIdComitente + " and idEstatus = " + iIdEstatus;
                        lstIdOrdenesCompra = objConexion.ejecutarConsultaRegistroMultiples(sQuery2);

                        // Coloca la cantidad de ids que tiene lista
                        iNumId = (lstIdOrdenesCompra.Count - 1);

                        // Recorre listado de las id de orden de compra
                        foreach (var sId in lstIdOrdenesCompra)
                        {
                            // Condición para ignorar el primer registro de lista
                            if (!bFirst)
                            {
                                if (iNumId != iContId)
                                    sIdOrdenesCompra += sId + "|";
                                else
                                    sIdOrdenesCompra += sId;
                            }
                            else
                            {
                                bFirst = false;
                            }
                            iContId++;
                        }

                        iResultado = 1;
                        sMensaje = sResQuery[1];
                    }
                    else
                    {
                        iResultado = 2;
                        sMensaje = "Favor de filtrar órdenes de compra con estatus Nuevo o Rechazo";
                    }
                }
                else if (iIdComitente != 0 && sFechaInicio != "")
                { // Cuando solo Comitente y Fechas tienen filtros
                    if (iTipoFechas == 1)
                    { // Fecha solicitd
                        // Recupera el monto total de las órdenes de compra
                        sQuery = "select CASE WHEN CONVERT(varchar, CAST(SUM(CAST(monto AS MONEY)) as money), 1) is not null then" +
                            " CONVERT(varchar, CAST(SUM(CAST(monto AS MONEY)) as money), 1) else '0' end as monto " +
                            " from v_ListaOrdenesPC where idComitente = " + iIdComitente + " and (fechaSolicitud between '" + sFechaInicio + "' and '" + sFechaFin + "') " +
                            " and (idEstatus = 4 or idEstatus = 5)";

                        // Recupera las id de los montos que se recuperaron
                        sQuery2 = "select (Select idOrdenCompra from tOrdenCompra " +
                                    " where cveOrdenCompra in (SUBSTRING(ordenPC, 52,30))) idOrdenCompra " +
                                    " from v_ListaOrdenesPC where idComitente = " + iIdComitente + " and (fechaSolicitud between '" + sFechaInicio + "' and '" + sFechaFin + "')" +
                                    " and (idEstatus = 4 or idEstatus = 5)";
                    }
                    else
                    { // Fecha Vencimiento
                        // Recupera el monto total de las órdenes de compra
                        sQuery = "select CASE WHEN CONVERT(varchar, CAST(SUM(CAST(monto AS MONEY)) as money), 1) is not null then" +
                            " CONVERT(varchar, CAST(SUM(CAST(monto AS MONEY)) as money), 1) else '0' end as monto " +
                            " from v_ListaOrdenesPC where idComitente = " + iIdComitente + " and (fechaVencimiento LIKE '%" + sFechaInicio + "%' OR fechaVencimiento LIKE '%" + sFechaFin + "%')" +
                            " and (idEstatus = 4 or idEstatus = 5)";

                        // Recupera las id de los montos que se recuperaron
                        sQuery2 = "select (Select idOrdenCompra from tOrdenCompra " +
                                    " where cveOrdenCompra in (SUBSTRING(ordenPC, 52,30))) idOrdenCompra " +
                                    " from v_ListaOrdenesPC where idComitente = " + iIdComitente + " and (fechaVencimiento LIKE '%" + sFechaInicio + "%' OR fechaVencimiento LIKE '%" + sFechaFin + "%')" +
                            " and (idEstatus = 4 or idEstatus = 5)";
                    }
                    sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                    lstIdOrdenesCompra = objConexion.ejecutarConsultaRegistroMultiples(sQuery2);

                    // Coloca la cantidad de ids que tiene lista
                    iNumId = (lstIdOrdenesCompra.Count - 1);

                    // Recorre listado de las id de orden de compra
                    foreach (var sId in lstIdOrdenesCompra)
                    {
                        // Condición para ignorar el primer registro de lista
                        if (!bFirst)
                        {
                            if (iNumId != iContId)
                                sIdOrdenesCompra += sId + "|";
                            else
                                sIdOrdenesCompra += sId;
                        }
                        else
                        {
                            bFirst = false;
                        }
                        iContId++;
                    }

                    if (sResQuery[1] != "0")
                    {
                        iResultado = 1;
                        sMensaje = sResQuery[1];
                    }
                    else
                    {
                        iResultado = 2;
                        sMensaje = "Favor de filtrar órdenes de compra con estatus Nuevo o Rechazo";
                    }
                }
                else if (iIdComitente != 0)
                { // Cuando solo comitente tiene filtro
                    // Recupera el monto total de las órdenes de compra
                    sQuery = "select CASE WHEN CONVERT(varchar, CAST(SUM(CAST(monto AS MONEY)) as money), 1) is not null then" +
                            " CONVERT(varchar, CAST(SUM(CAST(monto AS MONEY)) as money), 1) else '0' end as monto " +
                            " from v_ListaOrdenesPC where idComitente = " + iIdComitente + " and (idEstatus = 4 or idEstatus = 5)";
                    sResQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery);

                    // Recupera las id de los montos que se recuperaron
                    sQuery2 = "select (Select idOrdenCompra from tOrdenCompra " +
                                " where cveOrdenCompra in (SUBSTRING(ordenPC, 52,30))) idOrdenCompra " +
                                " from v_ListaOrdenesPC where idComitente = " + iIdComitente + " and (idEstatus = 4 or idEstatus = 5)";
                    lstIdOrdenesCompra = objConexion.ejecutarConsultaRegistroMultiples(sQuery2);

                    // Coloca la cantidad de ids que tiene lista
                    iNumId = (lstIdOrdenesCompra.Count - 1);

                    // Recorre listado de las id de orden de compra
                    foreach (var sId in lstIdOrdenesCompra)
                    {
                        // Condición para ignorar el primer registro de lista
                        if (!bFirst)
                        {
                            if (iNumId != iContId)
                                sIdOrdenesCompra += sId + "|";
                            else
                                sIdOrdenesCompra += sId;
                        }
                        else
                        {
                            bFirst = false;
                        }
                        iContId++;
                    }

                    iResultado = 1;
                    sMensaje = sResQuery[1];
                }
            }
        }
        catch (Exception ex)
        {
            iResultado = 0;
            sMensaje = "Ocurrio un error inesperado: " + ex.Message;
        }
    }

}