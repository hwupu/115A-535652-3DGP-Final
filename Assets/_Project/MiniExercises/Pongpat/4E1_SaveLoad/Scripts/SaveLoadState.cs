using System;
using UnityEngine;

namespace Project3DGP.MiniEx.Pongpat.SaveLoad
{
    public enum ActorAction { Idle, Walking, Resting }

    // Plain values only: a save never contains scene objects or Unity instance IDs.
    [Serializable]
    public class ActorState
    {
        public bool HasState;
        public string Id;
        public Vector3 Position;
        public Quaternion Rotation;
        public float WalkSpeed;
        public ActorAction Action;
        public Vector2 MoveDirection;
        public int PatrolIndex;
        public float RestRemaining;
    }

    [Serializable]
    public class SaveLoadState
    {
        public int Version;
        public ActorState[] Actors;
    }
}
