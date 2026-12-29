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
	/// RaceInfoEntityData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IRaceInfoEntityData :
		IGameEntityData
	{
		/// <remarks>
		/// RaceInfo: 'AttribSysCollection' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { ClassKey: 0, CollectionKey: 0 } in NFS12.<br/>
		/// </remarks>
		IAttribSysCollection RaceInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunOpponents: 'CarList' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		ICarList? RunOpponents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinPlayers: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 1 in NFS12.<br/>
		/// </remarks>
		uint MinPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPlayers: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 8 in NFS12.<br/>
		/// </remarks>
		uint MaxPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerGridPosition: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 4 in NFS12.<br/>
		/// </remarks>
		uint PlayerGridPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubLevels: 'LevelInfoData[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<ILevelInfoData?> SubLevels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsRivalRace: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: false in NFS12.<br/>
		/// </remarks>
		bool IsRivalRace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIEnabled: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: true in NFS12.<br/>
		/// </remarks>
		bool AIEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
