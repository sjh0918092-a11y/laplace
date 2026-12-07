using UnityEngine;

public class tictactoe : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int[] scores = new int[9];   // 숫자 9칸짜리 배열. 처음엔 전부 0
        scores[0] = 1;             // 1번 칸에 1 넣기
        scores[4] = 2;             // 5번 칸에 2 넣기

        string text = "";

        for (int i = 0; i < 9; i++)
        {
            if (scores[i] == 0)
            {
                text = text + ".";
            }
            if (scores[i] == 1)
            {
                text = text + "O";
            }
            if (scores[i] == 2)
            {
                text = text + "X";
            }
            if (i == 2)
            {
                text = text + "\n";
            }
            if (i == 5)
            {
                text = text + "\n";
            }
        }
        Debug.Log(text);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
