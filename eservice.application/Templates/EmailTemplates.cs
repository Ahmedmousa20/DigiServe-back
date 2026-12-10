using System.Net;
using core.Entities.services;
using core.Models.Setting;
using core.Models.Setting.SurveyDetails;
using Microsoft.Extensions.Configuration;
using static core.Enum.Enum;

namespace services.Templates;

public static class EmailTemplates
{
    private static readonly string BaseUrl;

    // Static constructor runs once per app lifetime
    static EmailTemplates()
    {
        // Read EnvironmentUrls:BaseUrl. appsettings*.json are NOT copied to the build output
        // (CopyToOutputDirectory=Never in eservice.Webapi.csproj), so resolve them from the content
        // root (the process working directory) rather than AppContext.BaseDirectory, and keep every
        // source optional: a missing file must never break the type initializer.
        var environment =
            Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        BaseUrl = config["EnvironmentUrls:BaseUrl"] ?? string.Empty;
    }

    public static string BuildDefaultEmailTemplate(
        MailTemplateModel template,
        string? otp = null,
        string resetUrl = "#"
    )
    {
        // IMPORTANT: Email images should be absolute https URLs.
        // If you keep 'assets/header.jpg' it won't render in most clients.
        // Replace with your CDN links or serve via public URLs.
        string html =
            @"
<!DOCTYPE html>
<html lang='en'>

<head>
	<meta charset='UTF-8'>
	<title>EzStaff</title>
	<link rel='icon' type='image/ico' href='' />
	<!-- Google Fonts-->
	<link href='https://fonts.googleapis.com/css2?family=IBM+Plex+Sans+Arabic:wght@100;200;300;400;500;600;700&display=swap' rel='stylesheet'>
</head>

<body style='padding: 0; margin: 0; background-color: #074d31; direction: rtl;'>
	<!-- Start Verify Email Page -->
	 <div style=""width: 600px ; margin: 0 auto; max-width: 100%;"">
        	<table width='100%' border='0' align='center' cellpadding='0' cellspacing='0'>
		<tbody>
			<tr>
				<td align='center'>
					<table align='center' class='col-600' width='100%' border='0' cellspacing='0' cellpadding='0'>
						<tbody>
							<tr>
								<td style='height: 48px;'></td>
							</tr>
							<tr>
								<td align='center' bgcolor='#fff' style='border-radius: 22px; overflow: hidden;'>
									<table class='col-600' width='100%' align='center' border='0' cellspacing='0' cellpadding='0'>
										<tbody>
											<tr>
												<td>
													<table class='col3_one' width='100%' border='0' align='right' cellpadding='0' cellspacing='0'>
														<tbody>
															<tr>
																<td>
                                                                   <img style=""width: 100%;"" src=""data:image/jpeg;base64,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""
																			 alt="""" srcset="""">
																</td>
															</tr>
														</tbody>
													</table>
												</td>
											</tr>
											<tr>
												<td>
													<table class='col3_one' width='100%' border='0' align='right' cellpadding='0' cellspacing='0'>
														<tbody>
															<tr>
																<td style='padding: 24px; text-align: center;'>
																	<h2 style='font-family: """"IBM Plex Sans Arabic"""", sans-serif; color: #1f2a37; font-weight: 600; font-size: 30px; margin: 0;'>
																		<bdi>{{ADDRESSAR}}</bdi>
																	</h2>
																	<h4 style='font-family: """"IBM Plex Sans Arabic"""", sans-serif; color: #1f2a37; font-size: 24px; font-weight: 600; margin: 0; margin-bottom: 24px;'>
																		<bdi>{{ADDRESS}}</bdi>
																	</h4>
																	{{OTP_SECTION}}
																	<p style='font-family: """"IBM Plex Sans Arabic"""", sans-serif; font-size: 14px; color: #384250; font-weight: normal; margin-top: 34px; direction: rtl;'>
																		{{DESCRIPTIONAR}}
																	</p>
																	<p style='font-family: """"IBM Plex Sans Arabic"""", sans-serif; font-size: 14px; color: #384250; font-weight: normal; margin-top: 34px; direction: ltr;'>
																		{{DESCRIPTION}}
																	</p>

                                                                    <!-- Email-safe CTA as <a> -->
																	
																</td>
															</tr>
														</tbody>
													</table>
												</td>
											</tr>
										</tbody>
									</table>
								</td>
							</tr>
							<tr>
								<td style='height: 80px;'></td>
							</tr>
							<tr>
								<td>
									<table class='col-600' width='100%' align='center' border='0' cellspacing='0' cellpadding='0'>
										<tbody>
											<tr>
												<td>
													<table class='col3_one' width='100%' border='0' align='right' cellpadding='0' cellspacing='0'>
														<tbody>
															<tr>
																<td>
																	<h4 style='font-family: """"IBM Plex Sans Arabic"""", sans-serif; color: #fff; font-size: 16px; font-weight: 500; padding: 0 0 8px; border-bottom: solid 1px #ffffff4d;'>تواصل معنا</h4>
																	<ul style='list-style: none; padding: 0; margin: 0; display: flex ; gap: 8px;'>
																		<li>
																			<a href=''>
																				<svg width='32' height='32' viewBox='0 0 32 32' fill='none' xmlns='http://www.w3.org/2000/svg'>
																					<path d='M4 .5h24A3.5 3.5 0 0 1 31.5 4v24a3.5 3.5 0 0 1-3.5 3.5H4A3.5 3.5 0 0 1 .5 28V4A3.5 3.5 0 0 1 4 .5z' stroke='#fff' stroke-opacity='.3' />
																					<path fill-rule='evenodd' clip-rule='evenodd' d='M7.042 9.541a2.5 2.5 0 1 1 5 0 2.5 2.5 0 0 1-5 0zm2.5-1.25a1.25 1.25 0 1 0 0 2.5 1.25 1.25 0 0 0 0-2.5zM9.296 13.291h.491c.361 0 .692 0 .96.037.297.04.61.133.868.39.257.258.35.571.39.867.037.27.037.6.037.96v7.159c0 .36 0 .691-.036.96-.04.296-.134.61-.391.867-.258.258-.571.351-.867.391-.27.036-.6.036-.96.036h-.492c-.36 0-.691 0-.96-.036-.296-.04-.61-.133-.867-.391-.258-.258-.351-.57-.391-.867-.036-.269-.036-.6-.036-.96v-7.158c0-.36 0-.691.036-.96.04-.297.133-.61.39-.867.258-.258.572-.352.868-.391.269-.037.6-.037.96-.037zm-.943 1.311h.002l.008-.005a.59.59 0 0 1 .14-.03c.175-.024.42-.026.83-.026h.417c.41 0 .656.002.831.025a.588.588 0 0 1 .148.035l.002.001v.003c.002.001.003.004.005.008.007.018.02.059.03.14.024.175.026.42.026.83v7.083c0 .411-.002.656-.025.832a.585.585 0 0 1-.031.139l-.004.008-.001.002-.002.001a.585.585 0 0 1-.147.035c-.176.024-.421.025-.832.025h-.417c-.41 0-.655-.001-.83-.025a.586.586 0 0 1-.14-.03l-.008-.005h-.002l-.001-.003a.587.587 0 0 1-.035-.148c-.024-.175-.025-.42-.025-.83v-7.084c0-.41.001-.655.025-.83a.59.59 0 0 1 .035-.148v-.003zM15.546 13.291c.242 0 1.213 0 1.398.017.2.019.417.06.626.183.216.127.396.306.522.522l.01.018a3.99 3.99 0 0 1 2.312-.74c2.246 0 4.544 1.913 4.544 4.376v4.62c0 .361 0 .692-.037.961-.04.296-.134.61-.391.867-.258.257-.57.35-.867.39-.269.037-.6.037-.96.037h-.49c-.36 0-.692 0-.96-.037-.297-.04-.61-.133-.867-.39-.258-.258-.352-.571-.392-.867-.036-.27-.036-.6-.036-.96V18.5c0-.381-.282-.625-.551-.625-.431 0-.663.165-.822.43-.188.31-.293.802-.293 1.445v2.954c0 .36 0 .691-.036.96-.04.296-.134.61-.391.867-.258.258-.571.351-.867.391-.27.036-.6.036-.96.036h-.492c-.36 0-.691 0-.96-.036-.296-.04-.61-.133-.867-.391-.258-.258-.351-.57-.391-.867-.036-.269-.036-.6-.036-.96v-7.158c0-.36 0-.691.036-.96.04-.297.133-.61.39-.867.258-.258.572-.352.868-.391.269-.037.6-.037.96-.037zm.037 1.25c-.41 0-.655.002-.83.025-.057-.002-.173.032-.186.186-.024.176-.025.42-.025.831v7.083c0 .411.001.656.025.832.01.101.128.166.185.185.176.024.42.025.831.025H16c.41 0 .656-.001.831-.025.058-.014.175-.072.186-.185.023-.176.025-.421.025-.832V19.75c0-.738.114-1.496.472-2.09.386-.64 1.024-1.035 1.893-1.035 1.03 0 1.801.875 1.801 1.875v3.75c0 .41.002.655.025.831 0 .132.08.154.142.171a.267.267 0 0 1 .044.015c.175.023.42.025.831.025h.416c.41 0 .655-.002.83-.025.058-.022.177-.089.186-.186.024-.175.025-.42.025-.83l.002-4.584c0-1.68-1.642-3.125-3.295-3.125-.898 0-1.71.439-2.25 1.148a.625.625 0 0 1-1.122-.378c0-.275 0-.438-.012-.558-.007-.127-.136-.187-.2-.2a6.947 6.947 0 0 0-.558-.013h-.689z' fill='#fff' />
																				</svg>
																			</a>
																		</li>
																		<li>
																			<a href=''>
																				<svg width='32' height='32' viewBox='0 0 32 32' fill='none' xmlns='http://www.w3.org/2000/svg'>
																					<path d='M4 .5h24A3.5 3.5 0 0 1 31.5 4v24a3.5 3.5 0 0 1-3.5 3.5H4A3.5 3.5 0 0 1 .5 28V4A3.5 3.5 0 0 1 4 .5z' stroke='#fff' stroke-opacity='.3' />
																					<path fill-rule='evenodd' clip-rule='evenodd' d='M7.944 8.215a.625.625 0 0 1 .556-.34h4.167c.2 0 .389.096.506.26l4.114 5.694 5.771-5.77a.625.625 0 1 1 .884.883l-5.914 5.914 5.979 8.278a.625.625 0 0 1-.507.991h-4.167c-.2 0-.389-.096-.506-.26l-4.114-5.694-5.771 5.77a.625.625 0 1 1-.884-.883l5.914-5.914-5.979-8.278a.625.625 0 0 1-.05-.65zm1.778.91 9.93 13.75h2.626l-9.93-13.75H9.721z' fill='#fff' />
																				</svg>
																			</a>
																		</li>
																		<li>
																			<a href=''>
																				<svg width='32' height='32' viewBox='0 0 32 32' fill='none' xmlns='http://www.w3.org/2000/svg'>
																					<path d='M4 .5h24A3.5 3.5 0 0 1 31.5 4v24a3.5 3.5 0 0 1-3.5 3.5H4A3.5 3.5 0 0 1 .5 28V4A3.5 3.5 0 0 1 4 .5z' stroke='#fff' stroke-opacity='.3' />
																					<path fill-rule='evenodd' clip-rule='evenodd' d='M10.854 12.187a5.145 5.145 0 0 1 10.291 0c0 1.428.03 2.525.207 3.418.272-.848.909-1.69 1.736-2.54a.625.625 0 0 1 .897.87c-1.19 1.224-1.586 2.061-1.52 2.686.064.6.596 1.307 2.167 2.163a.625.625 0 0 1 .298.735.624.624 0 0 1-.445.79c-.914.23-1.344.43-1.62.704-.275.276-.475.706-.703 1.62a.625.625 0 0 1-.607.473c-1.47 0-2.284.41-2.97.833-.092.056-.184.116-.279.177-.61.391-1.313.842-2.306.842-.993 0-1.697-.45-2.307-.842l-.278-.177c-.687-.422-1.5-.833-2.97-.833a.625.625 0 0 1-.607-.473c-.229-.914-.429-1.344-.704-1.62-.275-.275-.705-.475-1.62-.703a.625.625 0 0 1-.445-.791.625.625 0 0 1 .298-.735c1.572-.856 2.103-1.563 2.167-2.163.067-.625-.33-1.461-1.52-2.685a.625.625 0 0 1 .897-.872c.828.852 1.465 1.693 1.737 2.54.177-.892.206-1.99.206-3.417zM16 8.29a3.895 3.895 0 0 0-3.896 3.896c0 1.953-.04 3.568-.6 4.892-.43 1.02-1.145 1.823-2.253 2.508.29.146.545.32.767.543.444.444.7 1.02.91 1.74 1.48.084 2.402.55 3.142 1.005.118.072.227.141.33.206.617.389.995.627 1.6.627.604 0 .982-.238 1.6-.627.102-.065.211-.134.33-.206.74-.456 1.661-.921 3.142-1.005.209-.72.465-1.296.91-1.74.221-.222.477-.397.766-.543-1.107-.685-1.822-1.488-2.253-2.508-.56-1.324-.6-2.94-.6-4.892A3.895 3.895 0 0 0 16 8.29z' fill='#fff' />
																				</svg>
																			</a>
																		</li>
																	</ul>
																</td>
															</tr>
														</tbody>
													</table>
												</td>
											</tr>
										</tbody>
									</table>
								</td>
							</tr>
							<tr>
								<td style='height: 80px;'></td>
							</tr>
							<tr>
								<td>
									<table class='col-600' width='100%' align='center' border='0' cellspacing='0' cellpadding='0'>
										<tbody>
											<tr>
												<td>
													<table class='col3_one' width='100%' border='0' align='right' cellpadding='0' cellspacing='0'>
														<tbody>
															<tr>
																<td>
																	<div style='display: flex; justify-content: space-between;'>
																		<div>
																			<p style='font-family: """"IBM Plex Sans Arabic"""", sans-serif;font-size: 14px; font-weight: 600; color:white; margin-bottom: 8px; margin-top: 0;'>
																				جميع الحقوق محفوظة للهيئة العامة للمعارض والمؤتمرات © 2025
																			</p>
																		
																		</div>
																		<div>
                                                                             <img style=""width: 106px; height: 34.9px;""
																					 src=""data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAGsAAAAjCAMAAACkagQ/AAAABGdBTUEAALGPC/xhBQAAAAFzUkdCAK7OHOkAAAA8UExURUdwTO3y/+ju/+zx/+zw/+zy/+3y/+3y//L1/+70/+zy/+3z/+vy/+/1/+7z/+3z/+70/+30/+zy//j4/1xyZrgAAAAUdFJOUwB1CjekWhOEAh1oTp4mLj6QfEW8RzC9gwAAAi1JREFUSMe9VotOIzEMTOza8aN59v//9UyBEwUWulXZUdVsNvJOxrYmSYnnLH+OWTSlxKeX/z8HnGtK9gAVwP4gmZLit5epZb/sjpLIYrk+YbsO9cMn2lZUbkNH0982JA36Tdg713loh96otcGdUVFwptbi5dcN8tmxUP+Bhxqx1wJmDMCw8BNXHtlGyXa2Mc2G0UglZ8Kvsk51Wh2bstPirBG/hg0acww7zxuutZDQTo7knWprrkTJrWv98qmKY3mp5y1h4lYqduW+0DoiduQbrqt0/xAu28U3ntTLN9l9D9X/sfJdvT4v/ASHvEptexvxhmtHGFXjA7gg2v1iVXweoAumgXAhOSSHa/gDJvoYF5cLwTFcekGh/Yb4EJe85O+oHD6GvVwA380BnsQl8G6/jRN5ejW3dD0txVzDP1b70dN26GqkqQst9R7ODNTVPfwwO1vK8SipMiak+gQuIsO88iSnac5k1s0zYrzttmKGRrnn0p7AJap1KYNqj6MvsbICkQZYReBl5FVV5Um9IbcHgXw23qjWU+rlHidm6xXVF1fgkKC1Qgw9jjKOQsUc+6/NeBdXi3pED2R1MqK4F3iUMAbyapMCK5Z98hO4tAEWDlmgqI0Fo07M3Jgrx6JWrjWmW76PZtjgId/Ya4PYJfV1jEcRLFpHcUXSgY7hAlNe+sa1/z6/r76Cbw5arnb6x3gVozlEZgK5E9ub/w2Ag6934nG6E+cN3BGZY6P/AB/yHd3vdFK0AAAAAElFTkSuQmCC"" alt="""">
																		</div>
																	</div>
																</td>
															</tr>
														</tbody>
													</table>
												</td>
											</tr>
										</tbody>
									</table>
								</td>
							</tr>
						</tbody>
					</table>
				</td>
			</tr>
		</tbody>
	</table>
    </div>
	<!-- End Verify Email Page -->
</body>

</html>
";

        string otpSection = string.IsNullOrWhiteSpace(otp)
            ? string.Empty
            : $@"<span style='font-family:""IBM Plex Sans Arabic"", sans-serif;
							   color:#1f2a37;
							   font-size:24px;
							   font-weight:600;
							   padding:8px 24px;
							   border-radius:8px;
							   border:solid 1px #e5e7eb;
							   background-color:#f9fafb;'>
						{WebUtility.HtmlEncode(otp)}
					</span>";

        return html.Replace("{{ADDRESSAR}}", WebUtility.HtmlEncode(template.AddressAr))
            .Replace("{{ADDRESS}}", WebUtility.HtmlEncode(template.Address))
            .Replace("{{DESCRIPTION}}", WebUtility.HtmlEncode(template.Description))
            .Replace("{{DESCRIPTIONAR}}", WebUtility.HtmlEncode(template.DescriptionAr))
            .Replace("{{OTP_SECTION}}", otpSection)
            .Replace("{{RESET_URL}}", string.IsNullOrWhiteSpace(resetUrl) ? "#" : resetUrl);
    }

    /// <summary>
    /// تقرير الإمارة اليومي - نص الرسالة. عند وجود فعاليات يُرفق ملف التقرير، وإلا يُبلَّغ المستلمون بعدم إصدار تراخيص.
    /// </summary>
    /// <param name="hasEvents">هل يحتوي التقرير على فعاليات (ومن ثمّ مرفق ملف Excel)</param>
    public static string BuildEmaraReportEmailTemplate(bool hasEvents)
    {
        var message = hasEvents ? "مرفق لكم تقرير الإمارة." : "لم يتم إصدار ترخيص يوم امس";

        // Email clients drop <style> blocks and most layout CSS, so the layout is tables with inline styles only.
        const string font = "font-family: Tahoma, Arial, sans-serif;";
        const string paragraph = font + " font-size: 14px; color: #222222; margin: 0 0 18px 0; line-height: 1.6;";

        return $"""
            <!DOCTYPE html>
            <html lang="ar" dir="rtl">
            <head><meta charset="UTF-8"><title>تقرير الإمارة</title></head>
            <body style="margin: 0; padding: 24px 0; background-color: #ffffff; direction: rtl;">
              <table role="presentation" width="600" align="center" cellpadding="0" cellspacing="0" border="0"
                     style="width: 600px; max-width: 100%; border: 1px solid #d9d9d9; border-collapse: collapse;">
                <tr>
                  <td dir="rtl" align="right" bgcolor="#1e7b46"
                      style="background-color: #1e7b46; padding: 18px 24px; {font} font-size: 22px; font-weight: bold; color: #ffffff; text-align: right;">
                    تقرير الإمارة
                  </td>
                </tr>
                <tr>
                  <td dir="rtl" align="right" style="padding: 24px; text-align: right;">
                    <p style="{paragraph}">الإخوة الكرام،</p>
                    <p style="{paragraph}">تحية طيبة وبعد،،،</p>
                    <p style="{paragraph} margin-bottom: 36px;">{message}</p>
                    <p style="{paragraph} margin-bottom: 0;">تحياتي،،،</p>
                  </td>
                </tr>
              </table>
            </body>
            </html>
            """;
    }

    public static string BuildSurveyEmailTemplate(SurveyModel survey, string url = "#")
    {
        string html =
            @"
<!DOCTYPE html>
<html lang=""en"">

<head>
    <meta charset=""UTF-8"">
    <!-- Change Site Title -->
    <title>EzStaff</title>
    <!-- Change Page Title-->
    <link rel=""icon"" type=""image/ico"" href="""" />
    <!-- Google Fonts-->
    <link
        href=""https://fonts.googleapis.com/css2?family=IBM+Plex+Sans+Arabic:wght@100;200;300;400;500;600;700&display=swap""
        rel=""stylesheet"">
</head>

<body style=""padding: 0; margin: 0; background-color: #074d31; direction: rtl;"">
    <div>

        <!-- Start Verify Email Page -->
        <table style=""width: 600px; max-width: 100%; margin: 0 auto;"" border=""0"" align=""center"" cellpadding=""0"" cellspacing=""0"">
    
            <tbody>
                <!-- END Page Logo -->
                <!-- START Page Header -->
                <tr>
                    <td align=""center"">
                        <table align=""center"" class=""col-600"" width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">
                            <tbody>
                                <tr>
                                    <td style=""height: 48px;""></td>
                                </tr>
                                <tr>
                                    <td align=""center"" bgcolor=""#fff"" style=""border-radius: 22px; overflow: hidden;"">
                                        <table  width=""100%"" align=""center"" border=""0"" cellspacing=""0""
                                            cellpadding=""0"">
                                            <tbody>
                                                <tr>
                                                    <td>
                                                        <table  width=""100%"" border=""0"" align=""right""
                                                            cellpadding=""0"" cellspacing=""0"">
                                                            <tbody>
                                                                <tr>
                                                                    <td>
                                                                        <img style=""width: 100%;"" src='{{HEADER_IMG}}'
                                                                            alt="""" srcset="""">
                                                                    </td>
                                                                </tr>
                                                            </tbody>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table  width=""100%"" border=""0"" align=""right""
                                                            cellpadding=""0"" cellspacing=""0"">
                                                            <tbody>
                                                                <tr>
                                                                    <td style=""padding: 24px; text-align: center;"">
                                                                        <p
                                                                            style=""font-family: 'IBM Plex Sans Arabic', sans-serif; font-size: 14px; color: #384250; font-weight: normal; margin-top: 48px; border-bottom: 1px solid #d2d6db; padding-bottom: 24px; margin-bottom: 24px;"">
                                                                            السيد المحترم، في إطار سعي
                                                                            الهيئة العامة للمعارض و المؤتمرات المستمر لتحسين
                                                                            جودة خدماتها، نرجو منك
                                                                            التكرم بالمشاركة في هذا الاستبيان.
                                                                        </p>
                                                                        <div style=""margin-bottom: 24px;"">
                                                                            <svg width=""56"" height=""56"" viewBox=""0 0 56 56""
                                                                                fill=""none""
                                                                                xmlns=""http://www.w3.org/2000/svg"">
                                                                                <path
                                                                                    d=""M0 28C0 12.536 12.536 0 28 0s28 12.536 28 28-12.536 28-28 28S0 43.464 0 28z""
                                                                                    fill=""#F9FAFB"" />
                                                                                <path fill-rule=""evenodd""
                                                                                    clip-rule=""evenodd""
                                                                                    d=""M28 31.209a.875.875 0 0 1-.875-.875v-.54c0-1.17.78-2.06 1.467-2.845l.005-.007c.244-.278.473-.54.647-.791.142-.202.213-.425.213-.664 0-.704-.655-1.278-1.459-1.278-.803 0-1.458.573-1.458 1.278a.875.875 0 0 1-1.75 0c0-1.67 1.44-3.028 3.209-3.028 1.768 0 3.208 1.359 3.208 3.028 0 .595-.182 1.172-.527 1.665-.227.324-.495.632-.754.929l-.018.02c-.508.58-1.035 1.181-1.035 1.694v.538a.875.875 0 0 1-.874.876z""
                                                                                    fill=""#161616"" />
                                                                                <path
                                                                                    d=""M27.13 33.25a.88.88 0 0 0 .88.875.875.875 0 0 0 0-1.75H28a.87.87 0 0 0-.87.875z""
                                                                                    fill=""#161616"" />
                                                                                <path fill-rule=""evenodd""
                                                                                    clip-rule=""evenodd""
                                                                                    d=""M20.2 40.542a8.402 8.402 0 0 1-1.517-.139.873.873 0 0 1-.52-1.413 5.309 5.309 0 0 0 1.088-2.352c.05-.265-.088-.595-.37-.88-2.207-2.242-3.423-5.176-3.423-8.263 0-6.637 5.626-12.037 12.542-12.037 6.916 0 12.541 5.4 12.541 12.037 0 6.637-5.625 12.035-12.541 12.035a13.06 13.06 0 0 1-2.42-.224 7.92 7.92 0 0 0-.693-.114c-.11.04-.394.19-.694.35l-.013.007a8.495 8.495 0 0 1-3.98.993zM28 17.208c-5.95 0-10.792 4.615-10.792 10.287 0 2.625 1.037 5.123 2.92 7.035.694.705 1.001 1.593.843 2.435a7.151 7.151 0 0 1-.613 1.824 6.736 6.736 0 0 0 3.002-.787l.013-.007c.61-.324.915-.486 1.25-.537.328-.05.643.008 1.269.125l.008.001c.693.131 1.399.194 2.099.195 5.952 0 10.792-4.614 10.792-10.285S33.95 17.207 28 17.207v.002z""
                                                                                    fill=""#161616"" />
                                                                            </svg>
    
                                                                        </div>
                                                                        <h2
                                                                            style=""font-family: 'IBM Plex Sans Arabic', sans-serif; color: #1f2a37; font-weight: bold; font-size: 24x; margin: 0;"">
                                                                            <bdi>{{ADDRESS_AR}}</bdi>
                                                                            
                                                                        </h2>
                                                                        <h2
                                                                            style=""font-family: 'IBM Plex Sans Arabic', sans-serif; color: #1f2a37; font-weight: bold; font-size: 24x; margin: 0;"">
                                                                            <bdi>{{ADDRESS_EN}}</bdi>
                                                                        </h2>
                                                                        <p
                                                                            style=""font-family: 'IBM Plex Sans Arabic', sans-serif; font-size: 14px; color: #384250; font-weight: normal; margin-top: 24px; border-top: 1px solid #d2d6db; padding-top: 24px; margin-bottom: 12px;"">
                                                                            <bdi>{{DESCRIPTION_AR}}</bdi>
                                                                        </p>
                                                                        <p
                                                                            style=""font-family: 'IBM Plex Sans Arabic', sans-serif; font-size: 14px; color: #384250; font-weight: normal;"">
                                                                            <bdi>{{DESCRIPTION_EN}}</bdi>
                                                                        </p>
                                                                        <div style=""margin-top: 40px; margin-bottom: 40px;"">
                                                                            <h5
                                                                                style=""margin: 0; margin-bottom: 8px; color: #1f2a37; font-weight: 600; font-size: 14px; font-family: 'IBM Plex Sans Arabic', sans-serif;"">
                                                                                مشاركتكم تهمنا لتطوير فعالياتنا</h5>
                                                                            <h5
                                                                                style=""margin: 0; color: #1f2a37; font-weight: 600; font-size: 14px; font-family: 'IBM Plex Sans Arabic', sans-serif;"">
                                                                                Your Feedback Matters for Better Events</h5>
                                                                        </div>
                                                                        <a
                                                                            href='{{URL}}'
                                                                            style=""min-width: 220px; display: inline-flex ; align-items: center; justify-content: space-between; color: #fff; font-size: 16px; font-weight: 500; font-family: 'IBM Plex Sans Arabic', sans-serif; padding: 8px 16px; border-radius: 4px; background-color: #1b8354; border: 0; cursor: pointer;"">
                                                                            الذهاب للاستبيان
                                                                            <svg width=""24"" height=""24"" viewBox=""0 0 24 24""
                                                                                fill=""none""
                                                                                xmlns=""http://www.w3.org/2000/svg"">
                                                                                <path
                                                                                    d=""M3.25 12c0 .373.166.72.323.98.17.28.397.57.647.853.5.567 1.154 1.176 1.789 1.727a44.307 44.307 0 0 0 2.487 2l.044.032.011.009.004.003a.75.75 0 0 0 .89-1.208l-.012-.01-.04-.029a30.003 30.003 0 0 1-.712-.544 42.678 42.678 0 0 1-1.689-1.385c-.615-.535-1.212-1.094-1.648-1.588a7.16 7.16 0 0 1-.08-.092H20a.75.75 0 0 0 0-1.5H5.266l.078-.09c.436-.493 1.033-1.052 1.648-1.587a42.788 42.788 0 0 1 2.4-1.93l.04-.029.013-.01a.75.75 0 1 0-.89-1.207l-.004.003-.011.009-.044.032-.162.122A46.335 46.335 0 0 0 6.009 8.44c-.635.55-1.288 1.16-1.79 1.727-.25.282-.477.572-.646.853-.156.259-.32.603-.322.974""
                                                                                    fill=""#fff"" />
                                                                            </svg>
                                                                        </a>
                                                                    </td>
                                                                </tr>
                                                            </tbody>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td style=""height: 80px;""></td>
                                </tr>
                                <tr>
                                    <td>
                                        <table  width=""100%"" align=""center"" border=""0"" cellspacing=""0""
                                            cellpadding=""0"">
                                            <tbody>
                                                <tr>
                                                    <td>
                                                        <table class=""col3_one"" width=""100%"" border=""0"" align=""right""
                                                            cellpadding=""0"" cellspacing=""0"">
                                                            <tbody>
                                                                <tr>
                                                                    <td>
                                                                        <h4
                                                                            style=""font-family: 'IBM Plex Sans Arabic', sans-serif; color: #fff; font-size: 16px; font-weight: 500; padding: 0 0 8px; border-bottom: solid 1px #ffffff4d;"">
                                                                            تواصل معنا</h4>
                                                                        <ul
                                                                            style=""list-style: none; padding: 0; margin: 0; display: flex ; gap: 8px;"">
                                                                            <li>
                                                                                <a href="""">
                                                                                    <svg width=""32"" height=""32""
                                                                                        viewBox=""0 0 32 32"" fill=""none""
                                                                                        xmlns=""http://www.w3.org/2000/svg"">
                                                                                        <path
                                                                                            d=""M4 .5h24A3.5 3.5 0 0 1 31.5 4v24a3.5 3.5 0 0 1-3.5 3.5H4A3.5 3.5 0 0 1 .5 28V4A3.5 3.5 0 0 1 4 .5z""
                                                                                            stroke=""#fff""
                                                                                            stroke-opacity="".3"" />
                                                                                        <path fill-rule=""evenodd""
                                                                                            clip-rule=""evenodd""
                                                                                            d=""M7.042 9.541a2.5 2.5 0 1 1 5 0 2.5 2.5 0 0 1-5 0zm2.5-1.25a1.25 1.25 0 1 0 0 2.5 1.25 1.25 0 0 0 0-2.5zM9.296 13.291h.491c.361 0 .692 0 .96.037.297.04.61.133.868.39.257.258.35.571.39.867.037.27.037.6.037.96v7.159c0 .36 0 .691-.036.96-.04.296-.134.61-.391.867-.258.258-.571.351-.867.391-.27.036-.6.036-.96.036h-.492c-.36 0-.691 0-.96-.036-.296-.04-.61-.133-.867-.391-.258-.258-.351-.57-.391-.867-.036-.269-.036-.6-.036-.96v-7.158c0-.36 0-.691.036-.96.04-.297.133-.61.39-.867.258-.258.572-.352.868-.391.269-.037.6-.037.96-.037zm-.943 1.311h.002l.008-.005a.59.59 0 0 1 .14-.03c.175-.024.42-.026.83-.026h.417c.41 0 .656.002.831.025a.588.588 0 0 1 .148.035l.002.001v.003c.002.001.003.004.005.008.007.018.02.059.03.14.024.175.026.42.026.83v7.083c0 .411-.002.656-.025.832a.585.585 0 0 1-.031.139l-.004.008-.001.002-.002.001a.585.585 0 0 1-.147.035c-.176.024-.421.025-.832.025h-.417c-.41 0-.655-.001-.83-.025a.586.586 0 0 1-.14-.03l-.008-.005h-.002l-.001-.003a.587.587 0 0 1-.035-.148c-.024-.175-.025-.42-.025-.83v-7.084c0-.41.001-.655.025-.83a.59.59 0 0 1 .035-.148v-.003zM15.546 13.291c.242 0 1.213 0 1.398.017.2.019.417.06.626.183.216.127.396.306.522.522l.01.018a3.99 3.99 0 0 1 2.312-.74c2.246 0 4.544 1.913 4.544 4.376v4.62c0 .361 0 .692-.037.961-.04.296-.134.61-.391.867-.258.257-.57.35-.867.39-.269.037-.6.037-.96.037h-.49c-.36 0-.692 0-.96-.037-.297-.04-.61-.133-.867-.39-.258-.258-.352-.571-.392-.867-.036-.27-.036-.6-.036-.96V18.5c0-.381-.282-.625-.551-.625-.431 0-.663.165-.822.43-.188.31-.293.802-.293 1.445v2.954c0 .36 0 .691-.036.96-.04.296-.134.61-.391.867-.258.258-.571.351-.867.391-.27.036-.6.036-.96.036h-.492c-.36 0-.691 0-.96-.036-.296-.04-.61-.133-.867-.391-.258-.258-.351-.57-.391-.867-.036-.269-.036-.6-.036-.96v-7.158c0-.36 0-.691.036-.96.04-.297.133-.61.39-.867.258-.258.572-.352.868-.391.269-.037.6-.037.96-.037zm.037 1.25c-.41 0-.655.002-.83.025-.057-.002-.173.032-.186.186-.024.176-.025.42-.025.831v7.083c0 .411.001.656.025.832.01.101.128.166.185.185.176.024.42.025.831.025H16c.41 0 .656-.001.831-.025.058-.014.175-.072.186-.185.023-.176.025-.421.025-.832V19.75c0-.738.114-1.496.472-2.09.386-.64 1.024-1.035 1.893-1.035 1.03 0 1.801.875 1.801 1.875v3.75c0 .41.002.655.025.831 0 .132.08.154.142.171a.267.267 0 0 1 .044.015c.175.023.42.025.831.025h.416c.41 0 .655-.002.83-.025.058-.022.177-.089.186-.186.024-.175.025-.42.025-.83l.002-4.584c0-1.68-1.642-3.125-3.295-3.125-.898 0-1.71.439-2.25 1.148a.625.625 0 0 1-1.122-.378c0-.275 0-.438-.012-.558-.007-.127-.136-.187-.2-.2a6.947 6.947 0 0 0-.558-.013h-.689z""
                                                                                            fill=""#fff"" />
                                                                                    </svg>
                                                                                </a>
                                                                            </li>
                                                                            <li>
                                                                                <a href="""">
                                                                                    <svg width=""32"" height=""32""
                                                                                        viewBox=""0 0 32 32"" fill=""none""
                                                                                        xmlns=""http://www.w3.org/2000/svg"">
                                                                                        <path
                                                                                            d=""M4 .5h24A3.5 3.5 0 0 1 31.5 4v24a3.5 3.5 0 0 1-3.5 3.5H4A3.5 3.5 0 0 1 .5 28V4A3.5 3.5 0 0 1 4 .5z""
                                                                                            stroke=""#fff""
                                                                                            stroke-opacity="".3"" />
                                                                                        <path fill-rule=""evenodd""
                                                                                            clip-rule=""evenodd""
                                                                                            d=""M7.944 8.215a.625.625 0 0 1 .556-.34h4.167c.2 0 .389.096.506.26l4.114 5.694 5.771-5.77a.625.625 0 1 1 .884.883l-5.914 5.914 5.979 8.278a.625.625 0 0 1-.507.991h-4.167c-.2 0-.389-.096-.506-.26l-4.114-5.694-5.771 5.77a.625.625 0 1 1-.884-.883l5.914-5.914-5.979-8.278a.625.625 0 0 1-.05-.65zm1.778.91 9.93 13.75h2.626l-9.93-13.75H9.721z""
                                                                                            fill=""#fff"" />
                                                                                    </svg>
                                                                                </a>
                                                                            </li>
                                                                            <li>
                                                                                <a href="""">
                                                                                    <svg width=""32"" height=""32""
                                                                                        viewBox=""0 0 32 32"" fill=""none""
                                                                                        xmlns=""http://www.w3.org/2000/svg"">
                                                                                        <path
                                                                                            d=""M4 .5h24A3.5 3.5 0 0 1 31.5 4v24a3.5 3.5 0 0 1-3.5 3.5H4A3.5 3.5 0 0 1 .5 28V4A3.5 3.5 0 0 1 4 .5z""
                                                                                            stroke=""#fff""
                                                                                            stroke-opacity="".3"" />
                                                                                        <path fill-rule=""evenodd""
                                                                                            clip-rule=""evenodd""
                                                                                            d=""M10.854 12.187a5.145 5.145 0 0 1 10.291 0c0 1.428.03 2.525.207 3.418.272-.848.909-1.69 1.736-2.54a.625.625 0 0 1 .897.87c-1.19 1.224-1.586 2.061-1.52 2.686.064.6.596 1.307 2.167 2.163a.625.625 0 0 1 .298.735.624.624 0 0 1-.445.79c-.914.23-1.344.43-1.62.704-.275.276-.475.706-.703 1.62a.625.625 0 0 1-.607.473c-1.47 0-2.284.41-2.97.833-.092.056-.184.116-.279.177-.61.391-1.313.842-2.306.842-.993 0-1.697-.45-2.307-.842l-.278-.177c-.687-.422-1.5-.833-2.97-.833a.625.625 0 0 1-.607-.473c-.229-.914-.429-1.344-.704-1.62-.275-.275-.705-.475-1.62-.703a.625.625 0 0 1-.445-.791.625.625 0 0 1 .298-.735c1.572-.856 2.103-1.563 2.167-2.163.067-.625-.33-1.461-1.52-2.685a.625.625 0 0 1 .897-.872c.828.852 1.465 1.693 1.737 2.54.177-.892.206-1.99.206-3.417zM16 8.29a3.895 3.895 0 0 0-3.896 3.896c0 1.953-.04 3.568-.6 4.892-.43 1.02-1.145 1.823-2.253 2.508.29.146.545.32.767.543.444.444.7 1.02.91 1.74 1.48.084 2.402.55 3.142 1.005.118.072.227.141.33.206.617.389.995.627 1.6.627.604 0 .982-.238 1.6-.627.102-.065.211-.134.33-.206.74-.456 1.661-.921 3.142-1.005.209-.72.465-1.296.91-1.74.221-.222.477-.397.766-.543-1.107-.685-1.822-1.488-2.253-2.508-.56-1.324-.6-2.94-.6-4.892A3.895 3.895 0 0 0 16 8.29z""
                                                                                            fill=""#fff"" />
                                                                                    </svg>
                                                                                </a>
                                                                            </li>
                                                                        </ul>
                                                                    </td>
                                                                </tr>
                                                            </tbody>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td style=""height: 80px;""></td>
                                </tr>
                                <tr>
                                    <td>
                                        <table width=""100%"" align=""center"" border=""0"" cellspacing=""0""
                                            cellpadding=""0"">
                                            <tbody>
                                                <tr>
                                                    <td>
                                                        <table class=""col3_one"" width=""100%"" border=""0"" align=""right""
                                                            cellpadding=""0"" cellspacing=""0"">
                                                            <tbody>
                                                                <tr>
                                                                    <td>
                                                                        <div
                                                                            style=""display: flex; justify-content: space-between;"">
                                                                            <div>
                                                                                <h5
                                                                                    style=""font-family: 'IBM Plex Sans Arabic', sans-serif;font-size: 14px; font-weight: 600; color: #fff; margin-bottom: 8px; margin-top: 0;"">
                                                                                    جميع الحقوق محفوظة للهيئة العامة للمعارض
                                                                                    والمؤتمرات © 2025</h5>
                                                                              
                                                                            </div>
                                                                            <div>
                                                                                <img style=""width: 106px; height: 34.9px;""
                                                                                    src='{{DIGITAL_IMG}}' alt="""">
                                                                            </div>
                                                                        </div>
                                                                    </td>
                                                                </tr>
                                                            </tbody>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </td>
                </tr>
                <!-- END Page Content -->
            </tbody>
        </table>
        <!-- End Verify Email Page -->
    </div>
</body>

</html>
";
        return html.Replace("{{ADDRESS_AR}}", WebUtility.HtmlEncode(survey.Address_Ar))
            .Replace("{{ADDRESS_EN}}", WebUtility.HtmlEncode(survey.Address_En))
            .Replace("{{DESCRIPTION_EN}}", WebUtility.HtmlEncode(survey.Description_En))
            .Replace("{{DESCRIPTION_AR}}", WebUtility.HtmlEncode(survey.Description_Ar))
            .Replace("{{URL}}", string.IsNullOrWhiteSpace(url) ? "#" : url)
            .Replace("{{HEADER_IMG}}", $"{BaseUrl}/wwwroot/Images/header.jpg")
            .Replace("{{DIGITAL_IMG}}", $"{BaseUrl}/wwwroot/Images/digital.png");
    }

    public static string BuildNotificationEmailTemplateForExternal(
        ApplicationInboxRequest request,
        string? applicantNameAr = null,
        string? applicantNameEn = null
    )
    {
        string arabicSection = "";
        string englishSection = "";

        // Scenario 6: CapabilitiesHeadquarter partner notification
        if (request.EntityTypeId == (int)EntityTypesEnum.CapabilitiesHeadquarter)
        {
            arabicSection =
                $@"
                <p>شريكنا العزيز، لديكم طلب استضافة جديد</p>
                <p>رقم الطلب: <b>{request.ApplicationNumber}</b></p>
                <p>مرحباً {applicantNameAr}</p>
                <p>
                    لقد تم اختيار <b>{request.HostPlaceAr}</b> من قبل <b>{request.EntityAr}</b> لإقامة الفعالية <b>{request.NameAr}</b> في تاريخ <b>{request.IssueDateGregorian?.ToString("dd/MM/yyyy")}</b>.
                    الرجاء تسجيل الدخول إلى البوابة من خلال الرابط التالي للتأكيد على الحجز:
                    <br/>
                    <a href='https://www.scega.gov.sa/' style='color: #1b8354; font-weight: bold; text-decoration: underline;'>https://www.scega.gov.sa/</a>
                </p>
                <p>
                    علماً بأن المدة المتاحة لتأكيد الحجز هي 24 ساعة، وفي حال عدم الرد سيعتبر الطلب مرفوضاً آلياً.
                </p>
                <p>رقم الطلب: <b>{request.ApplicationNumber}</b></p>
                <p>
                    ولمزيد من المعلومات نرحب بتواصلكم مع فريقنا عبر وسائل التواصل المتاحة أو من خلال الدخول للبوابة الإلكترونية.
                </p>
                <p>تحياتنا،<br/>الهيئة العامة للمعارض والمؤتمرات</p>";

            englishSection =
                $@"
                <p>Dear Partner, you have a new hosting request</p>
                <p>Request Number: <b>{request.ApplicationNumber}</b></p>
                <p>Dear {applicantNameEn},</p>
                <p>
                    <b>{request.HostPlaceEn}</b> has been selected by <b>{request.EntityEn}</b> to host the event <b>{request.NameEn}</b> on <b>{request.IssueDateGregorian?.ToString("dd/MM/yyyy")}</b>.
                    Please log in to the portal via the following link to confirm the booking:
                    <br/>
                    <a href='https://www.scega.gov.sa/' style='color: #1b8354; font-weight: bold; text-decoration: underline;'>https://www.scega.gov.sa/</a>
                </p>
                <p>
                    Please note that the time available to confirm the booking is 24 hours. In case of no response, the request will be automatically considered rejected.
                </p>
                <p>Request Number: <b>{request.ApplicationNumber}</b></p>
                <p>
                    For more information, we welcome your contact with our team through the available contact channels or by logging into the electronic portal.
                </p>
                <p>Best Regards,<br/>Saudi Exhibition and Convention General Authority</p>";
        }
        else
        {
            // Scenario 1-5: Applicant notifications
            switch (request.FKStatusId)
            {
                case (int)ApplicationStatusEnum.UnderProcessing:
                case (int)ApplicationStatusEnum.PendingRequestSelection:
                    arabicSection =
                        $@"
                        <p>مرحباً {applicantNameAr}</p>
                        <p>
                            شكراً لكم، تم إرسال الطلب بنجاح إلى <b>{request.HostPlaceAr}</b>. وفي حال التأكيد على الحجز من قبله سيتم دراسة الطلب من قبل الهيئة وفي حال الموافقة سيتم إشعاركم بفاتورة المستحقات المالية لإصدار الترخيص النهائي.
                        </p>
                        <p>رقم الطلب: <b>{request.ApplicationNumber}</b></p>
                        <p>
                            ولمزيد من المعلومات نرحب بتواصلكم مع فريقنا عبر وسائل التواصل المتاحة أو من خلال الدخول للبوابة الإلكترونية.
                        </p>
                        <p>تحياتنا،<br/>الهيئة العامة للمعارض والمؤتمرات</p>";

                    englishSection =
                        $@"
                        <p>Dear {applicantNameEn},</p>
                        <p>
                            Thank you, your application has been successfully sent to <b>{request.HostPlaceEn}</b>. Upon booking confirmation from their side, the application will be reviewed by the Authority. If approved, you will be notified of the invoice for financial dues to issue the final license.
                        </p>
                        <p>Request Number: <b>{request.ApplicationNumber}</b></p>
                        <p>
                            For more information, we welcome your contact with our team through the available contact channels or by logging into the electronic portal.
                        </p>
                        <p>Best Regards,<br/>Saudi Exhibition and Convention General Authority</p>";
                    break;

                case (int)ApplicationStatusEnum.RequestRejected:
                    arabicSection =
                        $@"
                        <p>مرحباً {applicantNameAr}</p>
                        <p>
                            نعتذر عن عدم الموافقة على طلب إقامة <b>{request.NameAr}</b> (رقم الطلب: <b>{request.ApplicationNumber}</b>).
                        </p>
                        <p>
                            ولمزيد من المعلومات نرحب بتواصلكم مع فريقنا عبر وسائل التواصل المتاحة أو من خلال الدخول للبوابة الإلكترونية.
                        </p>
                        <p>تحياتنا،<br/>الهيئة العامة للمعارض والمؤتمرات</p>";

                    englishSection =
                        $@"
                        <p>Dear {applicantNameEn},</p>
                        <p>
                            We regret to inform you that your request to host the event <b>{request.NameEn}</b> (Request Number: <b>{request.ApplicationNumber}</b>) has not been approved.
                        </p>
                        <p>
                            For more information, we welcome your contact with our team through the available contact channels or by logging into the electronic portal.
                        </p>
                        <p>Best Regards,<br/>Saudi Exhibition and Convention General Authority</p>";
                    break;

                case (int)ApplicationStatusEnum.PendingInvoicePayment:
                    arabicSection =
                        $@"
                        <p>مرحباً {applicantNameAr}</p>
                        <p>
                            تمت الموافقة على طلب إقامة <b>{request.NameAr}</b> (رقم الطلب: <b>{request.ApplicationNumber}</b>).
                            سيتم إرسال بيانات السداد.
                        </p>
                        <p>
                            ولمزيد من المعلومات نرحب بتواصلكم مع فريقنا عبر وسائل التواصل المتاحة أو من خلال الدخول للبوابة الإلكترونية.
                        </p>
                        <p>تحياتنا،<br/>الهيئة العامة للمعارض والمؤتمرات</p>";

                    englishSection =
                        $@"
                        <p>Dear {applicantNameEn},</p>
                        <p>
                            Your request to host the event <b>{request.NameEn}</b> (Request Number: <b>{request.ApplicationNumber}</b>) has been approved.
                            Payment details will be sent to you shortly.
                        </p>
                        <p>
                            For more information, we welcome your contact with our team through the available contact channels or by logging into the electronic portal.
                        </p>
                        <p>Best Regards,<br/>Saudi Exhibition and Convention General Authority</p>";
                    break;

                case (int)ApplicationStatusEnum.AwaitingLicensingOfficialToReviewCivilDefenseRequirements:
                    arabicSection =
                        $@"
                        <p>مرحباً {applicantNameAr}</p>
                        <p>
                            نهنئكم بإصدار الترخيص المشروط <b>{request.NameAr}</b> للطلب رقم: <b>{request.ApplicationNumber}</b>.
                        </p>
                        <p>رقم الترخيص الصادر: <b>{request.ApplicationNumber}</b></p>
                        <p>
                            مرفق نسخة الترخيص وبإمكانكم تحميله أيضاً من خلال صندوق الطلبات في البوابة الإلكترونية.
                        </p>
                        <p>
                            الترخيص النهائي سيتم إصداره بعد تحقيق شروط الطلب (متطلبات الدفاع المدني).
                        </p>
                        <p>
                            ولمزيد من المعلومات نرحب بتواصلكم مع فريقنا عبر وسائل التواصل المتاحة أو من خلال الدخول للبوابة الإلكترونية.
                        </p>
                        <p>تحياتنا،<br/>الهيئة العامة للمعارض والمؤتمرات</p>";

                    englishSection =
                        $@"
                        <p>Dear {applicantNameEn},</p>
                        <p>
                            Congratulations on the issuance of the conditional license for <b>{request.NameEn}</b> (Request Number: <b>{request.ApplicationNumber}</b>).
                        </p>
                        <p>Issued License Number: <b>{request.ApplicationNumber}</b></p>
                        <p>
                            A copy of the license is attached, and you can also download it from the request box on the electronic portal.
                        </p>
                        <p>
                            The final license will be issued after fulfilling the request conditions (Civil Defense requirements).
                        </p>
                        <p>
                            For more information, we welcome your contact with our team through the available contact channels or by logging into the electronic portal.
                        </p>
                        <p>Best Regards,<br/>Saudi Exhibition and Convention General Authority</p>";
                    break;

                case (int)ApplicationStatusEnum.LicenseIssued:
                    arabicSection =
                        $@"
                        <p>مرحباً {applicantNameAr}</p>
                        <p>
                            نهنئكم بإصدار الترخيص النهائي <b>{request.NameAr}</b> للطلب رقم: <b>{request.ApplicationNumber}</b>.
                        </p>
                        <p>رقم الترخيص الصادر: <b>{(request.LicenceNumber > 0 ? request.LicenceNumber.ToString() : "------")}</b></p>
                        <p>
                            مرفق نسخة الترخيص وبإمكانكم تحميله أيضاً من خلال صندوق الطلبات في البوابة الإلكترونية.
                        </p>
                        <p>
                            ولمزيد من المعلومات نرحب بتواصلكم مع فريقنا عبر وسائل التواصل المتاحة أو من خلال الدخول للبوابة الإلكترونية.
                        </p>
                        <p>تحياتنا،<br/>الهيئة العامة للمعارض والمؤتمرات</p>";

                    englishSection =
                        $@"
                        <p>Dear {applicantNameEn},</p>
                        <p>
                            Congratulations on the issuance of the final license for <b>{request.NameEn}</b> (Request Number: <b>{request.ApplicationNumber}</b>).
                        </p>
                        <p>Issued License Number: <b>{(request.LicenceNumber > 0 ? request.LicenceNumber.ToString() : "------")}</b></p>
                        <p>
                            A copy of the license is attached, and you can also download it from the request box on the electronic portal.
                        </p>
                        <p>
                            For more information, we welcome your contact with our team through the available contact channels or by logging into the electronic portal.
                        </p>
                        <p>Best Regards,<br/>Saudi Exhibition and Convention General Authority</p>";
                    break;

                default:
                    return $@"
                        <html>
                        <body style='font-family: Arial, sans-serif; line-height:1.6;'>
                            <div style='direction: rtl; text-align: right;'>
                                <p>
                                    تم استلام طلب خاص بترخيص <b>{request.ServiceNameAr}</b>.
                                </p>
                                <p>
                                    رقم الطلب: <b>{request.ApplicationNumber}</b>
                                </p>
                                <p>
                                    الحالة الحالية: <b>{request.StatusNameAr}</b>
                                </p>
                            </div>
                            <hr/>
                            <div style='direction: ltr; text-align: left;'>
                                <p>
                                    Request for License of <b>{request.ServiceNameEn}</b> has been received.
                                </p>
                                <p>
                                    Request Number: <b>{request.ApplicationNumber}</b>
                                </p>
                                <p>
                                    Current Status: <b>{request.StatusNameEn}</b>
                                </p>
                            </div>
                        </body>
                        </html>";
            }
        }

        string html =
            $@"
            <html>
            <body style='font-family: Arial, sans-serif; line-height:1.6;'>
                <div style='direction: rtl; text-align: right;'>
                    {arabicSection}
                </div>
                <hr/>
                <div style='direction: ltr; text-align: left;'>
                    {englishSection}
                </div>
            </body>
            </html>";

        return html;
    }

    public static string BuildNotificationEmailTemplateForInternal(
        ApplicationInboxRequest request,
        string? applicantNameAr = null,
        string? applicantNameEn = null
    )
    {
        string arabicSection = "";
        string englishSection = "";
        // Scenario 1-5: Applicant notifications
        switch (request.FKStatusId)
        {
            case (int)ApplicationStatusEnum.UnderProcessing:
            case (int)ApplicationStatusEnum.PendingRequestSelection:
                arabicSection =
                    $@"
                        <p>مرحباً </p>
                        <p>
                           يوجد طلب تسجيل بحاجة لدراسة  
                        </p>
                        <p>رقم الطلب: <b>{request.ApplicationNumber}</b></p>
                        <p> للمستخدم: <b>{applicantNameAr}</b></p>";

                englishSection =
                    $@"
                        <p>Hello</p>
                        <p>
                            There is a registration request that needs to be reviewed.
                        </p>
                        <p>Request Number: <b>{request.ApplicationNumber}</b></p>
                        <p>For user: <b>{applicantNameEn}</b></p>
";
                break;

            default:
                return $@"
                        <html>
                        <body style='font-family: Arial, sans-serif; line-height:1.6;'>
                            <div style='direction: rtl; text-align: right;'>
                                <p>
                                    تم استلام طلب خاص بترخيص <b>{request.ServiceNameAr}</b>.
                                </p>
                                <p>
                                    رقم الطلب: <b>{request.ApplicationNumber}</b>
                                </p>
                                <p>
                                    الحالة الحالية: <b>{request.StatusNameAr}</b>
                                </p>
                            </div>
                            <hr/>
                            <div style='direction: ltr; text-align: left;'>
                                <p>
                                    Request for License of <b>{request.ServiceNameEn}</b> has been received.
                                </p>
                                <p>
                                    Request Number: <b>{request.ApplicationNumber}</b>
                                </p>
                                <p>
                                    Current Status: <b>{request.StatusNameEn}</b>
                                </p>
                            </div>
                        </body>
                        </html>";
        }

        string html =
            $@"
            <html>
            <body style='font-family: Arial, sans-serif; line-height:1.6;'>
                <div style='direction: rtl; text-align: right;'>
                    {arabicSection}
                </div>
                <hr/>
                <div style='direction: ltr; text-align: left;'>
                    {englishSection}
                </div>
            </body>
            </html>";

        return html;
    }
}
