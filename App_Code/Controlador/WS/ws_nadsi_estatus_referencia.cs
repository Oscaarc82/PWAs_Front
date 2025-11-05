using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;

/// <summary>
/// Descripción breve de ws_nadsi_estatus_referencia
/// </summary>
[WebService(Namespace = "http://microsoft.com/webservices/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
// [System.Web.Script.Services.ScriptService]
public class ws_nadsi_estatus_referencia : System.Web.Services.WebService {

    public ws_nadsi_estatus_referencia () {

        //Elimine la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }

    [WebMethod]
    /// <summary>
    /// Metodo para modificar estatus segun NAD Contabilidad
    /// </summary>
    public string fn_ModificarEstatusReferencia()
    {
        // se instancia el objeto NadContabilidad
        NadContabilidad.NADContabilidad objNadConta = new NadContabilidad.NADContabilidad();
        NadContabilidad.Filtros_I objFiltros = new NadContabilidad.Filtros_I();
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        // se asignan los valores de filtros
        objFiltros.Fecha_Inicial = "";
        objFiltros.Fecha_Final = "";
        objFiltros.Oficina = 0;
        // se crea variable de referencia
        string sEstatus;
        string sNoReferencia;
        string sMensaje = "";

        //inicia lista
        List<Referencia> lReferencia = new List<Referencia>();
        //arreglo de columnas a consultar
        string[] aColumnas = new string[] { "sNoReferenciaOpe" };
        //variable squery
        string sQuery = "SELECT refOperativa as sNoReferenciaOpe  from tSubReferencia where idEstatusReferencia in (3,4) AND idAduana=100";
        // se registra en el logConsultaReferencia
        string sQueryLog = "Insert into tLOgConsultaReferencia (idSubreferencia, descripcion, fecha) " +
                            "SELECT idSubReferencia, 'Se consulta existencia en NAD Contabilidad', GETDATE()  from tSubReferencia where idEstatusReferencia in (3,4) AND idAduana=100";
        objConexion.ejecutarComando(sQueryLog);

        // se obtienen elementos
        objConexion.ejecutaRecuperaObjetoLista<Referencia>(sQuery, aColumnas, lReferencia);

        // se obtiene el numero de elementos 
        int iNumEle = lReferencia.Count();

        // se instancias clases para los  objetos a utilizar
        NadContabilidad.Referencia_I[] arrObjReferenciaI = new NadContabilidad.Referencia_I[iNumEle];
        NadContabilidad.Referencia_O[] arrObjReferenciaO = new NadContabilidad.Referencia_O[iNumEle];
        NadContabilidad.Referencia_O objReferencia_O = new NadContabilidad.Referencia_O();
        // se declara variable referencia
        string referencia = "";
        // se recorren los numeros de lista referencia
        for (int i = 0; i < iNumEle; i++)
        {
            // se asigna el numero de referencia
            referencia = lReferencia[i].sNoReferenciaOpe;
            NadContabilidad.Referencia_I objReferencia_I = new NadContabilidad.Referencia_I();
            objReferencia_I.Referencia = referencia;
            arrObjReferenciaI[i] = objReferencia_I;
        }

        // se llama a la funcion de estatus Referencia
        arrObjReferenciaO = objNadConta.estatusReferencia("NGCUS", arrObjReferenciaI, objFiltros);
        // se obtiene tamaño de arreglo de respuesta
        int iNumEleRes = arrObjReferenciaO.Length;

        //inicia lista para asignar referencias
        List<NadContabilidad.Referencia_O> lReferenciaO = new List<NadContabilidad.Referencia_O>();


        // se pasa la informacion del arreglo a la lista
        for (int i = 0; i < iNumEleRes; i++)
        {
            // se obtiene el objeto
            objReferencia_O = arrObjReferenciaO[i];
            // se asgina objeto a la lista
            lReferenciaO.Add(objReferencia_O);
        }
        // lista para Referencias distintas
        List<NadContabilidad.Referencia_O> lReferenciaODist = lReferenciaO.GroupBy(p => p.Referencia).Select(g => g.FirstOrDefault()).ToList();
        // se asigna el numero real de referencias
        iNumEleRes = lReferenciaODist.Count();
        //se crea la cadena a mandar
        string sCadena = "";

        // se recorren las referencias de regreso
        foreach (NadContabilidad.Referencia_O eleRef in lReferenciaODist)
        {
            // se obtiene el estatus y el noReferencia de los objetos
            sEstatus = eleRef.EstatusFactura;
            sNoReferencia = eleRef.Referencia;
            // se crea la cadena para pasarla al procedimiento
            sCadena += sEstatus + "|" + sNoReferencia + ",";
        }
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_ActualizarEstatusReferenciaWS", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@arrReferencias", SqlDbType.VarChar, sCadena);
                objConexion.agregarParametroSP("@iTotal", SqlDbType.Int, iNumEleRes.ToString());
                //Se ejecuta el SP
                sRes = objConexion.ejecutarProc();
                if (sRes == "1")
                {
                    //Se retorna el mensaje de éxito
                    // objReferencia.iResultado = 1;
                    sMensaje = "Actualización éxito.";
                }
                else
                {
                    //Se retorna el mensaje de error
                    //objReferencia.iResultado = 0;
                    sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                //objReferencia.iResultado = 0;
                sMensaje = ex.Message;
            }
        }

        // se regresa mensaje
        return sMensaje;
    }
    
}
