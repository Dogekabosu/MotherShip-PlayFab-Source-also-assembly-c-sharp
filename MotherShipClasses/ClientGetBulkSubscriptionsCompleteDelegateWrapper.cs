using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200002E RID: 46
public class ClientGetBulkSubscriptionsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000284 RID: 644 RVA: 0x00009194 File Offset: 0x00007394
	internal ClientGetBulkSubscriptionsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ClientGetBulkSubscriptionsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000285 RID: 645 RVA: 0x000091B0 File Offset: 0x000073B0
	internal static HandleRef getCPtr(ClientGetBulkSubscriptionsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000286 RID: 646 RVA: 0x000091C7 File Offset: 0x000073C7
	internal static HandleRef swigRelease(ClientGetBulkSubscriptionsCompleteDelegateWrapper obj)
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

	// Token: 0x06000287 RID: 647 RVA: 0x00009200 File Offset: 0x00007400
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ClientGetBulkSubscriptionsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000288 RID: 648 RVA: 0x00009280 File Offset: 0x00007480
	public ClientGetBulkSubscriptionsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ClientGetBulkSubscriptionsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000289 RID: 649 RVA: 0x000092A1 File Offset: 0x000074A1
	private void SwigDirectorConnect()
	{
		ClientGetBulkSubscriptionsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ClientGetBulkSubscriptionsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ClientGetBulkSubscriptionsCompleteDelegateWrapper.SwigDelegateClientGetBulkSubscriptionsCompleteDelegateWrapper_0(ClientGetBulkSubscriptionsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ClientGetBulkSubscriptionsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600028A RID: 650 RVA: 0x000092E0 File Offset: 0x000074E0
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ClientGetBulkSubscriptionsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600028B RID: 651 RVA: 0x000093AD File Offset: 0x000075AD
	[MonoPInvokeCallback(typeof(ClientGetBulkSubscriptionsCompleteDelegateWrapper.SwigDelegateClientGetBulkSubscriptionsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ClientGetBulkSubscriptionsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400006A RID: 106
	private HandleRef swigCPtr;

	// Token: 0x0400006B RID: 107
	protected static ClientGetBulkSubscriptionsCompleteDelegateWrapper selfInstance;

	// Token: 0x0400006C RID: 108
	private ClientGetBulkSubscriptionsCompleteDelegateWrapper.SwigDelegateClientGetBulkSubscriptionsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400006D RID: 109
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000308 RID: 776
	// (Invoke) Token: 0x0600451E RID: 17694
	public delegate void SwigDelegateClientGetBulkSubscriptionsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
