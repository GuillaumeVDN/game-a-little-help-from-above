using UnityEngine;
using Valve.VR;
using Valve.VR.InteractionSystem;

public class CrankHandPoser : MonoBehaviour {

    [SerializeField] private SteamVR_Skeleton_Poser Poser;
    [SerializeField] private Transform Handle;
    [SerializeField] private CircularDrive CircularDrive;

    private Transform _initialParent;

    void Start() {
        CircularDrive.onDrivingStart += hand => {
            CircularDrive.drivingHand.skeleton.BlendToPoser(Poser, 0.1f);
            var pose = hand.GetComponent<SteamVR_Behaviour_Pose>();
            _initialParent = pose.origin;
            pose.origin = Handle;
        };
        CircularDrive.onDrivingStop += hand => {
            CircularDrive.drivingHand.skeleton.BlendToSkeleton(0.1f);
            var pose = hand.GetComponent<SteamVR_Behaviour_Pose>();
            pose.origin = _initialParent;
            _initialParent = null;
        };
    }

    /*void Update() {
        Debug.Log("Driving " + CircularDrive.driving + ", with hand " + CircularDrive.drivingHand);
        if (CircularDrive.driving) {
            CircularDrive.drivingHand.transform.SetPositionAndRotation(Handle.transform.position, Handle.transform.rotation);

            SteamVR_Action_Pose handPose = CircularDrive.drivingHand.trackedObject?.poseAction;
            SteamVR_Action_Pose_Source handPoseSource = handPose.GetSourceMap()[SteamVR_Input_Sources.Any];

            CircularDrive.drivingHand.trackedObject?.poseAction?.SetPose();
            CircularDrive.drivingHand.skeleton.BlendToPoser(Poser, 0f);
        }
    }*/

}
