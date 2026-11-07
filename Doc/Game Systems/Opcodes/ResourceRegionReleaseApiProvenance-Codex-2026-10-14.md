# Public region release contract

Microsoft's [VirtualFree documentation](https://learn.microsoft.com/en-us/windows/win32/api/memoryapi/nf-memoryapi-virtualfree), consulted 2026-10-14, names `8000` as MEM_RELEASE. This flag requires size zero and the base address returned when VirtualAlloc reserved the region. The call releases that entire reservation; a nonzero Boolean indicates success. This public contract identifies the flags and prerequisite, not the native pointer's actual producer, extent or epoch. No API, memory reservation or release was executed. No protection or executable-memory operation was investigated.

The exact fixed native IAT `5740EC` is identified as KERNEL32.VirtualFree in `resource-tail-imports-codex-007e1a24559846eca8d58ab01a9017dd/result.json`. That primary-byte/import audit precedes the separate synthetic caller proof. The native allocation provenance remains unknown; caller-request evidence must not be presented as actual successful release.
