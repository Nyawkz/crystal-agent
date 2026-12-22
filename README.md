# Crystal Agent

Open-source Windows agent for Crystal Remote.

## First release

Windows 11 is the first supported host. Linux is planned for a later release. macOS is not part of the initial release.

## Responsibilities

- Secure device pairing with Crystal Remote.
- LAN discovery and connection establishment.
- Internet connectivity through WebRTC signalling and TURN fallback.
- Remote screen streaming and input control.
- File browsing and file operations.
- System telemetry and process/service information.
- Power actions: shutdown, restart, sleep and hibernate.
- Explicitly authorized PowerShell and application launch operations.

## Build

The agent is implemented in C#/.NET. The repository will contain the complete source and a GitHub Actions workflow that builds a Windows executable and packages the distributable archive as a workflow artifact/release asset.

The distributable archive must include the executable and all required runtime files. Build output is not committed as source.

## Security requirements

- Pairing requires local confirmation on the Windows host.
- No unauthenticated public listener or exposed Windows port.
- Short-lived session credentials and revocable device keys.
- Least privilege by default.
- Explicit confirmation for destructive file operations and privileged commands.
- Auditable command execution.

## Platform

- Initial target: Windows 11 x64.
- Linux: later.
- macOS: later, subject to signing and distribution requirements.
