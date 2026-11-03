using System;
using System.Configuration;
using System.Diagnostics;
using System.Text;
using System.Threading;
using System.Xml.Linq;
using eSocket;
using GrandCinemasKioskWPF.Logging;
using Newtonsoft.Json;

namespace GrandCinemasKioskWPF;

public static class KnetMethodsHelper
{
	private static string TerminalId = ConfigurationManager.AppSettings["TerminalId"].ToString();

	private static string PaymentTerminalTimeOut = ConfigurationManager.AppSettings["PaymentTerminalTimeOut"].ToString();

	private static ErrorLog ErrorLog = new ErrorLog();

	private static string errorLog = string.Empty;

	private static eSocketClient client;

	public static bool isTcpSuccess = false;

	public static void PaymentInit()
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		Utility utility = new Utility();
		XDocument xDocument = XmlRequest.Initialization(TerminalId);
		Log.EposInitXmlReq = string.Empty;
		if (client != null)
		{
			return;
		}
		client = new eSocketClient();
		if (!client.IsConnected)
		{
			isTcpSuccess = client.Connect();
			if (client.IsConnected)
			{
				try
				{
					client.TcpWrite(Utility.XmlToBytes(xDocument));
					Thread thread = new Thread(client.TcpRead);
					thread.Name = "TcpReaderThread";
					Utility.Log("Starting reading thread..");
					thread.Start();
					Log.EposInitXmlReq = utility.ToXmlString(xDocument);
					KnetWrapper.timer = new Stopwatch();
					KnetWrapper.timer.Start();
					KnetWrapper.EposInitResponseTimer.Interval = 1000.0;
					KnetWrapper.EposInitResponseTimer.Elapsed += EposInitResponseTimer_Tick;
					KnetWrapper.EposInitResponseTimer.Start();
					return;
				}
				catch (Exception value)
				{
					string text = $"Exception : {JsonConvert.SerializeObject(value)} Request : {utility.ToXmlString(xDocument)} -> Response : {empty}";
					ErrorLog.ErrorLogMesaage("KnetMethodsHelper  ", "callCheckTerminal (Exception block)", string.Format("{0}: {1}", utility.GetTcpHostDetails(), "PaymentInit() > ShowLastResponse.eSocketClient: " + text));
					return;
				}
				finally
				{
					string text2 = $"Request : {utility.ToXmlString(xDocument)} -> Response : {empty}";
					ErrorLog.ErrorLogMesaage("KnetMethodsHelper  ", "callCheckTerminal (finally block)", string.Format("{0}: {1}", utility.GetTcpHostDetails(), "PaymentInit() > ShowLastResponse.eSocketClient: " + text2));
				}
			}
			Log.InfoLog("METHOD - KnetTerminalInit() -> ENTERED - PaymentInit() NOT CALLED DUE TO TCP CONNECTION FAILED");
		}
		else
		{
			isTcpSuccess = client.IsConnected;
		}
	}

	public static void RequestPayment(string amount, string trasactionid)
	{
		Utility utility = new Utility();
		XDocument xDocument = XmlRequest.Payment(amount, TerminalId, trasactionid);
		try
		{
			client.TcpWrite(Utility.XmlToBytes(xDocument));
			Log.EposPaymentXmlReq = utility.ToXmlString(xDocument);
			Log.InfoLog(string.Format("Time Stamp :[{0}] - " + ((!string.IsNullOrEmpty(Log.OrderID)) ? ("INJIN-ORDERID : [" + Log.OrderID + "] -") : "") + " Method : RequestPayment() -> STARTED -> Request : {1}", DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt"), utility.ToXmlString(xDocument)));
		}
		catch (Exception value)
		{
			string text = $"Exception : {JsonConvert.SerializeObject(value)} Request : {utility.ToXmlString(xDocument)}";
			ErrorLog.ErrorLogMesaage("KnetMethodsHelper  ", "RequestPayment (Exception block)", string.Format("{0}: {1}", utility.GetTcpHostDetails(), "RequestPayment() > ShowLastResponse.eSocketClient: " + text));
		}
		finally
		{
			string text2 = $"Request : {utility.ToXmlString(xDocument)} ";
			ErrorLog.ErrorLogMesaage("KnetMethodsHelper  ", "RequestPayment (finally block)", string.Format("{0}: {1}", utility.GetTcpHostDetails(), "RequestPayment() > ShowLastResponse.eSocketClient: " + text2));
		}
	}

	public static void CloseTerminal()
	{
		try
		{
			Log.EposCloseXmlReq = string.Empty;
			if (client.IsConnected)
			{
				XDocument xDocument = XmlRequest.Close(TerminalId);
				Utility utility = new Utility();
				client.TcpWrite(Utility.XmlToBytes(xDocument));
				Log.EposCloseXmlReq = utility.ToXmlString(xDocument);
				client.tcpClient.Close();
			}
			else
			{
				Log.InfoLog("METHOD - KnetCloseTerminal() -> ENTERED - CloseTerminal() NOT CALLED DUE TO TCP CONNECTION FAILED");
			}
		}
		catch (Exception ex)
		{
			ErrorLog.ErrorLogMesaage("CloseTerminal-start  ", "CloseTerminal  ", ex.Message);
		}
	}

	public static string ShowLastResponse(string parentMethod, bool stoplog = false)
	{
		Utility utility = new Utility();
		string result = string.Empty;
		string text = string.Empty;
		Exception ex = null;
		try
		{
			lock (client.ReceivedMessages)
			{
				if (client.ReceivedMessages.Count > 0)
				{
					text = Encoding.ASCII.GetString(client.LastMessage);
					result = Utility.BytesToXml(client.LastMessage).ToString();
				}
				else
				{
					result = "No messages received, if you were expecting an INIT response, perhaps the device is still initializing?";
				}
			}
		}
		catch (Exception ex2)
		{
			ex = ex2;
		}
		finally
		{
			if (!stoplog || (ex != null && ex.Message.Length > 0))
			{
				Log.InfoLog(string.Format("Time Stamp :[{0}] - Method :{1} -> ShowLastResponse() -> Response : {2}", DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt"), parentMethod, (!string.IsNullOrEmpty(text)) ? text.TrimStart().TrimEnd() : "EMPTY"), ex);
			}
		}
		return result;
	}

	private static void EposInitResponseTimer_Tick(object sender, EventArgs e)
	{
		KnetWrapper.WebResponse webResponse = new KnetWrapper.WebResponse();
		webResponse.code = "500";
		KnetWrapper.InitRespone initRespone = new KnetWrapper.InitRespone();
		string empty = string.Empty;
		string empty2 = string.Empty;
		bool flag = false;
		KnetWrapper.PaymentEventRespone paymentEventRespone = new KnetWrapper.PaymentEventRespone();
		KnetWrapper.PaymentResponse paymentResponse = new KnetWrapper.PaymentResponse();
		string text = ShowLastResponse($"Attempt :[{Convert.ToInt32(KnetWrapper.timer.Elapsed.TotalSeconds)}] KnetTerminalInit -> PaymentInit() -> EposInitResponseTimer_Tick -> ", stoplog: true);
		bool flag2 = (text.Contains("Esp:Event") ? true : false);
		bool flag3 = (text.Contains("Esp:Error") ? true : false);
		bool flag4 = (text.Contains("Esp:Admin") ? true : false);
		if (!text.StartsWith("No messages received"))
		{
			if (flag3)
			{
				empty2 = KnetWrapper.XmlToJsonString(KnetWrapper.XmlStringToXmlDocument(text));
				paymentEventRespone = JsonConvert.DeserializeObject<KnetWrapper.PaymentEventRespone>(empty2);
				webResponse.rawpgrespone = text;
				webResponse.code = "500";
				webResponse.message = $"{paymentEventRespone.EspError.ActionCode} - {paymentEventRespone.EspError.Description}";
				webResponse.data = JsonConvert.DeserializeObject<KnetWrapper.InitRespone>(empty2);
				flag = true;
				eSocketClient.IsPayDeviceInitialized = false;
				eSocketClient.IsPayDeviceInitTimeOut = false;
			}
			else if (flag4)
			{
				empty2 = KnetWrapper.XmlToJsonString(KnetWrapper.XmlStringToXmlDocument(text));
				initRespone = JsonConvert.DeserializeObject<KnetWrapper.InitRespone>(empty2);
				webResponse.rawpgrespone = text;
				webResponse.code = ((!string.IsNullOrEmpty(initRespone.EspAdmin.ActionCode) && initRespone.EspAdmin.Action == "INIT" && initRespone.EspAdmin.ActionCode == "APPROVE") ? "200" : "500");
				webResponse.message = initRespone.EspAdmin.ActionCode;
				webResponse.data = JsonConvert.DeserializeObject<KnetWrapper.InitRespone>(empty2);
				flag = true;
				eSocketClient.IsPayDeviceInitialized = webResponse.code == "200";
				eSocketClient.IsPayDeviceInitTimeOut = false;
			}
		}
		if (KnetWrapper.timer.Elapsed.TotalSeconds > (double)Convert.ToInt32(PaymentTerminalTimeOut))
		{
			webResponse.code = "500";
			webResponse.message = "Manual timeout triggered no response form payment device.";
			flag = true;
			eSocketClient.IsPayDeviceInitialized = false;
			eSocketClient.IsPayDeviceInitTimeOut = true;
		}
		if (flag)
		{
			KnetWrapper.EposInitResponseTimer.Stop();
			KnetWrapper.timer.Stop();
			string text2 = JsonConvert.SerializeObject(webResponse);
			if (webResponse.code == "500")
			{
				Log.InfoLog("KNET INIT FAILED");
			}
			Log.EposInitLog("Epos Init Response Timer_Tick", Log.EposInitXmlReq, webResponse, KnetWrapper.timer.Elapsed.TotalSeconds);
			MainWindow.AppNextFlow();
		}
	}

	private static void EposCloseResponseTimer_Tick(object sender, EventArgs e)
	{
		KnetWrapper.WebResponse webResponse = new KnetWrapper.WebResponse();
		webResponse.code = "500";
		KnetWrapper.InitRespone initRespone = new KnetWrapper.InitRespone();
		string empty = string.Empty;
		string empty2 = string.Empty;
		bool flag = false;
		KnetWrapper.PaymentEventRespone paymentEventRespone = new KnetWrapper.PaymentEventRespone();
		KnetWrapper.PaymentResponse paymentResponse = new KnetWrapper.PaymentResponse();
		string text = ShowLastResponse($"Attempt :[{Convert.ToInt32(KnetWrapper.timer.Elapsed.TotalSeconds)}] KnetCloseTerminal -> CloseTerminal() -> EposCloseResponseTimer_Tick -> ", stoplog: true);
		bool flag2 = (text.Contains("Esp:Event") ? true : false);
		bool flag3 = (text.Contains("Esp:Error") ? true : false);
		bool flag4 = (text.Contains("Esp:Admin") ? true : false);
		if (!text.StartsWith("No messages received"))
		{
			if (flag3)
			{
				empty2 = KnetWrapper.XmlToJsonString(KnetWrapper.XmlStringToXmlDocument(text));
				paymentEventRespone = JsonConvert.DeserializeObject<KnetWrapper.PaymentEventRespone>(empty2);
				webResponse.rawpgrespone = text;
				webResponse.code = "500";
				webResponse.message = $"{paymentEventRespone.EspError.ActionCode} - {paymentEventRespone.EspError.Description}";
				webResponse.data = JsonConvert.DeserializeObject<KnetWrapper.InitRespone>(empty2);
				flag = true;
			}
			else if (flag4)
			{
				empty2 = KnetWrapper.XmlToJsonString(KnetWrapper.XmlStringToXmlDocument(text));
				initRespone = JsonConvert.DeserializeObject<KnetWrapper.InitRespone>(empty2);
				webResponse.rawpgrespone = text;
				webResponse.code = ((!string.IsNullOrEmpty(initRespone.EspAdmin.ActionCode) && initRespone.EspAdmin.Action == "INIT" && initRespone.EspAdmin.ActionCode == "APPROVE") ? "200" : "500");
				webResponse.message = initRespone.EspAdmin.ActionCode;
				webResponse.data = JsonConvert.DeserializeObject<KnetWrapper.InitRespone>(empty2);
				flag = true;
			}
		}
		if (KnetWrapper.timer_close.Elapsed.TotalSeconds > (double)Convert.ToInt32(PaymentTerminalTimeOut))
		{
			webResponse.code = "500";
			webResponse.message = "Manual timeout triggered no response form payment device.";
			flag = true;
		}
		if (flag)
		{
			KnetWrapper.EposCloseResponseTimer.Stop();
			KnetWrapper.timer_close.Stop();
			string text2 = JsonConvert.SerializeObject(webResponse);
			Log.EposInitLog("Epos Close Response Timer_Tick", Log.EposCloseXmlReq, webResponse, KnetWrapper.timer_close.Elapsed.TotalSeconds);
		}
	}
}
