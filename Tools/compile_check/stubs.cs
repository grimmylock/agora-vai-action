// Minimal API stubs so mcs can type-check the game scripts outside Unity. Not runtime-accurate.
using System;
using System.Collections;
using System.Collections.Generic;
namespace UnityEngine
{
    public class Object { public string name; public static void Destroy(Object o) {} public static void DontDestroyOnLoad(Object o) {} public static T FindAnyObjectByType<T>() where T : Object => null; public static T FindAnyObjectByType<T>(FindObjectsInactive i) where T : Object => null; public static T FindObjectOfType<T>() where T : Object => null; public static T FindFirstObjectByType<T>() where T : Object => null; public static T[] FindObjectsByType<T>(FindObjectsSortMode m) where T : Object => new T[0]; public static T Instantiate<T>(T o) where T : Object => o; public static implicit operator bool(Object o) => o != null; }
    public class Component : Object { public GameObject gameObject; public Transform transform; public T GetComponent<T>() => default(T); public T AddComponent<T>() => default(T); public T GetComponentInChildren<T>() => default(T); }
    public class Behaviour : Component { public bool enabled; }
    public enum FindObjectsSortMode { None, InstanceID }
    public class AudioClip : Object { public float length; public bool LoadAudioData() => true; }
    public class AudioSource : Behaviour { public bool playOnAwake, loop, isPlaying; public AudioClip clip; public float volume, panStereo, pitch; public int priority; public void Play() {} public void Stop() {} public void Pause() {} public void UnPause() {} }
    public static class ColorUtility { public static bool TryParseHtmlString(string s, out Color c) { c = default(Color); return true; } }
    public enum FindObjectsInactive { Exclude, Include }
    public class CanvasGroup : Behaviour { public bool blocksRaycasts, interactable; public float alpha; }
    public class MonoBehaviour : Behaviour { public Coroutine StartCoroutine(IEnumerator e) => null; public void Invoke(string s, float t) {} }
    public class Coroutine {}
    public class GameObject : Object { public int layer; public GameObject() { transform = new Transform { gameObject = this }; } public GameObject(string n) : this() { name = n; } public GameObject(string n, params Type[] t) : this(n) {} public Transform transform; public T AddComponent<T>() where T : Component { var c = Activator.CreateInstance<T>(); c.gameObject = this; c.transform = transform; return c; } public T GetComponent<T>() => default(T); public T GetComponentInChildren<T>() => default(T); public void SetActive(bool b) { activeSelf = b; } public bool activeSelf = true; public bool activeInHierarchy; public static GameObject Find(string n) => null; }
    public class Transform : Component, IEnumerable { public Transform Find(string n) => null; public int GetSiblingIndex() => 0; public void SetSiblingIndex(int i) {} public Vector3 TransformPoint(Vector3 v) => v; public Vector3 TransformDirection(Vector3 v) => v; public Vector3 position; public Vector3 eulerAngles; public Vector3 localPosition; public Vector3 localScale; public Vector3 lossyScale => localScale; public Quaternion rotation; Quaternion _lr; public Quaternion localRotation { get => _lr; set { _lr = value; localEulerAngles = new Vector3(value.x, value.y, value.z); } } public Vector3 localEulerAngles; public Transform parent; public void SetParent(Transform p, bool w = true) { parent = p; } public void SetParent(Transform p) { parent = p; } public int childCount; public Transform GetChild(int i) => null; public IEnumerator GetEnumerator() => null; public void SetAsLastSibling() {} public void SetAsFirstSibling() {} }
    public class RectTransform : Transform { public Vector2 anchorMin, anchorMax, offsetMin, offsetMax, pivot, sizeDelta, anchoredPosition; }
    public struct Vector2 { public float x, y; public Vector2(float x, float y) { this.x = x; this.y = y; } public static Vector2 zero, one, up, down, left, right; public static Vector2 Lerp(Vector2 a, Vector2 b, float t) { t = t < 0 ? 0 : t > 1 ? 1 : t; return new Vector2(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t); } public static Vector2 operator +(Vector2 a, Vector2 b) => new Vector2(a.x + b.x, a.y + b.y); public static Vector2 operator -(Vector2 a, Vector2 b) => new Vector2(a.x - b.x, a.y - b.y); public static Vector2 operator *(Vector2 a, float b) => new Vector2(a.x * b, a.y * b); public static Vector2 operator *(float b, Vector2 a) => new Vector2(a.x * b, a.y * b); public static Vector2 operator /(Vector2 a, float b) => new Vector2(a.x / b, a.y / b); public float magnitude => (float)System.Math.Sqrt(x * x + y * y); public Vector2 normalized { get { float m = magnitude; return m > 1e-5f ? new Vector2(x / m, y / m) : new Vector2(0, 0); } } public static float Distance(Vector2 a, Vector2 b) => (float)System.Math.Sqrt((a.x - b.x) * (a.x - b.x) + (a.y - b.y) * (a.y - b.y)); public static implicit operator Vector3(Vector2 v) => new Vector3(); }
    public struct Vector4 { public static Vector4 zero => default; public float x, y, z, w; public Vector4(float x, float y, float z, float w) { this.x = x; this.y = y; this.z = z; this.w = w; } }
    public class ScriptableObject : Object { public static T CreateInstance<T>() where T : ScriptableObject, new() => new T(); }
    public struct Vector3 {
        public static float Dot(Vector3 a, Vector3 b) => a.x * b.x + a.y * b.y + a.z * b.z;
        public static float Distance(Vector3 a, Vector3 b) => (float)System.Math.Sqrt((a.x - b.x) * (a.x - b.x) + (a.y - b.y) * (a.y - b.y) + (a.z - b.z) * (a.z - b.z)); public static Vector3 operator /(Vector3 a, float d) => new Vector3(a.x / d, a.y / d, a.z / d); public float x, y, z; public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; } public Vector3(float x, float y) { this.x = x; this.y = y; z = 0; } public static Vector3 zero, one = new Vector3(1f, 1f, 1f), up, down, left, right, forward; public static Vector3 operator *(Vector3 a, float b) => new Vector3(a.x * b, a.y * b, a.z * b); public static Vector3 operator *(float b, Vector3 a) => a * b; public static Vector3 operator +(Vector3 a, Vector3 b) => new Vector3(a.x + b.x, a.y + b.y, a.z + b.z); public static Vector3 operator -(Vector3 a, Vector3 b) => new Vector3(a.x - b.x, a.y - b.y, a.z - b.z); public static implicit operator Vector2(Vector3 v) => new Vector2(); public static Vector3 Lerp(Vector3 a, Vector3 b, float t) { t = t < 0 ? 0 : t > 1 ? 1 : t; return new Vector3(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t); } }
    public struct Vector2Int { public int x, y; public Vector2Int(int x, int y) { this.x = x; this.y = y; } }
    public struct Quaternion { public float x, y, z, w; public Quaternion(float x, float y, float z, float w) { this.x = x; this.y = y; this.z = z; this.w = w; } public static Quaternion identity; public Vector3 eulerAngles => new Vector3(x, y, z); public static Quaternion Euler(float x, float y, float z) => new Quaternion(x, y, z, 1f); public static Quaternion Slerp(Quaternion a, Quaternion b, float t) => b; public static Quaternion operator *(Quaternion a, Quaternion b) => a; }
    public struct Color { public static bool operator ==(Color x, Color y) => x.r == y.r && x.g == y.g && x.b == y.b && x.a == y.a; public static bool operator !=(Color x, Color y) => !(x == y); public override bool Equals(object o) => o is Color c && c == this; public override int GetHashCode() => 0; public float r, g, b, a; public Color(float r, float g, float b, float a = 1f) { this.r = r; this.g = g; this.b = b; this.a = a; } public static Color white, black, red, green, blue, yellow, clear, gray, grey, cyan, magenta; public static Color Lerp(Color a, Color b, float t) { t = t < 0 ? 0 : t > 1 ? 1 : t; return new Color(a.r + (b.r - a.r) * t, a.g + (b.g - a.g) * t, a.b + (b.b - a.b) * t, a.a + (b.a - a.a) * t); } public static Color operator *(Color a, float b) => new Color(a.r * b, a.g * b, a.b * b, a.a * b); public static Color operator *(Color a, Color b) => new Color(a.r * b.r, a.g * b.g, a.b * b.b, a.a * b.a); }
    public struct Color32 { public byte r, g, b, a; public Color32(byte r, byte g, byte b, byte a) { this.r = r; this.g = g; this.b = b; this.a = a; } public static implicit operator Color32(Color c) => new Color32((byte)(c.r * 255f), (byte)(c.g * 255f), (byte)(c.b * 255f), (byte)(c.a * 255f)); }
    public struct Rect { public Rect(float x, float y, float w, float h) { this.x = x; this.y = y; width = w; height = h; } public float x, y, width, height; }
    public static class Random
    {
        static System.Random R = new System.Random(7);
        public static void InitState(int seed) { R = new System.Random(seed); }   // 2026-11-10: random-sensitive checks re-seed themselves so a new check upstream cannot shift them (as in Unity: UnityEngine.Random.InitState)
        // RNG_TRACE=file: every call and who made it, to diff two runs that should match (a nondeterminism hunt)
        static readonly System.IO.StreamWriter Trace = System.Environment.GetEnvironmentVariable("RNG_TRACE") is string f && f.Length > 0 ? new System.IO.StreamWriter(f) { AutoFlush = true } : null;
        static double N() { double v = R.NextDouble(); if (Trace != null) { var st = new System.Diagnostics.StackTrace(2, false); Trace.WriteLine(string.Join(" < ", System.Linq.Enumerable.Take(System.Linq.Enumerable.Select(st.GetFrames(), fr => fr.GetMethod()?.DeclaringType?.Name + "." + fr.GetMethod()?.Name), 4))); } return v; }
        public static float value => (float)N();
        public static int Range(int a, int b) => b > a ? a + (int)(N() * (b - a)) : a;
        public static float Range(float a, float b) => a + (float)N() * (b - a);
    }
    public static class Mathf { public static float Min(params float[] v) { float m = v[0]; for (int i = 1; i < v.Length; i++) if (v[i] < m) m = v[i]; return m; } public static float Max(params float[] v) { float m = v[0]; for (int i = 1; i < v.Length; i++) if (v[i] > m) m = v[i]; return m; } public static bool Approximately(float a, float b) => System.Math.Abs(a - b) < 1e-6f; public static float InverseLerp(float a, float b, float v) => a == b ? 0f : System.Math.Max(0f, System.Math.Min(1f, (v - a) / (b - a))); public static float SmoothStep(float a, float b, float t) { t = System.Math.Max(0f, System.Math.Min(1f, t)); t = t * t * (3f - 2f * t); return a + (b - a) * t; } public static float Pow(float a, float b) => (float)System.Math.Pow(a, b); public static float Ceil(float f) => (float)System.Math.Ceiling(f); public static float Floor(float f) => (float)System.Math.Floor(f); public static float Repeat(float t, float l) => t - (float)System.Math.Floor(t / l) * l; public static float Clamp01(float v) => System.Math.Clamp(v, 0f, 1f); public static float Clamp(float v, float a, float b) => System.Math.Clamp(v, a, b); public static int Clamp(int v, int a, int b) => System.Math.Clamp(v, a, b); public static int FloorToInt(float f) => (int)System.Math.Floor(f); public static int RoundToInt(float f) => (int)System.Math.Round(f, System.MidpointRounding.ToEven); public static int CeilToInt(float f) => (int)System.Math.Ceiling(f); public static float Sign(float f) => f >= 0f ? 1f : -1f; public static float Abs(float f) => System.Math.Abs(f); public static int Abs(int f) => System.Math.Abs(f); public static float Max(float a, float b) => System.Math.Max(a, b); public static int Max(int a, int b) => System.Math.Max(a, b); public static float Min(float a, float b) => System.Math.Min(a, b); public static int Min(int a, int b) => System.Math.Min(a, b); public static float Lerp(float a, float b, float t) => a + (b - a) * Clamp01(t); public static float Sqrt(float f) => (float)System.Math.Sqrt(f); public static float Exp(float f) => (float)System.Math.Exp(f); public const float PI = 3.14159265f; public static float Sin(float f) => (float)System.Math.Sin(f); public static float Cos(float f) => (float)System.Math.Cos(f); public static float Round(float f) => (float)System.Math.Round(f, System.MidpointRounding.ToEven); public static float Atan2(float y, float x) => (float)System.Math.Atan2(y, x); public static float Asin(float f) => (float)System.Math.Asin(f); public static float Acos(float f) => (float)System.Math.Acos(f); public const float Deg2Rad = PI / 180f, Rad2Deg = 180f / PI; public static float DeltaAngle(float a, float b) { float d = Repeat(b - a, 360f); return d > 180f ? d - 360f : d; } public static float LerpAngle(float a, float b, float t) => a + DeltaAngle(a, b) * Clamp01(t); public static float MoveTowards(float c, float t, float d) => System.Math.Abs(t - c) <= d ? t : c + System.Math.Sign(t - c) * d; }
    public static class Debug { public static void Log(object o) {} public static void LogWarning(object o) {} public static void LogError(object o) {} public static void LogException(Exception e) {} }
    public static class Time { public static int frameCount; public static float timeScale = 1f, deltaTime, time, unscaledDeltaTime, unscaledTime, realtimeSinceStartup; }
    public static class Application { public static string persistentDataPath; public static void Quit() {} public static bool isPlaying; }
    public static class Resources { public static System.Func<string, System.Type, Object> Hook; public static T Load<T>(string p) where T : Object => Hook?.Invoke(p, typeof(T)) as T; public static T[] FindObjectsOfTypeAll<T>() where T : Object => new T[0]; }
    public class TextAsset : Object { public byte[] bytes; public string text; }
    public enum TextureWrapMode { Repeat, Clamp }
    public static class ImageConversion
    {
        // test-only format: "RAW1" + int32 w + int32 h + RGBA rows bottom-up (what Unity's GetPixels32 returns)
        public static bool LoadImage(this Texture2D t, byte[] data)
        {
            if (data == null || data.Length < 12 || data[0] != 'R') return false;
            t.width = System.BitConverter.ToInt32(data, 4); t.height = System.BitConverter.ToInt32(data, 8);
            t.px = new Color32[t.width * t.height];
            for (int i = 0; i < t.px.Length; i++) t.px[i] = new Color32(data[12 + i * 4], data[13 + i * 4], data[14 + i * 4], data[15 + i * 4]);
            return true;
        }
    }
    public enum SpriteMeshType { FullRect, Tight }
    public struct Bounds { public Vector3 min, max, center, size; public Bounds(Vector3 c, Vector3 s) { center = c; size = s; min = max = c; } }
    public class Sprite : Object { public Bounds bounds => default; public Vector2 pivot => new Vector2(stubPivot.x * rect.width, stubPivot.y * rect.height); public float pixelsPerUnit => stubPpu > 0f ? stubPpu : 16f; public static Sprite Create(Texture2D t, Rect r, Vector2 p, float ppu) => null; public static Sprite Create(Texture2D t, Rect r, Vector2 p, float ppu, uint extrude, SpriteMeshType m) => new Sprite { texture = t, rect = r, stubPivot = p, stubPpu = ppu }; public static Sprite Create(Texture2D t, Rect r, Vector2 p, float ppu, uint extrude, SpriteMeshType m, Vector4 border, bool physics, SecondarySpriteTexture[] secondary) => new Sprite { texture = t, rect = r, stubPivot = p, stubPpu = ppu }; public Vector2 stubPivot; public float stubPpu; public Texture2D texture; public Rect rect; }
    public struct SecondarySpriteTexture { public string name; public Texture2D texture; }
    public class Texture : Object { public int width, height; public FilterMode filterMode; public TextureWrapMode wrapMode; }
    public class Texture2D : Texture { public static Texture2D whiteTexture = null; public Color32[] px; public Texture2D(int w, int h) { width = w; height = h; } public Texture2D(int w, int h, TextureFormat f, bool m) { width = w; height = h; } public Texture2D(int w, int h, TextureFormat f, bool m, bool linear) { width = w; height = h; } public void SetPixel(int x, int y, Color c) {} public void Apply() {} public void Apply(bool updateMipmaps) {} public void Apply(bool updateMipmaps, bool makeNoLongerReadable) {} public void SetPixelData(Color32[] data, int mipLevel, int sourceDataStartIndex = 0) {} public Color GetPixel(int x, int y) => default(Color); public Color32[] GetPixels32() => px; public void SetPixels32(Color32[] p) { px = p; } }
    public enum TextureFormat { RGBA32 }
    public enum FilterMode { Point, Bilinear, Trilinear }
    public class Material : Object { public Color color; public Texture mainTexture; public Material() {} public Material(Shader s) {} public void SetColor(string n, Color c) {} public void SetTexture(string n, Texture t) {} }
    public class Shader : Object { public static Shader Find(string name) => new Shader(); }
    public class Mesh : Object {      // keeps lists like the engine keeps its own copy: writing it again makes no garbage
        readonly List<Vector3> _v = new List<Vector3>(); readonly List<Vector2> _u = new List<Vector2>(); readonly List<int> _t = new List<int>(); static void Put<T>(List<T> to, IList<T> from) { to.Clear(); for (int i = 0; i < from.Count; i++) to.Add(from[i]); }
        public Vector3[] vertices { get => _v.ToArray(); set => Put(_v, value); } public Vector2[] uv { get => _u.ToArray(); set => Put(_u, value); } public int[] triangles { get => _t.ToArray(); set => Put(_t, value); }
        public void SetVertices(List<Vector3> v) => Put(_v, v); readonly List<Vector3> _n = new List<Vector3>(); public Vector3[] normals { get => _n.ToArray(); set => Put(_n, value); } public void SetNormals(List<Vector3> n) => Put(_n, n); static void Part<T>(List<T> to, T[] from, int at, int n) { to.Clear(); for (int i = 0; i < n; i++) to.Add(from[at + i]); } public void SetVertices(Vector3[] v, int at, int n) => Part(_v, v, at, n); public void SetNormals(Vector3[] v, int at, int n) => Part(_n, v, at, n); public void SetUVs(int channel, Vector2[] v, int at, int n) => Part(_u, v, at, n); public void SetTriangles(int[] v, int at, int n, int sub, bool measure) => Part(_t, v, at, n); public Bounds bounds; public void SetUVs(int channel, List<Vector2> u) => Put(_u, u); public void SetTriangles(List<int> t, int sub) => Put(_t, t); readonly List<Color32> _c = new List<Color32>(); public Color32[] colors32 { get => _c.ToArray(); } public void SetColors(Color32[] c, int at, int n) => Part(_c, c, at, n); public void Clear() { _v.Clear(); _u.Clear(); _t.Clear(); _c.Clear(); } public void MarkDynamic() {} public void RecalculateBounds() {} }
    public class MeshFilter : Component { public Mesh sharedMesh; }
    public class MeshRenderer : Renderer {}
    public class Renderer : Component { public int sortingOrder, sortingLayerID; public string sortingLayerName; public bool enabled; public Material sharedMaterial; }
    public enum SpriteDrawMode { Simple, Sliced, Tiled }
    public class SpriteRenderer : Renderer { public Sprite sprite; public Color color; public bool flipX, flipY; public SpriteDrawMode drawMode; public Vector2 size; public SpriteMaskInteraction maskInteraction; }
    public enum SpriteMaskInteraction { None, VisibleInsideMask, VisibleOutsideMask }
    public class SpriteMask : Renderer { public Sprite sprite; public bool isCustomRangeActive; public int frontSortingLayerID, backSortingLayerID, frontSortingOrder, backSortingOrder; }
    public class Camera : Behaviour { public static Camera main; public bool orthographic; public float orthographicSize; public Color backgroundColor; public Vector3 ScreenToWorldPoint(Vector3 v) => v; public Vector3 WorldToScreenPoint(Vector3 v) => v; public float aspect; }
    public class Canvas : Behaviour { public RenderMode renderMode; public int sortingOrder; public Camera worldCamera; public float scaleFactor = 1f; }
    public static class RectTransformUtility { public static bool RectangleContainsScreenPoint(RectTransform r, Vector2 p, Camera c) => false; public static bool ScreenPointToLocalPointInRectangle(RectTransform r, Vector2 p, Camera c, out Vector2 local) { local = p; return true; } }
    public enum RenderMode { ScreenSpaceOverlay, ScreenSpaceCamera, WorldSpace }
    public class Font : Object {}
    public static class PlayerPrefs { public static string GetString(string k, string d = "") => d; public static void SetString(string k, string v) {} public static int GetInt(string k, int d = 0) => d; public static void SetInt(string k, int v) {} public static void Save() {} public static bool HasKey(string k) => false; public static void DeleteKey(string k) {} }
    public static class JsonUtility   // RT 7x: real enough for the save checks - public fields, like Unity's
    {
        static System.Text.Json.JsonSerializerOptions O(bool p) => new System.Text.Json.JsonSerializerOptions { IncludeFields = true, WriteIndented = p };
        public static string ToJson(object o, bool p = false) => o == null ? "" : System.Text.Json.JsonSerializer.Serialize(o, o.GetType(), O(p));
        public static T FromJson<T>(string s) => string.IsNullOrEmpty(s) ? default(T) : System.Text.Json.JsonSerializer.Deserialize<T>(s, O(false));
    }
    public class SerializeField : Attribute {}
    public class HeaderAttribute : Attribute { public HeaderAttribute(string s) {} }
    public class TooltipAttribute : Attribute { public TooltipAttribute(string s) {} }
    public class RangeAttribute : Attribute { public RangeAttribute(float a, float b) {} }
    public class RuntimeInitializeOnLoadMethodAttribute : Attribute { public RuntimeInitializeOnLoadMethodAttribute() {} public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType t) {} }
    public enum RuntimeInitializeLoadType { AfterSceneLoad, BeforeSceneLoad, SubsystemRegistration }
    public class TextAnchor { public static TextAnchor MiddleCenter = new TextAnchor(); }
    public static class Screen { public static int width, height; }
    public class GUIStyleState { public Color textColor; }
    public class GUIStyle { public GUIStyle() {} public GUIStyle(GUIStyle o) {} public TextAnchor alignment; public int fontSize; public GUIStyleState normal = new GUIStyleState(); }
    public class GUISkin { public GUIStyle label = new GUIStyle(); }
    public static class GUI { public static Color color; public static GUISkin skin = new GUISkin(); public static void DrawTexture(Rect r, Texture t) {} public static void Label(Rect r, string s, GUIStyle st) {} }
}
namespace UnityEngine.EventSystems { public class EventSystem : UnityEngine.MonoBehaviour { public static EventSystem current; public bool IsPointerOverGameObject() => false; } public class StandaloneInputModule : UnityEngine.MonoBehaviour {} }
namespace UnityEngine.InputSystem
{
    public class Keyboard { public static Keyboard current; public KeyControl this[Key k] => null; public KeyControl[] allKeys = new KeyControl[0]; public KeyControl escapeKey, leftShiftKey, leftCtrlKey, f10Key, f11Key, spaceKey, enterKey, tabKey, iKey, jKey, mKey, rKey, eKey, fKey, gKey, qKey, cKey, lKey, kKey, oKey, pKey, sKey, tKey, wKey, aKey, dKey, bKey, nKey, vKey, xKey, zKey, hKey, yKey, uKey, digit1Key, digit2Key, digit3Key, digit4Key, digit5Key, digit6Key, f4Key, f5Key, f6Key, f7Key, f8Key, f9Key, f12Key, commaKey, periodKey, slashKey, leftBracketKey, rightBracketKey, leftArrowKey, rightArrowKey, upArrowKey, downArrowKey, f1Key; }
    public class KeyControl { public bool wasPressedThisFrame, isPressed; public Key keyCode; }
    public enum Key { None, Escape = 6, F = 20, G = 21, T = 34, V = 36 }
    public class Mouse { public static Mouse current; public ButtonControl leftButton, rightButton, middleButton; public Vector2Control position, scroll; }
    public class ButtonControl { public bool wasReleasedThisFrame; public bool wasPressedThisFrame, isPressed; }
    public class Vector2Control { public UnityEngine.Vector2 ReadValue() => default(UnityEngine.Vector2); }
}
namespace UnityEngine.InputSystem.UI { public class InputSystemUIInputModule : UnityEngine.MonoBehaviour {} }
namespace UnityEngine.UI
{
    public class Graphic : UnityEngine.Behaviour { public UnityEngine.Color color; public bool raycastTarget; public UnityEngine.RectTransform rectTransform; }
    public class Image : Graphic { public UnityEngine.Sprite sprite; public bool preserveAspect; public enum Type { Simple, Sliced, Tiled, Filled } public enum FillMethod { Horizontal, Vertical, Radial90, Radial180, Radial360 } public enum Origin360 { Bottom, Right, Top, Left } public Type type; public FillMethod fillMethod; public float fillAmount; public int fillOrigin; public bool fillClockwise; }
    public class Text : Graphic { public string text; }
    public class Selectable : UnityEngine.Behaviour { public bool interactable; public Graphic targetGraphic; }
    public class Button : Selectable { public ButtonClickedEvent onClick = new ButtonClickedEvent(); public class ButtonClickedEvent { public void AddListener(Action a) {} public void RemoveAllListeners() {} } }
    public class LayoutGroup : UnityEngine.Behaviour { public RectOffset padding; public UnityEngine.TextAnchor childAlignment; }
    public class HorizontalOrVerticalLayoutGroup : LayoutGroup { public bool childForceExpandHeight, childForceExpandWidth, childControlHeight, childControlWidth; public float spacing; }
    public class VerticalLayoutGroup : HorizontalOrVerticalLayoutGroup {}
    public class HorizontalLayoutGroup : HorizontalOrVerticalLayoutGroup {}
    public class LayoutElement : UnityEngine.Behaviour { public float preferredHeight, preferredWidth, minHeight, flexibleWidth, flexibleHeight; }
    public class ContentSizeFitter : UnityEngine.Behaviour { public FitMode verticalFit, horizontalFit; public enum FitMode { Unconstrained, PreferredSize, MinSize } }
    public class CanvasScaler : UnityEngine.Behaviour { public ScaleMode uiScaleMode; public UnityEngine.Vector2 referenceResolution; public float matchWidthOrHeight; public enum ScaleMode { ConstantPixelSize, ScaleWithScreenSize } }
    public class GraphicRaycaster : UnityEngine.Behaviour {}
    public class ScrollRect : UnityEngine.Behaviour { public UnityEngine.RectTransform content; public bool horizontal, vertical; public float verticalNormalizedPosition; }
    public class Mask : UnityEngine.Behaviour { public bool showMaskGraphic; }
    public class RectMask2D : UnityEngine.Behaviour {}
    public class RectOffset { public RectOffset() {} public RectOffset(int a, int b, int c, int d) {} }
}
namespace UnityEngine.Rendering
{
    public class SortingGroup : UnityEngine.Behaviour { public int sortingOrder; }
    // Batch 35: just enough of URP's Volume framework for ColorGrade
    public class RenderPipelineAsset : UnityEngine.ScriptableObject {}
    public static class GraphicsSettings { public static RenderPipelineAsset currentRenderPipeline; }
    public class VolumeParameter<T> { public T value; public bool overrideState; }
    public class ClampedFloatParameter : VolumeParameter<float> {}
    public class FloatParameter : VolumeParameter<float> {}
    public class ColorParameter : VolumeParameter<UnityEngine.Color> {}
    public class Vector2Parameter : VolumeParameter<UnityEngine.Vector2> {}
    public class Vector4Parameter : VolumeParameter<UnityEngine.Vector4> {}
    public class VolumeComponent : UnityEngine.ScriptableObject { public bool active = true; }
    public class VolumeProfile : UnityEngine.ScriptableObject { public T Add<T>(bool overrides = false) where T : VolumeComponent, new() => new T(); }
    public class Volume : UnityEngine.Behaviour { public bool isGlobal; public float priority; public VolumeProfile profile; }
}
namespace UnityEngine.Rendering.Universal
{
    public class ColorAdjustments : UnityEngine.Rendering.VolumeComponent { public UnityEngine.Rendering.FloatParameter postExposure = new UnityEngine.Rendering.FloatParameter(); public UnityEngine.Rendering.ClampedFloatParameter contrast = new UnityEngine.Rendering.ClampedFloatParameter(), hueShift = new UnityEngine.Rendering.ClampedFloatParameter(), saturation = new UnityEngine.Rendering.ClampedFloatParameter(); public UnityEngine.Rendering.ColorParameter colorFilter = new UnityEngine.Rendering.ColorParameter(); }
    public class LiftGammaGain : UnityEngine.Rendering.VolumeComponent { public UnityEngine.Rendering.Vector4Parameter lift = new UnityEngine.Rendering.Vector4Parameter(), gamma = new UnityEngine.Rendering.Vector4Parameter(), gain = new UnityEngine.Rendering.Vector4Parameter(); }
    public class Vignette : UnityEngine.Rendering.VolumeComponent { public UnityEngine.Rendering.ColorParameter color = new UnityEngine.Rendering.ColorParameter(); public UnityEngine.Rendering.Vector2Parameter center = new UnityEngine.Rendering.Vector2Parameter(); public UnityEngine.Rendering.ClampedFloatParameter intensity = new UnityEngine.Rendering.ClampedFloatParameter(), smoothness = new UnityEngine.Rendering.ClampedFloatParameter(); }
    public class UniversalAdditionalCameraData : UnityEngine.MonoBehaviour { public bool renderPostProcessing; }
    public static class CameraExtensions { public static UniversalAdditionalCameraData GetUniversalAdditionalCameraData(this UnityEngine.Camera c) => new UniversalAdditionalCameraData(); }
}
namespace TMPro
{
    public class TMP_Text : UnityEngine.UI.Graphic { public TMP_FontAsset font; public float characterSpacing, outlineWidth; public UnityEngine.Color32 outlineColor; public string text; public float fontSize; public TextAlignmentOptions alignment; public bool enableWordWrapping; public TextOverflowModes overflowMode; public FontStyles fontStyle; public bool richText; public bool textWrappingMode_dummy; public TextWrappingModes textWrappingMode; }
    public class TextMeshProUGUI : TMP_Text {}
    public class TMP_InputField : UnityEngine.UI.Selectable { public string text; public TMP_Text textComponent; public UnityEngine.UI.Graphic placeholder; public UnityEngine.RectTransform textViewport; public int characterLimit;
        public OnChangeEvent onValueChanged = new OnChangeEvent(); public class OnChangeEvent { public void AddListener(System.Action<string> a) {} } }
    public class TMP_FontAsset : UnityEngine.Object { public static TMP_FontAsset CreateFontAsset(UnityEngine.Font f) => null; }
    public enum TextAlignmentOptions { Left, Center, Right, TopLeft, Top, TopRight, MidlineLeft, Midline, BottomLeft, Bottom, BottomRight, CenterGeoAligned, Justified }
    public enum TextOverflowModes { Overflow, Ellipsis, Truncate, ScrollRect }
    public enum TextWrappingModes { NoWrap, Normal }
    public enum FontStyles { Normal, Bold, Italic }
}
