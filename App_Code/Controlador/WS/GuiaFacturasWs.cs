using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de GuiaFacturasWs
/// </summary>
public class GuiaFacturasWs
{
    
    //Informacion de las guias y sus respectivas facturas
	public string sGuiaMaster { get; set; }
    public string sGuiaHouse { get; set; }
    public List<WSFactura> lstFacturas { get; set;}	
    public GuiaFacturasWs()
	    {
	    }
}