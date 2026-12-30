using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class ObjectRotation : MonoBehaviour
{
    public float rotationSpeed;
    [HideInInspector]public bool newPlatformCreated;
    private GameObject respawnColider;
    public int distanceBetweenPlatform;
    private GameObject arrow;
    private bool rotationActive;
    public int platformLevel;

    enum PositionPlatform
    {
        up=0,
        right=1,
        down=2,
        left=3,
    }
    
    PositionPlatform setplatformPosition;
    
   

    private void Start()
    {
        if (!GetComponent<PlatformFairy>()) gameObject.AddComponent<PlatformFairy>();
        respawnColider = GameObject.Find("Respawn");
        platformLevel = Manager.manager.getLevel();
        rotationActive = false;
        newPlatformCreated = false;
        setplatformPosition = (PositionPlatform) Random.Range(0,3);//(PositionPlatform) Random.Range(0,3);
        var direction = transform.Find("Arrow");
        if (direction) direction.localRotation = Quaternion.Euler(0,90*(int)setplatformPosition,0);
        arrow = direction ? direction.gameObject : null;

    }


    private void OnCollisionEnter(Collision otherObject)
    {
        if (!otherObject.gameObject.CompareTag("Player")) return;
        rotationActive = true;
        if (!newPlatformCreated)
        {
            Manager.manager.updateLevel();
            Manager.manager.ballHitPlatformAudioSource.Play();
            Juice.Burst(otherObject.GetContact(0).point, new Color(1f, .75f, .25f));
            if (FollowCamera.Instance) FollowCamera.Instance.Shake(0.25f, 0.2f);
            GameSettings.Vibrate();
            GameObject whichPlatform = Manager.manager.customPlatforms[Random.Range(0, Manager.manager.customPlatforms.Count)];
            Vector3 whichPlatformSizeV3d = whichPlatform.GetComponent<Renderer>().bounds.size;
            switch (setplatformPosition)
            {
                case PositionPlatform.up:
                    whichPlatformSizeV3d.x = 0;
                    break;
                case PositionPlatform.down:
                    whichPlatformSizeV3d.x = 0;
                    whichPlatformSizeV3d.z = -whichPlatformSizeV3d.z;
                    break;
                case PositionPlatform.left:
                    whichPlatformSizeV3d.x = -whichPlatformSizeV3d.x;
                    whichPlatformSizeV3d.z = 0;
                    break;
                case PositionPlatform.right:
                    whichPlatformSizeV3d.z = 0;
                    break;
            }

            Instantiate(whichPlatform,
                new Vector3(gameObject.transform.position.x + whichPlatformSizeV3d.x,
                    gameObject.transform.position.y - 15 * distanceBetweenPlatform,
                    gameObject.transform.position.z + whichPlatformSizeV3d.z), new Quaternion());
            newPlatformCreated = true;
            
            if (respawnColider) respawnColider.transform.localPosition = new Vector3(0, this.transform.position.y - 50, 0);
            
        }
    }
    
    // Scripted input used only by AutoCapture to demo the game.
    void BotTilt()
    {
        Vector3 dir = arrow.transform.forward;
        dir.y = 0;
        dir.Normalize();
        float tilt = Vector3.Angle(transform.up, Vector3.up);
        float k = tilt < 14f ? 1f : -0.6f;
        transform.Rotate(Vector3.back, dir.x * k * 0.5f, Space.World);
        transform.Rotate(Vector3.right, dir.z * k * 0.5f, Space.World);
    }
    void Update()
    {
        if (platformLevel+2 == Manager.manager.getLevel())
        {
            Destroy(gameObject);
        }
        
        if (rotationActive && Time.timeScale > 0f)
        {
            if (AutoCapture.BotActive && arrow) BotTilt();
            else if (Manager.manager.joystickActivated)
            {
                var manager = Manager.manager;
                if (manager.LeftStick) transform.Rotate(Vector3.back, manager.LeftStick.Horizontal);
                if (manager.RightStick) transform.Rotate(Vector3.right, manager.RightStick.Vertical);
            }
            else
            {

                Vector3 dir = Vector3.zero;

                dir.x = Input.acceleration.y;
                dir.z = Input.acceleration.x;

                if (dir.sqrMagnitude > 1) dir.Normalize();
                dir *= Time.deltaTime;

                transform.Rotate(Vector3.right, dir.x * rotationSpeed);
                transform.Rotate(Vector3.back, dir.z * rotationSpeed);


            }

        }


    }
}



