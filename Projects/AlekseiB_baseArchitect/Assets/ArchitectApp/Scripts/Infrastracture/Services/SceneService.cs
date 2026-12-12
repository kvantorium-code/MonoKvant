using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ArchitectApp.Infrastracture
{
    public class SceneService
    {
        private const SceneId LoaderSceneId = SceneId.Loader;

        private static SceneLoadingView _loadingView;

        public async Task<Scene> LoadAsync(SceneId target)
        {
            if (target == LoaderSceneId)
            {
                throw new InvalidOperationException("The loader scene cannot be used as a load target.");
            }

            Scene previous = SceneManager.GetActiveScene();

            AsyncOperation loaderOperation = SceneManager.LoadSceneAsync(LoaderSceneId.ToSceneName(), LoadSceneMode.Additive);
            await WaitUntilDone(loaderOperation);

            Scene loader = SceneManager.GetSceneByName(LoaderSceneId.ToSceneName());
            SceneManager.SetActiveScene(loader);

            await Awaitable.NextFrameAsync();

            SceneLoadingView view = _loadingView;
            if (view == null)
            {
                throw new InvalidOperationException(
                    $"No {nameof(SceneLoadingView)} found in the loader scene. " +
                    "Add a SceneLoadingView component to the loader scene.");
            }

            try
            {
                view.SetMessage($"Loading '{target.ToSceneName()}'...");

                AsyncOperation operation = SceneManager.LoadSceneAsync(target.ToSceneName(), LoadSceneMode.Additive);
                operation.allowSceneActivation = false;

                while (!operation.isDone)
                {
                    if (operation.progress >= 0.9f)
                    {
                        view.SetProgress(1f);
                        operation.allowSceneActivation = true;
                    }
                    else
                    {
                        view.SetProgress(operation.progress / 0.9f);
                    }

                    await Awaitable.NextFrameAsync();
                }

                view.SetProgress(1f);

                Scene targetScene = SceneManager.GetSceneByName(target.ToSceneName());
                SceneManager.SetActiveScene(targetScene);

                if (previous.IsValid() && previous.isLoaded && previous != loader && previous != targetScene)
                {
                    await WaitUntilDone(SceneManager.UnloadSceneAsync(previous));
                }

                await WaitUntilDone(SceneManager.UnloadSceneAsync(loader));

                return targetScene;
            }
            finally
            {
                _loadingView = null;
            }
        }

        internal static void RegisterLoadingView(SceneLoadingView view)
        {
            _loadingView = view;
        }

        internal static void UnregisterLoadingView(SceneLoadingView view)
        {
            if (ReferenceEquals(_loadingView, view))
            {
                _loadingView = null;
            }
        }

        private static async Task WaitUntilDone(AsyncOperation operation)
        {
            while (!operation.isDone)
            {
                await Awaitable.NextFrameAsync();
            }
        }
    }
}
