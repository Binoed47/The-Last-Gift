using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class IntroCallController : MonoBehaviour
{
    [SerializeField] private Image monochromeOverlay;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private DialogueManager dialogue;
    [SerializeField] private UIController ui;

    [SerializeField] private DeliveryTruck truck;
    [SerializeField] private SpriteRenderer[] scenery;
    [SerializeField] private Shader monochrome;
    private Material[] introMaterials;

    private void Start()
    {
        introMaterials = new Material[scenery.Length];
        for (int i = 0; i < scenery.Length; i++)
        {
            var renderer = scenery[i];
            var material = new Material(monochrome) { mainTexture = renderer.sprite.texture };
            renderer.sharedMaterial = material;
            introMaterials[i] = material;
        }

        monochromeOverlay.gameObject.SetActive(true);
        mainCamera.backgroundColor = new Color(0.11f, 0.11f, 0.12f);
        dialogue.OnColorShift += ShiftToColor;
        StartCoroutine(PlayIntroRoutine());
    }

    private void OnDestroy()
    {
        foreach (var material in introMaterials)
            Destroy(material);

        if (dialogue != null)
        {
            dialogue.OnColorShift -= ShiftToColor;
        }
    }

    private IEnumerator PlayIntroRoutine()
    {
        var ac = AudioController.Instance;
        if (ac != null)
        {
            ac.PlayBgm(ac.bgmExterior);
            ac.StopAmbient();
        }

        yield return ui.FadeFromBlack(0.8f);

        bool done = false;
        dialogue.PlayDialogue(StoryData.GetIntroCallLines(), () => done = true);
        yield return new WaitUntil(() => done);

        if (ac != null)
            ac.PlaySfx(ac.sfxCarDoor);
        float rightEdge = mainCamera.ViewportToWorldPoint(new Vector3(1, 0.5f, 10)).x;
        yield return truck.Drive(rightEdge - truck.transform.position.x + 4.5f, 2.1f, false);
        yield return ui.FadeToBlack(0.75f);

        if (GameManager.Instance != null)
            GameManager.Instance.LoadScene(GameManager.SceneExterior);
    }

    private void ShiftToColor()
    {
        StartCoroutine(ColorShiftRoutine());
    }

    private IEnumerator ColorShiftRoutine()
    {
        ui.TriggerFlicker(0.25f);
        Color startCam = mainCamera.backgroundColor;
        Color endCam = new Color(0.14f, 0.10f, 0.22f);
        Color startOverlay = monochromeOverlay.color;

        float t = 0f;
        while (t < 0.8f)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / 0.8f);
            foreach (var material in introMaterials)
                material.SetFloat("_ColorAmount", k);
            mainCamera.backgroundColor = Color.Lerp(startCam, endCam, k);
            monochromeOverlay.color = new Color(startOverlay.r, startOverlay.g, startOverlay.b, Mathf.Lerp(startOverlay.a, 0f, k));
            yield return null;
        }

        monochromeOverlay.gameObject.SetActive(false);
    }
}
