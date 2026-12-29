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
	/// CinebotTransitionMapData, declared in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
	/// </remarks>
	public interface ICinebotTransitionMapData :
		ICameraTransition,
		ICinebotInterruptibleTransitionData
	{
		/// <summary>
		/// The type of CinebotTransitionMapData.From, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ICinebotModeData?&gt;: 'CinebotModeData[]' from Contact, DAI, NFS12.<br/>
		/// IList&lt;ICinebotCameraModeEntityData?&gt;: 'CinebotCameraModeEntityData[]' from Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		public union FromUnion(IList<ICinebotModeData?>, IList<ICinebotCameraModeEntityData?>);

		/// <summary>
		/// The type of CinebotTransitionMapData.To, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ICinebotModeData?&gt;: 'CinebotModeData[]' from Contact, DAI, NFS12.<br/>
		/// IList&lt;ICinebotCameraModeEntityData?&gt;: 'CinebotCameraModeEntityData[]' from Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		public union ToUnion(IList<ICinebotModeData?>, IList<ICinebotCameraModeEntityData?>);

		/// <remarks>
		/// Transition: 'CinebotTransitionData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ICinebotTransitionData? Transition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// From: 'CinebotModeData[]' in Contact, DAI, NFS12, 'CinebotCameraModeEntityData[]' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		FromUnion From
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// To: 'CinebotModeData[]' in Contact, DAI, NFS12, 'CinebotCameraModeEntityData[]' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		ToUnion To
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
