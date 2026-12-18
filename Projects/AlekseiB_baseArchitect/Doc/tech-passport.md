# Технический паспорт

## Окружение

| Компонент | Состояние |
| --- | --- |
| Проект | ArchitectApp, Unity-проект в составе многопроектного репозитория |
| Версия Unity | Источник истины: `ProjectSettings/ProjectVersion.txt` |
| Render pipeline | Universal Render Pipeline `17.3.0` в манифесте |
| Сцена в Build Settings | `Assets/Scenes/SampleScene.unity` |
| Целевые платформы | Не определены в документации проекта |

## Зависимости

Версии и полный список прямых зависимостей находятся в `Packages/manifest.json`, разрешённые версии — в `Packages/packages-lock.json` после восстановления пакетов.

| Зависимость | Состояние |
| --- | --- |
| Input System | `com.unity.inputsystem` `1.17.0`, указан в манифесте и конфигурации Build Settings |
| Unity Test Framework | `com.unity.test-framework` `1.6.0`, указан в манифесте |
| VContainer | `jp.hadashikick.vcontainer` `1.19.0`, подключён через UPM Git-зависимость; bindings не настроены |
| UniTask | `com.cysharp.unitask` `2.5.11`, подключён через UPM Git-зависимость |
| MCP for Unity | `com.coplaydev.unity-mcp`, Git-зависимость; настройка клиента выполняется отдельно в редакторе |
| Unity CLI | Инструмент для работы с Unity; проверка и установка описаны в `Setup/README.md` |

Обновляйте паспорт при изменении окружения, значимых зависимостей и точек входа; не перечисляйте в нём неподтверждённые установки.
