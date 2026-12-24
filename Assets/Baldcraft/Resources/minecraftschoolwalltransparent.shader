Shader "Minecraft/SchoolWallPriorityTransparent"
{
	Properties
	{
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_Color ("Main Color", Color) = (1,1,1,1)
	}
	SubShader
	{
		Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
		Offset -1, -1
		CGPROGRAM
		#pragma surface surf Lambert alpha:blend
		sampler2D _MainTex;
		fixed4 _Color;
		struct Input { float2 uv_MainTex; };
		void surf(Input IN, inout SurfaceOutput o)
		{
			fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
			o.Albedo = c.rgb;
			o.Alpha = c.a;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
