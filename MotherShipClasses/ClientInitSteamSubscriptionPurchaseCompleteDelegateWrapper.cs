using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000033 RID: 51
public class ClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060002B0 RID: 688 RVA: 0x00009C3D File Offset: 0x00007E3D
	internal ClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060002B1 RID: 689 RVA: 0x00009C59 File Offset: 0x00007E59
	internal static HandleRef getCPtr(ClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060002B2 RID: 690 RVA: 0x00009C70 File Offset: 0x00007E70
	internal static HandleRef swigRelease(ClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper obj)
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

	// Token: 0x060002B3 RID: 691 RVA: 0x00009CA8 File Offset: 0x00007EA8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060002B4 RID: 692 RVA: 0x00009D28 File Offset: 0x00007F28
	public ClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060002B5 RID: 693 RVA: 0x00009D49 File Offset: 0x00007F49
	private void SwigDirectorConnect()
	{
		ClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper.SwigDelegateClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper_0(ClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060002B6 RID: 694 RVA: 0x00009D88 File Offset: 0x00007F88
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060002B7 RID: 695 RVA: 0x00009E55 File Offset: 0x00008055
	[MonoPInvokeCallback(typeof(ClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper.SwigDelegateClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000078 RID: 120
	private HandleRef swigCPtr;

	// Token: 0x04000079 RID: 121
	protected static ClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper selfInstance;

	// Token: 0x0400007A RID: 122
	private ClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper.SwigDelegateClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400007B RID: 123
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200030B RID: 779
	// (Invoke) Token: 0x0600452A RID: 17706
	public delegate void SwigDelegateClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
