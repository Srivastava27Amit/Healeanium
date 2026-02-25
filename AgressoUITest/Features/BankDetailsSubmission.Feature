Feature: Bank Details Submission
As a user
I want to open an existing employee form
So that I can verify submitting bank details successfully

#Test case covered: 11, 14, 63, 69, 70, 76, 99
#Feature: Form

Background:
	Given User logged into the application

@FormEntryManipulation @BankAccountNoAndSortCode @SortCode
Scenario: J11_Agresso Verify flow of Bank Details Submission Form for given users
	When user submits Bank details form with valid details
	Then user verifies validation of bank account number in Bank Details Submission Form
	When user submits a Bank details form with Bank Account Number field blank when Sort Code is entered
	Then error message should be displayed for Bank Account Number
	When user submits a Bank details form with Sort Code field blank when Bank Account Number is entered
	Then error message should be displayed for Sort Code
	When user submits Bank details form with Bank Account Number and Sort Code field blank
	Then error message should be displayed for Both Fields
	When user submits a Bank details form with a five digit Sort Code
	Then user verifies validation of Sort Code
	When user submits Bank details form with invalid Bank Account Number and Sort Code
	Then user verifies validation of Bank Account Number and Sort Code
	When user submits Bank details form with string input and special chars in Bank Account Number and Sort Code fields
	Then verify user able to submit string input and special chars in Bank Account Number and Sort Code fields
