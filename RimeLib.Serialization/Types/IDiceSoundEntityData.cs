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
	/// DiceSoundEntityData, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IDiceSoundEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of DiceSoundEntityData.DefaultSound, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundAsset?: 'SoundAsset' from Casablanca, Incom, Walrus.<br/>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from Glacier, Kingston.<br/>
		/// </remarks>
		public union DefaultSoundUnion(ISoundAsset?, ILegacyBaseSoundAsset?);

		/// <summary>
		/// The type of DiceSoundEntityData.Sound, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundAsset?: 'SoundAsset' from Casablanca, Incom, Walrus.<br/>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from Glacier, Kingston.<br/>
		/// </remarks>
		public union SoundUnion(ISoundAsset?, ILegacyBaseSoundAsset?);

		/// <remarks>
		/// Attach: 'EntityAttachData' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IEntityAttachData? Attach
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'LinearTransform' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Incom, Walrus, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier, Kingston.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultSound: 'SoundAsset' in Casablanca, Incom, Walrus, 'LegacyBaseSoundAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		DefaultSoundUnion DefaultSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sound: 'SoundAsset' in Casablanca, Incom, Walrus, 'LegacyBaseSoundAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		SoundUnion Sound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MasterAmplitude: 'Float32' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float MasterAmplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdatePosition: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool UpdatePosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayOnCreation: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool PlayOnCreation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableOnCreation: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool EnableOnCreation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForgetOnDestroy: 'Boolean' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		bool ForgetOnDestroy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableWhenDeactivated: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool DisableWhenDeactivated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeepOnDestroy: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool KeepOnDestroy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoundReplayBehavior: 'SoundReplayBehavior' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		SoundReplayBehavior SoundReplayBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDefaultStopEvent: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool UseDefaultStopEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
