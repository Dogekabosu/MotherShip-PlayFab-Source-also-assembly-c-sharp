using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200004D RID: 77
public class CreateOfferCatalogItemCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000405 RID: 1029 RVA: 0x0000D951 File Offset: 0x0000BB51
	internal CreateOfferCatalogItemCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateOfferCatalogItemCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000406 RID: 1030 RVA: 0x0000D96D File Offset: 0x0000BB6D
	internal static HandleRef getCPtr(CreateOfferCatalogItemCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000407 RID: 1031 RVA: 0x0000D984 File Offset: 0x0000BB84
	internal static HandleRef swigRelease(CreateOfferCatalogItemCompleteDelegateWrapper obj)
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

	// Token: 0x06000408 RID: 1032 RVA: 0x0000D9BC File Offset: 0x0000BBBC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateOfferCatalogItemCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000409 RID: 1033 RVA: 0x0000DA3C File Offset: 0x0000BC3C
	public CreateOfferCatalogItemCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateOfferCatalogItemCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600040A RID: 1034 RVA: 0x0000DA5D File Offset: 0x0000BC5D
	private void SwigDirectorConnect()
	{
		CreateOfferCatalogItemCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateOfferCatalogItemCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateOfferCatalogItemCompleteDelegateWrapper.SwigDelegateCreateOfferCatalogItemCompleteDelegateWrapper_0(CreateOfferCatalogItemCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateOfferCatalogItemCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600040B RID: 1035 RVA: 0x0000DA9C File Offset: 0x0000BC9C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateOfferCatalogItemCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600040C RID: 1036 RVA: 0x0000DB69 File Offset: 0x0000BD69
	[MonoPInvokeCallback(typeof(CreateOfferCatalogItemCompleteDelegateWrapper.SwigDelegateCreateOfferCatalogItemCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateOfferCatalogItemCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040000B7 RID: 183
	private HandleRef swigCPtr;

	// Token: 0x040000B8 RID: 184
	protected static CreateOfferCatalogItemCompleteDelegateWrapper selfInstance;

	// Token: 0x040000B9 RID: 185
	private CreateOfferCatalogItemCompleteDelegateWrapper.SwigDelegateCreateOfferCatalogItemCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040000BA RID: 186
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000314 RID: 788
	// (Invoke) Token: 0x06004550 RID: 17744
	public delegate void SwigDelegateCreateOfferCatalogItemCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
