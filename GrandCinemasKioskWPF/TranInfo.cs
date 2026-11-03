using System.Xml.Serialization;

namespace GrandCinemasKioskWPF;

[XmlRoot(ElementName = "TranInfo")]
public class TranInfo
{
	[XmlElement(ElementName = "CustomerCode")]
	public string CustomerCode { get; set; }
}
