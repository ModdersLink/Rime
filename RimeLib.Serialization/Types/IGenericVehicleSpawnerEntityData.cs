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
	/// GenericVehicleSpawnerEntityData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IGenericVehicleSpawnerEntityData :
		IGameEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 1 in NFS12.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Vehicle: 'AttribSysCollection' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { ClassKey: 0, CollectionKey: 0 } in NFS12.<br/>
		/// </remarks>
		IAttribSysCollection Vehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Actor: 'AIActorBlueprint' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IAIActorBlueprint? Actor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InFictionGarage: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: false in NFS12.<br/>
		/// </remarks>
		bool InFictionGarage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
