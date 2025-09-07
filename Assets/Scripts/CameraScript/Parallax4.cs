using UnityEngine;

/* If the background is jittering, there might be 2 reasons :
    1) The pixel perfect Camera :
        disable it, or put the correct values.
    2) the servicing order of the scripts :
        go to project settings -> script execution order -> 
        Add script to custom order (the plus sign on the riht at the end of the list) -> Apply
    
    3) Some say that changing the LateUpdate() to FixedUpdate() also helps, not tried personally.
*/

public class Parallax4 : MonoBehaviour
{
    private Transform cameraTransform;
    private Vector3 lastCameraPosition;
    private float textureUnitSizeX;
    private float textureUnitSizeY;
    [SerializeField] private Vector2 parallaxEffectMultiplier = new(0.5f, 1);
    [SerializeField] private bool isInfiniteHorizontal = true;
    [SerializeField] private bool isInfiniteVertical = false;
    [SerializeField] private float smoothingX = 1f;

    private void Start()
    {
        cameraTransform = Camera.main.transform;
        lastCameraPosition = cameraTransform.position;

        Sprite sprite = GetComponent<SpriteRenderer>().sprite;
        Texture2D texture = sprite.texture;

        textureUnitSizeX = texture.width * transform.localScale.x / sprite.pixelsPerUnit;
        textureUnitSizeY = texture.height * transform.localScale.y / sprite.pixelsPerUnit;

        Vector3 playerPosition = GameObject.FindGameObjectWithTag("Player").transform.position;
        transform.position = new (playerPosition.x , playerPosition.y + 0.25f * textureUnitSizeY, transform.position.z);
    }

    private void LateUpdate()
    {
        Vector3 deltaMovement = cameraTransform.position - lastCameraPosition;
        transform.position += new Vector3(
            deltaMovement.x * parallaxEffectMultiplier.x,
            deltaMovement.y * parallaxEffectMultiplier.y
        );

        lastCameraPosition = cameraTransform.position;

        //Debug.Log($"Texture unit size X: {textureUnitSizeX}");

        if (isInfiniteHorizontal)
        {
            if (Mathf.Abs(cameraTransform.position.x - transform.position.x) >= textureUnitSizeX)
            {
                float offsetPositionX = (cameraTransform.position.x - transform.position.x) % textureUnitSizeX;
                transform.position = new(cameraTransform.position.x + offsetPositionX, transform.position.y);
                //Vector3 targetPositionX = new(cameraTransform.position.x + offsetPositionX, transform.position.y, transform.position.z);

                //transform.position = Vector3.Lerp(transform.position, targetPositionX, smoothingX * Time.deltaTime);
            }
        }

        if (isInfiniteVertical)
        {
            if (Mathf.Abs(cameraTransform.position.y - transform.position.y) >= textureUnitSizeY)
            {
                float offsetPositionY = (cameraTransform.position.y - transform.position.y) % textureUnitSizeY;
                transform.position = new(transform.position.x, cameraTransform.position.y + offsetPositionY, transform.position.z);
            }
        }
    }
}