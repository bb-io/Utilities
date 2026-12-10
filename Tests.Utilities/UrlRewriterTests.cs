using Tests.Utilities.Base;
using Apps.Utilities.Actions;
using Apps.Utilities.Models.Dates;
using Apps.Utilities.Utils;

namespace Tests.Utilities;

[TestClass]
public class UrlRewriterTests : TestBase
{
    [TestMethod]
    public void Url_Rewrites_success()
    {
        Assert.AreEqual(FlyUrlRewriter.RewriteUrl("https://us-2.blackbird.io/n/125/birds/4983"), "https://fly.blackbird.io/nests/125/birds/4983");
        Assert.AreEqual(FlyUrlRewriter.RewriteUrl("https://us-2.blackbird.io/n/125/flights/d8f4597c-32ac-4a48-b15d-b5130189153f"), "https://fly.blackbird.io/nests/125/flights/d8f4597c-32ac-4a48-b15d-b5130189153f");

        Assert.AreEqual(FlyUrlRewriter.RewriteUrl("https://eu-1.blackbird.io/n/125/birds/4983"), "https://fly.blackbird.io/nests/125/birds/4983");
        Assert.AreEqual(FlyUrlRewriter.RewriteUrl("https://eu-1.blackbird.io/n/125/flights/d8f4597c-32ac-4a48-b15d-b5130189153f"), "https://fly.blackbird.io/nests/125/flights/d8f4597c-32ac-4a48-b15d-b5130189153f");
       
    }

}
