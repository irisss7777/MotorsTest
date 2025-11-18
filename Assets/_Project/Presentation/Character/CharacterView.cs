using System;
using _Project.Contracts.Presentation.Character;
using DG.Tweening;
using UnityEngine;

namespace _Project.Presentation.Character
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class CharacterView : MonoBehaviour, ICharacterView
    {
        [SerializeField] private float _rotationDuration = 0.7f;
        [SerializeField] private Ease _rotationEase = Ease.OutBack;
        [SerializeField] private Transform _visualObject;
        
        private Rigidbody2D _rigidbody;
        private Tween _rotationTween;
        private Vector2 _currentGravityDirection = Vector2.down;
        
        public Transform Transform => transform;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
        }

        public void SetForce(Vector2 force)
        {
            _rigidbody.linearVelocity = force;
        }

        public void SetGravityRotation(Vector2 gravityForce)
        {
            if (gravityForce == Vector2.zero || 
                gravityForce.normalized == _currentGravityDirection) 
                return;
            
            _currentGravityDirection = gravityForce.normalized;

            _rotationTween?.Kill();

            _rotationTween = _visualObject.DORotate(
                GetTargetRotation(gravityForce), 
                _rotationDuration, 
                RotateMode.Fast
            ).SetEase(_rotationEase);
        }
        
        private Vector3 GetTargetRotation(Vector2 gravityForce)
        {
            float angle = Mathf.Atan2(gravityForce.y, gravityForce.x) * Mathf.Rad2Deg;
            
            angle += 90f;
            
            return new Vector3(0, 0, angle);
        }

        private void OnDestroy()
        {
            _rotationTween?.Kill();
        }
    }
}