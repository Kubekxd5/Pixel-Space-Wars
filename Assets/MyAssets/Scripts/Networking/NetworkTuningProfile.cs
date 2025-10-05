using UnityEngine;
using Unity.Netcode;
using System;
[Serializable]
public struct NetworkTuningProfile : INetworkSerializable, IEquatable<NetworkTuningProfile>
{
    [Header("Standard Tuning")]
    public int SendRate;
    public float PositionSpeed;
    public float RotationSpeed;
    public float ErrorThreshold;

    [Header("Collision/Jolt Tuning")]
    [Tooltip("The position error that likely indicates a collision or major desync.")]
    public float LargeErrorThreshold;
    [Tooltip("A multiplier for correction speed during a major desync to make it feel more like a 'jolt'.")]
    public float LargeErrorCorrectionMultiplier;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref SendRate);
        serializer.SerializeValue(ref PositionSpeed);
        serializer.SerializeValue(ref RotationSpeed);
        serializer.SerializeValue(ref ErrorThreshold);
        serializer.SerializeValue(ref LargeErrorThreshold);
        serializer.SerializeValue(ref LargeErrorCorrectionMultiplier);
    }

    public bool Equals(NetworkTuningProfile other)
    {
        return SendRate == other.SendRate &&
               PositionSpeed == other.PositionSpeed &&
               RotationSpeed == other.RotationSpeed &&
               ErrorThreshold == other.ErrorThreshold &&
               LargeErrorThreshold == other.LargeErrorThreshold &&
               LargeErrorCorrectionMultiplier == other.LargeErrorCorrectionMultiplier;
    }
}
