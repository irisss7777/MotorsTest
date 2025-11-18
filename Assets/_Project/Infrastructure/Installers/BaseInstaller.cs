using _Project.Application.Services.Core;
using _Project.Application.Services.MessageBus;
using _Project.Infrastructure.Factory;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class BaseInstaller : MonoInstaller
{
    [SerializeField] private int _updateTime;
    [SerializeField] private InputActionAsset _inputActions;
        
    public override void InstallBindings()
    {
        InputInstall();
        
        CoreServiceInstall();

        FactoryInstall();
    }

    private void InputInstall()
    {
        Container.Bind<InputActionAsset>().FromInstance(_inputActions);
    }

    private void CoreServiceInstall()
    {
        CustomUpdate customUpdate = new CustomUpdate(_updateTime);
        Container.BindInterfacesAndSelfTo<CustomUpdate>().FromInstance(customUpdate).AsSingle();
        
        Container.BindInterfacesAndSelfTo<FactoryMessageBus>().AsSingle();
        Container.BindInterfacesAndSelfTo<MoveInputMessageBus>().AsSingle();
    }

    private void FactoryInstall()
    {
        Container.BindInterfacesAndSelfTo<CharacterServiceFactory>().AsSingle();
        Container.BindInterfacesAndSelfTo<CharacterViewFactory>().AsSingle();
        Container.BindInterfacesAndSelfTo<CharacterModelFactory>().AsSingle();
    }
}