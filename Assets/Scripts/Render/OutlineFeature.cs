using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class OutlineFeature : ScriptableRendererFeature
{
    class OutlineRenderPass : ScriptableRenderPass
    {
        private static readonly List<ShaderTagId> s_ShaderTagIds = new List<ShaderTagId>()
        {
            new ShaderTagId("SRPDefaultUnlit"),
            new ShaderTagId("UniversalForward"),
            new ShaderTagId("UniversalForwardOnly"),
        };
        private static readonly int s_ShaderProp_OutlineMask = Shader.PropertyToID("_OutlineMask");
        
        private readonly Material m_OutlineMaterial;
        private readonly Material m_OutlineMaskMaterial;
        private readonly FilteringSettings m_FilteringSettings;
        private readonly MaterialPropertyBlock m_PropertyBlock;
        private RTHandle m_OutlineMaskRT;

        public OutlineRenderPass(Material outlineMaterial, Material outlineMaskMaterial)
        {
            // Configures where the render pass should be injected.
            renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
            
            m_OutlineMaterial = outlineMaterial;
            m_OutlineMaskMaterial = outlineMaskMaterial;
            m_FilteringSettings = new FilteringSettings(RenderQueueRange.opaque, LayerMask.GetMask("Block", "Block2"));
            m_PropertyBlock = new MaterialPropertyBlock();
        }

        public void Dispose()
        {
            m_OutlineMaskRT?.Release();
            m_OutlineMaskRT = null;
        }
        
        // This method is called before executing the render pass.
        // It can be used to configure render targets and their clear state. Also to create temporary render target textures.
        // When empty this render pass will render to the active camera render target.
        // You should never call CommandBuffer.SetRenderTarget. Instead call <c>ConfigureTarget</c> and <c>ConfigureClear</c>.
        // The render pipeline will ensure target setup and clearing happens in a performant manner.
        public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
        {
            ResetTarget();
            var desc = renderingData.cameraData.cameraTargetDescriptor;
            desc.msaaSamples = 1;
            desc.depthBufferBits = 0;
            desc.colorFormat = RenderTextureFormat.ARGB32;
            RenderingUtils.ReAllocateIfNeeded(ref m_OutlineMaskRT, desc, name: "_OutlineMaskRT");
        }

        // Here you can implement the rendering logic.
        // Use <c>ScriptableRenderContext</c> to issue drawing commands or execute command buffers
        // https://docs.unity3d.com/ScriptReference/Rendering.ScriptableRenderContext.html
        // You don't have to call ScriptableRenderContext.submit, the render pipeline will call it at specific points in the pipeline.
        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            var cmd = CommandBufferPool.Get("Outline Command");
            
            // Draw all the objects that need the outline effect.
            cmd.SetRenderTarget(m_OutlineMaskRT);
            cmd.ClearRenderTarget(true, true, Color.clear);
            var drawingSettings = CreateDrawingSettings(s_ShaderTagIds, ref renderingData, SortingCriteria.None);
            drawingSettings.overrideMaterial = m_OutlineMaskMaterial;          // 极简 Mask 材质
            drawingSettings.overrideMaterialPassIndex = 0;
            drawingSettings.enableInstancing = true;      
            var rendererListParams = new RendererListParams(renderingData.cullResults, drawingSettings, m_FilteringSettings);
            var list = context.CreateRendererList(ref rendererListParams);
            cmd.DrawRendererList(list);
            
            // Draw outline
            cmd.SetRenderTarget(renderingData.cameraData.renderer.cameraColorTargetHandle);
            m_PropertyBlock.SetTexture(s_ShaderProp_OutlineMask, m_OutlineMaskRT);
            cmd.DrawProcedural(Matrix4x4.identity, m_OutlineMaterial, 0, MeshTopology.Triangles, 3, 1, m_PropertyBlock);
            
            context.ExecuteCommandBuffer(cmd);
            cmd.Clear();
            CommandBufferPool.Release(cmd);
        }
    }

    [SerializeField] private Material m_OutlineMaterial;
    [SerializeField] private Material m_OutlineMaskMaterial;
    private OutlineRenderPass m_OutlineRenderPass;

    private bool IsMaterialValid => m_OutlineMaterial 
                                    && m_OutlineMaterial.shader 
                                    && m_OutlineMaterial.shader.isSupported
                                    && m_OutlineMaskMaterial
                                    && m_OutlineMaskMaterial.shader 
                                    && m_OutlineMaskMaterial.shader.isSupported;
    
    /// <inheritdoc/>
    public override void Create()
    {
        if (!IsMaterialValid)
        {
            return;
        }

        m_OutlineRenderPass = new OutlineRenderPass(m_OutlineMaterial, m_OutlineMaskMaterial);
    }

    // Here you can inject one or multiple render passes in the renderer.
    // This method is called when setting up the renderer once per-camera.
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (renderingData.cameraData.camera.gameObject.layer != LayerMask.NameToLayer("GameWorld"))
        {
            return;
        }

        if (m_OutlineRenderPass == null)
        {
            return;
        }
        
        renderer.EnqueuePass(m_OutlineRenderPass);
    }

    protected override void Dispose(bool disposing)
    {
        m_OutlineRenderPass?.Dispose();
    }
}


