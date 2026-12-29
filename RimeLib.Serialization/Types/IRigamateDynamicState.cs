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
	/// RigamateDynamicState, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IRigamateDynamicState
	{
		/// <summary>
		/// The type of RigamateDynamicState.FieldFlagChanged0, which differs between games.
		/// </summary>
		/// <remarks>
		/// ushort: 'UInt16' from Dingo.<br/>
		/// uint: 'UInt32' from Dingo_1.0.32.5.<br/>
		/// byte: 'UInt8' from FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union FieldFlagChanged0Union(ushort, uint, byte);

		/// <remarks>
		/// _field_0x2639b752: 'TensorState[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<ITensorState> _field_0x2639b752
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4d509f69: 'Boolean[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<bool> _field_0x4d509f69
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd87209ac: 'Float32[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<float> _field_0xd87209ac
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc159ab5d: 'UInt32[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<uint> _field_0xc159ab5d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpressionStates: 'RigamateExpressionDynamicState[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IRigamateExpressionDynamicState> ExpressionStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa30d3773: 'UInt64[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<ulong> _field_0xa30d3773
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd98bbee6: 'Float32[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<float> _field_0xd98bbee6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9538fe19: 'Vec3[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IVec3> _field_0x9538fe19
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa2c6d46e: 'Int32[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<int> _field_0xa2c6d46e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x650a49af: 'Quat[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IQuat> _field_0x650a49af
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x11eb0425: 'Vec2[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IVec2> _field_0x11eb0425
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoseSetStates: 'PoseSetDynamicState[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IPoseSetDynamicState> PoseSetStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb356d213: 'Vec4[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IVec4> _field_0xb356d213
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe0e7df33: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0xe0e7df33
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Lod: 'Int32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		int Lod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt16' in Dingo, 'UInt32' in Dingo_1.0.32.5, 'UInt8' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		FieldFlagChanged0Union FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RigamatePoseSetAssetOverrides: 'RigamatePoseSetAsset[]' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IList<IRigamatePoseSetAsset?> RigamatePoseSetAssetOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x00f23ccb: 'UInt32[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<uint> _field_0x00f23ccb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb8584436: 'Vec3[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IVec3> _field_0xb8584436
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x87f0134f: 'Int32[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<int> _field_0x87f0134f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc112b508: 'UInt64[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<ulong> _field_0xc112b508
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x505a70f8: 'TensorState[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<ITensorState> _field_0x505a70f8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xcfc899c4: 'Vec2[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IVec2> _field_0xcfc899c4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x44952ee6: 'Float32[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<float> _field_0x44952ee6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x47555f6c: 'Vec4[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IVec4> _field_0x47555f6c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatChannelValues: 'Float32[]' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<float> FloatChannelValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x702082f5: 'Boolean[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<bool> _field_0x702082f5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RigamatePoseSetAssetUpdateStatus: 'UInt32[]' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IList<uint> RigamatePoseSetAssetUpdateStatus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xcc9620bb: 'Quat[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IQuat> _field_0xcc9620bb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoseSets: 'PoseSetState[]' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		IList<IPoseSetState> PoseSets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Poses: 'PoseState[]' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		IList<IPoseState> Poses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Skeleton: 'SkeletonHandle' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		ISkeletonHandle Skeleton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
