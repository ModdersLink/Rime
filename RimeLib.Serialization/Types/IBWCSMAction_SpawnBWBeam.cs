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
	/// BWCSMAction_SpawnBWBeam, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_SpawnBWBeam :
		IBWCSMAction
	{
		/// <summary>
		/// The type of BWCSMAction_SpawnBWBeam.BeamData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBeyondBWBeamData: 'BeyondBWBeamData' from Beyond.<br/>
		/// IDylanBWBeamData: 'DylanBWBeamData' from Morrison.<br/>
		/// </remarks>
		public union BeamDataUnion(IBeyondBWBeamData, IDylanBWBeamData);

		/// <summary>
		/// The type of BWCSMAction_SpawnBWBeam.BeamDamageInfo, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBeyondDamageData?: 'BeyondDamageData' from Beyond.<br/>
		/// IDylanDamageData?: 'DylanDamageData' from Morrison.<br/>
		/// </remarks>
		public union BeamDamageInfoUnion(IBeyondDamageData?, IDylanDamageData?);

		/// <remarks>
		/// BeamData: 'BeyondBWBeamData' in Beyond, 'DylanBWBeamData' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { TargetEntity: null, Direction: null, DeliveryOrigin: null, EntitiesToExclude: null, DeliveryOriginSocket: null, UpVector: null, EvaluateDirectionEveryFrame: true, EvaluateEntitiesToExcludeEveryFrame: false, EvaluateTargetEveryFrame: true, EvaluateUpEveryFrame: true, StackDamageFloaties: true, EvaluateDeliveryOriginEveryFrame: true } in Beyond, { DeliveryOrigin: null, TargetEntity: null, Direction: null, EntitiesToExclude: null, DeliveryOriginSocket: null, EvaluateEntitiesToExcludeEveryFrame: false, StackDamageFloaties: false, EvaluateDeliveryOriginEveryFrame: true, EvaluateDirectionEveryFrame: true, EvaluateTargetEveryFrame: true } in Morrison.<br/>
		/// </remarks>
		BeamDataUnion BeamData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageMultiplier: 'FloatProvider' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IFloatProvider? DamageMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BeamDamageInfo: 'BeyondDamageData' in Beyond, 'DylanDamageData' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		BeamDamageInfoUnion BeamDamageInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BeamBlueprint: 'BWBeamBlueprint' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IBWBeamBlueprint? BeamBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UniqueId: 'UInt32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		uint UniqueId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CacheCollidedCharacter: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool CacheCollidedCharacter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsVisualOnlyBeam: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool IsVisualOnlyBeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisualBeamIgnoreFriendlies: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool VisualBeamIgnoreFriendlies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
