using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de Impuesto
/// </summary>
public class Impuesto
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
    public string sWhere { get; set; }
    public string sRefOperativa { get; set; }
    public string sFechaPago { get; set; }
    public string sCuentaBanco { get; set; }
    public int iIdCliente { get; set; }
    public int iIdTipoOperacion { get; set; }
    public int iIdPedimento { get; set; }
    public int iImporte { get; set; }
    public int iIdServico { get; set; }
    public int iIdInstancia { get; set; }
    public int iOpcion { get; set; }
    public int iIdImpuesto { get; set; }
    public string sPedimento { get; set; }

    public List<Traslado> lstTraslado { get; set; }

    public List<Retencion> lstRetencion { get; set; }
	public Impuesto()
	{
		//
		// TODO: Agregar aquí la lógica del constructor
		//
	}

    /// <summary>
    /// Método para obtener datos 
    /// </summary>
    /// <param name="objImpuesto"></param>
    public List<Impuesto> fn_ObtenerDatos(Impuesto objImpuesto)
    {
        //inicia lista
        List<Impuesto> lDatos = new List<Impuesto>();
        //agrega un objeto null en la primer posición 
        lDatos.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();

            //Se valida que información se obtendrá
            if (objImpuesto.iIdSubReferencia != 0)
            {
                //arreglo de columnas a consultar
                string[] aColumnas = new string[] { "sPatente" };
                //variable squery
                string sQuery = " SELECT patente as sPatente FROM tSubReferencia tsub inner join cPatente cp on tsub.idPatente = cp.idPatente " +
                                " where idSubReferencia = " + objImpuesto.iIdSubReferencia;
                //llena lista
                string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<Impuesto>(sQuery, aColumnas, lDatos);
                //valida si la consulta se realiza correctamente
                if (sRespuesta == "1")
                {
                    //asigna respuesta
                    objImpuesto.iResultado = 1;
                    objImpuesto.sMensaje = "Consultado correctamente";
                    //agrega objeto a la lista 
                    lDatos[0] = objImpuesto;
                }
                else
                {
                    //asigna respuesta
                    objImpuesto.iResultado = 0;
                    objImpuesto.sMensaje = sRespuesta;
                    //agrega objeto a la lista 
                    lDatos[0] = objImpuesto;
                }
            }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objImpuesto.iResultado = 0;
            objImpuesto.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lDatos[0] = objImpuesto;
        }
        return lDatos;
    }

    /// <summary>
    /// Metodo para obtener las cuentas del banco 
    /// </summary>
    /// <param name="objImpuesto"></param>
    public void fn_ObtenerCuentas(Impuesto objImpuesto)
    {
        string sQuery = " select  idProveedorCuentasBancarias, numCuenta from tProveedorCuentasBancarias where idBanco =" + objImpuesto.iIdBanco;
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
            objImpuesto.sContenido = "<option value=''></option>";
            //Se recorren los registros
            foreach (DataRow registro in dsDatosClientesContables.Tables["numCuenta"].Rows)
            {
                objImpuesto.sContenido += "<option value='" + registro[0] + "'>" + registro[1] + "</option>";
            }
        }
    }

    /// <summary>
    /// Método para guardar la poliza Egreso
    /// </summary>
    /// <param name="objImpuesto"></param>
    public void fn_GuardarImpuesto(Impuesto objImpuesto)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("[pa_GuardarImpuestos]", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objImpuesto.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@sFechaPago", SqlDbType.VarChar, objImpuesto.sFechaPago);
                objConexion.agregarParametroSP("@iIdBanco", SqlDbType.Int, objImpuesto.iIdBanco.ToString());
                objConexion.agregarParametroSP("@sCuentaBanco", SqlDbType.VarChar, objImpuesto.sCuentaBanco);
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objImpuesto.iIdCliente.ToString());
                objConexion.agregarParametroSP("@iIdTipoOperacion", SqlDbType.Int, objImpuesto.iIdTipoOperacion.ToString());
                objConexion.agregarParametroSP("@iIdPedimento", SqlDbType.Int, objImpuesto.iIdPedimento.ToString());
                objConexion.agregarParametroSP("@iIdServico", SqlDbType.Int, objImpuesto.iIdServico.ToString());
                objConexion.agregarParametroSP("@iImporte", SqlDbType.Int, objImpuesto.iImporte.ToString());
                objConexion.agregarParametroSP("@iIdInstancia", SqlDbType.Int, objImpuesto.iIdInstancia.ToString());
                objConexion.agregarParametroSP("@iOpcion", SqlDbType.Int, objImpuesto.iOpcion.ToString());
                objConexion.agregarParametroSP("@idImpuesto", SqlDbType.Int, objImpuesto.iIdImpuesto.ToString());

                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@sResOut");
                if (sResOut[1] == "1")
                {
                    if (objImpuesto.iOpcion == 1)
                    {
                        //Se retorna el mensaje de éxito
                        objImpuesto.iResultado = 1;
                        objImpuesto.sMensaje = "Impuesto Guardado con éxito.";
                    }
                    else if (objImpuesto.iOpcion == 2)
                    {
                        //Se retorna el mensaje de éxito
                        objImpuesto.iResultado = 1;
                        objImpuesto.sMensaje = "Impuesto Actualizado con éxito.";
                    }
                    else {
                        //Se retorna el mensaje de éxito
                        objImpuesto.iResultado = 1;
                        objImpuesto.sMensaje = "Impuesto Eliminado con éxito.";

                    }
                }
                else
                {
                    //Se retorna el mensaje de error
                    objImpuesto.iResultado = 0;
                    objImpuesto.sMensaje = sResOut[0];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objImpuesto.iResultado = 0;
                objImpuesto.sMensaje = ex.Message;
            }
        }
    }

    public void fn_obtenerDatosImpuestos(Impuesto objImpuesto) {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "iIdSubReferencia", "sRefOperativa", "sPatente", "sFechaPago", "iIdBanco", "sCuentaBanco", "iIdCliente", "iIdTipoOperacion", "iIdPedimento", "iIdServico", "iImporte", "iIdInstancia"};

        string sQuery = " select tI.idSubreferencia AS iIdSubReferencia, refOperativa AS sRefOperativa, " +
    " (SELECT patente FROM tSubReferencia tsub inner join cPatente cp on tsub.idPatente = cp.idPatente where tsub.idSubReferencia = tI.idSubreferencia) AS sPatente, " +
    " CONVERT (VARCHAR(10), tI.fechaPago, 101) AS sFechaPago, idBanco AS iIdBanco, (select idProveedorCuentasBancarias from tProveedorCuentasBancarias where numCuenta = tI.DesCuenta) AS sCuentaBanco, " +
    " idCliente AS iIdCliente, tI.idTipoOperacion AS iIdTipoOperacion, idPedimento AS iIdPedimento, idServicio AS iIdServico, Importe AS iImporte, idInstancia AS iIdInstancia " +
    "from tImpuesto as tI Inner join tSubReferencia as tS on ti.idSubreferencia = ts.idSubReferencia WHERE  idImpuesto = " + objImpuesto.iIdImpuesto;

        //Se ejecuta el método para obtener datos
        objConexion.ejecutaRecuperaObjeto<Impuesto>(sQuery, arrAtributos, objImpuesto);
    }

    /// <summary>
    /// Método para obtener datos 
    /// </summary>
    /// <param name="objImpuesto"></param>
    public List<Impuesto> fn_ObtenerDatosImpuestos(Impuesto objImpuesto)
    {
        //inicia lista
        List<Impuesto> lDatos = new List<Impuesto>();
        //agrega un objeto null en la primer posición 
        lDatos.Add(null);
        try
        {
            //instancia conexión
            Conexion objConexion = new Conexion();

            //arreglo de columnas a consultar
            string[] arrAtributos = { "iIdSubReferencia", "sRefOperativa", "sPatente", "sFechaPago", "iIdBanco", "sCuentaBanco", "iIdCliente", "iIdTipoOperacion", "iIdPedimento", "sPedimento", "iIdServico", "iImporte", "iIdInstancia" };

            string sQuery = " select tI.idSubreferencia AS iIdSubReferencia, refOperativa AS sRefOperativa, " +
                            " (SELECT patente FROM tSubReferencia tsub inner join cPatente cp on tsub.idPatente = cp.idPatente where tsub.idSubReferencia = tI.idSubreferencia) AS sPatente, " +
                            " CONVERT (VARCHAR(10), tI.fechaPago, 101) AS sFechaPago, idBanco AS iIdBanco, " +
                            " (select idProveedorCuentasBancarias from tProveedorCuentasBancarias where numCuenta = tI.DesCuenta) AS sCuentaBanco, " +
                            " idCliente AS iIdCliente, tI.idTipoOperacion AS iIdTipoOperacion, tI.idPedimento AS iIdPedimento, tP.pedimento AS sPedimento, idServicio AS iIdServico, Importe AS iImporte, idInstancia AS iIdInstancia " +
                            " from tImpuesto as tI Inner join tSubReferencia as tS on ti.idSubreferencia = ts.idSubReferencia Inner join tPedimento AS tP On tI.idPedimento = tP.idPedimento" +
                            " WHERE  idImpuesto = " + objImpuesto.iIdImpuesto;
            //llena lista
            string sRespuesta = objConexion.ejecutaRecuperaObjetoLista<Impuesto>(sQuery, arrAtributos, lDatos);
                //valida si la consulta se realiza correctamente
                if (sRespuesta == "1")
                {
                    //asigna respuesta
                    objImpuesto.iResultado = 1;
                    objImpuesto.sMensaje = "Consultado correctamente";
                    //agrega objeto a la lista 
                    lDatos[0] = objImpuesto;
                }
                else
                {
                    //asigna respuesta
                    objImpuesto.iResultado = 0;
                    objImpuesto.sMensaje = sRespuesta;
                    //agrega objeto a la lista 
                    lDatos[0] = objImpuesto;
                }
        }
        catch (Exception ex)
        {
            //atrapa la excepcion
            objImpuesto.iResultado = 0;
            objImpuesto.sMensaje = ex.Message.ToString();
            //agrega objeto a la lista 
            lDatos[0] = objImpuesto;
        }
        return lDatos;
    }

    /// <summary>
    /// Método para guardar el impuesto
    /// </summary>
    /// <param name="objImpuesto"></param>
    public void fn_AgregarImpuestoRefNoFacturable(Impuesto objImpuesto)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_AgregarImpuestoRefNoFacturable", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objImpuesto.iIdSubReferencia.ToString());
                objConexion.agregarParametroSP("@iIdImpuesto", SqlDbType.Int, objImpuesto.iIdImpuesto.ToString());
                objConexion.agregarParametroSP("@iIdUsuario", SqlDbType.Int, objImpuesto.iIdUsuario.ToString());
                    
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    objImpuesto.iResultado = 1;
                    objImpuesto.sMensaje = "Referencia relacionada con éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    objImpuesto.iResultado = 0;
                    objImpuesto.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objImpuesto.iResultado = 0;
                objImpuesto.sMensaje = ex.Message;
            }
        }
    }
    /// <summary>
    /// se asigna la referencia operativa al impuesto
    /// </summary>
    /// <param name="objImpuesto"></param>
    public void fn_AsignarRefOperativa(Impuesto objImpuesto)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();

            //Se valida si la referencia se puede asignar
            string sQuery = @"select count(ts.idSubReferencia) from tSubReferencia ts 
                            inner join tImpuesto ti on ts.idSubReferencia = ti.idSubreferencia
                            where ts.idEstatusReferencia in(2, 5, 10, 11, 15) and idTipoReferencia not in(39, 40, 41)
                            and ti.idImpuesto = "+objImpuesto.iIdImpuesto;
            //Se ejecuta la consulta
            string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);

            //Si el resultado es igual a 1 significa que si se puede actualizar
            if (int.Parse(sRes[1]) >= 1)
            {
                //se pone idSubreferencia en el idSubReferenciaN
                string sQueryI2 = " update tImpuesto set  idSubReferenciaN = idSubReferencia, SubreferenciaSeleccion = 1 where idImpuesto =  " + objImpuesto.iIdImpuesto + "";

                string msg2 = objConexion.ejecutarComando(sQueryI2);
                if (msg2 == "1")
                {
                    //asigna respuesta
                    objImpuesto.iResultado = 1;
                    objImpuesto.sMensaje = "Referencia Operativa asignada con éxito";
                }
                else
                {
                    //asigna respuesta
                    objImpuesto.iResultado = 0;
                    objImpuesto.sMensaje = "Error al consultar datos";
                }
            }
            else //Al no poder asignar a la referencia se muestra el error
            {
                //Se consulta el estatus de la referencia
                sQuery = @"select ce.nomEstatusReferencia from tSubReferencia ts 
                        inner join cEstatusReferencia ce on ce.idEstatusReferencia = ts.idEstatusReferencia
                        inner join tImpuesto ti on ts.idSubReferencia = ti.idSubreferencia
                        where ti.idImpuesto = "+objImpuesto.iIdImpuesto;
                //Se ejecuta la consulta
                sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                //asigna respuesta
                objImpuesto.iResultado = 0;
                objImpuesto.sMensaje = "No se puede asignar la referencia operativa porque se encuentra en un estatus: "+sRes[1]+", en su caso debe seleccionar la matriz o una referencia de cobro";
            }
        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objImpuesto.iResultado = 0;
            objImpuesto.sMensaje = ex.Message;
        }
    }
    /// <summary>
    /// se asigna la referencia matriz al impuesto
    /// </summary>
    /// <param name="objImpuesto"></param>
    public void fn_AsignarRefMatriz(Impuesto objImpuesto)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();

            //Se deselecciona la referencia matriz (idsubreferencia de la matriz)
            string sQuery = @"select 
                            case when((select count(1) from tSubReferencia ts inner join tReferencia tr on tr.idReferencia=ts.idReferencia 
			                            where ts.idReferencia=tsub.idReferencia and (tr.refAdministrativa=ts.refAdministrativa and tr.refOperativa=ts.refOperativa)
				                            and ts.idEstatusReferencia in(2,5,10,11,15) and ts.idTipoReferencia not in(39,40,41))>0)
                            then 
	                            (select top(1) ts.idSubReferencia from tSubReferencia ts inner join tReferencia tr on tr.idReferencia=ts.idReferencia 
			                            where ts.idReferencia=tsub.idReferencia and (tr.refAdministrativa=ts.refAdministrativa and tr.refOperativa=ts.refOperativa))
                            else 
	                            ti.idSubreferencia
                            end
                            from tImpuesto ti 
                            inner join tSubReferencia tsub on tsub.idSubReferencia=ti.idSubreferencia
                            where idImpuesto= " + objImpuesto.iIdImpuesto ;

            string[] mensaje = objConexion.ejecutarConsultaRegistroSimple(sQuery);


            if (mensaje[0] != "0")
            {
                //Se valida que la referencia se pueda asignar
                string sQuery2 = @"select count(ts.idSubReferencia) from tSubReferencia ts
                                where ts.idEstatusReferencia in(2,5,10,11,15) and ts.idTipoReferencia not in(39,40,41)
                                and ts.idSubReferencia="+mensaje[1];
                string[] sRespuesta = objConexion.ejecutarConsultaRegistroSimple(sQuery2);
                if (int.Parse(sRespuesta[1]) >= 1)
                {
                    //Se checa que no venga vacía
                    if (mensaje[1] != "")
                    {
                        // se actualiza impuesto en idSubrferenciaN
                        string sQueryI2 = " update tImpuesto set  idSubReferenciaN = " + mensaje[1] + ", SubreferenciaSeleccion = 2 where idImpuesto =  " + objImpuesto.iIdImpuesto + "";

                        string msg2 = objConexion.ejecutarComando(sQueryI2);
                        if (msg2 == "1")
                        {
                            //asigna respuesta
                            objImpuesto.iResultado = 1;
                            objImpuesto.sMensaje = "Referencia Matriz asignada con éxito"; 
                        }
                        else
                        {
                            //asigna respuesta
                            objImpuesto.iResultado = 0;
                            objImpuesto.sMensaje = "Error al actualizar a referencia matriz";
                        }

                    }
                    else
                    {
                        //asigna respuesta
                        objImpuesto.iResultado = 0;
                        objImpuesto.sMensaje = "el tipo de la Referencia Matriz no es valido ";
                    }
                }
                else
                {
                    //Al no poderse asignar se envia mensaje
                    //Se consulta el estatus de la referencia
                    sQuery2 = @"select top 1 ce.nomEstatusReferencia from tSubReferencia ts
                                inner join cEstatusReferencia ce on ce.idEstatusReferencia=ts.idEstatusReferencia
                                where ts.idSubReferencia=" + mensaje[1];
                    //Se ejecuta la consulta
                    sRespuesta = objConexion.ejecutarConsultaRegistroSimple(sQuery2);
                    //Se retorna el mensaje de error
                    objImpuesto.iResultado = 0;
                    objImpuesto.sMensaje = "No se puede seleccionar la referencia matriz porque se encuentra en un estatus: " + sRespuesta[1]+", en su caso debe selecionar una referencia de cobro";
                }
            }


        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objImpuesto.iResultado = 0;
            objImpuesto.sMensaje = ex.Message;
        }



    }
    
    /// <summary>
    /// se asigna la referencia operativa al impuesto
    /// </summary>
    /// <param name="objImpuesto"></param>
    public void fn_AsignarRefCobro(Impuesto objImpuesto)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();


            //se pone idSubreferencia en el idSubReferenciaN

            string sQueryI2 = " update tImpuesto set  idSubReferenciaN = "+objImpuesto.iIdSubReferencia+", SubreferenciaSeleccion = 3 where idImpuesto =  " + objImpuesto.iIdImpuesto + "";

            string msg2 = objConexion.ejecutarComando(sQueryI2);
            if (msg2 == "1")
            {
                //asigna respuesta
                objImpuesto.iResultado = 1;
                objImpuesto.sMensaje = "Referencia Cobro asignada con éxito"; ;


            }
            else
            {
                //asigna respuesta
                objImpuesto.iResultado = 0;
                objImpuesto.sMensaje = "Error al consultar datos";

            }



        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objImpuesto.iResultado = 0;
            objImpuesto.sMensaje = ex.Message;
        }



    }

}
 
 