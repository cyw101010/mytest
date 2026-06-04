using UnityEngine;
using UnityEngine.Experimental.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace CustomPostProcess
{
    public class FxaaFuture: ScriptableRenderPass
    {
       
        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            throw new System.NotImplementedException();
        }
    }

    public class FxaaPass : MonoBehaviour
    {
        
    }
}