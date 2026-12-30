using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerObject : MonoBehaviour
{
    public GameObject menuPanel;
    private GameObject prefabInstance;

    // Start just above the platform under the spawn point so the ball lands almost at once.
    static void DropOntoPlatform(Transform ball)
    {
        Physics.SyncTransforms();
        var origin = ball.position + Vector3.up * 60f;
        float best = float.MaxValue; Vector3 point = default;
        foreach (var h in Physics.RaycastAll(origin, Vector3.down, 200f, ~0, QueryTriggerInteraction.Ignore))
        {
            if (h.collider.transform.IsChildOf(ball) || !h.collider.GetComponentInParent<ObjectRotation>()) continue;
            if (h.distance < best) { best = h.distance; point = h.point; }
        }
        if (best == float.MaxValue) return;
        float r = ball.GetComponent<Collider>() ? ball.GetComponent<Collider>().bounds.extents.y : .5f;
        ball.position = point + Vector3.up * (r + .25f);
    }

    private void Start()
    {
        menuPanel = Manager.manager.menuPanelController;
        Debug.Log(CurrentBall.numberOfList);
        //gameObject.GetComponent<Rigidbody>().mass = Manager.manager.AddBallToStoreController.ballPrefab[CurrentBall.numberOfList].GetComponent<Rigidbody>().mass;
        //gameObject.transform.localScale = CurrentBall.oginalSize;
        //gameObject.GetComponent<MeshRenderer>().materials = Manager.manager.AddBallToStoreController.ballPrefab[CurrentBall.numberOfList].GetComponent<MeshRenderer>().sharedMaterials;
        prefabInstance = BallCatalog.Create(CurrentBall.numberOfList);
        prefabInstance.transform.SetParent(this.transform);
        prefabInstance.transform.localPosition=new Vector3(0,5,0);
        DropOntoPlatform(prefabInstance.transform);
        prefabInstance.tag = "Player";
        Juice.AttachTrail(prefabInstance);

        if (FollowCamera.Instance != null) FollowCamera.Instance.target = prefabInstance.transform;
    }
}