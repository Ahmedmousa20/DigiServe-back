namespace services.HtmlToPdf;

public interface IPdfGenerator
{
    byte[] Generate(string html);
}
