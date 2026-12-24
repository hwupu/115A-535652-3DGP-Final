using System;
using System.Collections.Generic;
using UnityEngine;

namespace Project3DGP.Game.Levels.Lake
{
    /// <summary>Authored L3 course references. Geometry is created only by the human-run Magic Editor tool.</summary>
    [DisallowMultipleComponent]
    public sealed class LakeCourseExpansion : MonoBehaviour
    {
        [SerializeField] int layoutVersion = 1;
        [SerializeField] Collider[] floorSections = Array.Empty<Collider>();
        [SerializeField] Collider[] iceSurfaces = Array.Empty<Collider>();
        [SerializeField] Collider[] snowSurfaces = Array.Empty<Collider>();
        [SerializeField] Collider[] criticalSurfaces = Array.Empty<Collider>();
        [SerializeField] Transform[] shotRoute = Array.Empty<Transform>();

        public int LayoutVersion => layoutVersion;
        public IReadOnlyList<Collider> FloorSections => floorSections;
        public IReadOnlyList<Collider> IceSurfaces => iceSurfaces;
        public IReadOnlyList<Collider> SnowSurfaces => snowSurfaces;
        public IReadOnlyList<Collider> CriticalSurfaces => criticalSurfaces;
        public IReadOnlyList<Transform> ShotRoute => shotRoute;
    }
}
