namespace Framework.Utils
{
    using UnityEngine;

    public class MonoSingletion<T> : MonoBehaviour where T : MonoBehaviour
    {
        private volatile static T      m_instance = null;
        private static readonly object m_lock     = new object();

        public virtual void Awake()
        {
            if (null == m_instance)
            {
                m_instance = this as T;
                this.gameObject.name = typeof(T) + " (Singleton)";
                DontDestroyOnLoad(this.gameObject);
            }
        }

        public static T Instance => GetInstance();

        public static T GetInstance()
        {
            lock (m_lock)
            {
                if (null == m_instance)
                {
                    m_instance = (T)FindObjectOfType(typeof(T));

                    if (null == m_instance)
                    {
                        GameObject go = new GameObject();
                        m_instance = go.AddComponent<T>();

                        go.name = typeof(T) + " (Singleton)";
                        go.hideFlags = HideFlags.None;
                        // Make instance persistent.
                        DontDestroyOnLoad(go);
                    }
                }
            }

            return m_instance;
        }
    }
}