using iTextSharp.text;
using iTextSharp.text.pdf;
using Org.BouncyCastle.Asn1;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de OrdenVenta
/// </summary>
public class Remesas
{

    #region Atributos
    public float importefacturaspesos { set; get; }
    public float importefacturasDolares { set; get; }
    public int iIdRemesa { get; set; }
    public string sFolioFactura { get; set; }
    public string sRefOperativa { get; set; }
    public string smoneda { get; set; }
    public decimal iImporte { get; set; }
    public int iIdRegimen { get; set; }
    public int iIdCliente { get; set; }
    public int iIdProveedor { get; set; }
    public int iISubReferencia { get; set; }
    public int IdFacturaAmericana { get; set; }
    public string[] iIdFacturasFinales { get; set; }
    public string[] iIdFacturasTerceros { get; set; }
    public string iIFacturasAmericanas { get; set; }



    public string sMensajeria { get; set; }
    public string snumeroguia { get; set; }
    public string sComentario { get; set; }

    public string sATN { get; set; }

    //public string sIdFacturas { get; set; }
    //Se declaran atributos generales
    public int iResultado { get; set; }
    public string sMensaje { get; set; }
    public string sContenido { get; set; }
    public int iIdUsuario { get; set; }
    public DataTable dt_tRemesasFinalesTerceros { get; set; }


    //Atributos para remesa en pdf
    //Atributos remesa
    public string sCuenta { get; set; }
    public string sPedimento { get; set; }
    public string sImporteMXN { get; set; }
    public string sAnticipoMXN { get; set; }
    public string sSaldoMXN { get; set; }
    public string sImporteUSD { get; set; }
    public string sAnticipoUSD { get; set; }
    public string sSaldoUSD { get; set; }
    public string sTotalMXN { get; set; }
    public string sTotalUSD { get; set; }
    //Atributos cuentas
    public string sBanco { get; set; }
    public string sCuentaBancaria { get; set; }
    public string sSucursal { get; set; }
    public string sMoneda { get; set; }
    public string sClabeInter { get; set; }
    //Atributos correos
    public string sNombreUsuario { get; set; }
    public string sOficina { get; set; }
    public string sCorreoElectronico { get; set; }
    public string sTelefono { get; set; }
    public int iIdFactura { get; set; }
    public string sGuia { get; set; }
    public string[] arrSeleccionados { get; set; }
    public List<string> arrFTim { get; set; }
    public List<string> arrFTer { get; set; }
    public string sRuta { get; set; }
    public string sNombreArchivo { get; private set; }
    public string sWhere { get; set; }
    public string sInserts { get; set; }
    public int iTipo { get; set; }
    public string sWhereTerceros { get; set; }
    public string sVista { get; set; }


    #endregion

    public Remesas()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    //metodo para guardar remesas
    public void fn_GuardarRemesas(Remesas objRemesas)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarRemesas", 0);
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@sMensajeria", SqlDbType.VarChar, objRemesas.sMensajeria);
                objConexion.agregarParametroSP("@sGuia", SqlDbType.VarChar, objRemesas.sGuia);
                objConexion.agregarParametroSP("@sComentario", SqlDbType.VarChar, objRemesas.sComentario);
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objRemesas.iIdCliente.ToString());
                objConexion.agregarParametroSP("@iIdUsuario", SqlDbType.Int, objRemesas.iIdUsuario.ToString());
                //objConexion.agregarParametroSP("@sArrFTim", SqlDbType.VarChar, string.Join("|", objRemesas.arrFTim));
                objConexion.agregarParametroSP("@sArrFTim", SqlDbType.VarChar, objRemesas.sWhere);
                objConexion.agregarParametroSP("@sArrFTer", SqlDbType.VarChar, objRemesas.sWhereTerceros);
                objConexion.agregarParametroSP("@sInserts", SqlDbType.VarChar, objRemesas.sInserts);
                //objConexion.agregarParametroSP("@iIdFacturasTerceros", SqlDbType.VarChar, objRemesas.iIdFacturasTerceros);

                //Se ejecuta el SP  
                string[] sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sRes");
                if (sResOut[0] == "1")
                {
                    //Se valida si el valor devuelto es el id de la remesa
                    if (fn_ValidarEntero(sResOut[1]))
                    {
                        objRemesas.iIdRemesa = int.Parse(sResOut[1]);
                        objRemesas.iResultado = 1;
                        objRemesas.sMensaje = "Remesa guardada con exito";
                    }
                    else
                    {
                        //Se retorna el mensaje de éxito
                        objRemesas.iResultado = 0;
                        objRemesas.sMensaje = "Ocurrió un error al guardar la Remesa";
                    }

                }
                else
                {
                    //Se retorna el mensaje de error
                    objRemesas.iResultado = 0;
                    objRemesas.sMensaje = sResOut[1];
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objRemesas.iResultado = 0;
                objRemesas.sMensaje = ex.Message;
            }
        }
    }
    //metodo para cargar info de facturas americanas en datatable
    public void fn_CargarInfodtRemesas(Remesas objRemesas)
    {

        for (int i = 0; i < objRemesas.iIdFacturasFinales.Length; i++)
        {
            if (objRemesas.iIdFacturasFinales[i] != "")
                objRemesas.dt_tRemesasFinalesTerceros.Rows.Add(objRemesas.iIdFacturasFinales[i], null);
        }
        for (int i = 0; i < objRemesas.iIdFacturasTerceros.Length; i++)
        {
            if (objRemesas.iIdFacturasTerceros[i] != "")
                objRemesas.dt_tRemesasFinalesTerceros.Rows.Add(null, objRemesas.iIdFacturasTerceros[i]);
        }

    }


    //metodo guardar ffacturas americanas
    public void fn_GuardarFacturasA(Remesas objRemesas)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();
        //Se verifica existencia del SP
        string sRes = objConexion.generarSP("pa_GuardarFcaturasAmericanas", 0);
        string[] sResOut = new string[2];
        if (sRes == "1")
        {
            try
            {
                //Se pasan los parametros del SP
                objConexion.agregarParametroSP("@sFolioFactura", SqlDbType.VarChar, objRemesas.sFolioFactura);
                objConexion.agregarParametroSP("@iISubReferencia", SqlDbType.VarChar, objRemesas.iISubReferencia.ToString());
                objConexion.agregarParametroSP("@smoneda", SqlDbType.VarChar, objRemesas.smoneda);
                objConexion.agregarParametroSP("@iImporte", SqlDbType.Decimal, objRemesas.iImporte.ToString());
                objConexion.agregarParametroSP("@iIdRegimen", SqlDbType.Int, objRemesas.iIdRegimen.ToString());
                objConexion.agregarParametroSP("@iIdCliente", SqlDbType.Int, objRemesas.iIdCliente.ToString());
                objConexion.agregarParametroSP("@iIdProveedor", SqlDbType.Int, objRemesas.iIdProveedor.ToString());
                //Se ejecuta el SP
                sResOut = objConexion.ejecutarProcOUTPUT_INT("@iResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objRemesas.iResultado = 1;
                    objRemesas.sMensaje = "Factura americana guardada con exito";
                    objRemesas.IdFacturaAmericana = int.Parse(sResOut[1]);
                }
                else
                {
                    //Se retorna el mensaje de error
                    objRemesas.iResultado = 0;
                    objRemesas.sMensaje = sRes;
                }
            }
            catch (Exception ex)
            {
                //Se guarda el mensaje de error
                objRemesas.iResultado = 0;
                objRemesas.sMensaje = ex.Message;
            }
        }
    }


    //metodo eliminar remesa
    public void fn_EliminarRemesa(Remesas objRemesas)
    {
        try
        {
            //Instanciamos clase de conexión
            Conexion oConexion = new Conexion();
            //Generamos el SP
            string sRes = oConexion.generarSP("pa_EliminarRemesa", 0);
            //Creamos arreglo para guardar resultado del store
            string[] sResOut;
            //Si el procedimiento se generó correctamente
            if (sRes == "1")
            {
                //Agregamos parametros al sp
                oConexion.agregarParametroSP("@iIdRemesa", System.Data.SqlDbType.Int, objRemesas.iIdRemesa.ToString());

                //Ejecutamos el procedimiento
                sResOut = oConexion.ejecutarProcOUTPUT_INT("@sResOut");
                if (sResOut[0] == "1")
                {
                    //Se retorna el mensaje de éxito
                    objRemesas.iResultado = 1;
                    objRemesas.sMensaje = "Remesa eliminada con exito";
                }
                else
                {
                    //Se retorna mensaje de error
                    objRemesas.iResultado = 0;
                    objRemesas.sMensaje = "Error al eliminar el remesa: " + sResOut[0];
                }
            }
        }
        catch (Exception ex)
        {
            //Atrapa excepcion
            objRemesas.iResultado = 0;
            objRemesas.sMensaje = ex.Message;
        }
    }

    //validar factura americana
    public void fn_ValidarFacturaAmericana(Remesas objRemesas)
    {

        Conexion objConexion = new Conexion();
        //sQuery para validar facturaAmericana
        string sQuery = "SELECT COUNT(*) FROM tFacturaAmericana tf WHERE  tf.FolioFactura='" + objRemesas.sFolioFactura + "' and tf.idSubreferencia=" + objRemesas.iISubReferencia + "";

        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objRemesas.iResultado = int.Parse(sRes[1]);
        //Se retorna mensaje en caso de que ya exista
        objRemesas.sMensaje = "La factura americana ya fue agregada.";
    }

    //validar remea 
    public void fn_ValidarRemesa(Remesas objRemesas)
    {

        Conexion objConexion = new Conexion();
        //sQuery para validar facturaAmericana
        string sQuery = "SELECT COUNT(*) FROM tRemesa t WHERE  t.No_Guia = '" + objRemesas.snumeroguia + "' and t.idCliente = " + objRemesas.iIdCliente + "";

        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el sResultado 
        objRemesas.iResultado = int.Parse(sRes[1]);
        //Se retorna mensaje en caso de que ya exista
        objRemesas.sMensaje = "La remesa ya existe.";
    }


    /// <summary>
    /// Funcion para validar si es un numero entero
    /// </summary>
    /// <param name="sValor"></param>
    /// <returns></returns>
    public bool fn_ValidarEntero(string sValor)
    {
        try
        {
            //Se parsea el valor
            int iValor = int.Parse(sValor);
            return true;
        }
        catch (Exception ex)
        {
            //Si ocurre error pasa a falso
            return false;
        }
    }

    /// <summary>
    /// Metodo para crear el pdf de la remesa y guardarlo en el servidor
    /// </summary>
    /// <param name="iIdRemesa"></param>
    /// <returns></returns>
    public void fn_GenerarPdfRemesa(Remesas objRemesa)
    {
        //Se declaran clases a utilizar
        Cliente objCliente = new Cliente();
        try
        {
            //Se declara el documento
            Document objDocumento = new Document();

            //Definir el nombre del archivo
            string sNombreArchivo = "Remesa_" + objRemesa.iIdRemesa + ".pdf";

            //Se crea la ruta del archivo
            string sRuta = HttpContext.Current.Server.MapPath("../../Documentos/Remesa/" + sNombreArchivo);

            objRemesa.sRuta = sRuta;
            objRemesa.sNombreArchivo = sNombreArchivo;

            if (File.Exists(sRuta))
                File.Delete(sRuta);

            //Se eliminan archivos previos
            DirectoryInfo objDirectory = new DirectoryInfo(HttpContext.Current.Server.MapPath("../../Documentos/Remesa"));
            foreach (FileInfo objFile in objDirectory.GetFiles())
            {
                File.Delete(HttpContext.Current.Server.MapPath("../../Documentos/Remesa/" + objFile.Name));
            }

            //Se genera el pdf
            PdfWriter objPdfWriter = PdfWriter.GetInstance(objDocumento, new FileStream(sRuta, FileMode.Create));

            //Se coloca titulo y autor
            objDocumento.AddTitle("Remesa");
            objDocumento.AddAuthor("NAD Global");

            //Se abre el archivo para modificarlo
            objDocumento.Open();

            //Se declara la fuente a utilizar
            Font ftFuenteGrande = FontFactory.GetFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
            ftFuenteGrande.Size = 8;


            //Se Agregan la tabla con los sectores
            PdfPTable tblSectorABC = new PdfPTable(3);
            tblSectorABC.WidthPercentage = 100;

            //SECTOR A
            PdfPCell cSectorA = new PdfPCell();
            cSectorA.Border = PdfPCell.NO_BORDER;
            //Se agrega la imagen 
            Image imgLogoNad = Image.GetInstance(HttpContext.Current.Server.MapPath("../../Styles/Imagenes/LogotipoAltaResolucion.png"));
            imgLogoNad.ScaleAbsolute(159f, 159);
            imgLogoNad.Alignment = Image.ALIGN_CENTER;
            cSectorA.AddElement(imgLogoNad);
            //Se agrega el sector a la tabla
            tblSectorABC.AddCell(cSectorA);

            //SECTOR B VACIO
            PdfPCell cSectorB = new PdfPCell();
            cSectorB.Border = PdfPCell.NO_BORDER;
            tblSectorABC.AddCell(cSectorB);

            //SECTOR C
            PdfPCell cSectorC = new PdfPCell();
            cSectorC.Border = PdfPCell.NO_BORDER;
            //Se agregan los datos del sector
            fn_AgregarInfoSectorInicialPdf(cSectorC, "NAD Global S.A. DE C.V.", ftFuenteGrande);
            fn_AgregarInfoSectorInicialPdf(cSectorC, "Sucursal CDMX", ftFuenteGrande);
            fn_AgregarInfoSectorInicialPdf(cSectorC, "Sinaloa No. 14-B Planta Alta", ftFuenteGrande);
            fn_AgregarInfoSectorInicialPdf(cSectorC, "Col. Peñón de los Baños", ftFuenteGrande);
            fn_AgregarInfoSectorInicialPdf(cSectorC, "México, CDMX. 15520", ftFuenteGrande);
            fn_AgregarInfoSectorInicialPdf(cSectorC, "Tel. 5133-23-50", ftFuenteGrande);
            fn_AgregarInfoSectorInicialPdf(cSectorC, "Fax. 5133-23-58", ftFuenteGrande);
            //Se agrega el sector a la tabla
            tblSectorABC.AddCell(cSectorC);
            //Se agrega al documento
            objDocumento.Add(tblSectorABC);

            //SECTOR D INFO CLIENTE
            //SECTOR E 
            PdfPTable tblSectorD = new PdfPTable(1);
            tblSectorD.WidthPercentage = 100;

            PdfPCell cSectorD = new PdfPCell();
            cSectorD.Border = PdfPCell.NO_BORDER;

            //Funcion para obtener datos del cliente
            objCliente.iIdCliente = objRemesa.iIdCliente;
            //Se llama a la funcion de la clase de clientes
            objCliente.fn_ObtenerDatosCliente(objCliente);

            //Se agregan los datos al sector
            fn_AgregarInfoSectorPdf(cSectorD, "CARTA REMESA NUM: " + objRemesa.iIdRemesa, ftFuenteGrande);
            fn_AgregarInfoSectorPdf(cSectorD, "CDMX a " + DateTime.Today.ToShortDateString(), ftFuenteGrande);
            fn_AgregarInfoSectorPdf(cSectorD, objCliente.sRazonSocial, ftFuenteGrande);
            fn_AgregarInfoSectorPdf(cSectorD, objCliente.sCalle + ", " + objCliente.sNoExterior + " " + objCliente.sNoInterior, ftFuenteGrande);
            fn_AgregarInfoSectorPdf(cSectorD, objCliente.sColonia, ftFuenteGrande);
            fn_AgregarInfoSectorPdf(cSectorD, objCliente.sCiudad, ftFuenteGrande);
            //Se agrega a la tabla
            tblSectorD.AddCell(cSectorD);
            //Se agrega al documento
            objDocumento.Add(tblSectorD);

            //SECTOR E 
            PdfPTable tblSectorE = new PdfPTable(3);
            tblSectorE.WidthPercentage = 100;

            //Se crea la celda E-1
            PdfPCell cSectorE_1 = new PdfPCell();
            cSectorE_1.Border = PdfPCell.NO_BORDER;
            //Se agregan los datos al sector
            fn_AgregarInfoSectorPdf(cSectorE_1, "GUIA: " + objRemesa.snumeroguia, ftFuenteGrande);
            tblSectorE.AddCell(cSectorE_1);
            //Se crea la celda E-2
            PdfPCell cSectorE_2 = new PdfPCell();
            cSectorE_2.Border = PdfPCell.NO_BORDER;
            //Se agregan los datos al sector
            fn_AgregarInfoSectorPdf(cSectorE_2, " " + objRemesa.sMensajeria, ftFuenteGrande);
            tblSectorE.AddCell(cSectorE_2);
            //Se crea la celda E-3
            PdfPCell cSectorE_3 = new PdfPCell();
            cSectorE_3.Border = PdfPCell.NO_BORDER;
            //Se agregan los datos al sector
            fn_AgregarInfoSectorPdf(cSectorE_3, "AT'N: " + objRemesa.sATN, ftFuenteGrande);
            tblSectorE.AddCell(cSectorE_3);
            //Se agrega al documento
            objDocumento.Add(tblSectorE);

            //Sector con datos
            objDocumento.Add(new Paragraph("  "));
            objDocumento.Add(new Paragraph("Estimados señores:", ftFuenteGrande));
            objDocumento.Add(new Paragraph("Anexo nos permitimos enviarles cuenta(s) de gastos alcance detallada (s)", ftFuenteGrande));
            objDocumento.Add(new Paragraph("Para su revisión y liquidación", ftFuenteGrande));
            objDocumento.Add(new Paragraph("  "));

            //SECTOR F REMESAS
            PdfPTable tblRemesas = new PdfPTable(9);
            //// Define anchos de columnas.
            float[] aAnchosColumnaLinea = new float[9];
            aAnchosColumnaLinea[0] = 100;
            aAnchosColumnaLinea[1] = 100;
            aAnchosColumnaLinea[2] = 150;
            aAnchosColumnaLinea[3] = 100;
            aAnchosColumnaLinea[4] = 100;
            aAnchosColumnaLinea[5] = 80;
            aAnchosColumnaLinea[6] = 90;
            aAnchosColumnaLinea[7] = 90;
            aAnchosColumnaLinea[8] = 85;
            tblRemesas.SetTotalWidth(aAnchosColumnaLinea);
            tblRemesas.WidthPercentage = 100;

            //Se genera la tabla con los datos de la remesa
            fn_LlenarTablaRemesas(tblRemesas, objRemesa, ftFuenteGrande);

            //Se agrega el sector F al documento
            objDocumento.Add(tblRemesas);
            //Se agrega linea de comentarios
            objDocumento.Add(new Paragraph("  "));
            objDocumento.Add(new Paragraph("COMENTARIOS: " + objRemesa.sComentario, ftFuenteGrande));
            //objDocumento.Add(new Paragraph("  "));

            ////SECTOR G CUENTAS
            //PdfPTable tblCuentas = new PdfPTable(5);
            //tblCuentas.WidthPercentage = 100;

            //objDocumento.Add(new Paragraph("  "));
            //objDocumento.Add(new Paragraph("Este pago puede ser efectuado en cualquiera de las siguientes cuentas en CDMX a nombre de NAD GLOBAL S.A. DE C.V.", ftFuenteGrande));
            //objDocumento.Add(new Paragraph("  "));

            ////Se genera la tabla con los datos de las cuentas
            //fn_LlenarTablaCuentas(tblCuentas, objRemesa, ftFuenteGrande);

            //Se agrega el sector G al documento
            //objDocumento.Add(tblCuentas);
            //Se agrega linea de comentarios
            objDocumento.Add(new Paragraph("  "));
            objDocumento.Add(new Paragraph("Es necesario la confirmación de su pago vía correo electrónico a las direcciones que aparecen a continuación: ", ftFuenteGrande));
            objDocumento.Add(new Paragraph("  "));

            //SECTOR H REMESAS
            PdfPTable tblCorreos = new PdfPTable(4);
            tblCorreos.WidthPercentage = 100;

            //Se genera la tabla con los datos de los correos
            fn_LlenarTablaCorreos(tblCorreos, ftFuenteGrande);
            //Se agrega el sector H al documento
            objDocumento.Add(tblCorreos);
            //Se agrega linea de comentarios
            objDocumento.Add(new Paragraph("  "));
            objDocumento.Add(new Paragraph("Para cualquier aclaración en relación a las cuentas de gastos favor de comunicarse con las personas arriba citadas. ", ftFuenteGrande));

            objDocumento.Close();
            objPdfWriter.Close();

            objRemesa.iResultado = 1;
            objRemesa.sMensaje = "PDF generado con exito";


        }
        catch (Exception ex)
        {
            objRemesa.iResultado = 0;
            objRemesa.sMensaje = "Ocurrio un error al generar el pdf";
        }
    }

    public void fn_SeleccionarTodas(Remesas objRemesas)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        try
        {
            //Variable sQuery
            string sQuery = "";
            /*Seleccionarun solo detalle*/
            //Instancia Conexion
            Conexion ObjConexion = new Conexion();

            // se ponen en estatus de seleccion los impuestos seleccionados
            // en el atributo iIdSubReferencia se guarda el id del usuario concatenado el 2
            sQuery = " update v_ListaFiltradoRemesas set estatus = null where " + objRemesas.sWhere;

            string[] arrmsg = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (arrmsg[0] == "1")
            {
                objRemesas.sMensaje = "Facturas deseleccionadas con éxito";
                objRemesas.iResultado = 1;
            }
            else
            {
                objRemesas.iResultado = 0;
                objRemesas.sMensaje = arrmsg[0];
            }

            if (objRemesas.sWhereTerceros.Length > 3)
            {
                sQuery = " update v_ListaFiltradoRemesasTerceros set estatus = null where " + objRemesas.sWhereTerceros;
                arrmsg = objConexion.ejecutarConsultaRegistroSimple(sQuery);
                if (arrmsg[0] == "1")
                {
                    objRemesas.sMensaje = "Facturas deseleccionadas con éxito";
                    objRemesas.iResultado = 1;
                }
                else
                {
                    objRemesas.iResultado = 0;
                    objRemesas.sMensaje = arrmsg[0];
                }
            }



        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objRemesas.iResultado = 0;
            objRemesas.sMensaje = ex.Message;
        }
    }

    public void fn_QuitarTodas(Remesas objRemesas)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        try
        {
            //Variable sQuery
            string sQuery = "";
            /*Seleccionarun solo detalle*/
            //Instancia Conexion
            Conexion ObjConexion = new Conexion();

            // se ponen en estatus de seleccion los impuestos seleccionados
            // en el atributo iIdSubReferencia se guarda el id del usuario concatenado el 2
            sQuery = " update " + objRemesas.sVista + " set estatus = 1 where " + objRemesas.sWhere;
            string[] arrmsg = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (arrmsg[0] == "1")
            {
                objRemesas.sMensaje = "Facturas deseleccionadas con éxito";
                objRemesas.iResultado = 1;
            }
            else
            {
                objRemesas.iResultado = 0;
                objRemesas.sMensaje = arrmsg[0];
            }

        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objRemesas.iResultado = 0;
            objRemesas.sMensaje = ex.Message;
        }
    }

    public void fn_SeleccionarSimple(Remesas objRemesas)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        try
        {
            //Variable sQuery
            string sQuery = "";
            /*Seleccionarun solo detalle*/
            //Instancia Conexion
            Conexion ObjConexion = new Conexion();

            if (objRemesas.iTipo == 1)
                sQuery = " update tFacturaTimbrador set estatus = null where idFacturaTimbrador = " + objRemesas.iIdFactura;
            else
                sQuery = " update tFactura set iEnviadoAconta = null where idFactura = " + objRemesas.iIdFactura;

            string[] arrmsg = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (arrmsg[0] == "1")
            {
                objRemesas.sMensaje = "Factura seleccionada con éxito";
                objRemesas.iResultado = 1;
            }
            else
            {
                objRemesas.iResultado = 0;
                objRemesas.sMensaje = arrmsg[0];
            }

        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objRemesas.iResultado = 0;
            objRemesas.sMensaje = ex.Message;
        }
    }

    public void fn_QuitarSimple(Remesas objRemesas)
    {
        //Se instancia la clase conexión 
        Conexion objConexion = new Conexion();

        try
        {
            //Variable sQuery
            string sQuery = "";
            /*Seleccionarun solo detalle*/
            //Instancia Conexion
            Conexion ObjConexion = new Conexion();

            if (objRemesas.iTipo == 1)
                sQuery = " update tFacturaTimbrador set estatus = 1 where idFacturaTimbrador = " + objRemesas.iIdFactura;
            else
                sQuery = " update tFactura set iEnviadoAconta = 1 where idFactura = " + objRemesas.iIdFactura;

            string[] arrmsg = objConexion.ejecutarConsultaRegistroSimple(sQuery);
            if (arrmsg[0] == "1")
            {
                objRemesas.sMensaje = "Factura deseleccionada con éxito";
                objRemesas.iResultado = 1;
            }
            else
            {
                objRemesas.iResultado = 0;
                objRemesas.sMensaje = arrmsg[0];
            }

        }
        catch (Exception ex)
        {
            //Se guarda el mensaje de error
            objRemesas.iResultado = 0;
            objRemesas.sMensaje = ex.Message;
        }
    }

    /// <summary>
    /// Metodo para agregar informacion al pdf 
    /// </summary>
    /// <param name="objContainer">PdfPCell correspondiente al sector A</param>
    /// <param name="sInfo">Información a agregar</param>
    /// <param name="objFuente">Fuente en la cual se va a insertar la información</param>
    private void fn_AgregarInfoSectorPdf(PdfPCell objCelda, string sInfo, Font objFuente)
    {
        // Agregar el elemento al contenedor
        objCelda.AddElement(new Phrase(sInfo, objFuente));
    }

    /// <summary>
    /// Metodo para agregar informacion al pdf 
    /// </summary>
    /// <param name="objContainer">PdfPCell correspondiente al sector A</param>
    /// <param name="sInfo">Información a agregar</param>
    /// <param name="objFuente">Fuente en la cual se va a insertar la información</param>
    private void fn_AgregarInfoSectorInicialPdf(PdfPCell objCelda, string sInfo, Font objFuente)
    {
        //objCelda.Border = PdfPCell.NO_BORDER;
        //Paragraph objParrafo = new Paragraph();
        //objParrafo.Alignment = Element.ALIGN_CENTER;
        //objParrafo.Font = objFuente;
        ////objParrafo.Leading = 15;
        //objParrafo.Add(sInfo);
        //objCelda.AddElement(objParrafo);
        // Agregar el elemento al contenedor
        objCelda.AddElement(new Phrase(sInfo, objFuente));
    }

    /// <summary>
    /// Metodo para generar la tabla de remesa seleccionadas
    /// </summary>
    /// <param name="objPdfTable"></param>
    /// <param name="objRemesa"></param>
    /// <param name="objFuente"></param>
    public void fn_LlenarTablaRemesas(PdfPTable objPdfTable, Remesas objRemesa, Font objFuente)
    {
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        //Se crea una lista de remesa
        List<Remesas> lstRemesas = new List<Remesas>();
        //Se crean los campos a utilizar
        string[] arrAtributos = { "sCuenta", "sRefOperativa", "sPedimento", "sImporteMXN", "sAnticipoMXN", "sTotalMXN", "sSaldoMXN", "sImporteUSD", "sAnticipoUSD", "sTotalUSD", "sSaldoUSD", };
        //Se crea la query para consultar las facturas
        string sQuery = @"SELECT CASE WHEN tf.noFactura IS NULL THEN tft.noSerie+RIGHT('00000000'+tft.noFactura,8) ELSE tf.serie+tf.noFactura END sCuenta
                            ,tsr.refOperativa sRefOperativa
                            ,RIGHT(YEAR(tsr.fechaAlta),2)+'-'+LEFT(ca.aduana,2)+'-'+cp.patente+'-'+tsr.pedimento sPedimento
                            ,CASE ISNULL(tft.moneda,ISNULL(tf.moneda,cm.cveMoneda)) WHEN 'MXN' THEN CONVERT(MONEY,ISNULL(tft.monto,tf.monto)) ELSE '' END sImporteMXN
                            ,CASE WHEN tov.idTipoOrdenVenta != 4 THEN 
								CASE ISNULL(tft.moneda,ISNULL(tf.moneda,cm.cveMoneda)) WHEN 'MXN' THEN CONVERT(MONEY,ISNULL(ta.montoTransaccion,0)) 
								ELSE '' END 
							 ELSE '' END sAnticipoMXN
                            ,'' sTotalMXN
                            ,'' sSaldoMXN
                            ,CASE ISNULL(tft.moneda,ISNULL(tf.moneda,cm.cveMoneda)) WHEN 'USD' THEN CONVERT(MONEY,ISNULL(tft.monto,tf.monto)) ELSE '' END sImporteUSD
                            ,CASE WHEN tov.idTipoOrdenVenta != 4 THEN 
								CASE ISNULL(tft.moneda,ISNULL(tf.moneda,cm.cveMoneda)) WHEN 'USD' THEN CONVERT(MONEY,ISNULL(ta.montoTransaccion,0)) 
								ELSE '' END 
							 ELSE '' END sAnticipoUSD
                            ,'' sTotalUSD
                            ,'' sSaldoUSD
                        FROM tRemesa tr
                        LEFT JOIN tRemesaFacturaFinalTerceros trfft
	                        ON tr.idRemesa = trfft.idRemesa
                        LEFT JOIN tFacturaTimbrador tft
	                        ON tft.idFacturaTimbrador=trfft.idFacturaTimbrador
                        LEFT JOIN tFactura tf
	                        ON tf.idFactura = trfft.idFacturasTerceros
                        LEFT JOIN tOrdenVenta tov
	                        ON tov.folioOrdenVenta = tft.folioOVNADSI
                        LEFT JOIN tFolioTransitorioSubReferencia tftsr
	                        ON tftsr.idFolioTransitorio=tov.idFolioTransitorio
	                        AND tftsr.idSubReferencia = (SELECT TOP 1 idSubReferencia
								                        FROM tSubReferencia 
								                        WITH (NOLOCK)
								                        WHERE idSubReferencia IN 
													                        (SELECT idSubReferencia 
													                        FROM tFolioTransitorioSubReferencia
													                        WITH (NOLOCK)
													                        WHERE idFolioTransitorio=tov.idFolioTransitorio)
									                        ORDER BY refOperativa)
                        LEFT JOIN cMoneda cm
	                        ON cm.idMoneda=tov.idMoneda
                        INNER JOIN tSubReferencia tsr
	                        ON tsr.idSubReferencia = ISNULL(tftsr.idSubReferencia,tf.idSubReferencia)
                        INNER JOIN cAduana ca
	                        ON ca.idAduana=tsr.idAduana
                        INNER JOIN cPatente cp
	                        ON cp.idPatente=tsr.idPatente
                        LEFT JOIN tAnticipo ta
	                        ON ta.idSubreferencia=tsr.idSubReferencia		
                        WHERE tr.idRemesa = " + objRemesa.iIdRemesa +
                        @"
                        
                        UNION

                        SELECT
	                         tfa.FolioFactura sCuenta
	                        ,tsr.refOperativa sRefOperativa
                            ,RIGHT(YEAR(tsr.fechaAlta),2)+'-'+LEFT(ca.aduana,2)+'-'+cp.patente+'-'+tsr.pedimento sPedimento
	                        ,'' sImporteMXN
                            ,'' sAnticipoMXN
                            ,'' sTotalMXN
                            ,'' sSaldoMXN
                            ,tfa.ImporteDolares sImporteUSD
                            ,'' sAnticipoUSD
                            ,'' sTotalUSD
                            ,'' sSaldoUSD
                        FROM tFacturaAmericana tfa
                        LEFT JOIN cMoneda cm
	                        ON cm.idMoneda=tfa.moneda
                        INNER JOIN tSubReferencia tsr
	                        ON tsr.idSubReferencia = tfa.idSubreferencia
                        INNER JOIN cAduana ca
	                        ON ca.idAduana=tsr.idAduana
                        INNER JOIN cPatente cp
	                        ON cp.idPatente=tsr.idPatente
                        LEFT JOIN tAnticipo ta
	                        ON ta.idSubreferencia=tsr.idSubReferencia
                        WHERE tfa.idRemesa =" + objRemesa.iIdRemesa;

        //Se ejecuta la consulta
        objConexion.ejecutaRecuperaObjetoLista<Remesas>(sQuery, arrAtributos, lstRemesas);

        //Se agregan las columnas estaticas
        fn_AgregarCeldaRemesa(objPdfTable, "CUENTA", FontFactory.GetFont(BaseFont.HELVETICA, 7));
        fn_AgregarCeldaRemesa(objPdfTable, "REFERENCIA", FontFactory.GetFont(BaseFont.HELVETICA, 7));
        fn_AgregarCeldaRemesa(objPdfTable, "PEDIMENTO", FontFactory.GetFont(BaseFont.HELVETICA, 7));
        fn_AgregarCeldaRemesa(objPdfTable, "IMPORTE(MX)", FontFactory.GetFont(BaseFont.HELVETICA, 7));
        fn_AgregarCeldaRemesa(objPdfTable, "ANTICIPO(MX)", FontFactory.GetFont(BaseFont.HELVETICA, 7));
        fn_AgregarCeldaRemesa(objPdfTable, "SALDO(MX)", FontFactory.GetFont(BaseFont.HELVETICA, 7));
        fn_AgregarCeldaRemesa(objPdfTable, "IMPORTE(US)", FontFactory.GetFont(BaseFont.HELVETICA, 7));
        fn_AgregarCeldaRemesa(objPdfTable, "ANTICIPO(US)", FontFactory.GetFont(BaseFont.HELVETICA, 7));
        fn_AgregarCeldaRemesa(objPdfTable, "SALDO(US)", FontFactory.GetFont(BaseFont.HELVETICA, 7));

        //Validar si la lista devolvio registros
        if (lstRemesas.Count > 0)
        {
            //variable para sumas
            string sTotalMX = "0";
            string sTotalUS = "0";
            //Se recorre la lista de remesas en pesos
            foreach (Remesas objRem in lstRemesas)
            {
                fn_AgregarCeldaInfoRemesa(objPdfTable, objRem.sCuenta, objFuente);
                fn_AgregarCeldaInfoRemesa(objPdfTable, objRem.sRefOperativa, objFuente);
                fn_AgregarCeldaInfoRemesa(objPdfTable, objRem.sPedimento, objFuente);
                fn_AgregarCeldaInfoRemesa(objPdfTable, objRem.sImporteMXN != "" ? float.Parse(objRem.sImporteMXN).ToString("c2") : 0f.ToString("c2"), objFuente);
                fn_AgregarCeldaInfoRemesa(objPdfTable, objRem.sAnticipoMXN != null && objRem.sAnticipoMXN != "" ? float.Parse(objRem.sAnticipoMXN).ToString("c2") : 0f.ToString("c2"), objFuente);
                fn_AgregarCeldaInfoRemesa(objPdfTable, (float.Parse(objRem.sImporteMXN) - float.Parse(objRem.sAnticipoMXN)).ToString("c2"), objFuente);
                fn_AgregarCeldaInfoRemesa(objPdfTable, objRem.sImporteUSD != "" ? float.Parse(objRem.sImporteUSD).ToString("c2") : 0f.ToString("c2"), objFuente);
                fn_AgregarCeldaInfoRemesa(objPdfTable, objRem.sAnticipoUSD != null && objRem.sAnticipoUSD != "" ? float.Parse(objRem.sAnticipoUSD).ToString("c2") : 0f.ToString("c2"), objFuente);
                fn_AgregarCeldaInfoRemesa(objPdfTable, (float.Parse(objRem.sImporteUSD) - float.Parse(objRem.sAnticipoUSD)).ToString("c2"), objFuente);
                sTotalMX = (float.Parse(sTotalMX) + float.Parse(objRem.sImporteMXN) - float.Parse(objRem.sAnticipoMXN)).ToString();
                sTotalUS = (float.Parse(sTotalUS) + float.Parse(objRem.sImporteUSD) - float.Parse(objRem.sAnticipoUSD)).ToString();
            }

            //Se crean ultimas celdas para los totales
            fn_AgregarCeldaRemesa(objPdfTable, "", objFuente);
            fn_AgregarCeldaRemesa(objPdfTable, "", objFuente);
            fn_AgregarCeldaRemesa(objPdfTable, "", objFuente);
            fn_AgregarCeldaRemesa(objPdfTable, "", objFuente);
            fn_AgregarCeldaRemesa(objPdfTable, "", objFuente);
            fn_AgregarCeldaRemesa(objPdfTable, sTotalMX != "" ? float.Parse(sTotalMX).ToString("c2") : 0f.ToString("c2"), objFuente);
            fn_AgregarCeldaRemesa(objPdfTable, "", objFuente);
            fn_AgregarCeldaRemesa(objPdfTable, "", objFuente);
            fn_AgregarCeldaRemesa(objPdfTable, sTotalUS != "" ? float.Parse(sTotalUS).ToString("c2") : 0f.ToString("c2"), objFuente);

        }

        //Se crea una lista de remesa
        List<Remesas> lstRemesasUSD = new List<Remesas>();
        ////Atributos
        string[] arrAtributosUSD = { "sCuenta", "sRefOperativa", "dImporteUSD", "dTotalUSD" };
        ////Se crea la query
        //sQuery = "select FolioFactura as sCuenta,(select ts.refOperativa from tSubReferencia ts where ts.idSubReferencia=tfa.idSubreferencia) as sRefOperativa,"+
        //        "CONVERT(money, tfa.ImporteDolares) as sImporteUSD, SUM(tfa.ImporteDolares) OVER() as sTotalUSD "+
        //        "from tFacturaAmericana tfa where idRemesa = " + objRemesa.iIdRemesa;
        sQuery = "";
        //Se ejecuta la consulta
        objConexion.ejecutaRecuperaObjetoLista<Remesas>(sQuery, arrAtributosUSD, lstRemesasUSD);
        //Valida si la lista contiene datos
        if (lstRemesasUSD.Count > 0)
        {
            fn_AgregarCeldaRemesa(objPdfTable, "CUENTA USA", FontFactory.GetFont(BaseFont.HELVETICA, 7));
            fn_AgregarCeldaRemesa(objPdfTable, "REFERENCIA", FontFactory.GetFont(BaseFont.HELVETICA, 7));
            fn_AgregarCeldaRemesa(objPdfTable, "", FontFactory.GetFont(BaseFont.HELVETICA, 7));
            fn_AgregarCeldaRemesa(objPdfTable, "IMPORTE(DLLS)", FontFactory.GetFont(BaseFont.HELVETICA, 7));
            fn_AgregarCeldaInfoRemesa(objPdfTable, "", objFuente);
            fn_AgregarCeldaInfoRemesa(objPdfTable, "", objFuente);
            fn_AgregarCeldaInfoRemesa(objPdfTable, "", objFuente);
            fn_AgregarCeldaInfoRemesa(objPdfTable, "", objFuente);
            fn_AgregarCeldaInfoRemesa(objPdfTable, "", objFuente);

            decimal dTotal = 0.00M;
            foreach (Remesas objRem in lstRemesasUSD)
            {
                fn_AgregarCeldaInfoRemesa(objPdfTable, objRem.sCuenta, objFuente);
                fn_AgregarCeldaInfoRemesa(objPdfTable, objRem.sRefOperativa, objFuente);
                fn_AgregarCeldaInfoRemesa(objPdfTable, "", objFuente);
                fn_AgregarCeldaInfoRemesa(objPdfTable, "$ " + objRem.sImporteMXN, objFuente);
                fn_AgregarCeldaInfoRemesa(objPdfTable, "", objFuente);
                fn_AgregarCeldaInfoRemesa(objPdfTable, "", objFuente);
                fn_AgregarCeldaInfoRemesa(objPdfTable, "", objFuente);
                fn_AgregarCeldaInfoRemesa(objPdfTable, "", objFuente);
                fn_AgregarCeldaInfoRemesa(objPdfTable, "$ " + objRem.sImporteUSD, objFuente);
                dTotal = Decimal.Parse(objRem.sTotalUSD);
            }
            fn_AgregarCeldaRemesa(objPdfTable, "", objFuente);
            fn_AgregarCeldaRemesa(objPdfTable, "", objFuente);
            fn_AgregarCeldaRemesa(objPdfTable, "", objFuente);
            fn_AgregarCeldaRemesa(objPdfTable, "$ " + dTotal, objFuente);
            fn_AgregarCeldaRemesa(objPdfTable, "", objFuente);
            fn_AgregarCeldaRemesa(objPdfTable, "", objFuente);
            fn_AgregarCeldaRemesa(objPdfTable, "", objFuente);
            fn_AgregarCeldaRemesa(objPdfTable, "", objFuente);
            fn_AgregarCeldaRemesa(objPdfTable, "", objFuente);
        }
        objFuente.Size = 8;
    }

    /// <summary>
    /// Funcion para agregar un campo a la tabla con borde
    /// </summary>
    /// <param name="objPdfTable"></param>
    /// <param name="sCampo"></param>
    /// <param name="objFuente"></param>
    public void fn_AgregarCeldaRemesa(PdfPTable objPdfTable, string sCampo, Font objFuente)
    {
        var objCelda = new PdfPCell();
        objCelda.Border = PdfPCell.BOTTOM_BORDER;
        Paragraph objParrafo = new Paragraph();
        objParrafo.Alignment = Element.ALIGN_CENTER;
        objParrafo.Font = objFuente;
        objParrafo.Add(sCampo);
        objCelda.AddElement(objParrafo);
        objPdfTable.AddCell(objCelda);
    }

    /// <summary>
    /// Funcion para agregar un campo a la tabla sin borde
    /// </summary>
    /// <param name="objPdfTable"></param>
    /// <param name="sCampo"></param>
    /// <param name="objFuente"></param>
    public void fn_AgregarCeldaInfoRemesa(PdfPTable objPdfTable, string sCampo, Font objFuente)
    {
        try
        {
            var objCelda = new PdfPCell();
            objFuente.Size = 7;
            objCelda.Border = PdfPCell.NO_BORDER;
            Paragraph objParrafo = new Paragraph();
            objParrafo.Alignment = Element.ALIGN_CENTER;
            objParrafo.Font = objFuente;
            objParrafo.Add(sCampo);
            objCelda.AddElement(objParrafo);
            objPdfTable.AddCell(objCelda);
        }
        catch (Exception ex)
        {
            sCampo = ex.Message;
        }
    }

    /// <summary>
    /// Funcion para agregar los datos de las cuentas virtuales del cliente
    /// </summary>
    /// <param name="objPdfTable"></param>
    /// <param name="objRemesa"></param>
    /// <param name="objFuente"></param>
    public void fn_LlenarTablaCuentas(PdfPTable objPdfTable, Remesas objRemesa, Font objFuente)
    {
        //Se instancia la clase
        Conexion objConexion = new Conexion();

        //Se agregan las columnas estaticas
        fn_AgregarCeldaRemesa(objPdfTable, "BANCO", FontFactory.GetFont(BaseFont.HELVETICA, 7));
        fn_AgregarCeldaRemesa(objPdfTable, "CUENTA", FontFactory.GetFont(BaseFont.HELVETICA, 7));
        fn_AgregarCeldaRemesa(objPdfTable, "SUCURSAL", FontFactory.GetFont(BaseFont.HELVETICA, 7));
        fn_AgregarCeldaRemesa(objPdfTable, "MONEDA", FontFactory.GetFont(BaseFont.HELVETICA, 7));
        fn_AgregarCeldaRemesa(objPdfTable, "CLABE", FontFactory.GetFont(BaseFont.HELVETICA, 7));

        //Se crea una lista de remesa
        List<Remesas> lstRemesas = new List<Remesas>();
        //Se crean los campos a utilizar
        string[] arrAtributos = { "sBanco", "sCuentaBancaria", "sSucursal", "sMoneda", "sClabeInter" };
        //Se crea la query para consultar las facturas
        string sQuery = "select  cb.nomBanco as sBanco, tcc.ctaVirtualSS as sCuentaBancaria, tcc.sucursal as sSucursal, CASE WHEN(tcc.idMoneda=1) THEN 'MXN' ELSE 'USD' END as sMoneda, tcc.cbeBancaria as sClabeInter " +
                        "from tClienteCuentaVirtual tcc INNER JOIN cBanco cb on tcc.idBanco = cb.idBanco INNER JOIN cMoneda cm on tcc.idMoneda = cm.idMoneda " +
                        "where (tcc.ctaVirtualSS!='' and tcc.cbeBancaria!='') and tcc.idCliente = " + objRemesa.iIdCliente;

        //Se ejecuta la consulta
        objConexion.ejecutaRecuperaObjetoLista<Remesas>(sQuery, arrAtributos, lstRemesas);

        //Se recorre la lista
        foreach (Remesas objRem in lstRemesas)
        {
            fn_AgregarCeldaInfoRemesa(objPdfTable, objRem.sBanco, objFuente);
            fn_AgregarCeldaInfoRemesa(objPdfTable, objRem.sCuentaBancaria, objFuente);
            fn_AgregarCeldaInfoRemesa(objPdfTable, objRem.sSucursal, objFuente);
            fn_AgregarCeldaInfoRemesa(objPdfTable, objRem.sMoneda, objFuente);
            fn_AgregarCeldaInfoRemesa(objPdfTable, objRem.sClabeInter, objFuente);
        }

        objFuente.Size = 8;
    }

    /// <summary>
    /// Funcion para llenar la tabla de correos
    /// </summary>
    /// <param name="objPdfTable"></param>
    /// <param name="objRemesa"></param>
    /// <param name="objFuente"></param>
    public void fn_LlenarTablaCorreos(PdfPTable objPdfTable, Font objFuente)
    {
        //Se agregan las columnas estaticas
        fn_AgregarCeldaRemesa(objPdfTable, "NOMBRE", FontFactory.GetFont(BaseFont.HELVETICA, 7));
        fn_AgregarCeldaRemesa(objPdfTable, "OFICINA", FontFactory.GetFont(BaseFont.HELVETICA, 7));
        fn_AgregarCeldaRemesa(objPdfTable, "CORREO ELECTRONICO", FontFactory.GetFont(BaseFont.HELVETICA, 7));
        fn_AgregarCeldaRemesa(objPdfTable, "TELEFONO", FontFactory.GetFont(BaseFont.HELVETICA, 7));

        //Variable para link en el correo
        Font objNuevaFuente = new Font();
        objNuevaFuente = FontFactory.GetFont(BaseFont.HELVETICA, 8);
        //objNuevaFuente.SetStyle(Font.BOLD);
        //objNuevaFuente.Color = BaseColor.BLUE;
        //Usuario 1
        //fn_AgregarCeldaInfoRemesa(objPdfTable, "Ana Karen López", objFuente);
        //fn_AgregarCeldaInfoRemesa(objPdfTable, "Veracruz", objFuente);
        //fn_AgregarCeldaInfoRemesa(objPdfTable, "anakaren.lopez@nadglobal.com", objNuevaFuente);
        //fn_AgregarCeldaInfoRemesa(objPdfTable, "(229) 989-0600", objFuente);
        //Usuario 2
        fn_AgregarCeldaInfoRemesa(objPdfTable, "Teresa Ricardez", objFuente);
        fn_AgregarCeldaInfoRemesa(objPdfTable, "Veracruz", objFuente);
        fn_AgregarCeldaInfoRemesa(objPdfTable, "nadcobranzas@nadglobal.com", objNuevaFuente);
        fn_AgregarCeldaInfoRemesa(objPdfTable, "(229) 989-0600", objFuente);
        //Usuario 3
        fn_AgregarCeldaInfoRemesa(objPdfTable, "Facturación", objFuente);
        fn_AgregarCeldaInfoRemesa(objPdfTable, "Nvo. Ldo.", objFuente);
        fn_AgregarCeldaInfoRemesa(objPdfTable, "xmlnld@nadglobal.com", objNuevaFuente);
        fn_AgregarCeldaInfoRemesa(objPdfTable, "(867) 711-1350", objFuente);
        //Usuario 4
        fn_AgregarCeldaInfoRemesa(objPdfTable, "Cobranza", objFuente);
        fn_AgregarCeldaInfoRemesa(objPdfTable, "Nvo. Ldo.", objFuente);
        fn_AgregarCeldaInfoRemesa(objPdfTable, "cobranza.nad@nadglobal.com", objNuevaFuente);
        fn_AgregarCeldaInfoRemesa(objPdfTable, "(867) 711-1350", objFuente);
        //Usuario 5
        fn_AgregarCeldaInfoRemesa(objPdfTable, "Rosy Castillo", objFuente);
        fn_AgregarCeldaInfoRemesa(objPdfTable, "Nvo. Ldo.", objFuente);
        fn_AgregarCeldaInfoRemesa(objPdfTable, "rosy.castillo@nadglobal.com", objNuevaFuente);
        fn_AgregarCeldaInfoRemesa(objPdfTable, "(867) 711-1350", objFuente);

        objFuente.Size = 8;
    }

    //public bool fn_GuardarPDFServidor(Remesas objRemesa)
    //{
    //    try
    //    {
    //        //Validar si existe el directorio
    //        if (!Directory.Exists(HttpContext.Current.Server.MapPath("~/Documentos/Remesa")))
    //        {
    //            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("~/Documentos/Remesa"));
    //        }
    //        //Ruta del archivo
    //        string sRutaArchivo = HttpContext.Current.Server.MapPath("~/Documentos/Remesa/Remesa_" + objRemesa.iIdRemesa+".pdf");
    //        //Validar si existe el archivo
    //        if (File.Exists(sRutaArchivo))
    //        {
    //            //obtiene nombre de carpeta
    //            string carpeta = Path.GetFileNameWithoutExtension("Remesa_"+objRemesa.iIdRemesa+".pdf");

    //            //obtiene la ruta del proyecto (REVISAR RUTA )
    //            string sRutaProyecto = HttpContext.Current.Server.MapPath("~//Documentos//Remesa");
    //            //instancia clase para mover archivos a direccion ftp
    //            ServicioFtp objServicioFtp = new ServicioFtp("transferenciaArchivo");
    //            //obtine configuración del servidor ftp
    //            objServicioFtp.fn_ObtenerServidorFtp(objServicioFtp);
    //            //transfiere archivo a la dirección ftp
    //            objServicioFtp.fn_ValidaArchivoFtp(objServicioFtp, sRutaProyecto , "Documentos//Remesa", "Remesa_"+objRemesa.iIdRemesa+".pdf");

    //            //Se guarda el archivo en base de datos
    //            fn_GuardarDatosPDF(objRemesa, "Remesa//Remesa_" + objRemesa.iIdRemesa + ".pdf");
    //            return true;
    //        }
    //        else
    //        {
    //            return false;
    //        }

    //    }
    //    catch (Exception ex)
    //    {
    //        return false;
    //    }
    //}

    ///// <summary>
    ///// Funcion para guardar en base de datos la ruta del pdf del servidor
    ///// </summary>
    ///// <param name="objRemesa"></param>
    ///// <param name="sRuta"></param>
    //public void fn_GuardarDatosPDF(Remesas objRemesa,string sRuta)
    //{
    //    Conexion objConexion = new Conexion();
    //    //Se crea la query
    //    string sQuery = "insert into [tArchivosRemesa] (nomPDF,rutaPDF,idRemesa) values('Remesa_"+objRemesa.iIdRemesa+"','"+sRuta+"',"+ objRemesa.iIdRemesa + ")";

    //    //Se ejecuta la consulta
    //    objConexion.ejecutarComando(sQuery);
    //}

    public void fn_ObtenerDatosPDFRemesa(Remesas objRemesa)
    {
        //Se instancia la clase
        Conexion objConexion = new Conexion();
        //Se crea el arreglo con los datos
        string[] arrDatos = { "snumeroguia", "sComentario", "iIdCliente", "sATN", "sMensajeria" };
        //Se genera la consulta
        string sQuery = "select tr.No_Guia as snumeroguia,tr.Comentario as sComentario,tr.idCliente as iIdCliente,tr.atn as sATN,tr.Mensajeria as sMensajeria from tRemesa tr where tr.idRemesa=" + objRemesa.iIdRemesa;
        //Se obtinen los datos
        objConexion.ejecutaRecuperaObjeto(sQuery, arrDatos, objRemesa);
    }
}