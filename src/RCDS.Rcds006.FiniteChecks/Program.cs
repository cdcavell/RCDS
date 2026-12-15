using RCDS.Core.Rcds006;

try
{
    Console.Out.Write(FiniteChecks.Run().ToJson());
    return 0;
}
catch (FiniteCheckFailedException exception)
{
    Console.Error.WriteLine($"RCDS-006 finite checks failed: {exception.Message}");
    return 1;
}
