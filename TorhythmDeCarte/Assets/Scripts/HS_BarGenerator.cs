using UnityEngine;

public class HSBarGenerator : MonoBehaviour
{

    public GameObject bar;
    float span = 4.0f;
    float delta = 0;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.delta += Time.deltaTime;
        if(this.delta > this.span)
        {
            this.delta = 0;
            GameObject go = Instantiate(bar);
            go.transform.position = new Vector3(10, 0, 0);
        }
    }
}
