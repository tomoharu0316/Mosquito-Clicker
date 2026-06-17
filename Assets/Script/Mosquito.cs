using UnityEngine;
using UnityEngine.EventSystems;

public class Mosquito : MonoBehaviour, IPointerClickHandler
{
    void Start()
    {
        // 2秒経ったら勝手に消える
        Destroy(gameObject, 2.0f);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
       
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.AddScore(10);
        }

        
        Destroy(gameObject);
    }
}