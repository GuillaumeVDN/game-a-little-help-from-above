Shader "Unlit/CheckpointFlag"
{
    Properties
    {
        _Color("Color", Color) = (255, 0, 0, 1)
        _WindIntensity("Wind Intensity", float) = 0.02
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

            #define TAU 6.28

            float4 _Color;
            float _WindIntensity;
            
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                UNITY_FOG_COORDS(1)
                float4 vertex : SV_POSITION;
            };

            v2f vert (appdata v)
            {
                v2f o;

                //calculate vertex position
                float wave = cos( (v.vertex.x - _Time.y * 0.1) * TAU * 5 ) * _WindIntensity;
                //"attach" flag to pole using uv's
                wave *= v.uv.x;
                v.vertex.z += wave;

                o.uv = v.uv;
                o.vertex = UnityObjectToClipPos(v.vertex);
                
                UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // apply fog
                UNITY_APPLY_FOG(i.fogCoord, _Color);
                return _Color;
            }
            ENDCG
        }
    }
}
