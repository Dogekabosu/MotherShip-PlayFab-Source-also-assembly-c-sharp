using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020001BC RID: 444
public class MothershipSendHTTPRequestDelegateWrapper : IDisposable
{
	// Token: 0x06003299 RID: 12953 RVA: 0x000445BC File Offset: 0x000427BC
	internal MothershipSendHTTPRequestDelegateWrapper(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600329A RID: 12954 RVA: 0x000445D8 File Offset: 0x000427D8
	internal static HandleRef getCPtr(MothershipSendHTTPRequestDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600329B RID: 12955 RVA: 0x000445EF File Offset: 0x000427EF
	internal static HandleRef swigRelease(MothershipSendHTTPRequestDelegateWrapper obj)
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

	// Token: 0x0600329C RID: 12956 RVA: 0x00044628 File Offset: 0x00042828
	~MothershipSendHTTPRequestDelegateWrapper()
	{
		this.Dispose(false);
	}

	// Token: 0x0600329D RID: 12957 RVA: 0x00044658 File Offset: 0x00042858
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600329E RID: 12958 RVA: 0x00044668 File Offset: 0x00042868
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipSendHTTPRequestDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x0600329F RID: 12959 RVA: 0x000446E0 File Offset: 0x000428E0
	public virtual bool SendRequest(MothershipHTTPRequest request)
	{
		bool result = MothershipApiPINVOKE.MothershipSendHTTPRequestDelegateWrapper_SendRequest(this.swigCPtr, MothershipHTTPRequest.getCPtr(request));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032A0 RID: 12960 RVA: 0x00044700 File Offset: 0x00042900
	public MothershipSendHTTPRequestDelegateWrapper() : this(MothershipApiPINVOKE.new_MothershipSendHTTPRequestDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060032A1 RID: 12961 RVA: 0x00044721 File Offset: 0x00042921
	private void SwigDirectorConnect()
	{
		MothershipSendHTTPRequestDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("SendRequest", MothershipSendHTTPRequestDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new MothershipSendHTTPRequestDelegateWrapper.SwigDelegateMothershipSendHTTPRequestDelegateWrapper_0(MothershipSendHTTPRequestDelegateWrapper.SwigDirectorMethodSendRequest);
		}
		MothershipApiPINVOKE.MothershipSendHTTPRequestDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060032A2 RID: 12962 RVA: 0x00044760 File Offset: 0x00042960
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(MothershipSendHTTPRequestDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060032A3 RID: 12963 RVA: 0x0004482D File Offset: 0x00042A2D
	[MonoPInvokeCallback(typeof(MothershipSendHTTPRequestDelegateWrapper.SwigDelegateMothershipSendHTTPRequestDelegateWrapper_0))]
	private static bool SwigDirectorMethodSendRequest(IntPtr request)
	{
		return MothershipSendHTTPRequestDelegateWrapper.selfInstance.SendRequest(new MothershipHTTPRequest(request, false));
	}

	// Token: 0x040003F7 RID: 1015
	private HandleRef swigCPtr;

	// Token: 0x040003F8 RID: 1016
	protected static MothershipSendHTTPRequestDelegateWrapper selfInstance;

	// Token: 0x040003F9 RID: 1017
	protected bool swigCMemOwn;

	// Token: 0x040003FA RID: 1018
	private MothershipSendHTTPRequestDelegateWrapper.SwigDelegateMothershipSendHTTPRequestDelegateWrapper_0 swigDelegate0;

	// Token: 0x040003FB RID: 1019
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipHTTPRequest)
	};

	// Token: 0x02000393 RID: 915
	// (Invoke) Token: 0x0600478D RID: 18317
	public delegate bool SwigDelegateMothershipSendHTTPRequestDelegateWrapper_0(IntPtr request);
}
