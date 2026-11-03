using System;
using System.Data.Common;
using System.IO;
using System.IO.Ports;
using System.Reflection;
using System.Text;
using GrandCinemasKioskWPF.Logging;
using GrandCinemasKioskWPF.Models;
using Newtonsoft.Json;

namespace GrandCinemasKioskWPF;

public class GeideaMethodsHelper
{
	private int comPort;

	private int comPortBaudRate;

	private int comPortDataBits;

	private int comPortStopBits;

	private int comPrarity;

	private bool isprintOnTerminalPrinter;

	private byte[] ipAddress = new byte[15];

	private byte[] port = new byte[4];

	private DbConnectionStringBuilder comportbuilder = new DbConnectionStringBuilder();

	public GeideaMethodsHelper(GeideaAPI.ComPort connectionType)
	{
		if (connectionType == GeideaAPI.ComPort.Serial && !string.IsNullOrEmpty(GeideaAPI.PaymentTerminalConnectionString))
		{
			comportbuilder.ConnectionString = GeideaAPI.PaymentTerminalConnectionString;
			comPort = Convert.ToInt32(comportbuilder["PortName"].ToString().ToLower().Replace("com", string.Empty));
			comPortBaudRate = Convert.ToInt32(comportbuilder["BaudRate"]);
			comPrarity = (int)(Parity)Enum.Parse(typeof(Parity), comportbuilder["Parity"].ToString(), ignoreCase: true);
			comPortDataBits = Convert.ToInt32(comportbuilder["DataBits"]);
			comPortStopBits = Convert.ToInt32(comportbuilder["StopBits"]);
			isprintOnTerminalPrinter = Convert.ToBoolean(comportbuilder["isprintOnTerminalPrinter"]);
		}
	}

	public WebResponse CheckTerminalConnection()
	{
		WebResponse webResponse = new WebResponse();
		string text = "14!";
		byte[] array = new byte[1];
		byte[] bytes = Encoding.ASCII.GetBytes(text);
		array[0] = (byte)bytes.Length;
		try
		{
			Log.ReqTime = DateTime.Now;
			int num = GeideaAPI.api_CommTest(comPort, comPortBaudRate, comPrarity, comPortDataBits, comPortStopBits, bytes, array);
			if (num == 0)
			{
				webResponse.code = "200";
				webResponse.message = ((GeideaApiReturnValues)num).GetDescription();
				webResponse.data = num;
			}
			else
			{
				webResponse.code = "500";
				webResponse.message = ((GeideaApiReturnValues)num).GetDescription();
				webResponse.data = num;
			}
			Log.ResTime = DateTime.Now;
			Log.GeideaLog(MethodBase.GetCurrentMethod().Name, text, num, "GeideaAPI.api_CommTest");
		}
		catch (Exception ex)
		{
			webResponse.code = "500";
			webResponse.message = "Unable to communicate with geidea terminal.";
			Log.GeideaLog(MethodBase.GetCurrentMethod().Name, text, webResponse.data, "GeideaAPI.api_CommTest", ex);
			webResponse.data = ex;
		}
		return webResponse;
	}

	public WebResponse CheckTerminalStatus(string ParentMethodName)
	{
		WebResponse webResponse = new WebResponse();
		string text = "04!";
		byte[] array = new byte[1];
		byte[] bytes = Encoding.ASCII.GetBytes(text);
		array[0] = (byte)bytes.Length;
		try
		{
			Log.ReqTime = DateTime.Now;
			int num = GeideaAPI.api_CheckStatus(comPort, comPortBaudRate, comPrarity, comPortDataBits, comPortStopBits, bytes, array);
			if (num == 0)
			{
				webResponse.code = "200";
				webResponse.message = ((GeideaApiReturnValues)num).GetDescription();
				webResponse.data = num;
			}
			else
			{
				webResponse.code = "500";
				webResponse.message = ((GeideaApiReturnValues)num).GetDescription();
				webResponse.data = num;
			}
			Log.ResTime = DateTime.Now;
			Log.GeideaLog(MethodBase.GetCurrentMethod().Name + "-" + ParentMethodName.ToUpper(), text, num, "GeideaAPI.api_CheckStatus");
		}
		catch (Exception ex)
		{
			webResponse.code = "500";
			webResponse.message = "Unable to communicate with geidea terminal.";
			Log.GeideaLog(MethodBase.GetCurrentMethod().Name, text, webResponse.data, "GeideaAPI.api_CheckStatus", ex);
			webResponse.data = ex;
		}
		return webResponse;
	}

	public WebResponse PucharseTransaction(int Amount)
	{
		WebResponse webResponse = new WebResponse();
		int num = Convert.ToInt32(Amount);
		int transactionType = 0;
		string text = (isprintOnTerminalPrinter ? "1" : "0");
		string text2 = "1";
		string str_inReqBuff = num + ";" + text + ";" + text2 + "!";
		GeideaTransactionResponse geideaTransactionResponse = (GeideaTransactionResponse)(object)(webResponse.data = GeideaTransaction(str_inReqBuff, transactionType));
		webResponse.code = (geideaTransactionResponse.TransactionSuccess ? "200" : "500");
		webResponse.message = geideaTransactionResponse.SAMAResponseCode.GetDescription();
		if (!geideaTransactionResponse.TransactionSuccess && GeideaAPI.PaymentTerminalTimeOut > 0)
		{
			double totalSeconds = (Log.ResTime - Log.ReqTime).TotalSeconds;
			if (totalSeconds >= (double)GeideaAPI.PaymentTerminalTimeOut && geideaTransactionResponse.SAMAResponseCode == SAMAResponseCode.Unknown)
			{
				webResponse.message = "Timeout due to no user interaction.";
			}
		}
		return webResponse;
	}

	public WebResponse RefundTransaction(int Amount, string transactionNumber, string orginalTransactionDate)
	{
		WebResponse webResponse = new WebResponse();
		int num = Convert.ToInt32(Amount);
		int transactionType = 2;
		string text = (isprintOnTerminalPrinter ? "1" : "0");
		string text2 = "1";
		string str_inReqBuff = num + ";" + transactionNumber + ";" + orginalTransactionDate + ";" + text + ";" + text2 + "!";
		GeideaTransactionResponse geideaTransactionResponse = (GeideaTransactionResponse)(object)(webResponse.data = GeideaTransaction(str_inReqBuff, transactionType));
		webResponse.code = (geideaTransactionResponse.TransactionSuccess ? "200" : "500");
		webResponse.message = geideaTransactionResponse.SAMAResponseCode.GetDescription();
		return webResponse;
	}

	public WebResponse ReverseTransaction()
	{
		WebResponse webResponse = new WebResponse();
		int transactionType = 3;
		string text = (isprintOnTerminalPrinter ? "1" : "0");
		string text2 = "1";
		string str_inReqBuff = text + ";" + text2 + "!";
		GeideaTransactionResponse geideaTransactionResponse = (GeideaTransactionResponse)(object)(webResponse.data = GeideaTransaction(str_inReqBuff, transactionType));
		webResponse.code = (geideaTransactionResponse.TransactionSuccess ? "200" : "500");
		webResponse.message = geideaTransactionResponse.SAMAResponseCode.GetDescription();
		return webResponse;
	}

	private GeideaTransactionResponse GeideaTransaction(string str_inReqBuff, int transactionType)
	{
		byte[] array = new byte[1];
		byte[] array2 = new byte[23];
		byte[] array3 = new byte[13];
		byte[] stanNo = new byte[7];
		byte[] array4 = new byte[13];
		byte[] array5 = new byte[5];
		byte[] array6 = new byte[13];
		byte[] array7 = new byte[7];
		byte[] array8 = new byte[4];
		byte[] array9 = new byte[17];
		byte[] array10 = new byte[3];
		byte[] array11 = new byte[16];
		byte[] addtlAmount = new byte[13];
		byte[] array12 = new byte[17];
		byte[] version = new byte[10];
		byte[] outRespLen = new byte[1];
		StringBuilder stringBuilder = new StringBuilder(15000);
		byte[] bytes = Encoding.ASCII.GetBytes(str_inReqBuff);
		array[0] = (byte)bytes.Length;
		GeideaTransactionResponse geideaTransactionResponse2;
		try
		{
			Log.ReqTime = DateTime.Now;
			IntPtr zero = IntPtr.Zero;
			zero = GeideaAPI.api_RequestCOMTrxn(comPort, comPortBaudRate, comPrarity, comPortDataBits, comPortStopBits, bytes, array, transactionType, array2, array3, stanNo, array4, array5, array6, array7, array8, array9, array10, array11, addtlAmount, array12, version, stringBuilder, outRespLen);
			GeideaTransactionResponse geideaTransactionResponse = new GeideaTransactionResponse
			{
				AuthorizationCode = prasheStringResponse(array7),
				CardExpiryDate = prasheStringResponse(array5),
				ERCReferenceNumber = prasheStringResponse(array12),
				HTMLFormatOfReceipt = stringBuilder.ToString(),
				MerchantID = prasheStringResponse(array11),
				PANNumber = prasheStringResponse(array2),
				PuchaseAmount = prasheStringResponse(array3),
				ResponseCode = prasheStringResponse(array8),
				SchemeID = prasheStringResponse(array10),
				TerminalID = prasheStringResponse(array9),
				TransactionDateTime = prasheStringResponse(array4),
				TransactionRNNNumber = prasheStringResponse(array6)
			};
			geideaTransactionResponse2 = geideaTransactionResponse;
			Log.ResTime = DateTime.Now;
			GeideaAPI.TransactionTypeEnum transactionTypeEnum = (GeideaAPI.TransactionTypeEnum)transactionType;
			Log.GeideaLog(transactionTypeEnum.ToString() + "Transaction", str_inReqBuff, geideaTransactionResponse, "GeideaAPI.api_RequestCOMTrxn");
		}
		catch (Exception exception)
		{
			geideaTransactionResponse2 = null;
			GeideaAPI.TransactionTypeEnum transactionTypeEnum = (GeideaAPI.TransactionTypeEnum)transactionType;
			Log.GeideaLog(transactionTypeEnum.ToString(), str_inReqBuff, geideaTransactionResponse2, "GeideaAPI.api_RequestCOMTrxn", exception);
		}
		return geideaTransactionResponse2;
	}

	private string prasheStringResponse(byte[] responseObject)
	{
		return Encoding.Default.GetString(responseObject).Replace("\0", "");
	}

	public string CheckSAMAStatus(int samaCode)
	{
		return $"TransactionStatus : {(((samaCode > -1 && samaCode < 100) || samaCode == 400) ? true : false).ToString()} , Description : {((SAMAResponseCode)samaCode).GetDescription()}";
	}

	public void UpdatePortDetilsFromUI(string port, string rate, string parity, string databit, string stopbit, bool printer)
	{
		comPort = Convert.ToInt32(port.ToLower().Replace("com", string.Empty));
		comPortBaudRate = Convert.ToInt32(rate);
		comPrarity = (int)(Parity)Enum.Parse(typeof(Parity), parity, ignoreCase: true);
		comPortDataBits = Convert.ToInt32(databit);
		comPortStopBits = Convert.ToInt32(stopbit);
		isprintOnTerminalPrinter = Convert.ToBoolean(printer);
	}

	public string JsonPrettify(string json)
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

	public string PrettifyJsonObject(object obj)
	{
		string s = JsonConvert.SerializeObject(obj);
		using StringReader reader = new StringReader(s);
		using StringWriter stringWriter = new StringWriter();
		JsonTextReader reader2 = new JsonTextReader(reader);
		JsonTextWriter jsonTextWriter = new JsonTextWriter(stringWriter)
		{
			Formatting = Formatting.Indented
		};
		jsonTextWriter.WriteToken(reader2);
		return stringWriter.ToString();
	}
}
