using System.Xml.Serialization;
using Newtonsoft.Json;

namespace GrandCinemasKioskWPF;

[XmlRoot(ElementName = "CmdResponse")]
public class CmdResponse
{
	[XmlElement]
	[JsonProperty]
	public string ResponseOrigin { get; set; }

	[XmlElement]
	[JsonProperty]
	public string DSIXReturnCode { get; set; }

	[XmlElement]
	[JsonProperty]
	public string CmdStatus { get; set; }

	[XmlElement]
	[JsonProperty]
	public string TextResponse { get; set; }

	[XmlElement]
	[JsonProperty]
	public string SequenceNo { get; set; }

	[XmlElement]
	[JsonProperty]
	public string UserTrace { get; set; }
}
