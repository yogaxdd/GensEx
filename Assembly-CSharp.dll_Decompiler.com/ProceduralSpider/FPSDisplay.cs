using UnityEngine;

namespace ProceduralSpider;

public class FPSDisplay : MonoBehaviour
{
	private GUIStyle style = new GUIStyle();

	private Rect labelRect = new Rect((float)(Screen.width - 160), 10f, 150f, 20f);

	private float updateInterval = 0.2f;

	private float fpsAccum;

	private int frames;

	private float timeLeft;

	private float fps;

	private void Start()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		style.fontSize = 16;
		style.normal.textColor = Color.white;
		timeLeft = updateInterval;
		QualitySettings.vSyncCount = 0;
	}

	private void Update()
	{
		timeLeft -= Time.deltaTime;
		fpsAccum += 1f / Time.deltaTime;
		frames++;
		if (timeLeft <= 0f)
		{
			fps = fpsAccum / (float)frames;
			timeLeft = updateInterval;
			fpsAccum = 0f;
			frames = 0;
		}
	}

	private void OnGUI()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		GUI.Label(labelRect, $"FPS: {fps:F1}", style);
	}

	public FPSDisplay()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
	}
}
