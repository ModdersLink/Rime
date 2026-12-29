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
	/// NfsVehicleVariation, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface INfsVehicleVariation :
		IObjectVariation
	{
		/// <remarks>
		/// Data: 'NfsVehicleVariationData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { Parent: null, BodyKitBlueprint: null, SpoilerBlueprint: null, ExhaustBlueprint: null, HoodBlueprint: null, WheelsFrontBlueprint: null, WheelsRearBlueprint: null, LiveryBlueprint: null, VinylBlueprint: null, CarInfoKey: { ClassKey: 0, CollectionKey: 0 }, CarTuningKey: { ClassKey: 0, CollectionKey: 0 } } in NFS12.<br/>
		/// </remarks>
		new INfsVehicleVariationData Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
