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
    # Synthetic, independently reviewed evidence for this read only.
    recovery_independent: bool | None = None
    observer_ready: bool | None = None
    delete_policy_satisfied: frozenset = frozenset()

    def can_remove(self, resource):
        return (self.recovery_independent is True and self.observer_ready is True
                and resource in self.delete_policy_satisfied)


def access(minute, expiry, sources, *, initial_states, enforced, least_privilege, upload_ok=None,
           revoked=False, old_session_denied=False):
    """Model a single requested source and a hard stop on failure or expiry."""
    # A later compliant read cannot cure an earlier unsafe or missing child setting.
    if not initial_states or not all(
        state.get("publicNetworkAccess") == "Disabled" and state.get("httpsOnly") is True
        and state.get("ftpsState") == "Disabled"
        and state.get("ipSecurityRestrictionsDefaultAction") == "Deny"
        and state.get("scmIpSecurityRestrictionsDefaultAction") == "Deny"
        and state.get("scmIpSecurityRestrictionsUseMain") is False
        and state.get("ipSecurityRestrictions") == []
        and state.get("scmIpSecurityRestrictions") == []
        and state.get("ftpAllow") is False and state.get("scmAllow") is False
        for state in initial_states
    ):
        return "withdraw"
    if not (0 <= minute < expiry < 20 and enforced is True and least_privilege is True):
        return "withdraw"
    if sources == ("publisher",) and upload_ok is None and revoked is False:
        return "SCM only"
    if (sources == ("operator",) and upload_ok is True
            and revoked is True and old_session_denied is True):
        return "app only"
    return "withdraw"


def withdraw(before, reread):
    """Record simulated decisions only. A hold requires immediate escalation."""
    trace = ["end probes", "deny app and SCM", "revoke grants", "challenge old sessions"]

    def clear(view):
        return (view.settled is True and view.rights is True and view.locked is False
                and view.unchanged is True
                and BASELINE <= view.protected and view.plan == PLAN
                and PLAN in view.owned and PLAN not in view.protected)

    contained = (before.denial_confirmed is True and before.revoked is True
                 and before.old_session_denied is True)
    if not contained:
        trace.append("escalate containment")
    if not clear(before):
        return trace + ["hold"]
    if before.app is not None:
        if before.app != APP or APP not in before.owned or APP in before.protected:
            return trace + ["hold"]
        trace.append("stop worker")
        if before.preserve_plan is not True or not contained or not before.can_remove(APP):
            return trace + ["hold"]
        trace.append("remove app?deleteEmptyServerFarm=false")
    elif not contained:
        return trace + ["hold"]
    trace.append("reread")
    after = reread()
    if (not clear(after) or after.fresh_after_app is not True or after.app is not None
            or after.revoked is not True or after.attachments != () or not after.can_remove(PLAN)):
        return trace + ["hold"]
    return trace + ["separate plan removal", "verify inventory and baseline"]


class ContainmentTests(unittest.TestCase):
    closed = dict(publicNetworkAccess="Disabled", httpsOnly=True, ftpsState="Disabled",
                  ipSecurityRestrictionsDefaultAction="Deny", scmIpSecurityRestrictionsDefaultAction="Deny",
                  scmIpSecurityRestrictionsUseMain=False, ipSecurityRestrictions=[],
                  scmIpSecurityRestrictions=[], ftpAllow=False, scmAllow=False)
    before = Inventory(attachments=(APP,), recovery_independent=True, observer_ready=True,
                       delete_policy_satisfied=frozenset({APP}))
    after = Inventory(app=None, fresh_after_app=True, recovery_independent=True,
                      observer_ready=True, delete_policy_satisfied=frozenset({PLAN}))

    def test_unsafe_intermediate_state_blocks_delivery_even_after_repair(self):
        for key in self.closed:
            incomplete = self.closed.copy()
            incomplete.pop(key)
            with self.subTest(key=key):
                self.assertEqual(access(1, 5, ("publisher",), enforced=True, least_privilege=True,
                                        initial_states=[incomplete, self.closed]), "withdraw")
        for states in ([], [dict(self.closed, scmAllow=True), self.closed],
                       [self.closed, dict(self.closed, publicNetworkAccess="Enabled")]):
            self.assertEqual(access(1, 5, ("publisher",), enforced=True, least_privilege=True,
                                    initial_states=states), "withdraw")

    def test_exclusive_windows(self):
        publish = dict(minute=2, expiry=5, sources=("publisher",),
                       initial_states=[self.closed], enforced=True, least_privilege=True)
        operate = dict(publish, minute=6, expiry=15, sources=("operator",),
                       upload_ok=True, revoked=True, old_session_denied=True)
        self.assertEqual(access(**publish), "SCM only")
        self.assertEqual(access(**operate), "app only")
        for request in (dict(publish, minute=5), dict(publish, enforced=False),
                        dict(publish, revoked=None), dict(publish, enforced="false"),
                        dict(operate, old_session_denied="false"),
                        dict(publish, least_privilege=False), dict(operate, expiry=20),
                        dict(operate, sources=("publisher", "operator")),
                        dict(operate, upload_ok=False), dict(operate, revoked=False),
                        dict(operate, old_session_denied=False)):
            with self.subTest(request=request):
                self.assertEqual(access(**request), "withdraw")

    def test_partial_plan_only(self):
        trace = withdraw(Inventory(app=None), lambda: self.after)
        self.assertEqual(trace[4:], ["reread", "separate plan removal", "verify inventory and baseline"])

    def test_app_delete_needs_independent_recovery_and_policy_evidence(self):
        for change in (dict(recovery_independent=None), dict(recovery_independent=False),
                       dict(observer_ready=False), dict(delete_policy_satisfied=frozenset()),
                       dict(delete_policy_satisfied=frozenset({PLAN}))):
            with self.subTest(change=change):
                trace = withdraw(replace(self.before, **change), lambda: self.fail("unsafe progress"))
                self.assertEqual(trace[4:], ["stop worker", "hold"])

    def test_plan_needs_fresh_policy_evidence_even_after_successful_app_removal(self):
        for change in (dict(recovery_independent=False), dict(observer_ready=None),
                       dict(locked=None), dict(delete_policy_satisfied=frozenset()),
                       dict(delete_policy_satisfied=frozenset({APP}))):
            for initial in (self.before, Inventory(app=None)):
                with self.subTest(change=change, app=initial.app):
                    trace = withdraw(initial, lambda: replace(self.after, **change))
                    self.assertEqual(trace[-2:], ["reread", "hold"])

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
