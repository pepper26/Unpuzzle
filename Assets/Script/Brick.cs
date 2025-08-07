using UnityEngine;
using UnityEngine.UI;

public class Brick : MonoBehaviour
{
    private float moveSpeed = 20f;
    public Vector3 moveDirection;
    private float stopOffset = 0.75f;

    private bool isMoving = false;
    private Vector3 targetPosition;
    private Vector3 StartPosition;
    public LayerMask layerMask;

    public bool isLocked;     
    public int lockPoint = 5;       
    public GameObject lockOverlay; 
    public Text lockText;

    public bool isWall = false;

    public void Awake()
    {
        StartPosition = this.transform.position;
        if (isLocked)
        {
            lockOverlay.SetActive(true);

        }
        else
        {
            lockOverlay.SetActive(false);
        }
        lockText.text = lockPoint.ToString();
    }
    void Update()
    {
        if (isLocked)
        {
            lockOverlay.SetActive(true);
            lockText.text = lockPoint.ToString();
        }
        else
        {
            lockOverlay.SetActive(false);
            if (isMoving)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

                if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
                {
                    isMoving = false;
                }

                if (Vector3.Distance(transform.position, StartPosition) > 10f)
                {
                    gameObject.SetActive(false);

                }
            }
        }
    }

    public void Move()
    {
        if(!isLocked)
        {
            LevelManager.Instance.TargetWin();
            AudioManager.instance.PlaySFX("move");
            if (Physics.Raycast(transform.position, moveDirection, out RaycastHit hit, 10f, layerMask))
            {
                isWall = true;
                if (isWall)
                {
                    AudioManager.instance.PlaySFX("block");
                }
                Vector3 hitPoint = hit.point;
                Vector3 offset = moveDirection.normalized * stopOffset;
                targetPosition = hitPoint - offset;
                isMoving = true;
            }
            else
            {
                // ko vật
                gameObject.tag = "Untagged";
                isWall = false;
                targetPosition = transform.position + moveDirection.normalized * 100f;
                gameObject.layer = LayerMask.NameToLayer("Default");
                isMoving = true;
            }
            LevelManager.Instance.CheckRemainingBricks();
        }
    }

    public void ReduceLock()
    {
        lockPoint--;

        if (lockPoint <= 0)
        {
            isLocked = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Saw"))
        {
            gameObject.SetActive(false);
            AudioManager.instance.PlaySFX("faded");
            LevelManager.Instance.CheckRemainingBricks();
        }
    }

}
