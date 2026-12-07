using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000C7 RID: 199
public class GetLastTransactionCompleteAutomationDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600093F RID: 2367 RVA: 0x0001DA44 File Offset: 0x0001BC44
	internal GetLastTransactionCompleteAutomationDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetLastTransactionCompleteAutomationDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000940 RID: 2368 RVA: 0x0001DA60 File Offset: 0x0001BC60
	internal static HandleRef getCPtr(GetLastTransactionCompleteAutomationDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000941 RID: 2369 RVA: 0x0001DA77 File Offset: 0x0001BC77
	internal static HandleRef swigRelease(GetLastTransactionCompleteAutomationDelegateWrapper obj)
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

	// Token: 0x06000942 RID: 2370 RVA: 0x0001DAB0 File Offset: 0x0001BCB0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetLastTransactionCompleteAutomationDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000943 RID: 2371 RVA: 0x0001DB30 File Offset: 0x0001BD30
	public GetLastTransactionCompleteAutomationDelegateWrapper() : this(MothershipApiPINVOKE.new_GetLastTransactionCompleteAutomationDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000944 RID: 2372 RVA: 0x0001DB51 File Offset: 0x0001BD51
	private void SwigDirectorConnect()
	{
		GetLastTransactionCompleteAutomationDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetLastTransactionCompleteAutomationDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetLastTransactionCompleteAutomationDelegateWrapper.SwigDelegateGetLastTransactionCompleteAutomationDelegateWrapper_0(GetLastTransactionCompleteAutomationDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetLastTransactionCompleteAutomationDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000945 RID: 2373 RVA: 0x0001DB90 File Offset: 0x0001BD90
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetLastTransactionCompleteAutomationDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000946 RID: 2374 RVA: 0x0001DC5D File Offset: 0x0001BE5D
	[MonoPInvokeCallback(typeof(GetLastTransactionCompleteAutomationDelegateWrapper.SwigDelegateGetLastTransactionCompleteAutomationDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetLastTransactionCompleteAutomationDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040001DA RID: 474
	private HandleRef swigCPtr;

	// Token: 0x040001DB RID: 475
	protected static GetLastTransactionCompleteAutomationDelegateWrapper selfInstance;

	// Token: 0x040001DC RID: 476
	private GetLastTransactionCompleteAutomationDelegateWrapper.SwigDelegateGetLastTransactionCompleteAutomationDelegateWrapper_0 swigDelegate0;

	// Token: 0x040001DD RID: 477
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000340 RID: 832
	// (Invoke) Token: 0x06004602 RID: 17922
	public delegate void SwigDelegateGetLastTransactionCompleteAutomationDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
