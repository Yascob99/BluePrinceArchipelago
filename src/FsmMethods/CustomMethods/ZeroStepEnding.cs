using BluePrinceArchipelago.Archipelago;
#if Bep
using TMPro;
#endif
#if ML
using Il2CppTMPro;
#endif
using UnityEngine;

namespace BluePrinceArchipelago.FsmMethods.CustomMethods {
    public class ZeroStepEnding : RegisteredCustomFsmMethod
    {

        public new string Name { get; set; } = "ZeroStepEnding";


        public override void OnCalled()
        {
            // Prevent the trigger if a DeathLink is being processed.
            if (!DeathLinkHandler.processingDeathLink)
            {
                Plugin.ArchipelagoClient.DeathLinkHandler.SendStepsDeathLink();
            }
            else
            {
                var msg = Plugin.ArchipelagoClient.DeathLinkHandler.GetDeathLinkReceiveMsg();

                Transform deathLinkEnding = GameObject.Find("UI OVERLAY CAM")?.transform.Find("ZERO STEP ENDING/FADE IN Text");
                if (deathLinkEnding != null)
                {
                    Transform stepsIcon = deathLinkEnding.Find("Steps Icon (1)");
                    if (stepsIcon != null) stepsIcon.gameObject.SetActive(false);

                    Transform moonStars = deathLinkEnding.Find("MoonStars (1)");
                    if (moonStars != null) 
                    {
                        Vector3 moonPos = moonStars.position;
                        moonStars.position = new Vector3(0f, moonPos.y, moonPos.z);
                    }
                    Transform youHaveUsed = deathLinkEnding.Find("Are you sure you want to (1)");
                    if (youHaveUsed != null) 
                    {
                        Vector3 youHavePos = youHaveUsed.position;
                        youHaveUsed.position = new Vector3(-23.19f, youHavePos.y, youHavePos.z);
                        var youHaveUsedText = youHaveUsed?.GetComponent<TextMeshPro>();
                        youHaveUsedText.text = msg.Item1;
                        youHaveUsedText.horizontalAlignment = HorizontalAlignmentOptions.Center;
                        youHaveUsedText.enableWordWrapping = false;
                    }
                    Transform callItADay = deathLinkEnding.Find("call it a day (1)");
                    if (callItADay != null)
                    {
                        Vector3 callItPos = callItADay.position;
                        callItADay.position = new Vector3(-23.17f, callItPos.y, callItPos.z);
                        var callItADayText = callItADay?.GetComponent<TextMeshPro>();
                        callItADayText.text = msg.Item2;
                        callItADayText.horizontalAlignment = HorizontalAlignmentOptions.Center;
                        callItADayText.enableWordWrapping = false;
                    }

                    var explanation = deathLinkEnding.Find("Explanations (1)/Explanation text:")?.GetComponent<TextMeshPro>();
                    if (explanation != null)
                    {
                        explanation.text = $"You were pushed to the very edge of exhaustion by another player and must now return to your campsite to get some rest.\n\n You can continue your search tomorrow, however, the house might be a <i>little bit</i> different.";
                        explanation.horizontalAlignment = HorizontalAlignmentOptions.Center;
                    }
                }
            }
        }

    }
}