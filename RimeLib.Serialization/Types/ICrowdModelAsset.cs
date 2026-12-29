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
	/// CrowdModelAsset, declared in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface ICrowdModelAsset :
		IAntAsset
	{
		/// <summary>
		/// The type of CrowdModelAsset.qTableData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;byte&gt;: 'UInt8[]' from Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// IList&lt;float&gt;: 'Float32[]' from Glacier, Madden26.<br/>
		/// </remarks>
		public union qTableDataUnion(IList<byte>, IList<float>);

		/// <summary>
		/// The type of CrowdModelAsset.NeighbourListData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;int&gt;: 'Int32[]' from Dingo_1.0.32.5, FC26.<br/>
		/// IList&lt;uint&gt;: 'UInt32[]' from Glacier, Madden26.<br/>
		/// </remarks>
		public union NeighbourListDataUnion(IList<int>, IList<uint>);

		/// <remarks>
		/// _field_0xa3593efc: 'UInt32[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<uint> _field_0xa3593efc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x76d518f7: 'UInt32[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<uint> _field_0x76d518f7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// qTableData: 'UInt8[]' in Dingo, Dingo_1.0.32.5, FC26, 'Float32[]' in Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		qTableDataUnion qTableData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x674452ee: 'UInt32[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<uint> _field_0x674452ee
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x21a7d7fe: 'UInt32[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<uint> _field_0x21a7d7fe
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa383fe48: 'Int32[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<int> _field_0xa383fe48
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NeighbourDistData: 'Float32[]' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<float> NeighbourDistData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClipList: 'AssetListAsset' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IAssetListAsset? ClipList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xadd248e4: 'Int32[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<int> _field_0xadd248e4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfa2c87ab: 'Int32[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<int> _field_0xfa2c87ab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChunkSize: 'UInt32' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: 10 in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		uint ChunkSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x42122335: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 8 in Dingo.<br/>
		/// </remarks>
		uint _field_0x42122335
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9a318b4e: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 68 in Dingo.<br/>
		/// </remarks>
		uint _field_0x9a318b4e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x928194fa: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 39 in Dingo.<br/>
		/// </remarks>
		uint _field_0x928194fa
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4761ce84: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 3 in Dingo.<br/>
		/// </remarks>
		uint _field_0x4761ce84
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf7fb601d: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.05 in Dingo.<br/>
		/// </remarks>
		float _field_0xf7fb601d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Temperature: 'Float32' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 4.0 in Dingo, Dingo_1.0.32.5, FC26, 0.0 in Glacier.<br/>
		/// </remarks>
		float Temperature
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2c11f5cd: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.9 in Dingo.<br/>
		/// </remarks>
		float _field_0x2c11f5cd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimCatMap: 'UInt32[]' in Dingo_1.0.32.5, FC26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		IList<uint> AnimCatMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReactionMap: 'UInt32[]' in Dingo_1.0.32.5, FC26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		IList<uint> ReactionMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrameIdtoChunkId: 'UInt32[]' in Dingo_1.0.32.5, FC26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		IList<uint> FrameIdtoChunkId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChunkIdtoFrame0: 'UInt32[]' in Dingo_1.0.32.5, FC26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		IList<uint> ChunkIdtoFrame0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NeighbourListData: 'Int32[]' in Dingo_1.0.32.5, FC26, 'UInt32[]' in Glacier, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		NeighbourListDataUnion NeighbourListData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControllerStartTick: 'Int32[]' in Dingo_1.0.32.5, FC26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		IList<int> ControllerStartTick
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControllerEndTick: 'Int32[]' in Dingo_1.0.32.5, FC26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		IList<int> ControllerEndTick
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberOfNeighbours: 'UInt32' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 8 in Dingo_1.0.32.5, FC26, 0 in Glacier.<br/>
		/// </remarks>
		uint NumberOfNeighbours
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberOfModelReactionTypes: 'UInt32' in Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26.<br/>
		/// Default: 68 in Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		uint NumberOfModelReactionTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberOfGameReactionTypes: 'UInt32' in Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26.<br/>
		/// Default: 39 in Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		uint NumberOfGameReactionTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberOfGameReactionProfiles: 'UInt32' in Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26.<br/>
		/// Default: 3 in Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		uint NumberOfGameReactionProfiles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomQActionProbability: 'Float32' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.05 in Dingo_1.0.32.5, FC26, 0.0 in Glacier.<br/>
		/// </remarks>
		float RandomQActionProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionWeight: 'Float32' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.9 in Dingo_1.0.32.5, FC26, 0.0 in Glacier.<br/>
		/// </remarks>
		float ActionWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberOfActionTypes: 'UInt32' in Glacier, Madden26.<br/>
		/// Flags: Blittable in Glacier, Madden26.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint NumberOfActionTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberOfExitementTypes: 'UInt32' in Glacier, Madden26.<br/>
		/// Flags: Blittable in Glacier, Madden26.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint NumberOfExitementTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
