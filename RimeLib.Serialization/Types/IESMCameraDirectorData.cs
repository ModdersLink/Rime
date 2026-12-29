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
	/// ESMCameraDirectorData, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface IESMCameraDirectorData :
		ICameraDirectorData
	{
		/// <remarks>
		/// BehaviourTree: 'ESMCameraDirectorTreeData' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IESMCameraDirectorTreeData? BehaviourTree
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraModes: 'CameraModeAsset[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<ICameraModeAsset?> CameraModes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProxyInfos: 'ESMCameraDirectorProxyData[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<IESMCameraDirectorProxyData?> ProxyInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
