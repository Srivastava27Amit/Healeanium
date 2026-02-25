@Smoke @Customer
Feature: Verify Customer
As a user
I want to verify the Customer
So that the Customer is verified successfully in web agresso

#Test case number: 19, 20, 24 
#Feature: Customer and Sales

@Customer
Scenario: J07_Agresso Verify the Customer in web agresso
	Given User logged into the application
	When User selects customer through lookup
#such as Customer name, VAT, Customer group and in payment status should be Active,Parked and Closed
	Then User should verify customer details

#Test case number: 25 
#Feature: Customer and Sales
@Customer
Scenario: J19_Agresso Verify workflow enquiry of customer in web agresso.
	Given User logged into the application
	When User goto Customer and sales >> Customer information >> Workflow enquiry-Customer.
	Then Verify customer details on workflow page
	And Verify details on map corresponding to any customer
