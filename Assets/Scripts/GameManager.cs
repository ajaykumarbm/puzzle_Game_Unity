using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private Sprite bgImage;

    public List<Button> btns = new List<Button>();

    public Sprite[] puzzles;

    public List<Sprite> gamePuzzules = new List<Sprite>();

    private bool firstGuss, secoundGess;

    private int turns;
    private int matches;
    private int gameGuesses;

    public TextMeshProUGUI turunsText;
    public TextMeshProUGUI matchesText;

    private int firstGuessesIndex, secoundGuessesIndex;

    private string firstGuessesPuzzle, secoundGuessesPuzzle;

    public GameObject finalWindow;

    private void Awake()
    {
        puzzles = Resources.LoadAll<Sprite>("Images");
    }

    private void Start()
    {
        GetButtons();
        Addlisteners();
        AddGamePuzzles();
        Shuffle(gamePuzzules);

        gameGuesses = gamePuzzules.Count / 2;
    }

    private void Update()
    {
        turunsText.text = turns.ToString();
        matchesText.text = matches.ToString();
    }

    void GetButtons()
    {
        GameObject[] objects = GameObject.FindGameObjectsWithTag("puzzleBtn");

        for (int i = 0; i < objects.Length; i++)
        {
            btns.Add(objects[i].GetComponent<Button>());
            btns[i].image.sprite = bgImage;
        }
    }

    void AddGamePuzzles()
    {
        int looper = btns.Count;
        int index = 0;
        for (int i = 0; i < looper; i++)
        {
            if (index == looper / 2)
            {
                index = 0;
            }
            gamePuzzules.Add(puzzles[index]);
            index++;
        }
    }

    void Addlisteners()
    {
        foreach (Button button in btns)
        {
            button.onClick.AddListener(PickPuzzle);
        }
    }

    public void PickPuzzle()
    {
        //string name = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.name;

        if (!firstGuss)
        {
            firstGuss = true;
            firstGuessesIndex = int.Parse(UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.name);

            firstGuessesPuzzle = gamePuzzules[firstGuessesIndex].name;

            btns[firstGuessesIndex].image.sprite = gamePuzzules[firstGuessesIndex];
        }
        else if (!secoundGess)
        {
            turns++;

            secoundGess = true;
            secoundGuessesIndex = int.Parse(UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.name);

            secoundGuessesPuzzle = gamePuzzules[secoundGuessesIndex].name;

            btns[secoundGuessesIndex].image.sprite = gamePuzzules[secoundGuessesIndex];

            if (firstGuessesPuzzle == secoundGuessesPuzzle)
            {
                Debug.Log("Image Match");
            }
            else
            {
                Debug.Log("Image don't Match");
            }

            StartCoroutine(CheckThePuzzleMatch());
        }
    }

    IEnumerator CheckThePuzzleMatch()
    {
        yield return new WaitForSeconds(0.5f);

        if (firstGuessesPuzzle == secoundGuessesPuzzle)
        {
            matches++;

            btns[firstGuessesIndex].interactable = false;
            btns[secoundGuessesIndex].interactable = false;

            btns[firstGuessesIndex].image.color = new Color(0, 0, 0, 0);
            btns[secoundGuessesIndex].image.color = new Color(0, 0, 0, 0);

            CheckGameFinished();
        }

        else
        {
            btns[firstGuessesIndex].image.sprite = bgImage;
            btns[secoundGuessesIndex].image.sprite = bgImage;
        }

        yield return new WaitForSeconds(0.5f);

        firstGuss = secoundGess = false;
    }

    void CheckGameFinished()
    {
        

        if (matches == gameGuesses)
        {
            finalWindow.SetActive(true);

            Debug.Log("Game Finish");
        }
    }

    void Shuffle(List<Sprite> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            Sprite temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        UnityEditor.EditorApplication.isPlaying = false;
    }
}
