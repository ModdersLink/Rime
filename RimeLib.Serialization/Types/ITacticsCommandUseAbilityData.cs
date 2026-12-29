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
	/// TacticsCommandUseAbilityData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface ITacticsCommandUseAbilityData :
		ITacticsCommandData
	{
		/// <remarks>
		/// Target: 'TacticsTarget' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		TacticsTarget Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Prop: 'TacticsTarget' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		TacticsTarget Prop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTransform: 'TransformProvider' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ITransformProvider? TargetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ability: 'BWActivatedAbility' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWActivatedAbility? Ability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityTag: 'BWAbilityTagRef' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { TagHash: 0 } in DAI.<br/>
		/// </remarks>
		IBWAbilityTagRef AbilityTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveIntoRange: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool MoveIntoRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
