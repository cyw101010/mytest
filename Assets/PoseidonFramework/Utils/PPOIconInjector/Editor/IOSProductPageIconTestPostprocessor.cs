#if UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using UnityEngine;

/// <summary>
/// iOS 打包后自动配置 Xcode 工程以支持后台产品页的 icon 测试功能。
/// 
/// 功能说明：
/// 1. 启用 "Include All App Icon Assets" 选项，允许 App Store Connect 访问所有图标资源
/// 2. 确保 Primary App Icon Set Name 已正确配置
/// 3. 支持在 App Store Connect 中进行产品页优化（Product Page Optimization）测试
/// 
/// 使用方法：
/// - 此工具会在 iOS 打包时自动执行，无需手动配置
/// - 与 PPOIconInjector 工具配合使用：PPOIconInjector 负责注入备用图标，本工具负责配置 Xcode 工程
/// - 在 App Store Connect 中创建产品页优化测试时，可以选择不同的图标进行 A/B 测试
/// 
/// 工作流程：
/// 1. PPOIconInjector (PostProcessBuild 999) - 将备用图标注入到 Assets.xcassets
/// 2. IOSProductPageIconTestPostprocessor (PostProcessBuild 1000) - 配置 Xcode Build Settings
/// 
/// 注意事项：
/// - 确保在 Assets/PPOIcons 目录中放置备用图标（1024x1024 PNG）
/// - 图标文件名将作为 AppIconSet 的名称
/// </summary>
public static class IOSProductPageIconTestPostprocessor
{
    // 使用较大的顺序值，确保在其他 PostProcessBuild 之后执行
    [PostProcessBuild(1000)]
    public static void OnPostProcessBuild(BuildTarget target, string pathToBuiltProject)
    {
        if (target != BuildTarget.iOS)
            return;

        var projectPath = PBXProject.GetPBXProjectPath(pathToBuiltProject);
        if (!File.Exists(projectPath))
        {
            Debug.LogWarning($"[iOS Product Page Icon Test] Xcode project not found: {projectPath}");
            return;
        }

        var proj = new PBXProject();
        proj.ReadFromFile(projectPath);

        // 获取主 Target
        var mainTargetGuid = proj.GetUnityMainTargetGuid();
        if (string.IsNullOrEmpty(mainTargetGuid))
        {
            Debug.LogError("[iOS Product Page Icon Test] Failed to get main target GUID");
            return;
        }

        // 配置主 Target 的 Build Settings 以支持产品页 icon 测试
        ConfigureBuildSettings(proj, mainTargetGuid);

#if UNITY_2019_3_OR_NEWER
        // Unity 2019.3+ 有独立的 UnityFramework Target，通常不需要配置图标相关设置
        // 但为了完整性，我们也可以检查一下
        var frameworkTargetGuid = proj.GetUnityFrameworkTargetGuid();
        if (!string.IsNullOrEmpty(frameworkTargetGuid) && frameworkTargetGuid != mainTargetGuid)
        {
            // Framework Target 通常不需要图标配置，但可以记录日志
            Debug.Log($"[iOS Product Page Icon Test] Found UnityFramework target (GUID: {frameworkTargetGuid}), skipping icon configuration");
        }
#endif

        // 保存更改
        proj.WriteToFile(projectPath);

        Debug.Log("[iOS Product Page Icon Test] Xcode project configured for product page icon testing");
    }

    /// <summary>
    /// 配置 Build Settings 以支持产品页 icon 测试
    /// </summary>
    private static void ConfigureBuildSettings(PBXProject proj, string targetGuid)
    {
        // 1. 启用 Include All App Icon Assets
        // 这个设置允许 App Store Connect 访问所有图标资源进行产品页优化测试
        // 对应 Xcode Build Settings 中的 "ASSETCATALOG_COMPILER_INCLUDE_ALL_APPICON_ASSETS"
        proj.SetBuildProperty(targetGuid, "ASSETCATALOG_COMPILER_INCLUDE_ALL_APPICON_ASSETS", "YES");
        Debug.Log("[iOS Product Page Icon Test] Set ASSETCATALOG_COMPILER_INCLUDE_ALL_APPICON_ASSETS = YES");

        // 2. 确保 Primary App Icon Set Name 已设置（如果未设置，使用默认值 "AppIcon"）
        // 对应 Xcode Build Settings 中的 "ASSETCATALOG_COMPILER_PRIMARY_APP_ICON_SET_NAME"
        var primaryIconSet = proj.GetBuildPropertyForAnyConfig(targetGuid, "ASSETCATALOG_COMPILER_PRIMARY_APP_ICON_SET_NAME");
        if (string.IsNullOrEmpty(primaryIconSet))
        {
            proj.SetBuildProperty(targetGuid, "ASSETCATALOG_COMPILER_PRIMARY_APP_ICON_SET_NAME", "AppIcon");
            Debug.Log("[iOS Product Page Icon Test] Set ASSETCATALOG_COMPILER_PRIMARY_APP_ICON_SET_NAME = AppIcon");
        }
        else
        {
            Debug.Log($"[iOS Product Page Icon Test] Primary App Icon Set Name already set to: {primaryIconSet}");
        }

        // 3. 可选：设置 Alternate App Icon Sets（如果需要指定特定的备用图标集）
        // 对应 Xcode Build Settings 中的 "ASSETCATALOG_COMPILER_ALTERNATE_APPICON_NAMES"
        // 注意：如果 Assets.xcassets 中有多个 AppIcon 集，它们会自动被包含
        // 这里可以根据需要配置特定的备用图标集名称
        // 示例：proj.SetBuildProperty(targetGuid, "ASSETCATALOG_COMPILER_ALTERNATE_APPICON_NAMES", "AppIconAlt1 AppIconAlt2");
    }
}
#endif
