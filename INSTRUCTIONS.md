# Solution Design and Walkthrough

This document explains the refactoring of the rebate calculation to improve SOLID compliance, testability, and readability, and to make adding new incentive types straightforward.

Design choices

- Single Responsibility: Each incentive calculation is implemented in its own calculator class, isolating rules and validation per incentive.
- Open/Closed: New incentive types are added by creating a new calculator class without modifying existing ones.
- Liskov Substitution: All calculators implement a shared contract and can be swapped without breaking behavior.
- Interface Segregation: Data access concerns are abstracted behind small interfaces: `IRebateDataStore` and `IProductDataStore`.
- Dependency Inversion: `RebateService` depends on abstractions (`IRebateDataStore`, `IProductDataStore`, `IIncentiveCalculatorFactory`) rather than concrete types.

Key components

- `IIncentiveCalculator` (Strategy): Contract for validating inputs and computing the rebate for a given incentive type via `TryCalculate(...)`.
- Calculators (Concrete Strategies):
  - `FixedCashAmountCalculator`
  - `FixedRateRebateCalculator`
  - `AmountPerUomCalculator`
- `IIncentiveCalculatorFactory` (Factory): Resolves the correct calculator for an `IncentiveType`.
- `RebateService`: Orchestrates data retrieval, selects the correct calculator, performs calculation, and stores results.
- Data store abstractions:
  - `IRebateDataStore`
  - `IProductDataStore`
  - Concrete classes `RebateDataStore` and `ProductDataStore` implement these interfaces.

How it works (end-to-end)

1) A `CalculateRebateRequest` is passed to `RebateService.Calculate`.
2) The service loads the `Rebate` and `Product` via the injected data stores.
3) The `IIncentiveCalculatorFactory` supplies a calculator matching `rebate.Incentive`.
4) The calculator validates input consistency (supported incentives, required fields, positive values) and computes the `amount` if valid.
5) On success, `RebateService` stores the calculation via `IRebateDataStore.StoreCalculationResult` and returns `CalculateRebateResult { Success = true, Amount = <computed> }`. Otherwise, `Success = false` and `Amount = 0`.

Adding a new incentive type

- Add a new value to `IncentiveType` and `SupportedIncentiveType` if needed.
- Create a new class implementing `IIncentiveCalculator` and its validation/calculation rules.
- Register the new calculator with the factory (directly or via DI).
- No changes to existing calculators or `RebateService` are required.

Testing approach

- Unit tests use xUnit and Moq.
- `RebateService` is tested with mocked `IRebateDataStore` and `IProductDataStore`.
- Success and failure paths are covered for each incentive type, asserting:
  - Result correctness (`Success`, `Amount`).
  - Store is called only on success (`StoreCalculationResult`).
- Calculators can be tested in isolation if desired.

Running the console application

- A simple console runner wires up:
  - Concrete data stores.
  - All calculators.
  - The calculator factory.
  - The `RebateService`.
- Inputs are accepted from command line or prompted.
- Output shows `Success` and `Amount`.

Rationale summary

- Strategy + Factory cleanly removes switch statements and centralizes per-incentive rules.
- Data store interfaces make the domain logic fully testable without real persistence.
- The service remains small, readable, and stable as more incentives are introduced.