using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.IO;
using System.Globalization;

/// <summary>
/// Descripción breve de ReporteMetricaWS
/// </summary>
public class ReporteMetricaWS
{
	public ReporteMetricaWS()
	{
		//
		// TODO: Agregar aquí la lógica del constructor
		//
	}

	public string sFechaFactura { get; set; }
	public string OficinaFacturacion { get; set; }
	public string Capturista { get; set; }
	public string sIdFacturaRPA { get; set; }
	public string UUID { get; set; }
	public string TOTAL { get; set; }
	public string ClienteContable { get; set; }
	public string sAsuntoCorreo { get; set; }
	public string sCuerpoCorreo { get; set; }


	#region GENERAR VALIDACIÓN REPORTE METRICAS FACTURACIÓN
	/// <summary>
	/// Generar validaciones y notificaciones requeridas del reporte
	/// </summary>
	/// <param name="sIdUsuario"></param>
	/// <param name="iIdCliente"></param>
	/// <param name="iIdCapturista"></param>
	/// <param name="iIdOficina"></param>
	/// <param name="sFechaInicio"></param>
	/// <param name="sFechaFin"></param>
	/// <returns></returns>
	public Respuesta fn_GeneraReporteMetricas()
	{
		Respuesta.RespuestaNotificacionesNADSI objRespuesta = new Respuesta.RespuestaNotificacionesNADSI();
		try
		{
			// Instancia clases
			DataTable objDatos = new DataTable();
			ReporteMetricaWS objDatosMetricasWS = new ReporteMetricaWS();
			Conexion objConexion = new Conexion();
			List<string> lstColumnas = new List<string>();

			// Variables
			int numFilas = 0, iEquipo1 = 0, iEquipo2 = 0;
			string sQuery = "", sQueryCo = "", sTablaR1 = "", sTablaR2 = "", sIdfactura1 = "", sIdfactura2 = "";

			//Se realiza consulta que permitira obtener los resgistros a validar
			sQuery = @" Select 
								TFRPA.sCorreo as sCorreo,
								FORMAT(CONVERT (datetime,tft.fechaFactura,20),'dd/MM/yyyy hh:mm:ss') as sFechaFactura, 
								DATEDIFF(hour, tft.fechaFactura, getdate()) as noHoras,
								tof.oficina as OficinaFacturacion,
								(select top 1 tu.nomusuario+' '+tu.appaterno+' '+tu.apmaterno from tUsuarios tu inner join tlogfoliotransitorio tl on tl.idusuario=tu.idusuario where tl.idfoliotransitorio=tfot.idFolioTransitorio order by tl.idLogFolioTransitorio desc)  as Capturista,
								tft.noFactura as sNoFactura, 
								tft.uuid as UUID,
								tft.monto AS TOTAL,
								tc.razonsocial as ClienteContable,
								tfrpa.idFacturaRPA 
 
							 from tFacturaRPA tfrpa
							 inner join tFacturaTimbrador tft on tfrpa.idFacturaTimbrador=tft.idFacturaTimbrador 							
							 inner join tordenventa tv on tft.folioOVNADSI=tv.folioOrdenVenta
							 inner join cOficinaFacturacion tof on tv.idOficina=tof.idOficinaFacturacion
							 inner join tFolioTransitorio tfot on tv.idFolioTransitorio = tfot.idFolioTransitorio							
							 inner join tcliente tc on tc.idCliente=tfot.idCliente
							 where tv.idEstatus in(3,8) and tft.idFacturaTimbrador not in (select idFacturaTimbrador from tLogFacturaRPA where bEnviada = 1)";
							

			// SeColoca datos de consulta en Datatable
			objDatos = objConexion.ejecutarConsultaRegistroMultiplesData(sQuery);

			// Se obtiene el número de filas que contiene el datable.
			numFilas = objDatos.Rows.Count;

			// Se recorren los registros de la tabla para realizar validaciones.
			foreach (DataRow objFila in objDatos.Rows)
			{
				//iColumna = 0;

				// Se recorren las columnas para realiar validaciones
				foreach (DataColumn objColumn in objDatos.Columns)
				{
					// Se valida que entre la columna sUsuario/sCorreo
					if (objColumn.ToString() == "sCorreo")
					{   // Se obtienen datos del registro a utilizar
						string sDato = objFila[objColumn.ToString()].ToString();
						int iHoras = int.Parse(objFila["noHoras"].ToString());

						// Se verifica si el dato esta vacio o null
						if (string.IsNullOrEmpty(sDato))
						{

							// Se verifica si las horas son mayores a 72
							if (iHoras > 72)
							{

								// Se valida a que Equipo de facturación se enviará correo
								if (objFila["OficinaFacturacion"].ToString() != "C2 NUEVO LAREDO")
								{//Equipo 1
									iEquipo1++;

									string sRegistro = "style = 'color: #000000; background-color: #F4F4F4; border-color: #FFFFFF;''";

									// Se llena variable de la tabla
									sTablaR1 += "<tr>" +
										"<td " + sRegistro + " >" + objFila["Capturista"].ToString() + "</td>" +
										"<td " + sRegistro + " >" + objFila["OficinaFacturacion"].ToString() + "</td>" +
										"<td " + sRegistro + " >" + objFila["sFechaFactura"].ToString() + "</td>" +
										"<td " + sRegistro + " >" + objFila["sNoFactura"].ToString() + "</td>" +
										"<td " + sRegistro + " >" + objFila["UUID"].ToString() + "</td>" +
										"<td " + sRegistro + " >" + objFila["ClienteContable"].ToString() + "</td>" +
										"<td " + sRegistro + " >" + objFila["TOTAL"].ToString() + "</td>" +
										 "</tr>";

									//Se agregan a cadena las idFacturaRPA para log
									sIdfactura1 += "," + objFila["idFacturaRPA"].ToString();
									

								}
								else if (objFila["OficinaFacturacion"].ToString() == "C2 NUEVO LAREDO")
								{//Equipo 2
									iEquipo2++;
									string sRegistro = "style = 'color: #000000; background-color: #F4F4F4; border-color: #FFFFFF;''";

									//Se llena variable de la tabla
									sTablaR2 += "<tr>" +
										"<td " + sRegistro + " >" + objFila["Capturista"].ToString() + "</td>" +
										"<td " + sRegistro + " >" + objFila["OficinaFacturacion"].ToString() + "</td>" +
										"<td " + sRegistro + " >" + objFila["sFechaFactura"].ToString() + "</td>" +
										"<td " + sRegistro + " >" + objFila["sNoFactura"].ToString() + "</td>" +
										"<td " + sRegistro + " >" + objFila["UUID"].ToString() + "</td>" +
										"<td " + sRegistro + " >" + objFila["ClienteContable"].ToString() + "</td>" +
										"<td " + sRegistro + " >" + objFila["TOTAL"].ToString() + "</td>" +
										 "</tr>";

									//Se agregan a cadena las idFacturaRPA para log
									sIdfactura2 += "," + objFila["idFacturaRPA"].ToString();
								}
							}
						}
					}
				}
			}

			//--Se envia correo con lista de facturas no enviadas--

			//Se valida a que equipo se le enviara el correo
			if (iEquipo1 > 0)
			{//Envia correo a equipo 1 de facturación
				try
				{

					// Obtener el correo del encargado
					sQueryCo = "SELECT tu.correoElectronico FROM tUsuarios tu WHERE tu.idUsuario in (2, 35, 91)";

					List<string> lstRes = objConexion.ejecutarConsultaRegistroMultiples(sQueryCo);

					//Se verifica si trae resultados
					if (lstRes[0] == "1")
					{
						//Se recorre lista de correos para enviar mensaje a cada uno
						for (int i = 1; i < lstRes.Count; i++)
						{
							
							string sCorreo = lstRes[i];
							//Se construye tabla a enviar
							string sTabla = "<table> ";
							string sEncabezado = "style = 'color: #FFFFFF; background-color: #027AB5; border-color: #FFFFFF;''";
							sTabla += "<tr>" +
											"<td " + sEncabezado + " ><center> Capturista </center></td>" +
											"<td " + sEncabezado + " ><center> Oficina Facturaci&oacute;n </center></td>" +
											"<td " + sEncabezado + " ><center> Fecha Factura </center></td>" +
											"<td " + sEncabezado + " ><center> Factura </center></td>" +
											"<td " + sEncabezado + " ><center> UUID </center></td>" +
											"<td " + sEncabezado + " ><center> Cliente Contable </center></td>" +
											"<td " + sEncabezado + " ><center> TOTAL </center></td>" +
									  "</tr>" + sTablaR1;

							sTabla += "</table>";

							// Enviar correo a encargado
							Email objEmail = new Email("Facturas pendientes de enviar al cliente");
							objEmail.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.Normal);
							objEmail._AddTo(sCorreo);
							//objEmail._AddCC(sCorreo);
							string sHtml = "<html>";
							sHtml += "<h2>\"Facturas pendientes de enviar al cliente\"</h2>";
							sHtml += "Se hace de su conocimiento que las facturas abajo mencionadas no fueron enviadas al cliente:" +
								"<br><br>" + sTabla;
							sHtml += "</html>";
							objEmail._AddBody(sHtml);
							objEmail.sendMail();

							//Se agregan datos a variables para retornar y se agrega registro en log
							objRespuesta.sMensaje = "Notificación enviada exitosamente";
							objRespuesta.bError = false;
							objDatosMetricasWS.sIdFacturaRPA = sIdfactura1.Remove(0, 1);

							fn_RegistrarLogFacturaRPA(objDatosMetricasWS, "1");
						}
					}
					else
					{
						//se llenan variables para retornar y se registra en log
						objRespuesta.bError = true;
						objRespuesta.sMensaje = "Error al enviar correo";
						objDatosMetricasWS.sIdFacturaRPA = sIdfactura1.Remove(0, 1);
						//registra error al enviar
						fn_RegistrarLogFacturaRPA(objDatosMetricasWS,"0");
					}
				}
				catch (Exception ex)
				{
					//se llenan variables para retornar y se registra en log
					objRespuesta.bError = true;
					objRespuesta.sMensaje = "Error al enviar correo: "+ ex.Message;
					objDatosMetricasWS.sIdFacturaRPA = sIdfactura1.Remove(0, 1);
					//registra error al enviar
					fn_RegistrarLogFacturaRPA(objDatosMetricasWS, "0");
				}
			}

			if (iEquipo2 > 0)
			{//Envia correo a equipo 2 de facturación
				try
				{
					// Obtener el correo del encargado
					sQueryCo = "SELECT tu.correoElectronico FROM tUsuarios tu WHERE tu.idUsuario in (34,195)";

					List<string> lstRes2 = objConexion.ejecutarConsultaRegistroMultiples(sQueryCo);
					//Se valida que traiga algun resultado
					if (lstRes2[0] == "1")
					{
						//Se recorre lista de correos para enviar mensaje a cada uno
						for (int i = 1; i < lstRes2.Count; i++)
						{

							string sCorreo2 = lstRes2[i];
							//Se construye tabla a enviar
							string sTabla = "<table> ";
							string sEncabezado = "style = 'color: #FFFFFF; background-color: #027AB5; border-color: #FFFFFF;''";
							sTabla += "<tr>" +
											"<td " + sEncabezado + " ><center> Capturista </center></td>" +
											"<td " + sEncabezado + " ><center> Oficina Facturaci&oacute;n </center></td>" +
											"<td " + sEncabezado + " ><center> Fecha Factura </center></td>" +
											"<td " + sEncabezado + " ><center> Factura </center></td>" +
											"<td " + sEncabezado + " ><center> UUID </center></td>" +
											"<td " + sEncabezado + " ><center> Cliente Contable </center></td>" +
											"<td " + sEncabezado + " ><center> TOTAL </center></td>" +
									  "</tr>" + sTablaR2;

							sTabla += "</table>";

							// Enviar correo a encargado
							Email objEmail = new Email("Facturas pendientes de enviar al cliente");
							objEmail.fn_IniciarConfiguracionCorreo(true, System.Net.Mail.MailPriority.Normal);
							objEmail._AddTo(sCorreo2);
							//objEmail._AddCC(sCorreo);
							string sHtml = "<html>";
							sHtml += "<h2>\"Facturas pendientes de enviar al cliente\"</h2>";
							sHtml += "Se hace de su conocimiento que las facturas abajo mencionadas no fueron enviadas al cliente:" +
								"<br><br>" + sTabla;
							sHtml += "</html>";
							objEmail._AddBody(sHtml);
							objEmail.sendMail();

							//Se agregan datos a variables para retornar y se agrega registro en log
							objRespuesta.sMensaje = "Notificación enviada exitosamente";
							objRespuesta.bError = false;
							objDatosMetricasWS.sIdFacturaRPA = sIdfactura2.Remove(0, 1);

							fn_RegistrarLogFacturaRPA(objDatosMetricasWS, "1");
						}
					}
					else
					{
						//se llenan variables para retornar y se registra en log
						objRespuesta.bError = true;
						objRespuesta.sMensaje = "Error al enviar correo";
						objDatosMetricasWS.sIdFacturaRPA = sIdfactura2.Remove(0, 1);
						//registra error al enviar
						fn_RegistrarLogFacturaRPA(objDatosMetricasWS, "0");
					}

				}
				catch (Exception ex)
				{
					//se llenan variables para retornar y se registra en log
					objRespuesta.bError = true;
					objRespuesta.sMensaje = "Error al enviar correo: " + ex.Message;
					objDatosMetricasWS.sIdFacturaRPA = sIdfactura2.Remove(0, 1);
					//registra error al enviar
					fn_RegistrarLogFacturaRPA(objDatosMetricasWS, "0");
				}
			}
		}
		catch (Exception ex)
		{
			objRespuesta.bError = true;
			objRespuesta.sMensaje = ex.Message;
		}

		return objRespuesta;
	}
	#endregion

	/// <summary>
	/// Genera insercion de registro en log de FacturaRPA
	/// </summary>
	/// <param name="cCliente"></param>
	public void fn_RegistrarLogFacturaRPA(ReporteMetricaWS reporteMetricaWS, string sEnviado)
	{
		// se agrega cliente al log
		Conexion objConexion = new Conexion();
		// se declara variable de respuesta
		string sRes;
			
		// se agrega al log
		string sQuery = "insert into tLogFacturaRPA (idFacturaTimbrador,idFacturaRPA,dFechaEnvio,bEnviada)"
				 + "select idFacturaTimbrador, idFacturaRPA, getdate(), " + sEnviado + "from tFacturaRPA where idFacturaRPA in (" + reporteMetricaWS.sIdFacturaRPA + ")";
		
		//ejecuta query
		sRes = objConexion.ejecutarComando(sQuery);

	}

}