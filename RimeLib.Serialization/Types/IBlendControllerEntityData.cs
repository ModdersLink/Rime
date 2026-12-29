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
	/// BlendControllerEntityData, declared in Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IBlendControllerEntityData :
		ICinebotControllerEntityData
	{
		/// <remarks>
		/// Transition: 'CinebotTransitionData' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		ICinebotTransitionData? Transition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalBlendToControllers: 'AdditionalBlendToController[]' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IList<IAdditionalBlendToController?> AdditionalBlendToControllers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackBoardVarName: 'CString' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: "" in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		string BlackBoardVarName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
