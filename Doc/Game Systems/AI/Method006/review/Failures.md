# Corrected M006 audit setup failures

These are transcriptions of the complete stderr text shown in the retained
`functions.exec` outputs for the two failing invocations. No traceback was
reconstructed from a rerun. `review-01` and `review-02` were the requested
unique output directory arguments; the first failed during module pin loading,
before `main` could create its output directory. `review-02` created an empty
directory and failed on fixture assertions before writing a result. No failure
result was produced or overwritten.

## Invocation 1: `review-01`

Command:

```powershell
python -B "Doc/Game Systems/AI/Method006/review/audit_method006_review.py" review-01
```

Emitted traceback:

```text
Traceback (most recent call last):
  File "D:\Downloads\Kamidori Alchemy Meister (Aroduc 1.1 plus tweaks)\Kamidori Alchemy Meister - Copy\Doc\Game Systems\AI\Method006\review\audit_method006_review.py", line 88, in <module>
    actual = sha(FILES[key])
  File "D:\Downloads\Kamidori Alchemy Meister (Aroduc 1.1 plus tweaks)\Kamidori Alchemy Meister - Copy\Doc\Game Systems\AI\Method006\review\audit_method006_review.py", line 84, in sha
    return hashlib.sha256(path.read_bytes()).hexdigest()
                          ~~~~~~~~~~~~~~~^^
  File "C:\Python314\Lib\pathlib\__init__.py", line 777, in read_bytes
    with self.open(mode='rb', buffering=0) as f:
         ~~~~~~~~~^^^^^^^^^^^^^^^^^^^^^^^^
  File "C:\Python314\Lib\pathlib\__init__.py", line 771, in open
    return io.open(self, mode, buffering, encoding, errors, newline)
           ~~~~~~~^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
FileNotFoundError: [Errno 2] No such file or directory: 'D:\\Downloads\\Kamidori Alchemy Meister (Aroduc 1.1 plus tweaks)\\Kamidori Alchemy Meister - Copy\\Doc\\Doc\\Readable_BIN_Files\\ALF_ORIGINAL\\DATA1\\RTN_M006.BIN'
```

Cause: moving the copied audit into `review/` added one path level, but `ROOT`
still selected the previous parent depth. The fix changed only the workspace
root calculation to `parents[5]` before the later audit runs.

## Invocation 2: `review-02`

Command:

```powershell
python -B "Doc/Game Systems/AI/Method006/review/audit_method006_review.py" review-02
```

Emitted traceback:

```text
Traceback (most recent call last):
  File "D:\Downloads\Kamidori Alchemy Meister (Aroduc 1.1 plus tweaks)\Kamidori Alchemy Meister - Copy\Doc\Game Systems\AI\Method006\review\audit_method006_review.py", line 631, in <module>
    main()
    ~~~~^^
  File "D:\Downloads\Kamidori Alchemy Meister (Aroduc 1.1 plus tweaks)\Kamidori Alchemy Meister - Copy\Doc\Game Systems\AI\Method006\review\audit_method006_review.py", line 550, in main
    expected = oracle(case)
  File "D:\Downloads\Kamidori Alchemy Meister (Aroduc 1.1 plus tweaks)\Kamidori Alchemy Meister - Copy\Doc\Game Systems\AI\Method006\review\audit_method006_review.py", line 449, in oracle
    assert rand_index < len(case["random"]), (case["name"], rand_index,
           ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
AssertionError: ('actor participant is included when its category mask bit is clear', 1, 1)
```

Cause: that fixture's actor occupied a positive route-work cell, so the route
scan consumed a second scripted random value. The fixture was amended to
provide the route roll. The corrected audit source then passed unchanged in
`review-03` and `review-04`.
