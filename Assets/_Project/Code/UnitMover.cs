using UnityEngine;
using System.Collections;

namespace Assets._Project.Code
{
	[RequireComponent(typeof(Collider))]
	public class UnitMover: MonoBehaviour
	{
        [SerializeField] private float moveSpeed = 6f;
        [SerializeField] private float stopDistance = 0.2f;

        private Vector3 target;
        private bool hasTarget;

        public void SetMoveTarget(Vector3 worldPos)
        {
            target = worldPos;
            hasTarget = true;
        }

        // Update is called once per frame
        void Update()
		{
            if (!hasTarget) return;

            Vector3 pos = transform.position;
            Vector3 to = target - pos;
            to.y = 0f; // двигаемся по земле

            float dist = to.magnitude;
            if (dist <= stopDistance)
            {
                hasTarget = false;
                return;
            }

            Vector3 dir = to / dist;
            transform.position = pos + dir * moveSpeed * Time.deltaTime;

            // Повернём юнита по направлению движения (красиво и полезно)
            if (dir.sqrMagnitude > 0.0001f)
            {
                Quaternion rot = Quaternion.LookRotation(dir, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, rot, 12f * Time.deltaTime);
            }
        }
	}
}