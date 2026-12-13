## 1. PERSON VA STUDENT — SHAXS VA TALABA

`Person` base classini yarating. `Person(string name)` constructori ismni
`Name` propertyga saqlasin. `Introduce()` methodi ismni ishlatib salomlashuv
chiqarsin. `Student` classi `Person`dan meros olib, `Course` propertyga ega
bo‘lsin. `Student(string name, string course)` constructori ismni
`base(name)` orqali base classga uzatsin.

`"Ali"` ismli, `"C#"` kursida o‘qiydigan student yarating. `Introduce()` ni
chaqirib, kurs nomini chiqaring.

| Tekshiruv | Kutilgan natija |
| --- | --- |
| `Introduce()` | `Salom, men Ali.` |
| `Course` | `C#` |

`Student` classi `Person`dan meros olgan `Name` va `Introduce()` dan
foydalansin; ularni `Student` ichida qayta e’lon qilmang.

## 2. EMPLOYEE, DEVELOPER VA DESIGNER — XODIM, DASTURCHI VA DIZAYNER

`Employee` base classini yarating. `Employee(string name, string department)`
constructori ism va bo‘limni `Name` va `Department` propertylariga saqlasin.
Umumiy ma’lumotlarni ko‘rsatadigan public `ShowInfo()` methodini qo‘shing.
`Developer` classi `Employee`dan meros olib, `ProgrammingLanguage` property
qo‘shsin. `Designer` ham `Employee`dan meros olib, `DesignTool` property
qo‘shsin. Derived classlarning constructorlari umumiy qiymatlarni
`base(...)` orqali base classga uzatsin va o‘ziga xos qiymatlarni saqlasin.

`Developer("Malika", "IT", "C#")` va
`Designer("Jasur", "Design", "Figma")` objectlarini yarating. Har birining
`ShowInfo()` methodini chaqirib, o‘ziga xos propertysini chiqaring.

| Tekshiruv | Kutilgan natija |
| --- | --- |
| Developerning umumiy ma’lumotlari (`ShowInfo()`) | `Malika`, `IT` |
| Developerning maxsus ma’lumoti | `C#` |
| Designerning umumiy ma’lumotlari (`ShowInfo()`) | `Jasur`, `Design` |
| Designerning maxsus ma’lumoti | `Figma` |

`Developer` va `Designer` ikkalasi ham `Employee`ning bir turi, ammo biri
ikkinchisidan meros olmasligini yodda tuting.

## 3. DEVICE VA PHONE — QURILMA VA TELEFON

`Device` base classini yarating. Qurilma modelini `private` `_model` fieldda
saqlang. Derived class ishlata olishi uchun `protected` `Model` property
taqdim eting. Tashqi kod chaqira oladigan public `ShowModel()` methodi
modelni chiqarsin.

`Phone` classini `Device`dan meros oldiring. `ShowPhoneModel()` methodi
`Model` propertydan foydalanib model nomini chiqarsin. `Phone` constructori
`Phone(string model)` ko‘rinishida bo‘lib, model nomini `base(model)` orqali
base classga uzatsin.

`Phone("Pixel")` yarating. `ShowModel()` va `ShowPhoneModel()` methodlarini
chaqiring.

| Tekshiruv | Kutilgan natija |
| --- | --- |
| Meros olingan public `ShowModel()` | `Pixel` |
| Derived class ichidagi protected `Model` | `Pixel` |
| Base classdagi private `_model` | Derived class undan bevosita foydalana olmaydi |

Quyidagi murojaatlarni **bittadan** sinab, kompilyatsiya xatosi chiqishini tekshiring.
So‘ngra har birini olib tashlab, asosiy dasturni ishga tushiring:

- `phone._model` — `private` fieldga class tashqarisidan murojaat qilib bo‘lmaydi.
- `phone.Model` — `protected` propertyga class tashqarisidan murojaat qilib bo‘lmaydi.
- `Phone` classi ichidan `_model`ga murojaat — base classning `private` fieldi
  derived classga ko‘rinmaydi.

## 4. NOTIFICATION — XABAR TURINI ANIQLASH

`Notification` base classini yarating. Unda `Title` property va qiymatni
oladigan constructor bo‘lsin. `EmailNotification` classiga `EmailAddress`,
`SmsNotification` classiga `PhoneNumber` property qo‘shing. Har ikkala derived
class constructori `Title` qiymatini `base(...)` orqali uzatsin. Email
constructori sarlavha va manzilni, SMS constructori esa sarlavha va telefon
raqamini qabul qilib, tegishli propertylarda saqlasin.

`EmailNotification("Xush kelibsiz", "ali@example.com")` va
`SmsNotification("Tasdiqlash kodi", "+998901234567")` objectlarini yarating.
Ularni `Notification` turidagi o‘zgaruvchilarda saqlang.
`is` patterni bilan uning email xabari ekanini tekshiring; mos bo‘lsa email
manzilini chiqaring. Shu objectni `as SmsNotification` orqali tekshirib,
natija `null` ekanini aniqlagandan keyingina undan foydalaning. Buni
`SmsNotification` objecti bilan ham takrorlab, `as` cast muvaffaqiyatli va
muvaffaqiyatsiz bo‘ladigan holatlarni sinang.

| Tekshiruv | Kutilgan natija |
| --- | --- |
| Email objectida `is EmailNotification email` | `true`; `ali@example.com` chiqadi |
| Email objectini `as SmsNotification` qilish | `null`; SMS propertyga murojaat qilmang |
| SMS objectini `as SmsNotification` qilish | Muvaffaqiyatli; `+998901234567` chiqadi |

`as` orqali olingan qiymatni ishlatishdan oldin `null` emasligini tekshiring.
`is` patterni mos kelgan objectni yangi turdagi o‘zgaruvchi orqali ishlatish
imkonini beradi.

## 5. ONLINE COURSE — ONLAYN KURS

`Course(string name)` base classini yarating. U kurs nomini `Name` propertyda
saqlasin. `LearningPlatform(string name)` classi platforma nomini `Name`
propertyda saqlasin. `OnlineCourse` classi `Course`dan meros olib,
`LearningPlatform` objectini `Platform` propertyda saqlasin.
`OnlineCourse(string name, LearningPlatform platform)` constructori kurs
nomini `base(name)` orqali, platforma objectini esa `Platform` propertyga
saqlasin.

`"C#"` kursini `"Online"` platformada yarating va kurs hamda platforma
nomlarini chiqaring. `OnlineCourse` — `Course`ning bir turi (`is-a`), lekin
`LearningPlatform` bilan bog‘liq (`has-a`), platformadan meros olmaydi.

| Tekshiruv | Kutilgan natija |
| --- | --- |
| Meros olingan `Name` | `C#` |
| Tarkibida saqlangan platforma nomi | `Online` |
| `OnlineCourse`ning base classi | `Course` |

`LearningPlatform` classini `sealed` deb belgilang. Undan meros oladigan
class yaratishga alohida urinib ko‘ring: kompilyatsiya xatosini kuzating,
so‘ng sinov classini olib tashlang.

C# classi faqat bitta classdan meros olishini tekshirish uchun `BaseOne`,
`BaseTwo` va ulardan ikkalasidan meros olishga urinadigan `InvalidDerived`
classlarini vaqtincha yozing. Kompilyatsiya xatosini kuzatgach, sinov
classlarini olib tashlang.
