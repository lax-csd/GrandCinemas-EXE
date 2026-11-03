using System.Collections.Generic;

namespace CefSharp.MinimalExample.Wpf;

public class BookingHistoryLight
{
	public string confirmationId { get; set; }

	public string filmid { get; set; }

	public string filmname { get; set; }

	public string genre { get; set; }

	public string rating { get; set; }

	public string runtime { get; set; }

	public string language { get; set; }

	public string BookingId { get; set; }

	public string cinemaid { get; set; }

	public string cinemaname { get; set; }

	public string expId { get; set; }

	public string expname { get; set; }

	public string displaydate { get; set; }

	public string displaytime { get; set; }

	public string image { get; set; }

	public string[] seats { get; set; }

	public int tickets { get; set; }

	public string restofdays { get; set; }

	public string transnId { get; set; }

	public string paymentId { get; set; }

	public string qrcode { get; set; }

	public string screenName { get; set; }

	public int quantity { get; set; }

	public string barcode { get; set; }

	public string loyaltypoints { get; set; }

	public decimal totalprice { get; set; }

	public decimal Vat { get; set; }

	public decimal Grandtotal { get; set; }

	public string currency { get; set; }

	public List<SelectedOrderInfo> seatList { get; set; }
}
