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
	/// ANTAnimatableCameraTrackData, declared in Casablanca, Contact, DAI, Genesis, Havana, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Genesis, Havana, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IANTAnimatableCameraTrackData :
		IPhysicalCameraTrackData,
		ICameraTrackBaseData
	{
		/// <remarks>
		/// LayeredTransformTrack: 'LayeredTransformTrackData' in Casablanca, Contact, DAI, Genesis, Havana, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Havana, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ILayeredTransformTrackData? LayeredTransformTrack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntControlTrack: 'ANTControlTrackData' in Casablanca, Contact, DAI, Genesis, Havana, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Havana, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IANTControlTrackData? AntControlTrack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraActor: 'AntRef' in Casablanca, Contact, DAI, Genesis, Havana, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, DAI, Genesis, Havana, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAntRef CameraActor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
