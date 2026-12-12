# Сервис загрузки сцен

## Цель и границы

Реализовать `SceneService` с API `LoadAsync`, генератор enum идентификаторов сцен из Build Settings и заглушку экрана загрузки на сцене `loader`. VContainer-регистрация сервиса и передача управления из `boot` не входят в задачу.

## Контекст и выполнение

- Добавлен `SceneId` — enum, генерируемый из включённых сцен Build Settings, и `SceneIdExtensions.ToSceneName()`. Генератор — `SceneIdGenerator` (меню `ArchitectApp/Generate SceneId Enum`), редакторный скрипт в `Editor`-папке; результат — `Services/Scenes/SceneId.cs`.
- `SceneService.LoadAsync(SceneId)` загружает сцену `loader` аддитивно, затем целевую сцену с отчётом прогресса (`allowSceneActivation = false` до 100 %), после чего выгружает предыдущую сцену и `loader`, активирует целевую. Загрузка и выгрузка управляются напрямую через `AsyncOperation` (`progress`, `isDone`, `allowSceneActivation`).
- Связь с UI — через класс `SceneLoadingView` (MonoBehaviour) и временный статический реестр на `SceneService`; view на сцене `loader` регистрируется в `Awake`.
- Экран загрузки свёрстан на сцене `loader`: `Canvas` (Screen Space Overlay, CanvasScaler 1920×1080) содержит `Background`, `ProgressBar/Fill`, `Message` и `Percent`. Ссылки на `Text` и `Image` переданы в `SceneLoadingView` через `[SerializeField]`; Canvas в рантайме не создаётся.

## Проверка и ограничения

- Batch-компиляция через `unity run` недоступна, так как проект открыт в запущенном редакторе. `unity recompile` завершился таймаутом из-за Play Mode, но `script recompile_status` подтвердил завершённую компиляцию без ошибок.
- Сцена `loader` успешно импортирована и загружена редактором после правок; ошибок разбора YAML и ссылок на компоненты в журнале нет.
- Статический реестр `SceneLoadingView` — временное решение до подключения VContainer; перенос сервиса в project scope и инъекция view входят в отдельную задачу. Ручная проверка Play Mode не выполнялась.
