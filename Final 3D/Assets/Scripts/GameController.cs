using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private float _maxTimeSeconds;
    [SerializeField] private GameObject _startGameUI;
    [SerializeField] private GameObject _gameOverUI;

    [SerializeField] private TMP_Text _timerDisplay;
    [SerializeField] private TMP_Text Text_Common;
    [SerializeField] private TMP_Text Text_Uncommon;
    [SerializeField] private TMP_Text Text_Rare;
    [SerializeField] private TMP_Text Text_LiveTotal;

    [SerializeField] private TMP_Text Text_FinalCommon;
    [SerializeField] private TMP_Text Text_FinalUncommon;
    [SerializeField] private TMP_Text Text_FinalRare;
    [SerializeField] private TMP_Text Text_Total;
    [SerializeField] private Collectable _collectable;
    // Add member variables to store references to all of the UI text.

    private int _commonPoints;
    private int _uncommonPoints;
    private int _rarePoints;

    private float _timeRemaining;
    private bool _runGame;

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void Start()
    {
        SetGameEnabled(false);
        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    private void Update()
    {

        if (_timeRemaining > 0.0f)
        {
            _timerDisplay.text = _timeRemaining.ToString();
        }
        if (_runGame)
        {
            _timeRemaining -= Time.deltaTime;
            // Update the game timer text.
            Text_Common.text = _commonPoints.ToString() + " common";
            Text_Uncommon.text = _uncommonPoints.ToString() + " uncommon";
            Text_Rare.text = _rarePoints.ToString() + " rare";
            Text_LiveTotal.text = "Total Score: " + ((_commonPoints * 1) + (_uncommonPoints * 2) + (_rarePoints * 3)).ToString();
            if (_timeRemaining <= 0)
            {
                EndGame();
            }

        }

    }

    // ------------------------------------------------------------------------
    public void StartGame()
    {
        _startGameUI.SetActive(false);
        _gameOverUI.SetActive(false);
        SetGameEnabled(true);
        _timeRemaining = _maxTimeSeconds;
        // Update the game timer text.
    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }

    // ------------------------------------------------------------------------
    private void EndGame()
    {
        SetGameEnabled(false);
        UpdatePointsText();
        _gameOverUI.SetActive(true);
        // Update the final score text in the game over UI.
    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void SetGameEnabled(bool enabled)
    {
        Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
        _player.enabled = enabled;
        _runGame = enabled;
    }

    // ------------------------------------------------------------------------
    // Add a paramter to this method to represent the item's rarity.

    public void CollectItem(_itemRarity newRarity)
    {
        switch (newRarity)
        {
            case _itemRarity.common:
                _commonPoints++;
                UpdatePointsText();
                break;
            case _itemRarity.uncommon:
                _uncommonPoints++;
                UpdatePointsText();
                break;
            case _itemRarity.rare:
                _rarePoints++;
                 UpdatePointsText();
                break;
            default:
                break;
            UpdatePointsText();
        }
        
        // Using a SWITCH STATEMENT,
        // based on the item's rarity, update the appropriate points variable.
        


    }

    // ------------------------------------------------------------------------
    public void RemoveItem(_itemRarity negRarity)
    {
        switch (negRarity)
        {
            case _itemRarity.common:
                if (_commonPoints > 0)
                {
                    _commonPoints--;
                }
                UpdatePointsText();
                break;
            case _itemRarity.uncommon:
                if (_uncommonPoints > 0)
                {
                    _uncommonPoints--;
                }
                UpdatePointsText();
                break;
            case _itemRarity.rare:
                if (_rarePoints > 0)
                {
                    _rarePoints--;
                }
                UpdatePointsText();
                break;
            default:
                break;
            UpdatePointsText();
        }
        // Using a SWITCH STATEMENT,
        // based on the item's rarity, update the appropriate points variable.

        //  
    }

    // ------------------------------------------------------------------------
    private void UpdatePointsText()
    {
        Text_FinalCommon.text = _commonPoints.ToString() + " common";
        Text_FinalUncommon.text = _uncommonPoints.ToString() + " uncommon";
        Text_FinalRare.text = _rarePoints.ToString() + " rare";
        Text_Total.text = "Final Score: " + ((_commonPoints * 1) + (_uncommonPoints * 2) + (_rarePoints * 3)).ToString();

        // Update your points text.
    }
}