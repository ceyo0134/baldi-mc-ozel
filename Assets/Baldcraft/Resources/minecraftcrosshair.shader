Shader "Minecraft/CrosshairInvert"
{
	Properties
	{
		_MainTex ("Texture", 2D) = "white" {}
	}
	SubShader
	{
		Tags { "Queue"="Overlay" "RenderType"="Transparent" "IgnoreProjector"="True" }
		Blend OneMinusDstColor OneMinusSrcAlpha
		ColorMask RGB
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
				fixed a = tex2D(_MainTex, i.uv).a * i.color.a; return fixed4(a, a, a, a);
			}
			ENDCG
		}
	}
}
