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
	/// EntityRefTrackIdentifier, declared in Beyond, Excalibur, Kingston, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, Kingston, Morrison.<br/>
	/// </remarks>
	public interface IEntityRefTrackIdentifier :
		ITrackIdentifier
	{
		/// <remarks>
		/// EntityRef: 'GameObjectData' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		IGameObjectData? EntityRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
