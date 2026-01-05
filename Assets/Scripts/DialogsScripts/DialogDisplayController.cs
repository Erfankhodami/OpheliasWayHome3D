using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class DialogDisplayController : MonoBehaviour
{
    public bool isDialogDisplaying = false;
    [SerializeField] private float typeSpeed = 5;
    public TextMeshProUGUI _dialogText;
    public TextMeshProUGUI nextDialgueText;
    private DialogSequence _sequence;
    private int _dialogLineIndex = 0;
    private Coroutine _dialogLineCoroutine;
    private GameObject _dialogPanel;
    private GameObject _dialogGameObject;
    public event Action<DialogSequence> OnDialogEnd;
    public AudioSource uiAudioSource;
    public AudioClip typeEffectAudioSource; // todo: complete logic of this

    private void Start()
    {
        _dialogPanel = transform.GetChild(0).gameObject;
        _dialogText = _dialogPanel.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        nextDialgueText.text = string.Format("[{0}]", PlayerDialogController.Instance.nextDialogueKey.ToString());
        _dialogPanel.SetActive(false);
    }

    public void StartNewDialog(DialogSequence sequence, GameObject dialogGameObject)
    {
        _dialogGameObject = dialogGameObject;
        isDialogDisplaying = true;
        _sequence = sequence;
        _dialogLineIndex = 0;
        ShowNextLine();
    }

    public void ShowNextLine()
    {
        _dialogPanel.SetActive(true);
        if (_dialogLineIndex == _sequence.dialogLines.Count)
        {
            EndDialog();
        }

        if (!isDialogDisplaying)
        {
            return;
        }

        if (_dialogLineCoroutine != null)
        {
            StopCoroutine(_dialogLineCoroutine);
        }
        string text = _sequence.dialogLines[_dialogLineIndex].text;
        _dialogLineCoroutine = StartCoroutine(ShowLine(text));
        _dialogLineIndex++;
    }

    private IEnumerator ShowLine(string text)
    {
        _dialogText.text = "";
        foreach (var character in text)
        {
            _dialogText.text += character;
            yield return new WaitForSeconds(1 / typeSpeed);
        }
    }

    private void EndDialog()
    {
        _sequence.isShowedOnce = true;
        if (_dialogGameObject.TryGetComponent<DialogHolder>(out var dialogHolder))
        {
            dialogHolder.onDialogEnd?.Invoke();
        }
        _dialogGameObject.SetActive(false);
        DialogSequence temporarySequence = _sequence;
        isDialogDisplaying = false;
        _sequence = null;
        _dialogLineIndex = 0;
        StopCoroutine(_dialogLineCoroutine);
        _dialogText.text = "";
        _dialogPanel.SetActive(false);
        OnDialogEnd.Invoke(temporarySequence);
    }
}