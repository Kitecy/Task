using UnityEngine;

namespace Task
{
    public class PlayerAnimator : MonoBehaviour
    {
        [SerializeField] private Player _player;
        [SerializeField] private Animator _animator;

        private void Update()
        {
            _animator.SetFloat("Speed", _player.CurrentSpeed);
        }
    }
}
