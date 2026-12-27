# RCDS-007 delivery report: measure

- Commit: 54d5e548001077ec8f785682b6b5d44c1cbe4d62 (clean checkout)
- System: Windows-11-10.0.26300-SP0, 12 processors, Python 3.13.17, Playwright 1.66.1
- Duration: 463 s
- limited: chromium 161.0.8219.4
- chromium: chromium 161.0.8219.4
- firefox: firefox 162.0.1

Median [range] in milliseconds.

| Profile | Delivery | Cold start | Direct query | Reload | First edit | Later edits | Invalid edit | Recovery |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| limited | plain | 16498 [16271–17502] | 3950 [3860–4859] | 3831 [3791–4654] | 568 [536–764] | 76 [66–97] | 75 [73–103] | 68 [65–89] |
| limited | gzip | 9681 [9080–10504] | 4033 [3968–4924] | 4681 [3722–5224] | 765 [554–865] | 91 [68–98] | 95 [72–111] | 82 [68–108] |
| limited | br | 8206 [8130–9505] | 3981 [3852–5268] | 4133 [3816–4643] | 749 [567–858] | 88 [68–98] | 90 [76–102] | 90 [68–106] |
| chromium | plain | 731 [723–746] | 560 [552–662] | 546 [531–590] | 89 [86–90] | 13 [12–16] | 13 [13–13] | 12 [11–18] |
| chromium | gzip | 766 [746–777] | 579 [574–583] | 564 [556–579] | 87 [86–95] | 12 [11–17] | 15 [13–16] | 12 [11–12] |
| chromium | br | 802 [786–806] | 635 [596–647] | 601 [601–611] | 94 [92–101] | 13 [13–17] | 16 [15–16] | 12 [12–17] |
| firefox | plain | 947 [925–1038] | 901 [836–972] | 896 [839–998] | 133 [121–172] | 22 [21–29] | 19 [18–26] | 19 [18–25] |
| firefox | gzip | 944 [878–979] | 866 [825–929] | 847 [815–872] | 130 [125–172] | 24 [21–28] | 20 [18–23] | 20 [19–24] |
| firefox | br | 924 [913–981] | 930 [864–1000] | 850 [810–998] | 146 [128–164] | 25 [21–30] | 19 [18–25] | 19 [18–25] |

| Profile | Delivery | Failed runs | Cold over 10 s | First edits over 500 ms | Cold bytes | Reload bytes | Requests: cold, reload, five edits |
| --- | --- | --- | --- | --- | --- | --- | --- |
| limited | plain | 0/5 | 5/5 | 5/5 | 7,483,782 | 0 | 45, 45, 0 |
| limited | gzip | 0/5 | 2/5 | 5/5 | 2,968,119 | 0 | 45, 45, 0 |
| limited | br | 0/5 | 0/5 | 5/5 | 2,393,149 | 0 | 45, 45, 0 |
| chromium | plain | 0/5 | 0/5 | 0/5 | 7,483,782 | 0 | 45, 45, 0 |
| chromium | gzip | 0/5 | 0/5 | 0/5 | 2,968,119 | 0 | 45, 45, 0 |
| chromium | br | 0/5 | 0/5 | 0/5 | 2,393,149 | 0 | 45, 45, 0 |
| firefox | plain | 0/5 | 0/5 | 0/5 | 7,483,782 | 0 | 45, 45, 0 |
| firefox | gzip | 0/5 | 0/5 | 0/5 | 2,968,119 | 0 | 45, 45, 0 |
| firefox | br | 0/5 | 0/5 | 0/5 | 2,393,149 | 0 | 45, 45, 0 |

Every run, in milliseconds:

```text
profile delivery run cold query reload edit later invalid recovery
limited plain 0 16498 3950 3831 568 77/75 73 68
limited plain 1 16271 3860 3791 553 71/69 75 66
limited plain 2 16297 3874 3803 536 70/66 73 65
limited plain 3 17502 4859 4654 764 94/93 103 89
limited plain 4 17327 4805 4604 751 97/87 92 86
limited gzip 0 9681 3968 4073 554 74/68 72 68
limited gzip 1 9108 4033 3722 560 74/69 73 68
limited gzip 2 9080 4020 5224 865 98/94 111 108
limited gzip 3 10504 4924 4758 785 98/93 95 82
limited gzip 4 10287 4857 4681 765 89/93 109 99
limited br 0 8130 3981 3816 575 73/70 76 68
limited br 1 8184 3899 3823 567 73/68 76 68
limited br 2 8206 3852 4133 858 87/95 90 106
limited br 3 9486 4886 4643 749 93/89 94 90
limited br 4 9505 5268 4585 764 98/94 102 92
chromium plain 0 732 662 590 89 12/15 13 17
chromium plain 1 731 555 558 86 14/12 13 11
chromium plain 2 746 568 546 88 14/12 13 18
chromium plain 3 723 552 531 89 12/16 13 11
chromium plain 4 730 560 536 90 12/16 13 12
chromium gzip 0 766 574 579 95 12/11 15 12
chromium gzip 1 751 581 557 88 12/17 13 11
chromium gzip 2 777 577 564 87 12/15 13 12
chromium gzip 3 746 583 556 87 12/12 15 12
chromium gzip 4 772 579 572 86 12/11 16 12
chromium br 0 786 635 610 94 13/13 15 13
chromium br 1 802 596 601 92 14/15 16 17
chromium br 2 788 632 601 94 16/13 15 12
chromium br 3 802 644 611 96 14/17 16 12
chromium br 4 806 647 601 101 13/13 16 12
firefox plain 0 925 901 896 172 29/27 26 23
firefox plain 1 947 913 998 169 29/24 22 25
firefox plain 2 1038 865 995 133 22/21 19 18
firefox plain 3 949 836 839 131 23/22 18 19
firefox plain 4 947 972 874 121 21/21 19 19
firefox gzip 0 979 831 826 171 26/26 22 23
firefox gzip 1 918 890 847 172 28/26 23 24
firefox gzip 2 944 825 815 128 21/24 20 19
firefox gzip 3 959 866 872 125 24/21 19 20
firefox gzip 4 878 929 859 130 23/22 18 20
firefox br 0 915 898 850 164 25/27 25 23
firefox br 1 913 951 998 158 29/25 25 25
firefox br 2 979 930 864 146 30/21 19 19
firefox br 3 924 864 814 128 25/22 19 18
firefox br 4 981 1000 810 128 21/22 18 19

profile delivery run observed cold/bytes,requests,304 query/bytes,requests,304 reload/bytes,requests,304 editRequests
limited plain 0 plain 7483782 45 0 | 2649 45 44 | 0 45 45 0
limited plain 1 plain 7483782 45 0 | 2649 45 44 | 0 45 45 0
limited plain 2 plain 7483782 45 0 | 2649 45 44 | 0 45 45 0
limited plain 3 plain 7483782 45 0 | 2649 45 44 | 0 45 45 0
limited plain 4 plain 7483782 45 0 | 2649 45 44 | 0 45 45 0
limited gzip 0 gzip 2968119 45 0 | 1184 45 44 | 0 45 45 0
limited gzip 1 gzip 2968119 45 0 | 1184 45 44 | 0 45 45 0
limited gzip 2 gzip 2968119 45 0 | 1184 45 44 | 0 45 45 0
limited gzip 3 gzip 2968119 45 0 | 1184 45 44 | 0 45 45 0
limited gzip 4 gzip 2968119 45 0 | 1184 45 44 | 0 45 45 0
limited br 0 br 2393149 45 0 | 881 45 44 | 0 45 45 0
limited br 1 br 2393149 45 0 | 881 45 44 | 0 45 45 0
limited br 2 br 2393149 45 0 | 881 45 44 | 0 45 45 0
limited br 3 br 2393149 45 0 | 881 45 44 | 0 45 45 0
limited br 4 br 2393149 45 0 | 881 45 44 | 0 45 45 0
chromium plain 0 plain 7483782 45 0 | 2649 45 44 | 0 45 45 0
chromium plain 1 plain 7483782 45 0 | 2649 45 44 | 0 45 45 0
chromium plain 2 plain 7483782 45 0 | 2649 45 44 | 0 45 45 0
chromium plain 3 plain 7483782 45 0 | 2649 45 44 | 0 45 45 0
chromium plain 4 plain 7483782 45 0 | 2649 45 44 | 0 45 45 0
chromium gzip 0 gzip 2968119 45 0 | 1184 45 44 | 0 45 45 0
chromium gzip 1 gzip 2968119 45 0 | 1184 45 44 | 0 45 45 0
chromium gzip 2 gzip 2968119 45 0 | 1184 45 44 | 0 45 45 0
chromium gzip 3 gzip 2968119 45 0 | 1184 45 44 | 0 45 45 0
chromium gzip 4 gzip 2968119 45 0 | 1184 45 44 | 0 45 45 0
chromium br 0 br 2393149 45 0 | 881 45 44 | 0 45 45 0
chromium br 1 br 2393149 45 0 | 881 45 44 | 0 45 45 0
chromium br 2 br 2393149 45 0 | 881 45 44 | 0 45 45 0
chromium br 3 br 2393149 45 0 | 881 45 44 | 0 45 45 0
chromium br 4 br 2393149 45 0 | 881 45 44 | 0 45 45 0
firefox plain 0 plain 7483782 45 0 | 2649 45 44 | 0 45 45 0
firefox plain 1 plain 7483782 45 0 | 2649 45 44 | 0 45 45 0
firefox plain 2 plain 7483782 45 0 | 2649 45 44 | 0 45 45 0
firefox plain 3 plain 7483782 45 0 | 2649 45 44 | 0 45 45 0
firefox plain 4 plain 7483782 45 0 | 2649 45 44 | 0 45 45 0
firefox gzip 0 gzip 2968119 45 0 | 1184 45 44 | 0 45 45 0
firefox gzip 1 gzip 2968119 45 0 | 1184 45 44 | 0 45 45 0
firefox gzip 2 gzip 2968119 45 0 | 1184 45 44 | 0 45 45 0
firefox gzip 3 gzip 2968119 45 0 | 1184 45 44 | 0 45 45 0
firefox gzip 4 gzip 2968119 45 0 | 1184 45 44 | 0 45 45 0
firefox br 0 br 2393149 45 0 | 881 45 44 | 0 45 45 0
firefox br 1 br 2393149 45 0 | 881 45 44 | 0 45 45 0
firefox br 2 br 2393149 45 0 | 881 45 44 | 0 45 45 0
firefox br 3 br 2393149 45 0 | 881 45 44 | 0 45 45 0
firefox br 4 br 2393149 45 0 | 881 45 44 | 0 45 45 0
```
