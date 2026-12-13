using UnityEngine;
using System.Collections;

public class MusicController : MonoBehaviour
{
    [SerializeField] AudioSource[] srcs;

    [SerializeField] AudioClip intro;
    [SerializeField] AudioClip verse;
    [SerializeField] AudioClip vcBridge;
    [SerializeField] AudioClip chorus;
    [SerializeField] AudioClip cvBridge;

    static MusicController instance;

    int toggle = 0;
    double nextStartTime;

    const double OVERLAP = 0.05;
    const double INITIAL_DELAY = 0.2;

    AudioClip[] sequence;
    int sequenceIndex;

    bool initialised = false;

    void Start()
    {
        print("start");
        
        if (initialised) return;
        initialised = true;

        sequence = new AudioClip[] { verse, vcBridge, chorus, cvBridge };

        nextStartTime = AudioSettings.dspTime + INITIAL_DELAY;

        foreach (var src in srcs) src.ignoreListenerPause = true;

        ScheduleClip(intro);
        ScheduleClip(verse);

        sequenceIndex = 1;

        StartCoroutine(QueueMusic());
    }

    void ScheduleClip(AudioClip clip)
    {
        AudioSource source = srcs[toggle];

        source.Stop();
        source.clip = clip;

        source.PlayScheduled(nextStartTime);

        double duration = (double)clip.samples / clip.frequency;

        nextStartTime += duration - OVERLAP;

        toggle = 1 - toggle;
    }

    IEnumerator QueueMusic()
    {
        while (true)
        {
            double timeUntilNext = nextStartTime - AudioSettings.dspTime;

            if (timeUntilNext < 2.0)
            {
                AudioClip nextClip = sequence[sequenceIndex];

                ScheduleClip(nextClip);

                sequenceIndex++;

                if (sequenceIndex >= sequence.Length) sequenceIndex = 0;
            }

            yield return new WaitForSecondsRealtime(0.1f);
        }
    }
}
