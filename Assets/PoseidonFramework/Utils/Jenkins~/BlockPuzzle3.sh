#!/bin/bash

# 项目特定配置
export UNITY_PROJECT_PATH="BlockPuzzle3"
export RES_SERVER_PATH_BASE="blockpuzzle3"
export APK_DOWNLOAD_PATH="blockpuzzle3"
export IPA_NAME="BlockPuzzle3"
export UNITY_PATH="/Applications/Unity/Hub/Editor/2022.3.62f2/Unity.app/Contents/MacOS/Unity"

#iOS手动签名
export IOS_MANUAL_SIGNING=true
export UPLOAD_DOMAIN_NAME=happyloongx.com
export IOS_PROVISIONING_PROFILE_SPECIFIER_ADHOC="BlockPuzzle3_Adhoc_20251230"
export IOS_PROVISIONING_PROFILE_SPECIFIER_APPSTORE="BlockPuzzle3_AppStore_20251230"

# 加载通用构建脚本
source "$(dirname "$0")/build_common.sh"

# 执行主函数
main 