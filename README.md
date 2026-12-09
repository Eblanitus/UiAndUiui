# UI and UIUI

![UI and UIUI](About/Preview.png)

Тёмный плоский редизайн интерфейса для **RimWorld 1.7** с настраиваемым акцентным цветом.

## Возможности
- Стилизация главного меню, настроек, менеджера модов, экрана загрузки, всплывающих меню, слайдеров, чекбоксов и диалогов
- Настраиваемый акцентный цвет в **Mod Settings**: 7 готовых пресетов, ввод HEX, слайдеры HSV и RGB, живой предпросмотр элементов
- Цвет по умолчанию — оранжевый (`Rim Amber`, `#E8872C`)
- Переключатель стилизации ванильного главного меню

## Метаданные
- **Версия игры:** RimWorld 1.7
- **PackageId:** `krote.uianduiui`
- **Автор:** Krote

## Зависимости и порядок загрузки
- Требуется **Harmony** (`brrainz.harmony`).
- Загружать **после** `Harmony`.

## Установка
1. Скачайте репозиторий (или клонируйте его) в папку `RimWorld\Mods\UiAndUiui`:
   ```powershell
   git clone https://github.com/Eblanitus/UiAndUiui.git
   ```
2. Включите **UI and UIUI** в списке модов в игре.

## Сборка из исходников
```powershell
dotnet build Source/UiAndUiui.csproj -c Release
```
При нестандартном расположении игры укажите путь через параметр:
```powershell
dotnet build Source/UiAndUiui.csproj -c Release -p:RimWorldDir="C:\Path\To\RimWorld"
```

## Лицензия
Распространяется под лицензией [MIT](LICENSE).
