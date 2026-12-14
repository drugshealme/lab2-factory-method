# Лаб 2. Реалізація патерну Фабричний метод

Варіант 4 — фабричний метод для створення кнопок різних стилів (Windows, iOS, Android). Кнопки створюються діалоговим вікном.

- `DialogButtonsLib` — бібліотека класів (dll): творець `Dialog` з фабричним методом `CreateButton()`, фабрики `WindowsDialog`, `IOSDialog`, `AndroidDialog` і кнопки `WindowsButton`, `IOSButton`, `AndroidButton`.
- `DialogButtonsApp` — консольна програма, яка підключає бібліотеку і показує діалог вибраного стилю.

Автор: Герус Матвій
