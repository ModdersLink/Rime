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
	/// GameEffectTagEntityDataTemplate, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IGameEffectTagEntityDataTemplate :
		ITemplate
	{
		/// <remarks>
		/// Tag: 'GameEffectTag' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Blittable in Morrison.<br/>
		/// Default: { Name: "", Hash: 0 } in Beyond, { Hash: 0 } in Morrison.<br/>
		/// </remarks>
		IGameEffectTag Tag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasTag: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool HasTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
