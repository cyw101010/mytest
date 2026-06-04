Shader "MaxWell/SimpleFxaaTemp"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags 
        { 
            "RenderType"="Opaque" 
            "LightMode" = "UniversalForward"
        }
        LOD 100

        Pass
        {
            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/color.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/GlobalSamplers.hlsl"
            //#include "UnityCG.cginc"
            
            #pragma vertex vert
            #pragma fragment frag
            // make fog work
            #pragma multi_compile_fog

            

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;              
                float4 vertex : SV_POSITION;
            };

            TEXTURE2D_X(_MainTex);
            float4 _MainTex_ST;
            float4 _MainTex_TexelSize;

            #define FXAA_SPAN_MAX   (8.0)
            #define FXAA_REDUCE_MUL (1.0 / 8.0)
            #define FXAA_REDUCE_MIN (1.0 / 128.0)
            
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = TransformObjectToHClip(v.vertex.xyz);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                
                return o;
            }

            half3 FXAAFetch(float2 coords, float2 offset, TEXTURE2D_X(inputTexture))
            {
                float2 uv = coords + offset;
                return SAMPLE_TEXTURE2D_X(inputTexture, sampler_LinearClamp, uv).xyz;
            }

            half3 FXAALoad(int2 icoords, int2 id, float4 sourceSize, TEXTURE2D_X(inputTexture))
            {
                #if SHADER_API_GLES
                float2 uv = (icoords + id) * sourceSize.xy;
                return SAMPLE_TEXTURE2D_X(inputTexture, sampler_PointClamp, uv).xyz;
                #else
                return LOAD_TEXTURE2D_X(inputTexture, clamp(icoords + id, 0, sourceSize.zw - 1.0)).xyz;
                #endif
            }

            void frag (v2f i, out half4 outColor : SV_Target0)
            {
                // SAMPLE_TEXTURE2D_X(inputTexture, sampler_LinearClamp, uv).xyz;
                // // sample the texture
                half3 color = SAMPLE_TEXTURE2D_X(_MainTex, sampler_PointClamp, i.uv).xyz;
                int2 pos = i.uv * _MainTex_TexelSize.zw;
                half3 color_WN = FXAALoad(pos, int2(-1, -1), _MainTex_TexelSize, _MainTex);
                half3 color_EN = FXAALoad(pos, int2(1, -1), _MainTex_TexelSize, _MainTex);
                half3 color_WS = FXAALoad(pos, int2(-1, 1), _MainTex_TexelSize, _MainTex);
                half3 color_ES = FXAALoad(pos, int2(1, 1), _MainTex_TexelSize, _MainTex);
    
                // half3 color_WN = FXAAFetch(i.uv, _MainTex_TexelSize.zw * half2(-0.5, -0.5), _MainTex);
                // half3 color_EN = FXAAFetch(i.uv, _MainTex_TexelSize.zw * half2(0.5, -0.5), _MainTex);
                // half3 color_WS = FXAAFetch(i.uv, _MainTex_TexelSize.zw * half2(-0.5, 0.5), _MainTex);
                // half3 color_ES = FXAAFetch(i.uv, _MainTex_TexelSize.zw * half2(0.5, 0.5), _MainTex);

                color = saturate(color);
                color_WN = saturate(color_WN);
                color_EN = saturate(color_EN);
                color_WS = saturate(color_WS);
                color_ES = saturate(color_ES);

                half lum_M = Luminance(color);
                half lum_WN = Luminance(color_WN);
                half lum_EN = Luminance(color_EN);
                half lum_WS = Luminance(color_WS);
                half lum_ES = Luminance(color_ES);

                half2 dir;
                dir.x = (lum_WS + lum_ES) - (lum_WN + lum_EN);
                dir.y = (lum_WN + lum_WS) - (lum_EN + lum_ES);

                half lumaSum = lum_WN + lum_EN + lum_WS + lum_ES;
                float dirReduce = max(lumaSum * (0.25 * FXAA_REDUCE_MUL), FXAA_REDUCE_MIN);
                float rcpDirMin = rcp(min(abs(dir.x), abs(dir.y)) + dirReduce);

                dir = min((FXAA_SPAN_MAX).xx, max((-FXAA_SPAN_MAX).xx, dir * rcpDirMin)) * _MainTex_TexelSize.xy;

                half3 rgb03 = FXAAFetch(i.uv, dir * (0.0 / 3.0 - 0.5), _MainTex);
                half3 rgb13 = FXAAFetch(i.uv, dir * (1.0 / 3.0 - 0.5), _MainTex);
                half3 rgb23 = FXAAFetch(i.uv, dir * (2.0 / 3.0 - 0.5), _MainTex);
                half3 rgb33 = FXAAFetch(i.uv, dir * (3.0 / 3.0 - 0.5), _MainTex);

    
                rgb03 = saturate(rgb03);
                rgb13 = saturate(rgb13);
                rgb23 = saturate(rgb23);
                rgb33 = saturate(rgb33);
   

                half3 rgbA = 0.5 * (rgb13 + rgb23);
                half3 rgbB = rgbA * 0.5 + 0.25 * (rgb03 + rgb33);

                half lumaB = Luminance(rgbB);

                half lumaMin = Min3(lum_M, lum_WN, Min3(lum_EN, lum_WS, lum_ES));
                half lumaMax = Max3(lum_M, lum_WN, Max3(lum_EN, lum_WS, lum_ES));

                half3 rgb = ((lumaB < lumaMin) || (lumaB > lumaMax)) ? rgbA : rgbB;

                //dir = normalize(dir);              
                outColor = half4(rgb, 1);
                //outColor = half4(dir, 0, 1);
               
            }
            ENDHLSL
        }
    }
}
