using TMPro;
using UnityEngine;

/// <summary>
/// 대사 타이핑 음성
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class DialogueVoice : MonoBehaviour
{
    [Header("모음 음원")]
    [SerializeField] private AudioClip aSound;        // ㅏ ㅑ ㅘ
    [SerializeField] private AudioClip eSound;        // ㅐ ㅒ ㅓ ㅔ ㅕ ㅖ ㅙ ㅚ ㅞ
    [SerializeField] private AudioClip iSound;        // ㅣ ㅟ ㅢ
    [SerializeField] private AudioClip oSound;        // ㅗ ㅛ ㅝ
    [SerializeField] private AudioClip uSound;        // ㅜ ㅠ ㅡ
    [SerializeField] private AudioClip defaultSound;  // 영어 자음, ㅋㅋ 같은 낱자 등

    [Header("목소리")]
    [SerializeField] private bool voiceEnabled = true;
    [Tooltip("목소리 높이")]
    [Range(0.5f, 2.5f)] [SerializeField] private float pitch = 1.5f;
    [Tooltip("편차")]
    [Range(0f, 0.3f)] [SerializeField] private float pitchJitter = 0.08f;
    [Range(0f, 1f)] [SerializeField] private float volume = 0.6f;

    [Header("빈도")]
    [Tooltip("소리를 내는 글자 간격")]
    [Min(1)] [SerializeField] private int playEveryNChars = 2;
    [Tooltip("소리 사이 최소 간격(초)")]
    [Min(0f)] [SerializeField] private float minInterval = 0.05f;

    private AudioSource source;
    private int letterCount;
    private float lastPlayTime = -999f;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;   // 2D 사운드
    }

    /// <summary>
    /// 새 대사가 시작될 때 호출 (글자 세기 초기화)
    /// </summary>
    public void ResetLine()
    {
        letterCount = 0;
    }

    /// <summary>
    /// 한 프레임에 여러 글자가 보여도 소리는 마지막 한 번만
    /// </summary>
    public void OnCharsRevealed(TMP_Text text, int from, int to)
    {
        if (!voiceEnabled || text == null) return;

        TMP_TextInfo info = text.textInfo;
        to = Mathf.Min(to, info.characterCount);

        AudioClip clip = null;
        for (int i = from; i < to; i++)
        {
            char c = info.characterInfo[i].character;
            if (!char.IsLetterOrDigit(c)) continue;          // 공백, 문장부호, [ ] 는 조용히
            letterCount++;
            if ((letterCount - 1) % playEveryNChars != 0) continue;
            clip = GetClip(c);
        }

        if (clip == null) return;
        if (Time.unscaledTime - lastPlayTime < minInterval) return;

        lastPlayTime = Time.unscaledTime;
        source.Stop();                                        // 이전 음절을 끊고 새 음절
        source.clip = clip;
        source.pitch = pitch + Random.Range(-pitchJitter, pitchJitter);
        source.volume = volume;
        source.Play();
    }

    /// <summary>
    /// 재생 중인 소리 끊기 (대사창 닫을 때 등)
    /// </summary>
    public void Stop()
    {
        if (source != null) source.Stop();
    }

    // ------------------------------------------------------------------ 글자 -> 음원

    private AudioClip GetClip(char c)
    {
        if (c >= '가' && c <= '힣') return Or(GetKoreanClip(c));   // 가 ~ 힣
        if (char.IsDigit(c)) return Or(GetNumberClip(c));
        if (c < 128 && char.IsLetter(c)) return Or(GetEnglishClip(c));
        return defaultSound;
    }

    // 음원이 비어 있으면 기본음으로
    private AudioClip Or(AudioClip clip) => clip != null ? clip : defaultSound;

    // 한글
    private AudioClip GetKoreanClip(char c)
    {
        int vowel = ((c - '가') % 588) / 28;
        switch (vowel)
        {
            case 0:  // ㅏ
            case 2:  // ㅑ
            case 9:  // ㅘ
                return aSound;

            case 1:  // ㅐ
            case 3:  // ㅒ
            case 4:  // ㅓ
            case 5:  // ㅔ
            case 6:  // ㅕ
            case 7:  // ㅖ
            case 10: // ㅙ
            case 11: // ㅚ
            case 15: // ㅞ
                return eSound;

            case 8:  // ㅗ
            case 12: // ㅛ
            case 14: // ㅝ
                return oSound;

            case 13: // ㅜ
            case 17: // ㅠ
            case 18: // ㅡ
                return uSound;

            case 16: // ㅟ
            case 19: // ㅢ
            case 20: // ㅣ
                return iSound;

            default:
                return defaultSound;
        }
    }

    // 영어
    private AudioClip GetEnglishClip(char c)
    {
        switch (char.ToLowerInvariant(c))
        {
            case 'a': return aSound;
            case 'e': return eSound;
            case 'i':
            case 'y': return iSound;
            case 'o': return oSound;
            case 'u': return uSound;
            default:  return defaultSound;
        }
    }

    // 숫자
    private AudioClip GetNumberClip(char c)
    {
        switch (c)
        {
            case '0': return eSound;
            case '1':
            case '2':
            case '7': return iSound;
            case '3':
            case '4':
            case '8': return aSound;
            case '5': return oSound;
            case '6':
            case '9': return uSound;
            default:  return defaultSound;
        }
    }
}
