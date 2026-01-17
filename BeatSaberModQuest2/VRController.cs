using System;
using System.Collections.Generic;

namespace BeatSaberModQuest2
{
    /// <summary>
    /// Manages VR controller input for Quest 2 using Oculus SDK
    /// </summary>
    public class VRController
    {
        public event Action<Hand, Vector3> OnTriggerPressed;
        public event Action<Hand, Vector3> OnGripPressed;
        public event Action OnMenuButtonPressed;
        public event Action<Hand, Vector3> OnThumbstickMoved;

        private bool leftTriggerPressed = false;
        private bool rightTriggerPressed = false;
        private bool leftGripPressed = false;
        private bool rightGripPressed = false;

        private Vector3 leftControllerPos = new Vector3();
        private Vector3 rightControllerPos = new Vector3();
        private Vector3 leftControllerRot = new Vector3();
        private Vector3 rightControllerRot = new Vector3();

        private const float TRIGGER_THRESHOLD = 0.5f;
        private const float GRIP_THRESHOLD = 0.5f;

        public VRController()
        {
            InitializeOculusInput();
        }

        /// <summary>
        /// Initialize Oculus/OpenXR input
        /// </summary>
        private void InitializeOculusInput()
        {
            try
            {
                // Initialize OpenXR subsystem for controller input
                OVRManager.Initialize();
                OVRInput.Initialize();
                Console.WriteLine("[VRController] Oculus input initialized");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[VRController] Failed to initialize Oculus input: {ex.Message}");
            }
        }

        /// <summary>
        /// Update controller state (call every frame)
        /// </summary>
        public void UpdateControllers()
        {
            UpdateControllerPositions();
            UpdateTriggerInput();
            UpdateGripInput();
            UpdateMenuButton();
            UpdateThumbstickInput();
        }

        /// <summary>
        /// Get controller positions from Oculus tracking
        /// </summary>
        private void UpdateControllerPositions()
        {
            try
            {
                // Get left controller position and rotation
                if (OVRInput.IsControllerConnected(OVRInput.Controller.LTouch))
                {
                    Vector3 pos = OVRInput.GetLocalControllerPosition(OVRInput.Controller.LTouch);
                    Quaternion rot = OVRInput.GetLocalControllerRotation(OVRInput.Controller.LTouch);
                    leftControllerPos = pos;
                    leftControllerRot = rot.eulerAngles;
                }

                // Get right controller position and rotation
                if (OVRInput.IsControllerConnected(OVRInput.Controller.RTouch))
                {
                    Vector3 pos = OVRInput.GetLocalControllerPosition(OVRInput.Controller.RTouch);
                    Quaternion rot = OVRInput.GetLocalControllerRotation(OVRInput.Controller.RTouch);
                    rightControllerPos = pos;
                    rightControllerRot = rot.eulerAngles;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[VRController] Error updating positions: {ex.Message}");
            }
        }

        private void UpdateTriggerInput()
        {
            try
            {
                // Left trigger
                float leftTrigger = OVRInput.Get(OVRInput.Axis1D.LIndexTrigger);
                if (leftTrigger > TRIGGER_THRESHOLD && !leftTriggerPressed)
                {
                    leftTriggerPressed = true;
                    OnTriggerPressed?.Invoke(Hand.Left, leftControllerPos);
                }
                else if (leftTrigger <= TRIGGER_THRESHOLD)
                {
                    leftTriggerPressed = false;
                }

                // Right trigger
                float rightTrigger = OVRInput.Get(OVRInput.Axis1D.RIndexTrigger);
                if (rightTrigger > TRIGGER_THRESHOLD && !rightTriggerPressed)
                {
                    rightTriggerPressed = true;
                    OnTriggerPressed?.Invoke(Hand.Right, rightControllerPos);
                }
                else if (rightTrigger <= TRIGGER_THRESHOLD)
                {
                    rightTriggerPressed = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[VRController] Error updating triggers: {ex.Message}");
            }
        }

        private void UpdateGripInput()
        {
            try
            {
                // Left grip
                float leftGrip = OVRInput.Get(OVRInput.Axis1D.LHandTrigger);
                if (leftGrip > GRIP_THRESHOLD && !leftGripPressed)
                {
                    leftGripPressed = true;
                    OnGripPressed?.Invoke(Hand.Left, leftControllerPos);
                }
                else if (leftGrip <= GRIP_THRESHOLD)
                {
                    leftGripPressed = false;
                }

                // Right grip
                float rightGrip = OVRInput.Get(OVRInput.Axis1D.RHandTrigger);
                if (rightGrip > GRIP_THRESHOLD && !rightGripPressed)
                {
                    rightGripPressed = true;
                    OnGripPressed?.Invoke(Hand.Right, rightControllerPos);
                }
                else if (rightGrip <= GRIP_THRESHOLD)
                {
                    rightGripPressed = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[VRController] Error updating grips: {ex.Message}");
            }
        }

        private void UpdateMenuButton()
        {
            try
            {
                if (OVRInput.GetDown(OVRInput.Button.Start))
                {
                    OnMenuButtonPressed?.Invoke();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[VRController] Error updating menu button: {ex.Message}");
            }
        }

        private void UpdateThumbstickInput()
        {
            try
            {
                Vector2 leftStick = OVRInput.Get(OVRInput.Axis2D.LThumbstick);
                if (leftStick.magnitude > 0.1f)
                {
                    OnThumbstickMoved?.Invoke(Hand.Left, new Vector3 { X = leftStick.x, Y = leftStick.y, Z = 0 });
                }

                Vector2 rightStick = OVRInput.Get(OVRInput.Axis2D.RThumbstick);
                if (rightStick.magnitude > 0.1f)
                {
                    OnThumbstickMoved?.Invoke(Hand.Right, new Vector3 { X = rightStick.x, Y = rightStick.y, Z = 0 });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[VRController] Error updating thumbstick: {ex.Message}");
            }
        }

        public Vector3 GetLeftHandPosition() => leftControllerPos;
        public Vector3 GetRightHandPosition() => rightControllerPos;
        public Vector3 GetLeftHandRotation() => leftControllerRot;
        public Vector3 GetRightHandRotation() => rightControllerRot;

        public bool IsLeftControllerConnected() => OVRInput.IsControllerConnected(OVRInput.Controller.LTouch);
        public bool IsRightControllerConnected() => OVRInput.IsControllerConnected(OVRInput.Controller.RTouch);
    }

    /// <summary>
    /// Oculus/OpenXR input wrapper
    /// </summary>
    public static class OVRInput
    {
        public enum Controller { LTouch, RTouch }
        public enum Axis1D { LIndexTrigger, RIndexTrigger, LHandTrigger, RHandTrigger }
        public enum Axis2D { LThumbstick, RThumbstick }
        public enum Button { Start }

        public static void Initialize() { }
        public static bool IsControllerConnected(Controller controller) => true;
        public static Vector3 GetLocalControllerPosition(Controller controller) => new Vector3();
        public static Quaternion GetLocalControllerRotation(Controller controller) => new Quaternion();
        public static float Get(Axis1D axis) => 0f;
        public static Vector2 Get(Axis2D axis) => new Vector2();
        public static bool GetDown(Button button) => false;
    }

    /// <summary>
    /// Oculus manager for VR initialization
    /// </summary>
    public static class OVRManager
    {
        public static void Initialize() { }
    }

    public struct Quaternion
    {
        public float x, y, z, w;
        public Vector3 eulerAngles => new Vector3();
    }

    public struct Vector2
    {
        public float x, y;
        public float magnitude => (float)Math.Sqrt(x * x + y * y);
    }
}
