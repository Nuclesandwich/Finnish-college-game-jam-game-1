using UnityEngine;

public class LookAt : MonoBehaviour
{
    [Tooltip("PlayerModel (the sprite/anim root), parent of this pointer")]
    public Transform playerModel;

    private Vector3 baseLocalPos;

    void Start()
    {
        baseLocalPos = transform.localPosition;
    }

    void Update()
    {
        // world mouse position
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;

        // rotate pointer to aim at mouse
        Vector3 direction = (mousePos - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);

        // mouse side
        bool mouseIsRight = mousePos.x > playerModel.position.x;

        float absBaseX = Mathf.Abs(baseLocalPos.x);

        float newLocalX = (mouseIsRight ? 1f : -1f) * playerModel.localScale.x * absBaseX;
        transform.localPosition = new Vector3(newLocalX, baseLocalPos.y, baseLocalPos.z);

        //  Fix: flip only X, never Y
        float xFlip = (mouseIsRight ? 1f : -1f) * Mathf.Sign(playerModel.localScale.x);
        transform.localScale = new Vector3(
            xFlip * Mathf.Abs(transform.localScale.x),
            Mathf.Abs(transform.localScale.y),
            Mathf.Abs(transform.localScale.z)
        );
    }
}


