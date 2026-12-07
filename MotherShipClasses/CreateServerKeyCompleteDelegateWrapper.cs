using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000062 RID: 98
public class CreateServerKeyCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000511 RID: 1297 RVA: 0x00010AF0 File Offset: 0x0000ECF0
	internal CreateServerKeyCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateServerKeyCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000512 RID: 1298 RVA: 0x00010B0C File Offset: 0x0000ED0C
	internal static HandleRef getCPtr(CreateServerKeyCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000513 RID: 1299 RVA: 0x00010B23 File Offset: 0x0000ED23
	internal static HandleRef swigRelease(CreateServerKeyCompleteDelegateWrapper obj)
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

	// Token: 0x06000514 RID: 1300 RVA: 0x00010B5C File Offset: 0x0000ED5C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateServerKeyCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000515 RID: 1301 RVA: 0x00010BDC File Offset: 0x0000EDDC
	public CreateServerKeyCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateServerKeyCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000516 RID: 1302 RVA: 0x00010BFD File Offset: 0x0000EDFD
	private void SwigDirectorConnect()
	{
		CreateServerKeyCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateServerKeyCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateServerKeyCompleteDelegateWrapper.SwigDelegateCreateServerKeyCompleteDelegateWrapper_0(CreateServerKeyCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateServerKeyCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000517 RID: 1303 RVA: 0x00010C3C File Offset: 0x0000EE3C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateServerKeyCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000518 RID: 1304 RVA: 0x00010D09 File Offset: 0x0000EF09
	[MonoPInvokeCallback(typeof(CreateServerKeyCompleteDelegateWrapper.SwigDelegateCreateServerKeyCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateServerKeyCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040000FB RID: 251
	private HandleRef swigCPtr;

	// Token: 0x040000FC RID: 252
	protected static CreateServerKeyCompleteDelegateWrapper selfInstance;

	// Token: 0x040000FD RID: 253
	private CreateServerKeyCompleteDelegateWrapper.SwigDelegateCreateServerKeyCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040000FE RID: 254
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200031D RID: 797
	// (Invoke) Token: 0x06004574 RID: 17780
	public delegate void SwigDelegateCreateServerKeyCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
