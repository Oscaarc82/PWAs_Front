using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de Respuesta
/// </summary>
public class Respuesta
{
    public Respuesta()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    public bool bError { get; set; }
    public string sMensaje { get; set; }

    /// <summary>
    /// Clase para las respuestas del ws de Cliente
    /// </summary>
    public class RespuestaCliente: Respuesta
    {
        //atributos
        public List<ClienteWs> lCliente { get; set; }
    }
    /// <summary>
    /// Clase para las respuestas del ws de Correo
    /// </summary>
    public class RespuestaFacturaCorreo : Respuesta
    {
        //atributos
        public List<FacturaCorreo> lFacturaCorreo { get; set; }
    }
    
    /// <summary>
    /// Clase para las respuestas del ws de correo para complementos
    /// </summary>
    
    public class RespuestaComplementoPagoCorreo : Respuesta
    {
        //atributos
        public List<ComplementoPagoCorreo> lstComplementoPagoCorreo { get; set; }
    }

    /// <summary>
    /// Clase para las respuestas del ws de Pedimento
    /// </summary>
    public class RespuestaPedimento : Respuesta {
        public DateTime dFechaActualizacion { get; set; }
        public List<PedimentoWs> lPedimentoWs { get; set; }
        public int iCorrectos { get; set; }
        public int iIncorrectos { get; set; }
    }

    /// <summary>
    /// Clase para las respuestas del ws de Referencia
    /// </summary>
    public class RespuestaReferencia : Respuesta {
        public DateTime dFechaActualizacion { get; set; }
        public List<ReferenciaWs> lReferenciaWs { get; set; }
        public string sCodError { get; set; }
        public int iCorrectos { get; set; }
        public int iIncorrectos { get; set; }
    }

    /// <summary>
    /// Clase para las respuestas del ws de Referencia
    /// </summary>
    public class RespuestaRecepcionGuia : Respuesta
    {
        public DateTime dFechaActualizacion { get; set; }
        public List<RecepcionGuiaWs> lRecepcionGuiaWs { get; set; }
        public int iCorrectos { get; set; }
        public int iIncorrectos { get; set; }

        public string fn_LogRecepcionGuia(string sInstancia, int tuplas, string tiempo)
        {
            try
            {
                //Se instancia la clase conexión 
                Conexion objConexion = new Conexion();
                //inicia query
                string sQuery = "insert into tLogCarga(idInstancia,fecha,cantidadTuplas,cantidadCorrectas,cantidadIncorrectas,idTipoCarga,tiempo)" +
                                " values((Select cit.idInstancia from cInstancia cit where   cit.nomInstancia ='" + sInstancia + "'),GETDATE()," + tuplas + "," +
                                            iCorrectos + "," + iIncorrectos + ",9,CONVERT(DATETIME,'" + tiempo + "'))";
                //ejecuta query
                objConexion.ejecutarComando(sQuery);
                return "1";
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }
    }


    /// <summary>
    /// Clase para las respuestas del ws de Solicitud de Referencia.
    /// </summary>
    public class RespuestaSolReferencia : Respuesta
    {
        public DateTime dFechaActualizacion { get; set; }
        public List<SolicitudTransferenciaWS> lSolReferenciaWS { get; set; }
        public int iCorrectos { set; get; }
        public int iIncorrectos { set; get; }
        
        /// <summary>
        /// Método para guardar las cargas de la solicitud de transferencia.
        /// </summary>
        /// <param name="sInstancia"></param>
        /// <param name="tuplas"></param>
        /// <param name="tiempo"></param>
        /// <returns></returns>
        public string fn_LogCarga(string sInstancia, int tuplas, string tiempo)
        {
            try
            {
                //Se instancia la clase conexión 
                Conexion objConexion = new Conexion();
                //inicia query
                string sQuery = "insert into tLogCarga(idInstancia,fecha,cantidadTuplas,cantidadCorrectas,cantidadIncorrectas,idTipoCarga,tiempo)" +
                                " values((Select idInstancia from cInstancia where nomInstancia ='" + sInstancia + "'),GETDATE()," + tuplas + "," +
                                            iCorrectos + "," + iIncorrectos + ",8,CONVERT(DATETIME,'" + tiempo + "'))";
                //ejecuta query
                objConexion.ejecutarComando(sQuery);
                return "1";
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }
    }

    public class RespuestaFactura : Respuesta
    {
        public int iTotalRecibidas { get; set; }
        public int iTotalCorrectas { get; set; }
        public int iTotalIncorrectas { get; set; }
        public List<WSFactura> lstWSFactura { get; set; }
    }

    public class RespuestaGuiasFacturas : Respuesta
    {
        public int iTotalRecibidas { get; set; }
        public int iTotalCorrectas { get; set; }
        public int iTotalIncorrectas { get; set; }
        public List<GuiaFacturasWs> lstWsGuiaFacturas { get; set; }
        public List<string> lsErrores { get; set; }
    }

    /// <summary>
    /// Clase para las respuestas del ws de recepcion Poliza
    /// </summary>
    public class RespuestaPoliza : Respuesta
    {
        public DateTime dFechaActualizacion { get; set; }
        public PolizaWs objPolizaWs { get; set; }
        public int iCorrectos { get; set; }
        public int iIncorrectos { get; set; }
    }
    /// <summary>
    /// Clase para las respuestas del ws de recepcion Poliza
    /// </summary>
    public class RespuestaImpuesto : Respuesta
    {
        public DateTime dFechaActualizacion { get; set; }
        public ImpuestoWs objImpuestoWs { get; set; }
        public int iCorrectos { get; set; }
        public int iIncorrectos { get; set; }
        public List<ImpuestoWs> lImpuesto { get; set; }
        public string sCodigoError { get; set; }
    }

    /// <summary>
    /// Clase para las respuestas del ws de Notificaciones NADSI
    /// </summary>
    public class RespuestaNotificacionesNADSI : Respuesta
    {
             
        public List<ReporteMetricaWS> lstMetricaWs { get; set; }
    }

    /// <summary>
    /// Clase para las respuestas del ws de Facturacion Consultoria
    /// </summary>
    public class RespuestaFacturacionConsultoria : Respuesta
    {
        public string sCodigoError { get; set; }
        
    }

}