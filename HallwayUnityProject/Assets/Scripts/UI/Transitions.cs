using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Transitions : MonoBehaviour
{
    public GameObject cover;
    public AnimationCurve fadingCurve;
    public void OnFor(float duration){
        StartCoroutine(Fade(duration));
    }

    public void On(){
        Image image = cover.GetComponent<Image>();
        Color c = image.color;
        c.a = 1;
        image.color = c;
    }

    public void Off(){
        Image image = cover.GetComponent<Image>();
        Color c = image.color;
        c.a = 0;
        image.color = c;
    }
    private IEnumerator Fade(float duration){
        Image image = cover.GetComponent<Image>();
        Color c = image.color;
        c.a = 1;
        image.color = c;
        yield return new WaitForSeconds(duration);
        c.a = 0;
        image.color = c;
    }
}
