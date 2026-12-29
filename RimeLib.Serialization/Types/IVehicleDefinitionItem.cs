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
	/// VehicleDefinitionItem, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface IVehicleDefinitionItem
	{
		/// <summary>
		/// The type of VehicleDefinitionItem.VehicleDefinition, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVehicleDefinition?: 'VehicleDefinition' from Casablanca.<br/>
		/// IMeshDefinition?: 'MeshDefinition' from Kingston.<br/>
		/// </remarks>
		public union VehicleDefinitionUnion(IVehicleDefinition?, IMeshDefinition?);

		/// <remarks>
		/// VehicleDefinition: 'VehicleDefinition' in Casablanca, 'MeshDefinition' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		VehicleDefinitionUnion VehicleDefinition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
