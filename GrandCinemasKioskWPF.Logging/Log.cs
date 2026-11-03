using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Text;
using System.Threading;
using System.Xml.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace GrandCinemasKioskWPF.Logging;

public static class Log
{
	private static string workStationID = ConfigurationManager.AppSettings["WorkStationID"].ToString();

	private static string CinemaID = ConfigurationManager.AppSettings["CinemaID"].ToString();

	public static string OrderID { get; set; }

	public static DateTime ReqTime { get; set; }

	public static DateTime ResTime { get; set; }

	public static string BufferText { get; set; }

	public static string EposInitXmlReq { get; set; }

	public static string EposCloseXmlReq { get; set; }

	public static string EposPaymentXmlReq { get; set; }

	public static bool isImageError { get; set; }

	public static void GeideaLog(string method, dynamic requestobj, dynamic responseobj, string extrainfo = "", Exception exception = null)
	{
		string text = Log.SerializeObject(requestobj);
		string text2 = Log.SerializeObject(responseobj);
		BufferText = string.Empty;
		BufferText = text;
		string arg = DateTime.Now.ToString("dd-MMM-yyyy");
		string text3 = AppDomain.CurrentDomain.BaseDirectory + "/Errorlogs/";
		string arg2 = "Info";
		if (!string.IsNullOrEmpty(extrainfo) && extrainfo.Equals("GeideaAPI.api_RequestCOMTrxn"))
		{
			arg2 = ((responseobj != null && Log.PropertyExists(responseobj, "TransactionSuccess") && responseobj.TransactionSuccess == false) ? "Error" : "Info");
		}
		string text4 = $"{arg}_{arg2}_Geidea.txt";
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Time Stamp : " + ReqTime.ToString("dd-MM-yyyy hh:mm:ss tt") + Environment.NewLine);
		stringBuilder.Append("WorkstationID    : " + workStationID);
		stringBuilder.Append(Environment.NewLine);
		stringBuilder.Append("CinemaID         : " + CinemaID);
		stringBuilder.Append(Environment.NewLine);
		stringBuilder.Append("OrderID         : " + OrderID);
		stringBuilder.Append(Environment.NewLine);
		stringBuilder.Append("Method           : " + method + Environment.NewLine);
		if (!string.IsNullOrEmpty(extrainfo))
		{
			stringBuilder.Append("Geidea Method    : " + extrainfo + Environment.NewLine + Environment.NewLine);
		}
		if (!string.IsNullOrEmpty(text))
		{
			stringBuilder.Append("Request: " + ReqTime.ToString("dd-MM-yyyy hh:mm:ss tt") + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append("Buffer Sent : " + JsonPrettify(text) + Environment.NewLine);
			if (method.ToLower().Contains("purchase"))
			{
				stringBuilder.Append("txtype      : " + 0 + Environment.NewLine + Environment.NewLine);
			}
			else if (method.ToLower().Contains("refund"))
			{
				stringBuilder.Append("txtype      : " + 2 + Environment.NewLine + Environment.NewLine);
			}
			else if (method.ToLower().Contains("reversal"))
			{
				stringBuilder.Append("txtype      : " + 3 + Environment.NewLine + Environment.NewLine);
			}
			else
			{
				stringBuilder.Append(Environment.NewLine);
			}
		}
		if (!string.IsNullOrEmpty(text2))
		{
			stringBuilder.Append("Response: " + ResTime.ToString("dd-MM-yyyy hh:mm:ss tt") + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append(JsonPrettify(text2) + Environment.NewLine + Environment.NewLine);
		}
		if (exception != null)
		{
			stringBuilder.Append(Environment.NewLine + "Exception" + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append("Message    : " + exception.Message + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append("StackTrace : " + exception.StackTrace + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append("Source     : " + exception.Source + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append(Environment.NewLine + "Exit Time Stamp: " + DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt") + Environment.NewLine);
		}
		stringBuilder.Append("---------------------------------------------------------------------------" + Environment.NewLine + Environment.NewLine);
		if (!text3.Contains(DateTime.Now.ToString("MMMddyyyy")))
		{
			text3 += DateTime.Now.ToString("MMMddyyyy");
		}
		if (!Directory.Exists(text3))
		{
			Directory.CreateDirectory(text3);
		}
		using StreamWriter streamWriter = new StreamWriter(text3 + "/" + text4, append: true);
		streamWriter.WriteLine(stringBuilder.ToString());
		streamWriter.Close();
	}

	public static void PrintLog(string method, dynamic requestobj, string extrainfo = "", Exception exception = null)
	{
		string text = "";
		text = ((!((requestobj.GetType() == typeof(string)) ? true : false)) ? ((string)Log.SerializeObject(requestobj)) : ((string)requestobj));
		string arg = DateTime.Now.ToString("dd-MMM-yyyy");
		string text2 = AppDomain.CurrentDomain.BaseDirectory + "/Errorlogs/";
		string arg2 = "Info";
		string text3 = $"{arg}_{arg2}_Print.txt";
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Time Stamp : " + ReqTime.ToString("dd-MM-yyyy hh:mm:ss tt") + Environment.NewLine);
		stringBuilder.Append("WorkstationID    : " + workStationID);
		stringBuilder.Append(Environment.NewLine);
		stringBuilder.Append("CinemaID         : " + CinemaID);
		stringBuilder.Append(Environment.NewLine);
		stringBuilder.Append("OrderID          : " + OrderID);
		stringBuilder.Append(Environment.NewLine);
		stringBuilder.Append("Method           : " + method + Environment.NewLine);
		stringBuilder.Append("Current Thread.Name : " + ((!string.IsNullOrEmpty(Thread.CurrentThread.Name)) ? Thread.CurrentThread.Name : ""));
		if (!string.IsNullOrEmpty(extrainfo))
		{
			stringBuilder.Append("Print Type       : " + extrainfo + Environment.NewLine + Environment.NewLine);
		}
		if (!string.IsNullOrEmpty(text))
		{
			stringBuilder.Append("Request: " + ReqTime.ToString("dd-MM-yyyy hh:mm:ss tt") + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append(JsonPrettify(text) + Environment.NewLine + Environment.NewLine);
		}
		if (exception != null)
		{
			stringBuilder.Append(Environment.NewLine + "Exception" + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append("Message    : " + exception.Message + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append("StackTrace : " + exception.StackTrace + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append("Source     : " + exception.Source + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append(Environment.NewLine + "Exit Time Stamp: " + DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt") + Environment.NewLine);
		}
		if (isImageError)
		{
			stringBuilder.Append(Environment.NewLine + "Image Error" + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append("Unable to load QR code image from the given url");
			stringBuilder.Append(Environment.NewLine + "Exit Time Stamp: " + DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt") + Environment.NewLine);
		}
		stringBuilder.Append("---------------------------------------------------------------------------" + Environment.NewLine + Environment.NewLine);
		if (!text2.Contains(DateTime.Now.ToString("MMMddyyyy")))
		{
			text2 += DateTime.Now.ToString("MMMddyyyy");
		}
		if (!Directory.Exists(text2))
		{
			Directory.CreateDirectory(text2);
		}
		using StreamWriter streamWriter = new StreamWriter(text2 + "/" + text3, append: true);
		streamWriter.WriteLine(stringBuilder.ToString());
		streamWriter.Close();
	}

	public static string JsonPrettify(string json)
	{
		using StringReader reader = new StringReader(json);
		using StringWriter stringWriter = new StringWriter();
		JsonTextReader reader2 = new JsonTextReader(reader);
		JsonTextWriter jsonTextWriter = new JsonTextWriter(stringWriter)
		{
			Formatting = Formatting.Indented
		};
		jsonTextWriter.WriteToken(reader2);
		return stringWriter.ToString();
	}

	public static string FormatXml(string xml)
	{
		try
		{
			XDocument xDocument = XDocument.Parse(xml);
			return xDocument.ToString();
		}
		catch (Exception)
		{
			return xml;
		}
	}

	public static dynamic JsonDeserializeObject<T>(string value)
	{
		JsonSerializerSettings settings = new JsonSerializerSettings
		{
			NullValueHandling = NullValueHandling.Ignore,
			Error = (object se, Newtonsoft.Json.Serialization.ErrorEventArgs ev) =>
			{
				ev.ErrorContext.Handled = true;
			}
		};
		return JsonConvert.DeserializeObject<T>(value, settings);
	}

	public static string SerializeObject(object value)
	{
		JsonSerializerSettings settings = new JsonSerializerSettings
		{
			NullValueHandling = NullValueHandling.Ignore,
			Error = (object se, Newtonsoft.Json.Serialization.ErrorEventArgs ev) =>
			{
				ev.ErrorContext.Handled = true;
			}
		};
		return JsonConvert.SerializeObject(value, settings);
	}

	public static bool PropertyExists(dynamic obj, string name)
	{
		if (obj == null)
		{
			return false;
		}
		if (obj is IDictionary<string, object> dictionary)
		{
			return dictionary.ContainsKey(name);
		}
		return obj.GetType().GetProperty(name) != null;
	}

	public static void EposLog(string method, dynamic requestobj, dynamic responseobj, string extrainfo = "", Exception exception = null)
	{
		string text = Log.SerializeObject(requestobj);
		string text2 = Log.SerializeObject(responseobj);
		BufferText = string.Empty;
		BufferText = text;
		string arg = DateTime.Now.ToString("dd-MMM-yyyy");
		string text3 = AppDomain.CurrentDomain.BaseDirectory + "/Errorlogs/";
		string arg2 = "Info";
		string text4 = $"{arg}_{arg2}_KnetEpos.txt";
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format("Time Stamp :[{0}]", DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt")) + Environment.NewLine);
		stringBuilder.Append("WorkstationID    : " + workStationID);
		stringBuilder.Append(Environment.NewLine);
		stringBuilder.Append("CinemaID         : " + CinemaID);
		stringBuilder.Append(Environment.NewLine);
		stringBuilder.Append("OrderID         : " + OrderID);
		stringBuilder.Append(Environment.NewLine);
		stringBuilder.Append("Method           : " + method + Environment.NewLine);
		if (!string.IsNullOrEmpty(extrainfo))
		{
			stringBuilder.Append("Geidea Method    : " + extrainfo + Environment.NewLine + Environment.NewLine);
		}
		if (!string.IsNullOrEmpty(text))
		{
			stringBuilder.Append("Request: " + ReqTime.ToString("dd-MM-yyyy hh:mm:ss tt") + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append("Buffer Sent : " + FormatXml(text) + Environment.NewLine);
		}
		if (!string.IsNullOrEmpty(text2))
		{
			stringBuilder.Append("Response: " + ResTime.ToString("dd-MM-yyyy hh:mm:ss tt") + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append(FormatXml(text2) + Environment.NewLine + Environment.NewLine);
		}
		if (exception != null)
		{
			stringBuilder.Append(Environment.NewLine + "Exception" + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append("Message    : " + exception.Message + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append("StackTrace : " + exception.StackTrace + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append("Source     : " + exception.Source + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append(Environment.NewLine + "Exit Time Stamp: " + DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt") + Environment.NewLine);
		}
		stringBuilder.Append("---------------------------------------------------------------------------" + Environment.NewLine + Environment.NewLine);
		if (!text3.Contains(DateTime.Now.ToString("MMMddyyyy")))
		{
			text3 += DateTime.Now.ToString("MMMddyyyy");
		}
		if (!Directory.Exists(text3))
		{
			Directory.CreateDirectory(text3);
		}
		using StreamWriter streamWriter = new StreamWriter(text3 + "/" + text4, append: true);
		streamWriter.WriteLine(stringBuilder.ToString());
		streamWriter.Close();
	}

	public static void EposInitLog(string method, string xmlrequest, KnetWrapper.WebResponse initRespone, double elapsedtimer, Exception exception = null)
	{
		string arg = DateTime.Now.ToString("dd-MMM-yyyy");
		string text = AppDomain.CurrentDomain.BaseDirectory + "/Errorlogs/";
		string text2 = string.Format("{0}_{1}_KnetEpos.txt", arg, "Info");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format("Time Stamp :[{0}]", DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt")) + Environment.NewLine);
		stringBuilder.Append("WorkstationID    : " + workStationID);
		stringBuilder.Append("Current Thread.Name : " + ((!string.IsNullOrEmpty(Thread.CurrentThread.Name)) ? Thread.CurrentThread.Name : ""));
		stringBuilder.Append(Environment.NewLine);
		stringBuilder.Append(string.Format("Method :{0} -> Response Waited Time : {1}" + Environment.NewLine + "-> Request = {2}  -> Respone[" + DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt") + "]  = {3} ", method, elapsedtimer, FormatXml(xmlrequest), FormatXml(initRespone.rawpgrespone)) + Environment.NewLine);
		if (exception != null)
		{
			stringBuilder.Append(Environment.NewLine + "Exception" + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append("Message    : " + exception.Message + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append("StackTrace : " + exception.StackTrace + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append("Source     : " + exception.Source + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append(Environment.NewLine + "Exit Time Stamp: " + DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt") + Environment.NewLine);
		}
		stringBuilder.Append("---------------------------------------------------------------------------" + Environment.NewLine + Environment.NewLine);
		if (!text.Contains(DateTime.Now.ToString("MMMddyyyy")))
		{
			text += DateTime.Now.ToString("MMMddyyyy");
		}
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		using StreamWriter streamWriter = new StreamWriter(text + "/" + text2, append: true);
		streamWriter.WriteLine(stringBuilder.ToString());
		streamWriter.Close();
	}

	public static void EposCloseLog(string method, string xmlrequest, KnetWrapper.WebResponse initRespone, double elapsedtimer, Exception exception = null)
	{
		string arg = DateTime.Now.ToString("dd-MMM-yyyy");
		string text = AppDomain.CurrentDomain.BaseDirectory + "/Errorlogs/";
		string text2 = string.Format("{0}_{1}_KnetEpos.txt", arg, "Info");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format("Time Stamp :[{0}]", DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt")) + Environment.NewLine);
		stringBuilder.Append("WorkstationID    : " + workStationID);
		stringBuilder.Append("Current Thread.Name : " + ((!string.IsNullOrEmpty(Thread.CurrentThread.Name)) ? Thread.CurrentThread.Name : ""));
		stringBuilder.Append(Environment.NewLine);
		if (xmlrequest.Length > 0 || initRespone.rawpgrespone.Length > 0)
		{
			stringBuilder.Append(string.Format("Method :{0} -> Response Waited Time : {1}" + Environment.NewLine + "-> Request = {2}  -> Respone[" + DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt") + "] = {3} ", method, elapsedtimer, FormatXml(xmlrequest), FormatXml(initRespone.rawpgrespone)) + Environment.NewLine);
		}
		else
		{
			stringBuilder.Append($"Method :{method + Environment.NewLine}");
		}
		if (exception != null)
		{
			stringBuilder.Append(Environment.NewLine + "Exception" + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append("Message    : " + exception.Message + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append("StackTrace : " + exception.StackTrace + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append("Source     : " + exception.Source + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append(Environment.NewLine + "Exit Time Stamp: " + DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt") + Environment.NewLine);
		}
		stringBuilder.Append("---------------------------------------------------------------------------" + Environment.NewLine + Environment.NewLine);
		if (!text.Contains(DateTime.Now.ToString("MMMddyyyy")))
		{
			text += DateTime.Now.ToString("MMMddyyyy");
		}
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		using StreamWriter streamWriter = new StreamWriter(text + "/" + text2, append: true);
		streamWriter.WriteLine(stringBuilder.ToString());
		streamWriter.Close();
	}

	public static void InfoLog(string loginfo, Exception exception = null, bool checkdeletelogs = false)
	{
		string arg = DateTime.Now.ToString("dd-MMM-yyyy");
		string text = AppDomain.CurrentDomain.BaseDirectory + "/Errorlogs/";
		string text2 = string.Format("{0}_{1}_KnetEpos.txt", arg, "Info");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format("Time Stamp :[{0}] - {1}", DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt"), loginfo));
		if (exception != null)
		{
			stringBuilder.Append(Environment.NewLine + "Exception" + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append("Message    : " + exception.Message + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append("StackTrace : " + exception.StackTrace + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append("Source     : " + exception.Source + Environment.NewLine + Environment.NewLine);
			stringBuilder.Append(Environment.NewLine + "Exit Time Stamp: " + DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt") + Environment.NewLine);
			stringBuilder.Append("---------------------------------------------------------------------------" + Environment.NewLine + Environment.NewLine);
		}
		if (!text.Contains(DateTime.Now.ToString("MMMddyyyy")))
		{
			text += DateTime.Now.ToString("MMMddyyyy");
		}
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		using (StreamWriter streamWriter = new StreamWriter(text + "/" + text2, append: true))
		{
			streamWriter.WriteLine(stringBuilder.ToString());
			streamWriter.Close();
		}
		if (checkdeletelogs)
		{
			DeleteLogs();
		}
	}

	private static void DeleteLogs()
	{
		try
		{
			int num = 5;
			if (num <= 0)
			{
				return;
			}
			int num2 = num;
			for (int i = num2; i < num2 + 5; i++)
			{
				string path = AppDomain.CurrentDomain.BaseDirectory + "/Errorlogs/" + DateTime.Now.AddDays(-i).ToString("MMMddyyyy");
				if (Directory.Exists(path))
				{
					Directory.Delete(path, recursive: true);
				}
				string path2 = AppDomain.CurrentDomain.BaseDirectory + "/Errorlogs/ErrorLog_" + DateTime.Now.AddDays(-i).ToString("yyyyMMdd") + ".txt";
				if (Directory.Exists(path2))
				{
					Directory.Delete(path2, recursive: true);
				}
			}
		}
		catch (Exception)
		{
		}
	}
}
