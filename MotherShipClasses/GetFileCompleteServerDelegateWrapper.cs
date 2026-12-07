using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000C6 RID: 198
public class GetFileCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000936 RID: 2358 RVA: 0x0001D7C0 File Offset: 0x0001B9C0
	internal GetFileCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetFileCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000937 RID: 2359 RVA: 0x0001D7DC File Offset: 0x0001B9DC
	internal static HandleRef getCPtr(GetFileCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000938 RID: 2360 RVA: 0x0001D7F3 File Offset: 0x0001B9F3
	internal static HandleRef swigRelease(GetFileCompleteServerDelegateWrapper obj)
	{
		if (obj == null)
		{
			return new HandleRef(null, IntPtr.Zero);
		}
		if (!obj.swigCMemOwn)
		{
			throw new ApplicationException("Cannot release ownership as memory is not owned");
		}
		HandleRef result = obj.swigCPtr;
		obj.swigCMemOwn = false;
		obj.Dispose();
		return result;
	}

	// Token: 0x06000939 RID: 2361 RVA: 0x0001D82C File Offset: 0x0001BA2C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetFileCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600093A RID: 2362 RVA: 0x0001D8AC File Offset: 0x0001BAAC
	public GetFileCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_GetFileCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600093B RID: 2363 RVA: 0x0001D8CD File Offset: 0x0001BACD
	private void SwigDirectorConnect()
	{
		GetFileCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetFileCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetFileCompleteServerDelegateWrapper.SwigDelegateGetFileCompleteServerDelegateWrapper_0(GetFileCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetFileCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600093C RID: 2364 RVA: 0x0001D90C File Offset: 0x0001BB0C
	private bool SwigDerivedClassHasMethod(string methodName, Type[] methodTypes)
	{
		foreach (MethodInfo methodInfo in base.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
		{
			if (!(methodInfo.DeclaringType == null) && !(methodInfo.Name != methodName))
			{
				ParameterInfo[] parameters = methodInfo.GetParameters();
				if (parameters.Length == methodTypes.Length)
				{
					bool flag = true;
					for (int j = 0; j < parameters.Length; j++)
					{
						if (parameters[j].ParameterType != methodTypes[j])
						{
							flag = false;
							break;
						}
					}
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetFileCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600093D RID: 2365 RVA: 0x0001D9D9 File Offset: 0x0001BBD9
	[MonoPInvokeCallback(typeof(GetFileCompleteServerDelegateWrapper.SwigDelegateGetFileCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetFileCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040001D6 RID: 470
	private HandleRef swigCPtr;

	// Token: 0x040001D7 RID: 471
	protected static GetFileCompleteServerDelegateWrapper selfInstance;

	// Token: 0x040001D8 RID: 472
	private GetFileCompleteServerDelegateWrapper.SwigDelegateGetFileCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x040001D9 RID: 473
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200033F RID: 831
	// (Invoke) Token: 0x060045FE RID: 17918
	public delegate void SwigDelegateGetFileCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
