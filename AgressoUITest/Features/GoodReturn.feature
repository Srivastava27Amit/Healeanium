Feature: GoodReturn

Validate good return feature
#Feature: Procurement
#Test case number: 62

@E2ERequisitionEA @Requisition @GoodReturn
Scenario: J20_Verify Goods return in web agresso
	Given User logged into the application with client 'EA'
	#And I activate the automation Po job and deactive the original job
	When user create a requisition entry with necessary details
	Then the requisition entry should be successfully created
	When I complete the workflow for the requisition
	Then workflow should be finished successfully
	When I navigate to the own requisition page and check the purchase order number
	Then the purchase order number should be generated, and the status of the purchase order should be ordered.
	When I generate a good receipt against the purchase order with less amount
	Then the good receipt should be generated successfully.
	When I generate a reciept against the purchase order by good return option
	Then the good return receipt should be generated successfully.
