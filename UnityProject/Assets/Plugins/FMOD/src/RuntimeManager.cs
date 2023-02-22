using System;
using System.Collections.Generic;
using System.Collections;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

#if UNITY_ADDRESSABLES_EXIST
using UnityEngine.AddressableAssets;
#endif

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace FMODUnity {

    public enum OutputSystem {
        PC, VR,
    }
    
    public class OutputVars {
        
        public static OutputVars PC { get; set; }
        public static OutputVars VR { get; set; }

        public OutputSystem Output { get; }
        public FMOD.Studio.System StudioSystem { get; }
        public FMOD.System CoreSystem { get; }
        public Dictionary<FMOD.GUID, FMOD.Studio.EventDescription> CachedDescriptions { get; }
        public Dictionary<string, RuntimeManager.LoadedBank> LoadedBanks { get; } = new Dictionary<string, RuntimeManager.LoadedBank>();

        public OutputVars(OutputSystem output, FMOD.Studio.System studioSystem, FMOD.System coreSystem, Dictionary<FMOD.GUID, FMOD.Studio.EventDescription> cachedDescriptions) {
            Output = output;
            StudioSystem = studioSystem;
            CoreSystem = coreSystem;
            CachedDescriptions = cachedDescriptions;
        }

    }

    [AddComponentMenu("")]
    public class RuntimeManager : MonoBehaviour {
        
        public const string BankStubPrefix = "bank stub:";

        private static SystemNotInitializedException initException = null;
        public static RuntimeManager instance { get; private set; }

        private Platform currentPlatform;
        private FMOD.DEBUG_CALLBACK debugCallback;
        private FMOD.SYSTEM_CALLBACK errorCallback;

        private Dictionary<OutputSystem, OutputVars> outputVars;

        private FMOD.DSP mixerHead;
        private bool isMuted = false;
        
        private List<string> sampleLoadRequests = new List<string>();

        private List<AttachedInstance> attachedInstances = new List<AttachedInstance>(128);

#if UNITY_EDITOR
        public List<FMOD.Studio.EventInstance> eventPositionWarnings = new List<FMOD.Studio.EventInstance>();
#endif

        private bool listenerWarningIssued = false;

        protected bool isOverlayEnabled = false;
        private FMODRuntimeManagerOnGUIHelper overlayDrawer = null;
        private Rect windowRect = new Rect(10, 10, 300, 300);

        private string lastDebugText;
        private float lastDebugUpdate = 0;

        private int loadingBanksRef = 0;

        public static bool IsMuted {
            get {
                return Instance.isMuted;
            }
        }

        public static Dictionary<OutputSystem, OutputVars> OutputVars {
            get {
                return Instance.outputVars;
            }
        }

        [AOT.MonoPInvokeCallback(typeof(FMOD.DEBUG_CALLBACK))]
        private static FMOD.RESULT DEBUG_CALLBACK(FMOD.DEBUG_FLAGS flags, IntPtr filePtr, int line, IntPtr funcPtr, IntPtr messagePtr) {
            FMOD.StringWrapper file = new FMOD.StringWrapper(filePtr);
            FMOD.StringWrapper func = new FMOD.StringWrapper(funcPtr);
            FMOD.StringWrapper message = new FMOD.StringWrapper(messagePtr);

            if (flags == FMOD.DEBUG_FLAGS.ERROR) {
                RuntimeUtils.DebugLogError(string.Format(("[FMOD] {0} : {1}"), (string)func, (string)message));
            }
            else if (flags == FMOD.DEBUG_FLAGS.WARNING) {
                RuntimeUtils.DebugLogWarning(string.Format(("[FMOD] {0} : {1}"), (string)func, (string)message));
            }
            else if (flags == FMOD.DEBUG_FLAGS.LOG) {
                RuntimeUtils.DebugLog(string.Format(("[FMOD] {0} : {1}"), (string)func, (string)message));
            }
            return FMOD.RESULT.OK;
        }

        [AOT.MonoPInvokeCallback(typeof(FMOD.SYSTEM_CALLBACK))]
        private static FMOD.RESULT ERROR_CALLBACK(IntPtr system, FMOD.SYSTEM_CALLBACK_TYPE type, IntPtr commanddata1, IntPtr commanddata2, IntPtr userdata) {
            FMOD.ERRORCALLBACK_INFO callbackInfo = (FMOD.ERRORCALLBACK_INFO)FMOD.MarshalHelper.PtrToStructure(commanddata1, typeof(FMOD.ERRORCALLBACK_INFO));

            // Filter out benign expected errors.
            if ((callbackInfo.instancetype == FMOD.ERRORCALLBACK_INSTANCETYPE.CHANNEL || callbackInfo.instancetype == FMOD.ERRORCALLBACK_INSTANCETYPE.CHANNELCONTROL)
                && callbackInfo.result == FMOD.RESULT.ERR_INVALID_HANDLE) {
                return FMOD.RESULT.OK;
            }
            if (callbackInfo.instancetype == FMOD.ERRORCALLBACK_INSTANCETYPE.STUDIO_EVENTINSTANCE
                && callbackInfo.functionname == "EventInstance::set3DAttributes"
                && callbackInfo.result == FMOD.RESULT.ERR_INVALID_HANDLE) {
                return FMOD.RESULT.OK;
            }

            RuntimeUtils.DebugLogError(string.Format("[FMOD] {0}({1}) returned {2} for {3} (0x{4}).",
                (string)callbackInfo.functionname, (string)callbackInfo.functionparams, callbackInfo.result, callbackInfo.instancetype, callbackInfo.instance.ToString("X")));
            return FMOD.RESULT.OK;
        }

        private static RuntimeManager Instance {
            get {
                if (initException != null) {
                    throw initException;
                }

                if (!Application.isPlaying) {
                    Debug.LogError("[FMOD] RuntimeManager accessed outside of runtime. Do not use RuntimeManager for Editor-only functionality, create your own System objects instead.");
                }

                if (instance == null) {
                    FMOD.RESULT initResult = FMOD.RESULT.OK; // Initialize can return an error code if it falls back to NO_SOUND, throw it as a non-cached exception

                    // When reloading scripts the static instance pointer will be cleared, find the old manager and clean it up
                    foreach (RuntimeManager manager in Resources.FindObjectsOfTypeAll<RuntimeManager>()) {
                        DestroyImmediate(manager.gameObject);
                    }

                    var gameObject = new GameObject("FMOD.UnityIntegration.RuntimeManager");
                    instance = gameObject.AddComponent<RuntimeManager>();

                    if (Application.isPlaying) // This class is used in edit mode by the Timeline auditioning system
                    {
                        DontDestroyOnLoad(gameObject);
                    }
                    gameObject.hideFlags = HideFlags.HideAndDontSave;

                    try {
                        RuntimeUtils.EnforceLibraryOrder();

                        #if UNITY_ANDROID && !UNITY_EDITOR
                        // First, obtain the current activity context
                        AndroidJavaObject activity = null;
                        using (var activityClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                        {
                            activity = activityClass.GetStatic<AndroidJavaObject>("currentActivity");
                        }

                        using (var fmodJava = new AndroidJavaClass("org.fmod.FMOD"))
                        {
                            if (fmodJava != null)
                            {
                                fmodJava.CallStatic("init", activity);
                            }
                            else
                            {
                                RuntimeUtils.DebugLogWarning("[FMOD] Cannot initialize Java wrapper");
                            }
                        }
                        #endif

                        initResult = instance.Initialize();
                    }
                    catch (Exception e) {
                        initException = e as SystemNotInitializedException;
                        if (initException == null) {
                            initException = new SystemNotInitializedException(e);
                        }
                        throw initException;
                    }

                    if (initResult != FMOD.RESULT.OK) {
                        throw new SystemNotInitializedException(initResult, "Output forced to NO SOUND mode");
                    }
                }
                return instance;
            }
        }

        public struct LoadedBank {
            public FMOD.Studio.Bank Bank;
            public int RefCount;
        }

        // Explicit comparer to avoid issues on platforms that don't support JIT compilation
        private class GuidComparer : IEqualityComparer<FMOD.GUID> {
            bool IEqualityComparer<FMOD.GUID>.Equals(FMOD.GUID x, FMOD.GUID y) {
                return x.Equals(y);
            }

            int IEqualityComparer<FMOD.GUID>.GetHashCode(FMOD.GUID obj) {
                return obj.GetHashCode();
            }
        }

        private void CheckInitResult(FMOD.RESULT result, string cause) {
            if (result != FMOD.RESULT.OK) {
                ReleaseStudioSystem();
                throw new SystemNotInitializedException(result, cause);
            }
        }

        private void ReleaseStudioSystem() {
            foreach ((OutputSystem key, OutputVars value) in outputVars) {
                if (value.StudioSystem.isValid()) {
                    value.StudioSystem.release();
                    value.StudioSystem.clearHandle();
                }
            }
        }

        private FMOD.RESULT Initialize() {
            #if UNITY_EDITOR
            EditorApplication.playModeStateChanged += HandlePlayModeStateChange;
            AppDomain.CurrentDomain.DomainUnload += HandleDomainUnload;
            #endif // UNITY_EDITOR

            FMOD.RESULT result = FMOD.RESULT.OK;
            FMOD.RESULT initResult = FMOD.RESULT.OK;
            Settings fmodSettings = Settings.Instance;
            currentPlatform = fmodSettings.FindCurrentPlatform();

            int sampleRate = currentPlatform.SampleRate;
            int realChannels = Math.Min(currentPlatform.RealChannelCount, 256);
            int virtualChannels = currentPlatform.VirtualChannelCount;
            uint dspBufferLength = (uint)currentPlatform.DSPBufferLength;
            int dspBufferCount = currentPlatform.DSPBufferCount;
            FMOD.SPEAKERMODE speakerMode = currentPlatform.SpeakerMode;
            FMOD.OUTPUTTYPE outputType = currentPlatform.GetOutputType();

            FMOD.ADVANCEDSETTINGS advancedSettings = new FMOD.ADVANCEDSETTINGS();
            advancedSettings.randomSeed = (uint)DateTime.UtcNow.Ticks;
            advancedSettings.maxAT9Codecs = GetChannelCountForFormat(CodecType.AT9);
            advancedSettings.maxFADPCMCodecs = GetChannelCountForFormat(CodecType.FADPCM);
            advancedSettings.maxOpusCodecs = GetChannelCountForFormat(CodecType.Opus);
            advancedSettings.maxVorbisCodecs = GetChannelCountForFormat(CodecType.Vorbis);
            advancedSettings.maxXMACodecs = GetChannelCountForFormat(CodecType.XMA);

            SetThreadAffinities(currentPlatform);

            currentPlatform.PreSystemCreate(CheckInitResult);

            #if UNITY_EDITOR || DEVELOPMENT_BUILD
            debugCallback = new FMOD.DEBUG_CALLBACK(DEBUG_CALLBACK);
            result = FMOD.Debug.Initialize(fmodSettings.LoggingLevel, FMOD.DEBUG_MODE.CALLBACK, debugCallback, null);
            if (result == FMOD.RESULT.ERR_UNSUPPORTED) {
                RuntimeUtils.DebugLogWarning("[FMOD] Unable to initialize debug logging: Logging will be disabled.\nCheck the Import Settings of the FMOD libs to enable the logging library.");
            }
            else {
                CheckInitResult(result, "FMOD.Debug.Initialize");
            }
            #endif

            FMOD.Studio.INITFLAGS studioInitFlags = FMOD.Studio.INITFLAGS.NORMAL | FMOD.Studio.INITFLAGS.DEFERRED_CALLBACKS;
            /*if (currentPlatform.IsLiveUpdateEnabled) {
                studioInitFlags |= FMOD.Studio.INITFLAGS.LIVEUPDATE;
                advancedSettings.profilePort = (ushort)currentPlatform.LiveUpdatePort;
            }*/

            retry:
            result = FMOD.Studio.System.create(out var studioSystemPC);
            CheckInitResult(result, "FMOD.Studio.System.create");

            result = studioSystemPC.getCoreSystem(out var coreSystemPC);
            CheckInitResult(result, "FMOD.Studio.System.getCoreSystem");

            result = coreSystemPC.setOutput(outputType);
            CheckInitResult(result, "FMOD.System.setOutput");

            result = coreSystemPC.setSoftwareChannels(realChannels);
            CheckInitResult(result, "FMOD.System.setSoftwareChannels");

            result = coreSystemPC.setSoftwareFormat(sampleRate, speakerMode, 0);
            CheckInitResult(result, "FMOD.System.setSoftwareFormat");

            if (dspBufferLength > 0 && dspBufferCount > 0) {
                result = coreSystemPC.setDSPBufferSize(dspBufferLength, dspBufferCount);
                CheckInitResult(result, "FMOD.System.setDSPBufferSize");
            }

            result = coreSystemPC.setAdvancedSettings(ref advancedSettings);
            CheckInitResult(result, "FMOD.System.setAdvancedSettings");

            if (fmodSettings.EnableErrorCallback) {
                errorCallback = new FMOD.SYSTEM_CALLBACK(ERROR_CALLBACK);
                result = coreSystemPC.setCallback(errorCallback, FMOD.SYSTEM_CALLBACK_TYPE.ERROR);
                CheckInitResult(result, "FMOD.System.setCallback");
            }

            if (!string.IsNullOrEmpty(fmodSettings.EncryptionKey)) {
                FMOD.Studio.ADVANCEDSETTINGS studioAdvancedSettings = new FMOD.Studio.ADVANCEDSETTINGS();
                result = studioSystemPC.setAdvancedSettings(studioAdvancedSettings, Settings.Instance.EncryptionKey);
                CheckInitResult(result, "FMOD.Studio.System.setAdvancedSettings");
            }

            if (fmodSettings.EnableMemoryTracking) {
                studioInitFlags |= FMOD.Studio.INITFLAGS.MEMORY_TRACKING;
            }

            currentPlatform.PreInitialize(studioSystemPC);

            PlatformCallbackHandler callbackHandler = currentPlatform.CallbackHandler;

            if (callbackHandler != null) {
                callbackHandler.PreInitialize(studioSystemPC, CheckInitResult);
            }

            result = studioSystemPC.initialize(virtualChannels, studioInitFlags, FMOD.INITFLAGS.NORMAL, IntPtr.Zero);
            if (result != FMOD.RESULT.OK && initResult == FMOD.RESULT.OK) {
                initResult = result; // Save this to throw at the end (we'll attempt NO SOUND to shield ourselves from unexpected device failures)
                outputType = FMOD.OUTPUTTYPE.NOSOUND;
                RuntimeUtils.DebugLogErrorFormat("[FMOD] Studio::System::initialize returned {0}, defaulting to no-sound mode.", result.ToString());

                goto retry;
            }
            CheckInitResult(result, "Studio::System::initialize");

            // Test network functionality triggered during System::update
            if ((studioInitFlags & FMOD.Studio.INITFLAGS.LIVEUPDATE) != 0) {
                studioSystemPC.flushCommands(); // Any error will be returned through Studio.System.update

                result = studioSystemPC.update();
                if (result == FMOD.RESULT.ERR_NET_SOCKET_ERROR) {
                    studioInitFlags &= ~FMOD.Studio.INITFLAGS.LIVEUPDATE;
                    RuntimeUtils.DebugLogWarning("[FMOD] Cannot open network port for Live Update (in-use), restarting with Live Update disabled.");

                    result = studioSystemPC.release();
                    CheckInitResult(result, "FMOD.Studio.System.Release");

                    goto retry;
                }
            }

#if (UNITY_IOS || UNITY_TVOS) && !UNITY_EDITOR
            RegisterSuspendCallback(HandleInterrupt);
#endif

            // register and init VR system
            retryVR:
            result = FMOD.Studio.System.create(out var studioSystemVR);
            CheckInitResult(result, "Creating System Object (VR)");
            studioSystemVR.getCoreSystem(out var coreSystemVR);

            result = coreSystemVR.setOutput(outputType);
            CheckInitResult(result, "FMOD.System.setOutput (VR)");

            result = coreSystemVR.setSoftwareChannels(realChannels);
            CheckInitResult(result, "FMOD.System.setSoftwareChannels (VR)");

            result = coreSystemVR.setSoftwareFormat(sampleRate, speakerMode, 0);
            CheckInitResult(result, "FMOD.System.setSoftwareFormat (VR)");

            if (dspBufferLength > 0 && dspBufferCount > 0) {
                result = coreSystemVR.setDSPBufferSize(dspBufferLength, dspBufferCount);
                CheckInitResult(result, "FMOD.System.setDSPBufferSize (VR)");
            }

            result = coreSystemVR.setAdvancedSettings(ref advancedSettings);
            CheckInitResult(result, "FMOD.System.setAdvancedSettings (VR)");

            if (fmodSettings.EnableErrorCallback) {
                errorCallback = new FMOD.SYSTEM_CALLBACK(ERROR_CALLBACK);
                result = coreSystemVR.setCallback(errorCallback, FMOD.SYSTEM_CALLBACK_TYPE.ERROR);
                CheckInitResult(result, "FMOD.System.setCallback (VR)");
            }

            if (!string.IsNullOrEmpty(fmodSettings.EncryptionKey)) {
                FMOD.Studio.ADVANCEDSETTINGS studioAdvancedSettings = new FMOD.Studio.ADVANCEDSETTINGS();
                result = studioSystemVR.setAdvancedSettings(studioAdvancedSettings, Settings.Instance.EncryptionKey);
                CheckInitResult(result, "FMOD.Studio.System.setAdvancedSettings (VR)");
            }

            if (fmodSettings.EnableMemoryTracking) {
                studioInitFlags |= FMOD.Studio.INITFLAGS.MEMORY_TRACKING;
            }

            currentPlatform.PreInitialize(studioSystemVR);

            callbackHandler = currentPlatform.CallbackHandler;
            if (callbackHandler != null) {
                callbackHandler.PreInitialize(studioSystemVR, CheckInitResult);
            }

            result = studioSystemVR.initialize(virtualChannels, studioInitFlags, FMOD.INITFLAGS.NORMAL, IntPtr.Zero);
            if (result != FMOD.RESULT.OK && initResult == FMOD.RESULT.OK) {
                initResult = result; // Save this to throw at the end (we'll attempt NO SOUND to shield ourselves from unexpected device failures)
                outputType = FMOD.OUTPUTTYPE.NOSOUND;
                RuntimeUtils.DebugLogErrorFormat("[FMOD] Studio::System::initialize returned {0}, defaulting to no-sound mode.", result.ToString());

                goto retryVR;
            }
            CheckInitResult(result, "Studio::System::initialize (VR)");

            if ((studioInitFlags & FMOD.Studio.INITFLAGS.LIVEUPDATE) != 0) {
                studioSystemPC.flushCommands(); // Any error will be returned through Studio.System.update

                result = studioSystemPC.update();
                if (result == FMOD.RESULT.ERR_NET_SOCKET_ERROR) {
                    studioInitFlags &= ~FMOD.Studio.INITFLAGS.LIVEUPDATE;
                    RuntimeUtils.DebugLogWarning("[FMOD] Cannot open network port for Live Update (in-use), restarting with Live Update disabled. (VR)");

                    result = studioSystemPC.release();
                    CheckInitResult(result, "FMOD.Studio.System.Release (VR)");

                    goto retry;
                }
            }
            
            // register vars and load plugins and banks
            FMODUnity.OutputVars.PC = new(OutputSystem.PC, studioSystemPC, coreSystemPC, new(new GuidComparer()));
            FMODUnity.OutputVars.VR = new(OutputSystem.VR, studioSystemVR, coreSystemVR, new(new GuidComparer()));
            outputVars = new() {
                { OutputSystem.PC, FMODUnity.OutputVars.PC },
                { OutputSystem.VR, FMODUnity.OutputVars.VR },
            };

            foreach ((OutputSystem output, OutputVars vars) in outputVars) {
                currentPlatform.LoadPlugins(vars.CoreSystem, CheckInitResult);
                LoadBanks(output, fmodSettings);
            }

            return initResult;
        }

        private int GetChannelCountForFormat(CodecType format) {
            CodecChannelCount channelCount = currentPlatform.CodecChannels.Find(x => x.format == format);

            return channelCount == null ? 0 : Math.Min(channelCount.channels, 256);
        }

        private static void SetThreadAffinities(Platform platform) {
            foreach (ThreadAffinityGroup group in platform.ThreadAffinities) {
                foreach (ThreadType thread in group.threads) {
                    FMOD.THREAD_TYPE fmodThread = RuntimeUtils.ToFMODThreadType(thread);
                    FMOD.THREAD_AFFINITY fmodAffinity = RuntimeUtils.ToFMODThreadAffinity(group.affinity);

                    FMOD.Thread.SetAttributes(fmodThread, fmodAffinity);
                }
            }
        }

        private class AttachedInstance {
            public FMOD.Studio.EventInstance instance;
            public Transform transform;
            #if UNITY_PHYSICS_EXIST
            public Rigidbody rigidBody;
            #endif
            #if UNITY_PHYSICS2D_EXIST
            public Rigidbody2D rigidBody2D;
            #endif
        }

        private void Update() {
            foreach ((_, OutputVars vars) in outputVars) {
                UpdateSystem(vars);
            }
        }

        private void UpdateSystem(OutputVars output) {
            if (output.StudioSystem.isValid()) {
                if (StudioListener.CountListeners(output.Output) <= 0 && !listenerWarningIssued) {
                    listenerWarningIssued = true;
                    RuntimeUtils.DebugLogWarning("[FMOD] Please add an 'FMOD Studio Listener' component to your camera in the scene for correct 3D positioning of sounds.");
                }

                StudioEventEmitter.UpdateActiveEmitters();

                for (int i = 0; i < attachedInstances.Count; i++) {
                    FMOD.Studio.PLAYBACK_STATE playbackState = FMOD.Studio.PLAYBACK_STATE.STOPPED;
                    if (attachedInstances[i].instance.isValid()) {
                        attachedInstances[i].instance.getPlaybackState(out playbackState);
                    }

                    if (playbackState == FMOD.Studio.PLAYBACK_STATE.STOPPED ||
                        attachedInstances[i].transform == null // destroyed game object
                        ) {
                        attachedInstances[i] = attachedInstances[attachedInstances.Count - 1];
                        attachedInstances.RemoveAt(attachedInstances.Count - 1);
                        i--;
                        continue;
                    }

                    #if UNITY_PHYSICS_EXIST
                    if (attachedInstances[i].rigidBody) {
                        attachedInstances[i].instance.set3DAttributes(RuntimeUtils.To3DAttributes(attachedInstances[i].transform, attachedInstances[i].rigidBody));
                    }
                    else
                    #endif
                    #if UNITY_PHYSICS2D_EXIST
                    if (attachedInstances[i].rigidBody2D) {
                        attachedInstances[i].instance.set3DAttributes(RuntimeUtils.To3DAttributes(attachedInstances[i].transform, attachedInstances[i].rigidBody2D));
                    }
                    else
                    #endif
                    {
                        attachedInstances[i].instance.set3DAttributes(RuntimeUtils.To3DAttributes(attachedInstances[i].transform));
                    }
                }

                #if UNITY_EDITOR
                ApplyMuteState();

                for (int i = eventPositionWarnings.Count - 1; i >= 0; i--) {
                    if (eventPositionWarnings[i].isValid()) {
                        FMOD.ATTRIBUTES_3D attribs;
                        eventPositionWarnings[i].get3DAttributes(out attribs);
                        if (attribs.position.x == 1e+18F &&
                            attribs.position.y == 1e+18F &&
                            attribs.position.z == 1e+18F) {
                            string path;
                            FMOD.Studio.EventDescription desc;
                            eventPositionWarnings[i].getDescription(out desc);
                            desc.getPath(out path);
                            RuntimeUtils.DebugLogWarningFormat("[FMOD] Instance of Event {0} has not had EventInstance.set3DAttributes() called on it yet!", path);
                        }
                    }
                    eventPositionWarnings.RemoveAt(i);
                }

                isOverlayEnabled = currentPlatform.IsOverlayEnabled;
                #endif

                if (isOverlayEnabled) {
                    if (!overlayDrawer) {
                        overlayDrawer = Instance.gameObject.AddComponent<FMODRuntimeManagerOnGUIHelper>();
                        overlayDrawer.TargetRuntimeManager = this;
                    }
                    else {
                        overlayDrawer.gameObject.SetActive(true);
                    }
                }
                else {
                    if (overlayDrawer != null && overlayDrawer.gameObject.activeSelf) {
                        overlayDrawer.gameObject.SetActive(false);
                    }
                }

                output.StudioSystem.update();
            }
        }
        public static void AttachInstanceToGameObject(FMOD.Studio.EventInstance instance, Transform transform) {
            AttachedInstance attachedInstance = Instance.attachedInstances.Find(x => x.instance.handle == instance.handle);
            if (attachedInstance == null) {
                attachedInstance = new AttachedInstance();
                Instance.attachedInstances.Add(attachedInstance);
            }

            instance.set3DAttributes(RuntimeUtils.To3DAttributes(transform));
            attachedInstance.transform = transform;
            attachedInstance.instance = instance;
        }

        #if UNITY_PHYSICS_EXIST
        public static void AttachInstanceToGameObject(FMOD.Studio.EventInstance instance, Transform transform, Rigidbody rigidBody) {
            AttachedInstance attachedInstance = Instance.attachedInstances.Find(x => x.instance.handle == instance.handle);
            if (attachedInstance == null) {
                attachedInstance = new AttachedInstance();
                Instance.attachedInstances.Add(attachedInstance);
            }

            instance.set3DAttributes(RuntimeUtils.To3DAttributes(transform, rigidBody));
            attachedInstance.transform = transform;
            attachedInstance.instance = instance;
            attachedInstance.rigidBody = rigidBody;
        }
        #endif

        #if UNITY_PHYSICS2D_EXIST
        public static void AttachInstanceToGameObject(FMOD.Studio.EventInstance instance, Transform transform, Rigidbody2D rigidBody2D) {
            AttachedInstance attachedInstance = Instance.attachedInstances.Find(x => x.instance.handle == instance.handle);
            if (attachedInstance == null) {
                attachedInstance = new AttachedInstance();
                Instance.attachedInstances.Add(attachedInstance);
            }

            instance.set3DAttributes(RuntimeUtils.To3DAttributes(transform, rigidBody2D));
            attachedInstance.transform = transform;
            attachedInstance.instance = instance;
            attachedInstance.rigidBody2D = rigidBody2D;
        }
        #endif

        public static void DetachInstanceFromGameObject(FMOD.Studio.EventInstance instance) {
            var manager = Instance;
            for (int i = 0; i < manager.attachedInstances.Count; i++) {
                if (manager.attachedInstances[i].instance.handle == instance.handle) {
                    manager.attachedInstances[i] = manager.attachedInstances[manager.attachedInstances.Count - 1];
                    manager.attachedInstances.RemoveAt(manager.attachedInstances.Count - 1);
                    return;
                }
            }
        }

        internal void ExecuteOnGUI() {
            if (FMODUnity.OutputVars.PC.StudioSystem.isValid() && FMODUnity.OutputVars.VR.StudioSystem.isValid() && isOverlayEnabled) {
                //windowRect = GUI.Window(GetInstanceID(), windowRect, DrawDebugOverlay, "FMOD Studio Debug");
            }
        }

        #if !UNITY_EDITOR
        private void Start()
        {
            isOverlayEnabled = currentPlatform.IsOverlayEnabled;
        }
        #endif

        private void DrawDebugOverlay(int windowID) {
            DrawDebugOverlay(windowID, FMODUnity.OutputVars.PC, 0);
            DrawDebugOverlay(windowID, FMODUnity.OutputVars.VR, 100);
        }

        private void DrawDebugOverlay(int windowID, OutputVars output, int offy) {
            if (lastDebugUpdate + 0.25f < Time.unscaledTime) {
                if (initException != null) {
                    lastDebugText = initException.Message;
                }
                else {
                    if (!mixerHead.hasHandle()) {
                        FMOD.ChannelGroup master;
                        output.CoreSystem.getMasterChannelGroup(out master);
                        master.getDSP(0, out mixerHead);
                        mixerHead.setMeteringEnabled(false, true);
                    }

                    StringBuilder debug = new StringBuilder();

                    FMOD.Studio.CPU_USAGE cpuUsage;
                    FMOD.CPU_USAGE cpuUsage_core;
                    output.StudioSystem.getCPUUsage(out cpuUsage, out cpuUsage_core);
                    debug.AppendFormat("CPU: dsp = {0:F1}%, studio = {1:F1}%\n", cpuUsage_core.dsp, cpuUsage.update);

                    int currentAlloc, maxAlloc;
                    FMOD.Memory.GetStats(out currentAlloc, out maxAlloc);
                    debug.AppendFormat("MEMORY: cur = {0}MB, max = {1}MB\n", currentAlloc >> 20, maxAlloc >> 20);

                    int realchannels, channels;
                    output.CoreSystem.getChannelsPlaying(out channels, out realchannels);
                    debug.AppendFormat("CHANNELS: real = {0}, total = {1}\n", realchannels, channels);

                    FMOD.DSP_METERING_INFO outputMetering;
                    mixerHead.getMeteringInfo(IntPtr.Zero, out outputMetering);
                    float rms = 0;
                    for (int i = 0; i < outputMetering.numchannels; i++) {
                        rms += outputMetering.rmslevel[i] * outputMetering.rmslevel[i];
                    }
                    rms = Mathf.Sqrt(rms / (float)outputMetering.numchannels);

                    float db = rms > 0 ? 20.0f * Mathf.Log10(rms * Mathf.Sqrt(2.0f)) : -80.0f;
                    if (db > 10.0f) db = 10.0f;

                    debug.AppendFormat("VOLUME: RMS = {0:f2}db\n", db);
                    lastDebugText = debug.ToString();
                    lastDebugUpdate = Time.unscaledTime;
                }
            }

            GUI.Label(new Rect(10, 20 + offy, 290, 100), lastDebugText);
            GUI.DragWindow();
        }

        private void OnDestroy() {
            foreach ((_, OutputVars vars) in OutputVars) {
                vars.CoreSystem.setCallback(null, 0);
            }
            ReleaseStudioSystem();

            initException = null;
            instance = null;

#if UNITY_EDITOR
            AppDomain.CurrentDomain.DomainUnload -= HandleDomainUnload;
            EditorApplication.playModeStateChanged -= HandlePlayModeStateChange;
#endif
        }

#if UNITY_EDITOR
        private static void Destroy() {
            if (instance) {
                DestroyImmediate(instance.gameObject);
            }
        }

        private void HandleDomainUnload(object sender, EventArgs args) {
            ReleaseStudioSystem();
        }

        private void HandlePlayModeStateChange(PlayModeStateChange state) {
            if (state == PlayModeStateChange.ExitingEditMode || state == PlayModeStateChange.EnteredEditMode) {
                if (state == PlayModeStateChange.ExitingEditMode && EditorSettings.enterPlayModeOptionsEnabled &&
                    (EditorSettings.enterPlayModeOptions | EnterPlayModeOptions.DisableDomainReload) != 0) {
                    OnDestroy(); // When domain reload is disabled, OnDestroy is not called when entering play mode, breaking live update.
                }
                Destroy();
            }
        }
#endif

        #if (UNITY_IOS || UNITY_TVOS) && !UNITY_EDITOR
        [AOT.MonoPInvokeCallback(typeof(Action<bool>))]
        private static void HandleInterrupt(bool began)
        {
            if (Instance.studioSystem.isValid())
            {
                // Strings bank is always loaded
                if (Instance.loadedBanks.Count > 1)
                    PauseAllEvents(began);

                if (began)
                {
                    Instance.coreSystem.mixerSuspend();
                }
                else
                {
                    Instance.coreSystem.mixerResume();
                }
            }
        }
        #else
        private void OnApplicationPause(bool pauseStatus) {
            foreach ((_, OutputVars vars) in OutputVars) {
                if (vars.StudioSystem.isValid()) {
                    PauseAllEvents(pauseStatus);

                    if (pauseStatus) {
                        vars.CoreSystem.mixerSuspend();
                    } else {
                        vars.CoreSystem.mixerResume();
                    }
                }
            }
        }
        #endif

        private static void ReferenceLoadedBank(Dictionary<string, LoadedBank> loadedBanks, string bankName, bool loadSamples) {
            LoadedBank loadedBank = loadedBanks[bankName];
            loadedBank.RefCount++;

            if (loadSamples) {
                loadedBank.Bank.loadSampleData();
            }

            loadedBanks[bankName] = loadedBank; // Save the incremented reference count
        }

        private void RegisterLoadedBank(Dictionary<string, LoadedBank> loadedBanks, LoadedBank loadedBank, string bankPath, string bankName, bool loadSamples, FMOD.RESULT loadResult) {
            if (loadResult == FMOD.RESULT.OK) {
                loadedBank.RefCount = 1;

                if (loadSamples) {
                    loadedBank.Bank.loadSampleData();
                }

                loadedBanks.Add(bankName, loadedBank);
            }
            else if (loadResult == FMOD.RESULT.ERR_EVENT_ALREADY_LOADED) {
                RuntimeUtils.DebugLogWarningFormat("[FMOD] Unable to load {0} - bank already loaded. This may occur when attempting to load another localized bank before the first is unloaded, or if a bank has been loaded via the API.", bankName);
            }
            else {
                throw new BankLoadException(bankPath, loadResult);
            }

            ExecuteSampleLoadRequestsIfReady(loadedBanks);
        }

        private void ExecuteSampleLoadRequestsIfReady(Dictionary<string, LoadedBank> loadedBanks) {
            if (sampleLoadRequests.Count > 0) {
                foreach (string bankName in sampleLoadRequests) {
                    if (!loadedBanks.ContainsKey(bankName)) {
                        // Not ready
                        return;
                    }
                }

                // All requested banks are loaded, so we can now load sample data
                foreach (string bankName in sampleLoadRequests) {
                    LoadedBank loadedBank = loadedBanks[bankName];
                    CheckInitResult(loadedBank.Bank.loadSampleData(),
                        string.Format("Loading sample data for bank: {0}", bankName));
                }

                sampleLoadRequests.Clear();
            }
        }

#if UNITY_ANDROID || UNITY_WEBGL
        private IEnumerator loadFromWeb(string bankPath, string bankName, bool loadSamples)
        {
            byte[] loadWebResult;
            FMOD.RESULT loadResult;

            UnityEngine.Networking.UnityWebRequest www = UnityEngine.Networking.UnityWebRequest.Get(bankPath);
            yield return www.SendWebRequest();
            loadWebResult = www.downloadHandler.data;

            LoadedBank loadedBank = new LoadedBank();
            loadResult = Instance.studioSystem.loadBankMemory(loadWebResult, FMOD.Studio.LOAD_BANK_FLAGS.NORMAL, out loadedBank.Bank);
            if (loadResult != FMOD.RESULT.OK)
            {
                RuntimeUtils.DebugLogWarningFormat("[FMOD] loadFromWeb.  Path = {0}, result = {1}.", bankPath, loadResult);
            }
            RegisterLoadedBank(loadedBank, bankPath, bankName, loadSamples, loadResult);
            loadingBanksRef--;

            RuntimeUtils.DebugLogFormat("[FMOD] Finished loading {0}", bankPath);
        }
#endif // UNITY_ANDROID || UNITY_WEBGL

        public static void LoadBank(OutputSystem output, string bankName, bool loadSamples = false) {
            LoadBank(output, bankName, loadSamples, bankName);
        }

        private static void LoadBank(OutputSystem output, string bankName, bool loadSamples, string bankId) {
            var vars = OutputVars[output];
            if (vars.LoadedBanks.ContainsKey(bankId)) {
                ReferenceLoadedBank(vars.LoadedBanks, bankId, loadSamples);
            }
            else {
                string bankFolder = Instance.currentPlatform.GetBankFolder();

#if !UNITY_EDITOR
                if (!string.IsNullOrEmpty(Settings.Instance.TargetSubFolder))
                {
                    bankFolder = RuntimeUtils.GetCommonPlatformPath(Path.Combine(bankFolder, Settings.Instance.TargetSubFolder));
                }
#endif

                const string BankExtension = ".bank";

                string bankPath;

                if (System.IO.Path.GetExtension(bankName) != BankExtension) {
                    bankPath = string.Format("{0}/{1}{2}", bankFolder, bankName, BankExtension);
                }
                else {
                    bankPath = string.Format("{0}/{1}", bankFolder, bankName);
                }
                Instance.loadingBanksRef++;
#if UNITY_ANDROID && !UNITY_EDITOR
                if (Settings.Instance.AndroidUseOBB)
                {
                    Instance.StartCoroutine(Instance.loadFromWeb(bankPath, bankName, loadSamples));
                }
                else
#elif UNITY_WEBGL && !UNITY_EDITOR
                if (true)
                {
                    Instance.StartCoroutine(Instance.loadFromWeb(bankPath, bankName, loadSamples));
                }
                else
#endif // (UNITY_ANDROID || UNITY_WEBGL) && !UNITY_EDITOR
                {
                    LoadedBank loadedBank = new LoadedBank();
                    FMOD.RESULT loadResult = vars.StudioSystem.loadBankFile(bankPath, FMOD.Studio.LOAD_BANK_FLAGS.NORMAL, out loadedBank.Bank);
                    Instance.RegisterLoadedBank(vars.LoadedBanks, loadedBank, bankPath, bankId, loadSamples, loadResult);
                    Instance.loadingBanksRef--;
                }
            }

        }

        public static void LoadBank(OutputSystem output, TextAsset asset, bool loadSamples = false) {
            LoadBank(output, asset, loadSamples, asset.name);
        }

        private static void LoadBank(OutputSystem output, TextAsset asset, bool loadSamples, string bankId) {
            var vars = OutputVars[output];
            
            if (vars.LoadedBanks.ContainsKey(bankId)) {
                ReferenceLoadedBank(vars.LoadedBanks, bankId, loadSamples);
            }
            else {
#if UNITY_EDITOR
                if (asset.text.StartsWith(BankStubPrefix)) {
                    string name = asset.text.Substring(BankStubPrefix.Length);
                    LoadBank(output, name, loadSamples, bankId);
                    return;
                }
#endif

                LoadedBank loadedBank = new LoadedBank();
                FMOD.RESULT loadResult = vars.StudioSystem.loadBankMemory(asset.bytes, FMOD.Studio.LOAD_BANK_FLAGS.NORMAL, out loadedBank.Bank);
                Instance.RegisterLoadedBank(vars.LoadedBanks, loadedBank, bankId, bankId, loadSamples, loadResult);
            }
        }

#if UNITY_ADDRESSABLES_EXIST
        public static void LoadBank(AssetReference assetReference, bool loadSamples = false, System.Action completionCallback = null)
        {
            if (Instance.loadedBanks.ContainsKey(assetReference.AssetGUID))
            {
                ReferenceLoadedBank(assetReference.AssetGUID, loadSamples);
            }
            else
            {
                Instance.loadingBanksRef++;
                assetReference.LoadAssetAsync<TextAsset>().Completed += (obj) =>
                {
                    if (!obj.IsValid())
                    {
                        RuntimeUtils.DebugLogError("[FMOD] Unable to load AssetReference: " + obj.OperationException);
                        return;
                    }

                    TextAsset bank = obj.Result;
                    LoadBank(bank, loadSamples, assetReference.AssetGUID);

                    Instance.loadingBanksRef--;

                    if (completionCallback != null)
                    {
                        completionCallback();
                    }

                    assetReference.ReleaseAsset();
                };

            }
        }
#endif

        private void LoadBanks(OutputSystem output, Settings fmodSettings) {
            if (fmodSettings.ImportType == ImportType.StreamingAssets) {
                if (fmodSettings.AutomaticSampleLoading) {
                    sampleLoadRequests.AddRange(BanksToLoad(fmodSettings));
                }

                try {
                    foreach (string bankName in BanksToLoad(fmodSettings)) {
                        LoadBank(output, bankName);
                    }

                    WaitForAllSampleLoading();
                }
                catch (BankLoadException e) {
                    RuntimeUtils.DebugLogException(e);
                }
            }
        }

        private IEnumerable<string> BanksToLoad(Settings fmodSettings) {
            switch (fmodSettings.BankLoadType) {
                case BankLoadType.All:
                    foreach (string masterBankFileName in fmodSettings.MasterBanks) {
                        yield return masterBankFileName + ".strings";
                        yield return masterBankFileName;
                    }

                    foreach (var bank in fmodSettings.Banks) {
                        yield return bank;
                    }
                    break;
                case BankLoadType.Specified:
                    foreach (var bank in fmodSettings.BanksToLoad) {
                        if (!string.IsNullOrEmpty(bank)) {
                            yield return bank;
                        }
                    }
                    break;
                case BankLoadType.None:
                    break;
                default:
                    break;
            }
        }

        public static void UnloadBank(OutputSystem output, string bankName) {
            var vars = OutputVars[output];
            LoadedBank loadedBank;
            if (vars.LoadedBanks.TryGetValue(bankName, out loadedBank)) {
                loadedBank.RefCount--;
                if (loadedBank.RefCount == 0) {
                    loadedBank.Bank.unload();
                    vars.LoadedBanks.Remove(bankName);
                    Instance.sampleLoadRequests.Remove(bankName);
                    return;
                }
                vars.LoadedBanks[bankName] = loadedBank;
            }
        }

        public static void UnloadBank(OutputSystem output, TextAsset asset) {
            UnloadBank(output, asset.name);
        }

#if UNITY_ADDRESSABLES_EXIST
        public static void UnloadBank(AssetReference assetReference)
        {
            UnloadBank(assetReference.AssetGUID);
        }
#endif

        public static bool AnySampleDataLoading(Dictionary<string, LoadedBank> loadedBanks) {
            bool loading = false;
            foreach (LoadedBank bank in loadedBanks.Values) {
                FMOD.Studio.LOADING_STATE loadingState;
                bank.Bank.getSampleLoadingState(out loadingState);
                loading |= (loadingState == FMOD.Studio.LOADING_STATE.LOADING);
            }
            return loading;
        }

        [Obsolete("[FMOD] Deprecated. Use WaitForAllSampleLoading instead.")]
        public static void WaitForAllLoads() {
            WaitForAllSampleLoading();
        }

        public static void WaitForAllSampleLoading() {
            foreach ((_, OutputVars value) in Instance.outputVars) {
                value.StudioSystem.flushSampleLoading();
            }
        }

        public static FMOD.GUID PathToGUID(OutputSystem output, string path) {
            FMOD.GUID guid;
            if (path.StartsWith("{")) {
                FMOD.Studio.Util.parseID(path, out guid);
            }
            else {
                var result = OutputVars[output].StudioSystem.lookupID(path, out guid);
                if (result == FMOD.RESULT.ERR_EVENT_NOTFOUND) {
                    throw new EventNotFoundException(path);
                }
            }
            return guid;
        }

        public static EventReference PathToEventReference(OutputSystem output, string path) {
            FMOD.GUID guid;

            try {
                guid = PathToGUID(output, path);
            }
            catch (EventNotFoundException) {
                guid = new FMOD.GUID();
            }

#if UNITY_EDITOR
            return new EventReference() { Path = path, Guid = guid };
#else
            return new EventReference() { Guid = guid };
#endif
        }

        public static FMOD.Studio.EventInstance CreateInstance(OutputSystem output, EventReference eventReference) {
            try {
                return CreateInstance(output, eventReference.Guid);
            }
            catch (EventNotFoundException) {
                throw new EventNotFoundException(eventReference);
            }
        }

        public static FMOD.Studio.EventInstance CreateInstance(OutputSystem output, string path) {
            try {
                return CreateInstance(output, PathToGUID(output, path));
            }
            catch (EventNotFoundException) {
                // Switch from exception with GUID to exception with path
                throw new EventNotFoundException(path);
            }
        }

        public static FMOD.Studio.EventInstance CreateInstance(OutputSystem output, FMOD.GUID guid) {
            FMOD.Studio.EventDescription eventDesc = GetEventDescription(output, guid);
            FMOD.Studio.EventInstance newInstance;
            eventDesc.createInstance(output, out newInstance);

            #if UNITY_EDITOR
            bool is3D = false;
            eventDesc.is3D(out is3D);
            if (is3D) {
                // Set position to 1e+18F, set3DAttributes should be called by the dev after this.
                newInstance.set3DAttributes(RuntimeUtils.To3DAttributes(new Vector3(1e+18F, 1e+18F, 1e+18F)));
                instance.eventPositionWarnings.Add(newInstance);
            }
            #endif

            return newInstance;
        }

        public static void PlayOneShot(OutputSystem output, EventReference eventReference, Vector3 position = new Vector3()) {
            try {
                PlayOneShot(output, eventReference.Guid, position);
            }
            catch (EventNotFoundException) {
                RuntimeUtils.DebugLogWarning("[FMOD] Event not found: " + eventReference);
            }
        }

        public static void PlayOneShot(OutputSystem output, string path, Vector3 position = new Vector3()) {
            try {
                PlayOneShot(output, PathToGUID(output, path), position);
            }
            catch (EventNotFoundException) {
                RuntimeUtils.DebugLogWarning("[FMOD] Event not found: " + path);
            }
        }

        public static void PlayOneShot(OutputSystem output, FMOD.GUID guid, Vector3 position = new Vector3()) {
            var instance = CreateInstance(output, guid);
            instance.set3DAttributes(RuntimeUtils.To3DAttributes(position));
            instance.start();
            instance.release();
        }

        public static void PlayOneShotAttached(OutputSystem output, EventReference eventReference, GameObject gameObject) {
            try {
                PlayOneShotAttached(output, eventReference.Guid, gameObject);
            }
            catch (EventNotFoundException) {
                RuntimeUtils.DebugLogWarning("[FMOD] Event not found: " + eventReference);
            }
        }

        public static void PlayOneShotAttached(OutputSystem output, string path, GameObject gameObject) {
            try {
                PlayOneShotAttached(output, PathToGUID(output, path), gameObject);
            }
            catch (EventNotFoundException) {
                RuntimeUtils.DebugLogWarning("[FMOD] Event not found: " + path);
            }
        }

        public static void PlayOneShotAttached(OutputSystem output, FMOD.GUID guid, GameObject gameObject) {
            var instance = CreateInstance(output, guid);
            #if UNITY_PHYSICS_EXIST
            AttachInstanceToGameObject(instance, gameObject.transform, gameObject.GetComponent<Rigidbody>());
            #elif UNITY_PHYSICS2D_EXIST
            AttachInstanceToGameObject(instance, gameObject.transform, gameObject.GetComponent<Rigidbody2D>());
            #else
            AttachInstanceToGameObject(instance, gameObject.transform);
            #endif
            instance.start();
            instance.release();
        }

        public static FMOD.Studio.EventDescription GetEventDescription(OutputSystem output, EventReference eventReference) {
            try {
                return GetEventDescription(output, eventReference.Guid);
            }
            catch (EventNotFoundException) {
                throw new EventNotFoundException(eventReference);
            }
        }

        public static FMOD.Studio.EventDescription GetEventDescription(OutputSystem output, string path) {
            try {
                return GetEventDescription(output, PathToGUID(output, path));
            }
            catch (EventNotFoundException) {
                throw new EventNotFoundException(path);
            }
        }

        public static FMOD.Studio.EventDescription GetEventDescription(OutputSystem output, FMOD.GUID guid) {
            FMOD.Studio.EventDescription eventDesc;

            var vars = OutputVars[output];

            if (vars.CachedDescriptions.ContainsKey(guid) && vars.CachedDescriptions[guid].isValid()) {
                eventDesc = vars.CachedDescriptions[guid];
            }
            else {
                var result = vars.StudioSystem.getEventByID(guid, out eventDesc);

                if (result != FMOD.RESULT.OK) {
                    throw new EventNotFoundException(guid);
                }

                if (eventDesc.isValid()) {
                    vars.CachedDescriptions[guid] = eventDesc;
                }
            }
            return eventDesc;
        }

#if UNITY_PHYSICS_EXIST
        public static void SetListenerLocation(OutputSystem output, GameObject gameObject, Rigidbody rigidBody, GameObject attenuationObject = null) {
            SetListenerLocation(output, 0, gameObject, rigidBody, attenuationObject);
        }

        public static void SetListenerLocation(OutputSystem output, int listenerIndex, GameObject gameObject, Rigidbody rigidBody, GameObject attenuationObject = null) {
            if (attenuationObject) {
                OutputVars[output].StudioSystem.setListenerAttributes(listenerIndex, RuntimeUtils.To3DAttributes(gameObject.transform, rigidBody), RuntimeUtils.ToFMODVector(attenuationObject.transform.position));
            }
            else {
                OutputVars[output].StudioSystem.setListenerAttributes(listenerIndex, RuntimeUtils.To3DAttributes(gameObject.transform, rigidBody));
            }
        }
#endif

#if UNITY_PHYSICS2D_EXIST
        public static void SetListenerLocation(OutputSystem output, GameObject gameObject, Rigidbody2D rigidBody2D, GameObject attenuationObject = null) {
            SetListenerLocation(output, 0, gameObject, rigidBody2D, attenuationObject);
        }

        public static void SetListenerLocation(OutputSystem output, int listenerIndex, GameObject gameObject, Rigidbody2D rigidBody2D, GameObject attenuationObject = null) {
            if (attenuationObject) {
                OutputVars[output].StudioSystem.setListenerAttributes(listenerIndex, RuntimeUtils.To3DAttributes(gameObject.transform, rigidBody2D), RuntimeUtils.ToFMODVector(attenuationObject.transform.position));
            }
            else {
                OutputVars[output].StudioSystem.setListenerAttributes(listenerIndex, RuntimeUtils.To3DAttributes(gameObject.transform, rigidBody2D));
            }
        }
#endif

        public static void SetListenerLocation(OutputSystem output, GameObject gameObject, GameObject attenuationObject = null) {
            SetListenerLocation(output, 0, gameObject, attenuationObject);
        }

        public static void SetListenerLocation(OutputSystem output, int listenerIndex, GameObject gameObject, GameObject attenuationObject = null) {
            if (attenuationObject) {
                OutputVars[output].StudioSystem.setListenerAttributes(listenerIndex, RuntimeUtils.To3DAttributes(gameObject.transform), RuntimeUtils.ToFMODVector(attenuationObject.transform.position));
            }
            else {
                OutputVars[output].StudioSystem.setListenerAttributes(listenerIndex, RuntimeUtils.To3DAttributes(gameObject.transform));
            }
        }

        public static FMOD.Studio.Bus GetBus(OutputSystem output, string path) {
            if (OutputVars[output].StudioSystem.getBus(path, out var bus) != FMOD.RESULT.OK) {
                throw new BusNotFoundException(path);
            }
            return bus;
        }

        public static FMOD.Studio.VCA GetVCA(OutputSystem output, string path) {
            if (OutputVars[output].StudioSystem.getVCA(path, out var vca) != FMOD.RESULT.OK) {
                throw new VCANotFoundException(path);
            }
            return vca;
        }

        public static void PauseAllEvents(bool paused) {
            if (HaveMasterBanksLoaded) {
                foreach ((_, OutputVars vars) in OutputVars) {
                    if (vars.StudioSystem.getBus("bus:/", out var masterBus) == FMOD.RESULT.OK) {
                        masterBus.setPaused(paused);
                    }
                }
            }
        }

        public static void MuteAllEvents(bool muted) {
            Instance.isMuted = muted;

            ApplyMuteState();
        }

        private static void ApplyMuteState() {
            if (HaveMasterBanksLoaded) {
                foreach ((_, OutputVars vars) in OutputVars) {
                    if (vars.StudioSystem.getBus("bus:/", out var masterBus) == FMOD.RESULT.OK) {
#if UNITY_EDITOR
                        masterBus.setMute(Instance.isMuted || EditorUtility.audioMasterMute);
#else
                        masterBus.setMute(Instance.isMuted);
#endif
                    }
                }
            }
        }

        public static bool IsInitialized {
            get {
                return instance != null
                    && FMODUnity.OutputVars.PC.StudioSystem.isValid()
                    && FMODUnity.OutputVars.VR.StudioSystem.isValid();
            }
        }

        public static bool HaveAllBanksLoaded {
            get {
                return Instance.loadingBanksRef == 0;
            }
        }

        public static bool HaveMasterBanksLoaded {
            get {
                var banks = Settings.Instance.MasterBanks;
                foreach (var bank in banks) {
                    if (!HasBankLoaded(OutputSystem.PC, bank) && !HasBankLoaded(OutputSystem.VR, bank)) return false;
                }
                return true;
            }
        }

        public static bool HasBankLoaded(OutputSystem output, string loadedBank) {
            return (OutputVars[output].LoadedBanks.ContainsKey(loadedBank));
        }

#if (UNITY_IOS || UNITY_TVOS) && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void RegisterSuspendCallback(Action<bool> func);
#endif
    }
}
