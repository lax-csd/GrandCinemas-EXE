using System.ComponentModel;

namespace GrandCinemasKioskWPF.Models;

public enum SAMAResponseCode
{
	[Description("Unknown")]
	Unknown = -1,
	[Description("Approved")]
	Approved = 0,
	[Description("Honor with identification")]
	HonorWithIdentification = 1,
	[Description("Approved (VIP)")]
	ApprovedVIP = 3,
	[Description("Approved, update ICC (To be used when a response includes an issuer script.This code is used for SPANonly.)")]
	ApprovedUpdateICC = 7,
	[Description("Offline Approved (Chip only) ")]
	OfflineApproved = 87,
	[Description("Unable to go On-line. Off-line approved (Chip only)")]
	UnableToGoOnlineOfflineApproved = 89,
	[Description("Do not honor")]
	DoNotHonor = 100,
	[Description("Expired card")]
	ExpiredCard = 101,
	[Description("Suspected fraud (To be used when ARQC validation fails)")]
	SuspectFraud = 102,
	[Description("Card acceptor contact acquirer")]
	CardAcceptorContactAcquirer = 103,
	[Description("Restricted card")]
	RestrictCard = 104,
	[Description("Card acceptor call acquirer’s security department")]
	CardAcceptorCallAcquirersAecurityDepartment = 105,
	[Description("Allowable PIN tries exceeded")]
	AllowablePINTriesExceeded = 106,
	[Description("Refer to card issuer")]
	ReferToCardIssuer = 107,
	[Description("Refer to card issuer’s special conditions")]
	ReferToCardIssuersSpecialConditions = 108,
	[Description("Invalid merchant")]
	InvalidMerchant = 109,
	[Description("Invalid amount")]
	InvalidAmount = 110,
	[Description("Invalid card number")]
	InvalidCardNumber = 111,
	[Description("PIN data required")]
	PINDataRequired = 112,
	[Description("No account of type requested")]
	NoAccountOfTypeRequested = 114,
	[Description("Requested function not supported")]
	RequestedFunctionNotSupported = 115,
	[Description("Not sufficient funds")]
	NotSufficientFunds = 116,
	[Description("Incorrect PIN")]
	IncorrectPIN = 117,
	[Description("No card record")]
	NoCardRecord = 118,
	[Description("Transaction not permitted to cardholder")]
	TransactionNotPermittedToCardholder = 119,
	[Description("Transaction not permitted to terminal")]
	TransactionNotPermittedToTerminal = 120,
	[Description("Exceeds withdrawal amount limit")]
	ExceedsWithdrawalAmountLimit = 121,
	[Description("Security violation")]
	SecurityViolation = 122,
	[Description("Exceeds withdrawal frequency limit")]
	ExceedsWithdrawalFrequencyLimit = 123,
	[Description("Card not effective")]
	CardNotEffective = 125,
	[Description("Invalid PIN block")]
	InvalidPINBlock = 126,
	[Description("PIN length error")]
	PINLengthError = 127,
	[Description("PIN key synch error")]
	PINKeySynchError = 128,
	[Description("Suspected counterfeit card")]
	SuspectedCounterfeitCard = 129,
	[Description("Invalid date (Visa 80)")]
	InvalidDateVisa80 = 182,
	[Description("Cryptographic error found in PIN or CVV (Visa 81)")]
	CryptographicErrorFoundInPINorCVVVisa81 = 183,
	[Description("Incorrect CVV (Visa 82)")]
	IncorrectCVVVisa82 = 184,
	[Description("Unable to verify PIN (Visa 83)")]
	UnableToVerifyPINVisa83 = 185,
	[Description("Offline declined ")]
	OfflineDeclined = 188,
	[Description("Unable to go online – Offline declined")]
	UnableToGoOnlineOfflineDeclined = 190,
	[Description("Do not honor")]
	DoNotHonor2 = 200,
	[Description("Expired card")]
	ExpiredCard2 = 201,
	[Description("Suspected fraud (To be used when ARQC validation fails)")]
	SuspectedFraudToBeUsedWhenARQCValidationFails = 202,
	[Description("Card acceptor contact acquirer ")]
	CardAcceptorContactAcquirer2 = 203,
	[Description("Restricted card")]
	RestrictedCard = 204,
	[Description("Card acceptor call acquirer’s security department")]
	CardAcceptorCallAcquirersSecurityDepartment = 205,
	[Description("Allowable PIN tries exceeded")]
	AllowablePINTriesExceeded2 = 206,
	[Description("Special conditions")]
	SpecialConditions = 207,
	[Description("Lost card")]
	LostCard = 208,
	[Description("Stolen card")]
	StolenCard = 209,
	[Description("Suspected counterfeit card")]
	SuspectedCounterfeitCard2 = 210,
	[Description("Accepted")]
	Accepted = 400,
	[Description("Invalid transaction")]
	InvalidTransaction = 902,
	[Description("Re-enter transaction")]
	ReEnterTransaction = 903,
	[Description("Format error")]
	FormatError = 904,
	[Description("Cutover in process")]
	CutoverInProcess = 906,
	[Description("Card issuer or switch inoperative")]
	CardIssuerOrSwitchInoperative = 907,
	[Description("Transaction destination cannot be found for routing")]
	TransactionDestinationCannotBeFoundForRouting = 908,
	[Description("System malfunction")]
	SystemMalfunction = 909,
	[Description("Card issuer signed off ")]
	CardIssuerSignedOff = 910,
	[Description("Card issuer timed out ")]
	CardIssuerTimedOut = 911,
	[Description("Card issuer unavailable")]
	CardIssuerUnavailable = 912,
	[Description("Duplicate transmission")]
	DuplicateTransmission = 913,
	[Description("Not able to trace back to original transaction")]
	NotAbleToTraceBackToOriginalTransaction = 914,
	[Description("Reconciliation cutover or checkpoint error ")]
	ReconciliationCutoverOrCheckpointError = 915,
	[Description("MAC incorrect (permissible in 1644) ")]
	MACIncorrect = 916,
	[Description("MAC key sync")]
	MACKeySync = 917,
	[Description("No communication keys available for use")]
	NoCommunicationKeysAvailableForUse = 918,
	[Description("Encryption key sync error")]
	EncryptionKeySyncError = 919,
	[Description("Security software/hardware error – try againx")]
	SecuritySoftwareHardwareErrorTryAgain = 920,
	[Description("Security software/hardware error – no action")]
	SecuritySoftwareHardwareErrorNoAction = 921,
	[Description("Message number out of sequence ")]
	MessageNumberOutOfSequence = 922,
	[Description("Request in progress")]
	RequestInProgress = 923,
	[Description("Unknown terminal")]
	UnknownTerminal = 940,
	[Description("Invalid Reconciliation Date")]
	InvalidReconciliationDate = 942
}
