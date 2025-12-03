using UnityEngine;

[RequireComponent(typeof(Collider))]
public class TriggerLoadScene : MonoBehaviour
{
    public AudioClip BackgroundMusic;
    public string LoadSceneName;
    public int requiredLevel = 10;

    private void Awake()
    {
        // ทำให้ Collider เป็น Trigger
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            // ตรวจสอบเลเวล
            if (player.Level < requiredLevel)
            {
                Debug.Log($"Need level {requiredLevel} to enter!");
                return;
            }

            // เล่นเสียง
            if (BackgroundMusic != null)
            {
                SoundManager.Instance.PlayMusic(BackgroundMusic);
            }

            // โหลด Scene ใหม่
            LoadSceneManager.Instance.LoadNewScene(LoadSceneName);
            Debug.Log($"Player entered scene: {LoadSceneName}");
        }
    }
}
