using UnityEngine;
using System.Collections;

namespace Assets._Project.Code
{
	public class Team: MonoBehaviour
	{
        [Tooltip("0 = Player, 1 = Enemy (пока так).")]
        public int teamId = 0;
    }
}