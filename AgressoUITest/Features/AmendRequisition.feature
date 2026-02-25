@Smoke
Feature: Amend Requisition
As a user
I want to update the existing requsition after the first level of approval
So that after changes requsition workflow is successfully completed

#Test case covered: 65,68,71
#Feature: Procurement

Background:
Given User logged into the application

@UpdateRequisition
Scenario: J05_Agresso Verify user able to amend the values of NEW requisition state is in progress
When user create a requisition entry with necessary details
Then the requisition entry should be successfully created
When finance approver approves the requistion
Then requistion should be approved successfully
When requisition initiator amend the "product, price and Costc" value of new requistion which is in progress
Then validate user is able to amend the values
When we approve the requisition with approver x and approver 2x
Then workflow should be finished successfully

#Test case covered: 69
#Feature: Procurement
@UpdateRequisition
Scenario: J30_Agresso Verify whether finance approver able to finish the workflow after changes to value of NEW requisition
When user create a requisition entry with necessary details
And requisition initiator amend the "product, price and Costc" value of new requistion which is in progress
Then validate user is able to amend the values
When we approve the requisition with approver x and approver 2x
Then workflow should be finished successfully