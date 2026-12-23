using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Misprint {
    // Navigation and collision use street coordinates. Intent comes from the
    // screen, where the pavement has been foreshortened by the camera.
    static float ViewLength(V v)=>new V(v.x,v.y*.645f).magnitude;
    static V ScreenDirection(V v)=>new V(v.x,v.y/.645f).normalized;
    static V ScreenStep(V v)=>v.sqrMagnitude<.000001f?V.zero:v*(v.magnitude/ViewLength(v));
    V lastStride,queuedDirection;
    float strideTime;
    float RollTime=>runner==2?54*dt:60*dt;
    float AirTime=>rollLength*.5f-.000001f;
    V RequestedDirection=>move.sqrMagnitude>.01f?move.normalized:t-strideTime<.085f?lastStride:aim;
    void ResetFooting(){
        lastStride=queuedDirection=V.zero;
        strideTime=-1;rollLength=RollTime;buffer=0;
        nextAttack=0;
    }
    void QueueDodge(){
        buffer=.125f;
        queuedDirection=RequestedDirection;
    }
}
