using System;
using _Project.Application.Services.Core;
using _Project.Contracts.Presentation.Character;
using UnityEngine;

namespace _Project.Application.Services
{
    public class FinalizeForceService : IDisposable
    {
        private readonly CustomUpdate _customUpdate;
        private readonly ICharacterView _characterView;

        private Vector2 _gravityForce = Vector2.zero;
        private Vector2 _moveForce = Vector2.zero;

        public FinalizeForceService(CustomUpdate customUpdate, ICharacterView characterView)
        {
            _customUpdate = customUpdate;
            _characterView = characterView;

            _customUpdate.OnUpdate += PushForce;
        }

        private void PushForce()
        {
            if(_gravityForce == Vector2.zero)
                return;
            
            Vector2 resultForce = ProjectionMovementOnGravity(_moveForce, _gravityForce) + _gravityForce;
            
            _characterView.SetForce(resultForce);
            _characterView.SetGravityRotation(_gravityForce);
        }
        
        private Vector2 ProjectionMovementOnGravity(Vector2 moveForce, Vector2 gravityForce)
        {
            Vector2 a = new Vector2(0, 1);
            Vector2 a1 = new Vector2(1, 0);
            Vector2 b = -gravityForce.normalized;
            
            float cosAngle = Vector2.Dot(a.normalized, b.normalized);
            float sinAngle = (a.x * b.y - a.y * b.x) / (a.magnitude * b.magnitude);
            
            float cosAngleJump = Vector2.Dot(a1.normalized, b.normalized);
            float sinAngleJump = (a1.x * b.y - a1.y * b.x) / (a1.magnitude * b.magnitude);

            Vector2 projectionMove = new Vector2(moveForce.x * cosAngle, moveForce.x * sinAngle);
            Vector2 projectionJump = new Vector2(moveForce.y * cosAngleJump, moveForce.y * sinAngleJump);

            Vector2 resultVector = projectionMove + projectionJump;
    
            return resultVector;
        }

        public void SetGravitry(Vector2 gravity) => _gravityForce = gravity;

        public void SetForce(Vector2 force) => _moveForce = force;

        public void Dispose()
        {
            _customUpdate.OnUpdate -= PushForce;
        }
    }
}