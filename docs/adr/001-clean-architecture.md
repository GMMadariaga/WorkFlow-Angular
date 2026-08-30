# ADR-001: Use Clean Architecture

**Date:** 2026-08-30  
**Status:** Accepted

## Context

WorkFlow is a full-stack application intended to demonstrate professional software design. The architecture choice needs to:

1. Keep business rules independent from frameworks and databases
2. Make the codebase easy to explain in a technical interview
3. Allow the database or ORM to be swapped without touching business logic
4. Be a realistic approach for a mid-to-large .NET team, not over-engineered

Several options were considered:

| Option | Description |
|---|---|
| Transaction Script | All logic in service classes, direct DB calls |
| Layered (classic) | Presentation → Service → Repository |
| Clean Architecture | Domain-centric, dependency rule enforced |
| Vertical Slices | One folder per feature, no shared layers |

## Decision

Use **Clean Architecture** with 4 projects: Domain, Application, Infrastructure, Api.

The dependency rule is enforced at the project reference level:
- Domain has **no** project references to other layers
- Application references Domain only
- Infrastructure references Application + Domain
- Api references Application + Infrastructure

This is not implemented as a strict Hexagonal/Ports-and-Adapters architecture — the goal was a practical, maintainable structure, not architectural purity.

## Consequences

**Positive:**
- Repository interfaces in Domain mean Infrastructure can be swapped (e.g. Dapper, a different DB) without touching Application or Domain
- Business rules in entity methods (e.g. `WorkItem.MoveTo()`) are easy to unit test without a DB
- MediatR pipeline behaviors (logging, validation) apply cross-cutting concerns without modifying handlers
- The structure is recognizable to most senior .NET developers

**Negative:**
- More boilerplate than a simple service layer — each use case has a Command/Query, Handler, and Validator
- For a small CRUD app, this is over-engineered — justified here because the project demonstrates architecture knowledge, not just functionality

## Alternatives rejected

**Vertical Slices** was considered but rejected because:
- It makes sharing domain entities and validation logic harder
- The project is small enough that cross-feature coupling between layers is manageable
- Clean Architecture is more commonly used in enterprise .NET shops and easier to discuss in interviews
