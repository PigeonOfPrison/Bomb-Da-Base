
using UnityEngine;
using Unity.Cinemachine;
using Unity.Mathematics;

public class Parallax : MonoBehaviour
{
    [Header("Parallax Settings")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float parallaxEffectMultiplier = 0.5f;
    [SerializeField] private bool infiniteHorizontal = true;
    [SerializeField] private bool infiniteVertical = false;

    private Vector3 lastCameraPosition;
    private float textureUnitSizeX;
    private float textureUnitSizeY;

    void Start()
    {
        if (cameraTransform == null)
        {
            Debug.Log("No camera Object attatched. Looking for cineMachineBrain camera.");

            var cinemachineBrain = GetComponent<CinemachineBrain>();
            if (cinemachineBrain != null)
                cameraTransform = cinemachineBrain.transform;
            else
                cameraTransform = Camera.main.transform;

        }

        lastCameraPosition = cameraTransform.position;

        Sprite sprite = GetComponent<SpriteRenderer>().sprite;
        Texture2D texture = sprite.texture;
        textureUnitSizeX = texture.width / sprite.pixelsPerUnit;
        textureUnitSizeY = texture.height / sprite.pixelsPerUnit;
    }

    void LateUpdate()
    {
        Vector3 deltaMovement = cameraTransform.position - lastCameraPosition;

        transform.position += new Vector3(
            deltaMovement.x * parallaxEffectMultiplier,
            deltaMovement.y * parallaxEffectMultiplier,
            0
        );

        lastCameraPosition = cameraTransform.position;

        if (infiniteHorizontal)
        {
            if (Mathf.Abs(cameraTransform.position.x - transform.position.x) >= textureUnitSizeX)
            {
                float offsetPositionX = (cameraTransform.position.x - transform.position.x) % textureUnitSizeX;
                transform.position = new Vector3(
                    cameraTransform.position.x - offsetPositionX,
                    cameraTransform.position.y,
                    transform.position.z
                );

            }

        }

        if (infiniteVertical)
        {
            if (Mathf.Abs(cameraTransform.position.y - transform.position.y) >= textureUnitSizeY)
            {
                float offsetPositionY = (cameraTransform.position.y - transform.position.y) % textureUnitSizeY;
                transform.position = new Vector3(
                    cameraTransform.position.x,
                    cameraTransform.position.y - offsetPositionY,
                    transform.position.z
                );

            }
        }

    }
}
