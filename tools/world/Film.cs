// A strip of small pictures from a second camera close to the hero or the follower, to judge how they move. In Play mode, together with a virtual player:
//   Film.Start("run", 1f, 0.08f, 24) and then await Player.Run("safe")   from second 1 on, every 0.08 s, 24 pictures: builds/check/film-run.png
public static class Film
{
    static string name; static float next, step; static int left, count; static Camera cam; static RenderTexture rt; static Texture2D sheet; static Vector3 from; static string who; const int W = 256, H = 256, Cols = 8;

    // side: where the camera stands, seen from the figure: x to its right, y up, z in front of it.
    public static string Start(string file, float at, float every, int pictures, string figure = "Hero", float x = 2.2f, float y = 0.9f, float z = 0.9f)
    {
        Stop(); name = file; next = at; step = every; left = count = pictures; from = new Vector3(x, y, z); who = figure;
        cam = new GameObject("Film (temporary)").AddComponent<Camera>(); cam.CopyFrom(Camera.main); cam.fieldOfView = 38f; cam.nearClipPlane = 0.05f; cam.enabled = false; rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32); cam.targetTexture = rt;
        sheet = new Texture2D(W * Cols, H * Mathf.CeilToInt(pictures / (float)Cols), TextureFormat.RGB24, false); return "ready";
    }

    public static void Tick(float clock)
    {
        if (!cam || left <= 0 || clock < next) return; next += step;
        var f = GameObject.Find(who).transform; var look = f.GetComponentInChildren<HeroLook>(true); var turn = look ? look.transform.rotation : f.rotation; float tall = look ? 0.5f : 1.1f, far = look ? 1f : 2.1f;
        cam.transform.position = f.position + Vector3.up * tall + turn * (from * far - Vector3.up * tall * 0.5f); cam.transform.LookAt(f.position + Vector3.up * tall); cam.Render();
        int i = count - left--; var old = RenderTexture.active; RenderTexture.active = rt; sheet.ReadPixels(new Rect(0, 0, W, H), i % Cols * W, sheet.height - (i / Cols + 1) * H); RenderTexture.active = old;
        if (left == 0) Stop();
    }

    public static void Stop()
    {
        if (!cam) return; sheet.Apply(); File.WriteAllBytes($"../builds/check/film-{name}.png", sheet.EncodeToPNG()); UnityEngine.Object.Destroy(cam.gameObject); rt.Release(); UnityEngine.Object.Destroy(rt); UnityEngine.Object.Destroy(sheet); cam = null; left = 0;
    }
}
