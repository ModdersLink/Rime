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
	/// BTCompareEnumNode, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// Default of BTNodeDataWithChildren.SingleChild: true in Kingston.<br/>
	/// </remarks>
	public interface IBTCompareEnumNode :
		IBTNodeDataWithChildren
	{
		/// <remarks>
		/// Value: '_type_0xa7c9c0c7' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { Variable: { BoundType: null, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableNameHash: 0, Offset: 0 }, EnumName: null, Value: 0 } in Kingston.<br/>
		/// </remarks>
		I_type_0xa7c9c0c7 Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Variable: 'BlackboardBoundVariable' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { BoundType: null, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableNameHash: 0, Offset: 0 } in Kingston.<br/>
		/// </remarks>
		IBlackboardBoundVariable Variable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckContinously: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool CheckContinously
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
