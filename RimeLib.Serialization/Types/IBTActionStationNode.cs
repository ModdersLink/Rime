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
	/// BTActionStationNode, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// Default of BTNodeDataWithChildren.SingleChild: true in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBTActionStationNode :
		IBTNodeDataWithChildren
	{
		/// <remarks>
		/// ActionStationTypeFlagsMask: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 4294967295 in Glacier.<br/>
		/// </remarks>
		uint ActionStationTypeFlagsMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionStationPosition: 'BlackboardBoundVariable' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { BoundType: null, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableNameHash: 0, Offset: 0 } in Kingston.<br/>
		/// </remarks>
		IBlackboardBoundVariable ActionStationPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x97a92647: 'BlackboardBoundVariable' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { BoundType: null, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableNameHash: 0, Offset: 0 } in Kingston.<br/>
		/// </remarks>
		IBlackboardBoundVariable _field_0x97a92647
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
