using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200002F RID: 47
public class ClientGetMySubscriptionCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600028D RID: 653 RVA: 0x00009418 File Offset: 0x00007618
	internal ClientGetMySubscriptionCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ClientGetMySubscriptionCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600028E RID: 654 RVA: 0x00009434 File Offset: 0x00007634
	internal static HandleRef getCPtr(ClientGetMySubscriptionCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600028F RID: 655 RVA: 0x0000944B File Offset: 0x0000764B
	internal static HandleRef swigRelease(ClientGetMySubscriptionCompleteDelegateWrapper obj)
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

	// Token: 0x06000290 RID: 656 RVA: 0x00009484 File Offset: 0x00007684
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ClientGetMySubscriptionCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000291 RID: 657 RVA: 0x00009504 File Offset: 0x00007704
	public ClientGetMySubscriptionCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ClientGetMySubscriptionCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000292 RID: 658 RVA: 0x00009525 File Offset: 0x00007725
	private void SwigDirectorConnect()
	{
		ClientGetMySubscriptionCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ClientGetMySubscriptionCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ClientGetMySubscriptionCompleteDelegateWrapper.SwigDelegateClientGetMySubscriptionCompleteDelegateWrapper_0(ClientGetMySubscriptionCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ClientGetMySubscriptionCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000293 RID: 659 RVA: 0x00009564 File Offset: 0x00007764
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ClientGetMySubscriptionCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000294 RID: 660 RVA: 0x00009631 File Offset: 0x00007831
	[MonoPInvokeCallback(typeof(ClientGetMySubscriptionCompleteDelegateWrapper.SwigDelegateClientGetMySubscriptionCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ClientGetMySubscriptionCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400006E RID: 110
	private HandleRef swigCPtr;

	// Token: 0x0400006F RID: 111
	protected static ClientGetMySubscriptionCompleteDelegateWrapper selfInstance;

	// Token: 0x04000070 RID: 112
	private ClientGetMySubscriptionCompleteDelegateWrapper.SwigDelegateClientGetMySubscriptionCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000071 RID: 113
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000309 RID: 777
	// (Invoke) Token: 0x06004522 RID: 17698
	public delegate void SwigDelegateClientGetMySubscriptionCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
