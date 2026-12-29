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
	/// ExecuteOperationSetConditional, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IExecuteOperationSetConditional :
		ITransactionlessOperation
	{
		/// <remarks>
		/// OperationSet: 'OperationSet' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IOperationSet? OperationSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BooleanRules: 'ExistenceRuleSet' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IExistenceRuleSet? BooleanRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
