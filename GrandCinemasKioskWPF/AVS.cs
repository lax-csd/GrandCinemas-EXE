using System.Xml.Serialization;

namespace GrandCinemasKioskWPF;

[XmlRoot(ElementName = "AVS")]
public class AVS
{
	[XmlElement(ElementName = "Address")]
	public string Address { get; set; }

	[XmlElement(ElementName = "Zip")]
	public string Zip { get; set; }
}
