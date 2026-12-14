// PlayLog.cs
//
// Part of Classroom Tools. Lives in  Assets/Editor/ClassroomTools/.
//
// Notes how each Play ends, so End Day can send it to EduDash with the day log.
// It never writes to the Console and never stops Play: anything that goes wrong
// is written once to Library/ClassroomTools/playlog-errors.txt.
//
// When the game clock stops during Play (Time.timeScale goes from above 0 to 0), the ending
// is read from the game's own state, never from the message it printed:
//   mg1   a CoinCollector in the scene: coins >= coinsToWin is a win ("coins"),
//         seconds > timeLimit is a lose ("clock"). Missing or renamed fields: nothing.
//   mg2   a GetAcross in the scene: its Collider2D touching an object tagged Goal is a
//         win ("goal"), tagged Enemy is a lose ("enemy").
//   call  Game.Win() or Game.Lose() from the Game building block, at any time ("call").
// Each kind is noted at most once per Play. A run is one Play, with its own id.
// Entries wait in Library/ClassroomTools/playlog.txt until EduDash answers a send with a 2xx.
// The microgame scripts and Game.cs live in the student's assemblies, which this Editor-only
// assembly can't reference, so everything about them is found by name.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ClassroomTools
{
    public static class PlayLog
    {
        public class Entry
        {
            public bool sent;
            public string kind, ending, how, run, at, scene;
        }

        // Caps from the payload contract and for the file itself.
        public const int SendCap = 200, KeepCap = 1000, ErrorCap = 50;
        // OnTriggerEnter2D fires within Unity's contact offset (0.01 by default), so a small gap still counts.
        public const float TouchGap = 0.05f;

        // Under Library/, which survives restarts and stays out of git. Tests point it elsewhere.
        public static string Folder = Path.Combine("Library", "ClassroomTools");
        static string StorePath => Path.Combine(Folder, "playlog.txt");
        static string ErrorPath => Path.Combine(Folder, "playlog-errors.txt");

        // The current run; null outside Play.
        static string run;
        static float lastScale;
        static bool broken;
        static readonly HashSet<string> noted = new HashSet<string>();
        static readonly HashSet<string> errors = new HashSet<string>();

        public static string Run => run;

        [InitializeOnLoadMethod]
        static void Hook()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            EditorApplication.update += Tick;
            // A script reload during Play loses the run: start a new one.
            if (EditorApplication.isPlaying) StartRun();
        }

        static void OnPlayModeChanged(PlayModeStateChange change)
        {
            try
            {
                if (change == PlayModeStateChange.EnteredPlayMode) StartRun();
                else if (change == PlayModeStateChange.ExitingPlayMode || change == PlayModeStateChange.EnteredEditMode) run = null;
            }
            catch (Exception e) { Note("play mode", e); }
        }

        public static void StartRun()
        {
            run = Guid.NewGuid().ToString("N").Substring(0, 10);
            noted.Clear();
            broken = false;
            lastScale = Time.timeScale;
        }

        static void Tick()
        {
            if (run == null || broken) return;
            try
            {
                if (!EditorApplication.isPlaying) { run = null; return; }
                float scale = Time.timeScale;
                if (lastScale > 0f && scale == 0f) ClockStopped();
                lastScale = scale;
                CheckCall();
            }
            catch (Exception e)
            {
                // One failure ends watching for this run, so a broken check can't cost a frame every frame.
                broken = true;
                Note("tick", e);
            }
        }

        // ---- Deciding ------------------------------------------------------

        static void ClockStopped()
        {
            foreach (MonoBehaviour mb in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (mb == null) continue;
                Type t = mb.GetType();
                if (!noted.Contains("mg1") && Is(t, "CoinCollector"))
                {
                    string ending = CoinEnding(mb, out string how);
                    if (ending != null) Record("mg1", ending, how, mb.gameObject.scene.path);
                }
                if (!noted.Contains("mg2") && Is(t, "GetAcross"))
                {
                    string ending = OverlapEnding(mb.gameObject, out string how);
                    if (ending != null) Record("mg2", ending, how, mb.gameObject.scene.path);
                }
            }
        }

        static bool Is(Type t, string name)
        {
            for (; t != null; t = t.BaseType) if (t.Name == name) return true;
            return false;
        }

        // "win", "lose", or null when the fields are missing or the state isn't exactly one of the two.
        public static string CoinEnding(Component c, out string how)
        {
            how = null;
            if (!Number(c, "coins", out double coins) || !Number(c, "coinsToWin", out double toWin) ||
                !Number(c, "seconds", out double seconds) || !Number(c, "timeLimit", out double limit)) return null;
            bool won = coins >= toWin, lost = seconds > limit;
            if (won == lost) return null;
            how = won ? "coins" : "clock";
            return won ? "win" : "lose";
        }

        static bool Number(object o, string field, out double value)
        {
            value = 0;
            FieldInfo f = null;
            for (Type t = o.GetType(); t != null && f == null; t = t.BaseType)
                f = t.GetField(field, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            object v = f?.GetValue(o);
            if (v is int i) value = i;
            else if (v is float fl) value = fl;
            else if (v is double d) value = d;
            else if (v is long l) value = l;
            else return false;
            return true;
        }

        static Type collider2D;
        static MethodInfo distance;

        // "win" when a Collider2D on the object touches one tagged Goal, "lose" for Enemy, null for neither or both.
        // By reflection, so Classroom Tools still compiles in a project without the 2D physics module.
        public static string OverlapEnding(GameObject player, out string how)
        {
            how = null;
            collider2D ??= Type.GetType("UnityEngine.Collider2D, UnityEngine.Physics2DModule");
            if (collider2D == null) return null;
            distance ??= collider2D.GetMethod("Distance", new[] { collider2D });
            if (distance == null) return null;

            bool goal = false, enemy = false;
            Component[] mine = player.GetComponents(collider2D);
            foreach (UnityEngine.Object o in UnityEngine.Object.FindObjectsByType(collider2D, FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                var other = o as Component;
                if (other == null || !((Behaviour)other).isActiveAndEnabled || other.gameObject == player) continue;
                string tag = other.gameObject.tag;
                if (tag != "Goal" && tag != "Enemy") continue;
                foreach (Component c in mine)
                {
                    if (!((Behaviour)c).isActiveAndEnabled || !Touching(c, other)) continue;
                    if (tag == "Goal") goal = true;
                    else enemy = true;
                }
            }
            if (goal == enemy) return null;
            how = goal ? "goal" : "enemy";
            return goal ? "win" : "lose";
        }

        static bool Touching(Component a, Component b)
        {
            object d = distance.Invoke(a, new object[] { b });
            Type t = d.GetType();
            if (!(bool)t.GetProperty("isValid").GetValue(d)) return false;
            return (bool)t.GetProperty("isOverlapped").GetValue(d) || (float)t.GetProperty("distance").GetValue(d) <= TouchGap;
        }

        static FieldInfo gameEnding;
        static bool gameLooked;

        // Game.ending from the Game building block: "win" or "lose" once Game.Win() or Game.Lose() ran this Play.
        static void CheckCall()
        {
            if (noted.Contains("call")) return;
            if (!gameLooked)
            {
                gameLooked = true;
                gameEnding = FindGameEnding();
            }
            if (gameEnding == null) return;
            string ending = gameEnding.GetValue(null) as string;
            if (ending == "win" || ending == "lose") Record("call", ending, "call", SceneManager.GetActiveScene().path);
        }

        // A class named Game with a static string ending and static Win() and Lose(), so a student's own Game class doesn't count.
        static FieldInfo FindGameEnding()
        {
            foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type t;
                try { t = a.GetType("Game", false); }
                catch (Exception) { continue; }
                if (t == null) continue;
                const BindingFlags S = BindingFlags.Public | BindingFlags.Static;
                FieldInfo f = t.GetField("ending", S);
                if (f != null && f.FieldType == typeof(string) && t.GetMethod("Win", S, null, Type.EmptyTypes, null) != null &&
                    t.GetMethod("Lose", S, null, Type.EmptyTypes, null) != null) return f;
            }
            return null;
        }

        // ---- The file ------------------------------------------------------

        static string Clean(string s) => (s ?? "").Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');

        static string Line(Entry e) =>
            (e.sent ? "1" : "0") + "\t" + Clean(e.kind) + "\t" + Clean(e.ending) + "\t" + Clean(e.how) + "\t" + Clean(e.run) + "\t" + Clean(e.at) + "\t" + Clean(e.scene);

        static void Record(string kind, string ending, string how, string scene)
        {
            noted.Add(kind);
            var e = new Entry { kind = kind, ending = ending, how = how, run = run, scene = scene,
                at = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture) };
            try
            {
                Directory.CreateDirectory(Folder);
                File.AppendAllText(StorePath, Line(e) + "\n");
            }
            catch (Exception ex) { Note("record", ex); }
        }

        public static List<Entry> Entries()
        {
            var list = new List<Entry>();
            if (!File.Exists(StorePath)) return list;
            foreach (string line in File.ReadAllLines(StorePath))
            {
                string[] p = line.Split('\t');
                if (p.Length != 7) continue;
                list.Add(new Entry { sent = p[0] == "1", kind = p[1], ending = p[2], how = p[3], run = p[4], at = p[5], scene = p[6] });
            }
            return list;
        }

        static void Save(List<Entry> list)
        {
            // Old sent entries go first when the file is full; unsent ones are never dropped here.
            int extra = list.Count - KeepCap;
            for (int i = 0; i < list.Count && extra > 0;)
            {
                if (list[i].sent) { list.RemoveAt(i); extra--; }
                else i++;
            }
            var b = new StringBuilder();
            foreach (Entry e in list) b.Append(Line(e)).Append('\n');
            Directory.CreateDirectory(Folder);
            string tmp = StorePath + ".tmp";
            File.WriteAllText(tmp, b.ToString());
            if (File.Exists(StorePath)) File.Delete(StorePath);
            File.Move(tmp, StorePath);
        }

        // ",\"endings\":[...]" for the oldest unsent entries (up to SendCap), or "" when there are none
        // or anything fails: a bug here must never cost End Day its body. sending identifies them for MarkSent.
        public static string Unsent(out List<string> sending)
        {
            sending = new List<string>();
            try
            {
                var parts = new List<string>();
                foreach (Entry e in Entries())
                {
                    if (e.sent) continue;
                    if (parts.Count >= SendCap) break;
                    parts.Add("{\"kind\":" + DayLog.Json(e.kind) + ",\"ending\":" + DayLog.Json(e.ending) + ",\"how\":" + DayLog.Json(e.how) +
                              ",\"scene\":" + DayLog.Json(e.scene) + ",\"run\":" + DayLog.Json(e.run) + ",\"at\":" + DayLog.Json(e.at) + "}");
                    sending.Add(Key(e));
                }
                return parts.Count == 0 ? "" : ",\"endings\":[" + string.Join(",", parts) + "]";
            }
            catch (Exception e)
            {
                Note("unsent", e);
                sending.Clear();
                return "";
            }
        }

        static string Key(Entry e) => e.run + "\t" + e.kind + "\t" + e.at;

        // Called only after EduDash answered the send with a 2xx.
        public static void MarkSent(List<string> sent)
        {
            if (sent == null || sent.Count == 0) return;
            try
            {
                var keys = new HashSet<string>(sent);
                List<Entry> list = Entries();
                foreach (Entry e in list) if (keys.Contains(Key(e))) e.sent = true;
                Save(list);
            }
            catch (Exception e) { Note("mark sent", e); }
        }

        // Each distinct error once: once per editor session, and once in the file.
        public static void Note(string where, Exception e)
        {
            try
            {
                string key = where + ": " + e.GetType().Name + ": " + Clean(e.Message);
                if (!errors.Add(key)) return;
                if (File.Exists(ErrorPath))
                {
                    string[] lines = File.ReadAllLines(ErrorPath);
                    if (lines.Length >= ErrorCap) return;
                    foreach (string l in lines) if (l.EndsWith(" " + key, StringComparison.Ordinal)) return;
                }
                Directory.CreateDirectory(Folder);
                File.AppendAllText(ErrorPath, DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture) + " " + key + "\n");
            }
            catch (Exception)
            {
                // Nowhere left to write it, and the Console is off limits.
            }
        }
    }
}
