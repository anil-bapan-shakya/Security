using System.Text.Encodings.Web;
using NUnit.Framework;

[TestFixture]
public class TestInputValidation
{
    [Test]
    public void TestForSQLInjection()
    {
        Assert.That(InputValidator.IsValidUsername("' OR 1=1 --"), Is.False);
    }

    [Test]
    public void TestForXSS()
    {
        Assert.That(InputValidator.IsValidUsername("<script>alert(1)</script>"), Is.False);
    }

    [Test]
    public void HtmlEncoderEncodesScriptMarkup()
    {
        var encoded = HtmlEncoder.Default.Encode("<script>alert(1)</script>");

        Assert.That(encoded, Does.Not.Contain("<script>"));
        Assert.That(encoded, Does.Contain("&lt;script&gt;"));
    }
}
