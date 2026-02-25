Feature: Employment

Verify the Expense in your employment feature

Background:
	Given User logged into the application

#Test case cover: 4 ,5 
#Feature: Your Employment

@YourEmployment
Scenario Outline: J16_Verify Expense workflow without adding scanned docs in your employment.
	When User creates a new expense '<ExpenseCategory>' without adding scanned doc
	Then Expense should be created successfully
	When I verify a workflow
	Then A delay check should be progress in background.
	And The expense should go back to the initiator to add scanned doc.
	When user upload the scanned document
	Then File is uploaded successfully
	And User resubmit the expense claim
	
Examples:
	| ExpenseCategory           |
	| Any                       |

#Test case cover: 10
#Feature: Your Employment

@YourEmployment
Scenario: J22_Verify Travel expenses enquiry in web Agresso.
	When the User creates a new expense 'Any' in your employment
	Then Expense should be created successfully
	When I search the expense on travel expenses enquiry
	Then I validate the expense details
