using UnityEngine;

public class HSNotesGenerator : MonoBehaviour
{
    public GameObject notes;
    float span = 0.5f;
    float delta = 0;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        this.delta += Time.deltaTime;
        if (this.delta > this.span)
        {
            this.delta = 0;
            GameObject go = Instantiate(notes);
            go.transform.position = new Vector3(10, 0, 0);
        }
    }
}
