using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000021 RID: 33
public class BulkGetPlayersCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060001FF RID: 511 RVA: 0x00007744 File Offset: 0x00005944
	internal BulkGetPlayersCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.BulkGetPlayersCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000200 RID: 512 RVA: 0x00007760 File Offset: 0x00005960
	internal static HandleRef getCPtr(BulkGetPlayersCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000201 RID: 513 RVA: 0x00007777 File Offset: 0x00005977
	internal static HandleRef swigRelease(BulkGetPlayersCompleteDelegateWrapper obj)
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

	// Token: 0x06000202 RID: 514 RVA: 0x000077B0 File Offset: 0x000059B0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_BulkGetPlayersCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000203 RID: 515 RVA: 0x00007830 File Offset: 0x00005A30
	public BulkGetPlayersCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_BulkGetPlayersCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000204 RID: 516 RVA: 0x00007851 File Offset: 0x00005A51
	private void SwigDirectorConnect()
	{
		BulkGetPlayersCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", BulkGetPlayersCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new BulkGetPlayersCompleteDelegateWrapper.SwigDelegateBulkGetPlayersCompleteDelegateWrapper_0(BulkGetPlayersCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.BulkGetPlayersCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000205 RID: 517 RVA: 0x00007890 File Offset: 0x00005A90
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(BulkGetPlayersCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000206 RID: 518 RVA: 0x0000795D File Offset: 0x00005B5D
	[MonoPInvokeCallback(typeof(BulkGetPlayersCompleteDelegateWrapper.SwigDelegateBulkGetPlayersCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		BulkGetPlayersCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400004E RID: 78
	private HandleRef swigCPtr;

	// Token: 0x0400004F RID: 79
	protected static BulkGetPlayersCompleteDelegateWrapper selfInstance;

	// Token: 0x04000050 RID: 80
	private BulkGetPlayersCompleteDelegateWrapper.SwigDelegateBulkGetPlayersCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000051 RID: 81
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000304 RID: 772
	// (Invoke) Token: 0x0600450E RID: 17678
	public delegate void SwigDelegateBulkGetPlayersCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
