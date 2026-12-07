using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000030 RID: 48
public class ClientGetPermissionsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000296 RID: 662 RVA: 0x0000969C File Offset: 0x0000789C
	internal ClientGetPermissionsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ClientGetPermissionsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000297 RID: 663 RVA: 0x000096B8 File Offset: 0x000078B8
	internal static HandleRef getCPtr(ClientGetPermissionsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000298 RID: 664 RVA: 0x000096CF File Offset: 0x000078CF
	internal static HandleRef swigRelease(ClientGetPermissionsCompleteDelegateWrapper obj)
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

	// Token: 0x06000299 RID: 665 RVA: 0x00009708 File Offset: 0x00007908
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ClientGetPermissionsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600029A RID: 666 RVA: 0x00009788 File Offset: 0x00007988
	public ClientGetPermissionsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ClientGetPermissionsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600029B RID: 667 RVA: 0x000097A9 File Offset: 0x000079A9
	private void SwigDirectorConnect()
	{
		ClientGetPermissionsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ClientGetPermissionsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ClientGetPermissionsCompleteDelegateWrapper.SwigDelegateClientGetPermissionsCompleteDelegateWrapper_0(ClientGetPermissionsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ClientGetPermissionsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600029C RID: 668 RVA: 0x000097E8 File Offset: 0x000079E8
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ClientGetPermissionsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600029D RID: 669 RVA: 0x000098B5 File Offset: 0x00007AB5
	[MonoPInvokeCallback(typeof(ClientGetPermissionsCompleteDelegateWrapper.SwigDelegateClientGetPermissionsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ClientGetPermissionsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000072 RID: 114
	private HandleRef swigCPtr;

	// Token: 0x04000073 RID: 115
	protected static ClientGetPermissionsCompleteDelegateWrapper selfInstance;

	// Token: 0x04000074 RID: 116
	private ClientGetPermissionsCompleteDelegateWrapper.SwigDelegateClientGetPermissionsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000075 RID: 117
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200030A RID: 778
	// (Invoke) Token: 0x06004526 RID: 17702
	public delegate void SwigDelegateClientGetPermissionsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
