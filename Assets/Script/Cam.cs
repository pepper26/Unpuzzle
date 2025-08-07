using UnityEngine;

public class Cam : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Brick brick = hit.collider.GetComponent<Brick>();
                if (brick != null)
                {
                    
                    if (LevelManager.Instance.isEnd == false && brick.isLocked == false)
                    {
                        brick.Move();
                        if (brick.isWall == false)
                        {
                            LevelManager.Instance.CheckBricks();
                        }
                    }
                }
            }
        }
    }
}
