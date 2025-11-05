using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de DepositoGarantia
/// </summary>
public class DepositoGarantia
{
    public float fPorcentajeRecuperado { get; set; }
    public float fPorcentajeFac { get; set; }
    public int iTipoDemora { get; set; }

    public int iTipoDG { get; set; }
    public int iTipoMoneda { get; set; }
    public string iIdSolicitudDemora { get; set; }

    public DepositoGarantia()
    {
        fPorcentajeFac = 0;
        fPorcentajeRecuperado = 0;
        iTipoDemora = 0;
        iTipoDG = 0;
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }
}