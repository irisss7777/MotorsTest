using UnityEngine;

namespace _Project.Contracts.Presentation.Character
{
    public interface ICharacterView
    {
        public Transform Transform { get; }

        public void SetForce(Vector2 force);
        public void SetGravityRotation(Vector2 gravityForce);
    }
}