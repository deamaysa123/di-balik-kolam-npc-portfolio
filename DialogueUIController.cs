
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class DialogueUIController : MonoBehaviour
{
    public enum DialogueType
    {
        Shopkeeper,
        FishBuyer,
        DebtCollector
    }

    public enum ShopMenuPage
    {
        Main,
        Rod,
        Bait
    }

    [Header("Dialogue Panel")]
    [SerializeField] private GameObject dialoguePanel;

    [Header("Dialogue Text")]
    [SerializeField] private TMP_Text npcNameText;
    [SerializeField] private TMP_Text dialogueText;

    [Header("Option Text")]
    [SerializeField] private TMP_Text option1Text;
    [SerializeField] private TMP_Text option2Text;
    [SerializeField] private TMP_Text option3Text;

    [Header("Gameplay UI")]
    [SerializeField] private GameObject gameplayHUD;
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetDialogueState()
    {
        openDialogueCount = 0;
    }

    private bool hudWasActive;
    private DialogueType currentDialogue;
    private ShopMenuPage currentShopPage;
    private bool isOpen;

    private static int openDialogueCount;

    public static bool IsAnyDialogueOpen =>
        openDialogueCount > 0;

    public bool IsOpen => isOpen;
    public ShopMenuPage CurrentShopPage => currentShopPage;

    public event Action<DialogueType, int> OnOptionSelected;

    private void Awake()
    {
        if (dialoguePanel == null)
        {
            Debug.LogError(
                "DialogueUIController: DialoguePanel belum dipasang!",
                this
            );
            return;
        }

        dialoguePanel.SetActive(false);
        isOpen = false;
    }

    private void Update()
    {
        if (!isOpen || Keyboard.current == null)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (currentDialogue == DialogueType.Shopkeeper &&
                currentShopPage != ShopMenuPage.Main)
            {
                ShowShopMainMenu();
            }
            else
            {
                CloseDialogue();
            }

            return;
        }

        if (Keyboard.current.digit1Key.wasPressedThisFrame ||
            Keyboard.current.numpad1Key.wasPressedThisFrame)
        {
            SelectOption(1);
        }
        else if (Keyboard.current.digit2Key.wasPressedThisFrame ||
                 Keyboard.current.numpad2Key.wasPressedThisFrame)
        {
            SelectOption(2);
        }
        else if (Keyboard.current.digit3Key.wasPressedThisFrame ||
                 Keyboard.current.numpad3Key.wasPressedThisFrame)
        {
            SelectOption(3);
        }
    }

    // =====================================
    // SHOP MAIN MENU
    // =====================================

    private void ShowDialogue()
    {
        if (isOpen)
            return;

        if (gameplayHUD != null)
        {
            hudWasActive = gameplayHUD.activeSelf;
            gameplayHUD.SetActive(false);
        }

        dialoguePanel.SetActive(true);

        isOpen = true;
        openDialogueCount++;
    }

    public void OpenShopDialogue()
    {
        currentDialogue = DialogueType.Shopkeeper;
        ShowShopMainMenu();
        ShowDialogue();
    }

    public void ShowShopMainMenu()
    {
        currentDialogue = DialogueType.Shopkeeper;
        currentShopPage = ShopMenuPage.Main;

        SetDialogue(
            "PENJUAL PERLENGKAPAN",
            "Halo! Selamat datang. Apa yang ingin kamu beli?",
            "[1] Beli Pancingan",
            "[2] Beli Umpan",
            "[3] Kembali"
        );
    }

    // =====================================
    // ROD MENU
    // =====================================

    public void ShowRodMenu()
    {
        currentShopPage = ShopMenuPage.Rod;

        SetDialogue(
            "TOKO PANCINGAN",
            "Pilih pancingan yang ingin kamu beli.\nTekan ESC untuk kembali.",
            "[1] Advanced Rod - 200 Coin (Level 3)",
            "[2] Pro Rod - 500 Coin (Level 5)",
            "[3] Kembali"
        );
    }

    // =====================================
    // BAIT MENU
    // =====================================

    public void ShowBaitMenu()
    {
        currentShopPage = ShopMenuPage.Bait;

        SetDialogue(
            "TOKO UMPAN",
            "Pilih umpan yang ingin kamu beli.\nSetiap pembelian berisi 10 umpan.\nTekan ESC untuk kembali.",
            "[1] Worm Bait - 30 Coin",
            "[2] Corn Bait - 100 Coin",
            "[3] Special Bait - 250 Coin"
        );
    }

    // =====================================
    // FISH BUYER MENU
    // =====================================

    public void OpenFishBuyerDialogue()
    {
        currentDialogue = DialogueType.FishBuyer;

        SetDialogue(
            "PEMBELI IKAN",
            "Halo! Apakah kamu ingin menjual ikanmu?",
            "[1] Jual Semua Ikan",
            "[2] Kembali",
            ""
        );

        ShowDialogue();
    }

    // =====================================
    // DEBT COLLECTOR MENU
    // =====================================

    public void OpenDebtCollectorDialogue()
    {
        currentDialogue = DialogueType.DebtCollector;

        SetDialogue(
            "PENAGIH UTANG",
            "Kamu ingin membayar cicilan atau menundanya?",
            "[1] Bayar Cicilan",
            "[2] Tunda Pembayaran",
            "[3] Cek Total Utang"
        );

        ShowDialogue();
    }

    // =====================================
    // SET DIALOGUE
    // =====================================

    private void SetDialogue(
        string npcName,
        string message,
        string option1,
        string option2,
        string option3)
    {
        if (npcNameText == null ||
            dialogueText == null ||
            option1Text == null ||
            option2Text == null ||
            option3Text == null)
        {
            Debug.LogError(
                "DialogueUIController: Referensi UI belum lengkap!",
                this
            );
            return;
        }

        npcNameText.text = npcName;
        dialogueText.text = message;

        SetOption(option1Text, option1, 1);
        SetOption(option2Text, option2, 2);
        SetOption(option3Text, option3, 3);
    }

    private static void SetOption(TMP_Text text, string value, int index)
    {
        text.text = value;

        bool active = !string.IsNullOrEmpty(value);
        text.gameObject.SetActive(active);

        Transform background = text.transform.parent != null
            ? text.transform.parent.Find("ButtonBG_" + index)
            : null;
        if (background != null)
            background.gameObject.SetActive(active);
    }

    // =====================================
    // SELECT OPTION
    // =====================================

    private void SelectOption(int option)
    {
        if (!isOpen)
            return;

        if (currentDialogue == DialogueType.Shopkeeper &&
            option >= 1 && option <= 3)
        {
            OnOptionSelected?.Invoke(
                currentDialogue,
                option
            );

            return;
        }

        if (currentDialogue == DialogueType.FishBuyer &&
            option >= 1 && option <= 2)
        {
            OnOptionSelected?.Invoke(
                currentDialogue,
                option
            );

            if (option == 2)
                CloseDialogue();
        }

        if (currentDialogue == DialogueType.DebtCollector &&
            option >= 1 && option <= 3)
        {
            OnOptionSelected?.Invoke(
                currentDialogue,
                option
            );
        }
    }

    // =====================================
    // UPDATE MESSAGE
    // =====================================

    public void SetDialogueMessage(string message)
    {
        if (dialogueText != null)
            dialogueText.text = message;
    }

    // =====================================
    // CLOSE
    // =====================================

    public void CloseDialogue()
    {
        if (!isOpen)
            return;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        isOpen = false;

        openDialogueCount = Mathf.Max(
            0,
            openDialogueCount - 1
        );

        if (gameplayHUD != null)
            gameplayHUD.SetActive(hudWasActive);
    }

    private void OnDisable()
    {
        if (!isOpen)
            return;

        isOpen = false;

        openDialogueCount = Mathf.Max(
            0,
            openDialogueCount - 1
        );

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (gameplayHUD != null)
            gameplayHUD.SetActive(hudWasActive);
    }
}
