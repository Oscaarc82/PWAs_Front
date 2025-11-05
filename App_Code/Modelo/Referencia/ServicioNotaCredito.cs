using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de ServicioNotaCredito
/// </summary>
public class ServicioNotaCredito
{
    public int iIdServicioNotaCredito { set; get; }
    public int iIdFactura { set; get; }
    public int iIdServicio { set; get; }
    public decimal dIva { set; get; }
    public decimal dSubtotal { set; get; }
    public decimal dTotal { set; get; }
    public decimal dValorUnitario { set; get; }
    public decimal dCantidad { set; get; }
    public int bAfectaRegistro { set; get; }
    public int iIdElemento { set; get; }
    public string sMensaje { set; get; }

    public ServicioNotaCredito()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }
}