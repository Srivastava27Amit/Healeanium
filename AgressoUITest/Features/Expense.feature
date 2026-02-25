@Expense 
Feature: Expense
As a user
I want to create the expense  and complete the workflow of expense 
So that expense workflow is completed successfully


#Test cases covered: 2,5, 11, 36,37,38, 43,44,27,40
#Feature: Time and Expenses

Background:
	Given User logged into the application

@E2EExpense @Smoke
Scenario Outline: J01_Verify E2E flow of Expense
	When the User creates a new expense of 'Any' category
	Then Expense should be created successfully
	When the User completes the approval process
	Then the status of the expense should be "Finished"
	When the user open the expense
	Then verify the added expense details
	And Expense category field should be disabled


#Test case cover: 16

@ExpenseType 
Scenario:J02_Verify expense types in web agresso.
When the User check the expense types in Fixed registers
Then verify user should be able to see all added expense types.

#Test case cover: 6

@MaximumSizeFileUpload
Scenario:J18_Verify file uploaded of maximum size
	When the User uploads a document for a new expense '<ExpenseCategory>'
	Then the document uploaded should not exceed the the maximum size '<ExpenseCategory>'
	And the document should be uploaded successfully '<ExpenseCategory>'
Examples:
	| ExpenseCategory           |
	| Any                       |

#Test case cover: 15

Scenario: J29_Verify travel expense entry in web agresso
	When the User add a new expense details
	Then Expense details should be added successfully
	When the user performs the following actions on the expense like :add,delete,copy
	Then the adhoc actions should be executed successfully
	When user upload the scanned document in Expense
	Then File is uploaded successfully