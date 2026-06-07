# UniViewer

Мобільний застосунок для Android, що відкриває файли різних форматів через один інтерфейс. Усе локально, без реєстрації та реклами.

## Як працює

Файл копіюється у кеш, тип визначається за розширенням і за магічними байтами (для ZIP-контейнерів — за вмістом). Далі обробник конвертує файл у PDF або рендерить вміст напряму, після чого відкривається переглядач. Архіви показуються деревом — вкладений файл відкривається у тому самому переглядачі.

Підтримувані формати:

- Документи: PDF, DOCX/DOC/DOTX/DOTM/DOT, RTF, DJVU (метадані)
- Таблиці: XLSX/XLS/XLSM/XLTX/XLTM, CSV
- Презентації: PPTX/PPSX/POTX/PPTM
- Текст і розмітка: TXT, LOG, MD, INI, CONF, JSON, XML, HTML, CSS
- Код (підсвічування синтаксису): CS, JS, TS, JSX, TSX, PY, JAVA, C/CPP/H/HPP, KT, SWIFT, SQL, RB, GO, RS, PHP
- Зображення: JPG, PNG, BMP, GIF
- Електронні книги: DJVU
- Шрифти: TTF, OTF (рендеряться як specimen-аркуш)
- Архіви: ZIP, RAR (RAR4/RAR5)

## Передумови

- .NET SDK 10.0.200+
- MAUI workload: `dotnet workload install maui-android`
- Android SDK platform 36, build-tools 36.x
- JDK 17+
- Syncfusion Community License Key у `src/UniViewer.Presentation/Resources/Raw/syncfusion.license.txt`

## Запуск на пристрої або емуляторі

```bash
dotnet build src/UniViewer.Presentation -f net10.0-android -c Debug -t:Install
adb shell monkey -p ua.kpi.uniViewer -c android.intent.category.LAUNCHER 1
```

Якщо після `pm clear` падає на старті — додай `-p:EmbedAssembliesIntoApk=true`.

## Збірка релізного APK

Без підпису (для локальної перевірки):

```bash
dotnet publish src/UniViewer.Presentation -c Release -f net10.0-android
```

Артефакт: `src/UniViewer.Presentation/bin/Release/net10.0-android/publish/ua.kpi.uniViewer-Signed.apk` (~80 МБ, AOT увімкнено).

З власним keystore (для дистрибуції):

```bash
keytool -genkeypair -v \
  -keystore ~/keys/uniViewer-release.keystore \
  -alias uniViewer -keyalg RSA -keysize 2048 -validity 25000 \
  -dname "CN=UniViewer, O=KPI, L=Kyiv, S=Kyiv, C=UA"

export ANDROID_KEYSTORE=~/keys/uniViewer-release.keystore
export ANDROID_KEYSTORE_PASS=<store-password>
export ANDROID_KEY_ALIAS=uniViewer
export ANDROID_KEY_PASS=<key-password>

dotnet publish src/UniViewer.Presentation -c Release -f net10.0-android \
  -p:AndroidPackageFormat=apk \
  -p:AndroidKeyStore=true \
  -p:AndroidSigningKeyStore="$ANDROID_KEYSTORE" \
  -p:AndroidSigningStorePass="$ANDROID_KEYSTORE_PASS" \
  -p:AndroidSigningKeyAlias="$ANDROID_KEY_ALIAS" \
  -p:AndroidSigningKeyPass="$ANDROID_KEY_PASS"
```

Для Google Play — замість `apk` вказати `aab`.

Перевірка підпису:

```bash
apksigner verify --verbose --print-certs <шлях до APK>
```

Версіонування — у `src/UniViewer.Presentation/UniViewer.Presentation.csproj`: `ApplicationDisplayVersion` (видима користувачеві) і `ApplicationVersion` (ціле число, інкрементувати з кожним релізом).

## Структура проекту

```
src/UniViewer.Domain          сутності, value-об'єкти, доменні інтерфейси
src/UniViewer.Application     юзкейси, DTO, інтерфейси сервісів
src/UniViewer.Infrastructure  читачі файлів, конвертери, SQLite-репозиторії
src/UniViewer.Presentation    MAUI-застосунок: Views, ViewModels, DI
tests/UniViewer.Tests         юніт-тести Domain та Application
```

## Тести

```bash
dotnet test
```
