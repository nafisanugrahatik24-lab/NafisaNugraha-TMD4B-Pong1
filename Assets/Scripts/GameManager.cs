using UnityEngine;
using TMPro;

[DefaultExecutionOrder(-1)]
public class GameManager : MonoBehaviour
{
    [SerializeField] private Ball ball;
    [SerializeField] private Paddle playerPaddle;
    [SerializeField] private Paddle computerPaddle;
    [SerializeField] private TMP_Text playerScoreText;
    [SerializeField] private TMP_Text computerScoreText;
    [SerializeField] private int maxScore = 11;
    [SerializeField] private TMP_Text winnerText;

    private int playerScore;
    private int computerScore;

    private void Start()
    {
        NewGame();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) {
            NewGame();
        }
    }

    public void NewGame()
    {
        SetPlayerScore(0);
        SetComputerScore(0);
        NewRound();
    }

    public void NewRound()
    {
        playerPaddle.ResetPosition();
        computerPaddle.ResetPosition();
        ball.ResetPosition();

        CancelInvoke();
        Invoke(nameof(StartRound), 1f);
    }

    private void StartRound()
    {
        ball.AddStartingForce();
    }

   public void OnPlayerScored()
{
    SetPlayerScore(playerScore + 1);

    if (playerScore >= maxScore)
    {
        EndGame("Player Wins!");
    }
    else
    {
        NewRound();
    }
}
  public void OnComputerScored()
{
    SetComputerScore(computerScore + 1);

    if (computerScore >= maxScore)
    {
        EndGame("Computer Wins!");
    }
    else
    {
        NewRound();
    }
}

private void EndGame(string winner)
{
    Debug.Log(winner);

    ball.ResetPosition();
    CancelInvoke();

    playerPaddle.enabled = false;
    computerPaddle.enabled = false;
}

    private void SetPlayerScore(int score)
    {
        playerScore = score;
        playerScoreText.text = score.ToString();
    }

    private void SetComputerScore(int score)
    {
        computerScore = score;
        computerScoreText.text = score.ToString();
    }

}