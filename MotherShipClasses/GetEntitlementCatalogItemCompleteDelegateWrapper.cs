using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000BD RID: 189
public class GetEntitlementCatalogItemCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060008E5 RID: 2277 RVA: 0x0001C6D0 File Offset: 0x0001A8D0
	internal GetEntitlementCatalogItemCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetEntitlementCatalogItemCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060008E6 RID: 2278 RVA: 0x0001C6EC File Offset: 0x0001A8EC
	internal static HandleRef getCPtr(GetEntitlementCatalogItemCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060008E7 RID: 2279 RVA: 0x0001C703 File Offset: 0x0001A903
	internal static HandleRef swigRelease(GetEntitlementCatalogItemCompleteDelegateWrapper obj)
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

	// Token: 0x060008E8 RID: 2280 RVA: 0x0001C73C File Offset: 0x0001A93C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetEntitlementCatalogItemCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060008E9 RID: 2281 RVA: 0x0001C7BC File Offset: 0x0001A9BC
	public GetEntitlementCatalogItemCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_GetEntitlementCatalogItemCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060008EA RID: 2282 RVA: 0x0001C7DD File Offset: 0x0001A9DD
	private void SwigDirectorConnect()
	{
		GetEntitlementCatalogItemCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetEntitlementCatalogItemCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetEntitlementCatalogItemCompleteDelegateWrapper.SwigDelegateGetEntitlementCatalogItemCompleteDelegateWrapper_0(GetEntitlementCatalogItemCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetEntitlementCatalogItemCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060008EB RID: 2283 RVA: 0x0001C81C File Offset: 0x0001AA1C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetEntitlementCatalogItemCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060008EC RID: 2284 RVA: 0x0001C8E9 File Offset: 0x0001AAE9
	[MonoPInvokeCallback(typeof(GetEntitlementCatalogItemCompleteDelegateWrapper.SwigDelegateGetEntitlementCatalogItemCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetEntitlementCatalogItemCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040001C4 RID: 452
	private HandleRef swigCPtr;

	// Token: 0x040001C5 RID: 453
	protected static GetEntitlementCatalogItemCompleteDelegateWrapper selfInstance;

	// Token: 0x040001C6 RID: 454
	private GetEntitlementCatalogItemCompleteDelegateWrapper.SwigDelegateGetEntitlementCatalogItemCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040001C7 RID: 455
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200033C RID: 828
	// (Invoke) Token: 0x060045F2 RID: 17906
	public delegate void SwigDelegateGetEntitlementCatalogItemCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
