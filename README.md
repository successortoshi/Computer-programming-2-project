# مشروع مقرر البرمجة 2 (Computer Programming 2 - C#.NET)
**رمز المقرر:** 803325-3 | **قسم الهندسة الكهربائية — جامعة الطائف**  
**أستاذ المقرر:** د. تامر أحمد فراج

---

## 1. بيانات المجموعة (Group Information)

| م | اسم الطالب الرباعي | الرقم الجامعي | الدور في المشروع |
| :---: | :--- | :---: | :--- |
| 1 | عمر عبد الرحمن محمد عبد الله | 44652257 | تصميم قاعدة البيانات + واجهات الإدخال والعرض |
| 2 | ابراهيم سعد ابراهيم الثمالي | 44450930 | بناء كلاسات OOP + عمليات التعديل والحذف والتقارير |

---

## 2. فكرة النظام (System Overview)
* **اسم النظام:** نظام إدارة مكتبة (Library Management System) — تطبيق **Console** بلغة C#.
* **وصف مختصر:** يساعد أمين المكتبة على تنظيم الكتب والأعضاء وعمليات الإعارة بدل الدفاتر الورقية. يمكن للمستخدم إضافة الكتب والأعضاء وتعديلهم وحذفهم والبحث عنهم، وإعارة كتاب لعضو (مدة الإعارة 14 يوماً) وإرجاعه، ويحسب النظام تلقائياً غرامة التأخير (ريال واحد عن كل يوم تأخير)، ويعرض إحصائيات عن حركة المكتبة.

**المميزات:**
* إدارة الكتب: عرض، بحث، إضافة، تعديل، حذف.
* إدارة الأعضاء: عرض، بحث، إضافة، تعديل، حذف.
* الإعارة والإرجاع: تُحدَّث النسخ المتاحة تلقائياً، وتُنفَّذ العمليتان داخل **Transaction** حتى لا تُحفظ إحداهما دون الأخرى.
* العمليات الحسابية والإحصائية (تُحسب داخل C#): غرامة التأخير، عدد الإعارات المتأخرة وإجمالي الغرامات، متوسط الإعارات لكل عضو، نسبة النسخ المُعارة حالياً.
* تقارير SQL: عدد إعارات كل عضو، أكثر الكتب إعارة، الكتب حسب التصنيف.

---

## 3. تصميم قاعدة البيانات (Database Schema)
* **اسم قاعدة البيانات:** `LibraryDB` (SQL Server)
* **الجداول والعلاقات:**

| الجدول | الأعمدة | المفاتيح |
| :--- | :--- | :--- |
| `Members` | MemberID, FullName, Phone, JoinDate | **PK:** MemberID |
| `Books` | BookID, Title, Author, Category, TotalCopies, AvailableCopies | **PK:** BookID |
| `Loans` | LoanID, BookID, MemberID, LoanDate, DueDate, ReturnDate | **PK:** LoanID — **FK:** BookID → Books، MemberID → Members |

* العلاقة: العضو الواحد يستعير عدة كتب، والكتاب الواحد يُعار عدة مرات؛ فجدول `Loans` يربط بين `Members` و `Books` (علاقة واحد إلى متعدد من كل جدول).
* `ReturnDate = NULL` تعني أن الكتاب ما زال معاراً.
* القيود (CHECK): عدد النسخ لا يقل عن صفر، والنسخ المتاحة لا تزيد على الإجمالي، وتاريخ الاستحقاق لا يسبق تاريخ الإعارة.

---

## 4. هيكل الكود (Code Structure)

```
src/LibraryManagement/
├── Program.cs                  نقطة البداية + الاتصال بقاعدة البيانات
├── Models/                     كلاسات OOP (تغليف + كونستركتورز + تحقق من البيانات)
│   ├── Book.cs
│   ├── Member.cs
│   ├── Loan.cs                 يحتوي حساب غرامة التأخير
│   ├── LibrarySummary.cs       الإحصائيات (المتوسط والنسبة)
│   └── Validator.cs
├── Data/                       ADO.NET
│   ├── Database.cs             نص الاتصال وإنشاء SqlConnection
│   ├── DatabaseSetup.cs        إنشاء القاعدة من ملف .sql عند أول تشغيل
│   ├── BookRepository.cs       SELECT / INSERT / UPDATE / DELETE للكتب
│   ├── MemberRepository.cs     SELECT / INSERT / UPDATE / DELETE للأعضاء
│   ├── LoanRepository.cs       الإعارة والإرجاع (Transaction)
│   └── ReportRepository.cs     التقارير والإحصائيات
└── UI/
    ├── ConsoleHelper.cs        قراءة المدخلات وطباعة الجداول
    └── LibraryMenu.cs          القوائم (كل عملية داخل try-catch)
```

* **ADO.NET:** `SqlConnection`، `SqlCommand` (مع Parameters)، `SqlDataReader`، `SqlDataAdapter` + `DataTable`، `SqlTransaction`.
* **معالجة الأخطاء:** `try-catch` للأخطاء `ArgumentException` و `InvalidOperationException` و `SqlException` وغيرها، مع رسائل مفهومة للمستخدم.

---

## 5. خطوات التشغيل (How to Run)
1. **المتطلبات:** Windows + Visual Studio 2022 مع حزمتي **.NET desktop development** و **Data storage and processing** (تثبّت SQL Server LocalDB)، أو SQL Server Express.
2. افتح الملف `src/LibraryManagement.sln` في Visual Studio.
3. **قاعدة البيانات** (اختر أحد الطريقتين):
   * **تلقائياً:** شغّل البرنامج (`F5`)، وإذا لم تكن القاعدة موجودة سيسألك هل تريد إنشاءها، اكتب `y`.
   * **يدوياً:** نفّذ الملف `database/schema_and_data.sql` في SSMS أو من نافذة **SQL Server Object Explorer** في Visual Studio.
4. **اسم السيرفر:** الافتراضي هو `(localdb)\MSSQLLocalDB`. إذا كنت تستخدم SQL Server Express فاكتب `.\SQLEXPRESS` عندما يطلب البرنامج اسماً آخر، أو غيّره في الملف `src/LibraryManagement/Data/Database.cs`.
5. شغّل البرنامج (`F5`) وجرّب عمليات العرض والإضافة والتعديل والحذف والإعارة والإرجاع والإحصائيات.

> تنبيه: إعادة تنفيذ ملف `.sql` تحذف الجداول وتنشئها من جديد بالبيانات التجريبية.

---

## 6. لقطات من تشغيل البرنامج (Screenshots)

**القائمة الرئيسية**

![Main Screen](screenshots/main_screen.png)

**عرض الكتب**

![Books List](screenshots/books_list.png)

**الإعارات الحالية وغرامات التأخير**

![Active Loans](screenshots/active_loans.png)

**الإحصائيات والتقارير**

![Statistics](screenshots/statistics.png)
