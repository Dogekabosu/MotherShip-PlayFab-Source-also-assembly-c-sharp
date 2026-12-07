using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200001D RID: 29
public class BulkGetAccountLinksCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060001DE RID: 478 RVA: 0x00007034 File Offset: 0x00005234
	internal BulkGetAccountLinksCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.BulkGetAccountLinksCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060001DF RID: 479 RVA: 0x00007050 File Offset: 0x00005250
	internal static HandleRef getCPtr(BulkGetAccountLinksCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x00007067 File Offset: 0x00005267
	internal static HandleRef swigRelease(BulkGetAccountLinksCompleteDelegateWrapper obj)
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

	// Token: 0x060001E1 RID: 481 RVA: 0x000070A0 File Offset: 0x000052A0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_BulkGetAccountLinksCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060001E2 RID: 482 RVA: 0x00007120 File Offset: 0x00005320
	public BulkGetAccountLinksCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_BulkGetAccountLinksCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x00007141 File Offset: 0x00005341
	private void SwigDirectorConnect()
	{
		BulkGetAccountLinksCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", BulkGetAccountLinksCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new BulkGetAccountLinksCompleteDelegateWrapper.SwigDelegateBulkGetAccountLinksCompleteDelegateWrapper_0(BulkGetAccountLinksCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.BulkGetAccountLinksCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x00007180 File Offset: 0x00005380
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(BulkGetAccountLinksCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x0000724D File Offset: 0x0000544D
	[MonoPInvokeCallback(typeof(BulkGetAccountLinksCompleteDelegateWrapper.SwigDelegateBulkGetAccountLinksCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		BulkGetAccountLinksCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000047 RID: 71
	private HandleRef swigCPtr;

	// Token: 0x04000048 RID: 72
	protected static BulkGetAccountLinksCompleteDelegateWrapper selfInstance;

	// Token: 0x04000049 RID: 73
	private BulkGetAccountLinksCompleteDelegateWrapper.SwigDelegateBulkGetAccountLinksCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400004A RID: 74
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000303 RID: 771
	// (Invoke) Token: 0x0600450A RID: 17674
	public delegate void SwigDelegateBulkGetAccountLinksCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
