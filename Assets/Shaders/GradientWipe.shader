// Made with Amplify Shader Editor
// Available at the Unity Asset Store - http://u3d.as/y3X 
Shader "Custom/GradientWipe"
{
	Properties
	{
		_Cutoff( "Mask Clip Value", Float ) = 0.5
		[HideInInspector]_MainTex("MainTex", 2D) = "white" {}
		_Value("Value", Range( 0 , 1)) = 0
		[Toggle]_Invert("Invert", Float) = 0
		[HideInInspector] _texcoord( "", 2D ) = "white" {}
		[HideInInspector] __dirty( "", Int ) = 1
	}

	SubShader
	{
		Tags{ "RenderType" = "TransparentCutout"  "Queue" = "Geometry+0" "IsEmissive" = "true"  }
		Cull Back
		CGPROGRAM
		#pragma target 3.0
		#pragma surface surf Unlit keepalpha addshadow fullforwardshadows 
		struct Input
		{
			float4 vertexColor : COLOR;
			float2 uv_texcoord;
		};

		uniform float _Invert;
		uniform sampler2D _MainTex;
		uniform float4 _MainTex_ST;
		uniform float _Value;
		uniform float _Cutoff = 0.5;

		inline half4 LightingUnlit( SurfaceOutput s, half3 lightDir, half atten )
		{
			return half4 ( 0, 0, 0, s.Alpha );
		}

		void surf( Input i , inout SurfaceOutput o )
		{
			o.Emission = i.vertexColor.rgb;
			o.Alpha = 1;
			float2 uv0_MainTex = i.uv_texcoord * _MainTex_ST.xy + _MainTex_ST.zw;
			int temp_output_4_0 = (( tex2D( _MainTex, uv0_MainTex ).r < _Value ) ? 0 :  1 );
			clip( (float)lerp(temp_output_4_0,( 1.0 - temp_output_4_0 ),_Invert) - _Cutoff );
		}

		ENDCG
	}
	Fallback "Diffuse"
	CustomEditor "ASEMaterialInspector"
}
/*ASEBEGIN
Version=16500
6;0.4;1524;797;603.6318;918.972;1.897163;True;True
Node;AmplifyShaderEditor.TexturePropertyNode;1;-460.7376,-159.3546;Float;True;Property;_MainTex;MainTex;1;1;[HideInInspector];Create;True;0;0;False;0;None;None;False;white;Auto;Texture2D;0;1;SAMPLER2D;0
Node;AmplifyShaderEditor.TextureCoordinatesNode;3;-198,-39;Float;False;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SamplerNode;2;70.32002,-135.4201;Float;True;Property;_TextureSample0;Texture Sample 0;1;0;Create;True;0;0;False;0;None;None;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;6;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.RangedFloatNode;5;86.93512,63.75819;Float;False;Property;_Value;Value;2;0;Create;True;0;0;False;0;0;0;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.IntNode;10;217.84,145.3365;Float;False;Constant;_Int0;Int 0;3;0;Create;True;0;0;False;0;0;0;0;1;INT;0
Node;AmplifyShaderEditor.IntNode;11;223.5315,223.1202;Float;False;Constant;_Int1;Int 1;3;0;Create;True;0;0;False;0;1;0;0;1;INT;0
Node;AmplifyShaderEditor.TFHCCompareLower;4;561.2259,6.843324;Float;True;4;0;FLOAT;0;False;1;FLOAT;0;False;2;INT;0;False;3;INT;0;False;1;INT;0
Node;AmplifyShaderEditor.OneMinusNode;14;836.3151,71.34713;Float;False;1;0;INT;0;False;1;INT;0
Node;AmplifyShaderEditor.VertexColorNode;8;610.5525,-262.5536;Float;False;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.ToggleSwitchNode;13;1012.751,1.152128;Float;False;Property;_Invert;Invert;3;0;Create;True;0;0;False;0;0;2;0;INT;0;False;1;INT;0;False;1;INT;0
Node;AmplifyShaderEditor.StandardSurfaceOutputNode;9;1262.284,-198.4468;Float;False;True;2;Float;ASEMaterialInspector;0;0;Unlit;Custom/GradientWipe;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;Back;0;False;-1;0;False;-1;False;0;False;-1;0;False;-1;False;0;Custom;0.5;True;True;0;True;TransparentCutout;;Geometry;All;True;True;True;True;True;True;True;True;True;True;True;True;True;True;True;True;True;0;False;-1;False;0;False;-1;255;False;-1;255;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;False;2;15;10;25;False;0.5;True;0;0;False;-1;0;False;-1;0;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;0;0,0,0,0;VertexOffset;True;False;Cylindrical;False;Relative;0;;0;-1;-1;-1;0;False;0;0;False;-1;-1;0;False;-1;0;0;0;False;0.1;False;-1;0;False;-1;15;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT3;0,0,0;False;3;FLOAT;0;False;4;FLOAT;0;False;6;FLOAT3;0,0,0;False;7;FLOAT3;0,0,0;False;8;FLOAT;0;False;9;FLOAT;0;False;10;FLOAT;0;False;13;FLOAT3;0,0,0;False;11;FLOAT3;0,0,0;False;12;FLOAT3;0,0,0;False;14;FLOAT4;0,0,0,0;False;15;FLOAT3;0,0,0;False;0
WireConnection;3;2;1;0
WireConnection;2;0;1;0
WireConnection;2;1;3;0
WireConnection;4;0;2;1
WireConnection;4;1;5;0
WireConnection;4;2;10;0
WireConnection;4;3;11;0
WireConnection;14;0;4;0
WireConnection;13;0;4;0
WireConnection;13;1;14;0
WireConnection;9;2;8;0
WireConnection;9;10;13;0
ASEEND*/
//CHKSM=60808D31B934E06A934FF9BFD89482705F078BE3