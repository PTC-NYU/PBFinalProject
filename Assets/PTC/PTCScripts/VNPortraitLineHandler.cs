using System.Collections.Generic;
using System;
using UnityEngine;
using Yarn.Unity;

public class VNPortraitLineHandler : MonoBehaviour
{
    [Header("Scene Layout")] 
    public float stageSpacing = 400f;
    public float maxSpread = 1300f;
    public float exitDistance = 1400f;
    
    VNCharacterPortrait[] characters;
    
    private List<VNCharacterPortrait> sceneCharacters = new List<VNCharacterPortrait>();
    private bool initialized = false;
    
    void Awake()
    {
        characters = GetComponentsInChildren<VNCharacterPortrait>(true);
    }

    void Start()
    {
        InitializeStage();
    }

    void InitializeStage()
    {
        if (initialized)
        {
            return;
        }
        
        sceneCharacters.Clear();

        foreach (VNCharacterPortrait character in characters)
        {
            character.SetInitialVisible(character.startsVisible, exitDistance);

            if (character.startsVisible && character.useAnimation)
            {
                sceneCharacters.Add(character);
            }
        }

        //ArrangeCharacters(true);
        initialized = true;

    }

    VNCharacterPortrait FindCharacter(string speakerName)
    {
        foreach (VNCharacterPortrait character in characters)
        {
            if (string.Equals(character.characterName, speakerName, StringComparison.OrdinalIgnoreCase))
            {
                return character;
            }
        }
        
        return null;
    }

    void ArrangeCharacters(bool instant)
    {
        int count = sceneCharacters.Count;
        
        if(count == 0)
        {
            return;
        }

        float spacing = stageSpacing;

        if (count > 1)
        {
            spacing = Mathf.Min(stageSpacing, maxSpread / (count - 1));
        }

        for (int i = 0; i < count; i++)
        {
            float x = (i - (count - 1) / 2f) * spacing;

            sceneCharacters[i].SetScenePosition(x, instant);
        }
    }
    [YarnCommand("portrait")]
    public void ChangePortrait(string speakerName, string expression)
    {
        InitializeStage();
        
        VNCharacterPortrait currentSpeaker = FindCharacter(speakerName);

        if (currentSpeaker == null)
        {
            return;
        }

        if (!currentSpeaker.IsOnScreen)
        {
            Debug.LogWarning( speakerName + " is not on screen!");
            return;
        }
        
        foreach (VNCharacterPortrait character in characters)
        {
            if (character.characterName == speakerName)
            {
                currentSpeaker = character;
                break;
            }
        }
        

        foreach (VNCharacterPortrait character in characters)
        {
            if (character == currentSpeaker)
            {
                character.SetSpeaking(true);
            }
            else
            {
                character.SetSpeaking(false);
            }
        }

        if (!string.IsNullOrEmpty(expression))
        {
            currentSpeaker.SetExpression(expression);
        }
    }

    [YarnCommand("enter")]
    public async YarnTask EnterCharacter(string characterName, string side, string expression = "")
    {
        Debug.Log("ENTER COMMAND CALLED");
        
        InitializeStage();
        
        VNCharacterPortrait character = FindCharacter(characterName);

        if (character  == null)
        {
            Debug.LogError("Can't find character " + characterName);
            return;
        }
        

        side = side.ToLowerInvariant();

        if (side != "left" && side != "right")
        {
            return;
        }

        if (character.IsOnScreen)
        {
            return;
        }

        if (!string.IsNullOrEmpty(expression))
        {
            character.SetExpression(expression);
        }
        
        character.EnterFrom(side, exitDistance);

        if (character.useAnimation)
        {
            if (side == "left")
            {
                sceneCharacters.Insert(0, character);
            }
            else
            {
                sceneCharacters.Add(character);
            }
            
            ArrangeCharacters(false);

            await WaitForMovement();
        }
    }

    [YarnCommand("exit")]
    public async YarnTask ExitCharacter(string characterName, string side)
    {
        InitializeStage();
        
        VNCharacterPortrait character = FindCharacter(characterName);
        if (character == null)
        {
            return;
        }
        
        side = side.ToLowerInvariant();

        if (side != "left" && side != "right")
        {
            return;
        }

        if (!character.IsOnScreen)
        {
            return;
        }
        
        sceneCharacters.Remove(character);
        
        character.ExitTo(side, exitDistance);
        
        ArrangeCharacters(false);

        await WaitForMovement(character);
    }

    private async YarnTask WaitForMovement( VNCharacterPortrait exitingCharacter = null)
    {
        bool stillMoving = true;

        while (stillMoving)
        {
            stillMoving = false;

            foreach (VNCharacterPortrait character in sceneCharacters)
            {
                if (!character.DoneMoving)
                {
                    stillMoving = true;
                    break;
                }
            }

            if (exitingCharacter != null)
            {
                if (!exitingCharacter.DoneMoving)
                {
                    stillMoving = true;
                }
            }
            
            if (stillMoving)
            {
                await YarnTask.Yield();
            }
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    // Update is called once per frame
    void Update()
    {
        
    }
}
