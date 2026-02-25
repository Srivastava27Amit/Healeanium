Feature: Supplier Information
As a user
I want to verify the Supplier
So that Supplier is verified successfully in web agresso
#Test case number: 63
#Feature: Procurement

Background:
Given User logged into the application

@SupplierInformation
Scenario: J08_Agresso Verify supplier in web agresso
When the User navigates to Procurement->Supplier Information->Suppliers
And the User searches for a supplier
Then verify User should be able to see supplier details
