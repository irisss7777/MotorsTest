using System;
using _Project.Application.Services.Core;
using _Project.Contracts.Database.Physics;
using _Project.Contracts.Presentation.Character;
using UnityEngine;
using Zenject;

namespace _Project.Application.Services
{
    public class NormalizeGravityService : IDisposable
    {
        private readonly CustomUpdate _customUpdate;
        private readonly ICharacterView _characterView;
        private readonly FinalizeForceService _finalizeForceService;
        private readonly IPhysicsConfig _physicsConfig;
        
        public NormalizeGravityService(CustomUpdate customUpdate, ICharacterView characterView, FinalizeForceService finalizeForceService, IPhysicsConfig physicsConfig)
        {
            _customUpdate = customUpdate;
            _characterView = characterView;
            _finalizeForceService = finalizeForceService;
            _physicsConfig = physicsConfig;

            _customUpdate.OnUpdate += CalculateGravityNormal;
        }

        private void CalculateGravityNormal()
        {
            LayerMask layerMask = LayerMask.GetMask("Ground");
            
            float minDistance = float.MaxValue;
            Vector2 closestNormal = Vector2.zero;
            
            float angleStep = 360f / _physicsConfig.GravityRayCount;
    
            for (int i = 0; i < _physicsConfig.GravityRayCount; i++)
            {
                float angle = i * angleStep;
                
                Vector2 direction = new Vector2(
                    Mathf.Cos(angle * Mathf.Deg2Rad), 
                    Mathf.Sin(angle * Mathf.Deg2Rad)
                );
        
                RaycastHit2D hit = Physics2D.Raycast(
                    _characterView.Transform.position, 
                    direction, 
                    Mathf.Infinity, 
                    layerMask
                );

                if (hit.collider != null && hit.distance < minDistance)
                {
                    minDistance = hit.distance;
                    closestNormal = hit.normal;
                }
            }
    
            if (minDistance < float.MaxValue)
            {
                Vector2 gravityDirection = -closestNormal * _physicsConfig.GravityScale;
                _finalizeForceService.SetGravitry(gravityDirection);
            }
        }

        public void Dispose()
        {
            _customUpdate.OnUpdate -= CalculateGravityNormal;
        }
    }
}