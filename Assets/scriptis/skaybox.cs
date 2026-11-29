using UnityEngine;

public class skaybox : MonoBehaviour
{
   [SerializeField] private float rotationSpeed = 1.5f;

    private Material skyboxMaterial;

    private void Awake()
    {
        skyboxMaterial = RenderSettings.skybox;
    }

    private void Update()
    {
        if (skyboxMaterial != null && skyboxMaterial.HasProperty("_Rotation"))
        {
            float currentRotation = skyboxMaterial.GetFloat("_Rotation");
            skyboxMaterial.SetFloat("_Rotation", (currentRotation + rotationSpeed * Time.deltaTime) % 360f);
        }
    }

    private void OnDestroy()
    {
        // Evita deixar o material girado no editor após sair do Play Mode
        if (skyboxMaterial != null && skyboxMaterial.HasProperty("_Rotation"))
        {
            skyboxMaterial.SetFloat("_Rotation", 0f);
        }
    }
}
