using UnityEngine;
using UnityEngine.InputSystem;

namespace TopDown.Movement
{
    [RequireComponent(typeof(PlayerInput))]
    public class PlayerMovement : Mover
    {
        private bool isSprintPressed;

        private void OnMove(InputValue value)
        {
            Vector3 playerInput = new Vector3(value.Get<Vector2>().x, value.Get<Vector2>().y, 0);
            currentInput = playerInput;
        }

        private void OnSprint(InputValue value)
        {
            isSprintPressed = value.isPressed;
        }

        private void Update()
        {
            bool isTryingToSprint = isSprintPressed && currentInput != Vector3.zero;
            SetSprinting(isTryingToSprint);
        }
    }
}
