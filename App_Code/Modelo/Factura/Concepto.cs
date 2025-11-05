using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class Concepto
{

    public Concepto() { 
    
    }

    public string sDescripcion { get; set; }
    public decimal fImporte { get; set; }
    public decimal fValorUnitario { get; set; }
    public decimal fImporteTraslado { get; set; }
    public decimal fTasaOCuotaTraslado { get; set; }
    public string sImpuestoTraslado { get; set; }
    public decimal fImporteRetencion { get; set; }
    public decimal fTasaOCuotaRetencion { get; set; }
    public decimal fImporteISR { get; set; }
    public decimal fTasaOCuotaISR { get; set; }
    public decimal fCantidad { get; set; }
    public string sUnidad { get; set; }
    public string sClaveUnidad { get; set;}
    public string iClaveProdServ { get; set; }
    public decimal fDescuento { get; set; }
    public int iObjImp { get; set; }
    public List<Impuesto> lstImpuesto { get; set; }
    public decimal fImporteIEPS { get; set; }
    public decimal fTasaOCuotaIEPS { get; set; }
}
