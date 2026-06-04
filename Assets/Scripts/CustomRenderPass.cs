using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Random = UnityEngine.Random;


public class CustomRenderPass : ScriptableRenderPass
{
    private Material m_Material;
    private RenderTexture showRt;
    private RenderTexture tempRt;
    private ComputeShader mCs;
    public CustomRenderPass(Material _material, RenderTexture _render)
    {
        m_Material = _material;
        showRt = _render;
        
        var theWidth = showRt.width;
        var theHeight = showRt.height;
        
        tempRt = RenderTexture.GetTemporary(theWidth, theHeight, 0, showRt.graphicsFormat);
        tempRt.enableRandomWrite = true;
        tempRt.autoGenerateMips = false;
        tempRt.filterMode = showRt.filterMode;
        mCs = Resources.Load<ComputeShader>("Shaders/FillRt");
    }
    
    public void Dispose()
    {
        
        Resources.UnloadAsset(mCs);
        tempRt.Release();
    }
    
    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        var curKernelID = mCs.FindKernel("CSMain");
        mCs.SetTexture(curKernelID, "Result", tempRt);
        var theF = UnityEngine.Random.Range(0.1f, 0.5f);
        mCs.SetFloat("randomF", theF);
        mCs.Dispatch(curKernelID, showRt.width/8, showRt.width/8, 1);
        
        int size = showRt.width;;
        int nMips = (int)Mathf.Log(size, 2);
        RenderTexture[] mips = new RenderTexture[nMips];
        for(int i=0; i<mips.Length; i++)
        {
            int mSize = size / (int)Mathf.Pow(2, i);
            mips[i] = RenderTexture.GetTemporary(mSize, mSize, 0, showRt.graphicsFormat);
            mips[i].filterMode = showRt.filterMode;
        }
        
        // 生成 mipmap
        CommandBuffer cmd = new CommandBuffer();
        cmd.name = "hizpass";
        Material mat = m_Material;
        cmd.Blit(tempRt, mips[0]);
        for(int i=1; i<mips.Length; i++)
        {
            cmd.Blit(mips[i-1], mips[i], mat);
        }
        // 拷贝到 hizBuffer 的各个 mip
        for(int i=0; i<mips.Length; i++)
        {
            cmd.CopyTexture(mips[i], 0, 0, showRt, 0, i);
            RenderTexture.ReleaseTemporary(mips[i]);
        }
        
        context.ExecuteCommandBuffer(cmd);
        context.Submit();
       
    }
}

public class CustomRenderFeature : ScriptableRendererFeature
{
    private CustomRenderPass ctPass;
    private Material curMaterial;
    public RenderTexture showRt;
    
    private bool LoadMaterial()
    {
        if (curMaterial != null)
        {
            return true;
        }

        var theFormat = SystemInfo.GetGraphicsFormat(DefaultFormat.LDR);
        
        RenderTextureDescriptor desc = new RenderTextureDescriptor();

        // const bool enableRandomWrite = false; // aka UAV, Load/Store
        // FormatUsage usage = enableRandomWrite ? FormatUsage.LoadStore : FormatUsage.Render;

        desc.width = 16;
        desc.height = 16;
        desc.msaaSamples = 1;
        //desc.volumeDepth = volumeDepth;
        desc.mipCount = 0;
        desc.graphicsFormat = theFormat;
        desc.sRGB = false;
        desc.depthBufferBits = 0;
        desc.dimension = TextureDimension.Tex2D;
        //desc.vrUsage = vrUsage;
        desc.memoryless = RenderTextureMemoryless.None;
        //desc.useMipMap = false;
        desc.autoGenerateMips = false;
        //desc.enableRandomWrite = enableRandomWrite;
        desc.bindMS = false;
        desc.useDynamicScale = false;
        
        showRt = new RenderTexture(16, 16, 0, theFormat)
        {
            filterMode = FilterMode.Bilinear, autoGenerateMips = false, useMipMap = true, enableRandomWrite = false,
            wrapMode = TextureWrapMode.Clamp
        };

        curMaterial = new Material(Shader.Find("ToyRP/hizBlit"));;

        return curMaterial != null;
    }
    
    public override void Create()
    {
        LoadMaterial();
        ctPass = new CustomRenderPass(curMaterial, showRt);
        ctPass.renderPassEvent = RenderPassEvent.AfterRenderingOpaques;
    }
    
    protected override void Dispose(bool disposing)
    {
        ctPass?.Dispose();
        ctPass = null;
        showRt.Release();
        CoreUtils.Destroy(curMaterial);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (!LoadMaterial())
        {
            Debug.LogErrorFormat(
                "{0}.AddRenderPasses(): Missing material. {1} render pass will not be added. Check for missing reference in the renderer resources.",
                GetType().Name, name);
            return;
        }
        renderer.EnqueuePass(ctPass);
    }
}
