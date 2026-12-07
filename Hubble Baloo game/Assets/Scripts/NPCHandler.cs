using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Character {
    Izzy,
    Lyra,
    Arik,
    LyraM
}

[System.Serializable]
public struct CharSprite {
    public Character character;
    public List<Sprite> sprites;
    public float frameRate;
}

[System.Serializable]
public struct NPC {
    public float xPos;
    public float yPos;
    public Character character;
    public ActDialogue dialogueInfo;
    public TextAsset exhaustedDialogue;
}

[System.Serializable]
public struct ActNPCs {
    public List<NPC> npcs;
}

public class NPCHandler : MonoBehaviour
{
    [SerializeField] private ActNPCs[] npcs = new ActNPCs[4];
    private Act currAct;
    [Header("OverworldSprites")]
    public List<CharSprite> characterSprites = new List<CharSprite>();
    private List<GameObject> currNPCs = new List<GameObject>();

    // Start is called before the first frame update
    void Start()
    {
        currAct = StateMachineGame.Instance.ReturnCurrentAct();
        foreach (NPC currNPC in npcs[(int)currAct].npcs) {
            currNPCs.Add(createNPC(currNPC));
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (currAct != StateMachineGame.Instance.ReturnCurrentAct()) {
            currAct = StateMachineGame.Instance.ReturnCurrentAct();
            for (int i = currNPCs.Count-1; i >= 0; i--) {
                Destroy(currNPCs[i]);
            }
            currNPCs.Clear();
            foreach (NPC currNPC in npcs[(int)currAct].npcs) {
                currNPCs.Add(createNPC(currNPC));
            }
        }
    }

    // private GameObject createNPC(Character character, float xPos, float yPos, ActDialogue dialogueInfo, TextAsset exhaustedDialogue) {
    private GameObject createNPC(NPC currNPC) {
        CharSprite currChar = default;
        foreach (CharSprite chara in characterSprites) {
            if (chara.character == currNPC.character) {
                currChar = chara;
            }
        }
        if (currChar.Equals(default(CharSprite))) {
            return null;
        }
        GameObject npc = new GameObject("NPC");
        npc.transform.position = new Vector3(currNPC.xPos, currNPC.yPos, 0);
        SpriteRenderer npcRenderer = npc.AddComponent<SpriteRenderer>();
        npcRenderer.sprite = currChar.sprites[0];
        npcRenderer.sortingOrder = 1;
        NPCIdleAnimation npcIdleAnim = npc.AddComponent<NPCIdleAnimation>();
        npcIdleAnim.sr = npcRenderer;
        npcIdleAnim.ChangeIdleAnim(currChar.sprites);
        npcIdleAnim.Framerate = currChar.frameRate;
        CapsuleCollider2D npcCollider = npc.AddComponent<CapsuleCollider2D>();
        npcCollider.direction = CapsuleDirection2D.Vertical;
        npcCollider.size = new Vector2(0.64f, 0.64f);
        npcCollider.offset = new Vector2(0f, 0f);
        // InteractableDialogue npcDialogue;
        if (currNPC.dialogueInfo.files.Count > 0) {
            InteractableDialogue npcDialogue = npc.AddComponent<InteractableDialogue>();
            npcDialogue.addDialogue(currNPC.dialogueInfo, currNPC.exhaustedDialogue);
        }
        return npc;
    }
}
