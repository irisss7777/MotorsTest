using UnityEngine;

namespace _Project.Contracts.DTO.Character
{
    public struct CharacterWalkDTO
    {
        public Vector2 WalkDirection;

        public CharacterWalkDTO(Vector2 walkDirection)
        {
            WalkDirection = walkDirection;
        }
    }
}