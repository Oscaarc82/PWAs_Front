using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using System.IO;

/// <summary>
/// Descripción breve de PolizaEgreso
/// </summary>
public class PolizaEgreso
{

    //Variables generales
    public int iResultado { get; set; }
    public string sMensaje { get; set; }
    public string sContenido { get; set; }
    public int iIdUsuario { get; set; }
   
    
    //variables 
    public int iIdSubReferencia { get; set; }
    public string sPatente { get; set; }
    public int iIdBanco { get; set; }
    public int iIdBeneficiario { get; set; }
    public int iIdRegistros { get; set; }
    public int iIdValue { get; set; }
    public int iIdBenenficiario { get; set; }
    public int iIdBancoEgreso { get; set; }
    public int iIdMoneda { get; set; }
    public int iIdTipoPago { get; set; }
    public int iIdTipoCheque { get; set; }
    public int iIdPolizaEgreso { get; set; }
    public string sFechaActual { get; set; }
    public string sWhere { get; set; }
    public int iIdDetalle { get; set; }
    public int iType { get; set; }
    public string sComentarios { get; set; }
    public string sMonto { get; set; }
    public float fTipoCambio { get; set; }
    public string sIdDetallePcc { get; set; }
    public int iSeleccion { get; set; }
    public string sRefOperativa { get; set; }    
    public string sFechaIn { get; set; }
    public string sFechaFin { get; set; }
    public int iIdCuenta { get; set; }
    public int iIdCliente { get; set; }
    public string sRefAdministrativa { get; set; }
    public string sPedimento { get; set; }
    public string sFechaPago { get; set; }
    public string sTipoOpe { get; set; }
    public int iIdTipoOperacion { get; set; }
    public int iPedimento { get; set; }
    public int iIdServicio { get; set; }
    public float fImporte { get; set; }
    public int iOpcion { get; set; }
    public int idServicio { get; set; }
    public string sIdPoliza { get; set; }
    public int iIdImpuesto { get; set; }
    public string sImporte { get; set; }
    public int iIdCuentaBeneficiario { get; set; }
    public int iIdDescripcion { get; set; }
    public int iIdCuentaIm { get; set; }
    public int iContador { get; set; }
    public int iValue { get; set; }
    public string sDatosPoliza { get; set; }
    public string sNumCuenta { get; set; }



    public PolizaEgreso() {}

    /// <summary>
    /// Método para obtener datos 
    /// </summary>
    /// <param name="objFactura"></param>
    public List<PolizaEgreso> fn_ObtenerDatos(PolizaEgreso objPolizaE)
    {
        //inicia lista
        List<PolizaEgreso> lDatos = new List<PolizaEgreso>();
        //agrega un objeto null en la primer posición 
        lDatos.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //Se declaran variables 

            //Se valida que información se obtendrá

            if (objPolizaE.iIdSubReferencia != 0)
            {
                //arreglo de columnas a consultar
                string[] aColumnas = new string[] { "sPatente" };
                //variable squery
                string sQuery = " SELECT patente as sPatente FROM tSubReferencia tsub inner join cPatente cp on tsub.idPatente = cp.idPatente " +
                                " where idSubReferencia = " + objPolizaE.iIdSubReferencia;
                //llena lista
                string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<PolizaEgreso>(sQuery, aColumnas, lDatos);
                //valida si la consulta se realiza correctamente
                if (sRespuesta == "1")
                {

                    //asigna respuesta
                    objPolizaE.iResultado = 1;
                    objPolizaE.sMensaje = "";
                    //agrega objeto a la lista 
                    lDatos[0] = objPolizaE;


                }
                else
                {
                    //asigna respuesta
                    objPolizaE.iResultado = 0;
                    objPolizaE.sMensaje = sRespuesta;
                    //agrega objeto a la lista 
                    lDatos[0] = objPolizaE;
                }

            }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objPolizaE.iResultado = 0;
            objPolizaE.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lDatos[0] = objPolizaE;
        }
        return lDatos;
    }


    /// <summary>
    /// Metodo para obtener las cuentas del banco 
    /// </summary>
    /// <param name="objPolizaEgreso"></param>
    public void fn_ObtenerCuentas(PolizaEgreso objPolizaEgreso)
    {
        string sQuery = " select  cdc.idDescripcionCuentaConcor, cdc.Descripcion from tProveedorCuentasBancarias tpcb inner join cDescripcionCuentaConcor cdc on tpcb.idProveedorCuentasBancarias = cdc.idProveedorCuentasBancarias where idBanco = " + objPolizaEgreso.iIdBanco;
        //Se crea la variable para almacenar datos
        DataSet dsDatosClientesContables;
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta la consulta para obtener los datos
        dsDatosClientesContables = objConexion.ejecutarConsultaRegistroMultiplesDataSet(sQuery, "numCuenta");
        //Se verifica que se tengan datos
        if (dsDatosClientesContables.Tables["numCuenta"].Rows.Count > 0)
        {
            //Se crea option vacío
            objPolizaEgreso.sContenido = "<option value=''></option>";
            //Se recorren los registros
            foreach (DataRow registro in dsDatosClientesContables.Tables["numCuenta"].Rows)
            {
                objPolizaEgreso.sContenido += "<option value='" + registro[0] + "'>" + registro[1] + "</option>";
            }
        }
    }
   /// <summary>
   /// metodo para seleccionar numero de cuenta segun la descripcion seleccionada
   /// </summary>
   /// <param name="objPolizaEgreso"></param>
    public void fn_obtenerCuentaBancaria(PolizaEgreso objPolizaEgreso)
    {
        string sQuery = " select  cdc.idProveedorCuentasBancarias from cDescripcionCuentaConcor cdc  where cdc.idDescripcionCuentaConcor = " + objPolizaEgreso.iIdDescripcion;
        
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta la consulta para obtener los datos
        string[] sResOut = new string[2];

        sResOut = objConexion.ejecutarConsultaRegistroSimple(sQuery);

        if (sResOut[0] == "1")
        {
            //Se obtiene el dato
            objPolizaEgreso.iIdCuenta = int.Parse(sResOut[1]);
            objPolizaEgreso.iResultado = 1;
        }
        else
        {
            objPolizaEgreso.iResultado = 0;
            objPolizaEgreso.sMensaje = sResOut[1];
        }

    }

    /// <summary>
    /// Metodo para obtener los bancos egreso del beneficiario 
    /// </summary>
    /// <param name="objPolizaEgreso"></param>
    public void fn_ObtenerBancoEgreso(PolizaEgreso objPolizaEgreso)
    {
        string sQuery = " select idBanco, nomBanco from cbanco  where idBanco in ( select idBanco from tproveedorCuentasbancarias where idProveedorCuentasBancarias = " + objPolizaEgreso.iIdCuentaBeneficiario + ")";
        //Se crea la variable para almacenar datos
        DataSet dsDatosBanco;
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta la consulta para obtener los datos
        dsDatosBanco = objConexion.ejecutarConsultaRegistroMultiplesDataSet(sQuery, "nomBanco");
        //Se verifica que se tengan datos
        if (dsDatosBanco.Tables["nomBanco"].Rows.Count > 0)
        {
            
            //Se crea option vacío
            objPolizaEgreso.sContenido = "<option value=''></option>";
            //Se recorren los registros
            foreach (DataRow registro in dsDatosBanco.Tables["nomBanco"].Rows)
            {
                if (dsDatosBanco.Tables["nomBanco"].Rows.Count == 1)
                {
                    objPolizaEgreso.iIdRegistros = 1;
                    string sValue = "" + registro[0] + "";
                    objPolizaEgreso.iIdValue = int.Parse(sValue);

                }

                objPolizaEgreso.sContenido += "<option value='" + registro[0] + "'>" + registro[1] + "</option>";
            }
        }

        
    }

    /// <summary>
    /// Método para guardar la poliza Egreso
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_GuardarPolizaEgreso(PolizaEgreso objPolizaEgreso)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarPolizaEgreso", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP 
                
                objConexion.agregarParametroSP("@iContador", SqlDbType.Int, objPolizaEgreso.iContador.ToString());
                objConexion.agregarParametroSP("@iIdMoneda", SqlDbType.Int, objPolizaEgreso.iIdMoneda.ToString());
                objConexion.agregarParametroSP("@fTipoCambio", SqlDbType.Float, objPolizaEgreso.fTipoCambio.ToString());
                objConexion.agregarParametroSP("@sComentarios", SqlDbType.VarChar, objPolizaEgreso.sComentarios);                
                objConexion.agregarParametroSP("@iIdUsuario", SqlDbType.Int, objPolizaEgreso.iIdUsuario.ToString());

                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@sResOut");
                if (sResOut[0] == "1")
                {

                    //Se retorna el mensaje de éxito
                    objPolizaEgreso.iResultado = 1;
                    objPolizaEgreso.sMensaje = "Póliza Egreso Guardada con éxito.";
                    objPolizaEgreso.iIdPolizaEgreso = int.Parse(sResOut[1]);

                    DateTime sFechaActual = DateTime.Today;
                    objPolizaEgreso.sFechaActual = sFechaActual.ToString("dd/MM/yyyy");
                }
                else
                {
                    //Se retorna el mensaje de error
                    objPolizaEgreso.iResultado = 0;
                    objPolizaEgreso.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objPolizaEgreso.iResultado = 0;
                objPolizaEgreso.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para seleccionar detalles PCC
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_SeleccionarDetalles(PolizaEgreso objPolizaEgreso)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        try
        {
            //Variable sQuery
            string sQuery = "";
            string sConsulta = ""; //CA
            //Variable para ejecutar Query
            string msg = "";
            string sDescripción = "";
            string sPagado = "";
            string sRefMatriz = "";


            //Se verifica que detalle se seleccionará
            if (objPolizaEgreso.iIdDetalle != 0)
            { //Se selecciona solo un detalle

                if (objPolizaEgreso.iType == 0) //CA
                {
                    // refMatriz es un contador por acceso al modulo, iIdSubReferencia es el contador se obtiene en la aplicacion
                    sConsulta = "select case when Seleccionado = 1 and iRefMatriz = " + objPolizaEgreso.iIdSubReferencia.ToString() + " then 1 else 0 end from tImpuesto where idImpuesto = " + objPolizaEgreso.iIdDetalle;

                    objPolizaEgreso.iIdSubReferencia = 0;
                }
                else
                {
                    sConsulta = "select case when Seleccionado = 0 and (iRefMatriz = 0 or iRefMatriz is null) then 1 else 0 end from tImpuesto where idImpuesto = " + objPolizaEgreso.iIdDetalle;

                } //CA

                string[] mensaje = objConexion.ejecutarConsultaRegistroSimple(sConsulta);

                if (mensaje[0] != "0")
                {
                    if (mensaje[1] == "1")//Si permite hacer acción.
                    {
                        //se valida si iIdSubReferencia es 0
                        if (objPolizaEgreso.iIdSubReferencia == 0)
                        {

                            sRefMatriz = "null";
                        }
                        else
                        {
                            sRefMatriz = objPolizaEgreso.iIdSubReferencia.ToString();
                        }

                        //sQuery para cambiar banderaPago
                        sQuery = " update tImpuesto set Seleccionado = " + objPolizaEgreso.iType + ", iRefMatriz = " + sRefMatriz + " where idImpuesto = " + objPolizaEgreso.iIdDetalle;

                        msg = objConexion.ejecutarComando(sQuery);
                        if (msg == "1")
                        {

                            //se remplaza | por , para mandar id de detalles 
                            string sIdDetallePcc = objPolizaEgreso.sIdDetallePcc.Replace("|", ",");
                            if (objPolizaEgreso.iType == 1)
                            {//se selecciona detalle
                                //Se obtiene monto 
                                sQuery = " select '$ ' + CONVERT(VARCHAR(100), convert(money, case when sum(Importe) is null then 0 else sum(Importe)  end  ), 1) " +
                                         " from tImpuesto where idImpuesto in ( " + sIdDetallePcc + objPolizaEgreso.iIdDetalle + ") ";
                            }
                            else
                            { //se deselecciona detalle

                                //Se quita ultimo caracter
                                sIdDetallePcc = sIdDetallePcc.Substring(0, sIdDetallePcc.Length - 1);

                                //Se genera un arreglo para quitar el elemento deseleccionado
                                string[] arridDetalle = sIdDetallePcc.Split(',');
                                string sDatosSelec = "";
                                //Se quita elemento de arreglo 
                                for (int i = 0; i < arridDetalle.Length; i++)
                                {
                                    if (arridDetalle[i] != objPolizaEgreso.iIdDetalle.ToString())
                                    {
                                        sDatosSelec += arridDetalle[i] + ",";
                                    }

                                }

                                //Se quita ultimo caracter
                                sDatosSelec = sDatosSelec.Substring(0, sDatosSelec.Length - 1);
                                //Se obtiene monto 
                                sQuery = " select '$ ' + CONVERT(VARCHAR(100), convert(money, case when sum(Importe) is null then 0 else sum(Importe)  end  ), 1) " +
                                         " from tImpuesto where idImpuesto in ( " + sDatosSelec + ") ";
                                if (sDatosSelec == "0")
                                {
                                    objPolizaEgreso.sIdDetallePcc = sDatosSelec + '|';
                                }
                                else
                                {
                                    objPolizaEgreso.sIdDetallePcc = sDatosSelec.Replace(",", "|") + "|";
                                }
                            }

                            string[] arrmsg = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                            if (arrmsg[0] == "1")
                            {
                                objPolizaEgreso.sMonto = arrmsg[1];
                                //Se retorna el mensaje de éxito
                                objPolizaEgreso.iResultado = 1;
                                if (objPolizaEgreso.iType == 1)
                                {
                                    objPolizaEgreso.sMensaje = "Detalle seleccionado con éxito";
                                }
                                else
                                {
                                    objPolizaEgreso.sMensaje = "Detalle deseleccionado con éxito";
                                }
                            }
                            else
                            {
                                objPolizaEgreso.iResultado = 0;
                                objPolizaEgreso.sMensaje = msg;
                            }
                        }
                        else
                        {
                            objPolizaEgreso.iResultado = 0;
                            objPolizaEgreso.sMensaje = msg;
                        }
                    }
                    else
                    {
                        objPolizaEgreso.iResultado = 2;
                        objPolizaEgreso.sMensaje = "Ya fue seleccionado para otra póliza.";
                    }
                }
                else
                {
                    objPolizaEgreso.iResultado = 0;
                    objPolizaEgreso.sMensaje = "Error al realizar consulta";
                }
            }
            else
            { /*Seleccionar varios detalles*/

                //Inicio lista
                List<PolizaEgreso> lPoliza = new List<PolizaEgreso>();
                //Agrega un objeto NULL en la primer posición.
                lPoliza.Add(null);

                //Instancia Conexion
                Conexion conex = new Conexion();

                //Arreglo que será consultado.
                string[] arrDetalles = new string[] { "iIdDetalle" };

                //
                string sWhere = objPolizaEgreso.sWhere.Replace("|", "'");
                //Consulta
                sQuery = "SELECT idImpuesto FROM v_ListaDetallePCC WHERE " + sWhere + "";


                //Llena la lista
                string sRespuesta = conex.ejecutaRecuperaObjetoLista(sQuery, arrDetalles, lPoliza);

                //Valida si la consulta se realiza correctamente.
                if (sRespuesta == "1")
                {
                    //Asigna respuesta
                    objPolizaEgreso.iResultado = 1;
                    objPolizaEgreso.sMensaje = "Consultado correctamente";
                    //Agrega objeto a la lista
                    lPoliza[0] = objPolizaEgreso;

                    string sIds = "0|";
                    int iSeleccionado = 0;
                    int iIdSubReferencia = objPolizaEgreso.iIdSubReferencia;

                    for (int j = 1; j < lPoliza.Count(); j++)
                    {

                        //Toma los valores que trae de la lista 
                        string sValor = lPoliza[j].iIdDetalle.ToString();
                        objPolizaEgreso.iIdDetalle = int.Parse(sValor);

                        if (objPolizaEgreso.iType == 0) //deselecciona
                        {
                            sConsulta = "select case when (Seleccionado = 1 and iRefMatriz = " + iIdSubReferencia.ToString() + ") or (Seleccionado = 0 and (iRefMatriz = 0 or iRefMatriz is null)) then 1 else 0 end from tImpuesto where idImpuesto = " + objPolizaEgreso.iIdDetalle;
                            objPolizaEgreso.iIdSubReferencia = 0;
                        }
                        else
                        {//SELECCIONA
                            sConsulta = "select case when Seleccionado = 0 and (iRefMatriz = 0 or iRefMatriz is null) or (Seleccionado = 1 and iRefMatriz = " + iIdSubReferencia.ToString() + ") then 1 else 0 end from tImpuesto where idImpuesto = " + objPolizaEgreso.iIdDetalle;
                           
                        }

                        string[] mensaje = objConexion.ejecutarConsultaRegistroSimple(sConsulta);

                        if (mensaje[0] != "0")
                        {
                            if (mensaje[1] == "1")//Si permite hacer acción.
                            {
                                
                                //se valida si iIdPoliza es 0
                                if (objPolizaEgreso.iIdSubReferencia == 0)
                                {

                                    sRefMatriz = "null";
                                }
                                else
                                {
                                    sRefMatriz = objPolizaEgreso.iIdSubReferencia.ToString();
                                }

                                //sQuery para cambiar banderaPago
                                sQuery = " update tImpuesto set Seleccionado = " + objPolizaEgreso.iType + ", iRefMatriz = " + sRefMatriz + " where idImpuesto = " + objPolizaEgreso.iIdDetalle;

                                msg = objConexion.ejecutarComando(sQuery);
                                if (msg == "1")
                                {

                                    //se remplaza | por , para mandar id de detalles 
                                    string sIdDetallePcc = objPolizaEgreso.sIdDetallePcc.Replace("|", ",");
                                   
                                    if (objPolizaEgreso.iType == 1)
                                    {//se selecciona detalle
                                        
                                        //concatena iddetalle de registros seleccionados
                                        sIds += objPolizaEgreso.iIdDetalle + "|";

                                        //se concatena total de detalles seleccionados
                                        iSeleccionado = iSeleccionado + 1;
                                        //Se obtiene monto 
                                        sQuery = "  select '$ ' + CONVERT(VARCHAR(100), convert(money, case when sum(Importe) is null then 0 else sum(Importe)  end  ), 1) " +
                                         " from tImpuesto where idImpuesto in ( " + sIdDetallePcc + objPolizaEgreso.iIdDetalle + ") ";
                                    }
                                    else
                                    { //se deselecciona detalle

                                        //se concatena total de detalles deseleccionados
                                        if (iSeleccionado != 0)
                                        {
                                            iSeleccionado = iSeleccionado - 1;
                                        }
                                        //Se quita ultimo caracter
                                        sIdDetallePcc = sIdDetallePcc.Substring(0, sIdDetallePcc.Length - 1);

                                        //Se genera un arreglo para quitar el elemento deseleccionado
                                        string[] arridDetalle = sIdDetallePcc.Split(',');
                                        string sDatosSelec = "";
                                        //Se quita elemento de arreglo 
                                        for (int i = 0; i < arridDetalle.Length; i++)
                                        {
                                            if (arridDetalle[i] != objPolizaEgreso.iIdDetalle.ToString())
                                            {
                                                sDatosSelec += arridDetalle[i] + ",";
                                            }

                                        }

                                        //Se quita ultimo caracter
                                        sDatosSelec = sDatosSelec.Substring(0, sDatosSelec.Length - 1);
                                        //Se obtiene monto 
                                        sQuery = " select '$ ' + CONVERT(VARCHAR(100), convert(money, case when sum(Importe) is null then 0 else sum(Importe)  end  ), 1) " +
                                                 " from tImpuesto where idImpuesto in (" + sDatosSelec + ") ";
                                        if (sDatosSelec == "0")
                                        {
                                            objPolizaEgreso.sIdDetallePcc = sDatosSelec + '|';
                                        }
                                        else
                                        {
                                            objPolizaEgreso.sIdDetallePcc = sDatosSelec.Replace(",", "|") + "|";
                                        }
                                    }

                                    string[] arrmsg = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                                    if (arrmsg[0] == "1")
                                    {
                                        //se concatenan valores a devolver
                                        objPolizaEgreso.sMonto = arrmsg[1];
                                        objPolizaEgreso.sIdDetallePcc = sIds;
                                        objPolizaEgreso.iSeleccion = iSeleccionado;

                                        //Se retorna el mensaje de éxito
                                        objPolizaEgreso.iResultado = 1;
                                        if (objPolizaEgreso.iType == 1)
                                        {
                                            objPolizaEgreso.sMensaje = "Detalle seleccionado con éxito";
                                        }
                                        else
                                        {
                                            objPolizaEgreso.sMensaje = "Detalle deseleccionado con éxito";
                                        }
                                    }
                                    else
                                    {
                                        objPolizaEgreso.iResultado = 0;
                                        objPolizaEgreso.sMensaje = msg;
                                    }
                                }
                                else
                                {
                                    objPolizaEgreso.iResultado = 0;
                                    objPolizaEgreso.sMensaje = msg;
                                }

                                /**/
                            }
                            else
                            {
                                objPolizaEgreso.iResultado = 2;
                                objPolizaEgreso.sMensaje = "Ya fue seleccionado.";
                            }
                        }
                        else
                        {
                            objPolizaEgreso.iResultado = 0;
                            objPolizaEgreso.sMensaje = "Error al realizar consulta";
                        }
                    }
                }
                else
                {
                    //Asigna respuesta
                    objPolizaEgreso.iResultado = 0;
                    objPolizaEgreso.sMensaje = sRespuesta;
                    //Agrega objeto a la lista
                    lPoliza[0] = objPolizaEgreso;
                }
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objPolizaEgreso.iResultado = 0;
            objPolizaEgreso.sMensaje = ex.Message;
        }
    }
    /// <summary>
    /// metodo para seleccionar varios impuestos
    /// </summary>
    /// <param name="objPolizaEgreso"></param>
    public void fn_SeleccionarMultiplesImpuestos(PolizaEgreso objPolizaEgreso)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        try
        {
            //Variable sQuery
            string sQuery = "";
            /*Seleccionar varios detalles*/
            // se cambia | por ' 
            objPolizaEgreso.sWhere = objPolizaEgreso.sWhere.Replace("|", "'");
            //Instancia Conexion
            Conexion ObjConexion = new Conexion();

            // se ponen en estatus de seleccion los impuestos seleccionados
            //sQuery para cambiar banderaPago
            //sQuery = " select idImpuesto from timpuesto where idPoliza is null  and idImpuesto in " +
            //            "( select idImpuesto  from v_listadetallePCC where (   " + objPolizaEgreso.sWhere +"))";
            // en el atributo iIdSubReferencia se guarda el id del usuario concatenado el 2
            sQuery = " update tImpuesto set Seleccionado = 1, iRefMatriz = " + objPolizaEgreso.iIdSubReferencia + " where idPoliza is null  and idImpuesto in " +
                        "( select idImpuesto  from v_listadetallePCC where (   " + objPolizaEgreso.sWhere +"))";
            string[] arrmsg = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (arrmsg[0] == "1")
            {
                //Se obtiene monto 
                sQuery = "  select '$ ' + CONVERT(VARCHAR(100), convert(money, case when sum(Importe) is null then 0 else sum(Importe)  end  ), 1) " +
                                 " from tImpuesto where idPoliza is null and idInstancia = 11  and iRefMatriz = " + objPolizaEgreso.iIdSubReferencia;
                // " from tImpuesto where idPoliza is null  and idImpuesto in " +
                //       " (select idImpuesto  from v_listadetallePCC where (   " + objPolizaEgreso.sWhere + "))";

                arrmsg = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                //se concatenan valores a devolver
                objPolizaEgreso.sMonto = arrmsg[1];
                // se regresa mensaje de exito
                objPolizaEgreso.sMensaje = "Detalle seleccionado con éxito";
                objPolizaEgreso.iResultado = 1;
            }
            else
            {
                objPolizaEgreso.iResultado = 0;
                objPolizaEgreso.sMensaje = arrmsg[0];
            }
           
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objPolizaEgreso.iResultado = 0;
            objPolizaEgreso.sMensaje = ex.Message;
        }
    }
    /// <summary>
    /// metodo para seleccionar solo un impuesto
    /// </summary>
    /// <param name="objPolizaEgreso"></param>
    public void fn_SeleccionarSimpleImpuesto(PolizaEgreso objPolizaEgreso)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        try
        {
            //Variable sQuery
            string sQuery = "";
            /*Seleccionarun solo detalle*/
            //Instancia Conexion
            Conexion ObjConexion = new Conexion();

            // se ponen en estatus de seleccion los impuestos seleccionados
            // en el atributo iIdSubReferencia se guarda el id del usuario concatenado el 2
            sQuery = " update tImpuesto set Seleccionado = 1, iRefMatriz = " + objPolizaEgreso.iContador + " where idImpuesto = " + objPolizaEgreso.iIdImpuesto;
            string[] arrmsg = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (arrmsg[0] == "1")
            {
                //Se obtiene monto 
                sQuery = "  select '$ ' + CONVERT(VARCHAR(100), convert(money, case when sum(Importe) is null then 0 else sum(Importe)  end  ), 1) " +
                                            " from tImpuesto where idPoliza is null and idInstancia = 11  and iRefMatriz = " + objPolizaEgreso.iContador;

                arrmsg = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                //se concatenan valores a devolver
                objPolizaEgreso.sMonto = arrmsg[1];
                // se regresa mensaje de exito
                objPolizaEgreso.sMensaje = "Detalle seleccionado con éxito";
                objPolizaEgreso.iResultado = 1;
            }
            else
            {
                objPolizaEgreso.iResultado = 0;
                objPolizaEgreso.sMensaje = arrmsg[0];
            }

        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objPolizaEgreso.iResultado = 0;
            objPolizaEgreso.sMensaje = ex.Message;
        }
    }
    /// <summary>
    /// metodo para quitar un impuesto simple
    /// </summary>
    /// <param name="objPolizaEgreso"></param>
    public void fn_QuitarSimpleImpuesto(PolizaEgreso objPolizaEgreso)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        try
        {
            //Variable sQuery
            string sQuery = "";
            /*Seleccionarun solo detalle*/
            //Instancia Conexion
            Conexion ObjConexion = new Conexion();

            // se ponen en estatus de seleccion los impuestos seleccionados
            // en el atributo iIdSubReferencia se guarda el id del usuario concatenado el 2
            sQuery = " update tImpuesto set Seleccionado = 0, iRefMatriz = null, idSubReferenciaN = null,SubreferenciaSeleccion = null  where idImpuesto = " + objPolizaEgreso.iIdImpuesto;
            string[] arrmsg = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (arrmsg[0] == "1")
            {
                //Se obtiene monto 
                sQuery = "  select '$ ' + CONVERT(VARCHAR(100), convert(money, case when sum(Importe) is null then 0 else sum(Importe)  end  ), 1) " +
                                            " from tImpuesto where idPoliza is null and idInstancia = 11  and iRefMatriz = " + objPolizaEgreso.iContador;

                arrmsg = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                //se concatenan valores a devolver
                objPolizaEgreso.sMonto = arrmsg[1];
                // se regresa mensaje de exito
                objPolizaEgreso.sMensaje = "Detalle deseleccionado con éxito";
                objPolizaEgreso.iResultado = 1;
            }
            else
            {
                objPolizaEgreso.iResultado = 0;
                objPolizaEgreso.sMensaje = arrmsg[0];
            }

        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objPolizaEgreso.iResultado = 0;
            objPolizaEgreso.sMensaje = ex.Message;
        }
    }
    /// <summary>
    /// Método para obtener datos 
    /// </summary>
    /// <param name="objFactura"></param>
    public List<PolizaEgreso> fn_ObtenerDatosPEM(PolizaEgreso objPolizaE)
    {
        //inicia lista
        List<PolizaEgreso> lDatos = new List<PolizaEgreso>();
        //agrega un objeto null en la primer posición 
        lDatos.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //Se declaran variables 

            //Se valida que información se obtendrá

            if (objPolizaE.iIdSubReferencia != 0)
            {
                //arreglo de columnas a consultar
                string[] aColumnas = new string[] { "sRefAdministrativa", "sRefOperativa", "sPatente", "iPedimento", "sPedimento", "sFechaPago", "iIdTipoOperacion", "sTipoOpe" };
                //variable squery
                string sQuery = " SELECT tsub.refAdministrativa AS sRefAdministrativa, tsub.refOperativa AS sRefOperativa, cp.patente AS sPatente, tp.idPedimento AS iPedimento, tsub.pedimento AS sPedimento, (CONVERT(varchar(15), tP.fechaPago, 103)) AS sFechaPago, cTO.idTipoOperacion AS iIdTipoOperacion, cTO.tipoOperacion AS sTipoOpe " +
                                " FROM tSubReferencia tsub inner join cPatente cp ON tsub.idPatente = cp.idPatente " +
                                " inner join tPedimento AS tP ON (tsub.pedimento = tp.pedimento and tsub.idAduana=tp.idAduana and tsub.idPatente = tp.idPatente)  inner join cTipoOperacion AS cTO ON cTO.idTipoOperacion = tsub.idTipoOperacion " +
                                " where tsub.idSubReferencia = " + objPolizaE.iIdSubReferencia;
                //llena lista
                string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<PolizaEgreso>(sQuery, aColumnas, lDatos);
                //valida si la consulta se realiza correctamente
                if (sRespuesta == "1")
                {
                    //asigna respuesta
                    objPolizaE.iResultado = 1;
                    objPolizaE.sMensaje = "Consultado correctamente";
                    //agrega objeto a la lista 
                    lDatos[0] = objPolizaE;
                }
                else
                {
                    //asigna respuesta
                    objPolizaE.iResultado = 0;
                    objPolizaE.sMensaje = sRespuesta;
                    //agrega objeto a la lista 
                    lDatos[0] = objPolizaE;
                }

            }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objPolizaE.iResultado = 0;
            objPolizaE.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lDatos[0] = objPolizaE;
        }
        return lDatos;
    }

    /// <summary>
    /// Método para guardar la poliza Egreso
    /// </summary>
    /// <param name="objPolizaE"></param>
    public void fn_GuardaPoliza(PolizaEgreso objPolizaE)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("[pa_GuardaPolizaEgresoManual]", 0, true);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objPolizaE.iIdCliente.ToString());
                objConexion.agregarParametroSP("@iIdCuentaBeneficiario", SqlDbType.Int, objPolizaE.iIdCuentaBeneficiario.ToString());
                objConexion.agregarParametroSP("@iIdBancoEgreso", SqlDbType.Int, objPolizaE.iIdBancoEgreso.ToString());
                objConexion.agregarParametroSP("@sFechaPago", SqlDbType.VarChar, objPolizaE.sFechaPago);
                objConexion.agregarParametroSP("@iIdUsuario", SqlDbType.Int, objPolizaE.iIdUsuario.ToString());
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objPolizaE.iIdSubReferencia.ToString()); 

                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
        
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objPolizaE.iResultado = 1;
                    objPolizaE.sMensaje = "Registro insertado con éxito.";
                    objPolizaE.sIdPoliza = sResOut[1];
                }
                else
                {
                    //Se retorna el mensaje de error
                    objPolizaE.iResultado = 0;
                    objPolizaE.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objPolizaE.iResultado = 0;
                objPolizaE.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para guardar conceptos de factura
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_GuardarImpuestos(PolizaEgreso objPolizaE)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("[pa_GuardaImpuestoPoliza]", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP  
                objConexion.agregarParametroSP("@idImpuesto", SqlDbType.Int, objPolizaE.iIdImpuesto.ToString());
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objPolizaE.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@sFechaPago", SqlDbType.VarChar, objPolizaE.sFechaPago);
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objPolizaE.iIdCliente.ToString());
                objConexion.agregarParametroSP("@iIdTipoOperacion", SqlDbType.Int, objPolizaE.iIdTipoOperacion.ToString());
                objConexion.agregarParametroSP("@iIdPedimento", SqlDbType.Int, objPolizaE.iPedimento.ToString());
                objConexion.agregarParametroSP("@iIdServicio", SqlDbType.Int, objPolizaE.iIdServicio.ToString());
                objConexion.agregarParametroSP("@fImporte", SqlDbType.Float, objPolizaE.fImporte.ToString());
                objConexion.agregarParametroSP("@iPoliza", SqlDbType.Int, objPolizaE.iIdPolizaEgreso.ToString());
                objConexion.agregarParametroSP("@iIdDescripcion", SqlDbType.Int, objPolizaE.iIdDescripcion.ToString());
                objConexion.agregarParametroSP("@iOpcion", SqlDbType.Int, objPolizaE.iOpcion.ToString());
                objConexion.agregarParametroSP("@iIdCuentaIm", SqlDbType.Int, objPolizaE.iIdCuentaIm.ToString());
                objConexion.agregarParametroSP("@iIdUsuario", SqlDbType.Int, objPolizaE.iIdUsuario.ToString());

                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@sResOut");
                if (sResOut[0] == "1")
                {
                    if (sResOut[1] == "2")
                    { // ya esxiste 

                        //Se retorna el mensaje de éxito
                        objPolizaE.iResultado = 2;
                        objPolizaE.sMensaje = "El impuesto ya existente para esta Póliza";
                    }
                    else if (sResOut[1] == "3")
                    {
                        //Se retorna el mensaje de éxito
                        objPolizaE.iResultado = 1;
                        objPolizaE.sMensaje = "Impuesto Eliminado con éxito.";
                    }
                    else if (sResOut[1] == "4")
                    {
                        //Se retorna el mensaje de éxito
                        objPolizaE.iResultado = 1;
                        objPolizaE.sMensaje = "Impuesto Actualizado con éxito.";
                    }
                    else
                    {
                        //Se retorna el mensaje de éxito
                        objPolizaE.iResultado = 1;
                        objPolizaE.sMensaje = "Impuesto Guardado con éxito.";
                        objPolizaE.iIdImpuesto = int.Parse(sResOut[1]);
                    }
                }
                else
                {
                    //Se retorna el mensaje de error
                    objPolizaE.iResultado = 0;
                    objPolizaE.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objPolizaE.iResultado = 0;
                objPolizaE.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para obtener datos 
    /// </summary>
    /// <param name="objPolizaE"></param>
    public List<PolizaEgreso> fn_RecuperaTotal(PolizaEgreso objPolizaE)
    {
        //inicia lista
        List<PolizaEgreso> lDatos = new List<PolizaEgreso>();
        //agrega un objeto null en la primer posición 
        lDatos.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();
            //Se declaran variables 

            //Se valida que información se obtendrá

            if (objPolizaE.sIdPoliza != "")
            {
                //arreglo de columnas a consultar
                string[] aColumnas = new string[] { "sImporte" };
                //variable squery
                string sQuery = " select '$ ' + CONVERT(VARCHAR(100), convert(money, case when sum(Importe) IS null then 0 else sum(Importe) end , 1)) AS sImporte from tImpuesto where idPoliza = " + objPolizaE.sIdPoliza;
                //llena lista
                string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<PolizaEgreso>(sQuery, aColumnas, lDatos);
                //valida si la consulta se realiza correctamente
                if (sRespuesta == "1")
                {
                    //asigna respuesta
                    objPolizaE.iResultado = 1;
                    objPolizaE.sMensaje = "Consultado correctamente";
                    //agrega objeto a la lista 
                    lDatos[0] = objPolizaE;
                }
                else
                {
                    //asigna respuesta
                    objPolizaE.iResultado = 0;
                    objPolizaE.sMensaje = sRespuesta;
                    //agrega objeto a la lista 
                    lDatos[0] = objPolizaE;
                }

            }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objPolizaE.iResultado = 0;
            objPolizaE.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lDatos[0] = objPolizaE;
        }
        return lDatos;
    }

    /// <summary>
    /// Método para enviar impuesto a SUN
    /// </summary>
    /// <param name="objFactura"></param>
    public void fn_EnviarImpuestoSUN(PolizaEgreso objPolizaE)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_EnviarImpuestoSUN", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP                
                objConexion.agregarParametroSP("@idPoliza", SqlDbType.Int, objPolizaE.iIdPolizaEgreso.ToString());
                objConexion.agregarParametroSP("@iIdUsuario", SqlDbType.Int, objPolizaE.iIdUsuario.ToString());
                
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    
                        //Se retorna el mensaje de éxito
                        objPolizaE.iResultado = 1;
                        objPolizaE.sMensaje = "Impuestos enviados con éxito";
                    
                }
                else
                {
                    //Se retorna el mensaje de error
                    objPolizaE.iResultado = 0;
                    objPolizaE.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objPolizaE.iResultado = 0;
                objPolizaE.sMensaje = ex.Message;
            }
        }
    }

    /// <summary>
    /// Método para deseleccionar 
    /// </summary>
    /// <param name="objPolizaEgreso"></param>
    public void fn_DeseleccionarImpuestosNoProcesados(PolizaEgreso objPolizaEgreso)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();

            //Se deseleccionan impuestos no procesados de este usuario y de la instancia de CC
            string sQueryI = "SELECT count(*) FROM tImpuesto where idPoliza is null  and idInstancia = 11 and Seleccionado = 1 and iRefMatriz = " + objPolizaEgreso.iContador;

            string[] mensaje = objConexion.ejecutarConsultaRegistroSimple(sQueryI);

            if (mensaje[0] != "0")
            {
                if (mensaje[1] != "0")//Se recorre arreglo para deseleccionarlos
                {                   
                        //se deseleccionan los registros 

                        string sQueryI2 = " update tImpuesto set Seleccionado = 0, iRefMatriz = null, idSubReferenciaN = null,SubreferenciaSeleccion = null where " +
                                            " idPoliza is null  and idInstancia = 11 and Seleccionado = 1 and iRefMatriz = " + objPolizaEgreso.iContador;

                        string msg2 = objConexion.ejecutarComando(sQueryI2);
                        if (msg2 == "1")
                        {
                            //asigna respuesta
                            objPolizaEgreso.iResultado = 1;
                            objPolizaEgreso.sMensaje = "Se deseleccionaron: "+ mensaje[1] + " impuestos no procesados" ;


                        }
                        else
                        {
                            //asigna respuesta
                            objPolizaEgreso.iResultado = 0;
                            objPolizaEgreso.sMensaje = "Error al consultar datos";

                        }                    
                }
                else
                {
                    //asigna respuesta
                    objPolizaEgreso.iResultado = 1;
                    objPolizaEgreso.sMensaje = "No hay impuestos para deseleccionar";

                }
            }


        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objPolizaEgreso.iResultado = 0;
            objPolizaEgreso.sMensaje = ex.Message;
        }



    }



    /// <summary>
    /// Método para guardar la poliza Egreso
    /// </summary>
    /// <param name="objPolizaE"></param>
    public void fn_creacionTab(PolizaEgreso objPolizaEgreso)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        try
        {
            // se asigna variable 
            string sUsuario = objPolizaEgreso.iContador.ToString();

            //Se consultan las referencias de  los impuestos seleccionados
            string sQueryI = " SELECT SUBSTRING ((SELECT STUFF ((SELECT DISTINCT convert(varchar(max),idSubreferencia) + ',' FROM tImpuesto where Estatus = 1 and Seleccionado = 1 and iRefMatriz = " + objPolizaEgreso.iContador +
                             " FOR xml path('')), 1, 0, '')), 1, Len((SELECT STUFF ((SELECT DISTINCT convert(varchar(max),idSubreferencia) + ',' FROM tImpuesto where Estatus = 1 and Seleccionado = 1 and iRefMatriz =" + objPolizaEgreso.iContador +
                             " FOR xml path('')), 1, 0, ''))) - 1 ) ";

            string[] mensaje = objConexion.ejecutarConsultaRegistroSimple(sQueryI);

            if (mensaje[0] != "0")
            {
                string sIdReferencias = mensaje[1];
                //se crea un arreglo con las referencias consultados 
                string[] arrIdReferencias = sIdReferencias.Split(',');

                int icontadorR = arrIdReferencias.Length;
                
                //asigna respuesta
                objPolizaEgreso.iResultado = 1;
                objPolizaEgreso.iContador = icontadorR;
                objPolizaEgreso.sRefAdministrativa = sIdReferencias;


















                ///*** creación de Tab **/

                //string sTab = " <div class='panel with-nav-tabs panel-default'> " +                
                //              " <div class='panel-heading heading-Azul' style='padding: 5px 15px;'> " + 
                //              " <ul class='nav nav-tabs tab-Azul' id='hlstTabs'>  "; 

                //string slstTabs = "";

                //string sTab2 = " </ul> " +
                //               " </div>" +       
                //               " <div class='panel-body'> " +
                //               " <div id='hdvContenedorGeneral' class='tab-content'>  ";

                //string sTabs = "";
          
                //string sTab3 = " </div> " +
                //              " </div> " +
                //              " </div> ";
                ////se recorre arreglo de referencias para crear tab por referencia
                //for (int i = 0; i < icontadorR; i++)
                //{
                //    /** se obtiene total de monto servicios por referencia **/
                //    string sQueryT = " SELECT '$ ' + CONVERT(VARCHAR(100), convert(money, case when sum(Importe) is null then 0 else sum(Importe)  end  ), 1) FROM tImpuesto where Estatus = 1 and Seleccionado = 1 and iRefMatriz = " + objPolizaEgreso.iContador + " and idSubreferencia =" + arrIdReferencias[i];

                //    string[] mensajeT = objConexion.ejecutarConsultaRegistroSimple(sQueryT);


                //    string sTotal = " $ 0.0";
                //    if (mensajeT[0] != "0")
                //    {
                //        sTotal = mensajeT[1];
                //    }

                //    /** se genera listado por cada tab**/

                //    ///Se instancia la clase
                //    Utilerias objUtilerias = new Utilerias();
                //    ///Se asignan los campos con filtro
                //    string[] arrColumnasFiltro = { };
                //    string[] arrColumnasSinFiltro2 = new string[11];

                //    //Se asignan los campos sin filtro
                //        arrColumnasSinFiltro2[0] = "Referencia Operativa";
                //        arrColumnasSinFiltro2[1] = "Pedimento";
                //        arrColumnasSinFiltro2[2] = "Cve Pedimento";
                //        arrColumnasSinFiltro2[3] = "Fecha Pago";
                //        arrColumnasSinFiltro2[4] = "Cliente";
                //        arrColumnasSinFiltro2[5] = "Servicio";
                //        arrColumnasSinFiltro2[6] = "Efectivo";
                //        arrColumnasSinFiltro2[7] = "Importe";
                //        arrColumnasSinFiltro2[8] = "Banco";
                //        arrColumnasSinFiltro2[9] = "Cuenta";
                //        arrColumnasSinFiltro2[10] = "Estatus";

                //        objUtilerias.arrColumnasSinFiltro = arrColumnasSinFiltro2;
                    
                //    ///Se pasan los parámetros
                //    objUtilerias.arrColumnasFiltro = arrColumnasFiltro;
                //    objUtilerias.sNombre = "htblImpuestosTab" + i.ToString();
                //    ///Se ejecuta el método para generar estructura de tabla
                //    objUtilerias.fn_GeneraEstructuraTabla(objUtilerias);

                //    string sTabla = objUtilerias.sContenido;


                //    /**********************************/

                //    /** se agrega lista de tabs **/
                //    if (i == 0)
                //    { // se agrega primer tab 

                //        slstTabs = " <li class='active' id='hliTab0'><a id='haTab0' data-toggle='tab' href='#hdvTab0'>Póliza 01 </a></li>  ";
                //    }
                //    else 
                //    { //se agregan demas tabs

                //        string sNoPoliza = "";
                //        int ino = i + 1;

                //        //se verifica si el numero de tab es de 0 a 9
                //        if (i < 10 && i > 0)
                //        {
                //            sNoPoliza = '0' + ino.ToString();
                //        }
                //        else
                //        {
                //            sNoPoliza = ino.ToString();
                //        }

                //        slstTabs += "<li id='hliTab" + i.ToString() + "'><a id='haTab" + i.ToString() + "' data-toggle='tab' href='#hdvTab" + i.ToString() + "'>Póliza " + sNoPoliza + " </a></li>";
                //    }


                //     /** se agrega tabs **/
                //    if (i == 0)
                //    { // se agrega primer tab   in active
                //        /** se agregan tabs **/
                //        sTabs += "<div id='hdvTab" + i.ToString() + "' class=' in active container-fluid tab-pane fade' style='height: auto !important;'>" +
                //               "<div class='container-fluid'>" +
                //               "<div class='row panel panel-default' id='hpnlGenerarPolizaE" + i.ToString() + "' runat='server'>      " +
                //                  " <form id='hfrmPrueba'></form>"+
                //                    "<form id='hfrmPolizaEgreso" + i.ToString() + "'>      " +
                //                         "<label class='hidden' id='hlbliIdSubReferenciaN" + i.ToString() + "' runat='server'></label> " +
                //                         "<label class='hidden' id='hlbliIdSubRefOperativa" + i.ToString() + "' runat='server'></label> " +
                //                         "<div class='row' style='padding-top: 10px;padding-left: 25px;'>  " +
                //                          "   <div class='col-lg-2 col-md-2 col-sm-6 col-xs-12 form-group'> " +
                //                          "        <div class='checkboxAzul contenedorAzul'> " +
                //                          "             <input type='radio' class='estiloRadioAnimadoAzul' name='hrbnReferencias" + i.ToString() + "' id='hrbn-3" + i.ToString() + "' checked='' value='3' onclick='fn_SeleccionarReferencia(3," + i.ToString() + ")'> " +
                //                         "              <label for='hrbn-3" + i.ToString() + "'>Ref Cobro</label> " +
                //                         "         </div> " +
                //                         "   </div> " +
                //                        "     <div class='col-lg-2 col-md-2 col-sm-6 col-xs-12 form-group'> " +
                //                        "          <div class='checkboxAzul contenedorAzul'> " +
                //                        "               <input type='radio' class='estiloRadioAnimadoAzul' name='hrbnReferencias" + i.ToString() + "' id='hrbn-1" + i.ToString() + "'  value='1' onclick='fn_SeleccionarReferencia(1," + i.ToString() + ")'> " +
                //                        "               <label for='hrbn-1" + i.ToString() + "'>Ref Matríz</label> " +
                //                        "           </div> " +
                //                         "    </div> " +
                //                        "     <div class='col-lg-2 col-md-2 col-sm-6 col-xs-12 form-group'> " +
                //                         "         <div class='checkboxAzul contenedorAzul'> " +
                //                         "              <input type='radio' class='estiloRadioAnimadoAzul' name='hrbnReferencias" + i.ToString() + "' id='hrbn-2" + i.ToString() + "' value='2' onclick='fn_SeleccionarReferencia(2," + i.ToString() + ")'> " +
                //                         "              <label for='hrbn-2" + i.ToString() + "'>Ref Operativa</label> " +
                //                         "         </div> " +
                //                         "    </div> " +
                //                         "   <!-- Inicio campo Referencia de Cobro --> " +
                //                         "   <div class='col-lg-2 col-md-2 col-sm-6 col-xs-12 form-group'> " +
                //                         "       <label class='form-label'>Referencia de Cobro:</label><br /> " +
                //                         "       <input type='text' id='htxtSubReferenciaN" + i.ToString() + "' name='htxtSubReferenciaN" + i.ToString() + "' class='input-sm form-control' runat='server' /> " +
                //                           "</div> " +
                //                          "  <!-- Fin campo Referencia de Cobro -->   " +
                //                          "   <!-- Inicio campo Beneficiario --> " +
                //                          "  <div class='col-lg-2 col-md-2 col-sm-6 col-xs-12 form-group'> " +
                //                          "      <label class='form-label'>Beneficiario:</label><br />            " +
                //                         "       <input type='text' id='txtBeneficiario" + i.ToString() + "' name='txtBeneficiario" + i.ToString() + "' value='Tesoreria de la Federación' class='input-sm form-control' disabled/> " +
                //                         "   </div> " +
                //                        "    <!-- Fin campo Beneficiario --> " +
                //                        "    <!-- Inicio campo Cuenta Contable --> " +
                //                        "    <div class='col-lg-2 col-md-2 col-sm-2 col-xs-9 form-group'> " +
                //                         "      <label class='form-label'>Cuenta Contable:</label><br /> " +
                //                         "      <input type='text' id='txtCuentaContable" + i.ToString() + "' name='txtCuentaContable" + i.ToString() + "' value='111021005' class='input-sm form-control' disabled/> " +
                //                         "   </div> " +
                //                        "    <!-- Fin campo Cuenta Contable-->    " +
                //                      "  </div> " +
                //                      "  <div class='row' style='padding-top: 10px;padding-left: 34px;'> " +
                //                       "      <!-- Inicio campo Fecha --> " +
                //                         "   <div class='col-lg-2 col-md-2 col-sm-2 col-xs-9 form-group'>   " +
                //                         "      <label class='form-label'>Fecha:</label><br />        " +
                //                         "      <input id='txtFechaPoliza" + i.ToString() + "' name='txtFechaPoliza" + i.ToString() + "' class='form-control input-sm' placeholder='mm/dd/yy' />      " +
                //                         "   </div> " +
                //                         "   <!-- Fin campo Fecha -->                     " +
                //                         "   <!-- Inicio campo Comentarios --> " +
                //                         "   <div class='col-lg-4 col-md-4 col-sm-4 col-xs-9 form-group' style='padding-right: 80px;'> " +
                //                         "      <label class='form-label'>Comentarios:</label><br /> " +
                //                         "      <input type='text' id='txtComentarios" + i.ToString() + "' name='txtComentarios" + i.ToString() + "' class='input-sm form-control' /> " +
                //                         "   </div> " +
                //                        "    <!-- Fin campo Comentarios  -->              " +
                //                      "       <!-- Inicio campo Moneda --> " +
                //                       "     <div class='col-lg-2 col-md-2 col-sm-2 col-xs-9 form-group'> " +
                //                       "        <label class='form-label'>Moneda:</label><br /> " +
                //                        "       <div id='hdvComboMoneda" + i.ToString() + "' runat='server'></div> " +
                //                       "     </div> " +
                //                        "    <!-- Fin campo Moneda  --> " +
                //                        "    <!-- Inicio campo Tipo Cambio --> " +
                //                        "     <div id='hbvTipoCambio" + i.ToString() + "' class='col-lg-2 col-md-2 col-sm-6 col-xs-12 form-group hidden'> " +
                //                        "        <label class='form-label'>Tipo Cambio:</label><br /> " +
                //                        "        <input type='text' id='txtTipoCambio" + i.ToString() + "' name='txtTipoCambio" + i.ToString() + "' class='input-sm form-control' /> " +
                //                        "    </div>    " +
                //                        "    <!-- Fin campo Tipo Cambio  -->  " +
                //                        "     <!-- Inicio campo Total --> " +
                //                        "    <div class='col-lg-2 col-md-2 col-sm-2 col-xs-9 form-group'> " +
                //                        "       <label class='form-label'>Total:</label><br /> " +
                //                         "      <label id='lblMontoTotal" + i.ToString() + "' class='form-label'>" + sTotal + "</label> " +
                //                         "   </div> " +
                //                          "  <!-- Fin campo Total  --> " +                                        
                //                     "   </div> " +
                //                 "   </form> " +
                //              "  </div> " +
                //              " <!-- Inicio contenedor lista Impuesto tab --> " +
                //              " <div id='hdvListadoImpuestos" + i.ToString() + "' class='container-fluid'> " +
                //              " <!-- Inicio lista facturas --> " +
                //              " <div class='row'> " +
                //              " <div id='hdvImpuestos" + i.ToString() + "' class='table-responsive' runat='server'>" + sTabla + "</div> " +
                //              " </div> " +
                //              " <!-- Inicio lista facturas --> " +
                //              " </div> " +
                //              " <!-- Fin contenedor lista Impuesto tab --> " +
                //               "</div> " +
                //               "<div class='container-fluid'>   " +
                //               "</div> " +
                //               "</div>";
                //    }
                //    else
                //    { //se agregan demas tabs

                //        /** se agregan tabs **/
                //        sTabs += "<div id='hdvTab" + i.ToString() + "' class='container-fluid tab-pane fade' style='height: auto !important;'>" +
                //               "<div class='container-fluid'>" +
                //               "<div class='row panel panel-default' id='hpnlGenerarPolizaE" + i.ToString() + "' runat='server'>      " +
                //                    "<form id='hfrmPolizaEgreso" + i.ToString() + "'>      " +
                //                         "<label class='hidden' id='hlbliIdSubReferenciaN" + i.ToString() + "' runat='server'></label> " +
                //                         "<label class='hidden' id='hlbliIdSubRefOperativa" + i.ToString() + "' runat='server'></label> " +
                //                         "<div class='row' style='padding-top: 10px;padding-left: 25px;'>  " +
                //                          "   <div class='col-lg-2 col-md-2 col-sm-6 col-xs-12 form-group'> " +
                //                          "        <div class='checkboxAzul contenedorAzul'> " +
                //                          "             <input type='radio' class='estiloRadioAnimadoAzul' name='hrbnReferencias" + i.ToString() + "' id='hrbn-3" + i.ToString() + "' checked='' value='3' onclick='fn_SeleccionarReferencia(3," + i.ToString() + ")'> " +
                //                         "              <label for='hrbn-3" + i.ToString() + "'>Ref Cobro</label> " +
                //                         "         </div> " +
                //                         "   </div> " +
                //                        "     <div class='col-lg-2 col-md-2 col-sm-6 col-xs-12 form-group'> " +
                //                        "          <div class='checkboxAzul contenedorAzul'> " +
                //                        "               <input type='radio' class='estiloRadioAnimadoAzul' name='hrbnReferencias" + i.ToString() + "' id='hrbn-1" + i.ToString() + "'  value='1' onclick='fn_SeleccionarReferencia(1," + i.ToString() + ")'> " +
                //                        "               <label for='hrbn-1" + i.ToString() + "'>Ref Matríz</label> " +
                //                        "           </div> " +
                //                         "    </div> " +
                //                        "     <div class='col-lg-2 col-md-2 col-sm-6 col-xs-12 form-group'> " +
                //                         "         <div class='checkboxAzul contenedorAzul'> " +
                //                         "              <input type='radio' class='estiloRadioAnimadoAzul' name='hrbnReferencias" + i.ToString() + "' id='hrbn-2" + i.ToString() + "' value='2' onclick='fn_SeleccionarReferencia(2," + i.ToString() + ")'> " +
                //                         "              <label for='hrbn-2" + i.ToString() + "'>Ref Operativa</label> " +
                //                         "         </div> " +
                //                         "    </div> " +
                //                         "   <!-- Inicio campo Referencia de Cobro --> " +
                //                         "   <div class='col-lg-2 col-md-2 col-sm-6 col-xs-12 form-group'> " +
                //                         "       <label class='form-label'>Referencia de Cobro:</label><br /> " +
                //                         "       <input type='text' id='htxtSubReferenciaN" + i.ToString() + "' name='htxtSubReferenciaN" + i.ToString() + "' class='input-sm form-control' runat='server' /> " +
                //                           "</div> " +
                //                          "  <!-- Fin campo Referencia de Cobro -->   " +
                //                          "   <!-- Inicio campo Beneficiario --> " +
                //                          "  <div class='col-lg-2 col-md-2 col-sm-6 col-xs-12 form-group'> " +
                //                          "      <label class='form-label'>Beneficiario:</label><br />            " +
                //                         "       <input type='text' id='txtBeneficiario" + i.ToString() + "' name='txtBeneficiario" + i.ToString() + "' value='Tesoreria de la Federación' class='input-sm form-control' disabled/> " +
                //                         "   </div> " +
                //                        "    <!-- Fin campo Beneficiario --> " +
                //                        "    <!-- Inicio campo Cuenta Contable --> " +
                //                        "    <div class='col-lg-2 col-md-2 col-sm-2 col-xs-9 form-group'> " +
                //                         "      <label class='form-label'>Cuenta Contable:</label><br /> " +
                //                         "      <input type='text' id='txtCuentaContable" + i.ToString() + "' name='txtCuentaContable" + i.ToString() + "' value='111021005' class='input-sm form-control' disabled/> " +
                //                         "   </div> " +
                //                        "    <!-- Fin campo Cuenta Contable-->    " +
                //                      "  </div> " +
                //                      "  <div class='row' style='padding-top: 10px;padding-left: 34px;'> " +
                //                       "      <!-- Inicio campo Fecha --> " +
                //                         "   <div class='col-lg-2 col-md-2 col-sm-2 col-xs-9 form-group'>   " +
                //                         "      <label class='form-label'>Fecha:</label><br />        " +
                //                         "      <input id='txtFechaPoliza" + i.ToString() + "' name='txtFechaPoliza" + i.ToString() + "' class='form-control input-sm' placeholder='mm/dd/yy' />      " +
                //                         "   </div> " +
                //                         "   <!-- Fin campo Fecha -->                     " +
                //                         "   <!-- Inicio campo Comentarios --> " +
                //                         "   <div class='col-lg-4 col-md-4 col-sm-4 col-xs-9 form-group' style='padding-right: 80px;'> " +
                //                         "      <label class='form-label'>Comentarios:</label><br /> " +
                //                         "      <input type='text' id='txtComentarios" + i.ToString() + "' name='txtComentarios" + i.ToString() + "' class='input-sm form-control' /> " +
                //                         "   </div> " +
                //                        "    <!-- Fin campo Comentarios  -->              " +
                //                      "       <!-- Inicio campo Moneda --> " +
                //                       "     <div class='col-lg-2 col-md-2 col-sm-2 col-xs-9 form-group'> " +
                //                       "        <label class='form-label'>Moneda:</label><br /> " +
                //                        "       <div id='hdvComboMoneda" + i.ToString() + "' runat='server'></div> " +
                //                       "     </div> " +
                //                        "    <!-- Fin campo Moneda  --> " +
                //                        "    <!-- Inicio campo Tipo Cambio --> " +
                //                        "     <div id='hbvTipoCambio" + i.ToString() + "' class='col-lg-2 col-md-2 col-sm-6 col-xs-12 form-group hidden'> " +
                //                        "        <label class='form-label'>Tipo Cambio:</label><br /> " +
                //                        "        <input type='text' id='txtTipoCambio" + i.ToString() + "' name='txtTipoCambio" + i.ToString() + "' class='input-sm form-control' /> " +
                //                        "    </div>    " +
                //                        "    <!-- Fin campo Tipo Cambio  -->  " +
                //                        "     <!-- Inicio campo Total --> " +
                //                        "    <div class='col-lg-2 col-md-2 col-sm-2 col-xs-9 form-group'> " +
                //                        "       <label class='form-label'>Total:</label><br /> " +
                //                         "      <label id='lblMontoTotal" + i.ToString() + "' class='form-label'>" + sTotal + "</label> " +
                //                         "   </div> " +
                //                          "  <!-- Fin campo Total  --> " +                                        
                //                     "   </div> " +
                //                 "   </form> " +
                //              "  </div> " +
                //              " <!-- Inicio contenedor lista Impuesto tab --> " +
                //              " <div id='hdvListadoImpuestos" + i.ToString() + "' class='container-fluid'> " +
                //              " <!-- Inicio lista facturas --> " +
                //              " <div class='row'> " +
                //              " <div id='hdvImpuestos" + i.ToString() + "' class='table-responsive' runat='server'>" + sTabla + "</div> " +
                //              " </div> " +
                //              " <!-- Inicio lista facturas --> " +
                //              " </div> " +
                //              " <!-- Fin contenedor lista Impuesto tab --> " +
                //               "</div> " +
                //               "<div class='container-fluid'>   " +
                //               "</div> " +
                //               "</div>";
                //    }

                //}



                //sTab = sTab + slstTabs + sTab2 + sTabs + sTab3;

                ////asigna respuesta
                //objPolizaEgreso.iResultado = 1;
                //objPolizaEgreso.sContenido = sTab;
                //objPolizaEgreso.iContador = icontadorR;
                //objPolizaEgreso.sRefAdministrativa = sIdReferencias;

            }
            else
            {
                //asigna respuesta
                objPolizaEgreso.iResultado = 0;
                objPolizaEgreso.sContenido = "";
                objPolizaEgreso.sMensaje = "Error al generar tab";
            }

            //Obtener el total
            //Se consultan las referencias de  los impuestos seleccionados
            sQueryI = " select '$ ' + CONVERT(VARCHAR(100), convert(money, case when sum(Importe) is null then 0 else sum(Importe)  end  ), 1) from tImpuesto  where " +
                     "(iRefMatriz = "+ sUsuario +" and Seleccionado = 1) AND idSubreferencia in  (" + objPolizaEgreso.sRefAdministrativa+") AND estatus = 1";

            mensaje = objConexion.ejecutarConsultaRegistroSimple(sQueryI);

            //Se valida si trae informacion la consulta
            if (mensaje[0] != "0")
            {
                objPolizaEgreso.sMonto = mensaje[1];
            }
            else
            {
                objPolizaEgreso.sMonto = "$ 0.00";
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objPolizaEgreso.iResultado = 0;
            objPolizaEgreso.sMensaje = ex.Message;
        }
    }


    /// <summary>
    /// Método para obtener datos 
    /// </summary>
    /// <param name="objFactura"></param>
    public List<PolizaEgreso> fn_SeleccionarReferencia(PolizaEgreso objPolizaE)
    {
        //inicia lista
        List<PolizaEgreso> lDatos = new List<PolizaEgreso>();
        //agrega un objeto null en la primer posición 
        lDatos.Add(null);
        try
        {
           
            //instancia conexión
            Conexion objConexion = new Conexion();
            
            //arreglo de columnas a consultar
            string[] aColumnas = new string[] { "iIdSubReferencia","sRefOperativa" };
            //variable squery

            string sQuery = "";

            if (objPolizaE.iValue == 1) //RefMatriz
            {
                sQuery = "select idReferencia,refOperativa from tReferencia where idReferencia = (select idReferencia from tSubReferencia where idsubreferencia = " + objPolizaE.iIdSubReferencia + ")";
            }
            else
            { //refOperativa
                sQuery = "select idSubReferencia,refOperativa from tSubReferencia where idsubreferencia =" + objPolizaE.iIdSubReferencia;
            }

            //llena lista
            string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<PolizaEgreso>(sQuery, aColumnas, lDatos);
            //valida si la consulta se realiza correctamente
            if (sRespuesta == "1")
            {
                
                //asigna respuesta
                objPolizaE.iResultado = 1;
                objPolizaE.sMensaje = "";
                //agrega objeto a la lista 
                lDatos[0] = objPolizaE;
                
            }
            else
            {
                //asigna respuesta
                objPolizaE.iResultado = 0;
                objPolizaE.sMensaje = sRespuesta;
                //agrega objeto a la lista 
                lDatos[0] = objPolizaE;
            }

        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objPolizaE.iResultado = 0;
            objPolizaE.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lDatos[0] = objPolizaE;
        }
        return lDatos;
    }
   /// <summary>
   /// se selecciona toda la referencia operativa
   /// </summary>
   /// <param name="objPolizaE"></param>
    public void fn_SeleccionarTodoRefOperativa(PolizaEgreso objPolizaE)
    {

        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        //Se valida si la referencia se puede asignar
        string sQuery = @"select count(ts.idSubReferencia) from tSubReferencia ts 
                        inner join tImpuesto ti on ts.idSubReferencia=ti.idSubreferencia
                        where ti.Estatus = 1 and ti.Seleccionado = 1 and ti.iRefMatriz="+ objPolizaE.iContador.ToString() + @"
                        and ts.idEstatusReferencia in(2,5,10,11,15) and ts.idTipoReferencia not in(39,40,41) ";
        //Se ejecuta la consulta
        string[] sRespuesta = objConexion.ejecutarConsultaRegistroSimple(sQuery);

        //Si el resultado es igual a 1 significa que si se puede actualizar
        if (int.Parse(sRespuesta[1]) >= 1)
        {

            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_SeleccionarRefOperativaImpuesto", 0);
            string[] sResOut = new string[2];
            if (sRes == "1")
            {
                try
                {
                    // se manda el id de usuario (concatenado con 2), puesto en idRefMatriz
                    //Se pasan los parametros del SP                
                    objConexion.agregarParametroSP("@idRefMatriz", SqlDbType.Int, objPolizaE.iContador.ToString());

                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[0] == "1")
                    {

                        //Se retorna el mensaje de éxito
                        objPolizaE.iResultado = 1;
                        objPolizaE.sMensaje = "Impuestos relacionados con exito";

                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objPolizaE.iResultado = 0;
                        objPolizaE.sMensaje = sResOut[0];
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objPolizaE.iResultado = 0;
                    objPolizaE.sMensaje = ex.Message;
                }
            }
        }
        else
        {
            //Se consulta el estatus de la referencia
            sQuery = @"select top 1 ce.nomEstatusReferencia from tSubReferencia ts 
                        inner join cEstatusReferencia ce on ce.idEstatusReferencia=ts.idEstatusReferencia
                        inner join tImpuesto ti on ts.idSubReferencia=ti.idSubreferencia
                        where ti.Estatus = 1 and ti.Seleccionado = 1 and ti.iRefMatriz="+ objPolizaE.iContador.ToString();
            //Se ejecuta la consulta
            sRespuesta = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            //Se retorna el mensaje de error
            objPolizaE.iResultado = 0;
            objPolizaE.sMensaje = "No se puede seleccionar la referencia operativa porque se encuentra en un estatus: "+sRespuesta[1];
        }
    }
    /// <summary>
    /// Método para obtener combo cuenta bancaria
    /// </summary>
    /// <param name="objPolizaEgreso"></param>
    public void fn_CrearComboCuentaBancaria(PolizaEgreso objPolizaEgreso)
    {
        //Consulta para obtener datos
        string sQuery = "select idProveedorCuentasBancarias, numCuenta from tProveedorCuentasBancarias "+

                                " where idBanco = " + objPolizaEgreso.iIdBanco + "  and idProveedorCuentasBancarias in (select distinct idProveedorCuentasBancarias from cDescripcionCuentaConcor)";
        //Se crea la variable para almacenar datos
        DataSet dsDatos;
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta la consulta para obtener los datos
        dsDatos = objConexion.ejecutarConsultaRegistroMultiplesDataSet(sQuery, "cuentaBancaria");
        //Se verifica que se tengan datos
        if (dsDatos.Tables["cuentaBancaria"].Rows.Count > 0)
        {
            //Se crea option vacío
            objPolizaEgreso.sContenido = "<option value=''></option>";
            //Se recorren los registros
            foreach (DataRow registro in dsDatos.Tables["cuentaBancaria"].Rows)
            {
               
                objPolizaEgreso.sContenido += "<option value='" + registro[0] + "'>" + registro[1] + "</option>";

            }
        }
    }
    /// <summary>
    /// proceso para eliminar poliza y enviar una nueva a SS
    /// </summary>
    /// <param name="objPoliza"></param>
    public void fn_EnviarPolizaSS(PolizaEgreso objPoliza)
    {
        ////Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_EnviarPolizaSUN", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP  
                objConexion.agregarParametroSP("@iIdPoliza", SqlDbType.Int, objPoliza.iIdPolizaEgreso.ToString());
                objConexion.agregarParametroSP("@iIdUsuario", SqlDbType.Int, objPoliza.iIdUsuario.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                if (sResOut[0] == "1")
                {
                    if (sResOut[1] != "0")
                    {
                        //Se retorna el mensaje de éxito
                        objPoliza.iResultado = 1;
                        objPoliza.sMensaje = "La poliza fue enviada con exito, con el numero de poliza : PO-"+sResOut[1]+"";
                       
                    }
                }
                else
                {
                    //Se retorna el mensaje de error
                    objPoliza.iResultado = 0;
                    objPoliza.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objPoliza.iResultado = 0;
                objPoliza.sMensaje = ex.Message;                
            }

        }        
    }
}