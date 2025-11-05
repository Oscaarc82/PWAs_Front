using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de DocumentoRelacionado
/// </summary>
public class DocumentoRelacionado
{
    //Realizado por Saúl
    public string sFolio { get; set; } //Folio
    public string sSerie { get; set; } //Serie
    public float fImpPagado { get; set; } //ImpPagado
    public float fImpSaldoAnt { get; set; } //ImpSaldoAnt
    public string sUuid { get; set; } //IdDocumento
    public float fImpSaldoInsoluto { get; set; } //ImpSaldoInsoluto
    public int iNumParcialidad { get; set; } //NumParcialidad
    public string sMonedaDR { get; set; }
    //Fin Realizado por Saúl
    public DocumentoRelacionado()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }
}