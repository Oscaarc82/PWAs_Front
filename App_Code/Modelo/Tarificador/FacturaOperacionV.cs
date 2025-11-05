using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

/// <summary>
/// Descripción breve de FacturaOperacionV
/// </summary>
public class FacturaOperacionV
{
    public int iIdCliente { get; set; }
    public int iIdReferencia { get; set; }
    public string sFolioTransitorio { get; set; }
    public int iIdFolioTransitorio { get; set; }
    public int iIdTipoFactura { get; set; }
    public int iResutado { get; set; }
    public string sMensaje{ get; set; }
    public int iIdOficina { get; set; }
    public int iIdClienteSec { get; set; }
    public List<string> ltsIdOrdenVentas { get; set; }
    public bool bFacturaV { get; set; }
    public int iIdOrdenVenta { get; set; }
    public string sTiposdeOrden { get; set; }
    public string sTipoFolio { get; set; }
    public double dTipoCambio { get; set; }
    public string sIdSubreferencias { get; set; }
    public bool bEnviarSun { get; set; }
    public List<Tarifa> ltsTarifas { get; set; }
    public string[] ltsReferencias { get; set; }
    public string sReferenciaOpe { get; set; }
    public int iIdUsuario { get; set; }

    public FacturaOperacionV()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }
    #region Facturacion de operaciones virtuales
    public void fn_FacturaAutomatica(FacturaOperacionV objFacturaV)
    {
        // se instanacia el objeto a usar papa consultar las fererencias de operaciones virtuales
        Conexion objConexion = new Conexion();
        List<FacturaOperacionV> ltsFacturas = new List<FacturaOperacionV>();
        List<FacturaOperacionV> ltsFacturasPECE = new List<FacturaOperacionV>();
        List<FacturaOperacionV> ltsFacturasToyotaG = new List<FacturaOperacionV>();
        List<FacturaOperacionV> ltsFacturasToyotaS = new List<FacturaOperacionV>();
        List<FacturaOperacionV> ltsFacturasToyotaSM_MAZDA = new List<FacturaOperacionV>();
        List<string> ltsReferencias = new List<string>();
        int itipo = 0;
        string sRes = "";
        string stipocambiodia = "";

        ////comprueba si es la instancia de pruebas
        //string sRutaprueba = HttpContext.Current.Request.Url.ToString();
        //if (!sRutaprueba.Contains("57314"))
        //{
            ////se instancia las clases a para consultar el cambio del dia
           ConexionMoneda obj_ConexionMon = new ConexionMoneda();
           string sQueryTipoCambio = "select top 1 CONVERT (decimal(5,3), isnull(ValorTipoCambio,1)) from caTIPOCAMBIO where  CONVERT(DATE,fecha) = CONVERT(DATE,GETDATE())";
           string[] sRespuestaTipoCambio = obj_ConexionMon.ejecutarConsultaRegistroSimple(sQueryTipoCambio);
           ////se guarda el tipo de cambio del dia
           stipocambiodia = sRespuestaTipoCambio[1];
        //}
        //else
        //{
        //    stipocambiodia = "19";
        //}

        string[] aAtributosF = { "iIdReferencia", "sFolioTransitorio", "iIdTipoFactura","iIdOficina", "iIdClienteSec", "bFacturaV" , "sTiposdeOrden", "sTipoFolio", "sIdSubreferencias", "bEnviarSun" };

        //Generamos el SP
        sRes = objConexion.generarSP("pa_ConsultarClienteToyotaOpeV", 30);
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {
            //Agregamos parametros al sp
                itipo = 1;
            objConexion.agregarParametroSP("@iTipo", System.Data.SqlDbType.Int, itipo.ToString());
            //se obtiene la lista de FACTURAS
            string respuuu = objConexion.ejecutaProcRecuperaObjetoLista<FacturaOperacionV>(aAtributosF, ltsFacturasToyotaG);
        }
        //Generamos el SP
        sRes = objConexion.generarSP("pa_ConsultarClienteToyotaSalesMOpeV", 30);
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {
            //Agregamos parametros al sp
                itipo = 1;
            objConexion.agregarParametroSP("@iTipo", System.Data.SqlDbType.Int, itipo.ToString());
            //se obtiene la lista de FACTURAS
            string respuuu = objConexion.ejecutaProcRecuperaObjetoLista<FacturaOperacionV>(aAtributosF, ltsFacturasToyotaS);
        }

        //Se suman las lista de consolidados
        ltsFacturasToyotaG.AddRange(ltsFacturasToyotaS);

        //Generamos el SP
        sRes = objConexion.generarSP("pa_ConsultarClienteToyotaSalesM_MAZDA_EXW_OpeV", 30);
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {
            //Agregamos parametros al sp
            itipo = 1;
            objConexion.agregarParametroSP("@iTipo", System.Data.SqlDbType.Int, itipo.ToString());
            //se obtiene la lista de FACTURAS
            string respuuu = objConexion.ejecutaProcRecuperaObjetoLista<FacturaOperacionV>(aAtributosF, ltsFacturasToyotaSM_MAZDA);
        }

        //Se suman las lista de consolidados
        ltsFacturasToyotaG.AddRange(ltsFacturasToyotaSM_MAZDA);

        ////se recorre el listado para poder actualizar los datos del pedimento
        foreach (FacturaOperacionV Factura in ltsFacturasToyotaG)
        {
            List<int> lstRefPedimento = new List<int>();
            lstRefPedimento = Factura.sIdSubreferencias.Split(',').Select(Int32.Parse).ToList(); ;
            foreach (int iIdRefpedimentoA in lstRefPedimento)
            {
                // Se instancia clase pedimento
                Pedimento objPedimento = new Pedimento();
                objPedimento.iIdSubReferencia = iIdRefpedimentoA;
                // tipo 5 solo aplica para este tipo de facturas
                objPedimento.iTipoConsulta = 5;
                //Consulta informacion de Pedimento desde metodo generico
                objPedimento.fn_ActualizarPedimentosVarios(objPedimento);

                if (objPedimento.iResultado == 2 || objPedimento.iResultado == 0)
                {
                    ltsReferencias.Add(Factura.iIdReferencia.ToString());
                    Factura.sMensaje = "Error al pedimento Res " + objPedimento.iResultado.ToString();
                    objFacturaV.fn_GuardarLogFacturaV(Factura, 2);
                }

            }


        }

        //Generamos el SP
        sRes = objConexion.generarSP("pa_ConsultarClienteOpeV", 30);
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {   //Agregamos parametros al sp
            itipo = 1;
            objConexion.agregarParametroSP("@iTipo", System.Data.SqlDbType.Int, itipo.ToString());
            // se obtiene la lista de FACTURAS
            objConexion.ejecutaProcRecuperaObjetoLista<FacturaOperacionV>(aAtributosF, ltsFacturas);
        }
        //Generamos el SP
        sRes = objConexion.generarSP("pa_ConsultarClienteImpuestosPeceOpeV", 30);
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {   //Agregamos parametros al sp
            itipo = 1;
            objConexion.agregarParametroSP("@iTipo", System.Data.SqlDbType.Int, itipo.ToString());
            // se obtiene la lista de FACTURAS
            objConexion.ejecutaProcRecuperaObjetoLista<FacturaOperacionV>(aAtributosF, ltsFacturasPECE);
        }

        // se suman las 2 listas
        ltsFacturas.AddRange(ltsFacturasPECE);

         //se recorre el listado para poder actualizar los datos del pedimento
        foreach (FacturaOperacionV Factura in ltsFacturas)
        {
            // Se instancia clase pedimento
            Pedimento objPedimento = new Pedimento();
            objPedimento.iIdSubReferencia = Factura.iIdReferencia;
            // tipo 5 solo aplica para este tipo de facturas
            objPedimento.iTipoConsulta = 5;
            //Consulta informacion de Pedimento desde metodo generico
            objPedimento.fn_ActualizarPedimentosVarios(objPedimento);
            // Se actualiza la informacion del trafico en NADSI
            bool ResActualiza = fn_ActualizarDatosRef(Factura);
            if (ResActualiza == false || objPedimento.iResultado == 2)
            {
                ltsReferencias.Add(Factura.iIdReferencia.ToString());
                Factura.sMensaje = "Error al Actualiar InfoAdd Res " + objPedimento.iResultado.ToString();
                objFacturaV.fn_GuardarLogFacturaV(Factura, 2);
            }
            else
            {
                //se actualiza el estatus de la referencia que pueda ser procesada como factura de operacion virtual
                //sucede cuendo la informacion ya se actualizo correctamente el pedimento y la informacion add de trafico
                fn_ActualiarEstatusReferenciaV(Factura);
                if (Factura.iResutado ==0)
                {
                    ltsReferencias.Add(Factura.iIdReferencia.ToString());
                    Factura.sMensaje = "Error al Actualiar Estatus FacturaV";
                    objFacturaV.fn_GuardarLogFacturaV(Factura,2);
                }
            }
        }

        // se limpia la lista y para poder consultar de nuevo con los pedimentos actualizados 
        ltsFacturas.Clear();
        ltsFacturasPECE.Clear();
        ltsFacturasToyotaS.Clear();
        ltsFacturasToyotaSM_MAZDA.Clear();
        ltsFacturasToyotaG.Clear();
        //-------------------------------------------------------------------------------SE ACTUALIZARON PEDIMENTOS------------------------------------------------
        
        //Generamos el SP
        sRes = objConexion.generarSP("pa_ConsultarClienteOpeV",30);
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {   //Agregamos parametros al sp
            itipo = 2;
            objConexion.agregarParametroSP("@iTipo", System.Data.SqlDbType.Int, itipo.ToString());
            // se obtiene la lista de FACTURAS
            objConexion.ejecutaProcRecuperaObjetoLista<FacturaOperacionV>(aAtributosF, ltsFacturas);
        }

        //Generamos el SP
        sRes = objConexion.generarSP("pa_ConsultarClienteImpuestosPeceOpeV", 30);
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {   //Agregamos parametros al sp
            itipo = 2;
            objConexion.agregarParametroSP("@iTipo", System.Data.SqlDbType.Int, itipo.ToString());
            // se obtiene la lista de FACTURAS
            objConexion.ejecutaProcRecuperaObjetoLista<FacturaOperacionV>(aAtributosF, ltsFacturasPECE);
        }
        //Generamos el SP
        sRes = objConexion.generarSP("pa_ConsultarClienteToyotaOpeV", 30);
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {
            //Agregamos parametros al sp
            itipo = 2;
            objConexion.agregarParametroSP("@iTipo", System.Data.SqlDbType.Int, itipo.ToString());
            //se obtiene la lista de FACTURAS
            string respuuu = objConexion.ejecutaProcRecuperaObjetoLista<FacturaOperacionV>(aAtributosF, ltsFacturasToyotaG);
        }
        //Generamos el SP
        sRes = objConexion.generarSP("pa_ConsultarClienteToyotaSalesMOpeV", 30);
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {
            //Agregamos parametros al sp
            itipo = 2;
            objConexion.agregarParametroSP("@iTipo", System.Data.SqlDbType.Int, itipo.ToString());
            //se obtiene la lista de FACTURAS
            string respuuu = objConexion.ejecutaProcRecuperaObjetoLista<FacturaOperacionV>(aAtributosF, ltsFacturasToyotaS);
        }
        //SESUMA A LA LISTA DE CONSOLIDADOS
        ltsFacturasToyotaG.AddRange(ltsFacturasToyotaS);
        //Generamos el SP
        sRes = objConexion.generarSP("pa_ConsultarClienteToyotaSalesM_MAZDA_EXW_OpeV", 30);
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {
            //Agregamos parametros al sp
            itipo = 2;
            objConexion.agregarParametroSP("@iTipo", System.Data.SqlDbType.Int, itipo.ToString());
            //se obtiene la lista de FACTURAS
            string respuuu = objConexion.ejecutaProcRecuperaObjetoLista<FacturaOperacionV>(aAtributosF, ltsFacturasToyotaSM_MAZDA);
        }
        //SESUMA A LA LISTA DE CONSOLIDADOS
        ltsFacturasToyotaG.AddRange(ltsFacturasToyotaSM_MAZDA);

        ////se recorre el listado para poder actualizar los datos del pedimento
        foreach (FacturaOperacionV Factura in ltsFacturasToyotaG)
        {
                // Se actualiza la informacion del trafico en NADSI
                bool ResActualiza = fn_ActualizarDatosRef(Factura);
                if (ResActualiza == true)
                {
                    //se actualiza el estatus de la referencia que pueda ser procesada como factura de operacion virtual
                    //sucede cuendo la informacion ya se actualizo correctamente el pedimento y la informacion add de trafico
                    fn_ActualiarEstatusReferenciaV(Factura);
                    if (Factura.iResutado == 0)
                    {
                        ltsReferencias.Add(Factura.iIdReferencia.ToString());
                        Factura.sMensaje = "Error al Actualiar Estatus FacturaV";
                        objFacturaV.fn_GuardarLogFacturaV(Factura, 2);
                    }
                }
                else
                {
                    ltsReferencias.Add(Factura.iIdReferencia.ToString());
                    Factura.sMensaje = "Error al Actualiar InfoAdd";
                    objFacturaV.fn_GuardarLogFacturaV(Factura, 2);

                }
        }
        //se limpian la listas de toyota sales mexico
        ltsFacturasToyotaS.Clear();
        ltsFacturasToyotaSM_MAZDA.Clear();
        ltsFacturasToyotaG.Clear();
        // ---------------------------------------------------------------------Se encuntra ya lista para Facturar ---------------------------------------------------------
        
        //Generamos el SP
        sRes = objConexion.generarSP("pa_ConsultarClienteToyotaOpeV", 30);
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {
            //Agregamos parametros al sp
            itipo = 3;
            objConexion.agregarParametroSP("@iTipo", System.Data.SqlDbType.Int, itipo.ToString());
            //se obtiene la lista de FACTURAS
            string respuuu = objConexion.ejecutaProcRecuperaObjetoLista<FacturaOperacionV>(aAtributosF, ltsFacturasToyotaG);
        }

        //Generamos el SP
        sRes = objConexion.generarSP("pa_ConsultarClienteToyotaSalesMOpeV", 30);
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {
            //Agregamos parametros al sp
            itipo = 3;
            objConexion.agregarParametroSP("@iTipo", System.Data.SqlDbType.Int, itipo.ToString());
            //se obtiene la lista de FACTURAS
            string respuuu = objConexion.ejecutaProcRecuperaObjetoLista<FacturaOperacionV>(aAtributosF, ltsFacturasToyotaS);
        }
        //se suman las listas
        ltsFacturasToyotaG.AddRange(ltsFacturasToyotaS);
        //Generamos el SP
        sRes = objConexion.generarSP("pa_ConsultarClienteToyotaSalesM_MAZDA_EXW_OpeV", 30);
        //Si el procedimiento se generó correctamente
        if (sRes == "1")
        {
            //Agregamos parametros al sp
            itipo = 3;
            objConexion.agregarParametroSP("@iTipo", System.Data.SqlDbType.Int, itipo.ToString());
            //se obtiene la lista de FACTURAS
            string respuuu = objConexion.ejecutaProcRecuperaObjetoLista<FacturaOperacionV>(aAtributosF, ltsFacturasToyotaSM_MAZDA);
        }
        //se suman las listas
        ltsFacturasToyotaG.AddRange(ltsFacturasToyotaSM_MAZDA);

        // -----------------------------------------------------------------Se une todo en un listado para facurar -----------------------------------------------------

        // se suman las 2 listas de FOLIO NORMAL
        ltsFacturas.AddRange(ltsFacturasPECE);
        //se agregan lasfacturas consolidadas de Toyota
        ltsFacturas.AddRange(ltsFacturasToyotaG);

        // se recorre cada una de las referencias para generar las facturas
        foreach (FacturaOperacionV Factura in ltsFacturas)
        {
            try
            {
                //colsulta si la referencia no tuvo errores al actualizar el pedimento o actualizar la informacion adicional
                if (!ltsReferencias.Contains(Factura.iIdReferencia.ToString()))
                {
                    //se guarda el tipo de Cambio consultado
                    Factura.dTipoCambio = double.Parse(stipocambiodia);
                    //Factura.dTipoCambio = 17;
                   
                   fn_CrearFolioTransitorioOpeV(Factura);
                
                    // si se creo el folio correctamente
                    if (Factura.iResutado== 1)
                    {
                        //Inserta las tarifas correspondientes
                        fn_AgregarTarifa(Factura);
                        //si se insertaron correctamente 
                        if (Factura.iResutado == 1)
                        {
                            //se generan las ordenes de venta Nota: Solo requiere FolioTransitorio
                            fn_GenerarOrdenVenta(Factura);
                            // si se generaron las ordenes de venta
                            if (Factura.iResutado == 1)
                            {
                                //se envian a Sun las ordenes de Venta 
                                fn_EnviarOVSunOpeV(Factura);
                            }
                            else
                            {
                                //Se gusrada en el LOG los errores
                                objFacturaV.fn_GuardarLogFacturaV(Factura, 2);
                            }
                        }
                        else
                        {
                            //Se gusrada en el LOG los errores
                            objFacturaV.fn_GuardarLogFacturaV(Factura, 2);
                        }
                    }
                    else
                    {
                        //Se gusrada en el LOG los errores
                        objFacturaV.fn_GuardarLogFacturaV(Factura,2);
                    }

                }
            }
            catch (Exception ex)
            {
                Factura.sMensaje = "Error inesperado " + ex.Message;
                //Se gusrada en el LOG los errores
                objFacturaV.fn_GuardarLogFacturaV(Factura,2);
            }
        }

        //Se envia la notificacion del día si aun no se ha enviado
        objFacturaV.fn_EnviarNotificacionCorreo();

        objFacturaV.iResutado = 1;
    }
    /// <summary>
    /// Esta funcion permite obtener la informacion necesaria para enviar las OV a Sun  de operaciones virtuales
    /// </summary>
    /// <param name="objFacturaV"></param>
    public void fn_CosultarOrdenVenta(FacturaOperacionV objFacturaV)
    {
        try
        {
            // se intancia la clase para consultar las ordenes de venta deacuerdo al folio transitorio
            Conexion objConexion = new Conexion();
            string sQuery = @"select idOrdenVenta from tOrdenVenta where idEstatus!=10 and  idFolioTransitorio='" + objFacturaV.iIdFolioTransitorio + "';";
            objFacturaV.ltsIdOrdenVentas = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
            // valida que todo salio bien 
            if (objFacturaV.ltsIdOrdenVentas[0] == "1")
            {
                // remueve el primer valor que es de respuesta
                objFacturaV.ltsIdOrdenVentas.RemoveAt(0);
                objFacturaV.iResutado = 1;
                objFacturaV.sMensaje = "Se consultaron las Ordenes de venta";
            }
            else
            {
                objFacturaV.iResutado = 0;
                objFacturaV.sMensaje = "Error al consultar las Ordenes de venta";
            }
        }catch(Exception ex)
        {
            objFacturaV.iResutado = 0;
            objFacturaV.sMensaje = "Error inesperado al consultar las Ordenes de venta: "+ex.Message;
        }
    }
    /// <summary>
    /// Esta funcion permite enviar las OV a Sun para facturas de operaciones virtuales
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    public void fn_EnviarSunV(OrdenVenta objOrdenVenta,string sTipoFolio)
    {
        try
        {
            // se intancia el objeto para realizar la consulta de la orden de venta 
            Conexion objConexion = new Conexion();
            int iIdOrdenVentaOriginal = objOrdenVenta.iIdOrdenVenta;
            int iTipo = 0;
            //validamos el tipo de consulta
            if (sTipoFolio == "NORMAL")
            {
                iTipo = 1;
            }
            else if(sTipoFolio == "CONSOLIDADO_MENSUAL")
            {
                //para la consolidada de TOYOTAG
                iTipo = 2;
            }
            else
            {
                iTipo = 3;
            }

            string[] aAtributosF = {"iIdOrdenVenta","iIdFolioTransitorio","sTipoOrden","dTasaIva","sCuentaGastos","sAduana","sClaveAduana","sPedimento","sObservaciones",
                               "dTotalAjustado","sRefOperativa","sMetodoPago","sPeriodo","sMoneda","bDesglosarIva","sUsoCFDI"};
            //string sQyery = "EXEC  Pa_ConsultarOrdenVenOperacionV " + objOrdenVenta.iIdOrdenVenta + ";";
            //// se jecuta la consulta de la orden de venta 
            //objConexion.ejecutaRecuperaObjeto<OrdenVenta>(sQyery, aAtributosF, objOrdenVenta);
            //Generamos el SP
            string sRes = objConexion.generarSP("Pa_ConsultarOrdenVenOperacionV", 30);
            //Si el procedimiento se generó correctamente
            if (sRes == "1")
            {   //Agregamos parametros al sp
                objConexion.agregarParametroSP("@iIdOrdenVenta", System.Data.SqlDbType.VarChar, objOrdenVenta.iIdOrdenVenta.ToString());
                objConexion.agregarParametroSP("@iTipo", System.Data.SqlDbType.Int, iTipo.ToString());
                // se obtiene la informacion
                string srespuuuu = objConexion.ejecutarProcRecuperarObjeto<OrdenVenta>(aAtributosF, objOrdenVenta);
            }

            // se llenan los campos correspodintes a la OV para la creacion de la factura
            List<List<string>> lstAddendaInfo = new List<List<string>>() { };
            lstAddendaInfo.Add(new List<string>());
            List<string> lstItemsFiltro = new List<string>() { };
            objOrdenVenta.lstDatosAddenda = lstAddendaInfo;
            objOrdenVenta.sNombreSolicitante = "";
            objOrdenVenta.sCorreoSolicitante = "";
            objOrdenVenta.lstItemsFiltrado = lstItemsFiltro;
            objOrdenVenta.iTipoFiltrado = 0;

            // Cuando la Orden de Venta es tipo Gastos, Impuestos o Gastos Impuestos y 
            // no timbrada guarda la factura correspondiente en timbrador.
            if ((objOrdenVenta.sTipoOrden == "GI" || (objOrdenVenta.fn_VerificarEsGIConsultoria(objOrdenVenta.iIdOrdenVenta))) && !objOrdenVenta.fn_VerificarEsTimbrada(objOrdenVenta.iIdOrdenVenta))
            {
                objOrdenVenta.bRutaWS = true;
                // Generar proforma.
                objOrdenVenta.fn_CrearFacturaTimbrador(objOrdenVenta);
            }
            if (objOrdenVenta.iResultado == 1)
            {
                //// Validar el tamaño de la Orden de Venta, ya que SS solo puede procesar OV de menos de 2500 registros, 
                //// por lo cual se va a realizar la partición de los datos de la OV y 
                //// enseguida se realizara el envio de todas las Ordenes de Venta que se generen al dividir una OV.
                List<int> lstOrdenesEjecutar = objOrdenVenta.VerificarDividirOrdenVenta(objOrdenVenta.iIdOrdenVenta);
                // recorre la lista de las OV para ser enviadas a SUN 
                foreach (int iIdOrdenVenta in lstOrdenesEjecutar)
                {
                    objOrdenVenta = new OrdenVenta();
                    objOrdenVenta.iIdOrdenVenta = iIdOrdenVenta;
                    objOrdenVenta.lstDatosAddenda = lstAddendaInfo;
                    objOrdenVenta.sNombreSolicitante = "";
                    objOrdenVenta.sCorreoSolicitante = "";
                    objOrdenVenta.lstItemsFiltrado = lstItemsFiltro;
                    objOrdenVenta.iTipoFiltrado = 0;

                    // consulta la informacion de la orden de venta 
                    //Generamos el SP
                    sRes = objConexion.generarSP("Pa_ConsultarOrdenVenOperacionV", 30);
                    //Si el procedimiento se generó correctamente
                    if (sRes == "1")
                    {   //Agregamos parametros al sp
                        objConexion.agregarParametroSP("@iIdOrdenVenta", System.Data.SqlDbType.VarChar, objOrdenVenta.iIdOrdenVenta.ToString());
                        objConexion.agregarParametroSP("@iTipo", System.Data.SqlDbType.Int, iTipo.ToString());
                        // se obtiene la informacion
                        string srespuuuu = objConexion.ejecutarProcRecuperarObjeto<OrdenVenta>(aAtributosF, objOrdenVenta);
                    }

                    // Enviar todas las ordenes que se pudan generar.
                    objOrdenVenta.fn_EnviarASun(objOrdenVenta);
                   
                }
                // Si la Orden de Venta inicial no esta en el lista de envio, se indica esttus enviada ya que es una Orden de Venta Dividida.
                if (!lstOrdenesEjecutar.Contains(iIdOrdenVentaOriginal))
                {
                    objOrdenVenta.fn_ActualzarEstatusOrdenVenta(iIdOrdenVentaOriginal, 2);
                }
                // Verifica si se puede cerrar la Orden de venta aplicando el proceso para Ordenes de venta Gastos/Impuesto/Gastos Impuestos No timbradas.
                objOrdenVenta.fn_CerrarOrdenVenta(iIdOrdenVentaOriginal, objOrdenVenta.sTipoOrden, 1);
            }
            else
            {
                objOrdenVenta.iResultado = 0;
            }
        }
        catch(Exception ex) 
        {
            objOrdenVenta.iResultado = 0;
            objOrdenVenta.sMensaje = "Error inesperado: " + ex.Message;

        }
    }
    /// <summary>
    /// Esta funcion permite realizar la actualizacion de la informacion del Trafico de la referencia
    /// </summary>
    /// <param name="Factura"></param>
    /// <returns></returns>
    public bool fn_ActualizarDatosRef(FacturaOperacionV Factura)
    {
        // se crea la respuesta 
        bool Respuesta = false;
        try
        { 
            // se instancia el objeto de la consulta 
            Conexion objConexion = new Conexion();
            FolioTransitorio objFolioTransitorio = new FolioTransitorio();
            int iTipo = 0;
            string[] aAtributosF = { "iIdSubreferencia", "iIdCliente", "iIdFolioTransitorio", "iIdUsuario", "sConocimientoMaster", "sEmbarqueHouse", "fValorAduanas", "fPesoBruto", "sTransportista","fBultos",
            "sTalonAdjunto","sFechaPago","sDescripcionMercancia","sObservaciones","sClaseMercancia","fImpuestosPagados","sBarco","sPedido","sMarcaMercancia","iIdPlanta","sFacturasMercancia","sObservacionesG"};
            //Generamos el SP
            string sRes = objConexion.generarSP("pa_iniciarConsultaRafAddV", 30);
            //Si el procedimiento se generó correctamente
            if (sRes == "1")
            {   //Agregamos parametros al sp
                if (Factura.sTipoFolio == "NORMAL")
                {
                    iTipo = 1;
                    objConexion.agregarParametroSP("@sIdReferencia", System.Data.SqlDbType.VarChar, Factura.iIdReferencia.ToString());
                    objConexion.agregarParametroSP("@sRefOperativa", System.Data.SqlDbType.VarChar, "");
                }
                else if (Factura.sTipoFolio == "CONSOLIDADO_MENSUAL")
                {
                    //para la consolidada de TOYOTAG
                    iTipo = 2;
                    objConexion.agregarParametroSP("@sIdReferencia", System.Data.SqlDbType.VarChar, Factura.sIdSubreferencias.ToString());
                    objConexion.agregarParametroSP("@sRefOperativa", System.Data.SqlDbType.VarChar, Factura.sFolioTransitorio.ToString());
                }
                else
                {
                    //para la consolidada de TOYOTA SALES
                    iTipo = 3;
                    objConexion.agregarParametroSP("@sIdReferencia", System.Data.SqlDbType.VarChar, Factura.sIdSubreferencias.ToString());
                    objConexion.agregarParametroSP("@sRefOperativa", System.Data.SqlDbType.VarChar, Factura.sFolioTransitorio.ToString());
                }
                objConexion.agregarParametroSP("@iTipo", System.Data.SqlDbType.Int, iTipo.ToString());
                // se obtiene la informacion
               string srespuuuu= objConexion.ejecutarProcRecuperarObjeto(aAtributosF, objFolioTransitorio);
            }

            // Ejecutar metodo guardado
            objFolioTransitorio.fn_GuardarDatosFolioTransitorio(objFolioTransitorio);
            // regresa un valor boleano
            if (objFolioTransitorio.iResultado == 1)
            {
                Factura.sMensaje ="Error al guardar datos AddRef " +objFolioTransitorio.sMensaje;
                Respuesta = true;
            }
        }
        catch (Exception ex)
        {
            Factura.sMensaje = "Error inesperado al guardar datos AddRef "+ex.Message;
            Respuesta = false;
        }
        return Respuesta;
    }
    /// <summary>
    /// Esta función permite guardar el Log de el proceso de facturacion de operaciones virtuales
    /// </summary>
    /// <param name="Factura"></param>
    /// <param name="iEstatus"></param>
    /// <param name="INotificada"></param>
    public void fn_GuardarLogFacturaV(FacturaOperacionV Factura,int iEstatus, int INotificada=0)
    {
        try
        {
            Conexion oConexion = new Conexion();
            //Generamos el SP
            string sRes = oConexion.generarSP("pa_GuardarLogFacturaOpeV", 0);
            //Creamos arreglo para guardar resultado del store
            string[] sResOut;
            int tamano = Factura.sMensaje.Length;
            Factura.sMensaje = (Factura.sMensaje.Length > 250 ? Factura.sMensaje.Substring(0, 250) : Factura.sMensaje);
            //Si el procedimiento se generó correctamente
            if (sRes == "1")
            {
                //Agregamos parametros al sp
                oConexion.agregarParametroSP("@idSubReferencia", System.Data.SqlDbType.Int, Factura.iIdReferencia.ToString());
                oConexion.agregarParametroSP("@idOrdenVenta", System.Data.SqlDbType.Int, Factura.iIdOrdenVenta.ToString());
                oConexion.agregarParametroSP("@sObservacion", System.Data.SqlDbType.VarChar,Factura.sMensaje);
                oConexion.agregarParametroSP("@iEstatus", System.Data.SqlDbType.Int, iEstatus.ToString());
                oConexion.agregarParametroSP("@iNotificada", System.Data.SqlDbType.Int, INotificada.ToString());
                //Ejecutamos el procedimiento
                sResOut = oConexion.ejecutarProcOUTPUT_INT("@sResOut");
                if (sResOut[0] == "1")
                {
                    Factura.iResutado = 1;
                    Factura.sMensaje = "Se guardo el log correctamente";
                }
                else
                {
                    //Se retorna mensaje de error
                    Factura.iResutado = 0;
                    Factura.sMensaje = "Error al guardar el log correctamente";
                }
            }
        }
        catch (Exception ex)
        {
            //Atrapa excepcion
            Factura.iResutado = 1;
            Factura.sMensaje = "Error inesperado Log: "+ex.Message;
        }

    }
    /// <summary>
    /// Actualiza el estatus de la referencia para marcar que fue actualizada por el proceso de facturacion de operaciones virtuales
    /// </summary>
    /// <param name="Factura"></param>
    public void fn_ActualiarEstatusReferenciaV(FacturaOperacionV Factura)
    {
        try
        {
            Conexion oConexion = new Conexion();
            //Generamos el SP
            string sRes = oConexion.generarSP("pa_ActauliarEstatusOpV", 0);
            //Creamos arreglo para guardar resultado del store
            string[] sResOut;
            //Si el procedimiento se generó correctamente
            if (sRes == "1")
            {
                //Agregamos parametros al sp
                oConexion.agregarParametroSP("@iIdSubreferencia", System.Data.SqlDbType.Int, Factura.iIdReferencia.ToString());

                //Ejecutamos el procedimiento
                sResOut = oConexion.ejecutarProcOUTPUT_INT("@sResOut");
                if (sResOut[0] == "1")
                {
                    Factura.iResutado = 1;
                    Factura.sMensaje = "Se actualizo correctamente";
                }
                else
                {
                    //Se retorna mensaje de error
                    Factura.iResutado = 0;
                    Factura.sMensaje = "Error al guardar";
                }
            }
        }
        catch (Exception ex)
        {
            //Atrapa excepcion
            Factura.iResutado = 1;
            Factura.sMensaje = "Error inesperado " + ex.Message;
        }
    }
    /// <summary>
    /// Genera el correo de alerta de las facturas de operaciones virtuales
    /// </summary>
    /// <returns></returns>
    public bool fn_EnviarNotificacionCorreo()
    {
        //se crean lo ojetos a utilizar
        Conexion objConexion = new Conexion();
        List<Factura> lstFacturas = new List<Factura>();
        bool bRes;
        string dtFinal="";
        string sTabla="";
        // los stilos para las celdas de cada tipo 
        string alertEncabezado = "style='color:#fff ; background-color:#002060; border: 1px solid black; border-collapse: collapse;'";
        string alertContenido= "style='color:#000000 ; background-color:#fff; border: 1px solid black; border-collapse: collapse;'";
        try
        {
            //el array de los datos a optener en cada objeto
            string[] aAtributosF = { "iIdFacturaTimbrador", "iIdReferencia", "sFechaFactura", "sCuentaGastos", "sRefOperativa", "sCliente", "sPedimento", "dTotalFactura", "dTotalAnticipo", "dSaldoFactura", "sMoneda" };
            //Generamos el SP
            string sRes = objConexion.generarSP("pa_ConsultarNotificacionFOV", 20);
            //Si el procedimiento se generó correctamente
            if (sRes == "1")
            {
                // se obtiene la lista de FACTURAS
                sRes = objConexion.ejecutaProcRecuperaObjetoLista<Factura>(aAtributosF, lstFacturas); 
            }
            //se recorre la lista para agregar las filas de la tabla 
            foreach (Factura objFactura in lstFacturas)
            {
            sTabla += "<tr>  <th align=\"center\" " + alertContenido + ">" + objFactura.sFechaFactura + " </th>" +
                            "<th align=\"center\" " + alertContenido + ">" + objFactura.sCuentaGastos + " </th>" +
                            "<th align=\"center\" " + alertContenido + ">" + objFactura.sRefOperativa + " </th>" +
                            "<th align=\"center\" " + alertContenido + ">" + objFactura.sCliente + " </th>" +
                            "<th align=\"center\" " + alertContenido + ">" + objFactura.sPedimento + " </th>" +
                            "<th align=\"center\" " + alertContenido + ">$" + objFactura.dTotalFactura.ToString() + " </th>" +
                            "<th align=\"center\" " + alertContenido + ">$" + objFactura.dTotalAnticipo.ToString() + " </th>" +
                            "<th align=\"center\" " + alertContenido + ">$" + objFactura.dSaldoFactura.ToString() + " </th>" +
                            "<th align=\"center\" " + alertContenido + ">" + objFactura.sMoneda + " </th>" +
                       "</tr>";
            }
            // si existen datos se crea la tabla final con encabezados para ser enviada 
            if (lstFacturas.Count > 0)
            {
                dtFinal = "<table><tr>" +
                                           "<th " + alertEncabezado + ">FECHA FACTURA (ALTA)</th>" +
                                           "<th " + alertEncabezado + ">FACTURA</th>" +
                                           "<th " + alertEncabezado + ">REFERENCIA OPERATIVA</th>" +
                                           "<th " + alertEncabezado + ">CLIENTE CONTABLE</th>" +
                                           "<th " + alertEncabezado + ">PEDIMENTO</th>" +
                                           "<th " + alertEncabezado + ">TOTAL DE FACTURA (MONEDA TRANSACCION)</th>" +
                                           "<th " + alertEncabezado + ">ANTICIPO</th>" +
                                           "<th " + alertEncabezado + ">SALDO</th>" +
                                           "<th " + alertEncabezado + ">MONEDA (MXN-USD)</th>" +
                          "</tr>" + sTabla + "</table>";
                //se crea el objeto para los correos
                Email objCorreo = new Email("Facturas OPV");
                // se consultan los correos
                objCorreo.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.Normal);
                string [] lstCorreos= objConexion.ejecutarConsultaRegistroSimple("EXEC pa_ConsultarCorreoFacOPV");
                //Se agrega el destino
                objCorreo._AddCC(lstCorreos[1]);
                //Se agrega el mensaje
                objCorreo._AddBody(dtFinal);
                //Se adjunta el archivo
                string sRespuesta=objCorreo.sendMail();
                //si se envio el correo se cambian los estatus del log de las facturas
                if (sRespuesta == "1")
                {
                    foreach (Factura objFactura in lstFacturas)
                    {
                        FacturaOperacionV objFacturaActualizar = new FacturaOperacionV();
                        objFacturaActualizar.iIdReferencia = objFactura.iIdReferencia;
                        objFacturaActualizar.sMensaje = "Se notifico";
                        objFacturaActualizar.iIdOrdenVenta = objFactura.iIdFacturaTimbrador;
                        fn_GuardarLogFacturaV(objFacturaActualizar, 3,1);
                    }  
                }
            }
            bRes = true;
        }
        catch (Exception ex)
        {
            bRes = false;
        }
        return bRes;
    }
    /// <summary>
    /// valida si cuenta con complemento si es regresa un true es que no tiene Foliotransitorio
    /// </summary>
    /// <returns></returns>
    public bool fn_ValidarFolio(int iIdReferencia)
    {
        bool bRes = false;
        try { 
                //se crean lo ojetos a utilizar
                Conexion objConexion = new Conexion();
            FolioTransitorio objFolio = new FolioTransitorio();
                //el array de los datos a optener en cada objeto
                string[] aAtributosF = { "iIdFolioTransitorio" };
                //Generamos el SP
                string sRes = objConexion.generarSP("pa_OSConsultarValidaFolioTran", 0);
                //Si el procedimiento se generó correctamente
                if (sRes == "1")
                {   //Agregamos parametros al sp
                objConexion.agregarParametroSP("@iIdSubreferencia", System.Data.SqlDbType.Int, iIdReferencia.ToString());
                // se obtiene la lista de FACTURAS
                sRes = objConexion.ejecutarProcRecuperarObjeto<FolioTransitorio>(aAtributosF, objFolio);
                    if (sRes == "1")
                    {
                        if (objFolio.iIdFolioTransitorio != 0) {
                            bRes = false;
                        }
                        else
                        {
                            bRes = true;
                        }
                    }
                    else
                    {
                        bRes = false;
                    }
                }
                return bRes;
        }catch(Exception ex)
        {
            return bRes=false;
        }
    }
    /// <summary>
    /// Crea un folio transititorio de acuerdo al tipo de facturación(NORMAL y CONSOLIDADO)
    /// </summary>
    /// <param name="Factura"></param>
    public void fn_CrearFolioTransitorioOpeV(FacturaOperacionV Factura)
    {
        try
        {
            //Se crea instancia de Folio transitorio
            FolioTransitorio oFolio = new FolioTransitorio();
            bool bResValidacionFolio = true;
            string sMensajeConsolidado="";
            //Se asigna el folio
            oFolio.sFolioTransitorio = Factura.sFolioTransitorio;
            //Se agrega la subreferencia
            List<int> ltsRef = new List<int>();
            if (Factura.sTipoFolio == "NORMAL")
            {
                
                ltsRef.Add(Factura.iIdReferencia);
                oFolio.lstSubReferencias = ltsRef;
            }
            else
            {
                ltsRef=Factura.sIdSubreferencias.Split(',').Select(Int32.Parse).ToList(); ;
                oFolio.lstSubReferencias = ltsRef;
            }

            //Se agrega el id del tipo de factura
            oFolio.iIdTipoFactura = Factura.iIdTipoFactura;
            // NOTA:VALIDAR EN EL TIPO DE FACTURA SI ES NORMAL O CONSOLIDADA  PARA VALIDAR EL FOLIO 
            //Se obtiene el id del usuario
            string sIdUsuario = "1";

            //para validar que no este relacionada alguna referencia a un folio
            if (Factura.sTipoFolio == "NORMAL")
            {
                bResValidacionFolio = fn_ValidarFolio(Factura.iIdReferencia);
            }
            else
            {
                foreach (int idSub in  oFolio.lstSubReferencias) 
                {
                    if(fn_ValidarFolio(idSub) == false)
                    {
                        bResValidacionFolio = false;
                        sMensajeConsolidado += ("," + idSub);

                    }
                }

            }

            // se valida que no tenga un folio relacionado
            if (bResValidacionFolio)
            {
                //Se realiza el guardado
                oFolio.fn_InsertarActualizarFolio(oFolio, sIdUsuario);
            }
            else
            {
                oFolio.sMensaje = "La Referencia ya tiene Folio relacionado "+ sMensajeConsolidado;
                oFolio.iResultado = 0;
                oFolio.iIdFolioTransitorio = 0;
            }

            // se guarda el id del folio transitorio
            Factura.iIdFolioTransitorio = oFolio.iIdFolioTransitorio;

            if (oFolio.iResultado == 1)
            {
                oFolio.iIdCliente = Factura.iIdClienteSec;
                oFolio.fn_ActualizarCliente(oFolio);
                if (oFolio.iResultado != 1)
                {
                    oFolio.sMensaje = "Error al actualizar el Cliente";
                    oFolio.iResultado = 0;
                    oFolio.iIdFolioTransitorio = 0;
                }
            }
            
            Factura.iResutado = oFolio.iResultado;
            Factura.sMensaje = oFolio.sMensaje;
        }
        catch(Exception ex)
        {
            Factura.iResutado = 0;
            Factura.sMensaje="Error inesperado: "+ex.Message;
        }
    }
    /// <summary>
    /// Obtiene y agrega las tarifas correspondientes a las operaciones virtuales
    /// </summary>
    /// <param name="Factura"></param>
    public void fn_AgregarTarifa(FacturaOperacionV Factura) {

        try
        {
            List<Tarifa> lstTarifa = new List<Tarifa>();
            Conexion objConexion = new Conexion();
            FacturaOperacionV objFacturaTarifa = new FacturaOperacionV();
            int iTipoCon = 0;
            int iTerror = 0;
            string sMesanjeT = "";

            string[] aAtributosT = { "iIdSubReferencia", "dCantidad","iIdConfTarifa" };

            //Generamos el SP
            string sRes = objConexion.generarSP("pa_ConsultarTarifaOpeV", 30);
            //Si el procedimiento se generó correctamente
            if (sRes == "1")
            {
                //se valida que sea del tipo normal 
                if(Factura.sTipoFolio == "NORMAL")
                {
                    iTipoCon = 1;
                    objConexion.agregarParametroSP("@sIdSubreferencia", System.Data.SqlDbType.VarChar, Factura.iIdReferencia.ToString());
                }
                else if(Factura.sTipoFolio == "CONSOLIDADO_MENSUAL")
                {
                    //para el tipo consolidado (TOYOTA GUANAJUATO)
                    iTipoCon = 2;
                    objConexion.agregarParametroSP("@sIdSubreferencia", System.Data.SqlDbType.VarChar, Factura.sIdSubreferencias.ToString());
                }
                else
                {
                    //para el tipo consolidado (TOYOTA SALES)
                    iTipoCon = 3;
                    objConexion.agregarParametroSP("@sIdSubreferencia", System.Data.SqlDbType.VarChar, Factura.sIdSubreferencias.ToString());
                }

                objConexion.agregarParametroSP("@iTipo", System.Data.SqlDbType.Int, iTipoCon.ToString());

                // se obtiene la lista de FACTURAS
                objConexion.ejecutaProcRecuperaObjetoLista<Tarifa>(aAtributosT, lstTarifa);
            }
            foreach( Tarifa objTarifa in lstTarifa)
            {
                // Realizar el calculo
                objTarifa.fn_ObtenerSubTotal(objTarifa);
                if (objTarifa.iResultado == 1)
                {
                    objTarifa.fn_ObtenerIva(objTarifa);
                    if (objTarifa.iResultado == 1)
                    {
                        objTarifa.fn_ObtenerRetencion(objTarifa);
                        if (objTarifa.iResultado == 1)
                        {
                            objTarifa.fn_ObtenerTotal(objTarifa);
                            if (objTarifa.iResultado == 1)
                            {
                                // Asigna en base de datos
                                objTarifa.fn_AgregarTarifaReferencia(objTarifa);
                            }
                        }

                    }
                }
               
                if (objTarifa.iResultado==0)
                {
                    iTerror += 1;
                    sMesanjeT += objTarifa.sMensaje;
                }
            }
            if (iTerror > 0 || lstTarifa.Count==0)
            {
                Factura.iResutado = 0;
                Factura.sMensaje = "Error al generar las Tarifas "+ lstTarifa.Count.ToString()+" "+ sMesanjeT;

            }
           
            
        }
        catch (Exception ex){
            Factura.iResutado = 0;
            Factura.sMensaje = "Error inesperado al generar las Tarifas: "+ex.Message;
        }
    }
    /// <summary>
    /// genera ordenes de venta en pesos mexicanos 
    /// </summary>
    /// <param name="Factura"></param>
    public void fn_GenerarOrdenVenta(FacturaOperacionV Factura)
    {
        try
        {
            // se genera una lista para las OV de tipo GI y H
            List<OrdenVenta> lstOrdenesGenerar = new List<OrdenVenta>();
            List<string> lstTipoOrdenes = new List<string>(Factura.sTiposdeOrden.Split(','));
            int iErrorGardar = 0;
            Factura.sMensaje = "";

            // Generar las ordenes
            foreach (string sTipoOrden in lstTipoOrdenes)
            {
                // se instancia el objeto de la OV a generar
                OrdenVenta objOrdenVenta = new OrdenVenta();
                bool bDesglosarIva = true;

                //se agrega la informacion al objeto deacuerdo a los parametros por default
                objOrdenVenta.iIdFolioTransitorio = Factura.iIdFolioTransitorio;
                objOrdenVenta.sMoneda = "MXN";
                objOrdenVenta.dTipoCambio = Factura.dTipoCambio;
                objOrdenVenta.bDesglosarIva = bDesglosarIva;
                objOrdenVenta.iOficina = Factura.iIdOficina;
                objOrdenVenta.sTipoOrden = sTipoOrden;
                objOrdenVenta.sIdioma = "Español";
                objOrdenVenta.bTimbrada = false;
                objOrdenVenta.dIvaTimbrado = 0;

                // se agrega el objeto a la lista de OV para despues ser generadas
                lstOrdenesGenerar.Add(objOrdenVenta);
            }
            // si existen las ordenes de venta en lista procede a guardarlas 
            if (lstOrdenesGenerar.Count > 0)
            {
                // Se necesita verificar si se debe actualizar una orden que ya se ha generado,
                // Si hay alguna la recupera para posteriormente guardarla actualizada
                OrdenVenta objOrdenVentaDivididas = new OrdenVenta();
                objOrdenVentaDivididas.iIdFolioTransitorio = Factura.iIdFolioTransitorio;
                lstOrdenesGenerar.AddRange(objOrdenVentaDivididas.fn_GenerarDivididas(objOrdenVentaDivididas));

                // Instanciar clase de orden venta para generar
                OrdenVenta objOrdenGenerar = new OrdenVenta();

                // Asignar
                int idUser =(Factura.iIdUsuario==0? 1: Factura.iIdUsuario);
                bool bDividir = false;
                bool bDividirEspecial = false;

                //// Guardar estas ordenes en base de datos para luego ser generadas
                objOrdenGenerar.fn_GuardarOrdenes(lstOrdenesGenerar, bDividir, bDividirEspecial, idUser);

                // si existe un error regresa un -1
                if (objOrdenGenerar.iResultado == -1)
                {
                    Factura.sMensaje += "Error al Guardar OV " + objOrdenGenerar.sMensaje;
                    //Factura.fn_GuardarLogFacturaV(Factura, 2);
                    // se contabiliza el error
                    iErrorGardar += 1;
                }

            }
         
            if (iErrorGardar > 0)
            {
                Factura.iResutado = 0;
            }
        }catch(Exception ex)
        {
            Factura.iResutado = 0;
            Factura.sMensaje = "Error inesperado al Guardar Ordenes " + ex.Message;
            //Factura.fn_GuardarLogFacturaV(Factura, 2);
        }
    }
    /// <summary>
    /// Envia las ordenes de venta de una facturacion de operaciones virtuales a SUN
    /// </summary>
    /// <param name="Factura"></param>
    public void fn_EnviarOVSunOpeV(FacturaOperacionV Factura)
    {
        try {
            // se reliza la consulta de las ordenes de venta generadas 
            fn_CosultarOrdenVenta(Factura);

            if (Factura.iResutado == 1 && Factura.ltsIdOrdenVentas.Count>0)
            {
                //se valida si se debe enviar a sun
                if (Factura.bEnviarSun)
                {
                    // se recorre la lista de las ordenes de venta para ser enviadas a SUN
                    foreach (string sidOrdenV in Factura.ltsIdOrdenVentas)
                    {
                        // se instancia una clase de orden de venta para ser enviadas a SUN
                        OrdenVenta objOrdenVenta = new OrdenVenta();
                        objOrdenVenta.iIdOrdenVenta = int.Parse(sidOrdenV);
                        Factura.iIdOrdenVenta = objOrdenVenta.iIdOrdenVenta;
                        // se realiza el preenvio de las ordenes
                        objOrdenVenta.fn_PreEnviar(objOrdenVenta);

                        if (objOrdenVenta.iResultado == 1)
                        {
                            // Verificar si se puede enviar
                            objOrdenVenta.fn_VerificarEnvio(objOrdenVenta);
                            // Si ya se envio se regresa mensaje 
                            if (objOrdenVenta.bEnviar)
                            {
                                // en este punto ya se valido que se puede realizar el envio 
                                fn_EnviarSunV(objOrdenVenta, Factura.sTipoFolio);

                                if (objOrdenVenta.iResultado == 0)
                                {
                                    Factura.sMensaje = "Error al Enviar a SUN " + objOrdenVenta.sMensaje;
                                    Factura.fn_GuardarLogFacturaV(Factura, 2);
                                }
                                else
                                {
                                    Factura.sMensaje = "Enviada a SUN";
                                    fn_GuardarLogFacturaV(Factura, 1);
                                }
                            }
                            else
                            {
                                Factura.sMensaje = "Error al Verificar Envio " + objOrdenVenta.sMensaje;
                                Factura.fn_GuardarLogFacturaV(Factura, 2);
                            }
                        }
                        else
                        {
                            Factura.sMensaje = "Error al preenviar " + objOrdenVenta.sMensaje;
                            Factura.fn_GuardarLogFacturaV(Factura, 2);
                        }
                    }
                }
                else
                {
                    foreach(string sidOrdenV in Factura.ltsIdOrdenVentas)
                    {
                        // se instancia una clase de orden de venta para ser enviadas a SUN
                        OrdenVenta objOrdenVenta = new OrdenVenta();
                        objOrdenVenta.iIdOrdenVenta = int.Parse(sidOrdenV);
                        Factura.iIdOrdenVenta = objOrdenVenta.iIdOrdenVenta;
                        Conexion objConexion = new Conexion();
                        int iTipo = 0;
                        //validamos el tipo de consulta
                        if (Factura.sTipoFolio == "NORMAL")
                        {
                            iTipo = 1;
                        }
                        else if (Factura.sTipoFolio == "CONSOLIDADO_MENSUAL")
                        {
                            //para la consolidada de TOYOTAG
                            iTipo = 2;
                        }
                        else
                        {
                            iTipo = 3;
                        }
                        string[] aAtributosF = {"iIdOrdenVenta","iIdFolioTransitorio","sTipoOrden","dTasaIva","sCuentaGastos","sAduana","sClaveAduana","sPedimento","sObservaciones",
                               "dTotalAjustado","sRefOperativa","sMetodoPago","sPeriodo","sMoneda","bDesglosarIva","sUsoCFDI"};
                        //Generamos el SP
                        string sRes = objConexion.generarSP("Pa_ConsultarOrdenVenOperacionV", 30);
                        //Si el procedimiento se generó correctamente
                        if (sRes == "1")
                        {   //Agregamos parametros al sp
                            objConexion.agregarParametroSP("@iIdOrdenVenta", System.Data.SqlDbType.VarChar, objOrdenVenta.iIdOrdenVenta.ToString());
                            objConexion.agregarParametroSP("@iTipo", System.Data.SqlDbType.Int, iTipo.ToString());
                            // se obtiene la informacion
                            sRes = objConexion.ejecutarProcRecuperarObjeto<OrdenVenta>(aAtributosF, objOrdenVenta);
                        }
                        if (sRes == "1")
                        {
                            //Se actualiza la infromacion de la orden de venta
                            objOrdenVenta.fn_ActualizarCuentaOrden(objOrdenVenta);

                            if (objOrdenVenta.iResultado == 0)
                            {
                                Factura.sMensaje = "Error al actutualizar orden de venta: " + objOrdenVenta.sMensaje;
                                Factura.fn_GuardarLogFacturaV(Factura, 2);
                            }
                            else
                            {
                                Factura.sMensaje = "Se realio la orden deventa| no aplica envio a SUN";
                                fn_GuardarLogFacturaV(Factura, 1);
                            }
                        }
                        else
                        {
                            Factura.sMensaje = "Error al actutualizar orden de venta: " + objOrdenVenta.sMensaje;
                            Factura.fn_GuardarLogFacturaV(Factura, 2);
                        }
                    }
                }
            }
            else
            {
                Factura.sMensaje = "Error al consultar OV " + Factura.sMensaje;
                if (Factura.ltsIdOrdenVentas.Count == 0)
                {
                    Factura.sMensaje += " la consulta no encontro OV";
                }
                Factura.fn_GuardarLogFacturaV(Factura, 2);
            }
        }catch(Exception ex)
        {
            Factura.sMensaje = "Error inesperado al enviar a Sun: " + ex.Message;
            Factura.iResutado = 0;
            Factura.fn_GuardarLogFacturaV(Factura, 2);
        }

    }
    /// <summary>
    /// Realiza la facturación masiva de Honorarios
    /// </summary>
    /// <param name="ltFacturas"></param>
    #endregion

    #region Facturacion mesiva de honorarios
    public void fn_FacturaMasivaHonorarios(List<FacturaOperacionV>ltFacturas) {
        //recorre la lista para procesar las referencias
        foreach(FacturaOperacionV objFactura in ltFacturas)
        {
            try
            {
                //consulta siesta disponible para su facturacion
                objFactura.fn_ConsultarReferenciaListaFacturar(objFactura);
                //valida si se puede proceder a facturar
                if (objFactura.iIdReferencia != 0 && objFactura.iIdFolioTransitorio != 0 && objFactura.sMensaje == "")
                {
                    //se obiene el tipo de cambio
                    objFactura.dTipoCambio = objFactura.fn_ColsutarTipoCambio();
                    //objFactura.dTipoCambio = 17;

                    //se actualiza el cliente secundario del folio transitorio
                    FolioTransitorio objFolio = new FolioTransitorio();
                    objFolio.iIdFolioTransitorio = objFactura.iIdFolioTransitorio;
                    objFolio.iIdCliente = objFactura.iIdClienteSec;
                    //se actualiza cliente
                    objFolio.fn_ActualizarCliente(objFolio);
                    if (objFolio.iResultado == 1)
                    {
                        objFactura.fn_TarificarMasiva(objFactura);
                    }
                    else
                    {
                        objFactura.iResutado = 0;
                        objFactura.sMensaje = "Error al actualizar cliente en folio transitorio: " + objFolio.sMensaje;
                        objFactura.fn_GuardarLogFacturaMasiva(objFactura, 2);
                    }
                    //valida si hasta este punto todo esta bien
                    if (objFactura.iResutado == 1)
                    {
                        //genera la orden de venta 
                        fn_GenerarOrdenVenta(objFactura);

                        if (objFactura.iResutado == 1)
                        {
                            // se reliza la consulta de las ordenes de venta generadas 
                            fn_CosultarOrdenVenta(objFactura);

                            if (objFactura.iResutado == 1 && objFactura.ltsIdOrdenVentas.Count > 0)
                            {
                                // se recorre la lista de las ordenes de venta para ser enviadas a SUN
                                foreach (string sidOrdenV in objFactura.ltsIdOrdenVentas)
                                {
                                    // se instancia una clase de orden de venta para ser enviadas a SUN
                                    OrdenVenta objOrdenVenta = new OrdenVenta();
                                    objOrdenVenta.iIdOrdenVenta = int.Parse(sidOrdenV);
                                    objFactura.iIdOrdenVenta = objOrdenVenta.iIdOrdenVenta;
                                    // se realiza el preenvio de las ordenes
                                    objOrdenVenta.fn_PreEnviar(objOrdenVenta);

                                    if (objOrdenVenta.iResultado == 1)
                                    {
                                        // Verificar si se puede enviar
                                        objOrdenVenta.fn_VerificarEnvio(objOrdenVenta);
                                        // Si ya se envio se regresa mensaje 
                                        if (objOrdenVenta.bEnviar)
                                        {
                                            // en este punto ya se valido que se puede realizar el envio 
                                            fn_EnviarSunMasiva(objOrdenVenta);

                                            if (objOrdenVenta.iResultado == 0)
                                            {
                                                //en caso de error se guarda el log
                                                objFactura.sMensaje = "Error al Enviar a SUN " + objOrdenVenta.sMensaje;
                                                objFactura.fn_GuardarLogFacturaMasiva(objFactura, 2);
                                            }
                                            else
                                            {
                                                //todo bien se guarda el log
                                                objFactura.sMensaje = "Enviada a SUN";
                                                fn_GuardarLogFacturaMasiva(objFactura, 1);
                                            }
                                        }
                                        else
                                        {
                                            //en caso de error se guarda el log
                                            objFactura.sMensaje = "Error al Verificar Envio " + objOrdenVenta.sMensaje;
                                            objFactura.fn_GuardarLogFacturaMasiva(objFactura, 2);
                                        }
                                    }
                                    else
                                    {
                                        //en caso de error se guarda el log
                                        objFactura.sMensaje = "Error al preenviar " + objOrdenVenta.sMensaje;
                                        objFactura.fn_GuardarLogFacturaMasiva(objFactura, 2);
                                    }
                                }
                            }
                            else
                            {
                                objFactura.sMensaje = "Error al consultar OV " + objFactura.sMensaje;
                                if (objFactura.ltsIdOrdenVentas.Count == 0)
                                {
                                    objFactura.sMensaje += " la consulta no encontro OV";
                                }
                                //en caso de error se guarda el log
                                objFactura.fn_GuardarLogFacturaMasiva(objFactura, 2);
                            }
                        }
                        else
                        {
                            //en caso de error se guarda el log
                            objFactura.fn_GuardarLogFacturaMasiva(objFactura, 2);
                        }
                    }
                    else
                    {
                        //en caso de error se guarda el log
                        objFactura.fn_GuardarLogFacturaMasiva(objFactura, 2);
                    }
                }
                else
                {
                    //en caso de error se guarda el log
                    objFactura.fn_GuardarLogFacturaMasiva(objFactura, 2);
                }
            }catch(Exception ex)
            {
                //en caso de error se guarda el log
                objFactura.iResutado = 0;
                objFactura.sMensaje = "Error inesperado: " + ex.Message;
                objFactura.fn_GuardarLogFacturaMasiva(objFactura, 2);
            }
        }
    }
    /// <summary>
    /// Agrega las tarifas configuradas el sistema decuerdo al tipo de material y tipo de tarifa
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_TarificarMasiva(FacturaOperacionV objFactura)
    {
        //se crea un contador de errores
        int iError = 0;
        foreach (Tarifa objTarifa in objFactura.ltsTarifas)
        {
            try
            {
                //se crean los objetos a usar
                Conexion objConexion = new Conexion();
                FacturaOperacionV objFacturaTarifa = new FacturaOperacionV();

                //el arreglo con los atributos a recuperar
                string[] aAtributosT = { "iIdConfTarifa" };

                //Generamos el SP
                string sRes = objConexion.generarSP("pa_ObtenerTarifaFacturacion", 30);
                //Si el procedimiento se generó correctamente
                if (sRes == "1")
                {
                    objConexion.agregarParametroSP("@iIdReferencia", System.Data.SqlDbType.Int, objFactura.iIdReferencia.ToString());
                    objConexion.agregarParametroSP("@sTipoTarifa", System.Data.SqlDbType.VarChar, objTarifa.sConcepto);
                    objConexion.agregarParametroSP("@sTipoMaterial", System.Data.SqlDbType.VarChar, objTarifa.sMaterial);

                }
                objConexion.ejecutarProcRecuperarObjeto<Tarifa>(aAtributosT, objTarifa);

                //se valida si existe una onfiguracion
                if (objTarifa.iIdConfTarifa == 0)
                {
                    iError += 1;
                    objFactura.sMensaje += (objTarifa.sRefOperativa + " No se encontró la tarifa con la configuración: " + objTarifa.sConcepto + " " + objTarifa.sMaterial + ".");
                }
            }catch(Exception ex)
            {
                iError += 1;
                objFactura.sMensaje = "Error inesperado al buscar tarifa: " + ex.Message;
            }
        }
        try
        {
            //se valida si existe un error
            if (iError == 0)
            {
                //se recorre la lista para agregar las tarifas 
                foreach (Tarifa objTarifa in objFactura.ltsTarifas)
                {
                    objTarifa.iIdSubReferencia = objFactura.iIdReferencia;
                    // Realizar el calculo
                    objTarifa.fn_ObtenerSubTotal(objTarifa);
                    if (objTarifa.iResultado == 1)
                    {
                        objTarifa.fn_ObtenerIva(objTarifa);
                        if (objTarifa.iResultado == 1)
                        {
                            objTarifa.fn_ObtenerRetencion(objTarifa);
                            if (objTarifa.iResultado == 1)
                            {
                                objTarifa.fn_ObtenerTotal(objTarifa);
                                if (objTarifa.iResultado == 1)
                                {
                                    // Asigna en base de datos
                                    objTarifa.fn_AgregarTarifaReferencia(objTarifa);
                                }
                            }

                        }
                    }
                    //valida el resultado de agregar tarifa
                    if (objTarifa.iResultado == 0)
                    {
                        iError += 1;
                        objFactura.sMensaje += (objTarifa.sRefOperativa + " :" + objTarifa.sMensaje);
                    }
                }

                //se valida los errores
                if (iError == 0)
                {
                    objFactura.sMensaje = "Se agregaron las tarifas";
                    objFactura.iResutado = 1;
                }
                else
                {
                    objFactura.iResutado = 0;
                }

            }
            else
            {
                //reresa el error
                objFactura.iResutado = 0;

            }
        }catch(Exception ex)
        {
            //reresa el error
            objFactura.iResutado = 0;
            objFactura.sMensaje = "Error inesperado al tarificar: " + ex.Message;
        }
    }
    /// <summary>
    /// Obteiene la Referencia si esta lista para facturar por medio del proceso de facturación masiva
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_ConsultarReferenciaListaFacturar(FacturaOperacionV objFactura)
    {
        try
        {
            //se crean los objetos a usar
            Conexion objConexion = new Conexion();

            //el arreglo con los atributos a recuperar
            string[] aAtributos = { "iIdReferencia", "sMensaje", "iIdFolioTransitorio", "sTiposdeOrden", "iIdOficina", "iIdClienteSec" };

            //Generamos el SP
            string sRes = objConexion.generarSP("pa_ConsularFacturacionMasiva", 30);
            //Si el procedimiento se generó correctamente
            if (sRes == "1")
            {
                objConexion.agregarParametroSP("@sReferenciaOpe", System.Data.SqlDbType.VarChar, objFactura.sReferenciaOpe.ToString());

            }
            // se consulta si existe lista parafacturar
            objConexion.ejecutarProcRecuperarObjeto<FacturaOperacionV>(aAtributos, objFactura);

            if (objFactura.iIdReferencia == 0)
            {
                objFactura.iResutado = 0;
            }
        }catch(Exception ex)
        {
            objFactura.iResutado = 0;
            objFactura.sMensaje ="Eroor inesperado: "+ex.Message;
        }
    }
    /// <summary>
    /// Consulta el tipo de cambio del día
    /// </summary>
    /// <returns></returns>
    public double fn_ColsutarTipoCambio()
    {
        //se agrga la conexion
        ConexionMoneda obj_ConexionMon = new ConexionMoneda();
        double dTipocambiodia = 0;
        try
        {
            //se consulta
            string sQueryTipoCambio = "select top 1 CONVERT (decimal(5,3), isnull(ValorTipoCambio,1)) from caTIPOCAMBIO where  CONVERT(DATE,fecha) = CONVERT(DATE,GETDATE())";
            string[] sRespuestaTipoCambio = obj_ConexionMon.ejecutarConsultaRegistroSimple(sQueryTipoCambio);
            //se guarda el tipo de cambio del dia
            dTipocambiodia = double.Parse(sRespuestaTipoCambio[1]);
        }catch(Exception ex)
        {
            dTipocambiodia = 0;
        }

        return dTipocambiodia;
    }
    /// <summary>
    /// Envia a SUN las facturas del proceso de facturacion masiva
    /// </summary>
    /// <param name="objOrdenVenta"></param>
    public void fn_EnviarSunMasiva(OrdenVenta objOrdenVenta)
    {
        try
        {
            // se intancia el objeto para realizar la consulta de la orden de venta 
            Conexion objConexion = new Conexion();
            int iIdOrdenVentaOriginal = objOrdenVenta.iIdOrdenVenta;
           

            string[] aAtributosF = {"iIdOrdenVenta","iIdFolioTransitorio","sTipoOrden","dTasaIva","sCuentaGastos","sAduana","sClaveAduana","sPedimento","sObservaciones",
                               "dTotalAjustado","sRefOperativa","sMetodoPago","sPeriodo","sMoneda","bDesglosarIva","sUsoCFDI"};
            //Generamos el SP
            string sRes = objConexion.generarSP("Pa_ConsultarOrdenVentaFacMasiva", 30);
            //Si el procedimiento se generó correctamente
            if (sRes == "1")
            {   //Agregamos parametros al sp
                objConexion.agregarParametroSP("@iIdOrdenVenta", System.Data.SqlDbType.VarChar, objOrdenVenta.iIdOrdenVenta.ToString());
                // se obtiene la informacion
                string srespuuuu = objConexion.ejecutarProcRecuperarObjeto<OrdenVenta>(aAtributosF, objOrdenVenta);
            }

            // se llenan los campos correspodintes a la OV para la creacion de la factura
            List<List<string>> lstAddendaInfo = new List<List<string>>() { };
            lstAddendaInfo.Add(new List<string>());
            List<string> lstItemsFiltro = new List<string>() { };
            objOrdenVenta.lstDatosAddenda = lstAddendaInfo;
            objOrdenVenta.sNombreSolicitante = "";
            objOrdenVenta.sCorreoSolicitante = "";
            objOrdenVenta.lstItemsFiltrado = lstItemsFiltro;
            objOrdenVenta.iTipoFiltrado = 0;

            // Cuando la Orden de Venta es tipo Gastos, Impuestos o Gastos Impuestos y 
            // no timbrada guarda la factura correspondiente en timbrador.
            if ((objOrdenVenta.sTipoOrden == "GI" || (objOrdenVenta.fn_VerificarEsGIConsultoria(objOrdenVenta.iIdOrdenVenta))) && !objOrdenVenta.fn_VerificarEsTimbrada(objOrdenVenta.iIdOrdenVenta))
            {
                objOrdenVenta.bRutaWS = true;
                // Generar proforma.
                objOrdenVenta.fn_CrearFacturaTimbrador(objOrdenVenta);
            }
            if (objOrdenVenta.iResultado == 1)
            {
                //// Validar el tamaño de la Orden de Venta, ya que SS solo puede procesar OV de menos de 2500 registros, 
                //// por lo cual se va a realizar la partición de los datos de la OV y 
                //// enseguida se realizara el envio de todas las Ordenes de Venta que se generen al dividir una OV.
                List<int> lstOrdenesEjecutar = objOrdenVenta.VerificarDividirOrdenVenta(objOrdenVenta.iIdOrdenVenta);
                // recorre la lista de las OV para ser enviadas a SUN 
                foreach (int iIdOrdenVenta in lstOrdenesEjecutar)
                {
                    objOrdenVenta = new OrdenVenta();
                    objOrdenVenta.iIdOrdenVenta = iIdOrdenVenta;
                    objOrdenVenta.lstDatosAddenda = lstAddendaInfo;
                    objOrdenVenta.sNombreSolicitante = "";
                    objOrdenVenta.sCorreoSolicitante = "";
                    objOrdenVenta.lstItemsFiltrado = lstItemsFiltro;
                    objOrdenVenta.iTipoFiltrado = 0;

                    // consulta la informacion de la orden de venta 
                    //Generamos el SP
                    sRes = objConexion.generarSP("Pa_ConsultarOrdenVentaFacMasiva", 30);
                    //Si el procedimiento se generó correctamente
                    if (sRes == "1")
                    {   //Agregamos parametros al sp
                        objConexion.agregarParametroSP("@iIdOrdenVenta", System.Data.SqlDbType.VarChar, objOrdenVenta.iIdOrdenVenta.ToString());
                        // se obtiene la informacion
                        string srespuuuu = objConexion.ejecutarProcRecuperarObjeto<OrdenVenta>(aAtributosF, objOrdenVenta);
                    }

                    // Enviar todas las ordenes que se pudan generar.
                    objOrdenVenta.fn_EnviarASun(objOrdenVenta);

                }
                // Si la Orden de Venta inicial no esta en el lista de envio, se indica esttus enviada ya que es una Orden de Venta Dividida.
                if (!lstOrdenesEjecutar.Contains(iIdOrdenVentaOriginal))
                {
                    objOrdenVenta.fn_ActualzarEstatusOrdenVenta(iIdOrdenVentaOriginal, 2);
                }
                // Verifica si se puede cerrar la Orden de venta aplicando el proceso para Ordenes de venta Gastos/Impuesto/Gastos Impuestos No timbradas.
                objOrdenVenta.fn_CerrarOrdenVenta(iIdOrdenVentaOriginal, objOrdenVenta.sTipoOrden, 1);
            }
            else
            {
                objOrdenVenta.iResultado = 0;
            }
        }
        catch (Exception ex)
        {
            objOrdenVenta.iResultado = 0;
            objOrdenVenta.sMensaje = "Error inesperado: " + ex.Message;

        }
    }
    /// <summary>
    /// Guarda el log del proceso de faturación masiva 
    /// </summary>
    /// <param name="Factura"></param>
    /// <param name="iEstatus"></param>
    public void fn_GuardarLogFacturaMasiva(FacturaOperacionV Factura, int iEstatus)
    {
        try
        {
            Conexion oConexion = new Conexion();
            //Generamos el SP
            string sRes = oConexion.generarSP("pa_GuardarLogFacturacionMasiva", 0);
            //Creamos arreglo para guardar resultado del store
            string[] sResOut;
            int tamano = Factura.sMensaje.Length;
            Factura.sMensaje = (Factura.sMensaje.Length > 250 ? Factura.sMensaje.Substring(0, 250) : Factura.sMensaje);
            //Si el procedimiento se generó correctamente
            if (sRes == "1")
            {
                //Agregamos parametros al sp
                oConexion.agregarParametroSP("@idSubReferencia", System.Data.SqlDbType.Int, Factura.iIdReferencia.ToString());
                oConexion.agregarParametroSP("@sReferenciaOpe", System.Data.SqlDbType.VarChar, Factura.sReferenciaOpe);
                oConexion.agregarParametroSP("@idOrdenVenta", System.Data.SqlDbType.Int, Factura.iIdOrdenVenta.ToString());
                oConexion.agregarParametroSP("@sObservacion", System.Data.SqlDbType.VarChar, Factura.sMensaje);
                oConexion.agregarParametroSP("@iEstatus", System.Data.SqlDbType.Int, iEstatus.ToString());

                //Ejecutamos el procedimiento
                sResOut = oConexion.ejecutarProcOUTPUT_INT("@sResOut");
                if (sResOut[0] == "1")
                {
                    Factura.iResutado = 1;
                    Factura.sMensaje = "Se guardo el log correctamente";
                }
                else
                {
                    //Se retorna mensaje de error
                    Factura.iResutado = 0;
                    Factura.sMensaje = "Error al guardar el log correctamente";
                }
            }
        }
        catch (Exception ex)
        {
            //Atrapa excepcion
            Factura.iResutado = 1;
            Factura.sMensaje = "Error inesperado Log: " + ex.Message;
        }

    }
    #endregion
}
