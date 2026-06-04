using System.Collections.Generic;
using UnityEngine;

namespace DefaultNamespace
{
    public class SkipListNode<T>
    {
        public float fScore;
        public T value;
        public SkipListNode<T> backward;

        public struct skiplistLevel
        {
            public SkipListNode<T> forward;
            public int span;
        }
        public skiplistLevel[] level;
    }
    
    public struct CustomSkipList<T>
    {
        public static int SKIPLIST_MAXLEVEL = 32;
        private static float SKIPLIST_P = 0.25f;
        
        public SkipListNode<T> head, tail;
        public uint length;
        public uint curLevel;
        
        public static int GetRandomLevel()
        {
            int theRes = 1;
            while (Random.Range(0,1) < SKIPLIST_P && theRes < SKIPLIST_MAXLEVEL)
            {
                theRes++;
            }
            return theRes;
        }
        
        // public void InsertElement(T value)
        // {
        //     public List<SkipListNode<>>
        // }

        
        public SkipListNode<T> CreateSkipListNode<T>(int level, float score, T value)
        {
            var theRes = new SkipListNode<T>();
            theRes.value = value;
            theRes.fScore = score;
            theRes.level = new SkipListNode<T>.skiplistLevel[level];
            return theRes;
        }
        
        public CustomSkipList<T> CreateSkipList<T>()
        {
            var theRes = new CustomSkipList<T>();
            theRes.length = 0;
            theRes.curLevel = 1;
            theRes.head = CreateSkipListNode<T>(SKIPLIST_MAXLEVEL, 0, default);
            for (int i = 0; i < SKIPLIST_MAXLEVEL; i++)
            {
                theRes.head.level[i].forward = null;
                theRes.head.level[i].span = 0;
            }

            theRes.tail = null;
            theRes.head.backward = null;
            
            return theRes;
        }
    }
    
    public static class SkipListHandler
    {

    }
}