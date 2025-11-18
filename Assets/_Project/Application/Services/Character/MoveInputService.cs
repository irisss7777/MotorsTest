using System;
using _Project.Application.Services.MessageBus;
using _Project.Contracts.DTO.Character;
using _Project.Domain.Character;
using Cysharp.Threading.Tasks;
using MessagePipe;
using UniRx;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;
using Vector2 = UnityEngine.Vector2;

namespace _Project.Application.Services
{
    public class MoveInputService : IDisposable
    {
        private readonly float _jumpTime;

        private readonly MoveInputMessageBus _moveInputMessageBus;

        private CharacterModel _characterModel;

        public ReactiveProperty<Vector2> MoveDirection { get; private set; }

        public MoveInputService(CharacterModel characterModel, float jumpTime, MoveInputMessageBus moveInputMessageBus)
        {
            MoveDirection = new ReactiveProperty<Vector2>(Vector2.zero);

            _characterModel = characterModel;
            _moveInputMessageBus = moveInputMessageBus;

            _jumpTime = jumpTime;
            
            _moveInputMessageBus.Subscribe((dto) => OnMove(dto.WalkDirection));
            _moveInputMessageBus.SubscribeJump(OnJump);
            _moveInputMessageBus.SubscribeStopWalk(OnMoveCanceled);
            
            _moveInputMessageBus.SubscribeInputMove((message) => OnMove(message.ReadValue<Vector2>()));
            _moveInputMessageBus.SubscribeInputJump((message) => OnJump());
            _moveInputMessageBus.SubscribeInputStopMove((message) => OnMoveCanceled());
        }

        private void OnJump()
        {
            MoveDirection.Value = new Vector2(MoveDirection.Value.x, _characterModel.JumpForce);
            
            Jump().Forget();
        }

        private async UniTask Jump()
        {
            while (MoveDirection.Value.y > 0)
            {
                MoveDirection.Value = new Vector2(MoveDirection.Value.x, MoveDirection.Value.y - Time.deltaTime * _jumpTime);

                await UniTask.Yield();
            }

            MoveDirection.Value = new Vector2(MoveDirection.Value.x, 0);
        }

        private void OnMove(Vector2 moveDirection)
        {
            MoveDirection.Value = new Vector2(moveDirection.x * _characterModel.MoveSpeed, MoveDirection.Value.y);
        }
        
        private void OnMoveCanceled()
        {
            MoveDirection.Value = new Vector2(0, MoveDirection.Value.y);
        }

        public void Dispose()
        {
            MoveDirection?.Dispose();
            
            _moveInputMessageBus.Dispose();
        }
    }
}