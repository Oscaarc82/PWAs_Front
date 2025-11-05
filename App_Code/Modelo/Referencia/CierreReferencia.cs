using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

/// <summary>
/// Descripción breve de CierreReferencia
/// </summary>
public class CierreReferencia
{
    // Constructor.
    public CierreReferencia()
    {
    }
    // Variables Cierre Referencia.
    public int iIdAduana { set; get; }
    public int iIdCliente { set; get; }
    public int iIdReferencia { set; get; }
    public int iPedimento { set; get; }
    public string sUuid { set; get; }

    // Variables generales.
    public string sMensaje { set; get; }
    public int iResultado { set; get; }
    public string sContenido { get; set; }
    public int iIdUsuario { get; set; }

    /// <summary>
    /// Método para obtener combo cliente.
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_ComboCliente(CierreReferencia objCierreReferencia)
    {
        //Consulta para obtener datos
        string sQuery = "select tc.idCliente,tc.nomCliente from tClienteAduana tca inner join tCliente " +
                        " tc on tca.idCliente = tc.idCliente where idAduana = " + objCierreReferencia.iIdAduana.ToString();
        //Se crea la variable para almacenar datos
        DataSet dsDatos;
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta la consulta para obtener los datos
        dsDatos = objConexion.ejecutarConsultaRegistroMultiplesDataSet(sQuery, "cliente");
        //Se verifica que se tengan datos
        if (dsDatos.Tables["cliente"].Rows.Count > 0)
        {
            //Se crea option vacío
            objCierreReferencia.sContenido = "<option value=''></option>";
            //Se recorren los registros
            foreach (DataRow registro in dsDatos.Tables["cliente"].Rows)
            {
                objCierreReferencia.sContenido += "<option value='" + registro[0] + "'>" + registro[1] + "</option>";
            }
        }
    }

    /// <summary>
    /// Método para obtener combo referencia.
    /// </summary>
    /// <param name="objSolicitudTransferencia"></param>
    public void fn_ComboReferencia(CierreReferencia objCierreReferencia)
    {
        //Consulta para obtener datos
        string sQuery = "select tSR.idSubReferencia, tSR.refAdministrativa " +
                        " from tSubReferencia tSR inner join cAduana cA " +
                        " on tSR.idAduana = cA.idAduana Where cA.idAduana = " + objCierreReferencia.iIdAduana.ToString() +
                        " And tSR.idEstatusReferencia = 7";
        //Se crea la variable para almacenar datos
        DataSet dsDatos;
        //Se instancia la clase conexión
        Conexion objConexion = new Conexion();
        //Se ejecuta la consulta para obtener los datos
        dsDatos = objConexion.ejecutarConsultaRegistroMultiplesDataSet(sQuery, "referencia");
        //Se verifica que se tengan datos
        if (dsDatos.Tables["referencia"].Rows.Count > 0)
        {
            //Se crea option vacío
            objCierreReferencia.sContenido = "<option value=''></option>";
            //Se recorren los registros
            foreach (DataRow registro in dsDatos.Tables["referencia"].Rows)
            {
                objCierreReferencia.sContenido += "<option value='" + registro[0] + "'>" + registro[1] + "</option>";
            }
        }
    }

    /// <summary>
    /// Método para Guardar la Referencia de Cierre.
    /// </summary>
    /// <param name="objCierreReferencia"></param>
    public void GuardarRefCierre(CierreReferencia objCierreReferencia)
    {
        try
        {
            // Instancia Clase Conexión.
            Conexion objConexion = new Conexion();

            // Se verifica existencia de procedimiento almacenado para cierre referencia..
            string sRes = objConexion.generarSP("pa_AgregarCierreReferencia", 0);
            string[] sResOut = new string[2];
            if (sRes == "1")
            {
                try
                {
                    // Se pasan como parámetros los objetos de SolicitudTransferencia a Base de Datos.
                    objConexion.agregarParametroSP("@iIdAduana", SqlDbType.Int, objCierreReferencia.iIdAduana.ToString());
                    objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objCierreReferencia.iIdCliente.ToString());
                    objConexion.agregarParametroSP("@iPedimento", SqlDbType.Int, objCierreReferencia.iPedimento.ToString());
                    objConexion.agregarParametroSP("@iIdSubReferencia", SqlDbType.Int, objCierreReferencia.iIdReferencia.ToString());
                    objConexion.agregarParametroSP("@sUuid", SqlDbType.VarChar, objCierreReferencia.sUuid);
                    objConexion.agregarParametroSP("@sIdUsuario", SqlDbType.Int, objCierreReferencia.iIdUsuario.ToString());

                    // Se trae resultado de BD
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[1] == "1")
                    {
                        objCierreReferencia.iResultado = 1;
                        objCierreReferencia.sMensaje = "Se ha realizado el Cierre de Referencia correctamente.";
                    } 
                    else if(sResOut[1] == "2") {
                        objCierreReferencia.iResultado = 2;
                        objCierreReferencia.sMensaje = "El folio de pedimento no corresponde a la referencia.";
                    }
                    else if (sResOut[1] == "3")
                    {
                        objCierreReferencia.iResultado = 2;
                        objCierreReferencia.sMensaje = "El uuid ya existe, favor de ingresar uno nuevo.";
                    }
                    else
                    {
                        objCierreReferencia.iResultado = 0;
                        objCierreReferencia.sMensaje = "Error en la carga: " + sResOut[1];
                    }

                }
                catch (Exception ex)
                {
                    objCierreReferencia.sMensaje = ex.Message.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            objCierreReferencia.sMensaje = ex.Message.ToString();
        }
    }
}