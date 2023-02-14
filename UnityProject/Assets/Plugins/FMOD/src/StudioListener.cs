using UnityEngine;
using UnityEngine.Serialization;

namespace FMODUnity {
    
    [AddComponentMenu("FMOD Studio/FMOD Studio Listener")]
    public class StudioListener : MonoBehaviour {
        
        [SerializeField]
        public OutputSystem OutputSystem = OutputSystem.PC;

        [SerializeField]
        private GameObject attenuationObject = null;

#if UNITY_PHYSICS_EXIST
        private Rigidbody rigidBody;
#endif
#if UNITY_PHYSICS2D_EXIST
        private Rigidbody2D rigidBody2D;
#endif

        private static StudioListener _listenerPC = null;
        private static StudioListener _listenerVR = null;

        /*private static Dictionary<SystemType, List<StudioListener>> listeners = new() {
            { SystemType.PC, new() },
            { SystemType.VR, new() },
        };*/

        public static int CountListeners(OutputSystem output) {
            return 1;  //listeners[type].Count;
        }

        public int ListenerNumber {
            get {
                return 0; //listeners[(SystemType) Target].IndexOf(this);
            }
        }

        /*public static float DistanceToNearestListener(Vector3 position) {
            float result = float.MaxValue;
            for (int i = 0; i < listeners.Count; i++) {
                result = Mathf.Min(result, Vector3.Distance(position, listeners[Target][i].transform.position));
            }
            return result;
        }*/

        public static float DistanceSquaredToNearestListener(OutputSystem system, Vector3 position) {
            float result = float.MaxValue;
            for (int i = 0; i < 1/*listeners.Count*/; i++) {
                result = Mathf.Min(result, (position - /*listeners[i]*/(system == OutputSystem.PC ? _listenerPC : _listenerVR).transform.position).sqrMagnitude);
            }
            return result;
        }

        private static void AddListener(StudioListener listener) {
            // Is the listener already in the list?
            if (listener.OutputSystem == OutputSystem.VR ? _listenerVR != null : _listenerPC != null/*listeners.Contains(listener)*/) {
                Debug.LogWarning(string.Format(("[FMOD] Listener has already been added at index {0}."), listener.ListenerNumber));
                return;
            }

            // If already at the max numListeners
            /*if (listeners.Count >= FMOD.CONSTANTS.MAX_LISTENERS) {
                Debug.LogWarning(string.Format(("[FMOD] Max number of listeners reached : {0}."), FMOD.CONSTANTS.MAX_LISTENERS));
            }

            listeners.Add(listener);
            RuntimeManager.StudioSystemPC.setNumListeners(Mathf.Clamp(listeners.Count, 1, FMOD.CONSTANTS.MAX_LISTENERS));
            RuntimeManager.StudioSystemVR.setNumListeners(Mathf.Clamp(listeners.Count, 1, FMOD.CONSTANTS.MAX_LISTENERS));*/

            if (listener.OutputSystem == OutputSystem.VR) {
                _listenerVR = listener;
            } else {
                _listenerPC = listener;
            }
            RuntimeManager.OutputVars[listener.OutputSystem].StudioSystem.setNumListeners(1);
        }

        private static void RemoveListener(StudioListener listener) {
            if (listener.OutputSystem == OutputSystem.VR) {
                _listenerVR = null;
            } else {
                _listenerPC = null;
            }
            RuntimeManager.OutputVars[listener.OutputSystem].StudioSystem.setNumListeners(1);
            
            /*listeners.Remove(listener);
            RuntimeManager.StudioSystemPC.setNumListeners(Mathf.Clamp(listeners.Count, 1, FMOD.CONSTANTS.MAX_LISTENERS));
            RuntimeManager.StudioSystemVR.setNumListeners(Mathf.Clamp(listeners.Count, 1, FMOD.CONSTANTS.MAX_LISTENERS));*/
        }

        private void OnEnable() {
            RuntimeUtils.EnforceLibraryOrder();
#if UNITY_PHYSICS_EXIST
            rigidBody = gameObject.GetComponent<Rigidbody>();
#endif
#if UNITY_PHYSICS2D_EXIST
            rigidBody2D = gameObject.GetComponent<Rigidbody2D>();
#endif
            AddListener(this);
        }

        private void OnDisable() {
            RemoveListener(this);
        }

        private void Update() {
            if (ListenerNumber >= 0 && ListenerNumber < FMOD.CONSTANTS.MAX_LISTENERS) {
                SetListenerLocation();
            }
        }

        private void SetListenerLocation() {
#if UNITY_PHYSICS_EXIST
            if (rigidBody) {
                RuntimeManager.SetListenerLocation(OutputSystem, ListenerNumber, gameObject, rigidBody, attenuationObject);
            }
            else
#endif
#if UNITY_PHYSICS2D_EXIST
            if (rigidBody2D) {
                RuntimeManager.SetListenerLocation(OutputSystem, ListenerNumber, gameObject, rigidBody2D, attenuationObject);
            }
            else
#endif
            {
                RuntimeManager.SetListenerLocation(OutputSystem, ListenerNumber, gameObject, attenuationObject);
            }
        }
    }
}
