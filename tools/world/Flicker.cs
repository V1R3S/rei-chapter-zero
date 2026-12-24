// Flicker is what you see when the camera moves a hair and a patch of the picture jumps. This measures it without playing:
// three pictures through the player's camera, a thirtieth of a degree apart, like three frames of a slow turn. A point "pops"
// when the middle picture differs from both others while those two agree. Nothing moves in the Editor (no rain, no time),
// so everything that pops is the picture's own fault: two layers of ground on each other, a shadow that crawls, a glint.
//   tools/world/run.sh 'Map.Flicker("title", "0,1", "0,6,-6")'            ->  popping points per view, picture builds/check/flicker-title.png
//   tools/world/run.sh 'Map.Flicker("try", "0,1", "0", without: "stones")'  the same with one thing switched off, to find the cause:
//      "blur": no depth of field and no other finishing, "keep": also writes the three pictures of the worst view, flicker-NAME-0.png ...
//      "name:Crafted Top" (last): everything with this in its name,
//      "stones": what Craft lays on ways, "path": the ways under them, "shadows", "near": the camera cuts from 1 m instead of 0.1 m
public static partial class Map
{
    public static string Flicker(string file, string places, string yaws, string cameraPlace = "Village", string without = "", int width = 1280, float hair = 0.033f)
    {
        var turns = yaws.Split(',').Select(float.Parse).ToArray(); var spots = places.Split(';').Select(p => p.Split(',').Select(float.Parse).ToArray()).ToArray(); int W = width, H = width * 9 / 16;
        var settings = Load<CameraSettings>("Settings/CameraSettings.asset"); int mask = (1 << Cover) | (1 << Ground); var sb = new StringBuilder(); var go = new GameObject("Flicker (temporary)") { hideFlags = HideFlags.HideAndDontSave };
        var rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32); var shot = new Texture2D(W, H, TextureFormat.RGB24, false); var sheet = new Texture2D(W, H * 2, TextureFormat.RGB24, false); var back = OnlyLikeInGame(cameraPlace);
        string named = without.Contains("name:") ? without.Substring(without.IndexOf("name:") + 5) : null; var weather = GameObject.Find("World").transform.Find("Weather"); bool rained = weather && weather.gameObject.activeSelf; if (rained) weather.gameObject.SetActive(false); /* rain is made to flicker: it would drown everything else */ var off = new List<Renderer>(); var lights = new List<(Light, LightShadows)>(); int worst = -1;
        foreach (var r in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude)) { if (!r.enabled || !r.sharedMaterial) continue; bool stone = r.name.EndsWith(", stones") || r.name.EndsWith(", slabs") || r.name.EndsWith(", asphalt"); if (without.Contains("stones") && stone || without.Contains("path") && (r.sharedMaterial.name == "Grey_Path" || r.sharedMaterial.name == "Grey_Low") || named != null && r.name.Contains(named)) { r.enabled = false; off.Add(r); } }
        if (without.Contains("shadows")) foreach (var l in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude)) { lights.Add((l, l.shadows)); l.shadows = LightShadows.None; }
        try
        {
            var cam = go.AddComponent<Camera>(); if (Camera.main) cam.CopyFrom(Camera.main); if (without.Contains("near")) cam.nearClipPlane = 1f; var night = UnityEngine.Object.FindAnyObjectByType<Night>(); if (night) night.Tell(); go.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>().renderPostProcessing = !without.Contains("blur"); cam.targetTexture = rt; Physics.SyncTransforms();
            sb.Append($"near {cam.nearClipPlane} m, far {cam.farClipPlane} m, {off.Count} things off");
            foreach (var spot in spots) foreach (float yaw in turns)
            {
                float x = spot[0], z = spot[1]; if (!Physics.Raycast(new Vector3(x, spot.Length > 2 ? spot[2] : 85f, z), Vector3.down, out var g, 80f, mask)) { sb.Append($"\n  no ground {x},{z}"); continue; }
                var f = g.point; var place = settings.At(z); Shader.SetGlobalVector("_ReiHero", new Vector4(f.x, f.y + 0.6f, f.z, 1f)); LikeGlows(f, cameraPlace); var three = new Color32[3][];
                for (int k = 0; k < 3; k++)
                {
                    float at = yaw + (k - 1) * hair; var o = Quaternion.Euler(0f, at, 0f) * new Vector3(0f, place.above, -place.behind); go.transform.SetPositionAndRotation(f + o, Quaternion.Euler(place.down, at, 0f)); cam.fieldOfView = place.lens; cam.Render();
                    var old = RenderTexture.active; RenderTexture.active = rt; shot.ReadPixels(new Rect(0, 0, W, H), 0, 0); RenderTexture.active = old; three[k] = shot.GetPixels32();
                }
                int pops = 0; var map = new Color32[W * H]; int D(Color32 a, Color32 b) => Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b);
                for (int i = 0; i < map.Length; i++) { int ab = D(three[0][i], three[1][i]), bc = D(three[1][i], three[2][i]), ac = D(three[0][i], three[2][i]); bool pop = Mathf.Min(ab, bc) - ac > 36; if (pop) pops++; map[i] = pop ? new Color32(255, 255, 255, 255) : new Color32((byte)(three[1][i].r / 5), (byte)(three[1][i].g / 5), (byte)(three[1][i].b / 5), 255); }
                sb.Append($"\n  ({x}, {z}) looking {yaw}: {pops} points pop, {pops * 100f / map.Length:0.000} % of the picture");
                if (pops > worst) { worst = pops; sheet.SetPixels32(0, H, W, H, three[1]); sheet.SetPixels32(0, 0, W, H, map); if (without.Contains("keep")) for (int k = 0; k < 3; k++) { shot.SetPixels32(three[k]); shot.Apply(); File.WriteAllBytes($"../builds/check/flicker-{file}-{k}.png", shot.EncodeToPNG()); } }
            }
            sheet.Apply(); Directory.CreateDirectory("../builds/check"); File.WriteAllBytes($"../builds/check/flicker-{file}.png", sheet.EncodeToPNG());
        }
        finally { back(); if (rained) weather.gameObject.SetActive(true); foreach (var r in off) r.enabled = true; foreach (var (l, s) in lights) l.shadows = s; Shader.SetGlobalFloat("_ReiGlowCount", 0f); Shader.SetGlobalFloat("_ReiInside", 0f); Shader.SetGlobalVector("_ReiHero", Vector4.zero); UnityEngine.Object.DestroyImmediate(go); rt.Release(); UnityEngine.Object.DestroyImmediate(rt); UnityEngine.Object.DestroyImmediate(shot); UnityEngine.Object.DestroyImmediate(sheet); }
        return sb.ToString();
    }
}
