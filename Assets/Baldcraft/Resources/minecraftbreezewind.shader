Shader "Minecraft/BreezeWind"
{
	Properties
	{
		_MainTex ("Texture", 2D) = "white" {}
		_Overlay ("Type overlay", 2D) = "black" {}
		_UseOverlay ("Use overlay", Float) = 0
		_Color ("Color", Color) = (1,1,1,1)
	}
	SubShader
	{
		Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
		Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
		ZWrite Off
		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
	sampler2D _MainTex;
	float4 _MainTex_ST;
	fixed4 _Color;
	sampler2D _Overlay;
	float _UseOverlay;

			struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; float3 normal : NORMAL; fixed4 color : COLOR; };
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
	// Yaratiklar icin iki yonlu yumusak isik
	float light(float3 n)
	{
		n = normalize(n);
		return min(1.0, 0.4 + 0.6 * (max(0.0, dot(n, normalize(float3(0.2, 1.0, -0.7)))) + max(0.0, dot(n, normalize(float3(-0.2, 1.0, 0.7))))));
	}

			v2f vert(appdata v)
			{
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.uv, _MainTex);
				o.color = fixed4(light(UnityObjectToWorldNormal(v.normal)).xxx, 1);
				
				return o;
			}
			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 c = tex2D(_MainTex, i.uv); fixed4 o = tex2D(_Overlay, i.uv); c = lerp(c, fixed4(o.rgb, max(c.a, o.a)), o.a * _UseOverlay); c *= _Color; c.rgb *= i.color.rgb; clip(c.a - 0.004); return c;
			}
			ENDCG
		}
	}
}
