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
	/// GolfAIAimLogicData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfAIAimLogicData :
		IEntityData
	{
		/// <remarks>
		/// CurrentAimLocation: 'Vec3' in Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Talladega.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Talladega.<br/>
		/// </remarks>
		IVec3 CurrentAimLocation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UniqueGolferId: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int UniqueGolferId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
