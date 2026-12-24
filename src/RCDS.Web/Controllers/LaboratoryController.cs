using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RCDS.Core.Rcds002;
using RCDS.Core.Rcds003;
using RCDS.Core.Rcds004;
using RCDS.Core.Rcds007;
using RCDS.Core.Rcds013;
using RCDS.Web.Laboratory;
using RCDS.Web.Models;

namespace RCDS.Web.Controllers;

/// <summary>
/// RCDS interactive laboratory: a landing page, the RCDS-001 guarded feedback explorer (issue #121), the RCDS-002 Freyd
/// interval explorer (issue #140), the RCDS-004 finite causal-set explorer (issue #186), the RCDS-005 finite unfolding explorer (Stage 1, issue #93), the RCDS-006 joint
/// observation explorer (Stage 3, issue #94), the RCDS-003 fixed-point explorer (Stage 4, issue #105) the RCDS-007 relational-clock specimen
/// and the planning-only RCDS-013 explorer (issue #300).
/// </summary>
/// <remarks>
/// Every action is a stateless, side-effect-free GET. Inputs are read from the query string, bounded and validated
/// before any calculation, and the laboratory does not persist calculations, so the pages are anonymous; the rest of the application keeps its
/// authorization fallback policy. All calculations run in C# through <see cref="Rcds001Laboratory"/>, <see cref="Rcds002Laboratory"/>, <see cref="Rcds004Laboratory"/>,
/// <see cref="Rcds005Laboratory"/>, <see cref="Rcds006Laboratory"/>, <see cref="Rcds003Laboratory"/>, <see cref="Rcds013Laboratory"/> and <see cref="Rcds007RelationalClock"/>, which call RCDS.Core. The views only present
/// results.
/// </remarks>
[AllowAnonymous]
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
[Route("Laboratory")]
public sealed class LaboratoryController : Controller
{
    /// <summary>Displays the laboratory landing page.</summary>
    /// <returns>The landing view.</returns>
    [HttpGet("")]
    public IActionResult Index() => View();

    /// <summary>Displays and evaluates the bounded RCDS-007 two-spin relational-clock specimen.</summary>
    [HttpGet("Rcds007")]
    public IActionResult Rcds007()
    {
        var form = new LaboratoryForm(Request.Query, ["reading", "zero", "compare", "clock"]);
        if (!form.Submitted)
        {
            return View(new LaboratoryPageViewModel<Rcds007ClockResult> { Form = form });
        }

        bool valid = form.TryInteger("reading", "Clock reading index", Rcds007Limits.MaxQuarterTurnIndex, out long reading);
        valid &= form.TryInteger("zero", "Zero-state shift index", Rcds007Limits.MaxQuarterTurnIndex, out long zero);
        valid &= form.TryInteger("compare", "Comparison reading index", Rcds007Limits.MaxQuarterTurnIndex, out long compare);
        valid &= form.TryChoice("clock", "Clock particle", ["1", "2"], out string clock);
        if (!valid)
        {
            return View(new LaboratoryPageViewModel<Rcds007ClockResult> { Form = form });
        }

        Rcds007ClockResult result = Rcds007RelationalClock.Evaluate((int)reading, (int)zero, (int)compare, int.Parse(clock, System.Globalization.CultureInfo.InvariantCulture));
        return View(new LaboratoryPageViewModel<Rcds007ClockResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds007Reproducibility.For(RequestFor(form), result),
        });
    }

    /// <summary>Displays the RCDS-005 explorer overview.</summary>
    /// <returns>The overview view.</returns>
    [HttpGet("Rcds005")]
    public IActionResult Rcds005() => View();

    /// <summary>Unfold / recompose demonstration (D4, D8; P1 to P3).</summary>
    /// <returns>The demonstration view.</returns>
    [HttpGet("Rcds005/Unfold")]
    public IActionResult Unfold()
    {
        var form = new LaboratoryForm(Request.Query, ["x"]);
        if (!form.Submitted || !form.TryVector("x", "x", out long[] x))
        {
            return View(new LaboratoryPageViewModel<UnfoldResult> { Form = form });
        }

        UnfoldResult result = Rcds005Laboratory.Unfold(x);
        return View(new LaboratoryPageViewModel<UnfoldResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds005Reproducibility.For(RequestFor(form), result),
        });
    }

    /// <summary>Squared norm decomposition demonstration (D3, D8; P2).</summary>
    /// <returns>The demonstration view.</returns>
    [HttpGet("Rcds005/Norm")]
    public IActionResult Norm()
    {
        var form = new LaboratoryForm(Request.Query, ["x"]);
        if (!form.Submitted || !form.TryVector("x", "x", out long[] x))
        {
            return View(new LaboratoryPageViewModel<NormResult> { Form = form });
        }

        NormResult result = Rcds005Laboratory.Norm(x);
        return View(new LaboratoryPageViewModel<NormResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds005Reproducibility.For(RequestFor(form), result),
        });
    }

    /// <summary>Finite linearity demonstration (D8).</summary>
    /// <returns>The demonstration view.</returns>
    [HttpGet("Rcds005/Linearity")]
    public IActionResult Linearity()
    {
        var form = new LaboratoryForm(Request.Query, ["a", "x", "b", "y"]);
        if (!form.Submitted)
        {
            return View(new LaboratoryPageViewModel<LinearityResult> { Form = form });
        }

        bool valid = form.TryScalar("a", "a", out long a);
        valid &= form.TryVector("x", "x", out long[] x);
        valid &= form.TryScalar("b", "b", out long b);
        valid &= form.TryVector("y", "y", out long[] y);
        if (!valid || !form.RequireSameLength("y", x, y, "x", "y"))
        {
            return View(new LaboratoryPageViewModel<LinearityResult> { Form = form });
        }

        LinearityResult result = Rcds005Laboratory.Linearity(a, x, b, y);
        return View(new LaboratoryPageViewModel<LinearityResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds005Reproducibility.For(RequestFor(form), result),
        });
    }

    /// <summary>Order demonstration (D5, D8; P5).</summary>
    /// <returns>The demonstration view.</returns>
    [HttpGet("Rcds005/Order")]
    public IActionResult Order()
    {
        var form = new LaboratoryForm(Request.Query, ["x", "y"]);
        if (!form.Submitted)
        {
            return View(new LaboratoryPageViewModel<OrderResult> { Form = form });
        }

        bool valid = form.TryVector("x", "x", out long[] x);
        valid &= form.TryVector("y", "y", out long[] y);
        if (!valid || !form.RequireSameLength("y", x, y, "x", "y"))
        {
            return View(new LaboratoryPageViewModel<OrderResult> { Form = form });
        }

        OrderResult result = Rcds005Laboratory.Order(x, y);
        return View(new LaboratoryPageViewModel<OrderResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds005Reproducibility.For(RequestFor(form), result),
        });
    }

    /// <summary>Partial observation demonstration (D7, D8; P6).</summary>
    /// <returns>The demonstration view.</returns>
    [HttpGet("Rcds005/Observation")]
    public IActionResult Observation()
    {
        var form = new LaboratoryForm(Request.Query, ["x", "y", "n"]);
        if (!form.Submitted)
        {
            return View(new LaboratoryPageViewModel<ObservationResult> { Form = form });
        }

        bool valid = form.TryVector("x", "x", out long[] x);
        valid &= form.TryVector("y", "y", out long[] y);
        valid = valid && form.RequireSameLength("y", x, y, "x", "y");

        // n is bounded by the common length, so it is checked only once both vectors are accepted and matched;
        // otherwise its submitted value is kept for redisplay.
        if (!valid)
        {
            form.Retain("n", "n");
        }

        if (!valid || !form.TryPrefixLength("n", "n", x.Length, out int prefixLength))
        {
            return View(new LaboratoryPageViewModel<ObservationResult> { Form = form });
        }

        ObservationResult result = Rcds005Laboratory.Observation(x, y, prefixLength);
        return View(new LaboratoryPageViewModel<ObservationResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds005Reproducibility.For(RequestFor(form), result),
        });
    }

    /// <summary>Displays the RCDS-006 explorer overview.</summary>
    /// <returns>The overview view.</returns>
    [HttpGet("Rcds006")]
    public IActionResult Rcds006() => View();

    /// <summary>Two-dimensional pair explorer: T₁(x, y) = a x + b y and T₂(x, y) = c x + d y (D1 to D5; P1 to P3).</summary>
    /// <returns>The explorer view.</returns>
    [HttpGet("Rcds006/Pair")]
    public IActionResult Pair()
    {
        var form = new LaboratoryForm(Request.Query, ["x", "y", "a", "b", "c", "d"]);
        if (!form.Submitted)
        {
            return View(new LaboratoryPageViewModel<Rcds006PairResult> { Form = form });
        }

        bool valid = form.TryInteger("x", "x", Rcds006Limits.MaxStateMagnitude, out long x);
        valid &= form.TryInteger("y", "y", Rcds006Limits.MaxStateMagnitude, out long y);
        valid &= form.TryInteger("a", "a", Rcds006Limits.MaxCoefficientMagnitude, out long a);
        valid &= form.TryInteger("b", "b", Rcds006Limits.MaxCoefficientMagnitude, out long b);
        valid &= form.TryInteger("c", "c", Rcds006Limits.MaxCoefficientMagnitude, out long c);
        valid &= form.TryInteger("d", "d", Rcds006Limits.MaxCoefficientMagnitude, out long d);
        if (!valid)
        {
            return View(new LaboratoryPageViewModel<Rcds006PairResult> { Form = form });
        }

        Rcds006PairResult result = Rcds006Laboratory.Pair(a, b, c, d, x, y);
        return View(new LaboratoryPageViewModel<Rcds006PairResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds006Reproducibility.For(RequestFor(form), result),
        });
    }

    /// <summary>Finite family explorer for integer matrices on R^n (D1 to D5; P1 to P3).</summary>
    /// <returns>The explorer view.</returns>
    [HttpGet("Rcds006/Family")]
    public IActionResult Family()
    {
        var form = new LaboratoryForm(Request.Query, ["n", "family", "v", "w"]);
        if (!form.Submitted)
        {
            return View(new LaboratoryPageViewModel<Rcds006FamilyResult> { Form = form });
        }

        // The family and the states are bounded by n, so they are parsed only once n is accepted; otherwise their
        // submitted values are kept for redisplay.
        if (!form.TryDimension("n", "n", out int n))
        {
            form.Retain("family", "Family", Rcds006Limits.MaxFamilyCharacters);
            form.Retain("v", "v");
            form.Retain("w", "w");
            return View(new LaboratoryPageViewModel<Rcds006FamilyResult> { Form = form });
        }

        bool valid = form.TryFamily("family", "Family", n, out IReadOnlyList<IReadOnlyList<int[]>> observations);
        valid &= form.TryState("v", "v", n, out long[] v);
        valid &= form.TryOptionalState("w", "w", n, out long[]? w);
        if (!valid)
        {
            return View(new LaboratoryPageViewModel<Rcds006FamilyResult> { Form = form });
        }

        Rcds006FamilyResult result = Rcds006Laboratory.Family(n, observations, v, w);
        return View(new LaboratoryPageViewModel<Rcds006FamilyResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds006Reproducibility.For(RequestFor(form), result),
        });
    }

    /// <summary>Displays the RCDS-001 explorer overview.</summary>
    /// <returns>The overview view.</returns>
    [HttpGet("Rcds001")]
    public IActionResult Rcds001() => View();

    /// <summary>Guarded feedback explorer: stage formula, Equation (1), traced map and solution census (Q3–Q6, failure checks).</summary>
    /// <returns>The explorer view.</returns>
    [HttpGet("Rcds001/Feedback")]
    public IActionResult Feedback()
    {
        var form = new LaboratoryForm(Request.Query, ["x", "r", "h", "out", "y", "alphabet", "depth"]);
        if (!form.Submitted)
        {
            return View(new LaboratoryPageViewModel<Rcds001FeedbackResult> { Form = form });
        }

        bool valid = form.TryPrefix("x", "Input x", out long[] input);
        valid &= form.TryInteger("r", "Initial letter r", Rcds001Limits.MaxLetterMagnitude, out long initialLetter);
        valid &= form.TryChoice("h", "Feedback h", Rcds001Laboratory.OperationKeys, out string feedback);
        valid &= form.TryChoice("out", "Output f_out", Rcds001Laboratory.OperationKeys, out string output);
        bool alphabetValid = form.TryAlphabetSize("alphabet", "Census alphabet size a", out int alphabetSize);
        valid &= alphabetValid;

        // The candidate's length depends on x and the depth bound on a, so each is parsed only once its dependency is
        // accepted; otherwise the submitted value is kept for redisplay.
        int depth = 0;
        if (alphabetValid)
        {
            valid &= form.TryDepth("depth", "Census depth N", alphabetSize, out depth);
        }
        else
        {
            form.Retain("depth", "Census depth N");
        }

        if (!valid)
        {
            form.Retain("y", "Candidate y");
            return View(new LaboratoryPageViewModel<Rcds001FeedbackResult> { Form = form });
        }

        if (!form.TryOptionalPrefix("y", "Candidate y", input.Length, out long[]? candidate))
        {
            return View(new LaboratoryPageViewModel<Rcds001FeedbackResult> { Form = form });
        }

        Rcds001FeedbackResult result = Rcds001Laboratory.Feedback(
            input,
            initialLetter,
            Rcds001Laboratory.Operation(feedback),
            Rcds001Laboratory.Operation(output),
            candidate,
            alphabetSize,
            depth);
        return View(new LaboratoryPageViewModel<Rcds001FeedbackResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds001Reproducibility.For(RequestFor(form), result),
        });
    }

    /// <summary>Chain explorer: chain maps, prefix-causal functions and sections on the truncated chain (Q2).</summary>
    /// <returns>The explorer view.</returns>
    [HttpGet("Rcds001/Chains")]
    public IActionResult Chains()
    {
        var form = new LaboratoryForm(Request.Query, ["alphabet", "depth", "letter", "f"]);
        if (!form.Submitted)
        {
            return View(new LaboratoryPageViewModel<Rcds001ChainsResult> { Form = form });
        }

        if (!form.TryAlphabetSize("alphabet", "Alphabet size a", out int alphabetSize))
        {
            form.Retain("depth", "Depth N");
            form.Retain("letter", "Padding letter");
            form.Retain("f", "Candidate f");
            return View(new LaboratoryPageViewModel<Rcds001ChainsResult> { Form = form });
        }

        bool valid = form.TryLetter("letter", "Padding letter", alphabetSize, out int letter);
        if (!form.TryDepth("depth", "Depth N", alphabetSize, out int depth))
        {
            form.Retain("f", "Candidate f");
            return View(new LaboratoryPageViewModel<Rcds001ChainsResult> { Form = form });
        }

        valid &= form.TryOptionalWordFunction("f", "Candidate f", alphabetSize, depth, out int[]? function);
        if (!valid)
        {
            return View(new LaboratoryPageViewModel<Rcds001ChainsResult> { Form = form });
        }

        Rcds001ChainsResult result = Rcds001Laboratory.Chains(alphabetSize, depth, letter, function);
        return View(new LaboratoryPageViewModel<Rcds001ChainsResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds001Reproducibility.For(RequestFor(form), result),
        });
    }

    /// <summary>Displays the RCDS-003 explorer overview.</summary>
    /// <returns>The overview view.</returns>
    [HttpGet("Rcds003")]
    public IActionResult Rcds003() => View();

    /// <summary>Functor explorer: <c>P(f) = f × f</c>, identities and composition on finite sets (P1).</summary>
    /// <returns>The explorer view.</returns>
    [HttpGet("Rcds003/Functor")]
    public IActionResult Functor()
    {
        var form = new LaboratoryForm(Request.Query, ["x", "y", "z", "f", "g"]);
        if (!form.Submitted)
        {
            return View(new LaboratoryPageViewModel<Rcds003FunctorResult> { Form = form });
        }

        bool valid = form.TryCarrierSize("x", "|X|", out int x);
        valid &= form.TryCarrierSize("y", "|Y|", out int y);
        valid &= form.TryCarrierSize("z", "|Z|", out int z);

        // f and g are typed by the sizes, so they are parsed only once all three sizes are accepted; otherwise their
        // submitted values are kept for redisplay.
        if (!valid)
        {
            form.Retain("f", "f");
            form.Retain("g", "g");
            return View(new LaboratoryPageViewModel<Rcds003FunctorResult> { Form = form });
        }

        valid &= form.TryFunction("f", "f", x, y, out FiniteFunction? f);
        valid &= form.TryFunction("g", "g", y, z, out FiniteFunction? g);
        if (!valid)
        {
            return View(new LaboratoryPageViewModel<Rcds003FunctorResult> { Form = form });
        }

        Rcds003FunctorResult result = Rcds003Laboratory.Functor(f!, g!);
        return View(new LaboratoryPageViewModel<Rcds003FunctorResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds003Reproducibility.For(RequestFor(form), result),
        });
    }

    /// <summary>Algebra and coalgebra morphism explorer (P2, P3, P6; validation cases 3 and 4).</summary>
    /// <returns>The explorer view.</returns>
    [HttpGet("Rcds003/Morphisms")]
    public IActionResult Morphisms()
    {
        var form = new LaboratoryForm(Request.Query, ["kind", "s", "sa", "t", "ta", "h"]);
        if (!form.Submitted)
        {
            return View(new LaboratoryPageViewModel<Rcds003MorphismResult> { Form = form });
        }

        bool valid = form.TryChoice("kind", "Kind", Rcds003Laboratory.Kinds, out string kind);
        valid &= form.TryCarrierSize("s", "Source carrier size", out int s);
        valid &= form.TryCarrierSize("t", "Target carrier size", out int t);

        // The structure maps and the candidate are typed by the kind and the sizes, so they are parsed only once those
        // are accepted; otherwise their submitted values are kept for redisplay.
        if (!valid)
        {
            form.Retain("sa", "Source structure map");
            form.Retain("ta", "Target structure map");
            form.Retain("h", "Candidate h");
            return View(new LaboratoryPageViewModel<Rcds003MorphismResult> { Form = form });
        }

        bool isAlgebra = kind == "algebra";
        FiniteFunction? source;
        FiniteFunction? target;
        if (isAlgebra)
        {
            valid &= form.TryFunction("sa", "Source structure map", s * s, s, out source);
            valid &= form.TryFunction("ta", "Target structure map", t * t, t, out target);
        }
        else
        {
            valid &= form.TryPairFunction("sa", "Source structure map", s, s, out source);
            valid &= form.TryPairFunction("ta", "Target structure map", t, t, out target);
        }

        valid &= form.TryOptionalFunction("h", "Candidate h", s, t, out FiniteFunction? candidate);
        if (!valid)
        {
            return View(new LaboratoryPageViewModel<Rcds003MorphismResult> { Form = form });
        }

        Rcds003MorphismResult result = isAlgebra
            ? Rcds003Laboratory.AlgebraMorphisms(source!, target!, candidate)
            : Rcds003Laboratory.CoalgebraMorphisms(source!, target!, candidate);
        return View(new LaboratoryPageViewModel<Rcds003MorphismResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds003Reproducibility.For(RequestFor(form), result),
        });
    }

    /// <summary>Finite fixed-point explorer: bijections <c>X → P(X)</c> on a finite set (P4; validation case 1).</summary>
    /// <returns>The explorer view.</returns>
    [HttpGet("Rcds003/FixedPoints")]
    public IActionResult FixedPoints()
    {
        var form = new LaboratoryForm(Request.Query, ["size", "delta"]);
        if (!form.Submitted)
        {
            return View(new LaboratoryPageViewModel<Rcds003FixedPointResult> { Form = form });
        }

        if (!form.TryCarrierSize("size", "|X|", out int size))
        {
            form.Retain("delta", "Candidate δ");
            return View(new LaboratoryPageViewModel<Rcds003FixedPointResult> { Form = form });
        }

        if (!form.TryOptionalPairFunction("delta", "Candidate δ", size, size, out FiniteFunction? candidate))
        {
            return View(new LaboratoryPageViewModel<Rcds003FixedPointResult> { Form = form });
        }

        Rcds003FixedPointResult result = Rcds003Laboratory.FixedPoints(size, candidate);
        return View(new LaboratoryPageViewModel<Rcds003FixedPointResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds003Reproducibility.For(RequestFor(form), result),
        });
    }

    /// <summary>Cantor pairing explorer on the natural numbers (P5 and the recorded failed approach).</summary>
    /// <returns>The explorer view.</returns>
    [HttpGet("Rcds003/Pairing")]
    public IActionResult Pairing()
    {
        var form = new LaboratoryForm(Request.Query, ["number", "m", "n", "k"]);
        if (!form.Submitted)
        {
            return View(new LaboratoryPageViewModel<Rcds003PairingResult> { Form = form });
        }

        bool valid = form.TryNatural("number", "N", Rcds003Limits.MaxPairingNumber, out long number);
        valid &= form.TryNatural("m", "m", Rcds003Limits.MaxPairingComponent, out long m);
        valid &= form.TryNatural("n", "n", Rcds003Limits.MaxPairingComponent, out long n);
        valid &= form.TryNatural("k", "K", Rcds003Limits.MaxTableBound, out long k);
        if (!valid)
        {
            return View(new LaboratoryPageViewModel<Rcds003PairingResult> { Form = form });
        }

        Rcds003PairingResult result = Rcds003Laboratory.Pairing(number, m, n, (int)k);
        return View(new LaboratoryPageViewModel<Rcds003PairingResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds003Reproducibility.For(RequestFor(form), result),
        });
    }

    /// <summary>Displays the RCDS-002 explorer overview.</summary>
    /// <returns>The overview view.</returns>
    [HttpGet("Rcds002")]
    public IActionResult Rcds002() => View();

    /// <summary>Interval gluing explorer: the pushout <c>G(X)</c>, the coend <c>M ⊗ X</c> and <c>η_X</c> (Lemma P, G2).</summary>
    /// <returns>The explorer view.</returns>
    [HttpGet("Rcds002/Gluing")]
    public IActionResult Gluing()
    {
        var form = new LaboratoryForm(Request.Query, ["x0", "x1", "u", "v"]);
        if (!form.Submitted || !TryReadDiagram(form, out IntervalDiagram? diagram))
        {
            return View(new LaboratoryPageViewModel<Rcds002GluingResult> { Form = form });
        }

        Rcds002GluingResult result = Rcds002Laboratory.Gluing(diagram!);
        return View(new LaboratoryPageViewModel<Rcds002GluingResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds002Reproducibility.For(RequestFor(form), result),
        });
    }

    /// <summary>Sector complex explorer: typed truncations, exact enclosures and connecting-map squares (G6).</summary>
    /// <returns>The explorer view.</returns>
    [HttpGet("Rcds002/Sectors")]
    public IActionResult Sectors()
    {
        var form = new LaboratoryForm(Request.Query, ["complex", "depth", "target", "arrows"]);
        if (!form.Submitted)
        {
            return View(new LaboratoryPageViewModel<Rcds002SectorsResult> { Form = form });
        }

        bool valid = form.TryParse("complex", "Complex", Rcds002InputParser.TryParseSectors, out Rcds002Sequence<Sector>? source);
        valid &= form.TryParse("depth", "Depth n", Rcds002InputParser.TryParseDepth, out int depth);
        valid &= form.TryParseOptional("target", "Target complex", Rcds002InputParser.TryParseSectors, out Rcds002Sequence<Sector>? target, out bool hasTarget);
        valid &= form.TryParseOptional("arrows", "Arrows f", Rcds002InputParser.TryParseArrows, out Rcds002Sequence<IntervalArrow>? arrows, out bool hasArrows);
        if (valid && hasTarget != hasArrows)
        {
            valid = false;
            form.AddError(
                hasTarget ? "arrows" : "target",
                "A candidate map needs both a target complex and its arrows f. Enter both, or leave both blank.");
        }

        if (!valid)
        {
            return View(new LaboratoryPageViewModel<Rcds002SectorsResult> { Form = form });
        }

        Rcds002SectorsResult result = Rcds002Laboratory.Sectors(depth, source!, target, arrows);
        return View(new LaboratoryPageViewModel<Rcds002SectorsResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds002Reproducibility.For(RequestFor(form), result),
        });
    }

    /// <summary>Digit explorer: binary digits of rational points of <c>(I, ι)</c> under both overlap choices (G4, G5(ii)).</summary>
    /// <returns>The explorer view.</returns>
    [HttpGet("Rcds002/Digits")]
    public IActionResult Digits()
    {
        var form = new LaboratoryForm(Request.Query, ["t"]);
        if (!form.Submitted || !form.TryParse("t", "t", Rcds002InputParser.TryParseUnitRational, out Fraction t))
        {
            return View(new LaboratoryPageViewModel<Rcds002DigitsResult> { Form = form });
        }

        Rcds002DigitsResult result = Rcds002Laboratory.Digits(t);
        return View(new LaboratoryPageViewModel<Rcds002DigitsResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds002Reproducibility.For(RequestFor(form), result),
        });
    }

    /// <summary>Finite coalgebra explorer: structure maps, digit maps, invertibility and the excluded collapse case (G4, G5).</summary>
    /// <returns>The explorer view.</returns>
    [HttpGet("Rcds002/Coalgebras")]
    public IActionResult Coalgebras()
    {
        var form = new LaboratoryForm(Request.Query, ["x0", "x1", "u", "v", "xi0", "xi1"]);
        if (!form.Submitted)
        {
            return View(new LaboratoryPageViewModel<Rcds002CoalgebraResult> { Form = form });
        }

        if (!TryReadDiagram(form, out IntervalDiagram? carrier))
        {
            form.Retain("xi0", "ξ0");
            form.Retain("xi1", "ξ1");
            return View(new LaboratoryPageViewModel<Rcds002CoalgebraResult> { Form = form });
        }

        Rcds002CoalgebraResult result;
        if (!carrier!.IsInC)
        {
            // This explorer does not interpret ξ outside C, but the submitted fields must still be bounded and single-valued.
            form.Retain("xi0", "ξ0");
            form.Retain("xi1", "ξ1");
            if (!form.IsValid)
            {
                return View(new LaboratoryPageViewModel<Rcds002CoalgebraResult> { Form = form });
            }

            result = Rcds002Laboratory.CoalgebraOutsideC(carrier);
        }
        else
        {
            GluedObject glued = GluingAndTensor.Glue(carrier);
            bool valid = form.TryParse(
                "xi0",
                "ξ0",
                (text, label, out value, out error) =>
                    Rcds002InputParser.TryParseMap(text, label, carrier.Size0, carrier.Size0, out value, out error),
                out int[]? xi0);
            valid &= form.TryParse(
                "xi1",
                "ξ1",
                (text, label, out value, out error) =>
                    Rcds002InputParser.TryParseCopyElements(text, label, carrier.Size1, glued, out value, out error),
                out int[]? xi1);
            if (!valid)
            {
                return View(new LaboratoryPageViewModel<Rcds002CoalgebraResult> { Form = form });
            }

            result = Rcds002Laboratory.Coalgebra(carrier, xi0!, xi1!);
        }

        return View(new LaboratoryPageViewModel<Rcds002CoalgebraResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds002Reproducibility.For(RequestFor(form), result),
        });
    }

    /// <summary>Structural comparisons: the RCDS-005 joint-covering witness and the RCDS-003 finite witnesses (#139, #163).</summary>
    /// <returns>The explorer view.</returns>
    [HttpGet("Rcds002/Comparisons")]
    public IActionResult Comparisons()
    {
        var form = new LaboratoryForm(Request.Query, ["x"]);
        if (!form.Submitted || !form.TryVector("x", "x", out long[] x))
        {
            return View(new LaboratoryPageViewModel<Rcds002ComparisonResult> { Form = form });
        }

        Rcds002ComparisonResult result = Rcds002Laboratory.Comparison(x);
        return View(new LaboratoryPageViewModel<Rcds002ComparisonResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds002Reproducibility.For(RequestFor(form), result),
        });
    }

    /// <summary>Displays the RCDS-004 explorer overview.</summary>
    /// <returns>The overview view.</returns>
    [HttpGet("Rcds004")]
    public IActionResult Rcds004() => View();

    /// <summary>Finite causal-set explorer: induced relation, E1–E3, Alexandroff sets, condition (1) and the null-coordinate images (E6; B-1 to B-3, BC-4, BC-5).</summary>
    /// <returns>The explorer view.</returns>
    [HttpGet("Rcds004/CausalSet")]
    public IActionResult CausalSet()
    {
        var form = new LaboratoryForm(Request.Query, ["events", "order"]);
        if (!form.Submitted)
        {
            return View(new LaboratoryPageViewModel<Rcds004CausalSetResult> { Form = form });
        }

        bool valid = form.TryParse("events", "Events F", Rcds004Limits.MaxEventCharacters, Rcds004InputParser.TryParseEvents, out MinkowskiEvent[]? events);
        if (!valid)
        {
            form.Retain("order", "Claimed order");
            return View(new LaboratoryPageViewModel<Rcds004CausalSetResult> { Form = form });
        }

        int size = events!.Length;
        valid = form.TryParseOptional(
            "order",
            "Claimed order",
            (text, label, out value, out error) => Rcds004InputParser.TryParseRelation(text, label, size, out value, out error),
            out FiniteRelation? claimed,
            out _);
        if (!valid)
        {
            return View(new LaboratoryPageViewModel<Rcds004CausalSetResult> { Form = form });
        }

        Rcds004CausalSetResult result = Rcds004Laboratory.CausalSet(events, claimed);
        return View(new LaboratoryPageViewModel<Rcds004CausalSetResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds004Reproducibility.For(RequestFor(form), result),
        });
    }

    /// <summary>Order-isomorphism explorer for two finite event sets (E5(iii)).</summary>
    /// <returns>The explorer view.</returns>
    [HttpGet("Rcds004/Isomorphism")]
    public IActionResult Isomorphism()
    {
        var form = new LaboratoryForm(Request.Query, ["first", "second"]);
        if (!form.Submitted)
        {
            return View(new LaboratoryPageViewModel<Rcds004IsomorphismResult> { Form = form });
        }

        bool valid = form.TryParse("first", "Set F", Rcds004Limits.MaxEventCharacters, Rcds004InputParser.TryParseEvents, out MinkowskiEvent[]? first);
        valid &= form.TryParse("second", "Set F′", Rcds004Limits.MaxEventCharacters, Rcds004InputParser.TryParseEvents, out MinkowskiEvent[]? second);
        if (!valid)
        {
            return View(new LaboratoryPageViewModel<Rcds004IsomorphismResult> { Form = form });
        }

        Rcds004IsomorphismResult result = Rcds004Laboratory.Isomorphism(first!, second!);
        return View(new LaboratoryPageViewModel<Rcds004IsomorphismResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds004Reproducibility.For(RequestFor(form), result),
        });
    }

    private static bool TryReadDiagram(LaboratoryForm form, out IntervalDiagram? diagram)
    {
        diagram = null;
        bool valid = form.TryParse(
            "x0",
            "|X0|",
            (text, label, out value, out error) =>
                Rcds002InputParser.TryParseSize(text, label, Rcds002Limits.MaxEndpointSize, out value, out error),
            out int size0);
        valid &= form.TryParse(
            "x1",
            "|X1|",
            (text, label, out value, out error) =>
                Rcds002InputParser.TryParseSize(text, label, Rcds002Limits.MaxIntervalSize, out value, out error),
            out int size1);

        // u and v are typed by the sizes, so they are parsed only once both sizes are accepted.
        if (!valid)
        {
            form.Retain("u", "u");
            form.Retain("v", "v");
            return false;
        }

        valid &= form.TryParse(
            "u",
            "u",
            (text, label, out value, out error) =>
                Rcds002InputParser.TryParseMap(text, label, size0, size1, out value, out error),
            out int[]? u);
        valid &= form.TryParse(
            "v",
            "v",
            (text, label, out value, out error) =>
                Rcds002InputParser.TryParseMap(text, label, size0, size1, out value, out error),
            out int[]? v);
        if (!valid)
        {
            return false;
        }

        diagram = new IntervalDiagram(size0, size1, u!, v!);
        return true;
    }

    /// <summary>Displays the planning-only RCDS-013 explorer overview.</summary>
    /// <returns>The overview view.</returns>
    [HttpGet("Rcds013")]
    public IActionResult Rcds013() => View();

    /// <summary>Single-step explorer: one realized outcome, its result, a horizon and what each access leaves open.</summary>
    /// <returns>The explorer view.</returns>
    [HttpGet("Rcds013/Realization")]
    public IActionResult RealizationStep()
    {
        var form = new LaboratoryForm(Request.Query, ["size", "original", "outcome", "mark"]);
        if (!form.Submitted)
        {
            return View(new LaboratoryPageViewModel<Rcds013StepResult> { Form = form });
        }

        // Every other field is typed by the carrier, so it is parsed only once the size is accepted.
        if (!form.TryChoice("size", "Number of elements", ["1", "2", "3", "4", "5"], out string sizeText))
        {
            form.Retain("original", "Original");
            form.Retain("outcome", "Outcome");
            form.Retain("mark", "Marked element");
            return View(new LaboratoryPageViewModel<Rcds013StepResult> { Form = form });
        }

        int size = sizeText[0] - '0';
        bool valid = TryReadOrder(form, "original", "Original", size, out Rcds013Order? original);
        valid &= TryReadTokens(form, "outcome", "Outcome", size, out ElementPair[]? tokens);
        valid &= form.TryParse(
            "mark",
            "Marked element",
            (text, label, out value, out error) => Rcds013InputParser.TryParseElement(text, label, size, out value, out error),
            out int mark);
        if (valid && tokens!.Length != 1)
        {
            valid = false;
            form.AddError("outcome", "Outcome must be exactly one pair, for example ab.");
        }

        if (valid && !Realization.IsAdmissible(original!.Order, tokens![0]))
        {
            valid = false;
            form.AddError("outcome", NotAdmissible(tokens[0]) + " in the original.");
        }

        if (!valid)
        {
            return View(new LaboratoryPageViewModel<Rcds013StepResult> { Form = form });
        }

        Rcds013StepResult result = Rcds013Laboratory.Step(original!, tokens![0], mark);
        return View(new LaboratoryPageViewModel<Rcds013StepResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds013Reproducibility.For(RequestFor(form), result),
        });
    }

    /// <summary>History explorer: a sequence of outcomes, its stages and what each access leaves open about it.</summary>
    /// <returns>The explorer view.</returns>
    [HttpGet("Rcds013/History")]
    public IActionResult RealizationSequence()
    {
        var form = new LaboratoryForm(Request.Query, ["size", "start", "outcomes"]);
        if (!form.Submitted)
        {
            return View(new LaboratoryPageViewModel<Rcds013HistoryResult> { Form = form });
        }

        if (!form.TryChoice("size", "Number of elements", ["1", "2", "3", "4"], out string sizeText))
        {
            form.Retain("start", "Start");
            form.Retain("outcomes", "Outcomes");
            return View(new LaboratoryPageViewModel<Rcds013HistoryResult> { Form = form });
        }

        int size = sizeText[0] - '0';
        bool valid = TryReadOrder(form, "start", "Start", size, out Rcds013Order? start);
        valid &= TryReadTokens(form, "outcomes", "Outcomes", size, out ElementPair[]? tokens);
        RealizationHistory? history = valid ? ComposeHistory(form, start!.Order, tokens!) : null;
        if (history is null)
        {
            return View(new LaboratoryPageViewModel<Rcds013HistoryResult> { Form = form });
        }

        Rcds013HistoryResult result = Rcds013Laboratory.History(start!, history);
        return View(new LaboratoryPageViewModel<Rcds013HistoryResult>
        {
            Form = form,
            Result = result,
            Reproducibility = Rcds013Reproducibility.For(RequestFor(form), result),
        });
    }

    private static RealizationHistory? ComposeHistory(LaboratoryForm form, StrictOrder start, ElementPair[] tokens)
    {
        if (tokens.Length > Rcds013Limits.MaxTokens)
        {
            form.AddError("outcomes", $"Outcomes has {tokens.Length} pairs; at most {Rcds013Limits.MaxTokens} are accepted.");
            return null;
        }

        for (int i = 0; i < tokens.Length; i++)
        {
            if (RealizationHistory.Compose(start, tokens[..(i + 1)]) is null)
            {
                form.AddError("outcomes", $"Step {i + 1}: {NotAdmissible(tokens[i])} at that stage.");
                return null;
            }
        }

        RealizationHistory history = RealizationHistory.Compose(start, tokens)!;
        int limit = Rcds013Limits.MaxTokensWithIdentityStep(start.Size);
        if (!history.IsGenuine && history.Length > limit)
        {
            form.AddError(
                "outcomes",
                $"This sequence has a step that changes nothing. On {start.Size} elements such sequences were tested up to {limit} outcomes only, so longer ones are not accepted.");
            return null;
        }

        return history;
    }

    private static string NotAdmissible(ElementPair token) =>
        $"{Rcds013Laboratory.Pair(token)} is not admissible (D3), because {Rcds013Laboratory.Element(token.Second)} already precedes {Rcds013Laboratory.Element(token.First)}";

    private static bool TryReadOrder(LaboratoryForm form, string field, string name, int size, out Rcds013Order? order) => form.TryParse(
        field,
        name,
        (text, label, out value, out error) => Rcds013InputParser.TryParseOrder(text, label, size, out value, out error),
        out order);

    private static bool TryReadTokens(LaboratoryForm form, string field, string name, int size, out ElementPair[]? tokens) => form.TryParse(
        field,
        name,
        (text, label, out value, out error) => Rcds013InputParser.TryParsePairs(text, label, size, out value, out error),
        out tokens);

    private string RequestFor(LaboratoryForm form) =>
        Request.PathBase + Request.Path + QueryString.Create(form.Values.Select(pair => KeyValuePair.Create(pair.Key, (string?)pair.Value)));
}
