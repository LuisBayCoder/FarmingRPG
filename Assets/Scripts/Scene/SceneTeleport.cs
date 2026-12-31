using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class SceneTeleport : MonoBehaviour
{
    [SerializeField] private SceneName sceneNameGoto = SceneName.Scene1_Farm;
    [SerializeField] private Vector3 scenePositionGoto = new Vector3();
    [SerializeField] private bool useSceneXWhenZero = false;
    [SerializeField] private bool useSceneYWhenZero = false;


    private void OnTriggerStay2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();

        if (player != null)
        {
            //  Calculate players new position

            bool useCurrentX = Mathf.Approximately(scenePositionGoto.x, 0f) && !useSceneXWhenZero;
            float xPosition = useCurrentX ? player.transform.position.x : scenePositionGoto.x;

            bool useCurrentY = Mathf.Approximately(scenePositionGoto.y, 0f) && !useSceneYWhenZero;
            float yPosition = useCurrentY ? player.transform.position.y : scenePositionGoto.y;

            float zPosition = 0f;

            // Teleport to new scene
            SceneControllerManager.Instance.FadeAndLoadScene(sceneNameGoto.ToString(), new Vector3(xPosition, yPosition, zPosition));

        }

    }
}
