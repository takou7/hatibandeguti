using UnityEngine;
using TMPro;

public class Scoreview : MonoBehaviour
{
    public TextMeshProUGUI clearTimeText;
    public TextMeshProUGUI bestTimeText;  

    private void Start()
    {
        // クリアタイムとベストタイムを取得
        float clearTime = PlayerPrefs.GetFloat("ClearTime", 0);
        float bestTime = PlayerPrefs.GetFloat("BestTime", float.MaxValue);
        float clearmin = clearTime / 60;
        float clearsec = clearTime % 60;
        float bestmin = bestTime / 60;
        float bestsec = bestTime % 60;
        
        clearTimeText.text = "ClearTime: " + clearmin.ToString("F0") + " min" + clearsec.ToString("F1") + " sec"; 
        //bestTime.ToString("F2") 浮動小数点数を文字列に変換し、小数点以下2桁で表示
        bestTimeText.text = "BestTime: " + bestmin.ToString("F0") + " min" + bestsec.ToString("F1") + " sec";
    }
}