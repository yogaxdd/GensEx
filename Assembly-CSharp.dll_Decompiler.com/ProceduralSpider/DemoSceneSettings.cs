using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProceduralSpider;

public class DemoSceneSettings : MonoBehaviour
{
	private void Awake()
	{
		Cursor.lockState = (CursorLockMode)1;
	}

	private void Update()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (Input.GetKeyDown((KeyCode)27))
		{
			Scene activeScene = SceneManager.GetActiveScene();
			SceneManager.LoadScene(activeScene.buildIndex);
		}
	}
}
