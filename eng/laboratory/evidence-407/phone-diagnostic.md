# USB loopback measurements

Android Chrome 159.0.8154.112

Core 0.0.0-alpha-16+54d5e548001077ec8f785682b6b5d44c1cbe4d62

Median [range] in milliseconds.

| Profile | Delivery | Cold start | Direct query | Reload | First edit | Later edits | Invalid edit | Recovery |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| phone | br | 754 [731–817] | 494 [475–515] | 494 [470–509] | 85 [80–90] | 14 [11–25] | 11 [11–17] | 11 [11–17] |

| Profile | Delivery | Failed runs | Cold over 10 s | First edits over 500 ms | Cold bytes | Reload bytes | Requests: cold, reload, five edits |
| --- | --- | --- | --- | --- | --- | --- | --- |
| phone | br | 0/5 | 0/5 | 0/5 | 2,393,149 | 0 | 45, 45, 0 |

Every run, in milliseconds:

```text
profile delivery run cold query reload edit later invalid recovery
phone br 0 731 476 488 85 18/18 11 15
phone br 1 817 475 494 90 11/14 11 11
phone br 2 754 494 470 84 12/11 12 11
phone br 3 760 505 499 85 12/16 11 11
phone br 4 750 515 509 80 13/25 17 17

profile delivery run observed cold/bytes,requests,304 query/bytes,requests,304 reload/bytes,requests,304 editRequests
phone br 0 br 2393149 45 0 | 881 45 44 | 0 45 45 0
phone br 1 br 2393149 45 0 | 881 45 44 | 0 45 45 0
phone br 2 br 2393149 45 0 | 881 45 44 | 0 45 45 0
phone br 3 br 2393149 45 0 | 881 45 44 | 0 45 45 0
phone br 4 br 2393149 45 0 | 881 45 44 | 0 45 45 0
```
