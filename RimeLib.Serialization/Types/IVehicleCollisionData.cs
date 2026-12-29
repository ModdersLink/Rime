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
	/// VehicleCollisionData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IVehicleCollisionData :
		IDataContainer
	{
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
		/// VehicleImpactPackage: 'MEImpactPackage' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEImpactPackage? VehicleImpactPackage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleRelativeVelocityRatioLoss: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float VehicleRelativeVelocityRatioLoss
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
