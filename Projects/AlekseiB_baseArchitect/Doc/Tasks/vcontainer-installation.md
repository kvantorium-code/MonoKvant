# Подключение VContainer и UniTask

## Цель и границы

Добавить VContainer и UniTask как пакетные UPM Git-зависимости ArchitectApp. Настройка composition roots и bindings, а также замена временных `ServiceLocator` и `Awaitable` не входят в задачу.

## Источники и решения

- Версия Unity: 6000.5.3f1.
- VContainer добавлен через UPM Git URL `https://github.com/hadashiA/VContainer.git?path=VContainer/Assets/VContainer#1.19.0`. Версия `1.17.0` не компилируется в Unity 6000.5.3f1: `Object.GetInstanceID()` помечен устаревшим с ошибкой CS0619 и заменён на `GetEntityId` в следующих версиях пакета.
- UniTask добавлен через UPM Git URL `https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask#2.5.11`.
- Существующий код инфраструктуры и сцен не изменялся.

## Проверка и ограничения

- Unity CLI в batch mode успешно разрешил зависимости; `Packages/packages-lock.json` фиксирует Git-пакеты `jp.hadashikick.vcontainer` `1.19.0` и `com.cysharp.unitask` `2.5.11` с тегами и хешами.
- `VContainer.dll`, `VContainer.Editor.dll`, сборки UniTask и `Assembly-CSharp.dll` скомпилированы без ошибок; batch mode завершился с кодом 0.
- В логе осталось существующее предупреждение CS4014 в `EntryPoint.cs` (29, 13) о неожидаемом вызове `LoadAsync`.
- Composition roots, bindings, замена временных решений и ручная проверка Play Mode не выполнялись, поскольку не входят в задачу.
