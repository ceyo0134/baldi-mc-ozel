Shader "Minecraft/Darkness"
{
	Properties
	{
		_MainTex ("Texture", 2D) = "white" {}
	}
	SubShader
	{
		Tags { "Queue"="Geometry" "RenderType"="Opaque" "IgnoreProjector"="True" }
		ZTest Always
		ZWrite Off
		Cull Off
		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
	sampler2D _MainTex;
	sampler2D _CameraDepthNormalsTexture;
	float4 _Darkness, _ViewFrustum;
	fixed4 _FogColor;

			struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; float3 normal : NORMAL; fixed4 color : COLOR; };
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };

			v2f vert(appdata v)
			{
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.uv;
				o.color = v.color;
				
				return o;
			}
			fixed4 frag(v2f i) : SV_Target
			{
				float depth; float3 n; DecodeDepthNormal(tex2D(_CameraDepthNormalsTexture, i.uv), depth, n);
				float z = depth * _Darkness.w; float2 xy = (i.uv * 2 - 1) * _ViewFrustum.xy;
				float dist = z * length(float3(xy, 1));
				float fog = saturate((dist - _Darkness.y) / max(0.001, _Darkness.z - _Darkness.y));
				fixed4 c = tex2D(_MainTex, i.uv); c.rgb = lerp(c.rgb * (1 - saturate(_Darkness.x)), _FogColor.rgb, fog); return c;
			}
			ENDCG
		}
	}
}
