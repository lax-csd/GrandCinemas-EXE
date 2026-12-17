using System;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Printing;
using System.Text;
using System.Threading;
using System.Timers;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using System.Xml;
using System.Xml.Serialization;
using CefSharp;
using CefSharp.JavascriptBinding;
using CefSharp.Wpf;
using CefSharp.Wpf.Experimental;
using eSocket;
using GrandCinemasKioskWPF.Logging;
using GrandCinemasKioskWPF.Models;
using Newtonsoft.Json;
using SweetAlertSharp;
using SweetAlertSharp.Enums;
using ThoughtWorks.QRCode.Codec;

namespace GrandCinemasKioskWPF;

public partial class MainWindow : Window, IComponentConnector
{
	public class KioskDetails
	{
		public string workstationid { get; set; }

		public string cinemaid { get; set; }
	}

	public class PrintOrderDetails
	{
		public string orderid { get; set; }

		public string bookingid { get; set; }

		public string moviename { get; set; }

		public string movienamearabic { get; set; }

		public string rating { get; set; }

		public string ratingdescription { get; set; }

		public string ratingdescriptionarabic { get; set; }

		public string screen { get; set; }

		public string showdate { get; set; }

		public string showtime { get; set; }

		public string currency { get; set; }

		public string[] singletickets { get; set; }

		public string[] groupingtickets { get; set; }

		public string[] fnbitems { get; set; }

		public string qrbookingid { get; set; }

		public string qrcodeurl { get; set; }

		public string cinemaname { get; set; }

		public string allseats { get; set; }

		public string totalticketamount { get; set; }

		public string totalfnbamount { get; set; }

		public string totalbookingfee { get; set; }

		public string grandtotal { get; set; }

		public string terminalid { get; set; }

		public string transactionid { get; set; }

		public string evmtype { get; set; }

		public string retrivalrefno { get; set; }

		public string cardno { get; set; }

		public string panentrymode { get; set; }

		public string evmamount { get; set; }

		public string responsecode { get; set; }

		public string actioncode { get; set; }

		public string authorizationo { get; set; }

		public string cardprocductname { get; set; }

		public string merchantid { get; set; }

		public string evmapplicationlabel { get; set; }

		public string localdate { get; set; }

		public string evmapplicationidentifier { get; set; }
	}

	public class CallbackObjectForJs
	{
		public class KioskTransactionHistory
		{
			public string orderid { get; set; }

			public string response { get; set; }

			public string request { get; set; }

			public string status { get; set; }
		}

		public class KioskPayRequest
		{
			public string invoiceno { get; set; }

			public string orderid { get; set; }

			public string status { get; set; }

			public string reason { get; set; }

			public string cardnomask { get; set; }

			public string cardtype { get; set; }

			public string cardexpiry { get; set; }
		}

		public class PrinterStatus
		{
			public bool isOnline { get; set; }

			public string Message { get; set; }
		}

		private ErrorLog ErrorLog = new ErrorLog();

		private string workStationID = ConfigurationManager.AppSettings["WorkStationID"].ToString();

		private string getMethodBaseAddress = ConfigurationManager.AppSettings["ErrorLogBaseURL"].ToString();

		private string printOption = ConfigurationManager.AppSettings["Printoption"].ToString();

		private string resultString = string.Empty;

		private string errorLog = string.Empty;

		private string TerminalId = ConfigurationManager.AppSettings["TerminalId"].ToString();

		private string PaymentTerminalTimeOut = ConfigurationManager.AppSettings["PaymentTerminalTimeOut"].ToString();

		private string PaymentType = ConfigurationManager.AppSettings["PaymentType"].ToString();

		public void callPayment(string injinorderid, string amount, dynamic trasactionid)
		{
			if (PaymentType == "1")
			{
				if (eSocketClient.IsPayDeviceInitialized)
				{
					string text = (Convert.ToDecimal(amount) * 1000m).ToString("#");
					KnetPayment(injinorderid, text, trasactionid.ToString());
				}
				else
				{
					string text2 = "The payment device is not initialised and cannot proceed with payment.";
					WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)_browser, "winvar.showpaymentdevicealert('" + text2 + "');");
				}
			}
		}

		public void KnetPayment(string injinorderid, string amount, string trasactionid)
		{
			KnetWrapper.WebResponse webResponse = new KnetWrapper.WebResponse();
			webResponse.rawpgrespone = "";
			webResponse.code = "500";
			webResponse.message = "";
			webResponse.data = new { };
			KnetWrapper.PaymentEventRespone paymentEventRespone = new KnetWrapper.PaymentEventRespone();
			KnetWrapper.PaymentResponse paymentResponse = new KnetWrapper.PaymentResponse();
			try
			{
				Log.OrderID = injinorderid;
				int result = -1;
				int.TryParse(amount, out result);
				if (result == -1)
				{
					webResponse.code = "500";
					webResponse.message = "Amount is incorrect format.";
					webResponse.data = new { };
					string text = JsonConvert.SerializeObject(webResponse);
					WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)_browser, "winvar.PaymentResponse(" + text + ");");
					return;
				}
				Log.EposPaymentXmlReq = string.Empty;
				Log.OrderID = string.Empty;
				Log.OrderID = injinorderid;
				KnetMethodsHelper.RequestPayment(amount, trasactionid);
				timer.Stop();
				timer = new Stopwatch();
				timer.Start();
				EposPaymentResponseTimer = new System.Timers.Timer();
				EposPaymentResponseTimer.Interval = 2000.0;
				EposPaymentResponseTimer.Elapsed += EposPaymentResponseTimer_Tick;
				EposPaymentResponseTimer.Start();
			}
			catch (Exception ex)
			{
				webResponse.code = "500";
				webResponse.message = "Error occured while perfoming payment.";
				webResponse.data = ex.Message;
				EposPaymentResponseTimer.Stop();
				timer.Stop();
				string text2 = JsonConvert.SerializeObject(webResponse);
				WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)_browser, "winvar.PaymentResponse(" + text2 + ");");
				ErrorLog.ErrorLogMesaage("MainWindow  ", "callPayment", string.Format("{0}: {1}", Convert.ToString(DateTime.Now), "callPayment > exception: " + JsonConvert.SerializeObject(ex)));
				PaymentErrorToServer("callPayment Exception", JsonConvert.SerializeObject(ex));
			}
		}

		private void EposPaymentResponseTimer_Tick(object sender, EventArgs e)
		{
			KnetWrapper.WebResponse webResponse = new KnetWrapper.WebResponse();
			webResponse.rawpgrespone = "";
			webResponse.code = "500";
			webResponse.message = "";
			webResponse.data = new { };
			bool flag = false;
			KnetWrapper.PaymentEventRespone paymentEventRespone = new KnetWrapper.PaymentEventRespone();
			KnetWrapper.PaymentResponse paymentResponse = new KnetWrapper.PaymentResponse();
			string text = KnetMethodsHelper.ShowLastResponse($"Attempt :[{Convert.ToInt32(timer.Elapsed.TotalSeconds)}] KnetPayment -> EposPaymentResponseTimer_Tick -> ");
			bool flag2 = (text.Contains("Esp:Event") ? true : false);
			bool flag3 = (text.Contains("Esp:Error") ? true : false);
			bool flag4 = (text.Contains("Esp:Transaction") ? true : false);
			if (!text.StartsWith("No messages received"))
			{
				if (flag2)
				{
					string value = KnetWrapper.XmlToJsonString(KnetWrapper.XmlStringToXmlDocument(text));
					paymentEventRespone = JsonConvert.DeserializeObject<KnetWrapper.PaymentEventRespone>(value);
					string text2 = JsonConvert.SerializeObject(paymentEventRespone.EspEvent.EventId);
					WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)_browser, "winvar.PaymentIntermediateMsgs(" + text2 + ");");
				}
				if (flag3)
				{
					string value2 = KnetWrapper.XmlToJsonString(KnetWrapper.XmlStringToXmlDocument(text));
					paymentEventRespone = JsonConvert.DeserializeObject<KnetWrapper.PaymentEventRespone>(value2);
					webResponse.rawpgrespone = text;
					webResponse.code = "500";
					webResponse.message = $"{paymentEventRespone.EspError.ActionCode} - {paymentEventRespone.EspError.Description}";
					webResponse.data = JsonConvert.DeserializeObject<KnetWrapper.PaymentEventRespone>(value2);
					flag = true;
				}
				else if (flag4)
				{
					string value3 = KnetWrapper.XmlToJsonString(KnetWrapper.XmlStringToXmlDocument(text));
					paymentResponse = JsonConvert.DeserializeObject<KnetWrapper.PaymentResponse>(value3);
					webResponse.rawpgrespone = text;
					webResponse.code = ((!string.IsNullOrEmpty(paymentResponse.EspTransaction.ActionCode) && paymentResponse.EspTransaction.ActionCode == "APPROVE") ? "200" : "500");
					webResponse.message = paymentResponse.EspTransaction.ActionCode;
					webResponse.data = JsonConvert.DeserializeObject<KnetWrapper.PaymentResponse>(value3);
					flag = true;
				}
			}
			if (timer.Elapsed.TotalSeconds > (double)Convert.ToInt32(PaymentTerminalTimeOut))
			{
				webResponse.code = "500";
				webResponse.message = "Manual timeout triggered no response form payment device.";
				flag = true;
			}
			if (flag)
			{
				EposPaymentResponseTimer.Stop();
				timer.Stop();
				string text3 = JsonConvert.SerializeObject(webResponse);
				WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)_browser, "winvar.PaymentResponse(" + text3 + ");");
				Log.InfoLog(string.Format("Time Stamp :[{0}] - " + ((!string.IsNullOrEmpty(Log.OrderID)) ? ("INJIN-ORDERID :[" + Log.OrderID + "] -") : "") + " METHOD - EposPaymentResponseTimer_Tick -> PAYMENT COMPLETED -> RESPONE SENT TO REACT APP -> [code:{1}, message:{2}]", DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt"), webResponse.code, webResponse.message));
			}
		}

		public string callKioskDetails()
		{
			string empty = string.Empty;
			KioskDetails kioskDetails = new KioskDetails();
			WebResponse webResponse = new WebResponse();
			string workstationid = ConfigurationManager.AppSettings["WorkStationID"].ToString();
			string cinemaid = ConfigurationManager.AppSettings["CinemaID"].ToString();
			kioskDetails.cinemaid = cinemaid;
			kioskDetails.workstationid = workstationid;
			webResponse.code = "200";
			webResponse.message = "OK";
			webResponse.data = kioskDetails;
			return JsonConvert.SerializeObject(webResponse);
		}

		public void callPrint(string orderdetails, string PrintType)
		{
			Application.Current.Dispatcher.Invoke(() =>
			{
				Log.ReqTime = DateTime.Now;
				Log.isImageError = false;
				Exception exception = null;
				try
				{
					PrintOrderDetails printOrderDetails = JsonConvert.DeserializeObject<PrintOrderDetails>(orderdetails);
					if (printOrderDetails != null && printOrderDetails.singletickets != null && printOrderDetails.singletickets.Count() > 0)
					{
						Log.OrderID = printOrderDetails.orderid;
						string kioskDetails = workStationID;
						if (PrintType.Contains("kiosk"))
						{
							if (PrintType.Contains("confirm"))
							{
								string[] singletickets = printOrderDetails.singletickets;
								foreach (string text in singletickets)
								{
									string[] array = text.Split('@');
									string seats = array[0];
									string ticketType = array[1];
									PrintTicket printTicket = new PrintTicket(printOrderDetails, seats, ticketType, kioskDetails);
									printTicket.Show();
								}
								PrintReceipt printReceipt = new PrintReceipt(printOrderDetails, kioskDetails);
								printReceipt.Show();
							}
							else if (PrintType.Contains("failure"))
							{
								PrintFailureReceipt printFailureReceipt = new PrintFailureReceipt(printOrderDetails, kioskDetails);
								printFailureReceipt.Show();
							}
						}
						else if (PrintType.Contains("pickup"))
						{
							PrintTicketNew printTicketNew = new PrintTicketNew(printOrderDetails, kioskDetails);
							printTicketNew.Show();
						}
						Log.ResTime = DateTime.Now;
					}
				}
				catch (Exception ex)
				{
					exception = ex;
				}
				finally
				{
					Log.PrintLog("callprint", orderdetails, PrintType, exception);
				}
			});
		}

		public void callTestPayment(string orderId, string amount, string invoiceNo)
		{
			try
			{
				string text = "WPF call for TestPayment is Success";
				WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)_browser, "winvar.paymentSuccess('" + text + "');");
			}
			catch (Exception value)
			{
				ErrorLog.ErrorLogMesaage("MainWindow  ", "callPayment", string.Format("{0}: {1}", Convert.ToString(DateTime.Now), "callPayment > exception: " + JsonConvert.SerializeObject(value)));
				PaymentErrorToServer("callPayment Exception", JsonConvert.SerializeObject(value));
			}
		}

		public void PaymentStatusToServer(string message)
		{
			try
			{
				ErrorLog.ErrorLogMesaage("MainWindow  ", "PaymentStatusToServer", string.Format("{0}: {1}", Convert.ToString(DateTime.Now), "PaymentStatusToServer > message: " + message));
				ChromiumWebBrowser browser = _browser;
				WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)browser, "paymentStatus('" + workStationID + "','" + message + "');");
			}
			catch (Exception value)
			{
				ErrorLog.ErrorLogMesaage("MainWindow  ", "PaymentStatusToServer", string.Format("{0}: {1}", Convert.ToString(DateTime.Now), "PaymentStatusToServer > exception: " + JsonConvert.SerializeObject(value)));
				PaymentErrorToServer("PaymentStatusToServer Exception", JsonConvert.SerializeObject(value));
			}
		}

		public void PaymentErrorToServer(string action, string message)
		{
			try
			{
				ErrorLog.ErrorLogMesaage("MainWindow  ", "PaymentErrorToServer", string.Format("{0}: {1}", Convert.ToString(DateTime.Now), "PaymentErrorToServer > message: " + message));
				ChromiumWebBrowser browser = _browser;
			}
			catch (Exception value)
			{
				ErrorLog.ErrorLogMesaage("MainWindow  ", "PaymentErrorToServer", string.Format("{0}: {1}", Convert.ToString(DateTime.Now), "PaymentErrorToServer > exception: " + JsonConvert.SerializeObject(value)));
			}
		}

		public RStream DeserializeData(string dataXML)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(dataXML);
			XmlNodeReader xmlReader = new XmlNodeReader(xmlDocument.DocumentElement);
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(RStream));
			object obj = xmlSerializer.Deserialize(xmlReader);
			return (RStream)obj;
		}

		private void WriteLogToServer(string errorLog)
		{
		}

		public string callCheckPrinterStatus()
		{
			string empty = string.Empty;
			WebResponse webResponse = new WebResponse();
			webResponse = GetPrinterStatus();
			empty = JsonConvert.SerializeObject(webResponse);
			try
			{
				Log.InfoLog(string.Format("Time Stamp :[{0}] - " + ((!string.IsNullOrEmpty(Log.OrderID)) ? ("INJIN-ORDERID :[" + Log.OrderID + "] -") : "") + " METHOD - callCheckPrinterStatus -> CHECK PRINTER STATUS COMPLETED -> RESPONE SENT TO REACT APP -> [code:{1}, message:{2}]", DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt"), webResponse.code, webResponse.message));
			}
			catch (Exception)
			{
			}
			return empty;
		}

		public WebResponse GetPrinterStatus()
		{
			WebResponse webResponse = new WebResponse();
			string empty = string.Empty;
			if (ConfigurationManager.AppSettings["Defaultprinter"] != null && !string.IsNullOrEmpty(ConfigurationManager.AppSettings["Defaultprinter"]))
			{
				ConfigurationManager.AppSettings["Defaultprinter"].ToString();
			}
			webResponse.code = "500";
			webResponse.message = string.Empty;
			try
			{
				LocalPrintServer localPrintServer = new LocalPrintServer();
				PrintQueue defaultPrintQueue = localPrintServer.DefaultPrintQueue;
				if (defaultPrintQueue != null && !string.IsNullOrEmpty(defaultPrintQueue.Name))
				{
					defaultPrintQueue.Refresh();
					if (!string.IsNullOrEmpty(empty) && defaultPrintQueue.Name.ToLower().Replace(" ", "") != empty.ToLower().Replace(" ", ""))
					{
						webResponse.message += "Default printer is not enabled.";
						return webResponse;
					}
					if (defaultPrintQueue.IsServerUnknown)
					{
						webResponse.message += "is in error state";
					}
					else if (defaultPrintQueue.HasPaperProblem)
					{
						webResponse.message += "has a paper problem. ";
					}
					else if (defaultPrintQueue.IsDoorOpened)
					{
						webResponse.message += "has an open door. ";
					}
					else if (defaultPrintQueue.IsInError)
					{
						webResponse.message += "is in an error state. ";
					}
					else if (defaultPrintQueue.IsNotAvailable)
					{
						webResponse.message += "is not available. ";
					}
					else if (defaultPrintQueue.IsOffline)
					{
						webResponse.message += "is offline. ";
					}
					else if (defaultPrintQueue.IsOutOfMemory)
					{
						webResponse.message += "is out of memory. ";
					}
					else if (defaultPrintQueue.IsOutOfPaper)
					{
						webResponse.message += "is out of paper. ";
					}
					else if (defaultPrintQueue.IsOutputBinFull)
					{
						webResponse.message += "has a full output bin. ";
					}
					else if (defaultPrintQueue.IsPaperJammed)
					{
						webResponse.message += "has a paper jam. ";
					}
					else if (defaultPrintQueue.IsPaused)
					{
						webResponse.message += "is paused. ";
					}
					else if (defaultPrintQueue.IsTonerLow)
					{
						webResponse.message += "is low on paper. ";
					}
					else if (defaultPrintQueue.NeedUserIntervention)
					{
						webResponse.message += "needs user intervention. ";
					}
					else
					{
						webResponse.code = "200";
						webResponse.message = "is online. ";
					}
					webResponse.message = $"{defaultPrintQueue.Name} {webResponse.message}";
				}
				else
				{
					webResponse.message += "No default printers are available.";
				}
			}
			catch (Exception)
			{
				webResponse.code = "500";
				webResponse.message = "Unable to in get printer status. ";
			}
			return webResponse;
		}
	}

	private StringBuilder cardData = new StringBuilder();

	private static string workStationID = ConfigurationManager.AppSettings["WorkStationID"].ToString();

	private static string CinemaID = ConfigurationManager.AppSettings["CinemaID"].ToString();

	private string getMethodBaseAddress = ConfigurationManager.AppSettings["ErrorLogBaseURL"].ToString();

	private static string baseAddress = ConfigurationManager.AppSettings["BaseAddress"].ToString();

	public static StringBuilder BookingData = new StringBuilder();

	private string errorLog = string.Empty;

	private static ChromiumWebBrowser _browser;

	private CallbackObjectForJs _callBackObjectForJs;

	// Prevent duplicate kiosk URL loads from CefSharp lifecycle events.
	private bool _kioskUrlLoaded = false;

	private ErrorLog ErrorLog = new ErrorLog();

	public static System.Timers.Timer EposPaymentResponseTimer = new System.Timers.Timer();

	public static System.Timers.Timer EposInitResponseTimer = new System.Timers.Timer();

	public static Stopwatch timer = new Stopwatch();

	public static Stopwatch timer_close = new Stopwatch();

	private static string PaymentType = ConfigurationManager.AppSettings["PaymentType"].ToString();

	private string clear = string.Empty;

	public MainWindow()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		try
		{
			InitializeComponent();
			_browser = (ChromiumWebBrowser)new ChromiumWebBrowserWithTouchSupport();
			// Replaces CefSharpSettings.LegacyJavascriptBindingEnabled + RegisterAsyncJsObject (removed in CefSharp 154).
			// Legacy binding keeps window.callbackObj available on every page load without the frontend
			// calling CefSharp.BindObjectAsync, and the legacy name converter keeps the v75 JS method names.
			// Must be registered before the underlying browser is created.
			_callBackObjectForJs = new CallbackObjectForJs();
			_browser.JavascriptObjectRepository.Settings.LegacyBindingEnabled = true;
			_browser.JavascriptObjectRepository.NameConverter = new LegacyCamelCaseJavascriptNameConverter();
			_browser.JavascriptObjectRepository.Register("callbackObj", _callBackObjectForJs, isAsync: true, options: null);
			// Always load the kiosk page itself from the server, never a stale cached index.html.
			_browser.RequestHandler = new KioskRequestHandler();
			main.Children.Add((UIElement)(object)_browser);
			_browser.IsBrowserInitializedChanged += OnIsBrowserInitializedChanged;
			if (IsDevToolsEnabled())
			{
				PrepareDockedDevTools();
			}
		}
		catch (Exception ex)
		{
			ErrorLog.ErrorLogMesaage("MainWindow-start  ", "InitializeComponent  ", ex.Message);
			errorLog = "MainWindow-start     InitializeComponent  " + ex.Message;
			WriteLogToServer(errorLog);
		}
	}

	public void GeneratePrintTicketQRcode(string MemberId, string savepath)
	{
		try
		{
			if (!string.IsNullOrEmpty(MemberId))
			{
				QRCodeEncoder qRCodeEncoder = new QRCodeEncoder();
				string text = "Byte";
				if (text == "Byte")
				{
					qRCodeEncoder.QRCodeEncodeMode = QRCodeEncoder.ENCODE_MODE.BYTE;
				}
				try
				{
					int qRCodeScale = Convert.ToInt16(5);
					qRCodeEncoder.QRCodeScale = qRCodeScale;
				}
				catch (Exception ex)
				{
					ErrorLog.ErrorLogMesaage("MainWindow  ", "GeneratePrintTicketQRcode  ", ex.Message);
					errorLog = "MainWindow     GeneratePrintTicketQRcode  " + ex.Message;
					WriteLogToServer(errorLog);
				}
				try
				{
					int qRCodeVersion = Convert.ToInt16(1);
					qRCodeEncoder.QRCodeVersion = qRCodeVersion;
				}
				catch (Exception ex2)
				{
					ErrorLog.ErrorLogMesaage("MainWindow  ", "GeneratePrintTicketQRcode  ", ex2.Message);
					errorLog = "MainWindow     GeneratePrintTicketQRcode  " + ex2.Message;
					WriteLogToServer(errorLog);
				}
				qRCodeEncoder.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.L;
				Image image = qRCodeEncoder.Encode(MemberId);
				image.Save(savepath, ImageFormat.Png);
			}
		}
		catch (Exception ex3)
		{
			ErrorLog.ErrorLogMesaage("MainWindow  ", "GeneratePrintTicketQRcode  ", ex3.Message);
			errorLog = "MainWindow     GeneratePrintTicketQRcode  " + ex3.Message;
			WriteLogToServer(errorLog);
		}
	}

	private void MainWindow_KeyDown(object sender, KeyEventArgs e)
	{
	}

	public RStream DeserializeData(string dataXML)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(dataXML);
		XmlNodeReader xmlReader = new XmlNodeReader(xmlDocument.DocumentElement);
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(RStream));
		object obj = xmlSerializer.Deserialize(xmlReader);
		return (RStream)obj;
	}


	// The kiosk URL is loaded only from here: the WPF Loaded event can fire before the
	// underlying Chromium browser exists, so it is not used as a load trigger.
	private void OnIsBrowserInitializedChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		try
		{
			if (_browser == null || !_browser.IsBrowserInitialized)
			{
				return;
			}

			LoadKioskUrlOnce();
		}
		catch (Exception ex)
		{
			ErrorLog.ErrorLogMesaage("MainWindow  ", "OnIsBrowserInitializedChanged  ", ex.Message);
			errorLog = "MainWindow     OnIsBrowserInitializedChanged  " + ex.Message;
			WriteLogToServer(errorLog);
		}
	}

	private void LoadKioskUrlOnce()
	{
		if (_kioskUrlLoaded)
		{
			return;
		}

		_kioskUrlLoaded = true;
		LoadUrltoBrowser();
	}

	public static void LoadUrltoBrowser()
	{
		try
		{
			string text = baseAddress + "?WorkStationID=" + workStationID + "&CinemaId=" + CinemaID;
			_browser.Load(text);
			if (IsDevToolsEnabled())
			{
				ShowDockedDevTools();
			}
			Log.InfoLog("METHOD - LoadUrltoBrowser() -> BROWSER -> LOADED");
			HideSettingsLoader();
		}
		catch (Exception)
		{
		}
	}


	// ── Docked DevTools ──────────────────────────────────────────────────────────
	// With ShowDevTools=true in the exe.config, DevTools is shown inside the EXE window, in a panel on the
	// right with a draggable splitter, instead of a separate Chromium popup window.

	private static DevToolsHost _devToolsHost;

	private static bool IsDevToolsEnabled()
	{
		bool.TryParse(ConfigurationManager.AppSettings["ShowDevTools"], out bool enabled);
		return enabled;
	}

	private void PrepareDockedDevTools()
	{
		splitterColumn.Width = GridLength.Auto;
		devToolsColumn.Width = new GridLength(0.4, GridUnitType.Star);
		kioskColumn.Width = new GridLength(0.6, GridUnitType.Star);
		devToolsColumn.MinWidth = 200;
		kioskColumn.MinWidth = 200;
		devToolsSplitter.Visibility = Visibility.Visible;
		devToolsPanel.Visibility = Visibility.Visible;
		_devToolsHost = new DevToolsHost();
		devToolsPanel.Child = _devToolsHost;
		Closing += (s, e) =>
		{
			try
			{
				_browser?.GetBrowserHost()?.CloseDevTools();
			}
			catch (Exception)
			{
			}
		};
	}

	private static void ShowDockedDevTools()
	{
		Application.Current.Dispatcher.BeginInvoke(new Action(() =>
		{
			try
			{
				IBrowserHost host = _browser?.GetBrowserHost();
				if (host == null || _devToolsHost == null)
				{
					return;
				}
				if (_devToolsHost.HostHandle == IntPtr.Zero)
				{
					// The panel's native window is created when it is first laid out; try again then.
					_devToolsHost.Loaded += (s, e) => ShowDockedDevTools();
					return;
				}
				if (host.HasDevTools)
				{
					return;
				}
				_devToolsHost.GetClientSize(out int width, out int height);
				IWindowInfo windowInfo = new WindowInfo();
				windowInfo.SetAsChild(_devToolsHost.HostHandle, 0, 0, Math.Max(width, 1), Math.Max(height, 1));
				windowInfo.RuntimeStyle = CefRuntimeStyle.Alloy;
				host.ShowDevTools(windowInfo, 0, 0);
				Log.InfoLog("METHOD - ShowDockedDevTools() -> DEVTOOLS -> DOCKED");
			}
			catch (Exception ex)
			{
				Log.InfoLog("METHOD - ShowDockedDevTools() -> FAILED -> " + ex.Message);
			}
		}), System.Windows.Threading.DispatcherPriority.Loaded);
	}

	public static void AppNextFlow()
	{
		// Legacy payment-device initialization checks are no longer part of
		// WPF startup. The new Local Bridge owns terminal readiness.
		LoadUrltoBrowser();
	}

	public static SweetAlertResult CustomMessageBox(string caption, string content, SweetAlertButton msgButton, SweetAlertImage msgImage)
	{
		SweetAlert sweetAlert = new SweetAlert();
		sweetAlert.Caption = caption;
		sweetAlert.Message = content;
		sweetAlert.MsgButton = msgButton;
		sweetAlert.OkText = "Yes";
		sweetAlert.CancelText = "Exit!";
		return sweetAlert.ShowDialog();
	}

	private static void HideSettingsLoader()
	{
		Application.Current.Dispatcher.Invoke(() =>
		{
			MainWindow mainWindow = Window.GetWindow(Application.Current.MainWindow) as MainWindow;
			mainWindow.grdmain_loader_settings.Visibility = Visibility.Collapsed;
			mainWindow.grdmain_loader_text.Visibility = Visibility.Collapsed;
		});
	}

	private void WriteLogToServer(string errorLog)
	{
	}

	private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
	{
	}
}
