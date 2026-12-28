# Gate Rush

لعبة موبايل بنفس فكرة Mob Control على Unity 6.3 LTS + URP.
المستودع ده فيه **الأساس التقني بس**: هيكل المشروع، الباكدجز، إعدادات المشروع، ووركفلو GitHub Actions اللي بيطلع APK لوحده.
الجيم بلاي والواجهة بيتضافوا في الدفعة الجاية بعد ما التصورات تتعتمد.

## اللي موجود دلوقتي

```
Assets/
  Editor/       BuildScript.cs  ← أمر البيلد اللي الوركفلو بينداه
  Scenes/       Bootstrap.unity ← مشهد فاضي (المشهد الحقيقي ييجي مع أول دفعة)
  Scripts/
    Core/       نواة اللعبة (حالة، ثيمات، حفظ)
    Gameplay/   المدفع، البوابات، الأعداء، القاعدة
    UI/         الشاشات والبانلز (عربي RTL)
    Data/       ScriptableObjects والأرقام
  Settings/     إعدادات URP
  Prefabs/ Art/ Audio/ Resources/
Packages/manifest.json
ProjectSettings/
.github/workflows/build-android.yml
```

## تشغيل المشروع على جهازك

1. افتح Unity Hub وثبّت **Unity 6.3 LTS (6000.3.31f1)** مع **Android Build Support** (وكمان OpenJDK و Android SDK & NDK اللي جواه).
2. Unity Hub ← Add ← اختار فولدر المشروع.
3. أول مرة يفتح، Unity هينزّل الباكدجز لوحده (URP 17.3.0) ويولّد ملفات Library وProjectSettings الناقصة. استنى لحد ما يخلص.
4. من قائمة **Gate Rush ← Build Android APK** تقدر تعمل APK محليًا، بيتحفظ في `build/Android/GateRush.apk`.

لو نسخة يونتي عندك مختلفة عن 6000.3.31f1: غيّر الرقم في `ProjectSettings/ProjectVersion.txt` لنسختك، وهيّ نفس الرقم اللي الوركفلو هيستخدمه.

## إزاي البيلد الأوتوماتيك بيشتغل

الوركفلو `.github/workflows/build-android.yml` بيشتغل لوحده مع كل push على `main`، أو يدوي من تبويب Actions ← Build Android APK ← Run workflow.
بينزّل Unity في الـrunner، يبني APK بإعدادات Android (IL2CPP / ARM64 / Portrait / حزمة `com.tarekh.gaterush`)، ويرفع الملف كـartifact اسمه **gate-rush-apk**.

### أسرار الريبو المطلوبة

GitHub ← الريبو ← Settings ← Secrets and variables ← Actions ← New repository secret، وضيف التلاتة دول:

| الاسم | القيمة |
|---|---|
| `UNITY_LICENSE` | محتوى ملف الرخصة `Unity_lic.ulf` كامل زي ما هو (مش base64). الملف ده اللي لقيته في `%PROGRAMDATA%\Unity` |
| `UNITY_EMAIL` | إيميل حساب Unity بتاعك |
| `UNITY_PASSWORD` | باسورد حساب Unity |

الملف نفسه مش بيتحفظ في الجيت ولا في الكود، بس في أسرار الريبو.

### تنزيل الـAPK

Actions ← آخر run ناجح ← تحت **Artifacts** نزّل `gate-rush-apk`، فيه ملف APK تثبته على الموبايل.

## ملاحظات مهمة

- **الـAPK دلوقتي هيفتح على شاشة فاضية** — ده طبيعي، لأن المشهد الأول لسه فاضي والجيم بلاي لسه ما اتعملش.
- **التوقيع**: الـAPK بيتوقّع بمفتاح debug. للنشر على Google Play لازم keystore خاص، وده بيتحط كأسرار (`ANDROID_KEYSTORE_BASE64` وغيرها) وقت الإصدار.
- **URP**: الباكدج متثبت، وأصول الـpipeline (`Assets/Settings`) بتتعمل وتتربط مع أول مشهد فيه رندر حقيقي.
- **الألوان**: كل الألوان هتطلع من أصل ثيم واحد (ScriptableObject)، مفيش ألوان هارد كود في السكربتات.
- **اللغة**: الواجهة عربي RTL افتراضي، مع إنجليزي حسب لغة الجهاز، والدارك مود هو الافتراضي.
- **اسم الحزمة** `com.tarekh.gaterush` قابل للتغيير من `Assets/Editor/BuildScript.cs`.
