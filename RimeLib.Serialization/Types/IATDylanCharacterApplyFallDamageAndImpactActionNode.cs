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
	/// ATDylanCharacterApplyFallDamageAndImpactActionNode, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IATDylanCharacterApplyFallDamageAndImpactActionNode :
		IATActionNode
	{
		/// <remarks>
		/// PenaltyLandAction: 'ActionIdentifier' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Tags: { Tags: null }, SourceEntity: 0, ActionBundleGuid: "00000000-0000-0000-0000-000000000000", Alias: { Hash: 0 }, ActionIndex: -1, IgnoreConcurrentActions: false, IgnoreNoInputActions: false } in Morrison.<br/>
		/// </remarks>
		IActionIdentifier PenaltyLandAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NormalLandAction: 'ActionIdentifier' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Tags: { Tags: null }, SourceEntity: 0, ActionBundleGuid: "00000000-0000-0000-0000-000000000000", Alias: { Hash: 0 }, ActionIndex: -1, IgnoreConcurrentActions: false, IgnoreNoInputActions: false } in Morrison.<br/>
		/// </remarks>
		IActionIdentifier NormalLandAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HardLandAction: 'ActionIdentifier' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Tags: { Tags: null }, SourceEntity: 0, ActionBundleGuid: "00000000-0000-0000-0000-000000000000", Alias: { Hash: 0 }, ActionIndex: -1, IgnoreConcurrentActions: false, IgnoreNoInputActions: false } in Morrison.<br/>
		/// </remarks>
		IActionIdentifier HardLandAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxFallDamage: 'ATFloatInput' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IATFloatInput? MaxFallDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxFallDamageSpeed: 'ATFloatInput' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IATFloatInput? MaxFallDamageSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HardLandSpeed: 'ATFloatInput' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IATFloatInput? HardLandSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPenaltyFallDamage: 'ATFloatInput' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IATFloatInput? MaxPenaltyFallDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// If: 'ATConditionInput' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IATConditionInput? If
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPenaltyFallDamageSpeed: 'ATFloatInput' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IATFloatInput? MaxPenaltyFallDamageSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinPenaltyFallDamageSpeed: 'ATFloatInput' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IATFloatInput? MinPenaltyFallDamageSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinFallDamageSpeed: 'ATFloatInput' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IATFloatInput? MinFallDamageSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputVelocity: 'ATVectorInput' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IATVectorInput? InputVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistanceToGround: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.25 in Morrison.<br/>
		/// </remarks>
		float MaxDistanceToGround
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyFallDamage: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool ApplyFallDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
