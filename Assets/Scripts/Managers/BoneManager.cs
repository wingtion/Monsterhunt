using UnityEngine;
using TMPro;
using System.Collections;

public class BoneManager : MonoBehaviour
{
    public static BoneManager instance;

    [Header("Bones")]
    public int currentBones = 0;
    public TMP_Text boneText;

    private Vector3 originalTextScale; 

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    private void Start()
    {
        
        if (boneText != null)
        {
            originalTextScale = boneText.transform.localScale;
        }
        UpdateBoneUI();
    }

    public void AddBones(int amount)
    {
        currentBones += amount;
        UpdateBoneUI();

        //Adding score for bones collected
        ScoreManager.instance?.AddBonePoints(amount);

        // Pop animation through code
        StopAllCoroutines();
        StartCoroutine(BonePopEffect());
    }

    void UpdateBoneUI()
    {
        if (boneText != null)
            boneText.text = "" + currentBones;
    }

    public void RefreshUI()
    {
        UpdateBoneUI();
    }

    IEnumerator BonePopEffect()
    {
        if (boneText == null) yield break;

        Vector3 enlargedScale = originalTextScale * 1.1f; // Use the stored original scale

        // Scale up
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * 8f; // Slightly faster
            boneText.transform.localScale = Vector3.Lerp(originalTextScale, enlargedScale, t);
            yield return null;
        }

        // Scale back down
        t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * 6f;
            boneText.transform.localScale = Vector3.Lerp(enlargedScale, originalTextScale, t);
            yield return null;
        }

        // Ensure it's exactly back to original scale
        boneText.transform.localScale = originalTextScale;
    }
}