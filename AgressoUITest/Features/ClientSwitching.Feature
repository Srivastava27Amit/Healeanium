Feature: VerificationOfSwitchingBetweenDifferentClients
As a user
I want to verify switching between different clients
So that switching between different clients is verified successfully in web agresso
#Test case number: 3,4,5,6
#Feature: Generic

@SwitchingBetweenDifferentClients
Scenario: J21_Verify switching between different clients in web agresso
Given User logged into the application
When User clicks on client name dropdown from home page
# here we will switch the client from EA to EH and EH to ET
Then User should be able to switch between different clients