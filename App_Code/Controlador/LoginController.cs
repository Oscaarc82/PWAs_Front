using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;

/// <summary>
/// Description résumée de LoginController
/// </summary>
public class LoginController
{  

    public LoginController()
    {
        //
        // TODO: ajoutez ici la logique du constructeur
        //
    }

    public bool RegistroUsuario(UsuarioNvo usuario)
    {
        HttpWebRequest qRequest = null;
        HttpWebResponse qResponse = null;
        bool bRegistro = false;
        string sUrlAPI = ConfigurationManager.AppSettings["APIbaseUrl"];
        string url = sUrlAPI + "Usuarios/AltaUsuario";

        try
        {
            qRequest = (HttpWebRequest)WebRequest.Create(url);
            qRequest.ContentType = "application/json";
            qRequest.Accept = "application/json";
            qRequest.Method = "POST";
            qRequest.Timeout = 28800000;
        }
        catch
        {

        }
    }
}