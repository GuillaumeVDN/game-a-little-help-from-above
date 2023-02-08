Shader "Unlit/ForbiddenZone" {
    Properties {
        _HitPoint ("Hit Point", Vector) = (0, 0, 0, 0)
        _HitPoint2 ("Hit Point 2", Vector) = (0, 0, 0, 0)
        _ColorRadius ("Color Radius", float) = 1.0
        _ColorRadius2 ("Color Radius 2", float) = 1.0
        _Color ("Color", color) = (1, 1, 1, 1)
    }
    SubShader {
        Tags { "RenderType"="Transparent" 
            "Queue"="Transparent"}

        Pass {
            
            ZWrite Off
            Cull off
            Blend SrcAlpha OneMinusSrcAlpha
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            // make fog work
            //#pragma multi_compile_fog

            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f {
                float2 uv : TEXCOORD0;
                //UNITY_FOG_COORDS(1)
                float4 vertex : SV_POSITION;
                float dist : TEXCOORD1;
                float dist2 : TEXCOORD2;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            float4 _HitPoint;
            float4 _HitPoint2;
            float4 _Color;
            float _ColorRadius;
            float _ColorRadius2;

            v2f vert (appdata v) {
                v2f o;

                //VR stuff
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                UNITY_TRANSFER_INSTANCE_ID(v, o);
                
                float3 worldPos = mul(unity_ObjectToWorld, float4(v.vertex.xyz, 1.0)).xyz;
                o.dist = distance(_HitPoint.xyz, worldPos);
                o.dist2 = distance(_HitPoint2.xyz, worldPos);

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                //UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target {
                
                //VR stuff
                UNITY_SETUP_INSTANCE_ID(i);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                
                float4 col = float4(0, 0, 0, 0);
                float4 col2 = float4(0, 0, 0, 0);
                if(i.dist <= _ColorRadius) {
                    col = lerp(_Color, float4(_Color.xyz, 0), i.dist/_ColorRadius);
                }
                if(i.dist2 <= _ColorRadius2) {
                    col2 = lerp(_Color, float4(_Color.xyz, 0), i.dist2/_ColorRadius2);
                }
                // apply fog
                //UNITY_APPLY_FOG(i.fogCoord, col);
                return max(col, col2);
            }
            ENDCG
        }
    }
}
