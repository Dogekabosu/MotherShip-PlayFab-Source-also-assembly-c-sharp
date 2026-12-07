using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020002BA RID: 698
public class UpdateUserDataMetadataCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06004230 RID: 16944 RVA: 0x0006DBA4 File Offset: 0x0006BDA4
	internal UpdateUserDataMetadataCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateUserDataMetadataCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004231 RID: 16945 RVA: 0x0006DBC0 File Offset: 0x0006BDC0
	internal static HandleRef getCPtr(UpdateUserDataMetadataCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004232 RID: 16946 RVA: 0x0006DBD7 File Offset: 0x0006BDD7
	internal static HandleRef swigRelease(UpdateUserDataMetadataCompleteDelegateWrapper obj)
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

	// Token: 0x06004233 RID: 16947 RVA: 0x0006DC10 File Offset: 0x0006BE10
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateUserDataMetadataCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004234 RID: 16948 RVA: 0x0006DC90 File Offset: 0x0006BE90
	public UpdateUserDataMetadataCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_UpdateUserDataMetadataCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06004235 RID: 16949 RVA: 0x0006DCB1 File Offset: 0x0006BEB1
	private void SwigDirectorConnect()
	{
		UpdateUserDataMetadataCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UpdateUserDataMetadataCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UpdateUserDataMetadataCompleteDelegateWrapper.SwigDelegateUpdateUserDataMetadataCompleteDelegateWrapper_0(UpdateUserDataMetadataCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UpdateUserDataMetadataCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06004236 RID: 16950 RVA: 0x0006DCF0 File Offset: 0x0006BEF0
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UpdateUserDataMetadataCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06004237 RID: 16951 RVA: 0x0006DDBD File Offset: 0x0006BFBD
	[MonoPInvokeCallback(typeof(UpdateUserDataMetadataCompleteDelegateWrapper.SwigDelegateUpdateUserDataMetadataCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UpdateUserDataMetadataCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000603 RID: 1539
	private HandleRef swigCPtr;

	// Token: 0x04000604 RID: 1540
	protected static UpdateUserDataMetadataCompleteDelegateWrapper selfInstance;

	// Token: 0x04000605 RID: 1541
	private UpdateUserDataMetadataCompleteDelegateWrapper.SwigDelegateUpdateUserDataMetadataCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000606 RID: 1542
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003EE RID: 1006
	// (Invoke) Token: 0x06004935 RID: 18741
	public delegate void SwigDelegateUpdateUserDataMetadataCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
