Feature: Basic testing

Basic testing of a website

	Scenario: Log in with good user
		Given I log in with "standard_user"
		Then I am on the home page
	
	Scenario: Log in with bad password
		Given I log in with "i_do_not_exist" using password "Not the right password"
		Then I am on the login page
		And I can see the error message "Invalid credentials"
	
		
		