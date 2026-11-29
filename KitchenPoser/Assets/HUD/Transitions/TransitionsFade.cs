using UnityEngine;
using System;
using System.Collections;
using UnityEngine.SceneManagement;

public class TransitionsFade : MonoBehaviour
{
    public static TransitionsFade Instance;
    int FadeTime = 2;
    public Animator CrossFade;
    public bool canNextDay;
    [SerializeField] private AudioClip ClickSFX;
    public bool JaClicou = true;

    private void Awake()
    {
        canNextDay = true;
        if (Instance == null)
        {
            Instance = this;
        }

        //CrossFade.SetBool("GoFadeIn", true);
    }

    public void CallCoroutine_LoadNewScene(string Scene)
    {
        StartCoroutine(LoadNewScene(Scene));
    }

    public void CallCoroutine_LoadEndStory(string Scene)
    {
        StartCoroutine(LoadEndStory());
    }

    public void CallCoroutine_LoadOtherGameSection()
    {
        StartCoroutine(LoadOtherGameSection());
    }

    public void CallCoroutine_LoadEndDay()
    {
        StartCoroutine(LoadEndDay());
    }

    public void CallCoroutine_LoadNextDay()
    {
        StartCoroutine(LoadNextDay());
    }

    public IEnumerator LoadNewScene(string Scene)
    {
        CrossFade.SetTrigger("Start");
        
        yield return new WaitForSeconds(FadeTime);

        SceneManager.LoadScene(Scene);
    }

    public IEnumerator LoadOtherGameSection()
    {
        CrossFade.SetTrigger("Start");
        CrossFade.SetBool("GoFadeIn", false);

        yield return new WaitForSeconds(FadeTime);

        CrossFade.SetBool("GoFadeIn", true);
        GameManager.Instance.ChangeScene(); // Troca de cena    
    }

    public IEnumerator LoadEndDay()
    {
        canNextDay = true;
        CrossFade.SetTrigger("Start");
        CrossFade.SetBool("GoFadeIn", false);

        yield return new WaitForSeconds(FadeTime);

        CrossFade.SetBool("GoFadeIn", true);
        DayCount.Instance.encerrarCozinhar();
        //GameManager.Instance.ChangeScene(); // Troca de cena    
    }

    public IEnumerator LoadEndStory()
    {
        AudioManager.Instance.AudioPlaySFX(ClickSFX, transform, 1f, 1f);
        if (JaClicou == true)
        {

            JaClicou = false;

            CrossFade.SetTrigger("Start");
            CrossFade.SetBool("GoFadeIn", false);

            yield return new WaitForSeconds(FadeTime);

            JaClicou = true;
            CrossFade.SetBool("GoFadeIn", true);
            StoryBoard2.Instance.NextPanel();
        }    
    }

    public IEnumerator LoadNextDay()
    {
        if (canNextDay == true)
        {
            canNextDay = false;
            CrossFade.SetTrigger("Start");
            CrossFade.SetBool("GoFadeIn", false);

            yield return new WaitForSeconds(FadeTime);

            CrossFade.SetBool("GoFadeIn", true);
            DayCount.Instance.encerrarDia();
        }

        //GameManager.Instance.ChangeScene(); // Troca de cena    
    }
}
