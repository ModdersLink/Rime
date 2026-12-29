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
	/// BeyondProjectileImpactBehaviorData_Bouncing, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IBeyondProjectileImpactBehaviorData_Bouncing :
		IBWProjectileImpactBehaviorData_Bouncing
	{
		/// <remarks>
		/// MaxBounceCountStat: 'StatInt' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Formula: null, DefaultValue: 1 } in Beyond.<br/>
		/// </remarks>
		IStatInt MaxBounceCountStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
