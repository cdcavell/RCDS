namespace RCDS.Laboratory.Shared;

/// <summary>Links from the RCDS-007 specimen to its research record, review and source.</summary>
public static class Rcds007Links
{
    /// <summary>The investigation record on the default branch.</summary>
    public const string Record = "https://github.com/cdcavell/RCDS/blob/main/docs/investigations/RCDS-007.md";

    /// <summary>Section O1 of the record: instance, hypotheses, types and denominator.</summary>
    public const string O1 = Record + "#o1-instance-hypotheses-types-and-denominator";

    /// <summary>Section O2 of the record: exact reproduction of eqs. 25 to 29.</summary>
    public const string O2 = Record + "#o2-exact-reproduction-of-eqs-25-29";

    /// <summary>Section O3 of the record: A2 and the status of order.</summary>
    public const string O3 = Record + "#o3-a2-and-the-status-of-order";

    /// <summary>Section O4 of the record: readings, resolution and recurrence.</summary>
    public const string O4 = Record + "#o4-readings-resolution-and-recurrence";

    /// <summary>Section O5 of the record: negative controls and draft outcome.</summary>
    public const string O5 = Record + "#o5-negative-controls-and-draft-outcome";

    /// <summary>The independent-review issue.</summary>
    public const string ReviewIssue = "https://github.com/cdcavell/RCDS/issues/204";

    /// <summary>The bounded reproduction issue.</summary>
    public const string ReproductionIssue = "https://github.com/cdcavell/RCDS/issues/203";

    /// <summary>The C# component on the default branch.</summary>
    public const string Source = "https://github.com/cdcavell/RCDS/tree/main/src/RCDS.Core/Rcds007";

    /// <summary>The durable maintainer-authorization record for the laboratory specimen.</summary>
    public const string LaboratoryAuthorization = "https://github.com/cdcavell/RCDS/pull/215#issuecomment-7891273485";
}
