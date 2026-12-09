using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.UI;
using Yarn.Unity;

[Serializable]
public class BgSprites
{
	public string BgName;
	public Sprite BackgroundSprite;
}

public class VNBackgroundManager : MonoBehaviour
{


	[Header("Backgrounds")]
	public List<BgSprites> backgrounds = new List<BgSprites>();

	[Header("UI")]
	public Image bgImage;
	public CanvasGroup fade;
	
	[Header("Fade")]
	public float fadeDuration = 0.5f;
	public float blackScreenDuration = 0.3f;
	
	bool isTransitioning = false;
	
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
	    fade.alpha = 0f;
	    fade.blocksRaycasts = false;
    }

    [YarnCommand("SetBg")]
    public async YarnTask ChangeBg(string bgName)
    {
	    if (isTransitioning)
	    {
		    return;
	    }

	    Sprite newBg = null;

	    foreach (BgSprites bg in backgrounds)
	    {
		    if (bg.BgName == bgName)
		    {
			    newBg = bg.BackgroundSprite;
			    break;
		    }
	    }

	    if (newBg == null)
	    {
		    return;
	    }
	    
	    isTransitioning = true;

	    await Fade(1f);
	    
	    bgImage.sprite = newBg;

	    float timer = 0f;

	    while (timer < blackScreenDuration)
	    {
		    timer += Time.deltaTime;
		    await YarnTask.Yield();
	    }

	    await Fade(0f);
	    
	    isTransitioning = false;
    }


    private async YarnTask Fade(float targetAlpha)
    {
	    float startAlpha = fade.alpha;
	    float timer = 0f;
	    
	    float duration = Mathf.Max(0.01f, fadeDuration);
	    
	    while (timer < duration)
	    {
		    timer += Time.deltaTime;
		    
		    float t = Mathf.Clamp01(timer / duration);
		    
		    fade.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);

		    await YarnTask.Yield();
	    }
	    
	    fade.alpha = targetAlpha;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
