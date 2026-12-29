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
	/// CinebotCameraData, declared in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
	/// </remarks>
	public interface ICinebotCameraData :
		ITargetCameraData
	{
		/// <remarks>
		/// Director: 'CinebotDirectorData' in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: none in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		ICinebotDirectorData? Director
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
