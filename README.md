# RestaurantSystem
# Restaurant System (.NET 10 Web API)

مشروع تخرج لنظام إدارة مطعم مبني بـ .NET 10 Web API، ويعتمد على طبقات منفصلة (Core، DataAccess، Infrastructure، API).

## المتطلبات
- .NET 10 SDK
- SQL Server Express
- Visual Studio 2026 (أو أي إصدار يدعم .NET 10)

## التقنيات المستخدمة
- ASP.NET Core Web API مع Entity Framework Core (Code First)
- SQL Server
- JWT Authentication مع Role-based Authorization
- Repository Pattern وService Layer وDependency Injection
- DTOs وPagination وSearching وSorting وFiltering
- Exception Handling Middleware وRequest/Error Logging
- Scalar لتوثيق الـ API مع دعم Bearer

## خطوات التشغيل
1. عدّلي Connection String في `appsettings.json` إذا لزم، ويكون افتراضياً على `localhost\SQLEXPRESS` مع قاعدة `RestaurantDb`.
2. أضيفي مفتاح JWT في User Secrets لمشروع `RestaurantSystem.API` (قيمة لا تقل عن 32 حرفاً):
   ```
   dotnet user-secrets set "Jwt:Key" "مفتاح_طويل_لا_يقل_عن_32_حرفاً" --project RestaurantSystem.API
   ```
   (يتطلب وجود `UserSecretsId` في ملف `RestaurantSystem.API.csproj`.)
3. من Package Manager Console نفّذي:
   ```
   Update-Database -Project RestaurantSystem.DataAccess -StartupProject RestaurantSystem.API
   ```
4. شغّلي المشروع بـ F5 ثم افتحي الواجهة من المتصفح أو Postman.

## التوثيق والاختبار

### Scalar
- الرابط في بيئة التطوير: `https://localhost:7041/scalar`
- لتجربة الطلبات المحمية:
  1. نفّذي `POST /api/auth/login` بحساب موجود، وانسخي قيمة `token` من الرد.
  2. اضغطي **Authorize** واختاري Bearer، ثم الصقي التوكن (بدون كلمة Bearer).
  3. الآن تُرسل كل الطلبات المحمية مع التوكن تلقائياً.

### Postman
- استوردي ملف Collection الموجود في المستودع.
- سجّلي مستخدماً عبر `POST /api/auth/register`، ثم سجّلي الدخول عبر `POST /api/auth/login`، وسيُحفظ التوكن تلقائياً.

## الصلاحيات (Roles)
| الموديول | القراءة (GET) | الإضافة والتعديل والحذف |
|---|---|---|
| الفئات (Categories) | Admin، Manager، Employee، Chef، Cashier | Admin، Manager |
| الأصناف (MenuItems) | Admin، Manager، Employee، Chef، Cashier | Admin، Manager |
| الطاولات (Tables) | Admin، Manager، Employee، Cashier | Admin، Manager |
| الزبائن (Customers) | Admin، Manager، Employee، Cashier | Admin، Manager |
| الحجوزات (Reservations) | Admin، Manager، Employee، Cashier | Admin، Manager |
| الطلبات (Orders) | Admin، Manager، Employee، Chef، Cashier | إنشاء: Admin، Manager، Cashier، Employee. حذف: Admin، Manager |
| الدفع (Payments) | Admin، Manager، Cashier | إنشاء فقط: Admin، Manager، Cashier |

## الموديولات المكتملة
- **الفئات، الأصناف، الطاولات:** Get All وGet By Id وPOST وPUT وDELETE، مع Pagination وبحث وفلترة وترتيب.
- **الدفع:** Get All وGet By Id وPOST، مع Pagination وبحث وفلترة وترتيب. بدون PUT وDELETE بشكل مقصود.
- **الطلبات (Orders وOrderItems):** Get All وGet By Id وPOST وDELETE، مع Pagination وبحث وفلترة وترتيب. يتحقق الـ Service من وجود الطاولة والأصناف، ومن أن الكمية أكبر من صفر، ويأخذ السعر من قاعدة البيانات، ولا يُحذف طلب مدفوع. لا يوجد PUT للطلبات بشكل مقصود.
- **الزبائن (Customers):** Get All وGet By Id وPOST وPUT وDELETE، مع Pagination وبحث وترتيب. رقم الهاتف لا يتكرر (يُتحقق منه في الـ Service)، ولا يُحذف زبون له حجوزات.
- **الحجوزات (Reservations):** Get All وGet By Id وPOST وPUT وDELETE، مع Pagination وبحث وفلترة وترتيب. يتحقق الـ Service من وجود الزبون والطاولة، ومن أن عدد الأشخاص أكبر من صفر ولا يتجاوز مقاعد الطاولة، ويمنع تداخل الحجوزات على الطاولة نفسها خلال ساعتين.
- **المصادقة (Auth):** Register وLogin بتوكن JWT، مع تشفير كلمة المرور بـ `PasswordHasher`.

## الميزات الإضافية
- **Exception Handling Middleware:** يُرجع الأخطاء بشكل موحد: `{ "success": false, "message": "...", "errors": [] }`.
- **Logging:** Request Logging وError Logging.
- **توثيق API:** Scalar مع دعم Bearer.

## ما لم يُنفَّذ (بصدق)
- **Seed Data للطلبات والحجوزات:** غير منفذ. الـ Seed موجود للأدوار والفئات والأصناف والطاولات فقط.
- **Refresh Token:** غير منفذ.
  
- **ملاحظة أداء:** عند إنشاء طلب، يُجلب كل صنف من قاعدة البيانات بشكل منفصل، وهذا مقبول لحجم المشروع الحالي، لكنه يحتاج تحسيناً لو زاد حجم البيانات.
- **ملاحظة:** علاقة One-to-One الموجودة فعلياً في المشروع هي بين الطلب والدفعة (فهرس فريد على `Payment.OrderId`).

## قاعدة البيانات
- 12 جدولاً: Users، Roles، UserRoles، EmployeeProfiles، Categories، MenuItems، Customers، Tables، Reservations، Orders، OrderItems، Payments.
- علاقات One-to-Many (فئة ← أصناف، طلب ← عناصر، زبون ← حجوزات)، وMany-to-Many (المستخدمون والأدوار عبر UserRoles)، وOne-to-One (طلب ← دفعة).
- قواعد الحذف مضبوطة على `Restrict` لحماية البيانات المرتبطة.
- Migrations موجودة في مجلد `RestaurantSystem.DataAccess/Migrations`.
