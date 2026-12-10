# RestaurantSystem
# Restaurant System (.NET 10 Web API)

مشروع تخرج لنظام إدارة مطعم مبني بـ .NET 10 Web API.

## المتطلبات
- .NET 10 SDK
- SQL Server Express
- Visual Studio 2026 (أو أي إصدار يدعم .NET 10)

## خطوات التشغيل
1. عدّلي Connection String في `appsettings.json` إذا لزم، ويكون افتراضياً على `localhost\SQLEXPRESS`.
2. أضيفي مفتاح JWT في User Secrets لمشروع `RestaurantSystem.API` (قيمة لا تقل عن 32 حرفاً).
3. من Package Manager Console نفّذي:
   `Update-Database -Project RestaurantSystem.DataAccess -StartupProject RestaurantSystem.API`
4. شغّلي المشروع بـ F5 ثم افتحي Postman.

## الاختبار
- استوردي ملف Collection الموجود في المستودع.
- سجّلي مستخدماً عبر `POST /api/auth/register`، ثم سجّلي الدخول عبر `POST /api/auth/login`، وسيُحفظ التوكن تلقائياً.

## الصلاحيات
- Admin وManager: إضافة وتعديل وحذف.
- Employee وCashier وChef: قراءة حسب كل موديول.
## الحالة الحالية للمشروع

### الموديولات المكتملة
- **الفئات (Categories)، الأصناف (MenuItems)، الطاولات (Tables)، الدفع (Payments):** عمليات Get All وGet By Id وPOST وPUT وDELETE (الدفع بدون PUT وDELETE)، مع Pagination وبحث وفلترة وترتيب.

### الجداول غير المبنية بعد
- **Orders، OrderItems، Reservations، Customers:** موجودة كنماذج (Models) في قاعدة البيانات، لكن لم يُبنَ لها Repository أو Service أو Controller حتى الآن.

### ميزات غير منفذة حتى الآن
- **Swagger مع دعم Bearer:** الموجود حالياً OpenAPI فقط.
- **Refresh Token:** غير منفذ.
- **عرض تقديمي:** غير مرفق.
