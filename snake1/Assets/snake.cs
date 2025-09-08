using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{   public  ui ui;
    // Start is called before the first frame update
    public int a = 0;
    public float TimeSpeed = 0.1f;
    public Transform bodyPrefab;
    List<Transform> bodies = new List<Transform>();
    void Start()
    { 
      Time.timeScale = TimeSpeed;
        ResetStage();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.W)&&a!=3)
        { a = 1; }
        if (Input.GetKeyUp(KeyCode.A) && a != 4)
        { a = 2; }
        if (Input.GetKeyUp(KeyCode.S) && a != 1)
        { a = 3; }
        if (Input.GetKeyUp(KeyCode.D) && a != 2)
        { a = 4; }
    //    switch (a)
    //    {
    //        case 1:
    //    transform.Translate(0, 1, 0);
    //    break;
    //case 2: transform.Translate(-1, 0, 0);
    //    break;
    //case 3: transform.Translate(0, -1, 0);
    //    break;
    //case 4: transform.Translate(1, 0, 0);
    //    break; 
    //    }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Replicator"))
        { bodies.Add(Instantiate(bodyPrefab, transform.position, Quaternion.identity));
           ui.AddScore();
        }
        if (collision.CompareTag("wall") || collision.CompareTag("body"))
        {
            Debug.Log("game over");
            ResetStage();
            ui.ResetScore();
        }
    }


    
    private void FixedUpdate()
    {for (int i = bodies.Count-1; i > 0; i--)
        { bodies[i].position=bodies[i-1].position; };
        switch (a)
        {
            case 1:
                transform.Translate(0, 0.5f, 0);
                break;
            case 2:
                transform.Translate(-0.5f, 0, 0);
                break;
            case 3:
                transform.Translate(0, -0.5f, 0);
                break;
            case 4:
                transform.Translate(0.5f, 0, 0);
                break;
        }
    }
     void ResetStage()
    {
        transform.position = Vector3.zero;
        a = 0;
        for (int i = 1; i < bodies.Count; i++) { Destroy(bodies[i].gameObject); }
        bodies.Clear();
        bodies.Add(transform);

    }
}
