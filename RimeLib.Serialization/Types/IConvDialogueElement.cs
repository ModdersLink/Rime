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
	/// ConvDialogueElement, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IConvDialogueElement :
		IConvScreenplayElement
	{
		/// <remarks>
		/// TextReference: 'FC_ConvStringReference' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { Listener: null, Speaker: null, String: { StringId: 0 } } in Beyond, Morrison.<br/>
		/// </remarks>
		IFC_ConvStringReference TextReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Listener: 'FC_ConvCharacterActor' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IFC_ConvCharacterActor? Listener
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimeSpeaker: 'FC_ConvCharacterActor' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IFC_ConvCharacterActor? RuntimeSpeaker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
