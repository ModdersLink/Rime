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
	/// CinebotDirectorData, declared in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
	/// </remarks>
	public interface ICinebotDirectorData :
		IAsset
	{
		/// <summary>
		/// The type of CinebotDirectorData.DefaultMode, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICinebotModeData?: 'CinebotModeData' from Contact, DAI, NFS12.<br/>
		/// ICinebotCameraModeEntityData?: 'CinebotCameraModeEntityData' from Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		public union DefaultModeUnion(ICinebotModeData?, ICinebotCameraModeEntityData?);

		/// <summary>
		/// The type of CinebotDirectorData.DebugMode, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICinebotModeData?: 'CinebotModeData' from Contact, DAI, NFS12.<br/>
		/// ICinebotCameraModeEntityData?: 'CinebotCameraModeEntityData' from Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		public union DebugModeUnion(ICinebotModeData?, ICinebotCameraModeEntityData?);

		/// <remarks>
		/// DefaultMode: 'CinebotModeData' in Contact, DAI, NFS12, 'CinebotCameraModeEntityData' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		DefaultModeUnion DefaultMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugMode: 'CinebotModeData' in Contact, DAI, NFS12, 'CinebotCameraModeEntityData' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		DebugModeUnion DebugMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
