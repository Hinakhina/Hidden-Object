using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HiddenObjectManager : MonoBehaviour
{
    public static HiddenObjectManager Instance { get; private set; }
    [SerializeField] public List<HiddenObject> hiddenObjects = new List<HiddenObject>();

    [SerializeField] public List<Image> siluetImage = new List<Image>();

    private int foundHiddenObject;
    private int hiddenObjectCount;

    public Image _imageFly;
    public Transform canvas;

    [SerializeField] public float speed;
    [SerializeField] AudioSource audioSource;

    public GameObject panelGameOver;
    public Button RestartButton;
    public TMP_Text score;
    public TimerManager timer;
    

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(Instance);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        int i = 0;
        foreach(var image in siluetImage)
        {
            // ini sprite dari hidden object
            Sprite sp = hiddenObjects[i].spriteRenderer.sprite;

            // assign sprite untuk siluet hidden object
            image.sprite = sp;

            // menambahkan index setiap perulangan
            hiddenObjects[i].index = i;

            // menambahkan index setiap perulangan
            i++;
        }
        hiddenObjectCount = hiddenObjects.Count;
        Debug.Log($"HiddenObjectCount: {hiddenObjectCount}");

    }

    private void OnDisable()
    {
        // RestartButton.onclick.RemoveListeners();
    }

    public void AddHiddenObject(int index)
    {
        foundHiddenObject++;
        score.SetText($"Score: {foundHiddenObject * 200}");

        if(foundHiddenObject == hiddenObjectCount)
        {
            panelGameOver.SetActive(true);
            timer.StopAllCoroutines();
        }
    }

    public void FlyTo(SpriteRenderer siluetToMove, int index)
    {
        StartCoroutine(FlyToCourotine(siluetToMove, index));
    }

    private IEnumerator FlyToCourotine(SpriteRenderer siluetToMove, int index)
    {
        // ngeconvert hidden object position dari world position ke screen position.
        Vector3 pos = Camera.main.WorldToScreenPoint(siluetToMove.transform.position);
        
        // spawn image fly dan register image ke local variable
        Image imageFly = Instantiate(_imageFly, canvas);

        // mengatur sprite dari image gly sesuai dengan object yang di click
        imageFly.sprite = siluetToMove.sprite;

        //mengatur posisi sesuai dengan posisi yang telah di convert ke posisi screen
        imageFly.transform.position = pos;
        float timeElapsed = 0;

        Vector3 UiPosition = imageFly.transform.position;
        while (timeElapsed < 1)
        {
            yield return null;

            // linear interpolation menghitung jarak antara 2 titik sesuai dengan time elapsed untuk animasi by code
            imageFly.transform.position = Vector3.Lerp(UiPosition, siluetImage[index].transform.position, timeElapsed);
            
            // waktu bertambah setiap pengulangan
            timeElapsed += Time.deltaTime * speed;
        }
        Destroy(imageFly);
        siluetImage[index].color = Color.white;
    }

    public void PlaySound(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }

    public void RestartButtonScript()
    {
        SceneManager.LoadScene(0);
    }

    public void Hint()
    {
        HiddenObject item = hiddenObjects.Find(x => x.gameObject.activeInHierarchy);
        item?.Hint();
    }
}
