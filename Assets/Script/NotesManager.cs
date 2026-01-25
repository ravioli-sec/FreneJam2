using System.Collections;
using UnityEngine;

public class NotesManager : MonoBehaviour
{
    [SerializeField] GameObject note;

    public float[] part1;
    private float offset_1;

    private float offset_2;

    public float[] part3;
    public float[] part4;
    public float[] part5;
    public float[] part6;
    public float[] part7;
    public float[] part8;
    public float[] part9;
    public float[] part10;
    public float[] part11;
    public float[] part12;
    public float[] part13;
    public float[] part14;
    public float[] part15;
    public float[] part16;
    public float[] part17;

    void Start()
    {
        part_1();
        part_2(offset_1);
        StartCoroutine(song_timing());
    }

    private IEnumerator song_timing()
    {
        yield return new WaitForSeconds(93);
        General.BPM = 196 * 2;
    }

    private void part_1()
    {
        float pos;
        Vector2 rotatedPos = new Vector2();

        int offset = 0;

        for (int i = 0; i < part1.Length; i++)
        {
            pos = i * 2 + 2f + offset;
            rotatedPos = Random.insideUnitCircle.normalized * pos;

            if (part1[i] == 1)
            {
                Instantiate(note, rotatedPos, Quaternion.identity);
            }
            else if(part1[i] == 2)
            {
                Instantiate(note, rotatedPos, Quaternion.identity);
                Instantiate(note, rotatedPos + rotatedPos.normalized, Quaternion.identity);
                offset += 1;
            }
            else if(part1[i] == 3) //Pour une seule note sérieux je vous hais meshuggah
            {
                Instantiate(note, rotatedPos, Quaternion.identity);
                Instantiate(note, rotatedPos + rotatedPos.normalized, Quaternion.identity);
                Instantiate(note, rotatedPos + rotatedPos.normalized * 2, Quaternion.identity);
                offset += 2;
            }
        }

        offset_1 = offset + part1.Length * 2;
    }

    private void part_2(float offset1)
    {
        float pos;
        Vector2 rotatedPos = new Vector2();

        for (int i = 0; i < 140; i++)
        {
            pos = i * 2 + 2f + offset_1;
            rotatedPos = Random.insideUnitCircle.normalized * pos;
            
            Instantiate(note, rotatedPos, Quaternion.identity);
        }

        offset_2 = offset1 + 140 * 4;
    }
}
