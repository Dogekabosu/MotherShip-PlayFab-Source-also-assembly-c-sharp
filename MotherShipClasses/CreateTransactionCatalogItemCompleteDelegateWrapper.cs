using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000073 RID: 115
public class CreateTransactionCatalogItemCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060005BB RID: 1467 RVA: 0x00012C76 File Offset: 0x00010E76
	internal CreateTransactionCatalogItemCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateTransactionCatalogItemCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060005BC RID: 1468 RVA: 0x00012C92 File Offset: 0x00010E92
	internal static HandleRef getCPtr(CreateTransactionCatalogItemCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060005BD RID: 1469 RVA: 0x00012CA9 File Offset: 0x00010EA9
	internal static HandleRef swigRelease(CreateTransactionCatalogItemCompleteDelegateWrapper obj)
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

	// Token: 0x060005BE RID: 1470 RVA: 0x00012CE0 File Offset: 0x00010EE0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateTransactionCatalogItemCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060005BF RID: 1471 RVA: 0x00012D60 File Offset: 0x00010F60
	public CreateTransactionCatalogItemCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateTransactionCatalogItemCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060005C0 RID: 1472 RVA: 0x00012D81 File Offset: 0x00010F81
	private void SwigDirectorConnect()
	{
		CreateTransactionCatalogItemCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateTransactionCatalogItemCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateTransactionCatalogItemCompleteDelegateWrapper.SwigDelegateCreateTransactionCatalogItemCompleteDelegateWrapper_0(CreateTransactionCatalogItemCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateTransactionCatalogItemCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060005C1 RID: 1473 RVA: 0x00012DC0 File Offset: 0x00010FC0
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateTransactionCatalogItemCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060005C2 RID: 1474 RVA: 0x00012E8D File Offset: 0x0001108D
	[MonoPInvokeCallback(typeof(CreateTransactionCatalogItemCompleteDelegateWrapper.SwigDelegateCreateTransactionCatalogItemCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateTransactionCatalogItemCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400011E RID: 286
	private HandleRef swigCPtr;

	// Token: 0x0400011F RID: 287
	protected static CreateTransactionCatalogItemCompleteDelegateWrapper selfInstance;

	// Token: 0x04000120 RID: 288
	private CreateTransactionCatalogItemCompleteDelegateWrapper.SwigDelegateCreateTransactionCatalogItemCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000121 RID: 289
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000323 RID: 803
	// (Invoke) Token: 0x0600458C RID: 17804
	public delegate void SwigDelegateCreateTransactionCatalogItemCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
