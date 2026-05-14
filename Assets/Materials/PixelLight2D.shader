/// <summary>
/// 像素风光照着色器
/// 基于"核心体验设计文档"的三层光照系统：
/// 1. 环境光层 - 全局色调
/// 2. 局部光源层 - 火把、灯笼等点光源
/// 3. 角色边缘光层 - 轮廓高光
/// </summary>

Shader "PixelAdventure/PixelLight2D"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        
        // 环境光层
        _AmbientColor ("环境光色", Color) = (0.545, 0.451, 0.333, 1)
        _AmbientIntensity ("环境光强度", Range(0, 2)) = 0.6
        
        // 局部光源层
        _LightPos ("光源位置", Vector) = (0, 0, 0, 0)
        _LightColor ("光源颜色", Color) = (1, 0.85, 0.5, 1)
        _LightRadius ("光源半径", Float) = 5.0
        _LightIntensity ("光源强度", Range(0, 3)) = 1.5
        
        // 边缘光层
        _RimColor ("边缘光色", Color) = (0.4, 0.6, 0.8, 1)
        _RimPower ("边缘光强度", Range(0, 5)) = 2.0
        _RimEnabled ("启用边缘光", Float) = 0
        
        // 像素完美
        _PixelSnap ("Pixel Snap", Float) = 1
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ PIXELSNAP_ON
            #pragma multi_compile _ ETC1_EXTERNAL_ALPHA
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
                float2 worldPos : TEXCOORD1;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            
            // 环境光
            fixed4 _AmbientColor;
            float _AmbientIntensity;
            
            // 局部光源
            float4 _LightPos;
            fixed4 _LightColor;
            float _LightRadius;
            float _LightIntensity;
            
            // 边缘光
            fixed4 _RimColor;
            float _RimPower;
            float _RimEnabled;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color * _Color;
                
                // 世界坐标
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xy;
                
                #ifdef PIXELSNAP_ON
                o.vertex = UnityPixelSnap(o.vertex);
                #endif

                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                col *= i.color;
                
                // 1. 环境光层
                fixed3 ambient = _AmbientColor.rgb * _AmbientIntensity;
                col.rgb *= ambient;
                
                // 2. 局部光源层 - 距离衰减的点光源
                float dist = distance(i.worldPos, _LightPos.xy);
                float attenuation = 1.0 - saturate(dist / _LightRadius);
                attenuation = attenuation * attenuation; // 二次衰减，更自然
                fixed3 localLight = _LightColor.rgb * attenuation * _LightIntensity;
                col.rgb += localLight * col.a;
                
                // 3. 角色边缘光层
                if (_RimEnabled > 0.5)
                {
                    // 使用alpha边缘检测模拟rim light
                    float alpha = col.a;
                    float rimFactor = pow(1.0 - alpha, _RimPower);
                    col.rgb += _RimColor.rgb * rimFactor * 0.5;
                }
                
                col.rgb = saturate(col.rgb);
                col.a *= tex2D(_MainTex, i.uv).a;
                
                return col;
            }
            ENDCG
        }
    }
    Fallback "Sprites/Default"
}
