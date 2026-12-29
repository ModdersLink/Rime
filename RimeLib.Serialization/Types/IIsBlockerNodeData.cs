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
	/// IsBlockerNodeData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IIsBlockerNodeData :
		IFootballAttributeNodeData
	{
		/// <remarks>
		/// PlayerIndex: 'BTBlackboardVarBindingData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { VariableBindingData: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 } } in Madden25.<br/>
		/// </remarks>
		IBTBlackboardVarBindingData PlayerIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockerType: 'BlackboardBlockerType' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25.<br/>
		/// </remarks>
		BlackboardBlockerType BlockerType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
