using System.Xml.Serialization;
using Newtonsoft.Json;

namespace GrandCinemasKioskWPF;

[XmlRoot(ElementName = "TranResponse")]
public class TranResponse
{
	[XmlElement]
	[JsonProperty]
	public string MerchantID { get; set; }

	[XmlElement]
	[JsonProperty]
	public string TerminalID { get; set; }

	[XmlElement]
	[JsonProperty]
	public string AcctNo { get; set; }

	[XmlElement]
	[JsonProperty]
	public string CardType { get; set; }

	[XmlElement]
	[JsonProperty]
	public string TranCode { get; set; }

	[XmlElement]
	[JsonProperty]
	public string AuthCode { get; set; }

	[XmlElement]
	[JsonProperty]
	public string AVSResult { get; set; }

	[XmlElement]
	[JsonProperty]
	public string CVVResult { get; set; }

	[XmlElement]
	[JsonProperty]
	public string CaptureStatus { get; set; }

	[XmlElement]
	[JsonProperty]
	public string RefNo { get; set; }

	[XmlElement]
	[JsonProperty]
	public string InvoiceNo { get; set; }

	[XmlElement]
	[JsonProperty]
	public string OperatorID { get; set; }

	[XmlElement]
	[JsonProperty]
	public Amount Amount { get; set; }

	[XmlElement]
	[JsonProperty]
	public string CardholderName { get; set; }

	[XmlElement]
	[JsonProperty]
	public string AcqRefData { get; set; }

	[XmlElement]
	[JsonProperty]
	public string PostProcess { get; set; }

	[XmlElement]
	[JsonProperty]
	public string ProcessData { get; set; }

	[XmlElement]
	[JsonProperty]
	public string RecordNo { get; set; }

	[XmlElement]
	[JsonProperty]
	public string EntryMethod { get; set; }

	[XmlElement]
	[JsonProperty]
	public string Date { get; set; }

	[XmlElement]
	[JsonProperty]
	public string Time { get; set; }

	[XmlElement]
	[JsonProperty]
	public string ApplicationLabel { get; set; }

	[XmlElement]
	[JsonProperty]
	public string AID { get; set; }

	[XmlElement]
	[JsonProperty]
	public string TVR { get; set; }

	[XmlElement]
	[JsonProperty]
	public string IAD { get; set; }

	[XmlElement]
	[JsonProperty]
	public string TSI { get; set; }

	[XmlElement]
	[JsonProperty]
	public string ARC { get; set; }

	[XmlElement]
	[JsonProperty]
	public string CVM { get; set; }
}
