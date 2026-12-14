
using UnityEngine;

public class SellerNPC : InteractableObject
{
    [Header("Sistem Penjualan")]
    [SerializeField] private InventoryUpgradeService upgradeService;

    private bool awaitingConfirmation = false;

    public override void Interact()
    {
        if (upgradeService == null)
        {
            Debug.LogWarning("InventoryUpgradeService belum dihubungkan!");
            return;
        }

        if (!awaitingConfirmation)
        {
            Debug.Log("Pemain berbicara dengan NPC Penjual!");
            Debug.Log("Upgrade kapasitas tersedia!");
            Debug.Log("Tekan E sekali lagi untuk membeli upgrade.");
            awaitingConfirmation = true;
            return;
        }

        awaitingConfirmation = false;

        if (upgradeService.TryPurchaseUpgrade())
        {
            Debug.Log("Pembelian upgrade berhasil!");
        }
        else
        {
            Debug.LogWarning("Pembelian upgrade gagal!");
        }
    }
}
