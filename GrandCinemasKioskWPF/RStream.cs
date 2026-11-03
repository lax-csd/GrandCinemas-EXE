using System.Xml.Serialization;
using Newtonsoft.Json;

namespace GrandCinemasKioskWPF;

[XmlRoot(ElementName = "RStream")]
public class RStream
{
	[XmlElement]
	[JsonProperty]
	public CmdResponse CmdResponse { get; set; }

	[XmlElement]
	[JsonProperty]
	public TranResponse TranResponse { get; set; }

	[XmlElement]
	[JsonProperty]
	public PrintData PrintData { get; set; }
}
