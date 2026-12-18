# Reviewer outreach plan (draft for maintainer approval)

> **Status: draft, not approved, nothing sent.** This folder holds planning material for issue [#151](https://github.com/cdcavell/RCDS/issues/151). No message has been sent, no post published, no service subscribed to and no named person contacted. Each of those needs the maintainer's separate authorization, channel by channel. The folder name starts with `_`, so the site builder does not publish it; the drafts remain publicly visible on GitHub because this repository is public. Exclusion from Pages is not access control. Never commit private correspondence, contact details, private response links, or privately supplied identities or qualifications.

## Purpose

Make the existing independent review calls discoverable to specialists who can check one bounded proof obligation, and record what actually comes back. Outreach succeeds when it produces technical inquiries and scoped review dispositions (including corrections and refutations), not visits, stars, forks or watchers. None of those is evidence of correctness, and no review issue is closed on that basis.

Everything here leads to one destination, the [independent mathematical review](../independent-review.md) page (published at <https://cdcavell.github.io/RCDS/docs/independent-review.html>), which points to the commit-pinned [alpha-5 review packet](../alpha-5-review-packet.md), the [15-minute routes](https://cdcavell.github.io/RCDS/#review-in-15-minutes) and the four review issues: [#122](https://github.com/cdcavell/RCDS/issues/122) (RCDS-001), [#104](https://github.com/cdcavell/RCDS/issues/104) (RCDS-003), [#21](https://github.com/cdcavell/RCDS/issues/21) (RCDS-005) and [#89](https://github.com/cdcavell/RCDS/issues/89) (RCDS-006).

## Files

| File | Contents |
| --- | --- |
| [invitations.md](invitations.md) | Draft invitation texts per audience, a short general version, and a draft update comment for the earlier RCDS-005 request (AsiBackbone Discussion #89) |
| [engagement-log.md](engagement-log.md) | Template for recording technical inquiries and scoped review dispositions |

## Ground rules for any message

- Link the [independent mathematical review](../independent-review.md) page or a pinned obligation, never a moving branch as the review target.
- Say plainly that the arguments were drafted with AI assistance, that no finding is independently validated, and that the result is not claimed to be new.
- Ask for one bounded obligation, not the programme. Welcome negative, corrected and inconclusive outcomes.
- Point to the packet's [How to submit a review](../alpha-5-review-packet.md#how-to-submit-a-review) section for the requirements, including the private alternative. Do not restate or change them in the message.
- Use AI-drafted messages only where the channel explicitly permits that use; disclosure does not override a prohibition. One post per channel; no repeated bumps, cross-posting in quick succession, mass mailing or unsolicited messages to named individuals.
- Follow each channel's own rules. Read them again just before posting: the notes below were checked on 2026-12-18 only as far as stated, and rules change.
- Do not describe RCDS as peer reviewed, validated, novel or a theory, and do not lead with the motivation (the motto or $D\cong F(D)$) in a technical channel.

## Candidate channels

The maintainer chooses whether to use any of these, and in what order. "Fit" is a judgement about the audience, not a promise of a response.

| Audience | Channel | Fit and caveats | Draft to use |
| --- | --- | --- | --- |
| Category theory and coalgebra | Category Theory Community Server (Zulip, `categorytheory.zulipchat.com`); its public archive shows streams such as `community: our work` (sharing one's own work) and `learning: questions` | Good fit for RCDS-001 and RCDS-003. Post once, in the stream whose description fits a request to check one's own draft (probably `community: our work`); read the welcome and code-of-conduct posts first. Needs an account | [Category theory and coalgebra](invitations.md#category-theory-and-coalgebra) |
| Category theory | The moderated `categories` mailing list | Possible fit only if its current moderation policy accepts requests of this kind; check before submitting, and expect it may not | [Category theory and coalgebra](invitations.md#category-theory-and-coalgebra), shortened |
| Functional analysis, linear algebra | Mathematics Stack Exchange | Not recommended for these drafts: its [generative AI policy](https://math.meta.stackexchange.com/questions/35342/what-is-our-policy-on-ai-generated-content/35347) prohibits using generative AI to draft questions or answers. Do not copy the AI-assisted arguments or invitation templates there | None |
| Research mathematicians | MathOverflow | Not recommended: it is for research-level questions, and requests to check a proof are generally off topic there | None |
| Existing Learning audience | [AsiBackbone/Learning issue #578](https://github.com/AsiBackbone/Learning/issues/578) | Open publication proposal for a consolidated call covering RCDS-005, RCDS-006 and RCDS-003, not a verified published article. Coordinate with that proposal rather than start another; if authorized, refresh its review targets to the alpha-5 packet, add RCDS-001 or explicitly limit the scope, and use the stable review destination. Confirm publication and attribution separately | Existing draft in #578, subject to maintainer approval |
| Existing RCDS-005 audience | [AsiBackbone Discussion #89](https://github.com/orgs/AsiBackbone/discussions/89) (pinned, 2026-12-13) | Already public. A maintainer comment can point to the alpha-5 packet without opening a duplicate request | [Discussion #89 update](invitations.md#update-comment-for-asibackbone-discussion-89) |
| People the maintainer already knows | Direct messages to colleagues, a department seminar list or a reading group the maintainer belongs to | Often the most likely route to an attributable review. Contacting a named individual needs separate maintainer authorization for that person | [General version](invitations.md#general-version) |
| GitHub visitors | Pin selected review issues in the RCDS repository (GitHub [allows up to three pins](https://docs.github.com/en/issues/tracking-your-work-with-issues/administering-issues/pinning-an-issue-to-your-repository)); the stable review page links all four | Optional maintainer setting; no message is sent | None |

Not proposed: paid promotion, advertising, newsletters, social-media campaigns, analytics or tracking links, and any automation that posts or messages.

## Suggested sequence

1. Maintainer approves (or edits) the [independent mathematical review](../independent-review.md) page and the drafts.
2. Lowest-cost step first: coordinate the Learning #578 publication proposal, the Discussion #89 update comment and, optionally, pinning selected review issues within the available slots.
3. One audience channel at a time, starting with the best fit (category theory Zulip for RCDS-001 and RCDS-003). Wait for responses before the next channel.
4. Record public or consented, non-sensitive summaries in the [engagement log](engagement-log.md) and reconcile dispositions in the investigation record's review log as the packet describes. Arrange secure handling of private evidence with the maintainer; do not publish it by default.
5. Before further outreach, verify links, status and metadata against the authoritative records and issues; if a new release replaces alpha-5, update the review page and drafts to the new packet.

## Maintainer approval checklist

- [ ] Review page and drafts read and accepted, or edited.
- [ ] Channels chosen, and each channel's current rules read.
- [ ] Each post or message individually authorized; named individuals separately authorized.
- [ ] Posting account and the disclosure line in each draft confirmed.
- [ ] Engagement log started on the date of the first post.

---

Drafted by Anthropic Claude (AI) at the maintainer's request for issue [#151](https://github.com/cdcavell/RCDS/issues/151). **Review status:** not yet reviewed by the maintainer.
