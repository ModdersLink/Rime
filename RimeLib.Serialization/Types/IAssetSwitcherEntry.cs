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
	/// AssetSwitcherEntry, declared in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
	/// </remarks>
	public interface IAssetSwitcherEntry :
		IAudioGraphNodePortGroup
	{
		/// <remarks>
		/// UnconnectedAsset: 'Asset' in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// </remarks>
		IAsset? UnconnectedAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Input: 'AudioGraphNodePort' in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Havana, Jupiter, Morrison, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Input
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
