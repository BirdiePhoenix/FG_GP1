using System;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UIElements;

public class TextUI : MonoBehaviour
{
    private PanelRenderer panelRenderer;

    private string p1Text;
    public string P1Text { get => p1Text; set => p1Text = value; }
    private string p2Text;
    public string P2Text { get => p2Text; set => p2Text = value; }
    private string timeText;
    public string TimeText { get => timeText; set => timeText = value; }

    public int p1Health;
    public int p2Health;
    public bool GameEnded=false;

    private void Awake()
    {
        panelRenderer = GetComponent<PanelRenderer>();
        
        panelRenderer.RegisterUIReloadCallback(OnUIReload);
        panelRenderer.RegisterUIReloadCallback(OnUIStart);
    }

    private void OnDestroy()
    {
        panelRenderer.UnregisterUIReloadCallback(OnUIReload);
    }

    
    private void OnUIStart(PanelRenderer panelRenderer,VisualElement root, int version)
    {
        Button replayButton = root.Q<Button>("playAgainButton");
        if (replayButton != null)
        {

            replayButton.clicked += Restart;
        }
        
        replayButton.RegisterCallback<MouseEnterEvent>(OnRestartButtonHover);
    }
    private void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
    {
        Label p1Score = root.Q<Label>("P1Score");
        Label p2Score = root.Q<Label>("P2Score");
        Label timer = root.Q<Label>("Timer");
        VisualElement health1 = root.Q<VisualElement>("P1Health");
        VisualElement health2 = root.Q<VisualElement>("P2Health");
      
        VisualElement MainUI = root.Q<VisualElement>("VisualElement");
        VisualElement ReplayUI = root.Q<VisualElement>("replayScreen");
        Label p1FinalScore = root.Q<Label>("P1Scoretest");
        Label p2FinalScore = root.Q<Label>("P2Scoretest");
       
       
        if (GameEnded)
        {
            MainUI.style.display = DisplayStyle.None;
            ReplayUI.style.display=DisplayStyle.Flex;
            p1FinalScore.text = p1Text;
            p2FinalScore.text= p2Text;
        }
        for (int i = 0; i < 4; i++)
        {
            health1.Children().ElementAt(i).Children().Last().visible = i < p1Health;
        }
        for (int i = 0; i < 4; i++)
        {
            health2.Children().ElementAt(i).Children().Last().visible = i < p2Health;
        }
        p1Score.text = P1Text;
        p2Score.text = P2Text;
        timer.text = TimeText;
    }
    
    private void OnRestartButtonHover(MouseEnterEvent evt)
    {
        SoundManager.Instance.PlaySound2D(SoundType.ENDHOVER);
    }
    public void Restart()
    {
        SoundManager.Instance.PlaySound2D(SoundType.ENDCLICK);
        MusicManager.Instance.PlayMusic(MusicType.BGM);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
     public void GameEnd(float score1,float score2)
    {
        P1Text = $"{score1}";
        P2Text = $"{score2}";
        GameEnded = true;
        panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }
    
    public void UpdatePlayer1Score(float score)
    {
        P1Text = $"{score}";
        panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    public void UpdatePlayer2Score(float score)
    {
        P2Text = $"{score}";
        panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    public void UpdateTimer(string time)
    {
        TimeText = time;
        panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }
    
}
