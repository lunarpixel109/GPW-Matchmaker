using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Scoring {
    public enum ScoreLevel {
        Bad,
        OK,
        Good,
        Excellent,
        Perfect
    }

    [Serializable]
    public struct FinalScoreLevel {
        [Header("Display Information")]
        [Tooltip("The text displayed to the user when this level is acheived")] public string text;
        [Tooltip("the Colour of the text")] public Color colour;

        [Header("Technical Information")]
        [Header("The minimum score for this level. Must be between 0-1")] [Range(0, 1)] public float lowerBound;
        [Header("The amount of \"CCU\" that the player gains or looses when this level is acheived")] public int valueChange;

    }

    public class LobbyScoreManager : MonoBehaviour {



        private List<PuzzleSlot> playerProperties;


        public bool isScoring = false;

        public delegate void OnScoringComplete(FinalScoreLevel ccuChange, Transform self);
        public OnScoringComplete onScoringComplete;


        public OverallScoreManager overallScoreManager;

        [SerializeField] private Button submitButton;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start() {
            playerProperties = GetComponentsInChildren<PuzzleSlot>().ToList();
            overallScoreManager = FindAnyObjectByType<OverallScoreManager>();
            submitButton.onClick.AddListener(SubmitPressed);
        }

        public void SubmitPressed() {
            FinalScoreLevel ccuChange = GetFinalScoreLevel(overallScoreManager.scoreConditions, overallScoreManager.finalScoreLevels);
            onScoringComplete?.Invoke(ccuChange, transform.parent);
        }


        float ScoreMatch(PropertyStore a, PropertyStore b, List<ScoreCondition> scoreConditions) {

            List<ScoreLevel> scoreLevels = new List<ScoreLevel>();
            float maxScore = 0;

            foreach (ScoreCondition condition in scoreConditions) {
                Debug.Log($"Trying to score {condition.property.name}");
                maxScore += 4;
                PropertyValue aVal = a.GetPropertyValue(condition.property);
                PropertyValue bVal = b.GetPropertyValue(condition.property);
                //Debug.Log($"Scoring {condition.property.propertyName}");
                switch (condition.property.propertyType) {

                    case PropertyType.Number:
                        float difference = Mathf.Abs(aVal.NumberValue - bVal.NumberValue);
                        //Debug.Log($"[LOBBY SCORE] {difference}");
                        if (difference > condition.okBounds) {
                            scoreLevels.Add(ScoreLevel.Bad);
                            Debug.Log($"{condition.property.name} scored bad");
                        } else if (difference <= condition.okBounds && difference > condition.goodBounds) {
                            scoreLevels.Add(ScoreLevel.OK);
                            Debug.Log($"{condition.property.name} scored ok");
                        } else if (difference <= condition.goodBounds && difference > condition.excellentBounds) {
                            scoreLevels.Add(ScoreLevel.Good);
                        } else if (difference <= condition.excellentBounds && difference > 0) {
                            scoreLevels.Add(ScoreLevel.Excellent);
                        } else if (Mathf.Approximately(difference, 0)) {
                            scoreLevels.Add(ScoreLevel.Perfect);
                            Debug.Log($"{condition.property.name} scored perfect");
                        } else {
                            Debug.Log($"What the actual fuck {condition.property.name}");
                        }
                        break;
                    case PropertyType.String:
                        difference = Mathf.Abs(aVal.NumberValue - bVal.NumberValue);
                        difference = Mathf.Min(difference,
                            condition.property.validStrings.Count - difference);
                        //Debug.Log($"[LOBBY SCORE] {difference}");
                        if (difference > condition.okBounds) {
                            scoreLevels.Add(ScoreLevel.Bad);
                            Debug.Log($"{condition.property.name} scored bad");
                        }
                        else if (difference <= condition.okBounds && difference > condition.goodBounds)
                        {
                            scoreLevels.Add(ScoreLevel.OK);
                            Debug.Log($"{condition.property.name} scored ok");
                        }
                        else if (difference <= condition.goodBounds && difference > condition.excellentBounds)
                        {
                            scoreLevels.Add(ScoreLevel.Good);
                        } else if (difference <= condition.excellentBounds && difference > 0) {
                            scoreLevels.Add(ScoreLevel.Excellent);
                        } else if (Mathf.Approximately(difference, 0)) {
                            scoreLevels.Add(ScoreLevel.Perfect);
                            Debug.Log($"{condition.property.name} scored perfect");
                        }
                        else
                        {
                            Debug.Log($"What the actual fuck {condition.property.name}");
                        }
                        break;
                    case PropertyType.Bool:
                        if (aVal.BoolValue == bVal.BoolValue) {
                            scoreLevels.Add(ScoreLevel.Perfect);
                        } else {
                            scoreLevels.Add(ScoreLevel.Bad);
                        }
                        break;
                }

                //Debug.Log(scoreLevels[^1]); // Log the last element of list
            }

            float totalScore = 0;
            foreach (ScoreLevel scoreLevel in scoreLevels) {
                totalScore += (int)scoreLevel;
            }
           // Debug.Log($"[LOBBY SCORE] Total Score: {totalScore} Match Score: {totalScore/maxScore}");
            return totalScore / maxScore;

        }



        public float GetOverallScore(List<ScoreCondition> conditions) {
            int count = playerProperties.Count;
            float overallScore = 0;
            int pairCount = 0;

            for (int i = 0; i < count - 1; ++i) {
                for (int j = i + 1; j < count; ++j) {
                    overallScore += ScoreMatch(
                        playerProperties[i].occupant.data.propertyStore,
                        playerProperties[j].occupant.data.propertyStore,
                        conditions);
                    pairCount++;
                }
            }

            float result = overallScore / pairCount;
            Debug.Log($"[LOBBY SCORE] Overall: {result} over {pairCount} pairs");
            return result;
        }

        public FinalScoreLevel GetFinalScoreLevel(List<ScoreCondition> conditions, List<FinalScoreLevel> finalScoreLevels) {
            float score = GetOverallScore(conditions);
            //int playerCountChange = 0;

            for (int i = 0; i <= finalScoreLevels.Count - 2; ++i) {
                if (score >= finalScoreLevels[i].lowerBound && score < finalScoreLevels[i+1].lowerBound) {
                    return finalScoreLevels[i];
                } else if (i == finalScoreLevels.Count - 2) {
                    if (score >= finalScoreLevels[i + 1].lowerBound) {
                        return finalScoreLevels[i + 1];
                    }
                }
            }

            return finalScoreLevels[0];
        }
    }
}
