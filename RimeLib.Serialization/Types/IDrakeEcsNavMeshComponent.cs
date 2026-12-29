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
	/// DrakeEcsNavMeshComponent, declared in Dingo, Dingo_1.0.32.5, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, Glacier.<br/>
	/// </remarks>
	public interface IDrakeEcsNavMeshComponent :
		IEcsComponent
	{
		/// <summary>
		/// The type of DrakeEcsNavMeshComponent.SeedRadius, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Dingo, Dingo_1.0.32.5.<br/>
		/// uint: 'UInt32' from Glacier.<br/>
		/// </remarks>
		public union SeedRadiusUnion(float, uint);

		/// <remarks>
		/// NavMeshLayerMask: 'UInt32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 4294967295 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		uint NavMeshLayerMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SeedRadius: 'Float32' in Dingo, Dingo_1.0.32.5, 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 1.0 in Dingo, Dingo_1.0.32.5, 0 in Glacier.<br/>
		/// </remarks>
		SeedRadiusUnion SeedRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
