using UnityEngine;
using UnityEngine.UI;

public class UICanvasAlwaysOnTop : MonoBehaviour
{
    private void Start()
    {
        // Récupère tous les éléments graphiques (Images, Textes, RawImages...)
        var graphics = GetComponentsInChildren<Graphic>(true);

        foreach (var graphic in graphics)
        {
            // On part du material de base ou existant
            Material baseMat = graphic.materialForRendering;
            
            // On crée une copie pour ne pas casser les autres UI
            Material newMat = new Material(baseMat);
            
            // L'astuce : On force le mode de test Z à "Always" (8)
            // Unity UI/Default shader utilise cette propriété cachée
            newMat.SetInt("unity_GUIZTestMode", (int)UnityEngine.Rendering.CompareFunction.Always);
            
            graphic.material = newMat;
        }
    }
}