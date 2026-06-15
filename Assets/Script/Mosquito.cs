using UnityEngine;
using UnityEngine.EventSystems;


public class Mosquito : MonoBehaviour, IPointerClickHandler
{

    public void OnPointerClick(PointerEventData eventData)
    {
        
        Debug.Log("潰された！");

        
        Destroy(gameObject);
    }
}