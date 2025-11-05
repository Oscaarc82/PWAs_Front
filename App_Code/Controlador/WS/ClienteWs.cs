
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

public class ClienteWs
{
    //columnas tabla
    string[] arrCliente = new string[] { "sNomCliente", "sRfc", "sRfcHomologado","sRazonSocial", "sCalle", "sNoInterior",
                                         "sNoExterior","sColonia", "sCodPostal", "sCiudad","sEntidad", "sPais", "sMunicipio",
                                         "sCorreoElectronico", "dComision", "sClaveCliente","iEstado"};
    string[] arrClientePlanta = new string[] { "sClaveCliente", "sNomPlanta", "sClavePlanta", "iEstado"};

    //constructor
    public ClienteWs()
    {
        this.sNomCliente = "";
        this.sRfc = "";
        this.sRfcHomologado = "";
        this.sRazonSocial = "";
        this.sCalle = "";
        this.sNoInterior = "";
        this.sNoExterior = "";
        this.sColonia = "";
        this.sCodPostal = "";
        this.sCiudad = "";
        this.sEntidad = "";
        this.sPais = "";
        this.sMunicipio = "";
        this.sCorreoElectronico = "";
        this.dComision = 0;
        this.lPlanta = new List<Planta>();
        this.sClaveCliente = "";
        this.iEstado = 0;
        this.bError = false;
        this.sMensaje = "";
        this.iIdCliente = 0;

        //atributos de respuesta
        this.dtCliente = new DataTable();
        this.dtClientePlanta = new DataTable();

}

    //atributos de la clase
    public string sNomCliente { get; set; }
    public string sRfc { get; set; }
    public string sRfcHomologado { get; set; }
    public string sRazonSocial { get; set; }
    public string sCalle { get; set; }
    public string sNoInterior { get; set; }
    public string sNoExterior { get; set; }
    public string sColonia { get; set; }
    public string sCodPostal { get; set; }
    public string sCiudad { get; set; }
    public string sEntidad { get; set; }
    public string sPais { get; set; }
    public string sMunicipio { get; set; }
    public string sCorreoElectronico { get; set; }
    public double dComision { get; set; }
    public List<Planta> lPlanta { get; set; }
    public string sClaveCliente { get; set; }
    public int iEstado { get; set; }
    public bool bError { get; set; }
    public string sMensaje { get; set; }
    public int iIdCliente { get; set; }

    //atributos de respuesta
    private DataTable dtCliente { get; set; }
    private DataTable dtClientePlanta { get; set; }

    /// <summary>
    /// Método que crea la estructura de una tabla para guardar la información del cliente
    /// </summary>
    /// <returns></returns>
    public string fn_CrearTablaCliente(ClienteWs objCliente)
    {
        try
        {
            //instancia clase utilerias
            Utilerias objUtilerias = new Utilerias();
            //inicia tabla cliente
            objCliente.dtCliente = new DataTable();
            objUtilerias.fn_GeneraDataTable(objCliente.dtCliente, arrCliente);
            //inicia tabla cliente planta
            objCliente.dtClientePlanta = new DataTable();
            objUtilerias.fn_GeneraDataTable(objCliente.dtClientePlanta, arrClientePlanta);
            return "1";
        }
        catch (Exception ex)
        {
            //atrapa excepción al crear la tabla
            return "Exception al crear tabla: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método que obtiene la información del cliente y la almacena en una tabla
    /// </summary>
    /// <param name="objCliente"></param>
    /// <returns></returns>
    public string fn_CargarCliente(ClienteWs objCliente)
    {
        try
        {
            //agregamos el cliente
            objCliente.dtCliente.Rows.Add(objCliente.sNomCliente.ToUpper(), objCliente.sRfc.ToUpper(), objCliente.sRfcHomologado.ToUpper(), objCliente.sRazonSocial.ToUpper(), objCliente.sCalle.ToUpper(), objCliente.sNoInterior.ToUpper(),
                                    objCliente.sNoExterior.ToUpper(), objCliente.sColonia.ToUpper(), objCliente.sCodPostal, objCliente.sCiudad.ToUpper(), objCliente.sEntidad.ToUpper() , objCliente.sPais.ToUpper(), objCliente.sMunicipio.ToUpper(),
                                    objCliente.sCorreoElectronico.ToUpper(), objCliente.dComision, objCliente.sClaveCliente, objCliente.iEstado.ToString());
            foreach (Planta objPlanta in objCliente.lPlanta)
            {
                //agregamos el cliente planta
                objCliente.dtClientePlanta.Rows.Add(objCliente.sClaveCliente, objPlanta.sNomPlanta.ToUpper(), objPlanta.sClavePlanta, objPlanta.iEstado.ToString());
            }
            return "1";
        }
        catch (Exception ex)
        {
            //atrapa excepción al guardar el cliente en una caja
            return "Exception al cargar cliente: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método que valida que la información del cliente sea correcta
    /// </summary>
    /// <param name="objCliente"></param>
    /// <returns></returns>
    public string fn_ValidarCliente(ClienteWs objCliente)
    {
        try
        {
            int iContErrores = 0;
            //se inicia un mensaje de error
            string sContErrores = "Existen campos que no cumplen las validaciones: ";
            //clase para validar formatos
            ExpresionRegular objExpresionRegular = new ExpresionRegular();
            //se manda llamar el metodo que valida los formatos de los campos
            //objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objCliente.sNomCliente.ToUpper(), "^[\\S]+(\\s[\\S]+)*$", 3, 100, "Nombre de cliente: Tamaño: 3 a 100, acepta letras, números, punto, coma, caracteres especiales, un espacios entre palabras. | ");
            //if (!objExpresionRegular.bError)
            //{
            //    iContErrores += 1;
            //    sContErrores += objExpresionRegular.sMensaje;
            //}
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular,objCliente.sRfc.ToUpper(), "^[&A-Z0-9]{12,14}$",12,14,"Rfc: Tamaño: 12 a 14, acepta letras, números y caracter &, sin espacios. | ");
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objCliente.sRfcHomologado.ToUpper(), "^[&A-Z0-9]{12,14}$", 12, 14, "Rfc: Tamaño: 12 a 14, acepta letras y y caracter &, sin espacios. | ");
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //if (objCliente.sRazonSocial.Length > 0 && objCliente.sRazonSocial != "")
            //{
            //    objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objCliente.sRazonSocial.ToUpper(), "^[\\S]+(\\s[\\S]+)*$", 3, 250, "Razón social: Tamaño: 3 a 250, acepta letras, números, punto, coma, caracteres especiales, un espacios entre palabras. | ");
            //    if (!objExpresionRegular.bError)
            //    {
            //        iContErrores += 1;
            //        sContErrores += objExpresionRegular.sMensaje;
            //    }
            //}
            //if (objCliente.sCalle.Length > 0 && objCliente.sCalle != "")
            //{
            //    objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objCliente.sCalle.ToUpper(), "^[\\S]+(\\s[\\S]+)*$", 3, 100, "Calle: Tamaño: 3 a 100, acepta cualquier carácter con un espacio entre palabras. | ");
            //    if (!objExpresionRegular.bError)
            //    {
            //        iContErrores += 1;
            //        sContErrores += objExpresionRegular.sMensaje;
            //    }
            //}
            if (objCliente.sNoInterior.Length > 0 && objCliente.sNoInterior != "")
            {
                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objCliente.sNoInterior.ToString().ToUpper(), "^[\\S]+(\\s[\\S]+)*$", 0, 250, "NoInterior: Tamaño: 0 a 250, acepta cualquier caracter con espacio entre palabras o vacío. | ");
                if (!objExpresionRegular.bError)
                {
                    iContErrores += 1;
                    sContErrores += objExpresionRegular.sMensaje;
                }
            }
            if (objCliente.sNoExterior.Length > 0 && objCliente.sNoExterior != "")
            {
                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objCliente.sNoExterior.ToString().ToUpper(), "^[\\S]+(\\s[\\S]+)*$", 1, 250, "NoExterior: Tamaño válido: 1 a 250, acepta cualquier caracter con espacio entre palabras. | ");
                if (!objExpresionRegular.bError)
                {
                    iContErrores += 1;
                    sContErrores += objExpresionRegular.sMensaje;
                }
            }
            if (objCliente.sColonia.Length > 0 && objCliente.sColonia != "")
            {
                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objCliente.sColonia.ToUpper(), "^[\\S]+(\\s[\\S]+)*$", 3, 60, "Colonia: Tamaño: 3 a 60, acepta cualquier carácter con un espacio entre palabras. | ");
                if (!objExpresionRegular.bError)
                {
                    iContErrores += 1;
                    sContErrores += objExpresionRegular.sMensaje;
                }
            }
            //
            if (objCliente.sCodPostal.Length > 0 && objCliente.sCodPostal != "")
            {
                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objCliente.sCodPostal.ToUpper(), "^[0-9]{4,10}$", "Código postal: Tamaño 4 a 10, acepta números sin espacios. | ");
                if (!objExpresionRegular.bError)
                {
                    iContErrores += 1;
                    sContErrores += objExpresionRegular.sMensaje;
                }
            }
            if (objCliente.sCiudad.Length > 0 && objCliente.sCiudad != "")
            {
                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objCliente.sCiudad.ToUpper(), "^[\\S]+(\\s[\\S]+)*$", 3, 80, "Ciudad:  Tamaño: 3 a 80, acepta cualquier carácter con un espacio entre palabras. | ");
                if (!objExpresionRegular.bError)
                {
                    iContErrores += 1;
                    sContErrores += objExpresionRegular.sMensaje;
                }
            }
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objCliente.sEntidad.ToUpper(), "^[A-Z]{2,3}$", "Entidad: Tamaño: 2 a 3, acepta sólo letras. / ");
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objCliente.sPais.ToUpper(), "^[A-Z]{3}$", "Pais: Tamaño: 3, acepta sólo letras. / ");
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            if (objCliente.sMunicipio.Length > 0 && objCliente.sMunicipio != "")
            {
                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objCliente.sMunicipio.ToUpper(), "^[\\S]+(\\s[\\S]+)*$", 2, 100, "Municipio: Tamaño: 3 a 100, acepta letras, números, punto, coma, caracteres especiales, un espacio entre palabras. | ");
                if (!objExpresionRegular.bError)
                {
                    iContErrores += 1;
                    sContErrores += objExpresionRegular.sMensaje;
                }
            }
            if (objCliente.sCorreoElectronico.Length > 0 && objCliente.sCorreoElectronico != "")
            {
                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objCliente.sCorreoElectronico.ToUpper(), "\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*", 0, 50, "Correo: acepta formato de correo o vacío. | ");
                if (!objExpresionRegular.bError)
                {
                    iContErrores += 1;
                    sContErrores += objExpresionRegular.sMensaje;
                }
            }
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular,objCliente.dComision.ToString(), "^[0-9]+([.][0.9]{2}){0,1}$", 0, 50,"Comisión: acepta valores númericos de hasta dos decimales o vacío. | ");
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }
            //objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular,objCliente.sClaveCliente, "^[\\s\\S]+$", 3, 50, "Clave cliente: Tamaño: 3 - 50, acepta cualquier caracter sin espacios. | ");
            //if (!objExpresionRegular.bError)
            //{
            //    iContErrores += 1;
            //    sContErrores += objExpresionRegular.sMensaje;
            //}
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objCliente.iEstado.ToString(), "^[1-2]{1}$", "Estado Cliente: 1 para activo, 2 para no activo | ");
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }

            foreach (Planta objPlanta in objCliente.lPlanta)
            {
                //valida que tenga planta
                if (objPlanta.sClavePlanta != "" && objPlanta.sClavePlanta != null)
                {
                    //valida nombre de la planta
                    //objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objPlanta.sNomPlanta.ToUpper(), "^[\\S]+(\\s[\\S]+)*$", 3, 50, "Nombre Planta: Tamaño: 3 a 50, acepta cualquier caracter con espacios entre palabras. | ");
                    //if (!objExpresionRegular.bError)
                    //{
                    //    iContErrores += 1;
                    //    sContErrores += objExpresionRegular.sMensaje;
                    //}
                    ////valida clave planta
                    //objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objPlanta.sClavePlanta, "^[\\S]+(\\s[\\S]+)*$", 1, 50, "Clave Planta: Tamaño: 1 - 50, acepta cualquier caracter con un espacio entre palabras. | ");
                    //if (!objExpresionRegular.bError)
                    //{
                    //    iContErrores += 1;
                    //    sContErrores += objExpresionRegular.sMensaje;
                    //}
                    //valida estado planta
                    objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objPlanta.iEstado.ToString(), "^[1-2]{1}$", "Estado Planta: 1 para activo, 2 para no activo | ");
                    if (!objExpresionRegular.bError)
                    {
                        iContErrores += 1;
                        sContErrores += objExpresionRegular.sMensaje;
                    }
                }
            }

            if (iContErrores == 0)
            {
                return "1";
            }
            else
            {
                return sContErrores;
            }
        }
        catch (Exception ex)
        {
            //atrapa excepcion al validar los campos
            return "Exception al validar cliente: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método que guarda la información de un cliente en base de datos
    /// </summary>
    /// <param name="objClienteWs"></param>
    public void fn_GuardarCliente(ClienteWs objClienteWs)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_GuardarClienteWs", 0);
            string[] sResOut = new string[2];
            if (sRes == "1")
            {
                try
                {
                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSPTabla("@tCliente", objClienteWs.dtCliente);
                    objConexion.agregarParametroSPTabla("@tClientePlanta", objClienteWs.dtClientePlanta);
                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[0] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objClienteWs.bError = false;
                        objClienteWs.sMensaje = "Cliente guardado con éxito";
                        objClienteWs.iIdCliente = int.Parse(sResOut[1]);
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objClienteWs.bError = true;
                        objClienteWs.sMensaje = "Error al guardar el cliente: " + sResOut[0];
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objClienteWs.bError = true;
                    objClienteWs.sMensaje = "Excepción al guardar cliente: " + ex.Message.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            //atrapa Exception al guardar en base de fatos
            objClienteWs.bError = true;
            objClienteWs.sMensaje = "Excepción al guardar cliente: " + ex.Message.ToString();
        }
    }

    public void fn_RegistrarLogCliente(ClienteWs cCliente) {
        // se agrega cliente al log
        Conexion objConexion = new Conexion();
        // se declara variable de respuesta
        string sRes;
        //inicia query
        string sQuery = " INSERT INTO tLogCliente (NomCliente,Rfc,RfcHomologado,RazonSocial,Calle,NoInterior,NoExterior,Colonia,CodPostal,Ciudad,Entidad,Pais,Municipio,CorreoElectronico,Comision,ClaveCliente,Estado,fecha,descripcion,idClienteAfectado,idEstatus) " +
                        " VALUES('" + cCliente.sNomCliente + "','" + cCliente.sRfc + "','" + cCliente.sRfcHomologado + "','" + cCliente.sRazonSocial + "','" + cCliente.sCalle + "','" + cCliente.sNoInterior + "','" + cCliente.sNoExterior + "','" + cCliente.sColonia + "','" +
                            cCliente.sCodPostal + "','" + cCliente.sCiudad + "','" + cCliente.sEntidad + "','" + cCliente.sPais + "','" + cCliente.sMunicipio + "','" + cCliente.sCorreoElectronico + "'," + cCliente.dComision + ",'" + cCliente.sClaveCliente + "'," +
                            cCliente.iEstado + ",GETDATE(),'" + cCliente.sMensaje + "'," + cCliente.iIdCliente + ",1 ) ";
        //ejecuta query
        sRes = objConexion.ejecutarComando(sQuery);

        // proceso para guardar plantas en su log
        foreach (Planta objPlanta in cCliente.lPlanta)
        {
            // se agregan plantas al log
            sQuery = "INSERT INTO tLogClientePlanta (nomPlanta,idPlantaLogistica,idEstatus,descripcion,idCliente,rfcHomologado,fecha) " +
                        " VALUES ('" + objPlanta.sNomPlanta + "','" + objPlanta.sClavePlanta + "'," + objPlanta.iEstado + ",'" + cCliente.sMensaje + "'," + cCliente.iIdCliente + ",'" + cCliente.sRfcHomologado + "',GETDATE())";
            //ejecuta query
        sRes = objConexion.ejecutarComando(sQuery);
        }
    }

}
