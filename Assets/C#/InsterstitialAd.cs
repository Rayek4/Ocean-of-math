using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GoogleMobileAds.Api;
public class InsterstitialAd : MonoBehaviour
{
    private InterstitialAd interstitial;
    private GameObject dragController;
    

    void Start()
    {
        dragController = GameObject.FindGameObjectWithTag("DragController");


        MobileAds.Initialize(interstitial => { });

        RequestInterstitial();

       

    }

    private void Update()
    {
        if (this.interstitial.IsLoaded())
        {
            this.interstitial.Show();

        }
    }

    private void RequestInterstitial()
    {
#if UNITY_ANDROID
        string adUnitId = "ca-app-pub-4472647452806983/6166723021";
#elif UNITY_IPHONE
        string adUnitId = "ca-app-pub-3940256099942544/4411468910";
#else
        string adUnitId = "unexpected_platform";
#endif

        // Initialize an InterstitialAd.
        this.interstitial = new InterstitialAd(adUnitId);
        // Create an empty ad request.
        AdRequest request = new AdRequest.Builder().Build();
        // Load the interstitial with the request.
        this.interstitial.LoadAd(request);
        
        
    }

}
