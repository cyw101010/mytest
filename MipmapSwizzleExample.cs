// MipmapSwizzleExample.cs
// 使用示例：把一张 Texture2D 转成带 mipmap 的 RenderTexture，
// 并用 MipmapGeneratorShared 以 Swizzle + groupshared 方式生成 mip 链。

using UnityEngine;

[ExecuteInEditMode]
public class MipmapSwizzleExample : MonoBehaviour
{
    [Header("输入")]
    public Texture2D sourceTexture;
    public ComputeShader mipmapCompute;

    [Header("输出")]
    public RenderTexture resultRT;

    [Header("调试")]
    public bool logMipSizes = true;

    private MipmapGeneratorShared _generator;

    [ContextMenu("生成 Mipmap 链")]
    public void Generate()
    {
        if (sourceTexture == null || mipmapCompute == null)
        {
            Debug.LogWarning("请先指定 sourceTexture 和 mipmapCompute");
            return;
        }

        // 1. 创建带 mipmap 的 RenderTexture
        if (resultRT != null) resultRT.Release();
        resultRT = new RenderTexture(sourceTexture.width, sourceTexture.height, 0,
                                     RenderTextureFormat.ARGB32)
        {
            useMipMap = true,
            autoGenerateMips = false,   // 关闭 Unity 自动生成，用我们自己的
            enableRandomWrite = true,   // UAV 写入必须开
            filterMode = FilterMode.Trilinear,
            wrapMode = TextureWrapMode.Clamp,
            name = "SwizzleMipRT"
        };
        resultRT.Create();

        // 2. 把源纹理写入 RT 的 mip 0
        Graphics.Blit(sourceTexture, resultRT, 0, 0);

        // 3. 用 Swizzle + groupshared 生成完整 mip 链
        _generator ??= new MipmapGeneratorShared(mipmapCompute);
        _generator.GenerateMipmaps(resultRT);

        if (logMipSizes)
        {
            int count = resultRT.mipmapCount;
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"[MipmapSwizzle] 生成完成，共 {count} 级 mip：");
            for (int i = 0; i < count; i++)
            {
                int w = Mathf.Max(1, resultRT.width >> i);
                int h = Mathf.Max(1, resultRT.height >> i);
                sb.AppendLine($"  mip {i}: {w} x {h}");
            }
            Debug.Log(sb.ToString());
        }
    }

    void OnDestroy()
    {
        if (resultRT != null)
        {
            resultRT.Release();
            Object.DestroyImmediate(resultRT);
        }
    }
}
