using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace WasteSort
{
    /// <summary>
    /// 开始场景控制。
    /// 增加：进入菜单时启动 BGM（gameplay），按钮点击音效。
    /// 如果 AudioManager 还没实例化（比如 Start 场景第一次进），会在这里自动创建一个。
    /// </summary>
    public class StartScene : MonoBehaviour
    {
        [Header("按钮")]
        public Button btnStart;
        public Button btnQuit;

        [Header("如果场景里还没 AudioManager，把 AudioManager Prefab 拖到这里自动实例化")]
        public GameObject audioManagerPrefab;

        private void Awake()
        {
            EnsureAudioManager();

            if (btnStart != null)
                btnStart.onClick.AddListener(OnClickStart);
            if (btnQuit != null)
                btnQuit.onClick.AddListener(OnClickQuit);
        }

        private void EnsureAudioManager()
        {
            if (AudioManager.Instance != null) return;
            if (audioManagerPrefab != null)
                Instantiate(audioManagerPrefab);
        }

        private void OnClickStart()
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
            SceneManager.LoadScene("playing");
        }

        private void OnClickQuit()
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
            Application.Quit();
        }
    }
}
