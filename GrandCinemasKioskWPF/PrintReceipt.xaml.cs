using System;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Xml.Linq;

namespace GrandCinemasKioskWPF;

public partial class PrintReceipt : Window, IComponentConnector
{
	private ErrorLog ErrorLog = new ErrorLog();

	public PrintReceipt()
	{
		InitializeComponent();
	}

	public PrintReceipt(string test)
	{
		InitializeComponent();
	}

	public PrintReceipt(MainWindow.PrintOrderDetails orderDetails, string KioskDetails)
	{
		InitializeComponent();
		int num = 14;
		int num2 = num;
		try
		{
			int num3 = 0;
			if (orderDetails.fnbitems != null && orderDetails.fnbitems.Count() > 0)
			{
				string[] fnbitems = orderDetails.fnbitems;
				foreach (string text in fnbitems)
				{
					grd_PrintReceipt.RowDefinitions.Add(new RowDefinition
					{
						Height = GridLength.Auto
					});
					num3++;
				}
				grd_PrintReceipt.RowDefinitions.Add(new RowDefinition
				{
					Height = new GridLength(22.0)
				});
			}
			grd_PrintReceipt.RowDefinitions.Add(new RowDefinition
			{
				Height = new GridLength(11.0)
			});
			grd_PrintReceipt.RowDefinitions.Add(new RowDefinition
			{
				Height = new GridLength(22.0)
			});
			grd_PrintReceipt.RowDefinitions.Add(new RowDefinition
			{
				Height = new GridLength(11.0)
			});
			grd_PrintReceipt.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
			if (!string.IsNullOrEmpty(orderDetails.transactionid))
			{
				grd_PrintReceipt.RowDefinitions.Add(new RowDefinition
				{
					Height = GridLength.Auto
				});
			}
			if (!string.IsNullOrEmpty(orderDetails.evmtype))
			{
				grd_PrintReceipt.RowDefinitions.Add(new RowDefinition
				{
					Height = GridLength.Auto
				});
			}
			if (!string.IsNullOrEmpty(orderDetails.retrivalrefno))
			{
				grd_PrintReceipt.RowDefinitions.Add(new RowDefinition
				{
					Height = GridLength.Auto
				});
			}
			if (!string.IsNullOrEmpty(orderDetails.cardno))
			{
				grd_PrintReceipt.RowDefinitions.Add(new RowDefinition
				{
					Height = GridLength.Auto
				});
			}
			if (!string.IsNullOrEmpty(orderDetails.panentrymode))
			{
				grd_PrintReceipt.RowDefinitions.Add(new RowDefinition
				{
					Height = GridLength.Auto
				});
			}
			if (!string.IsNullOrEmpty(orderDetails.evmamount))
			{
				grd_PrintReceipt.RowDefinitions.Add(new RowDefinition
				{
					Height = GridLength.Auto
				});
			}
			if (!string.IsNullOrEmpty(orderDetails.actioncode))
			{
				grd_PrintReceipt.RowDefinitions.Add(new RowDefinition
				{
					Height = GridLength.Auto
				});
			}
			if (!string.IsNullOrEmpty(orderDetails.authorizationo))
			{
				grd_PrintReceipt.RowDefinitions.Add(new RowDefinition
				{
					Height = GridLength.Auto
				});
			}
			if (!string.IsNullOrEmpty(orderDetails.cardprocductname))
			{
				grd_PrintReceipt.RowDefinitions.Add(new RowDefinition
				{
					Height = GridLength.Auto
				});
			}
			if (!string.IsNullOrEmpty(orderDetails.merchantid))
			{
				grd_PrintReceipt.RowDefinitions.Add(new RowDefinition
				{
					Height = GridLength.Auto
				});
			}
			if (!string.IsNullOrEmpty(orderDetails.evmapplicationlabel))
			{
				grd_PrintReceipt.RowDefinitions.Add(new RowDefinition
				{
					Height = GridLength.Auto
				});
			}
			if (!string.IsNullOrEmpty(orderDetails.localdate))
			{
				grd_PrintReceipt.RowDefinitions.Add(new RowDefinition
				{
					Height = GridLength.Auto
				});
			}
			grd_PrintReceipt.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
			grd_PrintReceipt.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
			grd_PrintReceipt.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
			grd_PrintReceipt.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
			if (num3 > 0)
			{
				for (int j = 0; j < orderDetails.fnbitems.Count(); j++)
				{
					string[] array = orderDetails.fnbitems[j].Split('~');
					Border border = new Border
					{
						Name = "Border_FNB" + j,
						Padding = new Thickness(2.0, 1.0, 0.0, 0.0),
						BorderThickness = new Thickness(1.0, 0.0, 0.0, 0.0),
						BorderBrush = Brushes.Gray
					};
					border.SetValue(Grid.ColumnProperty, 1);
					border.SetValue(Grid.ColumnSpanProperty, 3);
					border.SetValue(Grid.RowProperty, num2 + j);
					TextBlock child = new TextBlock
					{
						Name = "FNBLbl" + j,
						TextWrapping = TextWrapping.Wrap,
						Text = array[0],
						Width = 128.0,
						HorizontalAlignment = HorizontalAlignment.Left,
						VerticalAlignment = VerticalAlignment.Top,
						FontSize = 13.0
					};
					border.Child = child;
					border.Visibility = Visibility.Collapsed;
					grd_PrintReceipt.Children.Add(border);
					Border border2 = new Border
					{
						Name = "Border_FNBVal" + j,
						Padding = new Thickness(1.0, 1.0, 0.0, 0.0),
						BorderThickness = new Thickness(0.0, 0.0, 1.0, 0.0),
						BorderBrush = Brushes.Gray
					};
					border2.SetValue(Grid.ColumnProperty, 3);
					border2.SetValue(Grid.ColumnSpanProperty, 1);
					border2.SetValue(Grid.RowProperty, num2 + j);
					TextBlock child2 = new TextBlock
					{
						Name = "FNBVal" + j,
						TextWrapping = TextWrapping.Wrap,
						Text = array[1] + " " + orderDetails.currency,
						Width = 125.0,
						HorizontalAlignment = HorizontalAlignment.Left,
						VerticalAlignment = VerticalAlignment.Bottom,
						FontSize = 13.0
					};
					border2.Child = child2;
					border2.Visibility = Visibility.Collapsed;
					grd_PrintReceipt.Children.Add(border2);
				}
				Border border3 = new Border
				{
					Name = "Border_LblFnbTotal",
					Padding = new Thickness(2.0, 2.0, 0.0, 0.0),
					BorderThickness = new Thickness(1.0, 0.0, 0.0, 0.0),
					BorderBrush = Brushes.Gray
				};
				border3.SetValue(Grid.ColumnProperty, 1);
				border3.SetValue(Grid.ColumnSpanProperty, 3);
				border3.SetValue(Grid.RowProperty, num2 + num3);
				TextBlock textBlock = new TextBlock
				{
					Name = "LblFnbTotal",
					Text = string.Format(" Total F&B Price ({0})", ConfigurationManager.AppSettings["PrintCurrency"].ToString()),
					Width = 125.0,
					HorizontalAlignment = HorizontalAlignment.Left,
					VerticalAlignment = VerticalAlignment.Bottom,
					FontSize = 13.0
				};
				textBlock.Visibility = Visibility.Hidden;
				border3.Child = textBlock;
				grd_PrintReceipt.Children.Add(border3);
				Border border4 = new Border
				{
					Name = "Border_FnbTotalVal",
					Padding = new Thickness(1.0, 1.0, 0.0, 0.0),
					BorderThickness = new Thickness(0.0, 0.0, 1.0, 0.0),
					BorderBrush = Brushes.Gray
				};
				border4.SetValue(Grid.ColumnProperty, 3);
				border4.SetValue(Grid.ColumnSpanProperty, 1);
				border4.SetValue(Grid.RowProperty, num2 + num3);
				TextBlock textBlock2 = new TextBlock
				{
					Name = "TotalFnbVal",
					Text = $"{orderDetails.totalfnbamount} {orderDetails.currency}",
					Width = 125.0,
					HorizontalAlignment = HorizontalAlignment.Left,
					VerticalAlignment = VerticalAlignment.Bottom,
					FontSize = 13.0
				};
				textBlock2.Visibility = Visibility.Hidden;
				border4.Child = textBlock2;
				grd_PrintReceipt.Children.Add(border4);
				num2 = num + num3 + 1;
			}
			Border border5 = new Border
			{
				Name = "EmptyBorder_BeforeTotalVal",
				Padding = new Thickness(1.0, 0.0, 0.0, 0.0),
				BorderThickness = new Thickness(1.0, 0.0, 1.0, 0.0),
				BorderBrush = Brushes.Gray
			};
			border5.SetValue(Grid.ColumnProperty, 0);
			border5.SetValue(Grid.ColumnSpanProperty, 4);
			border5.SetValue(Grid.RowProperty, num2);
			grd_PrintReceipt.Children.Add(border5);
			Border border6 = new Border
			{
				Name = "Border_LblTotal",
				Padding = new Thickness(2.0, 0.0, 0.0, 0.0),
				BorderThickness = new Thickness(1.0, 0.0, 0.0, 0.0),
				BorderBrush = Brushes.Gray
			};
			border6.SetValue(Grid.ColumnProperty, 1);
			border6.SetValue(Grid.ColumnSpanProperty, 3);
			border6.SetValue(Grid.RowProperty, num2 + 1);
			TextBlock child3 = new TextBlock
			{
				Name = "LblTotal",
				Text = "Total",
				Width = 125.0,
				HorizontalAlignment = HorizontalAlignment.Left,
				VerticalAlignment = VerticalAlignment.Bottom,
				FontSize = 12.0
			};
			border6.Child = child3;
			grd_PrintReceipt.Children.Add(border6);
			Border border7 = new Border
			{
				Name = "Border_LblTotalVal",
				Padding = new Thickness(1.0, 1.0, 0.0, 0.0),
				BorderThickness = new Thickness(0.0, 0.0, 1.0, 0.0),
				BorderBrush = Brushes.Gray
			};
			border7.SetValue(Grid.ColumnProperty, 3);
			border7.SetValue(Grid.ColumnSpanProperty, 1);
			border7.SetValue(Grid.RowProperty, num2 + 1);
			TextBlock child4 = new TextBlock
			{
				Name = "LblTotalVal",
				Text = string.Format("{0} {1}", Convert.ToDecimal(Convert.ToDecimal(orderDetails.totalticketamount) + Convert.ToDecimal(orderDetails.totalfnbamount)).ToString("0.#####"), orderDetails.currency),
				Width = 125.0,
				HorizontalAlignment = HorizontalAlignment.Left,
				VerticalAlignment = VerticalAlignment.Bottom,
				FontSize = 12.0
			};
			border7.Child = child4;
			grd_PrintReceipt.Children.Add(border7);
			Border border8 = new Border
			{
				Name = "EmptyBorder_AfterTotalVal",
				Padding = new Thickness(1.0, 0.0, 0.0, 0.0),
				BorderThickness = new Thickness(1.0, 0.0, 1.0, 0.0),
				BorderBrush = Brushes.Gray
			};
			border8.SetValue(Grid.ColumnProperty, 0);
			border8.SetValue(Grid.ColumnSpanProperty, 4);
			border8.SetValue(Grid.RowProperty, num2 + 2);
			grd_PrintReceipt.Children.Add(border8);
			Border border9 = new Border
			{
				Name = "Border_Terminalid",
				Padding = new Thickness(1.0, 0.0, 0.0, 0.0),
				BorderThickness = new Thickness(1.0, 1.0, 1.0, 0.0),
				BorderBrush = Brushes.Gray
			};
			border9.SetValue(Grid.ColumnProperty, 1);
			border9.SetValue(Grid.ColumnSpanProperty, 3);
			border9.SetValue(Grid.RowProperty, num2 + 3);
			TextBlock child5 = new TextBlock
			{
				Name = "Terminalid",
				Text = $"{orderDetails.terminalid}",
				HorizontalAlignment = HorizontalAlignment.Center,
				FontSize = 12.0
			};
			border9.Child = child5;
			grd_PrintReceipt.Children.Add(border9);
			if (!string.IsNullOrEmpty(orderDetails.transactionid))
			{
				Border border10 = new Border
				{
					Name = "Border_Transactionid",
					Padding = new Thickness(1.0, 0.0, 0.0, 0.0),
					BorderThickness = new Thickness(1.0, 0.0, 1.0, 0.0),
					BorderBrush = Brushes.Gray
				};
				border10.SetValue(Grid.ColumnProperty, 1);
				border10.SetValue(Grid.ColumnSpanProperty, 3);
				border10.SetValue(Grid.RowProperty, num2 + 4);
				TextBlock child6 = new TextBlock
				{
					Name = "Transactionid",
					Text = $"{orderDetails.transactionid}",
					HorizontalAlignment = HorizontalAlignment.Center,
					FontSize = 12.0
				};
				border10.Child = child6;
				grd_PrintReceipt.Children.Add(border10);
			}
			if (!string.IsNullOrEmpty(orderDetails.evmtype))
			{
				Border border11 = new Border
				{
					Name = "Border_Type",
					Padding = new Thickness(1.0, 0.0, 0.0, 0.0),
					BorderThickness = new Thickness(1.0, 0.0, 1.0, 0.0),
					BorderBrush = Brushes.Gray
				};
				border11.SetValue(Grid.ColumnProperty, 1);
				border11.SetValue(Grid.ColumnSpanProperty, 3);
				border11.SetValue(Grid.RowProperty, num2 + 5);
				TextBlock child7 = new TextBlock
				{
					Name = "Type",
					Text = $"{orderDetails.evmtype}",
					HorizontalAlignment = HorizontalAlignment.Center,
					FontSize = 12.0
				};
				border11.Child = child7;
				grd_PrintReceipt.Children.Add(border11);
			}
			if (!string.IsNullOrEmpty(orderDetails.retrivalrefno))
			{
				Border border12 = new Border
				{
					Name = "Border_Retrivalrefno",
					Padding = new Thickness(1.0, 0.0, 0.0, 0.0),
					BorderThickness = new Thickness(1.0, 0.0, 1.0, 0.0),
					BorderBrush = Brushes.Gray
				};
				border12.SetValue(Grid.ColumnProperty, 1);
				border12.SetValue(Grid.ColumnSpanProperty, 3);
				border12.SetValue(Grid.RowProperty, num2 + 6);
				TextBlock child8 = new TextBlock
				{
					Name = "Retrivalrefno",
					Text = $"{orderDetails.retrivalrefno}",
					HorizontalAlignment = HorizontalAlignment.Center,
					FontSize = 12.0
				};
				border12.Child = child8;
				grd_PrintReceipt.Children.Add(border12);
			}
			if (!string.IsNullOrEmpty(orderDetails.cardno))
			{
				Border border13 = new Border
				{
					Name = "Border_Cardno",
					Padding = new Thickness(1.0, 0.0, 0.0, 0.0),
					BorderThickness = new Thickness(1.0, 0.0, 1.0, 0.0),
					BorderBrush = Brushes.Gray
				};
				border13.SetValue(Grid.ColumnProperty, 1);
				border13.SetValue(Grid.ColumnSpanProperty, 3);
				border13.SetValue(Grid.RowProperty, num2 + 7);
				TextBlock child9 = new TextBlock
				{
					Name = "Cardno",
					Text = $"{orderDetails.cardno}",
					HorizontalAlignment = HorizontalAlignment.Center,
					FontSize = 12.0
				};
				border13.Child = child9;
				grd_PrintReceipt.Children.Add(border13);
			}
			if (!string.IsNullOrEmpty(orderDetails.panentrymode))
			{
				string arg = ((orderDetails.panentrymode == "02") ? "MGS" : ((orderDetails.panentrymode == "05") ? "Chip" : ((orderDetails.panentrymode == "07") ? "NFC" : "")));
				Border border14 = new Border
				{
					Name = "Border_PanEntry",
					Padding = new Thickness(1.0, 0.0, 0.0, 0.0),
					BorderThickness = new Thickness(1.0, 0.0, 1.0, 0.0),
					BorderBrush = Brushes.Gray
				};
				border14.SetValue(Grid.ColumnProperty, 1);
				border14.SetValue(Grid.ColumnSpanProperty, 3);
				border14.SetValue(Grid.RowProperty, num2 + 8);
				TextBlock child10 = new TextBlock
				{
					Name = "PanEntry",
					Text = $"{arg}",
					HorizontalAlignment = HorizontalAlignment.Center,
					FontSize = 12.0
				};
				border14.Child = child10;
				grd_PrintReceipt.Children.Add(border14);
			}
			if (!string.IsNullOrEmpty(orderDetails.evmamount))
			{
				Border border15 = new Border
				{
					Name = "Border_Evmamount",
					Padding = new Thickness(1.0, 0.0, 0.0, 0.0),
					BorderThickness = new Thickness(1.0, 0.0, 1.0, 0.0),
					BorderBrush = Brushes.Gray
				};
				border15.SetValue(Grid.ColumnProperty, 1);
				border15.SetValue(Grid.ColumnSpanProperty, 3);
				border15.SetValue(Grid.RowProperty, num2 + 9);
				TextBlock child11 = new TextBlock
				{
					Name = "Evmamount",
					Text = $"{orderDetails.evmamount}",
					HorizontalAlignment = HorizontalAlignment.Center,
					FontSize = 12.0
				};
				border15.Child = child11;
				grd_PrintReceipt.Children.Add(border15);
			}
			if (!string.IsNullOrEmpty(orderDetails.actioncode))
			{
				Border border16 = new Border
				{
					Name = "Border_Actioncode",
					Padding = new Thickness(1.0, 0.0, 0.0, 0.0),
					BorderThickness = new Thickness(1.0, 0.0, 1.0, 0.0),
					BorderBrush = Brushes.Gray
				};
				border16.SetValue(Grid.ColumnProperty, 1);
				border16.SetValue(Grid.ColumnSpanProperty, 3);
				border16.SetValue(Grid.RowProperty, num2 + 10);
				TextBlock child12 = new TextBlock
				{
					Name = "Actioncode",
					Text = $"{orderDetails.actioncode}",
					HorizontalAlignment = HorizontalAlignment.Center,
					FontSize = 12.0
				};
				border16.Child = child12;
				grd_PrintReceipt.Children.Add(border16);
			}
			if (!string.IsNullOrEmpty(orderDetails.authorizationo))
			{
				Border border17 = new Border
				{
					Name = "Border_Authno",
					Padding = new Thickness(1.0, 0.0, 0.0, 0.0),
					BorderThickness = new Thickness(1.0, 0.0, 1.0, 0.0),
					BorderBrush = Brushes.Gray
				};
				border17.SetValue(Grid.ColumnProperty, 1);
				border17.SetValue(Grid.ColumnSpanProperty, 3);
				border17.SetValue(Grid.RowProperty, num2 + 11);
				TextBlock child13 = new TextBlock
				{
					Name = "Authno",
					Text = $"{orderDetails.authorizationo}",
					HorizontalAlignment = HorizontalAlignment.Center,
					FontSize = 12.0
				};
				border17.Child = child13;
				grd_PrintReceipt.Children.Add(border17);
			}
			if (!string.IsNullOrEmpty(orderDetails.cardprocductname))
			{
				Border border18 = new Border
				{
					Name = "Border_Cardproductname",
					Padding = new Thickness(1.0, 0.0, 0.0, 0.0),
					BorderThickness = new Thickness(1.0, 0.0, 1.0, 0.0),
					BorderBrush = Brushes.Gray
				};
				border18.SetValue(Grid.ColumnProperty, 1);
				border18.SetValue(Grid.ColumnSpanProperty, 3);
				border18.SetValue(Grid.RowProperty, num2 + 12);
				TextBlock child14 = new TextBlock
				{
					Name = "Cardproductname",
					Text = $"{orderDetails.cardprocductname}",
					HorizontalAlignment = HorizontalAlignment.Center,
					FontSize = 12.0
				};
				border18.Child = child14;
				grd_PrintReceipt.Children.Add(border18);
			}
			if (!string.IsNullOrEmpty(orderDetails.merchantid))
			{
				Border border19 = new Border
				{
					Name = "Border_Mercehantid",
					Padding = new Thickness(1.0, 0.0, 0.0, 0.0),
					BorderThickness = new Thickness(1.0, 0.0, 1.0, 0.0),
					BorderBrush = Brushes.Gray
				};
				border19.SetValue(Grid.ColumnProperty, 1);
				border19.SetValue(Grid.ColumnSpanProperty, 3);
				border19.SetValue(Grid.RowProperty, num2 + 13);
				TextBlock child15 = new TextBlock
				{
					Name = "Mercehantid",
					Text = $"{orderDetails.merchantid.TrimEnd()}",
					HorizontalAlignment = HorizontalAlignment.Center,
					FontSize = 12.0
				};
				border19.Child = child15;
				grd_PrintReceipt.Children.Add(border19);
			}
			if (!string.IsNullOrEmpty(orderDetails.evmapplicationlabel))
			{
				Border border20 = new Border
				{
					Name = "Border_Evmaplicationlable",
					Padding = new Thickness(1.0, 0.0, 0.0, 0.0),
					BorderThickness = new Thickness(1.0, 0.0, 1.0, 0.0),
					BorderBrush = Brushes.Gray
				};
				border20.SetValue(Grid.ColumnProperty, 1);
				border20.SetValue(Grid.ColumnSpanProperty, 3);
				border20.SetValue(Grid.RowProperty, num2 + 14);
				TextBlock child16 = new TextBlock
				{
					Name = "Evmaplicationlable",
					Text = $"{orderDetails.evmapplicationlabel}",
					HorizontalAlignment = HorizontalAlignment.Center,
					FontSize = 12.0
				};
				border20.Child = child16;
				grd_PrintReceipt.Children.Add(border20);
			}
			if (!string.IsNullOrEmpty(orderDetails.localdate))
			{
				Border border21 = new Border
				{
					Name = "Border_Localdate",
					Padding = new Thickness(1.0, 0.0, 0.0, 0.0),
					BorderThickness = new Thickness(1.0, 0.0, 1.0, 0.0),
					BorderBrush = Brushes.Gray
				};
				border21.SetValue(Grid.ColumnProperty, 1);
				border21.SetValue(Grid.ColumnSpanProperty, 3);
				border21.SetValue(Grid.RowProperty, num2 + 15);
				TextBlock child17 = new TextBlock
				{
					Name = "Localdate",
					Text = $"{orderDetails.localdate}",
					HorizontalAlignment = HorizontalAlignment.Center,
					FontSize = 12.0
				};
				border21.Child = child17;
				grd_PrintReceipt.Children.Add(border21);
			}
			Border border22 = new Border
			{
				Name = "Border_EvmApplicationIdentifier",
				Padding = new Thickness(1.0, 0.0, 0.0, 0.0),
				BorderThickness = new Thickness(1.0, 0.0, 1.0, 1.0),
				BorderBrush = Brushes.Gray
			};
			border22.SetValue(Grid.ColumnProperty, 1);
			border22.SetValue(Grid.ColumnSpanProperty, 3);
			border22.SetValue(Grid.RowProperty, num2 + 16);
			TextBlock child18 = new TextBlock
			{
				Name = "EvmApplicationIdentifier",
				Text = $"{orderDetails.evmapplicationidentifier}",
				HorizontalAlignment = HorizontalAlignment.Center,
				FontSize = 12.0
			};
			border22.Child = child18;
			grd_PrintReceipt.Children.Add(border22);
			Border border23 = new Border
			{
				Name = "Border_KioskNotime",
				Padding = new Thickness(1.0, 0.0, 0.0, 0.0),
				BorderThickness = new Thickness(1.0, 0.0, 1.0, 0.0),
				BorderBrush = Brushes.Gray
			};
			border23.SetValue(Grid.ColumnProperty, 1);
			border23.SetValue(Grid.ColumnSpanProperty, 3);
			border23.SetValue(Grid.RowProperty, num2 + 17);
			TextBlock child19 = new TextBlock
			{
				Name = "KioskNoTime",
				Text = string.Format("{0} {1}", KioskDetails, DateTime.Now.ToString("MMddyyyyHHmm")),
				HorizontalAlignment = HorizontalAlignment.Center,
				FontSize = 12.0
			};
			border23.Child = child19;
			grd_PrintReceipt.Children.Add(border23);
			Border border24 = new Border
			{
				Name = "Border_VatNumber",
				Padding = new Thickness(1.0, 0.0, 0.0, 0.0),
				BorderThickness = new Thickness(1.0, 0.0, 1.0, 1.0),
				BorderBrush = Brushes.Gray
			};
			border24.SetValue(Grid.ColumnProperty, 1);
			border24.SetValue(Grid.ColumnSpanProperty, 3);
			border24.SetValue(Grid.RowProperty, num2 + 18);
			TextBlock textBlock3 = new TextBlock
			{
				Name = "VatNumber",
				Text = "",
				HorizontalAlignment = HorizontalAlignment.Center,
				FontSize = 12.0
			};
			textBlock3.Visibility = Visibility.Collapsed;
			if (ConfigurationManager.AppSettings["VatText"] != null && !string.IsNullOrEmpty(ConfigurationManager.AppSettings["VatText"].ToString()))
			{
				textBlock3.Text = ConfigurationManager.AppSettings["VatText"].ToString();
				textBlock3.Visibility = Visibility.Visible;
			}
			border24.Child = textBlock3;
			grd_PrintReceipt.Children.Add(border24);
			LblTktTotal.Text = string.Format("Total Ticket Price ({0})", ConfigurationManager.AppSettings["PrintCurrency"].ToString());
			BorderLblBk.Visibility = Visibility.Collapsed;
			BorderLblBkVal.Visibility = Visibility.Collapsed;
			BorderTkt1.Visibility = Visibility.Collapsed;
			BorderTktVal1.Visibility = Visibility.Collapsed;
			BorderTkt2.Visibility = Visibility.Collapsed;
			BorderTktVal2.Visibility = Visibility.Collapsed;
			if (!string.IsNullOrEmpty(orderDetails.bookingid))
			{
				BorderLblBk.Visibility = Visibility.Visible;
				BorderLblBkVal.Visibility = Visibility.Visible;
				BookingID.Text = orderDetails.bookingid;
			}
			if (orderDetails.moviename.Length > 22)
			{
			}
			if (orderDetails.cinemaname.Length > 34)
			{
				Location.FontSize = 13.0;
			}
			MovieName.Text = orderDetails.moviename;
			Location.Text = orderDetails.cinemaname;
			SessionDate.Text = orderDetails.showdate;
			SessionTime.Text = orderDetails.showtime;
			Screen.Text = orderDetails.screen;
			Seats.Text = orderDetails.allseats;
			int num4 = 0;
			string[] groupingtickets = orderDetails.groupingtickets;
			foreach (string text2 in groupingtickets)
			{
				string[] array2 = text2.Split('~');
				switch (num4)
				{
				case 0:
					TicketType.Text = AddLineBreak(array2[0]);
					TicketTypeVal.Text = AddLineBreak(array2[1] + " " + orderDetails.currency);
					break;
				case 1:
					BorderTkt1.Visibility = Visibility.Visible;
					BorderTktVal1.Visibility = Visibility.Visible;
					TicketType1.Text = AddLineBreak(array2[0]);
					TicketTypeVal1.Text = AddLineBreak(array2[1] + " " + orderDetails.currency);
					break;
				case 2:
					BorderTkt2.Visibility = Visibility.Visible;
					BorderTktVal2.Visibility = Visibility.Visible;
					TicketType2.Text = AddLineBreak(array2[0]);
					TicketTypeVal2.Text = AddLineBreak(array2[1] + " " + orderDetails.currency);
					break;
				}
				num4++;
			}
			LblTktTotal.Visibility = Visibility.Hidden;
			TotalTktVal.Visibility = Visibility.Hidden;
			BorderTkt.Visibility = Visibility.Collapsed;
			BorderTktVal.Visibility = Visibility.Collapsed;
			BorderTkt1.Visibility = Visibility.Collapsed;
			BorderTktVal1.Visibility = Visibility.Collapsed;
			BorderTkt2.Visibility = Visibility.Collapsed;
			BorderTktVal2.Visibility = Visibility.Collapsed;
			TotalTktVal.Text = $"{orderDetails.totalticketamount} {orderDetails.currency}";
		}
		catch (Exception)
		{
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
			result = text.Replace("|", string.Empty);
		}
		return result;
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

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		PrintDialog printDialog = new PrintDialog();
		printDialog.PrintVisual(this, "PrintReceipt");
		Close();
	}
}
