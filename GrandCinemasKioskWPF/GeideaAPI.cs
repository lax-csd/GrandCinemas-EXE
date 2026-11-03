using System;
using System.Configuration;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace GrandCinemasKioskWPF;

public sealed class GeideaAPI
{
	public enum ComPort
	{
		TCP,
		Serial
	}

	public enum TransactionTypeEnum
	{
		Purchase = 0,
		PurchaseWithCashback = 1,
		Refund = 2,
		Reversal = 3,
		Authorization = 12,
		Advice = 13,
		CashAdvance = 14
	}

	public static string PaymentTerminalConnectionString;

	public static int PaymentTerminalTimeOut;

	static GeideaAPI()
	{
		PaymentTerminalConnectionString = ConfigurationManager.AppSettings["PaymentTerminalConnectionString"].ToString();
		PaymentTerminalTimeOut = Convert.ToInt32(ConfigurationManager.AppSettings["PaymentTerminalTimeOut"].ToString());
		string localPath = new Uri(typeof(GeideaAPI).Assembly.CodeBase).LocalPath;
		string directoryName = Path.GetDirectoryName(localPath);
		string text = ((IntPtr.Size == 8) ? "\\GeideaReference\\x64\\" : "\\GeideaReference\\x86\\");
		LoadLibrary(directoryName + text + "madaapi_v1_8.dll");
	}

	[DllImport("kernel32.dll")]
	private static extern IntPtr LoadLibrary(string dllToLoad);

	[DllImport("madaapi_v1_8.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int api_CommTest(int port, int dwBaudRate, int bParity, int bDataBits, int bStopBits, byte[] inReqBuff, byte[] intLen);

	[DllImport("madaapi_v1_8.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern int api_CheckStatus(int port, int dwBaudRate, int bParity, int bDataBits, int bStopBits, byte[] inReqBuff, byte[] intLen);

	[DllImport("madaapi_v1_8.dll", CallingConvention = CallingConvention.StdCall)]
	public static extern IntPtr api_RequestCOMTrxn(int bPort, int dwBaudRate, int bParity, int bDataBits, int bStopBits, byte[] inOutBuff, byte[] intval, int trnxType, byte[] panNo, byte[] purAmount, byte[] stanNo, byte[] dataTime, byte[] expDate, byte[] trxRrn, byte[] authCode, byte[] rspCode, byte[] terminalId, byte[] schemeId, byte[] merchantId, byte[] addtlAmount, byte[] ecrrefno, byte[] version, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder outResp, byte[] outRespLen);
}
