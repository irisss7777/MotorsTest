using System;
using _Project.Contracts.DTO.Character;
using MessagePipe;
using UnityEngine.InputSystem;
using Zenject;

namespace _Project.Application.Services.MessageBus
{
    public class MoveInputMessageBus : IDisposable, IInitializable
    {
        [Inject] private readonly ISubscriber<CharacterWalkDTO> _characterWalk;
        [Inject] private readonly ISubscriber<CharacterJumpSignal> _characterJump;
        [Inject] private readonly ISubscriber<CharacterStopWalkSignal> _characterStopWalk;
        
        [Inject] private InputActionAsset _inputActionAsset;
        
        private InputAction _moveAction;
        private InputAction _jumpAction;
        
        private event Action<InputAction.CallbackContext> OnWalk;
        private event Action<InputAction.CallbackContext> OnJump;
        private event Action<InputAction.CallbackContext> OnStopMove;

        private DisposableBagBuilder _disposable;
        
        public void Initialize()
        {
            _disposable = DisposableBag.CreateBuilder();

            _moveAction = _inputActionAsset.FindActionMap("Player").FindAction("Move");
            _jumpAction = _inputActionAsset.FindActionMap("Player").FindAction("Jump");
            
            _moveAction.Enable();
            _jumpAction.Enable();
        }
        
        public void Subscribe(Action<CharacterWalkDTO> handler) => _characterWalk.Subscribe((message) => handler.Invoke(message)).AddTo(_disposable);
        
        public void SubscribeJump(Action handler) => _characterJump.Subscribe((message) => handler.Invoke()).AddTo(_disposable);
        public void SubscribeStopWalk(Action handler) => _characterStopWalk.Subscribe((message) => handler.Invoke()).AddTo(_disposable);

        public void SubscribeInputMove(Action<InputAction.CallbackContext> handler)
        {
            OnWalk = handler;
            _moveAction.performed += OnWalk;
        }
        
        public void SubscribeInputJump(Action<InputAction.CallbackContext> handler)
        {
            OnJump = handler;
            _jumpAction.performed += OnJump;
        }
        
        public void SubscribeInputStopMove(Action<InputAction.CallbackContext> handler)
        {
            OnStopMove = handler;
            _moveAction.canceled += OnStopMove;
        }
        
        public void Dispose()
        {
            _disposable.Build().Dispose();
            
            _moveAction.performed -= OnWalk;
            _jumpAction.performed -= OnJump;
            _moveAction.canceled -= OnStopMove;
            
            _moveAction?.Disable();
            _jumpAction?.Disable();
        }
    }
}