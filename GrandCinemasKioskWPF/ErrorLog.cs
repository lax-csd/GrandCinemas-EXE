using System;
using System.IO;
using System.Text;

namespace GrandCinemasKioskWPF;

public class ErrorLog
{
	private ErrorLogModel errorLogModel = new ErrorLogModel();

	public void ErrorLogMesaage(string controllerName, string actionName, string errorLogModel)
	{
		string text = "ErrorLog_";
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(errorLogModel);
		if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + "/Errorlogs"))
		{
			Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + "/Errorlogs");
		}
		using StreamWriter streamWriter = new StreamWriter(AppDomain.CurrentDomain.BaseDirectory + "/Errorlogs/" + text + DateTime.Now.ToString("yyyyMMdd") + ".txt", append: true);
		streamWriter.WriteLine(stringBuilder.ToString());
		streamWriter.WriteLine("--------------------Start------------------------");
		streamWriter.WriteLine("Date".PadRight(20, ' ') + ":" + DateTime.Now.ToString());
		streamWriter.WriteLine("ControllerName".PadRight(20, ' ') + ":" + controllerName.PadRight(10, ' ') + "           ActionName".PadRight(10, ' ') + ":" + actionName);
		streamWriter.WriteLine("Error Message".PadRight(20, ' ') + ":" + stringBuilder.ToString());
		streamWriter.WriteLine("--------------------end------------------------");
	}

	public void ErrorLogMesaage(string controllerName, string actionName, ErrorLogModel errorLogModel)
	{
		string text = "ErrorLog_";
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(errorLogModel.header);
		stringBuilder.AppendLine();
		stringBuilder.Append("Entry Time Stamp".PadRight(20, ' ') + "-".PadRight(10, ' ') + errorLogModel.entryTimeStamp);
		stringBuilder.AppendLine();
		stringBuilder.Append("Error".PadRight(28, ' ') + "-".PadRight(10, ' ') + errorLogModel.error);
		stringBuilder.AppendLine();
		stringBuilder.Append("Error Code".PadRight(24, ' ') + "-".PadRight(10, ' ') + errorLogModel.errorCode);
		stringBuilder.AppendLine();
		stringBuilder.Append("Http Header".PadRight(23, ' ') + "-".PadRight(10, ' ') + errorLogModel.httpHeader);
		stringBuilder.AppendLine();
		stringBuilder.Append("URL".PadRight(27, ' ') + "-".PadRight(10, ' ') + errorLogModel.url);
		stringBuilder.AppendLine();
		stringBuilder.Append("Controller".PadRight(26, ' ') + "-".PadRight(10, ' ') + errorLogModel.controller);
		stringBuilder.AppendLine();
		stringBuilder.Append("Method".PadRight(25, ' ') + "-".PadRight(10, ' ') + errorLogModel.actionMethod);
		stringBuilder.AppendLine();
		stringBuilder.Append("User Input".PadRight(25, ' ') + "-".PadRight(10, ' ') + errorLogModel.input);
		stringBuilder.AppendLine();
		stringBuilder.Append("Error Type".PadRight(25, ' ') + "-".PadRight(10, ' ') + errorLogModel.type);
		stringBuilder.AppendLine();
		stringBuilder.Append("Error Message".PadRight(22, ' ') + "-".PadRight(10, ' ') + errorLogModel.errMessage);
		stringBuilder.AppendLine();
		stringBuilder.Append("Stack Trace".PadRight(24, ' ') + "-".PadRight(10, ' ') + errorLogModel.stackTrace);
		stringBuilder.AppendLine();
		stringBuilder.Append("Status Code".PadRight(24, ' ') + "-".PadRight(10, ' ') + errorLogModel.repCode);
		stringBuilder.AppendLine();
		stringBuilder.Append("Status Message".PadRight(22, ' ') + "-".PadRight(10, ' ') + errorLogModel.repMessage);
		stringBuilder.AppendLine();
		stringBuilder.Append("Exit Time Stamp".PadRight(22, ' ') + "-".PadRight(10, ' ') + errorLogModel.exitTimeStamp);
		stringBuilder.AppendLine();
		if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + "/Errorlogs"))
		{
			Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + "/Errorlogs");
		}
		using StreamWriter streamWriter = new StreamWriter(AppDomain.CurrentDomain.BaseDirectory + "/Errorlogs/" + text + DateTime.Now.ToString("yyyyMMdd") + ".txt", append: true);
		streamWriter.WriteLine(stringBuilder.ToString());
	}

	public void ErrorLogClientMessage(string WorkStationName, string actionName, string ErrorMessage)
	{
		string text = "ErrorLog_";
		if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + "/Errorlogs"))
		{
			Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + "/Errorlogs");
		}
		using StreamWriter streamWriter = new StreamWriter(AppDomain.CurrentDomain.BaseDirectory + "/Errorlogs/" + text + DateTime.Now.ToString("yyyyMMdd") + ".txt", append: true);
		streamWriter.WriteLine("--------------------Start------------------------");
		streamWriter.WriteLine("Date".PadRight(20, ' ') + ":" + DateTime.Now.ToString());
		streamWriter.WriteLine("WorkStationName".PadRight(20, ' ') + ":" + WorkStationName.PadRight(10, ' ') + "           ActionName".PadRight(10, ' ') + ":" + actionName);
		streamWriter.WriteLine("Error Message".PadRight(20, ' ') + ":" + ErrorMessage);
		streamWriter.WriteLine("--------------------end------------------------");
	}
}
