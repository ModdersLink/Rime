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
	/// CinebotInterruptibleTransitionData, declared in DAI, Genesis, Jupiter, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
	/// </remarks>
	public interface ICinebotInterruptibleTransitionData :
		ICinebotTransitionData
	{
		/// <remarks>
		/// Interupt: 'CinebotTransitionInterruptData' in DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: none in DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		ICinebotTransitionInterruptData? Interupt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
