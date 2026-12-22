using System;
using CitrusFarm.Domain;
using UnityEngine;

namespace CitrusFarm
{
    // 서버의 이름표(id)와 종류를 그림으로 바꿔 주는 에셋.
    [CreateAssetMenu(fileName = "FarmArt", menuName = "CitrusFarm/Farm Art")]
    public class FarmArtSO : ScriptableObject
    {
        // 건물 이름표 하나와 그림.
        [Serializable]
        private class BuildingArt
        {
            [SerializeField] private string _id;
            [SerializeField] private Sprite _sprite;

            public string Id => _id;

            public Sprite Sprite => _sprite;
        }

        [Header("건물")]
        [SerializeField] private BuildingArt[] _buildings;

        [Header("재화와 보상")]
        [SerializeField] private Sprite _tangerine;
        [SerializeField] private Sprite _seed;
        [SerializeField] private Sprite _harvest;
        [SerializeField] private Sprite _hand;

        [Header("연구")]
        [SerializeField] private Sprite _yuzu;
        [SerializeField] private Sprite _kingdom;

        public Sprite GetBuilding(string id)
        {
            // 새 건물이 서버에만 추가됐으면 귤 그림으로 대신한다.
            foreach (BuildingArt art in _buildings)
            {
                if (art.Id == id)
                {
                    return art.Sprite;
                }
            }

            return _tangerine;
        }

        public Sprite GetResearch(ResearchSpec spec)
        {
            // 연구가 바꾸는 것에 맞는 그림을 고른다.
            switch (spec.Kind)
            {
                case ResearchKind.Building:
                    return GetBuilding(spec.TargetId);
                case ResearchKind.Click:
                case ResearchKind.ClickRatio:
                    return _hand;
                case ResearchKind.YuzuRate:
                case ResearchKind.YuzuDuration:
                    return _yuzu;
                case ResearchKind.Kingdom:
                    return _kingdom;
                default:
                    return _harvest;
            }
        }

        public Sprite GetReward(RewardKind kind)
        {
            // 보상 종류에 맞는 그림을 고른다.
            switch (kind)
            {
                case RewardKind.Seed:
                    return _seed;
                case RewardKind.Fever:
                    return _harvest;
                default:
                    return _tangerine;
            }
        }

        public Sprite GetFever(FeverKind kind)
        {
            // 피버 종류에 맞는 그림을 고른다.
            return kind == FeverKind.Hand ? _hand : _harvest;
        }
    }
}
