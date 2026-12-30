# Architecture

`core` is the foundation of the Zetatech Accelerate engineering platform libraries. It holds the contracts and interfaces on which the other libraries and projects are built.

```mermaid
flowchart TD
    libraries["aspnet, caching, data, logging, messaging, telemetry"] --> core
    projects["Platform projects"] --> core
```

## Dependencies

`core` does not depend on other platform libraries.

## Projects

The solution `Zetatech.Accelerate.sln` contains a single library, `Zetatech.Accelerate`. It is not split into the layer projects of a complete product (see [exceptions](exceptions.md)). Its tests are in `Zetatech.Accelerate.Tests`, built with xUnit.
