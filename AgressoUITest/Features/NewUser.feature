@Smoke
Feature: Add New User
As a user
I want to add the new user
so that User should be added successfully

#Test case covered: 22
#Feature: Form

Background:
	Given User logged into the application

@Forms @NewUser
Scenario: J12_Verify New user form in web agresso.
	When I add new user
	Then User should add successfully
	When I complete the workflow of new user
	Then New user workflow should be completed
