Shader "ShadowMeshShader" {
	Properties {
	}
	// Restored by RipFix: shadow-only mesh (casts shadows, invisible to the camera).
	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
	}
}
