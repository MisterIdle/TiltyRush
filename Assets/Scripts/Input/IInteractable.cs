
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public interface IInteractable
    {
        void OnInteract(RaycastHit pHit);
        void OnHold(RaycastHit pHit);
        void OnHover(RaycastHit pHit);
        void OnHoverExit();
        void OnSwipe(Vector2 pDirection);
    }
}
