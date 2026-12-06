using UnityEngine;

public class RightBlock : Block
{
    public FanPlayer fanPlayer;
    public GameObject obj;

    void Update()
    {
        timer += Time.deltaTime;

        if (fanPlayer.right && isTrigger)
        {
            triggered = false;
            coolTime = 100;
            if (obj.transform.localScale.x < 1f)
            {
                obj.transform.localScale += new Vector3(0.25f, 0.25f, 0.25f);
            }
            Destroy(collision.gameObject);
        }

        else if (fanPlayer.up && !isTrigger && timer > coolTime)
        {
            if (obj.transform.localScale.x > 0.21f)
            {
                obj.transform.localScale -= new Vector3(0.2f, 0.2f, 0.2f);
            }
            timer = 0f;
        }

        else if (triggered && !isTrigger)
        {
            triggered = false;
            if (obj.transform.localScale.x > 0.21f)
            {
                obj.transform.localScale -= new Vector3(0.2f, 0.2f, 0.2f);
            }
        }
    }
}
