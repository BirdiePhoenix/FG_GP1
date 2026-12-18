using System;
using System.ComponentModel.Design.Serialization;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;


[RequireComponent(typeof(PanelRenderer))] //This is to prevent and null exeptions by making it so Unity automatically adds a PanelRenderer to the GameObject if it doesn't already have one.
public class mainMenu : MonoBehaviour
{
    private PanelRenderer panelRenderer;
    public VisualElement settingsElement;
    public VisualElement menuElement;
    
    private void Awake()
    {
        panelRenderer = GetComponent<PanelRenderer>();

        panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    private void Start()
    {
        MusicTrigger.Instance.CurrentScene = SceneType.MAINMENU;
        MusicTrigger.Instance.TriggerMusic(MusicType.MAINMENU);
    }

    private void OnDestroy()
    {
        panelRenderer.UnregisterUIReloadCallback(OnUIReload);
    }

    
    private void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
    {
        Button startButton = root.Q<Button>("startButton");

        startButton.clicked += StartGame;
        startButton.RegisterCallback<MouseEnterEvent>(OnStartButtonHover);

        Button settingsButton = root.Q<Button>("settingsButton");

        settingsButton.clicked += Settings;
        //settingsButton.RegisterCallBack<MouseEnterEvent>(OnSettingsHover);
        
        Button exitButton = root.Q<Button>("exitButton");

        exitButton.clicked += Exit;
        exitButton.RegisterCallback<MouseEnterEvent>(OnExitButtonHover);

        Button returnButton = root.Q<Button>("Return");

        returnButton.clicked += Return;

        menuElement = root.Q<VisualElement>("mainMenuScreen");
        settingsElement = root.Q<VisualElement>("settingsScreen");
    }

    private void OnStartButtonHover(MouseEnterEvent evt)
    {
        SoundManager.Instance.PlaySound2D(SoundType.STARTHOVER);
    }
    
    private void OnExitButtonHover(MouseEnterEvent evt)
    {
        Debug.Log("Exit");
        SoundManager.Instance.PlaySound2D(SoundType.ENDHOVER);
    }

    public void StartGame()
    {
        SoundManager.Instance.StopLoopSound();
        SoundManager.Instance.PlaySound2D(SoundType.STARTCLICK);
        Debug.Log("Game Started");
        SceneManager.LoadScene("Onboarding");
    }

    public void Settings()
    {
        settingsElement.style.display = DisplayStyle.Flex;
        menuElement.style.display = DisplayStyle.None;
    }

    public void Return()
    {
        menuElement.style.display = DisplayStyle.Flex;
        settingsElement.style.display = DisplayStyle.None;
    }

    public void Exit()
    {
        SoundManager.Instance.StopLoopSound();
        SoundManager.Instance.PlaySound2D(SoundType.ENDCLICK);
        Application.Quit();
    }
}
