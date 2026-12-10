Feature: Users
  As a user of the DummyJSON API
  I want to filter users and add a new user
  So that user data can be searched and created

  Scenario: 2a - Verify how many users have red hair
    When I request users with hair colour "Red"
    Then the response status code should be 200
    And the total number of users with red hair should be greater than 0
    And every returned user should have hair colour "Red"

  Scenario: 2b - Add a new user
    When I add a new user with the following details:
      | Field     | Value   |
      | firstName | Shiva   |
      | lastName  | Shankar |
      | age       | 30      |
      | gender    | male    |
    And the new user has hair colour "Black" and hair type "Straight"
    And the new user lives at "221B Baker Street", "London", "London", "NW1 6XE", "United Kingdom"
    Then the response status code should be 201
    And the created user should echo back first name "Shiva", last name "Shankar" and age 30
    And the created user should echo back hair colour "Black" and hair type "Straight"
    And the created user should echo back the full address
