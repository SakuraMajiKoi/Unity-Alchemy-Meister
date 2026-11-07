# AIM fixture notation failure retained

The request's `local14` means local integer index0x14 (decimal20); the first audit incorrectly asserted raw14. Actual source tag9/raw20 is preserved numerically in the corrected fresh proof. This was a fixture expectation failure, not source corruption or native behavior failure. Exact failed source retained beside this note.

```text
Traceback (most recent call last):
  File "Doc/Game Systems/Opcodes/audit_aim_queue_site.py", line 26, in <module>
    assert [r['signed_i32'] for r in site['operands']]==[90000,14,14,23,100,512,204,0,512,204,100,500]
AssertionError
```

No output/native game/implementation process or payload decode occurred. A fresh direct byte check established pairs `(0,90000),(0,14),(9,20),(0,23),(0,100),(0,512),(0,204),(0,0),(0,512),(0,204),(0,100),(0,500)` at251@2F4, while all referenced scene/text data remains opaque.
