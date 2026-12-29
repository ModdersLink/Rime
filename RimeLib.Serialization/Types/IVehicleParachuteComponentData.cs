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
	/// VehicleParachuteComponentData, declared in Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Venice.<br/>
	/// </remarks>
	public interface IVehicleParachuteComponentData :
		IComponentData
	{
		/// <remarks>
		/// Binding: 'VehicleParachuteBinding' in Venice.<br/>
		/// Flags: none in Venice.<br/>
		/// Default: { Enabled: { AssetId: -1 }, VehicleType: { AssetId: -1 } } in Venice.<br/>
		/// </remarks>
		IVehicleParachuteBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UndeployTime: 'Float32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 3.2 in Venice.<br/>
		/// </remarks>
		float UndeployTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeInvisibleAfterSpawn: 'Float32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 1.0 in Venice.<br/>
		/// </remarks>
		float TimeInvisibleAfterSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleType: 'Int32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 3 in Venice.<br/>
		/// </remarks>
		int VehicleType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DropParachuteOnUndeploy: 'Boolean' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: true in Venice.<br/>
		/// </remarks>
		bool DropParachuteOnUndeploy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
