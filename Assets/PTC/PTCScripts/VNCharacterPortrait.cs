using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using Yarn.Unity;
[Serializable]
public class Expressions 
{
    public string expressionName;
    public Sprite sprite;
}

public class VNCharacterPortrait : MonoBehaviour
{
    [Header("Character")] 
    public string characterName;
    
    [Header("Character Sprites")] 
    public List<Expressions> expressions = new List<Expressions>();
    public string startingExpression = "neutral";

    [Header("State")]
    public bool startsVisible = true;
    
    [Header("Animation")]
    public bool useAnimation = true; 
    // legit just for Erin bc of how MC corner sprite will work
    
    public float backDist = 60f;
    public float backScale = 0.9f;
    public float animationSpeed = 8f;
    
    private Image characterImage;
    private RectTransform characterRectTransform;
    
    private Vector2 ogPosition;
    private Vector3 ogSize;
    
    private bool isSpeaking = false;
    public float targetX;
    bool isOnScreen = false;
    bool isExiting = false;

    public bool IsOnScreen
    {
        get { return isOnScreen; }
    }

    public bool DoneMoving
    {
        get
        {
            if (!useAnimation)
            {
                return true;
            }

            if (isExiting)
            {
                return false;
            }

            if (!isOnScreen)
            {
                return true;
            }
            
            float distance = Mathf.Abs(characterRectTransform.anchoredPosition.x - targetX);
            
            return distance < 2f;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        characterImage = GetComponent<Image>();
        characterRectTransform = GetComponent<RectTransform>();
        
        ogPosition = characterRectTransform.anchoredPosition;
        ogSize = characterRectTransform.localScale;

        SetExpression(startingExpression);

        if (!useAnimation)
        {
            characterImage.color = Color.white;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!useAnimation)
        {
            transform.SetAsLastSibling();
            Color target;
            if (isSpeaking)
            {
                target = Color.white;
            }
            else
            {
                target = Color.gray;
            }
            
            float time = 1f - Mathf.Exp(-animationSpeed * Time.deltaTime);
            characterImage.color = Color.Lerp(characterImage.color, target, time);
            
            return;
        }

        if (!isOnScreen && !isExiting)
        {
            return;
        }
        
        Vector2 targetPos;
        Vector3 targetSize;
        Color targetColor;

        if (isSpeaking)
        {
            targetPos = new Vector2(targetX, ogPosition.y); 
            targetSize = ogSize;
            targetColor = Color.white;
        }
        else
        {
            targetPos = new Vector2(targetX, ogPosition.y - backDist); 
            targetSize = ogSize * backScale;
            targetColor = Color.gray;
        }
        
        float t = 1f - Mathf.Exp(-animationSpeed * Time.deltaTime);
        
        characterRectTransform.anchoredPosition = Vector2.Lerp(characterRectTransform.anchoredPosition, targetPos, t);
        characterRectTransform.localScale = Vector3.Lerp(characterRectTransform.localScale, targetSize, t);
        characterImage.color = Color.Lerp(characterImage.color, targetColor, t);

        if (isExiting)
        {
            if (Mathf.Abs(characterRectTransform.anchoredPosition.x - targetX) < 2f)
            {
                isExiting = false;
                characterImage.enabled = false;
            }
        }
    }

    public void SetInitialVisible(bool visible, float exitDistance)
    {
        isOnScreen = visible;
        isSpeaking = false;
        isExiting = false;
        
        characterImage.enabled = visible;
        
        targetX = ogPosition.x;

        if (!useAnimation)
        {
            characterImage.color = Color.white;
            return;
        }

        characterImage.color = Color.gray;
        characterRectTransform.localScale = ogSize * backScale;

        if (!visible)
        {
            targetX = exitDistance;
            
            characterRectTransform.anchoredPosition = new Vector2(exitDistance, ogPosition.y - backDist);
        }
    }

    public void SetScenePosition(float x, bool instant)
    {
        if (!useAnimation)
        {
            return;
        }

        targetX = x;

        if (instant)
        {
            characterRectTransform.anchoredPosition = new Vector2(x, ogPosition.y - backDist);
        }
    }

    public void EnterFrom(string side, float exitDistance)
    {
        
        isOnScreen = true;
        isExiting = false;
        isSpeaking = false;
        
        characterImage.enabled = true;

        if (!useAnimation)
        {
            characterImage.color = Color.white;
            return;
        }
        
        float startX = exitDistance;

        if (side == "left")
        {
            startX = -exitDistance;
        }

        targetX = startX;
        
        characterRectTransform.anchoredPosition = new Vector2(startX, ogPosition.y - backDist);
        
        characterRectTransform.localScale = ogSize * backScale;

        characterImage.color = Color.gray;
    }

    public void ExitTo(string side, float exitDistance)
    {
        isOnScreen = false;
        isSpeaking = false;

        if (!useAnimation)
        {
            characterImage.enabled = false;
            return;
        }
        
        isExiting = true;

        if (side == "left")
        {
            targetX = -exitDistance;
        }
        else
        {
            targetX = exitDistance;
        }
        
    }
    
    public void SetSpeaking(bool speaking)
    {
        isSpeaking = speaking;
    }

    public void SetExpression(string expression)
    {
        foreach (Expressions Ename in expressions)
        {
            if (Ename.expressionName == expression)
            {
                if (Ename.sprite != null)
                {
                    characterImage.sprite = Ename.sprite;
                }
                else
                {
                    Debug.Log("No sprite on" + expression);
                }

                return;
            }
        }
    }
    
}