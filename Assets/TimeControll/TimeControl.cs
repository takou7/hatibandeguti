using UnityEngine;
using UnityEngine.SceneManagement;

public class TimeControl : MonoBehaviour
{
    public static TimeControl instance; // シングルトンインスタンス
    private float elapsedTime;          // 経過時間
    private bool isTiming;              // タイマーが動作しているか
    private bool stop;

    private void Awake()
    {
        // シングルトンパターンを使用して、インスタンスが重複しないようにする
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }


    private void OnEnable()
    {
        // シーンロードイベントにメソッドを登録
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        // シーンロードイベントからメソッドを解除
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // シーンが読み込まれたときに呼ばれるメソッド
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "main")
        {
            StartTimer(); // mainシーンが読み込まれたらタイマー開始
        }
        else if (scene.name == "Clearscen" && !stop)
        {
            Debug.Log("経過時間: " + elapsedTime + " 秒");
            StopTimer();
            stop = true;
        }
    }

    public void StartTimer()
    {
        elapsedTime = 0;
        isTiming = true;
        stop = false;
    }

    private void Update()
    {
        if (isTiming)
        {
            elapsedTime += Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.R) && Input.GetKey(KeyCode.T) && Input.GetKey(KeyCode.S))
        {
            ResetTimes();
            //このスクリプトはmainの中でアタッチされてるからmainscen読み込んでらじゃないと動作しないよ
        }
    }

    public void StopTimer()
    {
        isTiming = false;
        PlayerPrefs.SetFloat("ClearTime", elapsedTime);
    
        // ベストタイムを取得（デフォルトは大きな値に設定して比較）
        float bestTime = PlayerPrefs.GetFloat("BestTime", float.MaxValue);
    
        // 現在のクリアタイムがベストタイムより短い場合、ベストタイムを更新
        if (elapsedTime < bestTime)
        {
            PlayerPrefs.SetFloat("BestTime", elapsedTime);
        }
    }

    public void ResetTimes()
    {
        // PlayerPrefsからクリアタイムとベストタイムを削除
        PlayerPrefs.DeleteKey("ClearTime");
        PlayerPrefs.DeleteKey("BestTime");

        // デフォルト値を設定（必要に応じて）
        PlayerPrefs.SetFloat("ClearTime", 0);
        PlayerPrefs.SetFloat("BestTime",  float.MaxValue);
        
        PlayerPrefs.Save(); // 変更を保存
    }

    public float GetElapsedTime()
    {
        return elapsedTime;
    }
}