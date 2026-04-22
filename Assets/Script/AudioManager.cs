using UnityEngine;

namespace WasteSort
{
    /// <summary>
    /// 全局音频管理器。场景里建一个空物体挂这个脚本，把 Assets/Audio/ 里的 AudioClip
    /// 拖到对应字段上即可。其它脚本通过 AudioManager.Instance.PlayXxx() 调用。
    /// 自动 DontDestroyOnLoad，跨场景保留 BGM（也支持切换）。
    /// </summary>
    [DisallowMultipleComponent]
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("BGM 轨道")]
        public AudioClip bgmGameplay;
        public AudioClip bgmVictory;
        public AudioClip bgmDefeat;

        [Header("SFX 音效")]
        public AudioClip sfxHitCorrect;
        public AudioClip sfxHitWrong;
        public AudioClip sfxMiss;
        public AudioClip sfxWin;
        public AudioClip sfxLose;
        public AudioClip sfxClick;
        public AudioClip sfxTick;
        public AudioClip sfxCombo;

        [Header("音量")]
        [Range(0f, 1f)] public float masterVolume = 1f;
        [Range(0f, 1f)] public float bgmVolume = 0.55f;
        [Range(0f, 1f)] public float sfxVolume = 0.9f;

        [Header("BGM 淡入淡出时长（秒）")]
        public float crossfadeDuration = 0.6f;

        private AudioSource _bgmSrcA;
        private AudioSource _bgmSrcB;
        private AudioSource _sfxSrc;         // 普通 SFX（pitch=1 恒定）
        private AudioSource _sfxPitchedSrc;  // 专门跑带 pitch 的 SFX（独占，避免 PlayOneShot 后被重置）
        private AudioSource _activeBgm;
        private Coroutine _crossfadeCo;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            _bgmSrcA = gameObject.AddComponent<AudioSource>();
            _bgmSrcA.loop = true;
            _bgmSrcA.playOnAwake = false;
            _bgmSrcA.volume = 0f;

            _bgmSrcB = gameObject.AddComponent<AudioSource>();
            _bgmSrcB.loop = true;
            _bgmSrcB.playOnAwake = false;
            _bgmSrcB.volume = 0f;

            _sfxSrc = gameObject.AddComponent<AudioSource>();
            _sfxSrc.loop = false;
            _sfxSrc.playOnAwake = false;

            _sfxPitchedSrc = gameObject.AddComponent<AudioSource>();
            _sfxPitchedSrc.loop = false;
            _sfxPitchedSrc.playOnAwake = false;

            _activeBgm = _bgmSrcA;
        }

        // ========== BGM ==========

        public void PlayBgm(AudioClip clip)
        {
            if (clip == null) { StopBgm(); return; }
            if (_activeBgm != null && _activeBgm.clip == clip && _activeBgm.isPlaying) return;

            AudioSource next = (_activeBgm == _bgmSrcA) ? _bgmSrcB : _bgmSrcA;
            AudioSource prev = _activeBgm;

            next.clip = clip;
            next.volume = 0f;
            next.Play();

            if (_crossfadeCo != null) StopCoroutine(_crossfadeCo);
            _crossfadeCo = StartCoroutine(CrossfadeRoutine(prev, next));
            _activeBgm = next;
        }

        public void StopBgm()
        {
            if (_bgmSrcA != null) _bgmSrcA.Stop();
            if (_bgmSrcB != null) _bgmSrcB.Stop();
        }

        private System.Collections.IEnumerator CrossfadeRoutine(AudioSource from, AudioSource to)
        {
            float t = 0f;
            float target = bgmVolume * masterVolume;
            float startFrom = from != null ? from.volume : 0f;
            while (t < crossfadeDuration)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / crossfadeDuration);
                if (from != null) from.volume = Mathf.Lerp(startFrom, 0f, k);
                if (to != null)   to.volume   = Mathf.Lerp(0f, target, k);
                yield return null;
            }
            if (from != null) { from.Stop(); from.volume = 0f; }
            if (to != null)   to.volume = target;
        }

        // ========== SFX ==========

        /// <summary>
        /// 播放 SFX。pitch != 1 时走独立的 _sfxPitchedSrc，避免 PlayOneShot 播放期间被别的调用把
        /// source.pitch 改回 1（Unity 的 AudioSource 是连续采样 pitch 的，改了立刻生效）。
        /// </summary>
        public void PlaySfx(AudioClip clip, float volumeScale = 1f, float pitch = 1f)
        {
            if (clip == null) return;
            float vol = sfxVolume * masterVolume * volumeScale;
            if (Mathf.Approximately(pitch, 1f))
            {
                if (_sfxSrc == null) return;
                _sfxSrc.pitch = 1f;
                _sfxSrc.PlayOneShot(clip, vol);
            }
            else
            {
                if (_sfxPitchedSrc == null) return;
                // 如果前一个 pitched 音效还在播，先停，让当前这次的 pitch 立刻生效
                _sfxPitchedSrc.Stop();
                _sfxPitchedSrc.pitch = pitch;
                _sfxPitchedSrc.PlayOneShot(clip, vol);
            }
        }

        // 便捷入口
        public void PlayHitCorrect(int comboCount = 1)
        {
            // 连击越高音调越高，最多 +1 个八度
            float pitch = Mathf.Clamp(1f + 0.05f * Mathf.Max(0, comboCount - 1), 1f, 2f);
            PlaySfx(sfxHitCorrect, 1f, pitch);
            if (comboCount > 0 && comboCount % 5 == 0)
                PlaySfx(sfxCombo, 1f);
        }

        public void PlayHitWrong() => PlaySfx(sfxHitWrong);
        public void PlayMiss()     => PlaySfx(sfxMiss, 0.7f);
        public void PlayWin()      => PlaySfx(sfxWin);
        public void PlayLose()     => PlaySfx(sfxLose);
        public void PlayClick()    => PlaySfx(sfxClick, 0.8f);
        public void PlayTick()     => PlaySfx(sfxTick, 0.6f);
    }
}
