using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de OrdenCompra
/// </summary>
public class OrdenCompra
{
    // Variables del Objeto
    public string sCveOrdenCompra { set; get; }
    public string sIdOrdenPago { set; get; }
    public string sIdTipoOrdenPago { set; get; }
    public string sIdUsuario { set; get; }
    public int iIdProveedorCuentasBancarias { set; get; }
    public string sIdReferenciaCuentaBancaria { set; get; }
    public string sIdMoneda { set; get; }

    // Variables del Objeto para orden de pago
    public string sRefNumerica { set; get; }
    public string sRefAlfanumerica { set; get; }

    // Variables de Respuesta
    public int iResultado { set; get; }
    public string sMensaje { set; get; }

    // Variables para obtener las ordenes de compra en el listado.
    public int iIdOrdenPago { get; set; }
    public int iIdOrdenCompra { get; set; }
    public string idOrdenPago { get; set; }
    public string idOrdenCompra { get; set; }

    public int iCheck { get; set; }
    public string sOrdenPC { get; set; }
    public string sNombreOA { get; set; }
    public string sAutorizado { get; set; }

    public string sNomProveedor { get; set; }
    public string sRFCP { get; set; }
    public string sMonto { get; set; }
    public string sImpuesto { get; set; }

    public string sReferenciaNumerica { get; set; }

    public string sReferenciaAlfanumerica { get; set; }
    public string sDetallesAdicionalesI { get; set; }
    public string sDetallesAdicionalesII { get; set; }

    public string sDescripcion { get; set; }
    public string sFechaSolicitud { get; set; }
    public string sFechaVencimiento { get; set; }

    public string sNomEstatus { get; set; }
    public string sAutorCarga { get; set; }
    public string sCveGrupoPago { get; set; }
    public string sNomUsuario { get; set; }
    public string sFechaCreacion { get; set; }
    public string iVencido { get; set; }

    # region LISTADO DE ORDENES DE PAGO EN MODULO (ORDEN PAGO).
    /// <summary>
    /// Método para consultar las Ordenes de Compra
    /// </summary>
    /// <param name="objOrdenCompra"></param>
    public List<OrdenCompra> fn_ConsultaOrdenesCompraMaximizada(OrdenCompra objOrdenCompra)
    {
        //inicia lista
        List<OrdenCompra> lOrdenCompra = new List<OrdenCompra>();
        //agrega un objeto null en la primer posición 
        lOrdenCompra.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //arreglo de columnas a consultar
            string[] aColumnas = new string[] { "sOrdenPC", "sNombreOA", "sAutorizado", "sNomProveedor", "sRFCP", "sMonto", "sImpuesto", "sReferenciaNumerica", "sReferenciaAlfanumerica", "sDetallesAdicionalesI", "sDetallesAdicionalesII", "sDescripcion", "sFechaSolicitud", "sFechaVencimiento", "sNomEstatus", "sAutorCarga", "iVencido" };
            //variable squery
            string sQuery = " select '          ' + cveOrdenCompra  as sOrdenPC ,   " +
                            " (SELECT STUFF ((SELECT  '| ' + nombreOficina + ' ' +  convert(varchar(10),porcentaje) + '% '  " +
                            " FROM  tOrdenCompra as tOCOM  inner join  dbo.tOficinaOCompra  as tOAC   " +
                            " on tOAC.idOrdenCompra  = tOCOM.idOrdenCompra  inner join  dbo.tOficina     as tOf   " +
                            " on tOf.idOficina      = tOAC.idOficina  " +
                            " where tOCOM.idOrdenCompra = tOC.idOrdenCompra AND  tOCOM.idOrdenPago = tOPA.idOrdenPago  " +
                            " FOR xml path('')), 1, 1, ''))      as sNombreOA,   " +
                            " nomUsuario + ' '+   apPaterno + ' ' + apMaterno as sAutorizado,   " +
                            " nomProveedor as sNomProveedor, " +
                            " tP.rfc AS sRFCP,   " +
                            " '$ '+CONVERT(VARCHAR,CONVERT(MONEY,monto),1) as sMonto , " +
                            " case when impuesto is null or impuesto = 0 then '' else '$ '+CONVERT(VARCHAR,CONVERT(MONEY,impuesto),1) end as sImpuesto ,    " +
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
                            " detallesAdicionalesI as sDetallesAdicionalesI, " +
                            " detallesAdicionalesII as sDetallesAdicionalesII,  " +
                            " descripcion as sDescripcion, CONVERT(VARCHAR(10)," +
                            " fechaSolicitud,103) as sFechaSolicitud ,  " +
                            " CONVERT(VARCHAR(10),fechaVencimiento,103) as sFechaVencimiento  , " +
                            " cEOC.nomEstatus as sNomEstatus, " +
                            " (select tu1.nomUsuario + ' ' + tu1.apPaterno from tUsuarios tu1 where tu1.idUsuario = " +
                            " (Select top 1 tlop.idUsuario from tLogOrdenPago tlop where tlop.idOrdenPago = tOPA.idOrdenPago order by tlop.idLogOrdenPago desc)) sAutorCarga,  " +
                            " case when ( fechaVencimiento < GETDATE ( )) then '1' else '0' end as iVencido " +
                            " from tOrdenCompra as tOC   inner join  dbo.tOrdenPago                 as tOPA  " +
                            " on tOPA.idOrdenPago = tOC.idOrdenPago    inner join  dbo.tLogOrdenCompra            as tLOC  " +
                            " on tLOC.idOrdenCompra  = tOC.idOrdenCompra   inner join  dbo.cEstatusOrdenCompra        as cEOC  " +
                            " on cEOC.idEstatusOrdenCompra = tLOC.idEstatusOrdenCompra   inner join  dbo.tUsuarios                  as tU    " +
                            " on tU.idUsuario   = tOC.idUsuario     inner join  dbo.tProveedor                 as tP    " +
                            " on tP.idProveedor	 = tOC.idProveedor      " +
                            " where tOC.idOrdenPago = " + objOrdenCompra.iIdOrdenPago + " order by year(fechaVencimiento) asc, month(fechaVencimiento), day(fechaVencimiento) ";
            //llena lista
            string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<OrdenCompra>(sQuery, aColumnas, lOrdenCompra);
            //valida si la consulta se realiza correctamente
            if (sRespuesta == "1")
            {
                //asigna respuesta
                objOrdenCompra.iResultado = 1;
                objOrdenCompra.sMensaje = "Consultado correctamente";
                //agrega objeto a la lista 
                lOrdenCompra[0] = objOrdenCompra;
            }
            else
            {
                //asigna respuesta
                objOrdenCompra.iResultado = 0;
                objOrdenCompra.sMensaje = sRespuesta;
                //agrega objeto a la lista 
                lOrdenCompra[0] = objOrdenCompra;
            }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objOrdenCompra.iResultado = 0;
            objOrdenCompra.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lOrdenCompra[0] = objOrdenCompra;
        }
        return lOrdenCompra;
    }

    /// <summary>
    /// Método para consultar las Ordenes de Compra Minimizada
    /// </summary>
    /// <param name="objOrdenCompra"></param>
    public List<OrdenCompra> fn_ConsultaOrdenesCompraMin(OrdenCompra objOrdenCompra)
    {
        //inicia lista
        List<OrdenCompra> lOrdenCompra = new List<OrdenCompra>();
        //agrega un objeto null en la primer posición 
        lOrdenCompra.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //arreglo de columnas a consultar
            string[] aColumnas = new string[] { "sOrdenPC", "sNombreOA", "sNomProveedor", "sMonto", "sDescripcion", "sFechaSolicitud", "sFechaVencimiento", "sNomEstatus", "sAutorCarga", "iVencido" };
            //variable squery
            string sQuery = " select '          ' + cveOrdenCompra  as sOrdenPC , " +
                     " (SELECT STUFF ((SELECT  '| ' + nombreOficina + ' ' + convert(varchar(10),porcentaje) + '% '  FROM  tOrdenCompra as tOCOM  " +
                     " inner join  dbo.tOficinaOCompra as tOAC   on tOAC.idOrdenCompra  = tOCOM.idOrdenCompra  inner join  dbo.tOficina     " +
                     " as tOf   on tOf.idOficina      = tOAC.idOficina  where tOCOM.idOrdenCompra = tOC.idOrdenCompra AND tOCOM.idOrdenPago = tOPA.idOrdenPago  " +
                     " FOR xml path('')), 1, 1, ''))        as sNombreOA, nomProveedor as sNomProveedor,  " +
                     " '$ '+CONVERT(VARCHAR,CONVERT(MONEY,monto),1) as sMonto ,   " +
                     " descripcion as sDescripcion, " +
                     " CONVERT(VARCHAR(10),fechaSolicitud,103) as sFechaSolicitud , " +
                     " CONVERT(VARCHAR(10),fechaVencimiento,103) as sFechaVencimiento ," +
                     " nomEstatus as sNomEstatus, (select tu1.nomUsuario + ' ' + tu1.apPaterno from tUsuarios tu1 where tu1.idUsuario = (Select top 1 tlop.idUsuario from tLogOrdenPago tlop where tlop.idOrdenPago = tOPA.idOrdenPago order by tlop.idLogOrdenPago desc)) sAutorCarga," +
                     " case when ( fechaVencimiento < GETDATE ( )) then '1' else '0' end as iVencido " +
                     " from tOrdenCompra as tOC inner join  dbo.tOrdenPago as tOPA on tOPA.idOrdenPago  = tOC.idOrdenPago   inner join  dbo.tLogOrdenCompra            as tLOC  " +
                     " on tLOC.idOrdenCompra = tOC.idOrdenCompra   inner join  dbo.cEstatusOrdenCompra        as cEOC " +
                     " on cEOC.idEstatusOrdenCompra        = tLOC.idEstatusOrdenCompra    inner join  dbo.tUsuarios  as tU" +
                     " on tU.idUsuario                     = tOC.idUsuario      inner join  dbo.tProveedor   as tP    " +
                     " on tP.idProveedor				    = tOC.idProveedor  " +
                     " where tOC.idOrdenPago = " + objOrdenCompra.iIdOrdenPago + " order by year(fechaVencimiento) asc, month(fechaVencimiento), day(fechaVencimiento) ";
            //llena lista
            string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<OrdenCompra>(sQuery, aColumnas, lOrdenCompra);
            //valida si la consulta se realiza correctamente
            if (sRespuesta == "1")
            {
                //asigna respuesta
                objOrdenCompra.iResultado = 1;
                objOrdenCompra.sMensaje = "Consultado correctamente";
                //agrega objeto a la lista 
                lOrdenCompra[0] = objOrdenCompra;
            }
            else
            {
                //asigna respuesta
                objOrdenCompra.iResultado = 0;
                objOrdenCompra.sMensaje = sRespuesta;
                //agrega objeto a la lista 
                lOrdenCompra[0] = objOrdenCompra;
            }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objOrdenCompra.iResultado = 0;
            objOrdenCompra.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lOrdenCompra[0] = objOrdenCompra;
        }
        return lOrdenCompra;
    }
    # endregion
	public OrdenCompra()
	{
		//
		// TODO: Agregar aquí la lógica del constructor
		//
	}
}