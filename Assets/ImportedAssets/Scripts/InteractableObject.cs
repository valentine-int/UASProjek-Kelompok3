using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    public enum InteractType
    {
        Key,
        InspectClue,
        DrawerSlide,
        DoorSwing,
        SafeKeypad,
        ArchiveDoor,
        ExitDoor
    }

    public InteractType type;
    public string promptMessage = "[E] Interaksi";
    [TextArea(3, 6)]
    public string clueText;

    [Header("Animation Settings (Door/Drawer)")]
    public Vector3 openOffset = new Vector3(0, 0, 0.35f);
    public Vector3 openRotation = new Vector3(0, 90f, 0);

    private bool isOpen = false;
    private Vector3 initialPos;
    private Quaternion initialRot;

    void Start()
    {
        initialPos = transform.localPosition;
        initialRot = transform.localRotation;
    }

    void Update()
    {
        if (type == InteractType.DrawerSlide)
        {
            Vector3 target = isOpen ? initialPos + openOffset : initialPos;
            transform.localPosition = Vector3.Lerp(transform.localPosition, target, Time.deltaTime * 6f);
        }
        else if (type == InteractType.DoorSwing || type == InteractType.ArchiveDoor || type == InteractType.ExitDoor)
        {
            Quaternion target = isOpen ? initialRot * Quaternion.Euler(openRotation) : initialRot;
            transform.localRotation = Quaternion.Slerp(transform.localRotation, target, Time.deltaTime * 6f);
        }
    }

    public void Interact()
    {
        PuzzleManager pm = PuzzleManager.Instance;

        switch (type)
        {
            case InteractType.Key:
                pm.AddKey();
                gameObject.SetActive(false);
                break;

            case InteractType.InspectClue:
                pm.PlaySFX(pm.sfxPaperRustle);
                pm.ShowInspect(clueText);
                break;

            case InteractType.DrawerSlide:
            case InteractType.DoorSwing:
                isOpen = !isOpen;
                pm.PlaySFX(pm.sfxWoodOpen);
                break;

            case InteractType.SafeKeypad:
                pm.OpenKeypad();
                break;

            case InteractType.ArchiveDoor:
                if (pm.keysCollected >= 2)
                {
                    isOpen = !isOpen;
                    pm.PlaySFX(pm.sfxDoorHeavyOpen);
                }
                else
                {
                    pm.PlaySFX(pm.sfxDoorLocked);
                    pm.ShowInspect("Pintu Ruang Arsip terkunci. Butuh minimal 2 Kunci Emas.");
                }
                break;

            case InteractType.ExitDoor:
                if (pm.keysCollected >= pm.totalKeysRequired)
                {
                    if (!isOpen) pm.PlaySFX(pm.sfxDoorHeavyOpen);
                    isOpen = true;
                    pm.TriggerWin();
                }
                else
                {
                    pm.PlaySFX(pm.sfxDoorLocked);
                    pm.ShowInspect("Pintu Keluar terkunci rapat. Kumpulkan semua 3 Kunci Emas terlebih dahulu!");
                }
                break;
        }
    }
}