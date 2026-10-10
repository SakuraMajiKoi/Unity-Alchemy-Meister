# Managed64 Ogg initialization/decode/rewind contexts475

`ManagedOggContexts475Compared` passes twice on one freshly built64-bit host and pinned474 x86 codec worker. **16cases/32streams,4448checks,2128publications,336896frames and1198080S16 bytes per run**. Four immutable owned384 encoded fixtures,initial24/53 × decode24/53,then actual managed rewind reconstructing at current decode precision. Existing C# initializer/decode/resource/quantizer sources remain unchanged. New derived transport observer records actual float replies;no producer/state transplantation.

All32 complete float hashes and32 S16 hashes match actual native473 by explicit fixture/initial/decode/conversion-flag1/epoch tuple. EOF fields,extra retained-HasPCM EOF poll with no resource read,coefficient reconstruction,resource closure and logical codec retirement are verified. Integer route0 remains covered by native473;this managed transport quantizer is compared to independently proved route1.

Two context distinctions now have fresh managed proof:

- Initial53→decode24: first float `722FDA9354DD9F1D1F9BB8BECBB914288B54F5C21527C335F68DAC318AC1441F`,S16 `61BA71163E86DD9446A072FD42405A5BE4F5262B4888729D8D156F7E29B263E2`. Rewind24→decode24 changes float to `A3902E56B7DF7AF5C58698760E1E272D4C2262FD0759ED77DCC33A8DA9FF83C6`,S16 to `810516057AC053A46B12548D8ADCF17C1468C19F78B188671B895DA900112945`.
- Initial24→decode53: first float `3539943497115D2AF3E29C1E9CE16CA6611EFEDA9AC91911A7C5697D107B8017`;rewind53→decode53 changes float to `B03EBF01333BA42950C05C78ADA455B46C3E7340551E81E466BCB29582B33C78`. Both produce S16 `F3EB16E5C42BF3EADF9298C3BAB1A05C2F8675B64DF11263A61EC40E4851792C` in these fixtures. Thus previous473 wording about matching53 output refers to final S16,not identical floating coefficient/sample state. Neither cache nor persistence may collapse the contexts from equal final S16 alone.

No475 failure. Context values remain explicit test inputs,not native live startup/prefill/refill/worker observations. No producer persistence,physical audio,Unity,active gameplay16.67ms or production/C3 acceptance. Factory off;shipping/checkpoints/originals unchanged;no missing timestamp synthesized. **C3 OPEN;C4 gated.**

Reproduction: `pwsh -NoProfile -File Tools/Automation/Test-ManagedOggContexts475.ps1 -Output <fresh workspace artifact path>`.

Next: recover actual startup/device/worker precision transitions and bind only documented capabilities;then canonical Sound/VFS producer ownership and complete versioned state before live Unity activation.
