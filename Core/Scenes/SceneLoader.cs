using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;

namespace Kiskovi.Core
{
    public class SceneLoadRequestSignal
    {
        public SceneEnum scene;
        public bool force = false;
        public float delayTime = 0f;
    }

    public class ReloadSceneSignal
    {
        public Action betweenReload;

        public ReloadSceneSignal(Action reload = null)
        {
            betweenReload = reload;
        }
    }

    internal class SceneLoader : MonoBehaviour
    {
        [SerializeField]
        private GameObject loadingPanel;

        [SerializeField]
        private Animator animator;

        [SerializeField]
        private float beforeLoadAnimationTime = 1f;

        [SerializeField]
        private float afterLoadAnimationTime = 1f;

        [SerializeField]
        private Image backgroundImage;

        [SerializeField]
        private GameObject uiBlock;

        [SerializeField]
        private TriggerAction onSceneChange;

        [SerializeField]
        private TriggerAction onLoadingStart;

        [SerializeField]
        private TriggerAction onLoadingEnd;

        [SerializeField]
        private ActionList _onSceneChangeActions = new();

        [SerializeField]
        private ActionList _onLoadingStartActions = new();

        [SerializeField]
        private ActionList _onLoadingEndActions = new();

        private static readonly string DE_LOAD_DEFAULT = "deLoad";
        private static readonly string DE_LOAD_NONE = "deLoad_none";
        private static readonly string LOAD_DEFAULT = "Load";
        private static readonly string LOAD_NONE = "Load_none";

        private static AssetReference lastScreenLoaded;
        private static SceneEnum lasSceneEnumLoaded;
        private static SceneEnum sceneBeingLoaded = SceneEnum.None;
        private SceneProvider _sceneProvider;
        private SignalBus _signalBus;

        private static SceneLoader Instance;

        private ITimeManager _timeManager;

        [Inject]
        internal void Initialize(
            SceneProvider sceneProvider,
            SignalBus signalBus,
            ITimeManager timeManager,
            DiContainer container
        ) //ITimeManager timeManager,
        {
            _timeManager = timeManager;
            _sceneProvider = sceneProvider;
            _signalBus = signalBus;
            _onSceneChangeActions.Inject(container);
            _onLoadingStartActions.Inject(container);
            _onLoadingEndActions.Inject(container);
        }

        private void Start()
        {
            SetInstance(this);
            if (uiBlock != null)
                uiBlock.SetActive(false);
            _signalBus.Subscribe<SceneLoadRequestSignal>(OnSceneLoadRequest);
            _signalBus.Subscribe<ReloadSceneSignal>(OnReload);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Debug.LogWarning("SceneLoaderDestroyed");
            }
            _signalBus.TryUnsubscribe<SceneLoadRequestSignal>(OnSceneLoadRequest);
            _signalBus.TryUnsubscribe<ReloadSceneSignal>(OnReload);
        }

        public static bool IsSceneLoaded(SceneEnum sceneEnum)
        {
            return lasSceneEnumLoaded == sceneEnum;
        }

        private static void SetInstance(SceneLoader instance)
        {
            if (Instance == null)
            {
                Instance = instance;
                DontDestroyOnLoad(instance.gameObject);
                sceneBeingLoaded = SceneEnum.None;
                if (Instance.loadingPanel != null)
                    Instance.loadingPanel.SetObjectActive(false);
            }
            else
            {
                Destroy(instance.loadingPanel);
                Destroy(instance);
            }
        }

        private void OnReload(ReloadSceneSignal signal)
        {
            StartCoroutine(ReLoadSceneAsync(signal.betweenReload));
        }

        private void OnSceneLoadRequest(SceneLoadRequestSignal signal)
        {
            Debug.Log("Load Scene by index: " + signal.scene);
            if (!signal.force && sceneBeingLoaded == signal.scene) //|| index == SceneManager.GetActiveScene().buildIndex
            {
                Debug.Log("sceneIndex is the same as the loadingScreen: " + sceneBeingLoaded);
                return;
            }
            sceneBeingLoaded = signal.scene;
            _LoadScene(signal.scene, signal.delayTime);
        }

        private void _LoadScene(SceneEnum sceneIndex, float delayTime)
        {
            lasSceneEnumLoaded = sceneIndex;
            ObjectsVisibilityManager.Clear();
            StartCoroutine(LoadAsynchronously(sceneIndex, delayTime));
        }

        IEnumerator LoadWithotAnimationAsyncronosly(SceneEnum sceneIndex, float delayTime)
        {
            yield return BeforeLoad(delayTime, DE_LOAD_NONE, beforeLoadAnimationTime);
            Debug.Log("Load Scene started: " + sceneIndex);
            lastScreenLoaded = _sceneProvider.GetScene(sceneIndex);
            yield return lastScreenLoaded.LoadSceneAsync(LoadSceneMode.Single);
            yield return AfterLoad(LOAD_NONE, afterLoadAnimationTime);
        }

        IEnumerator LoadAsynchronously(SceneEnum sceneIndex, float delayTime)
        {
            lasSceneEnumLoaded = sceneIndex;
            yield return BeforeLoad(delayTime, DE_LOAD_DEFAULT, beforeLoadAnimationTime);
            Debug.Log("Load Scene started: " + sceneIndex);
            var scene = _sceneProvider.GetScene(sceneIndex);
            if (scene != null)
            {
                AsyncOperationHandle<SceneInstance> handle = Addressables.LoadSceneAsync(
                    scene,
                    LoadSceneMode.Single
                );
                yield return handle;

                if (handle.Status == AsyncOperationStatus.Succeeded)
                    lastScreenLoaded = scene;
                else
                    Debug.LogError("There was a problem loading the scene");
            }
            else
            {
                Debug.LogError("There was a problem loading the scene, because it is null");
            }
            yield return AfterLoad(LOAD_DEFAULT, afterLoadAnimationTime);
        }

        IEnumerator ReLoadSceneAsync(Action betweenReload)
        {
            var currentScene = sceneBeingLoaded;
            yield return LoadAsynchronously(SceneEnum.None, 0f);
            betweenReload?.Invoke();
            yield return LoadAsynchronously(currentScene, 0f);
        }

        IEnumerator BeforeLoad(float delayTime, string deloadTriggerName, float animationTime)
        {
            if (uiBlock != null)
                uiBlock.SetActive(true);
            if (loadingPanel != null)
                loadingPanel.SetObjectActive(true);
            yield return new WaitForSecondsRealtime(delayTime);
            if (animator != null)
                animator.SetTrigger(deloadTriggerName);
            if (_onLoadingStartActions.HasActions)
                _onLoadingStartActions.Execute();
            else if (onLoadingStart != null)
                onLoadingStart.Trigger();

            if (_onSceneChangeActions.HasActions)
                _onSceneChangeActions.Execute();
            else if (onSceneChange != null)
                onSceneChange.Trigger();

            yield return new WaitForSecondsRealtime(animationTime);
            _timeManager.SetStableTimePausePanel(true);
            if (animator != null)
                animator.ResetTrigger(deloadTriggerName);
        }

        IEnumerator AfterLoad(string loadTrigger, float animationDelay)
        {
            yield return new WaitForSecondsRealtime(animationDelay);
            _timeManager.ResetStableTime();
            if (uiBlock != null)
                uiBlock.SetActive(false);
            if (animator != null)
                animator.SetTrigger(loadTrigger);
            if (_onLoadingEndActions.HasActions)
                _onLoadingEndActions.Execute();
            else if (onLoadingEnd != null)
                onLoadingEnd.Trigger();
            yield return new WaitForSecondsRealtime(animationDelay);
            if (loadingPanel != null)
                loadingPanel.SetObjectActive(false);
            if (animator != null)
                animator.ResetTrigger(loadTrigger);
        }
    }
}
