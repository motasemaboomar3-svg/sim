# SimpleMessagesApp

ASP.NET Core Razor Pages (.NET 6) + SQLite

- الصفحة الرئيسية: إدخال نص وزر "إرسال".
- بعد الإرسال يتحول لصفحة "Messages" التي تعرض كل الرسائل المخزنة.

## كيفية التشغيل محلياً
```
dotnet run
```
سيفتح على http://localhost:5000

## النشر على Render
1. ضع المشروع في GitHub.
2. في Render أنشئ Web Service جديد واربطه مع المستودع.
3. Render سيتعرف على .NET 6 ويبني المشروع مباشرة.
