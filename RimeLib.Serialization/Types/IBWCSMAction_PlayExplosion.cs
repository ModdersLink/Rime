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
	/// BWCSMAction_PlayExplosion, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_PlayExplosion :
		IBWCSMAction
	{
		/// <summary>
		/// The type of BWCSMAction_PlayExplosion.Explosion, which differs between games.
		/// </summary>
		/// <remarks>
		/// IExplosionEntityData?: 'ExplosionEntityData' from Beyond.<br/>
		/// IBWExplosionEntityData?: 'BWExplosionEntityData' from Morrison.<br/>
		/// </remarks>
		public union ExplosionUnion(IExplosionEntityData?, IBWExplosionEntityData?);

		/// <remarks>
		/// ExplodeSocket: 'SocketId' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { NameAsset: null, SelectedSocket: 0 } in Morrison.<br/>
		/// </remarks>
		ISocketId ExplodeSocket
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Explosion: 'ExplosionEntityData' in Beyond, 'BWExplosionEntityData' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		ExplosionUnion Explosion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnOffset: 'Vec3' in Beyond, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Morrison.<br/>
		/// </remarks>
		IVec3 SpawnOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableDebugging: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool EnableDebugging
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExplodeFromSocket: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool ExplodeFromSocket
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LatencyData: 'GameplayLatencyCounteractionData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IGameplayLatencyCounteractionData? LatencyData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
