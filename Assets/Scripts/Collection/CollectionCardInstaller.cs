using Project.CardSystem;
using UnityEngine;
using Zenject;

namespace Project.CardCollection
{
    public class CollectionCardInstaller : MonoInstaller
    {
        [SerializeField] private CollectionCardView _cardView;
        [SerializeField] private CardDustSystem _cardDustSystem;
        [SerializeField] private Transform _cardHolder;

        public override void InstallBindings()
        {
            Container.BindFactory<CardData, CollectionCardView, CollectionCardView.Factory>()
                .FromComponentInNewPrefab(_cardView);
            Container.BindMemoryPool<CollectionCardView, CollectionCardView.Pool>().WithInitialSize(10)
                .FromComponentInNewPrefab(_cardView).UnderTransform(_cardHolder);
            Container.BindInterfacesAndSelfTo<CollectionController>().AsSingle();
            Container.BindInterfacesAndSelfTo<CardDustSystem>().FromInstance(_cardDustSystem).AsSingle();
        }
    }
}