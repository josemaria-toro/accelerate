# Frontend development guide with React

## Scope

React is approved for developing frontend interfaces. All content, including this guide, documentation, source code, identifiers, comments, messages and exceptions, must be written in English without mixing languages.

All applications must be accessible and comply with WCAG 2.0 level AA. The design must be responsive and work across different screen sizes, orientations and input methods.

## Technology selection

| Status | Technology | Use |
|---|---|---|
| Recommended | React | Building interfaces |
| Recommended | TypeScript in strict mode | Static typing of the application |
| Recommended | Vite | Development and build of SPA applications |
| Recommended | React Router | Routing |
| Recommended | TanStack Query | Remote state, caching and synchronization with APIs |
| Recommended | `fetch` | HTTP requests |
| Recommended | React Hook Form and Zod | Form management and validation |
| Recommended | CSS Modules or corporate design system | Encapsulated styles and visual components |
| Recommended | pnpm with versioned lockfile | Reproducible dependency management |
| Recommended | ESLint and Prettier | Linting and formatting |
| Recommended | Vitest and React Testing Library | Unit and component tests |
| Recommended | Playwright | End-to-end tests |
| Recommended | axe-core | Automated accessibility checks |
| Accepted | Zustand | Shared state when React's mechanisms are not sufficient |
| Accepted | Type generation from OpenAPI | Keep client types aligned with API contracts |
| Rejected | Keys, secrets or private credentials in the frontend bundle | The compiled code and configuration are accessible to the user |
| Rejected | Frontend validation as a security control | Validation and authorization must also be applied in the backend |
| Rejected | `localStorage` for long-lived session tokens | Prefer the BFF pattern with protected cookies |
| Rejected | Direct DOM manipulation or untrusted HTML | Use React and sanitize untrusted content when it is unavoidable |

Accepted alternatives require a technical justification and must follow the team's conventions. Do not add a library when the capabilities of the browser or of React cover the use case.

## Architecture

Separate the interface, the application state and the communication with external services. The organization must make it easier to understand the features and test the components.

- Components present content and manage visual interaction.
- Application hooks encapsulate reusable behavior and coordinate interface operations.
- API access modules isolate requests, serialization and error handling.
- TanStack Query manages remote data and its lifecycle; do not duplicate that state in a global store.
- Keep local state in components or hooks when it should not be shared.
- Separate configuration, routes, shared components and business features.
- Do not couple components to internal backend details or implement authorization rules only on the client.

An indicative structure:

```text
src/
    app/
        routes/
        providers/
    features/
        orders/
            components/
            hooks/
            api/
            types/
    shared/
        components/
        hooks/
        lib/
        styles/
    main.tsx
```

Adapt the structure to the size of the application, avoiding empty folders or layers that do not provide real separation.

## Accessibility and responsive design

Every feature, page, component and interaction flow must comply with WCAG 2.0 level AA. Conformance must be verified through automated tests and manual review; an automated check alone does not demonstrate compliance.

WCAG 2.0 AA is the mandatory minimum level of this guide. Reflow and other responsive requirements are kept as additional product requirements, even though some correspond to criteria incorporated in later versions of WCAG. When the project and its environments allow it, adopting WCAG 2.2 AA as a target is recommended.

As a minimum:

- Use semantic HTML and native controls whenever possible.
- Ensure that all actions can be performed with the keyboard, with visible focus and a logical tab order.
- Provide accessible labels and names for controls; associate help text and errors with the corresponding field.
- Maintain contrast of text, controls and indicators in accordance with WCAG 2.0 AA.
- Do not communicate information only through color, shape, sound or position.
- Provide appropriate alternative text for informative images and empty alternatives for decorative images.
- Correctly manage titles, headings, language, page regions and dynamic content changes.
- Avoid keyboard traps; respect zoom and text enlargement.
- Respect the user's preference for reduced motion (`prefers-reduced-motion`).
- Manage focus when opening and closing dialogs and when changing routes or updating dynamic content.
- Check validation messages, dialogs, menus and dynamic components with assistive technologies.

The design must be responsive:

- Design for content first and adapt the layout to different viewport widths.
- Do not depend on rigid dimensions that cause overflow or loss of content.
- Maintain readability, focus and operability on small and large screens and in both orientations.
- Test touch interactions and do not assume that the user has a mouse.
- Define breakpoints according to the content and the design, not according to specific device models.
- Verify zoom, reflow, tables, forms, navigation and dialogs at several sizes.

Every visual or functional change must consider accessibility and responsiveness from design and testing, not as a later task.

Manual review must cover keyboard and screen readers in the browser and assistive technology combinations approved for the product. Maintain a checklist and evidence of the conformance tests.

## Code conventions

- Use TypeScript with `strict` enabled. Avoid `any`; prefer explicit types, `unknown` with validation and narrow types.
- Use `PascalCase` for components and types; `camelCase` for variables, functions and props.
- Custom hooks must start with `use`.
- Use functional components and hooks; do not introduce class patterns except for a justified compatibility need.
- Keep one main component per file and name the file after its component where appropriate.
- Keep components focused and small; extract reusable logic when it adds clarity.
- Do not disable hooks rules or linter rules without a reviewed justification.
- Avoid effects (`useEffect`) for deriving values that can be calculated during rendering. Use them to synchronize with external systems.
- Do not mutate props, state or cache data.
- Define loading, error, empty and success states for asynchronous operations.
- Write identifiers, comments, interface messages and logs in English, except for text localized for end users.
- Maintain automated formatting conventions through ESLint and Prettier.

## Communication with APIs

Use `fetch` behind dedicated client modules or functions. Do not make network requests directly from presentation components.

- Centralize the base URL, common headers, serialization and error handling.
- Configure request timeouts and cancellation where appropriate, using `AbortController`.
- Define a maximum timeout for each request and a uniform format for network, HTTP and validation errors.
- Validate external data at runtime before treating it as internal types. TypeScript types do not by themselves validate the responses received.
- The names of properties exposed through JSON must use `camelCase`. When mapping external responses to internal models, only the properties that explicitly match the contract must be mapped; additional properties must not be included or inferred.
- Use TanStack Query for caching, retries, invalidation and remote data state.
- Retry only transient failures in operations that are safe to retry. Respect `Retry-After` on `429` when it is present and do not automatically retry non-idempotent operations.
- Do not expose internal backend details in errors presented to the user.
- Keep frontend/backend contracts aligned; generating client types from OpenAPI is recommended when the backend publishes that contract.

## Authentication and security

Prefer a Backend for Frontend (BFF) pattern to manage authentication. The BFF performs the exchange with the identity provider and maintains the session through `HttpOnly`, `Secure` and `SameSite` cookies appropriate to the flow and the domain.

- The BFF must manage the creation, renewal, expiration and invalidation of sessions, as well as logout.
- Prefer a same-origin deployment for the application and the BFF. If cross-origin is required, document the allowed origins, the sending of credentials and the CSRF measures.
- Operations authenticated with cookies must validate CSRF protection on the server; do not depend only on `SameSite`.
- Do not store long-lived session tokens in `localStorage` or `sessionStorage`.
- Authorization must be verified in the backend for each operation and resource; hiding controls in the interface is not an authorization measure.
- Use HTTPS in all deployed environments and avoid mixed content.
- Configure a restrictive CSP on the server; avoid `unsafe-inline` and `unsafe-eval`, except under an exception with formal security approval.
- React escapes text by default. Do not use `dangerouslySetInnerHTML` with untrusted content. If rendering HTML is required, sanitize it with an approved solution and limit its origin.
- Validate navigation URLs and avoid redirects to arbitrary destinations.
- Do not include personal data, tokens or sensitive information in URLs, logs, telemetry and error messages.
- Do not rely on CORS as an authentication or authorization mechanism; configure it explicitly on the server.
- Do not include secrets in `VITE_*` variables, public files, published sourcemaps or frontend artifacts.
- Do not store sensitive information or session identifiers in URLs, browser history or persistent client storage.

### Supply chain security

- Keep dependencies up to date and versions locked in the lockfile.
- Use a version of Node.js with active security support and pin the version of pnpm used by the project.
- Install dependencies in CI in reproducible mode (`pnpm install --frozen-lockfile`).
- Run dependency scanning, secret detection, linting, type checking, tests and the production build in CI.
- Review new dependencies, their maintenance and permissions before incorporating them.
- Generate an SBOM for each publishable artifact and keep it with the artifact.
- Publish only artifacts generated by CI from reviewed sources.

## Testing

Unit, component and end-to-end tests must cover the critical flows of the application.

- Use Vitest and React Testing Library to test the observable behavior of components.
- Use Playwright for end-to-end flows, especially authentication, navigation and critical operations.
- Test session creation, expiration and logout, CSRF, protected routes and authorization errors in an isolated environment.
- Verify CSP and other security headers in the deployed environment.
- Test the handling of untrusted content and the absence of exposed secrets in the artifacts.
- Verify loading, error, empty and success states, forms, validation and interface permissions.
- Test keyboard navigation, focus, accessible names and main flows with automated tools and manual review, including screen readers.
- Incorporate checks with axe-core, with the understanding that they do not replace manual audits.
- Test responsiveness at representative sizes and orientations, including zoom and reflow.
- Avoid having tests depend on production services; use isolated environments or appropriate simulated responses.
- Keep tests deterministic and do not check internal implementation details that are not part of the component's contract.

## Build, configuration and deployment

- Keep project configuration and scripts in `package.json` and pin dependencies with the pnpm lockfile.
- Treat every variable incorporated into the bundle as public; sensitive configuration belongs to the server.
- Separate configuration by environment without introducing secrets into the frontend build.
- Generate reproducible artifacts and deploy them behind HTTPS.
- Configure security headers on the server or CDN, including CSP and appropriate content policies.
- Also configure HSTS when all affected domains are ready for HTTPS, `X-Content-Type-Options: nosniff`, a `Referrer-Policy` policy, `Permissions-Policy` and framing restrictions through `frame-ancestors`. Review the impact before enabling HSTS for subdomains or requesting preload.
- Deploy CSP initially in report mode when it is necessary to validate compatibility; move to mandatory enforcement after resolving the violations. Use nonces or hashes when allowed scripts are needed, never relax it in a general way with `unsafe-inline` or `unsafe-eval`.
- Keep sourcemaps private or explicitly control their publication.
- Document how to install, run, test and build the application.
- Apply code splitting and lazy loading of routes or components when they reduce the initial cost without harming accessibility or user experience.
- Measure real performance and define budgets appropriate to the product; avoid loading and rendering regressions.
- Collect only the necessary telemetry, establish retention and access, and obtain consent when required by regulations or the product policy. Do not send personal data or secrets in events.

## Exceptions to the guide

The rules in this guide may be breached only through an explicit, approved exception with a review date. Each exception must document:

- Exact scope: affected project, feature, environment or component.
- Rule being excluded and technical or operational reason.
- Risks and compensating controls.
- Alternatives evaluated.
- Owner of the decision.
- Review date, expiry date and withdrawal or remediation plan.

Record the exception alongside the repository and maintain traceability from the change that introduces it to its approval and expiry.

Controls for authentication, authorization, secrets, CSP and personal data protection, and the established accessibility requirements, cannot be disabled through an ordinary exception. Any exception related to security requires formal approval and immediate review. Accessibility exceptions may only be temporary, and require explicit approval, an impact analysis, an accessible alternative when possible and a remediation plan with a date.
