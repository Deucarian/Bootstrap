using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Deucarian.Bootstrap.Editor
{
    internal sealed class BootstrapBrandMark : Image
    {
        internal BootstrapBrandMark()
        {
            name = "bootstrap-brand-icon";
            pickingMode = PickingMode.Ignore;
            scaleMode = ScaleMode.ScaleToFit;
            AddToClassList("bootstrap-brand-icon");
            image = AssetDatabase.LoadAssetAtPath<Texture2D>(DeucarianBootstrapPackageConstants.LogoAssetPath);
        }
    }
}
