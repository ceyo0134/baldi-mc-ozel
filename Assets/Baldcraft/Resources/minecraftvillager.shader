Shader "Minecraft/Villager"
{
	Properties
	{
		_MainTex ("Texture", 2D) = "white" {}
		_TypeTex ("Biome", 2D) = "black" {}
		_ProfessionTex ("Profession", 2D) = "black" {}
		_LevelTex ("Level", 2D) = "black" {}
		_UseType ("Type hat enabled", Float) = 1
		_Color ("Color", Color) = (1,1,1,1)
	}
	SubShader
	{
		Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" "IgnoreProjector"="True" }
		Cull Off
		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
	sampler2D _MainTex;
	fixed4 _Color;
	sampler2D _TypeTex, _ProfessionTex, _LevelTex;
	float _UseType;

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
				o.uv = v.uv;
				o.color = fixed4(light(UnityObjectToWorldNormal(v.normal)).xxx, 1);
				
				return o;
			}
			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 c = tex2D(_MainTex, i.uv);
				fixed4 t = tex2D(_TypeTex, i.uv); t.a *= _UseType; c = lerp(c, fixed4(t.rgb, 1), t.a);
				fixed4 p = tex2D(_ProfessionTex, i.uv); c = lerp(c, fixed4(p.rgb, 1), p.a);
				fixed4 l = tex2D(_LevelTex, i.uv); c = lerp(c, fixed4(l.rgb, 1), l.a);
				clip(c.a - 0.1); return fixed4(c.rgb * _Color.rgb * i.color.rgb, 1);
			}
			ENDCG
		}
	}
}
