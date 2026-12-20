#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using _project.Scripts.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace _project.Scripts.Tests
{
    public class TrailheadRecorderTests : PlayModeTestBase
    {
        [UnityTest]
        public IEnumerator FastForward_KeepsFramesAndEventsWithinReplayDuration()
        {
            var recorder = CreateGameObject("Recorder").AddComponent<TrailheadRecorder>();
            recorder.enableEditorNetworking = false;
            recorder.minPositionDelta = 0f;
            var originalSpeed = GameSpeed.BaseScale;
            try
            {
                GameSpeed.SetBaseScale(2f);
                yield return null;
                var start = Time.unscaledTime;
                recorder.StartRecording("Fast forward");
                var subject = recorder.AddSubject("Player", recorder.transform);
                yield return new WaitForSecondsRealtime(0.25f);

                recorder.AddEvent("End");
                recorder.AddSubjectEvent(subject, "Move");
                var elapsed = Time.unscaledTime - start;
                var track = GetField<IList>(recorder, "_subjects")[subject];
                var times = GetField<List<float>>(track, "T");
                Assert.IsNotEmpty(times);
                Assert.LessOrEqual(times[times.Count - 1], elapsed);
                Assert.AreEqual(elapsed, GetField<float>(GetField<IList>(track, "Events")[0], "T"));
                Assert.AreEqual(elapsed, GetField<float>(GetField<IList>(recorder, "_recordingEvents")[0], "T"));
            }
            finally
            {
                GameSpeed.SetBaseScale(originalSpeed);
            }
        }
    }
}
#endif
