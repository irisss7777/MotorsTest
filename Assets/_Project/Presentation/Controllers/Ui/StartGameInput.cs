using _Project.Contracts.Signal.Character;
using MessagePipe;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace _Project.Presentation.Controllers.Ui
{
    public class StartGameInput : MonoBehaviour
    {
        [SerializeField] private Button _startGameButton;

        [Inject] private readonly IPublisher<CreateCharacterSignal> _createCharacterPub;

        private void OnEnable()
        {
            _startGameButton?.onClick.AddListener(() => _createCharacterPub.Publish(new CreateCharacterSignal()));
        }
    }
}