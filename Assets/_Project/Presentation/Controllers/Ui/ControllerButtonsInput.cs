using _Project.Contracts.DTO.Character;
using MessagePipe;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace _Project.Presentation.Controllers.Ui
{
    public class ControllerButtonsInput : MonoBehaviour
    {
        [SerializeField] private Button _jumpButton;
        
        [Inject] private readonly IPublisher<CharacterWalkDTO> _characterWalk;
        [Inject] private readonly IPublisher<CharacterJumpSignal> _characterJump;
        [Inject] private readonly IPublisher<CharacterStopWalkSignal> _characterStopWalk;

        private DisposableBagBuilder _disposable;

        private void OnEnable()
        {
            _jumpButton?.onClick.AddListener(() =>
                _characterJump.Publish(new CharacterJumpSignal()));
        }

        public void OnPointerDown(int direction)
        {
            _characterWalk.Publish(new CharacterWalkDTO(new Vector2(direction, 0)));
        }
        
        public void OnPointerUp()
        {
            _characterStopWalk.Publish(new CharacterStopWalkSignal());
        }
    }
}