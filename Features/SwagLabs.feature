Feature: SwagLabs

Swag Labs basic testing

	Scenario: Log in with good user
		Given I log in with "standard_user"
		Then I am on the home page
	
	
	Scenario: Log in with locked out user
		Given I log in with "locked_out_user"
		Then I am on the login page
		And I can see the error message "Epic sadface: Sorry, this user has been locked out."

	
	Scenario: Log in with bad password
		Given I log in with "standard_user" using password "Not the right password"
		Then I am on the login page
		And I can see the error message "Epic sadface: Username and password do not match any user in this service"
	
		
	# Further tests:
	# Logout
	# Add and remove items from basket
	# Checkout
	# Form validation (e.g. checking out with invalid fields - possibly testable in CI) 
		