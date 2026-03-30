using Project.CardSystem;
using UnityEngine;
using Zenject;

namespace Project.PackSystem
{
    public class CardInstaller : MonoInstaller
    {
        [SerializeField] private Transform _cardPool;
        [SerializeField] private CardPackView _cardView;

        public override void InstallBindings()
        {
            Container.BindFactory<CardData, CardPackView, CardPackView.Factory>().FromComponentInNewPrefab(_cardView);
            Container.BindMemoryPool<CardPackView, CardPackView.Pool>().WithInitialSize(5)
                .FromComponentInNewPrefab(_cardView).UnderTransform(_cardPool);
        }
    }
}