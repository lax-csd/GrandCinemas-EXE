using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using System.Xml.Linq;
using GrandCinemasKioskWPF.Logging;

namespace GrandCinemasKioskWPF;

public partial class PrintTicket : Window, IComponentConnector
{
	private ErrorLog ErrorLog = new ErrorLog();

	public PrintTicket()
	{
		InitializeComponent();
	}

	public PrintTicket(string test)
	{
		InitializeComponent();
	}

	private string printReceiptXML(XElement printData)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (XElement item in printData.Descendants())
		{
			stringBuilder.AppendLine(item.Value.TrimStart('.'));
		}
		return stringBuilder.ToString();
	}

	public PrintTicket(MainWindow.PrintOrderDetails orderDetails, string Seats, string ticketType, string KioskDetails)
	{
		InitializeComponent();
		HeadingEng.Text = ConfigurationManager.AppSettings["PrintHeadingEng"].ToString();
		HeadingArb.Text = ConfigurationManager.AppSettings["PrintHeadingArb"].ToString();
		LocationNameEng.Text = ConfigurationManager.AppSettings["PrintLocEng"].ToString();
		LocationNameArb.Text = ConfigurationManager.AppSettings["PrintLocArb"].ToString();
		LocationAddress.Text = AddLineBreak(ConfigurationManager.AppSettings["PrintLocAddress"].ToString());
		Total.Text = string.Format("Total({0})", ConfigurationManager.AppSettings["PrintCurrency"].ToString());
		VatNumber.Visibility = Visibility.Collapsed;
		PaymentID.Visibility = Visibility.Collapsed;
		TrackID.Visibility = Visibility.Collapsed;
		if (ConfigurationManager.AppSettings["VatText"] != null)
		{
			VatNumber.Text = ConfigurationManager.AppSettings["VatText"].ToString();
			VatNumber.Visibility = Visibility.Visible;
		}
		BookingNo.Text = orderDetails.bookingid;
		MovieName.Text = orderDetails.moviename;
		if (orderDetails.moviename.Length > 22)
		{
			MovieName.FontSize = 22.0;
		}
		MovieNameArb.Text = orderDetails.movienamearabic;
		if (orderDetails.movienamearabic.Length > 22)
		{
			MovieNameArb.FontSize = 22.0;
		}
		RatingVal.Text = orderDetails.rating;
		RatingDescEngArb.Text = AddLineBreak(orderDetails.ratingdescription + "||" + orderDetails.ratingdescriptionarabic);
		ScreenVal.Text = orderDetails.screen;
		if (orderDetails.screen.Length > 10)
		{
			ScreenVal.FontSize = 20.0;
		}
		SeatVal.Text = Seats;
		SessionTimeVal.Text = orderDetails.showtime;
		SessionDateVal.Text = orderDetails.showdate;
		BorderTkt.Visibility = Visibility.Collapsed;
		BorderTktVal.Visibility = Visibility.Collapsed;
		string[] array = ticketType.Split('~');
		TicketType.Text = array[0];
		TicketTypeAmtVal.Text = array[1];
		TotalVal.Text = array[1];
		QrBookingNo.Text = orderDetails.qrbookingid;
		if (!string.IsNullOrEmpty(orderDetails.qrcodeurl))
		{
			DownloadImage(orderDetails.qrcodeurl);
		}
		else
		{
			Qrcode.Visibility = Visibility.Collapsed;
		}
		KioskNoTime.Text = KioskDetails + "  " + DateTime.Now.ToString("MMddyyyyHHmm");
	}

	private void DownloadImage(string ImageUrl)
	{
		try
		{
			BitmapImage bitmapImage = new BitmapImage();
			int num = 100;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			WebRequest webRequest = WebRequest.Create(new Uri(ImageUrl, UriKind.Absolute));
			webRequest.Timeout = -1;
			WebResponse response = webRequest.GetResponse();
			Stream responseStream = response.GetResponseStream();
			BinaryReader binaryReader = new BinaryReader(responseStream);
			MemoryStream memoryStream = new MemoryStream();
			byte[] buffer = new byte[num];
			for (int num2 = binaryReader.Read(buffer, 0, num); num2 > 0; num2 = binaryReader.Read(buffer, 0, num))
			{
				memoryStream.Write(buffer, 0, num2);
			}
			bitmapImage.BeginInit();
			memoryStream.Seek(0L, SeekOrigin.Begin);
			bitmapImage.StreamSource = memoryStream;
			bitmapImage.EndInit();
			Qrcode.Source = bitmapImage;
		}
		catch (Exception)
		{
			Log.isImageError = true;
		}
	}

	private string AddLineBreak(string text)
	{
		string result = text;
		if (text.Contains("|"))
		{
			result = text.Replace("|", Environment.NewLine);
		}
		return result;
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		PrintDialog printDialog = new PrintDialog();
		printDialog.PrintVisual(this, "PrintTicket");
		Close();
	}
}
