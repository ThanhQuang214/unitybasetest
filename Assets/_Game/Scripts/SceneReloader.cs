using UnityEngine;
using UnityEngine.SceneManagement;

// Gắn vào nút Reset: Button.onClick -> SceneReloader.Reload
public class SceneReloader : MonoBehaviour
{
    public void Reload() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
}
