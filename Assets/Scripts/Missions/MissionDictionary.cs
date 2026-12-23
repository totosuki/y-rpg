using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MissionDictionary", menuName = "Game/Mission Dictionary")]
public sealed class MissionDictionary : ScriptableObject
{
    [Serializable]
    private sealed class MissionData
    {
        [SerializeField] private int turn;
        [SerializeField] private string title;
        [SerializeField] private string description;

        public int Turn => turn;
        public string Title => title;
        public string Description => description;

        public Mission ToMission()
        {
            return new Mission(turn, title, description);
        }
    }

    [SerializeField] private List<MissionData> missions = new List<MissionData>();

    [NonSerialized] private Dictionary<int, Mission> missionsByTurn;

    public bool TryGetMission(int turn, out Mission mission)
    {
        EnsureLookup();
        return missionsByTurn.TryGetValue(turn, out mission);
    }

    private void OnEnable()
    {
        RebuildLookup();
    }

    private void OnValidate()
    {
        RebuildLookup();
    }

    private void EnsureLookup()
    {
        if (missionsByTurn == null)
        {
            RebuildLookup();
        }
    }

    private void RebuildLookup()
    {
        missionsByTurn = new Dictionary<int, Mission>();

        if (missions == null)
        {
            return;
        }

        foreach (MissionData data in missions)
        {
            if (data == null)
            {
                continue;
            }

            try
            {
                Mission mission = data.ToMission();
                if (missionsByTurn.ContainsKey(mission.Turn))
                {
                    Debug.LogError($"Mission turn {mission.Turn} is defined more than once.", this);
                    continue;
                }

                missionsByTurn.Add(mission.Turn, mission);
            }
            catch (ArgumentException exception)
            {
                Debug.LogError($"Invalid mission entry: {exception.Message}", this);
            }
        }
    }
}
