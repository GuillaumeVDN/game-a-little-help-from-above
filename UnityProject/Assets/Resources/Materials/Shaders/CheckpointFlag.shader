Shader "Unlit/CheckpointFlag"
{
    Properties
    {
        _Color("Color", Color) = (255, 0, 0, 1)
        _WindIntensity("Wind Intensity", float) = 0.02
        _Gloss ("Gloss", Range(0,1)) = 1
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
            #include "AutoLight.cginc"
            #include "Lighting.cginc"

            #define TAU 6.28

            float4 _Color;
            float _WindIntensity;
            float _Gloss;
            
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
                float3 tangent : TANGENT;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                UNITY_FOG_COORDS(5)
                float4 vertex : SV_POSITION;
                float3 normal : TEXCOORD1;
                float3 wPos : TEXCOORD2;
                LIGHTING_COORDS(3, 4)
            };

            v2f vert (appdata v)
            {
                v2f o;

                float frequency = 0.1;
                float animationSpeed = 5;
                
                //calculate vertex position
                float wave = cos( (v.vertex.x - _Time.y * frequency) * TAU * animationSpeed ) * _WindIntensity;
                //"attach" flag to pole using uv's
                wave *= v.uv.x;

                v.normal += float3(sin(TAU * animationSpeed * (_Time.y * frequency - v.vertex.x) + 4) * _WindIntensity * animationSpeed * TAU * 0.3, 0, 0);

                /*
                float dWave = sin(TAU * animationSpeed * (_Time.y * frequency - v.vertex.x)) * _WindIntensity * animationSpeed * TAU;

                float3 tangent = float3(v.vertex.x, 0, dWave);

                float3 newNormal = cross(float3(0, 1, 0), tangent);

                v.normal = newNormal;
                */
                
                /*
                float3 posPlusTangent = v.vertex + v.tangent * 0.01;
                posPlusTangent.y += cos( (posPlusTangent.x - _Time.y * frequency) * TAU * animationSpeed ) * _WindIntensity;

                float3 bitangent = cross(v.normal, v.tangent);
                float3 posPlusBitangent = v.vertex + bitangent * 0.01;
                posPlusBitangent.y += cos( (posPlusBitangent.x - _Time.y * frequency) * TAU * animationSpeed ) * _WindIntensity;

                float3 modifiedTangent = posPlusTangent - v.vertex.x;
                float3 modifiedBitangent = posPlusBitangent - v.vertex.x;

                float3 modifiedNormal = cross(modifiedTangent, modifiedBitangent);
                v.normal = normalize(modifiedNormal);
                */

                v.vertex.z += wave;
                
                o.uv = v.uv;

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.wPos = mul(unity_ObjectToWorld, v.vertex)
                TRANSFER_VERTEX_TO_FRAGMENT(o);
                
                UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }

            float4 frag (v2f i) : SV_Target
            {
                //return float4(i.normal.xxx, 1);
                //diffuse lighting
                float3 N = normalize(i.normal); //normalized surface normal
                float3 L = normalize(UnityWorldSpaceLightDir(i.wPos)); //light source position
                float attenuation = LIGHT_ATTENUATION(i);
                float3 lambert = saturate(dot(N, L));
                float3 diffuseLight = (lambert * attenuation) * _LightColor0.xyz;

                //specular lighting
    
                float3 V = normalize(_WorldSpaceCameraPos - i.wPos); //surface to camera direction vector
                float specularExponent = exp2(_Gloss * 11) + 2; //gloss remapping to avoid using high as fuck values like fucking 500, should be done somewhere else for optimizing, like somewhere in C#
                
                //Blinn-Phong specular lighting (slightly more realistic than Phong)
                float3 H = normalize(L + V); //"half-vector" light direction + surface to camera direction
                float3 blinnPhongSpecularLight = saturate(dot(H, N)) * (lambert > 0);

                blinnPhongSpecularLight = pow(blinnPhongSpecularLight, specularExponent) * _Gloss * attenuation;
                blinnPhongSpecularLight *= _LightColor0.xyz;

                float4 finalLight = float4(diffuseLight * _Color + blinnPhongSpecularLight, 1) + _Color * 0.1;
                
                // apply fog
                UNITY_APPLY_FOG(i.fogCoord, finalLight);
                return finalLight;
            }
            ENDCG
        }
    }
}
