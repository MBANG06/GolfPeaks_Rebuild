Shader "GolfCards/Block" {
	Properties {
		_TopColorLow ("Top Color Low", Vector) = (0.7,0.7,0.43,1)
		_TopColorHigh ("Top Color High", Vector) = (0.8,0.8,0.5,1)
		_SideColor ("Side Color", Vector) = (0.3,0.3,0.15,1)
		_FogColor ("Fog Color", Vector) = (0.74,0.92,0.87,1)
		_FogStart ("Fog Start", Float) = 0
		_FogFade ("Fog Fade", Float) = 1
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType" = "Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
			};

			struct Vertex_Stage_Output
			{
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return float4(1.0, 1.0, 1.0, 1.0); // RGBA
			}

			ENDHLSL
		}
	}
}