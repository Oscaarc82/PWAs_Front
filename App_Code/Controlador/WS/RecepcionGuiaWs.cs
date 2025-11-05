using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Text.RegularExpressions;

/// <summary>
/// Descripción breve de RecepcionGuiaWs
/// </summary>
public class RecepcionGuiaWs
{
	public RecepcionGuiaWs()
	{
	}
    public string sRefAdministrativa { get; set; }
    public string sRefOperativa { get; set; }
    public string iIdRefLogistica { get; set; }
    public List<GuiaWs> lstGuias { get; set; }

    public bool bError { get; set; }
    public string sMensaje { get; set; }

    /// <summary>
    /// Método para validar el formato de los campos del objeto RecepcionGuia
    /// </summary>
    /// <param name="objRecepcionGuiaWs"></param>
    public void fn_ValidarCampos(RecepcionGuiaWs objRecepcionGuiaWs)
    {
        try
        {
            //clase para validar formatos
            ExpresionRegular objExpresionRegular = new ExpresionRegular();
            //contador de errores
            int iContErrores = 0;
            //se inicia un mensaje de error
            string sContErrores = "Existen campos que no cumplen las validaciones: ";
            //Se quitan los espacios en blanco
            objRecepcionGuiaWs.sRefAdministrativa = objRecepcionGuiaWs.sRefAdministrativa.Trim();
            objRecepcionGuiaWs.sRefOperativa = objRecepcionGuiaWs.sRefOperativa.Trim();
            objRecepcionGuiaWs.iIdRefLogistica = objRecepcionGuiaWs.iIdRefLogistica.Trim();

            //valida formato sNoRecepcionGuiaAdministrativa
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objRecepcionGuiaWs.sRefAdministrativa.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 50, "RefAdministrativa: debe ser una cadena no vacía máximo 50 caracteres | ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }

            //valida formato sNoRecepcionGuiaOperativa
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objRecepcionGuiaWs.sRefOperativa.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 50, "RefGuiaOperativa: debe ser una cadena no vacía máximo 50 caracteres| ");
            //valida la respuesta
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }

            // validar formato iIdRefLogistica
            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objRecepcionGuiaWs.iIdRefLogistica.ToString(), "^[0-9]+$", 1, 100, "IdRefLogistica: debe ser un número entero | ");
            if (!objExpresionRegular.bError)
            {
                iContErrores += 1;
                sContErrores += objExpresionRegular.sMensaje;
            }

            //Validar que exista la referencia
            if (fn_ExisteReferencia(objRecepcionGuiaWs.sRefAdministrativa, objRecepcionGuiaWs.sRefOperativa, objRecepcionGuiaWs.iIdRefLogistica))
            {
                //Se valida el estatus de la ferencia para la asignacion de las guias
                string[] sResValidarRef = fn_ValidarEstatusReferencia(objRecepcionGuiaWs.sRefAdministrativa, objRecepcionGuiaWs.sRefOperativa, objRecepcionGuiaWs.iIdRefLogistica);

                if (sResValidarRef[0].Equals("1"))
                {
                    // validar lstGuias
                    foreach (GuiaWs objGuiaWs in objRecepcionGuiaWs.lstGuias)
                    {
                        objGuiaWs.sGuiaHouse = objGuiaWs.sGuiaHouse.Trim();
                        objGuiaWs.sGuiaMaster = objGuiaWs.sGuiaMaster.Trim();
                        string sGuiaMaster = objGuiaWs.sGuiaMaster;
                        string sGuiaHouse = objGuiaWs.sGuiaHouse;

                        //valida que tenga GuiaMaster o Guia House 
                        if ((sGuiaMaster != "") || (sGuiaHouse != ""))
                        {
                            //Si la GuiaMaster viene vacia se toma la Guia House y se le asigna
                            if (objGuiaWs.sGuiaMaster == "" || objGuiaWs.sGuiaMaster == null)
                            {
                                //objGuiaWs.sGuiaMaster = objGuiaWs.sGuiaHouse;
                                ////valida formato sGuiaMaster
                                //objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objGuiaWs.sGuiaMaster.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 50, "GuiaMaster referencia GuiaHouse: debe ser una cadena no vacía máximo 50 caracteres | ");
                                ////valida la respuesta
                                //if (!objExpresionRegular.bError)
                                //{
                                //    iContErrores += 1;
                                //    sContErrores += objExpresionRegular.sMensaje;
                                //}
                            }
                            else
                            {
                                //valida formato sGuiaMaster
                                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objGuiaWs.sGuiaMaster.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 50, "GuiaMaster: debe ser una cadena no vacía máximo 50 caracteres | ");
                                //valida la respuesta
                                if (!objExpresionRegular.bError)
                                {
                                    iContErrores += 1;
                                    sContErrores += objExpresionRegular.sMensaje;
                                    objGuiaWs.sMensaje += objExpresionRegular.sMensaje;
                                }
                            }

                            //Si la GuiaHouse viene vacia se toma la Guia Master y se le asigna
                            if (objGuiaWs.sGuiaHouse == "" || objGuiaWs.sGuiaHouse == null)
                            {
                                ////objGuiaWs.sGuiaHouse = objGuiaWs.sGuiaMaster;
                                ////valida formato sGuiaHouse
                                //objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objGuiaWs.sGuiaHouse.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 50, "sGuiaHouse referencia GuiaMaster: debe ser una cadena no vacía máximo 50 caracteres | ");
                                ////valida la respuesta
                                //if (!objExpresionRegular.bError)
                                //{
                                //    iContErrores += 1;
                                //    sContErrores += objExpresionRegular.sMensaje;
                                //}
                            }
                            else
                            {
                                //valida formato sGuiaHouse
                                objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objGuiaWs.sGuiaHouse.ToString(), "^[\\S]+(\\s[\\S]+)*$", 1, 50, "sGuiaHouse: debe ser una cadena no vacía máximo 50 caracteres | ");
                                //valida la respuesta
                                if (!objExpresionRegular.bError)
                                {
                                    iContErrores += 1;
                                    sContErrores += objExpresionRegular.sMensaje;
                                    objGuiaWs.sMensaje += objExpresionRegular.sMensaje;
                                }
                            }


                            // validar formato iIEstatusGuia
                            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objGuiaWs.sIdEstatusGuia.ToString(), "^[1-2]{1}$", "Estado Guia: debe ser un entero, con valores: 1 para activo, 2 para no activo | ");
                            if (!objExpresionRegular.bError)
                            {
                                iContErrores += 1;
                                sContErrores += objExpresionRegular.sMensaje;
                                objGuiaWs.sMensaje += objExpresionRegular.sMensaje;
                            }

                            // Valida formato sMotivo
                            objExpresionRegular.fn_ValidaExpercionRegular(objExpresionRegular, objGuiaWs.sMotivo.ToString(), "^[\\S]+(\\s[\\S]+)*$", 0, 2500, "Motivo: debe ser una cadena de máximo 2500 caracteres | ");
                            // Valida la respuesta
                            if (!objExpresionRegular.bError)
                            {
                                iContErrores += 1;
                                sContErrores += objExpresionRegular.sMensaje;
                                objGuiaWs.sMensaje += objExpresionRegular.sMensaje;
                            }
                        }
                        else
                        {
                            objExpresionRegular.sMensaje = "Se requiere por lo menos un tipo de guía, GuiaMaster o GuiaHouse.";
                            iContErrores += 1;
                            sContErrores += objExpresionRegular.sMensaje;
                            objGuiaWs.sMensaje += objExpresionRegular.sMensaje;
                        }

                    }
                }
                else
                {
                    objExpresionRegular.sMensaje = "El estatus (" + sResValidarRef[1].ToUpper() + ") de la referencia " + objRecepcionGuiaWs.sRefAdministrativa + " no permite la asignación de guías.";
                    objExpresionRegular.bError = true;
                    iContErrores += 1;
                    sContErrores += objExpresionRegular.sMensaje;
                    objRecepcionGuiaWs.sMensaje = sContErrores;
                }
            }
            else
            {
                iContErrores += 1;
                sContErrores += "La referencia no existe: refAdministrativa=" + objRecepcionGuiaWs.sRefAdministrativa + ", refOperativa=" + objRecepcionGuiaWs.sRefOperativa + ", refLogistica=" + objRecepcionGuiaWs.iIdRefLogistica;
                objRecepcionGuiaWs.sMensaje = sContErrores;
            }
            //valida si exitió algún error en la validación
            if (iContErrores == 0)
            {
                //no existió error
                objRecepcionGuiaWs.bError = false;
            }
            else
            {
                //existió error
                objRecepcionGuiaWs.bError = true;
            }
            objRecepcionGuiaWs.sMensaje = sContErrores;
        }
        catch (Exception ex)
        {
            //atrapa excepcion al validar campos
            objRecepcionGuiaWs.bError = true;
            objRecepcionGuiaWs.sMensaje = "Error al validar campos: " + ex.Message.ToString();
        }
    }

    /// <summary>
    /// Método para actualizar las información de la RecepcionGuia en base de datos
    /// </summary>
    /// <param name="objRecepcionGuiaWs"></param>
    /// <summary>
    /// Método para registrar la Guia
    /// </summary>
    /// <param name="objReferenciaWs"></param>
    public void fn_RegistrarGuia(RecepcionGuiaWs objRecepcionGuiaWs, string sInstancia)
    {
        try
        {
            //Se instancia la clase conexión 
            Conexion objConexion = new Conexion();
            //Se verifica existencia del SP
            string sRes = objConexion.generarSP("pa_AgregarGuias", 0);
            string[] sResOut = new string[2];

            /********** Inicio expresiones regulares **********/
            //Expresión regular para validar letras
            Regex regexLetras = new Regex(@"^[a-zA-Z]+$");
            /********** Fin expresiones regulares **********/


            /********** Inicio validar instancia **********/
            //Se valida que la instancia exista
            if (sInstancia == null || sInstancia == "")
            {
                //existe error
                objRecepcionGuiaWs.bError = true;
                //Se manda error de contraseñas
                objRecepcionGuiaWs.sMensaje = "La instancia no puede estar vacía.";

            }
            else if (!regexLetras.IsMatch(sInstancia))
            {
                //existe error
                objRecepcionGuiaWs.bError = true;
                //Se manda error de contraseñas
                objRecepcionGuiaWs.sMensaje = "La instancia no acepta números ni caracteres especiales.";

            }
            else if (!fn_ExisteInstancia(sInstancia))
            {
                //existe error
                objRecepcionGuiaWs.bError = true;
                //Se manda error de contraseñas
                objRecepcionGuiaWs.sMensaje = "La instancia no existe en el catálogo actual.";

            }
            /********** Fin validar instancia **********/

            else if (sRes == "1")
            {
                try
                {
                    string cadena="";
                    foreach (GuiaWs objGuiaWs in objRecepcionGuiaWs.lstGuias){
                        cadena += objGuiaWs.sGuiaMaster.ToString() + "&" + objGuiaWs.sGuiaHouse.ToString() + "&" + objGuiaWs.sMotivo + "&" + objGuiaWs.sIdEstatusGuia + "|";
                    }

                    //Se pasan los parametros del SP
                    objConexion.agregarParametroSP("@iIdRefLogistica", SqlDbType.Int, objRecepcionGuiaWs.iIdRefLogistica.ToString());
                    objConexion.agregarParametroSP("@sRefAdministrativa", SqlDbType.VarChar, objRecepcionGuiaWs.sRefAdministrativa.ToString());
                    objConexion.agregarParametroSP("@sRefOperativa", SqlDbType.VarChar, objRecepcionGuiaWs.sRefOperativa.ToString());
                    objConexion.agregarParametroSP("@sInstancia", SqlDbType.VarChar, sInstancia);
                    objConexion.agregarParametroSP("@sGuia", SqlDbType.VarChar, cadena);
                    
                    
                    //Se ejecuta el SP
                    sResOut = objConexion.ejecutarProcOUTPUT_STRING("@sResOut");
                    if (sResOut[0] == "1")
                    {
                        //Se retorna el mensaje de éxito
                        objRecepcionGuiaWs.bError = false;
                        objRecepcionGuiaWs.sMensaje = (sResOut[1].ToString() == "1" ? "Guia Registrada con exito" : "No existe la refencia"); 
                        
                    }
                    else
                    {
                        //Se retorna el mensaje de error
                        objRecepcionGuiaWs.bError = true;
                        objRecepcionGuiaWs.sMensaje = "Error al registrar la Guia: " + sResOut[0];
                       
                    }
                }
                catch (Exception ex)
                {
                    //Se guarda el mensaje de error
                    objRecepcionGuiaWs.bError = true;
                    objRecepcionGuiaWs.sMensaje = "Excepción al registrar la guia: " + ex.Message.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            //atrapa Exception al guardar en base de fatos
            objRecepcionGuiaWs.bError = true;
            objRecepcionGuiaWs.sMensaje = "Excepción al registrar la guia: " + ex.Message.ToString();
           
        }
    }

    private bool fn_ExisteInstancia(string sInstancia)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM cInstancia ci WHERE ci.nomInstancia='" + sInstancia + "'";
        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el resultado
        if (sRes[1] == "0")
            return false;
        else
            return true;
    }


    private bool fn_ExisteReferencia(string sRefAdministrativa, string sRefOperativa, string iIdRefLogistica)
    {
        //Se crea el query
        string sQuery = "SELECT COUNT(*) FROM tSubReferencia tsubr WHERE " +
                        "tsubr.refAdministrativa='" + sRefAdministrativa + "' AND " +
                        "tsubr.refOperativa='" + sRefOperativa + "' AND " +
                        "tsubr.idRefLogistica='" + iIdRefLogistica+"'";
        //Se instancia la clase conexión
        Conexion obj_conexion = new Conexion();
        //Se ejecuta el método
        string[] sRes = obj_conexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna el resultado
        if (sRes[1] == "0")
            return false;
        else
            return true;
    }

    /// <summary>
    /// Metodo qu evalida el eststus de la refencia para la asignacion de guias
    /// </summary>
    /// <param name="sRefAdministrativa"></param>
    /// <param name="sRefOperativa"></param>
    /// <param name="iIdRefLogistica"></param>
    /// <returns></returns>
    private string[] fn_ValidarEstatusReferencia(string sRefAdministrativa, string sRefOperativa, string iIdRefLogistica)
    {
        //Se declara el arreglo que se regresara
        string[] sResDatos = new string[2];
        //Consulta para validar el estatus de la referencia
        string sQuery = "SELECT CASE WHEN ((SELECT DISTINCT tsubr.idEstatusReferencia FROM tSubReferencia tsubr WHERE " +
                        "tsubr.refAdministrativa='"+ sRefAdministrativa + "' AND " +
                        "tsubr.refOperativa='"+ sRefOperativa +"' AND " +
                        "tsubr.idRefLogistica= "+ iIdRefLogistica +") IN (3,4,6,10)) THEN '0' ELSE '1' END";
        //Se instancia la clase conexion
        Conexion objConexion = new Conexion();
        //Se ejecuta la consulta 
        string[] sRes = objConexion.ejecutarConsultaRegistroSimple(sQuery);
        //Se retorna un resultado validando lo recibido por la consulta
        //Si la condicion se cumple retorna true= se asigna, si no, retorna false= no se asigna
        if (sRes[1].Equals("0"))
        {
            //Si el valor es 0 y no se le asignaran guias se obtiene el estatus
            string sQueryEstatus = "SELECT DISTINCT CONVERT(VARCHAR,tsubr.idEstatusReferencia)+' - '+cer.nomEstatusReferencia " +
                                    "FROM tSubReferencia tsubr INNER JOIN cEstatusReferencia cer ON tsubr.idEstatusReferencia=cer.idEstatusReferencia " +
                                    "WHERE tsubr.refAdministrativa='" + sRefAdministrativa + "' AND tsubr.refOperativa='" + sRefOperativa + "' AND tsubr.idRefLogistica=" + iIdRefLogistica + "";
            //Se ejecuta la consulta 
            string[] sResEstatus = objConexion.ejecutarConsultaRegistroSimple(sQueryEstatus);
            //Se signa el valor de las variables al arreglo
            sResDatos[0] = "0";
            sResDatos[1] = sResEstatus[1].ToString();
        }
        else
        {
            //Se signa el valor de las variables al arreglo
            sResDatos[0] = "1";
            sResDatos[1] = "";
        }

        return sResDatos;
    }
    
    /// <summary>
    /// Metodo que registra el log de la guia
    /// </summary>
    /// <returns></returns>
    public string fn_LogRecepcionGuia(RecepcionGuiaWs objGuiaWs, string sInstancia, int iType)
    {
        try
        {

            //Se instancia la clase
            Conexion objConexion = new Conexion();
            //Si es tipo 1, entonces se guarda la informacion con los mismos errores
            if (iType == 1)
            {
                //Se recorre el listado de guias
                foreach (GuiaWs cGuia in objGuiaWs.lstGuias)
                {
                    //Se crea la query
                    string sQuery = "insert into tLogRecepcionGuia values('" + objGuiaWs.sRefAdministrativa + "','" + objGuiaWs.sRefOperativa + "','" + objGuiaWs.iIdRefLogistica.ToString() + "'," +
                    "'" + cGuia.sGuiaMaster + "','" + cGuia.sGuiaHouse + "','" + cGuia.sMotivo + "','" + cGuia.sIdEstatusGuia + "','" + sInstancia + "',GETDATE(),'" + objGuiaWs.sMensaje + "')";
                    //Se ejecuta la query
                    objConexion.ejecutarComando(sQuery);
                }
            }
            else// Si no es tipo 1, si guarda informacion de cada error por guia
            {
                //Se recorre el listado de guias
                foreach (GuiaWs cGuia in objGuiaWs.lstGuias)
                {
                    //Se crea la query
                    string sQuery = "insert into tLogRecepcionGuia values('" + objGuiaWs.sRefAdministrativa + "','" + objGuiaWs.sRefOperativa + "','" + objGuiaWs.iIdRefLogistica.ToString() + "'," +
                    "'" + cGuia.sGuiaMaster + "','" + cGuia.sGuiaHouse + "','" + cGuia.sMotivo + "','" + cGuia.sIdEstatusGuia + "','" + sInstancia + "',GETDATE(),'" + cGuia.sMensaje + "')";
                    //Se ejecuta la query
                    objConexion.ejecutarComando(sQuery);
                }
            }

            
            return "1";
        }
        catch(Exception ex)
        {
             return ex.ToString();
        }
    }
}