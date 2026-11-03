using System.Xml.Serialization;

namespace GrandCinemasKioskWPF;

[XmlRoot(ElementName = "TStream")]
public class TStream
{
	[XmlElement(ElementName = "Transaction")]
	public Transaction Transaction { get; set; }
}
