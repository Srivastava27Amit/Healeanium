@Smoke
Feature: NewSupplierExpenseReject
As a user
I want to reject the request of new bank details of supplier expense
So that request is rejected,then resubmit the details again
Then bank details are successfully inserted after completing the approval

#Test case covered: 59
#Feature: Form

Background:
	Given User logged into the application

@RejectSupplierExpense 
Scenario: J10_Agresso Insert New Supplier with new account number and same sort code with (REJECT RESUBMIT APPROVE)
	When I insert new bank Details with valid account details for supplier expense
	Then supplier bank details are successfully inserted
	When Approver reject the new bank details of supplier expense
	Then New Bank Details of supplier expense is rejected
	And I get notification that Bank details amendment rejected
	When I resubmit the bank details
	Then Bank details are resubmitted successfully.
	When  I complete the rejected workflow of supplier Bank Details
	Then supplier expense's Bank Details workflow should be finished
 

	
