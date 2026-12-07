using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200005F RID: 95
public class CreateReportCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060004F1 RID: 1265 RVA: 0x000104DB File Offset: 0x0000E6DB
	internal CreateReportCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateReportCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060004F2 RID: 1266 RVA: 0x000104F7 File Offset: 0x0000E6F7
	internal static HandleRef getCPtr(CreateReportCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060004F3 RID: 1267 RVA: 0x0001050E File Offset: 0x0000E70E
	internal static HandleRef swigRelease(CreateReportCompleteDelegateWrapper obj)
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

	// Token: 0x060004F4 RID: 1268 RVA: 0x00010548 File Offset: 0x0000E748
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateReportCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060004F5 RID: 1269 RVA: 0x000105C8 File Offset: 0x0000E7C8
	public CreateReportCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateReportCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060004F6 RID: 1270 RVA: 0x000105E9 File Offset: 0x0000E7E9
	private void SwigDirectorConnect()
	{
		CreateReportCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateReportCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateReportCompleteDelegateWrapper.SwigDelegateCreateReportCompleteDelegateWrapper_0(CreateReportCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateReportCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060004F7 RID: 1271 RVA: 0x00010628 File Offset: 0x0000E828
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateReportCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060004F8 RID: 1272 RVA: 0x000106F5 File Offset: 0x0000E8F5
	[MonoPInvokeCallback(typeof(CreateReportCompleteDelegateWrapper.SwigDelegateCreateReportCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateReportCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040000F5 RID: 245
	private HandleRef swigCPtr;

	// Token: 0x040000F6 RID: 246
	protected static CreateReportCompleteDelegateWrapper selfInstance;

	// Token: 0x040000F7 RID: 247
	private CreateReportCompleteDelegateWrapper.SwigDelegateCreateReportCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040000F8 RID: 248
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200031C RID: 796
	// (Invoke) Token: 0x06004570 RID: 17776
	public delegate void SwigDelegateCreateReportCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
