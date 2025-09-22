using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    public GameObject level1Btt;
    public GameObject level2Btt;
    public GameObject level1Arrow;
    public GameObject level2Arrow;

    public GameObject defaultSkinBorderColor;
    public GameObject cyanSkinBorderColor;
    public GameObject yellowSkinBorderColor;

    public GameObject selectedSkinBorder;
    public GameObject selectedSkinName;
    public GameObject selectedSkinImage;

    public Sprite defaultSkinSprite;
    public Sprite cyanSkinSprite;
    public Sprite yellowSkinSprite;

    private string activeLevelName = "Level1";
    private string activeSkinName = "DefaultSkin";

    private Color32 defaultBorderColor = new Color32(102, 102, 102, 255);
    private Color32 cyanBorderColor = new Color32(0, 206, 209, 255);
    private Color32 yellowBorderColor = new Color32(218, 165, 32, 255);



    void Start()
    {
        level2Arrow.SetActive(false);
        PlayerPrefs.SetString("PlayerSkin", activeSkinName);
    }

    public void SelectLevel(string levelName)
    {
        activeLevelName = levelName;
        level1Arrow.SetActive(levelName == "Level1");
        level2Arrow.SetActive(levelName == "Level2");
    }

    public void SelectSkin(string skinName)
    {
        activeSkinName = skinName;
        switch (skinName)
        {
            case "DefaultSkin":
                selectedSkinName.GetComponent<TextMeshProUGUI>().text = "Default";
                selectedSkinBorder.GetComponent<Image>().color = defaultBorderColor;
                selectedSkinImage.GetComponent<Image>().sprite = defaultSkinSprite;
                break;
            case "CyanSkin":
                selectedSkinName.GetComponent<TextMeshProUGUI>().text = "Cyan";
                selectedSkinBorder.GetComponent<Image>().color = cyanBorderColor;
                selectedSkinImage.GetComponent<Image>().sprite = cyanSkinSprite;
                break;
            case "YellowSkin":
                selectedSkinName.GetComponent<TextMeshProUGUI>().text = "Yellow";
                selectedSkinBorder.GetComponent<Image>().color = yellowBorderColor;
                selectedSkinImage.GetComponent<Image>().sprite = yellowSkinSprite;
                break;
            default:
                selectedSkinName.GetComponent<TextMeshProUGUI>().text = "Default";
                selectedSkinBorder.GetComponent<Image>().color = defaultBorderColor;
                selectedSkinImage.GetComponent<Image>().sprite = defaultSkinSprite;
                break;
        }
        PlayerPrefs.SetString("PlayerSkin", activeSkinName);
    }

    public void PlayLevel()
    {
        SceneManager.LoadScene(activeLevelName);
    }
    
    public void QuitGame()
    {
        Application.Quit();
    }

}
