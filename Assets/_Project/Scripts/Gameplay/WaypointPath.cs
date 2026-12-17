using System;
using UnityEngine;

namespace Aetherfall
{
    public sealed class WaypointPath : MonoBehaviour
    {
        [Tooltip("Urutkan dari titik kemunculan sampai pusat Nexus.")]
        public Transform[] points = Array.Empty<Transform>();

        public bool IsValid => points != null && points.Length >= 2 &&
                               Array.TrueForAll(points, point => point != null);

        public Vector3 SpawnPosition => points[0].position;
    }
}
