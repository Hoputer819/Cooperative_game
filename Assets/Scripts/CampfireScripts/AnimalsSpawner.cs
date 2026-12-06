using UnityEngine;

public class AnimalsSpawner : MonoBehaviour
{
    public GameObject animalsPrefab;
    public GameObject campfire;
    private int randomCounted = 8;
    private int randomCount;
    private float randomX;
    private float randomY;
    private float[] yPos = { 6f, -6f, 6f, 6f, -6f, -6f, 0.5f, 0.5f };//위,아,오위,왼위,오아,왼아,오,왼
    private float[] xPos = { 0f, 0f, 8f, -8f, 9.2f, -9.2f, 10f, -10f };
    private float timeInterval = 4f;
    private float timer = 0f;
    private GameObject obj;
    private SpriteRenderer sr;

    public Sprite wolf1;
    public Sprite wolf2;
    public Sprite wolf3;
    public Sprite wolf4;
    public Sprite wolf5;
    public Sprite wolf6;
    public Sprite wolf7;
    public Sprite wolf8;

    int count = 0;

    void Update()
    {
        timeInterval = campfire.transform.localScale.x * 5;

        timer += Time.deltaTime;

        if (timer >= timeInterval)
        {
            count++;
            Debug.Log($"동물 소환됨{count}");
            do{
                randomCount = Random.Range(0, yPos.Length); 
            }while (randomCounted == randomCount) ;
            randomCounted = randomCount;
            randomY = yPos[randomCount];
            randomX = xPos[randomCount];
            PlayerPrefs.SetInt("RandomCount",randomCount);
            obj = Instantiate(animalsPrefab, new Vector2(randomX, randomY), Quaternion.identity);
            sr = obj.GetComponent<SpriteRenderer>();

            switch (randomCount)
            {
                case 0:
                    sr.sprite = wolf1;
                    break;
                case 1:
                    sr.sprite = wolf2;
                    break;
                case 2:
                    sr.sprite = wolf3;
                    break;
                case 3:
                    sr.sprite = wolf4;
                    break;
                case 4:
                    sr.sprite = wolf5;
                    break;
                case 5:
                    sr.sprite = wolf6;
                    break;
                case 6:
                    sr.sprite = wolf7;
                    break;
                case 7:
                    sr.sprite = wolf8;
                    break;
            }

            timer = 0f;
        }
    }
}
