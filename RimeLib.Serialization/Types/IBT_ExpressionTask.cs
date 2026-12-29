///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// BT_ExpressionTask, declared in Beyond, Morrison, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison, PVZGW3.<br/>
	/// </remarks>
	public interface IBT_ExpressionTask :
		IBTTaskFunc
	{
		/// <summary>
		/// The type of BT_ExpressionTask.Task, which differs between games.
		/// </summary>
		/// <remarks>
		/// BTTaskDelegate: 'BTTaskDelegate' from Beyond, Morrison.<br/>
		/// IFunctionDelegateRef: 'FunctionDelegateRef' from PVZGW3.<br/>
		/// </remarks>
		public union TaskUnion(BTTaskDelegate, IFunctionDelegateRef);

		/// <remarks>
		/// Task: 'BTTaskDelegate' in Beyond, Morrison, 'FunctionDelegateRef' in PVZGW3.<br/>
		/// Flags: none in Beyond, Morrison, PVZGW3.<br/>
		/// Default: { TypeInfo: null } in PVZGW3.<br/>
		/// </remarks>
		TaskUnion Task
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
