Shader "MaxWell/MatCap"
{
    Properties
    {
        _MainTex ("MainTexture", 2D) = "white" {}
        _CapTex ("CapTexture", 2D) = "white" {}
    }
    
    SubShader
    {
        Tags 
        { 
            "RenderType"="Opaque" 
            "RenderPipeline" = "UniversalPipeline"
        }
        LOD 300

        Pass
        {
            Tags
            {
                "LightMode" = "UniversalForward"
            }
            
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
           
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            //#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/color.hlsl"
            //#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/GlobalSamplers.hlsl"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal:NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float2 capUV : TEXCOORD1;
                float4 vertex : SV_POSITION;
            };

            CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_ST;
            float4 _CapTex_ST;
            CBUFFER_END

            TEXTURE2D(_MainTex);       SAMPLER(sampler_MainTex);
            TEXTURE2D(_CapTex);       SAMPLER(sampler_CapTex);


            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = TransformObjectToHClip(v.vertex.xyz);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                const float3 worldPos = TransformObjectToWorld(v.vertex.xyz);
                float3 e = normalize(TransformWorldToView(worldPos));
                float3 n = mul(UNITY_MATRIX_IT_MV, v.normal);//TransformWorldToViewNormal(TransformObjectToWorldNormal(v.normal), true);             
                float3 r = normalize(reflect(n,e));
                //float3 targetN = normalize(r + float3(0,0,1));//viewspace的球面法线
                //o.capUV = targetN.xy * 0.5 + 0.5;    
                float m = 2 * sqrt(pow(r.x, 2) + pow(r.y, 2) + pow((r.z + 1),2));
                o.capUV = r.xy/m + 0.5;              
                return o;
            }

            half4 frag (v2f i) : SV_Target
            {            
                half4 baseColor = SAMPLE_TEXTURE2D_X(_MainTex, sampler_MainTex, i.uv);
                half4 capColor = SAMPLE_TEXTURE2D_X(_CapTex, sampler_CapTex, i.capUV);
                half4 col = half4(baseColor.xyz * capColor.xyz * 1, baseColor.a);
                return col;
                return half4(1,0,0,1);
            }
            ENDHLSL
        }
    }
}
