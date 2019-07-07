// Made with Amplify Shader Editor
// Available at the Unity Asset Store - http://u3d.as/y3X 
Shader "Custom Curved World/Hex Tile Water"
{
	Properties
	{
		_Color("Colour", Color) = (1,1,1,1)
		_Color0("RockColour", Color) = (1,1,1,1)
		_TerrainTex("TerrainTex", 2D) = "white" {}
		_Scale("Scale", Float) = 0
		_LerpColourTexture("LerpColourTexture", Range( 0 , 1)) = 0
		_Speed("Speed", Vector) = (0.01,0,0,0)
		[HideInInspector] _texcoord( "", 2D ) = "white" {}
		[HideInInspector] __dirty( "", Int ) = 1
	}

	SubShader
	{
		Tags{ "RenderType" = "Opaque"  "Queue" = "Geometry+0" }
		Cull Back
		CGPROGRAM
		#include "UnityShaderVariables.cginc"
		#pragma target 3.0
		#include "Assets/VacuumShaders/Curved World/Shaders/cginc/CurvedWorld_Base.cginc"
		#pragma exclude_renderers xbox360 xboxone ps4 psp2 n3ds wiiu 
		#pragma surface surf Standard keepalpha addshadow fullforwardshadows exclude_path:deferred vertex:vertexDataFunc 
		struct Input
		{
			float2 uv_texcoord;
			float3 worldPos;
		};

		uniform float4 _Color;
		uniform sampler2D _TerrainTex;
		uniform float _Scale;
		uniform float2 _Speed;
		uniform float _LerpColourTexture;
		uniform float4 _Color0;

		void vertexDataFunc( inout appdata_full v, out Input o )
		{
			UNITY_INITIALIZE_OUTPUT( Input, o );
			float localCurveWorldPosAndNormal70_g73 = ( 0.0 );
			float4 vertexOut70_g73 = float4( 0,0,0,0 );
			float3 normalOut70_g73 = float3( 0,0,0 );
			V_CW_TransformPointAndNormal(v.vertex, v.normal, v.tangent);
			normalOut70_g73 = v.normal;
			v.vertex.xyz += vertexOut70_g73.xyz;
			v.normal = normalOut70_g73;
		}

		void surf( Input i , inout SurfaceOutputStandard o )
		{
			float3 ase_worldPos = i.worldPos;
			float4 appendResult153 = (float4(ase_worldPos.x , ase_worldPos.z , 0.0 , 0.0));
			float4 lerpResult159 = lerp( _Color , tex2D( _TerrainTex, ( ( appendResult153 * _Scale ) + float4( ( _Speed * _Time.y ), 0.0 , 0.0 ) ).xy ) , _LerpColourTexture);
			o.Albedo = (( i.uv_texcoord.y > 0.6 ) ? lerpResult159 :  (( i.uv_texcoord.y > 0.4 ) ? _Color :  _Color0 ) ).rgb;
			o.Alpha = 1;
		}

		ENDCG
	}
	Fallback "No World Bend/Terrain"
	CustomEditor "ASEMaterialInspector"
}
/*ASEBEGIN
Version=16500
6;0.4;1524;797;1875.15;116.5855;1.606609;True;True
Node;AmplifyShaderEditor.WorldPosInputsNode;154;-1502.887,403.7835;Float;False;0;4;FLOAT3;0;FLOAT;1;FLOAT;2;FLOAT;3
Node;AmplifyShaderEditor.SimpleTimeNode;170;-1227.686,794.3618;Float;False;1;0;FLOAT;1;False;1;FLOAT;0
Node;AmplifyShaderEditor.Vector2Node;168;-1226.08,672.2595;Float;False;Property;_Speed;Speed;5;0;Create;True;0;0;False;0;0.01,0;0,0;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.RangedFloatNode;156;-1272.126,556.0855;Float;False;Property;_Scale;Scale;3;0;Create;True;0;0;False;0;0;0.1;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.DynamicAppendNode;153;-1279.819,403.7836;Float;False;FLOAT4;4;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;3;FLOAT;0;False;1;FLOAT4;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;157;-1076.75,411.4757;Float;False;2;2;0;FLOAT4;0,0,0,0;False;1;FLOAT;0;False;1;FLOAT4;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;169;-1038.106,681.899;Float;False;2;2;0;FLOAT2;0,0;False;1;FLOAT;0;False;1;FLOAT2;0
Node;AmplifyShaderEditor.TexturePropertyNode;150;-1006.812,197.6584;Float;True;Property;_TerrainTex;TerrainTex;2;0;Create;True;0;0;False;0;None;5ed173736ba749f489ab48996343b098;False;white;Auto;Texture2D;0;1;SAMPLER2D;0
Node;AmplifyShaderEditor.SimpleAddOpNode;171;-864.5923,465.0069;Float;False;2;2;0;FLOAT4;0,0,0,0;False;1;FLOAT2;0,0;False;1;FLOAT4;0
Node;AmplifyShaderEditor.RangedFloatNode;166;-39.14547,460.7272;Float;False;Constant;_Float1;Float 1;4;0;Create;True;0;0;False;0;0.4;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.TextureCoordinatesNode;161;-108.1868,74.99561;Float;False;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.ColorNode;1;-644.6274,89.95879;Float;False;Property;_Color;Colour;0;0;Create;False;0;0;False;0;1,1,1,1;0.1852866,0.3867925,0.08210219,1;True;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.ColorNode;167;-63.16002,603.3129;Float;False;Property;_Color0;RockColour;1;0;Create;False;0;0;False;0;1,1,1,1;0.1886792,0.1886792,0.1886792,1;True;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.RangedFloatNode;160;-567.2809,506.8565;Float;False;Property;_LerpColourTexture;LerpColourTexture;4;0;Create;True;0;0;False;0;0;0.4507365;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.SamplerNode;151;-706.8232,300.7314;Float;True;Property;_TextureSample0;Texture Sample 0;2;0;Create;True;0;0;False;0;None;None;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;6;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.TFHCCompareGreater;165;327.0743,435.212;Float;True;4;0;FLOAT;0;False;1;FLOAT;0;False;2;COLOR;0,0,0,0;False;3;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.LerpOp;159;-251.9085,319.1715;Float;False;3;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;2;FLOAT;0;False;1;COLOR;0
Node;AmplifyShaderEditor.RangedFloatNode;164;-40.64593,240.0944;Float;False;Constant;_Float0;Float 0;4;0;Create;True;0;0;False;0;0.6;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.TFHCCompareGreater;163;637.761,265.6098;Float;True;4;0;FLOAT;0;False;1;FLOAT;0;False;2;COLOR;0,0,0,0;False;3;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.FunctionNode;148;674.7597,529.8266;Float;False;WorldBendVertexFunction 1;-1;;73;7615b2532a78c4ad78c84ddb7e044a91;0;0;2;FLOAT4;0;FLOAT3;74
Node;AmplifyShaderEditor.StandardSurfaceOutputNode;0;1062.625,258.0696;Float;False;True;2;Float;ASEMaterialInspector;0;0;Standard;Custom Curved World/Hex Tile Water;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;Back;0;False;-1;0;False;-1;False;0;False;-1;0;False;-1;False;0;Opaque;0.5;True;True;0;False;Opaque;;Geometry;ForwardOnly;True;True;True;True;True;True;True;False;False;False;False;False;False;True;True;True;True;0;False;-1;False;0;False;-1;255;False;-1;255;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;False;2;15;10;25;False;0.5;True;0;0;False;-1;0;False;-1;0;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;0;0,0,0,0;VertexOffset;True;False;Cylindrical;False;Relative;0;No World Bend/Terrain;-1;-1;-1;-1;0;False;0;0;False;-1;-1;0;False;-1;1;Include;Assets/VacuumShaders/Curved World/Shaders/cginc/CurvedWorld_Base.cginc;False;;0;0;False;0.1;False;-1;0;False;-1;16;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT3;0,0,0;False;3;FLOAT;0;False;4;FLOAT;0;False;5;FLOAT;0;False;6;FLOAT3;0,0,0;False;7;FLOAT3;0,0,0;False;8;FLOAT;0;False;9;FLOAT;0;False;10;FLOAT;0;False;13;FLOAT3;0,0,0;False;11;FLOAT3;0,0,0;False;12;FLOAT3;0,0,0;False;14;FLOAT4;0,0,0,0;False;15;FLOAT3;0,0,0;False;0
WireConnection;153;0;154;1
WireConnection;153;1;154;3
WireConnection;157;0;153;0
WireConnection;157;1;156;0
WireConnection;169;0;168;0
WireConnection;169;1;170;0
WireConnection;171;0;157;0
WireConnection;171;1;169;0
WireConnection;151;0;150;0
WireConnection;151;1;171;0
WireConnection;165;0;161;2
WireConnection;165;1;166;0
WireConnection;165;2;1;0
WireConnection;165;3;167;0
WireConnection;159;0;1;0
WireConnection;159;1;151;0
WireConnection;159;2;160;0
WireConnection;163;0;161;2
WireConnection;163;1;164;0
WireConnection;163;2;159;0
WireConnection;163;3;165;0
WireConnection;0;0;163;0
WireConnection;0;11;148;0
WireConnection;0;12;148;74
ASEEND*/
//CHKSM=37A591C0297709E2A1A17EB8004E94EA655F0E39