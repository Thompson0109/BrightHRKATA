# Checkout Kata

A test-driven C# implementation of the supermarket checkout kata.

## Pricing Table

| SKU | Unit Price | Special Price |
|-----|-----------|---------------|
| A   | 50        | 3 for 130     |
| B   | 30        | 2 for 45      |
| C   | 20        | —             |
| D   | 15        | —             |

## Running the Tests

dotnet test

## Key Design Decisions
**Pricing rules are injected via the constructor**

**PricingRuleFactory allows for a single source of truth for sku data**


**Fail gaurds added for unknown SKUs**


## What I Would Add Next

I wanted to keep this KATA short and brief. Which meant I had to leave out some areas. 

The following points are what I would add (in order) if I were to continue. 

- Finish implementing the unit tests for edge cases. 

- Take the time to add better comments and summaries. 

- Add a Reset() method on Checkout so that the same instance of the service can be reused across other transations 


Thank you for taking the time to review this kata. I appreciate your consideration and welcome any feedback.
