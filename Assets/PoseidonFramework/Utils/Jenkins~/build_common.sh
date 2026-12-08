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
export $CLOSE_IOS_OPT=${CLOSE_IOS_OPT:-true}          # 是否关闭iOS编译优化
export IOS_MANUAL_SIGNING=${IOS_MANUAL_SIGNING:-false}   # 是否使用手动签名（默认自动签名）
export BUILD_BUNDLE_ONLY=${BUILD_BUNDLE_ONLY:-false}   # 是否仅执行Bundle构建步骤（默认关闭）
export KEYCHAIN_PASSWORD=${KEYCHAIN_PASSWORD:-Tianlong2}   # macOS 钥匙串解锁密码，可由外部环境变量传入

# iOS 手动签名（按类型配置）
export IOS_PROVISIONING_PROFILE_SPECIFIER_ADHOC=${IOS_PROVISIONING_PROFILE_SPECIFIER_ADHOC:-}
export IOS_PROVISIONING_PROFILE_SPECIFIER_APPSTORE=${IOS_PROVISIONING_PROFILE_SPECIFIER_APPSTORE:-}

# iOS 导出选项（支持三种：debug / adhoc / appstore）
export IOS_EXPORT_OPTIONS_PLIST_ADHOC=${IOS_EXPORT_OPTIONS_PLIST_ADHOC:-$WORKSPACE/ios/export_ad_hoc.plist}
export IOS_EXPORT_OPTIONS_PLIST_APPSTORE=${IOS_EXPORT_OPTIONS_PLIST_APPSTORE:-$WORKSPACE/ios/export_appstore.plist}
# 非 Debug 构建的导出类型：adhoc 或 appstore（默认 adhoc）
export IOS_EXPORT_TYPE=${IOS_EXPORT_TYPE:-adhoc}

# App Store 上传控制（仅重新导出 IPA 并上传）
export UPLOAD_APPSTORE=${UPLOAD_APPSTORE:-false}
export UPLOAD_DOMAIN_NAME=${UPLOAD_DOMAIN_NAME:-happyloongx.com}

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
    if [ "$PLATFORM" = "iOS" ]; then
        echo "环境变量 IOS_MANUAL_SIGNING: $IOS_MANUAL_SIGNING"
        echo "环境变量 IOS_PROVISIONING_PROFILE_SPECIFIER_ADHOC: ${IOS_PROVISIONING_PROFILE_SPECIFIER_ADHOC:-<inherit>}"
        echo "环境变量 IOS_PROVISIONING_PROFILE_SPECIFIER_APPSTORE: ${IOS_PROVISIONING_PROFILE_SPECIFIER_APPSTORE:-<inherit>}"
        echo "导出配置 AdHoc: ${IOS_EXPORT_OPTIONS_PLIST_ADHOC}"
        echo "导出配置 AppStore: ${IOS_EXPORT_OPTIONS_PLIST_APPSTORE}"
        echo "导出类型(非Debug): ${IOS_EXPORT_TYPE}"
        echo "上传 AppStore: ${UPLOAD_APPSTORE}"
        echo "上传域名: ${UPLOAD_DOMAIN_NAME}"
    fi
}

# Git操作
function git_operation() {
   if [ "$GIT_UPDATE" = true ]; then
       rm -rf "$WORKSPACE/$UNITY_PROJECT_PATH/Assets/Plugins/Android/res"
       rm -rf "$WORKSPACE/$UNITY_PROJECT_PATH/Assets/Plugins/Android/res.meta"
       rm -rf "$WORKSPACE/$UNITY_PROJECT_PATH/Library/ScriptAssemblies/"
       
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
        if [ "$DEBUG" = false ]; then
            if [ -f "$WORKSPACE/BuildTools/copy_ios_code.sh" ]; then
              "$WORKSPACE/BuildTools/copy_ios_code.sh"
            else
              echo "警告: 未找到脚本 $WORKSPACE/BuildTools/copy_ios_code.sh，已跳过"
            fi
        fi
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

        security unlock-keychain -p "$KEYCHAIN_PASSWORD" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
        "$UNITY_PATH" -quit -batchmode -buildTarget "$PLATFORM" -projectPath "$WORKSPACE/$UNITY_PROJECT_PATH" -logFile '-' -executeMethod "$buildMethod"
        "$WORKSPACE/BuildTools/copy_dll_to_bundle.sh" "$PLATFORM"
        "$UNITY_PATH" -quit -batchmode -buildTarget "$PLATFORM" -projectPath "$WORKSPACE/$UNITY_PROJECT_PATH" -logFile '-' -executeMethod "Install.CopyDllToBytes.CopyDll"
    fi
}

# 预构建
function pre() {
    if [ "$BUILD_STATIC_RES" = true ]; then
        security unlock-keychain -p "$KEYCHAIN_PASSWORD" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
        "$UNITY_PATH" -quit -batchmode -buildTarget "$PLATFORM" -projectPath "$WORKSPACE/$UNITY_PROJECT_PATH" -logFile '-' -executeMethod "DragonU3DSDK.Asset.BuildAssetBundles.BuildPre"
    fi
}

# Bundle构建
function bundle() {
    if [ "$BUILD_STATIC_RES" = true ]; then
        security unlock-keychain -p "$KEYCHAIN_PASSWORD" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
        find "$WORKSPACE/$UNITY_PROJECT_PATH/Assets/StreamingAssets/" -mindepth 1 -not -name 'notification.png' -delete
        local bundleMethod="Framework.Res.BuildAssetBundles.BuildAllAssetBundle"
        if [ "$BUILD_BUNDLE_ONLY" = true ] && [ "$DEBUG" = true ]; then
            bundleMethod="Framework.Res.BuildAssetBundles.IncrementalBuildAllAssetBundle"
        fi
        "$UNITY_PATH" -quit -batchmode -buildTarget "$PLATFORM" -projectPath "$WORKSPACE/$UNITY_PROJECT_PATH" -logFile '-' -executeMethod "$bundleMethod" || exit 1

        # Bundle 构建完成后自动校验 Bundles 目录文件名合法性
        # 若存在非法文件，会让 Unity 返回非 0，从而 Jenkins 直接失败并输出非法清单
        "$UNITY_PATH" -quit -batchmode -buildTarget "$PLATFORM" -projectPath "$WORKSPACE/$UNITY_PROJECT_PATH" -logFile '-' -executeMethod "BundlePathNameValidator.ValidateBundlesPathsCI" || exit 1
        
        if [ "$PLATFORM" = "iOS" ]; then
            "$WORKSPACE/BuildTools/copy_ios_fakeconfig.sh"
        fi
    fi
}

# 同步资源
function sync() {
    if [ "$BUILD_EVENT_RES" = true ] || [ "$SYNC_RES" = true ]; then
        "$WORKSPACE/BuildTools/sync_to_debug_res_server.sh" "$WORKSPACE/$UNITY_PROJECT_PATH/Bundles/Upload/" "$RES_SERVER_PATH"
        "$WORKSPACE/BuildTools/sync_to_debug_res_server.sh" "$WORKSPACE/$UNITY_PROJECT_PATH/Assets/PoseidonFramework/Utils/Jenkins~/Activity/" "$RES_SERVER_PATH/${PLATFORM_TAG}/resourcefiles"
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
        
        security unlock-keychain -p "$KEYCHAIN_PASSWORD" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
        "$UNITY_PATH" -quit -batchmode -buildTarget "$PLATFORM" -projectPath "$WORKSPACE/$UNITY_PROJECT_PATH" -logFile '-' -executeMethod "DragonU3DSDK.Asset.BuildAssetBundles.BuildMultipleActivityAssetBundleWithCommandLine" -targetPlatform "$PLATFORM_TAG"
        
        mv "$GeneralPath"/*.* "$MoveDestPath"
        rm -rf "$GeneralPath"
        
        "$WORKSPACE/BuildTools/sync_to_debug_res_server.sh" "$MoveDestPath/" "$RES_SERVER_PATH/${PLATFORM_TAG}/resourcefiles"
    fi
}

# 后处理
function post() {
    if [ "$BUILD_EVENT_RES" = true ] || [ "$BUILD_STATIC_RES" = true ]; then
        security unlock-keychain -p "$KEYCHAIN_PASSWORD" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
        "$UNITY_PATH" -quit -batchmode -buildTarget "$PLATFORM" -projectPath "$WORKSPACE/$UNITY_PROJECT_PATH" -logFile '-' -executeMethod "DragonU3DSDK.Asset.BuildAssetBundles.BuildPost"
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

        security unlock-keychain -p "$KEYCHAIN_PASSWORD" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
        "$UNITY_PATH" -batchmode -buildTarget "$PLATFORM" -projectPath "$WORKSPACE/$UNITY_PROJECT_PATH" -logFile '-' -executeMethod "$buildMethod"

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
        if [ "$CLOSE_IOS_OPT" = true ]; then
          if [ -f "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/build/Unity-iPhone.xcodeproj/project.pbxproj" ]; then
              sed -i ".back" 's/GCC_OPTIMIZATION_LEVEL = s/GCC_OPTIMIZATION_LEVEL = 0/g' "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/build/Unity-iPhone.xcodeproj/project.pbxproj"
          fi
        fi
        security unlock-keychain -p "$KEYCHAIN_PASSWORD" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
        
        # 根据手动签名设置选择不同的构建命令
        if [ "$IOS_MANUAL_SIGNING" = true ]; then
            # 手动签名：设置签名参数（按类型覆写）
            local EFFECTIVE_CODE_SIGN_IDENTITY=""
            local EFFECTIVE_PROVISIONING_SPECIFIER=""

            if [ "$DEBUG" = true ]; then
                if [ -n "$IOS_PROVISIONING_PROFILE_SPECIFIER_ADHOC" ]; then EFFECTIVE_PROVISIONING_SPECIFIER="$IOS_PROVISIONING_PROFILE_SPECIFIER_ADHOC"; fi
            else
                if [ "$IOS_EXPORT_TYPE" = "appstore" ]; then
                    if [ -n "$IOS_PROVISIONING_PROFILE_SPECIFIER_APPSTORE" ]; then EFFECTIVE_PROVISIONING_SPECIFIER="$IOS_PROVISIONING_PROFILE_SPECIFIER_APPSTORE"; fi
                else
                    if [ -n "$IOS_PROVISIONING_PROFILE_SPECIFIER_ADHOC" ]; then EFFECTIVE_PROVISIONING_SPECIFIER="$IOS_PROVISIONING_PROFILE_SPECIFIER_ADHOC"; fi
                fi
            fi

            # 构建 xcodebuild 命令，使用环境变量方式传递参数
            local XCODEBUILD_CMD="xcodebuild archive -destination generic/platform=iOS -workspace \"$WORKSPACE/$UNITY_PROJECT_PATH/iOS/build/Unity-iPhone.xcworkspace\" -scheme Unity-iPhone -archivePath \"$WORKSPACE/$UNITY_PROJECT_PATH/iOS/build/Unity-iPhone.xcarchive\""
            
            if [ -n "$EFFECTIVE_PROVISIONING_SPECIFIER" ]; then
                XCODEBUILD_CMD="$XCODEBUILD_CMD PROVISIONING_PROFILE_SPECIFIER=\"$EFFECTIVE_PROVISIONING_SPECIFIER\""
            fi
            
            # 执行命令
            eval "$XCODEBUILD_CMD"
        else
            # 自动签名
            xcodebuild archive -destination "generic/platform=iOS" -workspace "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/build/Unity-iPhone.xcworkspace" -scheme Unity-iPhone -archivePath "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/build/Unity-iPhone.xcarchive" -allowProvisioningUpdates
        fi
    fi
}

# 导出IPA
function export_ipa() {
    if [ "$PLATFORM" = "iOS" ] && [ "$EXPORT_IOS_IPA" = true ]; then
        # 清空导出目录的ipa文件
        echo "清空导出目录的ipa文件..."
        rm -f "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/"*.ipa
        
        # 根据手动签名设置选择不同的导出命令
        if [ "$IOS_MANUAL_SIGNING" = true ]; then
            # 手动签名：根据 Debug/AdHoc/AppStore 选择导出配置 plist
            local EXPORT_PLIST_PATH
            if [ "$DEBUG" = true ]; then
                EXPORT_PLIST_PATH="$IOS_EXPORT_OPTIONS_PLIST_ADHOC"
            else
                if [ "$IOS_EXPORT_TYPE" = "appstore" ]; then
                    EXPORT_PLIST_PATH="$IOS_EXPORT_OPTIONS_PLIST_APPSTORE"
                else
                    EXPORT_PLIST_PATH="$IOS_EXPORT_OPTIONS_PLIST_ADHOC"
                fi
            fi
            # 手动签名：设置签名参数（按类型覆写）
            local EFFECTIVE_CODE_SIGN_IDENTITY=""
            local EFFECTIVE_PROVISIONING_SPECIFIER=""

            if [ "$DEBUG" = true ]; then
                if [ -n "$IOS_PROVISIONING_PROFILE_SPECIFIER_ADHOC" ]; then EFFECTIVE_PROVISIONING_SPECIFIER="$IOS_PROVISIONING_PROFILE_SPECIFIER_ADHOC"; fi
            else
                if [ "$IOS_EXPORT_TYPE" = "appstore" ]; then
                    if [ -n "$IOS_PROVISIONING_PROFILE_SPECIFIER_APPSTORE" ]; then EFFECTIVE_PROVISIONING_SPECIFIER="$IOS_PROVISIONING_PROFILE_SPECIFIER_APPSTORE"; fi
                else
                    if [ -n "$IOS_PROVISIONING_PROFILE_SPECIFIER_ADHOC" ]; then EFFECTIVE_PROVISIONING_SPECIFIER="$IOS_PROVISIONING_PROFILE_SPECIFIER_ADHOC"; fi
                fi
            fi

            # 构建 xcodebuild 命令，使用环境变量方式传递参数
            local XCODEBUILD_CMD="xcodebuild -exportArchive -exportOptionsPlist \"$EXPORT_PLIST_PATH\" -archivePath \"$WORKSPACE/$UNITY_PROJECT_PATH/iOS/build/Unity-iPhone.xcarchive\" -exportPath \"$WORKSPACE/$UNITY_PROJECT_PATH/iOS/\""
            
            if [ -n "$EFFECTIVE_PROVISIONING_SPECIFIER" ]; then
                XCODEBUILD_CMD="$XCODEBUILD_CMD PROVISIONING_PROFILE_SPECIFIER=\"$EFFECTIVE_PROVISIONING_SPECIFIER\""
            fi
            
            # 输出最终执行的命令到日志
            echo "最终执行的 xcodebuild 命令："
            echo "$XCODEBUILD_CMD"
            
            security unlock-keychain -p "$KEYCHAIN_PASSWORD" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
            # 执行命令
            eval "$XCODEBUILD_CMD"
        else
            # 自动签名：固定使用 export_ad_hoc.plist
            local EXPORT_PLIST_PATH="$WORKSPACE/export_ad_hoc.plist"
            security unlock-keychain -p "$KEYCHAIN_PASSWORD" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
            xcodebuild -allowProvisioningUpdates -exportArchive -exportOptionsPlist "$EXPORT_PLIST_PATH" -archivePath "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/build/Unity-iPhone.xcarchive" -exportPath "$WORKSPACE/$UNITY_PROJECT_PATH/iOS/"
        fi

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
                  touch "$WORKSPACE/$UNITY_PROJECT_PATH/Android/build/${IPA_NAME}_Debug.apk"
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
        security unlock-keychain -p "$KEYCHAIN_PASSWORD" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
        "$UNITY_PATH" -quit -batchmode -buildTarget "$PLATFORM" -projectPath "$WORKSPACE/$UNITY_PROJECT_PATH" -logFile '-' -executeMethod "DragonU3DSDK.Asset.BuildAssetBundles.PackMonitorData"
    fi
}

# 仅重新导出并上传 App Store
function upload_appstore() {
    if [ "$PLATFORM" != "iOS" ]; then
        return 0
    fi
    if [ "$UPLOAD_APPSTORE" != true ]; then
        return 0
    fi

    # 仅设置导出类型为 appstore 并导出 IPA
    export IOS_EXPORT_TYPE=appstore
    export EXPORT_IOS_IPA=true

    export_ipa

    # 复制命名为 *_Release_iOS_AppStoreConnect.ipa 以匹配上传脚本
    local IPA_DIR="$WORKSPACE/$UNITY_PROJECT_PATH/iOS"
    local IPA_RELEASE_PATH="$IPA_DIR/${IPA_NAME}_Release.ipa"
    local IPA_APPSTORECONNECT_PATH="$IPA_DIR/${IPA_NAME}_Release_iOS_AppStoreConnect.ipa"
    if [ -f "$IPA_RELEASE_PATH" ]; then
        cp -f "$IPA_RELEASE_PATH" "$IPA_APPSTORECONNECT_PATH"
        echo "已生成上传文件: $IPA_APPSTORECONNECT_PATH"
    else
        echo "未找到 Release IPA: $IPA_RELEASE_PATH"
    fi

    # 内联上传：通过 curl 上传 IPA
    if [ -f "$IPA_APPSTORECONNECT_PATH" ]; then
        echo "开始上传到 http://10.9.9.100:9999/upload-ipa"
        curl --connect-timeout 120 --max-time 3600 -X POST \
          -H "Content-Type: multipart/form-data" \
          -F "domain_name=${UPLOAD_DOMAIN_NAME}" \
          -F "ipa_file_local_path=${IPA_APPSTORECONNECT_PATH}" \
          -F "ipa_file=@${IPA_APPSTORECONNECT_PATH}" \
          "http://10.9.9.100:9999/upload-ipa"
    else
        echo "未找到待上传的 IPA: $IPA_APPSTORECONNECT_PATH"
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

    # 若开启仅上传 App Store，则只导出并上传后退出
    if [ "$UPLOAD_APPSTORE" = true ]; then
        echo "仅重新导出并上传 App Store"
        upload_appstore
        return 0
    fi
    
    git_operation
    version
    extra_package
    icon
    release
    aab
    clear
    hybrid
#    pre
    bundle
    sync
#    activity
#    post
    
    # 若开启仅执行Bundle构建步骤，则只执行到此处后退出
    if [ "$BUILD_BUNDLE_ONLY" = true ]; then
        echo "仅执行Bundle构建步骤，已完成后退出"
        return 0
    fi
    
    export_project
    change_ios_settings
    achieve
    export_ipa
    sync_apk
    # monitor
    backup
} 
