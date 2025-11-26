using UnityEngine;

public class CursorLocker : MonoBehaviour
{
    [Header("Settings")]
    public KeyCode unlockKey = KeyCode.Escape; // Key to unlock cursor manually

    private static bool isLocked = false;

    void Update()
    {
        // Allow manual unlock
        if (Input.GetKeyDown(unlockKey))
        {
            UnlockCursor();
        }

        // Relock when clicking if it was unlocked
        if (Input.GetMouseButtonDown(0) && !isLocked)
        {
            LockCursor();
        }
    }

    public static void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        isLocked = true;
    }

    public static void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        isLocked = false;
    }
}

