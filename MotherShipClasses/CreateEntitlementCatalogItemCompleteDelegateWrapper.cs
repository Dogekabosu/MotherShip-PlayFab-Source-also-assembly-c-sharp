using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000040 RID: 64
public class CreateEntitlementCatalogItemCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000368 RID: 872 RVA: 0x0000BCF0 File Offset: 0x00009EF0
	internal CreateEntitlementCatalogItemCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateEntitlementCatalogItemCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000369 RID: 873 RVA: 0x0000BD0C File Offset: 0x00009F0C
	internal static HandleRef getCPtr(CreateEntitlementCatalogItemCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600036A RID: 874 RVA: 0x0000BD23 File Offset: 0x00009F23
	internal static HandleRef swigRelease(CreateEntitlementCatalogItemCompleteDelegateWrapper obj)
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

	// Token: 0x0600036B RID: 875 RVA: 0x0000BD5C File Offset: 0x00009F5C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateEntitlementCatalogItemCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600036C RID: 876 RVA: 0x0000BDDC File Offset: 0x00009FDC
	public CreateEntitlementCatalogItemCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateEntitlementCatalogItemCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600036D RID: 877 RVA: 0x0000BDFD File Offset: 0x00009FFD
	private void SwigDirectorConnect()
	{
		CreateEntitlementCatalogItemCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateEntitlementCatalogItemCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateEntitlementCatalogItemCompleteDelegateWrapper.SwigDelegateCreateEntitlementCatalogItemCompleteDelegateWrapper_0(CreateEntitlementCatalogItemCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateEntitlementCatalogItemCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600036E RID: 878 RVA: 0x0000BE3C File Offset: 0x0000A03C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateEntitlementCatalogItemCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600036F RID: 879 RVA: 0x0000BF09 File Offset: 0x0000A109
	[MonoPInvokeCallback(typeof(CreateEntitlementCatalogItemCompleteDelegateWrapper.SwigDelegateCreateEntitlementCatalogItemCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateEntitlementCatalogItemCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000093 RID: 147
	private HandleRef swigCPtr;

	// Token: 0x04000094 RID: 148
	protected static CreateEntitlementCatalogItemCompleteDelegateWrapper selfInstance;

	// Token: 0x04000095 RID: 149
	private CreateEntitlementCatalogItemCompleteDelegateWrapper.SwigDelegateCreateEntitlementCatalogItemCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000096 RID: 150
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000310 RID: 784
	// (Invoke) Token: 0x06004540 RID: 17728
	public delegate void SwigDelegateCreateEntitlementCatalogItemCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
