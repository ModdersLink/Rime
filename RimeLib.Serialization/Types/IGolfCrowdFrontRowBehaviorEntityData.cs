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
	/// GolfCrowdFrontRowBehaviorEntityData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfCrowdFrontRowBehaviorEntityData :
		IEntityData
	{
		/// <remarks>
		/// PointOfInterestPosition: 'Vec3' in Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Talladega.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Talladega.<br/>
		/// </remarks>
		IVec3 PointOfInterestPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AgentClassesAndAnimPools: 'BehaviorAnimPoolPerAgentClass[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IBehaviorAnimPoolPerAgentClass> AgentClassesAndAnimPools
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Priority: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int Priority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SphereRadius: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 20.0 in Talladega.<br/>
		/// </remarks>
		float SphereRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrontRowIdentificationSensitivity: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.93 in Talladega.<br/>
		/// </remarks>
		float FrontRowIdentificationSensitivity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableContinuiousUpdate: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Talladega.<br/>
		/// </remarks>
		bool EnableContinuiousUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
