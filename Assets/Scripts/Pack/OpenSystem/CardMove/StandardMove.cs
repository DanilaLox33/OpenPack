using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Project.PackSystem
{
    public class StandardMove : CardOpenMove
    {
        public StandardMove(List<Vector3> position, float timeMove) : base(position, timeMove)
        {
        }

        public override void CardMove(Transform card)
        {
            card.DOMove(GetNextPosition(), TimeToMove);
        }

        public override void CardsMove(List<Transform> cards)
        {
            foreach (var card in cards) CardMove(card);
        }
    }
}