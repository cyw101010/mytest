Shader "MaxWell/StencilOutline"
{
    Properties
    {
        _EdgeColor("Edge Color", Color) = (1, 1, 1, 1)
        _EdgeWidth("Edge Width", Float) = 0.1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque"}

       
        Pass
        {
            //Tags {"LightMode"="UniversalForward"}
            Tags {"LightMode" = "SRPDefaultUnlit"}
            
             Stencil //模板测试设置
            {
                Ref 1
                Comp Always
                Pass Replace
            }
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float3 worldNormal  : TEXCOORD0;
            };
            
            
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3 worldNormal = normalize(i.worldNormal);
                float3 worldLight = normalize(_WorldSpaceLightPos0.xyz);
                float lambert = max(dot(worldNormal, worldLight), 0.0);
                float3 ambient = UNITY_LIGHTMODEL_AMBIENT.xyz;
                return float4(lambert + ambient, 1);
            }
            ENDCG
        }
        
        Pass
        {
            Tags { "LightMode"="UniversalForward" }

             Stencil //模板测试设置
            {
                Ref 1
                Comp NotEqual
            }
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 vertex  : SV_POSITION;
                float4 color : TEXCOORD1;
            };

            float _EdgeWidth;
            float4 _EdgeColor;

            inline float3 ObjSpaceViewDirEx( in float4 v )
            {
                float3 objSpaceCameraPos = mul(unity_WorldToObject, float4(_WorldSpaceCameraPos.xyz, 1)).xyz;
                return objSpaceCameraPos - v.xyz;
            }

            v2f vert (appdata v)
            {
                v2f o;
                
                // float4 pos = mul(UNITY_MATRIX_MV, v.vertex); //计算观察空间坐标
                // float3 normal = mul((float3x3)UNITY_MATRIX_IT_MV, v.normal); //法线转到观察空间
                // normal.z = -0.5; //trick：手动把法线z分量设为负值（其实是View空间的z正方向）
                // //尽可能避免背面扩张后的顶点挡住正面的面片
                // pos = pos + float4(normalize(normal), 0) * _EdgeWidth; //观察空间下，进行法线外扩
                // o.vertex = mul(UNITY_MATRIX_P, pos); //变换到裁切空间

                float4 pos = UnityObjectToClipPos(v.vertex);
                float3 viewNormal = mul((float3x3)UNITY_MATRIX_IT_MV, v.normal.xyz);
                float3 ndcNormal = normalize(mul((float3x3)UNITY_MATRIX_P, viewNormal)) * pos.w;//将法线变换到NDC空间
                float aspect = _ScreenParams.y / _ScreenParams.x; //计算屏幕长宽比,_ScreenParams为unity内置变量
                ndcNormal.x *= aspect; //进行等比缩放
                pos.xy += 0.2 * _EdgeWidth * ndcNormal.xy;
                o.vertex = pos;
              
                // o.vertex = v.vertex + normalize(float4(v.normal, 0)) * _EdgeWidth;
                // o.vertex = UnityObjectToClipPos(o.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                return  half4(1,0,0,1);
            }
            
            ENDCG
        }
    }
}
