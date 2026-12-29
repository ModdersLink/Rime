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
	/// PoseTrackData, declared in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IPoseTrackData :
		IANTLayerData
	{
		/// <remarks>
		/// Keyframes: 'PoseTrackKeyframe[]' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IPoseTrackKeyframe?> Keyframes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Poses: 'PosesGlobalAsset' in Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: none in Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IPosesGlobalAsset? Poses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
