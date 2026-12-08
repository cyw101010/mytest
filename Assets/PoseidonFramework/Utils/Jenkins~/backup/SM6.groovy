pipeline {
    agent  {
        label 'iMac-beijing'
    }
    parameters {
        string(name:'branch', defaultValue:'dev', description:'Debug打包分支')
        string(name:'branch_release', defaultValue:'main', description:'Release打包分支')

        booleanParam(name:'IS_AMAZON', defaultValue:false, description:'是否打Amazon渠道')
        booleanParam(name:'GIT_UPDATE', defaultValue:true, description:'更新git')
        booleanParam(name:'BUILD_STATIC_RES', defaultValue:true, description:'是否打Bundle')
        booleanParam(name:'BUILD_HYBRID', defaultValue:true, description:'Hybrid')
        booleanParam(name:'BUILD_EVENT_RES', defaultValue:true, description:'是否打活动资源')
        booleanParam(name:'DELETE_OLD_RES', defaultValue:false, description:'是否删除老bundle')
        booleanParam(name:'SYNC_RES', defaultValue:true, description:'同步资源')
        booleanParam(name:'EXPORT_PROJECT', defaultValue:true, description:'是否导出Xcode工程或安卓包')
        booleanParam(name:'ACHIVE', defaultValue:true, description:'是否Achieve')
        booleanParam(name:'EXPORT_IOS_IPA', defaultValue:true, description:'是否导出Ipa')
        booleanParam(name:'BACKUP_PROJECT', defaultValue:true, description:'备份工程')
    }

    options {
        disableConcurrentBuilds()           //禁止并发
        timestamps()                        //输出时间戳
        // timeout(time:1, unit:"HOURS")       //超时时间, NANOSECONDS/MICROSECONDS/MILLIONSECONDS/SECONDS/MINUTES/HOURS/DAYS
        // timeout(time:1)                     //默认分钟
        timeout(activity:true, time:100)      //10分钟相对时间，不输出log算超时
        buildDiscarder(logRotator(numToKeepStr: '10', artifactNumToKeepStr: '10'))
    }

    environment {
        UNITY_PROJECT_PATH = 'ScrewMatch6'
        UNITY_PATH = '/Applications/Unity/Hub/Editor/2022.3.37f1c1/Unity.app/Contents/MacOS/Unity'
        GIT_URL = 'git@github.com:FlyDragonGO/ScrewMatch6.git'
        RES_SERVER_PATH_BASE = 'screwproject'
        APK_DOWNLOAD_PATH = 'screwmatch6'
        IPA_NAME = 'ScrewProject'
        BAOBAO_ID = '8c0c3fdb-bf79-4490-988c-9a9a09b459a8'
        COMMON_PIPELINE_SCRIPT = null
    }

    stages {
        stage('设置') {
            steps {
                script {
                    COMMON_PIPELINE_SCRIPT = load 'Jenkins/Utils/Jenkins~/CommonPipeline.groovy'

                    COMMON_PIPELINE_SCRIPT.Settings()
                }
            }
        }
        stage('git') {
            when { expression { return params.GIT_UPDATE } }
            options {
                timeout(time: 10, unit: 'MINUTES')
                retry(3)
            }
            steps { script { COMMON_PIPELINE_SCRIPT.Git() } }
        }
        stage('version') {
            when { expression { return true } }
            steps { script { COMMON_PIPELINE_SCRIPT.Version() } }
        }
        stage('icon') {
            when { expression { return true } }
            steps { script { COMMON_PIPELINE_SCRIPT.Icon() } }
        }
        stage('release') {
            when { expression { return env.DEBUG == 'false' } }
            steps { script { COMMON_PIPELINE_SCRIPT.Release() } }
        }
        stage('aab') {
            when { expression { return env.DEBUG == 'false' && env.PLATFORM == 'Android' } }
            steps { script { COMMON_PIPELINE_SCRIPT.Aab() } }
        }
        stage('clear') {
            when { expression { return params.DELETE_OLD_RES == true } }
            steps { script { COMMON_PIPELINE_SCRIPT.Clear() } }
        }
        stage('hybrid') {
            when { expression { return params.BUILD_HYBRID == true } }
            steps { script { COMMON_PIPELINE_SCRIPT.Hybrid() } }
        }
        stage('pre') {
            when { expression { return params.BUILD_STATIC_RES == true } }
            steps { script { COMMON_PIPELINE_SCRIPT.Pre() } } 
        }
        stage('bundle') {
            when { expression { return params.BUILD_STATIC_RES == true } }
            steps { script { COMMON_PIPELINE_SCRIPT.Bundle() } }
        }
        stage('同步') {
            when { expression { return params.BUILD_EVENT_RES == true || params.SYNC_RES == true } }
            steps { script { COMMON_PIPELINE_SCRIPT.Sync() } }
        }
        stage('活动') {
            when { expression { return params.BUILD_EVENT_RES == true } }
            steps { script { COMMON_PIPELINE_SCRIPT.Activity() } }
        }
        stage('post') {
            when { expression { return params.BUILD_EVENT_RES == true || params.BUILD_STATIC_RES == true } }
            steps { script { COMMON_PIPELINE_SCRIPT.Post() } }
        }
        stage('export') {
            when { expression { return params.EXPORT_PROJECT } }
            options { timeout(time: 60, unit: 'MINUTES') }
            steps { script { COMMON_PIPELINE_SCRIPT.Export() } }
        }
        stage('achieve') {
            when { expression { return env.PLATFORM == 'iOS'  && params.ACHIVE } }
            steps { script { COMMON_PIPELINE_SCRIPT.Achieve() } }
        }
        stage('ipa') {
            when { expression { return env.PLATFORM == 'iOS' && params.EXPORT_IOS_IPA } }
            steps { script { COMMON_PIPELINE_SCRIPT.Ipa() } }
        }

        stage('包包下载') {
            when { expression { return true && env.TEST_DEMO == 'false' } }
            options {
                timeout(time: 5, unit: 'MINUTES')
                retry(3)
            }
            steps { script { COMMON_PIPELINE_SCRIPT.SyncApk() } }
        }
        
        stage('amazon settings') {
            when { expression { return env.PLATFORM == 'Android' && params.IS_AMAZON == true } } 
            steps { script { COMMON_PIPELINE_SCRIPT.ApplyAmazonSettings() } }
        }
        stage('amazon export') {
            when { expression { return env.PLATFORM == 'Android' && params.IS_AMAZON == true } } 
            steps { script { COMMON_PIPELINE_SCRIPT.AmazonExport() } }
        }

        stage('Monitor') {
            when { expression { return env.DEBUG == 'false' } }
            steps { script { COMMON_PIPELINE_SCRIPT.Monitor() } }
        }

        stage('备份Release工程') {
            when { expression { return params.BACKUP_PROJECT == true && env.DEBUG == 'false' } }
            steps { script { COMMON_PIPELINE_SCRIPT.Backup() } }
        }
    }

    post {
        always {
            echo '====++++always++++===='
        }
        success {
            dingtalk(
                robot: '${BAOBAO_ID}',
                type: 'MARKDOWN',
                title: '${JOB_NAME} 成功',
                text: [
                    '# ${JOB_NAME} <font color=#00dd00>成功</font>',
                    '---',
                    '- commit id: ${GIT_COMMIT_SHORT}',
                    '- commit msg: ${GIT_COMMIT_MSG}',
                    '- [包包下载](dtmd://dingtalkclient/sendMessage?content=${APK_DOWNLOAD_PATH})',
                ]
            )
        }
        failure {
            dingtalk(
                robot: '${BAOBAO_ID}',
                type: 'MARKDOWN',
                title: '${JOB_NAME} 失败',
                text: [
                    '# ${JOB_NAME} <font color=#dd0000>失败</font>',
                    '---',
                    '- commit id: ${GIT_COMMIT_SHORT}',
                    '- commit msg: ${GIT_COMMIT_MSG}',
                    '- [控制台](https://jenkins.dragonplus.vip/job/${jobName}/${buildNum}/console)',
                ]
            )
        }
    }
}
