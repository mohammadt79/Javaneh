
namespace Javaneh.API.Helpers;

public static class ResponseMessageHelper
{
    // Default Messages
    private static readonly Dictionary<int, string> DefaultMessages = new()
    {
        // Success
        [200] = "عملیات با موفقیت انجام شد",
        [201] = "منبع با موفقیت ایجاد شد",
        [202] = "درخواست برای پردازش پذیرفته شد",

        // Client Errors
        [400] = "درخواست نامعتبر است",
        [401] = "احراز هویت انجام نشده است",
        [403] = "شما اجازه دسترسی به این منبع را ندارید",
        [404] = "منبع مورد نظر پیدا نشد",
        [405] = "متد درخواست پشتیبانی نمی‌شود",
        [409] = "تعارض در درخواست رخ داده است",
        [422] = "اطلاعات ارسالی قابل پردازش نیست",
        [429] = "تعداد درخواست‌ها بیش از حد مجاز است",

        // Server Errors
        [500] = "خطای داخلی سرور",
        [502] = "پاسخ نامعتبر از سرور دریافت شد",
        [503] = "سرویس در دسترس نیست",
        [504] = "زمان انتظار به پایان رسید"
    };

    // Module-Specific Messages
    private static readonly Dictionary<(string Module, int Code), string>
        ModuleMessages = new()
        {
            // Authentication
            [("Authentication", 200)] = "عملیات احراز هویت موفق بود",
            [("Authentication", 401)] = "اطلاعات ورود صحیح نیست",

            // Products
            [("Products", 201)] = "محصول با موفقیت ایجاد شد",
            [("Products", 404)] = "محصول مورد نظر پیدا نشد",

            // Orders
            [("Orders", 201)] = "سفارش با موفقیت ثبت شد",
            [("Orders", 404)] = "سفارش مورد نظر پیدا نشد"
        };

    public static string GetMessage(int statusCode, string? module = null)
    {
        // Check Module-Specific Message
        if (!string.IsNullOrWhiteSpace(module) &&
            ModuleMessages.TryGetValue((module, statusCode), out var message))
        {
            return message;
        }

        // Fallback to Default Message
        return GetDefaultMessage(statusCode);
    }

    private static string GetDefaultMessage(int statusCode)
    {
        return DefaultMessages.TryGetValue(statusCode, out var message)
            ? message
            : "درخواست پردازش شد";
    }
}
