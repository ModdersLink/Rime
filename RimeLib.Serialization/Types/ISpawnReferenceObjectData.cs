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
	/// SpawnReferenceObjectData, declared in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISpawnReferenceObjectData :
		ISpatialReferenceObjectData,
		IReferenceObjectData,
		IGameplaySpawnReferenceObjectData
	{
		/// <remarks>
		/// ControllableTransform: 'LinearTransform' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new ILinearTransform ControllableTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControllableInput: 'LinearTransform' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new ILinearTransform ControllableInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtraSpawnData: 'ExtraSpawnData[]' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new IList<IExtraSpawnData?> ExtraSpawnData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocationNameSid: 'CString' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: "" in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new string LocationNameSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocationTextSid: 'CString' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: "" in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new string LocationTextSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Team: 'TeamId' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: 2 in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		TeamId Team
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialSpawnDelay: 'Float32' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new float InitialSpawnDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnDelay: 'Float32' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new float SpawnDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCount: 'Int32' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 1 in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new int MaxCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCountSimultaneously: 'Int32' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: -1 in Casablanca, Contact, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark, 0 in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		new int MaxCountSimultaneously
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TotalCountSimultaneouslyOfType: 'Int32' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: -1 in Casablanca, Contact, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark, 0 in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		new int TotalCountSimultaneouslyOfType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TotalCountSimultaneouslyOfTypeTeam1: 'Int32' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Pamplona, Tunguska.<br/>
		/// Default: -1 in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		int TotalCountSimultaneouslyOfTypeTeam1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TotalCountSimultaneouslyOfTypeTeam2: 'Int32' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Pamplona, Tunguska.<br/>
		/// Default: -1 in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		int TotalCountSimultaneouslyOfTypeTeam2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnAreaRadius: 'Float32' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SpawnAreaRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnProtectionRadius: 'Float32' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SpawnProtectionRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnProtectionFriendlyKilledCount: 'UInt32' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint SpawnProtectionFriendlyKilledCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnProtectionFriendlyKilledTime: 'Float32' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 30.0 in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SpawnProtectionFriendlyKilledTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnProtectionEnemyLOSDistance: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.0 in Casablanca.<br/>
		/// </remarks>
		float SpawnProtectionEnemyLOSDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnProtectionEnemyRememberTime: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.0 in Casablanca.<br/>
		/// </remarks>
		float SpawnProtectionEnemyRememberTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TakeControlEntryIndex: 'Int32' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int TakeControlEntryIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationYaw: 'Float32' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float RotationYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationPitch: 'Float32' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float RotationPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationRoll: 'Float32' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float RotationRoll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Throttle: 'Float32' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float Throttle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSpawnInFrame: 'Int32' in Casablanca, Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI.<br/>
		/// Default: -1 in Casablanca, DAI, 1 in Contact.<br/>
		/// </remarks>
		new int MaxSpawnInFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxUnspawnInFrame: 'Int32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: -1 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		int MaxUnspawnInFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockedTeam: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool LockedTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialAutoSpawn: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new bool InitialAutoSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoSpawn: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new bool AutoSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QueueSpawnEvent: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new bool QueueSpawnEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAsSpawnPoint: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new bool UseAsSpawnPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnProtectionCheckAllTeams: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool SpawnProtectionCheckAllTeams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClearBangersOnSpawn: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ClearBangersOnSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlySendEventForHumanPlayers: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new bool OnlySendEventForHumanPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SendWeaponEvents: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool SendWeaponEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TryToSpawnOutOfSight: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool TryToSpawnOutOfSight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TakeControlOnTransformChange: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool TakeControlOnTransformChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReturnControlOnIdle: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ReturnControlOnIdle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreBelowTerrainTest: 'Boolean' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Pamplona, Tunguska.<br/>
		/// Default: false in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		bool IgnoreBelowTerrainTest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnPriority: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1.0 in Contact.<br/>
		/// </remarks>
		float SpawnPriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeDeltaType: 'TimeDeltaType' in Contact, DAI, Incom, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Incom, PVZGW3, Walrus.<br/>
		/// Default: 2 in Contact, DAI, Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		new TimeDeltaType TimeDeltaType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetTeamOnSpawn: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool SetTeamOnSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SendPreSpawnEvent: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool SendPreSpawnEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Template: 'SpawnTemplate' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		new ISpawnTemplate? Template
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SaveState: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool SaveState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CacheLinkArray: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool CacheLinkArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnClearRadius: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.0 in Havana.<br/>
		/// </remarks>
		float SpawnClearRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowSpawnQueueing: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool AllowSpawnQueueing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceShowNametag: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool ForceShowNametag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForcePinNametag: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool ForcePinNametag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugManikin: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool DebugManikin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientControllableTransform: 'LinearTransform' in NFS12.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in NFS12.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in NFS12.<br/>
		/// </remarks>
		ILinearTransform ClientControllableTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientControllableInput: 'LinearTransform' in NFS12.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in NFS12.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in NFS12.<br/>
		/// </remarks>
		ILinearTransform ClientControllableInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientControllableTransform_Generic: 'LinearTransform' in NFS12.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in NFS12.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in NFS12.<br/>
		/// </remarks>
		ILinearTransform ClientControllableTransform_Generic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientAnimationTimeStep: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float ClientAnimationTimeStep
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnspawnControllablesOnDestroy: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: true in PVZGW2.<br/>
		/// </remarks>
		new bool UnspawnControllablesOnDestroy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AirdropTransform: 'LinearTransform' in Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Venice.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Venice.<br/>
		/// </remarks>
		ILinearTransform AirdropTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialVelocity: 'Float32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 0.0 in Venice.<br/>
		/// </remarks>
		float InitialVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverwriteThrottle: 'Boolean' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: false in Venice.<br/>
		/// </remarks>
		bool OverwriteThrottle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDynamicSpawn: 'Boolean' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: false in Venice.<br/>
		/// </remarks>
		bool IsDynamicSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnWithHumanLikeAI: 'Boolean' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: false in Whiteshark.<br/>
		/// </remarks>
		bool SpawnWithHumanLikeAI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
