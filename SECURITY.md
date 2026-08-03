# Security policy

## Security and trust

The Brink module executes C# and starts the Brink dedicated server with the current user's Windows permissions. WindowsGSH cannot guarantee arbitrary third-party or modified modules. Review source, manifests, dependencies, and download origins before use.

## Download modules safely

Obtain the module from the official repository or another trusted source and install Brink server files through legitimate Steam sources. Review any modified module source or server plugins before use.

## Protect credentials and server data

Protect Steam credentials, RCON/admin passwords, server configs, logs, player data, and backups. Keep administrative ports firewall-restricted and redact all credentials from diagnostics.

## Report a vulnerability

Use the [private repository advisory page](https://github.com/WindowsGSH/WindowsGSH.Brink/security/advisories/new). Do not publish exploits, credentials, private server data, or unredacted diagnostics.

## Include in a report

Include module/WindowsGSH and server versions, package provenance, reproduction steps, impact, and sanitized logs/config shape.

## Supported versions

Security fixes target the latest module release and current WindowsGSH module API unless stated otherwise.

