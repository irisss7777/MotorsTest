using _Project.Contracts.Signal.Character;
using DG.Tweening;
using MessagePipe;
using UnityEngine;
using Zenject;

namespace _Project.Presentation.UI
{
    public class StartGameView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _startGameGroup;
        
        [Inject] private readonly ISubscriber<CreateCharacterSignal> _createCharacterPub;

        private DisposableBagBuilder _disposable;
        
        private void OnEnable()
        {
            _disposable = DisposableBag.CreateBuilder();
            
            _createCharacterPub.Subscribe((message) => StartGame()).AddTo(_disposable);
        }

        private void StartGame()
        {
            _startGameGroup.interactable = false;
            _startGameGroup.DOFade(0, 0.6f).OnComplete(() => _startGameGroup.gameObject.SetActive(false));
        }

        private void OnDisable()
        {
            _disposable.Build().Dispose();
        }
    }
}