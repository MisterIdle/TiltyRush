
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public static class Extension
    {
        private const string SUFFIX = "(Clone)";

        public static Color GetColor(this EColor pColor)
        {
            switch (pColor)
            {
                case EColor.White:
                    return Color.white;

                case EColor.Orange:
                    return Color.orange;

                case EColor.Magenta:
                    return Color.magenta;

                case EColor.LightBlue:
                    return Color.lightBlue;

                case EColor.Yellow:
                    return Color.yellow;

                case EColor.Lime:
                    return Color.limeGreen;

                case EColor.Pink:
                    return Color.pink;

                case EColor.Gray:
                    return Color.gray;

                case EColor.LightGray:
                    return Color.lightGray;

                case EColor.Cyan:
                    return Color.cyan;

                case EColor.Purple:
                    return Color.purple;

                case EColor.Blue:
                    return Color.blue;

                case EColor.Brown:
                    return Color.brown;

                case EColor.Green:
                    return Color.green;

                case EColor.Red:
                    return Color.red;

                case EColor.Black:
                    return Color.black;

                default:
                    return Color.white;
            }
        }

        public static string CleanCloneName(this string pName)
        {
            if (string.IsNullOrEmpty(pName))
                return string.Empty;

            return pName.Replace(SUFFIX, string.Empty).Trim();
        }

        public static Vector3Int GetBlockDirection(this BlockBehavior pBlock)
        {
            if (pBlock is IRotatable lRotatable)
                return lRotatable.CurrentDirection;

            return Vector3Int.zero;
        }

        public static EColor GetBlockColor(this BlockBehavior pBlock)
        {
            if (pBlock is IColorable lColorable)
                return lColorable.BlockColor;

            return default;
        }

        public static void ApplyConfiguration(this BlockBehavior pBlock, Vector3Int pDirection, EColor pColor)
        {
            if (pBlock is IRotatable lRotatable)
            {
                if (pDirection != Vector3Int.zero)
                    lRotatable.SetDirection(pDirection);
            }

            if (pBlock is IColorable lColorable)
            {
                lColorable.BlockColor = pColor;
                lColorable.UpdateMaterialColor();
            }
        }

        public static void SetCollidersEnabled(this GameObject pObject, bool pEnabled)
        {
            foreach (Collider lCollider in pObject.GetComponentsInChildren<Collider>(true))
                lCollider.enabled = pEnabled;
        }

        public static void SetLayerRecursive(this GameObject pObject, int pLayer)
        {
            pObject.layer = pLayer;

            foreach (Transform lChild in pObject.transform)
                lChild.gameObject.SetLayerRecursive(pLayer);
        }

        public static void ApplyPreviewColor(this Renderer pRenderer, EColor pColor)
        {
            if (pRenderer == null)
                return;

            if (!Application.isPlaying || !pRenderer.gameObject.scene.IsValid())
                return;

            pRenderer.material.color = GetColor(pColor);
        }
    }
}
