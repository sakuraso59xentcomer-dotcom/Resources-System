using System.Collections.Generic;
using UnityEngine;
using System;

public class RestartRecourceNew : MonoBehaviour
{
    public static RestartRecourceNew Instance;
    [Serializable]
    public struct RestartRecData
    {
        public float timer;
        public Vector3 positionRec;
        public Quaternion rotationRec;
        public HarvestableData harvestableData;
    }
    [SerializeField] private List<RestartRecData> _restartRecDatas = new List<RestartRecData>();
    public void Awake() => Instance = this;
    private void Update()
    {
        if (_restartRecDatas.Count <= 0) return;
        for (int i = _restartRecDatas.Count - 1; i >= 0; i--)
        {
            if (_restartRecDatas[i].timer <= 0)
            {
                Instantiate(_restartRecDatas[i].harvestableData.prefabObj,
                _restartRecDatas[i].positionRec,
                _restartRecDatas[i].rotationRec, null);
                _restartRecDatas.RemoveAt(i);
                continue;
            }
            var data = _restartRecDatas[i];
            data.timer -= Time.deltaTime;
            _restartRecDatas[i] = data;

        }
    }
    public void ResourcesData(Vector3 position, Quaternion rotation, HarvestableData harvestableData)
    {
        RestartRecData data = new RestartRecData
        {
            positionRec = position,
            rotationRec = rotation,
            harvestableData = harvestableData,
            timer = harvestableData.TimeRestartResources
        };
        _restartRecDatas.Add(data);
    }
}
