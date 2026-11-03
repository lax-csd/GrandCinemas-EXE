using System.Collections.Generic;
using System.Diagnostics;
using System.Timers;
using System.Xml;
using Newtonsoft.Json;

namespace GrandCinemasKioskWPF;

public class KnetWrapper
{
	public class WebResponse
	{
		public string code { get; set; }

		public string message { get; set; }

		public dynamic data { get; set; }

		public string rawpgrespone { get; set; }
	}

	public class EspAdmin
	{
		[JsonProperty("@Action")]
		public string Action { get; set; }

		[JsonProperty("@ActionCode")]
		public string ActionCode { get; set; }

		[JsonProperty("@MessageReasonCode")]
		public string MessageReasonCode { get; set; }

		[JsonProperty("@TerminalId")]
		public string TerminalId { get; set; }
	}

	public class InitRespone
	{
		[JsonProperty("Esp:Admin")]
		public EspAdmin EspAdmin { get; set; }
	}

	public class EspEvent
	{
		[JsonProperty("@TerminalId")]
		public string TerminalId { get; set; }

		[JsonProperty("@EventId")]
		public string EventId { get; set; }

		[JsonProperty("@EventData")]
		public string EventData { get; set; }
	}

	public class EspError
	{
		[JsonProperty("@ActionCode")]
		public string ActionCode { get; set; }

		[JsonProperty("@Description")]
		public string Description { get; set; }

		[JsonProperty("@MessageReasonCode")]
		public string MessageReasonCode { get; set; }

		[JsonProperty("@ResponseCode")]
		public string ResponseCode { get; set; }

		[JsonProperty("@TerminalId")]
		public string TerminalId { get; set; }

		[JsonProperty("@TransactionId")]
		public string TransactionId { get; set; }
	}

	public class PaymentEventRespone
	{
		[JsonProperty("Esp:Event")]
		public EspEvent EspEvent { get; set; }

		[JsonProperty("Esp:Error")]
		public EspError EspError { get; set; }
	}

	public class EspBalance
	{
		[JsonProperty("@AccountType")]
		public string AccountType { get; set; }

		[JsonProperty("@Amount")]
		public string Amount { get; set; }

		[JsonProperty("@AmountType")]
		public string AmountType { get; set; }

		[JsonProperty("@CurrencyCode")]
		public string CurrencyCode { get; set; }

		[JsonProperty("@Sign")]
		public string Sign { get; set; }
	}

	public class EspStructuredDatum
	{
		[JsonProperty("@DoNotPersist")]
		public string DoNotPersist { get; set; }

		[JsonProperty("@Name")]
		public string Name { get; set; }

		[JsonProperty("@PersistUntilAuthorized")]
		public string PersistUntilAuthorized { get; set; }

		[JsonProperty("@Sensitive")]
		public string Sensitive { get; set; }

		[JsonProperty("@Value")]
		public string Value { get; set; }
	}

	public class EspTransaction
	{
		[JsonProperty("@Account")]
		public string Account { get; set; }

		[JsonProperty("@ActionCode")]
		public string ActionCode { get; set; }

		[JsonProperty("@AmountTransactionFee")]
		public string AmountTransactionFee { get; set; }

		[JsonProperty("@AuthorizationNumber")]
		public string AuthorizationNumber { get; set; }

		[JsonProperty("@AuthorizationProfile")]
		public string AuthorizationProfile { get; set; }

		[JsonProperty("@BusinessDate")]
		public string BusinessDate { get; set; }

		[JsonProperty("@CardNumber")]
		public string CardNumber { get; set; }

		[JsonProperty("@CardProductName")]
		public string CardProductName { get; set; }

		[JsonProperty("@CardSequenceNumber")]
		public string CardSequenceNumber { get; set; }

		[JsonProperty("@CardholderName")]
		public string CardholderName { get; set; }

		[JsonProperty("@CurrencyCode")]
		public string CurrencyCode { get; set; }

		[JsonProperty("@DateTime")]
		public string DateTime { get; set; }

		[JsonProperty("@EmvAmount")]
		public string EmvAmount { get; set; }

		[JsonProperty("@EmvAmountOther")]
		public string EmvAmountOther { get; set; }

		[JsonProperty("@EmvApplicationExpiryDate")]
		public string EmvApplicationExpiryDate { get; set; }

		[JsonProperty("@EmvApplicationIdentifier")]
		public string EmvApplicationIdentifier { get; set; }

		[JsonProperty("@EmvApplicationInterchangeProfile")]
		public string EmvApplicationInterchangeProfile { get; set; }

		[JsonProperty("@EmvApplicationLabel")]
		public string EmvApplicationLabel { get; set; }

		[JsonProperty("@EmvApplicationTransactionCounter")]
		public string EmvApplicationTransactionCounter { get; set; }

		[JsonProperty("@EmvApplicationUsageControl")]
		public string EmvApplicationUsageControl { get; set; }

		[JsonProperty("@EmvApplicationVersionNumber")]
		public string EmvApplicationVersionNumber { get; set; }

		[JsonProperty("@EmvAuthorizationResponseCode")]
		public string EmvAuthorizationResponseCode { get; set; }

		[JsonProperty("@EmvCryptogram")]
		public string EmvCryptogram { get; set; }

		[JsonProperty("@EmvCryptogramInformationData")]
		public string EmvCryptogramInformationData { get; set; }

		[JsonProperty("@EmvCvmList")]
		public string EmvCvmList { get; set; }

		[JsonProperty("@EmvCvmResults")]
		public string EmvCvmResults { get; set; }

		[JsonProperty("@EmvInterfaceDeviceSerialNumber")]
		public string EmvInterfaceDeviceSerialNumber { get; set; }

		[JsonProperty("@EmvIssuerActionCodeDefault")]
		public string EmvIssuerActionCodeDefault { get; set; }

		[JsonProperty("@EmvIssuerActionCodeDenial")]
		public string EmvIssuerActionCodeDenial { get; set; }

		[JsonProperty("@EmvIssuerActionCodeOnline")]
		public string EmvIssuerActionCodeOnline { get; set; }

		[JsonProperty("@EmvIssuerApplicationData")]
		public string EmvIssuerApplicationData { get; set; }

		[JsonProperty("@EmvIssuerCountryCode")]
		public string EmvIssuerCountryCode { get; set; }

		[JsonProperty("@EmvTerminalApplicationVersionNumber")]
		public string EmvTerminalApplicationVersionNumber { get; set; }

		[JsonProperty("@EmvTerminalCapabilities")]
		public string EmvTerminalCapabilities { get; set; }

		[JsonProperty("@EmvTerminalCountryCode")]
		public string EmvTerminalCountryCode { get; set; }

		[JsonProperty("@EmvTerminalType")]
		public string EmvTerminalType { get; set; }

		[JsonProperty("@EmvTerminalVerificationResult")]
		public string EmvTerminalVerificationResult { get; set; }

		[JsonProperty("@EmvTransactionCategoryCode")]
		public string EmvTransactionCategoryCode { get; set; }

		[JsonProperty("@EmvTransactionCurrencyCode")]
		public string EmvTransactionCurrencyCode { get; set; }

		[JsonProperty("@EmvTransactionDate")]
		public string EmvTransactionDate { get; set; }

		[JsonProperty("@EmvTransactionStatusInformation")]
		public string EmvTransactionStatusInformation { get; set; }

		[JsonProperty("@EmvTransactionType")]
		public string EmvTransactionType { get; set; }

		[JsonProperty("@EmvUnpredictableNumber")]
		public string EmvUnpredictableNumber { get; set; }

		[JsonProperty("@ExpiryDate")]
		public string ExpiryDate { get; set; }

		[JsonProperty("@LocalDate")]
		public string LocalDate { get; set; }

		[JsonProperty("@LocalTime")]
		public string LocalTime { get; set; }

		[JsonProperty("@MerchantId")]
		public string MerchantId { get; set; }

		[JsonProperty("@MessageReasonCode")]
		public string MessageReasonCode { get; set; }

		[JsonProperty("@PanEntryMode")]
		public string PanEntryMode { get; set; }

		[JsonProperty("@PosCondition")]
		public string PosCondition { get; set; }

		[JsonProperty("@PosDataCode")]
		public string PosDataCode { get; set; }

		[JsonProperty("@ResponseCode")]
		public string ResponseCode { get; set; }

		[JsonProperty("@RetrievalRefNr")]
		public string RetrievalRefNr { get; set; }

		[JsonProperty("@StartDate")]
		public string StartDate { get; set; }

		[JsonProperty("@TerminalId")]
		public string TerminalId { get; set; }

		[JsonProperty("@Track2")]
		public string Track2 { get; set; }

		[JsonProperty("@TransactionAmount")]
		public string TransactionAmount { get; set; }

		[JsonProperty("@TransactionId")]
		public string TransactionId { get; set; }

		[JsonProperty("@Type")]
		public string Type { get; set; }

		[JsonProperty("Esp:Balance")]
		public EspBalance EspBalance { get; set; }

		[JsonProperty("Esp:StructuredData")]
		public List<EspStructuredDatum> EspStructuredData { get; set; }
	}

	public class PaymentResponse
	{
		[JsonProperty("Esp:Transaction")]
		public EspTransaction EspTransaction { get; set; }
	}

	public static Timer EposInitResponseTimer = new Timer();

	public static Timer EposCloseResponseTimer = new Timer();

	public static Stopwatch timer = new Stopwatch();

	public static Stopwatch timer_close = new Stopwatch();

	public static XmlDocument XmlStringToXmlDocument(string xmlstring)
	{
		XmlDocument xmlDocument = new XmlDocument();
		if (!string.IsNullOrEmpty(xmlstring))
		{
			xmlDocument.LoadXml(xmlstring);
		}
		return xmlDocument;
	}

	public static string XmlToJsonString(XmlDocument doc)
	{
		if (doc != null)
		{
			return JsonConvert.SerializeXmlNode(doc, Newtonsoft.Json.Formatting.None, omitRootObject: true);
		}
		return "";
	}
}
