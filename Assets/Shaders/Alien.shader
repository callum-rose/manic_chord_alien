// Made with Amplify Shader Editor
// Available at the Unity Asset Store - http://u3d.as/y3X 
Shader "World Bend/Alien"
{
	Properties
	{
		[PerRendererData]_Colour("Colour", Color) = (0.9433962,0.4850481,0.4850481,1)
		_CellShdeTex("CellShadeTex", 2D) = "white" {}
		_Power("InnerShadowPower", Range( 0 , 1)) = 1
		[HideInInspector] __dirty( "", Int ) = 1
	}

	SubShader
	{
		Tags{ "RenderType" = "Opaque"  "Queue" = "Geometry+0" }
		Cull Back
		CGINCLUDE
		#include "UnityPBSLighting.cginc"
		#include "UnityShaderVariables.cginc"
		#include "UnityCG.cginc"
		#include "Lighting.cginc"
		#pragma target 3.0
		struct Input
		{
			float3 worldPos;
			float3 worldNormal;
			float3 viewDir;
		};

		struct SurfaceOutputCustomLightingCustom
		{
			half3 Albedo;
			half3 Normal;
			half3 Emission;
			half Metallic;
			half Smoothness;
			half Occlusion;
			half Alpha;
			Input SurfInput;
			UnityGIInput GIData;
		};

		uniform float WorldBendAmount;
		uniform float WorldBendCamZOffset;
		uniform float4 _Colour;
		uniform sampler1D _CellShdeTex;
		uniform float _Power;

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

		inline half4 LightingStandardCustomLighting( inout SurfaceOutputCustomLightingCustom s, half3 viewDir, UnityGI gi )
		{
			UnityGIInput data = s.GIData;
			Input i = s.SurfInput;
			half4 c = 0;
			float3 ase_worldPos = i.worldPos;
			#if defined(LIGHTMAP_ON) && UNITY_VERSION < 560 //aseld
			float3 ase_worldlightDir = 0;
			#else //aseld
			float3 ase_worldlightDir = normalize( UnityWorldSpaceLightDir( ase_worldPos ) );
			#endif //aseld
			float3 ase_worldNormal = i.worldNormal;
			float dotResult6_g41 = dot( ase_worldlightDir , ase_worldNormal );
			float2 appendResult13_g41 = (float2(( ( 0.99 * ( ( ( dotResult6_g41 + 1.0 ) * 0.5 ) - 0.5 ) ) + 0.5 ) , 0.5));
			float dotResult3_g41 = dot( ase_worldNormal , i.viewDir );
			float clampResult17_g41 = clamp( ( ( ( ( ( dotResult3_g41 * dotResult3_g41 ) * 5.0 ) - 1.0 ) * _Power ) + 1.0 ) , 0.0 , 1.0 );
			c.rgb = ( _Colour * tex1D( _CellShdeTex, appendResult13_g41.x ) * clampResult17_g41 ).xyz;
			c.a = 1;
			return c;
		}

		inline void LightingStandardCustomLighting_GI( inout SurfaceOutputCustomLightingCustom s, UnityGIInput data, inout UnityGI gi )
		{
			s.GIData = data;
		}

		void surf( Input i , inout SurfaceOutputCustomLightingCustom o )
		{
			o.SurfInput = i;
		}

		ENDCG
		CGPROGRAM
		#pragma exclude_renderers xbox360 xboxone ps4 psp2 n3ds wiiu 
		#pragma surface surf StandardCustomLighting keepalpha fullforwardshadows exclude_path:deferred vertex:vertexDataFunc 

		ENDCG
		Pass
		{
			Name "ShadowCaster"
			Tags{ "LightMode" = "ShadowCaster" }
			ZWrite On
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 3.0
			#pragma multi_compile_shadowcaster
			#pragma multi_compile UNITY_PASS_SHADOWCASTER
			#pragma skip_variants FOG_LINEAR FOG_EXP FOG_EXP2
			#include "HLSLSupport.cginc"
			#if ( SHADER_API_D3D11 || SHADER_API_GLCORE || SHADER_API_GLES || SHADER_API_GLES3 || SHADER_API_METAL || SHADER_API_VULKAN )
				#define CAN_SKIP_VPOS
			#endif
			#include "UnityCG.cginc"
			#include "Lighting.cginc"
			#include "UnityPBSLighting.cginc"
			struct v2f
			{
				V2F_SHADOW_CASTER;
				float3 worldPos : TEXCOORD1;
				float3 worldNormal : TEXCOORD2;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};
			v2f vert( appdata_full v )
			{
				v2f o;
				UNITY_SETUP_INSTANCE_ID( v );
				UNITY_INITIALIZE_OUTPUT( v2f, o );
				UNITY_TRANSFER_INSTANCE_ID( v, o );
				Input customInputData;
				vertexDataFunc( v, customInputData );
				float3 worldPos = mul( unity_ObjectToWorld, v.vertex ).xyz;
				half3 worldNormal = UnityObjectToWorldNormal( v.normal );
				o.worldNormal = worldNormal;
				o.worldPos = worldPos;
				TRANSFER_SHADOW_CASTER_NORMALOFFSET( o )
				return o;
			}
			half4 frag( v2f IN
			#if !defined( CAN_SKIP_VPOS )
			, UNITY_VPOS_TYPE vpos : VPOS
			#endif
			) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID( IN );
				Input surfIN;
				UNITY_INITIALIZE_OUTPUT( Input, surfIN );
				float3 worldPos = IN.worldPos;
				half3 worldViewDir = normalize( UnityWorldSpaceViewDir( worldPos ) );
				surfIN.viewDir = worldViewDir;
				surfIN.worldPos = worldPos;
				surfIN.worldNormal = IN.worldNormal;
				SurfaceOutputCustomLightingCustom o;
				UNITY_INITIALIZE_OUTPUT( SurfaceOutputCustomLightingCustom, o )
				surf( surfIN, o );
				#if defined( CAN_SKIP_VPOS )
				float2 vpos = IN.pos;
				#endif
				SHADOW_CASTER_FRAGMENT( IN )
			}
			ENDCG
		}
	}
	Fallback "No World Bend/Alien"
	CustomEditor "ASEMaterialInspector"
}
/*ASEBEGIN
Version=16500
0;22;1440;857;2172.166;833.6506;2.198791;True;True
Node;AmplifyShaderEditor.ColorNode;1;-127.1704,152.5049;Float;False;Property;_Colour;Colour;0;1;[PerRendererData];Create;True;0;0;False;0;0.9433962,0.4850481,0.4850481,1;0.25,1,0.6378489,1;True;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.FunctionNode;104;144.4257,282.1695;Float;False;WorldBendVertexFunction;4;;35;22a56d3b715744a07a23494b5bfcb5f4;0;0;2;FLOAT4;0;FLOAT4;31
Node;AmplifyShaderEditor.FunctionNode;143;171.745,192.0853;Float;False;CellShade;1;;41;96c61f0bae9874b069591a90f8fe6d09;0;1;26;FLOAT4;0,0,0,1;False;1;FLOAT4;0
Node;AmplifyShaderEditor.StandardSurfaceOutputNode;0;504.8207,14.31956;Float;False;True;2;Float;ASEMaterialInspector;0;0;CustomLighting;World Bend/Alien;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;Back;0;False;-1;0;False;-1;False;0;False;-1;0;False;-1;False;0;Opaque;0.5;True;True;0;False;Opaque;;Geometry;ForwardOnly;True;True;True;True;True;True;True;False;False;False;False;False;False;True;True;True;True;0;False;-1;False;0;False;-1;255;False;-1;255;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;False;2;15;10;25;False;0.5;True;0;0;False;-1;0;False;-1;0;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;0.24;0,0,0,0;VertexOffset;False;False;Cylindrical;False;Relative;0;No World Bend/Alien;-1;-1;-1;-1;0;False;0;0;False;-1;-1;0;False;-1;0;0;0;False;0.1;False;-1;0;False;-1;15;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT3;0,0,0;False;3;FLOAT3;0,0,0;False;4;FLOAT;0;False;6;FLOAT3;0,0,0;False;7;FLOAT3;0,0,0;False;8;FLOAT;0;False;9;FLOAT;0;False;10;FLOAT;0;False;13;FLOAT3;0,0,0;False;11;FLOAT3;0,0,0;False;12;FLOAT3;0,0,0;False;14;FLOAT4;0,0,0,0;False;15;FLOAT3;0,0,0;False;0
WireConnection;143;26;1;0
WireConnection;0;13;143;0
WireConnection;0;11;104;0
WireConnection;0;12;104;31
ASEEND*/
//CHKSM=8F839C52251D3A35F2D8E47006F6E3AFECFCBA97