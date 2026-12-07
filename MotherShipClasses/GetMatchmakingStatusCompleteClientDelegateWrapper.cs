using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000CB RID: 203
public class GetMatchmakingStatusCompleteClientDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000962 RID: 2402 RVA: 0x0001E268 File Offset: 0x0001C468
	internal GetMatchmakingStatusCompleteClientDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetMatchmakingStatusCompleteClientDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000963 RID: 2403 RVA: 0x0001E284 File Offset: 0x0001C484
	internal static HandleRef getCPtr(GetMatchmakingStatusCompleteClientDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000964 RID: 2404 RVA: 0x0001E29B File Offset: 0x0001C49B
	internal static HandleRef swigRelease(GetMatchmakingStatusCompleteClientDelegateWrapper obj)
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

	// Token: 0x06000965 RID: 2405 RVA: 0x0001E2D4 File Offset: 0x0001C4D4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetMatchmakingStatusCompleteClientDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000966 RID: 2406 RVA: 0x0001E354 File Offset: 0x0001C554
	public GetMatchmakingStatusCompleteClientDelegateWrapper() : this(MothershipApiPINVOKE.new_GetMatchmakingStatusCompleteClientDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000967 RID: 2407 RVA: 0x0001E375 File Offset: 0x0001C575
	private void SwigDirectorConnect()
	{
		GetMatchmakingStatusCompleteClientDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetMatchmakingStatusCompleteClientDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetMatchmakingStatusCompleteClientDelegateWrapper.SwigDelegateGetMatchmakingStatusCompleteClientDelegateWrapper_0(GetMatchmakingStatusCompleteClientDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetMatchmakingStatusCompleteClientDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000968 RID: 2408 RVA: 0x0001E3B4 File Offset: 0x0001C5B4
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetMatchmakingStatusCompleteClientDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000969 RID: 2409 RVA: 0x0001E481 File Offset: 0x0001C681
	[MonoPInvokeCallback(typeof(GetMatchmakingStatusCompleteClientDelegateWrapper.SwigDelegateGetMatchmakingStatusCompleteClientDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetMatchmakingStatusCompleteClientDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040001E4 RID: 484
	private HandleRef swigCPtr;

	// Token: 0x040001E5 RID: 485
	protected static GetMatchmakingStatusCompleteClientDelegateWrapper selfInstance;

	// Token: 0x040001E6 RID: 486
	private GetMatchmakingStatusCompleteClientDelegateWrapper.SwigDelegateGetMatchmakingStatusCompleteClientDelegateWrapper_0 swigDelegate0;

	// Token: 0x040001E7 RID: 487
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000342 RID: 834
	// (Invoke) Token: 0x0600460A RID: 17930
	public delegate void SwigDelegateGetMatchmakingStatusCompleteClientDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
