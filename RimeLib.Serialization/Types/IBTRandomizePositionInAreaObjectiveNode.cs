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
	/// BTRandomizePositionInAreaObjectiveNode, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBTRandomizePositionInAreaObjectiveNode :
		IBTTaskNode
	{
		/// <remarks>
		/// PositionToWrite: 'BTBlackboardVarBindingData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { VariableBindingData: { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 } } in Glacier.<br/>
		/// </remarks>
		IBTBlackboardVarBindingData PositionToWrite
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavigationOverrides: 'AINavigationOverrides' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { OverrideAllowedAreaIdMask: 0, AllowedLinkUsageFlagsMask: 4294967295, OverrideAllowedLinkUsageFlagsMask: 0, AllowedAreaUsageFlagsMask: 4294967295, AllowedAreaIdMask: 4294967295, OverrideAllowedAreaUsageFlagsMask: 0, _field_0x004acb60: true } in Glacier.<br/>
		/// </remarks>
		IAINavigationOverrides NavigationOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavMeshLayerOverride: 'PathfindingLayer' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		PathfindingLayer NavMeshLayerOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRandomizeAttempts: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 3 in Glacier.<br/>
		/// </remarks>
		int MaxRandomizeAttempts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseNavMeshLayerOverride: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool UseNavMeshLayerOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
