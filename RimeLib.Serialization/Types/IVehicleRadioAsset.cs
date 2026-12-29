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
	/// VehicleRadioAsset, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IVehicleRadioAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Sound: 'SoundAsset' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		ISoundAsset? Sound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumSongs: 'Int32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		int NumSongs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
