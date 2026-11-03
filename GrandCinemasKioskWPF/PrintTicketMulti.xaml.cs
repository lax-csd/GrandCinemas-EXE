using System;
using System.IO;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media.Imaging;

namespace GrandCinemasKioskWPF;

public partial class PrintTicketMulti : Window, IComponentConnector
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
			QR_code.Source = bitmapImage;
		}
		catch (Exception ex)
		{
			ErrorLog.ErrorLogMesaage("MainWindow  ", "OnIsBrowserInitializedChanged  ", ex.Message);
		}
	}

	public PrintTicketMulti()
	{
		InitializeComponent();
	}

	public PrintTicketMulti(string test)
	{
		InitializeComponent();
	}

	public PrintTicketMulti(string BookingId, string Movie, string Screen, string ShowTime, string Seats, string QRCodeURL)
	{
		InitializeComponent();
		BookingIdTxt.Text = BookingId;
		StrikeLogo.Source = new BitmapImage(new Uri("/ic-footerlogo.png", UriKind.Relative));
		DownloadImage(QRCodeURL);
		MovieTxt.Text = Movie;
		ScreenTxt.Text = Screen;
		ShowTimeTxt.Text = ShowTime;
		SeatsTxt.Text = Seats;
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		PrintDialog printDialog = new PrintDialog();
		printDialog.PrintVisual(this, "PrintTicket");
		Close();
	}
}
