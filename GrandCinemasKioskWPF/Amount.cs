using System.Xml.Serialization;

namespace GrandCinemasKioskWPF;

[XmlRoot(ElementName = "Amount")]
public class Amount
{
	[XmlElement(ElementName = "Purchase")]
	public string Purchase { get; set; }

	[XmlElement(ElementName = "Gratuity")]
	public string Gratuity { get; set; }

	[XmlElement(ElementName = "GratuitySuggestions")]
	public string GratuitySuggestions { get; set; }

	[XmlElement(ElementName = "CashBack")]
	public string CashBack { get; set; }

	[XmlElement(ElementName = "Tax")]
	public string Tax { get; set; }

	[XmlElement(ElementName = "Surcharge")]
	public string Surcharge { get; set; }

	[XmlElement(ElementName = "FSAPrescription")]
	public string FSAPrescription { get; set; }

	[XmlElement(ElementName = "FSAVision")]
	public string FSAVision { get; set; }

	[XmlElement(ElementName = "FSAClinical")]
	public string FSAClinical { get; set; }

	[XmlElement(ElementName = "FSADental")]
	public string FSADental { get; set; }

	[XmlElement(ElementName = "FSATotalAmount")]
	public string FSATotalAmount { get; set; }
}
