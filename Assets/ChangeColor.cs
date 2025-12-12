using UnityEngine;

public class ChangeColor : MonoBehaviour
{
    public Renderer targetRenderer;

    public void setColorRed(){

        // targetRendererがnullでない場合
        // nullだとエラーが起こるため
        if(targetRenderer != null){
            targetRenderer.material.color = Color.red;
        }
    }
}
