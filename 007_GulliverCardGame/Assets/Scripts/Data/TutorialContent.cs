using System;
using UnityEngine;

[Serializable]
public class TutorialPage
{
    public string title;

    [TextArea(6, 16)]
    public string description;

    [TextArea(2, 4)]
    public string example;
}

[CreateAssetMenu(fileName = "TutorialContent", menuName = "Gulliver/Tutorial Content")]
public class TutorialContent : ScriptableObject
{
    [SerializeField] private TutorialPage[] pages;

    public int PageCount => pages == null ? 0 : pages.Length;

    public TutorialPage GetPage(int index)
    {
        return pages[index];
    }
}
