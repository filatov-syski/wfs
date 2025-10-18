# AquaFlowViz — Визуализация схемы фильтрации питьевой воды (WPF, .NET 8)

Новое приложение для Windows (Visual Studio 2022), построенное сразу как **GitHub‑репозиторий**.
Визуализирует вашу схему: K1 → ОК → F1 (дренаж #1) → F2 → F3 (дренаж #2*) → НД → AS → NF (пермеат/концентрат + дренаж #3) → MIN → UV → Бак → Насос → Питьевые стояки.

## Возможности
- Интерактивная схема на Canvas: основной поток, пермеат, концентрат, дренажи (цветная легенда).
- Зум (– / 100% / +), прокрутка.
- Кликабельные узлы с панелью деталей (назначение, обслуживание, примечания).
- Данные вынесены в `Data/plant.json` → редактируйте без перекомпиляции.
- Авто‑раскладка: вертикальный «ствол» + правые отводы для дренажей/концентрата.

## Быстрый старт
1. Установите **.NET 8 SDK** и **Visual Studio 2022** (*Desktop development with .NET*).
2. Откройте `AquaFlowViz.sln`.
3. Запустите `Debug | Any CPU`.

## Структура
- `AquaFlowViz.sln` — решение
- `AquaFlowViz/` — WPF‑проект
  - `Data/plant.json` — описание узлов и связей
  - `Models/` — модели (Component, Connection, PlantData)
  - `ViewModels/` — VM (PlantVM, авто‑раскладка, масштаб)
  - `Views/` — (необязательно, можно добавить редактор)
  - `MainWindow.xaml` — UI (канва, легенда, панель деталей)

## Схема данных
- `components[]`: `id`, `name`, `type` (Valve|CheckValve|Strainer|Cartridge|Pump|Dosing|Nanofiltration|Mineralizer|UV|Tank|ServicePump|Distribution|Drain|Junction), `details`, `hasDrain`, `service?`, `notes?`  
- `connections[]`: `from`, `to`, `kind` (Main|Permeate|Concentrate|Drain)

## Идеи расширения
- Стрелочные маркеры/толщина по расходу, экспорт PNG/PDF, drag&drop узлов, мониторинг параметров (давление/расход/TDS) с тревогами.

Лицензия: MIT
