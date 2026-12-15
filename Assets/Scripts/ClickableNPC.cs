using UnityEngine;

public class ClickableNPC : MonoBehaviour
{
    [SerializeField] private int clicksToDestroy = 5;
    [SerializeField] private ParticleSystem destroyVfxPrefab;

    private int clickCount = 0;

    public void RegisterClick()
    {
        clickCount++;
        StatsManager.IncrementNpcClicks();
        GameHUD.Instance?.Refresh();

        if (clickCount >= clicksToDestroy)
        {
            if (destroyVfxPrefab != null)
            {
                ParticleSystem vfx = Instantiate(destroyVfxPrefab, transform.position + Vector3.up, Quaternion.identity);
                vfx.Play();
            }
            Destroy(gameObject);
        }
    }
}