"""Local operator checks for #600. No network or resource changes. Prepared by OpenAI Codex."""

import calendar
import json
import sys
from datetime import datetime, timedelta, timezone
from decimal import Decimal

TARGET = Decimal(8)
HALF = dict(cpu5=90, cpuDay=1800, outboundMB=Decimal("82.5"), memoryMB=512, diskMB=500)
COSTS = "posted pending support fees tax recovery keys telemetry".split()


def amount(value):
    if type(value) not in (int, Decimal):
        raise ValueError
    if not 0 <= value <= 10**12 or Decimal(value).as_tuple().exponent < -12:
        raise ValueError
    return Decimal(value)


def recent(stamp, now, minutes):
    then = datetime.strptime(stamp, "%Y-%m-%dT%H:%M:%SZ").replace(tzinfo=timezone.utc)
    return timedelta(0) <= now - then <= timedelta(minutes=minutes)


def operations(row, now):
    reasons = []
    for key, limit in HALF.items():
        if amount(row[key]) >= limit:
            reasons.append(key)
    if amount(row["errors"]) or row["controlsOK"] is not True:
        reasons.append("errors or lost control")
    if not recent(row["oldest"], now, 5):
        reasons.append("stale operations")
    return reasons


def billing(row, now):
    reasons = []
    if not recent(row["review"], now, 1440) or row["coverageKnown"] is not True:
        reasons.append("billing unavailable or overdue")
    if row["emailOK"] is not True:
        reasons.append("email unverified")
    if row["unexpectedMeter"] is not False:
        reasons.append("unexpected meter")
    delta = amount(row["trialDelta"])
    if delta:
        reasons.append("trial charge")
    known = sum(amount(row[k]) for k in COSTS if row[k] is not None)
    complete = all(row[k] is not None for k in COSTS)
    if known > TARGET or amount(row["forecast"]) > TARGET:
        reasons.append("actual or projected overrun")
    if row["posted"] is None or (delta > known and complete):
        raise ValueError
    totals = f"total={known} margin={TARGET-known}" if complete else f"known={known} total=unknown margin=unknown"
    return reasons, f"{totals} trialDelta={delta}"


def scenarios(month, remaining, base, trial):
    """Independent alternatives, including one full quota month of failed removal."""
    period = datetime.strptime(month, "%Y-%m")
    days = calendar.monthrange(period.year, period.month)[1]
    for name, cpu, mb in (("normal", 30, 5), ("cold", 300, 20), ("high", 3300, 150),
                          ("quota", 3600, 165), ("failed-removal", 3600, 165)):
        gb = Decimal(mb * days) / 1000
        transfer = max(Decimal(0), gb - remaining) * Decimal("0.087")
        total = base + transfer
        yield name, cpu * days, gb, total, TARGET - total, trial + transfer


def unique(pairs):
    obj = dict(pairs)
    if len(obj) != len(pairs):
        raise ValueError
    return obj


def main():
    try:
        row = json.load(sys.stdin, parse_float=Decimal, object_pairs_hook=unique)
        now = datetime.now(timezone.utc).replace(microsecond=0)
        print(now.isoformat())
        if row["mode"] == "model":
            base, trial = amount(row["base"]), amount(row["trial"])
            if trial > base:
                raise ValueError
            print("case cpuSeconds GB totalUSD marginUSD trialDeltaUSD")
            for result in scenarios(row["month"], amount(row["remainingGB"]), base, trial):
                print(*result, "ESCALATE" if result[-2] < 0 or result[-1] else "")
            return 0
        if row["mode"] not in ("trial", "daily"):
            raise ValueError
        reasons, report = billing(row, now)
        if row["mode"] == "trial":
            reasons.extend(operations(row, now))
        print(report)
        if reasons:
            print("STOP and escalate", ", ".join(reasons))
            return 1
        print("Continue observation. No launch or settlement decision.")
        return 0
    except (KeyError, TypeError, ValueError, ArithmeticError, OSError):
        print("STOP and escalate missing or invalid evidence")
        return 2


if __name__ == "__main__":
    sys.exit(main())
