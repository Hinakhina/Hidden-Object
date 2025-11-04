using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TimerManager : MonoBehaviour
{
    [SerializeField] public TMP_Text text;
    public int time;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(TimeCount());
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void stopCoroutine()
    {
        StopAllCoroutines();
    }

    public IEnumerator TimeCount()
    {
        while (true)
        {
            yield return new WaitForSeconds(1);
            time++;
            text.SetText($"Time: {time}");
        }
    }
}
