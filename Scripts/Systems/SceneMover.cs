using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneMover : MonoBehaviour
{
    public GameObject go;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) go.SetActive(!go.activeSelf);
    }
    public void ChangeScene(int ind)
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(ind);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
