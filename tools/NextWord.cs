// Builds Test Builder's next-word table from a Simple English Wikipedia XML dump read on stdin.
// Usage: bzcat simplewiki.xml.bz2 | NextWord.exe common-words.txt out.txt
// Only words in common-words.txt are counted or suggested. Output: line 1 = sentence starters,
// then one line per word in the list (same order): up to 8 likely next words, as base-36 list indexes.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

class NextWord {
  static Dictionary<string,int> idx = new Dictionary<string,int>();
  static Dictionary<long,int> pairs = new Dictionary<long,int>();
  static int[] starts;
  static long articles = 0, used = 0, tokens = 0;
  static Regex reComment = new Regex("<!--.*?-->", RegexOptions.Singleline | RegexOptions.Compiled);
  static Regex reRef = new Regex("<ref[^>]*/>|<ref[^>]*>.*?</ref>", RegexOptions.Singleline | RegexOptions.IgnoreCase | RegexOptions.Compiled);
  static Regex reTag = new Regex("<[^>]+>", RegexOptions.Compiled);
  static Regex reLink = new Regex(@"\[\[(?:[^\[\]|]*\|)?([^\[\]|]*)\]\]", RegexOptions.Compiled);
  static Regex reExt = new Regex(@"\[(?:https?|ftp)://[^\s\]]+\s*([^\]]*)\]", RegexOptions.Compiled);
  static Regex reWord = new Regex(@"[A-Za-z]+(?:'[a-z]+)?", RegexOptions.Compiled);

  static void Main(string[] a) {
    var words = File.ReadAllLines(a[0], Encoding.UTF8).Select(s => s.Trim()).Where(s => s.Length > 0 && !s.StartsWith("#")).ToList();
    for (int i = 0; i < words.Count; i++) { var l = words[i].ToLowerInvariant(); if (!idx.ContainsKey(l)) idx[l] = i; }
    starts = new int[words.Count];
    var input = new StreamReader(Console.OpenStandardInput(), Encoding.UTF8, false, 1 << 20);
    string line; bool inText = false, main = false, redirect = false; string title = ""; var sb = new StringBuilder();
    while ((line = input.ReadLine()) != null) {
      var t = line.TrimStart();
      if (t.StartsWith("<page>")) { main = false; redirect = false; title = ""; sb.Clear(); continue; }
      if (t.StartsWith("<title>")) { title = t; continue; }
      if (t.StartsWith("<ns>")) { main = t == "<ns>0</ns>"; continue; }
      if (t.StartsWith("<redirect")) { redirect = true; continue; }
      if (!inText && t.StartsWith("<text")) {
        int gt = line.IndexOf('>'); if (line.EndsWith("/>")) continue;
        var rest = line.Substring(gt + 1); inText = true;
        int end = rest.IndexOf("</text>"); if (end >= 0) { sb.Append(rest.Substring(0, end)); inText = false; } else sb.Append(rest).Append('\n');
        continue;
      }
      if (inText) { int end = line.IndexOf("</text>"); if (end >= 0) { sb.Append(line.Substring(0, end)); inText = false; } else sb.Append(line).Append('\n'); continue; }
      if (t.StartsWith("</page>") && main && !redirect && !title.Contains("List of")) { articles++; Process(sb.ToString()); if (articles % 20000 == 0) Console.Error.WriteLine(articles + " articles, " + used + " used, " + pairs.Count + " pairs"); }
    }
    // write
    var outp = new StringBuilder();
    outp.AppendLine(string.Join(",", Enumerable.Range(0, starts.Length).Where(i => starts[i] >= 20).OrderByDescending(i => starts[i]).Take(24).Select(B36)));
    var byCtx = new Dictionary<int, List<KeyValuePair<int,int>>>();
    foreach (var kv in pairs) { if (kv.Value < 3) continue; int c = (int)(kv.Key / 100000), n = (int)(kv.Key % 100000); List<KeyValuePair<int,int>> L; if (!byCtx.TryGetValue(c, out L)) byCtx[c] = L = new List<KeyValuePair<int,int>>(); L.Add(new KeyValuePair<int,int>(n, kv.Value)); }
    int lines = 0;
    for (int i = 0; i < words.Count; i++) {
      List<KeyValuePair<int,int>> L;
      if (byCtx.TryGetValue(i, out L)) { outp.AppendLine(string.Join(",", L.OrderByDescending(x => x.Value).Take(8).Select(x => B36(x.Key)))); lines++; }
      else outp.AppendLine("");
    }
    File.WriteAllText(a[1], outp.ToString(), new UTF8Encoding(false));
    Console.Error.WriteLine("done: " + articles + " articles read, " + used + " used, " + tokens + " words counted, " + pairs.Count + " pairs, " + lines + " words with next words");
  }

  static string B36(int n) { const string d = "0123456789abcdefghijklmnopqrstuvwxyz"; if (n == 0) return "0"; var s = ""; while (n > 0) { s = d[n % 36] + s; n /= 36; } return s; }

  static string Strip(string s, string open, string close) {
    // remove nested {{ }} or {| |} blocks
    var o = new StringBuilder(s.Length); int depth = 0;
    for (int i = 0; i < s.Length; i++) {
      if (i + 1 < s.Length && s[i] == open[0] && s[i + 1] == open[1]) { depth++; i++; continue; }
      if (depth > 0 && i + 1 < s.Length && s[i] == close[0] && s[i + 1] == close[1]) { depth--; i++; continue; }
      if (depth == 0) o.Append(s[i]);
    }
    return o.ToString();
  }

  static string DropFiles(string s) {
    // [[File:...]] / [[Image:...]] / [[Category:...]] with nested links
    var o = new StringBuilder(s.Length); int i = 0;
    while (i < s.Length) {
      if (i + 2 < s.Length && s[i] == '[' && s[i + 1] == '[') {
        int c = s.IndexOf(':', i + 2), b = s.IndexOf(']', i + 2), p = s.IndexOf('|', i + 2);
        if (c > 0 && (b < 0 || c < b) && (p < 0 || c < p)) {
          var ns = s.Substring(i + 2, c - i - 2).Trim().ToLowerInvariant();
          if (ns == "file" || ns == "image" || ns == "category" || ns.Length <= 3) {
            int depth = 0, j = i;
            for (; j + 1 < s.Length; j++) { if (s[j] == '[' && s[j + 1] == '[') { depth++; j++; } else if (s[j] == ']' && s[j + 1] == ']') { depth--; j++; if (depth == 0) break; } }
            i = j + 1; continue;
          }
        }
      }
      o.Append(s[i]); i++;
    }
    return o.ToString();
  }

  static void Process(string raw) {
    var s = raw.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&quot;", "\"").Replace("&nbsp;", " ").Replace("&amp;", "&");
    s = reComment.Replace(s, " "); s = reRef.Replace(s, " ");
    s = Strip(s, "{{", "}}"); s = Strip(s, "{|", "|}");
    s = DropFiles(s); s = reLink.Replace(s, "$1"); s = reLink.Replace(s, "$1"); s = reExt.Replace(s, "$1");
    s = reTag.Replace(s, " "); s = s.Replace("'''", "").Replace("''", "");
    // keep plain paragraphs only: no headings, lists, tables or leftovers
    var prose = new StringBuilder();
    foreach (var ln in s.Split('\n')) {
      var l = ln.Trim(); if (l.Length < 40) continue;
      char f = l[0]; if (f == '=' || f == '*' || f == '#' || f == ':' || f == ';' || f == '|' || f == '!' || f == '{' || f == '[') continue;
      prose.Append(l).Append('\n');
    }
    var p = prose.ToString();
    if (reWord.Matches(p).Count < 150) return;   // skip stubs (mostly one-line place and year articles)
    used++;
    foreach (var sent in Regex.Split(p, @"(?<=[.!?])\s+|\n")) {
      int prev = -1, prevEnd = -1; bool first = true;
      foreach (Match m in reWord.Matches(sent)) {
        var w = m.Value.ToLowerInvariant(); int id;
        bool ok = idx.TryGetValue(w, out id);
        bool joined = prevEnd >= 0 && sent.Substring(prevEnd, m.Index - prevEnd).Trim().Length == 0;  // only a space between: same phrase
        if (ok) {
          tokens++;
          if (first && m.Index < 3) starts[id]++;
          if (prev >= 0 && joined) { long k = (long)prev * 100000 + id; int c; pairs.TryGetValue(k, out c); pairs[k] = c + 1; }
          prev = id;
        } else prev = -1;
        first = false; prevEnd = m.Index + m.Length;
      }
    }
  }
}
