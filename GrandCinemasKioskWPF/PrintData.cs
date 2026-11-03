using System.Xml.Serialization;
using Newtonsoft.Json;

namespace GrandCinemasKioskWPF;

[XmlRoot(ElementName = "PrintData")]
public class PrintData
{
	[XmlElement]
	[JsonProperty]
	public string Line1 { get; set; }

	[XmlElement]
	[JsonProperty]
	public string LineN { get; set; }
}
