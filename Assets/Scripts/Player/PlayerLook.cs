using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [SerializeField] float mouseSense;
    [SerializeField] Transform player, playerArms;
    float xAxisClamp = 0;

    // Update is called once per frame
    void Update()
    {
        //Cursor.lockState = CursorLockMode.Locked;

        float rotateX = Input.GetAxis("Mouse X") * mouseSense;
        float rotateY = Input.GetAxis("Mouse Y") * mouseSense;

        xAxisClamp -= rotateY;

        Vector3 rotPlayer = player.rotation.eulerAngles;

        rotPlayer.y += rotateX;

        if (xAxisClamp > 66)
        {
            xAxisClamp = 66;
        }
        else if (xAxisClamp < -66)
        {
            xAxisClamp = -66;
        }

        playerArms.localRotation = Quaternion.Euler(xAxisClamp, 0, 0);
        player.rotation = Quaternion.Euler(rotPlayer);
    }
}
