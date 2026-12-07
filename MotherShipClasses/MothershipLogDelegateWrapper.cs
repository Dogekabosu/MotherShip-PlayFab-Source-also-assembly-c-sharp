using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020001A5 RID: 421
public class MothershipLogDelegateWrapper : IDisposable
{
	// Token: 0x0600310A RID: 12554 RVA: 0x00040A54 File Offset: 0x0003EC54
	internal MothershipLogDelegateWrapper(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600310B RID: 12555 RVA: 0x00040A70 File Offset: 0x0003EC70
	internal static HandleRef getCPtr(MothershipLogDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600310C RID: 12556 RVA: 0x00040A87 File Offset: 0x0003EC87
	internal static HandleRef swigRelease(MothershipLogDelegateWrapper obj)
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

	// Token: 0x0600310D RID: 12557 RVA: 0x00040AC0 File Offset: 0x0003ECC0
	~MothershipLogDelegateWrapper()
	{
		this.Dispose(false);
	}

	// Token: 0x0600310E RID: 12558 RVA: 0x00040AF0 File Offset: 0x0003ECF0
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600310F RID: 12559 RVA: 0x00040B00 File Offset: 0x0003ED00
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipLogDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06003110 RID: 12560 RVA: 0x00040B78 File Offset: 0x0003ED78
	public virtual void OnLogCallback(MothershipLogLevel level, string message)
	{
		MothershipApiPINVOKE.MothershipLogDelegateWrapper_OnLogCallback(this.swigCPtr, (int)level, message);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003111 RID: 12561 RVA: 0x00040B94 File Offset: 0x0003ED94
	public MothershipLogDelegateWrapper() : this(MothershipApiPINVOKE.new_MothershipLogDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003112 RID: 12562 RVA: 0x00040BB5 File Offset: 0x0003EDB5
	private void SwigDirectorConnect()
	{
		MothershipLogDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnLogCallback", MothershipLogDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new MothershipLogDelegateWrapper.SwigDelegateMothershipLogDelegateWrapper_0(MothershipLogDelegateWrapper.SwigDirectorMethodOnLogCallback);
		}
		MothershipApiPINVOKE.MothershipLogDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003113 RID: 12563 RVA: 0x00040BF4 File Offset: 0x0003EDF4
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(MothershipLogDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003114 RID: 12564 RVA: 0x00040CC1 File Offset: 0x0003EEC1
	[MonoPInvokeCallback(typeof(MothershipLogDelegateWrapper.SwigDelegateMothershipLogDelegateWrapper_0))]
	private static void SwigDirectorMethodOnLogCallback(int level, string message)
	{
		MothershipLogDelegateWrapper.selfInstance.OnLogCallback((MothershipLogLevel)level, message);
	}

	// Token: 0x040003BD RID: 957
	private HandleRef swigCPtr;

	// Token: 0x040003BE RID: 958
	protected static MothershipLogDelegateWrapper selfInstance;

	// Token: 0x040003BF RID: 959
	protected bool swigCMemOwn;

	// Token: 0x040003C0 RID: 960
	private MothershipLogDelegateWrapper.SwigDelegateMothershipLogDelegateWrapper_0 swigDelegate0;

	// Token: 0x040003C1 RID: 961
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipLogLevel),
		typeof(string)
	};

	// Token: 0x0200038F RID: 911
	// (Invoke) Token: 0x0600477F RID: 18303
	public delegate void SwigDelegateMothershipLogDelegateWrapper_0(int level, string message);
}
