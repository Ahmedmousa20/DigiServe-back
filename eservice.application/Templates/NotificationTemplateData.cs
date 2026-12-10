using core.Entities.Payments;
using core.Entities.services;
using static core.Enum.Enum;

namespace services.Templates;

/// <summary>
/// Auto-generated notification email templates from SCEGA Excel specification.
/// Placeholders: ##RN## ##REASONS## ##BILL_NUM## ##AMOUNT## ##EXPIRY## ##LIC_NUM## ##START_DATE## ##END_DATE## ##CITY## ##HOST## ##STATUS## ##SERVICE_EN##
/// </summary>
public static class NotificationTemplateData
{
    public record TemplateEntry(string SubjectAr, string BodyAr, string SubjectEn, string BodyEn);

    private static readonly Dictionary<NotificationTemplateType, TemplateEntry> _templates = new()
    {
        // Row 2: License Update/Cancel Notify Customer - Request is Rejected
        [NotificationTemplateType.LicenseUpdateCancelRejected] = new(
            @"رفض الطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونعتذر لكم عن قبول طلبكم رقم ##RN##، <br> اسباب الرفض: ##REASONS##        <br> يمكن متابعة أسباب الرفض وذلك بالدخول على البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ومن ثم الدخول على (مهماتي) في صفحة (مساحة عمل المستخدم)، ثم الضغط على رقم الطلب والاطلاع على التعليقات. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request rejected ##RN##",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Sorry, your request number ##RN## was rejected. <br> Rejection reasons: ##REASONS##        <br>  To know more, please click on the request number and read the comments. For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA ."
        ),
        // Row 3: Notify Customer - Activation
        [NotificationTemplateType.AccountActivation] = new(
            @"نجاح عملية تفعيل الطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بنجاح عملية تفعيل الطلب رقم ##RN##. <br> ملاحظة هامة: نأمل منكم إتمام عملية التسجيل وذلك بتحديث البيانات ودفع المقابل المالي لتحديث البيانات، حتى يتاح لكم التقديم على التراخيص وفقًا لنوع الحساب الخاص بكم. <br> لمزيد من المعلومات: https://goo.gl/mQ2uPp <br>  للاستفسار والإبلاغ عن الفعاليات الغير مرخصة، يُرجى التواصل عبر البريد الإلكتروني التالي: info@scega.gov.sa <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Activation is successful for request number ##RN##.",
            @"Greetings Dear Costumer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your application activation process, has been successful for application##RN## For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 4: Notify Customer - After Event End Date by Five Days
        [NotificationTemplateType.AfterEventEndDateFiveDays] = new(
            @"تقرير تأكيد إقامة الفعالية للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بضرورة تعبئة نموذج تقرير تأكيد الفعالية المرفق للفعالية رقم ##RN##، علمًا بأن آخر موعد لتعبئة التقرير بعد خمسة أيام عمل بدءًا من اليوم. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Reminder: Confirm Event Report of the held Event request number ##RN##",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly remember that you must fill out the attached (Confirm Event Report) for event number##RN##، . Please Note the deadline of filling the Confirm Event Report is after 5 Business days from today. For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 5: Notify Customer - Approved
        [NotificationTemplateType.DataUpdateApproved] = new(
            @"حالة الطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمُا بنجاح عملية تحديث البيانات للحساب الخاص بكم للطلب رقم ##RN##. يمكنكم الأن التقديم على التراخيص المناسبة لنوع الحساب الخاص بكم. <br> لمتابعة حالة الطلب يُرجى قراءة التعليمات الموجودة على الرابط التالي: https://goo.gl/mQ2uPp <br>  للاستفسار والإبلاغ عن الفعاليات الغير مرخصة، يُرجى التواصل عبر البريد الإلكتروني التالي: info@scega.gov.sa <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request Status for Request number ##RN##",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your data update request has been successfully completed for application number##RN## For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 6: Notify Customer - Before Event Start Date By 90 Days
        [NotificationTemplateType.BeforeEventStartDate90Days] = new(
            @"تنبيه لتقديم طلب علي رخصة نهائية للفعالية ##RN##",
            @"<div dir=""RTL"">  :من فضلك قدم طلب علي الرخصة النهائية للفعالية <br> ##RN## <br> <br> رقم الطلب <br> ##RN## <br> <br> تاريخ بداية الفعالية <br> ##START_DATE## <br> <br> تاريخ نهاية الفعالية <br> ##END_DATE## <br> </div>",
            @"Reminder to Require Final License for Event ##RN##",
            @"Kindly require Final License for event: <br> ##RN## <br> <br> Request Number <br> ##RN## <br> <br> Fair Start Date <br> ##START_DATE## <br> <br> Fair End Date <br> ##END_DATE## <br>"
        ),
        // Row 7: Notify Customer - Bill Generated
        [NotificationTemplateType.BillGenerated] = new(
            @"فاتورة سداد للطلب رقم ##RN##",
            @"<div dir=""RTL""> السادة الكرام <br> تحية طيبة وبعد... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، <br> ونود أن نحيطكم علمُا بصدور فاتورة سداد المقابل المالي للطلب رقم ##RN## والمستحقة لصالح الخدمات الالكترونية للهيئة العامة للمعارض والمؤتمرات، ويتم دفع الفاتورة من خلال نظام سداد عبر أجهزة الصراف الالي او الهاتف المصرفي او الخدمات الالكترونية للبنوك السعودية. سيتم تفعيل رقم الفاتورة ادناه خلال 10 دقائق. <br> <br> رقم الفاتورة: ##BILL_NUM## <br> المقابل المالي للخدمة: ##AMOUNT## ر.س، <br> الجهة المستفيدة: الهيئة العامة للمعارض والمؤتمرات <br> رمز الجهة: (185) <br> تاريخ انتهاء الفاتورة: ##EXPIRY## <br>  نرجو العلم انه في حالة الدفع المقابل المالي لتحديث بيانات تسجيل الحساب, النظام لا يرسل اي ترخيص او مستندات. وفي حالة السداد للحصول علي ترخيص فعالية بعد تقديم طلب الترخيص, فالترخيص يصل بعد عملية السداد خلال 15 دقيقة عبر بريدكم الالكتروني. <br> ايضا يرجي العلم انه في حال عدم السداد خلال الفترة المحددة 7 ايام فيجب مراسلة الهيئة عبر البريد الالكتروني ادناه وطلب اصدار فاتورة جديدة مع بيان أسباب عدم السداد خلال الفترة النظامية وذلك تجنبا لإلغاء الطلب. <br> للمزيد من المعلومات, يمكنكم مراسلتنا علي info@scega.gov.sa <br> <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات",
            @"SADAAD Invoice for application number ##RN##.",
            @"Dear Customer <br> We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). <br> We would like to inform you that a new invoice number concerning application No. ##RN## to be repaid through SADAD payment system , and we hope that you pay to complete registration or license procedures on the website of (SCEGA). Below SADAD invoice number will be activated in 10 minutes. <br> Bill number: ##BILL_NUM## <br> Amount: ##AMOUNT## <br> Beneficiary: (Saudi Convention & Exhibition General Authority) <br> Code: (185) <br> Invoice Expiry Date: ##EXPIRY## <br> Please note that if payment is for activating account, no document or license is delivered.If payment is for license request, fair license document shall be delivered to your registered mail in a matter of 15 minutes after SADAD payment. <br> Also note that SADAD Invoice validity is 7 Days and in case you did not pay on time, you shall send mail to SCEGA mail below to request a new invoice stating the reasons to avoid request cancellation. <br> For more information, please contact us through (info@scega.gov.sa) <br> Thank you for your cooperation <br> SCEGA"
        ),
        // Row 8: Notify Customer - Blocked
        [NotificationTemplateType.AccountBlocked] = new(
            @"اشعار بحظر الحساب للعميل رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأنه قد تم تعليق الحساب الخاص بكم رقم ##RN## . <br> الاسباب : ##REASONS## <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Your account number ##RN## is suspended",
            @"Greetings <br> Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your account ##RN## has been suspended. <br> Reasons : ##REASONS## <br> To know why, please contact (info@scega.gov.sa) <br> For more information, please contact us through (info@scega.gov.sa) <br> Thank you for your cooperation <br> SCEGA"
        ),
        // Row 9: Notify customer - Cancel/Update - Cancel
        [NotificationTemplateType.CancelUpdateCancel] = new(
            @"إلغاء الطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمُا بأنه تم انشاء طلب الإلغاء للفعالية برقم ##RN## وسيتم اشعاركم فور الغاء الفعالية من خلال النظام الالكتروني ولكم تحياتنا <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Cancel License number ##RN## Successfully",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your cancel request ##RN## has been created successfully, And you will be notified immediately after the cancellation process through the electronic system. For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 10: Notify Customer - Civil Defence License Attached #
        [NotificationTemplateType.CivilDefenseLicenseAttached] = new(
            @"تعبئة نموذج الدفاع المدنى للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بضرورة تعبئة نموذج الدفاع المدني المرفق للطلب رقم ##RN##. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Civil Defence License Attached for request number ##RN##",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly remember that you must fill out the attached Civil Defense form for application number##RN## For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 11: Notify Customer - Civil Defense Notification (Before Event Start Date By 10 Days)
        [NotificationTemplateType.CivilDefenseBeforeStartDate10Days] = new(
            @"إرفاق شهادة الدفاع المدني للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بضرورة إرفاق شهادة الدفاع المدني قبل موعد بدء الفعالية بعشرة أيام عمل للطلب رقم ##RN##. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Civil Defense Notification (Before Event Start Date By 10 Days) for request number ##RN##",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that you must submit the Civil Defense certificate, 10 Business days before the event start date, for application number ##RN## For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 12: Notify Customer - Conferences License Request Final Approval Rejected by Licensing Official
        [NotificationTemplateType.ConferenceFinalApprovalRejectedByLicensingOfficial] = new(
            @"رفض الموافقة النهائية للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمُا بـأن مسؤول التراخيص قد رفض طلبكم رقم ##RN## للحصول على الموافقة النهائية لخدمة المؤتمرات، ولمعرفة سبب الرفض، ُرجى الدخول على البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ومن ثم الدخول على (مهماتي) في صفحة (مساحة عمل المستخدم) والضغط على رقم الطلب والاطلاع على التعليقات. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Conferences License Request Final Approval Rejected by Licensing Official for request number ##RN##",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly be informed that the Licensing official has rejected your request ##RN## for final approval for the conference services, to find out the reason for the rejection, please click on the request number and see the comments. For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 13: Notify Customer - Conferences License Request Final Approval Rejected by Operation Manager
        [NotificationTemplateType.ConferenceFinalApprovalRejectedByOperationManager] = new(
            @"رفض الموافقة النهائية للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمُا بـأن مسؤول التراخيص قد رفض طلبكم رقم ##RN## للحصول على الموافقة النهائية لخدمة المؤتمرات، ولمعرفة سبب الرفض، ُرجى الدخول على البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ومن ثم الدخول على (مهماتي) في صفحة (مساحة عمل المستخدم) والضغط على رقم الطلب والاطلاع على التعليقات. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Conferences License Request Final Approval Rejected by Operation Manager for request number: ##RN##",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly be informed that the Licensing official has rejected your request ##RN## for final approval for the conference services, to find out the reason for the rejection, please click on the request number and see the comments. For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 14: Notify Customer - Confirm Confirm Event Report Submission
        [NotificationTemplateType.ConfirmEventReportSubmission] = new(
            @"تقرير تأكيد إقامة الفعالية للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمُا بنجاح عملية تعبئة تقرير تأكيد إقامة الفاعلية الخاصة بكم للطلب رقم ##RN##. <br> للاستفسار والإبلاغ عن الفعاليات الغير مرخصة، يُرجى التواصل عبر البريد الإلكتروني التالي: info@scega.gov.sa <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Confirm Event Report is Filled Successfully for request number ##RN##",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly be informed that you have successfully submitted the Confirm Event Report for your event, for application number ##RN## For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 15: Notify Customer - Confirm Post Event Report Submitted
        [NotificationTemplateType.PostEventReportSubmitted] = new(
            @"استبيان مابعد الفعالية للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمُا بنجاح عملية تعبئة نموذج استبيان ما بعد الفعالية للطلب رقم ##RN##. <br> للاستفسار والإبلاغ عن الفعاليات الغير مرخصة، يُرجى التواصل عبر البريد الإلكتروني التالي: info@scega.gov.sa <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Post Event Report is Filled Successfully for request number ##RN##",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly be informed that you have successfully submitted the Post Event Report for your event, for application number ##RN## For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 16: Notify Customer - Decision
        [NotificationTemplateType.ReturnedForModificationDecision] = new(
            @"إعادة الطلب رقم ##RN## للتعديل",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأنه تم إعادة الطلب رقم ##RN## للتعديل. لمعرفة أسباب التعديل، يُرجى الدخول على البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ومن ثم الدخول على (مهماتي) في صفحة (مساحة عمل المستخدم)، ثم الضغط على رقم الطلب والاطلاع على التعليقات. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Your request number ##RN## has been returned to you",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly be informed that your request number ##RN## has been returned for you for update, to find out why, please login to SCEGA website then navigate to MY tasks tab and click on the request number and see the comments For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 17: Notify Customer - Event Report is Closed Successfully
        [NotificationTemplateType.EventReportClosedSuccessfully] = new(
            @"الموافقة على تقرير تأكيد إقامة الفعالية رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمُا بالموافقة على تقرير تأكيد إقامة الفاعلية رقم ##RN##. <br> للاستفسار والإبلاغ عن الفعاليات الغير مرخصة، يُرجى التواصل عبر البريد الإلكتروني التالي: info@scega.gov.sa <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"##SERVICE_EN## Status",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly be informed that your Confirm Event Report has been approved for your event number ##RN## For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 18: Notify Customer - Event Report Updated Successfully
        [NotificationTemplateType.EventReportUpdatedSuccessfully] = new(
            @"نجاح التعديل على تقرير تأكيد إقامة الفعالية رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمُا بنجاح عملية تعديل تقرير تأكيد إقامة الفاعلية رقم ##RN##. <br> للاستفسار والإبلاغ عن الفعاليات الغير مرخصة، يُرجى التواصل عبر البريد الإلكتروني التالي: info@scega.gov.sa <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Event Report Updated Successfully",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly be informed that you have successfully edited the Confirm Event Report for your event number##RN## . For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 19: Notify Customer - Fees Paid
        [NotificationTemplateType.FeesPaid] = new(
            @"تم دفع المقابل المالي للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمُا بنجاح عملية تسديد المقابل المالي للطلب رقم ##RN##. <br>  للاستفسار والإبلاغ عن الفعاليات الغير مرخصة، يُرجى التواصل عبر البريد الإلكتروني التالي: info@scega.gov.sa <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Fees Paid",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly be informed that the application fees were paid successfully for request number ##RN## . For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 20: Notify Customer - Fill in Post Event Report
        [NotificationTemplateType.FillPostEventReport] = new(
            @"استبيان مابعد الفعالية رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونتقدم لكم بخالص التهنئة على إقامة الفعالية رقم ##RN##، ونحيطكم علمًا بأنه يتوجب عليكم الدخول للبوابة لتعبئة نموذج استبيان ما بعد الفعالية وذلك بعد الانتهاء من الفعالية. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Post Event Report Status for request number ##RN##",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to congratulate you on organizing your event number ##RN## successfully. Kindly be informed that you must fill out the Post Event Questionnaire through SCEGA portal For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 21: Notify Customer - Fill in the Confirm Event Report
        [NotificationTemplateType.FillConfirmEventReport] = new(
            @"تقرير تأكيد إقامة الفعالية رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونتقدم لكم بخالص التهنئة على إقامة الفعالية رقم ##RN##، ونحيطكم علمًا بأنه يتوجب عليكم الدخول للبوابة لتعبئة تقرير تأكيد إقامة الفعالية وذلك بعد الانتهاء من الفعالية. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Confirm Event Report of the held Event",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to congratulate you on organizing your event number ##RN## successfully. Kindly be informed that you must fill out the Confirm Event Report through SCEGA web portal. For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 22: Notify Customer - Final Approval License is Ready
        [NotificationTemplateType.FinalApprovalLicenseReady] = new(
            @"الموافقة على الترخيص النهائي للفعالية رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمُا بأنه قد تمت الموافقة على طلبكم للحصول على الترخيص النهائي للفعالية رقم ##RN##. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Final Approval License is Ready for request number ##RN##",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your request for a Final License has been approved for event number ##RN## For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 23: Notify Customer - Final Approval Request is Closed as Rejected
        [NotificationTemplateType.FinalApprovalRejected] = new(
            @"رفض الترخيص النهائي للفعالية رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمُا بأنه قد تم رفض طلبكم للحصول على الترخيص النهائي للفعالية رقم ##RN##. لمعرفة أسباب الرفض، يُرجى الدخول على البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ومن ثم الدخول على (مهماتي) في صفحة (مساحة عمل المستخدم)، ثم الضغط على رقم الطلب والاطلاع على التعليقات. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request number ##RN## is Rejected",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your request for a Final License for event number ##RN## has been rejected, to know why, please click on the request number and read the comments For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 24: Notify Customer - Final Approval Request is Created Successfully
        [NotificationTemplateType.FinalApprovalRequestCreated] = new(
            @"إنشاء طلب الموافقة النهائية للفعالية رقم ##RN##",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمُا بأنه قد تم إنشاء طلبكم للحصول على الترخيص النهائي للفعالية رقم ##RN##. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Final Approval Request number ##RN## is Created Successfully",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your Final License request has been created successfully for event number ##RN##. For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 25: Notify Customer - Five Days Passed after the Event's End Date (Post Event Report)
        [NotificationTemplateType.FiveDaysPassedPostEventReport] = new(
            @"تذكير لتعبئة استبيان مابعد الفعالية رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود تذكيركم بضرورة تعبئة نموذج تقرير تأكيد الفعالية المرفق للفعالية رقم ##RN##، علمًا بأن <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Reminder : Post Event Report of the held Event",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that you must fill out the Confirm Event Report for event number ##RN## . For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 26: Notify Customer - Initial Approval Accepted
        [NotificationTemplateType.InitialApprovalAccepted] = new(
            @"الموافقة المبدئية للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأنه تم قبول طلبكم في مرحلة الموافقة المبدئية للطلب رقم ##RN##، مرفق نموذج الموافقة، ونأمل منكم تقديم طلب الترخيص النهائي قبل ثلاثة أشهر على الأقل من موعد بداية الفعالية. <br> ملاحظات للمنظم:##REASONS##     <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request number ##RN## Initial Approval Accepted",
            @"Dear Customer <br> We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your request number##RN## for an Initial Approval has been approved. Please find the approval form attached, and we hope that you apply for Final Approval at least three months before the start date of the event <br> Comments for organizer: ##REASONS##    <br> For more information, please contact us through (info@scega.gov.sa) <br> Thank you for your cooperation <br> SCEGA"
        ),
        // Row 27: Notify Customer - Initial Approval Request is Closed as Rejected
        [NotificationTemplateType.InitialApprovalRejected] = new(
            @"رفض طلب الموافقة المبدئية للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأنه تم رفض طلبكم للحصول على الموافقة المبدئية للطلب رقم ##RN##. لمعرفة أسباب الرفض، يُرجى الدخول على البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ومن ثم الدخول على (مهماتي) في صفحة (مساحة عمل المستخدم)، ثم الضغط على رقم الطلب والاطلاع على التعليقات. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request number ##RN## is Rejected",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your request number ##RN## for an Initial Approval has been rejected, to know the reason for this rejection, please click on the request number, and read the comments For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 28: Notify Customer - License has been issued for the request #
        [NotificationTemplateType.LicenseIssuedForRequest] = new(
            @".##RN## صدور الترخيص للطلب رقم",
            @"<div dir=""RTL""> عميلنا العزيز، <br> <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بصدور الترخيص الخاص بفعاليتكم (مرفق أعلاه) للطلب رقم ##RN##. <br> في حالة عدم وصول الترخيص مرفقًا في البريد الإلكتروني يُرجى تحميله من الرابط التالي: <br> https://www.scega.gov.sa/Lists/ExportedServices/##LIC_NUM##//##LIC_NUM##..pdf <br> لمتابعة حالة الطلب يُرجى قراءة التعليمات الموجودة على الرابط التالي: <br> https://www.scega.gov.sa/ar/Pages/followup.aspx <br>  للاستفسار والإبلاغ عن الفعاليات الغير مرخصة، يُرجى التواصل عبر البريد الإلكتروني التالي: <br> info@scega.gov.sa <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"License has been issued for the request number ##RN##.",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your event license has been issued for application number ##RN## and is attached to this e-mail. <br> In case license is not attached here, you can download it at: <br> https://www.scega.gov.sa/Lists/ExportedServices/##LIC_NUM##//##LIC_NUM##..pdf <br> For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 29: Notify Customer - License Cancel Update request is Pending on your decision
        [NotificationTemplateType.LicenseCancelUpdatePendingDecision] = new(
            @"طلب التعديل / الإلغاء للفعالية رقم ##RN## متوقف علي قرارك",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأن طلب التعديل / الإلغاء للفعالية رقم ##RN## متوقف على قرارك، لمعرفة أسباب التعديل، يُرجى الدخول على البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ومن ثم الدخول على (مهماتي) في صفحة (مساحة عمل المستخدم)، ثم الضغط على رقم الطلب والاطلاع على التعليقات. <br> <br> علما بان اي تعديل مطلوب يتم عن طريق تعديل الطلب في البوابة وليس البريد الاكتروني. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"License Cancel Update request {ldv_requestnumber is Pending on your decision",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA).Kindly be informed that your request number ##RN## has been returned for you for update, to find out why, please login to SCEGA website then navigate to MY tasks tab and click on the request number and see the comments <br> For any updates from your side, it shall be done through the request in the portal and not through mail. <br> For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 30: Notify Customer - License Generated #
        [NotificationTemplateType.LicenseGenerated] = new(
            @"صدور الترخيص للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بصدور الترخيص الخاص بفعاليتكم (مرفق أعلاه) للطلب رقم ##RN##. <br> <font color=""red"">ملاحظة: في حال التقديم للحصول على ترخيص (مؤتمرات - منتديات - ندوات - ملتقيات)، يجب على المنظم الحصول على موافقة على المتحدثين، ويتم التقديم عليها في الفترة ما بين (ثلاثة شهور ~ سبعة أيام) قبل موعد الفعالية. علمًا بأن الترخيص يعد لاغيًا في حال عدم الحصول على موافقة المتحدثين.</font> <br> للاستفسار والإبلاغ عن الفعاليات الغير مرخصة، يُرجى التواصل عبر البريد الإلكتروني التالي: info@scega.gov.sa <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"License Request has been issued ##RN##",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your event license has been issued for application number ##RN## and is attached to this e-mail <br> In case license is not attached here, you can download it at: <br> https://www.scega.gov.sa/Lists/ExportedServices/##LIC_NUM##//##LIC_NUM##..pdf <br> <font color=""red"">In case of applying for (Conferences - Forum - Symposium - Convention) license, the organizer must obtain speakers approval. The approval must be submitted in a period (three months ~ seven days) before event start date. To be considered that the license will be canceled if the speakers are not approved.</font> <br> Thank you for your cooperation <br> For more information, please contact us through (info@scega.gov.sa) <br> Thank you for your cooperation <br> SCEGA"
        ),
        // Row 31: Notify Customer - License Generated for Investor
        [NotificationTemplateType.LicenseGeneratedForInvestor] = new(
            @"صدور الترخيص للمستثمر للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بصدور الترخيص الخاص بالمستثمر (مرفق أعلاه) للطلب رقم ##RN##. <br> في حالة عدم وصول الترخيص مرفقًا في البريد الإلكتروني يُرجى تحميله من الرابط التالي: https://goo.gl/pkJ8iC <br> لمتابعة حالة الطلب يُرجى قراءة التعليمات الموجودة على الرابط التالي: https://www.scega.gov.sa/ar/Pages/followup.aspx <br>  للاستفسار والإبلاغ عن الفعاليات الغير مرخصة، يُرجى التواصل عبر البريد الإلكتروني التالي: info@scega.gov.sa <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"License Request has been issued for the investor",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that the investor license for application number ##RN## has been issued and is attached to this e-mail. Thank you for your cooperatioFor more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 32: Notify Customer - License Generated for Owner
        [NotificationTemplateType.LicenseGeneratedForOwner] = new(
            @"صدور الترخيص للمالك للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بصدور الترخيص الخاص بالمالك (مرفق أعلاه) للطلب رقم ##RN##. <br> في حالة عدم وصول الترخيص مرفقًا في البريد الإلكتروني يُرجى تحميله من الرابط التالي: https://goo.gl/pkJ8iC <br> لمتابعة حالة الطلب يُرجى قراءة التعليمات الموجودة على الرابط التالي: https://www.scega.gov.sa/ar/Pages/followup.aspx <br>  للاستفسار والإبلاغ عن الفعاليات الغير مرخصة، يُرجى التواصل عبر البريد الإلكتروني التالي: info@scega.gov.sa <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"License Request has been issued for the owner",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that the owner license for application number ##RN## has been issued and is attached to this e-mail. Thank you for your cooperatioFor more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 33: Notify Customer - License has been canceled Successfully
        [NotificationTemplateType.LicenseCanceledSuccessfully] = new(
            @"إلغاء الترخيص للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأنه قد تم إلغاء الترخيص الخاص بكم للطلب رقم ##RN##. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"License has been canceled Successfully",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your license has been canceled successfully for application number##RN## Thank you for your cooperation For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 34: Notify Customer - License has been Rejected - Licensing Official Rejected Civil Defense
        [NotificationTemplateType.LicenseRejectedCivilDefense] = new(
            @"رفض ترخيص الدفاع المدني للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا برفض مسؤول التراخيص ترخيص الدفاع المدني للطلب رقم ##RN##. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"License has been Rejected",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that the licensing official rejected your Civil Defense License for application number ##RN## Thank you for your cooperation For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA Request has been Rejected"
        ),
        // Row 35: Notify Customer - License Request Rejected by the Hotel
        [NotificationTemplateType.LicenseRejectedByHotel] = new(
            @"تم رفض الطلب رقم ##RN## من مستضيف الفعالية",
            @"<div dir=""RTL"" style=""text-align: right;""><strong>عميلنا العزيز،</strong> <br /> <strong>تحية طيبة وبعد ...</strong> <br /> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأنة تم رفض طلبكم رقم ##RN## من قبل مستضيف الفعالية. <br /> للاستفسار يُرجى التواصل على البريد الإلكتروني (<a href=""mailto:info@scega.gov.sa"">info@scega.gov.sa</a>)</div> <div dir=""RTL"" style=""text-align: right;"">&nbsp;</div> <div dir=""RTL"" style=""text-align: right;""><strong>نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. </strong><br /><strong> الهيئة العامة للمعارض والمؤتمرات</strong></div>",
            @"Request Number ##RN## has been rejected",
            @"<p><strong>Greetings Dear Customer,</strong></p> <p>We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly be informed that your request number ##RN## was rejected by the venue. For more information,</p> <p>please contact us through (<a href=""mailto:info@scega.gov.sa"">info@scega.gov.sa</a>)</p> <p><strong> Thank you for your cooperation SCEGA</strong></p>"
        ),
        // Row 36: Notify Customer - License Request Rejected by the Licensing Official #
        [NotificationTemplateType.LicenseRejectedByLicensingOfficial] = new(
            @"حالة للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمُا بـأن مسؤول التراخيص قد رفض طلبكم رقم ##RN##، ولمعرفة سبب الرفض،يُرجى الدخول على البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ومن ثم الدخول على (مهماتي) في صفحة (مساحة عمل المستخدم)، ثم الضغط على رقم الطلب والاطلاع على التعليقات. <br> اسباب الرفض: ##REASONS##  <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request Status for request number : ##RN##",
            @"Dear Customer <br> We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). <br> Kindly be informed that the Licensing official has rejected your request ##RN##, to find out the reason for the rejection, please click on the request number and see the comments <br> Rejection reasons: ##REASONS##  <br> For more information, please contact us through (info@scega.gov.sa) <br> Thank you for your cooperation <br> SCEGA"
        ),
        // Row 37: Notify Customer - License Request Rejected by the Operation Manager
        [NotificationTemplateType.LicenseRejectedByOperationManager] = new(
            @"حالة للطلب رقم ##RN##",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمُا بـأن مدير العمليات قد رفض طلبكم رقم ##RN##، ولمعرفة سبب الرفض،يُرجى الدخول على البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ومن ثم الدخول على (مهماتي) في صفحة (مساحة عمل المستخدم)، ثم الضغط على رقم الطلب والاطلاع على التعليقات. <br> اسباب الرفض:  <br>  ##REASONS##        <br> <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request Status for request number : ##RN##",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly be informed that the Operation Manager has rejected your request ##RN##, to find out the reason for the rejection, please click on the request number and see the comments <br> Rejection reasons:  <br>  ##REASONS##        <br> For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 38: Notify Customer - License updated Successfully
        [NotificationTemplateType.LicenseUpdatedSuccessfully] = new(
            @"استلام التعديل للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأنه قد تم استلام التعديل الخاص بطلبكم رقم ##RN##. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"License updated Successfully",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your edit request for application number ##RN## was received successfully Thank you for your cooperation For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 39: Notify Customer - Pay Fees for Event Cancellation
        [NotificationTemplateType.PayFeesForCancellation] = new(
            @"دفع المقابل المالي لإلغاء الطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بضرورة دفع رسوم إلغاء الفعالية رقم ##RN##. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Notify the Customer - Pay Fees ##RN##",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly be informed that you must pay cancellation fees for event number ##RN## For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 40: Notify Customer - Re-Create the Event Report
        [NotificationTemplateType.ReCreateEventReport] = new(
            @"إعادة تعبئة تقرير ما بعد الفعالية رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأنه قد تم رفض تقرير ما بعد الفعالية رقم ##RN##، وذلك لعدم اكتمال التقرير. علمًا بانه يلزم إعادة تعبئة التقرير مرة أخرى. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"##SERVICE_EN## Status",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that post event report number ##RN## has been rejected because it is not complete, please note that you will have to submit another post event report For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 41: Notify Customer - Rejected first time
        [NotificationTemplateType.RejectedFirstTime] = new(
            @"رفض طلب تحديث البيانات رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونعتذر لكم عن قبول طلبكم لتحديث البيانات رقم ##RN##، <br> اسباب الرفض: ##REASONS##        <br>  يمكنكم متابعة أسباب الرفض وذلك بالدخول على البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ومن ثم الدخول على (مهماتي) في صفحة (مساحة عمل المستخدم)، ثم الضغط على رقم الطلب والاطلاع على التعليقات. للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request rejected ##RN##",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Sorry, your data update request number##RN## was rejected. <br> Rejection reasons: ##REASONS##        <br>  To know more, please click on the request number and read the comments <br> For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 42: Notify Customer - Rejected second time
        [NotificationTemplateType.RejectedSecondTime] = new(
            @"رفض طلب تحديث البيانات رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونعتذر لكم عن قبول طلبكم لتحديث البيانات رقم ##RN##، <br> اسباب الرفض:         <br> لمتابعة أسباب الرفض وذلك بالدخول على البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ومن ثم الدخول على (مهماتي) في صفحة (مساحة عمل المستخدم)، ثم الضغط على رقم الطلب والاطلاع على التعليقات. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request rejected ##RN##",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Sorry, your data update request number##RN## was rejected. <br> Rejection reasons:        <br> To know more, please click on the request number and read the comments For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 43: Notify Customer - Request Approved by Executive Manager
        [NotificationTemplateType.RequestApprovedByExecutiveManager] = new(
            @"حالة الطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بـأنه قد تم قبول طلبك رقم ##RN##، يُرجى دفع المقابل المالي المطلوب. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request Status for request number: ##RN##",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your application number ##RN## was approved, please proceed with the payment process For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 44: Notify Customer - Request Approved from Host
        [NotificationTemplateType.RequestApprovedFromHost] = new(
            @"حالة الطلب رقم ##RN##.",
            @"<div dir=""RTL"" style=""text-align: right;""><strong>عميلنا العزيز،</strong> <br /> <strong>تحية طيبة وبعد ...</strong> <br /> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأنة تم قبول طلبكم رقم ##RN## من قبل مستضيف الفعالية، و جاري دراسته. <br /> للاستفسار يُرجى التواصل على البريد الإلكتروني (<a href=""mailto:info@scega.gov.sa"">info@scega.gov.sa</a>)</div> <div dir=""RTL"" style=""text-align: right;"">&nbsp;</div> <div dir=""RTL"" style=""text-align: right;""><strong>نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. </strong><br /><strong> الهيئة العامة للمعارض والمؤتمرات</strong></div>",
            @"Request Number ##RN## Status",
            @"<p><strong>Greetings Dear Customer,</strong></p> <p>We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly be informed that your request number ##RN## was approved by the venue, and request is under processing.</p> <p>For more information,</p> <p>please contact us through (<a href=""mailto:info@scega.gov.sa"">info@scega.gov.sa</a>)</p> <p><strong> Thank you for your cooperation SCEGA</strong></p>"
        ),
        // Row 45: Notify Customer - Request Closed as Civil Defense License not attached
        [NotificationTemplateType.RequestClosedCivilDefenseNotAttached] = new(
            @"رفض الطلب رقم ##RN## لعدم إرفاق رخصة الدفاع المدني قبل بدء الفعالية",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأنه تم إلغاء طلبكم رقم ##RN## آليًا، وذلك لعدم إرفاقكم ترخيص الدفاع المدني قبل بدء الفعالية. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"You didn't attach Civil Defense License",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your application number ##RN## was rejected automatically, as you did not include the Civil Defense license in it before the event start date. For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 46: Notify Customer - Request Closed by Licensing Official
        [NotificationTemplateType.RequestClosedByLicensingOfficial] = new(
            @"رفض مسؤول التراخيص للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا برفض مسؤول التراخيص لطلبكم رقم ##RN##. لمعرفة أسباب الرفض، يُرجى الدخول على البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ومن ثم الدخول على (مهماتي) في صفحة (مساحة عمل المستخدم)، ثم الضغط على رقم الطلب والاطلاع على التعليقات. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request number ##RN## is Closed",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly be informed that the Licensing official has rejected your application number ##RN##, to find out the reason for the rejection, please click on the application number and read the comments For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 47: Notify Customer - Request Created
        [NotificationTemplateType.RequestCreated] = new(
            @"إنشاء الطلب رقم ##RN##.",
            @"<div dir=""RTL"" style=""text-align: right;""><strong>عميلنا العزيز،</strong> <br /> <strong>تحية طيبة وبعد ...</strong> <br /> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأنة تم إنشاء طلبكم رقم ##RN##. <br /> للاستفسار يُرجى التواصل على البريد الإلكتروني (<a href=""mailto:info@scega.gov.sa"">info@scega.gov.sa</a>)</div> <div dir=""RTL"" style=""text-align: right;"">&nbsp;</div> <div dir=""RTL"" style=""text-align: right;""><strong>نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. </strong><br /><strong> الهيئة العامة للمعارض والمؤتمرات</strong></div>",
            @"Request Number ##RN## Submitted Successfully",
            @"<p><strong>Greetings Dear Customer,</strong></p> <p>We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly be informed that your request number ##RN## was created successfully.</p> <p>For more information,</p> <p>please contact us through (<a href=""mailto:info@scega.gov.sa"">info@scega.gov.sa</a>)</p> <p><strong> Thank you for your cooperation SCEGA</strong></p>"
        ),
        // Row 48: Notify Customer - Request Created Successfully - Commodities Permanent + Conference #
        [NotificationTemplateType.RequestCreatedCommoditiesPermanentConference] = new(
            @"إنشاء الطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بنجاح عملية إنشاء طلبكم رقم ##RN##. لتاكيد بيانات الموقع، مدرج ادناه موقع الفعالية <br> المدينة: ##CITY## <br> الموقع: ##HOST## ##HOST## ##HOST## <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request Number ##RN## Submitted Successfully",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly be informed that your request number ##RN## was created successfully. For confirmation of location, location info is listed below. <br> City:##CITY## <br> Location: ##HOST## ##HOST## ##HOST## <br> For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 49: Notify Customer - Request Created Successfully - Commodities Temporary
        [NotificationTemplateType.RequestCreatedCommoditiesTemporary] = new(
            @"إنشاء الطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بنجاح عملية إنشاء طلبكم رقم ##RN##. لتاكيد بيانات الموقع، مدرج ادناه موقع الفعالية <br> المدينة: ##CITY## <br> الموقع: ##HOST## <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request Number ##RN## Submitted Successfully",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly be informed that your request number ##RN## was created successfully. For confirmation of location, location info is listed below. <br> City:##CITY## <br> Location: ##HOST## <br> For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 50: Notify Customer - Request Created Successfully #
        [NotificationTemplateType.RequestCreatedSuccessfully] = new(
            @"إنشاء الطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأنة تم إنشاء طلبكم رقم ##RN##. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request Number ##RN## Submitted Successfully",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly be informed that your request number ##RN## was created successfully For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 51: Notify Customer - Request Documents Completion Approved
        [NotificationTemplateType.RequestDocumentsCompletionApproved] = new(
            @"الموافقة على اكتمال المستندات للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأنه تمت الموافقة على مرحلة اكتمال المستندات للطلب المقدم رقم ##RN##، علمًا بأن الطلب الآن  تحت الاجراء. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request Documents Completion Approved",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly be informed that the document completion stage for application number ##RN## has been approved. Application is now under processing For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA Request is now pending on Initial Approval Decision"
        ),
        // Row 52: Notify Customer - Request Documents Completion Rejected
        [NotificationTemplateType.RequestDocumentsCompletionRejected] = new(
            @"رفض طلب اكتمال المستندات للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأنه قد تم رفض طلب اكتمال المستندات للطلب رقم ##RN##، وذلك لعدم اكتمال المستندات المطلوبة. لمعرفة أسباب الرفض، يُرجى الدخول على البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ومن ثم الدخول على (مهماتي) في صفحة (مساحة عمل المستخدم)، ثم الضغط على رقم الطلب والاطلاع على التعليقات. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request Documents Completion Rejected",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly be informed that your data completion request, for application number##RN##, was rejected because the requested documents are incomplete. To know the reasons for the rejection, please click on the application number and read the comments For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 53: Notify Customer - Request Id
        [NotificationTemplateType.DataUpdateReceived] = new(
            @"استلام تحديث البيانات للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأنه تم استلام تحديث البيانات للطلب رقم ##RN##، ويراجعه الآن مسؤول التراخيص. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request Submitted Successfully",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your data update request for application number ##RN## was received successfully Thank you for your cooperation For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 54: Notify Customer - Request is Rejected
        [NotificationTemplateType.RequestRejected] = new(
            @"رفض الطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونعتذر لكم عن قبول طلبكم رقم ##RN##، <br> اسباب الرفض:  <br>  ##REASONS##       <br> يمكن متابعة أسباب الرفض وذلك بالدخول على البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ومن ثم الدخول على (مهماتي) في صفحة (مساحة عمل المستخدم)، ثم الضغط على رقم الطلب والاطلاع على التعليقات. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request rejected ##RN##",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Sorry, your request number ##RN## was rejected. <br> Rejection reasons:  <br>  ##REASONS##       <br> To know more, please click on the request number and read the comments <br> For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 55: Notify Customer - Request is Rejected by Executive Manager #
        [NotificationTemplateType.RequestRejectedByExecutiveManager] = new(
            @"رفض الطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونعتذر لكم عن قبول طلبكم رقم ##RN##، <br> اسباب الرفض: ##REASONS##        <br> يمكن متابعة أسباب الرفض وذلك بالدخول على البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ومن ثم الدخول على (مهماتي) في صفحة (مساحة عمل المستخدم)، ثم الضغط على رقم الطلب والاطلاع على التعليقات. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request rejected ##RN##",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Sorry, your request number ##RN## was rejected. <br> Rejection reasons: ##REASONS##        <br>  To know more, please click on the request number and read the comments. For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA ."
        ),
        // Row 56: Notify Customer - Request Payment
        [NotificationTemplateType.RequestPayment] = new(
            @"دفع المقابل المالي للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمُا بأن الفاتورة رقم ##BILL_NUM##، بمبلغ ##AMOUNT## ر.س، الخاصة بالطلب رقم ##RN## مستحقة لدى الهيئة العامة للمعارض والمؤتمرات، ويتم سدادها من خلال نظام سداد (وزارة التجارة والاستثمار ""013"")، ونأمل من حضراتكم إتمام عملية السداد لاستكمال إجراءات التسجيل في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات. <br> تنبيه: الفاتورة لن تكون صالحة بعد 7 أيام. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request Status",
            @"Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that the invoice number ##BILL_NUM##, amounting to ##AMOUNT## SR, concerning application No. () is due to (SCEGA), and is to be repaid through SADAD payment system (Ministry of Commerce and Industry ""013""), and we hope that you pay to complete the registration procedures on the website of (SCEGA). Note: SADAAD Invoice will expire after 7 Days For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 57: Notify Customer - Request Pending on Customer Update (Commodities and Conference entities) #
        [NotificationTemplateType.RequestPendingOnCustomerUpdate] = new(
            @"إعادة الطلب رقم ##RN## للتعديل",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأنه تم إعادة الطلب رقم ##RN## للتعديل. لمعرفة أسباب التعديل، يُرجى الدخول على البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ومن ثم الدخول على (مهماتي) في صفحة (مساحة عمل المستخدم)، ثم الضغط على رقم الطلب والاطلاع على التعليقات. <br> <br> سبب اعادة الطلب:  ##REASONS## <br>  <br>   <br> <br> علما بان اي تعديل مطلوب يتم عن طريق تعديل الطلب في البوابة وليس البريد الاكتروني. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Your request number ##RN## has been returned to you",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly be informed that your request number ##RN## has been returned for you for update, to find out why, please login to SCEGA website then navigate to MY tasks tab and click on the request number and see the comments <br> Reason for request return:  ##REASONS## <br>  <br>   <br> <br> For any updates from your side, it shall be done through the request in the portal and not through mail. <br> For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 58: Notify Customer - Request Rejected By The Organizer
        [NotificationTemplateType.RequestRejectedByOrganizer] = new(
            @"حالة الطلب رقم ##RN##",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمُا بأنه قد تم رفض طلبكم رقم ##RN## من قبل المنظم. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request Status for request number ##RN##",
            @"Dear Customer, We apologize your request number ##RN## has been rejected by organizer"
        ),
        // Row 59: Notify Customer - Request Updated
        [NotificationTemplateType.RequestUpdated] = new(
            @"نجاح تعديل الطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بنجاح عملية التعديل الخاصة بطلبكم رقم ##RN##. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request Updated",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your data update for request number ##RN## was approved For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 60: Notify Customer - Request Updated Successfully
        [NotificationTemplateType.RequestUpdatedSuccessfully] = new(
            @"تعديل الطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأنه قد تم استلام التعديل الخاص بطلبكم رقم ##RN##. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request Status ##RN##",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your edit request for application number ##RN## was received successfully Thank you for your cooperation For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 61: Notify Customer - Returned back to customer
        [NotificationTemplateType.ReturnedBackToCustomer] = new(
            @"إعادة الطلب رقم ##RN## للتعديل",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأنه تم إعادة الطلب رقم ##RN## للتعديل. لمعرفة أسباب التعديل، يُرجى الدخول على البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ومن ثم الدخول على (مهماتي) في صفحة (مساحة عمل المستخدم)، ثم الضغط على رقم الطلب والاطلاع على التعليقات. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Your request number ##RN## has been returned to you",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly be informed that your request number ##RN## has been returned for you for update, to find out why, please login to SCEGA website then navigate to MY tasks tab and click on the request number and see the comments For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 62: Notify Customer - Submit Final Approval License Request Before 1 Month of the Event Start Date
        [NotificationTemplateType.SubmitFinalApprovalBefore1Month] = new(
            @"التقديم على طلب الموافقة النهائية للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بضرورة التقديم على الموافقة النهائية للطلب رقم ##RN##، وذلك قبل شهر من بدء الفعالية. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Submit Final Approval License Request Before 2 Months of the Event Start Date",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that you must apply for Final approval for request number ##RN##, a month before event start date For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 63: Notify Customer - The license Cancel/Update Request is Updated Successfully
        [NotificationTemplateType.LicenseCancelUpdateSuccessful] = new(
            @"طلب التعديل / الإلغاء للفعالية رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بنجاح طلب التعديل / الإلغاء للفعالية رقم ##RN##. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request Status ##RN##",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your edit/cancel request for application number ##RN## was successful. For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 64: Notify Customer - The License has been Cancelled Automatically
        [NotificationTemplateType.LicenseCancelledAutomatically] = new(
            @"إلغاء الطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بإلغاء الطلب رقم ##RN## آليًا، وذلك لعدم إرفاق رخصة الدفاع المدني قبل موعد بدء الفعالية. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"The License has been Cancelled Automatically",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your application number ##RN## was rejected automatically, as you did not include the Civil Defense license in it before the event start date. For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 65: Notify Customer - The Request has been Cancelled Automatically
        [NotificationTemplateType.RequestCancelledAutomatically] = new(
            @"الغاء الطلب اليا ##RN##",
            @"<div dir=""RTL""> عزيزي العميل , <br> قد تم الغاء الفعالية اليا نظرا لقدوم موعد الفعالية رقم ##RN##  نظرا لعدم استكمال الطلب من طرفكم. حالة الطلب قبل الالغاء كانت ##STATUS## </div>",
            @"Request cancelled automatically ##RN##",
            @"Dear Customer , event ##RN##  has been cancelled due to passing event date without your further proceeding in the request. Request status before cancellation was: ##STATUS##"
        ),
        // Row 66: Notify Customer to Pay Fees - Final Approval License Request
        [NotificationTemplateType.PayFeesFinalApproval] = new(
            @"دفع المقابل المالي للموافقة النهائية للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمُا بـالموافقة على طلبكم رقم ##RN## للحصول على الموافقة النهائية، يُرجى دفع المقابل المالي. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Final Approval License Request Pending on Your Payment",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your request number ##RN## to obtain Final approval was approved, please pay the financial charges For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 67: Notify Customer to Pay Fees - Initial Approval License Request
        [NotificationTemplateType.PayFeesInitialApproval] = new(
            @"دفع المقابل المالي للموافقة المبدئية للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمُا بـالموافقة على طلبكم رقم ##RN## للحصول على الموافقة المبدئية، يُرجى دفع المقابل المالي. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Initial Approval License Request Pending on Your Payment",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your request number ##RN## to obtain Initial approval was approved, please pay the financial charges For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 68: Notify Customer - UnBlocked
        [NotificationTemplateType.AccountUnblocked] = new(
            @"رفع التعليق عن الحساب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأنه قد تم رفع التعليق عن الحساب الخاص بكم رقم ##RN##. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Suspension for profile number ##RN## is now over.",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that the suspension for profile number ##RN## is now over. For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 69: Notify Customer - Update Request
        [NotificationTemplateType.UpdateRequest] = new(
            @"نجاح تعديل الطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بنجاح عملية التعديل الخاصة بطلبكم رقم ##RN##. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request Status for request number: ##RN##",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your edit request for application number ##RN## was successfull Thank you for your cooperation For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 70: Notify Customer - Update the Evnet Report
        [NotificationTemplateType.UpdateEventReport] = new(
            @"تعديل تقرير تأكيد إقامة الفاعلية رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمُا بإعادة تقرير تأكيد إقامة الفاعلية الخاصة بكم للتعديل للطلب رقم ##RN##. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"##SERVICE_EN## Status",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). Kindly be informed that your Confirm Event Report was resent for you to edit, request number ##RN## For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 71: Notify Customer- blocked for unfilling the Confirm Event Report on Time
        [NotificationTemplateType.BlockedForUnfillingConfirmEventReport] = new(
            @"حظر الحساب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بتجاوزكم لفترة تعبئة وإرفاق نموذج تقرير تأكيد إقامة الفعالية، لذا فقد تم حظر حسابكم رقم ##RN##، وذلك حتى يتم إرفاق تقرير تأكيد إقامة الفعالية. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"The Deadline of Submitting the Confirm Event Report",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that you have exceeded the period for filling and submitting the Confirm Event Report. Your account number ##RN## has been blocked until you send the Confirm Event Report For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 72: Notify Customer- blocked for unfilling the Post Event Report on Time
        [NotificationTemplateType.BlockedForUnfillingPostEventReport] = new(
            @"حظر الحساب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بتجاوزكم لفترة تعبئة وإرفاق نموذج تقرير ما بعد الفعالية، لذا فقد تم حظر حسابكم رقم ##RN##، وذلك حتى يتم إرفاق تقرير ما بعد الفعالية. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"The Deadline of Submitting the Post Event Report",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that you have exceeded the period for filling and submitting the Post Event Report. Your account number ##RN## has been blocked until you send the Confirm Event Report For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 73: Notify Customer to Pay a Penalty Fees for Not Submitting the Final Approval license Request
        [NotificationTemplateType.PayPenaltyFeesNotSubmittingFinalApproval] = new(
            @"تم الغاء الطلب رقم ##RN## آاليا",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأنه قد تم إلغاء الطلب رقم ##RN## آليًا. وذلك لعدم التقدم على طلب الموافقة النهائية في الوقت المحدد. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Pay a Penalty Fees for Not Submitting the Final Approval license Request ##RN##",
            @"Dear Customer , Kindly be Informed that Your Initial Approval License Request ##RN## is Cancelled Automatically & You should Pay the Penalty Fees for Not Submitting the Final Approval License Request"
        ),
        // Row 74: Notify Customer-Conferences And Trading -final Approval-License Generated
        [NotificationTemplateType.ConferenceTradingFinalApprovalLicenseGenerated] = new(
            @"ترخيص الموافقة النهائية للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بصدور الترخيص الخاص بالموافقة النهائية (مرفق أعلاه) للطلب رقم ##RN##. <br> في حالة عدم وصول الترخيص مرفقًا في البريد الإلكتروني يُرجى تحميله من الرابط التالي: https://goo.gl/pkJ8iC <br> لمتابعة حالة الطلب يُرجى قراءة التعليمات الموجودة على الرابط التالي: https://goo.gl/mQ2uPp <br>  للاستفسار والإبلاغ عن الفعاليات الغير مرخصة، يُرجى التواصل عبر البريد الإلكتروني التالي: info@scega.gov.sa <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Final Phase License Generated",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your Final License has been issued and is attached to this e-mail, for request number ##RN## For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 75: Notify Customer-Conferences And Trading-Submit the Final License Form
        [NotificationTemplateType.ConferenceTradingSubmitFinalLicenseForm] = new(
            @"التقديم على الموافقة النهائية للطلب رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بضرورة التقديم للحصول على ترخيص الموافقة النهائية للطلب رقم ##RN##، وذلك اتجنب حذف الطلب آليًا وحظر الحساب. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Final License Request Submission",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that you must apply for a Final Approval License for request number ##RN## ,to avoid cancelling the request automatically and blocking your account For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 76: Notify Customer-Confrerences and Forums -Initial Approval - Request Updated Successfully
        [NotificationTemplateType.ConferenceForumsInitialApprovalUpdated] = new(
            @"نجاح تعديل طلب الموافقة المبدئية رقم ##RN##.",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بنجاح عملية تعديل طلب الموافقة المبدئية رقم ##RN##. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request number: ##RN## Updated Successfully",
            @"Greetings Dear Customer We are honored to serve you at the website of the Saudi Convention & Exhibition General Authority (SCEGA). We would like to inform you that your Initial Approval Edit request number ##RN## was successful For more information, please contact us through (info@scega.gov.sa) Thank you for your cooperation SCEGA"
        ),
        // Row 77: Notify Customer-Trading Request has been automatically cancelled
        [NotificationTemplateType.TradingRequestCancelledAutomatically] = new(
            @"تم الغاء الطلب رقم ##RN## آليا",
            @"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأنه تم الغاء الطلب رقم ##RN## آليًا، وذلك لعدم إتخاذ قرار بشأن الموافقة على اكتمال المستندات. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            @"Request number ##RN## has been automatically cancelled",
            @"Dear customer , Kindly be informed that your request number ##RN## has been automatically cancelled as the documents completion approval decision not yet submitted."
        ),
        // Row 78: Notify Customer-Trading That Documents completion approval not submitted
            //@"لم يتم اتخاذ قرار الموافقة على اكتمال المستندات ##RN##",
            //@"<div dir=""RTL""> عميلنا العزيز، <br> تحية طيبة وبعد ... <br> نتشرف بخدمتكم في البوابة الإلكترونية للهيئة العامة للمعارض والمؤتمرات، ونود أن نحيطكم علمًا بأنه لم يتم إتخاذ قرار بشأن الموافقة على مرحلة اكتمال المستندات للطلب المقدم رقم ##RN##. <br> للاستفسار يُرجى التواصل على البريد الإلكتروني (info@scega.gov.sa) <br> نشكركم على حسن تعاونكم، ونتمنى لكم التوفيق. <br> الهيئة العامة للمعارض والمؤتمرات </div>",
            //@"Documents Completion Approval Decision not Approved ##RN##",
            //@"Dear Customer , Kindly be informed that the Documents completion approval for your request has not been Approved yet."
        //),
        [NotificationTemplateType.CapabilitiesHeadquarterHosting] = new(
            @"طلب استضافة جديد رقم ##RN##",
            @"<div dir=""RTL""> <p>شريكنا العزيز، لديكم طلب استضافة جديد</p> <p>رقم الطلب: <b>##RN##</b></p> <p>مرحباً ##APPLICANT_AR##</p> <p> لقد تم اختيار <b>##HOST##</b> من قبل <b>##ENTITY_AR##</b> لإقامة الفعالية <b>##NAME_AR##</b> في تاريخ <b>##START_DATE##</b>. الرجاء تسجيل الدخول إلى البوابة من خلال الرابط التالي للتأكيد على الحجز: <br/> <a href='https://www.scega.gov.sa/' style='color: #1b8354; font-weight: bold; text-decoration: underline;'>https://www.scega.gov.sa/</a> </p> <p> علماً بأن المدة المتاحة لتأكيد الحجز هي 24 ساعة، وفي حال عدم الرد سيعتبر الطلب مرفوضاً آلياً. </p> <p>رقم الطلب: <b>##RN##</b></p> <p> ولمزيد من المعلومات نرحب بتواصلكم مع فريقنا عبر وسائل التواصل المتاحة أو من خلال الدخول للبوابة الإلكترونية. </p> <p>تحياتنا،<br/>الهيئة العامة للمعارض والمؤتمرات</p> </div>",
            @"New hosting request ##RN##",
            @"<div> <p>Dear Partner, you have a new hosting request</p> <p>Request Number: <b>##RN##</b></p> <p>Dear ##APPLICANT_EN##,</p> <p> <b>##HOST_EN##</b> has been selected by <b>##ENTITY_EN##</b> to host the event <b>##NAME_EN##</b> on <b>##START_DATE##</b>. Please log in to the portal via the following link to confirm the booking: <br/> <a href='https://www.scega.gov.sa/' style='color: #1b8354; font-weight: bold; text-decoration: underline;'>https://www.scega.gov.sa/</a> </p> <p> Please note that the time available to confirm the booking is 24 hours. In case of no response, the request will be automatically considered rejected. </p> <p>Request Number: <b>##RN##</b></p> <p> For more information, we welcome your contact with our team through the available contact channels or by logging into the electronic portal. </p> <p>Best Regards,<br/>Saudi Exhibition and Convention General Authority</p> </div>"
        ),
    };

    public static TemplateEntry? GetTemplate(NotificationTemplateType type)
    {
        return _templates.TryGetValue(type, out var entry) ? entry : null;
    }


    /// <summary>
    /// Builds the notification email with proper placeholders replaced.
    /// Returns (Subject, HtmlBody).
    /// </summary>
    public static (string Subject, string Body) BuildNotificationEmail(
        ApplicationInboxRequest request,
        NotificationTemplateType templateType,
        string? applicantNameAr = null,
        string? applicantNameEn = null,
        Invoice? invoice = null,
        string? rejectionReasons = null)
    {
        var tpl = GetTemplate(templateType);
        if (tpl == null)
        {
            return (
                $"Service Request - {request.ApplicationNumber}",
                BuildFallbackHtml(request)
            );
        }

        var rn = request.ApplicationNumber ?? "";
        var reasons = rejectionReasons ?? "";
        var billNum = invoice?.InvoiceNumber.ToString() ?? "---";
        var amount = invoice?.Amount.ToString("N2") ?? "---";
        var expiry = invoice?.ExpiryDate?.ToString("dd/MM/yyyy") ?? "---";
        var licNum = request.LicenceNumber > 0 ? request.LicenceNumber.ToString() : "---";
        var startDate = request.IssueDateGregorian?.ToString("dd/MM/yyyy") ?? "";
        var endDate = request.DueDateGregorian?.ToString("dd/MM/yyyy") ?? "";
        var city = request.CityAr ?? "";
        var host = request.HostPlaceAr ?? "";
        var hostEn = request.HostPlaceEn ?? "";
        var status = request.StatusNameAr ?? "";
        var serviceEn = request.ServiceNameEn ?? "";
        var appAr = applicantNameAr ?? "";
        var appEn = applicantNameEn ?? "";
        var entAr = request.EntityAr ?? "";
        var entEn = request.EntityEn ?? "";
        var nameAr = request.NameAr ?? "";
        var nameEn = request.NameEn ?? "";

        string ApplyReplacements(string text) => text
            .Replace("##RN##", rn)
            .Replace("##REASONS##", reasons)
            .Replace("##BILL_NUM##", billNum)
            .Replace("##AMOUNT##", amount)
            .Replace("##EXPIRY##", expiry)
            .Replace("##LIC_NUM##", licNum)
            .Replace("##START_DATE##", startDate)
            .Replace("##END_DATE##", endDate)
            .Replace("##CITY##", city)
            .Replace("##HOST##", host)
            .Replace("##HOST_EN##", hostEn)
            .Replace("##STATUS##", status)
            .Replace("##SERVICE_EN##", serviceEn)
            .Replace("##APPLICANT_AR##", appAr)
            .Replace("##APPLICANT_EN##", appEn)
            .Replace("##ENTITY_AR##", entAr)
            .Replace("##ENTITY_EN##", entEn)
            .Replace("##NAME_AR##", nameAr)
            .Replace("##NAME_EN##", nameEn);

        var subject = ApplyReplacements(tpl.SubjectAr);
        var bodyAr = ApplyReplacements(tpl.BodyAr);
        var bodyEn = ApplyReplacements(tpl.BodyEn);

        var html = $@"<html>
<body style='font-family: Arial, sans-serif; line-height:1.6;'>
    <div style='direction: rtl; text-align: right;'>{bodyAr}</div>
    <hr/>
    <div style='direction: ltr; text-align: left;'>{bodyEn}</div>
</body>
</html>";

        return (subject, html);
    }

    private static string BuildFallbackHtml(ApplicationInboxRequest request)
    {
        return $@"<html>
<body style='font-family: Arial, sans-serif; line-height:1.6;'>
    <div style='direction: rtl; text-align: right;'>
        <p>تم استلام طلب خاص بترخيص <b>{request.ServiceNameAr}</b>.</p>
        <p>رقم الطلب: <b>{request.ApplicationNumber}</b></p>
        <p>الحالة الحالية: <b>{request.StatusNameAr}</b></p>
    </div>
    <hr/>
    <div style='direction: ltr; text-align: left;'>
        <p>Request for License of <b>{request.ServiceNameEn}</b> has been received.</p>
        <p>Request Number: <b>{request.ApplicationNumber}</b></p>
        <p>Current Status: <b>{request.StatusNameEn}</b></p>
    </div>
</body>
</html>";
    }
}
