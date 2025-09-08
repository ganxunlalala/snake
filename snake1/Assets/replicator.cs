using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class star : MonoBehaviour
{
    // Start is called before the first frame update
    public Collider2D RepilcatorArea;
    void Start()
    {
         Randomposition();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //RepilcatorArea.bounds.min.x;
        //RepilcatorArea.bounds.min.y;
        //RepilcatorArea.bounds.max.x;
        //RepilcatorArea.bounds.max.y;
        Randomposition();
    }

    void Randomposition()
    {

        transform.position = new Vector2(Random.Range(RepilcatorArea.bounds.min.x,
        RepilcatorArea.bounds.max.x),
        Random.Range(RepilcatorArea.bounds.min.y,
        RepilcatorArea.bounds.max.y));
    }
    }