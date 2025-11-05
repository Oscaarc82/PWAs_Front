using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de GrupoPagoLayOut
/// </summary>
public class GrupoPagoLayOut
{
    public GrupoPagoLayOut()
    {
    }

    //Se declaran las variables de la clase
    public int iIdOrdenCompra { get; set; }
    public int iIdOrdenPago { get; set; }
    public int iIdBanco { get; set; }
    public int iIdComitente { get; set; }
    public int idUsuario { get; set; }
    public string sIdOrdenCompra { get; set; }
    public string sIdOrdenPago { get; set; }
    public string sBanderaPago { get; set; }
    public string iIdGrupoPagoC { get; set; }
    public string sCveGrupoPago { get; set; }
    public string sNomUsuario { get; set; }
    public string sFechaCreacion { get; set; }
    public string sRutaR { get; set; }

    public string sOrdenPC { get; set; }
    public string sNombreOA { get; set; }
    public string sAutorizado { get; set; }

    public string sNomProveedor { get; set; }
    public string sRFCP { get; set; }
    public string sComitente { get; set; }
   
    public string sImpuesto { get; set; }

    public string sDescripcion { get; set; }
    public string sFechaSolicitud { get; set; }
    public string sFechaVencimiento { get; set; }

    public string sNomEstatus { get; set; }
    public string sPagado { get; set; }

    public string iVencido { get; set; }
    public int iCheck { get; set; }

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

    //Se declaran atributos generales
    public int iResultado { get; set; }
    public string sMensaje { get; set; }
    public string sContenido { get; set; }
    public int iIdUsuario { get; set; }



    /// <summary>
    /// Método para consultar los Datos de Grupo de Pago
    /// </summary>
    /// <param name="objOrdenPagoCompra"></param>
    public List<GrupoPagoLayOut> fn_ConsultaDatosGrupoPago(GrupoPagoLayOut objOrdenPagoCompra)
    {
        //inicia lista
        List<GrupoPagoLayOut> lDatosGrupoPago = new List<GrupoPagoLayOut>();
        //agrega un objeto null en la primer posición 
        lDatosGrupoPago.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //arreglo de columnas a consultar
            string[] aColumnas = new string[] { "sCveGrupoPago", "sNomUsuario", "sFechaCreacion", "sComitente", "sMonto", "iIdBanco", "iIdComitente" };

            //variable squery
            string sQuery = " select distinct cveGrupoPago as sCveGrupoPago, nomUsuario + ' ' +apPaterno AS sNomUsuario, CONVERT(VARCHAR(10),tGP.fechaCreacion,103) as sFechaCreacion, razonSocial as sComitente, " +
                             " (select  sum(monto) from tOrdenCompra as tOC1 " +
                             " inner join tGrupoPagoOrdenCompra tGPOC1 ON tGPOC1.idOrdenCompra = tOC1.idOrdenCompra " +
                             " where tGPOC1.idGrupoPago = " + objOrdenPagoCompra.iIdGrupoPagoC + " ) as sMonto,tCB.idBanco as iIdBanco, tOPA.idComitente as iIdComitente " +
                             " from dbo.tGrupoPago tGP " +
                             " inner join tUsuarios tU on tU.idUsuario = tGP.idUsuario " +
                             " inner join tGrupoPagoOrdenCompra tGPOC ON tGPOC.idGrupoPago = tGP.idGrupoPago " +
                             " inner join tOrdenCompra tOC ON tOC.idOrdenCompra = tGPOC.idOrdenCompra " +
                             " inner join tOrdenPago tOPA ON tOPA.idOrdenPago = tOC.idOrdenPago " +
                             " inner join tComitente tc on tc.idComitente = tOPA.idComitente " +
                             " inner join tComitenteBanco tCB on tCB.idComitente = tc.idComitente " +
                             " where tGP.idGrupoPago = " + objOrdenPagoCompra.iIdGrupoPagoC;
            //llena lista
            string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<GrupoPagoLayOut>(sQuery, aColumnas, lDatosGrupoPago);
            //valida si la consulta se realiza correctamente
            if (sRespuesta == "1")
            {
                //asigna respuesta
                objOrdenPagoCompra.iResultado = 1;
                objOrdenPagoCompra.sMensaje = "Consultado correctamente";
                //agrega objeto a la lista 
                lDatosGrupoPago[0] = objOrdenPagoCompra;

            }
            else
            {
                //asigna respuesta
                objOrdenPagoCompra.iResultado = 0;
                objOrdenPagoCompra.sMensaje = sRespuesta;
                //agrega objeto a la lista 
                lDatosGrupoPago[0] = objOrdenPagoCompra;
            }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objOrdenPagoCompra.iResultado = 0;
            objOrdenPagoCompra.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lDatosGrupoPago[0] = objOrdenPagoCompra;
        }
        return lDatosGrupoPago;
    }


    /// <summary>
    /// Método para cambiar banderaPagado
    /// </summary>
    /// <param name="objGrupoPago"></param>
    public void fn_banderaPagado(GrupoPagoLayOut objGrupoPago)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        try
        {



            //sQuery para cambiar estatus de Orden de Compra 
            string sQuery2 = " UPDATE tLogOrdenCompra " +
                             " SET idEstatusOrdenCompra = 5 " +
                             " WHERE idOrdenCompra = " + objGrupoPago.sIdOrdenCompra;

            string msg2 = objConexion.ejecutarComando(sQuery2);

            if (msg2 == "1")
            {
                //Se retorna el mensaje de éxito
                objGrupoPago.iResultado = 2;
                objGrupoPago.sMensaje += " Estatus Actualizado con éxito,";
            }
            else
            {
                objGrupoPago.iResultado = 0;
                objGrupoPago.sMensaje = msg2;
            }



            //sQuery eliminar Orden de Compra del Grupo
            string sQuery3 = " DELETE tGrupoPagoOrdenCompra " +
                             " WHERE idOrdenCompra = " + objGrupoPago.sIdOrdenCompra;

            //Variable para ejecutar Query
            string msg3 = objConexion.ejecutarComando(sQuery3);


            if (msg3 == "1")
            {
                //Se retorna el mensaje de éxito
                objGrupoPago.iResultado = 3;
                objGrupoPago.sMensaje = "Orden Compra Eliminada del Grupo con éxito,";
            }
            else
            {
                objGrupoPago.iResultado = 0;
                objGrupoPago.sMensaje = msg3;
            }

        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objGrupoPago.iResultado = 0;
            objGrupoPago.sMensaje = ex.Message;
        }
    }


    /// <summary>
    /// Método para consultar las Ordenes de Compra Minimizada
    /// </summary>
    /// <param name="objGrupoPago"></param>
    public List<GrupoPagoLayOut> fn_ConsultaOrdenCompraMinimizada(GrupoPagoLayOut objGrupoPago)
    {
        //inicia lista
        List<GrupoPagoLayOut> lOrdenCompra = new List<GrupoPagoLayOut>();
        //agrega un objeto null en la primer posición 
        lOrdenCompra.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //arreglo de columnas a consultar
            string[] aColumnas = new string[] { "sOrdenPC", "sNombreOA", "sNomProveedor", "sMonto", "sDescripcion", "sFechaSolicitud", "sFechaVencimiento", "sNomEstatus", "sPagado", "iVencido" };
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
                             " descripcion as sDescripcion, CONVERT(VARCHAR(10),fechaSolicitud,103) as sFechaSolicitud , CONVERT(VARCHAR(10),fechaVencimiento,103) as sFechaVencimiento , case when nomEstatus ='Pendiente' then 'Nuevo' else nomEstatus end as sNomEstatus,   " +
                             " CASE WHEN (tLOC.idEstatusOrdenCompra = 5 OR tLOC.idEstatusOrdenCompra = 4 )  " +
                             " THEN   " +
                             "    '<div class=\"text-center\"><input type=\"checkbox\" name=\"OCSelect\" data-idOC=\"' + CONVERT(VARCHAR(10),tOC.idOrdenCompra) + '\" data-idOP=\"' + CONVERT(VARCHAR(10), tOC.idOrdenPago) + '\" ></input></div>'     " +
                             " ELSE  " +
                             " ''  " +
                             " END  as sPagado,  " +
                             " case when ( fechaVencimiento < GETDATE ( )) then '1' else '0' end as iVencido " +
                             " from tOrdenCompra as tOC   " +
                             " inner join  dbo.tOrdenPago                 as tOPA  on tOPA.idOrdenPago                 = tOC.idOrdenPago  " +
                             " inner join  dbo.tLogOrdenCompra            as tLOC  on tLOC.idOrdenCompra               = tOC.idOrdenCompra  " +
                             " inner join  dbo.cEstatusOrdenCompra        as cEOC  on cEOC.idEstatusOrdenCompra        = tLOC.idEstatusOrdenCompra   " +
                             " inner join  dbo.tUsuarios                  as tU    on tU.idUsuario                     = tOC.idUsuario     " +
                             " inner join  dbo.tProveedor                 as tP    on tP.idProveedor				    = tOC.idProveedor " +
                             " where idEstatusOrdenPago = 2 and tLOC.idEstatusOrdenCompra!=2 and tLOC.idEstatusOrdenCompra!=3 and tOC.idOrdenPago = " + objGrupoPago.iIdOrdenPago + " order by sFechaVencimiento asc";
            //llena lista
            string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<GrupoPagoLayOut>(sQuery, aColumnas, lOrdenCompra);
            //valida si la consulta se realiza correctamente
            if (sRespuesta == "1")
            {
                //asigna respuesta
                objGrupoPago.iResultado = 1;
                objGrupoPago.sMensaje = "Consultado correctamente";
                //agrega objeto a la lista 
                lOrdenCompra[0] = objGrupoPago;
            }
            else
            {
                //asigna respuesta
                objGrupoPago.iResultado = 0;
                objGrupoPago.sMensaje = sRespuesta;
                //agrega objeto a la lista 
                lOrdenCompra[0] = objGrupoPago;
            }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objGrupoPago.iResultado = 0;
            objGrupoPago.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lOrdenCompra[0] = objGrupoPago;
        }
        return lOrdenCompra;
    }


    /// <summary>
    /// Método para cambiar banderaPagado de agregar
    /// </summary>
    /// <param name="objGrupoPago"></param>
    public void fn_banderaPagadoAgregar(GrupoPagoLayOut objGrupoPago)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        try
        {
            //Variable sQuery
            string sQuery = "";
            //Variable sBanderaPago
            string sBanderaPago = objGrupoPago.sBanderaPago;
            //Variable para ejecutar Query
            string msg = "";

            if (objGrupoPago.iCheck == 1)
            { //Selección Orden Pago -completo

                if (sBanderaPago != "1")
                { //Seleción

                    //sQuery para cambiar banderaPago
                    sQuery += " update tOrdenCompra set  banderaPagado = 1 " +
                            " where idOrdenPago = " + objGrupoPago.sIdOrdenPago +
                            " and  idOrdenCompra in (select  tOC.idOrdenCompra from tLogOrdenCompra as tLOC " +
                            " inner join tOrdenCompra as tOC on tLOC.idOrdenCompra = tOC.idOrdenCompra " +
                            " where idEstatusOrdenCompra = 5 or idEstatusOrdenCompra = 4) ";



                    msg += objConexion.ejecutarComando(sQuery);
                    if (msg == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objGrupoPago.iResultado = 1;
                        objGrupoPago.sMensaje = "Bandera Actualizada con éxito";
                    }
                    else
                    {
                        objGrupoPago.iResultado = 0;
                        objGrupoPago.sMensaje = msg;
                    }
                }
                else
                {  //deselección
                    //sQuery para cambiar banderaPago
                    sQuery += " update tOrdenCompra set  banderaPagado = 0 " +
                              " where idOrdenPago = " + objGrupoPago.sIdOrdenPago +
                              " and  idOrdenCompra in (select  tOC.idOrdenCompra from tLogOrdenCompra as tLOC " +
                              " inner join tOrdenCompra as tOC on tLOC.idOrdenCompra = tOC.idOrdenCompra " +
                              " where idEstatusOrdenCompra = 5 or idEstatusOrdenCompra = 4) ";



                    msg += objConexion.ejecutarComando(sQuery);
                    if (msg == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objGrupoPago.iResultado = 1;
                        objGrupoPago.sMensaje = "Bandera Actualizada con éxito";
                    }
                    else
                    {
                        objGrupoPago.iResultado = 0;
                        objGrupoPago.sMensaje = msg;
                    }

                }

            }
            else
            { //Selección de Orden de Compra -individual
                if (sBanderaPago != "1")
                { //Seleción

                    //sQuery para cambiar banderaPago
                    sQuery += " update tOrdenCompra set  banderaPagado = 1 " +
                             " where idOrdenCompra = " + objGrupoPago.sIdOrdenCompra;

                    msg += objConexion.ejecutarComando(sQuery);
                    if (msg == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objGrupoPago.iResultado = 1;
                        objGrupoPago.sMensaje = "Bandera Actualizada con éxito";
                    }
                    else
                    {
                        objGrupoPago.iResultado = 0;
                        objGrupoPago.sMensaje = msg;
                    }
                }
                else
                { //Deselección
                    //sQuery para cambiar banderaPago
                    sQuery += " update tOrdenCompra set  banderaPagado = 0 " +
                              " where idOrdenCompra = " + objGrupoPago.sIdOrdenCompra;

                    msg += objConexion.ejecutarComando(sQuery);
                    if (msg == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objGrupoPago.iResultado = 1;
                        objGrupoPago.sMensaje = "Bandera Actualizada con éxito";
                    }
                    else
                    {
                        objGrupoPago.iResultado = 0;
                        objGrupoPago.sMensaje = msg;
                    }
                }

            }

        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objGrupoPago.iResultado = 0;
            objGrupoPago.sMensaje = ex.Message;
        }
    }


    /// <summary>
    /// Método para agregar Orden de Compra a Grupo de Pago Lay Out
    /// </summary>
    /// <param name="objGrupoPago"></param>
    public void fn_agregarOrdenCompra(GrupoPagoLayOut objGrupoPago)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_AgregarOCGrupoPagoLayOut", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdGrupoPago", SqlDbType.Int, objGrupoPago.iIdGrupoPagoC.ToString());
                objConexion.agregarParametroSP("@sOrdenCompra", SqlDbType.VarChar, objGrupoPago.sIdOrdenCompra);

                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objGrupoPago.iResultado = 1;
                    objGrupoPago.sMensaje = "Grupo creado con éxito.";
                    objGrupoPago.iIdGrupoPagoC = sResOut[1];//
                }
                else
                {
                    //Se retorna el mensaje de error
                    objGrupoPago.iResultado = 0;
                    objGrupoPago.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objGrupoPago.iResultado = 0;
                objGrupoPago.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para guardar Grupo de Pago
    /// </summary>
    /// <param name="objGrupoPago"></param>
    public void fn_guardarGrupoPago(GrupoPagoLayOut objGrupoPago)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        try
        {
            //Variables a utilizar
            string sQuery = "";
            string sQuery2 = "";
            string sQuery3 = "";
            string msg = "";
            string msg2 = "";
            string msg4 = "";
            string[] msg3;

            //sQuery para verificar si se creo Lay Out
            sQuery3 = " select count(idOrdenCompra) as sValor from tOrdenCompra " +
                     " where banderaPagado = 1 and idOrdenCompra in (select idOrdenCompra from dbo.tGrupoPagoOrdenCompra where idGrupoPago = " + objGrupoPago.iIdGrupoPagoC + ") ";

            msg3 = objConexion.ejecutarConsultaRegistroSimple(sQuery3);

            if (msg3[0] == "1")
            { //Si no hay errores se realiza Proceso 

                //Se valida si se creo Lay Out
                if (msg3[1] != "0" && objGrupoPago.iIdBanco != 14)
                {
                    //Lay Out Creado de Bancos diferentes a Monex

                    //sQuery para cambiar estatus de Orden de Compra 
                    sQuery = " UPDATE tGrupoPago " +
                                   "        SET idEstatusGrupoPago = 2 " +
                                   "        WHERE idGrupoPago =" + objGrupoPago.iIdGrupoPagoC;

                    msg = objConexion.ejecutarComando(sQuery);

                    if (msg == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objGrupoPago.iResultado = 1;
                        //objGrupoPago.sMensaje += " Estatus Actualizado con éxito,";
                    }
                    else
                    {
                        objGrupoPago.iResultado = 0;
                        objGrupoPago.sMensaje = msg;
                    }


                    //sQuery para agregar a log de grupo de pago
                    sQuery2 = "insert into tLogGrupoPago " +
                                     " values(" + objGrupoPago.iIdGrupoPagoC + " ," + objGrupoPago.idUsuario + ",5,getdate(),'Grupo de Pago en Proceso')";


                    //Variable para ejecutar Query
                    msg2 = objConexion.ejecutarComando(sQuery2);


                    if (msg2 == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objGrupoPago.iResultado = 1;
                        //objGrupoPago.sMensaje = "Inserción realizada con éxito,";
                    }
                    else
                    {
                        objGrupoPago.iResultado = 0;
                        objGrupoPago.sMensaje = msg2;
                    }


                    //sQuery para agregar a log de grupo de pago
                    sQuery3 = " update tOrdenCompra set banderaPagado = 0 " +
                              " where idOrdenCompra in (select idOrdenCompra from tGrupoPagoOrdenCompra where idGrupoPago = " + objGrupoPago.iIdGrupoPagoC + ") ";
                    
                    //Variable para ejecutar Query
                    msg4 = objConexion.ejecutarComando(sQuery3);


                    if (msg4 == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objGrupoPago.iResultado = 1;
                        //objGrupoPago.sMensaje = "Actualización realizada con éxito,";
                    }
                    else
                    {
                        objGrupoPago.iResultado = 0;
                        objGrupoPago.sMensaje = msg4;
                    }
                }
                else if (msg3[1] == "0")
                {
                    //Lay Out no Creado o es Banco MONEX

                    //Validar el tipo de Banco 
                    if (objGrupoPago.iIdBanco != 14)
                    { //cuaquier Banco diferente a BMONEX

                        //sQuery para cambiar estatus de Orden de Compra 
                        sQuery = " UPDATE tGrupoPago " +
                                       "        SET idEstatusGrupoPago = 5 " +
                                       "        WHERE idGrupoPago =" + objGrupoPago.iIdGrupoPagoC;

                        msg = objConexion.ejecutarComando(sQuery);

                        if (msg == "1")
                        {
                            //Se retorna el mensaje de éxito
                            objGrupoPago.iResultado = 1;
                            //objGrupoPago.sMensaje += " Estatus Actualizado con éxito,";
                        }
                        else
                        {
                            objGrupoPago.iResultado = 0;
                            objGrupoPago.sMensaje = msg;
                        }


                        //sQuery para agregar a log de grupo de pago
                        sQuery2 = "insert into tLogGrupoPago " +
                                         " values(" + objGrupoPago.iIdGrupoPagoC + " ," + objGrupoPago.idUsuario + ",5,getdate(),'Grupo de Pago Pendiente de Lay Out')";


                        //Variable para ejecutar Query
                        msg2 = objConexion.ejecutarComando(sQuery2);


                        if (msg2 == "1")
                        {
                            //Se retorna el mensaje de éxito
                            objGrupoPago.iResultado = 1;
                            //objGrupoPago.sMensaje = "Inserción realizada con éxito,";
                        }
                        else
                        {
                            objGrupoPago.iResultado = 0;
                            objGrupoPago.sMensaje = msg2;
                        }

                    }
                    else
                    { // Banco BMONEX

                        //sQuery para cambiar estatus de Orden de Compra 
                        sQuery = " UPDATE tGrupoPago " +
                                        "        SET idEstatusGrupoPago = 2 " +
                                        "        WHERE idGrupoPago =" + objGrupoPago.iIdGrupoPagoC;

                        msg = objConexion.ejecutarComando(sQuery);

                        if (msg == "1")
                        {
                            //Se retorna el mensaje de éxito
                            objGrupoPago.iResultado = 1;
                            //objGrupoPago.sMensaje += " Estatus Actualizado con éxito,";
                        }
                        else
                        {
                            objGrupoPago.iResultado = 0;
                            objGrupoPago.sMensaje = msg;
                        }


                        //sQuery para agragar a log de grupo de pago
                        sQuery2 = "insert into tLogGrupoPago " +
                                          " values(" + objGrupoPago.iIdGrupoPagoC + " ," + objGrupoPago.idUsuario + ",2,getdate(),'Grupo de Pago en Proceso')";


                        //Variable para ejecutar Query
                        msg2 = objConexion.ejecutarComando(sQuery2);


                        if (msg2 == "1")
                        {
                            //Se retorna el mensaje de éxito
                            objGrupoPago.iResultado = 1;
                            //objGrupoPago.sMensaje = "Inserción realizada con éxito,";
                        }
                        else
                        {
                            objGrupoPago.iResultado = 0;
                            objGrupoPago.sMensaje = msg2;
                        }
                    }
                }
            }
            else
            {
                objGrupoPago.iResultado = 0;
                objGrupoPago.sMensaje = msg;
            }

        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objGrupoPago.iResultado = 0;
            objGrupoPago.sMensaje = ex.Message;
        }
    }



    /// <summary>
    /// Método para consultar las Ordenes de Compra y crear LayOut
    /// </summary>
    /// <param name="objGrupoPago"></param>
    public List<GrupoPagoLayOut> fn_crear_LayOut(GrupoPagoLayOut objGrupoPago)
    {
        //inicia lista
        List<GrupoPagoLayOut> lstLayOut = new List<GrupoPagoLayOut>();
        //agrega un objeto null en la primer posición 
        lstLayOut.Add(null);
        try
        {

            //Se declaran variables a utilizar
            string sCveGrupo = "LayOut_" + objGrupoPago.sCveGrupoPago;
            //arreglo de columnas a consultar
            string[] arrColumnas;
            //variable squery
            string sQuery = "", sQuery2 = "";
            // Variables para monto total
            string sQuery3 = "";
            string[] sRespuestaQuery = { };
            //llena lista
            string sRespuesta = "";
            //ruta
            string sRuta = "";
            string sRutaR = "";

            //instancia conexión
            Conexion objConexion = new Conexion();


            //Validar creacion de LayOut 
            if (objGrupoPago.iIdBanco == 1)
            {
                //Creación de LayOut Banamex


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
                                " WHERE idGrupoPago = " + objGrupoPago.iIdGrupoPagoC;


                //llena lista
                sRespuesta = objConexion.ejecutaRecuperaObjetoLista<GrupoPagoLayOut>(sQuery, arrColumnas, lstLayOut);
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


                    foreach (GrupoPagoLayOut objLinea in lstLayOut)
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
                    sQuery3 = "select 'TRL'+REPLICATE('0', 15 - LEN(RTRIM(convert(char(15),COUNT(sCadena1)))))+"+
                                " RTRIM(convert(char(15),COUNT(sCadena1))) + "+
                                " REPLICATE('0', 15 - LEN(LTRIM(STR(SUM(CONVERT(float,sMonto))))))+ LTRIM(STR(SUM(CONVERT(float,sMonto))))+ "+
                                " REPLICATE('0',15) + REPLICATE('0', 15 - LEN(RTRIM(convert(char(15),COUNT(sCadena1)))))+ "+
                                " RTRIM(convert(char(15),COUNT(sCadena1))) sMontoTotal"+
                                " from v_LayOutBanamex"+
                                " where idGrupoPago =" + objGrupoPago.iIdGrupoPagoC;
                    // Recupera datos de la query 3
                    sRespuestaQuery = objConexion.ejecutarConsultaRegistroSimple(sQuery3);

                    if(sRespuestaQuery[0] == "1") 
                        //Se coloca resultado en LayOut 
                        escritor.WriteLine(sRespuestaQuery[1].ToString());
                    
                    //cerrar las escritura del archivo
                    escritor.Close();
                    escritor.Dispose();

                    //se cambia bandera pagado a ordenes de compra 
                    sQuery2 = " update tOrdenCompra set banderaPagado = 1 " +
                              " where idOrdenCompra in (select idOrdenCompra from dbo.tGrupoPagoOrdenCompra where idGrupoPago = " + objGrupoPago.iIdGrupoPagoC + " )";


                    //Variable para ejecutar Query
                    sRespuesta = objConexion.ejecutarComando(sQuery2);


                    if (sRespuesta != "1")
                    {
                        objGrupoPago.iResultado = 0;
                        objGrupoPago.sMensaje = sRespuesta;
                    }

                    //asigna respuesta
                    objGrupoPago.iResultado = 1;
                    objGrupoPago.sMensaje = "Lay Out Banamex Creado con éxito";
                    objGrupoPago.sRutaR = sRutaR;
                    //agrega objeto a la lista 
                    lstLayOut[0] = objGrupoPago;

                }
                else
                {
                    //asigna respuesta
                    objGrupoPago.iResultado = 0;
                    objGrupoPago.sMensaje = sRespuesta;
                    //agrega objeto a la lista 
                    lstLayOut[0] = objGrupoPago;
                }


            }
            else if (objGrupoPago.iIdBanco == 4)
            {
                //Creación de LayOut Bancomer


                //arreglo de columnas a consultar
                arrColumnas = new string[] { "sClaveOperacion", "sConceptoCIE", "sConvenioCIE","sAsuntoBeneficiario","sAsuntoOrdenante","sDivisaOperacion","sImporteOperacion", 
                                   "sTitularAsuntoBeneficiario", "sTipoCuenta","sNumeroBancoBeneficiario","sMotivoPago","sReferenciaNumerica","sDisponibilidad", "sReferenciaCIE"};
                //variable squery
                sQuery = " select  sClaveOperacion,sConceptoCIE, sConvenioCIE, sAsuntoBeneficiario,sAsuntoOrdenante,sDivisaOperacion,sImporteOperacion, " +
                                   " sTitularAsuntoBeneficiario, sTipoCuenta,sNumeroBancoBeneficiario,sMotivoPago,sReferenciaNumerica,sDisponibilidad, sReferenciaCIE " +
                                   " FROM v_LayOutBancomer  " +
                                   " WHERE idGrupoPago = " + objGrupoPago.iIdGrupoPagoC +
                                   " Order by sClaveOperacion desc ";


                //llena lista
                sRespuesta = objConexion.ejecutaRecuperaObjetoLista<GrupoPagoLayOut>(sQuery, arrColumnas, lstLayOut);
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


                    foreach (GrupoPagoLayOut objLinea in lstLayOut)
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
                              " where idOrdenCompra in (select idOrdenCompra from dbo.tGrupoPagoOrdenCompra where idGrupoPago = " + objGrupoPago.iIdGrupoPagoC + " )";


                    //Variable para ejecutar Query
                    sRespuesta = objConexion.ejecutarComando(sQuery2);


                    if (sRespuesta != "1")
                    {
                        objGrupoPago.iResultado = 0;
                        objGrupoPago.sMensaje = sRespuesta;
                    }

                    //asigna respuesta
                    objGrupoPago.iResultado = 1;
                    objGrupoPago.sMensaje = "Lay Out Bancomer Creado con éxito";
                    objGrupoPago.sRutaR = sRutaR;
                    //agrega objeto a la lista 
                    lstLayOut[0] = objGrupoPago;

                }
                else
                {
                    //asigna respuesta
                    objGrupoPago.iResultado = 0;
                    objGrupoPago.sMensaje = sRespuesta;
                    //agrega objeto a la lista 
                    lstLayOut[0] = objGrupoPago;
                }
            }

        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objGrupoPago.iResultado = 0;
            objGrupoPago.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lstLayOut[0] = objGrupoPago;
        }
        return lstLayOut;
    }

    /// <summary>
    /// Método para seleccionar todas las OC
    /// </summary>
    public void fn_SeleccionarTodos()
    {
        // Instancia clase conexión
        Conexion objConexion = new Conexion();

        // Declaración de variables
        string sQuery = "", sQuery2 = "";
        string[] sResQuery2 = { };
        List<string> lstIdOrdenesCompra = new List<string>();
        int iNumIdGP = 0, iContIdGP = 0;
        bool bFirst = true;

        try
        {
            
            // Query para traernos el id de los grupos de pago
            sQuery = "Select idOrdenCompra from v_ListaOrdenesPC where idEstatus != 2 and idEstatus != 3 and idComitente = " + iIdComitente;

            // Query para sacar el monto total de las OC
            sQuery2 = "select CASE WHEN CONVERT(varchar, CAST(SUM(CAST(monto AS MONEY)) as money), 1) is not null then"+
                         " CONVERT(varchar, CAST(SUM(CAST(monto AS MONEY)) as money), 1) else '0' end as monto "+
                         " from v_ListaOrdenesPC where idEstatus != 2 and idEstatus != 3 and idComitente = " + iIdComitente;

            sResQuery2 = objConexion.ejecutarConsultaRegistroSimple(sQuery2);

            // Coloca id's a lista
            lstIdOrdenesCompra = objConexion.ejecutarConsultaRegistroMultiples(sQuery);

            // Obtenemos el número total de id´s
            iNumIdGP = (lstIdOrdenesCompra.Count - 1);

            // Se recorre lista
            foreach (var sId in lstIdOrdenesCompra)
            {
                if (!bFirst)
                {
                    if (iNumIdGP != iContIdGP)
                    {
                        sIdOrdenCompra += sId + "|";
                    }
                    else
                    {
                        sIdOrdenCompra += sId;
                    }
                }
                else
                    bFirst = false;
                // Cuenta id que se van agregando
                iContIdGP++;
            }

            // Se valida que se hayan recuperado las id´s correctamente.
            if (lstIdOrdenesCompra[0] == "1")
            {
                iResultado = 1;
                sMensaje = sResQuery2[1];
            }
            else
            {
                iResultado = 0;
                sMensaje = "Error al seleccionar todos";
            }
        }
        catch (Exception ex)
        {
            iResultado = 0;
            sMensaje = "Error inesperado: " + ex.Message;
        }
    }

}