Shader "MaxWell/Ripple" {
	Properties {
		_Color ("Color", Color) = (1,1,1,1)
		_MainTex ("Albedo (RGB)", 2D) = "white" {}
		_RippleTex("RippleTex", 2D) = "white" {}
		_RippleScale("RippleScale",Range(1,10)) =1

	}
	SubShader {
		Tags { 
			"RenderType"="Opaque"
			"RenderPipeline"="UniversalPipeline"
			"IgnoreProjector"="true"
		}
		
		LOD 100

		pass
		{
			Tags {
				"LightMode"="UniversalForward"
			}
			
			HLSLPROGRAM
			#pragma target 3.0
			#define PI 3.141592653

			  // Shader Stages
            #pragma vertex RippleVertex
            #pragma fragment RippleFragment
			
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
			

			sampler2D _MainTex;
			sampler2D _RippleTex;
			
			CBUFFER_START(UnityPerMaterial)
				float4 _MainTex_ST;
				float4 _RippleTex_ST;
				half4 _Color;
				float _RippleScale;
			CBUFFER_END
			
			struct AppData {
				float4 vertex:POSITION;
				half2 uv:TEXCOORD0;
				half2 uv1:TEXCOORD1;
				float3 normalOS:NORMAL;	
			    UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct V2f {
				float4 vertex:SV_POSITION;
				half2 uv:TEXCOORD0;
				half2 uv1:TEXCOORD1;
				float3 posWS:TEXCOORD2;
				half3 normalWS:TEXCOORD3;				
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			// struct MeshProperties {
			//  float4x4 mat;
			//  float4 color;
			//  };
			//  
			//  StructuredBuffer<MeshProperties> _Properties;

			//计算波纹的主函数
			float3 ComputeRipple(float2 uv, float t)
			{
				//波纹贴图采样，并把采样的高度值扩展到-1到1。
				float4 ripple = tex2D(_RippleTex, uv);
				ripple.yz = ripple.yz * 2.0 - 1.0;
				//获取波纹的时间,从A通道获取不同的波纹时间,
				float dropFrac = frac(ripple.a + t);
				//把时间限制在R通道内
				float timeFrac = dropFrac - 1.0 + ripple.x;
				//做淡出处理
				float dropFactor = 1-saturate( dropFrac);
				
				//计算最终的高度，用一个sin计算出随时间的振幅，修改一下值就知道什么效果了
				float final = dropFactor* sin(clamp(timeFrac * 9.0, 0.0, 4.0) * PI);
				return final;
				return float3(ripple.yz * final, 1.0);
			}

		
			V2f RippleVertex(AppData IN)
			{
				V2f output = (V2f)0;
				UNITY_SETUP_INSTANCE_ID(IN);
				UNITY_TRANSFER_INSTANCE_ID(IN, output);
				output.posWS = TransformObjectToWorld(IN.vertex);
				output.vertex = TransformObjectToHClip(IN.vertex);
				output.normalWS = TransformObjectToWorldNormal(IN.normalOS);
				output.uv = TRANSFORM_TEX(IN.uv, _MainTex);
				output.uv1 = TRANSFORM_TEX(IN.uv1, _RippleTex);
			
				return output;
			}

			void RippleFragment(V2f IN, out half4 outColor : SV_TARGET0)
			{
				//调用方法，获取高度。这里我懒得用一个新uv，索性直接用的主贴图UV
				float3 ripple = ComputeRipple(IN.uv1 / _RippleScale, _Time.y);
				outColor = half4(ripple.x, 0,0,1);
		
				IN.normalWS = normalize(ripple);
				half4 albedo = tex2D (_MainTex, IN.uv) * _Color;
			
				half3 theLightColor = _MainLightColor.rgb;;
				half3 finalColor = LightingLambert(theLightColor, half3(_MainLightPosition.xyz), IN.normalWS) * albedo.rgb;;
				outColor = half4(finalColor, albedo.a);
			}			
			ENDHLSL
		}
	}
	FallBack "Diffuse"
}
