#!/bin/bash

# 项目特定配置
export UNITY_PROJECT_PATH="ScrewMerge1"
export RES_SERVER_PATH_BASE="screwmerge1"
export APK_DOWNLOAD_PATH="screwmerge1"
export IPA_NAME="ScrewMerge1"
export UNITY_PATH="/Applications/Unity/Hub/Editor/2022.3.62f2/Unity.app/Contents/MacOS/Unity"
export CLOSE_IOS_OPT=false

#iOS手动签名
export IOS_MANUAL_SIGNING=true
export UPLOAD_DOMAIN_NAME=dragonrisinggames.com
export IOS_PROVISIONING_PROFILE_SPECIFIER_ADHOC="ScrewMerge1_Adhoc_20251218"
export IOS_PROVISIONING_PROFILE_SPECIFIER_APPSTORE="ScrewMerge1_AppStore_20251218"


# 加载通用构建脚本
source "$(dirname "$0")/build_common.sh"

# 执行主函数
main 