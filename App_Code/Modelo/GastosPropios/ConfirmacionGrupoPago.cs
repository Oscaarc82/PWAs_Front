using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

/// <summary>
/// Descripción breve de ConfirmacionGrupoPago
/// </summary>
public class ConfirmacionGrupoPago
{
    #region VARIABLES
    // Variables de Respuesta.
    public int iIdResultado { set; get; }
    public string sMensaje { set; get; }

    // Variables de Objeto
    public string sIdGrupoPago { set; get; }
    public string sCveGrupo { set; get; }
    public string sTitGrupo { set; get; }
    public int iIdOrdenCompra { set; get; }
    public int iIdMotivoRechazo { set; get; }
    public string sDescripcion { set; get; }
    public string sRutaPDF { set; get; }
    public string sPDF { set; get; }

    #endregion
    public ConfirmacionGrupoPago()
	{
		//
		// TODO: Agregar aquí la lógica del constructor
		//
	}

    #region INICIO
    /// <summary>
    /// Método para mostrar la información de los grupos.
    /// </summary>
    /// <param name="objConfGrupoPago"></param>
    public void fn_MostrarGrupo(ConfirmacionGrupoPago objConfGrupoPago)
    {
        // Instancia Clase Conexión.
        Conexion objConexion = new Conexion();

        // Declara variables.
        string sQuery = "";
        string[] sIds = { };
        List<string> lstGrupos = new List<string>();
        bool bFist = true, bSecond = true;

        // Coloca Id´s en arreglo.
        sIds = sIdGrupoPago.Split(',');

        // Consulta para traer id´s de Grupo de Pago..
        sQuery = "select cveGrupoPago from tGrupoPago where idGrupoPago in (" + sIdGrupoPago + ")";
        lstGrupos = objConexion.ejecutarConsultaRegistroMultiples(sQuery);

        // Foreach para recorrer lista de id´s de Grupo.
        foreach (var sIdGrupo in lstGrupos)
        {
            if (bFist)
                bFist = false;
            else
            {
                if (bSecond)
                {
                    sCveGrupo += sIdGrupo;
                    bSecond = false;
                }
                else
                    sCveGrupo += "," + sIdGrupo;
            }
        }

        // Si solo es una, coloca título en singular.
        if (sIds.Length == 1)
        {
            sTitGrupo = "Grupo de Pago:";
        }
        else
        {
            sTitGrupo = "Grupos de Pago:";
        }
    }
    #endregion

    #region APROBAR O RECHAZAR ÓRDENES DE COMPRA
    /// <summary>
    /// Método para rechazar orden de compra, del grupo de pago.
    /// </summary>
    /// <param name="objConfGrpPago"></param>
    public void fn_RechazarOrdenCompra(ConfirmacionGrupoPago objConfGrpPago)
    {
        // Instancia clase Conexión.
        Conexion objConexion = new Conexion();

        // Declaración de variables.
        string sRespuesta = "";
        string[] aRespuesta = { };

        // Manda llamar procedimiento almacenado.
        sRespuesta = objConexion.generarSP("pa_RechazarOrdenCompra", 0);

        if (sRespuesta == "1")
        {
            try
            {
                // Se pasan parametros a procedimiento almacenado.
                objConexion.agregarParametroSP("@iIdOrdenCompra", SqlDbType.Int, iIdOrdenCompra.ToString());
                objConexion.agregarParametroSP("@iIdMotivoRechazo", SqlDbType.Int, iIdMotivoRechazo.ToString());
                objConexion.agregarParametroSP("@sDescripcion", SqlDbType.VarChar, sDescripcion);

                // Retorna variable desde BD.
                aRespuesta = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");

                if (aRespuesta[1] == "1")
                {
                    iIdResultado = 1;
                    sMensaje = "Orden de Compra rechazada correctamente.";
                }
                else
                {
                    iIdResultado = 2;
                    sMensaje = aRespuesta[0];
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
    /// Método para aprobar orden de compra.
    /// </summary>
    /// <param name="objConfGrpPago"></param>
    public void fn_AprobarOrdenCompra(ConfirmacionGrupoPago objConfGrpPago)
    {
        // Instancia clase conexión.
        Conexion objConexion = new Conexion();

        // Declaración de variables.
        string sRespuesta = "";
        string[] aRespuesta = { };

        // Manda llamar procedimiento almacenado.
        sRespuesta = objConexion.generarSP("pa_ReaprobarOrdenCompra", 0);

        if (sRespuesta == "1")
        {
            try
            {
                // Se pasan parametros a procedimiento almacenado.
                objConexion.agregarParametroSP("@iIdOrdenCompra", SqlDbType.Int, iIdOrdenCompra.ToString());

                // Retorna variable desde BD.
                aRespuesta = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");

                if (aRespuesta[1] == "1")
                {
                    iIdResultado = 1;
                    sMensaje = "Orden de Compra reaprobada correctamente.";
                }
                else
                {
                    iIdResultado = 2;
                    sMensaje = aRespuesta[0];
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
    #endregion

    #region PDF
    /// <summary>
    /// Método para mostrar PDF.
    /// </summary>
    /// <param name="objConfGrpPago"></param>
    public void fn_MostrarPDF(ConfirmacionGrupoPago objConfGrpPago) {
        // Instancias clases
        Conexion objConexion = new Conexion();

        // Declaración de variables.
        string sQuery = "";
        string[] sRespuesta = { };

        // Consulta para sacar la ruta del PDF.
        sQuery = "Select Distinct rutaPDF + nomPDF from tGrupoPago where idGrupoPago in (" + sIdGrupoPago + ")";
        sRespuesta = objConexion.ejecutarConsultaRegistroSimple(sQuery);

        // Ingresa ruta del PDF para mostrarlo.
        sRutaPDF = sRespuesta[1];
    }

    /// <summary>
    /// Método para actualizar PDF.
    /// </summary>
    /// <param name="objConfGrpPago"></param>
    public void fn_ActualizarPDF(ConfirmacionGrupoPago objConfGrpPago)
    {
        try
        {
            // Instancia Conexión.
            Conexion objConexion = new Conexion();

            // Declaración de variables.
            string sQuery = "";
            string[] sRespuesta = { };

            // Actualización de PDF en grupos de pago.
            sQuery = "Update tGrupoPago set nomPDF = '" + sPDF + ".pdf', rutaPDF = '" + sRutaPDF + "' where idGrupoPago in (" + sIdGrupoPago + ")";
            sRespuesta = objConexion.ejecutarConsultaRegistroSimple(sQuery);

            // Mensajes de Respuesta.
            if (sRespuesta[0] == "1")
            {
                iIdResultado = 1;
                sMensaje = "PDF actualizado correctamente.";
            }
            else
            {
                iIdResultado = 2;
                sMensaje = "El PDF no se actualizo correctamente.";
            }
        } catch(Exception ex) {
            iIdResultado = 0;
            sMensaje = "Ocurrio un error inesperado: " + ex.Message;
        }
    }
    #endregion

    #region ENVIAR GRUPO PAGO
    /// <summary>
    /// Método para enviar el grupo de pago.
    /// </summary>
    /// <param name="objConfGrpPago"></param>
    public void fn_EnviarGrupoPago(ConfirmacionGrupoPago objConfGrpPago)
    {
        // Instancia clase Conexión.
        Conexion objConexion = new Conexion();

        // Declaración de variables.
        string sRespuesta = "";
        string[] aRespuesta = { };

        // Manda llamar procedimiento almacenado.
        sRespuesta = objConexion.generarSP("pa_EnviarGrupoPago", 0);

        if (sRespuesta == "1")
        {
            try
            {
                // Se pasan parametros a procedimiento almacenado.
                objConexion.agregarParametroSP("@sIdGrupoPago", SqlDbType.VarChar, sIdGrupoPago);

                // Retorna variable desde BD.
                aRespuesta = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");

                if (aRespuesta[1] == "1")
                {
                    iIdResultado = 1;
                    sMensaje = "Grupo de Pago enviado correctamente.";
                }
                else
                {
                    iIdResultado = 2;
                    sMensaje = "Grupo de Pago no se envio: "+aRespuesta[0];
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
    #endregion
}