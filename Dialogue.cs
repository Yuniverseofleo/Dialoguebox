using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class Dialogue : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public TextMeshProUGUI characterNameText;
    public Image characterImage;

    public Sprite hirayaSprite;
    public Sprite amihanSprite;

    public string[] sentences;
    public float typingSpeed = 0.02f;

    private int index = 0;

    public Button nextButton;

    void Start()
    {
        dialogueText.text = string.Empty;
        characterImage.gameObject.SetActive(true); 
        nextButton.onClick.AddListener(OnNextButtonPressed);
        StartCoroutine(TypeSentence());
    }

    IEnumerator TypeSentence()
    {
        SetCharacter(); 
        dialogueText.text = string.Empty;

        foreach (char letter in sentences[index].ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        nextButton.interactable = true;
    }

    void OnNextButtonPressed()
    {
        if (dialogueText.text == sentences[index])
        {
            NextSentence();
        }
        else
        {
            StopAllCoroutines();
            dialogueText.text = sentences[index];
        }
    }

    void NextSentence()
    {
        if (index < sentences.Length - 1)
        {
            index++;
            nextButton.interactable = false;
            StartCoroutine(TypeSentence());
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    void SetCharacter()
    {
        if (index % 2 == 0) 
        {
            characterNameText.text = "Hiraya";
            characterImage.sprite = hirayaSprite;
        }
        else
        {
            characterNameText.text = "Amihan";
            characterImage.sprite = amihanSprite;
        }
    }
}
