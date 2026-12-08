
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public interface IColorable
    {
        MeshRenderer ModelRenderer { get; }
        EColor BlockColor { get; set; }

        void UpdateMaterialColor();
    }
}
