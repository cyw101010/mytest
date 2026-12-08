#!/bin/bash

# 项目特定配置
export UNITY_PROJECT_PATH="WordScrew3D2"
export RES_SERVER_PATH_BASE="wordscrew3d2"
export APK_DOWNLOAD_PATH="wordscrew3d2"
export IPA_NAME="WordScrew3D2"
export UNITY_PATH="/Applications/Unity/Hub/Editor/2022.3.62f2/Unity.app/Contents/MacOS/Unity"

#iOS手动签名
export IOS_MANUAL_SIGNING=true
export UPLOAD_DOMAIN_NAME=dragonrisinggames.com
export IOS_PROVISIONING_PROFILE_SPECIFIER_ADHOC="WordScrew3d2_AdHoc_20260210"
export IOS_PROVISIONING_PROFILE_SPECIFIER_APPSTORE="WordScrew3d2_AppStoreConnect_20260210"

# 加载通用构建脚本
source "$(dirname "$0")/build_common.sh"

# 执行主函数
main 