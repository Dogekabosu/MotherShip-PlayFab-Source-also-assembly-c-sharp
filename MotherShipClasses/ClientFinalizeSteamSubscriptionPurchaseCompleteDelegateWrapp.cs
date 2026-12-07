using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200002D RID: 45
public class ClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600027B RID: 635 RVA: 0x00008F10 File Offset: 0x00007110
	internal ClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600027C RID: 636 RVA: 0x00008F2C File Offset: 0x0000712C
	internal static HandleRef getCPtr(ClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600027D RID: 637 RVA: 0x00008F43 File Offset: 0x00007143
	internal static HandleRef swigRelease(ClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper obj)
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

	// Token: 0x0600027E RID: 638 RVA: 0x00008F7C File Offset: 0x0000717C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600027F RID: 639 RVA: 0x00008FFC File Offset: 0x000071FC
	public ClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000280 RID: 640 RVA: 0x0000901D File Offset: 0x0000721D
	private void SwigDirectorConnect()
	{
		ClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper.SwigDelegateClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper_0(ClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000281 RID: 641 RVA: 0x0000905C File Offset: 0x0000725C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000282 RID: 642 RVA: 0x00009129 File Offset: 0x00007329
	[MonoPInvokeCallback(typeof(ClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper.SwigDelegateClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000066 RID: 102
	private HandleRef swigCPtr;

	// Token: 0x04000067 RID: 103
	protected static ClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper selfInstance;

	// Token: 0x04000068 RID: 104
	private ClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper.SwigDelegateClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000069 RID: 105
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000307 RID: 775
	// (Invoke) Token: 0x0600451A RID: 17690
	public delegate void SwigDelegateClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
