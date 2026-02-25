Feature: Requisition


I want to performs the following actions on the requisition line:add,delete,copy,park and reset and create requisition without uploading files.
and verify errors on requisition entry page

#Test case covered: 2

@RequisitionEntryManipulation
Scenario: J04_Agresso Verify E2E Workflow of Requisitions Entry for given users.
	Given User logged into the application
	When User create the requisition entry with all details
	Then all requisition details should be added successfully
	When the user performs the following actions on the requisition line:add,delete,copy,park and reset
	Then the adhoc actions on the requisition line should be executed successfully
	When I add the GL analysis per line item and save the requistion
	Then the requisition entry should be successfully created

#Test case covered: 14 , 20

@Requisition @UploadFiles
Scenario: J23_Verify uploading of files(excels, pdfs, images) in web Agresso.
	Given User logged into the application
	When user create the requisition entry with all details without adding scanned doc
	Then all requisition details should be added successfully
	And user get the notification 'Add Missing Requisition Attachment'
	When user upload the scanned document again
	Then user should be able to upload files

# here we will verify all the error come on request entry page
#Test case covered: 12,18

@Requisition
Scenario: J24_Verify Error messages in web Agresso in Requisition.
	Given User logged into the application
	When User clicks on Save without filling any details in request entry page
	Then User should receives the error messages