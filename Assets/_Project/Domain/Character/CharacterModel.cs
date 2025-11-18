using UnityEngine;

namespace _Project.Domain.Character
{
    public class CharacterModel
    {
        private readonly float _moveSpeed;
        private readonly float _jumpForce;
        
        private Vector2 _surfaceNormal;

        public float MoveSpeed => _moveSpeed;
        public float JumpForce => _jumpForce;

        public Vector2 SurfaceNormal => _surfaceNormal;

        public CharacterModel(float moveSpeed, float jumpForce)
        {
            _moveSpeed = moveSpeed;
            _jumpForce = jumpForce;
        }

        public void SetNormal(Vector2 normal)
        {
            _surfaceNormal = normal;
        }
    }
}