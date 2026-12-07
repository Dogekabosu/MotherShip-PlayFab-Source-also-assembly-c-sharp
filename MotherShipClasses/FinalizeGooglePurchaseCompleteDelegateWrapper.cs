using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000A9 RID: 169
public class FinalizeGooglePurchaseCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060007EC RID: 2028 RVA: 0x00019AC8 File Offset: 0x00017CC8
	internal FinalizeGooglePurchaseCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.FinalizeGooglePurchaseCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060007ED RID: 2029 RVA: 0x00019AE4 File Offset: 0x00017CE4
	internal static HandleRef getCPtr(FinalizeGooglePurchaseCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060007EE RID: 2030 RVA: 0x00019AFB File Offset: 0x00017CFB
	internal static HandleRef swigRelease(FinalizeGooglePurchaseCompleteDelegateWrapper obj)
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

	// Token: 0x060007EF RID: 2031 RVA: 0x00019B34 File Offset: 0x00017D34
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_FinalizeGooglePurchaseCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060007F0 RID: 2032 RVA: 0x00019BB4 File Offset: 0x00017DB4
	public FinalizeGooglePurchaseCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_FinalizeGooglePurchaseCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060007F1 RID: 2033 RVA: 0x00019BD5 File Offset: 0x00017DD5
	private void SwigDirectorConnect()
	{
		FinalizeGooglePurchaseCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", FinalizeGooglePurchaseCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new FinalizeGooglePurchaseCompleteDelegateWrapper.SwigDelegateFinalizeGooglePurchaseCompleteDelegateWrapper_0(FinalizeGooglePurchaseCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.FinalizeGooglePurchaseCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060007F2 RID: 2034 RVA: 0x00019C14 File Offset: 0x00017E14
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(FinalizeGooglePurchaseCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060007F3 RID: 2035 RVA: 0x00019CE1 File Offset: 0x00017EE1
	[MonoPInvokeCallback(typeof(FinalizeGooglePurchaseCompleteDelegateWrapper.SwigDelegateFinalizeGooglePurchaseCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		FinalizeGooglePurchaseCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000191 RID: 401
	private HandleRef swigCPtr;

	// Token: 0x04000192 RID: 402
	protected static FinalizeGooglePurchaseCompleteDelegateWrapper selfInstance;

	// Token: 0x04000193 RID: 403
	private FinalizeGooglePurchaseCompleteDelegateWrapper.SwigDelegateFinalizeGooglePurchaseCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000194 RID: 404
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000337 RID: 823
	// (Invoke) Token: 0x060045DC RID: 17884
	public delegate void SwigDelegateFinalizeGooglePurchaseCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
