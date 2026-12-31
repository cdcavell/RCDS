"""Synthetic checks only. Prepared by OpenAI Codex for #600."""

import io
import json
import unittest
from datetime import datetime, timezone
from decimal import Decimal
from unittest.mock import patch

import f1_monitor as monitor


class MonitorTests(unittest.TestCase):
    now = datetime(2027, 1, 2, 12, tzinfo=timezone.utc)
    sample = dict(oldest="2027-01-02T11:55:00Z", cpu5=1, cpuDay=10, outboundMB=1,
                  memoryMB=200, diskMB=150, errors=0, controlsOK=True)
    ledger = dict.fromkeys(monitor.COSTS, 0) | dict(
        review="2027-01-01T12:00:00Z", coverageKnown=True, emailOK=True,
        unexpectedMeter=False, forecast=0, trialDelta=0)

    def test_thresholds(self):
        self.assertFalse(monitor.operations(self.sample, self.now))
        for key, limit in monitor.HALF.items():
            with self.subTest(key=key):
                self.assertIn(key, monitor.operations(self.sample | {key: limit}, self.now))

    def test_stops(self):
        for change in (dict(errors=1), dict(controlsOK=False),
                       dict(oldest="2027-01-02T11:54:59Z"), dict(oldest="2027-01-02T12:00:01Z")):
            self.assertTrue(monitor.operations(self.sample | change, self.now))
        for change in (dict(emailOK=False), dict(unexpectedMeter=True), dict(coverageKnown=False),
                       dict(review="2027-01-01T11:59:59Z"), dict(forecast=9),
                       dict(posted=1, trialDelta=Decimal("0.01"))):
            self.assertTrue(monitor.billing(self.ledger | change, self.now)[0])

    def test_late_tax_and_disjoint_charges(self):
        ledger = self.ledger | dict(posted=Decimal("7.60"), tax=None)
        reasons, report = monitor.billing(ledger, self.now)
        self.assertFalse(reasons)
        self.assertIn("margin=unknown", report)
        reasons, report = monitor.billing(ledger | dict(tax=Decimal("0.50")), self.now)
        self.assertTrue(reasons)
        self.assertIn("margin=-0.10", report)
        ledger = self.ledger | dict.fromkeys(monitor.COSTS, 1)
        self.assertFalse(monitor.billing(ledger, self.now)[0])

    def test_allowance_and_failed_removal(self):
        cases = list(monitor.scenarios("2027-01", 0, 0, 0))
        self.assertEqual([row[-1] for row in cases], list(map(Decimal, [
            "0.013485", "0.053940", "0.404550", "0.445005", "0.445005"])))
        feb = list(monitor.scenarios("2027-02", 0, 0, 0))[-1]
        self.assertEqual(feb[-2:], (Decimal("7.598060"), Decimal("0.401940")))
        self.assertEqual(list(monitor.scenarios("2027-01", 1, 2, 0))[-1][-1], Decimal("0.358005"))
        self.assertEqual(list(monitor.scenarios("2027-01", 100, 2, 0))[-1][-3:], (2, 6, 0))

    def test_unverified_or_stale_coverage_never_reports_actual_margin(self):
        for change in (dict(coverageKnown=False), dict(review="2027-01-01T11:59:59Z")):
            reasons, report = monitor.billing(self.ledger | change | dict(forecast=9), self.now)
            self.assertIn("billing unavailable or overdue", reasons)
            self.assertIn("actual or projected overrun", reasons)
            self.assertIn("total=unknown margin=unknown", report)
            self.assertIn("forecastMargin=-1", report)

    def test_model_signals_risk_and_still_reports_every_case(self):
        row = dict(mode="model", month="2027-02", remainingGB=100, base=8, trial=0)
        for change, expected in (({}, 0), (dict(base=9), 1), (dict(trial=1), 1),
                                 (dict(base=0, remainingGB=1), 1), (dict(remainingGB=101), 2)):
            with self.subTest(change=change), patch("sys.stdin", io.StringIO(json.dumps(row | change))), \
                    patch("sys.stdout", io.StringIO()) as output:
                self.assertEqual(monitor.main(), expected)
                if expected != 2:
                    self.assertIn("failed-removal", output.getvalue())
                    self.assertEqual("ESCALATE" in output.getvalue(), expected == 1)

    def test_operator_exit_codes(self):
        row = self.ledger | self.sample | dict(mode="trial")
        with patch("f1_monitor.datetime", wraps=datetime) as clock:
            clock.now.return_value = self.now
            for change, expected in (({}, 0), (dict(cpu5=90), 1), (dict(posted=None), 2),
                                     (dict(mode="daily", cpu5=90), 0), (dict(tax=None), 0),
                                     (dict(emailOK=False), 1), (dict(oldest="missing"), 2)):
                with patch("sys.stdin", io.StringIO(json.dumps(row | change))), patch("sys.stdout", io.StringIO()):
                    self.assertEqual(monitor.main(), expected)

    def test_invalid_inputs_stop(self):
        for value in ("{}", '{"mode":"daily","mode":"trial"}', "null", "NaN",
                      json.dumps(self.ledger | dict(mode="daily", posted=-1))):
            with patch("sys.stdin", io.StringIO(value)), patch("sys.stdout", io.StringIO()):
                self.assertEqual(monitor.main(), 2)


if __name__ == "__main__":
    unittest.main()
