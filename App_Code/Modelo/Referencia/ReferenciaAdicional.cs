using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de ReferenciaAdicional
/// </summary>
public class ReferenciaAdicional
{
	public ReferenciaAdicional(){	}

    //Se declaran las variables de la clase 
    
    //(Referencia Adicional)
    public int iIdReferencia { get; set; }
    public int iIdSubReferencia { get; set; }
    public string sIdSubReferencia { get; set; }

    public string sTipoMaterial { get; set; }
    public int iIdTipoMaterial { get; set; }
    public int dBulto { get; set; }
    public string sEmbMaster { get; set; }
    public string sEmbHouse { get; set; }
    public string sBarco { get; set; }
    public string sNumViaje { get; set; }
    public string sTransportista { get; set; }
    public decimal dPesoBruto { get; set; }
    public decimal dPesoNeto { get; set; }
    public string sVolumen { get; set; }
    public string sDesMercancia { get; set; }
    public string sClaseMercancia { get; set; }
    public int iIdOficina { get; set; }
    public string sOficina { get; set; }
    public string sObservaciones { get; set; }
    public string sFechaEta { get; set; }
    public int iSelloFiscal { get; set; }
    public string sMarcaMercancia { get; set; }
    public string sObsCuentaGastos { get; set; }
    public string sNumPlantaDestino { get; set; }

    // (Pedimento)

    public string sNumPedimento { get; set; }
    public int iCveDocumento { get; set; }
    public string sCveDocumento { get; set; }
    public decimal dTipoCambio { get; set; }
    public string sFechaPago { get; set; }
    public decimal dValorComercial { get; set; }
    public decimal dValorAduana { get; set; }
    public decimal dImpPagados { get; set; }
    public decimal dImpAfianzados { get; set; }
    public decimal dPartidaPresupuestal { get; set; }
    public decimal dGastosCliente { get; set; }
    public int iNumFraccion { get; set; }
    public int iNumPartida { get; set; }
    public int iNumRemesa { get; set; }
    public int iNumItem { get; set; }
    public int iNumCove { get; set; }
    public int iNumParte { get; set; }

    //Se declaran atributos generales
    public int iResultado { get; set; }
    public string sMensaje { get; set; }
    public string sContenido { get; set; }
    public int iIdUsuario { get; set; }

    /// <summary>
    /// Metodo para obtner los datos del pedimento de la referencia
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ObtenerDatosPedimento(ReferenciaAdicional objReferencia)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "sNumPedimento","sCveDocumento","dTipoCambio","sFechaPago","dValorComercial","dValorAduana","dImpPagados","dImpAfianzados","dPartidaPresupuestal","dGastosCliente","iNumFraccion","iNumParte"};
        //Se crea la consulta
        string sQuery = "select (tp.idAduana+tp.idPatente+tp.pedimento) sNumPedimento,(select cve from cClavesPedimento cpt where cpt.idCvePedimento = tp.idCveDocumento ) sCveDocumento, tp.tipoCambio dTipoCambio, tp.fechaPago sFechaPago, tp.valorComercial dValorComercial," +
"tp.valorAduana sValorAduana, tp.impPagados dImpPagados, tp.impAfianzados dImpAfianzados, tp.partidaPresupuestal dPartidaPresupuestal, tp.GastosDirectosCliente dGastosCliente, tp.numFracciones iNumFraccion, tp.numParte iNumParte from tPedimento tp where tp.idSubReferencia = " + objReferencia.iIdSubReferencia;
        //Se ejecuta el método para obtener datos
        string sResp = objConexion.ejecutaRecuperaObjeto<ReferenciaAdicional>(sQuery, arrAtributos, objReferencia);
        
        //Se asigna el resultado

        if (sResp == "1")
        {
            objReferencia.iResultado = 1;
            objReferencia.sMensaje = "Consulta Correcta";
        }
        else
        {
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = "Error: " + sResp;
        }
       
    }

    /// <summary>
    /// Metodo para obtener los datos de la refencia adicional
    /// </summary>
    /// <param name="objReferencia"></param>
    public void fn_ObtenerDatosReferenciaAdicional(ReferenciaAdicional objReferencia)
    {
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se crea arreglo con atributos
        string[] arrAtributos = { "sTipoMaterial", "dBulto", "sEmbMaster", "sEmbHouse", "sBarco", "sNumViaje", "sTransportista", "dPesoBruto", "dPesoNeto", "sVolumen", "sClaseMercancia", "sOficina", "sNumPlantaDestino", "sFechaEta", "iSelloFiscal", "sMarcaMercancia", "sObservaciones", "sObsCuentaGastos", "sDesMercancia" };
        //Se crea la consulta
        string sQuery = "SELECT (SELECT ctm.nombre FROM cTipoMaterial  ctm WHERE ctm.idTipoMaterial = tsubra.idTipoMaterial) as sTipoMaterial," +
                            "tsubra.bulto as dBulto, tsubra.embarqueMaster as sEmbMaster, tsubra.embarqueHouse as sEmbHouse, tsubra.barco as sBarco," +
                                "tsubra.numeroViaje as sNumViaje, tsubra.transportista as sTranspostista, tsubra.pesoBruto as dPesoBruto, tsubra.pesoNeto as dPesoNeto," +
                                    "tsubra.volumen as sVolumen,tsubra.claseMercancia as sClaseMercancia,(Select tof.nombreOficina from tOficina tof where tof.idOficina = tsubra.idOficina) as sOficina, tsubra.numeroPlantaDestino as sNumPlantaDestino," +
                                        "tsubra.fechaETA as sFechaEta, tsubra.selloFiscal as iSelloFiscal, tsubra.marcaMercancia as sMarcaMercancia, " +
                                                "tsubra.observaciones as sObservaciones, tsubra.observacionesCuentaGastos as sObsCuentaGastos, tsubra.descripcionMercancia as sDesMercancia" +
                                                    " from tSubReferenciaAdicional  tsubra where tsubra.idSubReferencia =" + objReferencia.iIdSubReferencia;
        //Se ejecuta el método para obtener datos
        string sResp = objConexion.ejecutaRecuperaObjeto<ReferenciaAdicional>(sQuery, arrAtributos, objReferencia);

        //Se asigna el resultado

        if (sResp == "1")
        {
            objReferencia.iResultado = 1;
            objReferencia.sMensaje = "Consulta Correcta";
        }
        else
        {
            objReferencia.iResultado = 0;
            objReferencia.sMensaje = "Error: " + sResp;
        }

    }
}