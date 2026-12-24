// A picture from any spot, without Play mode: Map.Spot("name", x,y,z, looksAtX,Y,Z, lens) saves builds/check/spot-name.png. For finding the place of a camera.
public static partial class Map
{
    public static string Spot(string name, float x, float y, float z, float tx, float ty, float tz, float lens = 45f)
    {
        var go = new GameObject("Spot (temporary)"); var cam = go.AddComponent<Camera>(); cam.CopyFrom(Camera.main); cam.fieldOfView = lens; go.transform.position = new Vector3(x, y, z); go.transform.LookAt(new Vector3(tx, ty, tz)); var rt = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32); cam.targetTexture = rt; cam.aspect = 1280f / 720f;
        cam.Render(); var old = RenderTexture.active; RenderTexture.active = rt; var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply(); RenderTexture.active = old; cam.targetTexture = null;
        string path = System.IO.Path.GetFullPath(Application.dataPath + "/../../builds/check/spot-" + name + ".png"); File.WriteAllBytes(path, tex.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(tex); UnityEngine.Object.DestroyImmediate(rt); UnityEngine.Object.DestroyImmediate(go); return path;
    }
}
