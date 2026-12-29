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
	/// GameProjectileTimedDetonatorData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IGameProjectileTimedDetonatorData :
		IDataContainer
	{
		/// <remarks>
		/// ImpactPackage: 'BWTimelineReference' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { Timeline: null } in DAI.<br/>
		/// </remarks>
		IBWTimelineReference ImpactPackage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondsToTimedImpact: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.0 in DAI.<br/>
		/// </remarks>
		float SecondsToTimedImpact
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDetonations: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1 in DAI.<br/>
		/// </remarks>
		int MaxDetonations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
