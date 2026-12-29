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
	/// CinematicTransientControllableEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface ICinematicTransientControllableEntityData :
		IRaceCinematicControllableBaseEntityData
	{
		/// <remarks>
		/// VehicleTemplate: 'TemplateItemData' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		ITemplateItemData? VehicleTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Vehicle: 'RaceVehicleItemData' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IRaceVehicleItemData? Vehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnType: 'CinematicTransientControllableSpawnType' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		CinematicTransientControllableSpawnType SpawnType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersonaType: 'CinematicsPersonaType' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		CinematicsPersonaType PersonaType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Character: 'RaceCharacterId' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Id: 0 } in Roboto.<br/>
		/// </remarks>
		IRaceCharacterId Character
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
