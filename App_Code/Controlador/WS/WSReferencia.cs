using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de WSReferencia
/// </summary>
public class WSReferencia
{
	public WSReferencia() { }

    public string sMensaje { get; set; }
    public int iTotalRecibidas { get; set; }
    public int iTotalCorrectas { get; set; }
    public int iTotalErrores { get; set; }
    public int iTotalAdvertencia { get; set; }
    public int iTotalActualizadas { get; set; }
    public List<string> lsErrores { get; set; }
    public List<string> lsMensajeEstatus { get; set; }

}