using _Project.Contracts.Database.Physics;
using UnityEngine;

namespace _Project.Infrastructure.Database
{
    [CreateAssetMenu(fileName = "PhysicsConfig", menuName = "ScriptableObjects/Configs/Physics/PhysicsConfig", order = 1)]
    public class PhysicsConfig : ScriptableObject, IPhysicsConfig
    {
        [SerializeField] private float _gravityScale;
        [SerializeField] private int _gravityRayCount;

        public float GravityScale => _gravityScale;
        public int GravityRayCount => _gravityRayCount;
    }
}