
using UnityEngine;

[RequireComponent(typeof(FishSellingService))]
[RequireComponent(typeof(DialogueUIController))]
public class BuyerNPC : InteractableObject
{
    [Header("Referensi Dialogue")]
    [SerializeField] private DialogueUIController dialogueUIController;

    [Header("Sistem Penjualan")]
    [SerializeField] private FishSellingService fishSellingService;

    private void Awake()
    {
        // Cari komponen pada GameObject yang sama.
        if (dialogueUIController == null)
        {
            dialogueUIController =
                GetComponent<DialogueUIController>();
        }

        if (fishSellingService == null)
        {
            fishSellingService =
                GetComponent<FishSellingService>();
        }

        Debug.Log(
            "[BuyerNPC] Dialogue: " +
            (dialogueUIController != null ? "OK" : "NULL")
        );

        Debug.Log(
            "[BuyerNPC] FishSellingService: " +
            (fishSellingService != null ? "OK" : "NULL")
        );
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
            fishSellingService == null)
        {
            Debug.LogError(
                "[BuyerNPC] Referensi sistem belum tersedia!"
            );
            return;
        }

        if (dialogueUIController.IsOpen)
            return;

        dialogueUIController.OpenFishBuyerDialogue();

        Debug.Log("[BuyerNPC] Dialog pembeli dibuka!");
    }

    private void HandleOptionSelected(
        DialogueUIController.DialogueType dialogueType,
        int option
    )
    {
        if (dialogueType != DialogueUIController.DialogueType.FishBuyer)
            return;

        Debug.Log("[BuyerNPC] Pilihan diterima: " + option);

        if (option == 1)
        {
            SellAllFish();
        }
    }

    private void SellAllFish()
    {
        if (fishSellingService == null)
        {
            Debug.LogError("[SELL] FishSellingService NULL!");
            return;
        }

        if (dialogueUIController == null)
        {
            Debug.LogError("[SELL] DialogueUIController NULL!");
            return;
        }

        int jumlahIkan = fishSellingService.FishCount;

        if (jumlahIkan <= 0)
        {
            dialogueUIController.SetDialogueMessage(
                "Inventory ikanmu masih kosong!"
            );
            return;
        }

        if (fishSellingService.TrySellAll(out int coinsEarned))
        {
            dialogueUIController.SetDialogueMessage(
                "Terima kasih! Semua ikanmu berhasil terjual.\n\n" +
                "Jumlah ikan: " + jumlahIkan +
                "\nTotal Coin diterima: " + coinsEarned
            );

            Debug.Log(
                "[SELL SUCCESS] Ikan terjual: " + jumlahIkan +
                " | Coin diterima: " + coinsEarned
            );
        }
        else
        {
            dialogueUIController.SetDialogueMessage(
                "Maaf, transaksi penjualan gagal. Silakan coba lagi."
            );

            Debug.LogError("[SELL] Transaksi gagal!");
        }
    }
}
