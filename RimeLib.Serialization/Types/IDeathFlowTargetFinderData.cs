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
	/// DeathFlowTargetFinderData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IDeathFlowTargetFinderData :
		ITargetFinderData
	{
		/// <remarks>
		/// AttachPointGenerationData: 'DeathFloatAttachPointGenerationData' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { ExpectedDuration: 0.75, AttachPointDistance: 10.0, InitialDistance: 50.0, RadiusIncreasePerNode: 5.0, HeightIncreasePerNode: 5.0, AttachPointCount: 60 } in Incom.<br/>
		/// </remarks>
		IDeathFloatAttachPointGenerationData AttachPointGenerationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionTestCount: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 2 in Incom.<br/>
		/// </remarks>
		uint CollisionTestCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionTestRadiusSize: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 5.0 in Incom.<br/>
		/// </remarks>
		float CollisionTestRadiusSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RefreshRate: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 1.0 in Incom.<br/>
		/// </remarks>
		float RefreshRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
