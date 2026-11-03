namespace GrandCinemasKioskWPF.Models;

public class GeideaTransactionResponse
{
	private string responseCode;

	private SAMAResponseCode _responseCode = SAMAResponseCode.Unknown;

	public string AuthorizationCode { get; set; }

	public string CardExpiryDate { get; set; }

	public string ERCReferenceNumber { get; set; }

	public string HTMLFormatOfReceipt { get; set; }

	public string MerchantID { get; set; }

	public string PANNumber { get; set; }

	public string PuchaseAmount { get; set; }

	public string ResponseCode
	{
		get
		{
			return responseCode;
		}
		set
		{
			responseCode = value;
			ParseSAMA();
		}
	}

	public SAMAResponseCode SAMAResponseCode => _responseCode;

	public string SchemeID { get; set; }

	public string TerminalID { get; set; }

	public string TransactionDateTime { get; set; }

	public string TransactionRNNNumber { get; set; }

	public bool TransactionSuccess => ((SAMAResponseCode > SAMAResponseCode.Unknown && SAMAResponseCode < SAMAResponseCode.DoNotHonor) || SAMAResponseCode == SAMAResponseCode.Accepted) ? true : false;

	private void ParseSAMA()
	{
		if (_responseCode != SAMAResponseCode.Unknown || string.IsNullOrEmpty(ResponseCode))
		{
			_responseCode = SAMAResponseCode.Unknown;
			return;
		}
		int result = -1;
		int.TryParse(ResponseCode, out result);
		if (result != -1)
		{
			_responseCode = (SAMAResponseCode)result;
		}
	}
}
