using UnityEngine;
using UnityEngine.AI;

namespace Scripts.Utilities
{
    public static class Utilities_NavMesh
    {
        public static bool IsPositionOnNavMesh(
            Vector3 pos,
            float rayDistance = 2f,
            float sampleRadius = 0.5f,
            int navMeshAreaMask = NavMesh.AllAreas)
        {
            if (NavMesh.SamplePosition(pos, out NavMeshHit navHit, sampleRadius, navMeshAreaMask))
            {
                return true;
            }
            return false;
        }
    }
}