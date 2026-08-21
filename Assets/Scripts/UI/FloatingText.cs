using UnityEngine;

namespace IteraQuest
{
    public class FloatingText : MonoBehaviour
    {
        private TextMesh _mesh;
        private float _life = 0.9f;
        private Vector3 _drift;

        public static void Spawn(Vector3 world, string text, Color color, bool big)
        {
            GameObject go = new GameObject("FloatingText");
            go.transform.position = world;
            TextMesh mesh = go.AddComponent<TextMesh>();
            mesh.text = text;
            mesh.color = color;
            mesh.fontSize = big ? 48 : 32;
            mesh.characterSize = 0.08f;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.alignment = TextAlignment.Center;
            FloatingText floating = go.AddComponent<FloatingText>();
            floating._mesh = mesh;
            floating._drift = Vector3.up * 1.6f + Vector3.right * Random.Range(-0.25f, 0.55f);
        }

        private void Update()
        {
            _life -= Time.deltaTime;
            transform.position += _drift * Time.deltaTime;
            if (Camera.main != null)
                transform.rotation = Quaternion.LookRotation(transform.position - Camera.main.transform.position);
            if (_mesh != null)
            {
                Color color = _mesh.color;
                color.a = Mathf.Clamp01(_life / 0.9f);
                _mesh.color = color;
            }
            if (_life <= 0f) Destroy(gameObject);
        }
    }
}
