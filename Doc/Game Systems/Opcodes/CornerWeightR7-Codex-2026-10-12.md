# CPU blur corner helper: R7 finite weight advance

Additive to [R6 kernel](BlurKernelR6-Codex-2026-10-12.md). [R7 numeric export](../ToolingIsolation/Attempts/36674c5908614b4f80c324d5847f0d5d/result.json), SHA8849e321b25836037b383aa12d6f41028a14db91afae96008ce1a48138ebcf2e, recovers37reachable47BB20..47BB7C rows with no unresolved edges under budget. [10116 fresh instruction-byte comparisons](numeric-identity-codex-da23792bfdbc4b458032356653fd3f48/result.json) PASS. Fresh raw double574620 bytes000000000000E03F is0.5. Independent read-only native review derived x87 stack-pop arithmetic from encodings and separately read this pinned constant; no native process ran.

Use unambiguous call-slot names A=[EBP+8],B=[EBP+C],C=[EBP+10],D=[EBP+14],x=double[EBP+18],y=double[EBP+20], hexadecimal offsets. Native x87 order forms:

`((A*(1-x)+C*x)*(1-y))+((B*(1-x)+D*x)*y)`

It adds0.5, calls557C30, then clamps EAX by **signed** comparisons:>=255 returns255,<=0 returns0, otherwise returnsEAX. RET20hex removes the fourDWORD/twoDOUBLE arguments. This establishes helper-output nonnegativity under ordinary returning conversion/control flow; R6's emitter only tests nonzero, but negative interpolated values do not emerge unchanged from this helper. There is no additional256weight scale in these37rows.

The formula's A/B/C/D are helper call slots, not inferred X/Y labels. R6's caller corner order was W00,W01(y+1),W10(x+1),W11; if that call-site map is used, horizontal interpolation uses A/C and B/D, not A/B. Preserve integer-coordinate557C30 conversion/residual order and native x87 precision rather than substitute floor or unconditional floating bilinear semantics.

[9216 prepared exact-dyadic cases](corner-weight-codex-6bd1d2e13add4f8fa4ebe1ae39711159/result.json) project every native x87 stack operation and signed clamp against independently expanded bilinear equations. Four corner values drawn from-2,0,3,300; each fraction from-.5,0,.25,.5,1,1.5. All intermediates measured<=13significant bits, safely representable at24/53/64precision. The557C30 call is an explicit finite truncating adapter within safe integer range; it is not an actualCPU/controlword/gate test. Tests include negative/extrapolated/zero/saturated results and rounding thresholds. No original FP/GPU/kernel/pixels executed; previous fixture/oracle failures remain preserved elsewhere.

The full rotated kernel still needs559650/559520 identities and actual FP policy, coordinate/residual composition, allocation/index/error/lifetime and caller packed-pixel averaging. Native shader tap weights remain a separate program; this finite helper projection cannot close shader/fallback physical equality,endpointcopy,format,HRESULT,blend,viewport,clock/persistence/nativevisual or production acceptance.
