# Public CP932 mapping provenance for synthetic normalization output

Unicode publishes Microsoft's [CP932-to-Unicode table](https://www.unicode.org/Public/MAPPINGS/VENDORS/MICSFT/WINDOWS/CP932.TXT). Consulted 2026-10-14. Its header identifies table version 2.01, dated 1998-04-15; the dataset is not copied into this workspace. No redistribution license is asserted here. This note records numeric mapping facts and source provenance, not game text or native instruction output.

| CP932 code | Unicode interpretation |
|---|---|
|824F..8258|FF10..FF19, fullwidth digits|
|8260..8279|FF21..FF3A, fullwidth uppercase Latin|
|8281..829A|FF41..FF5A, fullwidth lowercase Latin|
|817B|FF0B, fullwidth plus|
|817C|FF0D, fullwidth hyphen-minus|
|8148|FF1F, fullwidth question mark|

These public facts identify the output of separately executed synthetic byte models. They do not prove the native conversion algorithm; its primary identity, branch/byte semantics and independent oracle tests must be established separately. No actual scene payload is decoded or viewed. A generic Unicode widening function is not assumed to implement the game's punctuation rule.
