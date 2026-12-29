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
	/// ProjectileDetonationBehaviorTimedEntityData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IProjectileDetonationBehaviorTimedEntityData :
		IProjectileDetonationBehaviorOldBaseEntityData
	{
		/// <remarks>
		/// DetonationTimedData: 'BWProjectileDetonationBehaviorData_Timed' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBWProjectileDetonationBehaviorData_Timed? DetonationTimedData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FuseTime: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 1.0 in Beyond.<br/>
		/// </remarks>
		float FuseTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
