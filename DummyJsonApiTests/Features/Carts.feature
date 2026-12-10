Feature: Carts
  As a user of the DummyJSON API
  I want to add products to a cart and delete a cart
  So that cart totals and cart removal can be verified

  # "discounted percentage total" here means the SUM of each product's
  # discountPercentage in the cart response. It is NOT discountedTotal,
  # which is a price (total after discounts). The test first reads each
  # product's discountPercentage from GET /products/{id}, sums them,
  # then checks that sum against the cart response, so the expected
  # value is worked out from the live data, not hard-coded.

  Scenario: 4a - Add 5 products to a cart and validate the total discounted percentage
    Given I know the discount percentage of products 1, 2, 3, 4 and 5
    When I add products 1, 2, 3, 4 and 5 to a cart for user 1
    Then the response status code should be 201
    And the cart should contain 5 products
    And the total discounted percentage should equal the sum of the 5 products' discount percentages

  Scenario: 4b - Delete a cart
    When I delete cart 1
    Then the response status code should be 200
    And the deleted cart response should have id 1 and isDeleted true
