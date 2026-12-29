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
	/// MEJetPackComponentData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMEJetPackComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// Realm: 'Realm' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 2 in Contact.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntBindings: 'MEJetPackComponentBinding' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { JumpButtonDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StartJumping: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsJumping: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LandingPredictedTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsLanding: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForwardSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LateralSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, JumpMeleePitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, JumpStateEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Contact.<br/>
		/// </remarks>
		IMEJetPackComponentBinding AntBindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpAction: 'InputTreeIntent' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 27 in Contact.<br/>
		/// </remarks>
		InputTreeIntent JumpAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LandStatusEffect: 'MEStatusEffectReference' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { StatusEffect: null } in Contact.<br/>
		/// </remarks>
		IMEStatusEffectReference LandStatusEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpStartDelay: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? JumpStartDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpStartLocked: 'BoolProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBoolProvider? JumpStartLocked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpMeleeStartPosition: 'Vector3Provider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IVector3Provider? JumpMeleeStartPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpMeleeTargetVector: 'Vector3Provider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IVector3Provider? JumpMeleeTargetVector
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpMeleeRangeXZ: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? JumpMeleeRangeXZ
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
