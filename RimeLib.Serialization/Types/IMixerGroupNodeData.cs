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
	/// MixerGroupNodeData, declared in DAI, Havana, MOHW, NFS12, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, MOHW, NFS12, PVZGW2.<br/>
	/// </remarks>
	public interface IMixerGroupNodeData :
		IAudioGraphNodeData
	{
		/// <summary>
		/// The type of MixerGroupNodeData.MixGroup, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMixGroup?: 'MixGroup' from DAI, Havana, NFS12, PVZGW2.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union MixGroupUnion(IMixGroup?, IDataContainer?);

		/// <remarks>
		/// Gain: 'AudioGraphNodePort' in DAI, Havana, MOHW, NFS12, PVZGW2.<br/>
		/// Flags: Blittable in DAI, Havana, PVZGW2, none in MOHW, NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in DAI, Havana, NFS12, PVZGW2.<br/>
		/// </remarks>
		IAudioGraphNodePort Gain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pitch: 'AudioGraphNodePort' in DAI, Havana, MOHW, NFS12, PVZGW2.<br/>
		/// Flags: Blittable in DAI, Havana, PVZGW2, none in MOHW, NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in DAI, Havana, NFS12, PVZGW2.<br/>
		/// </remarks>
		IAudioGraphNodePort Pitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LfeSend: 'AudioGraphNodePort' in DAI, Havana, MOHW, NFS12, PVZGW2.<br/>
		/// Flags: Blittable in DAI, Havana, PVZGW2, none in MOHW, NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in DAI, Havana, NFS12, PVZGW2.<br/>
		/// </remarks>
		IAudioGraphNodePort LfeSend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WetSend: 'AudioGraphNodePort' in DAI, Havana, MOHW, NFS12, PVZGW2.<br/>
		/// Flags: Blittable in DAI, Havana, PVZGW2, none in MOHW, NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in DAI, Havana, NFS12, PVZGW2.<br/>
		/// </remarks>
		IAudioGraphNodePort WetSend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LPF: 'AudioGraphNodePort' in DAI, Havana, MOHW, NFS12, PVZGW2.<br/>
		/// Flags: Blittable in DAI, Havana, PVZGW2, none in MOHW, NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in DAI, Havana, NFS12, PVZGW2.<br/>
		/// </remarks>
		IAudioGraphNodePort LPF
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MixGroup: 'MixGroup' in DAI, Havana, NFS12, PVZGW2, 'DataContainer' in MOHW.<br/>
		/// Flags: none in DAI, Havana, MOHW, NFS12, PVZGW2.<br/>
		/// </remarks>
		MixGroupUnion MixGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AUXSendLevel_1: 'AudioGraphNodePort' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAudioGraphNodePort AUXSendLevel_1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AUXSendLevel_2: 'AudioGraphNodePort' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAudioGraphNodePort AUXSendLevel_2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AUXSendLevel_3: 'AudioGraphNodePort' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAudioGraphNodePort AUXSendLevel_3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AUXSendLevel_4: 'AudioGraphNodePort' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAudioGraphNodePort AUXSendLevel_4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AUXSendLevel_5: 'AudioGraphNodePort' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAudioGraphNodePort AUXSendLevel_5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AUXSendLevel_6: 'AudioGraphNodePort' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAudioGraphNodePort AUXSendLevel_6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AUXSendLevel_7: 'AudioGraphNodePort' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAudioGraphNodePort AUXSendLevel_7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AUXSendLevel_8: 'AudioGraphNodePort' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAudioGraphNodePort AUXSendLevel_8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
