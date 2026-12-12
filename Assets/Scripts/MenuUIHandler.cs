using System.Data;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuUIHandler : MonoBehaviour
{
    public TMP_InputField nameInput;
    public TextMeshProUGUI bestScore;
    
    void Start()
    {
        if (MenuManager.Instance != null && MenuManager.Instance.bestScore > 0)
        {
            bestScore.text = $"Best Score : {MenuManager.Instance.bestPlayer} : {MenuManager.Instance.bestScore}";
        }
        else
        {
            bestScore.text = "Best Score : None : 0";
        }
    }

    public void StartNew ()
    {
        if (MenuManager.Instance != null)
        {
            string enteredName = nameInput.text;
            MenuManager.Instance.currentPlayer = string.IsNullOrWhiteSpace(enteredName) ? "Player" : enteredName;
        }

        SceneManager.LoadScene("main");
    }

    public void Exit()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}