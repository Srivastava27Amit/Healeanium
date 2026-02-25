@Smoke @EH
Feature: EHClientTestcases
As as User we verify the requistion end to end flow and sales order flow for EH client

#Test case number:  18,22
#Feature:  Customer and Sales

@E2ESalesOrder
Scenario Outline: J14_Agresso Verify E2E flow of Sales Order for EH client
	Given User logged into the application with client '<clientType>'
	When user create a sales order with necessary details
	Then the sales order should be successfully created
	When I complete the workflow for the sales order
	Then workflow should be finished successfully
	When I open the sales order
	Then verify the customer and sales order details
Examples:
	| clientType |
	| EH         |

#Test case number:  20
#Feature:  Customer and Sales

@CustomerandSales
Scenario Outline: J27_Agresso Verify Customer and Sales in web agresso for EH client
	Given User logged into the application with client '<clientType>'
	When User navigates to Customer and Sales
	Then User should verify Customer Information and Sales Order tab
	When User fills in necessary details
	Then User should verify Simple Sales Orders screen details

Examples:
	| clientType |
	| EH         |



#Feature: Procurement
#Test case number: 4,6 ,8 ,10,29,32,33
#Feature: Your employment
#Test case number: 6

@Requisition @E2ERequisitionEH
Scenario Outline: J13_Agresso Verify E2E flow of Requisition for EH client
Given User logged into the application with client '<clientType>'
	When User navigates to Customer and Sales
	Then User should verify Customer Information and Sales Order tab
	When User fills in necessary details
	Then User should verify Simple Sales Orders screen details
Examples:
	| clientType |
	| EH         |


