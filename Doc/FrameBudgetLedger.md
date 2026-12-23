# Frame budget ledger

Generated from [FrameBudgetLedger.json](FrameBudgetLedger.json) by `Tools/Automation/Frame-Budget-Ledger.py render`; edit the JSON, not this file.

User decision 2026-10-14: active gameplay frames must stay below 33 ms (hard gate). Every active frame above the 16.67 ms (60 FPS) target is recorded here with where it happens, measurements, evidence, likely cause and likely solution. Edit this file, then run Tools/Automation/Frame-Budget-Ledger.py render; check maps a driver report's slowFrames to entries.

Target 16.67 ms; hard gate below 33.0 ms.

| ID | Status | Where | Worst ms | Samples |
|---|---|---|---|---|
| FB-001 | open | TITLE entry pass: first SE and BGM loads | 30.05 | 27 |
| FB-002 | open | LOGO modal movie single-pass spike | 27.36 | 19 |
| FB-003 | historical | Legacy route final FIELD return and tutorial redraw (historical) | 27.15 | 7 |
| FB-004 | open | Scenario-load boundary (SYSTEM4 0x13E0 preparation inside the pass) | 3149.44 | 70 |
| FB-005 | resolved | Scenario/FIELD frame composition (record matrix updates) | 44.50 | 2 |
| FB-006 | open | ENTERMAP map-entry pass | 30.74 | 13 |
| FB-007 | open | Scenario frames: audio refill or just-written texture uploads | 17.70 | 2 |
| FB-008 | resolved | BTL entry: battle movie preparation inside the entering pass (loading boundary) | 15295.30 | 2 |
| FB-009 | open | FIELD passes that present several frames (move/scroll and enemy-phase loops) | 54.99 | 201 |
| FB-010 | open | Scenario text-reveal frames (0x6E timed text) with large sprites | 52.43 | 49 |
| FB-011 | open | MES.BIN message box opening frame | 18.86 | 8 |
| FB-012 | open | Battle exchange start: no presented frame while two movie Runs are acknowledged | 186.00 | 2 |
| FB-013 | open | TITLE release pass with a sound-effect start | 23.27 | 1 |
| FB-014 | open | GAMESTART Start release pass with a sound-effect start | 19.84 | 1 |
| FB-015 | open | BTL intro active frame with sound-load stall | 86.61 | 2 |
| FB-016 | open | Active route 1.37second wall stall with global codec activity | 1372.59 | 1 |
| FB-017 | open | Opening wait publication above target | 28.53 | 5 |
| FB-018 | open | Shared bootstrap first complete Unity publication | 98.67 | 3 |
| FB-019 | open | Shared bootstrap SC0000 recurring BGM start intervals143–146ms | 146.12 | 3 |
| FB-020 | open | Shared bootstrap GAMESTART cross-fade interval above target | 18.16 | 1 |
| FB-021 | open | Guarded FirstBattle actual Unity view publication updates | 84.87 | 3 |
| FB-022 | open | Actual player frontend first complete canonical native LOGO publication | 90.92 | 1 |
| FB-023 | open | Actual FirstBattle-profile frontend first LOGO complete publication | 99.96 | 2 |
| FB-024 | open | Actual selected frontend safeTITLE route attempts | 92.16 | 30 |
| FB-025 | open | Actual composed firstbattle frontend588 | 16552.97 | 741 |
| FB-026 | open | Focused native LOGO observer failure590 raw body | 90.91 | 6 |
| FB-027 | open | Recurring dynamic scenario boundary VM stall at11543@107724 | 1647.63 | 4 |
| FB-028 | open | Battle-entry VM stall terminating at BTL graphics-wait boundary | 16552.97 | 2 |
| FB-029 | open | .NET native bootstrap first LOGO step and presentation component | 65.84 | 2 |
| FB-030 | open | Canonical first FIELD to Party entry623 frontier | 412.83 | 76 |
| FB-031 | open | Canonical first FIELD to Party entry623 frontier | 276.09 | 46 |
| FB-032 | open | Canonical first FIELD to Party entry623 frontier | 276.86 | 42 |
| FB-033 | open | Canonical first FIELD to Party entry623 frontier | 423.13 | 73 |
| FB-034 | open | Canonical Party actual-draw observation627 | 268.71 | 80 |
| FB-035 | open | Canonical Party actual-draw publication628 | 270.12 | 46 |
| FB-036 | open | Generated debug field map and battle presentation, managed per-record draw (669K-N) | 30242.20 | 10 |
| FB-037 | open | Battle entry blocked on all map units' movie families (669K) | 30242.20 | 11 |
| FB-038 | open | Party/select menus and FIELD idle VM passes (669K) | 404.61 | 8 |
| FB-038 | open | Workshop673 Field Mode victory to town development fixture | 472.69 | 2 |
| FB-039 | open | Workshop Mode674 event exit and authored Home route | 1820.32 | 7 |
| FB-040 | open | Workshop Mode675 named reconstruction recipe | 2166.11 | 4 |
| FB-041 | open | Workshop Mode676 Sale/Synthesis entry and cancel | 1666.79 | 8 |
| FB-042 | open | Workshop Mode677 synthesis notification and follow-up | 2054.67 | 5 |
| FB-043 | open | Workshop Mode678 native Skip input and follow-up | 1730.55 | 2 |
| FB-044 | open | Visual Novel Mode679 controls and Workshop follow-up | 2153.75 | 13 |
| FB-045 | open | Visual Novel Mode680 controls and Workshop follow-up | 2329.14 | 3 |
| FB-046 | open | Map Mode681 authored entry/return | 858.62 | 7 |
| FB-047 | open | Map Mode Church event and Shop menu682 | 553.74 | 7 |
| FB-048 | open | Repeat Church and Arena683 | 557.14 | 10 |
| FB-049 | open | Arena684 roster and transition investigation | 635.85 | 11 |
| FB-050 | open | Arena685 Mission/StageClear stale transition investigation | 561.65 | 3 |
| FB-051 | open | Arena686 Mission/StageClear stale transition investigation | 571.24 | 2 |
| FB-052 | open | Arena687 Recording-time obsolete-build runs and launcher correction | 552.77 | 2 |
| FB-053 | open | MajorModes688 Canonical Title / Extra Stories and confirmed686C user run | 525.46 | 5 |
| FB-054 | open | Room689 Canonical Room / Music and confirmed688C user run | 1201.42 | 9 |
| FB-055 | open | Room690 Canonical direct glyph selection index / Room loading | 205.02 | 10 |
| FB-056 | open | Room691 Canonical guarded Appendix entry/cancel / Room regression | 219.35 | 7 |
| FB-057 | open | Room692 Canonical guarded Appendix opaque outcomes/repeat/cancel / Room regression | 109.77 | 1 |
| FB-058 | open | Room693 Canonical guarded Appendix Gallery metadata-backed quarantine/entry/cancel/regressions / Room regression | 300.22 | 9 |
| FB-059 | open | Room694 Canonical guarded Appendix Gallery metadata-backed quarantine/entry/cancel/regressions / Room regression | 315.93 | 5 |
| FB-060 | open | Room695 Canonical guarded Appendix Gallery metadata-backed quarantine/entry/cancel/regressions / Room regression | 792.32 | 10 |
| FB-061 | open | Room696 Canonical guarded Appendix Gallery metadata-backed quarantine/entry/cancel/regressions / Room regression | 732.13 | 6 |
| FB-062 | open | Room697 Canonical guarded Appendix Gallery metadata-backed quarantine/entry/cancel/regressions / Room regression | 509.78 | 2 |
| FB-063 | open | Room698 Canonical guarded Appendix Gallery metadata-backed quarantine/entry/cancel/regressions / Room regression | 1010.88 | 10 |
| FB-064 | open | Room699 Canonical guarded Appendix Gallery metadata-backed quarantine/entry/cancel/regressions / Room regression | 510.85 | 6 |
| FB-065 | open | Room700 Canonical guarded Appendix Gallery metadata-backed quarantine/entry/cancel/regressions / Room regression | 723.77 | 7 |
| FB-066 | open | Room701 collection entry correction and user numeric-only timing | 589.15 | 13 |
| FB-067 | open | Room702 remaining Replay preparation and confirmed Gallery user numeric timing | 570.49 | 9 |
| FB-068 | open | Replay703 bounded three-root common preparation and regressions | 741.43 | 8 |
| FB-069 | open | Room704 Canonical guarded Appendix Gallery metadata-backed quarantine/entry/cancel/regressions / Room regression | 1109.95 | 14 |
| FB-070 | open | Room705 Canonical guarded Appendix Gallery metadata-backed quarantine/entry/cancel/regressions / Room regression | 2471.51 | 4 |
| FB-071 | open | Enhance706 native Workshop clothing/board/purchase/options/Gem interactions and exact-binary regressions | 1988.78 | 6 |
| FB-072 | open | Opcode707 shared-build cross-mode audit and Workshop-to-Church regression, including failed combat-input attempt | 1996.32 | 15 |
| FB-073 | open | Unified708 shared-build routes / input driver diagnostics | 2232.97 | 36 |
| FB-074 | open | Save709 native save-boundary and guarded Workshop/System listing routes | 1950.77 | 30 |
| FB-075 | open | Save734 canonical Title to populated listing and unchanged thumbnail guard | 95.78 | 1 |
| FB-076 | open | Save735 guarded Title-load menu with opaque header-only thumbnails | 153.63 | 1 |
| FB-077 | open | Save736 guarded canonical Title-load CodexLoad736RejectA | 100.26 | 1 |
| FB-078 | open | Save736 guarded canonical Title-load CodexLoad736PlayerA | 93.26 | 1 |
| FB-079 | open | Save736 guarded canonical Title-load CodexLoad736PlayerB | 133.55 | 1 |
| FB-080 | open | Save736 guarded canonical Title-load CodexLoad736PlayerC | 92.31 | 1 |
| FB-081 | open | Save736 guarded canonical Title-load CodexLoad736RejectB | 95.11 | 1 |
| FB-082 | open | Save737 guarded canonical Title-load CodexLoad737PlayerA | 88.95 | 1 |
| FB-083 | open | Save738 guarded canonical Title-load CodexLoad738PlayerA | 179.13 | 1 |
| FB-084 | open | Save739 guarded canonical Title-load CodexLoad739PlayerA | 97.88 | 1 |
| FB-085 | open | Save740 guarded canonical Title-load CodexLoad740PlayerA | 89.12 | 1 |
| FB-086 | open | Save742 guarded canonical Title-load CodexLoad742PlayerA | 113.67 | 1 |
| FB-087 | open | Save744 guarded canonical Title-load CodexLoad744PlayerA | 164.43 | 1 |
| FB-088 | open | Save745 guarded canonical Title-load CodexLoad745PlayerA | 102.22 | 1 |
| FB-089 | open | Save746 guarded canonical Title-load CodexLoad746PlayerA | 184.41 | 1 |
| FB-090 | open | Save750 guarded canonical Title-load CodexLoad750PlayerA | 144.36 | 1 |
| FB-091 | open | Save753 guarded canonical Title-load CodexLoad753PlayerA | 105.01 | 1 |
| FB-092 | open | Save757 guarded canonical Title-load CodexLoad757PlayerA | 136.62 | 1 |
| FB-093 | open | Save759 guarded canonical Title-load CodexLoad759PlayerA | 96.58 | 1 |
| FB-094 | open | Save762 guarded canonical Title-load CodexLoad762PlayerA | 106.97 | 1 |
| FB-095 | open | Save764 guarded canonical Title-load CodexLoad764PlayerA | 100.31 | 1 |
| FB-096 | open | Save767 guarded canonical Title-load CodexLoad767PlayerA | 104.60 | 1 |
| FB-097 | open | Save768 guarded canonical Title-load CodexLoad768PlayerA | 94.13 | 1 |
| FB-098 | open | Save790 guarded canonical Title-load CodexLoad790PlayerA | 143.17 | 1 |
| FB-099 | open | Save796 guarded canonical Title-load CodexLoad796PlayerA | 102.06 | 1 |
| FB-100 | open | Save810 guarded canonical Title-load CodexLoad810PlayerA | 108.74 | 1 |
| FB-101 | open | Save814 guarded canonical Title-load CodexLoad814PlayerA | 102.63 | 1 |
| FB-102 | open | Save818 guarded canonical Title-load CodexLoad818PlayerA | 104.51 | 1 |
| FB-103 | open | Save828 first private native framebuffer Map/Town | 72.21 | 1 |
| FB-104 | open | Save828 guarded canonical Title-load CodexLoad828PlayerA | 103.12 | 1 |
| FB-105 | open | Save828 actual private first Town native framebuffer | 65.05 | 1 |
| FB-106 | open | Save829 actual private first-frame and ordinary day action | 69.53 | 1 |
| FB-107 | open | Save829 guarded canonical Title-load CodexLoad829PlayerA | 92.99 | 1 |
| FB-108 | open | Save829 headless first-frame and day action | 73.56 | 1 |
| FB-109 | open | Save830 headless first-frame and day action | 61.40 | 1 |
| FB-110 | open | Save830 actual private first-frame and settled day action | 68.35 | 1 |
| FB-111 | open | Save830 outer Unity frame journal | 90.75 | 1 |
| FB-112 | open | Save831 headless GameSession and default private day action | 65.33 | 1 |
| FB-113 | open | Save831 actual private first-frame and settled day action | 59.68 | 1 |
| FB-114 | open | Save831 outer Unity frame journal | 93.12 | 1 |
| FB-115 | open | Save832 measured headless graph and budget passes | 80.01 | 1 |
| FB-116 | open | Save833 measured headless graph and budget passes | 70.05 | 1 |
| FB-117 | open | Save833 actual private first-frame and settled day action | 69.30 | 1 |
| FB-118 | open | Save833 outer Unity frame journal | 100.65 | 1 |
| FB-119 | open | Save834 headless complete passes | 71.08 | 1 |
| FB-120 | open | Save834 old Title journal | 15251.44 | 1 |
| FB-121 | open | Save834 restored Unity Update journal | 22.39 | 1 |
| FB-122 | open | CodexLoad835InputPlayerA private precommit probe | 54.80 | 1 |
| FB-123 | open | CodexLoad835InputPlayerA oldTitle | 14798.57 | 1 |
| FB-124 | open | CodexLoad835InputPlayerA restoredUpdate | 18.68 | 1 |
| FB-125 | open | CodexLoad835FailurePlayerA private precommit probe | 45.48 | 1 |
| FB-126 | open | CodexLoad835FailurePlayerA oldTitle | 15479.33 | 1 |
| FB-127 | open | CodexLoad835FailurePlayerA restoredUpdate | 0.00 | 1 |
| FB-128 | open | CodexLoad836LegacyPlayerA oldTitle | 118.05 | 1 |
| FB-129 | open | CodexLoad836ManualPlayerA private precommit probe | 72.96 | 1 |
| FB-130 | open | CodexLoad836ManualPlayerA oldTitle | 14770.90 | 1 |
| FB-131 | open | CodexLoad836ManualPlayerA restoredUpdate | 19.02 | 1 |
| FB-132 | open | Save837 headless complete passes | 42.00 | 1 |
| FB-133 | open | CodexLoad837MapPlayerA private precommit probe | 75.78 | 1 |
| FB-134 | open | CodexLoad837MapPlayerA oldTitle | 14838.02 | 1 |
| FB-135 | open | CodexLoad837MapPlayerA restoredUpdate | 11.52 | 1 |
| FB-136 | open | Save838 retained headless complete passes | 79.75 | 1 |
| FB-137 | open | Save839 retained headless complete passes | 83.63 | 1 |
| FB-138 | open | Save840 retained headless complete passes | 77.33 | 1 |
| FB-139 | open | Save841 retained headless complete passes | 76.94 | 1 |
| FB-140 | open | Save843 retained headless complete passes | 65.19 | 1 |
| FB-141 | open | Save844 retained headless complete passes | 50.77 | 1 |
| FB-142 | open | Save845 retained headless complete passes | 52.52 | 1 |
| FB-143 | open | Save846 retained headless complete passes | 46.10 | 1 |
| FB-144 | open | Save847 retained headless complete passes | 50.21 | 1 |
| FB-145 | open | Save848 retained headless complete passes | 121.14 | 1 |
| FB-146 | open | Save849 retained headless complete passes | 83.68 | 1 |
| FB-147 | open | CodexLoad849MapPlayerA private precommit probe | 72.23 | 1 |
| FB-148 | open | CodexLoad849MapPlayerA oldTitle | 51544.69 | 1 |
| FB-149 | open | CodexLoad849MapPlayerA restoredUpdate | 124.01 | 1 |
| FB-150 | open | CodexLoad849TownPlayerA private precommit probe | 75.28 | 1 |
| FB-151 | open | CodexLoad849TownPlayerA oldTitle | 51383.43 | 1 |
| FB-152 | open | CodexLoad849TownPlayerA restoredUpdate | 19.21 | 1 |
| FB-153 | open | Save850 retained headless complete passes | 120.90 | 1 |
| FB-154 | open | Save852 retained headless complete passes | 72.81 | 1 |
| FB-155 | open | Save853 retained headless complete passes | 64.78 | 1 |
| FB-156 | open | CodexLoad853MapPlayerA private precommit probe | 82.92 | 1 |
| FB-157 | open | CodexLoad853MapPlayerA oldTitle | 52762.53 | 1 |
| FB-158 | open | CodexLoad853MapPlayerA restoredUpdate | 25.55 | 1 |
| FB-159 | open | CodexLoad853TownPlayerA private precommit probe | 64.50 | 1 |
| FB-160 | open | CodexLoad853TownPlayerA oldTitle | 48621.65 | 1 |
| FB-161 | open | CodexLoad853TownPlayerA restoredUpdate | 25.37 | 1 |
| FB-162 | open | Save861 retained headless complete passes | 61.21 | 1 |
| FB-163 | open | Save862 retained headless complete passes | 74.17 | 1 |
| FB-164 | open | CodexLoad862FieldPlayerA private precommit probe | 64.42 | 1 |
| FB-165 | open | CodexLoad862FieldPlayerA oldTitle | 55964.61 | 1 |
| FB-166 | open | CodexLoad862FieldPlayerA restoredUpdate | 24.95 | 1 |
| FB-167 | open | CodexLoad862MapPlayerA private precommit probe | 69.92 | 1 |
| FB-168 | open | CodexLoad862MapPlayerA oldTitle | 54037.76 | 1 |
| FB-169 | open | CodexLoad862MapPlayerA restoredUpdate | 22.62 | 1 |
| FB-170 | open | CodexLoad862TownPlayerA private precommit probe | 60.64 | 1 |
| FB-171 | open | CodexLoad862TownPlayerA oldTitle | 50365.25 | 1 |
| FB-172 | open | CodexLoad862TownPlayerA restoredUpdate | 18.21 | 1 |
| FB-173 | open | Save863 retained headless complete passes | 62.42 | 1 |
| FB-174 | open | Save863 pixel diagnostic captures | 6.96 | 1 |
| FB-175 | open | Save864 retained headless complete passes | 63.64 | 1 |
| FB-176 | open | Save865 retained headless complete passes | 81.03 | 1 |
| FB-177 | open | Save865 pixel diagnostic captures | 12.99 | 1 |
| FB-178 | open | Save868 retained headless complete passes | 64.72 | 1 |
| FB-179 | open | Save868 pixel diagnostic captures | 12.26 | 1 |
| FB-180 | open | CodexLoad863FieldReproA private precommit probe | 69.95 | 1 |
| FB-181 | open | CodexLoad863FieldReproA pixel diagnostic captures | 77.48 | 1 |
| FB-182 | open | CodexLoad863FieldReproA oldTitle | 64112.85 | 1 |
| FB-183 | open | CodexLoad863FieldReproA restoredUpdate | 90.73 | 1 |
| FB-184 | open | CodexLoad869FieldPixelsA private precommit probe | 84.27 | 1 |
| FB-185 | open | CodexLoad869FieldPixelsA pixel diagnostic captures | 30.64 | 1 |
| FB-186 | open | CodexLoad869FieldPixelsA oldTitle | 56721.06 | 1 |
| FB-187 | open | CodexLoad869FieldPixelsA restoredUpdate | 39.61 | 1 |
| FB-188 | open | CodexLoad869FieldPlayerA private precommit probe | 58.63 | 1 |
| FB-189 | open | CodexLoad869FieldPlayerA oldTitle | 69227.05 | 1 |
| FB-190 | open | CodexLoad869FieldPlayerA restoredUpdate | 16.17 | 1 |
| FB-191 | open | CodexLoad869MapPlayerA private precommit probe | 66.88 | 1 |
| FB-192 | open | CodexLoad869MapPlayerA oldTitle | 52505.29 | 1 |
| FB-193 | open | CodexLoad869MapPlayerA restoredUpdate | 24.22 | 1 |
| FB-194 | open | CodexLoad869TownPlayerA private precommit probe | 63.26 | 1 |
| FB-195 | open | CodexLoad869TownPlayerA oldTitle | 52072.91 | 1 |
| FB-196 | open | CodexLoad869TownPlayerA restoredUpdate | 29.78 | 1 |
| FB-197 | open | Save871 retained headless complete passes | 0.00 | 1 |
| FB-198 | open | Save875 retained headless complete passes | 51.59 | 1 |
| FB-199 | open | Save875 intermediate pixel diagnostic captures | 10.37 | 1 |
| FB-200 | open | CodexLoad875WorkshopPlayerA private precommit probe | 47.36 | 1 |
| FB-201 | open | CodexLoad875WorkshopPlayerA oldTitle | 59405.91 | 1 |
| FB-202 | open | CodexLoad875WorkshopPlayerA restoredUpdate | 20.87 | 1 |
| FB-203 | open | CodexLoad875FieldPlayerA private precommit probe | 48.88 | 1 |
| FB-204 | open | CodexLoad875FieldPlayerA oldTitle | 70236.87 | 1 |
| FB-205 | open | CodexLoad875FieldPlayerA restoredUpdate | 23.36 | 1 |
| FB-206 | open | CodexLoad875MapPlayerA private precommit probe | 47.54 | 1 |
| FB-207 | open | CodexLoad875MapPlayerA oldTitle | 59229.99 | 1 |
| FB-208 | open | CodexLoad875MapPlayerA restoredUpdate | 17.78 | 1 |
| FB-209 | open | CodexLoad875TownPlayerA private precommit probe | 42.13 | 1 |
| FB-210 | open | CodexLoad875TownPlayerA oldTitle | 60154.88 | 1 |
| FB-211 | open | CodexLoad875TownPlayerA restoredUpdate | 17.39 | 1 |
| FB-212 | open | Save888 retained private complete passes | 72.17 | 1 |
| FB-213 | open | Save888 intermediate pixel diagnostics | 10.92 | 1 |
| FB-214 | open | Unity890 Title construction journal | 126.21 | 1 |
| FB-215 | open | Unity891 Title construction journal | 100.02 | 1 |
| FB-216 | open | Save892 retained complete private probes | 70.43 | 1 |
| FB-217 | open | Save893 retained complete private probes | 20.80 | 1 |
| FB-218 | open | Save895 retained complete private probes | 30.97 | 1 |
| FB-219 | open | Save896 retained complete private probes | 32.08 | 1 |
| FB-220 | open | Unity896 private guarded continuation | 5.21 | 1 |
| FB-221 | open | Unity896 old Title journal | 114.08 | 1 |
| FB-222 | open | Save897 retained complete private probes | 16.95 | 1 |
| FB-223 | open | Save898 retained complete private probes | 83.98 | 1 |
| FB-224 | open | Save899 retained complete private probes | 69.06 | 1 |
| FB-225 | open | CodexLoad899StoryPlayerA private precommit probe | 6.29 | 1 |
| FB-226 | open | CodexLoad899StoryPlayerA oldTitle journal | 52049.11 | 1 |
| FB-227 | open | CodexLoad899StoryPlayerA restored journal | 24.33 | 1 |
| FB-228 | open | CodexLoad899WorkshopPlayerA private precommit probe | 65.49 | 1 |
| FB-229 | open | CodexLoad899WorkshopPlayerA oldTitle journal | 52245.68 | 1 |
| FB-230 | open | CodexLoad899WorkshopPlayerA restored journal | 16.95 | 1 |
| FB-231 | open | CodexLoad899FieldPlayerA private precommit probe | 67.39 | 1 |
| FB-232 | open | CodexLoad899FieldPlayerA minimap readback diagnostics | 35.95 | 1 |
| FB-233 | open | CodexLoad899FieldPlayerA oldTitle journal | 60759.96 | 1 |
| FB-234 | open | CodexLoad899FieldPlayerA restored journal | 45.74 | 1 |
| FB-235 | open | CodexLoad899MapPlayerA private precommit probe | 69.23 | 1 |
| FB-236 | open | CodexLoad899MapPlayerA oldTitle journal | 53176.26 | 1 |
| FB-237 | open | CodexLoad899MapPlayerA restored journal | 39.92 | 1 |
| FB-238 | open | CodexLoad899TownPlayerA private precommit probe | 67.23 | 1 |
| FB-239 | open | CodexLoad899TownPlayerA oldTitle journal | 51980.97 | 1 |
| FB-240 | open | CodexLoad899TownPlayerA restored journal | 18.29 | 1 |
| FB-241 | open | CodexLoad899FieldPlayerB private precommit probe | 69.32 | 1 |
| FB-242 | open | CodexLoad899FieldPlayerB oldTitle journal | 59019.06 | 1 |
| FB-243 | open | CodexLoad899FieldPlayerB restored journal | 31.62 | 1 |
| FB-244 | open | Unity900 retained899MapB private-precommit | 65.27 | 1 |
| FB-245 | open | Unity900 retained899MapB old-title | 51082.13 | 1 |
| FB-246 | open | Unity900 retained899MapB restored-diagnostic | 23.80 | 1 |
| FB-247 | open | Unity903 Map diagnostic private-complete-probe | 68.44 | 1 |
| FB-248 | open | Unity903 Map diagnostic old-title | 51820.89 | 1 |
| FB-249 | open | Unity903 Map diagnostic restored-journal | 39.08 | 1 |
| FB-250 | open | Unity903 Map diagnostic vm-private-precommit | 68.41 | 1 |
| FB-251 | open | Unity903 Map diagnostic vm-active | 12.53 | 1 |
| FB-252 | open | Guarded private story 907 VerifiedA oldStoryOwned story897-costs.json | 31.41 | 1 |
| FB-253 | open | Guarded private story 907 VerifiedA oldStoryOwned story897-first.json | 54.50 | 1 |
| FB-254 | open | Guarded private story 908 FamilyA case0 first-costs907.json | 45.05 | 1 |
| FB-255 | open | Guarded private story 908 FamilyA case1 first-costs907.json | 1.48 | 1 |
| FB-256 | open | Guarded private story 908 FamilyA case2 first-costs907.json | 4.12 | 1 |
| FB-257 | open | Guarded private story 908 FamilyA case3 first-costs907.json | 1.16 | 1 |
| FB-258 | open | Guarded private story 908 FamilyA case4 first-costs907.json | 2.16 | 1 |
| FB-259 | open | Guarded private story 908 FamilyA case5 first-costs907.json | 1.55 | 1 |
| FB-260 | open | Guarded private story 908 FamilyA case6 first-costs907.json | 0.90 | 1 |
| FB-261 | open | Guarded private story 908 FamilyA case7 first-costs907.json | 1.35 | 1 |
| FB-262 | open | Guarded private story 908 FamilyA case8 first-costs907.json | 15.96 | 1 |
| FB-263 | open | Guarded private story 908 VerifiedA oldStoryOwned story897-costs.json | 31.55 | 1 |
| FB-264 | open | Guarded private story 908 VerifiedA oldStoryOwned story897-first.json | 47.46 | 1 |
| FB-265 | open | Guarded private story 910 VerifiedA failedFamily first-costs907.json | 16.32 | 1 |
| FB-266 | open | Guarded private story 910 VerifiedA families case0 action-costs910.json | 32.38 | 1 |
| FB-267 | open | Guarded private story 910 VerifiedA families case0 first-costs907.json | 45.34 | 1 |
| FB-268 | open | Guarded private story 910 VerifiedA families case1 action-costs910.json | 15.79 | 1 |
| FB-269 | open | Guarded private story 910 VerifiedA families case1 first-costs907.json | 1.08 | 1 |
| FB-270 | open | Guarded private story 910 VerifiedA families case2 action-costs910.json | 15.91 | 1 |
| FB-271 | open | Guarded private story 910 VerifiedA families case2 first-costs907.json | 2.54 | 1 |
| FB-272 | open | Guarded private story 910 VerifiedA families case3 action-costs910.json | 15.79 | 1 |
| FB-273 | open | Guarded private story 910 VerifiedA families case3 first-costs907.json | 1.04 | 1 |
| FB-274 | open | Guarded private story 910 VerifiedA families case4 action-costs910.json | 15.65 | 1 |
| FB-275 | open | Guarded private story 910 VerifiedA families case4 first-costs907.json | 1.58 | 1 |
| FB-276 | open | Guarded private story 910 VerifiedA families case5 action-costs910.json | 1.07 | 1 |
| FB-277 | open | Guarded private story 910 VerifiedA families case5 first-costs907.json | 1.20 | 1 |
| FB-278 | open | Guarded private story 910 VerifiedA families case6 action-costs910.json | 1.06 | 1 |
| FB-279 | open | Guarded private story 910 VerifiedA families case6 first-costs907.json | 1.32 | 1 |
| FB-280 | open | Guarded private story 910 VerifiedA families case7 action-costs910.json | 16.14 | 1 |
| FB-281 | open | Guarded private story 910 VerifiedA families case7 first-costs907.json | 1.42 | 1 |
| FB-282 | open | Guarded private story 910 VerifiedA families case8 action-costs910.json | 15.78 | 1 |
| FB-283 | open | Guarded private story 910 VerifiedA families case8 first-costs907.json | 17.48 | 1 |
| FB-284 | open | Guarded private story 910 VerifiedA families case9 action-costs910.json | 2.17 | 1 |
| FB-285 | open | Guarded private story 910 VerifiedA families case9 first-costs907.json | 1.49 | 1 |
| FB-286 | open | Guarded private story 911 VerifiedA failedFamily action-costs910.json | 2.93 | 1 |
| FB-287 | open | Guarded private story 911 VerifiedA failedFamily first-costs907.json | 14.08 | 1 |
| FB-288 | open | Guarded private story 912 VerifiedA failedFamily action-costs910.json | 51.98 | 1 |
| FB-289 | open | Guarded private story 912 VerifiedA failedFamily first-costs907.json | 12.91 | 1 |
| FB-290 | open | Guarded private story 913 VerifiedA failedFamily action-costs910.json | 44.50 | 1 |
| FB-291 | open | Guarded private story 913 VerifiedA failedFamily first-costs907.json | 13.13 | 1 |
| FB-292 | open | Unity913 story61-private | 10.64 | 1 |
| FB-293 | open | Unity913 story61-title | 56076.76 | 1 |
| FB-294 | open | Unity913 story61-active | 15.15 | 1 |
| FB-295 | open | Unity913 story66-private | 33.54 | 1 |
| FB-296 | open | Unity913 story66-title | 49539.51 | 1 |
| FB-297 | open | Unity913 story66-active | 15.27 | 1 |
| FB-298 | open | Guarded private story 914 VerifiedA failedFamily action-costs910.json | 67.41 | 1 |
| FB-299 | open | Guarded private story 914 VerifiedA failedFamily first-costs907.json | 14.04 | 1 |
| FB-300 | open | Guarded private story 915 VerifiedA failedFamily action-costs910.json | 46.28 | 1 |
| FB-301 | open | Guarded private story 915 VerifiedA failedFamily first-costs907.json | 14.45 | 1 |
| FB-302 | open | Guarded private story 915 VerifiedA oldStoryOwned story897-costs.json | 31.65 | 1 |
| FB-303 | open | Guarded private story 915 VerifiedA oldStoryOwned story897-first.json | 41.86 | 1 |
| FB-304 | open | Guarded private story 916 VerifiedA failedFamily action-costs910.json | 47.77 | 1 |
| FB-305 | open | Guarded private story 916 VerifiedA failedFamily first-costs907.json | 13.30 | 1 |
| FB-306 | open | Unity916 story00-private | 5.54 | 1 |
| FB-307 | open | Unity916 story00-title | 49863.83 | 1 |
| FB-308 | open | Unity916 story00-active | 45.48 | 1 |
| FB-309 | open | Unity916 story66-private | 62.94 | 1 |
| FB-310 | open | Unity916 story66-title | 49058.70 | 1 |
| FB-311 | open | Unity916 story66-active | 22.14 | 1 |
| FB-312 | open | Unity917 story00-private | 7.47 | 1 |
| FB-313 | open | Unity917 story00-title | 53027.29 | 1 |
| FB-314 | open | Unity917 story00-active | 48.42 | 1 |
| FB-315 | open | Persistent restore complete passes Tools/Artifacts/Save918/VerifiedA/gameplay/case0/first-costs918.json | 14.14 | 1 |
| FB-316 | open | Persistent restore complete passes Tools/Artifacts/Save918/VerifiedA/gameplay/case1/first-costs918.json | 61.06 | 1 |
| FB-317 | open | Persistent restore complete passes Tools/Artifacts/Save919/VerifiedA/effects/action-costs919.json | 5.22 | 1 |
| FB-318 | open | Persistent restore complete passes Tools/Artifacts/Save919/VerifiedA/effects/first-costs919.json | 63.54 | 1 |
| FB-319 | open | Persistent restore complete passes Tools/Artifacts/Save920/VerifiedC/effects/action-costs919.json | 8.24 | 1 |
| FB-320 | open | Persistent restore complete passes Tools/Artifacts/Save920/VerifiedC/effects/first-costs919.json | 21.72 | 1 |
| FB-321 | open | Persistent restore complete passes Tools/Artifacts/Save920/VerifiedD/effects/action-costs919.json | 8.92 | 1 |
| FB-322 | open | Persistent restore complete passes Tools/Artifacts/Save920/VerifiedD/effects/first-costs919.json | 61.76 | 1 |
| FB-323 | open | Persistent restore complete passes Tools/Artifacts/Save920/VerifiedE/effects/action-costs919.json | 8.34 | 1 |
| FB-324 | open | Persistent restore complete passes Tools/Artifacts/Save920/VerifiedE/effects/first-costs919.json | 24.55 | 1 |
| FB-325 | open | Persistent restore complete passes Tools/Artifacts/Save920/VerifiedF/effects/action-costs919.json | 8.32 | 1 |
| FB-326 | open | Persistent restore complete passes Tools/Artifacts/Save920/VerifiedF/effects/first-costs919.json | 68.36 | 1 |
| FB-327 | open | Unity920 workshop-effects-private | 59.94 | 1 |
| FB-328 | open | Unity920 workshop-effects-title | 51818.25 | 1 |
| FB-329 | open | Unity920 workshop-effects-active | 29.88 | 1 |
| FB-330 | open | Unity920 workshop-city-private | 38.05 | 1 |
| FB-331 | open | Unity920 workshop-city-title | 51006.13 | 1 |
| FB-332 | open | Unity920 workshop-city-active | 29.35 | 1 |
| FB-333 | open | Persistent restore complete passes Tools/Artifacts/Save921/VerifiedA/roster/case0/first-costs918.json | 13.73 | 1 |
| FB-334 | open | Persistent restore complete passes Tools/Artifacts/Save921/VerifiedA/roster/case1/first-costs918.json | 20.37 | 1 |
| FB-335 | open | Unity923family CodexLoad922PreferencesPlayerA-title | 101.26 | 1 |
| FB-336 | open | Unity923family CodexLoad923PreferencesPlayerA-private | 57.63 | 1 |
| FB-337 | open | Unity923family CodexLoad923PreferencesPlayerA-title | 53115.97 | 1 |
| FB-338 | open | Unity923family CodexLoad923PreferencesPlayerA-active | 22.90 | 1 |
| FB-339 | open | Unity923family CodexLoad923TownPlayerA-private | 58.60 | 1 |
| FB-340 | open | Unity923family CodexLoad923TownPlayerA-title | 53464.91 | 1 |
| FB-341 | open | Unity923family CodexLoad923TownPlayerA-active | 19.50 | 1 |
| FB-342 | open | Unity923family CodexLoad923FieldPlayerA-private | 67.56 | 1 |
| FB-343 | open | Unity923family CodexLoad923FieldPlayerA-title | 55828.27 | 1 |
| FB-344 | open | Unity923family CodexLoad923FieldPlayerA-active | 22.84 | 1 |
| FB-345 | open | Unity923family CodexLoad923MapPlayerA-private | 65.47 | 1 |
| FB-346 | open | Unity923family CodexLoad923MapPlayerA-title | 50475.77 | 1 |
| FB-347 | open | Unity923family CodexLoad923MapPlayerA-active | 19.56 | 1 |
| FB-348 | open | Unity923family CodexLoad923StoryPlayerA-private | 28.15 | 1 |
| FB-349 | open | Unity923family CodexLoad923StoryPlayerA-title | 50864.70 | 1 |
| FB-350 | open | Unity923family CodexLoad923StoryPlayerA-active | 13.63 | 1 |
| FB-351 | open | Persistent restore complete passes Tools/Artifacts/Save924/VerifiedA/assignments/first-costs918.json | 90.96 | 1 |
| FB-352 | open | Shared926 all | 100.94 | 1 |
| FB-353 | open | Shared926 settled-menu | 3.90 | 1 |
| FB-354 | open | Shared927 all | 99.25 | 1 |
| FB-355 | open | Shared927 settled-menu | 13.93 | 1 |
| FB-356 | open | Shared928 all | 378.07 | 1 |
| FB-357 | open | Shared928 settled-menu | 12.60 | 1 |
| FB-358 | open | Shared928 complete-menu | 22.66 | 1 |
| FB-359 | open | Shared928 title-idle | 378.07 | 1 |
| FB-360 | open | Unity930family CodexLoad930MessageA-private | 32.71 | 1 |
| FB-361 | open | Unity930family CodexLoad930MessageA-title | 51608.32 | 2 |
| FB-362 | open | Unity930family CodexLoad930MessageA-active | 14.91 | 1 |
| FB-363 | open | Unity930family CodexLoad931MessageA-private | 34.81 | 1 |
| FB-364 | open | Unity930family CodexLoad931MessageA-title | 53481.42 | 2 |
| FB-365 | open | Unity930family CodexLoad931MessageA-active | 19.93 | 1 |
| FB-366 | open | Unity932family CodexLoad932SecondA-private | 18.06 | 1 |
| FB-367 | open | Unity932family CodexLoad932SecondA-title-mixed | 54410.27 | 1 |
| FB-368 | open | Unity932family CodexLoad932SecondA-first-restored-mixed | 7.46 | 1 |
| FB-369 | open | Unity932family CodexLoad932SecondA-post-frame-observer | 592.06 | 1 |
| FB-370 | open | Unity932family CodexLoad932SecondB-private | 34.08 | 1 |
| FB-371 | open | Unity932family CodexLoad932SecondB-title-mixed | 52799.36 | 1 |
| FB-372 | open | Unity932family CodexLoad932SecondB-first-restored-mixed | 10.89 | 1 |
| FB-373 | open | Unity932family CodexLoad932SecondB-post-frame-observer | 557.63 | 1 |
| FB-374 | open | Unity932family CodexLoad932SecondC-private | 50.32 | 1 |
| FB-375 | open | Unity932family CodexLoad932SecondC-title-mixed | 55269.31 | 1 |
| FB-376 | open | Unity932family CodexLoad932SecondC-first-restored-mixed | 51442.85 | 1 |
| FB-377 | open | Unity932family CodexLoad932SecondC-second-active | 17.21 | 1 |
| FB-378 | open | Unity932family CodexLoad932SecondC-second-private | 45.76 | 1 |
| FB-379 | open | Unity932family CodexLoad932SecondC-post-frame-observer | 564.93 | 1 |
| FB-380 | open | Unity933family CodexLoad933SecondA-private | 20.41 | 1 |
| FB-381 | open | Unity933family CodexLoad933SecondA-title-mixed | 52892.57 | 1 |
| FB-382 | open | Unity933family CodexLoad933SecondA-first-restored-mixed | 52180.98 | 1 |
| FB-383 | open | Unity933family CodexLoad933SecondA-second-active | 19.73 | 1 |
| FB-384 | open | Unity933family CodexLoad933SecondA-second-private | 43.94 | 1 |
| FB-385 | open | Unity933family CodexLoad933SecondA-post-frame-observer | 592.84 | 1 |
| FB-386 | open | Unity934family CodexLoad934CostsA-private | 44.07 | 1 |
| FB-387 | open | Unity934family CodexLoad934CostsA-title-mixed | 49570.57 | 1 |
| FB-388 | open | Unity934family CodexLoad934CostsA-first-restored-mixed | 49057.36 | 1 |
| FB-389 | open | Unity934family CodexLoad934CostsA-second-active | 15.42 | 1 |
| FB-390 | open | Unity934family CodexLoad934CostsA-second-private | 112.47 | 1 |
| FB-391 | open | Unity934family CodexLoad934CostsA-post-frame-observer | 703.44 | 1 |
| FB-392 | open | Unity935family CodexLoad935CostsA-private | 26.48 | 1 |
| FB-393 | open | Unity935family CodexLoad935CostsA-title-mixed | 28707.82 | 1 |
| FB-394 | open | Unity935family CodexLoad935CostsA-first-restored-mixed | 28254.74 | 1 |
| FB-395 | open | Unity935family CodexLoad935CostsA-second-active | 25.73 | 1 |
| FB-396 | open | Unity935family CodexLoad935CostsA-second-private | 73.20 | 1 |
| FB-397 | open | Unity935family CodexLoad935CostsA-post-frame-observer | 1242.32 | 1 |
| FB-398 | open | Unity935family CodexLoad935MessageA-private | 22.19 | 1 |
| FB-399 | open | Unity935family CodexLoad935MessageA-title-mixed | 26564.63 | 1 |
| FB-400 | open | Unity935family CodexLoad935MessageA-single-active | 13.24 | 1 |
| FB-401 | open | Unity935family private-934-HeadlessB | 21.98 | 1 |
| FB-402 | open | Unity935family private-935-HeadlessA | 75.68 | 1 |
| FB-403 | open | Unity935family private-935-HeadlessB | 21.94 | 1 |
| FB-404 | open | Private font preparation 936 HeadlessB fontRegion | 43.69 | 1 |
| FB-405 | open | Private font preparation 937 HeadlessA fontRegion | 23.69 | 1 |
| FB-406 | open | Private font preparation 938 HeadlessA fontRegion | 21.93 | 1 |
| FB-407 | open | Private font preparation 939 HeadlessB fontRegion | 28.61 | 1 |
| FB-408 | open | Private font preparation 940 HeadlessA fontOriginal | 36.14 | 1 |
| FB-409 | open | Private font preparation 940 HeadlessA fontRegion | 24.64 | 1 |
| FB-410 | open | Private font preparation 940 HeadlessB fontOriginal | 54.13 | 1 |
| FB-411 | open | Private font preparation 940 HeadlessB fontRegion | 22.14 | 1 |
| FB-412 | open | Unity940family CodexLoad940CostsA-private | 23.14 | 1 |
| FB-413 | open | Unity940family CodexLoad940CostsA-title-mixed | 27020.00 | 1 |
| FB-414 | open | Unity940family CodexLoad940CostsA-first-restored-mixed | 25511.19 | 1 |
| FB-415 | open | Unity940family CodexLoad940CostsA-second-active | 16.47 | 1 |
| FB-416 | open | Unity940family CodexLoad940CostsA-second-private | 56.60 | 1 |
| FB-417 | open | Unity940family CodexLoad940CostsA-post-frame-observer | 648.08 | 1 |
| FB-418 | open | Unity940family CodexLoad940MessageA-private | 6.78 | 1 |
| FB-419 | open | Unity940family CodexLoad940MessageA-title-mixed | 22241.01 | 1 |
| FB-420 | open | Unity940family CodexLoad940MessageA-single-active | 14.07 | 1 |
| FB-421 | open | Unity940family CodexLoad940MapA-private | 60.67 | 1 |
| FB-422 | open | Unity940family CodexLoad940MapA-title-mixed | 22097.37 | 1 |
| FB-423 | open | Unity940family CodexLoad940MapA-single-active | 36.85 | 1 |
| FB-424 | open | Unity940family CodexLoad940FieldA-private | 62.89 | 1 |
| FB-425 | open | Unity940family CodexLoad940FieldA-title-mixed | 29100.77 | 1 |
| FB-426 | open | Unity940family CodexLoad940FieldA-single-active | 17.38 | 1 |
| FB-427 | open | Save943-944 943A-first | 78.80 | 1 |
| FB-428 | open | Save943-944 943A-action | 14.64 | 1 |
| FB-429 | open | Save943-944 944A-first-unmeasured | unmeasured | 0 measured; 1 unmeasured |
| FB-430 | open | Save943-944 944B-first | 38.64 | 1 |
| FB-431 | open | Save943-944 944B-action | 5.79 | 1 |
| FB-432 | open | Unity944family CodexLoad944CostsA-private | 22.65 | 1 |
| FB-433 | open | Unity944family CodexLoad944CostsA-title-mixed | 38082.37 | 1 |
| FB-434 | open | Unity944family CodexLoad944CostsA-first-restored-mixed | 33389.90 | 1 |
| FB-435 | open | Unity944family CodexLoad944CostsA-second-active | 20.64 | 1 |
| FB-436 | open | Unity944family CodexLoad944CostsA-second-private | 23.70 | 1 |
| FB-437 | open | Unity944family CodexLoad944CostsA-post-frame-observer | 961.41 | 1 |
| FB-438 | open | Unity944family CodexLoad944MessageA-private | 8.66 | 1 |
| FB-439 | open | Unity944family CodexLoad944MessageA-title-mixed | 32672.37 | 1 |
| FB-440 | open | Unity944family CodexLoad944MessageA-single-active | 16.68 | 1 |
| FB-441 | open | Unity944family CodexLoad944MapA-private | 44.22 | 1 |
| FB-442 | open | Unity944family CodexLoad944MapA-title-mixed | 39372.01 | 1 |
| FB-443 | open | Unity944family CodexLoad944MapA-single-active | 25.32 | 1 |
| FB-444 | open | Unity944family CodexLoad944FieldA-private | 37.77 | 1 |
| FB-445 | open | Unity944family CodexLoad944FieldA-title-mixed | 51908.47 | 1 |
| FB-446 | open | Unity944family CodexLoad944FieldA-single-active | 30.62 | 1 |
| FB-447 | open | Unity945family CodexLoad945SaveA-private | 24.14 | 1 |
| FB-448 | open | Unity945family CodexLoad945SaveA-title-mixed | 25396.61 | 1 |
| FB-449 | open | Unity945family CodexLoad945SaveA-first-restored-mixed | 11.15 | 1 |
| FB-450 | open | Unity945family CodexLoad945SaveA-post-frame-observer | 690.87 | 1 |
| FB-451 | open | Unity945family CodexLoad945SaveC-private | 25.27 | 1 |
| FB-452 | open | Unity945family CodexLoad945SaveC-title-mixed | 25353.72 | 1 |
| FB-453 | open | Unity945family CodexLoad945SaveC-first-restored-mixed | 42.60 | 1 |
| FB-454 | open | Unity945family CodexLoad945SaveC-post-frame-observer | 1748.77 | 1 |
| FB-455 | open | Unity945family CodexLoad945CostsA-private | 24.46 | 1 |
| FB-456 | open | Unity945family CodexLoad945CostsA-title-mixed | 24308.92 | 1 |
| FB-457 | open | Unity945family CodexLoad945CostsA-first-restored-mixed | 23819.29 | 1 |
| FB-458 | open | Unity945family CodexLoad945CostsA-second-active | 15.02 | 1 |
| FB-459 | open | Unity945family CodexLoad945CostsA-second-private | 65.41 | 1 |
| FB-460 | open | Unity945family CodexLoad945CostsA-post-frame-observer | 920.26 | 1 |
| FB-461 | open | Unity945family CodexLoad945MessageA-private | 6.22 | 1 |
| FB-462 | open | Unity945family CodexLoad945MessageA-title-mixed | 22595.48 | 1 |
| FB-463 | open | Unity945family CodexLoad945MessageA-single-active | 22.61 | 1 |
| FB-464 | open | Unity945family CodexLoad945MapA-private | 60.56 | 1 |
| FB-465 | open | Unity945family CodexLoad945MapA-title-mixed | 23314.32 | 1 |
| FB-466 | open | Unity945family CodexLoad945MapA-single-active | 17.28 | 1 |
| FB-467 | open | Unity945family CodexLoad945FieldA-private | 65.42 | 1 |
| FB-468 | open | Unity945family CodexLoad945FieldA-title-mixed | 29351.57 | 1 |
| FB-469 | open | Unity945family CodexLoad945FieldA-single-active | 17.14 | 1 |
| FB-470 | open | Save945 headless B-G first-outcome | 84.97 | 7 |
| FB-471 | open | Save945 headless C-G action | 32.13 | 7 |
| FB-472 | open | Baseline20261221 private first-outcome | 75.02 | 8 |
| FB-473 | open | Baseline20261221 private action | 49.10 | 4 |
| FB-474 | open | Milestone 946 CodexLoad946Slot106D Title/Save menu: TITLE.BIN at 0x41C | 77.48 | 1 |
| FB-475 | open | Milestone 946 CodexLoad946Slot106D Title/Save menu: SAVE.BIN at 0xB0C | 57.59 | 2 |
| FB-476 | open | Milestone 946 CodexLoad946Slot106D Title/Save menu: SBUNKIMOVE.BIN at 0x678 | 19.87 | 1 |
| FB-477 | open | Milestone 946 CodexLoad946Slot106D Title/Save menu: SBUNKI.BIN at 0xCA8 | 22.01 | 1 |
| FB-478 | open | Milestone 946 CodexLoad946Slot106D Title/Save menu: SBUNKIMOVE.BIN at 0x900 | 24.05 | 3 |
| FB-479 | open | Milestone 946 CodexLoad946Slot106D Title/Save menu: SBUNKIMOVE.BIN at 0x5E0 | 33.24 | 3 |
| FB-480 | open | Milestone 946 CodexLoad946Slot106D Title/Save menu: SAVE.BIN at 0x8138 | 32.95 | 12 |
| FB-481 | open | Milestone 946 CodexLoad946Slot106D restored Town: TOWN.BIN at 0x1DE0 | 16.98 | 1 |
| FB-482 | open | Milestone 958 Title/Save menu: SAVE.BIN at 0xB0C | 180.15 | 16 |
| FB-483 | open | Milestone 958 Title/Save menu: TITLE.BIN at 0x41C | 85.88 | 9 |
| FB-484 | open | Milestone 958 restored session: SAVE.BIN at 0xB0C | 59.83 | 4 |
| FB-485 | open | Milestone 958 Title/Save menu: SAVE.BIN at 0x8138 | 33.56 | 93 |
| FB-486 | open | Milestone 958 restored session: FIELD.BIN at 0x5284 | 31.73 | 3 |
| FB-487 | open | Milestone 958 restored session: SAVE.BIN at 0x8138 | 29.17 | 9 |
| FB-488 | open | Milestone 958 Title/Save menu: SBUNKIMOVE.BIN at 0x678 | 25.23 | 8 |
| FB-489 | open | Milestone 958 restored session: SAVE.BIN at 0x33F0 | 25.19 | 1 |
| FB-490 | open | Milestone 958 restored session: SBUNKIMOVE.BIN at 0x5E0 | 24.98 | 3 |
| FB-491 | open | Milestone 958 Title/Save menu: SBUNKI.BIN at 0xCA8 | 24.70 | 3 |
| FB-492 | open | Milestone 958 restored session: SBUNKIMOVE.BIN at 0x900 | 24.19 | 2 |
| FB-493 | open | Milestone 958 Title/Save menu: TITLE.BIN at 0x26D0 | 23.12 | 1 |
| FB-494 | open | Milestone 958 Title/Save menu: SBUNKIMOVE.BIN at 0x5E0 | 22.77 | 11 |
| FB-495 | open | Milestone 958 Title/Save menu: SBUNKIMOVE.BIN at 0x900 | 22.76 | 5 |
| FB-496 | open | Milestone 958 restored session: SBUNKI.BIN at 0xCA8 | 21.86 | 1 |
| FB-497 | open | Milestone 958 restored session: ENTERMAP.BIN at 0x6E0 | 20.61 | 1 |
| FB-498 | open | Milestone 958 restored session: TOWN.BIN at 0xBAC | 19.13 | 1 |
| FB-499 | open | Milestone 958 restored session: TOWN.BIN at 0x1FD8 | 19.02 | 4 |
| FB-500 | open | Milestone 958 restored session: STUDIO.BIN at 0x10C0 | 18.52 | 1 |
| FB-501 | open | Milestone 958 restored session: TOWN.BIN at 0x1DE0 | 17.70 | 1 |
| FB-502 | open | Milestone 958 restored session: SC1150.BIN at 0x14B48 | 17.61 | 1 |
| FB-503 | open | Milestone 958 loading: private construction of the loaded session (SAVE.BIN at 0x2D28) | 22742.48 | 10 |
| FB-504 | open | Milestone 958 save command: longest held update | 32.00 | 2 |
| FB-505 | open | Milestone 958 closing: shared files at exit or return to the Title | 1225.50 | 4 |
| FB-506 | open | Milestone 960 restored session: SAVE.BIN at 0xB0C | 191.31 | 6 |
| FB-507 | open | Milestone 960 Title/Save menu: SAVE.BIN at 0xB0C | 178.28 | 15 |
| FB-508 | open | Milestone 960 Title/Save menu: TITLE.BIN at 0x41C | 59.34 | 9 |
| FB-509 | open | Milestone 960 restored session: FIELD.BIN at 0x5284 | 44.62 | 5 |
| FB-510 | open | Milestone 960 Title/Save menu: SAVE.BIN at 0x8138 | 32.36 | 84 |
| FB-511 | open | Milestone 960 restored session: ALLMAP.BIN at 0x1CB0 | 32.06 | 3 |
| FB-512 | open | Milestone 960 restored session: ENTERMAP.BIN at 0x6E0 | 28.75 | 5 |
| FB-513 | open | Milestone 960 restored session: SAVE.BIN at 0x8138 | 28.73 | 9 |
| FB-514 | open | Milestone 960 Title/Save menu: SBUNKIMOVE.BIN at 0x5E0 | 28.26 | 9 |
| FB-515 | open | Milestone 960 restored session: STUDIO.BIN at 0x10C0 | 27.10 | 7 |
| FB-516 | open | Milestone 960 restored session: TOWN.BIN at 0x1FD8 | 26.91 | 3 |
| FB-517 | open | Milestone 960 Title/Save menu: SBUNKIMOVE.BIN at 0x678 | 25.83 | 9 |
| FB-518 | open | Milestone 960 restored session: TOWN.BIN at 0xBAC | 25.76 | 7 |
| FB-519 | open | Milestone 960 restored session: SAVE.BIN at 0x33F0 | 24.36 | 1 |
| FB-520 | open | Milestone 960 restored session: SBUNKIMOVE.BIN at 0x5E0 | 22.62 | 2 |
| FB-521 | open | Milestone 960 restored session: SBUNKIMOVE.BIN at 0x900 | 22.15 | 2 |
| FB-522 | open | Milestone 960 restored session: TOWN.BIN at 0x1DE0 | 20.14 | 2 |
| FB-523 | open | Milestone 960 Title/Save menu: SBUNKI.BIN at 0xCA8 | 19.36 | 2 |
| FB-524 | open | Milestone 960 Title/Save menu: TITLE.BIN at 0x26D0 | 18.87 | 5 |
| FB-525 | open | Milestone 960 restored session: STUDIO5.BIN at 0x1C8 | 18.38 | 2 |
| FB-526 | open | Milestone 960 Title/Save menu: SBUNKIMOVE.BIN at 0x900 | 17.49 | 3 |
| FB-527 | open | Milestone 960 restored session: SBUNKI.BIN at 0xCA8 | 16.84 | 1 |
| FB-528 | open | Milestone 960 startup: LOGO.BIN at 0x28C | 157.25 | 50 |
| FB-529 | open | Milestone 960 startup: TITLE.BIN at 0x26D0 | 77.56 | 9 |
| FB-530 | open | Milestone 960 loading: private construction of the loaded session (SAVE.BIN at 0x2D28) | 20759.66 | 10 |
| FB-531 | open | Milestone 960 save command: longest held update | 31.90 | 2 |
| FB-532 | open | Milestone 960 closing: shared files at exit or return to the Title | 1047.30 | 4 |
| FB-533 | open | Milestone 963 restored session: SAVE.BIN at 0xB0C | 219.53 | 2 |
| FB-534 | open | Milestone 963 Title/Save menu: SAVE.BIN at 0xB0C | 156.48 | 6 |
| FB-535 | open | Milestone 963 restored session: FIELD.BIN at 0x5284 | 73.85 | 10 |
| FB-536 | open | Milestone 963 Title/Save menu: TITLE.BIN at 0x41C | 70.99 | 4 |
| FB-537 | open | Milestone 963 restored session: FELLOW.BIN at 0xEC0 | 48.05 | 10 |
| FB-538 | open | Milestone 963 Title/Save menu: SAVE.BIN at 0x8138 | 34.90 | 37 |
| FB-539 | open | Milestone 963 restored session: TOWN.BIN at 0xBAC | 34.47 | 2 |
| FB-540 | open | Milestone 963 restored session: SAVE.BIN at 0x8138 | 30.74 | 13 |
| FB-541 | open | Milestone 963 Title/Save menu: SBUNKIMOVE.BIN at 0x5E0 | 22.17 | 5 |
| FB-542 | open | Milestone 963 restored session: STUDIO5.BIN at 0x1C8 | 21.61 | 1 |
| FB-543 | open | Milestone 963 restored session: SBUNKIMOVE.BIN at 0x5E0 | 21.11 | 1 |
| FB-544 | open | Milestone 963 Title/Save menu: SBUNKIMOVE.BIN at 0x678 | 20.64 | 4 |
| FB-545 | open | Milestone 963 restored session: SBUNKIMOVE.BIN at 0x900 | 17.75 | 1 |
| FB-546 | open | Milestone 963 Title/Save menu: SBUNKIMOVE.BIN at 0x900 | 17.48 | 2 |
| FB-547 | open | Milestone 963 startup: LOGO.BIN at 0x28C | 129.95 | 14 |
| FB-548 | open | Milestone 963 startup: TITLE.BIN at 0x26D0 | 23.55 | 4 |
| FB-549 | open | Milestone 963 loading: private construction of the loaded session (SAVE.BIN at 0x2D28) | 7825.99 | 5 |
| FB-550 | open | Milestone 963 loading: private construction of the loaded session (SETTOOLLIST.BIN at 0xB78) | 18.92 | 1 |

## FB-001: TITLE entry pass: first SE and BGM loads (open)

**Where:** Unity canonical session driver, phase 4 (one pass: OP cleanup, root INIT, TITLE prefix to the authored 0x21C fade wait at offset 9936; 63 instructions). Once per session.

**Likely cause:** First-execution cost of the session's first sound loads inside the one immediate pass that native also runs immediately. Per-instruction attribution (Title535Q): 0xB4 first SE load 8.8 ms (protocol load 4.7 ms, of which DirectSound secondary buffer creation 1.2 ms and WAV initialize 1.3 ms; about 3.9 ms first-execution SE path) and 0xB9 first BGM 6.2 ms (load 1.9, start 2.5, PCM conversion 1.2). Falsified: codec transport latency, first-call JIT via PrepareMethod, GC during the pass; Debug code generation inconclusive.

**Likely solution:** Extend 535 eligible preparation to the TITLE script's literal 0xB4 SE operand: resolve and decode the WAV and create the DirectSound secondary buffer off-frame, adopt on exact identity match (fail closed to the live path otherwise). Pre-run the BGM start/conversion path once on a dry owner. Expected result: entry pass near 3-5 ms.

Registered failures: `442a1e06`, `163954a9`, `02e91b1e`, `a09065fc`, `98f9318a`, `f8911592`, `b9c1f83f`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionTitle535S | 18.369 | published 535 run |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionTitle535R | 17.776 |  |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionGamestart536A | 20.572 | pass 793, vm 18.01 ms, frame 2.55 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionGamestart536B | 19.877 | pass 797, vm 18.28 ms, frame 1.60 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionGamestart536C | 22.801 | pass 791, vm 21.04 ms, frame 1.75 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionTitle536 | 18.403 | pass 787, vm 16.79 ms, frame 1.61 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionGamestart536D | 17.565 | pass 791, vm 16.18 ms, frame 1.38 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionTitle536B | 17.594 | pass 794, vm 16.17 ms, frame 1.42 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionGamestart536E | 17.448 | pass 779, vm 16.12 ms, frame 1.33 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField537L | 17.383 | pass 793, vm 17.11 ms, frame 0.27 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField537 | 21.346 | pass 792, vm 21.05 ms, frame 0.29 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionGamestart537 | 18.427 | pass 792, vm 18.13 ms, frame 0.29 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionTitle537 | 19.258 | pass 792, vm 19.02 ms, frame 0.24 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 17.914 | pass 791, vm 17.64 ms, frame 0.27 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionTitle538 | 30.053 | pass 773, vm 29.85 ms, frame 0.20 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionGamestart538 | 18.604 | pass 790, vm 18.41 ms, frame 0.19 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField538 | 17.607 | pass 792, vm 17.35 ms, frame 0.25 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 25.111 | pass 808, vm 24.74 ms, frame 0.36 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 17.371 | pass 782, vm 17.11 ms, frame 0.26 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 18.213 | pass 796, vm 18.01 ms, frame 0.20 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 17.766 | pass 832, vm 17.52 ms, frame 0.24 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 24.722 | pass 837, vm 24.45 ms, frame 0.27 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 20.394 | pass 857, vm 20.06 ms, frame 0.32 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 20.863 | pass 832, vm 20.66 ms, frame 0.20 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 20.341 | pass 832, vm 20.14 ms, frame 0.20 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityB | 18.170 | pass 834, vm 17.96 ms, frame 0.20 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 17.492 | pass 832, vm 17.04 ms, frame 0.45 ms, gen0 GCs 0 |

## FB-002: LOGO modal movie single-pass spike (open)

**Where:** Unity canonical session driver, phase 1 (LOGO modal movie 17458 playing; caller parked at 0x20F offset 792). One pass per run at a varying position (passes 8-252), about 1 run in 3.

**Likely cause:** Leading hypothesis (CanonicalGameSessionHost.md, "isolated live-movie frame stalls"; not established): the main thread is descheduled for about one default Windows timer tick (15.6 ms) under CPU contention while the movie frame copy or publication runs; the attributed stalls sit in movie copy/publication (normally about 0.2 ms) and last 13.9-15.7 ms. Ruled out: bridge lock contention (frame bytes are read outside the lock). GC: none in the attributed probe samples; one Unity sample (Gamestart536C pass 430, 18.4 ms) coincided with a gen-0 collection.

**Likely solution:** First confirm descheduling: record per-frame main-thread CPU time (GetThreadTimes) next to wall time; a wall-minus-CPU gap of about 15 ms proves it. If confirmed, keep owned background work (codec worker starts, prepared-stream recording, asset-import workers) from overlapping modal movie playback, or run it at below-normal priority; if GC-related, avoid per-frame allocation in the movie publication path. Native picture cadence and draw decisions stay unchanged.

Registered failures: `0bf563be`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionTitle535R | 25.691 |  |
| registry | 27.360 | pass252, vm 26.41 ms |
| registry | 25.310 | pass218, render 19.14 ms |
| registry | 24.920 | pass250, movie publish 20.50 ms |
| registry | 23.290 | pass123, movie publish 14.8 ms |
| registry | 22.030 | pass8, vm 20.43 ms |
| registry | 17.560 | pass117, render 16.34 ms |
| registry | 16.920 | pass196, movie copy 9.6 ms, publish 5.0 ms |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionGamestart536C | 18.444 | pass 430, vm 17.55 ms, frame 0.90 ms, gen0 GCs 1 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField537 | 26.721 | pass 750, vm 26.70 ms, frame 0.02 ms, gen0 GCs 1 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 16.671 | pass 335, vm 15.91 ms, frame 0.57 ms, gen0 GCs 1 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 18.056 | pass 593, vm 18.04 ms, frame 0.02 ms, gen0 GCs 1 |
| Tools/Artifacts/CombatC3Animated/CodexCanonicalFrontend557C | 19.341 | pass 784, vm 0.80 ms, frame 18.54 ms, gen0 GCs 1 |
| Tools/Artifacts/CombatC3Animated/CodexCatalogInput560B | 21.010 | pass 413, vm 0.72 ms, frame 20.29 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexCatalogInput560B | 18.608 | pass 503, vm 2.32 ms, frame 16.29 ms, gen0 GCs 1 |
| Tools/Artifacts/CombatC3Animated/CodexCatalogInput560B | 21.165 | pass 557, vm 2.25 ms, frame 18.92 ms, gen0 GCs 1 |
| Tools/Artifacts/CombatC3Animated/CodexCatalogInput560B | 19.307 | pass 747, vm 0.70 ms, frame 18.60 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexAtomicBudget562UnityLogo | 18.515 | pass 545, vm 0.81 ms, frame 17.70 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap563Unity | 17.835 | pass 717, vm 2.74 ms, frame 15.09 ms, gen0 GCs 1 |

## FB-003: Legacy route final FIELD return and tutorial redraw (historical) (historical)

**Where:** Legacy GameSession route (C3 gameplay budget gate, Builds 90-110): final REWARD-to-FIELD return; tutorial SC4500 redraw (Build 90).

**Likely cause:** Final composition and interop cost on the legacy path (CombatC3Timing Build108/110 note). Not re-measured on the canonical native path, which supersedes it.

**Likely solution:** Re-measure when the canonical Unity driver reaches the FIELD return; ledger it there as a new entry if it recurs. No work on the superseded legacy path.

| Run | ms | Note |
|---|---|---|
| Build97 | 27.150 |  |
| Build97 | 25.332 |  |
| Build108 | 22.541 |  |
| Build108 | 21.780 |  |
| Build110 | 20.096 |  |
| Build110 | 17.192 |  |
| Build90 | 21.329 | tutorial SC4500 redraw |

## FB-004: Scenario-load boundary (SYSTEM4 0x13E0 preparation inside the pass) (open)

**Where:** The pass that reaches SYSTEM4 0x13E0 (loader 0040E6B0 parses the scheduled event scenario synchronously, as native does). The port then also prepares the scenario closure, text packets at the reachable font nodes, string banks and picture-routine images inside that pass.

**Likely cause:** Port-owned preparation work at the load call: native only parses the script there, while the port rasterizes text packets and decodes images for the whole scenario before the first instruction runs. Probe evidence: SC2000 897 ms, SC2500 35 ms (native-scenario506-preparation-timing.json). Treated as an isolated loading boundary under the workspace policy (measured, ledgered, not hard-gated).

**Likely solution:** Prepare the next scheduled scenario ahead of its load: the scenario id is a literal SCINIT event-table entry known before the call, so its closure, text and images can be prepared in the background (as 535 does for the TITLE music) and adopted at 0x13E0 on exact identity, falling back to the synchronous path otherwise. Then only the native parse remains in the pass.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/NativeSelect523With536Binary | 896.761 | probe, SC2000.BIN |
| Tools/Artifacts/CombatC3Animated/NativeSelect523With536Binary | 34.834 | probe, SC2500.BIN |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField537L | 1472.895 | pass 14128, vm 1467.36 ms, frame 5.48 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField537 | 1519.273 | pass 14137, vm 1513.92 ms, frame 5.35 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 1470.739 | pass 14126, vm 1466.87 ms, frame 3.87 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 75.718 | pass 15835, vm 71.91 ms, frame 3.80 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 409.717 | pass 17659, vm 406.12 ms, frame 3.59 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 206.047 | pass 18396, vm 202.19 ms, frame 3.85 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 423.893 | pass 21456, vm 419.15 ms, frame 4.74 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 152.392 | pass 26222, vm 148.52 ms, frame 3.87 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField538 | 1663.530 | pass 14144, vm 1659.81 ms, frame 3.71 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 1577.708 | pass 14196, vm 1573.23 ms, frame 4.47 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 72.659 | pass 15908, vm 69.51 ms, frame 3.14 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 428.881 | pass 17741, vm 425.50 ms, frame 3.38 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 192.206 | pass 18482, vm 188.71 ms, frame 3.49 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 457.560 | pass 21550, vm 454.02 ms, frame 3.53 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 19.654 | pass 25672, vm 15.13 ms, frame 35.50 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 188.120 | pass 26013, vm 184.29 ms, frame 3.83 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 1506.447 | pass 14165, vm 1503.00 ms, frame 3.44 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 112.845 | pass 15875, vm 108.48 ms, frame 4.36 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 407.864 | pass 17707, vm 403.96 ms, frame 3.90 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 167.905 | pass 18446, vm 164.31 ms, frame 3.59 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 436.950 | pass 21510, vm 433.43 ms, frame 3.51 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 199.334 | pass 26039, vm 195.41 ms, frame 3.92 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 1484.223 | pass 14329, vm 1480.90 ms, frame 3.32 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 73.817 | pass 16049, vm 70.35 ms, frame 3.46 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 398.837 | pass 17907, vm 395.72 ms, frame 3.12 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 170.341 | pass 18668, vm 166.13 ms, frame 4.21 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 415.498 | pass 21791, vm 411.66 ms, frame 3.83 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 173.242 | pass 26375, vm 169.07 ms, frame 4.17 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 1521.516 | pass 14324, vm 1517.89 ms, frame 3.63 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 71.207 | pass 16044, vm 67.84 ms, frame 3.37 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 403.995 | pass 17906, vm 400.46 ms, frame 3.53 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 177.666 | pass 18664, vm 174.23 ms, frame 3.43 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 423.772 | pass 21782, vm 420.01 ms, frame 3.76 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 29.983 | pass 25929, vm 25.31 ms, frame 18.26 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 196.851 | pass 26620, vm 193.09 ms, frame 3.76 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 3066.410 | pass 14319, vm 3063.07 ms, frame 3.34 ms, gen0 GCs 1 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 74.418 | pass 16035, vm 71.10 ms, frame 3.31 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 433.223 | pass 17892, vm 429.91 ms, frame 3.31 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 257.224 | pass 18656, vm 253.25 ms, frame 3.97 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 517.802 | pass 21789, vm 514.23 ms, frame 3.57 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 19.588 | pass 25930, vm 15.02 ms, frame 17.26 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 194.621 | pass 26615, vm 190.94 ms, frame 3.67 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 1791.704 | pass 14388, vm 1788.27 ms, frame 3.43 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 81.670 | pass 16107, vm 78.46 ms, frame 3.20 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 434.152 | pass 17966, vm 430.78 ms, frame 3.37 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 271.271 | pass 18734, vm 267.78 ms, frame 3.49 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 511.109 | pass 21882, vm 507.10 ms, frame 4.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 640.581 | pass 26030, vm 635.56 ms, frame 19.28 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 186.632 | pass 26465, vm 182.97 ms, frame 3.66 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 3149.436 | pass 14367, vm 3145.98 ms, frame 3.45 ms, gen0 GCs 1 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 75.008 | pass 16088, vm 71.58 ms, frame 3.43 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 420.274 | pass 17951, vm 416.87 ms, frame 3.40 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 255.827 | pass 18718, vm 252.22 ms, frame 3.61 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 481.701 | pass 21868, vm 478.24 ms, frame 3.46 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 197.646 | pass 26462, vm 194.11 ms, frame 3.53 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 1494.623 | pass 14364, vm 1491.00 ms, frame 3.62 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 84.949 | pass 16081, vm 81.53 ms, frame 3.42 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 479.618 | pass 17923, vm 476.28 ms, frame 3.33 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 175.240 | pass 18688, vm 171.48 ms, frame 3.75 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 438.465 | pass 21818, vm 434.17 ms, frame 4.29 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 227.822 | pass 26277, vm 224.07 ms, frame 3.75 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 1611.830 | pass 14341, vm 1608.41 ms, frame 3.41 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 87.556 | pass 16071, vm 84.35 ms, frame 3.20 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 459.539 | pass 17925, vm 456.21 ms, frame 3.33 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 365.536 | pass 18700, vm 361.86 ms, frame 3.67 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 513.927 | pass 21857, vm 510.07 ms, frame 3.85 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 640.821 | pass 25970, vm 635.34 ms, frame 5.47 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 226.808 | pass 26599, vm 223.15 ms, frame 3.66 ms, gen0 GCs 0 |

## FB-005: Scenario/FIELD frame composition (record matrix updates) (resolved)

**Where:** Range pass record draws in SC2000, FIELD and AIM frames (700-760 records per frame).

**Likely cause:** Measured (537F): the per-record composition matrix update cost 12-13 ms per SC2000 frame (about 17 us per record: five 4x4 single-precision products through non-inlined, domain-checked rounding helpers); sprite submit about 10 ms.

**Likely solution:** Done (537): content-addressed cache of the non-ambient composition (anchor + 48 prepared words -> matrix), bit-identical by construction and verified on every hit over the whole FIELD route (1,077,797 hits, Field537G). SC2000 frames dropped from 23-45 ms to below 16.67 ms.

Registered failures: `3f1f471df3b674d24307cbce`, `d46d1441c72f31630174279a`, `b38d7f7d8b3794b11720e2fb`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField537C | 44.500 | before: SC2000 frame |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField537F | 26.500 | before: SC2000 frame, composition 13.1 ms |

## FB-006: ENTERMAP map-entry pass (open)

**Where:** The ENTERMAP.BIN pass (script 17525) that builds the first map: 89,579 instructions to its wait at 0x6E0, including one in-pass 0x20C present of the new map (567 records).

**Likely cause:** Measured (537L): VM about 11 ms for the instructions and services, in-pass present about 13 ms (sprite submit 7-8 ms for 563 draws, composition 3 ms), frame 5.7 ms. Fixed on the way: first-use managed-pool texture uploads (preload, 537I) and a driver observer that disabled the native integer kernel (537L). 538: with sprite batching the pass measured 25.3-29.7 ms (538C/D). 539/540: the pass is the whole map initialization before ENTERMAP's 0x21C (89,579 instructions; ENTERMAP itself is about 60). Tap attribution with the integer kernel on (540C, 27.3 ms): record drawing 10.0 ms for 567 records (composition 3.1, sprite 4.9 of which coordinate transform 2.3 and native flush 1.8, matrix 1.4), then 0x20C present 6.2 incl. its records, 0x204 draw-string 2.4 (5 calls), 0x195 1.4 (2000 calls), 0x2DA 1.4, 0x132 1.2, 0x1CE 1.0, 0x222 0.9, 0x207 0.9, 0xB4 SE start 0.8, 0x22C 0.7 (each incl. the kernel instructions after it). Run-to-run spread on unchanged code 25.1-33.4 ms (539 regression run crossed the gate, failure 64f0795d).

**Likely solution:** 540 done: sprite coordinate transform reads its matrix once per call and reuses the hardware rcpss result for identical input bits (exact, 4096-case native oracle), transform 2.3 -> 1.5 ms, pass 24.5 ms in 540D. Next: composition cache key without hashing 51 words per record (record version stamp), cheaper Single domain checks in the transform, prepare the pass's SE (0xB4) like BGM, and glyph caching for 0x204.

Registered failures: `0390e2908e3cee5b3a75750a`, `70d8f7c144a99ad0794a21e2`, `0ea06b4e3ad28cec1624ef68`, `ecee1895953b07b3bcb1cd65`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField537L | 30.619 | pass 14081, vm 24.92 ms, frame 5.70 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField537 | 30.743 | pass 14091, vm 24.65 ms, frame 6.09 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 25.353 | pass 14080, vm 20.95 ms, frame 4.40 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField538 | 28.241 | pass 14098, vm 24.30 ms, frame 3.94 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 29.731 | pass 14151, vm 24.71 ms, frame 5.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 26.582 | pass 14118, vm 23.12 ms, frame 3.46 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 25.677 | pass 14279, vm 22.01 ms, frame 3.66 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 23.633 | pass 14274, vm 19.74 ms, frame 3.89 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 26.299 | pass 14269, vm 22.75 ms, frame 3.55 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 26.868 | pass 14338, vm 23.41 ms, frame 3.46 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 27.304 | pass 14317, vm 23.05 ms, frame 4.25 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 25.873 | pass 14314, vm 22.20 ms, frame 3.67 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 26.998 | pass 14291, vm 23.01 ms, frame 3.98 ms, gen0 GCs 0 |

## FB-007: Scenario frames: audio refill or just-written texture uploads (open)

**Where:** Single scenario passes (SC0000/SC2000) outside the map entry.

**Likely cause:** Two attributed kinds (537I): (a) a pass with no instructions but 22.7 ms VM time while 95 codec worker exchanges ran (a BGM refill decode overlapping or blocking the pass); (b) frames whose few draws cost about 260 us each right after their textures were written (glyph/text sources re-uploaded at first draw).

**Likely solution:** (a) Confirm whether the refill decode runs on the main thread or holds a lock the pass needs; move it fully to the sound event worker as native 48A570 does. (b) Preload a source right after its CPU write (same PreLoad warm-up, at write time instead of draw time).

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 17.695 | pass 1790, vm 17.48 ms, frame 0.21 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 17.455 | pass 14485, vm 0.38 ms, frame 17.07 ms, gen0 GCs 0 |

## FB-008: BTL entry: battle movie preparation inside the entering pass (loading boundary) (resolved)

**Where:** Phase 19, the pass whose BTL.BIN entry instruction runs the battle-entry preparation (Sys4CanonicalMovieStack.AttachBattleEntryPreparation): the 8 current-unit BTANINIT movie sources, one at a time, plus the battle BGM (G4FDC4) stream preparation.

**Likely cause:** Measured 538B-D: 13.8-15.3 s inside one pass, almost all of it the movie bridge helpers starting and decoding their first frames (probe 528: 120 ms to 2.06 s per source, 9.25 s total). Sources are prepared one at a time because 16 bridges together missed the 10 s first-frame deadline (528 Explore4).

**Likely solution:** Done (541): Sys4CanonicalMovieStack prepares battle movie sources through a bounded queue (3 sources in flight) and starts them speculatively from ObserveBattleCandidates (host, once per FIELD pass outside BTL; reads the CALCDMG-written globals only). BTL entry computes its own set, adopts the ready sources and waits for the rest as before. 541A: all 8 sources prepared ahead, entry wait 2 ms (was 13.8-15.3 s); the entry pass no longer exceeds 16.67 ms. Open: unused speculative pools are kept until session retirement (no per-source retirement API yet).

Registered failures: `9ccb2ffb2078bddc71c9ca39`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 15295.303 | pass 25555, vm 15290.33 ms, frame 4.97 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle541A | 2.000 | BTL entry movie wait after speculative preparation (8/8 prepared ahead) |

## FB-009: FIELD passes that present several frames (move/scroll and enemy-phase loops) (open)

**Where:** Phase 19, FIELD.BIN passes stopping at 0x21C@0x1C640/0x14DF0 (and 0x25@0x31890) during player moves and the enemy phase: 42k-79k instructions and 4-7 presents per pass, 1,100-1,974 record draws.

**Likely cause:** Measured 538C/D: 23-46 ms per pass, but the longest displayed frame inside a pass is 6.6-12.9 ms (every displayed frame below the 16.67 ms target). Per displayed frame the cost is the record dispatch (~15 us per record: composition 4 us, sprite submit, clip/matrix) for a full map redraw of about 280 records. Before batching (538B) each sprite packet cost about 8 us in a separate native call (device state-block capture/apply).

**Likely solution:** Done (538): consecutive same-state sprite packets are submitted as one native call (4.08M packets in 687k calls; probe 528 route equivalent incl. presented-frame hashes). Next: cheaper per-record dispatch (cache the composition key per record version instead of hashing 51 words; skip unchanged records' clip/matrix work), which would also lower the pass totals.

Registered failures: `9ccb2ffb2078bddc71c9ca39`, `d2648af634bfa4aa5800fdcd`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 19.446 | pass 15825, vm 19.44 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 41.137 | pass 17396, vm 36.98 ms, frame 4.16 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 22.907 | pass 17416, vm 18.85 ms, frame 4.05 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 44.460 | pass 17491, vm 39.89 ms, frame 4.56 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 24.703 | pass 17511, vm 20.88 ms, frame 3.82 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 38.233 | pass 18044, vm 34.26 ms, frame 3.97 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 27.236 | pass 18064, vm 22.91 ms, frame 4.32 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 37.944 | pass 18103, vm 33.61 ms, frame 4.33 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 28.278 | pass 18142, vm 24.30 ms, frame 3.98 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 19.921 | pass 18386, vm 19.91 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 39.480 | pass 19183, vm 35.11 ms, frame 4.36 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 23.804 | pass 19222, vm 19.32 ms, frame 4.48 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 45.688 | pass 19436, vm 41.35 ms, frame 4.33 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 22.863 | pass 19475, vm 18.76 ms, frame 4.10 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 41.777 | pass 20032, vm 37.50 ms, frame 4.27 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 28.488 | pass 20071, vm 24.06 ms, frame 4.43 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 38.598 | pass 20121, vm 34.53 ms, frame 4.07 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 25.146 | pass 20180, vm 20.68 ms, frame 4.46 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 40.330 | pass 27282, vm 35.99 ms, frame 4.33 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 23.035 | pass 27341, vm 18.63 ms, frame 4.40 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 40.476 | pass 17476, vm 36.35 ms, frame 4.12 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 22.034 | pass 17496, vm 17.36 ms, frame 4.67 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 40.892 | pass 17574, vm 36.90 ms, frame 3.99 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 24.079 | pass 17594, vm 20.61 ms, frame 3.46 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 37.074 | pass 18126, vm 32.89 ms, frame 4.18 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 24.207 | pass 18146, vm 20.62 ms, frame 3.58 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 36.042 | pass 18186, vm 32.14 ms, frame 3.90 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 26.118 | pass 18226, vm 21.33 ms, frame 4.79 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 16.691 | pass 18472, vm 16.69 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 35.700 | pass 19268, vm 31.73 ms, frame 3.97 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 21.923 | pass 19307, vm 17.95 ms, frame 3.97 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 41.140 | pass 19524, vm 37.23 ms, frame 3.91 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 30.109 | pass 19565, vm 25.33 ms, frame 4.78 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 37.945 | pass 20123, vm 33.86 ms, frame 4.08 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 27.364 | pass 20162, vm 23.22 ms, frame 4.14 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 35.430 | pass 20212, vm 31.55 ms, frame 3.88 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 21.588 | pass 20272, vm 17.50 ms, frame 4.09 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 39.066 | pass 27075, vm 35.12 ms, frame 3.94 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 21.655 | pass 27134, vm 17.95 ms, frame 3.70 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 42.617 | pass 17444, vm 38.19 ms, frame 4.42 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 21.164 | pass 17464, vm 17.17 ms, frame 3.99 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 43.747 | pass 17540, vm 39.38 ms, frame 4.37 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 25.195 | pass 17560, vm 21.47 ms, frame 3.72 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 36.931 | pass 18093, vm 33.30 ms, frame 3.62 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 27.210 | pass 18113, vm 23.41 ms, frame 3.80 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 36.197 | pass 18151, vm 31.89 ms, frame 4.30 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 24.338 | pass 18190, vm 20.60 ms, frame 3.74 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 18.665 | pass 18436, vm 18.66 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 36.362 | pass 19232, vm 32.51 ms, frame 3.85 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 23.148 | pass 19271, vm 19.09 ms, frame 4.06 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 40.812 | pass 19487, vm 37.16 ms, frame 3.65 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 22.199 | pass 19527, vm 18.49 ms, frame 3.71 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 38.703 | pass 20081, vm 35.06 ms, frame 3.64 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 28.163 | pass 20120, vm 24.20 ms, frame 3.96 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 36.293 | pass 20170, vm 32.34 ms, frame 3.95 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 22.325 | pass 20229, vm 18.55 ms, frame 3.77 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 39.726 | pass 27103, vm 35.81 ms, frame 3.91 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 20.989 | pass 27162, vm 16.95 ms, frame 4.04 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 42.093 | pass 17628, vm 38.27 ms, frame 3.82 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 21.550 | pass 17650, vm 17.55 ms, frame 4.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 41.777 | pass 17732, vm 38.17 ms, frame 3.61 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 23.936 | pass 17754, vm 20.05 ms, frame 3.88 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 38.065 | pass 18299, vm 34.36 ms, frame 3.70 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 24.939 | pass 18321, vm 20.76 ms, frame 4.17 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 36.306 | pass 18362, vm 32.62 ms, frame 3.68 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 25.046 | pass 18404, vm 21.16 ms, frame 3.88 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 35.764 | pass 19456, vm 31.73 ms, frame 4.03 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 20.948 | pass 19498, vm 17.03 ms, frame 3.92 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 39.384 | pass 19721, vm 35.60 ms, frame 3.78 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 21.640 | pass 19764, vm 17.56 ms, frame 4.08 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 37.269 | pass 20333, vm 33.30 ms, frame 3.97 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 24.898 | pass 20375, vm 20.86 ms, frame 4.03 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 36.886 | pass 20430, vm 33.19 ms, frame 3.69 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 21.872 | pass 20493, vm 17.75 ms, frame 4.12 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 40.059 | pass 27442, vm 36.32 ms, frame 3.74 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 20.996 | pass 27506, vm 16.61 ms, frame 4.38 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 16.681 | pass 16034, vm 16.68 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 38.547 | pass 17624, vm 34.45 ms, frame 4.09 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 21.192 | pass 17646, vm 17.62 ms, frame 3.56 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 38.406 | pass 17730, vm 34.68 ms, frame 3.72 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 25.312 | pass 17752, vm 21.71 ms, frame 3.60 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 36.383 | pass 18297, vm 32.73 ms, frame 3.65 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 24.629 | pass 18318, vm 21.01 ms, frame 3.62 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 34.359 | pass 18359, vm 30.81 ms, frame 3.54 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 24.744 | pass 18401, vm 21.08 ms, frame 3.66 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 17.036 | pass 18654, vm 17.02 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 36.044 | pass 19453, vm 31.63 ms, frame 4.41 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 20.980 | pass 19495, vm 16.91 ms, frame 4.07 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 39.614 | pass 19715, vm 35.88 ms, frame 3.73 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 21.817 | pass 19758, vm 17.43 ms, frame 4.38 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 37.678 | pass 20327, vm 33.64 ms, frame 4.04 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 25.774 | pass 20369, vm 22.00 ms, frame 3.77 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 36.276 | pass 20423, vm 31.90 ms, frame 4.37 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 21.488 | pass 20486, vm 17.73 ms, frame 3.76 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 39.599 | pass 27688, vm 35.56 ms, frame 4.03 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 20.712 | pass 27752, vm 17.04 ms, frame 3.67 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 43.790 | pass 17612, vm 39.86 ms, frame 3.92 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 22.425 | pass 17634, vm 18.25 ms, frame 4.17 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 38.644 | pass 17716, vm 35.00 ms, frame 3.64 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 27.069 | pass 17738, vm 22.91 ms, frame 4.16 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 37.763 | pass 18282, vm 33.90 ms, frame 3.86 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 27.224 | pass 18304, vm 23.47 ms, frame 3.75 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 34.385 | pass 18346, vm 30.39 ms, frame 3.99 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 24.388 | pass 18388, vm 20.75 ms, frame 3.64 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 19.868 | pass 18646, vm 19.86 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 36.853 | pass 19446, vm 32.64 ms, frame 4.21 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 23.337 | pass 19488, vm 19.08 ms, frame 4.25 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 40.156 | pass 19713, vm 36.33 ms, frame 3.83 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 21.448 | pass 19756, vm 17.56 ms, frame 3.88 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 38.348 | pass 20328, vm 34.26 ms, frame 4.09 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 24.320 | pass 20371, vm 20.56 ms, frame 3.76 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 35.176 | pass 20425, vm 31.19 ms, frame 3.99 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 21.383 | pass 20488, vm 17.47 ms, frame 3.91 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 37.461 | pass 27683, vm 33.31 ms, frame 4.14 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 21.286 | pass 27746, vm 17.22 ms, frame 4.07 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 43.152 | pass 17685, vm 39.30 ms, frame 3.85 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 24.075 | pass 17707, vm 20.09 ms, frame 3.98 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 40.666 | pass 17791, vm 36.97 ms, frame 3.69 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 25.774 | pass 17813, vm 21.69 ms, frame 4.08 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 39.110 | pass 18359, vm 35.51 ms, frame 3.60 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 26.916 | pass 18381, vm 23.20 ms, frame 3.71 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 19.195 | pass 18399, vm 14.71 ms, frame 4.48 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 38.710 | pass 18423, vm 34.98 ms, frame 3.73 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 25.304 | pass 18466, vm 21.74 ms, frame 3.56 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 17.042 | pass 18724, vm 17.04 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 35.613 | pass 19524, vm 31.80 ms, frame 3.81 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 22.807 | pass 19566, vm 17.86 ms, frame 4.95 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 43.827 | pass 19790, vm 40.20 ms, frame 3.62 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 22.260 | pass 19833, vm 18.02 ms, frame 4.24 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 17.611 | pass 19985, vm 7.95 ms, frame 9.65 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 37.851 | pass 20414, vm 33.73 ms, frame 4.12 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 26.732 | pass 20456, vm 22.65 ms, frame 4.08 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 36.175 | pass 20510, vm 32.20 ms, frame 3.97 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 23.876 | pass 20573, vm 19.38 ms, frame 4.49 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 40.162 | pass 27532, vm 35.85 ms, frame 4.31 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 21.608 | pass 27596, vm 17.82 ms, frame 3.78 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 40.317 | pass 17669, vm 36.62 ms, frame 3.69 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 22.401 | pass 17691, vm 18.76 ms, frame 3.64 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 42.918 | pass 17773, vm 39.18 ms, frame 3.74 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 24.652 | pass 17795, vm 21.07 ms, frame 3.58 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 45.421 | pass 18344, vm 41.10 ms, frame 4.32 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 24.800 | pass 18366, vm 21.07 ms, frame 3.73 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 34.459 | pass 18409, vm 30.69 ms, frame 3.76 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 24.921 | pass 18451, vm 21.15 ms, frame 3.76 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 17.655 | pass 18708, vm 17.65 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 38.499 | pass 19508, vm 34.58 ms, frame 3.91 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 22.485 | pass 19551, vm 18.11 ms, frame 4.37 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 44.176 | pass 19775, vm 40.31 ms, frame 3.86 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 22.635 | pass 19818, vm 18.73 ms, frame 3.91 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 38.466 | pass 20397, vm 34.60 ms, frame 3.86 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 26.866 | pass 20440, vm 23.17 ms, frame 3.69 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 35.747 | pass 20495, vm 31.54 ms, frame 4.21 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 19.828 | pass 20531, vm 0.05 ms, frame 19.77 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 19.095 | pass 20544, vm 0.06 ms, frame 19.03 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 22.924 | pass 20558, vm 18.84 ms, frame 4.08 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 37.667 | pass 27531, vm 33.47 ms, frame 4.19 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 21.534 | pass 27595, vm 17.55 ms, frame 3.98 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 39.550 | pass 17641, vm 35.21 ms, frame 4.34 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 21.961 | pass 17663, vm 18.17 ms, frame 3.78 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 41.507 | pass 17746, vm 37.38 ms, frame 4.13 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 24.930 | pass 17768, vm 21.03 ms, frame 3.90 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 38.255 | pass 18314, vm 34.07 ms, frame 4.18 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 26.516 | pass 18336, vm 22.12 ms, frame 4.39 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 35.479 | pass 18377, vm 31.55 ms, frame 3.93 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 24.851 | pass 18419, vm 21.24 ms, frame 3.61 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 16.903 | pass 18678, vm 16.90 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 40.926 | pass 19477, vm 36.52 ms, frame 4.40 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 22.771 | pass 19520, vm 18.87 ms, frame 3.89 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 40.887 | pass 19746, vm 37.14 ms, frame 3.74 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 22.227 | pass 19789, vm 17.93 ms, frame 4.29 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 39.148 | pass 20361, vm 35.06 ms, frame 4.08 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 25.168 | pass 20403, vm 20.78 ms, frame 4.38 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 39.686 | pass 20458, vm 35.58 ms, frame 4.10 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 21.020 | pass 20522, vm 17.25 ms, frame 3.77 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 16.951 | pass 20560, vm 12.26 ms, frame 4.69 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 36.841 | pass 27346, vm 33.04 ms, frame 3.80 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 22.208 | pass 27409, vm 18.41 ms, frame 3.79 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 20.383 | pass 16061, vm 20.37 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 41.551 | pass 17639, vm 37.37 ms, frame 4.18 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 21.477 | pass 17661, vm 17.50 ms, frame 3.97 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 39.431 | pass 17744, vm 35.49 ms, frame 3.94 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 24.755 | pass 17766, vm 21.06 ms, frame 3.69 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 38.103 | pass 18318, vm 33.59 ms, frame 4.51 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 25.487 | pass 18339, vm 21.87 ms, frame 3.62 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 36.704 | pass 18381, vm 32.51 ms, frame 4.19 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 24.800 | pass 18423, vm 21.12 ms, frame 3.68 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 20.412 | pass 18690, vm 20.41 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 46.098 | pass 19491, vm 42.25 ms, frame 3.84 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 17.235 | pass 19511, vm 0.13 ms, frame 17.11 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 32.761 | pass 19534, vm 28.79 ms, frame 3.97 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 37.243 | pass 19573, vm 33.40 ms, frame 3.84 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 54.993 | pass 19765, vm 51.20 ms, frame 3.79 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 31.512 | pass 19808, vm 27.51 ms, frame 4.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 20.877 | pass 19847, vm 17.25 ms, frame 3.62 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 17.913 | pass 19920, vm 13.43 ms, frame 4.48 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 36.865 | pass 20391, vm 32.74 ms, frame 4.12 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 24.820 | pass 20432, vm 20.77 ms, frame 4.05 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 36.372 | pass 20489, vm 32.16 ms, frame 4.21 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 22.253 | pass 20552, vm 18.21 ms, frame 4.04 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 44.181 | pass 27668, vm 39.28 ms, frame 4.90 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 22.491 | pass 27732, vm 18.15 ms, frame 4.34 ms, gen0 GCs 0 |

## FB-010: Scenario text-reveal frames (0x6E timed text) with large sprites (open)

**Where:** Phase 19 scenario passes with no instructions at a timed-text 0x6E wait (SC4000 0x3FE0/0x44E8, SC4500 0x30E4): one present, 250-338 records.

**Likely cause:** Measured 538D: 16.4-21.6 ms; the native sprite submit is 4.0-7.3 ms for about 52 calls (80-140 us per call, against about 10 us elsewhere), so the time is in the device: likely first draws of large, just-written scenario sources (texture upload at first use, as FB-007b) or fill rate of full-screen layers. 570C three D5 intervals include recorded timed-branch sleep requests33/25/26ms while historical sleepTicks counters are not connected to the shared timing host. Requested duration is not measured sleep wall time. Raw failed gates remain failed; correct telemetry needs separate evidence, never silent subtraction/acceptance.

**Likely solution:** Attribute with a GPU timestamp query per call; if it is first-use upload, PreLoad sources after their CPU write (FB-007b); if it is fill, nothing to remove (native draws the same layers).

Registered failures: `b967990128dc831b0c372eb9`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 21.608 | pass 22279, vm 0.06 ms, frame 21.55 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 21.439 | pass 22509, vm 0.05 ms, frame 21.39 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 16.973 | pass 22510, vm 0.11 ms, frame 16.86 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 17.562 | pass 26449, vm 0.11 ms, frame 17.45 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 26.006 | pass 16281, vm 22.74 ms, frame 3.26 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 16.954 | pass 17359, vm 12.80 ms, frame 3.93 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 25.335 | pass 17392, vm 21.64 ms, frame 3.67 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 22.608 | pass 17415, vm 19.05 ms, frame 3.56 ms, gen0 GCs 1 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 27.313 | pass 23783, vm 0.09 ms, frame 27.22 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 26.136 | pass 21633, vm 0.10 ms, frame 26.03 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 22.553 | pass 23613, vm 0.11 ms, frame 22.44 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 17.301 | pass 22251, vm 11.87 ms, frame 5.43 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 23.021 | pass 17325, vm 0.05 ms, frame 22.97 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 17.310 | pass 16356, vm 17.26 ms, frame 0.04 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 17.697 | pass 16374, vm 17.67 ms, frame 0.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 19.562 | pass 16416, vm 19.53 ms, frame 0.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 17.872 | pass 19239, vm 14.21 ms, frame 3.66 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 23.717 | pass 20268, vm 18.84 ms, frame 4.45 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 17.985 | pass 22145, vm 17.94 ms, frame 0.04 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 24.039 | pass 22205, vm 24.01 ms, frame 0.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 26.584 | pass 24051, vm 26.56 ms, frame 0.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 25.500 | pass 24112, vm 25.48 ms, frame 0.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 18.625 | pass 24141, vm 18.60 ms, frame 0.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 18.714 | pass 25699, vm 18.69 ms, frame 0.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 16.721 | pass 25701, vm 16.70 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 19.286 | pass 25739, vm 19.27 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 32.855 | pass 26092, vm 32.83 ms, frame 0.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 26.015 | pass 26200, vm 25.99 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 26.898 | pass 26313, vm 26.88 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 52.428 | pass 26438, vm 52.41 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 31.183 | pass 26439, vm 31.12 ms, frame 0.05 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 29.709 | pass 26440, vm 29.67 ms, frame 0.03 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 30.772 | pass 26441, vm 30.75 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 30.658 | pass 26442, vm 30.64 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 30.460 | pass 26443, vm 30.44 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 31.961 | pass 26444, vm 31.91 ms, frame 0.04 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 45.492 | pass 26445, vm 45.46 ms, frame 0.03 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 30.830 | pass 26446, vm 30.77 ms, frame 0.04 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 31.203 | pass 26447, vm 31.17 ms, frame 0.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 30.155 | pass 26448, vm 30.14 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 30.557 | pass 26449, vm 30.53 ms, frame 0.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 30.355 | pass 26450, vm 30.34 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 31.002 | pass 26451, vm 30.99 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 30.544 | pass 26452, vm 30.53 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 31.700 | pass 26453, vm 31.68 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 46.290 | pass 26454, vm 46.27 ms, frame 0.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 31.233 | pass 26455, vm 31.21 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 30.165 | pass 26456, vm 30.14 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 31.260 | pass 26457, vm 31.22 ms, frame 0.04 ms, gen0 GCs 0 |

## FB-011: MES.BIN message box opening frame (open)

**Where:** Phase 19, MES.BIN (script 13375) pass at 0x21C@0x13F0 that lays out the message box: 36k instructions, 2 presents, 515 glyph writes.

**Likely cause:** Measured 538D: 17.3 ms for the pass, longest displayed frame 12.4 ms (below the target); the pass cost is VM work and 515 glyph source writes.

**Likely solution:** None needed for the displayed frames; the pass total falls with cheaper glyph writes (batch glyph writes per source).

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 17.284 | pass 18232, vm 13.00 ms, frame 4.28 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 16.958 | pass 18318, vm 12.98 ms, frame 3.97 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 18.265 | pass 18282, vm 13.80 ms, frame 4.45 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 16.818 | pass 18499, vm 12.83 ms, frame 3.99 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 16.752 | pass 18484, vm 11.68 ms, frame 5.06 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 17.967 | pass 18563, vm 13.18 ms, frame 4.79 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 18.861 | pass 18515, vm 14.85 ms, frame 4.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 16.954 | pass 18522, vm 12.44 ms, frame 4.51 ms, gen0 GCs 0 |

## FB-012: Battle exchange start: no presented frame while two movie Runs are acknowledged (open)

**Where:** Phase 19, BTL.BIN at each exchange start (0xD5 wait at 0xF288 entered): the setup pass (about 32k instructions, 0x236 Runs of the zero-delay movie sources) followed by 22-25 blocked host passes waiting for the helper acknowledgments (movie-host-work); no pass presents in between.

**Likely cause:** Measured 539F (presentation capture): 155-186 ms between presented frames at the first and third exchange starts; movie_timing run_worker_ms 29-50 ms per Run, two zero-delay Runs per exchange acknowledged one after the other, plus the setup pass. Native Run also blocks its host before the next pass, but the native recording shows no frame step above about 33 ms there, so the port cost is the helper round trip (IPC plus DirectShow Run on the prepared graph). Not counted by the per-pass hard gate (blocked host passes present nothing and are not frames). 541 read-only review: the runtime bridge and the graph worker are event-driven (condition variables, no Sleep(1) polling at runtime); run_worker_ms is measured inside the helper from request pop to reply publish and covers IMediaControl::Run on the graph thread plus the reply's GetCurrent/GetStop/GetRate. Native also calls Run synchronously on its own graph, so part of this cost may be native-equivalent; the reply protocol does not yet carry runMs separately. 2026-10-15 C020 source review (Doc/AgentCoordination/codex-c020-movie-ack-source-review-20261015.md) distinguishes current canonical command13 from legacy command3: canonical native-wait Start selects RunNativeAsync/13, whose worker path deliberately skips those three post-command queries. Helper172 worker/queue/runtime-bridge source identities match. Run/mute remain measured internally but not transported separately; actual current acknowledgement split remains unknown. Do not attribute command13 cost to the skipped queries.

**Likely solution:** First split the measurement: send the worker's runMs (already measured in MovieControlReply) and the post-query times through the KMB4 reply, then compare with the native frame step at exchange starts (the reference shows no step above about 33 ms). If Run itself dominates, look at the graph clock/audio renderer start; if the queries do, drop the diagnostic ones the native 0x236 sequence does not make.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/UnityBattleCapture539F | 155.000 | first exchange start: present-to-present interval (setup pass + 22 blocked passes) |
| Tools/Artifacts/CombatC3Animated/UnityBattleCapture539F | 186.000 | third exchange start: present-to-present interval (setup pass + 24 blocked passes) |

## FB-013: TITLE release pass with a sound-effect start (open)

**Where:** Phase 10, TITLE (script 17738) release pass stopping at 0x25@0xAC8 (1,093 instructions, 3 presents): label_327 -> GAMESTART prologue -> cross-fade start, with the selection SE start.

**Likely cause:** Measured 543C (first and only occurrence in eight runs on unchanged code): the pass starts a sound effect through the shared Sound owner: resolve 2.5 ms (the SE bytes read from disk inside the frame), load 3.3 ms, start 2.4 ms, DirectSound buffer preparation 2.2 ms; GC 0. Earlier runs found the bytes in the OS file cache. Pass 23.3 ms, longest displayed frame 16.5 ms.

**Likely solution:** 543: literal 0xB4 sound-effect operands of TITLE, the script closure, SC0000 and the route scenarios are read at setup and served from the PCM catalog (RetainResource), removing the disk read. Remaining: per-start load/start/buffer preparation (2-5 ms), a candidate for prepared SE channel buffers.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattleCancel543C | 23.274 | pass; displayed 16.457 ms |

## FB-014: GAMESTART Start release pass with a sound-effect start (open)

**Where:** Phase 15, GAMESTART Start release pass stopping at 0x24@0x67AC (47 instructions, 1 present): Start item release, SE start, white fade begin.

**Likely cause:** Measured 543C (first and only occurrence in eight runs on unchanged code): the pass starts a sound effect through the shared Sound owner: resolve 7.1 ms (the SE bytes read from disk inside the frame), load 4.9 ms, start 4.4 ms, DirectSound buffer preparation 4.0 ms; GC 0. Earlier runs found the bytes in the OS file cache. Pass 19.8 ms, longest displayed frame 19.0 ms.

**Likely solution:** 543: literal 0xB4 sound-effect operands of TITLE, the script closure, SC0000 and the route scenarios are read at setup and served from the PCM catalog (RetainResource), removing the disk read. Remaining: per-start load/start/buffer preparation (2-5 ms), a candidate for prepared SE channel buffers.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattleCancel543C | 19.842 | pass; displayed 19.048 ms |

## FB-015: BTL intro active frame with sound-load stall (open)

**Where:** 548C pass25992: BTL stop0x21C@0x49E8, one present,1438instructions, noGC, not a loading boundary. Displayed86.5473ms; VM80.4273ms, soundload69.2009ms,222codec exchanges, main-threadCPU26.564ms.

**Likely cause:** Sound load dominates the recorded active pass; exact source, cache/adoption path, worker versus main-thread and concurrent scheduling cause remain unknown. This is separate from movie Run acknowledgment FB-012; do not infer shared cause or blame the telemetry merely from temporal proximity.

**Likely solution:** Inspect the existing prepared-source adoption and per-operation codec/source identity for this pass. Reuse frozen548 evidence and identify the actual sound operation before changing readiness or rerunning a full route. Preserve immediate publication and native order; no relabeling as loading.

Registered failures: `59dd9b0bb23a1e4217cfb71a`, `b967990128dc831b0c372eb9`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 86.612 | pass 25992, vm 80.43 ms, frame 14.60 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 43.288 | pass 26034, vm 37.86 ms, frame 5.42 ms, gen0 GCs 0 |

## FB-016: Active route 1.37second wall stall with global codec activity (open)

**Where:** Unity phase19, script17535, stopC8@0x58C; failed pass20629. The stop is not proven to be the cause.

**Likely cause:** Unknown.1372.5894ms active work interval,21.185ms main-thread CPU,613global codec exchanges,one gen0GC. Concurrent codec activity does not prove main-thread codec blocking; same-pass SE020 load0.4818ms is small. Background BGM014 was last loaded well before this pass. Do not infer descheduling, GC, refill or common cause with548.

**Likely solution:** Bounded focused in-memory codec/refill and muted Sound/SE heartbeat fixtures with per-operation wall/CPU/counter evidence; retain nonreproduction and any recurring stalls. No full battle replay solely to optimize timing. Continue canonical GameSession integration with release/acceptance gates open.

Registered failures: `b514c6f31e2fa36792eb4774`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 1372.589 | pass 20629, vm 1372.57 ms, frame 0.01 ms, gen0 GCs 1 |

## FB-017: Opening wait publication above target (open)

**Where:** 557C short GameSession LOGO opening, phase0/script17731/21C@28C: three active passes18.8612/24.9453/20.5716ms with new full Unity backbuffer publication included.

**Likely cause:** Unknown complete cause. Added real D3D readback/row conversion/Unity upload is included in active work. Raster reads4.7/5.1/6.3ms in the three samples; main-thread CPU3.864/3.835/6.006ms. Remaining wall delay is not isolated. No proven common cause with prior LOGO/battle stalls.

**Likely solution:** Keep target overruns recorded and account full frontend publication through focused fixtures. Before representative production acceptance measure publication components and actual visible Unity frame boundaries. Do not change native intervals or rerun full battle for isolated timing optimization.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/CodexCanonicalFrontend557C | 18.861 | pass 235, vm 0.10 ms, frame 18.76 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexCanonicalFrontend557C | 24.945 | pass 254, vm 0.03 ms, frame 24.91 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexCanonicalFrontend557C | 20.572 | pass 268, vm 0.08 ms, frame 20.49 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexCatalogInput560B | 19.244 | pass 263, vm 0.04 ms, frame 19.21 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexAtomicBudget562UnityLogo | 28.530 | pass 51, vm 0.03 ms, frame 28.50 ms, gen0 GCs 0 |

## FB-018: Shared bootstrap first complete Unity publication (open)

**Where:** 564 actual engine Update1, LOGO script17731 stop652 opcode0x21C; full Tick/native composition/Present/capture/upload. First complete publication only, not representative sustained gameplay.575shared runtime factory/activation reaches the same first-publication boundary with one observed actual Update;98.6703ms rawFAIL retained.

**Likely cause:** Unknown.565reproduces first publication93.5904ms: GameSession/VM69.4624ms, native frame/publication24.1262ms including capture11.5563ms and upload1.3768ms. VM dominates; no instruction/JIT/GC/explicit-wait causal attribution. FirstUpdate96.1789ms564remains failed. No link to553F/FB016 is established.575VM74.9171/frame23.7517ms; recurring boundary symptom, not a proven common cause. No timing-only replay.

**Likely solution:** Use one focused first-publication fixture with phase timing to isolate VM, native composition/Present, capture and Unity upload. Move only proven eligible preparation to loading; preserve complete immediate publication and native state/timing.Continue frontend functional integration with this gate open; reserve one focused cause-directed fixture for a demonstrated change or mandatory acceptance, not repeated unchanged route intervals.

Registered failures: `3abab3fce3e48b069f9dfbda`, `77876b36539cf03c9328fd41`, `f1d74da248a270d2bfb38024`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/CodexBootstrap564UnityA | 96.179 | Update1, script17731, offset652, opcode21C; complete active Update, no diagnostic subtraction |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap565UnityA | 93.590 | Update1 script17731@652; VM69.4624ms frame24.1262ms capture11.5563ms upload1.3768ms nativePresent0.3934ms; hard FAIL |
| Tools/Artifacts/CombatC3Animated/CodexUnityBootstrap575UnityA | 98.670 | 575new shared runtime factory/activation Update1 LOGO17731@652; VM74.9171/frame23.7517ms, complete observation/input/publication. Raw hardFAIL; no diagnostic subtraction or proven common cause. |

## FB-019: Shared bootstrap SC0000 recurring BGM start intervals143–146ms (open)

**Where:** 570C phase17/script109, passes1745/3377/10305; stop offsets are not proven causes. Recorded same-pass BGM IDs5/3/14, no recorded sleep requests.

**Likely cause:** Not proved. Three intervals143.55–146.12ms, Sound start119.42–121.77ms, mainCPU24.89–27.74ms, GC0; old controller prepared literal SC0000 loop1 BGM, shared bootstrap currently prepares TITLE only. Missing eligible preparation is a source-backed hypothesis, not proof of whole interval causation or relationship to553F.

**Likely solution:** Reuse established literal music preparation and exact completion/identity adoption at legal cold/admitted scenario loading boundaries. Focused muted Sound fixtures and live journal/counter audit before any necessary broad integration. Preserve all raw failed samples; no full battle retiming loop.

Registered failures: `b967990128dc831b0c372eb9`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 146.120 | pass 1745, vm 145.94 ms, frame 0.18 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 144.430 | pass 3377, vm 144.19 ms, frame 0.23 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 143.547 | pass 10305, vm 142.89 ms, frame 0.66 ms, gen0 GCs 0 |

## FB-020: Shared bootstrap GAMESTART cross-fade interval above target (open)

**Where:** 570C pass937/phase11 GAMESTART0x25cross-fade;18.164ms pass,17.989ms longest displayed interval.

**Likely cause:** Unknown. One observed above-target cross-fade interval; source/trace and VM/frame split retained. No inferred relation to BGM start or1.37secondoutlier.

**Likely solution:** Keep the above-target sample and cross-fade/native timing gate open. Focused shared-clock attribution and production publication work, no full battle interval-tuning loop.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 18.164 | pass 937, vm 18.14 ms, frame 0.01 ms, gen0 GCs 0 |

## FB-021: Guarded FirstBattle actual Unity view publication updates (open)

**Where:** 572FirstBattle-profile actual engine Update to safe TITLE idle/item0hover. Observed updates1/1496/2980; first84.8715ms FAIL33. Fixture polls LastTick; absence of skipped timing observations is not independently established.

**Likely cause:** Unknown. First Update VM61.013/frame23.8567ms, later modal frame19.5814ms and TITLE entry VM16.7132ms. No proven JIT/GC/device cause or common cause with553F. All three observed rows retained; do not infer complete timing collection from input/pass equality.

**Likely solution:** Collect each actual Update synchronously at its owner boundary and verify bounded numeric/budget/capture/retirement fixtures. Continue production composition/input/texture work with raw frame/native/manual gates open; no unchanged first-frame or battle interval optimization loop.

Registered failures: `9051d3e0d6c1da3b6950eb43`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/CodexFirstBattleView572UnityA | 84.871 | observed Update1, script17731@28C, VM61.0130ms/frame23.8567ms; raw failure retained |
| Tools/Artifacts/CombatC3Animated/CodexFirstBattleView572UnityA | 20.297 | observed Update1496, script17731@318, VM0.7158ms/frame19.5814ms; raw failure retained |
| Tools/Artifacts/CombatC3Animated/CodexFirstBattleView572UnityA | 25.757 | observed Update2980, script17733@26D0, VM16.7132ms/frame9.0435ms; raw failure retained |

## FB-022: Actual player frontend first complete canonical native LOGO publication (open)

**Where:** 577new actual TitleScreen/shared native factory in isolated release player; Update1 script17731@652, one complete native/GPU texture publication. Full actual Update observed, raw90.9177ms hardFAIL.

**Likely cause:** Unknown. VM68.7067/frame22.2096ms, no proven JIT/GC/device/explicit-wait cause or common cause with Editor FB018/other outliers. Same first-publication boundary symptom is recurring across integrations.

**Likely solution:** Continue functional full-profile bootstrap/input/audio/save integration with this formal gate open. Use only a cause-directed focused fixture or mandatory acceptance after a relevant change; no timing-only route replay. Do not subtract setup/diagnostic guesses or waive raw failure.

Registered failures: `29629d054567e745343642a6`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexFrontend577PlayerA/native-logo | 90.918 | Actual player native Update1 LOGO17731@652; VM68.7067/frame22.2096ms, one observed input/publication. Raw hardFAIL retained; GPU diagnostic comparison runs afterward, not production acceptance. |

## FB-023: Actual FirstBattle-profile frontend first LOGO complete publication (open)

**Where:** 579actual player TitleScreen/shared FirstBattle factory, full muted Sound ready; first safe LOGO publication only, complete per-Update observations.

**Likely cause:** Unknown; measured VM/frame split retained. No proven cause/common cause with earlier first-publication failures and no subtraction of guessed setup/JIT/GC/waits.

**Likely solution:** Keep formal gate open while continuing functional integration; cause-directed focused fixture after relevant evidence/change, no repeated full battle timing replay.

Registered failures: `4dd0b871f13a5366bf794880`, `07224540223a5a83e70e5625`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexFrontend579PlayerA/native-firstbattle-bootstrap | 99.957 | {"attempt": 1, "frameMs": 37.0065, "milliseconds": 99.9565, "offset": 652, "script": 17731, "vmMs": 62.9486} |
| Tools/Artifacts/Frontend576/CodexFrontend604PlayerA/native-firstbattle-bootstrap | 91.075 | {"attempt": 1, "frameMs": 33.0977, "milliseconds": 91.0752, "offset": 652, "script": 17731, "vmMs": 57.9759} |

## FB-024: Actual selected frontend safeTITLE route attempts (open)

**Where:** 581Afailed beforeOP/TITLE at host10000pass guard;10001Update observations; six over-target rows retained. TITLE/retirement not reached/proved.581BsafeTITLEhover functional integration; every new row appended without accepting A or weakening33ms.;584actual GAMESTART menu controller integration, every over-target Update retained; common cause not assumed.

**Likely cause:** Unknown raw Update cause; VM/frame split measured. Route stop is independently source-supported administrative host pass ceiling, not a native wait duration or proof of native stall.

**Likely solution:** Retain every failure. Improve terminal snapshot and one-shot failure cleanup, independently verify bounded fixture scheduling before retry. Preserve hard33ms/native requirements; no pacing guesses or timing-only route replay.

Registered failures: `f8bba4b28e4960255fccb178`, `defd2e1b1c379b25c4a5ebb6`, `7d4ea699b94cc67bf6873ee8`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerA/native-title-hover | 81.398 | {"attempt": 1, "frameMs": 27.652, "milliseconds": 81.3976, "offset": 652, "script": 17731, "vmMs": 53.7441} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerA/native-title-hover | 30.576 | {"attempt": 10, "frameMs": 30.5538, "milliseconds": 30.576, "offset": 652, "script": 17731, "vmMs": 0.0221} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerA/native-title-hover | 16.775 | {"attempt": 14, "frameMs": 16.7539, "milliseconds": 16.7754, "offset": 652, "script": 17731, "vmMs": 0.0214} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerA/native-title-hover | 24.789 | {"attempt": 16, "frameMs": 24.7675, "milliseconds": 24.7886, "offset": 652, "script": 17731, "vmMs": 0.0209} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerA/native-title-hover | 17.608 | {"attempt": 34, "frameMs": 17.5835, "milliseconds": 17.6076, "offset": 652, "script": 17731, "vmMs": 0.024} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerA/native-title-hover | 17.402 | {"attempt": 372, "frameMs": 17.3816, "milliseconds": 17.4021, "offset": 652, "script": 17731, "vmMs": 0.0204} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerD/native-title-hover | 81.162 | {"attempt": 1, "frameMs": 25.7951, "milliseconds": 81.1624, "offset": 652, "script": 17731, "vmMs": 55.3659} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerD/native-title-hover | 26.472 | {"attempt": 24, "frameMs": 26.4538, "milliseconds": 26.4724, "offset": 652, "script": 17731, "vmMs": 0.0185} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerD/native-title-hover | 27.290 | {"attempt": 42, "frameMs": 27.2708, "milliseconds": 27.2897, "offset": 652, "script": 17731, "vmMs": 0.0188} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerD/native-title-hover | 18.272 | {"attempt": 584, "frameMs": 18.2543, "milliseconds": 18.272, "offset": 652, "script": 17731, "vmMs": 0.0176} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerD/native-title-hover | 17.930 | {"attempt": 24184, "frameMs": 17.1984, "milliseconds": 17.9298, "offset": 792, "script": 17731, "vmMs": 0.7313} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerD/native-title-hover | 20.223 | {"attempt": 31151, "frameMs": 19.1715, "milliseconds": 20.2229, "offset": 792, "script": 17731, "vmMs": 1.0512} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerD/native-title-hover | 28.071 | {"attempt": 32911, "frameMs": 27.1878, "milliseconds": 28.071, "offset": 792, "script": 17731, "vmMs": 0.883} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerD/native-title-hover | 21.918 | {"attempt": 44520, "frameMs": 21.0288, "milliseconds": 21.918, "offset": 792, "script": 17731, "vmMs": 0.8891} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerD/native-title-hover | 28.953 | {"attempt": 61405, "frameMs": 8.3207, "milliseconds": 28.9528, "offset": 9936, "script": 17733, "vmMs": 20.632} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerD/native-title-hover | 45.380 | {"attempt": 61439, "frameMs": 45.3576, "milliseconds": 45.3803, "offset": 9936, "script": 17733, "vmMs": 0.0225} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 92.159 | {"attempt": 1, "frameMs": 29.3307, "milliseconds": 92.1594, "offset": 652, "script": 17731, "vmMs": 62.8271} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 16.760 | {"attempt": 22, "frameMs": 16.7384, "milliseconds": 16.7602, "offset": 652, "script": 17731, "vmMs": 0.0217} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 17.145 | {"attempt": 49, "frameMs": 17.1243, "milliseconds": 17.1452, "offset": 652, "script": 17731, "vmMs": 0.0207} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 17.481 | {"attempt": 494, "frameMs": 17.4591, "milliseconds": 17.4812, "offset": 652, "script": 17731, "vmMs": 0.022} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 22.718 | {"attempt": 552, "frameMs": 22.6961, "milliseconds": 22.7181, "offset": 652, "script": 17731, "vmMs": 0.0219} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 17.688 | {"attempt": 15431, "frameMs": 16.9548, "milliseconds": 17.6877, "offset": 792, "script": 17731, "vmMs": 0.7326} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 34.619 | {"attempt": 54595, "frameMs": 10.9667, "milliseconds": 34.6192, "offset": 9936, "script": 17733, "vmMs": 23.6524} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 18.352 | {"attempt": 54608, "frameMs": 18.3288, "milliseconds": 18.3518, "offset": 9936, "script": 17733, "vmMs": 0.0229} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 19.431 | {"attempt": 54617, "frameMs": 19.4074, "milliseconds": 19.4314, "offset": 9936, "script": 17733, "vmMs": 0.0234} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 29.657 | {"attempt": 54641, "frameMs": 29.6314, "milliseconds": 29.6569, "offset": 9936, "script": 17733, "vmMs": 0.0254} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 29.848 | {"attempt": 63123, "frameMs": 0.0143, "milliseconds": 29.848, "offset": 2760, "script": 17738, "vmMs": 29.8337} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 17.136 | {"attempt": 63719, "frameMs": 0.0141, "milliseconds": 17.1357, "offset": 2760, "script": 17738, "vmMs": 17.1214} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 19.264 | {"attempt": 66533, "frameMs": 0.0148, "milliseconds": 19.2638, "offset": 2760, "script": 17738, "vmMs": 19.2488} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 16.938 | {"attempt": 77138, "frameMs": 0.0142, "milliseconds": 16.9383, "offset": 2760, "script": 17738, "vmMs": 16.9241} |

## FB-025: Actual composed firstbattle frontend588 (open)

**Where:** Every raw ViewUpdate over16.67ms from explicit composed startup/Start/FIELD/battle attempt; exact phase/script/offset in rows, failed prefix and raw gates remain failed.;590corrected release callback profile attempt, every new row retained and original588not accepted.;592passive administrative accounting profile attempt, every new row retained and original588not accepted.;594tutorial/BUNKI input-order correction attempt, every new row retained and original588not accepted.;596retained BUNKI readiness attempt, every new row retained and original588not accepted.

**Likely cause:** Unknown per-row cause; VM/frame split and actual route failure retained independently. No cause inferred from similar startup symptoms.

**Likely solution:** Fix blocking route/state/input/resource defects with focused fixtures before further meaningful integration; preserve raw/native timing gates. No timing-only fullroute replay.

Registered failures: `0d195e9dc770cdcc6ad1d929`, `cf144da8bb00c57556404383`, `0232830f4b9ea018857c5119`, `e32b7bc689eb8874bcf27804`, `c1980097681f2f5abed1932d`, `c1e35b3cf59406731bd64031`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 104.756 | {"attempt": 1, "frameMs": 40.6271, "milliseconds": 104.7556, "offset": 652, "script": 17731, "vmMs": 64.1269} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 16.974 | {"attempt": 5, "frameMs": 16.9451, "milliseconds": 16.9744, "offset": 652, "script": 17731, "vmMs": 0.0293} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 17.810 | {"attempt": 13, "frameMs": 17.7752, "milliseconds": 17.8096, "offset": 652, "script": 17731, "vmMs": 0.0343} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 17.527 | {"attempt": 9303, "frameMs": 16.8543, "milliseconds": 17.527, "offset": 792, "script": 17731, "vmMs": 0.6726} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 21.920 | {"attempt": 17156, "frameMs": 20.9183, "milliseconds": 21.9202, "offset": 792, "script": 17731, "vmMs": 1.0016} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 19.164 | {"attempt": 17175, "frameMs": 14.7236, "milliseconds": 19.1642, "offset": 792, "script": 17731, "vmMs": 4.4403} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 17.580 | {"attempt": 17189, "frameMs": 12.011, "milliseconds": 17.5799, "offset": 792, "script": 17731, "vmMs": 5.5687} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 27.866 | {"attempt": 17346, "frameMs": 26.9825, "milliseconds": 27.8662, "offset": 792, "script": 17731, "vmMs": 0.8837} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 28.463 | {"attempt": 18980, "frameMs": 27.5932, "milliseconds": 28.4633, "offset": 792, "script": 17731, "vmMs": 0.87} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 17.055 | {"attempt": 20733, "frameMs": 16.2735, "milliseconds": 17.0549, "offset": 792, "script": 17731, "vmMs": 0.7813} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 20.151 | {"attempt": 21734, "frameMs": 19.2947, "milliseconds": 20.151, "offset": 792, "script": 17731, "vmMs": 0.8561} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 24.554 | {"attempt": 29484, "frameMs": 23.2797, "milliseconds": 24.5541, "offset": 792, "script": 17731, "vmMs": 1.274} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 20.059 | {"attempt": 40476, "frameMs": 19.0545, "milliseconds": 20.0587, "offset": 792, "script": 17731, "vmMs": 1.004} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 27.142 | {"attempt": 58248, "frameMs": 8.6058, "milliseconds": 27.1425, "offset": 9936, "script": 17733, "vmMs": 18.5364} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 30.199 | {"attempt": 67201, "frameMs": 0.0132, "milliseconds": 30.1987, "offset": 2760, "script": 17738, "vmMs": 30.1854} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 20.246 | {"attempt": 82350, "frameMs": 0.0109, "milliseconds": 20.2457, "offset": 2760, "script": 17738, "vmMs": 20.2347} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 22.824 | {"attempt": 88879, "frameMs": 0.0163, "milliseconds": 22.8237, "offset": 3124, "script": 17738, "vmMs": 22.8071} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 92.105 | {"attempt": 1, "frameMs": 32.9558, "milliseconds": 92.1046, "offset": 652, "script": 17731, "vmMs": 59.1473} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 16.828 | {"attempt": 51, "frameMs": 16.8096, "milliseconds": 16.8285, "offset": 652, "script": 17731, "vmMs": 0.0188} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 20.449 | {"attempt": 166, "frameMs": 20.4306, "milliseconds": 20.449, "offset": 652, "script": 17731, "vmMs": 0.0183} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 18.389 | {"attempt": 282, "frameMs": 18.3631, "milliseconds": 18.3893, "offset": 652, "script": 17731, "vmMs": 0.0261} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 17.108 | {"attempt": 417, "frameMs": 17.0861, "milliseconds": 17.1084, "offset": 652, "script": 17731, "vmMs": 0.0222} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 24.706 | {"attempt": 54664, "frameMs": 7.9096, "milliseconds": 24.7055, "offset": 9936, "script": 17733, "vmMs": 16.7958} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 26.708 | {"attempt": 54751, "frameMs": 26.6887, "milliseconds": 26.7081, "offset": 9936, "script": 17733, "vmMs": 0.0192} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 27.077 | {"attempt": 63118, "frameMs": 0.0117, "milliseconds": 27.0773, "offset": 2760, "script": 17738, "vmMs": 27.0656} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 19.787 | {"attempt": 68884, "frameMs": 0.0129, "milliseconds": 19.7871, "offset": 2760, "script": 17738, "vmMs": 19.7741} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 17.926 | {"attempt": 76487, "frameMs": 0.0122, "milliseconds": 17.9262, "offset": 2760, "script": 17738, "vmMs": 17.9139} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 27.350 | {"attempt": 87305, "frameMs": 0.013, "milliseconds": 27.3499, "offset": 26540, "script": 17738, "vmMs": 27.3369} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 19.182 | {"attempt": 87862, "frameMs": 19.1574, "milliseconds": 19.182, "offset": 536348, "script": 109, "vmMs": 0.0244} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 28.383 | {"attempt": 88063, "frameMs": 28.3603, "milliseconds": 28.3834, "offset": 536348, "script": 109, "vmMs": 0.0229} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 17.156 | {"attempt": 89076, "frameMs": 17.1275, "milliseconds": 17.1561, "offset": 536348, "script": 109, "vmMs": 0.0284} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 18.828 | {"attempt": 89225, "frameMs": 5.5029, "milliseconds": 18.828, "offset": 536348, "script": 109, "vmMs": 13.325} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 17.930 | {"attempt": 96570, "frameMs": 17.887, "milliseconds": 17.9302, "offset": 13776, "script": 109, "vmMs": 0.043} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 16.710 | {"attempt": 101048, "frameMs": 16.6863, "milliseconds": 16.7105, "offset": 15564, "script": 109, "vmMs": 0.024} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 19.664 | {"attempt": 105156, "frameMs": 19.6036, "milliseconds": 19.664, "offset": 16924, "script": 109, "vmMs": 0.0602} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 45.457 | {"attempt": 106162, "frameMs": 5.7129, "milliseconds": 45.4571, "offset": 536348, "script": 109, "vmMs": 39.744} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 17.560 | {"attempt": 106609, "frameMs": 11.7686, "milliseconds": 17.5604, "offset": 17652, "script": 109, "vmMs": 5.7917} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 18.737 | {"attempt": 107616, "frameMs": 18.6916, "milliseconds": 18.7368, "offset": 17856, "script": 109, "vmMs": 0.0451} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 20.828 | {"attempt": 109556, "frameMs": 20.7741, "milliseconds": 20.8281, "offset": 18296, "script": 109, "vmMs": 0.0539} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 18.167 | {"attempt": 111283, "frameMs": 18.1404, "milliseconds": 18.1673, "offset": 18704, "script": 109, "vmMs": 0.0267} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 18.964 | {"attempt": 111777, "frameMs": 18.9387, "milliseconds": 18.9638, "offset": 536348, "script": 109, "vmMs": 0.0249} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 19.625 | {"attempt": 111840, "frameMs": 19.5993, "milliseconds": 19.6254, "offset": 536348, "script": 109, "vmMs": 0.026} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 22.736 | {"attempt": 111942, "frameMs": 22.6964, "milliseconds": 22.7364, "offset": 19012, "script": 109, "vmMs": 0.0399} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 18.359 | {"attempt": 128509, "frameMs": 18.3335, "milliseconds": 18.359, "offset": 536348, "script": 109, "vmMs": 0.0254} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 19.565 | {"attempt": 135146, "frameMs": 17.3831, "milliseconds": 19.5648, "offset": 536348, "script": 109, "vmMs": 2.1815} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 25.867 | {"attempt": 148976, "frameMs": 25.8319, "milliseconds": 25.867, "offset": 30360, "script": 109, "vmMs": 0.035} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 92.492 | {"attempt": 1, "frameMs": 37.6714, "milliseconds": 92.4924, "offset": 652, "script": 17731, "vmMs": 54.8197} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 26.048 | {"attempt": 102, "frameMs": 26.0308, "milliseconds": 26.0483, "offset": 652, "script": 17731, "vmMs": 0.0174} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.374 | {"attempt": 222, "frameMs": 19.3532, "milliseconds": 19.3742, "offset": 652, "script": 17731, "vmMs": 0.0209} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.350 | {"attempt": 249, "frameMs": 19.3333, "milliseconds": 19.3503, "offset": 652, "script": 17731, "vmMs": 0.0169} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.740 | {"attempt": 275, "frameMs": 20.7177, "milliseconds": 20.7396, "offset": 652, "script": 17731, "vmMs": 0.0218} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.983 | {"attempt": 328, "frameMs": 18.9654, "milliseconds": 18.9828, "offset": 652, "script": 17731, "vmMs": 0.0173} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.724 | {"attempt": 354, "frameMs": 18.7058, "milliseconds": 18.7239, "offset": 652, "script": 17731, "vmMs": 0.018} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.602 | {"attempt": 409, "frameMs": 18.5807, "milliseconds": 18.6023, "offset": 652, "script": 17731, "vmMs": 0.0215} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.694 | {"attempt": 490, "frameMs": 21.6727, "milliseconds": 21.6944, "offset": 652, "script": 17731, "vmMs": 0.0216} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.653 | {"attempt": 571, "frameMs": 21.6343, "milliseconds": 21.6526, "offset": 652, "script": 17731, "vmMs": 0.0182} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.137 | {"attempt": 5280, "frameMs": 22.4121, "milliseconds": 23.1371, "offset": 792, "script": 17731, "vmMs": 0.7249} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.432 | {"attempt": 19732, "frameMs": 19.492, "milliseconds": 20.4323, "offset": 792, "script": 17731, "vmMs": 0.9401} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.631 | {"attempt": 26637, "frameMs": 16.8549, "milliseconds": 17.6309, "offset": 792, "script": 17731, "vmMs": 0.7759} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.434 | {"attempt": 40684, "frameMs": 0.1407, "milliseconds": 17.4345, "offset": 792, "script": 17731, "vmMs": 17.2937} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.133 | {"attempt": 40707, "frameMs": 15.659, "milliseconds": 17.1325, "offset": 792, "script": 17731, "vmMs": 1.4733} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.699 | {"attempt": 47987, "frameMs": 7.8113, "milliseconds": 23.6993, "offset": 9936, "script": 17733, "vmMs": 15.8879} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.594 | {"attempt": 48063, "frameMs": 17.5678, "milliseconds": 17.5938, "offset": 9936, "script": 17733, "vmMs": 0.0259} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 33.432 | {"attempt": 56342, "frameMs": 0.013, "milliseconds": 33.432, "offset": 2760, "script": 17738, "vmMs": 33.419} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.682 | {"attempt": 68503, "frameMs": 0.0162, "milliseconds": 20.6824, "offset": 2760, "script": 17738, "vmMs": 20.6661} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.759 | {"attempt": 69801, "frameMs": 0.0176, "milliseconds": 16.7589, "offset": 2760, "script": 17738, "vmMs": 16.7412} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.656 | {"attempt": 80654, "frameMs": 0.0139, "milliseconds": 20.6564, "offset": 26540, "script": 17738, "vmMs": 20.6424} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 25.070 | {"attempt": 80821, "frameMs": 25.0435, "milliseconds": 25.0703, "offset": 27116, "script": 17738, "vmMs": 0.0267} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.431 | {"attempt": 80889, "frameMs": 18.4077, "milliseconds": 18.4308, "offset": 536348, "script": 109, "vmMs": 0.0229} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 24.820 | {"attempt": 80944, "frameMs": 24.7967, "milliseconds": 24.8197, "offset": 536348, "script": 109, "vmMs": 0.0229} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 24.237 | {"attempt": 81258, "frameMs": 24.2139, "milliseconds": 24.2367, "offset": 536348, "script": 109, "vmMs": 0.0227} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.411 | {"attempt": 81450, "frameMs": 19.3899, "milliseconds": 19.4106, "offset": 536348, "script": 109, "vmMs": 0.0206} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.534 | {"attempt": 81904, "frameMs": 19.508, "milliseconds": 19.5336, "offset": 536348, "script": 109, "vmMs": 0.0255} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.750 | {"attempt": 81989, "frameMs": 19.7249, "milliseconds": 19.7499, "offset": 536348, "script": 109, "vmMs": 0.0248} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.535 | {"attempt": 82045, "frameMs": 18.4555, "milliseconds": 18.5346, "offset": 536348, "script": 109, "vmMs": 0.079} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.309 | {"attempt": 82070, "frameMs": 5.9505, "milliseconds": 17.309, "offset": 536348, "script": 109, "vmMs": 11.3584} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.217 | {"attempt": 82226, "frameMs": 21.1933, "milliseconds": 21.2171, "offset": 536348, "script": 109, "vmMs": 0.0237} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 24.569 | {"attempt": 88663, "frameMs": 24.5003, "milliseconds": 24.5688, "offset": 13744, "script": 109, "vmMs": 0.0684} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.385 | {"attempt": 88915, "frameMs": 20.3509, "milliseconds": 20.3854, "offset": 13776, "script": 109, "vmMs": 0.0343} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.209 | {"attempt": 89727, "frameMs": 23.1715, "milliseconds": 23.2093, "offset": 13980, "script": 109, "vmMs": 0.0377} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.700 | {"attempt": 89754, "frameMs": 16.6651, "milliseconds": 16.6998, "offset": 13980, "script": 109, "vmMs": 0.0346} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.339 | {"attempt": 92471, "frameMs": 19.3137, "milliseconds": 19.3388, "offset": 15564, "script": 109, "vmMs": 0.025} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.215 | {"attempt": 92931, "frameMs": 20.1718, "milliseconds": 20.2147, "offset": 16008, "script": 109, "vmMs": 0.0428} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.912 | {"attempt": 94276, "frameMs": 20.8772, "milliseconds": 20.912, "offset": 16292, "script": 109, "vmMs": 0.0346} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.429 | {"attempt": 94626, "frameMs": 18.3945, "milliseconds": 18.4293, "offset": 16464, "script": 109, "vmMs": 0.0347} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 26.185 | {"attempt": 94652, "frameMs": 26.1462, "milliseconds": 26.1846, "offset": 16464, "script": 109, "vmMs": 0.0384} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.462 | {"attempt": 94867, "frameMs": 19.4162, "milliseconds": 19.4621, "offset": 16496, "script": 109, "vmMs": 0.0458} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 25.584 | {"attempt": 96413, "frameMs": 25.5618, "milliseconds": 25.5843, "offset": 536348, "script": 109, "vmMs": 0.0224} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.438 | {"attempt": 96965, "frameMs": 19.2225, "milliseconds": 19.4375, "offset": 17684, "script": 109, "vmMs": 0.2148} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.933 | {"attempt": 98402, "frameMs": 23.8926, "milliseconds": 23.9326, "offset": 18092, "script": 109, "vmMs": 0.0398} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.508 | {"attempt": 98427, "frameMs": 22.4674, "milliseconds": 22.5083, "offset": 18092, "script": 109, "vmMs": 0.0407} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.948 | {"attempt": 98892, "frameMs": 19.9102, "milliseconds": 19.9483, "offset": 18264, "script": 109, "vmMs": 0.0379} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.176 | {"attempt": 99261, "frameMs": 22.1351, "milliseconds": 22.1759, "offset": 18296, "script": 109, "vmMs": 0.0407} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.792 | {"attempt": 99301, "frameMs": 16.7531, "milliseconds": 16.7923, "offset": 18296, "script": 109, "vmMs": 0.039} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.063 | {"attempt": 99411, "frameMs": 18.0264, "milliseconds": 18.0633, "offset": 18468, "script": 109, "vmMs": 0.0368} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.514 | {"attempt": 99464, "frameMs": 19.4346, "milliseconds": 19.5137, "offset": 18468, "script": 109, "vmMs": 0.0337} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.116 | {"attempt": 100449, "frameMs": 21.9479, "milliseconds": 22.1159, "offset": 18704, "script": 109, "vmMs": 0.1679} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.336 | {"attempt": 100455, "frameMs": 20.2163, "milliseconds": 20.3357, "offset": 18704, "script": 109, "vmMs": 0.1193} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.661 | {"attempt": 101383, "frameMs": 17.6253, "milliseconds": 17.6612, "offset": 19044, "script": 109, "vmMs": 0.0358} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.008 | {"attempt": 104946, "frameMs": 22.9678, "milliseconds": 23.0075, "offset": 19876, "script": 109, "vmMs": 0.0396} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.268 | {"attempt": 105290, "frameMs": 20.2257, "milliseconds": 20.2685, "offset": 20048, "script": 109, "vmMs": 0.0426} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.452 | {"attempt": 106587, "frameMs": 0.0137, "milliseconds": 19.4524, "offset": 20912, "script": 109, "vmMs": 19.4386} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.314 | {"attempt": 110913, "frameMs": 0.0135, "milliseconds": 17.3136, "offset": 20912, "script": 109, "vmMs": 17.3} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.265 | {"attempt": 115412, "frameMs": 19.2119, "milliseconds": 19.2649, "offset": 21316, "script": 109, "vmMs": 0.0528} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.996 | {"attempt": 117474, "frameMs": 18.9499, "milliseconds": 18.9963, "offset": 22272, "script": 109, "vmMs": 0.0462} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 27.898 | {"attempt": 119385, "frameMs": 27.8637, "milliseconds": 27.8984, "offset": 22904, "script": 109, "vmMs": 0.0346} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.467 | {"attempt": 120326, "frameMs": 17.4424, "milliseconds": 17.4668, "offset": 536348, "script": 109, "vmMs": 0.0243} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.836 | {"attempt": 120351, "frameMs": 16.8046, "milliseconds": 16.8357, "offset": 536348, "script": 109, "vmMs": 0.031} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 25.221 | {"attempt": 122079, "frameMs": 25.183, "milliseconds": 25.2205, "offset": 24832, "script": 109, "vmMs": 0.0374} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.498 | {"attempt": 123884, "frameMs": 22.4585, "milliseconds": 22.4985, "offset": 25508, "script": 109, "vmMs": 0.0399} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.196 | {"attempt": 125730, "frameMs": 18.163, "milliseconds": 18.1959, "offset": 536348, "script": 109, "vmMs": 0.0327} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.335 | {"attempt": 125822, "frameMs": 22.3085, "milliseconds": 22.3353, "offset": 536348, "script": 109, "vmMs": 0.0267} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 24.368 | {"attempt": 125847, "frameMs": 24.3438, "milliseconds": 24.3677, "offset": 536348, "script": 109, "vmMs": 0.0237} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 26.152 | {"attempt": 126906, "frameMs": 26.1114, "milliseconds": 26.1519, "offset": 27680, "script": 109, "vmMs": 0.0404} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.904 | {"attempt": 128885, "frameMs": 21.8684, "milliseconds": 21.9044, "offset": 29104, "script": 109, "vmMs": 0.0359} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.000 | {"attempt": 129577, "frameMs": 18.9608, "milliseconds": 18.9998, "offset": 29544, "script": 109, "vmMs": 0.0388} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.503 | {"attempt": 130112, "frameMs": 22.4398, "milliseconds": 22.5034, "offset": 29716, "script": 109, "vmMs": 0.0635} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 30.338 | {"attempt": 133442, "frameMs": 30.3046, "milliseconds": 30.3376, "offset": 536348, "script": 109, "vmMs": 0.0329} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.110 | {"attempt": 133954, "frameMs": 17.0576, "milliseconds": 17.1103, "offset": 536348, "script": 109, "vmMs": 0.0526} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.951 | {"attempt": 134416, "frameMs": 17.9248, "milliseconds": 17.9511, "offset": 536348, "script": 109, "vmMs": 0.0261} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 28.043 | {"attempt": 134442, "frameMs": 28.0176, "milliseconds": 28.0434, "offset": 536348, "script": 109, "vmMs": 0.0256} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 25.662 | {"attempt": 135650, "frameMs": 25.6228, "milliseconds": 25.6622, "offset": 41124, "script": 109, "vmMs": 0.0393} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.388 | {"attempt": 137980, "frameMs": 20.3511, "milliseconds": 20.3879, "offset": 42636, "script": 109, "vmMs": 0.0366} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.590 | {"attempt": 138007, "frameMs": 17.5541, "milliseconds": 17.5895, "offset": 42636, "script": 109, "vmMs": 0.0353} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.413 | {"attempt": 145184, "frameMs": 22.3618, "milliseconds": 22.4125, "offset": 47504, "script": 109, "vmMs": 0.0503} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 24.603 | {"attempt": 146714, "frameMs": 24.564, "milliseconds": 24.6028, "offset": 48852, "script": 109, "vmMs": 0.0387} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.994 | {"attempt": 146740, "frameMs": 16.9455, "milliseconds": 16.994, "offset": 48852, "script": 109, "vmMs": 0.0484} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.382 | {"attempt": 149286, "frameMs": 19.3429, "milliseconds": 19.3819, "offset": 536348, "script": 109, "vmMs": 0.0388} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.710 | {"attempt": 149339, "frameMs": 21.6805, "milliseconds": 21.7102, "offset": 536348, "script": 109, "vmMs": 0.0296} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.687 | {"attempt": 149365, "frameMs": 17.663, "milliseconds": 17.687, "offset": 536348, "script": 109, "vmMs": 0.0239} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.470 | {"attempt": 149406, "frameMs": 20.4292, "milliseconds": 20.4703, "offset": 50928, "script": 109, "vmMs": 0.041} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.181 | {"attempt": 149762, "frameMs": 23.1424, "milliseconds": 23.1813, "offset": 51336, "script": 109, "vmMs": 0.0387} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.842 | {"attempt": 151169, "frameMs": 19.8028, "milliseconds": 19.842, "offset": 53028, "script": 109, "vmMs": 0.039} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.481 | {"attempt": 151191, "frameMs": 22.4337, "milliseconds": 22.4811, "offset": 53028, "script": 109, "vmMs": 0.0471} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.685 | {"attempt": 152102, "frameMs": 23.6481, "milliseconds": 23.6853, "offset": 53936, "script": 109, "vmMs": 0.0371} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.800 | {"attempt": 152578, "frameMs": 17.7634, "milliseconds": 17.8001, "offset": 54344, "script": 109, "vmMs": 0.0365} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.265 | {"attempt": 154738, "frameMs": 20.2293, "milliseconds": 20.265, "offset": 56040, "script": 109, "vmMs": 0.0356} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.500 | {"attempt": 155130, "frameMs": 18.4623, "milliseconds": 18.4998, "offset": 56448, "script": 109, "vmMs": 0.0373} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.794 | {"attempt": 155156, "frameMs": 17.7522, "milliseconds": 17.7938, "offset": 56448, "script": 109, "vmMs": 0.0414} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.625 | {"attempt": 155181, "frameMs": 18.5803, "milliseconds": 18.6255, "offset": 56448, "script": 109, "vmMs": 0.0451} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.295 | {"attempt": 156770, "frameMs": 19.2605, "milliseconds": 19.2953, "offset": 57724, "script": 109, "vmMs": 0.0347} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.406 | {"attempt": 157059, "frameMs": 19.3387, "milliseconds": 19.4064, "offset": 57756, "script": 109, "vmMs": 0.0675} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 26.273 | {"attempt": 157812, "frameMs": 26.2309, "milliseconds": 26.273, "offset": 58388, "script": 109, "vmMs": 0.042} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.196 | {"attempt": 157850, "frameMs": 18.1451, "milliseconds": 18.1961, "offset": 58388, "script": 109, "vmMs": 0.0508} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 25.787 | {"attempt": 158105, "frameMs": 25.7343, "milliseconds": 25.7866, "offset": 58420, "script": 109, "vmMs": 0.052} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.039 | {"attempt": 158410, "frameMs": 17.9913, "milliseconds": 18.0392, "offset": 58592, "script": 109, "vmMs": 0.0478} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.621 | {"attempt": 158870, "frameMs": 17.5828, "milliseconds": 17.6208, "offset": 59216, "script": 109, "vmMs": 0.0379} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.687 | {"attempt": 159345, "frameMs": 17.6446, "milliseconds": 17.6867, "offset": 59624, "script": 109, "vmMs": 0.042} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.480 | {"attempt": 160069, "frameMs": 18.3885, "milliseconds": 18.4795, "offset": 59828, "script": 109, "vmMs": 0.0908} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.858 | {"attempt": 161105, "frameMs": 21.6687, "milliseconds": 21.8575, "offset": 536348, "script": 109, "vmMs": 0.1887} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.388 | {"attempt": 161140, "frameMs": 17.3646, "milliseconds": 17.3876, "offset": 536348, "script": 109, "vmMs": 0.0229} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.836 | {"attempt": 161180, "frameMs": 18.7961, "milliseconds": 18.8356, "offset": 60780, "script": 109, "vmMs": 0.0393} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.744 | {"attempt": 163299, "frameMs": 17.7035, "milliseconds": 17.7443, "offset": 62748, "script": 109, "vmMs": 0.0407} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.549 | {"attempt": 164656, "frameMs": 21.511, "milliseconds": 21.5493, "offset": 63732, "script": 109, "vmMs": 0.0382} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 28.269 | {"attempt": 165098, "frameMs": 28.2266, "milliseconds": 28.2688, "offset": 64140, "script": 109, "vmMs": 0.0421} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.679 | {"attempt": 165124, "frameMs": 16.6409, "milliseconds": 16.679, "offset": 64140, "script": 109, "vmMs": 0.0379} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.861 | {"attempt": 165381, "frameMs": 18.8157, "milliseconds": 18.8612, "offset": 64172, "script": 109, "vmMs": 0.0454} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.244 | {"attempt": 166103, "frameMs": 22.2166, "milliseconds": 22.2435, "offset": 536348, "script": 109, "vmMs": 0.0267} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.383 | {"attempt": 167829, "frameMs": 21.3429, "milliseconds": 21.3826, "offset": 66380, "script": 109, "vmMs": 0.0396} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 24.802 | {"attempt": 169212, "frameMs": 24.7772, "milliseconds": 24.8015, "offset": 536348, "script": 109, "vmMs": 0.0242} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.536 | {"attempt": 169336, "frameMs": 20.5076, "milliseconds": 20.5356, "offset": 551544, "script": 109, "vmMs": 0.0279} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.373 | {"attempt": 169389, "frameMs": 19.3445, "milliseconds": 19.3732, "offset": 551544, "script": 109, "vmMs": 0.0286} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.716 | {"attempt": 169415, "frameMs": 21.6918, "milliseconds": 21.7158, "offset": 551544, "script": 109, "vmMs": 0.0238} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.897 | {"attempt": 169498, "frameMs": 23.8744, "milliseconds": 23.8974, "offset": 536348, "script": 109, "vmMs": 0.0229} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.515 | {"attempt": 169523, "frameMs": 18.4923, "milliseconds": 18.5155, "offset": 536348, "script": 109, "vmMs": 0.0231} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.391 | {"attempt": 169577, "frameMs": 23.3672, "milliseconds": 23.3907, "offset": 536348, "script": 109, "vmMs": 0.0234} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.942 | {"attempt": 169585, "frameMs": 19.9173, "milliseconds": 19.942, "offset": 536348, "script": 109, "vmMs": 0.0246} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.277 | {"attempt": 169599, "frameMs": 22.2503, "milliseconds": 22.277, "offset": 536348, "script": 109, "vmMs": 0.0266} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.400 | {"attempt": 169625, "frameMs": 17.3769, "milliseconds": 17.3998, "offset": 536348, "script": 109, "vmMs": 0.0228} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.246 | {"attempt": 170130, "frameMs": 22.2104, "milliseconds": 22.2457, "offset": 67236, "script": 109, "vmMs": 0.0352} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.413 | {"attempt": 171598, "frameMs": 19.3709, "milliseconds": 19.4131, "offset": 67644, "script": 109, "vmMs": 0.0421} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.929 | {"attempt": 172572, "frameMs": 22.8924, "milliseconds": 22.929, "offset": 67848, "script": 109, "vmMs": 0.0365} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 24.196 | {"attempt": 173260, "frameMs": 24.1594, "milliseconds": 24.1961, "offset": 68052, "script": 109, "vmMs": 0.0366} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.608 | {"attempt": 173298, "frameMs": 21.5647, "milliseconds": 21.6082, "offset": 68052, "script": 109, "vmMs": 0.0434} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.983 | {"attempt": 174009, "frameMs": 16.9213, "milliseconds": 16.983, "offset": 68492, "script": 109, "vmMs": 0.0615} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.131 | {"attempt": 176436, "frameMs": 18.0657, "milliseconds": 18.1313, "offset": 70184, "script": 109, "vmMs": 0.0655} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 26.079 | {"attempt": 177124, "frameMs": 26.0242, "milliseconds": 26.0788, "offset": 536348, "script": 109, "vmMs": 0.0544} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.031 | {"attempt": 177174, "frameMs": 16.9925, "milliseconds": 17.0312, "offset": 70760, "script": 109, "vmMs": 0.0386} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.471 | {"attempt": 177201, "frameMs": 20.4335, "milliseconds": 20.4706, "offset": 70760, "script": 109, "vmMs": 0.037} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.432 | {"attempt": 177507, "frameMs": 18.399, "milliseconds": 18.4318, "offset": 70792, "script": 109, "vmMs": 0.0327} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.988 | {"attempt": 177923, "frameMs": 19.9526, "milliseconds": 19.9876, "offset": 71200, "script": 109, "vmMs": 0.0349} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.492 | {"attempt": 177948, "frameMs": 21.457, "milliseconds": 21.4917, "offset": 71200, "script": 109, "vmMs": 0.0345} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.306 | {"attempt": 178323, "frameMs": 17.1276, "milliseconds": 17.3064, "offset": 71372, "script": 109, "vmMs": 0.1783} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.795 | {"attempt": 178348, "frameMs": 20.7097, "milliseconds": 20.795, "offset": 71372, "script": 109, "vmMs": 0.085} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.204 | {"attempt": 179374, "frameMs": 19.1417, "milliseconds": 19.2037, "offset": 71748, "script": 109, "vmMs": 0.0619} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.598 | {"attempt": 180676, "frameMs": 22.5761, "milliseconds": 22.5978, "offset": 536348, "script": 109, "vmMs": 0.0215} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.154 | {"attempt": 180688, "frameMs": 20.123, "milliseconds": 20.1543, "offset": 536348, "script": 109, "vmMs": 0.0312} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.367 | {"attempt": 180697, "frameMs": 17.3415, "milliseconds": 17.3669, "offset": 536348, "script": 109, "vmMs": 0.0253} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.275 | {"attempt": 184088, "frameMs": 22.2388, "milliseconds": 22.275, "offset": 74700, "script": 109, "vmMs": 0.0361} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.470 | {"attempt": 184830, "frameMs": 18.4276, "milliseconds": 18.4699, "offset": 75140, "script": 109, "vmMs": 0.0421} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 29.338 | {"attempt": 188565, "frameMs": 29.3125, "milliseconds": 29.3383, "offset": 536348, "script": 109, "vmMs": 0.0257} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.978 | {"attempt": 188684, "frameMs": 17.9403, "milliseconds": 17.9783, "offset": 536348, "script": 109, "vmMs": 0.0375} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 30.265 | {"attempt": 188698, "frameMs": 9.5534, "milliseconds": 30.2647, "offset": 1760, "script": 17525, "vmMs": 20.7112} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.277 | {"attempt": 188725, "frameMs": 17.2553, "milliseconds": 17.2773, "offset": 1760, "script": 17525, "vmMs": 0.0219} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 1641.551 | {"attempt": 188775, "frameMs": 26.322, "milliseconds": 1641.5511, "offset": 107724, "script": 11543, "vmMs": 1615.229} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.712 | {"attempt": 188800, "frameMs": 22.687, "milliseconds": 22.7121, "offset": 107724, "script": 11543, "vmMs": 0.025} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.679 | {"attempt": 188838, "frameMs": 20.6452, "milliseconds": 20.6789, "offset": 11248, "script": 11543, "vmMs": 0.0336} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.903 | {"attempt": 189165, "frameMs": 17.8604, "milliseconds": 17.903, "offset": 11656, "script": 11543, "vmMs": 0.0424} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 27.437 | {"attempt": 189572, "frameMs": 27.3953, "milliseconds": 27.4367, "offset": 12064, "script": 11543, "vmMs": 0.0413} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.961 | {"attempt": 189960, "frameMs": 16.924, "milliseconds": 16.9614, "offset": 12472, "script": 11543, "vmMs": 0.0373} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.879 | {"attempt": 189978, "frameMs": 20.8384, "milliseconds": 20.8787, "offset": 12472, "script": 11543, "vmMs": 0.0402} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.840 | {"attempt": 190399, "frameMs": 16.8137, "milliseconds": 16.8401, "offset": 107724, "script": 11543, "vmMs": 0.0263} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.442 | {"attempt": 194028, "frameMs": 20.4071, "milliseconds": 20.4425, "offset": 14720, "script": 11543, "vmMs": 0.0349} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.994 | {"attempt": 194894, "frameMs": 17.9527, "milliseconds": 17.9935, "offset": 14924, "script": 11543, "vmMs": 0.0406} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.516 | {"attempt": 195209, "frameMs": 21.4993, "milliseconds": 21.5162, "offset": 14956, "script": 11543, "vmMs": 0.0168} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.350 | {"attempt": 195229, "frameMs": 22.3076, "milliseconds": 22.3503, "offset": 14956, "script": 11543, "vmMs": 0.0426} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.654 | {"attempt": 195581, "frameMs": 19.5721, "milliseconds": 19.6537, "offset": 107724, "script": 11543, "vmMs": 0.0816} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.944 | {"attempt": 195598, "frameMs": 19.9175, "milliseconds": 19.9443, "offset": 107724, "script": 11543, "vmMs": 0.0266} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.656 | {"attempt": 195600, "frameMs": 18.6186, "milliseconds": 18.6561, "offset": 107724, "script": 11543, "vmMs": 0.0373} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.495 | {"attempt": 196680, "frameMs": 18.4442, "milliseconds": 18.4947, "offset": 107724, "script": 11543, "vmMs": 0.05} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.450 | {"attempt": 197308, "frameMs": 20.455, "milliseconds": 21.4499, "offset": 16956, "script": 11543, "vmMs": 0.9948} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.680 | {"attempt": 198106, "frameMs": 16.5949, "milliseconds": 16.6798, "offset": 17160, "script": 11543, "vmMs": 0.0848} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.887 | {"attempt": 198988, "frameMs": 16.8456, "milliseconds": 16.8872, "offset": 18144, "script": 11543, "vmMs": 0.0415} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.610 | {"attempt": 199925, "frameMs": 18.5706, "milliseconds": 18.6103, "offset": 19504, "script": 11543, "vmMs": 0.0396} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.305 | {"attempt": 201141, "frameMs": 0.0131, "milliseconds": 17.3047, "offset": 19936, "script": 17735, "vmMs": 17.2916} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.864 | {"attempt": 201158, "frameMs": 10.6821, "milliseconds": 23.8642, "offset": 860, "script": 17524, "vmMs": 13.182} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.638 | {"attempt": 201166, "frameMs": 17.5836, "milliseconds": 17.6384, "offset": 860, "script": 17524, "vmMs": 0.0546} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.457 | {"attempt": 201179, "frameMs": 20.2729, "milliseconds": 20.4568, "offset": 860, "script": 17524, "vmMs": 0.1834} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 25.793 | {"attempt": 206598, "frameMs": 13.9751, "milliseconds": 25.7932, "offset": 7220, "script": 17524, "vmMs": 11.8176} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.218 | {"attempt": 206625, "frameMs": 10.5748, "milliseconds": 23.2177, "offset": 152240, "script": 17735, "vmMs": 12.6428} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 37.162 | {"attempt": 213478, "frameMs": 0.0255, "milliseconds": 37.162, "offset": 202896, "script": 17735, "vmMs": 37.1364} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.977 | {"attempt": 213490, "frameMs": 0.0165, "milliseconds": 17.9773, "offset": 202896, "script": 17735, "vmMs": 17.9608} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 104.276 | {"attempt": 213491, "frameMs": 10.4758, "milliseconds": 104.2764, "offset": 28256, "script": 11684, "vmMs": 93.8005} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.851 | {"attempt": 213537, "frameMs": 16.8009, "milliseconds": 16.8505, "offset": 10744, "script": 11684, "vmMs": 0.0495} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.964 | {"attempt": 214008, "frameMs": 16.9283, "milliseconds": 16.964, "offset": 11152, "script": 11684, "vmMs": 0.0356} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.613 | {"attempt": 214258, "frameMs": 20.5739, "milliseconds": 20.6128, "offset": 11184, "script": 11684, "vmMs": 0.0387} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 29.730 | {"attempt": 214690, "frameMs": 29.7055, "milliseconds": 29.73, "offset": 28256, "script": 11684, "vmMs": 0.0243} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 25.574 | {"attempt": 215724, "frameMs": 0.0125, "milliseconds": 25.5737, "offset": 1656, "script": 17623, "vmMs": 25.5611} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.505 | {"attempt": 215751, "frameMs": 0.0159, "milliseconds": 20.5052, "offset": 3272, "script": 53, "vmMs": 20.4892} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 26.420 | {"attempt": 219146, "frameMs": 0.0131, "milliseconds": 26.4202, "offset": 3272, "script": 53, "vmMs": 26.407} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.210 | {"attempt": 221022, "frameMs": 0.0138, "milliseconds": 17.2096, "offset": 3272, "script": 53, "vmMs": 17.1957} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 39.064 | {"attempt": 223103, "frameMs": 0.0139, "milliseconds": 39.0642, "offset": 3272, "script": 53, "vmMs": 39.0502} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.408 | {"attempt": 226195, "frameMs": 0.0183, "milliseconds": 20.408, "offset": 3272, "script": 53, "vmMs": 20.3897} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.771 | {"attempt": 226196, "frameMs": 0.0239, "milliseconds": 16.771, "offset": 3272, "script": 53, "vmMs": 16.7471} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.087 | {"attempt": 261977, "frameMs": 0.0184, "milliseconds": 17.0865, "offset": 3272, "script": 53, "vmMs": 17.068} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.405 | {"attempt": 264802, "frameMs": 0.0136, "milliseconds": 18.4053, "offset": 3272, "script": 53, "vmMs": 18.3917} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 24.195 | {"attempt": 280126, "frameMs": 0.0128, "milliseconds": 24.1955, "offset": 3272, "script": 53, "vmMs": 24.1827} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 27.039 | {"attempt": 281756, "frameMs": 0.0123, "milliseconds": 27.0393, "offset": 3272, "script": 53, "vmMs": 27.0269} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.324 | {"attempt": 306628, "frameMs": 0.0164, "milliseconds": 21.3244, "offset": 3272, "script": 53, "vmMs": 21.3079} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.748 | {"attempt": 311939, "frameMs": 0.0121, "milliseconds": 20.7477, "offset": 3272, "script": 53, "vmMs": 20.7355} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 25.256 | {"attempt": 319900, "frameMs": 0.0116, "milliseconds": 25.2561, "offset": 3272, "script": 53, "vmMs": 25.2444} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 28.628 | {"attempt": 323365, "frameMs": 0.0232, "milliseconds": 28.6278, "offset": 3272, "script": 53, "vmMs": 28.6045} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.650 | {"attempt": 324941, "frameMs": 0.0236, "milliseconds": 17.6496, "offset": 3272, "script": 53, "vmMs": 17.626} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.662 | {"attempt": 324942, "frameMs": 0.0155, "milliseconds": 19.6616, "offset": 3272, "script": 53, "vmMs": 19.646} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.457 | {"attempt": 342271, "frameMs": 0.0118, "milliseconds": 17.4574, "offset": 3272, "script": 53, "vmMs": 17.4456} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.137 | {"attempt": 349205, "frameMs": 0.0133, "milliseconds": 23.137, "offset": 3272, "script": 53, "vmMs": 23.1237} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.549 | {"attempt": 351062, "frameMs": 0.011, "milliseconds": 18.5492, "offset": 3272, "script": 53, "vmMs": 18.5382} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.165 | {"attempt": 366921, "frameMs": 0.0128, "milliseconds": 19.1646, "offset": 3272, "script": 53, "vmMs": 19.1517} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.218 | {"attempt": 367804, "frameMs": 0.0167, "milliseconds": 21.2182, "offset": 3272, "script": 53, "vmMs": 21.2015} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.822 | {"attempt": 368337, "frameMs": 0.0199, "milliseconds": 18.8216, "offset": 3272, "script": 53, "vmMs": 18.8017} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.137 | {"attempt": 368552, "frameMs": 0.0158, "milliseconds": 17.1369, "offset": 3272, "script": 53, "vmMs": 17.1209} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 25.239 | {"attempt": 377238, "frameMs": 0.015, "milliseconds": 25.2395, "offset": 3272, "script": 53, "vmMs": 25.2244} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.772 | {"attempt": 377318, "frameMs": 0.0197, "milliseconds": 16.7724, "offset": 3272, "script": 53, "vmMs": 16.7526} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.978 | {"attempt": 386433, "frameMs": 0.018, "milliseconds": 16.9779, "offset": 3272, "script": 53, "vmMs": 16.9598} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.135 | {"attempt": 387572, "frameMs": 0.0117, "milliseconds": 20.1354, "offset": 3272, "script": 53, "vmMs": 20.1237} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 28.729 | {"attempt": 391758, "frameMs": 0.0125, "milliseconds": 28.729, "offset": 3272, "script": 53, "vmMs": 28.7164} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 149.668 | {"attempt": 1, "frameMs": 93.6072, "milliseconds": 149.6679, "offset": 652, "script": 17731, "vmMs": 56.0594} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 25.414 | {"attempt": 41313, "frameMs": 24.6739, "milliseconds": 25.4144, "offset": 792, "script": 17731, "vmMs": 0.7404} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.212 | {"attempt": 47843, "frameMs": 16.4602, "milliseconds": 17.2116, "offset": 792, "script": 17731, "vmMs": 0.7512} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 22.039 | {"attempt": 48197, "frameMs": 21.1423, "milliseconds": 22.039, "offset": 792, "script": 17731, "vmMs": 0.8965} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.276 | {"attempt": 49522, "frameMs": 16.6207, "milliseconds": 17.2763, "offset": 792, "script": 17731, "vmMs": 0.6555} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.583 | {"attempt": 50895, "frameMs": 16.8496, "milliseconds": 17.583, "offset": 792, "script": 17731, "vmMs": 0.7331} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 19.530 | {"attempt": 52424, "frameMs": 18.7582, "milliseconds": 19.5302, "offset": 792, "script": 17731, "vmMs": 0.7719} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 20.823 | {"attempt": 53871, "frameMs": 20.164, "milliseconds": 20.8232, "offset": 792, "script": 17731, "vmMs": 0.6591} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 16.682 | {"attempt": 55669, "frameMs": 15.389, "milliseconds": 16.6817, "offset": 792, "script": 17731, "vmMs": 1.2924} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 16.678 | {"attempt": 56101, "frameMs": 15.8613, "milliseconds": 16.6781, "offset": 792, "script": 17731, "vmMs": 0.8167} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 16.842 | {"attempt": 59200, "frameMs": 15.7399, "milliseconds": 16.8423, "offset": 792, "script": 17731, "vmMs": 1.1023} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 16.866 | {"attempt": 59570, "frameMs": 15.6969, "milliseconds": 16.8664, "offset": 792, "script": 17731, "vmMs": 1.1694} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.939 | {"attempt": 62261, "frameMs": 17.2027, "milliseconds": 17.9393, "offset": 792, "script": 17731, "vmMs": 0.7364} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 19.426 | {"attempt": 64611, "frameMs": 18.5895, "milliseconds": 19.4256, "offset": 792, "script": 17731, "vmMs": 0.836} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 19.598 | {"attempt": 65010, "frameMs": 18.7996, "milliseconds": 19.5977, "offset": 792, "script": 17731, "vmMs": 0.798} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 21.564 | {"attempt": 66301, "frameMs": 20.7171, "milliseconds": 21.564, "offset": 792, "script": 17731, "vmMs": 0.8468} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 20.855 | {"attempt": 70449, "frameMs": 20.0447, "milliseconds": 20.855, "offset": 792, "script": 17731, "vmMs": 0.8102} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 26.090 | {"attempt": 81518, "frameMs": 9.2025, "milliseconds": 26.09, "offset": 9936, "script": 17733, "vmMs": 16.8873} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 29.561 | {"attempt": 90355, "frameMs": 0.0171, "milliseconds": 29.561, "offset": 2760, "script": 17738, "vmMs": 29.5439} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 16.939 | {"attempt": 106192, "frameMs": 0.0119, "milliseconds": 16.939, "offset": 2760, "script": 17738, "vmMs": 16.927} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.458 | {"attempt": 120098, "frameMs": 17.436, "milliseconds": 17.4576, "offset": 536348, "script": 109, "vmMs": 0.0216} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.783 | {"attempt": 128251, "frameMs": 18.7489, "milliseconds": 18.7834, "offset": 13776, "script": 109, "vmMs": 0.0344} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.755 | {"attempt": 141474, "frameMs": 17.7402, "milliseconds": 17.7552, "offset": 18092, "script": 109, "vmMs": 0.0149} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 19.353 | {"attempt": 163638, "frameMs": 0.0135, "milliseconds": 19.3527, "offset": 20912, "script": 109, "vmMs": 19.3392} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.637 | {"attempt": 191098, "frameMs": 17.5788, "milliseconds": 17.6367, "offset": 40684, "script": 109, "vmMs": 0.0578} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.152 | {"attempt": 191829, "frameMs": 17.0872, "milliseconds": 17.1522, "offset": 41124, "script": 109, "vmMs": 0.0649} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.451 | {"attempt": 199435, "frameMs": 17.4117, "milliseconds": 17.4509, "offset": 45004, "script": 109, "vmMs": 0.039} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 28.005 | {"attempt": 202083, "frameMs": 27.9837, "milliseconds": 28.0053, "offset": 536348, "script": 109, "vmMs": 0.0215} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.893 | {"attempt": 206160, "frameMs": 18.8565, "milliseconds": 18.8931, "offset": 49428, "script": 109, "vmMs": 0.0365} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 34.480 | {"attempt": 221317, "frameMs": 4.9167, "milliseconds": 34.4795, "offset": 536348, "script": 109, "vmMs": 29.5627} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 22.880 | {"attempt": 254979, "frameMs": 22.8477, "milliseconds": 22.88, "offset": 75344, "script": 109, "vmMs": 0.0322} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.324 | {"attempt": 255422, "frameMs": 18.2831, "milliseconds": 18.3242, "offset": 75376, "script": 109, "vmMs": 0.041} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 29.274 | {"attempt": 258468, "frameMs": 8.1613, "milliseconds": 29.2737, "offset": 1760, "script": 17525, "vmMs": 21.1123} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 1647.628 | {"attempt": 258557, "frameMs": 25.1676, "milliseconds": 1647.6278, "offset": 107724, "script": 11543, "vmMs": 1622.4601} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.064 | {"attempt": 259515, "frameMs": 18.0334, "milliseconds": 18.0635, "offset": 12064, "script": 11543, "vmMs": 0.0299} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.593 | {"attempt": 260057, "frameMs": 18.5532, "milliseconds": 18.5925, "offset": 12472, "script": 11543, "vmMs": 0.0392} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 19.613 | {"attempt": 260079, "frameMs": 19.5662, "milliseconds": 19.6127, "offset": 12472, "script": 11543, "vmMs": 0.0463} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 27.931 | {"attempt": 261741, "frameMs": 27.8924, "milliseconds": 27.9306, "offset": 13392, "script": 11543, "vmMs": 0.0381} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 29.984 | {"attempt": 262077, "frameMs": 29.6135, "milliseconds": 29.9844, "offset": 107724, "script": 11543, "vmMs": 0.3708} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 28.282 | {"attempt": 262078, "frameMs": 28.2352, "milliseconds": 28.282, "offset": 107724, "script": 11543, "vmMs": 0.0464} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 20.707 | {"attempt": 262085, "frameMs": 20.6548, "milliseconds": 20.707, "offset": 107724, "script": 11543, "vmMs": 0.0521} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.730 | {"attempt": 262104, "frameMs": 18.6925, "milliseconds": 18.7302, "offset": 13936, "script": 11543, "vmMs": 0.0375} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.629 | {"attempt": 262115, "frameMs": 17.5911, "milliseconds": 17.6292, "offset": 13936, "script": 11543, "vmMs": 0.038} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 28.602 | {"attempt": 262473, "frameMs": 28.5619, "milliseconds": 28.6016, "offset": 14344, "script": 11543, "vmMs": 0.0395} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.167 | {"attempt": 262900, "frameMs": 18.0466, "milliseconds": 18.1673, "offset": 14516, "script": 11543, "vmMs": 0.1206} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.708 | {"attempt": 263799, "frameMs": 17.6712, "milliseconds": 17.7077, "offset": 14720, "script": 11543, "vmMs": 0.0364} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 21.843 | {"attempt": 265117, "frameMs": 21.8071, "milliseconds": 21.8433, "offset": 14956, "script": 11543, "vmMs": 0.0361} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.098 | {"attempt": 265644, "frameMs": 17.0606, "milliseconds": 17.0982, "offset": 15500, "script": 11543, "vmMs": 0.0375} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 20.520 | {"attempt": 268069, "frameMs": 20.4788, "milliseconds": 20.5201, "offset": 16956, "script": 11543, "vmMs": 0.0412} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.603 | {"attempt": 268721, "frameMs": 18.499, "milliseconds": 18.6031, "offset": 17160, "script": 11543, "vmMs": 0.104} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 19.719 | {"attempt": 268742, "frameMs": 19.6532, "milliseconds": 19.719, "offset": 17160, "script": 11543, "vmMs": 0.0657} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 20.301 | {"attempt": 269509, "frameMs": 20.228, "milliseconds": 20.3014, "offset": 17600, "script": 11543, "vmMs": 0.0732} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 16.741 | {"attempt": 269918, "frameMs": 16.7148, "milliseconds": 16.7407, "offset": 107724, "script": 11543, "vmMs": 0.0258} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 23.151 | {"attempt": 269965, "frameMs": 23.1144, "milliseconds": 23.1505, "offset": 18144, "script": 11543, "vmMs": 0.036} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.375 | {"attempt": 270375, "frameMs": 18.3342, "milliseconds": 18.3747, "offset": 18552, "script": 11543, "vmMs": 0.0404} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.278 | {"attempt": 270787, "frameMs": 17.2537, "milliseconds": 17.2777, "offset": 107724, "script": 11543, "vmMs": 0.0239} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 24.346 | {"attempt": 272853, "frameMs": 10.3368, "milliseconds": 24.3456, "offset": 860, "script": 17524, "vmMs": 14.0086} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 19.720 | {"attempt": 278972, "frameMs": 10.1878, "milliseconds": 19.7196, "offset": 7220, "script": 17524, "vmMs": 9.5317} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 21.691 | {"attempt": 279004, "frameMs": 8.9056, "milliseconds": 21.6911, "offset": 152240, "script": 17735, "vmMs": 12.7854} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 34.020 | {"attempt": 287080, "frameMs": 0.01, "milliseconds": 34.0204, "offset": 202896, "script": 17735, "vmMs": 34.0103} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 106.106 | {"attempt": 287097, "frameMs": 9.2239, "milliseconds": 106.1059, "offset": 28256, "script": 11684, "vmMs": 96.8819} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.469 | {"attempt": 287120, "frameMs": 17.4467, "milliseconds": 17.4694, "offset": 28256, "script": 11684, "vmMs": 0.0226} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 21.834 | {"attempt": 288522, "frameMs": 21.8071, "milliseconds": 21.8337, "offset": 28256, "script": 11684, "vmMs": 0.0265} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.915 | {"attempt": 289358, "frameMs": 0.0076, "milliseconds": 18.915, "offset": 3272, "script": 53, "vmMs": 18.9073} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.149 | {"attempt": 330607, "frameMs": 0.0119, "milliseconds": 17.1488, "offset": 3272, "script": 53, "vmMs": 17.1368} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.341 | {"attempt": 349607, "frameMs": 0.0141, "milliseconds": 17.3412, "offset": 3272, "script": 53, "vmMs": 17.327} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.231 | {"attempt": 362387, "frameMs": 0.0094, "milliseconds": 18.2307, "offset": 3272, "script": 53, "vmMs": 18.2213} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 20.456 | {"attempt": 372020, "frameMs": 0.0115, "milliseconds": 20.4557, "offset": 3272, "script": 53, "vmMs": 20.4441} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 24.736 | {"attempt": 387982, "frameMs": 0.0122, "milliseconds": 24.7362, "offset": 3272, "script": 53, "vmMs": 24.724} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.258 | {"attempt": 532730, "frameMs": 0.0129, "milliseconds": 18.2581, "offset": 3272, "script": 53, "vmMs": 18.2451} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.538 | {"attempt": 533832, "frameMs": 0.0125, "milliseconds": 17.5381, "offset": 3272, "script": 53, "vmMs": 17.5255} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 22.023 | {"attempt": 536706, "frameMs": 0.0118, "milliseconds": 22.0229, "offset": 3272, "script": 53, "vmMs": 22.0111} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.418 | {"attempt": 538226, "frameMs": 0.0111, "milliseconds": 17.4183, "offset": 3272, "script": 53, "vmMs": 17.4072} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.125 | {"attempt": 538227, "frameMs": 0.0111, "milliseconds": 18.1246, "offset": 3272, "script": 53, "vmMs": 18.1134} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 29.475 | {"attempt": 538634, "frameMs": 0.0115, "milliseconds": 29.4748, "offset": 3272, "script": 53, "vmMs": 29.4632} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.684 | {"attempt": 539112, "frameMs": 0.0166, "milliseconds": 17.6837, "offset": 3272, "script": 53, "vmMs": 17.667} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 89.156 | {"attempt": 1, "frameMs": 28.165, "milliseconds": 89.1564, "offset": 652, "script": 17731, "vmMs": 60.9899} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 25.335 | {"attempt": 86961, "frameMs": 7.5557, "milliseconds": 25.3348, "offset": 9936, "script": 17733, "vmMs": 17.779} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 25.827 | {"attempt": 94685, "frameMs": 0.013, "milliseconds": 25.8272, "offset": 2760, "script": 17738, "vmMs": 25.8141} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.401 | {"attempt": 108636, "frameMs": 0.0118, "milliseconds": 19.4012, "offset": 2760, "script": 17738, "vmMs": 19.3893} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 22.185 | {"attempt": 121549, "frameMs": 22.1599, "milliseconds": 22.1847, "offset": 536348, "script": 109, "vmMs": 0.0247} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 22.016 | {"attempt": 121736, "frameMs": 4.7387, "milliseconds": 22.0161, "offset": 536348, "script": 109, "vmMs": 17.2773} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.472 | {"attempt": 175005, "frameMs": 18.4484, "milliseconds": 18.4717, "offset": 536348, "script": 109, "vmMs": 0.0232} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 20.959 | {"attempt": 175393, "frameMs": 20.923, "milliseconds": 20.9592, "offset": 27272, "script": 109, "vmMs": 0.0361} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 23.513 | {"attempt": 175883, "frameMs": 23.4676, "milliseconds": 23.5126, "offset": 27680, "script": 109, "vmMs": 0.0449} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.925 | {"attempt": 179119, "frameMs": 17.8901, "milliseconds": 17.925, "offset": 29512, "script": 109, "vmMs": 0.0348} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 22.817 | {"attempt": 184989, "frameMs": 22.7932, "milliseconds": 22.8168, "offset": 36116, "script": 109, "vmMs": 0.0235} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 23.189 | {"attempt": 189233, "frameMs": 22.3323, "milliseconds": 23.189, "offset": 42432, "script": 109, "vmMs": 0.8566} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.242 | {"attempt": 193545, "frameMs": 18.21, "milliseconds": 18.2419, "offset": 43632, "script": 109, "vmMs": 0.0318} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.220 | {"attempt": 225252, "frameMs": 18.1824, "milliseconds": 18.2198, "offset": 63732, "script": 109, "vmMs": 0.0374} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.876 | {"attempt": 226589, "frameMs": 16.8378, "milliseconds": 16.8761, "offset": 64580, "script": 109, "vmMs": 0.0382} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.130 | {"attempt": 239740, "frameMs": 18.0848, "milliseconds": 18.1298, "offset": 70184, "script": 109, "vmMs": 0.0449} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.764 | {"attempt": 245045, "frameMs": 19.7363, "milliseconds": 19.7642, "offset": 536348, "script": 109, "vmMs": 0.0278} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 21.063 | {"attempt": 245429, "frameMs": 21.0012, "milliseconds": 21.063, "offset": 72700, "script": 109, "vmMs": 0.0617} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 28.168 | {"attempt": 245455, "frameMs": 28.1078, "milliseconds": 28.1684, "offset": 72700, "script": 109, "vmMs": 0.0605} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 29.747 | {"attempt": 254509, "frameMs": 8.4913, "milliseconds": 29.7471, "offset": 1760, "script": 17525, "vmMs": 21.2556} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 1447.372 | {"attempt": 254595, "frameMs": 29.4283, "milliseconds": 1447.3719, "offset": 107724, "script": 11543, "vmMs": 1417.9435} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.052 | {"attempt": 261578, "frameMs": 17.0289, "milliseconds": 17.0523, "offset": 107724, "script": 11543, "vmMs": 0.0233} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 24.976 | {"attempt": 268039, "frameMs": 11.102, "milliseconds": 24.9763, "offset": 860, "script": 17524, "vmMs": 13.8741} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.525 | {"attempt": 274065, "frameMs": 9.7824, "milliseconds": 19.525, "offset": 7220, "script": 17524, "vmMs": 9.7425} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 20.620 | {"attempt": 274096, "frameMs": 9.5052, "milliseconds": 20.6198, "offset": 152240, "script": 17735, "vmMs": 11.1145} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 36.131 | {"attempt": 282036, "frameMs": 0.0105, "milliseconds": 36.1311, "offset": 202896, "script": 17735, "vmMs": 36.1206} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.809 | {"attempt": 282051, "frameMs": 0.0164, "milliseconds": 16.8092, "offset": 202896, "script": 17735, "vmMs": 16.7928} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 76.105 | {"attempt": 282052, "frameMs": 8.9389, "milliseconds": 76.105, "offset": 28256, "script": 11684, "vmMs": 67.166} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 25.157 | {"attempt": 282100, "frameMs": 25.1142, "milliseconds": 25.1565, "offset": 10744, "script": 11684, "vmMs": 0.0422} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.871 | {"attempt": 282600, "frameMs": 18.8352, "milliseconds": 18.8709, "offset": 11152, "script": 11684, "vmMs": 0.0356} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 23.721 | {"attempt": 282631, "frameMs": 23.6865, "milliseconds": 23.7207, "offset": 11152, "script": 11684, "vmMs": 0.0341} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.245 | {"attempt": 282996, "frameMs": 19.2091, "milliseconds": 19.2454, "offset": 11184, "script": 11684, "vmMs": 0.0362} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.545 | {"attempt": 284435, "frameMs": 0.0135, "milliseconds": 18.5446, "offset": 1656, "script": 17623, "vmMs": 18.531} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.845 | {"attempt": 284466, "frameMs": 0.0079, "milliseconds": 18.845, "offset": 3272, "script": 53, "vmMs": 18.8371} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 24.787 | {"attempt": 287297, "frameMs": 0.01, "milliseconds": 24.7868, "offset": 2304, "script": 17623, "vmMs": 24.7767} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.561 | {"attempt": 287319, "frameMs": 0.0213, "milliseconds": 19.561, "offset": 1504, "script": 17623, "vmMs": 19.5395} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.407 | {"attempt": 287331, "frameMs": 0.0278, "milliseconds": 17.4072, "offset": 1504, "script": 17623, "vmMs": 17.3792} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 30.090 | {"attempt": 287339, "frameMs": 9.1555, "milliseconds": 30.0897, "offset": 28256, "script": 11684, "vmMs": 20.9341} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.888 | {"attempt": 290144, "frameMs": 18.8515, "milliseconds": 18.8878, "offset": 14920, "script": 11684, "vmMs": 0.0362} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.457 | {"attempt": 296743, "frameMs": 0.0135, "milliseconds": 17.4568, "offset": 19936, "script": 17735, "vmMs": 17.4433} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.976 | {"attempt": 296760, "frameMs": 13.0518, "milliseconds": 16.9757, "offset": 116288, "script": 17735, "vmMs": 3.9238} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 78.271 | {"attempt": 296790, "frameMs": 9.5034, "milliseconds": 78.2714, "offset": 116288, "script": 17735, "vmMs": 68.7678} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 45.535 | {"attempt": 296820, "frameMs": 10.9591, "milliseconds": 45.5352, "offset": 116288, "script": 17735, "vmMs": 34.576} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 23.480 | {"attempt": 296851, "frameMs": 9.6855, "milliseconds": 23.4799, "offset": 85488, "script": 17735, "vmMs": 13.7943} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.396 | {"attempt": 296872, "frameMs": 9.6806, "milliseconds": 19.3964, "offset": 161824, "script": 17735, "vmMs": 9.7157} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 24.576 | {"attempt": 296874, "frameMs": 8.8117, "milliseconds": 24.5761, "offset": 152240, "script": 17735, "vmMs": 15.7643} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 22.457 | {"attempt": 304934, "frameMs": 10.4769, "milliseconds": 22.4568, "offset": 116288, "script": 17735, "vmMs": 11.9798} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 82.089 | {"attempt": 313439, "frameMs": 8.7669, "milliseconds": 82.0889, "offset": 116288, "script": 17735, "vmMs": 73.3219} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 53.422 | {"attempt": 313467, "frameMs": 8.6349, "milliseconds": 53.4216, "offset": 85488, "script": 17735, "vmMs": 44.7866} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 21.295 | {"attempt": 313489, "frameMs": 9.55, "milliseconds": 21.2949, "offset": 161824, "script": 17735, "vmMs": 11.7447} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 25.088 | {"attempt": 313491, "frameMs": 9.8378, "milliseconds": 25.0884, "offset": 152240, "script": 17735, "vmMs": 15.2505} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.390 | {"attempt": 351930, "frameMs": 0.0167, "milliseconds": 17.3901, "offset": 21124, "script": 17735, "vmMs": 17.3733} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.311 | {"attempt": 367911, "frameMs": 18.2865, "milliseconds": 18.3106, "offset": 33004, "script": 17735, "vmMs": 0.0239} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 23.427 | {"attempt": 369138, "frameMs": 10.9599, "milliseconds": 23.427, "offset": 116288, "script": 17735, "vmMs": 12.467} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 28.784 | {"attempt": 369196, "frameMs": 0.0111, "milliseconds": 28.7837, "offset": 202896, "script": 17735, "vmMs": 28.7726} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 989.829 | {"attempt": 369212, "frameMs": 8.3986, "milliseconds": 989.8294, "offset": 64820, "script": 11685, "vmMs": 981.4307} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.425 | {"attempt": 371557, "frameMs": 0.0102, "milliseconds": 17.4247, "offset": 19936, "script": 17735, "vmMs": 17.4145} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 74.532 | {"attempt": 371574, "frameMs": 10.6423, "milliseconds": 74.532, "offset": 116288, "script": 17735, "vmMs": 63.8896} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 50.864 | {"attempt": 371604, "frameMs": 8.3564, "milliseconds": 50.8635, "offset": 85488, "script": 17735, "vmMs": 42.5071} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 21.405 | {"attempt": 371625, "frameMs": 10.0666, "milliseconds": 21.4047, "offset": 161824, "script": 17735, "vmMs": 11.338} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 25.091 | {"attempt": 371627, "frameMs": 9.8322, "milliseconds": 25.0908, "offset": 152240, "script": 17735, "vmMs": 15.2584} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 24.286 | {"attempt": 387469, "frameMs": 12.5542, "milliseconds": 24.2862, "offset": 50576, "script": 17735, "vmMs": 11.7319} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 83.123 | {"attempt": 387471, "frameMs": 10.7124, "milliseconds": 83.123, "offset": 116288, "script": 17735, "vmMs": 72.4105} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.901 | {"attempt": 387472, "frameMs": 18.876, "milliseconds": 18.9009, "offset": 116288, "script": 17735, "vmMs": 0.0248} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 58.967 | {"attempt": 387529, "frameMs": 11.1327, "milliseconds": 58.9665, "offset": 85488, "script": 17735, "vmMs": 47.8337} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 21.240 | {"attempt": 387550, "frameMs": 11.2344, "milliseconds": 21.2402, "offset": 161824, "script": 17735, "vmMs": 10.0056} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 25.535 | {"attempt": 387552, "frameMs": 9.7221, "milliseconds": 25.5353, "offset": 152240, "script": 17735, "vmMs": 15.8131} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 24.672 | {"attempt": 429515, "frameMs": 11.8777, "milliseconds": 24.672, "offset": 116288, "script": 17735, "vmMs": 12.7942} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 23.431 | {"attempt": 429520, "frameMs": 23.4084, "milliseconds": 23.4312, "offset": 116288, "script": 17735, "vmMs": 0.0227} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 20.456 | {"attempt": 429536, "frameMs": 20.4309, "milliseconds": 20.4557, "offset": 116288, "script": 17735, "vmMs": 0.0247} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 28.259 | {"attempt": 429540, "frameMs": 10.2693, "milliseconds": 28.2595, "offset": 5104, "script": 13375, "vmMs": 17.99} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 23.303 | {"attempt": 433524, "frameMs": 0.0105, "milliseconds": 23.3028, "offset": 2240, "script": 17534, "vmMs": 23.2922} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.175 | {"attempt": 538381, "frameMs": 0.0121, "milliseconds": 17.1752, "offset": 2240, "script": 17534, "vmMs": 17.163} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 39.209 | {"attempt": 542685, "frameMs": 0.0121, "milliseconds": 39.2092, "offset": 202896, "script": 17735, "vmMs": 39.197} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.438 | {"attempt": 542696, "frameMs": 0.0122, "milliseconds": 18.4376, "offset": 202896, "script": 17735, "vmMs": 18.4254} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 240.699 | {"attempt": 542697, "frameMs": 15.509, "milliseconds": 240.6991, "offset": 63128, "script": 11703, "vmMs": 225.19} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 73.094 | {"attempt": 548433, "frameMs": 11.9502, "milliseconds": 73.0945, "offset": 116288, "script": 17735, "vmMs": 61.1442} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 44.489 | {"attempt": 548493, "frameMs": 9.4306, "milliseconds": 44.4889, "offset": 116288, "script": 17735, "vmMs": 35.0581} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 22.346 | {"attempt": 548524, "frameMs": 8.8506, "milliseconds": 22.3463, "offset": 85488, "script": 17735, "vmMs": 13.4956} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.041 | {"attempt": 548545, "frameMs": 9.8146, "milliseconds": 19.0408, "offset": 161824, "script": 17735, "vmMs": 9.2261} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 24.961 | {"attempt": 548547, "frameMs": 9.7034, "milliseconds": 24.961, "offset": 152240, "script": 17735, "vmMs": 15.2575} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 22.409 | {"attempt": 564077, "frameMs": 10.2344, "milliseconds": 22.4093, "offset": 50576, "script": 17735, "vmMs": 12.1747} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.564 | {"attempt": 635906, "frameMs": 0.0113, "milliseconds": 17.5644, "offset": 2240, "script": 17534, "vmMs": 17.553} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 119.252 | {"attempt": 636009, "frameMs": 10.9159, "milliseconds": 119.2516, "offset": 116288, "script": 17735, "vmMs": 108.3356} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 24.430 | {"attempt": 636034, "frameMs": 24.4079, "milliseconds": 24.4303, "offset": 116288, "script": 17735, "vmMs": 0.0223} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 65.080 | {"attempt": 636051, "frameMs": 10.8339, "milliseconds": 65.0804, "offset": 116288, "script": 17735, "vmMs": 54.2463} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 35.831 | {"attempt": 636072, "frameMs": 10.799, "milliseconds": 35.8312, "offset": 85488, "script": 17735, "vmMs": 25.0322} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 24.158 | {"attempt": 636087, "frameMs": 11.1023, "milliseconds": 24.1581, "offset": 161824, "script": 17735, "vmMs": 13.0557} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 38.484 | {"attempt": 636089, "frameMs": 11.2619, "milliseconds": 38.4845, "offset": 152240, "script": 17735, "vmMs": 27.2225} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.975 | {"attempt": 636091, "frameMs": 0.0094, "milliseconds": 17.9754, "offset": 21124, "script": 17735, "vmMs": 17.966} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 28.262 | {"attempt": 675575, "frameMs": 13.3342, "milliseconds": 28.262, "offset": 116288, "script": 17735, "vmMs": 14.9277} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 26.317 | {"attempt": 675661, "frameMs": 0.0099, "milliseconds": 26.3174, "offset": 202896, "script": 17735, "vmMs": 26.3075} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.394 | {"attempt": 678009, "frameMs": 0.0106, "milliseconds": 18.3938, "offset": 19936, "script": 17735, "vmMs": 18.3832} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 74.591 | {"attempt": 678026, "frameMs": 9.8473, "milliseconds": 74.5911, "offset": 116288, "script": 17735, "vmMs": 64.7437} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 53.258 | {"attempt": 678085, "frameMs": 8.1083, "milliseconds": 53.2584, "offset": 85488, "script": 17735, "vmMs": 45.15} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 20.319 | {"attempt": 678107, "frameMs": 9.6872, "milliseconds": 20.3194, "offset": 161824, "script": 17735, "vmMs": 10.6321} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 26.139 | {"attempt": 678128, "frameMs": 9.8687, "milliseconds": 26.1388, "offset": 152240, "script": 17735, "vmMs": 16.27} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 20.081 | {"attempt": 694351, "frameMs": 10.1156, "milliseconds": 20.0811, "offset": 50576, "script": 17735, "vmMs": 9.9654} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 74.466 | {"attempt": 694353, "frameMs": 9.5794, "milliseconds": 74.4661, "offset": 116288, "script": 17735, "vmMs": 64.8865} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 26.042 | {"attempt": 694383, "frameMs": 10.0786, "milliseconds": 26.0424, "offset": 116288, "script": 17735, "vmMs": 15.9637} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 44.377 | {"attempt": 694444, "frameMs": 9.1523, "milliseconds": 44.3765, "offset": 116288, "script": 17735, "vmMs": 35.224} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 22.945 | {"attempt": 694474, "frameMs": 9.5382, "milliseconds": 22.9446, "offset": 85488, "script": 17735, "vmMs": 13.4063} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 21.569 | {"attempt": 694495, "frameMs": 9.8191, "milliseconds": 21.5692, "offset": 161824, "script": 17735, "vmMs": 11.75} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 25.700 | {"attempt": 694497, "frameMs": 9.86, "milliseconds": 25.7002, "offset": 152240, "script": 17735, "vmMs": 15.8401} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.707 | {"attempt": 753418, "frameMs": 0.0112, "milliseconds": 16.7069, "offset": 1420, "script": 17535, "vmMs": 16.6957} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 33.748 | {"attempt": 758167, "frameMs": 12.6067, "milliseconds": 33.7475, "offset": 116288, "script": 17735, "vmMs": 21.1407} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 25.683 | {"attempt": 758225, "frameMs": 0.0101, "milliseconds": 25.6835, "offset": 202896, "script": 17735, "vmMs": 25.6733} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.257 | {"attempt": 759369, "frameMs": 17.2204, "milliseconds": 17.2573, "offset": 19456, "script": 11685, "vmMs": 0.0368} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.881 | {"attempt": 760219, "frameMs": 16.8426, "milliseconds": 16.8813, "offset": 19896, "script": 11685, "vmMs": 0.0386} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.202 | {"attempt": 760239, "frameMs": 17.1645, "milliseconds": 17.202, "offset": 19896, "script": 11685, "vmMs": 0.0374} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 25.977 | {"attempt": 760258, "frameMs": 25.9389, "milliseconds": 25.9767, "offset": 19896, "script": 11685, "vmMs": 0.0377} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.970 | {"attempt": 760581, "frameMs": 17.9355, "milliseconds": 17.9702, "offset": 19928, "script": 11685, "vmMs": 0.0346} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 24.279 | {"attempt": 764185, "frameMs": 24.2341, "milliseconds": 24.2785, "offset": 24572, "script": 11685, "vmMs": 0.0443} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 31.898 | {"attempt": 764997, "frameMs": 31.8729, "milliseconds": 31.8983, "offset": 25248, "script": 11685, "vmMs": 0.0253} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 21.831 | {"attempt": 765017, "frameMs": 21.8095, "milliseconds": 21.8313, "offset": 25248, "script": 11685, "vmMs": 0.0217} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.588 | {"attempt": 765039, "frameMs": 0.0131, "milliseconds": 17.5881, "offset": 19936, "script": 17735, "vmMs": 17.5749} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 503.317 | {"attempt": 765074, "frameMs": 11.515, "milliseconds": 503.317, "offset": 56008, "script": 11754, "vmMs": 491.8019} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.901 | {"attempt": 767543, "frameMs": 0.0119, "milliseconds": 17.9013, "offset": 1656, "script": 17623, "vmMs": 17.8893} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.498 | {"attempt": 767584, "frameMs": 0.0112, "milliseconds": 19.4976, "offset": 3272, "script": 53, "vmMs": 19.4863} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 24.564 | {"attempt": 769751, "frameMs": 0.0074, "milliseconds": 24.5637, "offset": 2304, "script": 17623, "vmMs": 24.5562} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.667 | {"attempt": 769773, "frameMs": 0.0135, "milliseconds": 18.667, "offset": 1504, "script": 17623, "vmMs": 18.6535} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 28.889 | {"attempt": 769793, "frameMs": 9.5048, "milliseconds": 28.8885, "offset": 56008, "script": 11754, "vmMs": 19.3835} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.904 | {"attempt": 771090, "frameMs": 16.8691, "milliseconds": 16.904, "offset": 56008, "script": 11754, "vmMs": 0.0348} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 22.342 | {"attempt": 774145, "frameMs": 22.3054, "milliseconds": 22.342, "offset": 17232, "script": 11754, "vmMs": 0.0365} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 23.605 | {"attempt": 774557, "frameMs": 23.5687, "milliseconds": 23.6051, "offset": 17640, "script": 11754, "vmMs": 0.0363} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.788 | {"attempt": 783359, "frameMs": 0.0122, "milliseconds": 19.7881, "offset": 1656, "script": 17623, "vmMs": 19.7759} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.948 | {"attempt": 783377, "frameMs": 0.0135, "milliseconds": 19.9476, "offset": 1656, "script": 17623, "vmMs": 19.934} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 22.160 | {"attempt": 783400, "frameMs": 0.0099, "milliseconds": 22.1604, "offset": 3272, "script": 53, "vmMs": 22.1504} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 26.498 | {"attempt": 785661, "frameMs": 0.0147, "milliseconds": 26.4981, "offset": 2304, "script": 17623, "vmMs": 26.4834} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 21.971 | {"attempt": 785683, "frameMs": 0.0113, "milliseconds": 21.9708, "offset": 1504, "script": 17623, "vmMs": 21.9594} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 28.091 | {"attempt": 785703, "frameMs": 8.5887, "milliseconds": 28.0913, "offset": 24416, "script": 11754, "vmMs": 19.5025} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 22.875 | {"attempt": 789446, "frameMs": 22.8471, "milliseconds": 22.8746, "offset": 56008, "script": 11754, "vmMs": 0.0274} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.976 | {"attempt": 789457, "frameMs": 17.9471, "milliseconds": 17.9755, "offset": 56008, "script": 11754, "vmMs": 0.0283} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 20.234 | {"attempt": 789461, "frameMs": 20.1938, "milliseconds": 20.2337, "offset": 18656, "script": 11754, "vmMs": 0.0398} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.763 | {"attempt": 789870, "frameMs": 16.7208, "milliseconds": 16.7626, "offset": 19064, "script": 11754, "vmMs": 0.0417} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.988 | {"attempt": 791333, "frameMs": 19.9446, "milliseconds": 19.9875, "offset": 19944, "script": 11754, "vmMs": 0.0429} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.623 | {"attempt": 791939, "frameMs": 19.5831, "milliseconds": 19.623, "offset": 20384, "script": 11754, "vmMs": 0.0398} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.333 | {"attempt": 795723, "frameMs": 0.0125, "milliseconds": 17.333, "offset": 1656, "script": 17623, "vmMs": 17.3204} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.604 | {"attempt": 795764, "frameMs": 0.0129, "milliseconds": 19.6044, "offset": 3272, "script": 53, "vmMs": 19.5915} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 25.191 | {"attempt": 797978, "frameMs": 0.0091, "milliseconds": 25.1912, "offset": 2304, "script": 17623, "vmMs": 25.1821} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.852 | {"attempt": 798000, "frameMs": 0.0122, "milliseconds": 18.8524, "offset": 1504, "script": 17623, "vmMs": 18.8402} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 33.284 | {"attempt": 798020, "frameMs": 11.4533, "milliseconds": 33.2842, "offset": 56008, "script": 11754, "vmMs": 21.8307} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.317 | {"attempt": 798041, "frameMs": 18.2949, "milliseconds": 18.3174, "offset": 56008, "script": 11754, "vmMs": 0.0224} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.069 | {"attempt": 799024, "frameMs": 0.0135, "milliseconds": 18.0691, "offset": 19936, "script": 17735, "vmMs": 18.0555} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16552.972 | {"attempt": 799041, "frameMs": 13.5267, "milliseconds": 16552.9716, "offset": 16268, "script": 17551, "vmMs": 16539.4448} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 20.666 | {"attempt": 799207, "frameMs": 0.0152, "milliseconds": 20.6655, "offset": 62088, "script": 17551, "vmMs": 20.6502} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.905 | {"attempt": 805586, "frameMs": 0.0259, "milliseconds": 16.9051, "offset": 62088, "script": 17551, "vmMs": 16.8792} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.768 | {"attempt": 805588, "frameMs": 0.0223, "milliseconds": 16.7683, "offset": 62088, "script": 17551, "vmMs": 16.7459} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.752 | {"attempt": 805592, "frameMs": 0.0264, "milliseconds": 16.7521, "offset": 62088, "script": 17551, "vmMs": 16.7257} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.830 | {"attempt": 805614, "frameMs": 0.012, "milliseconds": 16.83, "offset": 62088, "script": 17551, "vmMs": 16.8179} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.121 | {"attempt": 805616, "frameMs": 0.0121, "milliseconds": 19.1207, "offset": 62088, "script": 17551, "vmMs": 19.1086} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.616 | {"attempt": 805623, "frameMs": 0.0135, "milliseconds": 17.6163, "offset": 62088, "script": 17551, "vmMs": 17.6027} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.480 | {"attempt": 805634, "frameMs": 0.0133, "milliseconds": 17.4805, "offset": 62088, "script": 17551, "vmMs": 17.4672} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.778 | {"attempt": 811302, "frameMs": 0.0127, "milliseconds": 17.7778, "offset": 62088, "script": 17551, "vmMs": 17.7651} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.796 | {"attempt": 811304, "frameMs": 0.0134, "milliseconds": 16.7958, "offset": 62088, "script": 17551, "vmMs": 16.7824} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.491 | {"attempt": 811315, "frameMs": 0.0134, "milliseconds": 17.4912, "offset": 62088, "script": 17551, "vmMs": 17.4778} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.941 | {"attempt": 811323, "frameMs": 0.03, "milliseconds": 16.9413, "offset": 62088, "script": 17551, "vmMs": 16.9112} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.890 | {"attempt": 811329, "frameMs": 0.0186, "milliseconds": 16.8903, "offset": 62088, "script": 17551, "vmMs": 16.8716} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.554 | {"attempt": 811336, "frameMs": 0.0143, "milliseconds": 18.5544, "offset": 62088, "script": 17551, "vmMs": 18.54} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.740 | {"attempt": 811348, "frameMs": 0.0143, "milliseconds": 16.7401, "offset": 62088, "script": 17551, "vmMs": 16.7257} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.669 | {"attempt": 811353, "frameMs": 0.0155, "milliseconds": 17.6688, "offset": 62088, "script": 17551, "vmMs": 17.6532} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.741 | {"attempt": 816914, "frameMs": 0.0183, "milliseconds": 16.7406, "offset": 62088, "script": 17551, "vmMs": 16.7223} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.107 | {"attempt": 816920, "frameMs": 0.0084, "milliseconds": 18.1066, "offset": 62088, "script": 17551, "vmMs": 18.0981} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.912 | {"attempt": 816932, "frameMs": 0.0258, "milliseconds": 16.9119, "offset": 62088, "script": 17551, "vmMs": 16.886} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 21.326 | {"attempt": 816936, "frameMs": 0.0117, "milliseconds": 21.3255, "offset": 62088, "script": 17551, "vmMs": 21.3137} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.399 | {"attempt": 816944, "frameMs": 0.0135, "milliseconds": 17.3988, "offset": 62088, "script": 17551, "vmMs": 17.3852} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.702 | {"attempt": 816967, "frameMs": 0.0121, "milliseconds": 16.7016, "offset": 62088, "script": 17551, "vmMs": 16.6895} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 21.926 | {"attempt": 816970, "frameMs": 21.9017, "milliseconds": 21.9259, "offset": 53564, "script": 17551, "vmMs": 0.024} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 44.689 | {"attempt": 816997, "frameMs": 0.0139, "milliseconds": 44.6889, "offset": 2104, "script": 13376, "vmMs": 44.6749} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 31.101 | {"attempt": 816998, "frameMs": 0.0138, "milliseconds": 31.1006, "offset": 2104, "script": 13376, "vmMs": 31.0867} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 32.951 | {"attempt": 816999, "frameMs": 0.0138, "milliseconds": 32.9514, "offset": 2104, "script": 13376, "vmMs": 32.9375} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 31.093 | {"attempt": 817000, "frameMs": 0.0121, "milliseconds": 31.0931, "offset": 2104, "script": 13376, "vmMs": 31.081} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 44.671 | {"attempt": 817001, "frameMs": 0.0122, "milliseconds": 44.671, "offset": 2104, "script": 13376, "vmMs": 44.6588} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 20.346 | {"attempt": 817002, "frameMs": 0.013, "milliseconds": 20.3459, "offset": 2104, "script": 13376, "vmMs": 20.3329} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 33.052 | {"attempt": 817003, "frameMs": 0.0135, "milliseconds": 33.0516, "offset": 2104, "script": 13376, "vmMs": 33.0381} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 32.687 | {"attempt": 817004, "frameMs": 0.0137, "milliseconds": 32.6872, "offset": 2104, "script": 13376, "vmMs": 32.6734} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 31.860 | {"attempt": 817005, "frameMs": 0.0135, "milliseconds": 31.8601, "offset": 2104, "script": 13376, "vmMs": 31.8466} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 34.025 | {"attempt": 817006, "frameMs": 0.0137, "milliseconds": 34.0245, "offset": 2104, "script": 13376, "vmMs": 34.0107} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 32.196 | {"attempt": 817007, "frameMs": 0.0133, "milliseconds": 32.196, "offset": 2104, "script": 13376, "vmMs": 32.1827} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 28.735 | {"attempt": 817008, "frameMs": 0.0137, "milliseconds": 28.7349, "offset": 2104, "script": 13376, "vmMs": 28.7212} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 34.894 | {"attempt": 817009, "frameMs": 0.0209, "milliseconds": 34.8935, "offset": 2104, "script": 13376, "vmMs": 34.8725} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 31.232 | {"attempt": 817010, "frameMs": 0.0149, "milliseconds": 31.2315, "offset": 2104, "script": 13376, "vmMs": 31.2166} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 31.887 | {"attempt": 817011, "frameMs": 0.0136, "milliseconds": 31.887, "offset": 2104, "script": 13376, "vmMs": 31.8734} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 33.466 | {"attempt": 817012, "frameMs": 0.0132, "milliseconds": 33.4659, "offset": 2104, "script": 13376, "vmMs": 33.4526} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 32.104 | {"attempt": 817013, "frameMs": 0.0152, "milliseconds": 32.1042, "offset": 2104, "script": 13376, "vmMs": 32.0889} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 30.407 | {"attempt": 817014, "frameMs": 0.0137, "milliseconds": 30.4066, "offset": 2104, "script": 13376, "vmMs": 30.3929} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 32.626 | {"attempt": 817015, "frameMs": 0.0269, "milliseconds": 32.6261, "offset": 2104, "script": 13376, "vmMs": 32.5991} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 32.210 | {"attempt": 817016, "frameMs": 0.0143, "milliseconds": 32.2098, "offset": 2104, "script": 13376, "vmMs": 32.1955} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.729 | {"attempt": 819475, "frameMs": 0.0095, "milliseconds": 16.7292, "offset": 4436, "script": 13376, "vmMs": 16.7197} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 31.036 | {"attempt": 821486, "frameMs": 15.68, "milliseconds": 31.0356, "offset": 532, "script": 13378, "vmMs": 15.3555} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.178 | {"attempt": 821488, "frameMs": 19.1546, "milliseconds": 19.1777, "offset": 532, "script": 13378, "vmMs": 0.023} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 22.434 | {"attempt": 831965, "frameMs": 11.5472, "milliseconds": 22.4336, "offset": 9872, "script": 13378, "vmMs": 10.8863} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 101.896 | {"attempt": 832081, "frameMs": 9.5012, "milliseconds": 101.8962, "offset": 48268, "script": 11802, "vmMs": 92.3949} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.714 | {"attempt": 836285, "frameMs": 16.6907, "milliseconds": 16.7138, "offset": 48268, "script": 11802, "vmMs": 0.023} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.477 | {"attempt": 838332, "frameMs": 19.4393, "milliseconds": 19.4775, "offset": 15228, "script": 11802, "vmMs": 0.0381} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.761 | {"attempt": 840547, "frameMs": 16.7181, "milliseconds": 16.7611, "offset": 16652, "script": 11802, "vmMs": 0.0429} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.711 | {"attempt": 841063, "frameMs": 0.0137, "milliseconds": 18.7112, "offset": 19936, "script": 17735, "vmMs": 18.6974} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 73.753 | {"attempt": 841101, "frameMs": 8.8975, "milliseconds": 73.7528, "offset": 116288, "script": 17735, "vmMs": 64.8552} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 24.121 | {"attempt": 841131, "frameMs": 9.7312, "milliseconds": 24.1209, "offset": 116288, "script": 17735, "vmMs": 14.3896} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 45.117 | {"attempt": 841193, "frameMs": 8.8813, "milliseconds": 45.1169, "offset": 85488, "script": 17735, "vmMs": 36.2355} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 20.440 | {"attempt": 841214, "frameMs": 9.4574, "milliseconds": 20.4399, "offset": 161824, "script": 17735, "vmMs": 10.9824} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 25.267 | {"attempt": 841216, "frameMs": 9.8429, "milliseconds": 25.2674, "offset": 152240, "script": 17735, "vmMs": 15.4244} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 79.018 | {"attempt": 1, "frameMs": 25.2666, "milliseconds": 79.018, "offset": 652, "script": 17731, "vmMs": 53.7497} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 27.100 | {"attempt": 89797, "frameMs": 7.4245, "milliseconds": 27.0997, "offset": 9936, "script": 17733, "vmMs": 19.6751} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 29.952 | {"attempt": 98833, "frameMs": 0.0105, "milliseconds": 29.9517, "offset": 2760, "script": 17738, "vmMs": 29.9412} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.743 | {"attempt": 114559, "frameMs": 0.01, "milliseconds": 18.7434, "offset": 2760, "script": 17738, "vmMs": 18.7334} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 23.068 | {"attempt": 174199, "frameMs": 20.7737, "milliseconds": 23.0677, "offset": 536348, "script": 109, "vmMs": 2.2939} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.578 | {"attempt": 178553, "frameMs": 18.5346, "milliseconds": 18.5783, "offset": 25980, "script": 109, "vmMs": 0.0435} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.521 | {"attempt": 179298, "frameMs": 18.4969, "milliseconds": 18.5214, "offset": 536348, "script": 109, "vmMs": 0.0244} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.199 | {"attempt": 179325, "frameMs": 21.1761, "milliseconds": 21.1993, "offset": 536348, "script": 109, "vmMs": 0.0231} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.947 | {"attempt": 188563, "frameMs": 21.9065, "milliseconds": 21.9474, "offset": 31920, "script": 109, "vmMs": 0.0407} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 22.019 | {"attempt": 189092, "frameMs": 21.9611, "milliseconds": 22.0189, "offset": 536348, "script": 109, "vmMs": 0.0577} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.551 | {"attempt": 189245, "frameMs": 18.5248, "milliseconds": 18.5506, "offset": 36116, "script": 109, "vmMs": 0.0257} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.754 | {"attempt": 189274, "frameMs": 16.7328, "milliseconds": 16.7538, "offset": 38912, "script": 109, "vmMs": 0.0209} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.184 | {"attempt": 200404, "frameMs": 19.1185, "milliseconds": 19.1843, "offset": 47064, "script": 109, "vmMs": 0.0657} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.995 | {"attempt": 201112, "frameMs": 20.9555, "milliseconds": 20.9946, "offset": 47504, "script": 109, "vmMs": 0.039} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.591 | {"attempt": 202882, "frameMs": 19.5517, "milliseconds": 19.5909, "offset": 48852, "script": 109, "vmMs": 0.039} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.531 | {"attempt": 203764, "frameMs": 16.3876, "milliseconds": 17.5307, "offset": 49428, "script": 109, "vmMs": 1.143} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.605 | {"attempt": 203791, "frameMs": 21.5542, "milliseconds": 21.6052, "offset": 49428, "script": 109, "vmMs": 0.0505} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 22.037 | {"attempt": 203815, "frameMs": 21.9987, "milliseconds": 22.0371, "offset": 49428, "script": 109, "vmMs": 0.0383} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.015 | {"attempt": 204546, "frameMs": 17.9823, "milliseconds": 18.0154, "offset": 49868, "script": 109, "vmMs": 0.033} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.925 | {"attempt": 204990, "frameMs": 17.886, "milliseconds": 17.9248, "offset": 50276, "script": 109, "vmMs": 0.0387} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.885 | {"attempt": 205371, "frameMs": 20.8191, "milliseconds": 20.8853, "offset": 50448, "script": 109, "vmMs": 0.0661} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.735 | {"attempt": 205398, "frameMs": 18.6544, "milliseconds": 18.7346, "offset": 50448, "script": 109, "vmMs": 0.0801} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 26.451 | {"attempt": 206589, "frameMs": 26.4124, "milliseconds": 26.4507, "offset": 51336, "script": 109, "vmMs": 0.0382} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 23.673 | {"attempt": 207586, "frameMs": 23.6329, "milliseconds": 23.6726, "offset": 52620, "script": 109, "vmMs": 0.0395} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.378 | {"attempt": 207995, "frameMs": 20.3435, "milliseconds": 20.3784, "offset": 53028, "script": 109, "vmMs": 0.0348} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.790 | {"attempt": 208661, "frameMs": 16.7595, "milliseconds": 16.7895, "offset": 536348, "script": 109, "vmMs": 0.0298} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.102 | {"attempt": 209105, "frameMs": 20.0678, "milliseconds": 20.1022, "offset": 54344, "script": 109, "vmMs": 0.0343} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 23.472 | {"attempt": 213910, "frameMs": 23.4344, "milliseconds": 23.472, "offset": 57756, "script": 109, "vmMs": 0.0375} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.840 | {"attempt": 214623, "frameMs": 20.8007, "milliseconds": 20.8404, "offset": 58388, "script": 109, "vmMs": 0.0396} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.473 | {"attempt": 214977, "frameMs": 21.4376, "milliseconds": 21.4734, "offset": 58420, "script": 109, "vmMs": 0.0357} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.974 | {"attempt": 243394, "frameMs": 21.9358, "milliseconds": 21.9743, "offset": 75172, "script": 109, "vmMs": 0.0384} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.672 | {"attempt": 243952, "frameMs": 17.6138, "milliseconds": 17.6722, "offset": 75344, "script": 109, "vmMs": 0.0583} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 31.281 | {"attempt": 247082, "frameMs": 9.7042, "milliseconds": 31.2807, "offset": 1760, "script": 17525, "vmMs": 21.5764} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 1556.927 | {"attempt": 247161, "frameMs": 24.7165, "milliseconds": 1556.9271, "offset": 107724, "script": 11543, "vmMs": 1532.2105} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.709 | {"attempt": 261432, "frameMs": 0.0109, "milliseconds": 18.7087, "offset": 19936, "script": 17735, "vmMs": 18.6977} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.712 | {"attempt": 261446, "frameMs": 0.012, "milliseconds": 16.712, "offset": 19936, "script": 17735, "vmMs": 16.7} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 25.691 | {"attempt": 261447, "frameMs": 11.5321, "milliseconds": 25.6912, "offset": 860, "script": 17524, "vmMs": 14.159} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.214 | {"attempt": 267443, "frameMs": 9.7535, "milliseconds": 19.2142, "offset": 7220, "script": 17524, "vmMs": 9.4607} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.745 | {"attempt": 267475, "frameMs": 8.93, "milliseconds": 19.7451, "offset": 152240, "script": 17735, "vmMs": 10.815} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 36.243 | {"attempt": 273077, "frameMs": 0.0414, "milliseconds": 36.2432, "offset": 202896, "script": 17735, "vmMs": 36.2017} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 83.649 | {"attempt": 273094, "frameMs": 10.3206, "milliseconds": 83.6486, "offset": 28256, "script": 11684, "vmMs": 73.3279} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.856 | {"attempt": 275061, "frameMs": 0.0344, "milliseconds": 16.8561, "offset": 1656, "script": 17623, "vmMs": 16.8217} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.497 | {"attempt": 275072, "frameMs": 0.0437, "milliseconds": 17.4965, "offset": 1656, "script": 17623, "vmMs": 17.4528} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.322 | {"attempt": 275102, "frameMs": 0.0324, "milliseconds": 21.3216, "offset": 3272, "script": 53, "vmMs": 21.2891} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 25.878 | {"attempt": 276439, "frameMs": 0.0369, "milliseconds": 25.878, "offset": 2304, "script": 17623, "vmMs": 25.8411} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.103 | {"attempt": 276461, "frameMs": 0.0381, "milliseconds": 20.1027, "offset": 1504, "script": 17623, "vmMs": 20.0645} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.826 | {"attempt": 276470, "frameMs": 0.0383, "milliseconds": 18.8255, "offset": 1504, "script": 17623, "vmMs": 18.7872} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 29.002 | {"attempt": 276481, "frameMs": 8.3931, "milliseconds": 29.002, "offset": 28256, "script": 11684, "vmMs": 20.6088} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.941 | {"attempt": 283533, "frameMs": 0.0431, "milliseconds": 16.9409, "offset": 19936, "script": 17735, "vmMs": 16.8978} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 82.623 | {"attempt": 283580, "frameMs": 9.3206, "milliseconds": 82.6234, "offset": 116288, "script": 17735, "vmMs": 73.3027} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 45.755 | {"attempt": 283608, "frameMs": 8.7739, "milliseconds": 45.7545, "offset": 116288, "script": 17735, "vmMs": 36.9806} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 22.302 | {"attempt": 283639, "frameMs": 8.8174, "milliseconds": 22.3024, "offset": 85488, "script": 17735, "vmMs": 13.4849} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.089 | {"attempt": 283661, "frameMs": 9.55, "milliseconds": 19.0892, "offset": 161824, "script": 17735, "vmMs": 9.5391} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 28.072 | {"attempt": 283663, "frameMs": 12.5004, "milliseconds": 28.0715, "offset": 152240, "script": 17735, "vmMs": 15.5711} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 23.695 | {"attempt": 290203, "frameMs": 10.992, "milliseconds": 23.6954, "offset": 116288, "script": 17735, "vmMs": 12.7033} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 79.475 | {"attempt": 296784, "frameMs": 8.2669, "milliseconds": 79.4751, "offset": 116288, "script": 17735, "vmMs": 71.2082} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 54.650 | {"attempt": 296816, "frameMs": 8.8044, "milliseconds": 54.6499, "offset": 85488, "script": 17735, "vmMs": 45.8454} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.773 | {"attempt": 296837, "frameMs": 10.321, "milliseconds": 20.7731, "offset": 161824, "script": 17735, "vmMs": 10.452} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 27.375 | {"attempt": 296839, "frameMs": 9.8311, "milliseconds": 27.3749, "offset": 152240, "script": 17735, "vmMs": 17.5437} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 26.061 | {"attempt": 340519, "frameMs": 12.814, "milliseconds": 26.0607, "offset": 116288, "script": 17735, "vmMs": 13.2467} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 30.498 | {"attempt": 340575, "frameMs": 0.0365, "milliseconds": 30.4984, "offset": 202896, "script": 17735, "vmMs": 30.4618} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 511.108 | {"attempt": 340589, "frameMs": 11.0568, "milliseconds": 511.1078, "offset": 64820, "script": 11685, "vmMs": 500.0509} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 28.315 | {"attempt": 340629, "frameMs": 28.2921, "milliseconds": 28.315, "offset": 64820, "script": 11685, "vmMs": 0.0228} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.616 | {"attempt": 340638, "frameMs": 20.5821, "milliseconds": 20.6159, "offset": 11248, "script": 11685, "vmMs": 0.0337} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.764 | {"attempt": 340878, "frameMs": 16.7412, "milliseconds": 16.7641, "offset": 1912, "script": 11547, "vmMs": 0.0227} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.222 | {"attempt": 341958, "frameMs": 17.1986, "milliseconds": 17.2224, "offset": 1912, "script": 11547, "vmMs": 0.0237} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.750 | {"attempt": 342326, "frameMs": 0.0463, "milliseconds": 16.7505, "offset": 19936, "script": 17735, "vmMs": 16.7042} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 71.197 | {"attempt": 342343, "frameMs": 8.7191, "milliseconds": 71.1973, "offset": 116288, "script": 17735, "vmMs": 62.4781} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 55.802 | {"attempt": 342373, "frameMs": 9.6137, "milliseconds": 55.8019, "offset": 85488, "script": 17735, "vmMs": 46.1881} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 22.172 | {"attempt": 342392, "frameMs": 10.964, "milliseconds": 22.1718, "offset": 161824, "script": 17735, "vmMs": 11.2077} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 29.881 | {"attempt": 342394, "frameMs": 11.2221, "milliseconds": 29.8815, "offset": 152240, "script": 17735, "vmMs": 18.6593} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.621 | {"attempt": 353065, "frameMs": 9.9976, "milliseconds": 21.6209, "offset": 50576, "script": 17735, "vmMs": 11.6233} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 78.767 | {"attempt": 353067, "frameMs": 9.3529, "milliseconds": 78.7672, "offset": 116288, "script": 17735, "vmMs": 69.4142} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 53.498 | {"attempt": 353125, "frameMs": 8.6714, "milliseconds": 53.4975, "offset": 85488, "script": 17735, "vmMs": 44.826} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.222 | {"attempt": 353147, "frameMs": 9.0902, "milliseconds": 21.222, "offset": 161824, "script": 17735, "vmMs": 12.1317} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 25.645 | {"attempt": 353149, "frameMs": 8.7574, "milliseconds": 25.6455, "offset": 152240, "script": 17735, "vmMs": 16.888} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 30.193 | {"attempt": 366748, "frameMs": 13.1009, "milliseconds": 30.1928, "offset": 116288, "script": 17735, "vmMs": 17.0918} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 51.880 | {"attempt": 366772, "frameMs": 11.2064, "milliseconds": 51.88, "offset": 5104, "script": 13375, "vmMs": 40.6734} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 29.339 | {"attempt": 366806, "frameMs": 0.0601, "milliseconds": 29.339, "offset": 2240, "script": 17534, "vmMs": 29.2788} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 37.921 | {"attempt": 418781, "frameMs": 0.0389, "milliseconds": 37.9211, "offset": 202896, "script": 17735, "vmMs": 37.8822} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.110 | {"attempt": 418793, "frameMs": 0.0406, "milliseconds": 18.1101, "offset": 202896, "script": 17735, "vmMs": 18.0695} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 257.441 | {"attempt": 418794, "frameMs": 11.2905, "milliseconds": 257.4408, "offset": 63128, "script": 11703, "vmMs": 246.1501} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.538 | {"attempt": 423017, "frameMs": 0.0373, "milliseconds": 19.5381, "offset": 19936, "script": 17735, "vmMs": 19.5007} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 78.829 | {"attempt": 423031, "frameMs": 10.566, "milliseconds": 78.8288, "offset": 116288, "script": 17735, "vmMs": 68.2627} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 44.771 | {"attempt": 423091, "frameMs": 9.0232, "milliseconds": 44.7712, "offset": 116288, "script": 17735, "vmMs": 35.7479} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 24.819 | {"attempt": 423096, "frameMs": 24.7611, "milliseconds": 24.8194, "offset": 116288, "script": 17735, "vmMs": 0.0581} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.035 | {"attempt": 423114, "frameMs": 21.0095, "milliseconds": 21.0351, "offset": 116288, "script": 17735, "vmMs": 0.0255} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 23.648 | {"attempt": 423118, "frameMs": 9.4778, "milliseconds": 23.6478, "offset": 85488, "script": 17735, "vmMs": 14.1698} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.992 | {"attempt": 423133, "frameMs": 19.9689, "milliseconds": 19.9925, "offset": 85488, "script": 17735, "vmMs": 0.0235} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.986 | {"attempt": 423138, "frameMs": 9.4564, "milliseconds": 18.986, "offset": 161824, "script": 17735, "vmMs": 9.5295} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 25.899 | {"attempt": 423140, "frameMs": 10.0105, "milliseconds": 25.8994, "offset": 152240, "script": 17735, "vmMs": 15.8888} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.907 | {"attempt": 434188, "frameMs": 9.7248, "milliseconds": 19.9074, "offset": 50576, "script": 17735, "vmMs": 10.1825} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 25.500 | {"attempt": 468406, "frameMs": 0.0411, "milliseconds": 25.5005, "offset": 2240, "script": 17534, "vmMs": 25.4593} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.690 | {"attempt": 475425, "frameMs": 0.0379, "milliseconds": 17.6896, "offset": 2240, "script": 17534, "vmMs": 17.6517} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 96.409 | {"attempt": 532513, "frameMs": 11.0583, "milliseconds": 96.4091, "offset": 116288, "script": 17735, "vmMs": 85.3507} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.000 | {"attempt": 532514, "frameMs": 18.9779, "milliseconds": 19.0001, "offset": 116288, "script": 17735, "vmMs": 0.0221} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 50.148 | {"attempt": 532568, "frameMs": 9.5114, "milliseconds": 50.1482, "offset": 116288, "script": 17735, "vmMs": 40.6367} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 26.683 | {"attempt": 532596, "frameMs": 11.2583, "milliseconds": 26.6825, "offset": 85488, "script": 17735, "vmMs": 15.4241} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.598 | {"attempt": 532616, "frameMs": 10.3392, "milliseconds": 20.5977, "offset": 161824, "script": 17735, "vmMs": 10.2584} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 29.602 | {"attempt": 532618, "frameMs": 10.6535, "milliseconds": 29.6016, "offset": 152240, "script": 17735, "vmMs": 18.948} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 29.311 | {"attempt": 570911, "frameMs": 12.8074, "milliseconds": 29.3108, "offset": 116288, "script": 17735, "vmMs": 16.5033} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 28.194 | {"attempt": 571000, "frameMs": 0.0498, "milliseconds": 28.194, "offset": 202896, "script": 17735, "vmMs": 28.1442} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 25.601 | {"attempt": 571712, "frameMs": 25.5632, "milliseconds": 25.6007, "offset": 15300, "script": 11685, "vmMs": 0.0374} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.078 | {"attempt": 572677, "frameMs": 21.0513, "milliseconds": 21.0776, "offset": 16628, "script": 11685, "vmMs": 0.0262} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.625 | {"attempt": 572725, "frameMs": 0.0411, "milliseconds": 17.6245, "offset": 19936, "script": 17735, "vmMs": 17.5834} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.284 | {"attempt": 572733, "frameMs": 0.0401, "milliseconds": 18.2843, "offset": 19936, "script": 17735, "vmMs": 18.2441} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 72.349 | {"attempt": 572741, "frameMs": 9.0266, "milliseconds": 72.3485, "offset": 116288, "script": 17735, "vmMs": 63.3219} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 52.862 | {"attempt": 572803, "frameMs": 9.6392, "milliseconds": 52.862, "offset": 85488, "script": 17735, "vmMs": 43.2227} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 22.599 | {"attempt": 572822, "frameMs": 11.1184, "milliseconds": 22.599, "offset": 161824, "script": 17735, "vmMs": 11.4804} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 28.811 | {"attempt": 572841, "frameMs": 10.7186, "milliseconds": 28.8109, "offset": 152240, "script": 17735, "vmMs": 18.0923} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.475 | {"attempt": 584178, "frameMs": 10.9208, "milliseconds": 21.4752, "offset": 50576, "script": 17735, "vmMs": 10.5544} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 82.374 | {"attempt": 584180, "frameMs": 10.186, "milliseconds": 82.3739, "offset": 116288, "script": 17735, "vmMs": 72.1878} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 24.418 | {"attempt": 584208, "frameMs": 8.938, "milliseconds": 24.4176, "offset": 116288, "script": 17735, "vmMs": 15.4795} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 43.117 | {"attempt": 584271, "frameMs": 8.8696, "milliseconds": 43.1169, "offset": 116288, "script": 17735, "vmMs": 34.2472} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 22.640 | {"attempt": 584302, "frameMs": 9.5939, "milliseconds": 22.6404, "offset": 85488, "script": 17735, "vmMs": 13.0464} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.228 | {"attempt": 584324, "frameMs": 9.7101, "milliseconds": 19.2276, "offset": 161824, "script": 17735, "vmMs": 9.5175} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 25.331 | {"attempt": 584326, "frameMs": 9.6319, "milliseconds": 25.3311, "offset": 152240, "script": 17735, "vmMs": 15.6991} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 29.356 | {"attempt": 631767, "frameMs": 12.4965, "milliseconds": 29.3557, "offset": 116288, "script": 17735, "vmMs": 16.8591} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 28.933 | {"attempt": 631822, "frameMs": 0.0347, "milliseconds": 28.9331, "offset": 202896, "script": 17735, "vmMs": 28.8983} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.869 | {"attempt": 634945, "frameMs": 18.5952, "milliseconds": 18.8693, "offset": 64820, "script": 11685, "vmMs": 0.274} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 26.481 | {"attempt": 635020, "frameMs": 26.431, "milliseconds": 26.4811, "offset": 20988, "script": 11685, "vmMs": 0.05} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.754 | {"attempt": 635705, "frameMs": 17.7285, "milliseconds": 17.7538, "offset": 64820, "script": 11685, "vmMs": 0.0251} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.331 | {"attempt": 635713, "frameMs": 19.2927, "milliseconds": 19.3309, "offset": 22884, "script": 11685, "vmMs": 0.0381} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.976 | {"attempt": 637736, "frameMs": 0.0386, "milliseconds": 17.9758, "offset": 19936, "script": 17735, "vmMs": 17.9372} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 464.305 | {"attempt": 637770, "frameMs": 9.5297, "milliseconds": 464.3054, "offset": 56008, "script": 11754, "vmMs": 454.7757} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.933 | {"attempt": 639651, "frameMs": 0.0404, "milliseconds": 17.933, "offset": 1656, "script": 17623, "vmMs": 17.8925} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.933 | {"attempt": 639672, "frameMs": 0.0419, "milliseconds": 17.9325, "offset": 2304, "script": 17623, "vmMs": 17.8905} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.358 | {"attempt": 639692, "frameMs": 0.036, "milliseconds": 19.3583, "offset": 3272, "script": 53, "vmMs": 19.3222} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 32.433 | {"attempt": 641135, "frameMs": 0.0406, "milliseconds": 32.4329, "offset": 2304, "script": 17623, "vmMs": 32.3923} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.864 | {"attempt": 641157, "frameMs": 0.062, "milliseconds": 20.8643, "offset": 1504, "script": 17623, "vmMs": 20.8022} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.376 | {"attempt": 641167, "frameMs": 0.0338, "milliseconds": 17.3764, "offset": 1504, "script": 17623, "vmMs": 17.3425} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 29.341 | {"attempt": 641177, "frameMs": 8.966, "milliseconds": 29.3407, "offset": 56008, "script": 11754, "vmMs": 20.3747} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.192 | {"attempt": 645797, "frameMs": 17.1698, "milliseconds": 17.1916, "offset": 56008, "script": 11754, "vmMs": 0.0217} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.256 | {"attempt": 651462, "frameMs": 0.0345, "milliseconds": 20.2556, "offset": 3272, "script": 53, "vmMs": 20.221} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 29.113 | {"attempt": 653000, "frameMs": 0.0346, "milliseconds": 29.1125, "offset": 2304, "script": 17623, "vmMs": 29.0779} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.834 | {"attempt": 653022, "frameMs": 0.0405, "milliseconds": 19.8339, "offset": 1504, "script": 17623, "vmMs": 19.7933} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.074 | {"attempt": 653036, "frameMs": 0.0429, "milliseconds": 18.0738, "offset": 1504, "script": 17623, "vmMs": 18.0309} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 31.129 | {"attempt": 653042, "frameMs": 9.7538, "milliseconds": 31.1287, "offset": 24416, "script": 11754, "vmMs": 21.3749} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.187 | {"attempt": 653045, "frameMs": 17.1647, "milliseconds": 17.187, "offset": 24416, "script": 11754, "vmMs": 0.0222} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.080 | {"attempt": 653117, "frameMs": 20.0556, "milliseconds": 20.0804, "offset": 56008, "script": 11754, "vmMs": 0.0247} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 27.961 | {"attempt": 653148, "frameMs": 27.9036, "milliseconds": 27.9607, "offset": 16320, "script": 11754, "vmMs": 0.057} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 27.703 | {"attempt": 653210, "frameMs": 27.6605, "milliseconds": 27.703, "offset": 16352, "script": 11754, "vmMs": 0.0424} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.052 | {"attempt": 653229, "frameMs": 17.0123, "milliseconds": 17.0518, "offset": 16352, "script": 11754, "vmMs": 0.0394} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.860 | {"attempt": 653600, "frameMs": 18.8269, "milliseconds": 18.8598, "offset": 16760, "script": 11754, "vmMs": 0.0329} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.662 | {"attempt": 653619, "frameMs": 21.6237, "milliseconds": 21.662, "offset": 16760, "script": 11754, "vmMs": 0.0382} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.648 | {"attempt": 653628, "frameMs": 20.6159, "milliseconds": 20.648, "offset": 16760, "script": 11754, "vmMs": 0.032} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.458 | {"attempt": 656475, "frameMs": 21.4189, "milliseconds": 21.4578, "offset": 19064, "script": 11754, "vmMs": 0.0388} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 22.387 | {"attempt": 656806, "frameMs": 22.3483, "milliseconds": 22.387, "offset": 19096, "script": 11754, "vmMs": 0.0386} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.182 | {"attempt": 661615, "frameMs": 0.1149, "milliseconds": 17.1818, "offset": 1656, "script": 17623, "vmMs": 17.0667} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 22.055 | {"attempt": 661656, "frameMs": 0.0369, "milliseconds": 22.0548, "offset": 3272, "script": 53, "vmMs": 22.0179} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 26.833 | {"attempt": 663054, "frameMs": 0.036, "milliseconds": 26.8329, "offset": 2304, "script": 17623, "vmMs": 26.7968} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.422 | {"attempt": 663076, "frameMs": 0.0409, "milliseconds": 21.4216, "offset": 1504, "script": 17623, "vmMs": 21.3806} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 36.339 | {"attempt": 663096, "frameMs": 13.7852, "milliseconds": 36.3388, "offset": 56008, "script": 11754, "vmMs": 22.5535} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.305 | {"attempt": 663100, "frameMs": 18.2816, "milliseconds": 18.3049, "offset": 56008, "script": 11754, "vmMs": 0.0232} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.043 | {"attempt": 663101, "frameMs": 17.0202, "milliseconds": 17.0427, "offset": 56008, "script": 11754, "vmMs": 0.0222} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.605 | {"attempt": 664059, "frameMs": 0.0445, "milliseconds": 19.6045, "offset": 19936, "script": 17735, "vmMs": 19.5599} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 633.129 | {"attempt": 664076, "frameMs": 13.2098, "milliseconds": 633.1286, "offset": 16268, "script": 17551, "vmMs": 619.9187} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.601 | {"attempt": 664164, "frameMs": 10.944, "milliseconds": 17.6006, "offset": 18920, "script": 17551, "vmMs": 6.6565} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.708 | {"attempt": 664244, "frameMs": 0.0162, "milliseconds": 20.7081, "offset": 62088, "script": 17551, "vmMs": 20.6918} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.998 | {"attempt": 672068, "frameMs": 0.0082, "milliseconds": 16.9976, "offset": 62088, "script": 17551, "vmMs": 16.9893} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.646 | {"attempt": 672104, "frameMs": 0.0139, "milliseconds": 17.6459, "offset": 62088, "script": 17551, "vmMs": 17.632} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.722 | {"attempt": 672113, "frameMs": 0.0184, "milliseconds": 17.7221, "offset": 62088, "script": 17551, "vmMs": 17.7037} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.183 | {"attempt": 679024, "frameMs": 0.0156, "milliseconds": 17.1833, "offset": 62088, "script": 17551, "vmMs": 17.1676} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.440 | {"attempt": 679030, "frameMs": 0.0109, "milliseconds": 17.4403, "offset": 62088, "script": 17551, "vmMs": 17.4294} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.745 | {"attempt": 679043, "frameMs": 0.0189, "milliseconds": 16.7455, "offset": 62088, "script": 17551, "vmMs": 16.7265} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 24.755 | {"attempt": 679047, "frameMs": 0.0138, "milliseconds": 24.755, "offset": 62088, "script": 17551, "vmMs": 24.7412} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.102 | {"attempt": 679061, "frameMs": 0.0152, "milliseconds": 17.102, "offset": 62088, "script": 17551, "vmMs": 17.0867} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.275 | {"attempt": 679077, "frameMs": 0.0138, "milliseconds": 17.2748, "offset": 62088, "script": 17551, "vmMs": 17.261} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.693 | {"attempt": 685612, "frameMs": 0.0173, "milliseconds": 16.693, "offset": 62088, "script": 17551, "vmMs": 16.6757} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.203 | {"attempt": 685621, "frameMs": 0.0081, "milliseconds": 17.2026, "offset": 62088, "script": 17551, "vmMs": 17.1945} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.918 | {"attempt": 685627, "frameMs": 0.0148, "milliseconds": 16.9175, "offset": 62088, "script": 17551, "vmMs": 16.9027} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.401 | {"attempt": 685634, "frameMs": 0.0145, "milliseconds": 17.4007, "offset": 62088, "script": 17551, "vmMs": 17.3862} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.749 | {"attempt": 685636, "frameMs": 0.0169, "milliseconds": 16.7491, "offset": 62088, "script": 17551, "vmMs": 16.7321} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.055 | {"attempt": 685640, "frameMs": 0.0133, "milliseconds": 18.0549, "offset": 62088, "script": 17551, "vmMs": 18.0415} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 28.689 | {"attempt": 685647, "frameMs": 0.0129, "milliseconds": 28.6888, "offset": 62088, "script": 17551, "vmMs": 28.6758} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.081 | {"attempt": 685653, "frameMs": 0.0267, "milliseconds": 17.0806, "offset": 62088, "script": 17551, "vmMs": 17.0537} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.838 | {"attempt": 685657, "frameMs": 0.0112, "milliseconds": 16.838, "offset": 62088, "script": 17551, "vmMs": 16.8268} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.141 | {"attempt": 685663, "frameMs": 0.0127, "milliseconds": 17.1413, "offset": 62088, "script": 17551, "vmMs": 17.1286} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 45.008 | {"attempt": 685699, "frameMs": 0.1299, "milliseconds": 45.0079, "offset": 2104, "script": 13376, "vmMs": 44.8776} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 33.097 | {"attempt": 685700, "frameMs": 0.0519, "milliseconds": 33.0967, "offset": 2104, "script": 13376, "vmMs": 33.0447} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 33.424 | {"attempt": 685701, "frameMs": 0.0516, "milliseconds": 33.4239, "offset": 2104, "script": 13376, "vmMs": 33.3722} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 27.668 | {"attempt": 685702, "frameMs": 0.0392, "milliseconds": 27.6675, "offset": 2104, "script": 13376, "vmMs": 27.6282} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 35.429 | {"attempt": 685703, "frameMs": 0.0457, "milliseconds": 35.4295, "offset": 2104, "script": 13376, "vmMs": 35.3837} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 32.892 | {"attempt": 685704, "frameMs": 0.0425, "milliseconds": 32.8921, "offset": 2104, "script": 13376, "vmMs": 32.8495} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 28.214 | {"attempt": 685705, "frameMs": 0.0506, "milliseconds": 28.2142, "offset": 2104, "script": 13376, "vmMs": 28.1635} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 32.843 | {"attempt": 685706, "frameMs": 0.0404, "milliseconds": 32.8425, "offset": 2104, "script": 13376, "vmMs": 32.802} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 31.532 | {"attempt": 685707, "frameMs": 0.0401, "milliseconds": 31.532, "offset": 2104, "script": 13376, "vmMs": 31.4918} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 35.295 | {"attempt": 685708, "frameMs": 0.0421, "milliseconds": 35.2951, "offset": 2104, "script": 13376, "vmMs": 35.2529} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 30.892 | {"attempt": 685709, "frameMs": 0.0439, "milliseconds": 30.8918, "offset": 2104, "script": 13376, "vmMs": 30.8478} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 31.158 | {"attempt": 685710, "frameMs": 0.0397, "milliseconds": 31.1579, "offset": 2104, "script": 13376, "vmMs": 31.1181} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 33.421 | {"attempt": 685711, "frameMs": 0.1805, "milliseconds": 33.4206, "offset": 2104, "script": 13376, "vmMs": 33.2394} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 30.216 | {"attempt": 685712, "frameMs": 0.0512, "milliseconds": 30.2162, "offset": 2104, "script": 13376, "vmMs": 30.1649} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 34.129 | {"attempt": 685713, "frameMs": 0.0446, "milliseconds": 34.1286, "offset": 2104, "script": 13376, "vmMs": 34.0839} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 32.470 | {"attempt": 685714, "frameMs": 0.0382, "milliseconds": 32.4701, "offset": 2104, "script": 13376, "vmMs": 32.4318} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 32.057 | {"attempt": 685715, "frameMs": 0.0374, "milliseconds": 32.0571, "offset": 2104, "script": 13376, "vmMs": 32.0196} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 32.640 | {"attempt": 685716, "frameMs": 0.0462, "milliseconds": 32.6404, "offset": 2104, "script": 13376, "vmMs": 32.5941} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 30.574 | {"attempt": 685717, "frameMs": 0.0379, "milliseconds": 30.5739, "offset": 2104, "script": 13376, "vmMs": 30.536} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 32.374 | {"attempt": 685718, "frameMs": 0.0388, "milliseconds": 32.3745, "offset": 2104, "script": 13376, "vmMs": 32.3356} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 25.532 | {"attempt": 690049, "frameMs": 11.6352, "milliseconds": 25.5317, "offset": 532, "script": 13378, "vmMs": 13.8964} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 22.565 | {"attempt": 698130, "frameMs": 11.1501, "milliseconds": 22.5646, "offset": 9872, "script": 13378, "vmMs": 11.4144} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 98.847 | {"attempt": 698244, "frameMs": 9.5244, "milliseconds": 98.8474, "offset": 48268, "script": 11802, "vmMs": 89.3229} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.404 | {"attempt": 704846, "frameMs": 0.0376, "milliseconds": 17.404, "offset": 19936, "script": 17735, "vmMs": 17.3664} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 75.518 | {"attempt": 704885, "frameMs": 8.7126, "milliseconds": 75.5179, "offset": 116288, "script": 17735, "vmMs": 66.8052} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 24.227 | {"attempt": 704917, "frameMs": 9.357, "milliseconds": 24.2275, "offset": 116288, "script": 17735, "vmMs": 14.8705} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 42.490 | {"attempt": 704977, "frameMs": 8.2784, "milliseconds": 42.4896, "offset": 85488, "script": 17735, "vmMs": 34.2111} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.962 | {"attempt": 704999, "frameMs": 9.1903, "milliseconds": 18.9616, "offset": 161824, "script": 17735, "vmMs": 9.7712} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 27.790 | {"attempt": 705001, "frameMs": 10.2059, "milliseconds": 27.7903, "offset": 152240, "script": 17735, "vmMs": 17.5843} |

## FB-026: Focused native LOGO observer failure590 raw body (open)

**Where:** One actual native Update before intended observer fault; journal/readback/cleanup contract only. Expected fault does not accept raw frame cost.

**Likely cause:** Unknown raw body VM/frame cost; expected observer fault occurs after measured body.

**Likely solution:** Preserve raw/native gates and investigate recurring startup cost with focused fixtures, no timing-only fullbattle replay.

Registered failures: `32b454fb5df24dae6335a86b`, `3daa339d67f89f217726248b`, `8070f03e813d02cd07b520b0`, `a4963540e07a4b8a45d96ab2`, `81be9c618bd32518bf8590be`, `0378a87d4564d7408e17ea5d`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-observer-failure | 88.834 | {"attempt": 1, "frameMs": 21.5895, "milliseconds": 88.8337, "offset": 652, "script": 17731, "vmMs": 67.2428} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-observer-failure | 79.104 | {"attempt": 1, "frameMs": 19.6914, "milliseconds": 79.1036, "offset": 652, "script": 17731, "vmMs": 59.4109} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-observer-failure | 90.907 | {"attempt": 1, "frameMs": 26.5718, "milliseconds": 90.9067, "offset": 652, "script": 17731, "vmMs": 64.3333} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-observer-failure | 78.660 | {"attempt": 1, "frameMs": 20.0086, "milliseconds": 78.6603, "offset": 652, "script": 17731, "vmMs": 58.65} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-observer-failure | 76.808 | {"attempt": 1, "frameMs": 20.1035, "milliseconds": 76.8084, "offset": 652, "script": 17731, "vmMs": 56.7031} |
| Tools/Artifacts/Frontend576/CodexFrontend604PlayerA/native-observer-failure | 81.964 | {"attempt": 1, "frameMs": 20.3606, "milliseconds": 81.9637, "offset": 652, "script": 17731, "vmMs": 61.6015} |

## FB-027: Recurring dynamic scenario boundary VM stall at11543@107724 (open)

**Where:** Actual selected canonical firstbattle attempts592/594, before first FIELD; all raw rows also retained in FB025. Repeated same script/offset is not shared cause with553F.

**Likely cause:** Unknown subsystem.1641.5511/1647.6278ms at same VM boundary, VM1615.229/1622.4601ms;592same-input clock gap1615ms. Aggregate fresh allocation1 and dynamic preparation are candidates, not attribution. No CPU/descheduling/common553Fcause proven.

**Likely solution:** Focused numeric ScenarioLoaded preparation/outer callback metadata and per-update allocation delta during next meaningful functional integration; if attributed, separate eligible preparation from immediate publication while preserving VM state/RNG/input/clocks/native sequencing. No timing-only full-route replay.

Registered failures: `0232830f4b9ea018857c5119`, `e32b7bc689eb8874bcf27804`, `c1980097681f2f5abed1932d`, `c1e35b3cf59406731bd64031`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 1641.551 | {"attempt": 188775, "frameMs": 26.322, "milliseconds": 1641.5511, "offset": 107724, "script": 11543, "vmMs": 1615.229} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 1647.628 | {"attempt": 258557, "frameMs": 25.1676, "milliseconds": 1647.6278, "offset": 107724, "script": 11543, "vmMs": 1622.4601} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 1447.372 | {"attempt": 254595, "frameMs": 29.4283, "milliseconds": 1447.3719, "offset": 107724, "script": 11543, "vmMs": 1417.9435} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 1556.927 | {"attempt": 247161, "frameMs": 24.7165, "milliseconds": 1556.9271, "offset": 107724, "script": 11543, "vmMs": 1532.2105} |

## FB-028: Battle-entry VM stall terminating at BTL graphics-wait boundary (open)

**Where:** 596actual standalone canonical firstbattle, attempt799041/script17551@16268; final0x21Cwait identifies terminal boundary, not instruction cost. All rows also retained FB025.

**Likely cause:** Unknown.16552.9716ms total/16539.4448msTick/13.5267msframe, same-input host Manager gap16540ms. No fresh Creator source allocation delta on this Update. Existing movie/music preparation hooks were not measured; no FB012/553Fcommon cause inferred.

**Likely solution:** Inspect current shared preparation owners and use focused producer/music/pool fixtures with retained authentic parameter provenance. Measure callback/substage costs only at a meaningful integration boundary; preserve ordering/state/RNG/native timing. No timing-only fullbattle replay or gate waiver.

Registered failures: `c1980097681f2f5abed1932d`, `c1e35b3cf59406731bd64031`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16552.972 | {"attempt": 799041, "frameMs": 13.5267, "milliseconds": 16552.9716, "offset": 16268, "script": 17551, "vmMs": 16539.4448} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 633.129 | {"attempt": 664076, "frameMs": 13.2098, "milliseconds": 633.1286, "offset": 16268, "script": 17551, "vmMs": 619.9187} |

## FB-029: .NET native bootstrap first LOGO step and presentation component (open)

**Where:** 612guarded FirstBattle fixture: one GameSession Tick plus PresentCanonicalFrame at LOGO17731@652, excluding Unity/OnGUI overhead.

**Likely cause:** Unknown; no VM/frame split or common cause with Unity/scenario stalls established.

**Likely solution:** Keep gate open; focused cause-directed work at meaningful integration boundaries, no timing-only fullbattle replay.

Registered failures: `c3b0635d55aa1b11e9ff5b0f`, `9db84a99304fa2b3609ad8fd`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/CodexScenarioPreparation612A/Result | 65.838 | Single measured component sample, all intervals above16.67ms retained. Direct scenario preparation is separate diagnostic work, not a displayed frame. |
| Tools/Artifacts/CombatC3Animated/CodexScenarioPreparation614A/Result | 64.684 | Post613 traversal change, same612cold fixture; one firstLOGO Tick+Present component, excludes Unity/OnGUI. Direct preparations are separate diagnostics, not displayed frames. No common cause inferred. |

## FB-030: Canonical first FIELD to Party entry623 frontier (open)

**Where:** Every over-target raw View.Update from623PlayerA; source/phase/VM/frame split retained. Observer/controller cost excluded; no full-frame acceptance.

**Likely cause:** Unresolved per-row raw VM/presentation cost; one new branch workload does not establish recurring cause or resolve prior outliers.

**Likely solution:** Use focused owner/preparation/presentation diagnostics at affected instructions; no unchanged full route or isolated interval optimization.

Registered failures: `ba4c45d21d154d49a6d02b61`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 91.072 | {"attempt": 1, "frameMs": 34.7988, "milliseconds": 91.0715, "offset": 652, "script": 17731, "vmMs": 56.2714} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 21.879 | {"attempt": 2, "frameMs": 21.0708, "milliseconds": 21.8794, "offset": 652, "script": 17731, "vmMs": 0.8085} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 18.217 | {"attempt": 12, "frameMs": 18.199, "milliseconds": 18.2166, "offset": 652, "script": 17731, "vmMs": 0.0175} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.598 | {"attempt": 27, "frameMs": 17.5782, "milliseconds": 17.5978, "offset": 652, "script": 17731, "vmMs": 0.0195} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 19.757 | {"attempt": 46783, "frameMs": 18.9088, "milliseconds": 19.7568, "offset": 792, "script": 17731, "vmMs": 0.8479} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 20.899 | {"attempt": 58910, "frameMs": 19.902, "milliseconds": 20.8993, "offset": 792, "script": 17731, "vmMs": 0.997} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.681 | {"attempt": 62094, "frameMs": 16.6407, "milliseconds": 17.681, "offset": 792, "script": 17731, "vmMs": 1.0402} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 19.924 | {"attempt": 73099, "frameMs": 18.732, "milliseconds": 19.9245, "offset": 792, "script": 17731, "vmMs": 1.1924} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 30.214 | {"attempt": 74590, "frameMs": 29.0865, "milliseconds": 30.214, "offset": 792, "script": 17731, "vmMs": 1.1274} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 16.911 | {"attempt": 75246, "frameMs": 16.1968, "milliseconds": 16.9111, "offset": 792, "script": 17731, "vmMs": 0.7142} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 16.800 | {"attempt": 78939, "frameMs": 15.9085, "milliseconds": 16.7997, "offset": 792, "script": 17731, "vmMs": 0.891} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 35.156 | {"attempt": 82423, "frameMs": 9.8781, "milliseconds": 35.1558, "offset": 9936, "script": 17733, "vmMs": 25.2776} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 19.999 | {"attempt": 82425, "frameMs": 19.9712, "milliseconds": 19.9988, "offset": 9936, "script": 17733, "vmMs": 0.0275} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.517 | {"attempt": 82457, "frameMs": 17.493, "milliseconds": 17.5167, "offset": 9936, "script": 17733, "vmMs": 0.0237} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.527 | {"attempt": 82505, "frameMs": 17.503, "milliseconds": 17.5269, "offset": 9936, "script": 17733, "vmMs": 0.0239} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 28.539 | {"attempt": 88972, "frameMs": 0.0109, "milliseconds": 28.5392, "offset": 2760, "script": 17738, "vmMs": 28.5283} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 19.473 | {"attempt": 100217, "frameMs": 0.0109, "milliseconds": 19.473, "offset": 2760, "script": 17738, "vmMs": 19.462} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 20.341 | {"attempt": 109856, "frameMs": 0.0128, "milliseconds": 20.3408, "offset": 26540, "script": 17738, "vmMs": 20.3279} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 20.530 | {"attempt": 109881, "frameMs": 0.0129, "milliseconds": 20.5303, "offset": 26540, "script": 17738, "vmMs": 20.5174} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 21.005 | {"attempt": 109905, "frameMs": 0.0127, "milliseconds": 21.0054, "offset": 26540, "script": 17738, "vmMs": 20.9926} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 18.642 | {"attempt": 110144, "frameMs": 18.6167, "milliseconds": 18.6416, "offset": 27116, "script": 17738, "vmMs": 0.0248} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 23.736 | {"attempt": 111799, "frameMs": 5.9976, "milliseconds": 23.7364, "offset": 536348, "script": 109, "vmMs": 17.7387} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 20.588 | {"attempt": 122542, "frameMs": 20.5519, "milliseconds": 20.5882, "offset": 14388, "script": 109, "vmMs": 0.0361} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.061 | {"attempt": 128836, "frameMs": 17.0394, "milliseconds": 17.0607, "offset": 536348, "script": 109, "vmMs": 0.0211} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 16.760 | {"attempt": 129962, "frameMs": 16.712, "milliseconds": 16.7598, "offset": 17684, "script": 109, "vmMs": 0.0478} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 29.500 | {"attempt": 133080, "frameMs": 29.4654, "milliseconds": 29.5003, "offset": 18468, "script": 109, "vmMs": 0.0348} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.827 | {"attempt": 134117, "frameMs": 17.7897, "milliseconds": 17.8267, "offset": 18672, "script": 109, "vmMs": 0.037} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 20.004 | {"attempt": 134169, "frameMs": 19.9712, "milliseconds": 20.0043, "offset": 18672, "script": 109, "vmMs": 0.0329} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 32.277 | {"attempt": 134456, "frameMs": 32.2422, "milliseconds": 32.2767, "offset": 18704, "script": 109, "vmMs": 0.0344} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.883 | {"attempt": 138531, "frameMs": 17.8304, "milliseconds": 17.8828, "offset": 19672, "script": 109, "vmMs": 0.0523} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.599 | {"attempt": 138903, "frameMs": 17.5654, "milliseconds": 17.5985, "offset": 19704, "script": 109, "vmMs": 0.033} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 19.166 | {"attempt": 163437, "frameMs": 19.127, "milliseconds": 19.166, "offset": 22304, "script": 109, "vmMs": 0.0389} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 20.801 | {"attempt": 166102, "frameMs": 18.5644, "milliseconds": 20.8014, "offset": 536348, "script": 109, "vmMs": 2.2369} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.582 | {"attempt": 173050, "frameMs": 17.561, "milliseconds": 17.5819, "offset": 536348, "script": 109, "vmMs": 0.0209} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 18.142 | {"attempt": 174901, "frameMs": 18.0702, "milliseconds": 18.1422, "offset": 28120, "script": 109, "vmMs": 0.0719} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.030 | {"attempt": 174911, "frameMs": 16.9642, "milliseconds": 17.0296, "offset": 28120, "script": 109, "vmMs": 0.0653} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 23.454 | {"attempt": 182320, "frameMs": 23.3662, "milliseconds": 23.4539, "offset": 536348, "script": 109, "vmMs": 0.0874} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 33.088 | {"attempt": 182348, "frameMs": 32.9882, "milliseconds": 33.0883, "offset": 536348, "script": 109, "vmMs": 0.0999} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 22.477 | {"attempt": 182366, "frameMs": 22.4005, "milliseconds": 22.4768, "offset": 36116, "script": 109, "vmMs": 0.076} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 20.166 | {"attempt": 182580, "frameMs": 20.1368, "milliseconds": 20.1658, "offset": 38912, "script": 109, "vmMs": 0.0289} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.403 | {"attempt": 182615, "frameMs": 17.3797, "milliseconds": 17.4027, "offset": 38912, "script": 109, "vmMs": 0.023} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 18.778 | {"attempt": 184847, "frameMs": 18.7447, "milliseconds": 18.7778, "offset": 536348, "script": 109, "vmMs": 0.033} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 22.714 | {"attempt": 189787, "frameMs": 22.6746, "milliseconds": 22.7143, "offset": 43632, "script": 109, "vmMs": 0.0395} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 19.294 | {"attempt": 189798, "frameMs": 19.2406, "milliseconds": 19.2943, "offset": 43632, "script": 109, "vmMs": 0.0536} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 16.697 | {"attempt": 191233, "frameMs": 16.6164, "milliseconds": 16.6974, "offset": 45004, "script": 109, "vmMs": 0.0809} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.879 | {"attempt": 191748, "frameMs": 17.7932, "milliseconds": 17.8787, "offset": 45412, "script": 109, "vmMs": 0.0855} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 18.408 | {"attempt": 196630, "frameMs": 18.3664, "milliseconds": 18.408, "offset": 48412, "script": 109, "vmMs": 0.0414} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 25.855 | {"attempt": 199738, "frameMs": 25.8145, "milliseconds": 25.855, "offset": 50448, "script": 109, "vmMs": 0.0404} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.273 | {"attempt": 201735, "frameMs": 17.2354, "milliseconds": 17.2728, "offset": 52620, "script": 109, "vmMs": 0.0373} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 16.904 | {"attempt": 205430, "frameMs": 16.8707, "milliseconds": 16.9035, "offset": 55192, "script": 109, "vmMs": 0.0328} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 22.390 | {"attempt": 207155, "frameMs": 22.3469, "milliseconds": 22.3899, "offset": 56448, "script": 109, "vmMs": 0.0429} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 19.738 | {"attempt": 211712, "frameMs": 19.7156, "milliseconds": 19.7381, "offset": 536348, "script": 109, "vmMs": 0.0224} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 22.389 | {"attempt": 211736, "frameMs": 22.3678, "milliseconds": 22.3893, "offset": 536348, "script": 109, "vmMs": 0.0215} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 22.252 | {"attempt": 212102, "frameMs": 22.2158, "milliseconds": 22.2518, "offset": 59624, "script": 109, "vmMs": 0.0359} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.484 | {"attempt": 218096, "frameMs": 17.4448, "milliseconds": 17.484, "offset": 63292, "script": 109, "vmMs": 0.0391} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 16.791 | {"attempt": 222224, "frameMs": 16.7502, "milliseconds": 16.7905, "offset": 65564, "script": 109, "vmMs": 0.0403} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 20.987 | {"attempt": 224529, "frameMs": 20.9655, "milliseconds": 20.9871, "offset": 551544, "script": 109, "vmMs": 0.0216} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 20.088 | {"attempt": 227923, "frameMs": 20.0458, "milliseconds": 20.0879, "offset": 67848, "script": 109, "vmMs": 0.042} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 19.739 | {"attempt": 233598, "frameMs": 19.7055, "milliseconds": 19.7394, "offset": 70760, "script": 109, "vmMs": 0.0336} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 21.794 | {"attempt": 238456, "frameMs": 21.7723, "milliseconds": 21.794, "offset": 536348, "script": 109, "vmMs": 0.0216} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 20.803 | {"attempt": 248219, "frameMs": 20.7725, "milliseconds": 20.8033, "offset": 536348, "script": 109, "vmMs": 0.0307} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 29.003 | {"attempt": 248282, "frameMs": 9.089, "milliseconds": 29.0025, "offset": 1760, "script": 17525, "vmMs": 19.9132} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 412.834 | {"attempt": 248366, "frameMs": 8.3468, "milliseconds": 412.8342, "offset": 107724, "script": 11543, "vmMs": 404.4873} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.646 | {"attempt": 250415, "frameMs": 17.6202, "milliseconds": 17.6463, "offset": 107724, "script": 11543, "vmMs": 0.0256} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 18.413 | {"attempt": 250716, "frameMs": 18.3557, "milliseconds": 18.4134, "offset": 13188, "script": 11543, "vmMs": 0.0576} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 33.412 | {"attempt": 253118, "frameMs": 33.3515, "milliseconds": 33.4119, "offset": 14516, "script": 11543, "vmMs": 0.0603} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 16.932 | {"attempt": 253797, "frameMs": 16.8961, "milliseconds": 16.9318, "offset": 14720, "script": 11543, "vmMs": 0.0357} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.744 | {"attempt": 255028, "frameMs": 17.5859, "milliseconds": 17.7443, "offset": 107724, "script": 11543, "vmMs": 0.1582} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 18.757 | {"attempt": 255035, "frameMs": 18.7347, "milliseconds": 18.7567, "offset": 107724, "script": 11543, "vmMs": 0.0219} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.073 | {"attempt": 256300, "frameMs": 17.0482, "milliseconds": 17.0725, "offset": 107724, "script": 11543, "vmMs": 0.024} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 18.705 | {"attempt": 260677, "frameMs": 18.6727, "milliseconds": 18.7053, "offset": 19504, "script": 11543, "vmMs": 0.0324} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 18.846 | {"attempt": 261918, "frameMs": 18.8219, "milliseconds": 18.8462, "offset": 19852, "script": 11543, "vmMs": 0.0242} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.376 | {"attempt": 261959, "frameMs": 0.0107, "milliseconds": 17.3761, "offset": 19936, "script": 17735, "vmMs": 17.3654} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 23.885 | {"attempt": 261975, "frameMs": 10.844, "milliseconds": 23.885, "offset": 860, "script": 17524, "vmMs": 13.041} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 22.033 | {"attempt": 267558, "frameMs": 10.4718, "milliseconds": 22.0333, "offset": 7220, "script": 17524, "vmMs": 11.5613} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 19.966 | {"attempt": 267588, "frameMs": 9.0864, "milliseconds": 19.966, "offset": 152240, "script": 17735, "vmMs": 10.8794} |

## FB-031: Canonical first FIELD to Party entry623 frontier (open)

**Where:** Every over-target raw View.Update from624PlayerC; source/phase/VM/frame split retained. Observer/controller cost excluded; no full-frame acceptance.

**Likely cause:** Unresolved per-row raw VM/presentation cost; one new branch workload does not establish recurring cause or resolve prior outliers.

**Likely solution:** Use focused owner/preparation/presentation diagnostics at affected instructions; no unchanged full route or isolated interval optimization.

Registered failures: `ac209469fdb217a3ccbcaf2f`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 87.132 | {"attempt": 1, "frameMs": 31.843, "milliseconds": 87.1315, "offset": 652, "script": 17731, "vmMs": 55.2871} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 16.678 | {"attempt": 5, "frameMs": 16.6516, "milliseconds": 16.6783, "offset": 652, "script": 17731, "vmMs": 0.0266} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 20.395 | {"attempt": 22249, "frameMs": 19.4027, "milliseconds": 20.3949, "offset": 792, "script": 17731, "vmMs": 0.9921} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 26.636 | {"attempt": 24319, "frameMs": 25.9462, "milliseconds": 26.6355, "offset": 792, "script": 17731, "vmMs": 0.6892} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 22.463 | {"attempt": 28693, "frameMs": 21.7421, "milliseconds": 22.4632, "offset": 792, "script": 17731, "vmMs": 0.7209} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 31.198 | {"attempt": 31044, "frameMs": 30.3893, "milliseconds": 31.1979, "offset": 792, "script": 17731, "vmMs": 0.8085} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 17.845 | {"attempt": 31522, "frameMs": 17.0764, "milliseconds": 17.8449, "offset": 792, "script": 17731, "vmMs": 0.7684} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 21.115 | {"attempt": 34496, "frameMs": 20.4034, "milliseconds": 21.1151, "offset": 792, "script": 17731, "vmMs": 0.7115} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 19.337 | {"attempt": 40492, "frameMs": 18.6563, "milliseconds": 19.3372, "offset": 792, "script": 17731, "vmMs": 0.6808} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 19.003 | {"attempt": 40786, "frameMs": 18.3139, "milliseconds": 19.0034, "offset": 792, "script": 17731, "vmMs": 0.6893} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 17.381 | {"attempt": 41135, "frameMs": 16.654, "milliseconds": 17.3806, "offset": 792, "script": 17731, "vmMs": 0.7264} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 27.591 | {"attempt": 45660, "frameMs": 26.9124, "milliseconds": 27.5909, "offset": 792, "script": 17731, "vmMs": 0.6784} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 24.828 | {"attempt": 60922, "frameMs": 8.1546, "milliseconds": 24.8275, "offset": 9936, "script": 17733, "vmMs": 16.6728} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 17.613 | {"attempt": 60926, "frameMs": 17.5854, "milliseconds": 17.613, "offset": 9936, "script": 17733, "vmMs": 0.0275} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 17.059 | {"attempt": 60939, "frameMs": 17.0334, "milliseconds": 17.0595, "offset": 9936, "script": 17733, "vmMs": 0.026} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 18.205 | {"attempt": 60954, "frameMs": 18.1787, "milliseconds": 18.205, "offset": 9936, "script": 17733, "vmMs": 0.0262} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 19.811 | {"attempt": 61006, "frameMs": 19.7873, "milliseconds": 19.8105, "offset": 9936, "script": 17733, "vmMs": 0.0231} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 26.774 | {"attempt": 69767, "frameMs": 0.0098, "milliseconds": 26.7744, "offset": 2760, "script": 17738, "vmMs": 26.7646} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 18.203 | {"attempt": 85422, "frameMs": 0.0136, "milliseconds": 18.2035, "offset": 2760, "script": 17738, "vmMs": 18.1898} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 20.667 | {"attempt": 98038, "frameMs": 20.6422, "milliseconds": 20.667, "offset": 536348, "script": 109, "vmMs": 0.0245} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 18.669 | {"attempt": 99332, "frameMs": 18.6451, "milliseconds": 18.6685, "offset": 536348, "script": 109, "vmMs": 0.0232} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 25.735 | {"attempt": 99350, "frameMs": 5.5858, "milliseconds": 25.7354, "offset": 536348, "script": 109, "vmMs": 20.1495} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 20.755 | {"attempt": 109716, "frameMs": 20.7231, "milliseconds": 20.755, "offset": 14388, "script": 109, "vmMs": 0.0318} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 26.839 | {"attempt": 110514, "frameMs": 26.8018, "milliseconds": 26.8388, "offset": 14592, "script": 109, "vmMs": 0.0369} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 22.133 | {"attempt": 110539, "frameMs": 22.0989, "milliseconds": 22.133, "offset": 14592, "script": 109, "vmMs": 0.034} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 16.962 | {"attempt": 112990, "frameMs": 16.9264, "milliseconds": 16.9616, "offset": 16260, "script": 109, "vmMs": 0.0351} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 23.482 | {"attempt": 156696, "frameMs": 23.4034, "milliseconds": 23.4824, "offset": 24800, "script": 109, "vmMs": 0.0789} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 17.958 | {"attempt": 157068, "frameMs": 17.9232, "milliseconds": 17.9582, "offset": 24832, "script": 109, "vmMs": 0.0349} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 23.713 | {"attempt": 187097, "frameMs": 23.6758, "milliseconds": 23.7128, "offset": 48412, "script": 109, "vmMs": 0.0368} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 18.514 | {"attempt": 198981, "frameMs": 18.4747, "milliseconds": 18.5144, "offset": 56888, "script": 109, "vmMs": 0.0396} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 18.253 | {"attempt": 210214, "frameMs": 18.2155, "milliseconds": 18.2532, "offset": 63732, "script": 109, "vmMs": 0.0376} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 17.527 | {"attempt": 215748, "frameMs": 17.5007, "milliseconds": 17.5266, "offset": 551544, "script": 109, "vmMs": 0.0258} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 18.841 | {"attempt": 220528, "frameMs": 18.8072, "milliseconds": 18.8413, "offset": 68052, "script": 109, "vmMs": 0.034} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 29.620 | {"attempt": 239124, "frameMs": 7.7423, "milliseconds": 29.6204, "offset": 1760, "script": 17525, "vmMs": 21.878} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 276.088 | {"attempt": 239208, "frameMs": 16.2595, "milliseconds": 276.0881, "offset": 107724, "script": 11543, "vmMs": 259.8285} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 17.909 | {"attempt": 242369, "frameMs": 17.8875, "milliseconds": 17.9091, "offset": 107724, "script": 11543, "vmMs": 0.0215} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 21.250 | {"attempt": 247569, "frameMs": 21.2004, "milliseconds": 21.2496, "offset": 16516, "script": 11543, "vmMs": 0.0491} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 18.276 | {"attempt": 247620, "frameMs": 18.2351, "milliseconds": 18.2761, "offset": 16516, "script": 11543, "vmMs": 0.0409} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 27.478 | {"attempt": 249672, "frameMs": 27.4045, "milliseconds": 27.4782, "offset": 17600, "script": 11543, "vmMs": 0.0735} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 18.200 | {"attempt": 249691, "frameMs": 18.1666, "milliseconds": 18.1998, "offset": 17600, "script": 11543, "vmMs": 0.0331} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 17.881 | {"attempt": 252172, "frameMs": 17.8675, "milliseconds": 17.8807, "offset": 19536, "script": 11543, "vmMs": 0.0131} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 21.172 | {"attempt": 253201, "frameMs": 21.1479, "milliseconds": 21.172, "offset": 19852, "script": 11543, "vmMs": 0.024} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 20.417 | {"attempt": 253225, "frameMs": 0.0143, "milliseconds": 20.417, "offset": 19936, "script": 17735, "vmMs": 20.4026} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 23.445 | {"attempt": 253242, "frameMs": 10.5147, "milliseconds": 23.4454, "offset": 860, "script": 17524, "vmMs": 12.9306} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 21.878 | {"attempt": 259230, "frameMs": 10.9428, "milliseconds": 21.8776, "offset": 7220, "script": 17524, "vmMs": 10.9347} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 24.711 | {"attempt": 259260, "frameMs": 12.3943, "milliseconds": 24.7112, "offset": 152240, "script": 17735, "vmMs": 12.3168} |

## FB-032: Canonical first FIELD to Party entry623 frontier (open)

**Where:** Every over-target raw View.Update from625PlayerD; source/phase/VM/frame split retained. Observer/controller cost excluded; no full-frame acceptance.

**Likely cause:** Unresolved per-row raw VM/presentation cost; one new branch workload does not establish recurring cause or resolve prior outliers.

**Likely solution:** Use focused owner/preparation/presentation diagnostics at affected instructions; no unchanged full route or isolated interval optimization.

Registered failures: `516594895ea251e7bbcdaec2`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 99.371 | {"attempt": 1, "frameMs": 44.9102, "milliseconds": 99.3715, "offset": 652, "script": 17731, "vmMs": 54.4595} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 18.642 | {"attempt": 5, "frameMs": 18.6096, "milliseconds": 18.6416, "offset": 652, "script": 17731, "vmMs": 0.0318} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 22.198 | {"attempt": 43046, "frameMs": 21.3874, "milliseconds": 22.198, "offset": 792, "script": 17731, "vmMs": 0.8105} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 19.134 | {"attempt": 49622, "frameMs": 18.3255, "milliseconds": 19.1339, "offset": 792, "script": 17731, "vmMs": 0.8082} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 19.726 | {"attempt": 50936, "frameMs": 18.8325, "milliseconds": 19.7264, "offset": 792, "script": 17731, "vmMs": 0.8938} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 19.668 | {"attempt": 57968, "frameMs": 18.9368, "milliseconds": 19.6679, "offset": 792, "script": 17731, "vmMs": 0.731} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 20.161 | {"attempt": 65388, "frameMs": 19.4803, "milliseconds": 20.1611, "offset": 792, "script": 17731, "vmMs": 0.6807} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 18.955 | {"attempt": 70806, "frameMs": 18.1487, "milliseconds": 18.9553, "offset": 792, "script": 17731, "vmMs": 0.8065} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 17.465 | {"attempt": 73191, "frameMs": 16.647, "milliseconds": 17.4655, "offset": 792, "script": 17731, "vmMs": 0.8184} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 20.505 | {"attempt": 77008, "frameMs": 19.661, "milliseconds": 20.5047, "offset": 792, "script": 17731, "vmMs": 0.8436} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 38.773 | {"attempt": 81943, "frameMs": 21.2341, "milliseconds": 38.7726, "offset": 9936, "script": 17733, "vmMs": 17.5384} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 16.886 | {"attempt": 81997, "frameMs": 16.8627, "milliseconds": 16.8856, "offset": 9936, "script": 17733, "vmMs": 0.0228} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 25.248 | {"attempt": 90024, "frameMs": 0.0111, "milliseconds": 25.2483, "offset": 2760, "script": 17738, "vmMs": 25.2371} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 19.785 | {"attempt": 92461, "frameMs": 0.0118, "milliseconds": 19.785, "offset": 2760, "script": 17738, "vmMs": 19.7731} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 16.903 | {"attempt": 103231, "frameMs": 0.0119, "milliseconds": 16.9032, "offset": 2760, "script": 17738, "vmMs": 16.8913} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 18.931 | {"attempt": 117659, "frameMs": 18.8924, "milliseconds": 18.9313, "offset": 13572, "script": 109, "vmMs": 0.0388} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 17.673 | {"attempt": 126831, "frameMs": 17.6283, "milliseconds": 17.673, "offset": 14356, "script": 109, "vmMs": 0.0446} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 17.456 | {"attempt": 127774, "frameMs": 17.4187, "milliseconds": 17.4557, "offset": 14560, "script": 109, "vmMs": 0.0369} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 21.684 | {"attempt": 134243, "frameMs": 21.6609, "milliseconds": 21.6845, "offset": 536348, "script": 109, "vmMs": 0.0235} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 21.053 | {"attempt": 134596, "frameMs": 7.364, "milliseconds": 21.0526, "offset": 17652, "script": 109, "vmMs": 13.6885} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 18.036 | {"attempt": 134644, "frameMs": 18.0046, "milliseconds": 18.036, "offset": 17652, "script": 109, "vmMs": 0.0313} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 17.280 | {"attempt": 144214, "frameMs": 17.2688, "milliseconds": 17.2803, "offset": 19672, "script": 109, "vmMs": 0.0114} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 19.020 | {"attempt": 145527, "frameMs": 18.9611, "milliseconds": 19.02, "offset": 20048, "script": 109, "vmMs": 0.0588} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 23.963 | {"attempt": 173137, "frameMs": 23.9437, "milliseconds": 23.9627, "offset": 24800, "script": 109, "vmMs": 0.0189} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 17.488 | {"attempt": 177770, "frameMs": 17.4658, "milliseconds": 17.4881, "offset": 536348, "script": 109, "vmMs": 0.0222} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 21.040 | {"attempt": 186526, "frameMs": 20.9988, "milliseconds": 21.0398, "offset": 31376, "script": 109, "vmMs": 0.041} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 19.881 | {"attempt": 187935, "frameMs": 19.8559, "milliseconds": 19.8807, "offset": 38912, "script": 109, "vmMs": 0.0247} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 27.159 | {"attempt": 195641, "frameMs": 27.135, "milliseconds": 27.1593, "offset": 536348, "script": 109, "vmMs": 0.0242} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 22.733 | {"attempt": 213307, "frameMs": 22.687, "milliseconds": 22.7328, "offset": 55224, "script": 109, "vmMs": 0.0457} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 17.123 | {"attempt": 232374, "frameMs": 17.0991, "milliseconds": 17.123, "offset": 551544, "script": 109, "vmMs": 0.0237} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 17.262 | {"attempt": 241387, "frameMs": 17.2058, "milliseconds": 17.262, "offset": 70184, "script": 109, "vmMs": 0.0562} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 29.527 | {"attempt": 257873, "frameMs": 7.7246, "milliseconds": 29.5266, "offset": 1760, "script": 17525, "vmMs": 21.8019} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 276.856 | {"attempt": 257956, "frameMs": 17.6236, "milliseconds": 276.8565, "offset": 107724, "script": 11543, "vmMs": 259.2328} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 18.439 | {"attempt": 259748, "frameMs": 18.4122, "milliseconds": 18.439, "offset": 107724, "script": 11543, "vmMs": 0.0267} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 33.288 | {"attempt": 260736, "frameMs": 32.403, "milliseconds": 33.288, "offset": 13360, "script": 11543, "vmMs": 0.8849} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 30.857 | {"attempt": 260755, "frameMs": 30.7975, "milliseconds": 30.8571, "offset": 13360, "script": 11543, "vmMs": 0.0596} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 25.926 | {"attempt": 261600, "frameMs": 25.8885, "milliseconds": 25.9262, "offset": 13936, "script": 11543, "vmMs": 0.0376} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 19.188 | {"attempt": 272184, "frameMs": 0.0122, "milliseconds": 19.1876, "offset": 19936, "script": 17735, "vmMs": 19.1753} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 22.504 | {"attempt": 272201, "frameMs": 9.9098, "milliseconds": 22.5039, "offset": 860, "script": 17524, "vmMs": 12.5935} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 18.212 | {"attempt": 277808, "frameMs": 9.1109, "milliseconds": 18.2125, "offset": 7220, "script": 17524, "vmMs": 9.1015} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 20.505 | {"attempt": 277839, "frameMs": 9.3413, "milliseconds": 20.5049, "offset": 152240, "script": 17735, "vmMs": 11.1635} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 17.372 | {"attempt": 282867, "frameMs": 0, "milliseconds": 17.3723, "offset": -1, "script": -1, "vmMs": 0} |

## FB-033: Canonical first FIELD to Party entry623 frontier (open)

**Where:** Every over-target raw View.Update from626PlayerE; source/phase/VM/frame split retained. Observer/controller cost excluded; no full-frame acceptance.

**Likely cause:** Unresolved per-row raw VM/presentation cost; one new branch workload does not establish recurring cause or resolve prior outliers.

**Likely solution:** Use focused owner/preparation/presentation diagnostics at affected instructions; no unchanged full route or isolated interval optimization.

Registered failures: `ce55f531a1e0da3c36495032`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 94.099 | {"attempt": 1, "frameMs": 39.0091, "milliseconds": 94.0987, "offset": 652, "script": 17731, "vmMs": 55.088} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 23.088 | {"attempt": 18882, "frameMs": 22.338, "milliseconds": 23.0877, "offset": 792, "script": 17731, "vmMs": 0.7496} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 20.037 | {"attempt": 29236, "frameMs": 18.6281, "milliseconds": 20.0365, "offset": 792, "script": 17731, "vmMs": 1.4082} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 23.863 | {"attempt": 34263, "frameMs": 23.0546, "milliseconds": 23.8626, "offset": 792, "script": 17731, "vmMs": 0.8079} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 18.401 | {"attempt": 45713, "frameMs": 17.5916, "milliseconds": 18.4006, "offset": 792, "script": 17731, "vmMs": 0.8089} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 25.465 | {"attempt": 52021, "frameMs": 7.747, "milliseconds": 25.4653, "offset": 9936, "script": 17733, "vmMs": 17.7181} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 25.239 | {"attempt": 52037, "frameMs": 25.2183, "milliseconds": 25.2386, "offset": 9936, "script": 17733, "vmMs": 0.0202} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 28.657 | {"attempt": 52055, "frameMs": 28.6342, "milliseconds": 28.6575, "offset": 9936, "script": 17733, "vmMs": 0.0231} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 29.570 | {"attempt": 60417, "frameMs": 0.0143, "milliseconds": 29.5698, "offset": 2760, "script": 17738, "vmMs": 29.5554} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 26.167 | {"attempt": 91808, "frameMs": 26.1438, "milliseconds": 26.1674, "offset": 536348, "script": 109, "vmMs": 0.0234} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 32.054 | {"attempt": 91906, "frameMs": 32.0308, "milliseconds": 32.0541, "offset": 536348, "script": 109, "vmMs": 0.0231} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 19.469 | {"attempt": 92470, "frameMs": 19.4487, "milliseconds": 19.4688, "offset": 536348, "script": 109, "vmMs": 0.02} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 26.082 | {"attempt": 92768, "frameMs": 26.0579, "milliseconds": 26.0816, "offset": 536348, "script": 109, "vmMs": 0.0236} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 20.551 | {"attempt": 92940, "frameMs": 20.5254, "milliseconds": 20.5511, "offset": 536348, "script": 109, "vmMs": 0.0256} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 30.246 | {"attempt": 93121, "frameMs": 4.78, "milliseconds": 30.2461, "offset": 536348, "script": 109, "vmMs": 25.4657} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 19.450 | {"attempt": 93688, "frameMs": 19.4198, "milliseconds": 19.4496, "offset": 13572, "script": 109, "vmMs": 0.0297} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 22.508 | {"attempt": 100678, "frameMs": 22.4692, "milliseconds": 22.5082, "offset": 14152, "script": 109, "vmMs": 0.0389} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 23.566 | {"attempt": 103574, "frameMs": 23.5182, "milliseconds": 23.5663, "offset": 16008, "script": 109, "vmMs": 0.0481} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 19.339 | {"attempt": 103867, "frameMs": 19.3002, "milliseconds": 19.3386, "offset": 16040, "script": 109, "vmMs": 0.0383} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 20.427 | {"attempt": 104603, "frameMs": 20.3881, "milliseconds": 20.4265, "offset": 16260, "script": 109, "vmMs": 0.0383} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 23.867 | {"attempt": 105415, "frameMs": 23.8056, "milliseconds": 23.8675, "offset": 16464, "script": 109, "vmMs": 0.0617} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 20.899 | {"attempt": 105822, "frameMs": 20.8576, "milliseconds": 20.8987, "offset": 16496, "script": 109, "vmMs": 0.041} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 22.694 | {"attempt": 105847, "frameMs": 22.6525, "milliseconds": 22.6942, "offset": 16496, "script": 109, "vmMs": 0.0416} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 16.923 | {"attempt": 107071, "frameMs": 16.8987, "milliseconds": 16.9231, "offset": 536348, "script": 109, "vmMs": 0.0243} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 17.794 | {"attempt": 107129, "frameMs": 17.7688, "milliseconds": 17.7943, "offset": 536348, "script": 109, "vmMs": 0.0255} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 17.393 | {"attempt": 107258, "frameMs": 17.3656, "milliseconds": 17.3929, "offset": 536348, "script": 109, "vmMs": 0.0273} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 35.839 | {"attempt": 107301, "frameMs": 35.8213, "milliseconds": 35.8394, "offset": 536348, "script": 109, "vmMs": 0.018} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 17.628 | {"attempt": 107354, "frameMs": 17.6066, "milliseconds": 17.628, "offset": 536348, "script": 109, "vmMs": 0.0214} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 20.668 | {"attempt": 107380, "frameMs": 20.6451, "milliseconds": 20.668, "offset": 536348, "script": 109, "vmMs": 0.0227} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 17.649 | {"attempt": 108637, "frameMs": 17.6109, "milliseconds": 17.6486, "offset": 17856, "script": 109, "vmMs": 0.0376} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 25.738 | {"attempt": 111871, "frameMs": 25.7036, "milliseconds": 25.7377, "offset": 18500, "script": 109, "vmMs": 0.034} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 26.000 | {"attempt": 112747, "frameMs": 25.9635, "milliseconds": 26.0002, "offset": 18704, "script": 109, "vmMs": 0.0366} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 27.536 | {"attempt": 115573, "frameMs": 27.4951, "milliseconds": 27.5364, "offset": 19468, "script": 109, "vmMs": 0.0412} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 42.622 | {"attempt": 135110, "frameMs": 39.5109, "milliseconds": 42.6217, "offset": 536348, "script": 109, "vmMs": 3.1107} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 18.082 | {"attempt": 145424, "frameMs": 18.0158, "milliseconds": 18.0825, "offset": 29716, "script": 109, "vmMs": 0.0666} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 20.593 | {"attempt": 145453, "frameMs": 20.5277, "milliseconds": 20.5928, "offset": 29716, "script": 109, "vmMs": 0.0649} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 16.781 | {"attempt": 146800, "frameMs": 16.7374, "milliseconds": 16.7809, "offset": 30328, "script": 109, "vmMs": 0.0434} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 20.358 | {"attempt": 151074, "frameMs": 20.3173, "milliseconds": 20.358, "offset": 40684, "script": 109, "vmMs": 0.0403} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 17.327 | {"attempt": 151344, "frameMs": 17.2791, "milliseconds": 17.3268, "offset": 40716, "script": 109, "vmMs": 0.0476} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 27.132 | {"attempt": 151357, "frameMs": 27.0928, "milliseconds": 27.1316, "offset": 40716, "script": 109, "vmMs": 0.0387} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 18.762 | {"attempt": 152207, "frameMs": 18.7118, "milliseconds": 18.7625, "offset": 536348, "script": 109, "vmMs": 0.0506} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 19.963 | {"attempt": 152232, "frameMs": 19.9109, "milliseconds": 19.963, "offset": 536348, "script": 109, "vmMs": 0.052} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 20.038 | {"attempt": 152730, "frameMs": 19.9511, "milliseconds": 20.0377, "offset": 41852, "script": 109, "vmMs": 0.0865} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 22.250 | {"attempt": 153126, "frameMs": 22.1888, "milliseconds": 22.25, "offset": 42260, "script": 109, "vmMs": 0.0612} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 17.611 | {"attempt": 153528, "frameMs": 17.576, "milliseconds": 17.6114, "offset": 42432, "script": 109, "vmMs": 0.0351} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 18.528 | {"attempt": 154970, "frameMs": 18.4924, "milliseconds": 18.5278, "offset": 42840, "script": 109, "vmMs": 0.0353} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 17.404 | {"attempt": 156591, "frameMs": 17.3818, "milliseconds": 17.4037, "offset": 536348, "script": 109, "vmMs": 0.0217} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 36.508 | {"attempt": 160403, "frameMs": 36.4835, "milliseconds": 36.5076, "offset": 536348, "script": 109, "vmMs": 0.024} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 18.562 | {"attempt": 166891, "frameMs": 18.5255, "milliseconds": 18.5621, "offset": 50928, "script": 109, "vmMs": 0.0365} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 23.447 | {"attempt": 167432, "frameMs": 23.4087, "milliseconds": 23.4468, "offset": 51336, "script": 109, "vmMs": 0.038} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 22.662 | {"attempt": 167964, "frameMs": 22.636, "milliseconds": 22.6616, "offset": 536348, "script": 109, "vmMs": 0.0255} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 20.226 | {"attempt": 196228, "frameMs": 20.192, "milliseconds": 20.2257, "offset": 69400, "script": 109, "vmMs": 0.0336} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 19.718 | {"attempt": 209184, "frameMs": 19.6775, "milliseconds": 19.718, "offset": 75376, "script": 109, "vmMs": 0.0403} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 21.539 | {"attempt": 209213, "frameMs": 21.4746, "milliseconds": 21.5394, "offset": 75376, "script": 109, "vmMs": 0.0646} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 29.199 | {"attempt": 212221, "frameMs": 7.6531, "milliseconds": 29.1986, "offset": 1760, "script": 17525, "vmMs": 21.5454} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 423.130 | {"attempt": 212310, "frameMs": 7.9941, "milliseconds": 423.1297, "offset": 107724, "script": 11543, "vmMs": 415.1355} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 17.248 | {"attempt": 213288, "frameMs": 15.9742, "milliseconds": 17.2483, "offset": 12064, "script": 11543, "vmMs": 1.274} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 18.770 | {"attempt": 213316, "frameMs": 18.7272, "milliseconds": 18.77, "offset": 12064, "script": 11543, "vmMs": 0.0427} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 18.836 | {"attempt": 213755, "frameMs": 18.802, "milliseconds": 18.8358, "offset": 12472, "script": 11543, "vmMs": 0.0336} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 18.999 | {"attempt": 214054, "frameMs": 18.9774, "milliseconds": 18.9987, "offset": 107724, "script": 11543, "vmMs": 0.0212} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 18.973 | {"attempt": 214062, "frameMs": 18.952, "milliseconds": 18.9734, "offset": 107724, "script": 11543, "vmMs": 0.0212} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 23.934 | {"attempt": 219235, "frameMs": 23.8969, "milliseconds": 23.9336, "offset": 14956, "script": 11543, "vmMs": 0.0366} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 17.349 | {"attempt": 219637, "frameMs": 17.3179, "milliseconds": 17.349, "offset": 107724, "script": 11543, "vmMs": 0.0309} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 17.602 | {"attempt": 219639, "frameMs": 17.5786, "milliseconds": 17.6016, "offset": 107724, "script": 11543, "vmMs": 0.0229} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 17.629 | {"attempt": 219641, "frameMs": 17.6032, "milliseconds": 17.6287, "offset": 107724, "script": 11543, "vmMs": 0.0254} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 21.159 | {"attempt": 219656, "frameMs": 21.1223, "milliseconds": 21.159, "offset": 15500, "script": 11543, "vmMs": 0.0367} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 23.737 | {"attempt": 219675, "frameMs": 23.7001, "milliseconds": 23.7367, "offset": 15500, "script": 11543, "vmMs": 0.0365} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 19.388 | {"attempt": 220366, "frameMs": 19.3525, "milliseconds": 19.3884, "offset": 15940, "script": 11543, "vmMs": 0.0358} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 18.946 | {"attempt": 226653, "frameMs": 0.0157, "milliseconds": 18.9456, "offset": 19936, "script": 17735, "vmMs": 18.9299} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 24.416 | {"attempt": 226670, "frameMs": 11.5569, "milliseconds": 24.4158, "offset": 860, "script": 17524, "vmMs": 12.8588} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 18.892 | {"attempt": 232130, "frameMs": 9.1028, "milliseconds": 18.8921, "offset": 7220, "script": 17524, "vmMs": 9.7892} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 21.098 | {"attempt": 232160, "frameMs": 9.7198, "milliseconds": 21.0975, "offset": 152240, "script": 17735, "vmMs": 11.3775} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 19.922 | {"attempt": 237129, "frameMs": 0.0352, "milliseconds": 19.9217, "offset": 3776, "script": 17527, "vmMs": 19.8864} |

## FB-034: Canonical Party actual-draw observation627 (open)

**Where:** All over-target raw View.Update samples from627PlayerG; observer excluded, not complete-frame acceptance

**Likely cause:** Unresolved per-row VM/presentation cost; isolated frontier does not establish recurring cause or close prior failures.

**Likely solution:** Focused owner/preparation/presentation diagnostics; no unchanged route or isolated interval replay.

Registered failures: `586fb9fb111004a267416279`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 88.266 | {"attempt": 1, "frameMs": 29.1309, "milliseconds": 88.2657, "offset": 652, "script": 17731, "vmMs": 59.1334} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 27.445 | {"attempt": 574, "frameMs": 27.4125, "milliseconds": 27.4445, "offset": 652, "script": 17731, "vmMs": 0.0319} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.169 | {"attempt": 26399, "frameMs": 18.4208, "milliseconds": 19.1687, "offset": 792, "script": 17731, "vmMs": 0.7479} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 35.529 | {"attempt": 37633, "frameMs": 34.7198, "milliseconds": 35.5288, "offset": 792, "script": 17731, "vmMs": 0.8089} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 45.090 | {"attempt": 43780, "frameMs": 43.8873, "milliseconds": 45.0901, "offset": 792, "script": 17731, "vmMs": 1.2027} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 28.950 | {"attempt": 64994, "frameMs": 11.462, "milliseconds": 28.95, "offset": 9936, "script": 17733, "vmMs": 17.4879} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 25.921 | {"attempt": 73693, "frameMs": 0.0141, "milliseconds": 25.9206, "offset": 2760, "script": 17738, "vmMs": 25.9065} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 17.357 | {"attempt": 82885, "frameMs": 0.0121, "milliseconds": 17.3574, "offset": 2760, "script": 17738, "vmMs": 17.3453} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 18.251 | {"attempt": 89729, "frameMs": 0.0103, "milliseconds": 18.2506, "offset": 2760, "script": 17738, "vmMs": 18.2402} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 17.151 | {"attempt": 103417, "frameMs": 17.1223, "milliseconds": 17.1511, "offset": 536348, "script": 109, "vmMs": 0.0288} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 30.971 | {"attempt": 103865, "frameMs": 6.7118, "milliseconds": 30.9709, "offset": 536348, "script": 109, "vmMs": 24.259} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 20.138 | {"attempt": 112440, "frameMs": 20.1033, "milliseconds": 20.1381, "offset": 13980, "script": 109, "vmMs": 0.0348} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 18.814 | {"attempt": 113621, "frameMs": 18.7705, "milliseconds": 18.8135, "offset": 14356, "script": 109, "vmMs": 0.0429} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 16.728 | {"attempt": 119143, "frameMs": 16.6845, "milliseconds": 16.7279, "offset": 16496, "script": 109, "vmMs": 0.0434} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 18.371 | {"attempt": 119552, "frameMs": 18.295, "milliseconds": 18.3706, "offset": 16924, "script": 109, "vmMs": 0.0756} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 20.991 | {"attempt": 120894, "frameMs": 20.9274, "milliseconds": 20.9909, "offset": 536348, "script": 109, "vmMs": 0.0635} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.220 | {"attempt": 122889, "frameMs": 19.1853, "milliseconds": 19.2195, "offset": 18060, "script": 109, "vmMs": 0.0341} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 18.134 | {"attempt": 131081, "frameMs": 18.0851, "milliseconds": 18.1337, "offset": 19704, "script": 109, "vmMs": 0.0485} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 16.929 | {"attempt": 152839, "frameMs": 16.8897, "milliseconds": 16.9291, "offset": 21316, "script": 109, "vmMs": 0.0394} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 23.639 | {"attempt": 152865, "frameMs": 23.6046, "milliseconds": 23.6389, "offset": 21316, "script": 109, "vmMs": 0.0342} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 27.362 | {"attempt": 153175, "frameMs": 27.313, "milliseconds": 27.3616, "offset": 21724, "script": 109, "vmMs": 0.0486} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 20.791 | {"attempt": 164543, "frameMs": 20.7583, "milliseconds": 20.7905, "offset": 536348, "script": 109, "vmMs": 0.0322} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.324 | {"attempt": 168210, "frameMs": 19.2776, "milliseconds": 19.3236, "offset": 29072, "script": 109, "vmMs": 0.046} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 31.224 | {"attempt": 172802, "frameMs": 31.1862, "milliseconds": 31.2236, "offset": 30904, "script": 109, "vmMs": 0.0373} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 22.724 | {"attempt": 175617, "frameMs": 22.6961, "milliseconds": 22.7236, "offset": 536348, "script": 109, "vmMs": 0.0275} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 17.171 | {"attempt": 176330, "frameMs": 17.1391, "milliseconds": 17.171, "offset": 40684, "script": 109, "vmMs": 0.0318} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 16.811 | {"attempt": 205465, "frameMs": 16.7809, "milliseconds": 16.8105, "offset": 58388, "script": 109, "vmMs": 0.0295} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.252 | {"attempt": 209708, "frameMs": 19.2301, "milliseconds": 19.2517, "offset": 536348, "script": 109, "vmMs": 0.0216} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 18.531 | {"attempt": 220384, "frameMs": 18.5077, "milliseconds": 18.5306, "offset": 536348, "script": 109, "vmMs": 0.0229} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 21.047 | {"attempt": 223843, "frameMs": 21.0077, "milliseconds": 21.0473, "offset": 67676, "script": 109, "vmMs": 0.0395} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 22.173 | {"attempt": 224277, "frameMs": 22.1325, "milliseconds": 22.1729, "offset": 67848, "script": 109, "vmMs": 0.0404} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.012 | {"attempt": 230164, "frameMs": 18.9615, "milliseconds": 19.0118, "offset": 70760, "script": 109, "vmMs": 0.0503} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 28.404 | {"attempt": 244698, "frameMs": 8, "milliseconds": 28.4038, "offset": 1760, "script": 17525, "vmMs": 20.4037} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 268.712 | {"attempt": 244785, "frameMs": 9.2065, "milliseconds": 268.7124, "offset": 107724, "script": 11543, "vmMs": 259.5058} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 18.408 | {"attempt": 248388, "frameMs": 18.3714, "milliseconds": 18.4084, "offset": 13936, "script": 11543, "vmMs": 0.0369} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.788 | {"attempt": 255550, "frameMs": 19.7544, "milliseconds": 19.7879, "offset": 17600, "script": 11543, "vmMs": 0.0335} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 21.945 | {"attempt": 256423, "frameMs": 21.9062, "milliseconds": 21.9446, "offset": 18552, "script": 11543, "vmMs": 0.0383} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 29.114 | {"attempt": 258477, "frameMs": 29.0857, "milliseconds": 29.1136, "offset": 107724, "script": 11543, "vmMs": 0.0279} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 18.457 | {"attempt": 258481, "frameMs": 0.0114, "milliseconds": 18.4568, "offset": 19936, "script": 17735, "vmMs": 18.4454} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 25.078 | {"attempt": 258498, "frameMs": 11.9289, "milliseconds": 25.078, "offset": 860, "script": 17524, "vmMs": 13.1491} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 25.385 | {"attempt": 264290, "frameMs": 12.7744, "milliseconds": 25.3854, "offset": 7220, "script": 17524, "vmMs": 12.6109} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 20.319 | {"attempt": 264320, "frameMs": 9.1258, "milliseconds": 20.3189, "offset": 152240, "script": 17735, "vmMs": 11.193} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 18.508 | {"attempt": 270017, "frameMs": 0.0441, "milliseconds": 18.5084, "offset": 3776, "script": 17527, "vmMs": 18.4642} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.333 | {"attempt": 328671, "frameMs": 0.0375, "milliseconds": 19.3329, "offset": 3776, "script": 17527, "vmMs": 19.2953} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 17.556 | {"attempt": 338410, "frameMs": 0.0488, "milliseconds": 17.5556, "offset": 3776, "script": 17527, "vmMs": 17.5067} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 16.996 | {"attempt": 341399, "frameMs": 0.0386, "milliseconds": 16.9957, "offset": 3776, "script": 17527, "vmMs": 16.957} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 16.762 | {"attempt": 350581, "frameMs": 0.041, "milliseconds": 16.7625, "offset": 3776, "script": 17527, "vmMs": 16.7215} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 18.148 | {"attempt": 360839, "frameMs": 0.0378, "milliseconds": 18.1479, "offset": 3776, "script": 17527, "vmMs": 18.11} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 17.315 | {"attempt": 384075, "frameMs": 0.2255, "milliseconds": 17.3146, "offset": 3776, "script": 17527, "vmMs": 17.089} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 22.151 | {"attempt": 384400, "frameMs": 0.1772, "milliseconds": 22.1507, "offset": 3776, "script": 17527, "vmMs": 21.9734} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 17.461 | {"attempt": 401280, "frameMs": 0.0352, "milliseconds": 17.4612, "offset": 3776, "script": 17527, "vmMs": 17.426} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 21.428 | {"attempt": 402567, "frameMs": 0.043, "milliseconds": 21.4281, "offset": 3776, "script": 17527, "vmMs": 21.385} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 17.261 | {"attempt": 410433, "frameMs": 0.0378, "milliseconds": 17.2608, "offset": 3776, "script": 17527, "vmMs": 17.2229} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 20.421 | {"attempt": 423334, "frameMs": 0.0407, "milliseconds": 20.421, "offset": 3776, "script": 17527, "vmMs": 20.3803} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.742 | {"attempt": 424538, "frameMs": 0.0381, "milliseconds": 19.7422, "offset": 3776, "script": 17527, "vmMs": 19.7041} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 34.345 | {"attempt": 428892, "frameMs": 0.0405, "milliseconds": 34.3446, "offset": 3776, "script": 17527, "vmMs": 34.304} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 17.063 | {"attempt": 447054, "frameMs": 0.0363, "milliseconds": 17.063, "offset": 3776, "script": 17527, "vmMs": 17.0266} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 25.811 | {"attempt": 468302, "frameMs": 0.0364, "milliseconds": 25.8108, "offset": 3776, "script": 17527, "vmMs": 25.7744} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 25.740 | {"attempt": 506220, "frameMs": 0.0379, "milliseconds": 25.7399, "offset": 3776, "script": 17527, "vmMs": 25.7019} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 25.499 | {"attempt": 508448, "frameMs": 0.0428, "milliseconds": 25.4988, "offset": 3776, "script": 17527, "vmMs": 25.456} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 28.719 | {"attempt": 524820, "frameMs": 0.0417, "milliseconds": 28.7189, "offset": 3776, "script": 17527, "vmMs": 28.6772} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 18.759 | {"attempt": 528546, "frameMs": 0.0381, "milliseconds": 18.7586, "offset": 3776, "script": 17527, "vmMs": 18.7205} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 22.647 | {"attempt": 541500, "frameMs": 0.0406, "milliseconds": 22.6467, "offset": 3776, "script": 17527, "vmMs": 22.6061} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 24.104 | {"attempt": 566422, "frameMs": 0.0529, "milliseconds": 24.1036, "offset": 3776, "script": 17527, "vmMs": 24.0507} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 16.979 | {"attempt": 573879, "frameMs": 0.0398, "milliseconds": 16.9791, "offset": 3776, "script": 17527, "vmMs": 16.9393} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.165 | {"attempt": 584841, "frameMs": 0.0436, "milliseconds": 19.1649, "offset": 3776, "script": 17527, "vmMs": 19.1213} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 16.904 | {"attempt": 656421, "frameMs": 0.0385, "milliseconds": 16.9036, "offset": 3776, "script": 17527, "vmMs": 16.865} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.453 | {"attempt": 697315, "frameMs": 0.0385, "milliseconds": 19.453, "offset": 3776, "script": 17527, "vmMs": 19.4145} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.770 | {"attempt": 700204, "frameMs": 0.0384, "milliseconds": 19.7698, "offset": 3776, "script": 17527, "vmMs": 19.7313} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 17.800 | {"attempt": 706612, "frameMs": 0.0367, "milliseconds": 17.7996, "offset": 3776, "script": 17527, "vmMs": 17.7628} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 17.021 | {"attempt": 709730, "frameMs": 0.0363, "milliseconds": 17.0213, "offset": 3776, "script": 17527, "vmMs": 16.985} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 17.313 | {"attempt": 712831, "frameMs": 0.0377, "milliseconds": 17.313, "offset": 3776, "script": 17527, "vmMs": 17.2752} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 31.822 | {"attempt": 718920, "frameMs": 0.0436, "milliseconds": 31.8217, "offset": 3776, "script": 17527, "vmMs": 31.778} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 25.830 | {"attempt": 788904, "frameMs": 0.0416, "milliseconds": 25.83, "offset": 3776, "script": 17527, "vmMs": 25.7883} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 30.585 | {"attempt": 790013, "frameMs": 0.0358, "milliseconds": 30.5849, "offset": 3776, "script": 17527, "vmMs": 30.5491} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 25.388 | {"attempt": 803063, "frameMs": 0.0516, "milliseconds": 25.3884, "offset": 3776, "script": 17527, "vmMs": 25.3367} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 18.528 | {"attempt": 819279, "frameMs": 0.0366, "milliseconds": 18.528, "offset": 3776, "script": 17527, "vmMs": 18.4913} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 20.172 | {"attempt": 841335, "frameMs": 0.0412, "milliseconds": 20.1724, "offset": 3776, "script": 17527, "vmMs": 20.1312} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.556 | {"attempt": 949573, "frameMs": 0.0406, "milliseconds": 19.5563, "offset": 3776, "script": 17527, "vmMs": 19.5157} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 24.229 | {"attempt": 983704, "frameMs": 0.0329, "milliseconds": 24.2289, "offset": 3776, "script": 17527, "vmMs": 24.1959} |

## FB-035: Canonical Party actual-draw publication628 (open)

**Where:** All over-target raw View.Update samples from628PlayerH; observer excluded, not complete-frame acceptance

**Likely cause:** Unresolved per-row VM/presentation cost; isolated frontier does not establish recurring cause or close prior failures.

**Likely solution:** Focused owner/preparation/presentation diagnostics; no unchanged route or isolated interval replay.

Registered failures: `78ea2b211de013ad5b4dc086`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 86.318 | {"attempt": 1, "frameMs": 26.7606, "milliseconds": 86.3178, "offset": 652, "script": 17731, "vmMs": 59.5553} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 17.607 | {"attempt": 450, "frameMs": 17.5872, "milliseconds": 17.6069, "offset": 652, "script": 17731, "vmMs": 0.0197} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 19.803 | {"attempt": 16378, "frameMs": 19.1226, "milliseconds": 19.8034, "offset": 792, "script": 17731, "vmMs": 0.6807} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 17.591 | {"attempt": 34111, "frameMs": 16.8736, "milliseconds": 17.5914, "offset": 792, "script": 17731, "vmMs": 0.7177} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 16.773 | {"attempt": 36302, "frameMs": 16.042, "milliseconds": 16.7734, "offset": 792, "script": 17731, "vmMs": 0.7313} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 18.433 | {"attempt": 38934, "frameMs": 17.4971, "milliseconds": 18.4334, "offset": 792, "script": 17731, "vmMs": 0.9362} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 18.052 | {"attempt": 40663, "frameMs": 17.1665, "milliseconds": 18.0521, "offset": 792, "script": 17731, "vmMs": 0.8855} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 17.401 | {"attempt": 41019, "frameMs": 16.637, "milliseconds": 17.4015, "offset": 792, "script": 17731, "vmMs": 0.7644} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 19.031 | {"attempt": 41852, "frameMs": 17.8168, "milliseconds": 19.0311, "offset": 792, "script": 17731, "vmMs": 1.2143} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 21.825 | {"attempt": 58111, "frameMs": 7.5431, "milliseconds": 21.8252, "offset": 9936, "script": 17733, "vmMs": 14.282} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 22.687 | {"attempt": 58142, "frameMs": 22.6636, "milliseconds": 22.6873, "offset": 9936, "script": 17733, "vmMs": 0.0235} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 20.569 | {"attempt": 58166, "frameMs": 20.5478, "milliseconds": 20.5689, "offset": 9936, "script": 17733, "vmMs": 0.021} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 25.195 | {"attempt": 58190, "frameMs": 25.1721, "milliseconds": 25.1953, "offset": 9936, "script": 17733, "vmMs": 0.0232} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 31.306 | {"attempt": 66484, "frameMs": 0.0125, "milliseconds": 31.3062, "offset": 2760, "script": 17738, "vmMs": 31.2937} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 18.797 | {"attempt": 80688, "frameMs": 0.0102, "milliseconds": 18.7966, "offset": 2760, "script": 17738, "vmMs": 18.7863} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 18.595 | {"attempt": 95242, "frameMs": 6.3081, "milliseconds": 18.5952, "offset": 536348, "script": 109, "vmMs": 12.2871} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 20.458 | {"attempt": 109313, "frameMs": 20.4463, "milliseconds": 20.4581, "offset": 16008, "script": 109, "vmMs": 0.0117} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 16.686 | {"attempt": 111877, "frameMs": 16.6348, "milliseconds": 16.6857, "offset": 16496, "script": 109, "vmMs": 0.0507} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 19.105 | {"attempt": 113363, "frameMs": 19.0816, "milliseconds": 19.1053, "offset": 536348, "script": 109, "vmMs": 0.0237} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 18.219 | {"attempt": 114795, "frameMs": 18.1797, "milliseconds": 18.2194, "offset": 17856, "script": 109, "vmMs": 0.0396} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 20.835 | {"attempt": 120044, "frameMs": 20.7946, "milliseconds": 20.8349, "offset": 19044, "script": 109, "vmMs": 0.0403} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 17.127 | {"attempt": 142325, "frameMs": 0.0135, "milliseconds": 17.1272, "offset": 20912, "script": 109, "vmMs": 17.1137} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 17.071 | {"attempt": 158974, "frameMs": 17.0362, "milliseconds": 17.071, "offset": 25948, "script": 109, "vmMs": 0.0347} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 16.709 | {"attempt": 183597, "frameMs": 16.6256, "milliseconds": 16.7085, "offset": 536348, "script": 109, "vmMs": 0.0828} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 18.446 | {"attempt": 192613, "frameMs": 18.4063, "milliseconds": 18.4461, "offset": 52620, "script": 109, "vmMs": 0.0398} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 21.623 | {"attempt": 194237, "frameMs": 21.5794, "milliseconds": 21.623, "offset": 53936, "script": 109, "vmMs": 0.0435} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 17.855 | {"attempt": 196989, "frameMs": 17.8167, "milliseconds": 17.8549, "offset": 55632, "script": 109, "vmMs": 0.038} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 18.516 | {"attempt": 204194, "frameMs": 18.4441, "milliseconds": 18.5157, "offset": 59796, "script": 109, "vmMs": 0.0715} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 18.330 | {"attempt": 206091, "frameMs": 18.3059, "milliseconds": 18.3296, "offset": 536348, "script": 109, "vmMs": 0.0236} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 20.532 | {"attempt": 208806, "frameMs": 20.4961, "milliseconds": 20.5319, "offset": 62748, "script": 109, "vmMs": 0.0357} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 25.544 | {"attempt": 234483, "frameMs": 25.5042, "milliseconds": 25.5438, "offset": 73716, "script": 109, "vmMs": 0.0396} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 21.066 | {"attempt": 237862, "frameMs": 21.0305, "milliseconds": 21.0658, "offset": 75344, "script": 109, "vmMs": 0.0352} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 28.626 | {"attempt": 241818, "frameMs": 7.9486, "milliseconds": 28.626, "offset": 1760, "script": 17525, "vmMs": 20.6773} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 270.119 | {"attempt": 241906, "frameMs": 9.012, "milliseconds": 270.1192, "offset": 107724, "script": 11543, "vmMs": 261.1071} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 16.758 | {"attempt": 242113, "frameMs": 15.7691, "milliseconds": 16.758, "offset": 11656, "script": 11543, "vmMs": 0.9887} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 19.938 | {"attempt": 242121, "frameMs": 19.8943, "milliseconds": 19.9377, "offset": 11656, "script": 11543, "vmMs": 0.0434} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 29.167 | {"attempt": 243327, "frameMs": 29.1429, "milliseconds": 29.1668, "offset": 107724, "script": 11543, "vmMs": 0.0238} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 17.689 | {"attempt": 243343, "frameMs": 17.6628, "milliseconds": 17.6888, "offset": 107724, "script": 11543, "vmMs": 0.0259} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 16.732 | {"attempt": 246266, "frameMs": 16.6686, "milliseconds": 16.7317, "offset": 14516, "script": 11543, "vmMs": 0.0631} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 17.204 | {"attempt": 248870, "frameMs": 17.1691, "milliseconds": 17.2037, "offset": 107724, "script": 11543, "vmMs": 0.0344} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 18.442 | {"attempt": 250255, "frameMs": 18.4171, "milliseconds": 18.4416, "offset": 107724, "script": 11543, "vmMs": 0.0244} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 17.242 | {"attempt": 255182, "frameMs": 0.0164, "milliseconds": 17.2421, "offset": 19936, "script": 17735, "vmMs": 17.2257} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 23.383 | {"attempt": 255199, "frameMs": 10.1567, "milliseconds": 23.3832, "offset": 860, "script": 17524, "vmMs": 13.2264} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 18.811 | {"attempt": 260771, "frameMs": 9.5087, "milliseconds": 18.8111, "offset": 7220, "script": 17524, "vmMs": 9.3023} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 21.203 | {"attempt": 260801, "frameMs": 9.7493, "milliseconds": 21.2034, "offset": 152240, "script": 17735, "vmMs": 11.4541} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 20.029 | {"attempt": 266159, "frameMs": 0.0337, "milliseconds": 20.0291, "offset": 3776, "script": 17527, "vmMs": 19.9953} |

## FB-036: Generated debug field map and battle presentation, managed per-record draw (669K-N) (open)

**Where:** Development FIELD profile, user session 669K (windowed): FIELD/BTL/REWARD/WARPD/WARPU graphics-wait frames present in 29-36 ms. 669N diagnostic split of an ENTERMAP map frame (1,892 active records, 1,890 sprites, 177 native flushes): managed record draw 23.6-24.6 ms (composition 6.9, matrix/position 5.1, sprite transform 6.7, fill 0.7, flush 1.7), native draws 1.6, readback+upload 3.9-4.7, native Present 0.09.

**Likely cause:** Port-side managed cost of the exact-float per-record path (Sys4PreparedRecordRasterHost.Draw: composition update, SSE-emulated matrix products, sprite coordinate transform) under the Mono JIT, ~12.5 us per record on 1,890 map sprites per frame; native does the same walk in C++.

**Likely solution:** Bit-exact host-side work reduction at the VM<->native boundary: reuse a record's computed transform/clip/vertices when its inputs (record words, facts, view, composition state, clock dependence) are unchanged, and remove allocations in the hot path; verify with per-frame hashes against the unchanged build before/after. No change to authored timing or drawing order. 669T/U: exact view-product memo and native deferred sprite state restore. Remaining per full redraw (agent FIELD): managed record dispatch ~8.3 ms (composition bookkeeping 2.2, sprite 3.3, facts/clip/matrix/view ~1.5), readback GPU wait + convert ~3.1, Unity flip/upload ~2. Next levers: avoid the per-pixel convert + managed row flip (native bottom-up BGRA copy into the upload buffer), then remaining per-record managed overhead.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/DebugFieldGeneratedUser669-20261021-065308/frame-journal.tsv | 189.613 | {"script": "FIELD.BIN", "updates": 3160, "p50": 33.0, "p95": 56.785, "max": 189.613, "over16": 1896, "over33": 1580, "meanVmMs": 11.715, "meanPresentMs": 9.308} |
| Tools/Artifacts/Frontend576/DebugFieldGeneratedUser669-20261021-065308/frame-journal.tsv | 30242.199 | {"script": "BTL.BIN", "updates": 2854, "p50": 16.701, "p95": 39.837, "max": 30242.199, "over16": 1634, "over33": 575, "meanVmMs": 14.665, "meanPresentMs": 6.799} |
| Tools/Artifacts/Frontend576/DebugFieldGeneratedUser669-20261021-065308/frame-journal.tsv | 82.213 | {"script": "REWARD.BIN", "updates": 50, "p50": 34.166, "p95": 54.88, "max": 82.213, "over16": 30, "over33": 27, "meanVmMs": 10.012, "meanPresentMs": 9.792} |
| Tools/Artifacts/Frontend576/DebugFieldGeneratedUser669-20261021-065308/frame-journal.tsv | 91.024 | {"script": "WARPD.BIN", "updates": 67, "p50": 33.145, "p95": 81.603, "max": 91.024, "over16": 59, "over33": 38, "meanVmMs": 2.881, "meanPresentMs": 29.706} |
| Tools/Artifacts/Frontend576/DebugFieldGeneratedUser669-20261021-065308/frame-journal.tsv | 94.280 | {"script": "WARPU.BIN", "updates": 26, "p50": 32.473, "p95": 76.812, "max": 94.28, "over16": 23, "over33": 11, "meanVmMs": 3.018, "meanPresentMs": 29.355} |
| Tools/Artifacts/Frontend576/ClaudeDebugFieldGen669N/frame-journal.tsv | 29.628 | ENTERMAP graphics-wait-pending split: range_record_draw 24.584 ms over 1892 records; rec_composition 6.957, rec_matrix 5.254, rec_transform 6.662, rec_fill 0.717, rec_flush 1.682/177 |
| Tools/Artifacts/Frontend576/ClaudeDebugFieldGen669P/frame-journal.tsv | 18.500 | 669P exact memos (sprite transform, draw matrix): 38 ENTERMAP graphics-wait-pending frames mean present 29.4 -> 18.5 ms; rec_matrix 5.16 -> 0.31, rec_transform 6.76 -> 0.42; composition 7.0 unchanged; verify run ClaudeDebugFieldGenVerify669P recomputed every hit without difference |
| Tools/Artifacts/Frontend576/DebugFieldGeneratedUser669-20261021-081149/frame-journal.tsv | 23.280 | User 669S session (battle entry now ~0.1 s, user: battle choppy throughout): BTL 4,155 user Updates, interval p50 16.74 / p95 27.55 ms, 2,607 over 16.67, 98 over 33. 1,192 full-redraw frames (~2,087 records) mean present 23.28 ms: rec_composition 7.86, rec_sprite 6.81 (flush 3.67), range_present 5.56; VM 1.8. Non-redraw frames hold 16.7 ms, so redraw frames alternate with vsync frames. FIELD full redraws show the same split. |
| Tools/Artifacts/Frontend576/ClaudeDebugFieldGen669T/frame-journal.tsv | 13.130 | 669T exact view-product memo (in-view channel*view MultiplySse, the remaining uncached product in rec_composition): 87 full-redraw frames mean present 17.24 -> 13.13 ms; rec_composition 7.40 -> 2.15 (+ rec_view 0.50; finite 0.30, cache hit 0.75). Verify run ClaudeDebugFieldGenVerify669T recomputed every hit, PARTY_READY, 0 exceptions. |
| Tools/Artifacts/Frontend576/ClaudeDebugFieldGen669U/frame-journal.tsv | 12.530 | 669U native deferred sprite state restore (sys4_target_raster ABI 2: consecutive sprite packets to one destination keep the captured state block pending; every other call restores first; GPU oracle 128 cases + deferred-vs-per-packet sequence exact): rec_flush 1.79 -> 0.49, rec_sprite 4.54 -> 3.30; full-redraw Update 20.29 (669S) -> 14.72 ms. Readback split: GetRenderTargetData 0.01, lock/convert 3.13 (GPU wait inside LockRect); range_present 5.5 also holds the Unity row flip/upload. Verify ClaudeDebugFieldGenVerify669U and Dungeon ClaudeDebugMap669U PARTY_READY, 0 exceptions. |

## FB-037: Battle entry blocked on all map units' movie families (669K) (open)

**Where:** BTL.BIN first instruction (17551 stop 0x3F8C graphics-wait-requested), user session 669K: one Update of 30,242 ms (VM 30,186) at the first battle, 8,846 ms at a later one.

**Likely cause:** The port's BTL entry hook waited for every current map unit's BTANINIT families (24 sources, two helper-bridge leases each on the generated map) while FIELD map-effect sources were still preparing; native BTL loads only its BTANINIT row and cut-ins. 669Q: the dominant cost was Mono thread-pool starvation (every live helper bridge holds a pool thread; the default minimum 12 makes later preparations, including battle music candidates, wait for slow thread injection); the helper itself needs 45-110 ms per source.

**Likely solution:** 669O: BTL entry only reprioritizes the background queue; waits happen at the native load points with exact sources (BTANINIT row, each cut-in create). Remaining cost when a needed source is still unprepared: helper bridge start (~2-4 s per source); next lever is earlier/narrower speculation or a cheaper bridge. 669S: development host sets the pool minimum (workers 256, IO 200, clamped to runtime maxima, fails closed if refused). 672: battle entry and FIELD return music prepared (done); remaining hitches are managed GC (steady ~9 MB/s allocation, source to be captured with an allocation profiler) and per-frame cost without slack (record draw + backbuffer readback).

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/DebugFieldGeneratedUser669-20261021-065308/frame-journal.tsv | 30242.199 | row 2030: BTL 17551 0x3F8C native-graphics-wait-requested vmMs 30185.626 instructions 18782 |
| Tools/Artifacts/Frontend576/DebugFieldGeneratedUser669-20261021-065308/frame-journal.tsv | 8846.469 | row 2689: BTL 17551 0x3F8C vmMs 8688.785 instructions 19154 |
| Tools/Artifacts/Frontend576/DebugFieldGeneratedUser669-20261021-075012/Player.log | 5905.000 | 669P user session: CANONICAL_BATTLE_ENTRY musicMs=5904 (2nd entry 2809, later 1); mid-battle BTANINIT row waits 4869 (13585/13586), 6172 (13630), 2322 (13632) ms |
| Tools/Artifacts/DebugField669/bridge-Q/movie-bridge-timing669.txt | 109.000 | 669Q isolated helper preparation per source: 13630 44-88 ms, 13585 109 ms (probe, sequential) |
| Tools/Artifacts/Frontend576/ClaudeDebugFieldGen669S/Player.log | 3212.000 | 669S thread-pool minimum 256/200: 22 FIELD map-effect sources ready 3212 ms after start of preparation (669P user session: 24 in 87609 ms); default minimum 12 gave 0.6-1.6 s per source (669Q) |
| Tools/Artifacts/Frontend576/ClaudeDebugAutoPlayGen670O/frame-journal.tsv | 188.600 | 670O automatic Debug Map play (32 battles): each battle entry is one Update of 130-190 ms at BTL 0x3F8C graphics-wait-requested (VM 114-172 ms; CANONICAL_BATTLE_ENTRY 137-170 ms, battle music preparation). Battle frames otherwise p50 18.6 / p95 24.2 ms. Next lever: start the battle music candidate earlier (before BTL entry) so the entry Update does not wait. |
| Tools/Artifacts/Frontend576/DebugAutoPlay670-20261021-124325/frame-journal.tsv | 200.040 | 671D (prepared-copy reuse + unit battle music prepared at FIELD entry): all 32 CANONICAL_BATTLE_ENTRY at 0-6 ms (music reused, was 130-190 ms in 670O). BTL frames p50 19.1, p95 26.3 ms, 77 over 33 ms: 30 inside Update, 47 gaps outside Update (max 200 ms at 0x3F8C graphics-wait-pending, Update 21 ms); likely the synchronous replenish decode/GC after entry |
| Tools/Artifacts/Frontend576/DebugAutoPlay670-20261021-140349/frame-journal.tsv | 147.439 | 671K (replenish deferred to a later FIELD pass): 32/32 entries 0-5 ms reused (31 x23, 33 x9); same 8531 BTL updates: p50 19.0, p95 23.6 ms, 17 over 33 ms (4 inside Update, max 46.9 ms at 0x49E8 VM 31 ms; 13 gaps outside Update, max 147 ms at 0x3F8C with Update 16.8 ms). Remaining: attribute the outside-Update gaps (GC/OS scheduling of the hidden player) and the 0x49E8 VM pass |
| Tools/Artifacts/Frontend576/DebugAutoPlay670-20261021-165909/Player.log | 171.700 | 672A --canonical-slow-instructions 2: FIELD 0x23ADC play-bgm (stage BGM G140417 restarted after every battle) 118-172 ms x32 (p50 138, a synchronous first-buffer decode: the FIELD-entry copy was claimed); BTL 0x3FB0 play-bgm 5-49 ms (the 0x49E8 VM pass); BTL presents 0x20C carry the ~16 ms pacing. Run timing perturbed by its own logging (5,300 lines) |
| Tools/Artifacts/Frontend576/DebugAutoPlay670-20261021-171034/frame-journal.tsv | 139.194 | 672B (spare prepared copy of G140417/FD3A7 kept while FIELD runs): 0x23ADC 4-29 ms (p50 6.2), BTL p95 21.3 ms, 19 BTL frames over 33 ms: 3 battle-entry gaps 85-122 ms with 18-26 MB heap growth, 16 frames 33-38 ms (Update ~16 ms incl. present pacing + 15-22 ms outside: per-frame cost leaves no slack: record draw ~9.5 ms for ~2,084 records, backbuffer readback ~4-6 ms GPU sync). After FIELD start 225/30,491 frames over 33 ms: 133 Update > 33 ms (MVSEEK up to 66 ms, DRAWMAP, WARPU), 26 heap jumps > 8 MB, 21 full collections (up to 442 ms) |
| Tools/Artifacts/Frontend576/DebugAutoPlay670-20261021-173729/frame-journal.tsv | 146.743 | 672D allocation attribution: ~4.7 GB managed heap growth after FIELD start (~9 MB/s); VFS whole-entry reads 48 MB and 70 Ogg preparations do not explain it; GC.GetAllocatedBytesForCurrentThread returns 0 on this Mono runtime. The 20-30 MB jumps are likely collector heap expansion granularity. Next: allocation capture with a Unity development-build profiler, then remove the steady per-frame allocation |

## FB-038: Party/select menus and FIELD idle VM passes (669K) (open)

**Where:** User session 669K: FELLOW/SELACT/FELLOWSTATUS/SELBOMB updates with mean VM 14-16 ms and p95 ~56 ms intervals; FIELD idle native-short-sleep-pending passes 16.2 ms VM for ~2,186 instructions.

**Likely cause:** Unresolved: the VM time of short-sleep passes may include the authored sleep pacing rather than work; menu p95 frames coincide with presentation passes. Not yet split.

**Likely solution:** Split VM time into executed work versus authored wait in the journal, then target the remaining work.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/DebugFieldGeneratedUser669-20261021-065308/frame-journal.tsv | 92.429 | {"script": "FELLOW.BIN", "updates": 1881, "p50": 12.072, "p95": 56.771, "max": 92.429, "over16": 863, "over33": 841, "meanVmMs": 16.311, "meanPresentMs": 0.054} |
| Tools/Artifacts/Frontend576/DebugFieldGeneratedUser669-20261021-065308/frame-journal.tsv | 73.718 | {"script": "SELACT.BIN", "updates": 418, "p50": 14.778, "p95": 56.361, "max": 73.718, "over16": 187, "over33": 181, "meanVmMs": 15.449, "meanPresentMs": 0.057} |
| Tools/Artifacts/Frontend576/DebugFieldGeneratedUser669-20261021-065308/frame-journal.tsv | 59.125 | {"script": "FELLOWSTATUS.BIN", "updates": 188, "p50": 14.131, "p95": 55.93, "max": 59.125, "over16": 83, "over33": 82, "meanVmMs": 15.803, "meanPresentMs": 0.051} |
| Tools/Artifacts/Frontend576/DebugFieldGeneratedUser669-20261021-065308/frame-journal.tsv | 54.930 | {"script": "SELBOMB.BIN", "updates": 25, "p50": 15.804, "p95": 52.591, "max": 54.93, "over16": 12, "over33": 10, "meanVmMs": 14.361, "meanPresentMs": 0.051} |
| Tools/Artifacts/Frontend576/DebugFieldGeneratedUser669-20261021-065308/frame-journal.tsv | 143.687 | {"script": "MVSEEK.BIN", "updates": 12, "p50": 44.712, "p95": 143.687, "max": 143.687, "over16": 12, "over33": 9, "meanVmMs": 44.526, "meanPresentMs": 0.0} |
| Tools/Artifacts/Frontend576/DebugFieldGeneratedUser669-20261021-065308/frame-journal.tsv | 117.899 | {"script": "DRAWMAP.BIN", "updates": 6, "p50": 46.493, "p95": 117.899, "max": 117.899, "over16": 6, "over33": 6, "meanVmMs": 50.704, "meanPresentMs": 0.0} |
| Tools/Artifacts/Frontend576/DebugFieldGeneratedUser669-20261021-065308/frame-journal.tsv | 49.561 | {"script": "DRAWMINIMAP.BIN", "updates": 27, "p50": 26.032, "p95": 42.078, "max": 49.561, "over16": 24, "over33": 4, "meanVmMs": 13.43, "meanPresentMs": 0.0} |
| Tools/Artifacts/Frontend576/CodexWorkshop673User-20261021-183451/launcher-slow-frames.json | 404.608 | Actual corrected user-launcher verification, adding hidden diagnostic isolation only; every over-target row linked. 677 rows>16.67ms, 54 rows>=33ms. Existing performance gate stays open. |

## FB-038: Workshop673 Field Mode victory to town development fixture (open)

**Where:** Every measured over-target row (frame ordinal, script, offset, interval/update/VM/presentation timing) is retained in the linked slow-frames673-final.json files. B has a retained partial trailing row; C closes the journal before ready marker and has no truncated row. Includes startup/loading and diagnostic PNG capture; mixed measurement is not native gameplay acceptance.

**Likely cause:** Existing Field Mode per-record/readback/GC costs (FB-037) and diagnostic captures/input handoff are candidate sources. B town131.192ms interval followed synchronous capture; town Update11.613ms. No blanket causal attribution.

**Likely solution:** Keep diagnostic captures outside gameplay acceptance timing; profile and remove existing Field Mode allocation/readback/VM stalls while preserving complete publication and native timing. Verify a representative active route below33ms before performance acceptance.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexWorkshop673PlayerB/slow-frames673-final.json | 355.917 | {"run": "Tools/Artifacts/Frontend576/CodexWorkshop673PlayerB", "rows": 9626, "truncatedRows": 1, "slowFrames": 682, "above33": 53, "maximumMs": 355.917, "townSlowFrames": [{"frame": 3776, "ms": 131.192, "script": "TOWN.BIN", "offset": "BAC", "intervalMs": 131.192, "updateMs": 11.613, "vmMs": 7.839, "presentMs": 0.044, "label": "native-short-sleep-pending"}]} |
| Tools/Artifacts/Frontend576/CodexWorkshop673PlayerC/slow-frames673-final.json | 472.690 | {"run": "Tools/Artifacts/Frontend576/CodexWorkshop673PlayerC", "rows": 3856, "truncatedRows": 0, "slowFrames": 705, "above33": 54, "maximumMs": 472.69, "townSlowFrames": []} |

## FB-039: Workshop Mode674 event exit and authored Home route (open)

**Where:** Every measured row over16.67ms is retained by frame/script/offset and interval/update/VM/presentation values in the linked slow-frames674.json artifacts, including failed runs. Mixed setup/loading and PNG capture do not establish gameplay performance.

**Likely cause:** Existing Field Mode allocation/readback/GC costs plus diagnostic capture and transition work; individual causes require attribution.

**Likely solution:** Profile representative active rendering after correctness; remove avoidable costs while preserving immediate complete publication and native timing. Verify all active frames below33ms.

Registered failures: `670db98f31e3748eb010655d`, `070a0211e5e58f91c07baa71`, `29cebfc090d860b02865bfa1`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexWorkshop674BaselineA/slow-frames674.json | 502.823 | {"rows": 46280, "truncatedRows": 1, "above33": 49, "slowFrames": 715} |
| Tools/Artifacts/Frontend576/CodexWorkshop674BaselineB/slow-frames674.json | 1666.548 | {"rows": 4825, "truncatedRows": 1, "above33": 52, "slowFrames": 681} |
| Tools/Artifacts/Frontend576/CodexWorkshop674PlayerB/slow-frames674.json | 1632.240 | {"rows": 38564, "truncatedRows": 1, "above33": 52, "slowFrames": 690} |
| Tools/Artifacts/Frontend576/CodexWorkshop674PlayerC/slow-frames674.json | 1628.289 | {"rows": 5207, "truncatedRows": 1, "above33": 52, "slowFrames": 681} |
| Tools/Artifacts/Frontend576/CodexWorkshop674PlayerE/slow-frames674.json | 0.000 | {"rows": 0, "truncatedRows": 0, "above33": 0, "slowFrames": 0} |
| Tools/Artifacts/Frontend576/CodexWorkshop674PlayerE2/slow-frames674.json | 1820.317 | {"rows": 5174, "truncatedRows": 0, "above33": 54, "slowFrames": 719} |
| Tools/Artifacts/Frontend576/CodexWorkshop674User-20261021-191709/slow-frames674.json | 435.800 | {"rows": 4020, "truncatedRows": 0, "above33": 52, "slowFrames": 676} |

## FB-040: Workshop Mode675 named reconstruction recipe (open)

**Where:** Every measured row over16.67ms is retained by frame/script/offset and interval/update/VM/presentation values in the linked slow-frames675.json artifacts, including failed runs. Mixed setup/loading and PNG capture do not establish gameplay performance.

**Likely cause:** Existing Field Mode allocation/readback/GC costs plus diagnostic capture and transition work; individual causes require attribution.

**Likely solution:** Profile representative active rendering after correctness; remove avoidable costs while preserving immediate complete publication and native timing. Verify all active frames below33ms.

Registered failures: `670db98f31e3748eb010655d`, `5e5b9837e59753f45b4a6b15`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexWorkshop675WriteC/slow-frames675.json | 1685.155 | {"rows": 5155, "truncatedRows": 0, "above33": 55, "slowFrames": 711} |
| Tools/Artifacts/Frontend576/CodexWorkshop675ReadC/slow-frames675.json | 2166.111 | {"rows": 5608, "truncatedRows": 0, "above33": 98, "slowFrames": 776} |
| Tools/Artifacts/Frontend576/CodexWorkshop675RefuseC/slow-frames675.json | 1638.975 | {"rows": 5333, "truncatedRows": 0, "above33": 52, "slowFrames": 699} |
| Tools/Artifacts/Frontend576/CodexWorkshop675User-20261021-231417/slow-frames675.json | 1566.172 | {"rows": 5566, "truncatedRows": 0, "above33": 53, "slowFrames": 695} |

## FB-041: Workshop Mode676 Sale/Synthesis entry and cancel (open)

**Where:** Every measured row over16.67ms is retained by frame/script/offset and interval/update/VM/presentation values in the linked slow-frames676.json artifacts, including failed runs. Mixed setup/loading and PNG capture do not establish gameplay performance.

**Likely cause:** Existing Field Mode allocation/readback/GC costs plus diagnostic capture and transition work; individual causes require attribution.

**Likely solution:** Profile representative active rendering after correctness; remove avoidable costs while preserving immediate complete publication and native timing. Verify all active frames below33ms.

Registered failures: `670db98f31e3748eb010655d`, `43a5c269bf9ac1096c267daa`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexWorkshop676PlayerA/slow-frames676.json | 1666.794 | {"rows": 16576, "truncatedRows": 0, "above33": 54, "slowFrames": 746} |
| Tools/Artifacts/Frontend576/CodexWorkshop676PlayerC/slow-frames676.json | 1551.996 | {"rows": 35616, "truncatedRows": 0, "above33": 62, "slowFrames": 713} |
| Tools/Artifacts/Frontend576/CodexWorkshop676PlayerD/slow-frames676.json | 1608.252 | {"rows": 13489, "truncatedRows": 1, "above33": 60, "slowFrames": 769} |
| Tools/Artifacts/Frontend576/CodexWorkshop676PlayerE/slow-frames676.json | 1612.722 | {"rows": 13695, "truncatedRows": 0, "above33": 65, "slowFrames": 753} |
| Tools/Artifacts/Frontend576/CodexWorkshop676PlayerF/slow-frames676.json | 1664.295 | {"rows": 13701, "truncatedRows": 0, "above33": 62, "slowFrames": 734} |
| Tools/Artifacts/Frontend576/CodexWorkshop676StateReadF/slow-frames676.json | 1624.436 | {"rows": 5305, "truncatedRows": 0, "above33": 56, "slowFrames": 706} |
| Tools/Artifacts/Frontend576/CodexWorkshop676TownUser-20261022-000622/slow-frames676.json | 454.063 | {"rows": 3961, "truncatedRows": 0, "above33": 54, "slowFrames": 688} |
| Tools/Artifacts/Frontend576/CodexWorkshop676User-20261022-000833/slow-frames676.json | 1573.768 | {"rows": 5334, "truncatedRows": 0, "above33": 53, "slowFrames": 692} |

## FB-042: Workshop Mode677 synthesis notification and follow-up (open)

**Where:** Every measured row over16.67ms is retained by frame/script/offset and interval/update/VM/presentation values in the linked slow-frames677.json artifacts, including failed runs. Mixed setup/loading and PNG capture do not establish gameplay performance.

**Likely cause:** Existing Field Mode allocation/readback/GC costs plus diagnostic capture and transition work; individual causes require attribution.

**Likely solution:** Profile representative active rendering after correctness; remove avoidable costs while preserving immediate complete publication and native timing. Verify all active frames below33ms.

Registered failures: `267d57bc39988908754a3dc7`, `5039d55d37fcb0c53aca1dc0`, `670db98f31e3748eb010655d`, `7ac31ad9940e03d88888e958`, `def6ad4d0bc24489152c8dff`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexWorkshop677PlayerA/slow-frames677.json | 2054.666 | {"rows": 5816, "truncatedRows": 0, "above33": 60, "slowFrames": 690} |
| Tools/Artifacts/Frontend576/CodexWorkshop677PlayerB/slow-frames677.json | 1670.849 | {"rows": 5454, "truncatedRows": 0, "above33": 57, "slowFrames": 697} |
| Tools/Artifacts/Frontend576/CodexWorkshop677PlayerC/slow-frames677.json | 1783.470 | {"rows": 13629, "truncatedRows": 0, "above33": 60, "slowFrames": 730} |
| Tools/Artifacts/Frontend576/CodexWorkshop677PlayerD/slow-frames677.json | 1627.156 | {"rows": 13855, "truncatedRows": 0, "above33": 56, "slowFrames": 727} |
| Tools/Artifacts/Frontend576/CodexWorkshop677StateReadD/slow-frames677.json | 1627.955 | {"rows": 5305, "truncatedRows": 0, "above33": 53, "slowFrames": 691} |

## FB-043: Workshop Mode678 native Skip input and follow-up (open)

**Where:** Every measured row over16.67ms is retained by frame/script/offset and interval/update/VM/presentation values in the linked slow-frames678.json artifacts, including failed runs. Mixed setup/loading and PNG capture do not establish gameplay performance.

**Likely cause:** Existing Field Mode allocation/readback/GC costs plus diagnostic capture and transition work; individual causes require attribution.

**Likely solution:** Profile representative active rendering after correctness; remove avoidable costs while preserving immediate complete publication and native timing. Verify all active frames below33ms.

Registered failures: `9ce8566b0760350b6519c81c`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexWorkshop678PlayerA/slow-frames678.json | 1730.546 | {"rows": 13778, "truncatedRows": 0, "above33": 64, "slowFrames": 773} |
| Tools/Artifacts/Frontend576/CodexWorkshop678StateReadA/slow-frames678.json | 1621.123 | {"rows": 5277, "truncatedRows": 0, "above33": 55, "slowFrames": 711} |

## FB-044: Visual Novel Mode679 controls and Workshop follow-up (open)

**Where:** Every measured row over16.67ms is retained by frame/script/offset with interval/update/VM/presentation values in slow-frames679.json, including failed runs. Setup/loading and PNG capture are separate from gameplay acceptance.

**Likely cause:** Existing canonical rendering/allocation/readback/GC and diagnostic capture/transition costs; per-frame attribution remains open.

**Likely solution:** After correctness, attribute representative active costs and remove avoidable work while preserving immediate publication and native timing. Verify all active frames below33ms.

Registered failures: `e1d97385fbf0bfc25ed7ec26`, `426b2e81b167e353b821f613`, `a352eebdfcedb04c4a18f34b`, `830c139c5bbacbef69def655`, `28d38f80d9afe7a79352ffb2`, `2bc860638dd67be26ebac82c`, `1101f73a70e3fcfd1ee1716e`, `e8d371370925ffc813368c6d`, `20ac370748e3c54858565059`, `dde4835141cc188849e78205`, `fea664834c56adf89e40de32`, `0068d43194aaf911e60dbf99`, `2d7966e4c7fcf03611278b65`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexVisualNovel679PlayerA/slow-frames679.json | 1868.803 | {"rows": 23617, "truncatedRows": 0, "above33": 62, "slowFrames": 708} |
| Tools/Artifacts/Frontend576/CodexVisualNovel679PlayerB/slow-frames679.json | 2153.752 | {"rows": 23456, "truncatedRows": 0, "above33": 56, "slowFrames": 770} |
| Tools/Artifacts/Frontend576/CodexVisualNovel679PlayerC/slow-frames679.json | 2015.885 | {"rows": 23678, "truncatedRows": 0, "above33": 61, "slowFrames": 722} |
| Tools/Artifacts/Frontend576/CodexVisualNovel679PlayerD/slow-frames679.json | 1786.311 | {"rows": 23743, "truncatedRows": 1, "above33": 59, "slowFrames": 721} |
| Tools/Artifacts/Frontend576/CodexVisualNovel679PlayerE/slow-frames679.json | 1750.504 | {"rows": 23706, "truncatedRows": 0, "above33": 56, "slowFrames": 725} |
| Tools/Artifacts/Frontend576/CodexVisualNovel679PlayerF/slow-frames679.json | 1735.734 | {"rows": 6061, "truncatedRows": 1, "above33": 59, "slowFrames": 701} |
| Tools/Artifacts/Frontend576/CodexVisualNovel679PlayerG/slow-frames679.json | 1751.347 | {"rows": 5939, "truncatedRows": 1, "above33": 55, "slowFrames": 695} |
| Tools/Artifacts/Frontend576/CodexVisualNovel679PlayerH/slow-frames679.json | 1689.781 | {"rows": 6284, "truncatedRows": 1, "above33": 54, "slowFrames": 692} |
| Tools/Artifacts/Frontend576/CodexVisualNovel679PlayerI/slow-frames679.json | 1637.294 | {"rows": 6055, "truncatedRows": 1, "above33": 55, "slowFrames": 688} |
| Tools/Artifacts/Frontend576/CodexVisualNovel679PlayerJ/slow-frames679.json | 1605.384 | {"rows": 6196, "truncatedRows": 1, "above33": 50, "slowFrames": 696} |
| Tools/Artifacts/Frontend576/CodexVisualNovel679PlayerK/slow-frames679.json | 1742.905 | {"rows": 23612, "truncatedRows": 0, "above33": 67, "slowFrames": 772} |
| Tools/Artifacts/Frontend576/CodexVisualNovel679PlayerL/slow-frames679.json | 1803.393 | {"rows": 13956, "truncatedRows": 0, "above33": 59, "slowFrames": 708} |
| Tools/Artifacts/Frontend576/CodexVisualNovel679StateReadL/slow-frames679.json | 1811.384 | {"rows": 5250, "truncatedRows": 0, "above33": 53, "slowFrames": 693} |

## FB-045: Visual Novel Mode680 controls and Workshop follow-up (open)

**Where:** Every measured row over16.67ms is retained by frame/script/offset with interval/update/VM/presentation values in slow-frames680.json, including failed runs. Setup/loading and PNG capture are separate from gameplay acceptance.

**Likely cause:** Existing canonical rendering/allocation/readback/GC and diagnostic capture/transition costs; per-frame attribution remains open.

**Likely solution:** After correctness, attribute representative active costs and remove avoidable work while preserving immediate publication and native timing. Verify all active frames below33ms.

Registered failures: `e30d41223f32e383a590383f`, `663b715d05610c0c5fea8022`, `2bb2c42ff9031bd13ee2d860`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexVisualNovel680PlayerA/slow-frames680.json | 1860.783 | {"rows": 5816, "truncatedRows": 0, "above33": 67, "slowFrames": 717} |
| Tools/Artifacts/Frontend576/CodexVisualNovel680PlayerB/slow-frames680.json | 2329.141 | {"rows": 14224, "truncatedRows": 0, "above33": 62, "slowFrames": 703} |
| Tools/Artifacts/Frontend576/CodexVisualNovel680StateReadB/slow-frames680.json | 1734.231 | {"rows": 5425, "truncatedRows": 0, "above33": 50, "slowFrames": 675} |

## FB-046: Map Mode681 authored entry/return (open)

**Where:** Every measured row over16.67ms is retained by frame/script/offset with interval/update/VM/presentation values in slow-frames681.json, including failed runs. Setup/loading and PNG capture are separate from gameplay acceptance.

**Likely cause:** Existing canonical rendering/allocation/readback/GC and diagnostic capture/transition costs; per-frame attribution remains open.

**Likely solution:** After correctness, attribute representative active costs and remove avoidable work while preserving immediate publication and native timing. Verify all active frames below33ms.

Registered failures: `053580d085d880876de4e6fe`, `e02fda6f058b906030e9610f`, `90edc9cf7f9872863b8d1f4a`, `60b723c5076b754606a14fdb`, `f748e93bc504b245758cb8f9`, `b2907e8b79791fefe0f95804`, `af3b68218e6bb5d62c4956da`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexMap681PlayerA2/slow-frames681.json | 858.617 | {"rows": 5003, "truncatedRows": 1, "above33": 56, "slowFrames": 713} |
| Tools/Artifacts/Frontend576/CodexMap681PlayerB/slow-frames681.json | 706.820 | {"rows": 4934, "truncatedRows": 0, "above33": 54, "slowFrames": 688} |
| Tools/Artifacts/Frontend576/CodexMap681EntryC/slow-frames681.json | 118.555 | {"rows": 1742, "truncatedRows": 0, "above33": 2, "slowFrames": 9} |
| Tools/Artifacts/Frontend576/CodexMap681EntryD/slow-frames681.json | 86.212 | {"rows": 1648, "truncatedRows": 0, "above33": 2, "slowFrames": 5} |
| Tools/Artifacts/Frontend576/CodexMap681ReturnD/slow-frames681.json | 81.580 | {"rows": 31560, "truncatedRows": 0, "above33": 3, "slowFrames": 21} |
| Tools/Artifacts/Frontend576/CodexMap681EntryE/slow-frames681.json | 90.025 | {"rows": 1679, "truncatedRows": 0, "above33": 2, "slowFrames": 10} |
| Tools/Artifacts/Frontend576/CodexMap681ReturnE/slow-frames681.json | 84.334 | {"rows": 1642, "truncatedRows": 0, "above33": 2, "slowFrames": 8} |

## FB-047: Map Mode Church event and Shop menu682 (open)

**Where:** Every measured row above16.67ms is retained with frame/script/offset, interval/update/VM/presentation values. User journals end at local handoff; post-handoff failure frames are unavailable.

**Likely cause:** Mixed setup/loading, existing canonical rendering/allocation/readback/GC and safe-menu diagnostic capture; active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness; remove avoidable work preserving immediate publication and authored timing. Hard33ms gate remains open.

Registered failures: `7ab537d9c0b3ea887e4b122e`, `bfcdc5eb7beef3be6b8566b1`, `90514eebb8e75a54bd2d31f1`, `cdcc5b8509597ae276b19920`, `4f8bf8756d56b33a308e5368`, `f52795327b76b717a9a0dcf9`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/ShopMode682/CodexShop682PlayerA-slow-frames.json | 553.741 | {"rows": 8164, "truncatedRows": 0, "above33": 6, "slowFrames": 21} |
| Tools/Artifacts/ShopMode682/CodexMap681User-20261022-204456-slow-frames.json | 246.279 | {"rows": 767, "truncatedRows": 0, "above33": 2, "slowFrames": 5} |
| Tools/Artifacts/ShopMode682/CodexMap681User-20261022-204748-slow-frames.json | 185.435 | {"rows": 741, "truncatedRows": 0, "above33": 3, "slowFrames": 5} |
| Tools/Artifacts/ShopMode682/CodexShop682PlayerB-slow-frames.json | 524.527 | {"rows": 2321, "truncatedRows": 0, "above33": 5, "slowFrames": 15} |
| Tools/Artifacts/ShopMode682/CodexShop682PlayerC-slow-frames.json | 0.000 | {"rows": 0, "truncatedRows": 0, "above33": 0, "slowFrames": 0} |
| Tools/Artifacts/ShopMode682/CodexShop682PlayerD-slow-frames.json | 461.277 | {"rows": 1826, "truncatedRows": 0, "above33": 8, "slowFrames": 14} |
| Tools/Artifacts/ShopMode682/CodexShop682EntryD-slow-frames.json | 87.598 | {"rows": 1523, "truncatedRows": 0, "above33": 1, "slowFrames": 7} |

## FB-048: Repeat Church and Arena683 (open)

**Where:** All complete measured rows above16.67ms retained by frame/script/offset with interval/update/VM/presentation. User journals stop at local handoff; subsequent failure frames unavailable.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `4055250d9e914f90ee55217d`, `d7acc742a91e3597e77901de`, `6a32ce282bee9745788be231`, `291ae9a3c91de6806ed3a9a3`, `c94528682295fbbeaa5dd01d`, `ca7902947ce74e6483be1f99`, `014068ada98f0bbde9ef0ea7`, `f4ca9c924054e3cac7f620ea`, `eb220895dd9f5658bd8b98a5`, `3ce41d0f646d64f6d299d140`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/TownMenus683/CodexTown683ArenaA-slow-frames.json | 543.515 | {"rows": 8914, "truncatedRows": 1, "above33": 5, "slowFrames": 23} |
| Tools/Artifacts/TownMenus683/CodexTown683RepeatA-slow-frames.json | 470.321 | {"rows": 2277, "truncatedRows": 0, "above33": 6, "slowFrames": 22} |
| Tools/Artifacts/TownMenus683/CodexMap682User-20261022-211917-slow-frames.json | 239.166 | {"rows": 767, "truncatedRows": 0, "above33": 3, "slowFrames": 5} |
| Tools/Artifacts/TownMenus683/CodexMap682User-20261022-212238-slow-frames.json | 191.862 | {"rows": 762, "truncatedRows": 0, "above33": 2, "slowFrames": 9} |
| Tools/Artifacts/TownMenus683/CodexTown683RepeatB-slow-frames.json | 478.815 | {"rows": 2674, "truncatedRows": 0, "above33": 10, "slowFrames": 26} |
| Tools/Artifacts/TownMenus683/CodexTown683ArenaB-slow-frames.json | 557.138 | {"rows": 2867, "truncatedRows": 1, "above33": 5, "slowFrames": 15} |
| Tools/Artifacts/TownMenus683/CodexTown683ArenaC-slow-frames.json | 540.214 | {"rows": 2671, "truncatedRows": 1, "above33": 4, "slowFrames": 13} |
| Tools/Artifacts/TownMenus683/CodexTown683ArenaD-slow-frames.json | 553.997 | {"rows": 2742, "truncatedRows": 0, "above33": 7, "slowFrames": 21} |
| Tools/Artifacts/TownMenus683/CodexTown683RepeatD-slow-frames.json | 529.024 | {"rows": 2583, "truncatedRows": 0, "above33": 8, "slowFrames": 17} |
| Tools/Artifacts/TownMenus683/CodexTown683EntryD-slow-frames.json | 89.717 | {"rows": 1580, "truncatedRows": 0, "above33": 1, "slowFrames": 9} |

## FB-049: Arena684 roster and transition investigation (open)

**Where:** All complete measured rows above16.67ms retained by frame/script/offset with interval/update/VM/presentation. User journals stop at local handoff; subsequent failure frames unavailable.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `323a35bffd4edd95e06976a3`, `a2df2905adf8f30619dd096b`, `ffdabb824338722f21b9e9c1`, `da491c3d82500ffe501c9d81`, `e4b486f62c1be97617472632`, `c11ba6d5823536dc702a887c`, `a4e1446bc48c28cf385b6343`, `b75b49bf1442ef362e7a2ca4`, `a5a1ab6ace477ebd688ecaa0`, `e5b07fcdc10819e9a5b63fd2`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Arena684/CodexArena684PlayerA-slow-frames.json | 615.124 | {"rows": 2831, "truncatedRows": 0, "above33": 7, "slowFrames": 16} |
| Tools/Artifacts/Arena684/CodexArena684PlayerC-slow-frames.json | 0.000 | {"rows": 0, "truncatedRows": 0, "above33": 0, "slowFrames": 0} |
| Tools/Artifacts/Arena684/CodexArena684PlayerC2-slow-frames.json | 556.979 | {"rows": 6532, "truncatedRows": 0, "above33": 6, "slowFrames": 19} |
| Tools/Artifacts/Arena684/CodexArena684PlayerD-slow-frames.json | 534.293 | {"rows": 6534, "truncatedRows": 1, "above33": 7, "slowFrames": 17} |
| Tools/Artifacts/Arena684/CodexMap683User-20261022-222511-slow-frames.json | 635.845 | {"rows": 621, "truncatedRows": 0, "above33": 5, "slowFrames": 9} |
| Tools/Artifacts/Arena684/CodexArena684PlayerE-slow-frames.json | 531.644 | {"rows": 16786, "truncatedRows": 1, "above33": 10, "slowFrames": 31} |
| Tools/Artifacts/Arena684/CodexArena684PlayerF-slow-frames.json | 543.135 | {"rows": 2998, "truncatedRows": 0, "above33": 11, "slowFrames": 24} |
| Tools/Artifacts/Arena684/CodexArena684PlayerG-slow-frames.json | 561.961 | {"rows": 2515, "truncatedRows": 0, "above33": 11, "slowFrames": 17} |
| Tools/Artifacts/Arena684/CodexArena684PlayerH-slow-frames.json | 498.645 | {"rows": 31429, "truncatedRows": 0, "above33": 11, "slowFrames": 46} |
| Tools/Artifacts/Arena684/CodexArena684PlayerI-slow-frames.json | 544.499 | {"rows": 31300, "truncatedRows": 0, "above33": 13, "slowFrames": 57} |
| Tools/Artifacts/Arena684/CodexArena684PlayerJ-slow-frames.json | 526.160 | {"rows": 5580, "truncatedRows": 1, "above33": 14, "slowFrames": 30} |

## FB-050: Arena685 Mission/StageClear stale transition investigation (open)

**Where:** All complete measured rows above16.67ms retained by frame/script/offset with interval/update/VM/presentation. User journals stop at local handoff; subsequent failure frames unavailable.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `c446733829d45b2868fde3cb`, `802ea6813041cbb93fb19e74`, `f3d2105413cc0d4a77b132c7`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Arena685/CodexArena685PlayerA-slow-frames.json | 561.654 | {"rows": 4991, "truncatedRows": 1, "above33": 15, "slowFrames": 32} |
| Tools/Artifacts/Arena685/CodexArena684User-20261023-110127-slow-frames.json | 509.725 | {"rows": 13370, "truncatedRows": 0, "above33": 41, "slowFrames": 6124} |
| Tools/Artifacts/Arena685/CodexArena684User-20261023-110657-slow-frames.json | 475.194 | {"rows": 8743, "truncatedRows": 0, "above33": 68, "slowFrames": 3440} |

## FB-051: Arena686 Mission/StageClear stale transition investigation (open)

**Where:** All complete measured rows above16.67ms retained by frame/script/offset with interval/update/VM/presentation. User journals stop at local handoff; subsequent failure frames unavailable.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `bc794e5ccff61b610901d0e0`, `d472834ec3aebfbc639f9678`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Arena686/CodexArena686PlayerB-slow-frames.json | 564.950 | {"rows": 4775, "truncatedRows": 1, "above33": 13, "slowFrames": 37} |
| Tools/Artifacts/Arena686/CodexArena686PlayerC-slow-frames.json | 571.239 | {"rows": 5424, "truncatedRows": 1, "above33": 13, "slowFrames": 27} |

## FB-052: Arena687 Recording-time obsolete-build runs and launcher correction (open)

**Where:** Every complete measured row above16.67ms of the two recording-time684J user runs, including post-handoff rows. No new renderer gameplay run in687; corrected686C user test remains pending.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `ab7e3c52d4facdf3d4675f5a`, `f00eb6beb020521d51a593e8`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Arena687/CodexArena684User-20261023-130152-slow-frames.json | 552.768 | {"rows": 36064, "truncatedRows": 0, "above33": 74, "slowFrames": 18425} |
| Tools/Artifacts/Arena687/CodexArena684User-20261023-131336-slow-frames.json | 540.652 | {"rows": 33255, "truncatedRows": 0, "above33": 120, "slowFrames": 16534} |

## FB-053: MajorModes688 Canonical Title / Extra Stories and confirmed686C user run (open)

**Where:** Every complete measured row above16.67ms of Title688 attempts and confirmed686C user run, including post-handoff rows. Mixed setup/diagnostic/active costs; native acceptance remains open.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `1f08eca00ab4f8db02cbf339`, `874ce542f55a1fbb5139491d`, `1cd109691deab91a0a827916`, `ad99fefe15182601c8db8c19`, `d1dba150a3544d7b007e3d12`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/MajorModes688/CodexTitle688PlayerA-slow-frames.json | 240.034 | {"rows": 33548, "truncatedRows": 0, "above33": 3, "slowFrames": 33} |
| Tools/Artifacts/MajorModes688/CodexTitle688PlayerB-slow-frames.json | 204.467 | {"rows": 4263, "truncatedRows": 1, "above33": 3, "slowFrames": 14} |
| Tools/Artifacts/MajorModes688/CodexTitle688PlayerC-slow-frames.json | 185.207 | {"rows": 4931, "truncatedRows": 1, "above33": 3, "slowFrames": 7} |
| Tools/Artifacts/MajorModes688/CodexTitle688PlayerTitleC-slow-frames.json | 99.636 | {"rows": 4430, "truncatedRows": 1, "above33": 2, "slowFrames": 9} |
| Tools/Artifacts/MajorModes688/CodexArena686User-20261023-133354-slow-frames.json | 525.463 | {"rows": 6557, "truncatedRows": 0, "above33": 41, "slowFrames": 2272} |

## FB-054: Room689 Canonical Room / Music and confirmed688C user run (open)

**Where:** Every complete measured row above16.67ms of Room689 attempts and confirmed688C user run, including post-handoff rows. Mixed setup/diagnostic/active costs; native acceptance remains open.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `ada43f8c94ff0b0fcc57910c`, `58777966f53f46238a57dc05`, `8a265771edf1aeb976bc7cdd`, `be4cbe1ed186df97cb162cea`, `3ab0d5ada899e86b5f8c4484`, `6e4fe2f2e99e91bf1803234b`, `ffc706a506e2d238559e792e`, `450100cbdeb005141b1f03ad`, `e4f9fd29bd4c2545be49370d`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Room689/CodexRoom689PlayerB-frame-journal-slow-frames.json | 107.520 | {"rows": 1187983, "truncatedRows": 1, "above33": 7, "slowFrames": 16} |
| Tools/Artifacts/Room689/CodexRoom689PlayerC-frame-journal-slow-frames.json | 102.727 | {"rows": 1321060, "truncatedRows": 0, "above33": 6, "slowFrames": 15} |
| Tools/Artifacts/Room689/CodexRoom689PlayerD-frame-journal-slow-frames.json | 1201.417 | {"rows": 3531843, "truncatedRows": 1, "above33": 15, "slowFrames": 28} |
| Tools/Artifacts/Room689/CodexRoom689PlayerE-frame-journal-slow-frames.json | 110.777 | {"rows": 1297, "truncatedRows": 0, "above33": 5, "slowFrames": 15} |
| Tools/Artifacts/Room689/CodexRoom689PlayerExtraF-frame-journal-slow-frames.json | 187.661 | {"rows": 4043, "truncatedRows": 1, "above33": 3, "slowFrames": 10} |
| Tools/Artifacts/Room689/CodexRoom689PlayerF-frame-journal-reset1-slow-frames.json | 70.180 | {"rows": 2681, "truncatedRows": 0, "above33": 2, "slowFrames": 3} |
| Tools/Artifacts/Room689/CodexRoom689PlayerF-frame-journal-slow-frames.json | 135.881 | {"rows": 1434, "truncatedRows": 0, "above33": 5, "slowFrames": 14} |
| Tools/Artifacts/Room689/CodexRoom689PlayerTitleF-frame-journal-slow-frames.json | 100.315 | {"rows": 5139, "truncatedRows": 0, "above33": 2, "slowFrames": 7} |
| Tools/Artifacts/Room689/CodexTitle688User-20261023-153439-frame-journal-slow-frames.json | 450.115 | {"rows": 14417, "truncatedRows": 0, "above33": 77, "slowFrames": 7061} |

## FB-055: Room690 Canonical direct glyph selection index / Room loading (open)

**Where:** Every complete measured row above16.67ms of Room690 attempts, including post-handoff rows. Mixed setup/diagnostic/active costs; native acceptance remains open.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `7e7d6b7cea9cae897b49b0db`, `9f938f599670d06d4d7581b5`, `5219b2fe4fe397ee0998dc1c`, `e8a997f3ce7bd1fc710aa175`, `fef8253a2115687833bb4559`, `0cc78eba1f8b34e106b6a0c5`, `ea6a479d68aeb745283ef785`, `3aa473e4484a6d2ac1fd46fe`, `93166871f3fe039423a4244c`, `6748bdbfaaca2dc360f5a7c2`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Room690/CodexRoom690PlayerMusicA-frame-journal-reset1-slow-frames.json | 187.760 | {"rows": 2599, "truncatedRows": 1, "above33": 3, "slowFrames": 4} |
| Tools/Artifacts/Room690/CodexRoom690PlayerMusicA-frame-journal-slow-frames.json | 145.039 | {"rows": 1563, "truncatedRows": 0, "above33": 4, "slowFrames": 13} |
| Tools/Artifacts/Room690/CodexRoom690PlayerMusicB-frame-journal-reset1-slow-frames.json | 155.703 | {"rows": 2193, "truncatedRows": 1, "above33": 3, "slowFrames": 4} |
| Tools/Artifacts/Room690/CodexRoom690PlayerMusicB-frame-journal-slow-frames.json | 127.324 | {"rows": 1634, "truncatedRows": 0, "above33": 5, "slowFrames": 12} |
| Tools/Artifacts/Room690/CodexRoom690PlayerOracleA-frame-journal-reset1-slow-frames.json | 58.036 | {"rows": 3306, "truncatedRows": 1, "above33": 3, "slowFrames": 6} |
| Tools/Artifacts/Room690/CodexRoom690PlayerOracleA-frame-journal-slow-frames.json | 140.901 | {"rows": 1626, "truncatedRows": 0, "above33": 5, "slowFrames": 13} |
| Tools/Artifacts/Room690/CodexRoom690PlayerOracleB-frame-journal-reset1-slow-frames.json | 56.999 | {"rows": 3227, "truncatedRows": 0, "above33": 1, "slowFrames": 2} |
| Tools/Artifacts/Room690/CodexRoom690PlayerOracleB-frame-journal-slow-frames.json | 130.500 | {"rows": 1647, "truncatedRows": 0, "above33": 3, "slowFrames": 9} |
| Tools/Artifacts/Room690/CodexRoom690PlayerExtraB-frame-journal-slow-frames.json | 205.016 | {"rows": 4207, "truncatedRows": 0, "above33": 3, "slowFrames": 13} |
| Tools/Artifacts/Room690/CodexRoom690PlayerTitleB-frame-journal-slow-frames.json | 101.282 | {"rows": 3701, "truncatedRows": 0, "above33": 2, "slowFrames": 8} |

## FB-056: Room691 Canonical guarded Appendix entry/cancel / Room regression (open)

**Where:** Every complete measured row above16.67ms of Room691 attempts, including post-handoff rows. Mixed setup/diagnostic/active costs; native acceptance remains open.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `5eb81116c5d5a8a45872948c`, `7e54b58b0621fbd27cd4cab2`, `694faff5f5dd32c199efb925`, `771cdd9f2af6cdd66797310c`, `2e8a252797cbb01099ea9c58`, `97a622c5bc309717bc9aca64`, `df5110a03af2f08c2d308ba3`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Room691/CodexRoom691PlayerAppendixA-frame-journal-slow-frames.json | 109.564 | {"rows": 1357, "truncatedRows": 1, "above33": 1, "slowFrames": 4} |
| Tools/Artifacts/Room691/CodexRoom691PlayerAppendixB-frame-journal-slow-frames.json | 92.861 | {"rows": 261707, "truncatedRows": 0, "above33": 4, "slowFrames": 41} |
| Tools/Artifacts/Room691/CodexRoom691PlayerAppendixC-frame-journal-slow-frames.json | 96.858 | {"rows": 11929, "truncatedRows": 0, "above33": 3, "slowFrames": 9} |
| Tools/Artifacts/Room691/CodexRoom691PlayerAppendixD-frame-journal-slow-frames.json | 100.843 | {"rows": 3426, "truncatedRows": 0, "above33": 2, "slowFrames": 12} |
| Tools/Artifacts/Room691/CodexRoom691PlayerMusicD-frame-journal-reset1-slow-frames.json | 219.346 | {"rows": 2193, "truncatedRows": 0, "above33": 2, "slowFrames": 4} |
| Tools/Artifacts/Room691/CodexRoom691PlayerMusicD-frame-journal-slow-frames.json | 126.668 | {"rows": 1544, "truncatedRows": 0, "above33": 3, "slowFrames": 7} |
| Tools/Artifacts/Room691/CodexRoom691PlayerTitleD-frame-journal-slow-frames.json | 92.471 | {"rows": 4484, "truncatedRows": 0, "above33": 2, "slowFrames": 8} |

## FB-057: Room692 Canonical guarded Appendix opaque outcomes/repeat/cancel / Room regression (open)

**Where:** Every complete measured row above16.67ms of Room692 attempts, including post-handoff rows. Mixed setup/diagnostic/active costs; native acceptance remains open.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `4637a1a936ffdb8406774490`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Room692/CodexRoom692PlayerTourA-frame-journal-slow-frames.json | 109.768 | {"rows": 5561, "truncatedRows": 1, "above33": 2, "slowFrames": 9} |

## FB-058: Room693 Canonical guarded Appendix Gallery metadata-backed quarantine/entry/cancel/regressions / Room regression (open)

**Where:** Every complete measured row above16.67ms of Room693 attempts, including post-handoff rows. Mixed setup/diagnostic/active costs; native acceptance remains open.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `e07edc2db7050751abece493`, `ea3c2763e65eb78670fd7453`, `53619578773e8f5c9a182c80`, `d0e9b202c1b12e0c6548cf62`, `bd1eb87fd0b4c2a6638c9d43`, `315744b2ad24029e85481977`, `f84bf9d48e9742abb6bccc76`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Room693/CodexRoom693PlayerGalleryA-frame-journal-slow-frames.json | 0.000 | {"rows": 0, "truncatedRows": 0, "above33": 0, "slowFrames": 0} |
| Tools/Artifacts/Room693/CodexRoom693PlayerGalleryB-frame-journal-slow-frames.json | 0.000 | {"rows": 0, "truncatedRows": 0, "above33": 0, "slowFrames": 0} |
| Tools/Artifacts/Room693/CodexRoom693PlayerGalleryC-frame-journal-slow-frames.json | 96.755 | {"rows": 1465, "truncatedRows": 0, "above33": 2, "slowFrames": 8} |
| Tools/Artifacts/Room693/CodexRoom693PlayerAppendixD-frame-journal-slow-frames.json | 132.611 | {"rows": 5197, "truncatedRows": 1, "above33": 3, "slowFrames": 13} |
| Tools/Artifacts/Room693/CodexRoom693PlayerExtraD-frame-journal-slow-frames.json | 237.620 | {"rows": 4289, "truncatedRows": 1, "above33": 3, "slowFrames": 10} |
| Tools/Artifacts/Room693/CodexRoom693PlayerGalleryD-frame-journal-slow-frames.json | 300.216 | {"rows": 5482, "truncatedRows": 0, "above33": 5, "slowFrames": 8} |
| Tools/Artifacts/Room693/CodexRoom693PlayerMusicD-frame-journal-reset1-slow-frames.json | 127.672 | {"rows": 2883, "truncatedRows": 0, "above33": 2, "slowFrames": 2} |
| Tools/Artifacts/Room693/CodexRoom693PlayerMusicD-frame-journal-slow-frames.json | 179.483 | {"rows": 1601, "truncatedRows": 0, "above33": 3, "slowFrames": 9} |
| Tools/Artifacts/Room693/CodexRoom693PlayerTitleD-frame-journal-slow-frames.json | 128.700 | {"rows": 3667, "truncatedRows": 1, "above33": 2, "slowFrames": 8} |

## FB-059: Room694 Canonical guarded Appendix Gallery metadata-backed quarantine/entry/cancel/regressions / Room regression (open)

**Where:** Every complete measured row above16.67ms of Room694 attempts, including post-handoff rows. Mixed setup/diagnostic/active costs; native acceptance remains open.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `c2ed71163ac0e469ce0e3b98`, `ac45964ffd96e526a1c30437`, `445976d33170ac3beb968918`, `4b5dabdc7a550472ae664808`, `22be179436dc896eb1825686`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Room694/CodexRoom694PlayerTitleE-frame-journal-slow-frames.json | 131.447 | {"rows": 3591, "truncatedRows": 1, "above33": 2, "slowFrames": 10} |
| Tools/Artifacts/Room694/CodexRoom694PlayerViewerB-frame-journal-slow-frames.json | 315.927 | {"rows": 11618, "truncatedRows": 1, "above33": 4, "slowFrames": 7} |
| Tools/Artifacts/Room694/CodexRoom694PlayerViewerC-frame-journal-slow-frames.json | 314.129 | {"rows": 11618, "truncatedRows": 0, "above33": 5, "slowFrames": 15} |
| Tools/Artifacts/Room694/CodexRoom694PlayerViewerD-frame-journal-slow-frames.json | 291.323 | {"rows": 11380, "truncatedRows": 1, "above33": 3, "slowFrames": 6} |
| Tools/Artifacts/Room694/CodexRoom694PlayerViewerE-frame-journal-slow-frames.json | 287.365 | {"rows": 3931, "truncatedRows": 0, "above33": 4, "slowFrames": 14} |

## FB-060: Room695 Canonical guarded Appendix Gallery metadata-backed quarantine/entry/cancel/regressions / Room regression (open)

**Where:** Every complete measured row above16.67ms of Room695 attempts, including post-handoff rows. Mixed setup/diagnostic/active costs; native acceptance remains open.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `0e1ee7654c3591cfce99c15b`, `25ee267c2acdc0851771abfd`, `1350bdd20398972036578ef8`, `7ca1b006c0ca1a9876559cf1`, `1cf6cbd6c4950393b76dc445`, `f8b0cea0852e0d495d364729`, `e545dfcbc1f33c9eeb749de8`, `a577f815bdba9ef98d8ceb6c`, `fc5d183e898995315e82faf3`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Room695/CodexGallery695PlayerAppendixF-frame-journal-slow-frames.json | 513.499 | {"rows": 5216, "truncatedRows": 1, "above33": 3, "slowFrames": 13} |
| Tools/Artifacts/Room695/CodexGallery695PlayerMusicF-frame-journal-reset1-slow-frames.json | 792.322 | {"rows": 2636, "truncatedRows": 1, "above33": 2, "slowFrames": 4} |
| Tools/Artifacts/Room695/CodexGallery695PlayerMusicF-frame-journal-slow-frames.json | 529.562 | {"rows": 1521, "truncatedRows": 0, "above33": 3, "slowFrames": 17} |
| Tools/Artifacts/Room695/CodexGallery695PlayerNavigationA-frame-journal-slow-frames.json | 294.572 | {"rows": 1375, "truncatedRows": 0, "above33": 5, "slowFrames": 12} |
| Tools/Artifacts/Room695/CodexGallery695PlayerNavigationB-frame-journal-slow-frames.json | 293.873 | {"rows": 1737, "truncatedRows": 0, "above33": 5, "slowFrames": 10} |
| Tools/Artifacts/Room695/CodexGallery695PlayerNavigationC-frame-journal-slow-frames.json | 100.017 | {"rows": 1577, "truncatedRows": 0, "above33": 2, "slowFrames": 6} |
| Tools/Artifacts/Room695/CodexGallery695PlayerNavigationD-frame-journal-slow-frames.json | 0.000 | {"rows": 0, "truncatedRows": 0, "above33": 0, "slowFrames": 0} |
| Tools/Artifacts/Room695/CodexGallery695PlayerNavigationE-frame-journal-slow-frames.json | 585.307 | {"rows": 9980, "truncatedRows": 1, "above33": 4, "slowFrames": 22} |
| Tools/Artifacts/Room695/CodexGallery695PlayerNavigationF-frame-journal-slow-frames.json | 502.112 | {"rows": 5237, "truncatedRows": 0, "above33": 3, "slowFrames": 10} |
| Tools/Artifacts/Room695/CodexGallery695PlayerTitleF-frame-journal-slow-frames.json | 521.118 | {"rows": 4183, "truncatedRows": 1, "above33": 2, "slowFrames": 6} |

## FB-061: Room696 Canonical guarded Appendix Gallery metadata-backed quarantine/entry/cancel/regressions / Room regression (open)

**Where:** Every complete measured row above16.67ms of Room696 attempts, including post-handoff rows. Mixed setup/diagnostic/active costs; native acceptance remains open.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `017c252757786d7783f79c9f`, `75613fe2a63008531c93bab3`, `8cd748b0d290e89e23ae276a`, `84b18b4e94c5637d610537e6`, `402ce4fb33e15f9bcbe2c178`, `4ec06a9f712088538749f547`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Room696/CodexReplay696PlayerAppendixA-frame-journal-slow-frames.json | 499.864 | {"rows": 5594, "truncatedRows": 0, "above33": 2, "slowFrames": 12} |
| Tools/Artifacts/Room696/CodexReplay696PlayerGalleryA-frame-journal-slow-frames.json | 497.414 | {"rows": 4116, "truncatedRows": 0, "above33": 3, "slowFrames": 8} |
| Tools/Artifacts/Room696/CodexReplay696PlayerMusicA-frame-journal-reset1-slow-frames.json | 732.135 | {"rows": 2464, "truncatedRows": 1, "above33": 2, "slowFrames": 5} |
| Tools/Artifacts/Room696/CodexReplay696PlayerMusicA-frame-journal-slow-frames.json | 509.336 | {"rows": 1634, "truncatedRows": 0, "above33": 3, "slowFrames": 9} |
| Tools/Artifacts/Room696/CodexReplay696PlayerShellA-frame-journal-slow-frames.json | 518.325 | {"rows": 4235, "truncatedRows": 0, "above33": 3, "slowFrames": 8} |
| Tools/Artifacts/Room696/CodexReplay696PlayerTitleA-frame-journal-slow-frames.json | 497.222 | {"rows": 4458, "truncatedRows": 1, "above33": 2, "slowFrames": 5} |

## FB-062: Room697 Canonical guarded Appendix Gallery metadata-backed quarantine/entry/cancel/regressions / Room regression (open)

**Where:** Every complete measured row above16.67ms of Room697 attempts, including post-handoff rows. Mixed setup/diagnostic/active costs; native acceptance remains open.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `121b439111c3f9b81aacbbc3`, `04e342585450e6d80a1ad783`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Room697/CodexReplay697PlayerNavigationA-frame-journal-slow-frames.json | 509.778 | {"rows": 3309, "truncatedRows": 1, "above33": 3, "slowFrames": 8} |
| Tools/Artifacts/Room697/CodexReplay697PlayerTitleA-frame-journal-slow-frames.json | 508.333 | {"rows": 3049, "truncatedRows": 0, "above33": 2, "slowFrames": 5} |

## FB-063: Room698 Canonical guarded Appendix Gallery metadata-backed quarantine/entry/cancel/regressions / Room regression (open)

**Where:** Every complete measured row above16.67ms of Room698 attempts, including post-handoff rows. Mixed setup/diagnostic/active costs; native acceptance remains open.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `d2b23475d32a34bbaaac9ced`, `9564ded9a598d3fe69fc06e5`, `6ff3c79e26a7d456fe8a0354`, `0a93379d74abe84d5a0d4afe`, `b78886b55341d9d076803b2f`, `bada8b06d7d96f7a5e2a0fd6`, `c27990a2444b6d0b46c95837`, `0a5c8984b86f78fbb7f6c8ac`, `6fb49a2629f28f6955b9f749`, `8aeca9b3e2af828884a3d6e3`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Room698/CodexReplay698PlayerAppendixD-frame-journal-slow-frames.json | 504.859 | {"rows": 6004, "truncatedRows": 0, "above33": 3, "slowFrames": 13} |
| Tools/Artifacts/Room698/CodexReplay698PlayerEntryA-frame-journal-slow-frames.json | 521.574 | {"rows": 1557, "truncatedRows": 0, "above33": 4, "slowFrames": 10} |
| Tools/Artifacts/Room698/CodexReplay698PlayerEntryB-frame-journal-slow-frames.json | 508.640 | {"rows": 11512, "truncatedRows": 0, "above33": 3, "slowFrames": 13} |
| Tools/Artifacts/Room698/CodexReplay698PlayerEntryC-frame-journal-slow-frames.json | 580.385 | {"rows": 12185, "truncatedRows": 0, "above33": 4, "slowFrames": 22} |
| Tools/Artifacts/Room698/CodexReplay698PlayerEntryD-frame-journal-slow-frames.json | 1010.878 | {"rows": 16238, "truncatedRows": 0, "above33": 8, "slowFrames": 19} |
| Tools/Artifacts/Room698/CodexReplay698PlayerExtraD-frame-journal-slow-frames.json | 192.840 | {"rows": 3643, "truncatedRows": 1, "above33": 3, "slowFrames": 7} |
| Tools/Artifacts/Room698/CodexReplay698PlayerGalleryD-frame-journal-slow-frames.json | 487.143 | {"rows": 4590, "truncatedRows": 1, "above33": 3, "slowFrames": 8} |
| Tools/Artifacts/Room698/CodexReplay698PlayerMusicD-frame-journal-reset1-slow-frames.json | 714.459 | {"rows": 2635, "truncatedRows": 1, "above33": 2, "slowFrames": 3} |
| Tools/Artifacts/Room698/CodexReplay698PlayerMusicD-frame-journal-slow-frames.json | 498.793 | {"rows": 1644, "truncatedRows": 0, "above33": 3, "slowFrames": 10} |
| Tools/Artifacts/Room698/CodexReplay698PlayerTitleD-frame-journal-slow-frames.json | 505.187 | {"rows": 3735, "truncatedRows": 1, "above33": 2, "slowFrames": 9} |

## FB-064: Room699 Canonical guarded Appendix Gallery metadata-backed quarantine/entry/cancel/regressions / Room regression (open)

**Where:** Every complete measured row above16.67ms of Room699 attempts, including post-handoff rows. Mixed setup/diagnostic/active costs; native acceptance remains open.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `a1dcd5666e801e89c7053580`, `0e056301b2a376dc1b9a14ce`, `8a61c128ee2009eddeaed9e1`, `b816f9a05a4458892560db5c`, `a92446da285b7119a1c23393`, `92e2080fabe8f344ff96c228`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Room699/CodexReplay699PlayerRepeatA-frame-journal-slow-frames.json | 493.192 | {"rows": 11466, "truncatedRows": 0, "above33": 4, "slowFrames": 11} |
| Tools/Artifacts/Room699/CodexReplay699PlayerRepeatB-frame-journal-slow-frames.json | 505.206 | {"rows": 1614, "truncatedRows": 0, "above33": 4, "slowFrames": 7} |
| Tools/Artifacts/Room699/CodexReplay699PlayerRepeatC-frame-journal-slow-frames.json | 510.845 | {"rows": 11646, "truncatedRows": 1, "above33": 4, "slowFrames": 15} |
| Tools/Artifacts/Room699/CodexReplay699PlayerRepeatD-frame-journal-slow-frames.json | 496.286 | {"rows": 3536, "truncatedRows": 0, "above33": 7, "slowFrames": 11} |
| Tools/Artifacts/Room699/CodexReplay699PlayerRepeatD2-frame-journal-slow-frames.json | 496.273 | {"rows": 4571, "truncatedRows": 0, "above33": 7, "slowFrames": 12} |
| Tools/Artifacts/Room699/CodexReplay699PlayerTitleD-frame-journal-slow-frames.json | 493.630 | {"rows": 4150, "truncatedRows": 0, "above33": 2, "slowFrames": 10} |

## FB-065: Room700 Canonical guarded Appendix Gallery metadata-backed quarantine/entry/cancel/regressions / Room regression (open)

**Where:** Every complete measured row above16.67ms of Room700 attempts, including post-handoff rows. Mixed setup/diagnostic/active costs; native acceptance remains open.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `a388501899cad06fc8827ab7`, `854ad62509edc74deb2d5592`, `af7692a9489dc5a001922bad`, `09677803204493552ccf239a`, `76e72f154083c359f46766b8`, `e4424872d2ffa90589450464`, `1275acd970e8af41539e183f`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Room700/CodexRoom700PlayerAppendixA-frame-journal-slow-frames.json | 501.656 | {"rows": 5860, "truncatedRows": 1, "above33": 2, "slowFrames": 5} |
| Tools/Artifacts/Room700/CodexRoom700PlayerExtraA-frame-journal-slow-frames.json | 230.048 | {"rows": 4877, "truncatedRows": 1, "above33": 3, "slowFrames": 6} |
| Tools/Artifacts/Room700/CodexRoom700PlayerGalleryA-frame-journal-slow-frames.json | 502.178 | {"rows": 4032, "truncatedRows": 1, "above33": 4, "slowFrames": 15} |
| Tools/Artifacts/Room700/CodexRoom700PlayerMusicA-frame-journal-reset1-slow-frames.json | 723.772 | {"rows": 2809, "truncatedRows": 1, "above33": 2, "slowFrames": 2} |
| Tools/Artifacts/Room700/CodexRoom700PlayerMusicA-frame-journal-slow-frames.json | 497.230 | {"rows": 1527, "truncatedRows": 0, "above33": 4, "slowFrames": 16} |
| Tools/Artifacts/Room700/CodexRoom700PlayerRepeatA-frame-journal-slow-frames.json | 662.224 | {"rows": 5181, "truncatedRows": 0, "above33": 10, "slowFrames": 23} |
| Tools/Artifacts/Room700/CodexRoom700PlayerTitleA-frame-journal-slow-frames.json | 492.798 | {"rows": 4197, "truncatedRows": 1, "above33": 2, "slowFrames": 7} |

## FB-066: Room701 collection entry correction and user numeric-only timing (open)

**Where:** Complete numeric-only projected user700 rows and subsequent guarded701 diagnostic/acceptance frames; no unguarded user labels/images/voices inspected.

**Likely cause:** Mixed preparation/loading/active costs; first user menu transition completes. Confirmed late-preparation raw/native packed key mismatch corrected; remaining active costs need attribution.

**Likely solution:** Correct the first native/preparation ownership mismatch, then attribute slow active frames without changing authored waits.

Registered failures: `f0c0b33bcceeae9b01a01912`, `65fe3b5e3263f5e04aea12f2`, `85c48d4ceedf93e393e9109f`, `cc4e7540bb82ac5a24f0cda3`, `6128e08478c9b86110232834`, `5327eb833d8ce819405aed92`, `10447f65bb57d62812220e62`, `80fbcfaa2f5ead49d9ab3bf5`, `b7d83f96061e288191393654`, `bde81d5a3b5ed3ebecd6eb7f`, `c1b64cb81fe61f72df2082c8`, `8d08779c3dbb54b212ccbfba`, `fdffbd5b313aa34c48a0e14e`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Room701/CodexRoom700User-20261024-100024-numeric.json | 408.257 | Every complete >16.67ms numeric row retained in slowFrames; mixed user setup/active scope, hard33ms open. |
| Tools/Artifacts/Room701/CodexRoom700User-20261024-101118-numeric.json | 392.794 | Every complete >16.67ms numeric row retained in slowFrames; mixed user setup/active scope, hard33ms open. |
| Tools/Artifacts/Room701/CodexRoom701PlayerGalleryB-frame-journal-slow-frames.json | 493.064 | {"rows": 32569, "truncatedRows": 0, "above33": 3, "slowFrames": 7} |
| Tools/Artifacts/Room701/CodexRoom701PlayerReplayB-frame-journal-slow-frames.json | 514.448 | {"rows": 38537, "truncatedRows": 1, "above33": 6, "slowFrames": 16} |
| Tools/Artifacts/Room701/CodexRoom701PlayerGalleryC-frame-journal-slow-frames.json | 589.151 | {"rows": 27661, "truncatedRows": 1, "above33": 4, "slowFrames": 18} |
| Tools/Artifacts/Room701/CodexRoom701PlayerReplayC-frame-journal-slow-frames.json | 548.366 | {"rows": 35832, "truncatedRows": 1, "above33": 6, "slowFrames": 17} |
| Tools/Artifacts/Room701/CodexRoom701PlayerAppendixD-frame-journal-slow-frames.json | 495.957 | {"rows": 5235, "truncatedRows": 1, "above33": 2, "slowFrames": 6} |
| Tools/Artifacts/Room701/CodexRoom701PlayerExtraD-frame-journal-slow-frames.json | 220.505 | {"rows": 4171, "truncatedRows": 1, "above33": 3, "slowFrames": 7} |
| Tools/Artifacts/Room701/CodexRoom701PlayerGalleryD-frame-journal-slow-frames.json | 529.913 | {"rows": 28459, "truncatedRows": 1, "above33": 3, "slowFrames": 12} |
| Tools/Artifacts/Room701/CodexRoom701PlayerMusicD-frame-journal-reset1-slow-frames.json | 531.524 | {"rows": 3508, "truncatedRows": 1, "above33": 2, "slowFrames": 3} |
| Tools/Artifacts/Room701/CodexRoom701PlayerMusicD-frame-journal-slow-frames.json | 507.200 | {"rows": 1803, "truncatedRows": 0, "above33": 3, "slowFrames": 8} |
| Tools/Artifacts/Room701/CodexRoom701PlayerRepeatD-frame-journal-slow-frames.json | 512.190 | {"rows": 35030, "truncatedRows": 0, "above33": 6, "slowFrames": 20} |
| Tools/Artifacts/Room701/CodexRoom701PlayerTitleD-frame-journal-slow-frames.json | 499.098 | {"rows": 4098, "truncatedRows": 1, "above33": 2, "slowFrames": 6} |

## FB-067: Room702 remaining Replay preparation and confirmed Gallery user numeric timing (open)

**Where:** Every complete >16.67ms row in numeric-only user projection and subsequent guarded702 journals. Mixed setup/diagnostic/active scope; no user labels/text/pixels/voices.

**Likely cause:** Normal Replay preparation differs from opaque fast playback; specific failure unknown. Mixed visible user/preparation/active frame costs remain unattributed.

**Likely solution:** Exercise common preparation under pre-lookup opaque guards; correct proven failure before performance attribution, preserve authored timing/state.

Registered failures: `9acb74713d77dabc5b1e3253`, `d174d0e84e5c432a6dd536cf`, `0cddf8f9ff1499417ea88ae0`, `0d83c9328ed2a2391628ace7`, `bed24d77aa89559154e0efeb`, `542891e41f18266187f20735`, `c15b594935faa9a5a35d79ee`, `a4ef094e43938b7e5e1a3fff`, `c2c5a86941df9d8a8d4d0448`, `3386334ee427904344c2b724`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Room702/user-numeric.json | 426.644 | All46085 slow numeric rows retained in slowFrames;91828 complete rows; no rejected row. Hard33ms/loading2s/native/C3 open. |
| Tools/Artifacts/Room702/CodexRoom702PlayerAppendixB-frame-journal-slow-frames.json | 490.301 | {"rows": 4932, "truncatedRows": 0, "above33": 3, "slowFrames": 8} |
| Tools/Artifacts/Room702/CodexRoom702PlayerExtraB-frame-journal-slow-frames.json | 181.198 | {"rows": 4685, "truncatedRows": 1, "above33": 3, "slowFrames": 9} |
| Tools/Artifacts/Room702/CodexRoom702PlayerGalleryB-frame-journal-slow-frames.json | 500.879 | {"rows": 3507, "truncatedRows": 1, "above33": 5, "slowFrames": 13} |
| Tools/Artifacts/Room702/CodexRoom702PlayerMusicB-frame-journal-reset1-slow-frames.json | 536.884 | {"rows": 2464, "truncatedRows": 0, "above33": 3, "slowFrames": 4} |
| Tools/Artifacts/Room702/CodexRoom702PlayerMusicB-frame-journal-slow-frames.json | 570.487 | {"rows": 1451, "truncatedRows": 0, "above33": 4, "slowFrames": 12} |
| Tools/Artifacts/Room702/CodexRoom702PlayerRepeatB-frame-journal-slow-frames.json | 527.310 | {"rows": 35024, "truncatedRows": 1, "above33": 9, "slowFrames": 23} |
| Tools/Artifacts/Room702/CodexRoom702PlayerReplayA-frame-journal-slow-frames.json | 504.721 | {"rows": 8833, "truncatedRows": 1, "above33": 4, "slowFrames": 19} |
| Tools/Artifacts/Room702/CodexRoom702PlayerTitleB-frame-journal-slow-frames.json | 499.580 | {"rows": 4224, "truncatedRows": 0, "above33": 2, "slowFrames": 6} |

## FB-068: Replay703 bounded three-root common preparation and regressions (open)

**Where:** Every complete measured >16.67ms row of guarded703 players, mixed setup/diagnostic/active scope. No user protected labels/images/voices inspected.

**Likely cause:** Existing canonical preparation/rendering/readback and authored transition costs; representative active attribution remains open.

**Likely solution:** Attribute active costs after correctness, preserve immediate complete publication/state/RNG and authored pacing; hard33ms/loading2s/native/C3 remain open.

Registered failures: `bbcfdf56d1e9c2c82da64b7a`, `0aa590a9407ff21e903930a0`, `80a16c58d3f8a07c0ad1c190`, `a8ea555be84c45e554773e06`, `060d5fb5c044087f017186ef`, `e88d23e753dfa3bcc5c70bcb`, `c367664df47547d194c098fa`, `baa66c7f1694fcc176971439`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Room703/CodexReplay703PlayerAppendixB-frame-journal-slow-frames.json | 492.289 | {"rows": 4602, "truncatedRows": 1, "above33": 2, "slowFrames": 7} |
| Tools/Artifacts/Room703/CodexReplay703PlayerBatchA-frame-journal-slow-frames.json | 503.463 | {"rows": 18904, "truncatedRows": 1, "above33": 5, "slowFrames": 11} |
| Tools/Artifacts/Room703/CodexReplay703PlayerBatchB-frame-journal-slow-frames.json | 578.895 | {"rows": 67362, "truncatedRows": 1, "above33": 14, "slowFrames": 26} |
| Tools/Artifacts/Room703/CodexReplay703PlayerExtraB-frame-journal-slow-frames.json | 198.059 | {"rows": 5110, "truncatedRows": 1, "above33": 3, "slowFrames": 6} |
| Tools/Artifacts/Room703/CodexReplay703PlayerGalleryB-frame-journal-slow-frames.json | 500.771 | {"rows": 4537, "truncatedRows": 1, "above33": 3, "slowFrames": 6} |
| Tools/Artifacts/Room703/CodexReplay703PlayerMusicB-frame-journal-reset1-slow-frames.json | 741.435 | {"rows": 3325, "truncatedRows": 1, "above33": 2, "slowFrames": 3} |
| Tools/Artifacts/Room703/CodexReplay703PlayerMusicB-frame-journal-slow-frames.json | 522.375 | {"rows": 1566, "truncatedRows": 0, "above33": 4, "slowFrames": 9} |
| Tools/Artifacts/Room703/CodexReplay703PlayerTitleB-frame-journal-slow-frames.json | 499.205 | {"rows": 3247, "truncatedRows": 1, "above33": 2, "slowFrames": 5} |

## FB-069: Room704 Canonical guarded Appendix Gallery metadata-backed quarantine/entry/cancel/regressions / Room regression (open)

**Where:** Every complete measured row above16.67ms of Room704 attempts, including post-handoff rows. Mixed setup/diagnostic/active costs; native acceptance remains open.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `2ac890b0ee71250264869eec`, `9894faf39a911f42303843e2`, `0e23d2c14efd089f6074dc5c`, `5bc73acf3dd77f5fce4be573`, `c060e11d39069ee766b6cf97`, `bd835e95c3c850efe4c2888b`, `388f656f7a6e0d6ff4813fd7`, `834632c466936fc5399dba68`, `e3576a983351e0dd646a0786`, `ca8e763e70de00d9e5eb8797`, `b3ccfb87f3533509a9f8c818`, `baa4eb20c8e214f853637f4c`, `64ed8a5485283bd438f2b9eb`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Collection704/CodexCollection704PlayerAppendixI-frame-journal-slow-frames.json | 515.049 | {"rows": 6044, "truncatedRows": 0, "above33": 2, "slowFrames": 7} |
| Tools/Artifacts/Collection704/CodexCollection704PlayerCatalogB-frame-journal-slow-frames.json | 0.000 | {"rows": 0, "truncatedRows": 0, "above33": 0, "slowFrames": 0} |
| Tools/Artifacts/Collection704/CodexCollection704PlayerCatalogC-frame-journal-slow-frames.json | 769.984 | {"rows": 84736, "truncatedRows": 1, "above33": 20, "slowFrames": 37} |
| Tools/Artifacts/Collection704/CodexCollection704PlayerCatalogD-frame-journal-slow-frames.json | 747.545 | {"rows": 335461, "truncatedRows": 1, "above33": 26, "slowFrames": 50} |
| Tools/Artifacts/Collection704/CodexCollection704PlayerCatalogE-frame-journal-slow-frames.json | 1109.949 | {"rows": 344326, "truncatedRows": 0, "above33": 23, "slowFrames": 36} |
| Tools/Artifacts/Collection704/CodexCollection704PlayerCatalogG-frame-journal-slow-frames.json | 559.651 | {"rows": 348157, "truncatedRows": 1, "above33": 23, "slowFrames": 44} |
| Tools/Artifacts/Collection704/CodexCollection704PlayerCatalogH-frame-journal-slow-frames.json | 553.744 | {"rows": 146153, "truncatedRows": 1, "above33": 26, "slowFrames": 51} |
| Tools/Artifacts/Collection704/CodexCollection704PlayerCatalogI-frame-journal-slow-frames.json | 561.476 | {"rows": 796286, "truncatedRows": 1, "above33": 143, "slowFrames": 221} |
| Tools/Artifacts/Collection704/CodexCollection704PlayerClothingH-frame-journal-slow-frames.json | 529.004 | {"rows": 3976, "truncatedRows": 1, "above33": 3, "slowFrames": 8} |
| Tools/Artifacts/Collection704/CodexCollection704PlayerClothingI-frame-journal-slow-frames.json | 545.282 | {"rows": 5124, "truncatedRows": 1, "above33": 3, "slowFrames": 8} |
| Tools/Artifacts/Collection704/CodexCollection704PlayerExtraI-frame-journal-slow-frames.json | 202.474 | {"rows": 4600, "truncatedRows": 0, "above33": 3, "slowFrames": 6} |
| Tools/Artifacts/Collection704/CodexCollection704PlayerMusicI-frame-journal-reset1-slow-frames.json | 605.403 | {"rows": 3842, "truncatedRows": 0, "above33": 1, "slowFrames": 3} |
| Tools/Artifacts/Collection704/CodexCollection704PlayerMusicI-frame-journal-slow-frames.json | 501.146 | {"rows": 1564, "truncatedRows": 0, "above33": 3, "slowFrames": 10} |
| Tools/Artifacts/Collection704/CodexCollection704PlayerTitleI-frame-journal-slow-frames.json | 502.434 | {"rows": 5077, "truncatedRows": 0, "above33": 2, "slowFrames": 10} |

## FB-070: Room705 Canonical guarded Appendix Gallery metadata-backed quarantine/entry/cancel/regressions / Room regression (open)

**Where:** Every complete measured row above16.67ms of Room705 attempts, including post-handoff rows. Mixed setup/diagnostic/active costs; native acceptance remains open.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `9b8466dd7966fd0d86960166`, `8294953b550e140d0535da44`, `d07139aa72a316cbafa29515`, `2a5f7b04b02bd8784e3dbb3a`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Enhance705/CodexEnhance705PlayerA-frame-journal-slow-frames.json | 2471.511 | {"rows": 5383, "truncatedRows": 1, "above33": 53, "slowFrames": 667} |
| Tools/Artifacts/Enhance705/CodexEnhance705PlayerB-frame-journal-slow-frames.json | 1866.679 | {"rows": 12033, "truncatedRows": 1, "above33": 59, "slowFrames": 679} |
| Tools/Artifacts/Enhance705/CodexEnhance705PlayerC-frame-journal-slow-frames.json | 1928.168 | {"rows": 10705, "truncatedRows": 1, "above33": 56, "slowFrames": 688} |
| Tools/Artifacts/Enhance705/CodexEnhance705PlayerCraftC-frame-journal-slow-frames.json | 1901.482 | {"rows": 13701, "truncatedRows": 0, "above33": 63, "slowFrames": 717} |

## FB-071: Enhance706 native Workshop clothing/board/purchase/options/Gem interactions and exact-binary regressions (open)

**Where:** Every complete measured row above16.67ms of Room706 attempts, including post-handoff rows. Mixed setup/diagnostic/active costs; native acceptance remains open.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `e3d2f9dbc45117be9fb5dbb0`, `82cb42ee54c72aa6cd546843`, `29226a43dce08736bcdf4c81`, `9edad8f56bde89acbca655e0`, `2d2932b570a2576dce3a6855`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Enhance706/CodexEnhance706PlayerB-frame-journal-slow-frames.json | 0.000 | {"rows": 0, "truncatedRows": 0, "above33": 0, "slowFrames": 0} |
| Tools/Artifacts/Enhance706/CodexEnhance706PlayerB2-frame-journal-slow-frames.json | 1837.913 | {"rows": 5182, "truncatedRows": 0, "above33": 59, "slowFrames": 712} |
| Tools/Artifacts/Enhance706/CodexEnhance706PlayerC-frame-journal-slow-frames.json | 1819.012 | {"rows": 24904, "truncatedRows": 1, "above33": 61, "slowFrames": 701} |
| Tools/Artifacts/Enhance706/CodexEnhance706PlayerCraftC-frame-journal-slow-frames.json | 1925.005 | {"rows": 13823, "truncatedRows": 0, "above33": 61, "slowFrames": 727} |
| Tools/Artifacts/Enhance706/CodexEnhance706PlayerEntryC-frame-journal-slow-frames.json | 1988.784 | {"rows": 11010, "truncatedRows": 1, "above33": 57, "slowFrames": 698} |
| Tools/Artifacts/Enhance706/CodexEnhance706PlayerTitleC-frame-journal-slow-frames.json | 99.986 | {"rows": 3144, "truncatedRows": 1, "above33": 2, "slowFrames": 8} |

## FB-072: Opcode707 shared-build cross-mode audit and Workshop-to-Church regression, including failed combat-input attempt (open)

**Where:** Every complete measured row above16.67ms of Room707 attempts, including post-handoff rows. Mixed setup/diagnostic/active costs; native acceptance remains open.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `33cdd2e53ac42c8b302d6eca`, `281e3912cbeacd5b84e1357e`, `fd17cd400ec0cc9041ec1a54`, `10be225b2b8a749afc77dbc2`, `40315d2ce05e99fe555b23ee`, `4dddcbf41bb5e970aa813d6f`, `539e54ae55698c110e38c336`, `12294e8c899e24e3e33e2c19`, `88cb3c0badbf7096ad46b66c`, `adb56d49c03146b71a1fc945`, `2d73e06b43bf1d36dbf19cda`, `e440f27452b9109b9067ed57`, `e0bc1e8c882e31ddb17d8740`, `3340c98668cff5cfd49ae1d3`, `2f08132b1fa353fe99404678`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Opcode707/CodexOpcode707PlayerB-frame-journal-slow-frames.json | 1886.394 | {"rows": 29733, "truncatedRows": 1, "above33": 76, "slowFrames": 743} |
| Tools/Artifacts/Opcode707/CodexOpcode707PlayerArenaC-frame-journal-slow-frames.json | 718.454 | {"rows": 31310, "truncatedRows": 1, "above33": 13, "slowFrames": 52} |
| Tools/Artifacts/Opcode707/CodexOpcode707PlayerChurchC-frame-journal-slow-frames.json | 1996.320 | {"rows": 34106, "truncatedRows": 1, "above33": 77, "slowFrames": 755} |
| Tools/Artifacts/Opcode707/CodexOpcode707PlayerMapC-frame-journal-slow-frames.json | 531.340 | {"rows": 2569, "truncatedRows": 0, "above33": 9, "slowFrames": 18} |
| Tools/Artifacts/Opcode707/CodexOpcode707PlayerVNC-frame-journal-slow-frames.json | 1867.694 | {"rows": 13913, "truncatedRows": 0, "above33": 62, "slowFrames": 708} |
| Tools/Artifacts/Opcode707/CodexOpcode707PlayerAppendixC-frame-journal-slow-frames.json | 496.368 | {"rows": 4539, "truncatedRows": 1, "above33": 3, "slowFrames": 7} |
| Tools/Artifacts/Opcode707/CodexOpcode707PlayerArenaEntryC-frame-journal-slow-frames.json | 625.384 | {"rows": 4679, "truncatedRows": 1, "above33": 12, "slowFrames": 34} |
| Tools/Artifacts/Opcode707/CodexOpcode707PlayerEntryC-frame-journal-slow-frames.json | 1808.913 | {"rows": 12150, "truncatedRows": 0, "above33": 58, "slowFrames": 702} |
| Tools/Artifacts/Opcode707/CodexOpcode707PlayerExtraC-frame-journal-slow-frames.json | 185.376 | {"rows": 3465, "truncatedRows": 1, "above33": 3, "slowFrames": 10} |
| Tools/Artifacts/Opcode707/CodexOpcode707PlayerGalleryC-frame-journal-slow-frames.json | 569.342 | {"rows": 4368, "truncatedRows": 1, "above33": 4, "slowFrames": 9} |
| Tools/Artifacts/Opcode707/CodexOpcode707PlayerManualC-frame-journal-slow-frames.json | 1945.695 | {"rows": 12431, "truncatedRows": 1, "above33": 56, "slowFrames": 709} |
| Tools/Artifacts/Opcode707/CodexOpcode707PlayerMusicC-frame-journal-reset1-slow-frames.json | 737.828 | {"rows": 1775, "truncatedRows": 1, "above33": 2, "slowFrames": 4} |
| Tools/Artifacts/Opcode707/CodexOpcode707PlayerMusicC-frame-journal-slow-frames.json | 530.019 | {"rows": 1472, "truncatedRows": 0, "above33": 4, "slowFrames": 13} |
| Tools/Artifacts/Opcode707/CodexOpcode707PlayerReplayC-frame-journal-slow-frames.json | 528.425 | {"rows": 766329, "truncatedRows": 0, "above33": 146, "slowFrames": 229} |
| Tools/Artifacts/Opcode707/CodexOpcode707PlayerTitleC-frame-journal-slow-frames.json | 113.231 | {"rows": 4693, "truncatedRows": 1, "above33": 2, "slowFrames": 9} |

## FB-073: Unified708 shared-build routes / input driver diagnostics (open)

**Where:** Every complete measured row above16.67ms of Room708 attempts, including post-handoff rows. Mixed setup/diagnostic/active costs; native acceptance remains open.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `79c48d40b07f756a1d0afdd9`, `3e2eb07feb1913d86dcc8008`, `282baf34f7be00ea68d4ce8d`, `26659b286cbb5ccaeaae3347`, `2d5590a7f3f1dc9f3d214e60`, `58c810b64ce405dd8d92e187`, `fb8460a336a2c0fb0805f901`, `4fa6d71cfdcbf33b0a13f5a6`, `bf4cd9e2c7d688d9bb3d8a5a`, `0ebc2e0f5e0f898be025866d`, `557f266ca7fe1dc97594a74d`, `9b73924e38d1a00490a69de0`, `47646d6c47c7063e7d8ffd71`, `98721ad25a12d51c2b7f180e`, `f5e1cabe8bd230036ea69a2f`, `bb8916c8e2f7dffcb08c6ffd`, `519f01734022faf75dd1e88e`, `f71257229274280237cd3204`, `11565ab2996efd266b872d8e`, `c4f657d788fd83e93b9ddd1b`, `b2593b1bf859ff52b5f04e6f`, `ccfe1f551151fcaf7936a3e6`, `9bb627fb05a43427dbdd65fc`, `bf2d4f4646158c007237c1cd`, `8a66a66feb1096f84be1a34a`, `bead6b369c18f1782b7e79a8`, `ab6d89a9f5f7660939439567`, `baab699e3ae65478f4cab825`, `8fe5ec747839698de2d6ee8f`, `2d890ee05a2895ffd57ed322`, `48dc20b2d012207132148481`, `b7fd79411ac85892abbb4616`, `1d60f9e9fea08a7843aefe12`, `141c60fab84d80932a8035e1`, `29947e28957487290147a23c`, `d17c0f17f0287f58d766b6dc`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Unified708/CodexUnified708PlayerArenaA-frame-journal-slow-frames.json | 630.040 | {"rows": 31288, "truncatedRows": 1, "above33": 15, "slowFrames": 55} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerArenaB-frame-journal-slow-frames.json | 773.490 | {"rows": 34538, "truncatedRows": 1, "above33": 16, "slowFrames": 68} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerArenaC2-frame-journal-slow-frames.json | 582.038 | {"rows": 31653, "truncatedRows": 0, "above33": 17, "slowFrames": 67} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerArenaD-frame-journal-slow-frames.json | 604.337 | {"rows": 31677, "truncatedRows": 1, "above33": 13, "slowFrames": 47} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerArenaE-frame-journal-slow-frames.json | 604.392 | {"rows": 31599, "truncatedRows": 1, "above33": 11, "slowFrames": 42} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerArenaEntryF-frame-journal-slow-frames.json | 622.180 | {"rows": 3963, "truncatedRows": 0, "above33": 14, "slowFrames": 29} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerArenaF-frame-journal-slow-frames.json | 613.267 | {"rows": 5112, "truncatedRows": 0, "above33": 14, "slowFrames": 40} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerChurchF-frame-journal-slow-frames.json | 2232.968 | {"rows": 37604, "truncatedRows": 0, "above33": 65, "slowFrames": 716} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerExtraF-frame-journal-slow-frames.json | 227.511 | {"rows": 3873, "truncatedRows": 1, "above33": 3, "slowFrames": 8} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerGalleryF-frame-journal-slow-frames.json | 528.652 | {"rows": 4180, "truncatedRows": 1, "above33": 3, "slowFrames": 7} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerMapF-frame-journal-slow-frames.json | 511.734 | {"rows": 2501, "truncatedRows": 0, "above33": 9, "slowFrames": 20} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerReplayF-frame-journal-slow-frames.json | 573.504 | {"rows": 284794, "truncatedRows": 1, "above33": 45, "slowFrames": 80} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerTitleF-frame-journal-slow-frames.json | 84.709 | {"rows": 5255, "truncatedRows": 0, "above33": 2, "slowFrames": 7} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerVNF-frame-journal-slow-frames.json | 1863.149 | {"rows": 13987, "truncatedRows": 0, "above33": 59, "slowFrames": 695} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerAppendixG-frame-journal-slow-frames.json | 531.696 | {"rows": 5349, "truncatedRows": 1, "above33": 3, "slowFrames": 7} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerArenaEntryG-frame-journal-slow-frames.json | 620.589 | {"rows": 5259, "truncatedRows": 1, "above33": 14, "slowFrames": 44} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerArenaG-frame-journal-slow-frames.json | 593.953 | {"rows": 4865, "truncatedRows": 0, "above33": 11, "slowFrames": 33} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerChurchG-frame-journal-slow-frames.json | 1827.399 | {"rows": 35370, "truncatedRows": 0, "above33": 68, "slowFrames": 713} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerDungeonG-frame-journal-slow-frames.json | 343.267 | {"rows": 4327, "truncatedRows": 0, "above33": 5, "slowFrames": 39} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerEntryG-frame-journal-slow-frames.json | 1887.537 | {"rows": 12139, "truncatedRows": 0, "above33": 58, "slowFrames": 673} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerExtraG-frame-journal-slow-frames.json | 188.885 | {"rows": 4749, "truncatedRows": 1, "above33": 3, "slowFrames": 8} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerFieldG-frame-journal-slow-frames.json | 508.360 | {"rows": 7739, "truncatedRows": 1, "above33": 4, "slowFrames": 18} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerGalleryG-frame-journal-slow-frames.json | 560.363 | {"rows": 5074, "truncatedRows": 1, "above33": 4, "slowFrames": 9} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerGeneratedG-frame-journal-slow-frames.json | 398.961 | {"rows": 3299, "truncatedRows": 1, "above33": 4, "slowFrames": 29} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerManualG-frame-journal-slow-frames.json | 1829.015 | {"rows": 9501, "truncatedRows": 1, "above33": 54, "slowFrames": 682} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerMapEntryG-frame-journal-slow-frames.json | 80.765 | {"rows": 1675, "truncatedRows": 0, "above33": 1, "slowFrames": 7} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerMapG-frame-journal-slow-frames.json | 523.091 | {"rows": 2703, "truncatedRows": 0, "above33": 8, "slowFrames": 17} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerMusicG-frame-journal-reset1-slow-frames.json | 813.895 | {"rows": 2980, "truncatedRows": 1, "above33": 2, "slowFrames": 3} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerMusicG-frame-journal-slow-frames.json | 521.440 | {"rows": 1499, "truncatedRows": 0, "above33": 4, "slowFrames": 13} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerReplayG-frame-journal-slow-frames.json | 544.187 | {"rows": 810216, "truncatedRows": 1, "above33": 147, "slowFrames": 220} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerRoomTitleG-frame-journal-slow-frames.json | 527.390 | {"rows": 4908, "truncatedRows": 1, "above33": 2, "slowFrames": 5} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerShinaG-frame-journal-slow-frames.json | 450.181 | {"rows": 5823, "truncatedRows": 1, "above33": 7, "slowFrames": 25} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerStateReadG-frame-journal-slow-frames.json | 1871.954 | {"rows": 5548, "truncatedRows": 0, "above33": 52, "slowFrames": 677} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerStateWriteG-frame-journal-slow-frames.json | 1899.331 | {"rows": 5593, "truncatedRows": 0, "above33": 53, "slowFrames": 670} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerTitleG-frame-journal-slow-frames.json | 95.213 | {"rows": 3545, "truncatedRows": 1, "above33": 2, "slowFrames": 7} |
| Tools/Artifacts/Unified708/CodexUnified708PlayerVNG-frame-journal-slow-frames.json | 1882.078 | {"rows": 14027, "truncatedRows": 0, "above33": 62, "slowFrames": 711} |

## FB-074: Save709 native save-boundary and guarded Workshop/System listing routes (open)

**Where:** Every complete measured row above16.67ms of Room709 attempts, including post-handoff rows. Mixed setup/diagnostic/active costs; native acceptance remains open.

**Likely cause:** Mixed setup, transition, diagnostic capture and existing canonical rendering/allocation/readback costs; representative active attribution remains open.

**Likely solution:** Attribute representative active frames after correctness, preserving immediate publication and authored pacing. Hard33ms/native acceptance remains open.

Registered failures: `7f33e53f6ae2f20253b6eb6a`, `abc658eb021099b20de960a1`, `32a8707fd967efcdea0bb925`, `7e984a8afb63b7602a41b749`, `cdd85c1c91b5f30b4177675f`, `48a5e09c733af173bde56718`, `81f8969f6cb6c2bb45cfaad4`, `fd2592e2b13b773351fc0391`, `fc10caf45b9b04fa9d58c418`, `0ca9a484c000cfa1f604c3ff`, `3a183b57fead48e4fe4dc56c`, `5f7531cf5cec45d66f7bec9f`, `bd33294a5aa61d138f9ff60d`, `d11ee1b5ad697b2e3e5fd172`, `5d3bada76b907ae63391814e`, `4e1a5f61d35a4417efec30be`, `8bc171fd86b9fd4eba5466eb`, `907610746dec47f2d204919d`, `022c7761362e297a580a4654`, `a43506a68492c0aa42486b82`, `159e523160918ce3f0a7b887`, `c25d7e3271a48f68256c07c7`, `e67c2eb983a86d3cb60de7e5`, `c2bc62290243987413c33236`, `e7d9e0555b3f74636afc88cc`, `0afbe8adf2896c73a420891f`, `e6d6fc7e19c3bec4aaddfef9`, `7166fb5f5febbfbba22eb338`, `7d12c32d002ebea3f1132b4f`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save709/CodexSave709PlayerSaveA-frame-journal-slow-frames.json | 1833.782 | {"rows": 5531, "truncatedRows": 0, "above33": 57, "slowFrames": 683} |
| Tools/Artifacts/Save709/CodexSave709PlayerArenaB-frame-journal-slow-frames.json | 620.456 | {"rows": 4733, "truncatedRows": 0, "above33": 13, "slowFrames": 36} |
| Tools/Artifacts/Save709/CodexSave709PlayerArenaEntryB-frame-journal-slow-frames.json | 0.000 | {"rows": 0, "truncatedRows": 0, "above33": 0, "slowFrames": 0} |
| Tools/Artifacts/Save709/CodexSave709PlayerChurchB-frame-journal-slow-frames.json | 1854.722 | {"rows": 37052, "truncatedRows": 1, "above33": 79, "slowFrames": 747} |
| Tools/Artifacts/Save709/CodexSave709PlayerMapB-frame-journal-slow-frames.json | 553.999 | {"rows": 2448, "truncatedRows": 0, "above33": 8, "slowFrames": 19} |
| Tools/Artifacts/Save709/CodexSave709PlayerSaveB-frame-journal-slow-frames.json | 1812.716 | {"rows": 12901, "truncatedRows": 1, "above33": 56, "slowFrames": 679} |
| Tools/Artifacts/Save709/CodexSave709PlayerVNB-frame-journal-slow-frames.json | 1950.770 | {"rows": 13895, "truncatedRows": 0, "above33": 70, "slowFrames": 730} |
| Tools/Artifacts/Save709/CodexSave709PlayerAppendixC-frame-journal-slow-frames.json | 505.830 | {"rows": 5884, "truncatedRows": 1, "above33": 2, "slowFrames": 10} |
| Tools/Artifacts/Save709/CodexSave709PlayerArenaC-frame-journal-slow-frames.json | 617.824 | {"rows": 4663, "truncatedRows": 0, "above33": 12, "slowFrames": 40} |
| Tools/Artifacts/Save709/CodexSave709PlayerArenaEntryC-frame-journal-slow-frames.json | 638.300 | {"rows": 4272, "truncatedRows": 1, "above33": 14, "slowFrames": 28} |
| Tools/Artifacts/Save709/CodexSave709PlayerChurchC-frame-journal-slow-frames.json | 1885.569 | {"rows": 34308, "truncatedRows": 1, "above33": 76, "slowFrames": 720} |
| Tools/Artifacts/Save709/CodexSave709PlayerDungeonC-frame-journal-slow-frames.json | 338.112 | {"rows": 4019, "truncatedRows": 1, "above33": 6, "slowFrames": 34} |
| Tools/Artifacts/Save709/CodexSave709PlayerEntryC-frame-journal-slow-frames.json | 1905.430 | {"rows": 9299, "truncatedRows": 1, "above33": 59, "slowFrames": 707} |
| Tools/Artifacts/Save709/CodexSave709PlayerExtraC-frame-journal-slow-frames.json | 185.825 | {"rows": 4613, "truncatedRows": 1, "above33": 3, "slowFrames": 7} |
| Tools/Artifacts/Save709/CodexSave709PlayerFieldC-frame-journal-slow-frames.json | 407.044 | {"rows": 8227, "truncatedRows": 1, "above33": 4, "slowFrames": 24} |
| Tools/Artifacts/Save709/CodexSave709PlayerGalleryC-frame-journal-slow-frames.json | 570.271 | {"rows": 3972, "truncatedRows": 1, "above33": 4, "slowFrames": 8} |
| Tools/Artifacts/Save709/CodexSave709PlayerGeneratedC-frame-journal-slow-frames.json | 384.306 | {"rows": 4639, "truncatedRows": 1, "above33": 5, "slowFrames": 34} |
| Tools/Artifacts/Save709/CodexSave709PlayerManualC-frame-journal-slow-frames.json | 1895.126 | {"rows": 11320, "truncatedRows": 1, "above33": 54, "slowFrames": 695} |
| Tools/Artifacts/Save709/CodexSave709PlayerMapC-frame-journal-slow-frames.json | 634.095 | {"rows": 2199, "truncatedRows": 0, "above33": 9, "slowFrames": 18} |
| Tools/Artifacts/Save709/CodexSave709PlayerMapEntryC-frame-journal-slow-frames.json | 82.451 | {"rows": 1427, "truncatedRows": 0, "above33": 1, "slowFrames": 7} |
| Tools/Artifacts/Save709/CodexSave709PlayerMusicC-frame-journal-reset1-slow-frames.json | 847.261 | {"rows": 2807, "truncatedRows": 1, "above33": 2, "slowFrames": 3} |
| Tools/Artifacts/Save709/CodexSave709PlayerMusicC-frame-journal-slow-frames.json | 538.539 | {"rows": 1433, "truncatedRows": 0, "above33": 4, "slowFrames": 10} |
| Tools/Artifacts/Save709/CodexSave709PlayerReplayC-frame-journal-slow-frames.json | 535.139 | {"rows": 759289, "truncatedRows": 1, "above33": 146, "slowFrames": 223} |
| Tools/Artifacts/Save709/CodexSave709PlayerRoomTitleC-frame-journal-slow-frames.json | 532.429 | {"rows": 4766, "truncatedRows": 0, "above33": 2, "slowFrames": 6} |
| Tools/Artifacts/Save709/CodexSave709PlayerSaveC-frame-journal-slow-frames.json | 1811.471 | {"rows": 12275, "truncatedRows": 0, "above33": 56, "slowFrames": 693} |
| Tools/Artifacts/Save709/CodexSave709PlayerShinaC-frame-journal-slow-frames.json | 440.898 | {"rows": 4738, "truncatedRows": 1, "above33": 8, "slowFrames": 39} |
| Tools/Artifacts/Save709/CodexSave709PlayerStateReadC-frame-journal-slow-frames.json | 1820.613 | {"rows": 5452, "truncatedRows": 0, "above33": 59, "slowFrames": 710} |
| Tools/Artifacts/Save709/CodexSave709PlayerStateWriteC-frame-journal-slow-frames.json | 1809.858 | {"rows": 5539, "truncatedRows": 0, "above33": 52, "slowFrames": 672} |
| Tools/Artifacts/Save709/CodexSave709PlayerTitleC-frame-journal-slow-frames.json | 93.218 | {"rows": 4816, "truncatedRows": 1, "above33": 2, "slowFrames": 8} |
| Tools/Artifacts/Save709/CodexSave709PlayerVNC-frame-journal-slow-frames.json | 1879.560 | {"rows": 14074, "truncatedRows": 0, "above33": 58, "slowFrames": 684} |

## FB-075: Save734 canonical Title to populated listing and unchanged thumbnail guard (open)

**Where:** Every complete measured734player journal row over16.67ms;LOGO/Title/Save and terminal diagnostic costs retained. Mixed setup/active/diagnostic intervals,not native or representative active performance acceptance.

**Likely cause:** Existing cold setup/render/readback/transition and terminal diagnostic work;per-frame fields retained. Native readiness/active cost attribution remains open.

**Likely solution:** Preserve the complete authored publication while resolving load integration;then measure and remove attributable preparation/readback/dispatch stalls. Hard33ms/2s readiness remain open.

Registered failures: `39a335edcf884fb601596472`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save734/playerA-slow-frames.json | 95.781 | {"rows": 1596, "truncatedRows": 1, "slowFrames": 4, "above33": 2} |

## FB-076: Save735 guarded Title-load menu with opaque header-only thumbnails (open)

**Where:** Every complete measured735player journal row over16.67ms; mixed setup/active intervals, no representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication and diagnostic work;per-frame values retained, active attribution incomplete.

**Likely solution:** Resolve load integration then preserve authored atomic publication while removing attributable setup/render/readback stalls;2sreadiness/hard33ms remain open.

Registered failures: `502adc22db75bef61ce8e9c7`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save735/playerA-slow-frames.json | 153.628 | {"rows": 1185, "truncatedRows": 0, "slowFrames": 8, "above33": 3} |

## FB-077: Save736 guarded canonical Title-load CodexLoad736RejectA (open)

**Where:** Every complete measured736journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `152586f0cd319391bf3c047b`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save736/CodexLoad736RejectA-slow-frames.json | 100.262 | {"rows": 1615, "truncatedRows": 1, "slowFrames": 4, "above33": 2} |

## FB-078: Save736 guarded canonical Title-load CodexLoad736PlayerA (open)

**Where:** Every complete measured736journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `1526258056cf6912b5b73107`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save736/CodexLoad736PlayerA-slow-frames.json | 93.261 | {"rows": 1511, "truncatedRows": 0, "slowFrames": 5, "above33": 1} |

## FB-079: Save736 guarded canonical Title-load CodexLoad736PlayerB (open)

**Where:** Every complete measured736journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `696f33ace7aa099c5c52d927`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save736/CodexLoad736PlayerB-slow-frames.json | 133.552 | {"rows": 1635, "truncatedRows": 1, "slowFrames": 5, "above33": 2} |

## FB-080: Save736 guarded canonical Title-load CodexLoad736PlayerC (open)

**Where:** Every complete measured736journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `c9e7aff9b370af178b6a8814`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save736/CodexLoad736PlayerC-slow-frames.json | 92.308 | {"rows": 1528, "truncatedRows": 0, "slowFrames": 7, "above33": 2} |

## FB-081: Save736 guarded canonical Title-load CodexLoad736RejectB (open)

**Where:** Every complete measured736journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `838a8c3333bb3898e6d96534`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save736/CodexLoad736RejectB-slow-frames.json | 95.107 | {"rows": 1505, "truncatedRows": 1, "slowFrames": 12, "above33": 1} |

## FB-082: Save737 guarded canonical Title-load CodexLoad737PlayerA (open)

**Where:** Every complete measured737journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `bc7d421ce9a0f0c7c193564c`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save737/CodexLoad737PlayerA-slow-frames.json | 88.953 | {"rows": 1605, "truncatedRows": 0, "slowFrames": 4, "above33": 2} |

## FB-083: Save738 guarded canonical Title-load CodexLoad738PlayerA (open)

**Where:** Every complete measured738journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `14c6699cf552de39f4979df3`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save738/CodexLoad738PlayerA-slow-frames.json | 179.133 | {"rows": 1752, "truncatedRows": 0, "slowFrames": 5, "above33": 2} |

## FB-084: Save739 guarded canonical Title-load CodexLoad739PlayerA (open)

**Where:** Every complete measured739journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `3b1a79472b48795ba6775a22`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save739/CodexLoad739PlayerA-slow-frames.json | 97.875 | {"rows": 1647, "truncatedRows": 0, "slowFrames": 7, "above33": 3} |

## FB-085: Save740 guarded canonical Title-load CodexLoad740PlayerA (open)

**Where:** Every complete measured740journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `d4bbe87df0ff13c6d3accf31`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save740/CodexLoad740PlayerA-slow-frames.json | 89.121 | {"rows": 1764, "truncatedRows": 0, "slowFrames": 5, "above33": 2} |

## FB-086: Save742 guarded canonical Title-load CodexLoad742PlayerA (open)

**Where:** Every complete measured742journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `3e90e5f4b0115a626033e707`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save742/CodexLoad742PlayerA-slow-frames.json | 113.665 | {"rows": 1372, "truncatedRows": 0, "slowFrames": 5, "above33": 2} |

## FB-087: Save744 guarded canonical Title-load CodexLoad744PlayerA (open)

**Where:** Every complete measured744journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `40a9133ac5d5657946a2b957`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save744/CodexLoad744PlayerA-slow-frames.json | 164.425 | {"rows": 1747, "truncatedRows": 0, "slowFrames": 6, "above33": 3} |

## FB-088: Save745 guarded canonical Title-load CodexLoad745PlayerA (open)

**Where:** Every complete measured745journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `1ef12c196e5d700c6f94cb58`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save745/CodexLoad745PlayerA-slow-frames.json | 102.221 | {"rows": 1793, "truncatedRows": 0, "slowFrames": 5, "above33": 2} |

## FB-089: Save746 guarded canonical Title-load CodexLoad746PlayerA (open)

**Where:** Every complete measured746journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `e57bb1a715590a237e6f1704`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save746/CodexLoad746PlayerA-slow-frames.json | 184.405 | {"rows": 1912, "truncatedRows": 0, "slowFrames": 7, "above33": 3} |

## FB-090: Save750 guarded canonical Title-load CodexLoad750PlayerA (open)

**Where:** Every complete measured750journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `29591cae06268da4ac8c9d02`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save750/CodexLoad750PlayerA-slow-frames.json | 144.359 | {"rows": 1794, "truncatedRows": 0, "slowFrames": 7, "above33": 3} |

## FB-091: Save753 guarded canonical Title-load CodexLoad753PlayerA (open)

**Where:** Every complete measured753journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `982c58dc28f6af503d8385b4`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save753/CodexLoad753PlayerA-slow-frames.json | 105.012 | {"rows": 1804, "truncatedRows": 0, "slowFrames": 8, "above33": 2} |

## FB-092: Save757 guarded canonical Title-load CodexLoad757PlayerA (open)

**Where:** Every complete measured757journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `0bfef1670c8570026589f873`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save757/CodexLoad757PlayerA-slow-frames.json | 136.621 | {"rows": 1724, "truncatedRows": 0, "slowFrames": 7, "above33": 3} |

## FB-093: Save759 guarded canonical Title-load CodexLoad759PlayerA (open)

**Where:** Every complete measured759journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `4a65e8f9ebdd550fea9a176f`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save759/CodexLoad759PlayerA-slow-frames.json | 96.577 | {"rows": 1651, "truncatedRows": 0, "slowFrames": 4, "above33": 3} |

## FB-094: Save762 guarded canonical Title-load CodexLoad762PlayerA (open)

**Where:** Every complete measured762journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `6254784444d9af3522511ed5`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save762/CodexLoad762PlayerA-slow-frames.json | 106.969 | {"rows": 1523, "truncatedRows": 0, "slowFrames": 10, "above33": 3} |

## FB-095: Save764 guarded canonical Title-load CodexLoad764PlayerA (open)

**Where:** Every complete measured764journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `47b1ed98f941b70a41b3cc9c`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save764/CodexLoad764PlayerA-slow-frames.json | 100.314 | {"rows": 1721, "truncatedRows": 0, "slowFrames": 4, "above33": 2} |

## FB-096: Save767 guarded canonical Title-load CodexLoad767PlayerA (open)

**Where:** Every complete measured767journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `63088c718155ea6855f9ac4b`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save767/CodexLoad767PlayerA-slow-frames.json | 104.601 | {"rows": 1376, "truncatedRows": 1, "slowFrames": 7, "above33": 2} |

## FB-097: Save768 guarded canonical Title-load CodexLoad768PlayerA (open)

**Where:** Every complete measured768journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `e99bb4d6a8643e8478b4f6f4`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save768/CodexLoad768PlayerA-slow-frames.json | 94.133 | {"rows": 1461, "truncatedRows": 0, "slowFrames": 7, "above33": 3} |

## FB-098: Save790 guarded canonical Title-load CodexLoad790PlayerA (open)

**Where:** Every complete measured790journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `c3486d9a74a57241658c8bbf`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save790/CodexLoad790PlayerA-slow-frames.json | 143.167 | {"rows": 1774, "truncatedRows": 0, "slowFrames": 5, "above33": 3} |

## FB-099: Save796 guarded canonical Title-load CodexLoad796PlayerA (open)

**Where:** Every complete measured790journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `8bba928053e752f595edf3d7`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save796/CodexLoad796PlayerA-slow-frames.json | 102.063 | {"rows": 1465, "truncatedRows": 0, "slowFrames": 5, "above33": 2} |

## FB-100: Save810 guarded canonical Title-load CodexLoad810PlayerA (open)

**Where:** Every complete measured790journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `f22276775cd0d95b2decf642`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save810/CodexLoad810PlayerA-slow-frames.json | 108.743 | {"rows": 1924, "truncatedRows": 0, "slowFrames": 6, "above33": 3} |

## FB-101: Save814 guarded canonical Title-load CodexLoad814PlayerA (open)

**Where:** Every complete measured790journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `3adc793a6be7502b40a64aaa`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save814/CodexLoad814PlayerA-slow-frames.json | 102.631 | {"rows": 1413, "truncatedRows": 0, "slowFrames": 8, "above33": 3} |

## FB-102: Save818 guarded canonical Title-load CodexLoad818PlayerA (open)

**Where:** Every complete measured790journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `8060a1e4df339b61e5193cfa`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save818/CodexLoad818PlayerA-slow-frames.json | 104.512 | {"rows": 1441, "truncatedRows": 0, "slowFrames": 8, "above33": 3} |

## FB-103: Save828 first private native framebuffer Map/Town (open)

**Where:** Headless native-owned selectedMap/Town complete private passes including first capture/readback/copy/Present; synthetic caller, no Unity/native visual/ordinary interaction or representative gameplay performance acceptance.

**Likely cause:** First-use private composition/readback/CPU frame copy and native Present; phase attribution remains incomplete.

**Likely solution:** Reuse safely prepared immutable data and remove measured loading/readback/compose stalls while preserving complete native state and presentation ordering;2s/33ms gates remain.

Registered failures: `c5c29c223a9c42b96f168cf3`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save828/headless-frame-budget-A.json | 72.208 | {"complete": 8, "slow": 2, "above33": 2} |

## FB-104: Save828 guarded canonical Title-load CodexLoad828PlayerA (open)

**Where:** Every complete measured790journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `1f487f964daeaceffa5875ba`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save828/CodexLoad828PlayerA-slow-frames.json | 103.120 | {"rows": 1756, "truncatedRows": 0, "slowFrames": 5, "above33": 2} |

## FB-105: Save828 actual private first Town native framebuffer (open)

**Where:** Actual Unity828private canonical Town passes inside the Title1A1diagnostic; complete first native composition/readback/clone/Present included. Distinct from outer FB104and constructor14.1s;no representative-gameplay/native/2s/33ms acceptance.

**Likely cause:** First private device composition/GPU synchronization/readback/frame copy/Present; individual attribution unproved.

**Likely solution:** Reuse safely prepared immutable resources and reduce measured first-use GPU/readback cost while retaining native state/order/complete atomic output;2s/hard33ms remain open.

Registered failures: `e05dfa3a6dd6553f8b8621ba`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save828/actual-private-frame-budget-A.json | 65.052 | {"complete": 25, "slow": 1, "above33": 1} |

## FB-106: Save829 actual private first-frame and ordinary day action (open)

**Where:** All emitted private complete samples;every>16.67msretained by source. Firstreadback+ordinaryaction include nativecapture/copy/Present. Denominator unknown where not emitted;not gameplay/native/2s/33msacceptance.

**Likely cause:** Private first-use GPU/readback/copy and publication;action and first-frame phases remain separate.

**Likely solution:** Reduce measured construction/first-use/readback stalls while preserving native input/state/timing/completepublication;2s/hard33msopen.

Registered failures: `608c8a732db8aab519ba00e3`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save829/actual-private-frame-budget-A.json | 69.527 | {"groups": [{"scope": "Firstprivateframe", "logged": 29, "total": 29, "slow": 1}, {"scope": "Ordinaryone-dayaction", "logged": 65, "total": null, "slow": 0}], "above33": 1} |

## FB-107: Save829 guarded canonical Title-load CodexLoad829PlayerA (open)

**Where:** Every complete measured790journal row over16.67ms; setup/active/terminaldiagnostic intervals retained,not representative gameplay/native performance acceptance.

**Likely cause:** Existing cold setup/render/publication/input and terminaldiagnostic costs;individual attribution incomplete.

**Likely solution:** Resolve complete load restoration,then remove attributable setup/readback/render stalls while preserving native atomic publication;2s/hard33ms remain gates.

Registered failures: `1d8c85219bd004032c3c3169`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save829/CodexLoad829PlayerA-slow-frames.json | 92.993 | {"rows": 1526, "truncatedRows": 0, "slowFrames": 8, "above33": 2} |

## FB-108: Save829 headless first-frame and day action (open)

**Where:** Complete private native host passes;first capture/readback/copy/Present included. Synthetic caller;no Unity/native/representative gameplay performance acceptance.

**Likely cause:** Cold composition/GPU synchronization/readback/copy and setup/host scheduling;individual attribution remains unproved.

**Likely solution:** Remove attributable cold/load/readback stalls while preserving authored state,clocks,input,atomic publication and ordering;2s/33ms gates remain.

Registered failures: `651ef040474f496f5340461d`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save830/Save829 headless first-frame and day action-budget-A.json | 73.564 | {"complete": 915, "retained": 75, "slow": 2, "above33": 2, "partial": 0} |

## FB-109: Save830 headless first-frame and day action (open)

**Where:** Complete private native host passes;first capture/readback/copy/Present included. Synthetic caller;no Unity/native/representative gameplay performance acceptance.

**Likely cause:** Cold composition/GPU synchronization/readback/copy and setup/host scheduling;individual attribution remains unproved.

**Likely solution:** Remove attributable cold/load/readback stalls while preserving authored state,clocks,input,atomic publication and ordering;2s/33ms gates remain.

Registered failures: `a1ab305d8667d06b865caf7d`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save830/Save830 headless first-frame and day action-budget-A.json | 61.400 | {"complete": 1872, "retained": 75, "slow": 2, "above33": 2, "partial": 0} |

## FB-110: Save830 actual private first-frame and settled day action (open)

**Where:** Actual Title/private Town complete host passes inside diagnostic,first frame and settled ordinary action. All >16.67ms retained;first64/final only for fast action rows. Distinct from outer journal;not representative native/gameplay acceptance.

**Likely cause:** Cold composition/GPU synchronization/readback/copy and setup/host scheduling;individual attribution remains unproved.

**Likely solution:** Remove attributable cold/load/readback stalls while preserving authored state,clocks,input,atomic publication and ordering;2s/33ms gates remain.

Registered failures: `6c1614c76e7a1ed900339271`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save830/Save830 actual private first-frame and settled day action-budget-A.json | 68.353 | {"complete": 2515, "retained": 95, "slow": 1, "above33": 1, "partial": 0} |

## FB-111: Save830 outer Unity frame journal (open)

**Where:** Every complete outer player journal row over16.67ms;setup/active/terminal diagnostic intervals. Not representative gameplay or native performance acceptance.

**Likely cause:** Cold composition/GPU synchronization/readback/copy and setup/host scheduling;individual attribution remains unproved.

**Likely solution:** Remove attributable cold/load/readback stalls while preserving authored state,clocks,input,atomic publication and ordering;2s/33ms gates remain.

Registered failures: `3d088eca8fdbb1d4ea151b32`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save830/Save830 outer Unity frame journal-budget-A.json | 90.746 | {"complete": 1541, "retained": 7, "slow": 7, "above33": 2, "partial": 0} |

## FB-112: Save831 headless GameSession and default private day action (open)

**Where:** Complete measured private first-frame and action host passes;syntheticcaller. Forced one-instruction preflight loop was not individually timed;its performance coverage is explicitly unknown,not silently accepted. Not native/Unity/representativegameplay performance acceptance.

**Likely cause:** Cold composition/GPU synchronization/readback/copy and setup/host scheduling;individual attribution remains unproved.

**Likely solution:** Remove attributable cold/load/readback stalls while preserving authored state,clocks,input,atomic publication and ordering;2s/33ms gates remain.

Registered failures: `c6fe052c729b50a0055bb431`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save831/Save831 headless GameSession and default private day action-budget-A.json | 65.330 | {"complete": 3714, "retained": 141, "slow": 2, "above33": 2, "partial": 0} |

## FB-113: Save831 actual private first-frame and settled day action (open)

**Where:** Actual Title/private Town complete host passes inside diagnostic,first frame and settled ordinary action. All >16.67ms retained;first64/final only for fast action rows. Distinct from outer journal;not representative native/gameplay acceptance.

**Likely cause:** Cold composition/GPU synchronization/readback/copy and setup/host scheduling;individual attribution remains unproved.

**Likely solution:** Remove attributable cold/load/readback stalls while preserving authored state,clocks,input,atomic publication and ordering;2s/33ms gates remain.

Registered failures: `1e637f989daf57a911c1c131`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save831/Save831 actual private first-frame and settled day action-budget-A.json | 59.678 | {"complete": 2468, "retained": 95, "slow": 1, "above33": 1, "partial": 0} |

## FB-114: Save831 outer Unity frame journal (open)

**Where:** Every complete outer player journal row over16.67ms;setup/active/terminal diagnostic intervals. Not representative gameplay or native performance acceptance.

**Likely cause:** Cold composition/GPU synchronization/readback/copy and setup/host scheduling;individual attribution remains unproved.

**Likely solution:** Remove attributable cold/load/readback stalls while preserving authored state,clocks,input,atomic publication and ordering;2s/33ms gates remain.

Registered failures: `b010f4b410ca8d5d08dc92d2`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save831/Save831 outer Unity frame journal-budget-A.json | 93.124 | {"complete": 1873, "retained": 5, "slow": 5, "above33": 2, "partial": 1} |

## FB-115: Save832 measured headless graph and budget passes (open)

**Where:** Complete measured first-frame/action/forced-budget passes;synthetic caller. Failed832owned probe costs not exported and remain explicit unknown;never inferred from passed833 or default case. No native/Unity/representativegameplay performance acceptance.

**Likely cause:** Cold composition/GPU synchronization/readback/copy and setup/host scheduling;individual attribution remains unproved.

**Likely solution:** Remove attributable cold/load/readback stalls while preserving authored state,clocks,input,atomic publication and ordering;2s/33ms gates remain.

Registered failures: `8a866555adb4acf3e8a87040`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save833/Save832 measured headless graph and budget passes-budget-A.json | 80.011 | {"complete": 1906, "retained": 71, "slow": 1, "above33": 1, "partial": 0} |

## FB-116: Save833 measured headless graph and budget passes (open)

**Where:** Complete measured first-frame/action/forced-budget passes;synthetic caller. Failed832owned probe costs not exported and remain explicit unknown;never inferred from passed833 or default case. No native/Unity/representativegameplay performance acceptance.

**Likely cause:** Cold composition/GPU synchronization/readback/copy and setup/host scheduling;individual attribution remains unproved.

**Likely solution:** Remove attributable cold/load/readback stalls while preserving authored state,clocks,input,atomic publication and ordering;2s/33ms gates remain.

Registered failures: `2d65fc9d95ebf57e52a4b985`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save833/Save833 measured headless graph and budget passes-budget-A.json | 70.047 | {"complete": 3620, "retained": 142, "slow": 3, "above33": 2, "partial": 0} |

## FB-117: Save833 actual private first-frame and settled day action (open)

**Where:** Actual Title/private Town complete host passes inside diagnostic,first frame and settled ordinary action. All >16.67ms retained;first64/final only for fast action rows. Distinct from outer journal;not representative native/gameplay acceptance.

**Likely cause:** Cold composition/GPU synchronization/readback/copy and setup/host scheduling;individual attribution remains unproved.

**Likely solution:** Remove attributable cold/load/readback stalls while preserving authored state,clocks,input,atomic publication and ordering;2s/33ms gates remain.

Registered failures: `f85a67aabb4e98fffd280efc`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save833/Save833 actual private first-frame and settled day action-budget-A.json | 69.304 | {"complete": 2534, "retained": 93, "slow": 1, "above33": 1, "partial": 0} |

## FB-118: Save833 outer Unity frame journal (open)

**Where:** Every complete outer player journal row over16.67ms;setup/active/terminal diagnostic intervals. Not representative gameplay or native performance acceptance.

**Likely cause:** Cold composition/GPU synchronization/readback/copy and setup/host scheduling;individual attribution remains unproved.

**Likely solution:** Remove attributable cold/load/readback stalls while preserving authored state,clocks,input,atomic publication and ordering;2s/33ms gates remain.

Registered failures: `b3e7e2cb83487fd72ade264c`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save833/Save833 outer Unity frame journal-budget-A.json | 100.653 | {"complete": 1700, "retained": 6, "slow": 6, "above33": 2, "partial": 0} |

## FB-119: Save834 headless complete passes (open)

**Where:** Measured genuineTown syntheticcaller first/action/budget passes;allslow retained. Not native/Unity/representativegameplay acceptance.

**Likely cause:** Cold setup/native GPU synchronization/readback/upload and host scheduling;individual attribution remains incomplete.

**Likely solution:** Remove attributable costs while preserving native state/order/atomic presentation;2s/33ms gates remain.

Registered failures: `4f03a58702f62ca8d4055d32`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save834/Save834 headless complete passes-budget-A.json | 71.079 | {"complete": 4352, "slow": 2, "above33": 2, "partial": 0} |

## FB-120: Save834 old Title journal (open)

**Where:** Old Title setup/load/pause/retirement journal;long blocked handover includes private construction,not representative gameplay or2sreadiness.

**Likely cause:** Cold setup/native GPU synchronization/readback/upload and host scheduling;individual attribution remains incomplete.

**Likely solution:** Remove attributable costs while preserving native state/order/atomic presentation;2s/33ms gates remain.

Registered failures: `eac18fb37e15b0a546b4828b`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save834/Save834 old Title journal-budget-A.json | 15251.439 | {"complete": 1792, "slow": 14, "above33": 3, "partial": 0} |

## FB-121: Save834 restored Unity Update journal (open)

**Where:** Actual restored GameSession ordinary Unity Update/input/day/transition/settled output,including native capture/upload/publication. Not native/wholegame/performance acceptance.

**Likely cause:** Cold setup/native GPU synchronization/readback/upload and host scheduling;individual attribution remains incomplete.

**Likely solution:** Remove attributable costs while preserving native state/order/atomic presentation;2s/33ms gates remain.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save834/Save834 restored Unity Update journal-budget-A.json | 22.395 | {"complete": 1674, "slow": 3, "above33": 0, "partial": 0} |

## FB-122: CodexLoad835InputPlayerA private precommit probe (open)

**Where:** Actual guarded native first-frame candidate passes before replacement;GPU readback/Unity upload included. All >16.67ms exported;not wholegame/native/performance acceptance.

**Likely cause:** Cold setup/native GPU synchronization/readback/upload and host scheduling;individual attribution remains incomplete.

**Likely solution:** Remove attributable costs while preserving native state/order/atomic presentation;2s/33ms gates remain.

Registered failures: `cda34f298e54ad867e8b7ecc`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save835/CodexLoad835InputPlayerA private precommit probe-budget-A.json | 54.802 | {"complete": 36, "slow": 1, "above33": 1, "partial": 0} |

## FB-123: CodexLoad835InputPlayerA oldTitle (open)

**Where:** Every complete measured journal row;oldTitle includes blocked loading/setup. Failurecase newconsumer is deliberately disabled and has zero activeframes. Not2s/native/wholegame performance acceptance.

**Likely cause:** Cold setup/native GPU synchronization/readback/upload and host scheduling;individual attribution remains incomplete.

**Likely solution:** Remove attributable costs while preserving native state/order/atomic presentation;2s/33ms gates remain.

Registered failures: `d498accd177867171abe6f83`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save835/CodexLoad835InputPlayerA oldTitle-budget-A.json | 14798.574 | {"complete": 1668, "slow": 6, "above33": 3, "partial": 0} |

## FB-124: CodexLoad835InputPlayerA restoredUpdate (open)

**Where:** Every complete measured journal row;oldTitle includes blocked loading/setup. Failurecase newconsumer is deliberately disabled and has zero activeframes. Not2s/native/wholegame performance acceptance.

**Likely cause:** Cold setup/native GPU synchronization/readback/upload and host scheduling;individual attribution remains incomplete.

**Likely solution:** Remove attributable costs while preserving native state/order/atomic presentation;2s/33ms gates remain.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save835/CodexLoad835InputPlayerA restoredUpdate-budget-A.json | 18.685 | {"complete": 1651, "slow": 2, "above33": 0, "partial": 0} |

## FB-125: CodexLoad835FailurePlayerA private precommit probe (open)

**Where:** Actual guarded native first-frame candidate passes before replacement;GPU readback/Unity upload included. All >16.67ms exported;not wholegame/native/performance acceptance.

**Likely cause:** Cold setup/native GPU synchronization/readback/upload and host scheduling;individual attribution remains incomplete.

**Likely solution:** Remove attributable costs while preserving native state/order/atomic presentation;2s/33ms gates remain.

Registered failures: `3c286ecce2ce3ee3d3da0f9b`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save835/CodexLoad835FailurePlayerA private precommit probe-budget-A.json | 45.479 | {"complete": 35, "slow": 1, "above33": 1, "partial": 0} |

## FB-126: CodexLoad835FailurePlayerA oldTitle (open)

**Where:** Every complete measured journal row;oldTitle includes blocked loading/setup. Failurecase newconsumer is deliberately disabled and has zero activeframes. Not2s/native/wholegame performance acceptance.

**Likely cause:** Cold setup/native GPU synchronization/readback/upload and host scheduling;individual attribution remains incomplete.

**Likely solution:** Remove attributable costs while preserving native state/order/atomic presentation;2s/33ms gates remain.

Registered failures: `2fd15e794c499cefa39741f4`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save835/CodexLoad835FailurePlayerA oldTitle-budget-A.json | 15479.333 | {"complete": 1566, "slow": 9, "above33": 3, "partial": 0} |

## FB-127: CodexLoad835FailurePlayerA restoredUpdate (open)

**Where:** Every complete measured journal row;oldTitle includes blocked loading/setup. Failurecase newconsumer is deliberately disabled and has zero activeframes. Not2s/native/wholegame performance acceptance.

**Likely cause:** Cold setup/native GPU synchronization/readback/upload and host scheduling;individual attribution remains incomplete.

**Likely solution:** Remove attributable costs while preserving native state/order/atomic presentation;2s/33ms gates remain.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save835/CodexLoad835FailurePlayerA restoredUpdate-budget-A.json | 0.000 | {"complete": 0, "slow": 0, "above33": 0, "partial": 0} |

## FB-128: CodexLoad836LegacyPlayerA oldTitle (open)

**Where:** Every complete journal row; oldTitle includes startup/loading. Legacy case deliberately stalls in LOGO modal and owned-process termination may leave a partial final row. All partial rows retained as unknown, not complete-frame proofs. Not 2s/native/whole-game acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `ff50af2d06643cb81257525d`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save836/CodexLoad836LegacyPlayerA oldTitle-budget-A.json | 118.047 | {"complete": 25861, "slow": 3, "above33": 1, "partial": 1} |

## FB-129: CodexLoad836ManualPlayerA private precommit probe (open)

**Where:** Complete private first-frame candidate passes, including native readback/Unity upload, before old-session replacement. Not native/whole-game performance acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `2b32896ff3d37a2c59aeea56`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save836/CodexLoad836ManualPlayerA private precommit probe-budget-A.json | 72.963 | {"complete": 36, "slow": 1, "above33": 1, "partial": 0} |

## FB-130: CodexLoad836ManualPlayerA oldTitle (open)

**Where:** Every complete journal row; oldTitle includes startup/loading. Legacy case deliberately stalls in LOGO modal and owned-process termination may leave a partial final row. All partial rows retained as unknown, not complete-frame proofs. Not 2s/native/whole-game acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `528758d337396367a4fed52d`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save836/CodexLoad836ManualPlayerA oldTitle-budget-A.json | 14770.899 | {"complete": 4445, "slow": 20, "above33": 4, "partial": 0} |

## FB-131: CodexLoad836ManualPlayerA restoredUpdate (open)

**Where:** Every complete journal row; oldTitle includes startup/loading. Legacy case deliberately stalls in LOGO modal and owned-process termination may leave a partial final row. All partial rows retained as unknown, not complete-frame proofs. Not 2s/native/whole-game acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save836/CodexLoad836ManualPlayerA restoredUpdate-budget-A.json | 19.017 | {"complete": 1826, "slow": 2, "above33": 0, "partial": 0} |

## FB-132: Save837 headless complete passes (open)

**Where:** Measured genuine Map/Town synthetic-caller preparation/first frame/action/budget passes;all slow retained. Not native/Unity/whole-game performance acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `a97ecb049a562674028b2664`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save838/retained837/Save837 headless complete passes-budget-A.json | 42.004 | {"complete": 1696, "slow": 2, "above33": 2, "partial": 0} |

## FB-133: CodexLoad837MapPlayerA private precommit probe (open)

**Where:** Complete private candidate passes before verified replacement, including native readback/Unity upload. Setup costs remain unaccepted.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `cd0cfd2cfc1ff0423073fba5`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save838/retained837/CodexLoad837MapPlayerA private precommit probe-budget-A.json | 75.784 | {"complete": 11, "slow": 1, "above33": 1, "partial": 0} |

## FB-134: CodexLoad837MapPlayerA oldTitle (open)

**Where:** Every complete measured row. oldTitle includes loading/setup. Failed837terminal font pass is not a complete frame;missing terminal cost is unknown. Partial rows retained as unknown. No2s/native/whole-game acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `8f82dae6ef706f0c28f28467`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save838/retained837/CodexLoad837MapPlayerA oldTitle-budget-A.json | 14838.023 | {"complete": 4369, "slow": 22, "above33": 4, "partial": 0} |

## FB-135: CodexLoad837MapPlayerA restoredUpdate (open)

**Where:** Every complete measured row. oldTitle includes loading/setup. Failed837terminal font pass is not a complete frame;missing terminal cost is unknown. Partial rows retained as unknown. No2s/native/whole-game acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save838/retained837/CodexLoad837MapPlayerA restoredUpdate-budget-A.json | 11.519 | {"complete": 1, "slow": 0, "above33": 0, "partial": 0} |

## FB-136: Save838 retained headless complete passes (open)

**Where:** Every exported complete first/action/budget pass from this frozen build. Failed actions remain failed.838Mapfirst/action measurements were lost before exception export and remain explicitly unknown;not reconstructed from other runs. Diagnostic managed selector observation/poll scheduling is not native/Unity/performance acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `9eb69b1284cdae9a88325b18`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save849/BudgetA/Save838 retained headless complete passes-budget-A.json | 79.745 | {"complete": 1781, "slow": 1, "above33": 1, "partial": 0} |

## FB-137: Save839 retained headless complete passes (open)

**Where:** Every exported complete first/action/budget pass from this frozen build. Failed actions remain failed.838Mapfirst/action measurements were lost before exception export and remain explicitly unknown;not reconstructed from other runs. Diagnostic managed selector observation/poll scheduling is not native/Unity/performance acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `75492f872e8e64577b8e8a80`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save849/BudgetA/Save839 retained headless complete passes-budget-A.json | 83.632 | {"complete": 1857, "slow": 2, "above33": 2, "partial": 0} |

## FB-138: Save840 retained headless complete passes (open)

**Where:** Every exported complete first/action/budget pass from this frozen build. Failed actions remain failed.838Mapfirst/action measurements were lost before exception export and remain explicitly unknown;not reconstructed from other runs. Diagnostic managed selector observation/poll scheduling is not native/Unity/performance acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `8be66be71e1e8b30e69da645`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save849/BudgetA/Save840 retained headless complete passes-budget-A.json | 77.329 | {"complete": 1825, "slow": 2, "above33": 2, "partial": 0} |

## FB-139: Save841 retained headless complete passes (open)

**Where:** Every exported complete first/action/budget pass from this frozen build. Failed actions remain failed.838Mapfirst/action measurements were lost before exception export and remain explicitly unknown;not reconstructed from other runs. Diagnostic managed selector observation/poll scheduling is not native/Unity/performance acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `603399a58dc2ee5c2a690a4f`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save849/BudgetA/Save841 retained headless complete passes-budget-A.json | 76.944 | {"complete": 1727, "slow": 2, "above33": 2, "partial": 0} |

## FB-140: Save843 retained headless complete passes (open)

**Where:** Every exported complete first/action/budget pass from this frozen build. Failed actions remain failed.838Mapfirst/action measurements were lost before exception export and remain explicitly unknown;not reconstructed from other runs. Diagnostic managed selector observation/poll scheduling is not native/Unity/performance acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `fe418c74431ec6ff2bd11ed6`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save849/BudgetA/Save843 retained headless complete passes-budget-A.json | 65.195 | {"complete": 1800, "slow": 1, "above33": 1, "partial": 0} |

## FB-141: Save844 retained headless complete passes (open)

**Where:** Every exported complete first/action/budget pass from this frozen build. Failed actions remain failed.838Mapfirst/action measurements were lost before exception export and remain explicitly unknown;not reconstructed from other runs. Diagnostic managed selector observation/poll scheduling is not native/Unity/performance acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `a5b2ac8c4d5ae1b916baea1f`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save849/BudgetA/Save844 retained headless complete passes-budget-A.json | 50.770 | {"complete": 2146, "slow": 1, "above33": 1, "partial": 0} |

## FB-142: Save845 retained headless complete passes (open)

**Where:** Every exported complete first/action/budget pass from this frozen build. Failed actions remain failed.838Mapfirst/action measurements were lost before exception export and remain explicitly unknown;not reconstructed from other runs. Diagnostic managed selector observation/poll scheduling is not native/Unity/performance acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `4af905ac777927fa8302ecb2`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save849/BudgetA/Save845 retained headless complete passes-budget-A.json | 52.520 | {"complete": 2728, "slow": 1, "above33": 1, "partial": 0} |

## FB-143: Save846 retained headless complete passes (open)

**Where:** Every exported complete first/action/budget pass from this frozen build. Failed actions remain failed.838Mapfirst/action measurements were lost before exception export and remain explicitly unknown;not reconstructed from other runs. Diagnostic managed selector observation/poll scheduling is not native/Unity/performance acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `3d468963027de8d42de41f1c`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save849/BudgetA/Save846 retained headless complete passes-budget-A.json | 46.101 | {"complete": 3721, "slow": 2, "above33": 1, "partial": 0} |

## FB-144: Save847 retained headless complete passes (open)

**Where:** Every exported complete first/action/budget pass from this frozen build. Failed actions remain failed.838Mapfirst/action measurements were lost before exception export and remain explicitly unknown;not reconstructed from other runs. Diagnostic managed selector observation/poll scheduling is not native/Unity/performance acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `03e37babd859185f4edcdb15`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save849/BudgetA/Save847 retained headless complete passes-budget-A.json | 50.212 | {"complete": 3755, "slow": 3, "above33": 2, "partial": 0} |

## FB-145: Save848 retained headless complete passes (open)

**Where:** Every exported complete first/action/budget pass from this frozen build. Failed actions remain failed.838Mapfirst/action measurements were lost before exception export and remain explicitly unknown;not reconstructed from other runs. Diagnostic managed selector observation/poll scheduling is not native/Unity/performance acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `66944a79a414570e0d832280`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save849/BudgetA/Save848 retained headless complete passes-budget-A.json | 121.140 | {"complete": 3230, "slow": 4, "above33": 3, "partial": 0} |

## FB-146: Save849 retained headless complete passes (open)

**Where:** Every exported complete first/action/budget pass from this frozen build. Failed actions remain failed.838Mapfirst/action measurements were lost before exception export and remain explicitly unknown;not reconstructed from other runs. Diagnostic managed selector observation/poll scheduling is not native/Unity/performance acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `6edb7e34e818ac1b2e7a48c0`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save849/BudgetA/Save849 retained headless complete passes-budget-A.json | 83.680 | {"complete": 4907, "slow": 4, "above33": 4, "partial": 0} |

## FB-147: CodexLoad849MapPlayerA private precommit probe (open)

**Where:** Complete private candidate passes before verified replacement;native readback/Unity upload included. Setup/loading2s acceptance remains open.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `374cfba86738e2de63401794`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save849/BudgetA/CodexLoad849MapPlayerA private precommit probe-budget-A.json | 72.229 | {"complete": 11, "slow": 1, "above33": 1, "partial": 0} |

## FB-148: CodexLoad849MapPlayerA oldTitle (open)

**Where:** Every complete measured row;oldTitle includes construction/loading. RestoredUpdate includes full native/Unity action publication. Partial rows remain unknown. Not native/whole-game/2s/C3 acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `5a3777257e02848094cb2576`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save849/BudgetA/CodexLoad849MapPlayerA oldTitle-budget-A.json | 51544.695 | {"complete": 4979, "slow": 20, "above33": 5, "partial": 0} |

## FB-149: CodexLoad849MapPlayerA restoredUpdate (open)

**Where:** Every complete measured row;oldTitle includes construction/loading. RestoredUpdate includes full native/Unity action publication. Partial rows remain unknown. Not native/whole-game/2s/C3 acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `21ff0fc4902b99f55b2d429f`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save849/BudgetA/CodexLoad849MapPlayerA restoredUpdate-budget-A.json | 124.014 | {"complete": 2708, "slow": 4, "above33": 1, "partial": 0} |

## FB-150: CodexLoad849TownPlayerA private precommit probe (open)

**Where:** Complete private candidate passes before verified replacement;native readback/Unity upload included. Setup/loading2s acceptance remains open.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `bb5e52d00ba79ea4f7336435`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save849/BudgetA/CodexLoad849TownPlayerA private precommit probe-budget-A.json | 75.284 | {"complete": 36, "slow": 1, "above33": 1, "partial": 0} |

## FB-151: CodexLoad849TownPlayerA oldTitle (open)

**Where:** Every complete measured row;oldTitle includes construction/loading. RestoredUpdate includes full native/Unity action publication. Partial rows remain unknown. Not native/whole-game/2s/C3 acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `11e60ec0acc98ee137042f89`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save849/BudgetA/CodexLoad849TownPlayerA oldTitle-budget-A.json | 51383.432 | {"complete": 3791, "slow": 23, "above33": 5, "partial": 0} |

## FB-152: CodexLoad849TownPlayerA restoredUpdate (open)

**Where:** Every complete measured row;oldTitle includes construction/loading. RestoredUpdate includes full native/Unity action publication. Partial rows remain unknown. Not native/whole-game/2s/C3 acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save849/BudgetA/CodexLoad849TownPlayerA restoredUpdate-budget-A.json | 19.211 | {"complete": 1642, "slow": 2, "above33": 0, "partial": 0} |

## FB-153: Save850 retained headless complete passes (open)

**Where:** Every exported complete first/action/budget pass from this frozen build. Failed actions remain failed.838Mapfirst/action measurements were lost before exception export and remain explicitly unknown;not reconstructed from other runs. Diagnostic managed selector observation/poll scheduling is not native/Unity/performance acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `5e1dde076bd739443fa1f194`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save853/BudgetA/Save850 retained headless complete passes-budget-A.json | 120.902 | {"complete": 3494, "slow": 3, "above33": 3, "partial": 0} |

## FB-154: Save852 retained headless complete passes (open)

**Where:** Every exported complete first/action/budget pass from this frozen build. Failed actions remain failed.838Mapfirst/action measurements were lost before exception export and remain explicitly unknown;not reconstructed from other runs. Diagnostic managed selector observation/poll scheduling is not native/Unity/performance acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `3a8608c709290625d0eda695`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save853/BudgetA/Save852 retained headless complete passes-budget-A.json | 72.814 | {"complete": 3389, "slow": 3, "above33": 3, "partial": 0} |

## FB-155: Save853 retained headless complete passes (open)

**Where:** Every exported complete first/action/budget pass from this frozen build. Failed actions remain failed.838Mapfirst/action measurements were lost before exception export and remain explicitly unknown;not reconstructed from other runs. Diagnostic managed selector observation/poll scheduling is not native/Unity/performance acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `151c83f4a7c3b8a9fb6d336b`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save853/BudgetA/Save853 retained headless complete passes-budget-A.json | 64.775 | {"complete": 5476, "slow": 3, "above33": 3, "partial": 0} |

## FB-156: CodexLoad853MapPlayerA private precommit probe (open)

**Where:** Complete private candidate passes before verified replacement;native readback/Unity upload included. Setup/loading2s acceptance remains open.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `4beec65e6ce1b1aa70a8b0ab`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save853/BudgetA/CodexLoad853MapPlayerA private precommit probe-budget-A.json | 82.920 | {"complete": 12, "slow": 1, "above33": 1, "partial": 0} |

## FB-157: CodexLoad853MapPlayerA oldTitle (open)

**Where:** Every complete measured row;oldTitle includes construction/loading. RestoredUpdate includes full native/Unity action publication. Partial rows remain unknown. Not native/whole-game/2s/C3 acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `c50b92e7b164c1f172fc106c`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save853/BudgetA/CodexLoad853MapPlayerA oldTitle-budget-A.json | 52762.528 | {"complete": 3462, "slow": 18, "above33": 5, "partial": 0} |

## FB-158: CodexLoad853MapPlayerA restoredUpdate (open)

**Where:** Every complete measured row;oldTitle includes construction/loading. RestoredUpdate includes full native/Unity action publication. Partial rows remain unknown. Not native/whole-game/2s/C3 acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save853/BudgetA/CodexLoad853MapPlayerA restoredUpdate-budget-A.json | 25.545 | {"complete": 2946, "slow": 4, "above33": 0, "partial": 0} |

## FB-159: CodexLoad853TownPlayerA private precommit probe (open)

**Where:** Complete private candidate passes before verified replacement;native readback/Unity upload included. Setup/loading2s acceptance remains open.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `6cd832c1ac7145b50f62ac00`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save853/BudgetA/CodexLoad853TownPlayerA private precommit probe-budget-A.json | 64.505 | {"complete": 36, "slow": 1, "above33": 1, "partial": 0} |

## FB-160: CodexLoad853TownPlayerA oldTitle (open)

**Where:** Every complete measured row;oldTitle includes construction/loading. RestoredUpdate includes full native/Unity action publication. Partial rows remain unknown. Not native/whole-game/2s/C3 acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `6d360fc750c99b834cd356c9`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save853/BudgetA/CodexLoad853TownPlayerA oldTitle-budget-A.json | 48621.648 | {"complete": 4406, "slow": 19, "above33": 4, "partial": 0} |

## FB-161: CodexLoad853TownPlayerA restoredUpdate (open)

**Where:** Every complete measured row;oldTitle includes construction/loading. RestoredUpdate includes full native/Unity action publication. Partial rows remain unknown. Not native/whole-game/2s/C3 acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save853/BudgetA/CodexLoad853TownPlayerA restoredUpdate-budget-A.json | 25.370 | {"complete": 1745, "slow": 3, "above33": 0, "partial": 0} |

## FB-162: Save861 retained headless complete passes (open)

**Where:** Every exported complete first/action/budget pass from this frozen build. Failed actions remain failed.855compilefailure and856–860source-initstops occurred before ordinary-frame sampling;861failedaction retained complete samples. Historical838lost samples remain unknown,not reconstructed. Diagnostic managed selector observation/poll scheduling is not native/Unity/performance acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `3dcd822c3a88a6d65e37c4e9`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save862/BudgetA/Save861 retained headless complete passes-budget-A.json | 61.212 | {"complete": 1711, "slow": 2, "above33": 1, "partial": 0} |

## FB-163: Save862 retained headless complete passes (open)

**Where:** Every exported complete first/action/budget pass from this frozen build. Failed actions remain failed.855compilefailure and856–860source-initstops occurred before ordinary-frame sampling;861failedaction retained complete samples. Historical838lost samples remain unknown,not reconstructed. Diagnostic managed selector observation/poll scheduling is not native/Unity/performance acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `c16181530e37219afc4f357d`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save862/BudgetA/Save862 retained headless complete passes-budget-A.json | 74.172 | {"complete": 5458, "slow": 5, "above33": 4, "partial": 0} |

## FB-164: CodexLoad862FieldPlayerA private precommit probe (open)

**Where:** Complete private candidate passes before verified replacement;native readback/Unity upload included. Setup/loading2s acceptance remains open.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `23c6e072890b5c9418f3b031`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save862/BudgetA/CodexLoad862FieldPlayerA private precommit probe-budget-A.json | 64.420 | {"complete": 36, "slow": 1, "above33": 1, "partial": 0} |

## FB-165: CodexLoad862FieldPlayerA oldTitle (open)

**Where:** Every complete measured row;oldTitle includes construction/loading. RestoredUpdate includes full native/Unity action publication. Partial rows remain unknown. Not native/whole-game/2s/C3 acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `8b2a9e329e32640da795b1d1`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save862/BudgetA/CodexLoad862FieldPlayerA oldTitle-budget-A.json | 55964.610 | {"complete": 5150, "slow": 24, "above33": 4, "partial": 0} |

## FB-166: CodexLoad862FieldPlayerA restoredUpdate (open)

**Where:** Every complete measured row;oldTitle includes construction/loading. RestoredUpdate includes full native/Unity action publication. Partial rows remain unknown. Not native/whole-game/2s/C3 acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save862/BudgetA/CodexLoad862FieldPlayerA restoredUpdate-budget-A.json | 24.954 | {"complete": 3247, "slow": 3, "above33": 0, "partial": 0} |

## FB-167: CodexLoad862MapPlayerA private precommit probe (open)

**Where:** Complete private candidate passes before verified replacement;native readback/Unity upload included. Setup/loading2s acceptance remains open.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `59cb0597f16465db3379d5e3`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save862/BudgetA/CodexLoad862MapPlayerA private precommit probe-budget-A.json | 69.921 | {"complete": 12, "slow": 1, "above33": 1, "partial": 0} |

## FB-168: CodexLoad862MapPlayerA oldTitle (open)

**Where:** Every complete measured row;oldTitle includes construction/loading. RestoredUpdate includes full native/Unity action publication. Partial rows remain unknown. Not native/whole-game/2s/C3 acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `6d4437140f5d9bced176073a`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save862/BudgetA/CodexLoad862MapPlayerA oldTitle-budget-A.json | 54037.760 | {"complete": 3362, "slow": 20, "above33": 5, "partial": 0} |

## FB-169: CodexLoad862MapPlayerA restoredUpdate (open)

**Where:** Every complete measured row;oldTitle includes construction/loading. RestoredUpdate includes full native/Unity action publication. Partial rows remain unknown. Not native/whole-game/2s/C3 acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save862/BudgetA/CodexLoad862MapPlayerA restoredUpdate-budget-A.json | 22.622 | {"complete": 2761, "slow": 3, "above33": 0, "partial": 0} |

## FB-170: CodexLoad862TownPlayerA private precommit probe (open)

**Where:** Complete private candidate passes before verified replacement;native readback/Unity upload included. Setup/loading2s acceptance remains open.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `0611095a0b57261c36861756`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save862/BudgetA/CodexLoad862TownPlayerA private precommit probe-budget-A.json | 60.643 | {"complete": 35, "slow": 1, "above33": 1, "partial": 0} |

## FB-171: CodexLoad862TownPlayerA oldTitle (open)

**Where:** Every complete measured row;oldTitle includes construction/loading. RestoredUpdate includes full native/Unity action publication. Partial rows remain unknown. Not native/whole-game/2s/C3 acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

Registered failures: `9900620981212fb6a404d2d3`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save862/BudgetA/CodexLoad862TownPlayerA oldTitle-budget-A.json | 50365.251 | {"complete": 4840, "slow": 22, "above33": 4, "partial": 0} |

## FB-172: CodexLoad862TownPlayerA restoredUpdate (open)

**Where:** Every complete measured row;oldTitle includes construction/loading. RestoredUpdate includes full native/Unity action publication. Partial rows remain unknown. Not native/whole-game/2s/C3 acceptance.

**Likely cause:** Cold initialization, native GPU synchronization/readback/upload and host scheduling; individual attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving state, order and complete presentation; 2s/33ms acceptance remains open.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save862/BudgetA/CodexLoad862TownPlayerA restoredUpdate-budget-A.json | 18.211 | {"complete": 1588, "slow": 1, "above33": 0, "partial": 0} |

## FB-173: Save863 retained headless complete passes (open)

**Where:** Every exported complete first/action/budget pass, including failed864first-frame samples. Pixel/readback diagnostic where enabled; no native/Unity/physical/2s acceptance.866oracle failure and867built-only produced no ordinary pass samples.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

Registered failures: `2c35d4d14b7fff93d68911cf`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/Save863 retained headless complete passes-budget-A.json | 62.415 | {"complete": 53, "slow": 2, "above33": 1, "partial": 0} |

## FB-174: Save863 pixel diagnostic captures (open)

**Where:** Explicit diagnostic GPU readback/hash/region check cost, not a representative active game frame; may overlap containing frame measurement. Samples are not globally disjoint.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/Save863 pixel diagnostic captures-budget-A.json | 6.958 | {"complete": 3, "slow": 0, "above33": 0, "partial": 0} |

## FB-175: Save864 retained headless complete passes (open)

**Where:** Every exported complete first/action/budget pass, including failed864first-frame samples. Pixel/readback diagnostic where enabled; no native/Unity/physical/2s acceptance.866oracle failure and867built-only produced no ordinary pass samples.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

Registered failures: `39f1aac51012267284b91755`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/Save864 retained headless complete passes-budget-A.json | 63.639 | {"complete": 5, "slow": 2, "above33": 1, "partial": 0} |

## FB-176: Save865 retained headless complete passes (open)

**Where:** Every exported complete first/action/budget pass, including failed864first-frame samples. Pixel/readback diagnostic where enabled; no native/Unity/physical/2s acceptance.866oracle failure and867built-only produced no ordinary pass samples.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

Registered failures: `b35ec3c57568a3d4a8fa2791`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/Save865 retained headless complete passes-budget-A.json | 81.029 | {"complete": 57, "slow": 2, "above33": 1, "partial": 0} |

## FB-177: Save865 pixel diagnostic captures (open)

**Where:** Explicit diagnostic GPU readback/hash/region check cost, not a representative active game frame; may overlap containing frame measurement. Samples are not globally disjoint.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/Save865 pixel diagnostic captures-budget-A.json | 12.993 | {"complete": 3, "slow": 0, "above33": 0, "partial": 0} |

## FB-178: Save868 retained headless complete passes (open)

**Where:** Every exported complete first/action/budget pass, including failed864first-frame samples. Pixel/readback diagnostic where enabled; no native/Unity/physical/2s acceptance.866oracle failure and867built-only produced no ordinary pass samples.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

Registered failures: `079fd8bc226acaafe39091ab`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/Save868 retained headless complete passes-budget-A.json | 64.718 | {"complete": 5121, "slow": 6, "above33": 4, "partial": 0} |

## FB-179: Save868 pixel diagnostic captures (open)

**Where:** Explicit diagnostic GPU readback/hash/region check cost, not a representative active game frame; may overlap containing frame measurement. Samples are not globally disjoint.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/Save868 pixel diagnostic captures-budget-A.json | 12.258 | {"complete": 3, "slow": 0, "above33": 0, "partial": 0} |

## FB-180: CodexLoad863FieldReproA private precommit probe (open)

**Where:** Complete private candidate passes before verified replacement; cold setup/native readback/upload. Loading/2s remains unaccepted.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

Registered failures: `6994b428b94dd0acd26cb505`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/CodexLoad863FieldReproA private precommit probe-budget-A.json | 69.947 | {"complete": 34, "slow": 2, "above33": 2, "partial": 0} |

## FB-181: CodexLoad863FieldReproA pixel diagnostic captures (open)

**Where:** Explicit GPU readback/hash/region diagnostic cost. Overlaps diagnostic Update frame; not a normal active workload or native parity.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

Registered failures: `a051b36fa1c6edd43872fb23`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/CodexLoad863FieldReproA pixel diagnostic captures-budget-A.json | 77.483 | {"complete": 3, "slow": 3, "above33": 1, "partial": 0} |

## FB-182: CodexLoad863FieldReproA oldTitle (open)

**Where:** All complete measured rows. OldTitle includes construction/loading. Pixel diagnostic workload with explicit readback; not normal active performance acceptance. Partial rows remain unknown; native/wholegame/2s/C3 open.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

Registered failures: `17d58bde34df1a3ae94f0bf3`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/CodexLoad863FieldReproA oldTitle-budget-A.json | 64112.847 | {"complete": 4484, "slow": 24, "above33": 5, "partial": 0} |

## FB-183: CodexLoad863FieldReproA restoredUpdate (open)

**Where:** All complete measured rows. OldTitle includes construction/loading. Pixel diagnostic workload with explicit readback; not normal active performance acceptance. Partial rows remain unknown; native/wholegame/2s/C3 open.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

Registered failures: `65af9479688bc0e78e1a6fa0`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/CodexLoad863FieldReproA restoredUpdate-budget-A.json | 90.730 | {"complete": 2363, "slow": 5, "above33": 2, "partial": 0} |

## FB-184: CodexLoad869FieldPixelsA private precommit probe (open)

**Where:** Complete private candidate passes before verified replacement; cold setup/native readback/upload. Loading/2s remains unaccepted.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

Registered failures: `b571488ba731d3c05e5e2ad9`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/CodexLoad869FieldPixelsA private precommit probe-budget-A.json | 84.271 | {"complete": 37, "slow": 1, "above33": 1, "partial": 0} |

## FB-185: CodexLoad869FieldPixelsA pixel diagnostic captures (open)

**Where:** Explicit GPU readback/hash/region diagnostic cost. Overlaps diagnostic Update frame; not a normal active workload or native parity.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/CodexLoad869FieldPixelsA pixel diagnostic captures-budget-A.json | 30.639 | {"complete": 3, "slow": 3, "above33": 0, "partial": 0} |

## FB-186: CodexLoad869FieldPixelsA oldTitle (open)

**Where:** All complete measured rows. OldTitle includes construction/loading. Pixel diagnostic workload with explicit readback; not normal active performance acceptance. Partial rows remain unknown; native/wholegame/2s/C3 open.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

Registered failures: `aeb5cd4e87a121d376626f8b`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/CodexLoad869FieldPixelsA oldTitle-budget-A.json | 56721.059 | {"complete": 4623, "slow": 16, "above33": 3, "partial": 0} |

## FB-187: CodexLoad869FieldPixelsA restoredUpdate (open)

**Where:** All complete measured rows. OldTitle includes construction/loading. Pixel diagnostic workload with explicit readback; not normal active performance acceptance. Partial rows remain unknown; native/wholegame/2s/C3 open.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

Registered failures: `df750beca18f72c09d775883`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/CodexLoad869FieldPixelsA restoredUpdate-budget-A.json | 39.610 | {"complete": 2972, "slow": 3, "above33": 1, "partial": 0} |

## FB-188: CodexLoad869FieldPlayerA private precommit probe (open)

**Where:** Complete private candidate passes before verified replacement; cold setup/native readback/upload. Loading/2s remains unaccepted.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

Registered failures: `8807e39b77df29f9d60fd9e9`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/CodexLoad869FieldPlayerA private precommit probe-budget-A.json | 58.630 | {"complete": 36, "slow": 1, "above33": 1, "partial": 0} |

## FB-189: CodexLoad869FieldPlayerA oldTitle (open)

**Where:** All complete measured rows. OldTitle includes construction/loading. Normal active complete publication/action, without diagnostic readbacks. Partial rows remain unknown; native/wholegame/2s/C3 open.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

Registered failures: `0c21c2e0578898690e986a49`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/CodexLoad869FieldPlayerA oldTitle-budget-A.json | 69227.049 | {"complete": 3023, "slow": 19, "above33": 4, "partial": 0} |

## FB-190: CodexLoad869FieldPlayerA restoredUpdate (open)

**Where:** All complete measured rows. OldTitle includes construction/loading. Normal active complete publication/action, without diagnostic readbacks. Partial rows remain unknown; native/wholegame/2s/C3 open.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/CodexLoad869FieldPlayerA restoredUpdate-budget-A.json | 16.171 | {"complete": 2989, "slow": 0, "above33": 0, "partial": 0} |

## FB-191: CodexLoad869MapPlayerA private precommit probe (open)

**Where:** Complete private candidate passes before verified replacement; cold setup/native readback/upload. Loading/2s remains unaccepted.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

Registered failures: `a1c2960740966e33c0cef3aa`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/CodexLoad869MapPlayerA private precommit probe-budget-A.json | 66.877 | {"complete": 12, "slow": 1, "above33": 1, "partial": 0} |

## FB-192: CodexLoad869MapPlayerA oldTitle (open)

**Where:** All complete measured rows. OldTitle includes construction/loading. Normal active complete publication/action, without diagnostic readbacks. Partial rows remain unknown; native/wholegame/2s/C3 open.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

Registered failures: `e1890d04f751c1b58eff5b28`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/CodexLoad869MapPlayerA oldTitle-budget-A.json | 52505.287 | {"complete": 3983, "slow": 21, "above33": 4, "partial": 0} |

## FB-193: CodexLoad869MapPlayerA restoredUpdate (open)

**Where:** All complete measured rows. OldTitle includes construction/loading. Normal active complete publication/action, without diagnostic readbacks. Partial rows remain unknown; native/wholegame/2s/C3 open.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/CodexLoad869MapPlayerA restoredUpdate-budget-A.json | 24.223 | {"complete": 2615, "slow": 4, "above33": 0, "partial": 0} |

## FB-194: CodexLoad869TownPlayerA private precommit probe (open)

**Where:** Complete private candidate passes before verified replacement; cold setup/native readback/upload. Loading/2s remains unaccepted.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

Registered failures: `71ebfd0af7bdb4612d855149`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/CodexLoad869TownPlayerA private precommit probe-budget-A.json | 63.265 | {"complete": 32, "slow": 1, "above33": 1, "partial": 0} |

## FB-195: CodexLoad869TownPlayerA oldTitle (open)

**Where:** All complete measured rows. OldTitle includes construction/loading. Normal active complete publication/action, without diagnostic readbacks. Partial rows remain unknown; native/wholegame/2s/C3 open.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

Registered failures: `e3fe326f4e6d4efa42d61a05`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/CodexLoad869TownPlayerA oldTitle-budget-A.json | 52072.912 | {"complete": 4213, "slow": 17, "above33": 3, "partial": 0} |

## FB-196: CodexLoad869TownPlayerA restoredUpdate (open)

**Where:** All complete measured rows. OldTitle includes construction/loading. Normal active complete publication/action, without diagnostic readbacks. Partial rows remain unknown; native/wholegame/2s/C3 open.

**Likely cause:** Cold preparation/graphics synchronization and diagnostic readback where enabled; individual cost attribution remains incomplete.

**Likely solution:** Remove attributable cost while preserving complete state/presentation/order. Diagnostic capture is explicit and absent from normal active profile.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save869/BudgetA/CodexLoad869TownPlayerA restoredUpdate-budget-A.json | 29.779 | {"complete": 1652, "slow": 3, "above33": 0, "partial": 0} |

## FB-197: Save871 retained headless complete passes (open)

**Where:** All exported complete first/action/budget passes,including failed871zero complete passes.872–874purefixture failures occurred before ordinary execution;no frame samples invented. Headless diagnostic GPU/managed scheduling is not native/Unity/gameplay/performance acceptance.

**Likely cause:** Cold preparation/graphics synchronization/readback and host scheduling;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing state/order/complete presentation.2s/native/wholegame performance remain open.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save875/BudgetA/Save871 retained headless complete passes-budget-A.json | 0.000 | {"complete": 0, "slow": 0, "above33": 0, "partial": 0} |

## FB-198: Save875 retained headless complete passes (open)

**Where:** All exported complete first/action/budget passes,including failed871zero complete passes.872–874purefixture failures occurred before ordinary execution;no frame samples invented. Headless diagnostic GPU/managed scheduling is not native/Unity/gameplay/performance acceptance.

**Likely cause:** Cold preparation/graphics synchronization/readback and host scheduling;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing state/order/complete presentation.2s/native/wholegame performance remain open.

Registered failures: `8861aca97b71abde37b549b3`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save875/BudgetA/Save875 retained headless complete passes-budget-A.json | 51.594 | {"complete": 7808, "slow": 6, "above33": 5, "partial": 0} |

## FB-199: Save875 intermediate pixel diagnostic captures (open)

**Where:** Explicit diagnostic readback/hash cost,possibly overlapping a containing frame;not a representative normal active frame.

**Likely cause:** Cold preparation/graphics synchronization/readback and host scheduling;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing state/order/complete presentation.2s/native/wholegame performance remain open.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save875/BudgetA/Save875 intermediate pixel diagnostic captures-budget-A.json | 10.367 | {"complete": 3, "slow": 0, "above33": 0, "partial": 0} |

## FB-200: CodexLoad875WorkshopPlayerA private precommit probe (open)

**Where:** Complete private candidate passes before replacement,cold/readback/upload included;not normal active/2s acceptance.

**Likely cause:** Cold preparation/graphics synchronization/readback and host scheduling;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing state/order/complete presentation.2s/native/wholegame performance remain open.

Registered failures: `70ab0fb7f617f2b1b43b3e47`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save875/BudgetA/CodexLoad875WorkshopPlayerA private precommit probe-budget-A.json | 47.363 | {"complete": 37, "slow": 1, "above33": 1, "partial": 0} |

## FB-201: CodexLoad875WorkshopPlayerA oldTitle (open)

**Where:** Every complete measured row. OldTitle includes setup/construction/loading;restoredUpdate is ordinary complete native/Unity publication/action without added diagnostic readbacks. Partial rows remain unknown;not native/wholegame/2s/C3 acceptance.

**Likely cause:** Cold preparation/graphics synchronization/readback and host scheduling;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing state/order/complete presentation.2s/native/wholegame performance remain open.

Registered failures: `d68e909e088a0476cc6959c5`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save875/BudgetA/CodexLoad875WorkshopPlayerA oldTitle-budget-A.json | 59405.910 | {"complete": 4029, "slow": 17, "above33": 5, "partial": 0} |

## FB-202: CodexLoad875WorkshopPlayerA restoredUpdate (open)

**Where:** Every complete measured row. OldTitle includes setup/construction/loading;restoredUpdate is ordinary complete native/Unity publication/action without added diagnostic readbacks. Partial rows remain unknown;not native/wholegame/2s/C3 acceptance.

**Likely cause:** Cold preparation/graphics synchronization/readback and host scheduling;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing state/order/complete presentation.2s/native/wholegame performance remain open.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save875/BudgetA/CodexLoad875WorkshopPlayerA restoredUpdate-budget-A.json | 20.874 | {"complete": 1822, "slow": 1, "above33": 0, "partial": 0} |

## FB-203: CodexLoad875FieldPlayerA private precommit probe (open)

**Where:** Complete private candidate passes before replacement,cold/readback/upload included;not normal active/2s acceptance.

**Likely cause:** Cold preparation/graphics synchronization/readback and host scheduling;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing state/order/complete presentation.2s/native/wholegame performance remain open.

Registered failures: `1d8b32fe7eebb6a04fce991a`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save875/BudgetA/CodexLoad875FieldPlayerA private precommit probe-budget-A.json | 48.884 | {"complete": 37, "slow": 1, "above33": 1, "partial": 0} |

## FB-204: CodexLoad875FieldPlayerA oldTitle (open)

**Where:** Every complete measured row. OldTitle includes setup/construction/loading;restoredUpdate is ordinary complete native/Unity publication/action without added diagnostic readbacks. Partial rows remain unknown;not native/wholegame/2s/C3 acceptance.

**Likely cause:** Cold preparation/graphics synchronization/readback and host scheduling;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing state/order/complete presentation.2s/native/wholegame performance remain open.

Registered failures: `f73d4e9ceebe11ca5f5406dc`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save875/BudgetA/CodexLoad875FieldPlayerA oldTitle-budget-A.json | 70236.868 | {"complete": 3029, "slow": 17, "above33": 4, "partial": 0} |

## FB-205: CodexLoad875FieldPlayerA restoredUpdate (open)

**Where:** Every complete measured row. OldTitle includes setup/construction/loading;restoredUpdate is ordinary complete native/Unity publication/action without added diagnostic readbacks. Partial rows remain unknown;not native/wholegame/2s/C3 acceptance.

**Likely cause:** Cold preparation/graphics synchronization/readback and host scheduling;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing state/order/complete presentation.2s/native/wholegame performance remain open.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save875/BudgetA/CodexLoad875FieldPlayerA restoredUpdate-budget-A.json | 23.355 | {"complete": 2754, "slow": 2, "above33": 0, "partial": 0} |

## FB-206: CodexLoad875MapPlayerA private precommit probe (open)

**Where:** Complete private candidate passes before replacement,cold/readback/upload included;not normal active/2s acceptance.

**Likely cause:** Cold preparation/graphics synchronization/readback and host scheduling;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing state/order/complete presentation.2s/native/wholegame performance remain open.

Registered failures: `0af1a03138030605d29759ab`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save875/BudgetA/CodexLoad875MapPlayerA private precommit probe-budget-A.json | 47.544 | {"complete": 13, "slow": 1, "above33": 1, "partial": 0} |

## FB-207: CodexLoad875MapPlayerA oldTitle (open)

**Where:** Every complete measured row. OldTitle includes setup/construction/loading;restoredUpdate is ordinary complete native/Unity publication/action without added diagnostic readbacks. Partial rows remain unknown;not native/wholegame/2s/C3 acceptance.

**Likely cause:** Cold preparation/graphics synchronization/readback and host scheduling;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing state/order/complete presentation.2s/native/wholegame performance remain open.

Registered failures: `9f5e5f71512cb8d170336e19`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save875/BudgetA/CodexLoad875MapPlayerA oldTitle-budget-A.json | 59229.993 | {"complete": 3999, "slow": 17, "above33": 4, "partial": 0} |

## FB-208: CodexLoad875MapPlayerA restoredUpdate (open)

**Where:** Every complete measured row. OldTitle includes setup/construction/loading;restoredUpdate is ordinary complete native/Unity publication/action without added diagnostic readbacks. Partial rows remain unknown;not native/wholegame/2s/C3 acceptance.

**Likely cause:** Cold preparation/graphics synchronization/readback and host scheduling;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing state/order/complete presentation.2s/native/wholegame performance remain open.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save875/BudgetA/CodexLoad875MapPlayerA restoredUpdate-budget-A.json | 17.781 | {"complete": 2274, "slow": 1, "above33": 0, "partial": 0} |

## FB-209: CodexLoad875TownPlayerA private precommit probe (open)

**Where:** Complete private candidate passes before replacement,cold/readback/upload included;not normal active/2s acceptance.

**Likely cause:** Cold preparation/graphics synchronization/readback and host scheduling;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing state/order/complete presentation.2s/native/wholegame performance remain open.

Registered failures: `e1dc965a3bcc123049b6ac06`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save875/BudgetA/CodexLoad875TownPlayerA private precommit probe-budget-A.json | 42.128 | {"complete": 36, "slow": 1, "above33": 1, "partial": 0} |

## FB-210: CodexLoad875TownPlayerA oldTitle (open)

**Where:** Every complete measured row. OldTitle includes setup/construction/loading;restoredUpdate is ordinary complete native/Unity publication/action without added diagnostic readbacks. Partial rows remain unknown;not native/wholegame/2s/C3 acceptance.

**Likely cause:** Cold preparation/graphics synchronization/readback and host scheduling;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing state/order/complete presentation.2s/native/wholegame performance remain open.

Registered failures: `e41ab64006d23d799ceea7b8`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save875/BudgetA/CodexLoad875TownPlayerA oldTitle-budget-A.json | 60154.879 | {"complete": 3563, "slow": 20, "above33": 5, "partial": 0} |

## FB-211: CodexLoad875TownPlayerA restoredUpdate (open)

**Where:** Every complete measured row. OldTitle includes setup/construction/loading;restoredUpdate is ordinary complete native/Unity publication/action without added diagnostic readbacks. Partial rows remain unknown;not native/wholegame/2s/C3 acceptance.

**Likely cause:** Cold preparation/graphics synchronization/readback and host scheduling;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing state/order/complete presentation.2s/native/wholegame performance remain open.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save875/BudgetA/CodexLoad875TownPlayerA restoredUpdate-budget-A.json | 17.395 | {"complete": 1323, "slow": 1, "above33": 0, "partial": 0} |

## FB-212: Save888 retained private complete passes (open)

**Where:** All exported complete first/action/budget passes in shared regression run. Private diagnostic readback/cold setup included;not normal Unity active/native/wholegame/2s acceptance.

**Likely cause:** Private cold preparation/readback and managed/GPU scheduling;individual attribution incomplete.

**Likely solution:** Reduce attributable preparation/readback/scheduling cost while preserving owner/state/order;normal gameplay and2s require separate evidence.

Registered failures: `95d0f2d9efed60beae26e19e`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save890/BudgetA/Save888 retained private complete passes-budget.json | 72.171 | {"complete": 7668, "slow": 6, "above33": 5, "partial": 0} |

## FB-213: Save888 intermediate pixel diagnostics (open)

**Where:** Explicit diagnostic readback/hash cost;may overlap containing complete frames;not representative normal active gameplay.

**Likely cause:** Private cold preparation/readback and managed/GPU scheduling;individual attribution incomplete.

**Likely solution:** Reduce attributable preparation/readback/scheduling cost while preserving owner/state/order;normal gameplay and2s require separate evidence.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save890/BudgetA/Save888 intermediate pixel diagnostics-budget.json | 10.924 | {"complete": 3, "slow": 0, "above33": 0, "partial": 0} |

## FB-214: Unity890 Title construction journal (open)

**Where:** All complete old Title/native load diagnostic journal rows,including setup/private reconstruction. Zero ordinary restored story frames. Partial rows remain unknown;not story active/native/2s/C3 acceptance.

**Likely cause:** Private cold preparation/readback and managed/GPU scheduling;individual attribution incomplete.

**Likely solution:** Reduce attributable preparation/readback/scheduling cost while preserving owner/state/order;normal gameplay and2s require separate evidence.

Registered failures: `9219bdbc7196c8e00041623c`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save890/BudgetA/Unity890 Title construction journal-budget.json | 126.214 | {"complete": 4293, "slow": 11, "above33": 5, "partial": 0} |

## FB-215: Unity891 Title construction journal (open)

**Where:** All complete measured old Title/native listing journal rows. Private construction is synchronous and ends at the deliberate pre1A1guard;no ordinary restored story frame or normal story performance acceptance. Unemitted final failing observer pass has no per-frame measurement;total run67.73s includes launch/setup/UI/construction/retirement,not a load-readiness timer. Partial rows remain unknown.

**Likely cause:** Title/cold diagnostic readbacks and managed/GPU scheduling;individual attribution incomplete.

**Likely solution:** Reduce attributable complete-frame/preparation costs without altering state/order/presentation. 2s/native/wholegame/C3 acceptance remains open.

Registered failures: `4a3270266c1470d0393d3921`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save891/BudgetA/complete-journal-A.json | 100.019 | {"complete": 3655, "slow": 24, "above33": 5, "partial": 0} |

## FB-216: Save892 retained complete private probes (open)

**Where:** Every exported measured complete first/action/budget pass;initial64plusallslow samples retained by producers. Private diagnostic GPU/readback/cold/managed/host scheduling scope,includingfailedruns. Not normal Unity active/native/wholegame/2s/C3 acceptance. Synthetic host tests provide no rendering timings. Agent storyframes are generated black before readback,never protectedscene captures.

**Likely cause:** Cold first-frame work/readbacks,private diagnostic scheduling and host/GPU costs;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing VM/input/owner/order/complete publication;normal active and2s/native performance remain separate gates.

Registered failures: `d07d992e86cd857b58a1dd7a`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save892/BudgetA/complete-probes-A.json | 70.426 | {"complete": 8198, "slow": 7, "above33": 5} |

## FB-217: Save893 retained complete private probes (open)

**Where:** Every exported measured complete first/action/budget pass;initial64plusallslow samples retained by producers. Private diagnostic GPU/readback/cold/managed/host scheduling scope,includingfailedruns. Not normal Unity active/native/wholegame/2s/C3 acceptance. Synthetic host tests provide no rendering timings. Agent storyframes are generated black before readback,never protectedscene captures.

**Likely cause:** Cold first-frame work/readbacks,private diagnostic scheduling and host/GPU costs;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing VM/input/owner/order/complete publication;normal active and2s/native performance remain separate gates.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save893/BudgetA/complete-probes-A.json | 20.805 | {"complete": 1978623, "slow": 1, "above33": 0} |

## FB-218: Save895 retained complete private probes (open)

**Where:** Every exported measured complete first/action/budget pass;initial64plusallslow samples retained by producers. Private diagnostic GPU/readback/cold/managed/host scheduling scope,includingfailedruns. Not normal Unity active/native/wholegame/2s/C3 acceptance. Synthetic host tests provide no rendering timings. Agent storyframes are generated black before readback,never protectedscene captures.

**Likely cause:** Cold first-frame work/readbacks,private diagnostic scheduling and host/GPU costs;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing VM/input/owner/order/complete publication;normal active and2s/native performance remain separate gates.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save895/BudgetA/complete-probes-A.json | 30.971 | {"complete": 70, "slow": 1, "above33": 0} |

## FB-219: Save896 retained complete private probes (open)

**Where:** Every exported measured complete first/action/budget pass;initial64plusallslow samples retained by producers. Private diagnostic GPU/readback/cold/managed/host scheduling scope,includingfailedruns. Not normal Unity active/native/wholegame/2s/C3 acceptance. Synthetic host tests provide no rendering timings. Agent storyframes are generated black before readback,never protectedscene captures.

**Likely cause:** Cold first-frame work/readbacks,private diagnostic scheduling and host/GPU costs;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing VM/input/owner/order/complete publication;normal active and2s/native performance remain separate gates.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save896/BudgetA/complete-probes-A.json | 32.082 | {"complete": 70, "slow": 2, "above33": 0} |

## FB-220: Unity896 private guarded continuation (open)

**Where:** ActualTitle private reconstructed story firstPresent/one acknowledgement/choice wait before anyreplacement. First64+allslow exported;no slow sample means the complete maximum is only bounded<=16.67ms,not equal to exported fastsamplemaximum. Generatedblackevidence before readback;not normalUnityUpdate/native/wholegame/2s/C3 acceptance.

**Likely cause:** Title/setup/diagnostic readback and native/managed scheduling;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing input/state/native waits/publication;normalactive/native/2s/C3gates separate.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save896/UnityBudgetA/Unity896 private guarded continuation-A.json | 5.212 | {"complete": 184, "slow": 0, "above33": 0, "partial": 0, "completeMaximumKnown": false} |

## FB-221: Unity896 old Title journal (open)

**Where:** All complete measured oldTitle/startup/loadlisting rows;separate from private story samples. Final deliberate pre1A1failure observer has no complete emitted oldTitle row. Total116.85sautomation includes launch/bootstrap/UI/cold preparation/continuation/retirement and isnot complete loadreadiness timing. Partial rows remain unknown.

**Likely cause:** Title/setup/diagnostic readback and native/managed scheduling;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing input/state/native waits/publication;normalactive/native/2s/C3gates separate.

Registered failures: `3873e4f553e8c2d1536773d6`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save896/UnityBudgetA/Unity896 old Title journal-A.json | 114.085 | {"complete": 3890, "slow": 12, "above33": 3, "partial": 0, "completeMaximumKnown": true} |

## FB-222: Save897 retained complete private probes (open)

**Where:** Every exported measured complete first/action/budget pass;initial64plusallslow samples retained by producers. Private diagnostic GPU/readback/cold/managed/host scheduling scope,includingfailedruns. Not normal Unity active/native/wholegame/2s/C3 acceptance. Synthetic host tests provide no rendering timings. Agent storyframes are generated black before readback,never protectedscene captures. COVERAGE GAP:storyOwned first-probe costs were measured internally but not exported;theirvalues/slowcount cannot be recovered. No complete measurement-coverage/performance claim;future harness must export observedFirst855 even on failure.

**Likely cause:** Cold first-frame work/readbacks,private diagnostic scheduling and host/GPU costs;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing VM/input/owner/order/complete publication;normal active and2s/native performance remain separate gates.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save897/BudgetA/complete-probes-A.json | 16.950 | {"complete": 617, "slow": 1, "above33": 0} |

## FB-223: Save898 retained complete private probes (open)

**Where:** Every exported measured complete first/action/budget pass;initial64plusallslow samples retained by producers. Private diagnostic GPU/readback/cold/managed/host scheduling scope,includingfailedruns. Not normal Unity active/native/wholegame/2s/C3 acceptance. Synthetic host tests provide no rendering timings. Agent storyframes are generated black before readback,never protectedscene captures. COVERAGE GAP:storyOwned first-probe costs were measured internally but not exported;theirvalues/slowcount cannot be recovered. No complete measurement-coverage/performance claim;future harness must export observedFirst855 even on failure.

**Likely cause:** Cold first-frame work/readbacks,private diagnostic scheduling and host/GPU costs;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing VM/input/owner/order/complete publication;normal active and2s/native performance remain separate gates.

Registered failures: `04c3953b50c493c50844a5f9`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save898/BudgetA/complete-probes-A.json | 83.984 | {"complete": 2465, "slow": 7, "above33": 2} |

## FB-224: Save899 retained complete private probes (open)

**Where:** Every exported measured complete first/action/budget pass;initial64plusallslow samples retained by producers. Private diagnostic GPU/readback/cold/managed/host scheduling scope,includingfailedruns. Not normal Unity active/native/wholegame/2s/C3 acceptance. Synthetic host tests provide no rendering timings. Agent storyframes are generated black before readback,never protectedscene captures.

**Likely cause:** Cold first-frame work/readbacks,private diagnostic scheduling and host/GPU costs;individual attribution incomplete.

**Likely solution:** Reduce attributable cost without changing VM/input/owner/order/complete publication;normal active and2s/native performance remain separate gates.

Registered failures: `93a52d0976d8b8e14d5118db`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save899/BudgetA/complete-probes-A.json | 69.058 | {"complete": 8332, "slow": 8, "above33": 5} |

## FB-225: CodexLoad899StoryPlayerA private precommit probe (open)

**Where:** Complete private CANONICAL_RESTORE835 candidate costs before replacement; cold/readback/upload included; diagnostic only.

**Likely cause:** Cold setup, synchronization, readback, or host scheduling; attribution is incomplete.

**Likely solution:** Reduce attributable cost while preserving complete presentation and state order; native and 2s acceptance remain open.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save899/UnityBudgetB/CodexLoad899StoryPlayerA_private_precommit_probe-budget-A.json | 6.291 | {"complete": 1, "slow": 0, "above33": 0, "partial": 0, "completeMaximumKnown": false} |

## FB-226: CodexLoad899StoryPlayerA oldTitle journal (open)

**Where:** Every complete oldTitle row; setup/construction/loading scope, not gameplay gate.

**Likely cause:** Cold setup, synchronization, readback, or host scheduling; attribution is incomplete.

**Likely solution:** Reduce attributable cost while preserving complete presentation and state order; native and 2s acceptance remain open.

Registered failures: `1d4ed190d30e949c4b24bd3e`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save899/UnityBudgetB/CodexLoad899StoryPlayerA_oldTitle_journal-budget-A.json | 52049.113 | {"complete": 4653, "slow": 23, "above33": 5, "partial": 0, "completeMaximumKnown": false} |

## FB-227: CodexLoad899StoryPlayerA restored journal (open)

**Where:** Every complete restored-update row. Normal active guarded Unity publication/action scope; all slow rows retained.

**Likely cause:** Cold setup, synchronization, readback, or host scheduling; attribution is incomplete.

**Likely solution:** Reduce attributable cost while preserving complete presentation and state order; native and 2s acceptance remain open.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save899/UnityBudgetB/CodexLoad899StoryPlayerA_restored_journal-budget-A.json | 24.332 | {"complete": 228, "slow": 1, "above33": 0, "partial": 0, "completeMaximumKnown": false} |

## FB-228: CodexLoad899WorkshopPlayerA private precommit probe (open)

**Where:** Complete private CANONICAL_RESTORE835 candidate costs before replacement; cold/readback/upload included; diagnostic only.

**Likely cause:** Cold setup, synchronization, readback, or host scheduling; attribution is incomplete.

**Likely solution:** Reduce attributable cost while preserving complete presentation and state order; native and 2s acceptance remain open.

Registered failures: `7086dfe11f866f7f59db25e5`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save899/UnityBudgetB/CodexLoad899WorkshopPlayerA_private_precommit_probe-budget-A.json | 65.492 | {"complete": 36, "slow": 1, "above33": 1, "partial": 0, "completeMaximumKnown": false} |

## FB-229: CodexLoad899WorkshopPlayerA oldTitle journal (open)

**Where:** Every complete oldTitle row; setup/construction/loading scope, not gameplay gate.

**Likely cause:** Cold setup, synchronization, readback, or host scheduling; attribution is incomplete.

**Likely solution:** Reduce attributable cost while preserving complete presentation and state order; native and 2s acceptance remain open.

Registered failures: `0733d3b2062e5d14a4aab0b5`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save899/UnityBudgetB/CodexLoad899WorkshopPlayerA_oldTitle_journal-budget-A.json | 52245.683 | {"complete": 4904, "slow": 18, "above33": 4, "partial": 0, "completeMaximumKnown": false} |

## FB-230: CodexLoad899WorkshopPlayerA restored journal (open)

**Where:** Every complete restored-update row. Normal active guarded Unity publication/action scope; all slow rows retained.

**Likely cause:** Cold setup, synchronization, readback, or host scheduling; attribution is incomplete.

**Likely solution:** Reduce attributable cost while preserving complete presentation and state order; native and 2s acceptance remain open.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save899/UnityBudgetB/CodexLoad899WorkshopPlayerA_restored_journal-budget-A.json | 16.950 | {"complete": 2317, "slow": 1, "above33": 0, "partial": 0, "completeMaximumKnown": false} |

## FB-231: CodexLoad899FieldPlayerA private precommit probe (open)

**Where:** Complete private CANONICAL_RESTORE835 candidate costs before replacement; cold/readback/upload included; diagnostic only.

**Likely cause:** Cold setup, synchronization, readback, or host scheduling; attribution is incomplete.

**Likely solution:** Reduce attributable cost while preserving complete presentation and state order; native and 2s acceptance remain open.

Registered failures: `b90d788c45f29ca5267d2993`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save899/UnityBudgetB/CodexLoad899FieldPlayerA_private_precommit_probe-budget-A.json | 67.395 | {"complete": 34, "slow": 1, "above33": 1, "partial": 0, "completeMaximumKnown": false} |

## FB-232: CodexLoad899FieldPlayerA minimap readback diagnostics (open)

**Where:** Explicit --canonical-minimap863-pixel-test captureMs costs; diagnostic GPU readback, excluded from normal active gate.

**Likely cause:** Cold setup, synchronization, readback, or host scheduling; attribution is incomplete.

**Likely solution:** Reduce attributable cost while preserving complete presentation and state order; native and 2s acceptance remain open.

Registered failures: `879b08d71c7551de709f8502`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save899/UnityBudgetB/CodexLoad899FieldPlayerA_minimap_readback_diagnostics-budget-A.json | 35.954 | {"complete": 3, "slow": 3, "above33": 1, "partial": 0, "completeMaximumKnown": false} |

## FB-233: CodexLoad899FieldPlayerA oldTitle journal (open)

**Where:** Every complete oldTitle row; setup/construction/loading scope, not gameplay gate.

**Likely cause:** Cold setup, synchronization, readback, or host scheduling; attribution is incomplete.

**Likely solution:** Reduce attributable cost while preserving complete presentation and state order; native and 2s acceptance remain open.

Registered failures: `0f84a6a2412224d155ff75cb`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save899/UnityBudgetB/CodexLoad899FieldPlayerA_oldTitle_journal-budget-A.json | 60759.963 | {"complete": 2809, "slow": 19, "above33": 4, "partial": 0, "completeMaximumKnown": false} |

## FB-234: CodexLoad899FieldPlayerA restored journal (open)

**Where:** Every complete restored-update row. FieldPlayerA includes explicit diagnostic readbacks and is excluded from normal active gate; all slow rows retained.

**Likely cause:** Cold setup, synchronization, readback, or host scheduling; attribution is incomplete.

**Likely solution:** Reduce attributable cost while preserving complete presentation and state order; native and 2s acceptance remain open.

Registered failures: `1aa6de9eabfe6137128a3f6a`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save899/UnityBudgetB/CodexLoad899FieldPlayerA_restored_journal-budget-A.json | 45.739 | {"complete": 3014, "slow": 3, "above33": 2, "partial": 0, "completeMaximumKnown": false} |

## FB-235: CodexLoad899MapPlayerA private precommit probe (open)

**Where:** Complete private CANONICAL_RESTORE835 candidate costs before replacement; cold/readback/upload included; diagnostic only.

**Likely cause:** Cold setup, synchronization, readback, or host scheduling; attribution is incomplete.

**Likely solution:** Reduce attributable cost while preserving complete presentation and state order; native and 2s acceptance remain open.

Registered failures: `677d3660e006056b94e7108b`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save899/UnityBudgetB/CodexLoad899MapPlayerA_private_precommit_probe-budget-A.json | 69.230 | {"complete": 12, "slow": 1, "above33": 1, "partial": 0, "completeMaximumKnown": false} |

## FB-236: CodexLoad899MapPlayerA oldTitle journal (open)

**Where:** Every complete oldTitle row; setup/construction/loading scope, not gameplay gate.

**Likely cause:** Cold setup, synchronization, readback, or host scheduling; attribution is incomplete.

**Likely solution:** Reduce attributable cost while preserving complete presentation and state order; native and 2s acceptance remain open.

Registered failures: `16c9f37db8d4194f2656c30f`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save899/UnityBudgetB/CodexLoad899MapPlayerA_oldTitle_journal-budget-A.json | 53176.256 | {"complete": 4263, "slow": 20, "above33": 3, "partial": 0, "completeMaximumKnown": false} |

## FB-237: CodexLoad899MapPlayerA restored journal (open)

**Where:** Every complete restored-update row. Normal active guarded Unity publication/action scope; all slow rows retained.

**Likely cause:** Cold setup, synchronization, readback, or host scheduling; attribution is incomplete.

**Likely solution:** Reduce attributable cost while preserving complete presentation and state order; native and 2s acceptance remain open.

Registered failures: `d0b3046b0ac5cc9ab8c80d10`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save899/UnityBudgetB/CodexLoad899MapPlayerA_restored_journal-budget-A.json | 39.917 | {"complete": 2820, "slow": 9, "above33": 1, "partial": 0, "completeMaximumKnown": false} |

## FB-238: CodexLoad899TownPlayerA private precommit probe (open)

**Where:** Complete private CANONICAL_RESTORE835 candidate costs before replacement; cold/readback/upload included; diagnostic only.

**Likely cause:** Cold setup, synchronization, readback, or host scheduling; attribution is incomplete.

**Likely solution:** Reduce attributable cost while preserving complete presentation and state order; native and 2s acceptance remain open.

Registered failures: `7121d6e33767da8c935af591`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save899/UnityBudgetB/CodexLoad899TownPlayerA_private_precommit_probe-budget-A.json | 67.231 | {"complete": 36, "slow": 1, "above33": 1, "partial": 0, "completeMaximumKnown": false} |

## FB-239: CodexLoad899TownPlayerA oldTitle journal (open)

**Where:** Every complete oldTitle row; setup/construction/loading scope, not gameplay gate.

**Likely cause:** Cold setup, synchronization, readback, or host scheduling; attribution is incomplete.

**Likely solution:** Reduce attributable cost while preserving complete presentation and state order; native and 2s acceptance remain open.

Registered failures: `a2241d7ab4926e237b7d931f`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save899/UnityBudgetB/CodexLoad899TownPlayerA_oldTitle_journal-budget-A.json | 51980.973 | {"complete": 3761, "slow": 20, "above33": 4, "partial": 0, "completeMaximumKnown": false} |

## FB-240: CodexLoad899TownPlayerA restored journal (open)

**Where:** Every complete restored-update row. Normal active guarded Unity publication/action scope; all slow rows retained.

**Likely cause:** Cold setup, synchronization, readback, or host scheduling; attribution is incomplete.

**Likely solution:** Reduce attributable cost while preserving complete presentation and state order; native and 2s acceptance remain open.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save899/UnityBudgetB/CodexLoad899TownPlayerA_restored_journal-budget-A.json | 18.286 | {"complete": 1454, "slow": 3, "above33": 0, "partial": 0, "completeMaximumKnown": false} |

## FB-241: CodexLoad899FieldPlayerB private precommit probe (open)

**Where:** Plain FieldB complete private candidate probe before replacement;cold/upload/readback scope,not normalactive performance.

**Likely cause:** Cold setup, synchronization, readback, or host scheduling; attribution is incomplete.

**Likely solution:** Reduce attributable cost while preserving complete presentation and state order; native and 2s acceptance remain open.

Registered failures: `f337906a559b8c89783083e0`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save899/UnityBudgetB/CodexLoad899FieldPlayerB_private_precommit_probe-budget-A.json | 69.317 | {"complete": 36, "slow": 1, "above33": 1, "partial": 0, "completeMaximumKnown": false} |

## FB-242: CodexLoad899FieldPlayerB oldTitle journal (open)

**Where:** All complete plainFieldB oldTitle/startup/loadlisting rows,separate from representative active gameplay.

**Likely cause:** Cold setup, synchronization, readback, or host scheduling; attribution is incomplete.

**Likely solution:** Reduce attributable cost while preserving complete presentation and state order; native and 2s acceptance remain open.

Registered failures: `820bce4fc66717c2b84c3a16`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save899/UnityBudgetB/CodexLoad899FieldPlayerB_oldTitle_journal-budget-A.json | 59019.061 | {"complete": 4415, "slow": 21, "above33": 3, "partial": 0, "completeMaximumKnown": false} |

## FB-243: CodexLoad899FieldPlayerB restored journal (open)

**Where:** Normal plain field mode on exact CodexLoad899A; no diagnostic minimap readbacks; complete active publication/action scope.

**Likely cause:** Cold setup, synchronization, readback, or host scheduling; attribution is incomplete.

**Likely solution:** Reduce attributable cost while preserving complete presentation and state order; native and 2s acceptance remain open.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save899/UnityBudgetB/CodexLoad899FieldPlayerB_restored_journal-budget-A.json | 31.620 | {"complete": 2692, "slow": 3, "above33": 0, "partial": 0, "completeMaximumKnown": false} |

## FB-244: Unity900 retained899MapB private-precommit (open)

**Where:** Complete private candidate passes before replacement;first64+allslow exported and total<64. Cold/upload/readback/setup;not active gameplay acceptance.

**Likely cause:** No concrete cause established for originalMapA VM33.297ms. Repeat targetVM7.841ms, no ENTERMAP nonkernel instruction>=2ms; kernel/manager/scheduling attribution unavailable.

**Likely solution:** Keep original failure and full consolidation gate open;no guessed handler prewarming or state/pacing changes. This single diagnostic repeat cannot prove normal/native performance acceptance.

Registered failures: `033ae3cba829290fc43a818d`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save900/MapTraceReviewA/private-precommit.json | 65.267 | {"count": 11, "slow": 1, "above33": 1, "partial": 0} |

## FB-245: Unity900 retained899MapB old-title (open)

**Where:** All measured oldTitle/bootstrap/load-listing/construction rows;setup/loading scope,not gameplay gate.

**Likely cause:** No concrete cause established for originalMapA VM33.297ms. Repeat targetVM7.841ms, no ENTERMAP nonkernel instruction>=2ms; kernel/manager/scheduling attribution unavailable.

**Likely solution:** Keep original failure and full consolidation gate open;no guessed handler prewarming or state/pacing changes. This single diagnostic repeat cannot prove normal/native performance acceptance.

Registered failures: `6bd8adb9643a9ea7eb30eed5`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save900/MapTraceReviewA/old-title.json | 51082.128 | {"count": 4339, "slow": 23, "above33": 3, "partial": 0} |

## FB-246: Unity900 retained899MapB restored-diagnostic (open)

**Where:** Every measured restored update with existing2ms nonkernel measurement hook;no pixel diagnostic. Functional samebinary pass. Observer overhead possible;does not erase originalMapA hardgate failure or establish normal/native acceptance.

**Likely cause:** No concrete cause established for originalMapA VM33.297ms. Repeat targetVM7.841ms, no ENTERMAP nonkernel instruction>=2ms; kernel/manager/scheduling attribution unavailable.

**Likely solution:** Keep original failure and full consolidation gate open;no guessed handler prewarming or state/pacing changes. This single diagnostic repeat cannot prove normal/native performance acceptance.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save900/MapTraceReviewA/restored-diagnostic.json | 23.799 | {"count": 2550, "slow": 4, "above33": 0, "partial": 0} |

## FB-247: Unity903 Map diagnostic private-complete-probe (open)

**Where:** Exported first64plusallslow complete private candidate passes before replacement;exact complete maximum only if allsamples exported. Cold/setup/readback scope,not active gameplay.

**Likely cause:** TargetVM10.7887ms:managed10.4663/nativeinteger0.2702/preloop0.0042;maxhandlerTOWN BF@71C8.9935ms. Separate39.08msinterval has update8.592/VM0.029/present8.559ms;outside-update portion unattributed,zeroGC. Neither observation explains original899VM33.297ms.

**Likely solution:** Retain originalfailure;use attributed owner work only for evidence-backed changes. No guessed music restart/state/wait change or claim that interval gaps are harmless. DiagnosticCPUaccounting is quantized/boundary-skewed,not scheduler proof.

Registered failures: `001287e29cf94ecc2723d48f`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save903/BudgetA/private-complete-probe.json | 68.439 | {"count": 12, "slow": 1, "above33": 1, "partial": 0} |

## FB-248: Unity903 Map diagnostic old-title (open)

**Where:** All measured oldTitle/bootstrap/loading rows;setup not active gameplay.

**Likely cause:** TargetVM10.7887ms:managed10.4663/nativeinteger0.2702/preloop0.0042;maxhandlerTOWN BF@71C8.9935ms. Separate39.08msinterval has update8.592/VM0.029/present8.559ms;outside-update portion unattributed,zeroGC. Neither observation explains original899VM33.297ms.

**Likely solution:** Retain originalfailure;use attributed owner work only for evidence-backed changes. No guessed music restart/state/wait change or claim that interval gaps are harmless. DiagnosticCPUaccounting is quantized/boundary-skewed,not scheduler proof.

Registered failures: `dfe6ad1e5e3f0d4d8693ad00`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save903/BudgetA/old-title.json | 51820.889 | {"count": 4250, "slow": 20, "above33": 4, "partial": 0} |

## FB-249: Unity903 Map diagnostic restored-journal (open)

**Where:** All measured restored updates with opt-in cost902observer.39.08msinterval hard failure retained;no normal-profile acceptance. Immediate completepublication/state/input hashes/retirement verified separately.

**Likely cause:** TargetVM10.7887ms:managed10.4663/nativeinteger0.2702/preloop0.0042;maxhandlerTOWN BF@71C8.9935ms. Separate39.08msinterval has update8.592/VM0.029/present8.559ms;outside-update portion unattributed,zeroGC. Neither observation explains original899VM33.297ms.

**Likely solution:** Retain originalfailure;use attributed owner work only for evidence-backed changes. No guessed music restart/state/wait change or claim that interval gaps are harmless. DiagnosticCPUaccounting is quantized/boundary-skewed,not scheduler proof.

Registered failures: `07913c399224354368607fcf`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save903/BudgetA/restored-journal.json | 39.080 | {"count": 2583, "slow": 4, "above33": 1, "partial": 0} |

## FB-250: Unity903 Map diagnostic vm-private-precommit (open)

**Where:** Every recorded VMpass,including blocked/budget passes;not complete rendering frames. CPUGetThreadTimes counters mayquantize beyondwallspan;never subtract to infer waits or scheduling. Instrumentation retained every pass,dropped0.

**Likely cause:** TargetVM10.7887ms:managed10.4663/nativeinteger0.2702/preloop0.0042;maxhandlerTOWN BF@71C8.9935ms. Separate39.08msinterval has update8.592/VM0.029/present8.559ms;outside-update portion unattributed,zeroGC. Neither observation explains original899VM33.297ms.

**Likely solution:** Retain originalfailure;use attributed owner work only for evidence-backed changes. No guessed music restart/state/wait change or claim that interval gaps are harmless. DiagnosticCPUaccounting is quantized/boundary-skewed,not scheduler proof.

Registered failures: `ce1263d17c62c4ec6dfd790e`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save903/BudgetA/vm-private-precommit.json | 68.411 | {"count": 9838, "slow": 1, "above33": 1, "partial": 0} |

## FB-251: Unity903 Map diagnostic vm-active (open)

**Where:** Every recorded VMpass,including blocked/budget passes;not complete rendering frames. CPUGetThreadTimes counters mayquantize beyondwallspan;never subtract to infer waits or scheduling. Instrumentation retained every pass,dropped0.

**Likely cause:** TargetVM10.7887ms:managed10.4663/nativeinteger0.2702/preloop0.0042;maxhandlerTOWN BF@71C8.9935ms. Separate39.08msinterval has update8.592/VM0.029/present8.559ms;outside-update portion unattributed,zeroGC. Neither observation explains original899VM33.297ms.

**Likely solution:** Retain originalfailure;use attributed owner work only for evidence-backed changes. No guessed music restart/state/wait change or claim that interval gaps are harmless. DiagnosticCPUaccounting is quantized/boundary-skewed,not scheduler proof.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save903/BudgetA/vm-active.json | 12.532 | {"count": 2583, "slow": 0, "above33": 0, "partial": 0} |

## FB-252: Guarded private story 907 VerifiedA oldStoryOwned story897-costs.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save909/BudgetA/sample0.json | 31.406 | {"total": 70, "exported": 64, "slow": 1, "above33": 0} |

## FB-253: Guarded private story 907 VerifiedA oldStoryOwned story897-first.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

Registered failures: `d4fc22c91321e646b2e50be4`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save909/BudgetA/sample1.json | 54.500 | {"total": 1, "exported": 1, "slow": 1, "above33": 1} |

## FB-254: Guarded private story 908 FamilyA case0 first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

Registered failures: `43dd5c5a4a704de6b9909e4c`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save909/BudgetA/sample2.json | 45.048 | {"total": 1, "exported": 1, "slow": 1, "above33": 1} |

## FB-255: Guarded private story 908 FamilyA case1 first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save909/BudgetA/sample3.json | 1.475 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-256: Guarded private story 908 FamilyA case2 first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save909/BudgetA/sample4.json | 4.117 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-257: Guarded private story 908 FamilyA case3 first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save909/BudgetA/sample5.json | 1.157 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-258: Guarded private story 908 FamilyA case4 first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save909/BudgetA/sample6.json | 2.160 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-259: Guarded private story 908 FamilyA case5 first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save909/BudgetA/sample7.json | 1.545 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-260: Guarded private story 908 FamilyA case6 first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save909/BudgetA/sample8.json | 0.900 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-261: Guarded private story 908 FamilyA case7 first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save909/BudgetA/sample9.json | 1.347 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-262: Guarded private story 908 FamilyA case8 first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save909/BudgetA/sample10.json | 15.957 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-263: Guarded private story 908 VerifiedA oldStoryOwned story897-costs.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save909/BudgetA/sample11.json | 31.550 | {"total": 69, "exported": 64, "slow": 1, "above33": 0} |

## FB-264: Guarded private story 908 VerifiedA oldStoryOwned story897-first.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

Registered failures: `0b0524ba2bf3a7a032374c1c`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save909/BudgetA/sample12.json | 47.463 | {"total": 1, "exported": 1, "slow": 1, "above33": 1} |

## FB-265: Guarded private story 910 VerifiedA failedFamily first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save911/BudgetB/sample0.json | 16.322 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-266: Guarded private story 910 VerifiedA families case0 action-costs910.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save911/BudgetB/sample1.json | 32.382 | {"total": 69, "exported": 64, "slow": 1, "above33": 0} |

## FB-267: Guarded private story 910 VerifiedA families case0 first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

Registered failures: `b991afb667bd22ff8f14ed3b`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save911/BudgetB/sample2.json | 45.340 | {"total": 1, "exported": 1, "slow": 1, "above33": 1} |

## FB-268: Guarded private story 910 VerifiedA families case1 action-costs910.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save911/BudgetB/sample3.json | 15.791 | {"total": 71, "exported": 64, "slow": 0, "above33": 0} |

## FB-269: Guarded private story 910 VerifiedA families case1 first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save911/BudgetB/sample4.json | 1.080 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-270: Guarded private story 910 VerifiedA families case2 action-costs910.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save911/BudgetB/sample5.json | 15.908 | {"total": 72, "exported": 64, "slow": 0, "above33": 0} |

## FB-271: Guarded private story 910 VerifiedA families case2 first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save911/BudgetB/sample6.json | 2.535 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-272: Guarded private story 910 VerifiedA families case3 action-costs910.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save911/BudgetB/sample7.json | 15.785 | {"total": 71, "exported": 64, "slow": 0, "above33": 0} |

## FB-273: Guarded private story 910 VerifiedA families case3 first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save911/BudgetB/sample8.json | 1.038 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-274: Guarded private story 910 VerifiedA families case4 action-costs910.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save911/BudgetB/sample9.json | 15.650 | {"total": 70, "exported": 64, "slow": 0, "above33": 0} |

## FB-275: Guarded private story 910 VerifiedA families case4 first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save911/BudgetB/sample10.json | 1.585 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-276: Guarded private story 910 VerifiedA families case5 action-costs910.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save911/BudgetB/sample11.json | 1.072 | {"total": 143, "exported": 64, "slow": 0, "above33": 0} |

## FB-277: Guarded private story 910 VerifiedA families case5 first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save911/BudgetB/sample12.json | 1.204 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-278: Guarded private story 910 VerifiedA families case6 action-costs910.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save911/BudgetB/sample13.json | 1.063 | {"total": 54, "exported": 54, "slow": 0, "above33": 0} |

## FB-279: Guarded private story 910 VerifiedA families case6 first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save911/BudgetB/sample14.json | 1.325 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-280: Guarded private story 910 VerifiedA families case7 action-costs910.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save911/BudgetB/sample15.json | 16.135 | {"total": 71, "exported": 64, "slow": 0, "above33": 0} |

## FB-281: Guarded private story 910 VerifiedA families case7 first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save911/BudgetB/sample16.json | 1.416 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-282: Guarded private story 910 VerifiedA families case8 action-costs910.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save911/BudgetB/sample17.json | 15.775 | {"total": 81, "exported": 64, "slow": 0, "above33": 0} |

## FB-283: Guarded private story 910 VerifiedA families case8 first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save911/BudgetB/sample18.json | 17.483 | {"total": 1, "exported": 1, "slow": 1, "above33": 0} |

## FB-284: Guarded private story 910 VerifiedA families case9 action-costs910.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save911/BudgetB/sample19.json | 2.174 | {"total": 99, "exported": 64, "slow": 0, "above33": 0} |

## FB-285: Guarded private story 910 VerifiedA families case9 first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save911/BudgetB/sample20.json | 1.495 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-286: Guarded private story 911 VerifiedA failedFamily action-costs910.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save913/BudgetA/sample0.json | 2.932 | {"total": 142, "exported": 64, "slow": 0, "above33": 0} |

## FB-287: Guarded private story 911 VerifiedA failedFamily first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save913/BudgetA/sample1.json | 14.079 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-288: Guarded private story 912 VerifiedA failedFamily action-costs910.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

Registered failures: `374117df5a0378f3c97f603b`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save913/BudgetA/sample2.json | 51.981 | {"total": 193, "exported": 65, "slow": 1, "above33": 1} |

## FB-289: Guarded private story 912 VerifiedA failedFamily first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save913/BudgetA/sample3.json | 12.911 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-290: Guarded private story 913 VerifiedA failedFamily action-costs910.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

Registered failures: `96512048251dbfae92175f86`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save913/BudgetA/sample4.json | 44.496 | {"total": 193, "exported": 65, "slow": 1, "above33": 1} |

## FB-291: Guarded private story 913 VerifiedA failedFamily first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save913/BudgetA/sample5.json | 13.134 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-292: Unity913 story61-private (open)

**Where:** First64plusallslow exported complete private candidate passes before replacement;generatedblack guarded firstpublication. Not normalactive/native/2s acceptance.

**Likely cause:** Unattributed observed owner/setup/interval cost. No common cause inferred from899/903failures;opaque generatedblack presentation is not normal scene raster performance.

**Likely solution:** Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save913/UnityBudgetA/story61-private.json | 10.642 | {"count": 1, "slow": 0, "above33": 0, "partial": 0} |

## FB-293: Unity913 story61-title (open)

**Where:** All oldTitle/bootstrap/loading measured journal rows,including visible load construction;setup scope,not active restored gameplay.

**Likely cause:** Unattributed observed owner/setup/interval cost. No common cause inferred from899/903failures;opaque generatedblack presentation is not normal scene raster performance.

**Likely solution:** Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.

Registered failures: `758ca3e49997af59c1e3d813`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save913/UnityBudgetA/story61-title.json | 56076.758 | {"count": 4889, "slow": 19, "above33": 5, "partial": 0} |

## FB-294: Unity913 story61-active (open)

**Where:** NormalUnityUpdate restored story journal rows with opaque black publication and physical sound/clock/input owners. Every interval/update maximum retained;not actual scene raster/native timing/2s/C3 acceptance.

**Likely cause:** Unattributed observed owner/setup/interval cost. No common cause inferred from899/903failures;opaque generatedblack presentation is not normal scene raster performance.

**Likely solution:** Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save913/UnityBudgetA/story61-active.json | 15.146 | {"count": 1430, "slow": 0, "above33": 0, "partial": 0} |

## FB-295: Unity913 story66-private (open)

**Where:** First64plusallslow exported complete private candidate passes before replacement;generatedblack guarded firstpublication. Not normalactive/native/2s acceptance.

**Likely cause:** Unattributed observed owner/setup/interval cost. No common cause inferred from899/903failures;opaque generatedblack presentation is not normal scene raster performance.

**Likely solution:** Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.

Registered failures: `152b76fee22066f6d8512e4f`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save913/UnityBudgetA/story66-private.json | 33.536 | {"count": 1, "slow": 1, "above33": 1, "partial": 0} |

## FB-296: Unity913 story66-title (open)

**Where:** All oldTitle/bootstrap/loading measured journal rows,including visible load construction;setup scope,not active restored gameplay.

**Likely cause:** Unattributed observed owner/setup/interval cost. No common cause inferred from899/903failures;opaque generatedblack presentation is not normal scene raster performance.

**Likely solution:** Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.

Registered failures: `c9c07630ef11455c4724482b`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save913/UnityBudgetA/story66-title.json | 49539.506 | {"count": 4856, "slow": 19, "above33": 5, "partial": 0} |

## FB-297: Unity913 story66-active (open)

**Where:** NormalUnityUpdate restored story journal rows with opaque black publication and physical sound/clock/input owners. Every interval/update maximum retained;not actual scene raster/native timing/2s/C3 acceptance.

**Likely cause:** Unattributed observed owner/setup/interval cost. No common cause inferred from899/903failures;opaque generatedblack presentation is not normal scene raster performance.

**Likely solution:** Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save913/UnityBudgetA/story66-active.json | 15.267 | {"count": 277, "slow": 0, "above33": 0, "partial": 0} |

## FB-298: Guarded private story 914 VerifiedA failedFamily action-costs910.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

Registered failures: `e235daa8375ef34bbfcf3a84`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save914/BudgetA/sample0.json | 67.410 | {"total": 192, "exported": 65, "slow": 1, "above33": 1} |

## FB-299: Guarded private story 914 VerifiedA failedFamily first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save914/BudgetA/sample1.json | 14.038 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-300: Guarded private story 915 VerifiedA failedFamily action-costs910.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

Registered failures: `b4c1e3cb4c63c7e9582db29b`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save915/BudgetA/sample0.json | 46.284 | {"total": 240, "exported": 65, "slow": 1, "above33": 1} |

## FB-301: Guarded private story 915 VerifiedA failedFamily first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save915/BudgetA/sample1.json | 14.452 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-302: Guarded private story 915 VerifiedA oldStoryOwned story897-costs.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save915/BudgetA/sample2.json | 31.651 | {"total": 70, "exported": 64, "slow": 1, "above33": 0} |

## FB-303: Guarded private story 915 VerifiedA oldStoryOwned story897-first.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

Registered failures: `628de865a244b3617f5138ae`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save915/BudgetA/sample3.json | 41.855 | {"total": 1, "exported": 1, "slow": 1, "above33": 1} |

## FB-304: Guarded private story 916 VerifiedA failedFamily action-costs910.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

Registered failures: `46446da85f8d9c13c4b49623`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save916/BudgetA/sample0.json | 47.775 | {"total": 239, "exported": 65, "slow": 1, "above33": 1} |

## FB-305: Guarded private story 916 VerifiedA failedFamily first-costs907.json (open)

**Where:** Every exported complete private pass;first64plusallslow. Synthetic constructor caller/private headless setup and continuation,not normalUnity acceptance.

**Likely cause:** Unattributed private setup/resource/driver cost. Cold firstpublication may exceed33ms;retained without assigning a cause. Ordinaryprivate BUNKIMOVE costs remain distinct from normalUnity.

**Likely solution:** Measure native/player readiness and normalactive frame intervals separately. Preserve guarded state/input/pacing and unchanged originalsave witnesses;no guessed waits or state changes.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save916/BudgetA/sample1.json | 13.299 | {"total": 1, "exported": 1, "slow": 0, "above33": 0} |

## FB-306: Unity916 story00-private (open)

**Where:** First64plusallslow exported complete private candidate passes before replacement;generatedblack guarded firstpublication. Not normalactive/native/2s acceptance.

**Likely cause:** Unattributed observed owner/setup/interval cost. No common cause inferred from899/903failures;opaque generatedblack presentation is not normal scene raster performance.

**Likely solution:** Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save916/UnityBudgetA/story00-private.json | 5.540 | {"count": 1, "slow": 0, "above33": 0, "partial": 0} |

## FB-307: Unity916 story00-title (open)

**Where:** All oldTitle/bootstrap/loading measured journal rows,including visible load construction;setup scope,not active restored gameplay.

**Likely cause:** Unattributed observed owner/setup/interval cost. No common cause inferred from899/903failures;opaque generatedblack presentation is not normal scene raster performance.

**Likely solution:** Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.

Registered failures: `f516b7ebb90253d564d3adb5`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save916/UnityBudgetA/story00-title.json | 49863.830 | {"count": 4672, "slow": 20, "above33": 5, "partial": 0} |

## FB-308: Unity916 story00-active (open)

**Where:** NormalUnityUpdate restored story journal rows with opaque black publication and physical sound/clock/input owners. Every interval/update maximum retained;not actual scene raster/native timing/2s/C3 acceptance.

**Likely cause:** Unattributed observed owner/setup/interval cost. No common cause inferred from899/903failures;opaque generatedblack presentation is not normal scene raster performance.

**Likely solution:** Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.

Registered failures: `a2147ce03c4fc25afef031ac`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save916/UnityBudgetA/story00-active.json | 45.482 | {"count": 2446, "slow": 1, "above33": 1, "partial": 0} |

## FB-309: Unity916 story66-private (open)

**Where:** First64plusallslow exported complete private candidate passes before replacement;generatedblack guarded firstpublication. Not normalactive/native/2s acceptance.

**Likely cause:** Unattributed observed owner/setup/interval cost. No common cause inferred from899/903failures;opaque generatedblack presentation is not normal scene raster performance.

**Likely solution:** Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.

Registered failures: `f4f3a3671ee81b7ce44581d4`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save916/UnityBudgetA/story66-private.json | 62.935 | {"count": 1, "slow": 1, "above33": 1, "partial": 0} |

## FB-310: Unity916 story66-title (open)

**Where:** All oldTitle/bootstrap/loading measured journal rows,including visible load construction;setup scope,not active restored gameplay.

**Likely cause:** Unattributed observed owner/setup/interval cost. No common cause inferred from899/903failures;opaque generatedblack presentation is not normal scene raster performance.

**Likely solution:** Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.

Registered failures: `a024fb7a7ba6f6868dbf5d2d`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save916/UnityBudgetA/story66-title.json | 49058.701 | {"count": 4901, "slow": 17, "above33": 4, "partial": 0} |

## FB-311: Unity916 story66-active (open)

**Where:** NormalUnityUpdate restored story journal rows with opaque black publication and physical sound/clock/input owners. Every interval/update maximum retained;not actual scene raster/native timing/2s/C3 acceptance.

**Likely cause:** Unattributed observed owner/setup/interval cost. No common cause inferred from899/903failures;opaque generatedblack presentation is not normal scene raster performance.

**Likely solution:** Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save916/UnityBudgetA/story66-active.json | 22.140 | {"count": 209, "slow": 1, "above33": 0, "partial": 0} |

## FB-312: Unity917 story00-private (open)

**Where:** First64plusallslow exported complete private candidate passes before replacement;generatedblack guarded firstpublication. Not normalactive/native/2s acceptance.

**Likely cause:** Opt-in917 diagnostic overhead is included. ENTERMAP6E0 diagnostic pass1318 has47.04msVM and26.2468ms header-only/generatedblack preparation;see Save917/UnityDiagnosticA/execution.json. This is not a cause finding for unrelated normal899/903/916 failures or real scene raster.

**Likely solution:** Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save917/UnityBudgetA/story00-private.json | 7.471 | {"count": 1, "slow": 0, "above33": 0, "partial": 0} |

## FB-313: Unity917 story00-title (open)

**Where:** All oldTitle/bootstrap/loading measured journal rows,including visible load construction;setup scope,not active restored gameplay.

**Likely cause:** Opt-in917 diagnostic overhead is included. ENTERMAP6E0 diagnostic pass1318 has47.04msVM and26.2468ms header-only/generatedblack preparation;see Save917/UnityDiagnosticA/execution.json. This is not a cause finding for unrelated normal899/903/916 failures or real scene raster.

**Likely solution:** Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.

Registered failures: `b90c2c4bde8385574d1dbaa0`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save917/UnityBudgetA/story00-title.json | 53027.285 | {"count": 4426, "slow": 24, "above33": 5, "partial": 0} |

## FB-314: Unity917 story00-active (open)

**Where:** Opt-in917 diagnostic UnityUpdate with extra VM/image-cost observation and opaque black publication. Every interval/update retained;not normal-profile/native/2s/C3 acceptance.

**Likely cause:** Opt-in917 diagnostic overhead is included. ENTERMAP6E0 diagnostic pass1318 has47.04msVM and26.2468ms header-only/generatedblack preparation;see Save917/UnityDiagnosticA/execution.json. This is not a cause finding for unrelated normal899/903/916 failures or real scene raster.

**Likely solution:** Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.

Registered failures: `266486792d2b8d41a0887eac`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save917/UnityBudgetA/story00-active.json | 48.418 | {"count": 2309, "slow": 2, "above33": 1, "partial": 0} |

## FB-315: Persistent restore complete passes Tools/Artifacts/Save918/VerifiedA/gameplay/case0/first-costs918.json (open)

**Where:** Private candidate construction or private GameSession input/effect diagnostics,including failedcases. First64plusallslow;omitted fastpassesnotfabricated. Not normalUnity/native/2s/C3acceptance.

**Likely cause:** Observed private coldfirstpublication or input/effect owner cost,not independently attributed. Failedsourcepreparation and fixture stops retained separately. No common cause or normalperformance inference.

**Likely solution:** Keep complete original-value/input/effect proofs;measure normalUnity separately,attribute real slowowner before optimization,retain loading2s/active33ms/native/C3 gates.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save920/BudgetA/sample0.json | 14.138 | {"total": 1, "slow": 0, "above33": 0} |

## FB-316: Persistent restore complete passes Tools/Artifacts/Save918/VerifiedA/gameplay/case1/first-costs918.json (open)

**Where:** Private candidate construction or private GameSession input/effect diagnostics,including failedcases. First64plusallslow;omitted fastpassesnotfabricated. Not normalUnity/native/2s/C3acceptance.

**Likely cause:** Observed private coldfirstpublication or input/effect owner cost,not independently attributed. Failedsourcepreparation and fixture stops retained separately. No common cause or normalperformance inference.

**Likely solution:** Keep complete original-value/input/effect proofs;measure normalUnity separately,attribute real slowowner before optimization,retain loading2s/active33ms/native/C3 gates.

Registered failures: `21f0490fc9e85194144dff51`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save920/BudgetA/sample1.json | 61.057 | {"total": 5, "slow": 1, "above33": 1} |

## FB-317: Persistent restore complete passes Tools/Artifacts/Save919/VerifiedA/effects/action-costs919.json (open)

**Where:** Private candidate construction or private GameSession input/effect diagnostics,including failedcases. First64plusallslow;omitted fastpassesnotfabricated. Not normalUnity/native/2s/C3acceptance.

**Likely cause:** Observed private coldfirstpublication or input/effect owner cost,not independently attributed. Failedsourcepreparation and fixture stops retained separately. No common cause or normalperformance inference.

**Likely solution:** Keep complete original-value/input/effect proofs;measure normalUnity separately,attribute real slowowner before optimization,retain loading2s/active33ms/native/C3 gates.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save920/BudgetA/sample2.json | 5.218 | {"total": 16, "slow": 0, "above33": 0} |

## FB-318: Persistent restore complete passes Tools/Artifacts/Save919/VerifiedA/effects/first-costs919.json (open)

**Where:** Private candidate construction or private GameSession input/effect diagnostics,including failedcases. First64plusallslow;omitted fastpassesnotfabricated. Not normalUnity/native/2s/C3acceptance.

**Likely cause:** Observed private coldfirstpublication or input/effect owner cost,not independently attributed. Failedsourcepreparation and fixture stops retained separately. No common cause or normalperformance inference.

**Likely solution:** Keep complete original-value/input/effect proofs;measure normalUnity separately,attribute real slowowner before optimization,retain loading2s/active33ms/native/C3 gates.

Registered failures: `c383a6421ab543be7cd956b3`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save920/BudgetA/sample3.json | 63.539 | {"total": 5, "slow": 1, "above33": 1} |

## FB-319: Persistent restore complete passes Tools/Artifacts/Save920/VerifiedC/effects/action-costs919.json (open)

**Where:** Private candidate construction or private GameSession input/effect diagnostics,including failedcases. First64plusallslow;omitted fastpassesnotfabricated. Not normalUnity/native/2s/C3acceptance.

**Likely cause:** Observed private coldfirstpublication or input/effect owner cost,not independently attributed. Failedsourcepreparation and fixture stops retained separately. No common cause or normalperformance inference.

**Likely solution:** Keep complete original-value/input/effect proofs;measure normalUnity separately,attribute real slowowner before optimization,retain loading2s/active33ms/native/C3 gates.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save920/BudgetA/sample4.json | 8.237 | {"total": 3511, "slow": 0, "above33": 0} |

## FB-320: Persistent restore complete passes Tools/Artifacts/Save920/VerifiedC/effects/first-costs919.json (open)

**Where:** Private candidate construction or private GameSession input/effect diagnostics,including failedcases. First64plusallslow;omitted fastpassesnotfabricated. Not normalUnity/native/2s/C3acceptance.

**Likely cause:** Observed private coldfirstpublication or input/effect owner cost,not independently attributed. Failedsourcepreparation and fixture stops retained separately. No common cause or normalperformance inference.

**Likely solution:** Keep complete original-value/input/effect proofs;measure normalUnity separately,attribute real slowowner before optimization,retain loading2s/active33ms/native/C3 gates.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save920/BudgetA/sample5.json | 21.717 | {"total": 5, "slow": 1, "above33": 0} |

## FB-321: Persistent restore complete passes Tools/Artifacts/Save920/VerifiedD/effects/action-costs919.json (open)

**Where:** Private candidate construction or private GameSession input/effect diagnostics,including failedcases. First64plusallslow;omitted fastpassesnotfabricated. Not normalUnity/native/2s/C3acceptance.

**Likely cause:** Observed private coldfirstpublication or input/effect owner cost,not independently attributed. Failedsourcepreparation and fixture stops retained separately. No common cause or normalperformance inference.

**Likely solution:** Keep complete original-value/input/effect proofs;measure normalUnity separately,attribute real slowowner before optimization,retain loading2s/active33ms/native/C3 gates.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save920/BudgetA/sample6.json | 8.915 | {"total": 3478, "slow": 0, "above33": 0} |

## FB-322: Persistent restore complete passes Tools/Artifacts/Save920/VerifiedD/effects/first-costs919.json (open)

**Where:** Private candidate construction or private GameSession input/effect diagnostics,including failedcases. First64plusallslow;omitted fastpassesnotfabricated. Not normalUnity/native/2s/C3acceptance.

**Likely cause:** Observed private coldfirstpublication or input/effect owner cost,not independently attributed. Failedsourcepreparation and fixture stops retained separately. No common cause or normalperformance inference.

**Likely solution:** Keep complete original-value/input/effect proofs;measure normalUnity separately,attribute real slowowner before optimization,retain loading2s/active33ms/native/C3 gates.

Registered failures: `fe44e2923e3c1d182b055ba6`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save920/BudgetA/sample7.json | 61.763 | {"total": 5, "slow": 1, "above33": 1} |

## FB-323: Persistent restore complete passes Tools/Artifacts/Save920/VerifiedE/effects/action-costs919.json (open)

**Where:** Private candidate construction or private GameSession input/effect diagnostics,including failedcases. First64plusallslow;omitted fastpassesnotfabricated. Not normalUnity/native/2s/C3acceptance.

**Likely cause:** Observed private coldfirstpublication or input/effect owner cost,not independently attributed. Failedsourcepreparation and fixture stops retained separately. No common cause or normalperformance inference.

**Likely solution:** Keep complete original-value/input/effect proofs;measure normalUnity separately,attribute real slowowner before optimization,retain loading2s/active33ms/native/C3 gates.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save920/BudgetA/sample8.json | 8.336 | {"total": 3469, "slow": 0, "above33": 0} |

## FB-324: Persistent restore complete passes Tools/Artifacts/Save920/VerifiedE/effects/first-costs919.json (open)

**Where:** Private candidate construction or private GameSession input/effect diagnostics,including failedcases. First64plusallslow;omitted fastpassesnotfabricated. Not normalUnity/native/2s/C3acceptance.

**Likely cause:** Observed private coldfirstpublication or input/effect owner cost,not independently attributed. Failedsourcepreparation and fixture stops retained separately. No common cause or normalperformance inference.

**Likely solution:** Keep complete original-value/input/effect proofs;measure normalUnity separately,attribute real slowowner before optimization,retain loading2s/active33ms/native/C3 gates.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save920/BudgetA/sample9.json | 24.553 | {"total": 5, "slow": 1, "above33": 0} |

## FB-325: Persistent restore complete passes Tools/Artifacts/Save920/VerifiedF/effects/action-costs919.json (open)

**Where:** Private candidate construction or private GameSession input/effect diagnostics,including failedcases. First64plusallslow;omitted fastpassesnotfabricated. Not normalUnity/native/2s/C3acceptance.

**Likely cause:** Observed private coldfirstpublication or input/effect owner cost,not independently attributed. Failedsourcepreparation and fixture stops retained separately. No common cause or normalperformance inference.

**Likely solution:** Keep complete original-value/input/effect proofs;measure normalUnity separately,attribute real slowowner before optimization,retain loading2s/active33ms/native/C3 gates.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save920/BudgetA/sample10.json | 8.320 | {"total": 916, "slow": 0, "above33": 0} |

## FB-326: Persistent restore complete passes Tools/Artifacts/Save920/VerifiedF/effects/first-costs919.json (open)

**Where:** Private candidate construction or private GameSession input/effect diagnostics,including failedcases. First64plusallslow;omitted fastpassesnotfabricated. Not normalUnity/native/2s/C3acceptance.

**Likely cause:** Observed private coldfirstpublication or input/effect owner cost,not independently attributed. Failedsourcepreparation and fixture stops retained separately. No common cause or normalperformance inference.

**Likely solution:** Keep complete original-value/input/effect proofs;measure normalUnity separately,attribute real slowowner before optimization,retain loading2s/active33ms/native/C3 gates.

Registered failures: `b7fbfca33d01c0853d7b5cf2`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save920/BudgetA/sample11.json | 68.356 | {"total": 5, "slow": 1, "above33": 1} |

## FB-327: Unity920 workshop-effects-private (open)

**Where:** First64plusallslow exported complete private candidate passes before replacement;guarded safe Workshop firstpublication. Not normalactive/native/2s acceptance.

**Likely cause:** Unattributed observed owner/setup/interval cost. No common cause inferred from899/903failures;No native/wholecorpus/2s/C3performance claim.

**Likely solution:** Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.

Registered failures: `c16edaa4f77527489d7f742f`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save920/UnityBudgetA/workshop-effects-private.json | 59.938 | {"count": 36, "slow": 1, "above33": 1, "partial": 0} |

## FB-328: Unity920 workshop-effects-title (open)

**Where:** All oldTitle/bootstrap/loading measured journal rows,including visible load construction;setup scope,not active restored gameplay.

**Likely cause:** Unattributed observed owner/setup/interval cost. No common cause inferred from899/903failures;No native/wholecorpus/2s/C3performance claim.

**Likely solution:** Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.

Registered failures: `bf74901c99d46ac9022cb7e5`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save920/UnityBudgetA/workshop-effects-title.json | 51818.250 | {"count": 4926, "slow": 18, "above33": 5, "partial": 0} |

## FB-329: Unity920 workshop-effects-active (open)

**Where:** NormalUnityUpdate restored Workshop journal rows with safe Workshop/Town publication and physical sound/clock/input owners. Every interval/update maximum retained;not native timing/2s/C3 acceptance.

**Likely cause:** Unattributed observed owner/setup/interval cost. No common cause inferred from899/903failures;No native/wholecorpus/2s/C3performance claim.

**Likely solution:** Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save920/UnityBudgetA/workshop-effects-active.json | 29.882 | {"count": 10855, "slow": 3, "above33": 0, "partial": 0} |

## FB-330: Unity920 workshop-city-private (open)

**Where:** First64plusallslow exported complete private candidate passes before replacement;guarded safe Workshop firstpublication. Not normalactive/native/2s acceptance.

**Likely cause:** Unattributed observed owner/setup/interval cost. No common cause inferred from899/903failures;No native/wholecorpus/2s/C3performance claim.

**Likely solution:** Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.

Registered failures: `9daa150e617ef572926b6492`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save920/UnityBudgetA/workshop-city-private.json | 38.049 | {"count": 33, "slow": 1, "above33": 1, "partial": 0} |

## FB-331: Unity920 workshop-city-title (open)

**Where:** All oldTitle/bootstrap/loading measured journal rows,including visible load construction;setup scope,not active restored gameplay.

**Likely cause:** Unattributed observed owner/setup/interval cost. No common cause inferred from899/903failures;No native/wholecorpus/2s/C3performance claim.

**Likely solution:** Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.

Registered failures: `88b27543fcdc26df3fdd9334`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save920/UnityBudgetA/workshop-city-title.json | 51006.131 | {"count": 4904, "slow": 20, "above33": 4, "partial": 0} |

## FB-332: Unity920 workshop-city-active (open)

**Where:** NormalUnityUpdate restored Workshop journal rows with safe Workshop/Town publication and physical sound/clock/input owners. Every interval/update maximum retained;not native timing/2s/C3 acceptance.

**Likely cause:** Unattributed observed owner/setup/interval cost. No common cause inferred from899/903failures;No native/wholecorpus/2s/C3performance claim.

**Likely solution:** Retain all slow and hard samples. Attribute before optimization,keep private/setup distinct from normalactive intervals,preserve native state/input/pacing/owners. This doesnot close2s/C3/native performance.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save920/UnityBudgetA/workshop-city-active.json | 29.352 | {"count": 2122, "slow": 5, "above33": 0, "partial": 0} |

## FB-333: Persistent restore complete passes Tools/Artifacts/Save921/VerifiedA/roster/case0/first-costs918.json (open)

**Where:** Private candidate construction or private GameSession input/effect diagnostics,including failedcases. First64plusallslow;omitted fastpassesnotfabricated. Not normalUnity/native/2s/C3acceptance.

**Likely cause:** Observed private coldfirstpublication or input/effect owner cost,not independently attributed. Failedsourcepreparation and fixture stops retained separately. No common cause or normalperformance inference.

**Likely solution:** Keep complete original-value/input/effect proofs;measure normalUnity separately,attribute real slowowner before optimization,retain loading2s/active33ms/native/C3 gates.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save920/BudgetB/sample0.json | 13.727 | {"total": 1, "slow": 0, "above33": 0} |

## FB-334: Persistent restore complete passes Tools/Artifacts/Save921/VerifiedA/roster/case1/first-costs918.json (open)

**Where:** Private candidate construction or private GameSession input/effect diagnostics,including failedcases. First64plusallslow;omitted fastpassesnotfabricated. Not normalUnity/native/2s/C3acceptance.

**Likely cause:** Observed private coldfirstpublication or input/effect owner cost,not independently attributed. Failedsourcepreparation and fixture stops retained separately. No common cause or normalperformance inference.

**Likely solution:** Keep complete original-value/input/effect proofs;measure normalUnity separately,attribute real slowowner before optimization,retain loading2s/active33ms/native/C3 gates.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save920/BudgetB/sample1.json | 20.373 | {"total": 5, "slow": 1, "above33": 0} |

## FB-335: Unity923family CodexLoad922PreferencesPlayerA-title (open)

**Where:** Old Title/bootstrap/loading journal, including private construction. Setup scope; partial exception row cannot establish a complete frame.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `6b8ff15165acb43499411344`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save923/BudgetA/CodexLoad922PreferencesPlayerA-title.json | 101.257 | {"count": 4838, "slow": 13, "above33": 3, "partial": 0} |

## FB-336: Unity923family CodexLoad923PreferencesPlayerA-private (open)

**Where:** Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `e41387d41aa8c441a547a2fa`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save923/BudgetB/CodexLoad923PreferencesPlayerA-private.json | 57.627 | {"count": 35, "slow": 1, "above33": 1, "partial": 0} |

## FB-337: Unity923family CodexLoad923PreferencesPlayerA-title (open)

**Where:** Old Title/bootstrap/loading journal, including private construction. Setup scope; partial exception row cannot establish a complete frame.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `187e677b28858611110f0942`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save923/BudgetB/CodexLoad923PreferencesPlayerA-title.json | 53115.975 | {"count": 4993, "slow": 23, "above33": 5, "partial": 0} |

## FB-338: Unity923family CodexLoad923PreferencesPlayerA-active (open)

**Where:** Normal restored Unity active rendering intervals; all complete exported rows, partial rows separately retained.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save923/BudgetB/CodexLoad923PreferencesPlayerA-active.json | 22.898 | {"count": 1625, "slow": 4, "above33": 0, "partial": 0} |

## FB-339: Unity923family CodexLoad923TownPlayerA-private (open)

**Where:** Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `a302cc9808f9ab5f6a06743a`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save923/BudgetC/CodexLoad923TownPlayerA-private.json | 58.605 | {"count": 37, "slow": 1, "above33": 1, "partial": 0} |

## FB-340: Unity923family CodexLoad923TownPlayerA-title (open)

**Where:** Old Title/bootstrap/loading journal, including private construction. Setup scope; partial exception row cannot establish a complete frame.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `37d2856bb38a7041c0f658a2`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save923/BudgetC/CodexLoad923TownPlayerA-title.json | 53464.912 | {"count": 3936, "slow": 22, "above33": 5, "partial": 0} |

## FB-341: Unity923family CodexLoad923TownPlayerA-active (open)

**Where:** Normal restored Unity active rendering intervals; all complete exported rows, partial rows separately retained.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save923/BudgetC/CodexLoad923TownPlayerA-active.json | 19.499 | {"count": 1751, "slow": 2, "above33": 0, "partial": 0} |

## FB-342: Unity923family CodexLoad923FieldPlayerA-private (open)

**Where:** Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `6e84b08916f195bd3752309b`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save923/BudgetC/CodexLoad923FieldPlayerA-private.json | 67.562 | {"count": 34, "slow": 1, "above33": 1, "partial": 0} |

## FB-343: Unity923family CodexLoad923FieldPlayerA-title (open)

**Where:** Old Title/bootstrap/loading journal, including private construction. Setup scope; partial exception row cannot establish a complete frame.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `8b1ae03e1d4f7fbf7b2d56c7`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save923/BudgetC/CodexLoad923FieldPlayerA-title.json | 55828.266 | {"count": 4415, "slow": 23, "above33": 3, "partial": 0} |

## FB-344: Unity923family CodexLoad923FieldPlayerA-active (open)

**Where:** Normal restored Unity active rendering intervals; all complete exported rows, partial rows separately retained.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save923/BudgetC/CodexLoad923FieldPlayerA-active.json | 22.838 | {"count": 3359, "slow": 2, "above33": 0, "partial": 0} |

## FB-345: Unity923family CodexLoad923MapPlayerA-private (open)

**Where:** Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `91c75cdb2bde682c8eceed61`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save923/BudgetC/CodexLoad923MapPlayerA-private.json | 65.472 | {"count": 13, "slow": 1, "above33": 1, "partial": 0} |

## FB-346: Unity923family CodexLoad923MapPlayerA-title (open)

**Where:** Old Title/bootstrap/loading journal, including private construction. Setup scope; partial exception row cannot establish a complete frame.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `9de005d273fcb9fb64462b8a`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save923/BudgetC/CodexLoad923MapPlayerA-title.json | 50475.773 | {"count": 4640, "slow": 18, "above33": 3, "partial": 0} |

## FB-347: Unity923family CodexLoad923MapPlayerA-active (open)

**Where:** Normal restored Unity active rendering intervals; all complete exported rows, partial rows separately retained.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save923/BudgetC/CodexLoad923MapPlayerA-active.json | 19.560 | {"count": 2471, "slow": 3, "above33": 0, "partial": 0} |

## FB-348: Unity923family CodexLoad923StoryPlayerA-private (open)

**Where:** Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save923/BudgetC/CodexLoad923StoryPlayerA-private.json | 28.152 | {"count": 1, "slow": 1, "above33": 0, "partial": 0} |

## FB-349: Unity923family CodexLoad923StoryPlayerA-title (open)

**Where:** Old Title/bootstrap/loading journal, including private construction. Setup scope; partial exception row cannot establish a complete frame.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `8ddf7bd27450b16804478514`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save923/BudgetC/CodexLoad923StoryPlayerA-title.json | 50864.701 | {"count": 4252, "slow": 23, "above33": 5, "partial": 0} |

## FB-350: Unity923family CodexLoad923StoryPlayerA-active (open)

**Where:** Normal restored Unity active rendering intervals; all complete exported rows, partial rows separately retained.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save923/BudgetC/CodexLoad923StoryPlayerA-active.json | 13.626 | {"count": 323, "slow": 0, "above33": 0, "partial": 0} |

## FB-351: Persistent restore complete passes Tools/Artifacts/Save924/VerifiedA/assignments/first-costs918.json (open)

**Where:** Private candidate construction or private GameSession input/effect diagnostics,including failedcases. First64plusallslow;omitted fastpassesnotfabricated. Not normalUnity/native/2s/C3acceptance.

**Likely cause:** Observed private coldfirstpublication or input/effect owner cost,not independently attributed. Failedsourcepreparation and fixture stops retained separately. No common cause or normalperformance inference.

**Likely solution:** Keep complete original-value/input/effect proofs;measure normalUnity separately,attribute real slowowner before optimization,retain loading2s/active33ms/native/C3 gates.

Registered failures: `2024e73b5967bf1513ed6fcd`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save924/BudgetA/sample0.json | 90.956 | {"total": 5, "slow": 1, "above33": 1} |

## FB-352: Shared926 all (open)

**Where:** All Title/bootstrap/NewGame preparation,transition and menu journal rows;setup includes initial construction. Do not sum with overlapping menu subset.

**Likely cause:** Observed construction/transition/settled-menu cost;owner attribution not established. Setup and overlapping menu subset remain separate.

**Likely solution:** Retain all slow frames and attribute before optimizing;no native/wholecorpus/2s/C3 or earlier-failure resolution.

Registered failures: `4498b24016de9ac94d7eca21`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save926/BudgetA/all.json | 100.940 | {"count": 9364, "slow": 6, "above33": 3, "partial": 0} |

## FB-353: Shared926 settled-menu (open)

**Where:** Explicitly overlapping subset: GAMESTART C34 with host flags0;normal settled menu Update/interval rows, including idle polling. Not entire first-publication/load performance.

**Likely cause:** Observed construction/transition/settled-menu cost;owner attribution not established. Setup and overlapping menu subset remain separate.

**Likely solution:** Retain all slow frames and attribute before optimizing;no native/wholecorpus/2s/C3 or earlier-failure resolution.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save926/BudgetA/settled-menu.json | 3.905 | {"count": 1481, "slow": 0, "above33": 0, "partial": 0} |

## FB-354: Shared927 all (open)

**Where:** All Title/bootstrap/NewGame preparation,transition and menu journal rows;setup includes initial construction. Do not sum with overlapping menu subset.

**Likely cause:** Observed construction/transition/settled-menu cost;owner attribution not established. Setup and overlapping menu subset remain separate.

**Likely solution:** Retain all slow frames and attribute before optimizing;no native/wholecorpus/2s/C3 or earlier-failure resolution.

Registered failures: `b9cca66575141ea92c66aecb`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save927/BudgetB/all.json | 99.255 | {"count": 9580, "slow": 8, "above33": 2, "partial": 1} |

## FB-355: Shared927 settled-menu (open)

**Where:** Explicitly overlapping subset: GAMESTART C34 with host flags0;normal settled menu Update/interval rows, including idle polling. Not entire first-publication/load performance.

**Likely cause:** Observed construction/transition/settled-menu cost;owner attribution not established. Setup and overlapping menu subset remain separate.

**Likely solution:** Retain all slow frames and attribute before optimizing;no native/wholecorpus/2s/C3 or earlier-failure resolution.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save927/BudgetB/settled-menu.json | 13.926 | {"count": 1899, "slow": 0, "above33": 0, "partial": 0} |

## FB-356: Shared928 all (open)

**Where:** All Title/bootstrap/NewGame preparation,transition and menu journal rows;setup includes initial construction. Do not sum with overlapping menu subset.

**Likely cause:** Observed construction/transition/settled-menu cost;owner attribution not established. Setup and overlapping menu subset remain separate.

**Likely solution:** Retain all slow frames and attribute before optimizing;no native/wholecorpus/2s/C3 or earlier-failure resolution.

Registered failures: `f2046f38eaf7f56e981a5190`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save928/BudgetA/all.json | 378.067 | {"count": 12165, "slow": 6, "above33": 4, "partial": 0} |

## FB-357: Shared928 settled-menu (open)

**Where:** Explicitly overlapping subset: GAMESTART C34 with host flags0;normal settled menu Update/interval rows, including idle polling. Not entire first-publication/load performance.

**Likely cause:** Observed construction/transition/settled-menu cost;owner attribution not established. Setup and overlapping menu subset remain separate.

**Likely solution:** Retain all slow frames and attribute before optimizing;no native/wholecorpus/2s/C3 or earlier-failure resolution.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save928/BudgetA/settled-menu.json | 12.602 | {"count": 6545, "slow": 0, "above33": 0, "partial": 0} |

## FB-358: Shared928 complete-menu (open)

**Where:** All GAMESTART rows including entry/transition/immediate option publication/settled updates. Overlaps original all-journal ledger;do not sum sample counts.

**Likely cause:** Observed complete intervals;cause not established. No inferred relationship toearlier916/899/903failures.

**Likely solution:** Keep source/state/input behavior fixed,attribute Title interval versus update/VM/presentation costs before optimizing. Retain2s/C3 gates.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save928/BudgetA/complete-menu.json | 22.658 | {"count": 9583, "slow": 1, "above33": 0} |

## FB-359: Shared928 title-idle (open)

**Where:** Explicit Title idle/menu subset with flags0;hard intervals remain failures,not silently classified as setup. Cause unknown;doesnot invalidate selected shared values but blocks overallperformance acceptance.

**Likely cause:** Observed complete intervals;cause not established. No inferred relationship toearlier916/899/903failures.

**Likely solution:** Keep source/state/input behavior fixed,attribute Title interval versus update/VM/presentation costs before optimizing. Retain2s/C3 gates.

Registered failures: `e3fb386038e053e388ff631a`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save928/BudgetA/title-idle.json | 378.067 | {"count": 1208, "slow": 2, "above33": 2} |

## FB-360: Unity930family CodexLoad930MessageA-private (open)

**Where:** Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save930/BudgetA/CodexLoad930MessageA-private.json | 32.713 | {"count": 1, "slow": 1, "above33": 0, "partial": 0} |

## FB-361: Unity930family CodexLoad930MessageA-title (open)

**Where:** Mixed old Title/bootstrap/loading journal, including ordinary ready Title/Save polls and private construction. Ordinary hard intervals remain failures; setup/private costs are separate, not a whole-journal exemption.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `438617402261a836ba9af778`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save930/BudgetA/CodexLoad930MessageA-title.json | 51608.319 | {"count": 5258, "slow": 21, "above33": 6, "partial": 0} |
| Tools/Artifacts/Save931/title-scope-review-A.json | 208.063 | Scope review identifies ordinary Title/Save hard intervals;cause remains unestablished,including diagnostic contribution. No new run or prior-failure resolution. |

## FB-362: Unity930family CodexLoad930MessageA-active (open)

**Where:** Normal restored Unity active rendering intervals; all complete exported rows, partial rows separately retained.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save930/BudgetA/CodexLoad930MessageA-active.json | 14.909 | {"count": 245, "slow": 0, "above33": 0, "partial": 0} |

## FB-363: Unity930family CodexLoad931MessageA-private (open)

**Where:** Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `7b5c2249b2dec2f1909afc9b`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save930/BudgetB/CodexLoad931MessageA-private.json | 34.814 | {"count": 1, "slow": 1, "above33": 1, "partial": 0} |

## FB-364: Unity930family CodexLoad931MessageA-title (open)

**Where:** Mixed old Title/bootstrap/loading journal, including ordinary ready Title/Save polls and private construction. Ordinary hard intervals remain failures; setup/private costs are separate, not a whole-journal exemption.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `875ed982628298ceb27db589`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save930/BudgetB/CodexLoad931MessageA-title.json | 53481.420 | {"count": 4901, "slow": 18, "above33": 3, "partial": 0} |
| Tools/Artifacts/Save931/title-scope-review-A.json | 56.082 | Scope review identifies ordinary Title/Save hard intervals;cause remains unestablished,including diagnostic contribution. No new run or prior-failure resolution. |

## FB-365: Unity930family CodexLoad931MessageA-active (open)

**Where:** Normal restored Unity active rendering intervals; all complete exported rows, partial rows separately retained.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save930/BudgetB/CodexLoad931MessageA-active.json | 19.928 | {"count": 312, "slow": 1, "above33": 0, "partial": 0} |

## FB-366: Unity932family CodexLoad932SecondA-private (open)

**Where:** Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save932/BudgetB/CodexLoad932SecondA-private.json | 18.062 | {"count": 34, "slow": 1, "above33": 0, "partial": 0} |

## FB-367: Unity932family CodexLoad932SecondA-title-mixed (open)

**Where:** Mixed bootstrap/Title/SAVE/confirmation journal plus explicitly labelled private first construction. Ordinary Title/SAVE intervals remain active hard-gate observations, not setup exemptions. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `858a0f44f35343107d122e2b`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save932/BudgetB/CodexLoad932SecondA-title-mixed.json | 54410.266 | {"count": 5159, "slow": 19, "above33": 6, "partial": 0} |

## FB-368: Unity932family CodexLoad932SecondA-first-restored-mixed (open)

**Where:** Mixed first restored Workshop/System/SAVE UI intervals plus explicitly labelled private second-construction handoff. Do not exempt ordinary UI. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `9404b7a3d2082bd5e0656c62`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save932/BudgetB/CodexLoad932SecondA-first-restored-mixed.json | 7.455 | {"count": 2059, "slow": 0, "above33": 0, "partial": 1} |

## FB-369: Unity932family CodexLoad932SecondA-post-frame-observer (open)

**Where:** Every exported post-frame diagnostic observer interval above16.67ms;not VM/render duration and not a blanket exemption for ordinary journal stalls. Earlier runs remain unattributed.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `63e6cc64c0950efc1b6c5f3b`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save932/BudgetB/CodexLoad932SecondA-post-frame-observer.json | 592.062 | {"count": 3, "slow": 3, "above33": 2, "partial": 0} |

## FB-370: Unity932family CodexLoad932SecondB-private (open)

**Where:** Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `0524341eea112f99beea2b97`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save932/BudgetC/CodexLoad932SecondB-private.json | 34.082 | {"count": 30, "slow": 1, "above33": 1, "partial": 0} |

## FB-371: Unity932family CodexLoad932SecondB-title-mixed (open)

**Where:** Mixed bootstrap/Title/SAVE/confirmation journal plus explicitly labelled private first construction. Ordinary Title/SAVE intervals remain active hard-gate observations, not setup exemptions. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `322220c931a3509776823017`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save932/BudgetC/CodexLoad932SecondB-title-mixed.json | 52799.364 | {"count": 4520, "slow": 17, "above33": 3, "partial": 0} |

## FB-372: Unity932family CodexLoad932SecondB-first-restored-mixed (open)

**Where:** Mixed first restored Workshop/System/SAVE UI intervals plus explicitly labelled private second-construction handoff. Do not exempt ordinary UI. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save932/BudgetC/CodexLoad932SecondB-first-restored-mixed.json | 10.891 | {"count": 4116, "slow": 0, "above33": 0, "partial": 0} |

## FB-373: Unity932family CodexLoad932SecondB-post-frame-observer (open)

**Where:** Every exported post-frame diagnostic observer interval above16.67ms;not VM/render duration and not a blanket exemption for ordinary journal stalls. Earlier runs remain unattributed.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `2bbffd78efad60a49ba7c856`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save932/BudgetC/CodexLoad932SecondB-post-frame-observer.json | 557.627 | {"count": 3, "slow": 3, "above33": 2, "partial": 0} |

## FB-374: Unity932family CodexLoad932SecondC-private (open)

**Where:** Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `fd1e9c23d1930dd12a520f43`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save932/BudgetD/CodexLoad932SecondC-private.json | 50.321 | {"count": 37, "slow": 1, "above33": 1, "partial": 0} |

## FB-375: Unity932family CodexLoad932SecondC-title-mixed (open)

**Where:** Mixed bootstrap/Title/SAVE/confirmation journal plus explicitly labelled private first construction. Ordinary Title/SAVE intervals remain active hard-gate observations, not setup exemptions. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `7345554320d2a084e52e2c8f`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save932/BudgetD/CodexLoad932SecondC-title-mixed.json | 55269.308 | {"count": 4213, "slow": 22, "above33": 5, "partial": 0} |

## FB-376: Unity932family CodexLoad932SecondC-first-restored-mixed (open)

**Where:** Mixed first restored Workshop/System/SAVE UI intervals plus explicitly labelled private second-construction handoff. Do not exempt ordinary UI. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `6fa9173f553b311be51a04c2`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save932/BudgetD/CodexLoad932SecondC-first-restored-mixed.json | 51442.854 | {"count": 5419, "slow": 15, "above33": 1, "partial": 0} |

## FB-377: Unity932family CodexLoad932SecondC-second-active (open)

**Where:** Second restored Town normal Unity active intervals. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save932/BudgetD/CodexLoad932SecondC-second-active.json | 17.211 | {"count": 1946, "slow": 1, "above33": 0, "partial": 0} |

## FB-378: Unity932family CodexLoad932SecondC-second-private (open)

**Where:** Second private candidate complete passes: first64 plus all slow exports. Not normal active or2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `177f376dbaca345363bd359f`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save932/BudgetD/CodexLoad932SecondC-second-private.json | 45.765 | {"count": 39, "slow": 1, "above33": 1, "partial": 0} |

## FB-379: Unity932family CodexLoad932SecondC-post-frame-observer (open)

**Where:** Every exported post-frame diagnostic observer interval above16.67ms;not VM/render duration and not a blanket exemption for ordinary journal stalls. Earlier runs remain unattributed.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `43948f183fbfa387ab8fe090`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save932/BudgetD/CodexLoad932SecondC-post-frame-observer.json | 564.926 | {"count": 5, "slow": 5, "above33": 4, "partial": 0} |

## FB-380: Unity933family CodexLoad933SecondA-private (open)

**Where:** Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save933/BudgetA/CodexLoad933SecondA-private.json | 20.415 | {"count": 36, "slow": 1, "above33": 0, "partial": 0} |

## FB-381: Unity933family CodexLoad933SecondA-title-mixed (open)

**Where:** Mixed bootstrap/Title/SAVE/confirmation journal plus explicitly labelled private first construction. Ordinary Title/SAVE intervals remain active hard-gate observations, not setup exemptions. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `0f175782d034cf22e56a7bc8`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save933/BudgetA/CodexLoad933SecondA-title-mixed.json | 52892.572 | {"count": 4717, "slow": 17, "above33": 4, "partial": 0} |

## FB-382: Unity933family CodexLoad933SecondA-first-restored-mixed (open)

**Where:** Mixed first restored Workshop/System/SAVE UI intervals plus explicitly labelled private second-construction handoff. Do not exempt ordinary UI. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `482ef498e0826bd21311ea93`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save933/BudgetA/CodexLoad933SecondA-first-restored-mixed.json | 52180.977 | {"count": 4914, "slow": 17, "above33": 1, "partial": 0} |

## FB-383: Unity933family CodexLoad933SecondA-second-active (open)

**Where:** Second restored Town normal Unity active intervals. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save933/BudgetA/CodexLoad933SecondA-second-active.json | 19.732 | {"count": 1466, "slow": 1, "above33": 0, "partial": 0} |

## FB-384: Unity933family CodexLoad933SecondA-second-private (open)

**Where:** Second private candidate complete passes: first64 plus all slow exports. Not normal active or2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `1eb7b679075294cdad146837`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save933/BudgetA/CodexLoad933SecondA-second-private.json | 43.941 | {"count": 38, "slow": 1, "above33": 1, "partial": 0} |

## FB-385: Unity933family CodexLoad933SecondA-post-frame-observer (open)

**Where:** Every exported post-frame diagnostic observer interval above16.67ms;not VM/render duration and not a blanket exemption for ordinary journal stalls. Earlier runs remain unattributed.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `abba93fb92703885a445a262`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save933/BudgetA/CodexLoad933SecondA-post-frame-observer.json | 592.843 | {"count": 5, "slow": 5, "above33": 4, "partial": 0} |

## FB-386: Unity934family CodexLoad934CostsA-private (open)

**Where:** Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `0dadc0a978b116be79c781c5`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save934/BudgetA/CodexLoad934CostsA-private.json | 44.068 | {"count": 36, "slow": 1, "above33": 1, "partial": 0} |

## FB-387: Unity934family CodexLoad934CostsA-title-mixed (open)

**Where:** Mixed bootstrap/Title/SAVE/confirmation journal plus explicitly labelled private first construction. Ordinary Title/SAVE intervals remain active hard-gate observations, not setup exemptions. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `a1a9d36780f04ac1e2972664`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save934/BudgetA/CodexLoad934CostsA-title-mixed.json | 49570.571 | {"count": 4648, "slow": 24, "above33": 4, "partial": 0} |

## FB-388: Unity934family CodexLoad934CostsA-first-restored-mixed (open)

**Where:** Mixed first restored Workshop/System/SAVE UI intervals plus explicitly labelled private second-construction handoff. Do not exempt ordinary UI. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `e488fd13414a251e93083437`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save934/BudgetA/CodexLoad934CostsA-first-restored-mixed.json | 49057.359 | {"count": 5110, "slow": 14, "above33": 1, "partial": 0} |

## FB-389: Unity934family CodexLoad934CostsA-second-active (open)

**Where:** Second restored Town normal Unity active intervals. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save934/BudgetA/CodexLoad934CostsA-second-active.json | 15.420 | {"count": 1727, "slow": 0, "above33": 0, "partial": 0} |

## FB-390: Unity934family CodexLoad934CostsA-second-private (open)

**Where:** Second private candidate complete passes: first64 plus all slow exports. Not normal active or2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `1861938519befa5ac2b0333b`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save934/BudgetA/CodexLoad934CostsA-second-private.json | 112.471 | {"count": 28, "slow": 1, "above33": 1, "partial": 0} |

## FB-391: Unity934family CodexLoad934CostsA-post-frame-observer (open)

**Where:** Every exported post-frame diagnostic observer interval above16.67ms;not VM/render duration and not a blanket exemption for ordinary journal stalls. Earlier runs remain unattributed.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `8b6ec1e3f0de7589028283d8`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save934/BudgetA/CodexLoad934CostsA-post-frame-observer.json | 703.435 | {"count": 5, "slow": 5, "above33": 4, "partial": 0} |

## FB-392: Unity935family CodexLoad935CostsA-private (open)

**Where:** Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save935/BudgetA/CodexLoad935CostsA-private.json | 26.481 | {"count": 33, "slow": 1, "above33": 0, "partial": 0} |

## FB-393: Unity935family CodexLoad935CostsA-title-mixed (open)

**Where:** Mixed bootstrap/Title/SAVE/confirmation journal plus explicitly labelled private first construction. Ordinary Title/SAVE intervals remain active hard-gate observations, not setup exemptions. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `487c2973a22a7a8f1a994a88`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save935/BudgetA/CodexLoad935CostsA-title-mixed.json | 28707.823 | {"count": 4764, "slow": 17, "above33": 5, "partial": 0} |

## FB-394: Unity935family CodexLoad935CostsA-first-restored-mixed (open)

**Where:** Mixed first restored Workshop/System/SAVE UI intervals plus explicitly labelled private second-construction handoff. Do not exempt ordinary UI. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `e411037f0c05e60514a3e96b`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save935/BudgetA/CodexLoad935CostsA-first-restored-mixed.json | 28254.735 | {"count": 4918, "slow": 18, "above33": 2, "partial": 0} |

## FB-395: Unity935family CodexLoad935CostsA-second-active (open)

**Where:** Second restored Town normal Unity active intervals. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save935/BudgetA/CodexLoad935CostsA-second-active.json | 25.732 | {"count": 1958, "slow": 1, "above33": 0, "partial": 0} |

## FB-396: Unity935family CodexLoad935CostsA-second-private (open)

**Where:** Second private candidate complete passes: first64 plus all slow exports. Not normal active or2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `838cdda4be4e9c8fbf9dd0a0`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save935/BudgetA/CodexLoad935CostsA-second-private.json | 73.198 | {"count": 34, "slow": 1, "above33": 1, "partial": 0} |

## FB-397: Unity935family CodexLoad935CostsA-post-frame-observer (open)

**Where:** Every exported post-frame diagnostic observer interval above16.67ms;not VM/render duration and not a blanket exemption for ordinary journal stalls. Earlier runs remain unattributed.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `44d7883a087482a745212a11`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save935/BudgetA/CodexLoad935CostsA-post-frame-observer.json | 1242.316 | {"count": 6, "slow": 6, "above33": 5, "partial": 0} |

## FB-398: Unity935family CodexLoad935MessageA-private (open)

**Where:** Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save935/BudgetA/CodexLoad935MessageA-private.json | 22.191 | {"count": 1, "slow": 1, "above33": 0, "partial": 0} |

## FB-399: Unity935family CodexLoad935MessageA-title-mixed (open)

**Where:** Mixed bootstrap/Title/SAVE/confirmation journal plus explicitly labelled private first construction. Ordinary Title/SAVE intervals remain active hard-gate observations, not setup exemptions. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `8617c6e0ae7b4ca55544b4eb`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save935/BudgetA/CodexLoad935MessageA-title-mixed.json | 26564.631 | {"count": 4539, "slow": 21, "above33": 4, "partial": 0} |

## FB-400: Unity935family CodexLoad935MessageA-single-active (open)

**Where:** Restored guarded single-save normal Unity active intervals; no protected output. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save935/BudgetA/CodexLoad935MessageA-single-active.json | 13.241 | {"count": 261, "slow": 0, "above33": 0, "partial": 0} |

## FB-401: Unity935family private-934-HeadlessB (open)

**Where:** Isolated genuine32 font-preparation probe and complete private first-outcome passes; synthetic constructor caller, not normal Unity or loading acceptance. First64 plus all slow passes retained.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save935/BudgetA/private-934-HeadlessB.json | 21.983 | {"count": 5, "slow": 1, "above33": 0, "partial": 0} |

## FB-402: Unity935family private-935-HeadlessA (open)

**Where:** Isolated genuine32 font-preparation probe and complete private first-outcome passes; synthetic constructor caller, not normal Unity or loading acceptance. First64 plus all slow passes retained.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `8332127be582c14a4508b02a`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save935/BudgetA/private-935-HeadlessA.json | 75.678 | {"count": 5, "slow": 1, "above33": 1, "partial": 0} |

## FB-403: Unity935family private-935-HeadlessB (open)

**Where:** Isolated genuine32 font-preparation probe and complete private first-outcome passes; synthetic constructor caller, not normal Unity or loading acceptance. First64 plus all slow passes retained.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save935/BudgetA/private-935-HeadlessB.json | 21.936 | {"count": 5, "slow": 1, "above33": 0, "partial": 0} |

## FB-404: Private font preparation 936 HeadlessB fontRegion (open)

**Where:** Complete private original32 firstoutcome frames;first64plusallslow,not activeUnity.

**Likely cause:** Retained setup/driver/native raster cost;attribution unestablished.

**Likely solution:** Keep setup/private costs separate;actual rendered-controllable loading and ordinary active budgets still require their own proof.

Registered failures: `7b8049d4a8a296102f58bba5`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/PrivateBudgetA/936-HeadlessB-fontRegion.json | 43.691 | complete=5,slow=1,above33=1 |

## FB-405: Private font preparation 937 HeadlessA fontRegion (open)

**Where:** Complete private original32 firstoutcome frames;first64plusallslow,not activeUnity.

**Likely cause:** Retained setup/driver/native raster cost;attribution unestablished.

**Likely solution:** Keep setup/private costs separate;actual rendered-controllable loading and ordinary active budgets still require their own proof.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/PrivateBudgetA/937-HeadlessA-fontRegion.json | 23.689 | complete=5,slow=1,above33=0 |

## FB-406: Private font preparation 938 HeadlessA fontRegion (open)

**Where:** Complete private original32 firstoutcome frames;first64plusallslow,not activeUnity.

**Likely cause:** Retained setup/driver/native raster cost;attribution unestablished.

**Likely solution:** Keep setup/private costs separate;actual rendered-controllable loading and ordinary active budgets still require their own proof.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/PrivateBudgetA/938-HeadlessA-fontRegion.json | 21.931 | complete=5,slow=1,above33=0 |

## FB-407: Private font preparation 939 HeadlessB fontRegion (open)

**Where:** Complete private original32 firstoutcome frames;first64plusallslow,not activeUnity.

**Likely cause:** Retained setup/driver/native raster cost;attribution unestablished.

**Likely solution:** Keep setup/private costs separate;actual rendered-controllable loading and ordinary active budgets still require their own proof.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/PrivateBudgetA/939-HeadlessB-fontRegion.json | 28.608 | complete=6,slow=1,above33=0 |

## FB-408: Private font preparation 940 HeadlessA fontOriginal (open)

**Where:** Complete private original32 firstoutcome frames;first64plusallslow,not activeUnity.

**Likely cause:** Retained setup/driver/native raster cost;attribution unestablished.

**Likely solution:** Keep setup/private costs separate;actual rendered-controllable loading and ordinary active budgets still require their own proof.

Registered failures: `5510bf7fb30126a138bf9869`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/PrivateBudgetA/940-HeadlessA-fontOriginal.json | 36.140 | complete=6,slow=1,above33=1 |

## FB-409: Private font preparation 940 HeadlessA fontRegion (open)

**Where:** Complete private original32 firstoutcome frames;first64plusallslow,not activeUnity.

**Likely cause:** Retained setup/driver/native raster cost;attribution unestablished.

**Likely solution:** Keep setup/private costs separate;actual rendered-controllable loading and ordinary active budgets still require their own proof.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/PrivateBudgetA/940-HeadlessA-fontRegion.json | 24.640 | complete=5,slow=1,above33=0 |

## FB-410: Private font preparation 940 HeadlessB fontOriginal (open)

**Where:** Complete private original32 firstoutcome frames;first64plusallslow,not activeUnity.

**Likely cause:** Retained setup/driver/native raster cost;attribution unestablished.

**Likely solution:** Keep setup/private costs separate;actual rendered-controllable loading and ordinary active budgets still require their own proof.

Registered failures: `509fe2c22364eb2b2cafa239`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/PrivateBudgetA/940-HeadlessB-fontOriginal.json | 54.132 | complete=5,slow=1,above33=1 |

## FB-411: Private font preparation 940 HeadlessB fontRegion (open)

**Where:** Complete private original32 firstoutcome frames;first64plusallslow,not activeUnity.

**Likely cause:** Retained setup/driver/native raster cost;attribution unestablished.

**Likely solution:** Keep setup/private costs separate;actual rendered-controllable loading and ordinary active budgets still require their own proof.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/PrivateBudgetA/940-HeadlessB-fontRegion.json | 22.142 | complete=5,slow=1,above33=0 |

## FB-412: Unity940family CodexLoad940CostsA-private (open)

**Where:** Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/BudgetA/CodexLoad940CostsA-private.json | 23.140 | {"count": 36, "slow": 1, "above33": 0, "partial": 0} |

## FB-413: Unity940family CodexLoad940CostsA-title-mixed (open)

**Where:** Mixed bootstrap/Title/SAVE/confirmation journal plus explicitly labelled private first construction. Ordinary Title/SAVE intervals remain active hard-gate observations, not setup exemptions. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `008798d75703f7c6e9d11311`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/BudgetA/CodexLoad940CostsA-title-mixed.json | 27020.002 | {"count": 4482, "slow": 26, "above33": 6, "partial": 0} |

## FB-414: Unity940family CodexLoad940CostsA-first-restored-mixed (open)

**Where:** Mixed first restored Workshop/System/SAVE UI intervals plus explicitly labelled private second-construction handoff. Do not exempt ordinary UI. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `abeb55b78b47baa05a361af4`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/BudgetA/CodexLoad940CostsA-first-restored-mixed.json | 25511.188 | {"count": 4583, "slow": 16, "above33": 3, "partial": 0} |

## FB-415: Unity940family CodexLoad940CostsA-second-active (open)

**Where:** Second restored Town normal Unity active intervals. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/BudgetA/CodexLoad940CostsA-second-active.json | 16.466 | {"count": 1796, "slow": 0, "above33": 0, "partial": 0} |

## FB-416: Unity940family CodexLoad940CostsA-second-private (open)

**Where:** Second private candidate complete passes: first64 plus all slow exports. Not normal active or2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `d7b9e848e29d2e9e2ffc90ef`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/BudgetA/CodexLoad940CostsA-second-private.json | 56.600 | {"count": 37, "slow": 1, "above33": 1, "partial": 0} |

## FB-417: Unity940family CodexLoad940CostsA-post-frame-observer (open)

**Where:** Every exported post-frame diagnostic observer interval above16.67ms;not VM/render duration and not a blanket exemption for ordinary journal stalls. Earlier runs remain unattributed.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `faf2d70a54c37d00aca0b6da`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/BudgetA/CodexLoad940CostsA-post-frame-observer.json | 648.083 | {"count": 5, "slow": 5, "above33": 4, "partial": 0} |

## FB-418: Unity940family CodexLoad940MessageA-private (open)

**Where:** Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/BudgetA/CodexLoad940MessageA-private.json | 6.781 | {"count": 1, "slow": 0, "above33": 0, "partial": 0} |

## FB-419: Unity940family CodexLoad940MessageA-title-mixed (open)

**Where:** Mixed bootstrap/Title/SAVE/confirmation journal plus explicitly labelled private first construction. Ordinary Title/SAVE intervals remain active hard-gate observations, not setup exemptions. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `876816ff5350214708a893f2`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/BudgetA/CodexLoad940MessageA-title-mixed.json | 22241.014 | {"count": 4536, "slow": 19, "above33": 4, "partial": 0} |

## FB-420: Unity940family CodexLoad940MessageA-single-active (open)

**Where:** Restored guarded single-save normal Unity active intervals; no protected output. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/BudgetA/CodexLoad940MessageA-single-active.json | 14.070 | {"count": 249, "slow": 0, "above33": 0, "partial": 0} |

## FB-421: Unity940family CodexLoad940MapA-private (open)

**Where:** Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `10e7a739e5563367aa33be23`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/BudgetA/CodexLoad940MapA-private.json | 60.665 | {"count": 13, "slow": 1, "above33": 1, "partial": 0} |

## FB-422: Unity940family CodexLoad940MapA-title-mixed (open)

**Where:** Mixed bootstrap/Title/SAVE/confirmation journal plus explicitly labelled private first construction. Ordinary Title/SAVE intervals remain active hard-gate observations, not setup exemptions. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `924826ce88a9c0b7a7a16168`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/BudgetA/CodexLoad940MapA-title-mixed.json | 22097.372 | {"count": 4279, "slow": 16, "above33": 4, "partial": 0} |

## FB-423: Unity940family CodexLoad940MapA-single-active (open)

**Where:** Restored guarded single-save normal Unity active intervals; no protected output. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `072c4b75db0fd3b9fa98b7e1`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/BudgetA/CodexLoad940MapA-single-active.json | 36.855 | {"count": 3102, "slow": 4, "above33": 1, "partial": 0} |

## FB-424: Unity940family CodexLoad940FieldA-private (open)

**Where:** Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `b7e9839c49502b04333e64fc`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/BudgetA/CodexLoad940FieldA-private.json | 62.895 | {"count": 33, "slow": 1, "above33": 1, "partial": 0} |

## FB-425: Unity940family CodexLoad940FieldA-title-mixed (open)

**Where:** Mixed bootstrap/Title/SAVE/confirmation journal plus explicitly labelled private first construction. Ordinary Title/SAVE intervals remain active hard-gate observations, not setup exemptions. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `38a964979f268438688f9bc9`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/BudgetA/CodexLoad940FieldA-title-mixed.json | 29100.767 | {"count": 4373, "slow": 25, "above33": 4, "partial": 0} |

## FB-426: Unity940family CodexLoad940FieldA-single-active (open)

**Where:** Restored guarded single-save normal Unity active intervals; no protected output. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save940/BudgetA/CodexLoad940FieldA-single-active.json | 17.375 | {"count": 3806, "slow": 3, "above33": 0, "partial": 0} |

## FB-427: Save943-944 943A-first (open)

**Where:** Private headless complete first-outcome/ordinary GameSession passes;first64 and every slow pass exported by probe. No actualUnity/native/2s/C3 acceptance. Metadata/report I/O may overlap this uncontrolled diagnostic run;no controlled benchmark claim.

**Likely cause:** Private native first publication/setup or ordinary owner pass;attribution not established. Missing failed-run exports remain unknown.

**Likely solution:** Retain every slow complete pass,fix export-before-refusal and distinguish private setup from real Unity frames;no earlier native/performance failure closure.

Registered failures: `6ce9b9dac96436c9261f4eb6`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save944/PrivateBudgetA/943A-first.json | 78.804 | {"total": null, "exported": 5, "slow": 1, "above33": 1, "partial": 0} |

## FB-428: Save943-944 943A-action (open)

**Where:** Private headless complete first-outcome/ordinary GameSession passes;first64 and every slow pass exported by probe. No actualUnity/native/2s/C3 acceptance. Metadata/report I/O may overlap this uncontrolled diagnostic run;no controlled benchmark claim.

**Likely cause:** Private native first publication/setup or ordinary owner pass;attribution not established. Missing failed-run exports remain unknown.

**Likely solution:** Retain every slow complete pass,fix export-before-refusal and distinguish private setup from real Unity frames;no earlier native/performance failure closure.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save944/PrivateBudgetA/943A-action.json | 14.635 | {"total": 2824, "exported": 65, "slow": 0, "above33": 0, "partial": 0} |

## FB-429: Save943-944 944A-first-unmeasured (open)

**Where:** Private headless complete first-outcome/ordinary GameSession passes;first64 and every slow pass exported by probe. No actualUnity/native/2s/C3 acceptance. Metadata/report I/O may overlap this uncontrolled diagnostic run;no controlled benchmark claim.

**Likely cause:** Private native first publication/setup or ordinary owner pass;attribution not established. Missing failed-run exports remain unknown.

**Likely solution:** Retain every slow complete pass,fix export-before-refusal and distinguish private setup from real Unity frames;no earlier native/performance failure closure.

Registered failures: `e0d975facef8eb2aeef5dfe2`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save944/PrivateBudgetA/944A-first-unmeasured.json | unmeasured | {"total": null, "exported": 0, "slow": 0, "above33": 0, "partial": 1} |

## FB-430: Save943-944 944B-first (open)

**Where:** Private headless complete first-outcome/ordinary GameSession passes;first64 and every slow pass exported by probe. No actualUnity/native/2s/C3 acceptance. Metadata/report I/O may overlap this uncontrolled diagnostic run;no controlled benchmark claim.

**Likely cause:** Private native first publication/setup or ordinary owner pass;attribution not established. Missing failed-run exports remain unknown.

**Likely solution:** Retain every slow complete pass,fix export-before-refusal and distinguish private setup from real Unity frames;no earlier native/performance failure closure.

Registered failures: `8cb93946c9dd9956ec8158de`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save944/PrivateBudgetA/944B-first.json | 38.639 | {"total": 5, "exported": 5, "slow": 1, "above33": 1, "partial": 0} |

## FB-431: Save943-944 944B-action (open)

**Where:** Private headless complete first-outcome/ordinary GameSession passes;first64 and every slow pass exported by probe. No actualUnity/native/2s/C3 acceptance. Metadata/report I/O may overlap this uncontrolled diagnostic run;no controlled benchmark claim.

**Likely cause:** Private native first publication/setup or ordinary owner pass;attribution not established. Missing failed-run exports remain unknown.

**Likely solution:** Retain every slow complete pass,fix export-before-refusal and distinguish private setup from real Unity frames;no earlier native/performance failure closure.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save944/PrivateBudgetA/944B-action.json | 5.793 | {"total": 1530, "exported": 65, "slow": 0, "above33": 0, "partial": 0} |

## FB-432: Unity944family CodexLoad944CostsA-private (open)

**Where:** Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save944/BudgetA/CodexLoad944CostsA-private.json | 22.651 | {"count": 34, "slow": 1, "above33": 0, "partial": 0} |

## FB-433: Unity944family CodexLoad944CostsA-title-mixed (open)

**Where:** Mixed bootstrap/Title/SAVE/confirmation journal plus explicitly labelled private first construction. Ordinary Title/SAVE intervals remain active hard-gate observations, not setup exemptions. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `b205f67ae1b29c1236f97247`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save944/BudgetA/CodexLoad944CostsA-title-mixed.json | 38082.373 | {"count": 2051, "slow": 35, "above33": 13, "partial": 0} |

## FB-434: Unity944family CodexLoad944CostsA-first-restored-mixed (open)

**Where:** Mixed first restored Workshop/System/SAVE UI intervals plus explicitly labelled private second-construction handoff. Do not exempt ordinary UI. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `5715e00ff69bbb11242331c5`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save944/BudgetA/CodexLoad944CostsA-first-restored-mixed.json | 33389.903 | {"count": 2025, "slow": 16, "above33": 3, "partial": 0} |

## FB-435: Unity944family CodexLoad944CostsA-second-active (open)

**Where:** Second restored Town normal Unity active intervals. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save944/BudgetA/CodexLoad944CostsA-second-active.json | 20.637 | {"count": 659, "slow": 2, "above33": 0, "partial": 0} |

## FB-436: Unity944family CodexLoad944CostsA-second-private (open)

**Where:** Second private candidate complete passes: first64 plus all slow exports. Not normal active or2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save944/BudgetA/CodexLoad944CostsA-second-private.json | 23.700 | {"count": 36, "slow": 1, "above33": 0, "partial": 0} |

## FB-437: Unity944family CodexLoad944CostsA-post-frame-observer (open)

**Where:** Every exported post-frame diagnostic observer interval above16.67ms;not VM/render duration and not a blanket exemption for ordinary journal stalls. Earlier runs remain unattributed.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `bcf3db587efe364a94a50538`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save944/BudgetA/CodexLoad944CostsA-post-frame-observer.json | 961.413 | {"count": 5, "slow": 5, "above33": 4, "partial": 0} |

## FB-438: Unity944family CodexLoad944MessageA-private (open)

**Where:** Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save944/BudgetA/CodexLoad944MessageA-private.json | 8.664 | {"count": 1, "slow": 0, "above33": 0, "partial": 0} |

## FB-439: Unity944family CodexLoad944MessageA-title-mixed (open)

**Where:** Mixed bootstrap/Title/SAVE/confirmation journal plus explicitly labelled private first construction. Ordinary Title/SAVE intervals remain active hard-gate observations, not setup exemptions. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `ffb94fa8bcf2e5f284a2c174`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save944/BudgetA/CodexLoad944MessageA-title-mixed.json | 32672.367 | {"count": 2119, "slow": 35, "above33": 7, "partial": 0} |

## FB-440: Unity944family CodexLoad944MessageA-single-active (open)

**Where:** Restored guarded single-save normal Unity active intervals; no protected output. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save944/BudgetA/CodexLoad944MessageA-single-active.json | 16.678 | {"count": 188, "slow": 1, "above33": 0, "partial": 0} |

## FB-441: Unity944family CodexLoad944MapA-private (open)

**Where:** Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `a01b89a6ca0784a76405a96e`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save944/BudgetA/CodexLoad944MapA-private.json | 44.222 | {"count": 12, "slow": 1, "above33": 1, "partial": 0} |

## FB-442: Unity944family CodexLoad944MapA-title-mixed (open)

**Where:** Mixed bootstrap/Title/SAVE/confirmation journal plus explicitly labelled private first construction. Ordinary Title/SAVE intervals remain active hard-gate observations, not setup exemptions. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `485bb5ef8350e8f632d517ae`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save944/BudgetA/CodexLoad944MapA-title-mixed.json | 39372.010 | {"count": 2337, "slow": 42, "above33": 10, "partial": 0} |

## FB-443: Unity944family CodexLoad944MapA-single-active (open)

**Where:** Restored guarded single-save normal Unity active intervals; no protected output. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save944/BudgetA/CodexLoad944MapA-single-active.json | 25.322 | {"count": 1265, "slow": 3, "above33": 0, "partial": 0} |

## FB-444: Unity944family CodexLoad944FieldA-private (open)

**Where:** Complete private candidate passes: first64 plus every slow exported pass before replacement. Not normal active/native/2s acceptance.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `b5c75dbe785700f243ea9ae6`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save944/BudgetA/CodexLoad944FieldA-private.json | 37.769 | {"count": 34, "slow": 2, "above33": 1, "partial": 0} |

## FB-445: Unity944family CodexLoad944FieldA-title-mixed (open)

**Where:** Mixed bootstrap/Title/SAVE/confirmation journal plus explicitly labelled private first construction. Ordinary Title/SAVE intervals remain active hard-gate observations, not setup exemptions. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

Registered failures: `fcded49e81da5751b637fd41`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save944/BudgetA/CodexLoad944FieldA-title-mixed.json | 51908.474 | {"count": 2067, "slow": 29, "above33": 7, "partial": 0} |

## FB-446: Unity944family CodexLoad944FieldA-single-active (open)

**Where:** Restored guarded single-save normal Unity active intervals; no protected output. All complete exported rows retained; partial rows separately unaccepted.

**Likely cause:** Observed setup/private/active cost; attribution not established. Failed exception intervals are incomplete, never accepted as fast frames.

**Likely solution:** Retain every exported slow frame and partial row, attribute before optimization. No native/whole-corpus/2s/C3 acceptance or closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save944/BudgetA/CodexLoad944FieldA-single-active.json | 30.620 | {"count": 1200, "slow": 3, "above33": 0, "partial": 0} |

## FB-447: Unity945family CodexLoad945SaveA-private (open)

**Where:** Private candidate passes before replacement (first 64 plus every slow pass); not active gameplay. Source run failed (exit 1).

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames.

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945SaveA/Player.log | 24.137 | {"count": 31, "slow": 1, "above33": 0, "partial": 0, "sha256": "ae8822e16670a616a77b60d91f95a81057605ca6c5b3d8f27f14fcbea6c38c2e", "slowFrames": "24.137 STUDIO.BIN@4288"} |

## FB-448: Unity945family CodexLoad945SaveA-title-mixed (open)

**Where:** Bootstrap, Title, SAVE and confirmation frames plus the labelled private construction handoff. Ordinary Title/SAVE frames stay hard-gate observations. Source run failed (exit 1).

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames. Hard-gate values are not yet in the failure registry (registry was outside this review).

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945SaveA/frame-journal.tsv | 25396.614 | {"count": 4118, "slow": 23, "above33": 5, "partial": 0, "sha256": "494cd787d97a6b3ca2585af1456a4a1eaa303093c14486716859453b4b98e9bf", "ordinarySlow": 17, "ordinaryAbove33": 3, "slowFrames": "96.745 #1 LOGO.BIN@28C; 22.957 #2 LOGO.BIN@28C; 28.336 #44 LOGO.BIN@28C; 23.082 #54 LOGO.BIN@28C; 17.224 #138 LOGO.BIN@28C; 19.589 #1681 TITLE.BIN@26D0; 57.214 #1734 TITLE.BIN@41C; 35.551 #3158 SAVE.BIN@B0C; 37.443 #3600 SAVE.BIN@B0C; 18.527 #3841 SBUNKIMOVE.BIN@678; 18.204 #4043 SBUNKIMOVE.BIN@900; 21.597 #4057 SBUNKIMOVE.BIN@5E0; 30.952 #4077 SAVE.BIN@8138; 16.899 #4083 SAVE.BIN@8138; 16.968 #4088 SAVE.BIN@8138; 17.668 #4097 SAVE.BIN@8138; 17.122 #4102 SAVE.BIN@8138; 17.152 #4105 SAVE.BIN@8138; 16.881 #4108 SAVE.BIN@8138; 17.455 #4109 SAVE.BIN@8138; 17.688 #4111 SAVE.BIN@8138; 18.731 #4115 SAVE.BIN@8138; 25396.614 #4118 SAVE.BIN@2D28 handoff"} |

## FB-449: Unity945family CodexLoad945SaveA-first-restored-mixed (open)

**Where:** First restored Workshop/System/SAVE frames plus, in the two-load run, the labelled second construction handoff. Ordinary UI is not exempt. Source run failed (exit 1). One partial exception row is not accepted as a fast frame.

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames.

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945SaveA/Reference/restore932-first-frame-journal.tsv | 11.153 | {"count": 3430, "slow": 0, "above33": 0, "partial": 1, "sha256": "1fbcc5cae87308ec48c74c6c16e3280c88cb3f4b2130c459238c81216a3405f7", "ordinarySlow": 0, "ordinaryAbove33": 0, "slowFrames": ""} |

## FB-450: Unity945family CodexLoad945SaveA-post-frame-observer (open)

**Where:** Post-frame diagnostic observer intervals above 16.67 ms; not VM or render time. Source run failed (exit 1).

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames. Hard-gate values are not yet in the failure registry (registry was outside this review).

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945SaveA/Player.log | 690.871 | {"count": 3, "slow": 3, "above33": 2, "partial": 0, "sha256": "ae8822e16670a616a77b60d91f95a81057605ca6c5b3d8f27f14fcbea6c38c2e", "slowFrames": "29.055 LOGO.BIN@652; 54.127 TITLE.BIN@1052; 690.871 SAVE.BIN@11560"} |

## FB-451: Unity945family CodexLoad945SaveC-private (open)

**Where:** Private candidate passes before replacement (first 64 plus every slow pass); not active gameplay. Source run completed, first verifier failed (exit 1).

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames.

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945SaveC/Player.log | 25.270 | {"count": 34, "slow": 1, "above33": 0, "partial": 0, "sha256": "3178f2972181159d385077aed39a1ad065b5d0ba2ba3bf636c8e2a849e2308a2", "slowFrames": "25.270 STUDIO.BIN@4288"} |

## FB-452: Unity945family CodexLoad945SaveC-title-mixed (open)

**Where:** Bootstrap, Title, SAVE and confirmation frames plus the labelled private construction handoff. Ordinary Title/SAVE frames stay hard-gate observations. Source run completed, first verifier failed (exit 1).

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames. Hard-gate values are not yet in the failure registry (registry was outside this review).

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945SaveC/frame-journal.tsv | 25353.725 | {"count": 4507, "slow": 17, "above33": 4, "partial": 0, "sha256": "2e1e24bb015ed0697ed3b1b0084857e190118fa55d6fb9b6b258cc1706754936", "ordinarySlow": 13, "ordinaryAbove33": 2, "slowFrames": "96.822 #1 LOGO.BIN@28C; 21.551 #2 LOGO.BIN@28C; 18.991 #3 LOGO.BIN@28C; 19.089 #1428 TITLE.BIN@26D0; 58.659 #1481 TITLE.BIN@41C; 33.985 #3239 SAVE.BIN@B0C; 19.463 #3982 SBUNKIMOVE.BIN@678; 22.176 #4446 SBUNKIMOVE.BIN@5E0; 29.990 #4466 SAVE.BIN@8138; 17.036 #4472 SAVE.BIN@8138; 16.748 #4477 SAVE.BIN@8138; 16.899 #4480 SAVE.BIN@8138; 25.058 #4482 SAVE.BIN@8138; 16.742 #4490 SAVE.BIN@8138; 16.788 #4495 SAVE.BIN@8138; 17.735 #4503 SAVE.BIN@8138; 25353.725 #4507 SAVE.BIN@2D28 handoff"} |

## FB-453: Unity945family CodexLoad945SaveC-first-restored-mixed (open)

**Where:** First restored Workshop/System/SAVE frames plus, in the two-load run, the labelled second construction handoff. Ordinary UI is not exempt. Source run completed, first verifier failed (exit 1).

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames. Hard-gate values are not yet in the failure registry (registry was outside this review).

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945SaveC/Reference/restore932-first-frame-journal.tsv | 42.604 | {"count": 4121, "slow": 7, "above33": 1, "partial": 0, "sha256": "ab385b0f4af8b7ffc40361dd8f37078d11bd20f9bd2e0184cb832c3e6746b828", "ordinarySlow": 7, "ordinaryAbove33": 1, "slowFrames": "17.520 #3908 SBUNKIMOVE.BIN@678; 19.715 #3911 SBUNKIMOVE.BIN@678; 22.520 #3923 SBUNKI.BIN@CA8; 42.604 #4090 SBUNKIMOVE.BIN@900; 17.481 #4091 SBUNKIMOVE.BIN@900; 21.518 #4101 SBUNKIMOVE.BIN@5E0; 18.085 #4121 SAVE.BIN@33F0"} |

## FB-454: Unity945family CodexLoad945SaveC-post-frame-observer (open)

**Where:** Post-frame diagnostic observer intervals above 16.67 ms; not VM or render time. Source run completed, first verifier failed (exit 1).

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames. Hard-gate values are not yet in the failure registry (registry was outside this review).

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945SaveC/Player.log | 1748.772 | {"count": 4, "slow": 4, "above33": 3, "partial": 0, "sha256": "3178f2972181159d385077aed39a1ad065b5d0ba2ba3bf636c8e2a849e2308a2", "slowFrames": "25.783 LOGO.BIN@652; 55.663 TITLE.BIN@1052; 604.856 SAVE.BIN@11560; 1748.772 SAVE.BIN@13296"} |

## FB-455: Unity945family CodexLoad945CostsA-private (open)

**Where:** Private candidate passes before replacement (first 64 plus every slow pass); not active gameplay.

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames.

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945CostsA/Player.log | 24.460 | {"count": 37, "slow": 1, "above33": 0, "partial": 0, "sha256": "c3cf93ca0c7413cccfb62b360bf4de2d94d3f44f539a10953c132f88209b068e", "slowFrames": "24.460 STUDIO.BIN@4288"} |

## FB-456: Unity945family CodexLoad945CostsA-title-mixed (open)

**Where:** Bootstrap, Title, SAVE and confirmation frames plus the labelled private construction handoff. Ordinary Title/SAVE frames stay hard-gate observations.

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames. Hard-gate values are not yet in the failure registry (registry was outside this review).

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945CostsA/frame-journal.tsv | 24308.923 | {"count": 4346, "slow": 20, "above33": 4, "partial": 0, "sha256": "80dfe6b02631d2f00555e7433cc8821e0f08807f2df0a47cd87e60539488a79e", "ordinarySlow": 13, "ordinaryAbove33": 2, "slowFrames": "94.834 #1 LOGO.BIN@28C; 27.680 #2 LOGO.BIN@28C; 26.049 #22 LOGO.BIN@28C; 25.772 #48 LOGO.BIN@28C; 26.717 #115 LOGO.BIN@28C; 17.409 #722 LOGO.BIN@318; 20.265 #1341 TITLE.BIN@26D0; 22.504 #1342 TITLE.BIN@26D0; 57.513 #1394 TITLE.BIN@41C; 34.291 #3150 SAVE.BIN@B0C; 18.233 #3882 SBUNKIMOVE.BIN@678; 20.379 #4285 SBUNKIMOVE.BIN@5E0; 31.575 #4305 SAVE.BIN@8138; 18.761 #4311 SAVE.BIN@8138; 17.446 #4320 SAVE.BIN@8138; 16.714 #4323 SAVE.BIN@8138; 17.798 #4339 SAVE.BIN@8138; 17.660 #4341 SAVE.BIN@8138; 17.348 #4344 SAVE.BIN@8138; 24308.923 #4346 SAVE.BIN@2D28 handoff"} |

## FB-457: Unity945family CodexLoad945CostsA-first-restored-mixed (open)

**Where:** First restored Workshop/System/SAVE frames plus, in the two-load run, the labelled second construction handoff. Ordinary UI is not exempt.

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames. Hard-gate values are not yet in the failure registry (registry was outside this review).

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945CostsA/Reference/restore932-first-frame-journal.tsv | 23819.288 | {"count": 5105, "slow": 16, "above33": 1, "partial": 0, "sha256": "dc0a559d6d52e382739089bfb516ed2b87dab15fae3c78d28df823d80ba77381", "ordinarySlow": 15, "ordinaryAbove33": 0, "slowFrames": "17.320 #4617 SAVE.BIN@B0C; 17.990 #4739 SBUNKIMOVE.BIN@678; 17.418 #4743 SBUNKIMOVE.BIN@678; 26.264 #4757 SBUNKI.BIN@CA8; 20.595 #5037 SBUNKIMOVE.BIN@900; 22.646 #5047 SBUNKIMOVE.BIN@5E0; 25.744 #5048 SBUNKIMOVE.BIN@5E0; 30.703 #5064 SAVE.BIN@8138; 17.278 #5074 SAVE.BIN@8138; 17.168 #5076 SAVE.BIN@8138; 17.187 #5084 SAVE.BIN@8138; 17.290 #5092 SAVE.BIN@8138; 17.159 #5096 SAVE.BIN@8138; 17.138 #5099 SAVE.BIN@8138; 17.615 #5101 SAVE.BIN@8138; 23819.288 #5105 SAVE.BIN@2D28 handoff"} |

## FB-458: Unity945family CodexLoad945CostsA-second-active (open)

**Where:** Second restored Town, normal active Unity frames.

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames.

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945CostsA/Reference/second932/restore834-frame-journal.tsv | 15.021 | {"count": 1816, "slow": 0, "above33": 0, "partial": 0, "sha256": "3a33197f207c18c3dac4d1b3ffd910303bba386ace5eb3d7dab51a2aa181b0e3", "ordinarySlow": 0, "ordinaryAbove33": 0, "slowFrames": ""} |

## FB-459: Unity945family CodexLoad945CostsA-second-private (open)

**Where:** Second private candidate passes; not active gameplay.

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames. Hard-gate values are not yet in the failure registry (registry was outside this review).

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945CostsA/Player.log | 65.409 | {"count": 31, "slow": 1, "above33": 1, "partial": 0, "sha256": "c3cf93ca0c7413cccfb62b360bf4de2d94d3f44f539a10953c132f88209b068e", "slowFrames": "65.409 TOWN.BIN@2988"} |

## FB-460: Unity945family CodexLoad945CostsA-post-frame-observer (open)

**Where:** Post-frame diagnostic observer intervals above 16.67 ms; not VM or render time.

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames. Hard-gate values are not yet in the failure registry (registry was outside this review).

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945CostsA/Player.log | 920.261 | {"count": 5, "slow": 5, "above33": 4, "partial": 0, "sha256": "c3cf93ca0c7413cccfb62b360bf4de2d94d3f44f539a10953c132f88209b068e", "slowFrames": "23.933 LOGO.BIN@652; 54.454 TITLE.BIN@1052; 611.268 SAVE.BIN@11560; 920.261 SAVE.BIN@11560; 115.423 TOWN.BIN@2988"} |

## FB-461: Unity945family CodexLoad945MessageA-private (open)

**Where:** Private candidate passes before replacement (first 64 plus every slow pass); not active gameplay.

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames.

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945MessageA/Player.log | 6.217 | {"count": 1, "slow": 0, "above33": 0, "partial": 0, "sha256": "c6a929b3fa53cee9a9ac50bbdd86c5b6189ae7e45b92859209ca1b6f8249b2e1", "slowFrames": ""} |

## FB-462: Unity945family CodexLoad945MessageA-title-mixed (open)

**Where:** Bootstrap, Title, SAVE and confirmation frames plus the labelled private construction handoff. Ordinary Title/SAVE frames stay hard-gate observations.

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames. Hard-gate values are not yet in the failure registry (registry was outside this review).

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945MessageA/frame-journal.tsv | 22595.483 | {"count": 4935, "slow": 29, "above33": 3, "partial": 0, "sha256": "b5915f28919341928d33344af418b19efc6ecf72c25cf1249c51d1a387682015", "ordinarySlow": 21, "ordinaryAbove33": 1, "slowFrames": "90.267 #1 LOGO.BIN@28C; 28.201 #2 LOGO.BIN@28C; 22.031 #83 LOGO.BIN@28C; 18.932 #110 LOGO.BIN@28C; 18.784 #136 LOGO.BIN@28C; 21.641 #163 LOGO.BIN@28C; 18.617 #220 LOGO.BIN@28C; 19.432 #1602 TITLE.BIN@26D0; 55.059 #1655 TITLE.BIN@41C; 32.168 #3574 SAVE.BIN@B0C; 27.115 #4071 SAVE.BIN@B0C; 18.454 #4421 SBUNKIMOVE.BIN@678; 31.887 #4442 SBUNKIMOVE.BIN@900; 17.502 #4861 SBUNKIMOVE.BIN@900; 22.477 #4874 SBUNKIMOVE.BIN@5E0; 29.382 #4894 SAVE.BIN@8138; 17.210 #4895 SAVE.BIN@8138; 16.981 #4896 SAVE.BIN@8138; 16.844 #4898 SAVE.BIN@8138; 16.871 #4902 SAVE.BIN@8138; 18.024 #4909 SAVE.BIN@8138; 17.290 #4913 SAVE.BIN@8138; 17.330 #4915 SAVE.BIN@8138; 17.066 #4917 SAVE.BIN@8138; 16.744 #4923 SAVE.BIN@8138; 17.346 #4928 SAVE.BIN@8138; 17.305 #4930 SAVE.BIN@8138; 16.671 #4932 SAVE.BIN@8138; 22595.483 #4935 SAVE.BIN@2D28 handoff"} |

## FB-463: Unity945family CodexLoad945MessageA-single-active (open)

**Where:** Restored single-save session, normal active Unity frames; no protected output.

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames.

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945MessageA/Reference/restore834-frame-journal.tsv | 22.607 | {"count": 269, "slow": 3, "above33": 0, "partial": 0, "sha256": "59bcd2d817a9ead3bbd812103a38e4be77e6b1c7daafd71ecaa23be604761c49", "ordinarySlow": 3, "ordinaryAbove33": 0, "slowFrames": "19.832 #227 SC1150.BIN@2F970; 22.607 #229 BUNKIMOVE.BIN@678; 20.700 #249 BUNKIMOVE.BIN@900"} |

## FB-464: Unity945family CodexLoad945MapA-private (open)

**Where:** Private candidate passes before replacement (first 64 plus every slow pass); not active gameplay.

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames. Hard-gate values are not yet in the failure registry (registry was outside this review).

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945MapA/Player.log | 60.562 | {"count": 12, "slow": 1, "above33": 1, "partial": 0, "sha256": "4b281d5fc7613b500f9c9d528497dd3f49fdee5d7f24e6b1e4559e207a427c69", "slowFrames": "60.562 ALLMAP.BIN@7344"} |

## FB-465: Unity945family CodexLoad945MapA-title-mixed (open)

**Where:** Bootstrap, Title, SAVE and confirmation frames plus the labelled private construction handoff. Ordinary Title/SAVE frames stay hard-gate observations.

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames. Hard-gate values are not yet in the failure registry (registry was outside this review).

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945MapA/frame-journal.tsv | 23314.316 | {"count": 4039, "slow": 20, "above33": 4, "partial": 0, "sha256": "5777248a38cdb1c8115690d87f8f16ca76898bf3cf74bd90499f56b3bdd51c32", "ordinarySlow": 14, "ordinaryAbove33": 2, "slowFrames": "91.042 #1 LOGO.BIN@28C; 27.049 #2 LOGO.BIN@28C; 18.865 #24 LOGO.BIN@28C; 21.432 #95 LOGO.BIN@28C; 25.330 #186 LOGO.BIN@28C; 20.228 #1228 TITLE.BIN@26D0; 60.263 #1281 TITLE.BIN@41C; 35.913 #3151 SAVE.BIN@B0C; 18.755 #3579 SBUNKIMOVE.BIN@678; 23.875 #3611 SBUNKI.BIN@CA8; 16.885 #3965 SBUNKIMOVE.BIN@900; 23.225 #3978 SBUNKIMOVE.BIN@5E0; 31.692 #3998 SAVE.BIN@8138; 16.869 #4002 SAVE.BIN@8138; 17.264 #4004 SAVE.BIN@8138; 17.286 #4006 SAVE.BIN@8138; 17.915 #4012 SAVE.BIN@8138; 17.608 #4014 SAVE.BIN@8138; 16.742 #4019 SAVE.BIN@8138; 23314.316 #4039 SAVE.BIN@2D28 handoff"} |

## FB-466: Unity945family CodexLoad945MapA-single-active (open)

**Where:** Restored single-save session, normal active Unity frames; no protected output.

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames.

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945MapA/Reference/restore834-frame-journal.tsv | 17.278 | {"count": 2592, "slow": 1, "above33": 0, "partial": 0, "sha256": "180b6b7f6c9b31f2db226bad04b9d20436cf7ee9766909e7852b0f4b8b1af575", "ordinarySlow": 1, "ordinaryAbove33": 0, "slowFrames": "17.278 #1876 ENTERMAP.BIN@6E0"} |

## FB-467: Unity945family CodexLoad945FieldA-private (open)

**Where:** Private candidate passes before replacement (first 64 plus every slow pass); not active gameplay.

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames. Hard-gate values are not yet in the failure registry (registry was outside this review).

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945FieldA/Player.log | 65.422 | {"count": 35, "slow": 1, "above33": 1, "partial": 0, "sha256": "85139f19c3e60c94d3d9e25cbda1c06f5e95af3ad8d7ee6edb1e74dc04a195ed", "slowFrames": "65.422 FIELD.BIN@21124"} |

## FB-468: Unity945family CodexLoad945FieldA-title-mixed (open)

**Where:** Bootstrap, Title, SAVE and confirmation frames plus the labelled private construction handoff. Ordinary Title/SAVE frames stay hard-gate observations.

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames. Hard-gate values are not yet in the failure registry (registry was outside this review).

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945FieldA/frame-journal.tsv | 29351.567 | {"count": 3906, "slow": 27, "above33": 4, "partial": 0, "sha256": "a76f8cd02b87f8a73eb393cd419b5bb8831e857cdfa04e04e334434f633758f2", "ordinarySlow": 17, "ordinaryAbove33": 2, "slowFrames": "91.240 #1 LOGO.BIN@28C; 23.831 #2 LOGO.BIN@28C; 18.676 #50 LOGO.BIN@28C; 17.122 #154 LOGO.BIN@28C; 18.261 #193 LOGO.BIN@28C; 21.805 #206 LOGO.BIN@28C; 20.652 #231 LOGO.BIN@28C; 22.978 #272 LOGO.BIN@28C; 17.446 #298 LOGO.BIN@28C; 22.390 #1503 TITLE.BIN@26D0; 59.504 #1556 TITLE.BIN@41C; 34.732 #3031 SAVE.BIN@B0C; 19.955 #3518 SBUNKIMOVE.BIN@678; 21.690 #3845 SBUNKIMOVE.BIN@5E0; 32.278 #3865 SAVE.BIN@8138; 17.596 #3868 SAVE.BIN@8138; 16.822 #3873 SAVE.BIN@8138; 17.162 #3874 SAVE.BIN@8138; 16.983 #3876 SAVE.BIN@8138; 17.015 #3879 SAVE.BIN@8138; 16.894 #3881 SAVE.BIN@8138; 17.950 #3883 SAVE.BIN@8138; 17.111 #3886 SAVE.BIN@8138; 17.323 #3893 SAVE.BIN@8138; 16.932 #3901 SAVE.BIN@8138; 19.102 #3902 SAVE.BIN@8138; 29351.567 #3906 SAVE.BIN@2D28 handoff"} |

## FB-469: Unity945family CodexLoad945FieldA-single-active (open)

**Where:** Restored single-save session, normal active Unity frames; no protected output.

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames.

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad945FieldA/Reference/restore834-frame-journal.tsv | 17.140 | {"count": 3385, "slow": 2, "above33": 0, "partial": 0, "sha256": "d61c6e81ea0dfde874b90b4247437c448c753bfa819458cdaa2447050194645e", "ordinarySlow": 2, "ordinaryAbove33": 0, "slowFrames": "16.780 #1435 FIELD.BIN@5284; 17.140 #2972 FIELD.BIN@5284"} |

## FB-470: Save945 headless B-G first-outcome (open)

**Where:** Private headless passes, not Unity frames and not a controlled benchmark. First publication; includes the retained failed runs. A exported no costs.

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames. Hard-gate values are not yet in the failure registry (registry was outside this review).

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save945/HeadlessB/authoredCapture/capture945-first-costs.json | 79.339 | index 1 of 2 exported, ALLMAP.BIN, stop opcode C8 at byte 7344, sha256 b16ac6cdab3ed5576a861d427b4f84d74da2482b8a97893b818e41d7ca1f52ae |
| Tools/Artifacts/Save945/HeadlessC/authoredCapture/capture945-first-costs.json | 84.971 | index 4 of 5 exported, STUDIO.BIN, stop opcode C8 at byte 4288, sha256 557481130adb771edc720ba753ff639683e9d94b01e48cf3dd2c6effb14cc0bc |
| Tools/Artifacts/Save945/HeadlessD/authoredCapture/capture945-first-costs.json | 34.188 | index 4 of 5 exported, STUDIO.BIN, stop opcode C8 at byte 4288, sha256 040921fc476d60498bb28c233be15990143766f87263ac40d41509982e037bbe |
| Tools/Artifacts/Save945/HeadlessE/authoredCapture/capture945-first-costs.json | 33.119 | index 4 of 5 exported, STUDIO.BIN, stop opcode C8 at byte 4288, sha256 270731edd0a7113be7711c6adc1d59cdb90958786793bc4747f3cbc18f943faf |
| Tools/Artifacts/Save945/HeadlessF/authoredCapture/capture945-first-costs.json | 24.462 | index 4 of 5 exported, STUDIO.BIN, stop opcode C8 at byte 4288, sha256 35414cb2d96887977dd27a386649e4ab5dc8a4134a547b3f512be3d72f4cea4d |
| Tools/Artifacts/Save945/HeadlessG/authoredCapture/capture945-first-costs.json | 27.988 | index 4 of 5 exported, STUDIO.BIN, stop opcode C8 at byte 4288, sha256 59ac06eed7fee966690b9bfb112d931a9865784f01111b6e5b6cc2b661e02442 |
| Tools/Artifacts/Save945/HeadlessG/currentBoundary/capture-first-costs944.json | 68.149 | index 4 of 5 exported, TOWN.BIN, stop opcode C8 at byte 2988, sha256 16df7e51dad81efc25ce77191388f820c4de5c249239e11f3444fb767f09d149 |

## FB-471: Save945 headless C-G action (open)

**Where:** Private headless passes, not Unity frames and not a controlled benchmark. Ordinary Workshop Save route; includes the retained failed runs.

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames.

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Save945/HeadlessC/authoredCapture/capture945-action-costs.json | 31.567 | index 55 of 151 exported, SBUNKIMOVE.BIN, stop opcode D5 at byte 1656, sha256 ccfefe28e6fa7cca03b7f7e01bac95e91a17a575c9340bccde841796b69774d2 |
| Tools/Artifacts/Save945/HeadlessD/authoredCapture/capture945-action-costs.json | 30.903 | index 55 of 150 exported, SBUNKIMOVE.BIN, stop opcode D5 at byte 1656, sha256 513d6adcd9e7a3c0cb65390ff5fb520092b857c9fde70bfbdc11cffb4ecad0ec |
| Tools/Artifacts/Save945/HeadlessD/authoredCapture/capture945-action-costs.json | 19.359 | index 85 of 150 exported, SBUNKIMOVE.BIN, stop opcode D5 at byte 2304, sha256 513d6adcd9e7a3c0cb65390ff5fb520092b857c9fde70bfbdc11cffb4ecad0ec |
| Tools/Artifacts/Save945/HeadlessD/authoredCapture/capture945-action-costs.json | 16.725 | index 133 of 150 exported, SBUNKIMOVE.BIN, stop opcode D5 at byte 1504, sha256 513d6adcd9e7a3c0cb65390ff5fb520092b857c9fde70bfbdc11cffb4ecad0ec |
| Tools/Artifacts/Save945/HeadlessE/authoredCapture/capture945-action-costs.json | 31.296 | index 53 of 147 exported, SBUNKIMOVE.BIN, stop opcode D5 at byte 1656, sha256 0b776069e8a601862b136ce0a026d94c58641e525596663e408cded117d393a1 |
| Tools/Artifacts/Save945/HeadlessF/authoredCapture/capture945-action-costs.json | 32.126 | index 58 of 150 exported, SBUNKIMOVE.BIN, stop opcode D5 at byte 1656, sha256 bbc5b5156976cfe2dc57175dbd5c1dc4288c26d53977f6c50e23630b91b9fa20 |
| Tools/Artifacts/Save945/HeadlessG/authoredCapture/capture945-action-costs.json | 30.983 | index 54 of 149 exported, SBUNKIMOVE.BIN, stop opcode D5 at byte 1656, sha256 8ea9737b588c873b4350a3386ede6a42a8ce61066afd554dd5b4ac73dd330335 |

## FB-472: Baseline20261221 private first-outcome (open)

**Where:** Private headless passes, not Unity frames and not a controlled benchmark. First publication in the 2026-12-21 baseline.

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames. Hard-gate values are not yet in the failure registry (registry was outside this review).

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Baseline20261221/packet-boundary944/capture-first-costs944.json | 63.938 | index 4 of 5 exported, TOWN.BIN, stop opcode C8 at byte 2988, sha256 7cf514e81b3bcd6d666c37e847593a1d7e37096e6a6c8e1a8f3ad8cfb7b539c6 |
| Tools/Artifacts/Baseline20261221/packet-capture945/capture945-first-costs.json | 20.555 | index 0 of 5 exported, STUDIO.BIN, stop opcode C8 at byte 4288, sha256 4dbfca10e316358614018d1a6fd4125e07aa474af4e57ea222f03e9341c846c6 |
| Tools/Artifacts/Baseline20261221/packet-capture945/capture945-first-costs.json | 74.109 | index 4 of 5 exported, STUDIO.BIN, stop opcode C8 at byte 4288, sha256 4dbfca10e316358614018d1a6fd4125e07aa474af4e57ea222f03e9341c846c6 |
| Tools/Artifacts/Baseline20261221/restore-field855/restore-field855-first.json | 31.277 | index 0 of 5 exported, FIELD.BIN, stop opcode C8 at byte 21124, sha256 064bc387cfa05e40890928408042fc20b695ccad7b9b3c284424b330a72d47ad |
| Tools/Artifacts/Baseline20261221/restore-field855/restore-field855-first.json | 62.685 | index 4 of 5 exported, FIELD.BIN, stop opcode C8 at byte 21124, sha256 064bc387cfa05e40890928408042fc20b695ccad7b9b3c284424b330a72d47ad |
| Tools/Artifacts/Baseline20261221/restore-map837/restore-map839-first.json | 75.024 | index 2 of 3 exported, ALLMAP.BIN, stop opcode C8 at byte 7344, sha256 9482eed34de6a63e2832e9b68a8ad52cfb757ba74476bec78bb927f2527e7488 |
| Tools/Artifacts/Baseline20261221/restore-town832/restore-frame824.json | 71.288 | index 4 of 5 exported, TOWN.BIN, stop opcode C8 at byte 2988, sha256 8b709e1e4fd78794ee8aaeceab7c4a6f1366892d48101012f35c00dfc32a7448 |
| Tools/Artifacts/Baseline20261221/restore-workshop871/restore-workshop871-first.json | 25.537 | index 4 of 5 exported, STUDIO.BIN, stop opcode C8 at byte 4288, sha256 6e8112f4614ee17f3c2492ffa9c6869031aeeff1e867db4d495466aeddc34bf1 |

## FB-473: Baseline20261221 private action (open)

**Where:** Private headless passes, not Unity frames and not a controlled benchmark. Ordinary passes in the 2026-12-21 baseline, including the 17.5591 ms --save-boundary944 frame.

**Likely cause:** Attribution not established. Setup, private construction and diagnostic observer cost are kept apart from ordinary UI frames. Hard-gate values are not yet in the failure registry (registry was outside this review).

**Likely solution:** Attribute per source and stop before optimizing. No native, 2s or C3 acceptance and no closure of earlier performance failures.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Baseline20261221/packet-boundary944/capture-action-costs944.json | 17.559 | index 1 of 65 exported, TOWN.BIN, stop opcode C8 at byte 2988, sha256 ff7c0d51a0329dc2be38de870344a40326600eefd65b0f7d3011e8f3b1bb36f1 |
| Tools/Artifacts/Baseline20261221/packet-capture945/capture945-action-costs.json | 31.301 | index 58 of 150 exported, SBUNKIMOVE.BIN, stop opcode D5 at byte 1656, sha256 c330b2c7e55d31d99e7f1285b690e1431c7140f8adab37213c283708dfa93e88 |
| Tools/Artifacts/Baseline20261221/restore-map837/restore-map838-action.json | 49.105 | index 12 of 64 exported, SELSTAGE.BIN, stop opcode C8 at byte 764, sha256 684c6080e277960aaa3df4f22a072e6291b84668d87c13338a3d2e722117ae0a |
| Tools/Artifacts/Baseline20261221/restore-workshop871/restore-workshop871-action.json | 20.297 | index 64 of 65 exported, ENTERMAP.BIN, stop opcode 21C at byte 1760, sha256 e60f68c407f97cf3361e7833f6e6c0d117f0dca47227106b04019a6cef2eeac1 |

## FB-474: Milestone 946 CodexLoad946Slot106D Title/Save menu: TITLE.BIN at 0x41C (open)

**Where:** Active displayed frames of the guarded slot 106 run on build CodexLoad946D. Title/Save menu: TITLE.BIN at 0x41C. Evidence: Tools/Artifacts/Save946/UnityMeasureB/proposed-ledger-slot106.json.

**Likely cause:** Interval outside Update (update 1.6 ms); host or GPU side, not VM. Also in the 945 runs (55-60 ms). Measured under load from three other agents.

**Likely solution:** Repeat on a quiet machine, then attribute before optimizing.

Registered failures: `f6c31046529711f65ae2465f`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 77.484 | journal row 1256, measured under load |

## FB-475: Milestone 946 CodexLoad946Slot106D Title/Save menu: SAVE.BIN at 0xB0C (open)

**Where:** Active displayed frames of the guarded slot 106 run on build CodexLoad946D. Title/Save menu: SAVE.BIN at 0xB0C. Evidence: Tools/Artifacts/Save946/UnityMeasureB/proposed-ledger-slot106.json.

**Likely cause:** VM work of the save listing page draw. Also in the 945 runs (32-36 ms). Measured under load from three other agents.

**Likely solution:** Repeat on a quiet machine, then attribute before optimizing.

Registered failures: `f6c31046529711f65ae2465f`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 57.591 | journal row 1951, measured under load |
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 18.226 | journal row 2145, measured under load |

## FB-476: Milestone 946 CodexLoad946Slot106D Title/Save menu: SBUNKIMOVE.BIN at 0x678 (open)

**Where:** Active displayed frames of the guarded slot 106 run on build CodexLoad946D. Title/Save menu: SBUNKIMOVE.BIN at 0x678. Evidence: Tools/Artifacts/Save946/UnityMeasureB/proposed-ledger-slot106.json.

**Likely cause:** Not attributed. Measured under load from three other agents.

**Likely solution:** Repeat on a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 19.870 | journal row 2260, measured under load |

## FB-477: Milestone 946 CodexLoad946Slot106D Title/Save menu: SBUNKI.BIN at 0xCA8 (open)

**Where:** Active displayed frames of the guarded slot 106 run on build CodexLoad946D. Title/Save menu: SBUNKI.BIN at 0xCA8. Evidence: Tools/Artifacts/Save946/UnityMeasureB/proposed-ledger-slot106.json.

**Likely cause:** Not attributed. Measured under load from three other agents.

**Likely solution:** Repeat on a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 22.008 | journal row 2292, measured under load |

## FB-478: Milestone 946 CodexLoad946Slot106D Title/Save menu: SBUNKIMOVE.BIN at 0x900 (open)

**Where:** Active displayed frames of the guarded slot 106 run on build CodexLoad946D. Title/Save menu: SBUNKIMOVE.BIN at 0x900. Evidence: Tools/Artifacts/Save946/UnityMeasureB/proposed-ledger-slot106.json.

**Likely cause:** Not attributed. Measured under load from three other agents.

**Likely solution:** Repeat on a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 24.050 | journal row 2371, measured under load |
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 22.982 | journal row 2376, measured under load |
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 22.080 | journal row 2377, measured under load |

## FB-479: Milestone 946 CodexLoad946Slot106D Title/Save menu: SBUNKIMOVE.BIN at 0x5E0 (open)

**Where:** Active displayed frames of the guarded slot 106 run on build CodexLoad946D. Title/Save menu: SBUNKIMOVE.BIN at 0x5E0. Evidence: Tools/Artifacts/Save946/UnityMeasureB/proposed-ledger-slot106.json.

**Likely cause:** VM work of the confirmation close. 945 runs: 20-23 ms. Measured under load from three other agents.

**Likely solution:** Repeat on a quiet machine, then attribute before optimizing.

Registered failures: `f6c31046529711f65ae2465f`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 33.241 | journal row 2379, measured under load |
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 19.600 | journal row 2381, measured under load |
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 21.697 | journal row 2382, measured under load |

## FB-480: Milestone 946 CodexLoad946Slot106D Title/Save menu: SAVE.BIN at 0x8138 (open)

**Where:** Active displayed frames of the guarded slot 106 run on build CodexLoad946D. Title/Save menu: SAVE.BIN at 0x8138. Evidence: Tools/Artifacts/Save946/UnityMeasureB/proposed-ledger-slot106.json.

**Likely cause:** VM work in the timed prelude before the load call. Also in the 945 runs (29-33 ms first frame, then about 17 ms). Measured under load from three other agents.

**Likely solution:** Repeat on a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 32.948 | journal row 2396, measured under load |
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 16.717 | journal row 2399, measured under load |
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 16.772 | journal row 2401, measured under load |
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 17.180 | journal row 2403, measured under load |
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 17.052 | journal row 2407, measured under load |
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 17.575 | journal row 2408, measured under load |
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 17.970 | journal row 2413, measured under load |
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 17.638 | journal row 2416, measured under load |
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 17.186 | journal row 2422, measured under load |
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 17.169 | journal row 2425, measured under load |
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 17.102 | journal row 2430, measured under load |
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/frame-journal.tsv | 17.111 | journal row 2433, measured under load |

## FB-481: Milestone 946 CodexLoad946Slot106D restored Town: TOWN.BIN at 0x1DE0 (open)

**Where:** Active displayed frames of the guarded slot 106 run on build CodexLoad946D. restored Town: TOWN.BIN at 0x1DE0. Evidence: Tools/Artifacts/Save946/UnityMeasureB/proposed-ledger-slot106.json.

**Likely cause:** Not attributed. Measured under load from three other agents.

**Likely solution:** Repeat on a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad946Slot106D/Reference/restore834-frame-journal.tsv | 16.976 | journal row 728, measured under load |

## FB-482: Milestone 958 Title/Save menu: SAVE.BIN at 0xB0C (open)

**Where:** Active displayed updates of the player runs on build CodexLoad958B, Title/Save menu: SAVE.BIN at 0xB0C. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance. Evidence: Tools/Artifacts/Save958/frames-*.json.

**Likely cause:** VM work of the save listing page draw. In the slowest rows most of it is lock_source (texture upload, 19-131 ms) of the test raster library; 946 I and J show the same (up to 245 ms), 946 D with the shipped library 57.6 ms. Measured with the test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

Registered failures: `6877103fdeff03c9ea86d420`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/frame-journal.tsv | 178.118 | journal row 2278, update 178.007 ms, vm 177.995 ms, present 0.01 ms |
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/frame-journal.tsv | 141.067 | journal row 2571, update 140.998 ms, vm 140.982 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MessageA/frame-journal.tsv | 175.418 | journal row 2671, update 174.888 ms, vm 174.876 ms, present 0.01 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MessageA/frame-journal.tsv | 114.114 | journal row 3102, update 113.964 ms, vm 113.947 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MessageA/frame-journal.tsv | 24.299 | journal row 3196, update 10.272 ms, vm 10.257 ms, present 0.012 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MapA/frame-journal.tsv | 167.889 | journal row 2696, update 167.839 ms, vm 167.828 ms, present 0.009 ms |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/frame-journal.tsv | 76.194 | journal row 1975, update 76.07 ms, vm 76.058 ms, present 0.01 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/frame-journal.tsv | 180.146 | journal row 2281, update 178.816 ms, vm 178.801 ms, present 0.011 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/frame-journal.tsv | 142.167 | journal row 2634, update 142.114 ms, vm 142.102 ms, present 0.012 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveWriteA/frame-journal.tsv | 167.417 | journal row 3001, update 166.32 ms, vm 166.309 ms, present 0.009 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveWriteA/frame-journal.tsv | 138.054 | journal row 3511, update 137.574 ms, vm 137.561 ms, present 0.012 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveReadA/frame-journal.tsv | 42.814 | journal row 2991, update 42.61 ms, vm 42.598 ms, present 0.009 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveReadA/frame-journal.tsv | 62.717 | journal row 3290, update 61.49 ms, vm 61.477 ms, present 0.01 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal-reset1.tsv | 36.575 | journal row 2010, update 36.524 ms, vm 36.515 ms, present 0.008 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal-reset1.tsv | 55.118 | journal row 2296, update 53.848 ms, vm 53.835 ms, present 0.01 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal.tsv | 110.269 | journal row 2459, update 110.165 ms, vm 110.153 ms, present 0.01 ms |

## FB-483: Milestone 958 Title/Save menu: TITLE.BIN at 0x41C (open)

**Where:** Active displayed updates of the player runs on build CodexLoad958B, Title/Save menu: TITLE.BIN at 0x41C. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance. Evidence: Tools/Artifacts/Save958/frames-*.json.

**Likely cause:** Interval outside Update (update 1.5-2.3 ms in the inspected rows); host or GPU side, not VM. Also in 945 and 946 runs. Measured with the test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

Registered failures: `6877103fdeff03c9ea86d420`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/frame-journal.tsv | 64.006 | journal row 1346, update 1.591 ms, vm 0.413 ms, present 0.012 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MessageA/frame-journal.tsv | 61.281 | journal row 1256, update 2.368 ms, vm 0.332 ms, present 0.011 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MapA/frame-journal.tsv | 62.112 | journal row 1189, update 1.564 ms, vm 0.489 ms, present 0.018 ms |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/frame-journal.tsv | 63.017 | journal row 1138, update 2.341 ms, vm 0.704 ms, present 0.022 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/frame-journal.tsv | 58.102 | journal row 1106, update 1.45 ms, vm 0.375 ms, present 0.012 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveWriteA/frame-journal.tsv | 58.506 | journal row 1312, update 1.702 ms, vm 0.679 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveReadA/frame-journal.tsv | 57.248 | journal row 1187, update 1.459 ms, vm 0.353 ms, present 0.012 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal-reset1.tsv | 52.265 | journal row 54, update 0.066 ms, vm 0.054 ms, present 0.009 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal.tsv | 85.878 | journal row 1185, update 1.494 ms, vm 0.382 ms, present 0.011 ms |

## FB-484: Milestone 958 restored session: SAVE.BIN at 0xB0C (open)

**Where:** Active displayed updates of the player runs on build CodexLoad958B, restored session: SAVE.BIN at 0xB0C. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance. Evidence: Tools/Artifacts/Save958/frames-*.json.

**Likely cause:** VM work of the save listing page draw. In the slowest rows most of it is lock_source (texture upload, 19-131 ms) of the test raster library; 946 I and J show the same (up to 245 ms), 946 D with the shipped library 57.6 ms. Measured with the test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

Registered failures: `6877103fdeff03c9ea86d420`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/Reference/restore932-first-frame-journal.tsv | 52.130 | journal row 3668, update 51.493 ms, vm 51.48 ms, present 0.009 ms |
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/Reference/restore932-first-frame-journal.tsv | 59.833 | journal row 4097, update 59.656 ms, vm 59.639 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/Reference/restore932-first-frame-journal.tsv | 23.200 | journal row 1875, update 23.144 ms, vm 23.133 ms, present 0.01 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/Reference/restore932-first-frame-journal.tsv | 36.513 | journal row 2184, update 35.408 ms, vm 35.393 ms, present 0.012 ms |

## FB-485: Milestone 958 Title/Save menu: SAVE.BIN at 0x8138 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad958B, Title/Save menu: SAVE.BIN at 0x8138. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance. Evidence: Tools/Artifacts/Save958/frames-*.json.

**Likely cause:** Not attributed. Measured with the test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

Registered failures: `6877103fdeff03c9ea86d420`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/frame-journal.tsv | 33.243 | journal row 2892, update 30.964 ms, vm 30.941 ms, present 0.017 ms |
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/frame-journal.tsv | 17.521 | journal row 2899, update 16.819 ms, vm 16.802 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/frame-journal.tsv | 17.219 | journal row 2909, update 16.469 ms, vm 16.45 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/frame-journal.tsv | 17.008 | journal row 2912, update 15.825 ms, vm 15.802 ms, present 0.017 ms |
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/frame-journal.tsv | 16.769 | journal row 2915, update 16.028 ms, vm 16.01 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/frame-journal.tsv | 17.577 | journal row 2919, update 16.765 ms, vm 16.742 ms, present 0.019 ms |
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/frame-journal.tsv | 17.305 | journal row 2923, update 16.262 ms, vm 16.238 ms, present 0.019 ms |
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/frame-journal.tsv | 17.617 | journal row 2930, update 16.932 ms, vm 16.912 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MessageA/frame-journal.tsv | 27.801 | journal row 3743, update 26.739 ms, vm 26.721 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MessageA/frame-journal.tsv | 17.133 | journal row 3746, update 16.335 ms, vm 16.316 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MessageA/frame-journal.tsv | 16.838 | journal row 3750, update 16.242 ms, vm 16.225 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MessageA/frame-journal.tsv | 17.022 | journal row 3753, update 16.48 ms, vm 16.463 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MessageA/frame-journal.tsv | 16.769 | journal row 3757, update 15.969 ms, vm 15.948 ms, present 0.017 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MessageA/frame-journal.tsv | 16.834 | journal row 3762, update 16.179 ms, vm 16.162 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MessageA/frame-journal.tsv | 16.817 | journal row 3764, update 16.097 ms, vm 16.078 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MessageA/frame-journal.tsv | 17.274 | journal row 3767, update 16.628 ms, vm 16.606 ms, present 0.019 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MessageA/frame-journal.tsv | 16.783 | journal row 3773, update 16.163 ms, vm 16.146 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MessageA/frame-journal.tsv | 18.009 | journal row 3775, update 17.285 ms, vm 17.266 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MessageA/frame-journal.tsv | 18.524 | journal row 3780, update 17.945 ms, vm 17.916 ms, present 0.026 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MapA/frame-journal.tsv | 30.618 | journal row 3485, update 29.398 ms, vm 29.381 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MapA/frame-journal.tsv | 16.753 | journal row 3486, update 16.05 ms, vm 16.033 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MapA/frame-journal.tsv | 17.685 | journal row 3489, update 16.936 ms, vm 16.919 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MapA/frame-journal.tsv | 18.201 | journal row 3501, update 17.473 ms, vm 17.453 ms, present 0.017 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MapA/frame-journal.tsv | 17.614 | journal row 3504, update 16.949 ms, vm 16.932 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MapA/frame-journal.tsv | 17.284 | journal row 3506, update 16.533 ms, vm 16.466 ms, present 0.064 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MapA/frame-journal.tsv | 17.270 | journal row 3511, update 16.12 ms, vm 16.102 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MapA/frame-journal.tsv | 16.682 | journal row 3516, update 15.919 ms, vm 15.898 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MapA/frame-journal.tsv | 17.429 | journal row 3521, update 16.798 ms, vm 16.777 ms, present 0.017 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MapA/frame-journal.tsv | 16.757 | journal row 3523, update 16.098 ms, vm 16.078 ms, present 0.017 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MapA/frame-journal.tsv | 17.278 | journal row 3524, update 16.476 ms, vm 16.455 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/frame-journal.tsv | 27.350 | journal row 2770, update 26.235 ms, vm 26.217 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/frame-journal.tsv | 17.163 | journal row 2771, update 16.49 ms, vm 16.471 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/frame-journal.tsv | 16.781 | journal row 2773, update 15.73 ms, vm 15.711 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/frame-journal.tsv | 17.274 | journal row 2775, update 16.61 ms, vm 16.594 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/frame-journal.tsv | 17.005 | journal row 2777, update 16.289 ms, vm 16.274 ms, present 0.012 ms |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/frame-journal.tsv | 16.837 | journal row 2780, update 16.146 ms, vm 16.127 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/frame-journal.tsv | 17.331 | journal row 2783, update 16.651 ms, vm 16.635 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/frame-journal.tsv | 16.882 | journal row 2786, update 16.003 ms, vm 15.985 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/frame-journal.tsv | 16.846 | journal row 2789, update 16.228 ms, vm 16.21 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/frame-journal.tsv | 19.372 | journal row 2792, update 18.674 ms, vm 18.644 ms, present 0.025 ms |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/frame-journal.tsv | 16.829 | journal row 2800, update 15.102 ms, vm 15.084 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/frame-journal.tsv | 16.725 | journal row 2802, update 15.7 ms, vm 15.682 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/frame-journal.tsv | 16.766 | journal row 2804, update 16.202 ms, vm 16.183 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/frame-journal.tsv | 17.966 | journal row 2806, update 17.423 ms, vm 17.406 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/frame-journal.tsv | 31.847 | journal row 3086, update 30.482 ms, vm 30.46 ms, present 0.018 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/frame-journal.tsv | 17.487 | journal row 3093, update 16.771 ms, vm 16.742 ms, present 0.026 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/frame-journal.tsv | 16.792 | journal row 3101, update 16.182 ms, vm 16.166 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/frame-journal.tsv | 16.806 | journal row 3104, update 16.095 ms, vm 16.064 ms, present 0.027 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/frame-journal.tsv | 16.719 | journal row 3106, update 16.068 ms, vm 16.051 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/frame-journal.tsv | 16.691 | journal row 3109, update 15.908 ms, vm 15.891 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/frame-journal.tsv | 18.284 | journal row 3113, update 17.272 ms, vm 17.256 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/frame-journal.tsv | 16.729 | journal row 3115, update 15.974 ms, vm 15.956 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/frame-journal.tsv | 17.078 | journal row 3118, update 16.424 ms, vm 16.407 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/frame-journal.tsv | 16.821 | journal row 3122, update 15.938 ms, vm 15.922 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/frame-journal.tsv | 17.101 | journal row 3125, update 16.503 ms, vm 16.486 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveWriteA/frame-journal.tsv | 28.178 | journal row 4510, update 26.963 ms, vm 26.873 ms, present 0.086 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveWriteA/frame-journal.tsv | 17.270 | journal row 4512, update 16.931 ms, vm 16.914 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveWriteA/frame-journal.tsv | 17.626 | journal row 4523, update 16.945 ms, vm 16.924 ms, present 0.017 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveWriteA/frame-journal.tsv | 17.108 | journal row 4526, update 16.383 ms, vm 16.365 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveWriteA/frame-journal.tsv | 17.352 | journal row 4530, update 16.577 ms, vm 16.558 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveWriteA/frame-journal.tsv | 16.798 | journal row 4534, update 16.199 ms, vm 16.181 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveWriteA/frame-journal.tsv | 16.962 | journal row 4535, update 16.295 ms, vm 16.278 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveWriteA/frame-journal.tsv | 16.981 | journal row 4539, update 16.384 ms, vm 16.354 ms, present 0.026 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveWriteA/frame-journal.tsv | 16.953 | journal row 4542, update 16.174 ms, vm 16.157 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveReadA/frame-journal.tsv | 30.782 | journal row 3965, update 29.819 ms, vm 29.803 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveReadA/frame-journal.tsv | 18.230 | journal row 3969, update 17.641 ms, vm 17.625 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveReadA/frame-journal.tsv | 17.140 | journal row 3971, update 16.587 ms, vm 16.568 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveReadA/frame-journal.tsv | 16.739 | journal row 3973, update 16.188 ms, vm 16.171 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveReadA/frame-journal.tsv | 16.841 | journal row 3977, update 16.305 ms, vm 16.283 ms, present 0.019 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveReadA/frame-journal.tsv | 16.690 | journal row 3980, update 16.074 ms, vm 16.056 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveReadA/frame-journal.tsv | 18.148 | journal row 3984, update 17.06 ms, vm 17.04 ms, present 0.017 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveReadA/frame-journal.tsv | 17.198 | journal row 3987, update 16.556 ms, vm 16.535 ms, present 0.017 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveReadA/frame-journal.tsv | 16.862 | journal row 3990, update 16.286 ms, vm 16.269 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveReadA/frame-journal.tsv | 17.356 | journal row 3993, update 10.631 ms, vm 10.613 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveReadA/frame-journal.tsv | 16.750 | journal row 3995, update 16.038 ms, vm 16.02 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveReadA/frame-journal.tsv | 17.125 | journal row 4004, update 16.57 ms, vm 16.552 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal-reset1.tsv | 33.562 | journal row 2832, update 32.35 ms, vm 32.331 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal-reset1.tsv | 17.034 | journal row 2836, update 16.186 ms, vm 16.137 ms, present 0.046 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal-reset1.tsv | 17.774 | journal row 2847, update 17.022 ms, vm 17.006 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal-reset1.tsv | 17.405 | journal row 2850, update 16.819 ms, vm 16.799 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal-reset1.tsv | 17.520 | journal row 2854, update 16.943 ms, vm 16.926 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal-reset1.tsv | 16.785 | journal row 2856, update 16.075 ms, vm 16.06 ms, present 0.011 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal-reset1.tsv | 16.676 | journal row 2866, update 16.12 ms, vm 16.104 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal-reset1.tsv | 17.462 | journal row 2869, update 16.914 ms, vm 16.899 ms, present 0.012 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal-reset1.tsv | 16.703 | journal row 2871, update 15.872 ms, vm 15.855 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal.tsv | 30.140 | journal row 3244, update 28.8 ms, vm 28.765 ms, present 0.032 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal.tsv | 17.935 | journal row 3248, update 16.369 ms, vm 16.346 ms, present 0.019 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal.tsv | 16.781 | journal row 3251, update 15.96 ms, vm 15.943 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal.tsv | 16.764 | journal row 3256, update 16.192 ms, vm 16.176 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal.tsv | 16.688 | journal row 3258, update 16.101 ms, vm 16.085 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal.tsv | 16.875 | journal row 3268, update 16.29 ms, vm 16.273 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal.tsv | 17.661 | journal row 3276, update 16.867 ms, vm 16.838 ms, present 0.026 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal.tsv | 16.727 | journal row 3282, update 16.104 ms, vm 16.086 ms, present 0.015 ms |

## FB-486: Milestone 958 restored session: FIELD.BIN at 0x5284 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad958B, restored session: FIELD.BIN at 0x5284. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance. Evidence: Tools/Artifacts/Save958/frames-*.json.

**Likely cause:** Not attributed. Measured with the test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/Reference/restore834-frame-journal.tsv | 17.202 | journal row 1230, update 17.148 ms, vm 17.131 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/Reference/restore834-frame-journal.tsv | 31.734 | journal row 2589, update 31.485 ms, vm 31.468 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/Reference/restore834-frame-journal.tsv | 19.202 | journal row 2710, update 18.225 ms, vm 18.206 ms, present 0.016 ms |

## FB-487: Milestone 958 restored session: SAVE.BIN at 0x8138 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad958B, restored session: SAVE.BIN at 0x8138. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance. Evidence: Tools/Artifacts/Save958/frames-*.json.

**Likely cause:** Not attributed. Measured with the test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/Reference/restore932-first-frame-journal.tsv | 29.171 | journal row 4695, update 27.904 ms, vm 27.886 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/Reference/restore932-first-frame-journal.tsv | 17.326 | journal row 4699, update 16.691 ms, vm 16.672 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/Reference/restore932-first-frame-journal.tsv | 17.528 | journal row 4702, update 16.824 ms, vm 16.806 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/Reference/restore932-first-frame-journal.tsv | 17.385 | journal row 4704, update 16.794 ms, vm 16.776 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/Reference/restore932-first-frame-journal.tsv | 16.952 | journal row 4707, update 16.301 ms, vm 16.282 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/Reference/restore932-first-frame-journal.tsv | 17.598 | journal row 4719, update 16.905 ms, vm 16.886 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/Reference/restore932-first-frame-journal.tsv | 17.845 | journal row 4723, update 17.23 ms, vm 17.21 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/Reference/restore932-first-frame-journal.tsv | 17.149 | journal row 4730, update 16.463 ms, vm 16.439 ms, present 0.02 ms |
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/Reference/restore932-first-frame-journal.tsv | 17.227 | journal row 4733, update 16.485 ms, vm 16.463 ms, present 0.018 ms |

## FB-488: Milestone 958 Title/Save menu: SBUNKIMOVE.BIN at 0x678 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad958B, Title/Save menu: SBUNKIMOVE.BIN at 0x678. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance. Evidence: Tools/Artifacts/Save958/frames-*.json.

**Likely cause:** Not attributed. Measured with the test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/frame-journal.tsv | 25.227 | journal row 2728, update 25.098 ms, vm 25.066 ms, present 0.017 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MessageA/frame-journal.tsv | 21.597 | journal row 3370, update 21.545 ms, vm 21.518 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MapA/frame-journal.tsv | 22.531 | journal row 3121, update 21.958 ms, vm 21.931 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/frame-journal.tsv | 20.977 | journal row 2419, update 20.818 ms, vm 20.789 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/frame-journal.tsv | 21.164 | journal row 2813, update 21.032 ms, vm 20.993 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveWriteA/frame-journal.tsv | 22.532 | journal row 3931, update 21.268 ms, vm 21.236 ms, present 0.017 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveReadA/frame-journal.tsv | 21.500 | journal row 3443, update 21.419 ms, vm 21.389 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal.tsv | 21.007 | journal row 2828, update 20.936 ms, vm 20.903 ms, present 0.017 ms |

## FB-489: Milestone 958 restored session: SAVE.BIN at 0x33F0 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad958B, restored session: SAVE.BIN at 0x33F0. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance. Evidence: Tools/Artifacts/Save958/frames-*.json.

**Likely cause:** Not attributed. Measured with the test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/Reference/restore932-first-frame-journal.tsv | 25.189 | journal row 2621, update 23.222 ms, vm 23.216 ms, present 0.001 ms |

## FB-490: Milestone 958 restored session: SBUNKIMOVE.BIN at 0x5E0 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad958B, restored session: SBUNKIMOVE.BIN at 0x5E0. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance. Evidence: Tools/Artifacts/Save958/frames-*.json.

**Likely cause:** Not attributed. Measured with the test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/Reference/restore932-first-frame-journal.tsv | 21.586 | journal row 4675, update 20.54 ms, vm 20.498 ms, present 0.037 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/Reference/restore932-first-frame-journal.tsv | 21.997 | journal row 2602, update 20.099 ms, vm 20.048 ms, present 0.046 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/Reference/restore932-first-frame-journal.tsv | 24.981 | journal row 2604, update 5.818 ms, vm 5.802 ms, present 0.012 ms |

## FB-491: Milestone 958 Title/Save menu: SBUNKI.BIN at 0xCA8 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad958B, Title/Save menu: SBUNKI.BIN at 0xCA8. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance. Evidence: Tools/Artifacts/Save958/frames-*.json.

**Likely cause:** Not attributed. Measured with the test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/frame-journal.tsv | 19.703 | journal row 2761, update 17.47 ms, vm 17.436 ms, present 0.029 ms |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/frame-journal.tsv | 18.175 | journal row 2458, update 17.083 ms, vm 17.058 ms, present 0.022 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal-reset1.tsv | 24.697 | journal row 2419, update 11.374 ms, vm 11.353 ms, present 0.018 ms |

## FB-492: Milestone 958 restored session: SBUNKIMOVE.BIN at 0x900 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad958B, restored session: SBUNKIMOVE.BIN at 0x900. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance. Evidence: Tools/Artifacts/Save958/frames-*.json.

**Likely cause:** Not attributed. Measured with the test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/Reference/restore932-first-frame-journal.tsv | 19.033 | journal row 4658, update 17.954 ms, vm 17.935 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/Reference/restore932-first-frame-journal.tsv | 24.190 | journal row 2589, update 24.071 ms, vm 24.053 ms, present 0.016 ms |

## FB-493: Milestone 958 Title/Save menu: TITLE.BIN at 0x26D0 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad958B, Title/Save menu: TITLE.BIN at 0x26D0. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance. Evidence: Tools/Artifacts/Save958/frames-*.json.

**Likely cause:** Not attributed. Measured with the test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal-reset1.tsv | 23.125 | journal row 2, update 11.413 ms, vm 0.024 ms, present 11.383 ms |

## FB-494: Milestone 958 Title/Save menu: SBUNKIMOVE.BIN at 0x5E0 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad958B, Title/Save menu: SBUNKIMOVE.BIN at 0x5E0. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance. Evidence: Tools/Artifacts/Save958/frames-*.json.

**Likely cause:** Not attributed. Measured with the test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/frame-journal.tsv | 20.919 | journal row 2872, update 19.149 ms, vm 19.082 ms, present 0.062 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MessageA/frame-journal.tsv | 22.706 | journal row 3723, update 21.012 ms, vm 20.957 ms, present 0.049 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MapA/frame-journal.tsv | 21.811 | journal row 3465, update 20.651 ms, vm 20.614 ms, present 0.033 ms |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/frame-journal.tsv | 22.369 | journal row 2750, update 20.91 ms, vm 20.873 ms, present 0.031 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/frame-journal.tsv | 22.768 | journal row 3069, update 21.02 ms, vm 20.949 ms, present 0.066 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/frame-journal.tsv | 20.127 | journal row 3076, update 19.318 ms, vm 19.301 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/frame-journal.tsv | 19.513 | journal row 3077, update 8.249 ms, vm 8.22 ms, present 0.025 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveWriteA/frame-journal.tsv | 21.523 | journal row 4490, update 20.254 ms, vm 20.209 ms, present 0.04 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveReadA/frame-journal.tsv | 22.045 | journal row 3945, update 21.031 ms, vm 20.987 ms, present 0.041 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal-reset1.tsv | 20.759 | journal row 2812, update 18.732 ms, vm 18.686 ms, present 0.042 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal.tsv | 21.568 | journal row 3224, update 20.393 ms, vm 20.339 ms, present 0.049 ms |

## FB-495: Milestone 958 Title/Save menu: SBUNKIMOVE.BIN at 0x900 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad958B, Title/Save menu: SBUNKIMOVE.BIN at 0x900. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance. Evidence: Tools/Artifacts/Save958/frames-*.json.

**Likely cause:** Not attributed. Measured with the test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/frame-journal.tsv | 22.763 | journal row 2861, update 22.628 ms, vm 22.605 ms, present 0.02 ms |
| Tools/Artifacts/Frontend576/CodexLoad958MessageA/frame-journal.tsv | 20.233 | journal row 3708, update 20.11 ms, vm 20.079 ms, present 0.029 ms |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/frame-journal.tsv | 17.956 | journal row 2731, update 16.425 ms, vm 16.393 ms, present 0.027 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/frame-journal.tsv | 18.669 | journal row 3055, update 18.485 ms, vm 18.468 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad958SaveReadA/frame-journal.tsv | 16.815 | journal row 3927, update 16.746 ms, vm 16.736 ms, present 0.009 ms |

## FB-496: Milestone 958 restored session: SBUNKI.BIN at 0xCA8 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad958B, restored session: SBUNKI.BIN at 0xCA8. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance. Evidence: Tools/Artifacts/Save958/frames-*.json.

**Likely cause:** Not attributed. Measured with the test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/Reference/restore932-first-frame-journal.tsv | 21.859 | journal row 2322, update 20.133 ms, vm 20.112 ms, present 0.018 ms |

## FB-497: Milestone 958 restored session: ENTERMAP.BIN at 0x6E0 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad958B, restored session: ENTERMAP.BIN at 0x6E0. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance. Evidence: Tools/Artifacts/Save958/frames-*.json.

**Likely cause:** Not attributed. Measured with the test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958SaveReadA/Reference/restore834-frame-journal.tsv | 20.615 | journal row 1153, update 20.306 ms, vm 8.719 ms, present 11.582 ms |

## FB-498: Milestone 958 restored session: TOWN.BIN at 0xBAC (open)

**Where:** Active displayed updates of the player runs on build CodexLoad958B, restored session: TOWN.BIN at 0xBAC. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance. Evidence: Tools/Artifacts/Save958/frames-*.json.

**Likely cause:** Not attributed. Measured with the test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/Reference/second932/restore834-frame-journal.tsv | 19.126 | journal row 612, update 16.585 ms, vm 16.557 ms, present 0.021 ms |

## FB-499: Milestone 958 restored session: TOWN.BIN at 0x1FD8 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad958B, restored session: TOWN.BIN at 0x1FD8. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance. Evidence: Tools/Artifacts/Save958/frames-*.json.

**Likely cause:** Not attributed. Measured with the test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/Reference/second932/restore834-frame-journal.tsv | 17.058 | journal row 589, update 14.995 ms, vm 0.03 ms, present 14.959 ms |
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/Reference/second932/restore834-frame-journal.tsv | 17.036 | journal row 597, update 14.522 ms, vm 0.029 ms, present 14.487 ms |
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/Reference/second932/restore834-frame-journal.tsv | 17.197 | journal row 598, update 10.503 ms, vm 0.035 ms, present 10.461 ms |
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/Reference/second932/restore834-frame-journal.tsv | 19.021 | journal row 603, update 16.156 ms, vm 0.037 ms, present 16.112 ms |

## FB-500: Milestone 958 restored session: STUDIO.BIN at 0x10C0 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad958B, restored session: STUDIO.BIN at 0x10C0. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance. Evidence: Tools/Artifacts/Save958/frames-*.json.

**Likely cause:** Not attributed. Measured with the test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/Reference/restore932-first-frame-journal.tsv | 18.522 | journal row 91, update 18.367 ms, vm 18.344 ms, present 0.02 ms |

## FB-501: Milestone 958 restored session: TOWN.BIN at 0x1DE0 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad958B, restored session: TOWN.BIN at 0x1DE0. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance. Evidence: Tools/Artifacts/Save958/frames-*.json.

**Likely cause:** Not attributed. Measured with the test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/Reference/second932/restore834-frame-journal.tsv | 17.696 | journal row 563, update 15.241 ms, vm 0.034 ms, present 15.2 ms |

## FB-502: Milestone 958 restored session: SC1150.BIN at 0x14B48 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad958B, restored session: SC1150.BIN at 0x14B48. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance. Evidence: Tools/Artifacts/Save958/frames-*.json.

**Likely cause:** Not attributed. Measured with the test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958MessageA/Reference/restore834-frame-journal.tsv | 17.612 | journal row 12, update 0.704 ms, vm 0.043 ms, present 0.657 ms |

## FB-503: Milestone 958 loading: private construction of the loaded session (SAVE.BIN at 0x2D28) (open)

**Where:** Loading, not an active gameplay frame: one blocking update per load on build CodexLoad958B. Limit for loads 2 s: NOT met. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely cause:** Largest measured parts (CodexLoad958CostsA, stages 934): font-region 9.9 and 11.0 s, fonts 2.8 and 3.1 s, party images 0.7 and 1.2 s, script closure 0.7 and 0.5 s.

**Likely solution:** Reduce the font-region and fonts stages first; repeat with the shipped library on a quiet machine.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/frame-journal.tsv | 17075.934 | journal row 2933, loading |
| Tools/Artifacts/Frontend576/CodexLoad958CostsA/Reference/restore932-first-frame-journal.tsv | 19814.802 | journal row 4736, loading |
| Tools/Artifacts/Frontend576/CodexLoad958MessageA/frame-journal.tsv | 14923.720 | journal row 3784, loading |
| Tools/Artifacts/Frontend576/CodexLoad958MapA/frame-journal.tsv | 16889.867 | journal row 3526, loading |
| Tools/Artifacts/Frontend576/CodexLoad958FieldA/frame-journal.tsv | 22742.476 | journal row 2811, loading |
| Tools/Artifacts/Frontend576/CodexLoad958SaveA/frame-journal.tsv | 17233.976 | journal row 3127, loading |
| Tools/Artifacts/Frontend576/CodexLoad958SaveWriteA/frame-journal.tsv | 14705.732 | journal row 4551, loading |
| Tools/Artifacts/Frontend576/CodexLoad958SaveReadA/frame-journal.tsv | 14311.866 | journal row 4006, loading |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal-reset1.tsv | 13287.228 | journal row 2873, loading |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/frame-journal.tsv | 15507.852 | journal row 3285, loading |

## FB-504: Milestone 958 save command: longest held update (open)

**Where:** Update that starts the save (opcode 19E held) in the player on build CodexLoad958B. The driver logs only the longest held update; the other frames of the restored session in SaveWriteA and in the first session of SaveTitleA have no frame journal and are unmeasured. Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely cause:** Taking the save snapshot (beginMs 29.5 and 31.0 of the same runs).

**Likely solution:** Measure with the shipped library, then split or shorten the snapshot.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958SaveWriteA/Player.log | 30.500 | longestHeldUpdateMs; whole save 1626.4 ms over 4095 passes |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/Player.log | 32.000 | longestHeldUpdateMs; whole save 1424.1 ms over 4414 passes |

## FB-505: Milestone 958 closing: shared files at exit or return to the Title (open)

**Where:** Not an active gameplay frame: SAVE.DAT and RT.DAT are written when the session ends (CANONICAL_SAVE956_SHARED). Scope: test raster library, private desktop, other tests running at the same time; not valid for timing acceptance.

**Likely cause:** Not attributed. The logged time covers the whole closing step.

**Likely solution:** Attribute the closing step before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad958SaveWriteA/Player.log | 1024.700 | exit |
| Tools/Artifacts/Frontend576/CodexLoad958SaveReadA/Player.log | 1225.500 | exit |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/Player.log | 1002.500 | return to the Title by 009 |
| Tools/Artifacts/Frontend576/CodexLoad958SaveTitleA/Player.log | 997.800 | exit |

## FB-506: Milestone 960 restored session: SAVE.BIN at 0xB0C (open)

**Where:** Active displayed updates of the player runs on build CodexLoad960B, restored session: SAVE.BIN at 0xB0C. Same place as FB-484. Against 958 (FB-484: 4 frames, longest 59.8 ms) 960 has 6, longest 191.3 ms: worse. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 4 of 6 frames: more than half is lock_source (texture upload); 1 of 6 frames: no single raster call is more than half; the remaining part of the update is not attributed; 1 of 6 frames: more than half is read (read-back of the picture). Suspected: the texture upload cost belongs to the test raster library (FB-475 with the shipped library: 57.6 ms).

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/Reference/restore932-first-frame-journal.tsv | 191.314 | journal row 993, update 191.244 ms, vm 191.233 ms, present 0.009 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/Reference/restore932-first-frame-journal.tsv | 23.429 | journal row 1121, update 23.363 ms, vm 23.349 ms, present 0.011 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/Reference/restore932-first-frame-journal.tsv | 148.075 | journal row 1127, update 147.998 ms, vm 147.986 ms, present 0.01 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/Reference/restore932-first-frame-journal.tsv | 28.172 | journal row 852, update 28.125 ms, vm 28.113 ms, present 0.011 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/Reference/restore932-first-frame-journal.tsv | 39.988 | journal row 945, update 39.565 ms, vm 39.552 ms, present 0.011 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/Reference/restore932-first-frame-journal.tsv | 17.433 | journal row 953, update 16.179 ms, vm 16.168 ms, present 0.009 ms |

## FB-507: Milestone 960 Title/Save menu: SAVE.BIN at 0xB0C (open)

**Where:** Active displayed updates of the player runs on build CodexLoad960B, Title/Save menu: SAVE.BIN at 0xB0C. Same place as FB-475, FB-482. Against 958 (FB-482: 16 frames, longest 180.1 ms) 960 has 15, longest 178.3 ms: same within the noise of single runs. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 11 of 15 frames: more than half is lock_source (texture upload); 4 of 15 frames: no single raster call is more than half; the remaining part of the update is not attributed. Suspected: the texture upload cost belongs to the test raster library (FB-475 with the shipped library: 57.6 ms).

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/frame-journal.tsv | 178.279 | journal row 3271, update 177.699 ms, vm 177.689 ms, present 0.008 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/frame-journal.tsv | 49.891 | journal row 3751, update 49.508 ms, vm 49.497 ms, present 0.009 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 168.996 | journal row 2962, update 168.945 ms, vm 168.934 ms, present 0.01 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 112.869 | journal row 3361, update 111.46 ms, vm 111.446 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 117.660 | journal row 2972, update 117.597 ms, vm 117.584 ms, present 0.01 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 169.068 | journal row 3301, update 168.676 ms, vm 168.665 ms, present 0.009 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/frame-journal.tsv | 178.227 | journal row 2878, update 178.179 ms, vm 178.168 ms, present 0.009 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/frame-journal.tsv | 57.914 | journal row 3327, update 57.774 ms, vm 57.76 ms, present 0.012 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 75.748 | journal row 3231, update 75.704 ms, vm 75.693 ms, present 0.01 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 49.000 | journal row 3890, update 48.952 ms, vm 48.94 ms, present 0.01 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 41.939 | journal row 1857, update 41.886 ms, vm 41.873 ms, present 0.011 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 58.442 | journal row 2161, update 56.61 ms, vm 56.59 ms, present 0.017 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal.tsv | 170.451 | journal row 3271, update 169.777 ms, vm 169.766 ms, present 0.009 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 55.802 | journal row 3066, update 55.754 ms, vm 55.743 ms, present 0.01 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 64.281 | journal row 3255, update 62.762 ms, vm 62.746 ms, present 0.013 ms |

## FB-508: Milestone 960 Title/Save menu: TITLE.BIN at 0x41C (open)

**Where:** Active displayed updates of the player runs on build CodexLoad960B, Title/Save menu: TITLE.BIN at 0x41C. Same place as FB-474, FB-483. Against 958 (FB-483: 9 frames, longest 85.9 ms) 960 has 9, longest 59.3 ms: better. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 9 of 9 frames: more than half of the time is outside Update (host or GPU side, not VM). Unknown: what the host waits for; the same interval occurs in 945, 946 and 958.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/frame-journal.tsv | 57.761 | journal row 1459, update 1.392 ms, vm 0.337 ms, present 0.01 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 59.292 | journal row 1199, update 1.516 ms, vm 0.497 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 59.192 | journal row 1406, update 1.56 ms, vm 0.388 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 55.676 | journal row 1496, update 1.353 ms, vm 0.336 ms, present 0.011 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/frame-journal.tsv | 58.530 | journal row 1400, update 1.912 ms, vm 0.659 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 59.345 | journal row 1434, update 1.379 ms, vm 0.344 ms, present 0.011 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 51.249 | journal row 54, update 0.065 ms, vm 0.052 ms, present 0.009 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal.tsv | 56.292 | journal row 1509, update 1.525 ms, vm 0.467 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 57.036 | journal row 1496, update 1.756 ms, vm 0.582 ms, present 0.016 ms |

## FB-509: Milestone 960 restored session: FIELD.BIN at 0x5284 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad960B, restored session: FIELD.BIN at 0x5284. Same place as FB-486. Against 958 (FB-486: 3 frames, longest 31.7 ms) 960 has 5, longest 44.6 ms: worse. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Correction 2026-12-23: the longest frame (44.6 ms, FieldA journal row 504) is a garbage collection: gc=1 in the journal, heap +129 MB in 354 ms against +12 MB in 958 (Tools/Artifacts/Save962Passes/state.txt). The cause of the other frames is not proved. Earlier text: Proved by the journal: 1 of 5 frames: first journal row, raster counters not usable; 2 of 5 frames: no single raster call is more than half; the remaining part of the update is not attributed; 2 of 5 frames: more than half is read (read-back of the picture). 3 of the frames are among the first three passes after a load. The same passes took at most 16.53 ms in all 958 runs, so these slow first passes are new in 960; the story load of MessageA has none. Suspected, not proved: 957 adopts menu images on the main thread during the authored idle sleep (2 ms budget, but one whole image is the unit), which 958 decoded during the load. The journal does not measure the adoption.

**Likely solution:** Log the time of each image adoption (AdoptedWorstMilliseconds exists in the code) and compare with AheadEnabled off; if it is the cause, move the costly part of the adoption to the worker. Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/Reference/restore834-frame-journal.tsv | 24.814 | journal row 1, update 24.814 ms, vm 24.685 ms, present 0.012 ms, pass 1 after the load |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/Reference/restore834-frame-journal.tsv | 31.074 | journal row 2, update 25.449 ms, vm 25.432 ms, present 0.013 ms, pass 2 after the load |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/Reference/restore834-frame-journal.tsv | 19.767 | journal row 3, update 18.063 ms, vm 18.044 ms, present 0.015 ms, pass 3 after the load |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/Reference/restore834-frame-journal.tsv | 24.402 | journal row 219, update 23.83 ms, vm 23.814 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/Reference/restore834-frame-journal.tsv | 44.620 | journal row 504, update 44.568 ms, vm 44.553 ms, present 0.014 ms |

## FB-510: Milestone 960 Title/Save menu: SAVE.BIN at 0x8138 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad960B, Title/Save menu: SAVE.BIN at 0x8138. Same place as FB-480, FB-485. Against 958 (FB-485: 93 frames, longest 33.6 ms) 960 has 84, longest 32.4 ms: same within the noise of single runs. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 84 of 84 frames: no single raster call is more than half; the remaining part of the update is not attributed. Cause of the rest: unknown.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/frame-journal.tsv | 27.827 | journal row 4747, update 26.859 ms, vm 26.844 ms, present 0.012 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/frame-journal.tsv | 16.691 | journal row 4752, update 16.079 ms, vm 16.062 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/frame-journal.tsv | 16.784 | journal row 4754, update 16.042 ms, vm 16.025 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/frame-journal.tsv | 16.817 | journal row 4759, update 16.134 ms, vm 16.118 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/frame-journal.tsv | 18.543 | journal row 4768, update 17.798 ms, vm 17.779 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/frame-journal.tsv | 16.922 | journal row 4773, update 16.236 ms, vm 16.217 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/frame-journal.tsv | 17.157 | journal row 4777, update 16.564 ms, vm 16.532 ms, present 0.028 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/frame-journal.tsv | 16.923 | journal row 4783, update 16.247 ms, vm 16.229 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 27.065 | journal row 4273, update 25.788 ms, vm 25.77 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 17.527 | journal row 4279, update 16.898 ms, vm 16.868 ms, present 0.026 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 17.500 | journal row 4282, update 16.764 ms, vm 16.745 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 16.874 | journal row 4286, update 16.22 ms, vm 16.201 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 17.433 | journal row 4288, update 16.575 ms, vm 16.556 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 17.348 | journal row 4293, update 16.527 ms, vm 16.503 ms, present 0.021 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 17.547 | journal row 4297, update 16.862 ms, vm 16.844 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 16.908 | journal row 4303, update 16.276 ms, vm 16.257 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 17.424 | journal row 4304, update 16.601 ms, vm 16.584 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 17.521 | journal row 4308, update 16.822 ms, vm 16.791 ms, present 0.028 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 17.436 | journal row 4312, update 16.829 ms, vm 16.803 ms, present 0.022 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 32.246 | journal row 3844, update 30.716 ms, vm 30.699 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 17.723 | journal row 3850, update 16.098 ms, vm 16.076 ms, present 0.018 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 16.733 | journal row 3855, update 15.638 ms, vm 15.618 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 16.919 | journal row 3858, update 16.29 ms, vm 16.271 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 17.187 | journal row 3861, update 16.517 ms, vm 16.497 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 17.274 | journal row 3878, update 16.373 ms, vm 16.353 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 28.714 | journal row 4181, update 27.36 ms, vm 27.341 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 17.082 | journal row 4182, update 16.32 ms, vm 16.305 ms, present 0.012 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 17.167 | journal row 4185, update 16.518 ms, vm 16.502 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 17.466 | journal row 4190, update 16.825 ms, vm 16.808 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 17.414 | journal row 4197, update 16.739 ms, vm 16.715 ms, present 0.021 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 17.371 | journal row 4200, update 16.056 ms, vm 16.034 ms, present 0.017 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 17.399 | journal row 4207, update 16.718 ms, vm 16.688 ms, present 0.026 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 16.804 | journal row 4211, update 15.961 ms, vm 15.942 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 17.541 | journal row 4214, update 16.865 ms, vm 16.846 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 17.230 | journal row 4216, update 16.536 ms, vm 16.519 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 17.530 | journal row 4219, update 16.781 ms, vm 16.765 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/frame-journal.tsv | 27.837 | journal row 4145, update 26.511 ms, vm 26.494 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/frame-journal.tsv | 17.211 | journal row 4146, update 16.403 ms, vm 16.387 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/frame-journal.tsv | 17.039 | journal row 4149, update 16.089 ms, vm 16.072 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/frame-journal.tsv | 17.067 | journal row 4151, update 16.295 ms, vm 16.275 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/frame-journal.tsv | 16.785 | journal row 4165, update 16.104 ms, vm 16.087 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/frame-journal.tsv | 17.864 | journal row 4169, update 17.152 ms, vm 17.135 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/frame-journal.tsv | 17.449 | journal row 4172, update 16.803 ms, vm 16.784 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/frame-journal.tsv | 16.703 | journal row 4175, update 16.105 ms, vm 16.087 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/frame-journal.tsv | 16.732 | journal row 4177, update 16.04 ms, vm 16.022 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/frame-journal.tsv | 16.683 | journal row 4182, update 15.996 ms, vm 15.98 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 27.882 | journal row 4801, update 26.019 ms, vm 26.0 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 17.753 | journal row 4808, update 17.187 ms, vm 17.169 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 16.761 | journal row 4814, update 15.601 ms, vm 15.584 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 16.747 | journal row 4819, update 16.22 ms, vm 16.204 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 17.247 | journal row 4821, update 16.643 ms, vm 16.62 ms, present 0.02 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 16.927 | journal row 4824, update 16.062 ms, vm 16.044 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 17.057 | journal row 4826, update 16.272 ms, vm 16.251 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 16.987 | journal row 4837, update 16.357 ms, vm 16.339 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 32.003 | journal row 2685, update 30.328 ms, vm 30.305 ms, present 0.019 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 17.246 | journal row 2688, update 16.044 ms, vm 16.025 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 16.802 | journal row 2691, update 15.662 ms, vm 15.644 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 16.731 | journal row 2697, update 15.641 ms, vm 15.623 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 18.288 | journal row 2701, update 17.442 ms, vm 17.408 ms, present 0.028 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 17.465 | journal row 2705, update 16.832 ms, vm 16.814 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 17.236 | journal row 2709, update 16.245 ms, vm 16.229 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 16.816 | journal row 2712, update 15.834 ms, vm 15.806 ms, present 0.023 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 17.251 | journal row 2719, update 16.465 ms, vm 16.445 ms, present 0.017 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 16.674 | journal row 2724, update 15.605 ms, vm 15.587 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal.tsv | 27.820 | journal row 4361, update 26.825 ms, vm 26.807 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal.tsv | 17.272 | journal row 4365, update 16.476 ms, vm 16.458 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal.tsv | 16.766 | journal row 4370, update 16.099 ms, vm 16.081 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal.tsv | 16.725 | journal row 4375, update 16.135 ms, vm 16.116 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal.tsv | 16.803 | journal row 4377, update 16.081 ms, vm 16.061 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal.tsv | 16.841 | journal row 4380, update 16.006 ms, vm 15.986 ms, present 0.017 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal.tsv | 17.335 | journal row 4381, update 16.19 ms, vm 16.169 ms, present 0.017 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal.tsv | 16.805 | journal row 4385, update 16.122 ms, vm 16.103 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal.tsv | 17.150 | journal row 4392, update 16.573 ms, vm 16.548 ms, present 0.021 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 32.360 | journal row 3736, update 31.076 ms, vm 31.058 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 16.847 | journal row 3738, update 15.989 ms, vm 15.973 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 18.097 | journal row 3740, update 17.491 ms, vm 17.448 ms, present 0.039 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 16.777 | journal row 3745, update 15.99 ms, vm 15.973 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 17.384 | journal row 3748, update 16.836 ms, vm 16.817 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 16.982 | journal row 3752, update 16.411 ms, vm 16.393 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 16.833 | journal row 3755, update 15.831 ms, vm 15.813 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 17.899 | journal row 3759, update 17.363 ms, vm 17.328 ms, present 0.032 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 16.733 | journal row 3761, update 15.692 ms, vm 15.675 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 16.826 | journal row 3773, update 15.924 ms, vm 15.906 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 17.634 | journal row 3774, update 17.077 ms, vm 17.057 ms, present 0.016 ms |

## FB-511: Milestone 960 restored session: ALLMAP.BIN at 0x1CB0 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad960B, restored session: ALLMAP.BIN at 0x1CB0. No entry for this place in 946 or 958. New against 958. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 1 of 3 frames: first journal row, raster counters not usable; 1 of 3 frames: no single raster call is more than half; the remaining part of the update is not attributed; 1 of 3 frames: more than half is read (read-back of the picture). 3 of the frames are among the first three passes after a load. The same passes took at most 16.53 ms in all 958 runs, so these slow first passes are new in 960; the story load of MessageA has none. Suspected, not proved: 957 adopts menu images on the main thread during the authored idle sleep (2 ms budget, but one whole image is the unit), which 958 decoded during the load. The journal does not measure the adoption.

**Likely solution:** Log the time of each image adoption (AdoptedWorstMilliseconds exists in the code) and compare with AheadEnabled off; if it is the cause, move the costly part of the adoption to the worker. Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960MapA/Reference/restore834-frame-journal.tsv | 22.937 | journal row 1, update 22.937 ms, vm 22.827 ms, present 0.012 ms, pass 1 after the load |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/Reference/restore834-frame-journal.tsv | 32.058 | journal row 2, update 25.289 ms, vm 25.273 ms, present 0.011 ms, pass 2 after the load |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/Reference/restore834-frame-journal.tsv | 19.402 | journal row 3, update 17.24 ms, vm 17.224 ms, present 0.012 ms, pass 3 after the load |

## FB-512: Milestone 960 restored session: ENTERMAP.BIN at 0x6E0 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad960B, restored session: ENTERMAP.BIN at 0x6E0. Same place as FB-497. Against 958 (FB-497: 1 frames, longest 20.6 ms) 960 has 5, longest 28.8 ms: worse. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 2 of 5 frames: more than half is read (read-back of the picture); 3 of 5 frames: more than half of the time is outside Update (host or GPU side, not VM). Cause of the rest: unknown.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960MapA/Reference/restore834-frame-journal.tsv | 18.597 | journal row 441, update 15.713 ms, vm 0.033 ms, present 15.672 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/Reference/restore834-frame-journal.tsv | 19.778 | journal row 318, update 19.609 ms, vm 7.842 ms, present 11.762 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/Reference/restore834-frame-journal.tsv | 21.440 | journal row 320, update 9.378 ms, vm 0.021 ms, present 9.351 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/Reference/restore834-frame-journal.tsv | 24.256 | journal row 342, update 5.757 ms, vm 0.029 ms, present 5.722 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/Reference/restore834-frame-journal.tsv | 28.754 | journal row 369, update 6.688 ms, vm 0.028 ms, present 6.654 ms |

## FB-513: Milestone 960 restored session: SAVE.BIN at 0x8138 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad960B, restored session: SAVE.BIN at 0x8138. Same place as FB-487. Against 958 (FB-487: 9 frames, longest 29.2 ms) 960 has 9, longest 28.7 ms: same within the noise of single runs. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 9 of 9 frames: no single raster call is more than half; the remaining part of the update is not attributed. Cause of the rest: unknown.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/Reference/restore932-first-frame-journal.tsv | 28.727 | journal row 1456, update 26.997 ms, vm 26.971 ms, present 0.021 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/Reference/restore932-first-frame-journal.tsv | 17.348 | journal row 1457, update 16.673 ms, vm 16.655 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/Reference/restore932-first-frame-journal.tsv | 16.948 | journal row 1459, update 16.174 ms, vm 16.155 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/Reference/restore932-first-frame-journal.tsv | 17.364 | journal row 1466, update 16.48 ms, vm 16.457 ms, present 0.019 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/Reference/restore932-first-frame-journal.tsv | 17.180 | journal row 1470, update 16.559 ms, vm 16.539 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/Reference/restore932-first-frame-journal.tsv | 17.120 | journal row 1477, update 16.559 ms, vm 16.54 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/Reference/restore932-first-frame-journal.tsv | 16.871 | journal row 1479, update 16.278 ms, vm 16.257 ms, present 0.018 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/Reference/restore932-first-frame-journal.tsv | 16.758 | journal row 1480, update 16.2 ms, vm 16.182 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/Reference/restore932-first-frame-journal.tsv | 17.063 | journal row 1485, update 16.508 ms, vm 16.486 ms, present 0.017 ms |

## FB-514: Milestone 960 Title/Save menu: SBUNKIMOVE.BIN at 0x5E0 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad960B, Title/Save menu: SBUNKIMOVE.BIN at 0x5E0. Same place as FB-479, FB-494. Against 958 (FB-494: 11 frames, longest 22.8 ms) 960 has 9, longest 28.3 ms: same within the noise of single runs. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 9 of 9 frames: no single raster call is more than half; the remaining part of the update is not attributed. Cause of the rest: unknown.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/frame-journal.tsv | 20.929 | journal row 4727, update 20.05 ms, vm 20.013 ms, present 0.034 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 20.976 | journal row 4253, update 19.572 ms, vm 19.529 ms, present 0.038 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 23.287 | journal row 3824, update 22.199 ms, vm 22.145 ms, present 0.048 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 21.695 | journal row 4161, update 20.604 ms, vm 20.572 ms, present 0.028 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/frame-journal.tsv | 21.507 | journal row 4125, update 20.093 ms, vm 20.058 ms, present 0.03 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 24.874 | journal row 4781, update 23.512 ms, vm 23.477 ms, present 0.031 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 28.256 | journal row 2665, update 20.875 ms, vm 20.823 ms, present 0.048 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal.tsv | 21.887 | journal row 4341, update 20.911 ms, vm 20.863 ms, present 0.044 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 21.263 | journal row 3716, update 19.287 ms, vm 19.243 ms, present 0.038 ms |

## FB-515: Milestone 960 restored session: STUDIO.BIN at 0x10C0 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad960B, restored session: STUDIO.BIN at 0x10C0. Same place as FB-500. Against 958 (FB-500: 1 frames, longest 18.5 ms) 960 has 7, longest 27.1 ms: worse. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 3 of 7 frames: first journal row, raster counters not usable; 3 of 7 frames: no single raster call is more than half; the remaining part of the update is not attributed; 1 of 7 frames: more than half is read (read-back of the picture). 7 of the frames are among the first three passes after a load. The same passes took at most 16.53 ms in all 958 runs, so these slow first passes are new in 960; the story load of MessageA has none. Suspected, not proved: 957 adopts menu images on the main thread during the authored idle sleep (2 ms budget, but one whole image is the unit), which 958 decoded during the load. The journal does not measure the adoption.

**Likely solution:** Log the time of each image adoption (AdoptedWorstMilliseconds exists in the code) and compare with AheadEnabled off; if it is the cause, move the costly part of the adoption to the worker. Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/Reference/restore932-first-frame-journal.tsv | 27.104 | journal row 1, update 27.104 ms, vm 27.01 ms, present 0.013 ms, pass 1 after the load |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/Reference/restore932-first-frame-journal.tsv | 22.249 | journal row 2, update 19.184 ms, vm 19.169 ms, present 0.011 ms, pass 2 after the load |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/Reference/restore932-first-frame-journal.tsv | 22.711 | journal row 1, update 22.711 ms, vm 22.609 ms, present 0.012 ms, pass 1 after the load |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/Reference/restore932-first-frame-journal.tsv | 22.490 | journal row 2, update 19.162 ms, vm 19.147 ms, present 0.012 ms, pass 2 after the load |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/Reference/restore834-frame-journal.tsv | 27.004 | journal row 1, update 27.004 ms, vm 26.884 ms, present 0.012 ms, pass 1 after the load |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/Reference/restore834-frame-journal.tsv | 22.577 | journal row 2, update 19.817 ms, vm 19.801 ms, present 0.012 ms, pass 2 after the load |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/Reference/restore834-frame-journal.tsv | 18.190 | journal row 3, update 16.477 ms, vm 16.461 ms, present 0.012 ms, pass 3 after the load |

## FB-516: Milestone 960 restored session: TOWN.BIN at 0x1FD8 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad960B, restored session: TOWN.BIN at 0x1FD8. Same place as FB-499. Against 958 (FB-499: 4 frames, longest 19.0 ms) 960 has 3, longest 26.9 ms: same within the noise of single runs. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 3 of 3 frames: more than half of the time is outside Update (host or GPU side, not VM). Cause of the rest: unknown.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/Reference/second932/restore834-frame-journal.tsv | 18.243 | journal row 430, update 5.441 ms, vm 0.026 ms, present 5.406 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/Reference/second932/restore834-frame-journal.tsv | 26.910 | journal row 443, update 6.572 ms, vm 0.023 ms, present 6.544 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/Reference-reset1/restore834-frame-journal.tsv | 21.437 | journal row 277, update 5.393 ms, vm 0.024 ms, present 5.365 ms |

## FB-517: Milestone 960 Title/Save menu: SBUNKIMOVE.BIN at 0x678 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad960B, Title/Save menu: SBUNKIMOVE.BIN at 0x678. Same place as FB-476, FB-488. Against 958 (FB-488: 8 frames, longest 25.2 ms) 960 has 9, longest 25.8 ms: same within the noise of single runs. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 8 of 9 frames: no single raster call is more than half; the remaining part of the update is not attributed; 1 of 9 frames: more than half of the time is outside Update (host or GPU side, not VM). Cause of the rest: unknown.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/frame-journal.tsv | 19.956 | journal row 4175, update 19.886 ms, vm 19.858 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 19.641 | journal row 3696, update 19.588 ms, vm 19.497 ms, present 0.02 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 19.561 | journal row 3439, update 19.495 ms, vm 19.466 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 20.123 | journal row 3703, update 20.048 ms, vm 19.995 ms, present 0.013 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/frame-journal.tsv | 21.185 | journal row 3661, update 20.639 ms, vm 20.607 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 19.087 | journal row 4241, update 19.006 ms, vm 18.978 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 20.535 | journal row 2234, update 5.572 ms, vm 5.56 ms, present 0.009 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal.tsv | 19.513 | journal row 3824, update 19.448 ms, vm 19.421 ms, present 0.016 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 25.827 | journal row 3327, update 22.399 ms, vm 22.367 ms, present 0.014 ms |

## FB-518: Milestone 960 restored session: TOWN.BIN at 0xBAC (open)

**Where:** Active displayed updates of the player runs on build CodexLoad960B, restored session: TOWN.BIN at 0xBAC. Same place as FB-498. Against 958 (FB-498: 1 frames, longest 19.1 ms) 960 has 7, longest 25.8 ms: worse. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 2 of 7 frames: first journal row, raster counters not usable; 3 of 7 frames: no single raster call is more than half; the remaining part of the update is not attributed; 2 of 7 frames: more than half is read (read-back of the picture). 5 of the frames are among the first three passes after a load. The same passes took at most 16.53 ms in all 958 runs, so these slow first passes are new in 960; the story load of MessageA has none. Suspected, not proved: 957 adopts menu images on the main thread during the authored idle sleep (2 ms budget, but one whole image is the unit), which 958 decoded during the load. The journal does not measure the adoption.

**Likely solution:** Log the time of each image adoption (AdoptedWorstMilliseconds exists in the code) and compare with AheadEnabled off; if it is the cause, move the costly part of the adoption to the worker. Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/Reference/second932/restore834-frame-journal.tsv | 24.576 | journal row 1, update 24.576 ms, vm 24.561 ms, present 0.011 ms, pass 1 after the load |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/Reference/second932/restore834-frame-journal.tsv | 21.632 | journal row 2, update 19.938 ms, vm 19.921 ms, present 0.012 ms, pass 2 after the load |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/Reference/second932/restore834-frame-journal.tsv | 25.760 | journal row 459, update 20.878 ms, vm 20.863 ms, present 0.01 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/Reference-reset1/restore834-frame-journal.tsv | 25.199 | journal row 1, update 25.199 ms, vm 25.183 ms, present 0.012 ms, pass 1 after the load |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/Reference-reset1/restore834-frame-journal.tsv | 20.919 | journal row 2, update 19.195 ms, vm 19.18 ms, present 0.012 ms, pass 2 after the load |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/Reference-reset1/restore834-frame-journal.tsv | 24.674 | journal row 3, update 21.869 ms, vm 21.85 ms, present 0.014 ms, pass 3 after the load |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/Reference-reset1/restore834-frame-journal.tsv | 16.856 | journal row 303, update 14.847 ms, vm 14.818 ms, present 0.024 ms |

## FB-519: Milestone 960 restored session: SAVE.BIN at 0x33F0 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad960B, restored session: SAVE.BIN at 0x33F0. Same place as FB-489. Against 958 (FB-489: 1 frames, longest 25.2 ms) 960 has 1, longest 24.4 ms: same within the noise of single runs. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 1 of 1 frames: no single raster call is more than half; the remaining part of the update is not attributed. Cause of the rest: unknown.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/Reference/restore932-first-frame-journal.tsv | 24.355 | journal row 1247, update 22.594 ms, vm 22.588 ms, present 0.001 ms |

## FB-520: Milestone 960 restored session: SBUNKIMOVE.BIN at 0x5E0 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad960B, restored session: SBUNKIMOVE.BIN at 0x5E0. Same place as FB-490. Against 958 (FB-490: 3 frames, longest 25.0 ms) 960 has 2, longest 22.6 ms: same within the noise of single runs. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 2 of 2 frames: no single raster call is more than half; the remaining part of the update is not attributed. Cause of the rest: unknown.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/Reference/restore932-first-frame-journal.tsv | 21.099 | journal row 1436, update 19.925 ms, vm 19.873 ms, present 0.047 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/Reference/restore932-first-frame-journal.tsv | 22.622 | journal row 1227, update 20.449 ms, vm 20.403 ms, present 0.041 ms |

## FB-521: Milestone 960 restored session: SBUNKIMOVE.BIN at 0x900 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad960B, restored session: SBUNKIMOVE.BIN at 0x900. Same place as FB-492. Against 958 (FB-492: 2 frames, longest 24.2 ms) 960 has 2, longest 22.1 ms: same within the noise of single runs. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 1 of 2 frames: more than half is read (read-back of the picture); 1 of 2 frames: more than half of the time is outside Update (host or GPU side, not VM). Cause of the rest: unknown.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/Reference/restore932-first-frame-journal.tsv | 19.309 | journal row 1215, update 18.759 ms, vm 18.742 ms, present 0.015 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/Reference/restore932-first-frame-journal.tsv | 22.149 | journal row 1220, update 5.833 ms, vm 5.821 ms, present 0.008 ms |

## FB-522: Milestone 960 restored session: TOWN.BIN at 0x1DE0 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad960B, restored session: TOWN.BIN at 0x1DE0. Same place as FB-501. Against 958 (FB-501: 1 frames, longest 17.7 ms) 960 has 2, longest 20.1 ms: same within the noise of single runs. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 1 of 2 frames: no single raster call is more than half; the remaining part of the update is not attributed; 1 of 2 frames: more than half of the time is outside Update (host or GPU side, not VM). Cause of the rest: unknown.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/Reference-reset1/restore834-frame-journal.tsv | 20.143 | journal row 240, update 17.537 ms, vm 0.03 ms, present 17.502 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/Reference-reset1/restore834-frame-journal.tsv | 18.987 | journal row 249, update 5.282 ms, vm 0.028 ms, present 5.25 ms |

## FB-523: Milestone 960 Title/Save menu: SBUNKI.BIN at 0xCA8 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad960B, Title/Save menu: SBUNKI.BIN at 0xCA8. Same place as FB-477, FB-491. Against 958 (FB-491: 3 frames, longest 24.7 ms) 960 has 2, longest 19.4 ms: better. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 1 of 2 frames: more than half is read (read-back of the picture); 1 of 2 frames: no single raster call is more than half; the remaining part of the update is not attributed. Cause of the rest: unknown.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 19.361 | journal row 2260, update 17.746 ms, vm 17.72 ms, present 0.021 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 19.191 | journal row 3361, update 17.734 ms, vm 17.699 ms, present 0.032 ms |

## FB-524: Milestone 960 Title/Save menu: TITLE.BIN at 0x26D0 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad960B, Title/Save menu: TITLE.BIN at 0x26D0. Same place as FB-493. Against 958 (FB-493: 1 frames, longest 23.1 ms) 960 has 5, longest 18.9 ms: same within the noise of single runs. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 3 of 5 frames: more than half is read (read-back of the picture); 2 of 5 frames: more than half of the time is outside Update (host or GPU side, not VM). Cause of the rest: unknown.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 17.091 | journal row 2, update 14.668 ms, vm 0.022 ms, present 14.639 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 17.487 | journal row 7, update 14.026 ms, vm 0.022 ms, present 13.998 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 17.691 | journal row 8, update 14.892 ms, vm 0.024 ms, present 14.862 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 17.498 | journal row 51, update 7.39 ms, vm 0.021 ms, present 7.364 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal.tsv | 18.870 | journal row 1477, update 5.121 ms, vm 0.029 ms, present 5.086 ms |

## FB-525: Milestone 960 restored session: STUDIO5.BIN at 0x1C8 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad960B, restored session: STUDIO5.BIN at 0x1C8. No entry for this place in 946 or 958. New against 958. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 1 of 2 frames: more than half is read (read-back of the picture); 1 of 2 frames: no single raster call is more than half; the remaining part of the update is not attributed. Cause of the rest: unknown.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/Reference/restore932-first-frame-journal.tsv | 18.126 | journal row 862, update 18.071 ms, vm 18.059 ms, present 0.011 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/Reference/restore932-first-frame-journal.tsv | 18.379 | journal row 705, update 17.809 ms, vm 17.795 ms, present 0.011 ms |

## FB-526: Milestone 960 Title/Save menu: SBUNKIMOVE.BIN at 0x900 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad960B, Title/Save menu: SBUNKIMOVE.BIN at 0x900. Same place as FB-478, FB-495. Against 958 (FB-495: 5 frames, longest 22.8 ms) 960 has 3, longest 17.5 ms: better. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 2 of 3 frames: no single raster call is more than half; the remaining part of the update is not attributed; 1 of 3 frames: more than half is read (read-back of the picture). Cause of the rest: unknown.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 16.898 | journal row 4234, update 16.818 ms, vm 16.802 ms, present 0.014 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 16.914 | journal row 4262, update 10.347 ms, vm 10.32 ms, present 0.024 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 17.487 | journal row 2652, update 17.428 ms, vm 17.412 ms, present 0.015 ms |

## FB-527: Milestone 960 restored session: SBUNKI.BIN at 0xCA8 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad960B, restored session: SBUNKI.BIN at 0xCA8. Same place as FB-496. Against 958 (FB-496: 1 frames, longest 21.9 ms) 960 has 1, longest 16.8 ms: better. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 1 of 1 frames: more than half is read (read-back of the picture). Cause of the rest: unknown.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/Reference/restore932-first-frame-journal.tsv | 16.839 | journal row 1068, update 14.758 ms, vm 14.738 ms, present 0.016 ms |

## FB-528: Milestone 960 startup: LOGO.BIN at 0x28C (open)

**Where:** Startup presentation, not active gameplay; counted separately: opening logo waits of the player runs on build CodexLoad960B. Same boundary as FB-017 and FB-022; not ledgered for 958. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 8 of 50 frames: first journal row, raster counters not usable; 13 of 50 frames: more than half is read (read-back of the picture); 28 of 50 frames: more than half of the time is outside Update (host or GPU side, not VM); 1 of 50 frames: no single raster call is more than half; the remaining part of the update is not attributed. The first logo publication of a run takes 126-157 ms in one update; its cause is unknown.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/frame-journal.tsv | 157.255 | journal row 1, update 157.255 ms, vm 122.067 ms, present 34.988 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/frame-journal.tsv | 33.370 | journal row 2, update 21.317 ms, vm 0.926 ms, present 20.386 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/frame-journal.tsv | 16.731 | journal row 3, update 6.065 ms, vm 0.031 ms, present 6.026 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/frame-journal.tsv | 16.722 | journal row 16, update 14.648 ms, vm 0.029 ms, present 14.613 ms |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/frame-journal.tsv | 18.684 | journal row 213, update 4.253 ms, vm 0.029 ms, present 4.218 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 132.800 | journal row 1, update 132.8 ms, vm 105.587 ms, present 26.947 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 28.608 | journal row 2, update 16.345 ms, vm 1.132 ms, present 15.207 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 45.467 | journal row 3, update 5.797 ms, vm 0.02 ms, present 5.772 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 24.044 | journal row 10, update 12.364 ms, vm 0.019 ms, present 12.34 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 17.306 | journal row 31, update 6.385 ms, vm 0.02 ms, present 6.36 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 21.043 | journal row 57, update 6.628 ms, vm 0.024 ms, present 6.599 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 24.881 | journal row 112, update 7.272 ms, vm 0.018 ms, present 7.249 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 18.389 | journal row 161, update 4.516 ms, vm 0.022 ms, present 4.487 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 137.236 | journal row 1, update 137.236 ms, vm 107.306 ms, present 29.753 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 36.539 | journal row 2, update 24.327 ms, vm 0.716 ms, present 23.607 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 21.328 | journal row 8, update 9.477 ms, vm 0.02 ms, present 9.452 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 16.814 | journal row 14, update 14.857 ms, vm 0.022 ms, present 14.83 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 23.890 | journal row 28, update 5.72 ms, vm 0.019 ms, present 5.694 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 28.160 | journal row 53, update 5.611 ms, vm 0.022 ms, present 5.584 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 27.778 | journal row 119, update 5.026 ms, vm 0.018 ms, present 5.004 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 34.433 | journal row 158, update 4.762 ms, vm 0.02 ms, present 4.737 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 16.674 | journal row 183, update 8.107 ms, vm 0.023 ms, present 8.078 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 16.972 | journal row 210, update 4.477 ms, vm 0.023 ms, present 4.448 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 24.869 | journal row 223, update 5.7 ms, vm 0.019 ms, present 5.676 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 19.531 | journal row 300, update 4.289 ms, vm 0.021 ms, present 4.262 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 125.595 | journal row 1, update 125.595 ms, vm 100.673 ms, present 24.751 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 31.421 | journal row 2, update 19.543 ms, vm 1.031 ms, present 18.508 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 22.850 | journal row 4, update 16.909 ms, vm 0.045 ms, present 16.86 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 16.910 | journal row 8, update 13.5 ms, vm 0.023 ms, present 13.473 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 20.016 | journal row 16, update 3.654 ms, vm 0.025 ms, present 3.625 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 24.522 | journal row 94, update 3.816 ms, vm 0.022 ms, present 3.789 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/frame-journal.tsv | 138.143 | journal row 1, update 138.143 ms, vm 112.285 ms, present 25.611 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/frame-journal.tsv | 32.535 | journal row 2, update 20.705 ms, vm 0.816 ms, present 19.885 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/frame-journal.tsv | 17.416 | journal row 3, update 14.432 ms, vm 0.026 ms, present 14.401 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 130.726 | journal row 1, update 130.726 ms, vm 99.158 ms, present 31.376 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 32.483 | journal row 2, update 20.477 ms, vm 0.953 ms, present 19.519 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 21.657 | journal row 3, update 7.513 ms, vm 0.024 ms, present 7.484 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 17.643 | journal row 6, update 6.642 ms, vm 0.02 ms, present 6.618 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 19.542 | journal row 63, update 5.71 ms, vm 0.02 ms, present 5.682 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 25.196 | journal row 89, update 7.656 ms, vm 0.022 ms, present 7.629 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 28.453 | journal row 114, update 4.588 ms, vm 0.021 ms, present 4.561 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 19.050 | journal row 186, update 5.36 ms, vm 0.018 ms, present 5.337 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 17.942 | journal row 262, update 3.825 ms, vm 0.023 ms, present 3.796 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal.tsv | 142.681 | journal row 1, update 142.681 ms, vm 110.921 ms, present 31.578 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal.tsv | 24.946 | journal row 2, update 12.098 ms, vm 1.089 ms, present 11.003 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal.tsv | 16.781 | journal row 39, update 8.084 ms, vm 0.025 ms, present 8.053 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 132.476 | journal row 1, update 132.476 ms, vm 108.754 ms, present 23.537 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 30.805 | journal row 2, update 19.294 ms, vm 0.774 ms, present 18.515 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 17.131 | journal row 14, update 14.706 ms, vm 0.022 ms, present 14.68 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 25.231 | journal row 60, update 7.446 ms, vm 0.018 ms, present 7.42 ms |

## FB-529: Milestone 960 startup: TITLE.BIN at 0x26D0 (open)

**Where:** Startup presentation, not active gameplay; counted separately: first Title publication of the player runs on build CodexLoad960B. Not ledgered for 958. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Ledger960/frames960.json.

**Likely cause:** Proved by the journal: 8 of 9 frames: no single raster call is more than half; the remaining part of the update is not attributed; 1 of 9 frames: first journal row, raster counters not usable. Cause of the rest: unknown.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/frame-journal.tsv | 23.233 | journal row 1406, update 23.017 ms, vm 18.258 ms, present 4.756 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 21.321 | journal row 1146, update 21.079 ms, vm 15.845 ms, present 5.232 ms |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 23.236 | journal row 1353, update 23.052 ms, vm 17.742 ms, present 5.308 ms |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 20.339 | journal row 1443, update 20.093 ms, vm 16.066 ms, present 4.022 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/frame-journal.tsv | 21.019 | journal row 1347, update 20.758 ms, vm 15.61 ms, present 5.141 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 20.276 | journal row 1381, update 19.584 ms, vm 15.208 ms, present 4.373 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 77.559 | journal row 1, update 77.559 ms, vm 61.165 ms, present 16.388 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal.tsv | 20.950 | journal row 1456, update 20.513 ms, vm 15.754 ms, present 4.756 ms |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 20.235 | journal row 1443, update 20.051 ms, vm 14.938 ms, present 5.109 ms |

## FB-530: Milestone 960 loading: private construction of the loaded session (SAVE.BIN at 0x2D28) (open)

**Where:** Loading, not an active gameplay frame: one blocking update per load on build CodexLoad960B. Same place as FB-503 (958: 13.3-22.7 s). Limit for loads 2 s: NOT met. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate.

**Likely cause:** Proved for the three loads with a stage log (CostsA, SaveA; stages 934): font-region is the largest stage, 7.3-7.9 s (958: 9.9-11.0 s). Suspected for the lower totals: menu images left out of the load by 957, and a quieter machine than for 958; the shares are unknown.

**Likely solution:** Reduce the font-region stage first; repeat with the shipped library on a quiet machine.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/frame-journal.tsv | 13254.610 | journal row 4788, loading |
| Tools/Artifacts/Frontend576/CodexLoad960CostsA/Reference/restore932-first-frame-journal.tsv | 12523.285 | journal row 1497, loading |
| Tools/Artifacts/Frontend576/CodexLoad960MessageA/frame-journal.tsv | 13492.639 | journal row 4314, loading |
| Tools/Artifacts/Frontend576/CodexLoad960MapA/frame-journal.tsv | 13825.020 | journal row 3885, loading |
| Tools/Artifacts/Frontend576/CodexLoad960FieldA/frame-journal.tsv | 20759.658 | journal row 4222, loading |
| Tools/Artifacts/Frontend576/CodexLoad960SaveA/frame-journal.tsv | 13703.007 | journal row 4186, loading |
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/frame-journal.tsv | 13587.780 | journal row 4842, loading |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal-reset1.tsv | 12540.888 | journal row 2726, loading |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/frame-journal.tsv | 13550.895 | journal row 4402, loading |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/frame-journal.tsv | 13577.553 | journal row 3777, loading |

## FB-531: Milestone 960 save command: longest held update (open)

**Where:** Update that starts the save (opcode 19E held) in the player on build CodexLoad960B. Same place as FB-504 (958: 30.5 and 32.0 ms). The driver logs only the longest held update; the other frames of the restored session in SaveWriteA and in the first session of SaveTitleA have no frame journal and are unmeasured. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate.

**Likely cause:** Suspected: taking the save snapshot (beginMs 28.8 and 30.9 of the same runs).

**Likely solution:** Measure with the shipped library, then split or shorten the snapshot.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/Player.log | 29.700 | longestHeldUpdateMs; whole save 1425.3 ms over 4341 passes |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/Player.log | 31.900 | longestHeldUpdateMs; whole save 1510.1 ms over 3922 passes |

## FB-532: Milestone 960 closing: shared files at exit or return to the Title (open)

**Where:** Not an active gameplay frame: SAVE.DAT and RT.DAT are written when the session ends (CANONICAL_SAVE956_SHARED). Same place as FB-505 (958: 997.8-1225.5 ms). Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate.

**Likely cause:** Unknown. The logged time covers the whole closing step.

**Likely solution:** Attribute the closing step before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad960SaveWriteA/Player.log | 945.300 | exit |
| Tools/Artifacts/Frontend576/CodexLoad960SaveReadA/Player.log | 977.900 | exit |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/Player.log | 1047.300 | return to the Title by 009 |
| Tools/Artifacts/Frontend576/CodexLoad960SaveTitleA/Player.log | 937.600 | exit |

## FB-533: Milestone 963 restored session: SAVE.BIN at 0xB0C (open)

**Where:** Active displayed updates of the player runs on build CodexLoad963B, restored session: SAVE.BIN at 0xB0C. Same place as FB-506 (960: 6 values, longest 191.3 ms; other routes, so counts are not comparable). Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Status963/frames963.json.

**Likely cause:** Unknown. The journal shows: 2 of 2 frames contain a garbage collection (its share of the time is not measured); in 0 of 2 more than half of the time is outside Update.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/Reference/restore932-first-frame-journal.tsv | 219.531 | journal row 125, update 219.39 ms, vm 219.378 ms, present 0.009 ms, instructions 8130, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/Reference/restore932-first-frame-journal.tsv | 66.274 | journal row 142, update 66.047 ms, vm 66.027 ms, present 0.017 ms, instructions 5918, gc 0/0/0 |

## FB-534: Milestone 963 Title/Save menu: SAVE.BIN at 0xB0C (open)

**Where:** Active displayed updates of the player runs on build CodexLoad963B, Title/Save menu: SAVE.BIN at 0xB0C. Same place as FB-507 (960: 15 values, longest 178.3 ms; other routes, so counts are not comparable). Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Status963/frames963.json.

**Likely cause:** Unknown. The journal shows: 6 of 6 frames contain a garbage collection (its share of the time is not measured); in 0 of 6 more than half of the time is outside Update.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/frame-journal.tsv | 77.126 | journal row 3155, update 77.079 ms, vm 77.068 ms, present 0.009 ms, instructions 8174, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/frame-journal.tsv | 33.975 | journal row 3332, update 33.911 ms, vm 33.901 ms, present 0.009 ms, instructions 7391, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/frame-journal.tsv | 53.411 | journal row 3696, update 52.199 ms, vm 52.184 ms, present 0.012 ms, instructions 151, gc 1/1/1 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/frame-journal.tsv | 106.844 | journal row 2631, update 106.748 ms, vm 106.737 ms, present 0.009 ms, instructions 8174, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/frame-journal.tsv | 82.261 | journal row 3073, update 82.133 ms, vm 82.12 ms, present 0.011 ms, instructions 5918, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/frame-journal.tsv | 156.481 | journal row 3271, update 156.027 ms, vm 156.016 ms, present 0.009 ms, instructions 8174, gc 0/0/0 |

## FB-535: Milestone 963 restored session: FIELD.BIN at 0x5284 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad963B, restored session: FIELD.BIN at 0x5284. Same place as FB-509 (960: 5 values, longest 44.6 ms; other routes, so counts are not comparable). Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Status963/frames963.json.

**Likely cause:** Unknown. The journal shows: 10 of 10 frames contain a garbage collection (its share of the time is not measured); in 1 of 10 more than half of the time is outside Update.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/Reference/restore834-frame-journal.tsv | 18.808 | journal row 1, update 18.808 ms, vm 14.021 ms, present 4.701 ms, instructions 58, gc 29/29/29 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/Reference/restore834-frame-journal.tsv | 45.119 | journal row 5, update 15.836 ms, vm 15.77 ms, present 0.061 ms, instructions 92, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/Reference/restore834-frame-journal.tsv | 18.119 | journal row 25, update 17.826 ms, vm 17.739 ms, present 0.082 ms, instructions 5, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/Reference/restore834-frame-journal.tsv | 28.433 | journal row 27, update 28.132 ms, vm 28.072 ms, present 0.055 ms, instructions 170, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/Reference/restore834-frame-journal.tsv | 22.456 | journal row 32, update 22.152 ms, vm 22.09 ms, present 0.057 ms, instructions 58, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/Reference/restore834-frame-journal.tsv | 26.526 | journal row 33, update 25.677 ms, vm 25.556 ms, present 0.115 ms, instructions 5, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/Reference/restore834-frame-journal.tsv | 73.853 | journal row 42, update 73.558 ms, vm 73.431 ms, present 0.116 ms, instructions 5553, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/Reference/restore834-frame-journal.tsv | 16.783 | journal row 43, update 15.639 ms, vm 15.535 ms, present 0.099 ms, instructions 45, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/Reference/restore834-frame-journal.tsv | 34.060 | journal row 48, update 33.724 ms, vm 33.616 ms, present 0.103 ms, instructions 5, gc 1/1/1 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/Reference/restore834-frame-journal.tsv | 21.396 | journal row 49, update 21.115 ms, vm 21.046 ms, present 0.064 ms, instructions 84, gc 0/0/0 |

## FB-536: Milestone 963 Title/Save menu: TITLE.BIN at 0x41C (open)

**Where:** Active displayed updates of the player runs on build CodexLoad963B, Title/Save menu: TITLE.BIN at 0x41C. Same place as FB-508 (960: 9 values, longest 59.3 ms; other routes, so counts are not comparable). Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Status963/frames963.json.

**Likely cause:** Unknown. The journal shows: 4 of 4 frames contain a garbage collection (its share of the time is not measured); in 4 of 4 more than half of the time is outside Update.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/frame-journal.tsv | 54.718 | journal row 1337, update 1.5 ms, vm 0.346 ms, present 0.01 ms, instructions 14, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/frame-journal.tsv | 55.697 | journal row 1505, update 1.32 ms, vm 0.322 ms, present 0.01 ms, instructions 14, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/frame-journal.tsv | 70.987 | journal row 1241, update 1.455 ms, vm 0.365 ms, present 0.011 ms, instructions 14, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/frame-journal.tsv | 56.354 | journal row 1517, update 1.852 ms, vm 0.323 ms, present 0.01 ms, instructions 14, gc 0/0/0 |

## FB-537: Milestone 963 restored session: FELLOW.BIN at 0xEC0 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad963B, restored session: FELLOW.BIN at 0xEC0. No entry for this place in 960. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Status963/frames963.json.

**Likely cause:** Unknown. The journal shows: 10 of 10 frames contain a garbage collection (its share of the time is not measured); in 0 of 10 more than half of the time is outside Update. Two of the frames of 33 ms or more run about 58000 instructions and one has a collection; the others are unknown (Tools/Artifacts/Save963Chain/result.md).

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/Reference/equip963-frame-journal.tsv | 35.174 | journal row 32, update 34.882 ms, vm 34.863 ms, present 0.013 ms, instructions 57478, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/Reference/equip963-frame-journal.tsv | 19.425 | journal row 70, update 18.354 ms, vm 18.316 ms, present 0.034 ms, instructions 4, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/Reference/equip963-frame-journal.tsv | 36.507 | journal row 133, update 36.253 ms, vm 36.234 ms, present 0.015 ms, instructions 5676, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/Reference/equip963-frame-journal.tsv | 24.258 | journal row 162, update 24.071 ms, vm 24.052 ms, present 0.015 ms, instructions 32127, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/Reference/equip963-frame-journal.tsv | 17.086 | journal row 177, update 16.884 ms, vm 16.861 ms, present 0.018 ms, instructions 31, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/Reference/equip963-frame-journal.tsv | 27.305 | journal row 240, update 27.072 ms, vm 27.056 ms, present 0.013 ms, instructions 5180, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/Reference/equip963-frame-journal.tsv | 44.856 | journal row 269, update 44.64 ms, vm 44.601 ms, present 0.034 ms, instructions 32684, gc 1/1/1 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/Reference/equip963-frame-journal.tsv | 38.389 | journal row 28, update 38.18 ms, vm 38.162 ms, present 0.014 ms, instructions 58041, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/Reference/equip963-frame-journal.tsv | 48.051 | journal row 153, update 47.844 ms, vm 47.829 ms, present 0.012 ms, instructions 5404, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/Reference/equip963-frame-journal.tsv | 31.027 | journal row 173, update 30.844 ms, vm 30.827 ms, present 0.013 ms, instructions 32695, gc 0/0/0 |

## FB-538: Milestone 963 Title/Save menu: SAVE.BIN at 0x8138 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad963B, Title/Save menu: SAVE.BIN at 0x8138. Same place as FB-510 (960: 84 values, longest 32.4 ms; other routes, so counts are not comparable). Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Status963/frames963.json.

**Likely cause:** Unknown. The journal shows: 37 of 37 frames contain a garbage collection (its share of the time is not measured); in 3 of 37 more than half of the time is outside Update.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/frame-journal.tsv | 28.826 | journal row 4178, update 27.815 ms, vm 27.797 ms, present 0.015 ms, instructions 53, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/frame-journal.tsv | 17.687 | journal row 4182, update 16.863 ms, vm 16.847 ms, present 0.014 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/frame-journal.tsv | 17.111 | journal row 4187, update 16.512 ms, vm 16.495 ms, present 0.014 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/frame-journal.tsv | 22.405 | journal row 4189, update 21.565 ms, vm 14.597 ms, present 6.962 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/frame-journal.tsv | 17.274 | journal row 4192, update 16.397 ms, vm 16.379 ms, present 0.013 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/frame-journal.tsv | 17.586 | journal row 4197, update 13.87 ms, vm 13.855 ms, present 0.011 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/frame-journal.tsv | 16.827 | journal row 4204, update 16.086 ms, vm 16.069 ms, present 0.014 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/frame-journal.tsv | 17.856 | journal row 4208, update 17.202 ms, vm 17.184 ms, present 0.014 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/frame-journal.tsv | 17.786 | journal row 4213, update 5.464 ms, vm 5.45 ms, present 0.011 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/frame-journal.tsv | 27.362 | journal row 4391, update 26.199 ms, vm 26.181 ms, present 0.015 ms, instructions 53, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/frame-journal.tsv | 17.080 | journal row 4398, update 16.408 ms, vm 16.39 ms, present 0.015 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/frame-journal.tsv | 16.905 | journal row 4399, update 16.147 ms, vm 16.13 ms, present 0.014 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/frame-journal.tsv | 16.688 | journal row 4403, update 15.974 ms, vm 15.958 ms, present 0.011 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/frame-journal.tsv | 17.916 | journal row 4407, update 17.376 ms, vm 17.35 ms, present 0.023 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/frame-journal.tsv | 16.747 | journal row 4410, update 15.974 ms, vm 15.953 ms, present 0.016 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/frame-journal.tsv | 17.119 | journal row 4415, update 16.558 ms, vm 16.536 ms, present 0.018 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/frame-journal.tsv | 16.803 | journal row 4418, update 16.253 ms, vm 16.234 ms, present 0.015 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/frame-journal.tsv | 18.459 | journal row 4421, update 17.895 ms, vm 17.878 ms, present 0.013 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/frame-journal.tsv | 16.789 | journal row 4425, update 15.918 ms, vm 15.901 ms, present 0.013 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/frame-journal.tsv | 34.896 | journal row 3866, update 33.633 ms, vm 33.607 ms, present 0.022 ms, instructions 53, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/frame-journal.tsv | 17.333 | journal row 3867, update 16.647 ms, vm 16.629 ms, present 0.015 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/frame-journal.tsv | 16.681 | journal row 3871, update 15.437 ms, vm 15.421 ms, present 0.013 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/frame-journal.tsv | 17.581 | journal row 3876, update 16.733 ms, vm 16.716 ms, present 0.014 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/frame-journal.tsv | 17.150 | journal row 3879, update 16.535 ms, vm 16.52 ms, present 0.012 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/frame-journal.tsv | 16.949 | journal row 3886, update 16.195 ms, vm 16.176 ms, present 0.015 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/frame-journal.tsv | 18.089 | journal row 3889, update 17.485 ms, vm 17.467 ms, present 0.014 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/frame-journal.tsv | 18.446 | journal row 3893, update 8.095 ms, vm 8.082 ms, present 0.01 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/frame-journal.tsv | 27.518 | journal row 4305, update 26.319 ms, vm 26.302 ms, present 0.014 ms, instructions 53, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/frame-journal.tsv | 18.049 | journal row 4306, update 17.321 ms, vm 17.303 ms, present 0.013 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/frame-journal.tsv | 17.076 | journal row 4309, update 16.538 ms, vm 16.522 ms, present 0.013 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/frame-journal.tsv | 17.288 | journal row 4311, update 16.675 ms, vm 16.659 ms, present 0.013 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/frame-journal.tsv | 18.228 | journal row 4317, update 17.211 ms, vm 17.193 ms, present 0.015 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/frame-journal.tsv | 17.701 | journal row 4324, update 7.2 ms, vm 7.182 ms, present 0.015 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/frame-journal.tsv | 16.780 | journal row 4331, update 15.952 ms, vm 15.93 ms, present 0.019 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/frame-journal.tsv | 18.249 | journal row 4339, update 17.597 ms, vm 17.581 ms, present 0.013 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/frame-journal.tsv | 17.790 | journal row 4342, update 17.222 ms, vm 17.204 ms, present 0.014 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/frame-journal.tsv | 17.209 | journal row 4344, update 16.688 ms, vm 16.672 ms, present 0.013 ms, instructions 119, gc 0/0/0 |

## FB-539: Milestone 963 restored session: TOWN.BIN at 0xBAC (open)

**Where:** Active displayed updates of the player runs on build CodexLoad963B, restored session: TOWN.BIN at 0xBAC. Same place as FB-518 (960: 7 values, longest 25.8 ms; other routes, so counts are not comparable). Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Status963/frames963.json.

**Likely cause:** Unknown. The journal shows: 2 of 2 frames contain a garbage collection (its share of the time is not measured); in 0 of 2 more than half of the time is outside Update.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/Reference/equip963-frame-journal.tsv | 34.468 | journal row 296, update 34.31 ms, vm 34.292 ms, present 0.014 ms, instructions 291, gc 1/1/1 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/Reference/equip963-frame-journal.tsv | 20.092 | journal row 231, update 19.844 ms, vm 19.826 ms, present 0.015 ms, instructions 291, gc 0/0/0 |

## FB-540: Milestone 963 restored session: SAVE.BIN at 0x8138 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad963B, restored session: SAVE.BIN at 0x8138. Same place as FB-513 (960: 9 values, longest 28.7 ms; other routes, so counts are not comparable). Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Status963/frames963.json.

**Likely cause:** Unknown. The journal shows: 13 of 13 frames contain a garbage collection (its share of the time is not measured); in 0 of 13 more than half of the time is outside Update.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/Reference/restore932-first-frame-journal.tsv | 30.737 | journal row 248, update 29.796 ms, vm 29.78 ms, present 0.013 ms, instructions 53, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/Reference/restore932-first-frame-journal.tsv | 16.883 | journal row 252, update 15.914 ms, vm 15.896 ms, present 0.014 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/Reference/restore932-first-frame-journal.tsv | 17.343 | journal row 256, update 16.583 ms, vm 16.566 ms, present 0.013 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/Reference/restore932-first-frame-journal.tsv | 17.927 | journal row 258, update 17.133 ms, vm 17.116 ms, present 0.013 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/Reference/restore932-first-frame-journal.tsv | 16.937 | journal row 260, update 16.329 ms, vm 16.31 ms, present 0.014 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/Reference/restore932-first-frame-journal.tsv | 16.786 | journal row 261, update 16.186 ms, vm 16.167 ms, present 0.014 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/Reference/restore932-first-frame-journal.tsv | 16.993 | journal row 265, update 16.405 ms, vm 16.385 ms, present 0.015 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/Reference/restore932-first-frame-journal.tsv | 17.177 | journal row 266, update 16.542 ms, vm 16.523 ms, present 0.014 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/Reference/restore932-first-frame-journal.tsv | 17.089 | journal row 267, update 16.422 ms, vm 16.403 ms, present 0.015 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/Reference/restore932-first-frame-journal.tsv | 17.434 | journal row 279, update 16.841 ms, vm 16.823 ms, present 0.013 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/Reference/restore932-first-frame-journal.tsv | 16.745 | journal row 282, update 15.863 ms, vm 15.846 ms, present 0.013 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/Reference/restore932-first-frame-journal.tsv | 17.055 | journal row 284, update 16.483 ms, vm 16.466 ms, present 0.014 ms, instructions 119, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/Reference/restore932-first-frame-journal.tsv | 16.797 | journal row 287, update 16.216 ms, vm 16.195 ms, present 0.017 ms, instructions 119, gc 0/0/0 |

## FB-541: Milestone 963 Title/Save menu: SBUNKIMOVE.BIN at 0x5E0 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad963B, Title/Save menu: SBUNKIMOVE.BIN at 0x5E0. Same place as FB-514 (960: 9 values, longest 28.3 ms; other routes, so counts are not comparable). Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Status963/frames963.json.

**Likely cause:** Unknown. The journal shows: 5 of 5 frames contain a garbage collection (its share of the time is not measured); in 1 of 5 more than half of the time is outside Update.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/frame-journal.tsv | 20.310 | journal row 4158, update 19.246 ms, vm 19.216 ms, present 0.026 ms, instructions 7, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/frame-journal.tsv | 22.166 | journal row 4371, update 19.834 ms, vm 19.798 ms, present 0.033 ms, instructions 7, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/frame-journal.tsv | 22.057 | journal row 3847, update 20.978 ms, vm 20.94 ms, present 0.034 ms, instructions 7, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/frame-journal.tsv | 19.577 | journal row 3863, update 5.465 ms, vm 5.452 ms, present 0.011 ms, instructions 7, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/frame-journal.tsv | 21.881 | journal row 4285, update 20.893 ms, vm 20.862 ms, present 0.028 ms, instructions 7, gc 0/0/0 |

## FB-542: Milestone 963 restored session: STUDIO5.BIN at 0x1C8 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad963B, restored session: STUDIO5.BIN at 0x1C8. Same place as FB-525 (960: 2 values, longest 18.4 ms; other routes, so counts are not comparable). Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Status963/frames963.json.

**Likely cause:** Unknown. The journal shows: 1 of 1 frames contain a garbage collection (its share of the time is not measured); in 0 of 1 more than half of the time is outside Update.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/Reference/restore932-first-frame-journal.tsv | 21.609 | journal row 84, update 12.898 ms, vm 12.879 ms, present 0.014 ms, instructions 4, gc 0/0/0 |

## FB-543: Milestone 963 restored session: SBUNKIMOVE.BIN at 0x5E0 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad963B, restored session: SBUNKIMOVE.BIN at 0x5E0. Same place as FB-520 (960: 2 values, longest 22.6 ms; other routes, so counts are not comparable). Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Status963/frames963.json.

**Likely cause:** Unknown. The journal shows: 1 of 1 frames contain a garbage collection (its share of the time is not measured); in 0 of 1 more than half of the time is outside Update.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/Reference/restore932-first-frame-journal.tsv | 21.109 | journal row 228, update 20.191 ms, vm 20.158 ms, present 0.03 ms, instructions 7, gc 0/0/0 |

## FB-544: Milestone 963 Title/Save menu: SBUNKIMOVE.BIN at 0x678 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad963B, Title/Save menu: SBUNKIMOVE.BIN at 0x678. Same place as FB-517 (960: 9 values, longest 25.8 ms; other routes, so counts are not comparable). Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Status963/frames963.json.

**Likely cause:** Unknown. The journal shows: 4 of 4 frames contain a garbage collection (its share of the time is not measured); in 0 of 4 more than half of the time is outside Update.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/frame-journal.tsv | 19.686 | journal row 3661, update 18.571 ms, vm 18.54 ms, present 0.014 ms, instructions 352, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/frame-journal.tsv | 20.179 | journal row 3841, update 19.697 ms, vm 19.675 ms, present 0.012 ms, instructions 352, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/frame-journal.tsv | 20.642 | journal row 3356, update 20.555 ms, vm 20.526 ms, present 0.014 ms, instructions 352, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/frame-journal.tsv | 20.136 | journal row 3751, update 19.668 ms, vm 19.64 ms, present 0.014 ms, instructions 352, gc 0/0/0 |

## FB-545: Milestone 963 restored session: SBUNKIMOVE.BIN at 0x900 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad963B, restored session: SBUNKIMOVE.BIN at 0x900. Same place as FB-521 (960: 2 values, longest 22.1 ms; other routes, so counts are not comparable). Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Status963/frames963.json.

**Likely cause:** Unknown. The journal shows: 1 of 1 frames contain a garbage collection (its share of the time is not measured); in 0 of 1 more than half of the time is outside Update.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/Reference/restore932-first-frame-journal.tsv | 17.753 | journal row 210, update 17.608 ms, vm 17.596 ms, present 0.009 ms, instructions 128, gc 0/0/0 |

## FB-546: Milestone 963 Title/Save menu: SBUNKIMOVE.BIN at 0x900 (open)

**Where:** Active displayed updates of the player runs on build CodexLoad963B, Title/Save menu: SBUNKIMOVE.BIN at 0x900. Same place as FB-526 (960: 3 values, longest 17.5 ms; other routes, so counts are not comparable). Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Status963/frames963.json.

**Likely cause:** Unknown. The journal shows: 2 of 2 frames contain a garbage collection (its share of the time is not measured); in 1 of 2 more than half of the time is outside Update.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/frame-journal.tsv | 16.680 | journal row 3832, update 16.471 ms, vm 16.457 ms, present 0.012 ms, instructions 128, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/frame-journal.tsv | 17.480 | journal row 3841, update 4.494 ms, vm 4.482 ms, present 0.009 ms, instructions 12, gc 0/0/0 |

## FB-547: Milestone 963 startup: LOGO.BIN at 0x28C (open)

**Where:** Startup presentation, not active gameplay, of the player runs on build CodexLoad963B, startup: LOGO.BIN at 0x28C. Same place as FB-528 (960: 50 values, longest 157.3 ms; other routes, so counts are not comparable). Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Status963/frames963.json.

**Likely cause:** Unknown. The journal shows: 14 of 14 frames contain a garbage collection (its share of the time is not measured); in 5 of 14 more than half of the time is outside Update.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/frame-journal.tsv | 122.833 | journal row 1, update 122.833 ms, vm 99.099 ms, present 23.53 ms, instructions 103561, gc 110/110/110 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/frame-journal.tsv | 21.430 | journal row 2, update 14.763 ms, vm 0.714 ms, present 14.045 ms, instructions 0, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/frame-journal.tsv | 16.777 | journal row 31, update 7.777 ms, vm 0.017 ms, present 7.756 ms, instructions 0, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/frame-journal.tsv | 117.753 | journal row 1, update 117.753 ms, vm 93.368 ms, present 24.201 ms, instructions 103561, gc 110/110/110 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/frame-journal.tsv | 26.280 | journal row 2, update 19.051 ms, vm 0.797 ms, present 18.248 ms, instructions 0, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/frame-journal.tsv | 16.991 | journal row 16, update 8.836 ms, vm 0.022 ms, present 8.81 ms, instructions 0, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/frame-journal.tsv | 22.260 | journal row 72, update 7.389 ms, vm 0.019 ms, present 7.364 ms, instructions 0, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/frame-journal.tsv | 129.948 | journal row 1, update 129.948 ms, vm 101.702 ms, present 27.991 ms, instructions 103561, gc 89/89/89 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/frame-journal.tsv | 16.909 | journal row 2, update 7.946 ms, vm 1.321 ms, present 6.62 ms, instructions 0, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/frame-journal.tsv | 20.919 | journal row 268, update 4.58 ms, vm 0.025 ms, present 4.55 ms, instructions 0, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/frame-journal.tsv | 112.891 | journal row 1, update 112.891 ms, vm 89.752 ms, present 22.695 ms, instructions 103561, gc 85/85/85 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/frame-journal.tsv | 25.481 | journal row 2, update 18.748 ms, vm 0.699 ms, present 18.045 ms, instructions 0, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/frame-journal.tsv | 19.408 | journal row 25, update 11.958 ms, vm 0.03 ms, present 11.922 ms, instructions 0, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/frame-journal.tsv | 16.768 | journal row 213, update 4.881 ms, vm 0.092 ms, present 4.785 ms, instructions 0, gc 0/0/0 |

## FB-548: Milestone 963 startup: TITLE.BIN at 0x26D0 (open)

**Where:** Startup presentation, not active gameplay, of the player runs on build CodexLoad963B, startup: TITLE.BIN at 0x26D0. Same place as FB-529 (960: 9 values, longest 77.6 ms; other routes, so counts are not comparable). Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Status963/frames963.json.

**Likely cause:** Unknown. The journal shows: 4 of 4 frames contain a garbage collection (its share of the time is not measured); in 0 of 4 more than half of the time is outside Update.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/frame-journal.tsv | 18.628 | journal row 1284, update 18.419 ms, vm 13.99 ms, present 4.426 ms, instructions 63, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/frame-journal.tsv | 18.801 | journal row 1452, update 18.616 ms, vm 14.5 ms, present 4.114 ms, instructions 63, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/frame-journal.tsv | 19.838 | journal row 1188, update 19.599 ms, vm 14.332 ms, present 5.263 ms, instructions 63, gc 0/0/0 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/frame-journal.tsv | 23.552 | journal row 1464, update 23.374 ms, vm 16.322 ms, present 7.05 ms, instructions 63, gc 0/0/0 |

## FB-549: Milestone 963 loading: private construction of the loaded session (SAVE.BIN at 0x2D28) (open)

**Where:** Loading, not an active gameplay frame (limit 2 s), of the player runs on build CodexLoad963B, loading: private construction of the loaded session (SAVE.BIN at 0x2D28). Same place as FB-530 (960: 10 values, longest 20759.7 ms; other routes, so counts are not comparable). Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Status963/frames963.json.

**Likely cause:** Partly known: about 1.15 s of a first load are new glyph outlines (Tools/Artifacts/Workflow/handoff-20261223-2320.md). The Field load of 7.8 s was not examined.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/frame-journal.tsv | 3188.683 | journal row 4219, update 3187.531 ms, vm 3187.527 ms, present 0.001 ms, instructions 5, gc 16/16/16 |
| Tools/Artifacts/Frontend576/CodexLoad963EquipLoadC/frame-journal.tsv | 3538.646 | journal row 4432, update 3537.512 ms, vm 3537.509 ms, present 0.001 ms, instructions 5, gc 16/16/16 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/frame-journal.tsv | 3348.174 | journal row 3907, update 3345.905 ms, vm 3345.9 ms, present 0.001 ms, instructions 5, gc 16/16/16 |
| Tools/Artifacts/Frontend576/CodexLoad963CostsA/Reference/restore932-first-frame-journal.tsv | 1620.577 | journal row 289, update 1619.456 ms, vm 1619.452 ms, present 0.001 ms, instructions 5, gc 5/5/5 |
| Tools/Artifacts/Frontend576/CodexLoad963FieldA/frame-journal.tsv | 7825.991 | journal row 4346, update 7824.593 ms, vm 7824.589 ms, present 0.001 ms, instructions 5, gc 31/31/31 |

## FB-550: Milestone 963 loading: private construction of the loaded session (SETTOOLLIST.BIN at 0xB78) (open)

**Where:** Loading, not an active gameplay frame (limit 2 s), of the player runs on build CodexLoad963B, loading: private construction of the loaded session (SETTOOLLIST.BIN at 0xB78). No entry for this place in 960. Scope: private desktop, test raster library (not the shipped one), single runs; diagnostic values, never a pass or failure of the 33 ms gate. Evidence: Tools/Artifacts/Status963/frames963.json.

**Likely cause:** Partly known: about 1.15 s of a first load are new glyph outlines (Tools/Artifacts/Workflow/handoff-20261223-2320.md). The Field load of 7.8 s was not examined.

**Likely solution:** Measure with the shipped library on a normal desktop and a quiet machine, then attribute before optimizing.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexLoad963EquipSaveC/Reference/equip963-frame-journal.tsv | 18.920 | journal row 268, update 18.741 ms, vm 18.737 ms, present 0.0 ms, instructions 100000, gc 0/0/0 |
