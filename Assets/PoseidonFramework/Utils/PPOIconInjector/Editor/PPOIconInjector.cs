#if UNITY_IOS
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

/// <summary>
/// iOS 打包后自动将备用图标注入到 Xcode 工程的 Assets.xcassets 中，用于产品页优化测试。
/// 
/// 功能说明：
/// 1. 从 Unity 项目的 Assets/PPOIcons 目录读取备用图标（1024x1024 PNG）
/// 2. 为每个备用图标在 Xcode 工程的 Assets.xcassets 中创建 AppIconSet
/// 3. 自动生成正确的 Contents.json 文件
/// 4. 将图标文件复制到正确的位置
/// 
/// 使用方法：
/// - 在 Unity 项目的 Assets/PPOIcons 目录中放置备用图标文件（1024x1024 PNG）
/// - 图标文件名将作为 AppIconSet 的名称（例如：AppIconAlt1.png -> AppIconAlt1.appiconset）
/// - 此工具会在 iOS 打包时自动执行
/// 
/// 目录结构示例：
/// Assets/
///   PPOIcons/
///     AppIconAlt1.png (1024x1024)
///     AppIconAlt2.png (1024x1024)
///     AppIconAlt3.png (1024x1024)
/// </summary>
public static class PPOIconInjector
{
    // PPO icon 源目录（Unity 工程内）
    private const string PPO_ICON_SOURCE_DIR = "Assets/PPOIcons";

    // 使用较大的顺序值，确保在 IOSProductPageIconTestPostprocessor 之前执行
    [PostProcessBuild(999)]
    public static void OnPostProcessBuild(BuildTarget target, string pathToBuiltProject)
    {
        if (target != BuildTarget.iOS)
            return;

        // 检查源目录是否存在
        string sourceDir = Path.Combine(Application.dataPath.Replace("/Assets", ""), PPO_ICON_SOURCE_DIR);
        if (!Directory.Exists(sourceDir))
        {
            Debug.Log($"[PPOIconInjector] 源目录不存在，跳过图标注入: {sourceDir}");
            return;
        }

        // 查找 Xcode 工程中的 Assets.xcassets 目录
        string xcassetsPath = FindXcassets(pathToBuiltProject);
        if (string.IsNullOrEmpty(xcassetsPath))
        {
            Debug.LogError("[PPOIconInjector] 未找到 Assets.xcassets 目录");
            return;
        }

        // 获取所有备用图标文件
        var iconFiles = Directory.GetFiles(sourceDir)
            .Where(f => f.EndsWith(".png", System.StringComparison.OrdinalIgnoreCase) || 
                       f.EndsWith(".jpg", System.StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (iconFiles.Count == 0)
        {
            Debug.Log($"[PPOIconInjector] 源目录中没有找到图标文件: {sourceDir}");
            return;
        }

        Debug.Log($"[PPOIconInjector] 找到 {iconFiles.Count} 个备用图标，开始注入...");

        int successCount = 0;
        foreach (var iconFile in iconFiles)
        {
            try
            {
                string iconName = Path.GetFileNameWithoutExtension(iconFile);
                if (CreateAppIconSet(xcassetsPath, iconName, iconFile))
                {
                    successCount++;
                    Debug.Log($"[PPOIconInjector] 成功创建 AppIconSet: {iconName}");
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[PPOIconInjector] 处理图标失败 {iconFile}: {ex.Message}");
            }
        }

        Debug.Log($"[PPOIconInjector] 图标注入完成: {successCount}/{iconFiles.Count} 成功");
    }

    /// <summary>
    /// 查找 Assets.xcassets 目录
    /// </summary>
    private static string FindXcassets(string pathToBuiltProject)
    {
        // 查找 Unity-iPhone 目录下的 xcassets
        string unityIPhonePath = Path.Combine(pathToBuiltProject, "Unity-iPhone");
        if (Directory.Exists(unityIPhonePath))
        {
            var xcassetsDirs = Directory.GetDirectories(unityIPhonePath, "*.xcassets", SearchOption.AllDirectories);
            if (xcassetsDirs.Length > 0)
            {
                // 优先使用 Images.xcassets（Unity 默认）
                var imagesXcassets = xcassetsDirs.FirstOrDefault(d => Path.GetFileName(d) == "Images.xcassets");
                if (!string.IsNullOrEmpty(imagesXcassets))
                    return imagesXcassets;

                // 否则使用第一个找到的 xcassets
                return xcassetsDirs[0];
            }
        }

        // 如果没找到，尝试在整个工程目录中搜索
        var allXcassets = Directory.GetDirectories(pathToBuiltProject, "*.xcassets", SearchOption.AllDirectories);
        return allXcassets.FirstOrDefault();
    }

    /// <summary>
    /// 创建 AppIconSet 并注入图标
    /// </summary>
    private static bool CreateAppIconSet(string xcassetsPath, string iconSetName, string sourceIconPath)
    {
        // 验证图标尺寸（应该是 1024x1024）
        if (!ValidateIconSize(sourceIconPath))
        {
            Debug.LogWarning($"[PPOIconInjector] 图标尺寸不正确（应为 1024x1024）: {sourceIconPath}");
            // 继续处理，但可能会在 App Store Connect 中失败
        }

        // 创建 AppIconSet 目录
        string iconSetPath = Path.Combine(xcassetsPath, $"{iconSetName}.appiconset");
        Directory.CreateDirectory(iconSetPath);

        // 生成所有必需的图标尺寸
        var iconFiles = GenerateIconSizes(sourceIconPath, iconSetPath);
        if (iconFiles == null || iconFiles.Count == 0)
        {
            Debug.LogError($"[PPOIconInjector] 生成图标尺寸失败: {sourceIconPath}");
            return false;
        }

        // 创建 Contents.json 文件
        string contentsJson = GenerateContentsJson(iconFiles);
        string contentsJsonPath = Path.Combine(iconSetPath, "Contents.json");
        File.WriteAllText(contentsJsonPath, contentsJson, Encoding.UTF8);

        return true;
    }

    /// <summary>
    /// 验证图标尺寸是否为 1024x1024
    /// 在 PostProcessBuild 阶段，我们无法使用 AssetDatabase，所以通过读取 PNG 文件头来验证
    /// </summary>
    private static bool ValidateIconSize(string iconPath)
    {
        try
        {
            // 读取 PNG 文件的 IHDR chunk 来获取尺寸
            // PNG 文件格式：89 50 4E 47 0D 0A 1A 0A (PNG signature)
            // 然后是 IHDR chunk，包含宽度和高度（各4字节，大端序）
            using (FileStream fs = new FileStream(iconPath, FileMode.Open, FileAccess.Read))
            {
                byte[] buffer = new byte[24];
                int bytesRead = fs.Read(buffer, 0, 24);
                
                if (bytesRead < 24)
                    return false;
                
                // 检查 PNG 签名
                if (buffer[0] != 0x89 || buffer[1] != 0x50 || buffer[2] != 0x4E || buffer[3] != 0x47)
                    return false;
                
                // IHDR chunk 从第16字节开始（跳过8字节PNG签名和8字节IHDR chunk header）
                // 宽度：第16-19字节，高度：第20-23字节（大端序）
                int width = (buffer[16] << 24) | (buffer[17] << 16) | (buffer[18] << 8) | buffer[19];
                int height = (buffer[20] << 24) | (buffer[21] << 16) | (buffer[22] << 8) | buffer[23];
                
                return width == 1024 && height == 1024;
            }
        }
        catch
        {
            // 如果读取失败，返回 false
            return false;
        }
    }

    /// <summary>
    /// 从源图标生成所有必需的尺寸
    /// </summary>
    private static System.Collections.Generic.Dictionary<string, string> GenerateIconSizes(string sourceIconPath, string iconSetPath)
    {
        var iconFiles = new System.Collections.Generic.Dictionary<string, string>();

        try
        {
            // 读取源图像
            byte[] sourceImageData = File.ReadAllBytes(sourceIconPath);
            
            // 必需的图标尺寸（根据错误信息）
            // iPhone/iPod Touch: 120x120 (60pt @2x)
            // iPad: 152x152 (76pt @2x)
            // iPad Pro: 167x167 (83.5pt @2x)
            // App Store: 1024x1024 (ios-marketing)
            
            var requiredSizes = new[]
            {
                new { size = "60x60", scale = "2x", filename = "Icon-60@2x.png", width = 120, height = 120, idiom = "iphone" },
                new { size = "76x76", scale = "2x", filename = "Icon-76@2x.png", width = 152, height = 152, idiom = "ipad" },
                new { size = "83.5x83.5", scale = "2x", filename = "Icon-83.5@2x.png", width = 167, height = 167, idiom = "ipad" },
                new { size = "1024x1024", scale = "1x", filename = "Icon-1024.png", width = 1024, height = 1024, idiom = "ios-marketing" }
            };

            // 优先使用 Unity 的 Texture2D API（在 Editor 环境中更可靠）
            bool success = false;
            try
            {
                var texture = new Texture2D(2, 2);
                if (texture.LoadImage(sourceImageData))
                {
                    foreach (var iconSize in requiredSizes)
                    {
                        // 使用 Texture2D 缩放
                        var resizedTexture = ScaleTexture(texture, iconSize.width, iconSize.height);
                        if (resizedTexture != null)
                        {
                            byte[] pngData = resizedTexture.EncodeToPNG();
                            string destPath = Path.Combine(iconSetPath, iconSize.filename);
                            File.WriteAllBytes(destPath, pngData);
                            iconFiles[iconSize.filename] = iconSize.idiom;
                            
                            UnityEngine.Object.DestroyImmediate(resizedTexture);
                            success = true;
                        }
                    }
                    UnityEngine.Object.DestroyImmediate(texture);
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[PPOIconInjector] 使用 Unity API 缩放图像失败，尝试备用方案: {ex.Message}");
            }

            // 如果 Unity API 失败，尝试使用 System.Drawing（如果可用）
            if (!success)
            {
                try
                {
                    // 检查是否可以使用 System.Drawing
                    var drawingAssembly = System.Reflection.Assembly.Load("System.Drawing");
                    if (drawingAssembly != null)
                    {
                        using (var ms = new System.IO.MemoryStream(sourceImageData))
                        {
                            var sourceImage = System.Drawing.Image.FromStream(ms);
                            
                            foreach (var iconSize in requiredSizes)
                            {
                                using (var resizedImage = new System.Drawing.Bitmap(iconSize.width, iconSize.height))
                                {
                                    using (var graphics = System.Drawing.Graphics.FromImage(resizedImage))
                                    {
                                        graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                                        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                                        graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                                        graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                                        
                                        graphics.DrawImage(sourceImage, 0, 0, iconSize.width, iconSize.height);
                                    }
                                    
                                    string destPath = Path.Combine(iconSetPath, iconSize.filename);
                                    resizedImage.Save(destPath, System.Drawing.Imaging.ImageFormat.Png);
                                    iconFiles[iconSize.filename] = iconSize.idiom;
                                }
                            }
                        }
                        success = true;
                    }
                }
                catch (System.Exception ex)
                {
                    Debug.LogError($"[PPOIconInjector] 使用 System.Drawing 也失败: {ex.Message}");
                }
            }

            if (!success || iconFiles.Count == 0)
            {
                Debug.LogError($"[PPOIconInjector] 无法生成图标尺寸，至少需要生成 1024x1024 图标");
                // 至少复制源图标作为 1024x1024
                string dest1024Path = Path.Combine(iconSetPath, "Icon-1024.png");
                File.Copy(sourceIconPath, dest1024Path, true);
                iconFiles["Icon-1024.png"] = "ios-marketing";
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[PPOIconInjector] 生成图标尺寸失败: {ex.Message}");
            return null;
        }

        return iconFiles;
    }

    /// <summary>
    /// 缩放纹理到指定尺寸
    /// </summary>
    private static Texture2D ScaleTexture(Texture2D source, int targetWidth, int targetHeight)
    {
        try
        {
            var result = new Texture2D(targetWidth, targetHeight, source.format, false);
            var pixels = new Color[targetWidth * targetHeight];
            
            for (int y = 0; y < targetHeight; y++)
            {
                for (int x = 0; x < targetWidth; x++)
                {
                    float xRatio = (float)x / targetWidth;
                    float yRatio = (float)y / targetHeight;
                    pixels[y * targetWidth + x] = source.GetPixelBilinear(xRatio, yRatio);
                }
            }
            
            result.SetPixels(pixels);
            result.Apply();
            return result;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// 生成 Contents.json 文件内容
    /// 包含所有必需的图标尺寸以支持备用图标
    /// </summary>
    private static string GenerateContentsJson(System.Collections.Generic.Dictionary<string, string> iconFiles)
    {
        StringBuilder json = new StringBuilder();
        json.AppendLine("{");
        json.AppendLine("  \"images\" : [");
        
        bool first = true;
        foreach (var iconFile in iconFiles)
        {
            if (!first)
                json.AppendLine("    ,");
            
            string filename = iconFile.Key;
            string idiom = iconFile.Value;
            
            // 根据文件名确定尺寸和缩放
            string size = "1024x1024";
            string scale = "1x";
            
            if (filename.Contains("60@2x"))
            {
                size = "60x60";
                scale = "2x";
            }
            else if (filename.Contains("76@2x"))
            {
                size = "76x76";
                scale = "2x";
            }
            else if (filename.Contains("83.5@2x"))
            {
                size = "83.5x83.5";
                scale = "2x";
            }
            
            json.AppendLine("    {");
            json.AppendLine($"      \"size\" : \"{size}\",");
            json.AppendLine($"      \"idiom\" : \"{idiom}\",");
            json.AppendLine($"      \"filename\" : \"{filename}\",");
            json.AppendLine($"      \"scale\" : \"{scale}\"");
            json.Append("    }");
            
            first = false;
        }
        
        json.AppendLine();
        json.AppendLine("  ],");
        json.AppendLine("  \"info\" : {");
        json.AppendLine("    \"author\" : \"xcode\",");
        json.AppendLine("    \"version\" : 1");
        json.AppendLine("  }");
        json.AppendLine("}");

        return json.ToString();
    }
}
#endif
