
using UnityEngine.SceneManagement;

public class PlayerBody: BasicBody
{
    protected override void HandleDeath()
    {
        SceneManager.LoadScene(2);
    }
}
