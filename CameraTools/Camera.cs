using System;
using System.Numerics;
using System.Runtime.InteropServices;
using FFXIVClientStructs.FFXIV.Client.Game.Control;

namespace CameraTools;

[StructLayout(LayoutKind.Explicit)]
public unsafe struct GameCamera // Credit to UnknownX7
{
    [FieldOffset(0x60)] public float X;
    [FieldOffset(0x64)] public float Y;
    [FieldOffset(0x68)] public float Z;
    [FieldOffset(0x90)] public float LookAtX;
    [FieldOffset(0x94)] public float LookAtY;
    [FieldOffset(0x98)] public float LookAtZ;
    [FieldOffset(0x124)] public float CurrentZoom;
    [FieldOffset(0x128)] public float MinZoom;
    [FieldOffset(0x12C)] public float MaxZoom;
    [FieldOffset(0x130)] public float CurrentFoV;
    [FieldOffset(0x134)] public float MinFoV;
    [FieldOffset(0x138)] public float MaxFoV;
    [FieldOffset(0x13C)] public float AddedFoV;
    [FieldOffset(0x140)] public float CurrentHRotation;
    [FieldOffset(0x144)] public float CurrentVRotation;
    [FieldOffset(0x148)] public float HRotationDelta;
    [FieldOffset(0x158)] public float MinVRotation;
    [FieldOffset(0x15C)] public float MaxVRotation;
    [FieldOffset(0x170)] public float Tilt;

    public readonly Vector3 Position => new(X, Y, Z);
    public readonly Vector3 LookAt => new(LookAtX, LookAtY, LookAtZ);
}

public static unsafe class Camera
{
    public static GameCamera* GetGameCamera()
    {
        var manager = CameraManager.Instance();
        if (manager == null) return null;
        return (GameCamera*)manager->Camera;
    }

    public static Vector3 GetPosition()
    {
        var cam = GetGameCamera();
        return cam != null ? cam->Position : Vector3.Zero;
    }

    public static Vector3 GetLookAt()
    {
        var cam = GetGameCamera();
        return cam != null ? cam->LookAt : Vector3.Zero;
    }

    public static float GetZoom()
    {
        var cam = GetGameCamera();
        return cam != null ? cam->CurrentZoom : 0f;
    }

    public static float GetHorizontalAngle()
    {
        var cam = GetGameCamera();
        return cam != null ? cam->CurrentHRotation : 0f;
    }


    public static float GetVerticalAngle()
    {
        var cam = GetGameCamera();
        return cam != null ? cam->CurrentVRotation : 0f;
    }

    public static float GetFoV()
    {
        var cam = GetGameCamera();
        return cam != null ? cam->CurrentFoV : 0f;
    }

    public static float GetTilt() // What is this??
    {
        var cam = GetGameCamera();
        return cam != null ? cam->Tilt : 0f;
    }

}
