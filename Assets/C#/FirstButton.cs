using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    //シーン名で切り替える
    public void Load(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // InputField に入力された文字列で切り替える
    public void Load(InputField inputField)
    {
        Load(inputField.text);
    }
}
