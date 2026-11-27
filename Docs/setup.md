# הוראות הקמה מהירות

## דרישות
- Visual Studio 2026 (או 2022 עם תמיכה ב-.NET 10) או Rider, עם תמיכה ב-.NET MAUI וב-ASP.NET
- .NET 10 SDK

## 1. קובץ המודל
הקובץ לא נמצא בגיט בגלל הגודל (כ-14MB).

1. להוריד את `mobilenetv2-12.onnx` מ-ONNX Model Zoo:
   https://github.com/onnx/models/tree/main/validated/vision/classification/mobilenet/model
2. לשים אותו ב-`FinalProjectXX/MauiApps/VisionLearn.Server/MLModels/mobilenetv2-12.onnx`

קובץ התוויות `imagenet_labels.json` כבר נמצא באותה תיקייה.

## 2. הרצת השרת
```
cd FinalProjectXX/MauiApps/VisionLearn.Server
dotnet run --launch-profile http
```
השרת עולה ב-http://localhost:5080. בהפעלה הראשונה נוצרים `visionlearn.db`, תיקיית `Uploads` ומשתמש הדגמה:
- שם משתמש: `demo`
- סיסמה: `Demo1234`

את ה-API אפשר לבדוק עם `VisionLearn.Server.http`.

## 3. הרצת האפליקציה
לפתוח את `FinalProjectXX/MauiApps/MauiApps.sln`, להגדיר את שני הפרויקטים להרצה ביחד ולהריץ על אמולטור אנדרואיד או Windows Machine.

| איפה רצה האפליקציה | כתובת השרת (AppConfig.cs) |
|---|---|
| אמולטור אנדרואיד | http://10.0.2.2:5080 |
| Windows / iOS Simulator | http://localhost:5080 |
| טלפון אמיתי | http://IP-של-המחשב:5080 + פרופיל `lan` בשרת + פתיחת הפורט ב-Firewall |

## 4. השאילתות (Queries)
הטבלאות נוצרות אוטומטית ע"י EF Core. כדי לבדוק את הנתונים: לפתוח את `visionlearn.db` ב-DBeaver ולהריץ את הקבצים בתיקייה `Queries` (מ-02 עד 05). הקובץ 01 יוצר את הטבלאות ידנית בבסיס נתונים ריק.

## תקלות נפוצות
- **השרת לא עולה ומופיעה הודעה על mobilenetv2-12.onnx** – הקובץ לא במקום (שלב 1).
- **"אין חיבור לשרת" באמולטור** – לוודא שהשרת רץ ושהכתובת היא 10.0.2.2 ולא localhost.
- **"צריך להתחבר מחדש"** – הטוקן פג (אחרי 7 ימים) או שהמפתח ב-appsettings.json השתנה.
