Shader "MISPRINT/Ink Screen"
{
    Properties { _MainTex("Plate",2D)="white"{} _Cast("Cast",2D)="white"{} _FilmArt("Projector",2D)="white"{} }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off ZTest Always
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex PrintVertex
            #pragma fragment ReadInk
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_Cast);
            TEXTURE2D(_FilmArt);
            float4 _Pavement;   // screen origin, inverse zoom, exposure
            float4 _Skylight;
            float4 _Practical;
            float4 _Courier;
            struct PaperVertex { float3 positionOS:POSITION; float2 uv:TEXCOORD0; half4 ink:COLOR; };
            struct PrintedVertex {float4 positionCS:SV_POSITION;float2 uv:TEXCOORD0;half4 ink:COLOR;float2 paper:TEXCOORD1;};
            PrintedVertex PrintVertex(PaperVertex v){
                PrintedVertex o;
                o.positionCS=float4(v.positionOS.x/640.0,v.positionOS.y/360.0,0.5,1.0);
                #if UNITY_UV_STARTS_AT_TOP
                    o.positionCS.y=-o.positionCS.y;
                #endif
                o.ink=v.ink;
                o.paper=float2(v.positionOS.x,-v.positionOS.y);
                o.uv=v.uv;
                return o;
            }
            half4 ReadInk(PrintedVertex i):SV_Target{
                // The second plate stores full-size actor cels. Offset 4 selects their alpha for a solid keyline.
                if(i.uv.x>5.5)return SAMPLE_TEXTURE2D(_FilmArt,sampler_MainTex,i.uv-float2(6,0))*i.ink;
                if(i.uv.x>1.5){
                    bool mask=i.uv.x>3.5;
                    half4 cel=SAMPLE_TEXTURE2D(_Cast,sampler_MainTex,i.uv-float2(mask?4.0:2.0,0));
                    if(mask)cel.rgb=1;
                    return cel*i.ink;
                }
                half4 texel=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv)*i.ink;
                // Only the painted street gets graded. Enemy tells, type and
                // both bullet palettes are printed afterwards at full value.
                if(_Pavement.w>0.0){
                    float2 street=(i.paper-_Pavement.xy)*_Pavement.z;
                    float2 edge=i.paper/float2(750.,465.);
                    float falloff=saturate(dot(edge,edge)*.63);
                    float2 toFoot=(i.paper-_Courier.xy)/float2(397.,265.);
                    float local=exp2(-dot(toFoot,toFoot)*1.6);
                    // Fractional world position keeps the louvers anchored while panning.
                    float sash=street.x+street.y*_Skylight.w+_Practical.w;
                    float stripe=abs(frac(sash/1000.+.5)-.5);
                    float shaft=1.-smoothstep(.076,.23,stripe);
                    float frame=smoothstep(.034,.044,stripe)*(1.-smoothstep(.053,.064,stripe));
                    float key=shaft*(1.-frame*.67)*(.68+.32*saturate(-street.y*.001+.45));
                    float strength=_Pavement.w;
                    half3 col=texel.rgb;
                    float luma=dot(col,float3(.26,.59,.15));
                    half3 cool=lerp(half3(.52,.52,.59),_Skylight.rgb,.27);
                    half3 toned=col*cool*(1.-.44*falloff);
                    toned+=col*(.23*local+key*.4)+_Skylight.rgb*key*(.046+luma*.11);
                    toned+=_Practical.rgb*(luma*luma*.23+local*.014);
                    texel.rgb=lerp(col,saturate(toned),strength);
                }
                return texel;
            }
            ENDHLSL
        }
    }
}
