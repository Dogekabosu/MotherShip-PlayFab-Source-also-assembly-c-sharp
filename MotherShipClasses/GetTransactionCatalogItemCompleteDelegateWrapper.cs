using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000F4 RID: 244
public class GetTransactionCatalogItemCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000AF1 RID: 2801 RVA: 0x00023522 File Offset: 0x00021722
	internal GetTransactionCatalogItemCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetTransactionCatalogItemCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000AF2 RID: 2802 RVA: 0x0002353E File Offset: 0x0002173E
	internal static HandleRef getCPtr(GetTransactionCatalogItemCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000AF3 RID: 2803 RVA: 0x00023555 File Offset: 0x00021755
	internal static HandleRef swigRelease(GetTransactionCatalogItemCompleteDelegateWrapper obj)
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

	// Token: 0x06000AF4 RID: 2804 RVA: 0x0002358C File Offset: 0x0002178C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetTransactionCatalogItemCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000AF5 RID: 2805 RVA: 0x0002360C File Offset: 0x0002180C
	public GetTransactionCatalogItemCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_GetTransactionCatalogItemCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000AF6 RID: 2806 RVA: 0x0002362D File Offset: 0x0002182D
	private void SwigDirectorConnect()
	{
		GetTransactionCatalogItemCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetTransactionCatalogItemCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetTransactionCatalogItemCompleteDelegateWrapper.SwigDelegateGetTransactionCatalogItemCompleteDelegateWrapper_0(GetTransactionCatalogItemCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetTransactionCatalogItemCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000AF7 RID: 2807 RVA: 0x0002366C File Offset: 0x0002186C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetTransactionCatalogItemCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000AF8 RID: 2808 RVA: 0x00023739 File Offset: 0x00021939
	[MonoPInvokeCallback(typeof(GetTransactionCatalogItemCompleteDelegateWrapper.SwigDelegateGetTransactionCatalogItemCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetTransactionCatalogItemCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000243 RID: 579
	private HandleRef swigCPtr;

	// Token: 0x04000244 RID: 580
	protected static GetTransactionCatalogItemCompleteDelegateWrapper selfInstance;

	// Token: 0x04000245 RID: 581
	private GetTransactionCatalogItemCompleteDelegateWrapper.SwigDelegateGetTransactionCatalogItemCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000246 RID: 582
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000352 RID: 850
	// (Invoke) Token: 0x0600464A RID: 17994
	public delegate void SwigDelegateGetTransactionCatalogItemCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
