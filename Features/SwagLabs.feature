Feature: SwagLabs

Swag Labs basic testing

Scenario: Log in with good user
	Given I log in with "standard_user"
	Then I am on the home page
	And I can see 6 items for sale
