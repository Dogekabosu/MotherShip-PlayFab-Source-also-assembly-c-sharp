using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000288 RID: 648
public class UpdateGameSessionCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06004016 RID: 16406 RVA: 0x000673BC File Offset: 0x000655BC
	internal UpdateGameSessionCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateGameSessionCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004017 RID: 16407 RVA: 0x000673D8 File Offset: 0x000655D8
	internal static HandleRef getCPtr(UpdateGameSessionCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004018 RID: 16408 RVA: 0x000673EF File Offset: 0x000655EF
	internal static HandleRef swigRelease(UpdateGameSessionCompleteServerDelegateWrapper obj)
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

	// Token: 0x06004019 RID: 16409 RVA: 0x00067428 File Offset: 0x00065628
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateGameSessionCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600401A RID: 16410 RVA: 0x000674A8 File Offset: 0x000656A8
	public UpdateGameSessionCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_UpdateGameSessionCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600401B RID: 16411 RVA: 0x000674C9 File Offset: 0x000656C9
	private void SwigDirectorConnect()
	{
		UpdateGameSessionCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UpdateGameSessionCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UpdateGameSessionCompleteServerDelegateWrapper.SwigDelegateUpdateGameSessionCompleteServerDelegateWrapper_0(UpdateGameSessionCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UpdateGameSessionCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600401C RID: 16412 RVA: 0x00067508 File Offset: 0x00065708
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UpdateGameSessionCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600401D RID: 16413 RVA: 0x000675D5 File Offset: 0x000657D5
	[MonoPInvokeCallback(typeof(UpdateGameSessionCompleteServerDelegateWrapper.SwigDelegateUpdateGameSessionCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UpdateGameSessionCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400059E RID: 1438
	private HandleRef swigCPtr;

	// Token: 0x0400059F RID: 1439
	protected static UpdateGameSessionCompleteServerDelegateWrapper selfInstance;

	// Token: 0x040005A0 RID: 1440
	private UpdateGameSessionCompleteServerDelegateWrapper.SwigDelegateUpdateGameSessionCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x040005A1 RID: 1441
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003DD RID: 989
	// (Invoke) Token: 0x060048F1 RID: 18673
	public delegate void SwigDelegateUpdateGameSessionCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
