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
	/// CasablancaEnterInGameMenuRouteMessage, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface ICasablancaEnterInGameMenuRouteMessage :
		ISpartaPayload
	{
		/// <remarks>
		/// Route: 'CasablancaInGameMenuRoute' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		CasablancaInGameMenuRoute Route
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
