# Clock API documentation and unresolved engine ownership

Existing [atomic-update evidence](AtomicUpdateAndQueueRelease.md) identifies timeGetTime at the first begin and clock fields55DF0/55DF4. Reuse only that recorded handler/domain; its historical reproduction command is not a current tool grant. It does not identify managerB56C's complete producer, nor equate every movie/graphics/script clock.

Primary Microsoft Learn provenance, observed2026-10-12, unversioned pages:

- [timeGetTime](https://learn.microsoft.com/en-us/windows/win32/api/timeapi/nf-timeapi-timegettime), updated2021-06-29, describes a DWORD millisecond count since Windows startup, with machine-dependent default precision that can be5ms or more. It is not a promise of one fresh tick per frame.
- [timeBeginPeriod](https://learn.microsoft.com/en-us/windows/win32/api/timeapi/nf-timeapi-timebeginperiod), updated2024-02-22, describes matched begin/end requests. Before Windows10 2004 resolution requests affected the global setting; later behavior is process-sensitive. Windows11 can reduce the guarantee for invisible/occluded window-owning processes. No API is invoked here and no current machine resolution is measured or altered.

Microsoft documentation CC-BY-4.0 provenance is retained in the API reference note. No source/page body is copied into shipping code. These are API documentary contracts, not a pinned original-OS observation or proof of native timer configuration.

Compatibility implication: capture actual clock publications and owner/thread/profile instead of substituting frame ordinal, requested resolution or a current high-resolution host counter for absent native observations. The previously verified consumers can accept supplied clocks in prepared models; that does not prove their live producer. A bounded future producer investigation must identify assignments, source API, offsets, sample order, atomic nesting and renderer/movie interlocks before canonical timing/save/replay acceptance.

No original/native API/Ghidra/Unity/Claude process, timer resolution change, test or acceptance result was produced by this documentary note. It is an independent ordinary timing dependency; the recent platform restrictions remain preserved and parked.
