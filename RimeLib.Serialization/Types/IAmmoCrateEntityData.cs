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
	/// AmmoCrateEntityData, declared in MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface IAmmoCrateEntityData :
		IGameEntityData
	{
		/// <summary>
		/// The type of AmmoCrateEntityData.Model, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IStaticModelEntityData?: 'StaticModelEntityData' from NFS12, Venice.<br/>
		/// </remarks>
		public union ModelUnion(IDataContainer?, IStaticModelEntityData?);

		/// <summary>
		/// The type of AmmoCrateEntityData.Marker, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IMapMarkerEntityData?: 'MapMarkerEntityData' from NFS12, Venice.<br/>
		/// </remarks>
		public union MarkerUnion(IDataContainer?, IMapMarkerEntityData?);

		/// <remarks>
		/// Model: 'DataContainer' in MOHW, 'StaticModelEntityData' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		ModelUnion Model
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Marker: 'DataContainer' in MOHW, 'MapMarkerEntityData' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		MarkerUnion Marker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Radius: 'Float32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: 2.5 in NFS12, Venice.<br/>
		/// </remarks>
		float Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RefillDelay: 'Float32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: 10.0 in NFS12, Venice.<br/>
		/// </remarks>
		float RefillDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableReplenish: 'Boolean' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: true in NFS12, Venice.<br/>
		/// </remarks>
		bool EnableReplenish
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
