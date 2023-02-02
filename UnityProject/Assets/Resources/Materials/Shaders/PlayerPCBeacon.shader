Shader "Unlit/PlayerPCBeacon" {
    Properties {
        _Color ("Color", color) = (1, 1, 1, 1)
    }
    SubShader {
        Tags { "RenderType"="Transparent"
        "Queue"="Transparent" }

        Pass {
            
            //Cull Back
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
            };

            struct v2f {
                float2 uv : TEXCOORD0;
                float3 normal : TEXCOORD1;
                float4 vertex : SV_POSITION;
            };
            
            float4 _Color;

            v2f vert (appdata v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.normal = v.normal;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target {
                
                float4 col = float4(_Color.xyz, 1 - i.uv.y);
                
                return col * (abs(i.normal.y) < 0.999);
            }
            ENDCG
        }
    }
}
