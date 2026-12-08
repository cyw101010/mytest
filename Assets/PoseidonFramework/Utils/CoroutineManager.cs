namespace Framework.Utils
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    public class CoroutineManager : MonoSingletion<CoroutineManager>
    {
        private Dictionary<long, CoroutineTask> mCoroutineMap = new Dictionary<long, CoroutineTask>();
        private long                            id;

        public long BeginCoroutine(IEnumerator co)
        {
            if (gameObject.activeSelf)
            {
                lock (mCoroutineMap)
                {
                    long newid = id++;
                    CoroutineTask task = new CoroutineTask(newid);
                    StartCoroutine(task.Wrapper(co, onComplete));
                    mCoroutineMap.Add(newid, task);
                    return newid;
                }
            }

            return -1;
        }

        public void EndCoroutine(long id)
        {
            CoroutineTask task = null;
            mCoroutineMap.TryGetValue(id, out task);
            if (null == task) return;
            task.runing = false;
            mCoroutineMap.Remove(id);
        }

        public void PauseCoroutine(long id)
        {
            CoroutineTask task = null;
            mCoroutineMap.TryGetValue(id, out task);
            if (null == task) return;
            task.paused = true;
        }

        private void onComplete(long id)
        {
            if (mCoroutineMap.ContainsKey(id))
            {
                mCoroutineMap.Remove(id);
            }
        }

        private class CoroutineTask
        {
            public long id;
            public bool runing;
            public bool paused;

            public CoroutineTask(long id)
            {
                this.id = id;
                runing = true;
                paused = false;
            }

            public IEnumerator Wrapper(IEnumerator co, System.Action<long> callback)
            {
                while (runing)
                {
                    if (paused)
                    {
                        yield return null;
                    }

                    if (null != co && co.MoveNext())
                    {
                        yield return co.Current;
                    }
                    else
                    {
                        runing = false;
                    }
                }

                if (callback != null) callback(id);
            }
        }

        public static Coroutine Execute(IEnumerator co)
        {
            return GetInstance().StartCoroutine(co);
        }

        private static IEnumerator WaitForSecondsRealtime(float delay, Action callback)
        {
            yield return new WaitForSeconds(delay);
            if (callback != null)
                callback();
        }

        private static IEnumerator WaitForWWWRealtime(string url, Action<WWW> callback)
        {
            using (WWW www = new WWW(url))
            {
                yield return www;
                if (www.isDone && callback != null)
                    callback(www);
            }
        }

        private static IEnumerator WaitForUntilRealtime(Func<bool> predicate, Action callback)
        {
            yield return new WaitUntil(predicate);
            if (callback != null)
                callback();
        }

        public static Coroutine WaitForSecends(float delay, Action callback)
        {
            return Execute(WaitForSecondsRealtime(delay, callback));
        }

        public static Coroutine WaitForWWW(string url, Action<WWW> callback)
        {
            return Execute(WaitForWWWRealtime(url, callback));
        }

        public static Coroutine WaitForUntil(Func<bool> predicate, Action callback)
        {
            return Execute(WaitForUntilRealtime(predicate, callback));
        }
    }
}