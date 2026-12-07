using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000C8 RID: 200
public class GetLastTransactionCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000948 RID: 2376 RVA: 0x0001DCC8 File Offset: 0x0001BEC8
	internal GetLastTransactionCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetLastTransactionCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000949 RID: 2377 RVA: 0x0001DCE4 File Offset: 0x0001BEE4
	internal static HandleRef getCPtr(GetLastTransactionCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600094A RID: 2378 RVA: 0x0001DCFB File Offset: 0x0001BEFB
	internal static HandleRef swigRelease(GetLastTransactionCompleteServerDelegateWrapper obj)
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

	// Token: 0x0600094B RID: 2379 RVA: 0x0001DD34 File Offset: 0x0001BF34
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetLastTransactionCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600094C RID: 2380 RVA: 0x0001DDB4 File Offset: 0x0001BFB4
	public GetLastTransactionCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_GetLastTransactionCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600094D RID: 2381 RVA: 0x0001DDD5 File Offset: 0x0001BFD5
	private void SwigDirectorConnect()
	{
		GetLastTransactionCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetLastTransactionCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetLastTransactionCompleteServerDelegateWrapper.SwigDelegateGetLastTransactionCompleteServerDelegateWrapper_0(GetLastTransactionCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetLastTransactionCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600094E RID: 2382 RVA: 0x0001DE14 File Offset: 0x0001C014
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetLastTransactionCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600094F RID: 2383 RVA: 0x0001DEE1 File Offset: 0x0001C0E1
	[MonoPInvokeCallback(typeof(GetLastTransactionCompleteServerDelegateWrapper.SwigDelegateGetLastTransactionCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetLastTransactionCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040001DE RID: 478
	private HandleRef swigCPtr;

	// Token: 0x040001DF RID: 479
	protected static GetLastTransactionCompleteServerDelegateWrapper selfInstance;

	// Token: 0x040001E0 RID: 480
	private GetLastTransactionCompleteServerDelegateWrapper.SwigDelegateGetLastTransactionCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x040001E1 RID: 481
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000341 RID: 833
	// (Invoke) Token: 0x06004606 RID: 17926
	public delegate void SwigDelegateGetLastTransactionCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
