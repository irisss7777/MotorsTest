using _Project.Contracts.Database.Character;
using _Project.Contracts.Database.Physics;
using _Project.Infrastructure.Database;
using _Project.Infrastructure.Database.Character;
using UnityEngine;
using Zenject;

[CreateAssetMenu(fileName = "ScriptableInstaller", menuName = "Installers/ScriptableInstaller")]
public class ScriptableInstaller : ScriptableObjectInstaller<ScriptableInstaller>
{
    [SerializeField] private CharacterConfig _characterConfig;
    [SerializeField] private CharacterViewConfig _characterViewConfig;
    [SerializeField] private PhysicsConfig _physicsConfig;
    
    public override void InstallBindings()
    {
        Container.Bind<ICharacterConfig>().FromInstance(_characterConfig).AsSingle();
        Container.Bind<ICharacterViewConfig>().FromInstance(_characterViewConfig).AsSingle();
        Container.Bind<IPhysicsConfig>().FromInstance(_physicsConfig).AsSingle();
    }
}