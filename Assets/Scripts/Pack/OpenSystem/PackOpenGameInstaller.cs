using Project.CardSystem;
using UnityEngine;
using Zenject;

namespace Project.PackSystem
{
    public class PackOpenGameInstaller : MonoInstaller
    {
        [SerializeField] private PackView _packView;
        [SerializeField] private Transform _packHolder;

        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<PackController>().AsSingle();
            Container.BindFactory<PackData, PackView, PackView.Factory>().FromComponentInNewPrefab(_packView)
                .UnderTransform(_packHolder);
        }
    }
}