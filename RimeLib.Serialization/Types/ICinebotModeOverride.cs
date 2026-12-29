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
	/// CinebotModeOverride, declared in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
	/// </remarks>
	public interface ICinebotModeOverride :
		IDataContainer
	{
		/// <summary>
		/// The type of CinebotModeOverride.From, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICinebotModeData?: 'CinebotModeData' from Contact, DAI, NFS12.<br/>
		/// ICinebotCameraModeEntityData?: 'CinebotCameraModeEntityData' from Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		public union FromUnion(ICinebotModeData?, ICinebotCameraModeEntityData?);

		/// <summary>
		/// The type of CinebotModeOverride.To, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICinebotModeData?: 'CinebotModeData' from Contact, DAI, NFS12.<br/>
		/// ICinebotCameraModeEntityData?: 'CinebotCameraModeEntityData' from Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		public union ToUnion(ICinebotModeData?, ICinebotCameraModeEntityData?);

		/// <remarks>
		/// From: 'CinebotModeData' in Contact, DAI, NFS12, 'CinebotCameraModeEntityData' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		FromUnion From
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// To: 'CinebotModeData' in Contact, DAI, NFS12, 'CinebotCameraModeEntityData' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		ToUnion To
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
