using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class Narrator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private CanvasGroup textCanvasGroup;

    private GameManager gameManager;
    private EventBus eventBus;

    [Header("Configs")]
    [SerializeField] private float textShownTime;
    [SerializeField] private float timeToSpeech;
    [SerializeField] private float textFadeTime;

    private NarratorPhrase[] narratorPhrases;

    private Coroutine showTextCoroutine = null;
    private Coroutine speechCoroutine = null;

    private int currentPhraseIndex = 0;

    private WaitForSeconds timeToSpeechTimer;
    private WaitForSeconds textShowTimer;

    private void Awake()
    {
        timeToSpeechTimer = new WaitForSeconds(timeToSpeech);
        textShowTimer = new WaitForSeconds(textShownTime);
    }

    private void Start()
    {
        ServiceLocator serviceLocator = ServiceLocator.Instance;
        eventBus = serviceLocator.GetService<EventBus>();
        gameManager = serviceLocator.GetService<GameManager>();

        narratorPhrases = gameManager.levelData.narratorConfig;

        eventBus.Subscribe<OnNarratorSpeech>((Action<OnNarratorSpeech>)HandleSpeech);
    }

    private void Update()
    {
        if (speechCoroutine == null)
        {
            speechCoroutine = StartCoroutine(SpeechCoroutine());
        }
    }

    private void HandleSpeech(OnNarratorSpeech data)
    {
        if (showTextCoroutine != null)
        {
            if (speechCoroutine != null)
            {
                StopCoroutine(speechCoroutine);
            }

            if (data.phraseIndex > 0 && data.phraseIndex < narratorPhrases.Length)
            {
                currentPhraseIndex = data.phraseIndex;
            }

            if (showTextCoroutine == null)
            {
                showTextCoroutine = StartCoroutine(ShowTextCoroutine());
            }
        }
    }

    private IEnumerator ShowTextCoroutine()
    {
        NarratorPhrase phrase = narratorPhrases[currentPhraseIndex];

        text.text = phrase.text;
        phrase.sound.Post(gameObject);

        //Shows text
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / textFadeTime;
            textCanvasGroup.alpha = t;

            yield return null;
        }
        t = 1f;

        yield return new WaitForSeconds(phrase.shownTime);

        //Hides text
        t = 1f;
        while (t > 0)
        {
            t -= Time.deltaTime / textFadeTime;
            textCanvasGroup.alpha = t;

            yield return null;
        }
        t = 0f;

        currentPhraseIndex++;
        if (currentPhraseIndex >= narratorPhrases.Length)
        {
            currentPhraseIndex = 0;
        }

        showTextCoroutine = null;
    }

    private IEnumerator SpeechCoroutine()
    {
        yield return timeToSpeechTimer;

        if (showTextCoroutine == null)
        {
            showTextCoroutine = StartCoroutine(ShowTextCoroutine());
        }

        speechCoroutine = null;
    }
}
