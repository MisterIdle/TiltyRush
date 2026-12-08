
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public interface IRotatable
    {
        Vector3Int CurrentDirection { get; }
        void SetDirection(Vector3Int pDirection);
    }
}
