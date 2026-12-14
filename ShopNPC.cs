
using UnityEngine;

public class ShopNPC : InteractableObject
{
    [Header("Referensi UI")]
    [SerializeField] private DialogueUIController dialogueUIController;

    [Header("Sistem Pembelian")]
    [SerializeField] private ShopPurchaseService shopPurchaseService;

    private void Awake()
    {
        if (dialogueUIController == null)
            dialogueUIController = GetComponent<DialogueUIController>();
    }

    private void OnEnable()
    {
        if (dialogueUIController != null)
        {
            dialogueUIController.OnOptionSelected -= HandleOptionSelected;
            dialogueUIController.OnOptionSelected += HandleOptionSelected;
        }
    }

    private void OnDisable()
    {
        if (dialogueUIController != null)
        {
            dialogueUIController.OnOptionSelected -= HandleOptionSelected;
        }
    }

    public override void Interact()
    {
        if (dialogueUIController == null ||
            shopPurchaseService == null)
        {
            Debug.LogError(
                "[SHOP NPC] Referensi sistem belum lengkap!",
                this
            );
            return;
        }

        if (dialogueUIController.IsOpen)
            return;

        dialogueUIController.OpenShopDialogue();

        Debug.Log("[SHOP NPC] Toko dibuka!");
    }

    private void HandleOptionSelected(
        DialogueUIController.DialogueType dialogueType,
        int option)
    {
        if (dialogueType != DialogueUIController.DialogueType.Shopkeeper)
            return;

        switch (dialogueUIController.CurrentShopPage)
        {
            case DialogueUIController.ShopMenuPage.Main:
                HandleMainMenu(option);
                break;

            case DialogueUIController.ShopMenuPage.Rod:
                HandleRodMenu(option);
                break;

            case DialogueUIController.ShopMenuPage.Bait:
                HandleBaitMenu(option);
                break;
        }
    }

    // =====================================
    // MAIN MENU
    // =====================================

    private void HandleMainMenu(int option)
    {
        switch (option)
        {
            case 1:
                dialogueUIController.ShowRodMenu();
                break;

            case 2:
                dialogueUIController.ShowBaitMenu();
                break;

            case 3:
                dialogueUIController.CloseDialogue();
                break;
        }
    }

    // =====================================
    // ROD MENU
    // =====================================

    private void HandleRodMenu(int option)
    {
        switch (option)
        {
            case 1:
                BuyRod(FishingRodLuckTier.Advanced);
                break;

            case 2:
                BuyRod(FishingRodLuckTier.Pro);
                break;

            case 3:
                dialogueUIController.ShowShopMainMenu();
                break;
        }
    }

    private void BuyRod(FishingRodLuckTier rod)
    {
        bool success = shopPurchaseService.TryPurchaseRod(rod);

        if (success)
        {
            dialogueUIController.SetDialogueMessage(
                "PEMBELIAN BERHASIL!\n\n" +
                "Kamu berhasil membeli " +
                rod.ToString() +
                " Rod.\n\n" +
                "Pilih barang lain atau tekan ESC untuk kembali."
            );
        }
        else
        {
            dialogueUIController.SetDialogueMessage(
                "PEMBELIAN GAGAL!\n\n" +
                "Periksa Coin, Level, atau kepemilikan pancinganmu.\n\n" +
                "Tekan ESC untuk kembali."
            );
        }
    }

    // =====================================
    // BAIT MENU
    // =====================================

    private void HandleBaitMenu(int option)
    {
        switch (option)
        {
            case 1:
                BuyBait(BaitType.Worm);
                break;

            case 2:
                BuyBait(BaitType.Corn);
                break;

            case 3:
                BuyBait(BaitType.Special);
                break;
        }
    }

    private void BuyBait(BaitType bait)
    {
        bool success = shopPurchaseService.TryPurchaseBait(bait);

        string message = success
            ? "PEMBELIAN UMPAN BERHASIL!"
            : "PEMBELIAN UMPAN GAGAL!";

        dialogueUIController.SetDialogueMessage(
            message +
            "\n\n" +
            "Jenis: " + bait +
            "\nJumlah: 10 umpan" +
            "\n\nTekan ESC untuk kembali."
        );
    }
}
