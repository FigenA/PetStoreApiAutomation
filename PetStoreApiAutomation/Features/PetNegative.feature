@pet @negative
Feature: Negative Pet API Scenarios
  Validate error responses for invalid inputs, missing fields and incorrect IDs.

  Scenario: Fail to get pet with non-existing id
    Given I have the pet id 999999
    When I call the pet service with Id
    Then The response code should be 404
    And The error message should contain "Pet not found"

  Scenario: Fail to delete pet with non-existing id
    Given I have the pet id 999999
    When I send DELETE request
    Then The response code should be 404

  Scenario: Fail to pet with invalid status value
    Given I have the query parameter status with value "pendingxxx"
    When I call the pet service with status
    Then The response list should not contain anything

  Scenario: Fail to pet with invalid tag value
    Given I have the pet tag "xxxxxx"
    When I call the pet service with my tag
    Then The response list should not contain anything

  Scenario: Fail to update pet with form using non-existing id
    Given I have the pet id 999999
    And I prepare form parameters:
      | key    | value    |
      | name   | naki-new |
      | status | pending  |
    When I update pet using form
    Then The response code should be 404
    And The error message should contain "not found"
