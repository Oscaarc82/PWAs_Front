using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de DetalleOrdenVenta
/// </summary>
public class DetalleOrdenVenta
{
    public int iIdDetalleOrdenVenta { set; get; }
    public int iIdServicio { set; get; }
    public int iIdAduana { set; get; }
    public int iIdPatente { set; get; }
    public string sPedimento { set; get; }
    public decimal dImporte { set; get; }
    public decimal dIVA { set; get; }
    public decimal dTotal { set; get; }
    public decimal dImporteConvertido { set; get; }
    public int iIdDOVPrimerRegistro { set; get; }
    public decimal dTipoCambio { set; get; }
    public DetalleOrdenVenta()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }
}