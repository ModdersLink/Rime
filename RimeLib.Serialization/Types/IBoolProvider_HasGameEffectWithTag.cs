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
	/// BoolProvider_HasGameEffectWithTag, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IBoolProvider_HasGameEffectWithTag :
		IBoolProvider
	{
		/// <remarks>
		/// GameEffectTag: 'GameEffectTag' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Blittable in Morrison.<br/>
		/// Default: { Name: "", Hash: 0 } in Beyond, { Hash: 0 } in Morrison.<br/>
		/// </remarks>
		IGameEffectTag GameEffectTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Source: 'EntityProvider' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IEntityProvider? Source
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
