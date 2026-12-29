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
	/// LightFixtureFlickerAnimationComponentData, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier.<br/>
	/// </remarks>
	public interface ILightFixtureFlickerAnimationComponentData :
		IGameComponentData
	{
		/// <summary>
		/// The type of LightFixtureFlickerAnimationComponentData.MarkerPresence, which differs between games.
		/// </summary>
		/// <remarks>
		/// IEATVariable?: 'EATVariable' from Beyond.<br/>
		/// ILFVariable?: 'LFVariable' from Glacier.<br/>
		/// </remarks>
		public union MarkerPresenceUnion(IEATVariable?, ILFVariable?);

		/// <remarks>
		/// FlickerAnimColorFilter: 'Vec3' in Beyond, Glacier.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Beyond, { X: 1.0, Y: 1.0, Z: 1.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 FlickerAnimColorFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarkerPresence: 'EATVariable' in Beyond, 'LFVariable' in Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		MarkerPresenceUnion MarkerPresence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationStates: 'LightFixtureAnimationStateGraph' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		ILightFixtureAnimationStateGraph? AnimationStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlickerAnimDimmer: 'Float32' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: 1.0 in Beyond, Glacier.<br/>
		/// </remarks>
		float FlickerAnimDimmer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListenTo: 'LightFixtureFlickerListenSource' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier.<br/>
		/// </remarks>
		LightFixtureFlickerListenSource ListenTo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
