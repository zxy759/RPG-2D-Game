using UnityEngine;

// 全局音效管理：挂在场景里的 Audio 物体上，跨场景不销毁
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("音效（可以留空，留空就不播）")]
    public AudioClip attackClip;      // 玩家挥砍
    public AudioClip hitClip;         // 命中敌人
    public AudioClip enemyDieClip;    // 敌人死亡
    public AudioClip playerHurtClip;  // 玩家受伤
    public AudioClip waveClearClip;   // 一波清完

    [Header("背景音乐")]
    public AudioClip bgmClip;
    [Range(0f, 1f)] public float sfxVolume = 0.8f;
    [Range(0f, 1f)] public float bgmVolume = 0.35f;

    AudioSource sfxSource;
    AudioSource bgmSource;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.playOnAwake = false;
        bgmSource.loop = true;
        bgmSource.volume = bgmVolume;
    }

    void Start()
    {
        if (bgmClip != null && !bgmSource.isPlaying)
        {
            bgmSource.clip = bgmClip;
            bgmSource.Play();
        }
    }

    public void PlayAttack()    => Play(attackClip);
    public void PlayHit()       => Play(hitClip);
    public void PlayEnemyDie()  => Play(enemyDieClip);
    public void PlayPlayerHurt()=> Play(playerHurtClip);
    public void PlayWaveClear() => Play(waveClearClip);

    void Play(AudioClip clip)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    // 方便其它脚本在静态上下文里判断（null 安全）
    public static void PlaySafe(System.Action<AudioManager> act)
    {
        if (Instance == null) return;
        act(Instance);
    }
}
