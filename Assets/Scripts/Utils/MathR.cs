
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System.Collections.Generic;
using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public static class MathR
    {
        private const float HALF = 0.5f;

        public static Vector3 GetBoundsCenter(List<Vector3Int> pPositions)
        {
            if (pPositions.Count == 0)
                return Vector3.zero;

            Vector3 lMin = Vector3.one * float.MaxValue;
            Vector3 lMax = Vector3.one * float.MinValue;

            foreach (Vector3Int lPos in pPositions)
            {
                lMin = Vector3.Min(lMin, lPos);
                lMax = Vector3.Max(lMax, lPos);
            }

            return (lMin + lMax) * HALF;
        }

        public static Vector3 GetOrbitPosition(Vector3 pPivot, float pPitch, float pYaw, float pDistance, out Quaternion pRotation)
        {
            pRotation = Quaternion.Euler(pPitch, pYaw, 0f);
            return pPivot - (pRotation * Vector3.forward * pDistance);
        }
    }
}
