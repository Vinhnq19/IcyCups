using System;
using System.Collections;
using System.Diagnostics;
using IcyCups.Core;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace IcyCups.View
{
    /// <summary>
    /// Times the three fall modes on the same recording and shows the table. Opened by page?bench on the web,
    /// and on a phone with: adb shell am start -n package/activity -d "icycups://run?bench"
    /// </summary>
    public sealed class GridBench : MonoBehaviour
    {
        private const uint Seed = 1;
        private const int Ticks = 400;
        private const int ScoopRadius = 6;
        private const int TicksBetweenScoops = 5;

        // A browser clock is too coarse for one tick, so a sample repeats the work for at least this long.
        private const double SampleMilliseconds = 200;
        private const int Samples = 5;

        private readonly Stopwatch _watch = new Stopwatch();
        private string _report;
        private double _result;

        public static bool IsWanted => Application.absoluteURL.EndsWith("?bench", StringComparison.Ordinal);

        private IEnumerator Start()
        {
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Report($"{Application.platform}, {SystemInfo.deviceModel}, {(Debug.isDebugBuild ? "DEVELOPMENT" : "normal")} build\n"
                + "microseconds a tick: while falling | most moves | at rest");
            yield return new WaitForSecondsRealtime(2f); // the first frames are busy with loading

            // There and back: if a warm phone slows down, the two rows of a mode disagree.
            FallMode[] modes = { FallMode.FullScan, FallMode.AwakeColumns, FallMode.AwakeRows, FallMode.AwakeRows, FallMode.AwakeColumns, FallMode.FullScan };
            foreach (FallMode mode in modes)
            {
                ScoopRecording recording = Recording();
                IceGrid start = FullGrid(mode), grid = FullGrid(mode), heaviest = FullGrid(mode), before = FullGrid(mode);
                int mostMoved = 0, fallingTicks = 0;
                for (int i = 0; i < Ticks; i++)
                {
                    recording.Touch(grid); // part of the copy, or the repeated tick would have nothing to drop
                    before.CopyFrom(grid);
                    grid.Step();
                    if (grid.MovedLastTick > 0) fallingTicks++;
                    if (grid.MovedLastTick <= mostMoved) continue;
                    mostMoved = grid.MovedLastTick;
                    heaviest.CopyFrom(before);
                }
                uint hash = grid.StateHash();
                while (grid.MovedLastTick > 0) grid.Step();

                yield return Measure(() => grid.Step());
                double rest = _result;
                yield return Measure(() =>
                {
                    grid.CopyFrom(start);
                    recording.Rewind();
                    for (int i = 0; i < Ticks; i++) recording.Step(grid);
                });
                double falling = _result / Ticks;
                yield return Measure(() => grid.CopyFrom(heaviest));
                double copy = _result;
                yield return Measure(() =>
                {
                    grid.CopyFrom(heaviest);
                    grid.Step();
                });
                double worst = _result - copy;
                int moved = grid.MovedLastTick;

                Report($"{mode}: {falling:0.0} | {worst:0.0} | {rest:0.00}   ({fallingTicks} of {Ticks} ticks falling, {moved} of {mostMoved} moves, hash {hash:x8})");
            }
            Report("done");
        }

        private void OnGUI()
        {
            var style = new GUIStyle(GUI.skin.box) { fontSize = Screen.width / 36, alignment = TextAnchor.UpperLeft, wordWrap = true };
            GUI.Box(new Rect(0, Screen.height * 0.6f, Screen.width, Screen.height * 0.4f), _report, style);
        }

        /// <summary>Puts the median microseconds of one call in <see cref="_result"/>. The first sample only warms up.</summary>
        private IEnumerator Measure(Action once)
        {
            var samples = new double[Samples];
            for (int i = -1; i < Samples; i++)
            {
                yield return null;
                double sample = Sample(once);
                if (i >= 0) samples[i] = sample;
            }
            Array.Sort(samples);
            _result = samples[Samples / 2];
        }

        private double Sample(Action once)
        {
            for (int repeats = 1; ; repeats *= 2)
            {
                _watch.Restart();
                for (int i = 0; i < repeats; i++) once();
                double elapsed = _watch.Elapsed.TotalMilliseconds;
                if (elapsed >= SampleMilliseconds) return elapsed * 1000 / repeats;
            }
        }

        private static IceGrid FullGrid(FallMode mode)
        {
            var cells = new byte[IceGrid.Size * IceGrid.Size];
            for (int i = 0; i < cells.Length; i++) cells[i] = (byte)(1 + i % IceGrid.Size / 16);
            return new IceGrid(cells, Seed, mode);
        }

        /// <summary>
        /// A trench under the whole picture drops every grain at once; later touches move only a part. They come so
        /// fast that the ice never rests: resting ticks would flatter the modes that skip them.
        /// </summary>
        private static ScoopRecording Recording()
        {
            var recording = new ScoopRecording(Seed);
            for (int x = 0; x < IceGrid.Size; x += ScoopRadius) recording.Add(new Scoop(0, x, 3, ScoopRadius));
            for (int tick = TicksBetweenScoops; tick < Ticks; tick += TicksBetweenScoops)
                recording.Add(new Scoop(tick, tick * 7 % IceGrid.Size, 4 + tick % 30, ScoopRadius));
            return recording;
        }

        private void Report(string line)
        {
            _report = _report == null ? line : _report + "\n" + line;
            Debug.Log("[bench] " + line);
        }
    }
}
