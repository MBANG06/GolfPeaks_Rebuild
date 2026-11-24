Shader "GolfCards/Block"
{
	Properties
	{
		_TopColorLow ("Top Color Low", Color) = (0.7,0.7,0.43,1)
		_TopColorHigh ("Top Color High", Color) = (0.8,0.8,0.5,1)
		_SideColor ("Side Color", Color) = (0.3,0.3,0.15,1)
		_FogColor ("Fog Color", Color) = (0.74,0.92,0.87,1)
		_FogStart ("Fog Start", Float) = 0
		_FogFade ("Fog Fade", Float) = 1
	}

	SubShader
	{
		Tags { "IgnoreProjector"="True" "RenderType"="Opaque" }

		Pass
		{
			Cull Back
			Lighting Off
			ZWrite On
			ZTest LEqual
			Blend SrcAlpha OneMinusSrcAlpha

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 2.0
			#include "UnityCG.cginc"

			struct appdata
			{
				float4 vertex : POSITION;
				fixed4 color : COLOR;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct v2f
			{
				float4 pos : SV_POSITION;
				fixed4 color : COLOR;
				float4 worldPos : TEXCOORD0;
				UNITY_VERTEX_OUTPUT_STEREO
			};

			fixed4 _TopColorLow;
			fixed4 _TopColorHigh;
			fixed4 _SideColor;
			fixed4 _FogColor;
			float _FogStart;
			float _FogFade;

			v2f vert(appdata v)
			{
				v2f o;
				UNITY_SETUP_INSTANCE_ID(v);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
				o.pos = UnityObjectToClipPos(v.vertex);
				o.worldPos = mul(unity_ObjectToWorld, v.vertex);
				o.color = v.color;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 topGrad = lerp(_TopColorLow, _TopColorHigh, i.worldPos.y * 0.5);
				fixed4 topTerm = lerp(fixed4(1.0, 1.0, 1.0, 1.0), topGrad, i.color.r);
				fixed sideMask = saturate(i.color.g * 50.0);
				fixed4 sideTerm = lerp(fixed4(1.0, 1.0, 1.0, 1.0), _SideColor, sideMask);
				fixed4 baseCol = topTerm * sideTerm;
				float fogFactor = smoothstep(0.0, 1.0, (i.worldPos.y - _FogStart) / _FogFade);
				return lerp(_FogColor, baseCol, fogFactor);
			}
			ENDCG
		}
	}
}
