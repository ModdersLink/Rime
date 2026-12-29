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
	/// ControlAiInParticipantStateEntityData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IControlAiInParticipantStateEntityData :
		IEntityData,
		IControlAiBaseEntityData
	{
		/// <remarks>
		/// ContextId: 'AiContextId' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		new IAiContextId? ContextId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyCommandsOneByOne: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool ApplyCommandsOneByOne
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyCommandsToParticipantsAlreadyInState: 'Boolean' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: false in Genesis, Roboto.<br/>
		/// </remarks>
		bool ApplyCommandsToParticipantsAlreadyInState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
