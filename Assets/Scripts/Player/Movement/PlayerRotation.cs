using UnityEngine;
using UnityEngine.InputSystem;

namespace TopDown.Movement
{
    public class PlayerRotation : Rotator
    {
        [Header("Torso & Legs")]
        [SerializeField] private Transform torso;
        [SerializeField] private Transform legs;

        private Vector3 mouseWorldPosition;

        private void OnLook(InputValue value)
        {
            mouseWorldPosition = Camera.main.ScreenToWorldPoint(value.Get<Vector2>());
            mouseWorldPosition.z = 0f;
        }

        private void Update()
        {
            LookAt(torso, mouseWorldPosition);
            LookAt(legs, mouseWorldPosition);
        }
    }
}
