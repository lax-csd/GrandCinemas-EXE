using System.Xml.Linq;

namespace eSocket;

public class XmlRequest
{
	private static XNamespace Esp = "http://www.mosaicsoftware.com/Postilion/eSocket.POS/";

	public static XDocument Initialization(string TerminalId)
	{
		XElement content = new XElement(Esp + "Register", new XAttribute("Type", "CALLBACK"), new XAttribute("EventId", "DATA_REQUIRED"));
		XElement content2 = new XElement(Esp + "Register", new XAttribute("Type", "EVENT"), new XAttribute("EventId", "DEBUG_ALL"));
		XElement xElement = new XElement(Esp + "Admin", new XAttribute("TerminalId", TerminalId), new XAttribute("Action", "INIT"));
		XElement xElement2 = new XElement(Esp + "Interface", new XAttribute(XNamespace.Xmlns + "Esp", Esp), new XAttribute("Version", "1"));
		xElement.Add(content);
		xElement.Add(content2);
		xElement2.Add(xElement);
		XDeclaration declaration = new XDeclaration("1.0", "utf-8", "");
		return new XDocument(declaration, xElement2);
	}

	public static XDocument Close(string TerminalId)
	{
		XElement content = new XElement(Esp + "Admin", new XAttribute("TerminalId", TerminalId), new XAttribute("Action", "CLOSE"));
		XElement xElement = new XElement(Esp + "Interface", new XAttribute(XNamespace.Xmlns + "Esp", Esp), new XAttribute("Version", "1"));
		xElement.Add(content);
		XDeclaration declaration = new XDeclaration("1.0", "utf-8", "");
		return new XDocument(declaration, xElement);
	}

	public static XDocument Payment(string transactionAmount, string TerminalId, string TransactionId)
	{
		XElement content = new XElement(Esp + "Transaction", new XAttribute("TerminalId", TerminalId), new XAttribute("TransactionId", TransactionId), new XAttribute("Type", "PURCHASE"), new XAttribute("TransactionAmount", transactionAmount));
		XElement xElement = new XElement(Esp + "Interface", new XAttribute(XNamespace.Xmlns + "Esp", Esp), new XAttribute("Version", "1"));
		xElement.Add(content);
		XDeclaration declaration = new XDeclaration("1.0", "utf-8", "");
		return new XDocument(declaration, xElement);
	}
}
