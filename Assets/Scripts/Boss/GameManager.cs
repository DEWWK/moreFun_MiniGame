using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    public int totalScore = 0;
    public GhostCrash ghostCrash;
    public Bomb bombBall;
    public ComboText comboText;
    private int comboCount = 1;
    private float lastPelletTime = -10f;

    [Header("Audio")]
    public AudioSource audioSource;

    public AudioSource gadgetSource;
    public AudioSource collisionSource;

    public AudioClip eatPelletClip;
    public AudioClip explodeClip;
    public AudioClip ghostEatenClip;
    public AudioClip pacmanEatenClip;
    public float basePitch = 1f;
    public float pitchStep = 0.002f;
    public float maxPitch = 2f;
    private bool isEatingPellet = false;
    private Coroutine eatPelletaudioCoroutine;
    
    // 用于开始和重启
    public Button restartButton;
    public AudioClip clickClip;

    public Material mapColor;
    private float currentHue = 0f;
    private Coroutine colorChangeCoroutine;
    
    private void Start()
    {
        restartButton.gameObject.SetActive(false);
        restartButton.onClick.AddListener(RestartGame);

        mapColor.color = Color.HSVToRGB(0.63f, 1f, 1f);
    }

    private void RestartGame()
    {   
        audioSource.PlayOneShot(clickClip);
        // SceneManager.LoadScene("StartScene");
        // 获取当前活动场景的名称
        string currentSceneName = SceneManager.GetActiveScene().name;

        // 重新加载当前场景
        SceneManager.LoadScene(currentSceneName);
    }

    private void OnEnable()
    {
        EventManager.OnPelletEaten += PelletEaten;
        EventManager.OnGhostEaten += GhostEaten;
        EventManager.OnExplode += Explode;
        EventManager.OnBigExplode += BigExplode;
        EventManager.OnPacmanEaten += PacmanEaten;
    }

    private void OnDisable()
    {
        EventManager.OnPelletEaten -= PelletEaten;
        EventManager.OnGhostEaten -= GhostEaten;
        EventManager.OnExplode -= Explode;
        EventManager.OnBigExplode -= BigExplode;
        EventManager.OnPacmanEaten -= PacmanEaten;
    }

    private void PacmanEaten()
    {
        StartCoroutine(PlayPacmanEatenClip(1.2f));
    }

    private IEnumerator PlayPacmanEatenClip(float delay)
    {
        yield return new WaitForSeconds(delay);
        collisionSource.PlayOneShot(pacmanEatenClip);
        yield return new WaitForSeconds(pacmanEatenClip.length);
        restartButton.gameObject.SetActive(true);
    }

    private void PelletEaten(int score, Vector3 pos)
    {
        float now = Time.time;
        if (now - lastPelletTime <= 0.5f)
        {
            comboCount++;
        }
        else
        {
            comboCount = 1;
        }

        lastPelletTime = now;
        totalScore += score;
        
        ShowComboText(pos, comboCount);

        if (!isEatingPellet)
        {
            isEatingPellet = true;
            eatPelletaudioCoroutine = StartCoroutine(EatPelletAudioRoutine());
        }

        if (totalScore % 100 == 0)
        {
            ChangeMapColor();
        }
    }

    private IEnumerator EatPelletAudioRoutine()
    {
        while (isEatingPellet)
        {
            // 播放音效，音调随comboCount升高
            float pitch = Mathf.Min(basePitch + (comboCount - 1) * pitchStep, maxPitch);
            audioSource.pitch = pitch;
            audioSource.PlayOneShot(eatPelletClip);

            // 等待1秒
            float timer = 0f;
            while (timer < eatPelletClip.length)
            {
                // 如果超过1秒没吃到豆子，退出吃豆状态
                if (Time.time - lastPelletTime > 0.5f)
                {
                    isEatingPellet = false;
                    comboCount = 0;
                    audioSource.pitch = basePitch; // 重置音调
                    yield break;
                }
                timer += Time.deltaTime;
                yield return null;
            }
        }
    }

    private void ShowComboText(Vector3 pos, int combo)
    {
        var t = PoolManager.Instance.Get<ComboText>(comboText.key,
            new Vector3(pos.x + 0.78f, 0.3f, pos.z),
            Quaternion.Euler(90f, 0f, 0f));
        t.gameObject.transform.localScale = new Vector3(0.1f, 0.12f, 0.12f);
        var text = t.gameObject.GetComponent<TMPro.TextMeshPro>();
        text.text = combo.ToString();
    }

    private void GhostEaten(int score, Vector3 pos)
    {
        totalScore += score;
        collisionSource.PlayOneShot(ghostEatenClip);
        PoolManager.Instance.Get<GhostCrash>(ghostCrash.key,
            new Vector3(pos.x, 0.5f, pos.z),
            Quaternion.Euler(-90, 0, 0),
            transform);
    }

    private void Explode(Vector3 pos)
    {   
        gadgetSource.PlayOneShot(explodeClip);
        var b = PoolManager.Instance.Get<Bomb>(bombBall.key,
            new Vector3(pos.x, 0, pos.z),
            Quaternion.identity);
        b.transform.localScale = new Vector3(8, 8, 8);
    }

    private void BigExplode(Vector3 pos)
    {   
        gadgetSource.PlayOneShot(explodeClip);
        var b = PoolManager.Instance.Get<Bomb>(bombBall.key,
            new Vector3(pos.x, 0, pos.z),
            Quaternion.identity);
        b.transform.localScale = new Vector3(16, 16, 16);
    }

    private void ChangeMapColor()
    {
        if (colorChangeCoroutine != null)
        {
            StopCoroutine(colorChangeCoroutine);
        }

        colorChangeCoroutine = StartCoroutine(ChangeColorRoutine());
    }
    
    private IEnumerator ChangeColorRoutine()
    {
        Color startColor = mapColor.color;
        float randomHue = Random.Range(0f, 1f);
        Color targetColor = Color.HSVToRGB(randomHue, 1f, 1f);
        float elapsedTime = 0f;

        while (elapsedTime < 0.7f)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / 0.7f;
            mapColor.color = Color.Lerp(startColor, targetColor, t);
            yield return null;
        }

        // 确保最终颜色设置正确
        mapColor.color = targetColor;
    }
}
