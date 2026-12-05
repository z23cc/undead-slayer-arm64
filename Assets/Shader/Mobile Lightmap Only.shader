Shader "Mobile/Legacy/Lightmap/Lightmap Only" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _LightMap ("Lightmap (RGB)", 2D) = "white" {}
}
SubShader { 
 Pass {
  Name "BASE"
  Tags { "LIGHTMODE"="Always" }
  BindChannels {
   Bind "vertex", Vertex
   Bind "texcoord1", TexCoord0
   Bind "texcoord", TexCoord1
  }
  SetTexture [_LightMap] { combine texture, texture alpha }
  SetTexture [_MainTex] { combine texture * previous }
 }
}
}