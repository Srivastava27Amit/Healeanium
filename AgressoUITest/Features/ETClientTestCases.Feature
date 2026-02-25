@Smoke @ET
Feature: ETClientTestcases
As as User we verify the requistion end to end flow and sales order flow for ET client

#Test case number:  17,21
#Feature:  Customer and Sales

@E2ESalesOrder
Scenario Outline: J17_Agresso Verify E2E flow of Sales Order for ET client
	Given User logged into the application with client '<clientType>'
	When user create a sales order with necessary details
	Then the sales order should be successfully created
	When I complete the workflow for the sales order
	Then workflow should be finished successfully
	When I open the sales order
	Then verify the customer and sales order details
Examples:
	| clientType |
	| ET         |


#Test case number: 3, 5,7 ,9,22,31,42 ,30
#Feature: Procurement
#Test case number: 7
#Feature: Your employment

@Requisition @E2ERequisitionET
Scenario Outline: J15_Agresso Verify E2E flow of Requisition for ET client
Given User logged into the application with client '<clientType>'
And User change the schedule time of original print out report job
When user create a requisition entry with necessary details
Then the requisition entry should be successfully created
When I complete the workflow for the requisition
Then workflow should be finished successfully
When I navigate to the own requisition page and check the purchase order number
Then the purchase order number should be generated, and the status of the purchase order should be ordered.
And I validate the searched requisition details
When I generate a good receipt against the purchase order
Then the good receipt should be generated successfully.
When I enter (Previously Received Amount + Amount Received) > Ordered Amount.
Then Error message popup with details that changes are not saved."
Examples:
	| clientType |
	| ET         |


#Test case number:  19
#Feature:  Customer and Sales

@CustomerandSales
Scenario Outline: J28_Agresso Verify Customer and Sales in web agresso for ET client
	Given User logged into the application with client '<clientType>'
	When User navigates to Customer and Sales
	Then User should verify Customer Information and Sales Order tab
	When User fills in necessary details
	Then User should verify Simple Sales Orders screen details

Examples:
	| clientType |
	| ET         |



