namespace RCDS.Web.Laboratory;

/// <summary>Links from the laboratory pages to the authoritative research record and related issues.</summary>
public static class LaboratoryLinks
{
    /// <summary>The RCDS-005 investigation record on the default branch.</summary>
    public const string Rcds005Record = "https://github.com/cdcavell/RCDS/blob/main/docs/investigations/RCDS-005.md";

    /// <summary>The independent-review issue for RCDS-005.</summary>
    public const string ReviewIssue = "https://github.com/cdcavell/RCDS/issues/21";

    /// <summary>The laboratory Stage 1 issue.</summary>
    public const string StageOneIssue = "https://github.com/cdcavell/RCDS/issues/93";

    /// <summary>Gets a link to a section of the RCDS-005 record.</summary>
    /// <param name="anchor">The GitHub heading anchor, without the leading <c>#</c>.</param>
    /// <returns>The link.</returns>
    public static string Rcds005Section(string anchor) => Rcds005Record + "#" + anchor;
}
