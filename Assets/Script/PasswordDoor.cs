using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using StarterAssets;

public class PasswordDoor : MonoBehaviour
{
    public string password = "1234";
    public Transform player;
    public float interactDistance = 3f;
    public GameObject panel;
    public TMP_InputField inputField;
    public TMP_Text messageText;
    public Transform door;
    public Vector3 openOffset = new Vector3(0f, 3f, 0f);
    public float openSpeed = 2f;
    public AudioSource audioSource;
    public AudioClip successSound;
    [Range(0f, 1f)] public float volume = 1f;

    private ThirdPersonController controller;
    private Vector3 closedPosition;
    private bool isOpen;
    private bool panelVisible;

    void Start()
    {
        controller = player.GetComponent<ThirdPersonController>();
        closedPosition = door.position;
        panel.SetActive(false);
        inputField.onSubmit.AddListener(_ => Submit());
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    void Update()
    {
        if (isOpen)
        {
            door.position = Vector3.MoveTowards(door.position, closedPosition + openOffset, openSpeed * Time.deltaTime);
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        bool near = Vector3.Distance(player.position, transform.position) <= interactDistance;

        if (!panelVisible && near && keyboard.eKey.wasPressedThisFrame)
        {
            ShowPanel();
        }
        else if (panelVisible && keyboard.escapeKey.wasPressedThisFrame)
        {
            HidePanel();
        }
    }

    void ShowPanel()
    {
        panelVisible = true;
        panel.SetActive(true);
        messageText.text = "go find the password";
        controller.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Invoke(nameof(FocusField), 0.1f);
    }

    void FocusField()
    {
        inputField.text = "";
        inputField.ActivateInputField();
    }

    void HidePanel()
    {
        CancelInvoke(nameof(FocusField));
        panelVisible = false;
        panel.SetActive(false);
        controller.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void Submit()
    {
        if (isOpen)
            return;
        if (inputField.text == password)
        {
            isOpen = true;
            PlaySuccessSound();
            HidePanel();
        }
        else
        {
            messageText.text = "Wrong password";
            inputField.text = "";
            inputField.ActivateInputField();
        }
    }

    void PlaySuccessSound()
    {
        if (successSound == null)
            return;

        if (audioSource != null)
        {
            audioSource.PlayOneShot(successSound, volume);
        }
        else
        {
            AudioSource.PlayClipAtPoint(successSound, transform.position, volume);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactDistance);
    }
}
