Shader "Minecraft/First Person Composite"
{
	Properties
	{
		_MainTex ("Texture", 2D) = "black" {}
		_Gamma ("Brightness curve", Float) = 1
		_DarknessPulse ("Darkness pulse", Float) = 0
	}
	SubShader
	{
		Tags { "Queue"="Geometry" "RenderType"="Opaque" "IgnoreProjector"="True" }
		Blend One OneMinusSrcAlpha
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
	float _Gamma, _DarknessPulse;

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
				fixed4 c = tex2D(_MainTex, i.uv); fixed3 rgb = c.a > 0 ? c.rgb / c.a : c.rgb; rgb = pow(saturate(rgb), _Gamma) * (1 - saturate(_DarknessPulse)); return fixed4(rgb * c.a, c.a);
			}
			ENDCG
		}
	}
}
