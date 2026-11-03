using System.Xml.Serialization;

namespace GrandCinemasKioskWPF;

[XmlRoot(ElementName = "Account")]
public class Account
{
	[XmlElement(ElementName = "AcctNo")]
	public string AcctNo { get; set; }
}
