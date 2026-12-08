
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using UnityEngine;

namespace Com.IsartDigital.Rush
{
    [Serializable]
    public class InventoryItem
    {
        public BlockBehavior prefab;
        public Vector3Int direction;
        public EColor color;
        public int quantity;

        public InventoryItem(BlockBehavior pPrefab, Vector3Int pDirection, EColor pColor, int pQuantity)
        {
            prefab = pPrefab;
            direction = pDirection;
            color = pColor;
            quantity = pQuantity;
        }
    }
}
