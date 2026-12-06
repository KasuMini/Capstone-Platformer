using UnityEngine;
using CustomEvents.Andrew;

namespace Items.Andrew
{
    public class ShieldItem : PlayerItem
    {
        [SerializeField] private LayerMask _layerMask;
        private Vector2 _playerPos;
        private Vector2 _pivotPos;

        public override void TriggerAction()
        {
            
        }
    }
}
