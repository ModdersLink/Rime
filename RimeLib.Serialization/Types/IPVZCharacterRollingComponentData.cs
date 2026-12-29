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
	/// PVZCharacterRollingComponentData, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPVZCharacterRollingComponentData :
		IGameComponentData
	{
		/// <summary>
		/// The type of PVZCharacterRollingComponentData.BoostInputAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from PVZGW2.<br/>
		/// EntryInputAction: 'EntryInputAction' from PVZGW3.<br/>
		/// </remarks>
		public union BoostInputActionUnion(int, EntryInputAction);

		/// <summary>
		/// The type of PVZCharacterRollingComponentData.DashInputAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from PVZGW2.<br/>
		/// EntryInputAction: 'EntryInputAction' from PVZGW3.<br/>
		/// </remarks>
		public union DashInputActionUnion(int, EntryInputAction);

		/// <summary>
		/// The type of PVZCharacterRollingComponentData.PostSwitchExcludedInputActions, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;int&gt;: 'Int32[]' from PVZGW2.<br/>
		/// IList&lt;EntryInputAction&gt;: 'EntryInputAction[]' from PVZGW3.<br/>
		/// </remarks>
		public union PostSwitchExcludedInputActionsUnion(IList<int>, IList<EntryInputAction>);

		/// <summary>
		/// The type of PVZCharacterRollingComponentData.RollingExcludedInputActions, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;int&gt;: 'Int32[]' from PVZGW2.<br/>
		/// IList&lt;EntryInputAction&gt;: 'EntryInputAction[]' from PVZGW3.<br/>
		/// </remarks>
		public union RollingExcludedInputActionsUnion(IList<int>, IList<EntryInputAction>);

		/// <summary>
		/// The type of PVZCharacterRollingComponentData.BoostingExcludedInputActions, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;int&gt;: 'Int32[]' from PVZGW2.<br/>
		/// IList&lt;EntryInputAction&gt;: 'EntryInputAction[]' from PVZGW3.<br/>
		/// </remarks>
		public union BoostingExcludedInputActionsUnion(IList<int>, IList<EntryInputAction>);

		/// <summary>
		/// The type of PVZCharacterRollingComponentData.DashingExcludedInputActions, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;int&gt;: 'Int32[]' from PVZGW2.<br/>
		/// IList&lt;EntryInputAction&gt;: 'EntryInputAction[]' from PVZGW3.<br/>
		/// </remarks>
		public union DashingExcludedInputActionsUnion(IList<int>, IList<EntryInputAction>);

		/// <remarks>
		/// Radius: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 1.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneCollisionStateName: 'CString' in PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: "Rolling" in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string BoneCollisionStateName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PVZRollingBinding: 'PVZRollingAntBinding' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { EnableRotation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RotationX: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RotationY: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RotationZ: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RotationW: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IPVZRollingAntBinding PVZRollingBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoostInputAction: 'Int32' in PVZGW2, 'EntryInputAction' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 899534898 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		BoostInputActionUnion BoostInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoostAbilityWeaponOverrideSlot: 'WeaponSlot' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		WeaponSlot BoostAbilityWeaponOverrideSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoostAbilityIconId: 'CString' in PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: "" in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string BoostAbilityIconId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DashInputAction: 'Int32' in PVZGW2, 'EntryInputAction' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 899534898 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		DashInputActionUnion DashInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DashAbilityWeaponOverrideSlot: 'WeaponSlot' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		WeaponSlot DashAbilityWeaponOverrideSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DashAbilityIconId: 'CString' in PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: "" in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string DashAbilityIconId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostSwitchExcludedInputActions: 'Int32[]' in PVZGW2, 'EntryInputAction[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		PostSwitchExcludedInputActionsUnion PostSwitchExcludedInputActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostSwitchExcludeTime: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0.3 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float PostSwitchExcludeTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollingExcludedInputActions: 'Int32[]' in PVZGW2, 'EntryInputAction[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		RollingExcludedInputActionsUnion RollingExcludedInputActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoostingExcludedInputActions: 'Int32[]' in PVZGW2, 'EntryInputAction[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		BoostingExcludedInputActionsUnion BoostingExcludedInputActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DashingExcludedInputActions: 'Int32[]' in PVZGW2, 'EntryInputAction[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		DashingExcludedInputActionsUnion DashingExcludedInputActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollingData: 'PVZCharacterRollingData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IPVZCharacterRollingData? RollingData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableOverrideSlotFunctionality: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool EnableOverrideSlotFunctionality
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
