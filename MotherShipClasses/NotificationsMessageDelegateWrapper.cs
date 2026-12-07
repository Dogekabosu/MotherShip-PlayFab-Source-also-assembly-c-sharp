using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020001D5 RID: 469
public class NotificationsMessageDelegateWrapper : MothershipWebSocketMessageDelegateWrapper
{
	// Token: 0x060034AE RID: 13486 RVA: 0x000493C7 File Offset: 0x000475C7
	internal NotificationsMessageDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.NotificationsMessageDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060034AF RID: 13487 RVA: 0x000493E3 File Offset: 0x000475E3
	internal static HandleRef getCPtr(NotificationsMessageDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060034B0 RID: 13488 RVA: 0x000493FA File Offset: 0x000475FA
	internal static HandleRef swigRelease(NotificationsMessageDelegateWrapper obj)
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

	// Token: 0x060034B1 RID: 13489 RVA: 0x00049434 File Offset: 0x00047634
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_NotificationsMessageDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060034B2 RID: 13490 RVA: 0x000494B4 File Offset: 0x000476B4
	public NotificationsMessageDelegateWrapper() : this(MothershipApiPINVOKE.new_NotificationsMessageDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060034B3 RID: 13491 RVA: 0x000494D8 File Offset: 0x000476D8
	private void SwigDirectorConnect()
	{
		NotificationsMessageDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnOpenCallback", NotificationsMessageDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new NotificationsMessageDelegateWrapper.SwigDelegateNotificationsMessageDelegateWrapper_0(NotificationsMessageDelegateWrapper.SwigDirectorMethodOnOpenCallback);
		}
		if (this.SwigDerivedClassHasMethod("OnMessageCallback", NotificationsMessageDelegateWrapper.swigMethodTypes1))
		{
			this.swigDelegate1 = new NotificationsMessageDelegateWrapper.SwigDelegateNotificationsMessageDelegateWrapper_1(NotificationsMessageDelegateWrapper.SwigDirectorMethodOnMessageCallback);
		}
		if (this.SwigDerivedClassHasMethod("OnCloseCallback", NotificationsMessageDelegateWrapper.swigMethodTypes2))
		{
			this.swigDelegate2 = new NotificationsMessageDelegateWrapper.SwigDelegateNotificationsMessageDelegateWrapper_2(NotificationsMessageDelegateWrapper.SwigDirectorMethodOnCloseCallback);
		}
		if (this.SwigDerivedClassHasMethod("OnErrorCallback", NotificationsMessageDelegateWrapper.swigMethodTypes3))
		{
			this.swigDelegate3 = new NotificationsMessageDelegateWrapper.SwigDelegateNotificationsMessageDelegateWrapper_3(NotificationsMessageDelegateWrapper.SwigDirectorMethodOnErrorCallback);
		}
		MothershipApiPINVOKE.NotificationsMessageDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0, this.swigDelegate1, this.swigDelegate2, this.swigDelegate3);
	}

	// Token: 0x060034B4 RID: 13492 RVA: 0x000495A0 File Offset: 0x000477A0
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(NotificationsMessageDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060034B5 RID: 13493 RVA: 0x0004966D File Offset: 0x0004786D
	[MonoPInvokeCallback(typeof(NotificationsMessageDelegateWrapper.SwigDelegateNotificationsMessageDelegateWrapper_0))]
	private static void SwigDirectorMethodOnOpenCallback(IntPtr userData)
	{
		NotificationsMessageDelegateWrapper.selfInstance.OnOpenCallback(userData);
	}

	// Token: 0x060034B6 RID: 13494 RVA: 0x0004967A File Offset: 0x0004787A
	[MonoPInvokeCallback(typeof(NotificationsMessageDelegateWrapper.SwigDelegateNotificationsMessageDelegateWrapper_1))]
	private static void SwigDirectorMethodOnMessageCallback(IntPtr message, IntPtr userData)
	{
		NotificationsMessageDelegateWrapper.selfInstance.OnMessageCallback(new MothershipWebSocketMessage(message, false), userData);
	}

	// Token: 0x060034B7 RID: 13495 RVA: 0x0004968E File Offset: 0x0004788E
	[MonoPInvokeCallback(typeof(NotificationsMessageDelegateWrapper.SwigDelegateNotificationsMessageDelegateWrapper_2))]
	private static void SwigDirectorMethodOnCloseCallback(IntPtr userData)
	{
		NotificationsMessageDelegateWrapper.selfInstance.OnCloseCallback(userData);
	}

	// Token: 0x060034B8 RID: 13496 RVA: 0x0004969B File Offset: 0x0004789B
	[MonoPInvokeCallback(typeof(NotificationsMessageDelegateWrapper.SwigDelegateNotificationsMessageDelegateWrapper_3))]
	private static void SwigDirectorMethodOnErrorCallback(IntPtr userData)
	{
		NotificationsMessageDelegateWrapper.selfInstance.OnErrorCallback(userData);
	}

	// Token: 0x0400042A RID: 1066
	private HandleRef swigCPtr;

	// Token: 0x0400042B RID: 1067
	protected static NotificationsMessageDelegateWrapper selfInstance;

	// Token: 0x0400042C RID: 1068
	private NotificationsMessageDelegateWrapper.SwigDelegateNotificationsMessageDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400042D RID: 1069
	private NotificationsMessageDelegateWrapper.SwigDelegateNotificationsMessageDelegateWrapper_1 swigDelegate1;

	// Token: 0x0400042E RID: 1070
	private NotificationsMessageDelegateWrapper.SwigDelegateNotificationsMessageDelegateWrapper_2 swigDelegate2;

	// Token: 0x0400042F RID: 1071
	private NotificationsMessageDelegateWrapper.SwigDelegateNotificationsMessageDelegateWrapper_3 swigDelegate3;

	// Token: 0x04000430 RID: 1072
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(IntPtr)
	};

	// Token: 0x04000431 RID: 1073
	private static Type[] swigMethodTypes1 = new Type[]
	{
		typeof(MothershipWebSocketMessage),
		typeof(IntPtr)
	};

	// Token: 0x04000432 RID: 1074
	private static Type[] swigMethodTypes2 = new Type[]
	{
		typeof(IntPtr)
	};

	// Token: 0x04000433 RID: 1075
	private static Type[] swigMethodTypes3 = new Type[]
	{
		typeof(IntPtr)
	};

	// Token: 0x02000398 RID: 920
	// (Invoke) Token: 0x060047A5 RID: 18341
	public delegate void SwigDelegateNotificationsMessageDelegateWrapper_0(IntPtr userData);

	// Token: 0x02000399 RID: 921
	// (Invoke) Token: 0x060047A9 RID: 18345
	public delegate void SwigDelegateNotificationsMessageDelegateWrapper_1(IntPtr message, IntPtr userData);

	// Token: 0x0200039A RID: 922
	// (Invoke) Token: 0x060047AD RID: 18349
	public delegate void SwigDelegateNotificationsMessageDelegateWrapper_2(IntPtr userData);

	// Token: 0x0200039B RID: 923
	// (Invoke) Token: 0x060047B1 RID: 18353
	public delegate void SwigDelegateNotificationsMessageDelegateWrapper_3(IntPtr userData);
}
