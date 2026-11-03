using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Xml.Linq;

namespace eSocket;

public class Utility
{
	public class Utf8StringWriter : StringWriter
	{
		public override Encoding Encoding => Encoding.UTF8;
	}

	public static bool DEBUG_MODE;

	public static void Log(string message)
	{
		if (DEBUG_MODE)
		{
			string name = Thread.CurrentThread.Name;
		}
	}

	public static byte[] XmlToBytes(XDocument doc)
	{
		using MemoryStream memoryStream = new MemoryStream();
		doc.Save(memoryStream);
		string xml;
		using (StreamReader streamReader = new StreamReader(memoryStream))
		{
			memoryStream.Position = 0L;
			xml = streamReader.ReadToEnd();
		}
		xml = SanitizeXmlString(xml);
		byte[] bytes = Encoding.UTF8.GetBytes(xml.ToCharArray());
		byte[] array = new byte[2];
		Array.Clear(array, 0, 2);
		array = BitConverter.GetBytes((short)bytes.Count());
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(array);
		}
		return array.Concat(bytes).ToArray();
	}

	public static XDocument BytesToXml(byte[] bytes)
	{
		using MemoryStream stream = new MemoryStream(bytes);
		return XDocument.Load(stream);
	}

	public static string SanitizeXmlString(string xml)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		StringBuilder stringBuilder = new StringBuilder(xml.Length);
		foreach (char c in xml)
		{
			if (IsLegalXmlChar(c))
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	public static bool IsLegalXmlChar(int character)
	{
		return character == 9 || character == 10 || character == 13 || (character >= 32 && character <= 55295) || (character >= 57344 && character <= 65533) || (character >= 65536 && character <= 1114111);
	}

	public string GetTcpHostDetails()
	{
		return string.Format("TCP client details.... HostAddress: {0}... portNumber: {1}", ConfigurationManager.AppSettings["hostAddress"].ToString(), Convert.ToInt32(ConfigurationManager.AppSettings["portNumber"].ToString()));
	}

	public string ToXmlString(XDocument xDoc)
	{
		StringWriter stringWriter = new Utf8StringWriter();
		xDoc.Save(stringWriter, SaveOptions.None);
		return stringWriter.ToString();
	}
}
