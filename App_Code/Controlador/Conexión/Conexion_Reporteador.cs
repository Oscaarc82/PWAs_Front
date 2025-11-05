using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Reflection;
using System.Net;

/// <summary>
/// Descripción breve de Conexion_Reporteador
/// </summary>
public class Conexion_Reporteador
{
    SqlConnection conexion;
    SqlCommand comando;
    SqlCommand comandoSP;
    SqlDataReader leer;
    SqlDataAdapter adaptador;

    string conn;

    //Contructor de conexion.
    public Conexion_Reporteador()
    {
        this.conn = "DB_NADSIConnectionString_Report";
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

    //Metodo para ejecutar consulta y regresar un solo registro
    public string[] ejecutarConsultaRegistroSimple(string query)
    {
        string[] res = new string[2];
        string resCon;
        resCon = abrirConexion();
        string msj;
        if (resCon == "1")
        {
            comando = new SqlCommand(query, conexion);
            comando.CommandTimeout = 90000;
            try
            {
                leer = comando.ExecuteReader();

                if (leer.HasRows)
                {
                    while (leer.Read())
                    {
                        res[1] = leer.GetValue(0).ToString();
                    }
                }
                else
                {
                    res[1] = "";
                }
                //comando.ExecuteNonQuery();
                msj = "1"; //Exito al ejecutar comando
            }
            catch (Exception ex)
            {
                msj = "Error al ejecutar comando: " + ex.Message; //Error
                res[1] = "";
            }
            finally
            {
                cerrarConexion();
            }
        }
        else
        {
            msj = "Error al abrir la BD y ejecutar la consulta registro: " + res; //Error al abrir la conexion
            res[1] = "";
        }

        res[0] = msj;

        return res;

    }

    //Metodo para ejecutar consulta y regresa multiples registros
    public List<string> ejecutarConsultaRegistroMultiples(string query)
    {
        List<string> res = new List<string>();
        res.Add("");
        string resCon;
        resCon = abrirConexion();
        string msj;
        if (resCon == "1")
        {
            comando = new SqlCommand(query, conexion);

            try
            {
                leer = comando.ExecuteReader();

                if (leer.HasRows)
                {
                    while (leer.Read())
                    {
                        for (int i = 0; i < leer.FieldCount; i++)
                        {
                            res.Add(leer.GetValue(i).ToString());
                        }

                    }
                }
                //comando.ExecuteNonQuery();
                msj = "1"; //Exito al ejecutar comando
            }
            catch (Exception ex)
            {
                msj = "Error al ejecutar comando: " + ex.Message; //Error
            }
            finally
            {
                cerrarConexion();
            }
        }
        else
        {
            msj = "Error al abrir la BD y ejecutar la consulta registro: " + res; //Error al abrir la conexion
        }

        res[0] = msj;

        return res;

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
        finally
        {
            cerrarConexion();
        }

        return res;

    }

    public string ejecutaRecuperaObjetoLista<T>(string query, string[] atributos, List<T> Lista) where T : new()
    {
        try
        {
            abrirConexion();
            comando = new SqlCommand(query, conexion);
            comando.CommandType = CommandType.Text;
            comando.CommandTimeout = 120000;
            leer = comando.ExecuteReader();

            while (leer.Read())
            {
                var Data = new T();

                PropertyInfo[] Properties = Data.GetType().GetProperties();
                foreach (var p in Properties)
                {
                    if (Array.IndexOf(atributos, p.Name) >= 0)
                    {
                        if (!leer.IsDBNull(Array.IndexOf(atributos, p.Name)))
                            //se parsea el valor del reader al tipo de dato de la clase
                            p.SetValue(Data, Convert.ChangeType(leer.GetValue(Array.IndexOf(atributos, p.Name)), p.PropertyType, null), null);
                    }
                }
                Lista.Add(Data);
            }

            return "1";
        }
        catch (Exception ex)
        {
            return ex.Message.ToString();
        }
        finally
        {
            cerrarConexion();
        }
    }

    //MEtodo para ejecutar precedimiento almacenado y retornar multiples registrs en un DataTable
    public DataTable ejecutarProcRegistroMultiplesData()
    {
        DataTable res = new DataTable();
        try
        {
            comandoSP.CommandTimeout = 300;
            adaptador = new SqlDataAdapter(comandoSP);
            adaptador.Fill(res);
        }
        catch(Exception ex)
        {
            res = null;
        }
        finally
        {
            cerrarConexion();
        }

        return res;
    }

    /**********************************************************************************************
     Metodos para llamar procedimientos almacenados
     **********************************************************************************************/
    //Metodo para inicializar un procedimiento almacenado
    public string generarSP(string nombreSP, int timeout, bool bAsignarTO = false)
    {
        string msj;
        string con = abrirConexion();
        if (con == "1")
        {
            try
            {
                comandoSP = new SqlCommand(nombreSP, conexion);
                if (timeout > 0 || bAsignarTO)
                {
                    comandoSP.CommandTimeout = timeout;
                }

                comandoSP.CommandType = CommandType.StoredProcedure;
                msj = "1";
            }
            catch (Exception ex)
            {
                msj = "Erro generar SP: " + ex.Message;
            }
        }
        else
        {
            msj = "Error con proc_ :" + con;
        }


        return msj;

    }

    //Metodo para agregar parametros al SP
    public void agregarParametroSP(string variableProc, SqlDbType tipoSql, string valor)
    {
        comandoSP.Parameters.Add(variableProc, tipoSql).Value = valor;
    }

    //Metodo para agregar parametros al SP
    public void agregarParametroSPBytes(string variableProc, SqlDbType tipoSql, Byte[] bytes)
    {
        comandoSP.Parameters.Add(variableProc, tipoSql).Value = bytes;
    }

    public void agregarParametroSPTabla(string variableProc, DataTable valor)
    {
        comandoSP.Parameters.AddWithValue(variableProc, valor);
    }

    //Metodo para ejecutar el procedimento almacenado
    public string ejecutarProc()
    {
        string msj;

        try
        {
            comandoSP.ExecuteNonQuery();
            msj = "1";
        }
        catch (Exception ex)
        {
            msj = ex.Message;
        }
        finally
        {
            cerrarConexion();
        }

        return msj;
    }
    public string ejecutarProcRecuperarObjeto<Object>(string[] atributos, Object obj)
    {
        string msj;
        try
        {
            //ejecuta el procedimiento 
            leer = comandoSP.ExecuteReader();
            //valida si tiene informacion la consulta
            if (leer.HasRows)
            {
                //recorre las columnas
                while (leer.Read())
                {
                    var Data = obj;
                    PropertyInfo[] Properties = Data.GetType().GetProperties();
                    //recorre el objeto para agregar los valores 
                    foreach (var p in Properties)
                    {
                        if (Array.IndexOf(atributos, p.Name) >= 0)
                        {
                            if (!leer.IsDBNull(Array.IndexOf(atributos, p.Name)))
                                //se parsea el valor del reader al tipo de dato de la clase
                                p.SetValue(Data, Convert.ChangeType(leer.GetValue(Array.IndexOf(atributos, p.Name)), p.PropertyType, null), null);
                        }
                    }
                    obj = Data;
                }
            }
            msj = "1";
        }
        catch (Exception ex)
        {
            msj = ex.Message;
        }
        finally
        {
            //cierra la conexion
            cerrarConexion();
        }

        return msj;
    }
    public string ejecutaProcRecuperaObjetoLista<T>(string[] atributos, List<T> Lista) where T : new()
    {
        try
        {
            //ejecuta el procedimiento 
            leer = comandoSP.ExecuteReader();

            while (leer.Read())
            {
                var Data = new T();

                PropertyInfo[] Properties = Data.GetType().GetProperties();
                foreach (var p in Properties)
                {
                    if (Array.IndexOf(atributos, p.Name) >= 0)
                    {
                        if (!leer.IsDBNull(Array.IndexOf(atributos, p.Name)))
                            //se parsea el valor del reader al tipo de dato de la clase
                            p.SetValue(Data, Convert.ChangeType(leer.GetValue(Array.IndexOf(atributos, p.Name)), p.PropertyType, null), null);
                    }
                }
                Lista.Add(Data);
            }

            return "1";
        }
        catch (Exception ex)
        {
            return ex.Message.ToString();
        }
        finally
        {
            cerrarConexion();
        }
    }
    public string[] ejecutarConsultaRegistroSimpleProc()
    {
        string[] res = new string[2];
        string resCon;
        string msj;
        try
        {
            leer = comandoSP.ExecuteReader();

            if (leer.HasRows)
            {
                while (leer.Read())
                {
                    res[1] = leer.GetValue(0).ToString();
                }
            }
            else
            {
                res[1] = "";
            }
            //comando.ExecuteNonQuery();
            msj = "1"; //Exito al ejecutar comando
        }
        catch (Exception ex)
        {
            msj = "Error al ejecutar comando: " + ex.Message; //Error
            res[1] = "";
        }
        finally
        {
            cerrarConexion();
        }

        res[0] = msj;

        return res;

    }
}