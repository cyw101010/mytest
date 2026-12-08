#!/bin/bash

# 项目特定配置
export UNITY_PROJECT_PATH="Jigsaw2"
export RES_SERVER_PATH_BASE="zenjigstory"
export APK_DOWNLOAD_PATH="jigsolitaire2"
export IPA_NAME="Jigsaw2"
export UNITY_PATH="/Applications/Unity/Hub/Editor/2022.3.62f2/Unity.app/Contents/MacOS/Unity"

# 加载通用构建脚本
source "$(dirname "$0")/build_common.sh"

# 执行主函数
main 