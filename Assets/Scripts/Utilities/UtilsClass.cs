
using UnityEngine;

namespace Dolkara.Utilities
{
    public class UtilsClass
    {
        public const int sortingOrderDefault = 5000;

        public static TextMesh CreateWorldText(string text, Transform parent = null, Vector3 localPosition = default(Vector3), int fontSize = 40, Color? color = null, TextAnchor textAnchor = TextAnchor.UpperLeft, TextAlignment textAlignment = TextAlignment.Left, int sortingOrder = sortingOrderDefault)
        {
            if (color == null) color = Color.white;

            GameObject gameObject = new("World_Text", typeof(TextMesh));
            Transform transform = gameObject.transform;
            transform.SetParent(parent, false);
            transform.localPosition = localPosition;

            TextMesh textMesh = gameObject.GetComponent<TextMesh>();
            textMesh.anchor = textAnchor;
            textMesh.alignment = textAlignment;
            textMesh.text = text;
            textMesh.fontSize = fontSize;
            textMesh.color = (Color)color;
            textMesh.GetComponent<MeshRenderer>().sortingOrder = sortingOrder;

            return textMesh;
        }

        public static Vector3 GetMouseWorldPosition()
        {
            Vector3 vec = GetMouseWorldPositionWithZ(Input.mousePosition, Camera.main);
            vec.z = 0f;

            return vec;
        }

        public static Vector3 GetMouseWorldPositionWithZ(Vector3 screenPos, Camera worldCamera)
        {
            return worldCamera.ScreenToWorldPoint(screenPos);
        }

        public static Vector3 GetRandomDirectionX()
        {
            return new Vector3(Random.Range(-1, 1), 0).normalized;
        }

        public static Vector3 GetRandomDirectionXY()
        {
            return new Vector2(Random.Range(-1, 1), Random.Range(-1, 1)).normalized;
        }
    }
}