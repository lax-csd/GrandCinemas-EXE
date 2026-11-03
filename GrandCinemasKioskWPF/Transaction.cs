using System.Xml.Serialization;

namespace GrandCinemasKioskWPF;

[XmlRoot(ElementName = "Transaction")]
public class Transaction
{
	[XmlElement(ElementName = "HostOrIP")]
	public string HostOrIP { get; set; }

	[XmlElement(ElementName = "IpPort")]
	public string IpPort { get; set; }

	[XmlElement(ElementName = "MerchantID")]
	public string MerchantID { get; set; }

	[XmlElement(ElementName = "TerminalID")]
	public string TerminalID { get; set; }

	[XmlElement(ElementName = "POSPackageID")]
	public string POSPackageID { get; set; }

	[XmlElement(ElementName = "OperatorID")]
	public string OperatorID { get; set; }

	[XmlElement(ElementName = "UserTrace")]
	public string UserTrace { get; set; }

	[XmlElement(ElementName = "CardType")]
	public string CardType { get; set; }

	[XmlElement(ElementName = "TranCode")]
	public string TranCode { get; set; }

	[XmlElement(ElementName = "CollectData")]
	public string CollectData { get; set; }

	[XmlElement(ElementName = "SecureDevice")]
	public string SecureDevice { get; set; }

	[XmlElement(ElementName = "ComPort")]
	public string ComPort { get; set; }

	[XmlElement(ElementName = "PinPadIpAddress")]
	public string PinPadIpAddress { get; set; }

	[XmlElement(ElementName = "PinPadIpPort")]
	public string PinPadIpPort { get; set; }

	[XmlElement(ElementName = "Account")]
	public Account Account { get; set; }

	[XmlElement(ElementName = "InvoiceNo")]
	public string InvoiceNo { get; set; }

	[XmlElement(ElementName = "RefNo")]
	public string RefNo { get; set; }

	[XmlElement(ElementName = "Amount")]
	public Amount Amount { get; set; }

	[XmlElement(ElementName = "FSABins")]
	public string FSABins { get; set; }

	[XmlElement(ElementName = "SequenceNo")]
	public string SequenceNo { get; set; }

	[XmlElement(ElementName = "OKAmount")]
	public string OKAmount { get; set; }

	[XmlElement(ElementName = "LaneID")]
	public string LaneID { get; set; }

	[XmlElement(ElementName = "Duplicate")]
	public string Duplicate { get; set; }

	[XmlElement(ElementName = "AVS")]
	public AVS AVS { get; set; }

	[XmlElement(ElementName = "TranInfo")]
	public TranInfo TranInfo { get; set; }

	[XmlElement(ElementName = "PartialAuth")]
	public string PartialAuth { get; set; }

	[XmlElement(ElementName = "RecordNo")]
	public string RecordNo { get; set; }

	[XmlElement(ElementName = "Frequency")]
	public string Frequency { get; set; }

	[XmlElement(ElementName = "DisplayTextHandle")]
	public string DisplayTextHandle { get; set; }

	[XmlElement(ElementName = "ForceOffline")]
	public string ForceOffline { get; set; }

	[XmlElement(ElementName = "MaxTransactions")]
	public string MaxTransactions { get; set; }

	[XmlElement(ElementName = "OfflineTransactionPurchaseLimit")]
	public string OfflineTransactionPurchaseLimit { get; set; }
}
