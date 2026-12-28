using UnityEngine;
using UnityEngine.Rendering;

namespace GateRush.Gameplay
{
    /// <summary>
    /// Draws a whole crowd with two instanced draw calls instead of one GameObject per unit.
    /// 500 units cost the same as 5 in the transform system.
    /// </summary>
    public sealed class CrowdRenderer : MonoBehaviour
    {
        private const int Batch = 1023;

        private Mesh _mesh;
        private Material _playerMat;
        private Material _enemyMat;
        private Camera _cam;

        private readonly Matrix4x4[] _buffer = new Matrix4x4[Batch];

        public void Init(Mesh mesh, Material playerMat, Material enemyMat, Camera cam)
        {
            _mesh = mesh;
            _playerMat = playerMat;
            _enemyMat = enemyMat;
            _cam = cam;
        }

        public void Draw(UnitData[] units, int count, bool player, float time)
        {
            if (_mesh == null) return;
            Material mat = player ? _playerMat : _enemyMat;
            if (mat == null) return;

            int filled = 0;
            for (int i = 0; i < count; i++)
            {
                if (!units[i].alive) continue;

                float bob = Mathf.Sin(time * 9f + units[i].bobPhase) * 0.06f;
                float squash = 1f + Mathf.Sin(time * 18f + units[i].bobPhase) * 0.04f;
                Vector3 p = units[i].pos;
                p.y += bob;

                Quaternion rot = Quaternion.Euler(0f, 0f, Mathf.Sin(time * 6f + units[i].bobPhase) * 4f);
                float s = units[i].scale;
                Vector3 scale = new Vector3(s, s * squash, s);
                _buffer[filled++] = Matrix4x4.TRS(p, rot, scale);

                if (filled == Batch)
                {
                    Flush(mat, filled, player);
                    filled = 0;
                }
            }

            if (filled > 0) Flush(mat, filled, player);
        }

        private static int _flushes;
        private GameObject _marker;

        private void Flush(Material mat, int count, bool player)
        {
            if (++_flushes % 60 == 1)
            {
                Vector3 p0 = _buffer[0].GetColumn(3);
                Vector3 s0 = _buffer[0].lossyScale;
                Color c = mat.color;
                Debug.LogError("[GateRush] crowd draw count=" + count + " first=" + p0.ToString("F1") +
                    " scale=" + s0.ToString("F2") + " matAlpha=" + c.a.ToString("F2") +
                    " matColor=" + ColorUtility.ToHtmlStringRGB(c) + " shader=" + (mat.shader != null ? mat.shader.name : "null") +
                    " instancing=" + SystemInfo.supportsInstancing + " layer=" + gameObject.layer);
            }

            // Temporary: a plain GameObject at the first unit proves whether the position/camera are right.
            if (_marker == null)
            {
                _marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
                _marker.name = "crowdMarker";
                Destroy(_marker.GetComponent<Collider>());
                _marker.transform.localScale = Vector3.one * 0.6f;
                var mr = _marker.GetComponent<MeshRenderer>();
                if (mr != null) mr.sharedMaterial = new Material(Shader.Find("Unlit/Color")) { color = Color.magenta };
            }
            _marker.transform.position = _buffer[0].GetColumn(3);

            if (!SystemInfo.supportsInstancing || !mat.enableInstancing)
            {
                // Fallback for platforms without instancing: one draw per unit still beats a GameObject each.
                for (int i = 0; i < count; i++)
                {
                    Graphics.DrawMesh(_mesh, _buffer[i], mat, gameObject.layer, _cam, 0, null,
                        ShadowCastingMode.On, true);
                }
                return;
            }

            Graphics.DrawMeshInstanced(_mesh, 0, mat, _buffer, count, null,
                ShadowCastingMode.On, true, gameObject.layer, _cam);
        }
    }
}
