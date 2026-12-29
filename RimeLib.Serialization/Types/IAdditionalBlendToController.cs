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
	/// AdditionalBlendToController, declared in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
	/// </remarks>
	public interface IAdditionalBlendToController :
		IDataContainer
	{
		/// <summary>
		/// The type of AdditionalBlendToController.ToController, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICinebotControllerData?: 'CinebotControllerData' from Contact, DAI, NFS12.<br/>
		/// ICinebotControllerEntityData?: 'CinebotControllerEntityData' from Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		public union ToControllerUnion(ICinebotControllerData?, ICinebotControllerEntityData?);

		/// <summary>
		/// The type of AdditionalBlendToController.Transition, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICinebotTransitionBlendData?: 'CinebotTransitionBlendData' from Contact.<br/>
		/// ICinebotTransitionData?: 'CinebotTransitionData' from DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		public union TransitionUnion(ICinebotTransitionBlendData?, ICinebotTransitionData?);

		/// <remarks>
		/// ToController: 'CinebotControllerData' in Contact, DAI, NFS12, 'CinebotControllerEntityData' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		ToControllerUnion ToController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transition: 'CinebotTransitionBlendData' in Contact, 'CinebotTransitionData' in DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: none in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		TransitionUnion Transition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
