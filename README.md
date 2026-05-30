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

**PricingRuleFactory is the single source of truth**


**Fail fast on unknown SKUs**


## What I Would Add Next

I wanted to keep this KATA short and brief. Which meant I had to leave out some features. 

The following points are what I would add (in order) if I were to continue 

- Finish implementing the unit tests for the edge cases. 

- take the time to add better comments and summaries. 

- Add a Reset() method on Checkout so that the same instance of the service can be reused across other transations 





Thank you for your considerationa and time reviewing this Kata.