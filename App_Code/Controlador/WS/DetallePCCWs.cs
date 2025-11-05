using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de DetallePCCWs
/// </summary>
public class DetallePCCWs
{
	public DetallePCCWs()
	{
		
	}
    public string sReferenciaOperativa { get; set; }
    public string sReferenciaAdministrativa { get; set; }
    public string sCveSunServicio { get; set; }
    public string sCuenta { get; set; }
    public string sMoneda { get; set; }
    public decimal fRetencion { get; set; }
    public decimal fIva { get; set; }
    public decimal fImporte { get; set; }
}