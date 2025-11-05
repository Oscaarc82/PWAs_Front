using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de Conexion_SUN
/// </summary>
public class Conexion_SUN
{
    SqlConnection conexion;
    SqlCommand comando;
    SqlCommand comandoSP;
    SqlDataReader leer;
    SqlDataAdapter adaptador;

    string conn;
    public Conexion_SUN()
    {
        this.conn = "DB_NADSIConnectionString_SUN";
    }

    //Metodo para abrir la conexion
    public string abrirConexion()
    {
        conexion = new SqlConnection(ConfigurationManager.ConnectionStrings[conn].ConnectionString);

        try
        {
            conexion.Open();
            return "1"; //Exito en la conexion
        }
        catch (Exception ex)
        {
            Console.Write(ex.Message);
            return "Error al abrir la BD: " + ex.Message; //Error en la conexion
        }

    }

    //Metodo para cerrar la conexion
    public string cerrarConexion()
    {
        try
        {
            conexion.Close();
            return "1";//Exito
        }
        catch (Exception ex)
        {
            return "Error al cerrar Conexion: " + ex.Message;
        }

    }

    //Metodo para ejecutar consulta y regresa multiples registros en un DataTable
    public DataTable ejecutarConsultaRegistroMultiplesData(string query)
    {
        DataTable res = new DataTable();
        try
        {
            abrirConexion();

            comando = new SqlCommand(query, conexion);

            comando.CommandTimeout = 300;

            adaptador = new SqlDataAdapter(comando);

            adaptador.Fill(res);

        }
        catch 
        {
            res = null;
        }
        finally
        {
            cerrarConexion();
        }

        return res;

    }
}