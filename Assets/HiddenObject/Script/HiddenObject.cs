using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HiddenObject : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public int index = 0;
    public AudioClip clip;
    public Coroutine coroutine;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    private void OnMouseDown()
    {
        OnHit();
    }


    public void OnHit()
    {
        Debug.Log($"Hit {gameObject.name}");
        HiddenObjectManager.Instance.AddHiddenObject(index);
        HiddenObjectManager.Instance.FlyTo(spriteRenderer, index);
        HiddenObjectManager.Instance.PlaySound(clip);
        gameObject.SetActive(false);
    }

    public void Hint()
    {
        transform.localScale = Vector3.one*2;
        spriteRenderer.color = Color.red;

        if(coroutine != null)
        {
            StopCoroutine(coroutine);
        }
        coroutine = StartCoroutine(DisableHint());
    }

    public IEnumerator DisableHint()
    {
        yield return new WaitForSeconds(1);
        transform.localScale = Vector3.one;
        spriteRenderer.color = Color.white;
        coroutine = null;
    }


}
