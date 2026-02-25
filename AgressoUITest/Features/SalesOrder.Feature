@Smoke
Feature: Sales Order
As a user
I want to create the sales order and complete the workflow of sales order 
So that sales order workflow is completed successfully

#Test case number: 23, 27 ,28
#Feature: Customer and Sales

@E2ESalesOrder
Scenario Outline: J06_Agresso Verify E2E flow of Sales Order
	Given User logged into the application with client 'EA'
	When user create a sales order with necessary details
	Then the sales order should be successfully created
	When I complete the workflow for the sales order
	Then workflow should be finished successfully
	When I open the sales order
	Then verify the customer and sales order details

#Test case number: 29

@SalesOrder @RejectSalesOrder
Scenario: J26_Agresso Verify that sales order is rejected after submitting by the approvers
	Given User logged into the application with client 'EA'
	When user create a sales order with necessary details
	Then the sales order should be successfully created
	When I reject the workflow for the sales order
	Then workflow should be rejected successfully

#Test case number: 26

@SimpleSalesOrders
Scenario Outline: J25_Agresso Verify Simple sales orders in web agresso
Given User logged into the application with client 'EA'
When user create a sales order with illegal tax code
Then verify user should receive error under Tax Code

	