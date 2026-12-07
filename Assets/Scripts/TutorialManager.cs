using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable] public struct TutorialBlock
{
	[SerializeField] public string name;
	[SerializeField] public int index; 

	[SerializeField] public string Text;

	[SerializeField] public Vector3 startPosition;
	[SerializeField] public Vector3 endPosition;

	[SerializeField] public Sprite image;

	[SerializeField] public bool played;
}


public class TutorialManager : MonoBehaviour
{
	[SerializeField] GameManager manager;
	[SerializeField] GameObject TutorialParent;
	[SerializeField] TextMeshProUGUI TutorialText;
	[SerializeField] Image TutorialImage;

	[SerializeField] int tutorialIndex;

	[SerializeField] public List<TutorialBlock> tutorials;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		manager = GameManager.Instance;

		RunTutorial(0);
	}

	// Update is called once per frame
	void Update()
	{
		
	}

	public void RunTutorial(int index)
	{
		if (!tutorials[index].played)
		{
			manager.pause = true;
			
			TutorialParent.GetComponent<RectTransform>().anchoredPosition = tutorials[index].endPosition;
			TutorialText.text = tutorials[index].Text;
			TutorialImage.sprite = tutorials[index].image;

			TutorialParent.SetActive(true);

			// setting value in struct directly dosnt work idk why
			TutorialBlock temp = tutorials[tutorialIndex];  // make copy
			temp.played = true;                             // set new value in copy
			tutorials[index] = temp;                        // replace original with copy
		}
	}
	public void RunTutorial(string name)
	{
		int index = -1;
		for (int i = 0; i < tutorials.Count; i++)
		{
			if (tutorials[i].name == name)
			{
				index = i; break;
			}
		}
		if (index > -1)
		{
			if (!tutorials[index].played)
			{
				manager.pause = true;

				TutorialParent.GetComponent<RectTransform>().anchoredPosition = tutorials[index].endPosition;
				TutorialText.text = tutorials[index].Text;
				TutorialImage.sprite = tutorials[index].image;

				TutorialParent.SetActive(true);

				// setting value in struct directly dosnt work idk why
				TutorialBlock temp = tutorials[tutorialIndex];  // make copy
				temp.played = true;                             // set new value in copy
				tutorials[index] = temp;                        // replace original with copy
			}
		}
        else
        {
			print($"invalid tutorial name: {name}");
        }
    }
    public bool CanRunTutorial(int index)
    {
        if (index < 0 || index > (tutorials.Count - 1))
        {
            print($"invalid tutorial index: {index}");
        }
        else if (!tutorials[index].played)
        {
            return true;
        }
        return false;
    }
    public bool CanRunTutorial(string name)
	{
		int index = -1;
		for (int i = 0; i < tutorials.Count; i++)
		{
			if (tutorials[i].name == name)
			{
				index = i; break;
			}
		}

		if (index > -1)
		{
			if (!tutorials[index].played)
			{
				return true;
			}
		}
        else
        {
			print($"invalid tutorial name: {name}");
        }
		return false;
    }
	

	public int endCurrentTutorial()
	{
		TutorialParent.SetActive(false);
		manager.pause = false;
		return tutorialIndex;
	}

    private void OnValidate()
    {
        for (int i = 0; i < tutorials.Count; i++)
        {
			TutorialBlock temp = tutorials[i];
			temp.index = i;
			tutorials[i] = temp;
        }
    }
}
