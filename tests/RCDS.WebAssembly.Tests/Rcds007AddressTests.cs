namespace RCDS.WebAssembly.Tests;

/// <summary>The mapping between the address and the raw field values (issue #387).</summary>
public sealed class Rcds007AddressTests
{
    [Theory]
    [InlineData("https://host/page", "")]
    [InlineData("https://host/page?", "")]
    [InlineData("https://host/page#a?reading=1", "")]
    [InlineData("https://host/page?reading=1#zero=2", "[reading|1]")]
    [InlineData("?reading&zero=", "[reading|][zero|]")]
    [InlineData("?reading=1&&reading=2&READING=3", "[reading|1][reading|2][READING|3]")]
    [InlineData("?reading=%2B1&zero=+1+&compare=a%3Db=c&%63lock=2", "[reading|+1][zero| 1 ][compare|a=b=c][clock|2]")]
    [InlineData("?reading=%FF&zero=%&compare=%2&=5", "[reading|%FF][zero|%][compare|%2][|5]")]
    [InlineData("?reading=1?2&zero=%C2%A05", "[reading|1?2][zero|\u00A05]")]
    public void Values_KeepWhatWasSupplied(string address, string expected) =>
        Assert.Equal(expected, string.Concat(Rcds007Address.Values(address).Select(pair => $"[{pair.Key}|{Assert.Single(pair.Value)}]")));

    [Fact]
    public void Query_EncodesValuesSoThatTheyCanBeReadBack()
    {
        KeyValuePair<string, string>[] values = [new("reading", "+1"), new("zero", " -1&x=2#3 "), new("compare", "é%FF"), new("clock", string.Empty)];
        string query = Rcds007Address.Query(values);

        Assert.Equal("?reading=%2B1&zero=%20-1%26x%3D2%233%20&compare=%C3%A9%25FF&clock=", query);
        Assert.Equal(values, Rcds007Address.Values("https://host/page" + query).Select(pair => new KeyValuePair<string, string>(pair.Key, pair.Value[0]!)));
        Assert.Empty(Rcds007Address.Query([]));
    }
}
