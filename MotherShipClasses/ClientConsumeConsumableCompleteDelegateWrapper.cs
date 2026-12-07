using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200002C RID: 44
public class ClientConsumeConsumableCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000272 RID: 626 RVA: 0x00008C8C File Offset: 0x00006E8C
	internal ClientConsumeConsumableCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ClientConsumeConsumableCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000273 RID: 627 RVA: 0x00008CA8 File Offset: 0x00006EA8
	internal static HandleRef getCPtr(ClientConsumeConsumableCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000274 RID: 628 RVA: 0x00008CBF File Offset: 0x00006EBF
	internal static HandleRef swigRelease(ClientConsumeConsumableCompleteDelegateWrapper obj)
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

	// Token: 0x06000275 RID: 629 RVA: 0x00008CF8 File Offset: 0x00006EF8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ClientConsumeConsumableCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000276 RID: 630 RVA: 0x00008D78 File Offset: 0x00006F78
	public ClientConsumeConsumableCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ClientConsumeConsumableCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000277 RID: 631 RVA: 0x00008D99 File Offset: 0x00006F99
	private void SwigDirectorConnect()
	{
		ClientConsumeConsumableCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ClientConsumeConsumableCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ClientConsumeConsumableCompleteDelegateWrapper.SwigDelegateClientConsumeConsumableCompleteDelegateWrapper_0(ClientConsumeConsumableCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ClientConsumeConsumableCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000278 RID: 632 RVA: 0x00008DD8 File Offset: 0x00006FD8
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ClientConsumeConsumableCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000279 RID: 633 RVA: 0x00008EA5 File Offset: 0x000070A5
	[MonoPInvokeCallback(typeof(ClientConsumeConsumableCompleteDelegateWrapper.SwigDelegateClientConsumeConsumableCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ClientConsumeConsumableCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000062 RID: 98
	private HandleRef swigCPtr;

	// Token: 0x04000063 RID: 99
	protected static ClientConsumeConsumableCompleteDelegateWrapper selfInstance;

	// Token: 0x04000064 RID: 100
	private ClientConsumeConsumableCompleteDelegateWrapper.SwigDelegateClientConsumeConsumableCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000065 RID: 101
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000306 RID: 774
	// (Invoke) Token: 0x06004516 RID: 17686
	public delegate void SwigDelegateClientConsumeConsumableCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
