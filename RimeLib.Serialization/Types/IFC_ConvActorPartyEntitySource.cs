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
	/// FC_ConvActorPartyEntitySource, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IFC_ConvActorPartyEntitySource :
		IFC_ConvActorEntitySource
	{
		/// <remarks>
		/// SecondarySource: 'FC_ConvActorEntitySource' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IFC_ConvActorEntitySource? SecondarySource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
