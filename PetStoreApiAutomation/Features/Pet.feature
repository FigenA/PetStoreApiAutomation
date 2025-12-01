@pet @positives
Feature: Pet CRUD Operations
	The Pet API allows creating, retrieving, updating, searching and deleting pets.
	This feature validates core functionality of the Petstore Pet endpoints.

	Background:
		Given I have a pet:
			| id    | name | status    | categoryId | categoryName | photoUrls | tags                |
			| 10099 | naki | available | 10         | cat-1        | url1,url2 | 110:tag-1,120:tag-2 |

	Scenario: The initial pet should exist
		Then The response should contain my pet

	Scenario: Get pet by Id successfully
		When I call the pet service with Id
		Then The response should contain my pet

	Scenario: Update pet name successfully
		When I update the pet with:
			| id    | name  | status  |
			| 10099 | rocky | pending |
		Then The response should contain my pet

	Scenario: Find pets by status
		Given I have the query parameter status with value "pending"
		When I call the pet service with status
		Then The response list should contain at least 1 pet

	Scenario: Find pets by tags
		When I call the pet service with my tag
		Then The response list should contain at least 1 pet

	Scenario: Delete pet successfully
		When I send DELETE request
		Then The response code should be 200

	Scenario: Upload an image for pet successfully
		Given I prepare upload metadata "my test image"
		And I prepare an image file "image-pet.jpeg"
		When I upload the image
		Then The response code should be 200

	Scenario: Update pet with form data successfully
		Given I prepare form parameters:
			| key    | value    |
			| name   | naki-new |
			| status | pending  |
		When I update pet using form
		Then The response code should be 200
		

