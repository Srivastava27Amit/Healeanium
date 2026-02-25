@Smoke
Feature: Add new bank details of supplier expense
As a user
I want to insert the new banks details of supplier expense
So that bank details are successfully inserted after completing the approval

#Test case covered: 54,25,43,92 ,47,42
#Feature: Form

Background:
	Given User logged into the application

@AddSupplierBankDetails
Scenario: J09_Verify Insert New Supplier with new account number and new sort code (APPROVE) 
	When I insert new bank Details with valid account details for supplier expense
	Then supplier bank details are successfully inserted
	When Approver open the task
	Then Bank account number and sort code should be disabled for approver
	When Approver approves the task
	Then Task should be approved
	# Here we would check the workflow steps,resource id is populated and complete the approval process and verify that approver does not update the bank account number and sort code
	When I verify the state of new bank Details workflow
	Then workflow's state should be finished 
	When I update the account number and sort of new bank details
	Then Bank details should be updated
	When I open the bank details form by value lookup option
	#All the details such as Form Description, Form Owner, User name, Resource Id, Bank account detail, Sort code should get populated
	Then All the form details should be displayed

	
