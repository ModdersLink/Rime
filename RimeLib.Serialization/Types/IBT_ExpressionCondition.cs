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
	/// BT_ExpressionCondition, declared in Beyond, Morrison, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison, PVZGW3.<br/>
	/// </remarks>
	public interface IBT_ExpressionCondition :
		IBTEvalFunc
	{
		/// <summary>
		/// The type of BT_ExpressionCondition.Condition, which differs between games.
		/// </summary>
		/// <remarks>
		/// BTConditionDelegate: 'BTConditionDelegate' from Beyond, Morrison.<br/>
		/// IFunctionDelegateRef: 'FunctionDelegateRef' from PVZGW3.<br/>
		/// </remarks>
		public union ConditionUnion(BTConditionDelegate, IFunctionDelegateRef);

		/// <remarks>
		/// Condition: 'BTConditionDelegate' in Beyond, Morrison, 'FunctionDelegateRef' in PVZGW3.<br/>
		/// Flags: none in Beyond, Morrison, PVZGW3.<br/>
		/// Default: { TypeInfo: null } in PVZGW3.<br/>
		/// </remarks>
		ConditionUnion Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
