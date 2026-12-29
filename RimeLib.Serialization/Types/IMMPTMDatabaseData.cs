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
	/// MMPTMDatabaseData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IMMPTMDatabaseData
	{
		/// <remarks>
		/// Paths: 'MMPTMPathData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMMPTMPathData> Paths
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinkedCDB: 'ContextDatabaseAssetIndexChooserData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IContextDatabaseAssetIndexChooserData? LinkedCDB
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Clips: 'MotionMachineClipControllerData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMotionMachineClipControllerData?> Clips
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
