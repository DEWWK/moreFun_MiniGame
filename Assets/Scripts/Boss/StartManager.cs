using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartManager : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip startMusic;
    public AudioClip clickMusic;
    public Button startButton;

    private void Start()
    {
        // 播放开始音乐
        audioSource.PlayOneShot(startMusic);

        // 隐藏开始按钮
        startButton.gameObject.SetActive(false);

        // 开始异步加载游戏场景
        StartCoroutine(LoadSceneAsync("SampleScene"));
    }

    private IEnumerator LoadSceneAsync(string sceneName)
    {
        // 开始异步加载场景
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        // 禁用场景自动激活，直到加载完成
        operation.allowSceneActivation = false;

        // 等待场景加载完成
        while (!operation.isDone)
        {
            // 如果加载完成
            if (operation.progress >= 0.9f)
            {
                // // 等待3秒
                // yield return new WaitForSeconds(3f);

                // 显示开始按钮
                startButton.gameObject.SetActive(true);

                // 为按钮添加点击事件
                startButton.onClick.AddListener(() => 
                {   
                    audioSource.PlayOneShot(clickMusic);
                    // 激活场景
                    operation.allowSceneActivation = true;
                });
            }

            yield return null;
        }
    }
}
