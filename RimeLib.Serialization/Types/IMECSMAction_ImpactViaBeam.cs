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
	/// MECSMAction_ImpactViaBeam, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMECSMAction_ImpactViaBeam :
		IBWCSMAction
	{
		/// <remarks>
		/// BeamData: 'BeamData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { TargetEntity: null, SourceEntity: null, SourceItem: null, DeliveryOrigin: null, Direction: null, EntitiesToExclude: null, EvaluateTargetEveryFrame: true, EvaluateSourceEveryFrame: false, EvaluateDeliveryOriginEveryFrame: true, EvaluateDirectionEveryFrame: true, EvaluateEntitiesToExcludeEveryFrame: false, UseCameraPositionAsRaycastOrigin: true } in Contact.<br/>
		/// </remarks>
		IBeamData BeamData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Beam: 'BWBeamBlueprint' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWBeamBlueprint? Beam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactPackage: 'MEImpactPackage' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEImpactPackage? ImpactPackage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MissWhenTargetIsInCover: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool MissWhenTargetIsInCover
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceMissInCover: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool ForceMissInCover
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
