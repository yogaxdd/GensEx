using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndScreen : MonoBehaviour
{
	public int sceneIndex;

	public Selectable btn;

	public GameObject baseGameMessage;

	public GameObject kaizoMessage;

	private void Start()
	{
		btn.Select();
		baseGameMessage.SetActive(false);
		kaizoMessage.SetActive(false);
	}

	public void Restart()
	{
		SceneManager.LoadScene(sceneIndex);
	}

	public void NewsletterLink()
	{
		Application.OpenURL("https://tykenn.games");
	}

	public void WishlistLink()
	{
		Application.OpenURL("https://store.steampowered.com/app/4171850/Trees_Hate_You");
	}

	public void Quit()
	{
		Application.Quit();
	}
}
