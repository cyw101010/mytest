#!/bin/bash

# 项目特定配置
export UNITY_PROJECT_PATH="ClayScrew3D1"
export RES_SERVER_PATH_BASE="clayscrew3d1"
export APK_DOWNLOAD_PATH="clayscrew3d1"
export IPA_NAME="ClayScrew3D1"
export UNITY_PATH="/Applications/Unity/Hub/Editor/2022.3.62f2/Unity.app/Contents/MacOS/Unity"

#iOS手动签名
export IOS_MANUAL_SIGNING=true
export UPLOAD_DOMAIN_NAME=happyloongx.com
export IOS_PROVISIONING_PROFILE_SPECIFIER_ADHOC="ClayScrew3D1_Adhoc_20251031"
export IOS_PROVISIONING_PROFILE_SPECIFIER_APPSTORE="ClayScrew3D1_AppStore_20251031"

# 加载通用构建脚本
source "$(dirname "$0")/build_common.sh"

# 执行主函数
main 