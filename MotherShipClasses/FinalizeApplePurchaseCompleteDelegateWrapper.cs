using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000A5 RID: 165
public class FinalizeApplePurchaseCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060007CB RID: 1995 RVA: 0x000193E0 File Offset: 0x000175E0
	internal FinalizeApplePurchaseCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.FinalizeApplePurchaseCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060007CC RID: 1996 RVA: 0x000193FC File Offset: 0x000175FC
	internal static HandleRef getCPtr(FinalizeApplePurchaseCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060007CD RID: 1997 RVA: 0x00019413 File Offset: 0x00017613
	internal static HandleRef swigRelease(FinalizeApplePurchaseCompleteDelegateWrapper obj)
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

	// Token: 0x060007CE RID: 1998 RVA: 0x0001944C File Offset: 0x0001764C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_FinalizeApplePurchaseCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060007CF RID: 1999 RVA: 0x000194CC File Offset: 0x000176CC
	public FinalizeApplePurchaseCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_FinalizeApplePurchaseCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060007D0 RID: 2000 RVA: 0x000194ED File Offset: 0x000176ED
	private void SwigDirectorConnect()
	{
		FinalizeApplePurchaseCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", FinalizeApplePurchaseCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new FinalizeApplePurchaseCompleteDelegateWrapper.SwigDelegateFinalizeApplePurchaseCompleteDelegateWrapper_0(FinalizeApplePurchaseCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.FinalizeApplePurchaseCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060007D1 RID: 2001 RVA: 0x0001952C File Offset: 0x0001772C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(FinalizeApplePurchaseCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060007D2 RID: 2002 RVA: 0x000195F9 File Offset: 0x000177F9
	[MonoPInvokeCallback(typeof(FinalizeApplePurchaseCompleteDelegateWrapper.SwigDelegateFinalizeApplePurchaseCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		FinalizeApplePurchaseCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400018A RID: 394
	private HandleRef swigCPtr;

	// Token: 0x0400018B RID: 395
	protected static FinalizeApplePurchaseCompleteDelegateWrapper selfInstance;

	// Token: 0x0400018C RID: 396
	private FinalizeApplePurchaseCompleteDelegateWrapper.SwigDelegateFinalizeApplePurchaseCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400018D RID: 397
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000336 RID: 822
	// (Invoke) Token: 0x060045D8 RID: 17880
	public delegate void SwigDelegateFinalizeApplePurchaseCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
