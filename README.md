# WpfEnvManager

WPF-приложение для управления переменными среды Windows с поддержкой комментариев.

## Функционал

- Просмотр переменных среды (имя, значение, комментарий)
- Редактирование значений на уровне User и Process
- Комментарии к переменным — сохранение в JSON
- Логирование через Serilog
- MVVM-архитектура

## Стек

| Компонент | Технология |
|-----------|------------|
| Платформа | .NET 8.0, WPF |
| Архитектура | MVVM |
| DI | Microsoft.Extensions.DependencyInjection |
| Конфигурация | Microsoft.Extensions.Configuration.Json |
| MVVM Toolkit | CommunityToolkit.Mvvm |
| Логирование | Serilog + Serilog.Sinks.File |
| Хранение комментариев | JSON (System.Text.Json) |

## Запуск

Откройте решение в Visual Studio и запустите проект `WpfEnvManager`.
