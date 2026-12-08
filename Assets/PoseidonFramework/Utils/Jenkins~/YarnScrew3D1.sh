#!/bin/bash

# 项目特定配置
export UNITY_PROJECT_PATH="YarnScrew3D1"
export RES_SERVER_PATH_BASE="yarnscrew3d1"
export APK_DOWNLOAD_PATH="yarnscrew3d1"
export IPA_NAME="YarnScrew3D1"
export UNITY_PATH="/Applications/Unity/Hub/Editor/2022.3.62f2/Unity.app/Contents/MacOS/Unity"
export CLOSE_IOS_OPT=false

#iOS手动签名
export IOS_MANUAL_SIGNING=true
export UPLOAD_DOMAIN_NAME=happyloongx.com
export IOS_PROVISIONING_PROFILE_SPECIFIER_ADHOC="YarnScrew3D1_Adhoc_20260131"
export IOS_PROVISIONING_PROFILE_SPECIFIER_APPSTORE="YarnScrew3D1_AppStore_20260131"

# 加载通用构建脚本
source "$(dirname "$0")/build_common.sh"

# 执行主函数
main 