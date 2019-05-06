// Made with Amplify Shader Editor
// Available at the Unity Asset Store - http://u3d.as/y3X 
Shader "World Bend/Alien Eye"
{
	Properties
	{
		_Colour("Colour", Color) = (1,1,1,1)
		[HideInInspector] __dirty( "", Int ) = 1
	}

	SubShader
	{
		Tags{ "RenderType" = "Opaque"  "Queue" = "Geometry+0" }
		Cull Back
		CGPROGRAM
		#include "UnityShaderVariables.cginc"
		#pragma target 3.0
		#pragma surface surf Standard keepalpha addshadow fullforwardshadows vertex:vertexDataFunc 
		struct Input
		{
			float3 worldPos;
		};

		uniform float WorldBendAmount;
		uniform float WorldBendCamZOffset;
		uniform float4 _Colour;

		void vertexDataFunc( inout appdata_full v, out Input o )
		{
			UNITY_INITIALIZE_OUTPUT( Input, o );
			float3 ase_worldPos = mul( unity_ObjectToWorld, v.vertex );
			float3 ase_worldViewDir = normalize( UnityWorldSpaceViewDir( ase_worldPos ) );
			float4 appendResult67_g35 = (float4(ase_worldViewDir.x , 0.0 , ase_worldViewDir.z , 0.0));
			float4 normalizeResult68_g35 = normalize( appendResult67_g35 );
			float4 break57_g35 = ( float4( _WorldSpaceCameraPos , 0.0 ) + ( normalizeResult68_g35 * WorldBendCamZOffset ) );
			float4 appendResult3_g35 = (float4(break57_g35.x , 0.0 , break57_g35.z , 0.0));
			float4 appendResult4_g35 = (float4(ase_worldPos.x , 0.0 , ase_worldPos.z , 0.0));
			float temp_output_49_0_g35 = distance( appendResult3_g35 , appendResult4_g35 );
			float temp_output_54_0_g35 = ( ( WorldBendAmount * ( break57_g35.y - ase_worldPos.y ) ) * ( temp_output_49_0_g35 * temp_output_49_0_g35 ) );
			float3 appendResult8_g35 = (float3(0.0 , temp_output_54_0_g35 , 0.0));
			float4 transform37_g35 = mul(unity_WorldToObject,float4( appendResult8_g35 , 0.0 ));
			v.vertex.xyz += transform37_g35.xyz;
			float4 normalizeResult44_g35 = normalize( ( appendResult4_g35 - appendResult3_g35 ) );
			float4 transform38_g35 = mul(unity_WorldToObject,( temp_output_54_0_g35 * normalizeResult44_g35 ));
			float3 ase_vertexNormal = v.normal.xyz;
			float4 normalizeResult42_g35 = normalize( ( transform38_g35 + float4( ase_vertexNormal , 0.0 ) ) );
			v.normal = normalizeResult42_g35.xyz;
		}

		void surf( Input i , inout SurfaceOutputStandard o )
		{
			o.Albedo = _Colour.rgb;
			o.Alpha = 1;
		}

		ENDCG
	}
	Fallback "No World Bend/Alien Eye"
	CustomEditor "ASEMaterialInspector"
}
/*ASEBEGIN
Version=16500
0;22;1440;857;1615.753;519.3658;1.832778;True;True
Node;AmplifyShaderEditor.FunctionNode;104;-504.413,391.5452;Float;False;WorldBendVertexFunction;4;;35;22a56d3b715744a07a23494b5bfcb5f4;0;0;2;FLOAT4;0;FLOAT4;31
Node;AmplifyShaderEditor.FunctionNode;115;-505.885,514.2185;Float;False;WorldBendVertexFunction 1;1;;46;7615b2532a78c4ad78c84ddb7e044a91;0;0;2;FLOAT4;0;FLOAT4;31
Node;AmplifyShaderEditor.ColorNode;1;-408.4636,109.7622;Float;False;Property;_Colour;Colour;0;0;Create;True;0;0;False;0;1,1,1,1;1,1,1,1;True;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.StandardSurfaceOutputNode;0;25.35352,99.3875;Float;False;True;2;Float;ASEMaterialInspector;0;0;Standard;World Bend/Alien Eye;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;Back;0;False;-1;0;False;-1;False;0;False;-1;0;False;-1;False;0;Opaque;0.5;True;True;0;False;Opaque;;Geometry;All;True;True;True;True;True;True;True;True;True;True;True;True;True;True;True;True;True;0;False;-1;False;0;False;-1;255;False;-1;255;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;False;2;15;10;25;False;0.5;True;0;0;False;-1;0;False;-1;0;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;0;0,0,0,0;VertexOffset;True;False;Cylindrical;False;Relative;0;No World Bend/Alien Eye;-1;-1;-1;-1;0;False;0;0;False;-1;-1;0;False;-1;0;0;0;False;0.1;False;-1;0;False;-1;16;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT3;0,0,0;False;3;FLOAT;0;False;4;FLOAT;0;False;5;FLOAT;0;False;6;FLOAT3;0,0,0;False;7;FLOAT3;0,0,0;False;8;FLOAT;0;False;9;FLOAT;0;False;10;FLOAT;0;False;13;FLOAT3;0,0,0;False;11;FLOAT3;0,0,0;False;12;FLOAT3;0,0,0;False;14;FLOAT4;0,0,0,0;False;15;FLOAT3;0,0,0;False;0
WireConnection;0;0;1;0
WireConnection;0;11;104;0
WireConnection;0;12;104;31
ASEEND*/
//CHKSM=1611B3F96203849E9694CBCF0EDD93834C7F98E9