using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020001F7 RID: 503
public class PurchaseOfferRequestCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06003825 RID: 14373 RVA: 0x0005189B File Offset: 0x0004FA9B
	internal PurchaseOfferRequestCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.PurchaseOfferRequestCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003826 RID: 14374 RVA: 0x000518B7 File Offset: 0x0004FAB7
	internal static HandleRef getCPtr(PurchaseOfferRequestCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003827 RID: 14375 RVA: 0x000518CE File Offset: 0x0004FACE
	internal static HandleRef swigRelease(PurchaseOfferRequestCompleteDelegateWrapper obj)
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

	// Token: 0x06003828 RID: 14376 RVA: 0x00051908 File Offset: 0x0004FB08
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_PurchaseOfferRequestCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003829 RID: 14377 RVA: 0x00051988 File Offset: 0x0004FB88
	public PurchaseOfferRequestCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_PurchaseOfferRequestCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600382A RID: 14378 RVA: 0x000519A9 File Offset: 0x0004FBA9
	private void SwigDirectorConnect()
	{
		PurchaseOfferRequestCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", PurchaseOfferRequestCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new PurchaseOfferRequestCompleteDelegateWrapper.SwigDelegatePurchaseOfferRequestCompleteDelegateWrapper_0(PurchaseOfferRequestCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.PurchaseOfferRequestCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600382B RID: 14379 RVA: 0x000519E8 File Offset: 0x0004FBE8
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(PurchaseOfferRequestCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600382C RID: 14380 RVA: 0x00051AB5 File Offset: 0x0004FCB5
	[MonoPInvokeCallback(typeof(PurchaseOfferRequestCompleteDelegateWrapper.SwigDelegatePurchaseOfferRequestCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		PurchaseOfferRequestCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000487 RID: 1159
	private HandleRef swigCPtr;

	// Token: 0x04000488 RID: 1160
	protected static PurchaseOfferRequestCompleteDelegateWrapper selfInstance;

	// Token: 0x04000489 RID: 1161
	private PurchaseOfferRequestCompleteDelegateWrapper.SwigDelegatePurchaseOfferRequestCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400048A RID: 1162
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003AA RID: 938
	// (Invoke) Token: 0x06004807 RID: 18439
	public delegate void SwigDelegatePurchaseOfferRequestCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
