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
	/// DialogCondition, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface IDialogCondition :
		IAbstractDialogCondition
	{
		/// <remarks>
		/// Assembly: 'MathEntityAssembly' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// Default: { FunctionCalls: null, Instructions: null } in PVZGW3.<br/>
		/// </remarks>
		IMathEntityAssembly Assembly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConditionInputs: 'AbstractDialogConditionInput[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IAbstractDialogConditionInput?> ConditionInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputHashIndex: 'Int32[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<int> InputHashIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
