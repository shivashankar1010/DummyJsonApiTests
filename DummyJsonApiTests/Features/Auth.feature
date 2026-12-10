Feature: Auth
  As a user of the DummyJSON API
  I want to log in and prove who I am
  So that protected endpoints accept my access token

  # DummyJSON demo account (public, from https://dummyjson.com/docs/auth):
  # username "emilys", password "emilyspass" -> user id 1, Emily Johnson.

  Scenario: 1a - Authenticate the user and store the access token
    When I log in with username "emilys" and password "emilyspass"
    Then the response status code should be 200
    And the response should contain a non-empty access token

  Scenario: 1b - Validate the id, first name and last name of the current authenticated user
    Given I am logged in as "emilys" with password "emilyspass"
    When I request the current authenticated user
    Then the response status code should be 200
    And the current user should have id 1, first name "Emily" and last name "Johnson"
