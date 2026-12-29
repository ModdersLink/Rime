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
	/// ATSchematicsFunctionConditionNode, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Morrison, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IATSchematicsFunctionConditionNode :
		IATConditionNode
	{
		/// <summary>
		/// The type of ATSchematicsFunctionConditionNode.ConditionDelegate, which differs between games.
		/// </summary>
		/// <remarks>
		/// ATConditionDelegate: 'ATConditionDelegate' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Morrison, Talladega.<br/>
		/// IFunctionDelegateRef: 'FunctionDelegateRef' from Roboto.<br/>
		/// </remarks>
		public union ConditionDelegateUnion(ATConditionDelegate, IFunctionDelegateRef);

		/// <remarks>
		/// ConditionDelegate: 'ATConditionDelegate' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Morrison, Talladega, 'FunctionDelegateRef' in Roboto.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Morrison, Roboto, Talladega.<br/>
		/// Default: { TypeInfo: null } in Roboto.<br/>
		/// </remarks>
		ConditionDelegateUnion ConditionDelegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
