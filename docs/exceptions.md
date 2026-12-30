# Exceptions to the guides

## Single library instead of layer projects

- **Scope:** the `core` repository, solution `Zetatech.Accelerate.sln`.
- **Rule excluded:** the `<Manufacturer>.<Product>.<Layer>` project structure in [csharp.md](../.harness/csharp.md).
- **Reason:** `core` is a single library, not a complete product.
- **Risks and compensating controls:** without project boundaries, the compiler does not prevent dependencies on infrastructure or delivery frameworks. Review every new dependency of the library.
- **Alternatives evaluated:** one project per layer.
- **Decision owner:** pending.
- **Review and expiry dates:** pending.
- **Withdrawal plan:** split the library into layer projects.
