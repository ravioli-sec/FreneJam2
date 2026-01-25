using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Receptor : MonoBehaviour
{
    [SerializeField] GameObject bad_timing;

    [SerializeField] RawImage[] jenses;

    private GameObject[] notes = new GameObject[3];

    private bool missedTolerance;

    void Update()
    {
        if(General.lives <= 4)
        {
            jenses[4].enabled = false;
        }
        if(General.lives <= 3)
        {
            jenses[3].enabled = false;
        }
        if(General.lives <= 2)
        {
            jenses[2].enabled = false;
        }
        if(General.lives <= 1)
        {
            jenses[1].enabled = false;
        }
        if(General.lives <= 0)
        {
            SceneManager.LoadScene(0);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (notes[0] != null)
            {
                notes[0].GetComponent<Note>().isClicked = true;
                notes[0].GetComponent<Note>().Clicked();
            }
            else
            {
                if (!missedTolerance)
                {
                    General.lives -= 1;
                    GameObject inst = Instantiate(bad_timing, GameObject.Find("Canvas").transform);
                    inst.transform.position = transform.position + Vector3.up * 1.5f;
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Note")
        {
            if (notes[2] != null)
            {
                print("too many notes");
            }
            else if(notes[1] != null)
            {
                notes[2] = collision.gameObject;
            }
            else if(notes[0] != null)
            {
                notes[1] = collision.gameObject;
            }
            else
            {
                notes[0] = collision.gameObject;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Note")
        {
            if (notes[0] != null)
            {
                if (!notes[0].GetComponent<Note>().isClicked)
                {
                    General.lives -= 1;
                    StopCoroutine(missed());
                    StartCoroutine(missed());
                }

                notes[0] = notes[1];
                notes[1] = notes[2];
                notes[2] = null;
            }
            else
            {
                print("c'est chelou là");
            }
        }
    }

    private IEnumerator missed()
    {
        missedTolerance = true;
        yield return new WaitForSeconds(0.15f);
        missedTolerance = false;
    }
}
