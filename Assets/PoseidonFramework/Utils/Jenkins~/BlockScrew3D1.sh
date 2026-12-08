#!/bin/bash

# 项目特定配置
export UNITY_PROJECT_PATH="BlockScrew3D1"
export RES_SERVER_PATH_BASE="blockscrew3d1"
export APK_DOWNLOAD_PATH="blockscrew3d1"
export IPA_NAME="BlockScrew3D1"
export UNITY_PATH="/Applications/Unity/Hub/Editor/2022.3.62f2/Unity.app/Contents/MacOS/Unity"


#iOS手动签名
export IOS_MANUAL_SIGNING=true
export UPLOAD_DOMAIN_NAME=loongrising365.com
export IOS_PROVISIONING_PROFILE_SPECIFIER_ADHOC="BlockScrew3D1_AdHoc_20251010"
export IOS_PROVISIONING_PROFILE_SPECIFIER_APPSTORE="BlockScrew3D1_AppStore_20251010"

# 加载通用构建脚本
source "$(dirname "$0")/build_common.sh"

# 执行主函数
main 