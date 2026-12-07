using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000219 RID: 537
public class ServerConsumeConsumableCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060039B6 RID: 14774 RVA: 0x000564A0 File Offset: 0x000546A0
	internal ServerConsumeConsumableCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ServerConsumeConsumableCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060039B7 RID: 14775 RVA: 0x000564BC File Offset: 0x000546BC
	internal static HandleRef getCPtr(ServerConsumeConsumableCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060039B8 RID: 14776 RVA: 0x000564D3 File Offset: 0x000546D3
	internal static HandleRef swigRelease(ServerConsumeConsumableCompleteDelegateWrapper obj)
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

	// Token: 0x060039B9 RID: 14777 RVA: 0x0005650C File Offset: 0x0005470C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ServerConsumeConsumableCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060039BA RID: 14778 RVA: 0x0005658C File Offset: 0x0005478C
	public ServerConsumeConsumableCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ServerConsumeConsumableCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060039BB RID: 14779 RVA: 0x000565AD File Offset: 0x000547AD
	private void SwigDirectorConnect()
	{
		ServerConsumeConsumableCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ServerConsumeConsumableCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ServerConsumeConsumableCompleteDelegateWrapper.SwigDelegateServerConsumeConsumableCompleteDelegateWrapper_0(ServerConsumeConsumableCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ServerConsumeConsumableCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060039BC RID: 14780 RVA: 0x000565EC File Offset: 0x000547EC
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ServerConsumeConsumableCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060039BD RID: 14781 RVA: 0x000566B9 File Offset: 0x000548B9
	[MonoPInvokeCallback(typeof(ServerConsumeConsumableCompleteDelegateWrapper.SwigDelegateServerConsumeConsumableCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ServerConsumeConsumableCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040004D0 RID: 1232
	private HandleRef swigCPtr;

	// Token: 0x040004D1 RID: 1233
	protected static ServerConsumeConsumableCompleteDelegateWrapper selfInstance;

	// Token: 0x040004D2 RID: 1234
	private ServerConsumeConsumableCompleteDelegateWrapper.SwigDelegateServerConsumeConsumableCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040004D3 RID: 1235
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003B7 RID: 951
	// (Invoke) Token: 0x0600483D RID: 18493
	public delegate void SwigDelegateServerConsumeConsumableCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
