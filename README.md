# GN50-C#Advanced02

**The answers are on the `Assignment` branch.** `main` holds the project scaffolding only;
the pull request from `Assignment` into `Dev` is where the review happens.

Advanced C# Session 02 assignment: delegates and lambda expressions
("Online Store Order Processing", ShopMaster).

`Program.cs` holds every answer inside a `#region` block with the task's own text above it.
`main` carries the project scaffolding, `Dev` is the working base, and the answers are committed on
`Assignment`, one commit per question, with a pull request from `Assignment` into `Dev`.

| Region | Sheet task | Delegate | What it does |
| --- | --- | --- | --- |
| Question 1 | Task 01 — Smart Product Search | `Func<Product, bool>` | One `SearchProducts` method, four different searches passed as lambdas |
| Question 2 | Task 03.1 — Print Reports | `Action<Product>` | One `PrintReport` engine, short and detailed formats |
| Question 3 | Task 03.2 — Transform Products | `Func<Product, TResult>` | One `TransformProducts` method, summary list and price labels |
| Question 4 | Task 03.3 — Filter Products | `Predicate<Product>` | One `FilterProducts` method, low-stock alert |

The sheet numbers its tasks Task 01 and Task 03 (with 3.1, 3.2, 3.3). There is no Task 02 anywhere in
the PDF, so this repository has four answers, not five.

The starter code (`Product` class and the ten-product catalog) is copied exactly as the sheet gives it.

Build and run:

```
dotnet run
```
