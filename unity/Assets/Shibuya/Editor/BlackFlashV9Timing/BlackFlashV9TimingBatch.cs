using System;
using System.IO;
using System.Xml.Linq;
using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    public static partial class BlackFlashV9TimingBatch
    {
        const string ResultKey = "BlackFlashV9Timing.results";
        const string OutputFlag = "-timingOut";

        internal static string Output()
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, OutputFlag);
            if (index < 0 || index + 1 >= args.Length) throw new InvalidOperationException("검수 폴더를 -timingOut으로 지정하세요.");
            return args[index + 1];
        }

        public static void RecordMotion() => Test("ShibuyaPass4HV9TimingMotionTests");

        public static void Regression() => Test("ShibuyaPass4H");

        static void Test(string filter)
        {
            string output = Output();
            string result = Path.Combine(output, "results.xml");
            if (File.Exists(result)) throw new InvalidOperationException("이미 검수 결과가 있습니다.");
            SessionState.SetString(ResultKey, result);
            Watch();
            ShibuyaPass3CTestRunner.RunFiltered(filter, Path.GetRelativePath(Directory.GetCurrentDirectory(), output).Replace('\\', '/'));
        }

        [InitializeOnLoadMethod]
        static void Watch()
        {
            if (!Application.isBatchMode || string.IsNullOrEmpty(SessionState.GetString(ResultKey, ""))) return;
            EditorApplication.update -= Finish;
            EditorApplication.update += Finish;
        }

        static void Finish()
        {
            string path = SessionState.GetString(ResultKey, "");
            if (!File.Exists(path)) return;
            EditorApplication.update -= Finish;
            SessionState.EraseString(ResultKey);
            var result = XDocument.Load(path).Root;
            EditorApplication.Exit((string)result?.Attribute("result") == "Passed" ? 0 : 1);
        }
    }
}
