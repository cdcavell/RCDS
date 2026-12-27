# USB loopback measurements

Android Chrome 159.0.8154.112

Core 0.0.0-alpha-16+54d5e548001077ec8f785682b6b5d44c1cbe4d62

Median [range] in milliseconds.

| Profile | Delivery | Cold start | Direct query | Reload | First edit | Later edits | Invalid edit | Recovery |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| phone | plain | 824 [804–836] | 465 [453–484] | 452 [450–454] | 80 [76–84] | 13 [11–16] | 11 [11–13] | 13 [12–27] |
| phone | gzip | 782 [726–826] | 483 [459–499] | 478 [463–486] | 82 [78–96] | 13 [11–21] | 12 [11–16] | 14 [11–22] |
| phone | br | 757 [739–770] | 498 [494–508] | 491 [471–507] | 79 [76–82] | 13 [11–22] | 13 [11–15] | 14 [11–16] |

| Profile | Delivery | Failed runs | Cold over 10 s | First edits over 500 ms | Cold bytes | Reload bytes | Requests: cold, reload, five edits |
| --- | --- | --- | --- | --- | --- | --- | --- |
| phone | plain | 0/5 | 0/5 | 0/5 | 7,483,782 | 0 | 45, 45, 0 |
| phone | gzip | 0/5 | 0/5 | 0/5 | 2,968,119 | 0 | 45, 45, 0 |
| phone | br | 1/5 | 0/4 | 0/4 | 2,393,149 | 0 | 45, 45, 0 |

Every run, in milliseconds:

```text
profile delivery run cold query reload edit later invalid recovery
phone plain 0 836 484 452 76 12/15 13 12
phone plain 1 834 475 450 82 15/11 11 12
phone plain 2 804 453 450 80 11/11 11 16
phone plain 3 824 463 452 84 12/16 11 13
phone plain 4 811 465 454 77 15/13 13 27
phone gzip 0 826 459 463 81 15/17 12 13
phone gzip 1 726 499 484 96 12/21 16 14
phone gzip 2 732 467 475 92 12/13 14 22
phone gzip 3 782 483 478 82 19/14 12 11
phone gzip 4 788 496 486 78 12/11 11 17
phone br 0 756 495 471 76 14/11 14 16
phone br 1 739 494 507 81 13/18 15 15
phone br 2 - - - - - - -
phone br 3 770 502 505 77 12/12 12 11
phone br 4 758 508 478 82 12/22 11 13

profile delivery run observed cold/bytes,requests,304 query/bytes,requests,304 reload/bytes,requests,304 editRequests
phone plain 0 plain 7483782 45 0 | 2649 45 44 | 0 45 45 0
phone plain 1 plain 7483782 45 0 | 2649 45 44 | 0 45 45 0
phone plain 2 plain 7483782 45 0 | 2649 45 44 | 0 45 45 0
phone plain 3 plain 7483782 45 0 | 2649 45 44 | 0 45 45 0
phone plain 4 plain 7483782 45 0 | 2649 45 44 | 0 45 45 0
phone gzip 0 gzip 2968119 45 0 | 1184 45 44 | 0 45 45 0
phone gzip 1 gzip 2968119 45 0 | 1184 45 44 | 0 45 45 0
phone gzip 2 gzip 2968119 45 0 | 1184 45 44 | 0 45 45 0
phone gzip 3 gzip 2968119 45 0 | 1184 45 44 | 0 45 45 0
phone gzip 4 gzip 2968119 45 0 | 1184 45 44 | 0 45 45 0
phone br 0 br 2393149 45 0 | 881 45 44 | 0 45 45 0
phone br 1 br 2393149 45 0 | 881 45 44 | 0 45 45 0
phone br 2 - - - - | - - - | - - - -
phone br 3 br 2393149 45 0 | 881 45 44 | 0 45 45 0
phone br 4 br 2393149 45 0 | 881 45 44 | 0 45 45 0
br 2 RuntimeError
```
