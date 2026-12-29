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
	/// GolfAIPuttReadSetupComponentData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfAIPuttReadSetupComponentData :
		IGolfAIShotSetupComponentData
	{
		/// <remarks>
		/// DefaultPosition: 'Vec3' in Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Talladega.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Talladega.<br/>
		/// </remarks>
		IVec3 DefaultPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MetersForIncrease: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.05 in Talladega.<br/>
		/// </remarks>
		float MetersForIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PutterClub: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int PutterClub
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlatEpislon: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.002 in Talladega.<br/>
		/// </remarks>
		float FlatEpislon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
