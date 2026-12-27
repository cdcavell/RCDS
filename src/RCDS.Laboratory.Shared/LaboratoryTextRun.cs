namespace RCDS.Laboratory.Shared;

/// <summary>The position of a run of text relative to the baseline.</summary>
public enum LaboratoryTextPosition
{
    /// <summary>Ordinary text.</summary>
    Baseline,

    /// <summary>A subscript.</summary>
    Subscript,

    /// <summary>A superscript.</summary>
    Superscript,
}

/// <summary>A run of unencoded text. The host chooses the markup and encodes the text.</summary>
/// <param name="Text">The text.</param>
/// <param name="Position">The position of the text.</param>
public sealed record LaboratoryTextRun(string Text, LaboratoryTextPosition Position = LaboratoryTextPosition.Baseline);
