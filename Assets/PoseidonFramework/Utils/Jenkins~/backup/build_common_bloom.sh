#!/bin/bash

# 默认构建选项
export GIT_UPDATE=${GIT_UPDATE:-true}        # 是否更新git
export BUILD_STATIC_RES=${BUILD_STATIC_RES:-true}  # 是否打Bundle
export BUILD_HYBRID=${BUILD_HYBRID:-true}      # 是否执行Hybrid
export BUILD_EVENT_RES=${BUILD_EVENT_RES:-true}   # 是否打活动资源
export DELETE_OLD_RES=${DELETE_OLD_RES:-false}   # 是否删除老bundle
export SYNC_RES=${SYNC_RES:-true}          # 是否同步资源
export EXPORT_PROJECT=${EXPORT_PROJECT:-true}    # 是否导出Xcode工程或安卓包
export ACHIVE=${ACHIVE:-true}            # 是否Achieve
export EXPORT_IOS_IPA=${EXPORT_IOS_IPA:-true}    # 是否导出Ipa
export BACKUP_PROJECT=${BACKUP_PROJECT:-true}    # 是否备份工程
export DELETE_IOS_PROJECT=${DELETE_IOS_PROJECT:-true}    # 是否备份工程

# 根据 WORKSPACE 路径判断平台
if [[ "${WORKSPACE}" == *"_iOS_"* ]]; then
    export PLATFORM="iOS"
    export PLATFORM_TAG="iphone"
else
    export PLATFORM="Android"
    export PLATFORM_TAG="android"
fi

# 根据 WORKSPACE 路径判断是否为 Debug 模式
if [[ "${WORKSPACE}" == *"_Debug"* ]]; then
    export DEBUG=true
    export RES_SERVER_PATH="${RES_SERVER_PATH_BASE}"
else
    export DEBUG=false
    export RES_SERVER_PATH="${RES_SERVER_PATH_BASE}_release"
fi

# 根据 WORKSPACE 路径判断是否为测试模式
if [[ "${WORKSPACE}" == *"_Test"* ]]; then
    export TEST_DEMO=true
else
    export TEST_DEMO=false
fi

# 设置函数
function settings() {
    echo "环境变量 Debug: $DEBUG"
    echo "环境变量 PLATFORM: $PLATFORM"
    echo "环境变量 PLATFORM_TAG: $PLATFORM_TAG"
    echo "环境变量 IPA_NAME: $IPA_NAME"
    echo "环境变量 RES_SERVER_PATH: $RES_SERVER_PATH"
}

# Git操作
function git_operation() {
   if [ "$GIT_UPDATE" = true ]; then
       rm -rf "$WORKSPACE/$UNITY_PROJECT_PATH/Assets/Plugins/Android/res"
       rm -rf "$WORKSPACE/$UNITY_PROJECT_PATH/Assets/Plugins/Android/res.meta"
       rm -rf "$WORKSPACE/$UNITY_PROJECT_PATH/Library/ScriptAssemblies/"
       rm -rf "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/"
       rm -rf "$WORKSPACE/$UNITY_PROJECT_PATH/Android/build/"
       
       export GIT_COMMIT_SHORT=$(git rev-parse --short HEAD)
       export GIT_COMMIT_MSG=$(git log -1 --pretty=%B)
   fi
}

# 版本设置
function version() {
    if [ "$TEST_DEMO" = true ]; then
        "$WORKSPACE/BuildTools/app_version_test.sh" "$PLATFORM"
    else
        "$WORKSPACE/BuildTools/app_version.sh" "$PLATFORM"
    fi
}

function extra_package() {
    if [[ "${WORKSPACE}" != *"_iOS_"* ]]; then
        return 0
    fi
    
    # 检查EXTRA_PACKAGES是否被定义
    if [ -z "${EXTRA_PACKAGES:-}" ]; then
        echo "没有配置额外的包，跳过安装"
        return 0
    fi

    # 检查EXTRA_PACKAGES是否为空数组
    if [ ${#EXTRA_PACKAGES[@]} -eq 0 ]; then
        echo "EXTRA_PACKAGES数组为空，跳过安装"
        return 0
    fi

    # 保存当前目录
    local current_dir=$(pwd)
    
    # 切换到项目目录
    cd "$WORKSPACE/$UNITY_PROJECT_PATH" || {
        echo "无法切换到项目目录: $WORKSPACE/$UNITY_PROJECT_PATH"
        return 1
    }

    # 遍历并安装包
    for package in "${EXTRA_PACKAGES[@]}"; do
        if [ -n "$package" ]; then
            echo "正在安装包: $package"
            openupm add "$package"
        fi
    done

    # 返回原目录
    cd "$current_dir"
}

# 图标设置
function icon() {
    if [ "$PLATFORM" = "iOS" ]; then
        "$WORKSPACE/BuildTools/copy_ios_icon.sh"
    fi
}

# Release设置
function release() {
    if [ "$DEBUG" = false ]; then
        sed -i '' 's/DebugBuildAppBundle: 1/DebugBuildAppBundle: 0/g' "$WORKSPACE/$UNITY_PROJECT_PATH/Assets/Resources/Settings/ConfigurationController.asset"
        sed -i '' 's/version: 1/version: 0/g' "$WORKSPACE/$UNITY_PROJECT_PATH/Assets/Resources/Settings/ConfigurationController.asset"
        sed -i '' 's/upm-obfuscation.dragonplus.vip/upm-prod-obfuscation.dragonplus.vip/g' "$WORKSPACE/$UNITY_PROJECT_PATH/Packages/manifest.json"
        sed -i '' 's/upm-obfuscation.dragonplus.vip/upm-prod-obfuscation.dragonplus.vip/g' "$WORKSPACE/$UNITY_PROJECT_PATH/Packages/packages-lock.json"
    fi
}

# AAB设置
function aab() {
    if [ "$DEBUG" = false ] && [ "$PLATFORM" = "Android" ]; then
        sed -i '' 's/ReleaseBuildAppBundle: 0/ReleaseBuildAppBundle: 1/g' "$WORKSPACE/$UNITY_PROJECT_PATH/Assets/Resources/Settings/ConfigurationController.asset"
        sed -i '' 's/APKExpansionFiles: 1/APKExpansionFiles: 0/g' "$WORKSPACE/$UNITY_PROJECT_PATH/ProjectSettings/ProjectSettings.asset"
    fi
}

# 清理
function clear() {
    if [ "$DELETE_OLD_RES" = true ]; then
        rm -rf "$WORKSPACE/$UNITY_PROJECT_PATH/AssetBundlePatch/"
        rm -rf "$WORKSPACE/$UNITY_PROJECT_PATH/AssetBundleOut/"
        rm -rf "$WORKSPACE/$UNITY_PROJECT_PATH/ActivityAssetBundleOut/"
        rm -rf "$WORKSPACE/$UNITY_PROJECT_PATH/CheckVersion/"
        rm -rf "$WORKSPACE/$UNITY_PROJECT_PATH/Library/"
    fi
}

# Hybrid构建
function hybrid() {
    if [ "$BUILD_HYBRID" = true ]; then
        local buildMethod
        if [ "$DEBUG" = true ]; then
            buildMethod="PoseidonFramework.Utils.Editor.BuildHybrid.GenerateAllDebug"
        else
            buildMethod="PoseidonFramework.Utils.Editor.BuildHybrid.GenerateAllRelease"
        fi


        security unlock-keychain -p "Tianlong2" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
        "$UNITY_PATH" -quit -batchmode -buildTarget "$PLATFORM" -username 'developer-1-2@dragonplus.com' -password 'y4g2dPb29*=H5eL' -projectPath "$WORKSPACE/$UNITY_PROJECT_PATH" -logFile '-' -executeMethod "$buildMethod"
        "$WORKSPACE/BuildTools/copy_dll_to_bundle.sh" "$PLATFORM"
        "$UNITY_PATH" -quit -batchmode -buildTarget "$PLATFORM" -username 'developer-1-2@dragonplus.com' -password 'y4g2dPb29*=H5eL' -projectPath "$WORKSPACE/$UNITY_PROJECT_PATH" -logFile '-' -executeMethod "Install.CopyDllToBytes.CopyDll"
    fi
}

# 预构建
function pre() {
    if [ "$BUILD_STATIC_RES" = true ]; then
        security unlock-keychain -p "Tianlong2" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
        "$UNITY_PATH" -quit -batchmode -buildTarget "$PLATFORM" -username 'developer-1-2@dragonplus.com' -password 'y4g2dPb29*=H5eL' -projectPath "$WORKSPACE/$UNITY_PROJECT_PATH" -logFile '-' -executeMethod "DragonU3DSDK.Asset.BuildAssetBundles.BuildPre"
    fi
}

# Bundle构建
function bundle() {
    if [ "$BUILD_STATIC_RES" = true ]; then
        security unlock-keychain -p "Tianlong2" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
        find "$WORKSPACE/$UNITY_PROJECT_PATH/Assets/StreamingAssets/" -mindepth 1 -not -name 'notification.png' -delete
        "$UNITY_PATH" -quit -batchmode -buildTarget "$PLATFORM" -username 'developer-1-2@dragonplus.com' -password 'y4g2dPb29*=H5eL' -projectPath "$WORKSPACE/$UNITY_PROJECT_PATH" -logFile '-' -executeMethod "DragonU3DSDK.Asset.BuildAssetBundles.BuildAllAssetBundle"
        
        if [ "$PLATFORM" = "iOS" ]; then
            "$WORKSPACE/BuildTools/copy_ios_fakeconfig.sh"
        fi
    fi
}

# 同步资源
function sync() {
    if [ "$BUILD_EVENT_RES" = true ] || [ "$SYNC_RES" = true ]; then
        "$WORKSPACE/BuildTools/sync_to_debug_res_server.sh" "$WORKSPACE/$UNITY_PROJECT_PATH/AssetBundleOut/" "$RES_SERVER_PATH"
    fi
}

# 活动资源构建
function activity() {
    if [ "$BUILD_EVENT_RES" = true ]; then
        local MoveDestPath="$WORKSPACE/$UNITY_PROJECT_PATH/ActivityAssetBundleOut/activity${PLATFORM_TAG}/ActivityAssetBundles"
        local GeneralPath="$WORKSPACE/$UNITY_PROJECT_PATH/AssetBundleOut/${PLATFORM_TAG}/Activity"
        
        rm -rf "$GeneralPath"
        rm -rf "$MoveDestPath"
        mkdir -p "$MoveDestPath"
        
        security unlock-keychain -p "Tianlong2" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
        "$UNITY_PATH" -quit -batchmode -buildTarget "$PLATFORM" -username 'developer-1-2@dragonplus.com' -password 'y4g2dPb29*=H5eL' -projectPath "$WORKSPACE/$UNITY_PROJECT_PATH" -logFile '-' -executeMethod "DragonU3DSDK.Asset.BuildAssetBundles.BuildMultipleActivityAssetBundleWithCommandLine" -targetPlatform "$PLATFORM_TAG"
        
        mv "$GeneralPath"/*.* "$MoveDestPath"
        rm -rf "$GeneralPath"
        
        "$WORKSPACE/BuildTools/sync_to_debug_res_server.sh" "$MoveDestPath/" "$RES_SERVER_PATH/${PLATFORM_TAG}/resourcefiles"
    fi
}

# 后处理
function post() {
    if [ "$BUILD_EVENT_RES" = true ] || [ "$BUILD_STATIC_RES" = true ]; then
        security unlock-keychain -p "Tianlong2" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
        "$UNITY_PATH" -quit -batchmode -buildTarget "$PLATFORM" -username 'developer-1-2@dragonplus.com' -password 'y4g2dPb29*=H5eL' -projectPath "$WORKSPACE/$UNITY_PROJECT_PATH" -logFile '-' -executeMethod "DragonU3DSDK.Asset.BuildAssetBundles.BuildPost"
    fi
}

# 导出项目
function export_project() {
    if [ "$EXPORT_PROJECT" = true ]; then
        rm -rf "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/"
        rm -rf "$WORKSPACE/$UNITY_PROJECT_PATH/Android/build/"

        local buildMethod
        if [ "$PLATFORM" = "iOS" ]; then
            if [ "$DEBUG" = true ]; then
                buildMethod="DragonU3DSDK.Automation.iOSBuild_Debug"
            else
                buildMethod="DragonU3DSDK.Automation.iOSBuild"
            fi
        else
            if [ "$DEBUG" = true ]; then
                buildMethod="DragonU3DSDK.Automation.AndroidBuild_Debug"
            else
                buildMethod="DragonU3DSDK.Automation.AndroidBuild"
            fi
        fi

        security unlock-keychain -p "Tianlong2" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
        "$UNITY_PATH" -batchmode -buildTarget "$PLATFORM" -username 'developer-1-2@dragonplus.com' -password 'y4g2dPb29*=H5eL' -projectPath "$WORKSPACE/$UNITY_PROJECT_PATH" -logFile '-' -executeMethod "$buildMethod"

        if [ "$PLATFORM" = "iOS" ]; then
            "$WORKSPACE/BuildTools/ios_fix.sh"
        fi
    fi
}

function change_ios_settings() {
    if [ -f $WORKSPACE/$UNITY_PROJECT_PATH/iOS/build/Il2CppOutputProject/IL2CPP/libil2cpp/os/c-api/il2cpp-config-platforms.h ]; then
        sed -i.back "s/#define IL2CPP_LARGE_EXECUTABLE_ARM_WORKAROUND 0/#define IL2CPP_LARGE_EXECUTABLE_ARM_WORKAROUND 1/g" $WORKSPACE/$UNITY_PROJECT_PATH/iOS/build/Il2CppOutputProject/IL2CPP/libil2cpp/os/c-api/il2cpp-config-platforms.h
        rm -rf  $WORKSPACE/$UNITY_PROJECT_PATH/iOS/build/Il2CppOutputProject/IL2CPP/libil2cpp/os/c-api/il2cpp-config-platforms.h.back
    fi
}

# Archive
function achieve() {
    if [ "$PLATFORM" = "iOS" ] && [ "$ACHIVE" = true ]; then
        # if [ -f "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/build/Unity-iPhone.xcodeproj/project.pbxproj" ]; then
        #     sed -i ".back" 's/GCC_OPTIMIZATION_LEVEL = s/GCC_OPTIMIZATION_LEVEL = 0/g' "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/build/Unity-iPhone.xcodeproj/project.pbxproj"
        # fi
        security unlock-keychain -p "Tianlong2" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
        xcodebuild archive -destination "generic/platform=iOS" -workspace "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/build/Unity-iPhone.xcworkspace" -scheme Unity-iPhone -archivePath "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/build/Unity-iPhone.xcarchive" -allowProvisioningUpdates
    fi
}

# 导出IPA
function export_ipa() {
    if [ "$PLATFORM" = "iOS" ] && [ "$EXPORT_IOS_IPA" = true ]; then
        security unlock-keychain -p "Tianlong2" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
        xcodebuild -allowProvisioningUpdates -exportArchive -exportOptionsPlist "$WORKSPACE/export_ad_hoc.plist" -archivePath "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/build/Unity-iPhone.xcarchive" -exportPath "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/"

        if [ "$DEBUG" = true ]; then
            mv "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/"*.ipa "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/${IPA_NAME}_Debug.ipa" 2>/dev/null || true
        else
            mv "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/"*.ipa "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/${IPA_NAME}_Release.ipa" 2>/dev/null || true
        fi
        
        if [ -f "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/${IPA_NAME}_Debug.ipa" ] || [ -f "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/${IPA_NAME}_Release.ipa" ]; then
            echo "ipa包存在"
            if [ "$DEBUG" = true ]; then
              if [ "$DELETE_IOS_PROJECT" = true ]; then
                rm -rf "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/build"
              fi
            fi
        else
            echo "ipa包不存在"
            exit 1
        fi
    fi
}

# 同步APK
function sync_apk() {
#    if [ "$TEST_DEMO" = false ]; then
      if [ "$PLATFORM" = "iOS" ]; then
          if [ "$DEBUG" = true ]; then
              mv "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/"*.ipa "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/${IPA_NAME}_Debug.ipa"
              rsync -az "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/"*.ipa "ubuntu@res.dragonplus.vip:/data/www/html/beta-publish/${APK_DOWNLOAD_PATH}/"
          else
              mv "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/"*.ipa "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/${IPA_NAME}_Release.ipa"
              rsync -az "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/"*.ipa "ubuntu@res.dragonplus.vip:/data/www/html/beta-publish/${APK_DOWNLOAD_PATH}/"
          fi
      else
          if [ "$DEBUG" = true ]; then
              if [ "$TEST_DEMO" = false ]; then
                  rm -f "$WORKSPACE/$UNITY_PROJECT_PATH/Android/build/${IPA_NAME}_Debug.apk"
                  mv "$WORKSPACE/$UNITY_PROJECT_PATH/Android/build/"*.apk "$WORKSPACE/$UNITY_PROJECT_PATH/Android/build/${IPA_NAME}_Debug.apk"
              else
                  rm -f "$WORKSPACE/$UNITY_PROJECT_PATH/Android/build/${IPA_NAME}_Debug_Test.apk"
                  mv "$WORKSPACE/$UNITY_PROJECT_PATH/Android/build/"*.apk "$WORKSPACE/$UNITY_PROJECT_PATH/Android/build/${IPA_NAME}_Debug_Test.apk"
              fi
              rsync -az "$WORKSPACE/$UNITY_PROJECT_PATH/Android/build/"*.apk "ubuntu@res.dragonplus.vip:/data/www/html/beta-publish/${APK_DOWNLOAD_PATH}/"
          else
              mv "$WORKSPACE/$UNITY_PROJECT_PATH/Android/build/"*.aab "$WORKSPACE/$UNITY_PROJECT_PATH/Android/build/${IPA_NAME}_Release.aab"
              rsync -az "$WORKSPACE/$UNITY_PROJECT_PATH/Android/build/"*.aab "ubuntu@res.dragonplus.vip:/data/www/html/beta-publish/${APK_DOWNLOAD_PATH}/"
          fi
      fi
#    fi
}

# Monitor
function monitor() {
    if [ "$DEBUG" = false ]; then
        security unlock-keychain -p "Tianlong2" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
        "$UNITY_PATH" -quit -batchmode -buildTarget "$PLATFORM" -username 'developer-1-2@dragonplus.com' -password 'y4g2dPb29*=H5eL' -projectPath "$WORKSPACE/$UNITY_PROJECT_PATH" -logFile '-' -executeMethod "DragonU3DSDK.Asset.BuildAssetBundles.PackMonitorData"
    fi
}

# 备份
function backup() {
    if [ "$BACKUP_PROJECT" = true ] && [ "$DEBUG" = false ]; then
        "$WORKSPACE/BuildTools/backup.sh"
    fi
}

# 主函数
function main() {
    # 设置错误处理
    set -e

    # 执行构建步骤
    settings
    git_operation
    version
    extra_package
    icon
    release
    aab
    clear
    hybrid
    pre
    bundle
    sync
    activity
    post
    export_project
    change_ios_settings
    achieve
    export_ipa
    sync_apk
    # monitor
    backup
} 