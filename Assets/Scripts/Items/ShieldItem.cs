using UnityEngine;
using CustomEvents.Andrew;

namespace Items.Andrew
{
    public class ShieldItem : PlayerItem
    {
        [SerializeField] private GameObject _player;

        private SpringJoint2D _springJoint;
        [SerializeField] private LineRenderer _lineRenderer; 
        [SerializeField] private LayerMask _layerMask;

        [SerializeField] private float _frequency;
        private Vector2 _collisionPosition;
        

        public override void TriggerAction()
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.right, 20f, _layerMask);
            if (hit)
            {
                Debug.Log("hit");
                _collisionPosition = hit.point;
            }
            Vector2 position = _player.transform.position;
            Vector2 direction = _collisionPosition - position;
            if (hit.collider != null)
            {
                SpringJoint2D rope = _player.AddComponent<SpringJoint2D>();
                rope.enableCollision = false;
                rope.frequency = _frequency;
                rope.connectedAnchor = _collisionPosition;
                rope.enabled = true;

                GameObject.DestroyImmediate(_springJoint);
                _springJoint = rope;
            }
        }

        private void LateUpdate()
        {
            if (_springJoint != null)
            {
                _lineRenderer.enabled = true;
                _lineRenderer.SetVertexCount(2);
                _lineRenderer.SetPosition(0, _player.transform.position);
                _lineRenderer.SetPosition(1, _springJoint.connectedAnchor);
            }
            else
            {
                _lineRenderer.enabled = false;
            }
        }

    }
}
