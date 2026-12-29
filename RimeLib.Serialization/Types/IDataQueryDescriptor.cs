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
	/// DataQueryDescriptor, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDataQueryDescriptor :
		IAsset
	{
		/// <summary>
		/// The type of DataQueryDescriptor.Channels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IMotionMachinePublicChannelData?&gt;: 'MotionMachinePublicChannelData[]' from Glacier.<br/>
		/// IList&lt;ICharacterStatePublicChannelData?&gt;: 'CharacterStatePublicChannelData[]' from Kingston.<br/>
		/// </remarks>
		public union ChannelsUnion(IList<IMotionMachinePublicChannelData?>, IList<ICharacterStatePublicChannelData?>);

		/// <remarks>
		/// StateListDescriptor: 'StateListDescriptor' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Replication: { FloatDescriptors: null, DiceBitFieldDescriptors: null, QuatDescriptors: null, DiceEntityIdDescriptors: null, IntDescriptors: null }, Correction: { FloatDescriptors: null, DiceBitFieldDescriptors: null, QuatDescriptors: null, DiceEntityIdDescriptors: null, IntDescriptors: null }, StateDescriptors: null, DefaultBools: null, SubStateListDescriptors: null, Name: "", InstanceId: "", VariableBlocks: null, MemoryOffset: 0, StateListSize: 0, BoolCount: 0 } in Glacier, { Correction: { QuatDescriptors: null, FloatDescriptors: null, DiceBitFieldDescriptors: null, DiceEntityIdDescriptors: null, IntDescriptors: null }, Replication: { QuatDescriptors: null, FloatDescriptors: null, DiceBitFieldDescriptors: null, DiceEntityIdDescriptors: null, IntDescriptors: null }, DefaultBools: null, SubStateListDescriptors: null, Name: "", StateDescriptors: null, VariableBlocks: null, MemoryOffset: 0, StateListSize: 0, BoolCount: 0 } in Kingston.<br/>
		/// </remarks>
		IStateListDescriptor StateListDescriptor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Channels: 'MotionMachinePublicChannelData[]' in Glacier, 'CharacterStatePublicChannelData[]' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ChannelsUnion Channels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntChannels: '_type_0x99f37276[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<I_type_0x99f37276> IntChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformChannels: '_type_0x99f37276[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<I_type_0x99f37276> TransformChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Vec3Channels: '_type_0x99f37276[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<I_type_0x99f37276> Vec3Channels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoolChannels: '_type_0x99f37276[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<I_type_0x99f37276> BoolChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatChannels: '_type_0x99f37276[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<I_type_0x99f37276> FloatChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
