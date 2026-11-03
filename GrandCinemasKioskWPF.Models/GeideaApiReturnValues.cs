using System.ComponentModel;

namespace GrandCinemasKioskWPF.Models;

public enum GeideaApiReturnValues
{
	[Description("Success")]
	Success = 0,
	[Description("Library Failed")]
	LibraryFailed = -1,
	[Description("No Response Receivedr")]
	NoResponseReceived = -2,
	[Description("Not able to open port")]
	NotAbleToOpenPort = -3,
	[Description("Acknowledgement Failed")]
	AcknowledgementFailed = -4,
	[Description("Terminal TMS not Loaded")]
	TerminalTMSNotLoaded = 1,
	[Description("Blocked Card")]
	BlockedCard = 2,
	[Description("No Active Application Found")]
	NoActiveApplicationFound = 3,
	[Description("Card Read Error")]
	CardReadError = 4,
	[Description("Insert Card Only")]
	InsertCardOnly = 5,
	[Description("Maximum Amount Limit Exceeded")]
	MaximumAmountLimitExceeded = 6,
	[Description("PIN Quit")]
	PINQuit = 7,
	[Description("User Cancelled or Timeout")]
	UserCancelledOrTimeout = 8,
	[Description("Data Error")]
	DataError = 9,
	[Description("Card Scheme Not Supported")]
	CardSchemeNotSupported = 10,
	[Description("Terminal Busy")]
	TerminalBusy = 11,
	[Description("Paper Out")]
	PaperOut = 12,
	[Description("No Reconciliation Record found")]
	NoReconciliationRecordFound = 13,
	[Description("Transaction Cancelled")]
	TransactionCancelled = 14,
	[Description("De-SAF Processing")]
	DeSAFProcessing = 15,
	[Description("Transaction Not Allowed")]
	TransactionNotAllowed = 16,
	[Description("Reconciliation Failed")]
	ReconciliationFailed = 17
}
