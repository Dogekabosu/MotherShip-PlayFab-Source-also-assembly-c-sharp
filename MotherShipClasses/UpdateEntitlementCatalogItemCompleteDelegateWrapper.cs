using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200027D RID: 637
public class UpdateEntitlementCatalogItemCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06003F96 RID: 16278 RVA: 0x00065C40 File Offset: 0x00063E40
	internal UpdateEntitlementCatalogItemCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateEntitlementCatalogItemCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003F97 RID: 16279 RVA: 0x00065C5C File Offset: 0x00063E5C
	internal static HandleRef getCPtr(UpdateEntitlementCatalogItemCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003F98 RID: 16280 RVA: 0x00065C73 File Offset: 0x00063E73
	internal static HandleRef swigRelease(UpdateEntitlementCatalogItemCompleteDelegateWrapper obj)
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

	// Token: 0x06003F99 RID: 16281 RVA: 0x00065CAC File Offset: 0x00063EAC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateEntitlementCatalogItemCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003F9A RID: 16282 RVA: 0x00065D2C File Offset: 0x00063F2C
	public UpdateEntitlementCatalogItemCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_UpdateEntitlementCatalogItemCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003F9B RID: 16283 RVA: 0x00065D4D File Offset: 0x00063F4D
	private void SwigDirectorConnect()
	{
		UpdateEntitlementCatalogItemCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UpdateEntitlementCatalogItemCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UpdateEntitlementCatalogItemCompleteDelegateWrapper.SwigDelegateUpdateEntitlementCatalogItemCompleteDelegateWrapper_0(UpdateEntitlementCatalogItemCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UpdateEntitlementCatalogItemCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003F9C RID: 16284 RVA: 0x00065D8C File Offset: 0x00063F8C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UpdateEntitlementCatalogItemCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003F9D RID: 16285 RVA: 0x00065E59 File Offset: 0x00064059
	[MonoPInvokeCallback(typeof(UpdateEntitlementCatalogItemCompleteDelegateWrapper.SwigDelegateUpdateEntitlementCatalogItemCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UpdateEntitlementCatalogItemCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400058A RID: 1418
	private HandleRef swigCPtr;

	// Token: 0x0400058B RID: 1419
	protected static UpdateEntitlementCatalogItemCompleteDelegateWrapper selfInstance;

	// Token: 0x0400058C RID: 1420
	private UpdateEntitlementCatalogItemCompleteDelegateWrapper.SwigDelegateUpdateEntitlementCatalogItemCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400058D RID: 1421
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003DA RID: 986
	// (Invoke) Token: 0x060048E5 RID: 18661
	public delegate void SwigDelegateUpdateEntitlementCatalogItemCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
