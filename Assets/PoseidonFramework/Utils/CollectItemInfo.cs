using System.Collections.Generic;
using System.Linq;

namespace Framework.Game
{
    public enum MatchCollectItemType
    {
        WeeklyChallenge,
        TeamCollect,
        BattlePass,
        MsdPass,
        PK1v1,
        TMWeeklyChallenge,
        TM1V1
    }


    public struct CollectItemInfo
    {
        public int                  itemId;
        public int                  count;
        public MatchCollectItemType type;

        public CollectItemInfo(int itemId, int count, MatchCollectItemType type)
        {
            this.itemId = itemId;
            this.count = count;
            this.type = type;
        }
    }

    public struct RewardData
    {
        public int itemId;
        public int count;

        public RewardData(int itemId, int count)
        {
            this.itemId = itemId;
            this.count = count;
        }
    }

    public class RewardItems
    {
        public int[] itemIds;
        public int[] counts;

        public RewardItems(int[] itemIds, int[] counts)
        {
            this.itemIds = itemIds;
            this.counts = counts;
        }

        public RewardItems(List<int> itemIds, List<int> counts)
        {
            this.itemIds = itemIds.ToArray();
            this.counts = counts.ToArray();
        }
    }

    public struct ProgressInfo
    {
        public int count;
        public int max;

        public ProgressInfo(int count, int max)
        {
            this.count = count;
            this.max = max;
        }
    }
}