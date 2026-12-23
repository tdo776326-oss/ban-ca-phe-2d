using UnityEngine;

namespace RainyCafe.Core
{
    /// <summary>
    /// Quản lý nhạc nền lo-fi, tiếng mưa rơi và hiệu ứng âm thanh (SFX).
    /// Tự động tạo âm thanh êm dịu bằng code nếu chưa gắn AudioClip tùy chỉnh trong Inspector.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource rainSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Optional Custom Clips (Để trống sẽ dùng âm thanh tạo tự động)")]
        [SerializeField] private AudioClip customMusicClip;
        [SerializeField] private AudioClip customRainClip;
        [SerializeField] private AudioClip customPourClip;
        [SerializeField] private AudioClip customBrewClip;
        [SerializeField] private AudioClip customServeGoodClip;
        [SerializeField] private AudioClip customServeMissClip;
        [SerializeField] private AudioClip customCoinClip;
        [SerializeField] private AudioClip customClickClip;
        [SerializeField] private AudioClip customBellClip;
        [SerializeField] private AudioClip customTypeTickClip;

        private AudioClip _musicClip;
        private AudioClip _rainClip;
        private AudioClip _pourClip;
        private AudioClip _brewClip;
        private AudioClip _serveGoodClip;
        private AudioClip _serveMissClip;
        private AudioClip _coinClip;
        private AudioClip _clickClip;
        private AudioClip _bellClip;
        private AudioClip _typeTickClip;

        private float _musicVolume = 0.35f;
        private float _rainVolume = 0.55f;
        private float _sfxVolume = 0.75f;
        private bool _initialized;

        public void Initialize(float musicVol, float rainVol, float sfxVol)
        {
            EnsureAudioSources();
            EnsureClips();
            SetVolumes(musicVol, rainVol, sfxVol);

            if (!musicSource.isPlaying && _musicClip != null)
            {
                musicSource.clip = _musicClip;
                musicSource.loop = true;
                musicSource.Play();
            }

            if (!rainSource.isPlaying && _rainClip != null)
            {
                rainSource.clip = _rainClip;
                rainSource.loop = true;
                rainSource.Play();
            }

            _initialized = true;
        }

        public void SetVolumes(float musicVol, float rainVol, float sfxVol)
        {
            _musicVolume = Mathf.Clamp01(musicVol);
            _rainVolume = Mathf.Clamp01(rainVol);
            _sfxVolume = Mathf.Clamp01(sfxVol);

            EnsureAudioSources();
            musicSource.volume = _musicVolume;
            rainSource.volume = _rainVolume;
            sfxSource.volume = _sfxVolume;
        }

        public void PlayClick() => PlaySfx(_clickClip, 0.5f);
        public void PlayPour() => PlaySfx(_pourClip, 0.85f);
        public void PlayBrew() => PlaySfx(_brewClip, 0.85f);
        public void PlayServeGood() => PlaySfx(_serveGoodClip, 0.9f);
        public void PlayServeMiss() => PlaySfx(_serveMissClip, 0.8f);
        public void PlayCoin() => PlaySfx(_coinClip, 0.85f);
        public void PlayBell() => PlaySfx(_bellClip, 0.75f);
        public void PlayTypeTick() => PlaySfx(_typeTickClip, 0.25f);

        private void PlaySfx(AudioClip clip, float scale)
        {
            if (!_initialized) EnsureAudioSources();
            if (clip == null || sfxSource == null || _sfxVolume <= 0.001f) return;
            sfxSource.PlayOneShot(clip, _sfxVolume * scale);
        }

        private void EnsureAudioSources()
        {
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.playOnAwake = false;
                musicSource.loop = true;
            }
            if (rainSource == null)
            {
                rainSource = gameObject.AddComponent<AudioSource>();
                rainSource.playOnAwake = false;
                rainSource.loop = true;
            }
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.playOnAwake = false;
                sfxSource.loop = false;
            }
        }

        private void EnsureClips()
        {
            _musicClip = customMusicClip != null ? customMusicClip : CreateLoFiMusicClip();
            _rainClip = customRainClip != null ? customRainClip : CreateRainLoopClip();
            _pourClip = customPourClip != null ? customPourClip : CreateWaterPourClip();
            _brewClip = customBrewClip != null ? customBrewClip : CreateBrewChimeClip();
            _serveGoodClip = customServeGoodClip != null ? customServeGoodClip : CreateTwoNoteClip(523.25f, 659.25f, 0.28f);
            _serveMissClip = customServeMissClip != null ? customServeMissClip : CreateTwoNoteClip(329.63f, 261.63f, 0.26f);
            _coinClip = customCoinClip != null ? customCoinClip : CreateTwoNoteClip(880f, 1174.66f, 0.16f);
            _clickClip = customClickClip != null ? customClickClip : CreateToneClip(580f, 0.055f, 0.22f);
            _bellClip = customBellClip != null ? customBellClip : CreateBellClip();
            _typeTickClip = customTypeTickClip != null ? customTypeTickClip : CreateToneClip(740f, 0.03f, 0.12f);
        }

        private static AudioClip CreateRainLoopClip()
        {
            const int sampleRate = 22050;
            const int seconds = 4;
            int total = sampleRate * seconds;
            float[] data = new float[total];
            var rng = new System.Random(2026);

            float low = 0f;
            float mid = 0f;
            for (int i = 0; i < total; i++)
            {
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                low = low * 0.94f + white * 0.06f;
                mid = mid * 0.80f + white * 0.20f;
                float drop = (rng.NextDouble() > 0.9975) ? (float)(rng.NextDouble() * 0.12f) : 0f;
                data[i] = Mathf.Clamp((low * 1.4f + mid * 0.35f + drop) * 0.45f, -0.8f, 0.8f);
            }

            // Crossfade nhẹ ở điểm nối vòng lặp để không bị tiếng tách
            int fadeSamples = sampleRate / 5;
            for (int i = 0; i < fadeSamples; i++)
            {
                float t = (float)i / fadeSamples;
                int tailIdx = total - fadeSamples + i;
                float blended = Mathf.Lerp(data[tailIdx], data[i], t);
                data[i] = blended;
                data[tailIdx] = blended;
            }

            var clip = AudioClip.Create("ProceduralRainLoop", total, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateLoFiMusicClip()
        {
            const int sampleRate = 22050;
            const float beatDuration = 0.6f; // 100 BPM dịu nhẹ
            const int totalBeats = 16;       // 4 hợp âm x 4 phách = 9.6 giây vòng lặp
            int totalSamples = Mathf.RoundToInt(sampleRate * beatDuration * totalBeats);
            float[] data = new float[totalSamples];

            // Hợp âm Rhodes ấm: Cmaj7 -> Am7 -> Fmaj7 -> G6
            float[][] chords =
            {
                new[] { 261.63f, 329.63f, 392.00f, 493.88f },
                new[] { 220.00f, 261.63f, 329.63f, 392.00f },
                new[] { 174.61f, 220.00f, 261.63f, 329.63f },
                new[] { 196.00f, 246.94f, 293.66f, 329.63f }
            };

            float[] melody =
            {
                523.25f, 659.25f, 587.33f, 493.88f,
                440.00f, 523.25f, 659.25f, 523.25f,
                349.23f, 440.00f, 523.25f, 440.00f,
                392.00f, 493.88f, 587.33f, 493.88f
            };

            int chordSamples = totalSamples / 4;
            for (int c = 0; c < 4; c++)
            {
                int start = c * chordSamples;
                for (int i = 0; i < chordSamples; i++)
                {
                    int idx = start + i;
                    float localT = (float)i / sampleRate;
                    float env = Mathf.Min(1f, localT / 0.08f) * Mathf.Exp(-localT * 0.85f);
                    float sum = 0f;
                    for (int n = 0; n < chords[c].Length; n++)
                    {
                        float f = chords[c][n];
                        sum += Mathf.Sin(2f * Mathf.PI * f * localT) * 0.20f
                             + Mathf.Sin(2f * Mathf.PI * f * 2f * localT) * 0.04f;
                    }
                    data[idx] += sum * env * 0.35f;
                }
            }

            int beatSamples = totalSamples / totalBeats;
            for (int b = 0; b < totalBeats; b++)
            {
                int start = b * beatSamples;
                float freq = melody[b];
                for (int i = 0; i < beatSamples; i++)
                {
                    int idx = start + i;
                    float localT = (float)i / sampleRate;
                    float env = Mathf.Min(1f, localT / 0.025f) * Mathf.Exp(-localT * 2.6f);
                    float sample = Mathf.Sin(2f * Mathf.PI * freq * localT) * 0.18f
                                 + Mathf.Sin(2f * Mathf.PI * freq * 2f * localT) * 0.03f;
                    data[idx] += sample * env;
                }
            }

            for (int i = 0; i < totalSamples; i++)
            {
                data[i] = Mathf.Clamp(data[i], -0.8f, 0.8f);
            }

            var clip = AudioClip.Create("ProceduralLoFiMusic", totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateWaterPourClip()
        {
            const int sampleRate = 22050;
            int total = Mathf.RoundToInt(sampleRate * 0.22f);
            float[] data = new float[total];
            var rng = new System.Random(77);
            float filtered = 0f;

            for (int i = 0; i < total; i++)
            {
                float t = (float)i / sampleRate;
                float env = Mathf.Sin(Mathf.PI * (float)i / total);
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                filtered = filtered * 0.85f + noise * 0.15f;
                float bubble = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(320f, 680f, (float)i / total) * t) * 0.22f;
                data[i] = (filtered * 0.5f + bubble) * env * 0.55f;
            }

            var clip = AudioClip.Create("ProceduralPour", total, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateBrewChimeClip()
        {
            const int sampleRate = 22050;
            int total = Mathf.RoundToInt(sampleRate * 0.48f);
            float[] data = new float[total];
            float[] notes = { 440f, 554.37f, 659.25f };

            for (int i = 0; i < total; i++)
            {
                float t = (float)i / sampleRate;
                float sum = 0f;
                for (int n = 0; n < notes.Length; n++)
                {
                    float offset = n * 0.09f;
                    if (t >= offset)
                    {
                        float lt = t - offset;
                        float env = Mathf.Min(1f, lt / 0.015f) * Mathf.Exp(-lt * 6f);
                        sum += Mathf.Sin(2f * Mathf.PI * notes[n] * lt) * env * 0.28f;
                    }
                }
                data[i] = sum;
            }

            var clip = AudioClip.Create("ProceduralBrew", total, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateBellClip()
        {
            const int sampleRate = 22050;
            int total = Mathf.RoundToInt(sampleRate * 0.5f);
            float[] data = new float[total];

            for (int i = 0; i < total; i++)
            {
                float t = (float)i / sampleRate;
                float env = Mathf.Min(1f, t / 0.008f) * Mathf.Exp(-t * 6.5f);
                float tone = Mathf.Sin(2f * Mathf.PI * 987.77f * t) * 0.35f
                           + Mathf.Sin(2f * Mathf.PI * 1479.98f * t) * 0.15f;
                data[i] = tone * env;
            }

            var clip = AudioClip.Create("ProceduralBell", total, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateTwoNoteClip(float f1, float f2, float duration)
        {
            const int sampleRate = 22050;
            int total = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[total];
            int half = total / 2;

            for (int i = 0; i < total; i++)
            {
                bool second = i >= half;
                int localSample = second ? (i - half) : i;
                float lt = (float)localSample / sampleRate;
                float freq = second ? f2 : f1;
                float env = Mathf.Min(1f, lt / 0.01f) * Mathf.Exp(-lt * 10f);
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * lt) * env * 0.38f;
            }

            var clip = AudioClip.Create("ProceduralTwoNote", total, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateToneClip(float freq, float duration, float amplitude)
        {
            const int sampleRate = 22050;
            int total = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[total];

            for (int i = 0; i < total; i++)
            {
                float t = (float)i / sampleRate;
                float env = 1f - ((float)i / total);
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * amplitude;
            }

            var clip = AudioClip.Create("ProceduralTone", total, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
