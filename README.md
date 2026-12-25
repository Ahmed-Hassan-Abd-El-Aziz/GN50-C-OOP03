# GN50-C#OOP03

## Source

OOP Assignment 03

## What this assignment covers

EstimatedCost and PrintShipment become virtual and are overridden per shipment type, the weight-update method gains a second overload for extra packing weight, every derived class chains to the base constructor, ExpressShipment seals its PrintShipment override and SameDayShipment is a sealed class. Main binds through a Shipment[] to show dynamic binding.

**The answers are on the `Assignment` branch.** `main` holds the project scaffolding only;
the pull request from `Assignment` into `Dev` is where the review happens.

OOP 03 assignment.

`Program.cs` holds every answer inside a `#region` block with the assignment's own text above it.
`main` carries the project scaffolding, `Dev` is the working base, and the answers are committed on
`Assignment`, one commit per requirement, with a pull request from `Assignment` into `Dev`.

Build and run:

```
dotnet run
```
