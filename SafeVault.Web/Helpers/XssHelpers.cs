using System.Text.Encodings.Web;

public static class XssHelpers
{
    public static string Sanitize(string input)
    {
        return HtmlEncoder.Default.Encode(input);
    }
}
