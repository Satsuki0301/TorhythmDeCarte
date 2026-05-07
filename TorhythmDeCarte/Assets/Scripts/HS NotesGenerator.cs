using UnityEngine;

public class HSNotesGenerator : MonoBehaviour
{
    public GameObject notes;
    // « span 0.5f ‚Å 
    float span = 0.25f;

    //float span = 5.0f;
    float delta = 0;

    int spawnCount = 0;

    int maxSpawn = 32;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if(spawnCount >= maxSpawn)
        {
            return;
        }


        this.delta += Time.deltaTime;
        if (this.delta > this.span)
        {
            this.delta = 0f;
            GameObject go = Instantiate(notes);
            go.transform.position = new Vector3(10, 0, 0);

            spawnCount++;

        }
    }
}
