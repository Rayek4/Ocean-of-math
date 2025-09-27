
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GoogleMobileAds.Api;
using System;


public class RewardAd : MonoBehaviour
{
    private RewardedAd rewardedAd;
    private GameObject dragController;
    public Button RewardAdButton;

    public bool Watched = false;

    public AudioSource AdWatched;

    private bool lose;

    public GameObject AskForAd;

    public GameObject loading;

    private bool showAd;
 

    private void Start()
    {
        dragController = GameObject.FindGameObjectWithTag("DragController");

        Watched = false;

        showAd = false;

        AskForAd.SetActive(false);
        loading.SetActive(false);
    }

    private void Update()
    {
        Empty[] enemynum=FindObjectsOfType<Empty>();
        if (enemynum.Length==0)
        {
            RewardAdButton.GetComponent<Button>().enabled = false;
            RewardAdButton.GetComponent<Image>().enabled = false;
        }

        lose = GameObject.FindObjectOfType<GameManger>().enableLoseStatus;
        if (!lose)
        {
            RewardAdButton.GetComponent<Button>().enabled = false;
            RewardAdButton.GetComponent<Image>().enabled = false;
        }


        //show ad

        if (rewardedAd.IsLoaded() && showAd)
        {

            rewardedAd.Show();
            showAd = false;
        }


    }

    public void Cancel()
    {
        AskForAd.SetActive(false);
        Time.timeScale = 1;
        dragController.GetComponent<DragController>().enabled = true;
    }

    public void AskForAdFunction()
    {
        Time.timeScale = 0;
        dragController.GetComponent<DragController>().enabled = false;

        AskForAd.SetActive(true);

        MobileAds.Initialize(initialize => { });
        RequsetRewardedVideo();
    }


    public void ShowRewardAd()
    {
        Time.timeScale = 0;
        dragController.GetComponent<DragController>().enabled = false;

        AskForAd.SetActive(false);
        loading.SetActive(true);   

        showAd = true;
    }
    public void RequsetRewardedVideo()
    {
        string adUnitId;
#if UNITY_ANDROID
        adUnitId = "ca-app-pub-4472647452806983/6612326022";
#elif UNITY_IPHONE
            adUnitId = "ca-app-pub-3940256099942544/1712485313";
#else
            adUnitId = "unexpected_platform";
#endif

        this.rewardedAd = new RewardedAd(adUnitId);

        // Called when an ad request has successfully loaded.
        this.rewardedAd.OnAdLoaded += HandleRewardedAdLoaded;
        // Called when an ad request failed to load.
        this.rewardedAd.OnAdFailedToLoad += HandleRewardedAdFailedToLoad;
        // Called when an ad is shown.
        this.rewardedAd.OnAdOpening += HandleRewardedAdOpening;
        // Called when an ad request failed to show.
        this.rewardedAd.OnAdFailedToShow += HandleRewardedAdFailedToShow;
        // Called when the user should be rewarded for interacting with the ad.
        this.rewardedAd.OnUserEarnedReward += HandleUserEarnedReward;
        // Called when the ad is closed.
        this.rewardedAd.OnAdClosed += HandleRewardedAdClosed;

        // Create an empty ad request.
        AdRequest request = new AdRequest.Builder().Build();
        // Load the rewarded ad with the request.
        this.rewardedAd.LoadAd(request);
    }

    public void HandleRewardedAdLoaded(object sender, EventArgs args)
    {
        MonoBehaviour.print("HandleRewardedAdLoaded event received");
    }

    public void HandleRewardedAdFailedToLoad(object sender, AdFailedToLoadEventArgs args)
    {
    }

    public void HandleRewardedAdOpening(object sender, EventArgs args)
    {
        MonoBehaviour.print("HandleRewardedAdOpening event received");
        loading.SetActive(false);
    }

    public void HandleRewardedAdFailedToShow(object sender, AdErrorEventArgs args)
    {
        MonoBehaviour.print(
            "HandleRewardedAdFailedToShow event received with message: "
                             + args.Message);
    }

    public void HandleRewardedAdClosed(object sender, EventArgs args)
    {
        MonoBehaviour.print("HandleRewardedAdClosed event received");
        
    }

    public void HandleUserEarnedReward(object sender, Reward args)
    {
        Debug.Log("ad succeded");
        dragController.GetComponent<DragController>().enabled = true;
        Time.timeScale = 1;
        Watched = true;

        AdWatched.Play();

        AskForAd.SetActive(false);
        loading.SetActive(false);
    }
}
