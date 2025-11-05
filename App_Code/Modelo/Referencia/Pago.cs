using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de Pago
/// </summary>
public class Pago
{
    //Realizado por Saúl
    public string sNomBanco { get; set; } //NomBancoOrdExt
    public int iNumOperacion { get; set; } //NumOperacion
    public float fMonto { get; set; } //Monto
    public string sMoneda { get; set; } //MonedaP
    public string sFechaPago { get; set; } //FechaPago
    public int iFormaDePago { get; set; } //FormaDePagoP
    public int IDFormaDePago { get; set; } //FormaDePagoP
    public string sVersion { get; set; } //version

    //Fin Realizado por Saúl
    public List<DocumentoRelacionado> lDocuementos { get; set; }
    public Pago()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }
}