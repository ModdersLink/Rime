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
	/// TouchGroundInfoTag, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface ITouchGroundInfoTag :
		ITimelinePointTag
	{
		/// <remarks>
		/// JointPositionsRelativeToSceneOrigin: 'Vec3[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IVec3> JointPositionsRelativeToSceneOrigin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableJointsCheck: 'Boolean[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<bool> EnableJointsCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreCatchJointsTouchGroundInfo: 'TouchGroundInfoTag_PreCatchTouchElement[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<ITouchGroundInfoTag_PreCatchTouchElement> PreCatchJointsTouchGroundInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JointEndIndexInPreCatchArray: 'Int32[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<int> JointEndIndexInPreCatchArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
