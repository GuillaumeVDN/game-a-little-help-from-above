Shader "Unlit/CheckpointFlag"
{
    Properties
    {
        _Color("Color", Color) = (255, 0, 0, 1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            // make fog work
            #pragma multi_compile_fog

            #include "UnityCG.cginc"

            float4 _Color;
            
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;

                //VR stuff
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                
                //fog
                UNITY_FOG_COORDS(5)
                
                //VR stuff
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            v2f vert (appdata v)
            {
                v2f o;

                //VR stuff
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                UNITY_TRANSFER_INSTANCE_ID(v, o);

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                
                //fog
                UNITY_TRANSFER_FOG(o,o.vertex);
                
                return o;
            }

            float4 frag (v2f i) : SV_Target
            {

                //VR stuff
                UNITY_SETUP_INSTANCE_ID(i);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                
                
                // apply fog
                UNITY_APPLY_FOG(i.fogCoord, finalLight);
                
                return _Color;
            }
            ENDCG
        }
    }
}
