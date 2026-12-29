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
	/// BlendControllerData, declared in Contact, DAI, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, NFS12.<br/>
	/// </remarks>
	public interface IBlendControllerData :
		ICinebotControllerData
	{
		/// <summary>
		/// The type of BlendControllerData.Transition, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICinebotTransitionBlendData?: 'CinebotTransitionBlendData' from Contact.<br/>
		/// ICinebotTransitionData?: 'CinebotTransitionData' from DAI, NFS12.<br/>
		/// </remarks>
		public union TransitionUnion(ICinebotTransitionBlendData?, ICinebotTransitionData?);

		/// <remarks>
		/// FromController: 'CinebotControllerData' in Contact, DAI, NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// </remarks>
		ICinebotControllerData? FromController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ToController: 'CinebotControllerData' in Contact, DAI, NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// </remarks>
		ICinebotControllerData? ToController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transition: 'CinebotTransitionBlendData' in Contact, 'CinebotTransitionData' in DAI, NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// </remarks>
		TransitionUnion Transition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalBlendToControllers: 'AdditionalBlendToController[]' in Contact, DAI, NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// </remarks>
		IList<IAdditionalBlendToController?> AdditionalBlendToControllers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackBoardVarName: 'CString' in Contact, DAI, NFS12.<br/>
		/// Flags: LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: "" in Contact, DAI, NFS12.<br/>
		/// </remarks>
		string BlackBoardVarName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
