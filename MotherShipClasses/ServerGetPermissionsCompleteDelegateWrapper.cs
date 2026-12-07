using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000222 RID: 546
public class ServerGetPermissionsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06003A19 RID: 14873 RVA: 0x00057848 File Offset: 0x00055A48
	internal ServerGetPermissionsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ServerGetPermissionsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003A1A RID: 14874 RVA: 0x00057864 File Offset: 0x00055A64
	internal static HandleRef getCPtr(ServerGetPermissionsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003A1B RID: 14875 RVA: 0x0005787B File Offset: 0x00055A7B
	internal static HandleRef swigRelease(ServerGetPermissionsCompleteDelegateWrapper obj)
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

	// Token: 0x06003A1C RID: 14876 RVA: 0x000578B4 File Offset: 0x00055AB4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ServerGetPermissionsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003A1D RID: 14877 RVA: 0x00057934 File Offset: 0x00055B34
	public ServerGetPermissionsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ServerGetPermissionsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003A1E RID: 14878 RVA: 0x00057955 File Offset: 0x00055B55
	private void SwigDirectorConnect()
	{
		ServerGetPermissionsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ServerGetPermissionsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ServerGetPermissionsCompleteDelegateWrapper.SwigDelegateServerGetPermissionsCompleteDelegateWrapper_0(ServerGetPermissionsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ServerGetPermissionsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003A1F RID: 14879 RVA: 0x00057994 File Offset: 0x00055B94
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ServerGetPermissionsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003A20 RID: 14880 RVA: 0x00057A61 File Offset: 0x00055C61
	[MonoPInvokeCallback(typeof(ServerGetPermissionsCompleteDelegateWrapper.SwigDelegateServerGetPermissionsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ServerGetPermissionsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040004E5 RID: 1253
	private HandleRef swigCPtr;

	// Token: 0x040004E6 RID: 1254
	protected static ServerGetPermissionsCompleteDelegateWrapper selfInstance;

	// Token: 0x040004E7 RID: 1255
	private ServerGetPermissionsCompleteDelegateWrapper.SwigDelegateServerGetPermissionsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040004E8 RID: 1256
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003BB RID: 955
	// (Invoke) Token: 0x0600484D RID: 18509
	public delegate void SwigDelegateServerGetPermissionsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
