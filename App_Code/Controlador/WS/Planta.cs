using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class Planta
{
    //constructor
    public Planta() {
        this.sClavePlanta = "";
        this.sNomPlanta = "";
        this.iEstado = 0;
    }

    //atributos
    public string sNomPlanta { get; set; }
    public string sClavePlanta { get; set; }
    public int iEstado { get; set; } 
}
