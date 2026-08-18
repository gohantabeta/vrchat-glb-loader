
using UdonSharp;
using VoyageVoyage;

public class ShowAssetInfo : UdonSharpBehaviour
{
    public GLBLoader loader;
    public HierarchyManager hierarchyManager;

    public TMPro.TextMeshProUGUI copyright;
    public TMPro.TextMeshProUGUI generator;
    public TMPro.TextMeshProUGUI assetName;

    public TMPro.TextMeshProUGUI triangles;
    public TMPro.TextMeshProUGUI images;
    public TMPro.TextMeshProUGUI materials;
    public TMPro.TextMeshProUGUI scale;

    public void SceneLoaded()
    {
        if (loader != null)
        {
            if (copyright != null && generator != null)
            {
                var assetInfoObject = loader.assetInfoObject;
                if (assetInfoObject != null)
                {
                    copyright.text = assetInfoObject.copyright;
                    generator.text = assetInfoObject.generator;
                }
            }

            if (assetName != null || triangles != null || images != null || materials != null)
            {
                var assetInfoObject = loader.assetInfoObject;
                if (assetInfoObject != null)
                {
                    if (assetName != null) { assetName.text = assetInfoObject.assetName; }
                    if (triangles != null) { triangles.text = loader.GetTrianglesCount().ToString(); }
                    if (images != null) { images.text = loader.GetImagesCount().ToString(); }
                    if (materials != null) { materials.text = loader.GetMaterialsCount().ToString(); }
                }
            }
        }

        if (hierarchyManager != null)
        {
            UpdateScaleDisplay(hierarchyManager.GetScale());
        }
        else if (scale != null)
        {
            UpdateScaleDisplay(1f);
        }
    }

    public void UpdateScaleDisplay(float value)
    {
        if (scale == null) { return; }
        scale.text = value.ToString("0.00") + "x";
    }
}
