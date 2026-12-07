using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000C5 RID: 197
public class GetFileCompleteClientDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600092D RID: 2349 RVA: 0x0001D53C File Offset: 0x0001B73C
	internal GetFileCompleteClientDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetFileCompleteClientDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600092E RID: 2350 RVA: 0x0001D558 File Offset: 0x0001B758
	internal static HandleRef getCPtr(GetFileCompleteClientDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600092F RID: 2351 RVA: 0x0001D56F File Offset: 0x0001B76F
	internal static HandleRef swigRelease(GetFileCompleteClientDelegateWrapper obj)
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

	// Token: 0x06000930 RID: 2352 RVA: 0x0001D5A8 File Offset: 0x0001B7A8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetFileCompleteClientDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000931 RID: 2353 RVA: 0x0001D628 File Offset: 0x0001B828
	public GetFileCompleteClientDelegateWrapper() : this(MothershipApiPINVOKE.new_GetFileCompleteClientDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000932 RID: 2354 RVA: 0x0001D649 File Offset: 0x0001B849
	private void SwigDirectorConnect()
	{
		GetFileCompleteClientDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetFileCompleteClientDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetFileCompleteClientDelegateWrapper.SwigDelegateGetFileCompleteClientDelegateWrapper_0(GetFileCompleteClientDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetFileCompleteClientDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000933 RID: 2355 RVA: 0x0001D688 File Offset: 0x0001B888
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetFileCompleteClientDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000934 RID: 2356 RVA: 0x0001D755 File Offset: 0x0001B955
	[MonoPInvokeCallback(typeof(GetFileCompleteClientDelegateWrapper.SwigDelegateGetFileCompleteClientDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetFileCompleteClientDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040001D2 RID: 466
	private HandleRef swigCPtr;

	// Token: 0x040001D3 RID: 467
	protected static GetFileCompleteClientDelegateWrapper selfInstance;

	// Token: 0x040001D4 RID: 468
	private GetFileCompleteClientDelegateWrapper.SwigDelegateGetFileCompleteClientDelegateWrapper_0 swigDelegate0;

	// Token: 0x040001D5 RID: 469
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200033E RID: 830
	// (Invoke) Token: 0x060045FA RID: 17914
	public delegate void SwigDelegateGetFileCompleteClientDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
