// ScriptsWindow.cs
//
// Part of Classroom Tools. Lives in  Assets/Editor/ClassroomTools/.
//
// Tools > Classroom > Add Scripts... lists the game scripts on the class portal. Add puts a
// script in Assets/Scripts/ along with the scripts it needs. The window shows which version you
// have and lets you update: scripts with updates sit at the top, and a search box filters the list.
// If you changed a script, Replace... saves your copy as a .mine.txt file and in git first. Start Day
// names your scripts that have updates.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

namespace ClassroomTools
{
    public class ScriptsWindow : EditorWindow
    {
        // Copied from Updater/Updater.cs, which must never be referenced from this assembly.
        const string DefaultBaseUrl = "https://portal.ogdenlab.local/unity/";
        const string UrlFile = "UserSettings/ClassroomTools-update-url.txt";
        const string CachePath = "Library/ClassroomTools/scripts.json";
        const string ToolDir = "Assets/Editor/ClassroomTools/";
        const string CheckedKey = "ClassroomTools.ScriptsChecked";
        const string Hidden = "Autosave.cs"; // Classroom Tools already does what it does.

        // JsonUtility ignores undeclared keys, so "courses" (a string on one entry) is left out.
        [Serializable] public class Manifest { public Script[] scripts; }
        [Serializable] public class Script { public string file, title, group, description, setup, version, sha256; public string[] requires; public Change[] changes; public HistoryEntry[] history; }
        [Serializable] public class Change { public string version, note, breaking; }
        [Serializable] public class HistoryEntry { public string version, body; }

        public enum State { NotInstalled, UpToDate, Update, Changed, Duplicate }

        static Manifest current;
        static string[] stale; // null until counted

        static string BaseUrl
        {
            get
            {
                string url = DefaultBaseUrl;
                try
                {
                    string line = File.Exists(UrlFile) ? File.ReadLines(UrlFile).FirstOrDefault() : null;
                    if (!string.IsNullOrWhiteSpace(line)) url = line.Trim();
                }
                catch (IOException) { }
                return url.EndsWith("/") ? url : url + "/";
            }
        }

        // The ?user= value is the Windows name DayLog sends as windowsUser. A file:// URL gets no query.
        static string Url(string rel)
        {
            string url = BaseUrl + rel;
            bool web = url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
            return web ? url + "?user=" + UnityWebRequest.EscapeURL(Environment.UserName) : url;
        }

        static bool Wait(UnityWebRequest req)
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();
            while (!req.isDone && clock.Elapsed.TotalSeconds < 10) Thread.Sleep(10);
            return req.isDone;
        }

        // Not a static constructor: Unity builds a docked window before load callbacks run, so a static
        // constructor ran inside the window's constructor, where isBatchMode throws. That broke the type for
        // the whole session (a blank window, errors from Start Day).
        [InitializeOnLoadMethod]
        static void CheckOnLoad()
        {
            if (Application.isBatchMode || SessionState.GetBool(CheckedKey, false)) return;
            SessionState.SetBool(CheckedKey, true);
            // Refreshes the cache and the Start Day count without opening anything.
            EditorApplication.delayCall += () => Fetch((m, e) => { });
        }

        // ---- Fetching ----

        public static void Fetch(Action<Manifest, string> done)
        {
            UnityWebRequest req;
            try
            {
                req = UnityWebRequest.Get(Url("manifest.json"));
                req.timeout = 5;
                req.SendWebRequest();
            }
            catch (Exception e) { done(null, e.Message); return; }

            // A -quit batchmode run exits before EditorApplication.update ticks, so it waits here instead.
            if (Application.isBatchMode)
            {
                Wait(req);
                Fetched(req, done);
                return;
            }

            // Never block the editor on the portal: off campus the name does not resolve. Give up after 10 s.
            double start = EditorApplication.timeSinceStartup;
            EditorApplication.CallbackFunction poll = null;
            poll = () =>
            {
                if (!req.isDone && EditorApplication.timeSinceStartup - start < 10) return;
                EditorApplication.update -= poll;
                Fetched(req, done);
            };
            EditorApplication.update += poll;
        }

        static void Fetched(UnityWebRequest req, Action<Manifest, string> done)
        {
            Manifest m = null;
            string error = null;
            try
            {
                if (!req.isDone) { req.Abort(); error = "no answer in 10 seconds"; }
                else if (req.result != UnityWebRequest.Result.Success) error = req.error;
                else
                {
                    string json = req.downloadHandler.text;
                    m = JsonUtility.FromJson<Manifest>(json);
                    if (m == null || m.scripts == null) { m = null; error = "no scripts in manifest"; }
                    else
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(CachePath));
                        File.WriteAllText(CachePath, json);
                        current = m;
                        stale = null;
                    }
                }
            }
            catch (Exception e) { m = null; error = e.Message; }
            finally { req.Dispose(); }
            done(m, error);
        }

        static Manifest Cached()
        {
            if (current != null) return current;
            try { if (File.Exists(CachePath)) current = JsonUtility.FromJson<Manifest>(File.ReadAllText(CachePath)); }
            catch (Exception) { current = null; }
            if (current != null && current.scripts == null) current = null;
            return current;
        }

        // ---- Pure helpers ----

        public static string BodyHash(byte[] bytes)
        {
            string s = Encoding.UTF8.GetString(bytes);
            // Not StartsWith("﻿"): a culture compare ignores U+FEFF, so it is true for every string.
            if (s.Length > 0 && s[0] == '﻿') s = s.Substring(1);
            s = s.Replace("\r\n", "\n");
            int nl = s.IndexOf('\n');
            string first = nl < 0 ? s : s.Substring(0, nl);
            if (Regex.IsMatch(first, @"^// \S+\.cs( \d+\.\d+\.\d+)?$")) s = nl < 0 ? "" : s.Substring(nl + 1);
            using (SHA256 sha = SHA256.Create()) return string.Concat(sha.ComputeHash(Encoding.UTF8.GetBytes(s)).Select(b => b.ToString("x2")));
        }

        public static (State state, string installed) StateOf(Script s, string[] bodies)
        {
            if (bodies.Length == 0) return (State.NotInstalled, null);
            if (bodies.Length > 1) return (State.Duplicate, null);
            HistoryEntry[] h = s.history ?? new HistoryEntry[0];
            if (h.Length > 0 && h[0].body == bodies[0]) return (State.UpToDate, s.version);
            foreach (HistoryEntry e in h.Skip(1)) if (e.body == bodies[0]) return (State.Update, e.version);
            return (State.Changed, null);
        }

        public static string VersionLabel(string v) => v == "0.0.0" ? "before 1.0.0" : v;

        public static string Notes(Script s, string installed)
        {
            var have = new System.Version(installed ?? "0.0.0");
            var lines = new List<string>();
            foreach (Change c in (s.changes ?? new Change[0]).Where(c => new System.Version(c.version) > have).OrderByDescending(c => new System.Version(c.version)))
            {
                lines.Add("New in " + c.version + ": " + c.note);
                if (!string.IsNullOrEmpty(c.breaking)) lines.Add("You need to: " + c.breaking);
            }
            return string.Join("\n", lines);
        }

        // Every file under Assets/ by name, in one walk. Directory.GetFiles(..., AllDirectories) throws on the
        // first folder it can't read (a path too long for Windows, a locked folder), which left the window
        // blank. This skips that folder instead.
        public static Dictionary<string, List<string>> ScanAssets()
        {
            var byName = new Dictionary<string, List<string>>(StringComparer.Ordinal);
            var dirs = new Stack<string>();
            if (Directory.Exists("Assets")) dirs.Push("Assets");
            while (dirs.Count > 0)
            {
                string dir = dirs.Pop();
                string[] files, subdirs;
                try { files = Directory.GetFiles(dir); subdirs = Directory.GetDirectories(dir); }
                catch (Exception e) { Debug.LogWarning("[Classroom Tools] Add Scripts skipped " + dir + ": " + e.Message); continue; }
                foreach (string d in subdirs) dirs.Push(d);
                foreach (string f in files)
                {
                    string p = f.Replace('\\', '/');
                    if (p.StartsWith(ToolDir, StringComparison.Ordinal)) continue;
                    string name = Path.GetFileName(p);
                    if (!byName.TryGetValue(name, out List<string> list)) byName[name] = list = new List<string>();
                    list.Add(p);
                }
            }
            foreach (List<string> list in byName.Values) list.Sort(StringComparer.Ordinal);
            return byName;
        }

        static string[] Copies(string file, Dictionary<string, List<string>> scan) =>
            scan.TryGetValue(file, out List<string> list) ? list.ToArray() : new string[0];

        public static string[] Copies(string file) => Copies(file, ScanAssets());

        static string[] Bodies(string[] copies) => copies.Select(p => BodyHash(File.ReadAllBytes(p))).ToArray();

        public static string[] Bodies(string file) => Bodies(Copies(file));

        public static Script[] Listed(Manifest m) => m.scripts.Where(s => s.file != Hidden).ToArray();

        static string[] FindStale(Manifest m)
        {
            var scan = ScanAssets();
            return Listed(m).Where(s => StateOf(s, Bodies(Copies(s.file, scan))).state == State.Update).Select(s => s.file).ToArray();
        }

        // File names of scripts in State.Update. Changed and Duplicate never count. Empty until a manifest is cached.
        public static string[] StaleFiles
        {
            get
            {
                if (stale == null)
                {
                    try { stale = Cached() == null ? new string[0] : FindStale(current); }
                    catch (Exception e) { Debug.LogWarning("[Classroom Tools] Could not check your scripts: " + e.Message); stale = new string[0]; }
                }
                return stale;
            }
        }

        public static int StaleCount => StaleFiles.Length;

        public static void Recompute() => stale = null;

        // Start Day's line: "Health.cs has an update.", "A.cs and B.cs have updates.", "A.cs, B.cs, C.cs and 2 more have updates."
        public static string UpdateNotice(string[] files)
        {
            if (files.Length == 1) return files[0] + " has an update.";
            string names = files.Length <= 3
                ? string.Join(", ", files.Take(files.Length - 1)) + " and " + files[files.Length - 1]
                : string.Join(", ", files.Take(3)) + " and " + (files.Length - 3) + " more";
            return names + " have updates.";
        }

        // Part of the title, file name or description, ignoring case. An empty query matches everything.
        public static bool Matches(Script s, string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return true;
            string q = query.Trim();
            return new[] { s.title, s.file, s.description }.Any(t => t != null && t.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        static string FirstLineVersion(string path)
        {
            string first = (File.ReadLines(path).FirstOrDefault() ?? "").TrimStart('﻿');
            Match m = Regex.Match(first, @"^// \S+\.cs (\d+\.\d+\.\d+)\s*$");
            return m.Success ? m.Groups[1].Value : null;
        }

        // ---- Actions ----

        // ponytail: each download blocks the editor for up to 10 s on a slow network. They run only
        // after a click. Chain them through the EditorApplication.update poll if students notice.
        static string Download(Script s, out byte[] data)
        {
            data = null;
            using (UnityWebRequest r = UnityWebRequest.Get(Url("files/" + s.file)))
            {
                r.timeout = 5;
                r.SendWebRequest();
                if (!Wait(r)) { r.Abort(); return "no answer in 10 seconds for " + s.file; }
                if (r.result != UnityWebRequest.Result.Success) return r.error;
                data = r.downloadHandler.data;
                using (SHA256 sha = SHA256.Create())
                {
                    if (string.Concat(sha.ComputeHash(data).Select(b => b.ToString("x2"))) != s.sha256) return "checksum mismatch for " + s.file;
                }
                return null;
            }
        }

        // Downloads every file first. Any failure writes nothing. Files are written in place, so .meta GUIDs stay.
        static string Install(List<(string file, string path)> targets, Action beforeWrite)
        {
            Manifest m = Cached();
            if (m == null) return "no script list yet";
            var data = new List<byte[]>();
            foreach (var t in targets)
            {
                Script s = m.scripts.FirstOrDefault(x => x.file == t.file);
                if (s == null) return t.file + " is not in the script list";
                string error;
                try { error = Download(s, out byte[] d); data.Add(d); }
                catch (Exception e) { error = e.Message; }
                if (error != null) return error;
            }
            beforeWrite?.Invoke();
            for (int i = 0; i < targets.Count; i++)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(targets[i].path));
                File.WriteAllBytes(targets[i].path, data[i]);
            }
            AssetDatabase.Refresh();
            stale = null;
            return null;
        }

        static Script Find(string file) => Cached()?.scripts.FirstOrDefault(x => x.file == file);

        public static string Add(string file, out string[] added)
        {
            added = new string[0];
            Script s = Find(file);
            if (s == null) return file + " is not in the script list";
            var names = new List<string> { file };
            var scan = ScanAssets();
            names.AddRange((s.requires ?? new string[0]).Where(r => Copies(r, scan).Length == 0));
            string error = Install(names.Select(n => (n, "Assets/Scripts/" + n)).ToList(), null);
            if (error == null) added = names.ToArray();
            return error;
        }

        public static string Update(string file)
        {
            string[] copies = Copies(file);
            if (copies.Length != 1) return "expected one copy of " + file + ", found " + copies.Length;
            return Install(new List<(string, string)> { (file, copies[0]) }, null);
        }

        public static string Replace(string file)
        {
            string[] copies = Copies(file);
            if (copies.Length != 1) return "expected one copy of " + file + ", found " + copies.Length;
            string path = copies[0];
            return Install(new List<(string, string)> { (file, path) }, () =>
            {
                // Git failing never stops the replace: the .mine.txt copy is the one the student can open.
                if (Git.Ready && Git.Ok("add -- \"" + path + "\"")) Git.Commit("Before replacing " + file, path);
                File.Copy(path, path + ".mine.txt", true);
            });
        }

        // ---- Window ----

        class Row { public Script s; public State state; public string installed; public string[] copies; }

        [SerializeField] string status;
        [NonSerialized] bool loading;
        [NonSerialized] string error;
        [NonSerialized] List<Row> rows;
        [NonSerialized] string search = "";
        [NonSerialized] bool focused;
        Vector2 scroll;
        static GUIStyle wrap;

        [MenuItem("Tools/Classroom/Add Scripts...", false, 100)]
        public static void Open() => GetWindow<ScriptsWindow>("Add Scripts").Reload();

        void OnEnable()
        {
            // After a recompile the list comes back from the cache, without asking the portal again.
            if (rows == null && !loading)
            {
                if (Cached() != null) Rescan();
                else Reload();
            }
        }

        void Reload()
        {
            loading = true;
            error = null;
            Fetch((m, e) =>
            {
                if (this == null) return;
                loading = false;
                error = e == null ? null : "Could not reach the portal.\n" + e;
                if (m != null) Rescan();
                Repaint();
            });
        }

        // Any failure becomes the window's error, so the window is never blank.
        void Rescan()
        {
            try
            {
                var scan = ScanAssets();
                rows = Listed(current).Select(s =>
                {
                    string[] copies = Copies(s.file, scan);
                    var (state, installed) = StateOf(s, Bodies(copies));
                    return new Row { s = s, state = state, installed = installed, copies = copies };
                }).ToList();
                stale = rows.Where(r => r.state == State.Update).Select(r => r.s.file).ToArray();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                rows = null;
                error = "Could not read the scripts in your project.\n" + e.Message;
            }
        }

        void OnGUI()
        {
            wrap ??= new GUIStyle(EditorStyles.label) { wordWrap = true };
            if (GUILayout.Button("Refresh list")) { status = null; Reload(); }
            if (!string.IsNullOrEmpty(status)) EditorGUILayout.HelpBox(status, MessageType.None);

            if (loading)
            {
                EditorGUILayout.LabelField("Loading the script list...");
                return;
            }
            if (error != null)
            {
                EditorGUILayout.HelpBox(error, MessageType.Error);
                if (GUILayout.Button("Try again")) Reload();
                return;
            }
            if (rows == null)
            {
                // Nothing loaded and nothing loading, such as after a recompile mid-fetch: start again.
                if (Cached() != null) Rescan();
                else Reload();
                return;
            }

            GUI.SetNextControlName("search");
            search = EditorGUILayout.TextField(search, EditorStyles.toolbarSearchField);
            if (!focused) { focused = true; EditorGUI.FocusTextInControl("search"); }

            // Updates first, so a student sent here by Start Day sees them without scrolling (issue #260).
            var shown = rows.Where(r => Matches(r.s, search)).ToList();
            var sections = shown.Where(r => r.state == State.Update).GroupBy(r => "Updates for your scripts")
                .Concat(shown.Where(r => r.state != State.Update).GroupBy(r => r.s.group));

            scroll = EditorGUILayout.BeginScrollView(scroll);
            if (shown.Count == 0) EditorGUILayout.LabelField("No scripts match.");
            foreach (var group in sections)
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField(group.Key, EditorStyles.boldLabel);
                foreach (Row r in group) DrawRow(r);
            }
            EditorGUILayout.EndScrollView();
        }

        void DrawRow(Row r)
        {
            Script s = r.s;
            string notes = "";
            string line;
            string button = null;
            switch (r.state)
            {
                case State.NotInstalled:
                    line = "Not in your project yet.";
                    button = "Add";
                    break;
                case State.UpToDate:
                    line = "Up to date (" + s.version + ") in " + r.copies[0] + ".";
                    break;
                case State.Update:
                    line = "You have " + VersionLabel(r.installed) + " in " + r.copies[0] + ". Latest is " + s.version + ".";
                    notes = Notes(s, r.installed);
                    button = "Update";
                    break;
                case State.Changed:
                    line = "You changed " + r.copies[0] + ". Latest is " + s.version + ".";
                    notes = Notes(s, FirstLineVersion(r.copies[0]));
                    button = "Replace...";
                    break;
                default:
                    line = "You have " + r.copies.Length + " copies of " + s.file + ": " + string.Join(", ", r.copies) + ". Delete all but one, then press Refresh list.";
                    break;
            }

            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    using (new EditorGUILayout.VerticalScope())
                    {
                        EditorGUILayout.LabelField(s.title, EditorStyles.boldLabel);
                        EditorGUILayout.LabelField(s.file, EditorStyles.miniLabel);
                    }
                    if (button != null && GUILayout.Button(button, GUILayout.Width(90)))
                    {
                        // Dialogs and file writes end this GUI pass; draw again from disk next frame.
                        EditorApplication.delayCall += () => Click(r, notes);
                    }
                }
                EditorGUILayout.LabelField(s.description ?? "", wrap);
                EditorGUILayout.LabelField(line, wrap);
                foreach (string n in notes.Split('\n').Where(n => n.Length > 0))
                {
                    if (n.StartsWith("You need to:")) EditorGUILayout.HelpBox(n, MessageType.Warning);
                    else EditorGUILayout.LabelField(n, wrap);
                }
                if (r.state == State.NotInstalled && !string.IsNullOrEmpty(s.setup)) EditorGUILayout.LabelField(s.setup, EditorStyles.wordWrappedMiniLabel);
            }
        }

        void Click(Row r, string notes)
        {
            Script s = r.s;
            string err = null;
            switch (r.state)
            {
                case State.NotInstalled:
                    err = Add(s.file, out string[] added);
                    if (err == null) status = "Added " + string.Join(", ", added) + "." + (string.IsNullOrEmpty(s.setup) ? "" : " " + s.setup);
                    break;
                case State.Update:
                    if (notes.Split('\n').Any(n => n.StartsWith("You need to:"))
                        && !EditorUtility.DisplayDialog("Update " + s.file + "?", notes, "Update", "Cancel")) return;
                    err = Update(s.file);
                    if (err == null) status = "Updated " + s.file + " to " + s.version + ".";
                    break;
                case State.Changed:
                    string body = "Your copy is saved next to it as " + s.file + ".mine.txt, and git keeps a copy too. Then " + s.file + " becomes version " + s.version + "."
                        + (notes.Length > 0 ? "\n\n" + notes : "");
                    if (!EditorUtility.DisplayDialog("Replace your changed " + s.file + "?", body, "Replace", "Keep mine")) return;
                    err = Replace(s.file);
                    if (err == null) status = "Replaced " + s.file + ". Your copy is in " + s.file + ".mine.txt.";
                    break;
                default:
                    return;
            }
            if (err != null) status = "Could not download " + s.file + " (" + err + "). Nothing was changed.";
            if (this == null) return;
            Rescan();
            Repaint();
        }
    }
}
