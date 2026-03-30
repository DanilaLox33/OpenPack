using System;
using UnityEngine;
using Zenject;

[CreateAssetMenu(fileName = "GameDataInstaller", menuName = "Installers/GameDataInstaller")]
public class GameDataInstaller : ScriptableObjectInstaller<GameDataInstaller>
{
    [SerializeField] private CardCatalog _cardCatalog;
    [SerializeField] private PackCatalog _packCatalog;

    public override void InstallBindings()
    {
        Container.Bind<CardCatalog>().FromInstance(_cardCatalog).AsSingle();
        Container.Bind<PackCatalog>().FromInstance(_packCatalog).AsSingle();
        Container.Bind(typeof(GameCurrency), typeof(ILateDisposable)).To<DustCurrency>().AsSingle();
        Container.Bind<ISaveSystem>().To<JsonSaveSystem>().AsSingle();
        Container.Bind(typeof(IInventory), typeof(IDisposable), typeof(IInitializable)).To<Inventory>().AsSingle()
            .NonLazy();
    }
}