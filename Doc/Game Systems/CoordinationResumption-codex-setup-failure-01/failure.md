# Retained audit setup failure

First invocation: `C:\Python314\python.exe -I -S -B Doc/AgentCoordination/codex_research_audit.py`.
The audit incorrectly reused the coordination record reader's 1 MiB limit for a larger numerical research manifest. It stopped before allocating research output or executing any external/native process. The exact failed source is retained beside this note. The correction uses an explicitly bounded metadata reader; the exchange record limit remains unchanged.

```text
Traceback (most recent call last):
  File "Doc/AgentCoordination/codex_research_audit.py", line 86, in <module>
    raise SystemExit(main())
  File "Doc/AgentCoordination/codex_research_audit.py", line 35, in main
    data = exchange.read_json(result_path)
  File "Doc/AgentCoordination/exchange.py", line 193, in read_json
    raise ValueError('record exceeds 1 MiB')
ValueError: record exceeds 1 MiB
```

Paths in the traceback are workspace-relative; exception and frames are preserved. This is an audit setup failure, not a native proof failure.
