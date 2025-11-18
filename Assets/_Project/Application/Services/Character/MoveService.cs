using System;
using _Project.Application.Services.Core;
using MessagePipe;
using UniRx;
using UnityEngine;

namespace _Project.Application.Services
{
    public class MoveService : IDisposable
    {
        private readonly MoveInputService _moveInput;
        private readonly FinalizeForceService _finalizeForceService;

        private readonly CompositeDisposable _disposable = new CompositeDisposable();
        
        public MoveService(MoveInputService moveInput, FinalizeForceService finalizeForceService)
        {
            _finalizeForceService = finalizeForceService;
            _moveInput = moveInput;

            _moveInput.MoveDirection.Subscribe(CalculateMove).AddTo(_disposable);
        }

        private void CalculateMove(Vector2 force)
        {
            _finalizeForceService.SetForce(force);
        }

        public void Dispose()
        {
            _finalizeForceService?.Dispose();
            _disposable?.Dispose();
        }
    }
}