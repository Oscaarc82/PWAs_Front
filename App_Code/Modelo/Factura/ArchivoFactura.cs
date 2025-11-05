using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class ArchivoFactura
{
    public ArchivoFactura()
    {

    }

    public string sRutaProyecto { get; set; }
    public string sCarpeta { get; set; }
    public string sCarpetaCont { get; set; }
    public string sRutaXml { get; set; }
    public string sRutaPdf { get; set; }
    public string sNomArchivoXml { get; set; }
    public string sNomArchivoPdf { get; set; }
    public int iIdSubReferencia { get; set; }
    public string sRemitente { get; set; }
    public string sTipo { get; set; }
    public string sCadenaXml { get; set; }
    public string sCadenaXml64 { get; set; }
    public string sCadenaPdf64 { get; set; }
    public string sFolioFactura { get; set; }
    public string sRutaS3 { get; set; }
    public string sCarpeta_S3 { get; set; }

}
