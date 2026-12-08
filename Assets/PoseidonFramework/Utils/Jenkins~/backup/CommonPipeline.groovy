def Settings() {
    def jobName = env.JOB_NAME

    if (jobName.contains('_Debug')) {
        env.DEBUG = true
        env.RES_SERVER_PATH = env.RES_SERVER_PATH_BASE
        env.BRANCH = params.branch
    } else {
        env.DEBUG = false
        env.RES_SERVER_PATH = "${env.RES_SERVER_PATH_BASE}_release"
        env.BRANCH = params.branch_release
    }

    if (jobName.contains('_Test')) {
        env.TEST_DEMO = true
    } else {
        env.TEST_DEMO = false
    }

    if (jobName.contains('_iOS_')) {
        env.PLATFORM = 'iOS'
        env.PLATFORM_TAG = 'iphone'
    } else {
        env.PLATFORM = 'Android'
        env.PLATFORM_TAG = 'android'
    }

    println "环境变量 Debug: ${env.DEBUG}"
    println "环境变量 IS_AMAZON: ${params.IS_AMAZON}"
    println "环境变量 PLATFORM: ${env.PLATFORM}"
    println "环境变量 PLATFORM_TAG: ${env.PLATFORM_TAG}"
    println "环境变量 IPA_NAME: ${env.IPA_NAME}"
    println "环境变量 RES_SERVER_PATH: ${env.RES_SERVER_PATH}"
    println "环境变量 BRANCH: ${env.BRANCH}"
}

def Git() {
    // sh script:"git clean -fd"
    sh script:"rm -rf $WORKSPACE/${UNITY_PROJECT_PATH}/Assets/Plugins/Android/res"
    sh script:"rm -rf $WORKSPACE/${UNITY_PROJECT_PATH}/Assets/Plugins/Android/res.meta"

    def repoUrl = env.GIT_URL

    checkout([$class: 'GitSCM',
    branches: [[name: env.BRANCH]],
    doGenerateSubmoduleConfigurations: false,
    extensions: [[$class: 'CloneOption', shallow: true, depth: 1],
                [$class: 'SubmoduleOption',
                        disableSubmodules: false,
                        parentCredentials: true,
                        recursiveSubmodules: true,
                        reference: '',
                        trackingSubmodules: false]],
    submoduleCfg: [],
    userRemoteConfigs: [[credentialsId: 'b5e64465-ee69-4ef9-b07b-267954371758', url: repoUrl]]])

    sh script:"rm -rf $WORKSPACE/${UNITY_PROJECT_PATH}/Library/ScriptAssemblies/"

    env.GIT_COMMIT_SHORT = sh(returnStdout: true, script: 'git rev-parse --short HEAD').trim()
    env.GIT_COMMIT_MSG = sh(returnStdout: true, script: 'git log -1 --pretty=%B').trim()
}

def GitRes() {
    def repoUrl = env.GIT_URL_RES
    def paths = env.SPARSE_CHECKOUT_PATHS.split(',').collect { 
        [$class: 'SparseCheckoutPath', path: it.trim()]
    }

    checkout([$class: 'GitSCM',
    branches: [[name: env.RES_BRANCH]],
    doGenerateSubmoduleConfigurations: false,
    extensions: [[$class: 'CloneOption', 
                 shallow: true, 
                 depth: 1,
                 noTags: true],
                [$class: 'SparseCheckoutPaths', 
                 sparseCheckoutPaths: paths],
                [$class: 'RelativeTargetDirectory', 
                 relativeTargetDir: '../Res']],
    submoduleCfg: [],
    userRemoteConfigs: [[credentialsId: 'b5e64465-ee69-4ef9-b07b-267954371758', 
                        url: repoUrl]]])
    
    // 添加复制文件的逻辑，并替换_Res
    paths.each { pathObj ->
        def path = pathObj.path
        sh script: """
            if [ -e "../Res/${path}" ]; then
                TARGET_PATH=\$(echo "${path}" | sed 's/_Res//g')
                mkdir -p "\$(dirname "\${TARGET_PATH}")"
                cp -rf "../Res/${path}" "\${TARGET_PATH}"
            fi
        """
    }
}

def Version() {
    def jobName = env.JOB_NAME
    if (env.TEST_DEMO == 'true') {
        sh script:"$WORKSPACE/BuildTools/app_version_test.sh ${env.PLATFORM}"
    } else {
        sh script:"$WORKSPACE/BuildTools/app_version.sh ${env.PLATFORM}"
    }
}

def Icon() {
    if (env.PLATFORM == 'iOS') {
        sh script:"$WORKSPACE/BuildTools/copy_ios_icon.sh"
    }
}

def Release() {
    sh script:"""
    sed -i '' 's/DebugBuildAppBundle: 1/DebugBuildAppBundle: 0/g' $WORKSPACE/${UNITY_PROJECT_PATH}/Assets/Resources/Settings/ConfigurationController.asset
    sed -i '' 's/version: 1/version: 0/g' $WORKSPACE/${UNITY_PROJECT_PATH}/Assets/Resources/Settings/ConfigurationController.asset
    sed -i '' 's/upm-obfuscation.dragonplus.vip/upm-prod-obfuscation.dragonplus.vip/g' $WORKSPACE/${UNITY_PROJECT_PATH}/Packages/manifest.json
    sed -i '' 's/upm-obfuscation.dragonplus.vip/upm-prod-obfuscation.dragonplus.vip/g' $WORKSPACE/${UNITY_PROJECT_PATH}/Packages/packages-lock.json
    """
}

def Aab() {
    sh script:"""
    echo "!!! Build AAB !!!"
    sed -i '' 's/ReleaseBuildAppBundle: 0/ReleaseBuildAppBundle: 1/g' $WORKSPACE/${UNITY_PROJECT_PATH}/Assets/Resources/Settings/ConfigurationController.asset
    sed -i '' 's/APKExpansionFiles: 1/APKExpansionFiles: 0/g' $WORKSPACE/${UNITY_PROJECT_PATH}/ProjectSettings/ProjectSettings.asset
    """
}

def Clear() {
    sh script:"rm -rf ${WORKSPACE}/${UNITY_PROJECT_PATH}/AssetBundlePatch/"
    sh script:"rm -rf ${WORKSPACE}/${UNITY_PROJECT_PATH}/AssetBundleOut/"
    sh script:"rm -rf ${WORKSPACE}/${UNITY_PROJECT_PATH}/ActivityAssetBundleOut/"
    sh script:"rm -rf ${WORKSPACE}/${UNITY_PROJECT_PATH}/CheckVersion/"
    sh script:"rm -rf ${WORKSPACE}/${UNITY_PROJECT_PATH}/Library/"
}

def Hybrid() {
    def buildMethod = ''
    if (env.DEBUG == 'true') {
        buildMethod = 'HybridCLR.Editor.Commands.PrebuildCommand.GenerateAllDebug'
    } else {
        buildMethod = 'HybridCLR.Editor.Commands.PrebuildCommand.GenerateAllRelease'
    }

    sh script:"""
    security unlock-keychain -p "Tianlong2" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
    ${UNITY_PATH} -quit -batchmode -buildTarget ${PLATFORM} -username 'developer-1-2@dragonplus.com' -password 'y4g2dPb29*=H5eL' -projectPath ${WORKSPACE}/${UNITY_PROJECT_PATH} -logFile '-' -executeMethod $buildMethod
    $WORKSPACE/BuildTools/copy_dll_to_bundle.sh ${env.PLATFORM}
    ${UNITY_PATH} -quit -batchmode -buildTarget ${PLATFORM} -username 'developer-1-2@dragonplus.com' -password 'y4g2dPb29*=H5eL' -projectPath ${WORKSPACE}/${UNITY_PROJECT_PATH} -logFile '-' -executeMethod Install.CopyDllToBytes.CopyDll
    """
}
def Pre() {
    sh script:"""
    security unlock-keychain -p "Tianlong2" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
    ${UNITY_PATH} -quit -batchmode -buildTarget ${PLATFORM} -username 'developer-1-2@dragonplus.com' -password 'y4g2dPb29*=H5eL' -projectPath ${WORKSPACE}/${UNITY_PROJECT_PATH} -logFile '-' -executeMethod DragonU3DSDK.Asset.BuildAssetBundles.BuildPre
    """
}

def Bundle() {
    sh script:"""
    security unlock-keychain -p "Tianlong2" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
    find ${WORKSPACE}/${UNITY_PROJECT_PATH}/Assets/StreamingAssets/ -mindepth 1  -not -name 'notification.png' -delete
    ${UNITY_PATH} -quit -batchmode -buildTarget ${PLATFORM} -username 'developer-1-2@dragonplus.com' -password 'y4g2dPb29*=H5eL' -projectPath ${WORKSPACE}/${UNITY_PROJECT_PATH} -logFile '-' -executeMethod DragonU3DSDK.Asset.BuildAssetBundles.BuildAllAssetBundle
    """
    script {
        if (env.PLATFORM == 'iOS') {
            sh script:"$WORKSPACE/BuildTools/copy_ios_fakeconfig.sh"
        }
    }
}

def Sync() {
    sh script:"${WORKSPACE}/BuildTools/sync_to_debug_res_server.sh ${WORKSPACE}/${UNITY_PROJECT_PATH}/AssetBundleOut/ ${RES_SERVER_PATH}"
}

def Activity() {
    def MoveDestPath = '$WORKSPACE/${UNITY_PROJECT_PATH}/ActivityAssetBundleOut/activity${PLATFORM_TAG}/ActivityAssetBundles'
    def GeneralPath = '$WORKSPACE/${UNITY_PROJECT_PATH}/AssetBundleOut/${PLATFORM_TAG}/Activity'
    sh script:"""
    rm -rf $GeneralPath
    rm -rf $MoveDestPath
    mkdir -p $MoveDestPath
    security unlock-keychain -p "Tianlong2" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
    ${UNITY_PATH} -quit -batchmode -buildTarget ${PLATFORM} -username 'developer-1-2@dragonplus.com' -password 'y4g2dPb29*=H5eL' -projectPath ${WORKSPACE}/${UNITY_PROJECT_PATH} -logFile '-' -executeMethod DragonU3DSDK.Asset.BuildAssetBundles.BuildMultipleActivityAssetBundleWithCommandLine -targetPlatform ${PLATFORM_TAG}
    mv $GeneralPath/*.* $MoveDestPath
    rm -rf $GeneralPath
    $WORKSPACE/BuildTools/sync_to_debug_res_server.sh $MoveDestPath/ ${RES_SERVER_PATH}/${PLATFORM_TAG}/resourcefiles
    """
}

def Post() {
    sh script:"""
    security unlock-keychain -p "Tianlong2" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
    ${UNITY_PATH} -quit -batchmode -buildTarget ${PLATFORM} -username 'developer-1-2@dragonplus.com' -password 'y4g2dPb29*=H5eL' -projectPath ${WORKSPACE}/${UNITY_PROJECT_PATH} -logFile '-' -executeMethod DragonU3DSDK.Asset.BuildAssetBundles.BuildPost
    """
}

def ExportWithQuit() {
    sh script:"rm -rf ${WORKSPACE}/${UNITY_PROJECT_PATH}/iOS/"
    sh script:"rm -rf ${WORKSPACE}/${UNITY_PROJECT_PATH}/Android/build/*.apk"

    def buildMethod = ''
    if (env.PLATFORM == 'iOS') {
        if (env.DEBUG == 'true') {
            buildMethod = 'DragonU3DSDK.Automation.iOSBuild_Debug'
        } else {
            buildMethod = 'DragonU3DSDK.Automation.iOSBuild'
        }
    }else {
        if (env.DEBUG == 'true') {
            buildMethod = 'DragonU3DSDK.Automation.AndroidBuild_Debug'
        } else {
            buildMethod = 'DragonU3DSDK.Automation.AndroidBuild'
        }
    }

    sh script:"""
                    security unlock-keychain -p "Tianlong2" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
                    ${UNITY_PATH} -quit -batchmode -buildTarget ${PLATFORM} -username 'developer-1-2@dragonplus.com' -password 'y4g2dPb29*=H5eL' -projectPath ${WORKSPACE}/${UNITY_PROJECT_PATH} -logFile '-' -executeMethod $buildMethod
                    """

    if (env.PLATFORM == 'iOS') {
        sh script:"""
                        $WORKSPACE/BuildTools/ios_fix.sh
                        """
    }
}

def Export() {
    sh script:"rm -rf ${WORKSPACE}/${UNITY_PROJECT_PATH}/iOS/"
    sh script:"rm -rf ${WORKSPACE}/${UNITY_PROJECT_PATH}/Android/build/*.apk"
    sh script:"rm -rf ${WORKSPACE}/${UNITY_PROJECT_PATH}/Android/build/*.aab"

    def buildMethod = ''
    if (env.PLATFORM == 'iOS') {
        if (env.DEBUG == 'true') {
            buildMethod = 'DragonU3DSDK.Automation.iOSBuild_Debug'
        } else {
            buildMethod = 'DragonU3DSDK.Automation.iOSBuild'
        }
    } else {
        if (env.DEBUG == 'true') {
            buildMethod = 'DragonU3DSDK.Automation.AndroidBuild_Debug'
        } else {
            buildMethod = 'DragonU3DSDK.Automation.AndroidBuild'
        }
    }

    sh script:"""
                    security unlock-keychain -p "Tianlong2" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
                    ${UNITY_PATH} -batchmode -buildTarget ${PLATFORM} -username 'developer-1-2@dragonplus.com' -password 'y4g2dPb29*=H5eL' -projectPath ${WORKSPACE}/${UNITY_PROJECT_PATH} -logFile '-' -executeMethod $buildMethod
                    """

    if (env.PLATFORM == 'iOS') {
        sh script:"""
                        $WORKSPACE/BuildTools/ios_fix.sh
                        """
    }
}

def Achieve() {
    sh script:"""
                    if [ -f ${WORKSPACE}/${UNITY_PROJECT_PATH}/iOS/build/Unity-iPhone.xcodeproj/project.pbxproj ]; then
                      sed -i ".back" 's/GCC_OPTIMIZATION_LEVEL = s/GCC_OPTIMIZATION_LEVEL = 0/g' ${WORKSPACE}/${UNITY_PROJECT_PATH}/iOS/build/Unity-iPhone.xcodeproj/project.pbxproj
                    fi
                    security unlock-keychain -p "Tianlong2" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
                    xcodebuild archive -workspace ${WORKSPACE}/${UNITY_PROJECT_PATH}/iOS/build/Unity-iPhone.xcworkspace -scheme Unity-iPhone -archivePath ${WORKSPACE}/${UNITY_PROJECT_PATH}/iOS/build/Unity-iPhone.xcarchive -allowProvisioningUpdates
                    """
}

def Ipa() {
    // sh script:"rm '$WORKSPACE/$UNITY_PROJECT_PATH/iOS/${IPA_NAME}.ipa'"
    // sh(returnStdout: true, script:"xcodebuild -allowProvisioningUpdates -exportArchive -exportOptionsPlist ${WORKSPACE}/export_ad_hoc.plist -archivePath ${WORKSPACE}/${UNITY_PROJECT_PATH}/iOS/build/Unity-iPhone.xcarchive -exportPath ${WORKSPACE}/${UNITY_PROJECT_PATH}/iOS/ >> ${WORKSPACE}/LOG/Debug.log")
    sh script:"""
                        security unlock-keychain -p "Tianlong2" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
                        xcodebuild -allowProvisioningUpdates -exportArchive -exportOptionsPlist ${WORKSPACE}/export_ad_hoc.plist -archivePath ${WORKSPACE}/${UNITY_PROJECT_PATH}/iOS/build/Unity-iPhone.xcarchive -exportPath ${WORKSPACE}/${UNITY_PROJECT_PATH}/iOS/
                        """

    // 检查ipa包是否存在
    if (fileExists("$WORKSPACE/$UNITY_PROJECT_PATH/iOS/${IPA_NAME}.ipa")) {
        echo 'ipa包存在'
        if (env.DEBUG == 'true') {
            sh script:"rm -rf ${WORKSPACE}/${UNITY_PROJECT_PATH}/iOS/build"
        }
    } else {
        echo 'ipa包不存在'
        error('xcodebuild 导出包失败')
    }
}

def SyncApk() {
    if (env.PLATFORM == 'iOS') {
        if (env.DEBUG == 'true') {
            sh script:"mv  ${WORKSPACE}/${UNITY_PROJECT_PATH}/iOS/*.ipa ${WORKSPACE}/${UNITY_PROJECT_PATH}/iOS/${IPA_NAME}_Debug.ipa"
            sh script:"rsync -az ${WORKSPACE}/${UNITY_PROJECT_PATH}/iOS/*.ipa ubuntu@res.dragonplus.vip:/data/www/html/beta-publish/${APK_DOWNLOAD_PATH}/"
        } else {
            sh script:"mv  ${WORKSPACE}/${UNITY_PROJECT_PATH}/iOS/*.ipa ${WORKSPACE}/${UNITY_PROJECT_PATH}/iOS/${IPA_NAME}_Release.ipa"
            sh script:"rsync -az  ${WORKSPACE}/${UNITY_PROJECT_PATH}/iOS/*.ipa ubuntu@res.dragonplus.vip:/data/www/html/beta-publish/${APK_DOWNLOAD_PATH}/"
        }
    } else {
        if (env.DEBUG == 'true') {
            if(env.TEST_DEMO == 'false'){
                sh script:"mv  ${WORKSPACE}/${UNITY_PROJECT_PATH}/Android/build/*.apk ${WORKSPACE}/${UNITY_PROJECT_PATH}/Android/build/${IPA_NAME}_Debug.apk"
            }else{
                sh script:"mv  ${WORKSPACE}/${UNITY_PROJECT_PATH}/Android/build/*.apk ${WORKSPACE}/${UNITY_PROJECT_PATH}/Android/build/${IPA_NAME}_Debug_Test.apk"
            }
            sh script:"rsync -az  ${WORKSPACE}/${UNITY_PROJECT_PATH}/Android/build/*.apk ubuntu@res.dragonplus.vip:/data/www/html/beta-publish/${APK_DOWNLOAD_PATH}/"
        } else {
            sh script:"mv  ${WORKSPACE}/${UNITY_PROJECT_PATH}/Android/build/*.aab ${WORKSPACE}/${UNITY_PROJECT_PATH}/Android/build/${IPA_NAME}_Release.aab"
            sh script:"rsync -az  ${WORKSPACE}/${UNITY_PROJECT_PATH}/Android/build/*.aab ubuntu@res.dragonplus.vip:/data/www/html/beta-publish/${APK_DOWNLOAD_PATH}/"
        }
    }
}

def Monitor() {
    sh script:"""
                        security unlock-keychain -p "Tianlong2" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
                        ${UNITY_PATH} -quit -batchmode -buildTarget ${PLATFORM} -username 'developer-1-2@dragonplus.com' -password 'y4g2dPb29*=H5eL' -projectPath ${WORKSPACE}/${UNITY_PROJECT_PATH} -logFile '-' -executeMethod DragonU3DSDK.Asset.BuildAssetBundles.PackMonitorData
                        """
}

def Backup() {
    sh script:"$WORKSPACE/BuildTools/backup.sh"
}

def ApplyAmazonSettings(){
    //拷贝支付的pem文件：
    //设置Amazon子渠道
    sh script:"""
            mkdir -p ${WORKSPACE}/${UNITY_PROJECT_PATH}/Assets/StreamingAssets/
            cp -f ${WORKSPACE}/BuildTools/Amazon/AppstoreAuthenticationKey.pem ${WORKSPACE}/${UNITY_PROJECT_PATH}/Assets/StreamingAssets/AppstoreAuthenticationKey.pem
            cp -f ${WORKSPACE}/BuildTools/Amazon/AppstoreAuthenticationKey.pem.meta ${WORKSPACE}/${UNITY_PROJECT_PATH}/Assets/StreamingAssets/AppstoreAuthenticationKey.pem.meta
            security unlock-keychain -p "Tianlong2" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
            ${UNITY_PATH} -quit -batchmode -buildTarget ${PLATFORM} -username 'developer-1-2@dragonplus.com' -password 'y4g2dPb29*=H5eL' -projectPath ${WORKSPACE}/${UNITY_PROJECT_PATH} -logFile '-' -executeMethod DragonU3DSDK.Automation.ConfigSubChannel -subChannel SUB_CHANNEL_AMAZON
    """
}

def AmazonExport(){
    if (params.IS_AMAZON) {  // 使用新变量判断是否是 Amazon 渠道
        if (env.DEBUG == 'true') {
            buildMethod = 'DragonU3DSDK.Automation.AndroidBuild_Debug_SubChannel_Amazon'
        } else {
            buildMethod = 'DragonU3DSDK.Automation.AndroidBuild_SubChannel_Amazon'
        }
        
        sh script:"rm  ${WORKSPACE}/${UNITY_PROJECT_PATH}/Android/build/*.apk"
        
        sh script:"""
                        security unlock-keychain -p "Tianlong2" "/Users/dragonplus/Library/KeyChains/login.keychain-db"
                        ${UNITY_PATH} -batchmode -buildTarget ${PLATFORM} -username 'developer-1-2@dragonplus.com' -password 'y4g2dPb29*=H5eL' -projectPath ${WORKSPACE}/${UNITY_PROJECT_PATH} -logFile '-' -executeMethod $buildMethod
                        """

        if (env.DEBUG == 'true') {
            sh script:"mv  ${WORKSPACE}/${UNITY_PROJECT_PATH}/Android/build/*.apk ${WORKSPACE}/${UNITY_PROJECT_PATH}/Android/build/${IPA_NAME}_Amazon_Debug.apk"
            sh script:"rsync -az  ${WORKSPACE}/${UNITY_PROJECT_PATH}/Android/build/*.apk ubuntu@res.dragonplus.vip:/data/www/html/beta-publish/${APK_DOWNLOAD_PATH}/"
        } else {
            sh script:"mv  ${WORKSPACE}/${UNITY_PROJECT_PATH}/Android/build/*.apk ${WORKSPACE}/${UNITY_PROJECT_PATH}/Android/build/${IPA_NAME}_Amazon_Release.apk"
            sh script:"rsync -az  ${WORKSPACE}/${UNITY_PROJECT_PATH}/Android/build/*.aab ubuntu@res.dragonplus.vip:/data/www/html/beta-publish/${APK_DOWNLOAD_PATH}/"
        }
        
    } 
}

println 'CommonPipeline.groovy loaded successfully.'

// 添加这行以确保返回当前脚本上下文
return this
