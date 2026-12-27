# RCDS-007 parity report

- Commit: 54d5e548001077ec8f785682b6b5d44c1cbe4d62 (clean checkout)
- RCDS.Core version in every record: `0.0.0-alpha-16+54d5e548001077ec8f785682b6b5d44c1cbe4d62`
- System: Windows-11-10.0.26300-SP0, Python 3.13.17, Playwright 1.66.1
- chromium: 161.0.8219.4
- firefox: 162.0.1
- chromium with ar-EG: ar-EG, icudt_no_CJK.dat
- chromium with en-US: en-US, icudt_EFIGS.dat
- chromium with fr-FR: fr-FR, icudt_EFIGS.dat
- firefox with ar-EG: ar-EG, icudt_no_CJK.dat
- firefox with en-US: en-US, icudt_EFIGS.dat
- firefox with fr-FR: fr-FR, icudt_EFIGS.dat
- Checks: 606, failed: 0, 162 s

## Cases

| Case | Origin | chromium en-US deep link | chromium en-US in place | chromium fr-FR in place | chromium ar-EG in place | firefox en-US deep link | firefox en-US in place | firefox fr-FR in place | firefox ar-EG in place |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| initial | inferred | pass | pass | pass | pass | pass | pass | pass | pass |
| target | inferred | pass | pass | pass | pass | pass | pass | pass | pass |
| non-recurrence | inferred | pass | pass | pass | pass | pass | pass | pass | pass |
| shifted-zero | inferred | pass | pass | pass | pass | pass | pass | pass | pass |
| clock-2 | inferred | pass | pass | pass | pass | pass | pass | pass | pass |
| negative-reading | inferred | pass | pass | pass | pass | pass | pass | pass | pass |
| upper-bounds | inferred | pass | pass | pass | pass | pass | pass | pass | pass |
| lower-bounds | inferred | pass | pass | pass | pass | pass | pass | pass | pass |
| reading-17 | named | pass | pass | pass | pass | pass | pass | pass | pass |
| reading-minus-17 | named | pass | pass | pass | pass | pass | pass | pass | pass |
| clock-3 | named | pass | pass | pass | pass | pass | pass | pass | pass |
| comparison-missing | named | pass | pass | pass | pass | pass | pass | pass | pass |
| malformed-decimal | named | pass | pass | pass | pass | pass | pass | pass | pass |
| reading-repeated | named | pass | pass | pass | pass | pass | pass | pass | pass |
| reading-bare | named | pass | pass | pass | pass | pass | pass | pass | pass |
| encoded-plus | named | pass | pass | pass | pass | pass | pass | pass | pass |
| uppercase-key | named | pass | pass | pass | pass | pass | pass | pass | pass |
| padded-values | named | pass | pass | pass | pass | pass | pass | pass | pass |
| encoded-markup | named | pass | pass | pass | pass | pass | pass | pass | pass |
| reading-101-digits | named | pass | pass | pass | pass | pass | pass | pass | pass |
| encoded-digit | named | pass | pass | pass | pass | pass | pass | pass | pass |
| unicode-minus | named | pass | pass | pass | pass | pass | pass | pass | pass |
| percent-ff | named | pass | pass | pass | pass | pass | pass | pass | pass |
| percent-00 | named | pass | pass | pass | pass | pass | pass | pass | pass |
| empty-query | added | pass | pass | pass | pass | pass | pass | pass | pass |
| unknown-key-only | added | pass | pass | pass | pass | pass | pass | pass | pass |
| fragment-only | added | pass | - | - | - | pass | - | - | - |
| opposite-bounds | added | pass | pass | pass | pass | pass | pass | pass | pass |
| odd-steps-near-bounds | added | pass | pass | pass | pass | pass | pass | pass | pass |
| clock-2-positive-sign | added | pass | pass | pass | pass | pass | pass | pass | pass |
| nonorthogonal | added | pass | pass | pass | pass | pass | pass | pass | pass |
| unencoded-plus | added | pass | pass | pass | pass | pass | pass | pass | pass |
| mixed-case-reordered-unknown | added | pass | pass | pass | pass | pass | pass | pass | pass |
| encoded-key | added | pass | pass | pass | pass | pass | pass | pass | pass |
| empty-segments | added | pass | pass | pass | pass | pass | pass | pass | pass |
| fragment-after-query | added | pass | - | - | - | pass | - | - | - |
| leading-zeros-and-signed-zero | added | pass | pass | pass | pass | pass | pass | pass | pass |
| reading-100-characters | added | pass | pass | pass | pass | pass | pass | pass | pass |
| line-breaks | added | pass | pass | pass | pass | pass | pass | pass | pass |
| no-break-space | added | pass | pass | pass | pass | pass | pass | pass | pass |
| zero-17 | added | pass | pass | pass | pass | pass | pass | pass | pass |
| zero-minus-17 | added | pass | pass | pass | pass | pass | pass | pass | pass |
| compare-17 | added | pass | pass | pass | pass | pass | pass | pass | pass |
| compare-minus-17 | added | pass | pass | pass | pass | pass | pass | pass | pass |
| clock-0 | added | pass | pass | pass | pass | pass | pass | pass | pass |
| clock-signed | added | pass | pass | pass | pass | pass | pass | pass | pass |
| clock-blank | added | pass | pass | pass | pass | pass | pass | pass | pass |
| clock-missing | added | pass | pass | pass | pass | pass | pass | pass | pass |
| clock-repeated | added | pass | pass | pass | pass | pass | pass | pass | pass |
| clock-101-characters | added | pass | pass | pass | pass | pass | pass | pass | pass |
| clock-2-kept-on-error | added | pass | pass | pass | pass | pass | pass | pass | pass |
| only-reading | added | pass | pass | pass | pass | pass | pass | pass | pass |
| all-blank | added | pass | pass | pass | pass | pass | pass | pass | pass |
| all-bare | added | pass | pass | pass | pass | pass | pass | pass | pass |
| whitespace-only | added | pass | pass | pass | pass | pass | pass | pass | pass |
| repeated-across-case | added | pass | pass | pass | pass | pass | pass | pass | pass |
| repeated-bare-and-value | added | pass | pass | pass | pass | pass | pass | pass | pass |
| reading-100-digits | added | pass | pass | pass | pass | pass | pass | pass | pass |
| ten-digit-zero-padding | added | pass | pass | pass | pass | pass | pass | pass | pass |
| exponent | added | pass | pass | pass | pass | pass | pass | pass | pass |
| double-sign | added | pass | pass | pass | pass | pass | pass | pass | pass |
| sign-only | added | pass | pass | pass | pass | pass | pass | pass | pass |
| inner-space | added | pass | pass | pass | pass | pass | pass | pass | pass |
| arabic-indic-digit | added | pass | pass | pass | pass | pass | pass | pass | pass |
| arabic-letter-mark | added | pass | pass | pass | pass | pass | pass | pass | pass |
| bare-percent | added | pass | pass | pass | pass | pass | pass | pass | pass |
| malformed-escape | added | pass | pass | pass | pass | pass | pass | pass | pass |
| second-equals-sign | added | pass | pass | pass | pass | pass | pass | pass | pass |
| semicolon-is-not-a-separator | added | pass | pass | pass | pass | pass | pass | pass | pass |
| four-errors-reordered | added | pass | pass | pass | pass | pass | pass | pass | pass |
| four-other-errors | added | pass | pass | pass | pass | pass | pass | pass | pass |

## Journey

| Step | chromium | firefox |
| --- | --- | --- |
| 00 first visit without a query | pass | pass |
| 01 recorded control: Target reading and one projector period later | pass | pass |
| 02 recorded control: Orthogonal clock projectors | pass | pass |
| 03 recorded control: Shift the clock zero by pi/2 | pass | pass |
| 04 recorded control: Swap clock and rest subsystems | pass | pass |
| 05 Reset | pass | pass |
| 06 valid edit with Calculate | pass | pass |
| 07 same values again | pass | pass |
| 08 valid edit with Enter | pass | pass |
| 09 invalid edit | pass | pass |
| 10 another invalid edit | pass | pass |
| 11 recovery | pass | pass |
| 12 Back to an error | pass | pass |
| 13 Back to another error | pass | pass |
| 14 Back to a result | pass | pass |
| 15 Forward to an error | pass | pass |
| 16 refresh of an error | pass | pass |
| 17 recovery after refresh | pass | pass |
| 18 refresh of a result | pass | pass |
| select and replay mvc target | pass | pass |
| select and replay client target | pass | pass |
| select and replay mvc clock-2 | pass | pass |
| select and replay client clock-2 | pass | pass |
| error links lead to their fields | pass | pass |
| three quick changes keep the last | pass | pass |
