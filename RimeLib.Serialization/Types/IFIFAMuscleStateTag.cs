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
	/// FIFAMuscleStateTag, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IFIFAMuscleStateTag :
		IMonitoredTag
	{
		/// <remarks>
		/// MuscleState: 'MuscleStateControllerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IMuscleStateControllerAsset? MuscleState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RootDriveState: 'RootDriveStateControllerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IRootDriveStateControllerAsset? RootDriveState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
