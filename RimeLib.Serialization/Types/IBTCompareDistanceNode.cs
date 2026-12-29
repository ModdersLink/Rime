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
	/// BTCompareDistanceNode, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// Default of BTNodeDataWithChildren.SingleChild: true in Kingston.<br/>
	/// </remarks>
	public interface IBTCompareDistanceNode :
		IBTNodeDataWithChildren
	{
		/// <remarks>
		/// Distance: '_type_0x8598131b' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { Variable: { BoundType: null, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableNameHash: 0, Offset: 0 }, Value: 0.0 } in Kingston.<br/>
		/// </remarks>
		I_type_0x8598131b Distance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// From: 'BlackboardBoundVariable' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { BoundType: null, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableNameHash: 0, Offset: 0 } in Kingston.<br/>
		/// </remarks>
		IBlackboardBoundVariable From
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// To: 'BlackboardBoundVariable' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { BoundType: null, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableNameHash: 0, Offset: 0 } in Kingston.<br/>
		/// </remarks>
		IBlackboardBoundVariable To
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Comparison: 'NumericComparison' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		NumericComparison Comparison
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

		/// <remarks>
		/// IgnoreHeight: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool IgnoreHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
