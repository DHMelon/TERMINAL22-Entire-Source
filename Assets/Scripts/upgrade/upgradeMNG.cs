using UnityEngine;
using UnityEngine.UI;

public class upgradeMNG : MonoBehaviour
{
    public GameObject[] buttons;
    private BoxCollider2D[] component = new BoxCollider2D[3];

    public GameObject mainText;
    private Text text;

    public string defaultText = "PICK ONE FUNCTION TO DIRECT DEEP LEARNING UPGRADE ALGORITHM";
    private bool lockMenu = false;

    private int onSelect = 0;
    
    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.lockState = CursorLockMode.None;
        for (int x = 0; x < buttons.Length; x++)
        {
            component[x] = buttons[x].GetComponentInChildren<BoxCollider2D>();
        }

        if (dataPASS.speed > 3) component[0].transform.gameObject.SetActive(false);
        if (dataPASS.connection > 3) component[1].transform.gameObject.SetActive(false);
        if (dataPASS.dash > 3) component[2].transform.gameObject.SetActive(false);
        
        buttons[0].GetComponent<Text>().text = MelonFunctions.charMult('▉', dataPASS.speed) 
                                               + MelonFunctions.charMult('-', 4 - dataPASS.speed);
        
        buttons[1].GetComponent<Text>().text = MelonFunctions.charMult('▉', dataPASS.connection) 
                                               + MelonFunctions.charMult('-', 4 - dataPASS.connection);
        
        buttons[2].GetComponent<Text>().text = MelonFunctions.charMult('▉', dataPASS.dash) 
                                               + MelonFunctions.charMult('-', 4 - dataPASS.dash);

        text = mainText.GetComponent<Text>();
    }

    private void Update()
    {
        int track = 0;
        bool noneClick = true;
        foreach (var x in component)
        {
            if (IsMouseOverObject(x) && !lockMenu)
            {
                onSelect = (int)track;
                noneClick = false;
                if (Input.GetMouseButtonUp(0))
                {
                    buttonClick(track);
                }
            }
            track++;
        }

        if (noneClick) text.text = defaultText;
    }

    private void buttonClick(int id)
    {
        switch (id)
        {
            case 0:
                if(dataPASS.speed < 4)
                    dataPASS.speed++;
                break;
            case 1:
                if(dataPASS.connection < 4)
                    dataPASS.connection++;
                break;
            case 2:
                if(dataPASS.dash < 4)
                    dataPASS.dash++;
                break;
        }

        buttons[0].GetComponent<Text>().text = MelonFunctions.charMult('▉', dataPASS.speed) 
                                               + MelonFunctions.charMult('-', 4 - dataPASS.speed);
        
        buttons[1].GetComponent<Text>().text = MelonFunctions.charMult('▉', dataPASS.connection) 
                                               + MelonFunctions.charMult('-', 4 - dataPASS.connection);
        
        buttons[2].GetComponent<Text>().text = MelonFunctions.charMult('▉', dataPASS.dash) 
                                               + MelonFunctions.charMult('-', 4 - dataPASS.dash);

        lockMenu = true;
        Cursor.visible = false;

        if (dataPASS.dash == 4 && dataPASS.connection == 4 && dataPASS.speed == 4)
        {
            steamFuncs.giveACHV("FULLUPGRADE");
        }

        if (dataPASS.dash == 4) steamFuncs.giveACHV("DASH");
        if (dataPASS.connection == 4) steamFuncs.giveACHV("CONNECTION");
        if (dataPASS.speed == 4) steamFuncs.giveACHV("SPEED");
        
        if(!dataPASS.deepSYSTEM)textCommands.switchMusic("mainMusic");
        else textCommands.switchMusic("deepSystem");
        StartCoroutine(STC.brokeIn());
    }

    private void buttonHelper(int id)
    {
        switch (id)
        {
            case 0:
                text.text = "INCREASE MOVEMENT SPEED";
                break;
            case 1:
                text.text = "INCREASE INITAL CONNECTION STRENGTH";
                break;
            case 2:
                text.text = "DECREASE THE WAIT TIME FOR THE DASH FUNCTION";
                break;
        }
    }

    private bool IsMouseOverObject(BoxCollider2D check)
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);
        return hit.collider != null && hit.collider == check;
    }

    
    
}
