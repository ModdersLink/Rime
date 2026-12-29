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
	/// BTCompareEntityNode, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// Default of BTNodeDataWithChildren.SingleChild: true in Kingston.<br/>
	/// </remarks>
	public interface IBTCompareEntityNode :
		IBTNodeDataWithChildren
	{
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
		/// Value: 'BlackboardBoundVariable' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { BoundType: null, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableNameHash: 0, Offset: 0 } in Kingston.<br/>
		/// </remarks>
		IBlackboardBoundVariable Value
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
