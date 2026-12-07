using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020002B2 RID: 690
public class UpdateTransactionCatalogItemCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060041DC RID: 16860 RVA: 0x0006CBCB File Offset: 0x0006ADCB
	internal UpdateTransactionCatalogItemCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateTransactionCatalogItemCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060041DD RID: 16861 RVA: 0x0006CBE7 File Offset: 0x0006ADE7
	internal static HandleRef getCPtr(UpdateTransactionCatalogItemCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060041DE RID: 16862 RVA: 0x0006CBFE File Offset: 0x0006ADFE
	internal static HandleRef swigRelease(UpdateTransactionCatalogItemCompleteDelegateWrapper obj)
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

	// Token: 0x060041DF RID: 16863 RVA: 0x0006CC38 File Offset: 0x0006AE38
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateTransactionCatalogItemCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060041E0 RID: 16864 RVA: 0x0006CCB8 File Offset: 0x0006AEB8
	public UpdateTransactionCatalogItemCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_UpdateTransactionCatalogItemCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060041E1 RID: 16865 RVA: 0x0006CCD9 File Offset: 0x0006AED9
	private void SwigDirectorConnect()
	{
		UpdateTransactionCatalogItemCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UpdateTransactionCatalogItemCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UpdateTransactionCatalogItemCompleteDelegateWrapper.SwigDelegateUpdateTransactionCatalogItemCompleteDelegateWrapper_0(UpdateTransactionCatalogItemCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UpdateTransactionCatalogItemCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060041E2 RID: 16866 RVA: 0x0006CD18 File Offset: 0x0006AF18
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UpdateTransactionCatalogItemCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060041E3 RID: 16867 RVA: 0x0006CDE5 File Offset: 0x0006AFE5
	[MonoPInvokeCallback(typeof(UpdateTransactionCatalogItemCompleteDelegateWrapper.SwigDelegateUpdateTransactionCatalogItemCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UpdateTransactionCatalogItemCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040005F5 RID: 1525
	private HandleRef swigCPtr;

	// Token: 0x040005F6 RID: 1526
	protected static UpdateTransactionCatalogItemCompleteDelegateWrapper selfInstance;

	// Token: 0x040005F7 RID: 1527
	private UpdateTransactionCatalogItemCompleteDelegateWrapper.SwigDelegateUpdateTransactionCatalogItemCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040005F8 RID: 1528
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003EC RID: 1004
	// (Invoke) Token: 0x0600492D RID: 18733
	public delegate void SwigDelegateUpdateTransactionCatalogItemCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
