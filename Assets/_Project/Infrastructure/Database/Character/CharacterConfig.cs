using _Project.Contracts.Database.Character;
using UnityEngine;

namespace _Project.Infrastructure.Database.Character
{
    [CreateAssetMenu(fileName = "CharacterConfig", menuName = "ScriptableObjects/Configs/Character/CharacterConfig", order = 1)]
    public class CharacterConfig : ScriptableObject, ICharacterConfig
    {
        [SerializeField] private float _moveSpeed;
        [SerializeField] private float _jumpForce;
        [SerializeField] private float _jumpTime;
        
        public float MoveSpeed => _moveSpeed;
        public float JumpForce => _jumpForce;
        public float JumpTime => _jumpTime;
    }
}