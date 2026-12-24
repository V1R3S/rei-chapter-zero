// One thing of the world from four sides, close up, in the light of its place: for the hunt for cheap-looking things.
//   tools/world/run.sh 'Map.Portraits("market", "Foreign_Counter;Foreign_Well;Log_Pile", "Village")'  ->  builds/check/portrait-market.png
// A name is the beginning of the name of an object in the scene. A row for each thing, the camera walks around it.
public static partial class Map
{
    public static string Portraits(string file, string names, string cameraPlace = "Village", int width = 640)
    {
        var wanted = names.Split(';').Select(n => n.Trim()).Where(n => n.Length > 0).ToArray(); int W = width, H = width * 3 / 4, cols = 4, rows = wanted.Length; var sb = new StringBuilder();
        var go = new GameObject("Portrait (temporary)") { hideFlags = HideFlags.HideAndDontSave }; var rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32); var tex = new Texture2D(W * cols, H * rows, TextureFormat.RGB24, false);
        var heroes = UnityEngine.Object.FindObjectsByType<HeroMove>(FindObjectsInactive.Exclude).SelectMany(h => h.GetComponentsInChildren<Renderer>()).Where(r => r.enabled).ToArray(); var back = OnlyLikeInGame(cameraPlace);
        try
        {
            var cam = go.AddComponent<Camera>(); if (Camera.main) cam.CopyFrom(Camera.main); var night = UnityEngine.Object.FindAnyObjectByType<Night>(); if (night) night.Tell(); if (Camera.main) go.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>().renderPostProcessing = true; cam.targetTexture = rt; cam.fieldOfView = 38f;
            var all = GameObject.Find("World").GetComponentsInChildren<Transform>(false);
            for (int r = 0; r < rows; r++)
            {
                bool isHero = wanted[r] == "Hero"; var thing = isHero ? UnityEngine.Object.FindAnyObjectByType<HeroLook>().transform : all.FirstOrDefault(t => t.name.StartsWith(wanted[r], StringComparison.OrdinalIgnoreCase) && t.GetComponentsInChildren<Renderer>().Any(x => x.enabled && !(x is ParticleSystemRenderer)));
                if (!thing) { sb.AppendLine($"row {r + 1}: nothing in the scene begins with \"{wanted[r]}\""); continue; }
                foreach (var h in heroes) h.enabled = isHero;
                var parts = thing.GetComponentsInChildren<Renderer>().Where(x => x.enabled && !(x is ParticleSystemRenderer)).ToArray(); var box = parts[0].bounds; foreach (var part in parts) box.Encapsulate(part.bounds);
                float far = Mathf.Max(box.size.x, box.size.y, box.size.z) * 1.25f + 1.2f; Shader.SetGlobalVector("_ReiHero", new Vector4(box.center.x, box.center.y, box.center.z, 0f)); LikeGlows(box.center, cameraPlace);
                for (int c = 0; c < cols; c++)
                {
                    var from = box.center + Quaternion.Euler(16f, 35f + c * 90f, 0f) * Vector3.back * far; go.transform.SetPositionAndRotation(from, Quaternion.LookRotation(box.center - from)); cam.Render();
                    var old = RenderTexture.active; RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, W, H), c * W, (rows - 1 - r) * H); RenderTexture.active = old;
                }
                sb.AppendLine($"row {r + 1}: {thing.name} at ({box.center.x:0.0}, {box.center.y:0.0}, {box.center.z:0.0}), {box.size.x:0.0} x {box.size.y:0.0} x {box.size.z:0.0} m");
            }
            tex.Apply(); Directory.CreateDirectory("../builds/check"); File.WriteAllBytes($"../builds/check/portrait-{file}.png", tex.EncodeToPNG());
        }
        finally { back(); foreach (var h in heroes) h.enabled = true; Shader.SetGlobalFloat("_ReiGlowCount", 0f); Shader.SetGlobalFloat("_ReiInside", 0f); Shader.SetGlobalVector("_ReiHero", Vector4.zero); UnityEngine.Object.DestroyImmediate(go); rt.Release(); UnityEngine.Object.DestroyImmediate(rt); UnityEngine.Object.DestroyImmediate(tex); }
        return sb.ToString();
    }
}
