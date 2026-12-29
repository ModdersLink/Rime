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
	/// MovementBehaviorFlee, declared in DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Morrison.<br/>
	/// </remarks>
	public interface IMovementBehaviorFlee :
		IMovementBehavior,
		IDylanMovementBehavior
	{
		/// <remarks>
		/// Range: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 50.0 in DAI.<br/>
		/// </remarks>
		float Range
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SqueezeRange: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 25.0 in DAI.<br/>
		/// </remarks>
		float SqueezeRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PredatorClusterDistance: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 5.0 in DAI.<br/>
		/// </remarks>
		float PredatorClusterDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdatePeriod: 'Float32' in DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Morrison.<br/>
		/// Default: 0.33 in DAI, Morrison.<br/>
		/// </remarks>
		float UpdatePeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyCloseTuneId: 'MoverTuneId' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Id: -1 } in DAI.<br/>
		/// </remarks>
		IMoverTuneId EnemyCloseTuneId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyFarTuneId: 'MoverTuneId' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Id: -1 } in DAI.<br/>
		/// </remarks>
		IMoverTuneId EnemyFarTuneId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeOut: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1.0 in DAI.<br/>
		/// </remarks>
		float TimeOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinEnemyDistance: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 5.0 in Morrison.<br/>
		/// </remarks>
		float MinEnemyDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomLocationTimeout: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 5.0 in Morrison.<br/>
		/// </remarks>
		float RandomLocationTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SafeDistance: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 10.0 in Morrison.<br/>
		/// </remarks>
		float SafeDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackupByDefault: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool BackupByDefault
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
