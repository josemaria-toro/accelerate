# OpenSpec guide

## Scope

OpenSpec will be used for all functional specifications of products, solutions and projects. Functional specifications must describe observable behavior, requirements, constraints, contracts, interfaces and acceptance criteria.

OpenSpec will be the mechanism for planning and tracing functional changes. Parallel functional specifications must not be maintained in ad hoc documents.

## Language

All designs, proposals, specifications, acceptance criteria and tasks created by OpenSpec must be written in English.

The project configuration must include an explicit instruction to use English in all OpenSpec artifacts.

## Installation and verification

Before initializing OpenSpec, check whether the CLI is installed:

```bash
openspec --version
```

If the command fails because OpenSpec is not installed, install it with the official installation method for the operating system:

```bash
curl -fsSL https://openspec.dev/cli/install.sh | sh
```

Then check that the CLI is available:

```bash
openspec --version
```

Do not continue until the command returns a valid version. If the installer modifies `PATH`, apply the instruction it prints before checking again.

When the repository has an OpenSpec version pinned by its installation process, use that version. Do not update OpenSpec during a specification in progress unless the user approves it.

## Physical initialization in the repository

OpenSpec is configured only for Claude Code. Its skills must be physically located in `.claude/skills/` so that they can be versioned with the product.

From the repository root:

```bash
openspec init --scope project --tools claude --language English
```

The `--language` option is only accepted when `openspec/config.yaml` does not exist; if the file already exists, `openspec init` fails without installing the skills. In that case, check that the `context` field includes the instruction to write all artifacts in English, add it if it is missing and run the command without `--language`:

```bash
openspec init --scope project --tools claude
```

Do not use the global scope for this repository. Do not configure other tools in OpenSpec without the user's approval.

### Physical copies of the skills

Even when only Claude Code is configured, OpenSpec generates the skills in `.agents/skills/` and creates symbolic links to them in `.claude/skills/`. The skills must not be symbolic links and `.agents/` must not be kept.

After each `openspec init` or `openspec update`, replace the links with copies and remove the files generated in `.agents/`:

```bash
find .claude/skills -maxdepth 1 -type l -exec sh -c '
  for link do
    cp -rL "$link" "$link.tmp" && rm "$link" && mv "$link.tmp" "$link"
  done
' sh {} +

if [ -z "$(find .claude/skills -type l)" ]; then
  rm -rf .agents/skills/openspec .agents/skills/openspec-* .agents/skills/.openspec-target
  rmdir .agents/skills .agents 2>/dev/null || true
fi
```

The command keeps any skill in `.agents/skills/` that does not belong to OpenSpec.

Check that no symbolic links remain. The command must not print any results:

```bash
find .claude/skills -type l
```

Because `.agents/` is not kept, `openspec update` will always report pending changes and generate the skills again. This is the expected behavior. Do not edit the copies manually, because they are overwritten when updating.

### Project already initialized

If the project is already initialized:

1. Review the existing content of `openspec/`.
2. Do not overwrite specifications, active changes or custom configuration.
3. Run `openspec update` only to update the skills installed in the project.
4. Apply the procedure for physical copies of the skills.
5. Confirm that the skills are still accessible from Claude Code.

## Contextual configuration

OpenSpec must be configured taking into account the specific context of the project, solution or product. Before editing `openspec/config.yaml`, inspect:

- Purpose of the product and target users.
- Products, solutions or services that make up the repository.
- Architecture and boundaries between components.
- Languages, frameworks, persistence, messaging and external services.
- Public contracts, APIs, events and data formats.
- Security, privacy, accessibility and performance requirements.
- Testing, deployment, configuration and operation processes.
- Existing documentation and versioning conventions.

Keep the context in `openspec/config.yaml` concise and durable. Do not copy into it information that the agent can obtain by reading the code.

Example structure:

```yaml
schema: spec-driven
context: |
  Product: <purpose and users>
  Solution: <components and boundaries>
  Architecture: <architecture and dependency rules>
  Technologies: <languages, frameworks, persistence, messaging>
  Constraints: <security, accessibility, performance, operations>
  Write every OpenSpec artifact in English.
rules:
  proposal:
    - Define the functional scope and acceptance criteria.
  specs:
    - Specify observable behavior and error cases.
  design:
    - Explain architecture, data, interfaces, security and testing.
  tasks:
    - Keep tasks independently verifiable and ordered.
```

The `rules` fields must be adapted to the product. Do not use generic rules that contradict the applicable guides in the repository.

When the repository contains `openspec/project.md`, review its content and migrate only the useful, durable facts to `openspec/config.yaml`. Do not delete `project.md` until the migration has been reviewed.

## Change names

When a specification comes from a GitHub issue, the OpenSpec change name is derived from the issue title:

1. Remove the type prefix, such as `[Feature]: `.
2. Convert the rest to `kebab-case`, using only lowercase English letters, digits and hyphens.

For example, `[Feature]: Export reports` produces the change `export-reports`.

## Single active specification rule

Another specification cannot be started while one is in progress.

Before creating a new specification:

1. Run `openspec list`.
2. Run `openspec status --all`.
3. Review `openspec/changes/` to detect active changes.
4. If there is an active specification, stop the process and report its name and current phase.
5. Only start a new specification when none is active.

A specification is considered active from the start of the Exploration phase until the Validation phase is finished and the product version is updated.

Do not create, rename or archive concurrent changes to circumvent this rule.

## Version check before each specification

Before starting a new specification, check that the latest version of OpenSpec is being used.

Run:

```bash
openspec version --check
```

Interpret the result:

- `current`: the installed version is the latest available; continue.
- `available`: an update exists; install the version indicated by the safe command that OpenSpec prints and run `openspec version --check` again.
- `offline`: the latest version could not be checked; stop the start of the specification and report the connection failure.
- `disabled`: the check is disabled; enable it and run the check again before continuing.

Do not start the specification until the check returns `current`.

After updating the CLI, update the skills installed in the repository:

```bash
openspec update
```

Then apply the procedure for physical copies of the skills.

Check that updating the skills does not modify specifications, active changes or custom configuration. If an unexpected modification is detected, stop the process and review the diff before continuing.

## Mandatory phases

Every functional specification will follow exactly these phases:

1. Exploration.
2. Design.
3. Implementation.
4. Validation.

The current phase must be recorded in the OpenSpec change, for example in `openspec/changes/<change>/phase.md`. The file must state the phase, the date, the status and the user's latest decision.

### Exploration

Objective: discuss the product and define the requirements of the specification.

The agent must:

- Understand the problem, the expected outcome and the product context.
- Identify users, actors, constraints and dependencies.
- Distinguish functional requirements from technical requirements.
- Define normal, boundary and error scenarios.
- Identify pending decisions and necessary questions.
- Create or update the proposal and the functional specifications in English.
- Define verifiable acceptance criteria.
- Record assumptions, risks and pending decisions.

Do not implement code during this phase.

### Design

Objective: produce the design of the specification.

The agent must:

- Design the necessary architecture, components, data, interfaces and contracts.
- Identify dependencies, boundaries, security, errors, observability and operation.
- Define tests, migrations and compatibility.
- Create the design artifact and the implementation tasks.
- Check that the design satisfies the acceptance criteria.
- Resolve or record any pending decision before implementing.

Do not modify product code during this phase.

### Implementation

Objective: implement the specification.

The agent must:

- Apply the tasks in the order defined by OpenSpec.
- Keep the design and the specifications aligned with the code.
- Implement only the approved scope.
- Run unit, integration and contract tests and other applicable checks.
- Update documentation related to the implemented behavior.
- Record deviations and request confirmation before modifying approved requirements.

Do not move to Validation while there are pending tasks or failed checks.

### Validation

Objective: validate that the implementation meets the defined acceptance criteria.

The agent must:

- Review the proposal, the specifications, the design and the tasks.
- Run the applicable functional, integration, regression and acceptance tests.
- Check normal, boundary, error and compatibility scenarios.
- Verify security, accessibility, configuration and operation where relevant.
- Record evidence for each acceptance criterion.
- Correct discrepancies before declaring the phase finished.

Once Validation is finished:

1. Confirm that all acceptance criteria are met.
2. Update the product version according to SemVer.
3. Keep the version consistent across artifacts, configuration, documentation and releases.
4. Archive or synchronize the OpenSpec change according to the repository's workflow.

Do not update the version before Validation is finished.

## Confirmation to change phase

The transition between phases requires explicit confirmation from the user.

Before changing phase, the agent must:

1. Summarize the result of the current phase.
2. State which artifacts have been created or updated.
3. List pending items, risks or open decisions.
4. Propose the next phase.
5. Request explicit confirmation from the user.

Do not change phase by inference, silence, implicit approval or because the previous phase appears complete.

The only valid response for moving forward is an explicit confirmation from the user. If the user rejects, requests changes or does not respond, remain in the current phase.

The confirmation must be recorded in `phase.md` with the decision and the date.

## Using OpenSpec

For a functional specification:

1. Run `openspec version --check` and continue only if it returns `current`.
2. Check that no other specification is active.
3. Initialize or update OpenSpec according to this guide.
4. Create the change with the OpenSpec workflow.
5. Work through the Exploration phase.
6. Request confirmation before moving to Design.
7. Complete the design and the tasks.
8. Request confirmation before moving to Implementation.
9. Implement and verify the tasks.
10. Request confirmation before moving to Validation.
11. Validate the acceptance criteria.
12. Request confirmation to close Validation and update the version.

During the work, use the OpenSpec commands to query the status, validate artifacts and show instructions:

```bash
openspec list
openspec status --all
openspec validate <change>
openspec show <change>
```

Do not declare a phase finished if its artifacts do not pass OpenSpec's structural validation.

## Quality review

Before finalizing a specification, check that:

- All functional requirements have acceptance criteria.
- Normal, boundary and error scenarios are defined.
- The artifacts are in English.
- The design is aligned with the project's architecture and constraints.
- The tasks are verifiable and follow a logical order.
- The implementation matches the approved scope.
- The validation has sufficient evidence.
- The version was updated only after Validation.
- No other specification was started during the work.
- The latest version of OpenSpec was confirmed to be in use before the specification was started.
