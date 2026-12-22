// 플레이 중인 농장 씬에서 최적화 전후의 비용을 재는 에디터 스크립트. 결과는 넘겨받은 파일에 적는다.
// 실행(플레이 모드에서 농장에 들어간 뒤): unity command script run --file Tools/CitrusFarm/Builder/MeasurePerformance.cs --entry CitrusFarm.Builder.MeasurePerformance.Run --args "[\"결과 파일의 절대 경로\"]"
namespace CitrusFarm.Builder
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using CitrusFarm.Domain;
    using TMPro;
    using Unity.Profiling;
    using UnityEditor;
    using UnityEngine;
    using UnityEngine.Pool;
    using Object = UnityEngine.Object;

    public static class MeasurePerformance
    {
        private const int Operations = 100;
        private const int Frames = 60;

        public static string Run(string output)
        {
            if (!EditorApplication.isPlaying || ProductionManager.Instance == null)
            {
                return "중단: 농장 씬을 플레이하는 중이어야 합니다.";
            }

            // 한 프레임에 같은 일을 100번 시켜 방식마다 비교한다
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/02_Prefab/Ingame/CitrusFarm/Floater.prefab").GetComponent<Floater>();
            ObjectPool<Floater> pool = null;
            pool = new ObjectPool<Floater>(() => { Floater made = Object.Instantiate(prefab); made.SetPool(pool); return made; }, f => f.gameObject.SetActive(true), f => f.gameObject.SetActive(false));
            var label = new GameObject("Measure").AddComponent<TextMeshPro>();
            label.font = prefab.GetComponent<TextMeshPro>().font;
            var number = label.gameObject.AddComponent<UI_NumberText>();
            double value = 0;
            var tests = new List<(string Name, Action Work)>
            {
                ("아무것도 안 함", () => { }),
                ("숫자 글자: 문자열로 대입", () => { value += 1.7; label.text = NumberFormatter.Format(value); }),
                ("숫자 글자: 배열에 바로 적기", () => { value += 1.7; number.Show(value); }),
                ("플로터: Instantiate와 Destroy", () => { Floater made = Object.Instantiate(prefab); made.Show(12, Vector2.zero, false); Object.Destroy(made.gameObject); }),
                ("플로터: 풀에서 꺼내고 돌려주기", () => { Floater made = pool.Get(); made.Show(12, Vector2.zero, false); pool.Release(made); }),
            };

            var memory = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
            var batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
            var passes = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
            var bytes = tests.Select(_ => new List<long>()).ToArray();
            var times = tests.Select(_ => new List<double>()).ToArray();
            int frame = 0;
            int lastFrame = Time.frameCount;
            int previous = -1;
            EditorApplication.CallbackFunction step = null;
            step = () =>
            {
                if (Time.frameCount == lastFrame)
                {
                    return;
                }

                // 앞 프레임에서 한 일의 할당량을 지금 읽는다. 처음 몇 프레임은 준비로 보고 버린다
                lastFrame = Time.frameCount;
                if (previous >= 0 && frame % (Frames + 10) > 10)
                {
                    bytes[previous].Add(memory.LastValue);
                }

                int index = frame / (Frames + 10);
                if (index >= tests.Count)
                {
                    EditorApplication.update -= step;
                    double baseline = bytes[0].OrderBy(x => x).ElementAt(bytes[0].Count / 2);
                    IEnumerable<string> lines = tests.Select((test, i) =>
                        $"{test.Name}: 1번에 {(bytes[i].OrderBy(x => x).ElementAt(bytes[i].Count / 2) - baseline) / Operations:0} B, {times[i].OrderBy(x => x).ElementAt(times[i].Count / 2) * 1000 / Operations:0.00} µs");
                    System.IO.File.WriteAllText(output, string.Join("\n", lines) + $"\n배치 {batches.LastValue}, SetPass {passes.LastValue}\n");
                    memory.Dispose();
                    batches.Dispose();
                    passes.Dispose();
                    Object.Destroy(label.gameObject);
                    pool.Dispose();
                    return;
                }

                var watch = Stopwatch.StartNew();
                for (int i = 0; i < Operations; i++)
                {
                    tests[index].Work();
                }

                times[index].Add(watch.Elapsed.TotalMilliseconds);
                previous = index;
                frame++;
            };
            EditorApplication.update += step;
            return "재는 중";
        }
    }
}
