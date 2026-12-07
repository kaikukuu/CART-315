using UnityEngine;
// This script is used to make a sprite always face the camera, creating a billboard effect and is adapted from this unity video tutorial: https://www.youtube.com/watch?v=FjJJ_I9zqJo
public class catSpriteSet
{
    public string mood;
    public Sprite catSprite;
}

public class SpriteBillboard : MonoBehaviour
{
    [SerializeField] private bool freezeXZAxis = true;
    [SerializeField] private catSpriteSet[] catSprites;

    // Update is called once per frame
    void LateUpdate()
    {

        if (freezeXZAxis)
        {
            transform.rotation = Quaternion.Euler(0f, Camera.main.transform.rotation.eulerAngles.y, 0f);
        }
        else
        {
            transform.LookAt(Camera.main.transform.position);
        }

    }
}
