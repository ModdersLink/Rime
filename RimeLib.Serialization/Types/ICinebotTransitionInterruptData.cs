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
	/// CinebotTransitionInterruptData, declared in DAI, Genesis, Jupiter, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
	/// </remarks>
	public interface ICinebotTransitionInterruptData :
		ICinebotInterruptibleTransitionData
	{
		/// <summary>
		/// The type of CinebotTransitionInterruptData.Mode, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICinebotModeData?: 'CinebotModeData' from DAI, NFS12.<br/>
		/// ICinebotCameraModeEntityData?: 'CinebotCameraModeEntityData' from Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		public union ModeUnion(ICinebotModeData?, ICinebotCameraModeEntityData?);

		/// <remarks>
		/// Mode: 'CinebotModeData' in DAI, NFS12, 'CinebotCameraModeEntityData' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		ModeUnion Mode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
