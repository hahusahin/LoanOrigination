# LoanOrigination

[![CI](https://github.com/hahusahin/LoanOrigination/actions/workflows/ci.yml/badge.svg)](https://github.com/hahusahin/LoanOrigination/actions/workflows/ci.yml)

A multi-tenant SME loan origination system: financial institutions manage credit
applications from intake through underwriting to disbursement. A tenant is the
institution using the product — the borrowing companies are its data.

This is a reference project, not a commercial product. Every piece of
infrastructure is set up by hand instead of scaffolded, so that each choice has a
reason that can be defended.

**Stack** — .NET 10 · PostgreSQL · Docker · xUnit v3 with Testcontainers · GitHub Actions

**Status** — Phase 0 complete: solution layout, shared build settings, structured
logging with correlation ids, liveness and readiness endpoints, integration tests
running against a real PostgreSQL container, and CI on every push. The domain
model begins in Phase 1.
