using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using GrandCinemasKioskWPF.Logging;

namespace eSocket;

public class eSocketClient
{
	private int portNumber = Convert.ToInt32(ConfigurationManager.AppSettings["portNumber"].ToString());

	private string hostAddress = ConfigurationManager.AppSettings["hostAddress"].ToString();

	public TcpClient tcpClient;

	public string SocketErrorMsg = "";

	public static bool IsPayDeviceInitialized;

	public static bool IsPayDeviceInitTimeOut;

	public List<byte[]> ReceivedMessages = new List<byte[]>();

	public byte[] LastMessage => ReceivedMessages.Last();

	public bool IsConnected
	{
		get
		{
			return tcpClient.Connected;
		}
		private set
		{
		}
	}

	public eSocketClient()
	{
		tcpClient = new TcpClient();
	}

	public bool Connect()
	{
		try
		{
			tcpClient.Connect(hostAddress, portNumber);
			Log.InfoLog($"eSocketClient -> TCP CLIENT - HOST: {hostAddress}, PORT: {portNumber} -> CONNECTION SUCCESS");
		}
		catch (Exception ex)
		{
			IsConnected = false;
			Log.InfoLog($"eSocketClient -> TCP CLIENT - HOST: {hostAddress}, PORT: {portNumber} -> CONNECTION FAILED - Error : {ex.Message}");
			return false;
		}
		IsConnected = tcpClient.Connected;
		return true;
	}

	public void TcpWrite(byte[] message)
	{
		try
		{
			NetworkStream stream = tcpClient.GetStream();
			stream.Write(message, 0, message.Count());
			stream.Flush();
		}
		catch (Exception ex)
		{
			Utility.Log(ex.ToString());
		}
	}

	public void TcpRead()
	{
		Utility.Log("Waiting for messages..");
		try
		{
			NetworkStream stream = tcpClient.GetStream();
			while (true)
			{
				byte[] array = new byte[2];
				int num = stream.Read(array, 0, array.Length);
				if (BitConverter.IsLittleEndian)
				{
					Array.Reverse(array);
				}
				ushort num2 = BitConverter.ToUInt16(array, 0);
				Utility.Log("Received message of length: " + num2);
				byte[] array2 = new byte[num2];
				Array.Clear(array2, 0, num2);
				int count = stream.Read(array2, 0, num2);
				Utility.Log("------------------------------------");
				Utility.Log(Encoding.UTF8.GetString(array2, 0, count));
				Utility.Log("------------------------------------");
				stream.Flush();
				lock (ReceivedMessages)
				{
					ReceivedMessages.Add(array2);
				}
			}
		}
		catch (Exception ex)
		{
			Utility.Log(ex.ToString());
		}
	}
}
