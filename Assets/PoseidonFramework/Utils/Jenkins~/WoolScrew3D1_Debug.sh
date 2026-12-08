#!/bin/bash

# 项目特定配置
export UNITY_PROJECT_PATH="WoolScrew3D1"
export RES_SERVER_PATH_BASE="woolscrew3d1"
export APK_DOWNLOAD_PATH="woolscrew3d1"
export IPA_NAME="WoolScrew3D1"
export UNITY_PATH="/Applications/Unity/Hub/Editor/2022.3.62f2/Unity.app/Contents/MacOS/Unity"

# # 额外包配置
# export EXTRA_PACKAGES=(
#     "com.utilities.websockets"
#     "com.vovgou.loxodon-framework"
#     "com.utilities.audio"
# )

# 加载通用构建脚本
source "$(dirname "$0")/build_common_bundle_choose.sh"

# 执行主函数
main 