"""Offline #601 tabletop. No Azure client, credentials or live IDs. Prepared by OpenAI Codex."""

from dataclasses import dataclass, replace
import unittest


# Synthetic names stand for full IDs bound to the first request in the private journal.
APP, PLAN = "trial/sites/a", "trial/serverfarms/p"
BASELINE = frozenset({"group", "annual-budget", "monthly-budget", "old-plan"})


@dataclass(frozen=True)
class Inventory:
    app: str | None = APP  # None means independently confirmed absent
    plan: str | None = PLAN
    settled: bool = True
    owned: frozenset = frozenset({APP, PLAN})
    protected: frozenset = BASELINE
    rights: bool = True
    locked: bool = False
    preserve_plan: bool = True
    attachments: tuple | None = ()
    fresh_after_app: bool = False
    unchanged: bool = True
    denial_confirmed: bool = True
    revoked: bool = True
    old_session_denied: bool = True


def access(minute, expiry, sources, *, enforced, least_privilege, upload_ok=None,
           revoked=False, old_session_denied=False):
    """Model a single requested source and a hard stop on failure or expiry."""
    if not (0 <= minute < expiry < 20 and enforced and least_privilege):
        return "withdraw"
    if sources == ("publisher",) and upload_ok is None and not revoked:
        return "SCM only"
    if sources == ("operator",) and upload_ok is True and revoked and old_session_denied:
        return "app only"
    return "withdraw"


def withdraw(before, reread):
    """Record simulated decisions only. A hold requires immediate escalation."""
    trace = ["end probes", "deny app and SCM", "revoke grants", "challenge old sessions"]

    def clear(view):
        return (view.settled and view.rights and not view.locked and view.unchanged
                and BASELINE <= view.protected and view.plan == PLAN
                and PLAN in view.owned and PLAN not in view.protected)

    contained = before.denial_confirmed and before.revoked and before.old_session_denied
    if not contained:
        trace.append("escalate containment")
    if not clear(before):
        return trace + ["hold"]
    if before.app is not None:
        if before.app != APP or APP not in before.owned or APP in before.protected:
            return trace + ["hold"]
        trace.append("stop worker")
        if not before.preserve_plan or not contained:
            return trace + ["hold"]
        trace.append("remove app?deleteEmptyServerFarm=false")
    elif not contained:
        return trace + ["hold"]
    trace.append("reread")
    after = reread()
    if (not clear(after) or not after.fresh_after_app or after.app is not None
            or not after.revoked or after.attachments != ()):
        return trace + ["hold"]
    return trace + ["separate plan removal", "verify inventory and baseline"]


class ContainmentTests(unittest.TestCase):
    before = Inventory(attachments=(APP,))
    after = Inventory(app=None, fresh_after_app=True)

    def test_exclusive_windows(self):
        publish = dict(minute=2, expiry=5, sources=("publisher",),
                       enforced=True, least_privilege=True)
        operate = dict(publish, minute=6, expiry=15, sources=("operator",),
                       upload_ok=True, revoked=True, old_session_denied=True)
        self.assertEqual(access(**publish), "SCM only")
        self.assertEqual(access(**operate), "app only")
        for request in (dict(publish, minute=5), dict(publish, enforced=False),
                        dict(publish, least_privilege=False), dict(operate, expiry=20),
                        dict(operate, sources=("publisher", "operator")),
                        dict(operate, upload_ok=False), dict(operate, revoked=False),
                        dict(operate, old_session_denied=False)):
            with self.subTest(request=request):
                self.assertEqual(access(**request), "withdraw")

    def test_partial_plan_only(self):
        trace = withdraw(Inventory(app=None), lambda: self.after)
        self.assertEqual(trace[4:], ["reread", "separate plan removal", "verify inventory and baseline"])

    def test_failed_upload_with_confirmed_containment(self):
        trace = withdraw(self.before, lambda: self.after)
        self.assertEqual(trace, [
            "end probes", "deny app and SCM", "revoke grants", "challenge old sessions",
            "stop worker", "remove app?deleteEmptyServerFarm=false", "reread",
            "separate plan removal", "verify inventory and baseline"])

    def test_expired_publisher_session_survives_or_policy_child_fails(self):
        for change in (dict(old_session_denied=False), dict(revoked=False),
                       dict(denial_confirmed=False)):
            with self.subTest(change=change):
                trace = withdraw(replace(self.before, **change), lambda: self.fail("unsafe progress"))
                self.assertEqual(trace[4:], ["escalate containment", "stop worker", "hold"])

    def test_timeout_lock_unknown_or_protected_id(self):
        for change in (dict(settled=False, app=None), dict(locked=True), dict(rights=False),
                       dict(app="unknown"), dict(plan="old-plan"), dict(plan=None),
                       dict(owned=frozenset()), dict(protected=BASELINE | {APP}),
                       dict(protected=BASELINE | {PLAN}), dict(preserve_plan=False)):
            with self.subTest(change=change):
                trace = withdraw(replace(self.before, **change), lambda: self.fail("unsafe progress"))
                self.assertEqual(trace[-1], "hold")
                self.assertFalse(any("remove" in step for step in trace))

    def test_late_attachment_or_incomplete_second_read(self):
        for change in (dict(attachments=("other-group/site",)), dict(attachments=None),
                       dict(fresh_after_app=False), dict(app=APP), dict(plan="unknown"),
                       dict(owned=frozenset()), dict(locked=True), dict(rights=False),
                       dict(settled=False), dict(unchanged=False), dict(protected=frozenset())):
            with self.subTest(change=change):
                trace = withdraw(self.before, lambda: replace(self.after, **change))
                self.assertEqual(trace[-2:], ["reread", "hold"])
                self.assertNotIn("separate plan removal", trace)
