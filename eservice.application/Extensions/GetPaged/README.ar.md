# مجموعة الاستعلامات (Querying Extensions)

هذه الحزمة تقسّم منطق الاستعلام في مشروع .NET/EF Core إلى وحدات واضحة:
- Includes
- Global Search
- Filters & Range Filters
- Sorting
- Paging
- Projection (Select)
- Pipeline (تجميع الخطوات)
- Utils (أدوات مساعدة)

> الهدف: أمان (قوائم بيضاء)، أداء (Projection بدلاً من تحميل كيانات كاملة)، وقابلية صيانة.

---

## 1) GlobalSearchSpec (بحث عام)

**الفكرة:** نص واحد يتم البحث عنه بـ `LIKE %value%` على عدة أعمدة (OR بين الأعمدة).

**الخصائص:**
- `Value`: القيمة المراد البحث عنها.
- `Columns`: الأعمدة النصية المراد البحث فيها.

**مثال JSON:**
```json
{ "Value": "mohamed", "Columns": ["FullName", "Email"] }
```

**ملاحظات:**
- يفضَّل تفعيل whitelist للأعمدة.
- تُهَرَّب رموز LIKE الخاصة تلقائياً.
- الأعمدة غير النصية تُتجاهل.

---

## 2) FilterRule (فلتر مفرد)

**الفكرة:** شرط واحد على حقل واحد (قيمة واحدة).

**المشغّلات المدعومة:**
- مساواة/عدم مساواة: `"="`, `"=="`, `"!="`, `"<>"`.
- مقارنة: `">"`, `">="`, `"<"`, `"<="`.
- نصوص: `"contains"`, `"startsWith"`, `"endsWith"`.
- مجموعات: `"in"`, `"notIn"` (قائمة مفصولة بفواصل).
- null: `"isNull"`, `"isNotNull"` (لا تتطلب قيمة).

**مثال JSON:**
```json
{ "Field": "Status", "Operator": "=", "Value": "Active" }
```
```json
{ "Field": "CityId", "Operator": "in", "Value": "1,2,5" }
```

**ملاحظات:**
- التحويل للنوع الهدف يتم تلقائيًا (int/decimal/DateOnly/DateTime/bool/enum).
- يفضَّل تفعيل whitelist للحقول.
- افتراضيًا لا يدعم dot-path (يمكن توسعته).

---

## 3) RangeFilterRule (فلتر مدى)

**الفكرة:** حدود شاملة (>= From و <= To) على حقل قابل للمقارنة.

**الخصائص:**
- `Field`
- `From` (اختياري): حد أدنى شامل.
- `To` (اختياري): حد أقصى شامل.

**مثال JSON:**
```json
{ "Field": "UnitPrice", "From": "9.99", "To": "199.99" }
```
```json
{ "Field": "BirthDate", "From": "1990-01-01", "To": "2005-12-31" }
```

**ملاحظات:**
- الأنواع المدعومة: int/long/decimal/double/float/DateOnly/DateTime.
- DateOnly بصيغة "yyyy-MM-dd".
- يفضَّل تفعيل whitelist.

---

## 4) SortSpec (الفرز)

**الفكرة:** فرز بحقل واحد.

**الخصائص:**
- `Field`
- `Dir`: `"asc"` أو `"desc"`

**مثال JSON:**
```json
{ "Field": "CreatedAt", "Dir": "desc" }
```

**ملاحظات:**
- وفّر فرزًا افتراضيًا عند غيابه (مثلاً CreatedAt desc).
- تأكد أن الحقل موجود في الـ Projection النهائي.

---

## 5) SelectSpec (الإسقاط/Projection)

**الفكرة:** تحديد أعمدة كـ strings تُحوَّل إلى `Select`/تعبير إنشاء DTO.

**الصيغ المدعومة لكل بند:**
- `"Prop"`
- `"Nav.Prop"`
- `"Nav.Prop as Alias"`
- `"Nav.Prop:Alias"`

**مثال JSON:**
```json
{
  "Columns": [
    "Id",
    "FullName as name",
    "Department.Name:departmentName"
  ]
}
```

**ملاحظات:**
- يُنصح بـ whitelists لمسارات المصدر وخصائص الوجهة.
- البنود غير الصحيحة تُتجاهل بأمان.

---

## 6) IncludeSpec (تضمين بسيط)

**الفكرة:** تضمين Navigation باسم مستوى واحد (String Include).

**الخصائص:**
- `Table`: مثل `"Department"`.
- `SelectColumns`: أعمدة مقترحة للـ projection (EF Include وحده لا يقيّد الأعمدة).

**مثال JSON:**
```json
{ "Table": "Department", "SelectColumns": ["Id", "Name"] }
```

**ملاحظات:**
- مع `Select/ProjectTo` غالباً لا تحتاج Include.
- فعِّل whitelist للأسماء المسموحة.

---

## 7) ExpandedIncludeSpec (تضمين متقدّم متعدد المستويات)

**الفكرة:** مسار متعدد المستويات + اختيار أعمدة لكل مستوى + فلاتر/مدى/فرز/تجزئة على **آخر مستوى**.

**الخصائص:**
- `Path`: مثل `"Department.Manager"` أو `"Orders.Items.Product"`.
- `Alias`: اسم مفتاح الإخراج.
- `SelectColumnsByLevel`: `{ "Department": ["Id","Name"], "Manager": ["Id","FullName"] }` أو `"*"` للمستوى الأخير.
- `Filters`, `RangeFilters`, `Sort`, `Skip`, `Take`: تُطبّق على آخر مستوى.

**أمثلة JSON:**
- مستوى واحد:
```json
{
  "Path": "Department",
  "Alias": "dept",
  "SelectColumnsByLevel": { "Department": ["Id", "Name"] }
}
```
- مجموعة مع فلاتر وترتيب وتجزئة:
```json
{
  "Path": "Orders.Items",
  "Alias": "orderItems",
  "SelectColumnsByLevel": {
    "Orders": ["Id","OrderNo"],
    "Items":  ["Id","ProductId","Qty"]
  },
  "Filters": [{ "Field": "ProductId", "Operator": "in", "Value": "1001,1002" }],
  "Sort": { "Field": "Qty", "Dir": "desc" },
  "Take": 20
}
```

**ملاحظات:**
- كل عمليات (Filters/Range/Sort/Skip/Take) على **آخر مستوى فقط**.
- فعِّل whitelists لأسماء المستويات والحقول.

---

## أفضل الممارسات

- استخدم **AsNoTracking** في سيناريوهات القراءة.
- فعِّل **قوائم بيضاء (whitelists)** للأعمدة في البحث، الفلاتر، الفرز، الإسقاط.
- وفّر **فرزًا افتراضيًا** عند غيابه.
- حدّد **PageSize** أقصى (مثل 200).
- استخدم **Projection** بدلاً من Include عند عرض DTOs.
