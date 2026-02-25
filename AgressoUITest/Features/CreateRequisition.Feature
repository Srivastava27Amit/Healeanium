@Smoke
Feature: New Requisition

I want to create the requisition entry and complete the workflow of requisitions entry
So that requisitions entry workflow is completed successfully
#Feature: Procurement

#Test case covered: 2,11 ,13,17 ,19 , 64
 
@E2ERequisitionEA @Requisition
Scenario Outline: J03_Agresso Verify E2E flow of Requisition
	Given User logged into the application with client '<clientType>'
	#And I activate the automation Po job and deactive the original job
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
	| EA         |










