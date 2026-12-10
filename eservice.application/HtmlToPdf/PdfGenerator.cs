using DinkToPdf;
using DinkToPdf.Contracts;

namespace services.HtmlToPdf;

public class PdfGenerator : IPdfGenerator
{
    private readonly IConverter _converter;

    public PdfGenerator(IConverter converter)
    {
        _converter = converter;
    }

    public byte[] Generate(string html)
    {
        var doc = new HtmlToPdfDocument()
        {
            GlobalSettings = {
                PaperSize = PaperKind.A4,
                Orientation = Orientation.Portrait
            },
            Objects = {
                new ObjectSettings {
                    HtmlContent = html,
                    WebSettings =
                {
                    DefaultEncoding = "utf-8",
                    LoadImages = true,
                    EnableJavascript = true,
                    EnableIntelligentShrinking = true
                }

                }
            }
        };

        return _converter.Convert(doc);
    }
}
