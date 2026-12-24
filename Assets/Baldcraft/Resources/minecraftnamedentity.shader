Shader "Minecraft/Named Entity"
{
	Properties
	{
		_MainTex ("Texture", 2D) = "white" {}
		_Overlay ("Type overlay", 2D) = "black" {}
		_UseOverlay ("Use overlay", Float) = 0
		_Color ("Color", Color) = (1,1,1,1)
		_VertexTint ("Sprite color", Float) = 0
		_EntityLight ("Source model shade", Float) = 0
		_SrcBlend ("Source blend", Float) = 1
		_DstBlend ("Destination blend", Float) = 0
		_ZWrite ("Depth write", Float) = 1
		_NameCenter ("Rotation center", Vector) = (0,0,0,1)
		_NameAxis ("Rotation axis", Vector) = (0,0,1,0)
	}
	SubShader
	{
		Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" "IgnoreProjector"="True" }
		Blend [_SrcBlend] [_DstBlend]
		ZWrite [_ZWrite]
		Cull Off
		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
	sampler2D _MainTex;
	fixed4 _Color;
	sampler2D _Overlay;
	float _UseOverlay;
	float _VertexTint, _EntityLight;
	float4 _NameCenter, _NameAxis;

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
				// ekseni etrafinda 180 derece (bas asagi isim)
				float3 w = mul(unity_ObjectToWorld, v.vertex).xyz - _NameCenter.xyz; float3 a = normalize(_NameAxis.xyz); w = 2 * dot(w, a) * a - w + _NameCenter.xyz; o.pos = mul(UNITY_MATRIX_VP, float4(w, 1));
				o.uv = v.uv;
				o.color = v.color;
				o.color = lerp(fixed4(1,1,1,1), v.color, _VertexTint); float3 n = UnityObjectToWorldNormal(v.normal); n = 2 * dot(n, a) * a - n; o.color.rgb *= lerp(1.0, light(n), _EntityLight);
				return o;
			}
			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 c = tex2D(_MainTex, i.uv); fixed4 o = tex2D(_Overlay, i.uv); c = lerp(c, fixed4(o.rgb, max(c.a, o.a)), o.a * _UseOverlay); c *= _Color * i.color; clip(c.a - 0.1); return c;
			}
			ENDCG
		}
	}
}
