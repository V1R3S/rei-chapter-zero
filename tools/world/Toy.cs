// Films the rabbit from close by while the virtual player moves it: one sheet of small pictures, so movement can be judged picture by picture.
// Play mode. Examples:
//   await Player.Run("toy run")        stands, starts, runs, stops. Says how far a foot slides while it stands on the ground
//   await Player.Run("toy walk")       the same, slowly
//   await Player.Run("toy turn")       runs and turns around
//   await Player.Run("toy jump")       a throw, the landing and getting up.   "toy hop": a jump on the spot
//   await Player.Run("toy glide")      from high up
//   await Player.Run("toy idle 3")     one of the things it does by itself (ToyActs: 0 to 7, hiding ones 8 to 11). "toy idle": all of them
//   a third word chooses the view: side (default), back, front, top
// The sheet is builds/check/toy-<what>.png, time runs from left to right and from top to bottom.
public static partial class Player
{
    static IEnumerator Toy()
    {
        string[] w = (otherWay ?? "run").Split(' '); string kind = w[0], view = w.Length > 2 ? w[2] : w.Length > 1 && !char.IsDigit(w[1][0]) ? w[1] : "side"; int act = w.Length > 1 && char.IsDigit(w[1][0]) ? int.Parse(w[1]) : -1;
        yield return ToStart(); yield return Wait(3.3f); UnityEngine.Object.FindAnyObjectByType<LightBrain>().IsBlind = true;
        var look = UnityEngine.Object.FindAnyObjectByType<HeroLook>(); var rig = look.GetComponentInChildren<ToyRig>(); const int Size = 380; int Cols = (otherWay ?? "").StartsWith("window") || (otherWay ?? "").StartsWith("giant") ? 8 : 6;
        var go = new GameObject("Toy film") { hideFlags = HideFlags.HideAndDontSave }; var cam = go.AddComponent<Camera>(); cam.CopyFrom(Camera.main); cam.enabled = false; cam.fieldOfView = 17f; cam.nearClipPlane = 0.1f; var rt = new RenderTexture(Size, Size, 24, RenderTextureFormat.ARGB32); cam.targetTexture = rt;
        go.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>().renderPostProcessing = true; var tiles = new List<Color32[]>();
        Vector3 from = view == "back" ? new Vector3(0.5f, 0.9f, -3.6f) : view == "front" ? new Vector3(-0.5f, 0.8f, 3.6f) : view == "top" ? new Vector3(0f, 4.2f, -0.4f) : new Vector3(3.7f, 0.7f, 0.3f);
        Quaternion ahead = Quaternion.LookRotation(hero.Facing); float worstSlide = 0f, push = 1f; var footBefore = new Vector3[2]; var wasDown = new bool[2]; int frame = 0;
        IEnumerator Shoot(float seconds, int every = 3, bool follow = true)
        {
            int n = Mathf.RoundToInt(seconds * fps);
            for (int i = 0; i < n; i++)
            {
                yield return null;
                // A foot that stands must not move over the ground.
                for (int f = 0; f < 2; f++) { var foot = rig[f == 0 ? Bone.FootL : Bone.FootR].position; bool down = look.FootStands(f); down &= new Vector2(hero.Velocity.x, hero.Velocity.z).magnitude > hero.Settings.runSpeed * push * 0.95f; /* while it brakes it may skid: that is what a stop on wet stone looks like */ if (down && wasDown[f]) worstSlide = Mathf.Max(worstSlide, new Vector2(foot.x - footBefore[f].x, foot.z - footBefore[f].z).magnitude / Dt); footBefore[f] = foot; wasDown[f] = down; }
                if (frame++ % every != 0) continue;
                if (follow) ahead = Quaternion.Slerp(ahead, Quaternion.LookRotation(kind == "turn" ? Vector3.forward : hero.Facing), 0.2f);
                Vector3 mid = Pos + Vector3.up * 0.52f; go.transform.position = mid + ahead * from; go.transform.LookAt(mid); cam.Render();
                var old = RenderTexture.active; RenderTexture.active = rt; var tex = new Texture2D(Size, Size, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Size, Size), 0, 0); RenderTexture.active = old; tiles.Add(tex.GetPixels32()); UnityEngine.Object.Destroy(tex);
            }
        }
        if (kind == "giant")
        {
            // "toy giant": the giant for 24 seconds through a long lens, two pictures a second, while the rabbit runs into the open and gets seen.
            var brain = UnityEngine.Object.FindAnyObjectByType<LightBrain>(); brain.IsBlind = false; cam.fieldOfView = 15f; cam.farClipPlane = 1500f; int n = Mathf.RoundToInt(24f * fps); stick = Vector2.up;
            for (int i = 0; i < n; i++)
            {
                yield return null; if (i == 240) stick = Vector2.zero; if (i == 600) stick = Vector2.up; if (i % 30 != 0) continue;
                go.transform.position = Pos + Vector3.up * 5f; go.transform.LookAt(brain.Lamp + Vector3.down * 9f); cam.Render();
                var old = RenderTexture.active; RenderTexture.active = rt; var tex = new Texture2D(Size, Size, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Size, Size), 0, 0); RenderTexture.active = old; tiles.Add(tex.GetPixels32()); UnityEngine.Object.Destroy(tex);
                log.AppendLine($"   {i / 60f:0.0} s: light {brain.State}");
            }
            stick = Vector2.zero;
        }
        else if (kind == "window")
        {
            // "toy window 3": the shadow play in the window of house 3, half a minute, two pictures a second. The rabbit stands in front of it.
            var who = GameObject.Find("World").transform.Find("Village lights/House " + Mathf.Max(act, 1)).GetComponentInChildren<Dweller>(true); Vector3 out_ = -who.transform.forward, at = who.transform.position;
            float ground = Map.Height(at.x + out_.x * 6f, at.z + out_.z * 6f, at.y + 3f); hero.Teleport(new Vector3(at.x + out_.x * 6f, (float.IsNaN(ground) ? at.y - 2f : ground) + 0.1f, at.z + out_.z * 6f)); yield return Wait(0.3f);
            cam.fieldOfView = 26f; int n = Mathf.RoundToInt(30f * fps);
            for (int i = 0; i < n; i++)
            {
                yield return null; if (i % 30 != 0) continue;
                go.transform.position = at + out_ * 3.4f + Vector3.up * 0.5f; go.transform.LookAt(at + Vector3.up * 0.5f); cam.Render();
                var old = RenderTexture.active; RenderTexture.active = rt; var tex = new Texture2D(Size, Size, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Size, Size), 0, 0); RenderTexture.active = old; tiles.Add(tex.GetPixels32()); UnityEngine.Object.Destroy(tex);
            }
        }
        else if (kind == "run" || kind == "walk")
        {
            push = kind == "walk" ? 0.4f : 1f; yield return Shoot(0.3f); stick = Vector2.up * push; yield return Shoot(kind == "walk" ? 1.6f : 0.9f, kind == "walk" ? 3 : 2); stick = Vector2.zero; yield return Shoot(0.5f, 2);
            log.AppendLine($"  a foot on the ground slid at most {worstSlide:0.00} m/s while the rabbit went up to {hero.Settings.runSpeed * push:0.0} m/s");
        }
        else if (kind == "turn") { stick = Vector2.up; yield return Shoot(0.7f); stick = Vector2.left; yield return Shoot(0.5f, 2); stick = Vector2.down; yield return Shoot(0.6f, 2); stick = Vector2.zero; yield return Shoot(0.3f); }
        else if (kind == "jump") { stick = Vector2.up; yield return Shoot(0.5f, 4); jump = true; yield return Shoot(0.25f, 2); jump = false; yield return Shoot(1.5f, 2); stick = Vector2.zero; yield return Shoot(0.3f); }
        else if (kind == "hop") { yield return Shoot(0.2f); jump = true; yield return Shoot(0.3f, 2); jump = false; yield return Shoot(1.0f, 2); }
        else if (kind == "glide") { hero.canGlide = true; hero.Teleport(Pos + Vector3.up * 9f); yield return Shoot(0.2f); jump = true; stick = Vector2.up; yield return Shoot(2.2f, 4); jump = false; stick = Vector2.zero; yield return Shoot(1.2f, 4); }
        else if (kind == "idle")
        {
            for (int a = act < 0 ? 0 : act; a < (act < 0 ? ToyActs.All : act + 1); a++) { look.Play(a, a >= ToyActs.Peeks); int n = 0; yield return Shoot(0.1f, 6); while (look.ActNow == a && n++ < 60) yield return Shoot(0.1f, 6); yield return Shoot(0.4f, 6); while (tiles.Count % Cols != 0) tiles.Add(new Color32[Size * Size]); }
        }
        else { yield return Shoot(float.TryParse(kind, out float s) ? s : 2f, 6); }
        int rows = Mathf.CeilToInt(tiles.Count / (float)Cols); var sheet = new Texture2D(Cols * Size, rows * Size, TextureFormat.RGB24, false); var blank = new Color32[Cols * Size * rows * Size]; sheet.SetPixels32(blank);
        for (int i = 0; i < tiles.Count; i++) sheet.SetPixels32(i % Cols * Size, (rows - 1 - i / Cols) * Size, Size, Size, tiles[i]);
        sheet.Apply(); string file = $"toy-{kind}{(act >= 0 ? "-" + act : "")}{(view != "side" ? "-" + view : "")}.png"; File.WriteAllBytes(Application.dataPath + "/../../builds/check/" + file, sheet.EncodeToPNG());
        UnityEngine.Object.Destroy(sheet); cam.targetTexture = null; UnityEngine.Object.Destroy(go); rt.Release(); log.AppendLine($"  {tiles.Count} pictures in builds/check/{file}");
    }
}
