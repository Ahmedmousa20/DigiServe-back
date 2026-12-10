namespace services.Templates.AccountsTemplates;

/// <summary>
/// The font of the account documents, loaded from the files shipped in wwwroot/Fonts.
/// It must not be linked from the internet: the PDF engine then tries to reach the font host for
/// every document, and on a server that cannot reach it each document waits for the connection
/// to time out (about 40 seconds).
/// </summary>
public static class AccountTemplateFonts
{
    public static string FontFaces(string webRootPath)
    {
        var fontsRootPathUrl = Path.Combine(webRootPath, "Fonts").Replace("\\", "/");

        return $@"<style>
    @font-face {{ font-family: 'IBM Plex Sans Arabic'; font-weight: 400; src: url('file:///{fontsRootPathUrl}/IBMPlexSansArabic-Regular.ttf') format('truetype'); }}
    @font-face {{ font-family: 'IBM Plex Sans Arabic'; font-weight: 600; src: url('file:///{fontsRootPathUrl}/IBMPlexSansArabic-SemiBold.ttf') format('truetype'); }}
    @font-face {{ font-family: 'IBM Plex Sans Arabic'; font-weight: 700; src: url('file:///{fontsRootPathUrl}/IBMPlexSansArabic-Bold.ttf') format('truetype'); }}
  </style>";
    }
}
