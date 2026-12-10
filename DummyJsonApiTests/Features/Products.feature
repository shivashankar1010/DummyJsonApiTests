Feature: Products
  As a user of the DummyJSON API
  I want to search, page through and update products
  So that product data can be verified and changed

  Scenario: 3a - Verify the price of iPhone 13 Pro
    When I search for the product "iPhone 13 Pro"
    Then the response status code should be 200
    And exactly 1 product should be returned
    And the product should have id 123, title "iPhone 13 Pro" and price 1099.99

  Scenario: 3b - Retrieve the 15th product using pagination
    When I request 1 product skipping the first 14 products
    Then the response status code should be 200
    And the response should contain only 1 product
    And the product should have id 15, title "Wooden Bathroom Sink With Mirror" and price 799.99

  Scenario: 3c - Update the title of product id 121
    When I update the title of product 121 to "iPhone 5s - Updated Title"
    Then the response status code should be 200
    And the product title in the response should be "iPhone 5s - Updated Title"
    And the product id in the response should still be 121
