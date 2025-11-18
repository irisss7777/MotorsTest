using System;
using Cysharp.Threading.Tasks;

namespace _Project.Application.Services.Core
{
    public class CustomUpdate
    {
        private readonly int _updateTime;
        public event Action OnUpdate;
        
        public CustomUpdate(int updateTime)
        {
            _updateTime = updateTime;
            
            Update().Forget();
        }

        private async UniTask Update()
        {
            while (true)
            {
                OnUpdate?.Invoke();

                await UniTask.Delay(100 * _updateTime);
            }
        }
    }
}