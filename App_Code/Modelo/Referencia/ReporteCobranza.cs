using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de ReporteCobranza
/// </summary>
public class ReporteCobranza
{
    public string sTipoOrdenVenta { set; get; } // GASTOS, HONORARIOS Y COMPLEMENTARIAS.
    public string sDescripcionMercancia { set; get; } // DESCRIPCION DE LA MERCANCIA.
    public string sMesFacturacion { set; get; } // Mes Facturacion.
    public string sCliente { set; get; } // Cliente.
    public string sFechaFacturacion { set; get; } // Fecha de Facturacion.
    public string sFacturaNAD { set; get; } // #FacturaNAD.
    public string sFacturaNADSI { set; get; } // #FACTURANADSI.
    public string sAduana { set; get; } // Aduana.
    public string sRegimen { set; get; } // Regimen.
    public string sReferenciaNAD { set; get; } // ReferenciaNAD.
    public string sNumeroPedimento { set; get; } // NUMERO DE PEDIMENTO.
    public string sFechaDespachoPago { set; get; } // Fecha Despacho/Pago Pedimento.
    public string sBLYOGUIA { set; get; } // BLY/OGUIA.
    public string sNumeroGuiaContenedor { set; get; } // NUMERO DE GUIA/CONTENEDOR INCLUIDO EN CUENTA DE GASTOS.
    //public string sImpuestosAduanales { set; get; } // IMPUESTOS ADUANALES.
    public decimal dImpuestosAduanales { set; get; }
    //public string sGastosTerceros { set; get; } // GTOS DETERCEROS.
    public decimal dGastosTerceros { set; get; }
    //public string sIVAGastosTerceros { set; get; } // IVA DE GTOS DE TERCEROS.
    public decimal dIVAGastosTerceros { set; get; }
    //public string sAlmacenajes { set; get; } // Almacenajes.
    public decimal dAlmacenajes { set; get; }
    //public string sIVAAlmacenajes { set; get; } // IVA de Almacenajes.
    public decimal dIVAAlmacenajes { set; get; }
    //public string sDemoras { set; get; } // Demoras.
    public decimal dDemoras { set; get; }
    //public string sIVADemoras { set; get; } // IVA de Demoras.
    public decimal dIVADemoras { set; get; }
    //public string sTotalGastosFinanciados { set; get; } // TOTAL DE GASTOS FINANCIADOS.
    public decimal dTotalGastosFinanciados { set; get; }
    //public string sHonorarios { set; get; } // Honorarios.
    public decimal dHonorarios { set; get; }
    //public string sIVAHonorarios { set; get; } // IVA Honorarios.
    public decimal dIVAHonorarios { set; get; }
    //public string sIngresos { set; get; } // Ingresos(Sello,pesaje,procesamiento,etc).
    public decimal dIngresos { set; get; }
    //public string sIVAIngresos { set; get; } // IVA deIngresos.
    public decimal dIVAIngresos { set; get; }
    //public string sRetencion { set; get; } // RETENCION.
    public decimal dRetencion { set; get; }
    //public string sAnticipo { set; get; } // ANTICIPO.
    public decimal dAnticipo { set; get; }
    //public string sTotalConIVA { set; get; } // TotalC/IVA.
    public decimal dTotalConIVA { set; get; }
    public string sFechaVencimiento { set; get; } // FECHA DE VENCIMIENTO.
    public string sDiasVencimiento { set; get; } // DIAS DE VENCIMIENTO.
    public int iDiasCredito { set; get; } // Número de días de crédito del cliente.
    public string sFechaPago { set; get; } // FECHA DE PAGO.
    public string sComentarios { set; get; } // Comentarios.
    public string sObservaciones { set; get; }
    public ReporteCobranza()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }
}