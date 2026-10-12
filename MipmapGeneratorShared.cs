// MipmapGeneratorShared.cs
// 配合 MipmapSwizzleShared.compute 的 C# 调度器
// 单次 Dispatch 生成最多 5 级 mip（16->8->4->2->1），
// 对需要更多级的纹理自动链式调度（每次接力 5 级）。

using UnityEngine;

public sealed class MipmapGeneratorShared
{
    private readonly ComputeShader _cs;
    private readonly int _kernel;

    private static readonly int IdSrcMip0  = Shader.PropertyToID("_SrcMip0");
    private static readonly int IdDstMip1  = Shader.PropertyToID("_DstMip1");
    private static readonly int IdDstMip2  = Shader.PropertyToID("_DstMip2");
    private static readonly int IdDstMip3  = Shader.PropertyToID("_DstMip3");
    private static readonly int IdDstMip4  = Shader.PropertyToID("_DstMip4");
    private static readonly int IdSrcSize   = Shader.PropertyToID("_SrcSize");
    private static readonly int IdBaseMip   = Shader.PropertyToID("_BaseMip");

    private const int TileSize = 16;        // 必须与 compute 中的 TILE_SIZE 一致
    private const int LevelsPerDispatch = 5; // 单次 dispatch 生成的级数

    public MipmapGeneratorShared(ComputeShader computeShader)
    {
        _cs = computeShader;
        _kernel = _cs.FindKernel("GenerateMipChain");
    }

    /// <summary>
    /// 为 RenderTexture 生成完整 mipmap 链。
    /// 要求：rt.useMipMap == true，rt.enableRandomWrite == true，且已写入 mip 0。
    /// </summary>
    public void GenerateMipmaps(RenderTexture rt)
    {
        if (rt == null || !rt.useMipMap)
        {
            Debug.LogWarning("[MipmapGenerator] RT 为 null 或未开启 mipmap");
            return;
        }

        int mipCount = rt.mipmapCount;
        int srcMip = 0;

        // 链式调度：每次从 srcMip 开始，生成接下来 4 级（srcMip+1 .. srcMip+4）
        while (srcMip < mipCount - 1)
        {
            GenerateBatch(rt, srcMip);
            srcMip += LevelsPerDispatch - 1; // 本批生成了 srcMip+1..srcMip+4
        }
    }

    /// <summary>
    /// 单次 Dispatch：从 baseMip 生成 baseMip+1 .. baseMip+4（最多 4 级输出）。
    /// </summary>
    private void GenerateBatch(RenderTexture rt, int baseMip)
    {
        int mipCount = rt.mipmapCount;

        // 源尺寸（baseMip 层的尺寸）
        int srcW = Mathf.Max(1, rt.width  >> baseMip);
        int srcH = Mathf.Max(1, rt.height >> baseMip);

        // 绑定纹理：源只读，目标可写
        _cs.SetTexture(_kernel, IdSrcMip0, rt, baseMip);

        // 4 个输出 mip，绑定到对应层级（若该层级不存在则仍绑定，shader 内边界检查会跳过写入）
        int outMip1 = baseMip + 1;
        int outMip2 = baseMip + 2;
        int outMip3 = baseMip + 3;
        int outMip4 = baseMip + 4;

        BindOutput(rt, IdDstMip1, outMip1, mipCount);
        BindOutput(rt, IdDstMip2, outMip2, mipCount);
        BindOutput(rt, IdDstMip3, outMip3, mipCount);
        BindOutput(rt, IdDstMip4, outMip4, mipCount);

        _cs.SetInts(IdSrcSize, srcW, srcH);
        _cs.SetInt(IdBaseMip, baseMip);

        // 真实线程组数量
        int groupsX = Mathf.Max(1, (srcW + TileSize - 1) / TileSize);
        int groupsY = Mathf.Max(1, (srcH + TileSize - 1) / TileSize);

        // 两维各自扩大到 2 的幂后 Dispatch，Shader 内部分区：
        //   方阵区域(sq×sq) → Morton swizzle；剩余非方阵 → Row-major；边界检查过滤虚拟瓦片。
        // 虚拟瓦片仅做解码即退出，开销可忽略；换来非 2 幂/极端长宽比也能享受大部分区域的 swizzle。
        int pow2X = NextPow2(groupsX);
        int pow2Y = NextPow2(groupsY);
        _cs.Dispatch(_kernel, pow2X, pow2Y, 1);
    }

    // >= v 的最小 2 的幂
    private static int NextPow2(int v)
    {
        int p = 1;
        while (p < v) p <<= 1;
        return p;
    }

    /// <summary>
    /// 绑定某一 mip 层为 UAV；若层级越界，则绑定回 baseMip（写入会被 shader 边界检查跳过）。
    /// </summary>
    private void BindOutput(RenderTexture rt, int propId, int mip, int mipCount)
    {
        if (mip < mipCount)
        {
            _cs.SetTexture(_kernel, propId, rt, mip);
        }
        else
        {
            // 越界：绑定到最后一层，shader 中坐标检查会阻止错误写入
            _cs.SetTexture(_kernel, propId, rt, mipCount - 1);
        }
    }
}
