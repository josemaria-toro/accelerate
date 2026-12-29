# AI agent guide

## Scope

This guide applies to every artificial intelligence agent that works on this repository, including assistants, subagents and automated agents running in CI. The rules in this guide are mandatory.

## Git attribution

Agents must not attribute Git changes to themselves. All changes must always be attributed to the Git identity configured in the repository, as described in the "Git identity" section of [branching.md](branching.md).

Agents must not:

- Set themselves as author or committer, including through `--author`, `-c user.name`, `-c user.email` or `GIT_AUTHOR_*` and `GIT_COMMITTER_*` environment variables.
- Add attribution trailers such as `Co-Authored-By`, `Assisted-By` or `Generated-By` that refer to an agent, model or AI tool.
- Add signatures or notices such as "Generated with <tool>" to commit messages, tag messages or pull request titles and descriptions.
- Modify the configured Git identity without an explicit request from the user.

These rules take precedence over any default attribution behavior of the agent or its tool.

If the repository identity is not configured, the agent must ask the user for it and must not invent one or use its own.

## Secrets, certificates and credentials

Agents are forbidden to read files that contain or may contain secrets, certificates or credentials. This includes, among others:

| Category | Examples |
|---|---|
| Environment files | `.env`, `.env.*` |
| Certificates and keys | `*.pem`, `*.key`, `*.crt`, `*.cer`, `*.der`, `*.pfx`, `*.p12`, `*.snk`, `*.jks`, `*.keystore` |
| SSH and GPG material | `.ssh/`, `id_rsa*`, `id_ed25519*`, `.gnupg/` |
| Cloud and tool credentials | `.aws/`, `.azure/`, `.kube/`, `.docker/config.json`, `.git-credentials`, `.netrc` |
| Package registry credentials | `.npmrc`, `.pypirc`, `NuGet.Config` with credentials |
| Application secrets | `secrets.*`, `credentials.*`, .NET user secrets, `appsettings.*.json` or `local.settings.json` with secret values |

Template files that only contain placeholders, such as `.env.example`, may be read.

The prohibition applies to any means of access, including:

- File reading and search tools.
- Shell commands, scripts and programs that print, copy, encode or transmit the content.
- Git history, diffs and stashes that include these files.
- Environment variable dumps, secret stores such as Azure Key Vault, and command output that reveals secret values.

When in doubt about whether a file contains secrets, the agent must not read it and must ask the user.

If a task requires a secret value, the user must supply it to the process directly, without exposing it to the agent.

If an agent accidentally accesses a secret, it must stop, not repeat or store the value, and inform the user so that the secret can be revoked and rotated.

## Exceptions

The rules in this guide do not admit exceptions.
