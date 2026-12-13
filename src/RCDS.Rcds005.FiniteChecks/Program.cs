using RCDS.Core.Rcds005;

try
{
    Console.Out.Write(FiniteChecks.Run().ToJson());
    return 0;
}
catch (FiniteCheckFailedException exception)
{
    Console.Error.WriteLine($"RCDS-005 finite checks failed: {exception.Message}");
    return 1;
}
