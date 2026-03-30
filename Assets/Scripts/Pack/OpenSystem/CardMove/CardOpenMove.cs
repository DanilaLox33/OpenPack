using System.Collections.Generic;
using UnityEngine;

namespace Project.PackSystem
{
    public abstract class CardOpenMove
    {
        public readonly float TimeToMove;
        protected readonly IEnumerator<Vector3> cardPos;
        private List<Vector3> _position;

        protected CardOpenMove(List<Vector3> position, float timeMove=1.5f)
        {
            cardPos = position.GetEnumerator();
            TimeToMove = timeMove;
        }

        protected CardOpenMove(List<Vector3> position)
        {
            _position = position;
        }

        protected Vector3 GetNextPosition()
        {
            if (cardPos.MoveNext()) return cardPos.Current;

            cardPos.Reset();
            return GetNextPosition();
        }

        public abstract void CardsMove(List<Transform> cards);

        public abstract void CardMove(Transform card);
    }
}