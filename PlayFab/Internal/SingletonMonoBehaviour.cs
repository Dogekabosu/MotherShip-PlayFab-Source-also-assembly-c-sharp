using System;
using UnityEngine;

namespace PlayFab.Internal
{
	// Token: 0x020001C7 RID: 455
	public class SingletonMonoBehaviour<T> : MonoBehaviour where T : SingletonMonoBehaviour<T>
	{
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x0001E76E File Offset: 0x0001C96E
		public static T instance
		{
			get
			{
				SingletonMonoBehaviour<T>.CreateInstance();
				return SingletonMonoBehaviour<T>._instance;
			}
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x0001E77C File Offset: 0x0001C97C
		public static void CreateInstance()
		{
			if (SingletonMonoBehaviour<T>._instance == null)
			{
				SingletonMonoBehaviour<T>._instance = Object.FindFirstObjectByType<T>();
				if (SingletonMonoBehaviour<T>._instance == null)
				{
					SingletonMonoBehaviour<T>._instance = new GameObject(typeof(T).Name).AddComponent<T>();
				}
				if (!SingletonMonoBehaviour<T>._instance.initialized)
				{
					SingletonMonoBehaviour<T>._instance.Initialize();
					SingletonMonoBehaviour<T>._instance.initialized = true;
				}
			}
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x0001E805 File Offset: 0x0001CA05
		public virtual void Awake()
		{
			if (Application.isPlaying)
			{
				Object.DontDestroyOnLoad(this);
			}
			if (SingletonMonoBehaviour<T>._instance != null)
			{
				Object.DestroyImmediate(base.gameObject);
			}
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0001E831 File Offset: 0x0001CA31
		protected virtual void Initialize()
		{
		}

		// Token: 0x040009FA RID: 2554
		private static T _instance;

		// Token: 0x040009FB RID: 2555
		protected bool initialized;
	}
}
