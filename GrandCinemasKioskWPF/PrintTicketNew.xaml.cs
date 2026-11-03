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

namespace GrandCinemasKioskWPF;

public partial class PrintTicketNew : Window, IComponentConnector
{
	private ErrorLog ErrorLog = new ErrorLog();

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
		}
		catch (Exception ex)
		{
			ErrorLog.ErrorLogMesaage("MainWindow  ", "OnIsBrowserInitializedChanged  ", ex.Message);
		}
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

	public PrintTicketNew()
	{
		InitializeComponent();
	}

	public PrintTicketNew(MainWindow.PrintOrderDetails orderDetails, string KioskDetails)
	{
		InitializeComponent();
		HeadingEng.Text = ConfigurationManager.AppSettings["PrintHeadingEng"].ToString();
		HeadingArb.Text = ConfigurationManager.AppSettings["PrintHeadingArb"].ToString();
		LocationNameEng.Text = ConfigurationManager.AppSettings["PrintLocEng"].ToString();
		LocationNameArb.Text = ConfigurationManager.AppSettings["PrintLocArb"].ToString();
		LocationAddress.Text = AddLineBreak(ConfigurationManager.AppSettings["PrintLocAddress"].ToString());
		Total.Text = string.Format("Total({0})", ConfigurationManager.AppSettings["PrintCurrency"].ToString());
		BorderTkt1.Visibility = Visibility.Collapsed;
		BorderTktVal1.Visibility = Visibility.Collapsed;
		BorderTkt2.Visibility = Visibility.Collapsed;
		BorderTktVal2.Visibility = Visibility.Collapsed;
		BorderLocation.Visibility = Visibility.Collapsed;
		BorderLocationVal.Visibility = Visibility.Collapsed;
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
		LocationVal.Text = orderDetails.cinemaname;
		SessionTimeVal.Text = orderDetails.showtime;
		SessionDateVal.Text = orderDetails.showdate;
		ScreenVal.Text = orderDetails.screen;
		SeatsVal.Text = orderDetails.allseats;
		int num = 0;
		string[] groupingtickets = orderDetails.groupingtickets;
		foreach (string text in groupingtickets)
		{
			string[] array = text.Split('~');
			switch (num)
			{
			case 0:
				TicketType.Text = RemoveLineBreak(array[0]);
				TicketTypeVal.Text = RemoveLineBreak(array[1]);
				break;
			case 1:
				BorderTkt1.Visibility = Visibility.Visible;
				BorderTktVal1.Visibility = Visibility.Visible;
				TicketType1.Text = RemoveLineBreak(array[0]);
				TicketTypeVal1.Text = RemoveLineBreak(array[1]);
				break;
			case 2:
				BorderTkt2.Visibility = Visibility.Visible;
				BorderTktVal2.Visibility = Visibility.Visible;
				TicketType2.Text = RemoveLineBreak(array[0]);
				TicketTypeVal2.Text = RemoveLineBreak(array[1]);
				break;
			}
			num++;
		}
		BorderTkt.Visibility = Visibility.Collapsed;
		BorderTktVal.Visibility = Visibility.Collapsed;
		BorderTkt1.Visibility = Visibility.Collapsed;
		BorderTktVal1.Visibility = Visibility.Collapsed;
		BorderTkt2.Visibility = Visibility.Collapsed;
		BorderTktVal2.Visibility = Visibility.Collapsed;
		TotalVal.Text = orderDetails.totalticketamount;
		KioskNoTime.Text = KioskDetails + "  " + DateTime.Now.ToString("MMddyyyyHHmm");
		BookingNo.Text = orderDetails.bookingid;
		QrBookingNo.Text = orderDetails.qrbookingid;
		if (!string.IsNullOrEmpty(orderDetails.qrcodeurl))
		{
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.UriSource = new Uri(orderDetails.qrcodeurl);
			bitmapImage.EndInit();
			Qrcode.Source = bitmapImage;
		}
		else
		{
			Qrcode.Visibility = Visibility.Collapsed;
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

	private string RemoveLineBreak(string text)
	{
		string result = text;
		if (text.Contains("|"))
		{
			result = text.Replace("|", " ");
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
