// Made with Amplify Shader Editor
// Available at the Unity Asset Store - http://u3d.as/y3X 
Shader "Custom Curved World/Colour"
{
	Properties
	{
		_Color("Colour", Color) = (1,1,1,1)
		[HideInInspector] __dirty( "", Int ) = 1
	}

	SubShader
	{
		Tags{ "RenderType" = "Opaque"  "Queue" = "Geometry+0" }
		Cull Back
		CGPROGRAM
		#pragma target 3.0
		#include "Assets/VacuumShaders/Curved World/Shaders/cginc/CurvedWorld_Base.cginc"
		#pragma exclude_renderers xbox360 xboxone ps4 psp2 n3ds wiiu 
		#pragma surface surf Standard keepalpha addshadow fullforwardshadows exclude_path:deferred vertex:vertexDataFunc 
		struct Input
		{
			half filler;
		};

		uniform float4 _Color;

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
			o.Albedo = _Color.rgb;
			o.Alpha = 1;
		}

		ENDCG
	}
	Fallback "No World Bend/Terrain"
	CustomEditor "ASEMaterialInspector"
}
/*ASEBEGIN
Version=16500
1927;1;1906;1011;1832.917;605.6105;1.538402;True;True
Node;AmplifyShaderEditor.FunctionNode;104;-839.7846,397.6988;Float;False;WorldBendVertexFunction;1;;52;22a56d3b715744a07a23494b5bfcb5f4;0;0;2;FLOAT4;0;FLOAT4;31
Node;AmplifyShaderEditor.FunctionNode;148;-505.885,514.2185;Float;False;WorldBendVertexFunction 1;-1;;73;7615b2532a78c4ad78c84ddb7e044a91;0;0;2;FLOAT4;0;FLOAT3;74
Node;AmplifyShaderEditor.ColorNode;1;-847.6965,48.42193;Float;False;Property;_Color;Colour;0;0;Create;False;0;0;False;0;1,1,1,1;0.4114071,0.6698113,0.2780349,1;True;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.StandardSurfaceOutputNode;0;25.35352,99.3875;Float;False;True;2;Float;ASEMaterialInspector;0;0;Standard;Custom Curved World/Colour;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;Back;0;False;-1;0;False;-1;False;0;False;-1;0;False;-1;False;0;Opaque;0.5;True;True;0;False;Opaque;;Geometry;ForwardOnly;True;True;True;True;True;True;True;False;False;False;False;False;False;True;True;True;True;0;False;-1;False;0;False;-1;255;False;-1;255;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;False;2;15;10;25;False;0.5;True;0;0;False;-1;0;False;-1;0;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;0;0,0,0,0;VertexOffset;True;False;Cylindrical;False;Relative;0;No World Bend/Terrain;-1;-1;-1;-1;0;False;0;0;False;-1;-1;0;False;-1;1;Include;Assets/VacuumShaders/Curved World/Shaders/cginc/CurvedWorld_Base.cginc;False;;0;0;False;0.1;False;-1;0;False;-1;16;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT3;0,0,0;False;3;FLOAT;0;False;4;FLOAT;0;False;5;FLOAT;0;False;6;FLOAT3;0,0,0;False;7;FLOAT3;0,0,0;False;8;FLOAT;0;False;9;FLOAT;0;False;10;FLOAT;0;False;13;FLOAT3;0,0,0;False;11;FLOAT3;0,0,0;False;12;FLOAT3;0,0,0;False;14;FLOAT4;0,0,0,0;False;15;FLOAT3;0,0,0;False;0
WireConnection;0;0;1;0
WireConnection;0;11;148;0
WireConnection;0;12;148;74
ASEEND*/
//CHKSM=0956EE6D75F9A0268B478DC45FE8C01D91829181