using _Project.Application.Services.Core;
using _Project.Contracts.DTO.Character;
using _Project.Contracts.Signal.Character;
using _Project.Infrastructure.Factory;
using MessagePipe;
using UnityEngine;
using Zenject;

public class MessagePipeInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        var options = Container.BindMessagePipe();
        
        FactoryInstall(options);

        InputInstall(options);
    }

    private void FactoryInstall(MessagePipeOptions options)
    {
        Container.BindMessageBroker<CreateCharacterSignal>(options);
    }

    private void InputInstall(MessagePipeOptions options) 
    {
        Container.BindMessageBroker<CharacterWalkDTO>(options);
        Container.BindMessageBroker<CharacterJumpSignal>(options);
        Container.BindMessageBroker<CharacterStopWalkSignal>(options);
    }
}