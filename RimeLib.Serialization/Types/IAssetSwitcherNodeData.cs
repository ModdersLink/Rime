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
	/// AssetSwitcherNodeData, declared in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
	/// </remarks>
	public interface IAssetSwitcherNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Inputs: 'AssetSwitcherEntry[]' in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// </remarks>
		IList<IAssetSwitcherEntry?> Inputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Havana, Jupiter, Morrison, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Index: 'AudioGraphNodePort' in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Havana, Jupiter, Morrison, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Index
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
