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
	/// PoseSetListAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IPoseSetListAsset :
		IAntAsset
	{
		/// <remarks>
		/// Poses: 'PoseSetPoseAsset[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IPoseSetPoseAsset?> Poses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xed43a2ff: 'Int32[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<int> _field_0xed43a2ff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x48ccc671: 'Int32[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<int> _field_0x48ccc671
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JointSettings: 'UInt8[]' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		IList<byte> JointSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValidPoses: 'Int32[]' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<int> ValidPoses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrivenJoints: 'Int32[]' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<int> DrivenJoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
