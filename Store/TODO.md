# TODO List for Routing and Code Review

- [x] Complete HomeController.cs with Index action
- [x] Review and optimize routing in Program.cs
- [x] Check other controllers for consistent routing
- [x] Review Views/Home/Index.cshtml for any improvements
- [x] Test routing functionality
- [x] Complete CartController.cs with necessary actions (Index, UpdateQuantity, RemoveFromCart)
- [x] Review and complete OrdersController.cs for Create action
- [x] Complete ProductsController.cs with Index and Details actions
- [x] Ensure all views and links are properly routed
- [x] Update all views to Arabic with consistent design
- [x] Test the application thoroughly

# Cart System Redesign – Phases

### 🔹 Phase 1 – Database
- [x] إنشاء CartItem Table (موجود بالفعل)
- [x] ربطه مع AspNetUsers (موجود)
- [x] ربطه مع ProductVariant (موجود)
- [x] Migration + Update Database (موجود)

### 🔹 Phase 2 – Backend Logic
- [x] إنشاء CartController (مُعاد تصميمه)
- [x] Implement Index (عرض السلة)
- [x] Implement AddToCart (Ajax)
- [x] Implement UpdateQuantity (Ajax)
- [x] Implement RemoveFromCart (Ajax)
- [x] حماية الكنترولر بـ Authorize
- [x] التحقق من المخزون

### 🔹 Phase 3 – Frontend (Views)
- [x] تصميم Cart UI في Views/Cart/Index.cshtml
- [x] عرض الصورة، الاسم، المقاس، اللون
- [x] أزرار زيادة، نقصان، حذف
- [x] حساب المجموع الكلي
- [x] تحسين Views/Products/Details.cshtml لإضافة المنتجات

### 🔹 Phase 4 – UX & تحسينات
- [x] Confirm dialogs
- [x] Success / Error messages
- [x] Disable buttons عند نفاد المخزون
- [x] Responsive design (Mobile)

### 🔹 Phase 5 – Validation & Security
- [x] AntiForgeryToken في جميع AJAX
- [x] التأكد أن كل CartItem يعود للمستخدم نفسه
- [x] منع أي تعديل عبر URL
- [x] تحديث _Layout.cshtml لشارة السلة

# Additional Improvements Completed

- [x] Created BaseController for global cart badge management
- [x] Implemented OrdersController with Create, Index, Details actions
- [x] Updated all views to consistent Arabic design
- [x] Added dynamic stock checking in product details
- [x] Improved error handling and user feedback
- [x] Added loading states for better UX
- [x] Ensured responsive design across all pages

### 🔹 Phase 6 – Testing & Optimization
- [ ] اختبار إضافة، تعديل، حذف، عرض السلة
- [ ] تحسين استعلامات قاعدة البيانات
- [ ] اختبار الأداء والأمان

# Admin Management System – Phases

### Phase 1 – Users & Roles
- [x] إنشاء جدول Users + Roles (موجود بالفعل)
- [x] إنشاء Seed Data للمسؤول Admin
- [x] واجهة عرض المستخدمين
- [x] واجهة إضافة / تعديل / حذف مستخدم

### Phase 2 – Categories & Brands
- [x] جدول Categories و Brands (موجود)
- [x] واجهة عرض الأقسام والماركات
- [x] واجهة إضافة / تعديل / حذف قسم أو ماركة

### Phase 3 – Products
- [ ] جدول Products + ProductVariants + ProductImages (موجود)
- [ ] واجهة عرض المنتجات 
- [ ] واجهة إضافة / تعديل / حذف منتج
- [ ] ربط المنتج بالماركة والقسم
- [ ] رفع صور متعددة وربطها بالمنتج
- [ ] إضافة ميزة اقتراح Outfit

### Phase 4 – Inventory
- [ ] عرض كمية كل Variant
- [ ] تعديل المخزون
- [ ] تقرير المخزون المنخفض

### Phase 5 – Orders
- [ ] جدول Orders + OrderItems (موجود)
- [ ] واجهة عرض الطلبات
- [ ] صفحة تفاصيل الطلب
- [ ] تعديل حالة الطلب

### Phase 6 – Filters
- [ ] جدول Sizes و Colors و PriceRanges (موجود)
- [ ] ربط الفلاتر بالمنتجات
- [ ] واجهة إدارة الفلاتر

### Phase 7 – Reports
- [ ] Dashboard إحصائي للمبيعات
- [ ] عرض المنتجات الأكثر مبيعًا
- [ ] تصدير التقارير

### Phase 8 – Settings
- [ ] تعديل الشعار والألوان
- [ ] تعديل بيانات التواصل
- [ ] تعديل سياسات الموقع
