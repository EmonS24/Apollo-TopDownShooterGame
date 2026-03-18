using UnityEngine;

namespace TopDown.Movement
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Mover : MonoBehaviour
    {
        [SerializeField] private float movementSpeed;
        [SerializeField] private float sprintMultiplier = 1.5f;

        private Rigidbody2D rb;
        protected Vector3 currentInput;
        public Vector3 CurrentInput => currentInput;

        private bool isSprinting;
        private PlayerStamina playerStamina;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            playerStamina = GetComponent<PlayerStamina>();
        }

        public void SetSprinting(bool sprint)
        {
            bool isMoving = currentInput != Vector3.zero;

            if (playerStamina != null && (!playerStamina.CanSprint || !isMoving))
                isSprinting = false;
            else
                isSprinting = sprint && isMoving;

            playerStamina?.SetSprinting(isSprinting);
        }

        private void FixedUpdate()
        {
            float speed = movementSpeed * (isSprinting ? sprintMultiplier : 1f);
            rb.velocity = speed * currentInput.normalized * Time.fixedDeltaTime;
        }
    }
}
