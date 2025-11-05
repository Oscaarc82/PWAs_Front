using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class UsuarioWs
{
    /// <summary>
    /// Constructor
    /// </summary>
    public UsuarioWs() { 
    
    }

    //atributos
    public string sUsuario { get; set; }
    public string sContrasenia { get; set; }

    #region fn_ValidarUsuarioContrasenia
    /// <sumary>
    /// Método para validar usuario y contraseña
    /// </sumary>
    /// <param name="sUsuario">Usuario para consumir WS</param>
    /// <param name="sContrasenia">Contraseña para consumir WS</param>
    /// <returns>Retorna true o false dependiendo si el usuario y la contraseña son correctos</returns>
    public bool fn_ValidarUsuarioContrasenia(UsuarioWs usuarioWs)
    {
        //Consula para obtener datos
        string sQuery = "SELECT usuario, contrasenia FROM tWebService WHERE nombre='ws_nadsi'";
        //Se crea objeto de lista
        List<string> lsCampos;
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se llena la lista 
        lsCampos = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
        if (lsCampos[0].Equals("1"))
        {
            if (lsCampos.Count > 1)
            {
                //Se obtienen y desencriptan usuario y contraseña
                Security secUsuario = new Security(lsCampos[1]);
                Security secContrasenia = new Security(lsCampos[2]);
                //Se valida que el usuario y la contraseña sean correctos
                if (usuarioWs.sUsuario.Equals(secUsuario.DesEncriptar()) && usuarioWs.sContrasenia.Equals(secContrasenia.DesEncriptar()))
                {
                    //Se retorna éxito
                    return true;
                }
                else
                {
                    //Se retorna error
                    return false;
                }
            }
            else
            {
                //Se retorna error
                return false;
            }
        }
        else
        {
            //Se retorna error
            return false;
        }
    }
    #endregion
    /// <summary>
    ///  valida la instancia
    /// </summary>
    /// <param name="sInstancia"></param>
    /// <returns></returns>
    public bool fn_ExisteInstancia(string sInstancia)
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

    public string[] fn_ValidarUsuarioContraseniaN(UsuarioWs oUsuarioWs)
    {
        //Se instancia la clase
        Conexion oConexion = new Conexion();
        //Se crea variable a retornar
        string[] arrResultado = new string[2];
        //Consula para obtener datos
        string sQuery = "SELECT usuario, contrasenia FROM tWebService WHERE nombre='ws_nadsi'";
        //Se crea objeto de lista
        List<string> lsCampos;
        //Se llena la lista 
        lsCampos = oConexion.ejecutarConsultaRegistroMultiples(sQuery);
        if (lsCampos[0].Equals("1"))
        {
            if (lsCampos.Count > 1)
            {
                //Se obtienen y desencriptan usuario y contraseña
                Security secUsuario = new Security(lsCampos[1]);
                Security secContrasenia = new Security(lsCampos[2]);
                //Se valida que el usuario y la contraseña sean correctos
                if (oUsuarioWs.sUsuario.Equals(secUsuario.DesEncriptar()) && oUsuarioWs.sContrasenia.Equals(secContrasenia.DesEncriptar()))
                {

                    //Se retorna éxito
                    arrResultado[0] = "1";
                    arrResultado[1] = "Ejecución correcta";
                }
                else
                {
                    //Se retorna éxito
                    arrResultado[0] = "0";
                    arrResultado[1] = "El usuario o la contraseña son incorrectos";
                }
            }
            else
            {
                //Se retorna éxito
                arrResultado[0] = "0";
                arrResultado[1] = "No existe información de las contraseñas";
            }
        }
        else
        {
            //Se retorna éxito
            arrResultado[0] = "0";
            if (lsCampos[0].Contains("timeout") || lsCampos[0].Contains("tiempo"))
            {
                //Se asigna mensaje de tiempo de espera
                arrResultado[1] = "El tiempo de espera se ha agotado, favor de intentar nuevamente";
            }
            else
            {
                arrResultado[1] = "Ocurrió un error inesperado, favor de intentar nuevamente, !!Si persiste el error favor de comunicarse con el administrador!!";
            }
        }

        //Se devuelve el resultado
        return arrResultado;
    }

    /// <summary>
    /// Método que valida el usuario y devuelve codigo, mensaje y ejecucion
    /// </summary>
    /// <param name="oUsuarioWs"></param>
    /// <returns></returns>
    public string[] fn_ValidarUsuarioContraseniaWS(UsuarioWs oUsuarioWs)
    {
        //Se instancia la clase
        Conexion oConexion = new Conexion();
        //Se crea variable a retornar
        string[] arrResultado = new string[3];
        //Consula para obtener datos
        string sQuery = "SELECT usuario, contrasenia FROM tWebService WHERE nombre='ws_nadsi'";
        //Se crea objeto de lista
        List<string> lsCampos;
        //Se llena la lista 
        lsCampos = oConexion.ejecutarConsultaRegistroMultiples(sQuery);
        if (lsCampos[0].Equals("1"))
        {
            if (lsCampos.Count > 1)
            {
                //Se obtienen y desencriptan usuario y contraseña
                Security secUsuario = new Security(lsCampos[1]);
                Security secContrasenia = new Security(lsCampos[2]);
                //Se valida que el usuario y la contraseña sean correctos
                if (oUsuarioWs.sUsuario.Equals(secUsuario.DesEncriptar()) && oUsuarioWs.sContrasenia.Equals(secContrasenia.DesEncriptar()))
                {

                    //Se retorna éxito
                    arrResultado[0] = "1";
                    arrResultado[1] = "111";
                    arrResultado[2] = "Ejecución correcta";
                }
                else
                {
                    //Se retorna éxito
                    arrResultado[0] = "0";
                    arrResultado[1] = "222";
                    arrResultado[2] = "El usuario o la contraseña son incorrectos";
                }
            }
            else
            {
                //Se retorna éxito
                arrResultado[0] = "0";
                arrResultado[1] = "222";
                arrResultado[2] = "No existe información de las contraseñas";
            }
        }
        else
        {
            //Se retorna éxito
            arrResultado[0] = "0";
            arrResultado[1] = "333";
            if (lsCampos[0].Contains("timeout") || lsCampos[0].Contains("tiempo"))
            {
                //Se asigna mensaje de tiempo de espera
                arrResultado[2] = "El tiempo de espera se ha agotado, favor de intentar nuevamente";
            }
            else
            {
                arrResultado[2] = "Ocurrió un error inesperado, favor de intentar nuevamente, !!Si persiste el error favor de comunicarse con el administrador!!";
            }
        }

        //Se devuelve el resultado
        return arrResultado;
    }

    #region fn_ValidarUsuarioContraseniaGenerico
    /// <sumary>
    /// Método para validar usuario y contraseña de cualquier WS
    /// </sumary>
    /// <param name="sUsuario">Usuario para consumir WS</param>
    /// <param name="sContrasenia">Contraseña para consumir WS</param>
    /// <param name="sNombreWS">Contraseña para consumir WS</param>
    /// <returns>Retorna true o false dependiendo si el usuario y la contraseña son correctos</returns>
    public bool fn_ValidarUsuarioContraseniaGenerico(UsuarioWs usuarioWs,string sNombreWS)
    {
        //Consula para obtener datos
        string sQuery = "SELECT usuario, contrasenia FROM tWebService WHERE nombre='"+ sNombreWS + "'";
        //Se crea objeto de lista
        List<string> lsCampos;
        //Se instancia la conexión
        Conexion objConexion = new Conexion();
        //Se llena la lista 
        lsCampos = objConexion.ejecutarConsultaRegistroMultiples(sQuery);
        if (lsCampos[0].Equals("1"))
        {
            if (lsCampos.Count > 1)
            {
                //Se obtienen y desencriptan usuario y contraseña
                Security secUsuario = new Security(lsCampos[1]);
                Security secContrasenia = new Security(lsCampos[2]);
                //Se valida que el usuario y la contraseña sean correctos
                if (usuarioWs.sUsuario.Equals(secUsuario.DesEncriptar()) && usuarioWs.sContrasenia.Equals(secContrasenia.DesEncriptar()))
                {
                    //Se retorna éxito
                    return true;
                }
                else
                {
                    //Se retorna error
                    return false;
                }
            }
            else
            {
                //Se retorna error
                return false;
            }
        }
        else
        {
            //Se retorna error
            return false;
        }
    }
    #endregion

    #region fn_ValidarCredencialesWS
    /// <summary>
    /// Método que valida el usuario y devuelve codigo, mensaje y ejecucion
    /// </summary>
    /// <param name="oUsuarioWs"></param>
    /// <returns></returns>
    public string[] fn_ValidarCredencialesWS(UsuarioWs oUsuarioWs,string sNombreWS)
    {
        //Se instancia la clase
        Conexion oConexion = new Conexion();
        //Se crea variable a retornar
        string[] arrResultado = new string[3];
        //Consula para obtener datos
        string sQuery = "SELECT usuario, contrasenia FROM tWebService WHERE nombre='"+sNombreWS+"'";
        //Se crea objeto de lista
        List<string> lsCampos;
        //Se llena la lista 
        lsCampos = oConexion.ejecutarConsultaRegistroMultiples(sQuery);
        if (lsCampos[0].Equals("1"))
        {
            if (lsCampos.Count > 1)
            {
                //Se obtienen y desencriptan usuario y contraseña
                Security secUsuario = new Security(lsCampos[1]);
                Security secContrasenia = new Security(lsCampos[2]);
                //Se valida que el usuario y la contraseña sean correctos
                if (oUsuarioWs.sUsuario.Equals(secUsuario.DesEncriptar()) && oUsuarioWs.sContrasenia.Equals(secContrasenia.DesEncriptar()))
                {

                    //Se retorna éxito
                    arrResultado[0] = "1";
                    arrResultado[1] = "111";
                    arrResultado[2] = "Ejecución correcta";
                }
                else
                {
                    //Se retorna éxito
                    arrResultado[0] = "0";
                    arrResultado[1] = "222";
                    arrResultado[2] = "El usuario o la contraseña son incorrectos";
                }
            }
            else
            {
                //Se retorna éxito
                arrResultado[0] = "0";
                arrResultado[1] = "222";
                arrResultado[2] = "No existe información de las contraseñas";
            }
        }
        else
        {
            //Se retorna éxito
            arrResultado[0] = "0";
            arrResultado[1] = "333";
            if (lsCampos[0].Contains("timeout") || lsCampos[0].Contains("tiempo"))
            {
                //Se asigna mensaje de tiempo de espera
                arrResultado[2] = "El tiempo de espera se ha agotado, favor de intentar nuevamente";
            }
            else
            {
                arrResultado[2] = "Ocurrió un error inesperado, favor de intentar nuevamente, !!Si persiste el error favor de comunicarse con el administrador!!";
            }
        }

        //Se devuelve el resultado
        return arrResultado;
    }
    #endregion
}
